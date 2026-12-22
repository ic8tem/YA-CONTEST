// YA-CONTEST — GPL-3.0-or-later
// Porzioni di banda libere per chiamare CQ nella band map: centri distanti almeno «spazio minimo» da ogni spot.
namespace YaContest.Core.Contest;

public static class BandGaps
{
    /// <summary>Stato dello spot di una stazione che il regolamento non lascia collegare (Rules.Forbidden): in grigio nella band map.</summary>
    public const string NotWorkable = "non collegabile";

    /// <summary>
    /// Tratti liberi [da, a] in kHz fra <paramref name="lowKHz"/> e <paramref name="highKHz"/>, lontani almeno
    /// <paramref name="needKHz"/> da ogni spot. Contano TUTTI gli spot, qualunque sia lo stato: anche i doppi e quelli
    /// grigi delle stazioni non collegabili (ARRL DX da fuori W/VE) occupano la frequenza.
    /// </summary>
    public static List<(double FromKHz, double ToKHz)> Free(IEnumerable<double> spotKHz, double lowKHz, double highKHz, double needKHz)
    {
        var res = new List<(double, double)>();
        var busy = spotKHz.Where(f => f >= lowKHz && f <= highKHz).OrderBy(f => f).ToList();
        double from = lowKHz;
        foreach (var f in busy.Append(highKHz + needKHz))
        {
            double to = f - needKHz;
            if (to > from) res.Add((from, Math.Min(to, highKHz)));
            from = Math.Max(from, f + needKHz);
        }
        return res;
    }
}
