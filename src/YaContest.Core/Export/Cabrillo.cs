// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Categorie Cabrillo 3.0 (valori come da specifica, es. SINGLE-OP, ASSISTED, ALL, MIXED, HIGH...).</summary>
public sealed class ContestCategory
{
    public string Operator { get; set; } = "SINGLE-OP";
    public string Assisted { get; set; } = "NON-ASSISTED";
    public string Band { get; set; } = "ALL";
    public string Mode { get; set; } = "MIXED";
    public string Power { get; set; } = "HIGH";
    public string Station { get; set; } = "FIXED";
    public string Time { get; set; } = "";
    public string Transmitter { get; set; } = "ONE";
    public string Overlay { get; set; } = "";

    /// <summary>Valori Cabrillo 3.0 ammessi per CATEGORY-BAND (anche VHF/UHF/SHF).</summary>
    public static readonly string[] Bands =
        { "ALL", "160M", "80M", "40M", "20M", "15M", "10M", "6M", "4M", "2M", "222", "432", "902", "1.2G", "2.3G", "3.4G", "5.7G", "10G", "24G", "47G", "75G", "122G", "134G", "241G", "LIGHT", "VHF-3-BAND", "VHF-FM-ONLY" };

    static string[] Words(string? text) => (text ?? "").ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    static bool IsBand(string w) => Array.IndexOf(Bands, w) >= 0;
    static bool IsMode(string w) => w is "CW" or "SSB" or "RTTY" or "MIXED" or "FM" or "DIGI";

    /// <summary>È una delle parole che <see cref="Parse"/> capisce.</summary>
    public static bool IsWord(string w) => IsMode(w) || IsBand(w) || w.StartsWith("SINGLE", StringComparison.Ordinal) || w.StartsWith("MULTI", StringComparison.Ordinal) || w is "CHECKLOG" or "HIGH" or "LOW" or "QRP" or "ASSISTED" or "NON-ASSISTED"
        or "ONE" or "TWO" or "LIMITED" or "UNLIMITED" or "SWL" or "FIXED" or "MOBILE" or "PORTABLE" or "ROVER" or "ROVER-LIMITED" or "ROVER-UNLIMITED" or "EXPEDITION" or "HQ" or "SCHOOL" or "EXPLORER"
        or "6-HOURS" or "8-HOURS" or "12-HOURS" or "24-HOURS" or "6H" or "CLASSIC" or "ROOKIE" or "YOUTH" or "TB-WIRES" or "NOVICE-TECH" or "OVER-50" or "RESTRICTED" or "OPEN";

    /// <summary>Legge la categoria salvata come parole Cabrillo separate da spazi (es. "SINGLE-OP ASSISTED ALL LOW CW").</summary>
    public static ContestCategory Parse(string? text)
    {
        var c = new ContestCategory();
        foreach (var p in Words(text))
        {
            if (p.StartsWith("SINGLE") || p.StartsWith("MULTI") || p == "CHECKLOG") c.Operator = p;
            else if (p is "HIGH" or "LOW" or "QRP") c.Power = p;
            else if (p is "ASSISTED" or "NON-ASSISTED") c.Assisted = p;
            else if (IsMode(p)) c.Mode = p;
            else if (IsBand(p)) c.Band = p;
            else if (p is "ONE" or "TWO" or "LIMITED" or "UNLIMITED" or "SWL") c.Transmitter = p;
            else if (p is "FIXED" or "MOBILE" or "PORTABLE" or "ROVER" or "ROVER-LIMITED" or "ROVER-UNLIMITED" or "EXPEDITION" or "HQ" or "SCHOOL" or "EXPLORER") c.Station = p;
            else if (p is "6-HOURS" or "8-HOURS" or "12-HOURS" or "24-HOURS" or "6H") c.Time = p;   // 6H: Volta RTTY
            else if (p is "CLASSIC" or "ROOKIE" or "YOUTH" or "TB-WIRES" or "NOVICE-TECH" or "OVER-50" or "RESTRICTED" or "OPEN") c.Overlay = p;
        }
        return c;
    }

