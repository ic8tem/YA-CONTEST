// YA-CONTEST — GPL-3.0-or-later
// Spot FT8 e FT4 degli skimmer dei cluster: nei contest non servono e riempiono la band map (decine di stazioni sulla stessa
// frequenza). Si riconoscono dal modo dichiarato, dal commento o, se lo spot non dice nulla, dalla frequenza.
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

public static class Ft8Spots
{
    // «FT8» come parola intera: FT8WW e FT4GL sono nominativi (Crozet, Glorieuses)
    static readonly Regex Word = new(@"\bFT-?[48]\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    // rapporto degli skimmer digitali: «-12 dB», «+3 dB» senza velocità
    static readonly Regex SignedDb = new(@"(?<!\S)[+-]\d{1,2}\s*dB\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex Speed = new(@"\b\d+\s*(WPM|BPS)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex Other = new(@"\b(CW|RTTY|PSK\d*|SSB|USB|LSB|FM|AM|MSK144|JT65)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Frequenze (kHz) dove si sta in FT8: la finestra audio è larga 3 kHz.</summary>
    public static readonly double[] Ft8Dials = { 1840, 3573, 5357, 7074, 10136, 14074, 18100, 21074, 24915, 28074, 50313, 50323, 70154, 144174, 432174, 1296174 };
    static readonly double[] Ft4Dials = { 3575, 7047.5, 10140, 14080, 18104, 21140, 24919, 28180, 50318, 144170, 432065 };
    static bool In(double[] dials, double khz) => dials.Any(f => khz >= f - 0.3 && khz <= f + 3.2);

    /// <summary>Vero se il commento nomina FT8 o FT4 (non come parte di un nominativo).</summary>
    public static string ModeIn(string comment) => Word.Match(comment ?? "") is { Success: true } m ? m.Value.EndsWith('4') ? "FT4" : "FT8" : "";

    public static bool FrequencySaysFt8(double khz) => In(Ft8Dials, khz);
    public static bool FrequencySaysFt4(double khz) => In(Ft4Dials, khz);

    public static bool Is(double khz, string mode, string comment)
    {
        mode = (mode ?? "").Trim().ToUpperInvariant();
        if (mode is "FT8" or "FT4") return true;
        if (ModeIn(comment).Length > 0) return true;
        if (mode.Length > 0) return false;   // il modo c'è ed è un altro
        comment ??= "";
        if (Other.IsMatch(comment) || Speed.IsMatch(comment)) return false;
        // i segmenti FT4 dei contest sono anche di RTTY e CW: lì la frequenza da sola non basta
        return In(Ft8Dials, khz) || SignedDb.IsMatch(comment) && In(Ft4Dials, khz);
    }
}
