// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>File EDI ricavati dal regolamento: «Non contare» come ERROR, sezione, potenza, date e punteggio di ogni banda, controllo che segue le regole del contest.</summary>
public class EdiContestTests
{
    static DateTime U(int y, int m, int d, int h, int min = 0) => new(y, m, d, h, min, 0, DateTimeKind.Utc);
    static StationInfo Me(double watt = 100) => new() { Call = "IC8TST", Locator = "JN70CN", Name = "Prova", Email = "ic8tst@example.org", PowerW = watt, Antenna = "9 el" };

    /// <summary>Log fatto col motore: (banda, nominativo, orario, campi ricevuti dopo il rapporto).</summary>
    static (EdiContest Edi, List<Qso> Log) Make(string id, string section, StationInfo? me, params (string Band, string Call, DateTime T, string Rcvd)[] rows)
    {
        var e = new ScoringEngine(ContestRoundsTests.Def(id), me ?? Me(), null); var log = new List<Qso>(); var nr = new Dictionary<string, int>();
        foreach (var r in rows)
        {
            int n = nr[r.Band] = nr.GetValueOrDefault(r.Band) + 1;
            log.Add(new Qso { Id = log.Count + 1, TimeUtc = r.T, Band = r.Band, Mode = Mode.SSB, Call = r.Call, SentRst = "59", SentNr = n, SentExch = e.SentExchange(n, Mode.SSB), RcvdRst = "59", RcvdExch = ("59 " + r.Rcvd).Split(' ') });
        }
        e.Score(log);
        return (new EdiContest(e, me ?? Me(), log) { Section = section, Category = (section + " SINGLE-OP ALL LOW").Trim() }, log);
    }
    static EdiContest With(EdiContest e, List<Qso> log, StationInfo? me = null, string? section = null, Dictionary<string, string>? bands = null, Dictionary<string, BandStation>? st = null) =>
        new(new ScoringEngine(e.Def, me ?? Me(), null), me ?? Me(), log) { Section = section ?? e.Section, Category = e.Category, BandSections = bands ?? new(), Stations = st ?? new() };
    static List<EdiFinding> Check(EdiContest e, List<Qso> log) => EdiChecker.CheckAll(e.Write(), log, e.CheckOptions());
    static EdiFile File(EdiContest e, string band) => EdiFile.Parse(e.Write()[band]);

    static (EdiContest Edi, List<Qso> Log) Romagna() => Make("ROMAGNAVHF", "144F", null,
        ("2", "IK4ABC", U(2027, 1, 3, 9, 5), "001 JN54AA"), ("2", "I0XYZ", U(2027, 1, 3, 10), "034 JN61HU"), ("2", "IK1AAA", U(2027, 1, 3, 13, 59), "120 JN45AA"),
        ("70cm", "IK4ABC", U(2027, 2, 6, 9, 5), "001 JN54AA"));

    // ---------------------------------------------------------------- E1

    [Fact] public void NonContare_EsceComeError()
    {
        var (e, log) = Romagna();
        log[1].XQso = true; e = With(e, log); new ScoringEngine(e.Def, Me(), null).Score(log);
        var row = e.Write()["2"].Split("\r\n").Single(l => l.Contains("ERROR"));
        Assert.Equal("270103;1000;ERROR;;;002;;;;;0;;;;", row);
        var f = Check(e, log);
        var x = f.Single(y => y.Rule == "xqso");
        Assert.Equal((EdiSeverity.Info, 2L), (x.Severity, x.QsoId!.Value));
        Assert.DoesNotContain(f, y => y.Rule is "error" or "sentnr" or "claimed");   // la sequenza dei numeri è intera
        var s = EdiChecker.Summarize("2", e.Write()["2"], f);
        Assert.Equal((2, 1), (s.Qsos, s.ErrorRows));
        Assert.Contains("Righe ERROR (0 punti, restano ora e numero inviato): 1, di cui 1 segnate «Non contare» da te.", EdiChecker.Report("t", "c", e.Write(), new Dictionary<string, string>(), f));
        Assert.Contains("X-QSO:", CabrilloWriter.Write(Me(), new CabrilloOptions { Contest = "X" }, log));   // nel Cabrillo resta X-QSO
    }

