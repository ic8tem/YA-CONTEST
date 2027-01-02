// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Intestazione EDI (REG1TEST;1, IARU R1 VHF Handbook, "Vienna 1998"). I campi C* sono calcolati.</summary>
public sealed class EdiOptions
{
    public string TName { get; set; } = "";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string PExch { get; set; } = "";
    public string PAdr1 { get; set; } = "";
    public string PAdr2 { get; set; } = "";
    /// <summary>Sezione/categoria (SINGLE, MULTI, SO-6H...).</summary>
    public string PSect { get; set; } = "SINGLE";
    public string PClub { get; set; } = "";
    public string RName { get; set; } = "";
    public string RCall { get; set; } = "";
    public string RAdr1 { get; set; } = "";
    public string RAdr2 { get; set; } = "";
    public string RPoCo { get; set; } = "";
    public string RCity { get; set; } = "";
    public string RCoun { get; set; } = "";
    public string RPhon { get; set; } = "";
    /// <summary>BBS o e-mail del responsabile (vuoto → e-mail della stazione).</summary>
    public string RHBBS { get; set; } = "";
    public string MOpe1 { get; set; } = "";
    public string MOpe2 { get; set; } = "";
    public string STXEq { get; set; } = "";
    public string SPowe { get; set; } = "";
    public string SRXEq { get; set; } = "";
    public string SAnte { get; set; } = "";
    public string SAntH { get; set; } = "";
    public int BandMultiplier { get; set; } = 1;
    public int WwlBonus { get; set; }
    public int WwlMultiplier { get; set; } = 1;
    public int ExcBonus { get; set; }
    public int ExcMultiplier { get; set; } = 1;
    public int DxccBonus { get; set; }
    public int DxccMultiplier { get; set; } = 1;
    /// <summary>Punteggio dichiarato; se null è la somma dei punti QSO + bonus.</summary>
    public long? ClaimedScore { get; set; }
    /// <summary>Operatori, separati come capita; vuoto = quelli della stazione. Valgono se MOpe1 è vuoto.</summary>
    public string Operators { get; set; } = "";
    /// <summary>Moltiplicatori nuovi del QSO secondo il regolamento (quadrato, scambio, paese); null = contati qui, tutti quelli diversi.</summary>
    public Func<Qso, (bool? Wwl, bool? Exc, bool? Dxcc)>? NewMults { get; set; }
    /// <summary>QSO che resta nel file con 0 punti e non entra nei totali (dopo la fine, da completare); null = contano tutti.</summary>
    public Func<Qso, bool>? NotCounted { get; set; }
    public List<string> Remarks { get; set; } = new();
    /// <summary>Estrae dal QSO (RST ricevuto, numero ricevuto, scambio, locatore). Default: <see cref="EdiWriter.DefaultFields"/>.</summary>
    public Func<Qso, (string Rst, string Nr, string Exch, string Wwl)>? Fields { get; set; }
}

/// <summary>File EDI (REG1TEST;1): un file per banda, righe CR LF, ASCII 7 bit.</summary>
public static class EdiWriter
{
    static readonly Dictionary<string, string> PBand = new(StringComparer.OrdinalIgnoreCase)
    {
        ["6"] = "50 MHz", ["4"] = "70 MHz", ["2"] = "145 MHz", ["70cm"] = "435 MHz", ["23cm"] = "1,3 GHz", ["13cm"] = "2,3 GHz",
        ["9cm"] = "3,4 GHz", ["6cm"] = "5,7 GHz", ["3cm"] = "10 GHz", ["1.2cm"] = "24 GHz", ["6mm"] = "47 GHz", ["4mm"] = "76 GHz", ["2.5mm"] = "122 GHz", ["2mm"] = "134 GHz", ["1.2mm"] = "248 GHz",
    };

    public static string PBandName(string band) => PBand.TryGetValue(band, out var b) ? b : band;

    /// <summary>Banda del QSO; se manca (log importati) quella della frequenza, così il QSO non sparisce dai file EDI.</summary>
    public static string BandOf(Qso q) => q.Band.Length > 0 ? q.Band : Model.Band.FromKHz(q.FreqKHz)?.Name ?? "";

    /// <summary>Nome del file EDI di una banda: NOMINATIVO_145MHz.edi, NOMINATIVO_1_3GHz.edi (un file per banda, REG1TEST).</summary>
    public static string FileName(string call, string band)
    {
        call = (call.Trim().Length > 0 ? call.Trim() : "LOG").ToUpperInvariant();
        var b = PBandName(band).Replace(" ", "").Replace(',', '_').Replace('.', '_');
        var name = $"{call}_{b}.edi";
        var bad = System.IO.Path.GetInvalidFileNameChars();
        return string.Concat(name.Select(c => bad.Contains(c) || c == '/' || c == '\\' ? '_' : c));
    }

