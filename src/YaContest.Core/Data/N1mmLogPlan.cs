// YA-CONTEST — GPL-3.0-or-later
// Da un contest dell'archivio di N1MM a un log nostro, senza scrivere niente: quale definizione gli corrisponde, che cosa entra, che cosa
// resta fuori e perché, e il punteggio nostro accanto a quello di N1MM. Il log lo scrive poi ImportBatch (YaContest.App).
using System.Globalization;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Nomi dei contest in N1MM → definizioni nostre.</summary>
public static class N1mmContestNames
{
    /// <summary>I nomi diversi dai nostri; gli altri si riconoscono perché sono uguali, o dal nome Cabrillo scritto nell'archivio.</summary>
    static readonly Dictionary<string, string> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ARRL10M"] = "ARRL10", ["ARRL160M"] = "ARRL160", ["IARU"] = "IARUHF", ["BARTGRTTYS"] = "BARTGSPRINT", ["VHFREG1"] = "IARUR1VHF",
        ["CQWWVHF"] = "CQVHFSSBCW", ["RUSDXC"] = "RDXC", ["XERTTY"] = "MEXICORTTY",
    };

    static string N(string s) => new(s.ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());

    /// <summary>La definizione di questo contest; null se non c'è, o se più d'una ha quel nome: allora sceglie l'operatore.</summary>
    public static ContestDefinition? Match(N1mmContestInstance c, IEnumerable<ContestDefinition> defs)
    {
        var l = defs.Where(d => !d.IsStationLog && !PracticeLog.Is(d.Id)).ToList();
        ContestDefinition? One(Func<ContestDefinition, bool> is_) => l.Where(is_).Take(2).ToList() is { Count: 1 } x ? x[0] : null;
        string name = N(c.ContestName), cab = N(c.Cabrillo), full = N(c.FullName);
        return (name.Length == 0 ? null : One(d => N(d.Id) == name) ?? (Known.TryGetValue(c.ContestName.Trim(), out var id) ? One(d => d.Id == id) : null))
            ?? (cab.Length == 0 ? null : One(d => N(d.Cabrillo) == cab)) ?? (name.Length == 0 ? null : One(d => N(d.Cabrillo) == name)) ?? (full.Length == 0 ? null : One(d => N(d.Name) == full));
    }
}

/// <summary>Le colonne di N1MM nei campi dello scambio di un contest nostro.</summary>
public static class N1mmExchange
{
    static string[] Columns(ExchangeField f) => f switch
    {
        { Kind: "rst" } => new[] { "RCV" },
        { Kind: "serial" } => new[] { "NR" },
        { Kind: "ituzone", Hq: true } => new[] { "Sect", "Exchange1" },   // IARU HF: zona o sigla; in ZN c'è la zona del paese, non quella ricevuta
        { Kind: "cqzone" or "ituzone" } => new[] { "ZN", "Exchange1", "Sect" },
        { Kind: "locator" or "locator4" } => new[] { "GridSquare", "Exchange1", "Sect", "MiscText" },
        { Kind: "power" } or { Id: "pwr" or "pw" } => new[] { "Power", "Exchange1", "Sect" },
        { Id: "name" } => new[] { "Name", "Exchange1" },
        { Id: "chk" } => new[] { "CK", "Exchange1" },
        { Id: "prec" } => new[] { "Prec" },
        { Id: "nr" } => new[] { "Exchange1", "NR", "Sect" },   // numero di socio, o progressivo per chi non è socio
        _ => new[] { "Sect", "Exchange1" },
    };

    /// <summary>Nel WAE N1MM scrive «QSO» dove le righe dei QTC hanno «RQTC» o «SQTC».</summary>
    internal const string NoText = "QSO";

    static string Value(IReadOnlyDictionary<string, string> raw, string column, ExchangeField f)
    {
        var v = raw.TryGetValue(column, out var x) ? x.Trim().ToUpperInvariant() : "";
        if (v.Length == 0 || v == NoText && column is ("Sect" or "Exchange1") || v == "0" && column is ("NR" or "ZN" or "CK")) return "";
        return f.Kind switch
        {
            "locator" => Locator.IsValid(v) ? v : "",
            "locator4" => Locator.IsValid(v) ? v[..4] : "",
            "iota" => Iota.Normalize(v) ?? "",
            "cqzone" or "ituzone" when !f.Hq => int.TryParse(ScoringEngine.CutNumbers(v), out _) ? v : "",
            _ => v,
        };
    }

