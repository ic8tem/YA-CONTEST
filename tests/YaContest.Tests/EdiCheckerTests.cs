// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>Controllo dei file EDI prima dell'invio: log pulito senza errori, poi ogni regola fatta scattare da un QSO costruito apposta.</summary>
public class EdiCheckerTests
{
    const string My = "JN70FQ";

    static StationInfo Me() => new()
    {
        Call = "IC8TST", Locator = My, Name = "Prova Prova", Email = "ic8tst@example.org", Club = "ARI", Operators = "IC8TST", PowerW = 100,
    };

    static readonly DateTime T0 = new(2026, 9, 5, 14, 5, 0, DateTimeKind.Utc);

    static Qso Q(long id, int min, string band, double khz, string call, string loc, int sentNr, string rcvdNr, Mode mode = Mode.SSB)
    {
        string rst = mode == Mode.CW ? "599" : "59";
        return new Qso
        {
            Id = id, TimeUtc = T0.AddMinutes(min), Band = band, FreqKHz = khz, Mode = mode, Call = call,
            SentRst = rst, SentNr = sentNr, SentExch = $"{rst} {sentNr:000} {My}", RcvdRst = rst, RcvdExch = new[] { rst, rcvdNr, loc },
            Points = Locator.IaruKm(My, loc), DistanceKm = Locator.IaruKm(My, loc), Country = "I",
        };
    }

    static List<Qso> GoodLog() => new()
    {
        Q(1, 0, "2", 144300, "IK8ABC", "JN70GR", 1, "011"),
        Q(2, 7, "2", 144290, "I0XYZ", "JN61HU", 2, "034"),
        Q(3, 20, "2", 144050, "9A2AA", "JN85OR", 3, "120", Mode.CW),
        Q(4, 30, "70cm", 432200, "IK8ABC", "JN70GR", 1, "004"),
        Q(5, 41, "70cm", 432210, "IZ7QQQ", "JN80AA", 2, "017"),
    };

    static EdiOptions Opt() => new()
    {
        TName = "Contest di prova", StartDate = T0.Date, EndDate = T0.Date.AddDays(1), PSect = "SO", RName = "Prova Prova", RCall = "IC8TST",
    };

    static readonly Dictionary<string, string> Db = new(StringComparer.OrdinalIgnoreCase)
    {
        ["IK8ABC"] = "JN70GR", ["I0XYZ"] = "JN61HU", ["9A2AA"] = "JN85OR", ["IZ7QQQ"] = "JN80AA",
    };

    static EdiCheckOptions CheckOpt() => new()
    {
        KnownLocator = c => Db.TryGetValue(c, out var l) ? l : null,
        PeriodStartUtc = T0.AddMinutes(-5), PeriodEndUtc = T0.AddHours(24),
        AllowedSections = new[] { "SO", "MO" },
        ExpectedPoints = (band, a, b) => Locator.IaruKm(a, b),
    };

    static List<EdiFinding> Run(List<Qso> log, EdiOptions? eo = null, EdiCheckOptions? co = null, StationInfo? me = null)
    {
        var files = EdiWriter.WriteAll(me ?? Me(), eo ?? Opt(), log);
        return EdiChecker.CheckAll(files, log, co ?? CheckOpt());
    }

    static EdiFinding Has(List<EdiFinding> f, string rule, EdiSeverity sev, string? call = null)
    {
        var x = f.FirstOrDefault(y => y.Rule == rule && y.Severity == sev && (call == null || y.Call == call));
        Assert.True(x != null, $"atteso {sev} «{rule}» {call}; trovati:\n" + string.Join("\n", f));
        return x!;
    }

    [Fact]
    public void GoodLog_NoErrorsNoWarnings()
    {
        var f = Run(GoodLog());
        Assert.True(f.All(x => x.Severity == EdiSeverity.Info), string.Join("\n", f));
    }

    [Fact]
    public void Summary_And_Report()
    {
        var log = GoodLog();
        var files = EdiWriter.WriteAll(Me(), Opt(), log);
        var f = EdiChecker.CheckAll(files, log, CheckOpt());
        var s = EdiChecker.Summarize("2", files["2"], f);
        Assert.Equal(3, s.Qsos);
        Assert.Equal("145 MHz", s.PBand);
        Assert.Equal("9A2AA", s.OdxCall);
        Assert.Equal("SO", s.Section);
        Assert.Equal(0, s.Errors);
        var rep = EdiChecker.Report("Prova", "SO", files, new Dictionary<string, string> { ["2"] = "IC8TST_2.edi" }, f);
        Assert.Contains("IC8TST_2.edi", rep);
        Assert.Contains("Nessun problema", rep);
    }

