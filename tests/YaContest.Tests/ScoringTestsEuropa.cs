// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>YOTA, ARRL RTTY Roundup, Coupe du REF, UBA DX, EU DX: punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20).</summary>
public class ScoringTestsEuropa
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Yota_AgePointsAndMults()
    {
        var e = new ScoringEngine(Def("YOTA"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS", MemberNr = "17" }, Cty);
        Assert.Equal("599 17", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "45"),   // >25, stesso continente: 1
            Q("K1AR", "20", Mode.CW, "599", "60"),     // >25, altro continente: 2
            Q("OH2XYZ", "20", Mode.SSB, "59", "10"),   // <12: 13
            Q("OH2XYZ", "20", Mode.CW, "599", "10"),   // stessa banda, altro modo: valido, 13, nessun nuovo molt.
            Q("OH2XYZ", "20", Mode.CW, "599", "10"),   // doppio
            Q("SP1ABC", "40", Mode.CW, "599", "15"),   // 12-16: 12
            Q("I2ABC", "40", Mode.SSB, "59", "20"),    // 17-21: 11
            Q("HA1ABC", "40", Mode.CW, "599", "25"),   // 22-25: 10
            Q("HA1ABC", "20", Mode.CW, "599", "26") }); // >25 stesso continente: 1
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 2 + 13 + 13 + 12 + 11 + 10 + 1, r.Points);
        Assert.Equal(4 + 3, r.Mults);   // 20 m: 45 60 10 26; 40 m: 15 20 25
        Assert.Equal(63 * 7, r.Score);
    }

    [Fact] public void ArrlRtty_OnePointMultsOncePerContest()
    {
        var e = new ScoringEngine(Def("ARRLRTTY"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.RTTY, "599", "MA"), Q("W1AW", "40", Mode.RTTY, "599", "CT"), Q("K1AR", "40", Mode.RTTY, "599", "MA"),
            Q("VE3XYZ", "15", Mode.RTTY, "599", "ON"), Q("DL1ABC", "20", Mode.RTTY, "599", "001"), Q("KH6LC", "20", Mode.RTTY, "599", "002"),
            Q("I2XYZ", "20", Mode.RTTY, "599", "003"), Q("K1AR", "20", Mode.RTTY, "599", "MA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(7, r.Points);
        Assert.Equal(6, r.Mults);   // MA CT ON (una volta sola) + DL KH6 I
        Assert.Equal(42, r.Score);
    }

    [Fact] public void Ref_ForeignStation()
    {
        var e = new ScoringEngine(Def("REFCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("F5ABC", "40", Mode.CW, "599", "69"), Q("F6REF", "40", Mode.CW, "599", "00"), Q("FM5AB", "40", Mode.CW, "599", "FM"),
            Q("F5ABC", "20", Mode.CW, "599", "69"), Q("DL1ABC", "20", Mode.CW, "599", "001"), Q("F5XYZ/MM", "20", Mode.CW, "599", "012"),
            Q("TK5AB", "20", Mode.CW, "599", "2A"), Q("F5ABC", "40", Mode.CW, "599", "69") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 1 + 3 + 1 + 0 + 3 + 1, r.Points);   // DL non vale per gli stranieri, /MM 3
        Assert.Equal(3 + 2, r.Mults);                        // 40: 69 00 FM; 20: 69 2A
        Assert.Equal(50, r.Score);
    }

    [Fact] public void Ref_FrenchStation()
    {
        var e = new ScoringEngine(Def("REFSSB"), new StationInfo { Call = "F5ABC", Province = "69" }, Cty);
        Assert.Equal("59 69", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("F6XYZ", "20", Mode.SSB, "59", "75"), Q("FM5AB", "20", Mode.SSB, "59", "FM"), Q("DL1ABC", "20", Mode.SSB, "59", "005"),
            Q("K1AR", "20", Mode.SSB, "59", "017"), Q("TK5AB", "20", Mode.SSB, "59", "2A") });
        Assert.Equal(6 + 15 + 1 + 2 + 6, r.Points);
        Assert.Equal(5, r.Mults);   // 75 FM 2A + DXCC DL K (TK non è un DXCC valido)
        Assert.Equal(30 * 5, r.Score);
    }

    [Fact] public void UbaDx_ForeignAndBelgian()
    {
        var e = new ScoringEngine(Def("UBADXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("ON4ABC", "20", Mode.CW, "599", "001", "ACC"), Q("OP4K", "20", Mode.CW, "599", "003", "XXX"), Q("DL1ABC", "20", Mode.CW, "599", "012"),
            Q("I2XYZ", "20", Mode.CW, "599", "013"), Q("K1AR", "20", Mode.CW, "599", "014"), Q("UA3ABC", "20", Mode.CW, "599", "015"),
            Q("ON4ABC", "40", Mode.CW, "599", "002", "ACC") });
        Assert.Equal(10 + 10 + 3 + 3 + 1 + 0 + 10, r.Points);
        Assert.Equal(2 + 1 + 1 + 1 + 2, r.Mults);   // ACC ON4; OP4 (XXX no); DL; I; ACC ON4 su 40
        Assert.Equal(37 * 7, r.Score);

        var on = new ScoringEngine(Def("UBADXSSB"), new StationInfo { Call = "ON4XYZ", Section = "ACC" }, Cty);
        Assert.Equal("59 001 ACC", on.SentExchange(1, Mode.SSB));
        var r2 = on.Score(new[] { Q("ON5AB", "20", Mode.SSB, "59", "004", "LGE"), Q("DL1ABC", "20", Mode.SSB, "59", "005"), Q("K1AR", "20", Mode.SSB, "59", "006"), Q("UA3ABC", "20", Mode.SSB, "59", "007") });
        Assert.Equal(1 + 2 + 3 + 0, r2.Points);
        Assert.Equal(4, r2.Mults);   // LGE + DXCC ON DL K (RU no)
    }

    [Fact] public void EuDx_EuAndDxStations()
    {
        var e = new ScoringEngine(Def("EUDX"), new StationInfo { Call = "IK8ABC", Section = "IT06" }, Cty);
        Assert.Equal("599 IT06", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("I2XYZ", "20", Mode.CW, "599", "IT11"), Q("DL1ABC", "20", Mode.CW, "599", "DE10"), Q("DL1ABC", "20", Mode.SSB, "59", "DE10"),
            Q("HB9ABC", "20", Mode.CW, "599", "28"), Q("K1AR", "20", Mode.CW, "599", "08"), Q("IT9ABC", "20", Mode.CW, "599", "IT16"),
            Q("DL1ABC", "20", Mode.CW, "599", "DE10") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 + 10 + 10 + 3 + 5 + 10, r.Points);   // stesso paese 2, UE 10 (anche in SSB), Europa non UE 3, DX 5
        Assert.Equal(8, r.Mults);                            // IT11 I DE10 DL HB K IT16 IT9 (WAE)
        Assert.Equal(40 * 8, r.Score);

        var dx = new ScoringEngine(Def("EUDX"), new StationInfo { Call = "K1AR" }, Cty);
        Assert.Equal("599 08", dx.SentExchange(1, Mode.CW));
        var r2 = dx.Score(new[] { Q("DL1ABC", "20", Mode.CW, "599", "DE10"), Q("W1AW", "20", Mode.CW, "599", "08"), Q("VE3XYZ", "20", Mode.CW, "599", "04"), Q("JA1ABC", "20", Mode.CW, "599", "45") });
        Assert.Equal(10 + 2 + 3 + 5, r2.Points);
        Assert.Equal(5, r2.Mults);   // DE10 + DL K VE JA
    }
}
