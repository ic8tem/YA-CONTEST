// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Europa centrale/orientale e Baltico: SP DX, HA-DX, HSKC, LZ DX, Tisza Cup, Baltic Contest, ES Open
/// dai regolamenti ufficiali (verificati il 2026-12-20). Nominativi inventati; stazione IK8ABC / JN70DS / CQ 15 / ITU 28.</summary>
public class ScoringTests_Est
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;
    static Qso Qt(string call, string band, Mode m, string hhmm, params string[] x) =>
        new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = new DateTime(2026, 4, 18, int.Parse(hhmm[..2]), int.Parse(hhmm[2..]), 0, DateTimeKind.Utc) };
    static StationInfo Me(string call = "IK8ABC", double w = 100) => new() { Call = call, Locator = "JN70DS", CqZone = 15, ItuZone = 28, PowerW = w };

    [Fact] public void SpDx_ForeignStation()
    {
        var e = new ScoringEngine(Def("SPDX"), Me(), Cty);
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("SP1ABC", "20", Mode.CW, "599", "R"),    // 3, R
            Q("SP2XYZ", "20", Mode.SSB, "59", "R"),    // 3, R già lavorato su 20
            Q("SP3AAA", "40", Mode.CW, "599", "G"),    // 3, G
            Q("DL1ABC", "40", Mode.CW, "599", "001"),  // stranieri tra loro: 0
            Q("SP1ABC", "20", Mode.CW, "599", "R") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(9, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(18, r.Score);
    }

    [Fact] public void SpDx_PolishStation()
    {
        var me = Me("SP5ABC"); me.Province = "R";
        var e = new ScoringEngine(Def("SPDX"), me, Cty);
        Assert.Equal("599 R", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K1AR", "20", Mode.CW, "599", "001"),    // DX 3
            Q("DL1ABC", "20", Mode.CW, "599", "002"),  // Europa 1
            Q("SP9XYZ", "20", Mode.CW, "599", "M"),    // SP-SP 0, nessun moltiplicatore
            Q("DL1ABC", "40", Mode.SSB, "59", "003") }); // 1, DL su 40
        Assert.Equal(5, r.Points);
        Assert.Equal(3, r.Mults);   // K DL (20) + DL (40)
        Assert.Equal(15, r.Score);
    }

    [Fact] public void HaDx_ForeignStation()
    {
        var e = new ScoringEngine(Def("HADX"), Me(), Cty);
        var r = e.Score(new[] {
            Q("HA5ABC", "20", Mode.CW, "599", "BP"),     // 10, BP
            Q("HA6XYZ", "20", Mode.SSB, "59", "NG"),     // 10, NG
            Q("DL1ABC", "20", Mode.CW, "599", "012"),    // 2, DL
            Q("K1AR", "15", Mode.CW, "599", "100"),      // 5, K
            Q("I2XYZ/MM", "15", Mode.CW, "599", "005"),  // /MM 2, non è moltiplicatore
            Q("DL1ABC", "20", Mode.SSB, "59", "013"),    // altro modo: 2
            Q("HA5ABC", "20", Mode.CW, "599", "BP") });  // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(31, r.Points);
        Assert.Equal(4, r.Mults);   // BP NG DL (20) + K (15); HA non è un paese moltiplicatore
        Assert.Equal(124, r.Score);
    }

    [Fact] public void Hskc_PowerClassAndDigitLetter()
    {
        Assert.Equal("599 001 B", new ScoringEngine(Def("HSKC"), Me(), Cty).SentExchange(1, Mode.CW));
        var e = new ScoringEngine(Def("HSKC"), Me(w: 5), Cty);
        Assert.Equal("599 001 A", e.SentExchange(1, Mode.CW));
        Assert.Equal("22", ScoringEngine.DigitLetter("HL22"));
        Assert.Equal("80", ScoringEngine.DigitLetter("TM380"));
        Assert.Equal("X9", ScoringEngine.DigitLetter("TX9"));
        var r = e.Score(new[] {
            Q("HA5ABC", "80", Mode.CW, "599", "001", "A"),      // 3, 5A
            Q("HA8KZ", "80", Mode.CW, "599", "002", "B"),       // 1, 8K
            Q("HA8KW", "80", Mode.CW, "599", "003", "A"),       // 3, 8K già lavorato
            Q("SP5A", "80", Mode.CW, "599", "004", "B"),        // 1, 5A già lavorato
            Q("HG2007PAX", "80", Mode.CW, "599", "010", "B"),   // 1, 7P
            Q("HA/DJ7EJ/M", "80", Mode.CW, "599", "007", "A"),  // 3, 7E
            Q("HA5ABC", "80", Mode.CW, "599", "001", "A") });   // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(12, r.Points);
        Assert.Equal(4, r.Mults);
        Assert.Equal(48, r.Score);
    }

    [Fact] public void LzDx_ForeignStation()
    {
        var e = new ScoringEngine(Def("LZDX"), Me(), Cty);
        Assert.Equal("599 28", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("LZ1ABC", "20", Mode.CW, "599", "SF"),   // 10, SF
            Q("LZ2XYZ", "20", Mode.SSB, "59", "PD"),   // 10, PD
            Q("DL1ABC", "20", Mode.CW, "599", "28"),   // proprio continente 1, zona 28
            Q("K1AR", "20", Mode.CW, "599", "08"),     // altro continente 3, zona 8
            Q("I2XYZ", "15", Mode.CW, "599", "28"),    // proprio paese 1, zona 28 su 15
            Q("LZ1ABC", "20", Mode.CW, "599", "SF") }); // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(25, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(125, r.Score);
    }

    [Fact] public void TiszaCup_OtherCountryStation()
    {
        var e = new ScoringEngine(Def("TISZACUP"), Me(), Cty);
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("HA5ABC", "20", Mode.CW, "599", "15"),   // Tisza 10; zona 15 + HA5
            Q("YO3ABC", "20", Mode.SSB, "59", "20"),   // Tisza 10; zona 20 + YO3
            Q("DL1ABC", "20", Mode.CW, "599", "14"),   // stesso continente, altra zona 3; zona 14
            Q("I2XYZ", "20", Mode.CW, "599", "15"),    // stessa zona 2
            Q("K1AR", "20", Mode.CW, "599", "05"),     // altro continente 5; zona 5
            Q("HA5ABC", "40", Mode.CW, "599", "15") }); // 10; zona 15 + HA5 su 40
        Assert.Equal(40, r.Points);
        Assert.Equal(8, r.Mults);
        Assert.Equal(320, r.Score);
    }

    [Fact] public void Baltic_EuropeanAndBalticStation()
    {
        var r = new ScoringEngine(Def("BALTIC"), Me(), Cty).Score(new[] {
            Q("LY2ABC", "80", Mode.CW, "599", "001"),  // 10
            Q("ES1ABC", "80", Mode.SSB, "59", "002"),  // 10
            Q("DL1ABC", "80", Mode.CW, "599", "003"),  // 1
            Q("K1AR", "80", Mode.CW, "599", "004"),    // 1
            Q("UA3ABC", "80", Mode.CW, "599", "005"),  // Russia: 0
            Q("LY2ABC", "80", Mode.CW, "599", "001"),  // doppio
            Q("LY2ABC", "80", Mode.SSB, "59", "006") }); // altro modo: 10
        Assert.Equal(1, r.Dupes);
        Assert.Equal(32, r.Score);
        var b = new ScoringEngine(Def("BALTIC"), Me("LY2XYZ"), Cty).Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "001"), Q("K1AR", "80", Mode.CW, "599", "002"), Q("YL2ABC", "80", Mode.CW, "599", "003") });
        Assert.Equal(1 + 2 + 1, b.Score);
    }

    [Fact] public void EsOpen_HourlyDupesAndEsAreas()
    {
        var e = new ScoringEngine(Def("ESOPEN"), Me(), Cty);
        var r = e.Score(new[] {
            Qt("ES1ABC", "80", Mode.CW, "0510", "599", "001"),    // 2, ES1 su 80 CW
            Qt("ES1ABC", "80", Mode.SSB, "0511", "59", "002"),    // 1, ES1 su 80 SSB
            Qt("ES1ABC", "80", Mode.CW, "0520", "599", "003"),    // doppio nella stessa ora
            Qt("ES1ABC", "80", Mode.CW, "0605", "599", "010"),    // nuova ora: 2
            Qt("ES2XYZ", "40", Mode.CW, "0610", "599", "011"),    // 2, ES2 su 40 CW
            Qt("ES5ABC/2", "40", Mode.CW, "0612", "599", "012"),  // 2, vale ES2: già lavorato
            Qt("DL1ABC", "40", Mode.CW, "0620", "599", "013") }); // stranieri tra loro: 0
        Assert.Equal(1, r.Dupes);
        Assert.Equal(9, r.Points);
        Assert.Equal(3, r.Mults);
        Assert.Equal(27, r.Score);
        var es = new ScoringEngine(Def("ESOPEN"), Me("ES1XYZ"), Cty).Score(new[] {
            Qt("ES1ABC", "80", Mode.CW, "0510", "599", "001"),    // 2, propria area: niente moltiplicatore
            Qt("ES5ABC", "80", Mode.CW, "0511", "599", "002"),    // 2, ES5
            Qt("DL1ABC", "80", Mode.CW, "0512", "599", "003") }); // gli ES lavorano tutti: 2
        Assert.Equal(6, es.Points);
        Assert.Equal(1, es.Mults);
        Assert.Equal(6, es.Score);
    }
}