    [Fact] public void RigaError_RilettaNonConta()
    {
        var (e, log) = Romagna(); log[1].XQso = true;
        var l = LogFolder.FromEdi(e.Write()["2"]);
        Assert.Empty(l.Errors);
        var bad = l.Qsos.Single(q => q.Call == "ERROR");
        Assert.True(bad.XQso); Assert.Equal(2, bad.SentNr); Assert.Equal(log[1].TimeUtc, bad.TimeUtc);
        // I0XYZ ha mandato il suo log: nel mio la riga ERROR non è un suo QSO e non è un errore mio
        var other = new StationLog { Call = "I0XYZ", Me = new StationInfo { Call = "I0XYZ", Locator = "JN61HU" }, Qsos = new() { new Qso { Id = 1, TimeUtc = log[1].TimeUtc, Band = "2", Mode = Mode.SSB, Call = "IC8TST", RcvdExch = new[] { "59", "002", "JN70CN" } } } };
        var res = CrossCheck.Run(e.Def, null, new[] { l, other });
        var mine = res.Single(r => r.Log == l);
        Assert.Equal(QsoVerdict.Unverified, mine.Qsos.Single(c => c.Qso == bad).Verdict);
        Assert.Equal(log.Where(q => q.Band == "2" && q.Counts).Sum(q => q.Points), mine.FinalScore);
    }

    [Fact] public void ModoMisto_Riletto()
    {
        var text = "[REG1TEST;1]\r\nPCall=IC8TST\r\nPWWLo=JN70CN\r\nPBand=145 MHz\r\n[Remarks]\r\n[QSORecords;2]\r\n270103;0905;IK4ABC;3;59;001;599;001;;JN54AA;500;;;;\r\n270103;0906;IK4ABD;4;599;002;59;001;;JN54AA;500;;;;\r\n";
        Assert.Equal(new[] { Mode.SSB, Mode.CW }, LogFolder.FromEdi(text).Qsos.Select(q => q.Mode));   // vale il modo trasmesso
    }

    // ---------------------------------------------------------------- tornate, date, sezione

    [Fact] public void Romagna_SenzaErroriFalsi_SezioneEDateDiOgniBanda()
    {
        var (e, log) = Romagna();
        Assert.Equal(("20270103;20270103", "144F"), (File(e, "2").H("TDate"), File(e, "2").H("PSect")));
        Assert.Equal(("20270206;20270206", "432F"), (File(e, "70cm").H("TDate"), File(e, "70cm").H("PSect")));
        var f = Check(e, log);
        Assert.DoesNotContain(f, x => x.Severity == EdiSeverity.Error);
        Assert.Contains(f, x => x.Band == "70cm" && x.Rule == "psect" && x.Severity == EdiSeverity.Info);   // proposta, si può cambiare
    }

    [Fact] public void QsoDopoLaFine_Segnalato()
    {
        var (e, log) = Make("ROMAGNAVHF", "144F", null, ("2", "IK4ABC", U(2027, 1, 3, 13, 59), "001 JN54AA"), ("2", "I0XYZ", U(2027, 1, 3, 14, 4), "034 JN61HU"));
        var x = Check(e, log).Single(y => y.Rule == "period");
        Assert.Equal(("I0XYZ", EdiSeverity.Error), (x.Call, x.Severity));
        Assert.Contains("09:00–03/01 14:00", x.Message);
        // tutti dopo la fine: l'orario è sempre quello della tornata appena chiusa
        var (e2, log2) = Make("ROMAGNAVHF", "144F", null, ("2", "I0XYZ", U(2027, 1, 3, 14, 4), "034 JN61HU"));
        Assert.Contains(Check(e2, log2), y => y.Rule == "period");
        // IARU: l'orario è scritto nel regolamento (14-14)
        var (e3, log3) = Make("IARUR1VHF", "SO", null, ("2", "IK4ABC", U(2027, 9, 4, 14, 5), "001 JN54AA"), ("2", "I0XYZ", U(2027, 9, 5, 14, 2), "034 JN61HU"));
        Assert.Contains(Check(e3, log3), y => y.Rule == "period" && y.Call == "I0XYZ");
    }

    [Theory]
    [InlineData("TROFEOARIVHF", "01", "70cm", "03")]
    [InlineData("TROFEOARIVHF", "01", "23cm", "05")]
    [InlineData("TROFEOARIVHF", "59", "70cm", "60")]
    [InlineData("ROMAGNAVHF", "144P", "3cm", "10GP")]
    [InlineData("ROMAGNAVHF", "432F", "2", "144F")]
    [InlineData("SEZVUSHF", "1B", "6cm", "3B")]
    [InlineData("IAC", "2IT", "70cm", "3IT")]
    [InlineData("IAC", "2EC", "3cm", "5EC")]
    [InlineData("VECCHIACCHI", "1SWL", "23cm", "3SWL")]
    [InlineData("IARUR1VHF", "SO", "3cm", "SO")]
    public void SezioneCorrispondente(string id, string chosen, string band, string want)
    {
        var d = ContestRoundsTests.Def(id);
        Assert.Equal(want, EdiSections.Suggest(d, EdiSections.Find(d, chosen)!, band)?.Id);
    }