    /// <summary>Lo scambio ricevuto, un valore per campo; "" dove N1MM non ha niente di adatto. Una colonna vale per un campo solo.</summary>
    /// <param name="inList">Il valore è nell'elenco: fra due colonne si preferisce quella che ci sta.</param>
    /// <param name="used">Le colonne usate.</param>
    public static string[] Map(IReadOnlyDictionary<string, string> raw, IList<ExchangeField> fields, Func<string, string, bool>? inList = null, ISet<string>? used = null)
    {
        var taken = used ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase); var res = new string[fields.Count];
        for (int i = 0; i < res.Length; i++)
        {
            var f = fields[i];
            var all = Columns(f).Where(c => !taken.Contains(c)).Select(c => (Column: c, V: Value(raw, c, f))).Where(x => x.V.Length > 0).ToList();
            var pick = string.IsNullOrEmpty(f.List) || inList == null ? default : all.FirstOrDefault(x => inList(f.List!, x.V) || inList(f.List!, f.Canonical(x.V)));
            if (pick.Column == null) pick = all.FirstOrDefault();
            res[i] = pick.V ?? "";
            if (pick.Column != null) taken.Add(pick.Column);
        }
        return res;
    }
}

public sealed class N1mmLogPlan
{
    public N1mmContestInstance Source { get; }
    public ContestDefinition Def { get; }
    /// <summary>La stazione di questo log, coi dati trovati in N1MM.</summary>
    public StationInfo Me { get; private set; } = new();
    public string Category { get; private set; } = "";
    public string Operators { get; private set; } = "";
    public List<Qso> Qsos { get; } = new();
    /// <summary>Righe lasciate fuori, motivo per motivo.</summary>
    public IReadOnlyList<(string Reason, int Count)> Skipped { get; private set; } = Array.Empty<(string, int)>();
    public int SkippedCount => Skipped.Sum(x => x.Count);
    /// <summary>QSO con un pezzo dello scambio che in N1MM non si è trovato, e quali pezzi.</summary>
    public int Incomplete { get; private set; }
    public string Missing { get; private set; } = "";
    /// <summary>QSO su una banda o in un modo che il contest non prevede: entrano lo stesso.</summary>
    public int OutOfContest { get; private set; }
    public ScoreResult Score { get; private set; } = new();
    /// <summary>Punteggio rifatto coi punti e i moltiplicatori che N1MM ha segnato nei QSO; null se non si può.</summary>
    public long? Counted { get; private set; }

    N1mmLogPlan(N1mmContestInstance source, ContestDefinition def) { Source = source; Def = def; }

    public static bool IsQtc(N1mmRecord r) => r.Raw.GetValueOrDefault("Exchange1", "").Trim().ToUpperInvariant() is "RQTC" or "SQTC";

    /// <summary>Perché una riga non si può importare; null se va bene.</summary>
    public static string? SkipReason(N1mmRecord r)
    {
        var q = r.Qso;
        return IsQtc(r) ? "QTC: esporta il Cabrillo da N1MM e importalo nel log nuovo, entrano solo loro"
            : q.Call.Length == 0 ? "senza nominativo"
            : q.TimeUtc.Year < 1990 ? "data non leggibile"
            : q.Band.Length == 0 ? "frequenza fuori dalle bande che conosciamo"
            : r.Raw.GetValueOrDefault("Mode", "").Trim().Length == 0 ? "senza modo" : null;
    }

