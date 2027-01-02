// YA-CONTEST — GPL-3.0-or-later
// Fine della gara: conto alla rovescia nell'ultimo quarto d'ora e QSO fatti dopo, che restano nel log ma valgono 0.
// Solo dove durata, ora e data sono certe: altrimenti non si scrive niente e i punti restano quelli di sempre.
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class ContestEnd
{
    /// <summary>Minuti prima della fine da cui si vede il conto.</summary>
    public const int ShowMinutes = 15;
    /// <summary>Un QSO fatto entro tante ore dalla fine è «dopo la fine»; più tardi è un'altra serata o un QSO fuori gara qualsiasi.</summary>
    public const int LateHours = 12;

    public const string Over = "GARA FINITA";

    readonly ContestDefinition _def;
    readonly string _category;
    readonly (DateTime Start, DateTime End)? _chosen;   // inizio scelto dall'operatore
    readonly TimeSpan _start;
    readonly int _days;
    readonly ConcurrentDictionary<DateTime, (DateTime Start, DateTime End)?> _editions = new();

    ContestEnd(ContestDefinition def, string category, TimeLimits lim, (DateTime, DateTime)? chosen)
    {
        _def = def; _category = category; _chosen = chosen; _start = lim.StartTimeOfDay ?? default;
        _days = (int)Math.Ceiling((lim.DurationHours + LateHours) / 24);
    }

    /// <summary>Null se la fine non è certa: niente durata, ora d'inizio dedotta da un testo con più orari (tappe, ora locale), log di
    /// stazione, attività di più giorni.</summary>
    public static ContestEnd? For(ContestDefinition def, string? category, DateTime? startOverrideUtc = null)
    {
        if (def.IsStationLog) return null;
        var lim = TimeLimits.For(def, category ?? "");
        if (lim.DurationHours is <= 0 or > 96) return null;
        if (startOverrideUtc is DateTime o) return new(def, category ?? "", lim, (o, o.AddHours(lim.DurationHours)));
        return SureTimes(def, lim) ? new(def, category ?? "", lim, null) : null;
    }

    static readonly Regex TimeRx = new(@"(?<![\d/.])([01]\d|2[0-3])[:.]([0-5]\d)(?!\d)|(?<!\d)([01]\d|2[0-3])([0-5]\d)(?=\s*(?:Z|UTC)|[–-]\d{4}\s*(?:Z|UTC))", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>L'ora d'inizio è scritta apposta nella definizione, o nel testo delle date ci sono solo quell'ora e la sua fine.</summary>
    static bool SureTimes(ContestDefinition def, TimeLimits lim)
    {
        if (lim.StartTimeOfDay is not TimeSpan start) return false;
        if (!string.IsNullOrWhiteSpace(def.Rules?.Timing?.StartTimeUtc)) return true;
        if (Regex.IsMatch(def.When, @"\bor[ae]\s+(?:local|di\s|[a-z]+(?:se|ca|na)\b)|solar[ei]|legale|inverno|estate", RegexOptions.IgnoreCase)) return false;
        var end = start + TimeSpan.FromHours(lim.DurationHours);
        return TimeRx.Matches(def.When).All(m =>
        {
            var g = m.Groups[1].Success ? (m.Groups[1], m.Groups[2]) : (m.Groups[3], m.Groups[4]);
            double min = int.Parse(g.Item1.Value) * 60 + int.Parse(g.Item2.Value);
            return min == start.TotalMinutes || min == end.TotalMinutes % 1440 || min == (end.TotalMinutes + 1439) % 1440;   // «13:59» = fino alle 14:00
        });
    }

    /// <summary>L'edizione cominciata quel giorno, se il calendario ne ha una.</summary>
    (DateTime Start, DateTime End)? Edition(DateTime day) => _editions.GetOrAdd(day, d =>
    {
        try
        {
            var on = DateOnly.FromDateTime(d);
            if (ContestDates.Next(_def, on) is not { Kind: DateKind.Published or DateKind.Computed } c || c.Start != on) return null;
            return ContestPeriod.Find(_def, _category, new[] { new Qso { TimeUtc = DateTime.SpecifyKind(d + _start, DateTimeKind.Utc) } });
        }
        catch (ArgumentException) { return null; }
    });

    /// <summary>L'edizione in corso a quell'ora, o quella finita da meno di <see cref="LateHours"/> ore.</summary>
    (DateTime Start, DateTime End)? Near(DateTime utc)
    {
        if (_chosen is { } c) return utc >= c.Start && utc < c.End.AddHours(LateHours) ? c : null;
        (DateTime Start, DateTime End)? ended = null;
        for (int k = 0; k <= _days; k++)
            if (Edition(utc.Date.AddDays(-k)) is { } e && utc >= e.Start)
            {
                if (utc < e.End) return e;
                if (utc < e.End.AddHours(LateHours) && (ended == null || e.End > ended.Value.End)) ended = e;
            }
        return ended;
    }

    /// <summary>Quando è finita la gara, se a quell'ora è già finita; null se è in corso o non c'entra. Alle 14:00:00 di una gara che
    /// finisce alle 14:00 è già finita.</summary>
    public DateTime? EndedBefore(DateTime utc) => utc.Ticks > 0 && Near(utc) is { } e && utc >= e.End ? e.End : null;

    /// <summary>«Fine fra 12 min» negli ultimi 15 minuti, poi «GARA FINITA»; "" nel resto del tempo.</summary>
    public string Text(DateTime nowUtc)
    {
        if (Near(nowUtc) is not { } e) return "";
        if (nowUtc >= e.End) return Over;
        var left = e.End - nowUtc;
        return left.TotalMinutes > ShowMinutes ? "" : $"Fine fra {Math.Ceiling(left.TotalMinutes):0} min";
    }
}
