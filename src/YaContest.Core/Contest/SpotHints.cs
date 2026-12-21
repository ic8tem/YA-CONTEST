// YA-CONTEST — GPL-3.0-or-later
// Valori dello scambio ricavati dal commento di uno spot del cluster ("IOTA EU-123", "JN61FW", "Z14", "PROV NA"...):
// servono a dire nella band map se lo spot è un moltiplicatore nuovo, già lavorato o doppio, in qualsiasi contest.
using System.Text.RegularExpressions;
using YaContest.Core.Data;

namespace YaContest.Core.Contest;

public static class SpotHints
{
    static readonly Regex IotaKw = new(@"\bIOTA[\s:#=\-]*(AF|AN|AS|EU|NA|OC|SA)[\s\-]?(\d{1,3})(?![A-Z0-9])", RegexOptions.Compiled);
    static readonly Regex IotaBare = new(@"(?<![A-Z0-9/]|[0-9][.,])(AF|AN|AS|EU|NA|OC|SA)(?:-(\d{2,3})|(\d{3}))(?![A-Z0-9]|[.,][0-9])", RegexOptions.Compiled);
    static readonly Regex LocRx = new(@"(?<![A-Z0-9])([A-R]{2}[0-9]{2}(?:[A-X]{2})?)(?![A-Z0-9])", RegexOptions.Compiled);
    static readonly Regex LocPairRx = new(@"([A-R]{2}[0-9]{2}(?:[A-X]{2})?)\s*<[A-Z0-9]{1,4}>\s*([A-R]{2}[0-9]{2}(?:[A-X]{2})?)", RegexOptions.Compiled);
    static readonly Regex CqZoneRx = new(@"(?<![A-Z0-9])(?:CQ\s?ZONE|CQ\s?Z|ZONE|ZN|Z)\s?#?(\d{1,2})(?![0-9])", RegexOptions.Compiled);
    static readonly Regex ItuZoneRx = new(@"(?<![A-Z0-9])(?:ITU\s?ZONE|ITU\s?Z|ITU)\s?#?(\d{1,2})(?![0-9])", RegexOptions.Compiled);
    static readonly Regex TokenRx = new(@"[A-Z0-9]+", RegexOptions.Compiled);

    /// <summary>Parole frequenti nei commenti che somigliano a codici di elenchi (stati USA, province...): mai prese da sole.</summary>
    static readonly HashSet<string> Stop = new(StringComparer.OrdinalIgnoreCase)
    {
        "CQ", "TEST", "UP", "DN", "DWN", "DOWN", "TU", "TNX", "TKS", "QRZ", "QSL", "QSX", "QSY", "QRP", "QRO", "PSE", "CW", "SSB", "USB", "LSB",
        "AM", "FM", "PM", "RTTY", "FT8", "FT4", "PSK", "DB", "WPM", "BPS", "NR", "RST", "DE", "ES", "GL", "GD", "GM", "GA", "GE", "HI", "OK", "IN",
        "OR", "ME", "TO", "NO", "SO", "IS", "IT", "AS", "AN", "AT", "ON", "BY", "GO", "MY", "WE", "US", "UK", "EU", "NA", "SA", "AF", "OC",
        "LOUD", "NICE", "FB", "CALL", "CALLING", "LID", "SRI", "OP", "SIG", "SIGS", "LOOP", "BEACON", "NEW", "ONE", "ALL", "AND", "THE", "FOR",
        "IOTA", "ZONE", "PROV", "STATE", "DOK", "SEC", "SECT", "ASC", "CNTY", "COUNTY", "QTH", "LOC", "TR", "ES", "MS", "EME", "AS", "RS",
    };

    /// <summary>Riferimento IOTA nel commento ("IOTA EU-123", "EU123", "EU-123 Isle of X"), o null. Con l'elenco caricato
    /// valgono solo i riferimenti che esistono. Due riferimenti diversi senza la parola IOTA = ambiguo, null.</summary>
    public static string? FindIota(string? comment, Iota? db = null)
    {
        var c = (comment ?? "").ToUpperInvariant();
        if (c.Length < 4) return null;
        foreach (Match m in IotaKw.Matches(c))
            if (Accept(m.Groups[1].Value, m.Groups[2].Value) is { } r) return r;
        string? found = null;
        foreach (Match m in IotaBare.Matches(c))
        {
            var r = Accept(m.Groups[1].Value, m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value);
            if (r == null) continue;
            if (found != null && found != r) return null;
            found = r;
        }
        return found;

        string? Accept(string cont, string num)
        {
            if (!int.TryParse(num, out var n) || n <= 0) return null;
            var r = $"{cont}-{n:000}";
            return db != null && db.Count > 0 && !db.IsValid(r) ? null : r;
        }
    }

    /// <summary>Locatore nel commento (6 caratteri, o 4 se <paramref name="four"/>). Con due locatori nella forma "A&lt;ES&gt;B"
    /// (propagazione VHF: prima quello di chi spotta) vale B; altrimenti si scarta quello di chi spotta, se noto.</summary>
    public static string? FindLocator(string? comment, bool four, Func<string, bool>? isSpotterLocator = null)
    {
        var c = (comment ?? "").ToUpperInvariant();
        if (c.Length < 4) return null;
        var list = new List<string>();
        foreach (Match m in LocRx.Matches(c))
        {
            var v = m.Groups[1].Value;
            if (v.Length == 4 && !four) continue;
            if (v.StartsWith("CQ") || v.StartsWith("NR") || v.StartsWith("DB") && v.Length == 4) continue;   // "CQ59", "NR12": non sono quadrati
            if (isSpotterLocator?.Invoke(v) == true) continue;
            if (!list.Contains(v)) list.Add(v);
        }
        if (list.Count > 1 && LocPairRx.Match(c) is { Success: true } pm && (pm.Groups[2].Value.Length == 6 || four)) list = new() { pm.Groups[2].Value };
        if (list.Count != 1) return null;
        var loc = list[0];
        return four ? loc[..4] : loc;
    }

