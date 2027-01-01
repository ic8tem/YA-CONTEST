// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Radio.Rig;

/// <summary>Cosa vuol dire il modo DATA della radio (USB-D / LSB-D), scelto nelle impostazioni: «rtty», «ssb» o «contest».</summary>
public static class DataMode
{
    /// <summary>
    /// Vero se il DATA della radio è fonia (messaggi vocali dal PC). «contest»: sì nei contest con la fonia e senza RTTY né
    /// digitali; negli altri, e senza un contest aperto, come sempre (RTTY in AFSK, altrimenti digitale).
    /// </summary>
    public static bool IsSsb(string setting, IReadOnlyCollection<string>? contestModes) => setting switch
    {
        "ssb" => true,
        "rtty" => false,
        _ => contestModes != null && contestModes.Any(m => m.ToUpperInvariant() is "SSB" or "PH")
             && contestModes.All(m => m.ToUpperInvariant() is "SSB" or "PH" or "FM" or "AM" or "CW"),
    };
}
