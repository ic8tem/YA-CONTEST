// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>WSJT-X aperto in FT8 mentre si lavora in CW, SSB o FM: il modo lo dice la radio, non WSJT-X.</summary>
public static class WsjtxModes
{
    /// <param name="rig">Modo letto dalla radio; null = niente CAT, e allora si segue WSJT-X come sempre.</param>
    /// <param name="contest">Modi del contest: chi usa WSJT-X con la radio in USB normale lo segue solo dove non c'è la fonia.</param>
    /// <returns>Il modo da mettere nel programma; null = resta com'è.</returns>
    public static Mode? Follow(Mode wsjtx, Mode? rig, IReadOnlyCollection<string>? contest) => rig switch
    {
        Mode.CW or Mode.FM or Mode.AM => null,
        Mode.SSB => contest is { Count: > 0 } && !contest.Any(m => m.ToUpperInvariant() is "SSB" or "FM" or "AM" or "PH") ? wsjtx : null,
        _ => wsjtx,
    };
}
