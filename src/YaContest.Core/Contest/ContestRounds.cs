// YA-CONTEST — GPL-3.0-or-later
// Contest a tornate: ogni banda (o stagione) ha il suo orario. Romagna: 144 il 3 gennaio 09-14, 432 il 6 febbraio 09-14, SHF il 7
// febbraio 09-15. Le tornate stanno nella definizione (rules.timing.rounds); qui si trova quella di un QSO, di un log o di adesso.
using System.Globalization;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una tornata: che bande, quando comincia e quanto dura. Le condizioni assenti valgono per tutto.</summary>
public sealed class ContestRound
{
    /// <summary>Nome della gara, se ne ha uno suo (Trofeo ARI: «Contest Lario»): va nell'intestazione EDI.</summary>
    public string Name { get; set; } = "";
    /// <summary>Bande della tornata; vuoto = tutte quelle del contest.</summary>
    public List<string> Bands { get; set; } = new();
    /// <summary>Giorni d'inizio «aaaa-MM-gg»: la tornata vale solo in quelli (date scritte nel regolamento di un anno).</summary>
    public List<string> Dates { get; set; } = new();
    /// <summary>Mesi in cui vale l'orario (IAC: 17-21 da aprile a ottobre, 18-22 da novembre a marzo).</summary>
    public List<int> Months { get; set; } = new();
    /// <summary>Giorno della settimana, in inglese (Saturday…).</summary>
    public string? Weekday { get; set; }
    /// <summary>Quale di quei giorni del mese: 1 = il primo martedì, 2 = il secondo… Null = tutti.</summary>
    public int? Nth { get; set; }
    /// <summary>Ora d'inizio UTC «HH:mm».</summary>
    public string StartTimeUtc { get; set; } = "";
    public double DurationHours { get; set; }

    internal TimeSpan Start => TimeSpan.ParseExact(StartTimeUtc, @"hh\:mm", CultureInfo.InvariantCulture);
    internal bool HasBand(string band) => Bands.Count == 0 || Bands.Contains(band, StringComparer.OrdinalIgnoreCase);
    internal bool Fits(DateOnly d) => (Dates.Count == 0 || Dates.Contains(d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))
        && (Months.Count == 0 || Months.Contains(d.Month)) && (string.IsNullOrEmpty(Weekday) || Weekday.Equals(d.DayOfWeek.ToString(), StringComparison.OrdinalIgnoreCase))
        && (Nth == null || Nth == (d.Day - 1) / 7 + 1);
    internal RoundPeriod On(DateOnly d) { var s = d.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) + Start; return new(this, s, s.AddHours(DurationHours)); }
}

/// <summary>Una tornata in un giorno preciso (fine esclusa).</summary>
public sealed record RoundPeriod(ContestRound Round, DateTime Start, DateTime End)
{
    public bool Has(DateTime t) => t >= Start && t < End;
}

public static class ContestRounds
{
    public static IReadOnlyList<ContestRound> Of(ContestDefinition def) => def.Rules?.Timing?.Rounds ?? (IReadOnlyList<ContestRound>)Array.Empty<ContestRound>();
    public static bool Any(ContestDefinition def) => Of(def).Count > 0;

    /// <summary>Bande (nomi interni) di una categoria: quella scritta («2M», «432»), l'elenco, o nessuna se vale per tutte.</summary>
    public static IReadOnlyList<string> BandsOf(CategoryRule? c)
    {
        if (c == null) return Array.Empty<string>();
        if (c.Bands.Count > 0) return c.Bands;
        var w = c.Band?.ToUpperInvariant();
        return string.IsNullOrEmpty(w) || w == "ALL" ? Array.Empty<string>()
            : w.Split('|').Select(x => Band.All.FirstOrDefault(b => x == b.Name.ToUpperInvariant() + "M" || x == b.CabrilloFreq.ToUpperInvariant())?.Name ?? "").Where(x => x.Length > 0).ToList();
    }

    /// <summary>Tornate che possono riguardare la categoria (tutte, se la categoria non dice la banda).</summary>
    internal static List<ContestRound> Of(ContestDefinition def, CategoryRule? cat)
    {
        var b = BandsOf(cat);
        return Of(def).Where(r => b.Count == 0 || b.Any(r.HasBand)).ToList();
    }

    static int Back(ContestDefinition def) => (int)Math.Ceiling(Of(def).Max(r => r.Start.TotalHours + r.DurationHours) / 24) - 1;

    /// <summary>Tornate che cominciano in un giorno su una banda: quelle con la data scritta vincono su quelle generiche.</summary>
    internal static IEnumerable<RoundPeriod> Starting(ContestDefinition def, DateOnly d, string? band)
    {
        var l = Of(def).Where(r => (band == null || r.HasBand(band)) && r.Fits(d)).ToList();
        return (l.Any(r => r.Dates.Count > 0) ? l.Where(r => r.Dates.Count > 0) : l).Select(r => r.On(d));
    }

