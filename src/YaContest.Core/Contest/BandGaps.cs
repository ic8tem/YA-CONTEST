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
    public static List<(double FromKHz, double ToKHz)> Free(IEnumerable<double> spotKHz, double lowKHz, double highKHz, double needKHz) =>
        Free(spotKHz.Where(f => f >= lowKHz && f <= highKHz).Select(f => (f, needKHz)), lowKHz, highKHz);

    /// <summary>Come sopra, con una distanza per ogni segnale (i fortissimi sporcano più largo): conta anche chi sta appena fuori dal tratto.</summary>
    public static List<(double FromKHz, double ToKHz)> Free(IEnumerable<(double KHz, double NeedKHz)> busy, double lowKHz, double highKHz)
    {
        var res = new List<(double, double)>();
        double from = lowKHz;
        foreach (var (lo, hi) in busy.Select(b => (Lo: b.KHz - b.NeedKHz, Hi: b.KHz + b.NeedKHz)).OrderBy(b => b.Lo).Append((Lo: highKHz, Hi: highKHz)))
        {
            if (from >= highKHz) break;
            if (lo > from) res.Add((from, Math.Min(lo, highKHz)));
            from = Math.Max(from, hi);
        }
        return res;
    }
}
