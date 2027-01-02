// YA-CONTEST — GPL-3.0-or-later
// Categorie a ore (Trofeo ARI 59/60, Marconi 59, IARU 6H): le ore che contano partono dal primo QSO e non si scelgono, con le pause
// che la categoria ammette. I QSO fatti dopo restano nel log e valgono 0. Vale solo per le categorie che nella definizione hanno
// «countFirstHours»; le altre contano tutto il log come prima.
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Le ore che contano su ogni banda, secondo la sezione scelta lì.</summary>
public sealed class CountedHours
{
    sealed record Rule(double Minutes, int MinOff, int? MaxOff, bool Consecutive, bool PerBand);

    readonly Dictionary<string, Rule> _bands = new(StringComparer.OrdinalIgnoreCase);
    readonly Func<Qso, DateTime> _start;

    CountedHours(Func<Qso, DateTime> start) => _start = start;

    /// <summary>Null se nessuna banda è in una categoria a ore che il regolamento conta dal primo QSO.</summary>
    /// <param name="category">Categoria Cabrillo o sezione EDI.</param>
    public static CountedHours? For(ContestDefinition def, string? category, string? section = null, IReadOnlyDictionary<string, string>? bandSections = null, DateTime? startOverrideUtc = null)
    {
        if (def.Rules?.Categories.Any(c => c.CountFirstHours != null) != true) return null;
        var cat = $"{section} {category}".Trim();
        var lim = TimeLimits.For(def, cat);
        // l'inizio della gara divide le edizioni (e le prove fatte prima) dentro lo stesso log
        DateTime Start(Qso q)
        {
            if (ContestRounds.Any(def) && ContestPeriod.InRounds(def, q.Band, q.TimeUtc, startOverrideUtc, false) is { } r && r.Start <= q.TimeUtc) return r.Start;
            if (startOverrideUtc is DateTime o) return q.TimeUtc < o ? DateTime.MinValue : o;
            if (ContestRounds.Any(def)) return DateTime.MinValue;
            return lim.StartIsSure && lim.DurationHours is > 0 and <= 24 ? lim.LastStart(q.TimeUtc) ?? DateTime.MinValue : DateTime.MinValue;
        }
        var h = new CountedHours(Start);
        foreach (var b in def.Bands)
            if (EdiSections.Of(def, section ?? "", cat, bandSections, b).Rule is { CountFirstHours: { } per, MaxOperatingHours: double max } r)
                h._bands[b] = new Rule(max * 60, r.MinOffTimeMinutes ?? def.Rules!.Timing?.MinOffTimeMinutes ?? TimeLimits.DefaultMinOffMinutes, r.MaxOffPeriods ?? r.MaxOperatingPeriods - 1, r.ConsecutiveHours, per != "log");
        return h._bands.Count > 0 ? h : null;
    }

    /// <summary>Ore ammesse su una banda, null se lì contano tutte.</summary>
    public double? HoursOn(string band) => _bands.TryGetValue(band, out var r) ? r.Minutes / 60 : null;

    public Clock NewClock() => new(this);

    /// <summary>QSO validi oltre le ore ammesse. Gli X-QSO non aprono il conto; i doppi fanno correre le ore ma non risultano.</summary>
    public HashSet<Qso> Late(IEnumerable<Qso> log)
    {
        var c = NewClock();
        return log.Where(q => !q.XQso).OrderBy(q => q.TimeUtc).Where(c.Add).Where(q => q.Counts).ToHashSet();
    }

    /// <summary>Il conto delle ore, un QSO alla volta in ordine di tempo: quello che è già deciso non cambia coi QSO dopo.</summary>
    public sealed class Clock
    {
        readonly record struct State(DateTime From, DateTime Last, double Used, int Offs, bool Over);
        readonly CountedHours _h;
        readonly Dictionary<(string, DateTime), State> _st = new();

        internal Clock(CountedHours h) => _h = h;

        /// <summary>Registra il QSO; vero se è oltre le ore ammesse.</summary>
        public bool Add(Qso q) => Step(q, true);

        /// <summary>Un QSO fatto adesso sarebbe oltre le ore ammesse?</summary>
        public bool IsLate(Qso q) => Step(q, false);

        bool Step(Qso q, bool keep)
        {
            if (!_h._bands.TryGetValue(q.Band, out var r)) return false;
            var t = q.TimeUtc.AddTicks(-(q.TimeUtc.Ticks % TimeSpan.TicksPerMinute));
            var key = (r.PerBand ? q.Band.ToUpperInvariant() : "", _h._start(q));
            if (!_st.TryGetValue(key, out var s)) s = new State(t, t, 0, 0, false);
            else if (!s.Over && !r.Consecutive && (t - s.Last).TotalMinutes >= r.MinOff && (r.MaxOff is not int m || s.Offs < m))
                s = new State(t, t, s.Used + (s.Last - s.From).TotalMinutes + 1, s.Offs + 1, false);   // la prima pausa abbastanza lunga non si conta
            bool late = s.Over || s.Used + (t - s.From).TotalMinutes >= r.Minutes;
            if (keep) _st[key] = s with { Last = t > s.Last ? t : s.Last, Over = late };
            return late;
        }
    }
}
