// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest ARRL (Sweepstakes, Field Day, Digital, VHF, 222 MHz, 10 GHz, Rookie Roundup, SCR, Kids Day):
/// punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20). Nominativi inventati.</summary>
public class ScoringTests_Arrl
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Sweepstakes_WveOnly_OncePerContest()
    {
        var e = new ScoringEngine(Def("ARRLSSCW"), new StationInfo { Call = "W1XYZ", Section = "CT", MemberNr = "A 79" }, Cty);
        Assert.Equal("001 A 79 CT", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K3TX", "20", Mode.CW, "1", "A", "59", "EPA"), Q("W4DAN", "40", Mode.CW, "3", "B", "77", "TN"),
            Q("K3TX", "40", Mode.CW, "9", "A", "59", "EPA"),     // stessa stazione su altra banda: doppio
            Q("VE3XYZ", "40", Mode.CW, "12", "U", "05", "ONE"), Q("KH6LC", "15", Mode.CW, "40", "M", "60", "PAC"),
            Q("DL1ABC", "20", Mode.CW, "5", "A", "90", "DX") });   // DX: nessun punto
        Assert.Equal(1, r.Dupes);
        Assert.Equal(8, r.Points);
        Assert.Equal(4, r.Mults);
        Assert.Equal(32, r.Score);
        // una stazione DX non può fare punti
        var dx = new ScoringEngine(Def("ARRLSSSSB"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.Equal(0, dx.Score(new[] { Q("K3TX", "20", Mode.SSB, "1", "A", "59", "EPA") }).Score);
    }

    [Fact] public void ArrlDx_DaFuoriWve_KH6_KL7_CY9_CY0_nonValgono()
    {
        var e = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        foreach (var call in new[] { "KH6LC", "KL7RA", "CY9C", "CY0S" })
            Assert.NotNull(e.ForbiddenReason(Q(call, "20", Mode.CW, "599", "100")));
        Assert.Null(e.ForbiddenReason(Q("K3TX", "20", Mode.CW, "599", "PA")));
        Assert.Null(e.ForbiddenReason(Q("VE3XYZ", "20", Mode.CW, "599", "ON")));
        var r = e.Score(new[] { Q("KH6LC", "20", Mode.CW, "599", "HI"), Q("KL7RA", "15", Mode.CW, "599", "AK") });
        Assert.Equal(0, r.Score);
    }

    [Fact] public void FieldDay_BandModeAndPowerMultiplier()
    {
        var e = new ScoringEngine(Def("ARRLFD"), new StationInfo { Call = "W1XYZ", Section = "CT", MemberNr = "2A", PowerW = 100 }, Cty);
        Assert.Equal("2A CT", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1ABC", "20", Mode.CW, "3A", "CT"), Q("K1ABC", "20", Mode.SSB, "3A", "CT"), Q("K1ABC", "20", Mode.FT8, "3A", "CT"),
            Q("K1ABC", "20", Mode.CW, "3A", "CT"), Q("DL1ABC", "40", Mode.SSB, "1D", "DX") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(6, r.Points);     // CW 2 + fonia 1 + digitale 2 + fonia 1
        Assert.Equal(12, r.Score);     // fino a 100 W: ×2
        var dx = new ScoringEngine(Def("ARRLFD"), new StationInfo { Call = "IK8ABC", Section = "DX", MemberNr = "1B", PowerW = 5 }, Cty);
        Assert.Equal("1B DX", dx.SentExchange(1, Mode.CW));
        Assert.Equal(15, dx.Score(new[] { Q("K1ABC", "20", Mode.CW, "3A", "CT"), Q("W1AW", "40", Mode.SSB, "5A", "CT") }).Score);   // (2 + 1) × 5
    }

    [Fact] public void Digital_DistancePointsPer500Km()
    {
        var e = new ScoringEngine(Def("ARRLDIGI"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.FT8));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.FT8, "JO62"),    // 1343 km: 1 + 3
            Q("DL1ABC", "20", Mode.FT4, "JO62"),    // stessa banda, altro modo: doppio
            Q("I8XYZ", "40", Mode.FT8, "JN70"),     // stesso quadrato: 1 + 1 (minimo)
            Q("I7XYZ", "40", Mode.FT4, "JN71"),     // 111 km: 1 + 1
            Q("W1XYZ", "20", Mode.FT8, "FN31") });  // 7033 km: 1 + 15
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4 + 2 + 2 + 16, r.Points);
        Assert.Equal(24, r.Score);
    }

    [Fact] public void Vhf_JuneAndJanuaryBandPoints_DxOnlyWithWve()
    {
        Qso[] Log() => new[] {
            Q("K1ABC", "6", Mode.SSB, "FN42"), Q("K1ABC", "2", Mode.SSB, "FN42"), Q("W2ABC", "1.25m", Mode.FM, "FN31"),
            Q("K1ABC", "70cm", Mode.SSB, "FN42"), Q("K1ABC", "23cm", Mode.CW, "FN42"), Q("K1ABC", "3cm", Mode.CW, "FN42"),
            Q("DL1ABC", "6", Mode.FT8, "JO62"), Q("K1ABC", "6", Mode.CW, "FN42") };
        var jun = new ScoringEngine(Def("ARRLVHFJUN"), new StationInfo { Call = "W1XYZ", Locator = "FN31PR" }, Cty);
        Assert.Equal("FN31", jun.SentExchange(1, Mode.SSB));
        var r = jun.Score(Log());
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 1 + 2 + 2 + 3 + 4 + 1, r.Points);
        Assert.Equal(7, r.Mults);      // 6 m: FN42 JO62; poi un quadrato per banda
        Assert.Equal(14 * 7, r.Score);
        var jan = new ScoringEngine(Def("ARRLVHFJAN"), new StationInfo { Call = "W1XYZ", Locator = "FN31PR" }, Cty);
        Assert.Equal(19 * 7, jan.Score(Log()).Score);   // 902/1296 ×4, da 2,3 GHz ×8
        // stazione DX: solo con W/VE
        var dx = new ScoringEngine(Def("ARRLVHFSEP"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        var d = dx.Score(new[] { Q("K1ABC", "6", Mode.CW, "FN42"), Q("DL1ABC", "6", Mode.CW, "JO62"), Q("I2XYZ", "2", Mode.SSB, "JN45") });
        Assert.Equal(1, d.Points);
        Assert.Equal(1, d.Mults);
        Assert.Equal(1, d.Score);
    }

    [Fact] public void Arrl222_RulesExample()
    {
        // esempio del regolamento (W9JJ da EN44XA); il secondo QSO con K8QYZ/R in 432 MHz da un altro quadrato
        // è un QSO nuovo (rover: il quadrato entra nella chiave dei doppi)
        var e = new ScoringEngine(Def("ARRL222"), new StationInfo { Call = "W9JJ", Locator = "EN44XA" }, Cty);
        Assert.Equal("EN44XA", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("K9JK/R", "23cm", Mode.SSB, "EN44BC"),    // 147 km × 2
            Q("W9XA/R", "3cm", Mode.CW, "EN43XX"),      // 5 km × 6
            Q("K8QYZ/R", "70cm", Mode.SSB, "EN74DE"),   // 346 km × 1
            Q("K8QYZ/R", "70cm", Mode.SSB, "EN73AA"),   // rover da un altro quadrato: QSO nuovo
            Q("K8QYZ/R", "33cm", Mode.SSB, "EN73AA"),   // 347 km × 4
            Q("W9FZ/R", "23cm", Mode.SSB, "EN44XA") }); // stesso locatore: 1 km × 2
        Assert.Equal(0, r.Dupes);
        long extra = e.Score(new[] { Q("K8QYZ/R", "70cm", Mode.SSB, "EN73AA") }).Points;
        Assert.Equal(294 + 30 + 346 + extra + 1388 + 2, r.Points);
        Assert.Equal(r.Points, r.Score);
        var dx = new ScoringEngine(Def("ARRL222"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.True(dx.Score(new[] { Q("I2XYZ", "70cm", Mode.SSB, "JN45AA") }).Score > 0);   // tutti con tutti
    }

    [Fact] public void TenGhz_DistancePlus100_NorthAmericaOnly()
    {
        var e = new ScoringEngine(Def("ARRL10G"), new StationInfo { Call = "W1XYZ", Locator = "FN42ET" }, Cty);
        var r = e.Score(new[] {
            Q("W1ABC", "3cm", Mode.CW, "FN31PR"),     // 150 km × 1 + 100
            Q("W1ABC", "1.2cm", Mode.CW, "FN31PR"),   // 150 km × 2 + 100
            Q("VE2XYZ", "3cm", Mode.SSB, "FN32AB"),   // 209 km × 1 + 100
            Q("W1ABC", "3cm", Mode.CW, "FN31PR") });  // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(250 + 400 + 309, r.Score);
        var dx = new ScoringEngine(Def("ARRL10G"), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);
        Assert.Equal(0, dx.Score(new[] { Q("I8XYZ", "3cm", Mode.CW, "JN70ES") }).Score);   // fuori dal Nord America
    }

    [Fact] public void RookieRoundup_RookiePointsAndOnceMults()
    {
        var e = new ScoringEngine(Def("ARRLRRCW"), new StationInfo { Call = "KD2ABC", Name = "LUCA", MemberNr = "25", Section = "NY" }, Cty);
        Assert.Equal("LUCA 25 NY", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1ABC", "20", Mode.CW, "BOB", "24", "CT"),      // Rookie: 2
            Q("W1AW", "20", Mode.CW, "JOE", "79", "CT"),       // non-Rookie: 1, CT già preso
            Q("K1ABC", "40", Mode.CW, "BOB", "24", "CT"),      // altra banda: 2
            Q("VE3XYZ", "40", Mode.CW, "DAVE", "07", "ON"),    // 1
            Q("XE1KK", "20", Mode.CW, "RAMON", "96", "XE1"),   // 1
            Q("IK8ABC", "15", Mode.CW, "PINO", "25", "DX"),    // Rookie DX: 2
            Q("K1ABC", "20", Mode.CW, "BOB", "24", "CT") });   // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(9, r.Points);
        Assert.Equal(4, r.Mults);   // CT ON XE1 DX
        Assert.Equal(36, r.Score);
        var dx = new ScoringEngine(Def("ARRLRRSSB"), new StationInfo { Call = "IK8ABC", Name = "PINO", MemberNr = "25", Section = "DX" }, Cty);
        Assert.Equal("PINO 25 DX", dx.SentExchange(1, Mode.SSB));
        Assert.Equal(2, dx.Score(new[] { Q("K1ABC", "20", Mode.SSB, "BOB", "24", "CT") }).Score);
    }

    [Fact] public void SchoolClubRoundup_ClubAndSchoolWeights()
    {
        var e = new ScoringEngine(Def("ARRLSCR"), new StationInfo { Call = "W1XYZ", MemberNr = "S", Section = "CT" }, Cty);
        Assert.Equal("599 S CT", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K5LSU", "40", Mode.CW, "599", "S", "LA"), Q("K5LSU", "40", Mode.SSB, "59", "S", "LA"), Q("W1AW", "20", Mode.SSB, "59", "C", "CT"),
            Q("KC7MOD", "20", Mode.SSB, "59", "I", "AZ"), Q("T32C", "15", Mode.CW, "599", "C", "DX"), Q("T32C", "20", Mode.CW, "599", "C", "DX"),
            Q("KH6LC", "20", Mode.CW, "599", "I", "HI"), Q("K5LSU", "40", Mode.CW, "599", "S", "LA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(2 + 1 + 1 + 1 + 2 + 2 + 2, r.Points);
        Assert.Equal(4 + 1 + 2 * 2 + 5, r.Mults);   // LA CT AZ HI + T32 + 2 club × 2 + 1 scuola × 5
        Assert.Equal(11 * 14, r.Score);
        var dx = new ScoringEngine(Def("ARRLSCR"), new StationInfo { Call = "IK8ABC", MemberNr = "I", Section = "DX" }, Cty);
        Assert.Equal(2 * 6, dx.Score(new[] { Q("K5LSU", "40", Mode.CW, "599", "S", "LA") }).Score);
    }

    [Fact] public void KidsDay_OnePointPerQso()
    {
        var e = new ScoringEngine(Def("ARRLKIDS"), new StationInfo { Call = "IK8ABC", Name = "SARA", MemberNr = "10 BLU", Section = "NA" }, Cty);
        Assert.Equal("SARA 10 BLU NA", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] { Q("K1ABC", "20", Mode.SSB, "TOM", "12", "CT", "RED"), Q("W1AW", "20", Mode.SSB, "ANN", "9", "CT", "BLUE") });
        Assert.Equal(2, r.Score);
    }
}