    /// <summary>La stessa categoria con un'altra banda e un altro modo; le altre parole restano. Modo "" = non si tocca.</summary>
    public static string With(string? text, string band, string mode)
    {
        var w = Words(text).ToList();
        void Put(Func<string, bool> mine, string v)
        {
            int i = w.FindIndex(x => mine(x)); w.RemoveAll(x => mine(x));
            if (i < 0) w.Add(v); else w.Insert(i, v);
        }
        Put(IsBand, band);
        if (mode.Length > 0) Put(IsMode, mode);
        return string.Join(" ", w);
    }
}

/// <summary>Opzioni per il file Cabrillo.</summary>
public sealed class CabrilloOptions
{
    public string Contest { get; set; } = "";
    public ContestCategory Category { get; set; } = new();
    public string Location { get; set; } = "";
    public long? ClaimedScore { get; set; }
    public string CreatedBy { get; set; } = "YA-CONTEST 0.1";
    public string Certificate { get; set; } = "";
    public List<string> Soapbox { get; set; } = new();
    /// <summary>Scrive la colonna "transmitter id" (0/1): MULTI-TWO, e multi-single con la stazione mult (run 0, mult 1).</summary>
    public bool TransmitterId { get; set; }
    /// <summary>Codici modo diversi da quelli standard, chiesti da un contest (es. BARTG PSK63: "PSK" → "PS").</summary>
    public Dictionary<string, string> ModeCodes { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Righe di testata in più, specifiche del contest (es. CATEGORY-DXPEDITION per RSGB-IOTA).</summary>
    public List<KeyValuePair<string, string>> ExtraHeaders { get; set; } = new();
    /// <summary>Sopra 30 MHz scrive la frequenza in kHz invece della banda (50, 144, 432, 1.2G...).</summary>
    public bool ExactVhfFrequency { get; set; }
    /// <summary>Campi inviati per QSO; default: <see cref="CabrilloWriter.DefaultSent"/>.</summary>
    public Func<Qso, IList<string>>? SentFields { get; set; }
    /// <summary>Campi ricevuti per QSO; default: <see cref="CabrilloWriter.DefaultRcvd"/>.</summary>
    public Func<Qso, IList<string>>? RcvdFields { get; set; }
    /// <summary>Colonna finale con i punti del QSO, 3 cifre (Volta RTTY: "... rst exch zn pts").</summary>
    public bool PointsColumn { get; set; }
    /// <summary>Testata Cabrillo 2.0 e campi mancanti in fondo alla riga lasciati vuoti (CQ Bande Basse).</summary>
    public bool V2 { get; set; }
    /// <summary>Mette l'RST inviato davanti a SentExch se manca. No per i contest senza RST nello scambio (Sweepstakes, Field Day, NAQP...).</summary>
    public bool SentRst { get; set; } = true;
    /// <summary>Mette l'RST ricevuto davanti ai campi ricevuti se non c'è già.</summary>
    public bool RcvdRst { get; set; } = true;
    /// <summary>Scrive i riferimenti IOTA come "EU-031". Solo per i contest con un campo IOTA (non i VK Shires: "NA4" resta "NA4").</summary>
    public bool IotaForm { get; set; } = true;
    /// <summary>Campi ricevuti da scrivere al posto di Qso.RcvdExch (es. progressivi a 3 cifre: "7" → "007").</summary>
    public Func<Qso, string[]>? RcvdExchOf { get; set; }
    /// <summary>GRID-LOCATOR a 4 caratteri, come nello scambio (FT4 Field Day «GRID-LOCATOR: IO75», WW Digi).</summary>
    public bool Grid4 { get; set; }
    /// <summary>Esclude i doppi dal file (default: no, i doppi si lasciano: li toglie il controllore).</summary>
    public bool SkipDupes { get; set; }
}

/// <summary>Scrittura di log Cabrillo 3.0 (QSO e QTC del WAE).</summary>
public static class CabrilloWriter
{
    public static string ModeCode(Mode m) => m switch
    {
        Mode.CW => "CW",
        Mode.SSB or Mode.AM => "PH",
        Mode.FM => "FM",
        Mode.RTTY => "RY",
        _ => "DG",
    };

