// YA-CONTEST — GPL-3.0-or-later
// «Correggi i QSO selezionati»: la stessa correzione (ora, operatore, modo, banda) su molte righe insieme, e cosa cambia nel log
// prima di farla. Il caso vero: orologio del PC avanti di un'ora per 300 QSO.
using System.Globalization;
using System.Text.Json;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Che cosa si cambia in tutti i QSO scelti; null (o 0 minuti) = resta com'è.</summary>
public sealed record BulkChange(int Minutes = 0, string? NewOperator = null, Mode? NewMode = null, string? NewBand = null)
{
    public bool Empty => Minutes == 0 && NewOperator == null && NewMode == null && NewBand == null;
}

/// <summary>Cosa succede al log con la correzione, prima di farla.</summary>
public sealed class BulkPreview
{
    /// <summary>I QSO corretti (copie), solo quelli che cambiano davvero.</summary>
    public List<Qso> Changed { get; init; } = new();
    /// <summary>«DL1ABC: 14:05 → 13:05 UTC», i primi.</summary>
    public List<string> Examples { get; init; } = new();
    public List<Qso> NewDupes { get; init; } = new();
    public List<Qso> GoneDupes { get; init; } = new();
    public List<string> LostMults { get; init; } = new();
    public List<string> NewMults { get; init; } = new();
    public long ScoreBefore { get; init; }
    public long ScoreAfter { get; init; }
    /// <summary>QSO che finirebbero prima dell'inizio o dopo la fine della gara.</summary>
    public List<Qso> Outside { get; init; } = new();
    /// <summary>Banda o modo che il contest non ammette: il motivo e quanti QSO.</summary>
    public List<(string Why, int Count)> NotAllowed { get; init; } = new();
    /// <summary>QTC già mandati presi da questi QSO.</summary>
    public int SentQtcs { get; init; }

    public string Text(IFormatProvider? fmt = null)
    {
        if (Changed.Count == 0) return "Non cambia niente.";
        var l = new List<string> { Changed.Count == 1 ? "Cambia 1 QSO:" : $"Cambiano {Changed.Count} QSO:" };
        l.AddRange(Examples.Select(x => "   " + x));
        if (Changed.Count > Examples.Count) l.Add($"   … e altri {Changed.Count - Examples.Count}");
        if (Outside.Count > 0) l.Add($"⚠ Fuori dall'orario di gara: {Calls(Outside)}");
        foreach (var (why, n) in NotAllowed) l.Add($"⚠ {n} QSO: {why}");
        if (NewDupes.Count > 0) l.Add($"⚠ Diventano doppi: {Calls(NewDupes)}");
        if (GoneDupes.Count > 0) l.Add($"Non sono più doppi: {Calls(GoneDupes)}");
        if (LostMults.Count > 0) l.Add($"⚠ Moltiplicatori persi: {Names(LostMults)}");
        if (NewMults.Count > 0) l.Add($"Moltiplicatori nuovi: {Names(NewMults)}");
        l.Add(ScoreAfter == ScoreBefore ? $"Il punteggio resta {ScoreBefore.ToString("N0", fmt)}." : $"Punteggio: {ScoreBefore.ToString("N0", fmt)} → {ScoreAfter.ToString("N0", fmt)}");
        if (SentQtcs > 0) l.Add($"QTC già mandati con questi QSO: {SentQtcs}. Restano come li hai mandati, e legati al loro QSO.");
        return string.Join("\n", l);
    }

    static string Names(List<string> l) => string.Join(", ", l.Take(8)) + (l.Count > 8 ? $" e altri {l.Count - 8}" : "");
    static string Calls(List<Qso> l) => $"{l.Count} QSO ({Names(l.Select(q => q.Call).Distinct().ToList())})";
}

public static class BulkEdit
{
    public const int MaxExamples = 4;

    /// <summary>Minuti scritti dall'operatore: «-60», «+ 5», «60»; vuoto = 0. Null se non si capisce o passa i 10 giorni.</summary>
    public static int? Minutes(string? text)
    {
        var t = (text ?? "").Replace(" ", "").Replace('−', '-');
        if (t.Length == 0) return 0;
        return int.TryParse(t, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var m) && Math.Abs((long)m) <= 14400 ? m : null;
    }

