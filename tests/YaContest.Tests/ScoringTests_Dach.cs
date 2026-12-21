// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest di Germania, Austria e Svizzera (DARC, AGCW, HSC, USKA, ÖVSV) dai regolamenti ufficiali (verificati il 2026-12-20).
/// Prova anche le aggiunte al motore: tipi di stazione per potenza e per "Club e numero socio", sorgente firstLetter:, punteggio per banda.</summary>
public class ScoringTests_Dach
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Wag_ForeignStation_DistrictLetterPerBandMode()
    {
        var e = new ScoringEngine(Def("WAG"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "C25"),      // 3, distretto C
            Q("DK2XY", "20", Mode.CW, "599", "60CHILD"),   // 3, DOK speciale: C, già avuto
            Q("DF3AA", "20", Mode.SSB, "59", "NM"),        // 3, NM non vale
            Q("DJ4BB", "20", Mode.SSB, "59", "A01"),       // 3, A in 20 SSB
            Q("DL1ABC", "20", Mode.CW, "599", "C25"),      // doppio
            Q("DL1ABC", "40", Mode.CW, "599", "C25"),      // 3, C su 40
            Q("F5ABC", "20", Mode.CW, "599", "001") });    // non tedesco con non tedesco: 0
        Assert.Equal(1, r.Dupes);
        Assert.Equal(15, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(45, r.Score);
    }

    [Fact] public void Wag_GermanStation()
    {
        var e = new ScoringEngine(Def("WAG"), new StationInfo { Call = "DL1XYZ", Section = "C25" }, Cty);
        Assert.Equal("599 C25", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DK1AA", "20", Mode.CW, "599", "A01"), Q("F5ABC", "20", Mode.CW, "599", "001"),
            Q("K1AR", "20", Mode.CW, "599", "002"), Q("F5ABC", "20", Mode.SSB, "59", "003") });
        Assert.Equal(1 + 3 + 5 + 3, r.Points);
        Assert.Equal(4, r.Mults);   // 20 CW: DL F K; 20 SSB: F
        Assert.Equal(48, r.Score);
    }

    [Fact] public void Darc10_OncePerMode2027()
    {
        var e = new ScoringEngine(Def("DARC10"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("DL1ABC", "10", Mode.CW, "599", "5", "C25"), Q("DK2XY", "10", Mode.SSB, "59", "7", "NM"),
            Q("DL1ABC", "10", Mode.SSB, "59", "8", "C25"), Q("F5ABC", "10", Mode.CW, "599", "12"),
            Q("DJ4BB", "10", Mode.CW, "599", "3", "C25") });
        // Ausschreibung 2027: una volta per modo, DOK e paesi per modo
        Assert.Equal(0, r.Dupes);
        Assert.Equal(5, r.Points);
        Assert.Equal(5, r.Mults);   // CW: C25 DL F; SSB: C25 DL
        Assert.Equal(25, r.Score);
    }

    [Fact] public void Xmas_DokAndPrefixPerBandMode()
    {
        var e = new ScoringEngine(Def("DARCXMAS"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "C25"), Q("DK2XY", "80", Mode.CW, "599", "NM"),
            Q("DL1ABC", "80", Mode.SSB, "59", "C25"), Q("DL1ABC", "80", Mode.CW, "599", "C25"),
            Q("I2ABC", "40", Mode.CW, "599", "003") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4, r.Points);
        Assert.Equal(6, r.Mults);   // 80 CW: C25 DL1 DK2; 80 SSB: C25 DL1; 40 CW: I2
        Assert.Equal(24, r.Score);
    }

    [Fact] public void IaruFd_PortableAndFixed()
    {
        var e = new ScoringEngine(Def("IARUFDCW"), new StationInfo { Call = "IK8ABC/P" }, Cty);
        var r = e.Score(new[] {
            Q("DL0ABC/P", "20", Mode.CW, "599", "1"), Q("K1AR/P", "20", Mode.CW, "599", "2"), Q("DL1ABC", "20", Mode.CW, "599", "3"),
            Q("K1AR", "40", Mode.CW, "599", "4"), Q("DL1ABC", "20", Mode.CW, "599", "3") });
        Assert.Equal(4 + 6 + 2 + 3, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(45, r.Score);
        var f = new ScoringEngine(Def("IARUFDSSB"), new StationInfo { Call = "IK8ABC" }, Cty);
        var rf = f.Score(new[] { Q("DL1ABC", "20", Mode.SSB, "59", "1"), Q("DL0ABC/P", "20", Mode.SSB, "59", "2") });
        Assert.Equal(4, rf.Points);   // fissa con fissa 0
    }

    [Fact] public void Dtc_ClubStationsTwoPoints()
    {
        var e = new ScoringEngine(Def("DTC"), new StationInfo { Call = "DL1XYZ", Province = "MZ" }, Cty);
        Assert.Equal("599 MZ", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL2ABC", "80", Mode.CW, "599", "HH"), Q("DL0DA", "80", Mode.CW, "599", "DD"), Q("F5ABC", "80", Mode.CW, "599"),
            Q("DL2ABC", "40", Mode.CW, "599", "HH"), Q("DL2ABC", "80", Mode.CW, "599", "HH") });
        Assert.Equal(5, r.Score);
        var x = new ScoringEngine(Def("DTC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599", x.SentExchange(1, Mode.CW));
        Assert.Equal(1, x.Score(new[] { Q("F5ABC", "80", Mode.CW, "599"), Q("DL2ABC", "80", Mode.CW, "599", "HH") }).Score);
    }

    [Fact] public void AgcwHny_MemberMultPerBand()
    {
        Assert.Equal("599 001", new ScoringEngine(Def("AGCWHNY"), new StationInfo { Call = "IK8ABC" }, Cty).SentExchange(1, Mode.CW));
        var e = new ScoringEngine(Def("AGCWHNY"), new StationInfo { Call = "IK8ABC", MemberNr = "2583" }, Cty);
        Assert.Equal("599 001 2583", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "5", "1234"), Q("F5ABC", "80", Mode.CW, "599", "7"),
            Q("DL1ABC", "40", Mode.CW, "599", "9", "1234"), Q("DL1ABC", "80", Mode.CW, "599", "5", "1234") });
        Assert.Equal(3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(6, r.Score);
    }

    [Fact] public void AgcwQrp_PowerClassFromMyPower()
    {
        var e = new ScoringEngine(Def("AGCWQRP"), new StationInfo { Call = "IK8ABC", PowerW = 5 }, Cty);
        Assert.Equal("599 001 QRP NM", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "1", "QRP", "1234"), Q("F5ABC", "20", Mode.CW, "599", "2", "QRO", "NM"),
            Q("G3ABC", "20", Mode.CW, "599", "3", "MP", "NM"), Q("OK1AB", "20", Mode.CW, "599", "4", "VLP", "555") });
        Assert.Equal(3 + 2 + 2 + 3, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(20, r.Score);
        var q = new ScoringEngine(Def("AGCWQRP"), new StationInfo { Call = "IK8ABC", PowerW = 100, MemberNr = "77" }, Cty);
        Assert.Equal("599 001 QRO 77", q.SentExchange(1, Mode.CW));
        Assert.Equal(2, q.Score(new[] { Q("F5ABC", "20", Mode.CW, "599", "2", "QRO", "NM"), Q("DL1ABC", "20", Mode.CW, "599", "1", "QRP", "1234") }).Points);
        Assert.Equal("599 001 VLP NM", new ScoringEngine(Def("AGCWQRP"), new StationInfo { Call = "IK8ABC", PowerW = 1 }, Cty).SentExchange(1, Mode.CW));
    }

    [Fact] public void AgcwHtp_ClassTable()
    {
        var e = new ScoringEngine(Def("AGCWHTP"), new StationInfo { Call = "IK8ABC", PowerW = 5, Name = "Tom 39" }, Cty);
        Assert.Equal("599 001 A Tom 39", e.SentExchange(1, Mode.CW));
        var log = new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "1", "A", "Hans", "60"), Q("F5ABC", "80", Mode.CW, "599", "2", "B", "Paul", "xx"),
            Q("G3ABC", "80", Mode.CW, "599", "3", "C", "Bob", "70"), Q("DL1ABC", "40", Mode.CW, "599", "4", "A", "Hans", "60") };
        var r = e.Score(log);
        Assert.Equal(1, r.Dupes);
        Assert.Equal(9 + 7 + 5, r.Score);
        var c = new ScoringEngine(Def("AGCWHTP"), new StationInfo { Call = "IK8ABC", PowerW = 100 }, Cty);
        Assert.Equal(5 + 3 + 2, c.Score(log).Score);
    }

    [Fact] public void AgcwYl_YlFromMemberFieldAndCountryBonus()
    {
        var e = new ScoringEngine(Def("AGCWYL"), new StationInfo { Call = "IK8ABC", MemberNr = "Y", Name = "Anna" }, Cty);
        Assert.Equal("599 001 YL Anna", e.SentExchange(1, Mode.CW));
        var log = new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "1", "OM", "Hans"), Q("DL2XY", "80", Mode.CW, "599", "2", "YL", "Rosel"),
            Q("F5ABC", "80", Mode.CW, "599", "3", "OM", "Paul") };
        var r = e.Score(log);
        Assert.Equal(4, r.Points);
        Assert.Equal(2, r.Bonus);
        Assert.Equal(6, r.Score);
        var om = new ScoringEngine(Def("AGCWYL"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001 OM", om.SentExchange(1, Mode.CW));
        Assert.Equal(1, om.Score(log).Points);   // OM-OM 0, OM-YL 1
    }

    [Fact] public void AgcwQrpParty_SumOfBandProducts()
    {
        var e = new ScoringEngine(Def("AGCWQRPP"), new StationInfo { Call = "IK8ABC", PowerW = 5 }, Cty);
        Assert.Equal("599 001 A", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "1", "A"), Q("F5ABC", "20", Mode.CW, "599", "2", "B"),
            Q("K1AR", "20", Mode.CW, "599", "3", "QRO"), Q("DL1ABC", "40", Mode.CW, "599", "4", "B") });
        Assert.Equal(4, r.Points);
        Assert.Equal(3 * 2 + 1 * 1, r.Score);
    }

    [Fact] public void Hsc_MemberFivePoints()
    {
        var e = new ScoringEngine(Def("HSC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 NM", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "1688"), Q("F5ABC", "20", Mode.CW, "599", "NM"),
            Q("DL1ABC", "40", Mode.CW, "599", "1688"), Q("F5ABC", "20", Mode.CW, "599", "NM") });
        Assert.Equal(12, r.Points);
        Assert.Equal(36, r.Score);
    }

    [Fact] public void Helvetia_CantonsAndDxccPerBand()
    {
        Assert.Equal("599 ZH", new ScoringEngine(Def("HELVETIA"), new StationInfo { Call = "HB9ABC", Province = "ZH" }, Cty).SentExchange(1, Mode.CW));
        var e = new ScoringEngine(Def("HELVETIA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("HB9ABC", "20", Mode.CW, "599", "ZH"), Q("HB9XYZ", "20", Mode.SSB, "59", "BE"), Q("F5ABC", "20", Mode.CW, "599", "001"),
            Q("K1AR", "20", Mode.CW, "599", "002"), Q("HB9ABC", "20", Mode.CW, "599", "ZH"), Q("HB9ABC", "40", Mode.CW, "599", "ZH") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(10 + 10 + 1 + 3 + 10, r.Points);
        Assert.Equal(7, r.Mults);   // 20: ZH BE HB F K; 40: ZH HB
        Assert.Equal(34 * 7, r.Score);
    }

    [Fact] public void Aoec160_DistrictsAndDxccOnce()
    {
        var e = new ScoringEngine(Def("AOEC160"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("OE1ABC", "160", Mode.CW, "599", "5", "BN"), Q("OE3XYZ", "160", Mode.CW, "599", "9", "BN"),
            Q("F5ABC", "160", Mode.CW, "599", "2"), Q("OE1ABC", "160", Mode.CW, "599", "5", "BN") });
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Mults);   // BN + OE + F
        Assert.Equal(9, r.Score);
    }
}
