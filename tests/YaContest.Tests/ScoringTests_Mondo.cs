// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest di Asia, Oceania, Sud America, Africa e Turchia: punti e moltiplicatori dai regolamenti ufficiali (verificati il 2026-12-20).
/// Nominativi inventati; stazione di prova IK8ABC / JN70DS / zona CQ 15 / ITU 28.</summary>
public class ScoringTests_Mondo
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;
    static ScoringEngine Me(string id) => new(Def(id), new StationInfo { Call = "IK8ABC", Locator = "JN70DS" }, Cty);

    [Fact] public void Jidx_DxStationWorksPrefectures()
    {
        var e = Me("JIDXCW");
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("JA1ABC", "20", Mode.CW, "599", "10"),   // 1 punto, Tokyo
            Q("JA3XYZ", "20", Mode.CW, "599", "25"),   // 1, Osaka
            Q("JA1ABC", "40", Mode.CW, "599", "10"),   // 1, Tokyo su 40 m
            Q("JA6ZZZ", "160", Mode.CW, "599", "40"),  // 4
            Q("DL1ABC", "20", Mode.CW, "599", "14"),   // DX-DX: 0, niente moltiplicatore
            Q("JA2AAA", "10", Mode.CW, "599", "20"),   // 2
            Q("JA1ABC", "20", Mode.CW, "599", "10") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 1 + 1 + 4 + 0 + 2, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(45, r.Score);
    }

    [Fact] public void Jidx_JapaneseStationWorksEntitiesAndZones()
    {
        var e = new ScoringEngine(Def("JIDXSSB"), new StationInfo { Call = "JA1ABC", Province = "10" }, Cty);
        Assert.Equal("59 10", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.SSB, "59", "05"), Q("JA3XYZ", "20", Mode.SSB, "59", "25"), Q("DL1ABC", "20", Mode.SSB, "59", "14") });
        Assert.Equal(2, r.Points);   // JA-JA 0
        Assert.Equal(4, r.Mults);    // K, DL + zone 5, 14
        Assert.Equal(8, r.Score);
    }

    [Fact] public void Kcj_DxStation()
    {
        var e = Me("KCJ");
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("JA1ABC", "20", Mode.CW, "599", "TK"), Q("JA1ABC", "40", Mode.CW, "599", "TK"),
            Q("DL1ABC", "20", Mode.CW, "599", "14"), Q("JA8XYZ", "20", Mode.CW, "599", "SC") });
        Assert.Equal(2 + 2 + 1 + 2, r.Points);
        Assert.Equal(3, r.Mults);   // TK su 20 e 40, SC; nessuna zona per i DX
        Assert.Equal(21, r.Score);
        var t = new ScoringEngine(Def("KCJTOP"), new StationInfo { Call = "JA1ABC", Province = "TK" }, Cty);
        var rt = t.Score(new[] { Q("JA3XYZ", "160", Mode.CW, "599", "OS"), Q("K1AR", "160", Mode.CW, "599", "05") });
        Assert.Equal(1 + 2, rt.Points);
        Assert.Equal(2, rt.Mults);   // OS + zona 5
    }

    [Fact] public void Ocdx_OnlyOceaniaCountsForOthers()
    {
        var e = Me("OCDXCW");
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("VK2ABC", "20", Mode.CW, "599", "001"), Q("ZL1ABC", "40", Mode.CW, "599", "002"), Q("DL1ABC", "20", Mode.CW, "599", "003"),
            Q("VK2XYZ", "20", Mode.CW, "599", "004"), Q("VK2ABC", "80", Mode.CW, "599", "005"), Q("KH6ABC", "15", Mode.CW, "599", "006") });
        Assert.Equal(1 + 5 + 0 + 1 + 10 + 2, r.Points);
        Assert.Equal(4, r.Mults);   // VK2 (20), ZL1 (40), VK2 (80), KH6 (15)
        Assert.Equal(76, r.Score);
        Assert.Equal(76, Me("OCDXSSB").Score(new[] {
            Q("VK2ABC", "20", Mode.SSB, "59", "001"), Q("ZL1ABC", "40", Mode.SSB, "59", "002"), Q("DL1ABC", "20", Mode.SSB, "59", "003"),
            Q("VK2XYZ", "20", Mode.SSB, "59", "004"), Q("VK2ABC", "80", Mode.SSB, "59", "005"), Q("KH6ABC", "15", Mode.SSB, "59", "006") }).Score);
    }

    [Fact] public void NzartMemorial_PrefixesPerMode()
    {
        var r = Me("NZARTMEM").Score(new[] {
            Q("ZL1ABC", "80", Mode.SSB, "59", "001"), Q("ZL1ABC", "80", Mode.CW, "599", "002"), Q("VK3ABC", "80", Mode.CW, "599", "003"),
            Q("ZL2XYZ", "80", Mode.SSB, "59", "004"), Q("DL1ABC", "80", Mode.CW, "599", "005") });
        Assert.Equal(1 + 2 + 2 + 1 + 2, r.Points);
        Assert.Equal(4, r.Mults);   // SSB: ZL1 ZL2; CW: ZL1 VK3 (DL non è Oceania)
        Assert.Equal(32, r.Score);
    }

    [Fact] public void Sangster_BranchesAndPoints()
    {
        var r = Me("SANGSTER").Score(new[] {
            Q("ZL1ABC", "80", Mode.CW, "599", "001", "11"), Q("ZL2XYZ", "80", Mode.CW, "599", "002", "50"),
            Q("DL1ABC", "80", Mode.CW, "599", "005"), Q("ZL3AAA", "80", Mode.CW, "599", "003", "11") });
        Assert.Equal(30, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(60, r.Score);
        var zl = new ScoringEngine(Def("SANGSTER"), new StationInfo { Call = "ZL1ABC", Section = "11" }, Cty);
        Assert.Equal("599 001 11", zl.SentExchange(1, Mode.CW));
        Assert.Equal(15, zl.Score(new[] { Q("ZL2XYZ", "80", Mode.CW, "599", "002", "50"), Q("IK8ABC", "80", Mode.CW, "599", "001") }).Points);
    }

    [Fact] public void VkShires_ShiresPerBandAndMode()
    {
        var e = Me("VKSHIRES");
        Assert.Equal("59 15", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("VK4ABC", "20", Mode.SSB, "59", "BR4"), Q("VK4ABC", "20", Mode.CW, "599", "BR4"), Q("VK2XYZ", "20", Mode.SSB, "59", "LM2"),
            Q("DL1ABC", "20", Mode.SSB, "59", "14"), Q("VK4ABC", "20", Mode.SSB, "59", "BR4") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(9, r.Score);
    }

    [Fact] public void TransTasman_OnlyVkZl()
    {
        Assert.Equal(0, Me("TRANSTASMAN").Score(new[] { Q("VK3ABC", "80", Mode.CW, "599", "001") }).Score);
        var e = new ScoringEngine(Def("TRANSTASMAN"), new StationInfo { Call = "VK3ABC" }, Cty);
        var r = e.Score(new[] {
            Q("VK2XYZ", "80", Mode.CW, "599", "001"), Q("ZL1ABC", "80", Mode.SSB, "59", "002"), Q("VK2XYZ", "80", Mode.SSB, "59", "003"),
            Q("VK2XYZ", "40", Mode.CW, "599", "004"), Q("IK8ABC", "40", Mode.CW, "599", "005") });
        Assert.Equal(4, r.Points);
        Assert.Equal(3, r.Mults);   // 80: VK2 ZL1; 40: VK2
        Assert.Equal(12, r.Score);
    }

    [Fact] public void Alara_MemberYlOmAndCwDouble()
    {
        var e = Me("ALARA");
        Assert.Equal("59 001 OM", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("VK2ABC", "20", Mode.SSB, "59", "001", "ALARA", "JO"), Q("VK3XYZ", "20", Mode.CW, "599", "002", "YL", "ANN"),
            Q("DL1ABC", "20", Mode.SSB, "59", "003", "OM", "HANS") });
        Assert.Equal(5 + 8 + 3, r.Score);
    }

    [Fact] public void ApSprint_PrefixesOncePerContest()
    {
        var r = Me("APSPRINTCW").Score(new[] {
            Q("JA1ABC", "20", Mode.CW, "599", "001"), Q("DL1ABC", "20", Mode.CW, "599", "002"), Q("JA1ABC", "40", Mode.CW, "599", "003"),
            Q("VK2ABC", "40", Mode.CW, "599", "004"), Q("JA1XYZ", "20", Mode.CW, "599", "005") });
        Assert.Equal(4, r.Points);   // DL fuori regione: 0
        Assert.Equal(2, r.Mults);    // JA1, VK2
        Assert.Equal(8, r.Score);
    }

    [Fact] public void TaVhfUhf_KmTimesBandAndMode()
    {
        var e = Me("TAVHFUHF");
        Assert.Equal("59 001 JN70DS", e.SentExchange(1, Mode.SSB));
        int d = Locator.IaruKm("JN70DS", "KN41AA");
        var r = e.Score(new[] {
            Q("TA1ABC", "2", Mode.SSB, "59", "001", "KN41AA"),   // km × 2 × 2
            Q("TA1ABC", "70cm", Mode.CW, "599", "001", "KN41AA"), // km × 3 × 3
            Q("TA1ABC", "6", Mode.FM, "59", "001", "KN41AA"),     // km × 1 × 1
            Q("TA1ABC", "2", Mode.CW, "599", "002", "KN41AA") }); // doppio: un QSO per banda
        Assert.Equal(1, r.Dupes);
        Assert.Equal(d * 4 + d * 9 + d, r.Score);
    }

    [Fact] public void LabreDx_StatesDxccAndHq()
    {
        var e = Me("LABREDX");
        Assert.Equal("599 EU", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("PY2ABC", "20", Mode.CW, "599", "SP"), Q("PY1XYZ", "40", Mode.CW, "599", "RJ"), Q("DL1ABC", "20", Mode.CW, "599", "EU"),
            Q("I2XYZ", "20", Mode.CW, "599", "EU"), Q("PY2AA", "20", Mode.CW, "599", "HQ") });
        Assert.Equal(3 + 6 + 2 + 1 + 3, r.Points);
        Assert.Equal(7, r.Mults);   // 20: SP, PY, DL, I, HQ PY2AA; 40: RJ, PY
        Assert.Equal(105, r.Score);
    }

    [Fact] public void YbDx_YbTenPointsAndYbPrefixes()
    {
        foreach (var (id, m, rst) in new[] { ("YBDXSSB", Mode.SSB, "59"), ("YBDXRTTY", Mode.RTTY, "599") })
        {
            var e = Me(id);
            Assert.Equal(rst + " 001", e.SentExchange(1, m));
            var r = e.Score(new[] {
                Q("YB1ABC", "20", m, rst, "001"), Q("YC2XYZ", "20", m, rst, "002"), Q("YB1ABC", "40", m, rst, "003"),
                Q("DL1ABC", "20", m, rst, "004"), Q("I2XYZ", "20", m, rst, "005"), Q("K1AR", "20", m, rst, "006") });
            Assert.Equal(10 + 10 + 10 + 2 + 1 + 3, r.Points);
            Assert.Equal(2 + 4 + 2, r.Mults);   // 20: YB1 YC2 + YB DL I K; 40: YB1 + YB
            Assert.Equal(36 * 8, r.Score);
        }
    }

    [Fact] public void YbdxpiFt8_ContinentPoints()
    {
        var e = Me("YBDXPIFT8");
        Assert.Equal("JN70", e.SentExchange(1, Mode.FT8));
        var r = e.Score(new[] { Q("YB1ABC", "20", Mode.FT8, "OI33"), Q("I2XYZ", "20", Mode.FT8, "JN45"), Q("DL1ABC", "40", Mode.FT8, "JO62") });
        Assert.Equal(3 + 1 + 2, r.Points);
        Assert.Equal(6, r.Mults);   // prefisso + DXCC per ciascun QSO
        Assert.Equal(36, r.Score);
    }

    [Fact] public void Sa10m_SouthAmericaFourPoints()
    {
        var r = Me("SA10M").Score(new[] {
            Q("LU1ABC", "10", Mode.CW, "599", "13"), Q("LU1ABC", "10", Mode.SSB, "59", "13"), Q("DL1ABC", "10", Mode.CW, "599", "14"),
            Q("I2XYZ", "10", Mode.CW, "599", "15"), Q("LU1ABC", "10", Mode.CW, "599", "13") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4 + 4 + 2 + 0, r.Points);
        Assert.Equal(4, r.Mults);   // LU1, DL1 + zone 13, 14
        Assert.Equal(40, r.Score);
    }
}
