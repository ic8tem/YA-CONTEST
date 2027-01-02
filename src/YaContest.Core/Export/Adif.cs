// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Opzioni ADIF: dati della stazione e id del contest (CONTEST_ID).</summary>
public sealed class AdifOptions
{
    public string ContestId { get; set; } = "";
    public string ProgramId { get; set; } = "YA-CONTEST";
    public string ProgramVersion { get; set; } = "0.1";
    /// <summary>Log di stazione: i campi ricevuti sono RST, nome, QTH e locatore (NAME, QTH, GRIDSQUARE), non uno scambio di contest.</summary>
    public bool StationLog { get; set; }
    /// <summary>Nominativo e locatore con cui è stato fatto ogni QSO, dove nel log ci sono più operatori ognuno col suo; null = quelli della stazione.</summary>
    public Func<Qso, (string Call, string Locator)>? StationOf { get; set; }
    /// <summary>Log «Attivazione»: le mie referenze, per i QSO che non ne hanno di scritte.</summary>
    public string? OwnRefs { get; set; }
}

/// <summary>Scrittura ADIF 3 (.adi).</summary>
public static class AdifWriter
{
    static readonly Dictionary<string, string> BandNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["160"] = "160m", ["80"] = "80m", ["60"] = "60m", ["40"] = "40m", ["30"] = "30m", ["20"] = "20m", ["17"] = "17m",
        ["15"] = "15m", ["12"] = "12m", ["10"] = "10m", ["6"] = "6m", ["4"] = "4m", ["2"] = "2m", ["1.25m"] = "1.25m", ["70cm"] = "70cm", ["33cm"] = "33cm",
        ["23cm"] = "23cm", ["13cm"] = "13cm", ["9cm"] = "9cm", ["6cm"] = "6cm", ["3cm"] = "3cm", ["1.2cm"] = "1.25cm", ["6mm"] = "6mm", ["4mm"] = "4mm", ["2.5mm"] = "2.5mm", ["2mm"] = "2mm", ["1.2mm"] = "1mm",
    };

    public static string AdifBand(string band) => BandNames.TryGetValue(band, out var b) ? b : band;

    public static string BandFromAdif(string adifBand)
    {
        var a = adifBand.Trim().ToLowerInvariant();
        foreach (var kv in BandNames) if (kv.Value == a) return kv.Key;
        return a.EndsWith("m") && !a.EndsWith("cm") ? a[..^1] : a;
    }

    /// <summary>MODE e SUBMODE ADIF.</summary>
    public static (string Mode, string Submode) AdifMode(Mode m, double khz = 0) => m switch
    {
        Mode.CW => ("CW", ""),
        Mode.SSB => ("SSB", khz > 0 ? (khz < 10000 && !(khz >= 5000 && khz < 5500) ? "LSB" : "USB") : ""),
        Mode.FM => ("FM", ""),
        Mode.AM => ("AM", ""),
        Mode.RTTY => ("RTTY", ""),
        Mode.PSK => ("PSK", "PSK31"),
        Mode.FT8 => ("FT8", ""),
        Mode.FT4 => ("MFSK", "FT4"),
        Mode.MSK144 => ("MSK144", ""),
        Mode.JT6M => ("JT6M", ""),
        Mode.FSK441 => ("FSK441", ""),
        _ => ("DATA", ""),
    };

    /// <summary>MODE e SUBMODE di un QSO: per i digitali senza un nome nel programma quelli veri, se si sanno (Q65, JT65…).</summary>
    public static (string Mode, string Submode) AdifMode(Qso q) =>
        q.Mode == Mode.DIGI && q.DigitalMode is { Length: > 0 } d ? d.IndexOf('/') is var i and > 0 ? (d[..i], d[(i + 1)..]) : (d, "") : AdifMode(q.Mode, q.FreqKHz);

    // modi che in ADIF sono sottomodi di MFSK
    static readonly string[] Mfsk = { "Q65", "FST4", "FST4W", "JS8", "JTMS" };
    /// <summary>Nome dato da WSJT-X → «MODE/SUBMODE» ADIF; null se il modo ha già un nome nel programma.</summary>
    public static string? DigitalName(string name) =>
        name.Length == 0 || Net.WsjtxContest.ModeOf(name) != Mode.DIGI || name is "DATA" or "DIGI" ? null : Mfsk.Contains(name) ? "MFSK/" + name : name;

    static readonly string[] Props = { "AS", "AUE", "AUR", "BS", "ECH", "EME", "ES", "F2", "FAI", "GWAVE", "INTERNET", "ION", "IRL", "LOS", "MS", "RPT", "RS", "SAT", "TEP", "TR" };
    /// <summary>Sigla ADIF della propagazione, o null se non è una di quelle.</summary>
    public static string? PropName(string name) => Array.Find(Props, p => p == name.Trim().ToUpperInvariant());

    internal static void F(StringBuilder sb, string name, string? value)
    {
        if (string.IsNullOrEmpty(value)) return;
        // lunghezza in byte: il file è UTF-8 e gli altri programmi contano i byte («Nicolò» = 7)
        sb.Append('<').Append(name).Append(':').Append(Encoding.UTF8.GetByteCount(value!).ToString(CultureInfo.InvariantCulture)).Append('>').Append(value).Append(' ');
    }

    public static string Write(StationInfo me, AdifOptions o, IEnumerable<Qso> log)
    {
        var sb = new StringBuilder();
        sb.Append("YA-CONTEST ADIF export\r\n");
        F(sb, "ADIF_VER", "3.1.4"); F(sb, "PROGRAMID", o.ProgramId); F(sb, "PROGRAMVERSION", o.ProgramVersion);
        F(sb, "CREATED_TIMESTAMP", DateTime.UtcNow.ToString("yyyyMMdd HHmmss", CultureInfo.InvariantCulture));
        sb.Append("<EOH>\r\n");
        foreach (var q in log.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id))
        {
            F(sb, "CALL", q.Call.ToUpperInvariant());
            F(sb, "QSO_DATE", q.TimeUtc.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
            F(sb, "TIME_ON", q.TimeUtc.ToString("HHmmss", CultureInfo.InvariantCulture));
            F(sb, "BAND", AdifBand(q.Band.Length > 0 ? q.Band : Band.FromKHz(q.FreqKHz)?.Name ?? ""));
            if (q.FreqKHz > 0) F(sb, "FREQ", (q.FreqKHz / 1000.0).ToString("0.000###", CultureInfo.InvariantCulture));
            var (mode, sub) = AdifMode(q);
            F(sb, "MODE", mode); F(sb, "SUBMODE", sub); F(sb, "PROP_MODE", q.PropMode);
            F(sb, "RST_SENT", q.SentRst); F(sb, "RST_RCVD", q.RcvdRst);
            if (o.StationLog)
            {
                F(sb, "NAME", q.Exch(1)); F(sb, "QTH", q.Exch(2));
                if (Geo.Locator.IsValid(q.Exch(3))) F(sb, "GRIDSQUARE", q.Exch(3).ToUpperInvariant());
            }
            else
            {
            if (q.SentNr > 0) F(sb, "STX", q.SentNr.ToString(CultureInfo.InvariantCulture));
            var sentStr = q.SentExch.Trim();
            F(sb, "STX_STRING", sentStr);
            // ricevuto: numero progressivo (SRX) e stringa completa (SRX_STRING, RST escluso)
            var rc = q.RcvdExch.Where(x => x.Trim().Length > 0).ToList();
            if (rc.Count > 0 && rc[0] == q.RcvdRst) rc.RemoveAt(0);
            var nr = rc.FirstOrDefault(x => x.All(char.IsDigit) && x.Length <= 5 && !(x.Length == 3 && x == q.RcvdRst));
            if (nr != null && int.TryParse(nr, out var srx)) F(sb, "SRX", srx.ToString(CultureInfo.InvariantCulture));
            F(sb, "SRX_STRING", string.Join(" ", rc));
            // scambio ricevuto completo, campo per campo, per rileggerlo senza ambiguità (RST non in testa, campi vuoti)
            F(sb, "APP_YACONTEST_RCVD", string.Join("|", q.RcvdExch));
            var grid = rc.FirstOrDefault(x => x.Length >= 4 && Geo.Locator.IsValid(x));
            F(sb, "GRIDSQUARE", grid?.ToUpperInvariant());
            F(sb, "CONTEST_ID", o.ContestId);
            }
            if (q.DistanceKm > 0) F(sb, "DISTANCE", q.DistanceKm.ToString(CultureInfo.InvariantCulture));
            var own = o.StationOf?.Invoke(q);
            F(sb, "OPERATOR", own?.Call ?? (q.Operator.Length > 0 ? q.Operator.ToUpperInvariant() : null));
            F(sb, "STATION_CALLSIGN", (own?.Call ?? (q.Station.Length > 0 ? q.Station : me.Call)).ToUpperInvariant());
            F(sb, "MY_GRIDSQUARE", (own?.Locator ?? me.Locator).ToUpperInvariant());
            if (q.CqZone > 0) F(sb, "CQZ", q.CqZone.ToString(CultureInfo.InvariantCulture));
            if (q.ItuZone > 0) F(sb, "ITUZ", q.ItuZone.ToString(CultureInfo.InvariantCulture));
            F(sb, "COMMENT", q.Comment);
            if (q.XQso) F(sb, "APP_YACONTEST_XQSO", "Y");
            foreach (var (name, value) in Contest.Activation.AdifFields(q, o.OwnRefs)) F(sb, name, value);
            sb.Append("<EOR>\r\n");
        }
        return sb.ToString();
    }
}