    /// <summary>
    /// Ultima tornata cominciata su questa banda prima di <paramref name="t"/>, anche se è già finita: chi collega alle 14:04 in una gara
    /// che chiude alle 14:00 trova quella appena chiusa. Null se in quei giorni non ce n'è o il regolamento non dà l'orario.
    /// </summary>
    public static RoundPeriod? LastStarted(ContestDefinition def, string band, DateTime t)
    {
        if (!Any(def)) return null;
        for (int k = 0; k <= Math.Max(1, Back(def)); k++)   // almeno il giorno prima: alle 00:05 la serata finita alle 22 è sempre quella
            if (Starting(def, DateOnly.FromDateTime(t).AddDays(-k), band).Where(p => p.Start <= t).OrderByDescending(p => p.Start).FirstOrDefault() is { } p) return p;
        return null;
    }

    /// <summary>La tornata che contiene il QSO, null se è fuori orario.</summary>
    public static RoundPeriod? For(ContestDefinition def, Qso q) => LastStarted(def, q.Band, q.TimeUtc) is { } p && p.Has(q.TimeUtc) ? p : null;

    /// <summary>Tornate fatte in un log, in ordine di tempo, con i loro QSO.</summary>
    public static List<(RoundPeriod Period, List<Qso> Qsos)> Played(ContestDefinition def, IEnumerable<Qso> log) => !Any(def) ? new() :
        log.Select(q => (Q: q, P: For(def, q))).Where(x => x.P != null).GroupBy(x => (x.P!.Round, x.P.Start)).OrderBy(g => g.Key.Start)
            .Select(g => (g.First().P!, g.Select(x => x.Q).ToList())).ToList();

    /// <summary>Tornata in corso adesso (o finita da meno di <paramref name="after"/>) secondo il calendario, senza guardare il log.</summary>
    public static RoundPeriod? Now(ContestDefinition def, DateTime nowUtc, TimeSpan after = default)
    {
        if (!Any(def)) return null;
        var found = new List<RoundPeriod>();
        for (int k = 0; k <= Back(def) + (int)Math.Ceiling(after.TotalDays); k++)
        {
            var d = DateOnly.FromDateTime(nowUtc).AddDays(-k);
            ContestDate c = default;
            try { c = ContestDates.Next(def, d); } catch (ArgumentException) { }
            bool inCalendar = c.Kind is DateKind.Published or DateKind.Computed && c.Start <= d && d <= c.End;
            found.AddRange(Of(def).Where(r => r.Fits(d) && (r.Dates.Count > 0 || inCalendar)).Select(r => r.On(d)).Where(p => nowUtc >= p.Start && nowUtc < p.End + after));
        }
        return found.OrderByDescending(p => p.Has(nowUtc)).ThenByDescending(p => p.Round.Dates.Count > 0).ThenByDescending(p => p.Start).FirstOrDefault();
    }

    /// <summary>
    /// Il log diviso per tornate, per contare ore e pause: limiti, inizio e QSO di ciascuna. I QSO fuori da ogni tornata vanno con quella
    /// che ne ha di più, così risultano fuori orario. Senza tornate, o con l'inizio scelto a mano, resta un pezzo solo. Se le ore si contano
    /// banda per banda (6H) c'è un pezzo per banda, e l'ultimo è quello dell'ultimo QSO.
    /// </summary>
    public static List<(TimeLimits Limits, DateTime? Start, IReadOnlyList<Qso> Qsos)> Split(ContestDefinition def, string category, IReadOnlyList<Qso> log, DateTime? startOverrideUtc = null)
    {
        // ore che valgono su una banda sola (Trofeo ARI 59): i QSO delle altre non c'entrano
        if (TimeLimits.For(def, category) is { CountFirst: true, Bands: { Count: > 0 } on } && log.Where(q => on.Contains(q.Band, StringComparer.OrdinalIgnoreCase)).ToList() is { Count: > 0 } mine) log = mine;
        if (TimeLimits.For(def, category).PerBand && log.Select(q => q.Band).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
            return log.GroupBy(q => q.Band, StringComparer.OrdinalIgnoreCase).SelectMany(g => Split(def, category, g.ToList(), startOverrideUtc)).OrderBy(p => p.Qsos.Max(q => q.TimeUtc)).ToList();
        var played = startOverrideUtc == null ? Played(def, log) : new();
        if (played.Count == 0) return new() { (TimeLimits.For(def, category), startOverrideUtc, log) };
        var stray = log.Except(played.SelectMany(p => p.Qsos)).ToList();
        played.MaxBy(p => p.Qsos.Count).Qsos.AddRange(stray);
        return played.Select(p => (TimeLimits.For(def, category, p.Period.Round), (DateTime?)p.Period.Start, (IReadOnlyList<Qso>)p.Qsos.OrderBy(q => q.TimeUtc).ToList())).ToList();
    }
}