    /// <summary>Codice di modo EDI: 1 SSB, 2 CW, 5 AM, 6 FM, 7 RTTY/MGM, 0 altro.</summary>
    public static int ModeCode(Mode m) => m switch
    {
        Mode.SSB => 1, Mode.CW => 2, Mode.AM => 5, Mode.FM => 6,
        Mode.RTTY or Mode.PSK or Mode.FT8 or Mode.FT4 or Mode.DIGI or Mode.MSK144 or Mode.JT6M or Mode.FSK441 => 7,
        _ => 0,
    };

    /// <summary>
    /// Codice di modo EDI del QSO, anche misto: in SSB/CW il modo di ciascun lato si ricava dal rapporto
    /// (2 cifre = fonia, 3 cifre = CW): 1 SSB/SSB, 2 CW/CW, 3 trasmesso SSB e ricevuto CW, 4 trasmesso CW e ricevuto SSB.
    /// </summary>
    public static int ModeCode(Qso q, string rcvdRst)
    {
        if (q.Mode is not (Mode.SSB or Mode.CW)) return ModeCode(q.Mode);
        static bool? IsCw(string r)
        {
            var d = r.Trim();
            if (d.Length == 0 || !d.All(char.IsDigit)) return null;
            return d.Length == 3 ? true : d.Length == 2 ? false : null;
        }
        bool tx = IsCw(q.SentRst) ?? (q.Mode == Mode.CW);
        bool rx = IsCw(rcvdRst) ?? tx;
        return (tx, rx) switch { (false, false) => 1, (true, true) => 2, (false, true) => 3, _ => 4 };
    }

    /// <summary>Campi ricevuti dedotti da RcvdRst/RcvdExch: RST, numero (solo cifre), locatore (4–6 car.), resto come scambio.</summary>
    public static (string Rst, string Nr, string Exch, string Wwl) DefaultFields(Qso q)
    {
        var items = q.RcvdExch.Select(x => x.Trim().ToUpperInvariant()).Where(x => x.Length > 0).ToList();
        string rst = q.RcvdRst;
        if (items.Count > 0 && (items[0].Equals(rst.Trim(), StringComparison.OrdinalIgnoreCase) || (rst.Length == 0 && IsRst(items[0])))) { if (rst.Length == 0) rst = items[0]; items.RemoveAt(0); }
        string wwl = items.FirstOrDefault(x => (x.Length == 6 || x.Length == 4 || x.Length == 8) && Locator.IsValid(x)) ?? "";
        if (wwl.Length > 0) items.Remove(wwl);
        if (wwl.Length == 8) wwl = wwl[..6];   // EDI: il campo WWL ha 4 o 6 caratteri (VHF Handbook 11.01, cap. 15)
        string nr = items.FirstOrDefault(x => x.All(char.IsDigit)) ?? "";
        if (nr.Length > 0) items.Remove(nr);
        return (rst, nr, string.Join(" ", items), wwl);
    }

    // anche coi suffissi di propagazione: 59S scatter, 58A aurora, 57M multipath
    static bool IsRst(string s) => s.Length is 2 or 3 or 4 && s[0] >= '1' && s[0] <= '5' && char.IsDigit(s[1]) && (s.Length < 4 || char.IsDigit(s[2]) && s[3] is 'S' or 'A' or 'M');

    static string Nr(string s) => s.Length == 0 ? "" : int.TryParse(s, out var n) ? n.ToString(n > 999 ? "0000" : "000", CultureInfo.InvariantCulture) : s;

    /// <summary>Scambio ricevuto: al più 6 caratteri nel record QSO (VHF Handbook 11.01, §15).</summary>
    static string Max6(string s) => s.Length > 6 ? s[..6] : s;

