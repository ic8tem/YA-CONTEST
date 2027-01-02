// YA-CONTEST — GPL-3.0-or-later
// Etichette e cartoline QSL semplici: CSV per la stampa unione delle etichette e cartolina SVG (una per nominativo).
using System.Globalization;
using System.Net;
using System.Text;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

public sealed class QslLabelOptions
{
    /// <summary>QSO massimi per etichetta/cartolina; oltre si crea un'altra etichetta per lo stesso nominativo.</summary>
    public int QsosPerLabel { get; set; } = 4;
    /// <summary>Testo QSL: "PSE QSL" o "TNX QSL".</summary>
    public string QslText { get; set; } = "PSE QSL";
    /// <summary>Manager QSL per nominativo (es. dati da QRZ.com); se presente l'etichetta riporta "via MANAGER".</summary>
    public IReadOnlyDictionary<string, string>? Managers { get; set; }
    /// <summary>Riga libera sotto il nominativo della cartolina (es. nome, QTH, locatore).</summary>
    public string CardSubtitle { get; set; } = "";
    /// <summary>Log di un gruppo: chi ha fatto il QSO. Ogni operatore ha le sue etichette, e il CSV ha la colonna STATION in fondo. Null = un nominativo solo.</summary>
    public Func<Qso, string>? StationOf { get; set; }
}

/// <summary>Un'etichetta: un nominativo con fino a N QSO.</summary>
public sealed class QslLabel
{
    public string Call { get; set; } = "";
    public string Via { get; set; } = "";
    /// <summary>Il nominativo della propria stazione; vuoto se il log ne ha uno solo.</summary>
    public string Station { get; set; } = "";
    public List<Qso> Qsos { get; } = new();
}

public static class QslLabelWriter
{
    /// <summary>Raggruppa i QSO (dupe esclusi) per nominativo, in ordine di tempo, a gruppi di <see cref="QslLabelOptions.QsosPerLabel"/>.</summary>
    public static List<QslLabel> Build(IEnumerable<Qso> qsos, QslLabelOptions? o = null)
    {
        o ??= new QslLabelOptions();
        int per = Math.Max(1, o.QsosPerLabel);
        var res = new List<QslLabel>();
        foreach (var g in qsos.Where(q => !q.IsDupe && q.Call.Length > 0)
                     .GroupBy(q => (Call: q.Call.ToUpperInvariant(), Station: o.StationOf?.Invoke(q) ?? "")).OrderBy(g => g.Key.Station, StringComparer.Ordinal).ThenBy(g => g.Key.Call, StringComparer.Ordinal))
        {
            string via = "";
            if (o.Managers != null && o.Managers.TryGetValue(g.Key.Call, out var m) && !string.IsNullOrWhiteSpace(m)
                && !m.Trim().Equals("NONE", StringComparison.OrdinalIgnoreCase)) via = m.Trim().ToUpperInvariant();
            var list = g.OrderBy(q => q.TimeUtc).ToList();
            for (int i = 0; i < list.Count; i += per)
            {
                var l = new QslLabel { Call = g.Key.Call, Via = via, Station = g.Key.Station };
                l.Qsos.AddRange(list.Skip(i).Take(per));
                res.Add(l);
            }
        }
        return res;
    }

    static string BandText(Qso q) => AdifWriter.AdifBand(q.Band.Length > 0 ? q.Band : Band.FromKHz(q.FreqKHz)?.Name ?? "");
    static string ModeText(Qso q) { var (m, s) = AdifWriter.AdifMode(q); return s.Length > 0 && m != "SSB" ? s : m; }
    static string Rst(Qso q) => q.SentRst.Length > 0 ? q.SentRst : (q.Mode is Mode.CW or Mode.RTTY or Mode.PSK ? "599" : q.Mode == Mode.SSB || q.Mode == Mode.FM || q.Mode == Mode.AM ? "59" : "");

