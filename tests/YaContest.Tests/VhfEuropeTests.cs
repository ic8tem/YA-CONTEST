// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>Contest VHF europei: progressivo per banda o unico dal regolamento, conferma del locatore,
/// distanze poco plausibili nella verifica, un file EDI per banda.</summary>
public class VhfEuropeTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static readonly DateTime T0 = new(2026, 9, 5, 14, 5, 0, DateTimeKind.Utc);

    static Qso Q(int min, string band, string call, string loc, int sentNr = 0, Mode mode = Mode.SSB) => new()
    {
        TimeUtc = T0.AddMinutes(min), Band = band, FreqKHz = Band.FromName(band)!.LowKHz + 300, Mode = mode, Call = call,
        SentNr = sentNr, RcvdRst = "59", RcvdExch = new[] { "59", "001", loc },
    };

    static StationInfo Me() => new() { Call = "IC8TST", Locator = "JN70FQ", Name = "Prova", Email = "x@example.org", PowerW = 100 };

    // ------------------------------------------------------------------ progressivo
    [Fact] public void SerialPerBand_FromRules()
    {
        Assert.True(Def("IARUR1VHF").IsSerialPerBand);            // IARU R1 Handbook: da 001 su ogni banda
        Assert.True(Def("TROFEOARIVHF").IsSerialPerBand);         // regole IARU, un log per banda
        Assert.False(Def("FERRAGOSTOFD").IsSerialPerBand);        // progressivo continuo tra 50, 144 e 432 MHz
        Assert.False(Def("RAEM").IsSerialPerBand);                // HF a coordinate: unico
        Assert.False(Def("CQWWCW").IsSerialPerBand);              // HF senza distanza: unico
        // senza il campo: come prima, per banda nei contest a distanza
        var d = Def("IARUR1VHF"); d.SerialPerBand = null; Assert.True(d.IsSerialPerBand);
        d.Distance = null; Assert.False(d.IsSerialPerBand);
    }

    [Fact] public void NextSerial_PerBandAndSingle()
    {
        var log = new List<Qso>
        {
            Q(0, "2", "IK8ABC", "JN70GR", 1), Q(1, "2", "I0XYZ", "JN61HU", 2), Q(2, "2", "9A2AA", "JN85OR", 3),
            Q(3, "70cm", "IK8ABC", "JN70GR", 1),
        };
        Assert.Equal(4, SerialNumbers.Next(log, "2", perBand: true));
        Assert.Equal(2, SerialNumbers.Next(log, "70cm", perBand: true));
        Assert.Equal(1, SerialNumbers.Next(log, "23cm", perBand: true));
        Assert.Equal(5, SerialNumbers.Next(log, "70cm", perBand: false));
        // dopo una cancellazione il numero non si ripete
        log.RemoveAt(1);
        Assert.Equal(4, SerialNumbers.Next(log, "2", perBand: true));
    }

    [Fact] public void ContestSession_SentNrPerBand()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhfeu-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            ContestSession Session(string id)
            {
                var s = new ContestSession(Def(id), Me(), null, Path.Combine(dir, id + ".jsonl"));
                foreach (var (band, call) in new[] { ("2", "IK8ABC"), ("2", "I0XYZ"), ("70cm", "IK8ABC"), ("2", "9A2AA"), ("70cm", "IZ7QQQ") })
                {
                    var q = Q(s.Log.Count, band, call, "JN70GR");
                    q.SentNr = s.NextSerial(band);
                    s.Add(q);
                }
                return s;
            }
            var iaru = Session("IARUR1VHF");
            Assert.Equal(new[] { 1, 2, 1, 3, 2 }, iaru.Log.Select(q => q.SentNr).ToArray());
            Assert.Equal(1, iaru.NextSerial("23cm"));
            var ferr = Session("FERRAGOSTOFD");
            Assert.Equal(new[] { 1, 2, 3, 4, 5 }, ferr.Log.Select(q => q.SentNr).ToArray());

            // log importato senza progressivi inviati: ricostruiti con la regola del contest
            var imp = new ContestSession(Def("IARUR1VHF"), Me(), null, Path.Combine(dir, "imp.jsonl"));
            foreach (var (band, call, m) in new[] { ("2", "IK8ABC", 0), ("70cm", "IK8ABC", 1), ("2", "I0XYZ", 2) }) imp.Log.Add(Q(m, band, call, "JN70GR"));
            imp.FillMissingSent();
            Assert.Equal(new[] { 1, 1, 2 }, imp.Log.OrderBy(q => q.TimeUtc).Select(q => q.SentNr).ToArray());
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    // ------------------------------------------------------------------ conferma del locatore
    [Fact] public void LocatorConfirm_Mismatch()
    {
        var db = new[] { new LocatorCandidate("JN61FW", LocatorSource.MasterVhf), new LocatorCandidate("JN61GW", LocatorSource.VhfCsv) };
        // uguale (anche a 4 caratteri, anche con 8 caratteri) → nessuna domanda
        Assert.Null(LocatorConfirm.Mismatch("JN61FW", null, null, db));
        Assert.Null(LocatorConfirm.Mismatch("JN61GW", null, null, db));      // l'altro candidato delle banche dati
        Assert.Null(LocatorConfirm.Mismatch("JN61FW", null, "JN61", null));
        Assert.Null(LocatorConfirm.Mismatch("JN61FW12", "JN61FW", null, null));
        // diverso dalle banche dati
        var e = LocatorConfirm.Mismatch("JN61FX", null, null, db);
        Assert.NotNull(e);
        Assert.Equal("JN61FW", e!.Locator);
        Assert.Equal("MasterVHF.dta", e.Source);
        Assert.Equal("JN61FW atteso (MasterVHF.dta): registro JN61FX?", LocatorConfirm.Question(e, "jn61fx"));
        // la call history vale più delle banche dati; il QSO precedente più di tutto
        Assert.Equal("call history", LocatorConfirm.Mismatch("JN61FW", null, "JN61FV", db)!.Source);
        var p = LocatorConfirm.Mismatch("JN61FW", "JN62AA", "JN61FW", db);
        Assert.Equal(("JN62AA", "QSO precedente"), (p!.Locator, p.Source));
        // niente di noto, o locatore non valido: nessuna domanda
        Assert.Null(LocatorConfirm.Mismatch("JN61FX", null, null, null));
        Assert.Null(LocatorConfirm.Mismatch("XX", null, "JN61FW", null));
    }

    // ------------------------------------------------------------------ distanze poco plausibili (solo nella verifica)
    [Fact] public void DistancePlausibility_Table()
    {
        // JN70FQ → IO91 (Londra) ~1800 km: plausibile su 2 m, non su 70 cm
        Assert.Null(DistancePlausibility.Check("JN70FQ", "IO91WM", "2", Mode.SSB));
        Assert.NotNull(DistancePlausibility.Check("JN70FQ", "IO91WM", "70cm", Mode.SSB));
        // KP20 (Helsinki) ~2500 km: troppi in SSB su 2 m, ammessi in meteor scatter e FT8 se sotto i rispettivi massimi
        double km = Locator.Km("JN70FQ", "KP20LE");
        Assert.InRange(km, 2050, 2400);
        var msg = DistancePlausibility.Check("JN70FQ", "KP20LE", "2", Mode.SSB);
        Assert.NotNull(msg);
        Assert.Contains("locatore copiato male", msg);
        Assert.Null(DistancePlausibility.Check("JN70FQ", "KP20LE", "2", Mode.MSK144));
        Assert.Null(DistancePlausibility.Check("JN70FQ", "KP20LE", "2", Mode.FT8));
        // 6 m e HF non si controllano
        Assert.Null(DistancePlausibility.Check("JN70FQ", "PM95", "6", Mode.SSB));
        Assert.Null(DistancePlausibility.Check("JN70FQ", "PM95", "20", Mode.SSB));
        // ogni banda della tabella esiste davvero
        foreach (var b in DistancePlausibility.MaxKm.Keys) Assert.NotNull(Band.FromName(b));
    }

    [Fact] public void RiskyQsos_ListsImplausibleDistance()
    {
        var engine = new ScoringEngine(Def("IARUR1VHF"), Me(), null);
        var log = new List<Qso> { Q(0, "2", "IK8ABC", "JN70GR", 1), Q(1, "23cm", "OH2AAA", "KP20LE", 1), Q(2, "2", "G4ABC", "IO91WM", 2) };
        engine.Score(log);
        var risky = RiskyQsos.Find(engine, log, _ => true);
        var r = Assert.Single(risky);
        Assert.Equal("OH2AAA", r.Q.Call);
        Assert.Contains("locatore copiato male", r.ReasonText);
    }

    // ------------------------------------------------------------------ EDI: un file per banda
    [Fact] public void Edi_OneFilePerBand_NeverMerged()
    {
        var log = new List<Qso>
        {
            Q(0, "2", "IK8ABC", "JN70GR", 1), Q(1, "70cm", "IK8ABC", "JN70GR", 1), Q(2, "2", "I0XYZ", "JN61HU", 2),
            Q(3, "23cm", "IZ7QQQ", "JN80AA", 1),
        };
        // QSO importato senza banda: va nel file della sua frequenza, non si perde
        var nb = Q(4, "70cm", "IZ8BBB", "JN70HQ", 2); nb.Band = ""; log.Add(nb);
        var files = EdiWriter.WriteAll(Me(), new EdiOptions { TName = "Prova" }, log);
        Assert.Equal(new[] { "2", "23cm", "70cm" }, files.Keys.OrderBy(k => k).ToArray());
        int Records(string t) => int.Parse(t.Split("\r\n").First(l => l.StartsWith("[QSORecords;"))[12..^1]);
        Assert.Equal(2, Records(files["2"]));
        Assert.Equal(2, Records(files["70cm"]));
        Assert.Equal(1, Records(files["23cm"]));
        foreach (var (band, text) in files)
        {
            Assert.StartsWith("[REG1TEST;1]", text);
            Assert.Single(text.Split("\r\n"), l => l.StartsWith("PBand="));
            Assert.Contains("PBand=" + EdiWriter.PBandName(band) + "\r\n", text);
        }
        Assert.Contains("IZ8BBB", files["70cm"]);
        Assert.DoesNotContain("IZ7QQQ", files["2"]);
        Assert.Equal("IC8TST_145MHz.edi", EdiWriter.FileName("IC8TST", "2"));
        Assert.Equal("IC8TST_435MHz.edi", EdiWriter.FileName("IC8TST", "70cm"));
        Assert.Equal("IC8TST_1_3GHz.edi", EdiWriter.FileName("IC8TST", "23cm"));
        Assert.Equal("IC8TST_P_10GHz.edi", EdiWriter.FileName("IC8TST/P", "3cm"));
        Assert.Equal(files.Count, files.Keys.Select(b => EdiWriter.FileName("IC8TST", b)).Distinct().Count());
    }
}