    [Fact]
    public void Locator_InvalidMissingShort()
    {
        var log = GoodLog();
        log[0].RcvdExch = new[] { "59", "011" };           // manca
        log[1].RcvdExch = new[] { "59", "034", "JN61" };   // 4 caratteri su 144
        var f = Run(log);
        Has(f, "wwl", EdiSeverity.Error, "IK8ABC");
        Has(f, "wwl", EdiSeverity.Error, "I0XYZ");
        // locatore impossibile scritto a mano nell'EDI (Z non esiste nel primo campo)
        var files = EdiWriter.WriteAll(Me(), Opt(), GoodLog());
        var t = files["2"].Replace(";JN70GR;", ";ZZ70GR;");
        Has(EdiChecker.Check("2", t), "wwl", EdiSeverity.Error, "IK8ABC");
    }

    [Fact]
    public void Locator_DifferentFromDatabase_ShowsBoth()
    {
        var log = GoodLog();
        log[2].RcvdExch = new[] { "599", "120", "JN86OR" };
        log[2].Points = Locator.IaruKm(My, "JN86OR");
        var x = Has(Run(log), "wwl-known", EdiSeverity.Warning, "9A2AA");
        Assert.Contains("JN86OR", x.Message);
        Assert.Contains("JN85OR", x.Message);
        Assert.Equal(3, x.QsoId);
    }

    [Fact]
    public void Locator_DifferentBetweenBands()
    {
        var log = GoodLog();
        log[3].RcvdExch = new[] { "59", "004", "JN70HR" };
        log[3].Points = Locator.IaruKm(My, "JN70HR");
        Has(Run(log), "wwl-bands", EdiSeverity.Warning, "IK8ABC");
    }

    [Fact]
    public void Locator_SameAsMine()
    {
        var log = GoodLog();
        log[1].RcvdExch = new[] { "59", "034", My }; log[1].Points = 1;
        Has(Run(log, co: new EdiCheckOptions()), "wwl-own", EdiSeverity.Warning, "I0XYZ");
    }

    [Fact]
    public void Frequency_OutOfBand()
    {
        var log = GoodLog();
        log[1].FreqKHz = 432290;   // registrato sui 2 m ma la frequenza è dei 70 cm
        log[2].FreqKHz = 150000;   // fuori da ogni banda
        var f = Run(log);
        Has(f, "freq", EdiSeverity.Error, "I0XYZ");
        Has(f, "freq", EdiSeverity.Error, "9A2AA");
    }

    [Fact]
    public void Dupe_NotMarked_And_Marked()
    {
        var log = GoodLog();
        log.Add(Q(6, 50, "2", 144300, "IK8ABC", "JN70GR", 4, "060"));
        Has(Run(log), "dupe", EdiSeverity.Error, "IK8ABC");
        log[^1].IsDupe = true;
        var f = Run(log);
        Assert.DoesNotContain(f, x => x.Rule == "dupe" && x.Severity == EdiSeverity.Error);
        Has(f, "dupe", EdiSeverity.Info, "IK8ABC");
    }

    [Fact]
    public void Period_Outside()
    {
        var log = GoodLog();
        log[1].TimeUtc = T0.AddHours(30);
        Has(Run(log), "period", EdiSeverity.Error, "I0XYZ");
        // senza orario del contest: la durata dal regolamento
        var f = Run(log, co: new EdiCheckOptions { DurationHours = 24 });
        Has(f, "period", EdiSeverity.Error);
    }

    [Fact]
    public void Serials_GapsDuplicatesAndReceived()
    {
        var log = GoodLog();
        log[1].SentNr = 5;                                       // 1, 5, 3: salto e poi indietro
        log[2].RcvdExch = new[] { "599", "", "JN85OR" };          // ricevuto mancante
        log[4].RcvdExch = new[] { "59", "", "JN80AA" };
        var f = Run(log);
        Has(f, "sentnr", EdiSeverity.Warning, "I0XYZ");
        Has(f, "sentnr", EdiSeverity.Warning, "9A2AA");
        Has(f, "rcvdnr", EdiSeverity.Error, "9A2AA");
        // progressivo ricevuto non numerico (scritto nell'EDI)
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"].Replace(";59;011;", ";59;O11;");
        Has(EdiChecker.Check("2", t), "rcvdnr", EdiSeverity.Error, "IK8ABC");
        // stesso progressivo due volte
        var log2 = GoodLog(); log2[2].SentNr = 2;
        Has(Run(log2), "sentnr", EdiSeverity.Warning, "9A2AA");
    }