    [Fact] public void SezioneSceltaPerBanda_Vince_E_SeDiAltraBandaErrore()
    {
        var (e, log) = Romagna();
        Assert.Equal("432P", File(With(e, log, bands: new() { ["70cm"] = "432P" }), "70cm").H("PSect"));
        Assert.Contains(Check(With(e, log, bands: new() { ["70cm"] = "144F" }), log), x => x.Rule == "psect" && x.Severity == EdiSeverity.Error && x.Band == "70cm");
        // senza sezione del contest bastano quelle di tutte le bande
        Assert.Contains(Check(With(e, log, section: ""), log), x => x.Rule == "psect" && x.Severity == EdiSeverity.Error);
        Assert.DoesNotContain(Check(With(e, log, section: "", bands: new() { ["2"] = "144F", ["70cm"] = "432F" }), log), x => x.Rule == "psect");
    }

    [Fact] public void Iac_SezioneDiOgniBandaShf()
    {
        var (e, log) = Make("IAC", "5IT", null, ("13cm", "IK8ABC", U(2027, 1, 26, 19), "JN70GR"), ("3cm", "IK8ABC", U(2027, 1, 26, 20), "JN70GR"));
        Assert.Equal(("51IT", "53IT"), (File(e, "13cm").H("PSect"), File(e, "3cm").H("PSect")));
        Assert.DoesNotContain(Check(e, log), x => x.Severity == EdiSeverity.Error);
    }

    [Fact] public void Trofeo_NomeDellaGara_NelFile()
    {
        var (e, _) = Make("TROFEOARIVHF", "01", null, ("2", "IK4ABC", U(2027, 5, 1, 15), "001 JN54AA"));
        Assert.EndsWith(" - Contest Lario", File(e, "2").H("TName"));
        Assert.Equal("20270501;20270502", File(e, "2").H("TDate"));
    }

    // ---------------------------------------------------------------- regole del contest nel controllo

    [Fact] public void Iac_SenzaProgressivo_ConBonus_NessunErrore()
    {
        var (e, log) = Make("IAC", "2IT", null, ("2", "IK8ABC", U(2027, 1, 5, 19), "JN70GR"), ("2", "I0XYZ", U(2027, 1, 5, 20), "JN61HU"));
        Assert.True(log[0].Points > 1000);   // 1000 punti di bonus per JN70
        Assert.DoesNotContain(Check(e, log), x => x.Severity != EdiSeverity.Info);
    }

    [Fact] public void Mqc_StessaStazioneInAltroModo_NonEDoppio()
    {
        var (e, log) = Make("MQC144", "QRO", null, ("2", "IK8ABC", U(2027, 6, 6, 8), "001 JN70GR QRO"), ("2", "IK8ABC", U(2027, 6, 6, 9), "002 JN70GR QRO"));
        log[1].Mode = Mode.CW; log[1].SentRst = log[1].RcvdRst = log[1].RcvdExch[0] = "599";
        new ScoringEngine(e.Def, Me(), null).Score(log); e = With(e, log);
        Assert.DoesNotContain(Check(e, log), x => x.Rule is "dupe" or "points");
        Assert.Equal("QRO", File(e, "2").H("PExch"));
        log[1].Mode = Mode.SSB; log[1].IsDupe = false;
        Assert.Contains(Check(e, log), x => x.Rule == "dupe");
    }

