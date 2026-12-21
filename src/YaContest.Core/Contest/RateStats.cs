// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Un rate misurato: quanti QSO in quale intervallo, e il valore in QSO/ora.</summary>
public readonly record struct RateValue(int Qsos, double PerHour, DateTime? FromUtc, DateTime? ToUtc)
{
    public static readonly RateValue None = new(0, 0, null, null);
}

/// <summary>Un'ora UTC del contest: QSO per banda, per modo, run / S&amp;P, e i cumulati alla fine dell'ora.</summary>
public sealed class HourBucket
{
    public DateTime HourUtc { get; init; }
    /// <summary>Ore trascorse dall'inizio del contest (0 = prima ora).</summary>
    public int Index { get; init; }
    public int Qsos { get; set; }
    public long Points { get; set; }
    public int Mults { get; set; }
    public int Run { get; set; }
    public int SearchPounce { get; set; }
    public Dictionary<string, int> ByBand { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, int> ByMode { get; } = new(StringComparer.OrdinalIgnoreCase);
    public int CumQsos { get; set; }
    public long CumPoints { get; set; }
    /// <summary>Punteggio alla fine dell'ora (se è stato chiesto un calcolatore del punteggio).</summary>
    public long? CumScore { get; set; }
}

/// <summary>Una riga delle tabelle per banda o per modo.</summary>
public sealed record GroupStats(string Key, int Qsos, long Points, int Mults, double SharePct, int LastHour);

/// <summary>Proiezione a fine contest al rate attuale, e confronto con un obiettivo.</summary>
public sealed class Projection
{
    public DateTime StartUtc { get; init; }
    public DateTime? EndUtc { get; init; }
    /// <summary>Ore che mancano alla fine (0 a contest finito; null se la durata non è nota).</summary>
    public double? HoursLeft { get; init; }
    public double ElapsedHours { get; init; }
    /// <summary>Rate medio dall'inizio del contest (QSO/ora).</summary>
    public double AverageRate { get; init; }
    public double CurrentRate { get; init; }
    /// <summary>QSO a fine contest continuando al rate degli ultimi 60 minuti.</summary>
    public int? QsosAtEnd { get; init; }
    /// <summary>Punteggio a fine contest allo stesso rate, con i moltiplicatori di adesso (stima prudente: in realtà crescono).</summary>
    public long? ScoreAtEnd { get; init; }
    /// <summary>QSO a fine contest continuando al rate medio.</summary>
    public int? QsosAtEndAverage { get; init; }
}

/// <summary>Esito del confronto con un obiettivo (QSO o punteggio).</summary>
public sealed record TargetResult(bool IsScore, long Target, long Current, long Missing, double? NeededRate, double? NeededQsos, bool Reached);

/// <summary>
/// Statistiche del rate di un log (finestra «Andamento del rate»): rate su ultimi N QSO e ultimi N minuti, migliori
/// finestre di 60 e 10 minuti, QSO per ora UTC (per banda, modo, run / S&amp;P) con i cumulati, tabelle per banda e modo,
/// proiezione a fine contest. Classe pura: nessuna dipendenza dall'interfaccia, il tempo «adesso» si passa da fuori.
/// I doppi non contano (né nel rate né nelle tabelle).
/// </summary>
public sealed class RateStats
{
    public int TotalQsos { get; private set; }
    public long TotalPoints { get; private set; }
    public RateValue Last10Qsos { get; private set; } = RateValue.None;
    public RateValue Last100Qsos { get; private set; } = RateValue.None;
    public RateValue Last60Min { get; private set; } = RateValue.None;
    public RateValue Last10Min { get; private set; } = RateValue.None;
    public RateValue Best60Min { get; private set; } = RateValue.None;
    public RateValue Best10Min { get; private set; } = RateValue.None;
    public List<HourBucket> Hours { get; } = new();
    public List<GroupStats> ByBand { get; } = new();
    public List<GroupStats> ByMode { get; } = new();
    public Projection? Projection { get; private set; }
    public DateTime StartUtc { get; private set; }
    public DateTime? EndUtc { get; private set; }

