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

    // Tratti dove si può chiamare in banda stretta, in kHz: inizio, inizio per la fonia, fine (Regione 1, limiti italiani).
    static readonly Dictionary<string, (double Lo, double Phone, double Hi)> Narrow = new()
    {
        ["6"] = (50000, 50100, 52000), ["4"] = (70000, 70100, 70500), ["2"] = (144000, 144150, 146000), ["70cm"] = (432000, 432150, 434000), ["23cm"] = (1296000, 1296150, 1298000),
    };

    /// <summary>
    /// Come <see cref="Free"/>, ma solo dove si può davvero chiamare CQ: in VHF/UHF dentro la banda italiana, fuori dai segmenti
    /// dei beacon e, in fonia, non nel pezzo basso riservato a CW ed EME. Sulle altre bande non cambia niente.
    /// </summary>
    public static List<(double FromKHz, double ToKHz)> FreeForCq(IEnumerable<double> spotKHz, string band, double lowKHz, double highKHz, double needKHz, bool phone)
    {
        // prima gli spot su tutta la banda: anche chi sta appena fuori dal tratto occupa il suo bordo
        var res = Free(spotKHz, lowKHz, highKHz, needKHz);
        if (!Narrow.TryGetValue(band, out var n)) return res;
        res = res.Select(g => (Math.Max(g.FromKHz, phone ? n.Phone : n.Lo), Math.Min(g.ToKHz, n.Hi))).Where(g => g.Item2 > g.Item1).ToList();
        foreach (var (lo, hi) in BeaconSpots.Segments)
            res = res.SelectMany(g => new[] { (g.FromKHz, Math.Min(g.ToKHz, lo)), (Math.Max(g.FromKHz, hi), g.ToKHz) }.Where(x => x.Item2 > x.Item1).Distinct()).ToList();
        return res;
    }
}
