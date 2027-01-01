// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Net;
using Xunit;

public class Ft8AndSsbMarksTests
{
    [Theory]
    [InlineData("DX de EA5WU-#:     7074.0  F1POK        FT8  -12 dB  1234 Hz CQ        0731Z", true)]
    [InlineData("DX de G4ZFE:       7074.0  EA7Z                                        0731Z", true)]
    [InlineData("DX de G4ZFE:       7076.9  EA7Z         tnx                            0731Z", true)]
    [InlineData("DX de W3OA-#:     14090.0  K7CVN        FT-8 dxped                     0731Z", true)]
    [InlineData("DX de W3OA-#:      7047.5  K7CVN        -8 dB  CQ                      0731Z", true)]
    [InlineData("DX de W3OA-#:      7047.5  K7CVN        RTTY 22 dB 45 BPS CQ           0731Z", false)]
    [InlineData("DX de W3OA-#:      7075.0  K7CVN        CW 22 dB 28 WPM CQ             0731Z", false)]
    [InlineData("DX de G4ZFE:       7071.0  EA7Z                                        0731Z", false)]
    [InlineData("DX de G4ZFE:      14195.0  FT8WW        FT8WW Crozet QRV               0731Z", false)]
    [InlineData("DX de G4ZFE:       7080.0  EA7Z         cq test                        0731Z", false)]
    public void Riconosce_gli_spot_FT8(string line, bool ft8)
    {
        var s = SpotParser.Parse(line)!;
        Assert.Equal(ft8, Ft8Spots.Is(s.FreqKHz, s.Mode, s.Comment));
    }

    [Fact]
    public void Dial_dai_bordi_della_voce()
    {
        Assert.Equal(14200.0, SsbMarks.Dial(14200.2, 14202.7));
        Assert.Equal(7130.0, SsbMarks.Dial(7127.3, 7129.8));
        Assert.Equal(7130.0, SsbMarks.Dial(7129.8, 7127.3));   // transverter che inverte: bordi scambiati
        Assert.Equal(144300.0, SsbMarks.Dial(144300.2, 144302.8));
    }

    [Theory]
    [InlineData(14010, false)] [InlineData(14200, true)] [InlineData(7074.5, false)] [InlineData(7130, true)] [InlineData(10120, false)]
    [InlineData(144050, false)] [InlineData(144174.5, false)] [InlineData(144300, true)] [InlineData(145500, true)]
    public void Solo_dove_si_parla(double khz, bool ok) => Assert.Equal(ok, SsbMarks.PhoneSegment(khz));

    [Fact]
    public void I_segni_svaniscono_e_tornano()
    {
        var m = new SsbMarks(); var t = new DateTime(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc);
        Assert.True(m.Heard(144300, 12, t));
        Assert.False(m.Heard(144300.1, 12, t.AddSeconds(10)));   // la stessa stazione: il tempo riparte
        Assert.True(m.Heard(144303, 12, t.AddSeconds(10)));
        Assert.False(m.Expire(t.AddSeconds(29), 20));
        Assert.True(m.Expire(t.AddSeconds(31), 20));
        Assert.Empty(m.All);
        Assert.True(m.Heard(144300, 12, t.AddSeconds(40)));
    }

    [Fact]
    public void Oltre_1500_Hz_la_frequenza_e_occupata()
    {
        var m = new SsbMarks(); var t = DateTime.UtcNow;
        m.Heard(144250, 12, t, 1.2); Assert.False(m.All[0].Occupied);
        m.Heard(144250, 12, t, 2.4); Assert.True(m.All[0].Occupied);
        for (int i = 0; i < 10; i++) m.Heard(144250, 12, t, 1.1);
        Assert.True(m.All[0].Occupied);   // qualche parola stretta non la libera
        var (lo, hi) = SsbMarks.Extent(144250, 2.4); Assert.Equal(144250, SsbMarks.Dial(lo, hi), 1);
        (lo, hi) = SsbMarks.Extent(7150, 2.4); Assert.Equal(7150, SsbMarks.Dial(lo, hi), 1);
    }
}