    /// <param name="general">La stazione dell'operatore: se il nominativo è lo stesso si parte dai suoi dati.</param>
    public static N1mmLogPlan Prepare(N1mmContestInstance source, IReadOnlyList<N1mmRecord> records, ContestDefinition def, N1mmStation station, StationInfo general, CtyDat? cty,
        Func<string, string, bool>? inList = null, CancellationToken ct = default)
    {
        var p = new N1mmLogPlan(source, def);
        var rows = records.Select(r => (R: r, Why: SkipReason(r))).ToList();
        p.Skipped = rows.Where(x => x.Why != null).GroupBy(x => x.Why!).Select(g => (g.Key, g.Count())).OrderByDescending(x => x.Item2).ToList();
        var good = rows.Where(x => x.Why == null).Select(x => x.R).ToList();
        p.Counted = CountedByN1mm(def, records);   // prima che il nostro motore riscriva i punti

        p.Category = source.Category;
        p.Operators = source.Operators.Length > 0 ? source.Operators.ToUpperInvariant()
            : good.Select(r => r.Qso.Operator.Trim().ToUpperInvariant()).Where(o => o.Length > 0).Distinct().Take(20).ToList() is { Count: > 1 } ops ? string.Join(" ", ops) : "";
        p.Me = StationOf(source, records, station, general, def);
        var sent = def.IsStationLog ? null : SentPattern(def, p.Me, cty, source.SentExchange);
        foreach (var (kind, text) in sent ?? new())   // quello che si è mandato vince sui dati della stazione di oggi
            switch (kind)
            {
                case "power": p.Me.PowerW = PowerOf(text) ?? p.Me.PowerW; break;
                case "province": p.Me.Province = text; break;
                case "asc" when text != "NM": p.Me.AriAsc = text; break;
                case "section" or "state": p.Me.Section = text; break;
            }

        // QSO che non contano (X-QSO): dove la colonna è vuota o zero per tutti non vuol dire niente
        static string Claim(N1mmRecord r) => r.Raw.GetValueOrDefault("CLAIMEDQSO") ?? r.Raw.GetValueOrDefault("IsClaimedQso") ?? "";
        bool claims = good.Any(r => Claim(r).Trim() == "1");

        var engine = new ScoringEngine(def, p.Me, cty);
        var missing = new List<string>();
        foreach (var r in good)
        {
            ct.ThrowIfCancellationRequested();
            var q = r.Qso; q.Station = p.Me.Call; q.XQso = claims && Claim(r).Trim() == "0";
            if (def.IsStationLog) { ForStationLog(r, source); p.Qsos.Add(q); continue; }
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var fields = engine.FieldsFor(q.Call, N1mmExchange.Map(r.Raw, engine.FieldsFor(q.Call), inList));   // tipi che dipendono dallo scambio (sigle HQ)
            q.RcvdExch = N1mmExchange.Map(r.Raw, fields, inList, used);
            q.SentExch = Sent(sent, q);
            var gone = fields.Where((f, i) => q.RcvdExch[i].Length == 0 && !f.Optional && f.Kind != "rst").Select(f => f.Label.Length > 0 ? f.Label : f.Id).ToList();
            if (gone.Count > 0) { p.Incomplete++; missing.AddRange(gone); }
            if (!def.AllowsMode(q.Mode) || def.Bands.Count > 0 && !def.Bands.Contains(q.Band)) p.OutOfContest++;
            // quello che qui non ha un campo resta nella nota
            var rest = (def.Id is "DX" or "DXPEDITION" ? new[] { "Name", "QTH", "GridSquare", "Sect", "Exchange1" } : new[] { "Sect", "Exchange1" })
                .Where(c => !used.Contains(c)).Select(c => r.Raw.GetValueOrDefault(c, "").Trim()).Where(v => v.Length > 0 && v != "0" && v != N1mmExchange.NoText && !q.RcvdExch.Contains(v, StringComparer.OrdinalIgnoreCase)).Distinct();
            q.Comment = string.Join(" · ", rest.Prepend(q.Comment.Trim()).Where(x => x.Length > 0));
            p.Qsos.Add(q);
        }
        p.Missing = string.Join(", ", missing.GroupBy(x => x).OrderByDescending(g => g.Count()).Select(g => g.Key).Take(3));

        // zona, provincia, locatore… come sono stati mandati: servono al punteggio
        var log = new StationLog { Call = p.Me.Call, Me = p.Me, Qsos = p.Qsos, Category = p.Category };
        if (!def.IsStationLog) LogFolder.FillFromSent(log, def, cty);
        ct.ThrowIfCancellationRequested();
        p.Score = log.Engine(def, cty).Score(p.Qsos);
        return p;
    }

