// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using System.Xml;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Dati per il messaggio di punteggio live (formato &lt;dynamicresults&gt; di N1MM / contestonlinescore).</summary>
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

    public static ScoreXmlInfo From(StationInfo me, string contest, ContestCategory cat) => new()
    {
        Contest = contest, Call = me.Call.ToUpperInvariant(), Ops = me.Operators, Category = cat, Club = me.Club,
        DxccCountry = me.Country, CqZone = me.CqZone, IaruZone = me.ItuZone, ArrlSection = me.Section, StPrvOth = me.State,
        Grid6 = me.Locator.ToUpperInvariant(),
    };
}

public static class ScoreXml
{
    /// <summary>
    /// Banda come la usa N1MM nel breakdown (metri per l'HF; per le microonde la convenzione è incerta:
    /// l'esempio N1MM usa "0.7" per 70 cm). DA VERIFICARE con i server.
    /// </summary>
    public static string BandName(string band) => band.ToLowerInvariant() switch
    {
        "70cm" => "0.7", "23cm" => "0.23", "13cm" => "0.13", "9cm" => "0.09", "6cm" => "0.06", "3cm" => "0.03", "1.2cm" => "0.012",
        var b => b,
    };

    /// <summary>Modo per il breakdown: CW, PH, DIG, oppure ALL.</summary>
    public static string ModeName(string mode) => mode.ToUpperInvariant() switch
    {
        "SSB" or "PH" or "FM" or "AM" => "PH",
        "CW" => "CW",
        "ALL" or "" => "ALL",
        _ => "DIG",
    };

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
            w.WriteElementString("ops", info.Ops);
            var c = info.Category;
            w.WriteStartElement("class");
            w.WriteAttributeString("power", c.Power);
            w.WriteAttributeString("assisted", c.Assisted);
            w.WriteAttributeString("transmitter", c.Transmitter);
            w.WriteAttributeString("ops", c.Operator);
            w.WriteAttributeString("bands", c.Band);
            w.WriteAttributeString("mode", c.Mode);
            w.WriteAttributeString("overlay", string.IsNullOrEmpty(c.Overlay) ? "N/A" : c.Overlay);
            w.WriteEndElement();
            w.WriteElementString("club", info.Club);
            w.WriteStartElement("qth");
            w.WriteElementString("dxcccountry", info.DxccCountry);
            w.WriteElementString("cqzone", info.CqZone > 0 ? info.CqZone.ToString(CultureInfo.InvariantCulture) : "");
            w.WriteElementString("iaruzone", info.IaruZone > 0 ? info.IaruZone.ToString(CultureInfo.InvariantCulture) : "");
            w.WriteElementString("arrlsection", info.ArrlSection);
            w.WriteElementString("stprvoth", info.StPrvOth);
            w.WriteElementString("grid6", info.Grid6);
            w.WriteEndElement();
            w.WriteStartElement("breakdown");
            int totQ = 0; long totP = 0;
            foreach (var b in score.ByBand)
            {
                var bn = BandName(b.Band); var mn = ModeName(b.Mode);
                Item(w, "qso", bn, mn, b.Qsos.ToString(CultureInfo.InvariantCulture));
                Item(w, "point", bn, mn, b.Points.ToString(CultureInfo.InvariantCulture));
                totQ += b.Qsos; totP += b.Points;
            }
            if (score.ByBand.Count == 0) { totQ = score.Qsos; totP = score.Points; }
            Item(w, "qso", "total", "ALL", score.Qsos > 0 ? score.Qsos.ToString(CultureInfo.InvariantCulture) : totQ.ToString(CultureInfo.InvariantCulture));
            Item(w, "point", "total", "ALL", score.Points > 0 ? score.Points.ToString(CultureInfo.InvariantCulture) : totP.ToString(CultureInfo.InvariantCulture));
            foreach (var kv in score.MultsById)
            {
                w.WriteStartElement("mult");
                w.WriteAttributeString("band", "total"); w.WriteAttributeString("mode", "ALL"); w.WriteAttributeString("type", kv.Key);
                w.WriteString(kv.Value.ToString(CultureInfo.InvariantCulture));
                w.WriteEndElement();
            }
            w.WriteEndElement();
            w.WriteElementString("score", score.Score.ToString(CultureInfo.InvariantCulture));
            w.WriteElementString("timestamp", (timestampUtc ?? DateTime.UtcNow).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            w.WriteEndElement();
        }
        return sb.ToString();
    }

    static void Item(XmlWriter w, string name, string band, string mode, string value)
    {
        w.WriteStartElement(name);
        w.WriteAttributeString("band", band);
        w.WriteAttributeString("mode", mode);
        w.WriteString(value);
        w.WriteEndElement();
    }
}
