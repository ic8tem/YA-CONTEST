// YA-CONTEST — GPL-3.0-or-later
// Distanza di uno spot da 50 MHz in su, per «Nascondi oltre N km»: senza un locatore noto non si sa, e lo spot resta.
using System.Text.RegularExpressions;
using YaContest.Core.Geo;

namespace YaContest.Core.Contest;

public static class SpotDistance
{
    const string L = @"[A-R]{2}\d{2}(?:[A-X]{2})?";
    static readonly Regex Path = new($@"(?<![A-Z0-9]){L}\s*<\s*\w*\s*>\s*({L})(?![A-Z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex Full = new(@"(?<![A-Z0-9])([A-R]{2}\d{2}[A-X]{2})(?![A-Z0-9])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>Locatore della stazione spottata scritto nel commento: in «JN61ES&lt;TR&gt;IM67XX» è il secondo; da solo vale se ha 6 caratteri
    /// (RR73 somiglia a un quadrato). "" se non c'è o se ce n'è più d'uno senza sapere di chi.</summary>
    public static string DxLocator(string? comment)
    {
        if (Path.Match(comment ?? "") is { Success: true } p) return p.Groups[1].Value.ToUpperInvariant();
        var all = Full.Matches(comment ?? "").Select(m => m.Value.ToUpperInvariant()).Distinct().ToList();
        return all.Count == 1 ? all[0] : "";
    }

    /// <summary>Chilometri fra me e la stazione, null se non si sa (o in HF, dove il filtro non vale).</summary>
    public static double? Km(double freqKHz, string? mine, string? known, string? comment)
    {
        if (freqKHz < 50000 || !Locator.IsValid(mine)) return null;
        var dx = Locator.IsValid(known) ? known! : DxLocator(comment);
        return dx.Length >= 4 ? Locator.Km(mine!, dx) : null;
    }
}
