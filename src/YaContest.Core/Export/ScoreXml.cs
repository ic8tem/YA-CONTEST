// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>
/// Dati per il messaggio di punteggio live &lt;dynamicresults&gt; (lo schema di N1MM/Win-Test/DXLog accettato da
/// contestonlinescore.com e contest.run). Specifiche: https://blog.contestonlinescore.com/online-scoring-xml-specification/
/// e https://contest.run/#/help/develop .
/// </summary>
public sealed class ScoreXmlInfo
{
    public string Contest { get; set; } = "";
    public string Call { get; set; } = "";
    public string Ops { get; set; } = "";
    public ContestCategory Category { get; set; } = new();
    public string Club { get; set; } = "";
    public string DxccCountry { get; set; } = "";
    public int CqZone { get; set; }
    public int IaruZone { get; set; }
    public string ArrlSection { get; set; } = "";
    public string StPrvOth { get; set; } = "";
    public string Grid6 { get; set; } = "";
    /// <summary>Nome del programma nel campo &lt;soft&gt;.</summary>
    public string Soft { get; set; } = "YA-CONTEST";
    public string Version { get; set; } = "";
    /// <summary>Id del moltiplicatore della definizione → tipo riconosciuto dai server (zone, country, state, gridsquare, wpxprefix, prefix, hq).</summary>
    public Dictionary<string, string> MultTypes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public static ScoreXmlInfo From(StationInfo me, string contest, ContestCategory cat, ContestDefinition? def = null, string version = "") => new()
    {
        Contest = contest, Call = me.Call.ToUpperInvariant(), Ops = ScoreXml.OpsList(me.Operators, me.Call), Category = cat, Club = me.Club,
        DxccCountry = me.Country, CqZone = me.CqZone, IaruZone = me.ItuZone, ArrlSection = me.Section,
        StPrvOth = me.State.Length > 0 ? me.State : me.Province,
        Grid6 = me.Locator.ToUpperInvariant(), Version = version,
        MultTypes = def == null ? new(StringComparer.OrdinalIgnoreCase) : ScoreXml.MultTypesOf(def),
    };
}

public static class ScoreXml
{
    /// <summary>Tipi di moltiplicatore che i server riconoscono (solo minuscolo).</summary>
    public static readonly string[] KnownMultTypes = { "zone", "country", "state", "gridsquare", "wpxprefix", "prefix", "hq" };

    /// <summary>Tipo di moltiplicatore per il server, dalla sorgente della regola della definizione.</summary>
    public static string MultType(MultRule r)
    {
        var src = (r.Source ?? "").ToLowerInvariant();
        var id = (r.Id ?? "").ToLowerInvariant();
        if (id.Contains("hq") || (r.Label ?? "").Contains("HQ", StringComparison.Ordinal)) return "hq";
        return src switch
        {
            "cqzone" or "ituzone" => "zone",
            "dxcc" or "waedxcc" => "country",
            "wpx" => "wpxprefix",
            "locator4" => "gridsquare",
            "callarea" or "waecallarea" or "commonwealtharea" => "prefix",
            _ when src.StartsWith("rcvd:") && (src.Contains("zone") || src.Contains("zn")) => "zone",
            _ when src.StartsWith("rcvd:") && (src.Contains("loc") || src.Contains("grid") || src.Contains("wwl")) => "gridsquare",
            _ => "state",
        };
    }

