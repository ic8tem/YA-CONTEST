using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>R1: conto alla rovescia e QSO fatti dopo la fine della gara.</summary>
public class ContestEndTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static readonly StationInfo Me = new() { Call = "IC8TST", Locator = "JN70CN" };
    static DateTime U(int mo, int d, int h, int mi = 0, int s = 0) => new(2026, mo, d, h, mi, s, DateTimeKind.Utc);
    static Qso Q(string call, DateTime t, string band = "2", string loc = "JN48AA") => new() { Call = call, Band = band, Mode = Mode.SSB, RcvdExch = new[] { "59", "001", loc }, TimeUtc = t };

    [Fact]
    public void ContoEFine()
    {
        var e = ContestEnd.For(Def("IARUR1VHF"), "")!;   // 145 MHz: 5-6 settembre 2026, 14-14 UTC
        Assert.Equal("", e.Text(U(9, 6, 13, 40)));
        Assert.Equal("Fine fra 15 min", e.Text(U(9, 6, 13, 45)));
        Assert.Equal("Fine fra 1 min", e.Text(U(9, 6, 13, 59, 30)));
        Assert.Equal(ContestEnd.Over, e.Text(U(9, 6, 14)));
        Assert.Equal("", e.Text(U(9, 8, 14)));           // due giorni dopo non si scrive più niente
        Assert.Equal("", e.Text(U(9, 5, 13, 50)));       // prima dell'inizio
        Assert.Null(e.EndedBefore(U(9, 6, 13, 59, 59)));
        Assert.Equal(U(9, 6, 14), e.EndedBefore(U(9, 6, 14)));
        Assert.Equal(U(9, 6, 14), e.EndedBefore(U(9, 6, 14, 0, 59)));
        Assert.Null(e.EndedBefore(U(8, 1, 10)));         // un giorno qualunque
    }

    [Fact]
    public void PiuTappeNelloStessoLog_OgnunaConLaSuaFine()
    {
        var e = ContestEnd.For(Def("IARUR1VHF"), "")!;   // UHF: 3-4 ottobre
        Assert.Null(e.EndedBefore(U(10, 3, 15)));        // la tappa dopo non è «dopo la fine» di quella prima
        Assert.Equal(U(10, 4, 14), e.EndedBefore(U(10, 4, 14, 4)));
    }

    [Fact]
    public void FineAMezzanotte()
    {
        var d = Def("CQWWCW");   // 28-29 novembre 2026
        var e = ContestEnd.For(d, "")!;
        Assert.Null(e.EndedBefore(U(11, 29, 23, 59, 59)));
        Assert.Equal(U(11, 30, 0), e.EndedBefore(U(11, 30, 0)));
        Assert.Equal("Fine fra 10 min", e.Text(U(11, 29, 23, 50)));
    }

    [Theory]
    [InlineData("DX")]
    [InlineData("UKSMGSUMMER")]
    public void FineNonCerta_NienteScritta(string id)
    {
        if (ContestEnd.For(Def(id), "") is not { } e) return;
        // se la definizione basta, l'ora dev'essere una sola
        Assert.Single(System.Text.RegularExpressions.Regex.Matches(Def(id).When, @"\d\d:\d\d.\d\d:\d\d").Select(m => m.Value).Distinct());
        Assert.Equal("", e.Text(U(8, 12, 3)));
    }

    static DateTime T(string s) => DateTime.SpecifyKind(DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", null), DateTimeKind.Utc);

    /// <summary>La stessa regola per il conto, i punti e il file: orario della banda, d'estate e d'inverno.</summary>
    [Theory]
    [InlineData("ROMAGNAVHF", "2", "2027-01-03 09:00", "2027-01-03 14:00")]
    [InlineData("ROMAGNAVHF", "70cm", "2027-02-06 09:00", "2027-02-06 14:00")]
    [InlineData("ROMAGNAVHF", "23cm", "2027-02-07 09:00", "2027-02-07 15:00")]
    [InlineData("ROMAGNAVHF", "3cm", "2027-02-07 09:00", "2027-02-07 15:00")]
    [InlineData("MARCONIVHF", "2", "2027-11-06 14:00", "2027-11-07 14:00")]
    [InlineData("IAC", "2", "2027-01-05 18:00", "2027-01-05 22:00")]
    [InlineData("IAC", "2", "2027-07-06 17:00", "2027-07-06 21:00")]
    [InlineData("IAC", "70cm", "2027-11-09 18:00", "2027-11-09 22:00")]
    public void FineDiOgniBanda(string id, string band, string start, string end)
    {
        var def = Def(id); var (s, f) = (T(start), T(end)); var e = ContestEnd.For(def, "")!;
        Assert.Equal((s, f), ContestPeriod.ForQso(def, "", Array.Empty<Qso>(), Q("DL1ABC", f.AddMinutes(4), band)));
        Assert.Equal("", e.Text(s.AddMinutes(-1), band)); Assert.Equal("", e.Text(f.AddMinutes(-16), band));
        Assert.Equal("Fine fra 15 min", e.Text(f.AddMinutes(-15), band)); Assert.Equal(ContestEnd.Over, e.Text(f, band));
        Assert.Null(e.EndedBefore(f.AddMinutes(-1), band)); Assert.Equal(f, e.EndedBefore(f.AddMinutes(4), band));
        Assert.Null(e.EndedBefore(f.AddDays(3), band));
        var eng = new ScoringEngine(def, Me, null) { End = e };
        var log = new[] { Q("IK4XYZ", f.AddMinutes(-1), band, "JN54AA"), Q("I2ABC", f.AddMinutes(4), band, "JN45AA") };
        if (id == "IAC") foreach (var q in log) q.RcvdExch = new[] { "59", q.RcvdExch[2] };   // niente progressivo
        if (id == "MARCONIVHF") foreach (var q in log) q.Mode = Mode.CW;
        eng.Score(log); Assert.True(log[0].Points > 0); Assert.Equal(0, log[1].Points);
        var ec = new EdiContest(eng, Me, log);
        Assert.Equal((s, f), (ec.PeriodOf(band)!.Value.Start, ec.PeriodOf(band)!.Value.End));
    }

    [Fact]
    public void AltraBandaOAltroGiorno_NonCerta()
    {
        var e = ContestEnd.For(Def("ROMAGNAVHF"), "")!;
        Assert.Null(e.EndedBefore(T("2027-01-03 14:04"), "70cm"));   // il 3 gennaio è solo dei 144
        Assert.Null(e.EndedBefore(T("2028-01-02 14:04"), "2"));      // le date 2028 non si sanno
        Assert.Null(ContestEnd.For(Def("IAC"), "")!.EndedBefore(T("2027-01-04 22:30"), "2"));   // lunedì: non c'è gara
    }

    [Fact]
    public void DopoLaFine_NelLogAZero_NonOccupaENonDaMoltiplicatori()
    {
        var e = new ScoringEngine(Def("IARUR1VHF"), Me, null) { End = ContestEnd.For(Def("IARUR1VHF"), "") };
        var log = new[] { Q("DL1ABC", U(9, 6, 13, 59, 59)), Q("OK1XYZ", U(9, 6, 14, 4)), Q("DL1ABC", U(9, 6, 14, 5)) };
        var r = e.Score(log);
        Assert.True(log[0].Points > 0); Assert.Equal(log[0].Points, r.Points);
        Assert.Equal(new[] { 0, 0 }, log.Skip(1).Select(q => q.Points)); Assert.DoesNotContain(log, q => q.IsDupe);
        Assert.Equal(3, r.Qsos);
        Assert.Contains("dopo la fine della gara (14:00 UTC): 0 punti", RiskyQsos.Find(e, log, null).Select(x => x.ReasonText).Last());
        Assert.Contains(RulesChecker.Check(e, log.ToList(), ""), m => m.Contains("2 QSO dopo la fine della gara"));
        var ev = e.Evaluate(Q("F1ABC", U(9, 6, 14, 6)), log);
        Assert.Equal(0, ev.Points); Assert.Contains(ev.RuleWarnings, w => w.StartsWith("dopo la fine della gara"));
        // senza la fine i punti sono quelli di sempre
        Assert.True(new ScoringEngine(Def("IARUR1VHF"), Me, null).Score(log.Select(q => Q(q.Call, q.TimeUtc)).ToArray()).Points > r.Points);
    }

    [Fact]
    public void Sessione_IncrementaleUgualeAlRicalcolo_EInizioSceltoAMano()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-end-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var s = new ContestSession(Def("IARUR1VHF"), Me, null, Path.Combine(dir, "a.yalog"));
            foreach (var q in new[] { Q("DL1ABC", U(9, 6, 13)), Q("OK1XYZ", U(9, 6, 14, 4)), Q("F1ABC", U(9, 6, 13, 30)) }) s.Add(q);
            Assert.Equal(0, s.Log[1].Points);
            long inc = s.Score.Score; s.Rescore(); Assert.Equal(inc, s.Score.Score);
            s.SetStartOverride(U(9, 5, 15));   // un'ora più tardi: 14:04 è ancora gara
            Assert.True(s.Log[1].Points > 0); Assert.True(s.Score.Score > inc);
            s.SetStartOverride(null); Assert.Equal(inc, s.Score.Score);
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }
}
