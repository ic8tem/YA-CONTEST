using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>Ore che contano dal primo QSO, nome del file EDI, operatori per banda e importazione dei file EDI.</summary>
public class EdiHoursImportTests
{
    static ContestDefinition Def(string id) => ContestRoundsTests.Def(id);
    static readonly StationInfo Me = new() { Call = "IC8TST", Locator = "JN70CN", Name = "Prova", Email = "a@b.it", PowerW = 100, Antenna = "9 el" };
    static DateTime U(int mo, int d, int h, int mi = 0) => new(2027, mo, d, h, mi, 0, DateTimeKind.Utc);
    static int _nr;
    static Qso Q(DateTime t, string band = "2", string? call = null, string loc = "JN54AA", Mode mode = Mode.SSB)
    {
        int n = Interlocked.Increment(ref _nr); var r = mode == Mode.CW ? "599" : "59";
        return new Qso { Id = n, TimeUtc = t, Band = band, Mode = mode, Call = call ?? $"IK4A{(char)('A' + n / 26 % 26)}{(char)('A' + n % 26)}", SentRst = r, RcvdRst = r, SentNr = n, RcvdExch = new[] { r, "001", loc } };
    }
    static ScoringEngine Eng(ContestDefinition d, string cat, Dictionary<string, string>? bands = null, DateTime? start = null) => new(d, Me, null) { Hours = CountedHours.For(d, "SINGLE-OP ALL HIGH", cat, bands, start) };

    // ---------------------------------------------------------------- ore

    [Fact] public void Marconi59_SeiOreDiSeguito_IlRestoVale0()
    {
        var d = Def("MARCONIVHF"); var e = Eng(d, "59");
        var log = new[] { Q(U(11, 6, 15), mode: Mode.CW), Q(U(11, 6, 20, 59), mode: Mode.CW), Q(U(11, 6, 21), mode: Mode.CW), Q(U(11, 7, 9), mode: Mode.CW) };
        var s = e.Score(log);
        Assert.Equal(new[] { true, true, false, false }, log.Select(q => q.Points > 0));
        Assert.Equal(log[0].Points + log[1].Points, s.Score);
        Assert.Equal(4, s.Qsos);   // restano nel log
        // la stessa stazione su tutte le 24 ore: contano tutti
        Assert.All(new[] { Eng(d, "57"), Eng(d, "") }, x => Assert.Null(x.Hours));
    }