    [Fact]
    public void Rst_MissingAndModeMismatch()
    {
        var log = GoodLog();
        log[0].RcvdRst = ""; log[0].RcvdExch = new[] { "011", "JN70GR" };
        var f = Run(log);
        Has(f, "rst", EdiSeverity.Error, "IK8ABC");
        // codice 1 (SSB) con RST di 3 cifre
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"].Replace("I0XYZ;1;59;002;59;", "I0XYZ;1;599;002;599;");
        Has(EdiChecker.Check("2", t), "mode", EdiSeverity.Warning, "I0XYZ");
    }

    [Fact]
    public void Callsign_Invalid()
    {
        var log = GoodLog();
        log[1].Call = "I0XY2Z1";
        Has(Run(log), "call", EdiSeverity.Error, "I0XY2Z1");
        Assert.True(EdiChecker.LooksLikeCall("EA8/IK8ABC/P"));
        Assert.True(EdiChecker.LooksLikeCall("9A2AA"));
        Assert.False(EdiChecker.LooksLikeCall("IK8"));
        var log2 = GoodLog(); log2[1].Call = "JN61HU";
        Has(Run(log2), "call", EdiSeverity.Warning, "JN61HU");
    }

    [Fact]
    public void MyLocator_MissingOrChanged()
    {
        var me = Me(); me.Locator = "";
        Has(Run(GoodLog(), me: me), "pwwlo", EdiSeverity.Error);
        // un QSO con un altro locatore inviato: in Europa non si cambia locatore durante il contest
        var log = GoodLog();
        log[2].SentExch = "599 003 JN70GQ";
        var x = Has(Run(log), "mywwl", EdiSeverity.Error, "9A2AA");
        Assert.Contains("JN70GQ", x.Message);
        // file di bande diverse con PWWLo diversi
        var files = EdiWriter.WriteAll(Me(), Opt(), GoodLog());
        var dict = new Dictionary<string, string>(files) { ["70cm"] = files["70cm"].Replace("PWWLo=JN70FQ", "PWWLo=JN70GQ") };
        Has(EdiChecker.CheckAll(dict, null), "mywwl-bands", EdiSeverity.Error);
    }

    [Fact]
    public void Header_Incomplete()
    {
        var me = Me(); me.Email = ""; me.Name = "";
        var eo = Opt(); eo.TName = ""; eo.PSect = ""; eo.RName = "";
        var f = Run(GoodLog(), eo, me: me);
        Has(f, "tname", EdiSeverity.Warning);
        Has(f, "psect", EdiSeverity.Error);
        Has(f, "rname", EdiSeverity.Warning);
        Has(f, "rhbbs", EdiSeverity.Warning);
        // sezione di ripiego, non scelta
        var co = CheckOpt(); co.SectionChosen = false;
        Has(Run(GoodLog(), co: co), "psect", EdiSeverity.Error);
        // sezione che il regolamento non prevede
        var eo2 = Opt(); eo2.PSect = "XYZ";
        Has(Run(GoodLog(), eo2), "psect", EdiSeverity.Warning);
        // multi-operatore senza operatori
        var me2 = Me(); me2.Operators = "";
        var eo3 = Opt(); eo3.PSect = "MULTI";
        Has(Run(GoodLog(), eo3, new EdiCheckOptions(), me2), "mope", EdiSeverity.Warning);
        // banda dell'intestazione sbagliata
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"].Replace("PBand=145 MHz", "PBand=435 MHz");
        Has(EdiChecker.Check("2", t), "pband", EdiSeverity.Error);
        Has(EdiChecker.Check("2", t.Replace("[REG1TEST;1]", "")), "signature", EdiSeverity.Error);
        Has(EdiChecker.Check("2", t.Replace("PCall=IC8TST", "PCall=")), "pcall", EdiSeverity.Error);
    }

    [Fact]
    public void ClaimedPoints_And_Odx_Recomputed()
    {
        var log = GoodLog();
        log[1].Points += 50;   // punti del QSO diversi dalla distanza
        Has(Run(log), "points", EdiSeverity.Warning, "I0XYZ");
        // totali e ODX dichiarati a mano diversi da quelli dei QSO
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"];
        var lines = t.Split("\r\n").Select(l => l.StartsWith("CQSOP=") ? "CQSOP=99999" : l.StartsWith("CODXC=") ? "CODXC=I0XYZ;JN61HU;200" : l.StartsWith("CQSOs=") ? "CQSOs=7;1" : l);
        var f = EdiChecker.Check("2", string.Join("\r\n", lines));
        Assert.Equal(2, f.Count(x => x.Rule == "claimed" && x.Severity == EdiSeverity.Error));
        Has(f, "odx", EdiSeverity.Warning);
    }

