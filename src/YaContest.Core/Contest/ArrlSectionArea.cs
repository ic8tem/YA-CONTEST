// YA-CONTEST — GPL-3.0-or-later
// Sezioni ARRL/RAC attese per l'area del nominativo (ARRL 160 m: avviso se la sezione ricevuta non torna, QSO accettato
// come scritto). Negli USA il nominativo non obbliga a stare nella propria area: è solo un indizio da ricontrollare.
using YaContest.Core.Geo;

namespace YaContest.Core.Contest;

public static class ArrlSectionArea
{
    static readonly Dictionary<char, string[]> UsAreas = new()
    {
        ['1'] = new[] { "CT", "EMA", "ME", "NH", "RI", "VT", "WMA" },
        ['2'] = new[] { "ENY", "NLI", "NNJ", "NNY", "SNJ", "WNY" },
        ['3'] = new[] { "DE", "EPA", "MDC", "WPA" },
        ['4'] = new[] { "AL", "GA", "KY", "NC", "NFL", "SC", "SFL", "TN", "VA", "WCF" },
        ['5'] = new[] { "AR", "LA", "MS", "NM", "NTX", "OK", "STX", "WTX" },
        ['6'] = new[] { "EB", "LAX", "ORG", "SB", "SCV", "SDG", "SF", "SJV", "SV" },
        ['7'] = new[] { "AZ", "EWA", "ID", "MT", "NV", "OR", "UT", "WWA", "WY" },
        ['8'] = new[] { "MI", "OH", "WV" },
        ['9'] = new[] { "IL", "IN", "WI" },
        ['0'] = new[] { "CO", "IA", "KS", "MN", "MO", "ND", "NE", "SD" },
    };

    /// <summary>
    /// Area del nominativo ("area 1", "KH6", "VE3"...) e sezioni attese; null se non si sa (nominativo non W/VE, prefisso
    /// speciale senza cifra). Per i portatili «W1ABC/5» vale la cifra dopo la barra.
    /// </summary>
    public static (string Area, IReadOnlyList<string> Sections)? Expected(string call, CtyDat? cty)
    {
        call = (call ?? "").Trim().ToUpperInvariant();
        if (call.Length < 3 || cty == null) return null;
        CtyMatch? m;
        try { m = cty.Lookup(call); } catch { return null; }
        if (m == null) return null;
        var mp = m.Entity.MainPrefix.ToUpperInvariant();
        switch (mp)
        {
            case "KL": case "KL7": return ("KL7", new[] { "AK" });
            case "KP4": case "KP1": case "KP5": return (mp, new[] { "PR", "VI" });
            case "KP2": return ("KP2", new[] { "VI", "PR" });
        }
        if (mp.StartsWith("KH")) return (mp, new[] { "PAC" });
        var parts = call.Split('/');
        var main = parts.OrderByDescending(p => p.Length).First();
        if (mp == "K")
        {
            var after = parts.Skip(1).FirstOrDefault(p => p.Length == 1 && char.IsDigit(p[0]));
            char digit = after != null ? after[0] : main.FirstOrDefault(char.IsDigit);
            return digit != default && UsAreas.TryGetValue(digit, out var s) ? ($"area {digit}", s) : null;
        }
        if (mp == "VE")
        {
            if (main.StartsWith("VO")) return ("VO", new[] { "NL" });
            if (main.StartsWith("VY1") || main.StartsWith("VY0") || main.StartsWith("VE8")) return (main[..3], new[] { "TER" });
            if (main.StartsWith("VY2")) return ("VY2", new[] { "PE" });
            var d = main.FirstOrDefault(char.IsDigit);
            string[]? sec = d switch
            {
                '1' => new[] { "NS", "NB", "PE" }, '2' => new[] { "QC" }, '3' => new[] { "ONE", "ONN", "ONS", "GH" },
                '4' => new[] { "MB" }, '5' => new[] { "SK" }, '6' => new[] { "AB" }, '7' => new[] { "BC" }, '9' => new[] { "NB" },
                _ => null,
            };
            return sec != null ? ($"{main[..2]}{d}", sec) : null;
        }
        return null;
    }
}
