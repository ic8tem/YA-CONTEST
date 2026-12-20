// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest HF RSGB 2026 dai regolamenti ufficiali rsgbcc.org (verificati il 2026-12-20):
/// bonus per moltiplicatore (1.8 MHz, Commonwealth), Field Day, Low Power, 80m CC, FT4, Club Calls.</summary>
public class ScoringTestsRsgb
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Rsgb160_PointsPlusBonusPerDistrictAndDxcc()
    {
        var e = new ScoringEngine(Def("RSGB160"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("G3SJJ", "160", Mode.CW, "599", "003", "NG"),   // 2 + 5 (distretto NG)
            Q("G3TBK", "160", Mode.CW, "599", "005", "NG"),   // 2, NG già preso
            Q("GW7O", "160", Mode.CW, "599", "014", "NP"),    // 2 + 5
            Q("DL1ABC", "160", Mode.CW, "599", "009"),        // 2 + 5 (DXCC DL)
            Q("DL2XYZ", "160", Mode.CW, "599", "010"),        // 2
            Q("G3SJJ", "160", Mode.SSB, "59", "020", "NG"),   // altro modo: 2 punti, nessun bonus (vale una volta sola)
            Q("G3SJJ", "160", Mode.CW, "599", "021", "NG") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(12, r.Points);
        Assert.Equal(15, r.Bonus);
        Assert.Equal(27, r.Score);
        Assert.Equal("12 + 15", r.Formula);
        Assert.Equal("599 001 NL", new ScoringEngine(Def("RSGB160"), new StationInfo { Call = "G3QSL", Province = "NL" }, Cty).SentExchange(1, Mode.CW));
    }

    [Fact] public void Commonwealth_CallAreas()
    {
        Assert.Equal("VY1", ScoringEngine.CommonwealthArea("VY1AA", "VE"));
        Assert.Equal("VO1", ScoringEngine.CommonwealthArea("VO1AA", "VE"));
        Assert.Equal("VE2", ScoringEngine.CommonwealthArea("VA2XYZ", "VE"));
        Assert.Equal("VE8", ScoringEngine.CommonwealthArea("VE8AA", "VE"));
        Assert.Equal("VK6", ScoringEngine.CommonwealthArea("VK6ABC", "VK"));
        Assert.Equal("ZS6", ScoringEngine.CommonwealthArea("ZS6XYZ", "ZS"));
        Assert.Equal("VP8", ScoringEngine.CommonwealthArea("VP8LP", "VP8"));
        Assert.Equal("GM", ScoringEngine.CommonwealthArea("GM3POI", "GM/s"));
    }

    [Fact] public void Commonwealth_FirstThreeQsosPerAreaAndBand()
    {
        var e = new ScoringEngine(Def("RSGBCOMMONWEALTH"), new StationInfo { Call = "G3XYZ" }, Cty);
        var r = e.Score(new[] {
            Q("VK2IM", "20", Mode.CW, "599", "264"), Q("VK2AB", "20", Mode.CW, "599", "100"), Q("VK2CD", "20", Mode.CW, "599", "101"),  // 10 + 20 ciascuno
            Q("VK2EF", "20", Mode.CW, "599", "102"),         // 10, quarto QSO con VK2: niente bonus
            Q("GM3POI", "20", Mode.CW, "599", "023"),        // tra Call Area britanniche: 0
            Q("ZL6HQ", "20", Mode.CW, "599", "224", "HQ"),   // HQ: 10 + 20
            Q("G4ABC", "20", Mode.CW, "599", "012", "HQ"),   // HQ nella propria area: vale, 5 + 20
            Q("DL1ABC", "20", Mode.CW, "599", "001"),        // fuori dal Commonwealth: 0
            Q("VE3ABC", "20", Mode.CW, "599", "085"), Q("VA3XYZ", "20", Mode.CW, "599", "086"), Q("VO1AA", "20", Mode.CW, "599", "010"),  // 10 + 20
            Q("VK2IM", "40", Mode.CW, "599", "300") });      // altra banda: 10 + 20
        Assert.Equal(95, r.Points);
        Assert.Equal(180, r.Bonus);
        Assert.Equal(275, r.Score);
        // una stazione fuori dal Commonwealth non può partecipare: tutto a 0
        var it = new ScoringEngine(Def("RSGBCOMMONWEALTH"), new StationInfo { Call = "IK8ABC" }, Cty).Score(new[] { Q("VK2IM", "20", Mode.CW, "599", "264") });
        Assert.Equal(0, it.Score);
    }

    [Fact] public void LowPower_PowerExchangeAndPoints()
    {
        Assert.Equal("599 001 1W5", new ScoringEngine(Def("RSGBLOWPOWER"), new StationInfo { Call = "G3QRP", PowerW = 1.5 }, Cty).SentExchange(1, Mode.CW));
        Assert.Equal("599 001 10W", new ScoringEngine(Def("RSGBLOWPOWER"), new StationInfo { Call = "G3QRP", PowerW = 10 }, Cty).SentExchange(1, Mode.CW));
        var e = new ScoringEngine(Def("RSGBLOWPOWER"), new StationInfo { Call = "IK8ABC", PowerW = 100 }, Cty);
        Assert.Equal("599 001 QRO", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("G4BUO/P", "80", Mode.CW, "599", "001", "5W"),   // Low Power portatile: 15
            Q("G0IVZ", "80", Mode.CW, "599", "003", "10W"),    // Low Power fissa: 10
            Q("DL1LL", "80", Mode.CW, "599", "002", "---"),    // 5
            Q("G2HLU", "40", Mode.CW, "599", "005", "9W8"),    // 10
            Q("GM3POI", "80", Mode.CW, "599", "135", "QRO"),   // 5
            Q("F6ABC/P", "20", Mode.CW, "599", "010", "QRO") }); // portatile ma QRO: 5
        Assert.Equal(50, r.Score);
    }

    [Fact] public void FieldDay_PortableAndFixed()
    {
        var p = new ScoringEngine(Def("RSGBNFD"), new StationInfo { Call = "G3GRS/P" }, Cty);
        var r = p.Score(new[] {
            Q("G3UES/P", "20", Mode.CW, "599", "003"),   // portatile Europa: 4
            Q("G3XSV", "20", Mode.CW, "599", "005"),     // fissa Europa: 2
            Q("K1AR", "20", Mode.CW, "599", "010"),      // fissa fuori Europa: 3
            Q("W1AW/P", "20", Mode.CW, "599", "011"),    // portatile fuori Europa: 6
            Q("DL0CS/P", "160", Mode.CW, "599", "002") }); // 160 m doppio: 8
        Assert.Equal(23, r.Points);
        Assert.Equal(3, r.Mults);   // G, K su 20; DL su 160
        Assert.Equal(69, r.Score);
        var f = new ScoringEngine(Def("RSGBSSBFD"), new StationInfo { Call = "G3XYZ" }, Cty);
        var rf = f.Score(new[] { Q("G3XSV", "20", Mode.SSB, "59", "005"), Q("G3UES/P", "20", Mode.SSB, "59", "003"), Q("K1AR", "20", Mode.SSB, "59", "010") });
        Assert.Equal(4, rf.Points);  // la fissa prende punti solo dalle portatili
        Assert.Equal(2, rf.Mults);   // ma ogni stazione vale come moltiplicatore
        Assert.Equal(8, rf.Score);
    }

    [Fact] public void Cc80_UkAtOneEnd_DataModesSeparate()
    {
        var e = new ScoringEngine(Def("RSGB80CC"), new StationInfo { Call = "G3XYZ" }, Cty);
        var r = e.Score(new[] {
            Q("G4ABC", "80", Mode.RTTY, "599", "001"), Q("G4ABC", "80", Mode.PSK, "599", "002"), Q("G4ABC", "80", Mode.RTTY, "599", "003"),
            Q("G6XX", "80", Mode.RTTY, "599", "010"), Q("DL1ABC", "80", Mode.RTTY, "599", "004") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(1 + 1 + 5 + 1, r.Score);
        var it = new ScoringEngine(Def("RSGB80CC"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal(1, it.Score(new[] { Q("G4ABC", "80", Mode.CW, "599", "001"), Q("DL1ABC", "80", Mode.CW, "599", "002") }).Score);
    }

    [Fact] public void Ft4_SeriesAndActivityDay()
    {
        Qso[] Log() => new[] { Q("DL1ABC", "20", Mode.FT4, "-10"), Q("K1AR", "20", Mode.FT4, "-05"), Q("DL2ABC", "40", Mode.FT4, "+01") };
        var iad = new ScoringEngine(Def("RSGBFT4IAD"), new StationInfo { Call = "IK8ABC" }, Cty).Score(Log());
        Assert.Equal(5, iad.Points); Assert.Equal(3, iad.Mults); Assert.Equal(15, iad.Score);
        var s = new ScoringEngine(Def("RSGBFT4"), new StationInfo { Call = "IK8ABC" }, Cty).Score(Log());
        Assert.Equal(9, s.Score);
    }

    [Fact] public void ClubCalls_Bonuses()
    {
        var e = new ScoringEngine(Def("RSGBCLUBCALLS"), new StationInfo { Call = "G3XYZ" }, Cty);
        var r = e.Score(new[] {
            Q("GX4RFR", "160", Mode.SSB, "59", "002", "HQ", "FRAR"),  // 3 + 25
            Q("G3SDC", "160", Mode.SSB, "59", "001", "CM", "DMUN"),   // 3 + 5
            Q("G3AB", "160", Mode.SSB, "59", "005", "NC"),            // 3
            Q("G3SDC", "160", Mode.CW, "599", "007", "CM", "DMUN"),   // altro modo: 3 + 5
            Q("G6XX", "160", Mode.CW, "599", "022", "HQ", "RSGB"),    // RSGB HQ: 3 + 50
            Q("G3SDC", "160", Mode.SSB, "59", "009", "CM", "DMUN") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(100, r.Score);
    }

    [Fact] public void TypeConjunction_And_NegatedRelation_DoNotChangeOldSyntax()
    {
        // "A&!B" e rel "!x" sono nuovi; le definizioni esistenti (solo "|" e "!") devono dare gli stessi risultati: vedi gli altri test.
        var d = Def("RSGBFT4");
        d.StationTypes["EU"] = new StationType { Continents = { "EU" } };
        d.StationTypes["DLX"] = new StationType { Countries = { "DL" } };
        d.Points = new() { new PointRule { When = new Condition { His = "EU&!DLX" }, Points = 7 }, new PointRule { When = new Condition { Rel = "!sameContinentAny" }, Points = 2 }, new PointRule { When = new Condition { Rel = "any" }, Points = 1 } };
        var r = new ScoringEngine(d, new StationInfo { Call = "IK8ABC" }, Cty).Score(new[] { Q("OH2BH", "20", Mode.FT4, "-1"), Q("DL1ABC", "20", Mode.FT4, "-1"), Q("K1AR", "20", Mode.FT4, "-1") });
        Assert.Equal(7 + 1 + 2, r.Points);
    }
}
