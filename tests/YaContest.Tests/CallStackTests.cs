// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

public class CallStackTests
{
    [Fact]
    public void Primo_arrivato_primo_lavorato_e_senza_ripetizioni()
    {
        var s = new CallStack();
        Assert.True(s.Add("dl1abc", 14085)); Assert.True(s.Add("OK2XYZ", 14085));
        Assert.False(s.Add("DL1ABC", 14085));
        Assert.Equal("DL1ABC", s.Next()); Assert.Equal("OK2XYZ", s.Next()); Assert.Null(s.Next());
    }

    [Theory]
    [InlineData("599")] [InlineData("TEST")] [InlineData("K1")] [InlineData("")] [InlineData(null)]
    public void Numeri_e_parole_non_entrano(string? w) => Assert.False(new CallStack().Add(w, 14085));

    [Fact]
    public void I_gia_collegati_si_saltano()
    {
        var s = new CallStack(); s.Add("DL1ABC", 14085); s.Add("OK2XYZ", 14085);
        Assert.Equal("OK2XYZ", s.Next(c => c == "DL1ABC")); Assert.Equal(0, s.Count);
    }

    [Fact]
    public void Cambiando_frequenza_si_vuota_ma_non_per_un_ritocco()
    {
        var s = new CallStack(); s.Add("DL1ABC", 14085);
        Assert.False(s.Moved(14085.3)); Assert.Equal(1, s.Count);
        Assert.True(s.Moved(14090)); Assert.Equal(0, s.Count); Assert.False(s.Moved(14100));
    }
}