    public static Dictionary<string, string> MultTypesOf(ContestDefinition def)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var r in def.Mults) { var t = MultType(r); d[r.Id] = t; d[r.Id + "+"] = t; }
        return d;
    }

    /// <summary>&lt;ops&gt;: solo nominativi separati da virgola, al massimo 250 caratteri (regola di contestonlinescore).</summary>
    public static string OpsList(string operators, string call)
    {
        var calls = (operators ?? "").ToUpperInvariant().Split(new[] { ' ', ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(c => c.Any(char.IsDigit) && c.All(ch => char.IsLetterOrDigit(ch) || ch == '/')).Distinct().ToList();
        if (calls.Count == 0 && !string.IsNullOrWhiteSpace(call)) calls.Add(call.Trim().ToUpperInvariant());
        var s = string.Join(",", calls);
        while (s.Length > 250 && calls.Count > 1) { calls.RemoveAt(calls.Count - 1); s = string.Join(",", calls); }
        return s;
    }

    /// <summary>
    /// Banda del breakdown: metri senza "m" (160, 80 … 6, 2), come negli esempi di contestonlinescore e contest.run;
    /// UHF e microonde in metri decimali come nell'elenco delle categorie di contestonlinescore (0.70, 0.23 …).
    /// </summary>
    public static string BandName(string band)
    {
        var b = (band ?? "").Trim().ToLowerInvariant();
        switch (b)
        {
            case "70cm": return "0.70";
            case "33cm": return "0.33";
            case "23cm": return "0.23";
            case "13cm": return "0.13";
            case "9cm": return "0.09";
            case "6cm": return "0.05";
            case "3cm": return "0.03";
            case "1.2cm": return "0.012";
        }
        if (b.EndsWith("m") && double.TryParse(b[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out _)) return b[..^1];
        return b;
    }

    /// <summary>Banda della categoria (attributo bands=): le bande UHF di Cabrillo (432, 1.2G…) come le scrive contestonlinescore.</summary>
    public static string CategoryBand(string band) => (band ?? "").ToUpperInvariant() switch
    {
        "222" => "1.25M", "432" => "0.70M", "902" => "0.33M", "1.2G" => "0.23M", "2.3G" => "0.13M", "3.4G" => "0.09M",
        "5.7G" => "0.05M", "10G" => "0.03M", "" => "ALL",
        var x => x,
    };

    /// <summary>Modo per il breakdown: CW, PH, RTTY, DIGI, oppure ALL.</summary>
    public static string ModeName(string mode) => (mode ?? "").ToUpperInvariant() switch
    {
        "SSB" or "PH" or "FM" or "AM" or "USB" or "LSB" => "PH",
        "CW" => "CW",
        "RTTY" or "RY" => "RTTY",
        "ALL" or "" or "MIXED" => "ALL",
        _ => "DIGI",
    };

    static string N(long v) => v.ToString(CultureInfo.InvariantCulture);

    public static string Build(ScoreXmlInfo info, ScoreResult score, DateTime? timestampUtc = null)
    {
        var settings = new XmlWriterSettings { Indent = true, OmitXmlDeclaration = true, Encoding = new UTF8Encoding(false) };
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\"?>\n");
        using (var w = XmlWriter.Create(sb, settings))
        {
            w.WriteStartElement("dynamicresults");
            w.WriteElementString("contest", info.Contest);
            w.WriteElementString("call", info.Call);
            w.WriteElementString("ops", info.Ops.Length > 0 ? info.Ops : info.Call);
            w.WriteElementString("soft", info.Soft);
            w.WriteElementString("version", info.Version);
            var c = info.Category;
            w.WriteStartElement("class");
            w.WriteAttributeString("power", c.Power);
            w.WriteAttributeString("assisted", string.IsNullOrEmpty(c.Assisted) ? "NON-ASSISTED" : c.Assisted);
            w.WriteAttributeString("transmitter", c.Transmitter);
            w.WriteAttributeString("ops", c.Operator);
            w.WriteAttributeString("bands", CategoryBand(c.Band));
            w.WriteAttributeString("mode", c.Mode);
            w.WriteAttributeString("overlay", string.IsNullOrEmpty(c.Overlay) ? "N/A" : c.Overlay);
            // attributi in più di contest.run (gli altri server li ignorano)
            w.WriteAttributeString("station", string.IsNullOrEmpty(c.Station) ? "N/A" : c.Station);
            w.WriteAttributeString("time", string.IsNullOrEmpty(c.Time) ? "N/A" : c.Time);
            w.WriteEndElement();
            w.WriteElementString("club", info.Club);
            w.WriteStartElement("qth");
            w.WriteElementString("dxcccountry", info.DxccCountry);
            w.WriteElementString("cqzone", info.CqZone > 0 ? info.CqZone.ToString(CultureInfo.InvariantCulture) : "");
            w.WriteElementString("iaruzone", info.IaruZone > 0 ? info.IaruZone.ToString(CultureInfo.InvariantCulture) : "");
            w.WriteElementString("arrlsection", info.ArrlSection);
            w.WriteElementString("stprvoth", info.StPrvOth);
            if (info.Grid6.Length >= 6) w.WriteElementString("grid6", info.Grid6[..6]);
            else if (info.Grid6.Length >= 4) w.WriteElementString("grid4", info.Grid6[..4]);
            w.WriteEndElement();

            w.WriteStartElement("breakdown");
            string TypeOf(string id) => info.MultTypes.TryGetValue(id, out var t) ? t : id.TrimEnd('+').ToLowerInvariant() switch
            {
                var k when KnownMultTypes.Contains(k) => k,
                "dxcc" or "cty" => "country",
                "wpx" or "pfx" => "wpxprefix",
                "wwl" or "loc" or "grid" => "gridsquare",
                "itu" => "zone",
                _ => "state",
            };
            Dictionary<string, int> ByType(Dictionary<string, int> m)
            {
                var d = new Dictionary<string, int>();
                foreach (var (k, v) in m) { var t = TypeOf(k); d[t] = d.GetValueOrDefault(t) + v; }
                return d;
            }
            // righe per banda: il motore conta per banda (tutti i modi insieme), quindi modo ALL
            foreach (var g in score.ByBand.GroupBy(b => (Band: BandName(b.Band), Mode: ModeName(b.Mode))))
            {
                Item(w, "qso", g.Key.Band, g.Key.Mode, N(g.Sum(x => x.Qsos)));
                Item(w, "point", g.Key.Band, g.Key.Mode, N(g.Sum(x => (long)x.Points)));
                var bm = new Dictionary<string, int>();
                foreach (var b in g) foreach (var (k, v) in b.Mults) bm[k] = bm.GetValueOrDefault(k) + v;
                foreach (var (t, v) in ByType(bm)) Mult(w, g.Key.Band, g.Key.Mode, t, v);
            }
            long totQ = score.Qsos > 0 ? score.Qsos : score.ByBand.Sum(b => b.Qsos);
            long totP = score.Points > 0 ? score.Points : score.ByBand.Sum(b => (long)b.Points);
            // riepilogo finale obbligatorio: una riga per ogni tipo di moltiplicatore
            Item(w, "qso", "total", "ALL", N(totQ));
            foreach (var (t, v) in ByType(score.MultsById)) Mult(w, "total", "ALL", t, v);
            Item(w, "point", "total", "ALL", N(totP));
            w.WriteEndElement();
            w.WriteElementString("score", N(score.Score));
            w.WriteElementString("timestamp", (timestampUtc ?? DateTime.UtcNow).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            w.WriteEndElement();
        }
        return sb.ToString();
    }

    /// <summary>Stesso XML con un altro identificativo del contest (ogni server ha i suoi nomi per alcuni contest).</summary>
    public static string WithContest(string xml, string contestId)
    {
        try
        {
            var doc = XDocument.Parse(xml);
            var el = doc.Root?.Element("contest");
            if (el == null || el.Value == contestId) return xml;
            el.Value = contestId;
            return "<?xml version=\"1.0\"?>\n" + doc.Root!.ToString();
        }
        catch (XmlException) { return xml; }
    }

    static void Item(XmlWriter w, string name, string band, string mode, string value)
    {
        w.WriteStartElement(name);
        w.WriteAttributeString("band", band);
        w.WriteAttributeString("mode", mode);
        w.WriteString(value);
        w.WriteEndElement();
    }

    static void Mult(XmlWriter w, string band, string mode, string type, int value)
    {
        w.WriteStartElement("mult");
        w.WriteAttributeString("band", band);
        w.WriteAttributeString("mode", mode);
        w.WriteAttributeString("type", type);
        w.WriteString(value.ToString(CultureInfo.InvariantCulture));
        w.WriteEndElement();
    }
}
