// YA-CONTEST — GPL-3.0-or-later
// Verifica del regolamento e trasmettitori: 10 minuti e cambi di banda contati per run e mult, TX1 e TX2.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class TransmitterRulesTests
{
    const string MS = "MULTI-OP ALL HIGH CW ONE", M2 = "MULTI-OP ALL HIGH CW TWO";
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static StationInfo Me() => new() { Call = "IC8TEM", Locator = "JN70", CqZone = 15, ItuZone = 28 };
    static Qso Q(double min, string band, int tx = 1, Mode mode = Mode.CW, string call = "K1ABC") =>
        new() { TimeUtc = T0.AddMinutes(min), Band = band, FreqKHz = Band.FromName(band)!.LowKHz + 10, Radio = tx, Mode = mode, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "05" } };
    static List<RuleNote> Notes(string id, string cat, IReadOnlyList<Qso> log) => RulesChecker.Notes(new ScoringEngine(Def(id), Me(), null), log, cat);

    [Fact]
    public void MultiSingle_LaMultNonRompeLaRegolaDellaRun()
    {
        // run ferma sui 20, mult che lavora i 15 in mezzo e poi passa ai 10 dopo 11 minuti
        var ok = new[] { Q(0, "20"), Q(2, "15", 2), Q(4, "20"), Q(8, "15", 2), Q(13, "10", 2), Q(14, "20") };
        Assert.Contains(Notes("CQWWCW", MS, ok), n => n.Text == "Regola dei 10 minuti rispettata.");
        // la mult che cambia dopo 3 minuti viola la sua regola, la run no
        var bad = new[] { Q(0, "20", call: "RUN1A"), Q(2, "15", 2), Q(5, "10", 2, call: "MU2T"), Q(6, "20", call: "RUN2A") };
        var n = Assert.Single(Notes("CQWWCW", MS, bad), x => x.Text.StartsWith("Regola dei 10 minuti"));
        Assert.Equal("MU2T", Assert.Single(n.Qsos!).Call);
        // WAE: la mult non ha i 10 minuti. IARU: niente mult, due PC sono lo stesso trasmettitore
        Assert.Contains(Notes("WAECW", MS, bad), x => x.Text == "Regola dei 10 minuti rispettata.");
        Assert.Contains(Notes("IARUHF", "MULTI-OP ALL HIGH MIXED ONE", bad), x => x.Text.StartsWith("Regola dei 10 minuti: "));
    }

    [Fact]
    public void MultiTwo_AlternareITrasmettitoriNonECambiareBanda()
    {
        var alt = Enumerable.Range(0, 40).Select(i => Q(i, i % 2 == 0 ? "20" : "15", i % 2 + 1)).ToList();
        Assert.Contains(Notes("CQWWCW", M2, alt), n => n.Text == "Cambi di banda entro 8 all'ora.");
        // TX2 con 9 cambi nell'ora, TX1 fermo
        var bad = Enumerable.Range(0, 10).Select(i => Q(i * 5, i % 2 == 0 ? "40" : "15", 2)).Append(Q(1, "20")).ToList();
        Assert.Equal("Più di 8 cambi di banda in 1 ore (es. 28 00h TX2: 9).", Assert.Single(Notes("CQWWCW", M2, bad), n => n.Text.Contains("cambi di banda")).Text);
        Assert.Equal((T0, 9, 2), Assert.Single(RulesChecker.BandChangesOver(bad, 8, InterlockDefinition.For(Def("CQWWCW"), M2))));
        Assert.Equal(40 - 1, Assert.Single(RulesChecker.BandChangesOver(alt, 8)).Changes);   // senza regole: un trasmettitore solo
    }

    [Fact]
    public void OreDiAttivita_SenzaMult_DuePcSonoUnTrasmettitore()
    {
        var log = new List<Qso> { Q(0, "20", 1), Q(3, "15", 2) };
        var rep = OperatingTimeCalc.Compute(TimeLimits.For(Def("IARUHF"), "MULTI-OP ALL HIGH MIXED ONE"), log, null, null, T0.AddMinutes(20), T0);
        Assert.Equal(1, Assert.Single(rep.Transmitters).TenMinuteViolations);
        rep = OperatingTimeCalc.Compute(TimeLimits.For(Def("CQWWCW"), MS), log, null, null, T0.AddMinutes(20), T0);
        Assert.Equal(new[] { (1, 0), (2, 0) }, rep.Transmitters.Select(t => (t.Radio, t.TenMinuteViolations)));
    }

    /// <summary>EUHFC: «al massimo 10 cambi di banda e di modo per ora d'orologio, banda e modo insieme = 1 cambio».</summary>
    [Fact]
    public void Euhfc_ContaAncheICambiDiModo()
    {
        const string cat = "SINGLE-OP ALL HIGH MIXED";
        var modes = Enumerable.Range(0, 12).Select(i => Q(i * 4, "20", mode: i % 2 == 0 ? Mode.CW : Mode.SSB)).ToList();   // 11 cambi di modo, sempre sui 20
        var n = Assert.Single(Notes("EUHFC", cat, modes), x => x.Text.Contains("cambi di banda e di modo"));
        Assert.True(n.Warn); Assert.StartsWith("Più di 10", n.Text);
        var both = Enumerable.Range(0, 11).Select(i => Q(i * 5, i % 2 == 0 ? "20" : "40", mode: i % 2 == 0 ? Mode.CW : Mode.SSB)).ToList();   // 10 cambi di tutti e due insieme
        Assert.Contains(Notes("EUHFC", cat, both), x => x.Text == "Cambi di banda e di modo entro 10 all'ora.");
        var lim = TimeLimits.For(Def("EUHFC"), cat);
        Assert.Contains(lim.Summary(), x => x.StartsWith("Cambi di banda e di modo al massimo: 10"));
        Assert.Equal((11, 1), OperatingTimeCalc.Compute(lim, modes, null, null, T0.AddMinutes(50), T0).Transmitters.Select(t => (t.ChangesThisHour, t.HoursOverChangeLimit)).Single());
        Assert.Equal(10, OperatingTimeCalc.Compute(lim, both, null, null, T0.AddMinutes(51), T0).Transmitters.Single().ChangesThisHour);
        // dove la definizione parla solo di banda il modo resta libero
        Assert.Contains(Notes("WWDIGI", "MULTI-OP ALL HIGH DIGI ONE", modes), x => x.Text == "Cambi di banda entro 8 all'ora.");
    }

    /// <summary>La colonna del trasmettitore viene dalla definizione: stazione mult ammessa, o due trasmettitori.</summary>
    [Theory]
    [InlineData("CQWWCW", MS, true)]
    [InlineData("CQWWCW", M2, true)]
    [InlineData("CQWWCW", "MULTI-OP ALL HIGH CW UNLIMITED", false)]
    [InlineData("CQWWCW", "SINGLE-OP ALL HIGH CW ONE", false)]
    [InlineData("RDXC", "MULTI-OP ALL HIGH MIXED ONE", true)]
    [InlineData("SACCW", MS, true)]
    [InlineData("CQWPXCW", MS, false)]
    [InlineData("IARUHF", "MULTI-OP ALL HIGH MIXED ONE", false)]
    public void ColonnaDelTrasmettitore_DallaDefinizione(string id, string cat, bool column) => Assert.Equal(column, InterlockDefinition.For(Def(id), cat).LogsTransmitter);

    [Fact]
    public void RunEMult_ConUnPcSolo()
    {
        var file = Path.Combine(Path.GetTempPath(), $"ya-tx-{Guid.NewGuid():N}.yalog");
        try
        {
            ContestSession Open(string cat) { var x = new ContestSession(Def("CQWWCW"), Me(), null, file); x.SaveHeader(new ContestHeader { Category = cat }); return x; }
            var s = Open(MS);
            Assert.Equal(1, s.Tx);
            s.Tx = 2; s.Add(Q(0, "15", s.Tx));
            Assert.Equal(2, Open(MS).Tx);   // riaperto: si riprende da dov'era
            s = Open("SINGLE-OP ALL HIGH CW ONE"); s.Tx = 2;
            Assert.Equal(1, s.Tx);          // un segnale solo
        }
        finally { File.Delete(file); }
    }

    /// <summary>La colonna si rilegge importando il file, anche in un multi-single e con un QSO solo; senza colonna niente cambia.</summary>
    [Fact]
    public void Cabrillo_RileggeIlTrasmettitore()
    {
        CabrilloLog Back(bool column, params Qso[] log) => CabrilloReader.Parse(CabrilloWriter.Write(Me(), new CabrilloOptions { Contest = "CQ-WW-CW", Category = ContestCategory.Parse(MS), TransmitterId = column }, log));
        var back = Back(true, Q(0, "20"), Q(1, "15", 2), Q(2, "20"));
        Assert.Equal(new[] { 1, 2, 1 }, back.Qsos.Select(q => q.Radio));
        Assert.All(back.Qsos, q => Assert.Equal(new[] { "599", "05" }, q.RcvdExch));
        var one = Assert.Single(Back(true, Q(1, "15", 2)).Qsos);
        Assert.Equal((2, "599 05", "599 15", "K1ABC"), (one.Radio, string.Join(" ", one.RcvdExch), one.SentExch, one.Call));
        one = Assert.Single(Back(false, Q(1, "15", 2)).Qsos);
        Assert.Equal((1, "599 05"), (one.Radio, string.Join(" ", one.RcvdExch)));
    }
}
