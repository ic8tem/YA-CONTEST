// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorAutoRuleTests
{
    [Theory]
    [InlineData(1800, RotorBandGroup.Hf)]
    [InlineData(28000, RotorBandGroup.Hf)]
    [InlineData(50000, RotorBandGroup.Vhf50)]
    [InlineData(70000, RotorBandGroup.Vhf50)]
    [InlineData(144000, RotorBandGroup.Vhf144)]
    public void Gruppi(double khz, RotorBandGroup g) => Assert.Equal(g, RotorAutoRule.Group(khz));

    [Fact]
    public void Regole()
    {
        Assert.False(RotorAutoRule.Turn(RotorAutoMode.Never, 90, 0, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.Always, 1, 0, 30));
        Assert.False(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 355, 8, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 340, 8, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 340, null, 30));
        Assert.False(RotorAutoRule.OutOfLobe(190, 8, 60, bidirectional: true));
        Assert.False(RotorAutoRule.OutOfLobe(90, null, 30));
    }
}