    [Fact] public void RapportiDigitali_E_SuffissiDiPropagazione()
    {
        List<EdiFinding> F(Mode m, string tx, string rx)
        {
            var (e, log) = Make("IAC", "1IT", null, ("6", "IK8ABC", U(2027, 1, 14, 19), "JN70GR"));
            log[0].Mode = m; log[0].SentRst = tx; log[0].RcvdRst = rx; log[0].RcvdExch[0] = rx.ToUpperInvariant();
            return Check(e, log).Where(x => x.Rule is "rst" or "mode").ToList();
        }
        Assert.Empty(F(Mode.MSK144, "-07", "+03")); Assert.Empty(F(Mode.RTTY, "599", "599")); Assert.Empty(F(Mode.FT8, "59", "57"));
        Assert.Empty(F(Mode.SSB, "59s", "57S")); Assert.Empty(F(Mode.FM, "59s", "59s")); Assert.Empty(F(Mode.SSB, "58a", "59")); Assert.Empty(F(Mode.CW, "57A", "55A")); Assert.Empty(F(Mode.SSB, "59m", "59m"));
        Assert.NotEmpty(F(Mode.SSB, "-07", "59")); Assert.NotEmpty(F(Mode.FM, "599", "59"));
    }

    [Theory] [InlineData(Mode.SSB, "1")] [InlineData(Mode.FM, "6")] [InlineData(Mode.CW, "2")] public void SuffissoS_ScrittoComE_CodiceDelModoVero(Mode m, string code)
    {
        var (e, log) = Make("IARUR1VHF", "SO", null, ("3cm", "IK8ABC", U(2027, 10, 2, 19), "001 JN70GR"));
        log[0].Mode = m; log[0].SentRst = log[0].RcvdRst = "59s"; log[0].RcvdExch[0] = "59S";
        Assert.Contains($";IK8ABC;{code};59s;001;59s;001;;JN70GR;", e.Write()["3cm"]);
    }