    public static string FreqField(double khz, string band, bool exactVhf)
    {
        if (khz > 0 && (khz < 30000 || exactVhf)) return ((long)Math.Round(khz)).ToString(CultureInfo.InvariantCulture);
        var b = Model.Band.FromName(band) ?? (khz > 0 ? Model.Band.FromKHz(khz) : null);
        if (b != null) return b.LowKHz < 30000 ? ((long)b.LowKHz).ToString(CultureInfo.InvariantCulture) : b.CabrilloFreq;
        return ((long)Math.Round(khz)).ToString(CultureInfo.InvariantCulture);
    }

    static readonly char[] Ws = { ' ', '\t' };

    /// <summary>Scambio inviato: SentExch (che di solito comprende già l'RST), altrimenti RST + numero progressivo.</summary>
    static readonly System.Text.RegularExpressions.Regex IotaRx = new(@"^(AF|AN|AS|EU|NA|OC|SA)-?(\d{1,3})$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>Riferimento IOTA nella forma del Cabrillo: "eu031" → "EU-031". Gli altri campi restano come sono.</summary>
    public static string IotaForm(string s)
    {
        var m = IotaRx.Match(s);
        return m.Success ? m.Groups[1].Value.ToUpperInvariant() + "-" + m.Groups[2].Value.PadLeft(3, '0') : s;
    }

    public static IList<string> DefaultSent(Qso q) => DefaultSent(q, null);

    public static IList<string> DefaultSent(Qso q, CabrilloOptions? o)
    {
        bool iota = o?.IotaForm ?? true, rst = o?.SentRst ?? true;
        var parts = q.SentExch.Split(Ws, StringSplitOptions.RemoveEmptyEntries).Select(x => iota ? IotaForm(x) : x).ToList();
        if (parts.Count == 0)
        {
            if (q.SentRst.Length > 0 && rst) parts.Add(q.SentRst);
            if (q.SentNr > 0) parts.Add(q.SentNr.ToString("000", CultureInfo.InvariantCulture));
        }
        else if (rst && q.SentRst.Length > 0 && !parts.Contains(q.SentRst)) parts.Insert(0, q.SentRst);
        return parts;
    }

    /// <summary>Scambio ricevuto: i campi RcvdExch (preceduti da RcvdRst se non già compreso).</summary>
    public static IList<string> DefaultRcvd(Qso q) => DefaultRcvd(q, null);

    public static IList<string> DefaultRcvd(Qso q, CabrilloOptions? o)
    {
        bool iota = o?.IotaForm ?? true, rst = o?.RcvdRst ?? true;
        var parts = (o?.RcvdExchOf?.Invoke(q) ?? q.RcvdExch).Select(x => x.Trim().Replace(' ', '_')).Select(x => iota ? IotaForm(x) : x).Where(x => x.Length > 0).ToList();
        if (rst && q.RcvdRst.Length > 0 && !parts.Contains(q.RcvdRst)) parts.Insert(0, q.RcvdRst);
        return parts;
    }

    public static string Write(StationInfo me, CabrilloOptions o, IEnumerable<Qso> log, IEnumerable<Qtc>? qtcs = null)
    {
        var sb = new StringBuilder();
        void H(string k, string? v) { if (!string.IsNullOrWhiteSpace(v)) sb.Append(k).Append(": ").Append(v!.Trim()).Append("\r\n"); }
        sb.Append(o.V2 ? "START-OF-LOG: 2.0\r\n" : "START-OF-LOG: 3.0\r\n");
        H("CREATED-BY", o.CreatedBy);
        H("CONTEST", o.Contest);
        H("CALLSIGN", me.Call.ToUpperInvariant());
        H("LOCATION", o.Location);
        var c = o.Category;
        if (o.V2)
        {
            bool multi = c.Operator.StartsWith("MULTI", StringComparison.OrdinalIgnoreCase);
            H("CATEGORY", multi ? "MULTI-ONE" : $"{c.Operator} {c.Band} {c.Mode}");
            H("CATEGORY-MEMBER", me.MemberNr.Trim().Length > 0 ? "MEMBER" : "NOTMEMBER");
        }
        else {
        H("CATEGORY-OPERATOR", c.Operator); H("CATEGORY-ASSISTED", c.Assisted); H("CATEGORY-BAND", c.Band);
        H("CATEGORY-MODE", c.Mode); H("CATEGORY-POWER", c.Power); H("CATEGORY-STATION", c.Station);
        H("CATEGORY-TIME", c.Time); H("CATEGORY-TRANSMITTER", c.Transmitter); H("CATEGORY-OVERLAY", c.Overlay);
        }
        foreach (var kv in o.ExtraHeaders) H(kv.Key, kv.Value);
        H("CERTIFICATE", o.Certificate);
        if (o.ClaimedScore != null) H("CLAIMED-SCORE", o.ClaimedScore.Value.ToString(CultureInfo.InvariantCulture));
        H("CLUB", me.Club);
        H("NAME", me.Name);
        foreach (var a in (me.Address ?? "").Split('\n').Select(x => x.Trim()).Where(x => x.Length > 0)) H("ADDRESS", a);
        H("EMAIL", me.Email);
        H("GRID-LOCATOR", (o.Grid4 && me.Locator.Length > 4 ? me.Locator[..4] : me.Locator).ToUpperInvariant());
        H("OPERATORS", me.Operators);
        foreach (var s in o.Soapbox) H("SOAPBOX", s);

        var sent = o.SentFields ?? (q => DefaultSent(q, o));
        var rcvd = o.RcvdFields ?? (q => DefaultRcvd(q, o));
        var rows = log.Where(q => !(o.SkipDupes && q.IsDupe)).OrderBy(q => q.TimeUtc).ThenBy(q => q.Id)
            .Select(q => (Q: q, S: sent(q), R: rcvd(q))).ToList();
        // larghezze di colonna per un file leggibile
        int ns = rows.Count == 0 ? 0 : rows.Max(r => r.S.Count), nr = rows.Count == 0 ? 0 : rows.Max(r => r.R.Count);
        var ws = new int[ns]; var wr = new int[nr];
        int wcall = Math.Max(13, rows.Count == 0 ? 0 : rows.Max(r => r.Q.Call.Length));
        foreach (var r in rows)
        {
            for (int i = 0; i < r.S.Count; i++) ws[i] = Math.Max(ws[i], r.S[i].Length);
            for (int i = 0; i < r.R.Count; i++) wr[i] = Math.Max(wr[i], r.R[i].Length);
        }
        string mycall = me.Call.ToUpperInvariant().PadRight(wcall);
        foreach (var (q, s, r) in rows)
        {
            sb.Append(q.XQso ? "X-QSO: " : "QSO: ").Append(FreqField(q.FreqKHz, q.Band, o.ExactVhfFrequency).PadLeft(5)).Append(' ')
              .Append(o.ModeCodes.TryGetValue(q.Mode.ToString(), out var mc) ? mc : ModeCode(q.Mode)).Append(' ')
              .Append(q.TimeUtc.ToString("yyyy-MM-dd HHmm", CultureInfo.InvariantCulture)).Append(' ');
            sb.Append(q.Station.Length > 0 ? q.Station.ToUpperInvariant().PadRight(wcall) : mycall).Append(' ');
            for (int i = 0; i < ns; i++) sb.Append((i < s.Count ? s[i] : o.V2 ? "" : "-").PadRight(ws[i])).Append(' ');
            sb.Append(q.Call.ToUpperInvariant().PadRight(wcall)).Append(' ');
            for (int i = 0; i < nr; i++) sb.Append((i < r.Count ? r[i] : o.V2 ? "" : "-").PadRight(wr[i])).Append(' ');
            if (o.PointsColumn) sb.Append(q.Points.ToString("000", CultureInfo.InvariantCulture)).Append(' ');
            if (o.TransmitterId) sb.Append(q.Radio <= 1 ? '0' : '1');
            TrimEnd(sb); sb.Append("\r\n");
        }
        if (qtcs != null)
        {
            foreach (var t in qtcs.OrderBy(t => t.TimeUtc).ThenBy(t => t.Id))
            {
                var f = t.FreqKHz > 0 || Model.Band.FromName(t.Band) != null ? FreqField(t.FreqKHz, t.Band, o.ExactVhfFrequency) : "";
                sb.Append("QTC: ").Append(f.PadLeft(5)).Append(' ').Append(ModeCode(t.Mode)).Append(' ')
                  .Append(t.TimeUtc.ToString("yyyy-MM-dd HHmm", CultureInfo.InvariantCulture)).Append(' ')
                  .Append(t.ReceiverCall.ToUpperInvariant().PadRight(13)).Append(' ')
                  .Append(t.Group.PadRight(5)).Append(' ')
                  .Append(t.SenderCall.ToUpperInvariant().PadRight(13)).Append(' ')
                  .Append(t.QsoTime.PadLeft(4, '0')).Append(' ')
                  .Append(t.QsoCall.ToUpperInvariant().PadRight(13)).Append(' ')
                  .Append(t.QsoNr);
                TrimEnd(sb); sb.Append("\r\n");
            }
        }
        sb.Append("END-OF-LOG:\r\n");
        return sb.ToString();
    }

    static void TrimEnd(StringBuilder sb) { while (sb.Length > 0 && sb[sb.Length - 1] == ' ') sb.Length--; }
}

/// <summary>Log Cabrillo letto da file.</summary>
public sealed class CabrilloLog
{
    public Dictionary<string, List<string>> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<Qso> Qsos { get; } = new();
    public List<Qtc> Qtcs { get; } = new();
    public List<string> Errors { get; } = new();
    public string Header(string key) => Headers.TryGetValue(key, out var l) && l.Count > 0 ? l[0] : "";
    public string Callsign => Header("CALLSIGN");
    public string Contest => Header("CONTEST");
}

/// <summary>Lettura di log Cabrillo (2.0 e 3.0), es. per il "log obiettivo" o per importare un log.</summary>
public static class CabrilloReader
{
    static readonly Regex CallRx = new(@"^[A-Z0-9]{1,4}(/[A-Z0-9]+)*[0-9][A-Z0-9]*[A-Z](/[A-Z0-9]{1,4})*$|^[A-Z0-9]+/[A-Z0-9]+$", RegexOptions.Compiled);

