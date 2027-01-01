// YA-CONTEST — GPL-3.0-or-later
// Prove su log reali forniti dall'utente: il file NON è nel repository.
// Si attivano con variabili d'ambiente (YA_TEST_IOTA_CBR, YA_TEST_CBR, YA_TEST_EDI, YA_TEST_N1MM_DB = database N1MM .s3db).
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;
using Xunit.Abstractions;

public class RealLogTests
{
    readonly ITestOutputHelper _o;
    public RealLogTests(ITestOutputHelper o) => _o = o;
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    [Fact]
    public void Iota_Cabrillo_Matches_Claimed_Score()
    {
        var path = Environment.GetEnvironmentVariable("YA_TEST_IOTA_CBR");
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
        var root = Root();
        var cty = CtyDat.Load(Path.Combine(root, "data", "cty.dat"));
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", "IOTA.json")));
        long claimed = 0; string myCall = "", myIota = "";
        var log = new List<Qso>();
        foreach (var line in File.ReadLines(path))
        {
            if (line.StartsWith("CLAIMED-SCORE:")) claimed = long.Parse(line[14..].Trim());
            if (!line.StartsWith("QSO:")) continue;
            var f = line[4..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // freq mode date time mycall rst nr iota call rst nr iota tx
            myCall = f[4]; myIota = f[7];
            double fk = double.Parse(f[0]);
            var q = new Qso
            {
                FreqKHz = fk, Band = Band.FromKHz(fk)!.Name, Mode = f[1] == "CW" ? Mode.CW : Mode.SSB,
                TimeUtc = DateTime.ParseExact(f[2] + f[3], "yyyy-MM-ddHHmm", null).AddTicks(log.Count),
                Call = f[8], RcvdExch = new[] { f[9], f[10], f[11].StartsWith("---") ? "" : f[11] },
            };
            log.Add(q);
        }
        var me = new StationInfo { Call = myCall, IotaRef = myIota, IsIsland = true };
        var e = new ScoringEngine(def, me, cty);
        // la mia stazione è un'isola: il tipo ISLAND si applica alla mia stazione tramite IotaRef
        var r = e.Score(log);
        _o.WriteLine($"QSO {r.Qsos} doppi {r.Dupes} punti {r.Points} molt {r.Mults} punteggio {r.Score} (dichiarato {claimed})");
        Assert.Equal(claimed, r.Score);
    }

    /// <summary>Qualsiasi Cabrillo: YA_TEST_CBR = elenco di percorsi separati da ';'. Il contest si riconosce dal nome Cabrillo.</summary>
    [Fact]
    public void Any_Cabrillo_Matches_Claimed_Score()
    {
        var list = Environment.GetEnvironmentVariable("YA_TEST_CBR");
        if (string.IsNullOrEmpty(list)) return;
        var root = Root();
        var cty = CtyDat.Load(Path.Combine(root, "data", "cty.dat"));
        var defs = ContestDefinition.LoadFolder(Path.Combine(root, "data", "contests"));
        foreach (var path in list.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            long claimed = 0; string contest = "", myCall = "", grid = "", loc = "";
            var lines = File.ReadAllLines(path);
            foreach (var l in lines)
            {
                if (l.StartsWith("CLAIMED-SCORE:")) long.TryParse(l[14..].Trim(), out claimed);
                if (l.StartsWith("CONTEST:")) contest = l[8..].Trim();
                if (l.StartsWith("CALLSIGN:")) myCall = l[9..].Trim();
                if (l.StartsWith("GRID-LOCATOR:")) grid = l[13..].Trim();
            }
            var def = defs.First(d => d.Cabrillo == contest);
            var me = new StationInfo { Call = myCall, Locator = grid };
            var e = new ScoringEngine(def, me, cty);
            var first = lines.First(x => x.StartsWith("QSO:"))[4..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            int nSent = (first.Length - 5) / 2;
            var log = new List<Qso>();
            foreach (var l in lines.Where(x => x.StartsWith("QSO:")))
            {
                var f = l[4..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                double fk = double.Parse(f[0]);
                int ci = 4 + 1 + nSent;           // indice del nominativo ricevuto
                var rcvd = f.Skip(ci + 1).Take(f.Length - ci - 1).ToArray();
                if (rcvd.Length > nSent) rcvd = rcvd.Take(nSent).ToArray();   // colonna trasmettitore finale
                log.Add(new Qso { FreqKHz = fk, Band = Band.FromKHz(fk)!.Name, Mode = f[1] switch { "CW" => Mode.CW, "RY" => Mode.RTTY, "DG" => Mode.DIGI, _ => Mode.SSB },
                    TimeUtc = DateTime.ParseExact(f[2] + f[3], "yyyy-MM-ddHHmm", null).AddTicks(log.Count), Call = f[ci], RcvdExch = rcvd });
            }
            var r = e.Score(log);
            if (Environment.GetEnvironmentVariable("YA_DEBUG") == "1")
                foreach (var q in log.Where(q => q.NewMults.Count > 0)) _o.WriteLine($"  {q.Band} {q.Call} {q.Country} {string.Join(",", q.NewMults)}");
            _o.WriteLine($"{Path.GetFileName(path)} {contest}: QSO {r.Qsos} doppi {r.Dupes} punti {r.Points} molt {r.Mults} punteggio {r.Score} (dichiarato {claimed})");
            Assert.Equal(claimed, r.Score);
        }
    }

    /// <summary>Log EDI (IAC): YA_TEST_EDI = percorsi separati da ';'. Confronta km per QSO e CToSc.</summary>
    [Fact]
    public void Edi_Iac_Matches_Claimed()
    {
        var list = Environment.GetEnvironmentVariable("YA_TEST_EDI");
        if (string.IsNullOrEmpty(list)) return;
        var root = Root();
        var cty = CtyDat.Load(Path.Combine(root, "data", "cty.dat"));
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", "IAC.json")));
        foreach (var path in list.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = File.ReadAllLines(path);
            string H(string k) => lines.FirstOrDefault(l => l.StartsWith(k + "="))?[(k.Length + 1)..].Trim() ?? "";
            var band = H("PBand").StartsWith("144") ? "2" : H("PBand").StartsWith("432") ? "70cm" : H("PBand").StartsWith("50") ? "6" : "23cm";
            long claimed = long.Parse(H("CToSc"));
            var e = new ScoringEngine(def, new StationInfo { Call = H("PCall"), Locator = H("PWWLo") }, cty);
            var log = new List<Qso>(); var claimedKm = new List<int>();
            bool inRec = false;
            foreach (var l in lines)
            {
                if (l.StartsWith("[QSORecords")) { inRec = true; continue; }
                if (!inRec || l.Trim().Length == 0 || l.StartsWith("[")) continue;
                var f = l.Split(';');
                log.Add(new Qso { Band = band, Mode = f[3] == "2" ? Mode.CW : Mode.SSB, Call = f[2], TimeUtc = DateTime.ParseExact(f[0] + f[1], "yyMMddHHmm", null).AddTicks(log.Count), RcvdExch = new[] { f[6], f[9] } });
                claimedKm.Add(int.TryParse(f[10], out var p) ? p : -1);
            }
            var r = e.Score(log);
            int mism = log.Select((q, i) => (q, i)).Count(t => claimedKm[t.i] > 0 && !t.q.IsDupe && t.q.DistanceKm != claimedKm[t.i]);
             _o.WriteLine($"{Path.GetFileName(path)}: QSO {r.Qsos} doppi {r.Dupes} punti {r.Points} punteggio {r.Score} (dichiarato {claimed}), km diversi su {mism} QSO");
            Assert.Equal(0, mism);
            Assert.Equal(claimed, r.Score);
        }
    }
    /// <summary>Nome del contest in N1MM → id della nostra definizione (null = nessuna definizione).</summary>
    static readonly Dictionary<string, string?> N1mmToId = new(StringComparer.OrdinalIgnoreCase)
    {
        ["CQWWCW"] = "CQWWCW", ["CQWWSSB"] = "CQWWSSB", ["CQWWRTTY"] = "CQWWRTTY",
        ["CQWPXCW"] = "CQWPXCW", ["CQWPXSSB"] = "CQWPXSSB", ["CQWPXRTTY"] = "CQWPXRTTY",
        ["ARRLDXCW"] = "ARRLDXCW", ["ARRLDXSSB"] = "ARRLDXSSB", ["ARRL10M"] = "ARRL10", ["IARU"] = "IARUHF",
        ["ARIDX"] = "ARIDX", ["WAECW"] = "WAECW", ["WAESSB"] = "WAESSB", ["WAERTTY"] = "WAERTTY",
        ["SARTGRTTY"] = "SARTGRTTY", ["BARTGRTTYS"] = "BARTGSPRINT", ["IOTA"] = "IOTA", ["DX"] = "DX",
        ["DXPEDITION"] = "DXPEDITION", ["VHFREG1"] = "IARUR1VHF", ["CQWWVHF"] = "CQVHFSSBCW",
        ["RUSDXC"] = "RDXC", ["XERTTY"] = "MEXICORTTY",
    };

    /// <summary>
    /// Database N1MM Logger+ dell'utente (YA_TEST_N1MM_DB = percorso del .s3db, aperto in sola lettura):
    /// per ogni istanza di contest con una nostra definizione ricalcola punti, moltiplicatori e punteggio
    /// e li confronta con quelli registrati da N1MM (somma di Points, flag IsMultiplier1-3). Stampa una tabella.
    /// Non fallisce sulle differenze (alcune sono note e spiegate): fallisce solo se l'import si rompe.
    /// YA_DEBUG=1 stampa anche i QSO con punti o moltiplicatori diversi.
    /// </summary>
    [Fact]
    public void N1mm_Database_Comparison()
    {
        var path = Environment.GetEnvironmentVariable("YA_TEST_N1MM_DB");
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
        bool debug = Environment.GetEnvironmentVariable("YA_DEBUG") == "1";
        var root = Root();
        var cty = CtyDat.Load(Path.Combine(root, "data", "cty.dat"));
        var defs = ContestDefinition.LoadFolder(Path.Combine(root, "data", "contests")).ToDictionary(d => d.Id);

        // dati della stazione e delle istanze (categoria di potenza)
        string stCall = "", stGrid = ""; int stCq = 0, stItu = 0;
        var power = new Dictionary<int, string>();
        using (var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString()))
        {
            c.Open();
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT Call, GridSquare, CQZone, IARUZone FROM Station LIMIT 1";
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    stCall = r.IsDBNull(0) ? "" : r.GetString(0); stGrid = r.IsDBNull(1) ? "" : r.GetString(1);
                    int.TryParse(Convert.ToString(r.GetValue(2)), out stCq); int.TryParse(Convert.ToString(r.GetValue(3)), out stItu);
                }
            }
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT ContestNR, PowerCategory FROM ContestInstance";
                using var r = cmd.ExecuteReader();
                while (r.Read()) power[Convert.ToInt32(r.GetValue(0))] = r.IsDBNull(1) ? "" : r.GetString(1);
            }
        }

