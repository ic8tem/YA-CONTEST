// YA-CONTEST — GPL-3.0-or-later
// Dove chiamare CQ da 50 MHz in su: quanto stare lontani da ogni voce secondo la sua forza (3 kHz dai deboli, fino a 10 dai fortissimi),
// quali tratti di banda guardare (senza beacon né frequenze che da noi non si usano) e le frequenze di chiamata da lasciare libere.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class CqSpace
{
    /// <summary>Fino a questa forza sul rumore (dB) basta la distanza minima; da <see cref="StrongDb"/> in su serve quella massima.</summary>
    public const double WeakDb = 15, StrongDb = 50;
    /// <summary>Entro questi kHz dalla frequenza di chiamata il CQ automatico avvisa (in CW 1 kHz).</summary>
    public const double CallingKHz = 3, CallingCwKHz = 1;

    /// <summary>Distanza (kHz) da un segnale di questa forza; senza misura (<paramref name="snrDb"/> null) la minima.</summary>
    public static double Need(double? snrDb, double minKHz, double maxKHz)
    {
        if (snrDb is not { } db || maxKHz <= minKHz) return minKHz;
        return minKHz + (maxKHz - minKHz) * Math.Clamp((db - WeakDb) / (StrongDb - WeakDb), 0, 1);
    }

    /// <summary>Tratti della banda da guardare. In HF, e dove non c'è un piano scelto, la banda intera.</summary>
    public static IReadOnlyList<(double Lo, double Hi)> Spans(Band b, Mode mode)
    {
        if (mode == Mode.FM && b.Name == "2") return new[] { (144500.0, 144794.0), (145194.0, 145594.0) };
        if (mode == Mode.FM && b.Name == "70cm") return new[] { (433000.0, 434600.0) };
        bool phone = mode is Mode.SSB or Mode.AM or Mode.FM;
        return b.Name switch
        {
            "6" => new[] { (phone ? 50100.0 : 50080.0, 50400.0) },
            "2" => new[] { (phone ? 144150.0 : 144025.0, 144400.0) },
            "70cm" => new[] { (phone ? 432150.0 : 432025.0, 432400.0) },
            "23cm" => new[] { (phone ? 1296150.0 : 1296025.0, 1296800.0) },
            _ => new[] { (b.LowKHz, b.HighKHz) },
        };
    }

    /// <summary>Frequenza di chiamata della banda (kHz) in SSB o in CW; null dove non c'è o in altri modi.</summary>
    public static double? Calling(string band, Mode mode) => (band, mode) switch
    {
        ("6", Mode.SSB) => 50150, ("4", Mode.SSB) => 70200, ("2", Mode.SSB) => 144300, ("70cm", Mode.SSB) => 432200, ("23cm", Mode.SSB) => 1296200,
        ("6", Mode.CW) => 50090, ("2", Mode.CW) => 144050, ("70cm", Mode.CW) => 432050, ("23cm", Mode.CW) => 1296050,
        _ => null,
    };

    /// <summary>Frequenza di chiamata troppo vicina a quella su cui si chiama CQ, o null.</summary>
    public static double? NearCalling(double khz, Mode mode) =>
        Band.FromKHz(khz) is { } b && Calling(b.Name, mode) is { } c && Math.Abs(khz - c) <= (mode == Mode.CW ? CallingCwKHz : CallingKHz) ? c : null;
}