    [Fact] public void Trofeo59_UnaPausaDiDueOre_LaPrimaNonLaPiuLunga()
    {
        var e = Eng(Def("TROFEOARIVHF"), "59");
        // 14:00-16:00, pausa di 2 ore, 18:00-19:00, pausa di 3 (conta come attività): le 6 ore finiscono alle 21:59
        var log = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 15)), Q(U(5, 1, 16)), Q(U(5, 1, 18)), Q(U(5, 1, 19)), Q(U(5, 1, 21, 58)), Q(U(5, 1, 21, 59)), Q(U(5, 2, 8)) };
        e.Score(log);
        Assert.Equal(new[] { true, true, true, true, true, true, false, false }, log.Select(q => q.Points > 0));
        // un minuto meno di due ore non è una pausa
        var l2 = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 15, 59)), Q(U(5, 1, 19, 59)), Q(U(5, 1, 20)) };
        e.Score(l2);
        Assert.Equal(new[] { true, true, true, true }, l2.Select(q => q.Points > 0));
        var l3 = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 15, 59)), Q(U(5, 1, 17, 58)), Q(U(5, 1, 19, 57)), Q(U(5, 1, 20)) };
        e.Score(l3);
        Assert.Equal(new[] { true, true, true, true, false }, l3.Select(q => q.Points > 0));
    }

    [Fact] public void OreDiUnaBanda_NonToccanoLeAltre_ELeGareNonSiSommano()
    {
        var d = Def("TROFEOARIVHF");
        // 59 a 144; a 432 la sezione scelta è la 03: nessun limite
        var e = Eng(d, "59", new() { ["70cm"] = "03" });
        var log = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 14, 30), "70cm"), Q(U(5, 1, 15, 30)), Q(U(5, 1, 17)), Q(U(5, 1, 18, 30)), Q(U(5, 1, 20)), Q(U(5, 1, 21, 5), "70cm"), Q(U(5, 2, 9), "70cm"), Q(U(7, 3, 14)), Q(U(7, 3, 15)) };
        e.Score(log);
        Assert.Equal(new[] { true, true, true, true, true, false, true, true, true, true }, log.Select(q => q.Points > 0));
        // 59 e 60: ogni banda ha le sue sei ore
        e = Eng(d, "59", new() { ["70cm"] = "60" });
        log = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 15, 30)), Q(U(5, 1, 17)), Q(U(5, 1, 18, 30)), Q(U(5, 1, 19), "70cm"), Q(U(5, 1, 19, 59)), Q(U(5, 1, 20)), Q(U(5, 1, 20, 1), "70cm") };
        e.Score(log);
        Assert.Equal(new[] { true, true, true, true, true, true, false, true }, log.Select(q => q.Points > 0));
    }

    [Fact] public void Rsgb_StesseOreSuTutteLeBande_PausePiuCorteDiUnOraNo()
    {
        var d = Def("RSGBMARCH"); var e = Eng(d, "6S");
        var log = new[] { Q(U(3, 6, 14), "2"), Q(U(3, 6, 16), "70cm"), Q(U(3, 6, 17), "2"), Q(U(3, 6, 18), "2"), Q(U(3, 6, 19), "2") };
        e.Score(log);
        Assert.All(log, q => Assert.True(q.Points > 0));   // le pause di un'ora o più non contano
        Assert.Equal(6, e.Hours!.HoursOn("70cm"));
        var l = Enumerable.Range(0, 9).Select(i => Q(U(3, 6, 14).AddMinutes(50 * i), i % 2 == 0 ? "2" : "70cm")).ToArray();   // 14:00 … 20:40
        e.Score(l);
        Assert.Equal(8, l.Count(q => q.Points > 0));   // l'ottavo è alle 19:50, il nono alle 20:40
    }

    [Fact] public void ProveXqsoEDoppi_NonSpostanoLInizio()
    {
        var e = Eng(Def("TROFEOARIVHF"), "59");
        var x = Q(U(5, 1, 14)); x.XQso = true;
        var log = new[] { Q(U(5, 1, 9)), x, Q(U(5, 1, 15), call: "IK4ZZZ"), Q(U(5, 1, 16, 30)), Q(U(5, 1, 16, 31), call: "IK4ZZZ"), Q(U(5, 1, 18)), Q(U(5, 1, 19, 30)), Q(U(5, 1, 20, 59)), Q(U(5, 1, 21)) };
        e.Score(log);
        Assert.Equal(new[] { true, false, true, true, false, true, true, true, false }, log.Select(q => q.Points > 0));
        // inizio scelto a mano
        e = Eng(Def("TROFEOARIVHF"), "59", start: U(5, 1, 16));
        log = new[] { Q(U(5, 1, 15)), Q(U(5, 1, 16)), Q(U(5, 1, 21, 59)) };
        e.Score(log);
        Assert.All(log, q => Assert.True(q.Points > 0));
    }

    [Fact] public void AggiuntaInCoda_EQsoInCorso_ComeIlRicalcolo()
    {
        var e = Eng(Def("TROFEOARIVHF"), "59"); var f = Eng(Def("TROFEOARIVHF"), "59");
        var log = new List<Qso>(); e.Score(log);
        foreach (var t in new[] { U(5, 1, 14), U(5, 1, 17), U(5, 1, 20), U(5, 1, 21, 30), U(5, 1, 22, 59) })
        {
            var c = Q(t); var ev = e.Evaluate(c, log); var cold = f.Evaluate(c, log);
            log.Add(c);
            var inc = e.ScoreAppended(log); Assert.NotNull(inc);
            Assert.Equal(c.Points, ev.Points); Assert.Equal(ev.Points, cold.Points);
            Assert.Equal(c.Points == 0, ev.RuleWarnings.Any(w => w.Contains("oltre le 6 ore")));
            Assert.Equal(f.Twin().Score(log.ToList()).Score, inc!.Score);
        }
        Assert.Equal(new[] { true, true, true, true, false }, log.Select(q => q.Points > 0));   // 14:00, pausa di 3 ore, 17:00 … 22:58
    }

    [Fact] public void OreDiAttivita_DiconoLoStessoDelPunteggio()
    {
        var d = Def("TROFEOARIVHF"); var e = Eng(d, "59");
        var log = new[] { Q(U(5, 1, 14)), Q(U(5, 1, 15)), Q(U(5, 1, 15, 5), "70cm"), Q(U(5, 1, 17)), Q(U(5, 1, 20)), Q(U(5, 1, 21, 58)), Q(U(5, 1, 21, 59)), Q(U(5, 1, 22)) };
        e.Score(log);
        var (lim, start, l) = Assert.Single(ContestRounds.Split(d, "59", log));
        Assert.DoesNotContain(l, q => q.Band == "70cm");
        var r = OperatingTimeCalc.Compute(lim, l, null, null, U(5, 3, 0), start);
        Assert.Equal(log.Count(q => q.Band == "2" && q.Points == 0), r.QsosAfterLimit);
        Assert.Contains(r.Warnings, w => w.Contains("valgono 0 punti"));
        Assert.DoesNotContain(r.Warnings, w => w.Contains("log checker"));
        Assert.Contains(lim.Summary(), x => x.Contains("la prima"));
    }

    /// <summary>Solo le categorie a sei ore contano le prime: con quelle normali, e con la categoria di serie, tutto resta com'era.</summary>
    [Fact] public void OgniDefinizione_SoloLeCategorieAOre()
    {
        foreach (var d in ContestDefinition.LoadFolder(Path.Combine(ContestRoundsTests.Root(), "data", "contests")))
        {
            var cats = d.Rules?.Categories ?? new();
            if (cats.Any(c => c.CountFirstHours != null))
            {
                Assert.Null(CountedHours.For(d, "SINGLE-OP ALL HIGH")); Assert.Null(CountedHours.For(d, "MULTI-OP ALL HIGH MIXED"));
            }
            foreach (var c in cats)
            {
                if (c.CountFirstHours != null)
                {
                    Assert.True(c.CountFirstHours is "band" or "log" && c.MaxOperatingHours == 6 && (c.ConsecutiveHours || c.MinOffTimeMinutes != null), d.Id + " " + c.Id);
                    var h = CountedHours.For(d, "", c.Id); Assert.NotNull(h);
                    foreach (var b in ContestRounds.BandsOf(c)) Assert.Equal(6, h!.HoursOn(b));
                }
            }
        }
        Assert.Null(CountedHours.For(Def("UKSMGSUMMER"), "", "SO6H-FIXED"));   // lì il periodo lo sceglie l'operatore
    }

    [Fact] public void FileEdi_LogCompletoPunteggioDelleSeiOre()
    {
        var d = Def("MARCONIVHF"); var e = Eng(d, "59");
        var log = new[] { Q(U(11, 6, 15), mode: Mode.CW), Q(U(11, 6, 20), mode: Mode.CW), Q(U(11, 6, 22), mode: Mode.CW) };
        var s = e.Score(log);
        var ec = new EdiContest(e, Me, log) { Section = "59", Category = "SINGLE-OP ALL HIGH" };
        var f = EdiFile.Parse(Assert.Single(ec.Write()).Value);
        Assert.Equal(3, f.Records.Count); Assert.Equal(s.Score.ToString(), f.H("CToSc")); Assert.Equal("59", f.H("PSect"));
        var found = EdiChecker.CheckAll(ec.Write(), log, ec.CheckOptions());
        Assert.DoesNotContain(found, x => x.Rule is "points" || x.Rule == "claimed" && x.Severity != EdiSeverity.Info);
        Assert.Contains(found, x => x.Severity == EdiSeverity.Info && x.Message.Contains("1 QSO fatto dopo le 6 ore di gara"));
    }

    // ---------------------------------------------------------------- nome del file

    [Theory]
    [InlineData("ROMAGNAVHF", "432F", "70cm", "IZ4GWE", "IZ4GWE_432F.edi")] [InlineData("ROMAGNAVHF", "1296P", "13cm", "IZ4GWE", "IZ4GWE_2300P.edi")] [InlineData("ROMAGNAVHF", "144F", "2", "IC8TST/P", "IC8TST-P_144F.edi")]
    [InlineData("OKSUBREG1", "SO", "2", "OK1XXX", "01OK1XXX.edi")] [InlineData("OKSUBREG1", "6H MO", "70cm", "OK1XXX", "64OK1XXX.edi")] [InlineData("OKMIKROVLNY", "MO", "1.2mm", "OK1XXX", "26OK1XXX.edi")]
    [InlineData("APULIAQRP", "02", "2", "IK7HIN", "02_IK7HIN.edi")] [InlineData("FERRAGOSTOFD", "QP", "2", "IW2NTF", "QP_IW2NTF.EDI")] [InlineData("TROFEOARI50", "6F", "6", "I7CSB", "6F-I7CSB.EDI")]
    [InlineData("AGCWVHF", "A", "70cm", "DL1ABC", "VHFUHF202704-DL1ABC_UHF_A.edi")] [InlineData("YOSHFMARATHON", "1296-SINGLE", "23cm", "YO0XXX", "YO0XXX_4_1296.edi")] [InlineData("HRSZIMSKIKUP", "6H 144", "2", "9A1ABC", "9A1ABC.EDI")]
    [InlineData("OKSUBREG1", "CHECK", "2", "OK1XXX", null)] [InlineData("IAC", "2IT", "2", "IC8TST", null)]
    public void NomeDelFile_DalRegolamento(string id, string section, string band, string call, string? name)
    {
        var d = Def(id);
        Assert.Equal(name, EdiFileName.Of(d, call, EdiSections.Find(d, section), band, U(4, 18, 8)));
    }

    [Fact] public void NomeUgualePerOgniBanda_CartelleDiverse()
    {
        var d = Def("HRSZIMSKIKUP"); var log = new[] { Q(U(2, 6, 15)), Q(U(2, 6, 16), "70cm") };
        var n = EdiFileName.All(new EdiContest(Eng(d, ""), Me, log), "IC8TST", b => "nostro" + b);
        Assert.Equal(Path.Combine("145MHz", "IC8TST.EDI"), n["2"]); Assert.Equal(Path.Combine("435MHz", "IC8TST.EDI"), n["70cm"]);
        var i = EdiFileName.All(new EdiContest(Eng(Def("IAC"), ""), Me, log), "IC8TST", b => "nostro" + b);
        Assert.Equal("nostro2", i["2"]);
    }

    /// <summary>Dove il regolamento vuole un nome, ogni sezione ammessa su una banda deve averlo.</summary>
    [Fact] public void NomeDelFile_CompletoPerOgniSezione()
    {
        foreach (var d in ContestDefinition.LoadFolder(Path.Combine(ContestRoundsTests.Root(), "data", "contests")))
        {
            if (d.Rules?.Submission?.FileName == null) continue;
            foreach (var b in d.Bands) foreach (var c in EdiSections.For(d, b))
                if (c.Id != "CHECK") Assert.True(EdiFileName.Of(d, "IC8TST", c, b, U(4, 18, 8)) is { } n && !n.Contains('{'), $"{d.Id} {c.Id} {b}");
        }
    }

    // ---------------------------------------------------------------- operatori

    [Theory]
    [InlineData("IK8AAA;IK8BBB", "IK8AAA IK8BBB", "", "")] [InlineData("IK8AAA", "IK8AAA IK8BBB", "IK8BBB", "")] [InlineData("IK8AAA, IK8CCC", "IK8AAA", "", "IK8CCC")]
    [InlineData("", "", "", "")] [InlineData("IK8AAA", "", "", "")] [InlineData("", "IC8TST", "", "")] [InlineData("IC8TST IK8AAA", "IK8AAA", "", "")] [InlineData("", "IC8TST IK8AAA", "IC8TST IK8AAA", "")]
    public void Operatori_Confronto(string listed, string worked, string missing, string idle)
    {
        var log = worked.Split(' ').Select((o, i) => { var q = Q(U(5, 1, 14, i)); q.Operator = o.ToLowerInvariant(); return q; }).ToList();
        var r = EdiOperators.Compare(listed, "IC8TST/P", log);
        Assert.Equal(missing, string.Join(" ", r.Missing)); Assert.Equal(idle, string.Join(" ", r.Idle)); Assert.Equal(missing.Length + idle.Length == 0, r.Same);
    }

    [Fact] public void Operatori_PropostaNonCambiaIlFile_LaSceltaSi()
    {
        var me = Me.Copy(); me.Operators = "IK8AAA"; var a = Q(U(5, 1, 14)); a.Operator = "IK8AAA"; var b = Q(U(5, 1, 15), "70cm"); b.Operator = "IK8BBB"; var log = new[] { a, b };
        var ec = new EdiContest(Eng(Def("TROFEOARIVHF"), "02"), me, log) { Section = "02" };
        Assert.Equal("IK8AAA", EdiFile.Parse(ec.Write()["70cm"]).H("MOpe1"));
        var w = Assert.Single(EdiChecker.CheckAll(ec.Write(), log, ec.CheckOptions()), x => x.Rule == "mope" && x.Message.Contains("IK8BBB"));
        Assert.Equal(EdiSeverity.Warning, w.Severity); Assert.Equal("70cm", w.Band);
        ec = new EdiContest(Eng(Def("TROFEOARIVHF"), "02"), me, log) { Section = "02", BandOperators = new Dictionary<string, string> { ["70cm"] = ec.OperatorsOf("70cm").Proposal } };
        Assert.Equal("IK8BBB", EdiFile.Parse(ec.Write()["70cm"]).H("MOpe1")); Assert.Equal("IK8AAA", EdiFile.Parse(ec.Write()["2"]).H("MOpe1"));
        Assert.True(ec.OperatorsOf("70cm").Same);
    }

    /// <summary>Lo stesso oggetto fa i file di un operatore solo (IAC multi-operatore): basta dargli i suoi QSO.</summary>
    [Fact] public void FileDiUnOperatoreSolo()
    {
        var a = Q(U(5, 1, 14)); a.Operator = "IK8AAA"; var b = Q(U(5, 1, 15)); b.Operator = "IK8BBB"; var log = new[] { a, b };
        var e = Eng(Def("TROFEOARIVHF"), "02"); e.Score(log);
        var mine = log.Where(q => q.Operator == "IK8BBB").ToList();
        var ec = new EdiContest(e, Me, mine) { Section = "02", BandOperators = new Dictionary<string, string> { ["2"] = "IK8BBB" } };
        var f = EdiFile.Parse(Assert.Single(ec.Write()).Value);
        Assert.Equal(b.Call, Assert.Single(f.Records).Call); Assert.Equal("IK8BBB", f.H("MOpe1")); Assert.Equal(b.Points.ToString(), f.H("CToSc"));
        Assert.DoesNotContain(EdiChecker.CheckAll(ec.Write(), mine, ec.CheckOptions()), x => x.Severity == EdiSeverity.Error);
    }

    /// <summary>Un QSO da completare vale 0 ma il collegamento c'è stato: le ore partono da lì, e il conto è lo stesso a ogni ricalcolo.</summary>
    [Fact] public void OreDaUnQsoDaCompletare()
    {
        var e = new ScoringEngine(Def("MARCONIVHF"), new StationInfo { Call = "IK8ABC", Locator = "JN70FQ" }, null) { Hours = CountedHours.For(Def("MARCONIVHF"), "59") };
        Qso Cw(int id, string call, int h, int m, string loc) => new() { Id = id, Call = call, Band = "2", Mode = Mode.CW, TimeUtc = new DateTime(2027, 11, 6, h, m, 0, DateTimeKind.Utc), SentRst = "599", RcvdRst = "599", RcvdExch = new[] { "599", "001", loc } };
        var log = new List<Qso> { Cw(1, "IK4ABC", 14, 0, "JN54"), Cw(2, "I2ABC", 19, 59, "JN45AA"), Cw(3, "IK1AAA", 20, 1, "JN44AA") };
        e.Score(log);
        Assert.Equal(new[] { false, true, false }, log.Select(q => q.Points > 0)); Assert.Equal(3, e.Late(log).Single().Id);
    }

    // ---------------------------------------------------------------- importazione

    static string File2(IReadOnlyList<Qso> log, string id = "TROFEOARIVHF", StationInfo? me = null) => new EdiContest(Eng(Def(id), "01"), me ?? Me, log) { Section = "01" }.Write()["2"];

    [Fact] public void Importa_SoloQuelliCheMancano()
    {
        var d = Def("TROFEOARIVHF"); var x = Q(U(5, 1, 17)); x.XQso = true;
        var theirs = new[] { Q(U(5, 1, 14), call: "IK4ABC"), Q(U(5, 1, 15), call: "DL1ABC", loc: "JO40AA"), Q(U(5, 1, 16), call: "F1ABC", loc: "JN18AA"), x };
        var text = File2(theirs);
        Assert.True(EdiImport.IsEdi("\uFEFF" + text)); Assert.False(EdiImport.IsEdi("START-OF-LOG: 3.0"));
        // stessa stazione 7 minuti dopo: è lo stesso QSO; su un'altra banda o due ore dopo no
        var log = new[] { Q(U(5, 1, 14, 7), call: "IK4ABC"), Q(U(5, 1, 15), "70cm", "DL1ABC"), Q(U(5, 1, 18), call: "F1ABC") };
        var r = EdiImport.Prepare(Eng(d, "01"), Me, log, text);
        Assert.Empty(r.Warnings); Assert.Equal((1, 1), (r.Present, r.Errors)); Assert.Equal(new[] { "DL1ABC", "F1ABC" }, r.New.Select(q => q.Call));
        var n = r.New[0];
        Assert.Equal(theirs[1].TimeUtc, n.TimeUtc); Assert.Equal(new[] { "59", "001", "JO40AA" }, n.RcvdExch); Assert.Equal($"59 {n.SentNr:000} JN70CN", n.SentExch); Assert.Equal(theirs[1].SentNr, n.SentNr);
        // stessi punti di chi l'ha fatto
        var e = Eng(d, "01"); e.Score(theirs); Eng(d, "01").Score(r.New);
        Assert.Equal(theirs[1].Points, n.Points);
        // rifatto sul log unito: niente di nuovo
        Assert.Empty(EdiImport.NotNear(Def("ROMAGNAVHF"), log.Concat(r.New).ToList(), r.New));
    }

    [Fact] public void Importa_AvvisaSeEUnAltroLog()
    {
        var mine = new[] { Q(U(5, 1, 14)) }; var other = Me.Copy(); other.Call = "IK8XYZ"; other.Locator = "JN71AA";
        string W(string text, string id = "TROFEOARIVHF") => string.Join("\n", EdiImport.Prepare(Eng(Def(id), ""), Me, mine, text).Warnings);
        var w = W(File2(new[] { Q(U(5, 1, 15)) }, me: other));
        Assert.Contains("IK8XYZ", w); Assert.Contains("JN71AA", w); Assert.DoesNotContain("contest «", w);
        Assert.Contains("è del contest «", W(File2(new[] { Q(U(5, 1, 15)) }, "LOMBARDIA")));
        Assert.Contains("fuori dall'orario", W(File2(new[] { Q(U(5, 1, 15)), Q(U(5, 2, 15)) })));
        Assert.Contains("non si fa su", W(File2(new[] { Q(U(5, 1, 15)) }), "TROFEOARI50"));
        Assert.Contains("nessun QSO", W("[REG1TEST;1]\r\nPCall=IC8TST\r\n[QSORecords;0]\r\n"));
    }

    [Fact] public void Importa_SiAnnullaTuttaInsieme()
    {
        var dir = Directory.CreateTempSubdirectory().FullName;
        try
        {
            var path = Path.Combine(dir, "log.yalog");
            var s = new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, path);
            s.Add(Q(U(5, 1, 14))); s.AddRange(new[] { Q(U(5, 1, 15)), Q(U(5, 1, 16)) });
            Assert.Equal(3, s.Log.Count);
            Assert.True(s.Undo());
            Assert.Single(s.Log); Assert.Equal(2, s.UndoneMany.Count); Assert.Null(s.Undone); Assert.Equal("importazione di 2 QSO", s.LastUndo);
            Assert.Single(new ContestSession(Def("TROFEOARIVHF"), Me.Copy(), null, path).Log);   // anche sul disco
            Assert.True(s.Undo()); Assert.Empty(s.Log); Assert.Empty(s.UndoneMany);
        }
        finally { Directory.Delete(dir, true); }
    }
}