    [Fact]
    public void Microwave_ImplausibleDistance()
    {
        var log = GoodLog();
        log.Add(Q(7, 60, "3cm", 10368100, "EA8XX", "IL18QI", 1, "003"));   // Canarie su 10 GHz da JN70: 3000+ km
        Has(Run(log), "km", EdiSeverity.Warning, "EA8XX");
    }

    [Fact]
    public void RecordsCount_Wrong()
    {
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"].Replace("[QSORecords;3]", "[QSORecords;4]");
        Has(EdiChecker.Check("2", t), "records", EdiSeverity.Error);
    }

    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    /// <summary>Log fatto col motore punteggi e la definizione vera dell'IARU R1 VHF: lo scambio inviato e i punti del motore non danno errori.</summary>
    [Fact]
    public void RealDefinition_IaruVhf_EngineLog_NoErrors()
    {
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", "IARUR1VHF.json")));
        var me = Me();
        var eng = new ScoringEngine(def, me, null);
        var log = new List<Qso>();
        int nr = 0;
        foreach (var (call, loc, rx) in new[] { ("IK8ABC", "JN70GR", "011"), ("I0XYZ", "JN61HU", "034"), ("9A2AA", "JN85OR", "120") })
        {
            nr++;
            var q = new Qso { Id = nr, TimeUtc = T0.AddMinutes(nr * 5), Band = "2", FreqKHz = 144300, Mode = Mode.SSB, Call = call, SentRst = "59", SentNr = nr, RcvdRst = "59", RcvdExch = new[] { "59", rx, loc } };
            q.SentExch = eng.SentExchange(nr, Mode.SSB);
            log.Add(q);
        }
        eng.Score(log);
        Assert.Equal(My, EdiChecker.SentLocator(log[0]));
        var files = EdiWriter.WriteAll(me, Opt(), log);
        var f = EdiChecker.CheckAll(files, log, new EdiCheckOptions { ExpectedPoints = (b, a, c) => Locator.IaruKm(a, c), DurationHours = def.Rules?.Timing?.DurationHours });
        Assert.DoesNotContain(f, x => x.Severity != EdiSeverity.Info);
    }

    [Fact]
    public void NearCall_KnownFromSameLocator_AndHabitualLocator()
    {
        var log = GoodLog();
        log[0].Call = "IK8ABD";                      // da JN70GR si conosce IK8ABC
        var o = CheckOpt();
        o.KnownCall = c => c == "IK8ABC" || Db.ContainsKey(c);
        o.CallsFrom = l => l == "JN70GR" ? new[] { "IK8ABC" } : Array.Empty<string>();
        Has(Run(log, co: o), "call-near", EdiSeverity.Warning, "IK8ABD");
        Assert.DoesNotContain(Run(GoodLog(), co: o), x => x.Rule == "call-near");
        var h = CheckOpt();
        h.LocatorHistory = c => c == "IK8ABC" ? new[] { ("JN71AA", 4), ("JN70GA", 1) } : Array.Empty<(string, int)>();
        Has(Run(GoodLog(), co: h), "wwl-habit", EdiSeverity.Warning, "IK8ABC");
    }

    [Fact]
    public void FileFormat()
    {
        var t = EdiWriter.WriteAll(Me(), Opt(), GoodLog())["2"].Replace("\r\n", "\n");
        Assert.DoesNotContain(EdiChecker.Check("2", t), x => x.Rule == "format" && x.Severity != EdiSeverity.Info);
        int Bad(string s) => EdiChecker.Check("2", s).Count(x => x.Rule == "format");
        int ok = Bad(t);
        Assert.Equal(ok + 1, Bad(t.Replace("[Remarks]\n", "")));
        Assert.Equal(ok + 1, Bad(t.Replace("PBand=", "\nPBand=")));
        Assert.Equal(ok + 1, Bad(t.Replace("PBand=", "Pippo=1\nPBand=")));
        Assert.Equal(ok + 1, Bad(t.Replace("PBand=", "PSect=SO\nPBand=")));
        Assert.True(Bad(t.Replace("PClub=", "PClub=Ω" + new string('x', 80))) >= ok + 2);
    }
}