    static bool LooksLikeCall(string s) => s.Length >= 3 && Regex.IsMatch(s, "[A-Z]") && Regex.IsMatch(s, "[0-9]") && CallRx.IsMatch(s);

    public static CabrilloLog Load(string path) => Parse(File.ReadAllText(path));

    /// <param name="sentFieldCount">Numero di campi dello scambio inviato, se noto (altrimenti dedotto).</param>
    public static CabrilloLog Parse(string text, int? sentFieldCount = null)
    {
        var log = new CabrilloLog();
        var qsoLines = new List<(int LineNo, string Key, string Val)>();
        int lineNo = 0;
        foreach (var raw in text.Split('\n'))
        {
            lineNo++;
            var line = raw.TrimEnd('\r');
            int colon = line.IndexOf(':');
            if (colon <= 0) continue;
            var key = line.Substring(0, colon).Trim().ToUpperInvariant();
            var val = line.Substring(colon + 1).Trim();
            if (key == "QSO" || key == "X-QSO") qsoLines.Add((lineNo, key, val));
            else if (key == "QTC")
            {
                var t = ParseQtc(val);
                if (t == null) log.Errors.Add($"Riga {lineNo}: QTC non valido"); else log.Qtcs.Add(t);
            }
            else
            {
                if (!log.Headers.TryGetValue(key, out var l)) log.Headers[key] = l = new List<string>();
                l.Add(val);
            }
        }
        // QTC mandati o ricevuti: lo dice il nominativo del log (Cabrillo: prima chi riceve, poi chi manda)
        foreach (var t in log.Qtcs) t.Sent = log.Callsign.Length > 0 && t.SenderCall.Equals(log.Callsign, StringComparison.OrdinalIgnoreCase);
        // primo passaggio: posizione del nominativo più frequente per numero di campi (le righe di un log hanno lo stesso schema)
        var majority = new Dictionary<int, int>();
        if (sentFieldCount == null)
        {
            majority = qsoLines.Select(x => Tokens(x.Val)).Where(t => t.Length >= 6)
                .Select(t => (N: t.Length, Idx: GuessCallIndex(t.Skip(4).Select(u => u.ToUpperInvariant()).ToList())))
                .Where(x => x.Idx > 0).GroupBy(x => x.N)
                .ToDictionary(g => g.Key, g => g.GroupBy(x => x.Idx).OrderByDescending(h => h.Count()).First().Key);
        }
        // colonna trasmettitore (0/1) solo per le categorie a due trasmettitori o se c'è su tutte le righe (in un multi-single anche con
        // un QSO solo, se così i campi ricevuti restano tanti quanti gli inviati)
        var cat = (log.Header("CATEGORY-TRANSMITTER") + " " + log.Header("CATEGORY")).ToUpperInvariant();
        bool txCol = cat.Contains("TWO") || log.Contest.StartsWith("WRTC", StringComparison.OrdinalIgnoreCase)
            || (qsoLines.Count >= 2 && qsoLines.All(x => Tokens(x.Val) is var tt && tt.Length > 6 && (tt[^1] == "0" || tt[^1] == "1"))
                && qsoLines.Select(x => Tokens(x.Val).Length).Distinct().Count() == 1)
            || (qsoLines.Count == 1 && log.Header("CATEGORY-OPERATOR").StartsWith("MULTI", StringComparison.OrdinalIgnoreCase) && Tokens(qsoLines[0].Val) is var one
                && one.Length > 8 && one.Length % 2 == 1 && one[^1] is "0" or "1");
        foreach (var (no, key, val) in qsoLines)
        {
            int? sc = sentFieldCount;
            var tk = Tokens(val);
            if (sc == null && majority.TryGetValue(tk.Length, out var idx) && idx < tk.Length - 4 && LooksLikeCall(tk[4 + idx].ToUpperInvariant())) sc = idx - 1;
            var q = ParseQso(val, sc, log.Callsign, txCol, out var err);
            if (q == null) log.Errors.Add($"Riga {no}: {err}");
            else { q.XQso = key == "X-QSO"; log.Qsos.Add(q); }
        }
        return log;
    }

