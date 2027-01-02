// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class VhfRotorLinkTests
{
    static readonly DateTime T0 = new(2027, 1, 3, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Il_CQ_resta_in_corso_nelle_pause_e_si_contano_solo_i_CQ()
    {
        var c = new CqTracker();
        c.Started(T0); Assert.True(c.On); c.Finished(T0.AddSeconds(8)); Assert.Equal(1, c.Count);
        for (int s = 9; s < 200; s++) c.Tick(T0.AddSeconds(s), true, loop: true, false, true);
        Assert.True(c.On);                                                  // ripetizione automatica: dura finché dura
        c.OtherMessage(); c.Finished(T0.AddSeconds(200)); Assert.Equal(1, c.Count);
        for (int s = 200; s < 258; s++) c.Tick(T0.AddSeconds(s), true, false, false, true);
        Assert.True(c.On); c.Tick(T0.AddSeconds(262), true, false, false, true); Assert.False(c.On);   // a mano: un minuto
        c.Started(T0); c.Tick(T0, true, false, false, true); c.Tick(T0.AddSeconds(1), false, false, false, true); Assert.False(c.On);   // passato in S&P
    }

    [Fact]
    public void Un_CQ_mai_partito_non_ferma_l_antenna_e_il_microfono_conta()
    {
        var c = new CqTracker(); c.Started(T0);
        c.Tick(T0.AddSeconds(61), true, false, false, true); Assert.False(c.On);
        c.Tick(T0.AddSeconds(70), true, false, byRadio: true, true); Assert.True(c.On);
        c.Tick(T0.AddSeconds(75), true, false, false, true); Assert.Equal(1, c.Count);
        c.Tick(T0.AddSeconds(80), true, false, true, fieldEmpty: false); c.Tick(T0.AddSeconds(85), true, false, false, false); Assert.Equal(1, c.Count);   // parlo con qualcuno
    }

    /// <summary>Finito il messaggio la radio può dirsi ancora in aria (CAT in ritardo, semi break-in): non è un CQ al microfono.</summary>
    [Fact]
    public void La_coda_della_trasmissione_non_conta_come_un_altro_CQ()
    {
        var c = new CqTracker(); c.Tick(T0, true, true, false, true);
        for (int i = 0; i < 3; i++)
        {
            var t = T0.AddSeconds(i * 10); c.Started(t);
            if (i == 2) c.Tick(t.AddSeconds(5), true, true, byRadio: true, true);   // il controllo cade prima della fine dichiarata
            c.Finished(t.AddSeconds(5)); c.Tick(t.AddSeconds(5.2), true, true, byRadio: true, true); c.Tick(t.AddSeconds(6.2), true, true, false, true);
            Assert.Equal(i + 1, c.Count);
        }
        c.Finished(T0.AddSeconds(40)); c.Tick(T0.AddSeconds(41), true, false, true, true); c.Tick(T0.AddSeconds(44), true, false, true, true); c.Tick(T0.AddSeconds(45), true, false, false, true);
        Assert.Equal(4, c.Count);   // dopo 3 secondi è davvero il microfono
    }

    [Fact]
    public void Il_CQ_aspetta_l_antenna_ma_non_per_sempre()
    {
        var h = new CqHold(); Assert.False(h.Wait(T0));
        h.Set(true); Assert.True(h.Wait(T0)); Assert.True(h.Wait(T0.AddSeconds(89))); h.Set(false); Assert.False(h.Wait(T0.AddSeconds(90)));
        h.Set(true); h.Wait(T0); Assert.False(h.Wait(T0.AddSeconds(CqHold.MaxSeconds))); Assert.False(h.Wait(T0.AddSeconds(200)));
    }

    [Fact]
    public void Settori_per_il_modulo_anche_con_antenna_bidirezionale()
    {
        var s = new VhfLinkSectors { List = { new() { From = 350, Width = 30, Name = "traliccio" } } };
        Assert.Equal("traliccio", s.At(5)?.Name); Assert.Null(s.At(20)); Assert.Null(s.At(180));
        s.Both = true; Assert.Null(s.At(5));
        var back = VhfLinkMsg.Parse<VhfLinkSectors>(System.Text.Json.JsonSerializer.Serialize(s))!; Assert.True(back.Both); Assert.Equal(350, back.List[0].From);
    }

    [Theory]
    [InlineData(144430, "IQ0XX", "", true)] [InlineData(144320, "IQ0XX/B", "", true)] [InlineData(50020, "IW0XX/BCN", "", true)] [InlineData(28230, "IK0XX", "beacon 599", true)]
    [InlineData(144300, "EA3ABC", "tnx BCN", false)] [InlineData(144300, "IK0XX", "JN61", false)]
    public void Beacon_del_cluster(double khz, string call, string comment, bool yes) => Assert.Equal(yes, BeaconSpots.Is(khz, call, comment));

    [Fact]
    public void Spazi_liberi_solo_dove_si_puo_chiamare()
    {
        var ssb = BandGaps.FreeForCq(new[] { 144148.0, 144300 }, "2", 144000, 148000, 3.5, true);
        Assert.Equal(new[] { (144151.5, 144296.5), (144303.5, 144400.0), (144500.0, 146000.0) }, ssb);
        var cw = BandGaps.FreeForCq(Array.Empty<double>(), "2", 144000, 148000, 0.5, false);
        Assert.Equal(new[] { (144000.0, 144400.0), (144500.0, 146000.0) }, cw);
        Assert.Equal(BandGaps.Free(new[] { 14025.0 }, 14000, 14350, 1), BandGaps.FreeForCq(new[] { 14025.0 }, "20", 14000, 14350, 1, true));
        Assert.All(BandGaps.FreeForCq(Array.Empty<double>(), "70cm", 420000, 450000, 3.5, true), g => Assert.True(g.FromKHz >= 432150 && g.ToKHz <= 434000));
    }

    [Fact]
    public void In_VHF_senza_locatore_niente_direzione_in_HF_come_prima()
    {
        var dir = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(dir, "data", "cty.dat"))) dir = Path.GetDirectoryName(dir)!;
        var cty = CtyDat.Load(Path.Combine(dir, "data", "cty.dat"));
        Evaluation Ev(string id, string band, double khz, string loc)
        {
            var e = new ScoringEngine(PauseGuardTests.Def(id), new StationInfo { Call = "IC8TEM", Locator = "JN70CN" }, cty);
            return e.Evaluate(new Qso { TimeUtc = T0, Band = band, FreqKHz = khz, Mode = Mode.SSB, Call = "IK2ABC/P", RcvdExch = new[] { "59", "001", loc } }, new List<Qso>());
        }
        var v = Ev("IARUR1VHF", "2", 144300, ""); Assert.Null(v.Azimuth); Assert.Null(v.DistanceKm); Assert.NotEqual("", v.Country);
        v = Ev("IARUR1VHF", "2", 144300, "JN45MM"); Assert.InRange(v.Azimuth ?? -1, 300, 340); Assert.True(v.DistanceKm > 400);
        Assert.NotNull(Ev("CQWWSSB", "20", 14200, "").Azimuth);
    }
}
