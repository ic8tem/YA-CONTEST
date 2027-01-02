// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>QSO di prova fatti poco prima dell'inizio del contest: all'ora d'inizio si propone di archiviarli e ripartire da 001.</summary>
public static class PreContestQsos
{
    /// <summary>La domanda si fa entro questo tempo dall'inizio.</summary>
    public static readonly TimeSpan AskWithin = TimeSpan.FromMinutes(10);
    /// <summary>I QSO di prova sono pochi e recenti: con di più è un contest già in corso (es. il secondo giorno) e non si chiede nulla.</summary>
    public static readonly TimeSpan MaxLead = TimeSpan.FromHours(3);
    public const int MaxCount = 30;

    /// <summary>Inizio appena scattato e numero di QSO di prova, o null se non c'è niente da chiedere.</summary>
    /// <param name="startOverrideUtc">Inizio scelto dall'operatore (finestra «Ore di attività e pause»): vale più dell'ora del regolamento.</param>
    public static (DateTime StartUtc, int Count)? Find(TimeSpan? startTimeOfDay, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null) =>
        From(startOverrideUtc ?? new TimeLimits { StartTimeOfDay = startTimeOfDay }.LastStart(nowUtc), log, nowUtc);

    /// <summary>
    /// Come sopra, con l'ora d'inizio giusta per la tappa e la stagione di adesso. Nei contest a tornate è quella della banda dell'ultimo
    /// QSO, e solo nei giorni di gara: alle 12 del Lazio cominciano i 432, ma i QSO a 144 della mattina sono veri.
    /// </summary>
    public static (DateTime StartUtc, int Count)? FindAt(ContestDefinition def, string category, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        if (log.Count == 0) return null;
        if (startOverrideUtc != null || !ContestRounds.Any(def)) return From(startOverrideUtc ?? TimeLimits.For(def, category).LastStart(nowUtc), log, nowUtc);
        var band = log.MaxBy(q => q.TimeUtc)!.Band;
        // banda che oggi non è in gara (prove fatte su un'altra): la tornata di adesso
        bool today = ContestRounds.Starting(def, DateOnly.FromDateTime(nowUtc), band).Any();
        var start = today ? ContestPeriod.ForQso(def, category, log, new Qso { Band = band, TimeUtc = nowUtc })?.Start : ContestRounds.Now(def, nowUtc)?.Start;
        return log.Any(q => q.TimeUtc < start && ContestRounds.For(def, q) != null) ? null : From(start, log, nowUtc);
    }

    static (DateTime StartUtc, int Count)? From(DateTime? startUtc, IReadOnlyCollection<Qso> log, DateTime nowUtc)
    {
        if (startUtc is not DateTime start || nowUtc < start || nowUtc - start > AskWithin || log.Count == 0) return null;
        if (log.Min(q => q.TimeUtc) < start - MaxLead) return null;
        int n = log.Count(q => q.TimeUtc < start);
        return n is > 0 and <= MaxCount ? (start, n) : null;
    }
}
