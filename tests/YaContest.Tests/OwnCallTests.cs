using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>IAC in gruppo: ognuno col suo nominativo, i suoi doppi, i suoi punti e il suo file; l'elenco delle stazioni da rifare.</summary>
public class OwnCallTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static string Json(string id) => File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(Json(id));
    static DateTime T(string s) => DateTime.SpecifyKind(DateTime.ParseExact(s, "yyyy-MM-dd HH:mm", null), DateTimeKind.Utc);
    static readonly DateTime Start = T("2027-01-05 18:00");   // primo martedì: 144 MHz
    static int _id;
    static Qso Q(string op, string call, int min, string loc = "JN54AA", string band = "2") =>
        new() { Id = ++_id, Operator = op, Call = call, Band = band, Mode = Mode.SSB, SentRst = "59", RcvdRst = "59", RcvdExch = new[] { "59", loc }, TimeUtc = Start.AddMinutes(min) };
    static OperatorGroup Group(string secondLocator = "") => new("IC8AAA", "JN70CN", new[] { ("IK8BBB", secondLocator, (IEnumerable<string>)new[] { "IK8BBV" }), ("IZ8CCC", "", Array.Empty<string>()) });
    static ScoringEngine Engine(string me, string secondLocator = "") => new(Def("IAC"), new StationInfo { Call = me, Locator = me == "IK8BBB" && secondLocator.Length > 0 ? secondLocator : "JN70CN" }, null) { Group = Group(secondLocator) };

    [Fact]
    public void DoppiPuntiEBonus_DiOgniOperatore()
    {
        var log = new List<Qso> { Q("IC8AAA", "I4XYZ", 1), Q("IC8AAA", "I4XYZ", 3), Q("IK8BBB", "I4XYZ", 5), Q("", "I2ABC", 7, "JN45AA"), Q("IK8BBV", "I2ABC", 9, "JN45AA") };
        var e = Engine("IC8AAA"); var r = e.Score(log);
        Assert.Equal(new[] { false, true, false, false, false }, log.Select(q => q.IsDupe));
        Assert.Equal(log[0].Points, log[2].Points);   // anche il bonus del quadrato è di ciascuno
        Assert.Equal((2, 1, (long)log[0].Points + log[3].Points), (r.Qsos, r.Dupes, r.Score));   // senza operatore = del titolare
        var b = e.ScoreOf("IK8BBB"); Assert.Equal((2, 0), (b.Qsos, b.Dupes));   // «IK8BBV» era il nominativo prima della correzione
        Assert.Equal(0, e.ScoreOf("IZ8CCC").Qsos);
        // la stessa stazione: doppia per chi l'ha fatta, nuova per chi non l'ha fatta; con e senza lo stato dell'ultimo calcolo
        foreach (var l in new[] { log, log.ToList() })
        {
            Assert.True(Engine2("IK8BBB", l).Evaluate(new Qso { Call = "I4XYZ", Band = "2", Mode = Mode.SSB, TimeUtc = Start.AddMinutes(20) }, l).IsDupe);
            Assert.False(Engine2("IZ8CCC", l).Evaluate(new Qso { Call = "I4XYZ", Band = "2", Mode = Mode.SSB, TimeUtc = Start.AddMinutes(20) }, l).IsDupe);
            Assert.Null(Engine2("IZ8CCC", l).WorkedVariant(new Qso { Call = "I4XYZ/P", Band = "2", Mode = Mode.SSB, TimeUtc = Start.AddMinutes(20) }, l));
        }
        ScoringEngine Engine2(string me, List<Qso> l) { var x = Engine(me); if (ReferenceEquals(l, log)) x.Score(l); return x; }
    }

    [Fact]
    public void UnQsoInCoda_ComeIlRicalcolo_EISenzaGruppoUnLogSolo()
    {
        var log = new List<Qso> { Q("IC8AAA", "I4XYZ", 1), Q("IK8BBB", "I4XYZ", 5) };
        var e = Engine("IK8BBB"); e.Score(log);
        log.Add(Q("IK8BBB", "I2ABC", 8, "JN45AA"));
        var inc = e.ScoreAppended(log)!; var full = Engine("IK8BBB").Score(log);
        Assert.Equal((full.Score, full.Qsos), (inc.Score, inc.Qsos)); Assert.Equal(2, inc.Qsos);
        e.Group = null; Assert.Equal(3, e.Score(log).Qsos + e.Score(log).Dupes); Assert.True(log[1].IsDupe);
    }

    [Fact]
    public void LocatoreDiOgniOperatore_NeiChilometri()
    {
        var log = new List<Qso> { Q("IC8AAA", "I4XYZ", 1), Q("IK8BBB", "I4XYZ", 5) };
        Engine("IC8AAA", "JN61AA").Score(log);
        Assert.Equal(ScoringEngine.AriKm("JN70CN", "JN54AA"), log[0].Points - 250);
        Assert.Equal(ScoringEngine.AriKm("JN61AA", "JN54AA"), log[1].Points - 250);
    }

    [Fact]
    public void DaFare_LeStazioniDellOperatoreDiPrima_SenzaScrivereNiente()
    {
        var log = new List<Qso>
        {
            Q("IC8AAA", "I1OLD", -60 * 24), Q("IC8AAA", "I4XYZ", 1), Q("IC8AAA", "I2ABC", 3, "JN45AA"), Q("IC8AAA", "I5UHF", 4, "JN53AA", "70cm"), Q("IC8AAA", "I6NNN", 5),
            Q("IZ8CCC", "I7ZZZ", 6, "JN81AA"), Q("IC8AAA", "I6NNN", 7),
        };
        log[4].XQso = true; var e = Engine("IK8BBB"); e.Score(log); var now = Start.AddMinutes(30);
        var (from, others, list) = OwnCalls.ToDo(e, log, "2", now);
        Assert.Equal("IC8AAA", from); Assert.Equal(new[] { "IC8AAA", "IZ8CCC" }, others);
        Assert.Equal(new[] { ("I6NNN", "JN54AA"), ("I2ABC", "JN45AA"), ("I4XYZ", "JN54AA") }, list.Select(x => (x.Call, x.Locator)));   // la più recente davanti
        Assert.Equal("I7ZZZ", Assert.Single(OwnCalls.ToDo(e, log, "2", now, "IZ8CCC").Stations).Call);
        Assert.Equal(7, log.Count);
        // fatta: sparisce; rimasta senza locatore: ancora da fare
        log.Add(Q("IK8BBB", "I2ABC", 31, "JN45AA")); log.Add(Q("IK8BBB", "I4XYZ", 32, ""));
        Assert.Equal(new[] { "I6NNN", "I4XYZ" }, OwnCalls.ToDo(e, log, "2", now.AddMinutes(5), "IC8AAA").Stations.Select(x => x.Call));
        // il mese dopo è un'altra tornata
        Assert.Empty(OwnCalls.ToDo(e, log, "2", T("2027-02-02 18:10")).Stations);
        Assert.Null(OwnCalls.ToDo(e, log, "23cm", now).From);
    }

    [Fact]
    public void LaRegola_SoloDoveLaDefinizioneLaDice_ENonPerLeSezioni()
    {
        var iac = Def("IAC"); var r = OwnCalls.For(iac, "IC8AAA")!;
        Assert.Null(OwnCalls.For(iac, "IQ8AB")); Assert.NotNull(OwnCalls.For(iac, "IK8BBB"));
        foreach (var c in new[] { "IC8AAA/P", "IC8AAA/QRP", "IQ8AB/p", "IC8AAA/M" }) Assert.NotNull(OwnCalls.SuffixWarning(iac, c));
        foreach (var c in new[] { "IC8AAA", "9A1AA", "IC8AAA/IT9" }) Assert.Null(OwnCalls.SuffixWarning(iac, c));
        Assert.NotNull(OwnCalls.GroupModeWarning(r, Mode.CW)); Assert.NotNull(OwnCalls.GroupModeWarning(r, Mode.FT8)); Assert.Null(OwnCalls.GroupModeWarning(r, Mode.SSB));
        var others = Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json").Where(f => File.ReadAllText(f).Contains("\"ownCalls\"")).Select(Path.GetFileNameWithoutExtension);
        Assert.Equal(new[] { "IAC" }, others);
    }

    /// <summary>Una gara inventata con la stessa regola e col progressivo: i numeri sono di ogni operatore.</summary>
    [Fact]
    public void Sessione_ProgressivoTurnoECorrezioni()
    {
        var def = ContestDefinition.FromJson(Json("IAC").Replace("\"locator\"\n  ]", "\"serial\"\n  ]").Replace("\"locator\"\r\n  ]", "\"serial\"\r\n  ]"));
        Assert.Contains("serial", def.Sent["*"]);
        var dir = Path.Combine(Path.GetTempPath(), "ya-own-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try
        {
            var file = Path.Combine(dir, "a.yalog"); var me = new StationInfo { Call = "IC8AAA", Locator = "JN70CN" };
            var h = new ContestHeader { Call = "IC8AAA", Locator = "JN70CN", Name = "Anna", Email = "a@example.org", Club = "E01", PowerW = 300, Operators = "IC8AAA", Group = { new GroupOperator { Call = "IK8BBB", Name = "Bruno", Club = "E02", PowerW = 50 } } };
            var s = new ContestSession(def, me, null, file); s.SaveHeader(h);
            Qso Make(string call) => new() { Operator = s.Me.Call, Call = call, Band = "2", Mode = Mode.SSB, RcvdExch = new[] { "59", "JN54AA" }, TimeUtc = Start.AddMinutes(s.Log.Count), SentNr = s.NextSerial("2"), SentExch = "59 " + s.NextSerial("2") };
            s.Add(Make("I4XYZ")); s.Add(Make("I2ABC")); Assert.Equal(3, s.NextSerial("2"));
            h.ApplyOperator(me, "IK8BBB"); h.OnAir = "IK8BBB"; s.SaveHeader(h); s.Rescore();
            Assert.Equal(("IK8BBB", "JN70CN", "Bruno", "", "E02", 50d, ""), (me.Call, me.Locator, me.Name, me.Email, me.Club, me.PowerW, me.Operators));
            Assert.Equal(1, s.NextSerial("2")); Assert.Equal(0, s.Score.Qsos);
            s.Add(Make("I4XYZ")); Assert.False(s.Log[2].IsDupe); Assert.Equal((1, 1), (s.Score.Qsos, s.Log[2].SentNr));
            Assert.Equal(new[] { 2, 1 }, new[] { s.LogOf("IC8AAA").Count, s.LogOf("ik8bbb").Count });
            // riaperto: gruppo e turno sono nel log
            var again = new ContestSession(def, me, null, file);
            Assert.Equal(("IK8BBB", "IK8BBB"), (again.Header!.OnAir, again.Engine.Group!.Calls[1])); Assert.Equal(2, again.NextSerial("2"));
            // nominativo corretto: i QSO restano suoi
            var fix = again.Header.Clone(); fix.Group[0].Was.Add("IK8BBB"); fix.Group[0].Call = "IK8BBD"; again.SaveHeader(fix);
            Assert.Single(again.LogOf("IK8BBD")); Assert.Equal(2, again.LogOf("IC8AAA").Count);
            // ADIF: ogni QSO col nominativo di chi l'ha fatto
            var adif = AdifReader.ParseRecords(AdifWriter.Write(me, again.AdifOptions("x"), again.Log));
            Assert.Equal(new[] { "IC8AAA", "IC8AAA", "IK8BBD" }, adif.Select(r => r["STATION_CALLSIGN"])); Assert.Equal("IK8BBD", adif[2]["OPERATOR"]);
            // il log di una sezione resta uno solo, anche con un gruppo scritto prima
            var iq = fix.Clone(); iq.Call = "IQ8AB"; again.SaveHeader(iq); Assert.Null(again.Engine.Group); Assert.Equal(3, again.LogOf("IQ8AB").Count);
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    [Fact]
    public void UnFileEdiPerOperatore_RilettoSenzaErrori()
    {
        var log = new List<Qso> { Q("IC8AAA", "I4XYZ", 1), Q("IC8AAA", "I2ABC", 3, "JN45AA"), Q("IK8BBB", "I4XYZ", 5) };
        var e = Engine("IC8AAA"); e.Score(log);
        (Dictionary<string, string> Files, EdiContest Ec) Make(StationInfo me, string remark)
        {
            var mine = log.Where(q => e.OperatorOf(q) == me.Call).ToList();
            var ec = new EdiContest(e.Alone(me), me, mine) { Section = "2IT", Remark = remark };
            return (ec.Write(), ec);
        }
        StationInfo St(string c, string n, string club, double w) => new() { Call = c, Name = n, Email = n.ToLowerInvariant() + "@example.org", Club = club, Locator = "JN70CN", PowerW = w };
        var a = Make(St("IC8AAA", "Anna", "E01", 300), ""); var b = Make(St("IK8BBB", "Bruno", "E02", 50), "NEWBIE");
        var fa = EdiFile.Parse(a.Files["2"]); var fb = EdiFile.Parse(b.Files["2"]);
        Assert.Equal(("IC8AAA", "E01", "300", 2), (fa.H("PCall"), fa.H("PClub"), fa.H("SPowe"), fa.Records.Count));
        Assert.Equal(("IK8BBB", "E02", "50", 1), (fb.H("PCall"), fb.H("PClub"), fb.H("SPowe"), fb.Records.Count));
        Assert.Equal(("2IT", "IK8BBB", ""), (fb.H("PSect"), fb.H("RCall"), fb.H("MOpe1")));
        Assert.Contains("[Remarks]\r\nNEWBIE\r\n[QSORecords;1]", b.Files["2"]); Assert.Contains("[Remarks]\r\n[QSORecords;2]", a.Files["2"]);
        Assert.Equal(log[2].Points.ToString(), fb.H("CToSc")); Assert.Equal((log[0].Points + log[1].Points).ToString(), fa.H("CToSc"));
        foreach (var (x, c) in new[] { (a, "IC8AAA"), (b, "IK8BBB") })
            Assert.DoesNotContain(EdiChecker.CheckAll(x.Files, log.Where(q => e.OperatorOf(q) == c).ToList(), x.Ec.CheckOptions()), f => f.Severity != EdiSeverity.Info);
        // /P e sezione scritta male
        var p = Make(St("IC8AAA", "Anna", "Caserta", 300), ""); var bad = St("IC8AAA/P", "Anna", "", 300);
        Assert.Contains(EdiChecker.CheckAll(p.Files, null, p.Ec.CheckOptions()), f => f.Rule == "pclub" && f.Message.Contains("Caserta"));
        var ps = new EdiContest(e.Alone(bad), bad, log.Take(1).ToList()) { Section = "2IT" };
        Assert.Contains(EdiChecker.CheckAll(ps.Write(), null, ps.CheckOptions()), f => f.Rule == "pcall" && f.Severity == EdiSeverity.Error);
    }

    [Fact]
    public void Microonde_UnFilePerBanda_ELaSottocategoriaNonVaInPSect()
    {
        var def = Def("IAC"); var me = new StationInfo { Call = "IC8AAA", Locator = "JN70CN" }; var eng = new ScoringEngine(def, me, null);
        var log = new List<Qso>(); int k = 0;
        foreach (var b in new[] { "13cm", "6cm", "3cm", "1.2cm", "6mm" }) { var q = Q("", "I4XYZ", k++, "JN54AA", b); q.TimeUtc = T("2027-01-26 18:10").AddMinutes(k); log.Add(q); }
        eng.Score(log);
        var ec = new EdiContest(eng, me, log) { Section = "5IT" }; var files = ec.Write();
        Assert.Equal(new[] { "51IT", "52IT", "53IT", "54IT", "55IT" }, new[] { "13cm", "6cm", "3cm", "1.2cm", "6mm" }.Select(b => EdiFile.Parse(files[b]).H("PSect")));
        Assert.Equal(T("2027-01-26 22:00"), ec.PeriodOf("3cm")!.Value.End);
        // chi aveva scelto NEWBIE come sezione
        var nb = new EdiContest(eng, me, new List<Qso> { Q("", "I4XYZ", 1) }) { Section = "NEWBIE" }.Write()["2"];
        Assert.Equal("2IT", EdiFile.Parse(nb).H("PSect")); Assert.Contains("\r\nNEWBIE\r\n", nb);
        Assert.DoesNotContain("NEWBIE", EdiSections.Codes(def)); Assert.DoesNotContain(EdiSections.For(def, "2"), c => c.Id == "PORTATILE");
    }

    [Fact]
    public void ImportareIlFileDiUnAltroOperatore()
    {
        var log = new List<Qso> { Q("IC8AAA", "I4XYZ", 1) }; var e = Engine("IC8AAA"); var me = new StationInfo { Call = "IC8AAA", Locator = "JN70CN" };
        string File(string call, string loc) { var st = new StationInfo { Call = call, Locator = loc }; return new EdiContest(new ScoringEngine(e.Def, st, null), st, new List<Qso> { Q(call, "I4XYZ", 3) }) { Section = "2IT" }.Write()["2"]; }
        var b = EdiImport.Prepare(e, me, log, File("IK8BBB", "JN70CN"));
        Assert.Equal(("IK8BBB", 0, ""), (Assert.Single(b.New).Operator, b.Present, b.NewOperator));   // stessa stazione 2 minuti dopo, ma di un altro
        Assert.Equal(1, EdiImport.Prepare(e, me, log, File("IC8AAA", "JN70CN")).Present);
        var n = EdiImport.Prepare(new ScoringEngine(e.Def, me, null), me, log, File("IU8NEW", "JN71AA"));
        Assert.Equal(("IU8NEW", "JN71AA", 1), (n.NewOperator, n.Locator, n.New.Count)); Assert.Equal("59 JN71AA", n.New[0].SentExch); Assert.Contains(n.Warnings, w => w.Contains("altro operatore"));
    }

    /// <summary>Ogni serata è di una banda: fuori di quella l'orario non si sa e non si dice niente.</summary>
    [Theory]
    [InlineData("IAC", "2", "2027-01-05 18:00 2027-02-02 18:00 2027-04-06 17:00 2027-12-07 18:00", "2027-01-12")]
    [InlineData("IAC", "70cm", "2027-01-12 18:00 2027-07-13 17:00", "2027-01-05")]
    [InlineData("IAC", "23cm", "2027-01-19 18:00", "2027-01-26")]
    [InlineData("IAC", "3cm", "2027-01-26 18:00", "2027-01-19")]
    [InlineData("IAC", "6", "2027-01-14 18:00", "2027-01-07")]
    [InlineData("IAC", "4", "2027-01-21 18:00 2027-04-15 17:00", "2027-01-14")]
    [InlineData("SPAC", "2", "2027-01-05 18:00 2027-04-06 17:00", "2027-01-12")]
    [InlineData("SPAC", "6", "2027-01-07 18:00 2027-02-11 18:00", "2027-02-18")]
    [InlineData("SPAC", "3cm", "2027-01-26 18:00", "2027-01-19")]
    [InlineData("RSGBUKAC", "2", "2027-01-05 20:00 2027-04-06 19:00", "2027-01-12")]
    [InlineData("RSGBUKAC", "13cm", "2027-01-26 19:30 2027-04-27 18:30", "2027-01-19")]
    [InlineData("RSGBFMAC", "70cm", "2027-01-12 19:00 2027-04-13 18:00", "2027-01-05")]
    [InlineData("OKMOONCONTEST", "2", "2027-01-06 19:00 2027-04-07 18:00", "2027-01-13")]
    [InlineData("OKMOONCONTEST", "23cm", "2027-01-27 19:00", "2027-01-20")]
    public void SerateEBande(string id, string band, string starts, string notOn)
    {
        var def = Def(id); var w = starts.Split(' ');
        for (int i = 0; i < w.Length; i += 2) { var s = T(w[i] + " " + w[i + 1]); Assert.Equal(s, ContestRounds.LastStarted(def, band, s.AddMinutes(10))?.Start); }
        Assert.Null(ContestRounds.LastStarted(def, band, T(notOn + " 20:30")));
    }

    [Fact]
    public void LaSerataDeiQuattrotrentadue_NonFaContoPerI144()
    {
        var e = ContestEnd.For(Def("IAC"), "")!; var end = T("2027-01-12 22:00");
        Assert.Equal("Fine fra 10 min", e.Text(end.AddMinutes(-10), "70cm")); Assert.Equal("", e.Text(end.AddMinutes(-10), "2"));
        Assert.NotNull(e.EndedBefore(end.AddMinutes(4), "70cm")); Assert.Null(e.EndedBefore(end.AddMinutes(4), "2"));
    }
}
