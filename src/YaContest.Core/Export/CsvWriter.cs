// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Esportazione CSV per Excel: separatore ';', UTF-8 con BOM, virgola decimale (opzionale).</summary>
public static class CsvWriter
{
    public static readonly string[] Header =
    {
        "Nr", "Data", "Ora", "Frequenza kHz", "Banda", "Modo", "Nominativo", "RST inviato", "Scambio inviato", "Nr inviato",
        "RST ricevuto", "Scambio ricevuto", "Punti", "Doppio", "Nuovi moltiplicatori", "Paese", "Continente", "Zona CQ", "Zona ITU",
        "Distanza km", "Operatore", "Radio", "Run", "Stazione", "Commento",
    };

    public static string Escape(string? v)
    {
        v ??= "";
        if (v.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0) return "\"" + v.Replace("\"", "\"\"") + "\"";
        // evita che Excel interpreti come formula o tolga zeri iniziali (es. "001")
        if (v.Length > 0 && (v[0] == '=' || v[0] == '+' || v[0] == '-' || v[0] == '@')) return "'" + v;
        return v;
    }

    /// <param name="stationOf">Log di un gruppo: chi ha fatto il QSO, per le colonne Operatore e Stazione.</param>
    public static string Write(IEnumerable<Qso> log, bool decimalComma = true, Func<Qso, string>? stationOf = null)
    {
        var nf = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        if (decimalComma) nf.NumberDecimalSeparator = ",";
        var sb = new StringBuilder();
        sb.Append(string.Join(";", Header)).Append("\r\n");
        int i = 0;
        foreach (var q in log.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id))
        {
            i++;
            var own = stationOf?.Invoke(q);
            var cells = new[]
            {
                i.ToString(CultureInfo.InvariantCulture), q.TimeUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                q.TimeUtc.ToString("HH:mm:ss", CultureInfo.InvariantCulture), q.FreqKHz.ToString("0.###", nf), q.Band, q.Mode.ToString(),
                q.Call, q.SentRst, q.SentExch, q.SentNr > 0 ? q.SentNr.ToString(CultureInfo.InvariantCulture) : "",
                q.RcvdRst, string.Join(" ", q.RcvdExch), q.Points.ToString(CultureInfo.InvariantCulture), q.XQso ? "X" : q.IsDupe ? "D" : "",
                string.Join(" ", q.NewMults), q.Country, q.Continent, q.CqZone > 0 ? q.CqZone.ToString(CultureInfo.InvariantCulture) : "",
                q.ItuZone > 0 ? q.ItuZone.ToString(CultureInfo.InvariantCulture) : "", q.DistanceKm > 0 ? q.DistanceKm.ToString(CultureInfo.InvariantCulture) : "",
                own ?? q.Operator, q.Radio.ToString(CultureInfo.InvariantCulture), q.IsRun ? "R" : "S", own ?? q.Station, q.Comment,
            };
            sb.Append(string.Join(";", cells.Select(Escape))).Append("\r\n");
        }
        return sb.ToString();
    }

    /// <summary>Byte del file con BOM UTF-8 (necessario perché Excel riconosca gli accenti).</summary>
    public static byte[] ToBytes(IEnumerable<Qso> log, bool decimalComma = true)
    {
        var body = Encoding.UTF8.GetBytes(Write(log, decimalComma));
        var bom = Encoding.UTF8.GetPreamble();
        var res = new byte[bom.Length + body.Length];
        Buffer.BlockCopy(bom, 0, res, 0, bom.Length);
        Buffer.BlockCopy(body, 0, res, bom.Length, body.Length);
        return res;
    }

    public static void Save(string path, IEnumerable<Qso> log, bool decimalComma = true) => File.WriteAllBytes(path, ToBytes(log, decimalComma));
}
