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
        if (log.Count == 0) return null;
        var lim = LimitsAt(def, category, log, startOverrideUtc);
        if (startOverrideUtc == null && ContestRounds.Any(def))
            return ContestRounds.Played(def, log).OrderByDescending(p => p.Qsos.Count).ThenByDescending(p => p.Period.Start).Select(p => ((DateTime, DateTime)?)(p.Period.Start, p.Period.End)).FirstOrDefault();
        if (lim.DurationHours <= 0) return null;
        if (startOverrideUtc is DateTime o) return (o, o.AddHours(lim.DurationHours));
        if (lim.StartTimeOfDay == null) return null;
        DateOnly cal = default;
        try { cal = ContestDates.Next(def, DateOnly.FromDateTime(log.Min(q => q.TimeUtc))) is { Kind: DateKind.Published or DateKind.Computed } d ? d.Start : default; } catch (ArgumentException) { }
        int back = (int)Math.Ceiling(lim.DurationHours / 24);
        int In(DateTime s) => log.Count(q => q.TimeUtc >= s && q.TimeUtc < s.AddHours(lim.DurationHours));
        var start = log.Select(q => q.TimeUtc.Date).Distinct().SelectMany(d => Enumerable.Range(0, back + 1).SelectMany(k => lim.StartsOn(DateOnly.FromDateTime(d.AddDays(-k))))).Distinct()
            .OrderByDescending(s => DateOnly.FromDateTime(s) == cal && In(s) * 2 >= log.Count).ThenByDescending(In).ThenByDescending(s => s).First();
        return (start, start.AddHours(lim.DurationHours));
    }

    /// <summary>
    /// La tornata a cui si riferisce l'inizio scelto a mano: di quel giorno, quella con l'inizio più vicino. Le altre (Lazio: i 432 alle 12;
    /// Vecchiacchi: la domenica) restano dove sono. <paramref name="band"/> null = su qualunque banda; null se non è la sua, o se quel giorno non ce n'è.
    /// </summary>
    static RoundPeriod? ByHand(ContestDefinition def, DateTime startUtc, string? band = null)
    {
        var day = DateOnly.FromDateTime(startUtc);
        var near = def.Bands.SelectMany(b => ContestRounds.Starting(def, day, b)).OrderBy(p => (p.Start - startUtc).Duration()).ThenBy(p => p.Start).FirstOrDefault();
        return near == null || band == null ? near : ContestRounds.Starting(def, day, band).FirstOrDefault(p => p.Start == near.Start);
    }

    /// <summary>Periodo di una banda nei contest a tornate: la tornata cominciata prima di <paramref name="t"/>, spostata se l'operatore ne ha
    /// scelto l'inizio. <paramref name="sure"/>: solo nei giorni di gara, per data scritta o per il calendario.</summary>
    internal static (DateTime Start, DateTime End)? InRounds(ContestDefinition def, string band, DateTime t, DateTime? startOverrideUtc, bool sure)
    {
        var p = ContestRounds.LastStarted(def, band, t);
        if (sure && p != null && p.Round.Dates.Count == 0 && Edition(def, DateOnly.FromDateTime(p.Start)) == null) p = null;
        if (startOverrideUtc is DateTime s && ByHand(def, s, band) is { } h && (p == null || p.Start == h.Start || p.Start < h.Start && t >= s)) return (s, s.AddHours(h.Round.DurationHours));
        return p == null ? null : (p.Start, p.End);
    }

    /// <summary>Con l'inizio scelto a mano: la gara in corso adesso (o finita da meno di <paramref name="after"/>), quella spostata o un'altra tornata.</summary>
    internal static (DateTime Start, DateTime End)? ByHandNow(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, TimeSpan after, DateTime startUtc)
    {
        if (!ContestRounds.Any(def)) return null;
        if (LimitsAt(def, category, log, startUtc).DurationHours is > 0 and var h && nowUtc >= startUtc && nowUtc < startUtc.AddHours(h) + after) return (startUtc, startUtc.AddHours(h));
        return ContestRounds.Now(def, nowUtc, after) is { } n && n.Start != ByHand(def, startUtc)?.Start ? (n.Start, n.End) : null;
    }

    /// <summary>Con l'inizio scelto a mano la durata è quella della tornata di quel giorno.</summary>
    static TimeLimits LimitsAt(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime? startOverrideUtc)
    {
        if (startOverrideUtc is DateTime o && ContestRounds.Any(def))
            foreach (var b in log.GroupBy(q => q.Band).OrderByDescending(g => g.Count()).Select(g => g.Key).Concat(def.Bands))
                if (ByHand(def, o, b) is { } p) return TimeLimits.For(def, category, p.Round);
        return TimeLimits.For(def, category);
    }

    /// <summary>
    /// Periodo di gara in cui cade (o dopo il quale è stato fatto) un QSO, solo se il regolamento dà l'orario con certezza; null = non si sa,
    /// e allora non si può dire che un QSO è fuori orario. Nei contest a tornate è la tornata della sua banda, non quella con più QSO; negli
    /// altri l'edizione del calendario cominciata prima, e se il calendario non dice niente quella del log. È la regola di tutti: conto alla
    /// rovescia, punti a 0 dopo la fine (<see cref="ContestEnd"/>), controllo EDI, importazione.
    /// </summary>
    public static (DateTime Start, DateTime End)? ForQso(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, Qso q, DateTime? startOverrideUtc = null)
    {
        if (def.IsStationLog) return null;
        // «17–21 da aprile a ottobre» vale nelle serate del contest, non tutti i giorni; un inizio a mano in un giorno che la definizione non ha vale per tutto
        if (ContestRounds.Any(def) && (startOverrideUtc is not DateTime o || ByHand(def, o) != null)) return InRounds(def, q.Band, q.TimeUtc, startOverrideUtc, true);
        if (startOverrideUtc != null) return Find(def, category, new[] { q }, startOverrideUtc);
        var lim = TimeLimits.For(def, category);
        if (!lim.StartIsSure || lim.DurationHours <= 0) return null;
        for (int k = 0; k <= (int)Math.Ceiling(lim.DurationHours / 24); k++)
            if (DateOnly.FromDateTime(q.TimeUtc).AddDays(-k) is var d && lim.StartsOn(d).Where(s => s <= q.TimeUtc).Cast<DateTime?>().Max() is DateTime s && Edition(def, d)?.Start == d)
                return (s, s.AddHours(lim.DurationHours));
        return log.Count > 0 ? Find(def, category, log) : null;
    }

    /// <summary>L'edizione del calendario che comprende quel giorno, null se non ce n'è.</summary>
    static ContestDate? Edition(ContestDefinition def, DateOnly d)
    {
        try { return ContestDates.Next(def, d) is { Kind: DateKind.Published or DateKind.Computed } c && c.Start <= d && d <= c.End ? c : null; }
        catch (ArgumentException) { return null; }
    }

    /// <summary>
    /// Ultima tornata finita con dei QSO nel log (per la scadenza): un log può tenere più serate. Senza tornate, come <see cref="Find"/>.
    /// </summary>
    public static (DateTime Start, DateTime End)? LastEnded(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        if (startOverrideUtc == null && ContestRounds.Any(def))
            return ContestRounds.Played(def, log).Where(p => p.Period.End <= nowUtc).Select(p => ((DateTime, DateTime)?)(p.Period.Start, p.Period.End)).LastOrDefault();
        return Find(def, category, log, startOverrideUtc) is { } f && f.End <= nowUtc ? f : null;
    }

    /// <summary>
    /// La gara è in corso adesso (o finita da meno di <paramref name="after"/>)? Si guardano la data del calendario e i QSO recenti,
    /// non l'edizione con più QSO: un log può tenere più serate. Null se la definizione non dà durata o date.
    /// </summary>
    public static bool? Running(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, TimeSpan after, DateTime? startOverrideUtc = null)
    {
        if (startOverrideUtc == null && ContestRounds.Any(def))
            return ContestRounds.Now(def, nowUtc, after) != null || ContestRounds.Played(def, log).Any(p => nowUtc >= p.Period.Start && nowUtc < p.Period.End + after);
        var lim = LimitsAt(def, category, log, startOverrideUtc);
        if (lim.DurationHours <= 0) return null;
        bool In(DateTime s) => nowUtc >= s && nowUtc < s.AddHours(lim.DurationHours) + after;
        if (startOverrideUtc is DateTime o) return In(o) || ByHandNow(def, category, log, nowUtc, after, o) != null;
        if (lim.StartTimeOfDay == null) return null;
        bool dated = false;
        try
        {
            var first = DateOnly.FromDateTime(nowUtc - after).AddDays(-(int)Math.Ceiling(lim.DurationHours / 24));
            if (ContestDates.Next(def, first) is { Kind: DateKind.Published or DateKind.Computed } d)
            {
                dated = true;
                if (lim.StartsOn(d.Start).Any(In)) return true;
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

    /// <summary>Ultimo giorno in cui contest.ari.it accetta il log della gara cominciata a quest'ora; null se non si sa. Non allunga la
    /// scadenza del regolamento: si mostra accanto.</summary>
    public static DateOnly? RobotDeadline(ContestDefinition def, DateTime startUtc) =>
        def.Rules?.Submission?.RobotDeadlines.TryGetValue(startUtc.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), out var s) == true
            && DateOnly.TryParseExact(s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d) ? d : null;

    /// <summary>
    /// Entro quando va mandato quello che è finito: la scadenza più vicina non ancora passata fra le tornate dell'ultima edizione con QSO
    /// (giorni di fila), perché la banda del sabato scade prima di quella della domenica. Passate tutte, l'ultima. Con <paramref name="band"/>
    /// solo quella banda.
    /// </summary>
    public static (DateTime? Deadline, DateOnly? Robot) SendBy(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null, string? band = null)
    {
        if (band != null) log = log.Where(q => q.Band.Equals(band, StringComparison.OrdinalIgnoreCase)).ToList();
        if (LastEnded(def, category, log, nowUtc, startOverrideUtc) is not { } last) return (null, null);
        var ends = new List<(DateTime Start, DateTime End)> { last };
        if (startOverrideUtc == null)
            foreach (var p in ContestRounds.Played(def, log).Select(x => x.Period).Where(p => p.End <= nowUtc).OrderByDescending(p => p.Start))
                if (ends[^1].Start.Date - p.Start.Date <= TimeSpan.FromDays(1)) ends.Add((p.Start, p.End));
        var d = ends.Select(e => Deadline(def, e.End)).OfType<DateTime>().OrderBy(x => x).ToList();
        var r = ends.Select(e => RobotDeadline(def, e.Start)).OfType<DateOnly>().OrderBy(x => x).ToList();
        int i = d.FindIndex(x => x >= nowUtc), k = r.FindIndex(x => x >= DateOnly.FromDateTime(nowUtc));
        return (d.Count == 0 ? null : d[i < 0 ? ^1 : i], r.Count == 0 ? null : r[k < 0 ? ^1 : k]);
    }

    /// <summary>Ultimo minuto per mandare il log (fine del contest 24:00 e 2 giorni = 23:59 di due giorni dopo); con l'ora scritta nel
    /// regolamento, quell'ora dell'ultimo giorno («entro le 23:59 del mercoledì»); null se il regolamento non lo dice.</summary>
    public static DateTime? Deadline(ContestDefinition def, DateTime endUtc)
    {
        if (def.Rules?.Submission is not { DeadlineDays: int d } s) return null;
        return TimeSpan.TryParseExact(s.DeadlineTimeUtc, @"hh\:mm", System.Globalization.CultureInfo.InvariantCulture, out var t) ? endUtc.AddMinutes(-1).Date.AddDays(d) + t : endUtc.AddDays(d).AddMinutes(-1);
    }
}
