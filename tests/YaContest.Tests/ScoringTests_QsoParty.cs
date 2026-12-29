// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>QSO party degli stati USA e delle province canadesi (data/contests/QP_*.json, elenchi data/lists/qp_*.csv),
/// visti da una stazione DX italiana che lavora le stazioni "in-state"; regolamenti ufficiali verificati il 2026-12-20.</summary>
public class ScoringTests_QsoParty
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    public static IEnumerable<object[]> AllQsoParties() =>
        Directory.GetFiles(Path.Combine(Root, "data", "contests"), "QP_*.json").Select(f => new object[] { Path.GetFileNameWithoutExtension(f) }).OrderBy(x => (string)x[0]);

    /// <summary>Scambio ricevuto: RST, progressivo e QTH (contea, stato o "DX") nell'ordine dei campi della definizione.</summary>
    static string[] Exch(ContestDefinition d, Mode m, string qth) =>
        d.RcvdFor(new[] { "*" }).Select(f => f.Kind switch { "rst" => m is Mode.SSB ? "59" : "599", "serial" => "12", _ => qth }).ToArray();

    static Mode FirstMode(ContestDefinition d) => d.Modes.Contains("CW") ? Mode.CW : d.Modes.Contains("SSB") ? Mode.SSB : Mode.RTTY;

    [Theory, MemberData(nameof(AllQsoParties))]
    public void QsoParty_DxStationScoresCounties(string id)
    {
        var d = Def(id);
        Assert.Equal(id, d.Id);
        Assert.False(string.IsNullOrWhiteSpace(d.Cabrillo));
        Assert.StartsWith("http", d.RulesUrl);
        var inType = d.StationTypes["IN"];
        Assert.NotEmpty(inType.MyStates);
        // l'elenco delle contee esiste e ogni sigla rende "in-state" la stazione che la passa
        var list = d.RcvdFor(new[] { "*" }).Single(f => f.Id == "qth").List!;
        var codes = Lists.Codes(list).OrderBy(c => c, StringComparer.Ordinal).ToList();
        Assert.True(codes.Count >= 3, $"{list}: {codes.Count} sigle");
        foreach (var c in codes) Assert.Matches(new Regex(inType.Regex!, RegexOptions.IgnoreCase), c);

        var m = FirstMode(d); var band = d.Bands.Contains("20") ? "20" : d.Bands[0];
        var e = new ScoringEngine(d, new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.DoesNotContain("IN", e.MyTypes);
        var r = e.Score(new[] {
            Q("W1AW", band, m, Exch(d, m, codes[0])),
            Q("K1AR", band, m, Exch(d, m, codes[1])),
            Q("N1MM", band, m, Exch(d, m, codes[1])),
            Q("W1AW", band, m, Exch(d, m, codes[0])),    // doppio
            Q("DL1ABC", band, m, Exch(d, m, "DX")),     // DX con DX: niente punti
        });
        Assert.Equal(1, r.Dupes);
        Assert.True(r.Points > 0, $"{id}: punti {r.Points}");
        var log = r.Points;
        Assert.Equal(2, r.MultsById["cty"]);            // due contee diverse
        Assert.True(r.Score >= r.Points * 2, $"{id}: {r.Formula}");
        // la stazione in-state invia la contea
        var me = new StationInfo { Call = "K1ABC", State = inType.MyStates[0], Province = codes[0] };
        var inState = new ScoringEngine(d, me, Cty);
        Assert.Equal("IN", inState.MyTypes[0]);
        Assert.EndsWith(codes[0], inState.SentExchange(1, m));
    }

    [Fact] public void California_SerialCountyThreePointsCountiesOnce()
    {
        var e = new ScoringEngine(Def("QP_CA"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("001 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("N6RO", "20", Mode.CW, "15", "ALAM"), Q("N6RO", "20", Mode.SSB, "40", "ALAM"),   // stesso modo no, altro modo sì
            Q("N6RO", "40", Mode.CW, "77", "ALAM"), Q("K6XX", "15", Mode.CW, "3", "SCRU"),
            Q("N6RO", "20", Mode.CW, "99", "ALAM"),                                           // doppio
            Q("W1AW", "20", Mode.CW, "5", "CT") });                                           // non-CA con non-CA: 0
        Assert.Equal(1, r.Dupes);
        Assert.Equal(4 * 3, r.Points);
        Assert.Equal(2, r.Mults);           // ALAM e SCRU, una volta sola
        Assert.Equal(24, r.Score);
        // stazione in California: stati, province e la California con la prima contea; i DX solo punti
        var ca = new ScoringEngine(Def("QP_CA"), new StationInfo { Call = "N6RO", State = "CA", Province = "ALAM" }, Cty);
        Assert.Equal("001 ALAM", ca.SentExchange(1, Mode.CW));
        var r2 = ca.Score(new[] { Q("W1AW", "20", Mode.CW, "5", "CT"), Q("VE3XYZ", "20", Mode.CW, "8", "ON"), Q("K6XX", "20", Mode.CW, "3", "SCRU"),
                                  Q("IK8ABC", "20", Mode.CW, "1", "DX") });
        Assert.Equal(12, r2.Points);
        Assert.Equal(3, r2.Mults);          // CT, ON + CA (con la prima contea); le contee non sono moltiplicatori per chi è in CA
    }

    [Fact] public void Florida_MultsPerModeAndPowerFactor()
    {
        var e = new ScoringEngine(Def("QP_FL"), new StationInfo { Call = "IK8ABC", PowerW = 100 }, Cty);
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K4AB", "20", Mode.CW, "599", "DUV"), Q("K4AB", "40", Mode.CW, "599", "DUV"),   // stessa contea, altra banda: punti, non moltiplicatore
            Q("K4AB", "20", Mode.SSB, "59", "DUV"),                                          // altro modo: nuovo moltiplicatore
            Q("W4XY", "15", Mode.SSB, "59", "DAD") });
        Assert.Equal(2 + 2 + 1 + 1, r.Points);
        Assert.Equal(3, r.Mults);           // CW: DUV; SSB: DUV, DAD
        Assert.Equal(6 * 3 * 2, r.Score);   // ×2 fino a 100 W
    }
    [Fact] public void Tennessee_MultsPerBandAndBonusStationAfterMults()
    {
        var e = new ScoringEngine(Def("QP_TN"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W4AAA", "20", Mode.CW, "599", "DAVI"), Q("W4AAA", "20", Mode.RTTY, "599", "DAVI"),   // CW e digitale separati: 2 QSO, 1 moltiplicatore
            Q("W4AAA", "40", Mode.CW, "599", "DAVI"),                                              // altra banda: nuovo moltiplicatore
            Q("K4TCG", "20", Mode.CW, "599", "WILS"), Q("K4TCG", "20", Mode.SSB, "59", "WILS"),     // bonus 100 per banda e modo
            Q("K4TCG", "20", Mode.SSB, "59", "WILS") });                                           // doppio: niente bonus
        Assert.Equal(1, r.Dupes);
        Assert.Equal(5 * 3, r.Points);
        Assert.Equal(3, r.Mults);           // 20 m: DAVI, WILS; 40 m: DAVI (il bonus ha peso 0)
        Assert.Equal(200, r.Bonus);
        Assert.Equal(15 * 3 + 200, r.Score);
    }

    [Fact] public void Missouri_BonusStationsOnceAndDaytime8040Bonus()
    {
        var e = new ScoringEngine(Def("QP_MO"), new StationInfo { Call = "IK8ABC" }, Cty);
        var day = new DateTime(2026, 4, 11, 15, 0, 0, DateTimeKind.Utc);
        Qso At(Qso q, int min) { q.TimeUtc = day.AddMinutes(min); return q; }
        var r = e.Score(new[] {
            At(Q("W0MA", "40", Mode.CW, "599", "SLC"), 0), At(Q("W0MA", "20", Mode.CW, "599", "SLC"), 1),  // W0MA: 100 una volta sola; 40 m di giorno: +1
            At(Q("K0GQ", "80", Mode.SSB, "59", "JAC"), 2),                                               // K0GQ: 100; 80 m di giorno: +1
            At(Q("N0AB", "40", Mode.CW, "599", "BOO"), 9 * 60) });                                       // 00:00Z: niente bonus orario
        Assert.Equal(2 + 2 + 1 + 2, r.Points);
        Assert.Equal(3, r.Mults);           // SLC, JAC, BOO
        Assert.Equal(100 + 100 + 2, r.Bonus);
        Assert.Equal(7 * 3 + 202, r.Score);
    }
}
