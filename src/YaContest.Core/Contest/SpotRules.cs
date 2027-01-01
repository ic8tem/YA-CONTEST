// YA-CONTEST — GPL-3.0-or-later
// Spot mandati al cluster: quale QSO segnalare quando il campo è vuoto, e dove il regolamento vieta di segnalarsi da soli.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class SpotRules
{
    /// <summary>Oltre questo tempo l'ultimo QSO non si segnala più: la stazione può essere già altrove.</summary>
    public static readonly TimeSpan LastQsoMaxAge = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Ultimo QSO di questa postazione, da segnalare con la SUA frequenza; altrimenti null e il motivo. <paramref name="mine"/>: in
    /// multi-operatore, vero per i QSO fatti qui.
    /// </summary>
    public static Qso? LastQso(IEnumerable<Qso> log, DateTime nowUtc, out string why, Func<Qso, bool>? mine = null)
    {
        why = "";
        // a pari ora vale l'ultimo scritto
        var q = log.Where(x => !x.XQso && x.Call.Trim().Length >= 3).Reverse().OrderByDescending(x => x.TimeUtc).FirstOrDefault(x => mine == null || mine(x));
        if (q == null) { why = "Scrivi il nominativo da segnalare"; return null; }
        var age = nowUtc - q.TimeUtc;
        if (age > LastQsoMaxAge || age < -TimeSpan.FromMinutes(2))
        {
            why = $"Spot non inviato: l'ultimo QSO ({q.Call}) non è degli ultimi {LastQsoMaxAge.TotalMinutes:0} minuti. Scrivi il nominativo nel campo";
            return null;
        }
        // l'inizio esatto della banda è il segnaposto dei QSO senza frequenza
        if (Band.FromKHz(q.FreqKHz) is not { } b || b.Name != q.Band || q.FreqKHz <= b.LowKHz)
        {
            why = $"Spot non inviato: la frequenza del QSO con {q.Call} non è nel log";
            return null;
        }
        return q;
    }

    /// <summary>Il regolamento vieta l'autospot in questo modo (<see cref="ContestRules.SelfSpotForbidden"/>: "*" = sempre).</summary>
    public static bool SelfSpotForbidden(ContestRules? rules, Mode mode)
    {
        var g = mode switch { Mode.CW => "CW", Mode.SSB or Mode.AM or Mode.FM => "SSB", _ => "DIGI" };
        return rules?.SelfSpotForbidden.Any(x => x == "*" || x.Equals(g, StringComparison.OrdinalIgnoreCase)) == true;
    }
}
