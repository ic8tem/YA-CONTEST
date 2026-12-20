// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest europei mancanti (AGCW Schlackertastenabend, Balkan HF, București Digital, DIG QSO Party, HA3NS, LZ SIX meters,
/// NRAU-Baltic, OK DX RTTY, WW PMC, YO DX HF, YU DX, PRO CW e PRO DIGI): punti e moltiplicatori dai regolamenti ufficiali
/// (verificati il 2026-12-20), calcolati a mano dal punto di vista di IK8ABC e, dove le regole cambiano, di una stazione di casa.</summary>
public class ScoringTests_EuropaMancanti
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;
    static ScoringEngine E(string id, string call = "IK8ABC", string member = "", string prov = "", string loc = "") =>
        new(Def(id), new StationInfo { Call = call, MemberNr = member, Province = prov, Locator = loc }, Cty);

    static readonly string[] Ids = { "AGCWSTA", "BALKANHF", "BUCURESTIDIGI", "DIGCW", "DIGSSB", "HA3NS", "LZ6M", "NRAUBALTICCW", "NRAUBALTICSSB",
        "OKDXRTTY", "WWPMC", "YODXHF", "YUDX", "PROCW", "PRODIGI" };

    [Fact] public void EuropaMancanti_DefinitionsComplete()
    {
        foreach (var id in Ids)
        {
            var d = Def(id);
            Assert.Equal(id, d.Id);
            Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo), id);
            Assert.StartsWith("http", d.RulesUrl);
            Assert.Contains("verificato sul regolamento ufficiale il 2026-12-20", d.RulesVersion);
            Assert.NotEmpty(d.Bands); Assert.NotEmpty(d.Modes);
            Assert.True(d.Points.Count > 0 || d.Distance != null, id);
            Assert.False(string.IsNullOrWhiteSpace(d.Notes), id);
        }
    }

    [Fact] public void EuropaMancanti_ValueLists()
    {
        var lists = ValueListsCount();
        Assert.Equal(120, lists["ww_pmc"]);
        Assert.Equal(30, lists["yu_districts"]);
        Assert.Equal(42, lists["yo_counties"]);
        Assert.Equal(123, lists["nrau_regions"]);
    }

    static Dictionary<string, int> ValueListsCount()
    {
        var res = new Dictionary<string, int>();
        foreach (var n in new[] { "ww_pmc", "yu_districts", "yo_counties", "nrau_regions" })
            res[n] = File.ReadAllLines(Path.Combine(Root, "data", "lists", n + ".csv")).Count(l => l.Length > 0 && !l.StartsWith('#') && l != "code;name");
        return res;
    }

    [Fact] public void AgcwSta_OnePointPerQsoPerBand()
    {
        var e = E("AGCWSTA", member: "89");
        Assert.Equal("599 001 89", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "80", Mode.CW, "599", "5", "75"), Q("DL1ABC", "40", Mode.CW, "599", "9", "75"),
            Q("DL1ABC", "80", Mode.CW, "599", "12", "75"), Q("OK1ABC", "40", Mode.CW, "579", "3", "61") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Score);
    }

    [Fact] public void BalkanHf_QrpDoubleAndPrefixesPerBand()
    {
        // solo stazioni balcaniche: dal punto di vista di LZ1ABC
        var e = E("BALKANHF", "LZ1ABC");
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("YO3ABC", "80", Mode.CW, "599", "1"), Q("SV1ABC", "80", Mode.CW, "599", "2"), Q("LZ2XA", "80", Mode.SSB, "59", "3"),
            Q("LZ1ND/QRP", "80", Mode.CW, "599", "4"), Q("DL1ABC", "80", Mode.CW, "599", "5"),   // non balcanica: 0 punti, niente molt.
            Q("YO3ABC", "80", Mode.SSB, "59", "6"),                                               // doppio: una volta per banda in qualsiasi modo
            Q("YO3ABC", "40", Mode.CW, "599", "7"), Q("Z32TY", "40", Mode.CW, "599", "8") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(7, r.Points);        // 80: 1+1+1+2+0; 40: 1+1
        Assert.Equal(6, r.Mults);         // 80: YO3 SV1 LZ2 LZ1; 40: YO3 Z32
        Assert.Equal(24, r.Score);        // 5×4 + 2×2
    }

    [Fact] public void BucurestiDigital_OnePointNoMults()
    {
        var e = E("BUCURESTIDIGI");
        var r = e.Score(new[] {
            Q("YO3ABC", "80", Mode.FT4, "-05", "12"), Q("YO3ABC", "40", Mode.FT4, "+02", "15"),
            Q("YO3ABC", "80", Mode.FT4, "-05", "16"), Q("DL1ABC", "40", Mode.FT4, "-10", "4") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Points);
        Assert.Equal(3, r.Score);
    }

    [Fact] public void DigQsoParty_MembersOncePlusCountriesPerBand()
    {
        var e = E("DIGCW");
        Assert.Equal("599", e.SentExchange(1, Mode.CW));
        Assert.Equal("599 4321", E("DIGCW", member: "4321").SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "1234"), Q("DL2XYZ", "20", Mode.CW, "599"), Q("I2ABC", "20", Mode.CW, "599", "5678"),
            Q("DL1ABC", "40", Mode.CW, "599", "1234"), Q("K1AR", "20", Mode.CW, "599"), Q("DL2XYZ", "20", Mode.CW, "599") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(32, r.Points);       // 10 + 1 + 10 + 10 + 1
        Assert.Equal(6, r.Mults);         // soci 1234 5678; paesi 20: DL I K; 40: DL
        Assert.Equal(192, r.Score);
        var s = E("DIGSSB").Score(new[] { Q("DL1ABC", "20", Mode.SSB, "59", "1234") });
        Assert.Equal(20, s.Score);        // 10 × (1 socio + 1 paese)
    }

    [Fact] public void Ha3ns_SprintOnePointPerQso()
    {
        var e = E("HA3NS");
        Assert.Equal("599 NM", e.SentExchange(1, Mode.CW));
        Assert.Equal("599 123", E("HA3NS", member: "123").SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("HA3NU", "40", Mode.CW, "599", "123"), Q("HA3NU", "80", Mode.CW, "599", "123"),
            Q("DL1ABC", "40", Mode.CW, "599", "NM"), Q("HA3NU", "40", Mode.CW, "599", "123") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3, r.Score);
    }

    [Fact] public void LzSix_KilometresOncePerStation()
    {
        var e = E("LZ6M", loc: "JN70FQ");
        Assert.Equal("59 001 JN70FQ", e.SentExchange(1, Mode.SSB));
        var r = e.Score(new[] {
            Q("LZ1ABC", "6", Mode.CW, "599", "5", "KN22PR"), Q("I0ABC", "6", Mode.SSB, "59", "3", "JN61FW"),
            Q("LZ1ABC", "6", Mode.SSB, "59", "9", "KN22PR") });   // una volta sola, qualsiasi modo
        Assert.Equal(1, r.Dupes);
        Assert.Equal(927 + 218, r.Score);   // km IARU calcolati a mano dai centri dei locatori
        Assert.Equal("edi", Def("LZ6M").LogFormat);
    }

    [Fact] public void NrauBaltic_TwoPointsRegionsPerBand()
    {
        // solo paesi nordici e baltici: dal punto di vista di una stazione estone di Harju
        var e = E("NRAUBALTICCW", "ES5EP", prov: "HR");
        Assert.Equal("599 001 HR", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("LY4K", "80", Mode.CW, "599", "3", "KM"), Q("SM5ABC", "80", Mode.CW, "599", "5", "SL"), Q("DL1ABC", "80", Mode.CW, "599", "4"),
            Q("ES2MC", "80", Mode.CW, "599", "7", "HR"), Q("LY4K", "40", Mode.CW, "599", "9", "KM"), Q("SM5ABC", "80", Mode.CW, "599", "8", "SL") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(8, r.Points);        // 4 QSO nordico-baltici × 2; DL 0
        Assert.Equal(4, r.Mults);         // 80: KM SL HR; 40: KM
        Assert.Equal(32, r.Score);
        Assert.Equal(2, E("NRAUBALTICSSB", "OH2BH", prov: "UU").Score(new[] { Q("ES5EP", "40", Mode.SSB, "59", "1", "HR") }).Score);   // 2 punti × 1 regione
    }

    [Fact] public void OkDxRtty_BandPointsAndOkStations()
    {
        var e = E("OKDXRTTY");
        Assert.Equal("599 15", e.SentExchange(1, Mode.RTTY));
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "599", "14"), Q("OK1ABC", "20", Mode.RTTY, "599", "15"), Q("K1AR", "20", Mode.RTTY, "599", "5"),
            Q("UA3ABC", "20", Mode.RTTY, "599", "16"),   // RU/BY annullati: 0 punti, niente molt.
            Q("OK1ABC", "80", Mode.RTTY, "599", "15"), Q("JA1ABC", "80", Mode.RTTY, "599", "25"), Q("OK2XYZ", "20", Mode.RTTY, "599", "15") });
        Assert.Equal(14, r.Points);       // 20: 1+1+2+0+1; 80: 3+6
        Assert.Equal(8, r.Mults);         // DXCC 20: DL OK K; 80: OK JA; stazioni OK 20: OK1ABC OK2XYZ; 80: OK1ABC
        Assert.Equal(112, r.Score);
        // stazione OK: solo paesi DXCC
        var ok = E("OKDXRTTY", "OK1RCR").Score(new[] { Q("DL1ABC", "20", Mode.RTTY, "599", "14"), Q("OK2XYZ", "20", Mode.RTTY, "599", "15") });
        Assert.Equal(2, ok.Points); Assert.Equal(2, ok.Mults); Assert.Equal(4, ok.Score);
    }

    [Fact] public void WwPmc_PointsByPmcStatusAndRefsPerBandMode()
    {
        var e = E("WWPMC");
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("S50A", "20", Mode.CW, "599", "LJA"), Q("S50A", "20", Mode.SSB, "59", "LJA"), Q("DL1ABC", "20", Mode.CW, "599", "14"),
            Q("I2ABC", "40", Mode.CW, "599", "MIL"), Q("S50A", "20", Mode.CW, "599", "LJA") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(80, r.Points);       // non PMC: 25 con le PMC, 5 con le non PMC
        Assert.Equal(3, r.Mults);         // LJA 20 CW, LJA 20 SSB, MIL 40 CW
        Assert.Equal(240, r.Score);
        // stazione PMC (Roma): sigla al posto della zona, 10 con le altre PMC, 5 con le non PMC
        var p = E("WWPMC", "IK0ABC", member: "ROM");
        Assert.Equal("599 ROM", p.SentExchange(1, Mode.CW));
        var rp = p.Score(new[] { Q("S50A", "20", Mode.CW, "599", "LJA"), Q("DL1ABC", "20", Mode.CW, "599", "14") });
        Assert.Equal(15, rp.Points); Assert.Equal(1, rp.Mults); Assert.Equal(15, rp.Score);
    }

    [Fact] public void YoDxHf_ForeignAndYoStations()
    {
        var e = E("YODXHF");
        Assert.Equal("599 001", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("YO3ABC", "20", Mode.CW, "599", "BU"), Q("YO3ABC", "20", Mode.SSB, "59", "BU"), Q("DL1ABC", "20", Mode.CW, "599", "5"),
            Q("I2ABC", "20", Mode.CW, "599", "3"), Q("K1AR", "20", Mode.CW, "599", "12"), Q("LZ1ABC/MM", "20", Mode.CW, "599", "7"),
            Q("YO8XYZ", "40", Mode.CW, "599", "IS"), Q("YO3ABC", "20", Mode.CW, "599", "BU") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(35, r.Points);       // 8+8+2+1+4+4 (MM) +8
        Assert.Equal(7, r.Mults);         // 20: BU YO DL I K; 40: IS YO
        Assert.Equal(245, r.Score);
        var yo = E("YODXHF", "YO3ABC", prov: "BU");
        Assert.Equal("599 BU", yo.SentExchange(1, Mode.CW));
        var ry = yo.Score(new[] { Q("YO8XYZ", "20", Mode.CW, "599", "IS"), Q("DL1ABC", "20", Mode.CW, "599", "5"), Q("K1AR", "20", Mode.CW, "599", "9") });
        Assert.Equal(12, ry.Points);      // YO-YO 0, YO-EU 4, YO-DX 8
        Assert.Equal(3, ry.Mults);        // solo DXCC: YO DL K
        Assert.Equal(36, ry.Score);
    }

    [Fact] public void YuDx_ForeignAndYuStations()
    {
        var e = E("YUDX");
        var r = e.Score(new[] {
            Q("YU1ABC", "20", Mode.CW, "599", "BGD"), Q("YT1T", "20", Mode.SSB, "59", "SUM"), Q("DL1ABC", "20", Mode.CW, "599", "5"),
            Q("I2ABC", "20", Mode.CW, "599", "3"), Q("JA1ABC", "20", Mode.CW, "599", "3"), Q("YU1ABC", "40", Mode.CW, "599", "BGD") });
        Assert.Equal(37, r.Points);       // 10+10+2+1+4+10
        Assert.Equal(8, r.Mults);         // 20: BGD SUM YU DL I JA; 40: BGD YU
        Assert.Equal(296, r.Score);
        var yu = E("YUDX", "YU1ABC", prov: "BGD");
        Assert.Equal("599 BGD", yu.SentExchange(1, Mode.CW));
        var ry = yu.Score(new[] { Q("YT1T", "20", Mode.CW, "599", "SUM"), Q("DL1ABC", "20", Mode.CW, "599", "5") });
        Assert.Equal(3, ry.Points); Assert.Equal(2, ry.Mults); Assert.Equal(6, ry.Score);
    }

    [Fact] public void ProCw_WpxPerBandWithoutOwnCountry()
    {
        var e = E("PROCW");
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.CW, "599", "1"), Q("DL2XYZ", "20", Mode.CW, "599", "2"), Q("DJ1AA", "20", Mode.CW, "599", "3"),
            Q("I2ABC", "20", Mode.CW, "599", "4"), Q("IK0XYZ", "20", Mode.CW, "599", "5"), Q("DL1ABC", "40", Mode.CW, "599", "6"),
            Q("DL1ABC", "20", Mode.CW, "599", "7") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(10, r.Points);       // DL/DJ 2, italiani 1
        Assert.Equal(4, r.Mults);         // 20: DL1 DL2 DJ1; 40: DL1 (I2, IK0 esclusi)
        Assert.Equal(40, r.Score);
    }

    [Fact] public void ProDigi_ThreeModesPerBandMultsPerBand()
    {
        var e = E("PRODIGI");
        var r = e.Score(new[] {
            Q("DL1ABC", "20", Mode.RTTY, "599", "1"), Q("DL1ABC", "20", Mode.PSK, "599", "2"), Q("DL1ABC", "20", Mode.FT4, "599", "3"),
            Q("DL1ABC", "20", Mode.RTTY, "599", "4"), Q("I2ABC", "20", Mode.RTTY, "599", "5"), Q("K1AR", "40", Mode.PSK, "599", "6") });
        Assert.Equal(1, r.Dupes);
        Assert.Equal(9, r.Points);        // 2+2+2+1+2
        Assert.Equal(2, r.Mults);         // 20: DL1 (una volta per banda); 40: K1
        Assert.Equal(18, r.Score);
        Assert.Equal("PK", Def("PRODIGI").CabrilloModes["PSK"]);
        Assert.Equal("RY", Def("PRODIGI").CabrilloModes["RTTY"]);
    }
}