    /// <summary>Zona CQ ("Z14", "zone 14", "CQZ 14") o ITU ("ITU 28") nel commento, o null.</summary>
    public static int? FindZone(string? comment, bool itu)
    {
        var c = (comment ?? "").ToUpperInvariant();
        var m = (itu ? ItuZoneRx : CqZoneRx).Match(c);
        if (!m.Success || !int.TryParse(m.Groups[1].Value, out var z)) return null;
        return z >= 1 && z <= (itu ? 90 : 40) ? z : null;
    }

    /// <summary>Codice di un elenco (province, stati, sezioni...) nel commento: dopo una parola chiave (nome del campo, PROV,
    /// STATE, DOK...) oppure da solo, se nel commento c'è un solo codice dell'elenco e non è una parola comune.</summary>
    public static string? FindListCode(string? comment, string? list, ValueLists? lists, IEnumerable<string>? keywords = null, string? call = null)
    {
        var c = (comment ?? "").ToUpperInvariant();
        if (c.Length == 0) return null;
        var toks = TokenRx.Matches(c).Select(m => m.Value).ToList();
        var kws = new HashSet<string>(keywords ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        bool hasList = list != null && lists != null && lists.Has(list);
        bool InList(string t) => hasList && lists!.IsValid(list!, t);
        // parola chiave seguita dal valore: "PROV NA", "DOK P03", "STATE OH"
        for (int i = 0; i + 1 < toks.Count; i++)
            if (kws.Contains(toks[i]) && (!hasList || InList(toks[i + 1]))) return toks[i + 1];
        if (!hasList) return null;
        var callParts = new HashSet<string>((call ?? "").ToUpperInvariant().Split('/'), StringComparer.OrdinalIgnoreCase);
        var cand = toks.Where(t => t.Length >= 2 && !Stop.Contains(t) && !callParts.Contains(t) && !t.All(char.IsDigit) && InList(t)).Distinct().ToList();
        return cand.Count == 1 ? cand[0] : null;
    }

    /// <summary>Parole chiave per un campo: il suo id e la sua etichetta (solo lettere), più quelle tipiche del tipo.</summary>
    static IEnumerable<string> Keywords(ExchangeField f)
    {
        foreach (var s in new[] { f.Id, f.Label })
        {
            var w = new string((s ?? "").Where(char.IsLetter).ToArray()).ToUpperInvariant();
            if (w.Length >= 2) yield return w;
        }
        switch (f.Kind)
        {
            case "province": yield return "PROV"; yield return "PR"; break;
            case "state": yield return "STATE"; yield return "ST"; break;
            case "section": yield return "SEC"; yield return "SECT"; yield return "SECTION"; break;
            case "asc": yield return "ASC"; break;
            case "qth": yield return "QTH"; yield return "CNTY"; yield return "COUNTY"; break;
        }
    }

    /// <summary>
    /// Valori dello scambio presi dal commento, allineati ai campi (stringa vuota dove il commento non dice nulla).
    /// Si riconoscono IOTA, locatori, zone CQ/ITU e i campi con un elenco (o con una parola chiave come "DOK P03").
    /// </summary>
    public static string[] Extract(string? comment, string call, IList<ExchangeField> fields, ValueLists? lists = null, Iota? iota = null,
        Func<string, bool>? isSpotterLocator = null)
    {
        var res = new string[fields.Count];
        for (int i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            res[i] = f.Kind switch
            {
                "iota" => FindIota(comment, iota) ?? "",
                "locator" => FindLocator(comment, false, isSpotterLocator) ?? "",
                "locator4" => FindLocator(comment, true, isSpotterLocator) ?? "",
                "cqzone" => FindZone(comment, false)?.ToString() ?? "",
                "ituzone" => FindZone(comment, true)?.ToString() ?? "",
                "rst" or "serial" or "number" or "power" or "year" => "",
                // campo di testo per la zona (IARU HF: "Zona ITU / HQ")
                "text" when f.List == null && (f.Id + " " + f.Label).Contains("ITU", StringComparison.OrdinalIgnoreCase) => FindZone(comment, true)?.ToString() ?? "",
                "text" when f.List == null && f.Id.Equals("zone", StringComparison.OrdinalIgnoreCase) => FindZone(comment, false)?.ToString() ?? "",
                _ => FindListCode(comment, f.List ?? (f.Kind == "state" ? "us_states" : null), lists, Keywords(f), call) ?? "",
            };
        }
        return res;
    }

    /// <summary>Unisce i valori: dove il primo è vuoto vale il secondo.</summary>
    public static string[] Merge(string[] first, string[]? second)
    {
        if (second == null) return first;
        var r = (string[])first.Clone();
        for (int i = 0; i < r.Length && i < second.Length; i++) if (string.IsNullOrEmpty(r[i])) r[i] = second[i] ?? "";
        return r;
    }
}
