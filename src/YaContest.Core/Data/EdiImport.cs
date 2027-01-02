// YA-CONTEST — GPL-3.0-or-later
// Importazione di un file EDI (anche di un altro programma) nel log aperto: prima si conta che cosa c'è di nuovo, poi decide l'operatore.
using System.Text.RegularExpressions;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Che cosa succederebbe importando un file EDI.</summary>
public sealed class EdiImport
{
    public string Call { get; init; } = "";
    public string Contest { get; init; } = "";
    public string Band { get; init; } = "";
    public List<Qso> New { get; init; } = new();
    /// <summary>Tutti i QSO del file, anche quelli già nel log.</summary>
    public List<Qso> All { get; init; } = new();
    public int Present { get; init; }
    /// <summary>Righe ERROR: senza nominativo non si possono unire.</summary>
    public int Errors { get; init; }
    public List<string> Warnings { get; } = new();
    /// <summary>Dove ognuno opera col suo nominativo: operatore nuovo per questo log, da aggiungere al gruppo; vuoto = nessuno.</summary>
    public string NewOperator { get; init; } = "";
    /// <summary>Locatore della stazione del file, 6 caratteri.</summary>
    public string Locator { get; init; } = "";

    /// <summary>Un QSO è già nel log se c'è la stessa stazione sulla stessa banda entro tanti minuti: gli orologi di due PC non coincidono mai.</summary>
    public const int NearMinutes = 10;

    public static bool IsEdi(string text) => text.TrimStart('\uFEFF', 'ï', '»', '¿', ' ', '\r', '\n', '\t').StartsWith("[REG1TEST", StringComparison.OrdinalIgnoreCase);

    public static EdiImport Prepare(ScoringEngine engine, StationInfo me, IReadOnlyList<Qso> log, string text, string category = "", DateTime? startOverrideUtc = null)
    {
        var f = LogFolder.FromEdi(text); var def = engine.Def;
        var ops = EdiOperators.Compare(string.Join(";", EdiFile.Parse(text).H("MOpe1"), EdiFile.Parse(text).H("MOpe2")), f.Call, Array.Empty<Qso>()).Listed;
        var all = f.Qsos.Where(q => !q.XQso).ToList();
        // IAC in gruppo: il file è di un operatore, e la stessa stazione collegata da un altro non è lo stesso QSO
        var owner = engine.Group?.Owner ?? me.Call.Trim().ToUpperInvariant();
        bool own = OwnCalls.For(def, owner) != null && f.Call.Length > 0;
        var his = own ? engine.Alone(new StationInfo { Call = f.Call, Locator = f.Me.Locator }) : engine;   // lo scambio inviato è il suo
        foreach (var q in all) { Fit(his, q); if (own) q.Operator = f.Call.ToUpperInvariant(); else if (ops.Count == 1) q.Operator = ops[0]; }
        bool isNew = own && !(engine.Group?.Calls ?? new[] { owner }).Contains(f.Call, StringComparer.OrdinalIgnoreCase);
        var add = NotNear(def, log, all, own ? q => q.Operator.Length > 0 ? q.Operator : owner : null);
        var r = new EdiImport { Call = f.Call, Contest = f.ContestName, Band = all.FirstOrDefault()?.Band ?? "", New = add, All = all, Present = all.Count - add.Count, Errors = f.Qsos.Count - all.Count, NewOperator = isNew ? f.Call.ToUpperInvariant() : "", Locator = Six(f.Me.Locator).ToUpperInvariant() };
        r.Warnings.AddRange(f.Errors);
        if (all.Count == 0) { r.Warnings.Add("Nel file non c'è nessun QSO."); return r; }
        if (own) { if (isNew) r.Warnings.Add($"Il file è di «{f.Call}», che in questo log non c'è: entra come un altro operatore, coi suoi QSO e i suoi punti."); }
        else if (!f.Call.Equals(me.Call.Trim(), StringComparison.OrdinalIgnoreCase)) r.Warnings.Add($"Il file è di «{f.Call}», questo log è di «{me.Call.Trim().ToUpperInvariant()}».");
        if (!isNew && Six(f.Me.Locator) is { Length: > 0 } l && !l.Equals(Six(me.Locator), StringComparison.OrdinalIgnoreCase)) r.Warnings.Add($"Il file è fatto da {l}, questo log da {Six(me.Locator).ToUpperInvariant()}: i chilometri si contano dal locatore di questo log.");
        if (!def.IsStationLog)
        {
            if (!SameName(f.ContestName, def)) r.Warnings.Add($"Il file è del contest «{(f.ContestName.Length > 0 ? f.ContestName : "senza nome")}», questo log è di «{def.Name}».");
        }
        CheckPlace(r.Warnings, def, category, log, all, startOverrideUtc);
        return r;
    }

