// YA-CONTEST — GPL-3.0-or-later
// Frequenze annunciate nella chat ON4KST ("QRV 144.300", "cq 144,050 ssb", "pse .370", "1296200"): si cercano i
// numeri che cadono dentro le bande del contest, per mostrarli sul panadapter del programma principale.
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Net;

public static class KstFreq
{
    // MHz con decimali: 144.300, 144,3, 1296.150, 10368.100
    static readonly Regex MhzRx = new(@"(?<![\w.,])(\d{2,5})[.,](\d{1,4})(?![\d.,]\d)", RegexOptions.CultureInvariant);
    // kHz interi: 144300, 432200, 1296150
    static readonly Regex KhzRx = new(@"(?<![\w.,])(\d{5,8})(?![\d]|[.,]\d)", RegexOptions.CultureInvariant);
    // abbreviazione nella banda attuale: ".370" = 144,370 sui 2 m
    static readonly Regex ShortRx = new(@"(?<![\w\d.,])[.,](\d{3})(?![\d.,])", RegexOptions.CultureInvariant);
    static readonly Regex LocRx = new(@"\b([A-R]{2}\d{2}[A-X]{2})\b", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    /// <summary>Bande da 50 MHz in su (quelle della chat ON4KST).</summary>
    public static IReadOnlyList<Band> VhfBands { get; } = Band.All.Where(b => b.LowKHz >= 50000).ToArray();

    /// <summary>MHz di partenza per l'abbreviazione ".xxx" (il "144" di "144.300") nella banda indicata.</summary>
    public static double? BaseMHz(string band) => band.ToLowerInvariant() switch
    {
        "6" => 50, "4" => 70, "2" => 144, "1.25m" => 222, "70cm" => 432, "33cm" => 903, "23cm" => 1296,
        "13cm" => 2320, "9cm" => 3400, "6cm" => 5760, "3cm" => 10368, "1.2cm" => 24048,
        _ => null,
    };

    /// <summary>
    /// Frequenze (kHz, arrotondate a 0,1 kHz, senza doppioni, nell'ordine del testo) dentro <paramref name="bands"/>
    /// (null = tutte da 50 MHz in su). <paramref name="currentBand"/> serve per le abbreviazioni tipo ".370".
    /// </summary>
    public static List<double> Find(string text, IEnumerable<Band>? bands = null, string? currentBand = null)
    {
        var res = new List<(int Pos, double KHz)>();
        if (string.IsNullOrWhiteSpace(text)) return new();
        var bl = (bands ?? VhfBands).ToList();
        bool In(double khz) => bl.Any(b => khz >= b.LowKHz && khz <= b.HighKHz);
        void Add(int pos, double khz) { khz = Math.Round(khz, 1); if (In(khz) && !res.Any(r => Math.Abs(r.KHz - khz) < 0.05)) res.Add((pos, khz)); }

        foreach (Match m in MhzRx.Matches(text))
            Add(m.Index, double.Parse(m.Groups[1].Value + "." + m.Groups[2].Value, CultureInfo.InvariantCulture) * 1000);
        foreach (Match m in KhzRx.Matches(text))
            Add(m.Index, double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
        if (currentBand != null && BaseMHz(currentBand) is double mhz)
            foreach (Match m in ShortRx.Matches(text))
                Add(m.Index, mhz * 1000 + int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture));
        return res.OrderBy(r => r.Pos).Select(r => r.KHz).ToList();
    }

    /// <summary>Primo locatore a 6 caratteri scritto nel testo (in maiuscolo), "" se non c'è.</summary>
    public static string Locator(string text)
    {
        var m = LocRx.Match(text ?? "");
        return m.Success ? m.Groups[1].Value.ToUpperInvariant() : "";
    }
}
