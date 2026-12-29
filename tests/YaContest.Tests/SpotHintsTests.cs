// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

public class SpotHintsTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));

    // piccolo estratto nel formato di groups.json / dxcc_matches_one_iota.json di iota-world.org (i file veri non sono inclusi)
    const string Groups = """
        [{"refno":"EU-005","name":"Great Britain","dxcc_num":"223,294,279","latitude_max":"58.75","latitude_min":"49.75","longitude_max":"1.75","longitude_min":"-6.25"},
         {"refno":"EU-017","name":"Eolie (Aeolian) Islands","dxcc_num":"248","latitude_max":"38.75","latitude_min":"38.25","longitude_max":"15.25","longitude_min":"14.25"},
         {"refno":"EU-024","name":"Sardinia","dxcc_num":"225","latitude_max":"41.5","latitude_min":"38.75","longitude_max":"10","longitude_min":"8"},
         {"refno":"EU-025","name":"Sicily","dxcc_num":"248","latitude_max":"38.5","latitude_min":"36.5","longitude_max":"15.75","longitude_min":"12.25"},
         {"refno":"EU-123","name":"Isle of X Group","dxcc_num":"279","latitude_max":"60","latitude_min":"59","longitude_max":"-1","longitude_min":"-2"},
         {"refno":"OC-146","name":"Ternate Islands","dxcc_num":"327","latitude_max":"1","latitude_min":"0","longitude_max":"128","longitude_min":"127"}]
        """;
    const string OneIota = """[{"dxcc_num":"223","refno":"EU-005"},{"dxcc_num":"225","refno":"EU-024"}]""";
    static readonly Iota Db = Iota.Parse(Groups, OneIota);

    static int Dxcc(string call)
    {
        var m = Cty.Lookup(call);
        var e = m == null ? null : Lists.Get("dxcc_adif", m.Entity.MainPrefix);
        return e != null && int.TryParse(e.Extra[0], out var n) ? n : 0;
    }
    static string DxccName(int n) => n switch { 248 => "Italy", 223 => "England", 225 => "Sardinia", 279 => "Scotland", _ => "" };

    [Theory]
    [InlineData("IOTA EU-123", "EU-123")]
    [InlineData("EU123", "EU-123")]
    [InlineData("EU-123 Isle of X", "EU-123")]
    [InlineData("iota eu-5", "EU-005")]
    [InlineData("IOTA EU 17 CQ TEST", "EU-017")]
    [InlineData("QSL via M0OXO IOTA:OC-146", "OC-146")]
    [InlineData("CQ TEST EU-005", "EU-005")]
    [InlineData("NA-001 up 2", "NA-001")]
    [InlineData("tnx QSO! OC146 pse QSL", "OC-146")]
    [InlineData("EU-017, Lipari", "EU-017")]
    [InlineData("IOTA #AS-007 big pileup", "AS-007")]
    [InlineData("AF-004 + AF-004 again", "AF-004")]
    public void Iota_FromComment(string comment, string expected) => Assert.Equal(expected, SpotHints.FindIota(comment));

    [Theory]
    [InlineData("EU-0")]
    [InlineData("AS-1234")]
    [InlineData("SA-12345")]
    [InlineData("14025")]
    [InlineData("EU 14.025")]
    [InlineData("NA 599")]
    [InlineData("UP 5")]
    [InlineData("CQ EU")]
    [InlineData("OC-000")]
    [InlineData("IOTA EU-000")]
    [InlineData("EU-005 EU-123")]        // due riferimenti senza la parola IOTA: ambiguo
    [InlineData("TNX QSO 73")]
    [InlineData("EU1234")]
    [InlineData("EU-12.5")]
    [InlineData("loc JN61FW 5NN")]
    [InlineData("")]
    [InlineData("DXEU-123")]
    public void Iota_NotInComment(string comment) => Assert.Null(SpotHints.FindIota(comment));

    [Fact]
    public void Iota_WithList_OnlyExistingRefs()
    {
        Assert.Equal("EU-123", SpotHints.FindIota("IOTA EU-123", Db));
        Assert.Null(SpotHints.FindIota("IOTA EU-999", Db));
        Assert.Equal("EU-005", SpotHints.FindIota("EU-999 or EU-005", Db));   // quello che non esiste non conta
    }

    [Theory]
    [InlineData("JN61FW 59 QSB", false, "JN61FW")]
    [InlineData("TR JN61FW", true, "JN61")]
    [InlineData("IO91<ES>JN70", true, "JN70")]
    [InlineData("JO62QM<TR>JN61FW", false, "JN61FW")]
    [InlineData("CQ59 up", true, null)]
    [InlineData("JN61 ES", false, null)]              // 4 caratteri dove ne servono 6
    [InlineData("JN61FW JN70AA", false, null)]        // due locatori senza propagazione: ambiguo
    [InlineData("14074 FT8 -12dB", true, null)]
    public void Locator_FromComment(string comment, bool four, string? expected) => Assert.Equal(expected, SpotHints.FindLocator(comment, four));

    [Fact]
    public void Locator_SpotterLocatorDiscarded() =>
        Assert.Equal("JN70FQ", SpotHints.FindLocator("JN61FW JN70FQ", false, l => l == "JN61FW"));

    [Theory]
    [InlineData("Z14", false, 14)]
    [InlineData("zone 14 CQ", false, 14)]
    [InlineData("CQZ 5", false, 5)]
    [InlineData("CQ ZONE 40", false, 40)]
    [InlineData("Z45", false, null)]
    [InlineData("ZS6ABC", false, null)]
    [InlineData("ITU 28", true, 28)]
    [InlineData("Z14", true, null)]
    [InlineData("14025 CQ", false, null)]
    public void Zone_FromComment(string comment, bool itu, int? expected) => Assert.Equal(expected, SpotHints.FindZone(comment, itu));

    [Theory]
    [InlineData("PROV NA", "it_prov", "NA")]
    [InlineData("tnx BO 5nn", "it_prov", "BO")]
    [InlineData("NA", "it_prov", null)]                // parola comune (continente), senza parola chiave non vale
    [InlineData("BO MI", "it_prov", null)]             // due province: ambiguo
    [InlineData("CQ TEST OH", "us_states", "OH")]
    [InlineData("IN up 2", "us_states", null)]
    [InlineData("STATE IN", "us_states", "IN")]
    [InlineData("599 14", "us_states", null)]
    public void ListCode_FromComment(string comment, string list, string? expected)
    {
        var kw = new[] { "PROV", "STATE" };
        Assert.Equal(expected, SpotHints.FindListCode(comment, list, Lists, kw));
    }

    [Fact]
    public void Dok_ByKeyword()
    {
        var fields = new List<ExchangeField> { new() { Id = "rst", Kind = "rst" }, new() { Id = "dok", Kind = "text", Label = "DOK" } };
        Assert.Equal(new[] { "", "P03" }, SpotHints.Extract("CQ WAG DOK P03", "DL1ABC", fields, Lists));
        Assert.Equal(new[] { "", "" }, SpotHints.Extract("CQ WAG P03", "DL1ABC", fields, Lists));
    }

    [Fact]
    public void Extract_ItuZoneTextField()
    {
        var e = new ScoringEngine(Def("IARUHF"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal(new[] { "", "28" }, SpotHints.Extract("CQ ITU 28", "DL1ABC", e.FieldsFor("DL1ABC"), Lists));
    }

    [Fact]
    public void Extract_IotaContestFields()
    {
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var f = e.FieldsFor("GM3ABC");
        var v = SpotHints.Extract("CQ IOTA EU-123 Isle of X", "GM3ABC", f, Lists, Db);
        Assert.Equal(new[] { "", "", "EU-123" }, v);
    }

    [Fact]
    public void Spot_WithIotaComment_IsNewMult_ThenWorked()
    {
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var log = new List<Qso>();
        var exch = SpotHints.Extract("IOTA EU-123", "GM3ABC", e.FieldsFor("GM3ABC"), Lists, Db);
        var cand = new Qso { Call = "GM3ABC", Band = "20", Mode = Mode.CW, RcvdExch = exch, TimeUtc = DateTime.UtcNow };
        Assert.Contains("IOTA EU-123", e.Evaluate(cand, log).NewMults);
        // senza il commento non si sa che è un'isola: nessun moltiplicatore
        Assert.Empty(e.Evaluate(new Qso { Call = "GM3ABC", Band = "20", Mode = Mode.CW, RcvdExch = Array.Empty<string>(), TimeUtc = DateTime.UtcNow }, log).NewMults);
        log.Add(new Qso { Call = "MM0XYZ", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "001", "EU123" }, TimeUtc = DateTime.UtcNow.AddMinutes(-5) });
        Assert.Empty(e.Evaluate(cand, log).NewMults);                 // EU-123 già lavorata in CW su 20 m
        cand.Mode = Mode.SSB;
        Assert.Contains("IOTA EU-123", e.Evaluate(cand, log).NewMults); // in SSB è ancora un moltiplicatore
    }

    // ------------------------------------------------------------------ nome del gruppo e avvisi

    [Fact]
    public void GroupName_Lookup()
    {
        var a = new IotaAdvisor(Db, Dxcc, DxccName);
        Assert.Equal("EU-017 · Eolie (Aeolian) Islands", a.Describe("eu17"));
        Assert.Equal("EU-005 · Great Britain", a.Describe("EU005"));
        Assert.Equal("EU-999 · non è nell'elenco IOTA", a.Describe("EU-999"));
        Assert.Null(a.Describe("599"));
        Assert.Equal("EU-017", new IotaAdvisor(null, Dxcc).Describe("EU-017"));   // senza elenco: solo il riferimento
    }

    [Fact]
    public void Expected_FromLogHistorySpotDxcc()
    {
        var a = new IotaAdvisor(Db, Dxcc, DxccName);
        Assert.Equal(new IotaExpectation("EU-017", "log"), a.Expected("IH9ABC", "eu17", "EU-025"));
        Assert.Equal(new IotaExpectation("EU-025", "call history"), a.Expected("IT9ABC", null, "EU025"));
        Assert.Equal(new IotaExpectation("EU-123", "spot del cluster"), a.Expected("GM3ABC", null, null, "EU-123"));
        Assert.Equal(new IotaExpectation("EU-005", "DXCC"), a.Expected("G3ABC", null, null));
        Assert.Equal(new IotaExpectation("EU-024", "DXCC"), a.Expected("IS0ABC", null, null));
        Assert.Null(a.Expected("IK8ABC", null, null));          // Italia: più gruppi IOTA
        Assert.Null(new IotaAdvisor(null, Dxcc).Expected("G3ABC", null, null));
    }

    [Fact]
    public void Warnings_Mismatch()
    {
        var a = new IotaAdvisor(Db, Dxcc, DxccName);
        Assert.Empty(a.Warnings("G3ABC", "EU-005", a.Expected("G3ABC", null, null)));
        Assert.Empty(a.Warnings("G3ABC", "", null));
        Assert.Contains(a.Warnings("G3ABC", "EU-123", a.Expected("G3ABC", null, null)), w => w.Contains("risulta EU-005") && w.Contains("ricevuto EU-123"));
        Assert.Contains(a.Warnings("IK8ABC", "EU-999", null), w => w.Contains("non esiste"));
        Assert.Contains(a.Warnings("IK8ABC", "EU-005", null), w => w.Contains("altro paese DXCC") && w.Contains("England"));
        Assert.Empty(a.Warnings("IT9ABC", "EU-025", null));       // Sicilia: stesso DXCC dell'Italia
        Assert.Empty(a.Warnings("MM0ABC", "EU-005", null));       // Gran Bretagna: Inghilterra, Galles e Scozia
        Assert.Equal(new[] { 223, 294, 279 }, Db.Get("EU-005")!.AllDxcc);
        Assert.Contains(a.Warnings("IK8ABC", "EU-0", null), w => w.Contains("non è un riferimento IOTA"));
        Assert.Empty(new IotaAdvisor(null, Dxcc).Warnings("IK8ABC", "EU-999", null));   // senza elenco non si sa
    }

    [Fact]
    public void DxccAdif_List()
    {
        Assert.Equal(248, Dxcc("IK8ABC"));
        Assert.Equal(248, Dxcc("IT9ABC"));
        Assert.Equal(225, Dxcc("IS0ABC"));
        Assert.Equal(291, Dxcc("W1AW"));
        Assert.Equal(223, Dxcc("G3ABC"));
    }

    // ------------------------------------------------------------------ moltiplicatore nell'altro modo

    [Fact]
    public void OtherMode_IotaWorkedInCwMissingInSsb()
    {
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var log = new List<Qso> { new() { Call = "G3ABC", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "012", "EU-005" }, TimeUtc = DateTime.UtcNow.AddMinutes(-3) } };
        var cand = new Qso { Call = "G4XYZ", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "", "", "EU005" }, TimeUtc = DateTime.UtcNow };
        var om = e.OtherModeMults(cand, log);
        var o = Assert.Single(om);
        Assert.Equal("IOTA EU-005 lavorata in CW su 20 m, manca in SSB", o.Message);
        Assert.Equal(new[] { "CW" }, o.WorkedModes);
        Assert.Equal(new[] { "PH" }, o.MissingModes);
        cand.Mode = Mode.SSB;   // stesso avviso anche dall'SSB (lì è un moltiplicatore nuovo)
        Assert.Single(e.OtherModeMults(cand, log));
        cand.Band = "40";       // sui 40 m non è lavorata in nessun modo
        Assert.Empty(e.OtherModeMults(cand, log));
        log.Add(new Qso { Call = "G3ABC", Band = "20", Mode = Mode.SSB, RcvdExch = new[] { "59", "013", "EU-005" }, TimeUtc = DateTime.UtcNow.AddMinutes(-1) });
        cand.Band = "20";
        Assert.Empty(e.OtherModeMults(cand, log));   // lavorata in entrambi i modi
    }

    [Fact]
    public void OtherMode_NotForPerBandMults()
    {
        // IARU HF: CW e SSB, zone per banda (non per modo): nessun avviso
        var e = new ScoringEngine(Def("IARUHF"), new StationInfo { Call = "IK8ABC" }, Cty);
        var log = new List<Qso> { new() { Call = "DL1ABC", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "28" }, TimeUtc = DateTime.UtcNow } };
        Assert.Empty(e.OtherModeMults(new Qso { Call = "DL2XYZ", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "28" }, TimeUtc = DateTime.UtcNow }, log));
    }

    [Fact]
    public void OtherMode_AfterScore_UsesState()
    {
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var log = new List<Qso> { new() { Call = "IT9AAA", Band = "15", Mode = Mode.SSB, RcvdExch = new[] { "59", "001", "EU-025" }, TimeUtc = DateTime.UtcNow.AddMinutes(-3) } };
        e.Score(log);
        var om = e.OtherModeMults(new Qso { Call = "IT9BBB", Band = "15", Mode = Mode.SSB, RcvdExch = new[] { "", "", "EU-025" }, TimeUtc = DateTime.UtcNow }, log);
        Assert.Equal("IOTA EU-025 lavorata in SSB su 15 m, manca in CW", Assert.Single(om).Message);
    }

    [Fact]
    public void Island_ShortRefTypedByHand_Is15Points()
    {
        // "EU5" scritto a mano vale come EU-005: stazione da isola, 15 punti (prima 2, come un QSO con un non-isola)
        var e = new ScoringEngine(Def("IOTA"), new StationInfo { Call = "IK8ABC" }, Cty);
        var ev = e.Evaluate(new Qso { Call = "G3ABC", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "001", "EU5" }, TimeUtc = DateTime.UtcNow }, new List<Qso>());
        Assert.Equal(15, ev.Points);
    }
}
