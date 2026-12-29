// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest mancanti dal mondo (SARL, Africa FT4, GACW WWSA, SACW, Independencia de Venezuela, YB ORARI DX, WAPC, FT Challenge,
/// MIE 33, World Time Zone Challenge): punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20), calcolati a mano.</summary>
public class ScoringTests_MondoMancanti
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    static readonly string[] Ids = { "SARLHFPH", "SARLHFDIGI", "SARLHFCW", "AFRICAFT4", "SARL80QSO", "SARLHAMNET", "SARLVHFFM", "GACWWWSA", "SACW",
        "YVINDEPENDENCE", "YBORARIDX", "WAPCSSB", "WAPCCW", "FTCHALLENGE", "MIE33", "WTZC" };

    [Fact] public void MondoMancanti_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("http", d.RulesUrl);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes); Assert.NotEmpty(d.Points);
            Assert.False(string.IsNullOrWhiteSpace(d.Notes), id);
        }
    }

    [Fact] public void SarlHf_OnePointPlusAreaBonusPerBand()
    {
        foreach (var (id, m) in new[] { ("SARLHFPH", Mode.SSB), ("SARLHFCW", Mode.CW), ("SARLHFDIGI", Mode.FT8) })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC" }, Cty);
            var r = e.Score(new[] {
                Q("ZS6ABC", "40", m, "59", "012"), Q("ZS1XYZ", "40", m, "59", "003"), Q("V51AB", "40", m, "59", "020"),
                Q("7P8DG", "40", m, "59", "007"), Q("DL1ABC", "40", m, "59", "010"), Q("K1AR", "40", m, "59", "004"),
                Q("ZS6ABC", "20", m, "59", "030"), Q("ZU1AB", "20", m, "59", "002"), Q("ZS6ABC", "40", m, "59", "031") });
            Assert.Equal(1, r.Dupes);
            Assert.Equal(8, r.Points);
            // 40: ZS6 ZS1 V5 area 8 + area 9 come EU e NA (limite: per continente); 20: ZS6 ZS1 (ZU1 = area 1)
            Assert.Equal(2 * 8, r.Bonus);
            Assert.Equal(8 + 16, r.Score);
        }
    }

    [Fact] public void AfricaFt4_NonAfricanAndAfrican()
    {
        var e = new ScoringEngine(Def("AFRICAFT4"), new StationInfo { Call = "IK8ABC", Locator = "JN70FS" }, Cty);
        Assert.Equal("599 JN70", e.SentExchange(1, Mode.FT4));
        var r = e.Score(new[] {
            Q("ZS6ABC", "40", Mode.FT4, "-10", "KG33"), Q("5Z4XYZ", "20", Mode.FT4, "-05", "KI88"), Q("DL1ABC", "20", Mode.FT4, "+02", "JO62"),
            Q("ZS6ABC", "40", Mode.FT4, "-12", "KG33"), Q("ZS6ABC", "20", Mode.FT4, "-01", "") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4 + 4 + 0 + 4, r.Points);
        Assert.Equal(12, r.Score);
        var zs = new ScoringEngine(Def("AFRICAFT4"), new StationInfo { Call = "ZS6ABC", Locator = "KG33XA" }, Cty);
        var rz = zs.Score(new[] { Q("ZS1XYZ", "40", Mode.FT4, "-10", "JF96"), Q("V51AB", "40", Mode.FT4, "-10", "JG87"), Q("DL1ABC", "40", Mode.FT4, "-10", "JO62") });
        Assert.Equal(4 + 6 + 1, rz.Score);
    }

    [Fact] public void Sarl80m_PointsAndWeightedAreas()
    {
        var e = new ScoringEngine(Def("SARL80QSO"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("59 MARIO", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("ZS6ABC", "80", Mode.SSB, "59", "JOHN"), Q("ZS1XYZ", "80", Mode.SSB, "57", "PIET"), Q("V51AB", "80", Mode.SSB, "55", "HANS"),
            Q("A22XY", "80", Mode.SSB, "59", "TOM"), Q("7P8DG", "80", Mode.SSB, "59", "DAVE"), Q("DL1ABC", "80", Mode.SSB, "59", "UWE") });
        Assert.Equal(10 + 10 + 15 + 15 + 15 + 15, r.Points);
        Assert.Equal(6, r.Mults);   // ZS6 1 + ZS1 1 + V5 2 + area 8 2 (una volta)
        Assert.Equal(80 * 6, r.Score);
    }

    [Fact] public void SarlHamnet_CategoryNumbersAreasAndPower()
    {
        var log = new[] {
            Q("ZS6XYZ", "40", Mode.SSB, "59", "201"), Q("ZS1XYZ", "40", Mode.SSB, "59", "805"), Q("V51AB", "40", Mode.SSB, "59", "401"),
            Q("ZS6AA", "40", Mode.SSB, "59", "001"), Q("DL1ABC", "40", Mode.SSB, "59", "005") };
        var e = new ScoringEngine(Def("SARLHAMNET"), new StationInfo { Call = "ZS6ABC", PowerW = 100 }, Cty);
        var r = e.Score(log);
        Assert.Equal((3 + 2 + 4 + 1 + 0) * 2, r.Points);   // field stessa area 3, fissa altra area 2, field altra area 4, non partecipante stessa area 1; × potenza 2
        Assert.Equal(3, r.Mults);                           // ZS6, ZS1, area 8 (V5)
        Assert.Equal(60, r.Score);
        var q = new ScoringEngine(Def("SARLHAMNET"), new StationInfo { Call = "ZS6ABC", PowerW = 50 }, Cty);
        Assert.Equal(30 * 3, q.Score(log).Score);           // ≤ 50 W PEP: × 3
    }

    [Fact] public void SarlVhfFm_KmTimesGridsPerBand()
    {
        var e = new ScoringEngine(Def("SARLVHFFM"), new StationInfo { Call = "ZS6ABC", Locator = "KG33XA" }, Cty);
        Assert.Equal("59 KG33XA", e.SentExchange(1, Mode.FM));
        var r = e.Score(new[] {
            Q("ZS6XYZ", "2", Mode.FM, "59", "KG33WB"), Q("ZS6AA", "2", Mode.FM, "59", "KG44AA"), Q("ZS5AB", "2", Mode.FM, "59", "KF59PX"),
            Q("ZS6XYZ", "70cm", Mode.FM, "59", "KG33WB") });
        Assert.Equal(9 + 112 + 470 + 9, r.Points);   // km arrotondati: 9,47 / 111,51 / 469,53
        Assert.Equal((9 + 112 + 470) * 3 + 9 * 1, r.Score);
    }

    [Fact] public void GacwWwsa_SouthAmericaFivePoints()
    {
        var e = new ScoringEngine(Def("GACWWWSA"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("LU1ABC", "20", Mode.CW, "599", "13"), Q("PY2XYZ", "20", Mode.CW, "599", "11"), Q("K1AR", "20", Mode.CW, "599", "05"),
            Q("DL1ABC", "20", Mode.CW, "599", "14"), Q("IK0XYZ", "20", Mode.CW, "599", "15"), Q("LU1ABC", "40", Mode.CW, "599", "13"),
            Q("LU1ABC", "20", Mode.CW, "599", "13") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(5 + 5 + 3 + 1 + 0 + 5, r.Points);
        Assert.Equal(12, r.Mults);   // 20: zone 13 11 5 14 15 + LU PY K DL I; 40: 13 + LU
        Assert.Equal(19 * 12, r.Score);
        var lu = new ScoringEngine(Def("GACWWWSA"), new StationInfo { Call = "LU1ABC" }, Cty);
        var rl = lu.Score(new[] { Q("PY2XYZ", "20", Mode.CW, "599", "11"), Q("K1AR", "20", Mode.CW, "599", "05"), Q("LU2DEF", "20", Mode.CW, "599", "13") });
        Assert.Equal(1 + 3 + 0, rl.Points);
    }

    [Fact] public void Sacw_SouthAmericaOnlyMemberQrpYl()
    {
        var e = new ScoringEngine(Def("SACW"), new StationInfo { Call = "PY2ABC" }, Cty);
        var r = e.Score(new[] {
            Q("PY2XYZ", "40", Mode.CW, "599", "15"), Q("LU1ABC", "40", Mode.CW, "599", "14"), Q("CE3ABC", "40", Mode.CW, "599", "M"),
            Q("CX1AB", "40", Mode.CW, "599", "QRP"), Q("K1AR", "40", Mode.CW, "599", "08") });
        Assert.Equal(1 + 2 + 5 + 3 + 0, r.Points);
        Assert.Equal(8, r.Mults);   // paesi PY LU CE CX + prefissi PY2 LU1 CE3 CX1
        Assert.Equal(11 * 8, r.Score);
        var m = new ScoringEngine(Def("SACW"), new StationInfo { Call = "PY2ABC", MemberNr = "M" }, Cty);
        Assert.Equal("599 M", m.SentExchange(1, Mode.CW));
        var it = new ScoringEngine(Def("SACW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal(0, it.Score(new[] { Q("LU1ABC", "40", Mode.CW, "599", "14") }).Score);   // solo tra sudamericani
    }

    [Fact] public void Venezuela_CircuitsAndCountriesPerBand()
    {
        var e = new ScoringEngine(Def("YVINDEPENDENCE"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("59 001", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("YV5ABC", "20", Mode.SSB, "59", "010"), Q("YV1XYZ", "20", Mode.CW, "599", "020"), Q("YV5ABC", "20", Mode.CW, "599", "011"),
            Q("DL1ABC", "20", Mode.SSB, "59", "100"), Q("IK0XYZ", "20", Mode.SSB, "59", "050"), Q("4M5DX", "40", Mode.SSB, "59", "300"),
            Q("YV5ABC", "20", Mode.SSB, "59", "012") });
        Assert.Equal(1, r.Dupes);   // per banda e modo
        Assert.Equal(5 + 5 + 5 + 3 + 1 + 5, r.Points);
        Assert.Equal(7, r.Mults);   // 20: YV5 YV1 + YV DL I; 40: YV5 + YV
        Assert.Equal(24 * 7, r.Score);
    }

    [Fact] public void YbOrari_YbFivePointsEveryYbQsoIsAMult()
    {
        var e = new ScoringEngine(Def("YBORARIDX"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("59 DX", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("YB0ET", "20", Mode.SSB, "59", "ORARI"), Q("YB1ABC", "20", Mode.SSB, "59", "ORARI"), Q("DL1ABC", "20", Mode.SSB, "59", "DX"),
            Q("IK0XYZ", "20", Mode.SSB, "59", "DX"), Q("YB0ET", "40", Mode.SSB, "59", "ORARI") });
        Assert.Equal(5 + 5 + 1 + 1 + 5, r.Points);
        Assert.Equal(5 + 3 + 4, r.Mults);   // prefissi 20: YB0 YB1 DL1 IK0, 40: YB0; QSO YB 3; DXCC 20: YB DL I, 40: YB
        Assert.Equal(17 * 12, r.Score);
        var yb = new ScoringEngine(Def("YBORARIDX"), new StationInfo { Call = "YB0ET" }, Cty);
        Assert.Equal("59 ORARI", yb.SentExchange(1, Mode.SSB));
        var ry = yb.Score(new[] { Q("YB1ABC", "20", Mode.SSB, "59", "ORARI"), Q("DL1ABC", "20", Mode.SSB, "59", "DX") });
        Assert.Equal(6, ry.Points); Assert.Equal(5, ry.Mults); Assert.Equal(30, ry.Score);
    }

    [Fact] public void Wapc_BandFactorsChinaDoubleProvinces()
    {
        foreach (var (id, m, rs) in new[] { ("WAPCSSB", Mode.SSB, "59"), ("WAPCCW", Mode.CW, "599") })
        {
            var e = new ScoringEngine(Def(id), new StationInfo { Call = "IK8ABC" }, Cty);
            Assert.Equal(rs + " 001", e.SentExchange(1, m));
            var r = e.Score(new[] {
                Q("BY1AA", "20", m, rs, "BJ"), Q("BY1AA", "40", m, rs, "BJ"), Q("BV2AB", "80", m, rs, "TW"), Q("DL1ABC", "20", m, rs, "001"),
                Q("K1AR", "10", m, rs, "005"), Q("IK0XYZ/MM", "20", m, rs, "002"), Q("VR2XX", "15", m, rs, "HK") });
            Assert.Equal(6 + 12 + 24 + 1 + 6 + 2 + 6, r.Points);   // 3 × banda (40/10 ×2, 80 ×4) × 2 se cinese; /MM 2
            Assert.Equal(10, r.Mults);   // 20: BJ BY DL; 40: BJ BY; 80: TW BV; 10: K; 15: HK VR
            Assert.Equal(570, r.Score);
        }
        var cn = new ScoringEngine(Def("WAPCSSB"), new StationInfo { Call = "BY1AA", Province = "BJ" }, Cty);
        Assert.Equal("59 BJ", cn.SentExchange(1, Mode.SSB));
        var rc = cn.Score(new[] { Q("BY4ABC", "20", Mode.SSB, "59", "SH"), Q("JA1ABC", "40", Mode.SSB, "59", "003"), Q("IK8ABC", "80", Mode.SSB, "59", "010") });
        Assert.Equal(1 + 2 + 12, rc.Points); Assert.Equal(4, rc.Mults); Assert.Equal(60, rc.Score);
    }

    [Fact] public void FtChallenge_DistanceStepsAndFields()
    {
        var e = new ScoringEngine(Def("FTCHALLENGE"), new StationInfo { Call = "IK8ABC", Locator = "JN70FS" }, Cty);
        Assert.Equal("JN70", e.SentExchange(1, Mode.FT8));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.FT8, "FN42"), Q("DL1ABC", "20", Mode.FT4, "JO62"), Q("K1AR", "20", Mode.FT4, "FN42"), Q("JA1ABC", "40", Mode.FT8, "PM95") });
        Assert.Equal(1, r.Dupes);   // una volta per banda, FT4 o FT8
        Assert.Equal(3 + 1 + 4, r.Points);   // 6834 km, 1343 km, 9811 km
        Assert.Equal(3, r.Mults);
        Assert.Equal(24, r.Score);
    }

    [Fact] public void Mie33_OutsideStationWorksMieAndKenjin()
    {
        var e = new ScoringEngine(Def("MIE33"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 00", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("JA2ABC", "40", Mode.CW, "599", "54", "ME"), Q("JH2XYZ", "40", Mode.CW, "599", "00", "ME"), Q("JA1ABC", "40", Mode.CW, "599", "40", "MEJ"),
            Q("JA3XYZ", "40", Mode.CW, "599", "33", ""), Q("JA2ABC", "20", Mode.CW, "599", "54", "ME"), Q("JA2ABC", "40", Mode.SSB, "59", "54", "ME") });
        Assert.Equal(1, r.Dupes);   // stessa banda anche cambiando modo
        Assert.Equal(3 + 3 + 1 + 0 + 3, r.Points);
        Assert.Equal(4, r.Mults);   // 40: 54 00 40 (il fuori prefettura non vale); 20: 54
        Assert.Equal(40, r.Score);
        var me = new ScoringEngine(Def("MIE33"), new StationInfo { Call = "JA2ABC", State = "ME" }, Cty);
        Assert.Equal("599 00 ME", me.SentExchange(1, Mode.CW));
        var rm = me.Score(new[] { Q("JA3XYZ", "40", Mode.CW, "599", "33", ""), Q("JA2XYZ", "40", Mode.CW, "599", "20", "ME") });
        Assert.Equal(4, rm.Points); Assert.Equal(2, rm.Mults); Assert.Equal(8, rm.Score);
    }

    [Fact] public void Wtzc_ShortPathOffsetPoints()
    {
        var e = new ScoringEngine(Def("WTZC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 0200E", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "599", "0400W"), Q("JA1ABC", "20", Mode.CW, "599", "0900E"), Q("DL1ABC", "20", Mode.CW, "599", "0200E"),
            Q("K1AR", "20", Mode.SSB, "59", "0400W"), Q("ZL1ABC", "40", Mode.SSB, "59", "1200E"), Q("KH6XX", "20", Mode.CW, "599", "1000W"),
            Q("W1XYZ", "20", Mode.CW, "599", "0500X") });
        Assert.Equal(0, r.Dupes);   // CW e SSB distinti
        Assert.Equal(7 + 8 + 1 + 7 + 11 + 13 + 0, r.Points);   // 6 h, 7 h, 0, 6 h, 10 h, 12 h; codice non valido 0
        Assert.Equal(5, r.Mults);   // 20: 0400W 0900E 0200E 1000W; 40: 1200E
        Assert.Equal(47 * 5, r.Score);
        var g = new ScoringEngine(Def("WTZC"), new StationInfo { Call = "G4ABC", MemberNr = "0100E" }, Cty);
        Assert.Equal("599 0100E", g.SentExchange(1, Mode.CW));
        Assert.Equal(6, g.Score(new[] { Q("K1AR", "20", Mode.CW, "599", "0400W") }).Points);
    }
}
