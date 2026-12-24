// YA-CONTEST — GPL-3.0-or-later
// Bande dichiarate nel campo «nome» della chat ON4KST («Ronny 2m-9cm», «Dani 23/13/6/3», «Emil 1.3-24GHz», «SWL»).
// Idea ed esempi di prova da wtKST di DL2ALF e DL8AAU (dl8aau/wtkst e akinad3/wtkst, GPL-3 o successiva); codice scritto da zero.
using System.Globalization;
using System.Text.RegularExpressions;

namespace YaContest.Vhf.Kst;

/// <summary>Bande ricavate dal nome: vuoto = non si sa (non vuol dire che la stazione non le abbia).</summary>
public sealed record KstQrv(bool NotQrv, IReadOnlyList<string> Bands)
{
    public static readonly KstQrv Unknown = new(false, Array.Empty<string>());
    public bool Known => NotQrv || Bands.Count > 0;
    /// <summary>true = dichiarata, false = ha dichiarato altre bande (o nessuna), null = non si sa.</summary>
    public bool? Has(string band) => !Known ? null : Bands.Contains(band, StringComparer.OrdinalIgnoreCase);
}

public static class KstBands
{
    /// <summary>Bande in ordine di frequenza, con i nomi di YA-CONTEST e i limiti in MHz.</summary>
    static readonly (string Name, double Lo, double Hi)[] All =
    {
        ("6", 50, 54), ("4", 69.9, 70.5), ("2", 144, 148), ("70cm", 420, 450), ("23cm", 1240, 1300), ("13cm", 2300, 2450), ("9cm", 3300, 3500),
        ("6cm", 5650, 5925), ("3cm", 10000, 10500), ("1.2cm", 24000, 24250), ("6mm", 47000, 47200), ("4mm", 75500, 81500),
        ("2.5mm", 122000, 123000), ("2mm", 134000, 141000), ("1mm", 241000, 250000),
    };

    // numero con unità facoltativa; scartati i numeri attaccati ad altre lettere (nominativi, «80W», «2,4Dsh») e quelli dopo «@»
    static readonly Regex Number = new(@"(?<![@\d.,])(?<n>\d+\.\d+|\.\d+|\d+)(?![.,]?\d)\s*(?:(?<u>cm|mm|mhz|ghz|g|m)(?![a-z])|(?![a-z])|(?=to\b|to\d|and\b|and\d))(?!\s*(?:k?w|watts?|ele?|elem\w*|dbd?|dbi|x)\b)", RegexOptions.IgnoreCase);
    static readonly Regex Comma = new(@"\d+(?:,\d+)+");
    static readonly Regex NotQrv = new(@"\b(?:not|no)\s+qrv\b|\bswl\b", RegexOptions.IgnoreCase);
    static readonly Regex RangeSep = new(@"^\s*(?:-+>?|>+|to|–|—|\.\.+)\s*$", RegexOptions.IgnoreCase);
    // nominativi e locatori scritti nel nome (solo in maiuscolo: «S57M» non è una banda), e i nomi di programmi con cifre
    static readonly Regex Noise = new(@"\b[A-Z]{1,2}\d{1,2}[A-Z]{1,4}\b|\b[A-R]{2}\d{2}(?:[A-Xa-x]{2})?\b(?!cm)|(?i:kst4contest)(?:\s*v?\d[\d.]*)?");

    sealed record Tok(int Start, int End, string N, string U) { public bool Plain => U.Length == 0; }

    public static KstQrv FromName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return KstQrv.Unknown;
        if (NotQrv.IsMatch(name)) return new KstQrv(true, Array.Empty<string>());
        // «13,9» è un elenco, «1,3» un decimale: la virgola è decimale solo se il numero è una banda
        var text = Comma.Replace(Noise.Replace(name, " ; "), m => Decimals.Contains(m.Value.Replace(',', '.')) ? m.Value.Replace(',', '.') : m.Value.Replace(',', '/'));
        var toks = new List<Tok>();
        foreach (Match m in Number.Matches(text))
        {
            var n = m.Groups["n"].Value; var u = m.Groups["u"].Value.ToLowerInvariant();
            if (u == "g") u = "ghz";
            int end = m.Groups["u"].Success ? m.Groups["u"].Index + m.Groups["u"].Length : m.Groups["n"].Index + n.Length;
            toks.Add(new Tok(m.Index, end, n, u));
        }
        if (toks.Count == 0) return KstQrv.Unknown;

