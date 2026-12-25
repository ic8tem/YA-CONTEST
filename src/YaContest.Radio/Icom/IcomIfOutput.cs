// YA-CONTEST — GPL-3.0-or-later
// Uscita «IF 12 kHz» delle Icom al posto dell'audio sul cavo USB (menu SET › Connectors › AF/IF Output). La IF passa dal
// filtro di ricezione: in CW al massimo 3,6 kHz, in AM 10 kHz, in FM 15 kHz. Numeri del comando 1A 05 dai manuali Icom
// (IC-7300 pag. 19-4, guide CI-V di IC-7300MK2 e IC-705); per le altre radio il menu si cambia a mano.
namespace YaContest.Radio.Icom;

public static class IcomIfOutput
{
    /// <summary>Numero (BCD) della voce «Output Select» dell'uscita USB; null = non documentato qui.</summary>
    public static int? MenuItem(IcomRadioProfile p) => p.Key switch { "IC-7300" => 0x0059, "IC-7300MK2" => 0x0069, "IC-705" => 0x0112, _ => null };

    /// <summary>Radio che hanno questa uscita sul cavo USB.</summary>
    public static bool Has(IcomRadioProfile p) => p.Key is "IC-7300" or "IC-7300MK2" or "IC-705" or "IC-9700";

    /// <summary>Comando che mette sull'uscita USB la IF (true) o l'audio (false); null se la voce non è nota.</summary>
    public static byte[]? Select(IcomRadioProfile p, bool ifOut) => MenuItem(p) is int m
        ? new byte[] { 0xFE, 0xFE, p.CivAddr, 0xE0, 0x1A, 0x05, (byte)(m >> 8), (byte)m, (byte)(ifOut ? 1 : 0), 0xFD } : null;
}