    [Fact] public void Locatore4_SoloA50MHz_E_DaFuoriRegione1()
    {
        var cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
        var v = new ScoringEngine(ContestRoundsTests.Def("IARUR1VHF"), Me(), cty);
        Assert.True(v.AllowsLocator4("6", "W1AW")); Assert.False(v.AllowsLocator4("6", "DL1ABC")); Assert.False(v.AllowsLocator4("6", "CN8AB"));
        Assert.False(v.AllowsLocator4("4", "W1AW")); Assert.False(v.AllowsLocator4("2", "W1AW"));
        var (e, log) = Make("IARUR1VHF", "SO", null, ("2", "IK4ABC", U(2027, 9, 4, 15), "001 JN54"));
        Assert.Contains(Check(e, log), x => x.Rule == "wwl" && x.Severity == EdiSeverity.Error);
    }
    static string Root() { var d = AppContext.BaseDirectory; while (!System.IO.File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    // ---------------------------------------------------------------- punteggio dichiarato

    [Fact] public void Punteggio_ConMoltiplicatori_E_Bonus()
    {
        // Sezioni ARI, una banda: punti × sezioni
        var (e, log) = Make("SEZVUSHF", "1A", null, ("2", "IK4ABC", U(2027, 3, 21, 9, 5), "001 JN54AA A01"), ("2", "I0XYZ", U(2027, 3, 21, 10), "034 JN61HU B02"));
        long pts = log.Sum(q => q.Points); var f = File(e, "2");
        Assert.Equal((pts.ToString(), (pts * 2).ToString()), (f.H("CQSOP"), f.H("CToSc")));
        Assert.DoesNotContain(Check(e, log), x => x.Rule == "claimed");
        // categoria 3A su più bande: il regolamento non dice come dividere il punteggio fra i file, resta la somma dei punti e una nota
        var (s, slog) = Make("SEZVUSHF", "3A", null, ("23cm", "IK4ABC", U(2027, 4, 11, 9), "001 JN54AA A01"), ("3cm", "IK4ABC", U(2027, 4, 11, 10), "001 JN54AA A01"));
        Assert.Equal(File(s, "23cm").H("CQSOP"), File(s, "23cm").H("CToSc"));
        Assert.Contains(Check(s, slog), x => x.Rule == "claimed" && x.Severity == EdiSeverity.Info);
        // senza moltiplicatori resta la somma dei chilometri
        var (r, _) = Romagna();
        Assert.Equal(File(r, "2").H("CQSOP"), File(r, "2").H("CToSc"));
    }

    /// <summary>In ogni contest EDI il file scritto col suo regolamento non contraddice il controllo.</summary>
    [Fact] public void OgniContestEdi_FileCoerente()
    {
        var bad = new List<string>(); int n = 0;
        foreach (var path in Directory.GetFiles(Path.Combine(Root(), "data", "contests"), "*.json"))
        {
            var d = ContestDefinition.FromJson(System.IO.File.ReadAllText(path));
            if (!string.Equals(d.LogFormat, "edi", StringComparison.OrdinalIgnoreCase) || d.Bands.Count == 0) continue;
            n++;
            var e = new ScoringEngine(d, Me(), null); var log = new List<Qso>();
            var mode = d.AllowsMode(Mode.SSB) ? Mode.SSB : d.AllowsMode(Mode.CW) ? Mode.CW : Mode.FT8;
            foreach (var b in d.Bands)
                for (int k = 1; k <= 2; k++)
                {
                    var call = k == 1 ? "IK4ABC" : "DL1ABC"; var rst = mode == Mode.CW ? "599" : "59"; var loc = k == 1 ? "JN54AA" : "JO40AA";
                    log.Add(new Qso { Id = log.Count + 1, TimeUtc = U(2027, 6, 5, 15, k), Band = b, Mode = mode, Call = call, SentRst = rst, SentNr = k, RcvdRst = rst,
                        RcvdExch = e.FieldsFor(call, Array.Empty<string>()).Select(x => x.Kind switch { "rst" => rst, "serial" => "00" + k, "locator" => loc, "locator4" => loc[..4], _ => "" }).ToArray() });
                }
            e.Score(log);
            var ec = new EdiContest(e, Me(), log) { Section = d.Rules?.Categories.FirstOrDefault()?.Id ?? "", Category = d.Rules?.Categories.FirstOrDefault()?.Id ?? "" };
            foreach (var x in EdiChecker.CheckAll(ec.Write(), log, ec.CheckOptions()))
                if (x.Severity != EdiSeverity.Info && x.Rule is "claimed" or "points" or "format" or "tdate" or "dupe" or "sentnr" or "rst" or "mode") bad.Add(d.Id + " " + x);
        }
        Assert.True(n > 100, n.ToString());
        Assert.True(bad.Count == 0, string.Join("\n", bad.Take(25)));
    }

    // ---------------------------------------------------------------- stazione per banda

    [Fact] public void StazionePerBanda_NelFile_E_NelControllo()
    {
        var st = new Dictionary<string, BandStation> { ["70cm"] = new() { PowerW = 2.5, Antenna = "21 el", HeightM = 12, Radio = "IC-9700" } };
        var (e0, log) = Romagna(); var e = With(e0, log, st: st);
        var u = File(e, "70cm"); var v = File(e, "2");
        Assert.Equal(("2.5", "21 el", "12;", "IC-9700"), (u.H("SPowe"), u.H("SAnte"), u.H("SAntH"), u.H("STXEq")));
        Assert.Equal(("100", "9 el", ""), (v.H("SPowe"), v.H("SAnte"), v.H("STXEq")));   // riga assente: valori unici
        var f = Check(e, log).Where(x => x.Rule == "station").ToList();
        Assert.Equal("2", f.Single().Band);
        // una banda sola: la tabella non serve
        Assert.DoesNotContain(Check(With(e0, log.Where(q => q.Band == "2").ToList()), log.Where(q => q.Band == "2").ToList()), x => x.Rule == "station");
    }

    [Fact] public void Potenza_ConfrontataConLaSezioneDellaBanda()
    {
        var (e, log) = Make("IARUR1VHF", "SO-LP", Me(100), ("2", "IK4ABC", U(2027, 9, 4, 15), "001 JN54AA"), ("70cm", "IK4ABC", U(2027, 10, 2, 15), "001 JN54AA"));
        Assert.DoesNotContain(Check(e, log), x => x.Rule == "power");
        var x = Check(With(e, log, st: new() { ["2"] = new() { PowerW = 300 }, ["70cm"] = new() { PowerW = 50 } }), log).Single(y => y.Rule == "power");
        Assert.Equal(("2", EdiSeverity.Error), (x.Band, x.Severity));
    }

    [Fact] public void BandStation_RigaVuotaNonVale()
    {
        Assert.Null(BandStation.Of(new Dictionary<string, BandStation> { ["2"] = new() }, "2"));
        Assert.Null(BandStation.Of(null, "2"));
        Assert.Equal(50, BandStation.Of(new Dictionary<string, BandStation> { ["70CM"] = new() { PowerW = 50 } }, "70cm")!.PowerW);
    }

    // ---------------------------------------------------------------- QSO a 0 punti

    /// <summary>Dopo la fine, con 4 caratteri o senza locatore: nel file con 0 punti, fuori dai totali, segnalati. Rifare la stazione non è un doppio.</summary>
    [Fact] public void ZeroPunti_NelFile_FuoriDaiTotali()
    {
        var (e0, log) = Make("ROMAGNAVHF", "144F", null, ("2", "IK4ABC", U(2027, 1, 3, 10), "001 JN54AA"), ("2", "I2ABC", U(2027, 1, 3, 10, 5), "002 JN45"), ("2", "I2ABC", U(2027, 1, 3, 10, 9), "003 JN45AA"),
            ("2", "IK1AAA", U(2027, 1, 3, 11), "004"), ("2", "IZ9XYZ", U(2027, 1, 3, 14, 4), "005 JM68AA"), ("2", "IK4ABC", U(2027, 1, 3, 14, 5), "006 JN54AA"));
        log[3].RcvdExch = new[] { "59", "004", "" }; log[0].LocUnconfirmed = true;
        var eng = new ScoringEngine(e0.Def, Me(), null) { End = ContestEnd.For(e0.Def, "") }; eng.Score(log);
        var e = new EdiContest(eng, Me(), log) { Section = e0.Section, Category = e0.Category };
        Assert.Equal(new[] { true, false, true, false, false, false }, log.Select(q => q.Points > 0));
        var text = e.Write()["2"]; var f = EdiFile.Parse(text);
        Assert.Equal(6, f.Records.Count); Assert.All(new[] { 1, 3, 4, 5 }, i => Assert.Equal("0", f.Records[i].Points));
        Assert.DoesNotContain(f.Records, r => r.IsDupe);
        Assert.Equal(("2;1", "2;0;1", (log[0].Points + log[2].Points).ToString()), (f.H("CQSOs"), f.H("CWWLs"), f.H("CQSOP")));
        Assert.DoesNotContain("IZ9XYZ", f.H("CODXC"));
        Assert.DoesNotContain("conferm", text, StringComparison.OrdinalIgnoreCase);
        var c = Check(e, log);
        Assert.DoesNotContain(c, x => x.Rule is "claimed" or "odx" or "dupe" or "points");
        Assert.Equal(new long?[] { 2, 4 }, c.Where(x => x.Rule == "wwl").Select(x => x.QsoId)); Assert.Equal(new long?[] { 5, 6 }, c.Where(x => x.Rule == "period").Select(x => x.QsoId));
        Assert.All(c.Where(x => x.Rule is "wwl" or "period"), x => Assert.Contains("0 punti", x.Message));
    }

    /// <summary>VHF a settembre e UHF a ottobre nello stesso log: ogni banda ha il suo periodo.</summary>
    [Fact] public void Iaru_DueEdizioniNelloStessoLog()
    {
        var (e, log) = Make("IARUR1VHF", "SO", null, ("2", "IK4ABC", U(2027, 9, 4, 15), "001 JN54AA"), ("2", "I2ABC", U(2027, 9, 4, 16), "002 JN45AA"), ("70cm", "IK4ABC", U(2027, 10, 2, 15), "001 JN54AA"));
        Assert.Equal((U(2027, 9, 4, 14), U(2027, 10, 2, 14)), (e.PeriodOf("2")!.Value.Start, e.PeriodOf("70cm")!.Value.Start));
        Assert.DoesNotContain(Check(e, log), x => x.Rule == "period");
    }

    [Fact] public void RapportoConLetteraACaso_Errore()
    {
        var (_, log) = Romagna(); log[0].SentRst = "59X"; var e = With(Romagna().Edi, log);
        Assert.Contains(Check(e, log), x => x.Rule == "rst" && x.QsoId == 1);
    }

    // ---------------------------------------------------------------- operatori, lettere

    [Fact] public void Operatori_SenzaVuoti_E_RigheDi75()
    {
        string W(string ops) { var m = Me(); m.Operators = ops; return EdiWriter.Write(m, new EdiOptions { TName = "UHF/µW – prova" }, "2", Array.Empty<Qso>()); }
        Assert.Contains("MOpe1=IK8ABC;I0XYZ\r\n", W("IK8ABC,  I0XYZ;"));
        var many = W(string.Join(" ", Enumerable.Range(0, 25).Select(i => $"IK{i % 10}A{(char)('A' + i)}C")));
        Assert.All(many.Split("\r\n"), l => Assert.True(l.Length <= 75, l));
        Assert.Equal(25, System.Text.RegularExpressions.Regex.Matches(many, "IK[0-9]A[A-Z]C").Count);
        Assert.DoesNotContain(";;", string.Join("\n", many.Split("\r\n").Where(l => l.StartsWith("MOpe"))));
        Assert.Contains("TName=UHF/uW - prova\r\n", many);
    }
}
