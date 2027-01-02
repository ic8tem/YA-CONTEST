// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class MapStationsTests
{
    static readonly DateTime T = new(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc);
    static LocatorResult Db(string best, bool conflict) => new("X", best, Array.Empty<LocatorCandidate>(), conflict, false);

    [Fact]
    public void Solo_locatori_certi()
    {
        Assert.Equal("JN61ES", MapStations.CertainLocator("jn61es", "JO31AA", null, "JN70CN"));           // dichiarato in chat
        Assert.Equal("JO31AA", MapStations.CertainLocator("", "tnx JO31AA", "JN70CN", "JN61ES"));          // scritto nello spot
        Assert.Equal("IM67XX", MapStations.CertainLocator("", "JN61ES<TR>IM67XX", "JN61ES"));
        Assert.Equal("JN61ES", MapStations.CertainLocator("", "de JN70CN", "JN70CN", "JN61ES"));           // quello nel commento è di chi spotta
        Assert.Equal("JN61", MapStations.CertainLocator("", "cq", null, "JN61"));
        Assert.Equal("JN61ES", MapStations.CertainLocator("", "", null, "JN61ES12"));
        Assert.Equal("", MapStations.CertainLocator("", "cq test", null, null));                            // del paese non ci si accontenta
        Assert.Equal("", MapStations.CertainLocator("", "", null, "JN61ES", Db("JN61ES", true)));          // banche dati in disaccordo
        Assert.Equal("JN70CN", MapStations.CertainLocator("", "", null, "JN70CN", Db("JN61ES", true)));    // ma nel log c'è già
        Assert.Equal("JN61ES", MapStations.CertainLocator("", "", null, "JN61ES", Db("JN61ES", false)));
    }

    [Fact]
    public void Una_volta_per_stazione_le_piu_recenti()
    {
        MapStation S(string c, int min, string loc = "JN61ES") => new(c, loc, false, 144300, T.AddMinutes(min));
        var l = MapStations.Pick(new[] { S("IK0AAA", 1), S("IK0BBB", 5), S("IK0AAA", 9, "JN62"), S("IK0CCC", 3), S("IK0DDD", 20, "") }, 2);
        Assert.Equal(new[] { "IK0AAA", "IK0BBB" }, l.Select(x => x.Call));
        Assert.True(l[0].SquareOnly); Assert.False(l[1].SquareOnly);
        Assert.Equal(MapStations.Max, MapStations.Pick(Enumerable.Range(0, 500).Select(i => S("I" + i, i))).Count);
    }

    [Fact]
    public void Il_clic_prende_il_segno_piu_vicino()
    {
        var m = new[] { (100.0, 100.0), (104.0, 100.0), (104.0, 100.0) };
        Assert.Equal(0, MapStations.Nearest(m, 101, 100)); Assert.Equal(1, MapStations.Nearest(m, 104, 103));
        Assert.Equal(-1, MapStations.Nearest(m, 120, 100)); Assert.Equal(-1, MapStations.Nearest(Array.Empty<(double, double)>(), 0, 0));
    }

    [Theory]
    [InlineData(false, false, MapClick.GoThere)]
    [InlineData(false, true, MapClick.CallOnly)]    // in trasmissione la frequenza resta
    [InlineData(true, false, MapClick.Refused)]     // mai sopra quello che è già scritto
    [InlineData(true, true, MapClick.Refused)]
    public void Che_cosa_fa_il_clic(bool written, bool onAir, MapClick what) => Assert.Equal(what, MapStations.Click(written, onAir));
}

public class ScoreBoardsTests
{
    [Fact]
    public void Senza_scelte_COSB()
    {
        foreach (var s in new[] { null, new OnlineScoreSettings(), new OnlineScoreSettings { Cosb = false } })
            Assert.Equal(new ScoreBoardPage("contestonlinescore.com", "https://contestonlinescore.com/", "ARI-SEZIONI"), Assert.Single(ScoreBoards.For(s, "ARI-SEZ")));
    }

    [Fact]
    public void I_siti_scelti_col_nome_che_usano_loro()
    {
        var l = ScoreBoards.For(new OnlineScoreSettings { ContestRun = true }, "IARU-R1-VHF", "2M");
        Assert.Equal(new[] { ("https://contestonlinescore.com/", "VHF-REG-1"), ("https://contest.run/", "REG1-145") }, l.Select(p => (p.Url, p.Contest)));
        Assert.Equal("https://contest.run/", Assert.Single(ScoreBoards.For(new OnlineScoreSettings { Cosb = false, ContestRun = true }, "CQ-WW-CW")).Url);
    }

    [Fact]
    public void Di_un_altro_server_solo_il_sito_mai_la_password()
    {
        var s = new OnlineScoreSettings { Cosb = false, CustomUrls = { "https://io:segreta@punti.example:8443/postxml/?k=1", "ftp://punti.example/" } };
        Assert.Equal("https://punti.example:8443/", Assert.Single(ScoreBoards.For(s, "CQ-WW-CW")).Url);
    }
}