    /// <summary>
    /// Copia del QSO corretta. Il rapporto di serie segue il modo anche nello scambio, come in «Modifica QSO»; su un'altra banda la
    /// frequenza di prima non vale più (0 = non nota). Il progressivo mandato resta quello.
    /// </summary>
    public static Qso Apply(Qso q, BulkChange c, ScoringEngine engine)
    {
        var n = JsonSerializer.Deserialize<Qso>(JsonSerializer.Serialize(q))!;
        if (c.Minutes != 0) n.TimeUtc = q.TimeUtc.AddMinutes(c.Minutes);
        if (c.NewMode is { } m && m != q.Mode)
        {
            n.Mode = m; n.DigitalMode = null;
            var f = engine.FieldsFor(q.Call, q.RcvdExch);
            for (int i = 0; i < f.Count && i < n.RcvdExch.Length; i++) if (f[i].Kind == "rst") n.RcvdExch[i] = QsoEdit.RstForMode(n.RcvdExch[i], q.Mode, m);
            n.RcvdRst = QsoEdit.RstForMode(q.RcvdRst, q.Mode, m);
            n.SentRst = QsoEdit.RstForMode(q.SentRst, q.Mode, m);
            // dove il contest non manda il rapporto, un 59 o 599 davanti è un numero vero
            if (q.SentRst.Trim().Length > 0 && q.SentExch.Trim().Split(' ')[0] == q.SentRst.Trim() && SendsRst(engine, q)) n.SentExch = QsoEdit.SentForMode(q.SentExch.Trim(), q.Mode, m);
        }
        if (c.NewBand is { Length: > 0 } b && !b.Equals(q.Band, StringComparison.OrdinalIgnoreCase))
        {
            n.Band = b; n.NoCat = false;
            if (Band.FromKHz(q.FreqKHz)?.Name.Equals(b, StringComparison.OrdinalIgnoreCase) != true) n.FreqKHz = 0;
        }
        if (c.NewOperator is { } o)
        {
            n.Operator = o.Trim().ToUpperInvariant();
            if (q.Station.Length > 0 && q.Station.Equals(q.Operator, StringComparison.OrdinalIgnoreCase)) n.Station = n.Operator;
        }
        return n;
    }

    static bool SendsRst(ScoringEngine e, Qso q) => e.Def.IsStationLog || e.SentExchangeParts(Math.Max(1, q.SentNr), q.Mode) is { Count: > 0 } p && p[0].Kind == "rst";

    /// <summary>Le copie corrette dei soli QSO che cambiano.</summary>
    public static List<Qso> Changed(IEnumerable<Qso> qsos, BulkChange c, ScoringEngine engine) =>
        c.Empty ? new() : qsos.Select(q => (Old: q, New: Apply(q, c, engine))).Where(x => !QsoEdit.Same(x.Old, x.New)).Select(x => x.New).ToList();

    /// <summary>Rifà il punteggio su copie, con un motore a parte: il log passato (già calcolato) non si tocca.</summary>
    public static BulkPreview Preview(ScoringEngine engine, IReadOnlyList<Qso> log, IReadOnlyCollection<Qtc> qtcs, long scoreNow, IReadOnlyCollection<long> ids, BulkChange c,
        string category = "", DateTime? startOverrideUtc = null)
    {
        var want = ids.ToHashSet();
        var changed = Changed(log.Where(q => want.Contains(q.Id)), c, engine);
        if (changed.Count == 0) return new() { ScoreBefore = scoreNow, ScoreAfter = scoreNow };
        var neu = changed.ToDictionary(q => q.Id);
        var old = log.Where(q => neu.ContainsKey(q.Id)).ToList();
        var after = log.Select(q => OverlayScore.Copy(neu.GetValueOrDefault(q.Id) ?? q)).ToList();
        long score = engine.Twin().Score(after, qtcs).Score;

        static Dictionary<string, int> Mults(IEnumerable<Qso> l) => l.SelectMany(x => x.NewMults).GroupBy(m => m).ToDictionary(g => g.Key, g => g.Count());
        static List<string> More(Dictionary<string, int> a, Dictionary<string, int> b) => a.Where(x => x.Value > b.GetValueOrDefault(x.Key)).Select(x => x.Key).ToList();
        var (was, now) = (Mults(log), Mults(after));
        var dupes = new List<Qso>(); var free = new List<Qso>();
        for (int i = 0; i < log.Count; i++)
            if (after[i].IsDupe != log[i].IsDupe) (after[i].IsDupe ? dupes : free).Add(after[i]);   // anche QSO non scelti: il doppio può passare a un altro

        var (before, then) = (new InContest(engine.Def, category, log, startOverrideUtc), new InContest(engine.Def, category, after, startOverrideUtc));
        var outside = new List<Qso>(); var bad = new Dictionary<string, int>();
        foreach (var q in old)
        {
            var n = neu[q.Id];
            if (c.Minutes != 0 || c.NewBand != null)
            {
                bool? was1 = before.Is(q), now1 = then.Is(n);
                if (now1 == false && was1 != false || now1 == null && was1 == true) outside.Add(n);
            }
            if (Problem(engine, n) is { } why && Problem(engine, q) == null) bad[why] = bad.GetValueOrDefault(why) + 1;
        }
        int sent = 0;
        if (qtcs.Any(t => t.Sent)) { var link = new QtcLink(log); sent = qtcs.Count(t => t.Sent && link.QsoOf(t) is { } x && neu.ContainsKey(x.Id)); }
        return new()
        {
            Changed = changed, Examples = old.Take(MaxExamples).Select(x => Example(x, neu[x.Id])).ToList(),
            NewDupes = dupes, GoneDupes = free, LostMults = More(was, now), NewMults = More(now, was), ScoreBefore = scoreNow, ScoreAfter = score,
            Outside = outside, NotAllowed = bad.Select(x => (x.Key, x.Value)).ToList(), SentQtcs = sent,
        };
    }

