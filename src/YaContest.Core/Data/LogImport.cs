// YA-CONTEST — GPL-3.0-or-later
// Importazione di un log (Cabrillo, ADIF, EDI) in quello aperto: prima si dice che cosa c'è nel file, poi decide l'operatore.
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Un file da importare: che cosa contiene e che cosa succederebbe. Il log non si tocca.</summary>
public sealed class LogImport
{
    public string File { get; init; } = "";
    public string Call { get; private init; } = "";
    public string Contest { get; private init; } = "";
    /// <summary>Tutti i QSO del file che si possono importare; quanti ne mancano al log lo dice <see cref="New"/>.</summary>
    public List<Qso> Qsos { get; private init; } = new();
    public List<Qso> New { get; private init; } = new();
    public List<Qtc> Qtcs { get; private init; } = new();
    public List<Qtc> NewQtcs { get; private init; } = new();
    /// <summary>Righe ERROR di un file EDI: senza nominativo non si possono unire.</summary>
    public int Errors { get; private init; }
    public List<string> Warnings { get; } = new();
    /// <summary>File EDI di un operatore che in questo log non c'è: va aggiunto al gruppo; vuoto = nessuno.</summary>
    public string NewOperator { get; private init; } = "";
    public string Locator { get; private init; } = "";
    bool _edi;

    /// <param name="text">Il file letto in UTF-8; per un EDI in Latin-1.</param>
    /// <param name="operators">Gli operatori del log, dove ognuno usa il suo nominativo; null = il nominativo è uno solo.</param>
    /// <param name="operatorOf">Di chi è un QSO (stessi casi).</param>
    public static LogImport Prepare(ScoringEngine engine, StationInfo me, IReadOnlyList<Qso> log, IReadOnlyList<Qtc> qtcs, string file, string text, string category = "", DateTime? startUtc = null, IReadOnlyList<string>? operators = null, Func<Qso, string>? operatorOf = null)
    {
        var def = engine.Def; var name = Path.GetFileName(file); LogImport r;
        if (EdiImport.IsEdi(text))
        {
            var e = EdiImport.Prepare(engine, me, log, text, category, startUtc);
            r = new LogImport { File = name, Call = e.Call, Contest = e.Contest, Qsos = e.All, New = e.New, Errors = e.Errors, NewOperator = e.NewOperator, Locator = e.Locator, _edi = true };
            r.Warnings.AddRange(e.Warnings);
            return r;
        }
        List<Qso> qsos; List<Qtc> t = new(); string call, contest;
        if (Path.GetExtension(file).ToUpperInvariant() is ".ADI" or ".ADIF" || text.Contains("<EOR>", StringComparison.OrdinalIgnoreCase))
        {
            qsos = AdifReader.Parse(text, def.IsStationLog); contest = "";
            call = string.Join(", ", qsos.Select(q => q.Station.Trim().ToUpperInvariant()).Where(c => c.Length > 0).Distinct().Take(4));
        }
        else
        {
            var cab = CabrilloReader.Parse(text);
            qsos = cab.Qsos; t = cab.Qtcs; call = cab.Callsign.Trim().ToUpperInvariant(); contest = cab.Contest;
            if (call.Length == 0) foreach (var x in t) x.Sent = x.SenderCall.Equals(me.Call, StringComparison.OrdinalIgnoreCase);
        }
        if (operators != null) OwnCalls.Sign(qsos, call, operators);
        var add = ImportMatch.NotYetIn(log, qsos, operatorOf);
        bool qtc = def.Qtc?.Enabled == true;
        r = new LogImport { File = name, Call = call, Contest = contest, Qsos = qsos, New = add, Qtcs = qtc ? t : new(), NewQtcs = qtc ? QtcRules.NotYetIn(qtcs, t) : new() };
        if (qsos.Count == 0) { r.Warnings.Add("Nel file non c'è nessun QSO."); return r; }
        if (operators != null)
        {
            var fresh = qsos.GroupBy(q => q.Operator, StringComparer.OrdinalIgnoreCase).Where(g => !operators.Contains(g.Key, StringComparer.OrdinalIgnoreCase)).ToList();
            if (fresh.Count > 0) r.Warnings.Add($"Nel file: {string.Join(", ", fresh.Select(g => $"{g.Count()} QSO di {g.Key}"))}, che in questo log non {(fresh.Count == 1 ? "c'è" : "ci sono")}. Entrano come quelli di un altro operatore, coi suoi doppi, i suoi punti e il suo file EDI. Poi completa locatore e dati in Operatori del gruppo.");
        }
        else if (call.Length > 0 && !call.Equals(me.Call.Trim(), StringComparison.OrdinalIgnoreCase)) r.Warnings.Add($"Il file è di «{call}», questo log è di «{me.Call.Trim().ToUpperInvariant()}».");
        if (contest.Length > 0 && def.Cabrillo.Length > 0 && !def.IsStationLog && !contest.Trim().Equals(def.Cabrillo, StringComparison.OrdinalIgnoreCase)) r.Warnings.Add($"Il file è del contest «{contest}», questo log è di «{def.Name}».");
        EdiImport.CheckPlace(r.Warnings, def, category, log, qsos, startUtc);
        if (t.Count > 0 && !qtc) r.Warnings.Add($"{t.Count} QTC restano fuori: questo contest non ne ha.");
        return r;
    }

    /// <summary>Da quando a quando sono i QSO del file.</summary>
    public string Dates => Qsos.Count == 0 ? "" : $"{Qsos.Min(q => q.TimeUtc):dd/MM/yyyy HH:mm} – {Qsos.Max(q => q.TimeUtc):dd/MM/yyyy HH:mm} UTC";

    /// <summary>
    /// I QSO e i QTC da aggiungere adesso. Il confronto si rifà: mentre la finestra era aperta ne possono essere arrivati altri, e lo stesso QSO
    /// può stare in due dei file scelti.
    /// </summary>
    public static (List<Qso> Qsos, List<Qtc> Qtcs) ToAdd(ContestDefinition def, IReadOnlyList<Qso> log, IReadOnlyList<Qtc> qtcs, IEnumerable<LogImport> files, Func<Qso, string>? operatorOf = null)
    {
        var have = log.ToList(); var haveT = qtcs.ToList();
        foreach (var f in files)
        {
            have.AddRange(f._edi ? EdiImport.NotNear(def, have, f.Qsos, operatorOf) : ImportMatch.NotYetIn(have, f.Qsos, operatorOf));
            haveT.AddRange(QtcRules.NotYetIn(haveT, f.Qtcs));
        }
        return (have.Skip(log.Count).ToList(), haveT.Skip(qtcs.Count).ToList());
    }
}
