// YA-CONTEST — GPL-3.0-or-later
// Prove su log reali forniti dall'utente: il file NON è nel repository.
// Si attivano impostando la variabile d'ambiente YA_TEST_IOTA_CBR al percorso del Cabrillo.
using YaContest.Core.Contest;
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
}
