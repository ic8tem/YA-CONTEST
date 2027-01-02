// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

public class BandPlanTests
{
    static readonly Mode[] CwSsb = { Mode.CW, Mode.SSB };
    static readonly Mode[] Mixed = { Mode.CW, Mode.SSB, Mode.RTTY };

    [Theory]   // limiti scelti dall'utente, contest CW + SSB senza RTTY
    [InlineData(1830, "CW")]
    [InlineData(1839, "CW")]
    [InlineData(1845, "PH")]
    [InlineData(3570, "CW")]
    [InlineData(3585, "DG")]
    [InlineData(3600, "PH")]
    [InlineData(7040, "CW")]
    [InlineData(7055, "DG")]
    [InlineData(7060, "PH")]
    [InlineData(14070, "CW")]
    [InlineData(14100, "DG")]
    [InlineData(14112, "PH")]
    [InlineData(21070, "CW")]
    [InlineData(21150, "DG")]
    [InlineData(21151, "PH")]
    [InlineData(28070, "CW")]
    [InlineData(28200, "DG")]
    [InlineData(28300, "PH")]
    [InlineData(10120, "CW")]
    [InlineData(18095, "DG")]
    [InlineData(18110, "PH")]
    [InlineData(24930, "PH")]
    [InlineData(50020, "CW")]
    [InlineData(50110, "PH")]
    [InlineData(144300, "")]
    [InlineData(15000, "")]
    public void Limits(double khz, string mode) => Assert.Equal(mode, BandPlan.ModeAt(khz, rtty: false));

    [Fact]
    public void TopBand_RttySegment_OnlyInContestsWithRtty()
    {
        Assert.Equal("CW", BandPlan.ModeAt(1839, false));
        Assert.Equal("PH", BandPlan.ModeAt(1841, false));
        Assert.Equal("DG", BandPlan.ModeAt(1838, true));
        Assert.Equal("DG", BandPlan.ModeAt(1842.9, true));
        Assert.Equal("CW", BandPlan.ModeAt(1837.9, true));
        Assert.Equal("PH", BandPlan.ModeAt(1843, true));
    }

    [Theory]   // uno spot senza modo non si nasconde dove in gara quel modo si trova davvero
    [InlineData(7035, false, false, true, "DG")]    // contest solo RTTY
    [InlineData(3560, false, false, true, "DG")]
    [InlineData(14120, false, false, true, "DG")]
    [InlineData(14010, false, false, true, "CW")]   // in fondo alla banda la RTTY non c'è
    [InlineData(14200, false, false, true, "PH")]
    [InlineData(14120, true, false, false, "DG")]   // contest solo CW
    [InlineData(14155, true, false, false, "PH")]
    [InlineData(14120, false, true, false, "PH")]   // contest solo SSB
    [InlineData(14060, false, true, false, "CW")]
    [InlineData(14120, true, true, true, "PH")]
    public void ForContest(double khz, bool cw, bool phone, bool rtty, string mode) => Assert.Equal(mode, BandPlan.ModeAt(khz, cw, phone, rtty));

    [Fact]   // rispetto ai limiti di prima nessuno spot in più sparisce dalla band map in un contest solo CW o solo RTTY
    public void SingleModeContests_HideNothingMoreThanBefore()
    {
        var phoneFrom = new Dictionary<string, double> { ["160"] = 1843, ["80"] = 3600, ["40"] = 7060, ["20"] = 14150, ["15"] = 21150, ["10"] = 28300 };
        foreach (var (band, ph) in phoneFrom)
        {
            var b = Band.FromName(band)!;
            for (double f = b.LowKHz; f < b.HighKHz; f += 0.5)
            {
                if (f < ph) Assert.NotEqual("PH", BandPlan.ModeAt(f, true, false, false));
                if (f >= b.LowKHz + 25 && f < ph) Assert.Equal("DG", BandPlan.ModeAt(f, false, false, true));
            }
        }
    }

    [Fact]
    public void Radio_DeclaredMode()
    {
        Assert.Equal(Mode.SSB, BandPlan.RadioMode("PH", 14090, CwSsb, Mode.CW));
        Assert.Equal(Mode.CW, BandPlan.RadioMode("CW", 14120, CwSsb, Mode.SSB));
        Assert.Equal(Mode.RTTY, BandPlan.RadioMode("RTTY", 14085, Mixed, Mode.CW));
        Assert.Null(BandPlan.RadioMode("PH", 14200, CwSsb, Mode.SSB));     // già lì
        Assert.Null(BandPlan.RadioMode("DIGI", 14080, Mixed, Mode.CW));    // «digitale» e basta: quale?
        Assert.Equal(Mode.CW, BandPlan.RadioMode("CW", 144050, CwSsb, Mode.SSB));   // detto dallo spot: anche in VHF
    }