    /// <summary>Gruppo del modo per le statistiche: SSB comprende FM e AM; gli altri restano col loro nome.</summary>
    public static string ModeKey(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? "SSB" : m.ToString();

    /// <summary>
    /// Calcola tutto. <paramref name="startUtc"/>: inizio del contest (null = ora intera del primo QSO);
    /// <paramref name="durationHours"/>: durata del regolamento (null = sconosciuta, niente proiezione a fine gara);
    /// <paramref name="score"/>: punteggio attuale (per la proiezione); <paramref name="scoreAt"/>: punteggio del log fino
    /// a un istante (per la curva del punteggio; null = non calcolata).
    /// </summary>
    public static RateStats Compute(IEnumerable<Qso> log, DateTime nowUtc, DateTime? startUtc = null, double? durationHours = null,
        long? score = null, Func<DateTime, long>? scoreAt = null, IReadOnlyList<string>? bandOrder = null)
    {
        var r = new RateStats();
        var qs = log.Where(q => !q.IsDupe).OrderBy(q => q.TimeUtc).ToList();
        r.TotalQsos = qs.Count;
        r.TotalPoints = qs.Sum(q => (long)q.Points);
        var times = qs.Select(q => q.TimeUtc).ToList();

        r.Last10Qsos = LastN(times, 10, nowUtc);
        r.Last100Qsos = LastN(times, 100, nowUtc);
        r.Last60Min = LastMinutes(times, 60, nowUtc);
        r.Last10Min = LastMinutes(times, 10, nowUtc);
        r.Best60Min = Best(times, 60);
        r.Best10Min = Best(times, 10);

        var start = startUtc ?? (qs.Count > 0 ? FloorHour(qs[0].TimeUtc) : FloorHour(nowUtc));
        r.StartUtc = start;
        r.EndUtc = durationHours is > 0 ? start.AddHours(durationHours.Value) : null;

        // ore: dalla prima ora del contest all'ultima con QSO (o all'ora attuale se il contest è in corso)
        if (qs.Count > 0)
        {
            var lastHour = FloorHour(qs[^1].TimeUtc);
            var nowHour = FloorHour(nowUtc);
            if (nowHour > lastHour && (r.EndUtc == null || nowUtc < r.EndUtc)) lastHour = nowHour;
            var firstHour = FloorHour(start < qs[0].TimeUtc ? start : qs[0].TimeUtc);
            int i = 0, cum = 0; long cumPts = 0;
            for (var h = firstHour; h <= lastHour; h = h.AddHours(1))
            {
                var b = new HourBucket { HourUtc = h, Index = (int)Math.Floor((h - start).TotalHours) };
                var end = h.AddHours(1);
                for (; i < qs.Count && qs[i].TimeUtc < end; i++)
                {
                    var q = qs[i];
                    b.Qsos++; b.Points += q.Points; b.Mults += q.NewMults.Count;
                    if (q.IsRun) b.Run++; else b.SearchPounce++;
                    b.ByBand[q.Band] = b.ByBand.GetValueOrDefault(q.Band) + 1;
                    var mk = ModeKey(q.Mode);
                    b.ByMode[mk] = b.ByMode.GetValueOrDefault(mk) + 1;
                }
                cum += b.Qsos; cumPts += b.Points;
                b.CumQsos = cum; b.CumPoints = cumPts;
                if (scoreAt != null) b.CumScore = scoreAt(end < nowUtc ? end : nowUtc);
                r.Hours.Add(b);
            }
        }

        var hourAgo = nowUtc.AddMinutes(-60);
        List<GroupStats> Groups(Func<Qso, string> key, IEnumerable<string>? order)
        {
            var g = qs.GroupBy(key, StringComparer.OrdinalIgnoreCase).Select(x => new GroupStats(x.Key, x.Count(), x.Sum(q => (long)q.Points),
                x.Sum(q => q.NewMults.Count), qs.Count == 0 ? 0 : 100.0 * x.Count() / qs.Count, x.Count(q => q.TimeUtc > hourAgo && q.TimeUtc <= nowUtc))).ToList();
            var ord = order?.ToList();
            return ord == null ? g.OrderByDescending(x => x.Qsos).ToList()
                : g.OrderBy(x => { int k = ord.FindIndex(o => o.Equals(x.Key, StringComparison.OrdinalIgnoreCase)); return k < 0 ? int.MaxValue : k; }).ThenByDescending(x => x.Qsos).ToList();
        }
        r.ByBand.AddRange(Groups(q => q.Band, bandOrder ?? Band.All.Select(b => b.Name)));
        r.ByMode.AddRange(Groups(q => ModeKey(q.Mode), Enum.GetValues<Mode>().Select(ModeKey).Distinct()));
        r.Projection = Project(r.TotalQsos, score ?? r.TotalPoints, r.Last60Min.PerHour, start, r.EndUtc, nowUtc);
        return r;
    }

    public static DateTime FloorHour(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, 0, 0, DateTimeKind.Utc);

    /// <summary>Rate degli ultimi <paramref name="n"/> QSO: quanti diviso il tempo dal più vecchio di essi ad adesso (almeno un minuto).
    /// Con meno di due QSO il rate è zero. Stessa formula della barra di stato.</summary>
    public static RateValue LastN(IReadOnlyList<DateTime> sortedTimes, int n, DateTime nowUtc)
    {
        if (sortedTimes.Count < 2) return RateValue.None;
        int k = Math.Min(n, sortedTimes.Count);
        var from = sortedTimes[^k];
        var span = Math.Max((nowUtc - from).TotalHours, 1.0 / 60);
        return new RateValue(k, k / span, from, nowUtc);
    }

    /// <summary>QSO negli ultimi <paramref name="minutes"/> minuti (estremo vecchio escluso), riportati all'ora.</summary>
    public static RateValue LastMinutes(IReadOnlyList<DateTime> sortedTimes, int minutes, DateTime nowUtc)
    {
        var from = nowUtc.AddMinutes(-minutes);
        int c = sortedTimes.Count(t => t > from && t <= nowUtc);
        return new RateValue(c, c * 60.0 / minutes, from, nowUtc);
    }

    /// <summary>Migliore finestra mobile di <paramref name="minutes"/> minuti: il maggior numero di QSO in un intervallo
    /// lungo meno di tanti minuti (finestra che finisce su un QSO). A parità vale la prima.</summary>
    public static RateValue Best(IReadOnlyList<DateTime> sortedTimes, int minutes)
    {
        if (sortedTimes.Count == 0) return RateValue.None;
        var w = TimeSpan.FromMinutes(minutes);
        int best = 0, bestEnd = 0, lo = 0;
        for (int hi = 0; hi < sortedTimes.Count; hi++)
        {
            while (sortedTimes[hi] - sortedTimes[lo] >= w) lo++;
            int c = hi - lo + 1;
            if (c > best) { best = c; bestEnd = hi; }
        }
        var to = sortedTimes[bestEnd];
        return new RateValue(best, best * 60.0 / minutes, to - w, to);
    }

    /// <summary>Proiezione a fine contest: al rate degli ultimi 60 minuti e al rate medio. Il punteggio si allunga con i
    /// punti per QSO di adesso, a moltiplicatori fermi.</summary>
    public static Projection Project(int qsos, long score, double currentRate, DateTime startUtc, DateTime? endUtc, DateTime nowUtc)
    {
        var elapsed = Math.Max(0, ((endUtc is { } e && nowUtc > e ? e : nowUtc) - startUtc).TotalHours);
        double avg = elapsed > 1.0 / 60 ? qsos / elapsed : 0;
        double? left = endUtc is { } end ? Math.Max(0, (end - nowUtc).TotalHours) : null;
        int? atEnd = left is double l ? qsos + (int)Math.Round(currentRate * l) : null;
        int? atEndAvg = left is double l2 ? qsos + (int)Math.Round(avg * l2) : null;
        long? scoreEnd = atEnd is int n && qsos > 0 ? (long)Math.Round((double)score * n / qsos) : null;
        return new Projection
        {
            StartUtc = startUtc, EndUtc = endUtc, HoursLeft = left, ElapsedHours = elapsed, AverageRate = avg, CurrentRate = currentRate,
            QsosAtEnd = atEnd, QsosAtEndAverage = atEndAvg, ScoreAtEnd = scoreEnd,
        };
    }

    /// <summary>
    /// Confronto con un obiettivo. Per i QSO: quanti mancano e a che rate bisogna andare nelle ore che restano.
    /// Per il punteggio: i QSO che servono con i punti per QSO di adesso (moltiplicatori fermi), e il rate necessario.
    /// </summary>
    public static TargetResult Target(bool isScore, long target, int qsos, long score, double? hoursLeft)
    {
        long current = isScore ? score : qsos;
        long missing = Math.Max(0, target - current);
        bool reached = current >= target;
        double? neededQsos;
        if (!isScore) neededQsos = missing;
        else neededQsos = reached ? 0 : qsos > 0 && score > 0 ? Math.Ceiling(missing * (double)qsos / score) : null;
        double? rate = reached ? 0 : hoursLeft is > 0 && neededQsos is double nq ? nq / hoursLeft.Value : null;
        return new TargetResult(isScore, target, current, missing, rate, neededQsos, reached);
    }

    /// <summary>QSO cumulati per ora trascorsa dall'inizio (per confrontare due log dello stesso contest, anche di anni diversi):
    /// elemento i = QSO fatti entro la fine dell'ora i. <paramref name="startUtc"/> null = ora intera del primo QSO.</summary>
    public static List<(int Index, int CumQsos, long CumPoints)> CumulativeByElapsedHour(IEnumerable<Qso> log, DateTime? startUtc = null, double? durationHours = null)
    {
        var qs = log.Where(q => !q.IsDupe).OrderBy(q => q.TimeUtc).ToList();
        var res = new List<(int, int, long)>();
        if (qs.Count == 0) return res;
        var start = startUtc ?? FloorHour(qs[0].TimeUtc);
        int hours = (int)Math.Ceiling((qs[^1].TimeUtc - start).TotalHours + 1e-9);
        if (durationHours is > 0) hours = Math.Max(hours, (int)Math.Ceiling(durationHours.Value));
        int i = 0, cum = 0; long pts = 0;
        for (int h = 0; h < Math.Max(1, hours); h++)
        {
            var end = start.AddHours(h + 1);
            for (; i < qs.Count && qs[i].TimeUtc < end; i++) { cum++; pts += qs[i].Points; }
            if (i >= qs.Count && h >= hours) break;
            res.Add((h, cum, pts));
        }
        return res;
    }
}