    /// <summary>Nominativo del log (quello scritto nei QSO, poi quello della stazione di N1MM) e i dati che vengono dall'archivio.</summary>
    static StationInfo StationOf(N1mmContestInstance source, IReadOnlyList<N1mmRecord> records, N1mmStation st, StationInfo general, ContestDefinition def)
    {
        string Most(string column) => records.Select(r => r.Raw.GetValueOrDefault(column, "").Trim().ToUpperInvariant()).Where(LocatorDatabase.LooksLikeCall).GroupBy(v => v).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key ?? "";
        var call = new[] { Most("StationPrefix"), st.Call, Most("Operator"), general.Call.Trim().ToUpperInvariant() }.FirstOrDefault(c => c.Length > 0) ?? "";
        bool mine = call.Length > 0 && call.Equals(general.Call.Trim(), StringComparison.OrdinalIgnoreCase), same = call == st.Call;
        var me = mine ? general.Copy() : new StationInfo { Call = call, Name = same ? st.Name : "", CqZone = same ? st.CqZone : 0, ItuZone = same ? st.ItuZone : 0 };
        var words = source.SentExchange.ToUpperInvariant().Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        // il quadrato mandato vince su quello della stazione; se dice meno di quello che si sa già si tiene il più lungo
        var loc = words.FirstOrDefault(w => w.Length >= 4 && Locator.IsValid(w)) ?? (same ? st.Locator : "");
        if (loc.Length > 0 && !me.Locator.StartsWith(loc, StringComparison.OrdinalIgnoreCase)) me.Locator = same && st.Locator.StartsWith(loc, StringComparison.Ordinal) ? st.Locator : loc;
        if (def.Sent.Values.Any(l => l.Contains("iota")) && words.Length > 0) { me.IotaRef = words.Select(Iota.Normalize).FirstOrDefault(x => x != null) ?? ""; me.IsIsland = me.IotaRef.Length > 0; }
        var cat = source.Category.Split(' ');
        me.PowerW = cat.Contains("QRP") ? 5 : cat.Contains("LOW") ? 100 : cat.Contains("HIGH") ? mine && general.PowerW > 100 ? general.PowerW : 1000 : me.PowerW;
        return me;
    }

