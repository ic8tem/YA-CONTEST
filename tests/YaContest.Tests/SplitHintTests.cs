// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using Xunit;

public class SplitHintTests
{
    [Theory]
    [InlineData("UP 2", 14012, 14014, "UP 2")]
    [InlineData("up2", 14012, 14014, "UP 2")]
    [InlineData("CQ UP 1.5 TNX", 14012, 14013.5, "UP 1.5")]
    [InlineData("LSN UP 1-3", 14012, 14013, "UP 1-3")]
    [InlineData("up 5/10 big pile", 14195, 14200, "UP 5-10")]
    [InlineData("UP 2KHZ", 14012, 14014, "UP 2")]
    [InlineData("5 UP", 14195, 14200, "UP 5")]
    [InlineData("TNX 2up", 14012, 14014, "UP 2")]
    [InlineData("DN 2", 7020, 7018, "DN 2")]
    [InlineData("DOWN 1", 7020, 7019, "DN 1")]
    [InlineData("QSX 14205", 14195, 14205, "QSX 14205")]
    [InlineData("QSX 14205.5", 14195, 14205.5, "QSX 14205.5")]
    [InlineData("QSX 14.205", 14195, 14205, "QSX 14205")]
    [InlineData("QSX 205", 14195, 14205, "QSX 14205")]
    [InlineData("QSX:7150-7160", 7080, 7150, "QSX 7150")]
    [InlineData("QSX UP 5", 14195, 14200, "UP 5")]
    [InlineData("QSX +2", 14012, 14014, "UP 2")]
    [InlineData("QSX UP", 14012, 14013, "UP")]
    [InlineData("599 UP", 14012, 14013, "UP")]
    [InlineData("up!", 14012, 14013, "UP")]
    [InlineData("UP 73", 14012, 14013, "UP")]
    [InlineData("ZONE 5 UP", 14012, 14013, "UP")]
    [InlineData("IOTA EU-5 UP", 14012, 14013, "UP")]
    public void Reads(string comment, double khz, double tx, string label)
    {
        var h = SplitHint.Parse(comment, khz, phone: false);
        Assert.NotNull(h);
        Assert.Equal(tx, h!.TxKHz, 2);
        Assert.Equal(label, h.Label);
    }

    [Theory]
    [InlineData("")]
    [InlineData("CQ TEST")]
    [InlineData("DE UP2L")]                 // nominativo del Kazakistan
    [InlineData("TNX UP0L QSO")]
    [InlineData("DN45 EN71")]               // locatori
    [InlineData("TNX DN1ABC")]
    [InlineData("BIG PILE UP")]
    [InlineData("PILE-UP")]
    [InlineData("PILEUP")]
    [InlineData("QSX 7150")]                // altra banda
    [InlineData("QSX 14012")]               // dove già trasmette
    [InlineData("SUPER SIG")]
    [InlineData("25 WPM 12 dB CQ")]
    public void Nothing(string comment) => Assert.Null(SplitHint.Parse(comment, 14012, phone: false));

    [Fact]
    public void BareUp_InPhone_Is5kHz() => Assert.Equal(14200, SplitHint.Parse("UP", 14195, phone: true)!.TxKHz);

    [Fact]
    public void Bandedge_StaysInTheBand() => Assert.Null(SplitHint.Parse("UP 5", 14348, phone: true));

    [Fact]
    public void Remembered_WhenTheNextSpotDoesNotSayIt()
    {
        var t = new DateTime(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc); var h = new SplitHints();
        h.Note("P29XX", 14012, "UP 2", false, t);
        h.Note("P29XX", 14012.1, "18 dB 22 WPM CQ", false, t.AddMinutes(5));         // RBN: non dice niente
        Assert.Equal("UP 2", h.For("p29xx", 14012.1, t.AddMinutes(10))!.Label);
        Assert.Null(h.For("P29XX", 14027, t.AddMinutes(10)));                          // spostata: non si sa più
        Assert.Null(h.For("P29XX", 21012, t.AddMinutes(10)));
        Assert.Null(h.For("P29XX", 14012, t.AddMinutes(31)));
        h.Note("P29XX", 14012, "UP 5", false, t.AddMinutes(12));
        Assert.Equal("UP 5", h.For("P29XX", 14012, t.AddMinutes(13))!.Label);
    }

    [Fact]
    public void BandChange_TurnsSplitOff_UnlessTxIsAlreadyThere()
    {
        Assert.True(SplitHints.BandLeft(14012, 7012, 14014));
        Assert.True(SplitHints.BandLeft(14012, 7012, null));       // il RIT
        Assert.False(SplitHints.BandLeft(14012, 14027, 14014));    // VFO o clic su chi chiama
        Assert.False(SplitHints.BandLeft(7012, 14015, 14012));     // ritorno al CQ in split
        Assert.False(SplitHints.BandLeft(14351, 14349, null));
    }
}