    static string Ascii(string s)
    {
        var norm = s.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in norm)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(c >= 32 && c < 127 ? c.ToString() : Plain.TryGetValue(c, out var p) ? p : "?");
        }
        return sb.ToString();
    }

    /// <summary>Lettere e segni che non perdono l'accento da soli: «UHF/µW» → «UHF/uW».</summary>
    static readonly Dictionary<char, string> Plain = new()
    {
        ['µ'] = "u", ['μ'] = "u", ['–'] = "-", ['—'] = "-", ['−'] = "-", ['’'] = "'", ['‘'] = "'", ['“'] = "\"", ['”'] = "\"", ['«'] = "\"", ['»'] = "\"", ['…'] = "...",
        ['ß'] = "ss", ['Ø'] = "O", ['ø'] = "o", ['Æ'] = "AE", ['æ'] = "ae", ['Œ'] = "OE", ['œ'] = "oe", ['Ł'] = "L", ['ł'] = "l", ['Đ'] = "D", ['đ'] = "d", ['ı'] = "i", ['Þ'] = "Th", ['þ'] = "th", ['ð'] = "d",
        ['°'] = " ", ['º'] = "o", ['ª'] = "a", ['²'] = "2", ['³'] = "3", ['×'] = "x", ['≥'] = ">=", ['≤'] = "<=", ['\u00a0'] = " ", ['€'] = "EUR",
    };

    /// <summary>Righe del formato: al più 75 caratteri.</summary>
    const int MaxLine = 75;

    /// <summary>Elenco di operatori diviso in MOpe1, MOpe2 e quelli che non ci stanno, separati da «;» e senza posti vuoti.</summary>
    internal static List<string> SplitOperators(string text)
    {
        var rows = new List<string>();
        foreach (var op in text.ToUpperInvariant().Split(new[] { ' ', ',', ';', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Distinct())
            if (rows.Count > 0 && rows[^1].Length + 1 + op.Length <= MaxLine - "MOpe1=".Length) rows[^1] += ";" + op;
            else rows.Add(op);
        return rows;
    }

    /// <summary>File EDI per una banda: i QSO di altre bande sono ignorati.</summary>
    public static string Write(StationInfo me, EdiOptions o, string band, IEnumerable<Qso> log)
    {
        var fields = o.Fields ?? DefaultFields;
        var qsos = log.Where(q => string.Equals(BandOf(q), band, StringComparison.OrdinalIgnoreCase)).OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).ToList();
        var lines = new List<string>();
        var ops = o.MOpe1.Length > 0 ? new List<string> { o.MOpe1, o.MOpe2 } : SplitOperators(o.Operators.Length > 0 ? o.Operators : me.Operators);
        if (o.MOpe1.Length == 0 && o.MOpe2.Length > 0) ops = new() { ops.FirstOrDefault() ?? "", o.MOpe2 };
        int nWwl = 0, nExc = 0, nDxcc = 0;
        var seenWwl = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenExc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenDxcc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int valid = 0; long pts = 0; int odx = -1; string odxCall = "", odxWwl = "";
        foreach (var q in qsos)
        {
            var (rst, nr, exch, wwl) = fields(q);
            // «Non contare»: l'EDI non ha un segno come X-QSO del Cabrillo, la riga esce come ERROR (ora e numero restano)
            bool err = q.XQso || q.Call.Length == 0 || q.Call.Equals("ERROR", StringComparison.OrdinalIgnoreCase);
            bool counts = q.Counts && !err && o.NotCounted?.Invoke(q) != true;
            int p = counts ? q.Points : 0;   // punti del motore, anche 0 (Sezioni ARI: QSO con l'estero)
            string nW = "", nE = "", nD = "";
            if (counts)
            {
                valid++; pts += p;
                var own = o.NewMults?.Invoke(q) ?? default;
                if (own.Wwl ?? (wwl.Length >= 4 && seenWwl.Add(wwl.Substring(0, 4)))) { nW = "N"; nWwl++; }
                if (own.Exc ?? (exch.Length > 0 && seenExc.Add(exch))) { nE = "N"; nExc++; }
                if (own.Dxcc ?? (q.Country.Length > 0 && seenDxcc.Add(q.Country))) { nD = "N"; nDxcc++; }
                if (q.DistanceKm > odx) { odx = q.DistanceKm; odxCall = q.Call; odxWwl = wwl; }
            }
            lines.Add(string.Join(";", new[]
            {
                q.TimeUtc.ToString("yyMMdd", CultureInfo.InvariantCulture), q.TimeUtc.ToString("HHmm", CultureInfo.InvariantCulture),
                err ? "ERROR" : q.Call.ToUpperInvariant(), err ? "" : ModeCode(q, rst).ToString(CultureInfo.InvariantCulture),
                err ? "" : q.SentRst, q.SentNr > 0 ? q.SentNr.ToString(q.SentNr > 999 ? "0000" : "000", CultureInfo.InvariantCulture) : "",
                err ? "" : rst, err ? "" : Nr(nr), err ? "" : Max6(Ascii(exch)), err ? "" : wwl,
                p.ToString(CultureInfo.InvariantCulture), nE, nW, nD, q.IsDupe && !err ? "D" : "",
            }));
        }
        long wwlB = (long)nWwl * o.WwlBonus, excB = (long)nExc * o.ExcBonus, dxB = (long)nDxcc * o.DxccBonus;
        long total = o.ClaimedScore ?? (pts * o.BandMultiplier + wwlB + excB + dxB);
        DateTime start = o.StartDate ?? (qsos.Count > 0 ? qsos[0].TimeUtc : DateTime.UtcNow);
        DateTime end = o.EndDate ?? (qsos.Count > 0 ? qsos[^1].TimeUtc : start);

        var sb = new StringBuilder();
        void L(string s) => sb.Append(Ascii(s)).Append("\r\n");
        L("[REG1TEST;1]");
        L("TName=" + o.TName);
        L("TDate=" + start.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + ";" + end.ToString("yyyyMMdd", CultureInfo.InvariantCulture));
        L("PCall=" + me.Call.ToUpperInvariant());
        L("PWWLo=" + (me.Locator.Length > 6 ? me.Locator[..6] : me.Locator).ToUpperInvariant());
        L("PExch=" + o.PExch);
        L("PAdr1=" + o.PAdr1);
        L("PAdr2=" + o.PAdr2);
        L("PSect=" + o.PSect);
        L("PBand=" + PBandName(band));
        L("PClub=" + (o.PClub.Length > 0 ? o.PClub : me.Club));
        L("RName=" + (o.RName.Length > 0 ? o.RName : me.Name));
        L("RCall=" + (o.RCall.Length > 0 ? o.RCall : me.Call).ToUpperInvariant());
        L("RAdr1=" + o.RAdr1);
        L("RAdr2=" + o.RAdr2);
        L("RPoCo=" + o.RPoCo);
        L("RCity=" + o.RCity);
        L("RCoun=" + o.RCoun);
        L("RPhon=" + o.RPhon);
        L("RHBBS=" + (o.RHBBS.Length > 0 ? o.RHBBS : me.Email));
        L("MOpe1=" + ops.ElementAtOrDefault(0));
        L("MOpe2=" + ops.ElementAtOrDefault(1));
        L("STXEq=" + o.STXEq);
        L("SPowe=" + (o.SPowe.Length > 0 ? o.SPowe : EdiContest.Watt(me.PowerW)));
        L("SRXEq=" + o.SRXEq);
        L("SAnte=" + (o.SAnte.Length > 0 ? o.SAnte : me.Antenna));
        L("SAntH=" + o.SAntH);
        L($"CQSOs={valid};{o.BandMultiplier}");
        L($"CQSOP={pts}");
        L($"CWWLs={nWwl};{o.WwlBonus};{o.WwlMultiplier}");
        L($"CWWLB={wwlB}");
        L($"CExcs={nExc};{o.ExcBonus};{o.ExcMultiplier}");
        L($"CExcB={excB}");
        L($"CDXCs={nDxcc};{o.DxccBonus};{o.DxccMultiplier}");
        L($"CDXCB={dxB}");
        L($"CToSc={total}");
        L(odx >= 0 ? $"CODXC={odxCall.ToUpperInvariant()};{odxWwl};{odx}" : "CODXC=");
        L("[Remarks]");
        foreach (var r in o.Remarks) L(r);
        foreach (var r in ops.Skip(2)) L("MOpe=" + r);   // operatori che non stanno nelle due righe previste
        L($"[QSORecords;{lines.Count}]");
        foreach (var l in lines) L(l);
        return sb.ToString();
    }

    /// <summary>Un file per ogni banda presente nel log (chiave = nome banda).</summary>
    public static Dictionary<string, string> WriteAll(StationInfo me, EdiOptions o, IEnumerable<Qso> log) => WriteAll(me, _ => o, log);

    /// <summary>Come sopra, con l'intestazione di ogni banda (sezione, date, potenza e punteggio cambiano da una all'altra).</summary>
    public static Dictionary<string, string> WriteAll(StationInfo me, Func<string, EdiOptions> o, IEnumerable<Qso> log)
    {
        var list = log.ToList();
        // mai bande unite in un file: un file per ogni banda, nome canonico della banda (70CM e 70cm sono la stessa)
        return list.Select(BandOf).Where(b => b.Length > 0).Select(b => Model.Band.FromName(b)?.Name ?? b).Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(b => b, b => Write(me, o(b), b, list), StringComparer.OrdinalIgnoreCase);
    }
}
