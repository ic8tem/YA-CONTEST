using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>Difetti trovati dalla revisione: scadenza di ogni banda, scelte EDI che passavano al log dopo, importazione che non guardava il modo.</summary>
public class EdiReviewTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static DateTime U(int y, int mo, int d, int h, int mi = 0) => new(y, mo, d, h, mi, 0, DateTimeKind.Utc);
    static Qso Q(string call, DateTime t, string band, Mode m = Mode.SSB) => new() { Call = call, Band = band, Mode = m, TimeUtc = t, SentRst = m == Mode.CW ? "599" : "59", RcvdRst = m == Mode.CW ? "599" : "59", SentNr = 1, RcvdExch = new[] { m == Mode.CW ? "599" : "59", "001", "JN54AA" } };

    [Fact]
    public void Scadenza_DiOgniBanda_ELaPiuVicinaInAlto()
    {
        var def = Def("VECCHIACCHI"); var log = new[] { Q("I4XYZ", U(2027, 12, 4, 15), "2"), Q("I4XYZ", U(2027, 12, 5, 9), "70cm") };
        string By(DateTime now, string? band = null) { var (d, r) = ContestPeriod.SendBy(def, "", log, now, null, band); return $"{d:dd/MM} {r:dd/MM}"; }
        var after = U(2027, 12, 6, 12);
        Assert.Equal(new[] { "09/12 14/12", "10/12 15/12" }, new[] { By(after, "2"), By(after, "70cm") });
        Assert.Equal("09/12 14/12", By(after));                     // prima diceva 10/12 e 15/12 anche per i 144
        Assert.Equal("10/12 14/12", By(U(2027, 12, 10, 12)));       // passata quella dei 144 conta l'altra
        Assert.Equal("10/12 15/12", By(U(2027, 12, 20, 12)));       // passate tutte: l'ultima
        Assert.Equal(" ", By(U(2027, 12, 4, 16)));                  // ancora in gara
        // all'avvio il promemoria dice la stessa data
        Assert.Equal(9, LogReminder.Check("x.yalog", def, "", "IC8TST", log, null, null, after)!.DeadlineUtc.Day);

        // Veneto: i 432 di sabato chiudono un giorno prima dei 144
        var v = new[] { Q("I4XYZ", U(2027, 5, 8, 13), "70cm"), Q("I4XYZ", U(2027, 5, 9, 9), "2") };
        Assert.Equal(new DateOnly(2027, 5, 18), ContestPeriod.SendBy(Def("VENETOVU"), "", v, U(2027, 5, 10, 12)).Robot);
    }

    [Fact]
    public void Scadenza_LeSerateDeiMesiPrima_NonTornano()
    {
        var def = Def("IAC"); var log = new[] { Q("I4XYZ", U(2027, 1, 5, 19), "2"), Q("I4XYZ", U(2027, 2, 2, 19), "2") };
        Assert.Equal(U(2027, 2, 5, 21, 59), ContestPeriod.SendBy(def, "", log, U(2027, 2, 3, 12)).Deadline);
        Assert.Equal(U(2027, 2, 5, 21, 59), ContestPeriod.SendBy(def, "", log, U(2027, 2, 20, 12)).Deadline);
    }

    [Fact]
    public void ScelteEdiPerBanda_NonPassanoAlLogNuovo()
    {
        static ContestHeader March() => new() { EdiSection = "01", Operators = "IK8AAA", OnAir = "IK8BBB", EdiSections = { ["2"] = "59" }, EdiOperators = { ["2"] = "IK8AAA IK8BBB" }, Group = { new GroupOperator { Call = "IK8BBB", EdiSections = { ["2"] = "59" } } } };
        // stessa maschera senza cambiare niente: le scelte restano
        var h = March(); h.DropBandChoices(false, "01", "IK8AAA");
        Assert.Equal((1, 1, "IK8BBB"), (h.EdiSections.Count, h.EdiOperators.Count, h.OnAir));
        // cambiata la sezione, o gli operatori: valgono quelli nuovi
        h = March(); h.EdiSection = "03"; h.DropBandChoices(false, "01", "IK8AAA"); Assert.Equal((0, 1), (h.EdiSections.Count, h.EdiOperators.Count));
        h = March(); h.Operators = "IK8CCC"; h.DropBandChoices(false, "01", "IK8AAA"); Assert.Equal((1, 0), (h.EdiSections.Count, h.EdiOperators.Count));
        // log nuovo, anche con gli stessi dati
        h = March(); h.DropBandChoices(true, "01", "IK8AAA");
        Assert.Equal((0, 0, "", 0), (h.EdiSections.Count, h.EdiOperators.Count, h.OnAir, h.Group[0].EdiSections.Count)); Assert.Equal("IK8BBB", h.Group[0].Call);
        // e il file esce con la sezione del log nuovo
        var def = Def("TROFEOARIVHF"); var me = new StationInfo { Call = "IC8TST", Locator = "JN70CN" };
        var ec = new EdiContest(new ScoringEngine(def, me, null), me, new List<Qso> { Q("I4XYZ", U(2027, 5, 8, 15), "2") }) { Section = "01", BandSections = h.EdiSections };
        Assert.Equal("01", ec.SectionOf("2").Code);
    }

    [Theory]
    [InlineData("MQC144", true)]
    [InlineData("OKMOONCONTEST", true)]
    [InlineData("ROMAGNAVHF", false)]
    public void Importazione_UnAltroModoEUnAltroQso_SoloDoveIlModoConta(string id, bool byMode)
    {
        var def = Def(id); var me = new StationInfo { Call = "IC8TST", Locator = "JN70CN" }; var t = U(2027, 6, 6, 10);
        var log = new List<Qso> { Q("IK2ABC", t, "2") };
        EdiImport Import(Mode m) => EdiImport.Prepare(new ScoringEngine(def, me, null), me, log, EdiWriter.WriteAll(me, _ => new EdiOptions(), new List<Qso> { Q("IK2ABC", t.AddMinutes(6), "2", m) })["2"]);
        Assert.Equal(byMode ? 1 : 0, Import(Mode.CW).New.Count);
        Assert.Empty(Import(Mode.SSB).New); Assert.Empty(Import(Mode.FM).New);   // fonia e fonia: lo stesso QSO
    }
}