        _o.WriteLine($"{"Nr",3} {"N1MM",-11} {"def",-11} {"QSO",5} {"dup",4} | {"punti",6} {"molt",6} {"punteggio",10} | {"N1MM pt",7} {"molt",5} {"punteggio",10} | {"QSO≠pt",6} {"QSO≠mlt",7}");
        var noDef = new SortedSet<string>();
        int compared = 0;
        foreach (var inst in N1mmDatabaseImport.ListContests(path).Where(i => i.ContestNr >= 0))
        {
            if (!N1mmToId.TryGetValue(inst.ContestName, out var id) || id == null || !defs.TryGetValue(id, out var def)) { noDef.Add(inst.ContestName + (inst.QsoCount == 0 ? " (vuoto)" : "")); continue; }
            if (inst.QsoCount == 0) continue;
            var recs = N1mmDatabaseImport.ReadQsos(path, inst.ContestNr, Array.Empty<string>());
            // nominativo della stazione: StationPrefix o operatore più frequente (log multi-op e spedizioni), altrimenti la tabella Station
            string Most(string col) => recs.Select(r => r.Raw.GetValueOrDefault(col, "").Trim()).Where(v => v.Length > 0)
                .GroupBy(v => v).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault() ?? "";
            var myCall = Most("StationPrefix"); if (myCall.Length == 0) myCall = Most("Operator"); if (myCall.Length == 0) myCall = stCall;
            var sent = inst.SentExchange.ToUpperInvariant();
            var loc = Regex.Match(sent, @"\b[A-R]{2}[0-9]{2}([A-X]{2})?\b").Value;
            var iota = Regex.Match(sent, @"\b([A-Z]{2})-?([0-9]{3})\b");
            var me = new StationInfo
            {
                Call = myCall, Locator = loc.Length > 0 && !stGrid.StartsWith(loc, StringComparison.OrdinalIgnoreCase) ? loc : stGrid,
                CqZone = myCall == stCall ? stCq : 0, ItuZone = myCall == stCall ? stItu : 0,
                IotaRef = iota.Success ? iota.Groups[1].Value + "-" + iota.Groups[2].Value : "", IsIsland = iota.Success,
                PowerW = power.GetValueOrDefault(inst.ContestNr) switch { "QRP" => 5, "LOW" => 100, _ => 1000 },
            };
            var e = new ScoringEngine(def, me, cty);
            var log = new List<Qso>(); var qtcs = new List<Qtc>();
            foreach (var rec in recs)
            {
                var q = rec.Qso;
                // WAE: N1MM registra i QTC come righe di DXLOG con Exchange1 = RQTC/SQTC (1 punto ciascuno)
                if (def.Qtc != null && rec.Raw.GetValueOrDefault("Exchange1", "").Trim().ToUpperInvariant() is "RQTC" or "SQTC")
                { qtcs.Add(new Qtc { TimeUtc = q.TimeUtc, Band = q.Band, Mode = q.Mode }); continue; }
                q.RcvdExch = N1mmExchange(rec, e.FieldsFor(q.Call));
                q.RcvdExch = N1mmExchange(rec, e.FieldsFor(q.Call, q.RcvdExch));   // tipi che dipendono dallo scambio (es. HQ IARU)
                log.Add(q);
            }
            var n1Pts = recs.Sum(r => r.Qso.Points);
            int Flag(N1mmRecord r, string k) => int.TryParse(r.Raw.GetValueOrDefault(k, "0"), out var v) ? v : 0;
            // BARTG: N1MM usa il terzo moltiplicatore per i continenti, che nel punteggio sono un fattore a parte
            bool contAsM3 = def.Score == "pointsTimesMultsTimesContinents";
            int N1Mult(N1mmRecord r) => Flag(r, "IsMultiplier1") + Flag(r, "IsMultiplier2") + (contAsM3 ? 0 : Flag(r, "isMultiplier3"));
            var n1Mult = recs.Sum(N1Mult);
            var n1Cont = contAsM3 ? recs.Sum(r => Flag(r, "isMultiplier3")) : 0;
            var n1Mults = recs.ToDictionary(r => r.Qso, N1Mult);
            var n1Points = recs.ToDictionary(r => r.Qso, r => r.Qso.Points);
            int n1Dupes = recs.Count(r => r.IsDupe);
            var res = e.Score(log, qtcs);
            long n1Score = def.Score switch
            {
                "sumPoints" => n1Pts,
                "pointsTimesMultsTimesContinents" => (long)n1Pts * n1Mult * n1Cont,
                _ => def.Mults.Count == 0 ? n1Pts : (long)n1Pts * n1Mult,
            };
            // per QSO: punti e numero di nuovi moltiplicatori (pesati come in N1MM, che nel WAE scrive il peso nel flag)
            double W(Qso q) => q.NewMults.Count == 0 ? 0 : def.Mults.Where(m => m.BandWeight.Count > 0).Any()
                ? q.NewMults.Count * (def.Mults[0].BandWeight.TryGetValue(q.Band, out var w) ? w : def.Mults[0].BandWeight.GetValueOrDefault("*", 1)) : q.NewMults.Count;
            var diffPts = log.Where(q => q.Points != n1Points[q]).ToList();
            var diffMult = log.Where(q => Math.Abs(W(q) - n1Mults[q]) > 0.01).ToList();
            _o.WriteLine($"{inst.ContestNr,3} {inst.ContestName,-11} {def.Id,-11} {res.Qsos + res.Dupes,5} {res.Dupes,2}/{n1Dupes,-2}| {res.Points + res.Qtcs,6} {res.Mults,6} {res.Score,10} | {n1Pts,7} {n1Mult,5} {n1Score,10} | {diffPts.Count,6} {diffMult.Count,7}  {inst.StartDate[..Math.Min(10, inst.StartDate.Length)]}");
            if (debug)
                foreach (var q in log.Where(q => diffPts.Contains(q) || diffMult.Contains(q)))
                    _o.WriteLine($"      {q.TimeUtc:yyyy-MM-dd HHmm} {q.Band,4} {q.Mode,-4} {q.Call,-12} [{string.Join(' ', q.RcvdExch)}] {q.Country}/{q.Continent} cq{q.CqZone} itu{q.ItuZone}{(q.IsDupe ? " DUPE" : "")}: pt {q.Points} vs {n1Points[q]}, molt [{string.Join(", ", q.NewMults)}] vs {n1Mults[q]}");
            compared++;
            Assert.True(res.Qsos + res.Dupes + qtcs.Count == recs.Count);
        }
        _o.WriteLine($"Senza definizione: {string.Join(", ", noDef)}");
        Assert.True(compared > 0);
    }

    /// <summary>Compone lo scambio ricevuto nell'ordine dei campi della definizione, prendendo le colonne N1MM adatte al tipo di campo.</summary>
    static string[] N1mmExchange(N1mmRecord r, IList<ExchangeField> fields)
    {
        string G(string k) { var v = r.Raw.GetValueOrDefault(k, "").Trim(); return v == "0" && k is "NR" or "ZN" ? "" : v; }
        string Text() { var s = G("Sect"); if (s.Length == 0) s = G("Exchange1"); return s.Equals("QSO", StringComparison.OrdinalIgnoreCase) ? "" : s; }
        return fields.Select(f => f.Kind switch
        {
            "rst" => G("RCV"),
            "serial" => G("NR"),
            "ituzone" when f.Hq => Text(),   // IARU HF: zona o sigla HQ
            "cqzone" or "ituzone" => G("ZN"),
            "locator" or "locator4" => G("GridSquare"),
            "power" => G("Power").Length > 0 ? G("Power") : G("Exchange1"),
            _ => Text(),
        }).ToArray();
    }
}