    [Fact]
    public void Radio_NeverAModeOutsideTheContest()
    {
        Assert.Null(BandPlan.RadioMode("RTTY", 14085, CwSsb, Mode.CW));
        Assert.Null(BandPlan.RadioMode("PH", 14200, new[] { Mode.CW }, Mode.CW));
        Assert.Null(BandPlan.RadioMode("", 14010, new[] { Mode.RTTY }, Mode.RTTY));
        Assert.Equal(Mode.FM, BandPlan.RadioMode("PH", 145500, new[] { Mode.CW, Mode.FM }, Mode.CW));
        Assert.Null(BandPlan.RadioMode("PH", 145500, new[] { Mode.CW, Mode.SSB, Mode.FM }, Mode.FM));   // FM è già fonia
        Assert.Equal(Mode.SSB, BandPlan.RadioMode("", 14200, null, Mode.CW));   // nessun contest aperto
    }

    [Fact]
    public void Radio_FromFrequency_OnlyWhereClear()
    {
        Assert.Equal(Mode.SSB, BandPlan.RadioMode("", 14112, CwSsb, Mode.CW));
        Assert.Equal(Mode.CW, BandPlan.RadioMode("", 7040, CwSsb, Mode.SSB));
        Assert.Null(BandPlan.RadioMode("", 14100, CwSsb, Mode.SSB));
        Assert.Null(BandPlan.RadioMode("", 14075, CwSsb, Mode.SSB));     // finestra FT8
        Assert.Null(BandPlan.RadioMode("", 50120, CwSsb, Mode.CW));      // sui 6 m non si decide
        Assert.Equal(Mode.CW, BandPlan.RadioMode("", 1839, CwSsb, Mode.SSB));
        Assert.Null(BandPlan.RadioMode("", 1839, Mixed, Mode.SSB));      // CW o RTTY: non si tocca
    }

    [Theory]   // confine dell'utente: 144,150, 432,150 e 1296,150
    [InlineData(144050, "CW")] [InlineData(144149.9, "CW")] [InlineData(144150, "SSB")] [InlineData(144287, "SSB")] [InlineData(144390, "SSB")]
    [InlineData(432100, "CW")] [InlineData(432150, "SSB")] [InlineData(432300, "SSB")] [InlineData(1296149, "CW")] [InlineData(1296200, "SSB")]
    [InlineData(144174.5, null)]    // FT8
    [InlineData(144170.5, null)]    // FT4
    [InlineData(144430, null)] [InlineData(432450, null)] [InlineData(1296850, null)]   // beacon
    [InlineData(144800, null)] [InlineData(145500, null)] [InlineData(433500, null)] [InlineData(1297500, null)] [InlineData(431900, null)]   // APRS, FM, ripetitori
    [InlineData(50120, null)] [InlineData(70200, null)] [InlineData(2320200, null)] [InlineData(10368100, null)]
    public void Vhf_ModoDallaFrequenza(double khz, string? mode)
    {
        Mode? m = mode == null ? null : Enum.Parse<Mode>(mode);
        foreach (var cur in new[] { Mode.CW, Mode.SSB, Mode.FM })
            Assert.Equal(m == cur ? null : m, BandPlan.RadioMode("", khz, new[] { Mode.CW, Mode.SSB, Mode.FM }, cur));
    }

    [Fact]
    public void Vhf_ModoDichiarato_e_ContestDiUnSoloModo()
    {
        Assert.Equal(Mode.SSB, BandPlan.RadioMode("PH", 144145, CwSsb, Mode.CW));          // sked SSB sotto il confine: resta SSB
        Assert.Equal(Mode.CW, BandPlan.RadioMode("CW", 144310, CwSsb, Mode.SSB));
        var marconi = new[] { Mode.CW };
        foreach (var khz in new[] { 144050.0, 144287, 144390, 432300, 50120, 10368100 }) Assert.Equal(Mode.CW, BandPlan.RadioMode("", khz, marconi, Mode.SSB));
        Assert.Null(BandPlan.RadioMode("", 144287, marconi, Mode.CW));
        Assert.Null(BandPlan.RadioMode("", 144050, new[] { Mode.SSB, Mode.FM }, Mode.SSB));   // il CW non è ammesso
    }

    [Fact]
    public void Beacon_PerNominativoOSegmento()
    {
        Assert.True(BeaconSpots.Is(144250, "IQ8XX/B", "")); Assert.True(BeaconSpots.Is(50050, "ik0abc/bcn", ""));
        Assert.True(BeaconSpots.Is(144415, "I0ABC", "")); Assert.False(BeaconSpots.Is(144399, "I0ABC", "")); Assert.False(BeaconSpots.Is(432200, "I0ABC/P", ""));
    }
}