/// <summary>Lettura ADIF (.adi). Restituisce i record come dizionari e come QSO.</summary>
public static class AdifReader
{
    /// <summary>Record grezzi (nome campo maiuscolo → valore), header escluso.</summary>
    public static List<Dictionary<string, string>> ParseRecords(string text)
    {
        var res = new List<Dictionary<string, string>>();
        int i = 0;
        // header: tutto fino a <EOH> se il file non inizia con '<'
        int eoh = text.IndexOf("<EOH>", StringComparison.OrdinalIgnoreCase);
        if (eoh >= 0) i = eoh + 5;
        var cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        while (i < text.Length)
        {
            int lt = text.IndexOf('<', i);
            if (lt < 0) break;
            int gt = text.IndexOf('>', lt);
            if (gt < 0) break;
            var tag = text.Substring(lt + 1, gt - lt - 1);
            i = gt + 1;
            var parts = tag.Split(':');
            var name = parts[0].Trim().ToUpperInvariant();
            if (name == "EOR") { if (cur.Count > 0) res.Add(cur); cur = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); continue; }
            if (name == "EOH") { cur.Clear(); continue; }
            if (parts.Length < 2 || !int.TryParse(parts[1], out var len)) continue;
            int end = ValueEnd(text, i, Math.Max(0, len));
            cur[name] = text[i..end];
            i = end;
        }
        return res;
    }

    /// <summary>
    /// Fine di un valore lungo <paramref name="len"/>: in byte UTF-8 (i file di oggi e quelli dei programmi che contano i byte) o in
    /// caratteri (i nostri file di prima, e chi conta così). Con lettere accentate i due conti danno punti diversi: vale quello dopo
    /// il quale comincia un altro campo.
    /// </summary>
    static int ValueEnd(string text, int start, int len)
    {
        int chars = Math.Min(text.Length, len > text.Length - start ? text.Length : start + len);
        int b = 0, i = start;
        while (i < text.Length && b < len)
        {
            int n = char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]) ? 2 : 1;
            b += Encoding.UTF8.GetByteCount(text.AsSpan(i, n)); i += n;
        }
        if (i == chars) return chars;
        bool FieldAfter(int p) { while (p < text.Length && char.IsWhiteSpace(text[p])) p++; return p == text.Length || text[p] == '<'; }
        bool whole = b == len;   // il conto in byte non cade a metà di una lettera
        return whole && FieldAfter(i) || whole && !FieldAfter(chars) ? i : chars;
    }

    /// <param name="stationLog">Verso il log di stazione: RST, nome, QTH e locatore; contest e scambio finiscono nella nota.</param>
    public static List<Qso> Parse(string text, bool stationLog = false)
    {
        var res = new List<Qso>();
        foreach (var r in ParseRecords(text))
        {
            string G(string k) => r.TryGetValue(k, out var v) ? v.Trim() : "";
            DateTime.TryParseExact(G("QSO_DATE") + G("TIME_ON").PadRight(6, '0').Substring(0, 6), "yyyyMMddHHmmss", CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var ts);
            double.TryParse(G("FREQ"), NumberStyles.Float, CultureInfo.InvariantCulture, out var mhz);
            var band = G("BAND").Length > 0 ? AdifWriter.BandFromAdif(G("BAND")) : Band.FromKHz(mhz * 1000)?.Name ?? "";
            var rcvd = new List<string>();
            if (G("SRX_STRING").Length > 0) rcvd.AddRange(G("SRX_STRING").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
            else
            {
                if (G("SRX").Length > 0) rcvd.Add(G("SRX"));
                if (G("GRIDSQUARE").Length > 0) rcvd.Add(G("GRIDSQUARE").ToUpperInvariant());
            }
            if (G("RST_RCVD").Length > 0) rcvd.Insert(0, G("RST_RCVD"));
            if (r.ContainsKey("APP_YACONTEST_RCVD")) { rcvd.Clear(); rcvd.AddRange(r["APP_YACONTEST_RCVD"].Split('|')); while (rcvd.Count > 0 && rcvd[^1].Length == 0) rcvd.RemoveAt(rcvd.Count - 1); }   // file scritto da YA-CONTEST
            var note = G("COMMENT");
            if (stationLog)
            {
                rcvd = new List<string> { G("RST_RCVD"), G("NAME").ToUpperInvariant(), G("QTH").ToUpperInvariant(), G("GRIDSQUARE").ToUpperInvariant() };
                if (G("CONTEST_ID").Length > 0) note = ContestNote(G("CONTEST_ID"), G("STX_STRING"), G("SRX_STRING").Length > 0 ? G("SRX_STRING") : G("SRX"), note);
            }
            var q = new Qso
            {
                TimeUtc = DateTime.SpecifyKind(ts, DateTimeKind.Utc),
                FreqKHz = mhz * 1000,
                Band = band,
                Mode = MapMode(G("MODE"), G("SUBMODE")),
                Call = G("CALL").ToUpperInvariant(),
                SentRst = G("RST_SENT"),
                RcvdRst = G("RST_RCVD"),
                SentExch = stationLog ? G("RST_SENT") : G("STX_STRING"),
                SentNr = !stationLog && int.TryParse(G("STX"), out var stx) ? stx : 0,
                RcvdExch = rcvd.ToArray(),
                Operator = G("OPERATOR"),
                Comment = note, XQso = G("APP_YACONTEST_XQSO") == "Y",
                Station = G("STATION_CALLSIGN"),
                DistanceKm = int.TryParse(G("DISTANCE"), out var d) ? d : 0,
            };
            if (q.Mode == Mode.DIGI && G("MODE").ToUpperInvariant() is { Length: > 0 } dm and not ("DATA" or "DIGI")) q.DigitalMode = G("SUBMODE").Length > 0 ? dm + "/" + G("SUBMODE").ToUpperInvariant() : dm;
            q.PropMode = AdifWriter.PropName(G("PROP_MODE"));
            if (G("APP_YACONTEST_MYREFS").Length > 0) q.MyRefs = G("APP_YACONTEST_MYREFS");
            res.Add(q);
        }
        return res;
    }

    /// <summary>Nota di un QSO di contest nel log di stazione: «WAE-DX-RTTY · inviato 599 001 · ricevuto 599 123».</summary>
    public static string ContestNote(string contest, string sent, string rcvd, string note) =>
        string.Join(" · ", new[] { contest, sent.Trim().Length > 0 ? "inviato " + sent.Trim() : "", rcvd.Trim().Length > 0 ? "ricevuto " + rcvd.Trim() : "", note }.Where(x => x.Length > 0));

    public static Mode MapMode(string mode, string sub)
    {
        var m = mode.ToUpperInvariant(); var s = sub.ToUpperInvariant();
        if (m == "MFSK" && s == "FT4") return Mode.FT4;
        return m switch
        {
            "CW" => Mode.CW, "SSB" or "USB" or "LSB" => Mode.SSB, "FM" => Mode.FM, "AM" => Mode.AM, "RTTY" => Mode.RTTY,
            "PSK" or "PSK31" or "PSK63" => Mode.PSK, "FT8" => Mode.FT8, "FT4" => Mode.FT4,
            "MSK144" => Mode.MSK144, "JT6M" => Mode.JT6M, "FSK441" => Mode.FSK441, _ => Mode.DIGI,
        };
    }
}
