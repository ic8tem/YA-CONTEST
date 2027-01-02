// YA-CONTEST — GPL-3.0-or-later
// Messaggio per la chat ON4KST coi dati del QSO (rapporto insieme a progressivo o locatore): molti regolamenti vietano di
// passarli lì. Il primo Invio avvisa, il secondo manda: mai un blocco. Frequenze, orari, gradi, chilometri, watt e il solo locatore di
// chi si presenta non contano.
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

public static class KstExchange
{
    const RegexOptions O = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
    // quello che ha cifre ma non è scambio: destinatario, nominativi, frequenze, orari, direzioni, misure, saluti
    static readonly Regex[] Noise =
    {
        new(@"^\s*(?:\(\s*[A-Z0-9/]{3,}\s*\)|/cq\s+[A-Z0-9/]{3,})", O),
        new(@"(?<![\w/])(?![A-R]{2}\d{2}(?:[A-X]{2})?(?![\w/]))(?:[A-Z]{1,2}|\d[A-Z])\d{1,4}[A-Z]{1,4}(?:/[A-Z0-9]{1,4})?(?![\w/])", O),
        new(@"(?<![\w.,:])\d{1,2}[:h]\d{2}(?::\d{2})?\s*(?:z|utc|gmt)?(?![\w:])", O),
        new(@"(?<![\w])\d*[.,]\d+(?:\s*[mkg]hz)?(?![\w])", O),                                      // 144.250, .250, 144,3 MHz
        new(@"(?<![\w.,])(?:[01]\d|2[0-3])[0-5]\d\s*(?:z|utc|gmt)?(?![\w.,])", O),                    // 1430, 1430z
        new(@"(?<![a-z])(?:qtf|az|azimuth?|beam(?:ing)?|ant(?:enna)?|dir|direction|richtung|verso|asl|kp)\s*[:=]?\s*\d{1,3}(?![\w.,])", O),
        new(@"[-+]?(?<![\w.,])\d{1,4}\s*(?:°|º|'|%|(?:gradi|deg(?:rees)?|grad|kms?|m|mt|metri|meters?|cm|mhz|khz|hz|ghz|db[a-z]?|k?w|watts?|el|ele|elem\w*|min\w*|sec\w*|s|h|hours?|ore|years?|anni|qsos?|pts?|wpm)(?![a-z]))", O),
        new(@"(?<![\w.,])(?:73|88)(?:['’]?s)?(?![\w.,])", O),
    };
    static readonly Regex Joined = new(@"(?<![\w.,])5[1-9]9?[- ]?\d{3}(?![\w.,])", O);               // 59023, 599-001
    static readonly Regex Report = new(@"(?<![\w.,])(?:[3-5][1-9]9?|5nn)a?(?:\s*\++\s?\d{0,2}(?!\d))?(?![\w.,]*\d)(?![a-z])", O);
    static readonly Regex NrWord = new(@"(?<![a-z])(?:nr|n[°º.]|num(?:ber|ero|mer)?|nummer|no\.?|serial|ser|progr\w*|#)\s*[:=#]?\s*\d{1,4}(?![\w.,]*\d)", O);
    static readonly Regex ZeroNr = new(@"(?<![\w.,])0\d{1,3}(?![\w.,]*\d)", O);
    static readonly Regex NextNr = new(@"^[\s,;/\-–]*(?:es|and|e|u|und|et)?\s*(\d{2,4}|\d(?=\s*(?:$|[,;.?!])))(?![\w.,]*\d)(?![a-z])", O);
    static readonly Regex Loc = new(@"(?<![\w])[A-R]{2}\d{2}(?:[A-X]{2})?(?![\w])", O);
    static readonly HashSet<string> Bands = new() { "50", "70", "144", "432", "1296", "2320", "3400", "5760" };

    /// <summary>Nel testo c'è un rapporto insieme a un progressivo o a un locatore.</summary>
    public static bool HasQsoData(string? text)
    {
        var t = text ?? "";
        foreach (var rx in Noise) t = rx.Replace(t, " ; ");
        if (Joined.IsMatch(t)) return true;
        bool nr = NrWord.IsMatch(t);
        if (nr) t = NrWord.Replace(t, " ; ");   // «nr 45» non è anche un rapporto
        var r = Report.Match(t);
        if (!r.Success) return false;
        if (nr || Loc.IsMatch(t) || ZeroNr.IsMatch(t)) return true;
        for (; r.Success; r = r.NextMatch())
            if (NextNr.Match(t[(r.Index + r.Length)..]) is { Success: true } n && !Bands.Contains(n.Groups[1].Value)) return true;
        return false;
    }
}

/// <summary>Primo Invio avvisa, secondo manda; se il testo (o il destinatario) cambia si ricomincia.</summary>
public sealed class KstSendGuard
{
    string _warned = "";

    public bool MaySend(string to, string text, bool check)
    {
        var key = to + "|" + text;
        if (!check || _warned == key || !KstExchange.HasQsoData(text)) { _warned = ""; return true; }
        _warned = key;
        return false;
    }

    /// <summary>Il testo nella casella è cambiato.</summary>
    public void Reset() => _warned = "";
}