    static string Csv(string s) => s.IndexOfAny(new[] { ',', '"', '\n', '\r', ';' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

    /// <summary>
    /// CSV per stampa unione: una riga per etichetta. Colonne: CALL, VIA, QSL, poi per ogni QSO DATE_n, UTC_n, BAND_n, MODE_n, RST_n.
    /// </summary>
    public static string WriteCsv(IEnumerable<Qso> qsos, QslLabelOptions? o = null)
    {
        o ??= new QslLabelOptions();
        int per = Math.Max(1, o.QsosPerLabel);
        var sb = new StringBuilder();
        var head = new List<string> { "CALL", "VIA", "QSL" };
        for (int i = 1; i <= per; i++) head.AddRange(new[] { $"DATE_{i}", $"UTC_{i}", $"BAND_{i}", $"MODE_{i}", $"RST_{i}" });
        if (o.StationOf != null) head.Add("STATION");
        sb.Append(string.Join(",", head)).Append("\r\n");
        foreach (var l in Build(qsos, o))
        {
            var row = new List<string> { l.Call, l.Via, o.QslText };
            for (int i = 0; i < per; i++)
            {
                if (i < l.Qsos.Count)
                {
                    var q = l.Qsos[i];
                    row.AddRange(new[]
                    {
                        q.TimeUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), q.TimeUtc.ToString("HHmm", CultureInfo.InvariantCulture),
                        BandText(q), ModeText(q), Rst(q),
                    });
                }
                else row.AddRange(new[] { "", "", "", "", "" });
            }
            if (o.StationOf != null) row.Add(l.Station);
            sb.Append(string.Join(",", row.Select(Csv))).Append("\r\n");
        }
        return sb.ToString();
    }

    static string X(string s) => WebUtility.HtmlEncode(s);

    /// <summary>Cartolina SVG 140×90 mm (formato QSL standard) per un'etichetta.</summary>
    public static string WriteSvgCard(StationInfo me, QslLabel l, QslLabelOptions? o = null)
    {
        o ??= new QslLabelOptions();
        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"140mm\" height=\"90mm\" viewBox=\"0 0 140 90\" font-family=\"Arial, Helvetica, sans-serif\">\n");
        sb.Append("<rect x=\"0.5\" y=\"0.5\" width=\"139\" height=\"89\" fill=\"white\" stroke=\"black\" stroke-width=\"0.4\"/>\n");
        sb.Append($"<text x=\"6\" y=\"16\" font-size=\"13\" font-weight=\"bold\">{X(me.Call.ToUpperInvariant())}</text>\n");
        var sub = o.CardSubtitle.Length > 0 ? o.CardSubtitle : (me.Locator.Length > 0 ? "Loc " + me.Locator.ToUpperInvariant() : "");
        if (sub.Length > 0) sb.Append($"<text x=\"6\" y=\"23\" font-size=\"4\">{X(sub)}</text>\n");
        sb.Append($"<text x=\"134\" y=\"14\" font-size=\"5\" text-anchor=\"end\">To Radio</text>\n");
        sb.Append($"<text x=\"134\" y=\"23\" font-size=\"9\" font-weight=\"bold\" text-anchor=\"end\">{X(l.Call)}</text>\n");
        if (l.Via.Length > 0) sb.Append($"<text x=\"134\" y=\"29\" font-size=\"4\" text-anchor=\"end\">via {X(l.Via)}</text>\n");
        string[] cols = { "Date", "UTC", "Band", "Mode", "RST" };
        double[] xs = { 8, 38, 58, 80, 104 };
        double y0 = 40;
        sb.Append($"<rect x=\"6\" y=\"{y0 - 5}\" width=\"128\" height=\"{7 + 6 * Math.Max(1, l.Qsos.Count)}\" fill=\"none\" stroke=\"black\" stroke-width=\"0.3\"/>\n");
        for (int c = 0; c < cols.Length; c++) sb.Append($"<text x=\"{xs[c]}\" y=\"{y0}\" font-size=\"3.6\" font-weight=\"bold\">{cols[c]}</text>\n");
        double y = y0 + 6;
        foreach (var q in l.Qsos)
        {
            string[] v =
            {
                q.TimeUtc.ToString("dd MMM yyyy", CultureInfo.InvariantCulture), q.TimeUtc.ToString("HHmm", CultureInfo.InvariantCulture),
                BandText(q), ModeText(q), Rst(q),
            };
            for (int c = 0; c < v.Length; c++) sb.Append($"<text x=\"{xs[c]}\" y=\"{y.ToString(CultureInfo.InvariantCulture)}\" font-size=\"3.6\">{X(v[c])}</text>\n");
            y += 6;
        }
        sb.Append($"<text x=\"134\" y=\"84\" font-size=\"5\" font-weight=\"bold\" text-anchor=\"end\">{X(o.QslText)}  73</text>\n");
        sb.Append("</svg>\n");
        return sb.ToString();
    }
}
