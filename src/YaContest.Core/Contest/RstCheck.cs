// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>
/// Rapporto impossibile («95», «5», «600»): solo un avviso, può essere un errore di battitura. In fondo valgono le lettere del VHF
/// Handbook (19.1.2): s = scatter, anche rain scatter (59s), a = aurora (58a), m = multipath, in qualunque modo.
/// </summary>
public static class RstCheck
{
    static readonly Regex Db = new(@"^R?[+-]?\d{1,2}$", RegexOptions.Compiled);

    public static bool IsValid(string? rst, Mode mode)
    {
        var v = (rst ?? "").Trim().ToUpperInvariant();
        if (v.Length == 0) return true;
        bool phone = mode is Mode.SSB or Mode.FM or Mode.AM, keyed = mode is Mode.CW or Mode.RTTY or Mode.PSK;
        if (!phone && !keyed && Db.IsMatch(v)) return true;   // FT8 e simili: decibel
        if (v[^1] is 'S' or 'A' or 'M') v = v[..^1];
        v = v.Replace('N', '9');   // 5NN
        if (v.Length is not (2 or 3) || v[0] is < '1' or > '5' || v[1] is < '1' or > '9') return false;
        return v.Length == 2 || (phone ? v[2] == '9' : v[2] is >= '1' and <= '9');   // in fonia la terza cifra c'è solo nel 599 di chi sta in CW
    }

    /// <summary>«RST ricevuto 95: controlla»; null se va bene o è vuoto.</summary>
    public static string? Warning(string? rst, Mode mode, bool sent = false) =>
        IsValid(rst, mode) ? null : $"rapporto {(sent ? "inviato" : "ricevuto")} «{rst!.Trim().ToUpperInvariant()}» impossibile";

    /// <summary>La cifra da scrivere quando ti danno un rapporto vero (59 → 52): la seconda. Le lettere in fondo restano.</summary>
    public static (int Start, int End) SecondDigit(string? text) => (text ?? "").Length >= 2 ? (1, 2) : (0, (text ?? "").Length);
}
