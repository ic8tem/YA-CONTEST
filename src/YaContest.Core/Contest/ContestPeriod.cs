// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Inizio e fine dell'edizione del contest a cui appartiene un log, e scadenza d'invio.</summary>
public static class ContestPeriod
{
    /// <summary>
    /// L'edizione nella data del calendario (<see cref="ContestDates"/>) se comprende almeno metà dei QSO, altrimenti quella che ne
    /// comprende di più: così qualche QSO di prova della sera prima, o fatto dopo la fine, non sposta l'inizio. Null se la
    /// definizione non dà la durata o l'ora d'inizio.
    /// </summary>
    public static (DateTime Start, DateTime End)? Find(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime? startOverrideUtc = null)
    {
        var lim = TimeLimits.For(def, category);
        if (lim.DurationHours <= 0 || log.Count == 0) return null;
        if (startOverrideUtc is DateTime o) return (o, o.AddHours(lim.DurationHours));
        if (lim.StartTimeOfDay is not TimeSpan tod) return null;
        DateOnly cal = default;
        try { cal = ContestDates.Next(def, DateOnly.FromDateTime(log.Min(q => q.TimeUtc))) is { Kind: DateKind.Published or DateKind.Computed } d ? d.Start : default; } catch (ArgumentException) { }
        int back = (int)Math.Ceiling(lim.DurationHours / 24);
        int In(DateTime s) => log.Count(q => q.TimeUtc >= s && q.TimeUtc < s.AddHours(lim.DurationHours));
        var start = log.Select(q => q.TimeUtc.Date).Distinct().SelectMany(d => Enumerable.Range(0, back + 1).Select(k => DateTime.SpecifyKind(d.AddDays(-k) + tod, DateTimeKind.Utc))).Distinct()
            .OrderByDescending(s => DateOnly.FromDateTime(s) == cal && In(s) * 2 >= log.Count).ThenByDescending(In).ThenByDescending(s => s).First();
        return (start, start.AddHours(lim.DurationHours));
    }

    /// <summary>
    /// La gara è in corso adesso (o finita da meno di <paramref name="after"/>)? Si guardano la data del calendario e i QSO recenti,
    /// non l'edizione con più QSO: un log può tenere più serate. Null se la definizione non dà durata o date.
    /// </summary>
    public static bool? Running(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, TimeSpan after, DateTime? startOverrideUtc = null)
    {
        var lim = TimeLimits.For(def, category);
        if (lim.DurationHours <= 0) return null;
        bool In(DateTime s) => nowUtc >= s && nowUtc < s.AddHours(lim.DurationHours) + after;
        if (startOverrideUtc is DateTime o) return In(o);
        if (lim.StartTimeOfDay is not TimeSpan tod) return null;
        bool dated = false;
        try
        {
            var first = DateOnly.FromDateTime(nowUtc - after).AddDays(-(int)Math.Ceiling(lim.DurationHours / 24));
            if (ContestDates.Next(def, first) is { Kind: DateKind.Published or DateKind.Computed } d)
            {
                dated = true;
                if (In(DateTime.SpecifyKind(d.Start.ToDateTime(TimeOnly.MinValue) + tod, DateTimeKind.Utc))) return true;
            }
        }
        catch (ArgumentException) { }
        var recent = log.Where(q => q.TimeUtc > nowUtc - after - TimeSpan.FromHours(lim.DurationHours) && q.TimeUtc <= nowUtc.AddHours(1)).ToList();
        if (recent.Count > 0) return Find(def, category, recent) is { } p ? In(p.Start) : null;
        return dated || log.Count > 0 ? false : null;
    }

    /// <summary>Il punteggio online parte da solo fino a tante ore dopo la fine della gara.</summary>
    public const int ScoreHoursAfterEnd = 6;

    /// <summary>Il punteggio online si manda da solo adesso? Solo in gara e per qualche ora dopo; se le date non si sanno, sempre.</summary>
    public static bool AutoScore(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null) =>
        Running(def, category, log, nowUtc, TimeSpan.FromHours(ScoreHoursAfterEnd), startOverrideUtc) != false;

    /// <summary>Ultimo minuto per mandare il log (fine del contest 24:00 e 2 giorni = 23:59 di due giorni dopo); null se il regolamento non lo dice.</summary>
    public static DateTime? Deadline(ContestDefinition def, DateTime endUtc) =>
        def.Rules?.Submission?.DeadlineDays is int d ? endUtc.AddDays(d).AddMinutes(-1) : null;
}
