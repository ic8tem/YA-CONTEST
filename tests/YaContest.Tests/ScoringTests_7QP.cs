// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>7th Call Area QSO Party (data/contests/QP_7QP.json, elenco data/lists/qp_7qp.csv): regolamento 2026 e sigle delle contee
/// lette dal sito ufficiale http://7qp.org il 2026-12-20; punteggi calcolati a mano.</summary>
public class ScoringTests_7QP
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ContestDefinition Def() => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", "QP_7QP.json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;

    [Fact] public void Qp7_CountyListOfficial259()
    {
        var codes = Lists.Codes("qp_7qp");
        Assert.Equal(259, codes.Count);
        foreach (var (st, n) in new[] { ("AZ", 15), ("ID", 44), ("MT", 56), ("NV", 17), ("OR", 36), ("UT", 29), ("WA", 39), ("WY", 23) })
            Assert.Equal(n, codes.Count(c => c.StartsWith(st)));
        Assert.Contains("AZMCP", codes);   // Maricopa, Arizona
        Assert.Contains("ORDES", codes);   // Deschutes, Oregon (esempio del regolamento)
        Assert.Contains("WYNAT", codes);   // Natrona, Wyoming
    }

    [Fact] public void Qp7_AzmcpIsAMultiplierForDx()
    {
        var e = new ScoringEngine(Def(), new StationInfo { Call = "IK8ABC" }, Cty);
        var q = Q("K7ABC", "20", Mode.CW, "599", "AZMCP");
        var r = e.Score(new[] { q });
        Assert.Equal(3, r.Points);
        Assert.Equal(1, r.MultsById["cty"]);
        Assert.Contains(q.NewMults, m => m.EndsWith("AZMCP"));
        Assert.Equal(3, r.Score);
    }

    [Fact] public void Qp7_DxStationWorksSeventhArea()
    {
        var e = new ScoringEngine(Def(), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.DoesNotContain("IN", e.MyTypes);
        Assert.Equal("599 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K7ABC", "20", Mode.CW, "599", "AZMCP"),     // 3
            Q("K7ABC", "20", Mode.SSB, "59", "AZMCP"),     // altro modo: 2
            Q("K7ABC", "40", Mode.CW, "599", "AZMCP"),     // altra banda: 3
            Q("W7XYZ", "20", Mode.RTTY, "599", "ORDES"),   // digitale: 4
            Q("K7ABC", "20", Mode.CW, "599", "AZMCP"),     // doppio
            Q("W1AW", "20", Mode.CW, "599", "CT") });      // non-7 con non-7: 0
        Assert.Equal(1, r.Dupes);
        Assert.Equal(3 + 2 + 3 + 4, r.Points);
        Assert.Equal(2, r.Mults);                          // AZMCP e ORDES, una volta sola
        Assert.Equal(24, r.Score);
    }

    [Fact] public void Qp7_SeventhAreaStationWorksEveryone()
    {
        var e = new ScoringEngine(Def(), new StationInfo { Call = "K7XYZ", State = "AZ", Province = "AZMCP" }, Cty);
        Assert.Contains("IN", e.MyTypes);
        Assert.Equal("599 AZMCP", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W1AW", "20", Mode.CW, "599", "CT"),         // 3, stato CT
            Q("K1AR", "20", Mode.SSB, "59", "MA"),         // 2, stato MA
            Q("VE3XX", "40", Mode.CW, "599", "ON"),        // 3, provincia ON
            Q("N7AAA", "20", Mode.CW, "599", "AZPMA"),     // 3, stato AZ (prima contea dell'Arizona)
            Q("N7BBB", "40", Mode.CW, "599", "AZMCP"),     // 3, AZ già contato
            Q("W7CCC", "20", Mode.CW, "599", "ORDES"),     // 3, stato OR
            Q("IK8ABC", "20", Mode.CW, "599", "DX"),       // 3, DXCC I
            Q("DL1ABC", "15", Mode.CW, "599", "DX"),       // 3, DXCC DL
            Q("W1AW", "20", Mode.CW, "599", "CT") });      // doppio
        Assert.Equal(1, r.Dupes);
        Assert.Equal(23, r.Points);
        Assert.Equal(7, r.Mults);                          // CT, MA, ON, AZ, OR, I, DL
        Assert.Equal(161, r.Score);
    }

    [Fact] public void Qp7_SeventhAreaCountsEachStateOnce()
    {
        var e = new ScoringEngine(Def(), new StationInfo { Call = "W7ABC", State = "WA", Province = "WAKNG" }, Cty);
        var r = e.Score(new[] {
            Q("K7AAA", "40", Mode.CW, "599", "WAKNG"), Q("K7BBB", "40", Mode.CW, "599", "WASPO"),
            Q("K7CCC", "80", Mode.SSB, "59", "WAYAK"), Q("K7DDD", "40", Mode.RTTY, "599", "IDADA") });
        Assert.Equal(3 + 3 + 2 + 4, r.Points);
        Assert.Equal(2, r.Mults);                          // WA (stato di casa compreso) e ID
        Assert.Equal(24, r.Score);
    }
}