    static double? PowerOf(string t)
    {
        t = ScoringEngine.CutNumbers(t.Trim().ToUpperInvariant());
        return double.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var w) && w > 0 ? w : t is "K" or "KW" or "1K" or "1KW" ? 1000.0 : (double?)null;
    }

    /// <summary>
    /// Lo scambio mandato, pezzo per pezzo nell'ordine del nostro contest, da quello scritto in N1MM («15», «# NA», «001 EU031»).
    /// Null se i pezzi non tornano: allora lo ricompone ContestSession dai dati della stazione.
    /// </summary>
    static List<(string Kind, string Text)>? SentPattern(ContestDefinition def, StationInfo me, CtyDat? cty, string sent)
    {
        var types = new ScoringEngine(def, me, cty).MyTypes;
        var kinds = types.Select(t => def.Sent.GetValueOrDefault(t)).FirstOrDefault(l => l != null) ?? def.SentFor("*");
        var words = sent.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (words.Count > 0 && words[0] is "599" or "59" or "5NN") words.RemoveAt(0);
        bool noSerial = words.Count == kinds.Count(k => k is not ("rst" or "serial"));
        if (noSerial && kinds.Contains("serial") && words.Count > 0 && (words[0] == "#" || words[0].All(char.IsDigit))) return null;   // «001» è il numero, non l'altro pezzo
        if (!noSerial && words.Count != kinds.Count(k => k != "rst")) return null;
        int i = 0;
        return kinds.Select(k => (k, k == "rst" || k == "serial" && noSerial ? "" : words[i++])).ToList();
    }

    static string Sent(List<(string Kind, string Text)>? pattern, Qso q)
    {
        if (pattern == null || pattern.Any(x => x.Kind == "serial") && q.SentNr <= 0) return "";
        var rst = q.SentRst.Length > 0 ? q.SentRst : q.Mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
        return string.Join(" ", pattern.Select(x => x.Kind switch { "rst" => rst, "serial" => q.SentNr.ToString("000"), "iota" => Iota.Normalize(x.Text) ?? x.Text, _ => x.Text }));
    }

    /// <summary>Nel log di stazione: rapporto, nome, QTH e locatore; contest e scambio vanno nella nota.</summary>
    static void ForStationLog(N1mmRecord r, N1mmContestInstance source)
    {
        string G(string k) => r.Raw.GetValueOrDefault(k, "").Trim();
        var q = r.Qso; var rcvd = new[] { "NR", "Exchange1", "Sect" }.Select(G).Where(v => v.Length > 0 && v != "0");
        bool plain = source.ContestName.Trim().ToUpperInvariant() is "" or "DX";   // in N1MM «DX» è il log di tutti i giorni
        q.Comment = AdifReader.ContestNote(plain ? "" : source.ContestName.Trim(), !plain && q.SentNr > 0 ? $"{q.SentRst} {q.SentNr:000}" : "", plain ? "" : string.Join(" ", rcvd), q.Comment.Trim());
        q.RcvdExch = new[] { q.RcvdRst, G("Name").ToUpperInvariant(), G("QTH").ToUpperInvariant(), Locator.IsValid(G("GridSquare")) ? G("GridSquare").ToUpperInvariant() : "" };
        q.SentExch = q.SentRst; q.SentNr = 0;
    }

    /// <summary>Punti × moltiplicatori come li ha segnati N1MM, righe dei QTC comprese; solo per le formule semplici.</summary>
    static long? CountedByN1mm(ContestDefinition def, IReadOnlyList<N1mmRecord> records)
    {
        int Flag(N1mmRecord r, int n) => int.TryParse(r.Raw.GetValueOrDefault("IsMultiplier" + n, ""), out var v) ? v : 0;
        long points = records.Sum(r => (long)r.Qso.Points), m12 = records.Sum(r => (long)Flag(r, 1) + Flag(r, 2)), m3 = records.Sum(r => (long)Flag(r, 3));
        if (points <= 0 || def.IsStationLog) return null;
        if (def.Score == "sumPoints" || def.Mults.Count == 0) return points;
        if (m12 + m3 == 0) return null;
        return def.Score switch { "pointsTimesMults" or "qsoPlusQtcTimesMults" => points * (m12 + m3), "pointsTimesMultsTimesContinents" => points * m12 * m3, _ => null };
    }

    /// <summary>Le righe del riepilogo; Warn = da leggere prima di importare.</summary>
    public List<(string Text, bool Warn)> Summary()
    {
        static string Num(long n) => n.ToString("#,0", CultureInfo.GetCultureInfo("it-IT"));
        var l = new List<(string, bool)> { ($"Entrano {Qsos.Count} QSO" + (Qsos.Count > 0 ? $", dal {Qsos[0].TimeUtc:dd/MM/yyyy HH:mm} al {Qsos[^1].TimeUtc:dd/MM/yyyy HH:mm} UTC" : "") + $". Nominativo: {(Me.Call.Length > 0 ? Me.Call : "non trovato")}.", Qsos.Count == 0 || Me.Call.Length == 0) };
        foreach (var (why, n) in Skipped) l.Add(($"Restano fuori {n}: {why}.", true));
        if (Incomplete > 0) l.Add(($"{Incomplete} QSO senza una parte dello scambio ({Missing}): entrano lo stesso, controllali dopo.", true));
        if (OutOfContest > 0) l.Add(($"{OutOfContest} QSO su una banda o in un modo che questo contest non prevede: entrano lo stesso.", true));
        if (Qsos.Count(q => q.XQso) is > 0 and var x) l.Add(($"{x} QSO in N1MM non contavano: entrano come X-QSO.", false));
        if (Def.IsStationLog) { l.Add(("Log di stazione in un file nuovo: quello che usi già non si tocca.", false)); return l; }
        l.Add(($"Punteggio: {Num(Score.Score)} da noi" + (Source.Claimed is long c ? $", {Num(c)} salvato in N1MM" : Counted is long n1 ? $", {Num(n1)} dai punti segnati da N1MM" : ", in N1MM non c'è") + ".", false));
        if ((Source.Claimed ?? Counted) is long his && his != Score.Score) l.Add(("I due punteggi sono diversi: vale il regolamento. Dopo l'importazione guarda File › Verifica del regolamento.", false));
        return l;
    }
}