    static string[] Tokens(string val) => val.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

    static bool IsLocator(string s) => s.Length == 6 && Geo.Locator.IsValid(s);

    /// <summary>Indice (in mycall, inviati..., call, ricevuti...) del nominativo corrispondente; -1 se non trovato.</summary>
    static int GuessCallIndex(List<string> rest)
    {
        int n = rest.Count;
        // preferisce la suddivisione simmetrica (stessi campi inviati e ricevuti), con o senza colonna trasmettitore
        foreach (int extra in new[] { 0, 1 })
        {
            if ((n - extra) % 2 != 0) continue;
            int s = (n - extra - 2) / 2;
            if (s >= 0 && 1 + s < n && LooksLikeCall(rest[1 + s]) && !IsLocator(rest[1 + s])) return 1 + s;
        }
        for (int i = 2; i < n; i++) if (LooksLikeCall(rest[i]) && !IsLocator(rest[i])) return i;
        for (int i = 2; i < n; i++) if (LooksLikeCall(rest[i])) return i;
        return -1;
    }

    static Mode ParseMode(string m) => m.ToUpperInvariant() switch
    {
        "CW" => Mode.CW, "PH" or "SSB" or "USB" or "LSB" => Mode.SSB, "FM" => Mode.FM, "AM" => Mode.AM,
        "RY" or "RTTY" => Mode.RTTY, "FT8" => Mode.FT8, "FT4" => Mode.FT4, "PSK" => Mode.PSK, _ => Mode.DIGI,
    };

