// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using Xunit;

public class OneSpotTests
{
    static readonly DateTime T = new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    static SpotPlace S(double khz, string mode = "CW", double min = 0, SpotSource src = SpotSource.Cluster, bool beacon = false, bool unsure = false) => new(khz, mode, T.AddMinutes(min), src, Fixed: beacon, Unsure: unsure);

    [Fact]
    public void Moved_OnlyTheLastPlaceStays()
    {
        var (add, f, rem) = OneSpot.Merge(new[] { S(14012) }, S(14027, min: 5));
        Assert.True(add); Assert.Equal(14027, f); Assert.Equal(new[] { 0 }, rem);
    }

    [Fact]
    public void OtherBandOrMode_Stay()
    {
        Assert.Empty(OneSpot.Merge(new[] { S(21012), S(14200, "PH"), S(14085, "RTTY") }, S(14027, min: 5)).Remove);
        // modo che non si sa: può essere CW o digitale, non fonia
        Assert.Equal(new[] { 0, 2 }, OneSpot.Merge(new[] { S(14012), S(14200, "PH"), S(14085, "RTTY") }, S(14090, "DG", 5)).Remove);
        Assert.Equal(new[] { 0 }, OneSpot.Merge(new[] { S(144050) }, S(144310, "", 5)).Remove);
    }

    [Fact]
    public void SamePlace_KeepsThePreciseFrequency()
    {
        Assert.Equal(14025.34, OneSpot.Merge(new[] { S(14025.34, src: SpotSource.Skimmer) }, S(14025, min: 1)).FreqKHz);
        Assert.Equal(14025.3, OneSpot.Merge(new[] { S(14025.3, src: SpotSource.Rbn) }, S(14025, min: 1)).FreqKHz);
        Assert.Equal(14025.3, OneSpot.Merge(new[] { S(14025) }, S(14025.3, min: 1, src: SpotSource.Rbn)).FreqKHz);
        Assert.Equal(14025.4, OneSpot.Merge(new[] { S(14025.3, src: SpotSource.Rbn) }, S(14025.4, min: 1, src: SpotSource.Rbn)).FreqKHz);   // a pari precisione l'ultimo
        Assert.Equal(14025.3, OneSpot.Merge(new[] { S(14025.3) }, S(14025, min: 2)).FreqKHz);   // dopo il primo scambio lo spot è del cluster
        var (add, _, rem) = OneSpot.Merge(new[] { S(14025.3, src: SpotSource.Rbn) }, S(14025, min: 1));
        Assert.True(add); Assert.Equal(new[] { 0 }, rem);
    }

    [Fact]
    public void Phone_LastFrequencyWins() => Assert.Equal(14205, OneSpot.Merge(new[] { S(14205.5, "PH") }, S(14205, "PH", 1)).FreqKHz);

    [Fact]
    public void Rtty_MarkAndDialAreNotMixed()
    {
        Assert.Equal(14085.5, OneSpot.Merge(new[] { S(14085.12, "RTTY", src: SpotSource.Skimmer) }, S(14085.5, "RTTY", 1)).FreqKHz);
        Assert.Equal(14085.12, OneSpot.Merge(new[] { S(14085.12, "RTTY", src: SpotSource.Skimmer) }, S(14085.12, "RTTY", 1, SpotSource.Skimmer)).FreqKHz);
    }

    [Fact]
    public void LateSpot_DoesNotMoveItBack()
    {
        Assert.False(OneSpot.Merge(new[] { S(14027, min: 10) }, S(14012, min: 2)).Add);
        Assert.True(OneSpot.Merge(new[] { S(14027, min: 1) }, S(14012, min: 0)).Add);   // un minuto: è l'arrotondamento dell'ora
    }

    [Fact]
    public void UnsureSkimmerCall_DoesNotMoveASureSpot()
    {
        Assert.False(OneSpot.Merge(new[] { S(14027) }, S(14012, min: 2, src: SpotSource.Skimmer, unsure: true)).Add);
        Assert.True(OneSpot.Merge(new[] { S(14027, unsure: true) }, S(14012, min: 2, src: SpotSource.Skimmer, unsure: true)).Add);
    }

    [Fact]
    public void Beacons_StayWhereTheyAre()
    {
        Assert.Empty(OneSpot.Merge(new[] { S(28200, beacon: true, src: SpotSource.Skimmer) }, S(28012, min: 2)).Remove);
        Assert.Empty(OneSpot.Merge(new[] { S(28012) }, S(28200, min: 2, beacon: true, src: SpotSource.Skimmer)).Remove);
        Assert.Equal(new[] { 0 }, OneSpot.Merge(new[] { S(28200, beacon: true) }, S(28200.1, min: 2, beacon: true)).Remove);
    }

    [Fact]   // segno di una stazione lasciata senza chiamarla: lo spot vero resta, e sulla stessa frequenza lo sostituisce
    public void LocalMark_DoesNotMoveTheSpot()
    {
        var (add, _, rem) = OneSpot.Merge(new[] { S(14012) }, S(14027, min: 2, beacon: true));
        Assert.True(add); Assert.Empty(rem);
        Assert.Empty(OneSpot.Merge(new[] { S(14027, beacon: true) }, S(14012, min: 2)).Remove);
        Assert.Equal(new[] { 0 }, OneSpot.Merge(new[] { S(14027, beacon: true) }, S(14027.2, min: 2)).Remove);
    }
}