    /// <summary>Bande che il contest non ha e QSO fuori dall'orario della gara, per ogni tipo di file.</summary>
    internal static void CheckPlace(List<string> warnings, ContestDefinition def, string category, IReadOnlyList<Qso> log, List<Qso> all, DateTime? startOverrideUtc)
    {
        if (def.IsStationLog) return;
        if (def.Bands.Count > 0 && all.Where(q => q.Band.Length > 0 && !def.Bands.Contains(q.Band, StringComparer.OrdinalIgnoreCase)).Select(q => q.Band).Distinct().ToList() is { Count: > 0 } b) warnings.Add($"Questo contest non si fa su {string.Join(", ", b.Select(EdiWriter.PBandName))}.");
        // la gara del log aperto, o quella del file se il log è vuoto: fuori di lì i QSO non sono di questa edizione
        int outside = all.Count(q => ContestPeriod.ForQso(def, category, log, q, startOverrideUtc) is { } p && (q.TimeUtc < p.Start || q.TimeUtc >= p.End));
        if (outside > 0) warnings.Add($"{outside} QSO su {all.Count} sono fuori dall'orario della gara ({all.Min(q => q.TimeUtc):dd/MM/yyyy HH:mm}–{all.Max(q => q.TimeUtc):dd/MM/yyyy HH:mm} UTC).");
    }

    static string Six(string l) => l.Length > 6 ? l[..6] : l;

    /// <summary>I QSO del file che nel log non ci sono; ognuno di quelli del log ne copre uno solo, il più vicino in orario.</summary>
    /// <param name="op">Di chi è il QSO, dove ogni operatore ha i suoi; null = il log è uno solo.</param>
    public static List<Qso> NotNear(ContestDefinition def, IReadOnlyList<Qso> log, IReadOnlyList<Qso> incoming, Func<Qso, string>? op = null)
    {
        // dove la stessa stazione si rifà in un altro modo, in CW e in fonia sono due QSO (i digitali insieme: il file EDI non dice quale)
        bool byMode = def.Dupe is "mode" or "bandmode" or "bandExactMode";
        (string, string, string, string) Key(Qso q) => (q.Call.Trim().ToUpperInvariant(), q.Band.ToUpperInvariant(), op?.Invoke(q).ToUpperInvariant() ?? "", byMode ? ScoringEngine.ModeGroup(q.Mode) : "");
        var have = log.ToLookup(Key);
        var pairs = incoming.SelectMany(q => have[Key(q)].Select(h => (New: q, Old: h, D: (q.TimeUtc - h.TimeUtc).Duration()))).Where(x => x.D <= TimeSpan.FromMinutes(NearMinutes)).OrderBy(x => x.D).ToList();
        var cmp = ReferenceEqualityComparer.Instance; var used = new HashSet<object>(cmp); var skip = new HashSet<object>(cmp);
        foreach (var (n, o, _) in pairs) if (!skip.Contains(n) && used.Add(o)) skip.Add(n);
        return incoming.Where(q => !skip.Contains(q)).ToList();
    }

    /// <summary>Scambio ricevuto e inviato nei campi di questo contest (l'EDI ha sempre rapporto, numero, scambio, locatore).</summary>
    static void Fit(ScoringEngine e, Qso q)
    {
        var v = q.RcvdExch; var extra = new Queue<string>(v.Length > 3 ? v[2].Split(' ', StringSplitOptions.RemoveEmptyEntries) : Array.Empty<string>());
        string Take() => extra.TryDequeue(out var x) ? x : "";
        var kinds = e.FieldsFor(q.Call, Array.Empty<string>());
        if (kinds.Count > 0)
            q.RcvdExch = kinds.Select(k => k.Kind switch { "rst" => q.RcvdRst, "serial" => v[1], "locator" => v[^1], "locator4" => v[^1].Length > 4 ? v[^1][..4] : v[^1], _ => Take() }).ToArray();
        q.SentExch = string.Join(" ", e.SentExchangeParts(q.SentNr, q.Mode).Select(p => p.Kind == "rst" && q.SentRst.Length > 0 ? q.SentRst : p.Text).Where(t => t.Length > 0));
    }

    /// <summary>Il nome scritto nel file parla di questo contest? Ognuno lo scrive a modo suo: basta una parola che non sia generica.</summary>
    static bool SameName(string name, ContestDefinition def)
    {
        static HashSet<string> Words(string t) => Regex.Matches(t.ToLowerInvariant(), @"[\p{L}\d]{3,}").Select(m => m.Value)
            .Where(w => !Regex.IsMatch(w, @"^(contest|test|memorial|trofeo|trophy|cup|field|day|vhf|uhf|shf|mhz|ghz|ari|the|and|del|della|delle|dei|di|\d+)$")).ToHashSet();
        var a = Words(name); var b = Words($"{def.Name} {def.Id} {def.Cabrillo} {string.Join(" ", ContestRounds.Of(def).Select(r => r.Name))}");
        if (a.Overlaps(b)) return true;
        string Flat(string t) => Regex.Replace(t.ToUpperInvariant(), @"[^A-Z0-9]", "");
        return Flat(name) is { Length: > 2 } n && (Flat(def.Name).Contains(n) || n.Contains(Flat(def.Id)) || Flat(def.Name) is { Length: > 2 } d && n.Contains(d));
    }
}