    static (double KHz, string Band) ParseFreq(string f)
    {
        f = f.Trim().ToUpperInvariant();
        if (double.TryParse(f, NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
        {
            // designatori VHF: 50, 70, 144, 222, 432, 902
            var byDesignator = Band.All.FirstOrDefault(b => b.LowKHz >= 30000 && b.CabrilloFreq == f);
            if (byDesignator != null && v < 1000) return (0, byDesignator.Name);
            var b = Band.FromKHz(v);
            return (v, b?.Name ?? "");
        }
        var bd = Band.All.FirstOrDefault(b => b.CabrilloFreq.Equals(f, StringComparison.OrdinalIgnoreCase));
        return (0, bd?.Name ?? f);
    }

    static Qso? ParseQso(string val, int? sentCount, string myCall, bool txCol, out string error)
    {
        error = "";
        var t = val.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (t.Length < 6) { error = "QSO con troppo pochi campi"; return null; }
        var (khz, band) = ParseFreq(t[0]);
        if (!DateTime.TryParseExact(t[2] + " " + t[3].PadLeft(4, '0'), "yyyy-MM-dd HHmm", CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var ts)) { error = "data/ora non valida"; return null; }
        var rest = t.Skip(4).Select(x => x.ToUpperInvariant()).ToList();   // mycall, sent..., call, rcvd..., [tx]
        int n = rest.Count;
        int callIdx = sentCount != null ? 1 + sentCount.Value : GuessCallIndex(rest);
        if (callIdx <= 0 || callIdx >= n) { error = "nominativo corrispondente non trovato"; return null; }
        var sent = rest.Skip(1).Take(callIdx - 1).ToList();
        var rcvd = rest.Skip(callIdx + 1).ToList();
        int radio = 1;
        if (txCol && rcvd.Count >= 1 && (rcvd[^1] == "0" || rcvd[^1] == "1"))
        {
            radio = rcvd[^1] == "1" ? 2 : 1; rcvd.RemoveAt(rcvd.Count - 1);
        }
        var q = new Qso
        {
            TimeUtc = DateTime.SpecifyKind(ts, DateTimeKind.Utc),
            FreqKHz = khz,
            Band = band,
            Mode = ParseMode(t[1]),
            Station = rest[0].Equals(myCall, StringComparison.OrdinalIgnoreCase) ? "" : rest[0],
            Call = rest[callIdx],
            SentRst = sent.Count > 0 && IsRst(sent[0]) ? sent[0] : "",
            SentExch = string.Join(" ", sent),
            RcvdRst = rcvd.Count > 0 && IsRst(rcvd[0]) ? rcvd[0] : "",
            RcvdExch = rcvd.Select(x => x == "-" ? "" : x).ToArray(),   // "-" = campo mancante
            Radio = radio,
        };
        var nrTok = sent.FirstOrDefault(x => !IsRst(x) && int.TryParse(x, out _));
        if (nrTok != null && sent.IndexOf(nrTok) > 0) q.SentNr = int.Parse(nrTok, CultureInfo.InvariantCulture);
        return q;
    }

    static bool IsRst(string s) => Regex.IsMatch(s, "^[1-5][1-9][1-9]?[A-Z]?$");

    static Qtc? ParseQtc(string val)
    {
        var t = val.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (t.Length < 10) return null;
        var (khz, band) = ParseFreq(t[0]);
        if (!DateTime.TryParseExact(t[2] + " " + t[3].PadLeft(4, '0'), "yyyy-MM-dd HHmm", CultureInfo.InvariantCulture,
                DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var ts)) return null;
        return new Qtc
        {
            Band = band, FreqKHz = khz, Mode = ParseMode(t[1]), TimeUtc = DateTime.SpecifyKind(ts, DateTimeKind.Utc),
            ReceiverCall = t[4].ToUpperInvariant(), Group = t[5], SenderCall = t[6].ToUpperInvariant(),
            QsoTime = t[7], QsoCall = t[8].ToUpperInvariant(), QsoNr = t[9],
        };
    }
}