    static string? Problem(ScoringEngine e, Qso q) => e.NotAllowed(q.Band, q.Mode, q.TimeUtc) ?? e.ForbiddenReason(OverlayScore.Copy(q));

    /// <summary>«DL1ABC: 14:05 → 13:05 UTC · CW 599 → SSB 59».</summary>
    public static string Example(Qso a, Qso b)
    {
        var l = new List<string>();
        if (a.TimeUtc != b.TimeUtc)
        {
            var f = a.TimeUtc.Date != b.TimeUtc.Date ? "dd'/'MM HH':'mm" : "HH':'mm";
            l.Add($"{a.TimeUtc.ToString(f, CultureInfo.InvariantCulture)} → {b.TimeUtc.ToString(f, CultureInfo.InvariantCulture)} UTC");
        }
        if (a.Band != b.Band) l.Add($"banda {a.Band} → {b.Band}");
        if (a.Mode != b.Mode) l.Add($"{a.Mode} {a.SentRst}".TrimEnd() + " → " + $"{b.Mode} {b.SentRst}".TrimEnd());
        if (a.Operator != b.Operator) l.Add($"operatore {(a.Operator.Length > 0 ? a.Operator : "—")} → {(b.Operator.Length > 0 ? b.Operator : "—")}");
        return $"{a.Call}: {string.Join(" · ", l)}";
    }

    /// <summary>Un QSO è nell'orario di gara? Null = il regolamento non lo dice con certezza. Il calendario si legge una volta per periodo.</summary>
    sealed class InContest
    {
        readonly ContestDefinition _def; readonly string _cat; readonly IReadOnlyCollection<Qso> _log; readonly DateTime? _start;
        readonly List<(string Band, DateTime Start, DateTime End)> _known = new();
        readonly Dictionary<(string, long), bool?> _minute = new();
        readonly Lazy<(DateTime Start, DateTime End)?> _ofLog;

        public InContest(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime? start)
        {
            _def = def; _cat = category; _log = log; _start = start;
            // il calendario non dice l'edizione: vale quella con più QSO, se l'ora d'inizio è certa
            _ofLog = new(() => !ContestRounds.Any(_def) && TimeLimits.For(_def, _cat) is { StartIsSure: true, DurationHours: > 0 } ? ContestPeriod.Find(_def, _cat, _log, _start) : null);
        }

        public bool? Is(Qso q)
        {
            if (_known.Any(p => p.Band == q.Band && q.TimeUtc >= p.Start && q.TimeUtc < p.End)) return true;
            var key = (q.Band, q.TimeUtc.Ticks / TimeSpan.TicksPerMinute);
            if (_minute.TryGetValue(key, out var r)) return r;
            var at = ContestPeriod.ForQso(_def, _cat, Array.Empty<Qso>(), q, _start) ?? _ofLog.Value;
            bool? res = at is { } x ? q.TimeUtc >= x.Start && q.TimeUtc < x.End : null;
            if (res == true) _known.Add((q.Band, at!.Value.Start, at.Value.End));
            return _minute[key] = res;
        }
    }
}
