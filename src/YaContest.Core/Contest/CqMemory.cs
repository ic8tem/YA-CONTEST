// YA-CONTEST — GPL-3.0-or-later
// Frequenza su cui si chiama CQ: da qui si capisce se la radio se n'è andata.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class CqMove
{
    /// <summary>Spostamento (kHz) oltre il quale non si è più sulla frequenza del CQ: 1 kHz in fonia, 300 Hz negli altri modi.</summary>
    public static double LimitKHz(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? 1.0 : 0.3;
    public static bool Moved(double cqKHz, double nowKHz, Mode m) => cqKHz > 0 && nowKHz > 0 && Math.Abs(nowKHz - cqKHz) > LimitKHz(m) + 1e-6;
}
