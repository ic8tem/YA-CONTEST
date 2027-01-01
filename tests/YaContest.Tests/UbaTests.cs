// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>Contest UBA (Belgio): sezioni fuori elenco accettate con avviso, elenco UE del regolamento, prefissi belgi come nel WPX,
/// contest riservati a un paese in grigio nella scelta del contest (regolamenti UBA verificati il 2026-12-22).</summary>
public class UbaTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, params string[] x) => new() { Call = call, Band = band, Mode = Mode.CW, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Theory]
    [InlineData("OR50UBA", "OR50")]
    [InlineData("OS0S", "OS0")]
    [InlineData("OP0LE", "OP0")]
    [InlineData("OQ5M", "OQ5")]
    [InlineData("ON4UBA", "ON4")]
    [InlineData("OO5AB", "OO5")]
    [InlineData("OT6A", "OT6")]
    [InlineData("ON4ABC/P", "ON4")]
    public void BelgianPrefix_IsWpx(string call, string pfx) => Assert.Equal(pfx, Wpx.Prefix(call));

    [Fact] public void UbaDx_SpecialCallsAreOwnPrefixMults()
    {
        var e = new ScoringEngine(Def("UBADXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var r = e.Score(new[] {
            Q("ON4ABC", "20", "599", "001", "XXX"), Q("OR50UBA", "20", "599", "002", "XXX"), Q("OS0S", "20", "599", "003", "XXX"),
            Q("ON5XY", "20", "599", "004", "XXX") });   // ON4 OR50 OS0 ON5 = 4 prefissi, XXX non vale
        Assert.Equal(40, r.Points);
        Assert.Equal(4, r.Mults);
        var mv = e.MultValuesOf(Q("OR50UBA", "15", "599", "005", "ACC"));
        Assert.Contains(mv, m => m.Id == "onpfx" && m.Value == "OR50");
        Assert.Contains(mv, m => m.Id == "sec" && m.Value == "ACC");
    }

    [Theory]
    [InlineData("UBADXCW")]
    [InlineData("UBADXSSB")]
    public void UbaDx_EuListIsTheRulesList(string id)
    {
        // elenco del regolamento UBA DX 2027 (paesi DXCC dell'UE al momento del contest)
        var rules = "5B 9A 9H CT CT3 CU DL EA EA6 EA8 EI ES F FG FM FR FY HA I IS LX LY LZ OE OH OH0 OJ0 OK OM OZ PA S5 SM SP SV SV5 SV9 SV/A TK YL YO"
            .Split(' ');
        var ue = Def(id).StationTypes["UE"].Countries;
        // in più solo le entità solo-WAE che per il DXCC sono Italia e Austria (cty.dat le distingue)
        var extra = ue.Where(c => !rules.Contains(c, StringComparer.OrdinalIgnoreCase)).OrderBy(c => c, StringComparer.Ordinal).ToList();
        Assert.Equal(new[] { "4U1V", "IG9", "IT9" }, extra);
        Assert.All(rules, c => Assert.Contains(c, ue, StringComparer.OrdinalIgnoreCase));
        // Sicilia: 3 punti e moltiplicatore UE «I» (non un paese a parte)
        var e = new ScoringEngine(Def(id), new StationInfo { Call = "K1AR" }, Cty);
        var log = new[] { Q("IT9ABC", "20", "599", "001"), Q("I2XYZ", "20", "599", "002"), Q("SV9ABC", "20", "599", "003"), Q("HB9ABC", "20", "599", "004") };
        foreach (var q in log) q.Mode = id == "UBADXSSB" ? Mode.SSB : Mode.CW;
        var r = e.Score(log);
        Assert.Equal(3 + 3 + 3 + 1, r.Points);
        Assert.Equal(2, r.Mults);   // I, SV9 (HB non è UE)
    }

    [Fact] public void UbaSections_MatchOfficialList()
    {
        var official = ("AAA CLR HCC MTT OST TOR ACC CPN HOB MWV PHI TRA ALT CRD HRT NBT RAC TRC ARA DNZ IPR NLB RAF TWS ARC DRC KSD NMR RAM UBA "
            + "ATH DST KTK NNV RAT VHF ATO EKO LGE NOK RBO WLD BDX ERA LIR NOL RCA WRA BLW GBN LLV OBR RCN WRC BRC GBX LUS ODE REM WTO "
            + "BSE GDV LVN ONZ RST XXX BTS GNT MCL ORA RSX ZLB BXE GTM MLB OSA SNW ZLZ CDZ HAC MNS OSB TLS ZTM").Split(' ');
        Assert.Equal(official.OrderBy(x => x, StringComparer.Ordinal), Lists.Codes("uba_sections").OrderBy(x => x, StringComparer.Ordinal));
    }

    [Fact] public void UbaDx_SectionNotInList_AcceptedWithWarning()
    {
        var e = new ScoringEngine(Def("UBADXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        var vals = new[] { "599", "001", "QQQ" };
        var f = e.FieldsFor("ON4ABC", vals);
        Assert.True(f.Single(x => x.Id == "sec").ListWarnOnly);
        Assert.Equal(new[] { "sezione QQQ non in elenco" }, RiskyQsos.OffListWarnings(f, vals, Lists));
        Assert.Empty(RiskyQsos.OffListWarnings(f, new[] { "599", "001", "XXX" }, Lists));   // XXX è in elenco: niente avviso
        Assert.Empty(RiskyQsos.OffListWarnings(f, new[] { "599", "001", "ACC" }, Lists));

        var log = new List<Qso> { Q("ON4ABC", "20", "599", "001", "QQQ"), Q("ON5XY", "20", "599", "002", "XXX"), Q("ON6AB", "20", "599", "003", "LGE") };
        var risky = RiskyQsos.Find(e, log, c => true, null, Lists);
        var one = Assert.Single(risky);
        Assert.Equal("ON4ABC", one.Q.Call);
        Assert.Contains("sezione QQQ non in elenco", one.Reasons);
        Assert.Empty(RiskyQsos.Find(e, log, c => true));   // senza elenchi nessun avviso
        Assert.DoesNotContain(e.MultValuesOf(log[1]), m => m.Id == "sec");   // XXX: nessun moltiplicatore
    }

    [Fact] public void Eligibility_GreysOutOtherCountries()
    {
        var d = new ContestDefinition { EligibleCountries = { "ON" }, EligibleLabel = "solo stazioni in Belgio" };
        Assert.Equal("solo stazioni in Belgio", d.NotEligibleReason("I", "EU"));
        Assert.Null(d.NotEligibleReason("ON", "EU"));
        Assert.Null(d.NotEligibleReason("", ""));          // paese sconosciuto: non si mette in grigio
        Assert.Null(new ContestDefinition().NotEligibleReason("I", "EU"));
        var it = new ContestDefinition { EligibleCountries = { "I", "IS" } };
        Assert.Null(it.NotEligibleReason("IT9", "EU"));     // Sicilia (entità solo WAE) = Italia
        var na = new ContestDefinition { EligibleContinents = { "NA" } };
        Assert.Null(na.NotEligibleReason("K", "NA"));
        Assert.Equal("solo stazioni di NA", na.NotEligibleReason("I", "EU"));
    }

    [Theory]
    [InlineData("ARI4080", "IK8ABC", true)]
    [InlineData("DARCVUS", "IK8ABC", false)]
    [InlineData("DARCVUS", "DL1ABC", true)]
    [InlineData("ARRLSSCW", "IK8ABC", false)]
    [InlineData("ARRLSSSSB", "KH6ABC", true)]
    [InlineData("ARRLFD", "IK8ABC", false)]
    [InlineData("ARRLFD", "PY2ABC", true)]
    [InlineData("ARRLFD", "KH6ABC", true)]
    [InlineData("BALKANHF", "LZ1ABC", true)]
    [InlineData("BALKANHF", "IK8ABC", false)]
    [InlineData("ARRL10G", "W1AW", true)]
    [InlineData("UBADXCW", "IK8ABC", true)]       // aperto a tutti
    [InlineData("UBASPRINGVHF", "IK8ABC", true)]  // anche gli stranieri hanno la loro classifica
    [InlineData("ARRLSCR", "IK8ABC", true)]       // tutti collegano tutti
    public void Eligibility_InDefinitions(string id, string myCall, bool ok)
    {
        var m = Cty.Lookup(myCall)!;
        Assert.Equal(ok, Def(id).NotEligibleReason(m.Entity.MainPrefix, m.Continent) == null);
    }
}
