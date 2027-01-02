// YA-CONTEST — GPL-3.0-or-later
// Testo che finisce su una pagina pubblica: via e-mail, password, percorsi, indirizzi di rete e locatori. È una rete di sicurezza, non una
// garanzia: il testo esatto si fa sempre vedere a chi lo manda.
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Report;

public static class PublicText
{
    const RegexOptions O = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
    static readonly Regex Mail = new(@"[\w.+-]+@[\w-]+(\.[\w-]+)+", O);
    // dopo «C:\» le cartelle possono avere spazi nel nome; l'ultimo pezzo finisce al primo spazio
    static readonly Regex WinPath = new(@"(?<![A-Za-z0-9])[A-Z]:[\\/]+(?:[^\\/:*?""<>|\r\n]+[\\/]+)*[^\\/:*?""<>|\s]*", O);
    static readonly Regex NetPath = new(@"\\\\[^\\\s]+(?:\\(?:[^\\:*?""<>|\r\n]+\\)*[^\\:*?""<>|\s]*)?", O);
    static readonly Regex UnixPath = new(@"(?<![\w/:.])(?:~|/(?:home|users|root|var|tmp|mnt|media|opt|etc|private|volumes|usr))/[^\s""'<>]*", O);
    static readonly Regex Password = new(@"\b(pass(?:word|wd)?|pwd|pin|token|secret|api[_ ]?key|key|chiave|parola segreta)\b(\s*(?:[=:]|è)\s*)(\S+)", O);
    static readonly Regex Ip = new(@"(?<![\d.])\d{1,3}(?:\.\d{1,3}){3}(?::\d{1,5})?(?![\d.])", O);
    static readonly Regex Locator = new(@"(?<![A-Z0-9])[A-R]{2}[0-9]{2}[A-X]{2}(?:[0-9]{2}(?:[A-X]{2})?)?(?![A-Z0-9])", O);
    static readonly Regex Call = new(@"^(?=.*[0-9])(?=.*[A-Z])[A-Z0-9]+(/[A-Z0-9]+){0,2}$", RegexOptions.CultureInvariant);

    /// <param name="ownLocator">Il locatore della stazione: di questo si toglie anche il solo quadrato di 4 caratteri.</param>
    /// <param name="oneLine">Gli a capo diventano spazi.</param>
    public static string Clean(string? text, string? ownLocator = null, bool oneLine = false, int max = int.MaxValue)
    {
        var s = Plain(text ?? "", oneLine);
        s = WinPath.Replace(s, "(percorso)"); s = NetPath.Replace(s, "(percorso)"); s = UnixPath.Replace(s, "(percorso)");
        s = Mail.Replace(s, "(e-mail)");
        s = Password.Replace(s, "$1$2(tolto)");
        s = Ip.Replace(s, "(indirizzo)");
        s = Locator.Replace(s, "(locatore)");
        if (ownLocator?.Trim() is { Length: >= 4 } own) s = Regex.Replace(s, $"(?<![A-Z0-9]){Regex.Escape(own[..4])}(?![A-Z0-9])", "(locatore)", O);
        // «@nome» su GitHub avvisa una persona vera; «<» farebbe interpretare il testo
        s = s.Replace("@", "(at)").Replace('<', '‹').Replace('>', '›').Replace('`', '\'');
        return Cut(s.Trim(), max);
    }

    /// <summary>Senza caratteri di controllo né segni invisibili che girano il verso della scrittura.</summary>
    static string Plain(string s, bool oneLine)
    {
        var sb = new StringBuilder(s.Length);
        s = s.Replace("\r\n", "\n").Replace('\r', '\n');
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '\n') { sb.Append(oneLine ? ' ' : '\n'); continue; }
            if (c == '\t') { sb.Append(' '); continue; }
            var k = CharUnicodeInfo.GetUnicodeCategory(s, i);   // di una coppia di surrogati dà la categoria del carattere intero
            bool pair = char.IsHighSurrogate(c) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1]);
            if (k == UnicodeCategory.SpaceSeparator) sb.Append(' ');
            else if (k is not (UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator
                or UnicodeCategory.Surrogate or UnicodeCategory.PrivateUse or UnicodeCategory.OtherNotAssigned)) { sb.Append(c); if (pair) sb.Append(s[i + 1]); }
            if (pair) i++;
        }
        return sb.ToString();
    }

    static string Cut(string s, int max)
    {
        if (s.Length <= max) return s;
        int n = max - 1;
        if (n > 0 && char.IsHighSurrogate(s[n - 1])) n--;
        return s[..n].TrimEnd() + "…";
    }

    /// <summary>Il nominativo scritto dall'utente, o «» se non lo è: nel dubbio non si scrive niente.</summary>
    public static string CallOrEmpty(string? s)
    {
        var c = (s ?? "").Trim().ToUpperInvariant();
        return c.Length is >= 3 and <= 15 && Call.IsMatch(c) && !Locator.IsMatch(c) ? c : "";
    }

    /// <summary>Il sistema in due parole, senza il nome del PC.</summary>
    public static string SystemName(bool windows, bool mac, Version v, string description, string arch)
    {
        var name = windows ? v.Major >= 10 ? v.Build >= 22000 ? "Windows 11" : "Windows 10" : (v.Major, v.Minor) switch { (6, 1) => "Windows 7", (6, 2) => "Windows 8", (6, 3) => "Windows 8.1", _ => "Windows " + v.ToString(2) }
            : mac ? "macOS " + v.ToString(2) : description;
        name = Regex.Replace(name, @"[^\p{L}\p{N} .,_()+/-]", "").Trim();
        return Cut(name.Length == 0 ? "sconosciuto" : name, 60) + ", " + arch.ToLowerInvariant();
    }
}
