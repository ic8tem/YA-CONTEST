// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

/// <summary>QSO party aggiunti il 2026-12-20 (Alabama, Arizona, Georgia, Illinois, Indiana, Maine, Maryland-DC, New Mexico, Oklahoma,
/// South Dakota): regolamenti e sigle delle contee letti sui siti ufficiali (tools/qp/cfgs.py); punteggi calcolati a mano,
/// visti da IK8ABC e da una stazione "in-state".</summary>
public class ScoringTests_QsoPartyMancanti
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ValueLists Lists = ValueLists.LoadFolder(Path.Combine(Root, "data", "lists"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static Qso Q(string call, string band, Mode m, params string[] x) => new() { Call = call, Band = band, Mode = m, RcvdExch = x, TimeUtc = DateTime.UtcNow.AddSeconds(_t++) };
    static int _t;
    static ScoringEngine Dx(string id, double powerW = 100) => new(Def(id), new StationInfo { Call = "IK8ABC", PowerW = powerW }, Cty);
    static ScoringEngine In(string id, string call, string st, string cty, double powerW = 100) =>
        new(Def(id), new StationInfo { Call = call, State = st, Province = cty, PowerW = powerW }, Cty);

    [Theory]
    [InlineData("qp_al", 67, "JEFF")] [InlineData("qp_az", 15, "MCP")] [InlineData("qp_ga", 159, "MUSC")] [InlineData("qp_il", 102, "COOK")]
    [InlineData("qp_in", 92, "INMRN")] [InlineData("qp_me", 16, "CBL")] [InlineData("qp_md", 25, "WDC")] [InlineData("qp_nm", 33, "BER")]
    [InlineData("qp_ok", 77, "MUS")] [InlineData("qp_sd", 66, "OGLA")]
    public void CountyListsOfficialCount(string list, int n, string sample)
    {
        var codes = Lists.Codes(list);
        Assert.Equal(n, codes.Count);
        Assert.Contains(sample, codes);
    }

    [Fact] public void Alabama_TwoPointsMultsPerModeCountiesForAlStations()
    {
        var e = Dx("QP_AL");
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K4AB", "20", Mode.CW, "599", "JEFF"), Q("K4AB", "40", Mode.CW, "599", "JEFF"),   // altra banda: punti, niente moltiplicatore
            Q("K4AB", "20", Mode.SSB, "59", "JEFF"),                                         // altro modo: nuovo moltiplicatore
            Q("W4XY", "15", Mode.SSB, "59", "MDSN"),
            Q("W1AW", "20", Mode.CW, "599", "CT") });                                        // non-AL con non-AL: 0
        Assert.Equal(4 * 2, r.Points);
        Assert.Equal(3, r.Mults);                      // CW: JEFF; SSB: JEFF, MDSN
        Assert.Equal(24, r.Score);
        // stazione AL: stati, province, contee AL, Alabama (con la prima contea) e DXCC, per modo
        var al = In("QP_AL", "N4AB", "AL", "JEFF");
        Assert.Equal("599 JEFF", al.SentExchange(1, Mode.CW));
        var r2 = al.Score(new[] { Q("W1AW", "20", Mode.CW, "599", "CT"), Q("VE3XX", "20", Mode.CW, "599", "ON"), Q("K4AB", "20", Mode.CW, "599", "MDSN"),
                                  Q("IK8ABC", "20", Mode.CW, "599", "I"), Q("W1AW", "20", Mode.SSB, "59", "CT") });
        Assert.Equal(10, r2.Points);
        Assert.Equal(6, r2.Mults);                     // CW: CT, ON, MDSN, AL, I; SSB: CT
        Assert.Equal(60, r2.Score);
    }

    [Fact] public void Arizona_CountiesPerBandAndModeK7aBonusOnce()
    {
        var e = Dx("QP_AZ");
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W7AB", "20", Mode.CW, "599", "MCP"), Q("W7AB", "40", Mode.CW, "599", "MCP"),      // contea di nuovo moltiplicatore su un'altra banda
            Q("W7AB", "20", Mode.SSB, "59", "MCP"),                                            // e su un altro modo
            Q("K7A", "15", Mode.CW, "599", "PMA"), Q("K7A", "15", Mode.SSB, "59", "PMA") });   // bonus 100 una volta sola
        Assert.Equal(2 + 2 + 1 + 2 + 1, r.Points);
        Assert.Equal(5, r.Mults);
        Assert.Equal(100, r.Bonus);
        Assert.Equal(8 * 5 + 100, r.Score);
        // stazione AZ: le contee non sono moltiplicatori, l'Arizona conta con la prima contea; stati/DXCC per modo
        var az = In("QP_AZ", "K7XX", "AZ", "MCP");
        var r2 = az.Score(new[] { Q("W7AB", "20", Mode.CW, "599", "PMA"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("W1AW", "40", Mode.CW, "599", "CT"),
                                  Q("W1AW", "20", Mode.SSB, "59", "CT"), Q("DL1ABC", "20", Mode.CW, "599", "DL") });
        Assert.Equal(9, r2.Points);
        Assert.Equal(4, r2.Mults);                     // CW: AZ, CT, DL; SSB: CT
        Assert.Equal(36, r2.Score);
    }

    [Fact] public void Georgia_MultsPerModeNoDxMultsForGaStations()
    {
        var e = Dx("QP_GA");
        Assert.Equal("599 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K4BAI", "20", Mode.CW, "599", "MUSC"), Q("K4BAI", "40", Mode.CW, "599", "MUSC"),
            Q("K4BAI", "20", Mode.SSB, "59", "MUSC"), Q("W4AB", "15", Mode.CW, "599", "COBB") });
        Assert.Equal(2 + 2 + 1 + 2, r.Points);
        Assert.Equal(3, r.Mults);                      // CW: MUSC, COBB; SSB: MUSC
        Assert.Equal(21, r.Score);
        var ga = In("QP_GA", "K4BAI", "GA", "MUSC");
        var r2 = ga.Score(new[] { Q("W4AB", "20", Mode.CW, "599", "COBB"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("W3ABC", "20", Mode.CW, "599", "DC"),
                                  Q("DL1ABC", "20", Mode.CW, "599", "DX") });
        Assert.Equal(8, r2.Points);                    // il DX vale solo punti
        Assert.Equal(3, r2.Mults);                     // GA (con la prima contea), CT, DC
        Assert.Equal(24, r2.Score);
    }

    [Fact] public void Illinois_CountiesOnceAndTwoClubBonusStations()
    {
        var e = Dx("QP_IL");
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W9AB", "20", Mode.CW, "599", "COOK"), Q("W9AB", "20", Mode.SSB, "59", "COOK"),    // contee una volta sola
            Q("W9AWE", "40", Mode.CW, "599", "ADAM"), Q("W9OAB", "40", Mode.SSB, "59", "ADAM"),  // 100 + 100
            Q("W9AWE", "20", Mode.CW, "599", "ADAM") });                                         // bonus già preso
        Assert.Equal(2 + 1 + 2 + 1 + 2, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(200, r.Bonus);
        Assert.Equal(8 * 2 + 200, r.Score);
        var il = In("QP_IL", "W9XX", "IL", "COOK");
        var r2 = il.Score(new[] { Q("W9AB", "20", Mode.CW, "599", "ADAM"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("VE3XX", "20", Mode.SSB, "59", "ON"),
                                  Q("DL1ABC", "20", Mode.RTTY, "599", "DL") });
        Assert.Equal(2 + 2 + 1 + 2, r2.Points);        // RTTY come CW: 2
        Assert.Equal(4, r2.Mults);                     // ADAM, CT, ON, DL
        Assert.Equal(28, r2.Score);
    }

    [Fact] public void Indiana_FiveLetterCountiesTwoPointsMultsPerMode()
    {
        var e = Dx("QP_IN");
        Assert.Equal("599 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K9AB", "20", Mode.CW, "599", "INMRN"), Q("K9AB", "20", Mode.SSB, "59", "INMRN"), Q("N9XX", "40", Mode.CW, "599", "INDEL"),
            Q("W1AW", "20", Mode.CW, "599", "CT") });
        Assert.Equal(6, r.Points);
        Assert.Equal(3, r.Mults);                      // CW: INMRN, INDEL; SSB: INMRN
        Assert.Equal(18, r.Score);
        var ind = In("QP_IN", "K9AB", "IN", "INMRN");
        Assert.Equal("599 INMRN", ind.SentExchange(1, Mode.CW));
        var r2 = ind.Score(new[] { Q("N9XX", "20", Mode.CW, "599", "INDEL"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("W8XX", "20", Mode.CW, "599", "OH"),
                                   Q("DL1ABC", "20", Mode.CW, "599", "DX") });
        Assert.Equal(8, r2.Points);
        Assert.Equal(3, r2.Mults);                     // INDEL (Delaware County) e gli stati CT, OH; niente DX
        Assert.Equal(24, r2.Score);
    }

    [Fact] public void Maine_EveryoneWorksEveryoneMultsPerBandAndMode()
    {
        var e = Dx("QP_ME");
        var r = e.Score(new[] {
            Q("W1AB", "20", Mode.CW, "599", "CBL"),     // 2 punti; CBL + Maine
            Q("W1AB", "40", Mode.CW, "599", "CBL"),     // 2 punti; di nuovo CBL + Maine su 40 m
            Q("W1AW", "20", Mode.CW, "599", "CT"),      // fuori ME: 1 punto, CT
            Q("DL1ABC", "20", Mode.CW, "599", "DX"),    // anche DX con DX: 1 punto, DXCC DL
            Q("VO1AA", "20", Mode.CW, "599", "NF") });  // Terranova (NF, separata dal Labrador)
        Assert.Equal(7, r.Points);
        Assert.Equal(7, r.Mults);
        Assert.Equal(49, r.Score);
        var me = In("QP_ME", "K1XX", "ME", "YOR");
        Assert.Equal("599 YOR", me.SentExchange(1, Mode.CW));
        var r2 = me.Score(new[] { Q("W1AB", "20", Mode.SSB, "59", "CBL"), Q("W1AW", "20", Mode.SSB, "59", "CT") });
        Assert.Equal(2 + 1, r2.Points);
        Assert.Equal(3, r2.Mults);                     // CBL, Maine, CT
    }

    [Fact] public void MarylandDc_NoRstCwThreePointsPowerFactorAndW3vprBonus()
    {
        var e = Dx("QP_MD");                           // 100 W: ×2
        Assert.Equal("I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W3AB", "20", Mode.CW, "ANA"), Q("W3AB", "20", Mode.SSB, "ANA"),
            Q("W3VPR", "40", Mode.CW, "ANA"), Q("K3XX", "15", Mode.CW, "WDC"),
            Q("W1AW", "20", Mode.CW, "CT") });         // non-MDC con non-MDC: 0
        Assert.Equal(3 + 1 + 3 + 3, r.Points);
        Assert.Equal(2, r.Mults);                      // ANA, WDC
        Assert.Equal(50, r.Bonus);
        Assert.Equal(10 * 2 * 2 + 50, r.Score);
        var md = In("QP_MD", "W3AB", "MD", "ANA", 1500);   // alta potenza: ×1
        Assert.Equal("ANA", md.SentExchange(1, Mode.CW));
        var r2 = md.Score(new[] { Q("W3XX", "20", Mode.CW, "BAL"), Q("W1AW", "20", Mode.CW, "CT"), Q("DL1ABC", "20", Mode.SSB, "DL") });
        Assert.Equal(7, r2.Points);
        Assert.Equal(3, r2.Mults);                     // BAL, CT, DL
        Assert.Equal(21, r2.Score);
    }

    [Fact] public void NewMexico_QrpTimesFiveAndNmStationCountsNm()
    {
        var e = Dx("QP_NM", 5);
        Assert.Equal("599 DX", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("N5AB", "20", Mode.CW, "599", "BER"), Q("N5AB", "20", Mode.SSB, "59", "BER"), Q("N5AB", "20", Mode.RTTY, "599", "BER"),
            Q("K5XX", "40", Mode.CW, "599", "SFE") });
        Assert.Equal(2 + 1 + 2 + 2, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(7 * 2 * 5, r.Score);
        var nm = In("QP_NM", "N5AB", "NM", "BER", 1500);
        var r2 = nm.Score(new[] { Q("K5XX", "20", Mode.CW, "599", "SFE"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("DL1ABC", "20", Mode.CW, "599", "DX") });
        Assert.Equal(6, r2.Points);
        Assert.Equal(4, r2.Mults);                     // SFE, NM, CT, DL
        Assert.Equal(24, r2.Score);
    }

    [Fact] public void Oklahoma_CwAndDigitalSeparateThreePoints()
    {
        var e = Dx("QP_OK");
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("K5CM", "20", Mode.CW, "599", "MUS"), Q("K5CM", "20", Mode.RTTY, "599", "MUS"), Q("K5CM", "20", Mode.SSB, "59", "MUS"),
            Q("W5XX", "40", Mode.SSB, "59", "GAR"), Q("W1AW", "20", Mode.CW, "599", "CT") });
        Assert.Equal(3 + 3 + 2 + 2, r.Points);
        Assert.Equal(2, r.Mults);                      // MUS, GAR una volta sola
        Assert.Equal(20, r.Score);
        var ok = In("QP_OK", "K5CM", "OK", "MUS");
        var r2 = ok.Score(new[] { Q("W5XX", "20", Mode.CW, "599", "GRV"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("DL1ABC", "20", Mode.CW, "599", "DL") });
        Assert.Equal(9, r2.Points);
        Assert.Equal(4, r2.Mults);                     // GRV, OK, CT, DL
        Assert.Equal(36, r2.Score);
    }

    [Fact] public void SouthDakota_CwTwoPointsW0ojyBonusOnce()
    {
        var e = Dx("QP_SD");
        Assert.Equal("599 I", e.SentExchange(1, Mode.CW));
        var r = e.Score(new[] {
            Q("W0AB", "20", Mode.CW, "599", "MINN"), Q("W0AB", "20", Mode.SSB, "59", "MINN"),
            Q("W0OJY", "40", Mode.CW, "599", "YANK"), Q("W0OJY", "40", Mode.SSB, "59", "YANK") });
        Assert.Equal(2 + 1 + 2 + 1, r.Points);
        Assert.Equal(2, r.Mults);
        Assert.Equal(100, r.Bonus);
        Assert.Equal(6 * 2 + 100, r.Score);
        var sd = In("QP_SD", "W0AB", "SD", "MINN");
        var r2 = sd.Score(new[] { Q("K0XX", "20", Mode.CW, "599", "PENN"), Q("W1AW", "20", Mode.CW, "599", "CT"), Q("DL1ABC", "20", Mode.CW, "599", "DL") });
        Assert.Equal(6, r2.Points);
        Assert.Equal(3, r2.Mults);                     // PENN, CT, DL
        Assert.Equal(18, r2.Score);
    }
}
