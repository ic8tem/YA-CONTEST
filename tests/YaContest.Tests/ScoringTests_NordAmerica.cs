// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest nordamericani e QRP (NAQP, NA Sprint, RAC, CW Open, K1USN, SKCC, sprint QRP, YLRL, 10-10, NSARA, WFD,
/// US Islands, Salmon Run, NTC): punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20), calcolati a mano.</summary>
public class ScoringTests_NordAmerica
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    static readonly string[] Ids = { "NAQPCW", "NAQPSSB", "NAQPRTTY", "NASPRINTCW", "NASPRINTRTTY", "RACCANADADAY", "RACWINTER", "CWOPEN", "K1USNSSO", "K1USNSST",
        "SKCCSKS", "SKCCWES", "SKEETERHUNT", "MIQRPLABORDAY", "FYBO", "PIGRUN", "4SQRPSSS", "ARSSPARTAN", "ARSFOBB", "YLRLYLOM", "TENTEN", "NSARA", "WFD",
        "USIQP", "WASALMONRUN", "NTCQP" };

    [Fact] public void NordAmerica_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("https://", d.RulesUrl);
            Assert.True(d.RulesVersion.Contains("verificato sul regolamento ufficiale il 2026-12-20") || d.RulesVersion.StartsWith("DA VERIFICARE"), id);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes); Assert.NotEmpty(d.Points);
        }
    }

    [Fact] public void Naqp_DxAndNorthAmerican()
    {
        foreach (var (id, m) in new[] { ("NAQPCW", Mode.CW), ("NAQPSSB", Mode.SSB), ("NAQPRTTY", Mode.RTTY) })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
            Assert.Equal("MARIO", e.SentExchange(1, m));
            var r = e.Score(new[] {
                Q("K1AR", "20", m, "JOHN", "MA"), Q("VE3XYZ", "20", m, "BOB", "ON"), Q("XE1ABC", "20", m, "JUAN", "XE"),
                Q("KH6LC", "20", m, "LLOYD", "HI"), Q("DL1ABC", "20", m, "HANS"),   // DX-DX: 0
                Q("K1AR", "40", m, "JOHN", "MA"), Q("K1AR", "20", m, "JOHN", "MA") });
            Assert.Equal(1, r.Dupes);
            Assert.Equal(5, r.Points);
            Assert.Equal(5, r.Mults);   // 20: MA ON XE HI; 40: MA
            Assert.Equal(25, r.Score);
        }
        var w = new ScoringEngine(Def("NAQPCW"), new StationInfo { Call = "K1ABC", Name = "JOE", Section = "CT" }, Cty);
        Assert.Equal("JOE CT", w.SentExchange(1, Mode.CW));
        var rw = w.Score(new[] { Q("DL1ABC", "20", Mode.CW, "HANS"), Q("W1AW", "20", Mode.CW, "ED", "CT") });
        Assert.Equal(2, rw.Points); Assert.Equal(1, rw.Mults); Assert.Equal(2, rw.Score);
    }

    [Fact] public void NaSprint_MultsOncePerContest()
    {
        var e = new ScoringEngine(Def("NASPRINTCW"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("001 MARIO DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "12", "JOHN", "MA"), Q("K1AR", "40", Mode.CW, "20", "JOHN", "MA"),
            Q("VE3XYZ", "80", Mode.CW, "5", "BOB", "ON"), Q("DL1ABC", "20", Mode.CW, "3", "HANS", "DX") });
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(6, r.Score);
        var w = new ScoringEngine(Def("NASPRINTRTTY"), new StationInfo { Call = "K1ABC", Name = "JOE", Section = "CT" }, Cty);
        Assert.Equal("001 JOE CT", w.SentExchange(1, Mode.RTTY));
        var rw = w.Score(new[] { Q("DL1ABC", "20", Mode.RTTY, "3", "HANS", "DX"), Q("KH6LC", "40", Mode.RTTY, "8", "LLOYD", "HI") });
        Assert.Equal(2, rw.Points); Assert.Equal(1, rw.Mults);
    }

    [Fact] public void Rac_PointsAndProvincesPerBandMode()
    {
        foreach (var id in new[] { "RACWINTER", "RACCANADADAY" })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC" }, Cty);
            Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
            var r = e.Score(new[] {
                Q("VE3XYZ", "20", Mode.CW, "599", "ON"), Q("VE3XYZ", "20", Mode.SSB, "59", "ON"), Q("VE3RHQ", "40", Mode.CW, "599", "ON"),
                Q("DL1ABC", "20", Mode.CW, "599", "005"), Q("VE7ABC", "20", Mode.CW, "599", "BC"), Q("VE3XYZ", "20", Mode.CW, "599", "ON") });
            Assert.Equal(1, r.Dupes);
            Assert.Equal(10 + 10 + 20 + 2 + 10, r.Points);
            Assert.Equal(4, r.Mults);   // ON 20 CW, ON 20 SSB, ON 40 CW, BC 20 CW
            Assert.Equal(52 * 4, r.Score);
        }
        var ve = new ScoringEngine(Def("RACWINTER"), new StationInfo { Call = "VE3XYZ", Province = "ON" }, Cty);
        Assert.Equal("599 ON", ve.SentExchange(1, Mode.CW));
        var rv = ve.Score(new[] { Q("K1AR", "20", Mode.CW, "599", "012"), Q("VE7ABC", "20", Mode.CW, "599", "BC") });
        Assert.Equal(12, rv.Points); Assert.Equal(1, rv.Mults); Assert.Equal(12, rv.Score);
    }

    [Fact] public void CwOpen_EveryCallIsAMultiplier()
    {
        var e = new ScoringEngine(Def("CWOPEN"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("001 MARIO", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] { Q("K1AR", "20", Mode.CW, "5", "JOHN"), Q("K1AR", "40", Mode.CW, "9", "JOHN"), Q("DL1ABC", "20", Mode.CW, "1", "HANS"), Q("K1AR", "20", Mode.CW, "11", "JOHN") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(6, r.Score);
    }

    [Fact] public void K1usn_SsoBonusAndSst()
    {
        var e = new ScoringEngine(Def("K1USNSSO"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("MARIO DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1USN", "20", Mode.CW, "PI", "MA"), Q("K1USN", "40", Mode.CW, "PI", "MA"), Q("W1AW", "20", Mode.CW, "ED", "CT"),
            Q("DL1ABC", "20", Mode.CW, "HANS", "DX"), Q("KH6LC", "20", Mode.CW, "LLOYD", "DX"), Q("VE3XYZ", "20", Mode.CW, "BOB", "ON") });
        Assert.Equal(51 + 51 + 1 + 1 + 1 + 1, r.Points);
        Assert.Equal(5, r.Mults);   // MA CT ON + DL KH6 (KH6 è DX)
        Assert.Equal(106 * 5, r.Score);
        var w = new ScoringEngine(Def("K1USNSST"), new StationInfo { Call = "K1ABC", Name = "JOE", Section = "CT" }, Cty);
        Assert.Equal("JOE CT", w.SentExchange(1, Mode.CW));
        var rw = w.Score(new[] { Q("K1AR", "20", Mode.CW, "JOHN", "MA"), Q("K1AR", "40", Mode.CW, "JOHN", "MA"), Q("IK8XYZ", "40", Mode.CW, "LUCA", "DX") });
        Assert.Equal(3, rw.Points); Assert.Equal(2, rw.Mults); Assert.Equal(6, rw.Score);
    }

    [Fact] public void Skcc_CtsBonusAfterMultipliers()
    {
        var e = new ScoringEngine(Def("SKCCWES"), new StationInfo { Call = "IK8ABC", Name = "MARIO", Section = "ITA", MemberNr = "12345T" }, Cty);
        Assert.Equal("599 ITA MARIO 12345T", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "579", "MA", "JOHN", "1234C"), Q("K1AR", "40", Mode.CW, "579", "MA", "JOHN", "1234C"),
            Q("W1AW", "20", Mode.CW, "599", "CT", "ED", "567S"), Q("DL1ABC", "20", Mode.CW, "559", "DEU", "HANS", "NONE"),
            Q("KS1KCC", "20", Mode.CW, "599", "CT", "CLUB", "1T"), Q("KS1KCC", "40", Mode.CW, "599", "CT", "CLUB", "1T") });
        Assert.Equal(6, r.Points);
        Assert.Equal(3, r.Mults);                 // MA CT DEU una volta sola
        Assert.Equal(5 + 15 + 10 + 25 + 25, r.Bonus);   // C, S, T una volta; KS1KCC per banda
        Assert.Equal(6 * 3 + 80, r.Score);
        var s = new ScoringEngine(Def("SKCCSKS"), new StationInfo { Call = "K1ABC" }, Cty);
        var rs = s.Score(new[] { Q("K1AR", "20", Mode.CW, "579", "MA", "JOHN", "1234C"), Q("KS1KCC", "20", Mode.CW, "599", "CT", "CLUB", "1T") });
        Assert.Equal(2 * 2 + 5 + 10, rs.Score);   // KS1KCC vale come bonus solo nel WES
    }

    [Fact] public void SkeeterHunt_SkeeterQrpQro()
    {
        var e = new ScoringEngine(Def("SKEETERHUNT"), new StationInfo { Call = "IK8ABC", Section = "I", MemberNr = "5W" }, Cty);
        Assert.Equal("599 I 5W", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W2LJ", "40", Mode.CW, "559", "NJ", "13"), Q("K1AR", "40", Mode.CW, "579", "MA", "5W"), Q("W1AW", "40", Mode.CW, "599", "CT", "100W"),
            Q("W2LJ", "20", Mode.CW, "559", "NJ", "13"), Q("DL1ABC", "20", Mode.CW, "599", "DL", "500MW") });
        Assert.Equal(3 + 2 + 1 + 3 + 2, r.Points);
        Assert.Equal(4, r.Mults);
        Assert.Equal(44, r.Score);
    }

    [Fact] public void MiQrp_MemberDxAndClubBonus()
    {
        var e = new ScoringEngine(Def("MIQRPLABORDAY"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("WQ8RP", "40", Mode.CW, "599", "MI", "1"), Q("K1AR", "40", Mode.CW, "599", "MA", "5W"),
            Q("DL1ABC", "40", Mode.CW, "599", "DL", "5W"), Q("WQ8RP", "20", Mode.CW, "599", "MI", "1") });
        Assert.Equal(5 + 2 + 4 + 5, r.Points);
        Assert.Equal(4, r.Mults);   // 40: MI MA DL; 20: MI
        Assert.Equal(50, r.Bonus);
        Assert.Equal(16 * 4 + 50, r.Score);
    }

    [Fact] public void Fybo_SpcPerBandAndNq7rp()
    {
        var e = new ScoringEngine(Def("FYBO"), new StationInfo { Call = "IK8ABC", Name = "MARIO", Section = "I", PowerW = 5 }, Cty);
        Assert.Equal("599 I MARIO 5", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("NQ7RP", "20", Mode.CW, "599", "AZ", "BOB", "5W", "30"), Q("K1AR", "20", Mode.SSB, "59", "MA", "JOHN", "5W", "70"),
            Q("K1AR", "20", Mode.CW, "599", "MA", "JOHN", "5W", "70"), Q("NQ7RP/5", "40", Mode.CW, "599", "AZ", "BOB", "5W", "30") });
        Assert.Equal(1, r.Dupes);   // i modi non si distinguono
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Mults);   // 20: AZ MA; 40: AZ
        Assert.Equal(3 * 3 + 200, r.Score);
    }

    [Fact] public void PigRun_MemberAndDxMember()
    {
        var e = new ScoringEngine(Def("PIGRUN"), new StationInfo { Call = "IK8ABC", MemberNr = "1234" }, Cty);
        var r = e.Score(new[] {
            Q("W8PIG", "20", Mode.CW, "599", "OH", "1"), Q("DL1ABC", "20", Mode.CW, "599", "DL", "2222"),
            Q("K1AR", "20", Mode.CW, "599", "MA", "5W"), Q("W8PIG", "40", Mode.CW, "599", "OH", "1") });
        Assert.Equal(3 + 5 + 1 + 3, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(36, r.Score);
    }

    [Fact] public void QrpSprints_4sqrpSpartanFobb()
    {
        var s = new ScoringEngine(Def("4SQRPSSS"), new StationInfo { Call = "IK8ABC" }, Cty);
        var rs = s.Score(new[] {
            Q("K0ABC", "40", Mode.CW, "599", "MO", "123"), Q("K0ABC", "40", Mode.SSB, "59", "MO", "123"),
            Q("W1AW", "40", Mode.CW, "599", "CT", "5W"), Q("K0ABC", "40", Mode.CW, "599", "MO", "123") });
        Assert.Equal(1, rs.Dupes); Assert.Equal(5, rs.Score);

        var sp = new ScoringEngine(Def("ARSSPARTAN"), new StationInfo { Call = "IK8ABC", Section = "I", PowerW = 5 }, Cty);
        Assert.Equal("599 I 5", sp.SentExchange(1, Mode.CW));
        Assert.Equal(2, sp.Score(new[] { Q("K1AR", "20", Mode.CW, "599", "MA", "5"), Q("K1AR", "40", Mode.CW, "599", "MA", "5") }).Score);

        var bb = new ScoringEngine(Def("ARSFOBB"), new StationInfo { Call = "IK8ABC", Section = "I", PowerW = 5 }, Cty);
        var rb = bb.Score(new[] {
            Q("K1ABC/BB", "20", Mode.CW, "599", "MA", "12"), Q("W1AW", "20", Mode.CW, "599", "CT", "5W"),
            Q("K1ABC/BB", "40", Mode.CW, "599", "MA", "12"), Q("W2ABC/BB", "20", Mode.CW, "599", "NJ", "31") });
        Assert.Equal(12, rb.Points);   // 3 per QSO
        Assert.Equal(3, rb.Mults);     // Bumblebee per banda: 20 #12 #31, 40 #12
        Assert.Equal(36, rb.Score);
    }

    [Fact] public void Ylrl_MultsPerModeAndPowerFactor()
    {
        var e = new ScoringEngine(Def("YLRLYLOM"), new StationInfo { Call = "IK8ABC", Section = "I", PowerW = 5 }, Cty);
        Assert.Equal("001 599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "1", "599", "CT"), Q("K1AR", "20", Mode.SSB, "2", "59", "CT"),
            Q("W1AW", "40", Mode.CW, "3", "599", "CT"), Q("DL1ABC", "40", Mode.CW, "4", "599", "DL") });
        Assert.Equal(4, r.Points);
        Assert.Equal(3, r.Mults);   // CW: CT DL; fonia: CT
        Assert.Equal(36, r.Score);  // × 3 (QRP)
    }

    [Fact] public void TenTen_MemberNumberOnceRegardlessOfMode()
    {
        var e = new ScoringEngine(Def("TENTEN"), new StationInfo { Call = "IK8ABC", Name = "MARIO", MemberNr = "80123", Section = "ITALY" }, Cty);
        Assert.Equal("MARIO 80123 ITALY", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] { Q("K1AR", "10", Mode.SSB, "JOHN", "12345", "MA"), Q("W1AW", "10", Mode.SSB, "ED", "0", "CT"), Q("K1AR", "10", Mode.CW, "JOHN", "12345", "MA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Score);
    }

    [Fact] public void Nsara_CountiesPerMode()
    {
        var e = new ScoringEngine(Def("NSARA"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("59 001", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("VE1ABC", "80", Mode.SSB, "59", "HALIFAX"), Q("VE1XYZ", "80", Mode.SSB, "59", "PICTOU"),
            Q("VE1ABC", "80", Mode.CW, "599", "HALIFAX"), Q("VE3ABC", "80", Mode.SSB, "59", "012") });
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(9, r.Score);
        var ns = new ScoringEngine(Def("NSARA"), new StationInfo { Call = "VE1ABC", Section = "NS", Province = "HALIFAX" }, Cty);
        Assert.Equal("59 HALIFAX", ns.SentExchange(1, Mode.SSB));
        Assert.Equal(1, ns.Score(new[] { Q("VE3ABC", "80", Mode.SSB, "59", "012") }).Points);
    }

    [Fact] public void Wfd_PointsByModeGroup()
    {
        var e = new ScoringEngine(Def("WFD"), new StationInfo { Call = "IK8ABC", MemberNr = "1H" }, Cty);
        Assert.Equal("1H DX", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.SSB, "2O", "EMA"), Q("K1AR", "20", Mode.CW, "2O", "EMA"), Q("K1AR", "20", Mode.RTTY, "2O", "EMA"),
            Q("K1AR", "20", Mode.SSB, "2O", "EMA"), Q("W1AW", "40", Mode.PSK, "1I", "CT") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 2 + 2 + 2, r.Score);
        var w = new ScoringEngine(Def("WFD"), new StationInfo { Call = "K1ABC", MemberNr = "2O", Section = "CT" }, Cty);
        Assert.Equal("2O CT", w.SentExchange(1, Mode.CW));
    }

    [Fact] public void UsIslands_IslandPointsAndDoubleMult()
    {
        var e = new ScoringEngine(Def("USIQP"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W9ABC", "20", Mode.CW, "599", "WI", "WI087L"), Q("K1AR", "20", Mode.CW, "599", "MA", ""),   // non isola: 0 e niente molt.
            Q("KP4ABC", "40", Mode.SSB, "59", "PR", "PR006S"), Q("W9ABC", "20", Mode.CW, "599", "WI", "WI087L") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(10, r.Points);
        Assert.Equal(3, r.Mults);   // CW: WI + WI087L; fonia: PR006S
        Assert.Equal(30, r.Score);
        var isl = new ScoringEngine(Def("USIQP"), new StationInfo { Call = "W9ABC", Section = "WI", IotaRef = "WI087L" }, Cty);
        Assert.Equal("599 WI WI087L", isl.SentExchange(1, Mode.CW));
        var ri = isl.Score(new[] { Q("K1AR", "20", Mode.SSB, "59", "MA", ""), Q("DL1ABC", "20", Mode.CW, "599", "DX", "") });
        Assert.Equal(3, ri.Points); Assert.Equal(1, ri.Mults); Assert.Equal(3, ri.Score);
    }

    [Fact] public void SalmonRun_OutOfStateAndWashington()
    {
        var e = new ScoringEngine(Def("WASALMONRUN"), new StationInfo { Call = "IK8ABC", Section = "I" }, Cty);
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W7ABC", "20", Mode.CW, "599", "KING"), Q("W7ABC", "20", Mode.SSB, "59", "KING"), Q("W7DX", "40", Mode.CW, "599", "SNO"),
            Q("W7DX", "20", Mode.SSB, "59", "SNO"), Q("K1AR", "20", Mode.CW, "599", "MA") });
        Assert.Equal(3 + 2 + 3 + 2 + 0, r.Points);
        Assert.Equal(2, r.Mults);       // KING SNO
        Assert.Equal(1000, r.Bonus);    // W7DX in CW e in fonia
        Assert.Equal(10 * 2 + 1000, r.Score);
        var wa = new ScoringEngine(Def("WASALMONRUN"), new StationInfo { Call = "W7ABC", State = "WA", Province = "KING" }, Cty);
        Assert.Equal("599 KING", wa.SentExchange(1, Mode.CW));
        var rw = wa.Score(new[] { Q("K1AR", "20", Mode.CW, "599", "MA"), Q("DL1ABC", "20", Mode.CW, "599", "DL"), Q("W7XYZ", "20", Mode.CW, "599", "PIE") });
        Assert.Equal(9, rw.Points); Assert.Equal(3, rw.Mults); Assert.Equal(27, rw.Score);
    }

    [Fact] public void Ntc_ClubMemberAndOthers()
    {
        var e = new ScoringEngine(Def("NTCQP"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("599 MARIO NM", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("PI4NTC", "40", Mode.CW, "599", "THEO", "200"), Q("PA2SQ", "40", Mode.CW, "599", "SIMON", "071"),
            Q("DL1ABC", "40", Mode.CW, "599", "HANS", "NM"), Q("PI4NTC", "80", Mode.CW, "599", "THEO", "200") });
        Assert.Equal(3 + 2 + 1 + 3, r.Score);
    }
}