        // un numero basso da solo («Team 2», «Op 3») non è una banda
        if (!toks.Any(t => t.U.Length > 0 || t.N.Contains('.') || (int.TryParse(t.N, out var v) && v >= 13 && v != 24))
            && toks.Count < 3) return KstQrv.Unknown;

        var idx = toks.Select((t, i) => Index(toks, i)).ToList();
        var found = new SortedSet<int>();
        for (int i = 0; i < toks.Count; i++)
        {
            if (idx[i] < 0) continue;
            found.Add(idx[i]);
            // intervallo «da-a»: due sole bande unite da un trattino; «23-13-6» è un elenco
            if (Range(i) && !Range(i - 1) && !Range(i + 1) && idx[i + 1] >= 0)
                for (int b = Math.Min(idx[i], idx[i + 1]); b <= Math.Max(idx[i], idx[i + 1]); b++) found.Add(b);
        }
        return found.Count == 0 ? KstQrv.Unknown : new KstQrv(false, found.Select(b => All[b].Name).ToList());

        bool Range(int i) => i >= 0 && i + 1 < toks.Count && RangeSep.IsMatch(text[toks[i].End..toks[i + 1].Start]);
    }

    static readonly HashSet<string> Decimals = new() { "0.4", "1.2", "1.3", "1.5", "2.3", "2.4", "3.4", "5.6", "5.7", "10.3" };

    static int Index(List<Tok> toks, int i)
    {
        var t = toks[i];
        if (!double.TryParse(t.N, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return -1;
        var u = t.U;
        // «50-2320 MHz»: l'unità dell'ultimo vale anche per i precedenti
        if (t.Plain && i + 1 < toks.Count && toks[i + 1].U == "mhz" && v >= 50) u = "mhz";
        switch (u)
        {
            case "m": return v switch { 6 => At("6"), 4 => At("4"), 2 => At("2"), _ => -1 };
            case "cm": return v switch { 70 => At("70cm"), 23 => At("23cm"), 13 => At("13cm"), 9 => At("9cm"), 6 or 5 => At("6cm"), 3 => At("3cm"), >= 1.2 and <= 1.5 => At("1.2cm"), _ => -1 };
            case "mm": return v switch { 6 => At("6mm"), 4 => At("4mm"), 2.5 => At("2.5mm"), 2 => At("2mm"), 1 => At("1mm"), _ => -1 };
            case "mhz": return ByMHz(v);
            case "ghz": return ByGHz(v);
        }
        if (v >= 1000 || v is >= 50 and < 54 or >= 144 and < 148 or >= 420 and < 450) return ByMHz(v);
        switch (v)
        {
            case 70: return At("70cm");
            case 23: return At("23cm");
            case 13: return At("13cm");
            case 9: return At("9cm");
            case 4: return Metres() ? At("4") : -1;
            case 6: return Metres() ? At("6") : At("6cm");
            case 3: return At("3cm");
            case 2: return At("2");
            // 1.2 all'inizio = 1,2 GHz (23 cm); dopo altre bande = 1,2 cm (24 GHz)
            case 1.2: return i == 0 ? At("23cm") : At("1.2cm");
            case 1.5: return At("1.2cm");
        }
        return ByGHz(v);

        // «6/4/2», «6-2-70»: qui 6 e 4 sono metri, perché dopo viene una banda più bassa delle microonde
        bool Metres() => i + 1 < toks.Count && (toks[i + 1].N is "2" or "4" or "144" or "70" || toks[i + 1].U == "m") || i > 0 && toks[i - 1].N is "6" or "50" && v == 4;
    }

    static int At(string name) => Array.FindIndex(All, b => b.Name == name);
    static int ByMHz(double mhz) => Array.FindIndex(All, b => mhz >= b.Lo && mhz <= b.Hi);
    static int ByGHz(double g) => g switch
    {
        0.4 => At("70cm"), 1 or 1.2 or 1.3 => At("23cm"), 2.3 or 2.4 => At("13cm"), 3.4 => At("9cm"), 5 or 5.6 or 5.7 or 5.8 => At("6cm"),
        10 => At("3cm"), 24 => At("1.2cm"), 47 => At("6mm"), 76 or 77 => At("4mm"), 122 => At("2.5mm"), 134 => At("2mm"), 241 => At("1mm"),
        _ => ByMHz(g * 1000),
    };
}
