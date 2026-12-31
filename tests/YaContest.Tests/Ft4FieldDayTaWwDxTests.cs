// YA-CONTEST — GPL-3.0-or-later
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.LogCheck;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>FT4 Field Day (https://ft4fd.com/rules/) e TA WW DX (https://tawwdx.com/rules).</summary>
public class Ft4FieldDayTaWwDxTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static readonly DateTime T0 = new(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc);

    static Qso F(int min, string call, string grid, string band = "20") => new()
    {
        TimeUtc = T0.AddMinutes(min), Call = call, Band = band, Mode = Mode.FT4, FreqKHz = band == "20" ? 14080 : 7047.5,
        SentRst = "-16", SentExch = "-16 IO75", RcvdRst = "-05", RcvdExch = new[] { "-05", grid },
    };
    static ScoringEngine Ft4(int? best = null) => new(Def("FT4FD"), new StationInfo { Call = "GM3URC", Locator = "IO75AA" }, Cty) { BestClockHours = best };

    [Fact]
    public void Ft4_punti_uguali_ai_km()
    {
        var e = Ft4();
        var r = e.Score(new[] { F(0, "GM4AAA", "IO75"), F(1, "DL1ABC", "JO62") });
        // formula del cerchio massimo tra i centri IO75 (55,5 N 5 O) e JO62 (52,5 N 13 E), raggio 6378,16
        double R(double d) => d * Math.PI / 180;
        double km = 6378.16 * Math.Acos(Math.Sin(R(55.5)) * Math.Sin(R(52.5)) + Math.Cos(R(55.5)) * Math.Cos(R(52.5)) * Math.Cos(R(18)));
        Assert.Equal(10 + (long)Math.Round(km), r.Score);
    }

    [Fact]
    public void Ft4_contano_le_ore_migliori_anche_aggiungendo_un_qso_alla_volta()
    {
        // 14 ore con un QSO: nelle ore 3 e 8 solo lo stesso quadrato (10 punti)
        var log = Enumerable.Range(0, 14).Select(h => F(h * 60 + 59, $"DL{h % 10}A{(char)('A' + h)}C", h is 3 or 8 ? "IO75" : "JO62")).ToList();
        long all = Ft4().Score(log).Score, best = Ft4(12).Score(log).Score;
        Assert.Equal(all - 20, best);
        Assert.Contains("(12/14 h)", Ft4(12).Score(log).Formula);
        Assert.Equal(all, Ft4(24).Score(log).Score);
        var e = Ft4(12); var part = new List<Qso>(); e.Score(part); ScoreResult r = new();
        foreach (var q in log) { part.Add(q); r = e.ScoreAppended(part)!; }
        Assert.Equal(best, r.Score);
        Assert.Equal(12, e.Twin().BestClockHours);
    }

    [Theory]
    [InlineData("SINGLE-OP NON-ASSISTED ALL LOW DIGI ONE FIXED 12-HOURS", "FB-LP-12H", 12)]
    [InlineData("SINGLE-OP NON-ASSISTED ALL QRP DIGI ONE MOBILE 24-HOURS", "PM-QRP-24H", null)]
    [InlineData("SINGLE-OP ALL LOW FIXED", "FB-LP-24H", null)]
    [InlineData("SINGLE-OP ALL HIGH", null, null)]
    public void Ft4_categoria(string cat, string? id, int? hours)
    {
        Assert.Equal(id, RulesChecker.MatchCategory(Def("FT4FD"), cat)?.Id);
        Assert.Equal(hours, RulesChecker.BestClockHours(Def("FT4FD"), cat));
        Assert.Null(TimeLimits.For(Def("FT4FD"), cat).MaxOperatingHours);
    }

    [Fact]
    public void Ft4_mobile_che_cambia_quadrato_si_ricollega()
    {
        var r = Ft4().Score(new[] { F(0, "DL1ABC/M", "JO62"), F(9, "DL1ABC/M", "JO62"), F(20, "DL1ABC/M", "JO63"), F(30, "DL2ABC", "JO62"), F(40, "DL2ABC", "JO63") });
        Assert.Equal((3, 2), (r.Qsos, r.Dupes));
    }

    [Fact]
    public void Ft4_il_log_della_sessione_segue_la_categoria()
    {
        var f = Path.Combine(Path.GetTempPath(), $"ft4fd_{Guid.NewGuid():N}.yalog");
        try
        {
            var s = new ContestSession(Def("FT4FD"), new StationInfo { Call = "GM3URC", Locator = "IO75AA" }, Cty, f);
            s.SaveHeader(new ContestHeader { Call = "GM3URC", Locator = "IO75AA", Category = "SINGLE-OP ALL LOW FIXED 12-HOURS" });
            for (int h = 0; h < 13; h++) s.Add(F(h * 60, $"DL{h % 10}A{(char)('A' + h)}C", h == 5 ? "IO75" : "JO62"));
            Assert.Equal(s.Score.Points - 10, s.Score.Score);
            s.SaveHeader(new ContestHeader { Call = "GM3URC", Locator = "IO75AA", Category = "SINGLE-OP ALL LOW FIXED 24-HOURS" }); s.Rescore();
            Assert.Equal(s.Score.Points, s.Score.Score);
        }
        finally { try { File.Delete(f); } catch { } }
    }

    [Fact]
    public void Ft4_cabrillo_come_nell_esempio()
    {
        var o = new CabrilloOptions { Contest = Def("FT4FD").Cabrillo, Grid4 = true, ExactVhfFrequency = true, Category = new() { Operator = "SINGLE-OP", Power = "LOW", Station = "FIXED", Time = "12-HOURS" } };
        var q = F(157, "DL1ABC", "JO62");
        var t = CabrilloWriter.Write(new StationInfo { Call = "GM3URC", Locator = "IO75AA" }, o, new[] { q });
        Assert.Contains("CONTEST: FT4-FIELD-DAY\r\n", t); Assert.Contains("GRID-LOCATOR: IO75\r\n", t); Assert.Contains("CATEGORY-TIME: 12-HOURS\r\n", t); Assert.Contains("CATEGORY-STATION: FIXED\r\n", t);
        var row = t.Split("\r\n").Single(l => l.StartsWith("QSO:"));
        Assert.Equal("QSO: 14080 DG 2027-01-02 1437 GM3URC -16 IO75 DL1ABC -05 JO62", System.Text.RegularExpressions.Regex.Replace(row, " +", " "));
        // la verifica dei log riconosce contest e categoria
        var l = LogFolder.FromCabrillo(t);
        Assert.Equal("FT4FD", LogFolder.Detect(l, new[] { Def("CQBBI"), Def("FT4FD") })?.Id);
        Assert.Equal(12, RulesChecker.BestClockHours(Def("FT4FD"), l.Category));
    }

    [Theory]
    [InlineData("FT4FD", "2026-12-31", "sab 2–3 gen 2027")] [InlineData("FT4FD", "2027-01-10", "sab 24–25 apr 2027")]
    [InlineData("FT4FD", "2027-05-01", "sab 3–4 lug 2027")] [InlineData("FT4FD", "2027-08-01", "sab 2–3 ott 2027")]
    [InlineData("FT4FD", "2027-10-10", "sab 1–2 gen 2028")]
    [InlineData("TAWWCW", "2027-01-10", "sab 13–14 mar 2027")] [InlineData("TAWWRTTY", "2027-01-10", "sab 18–19 set 2027")] [InlineData("TAWWSSB", "2027-01-10", "sab 9–10 ott 2027")]
    [InlineData("TAWWCW", "2027-04-10", "sab 11–12 mar 2028")] [InlineData("TAWWRTTY", "2027-10-10", "sab 16–17 set 2028")] [InlineData("TAWWSSB", "2027-11-10", "sab 14–15 ott 2028")]
    public void Date(string id, string now, string start) => Assert.Equal(start, ContestDates.Next(Def(id), DateOnly.Parse(now)).ToString());

    [Theory]   // esempi del regolamento
    [InlineData("DL1ABC", "TA2AAA", 20, 5)] [InlineData("TA2AAA", "DL1ABC", 14, 3)] [InlineData("DL1ABC", "F5AAA", 14, 2)] [InlineData("DL1ABC", "DL2AAA", 14, 1)]
    [InlineData("JA1AAA", "TA2AAA", 20, 5)] [InlineData("TA2AAA", "JA1AAA", 25, 2)] [InlineData("TA1AAA", "JA1AAA", 25, 3)] [InlineData("TA2AAA", "TA1AAA", 20, 1)]
    [InlineData("IC8TEM", "TC1A", 20, 5)] [InlineData("IC8TEM", "YM3KA", 20, 5)] [InlineData("IC8TEM", "K1AA", 5, 3)]
    public void Ta_punti(string me, string his, int zone, int pts)
    {
        var e = new ScoringEngine(Def("TAWWCW"), new StationInfo { Call = me }, Cty);
        var r = e.Score(new[] { new Qso { TimeUtc = new(2027, 3, 13, 10, 0, 0, DateTimeKind.Utc), Call = his, Band = "20", Mode = Mode.CW, FreqKHz = 14010, RcvdRst = "599", RcvdExch = new[] { "599", zone.ToString() } } });
        Assert.Equal((pts, 2.0, (long)pts * 2), ((int)r.Points, r.Mults, r.Score));
    }

    [Fact]
    public void Ta_turchia_europea_e_asiatica_sono_due_paesi_e_categorie()
    {
        Qso Q(string c, int m) => new() { TimeUtc = new(2027, 3, 13, 10, m, 0, DateTimeKind.Utc), Call = c, Band = "20", Mode = Mode.CW, FreqKHz = 14010, RcvdRst = "599", RcvdExch = new[] { "599", "20" } };
        var r = new ScoringEngine(Def("TAWWCW"), new StationInfo { Call = "IC8TEM" }, Cty).Score(new[] { Q("TA1AAA", 1), Q("TA2AAA", 2) });
        Assert.Equal((10L, 3.0), (r.Points, r.Mults));
        foreach (var (id, m) in new[] { ("TAWWCW", "CW"), ("TAWWRTTY", "RTTY"), ("TAWWSSB", "SSB") })
        {
            var d = Def(id);
            Assert.Equal("SO-AB-LP", RulesChecker.MatchCategory(d, $"SINGLE-OP ASSISTED ALL LOW {m} ONE FIXED")?.Id);
            Assert.Equal("SO24-LP", RulesChecker.MatchCategory(d, $"SINGLE-OP ASSISTED ALL LOW {m} ONE FIXED 24-HOURS")?.Id);
            Assert.Equal("SO-20M-HP", RulesChecker.MatchCategory(d, $"SINGLE-OP ASSISTED 20M HIGH {m} ONE")?.Id);
            Assert.Equal("M2", RulesChecker.MatchCategory(d, $"MULTI-OP ALL HIGH {m} TWO")?.Id);
        }
    }
}
