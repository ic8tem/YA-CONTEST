// YA-CONTEST — GPL-3.0-or-later
// Filtro di ricezione dedicato per ogni modo: larghezze scelte dall'operatore e banda che serve ai toni RTTY.
using YaContest.Core.Model;

namespace YaContest.Radio.Rig;

public enum RigFilterGroup { None, Cw, Rtty, Ssb, Data }

public static class RigFilters
{
    /// <summary>Centro (Hz audio) del filtro della radio in SSB e nei modi dati, quando non è spostato (PBT, IF shift).</summary>
    public const int SsbCentreHz = 1500;

    public static RigFilterGroup GroupOf(Mode m) => m switch
    {
        Mode.CW => RigFilterGroup.Cw,
        Mode.RTTY => RigFilterGroup.Rtty,
        Mode.SSB => RigFilterGroup.Ssb,
        Mode.PSK or Mode.FT8 or Mode.FT4 or Mode.DIGI or Mode.MSK144 or Mode.JT6M or Mode.FSK441 => RigFilterGroup.Data,
        _ => RigFilterGroup.None,   // AM e FM: il filtro resta quello della radio
    };

    /// <summary>
    /// Larghezza da chiedere in RTTY. In FSK (modo RTTY) la radio centra da sé il filtro sui propri toni: vale la larghezza
    /// scelta. In AFSK (LSB, USB o dati) il filtro è centrato a 1500 Hz audio: se i toni stanno altrove (2125/2295) uno
    /// stretto li taglierebbe, quindi si allarga quanto basta per tenere tutta la banda scelta attorno ai toni.
    /// </summary>
    public static int RttyWidth(string rawMode, int widthHz, double markHz, double shiftHz)
    {
        if (rawMode is "RTTY" or "RTTYR") return widthHz;
        double centre = markHz + shiftHz / 2;
        double need = 2 * (Math.Abs(centre - SsbCentreHz) + widthHz / 2.0);
        return Math.Max(widthHz, (int)(Math.Ceiling(need / 50) * 50));
    }
}
