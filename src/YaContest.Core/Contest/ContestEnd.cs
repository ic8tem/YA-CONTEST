// YA-CONTEST — GPL-3.0-or-later
// Fine della gara: conto alla rovescia nell'ultimo quarto d'ora e QSO fatti dopo, che restano nel log ma valgono 0.
// L'orario è quello di ContestPeriod.ForQso, banda per banda: dove non è certo non si scrive niente e i punti restano quelli di sempre.
using System.Collections.Concurrent;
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
    readonly DateTime? _start;   // inizio scelto dall'operatore
    // ForQso rilegge il calendario: basta una volta per quarto d'ora e banda (le gare cominciano tutte a un quarto)
    readonly ConcurrentDictionary<(long, string), (DateTime Start, DateTime End)?> _periods = new();

    ContestEnd(ContestDefinition def, string category, DateTime? start) { _def = def; _category = category; _start = start; }

    /// <summary>Null se la fine non si può sapere mai: niente durata o ora d'inizio certa, log di stazione, attività di più giorni.</summary>
    public static ContestEnd? For(ContestDefinition def, string? category, DateTime? startOverrideUtc = null)
    {
        if (def.IsStationLog) return null;
        var lim = TimeLimits.For(def, category ?? "");
        if (!ContestRounds.Any(def) && (lim.DurationHours is <= 0 or > 96 || startOverrideUtc == null && !lim.StartIsSure)) return null;
        return new(def, category ?? "", startOverrideUtc);
    }

    /// <summary>I QSO fatti dopo la fine valgono 0 (scelta dell'operatore, uguale per log, confronti e controlli).</summary>
    public static bool LateCountsZero { get; set; } = true;

    /// <summary>La gara in corso a quell'ora su quella banda, o quella finita da meno di <see cref="LateHours"/> ore.</summary>
    (DateTime Start, DateTime End)? Near(DateTime utc, string band)
    {
        if (utc.Ticks <= 0) return null;
        (DateTime Start, DateTime End)? At(DateTime t) => ContestPeriod.ForQso(_def, _category, Array.Empty<Qso>(), new Qso { TimeUtc = t, Band = band }, _start);
        long step = (_start == null ? 15 : 1) * TimeSpan.TicksPerMinute, slot = utc.Ticks / step;   // l'inizio a mano può essere a un minuto qualsiasi
        var p = _periods.GetOrAdd((slot, band), _ => At(new DateTime(slot * step, DateTimeKind.Utc)));
        return p is { } e && utc >= e.Start && utc < e.End.AddHours(LateHours) ? e : null;
    }

    /// <summary>Quando è finita la gara su quella banda, se a quell'ora è già finita; null se è in corso o non c'entra. Alle 14:00:00 di una
    /// gara che finisce alle 14:00 è già finita.</summary>
    public DateTime? EndedBefore(DateTime utc, string band = "") => Near(utc, band) is { } e && utc >= e.End ? e.End : null;

    /// <summary>«Fine fra 12 min» negli ultimi 15 minuti, poi «GARA FINITA»; "" nel resto del tempo.</summary>
    public string Text(DateTime nowUtc, string band = "")
    {
        if (Near(nowUtc, band) is not { } e) return "";
        if (nowUtc >= e.End) return Over;
        var left = e.End - nowUtc;
        return left.TotalMinutes > ShowMinutes ? "" : $"Fine fra {Math.Ceiling(left.TotalMinutes):0} min";
    }
}
