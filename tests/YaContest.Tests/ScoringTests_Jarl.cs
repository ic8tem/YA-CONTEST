// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest JARL (World Wide RTTY, All Asian DX CW/Phone, New Year QSO Party): punti e moltiplicatori
/// dai regolamenti ufficiali su jarl.org (verificati il 2026-12-20), calcolati a mano.</summary>
public class ScoringTests_Jarl
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    static readonly string[] Ids = { "JARLRTTY", "AADXCW", "AADXSSB", "JARLNYP" };

    [Fact] public void Jarl_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.Equal("JARL", d.Sponsor);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("https://www.jarl.org/English/4_Library/A-4-3_Contests/", d.RulesUrl);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes); Assert.NotEmpty(d.Points);
        }
        Assert.Equal("JARL-WW-RTTY", Def("JARLRTTY").Cabrillo);
        Assert.Equal("AADX-CW", Def("AADXCW").Cabrillo);
        Assert.Equal("AADX-SSB", Def("AADXSSB").Cabrillo);
    }

    [Fact] public void JarlRtty_Italian_EntitiesCallAreasAndMaritime()
    {
        var e = new ScoringEngine(Def("JARLRTTY"), new StationInfo { Call = "IK8ABC", MemberNr = "52" }, Cty);
        Assert.Equal("599 52", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("JA1ABC", "20", Mode.RTTY, "599", "45"),   // AS: 3, JA1
            Q("JA2XYZ", "20", Mode.RTTY, "599", "60"),   // 3, JA2
            Q("JA1RL/3", "20", Mode.RTTY, "599", "70"),  // 3, JA3 (il suffisso portatile cambia l'area)
            Q("JD1ABC", "20", Mode.RTTY, "599", "33"),   // Ogasawara, Asia: 3, entità JD/o
            Q("JD1BCK", "20", Mode.RTTY, "599", "40"),   // Minami-Torishima, Oceania: 3, entità JD/m
            Q("W1AW", "20", Mode.RTTY, "599", "01"),     // NA: 3, K1
            Q("VK2ABC", "20", Mode.RTTY, "599", "55"),   // OC: 3, VK2
            Q("DL1ABC", "20", Mode.RTTY, "599", "50"),   // EU: 2, DL
            Q("I2ABC", "20", Mode.RTTY, "599", "61"),    // stessa entità: 2, I
            Q("IK0XYZ/MM", "20", Mode.RTTY, "599", "48"), // /MM: 2, nessun moltiplicatore
            Q("JA1ABC", "15", Mode.RTTY, "599", "45"),   // altra banda: 3, JA1 su 15
            Q("JA1ABC", "20", Mode.RTTY, "599", "45") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(7 * 3 + 3 * 2 + 3, r.Points);
        Assert.Equal(9 + 1, r.Mults);   // 20: JA1 JA2 JA3 JD/o JD/m K1 VK2 DL I; 15: JA1
        Assert.Equal(300, r.Score);
    }

    [Fact] public void JarlRtty_JapaneseStation()
    {
        var e = new ScoringEngine(Def("JARLRTTY"), new StationInfo { Call = "JA1ABC", MemberNr = "45" }, Cty);
        var r = e.Score(new[] {
            Q("JA2XYZ", "20", Mode.RTTY, "599", "60"),   // stesso continente (anche stessa entità): 2, JA2
            Q("JA1XYZ", "20", Mode.RTTY, "599", "33"),   // 2, JA1
            Q("BY1AA", "20", Mode.RTTY, "599", "01"),    // 2, BY
            Q("IK8ABC", "20", Mode.RTTY, "599", "52"),   // 3, I
            Q("K6XX", "20", Mode.RTTY, "599", "70") });  // 3, K6
        Assert.Equal(12, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(60, r.Score);
    }

    [Fact] public void AllAsian_Italian_BandPointsAndAsianPrefixes()
    {
        var e = new ScoringEngine(Def("AADXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("JA1ABC", "10", Mode.CW, "599", "45"),    // 10 m: 2, prefisso JA1
            Q("7K1ABC", "40", Mode.CW, "599", "60"),    // 1, 7K1
            Q("UA9ABC", "20", Mode.CW, "599", "50"),    // Russia asiatica: 1, UA9
            Q("4X1AB", "15", Mode.CW, "599", "38"),     // Israele (Asia): 1, 4X1
            Q("JD1BCK", "15", Mode.CW, "599", "40"),    // Minami-Torishima è Oceania: 0
            Q("DL1ABC", "15", Mode.CW, "599", "50") }); // non asiatico: 0
        Assert.Equal(5, r.Points);
        Assert.Equal(4, r.Mults);
        Assert.Equal(20, r.Score);
    }

    [Fact] public void AllAsian_JapaneseStation_OtherBands()
    {
        var e = new ScoringEngine(Def("AADXSSB"), new StationInfo { Call = "JA1ABC" }, Cty);
        var r = e.Score(new[] {
            Q("BY1AA", "160", Mode.SSB, "59", "30"),    // Asia su 160: 3, BY
            Q("DL1ABC", "80", Mode.SSB, "59", "50"),    // fuori Asia su 80: 6, DL
            Q("K1ABC", "10", Mode.SSB, "59", "01"),     // fuori Asia su 10: 6, K
            Q("HL1ABC", "40", Mode.SSB, "59", "44"),    // Asia: 1, HL
            Q("JA2XYZ", "40", Mode.SSB, "59", "40"),    // stessa entità: 0 e niente moltiplicatore
            Q("JD1ABC", "20", Mode.SSB, "59", "33") }); // Ogasawara, entità diversa in Asia: 1, JD/o
        Assert.Equal(17, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(85, r.Score);
    }

    [Fact] public void NewYearParty_DxOnlyWithJapan()
    {
        var e = new ScoringEngine(Def("JARLNYP"), new StationInfo { Call = "IK8ABC", Name = "MARIO" }, Cty);
        Assert.Equal("599 MARIO", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("JA1ABC", "40", Mode.CW, "599", "TARO"),  // 1
            Q("JA1ABC", "20", Mode.SSB, "59", "TARO"),  // stessa stazione: conta una volta sola
            Q("7K1ABC", "20", Mode.SSB, "59", "KEN"),   // 1
            Q("JD1BCK", "15", Mode.CW, "599", "AKI"),   // JD1 è Giappone: 1
            Q("JA2XYZ", "15", Mode.CW, "599", "HIRO"),  // 1
            Q("DL1ABC", "40", Mode.CW, "599", "HANS") }); // DX-DX non ammesso: 0
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4, r.Points);
        Assert.Equal(4, r.Score);
    }

    [Fact] public void NewYearParty_JapaneseStationWorksAnyone()
    {
        var e = new ScoringEngine(Def("JARLNYP"), new StationInfo { Call = "JA1ABC", Name = "TARO" }, Cty);
        var r = e.Score(new[] {
            Q("DL1ABC", "40", Mode.CW, "599", "HANS"), Q("IK8ABC", "20", Mode.SSB, "59", "MARIO"), Q("JA2XYZ", "2", Mode.FM, "59", "HIRO") });
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Score);
    }
}
