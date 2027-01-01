// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using Xunit;

public class SkimmerShownTests
{
    [Theory]   // skimmer: chi risponde a un altro
    [InlineData(true, false, false, true)]
    [InlineData(false, false, false, false)]     // HF: di serie no
    [InlineData(false, false, true, true)]       // VHF: di serie sì
    [InlineData(false, true, false, true)]       // beacon
    public void Skimmer_InQso_Defaults(bool calling, bool beacon, bool vhf, bool shown) => Assert.Equal(shown, SpotFilter.SkimmerShows(calling, beacon, vhf, false, true));

    [Fact]
    public void Skimmer_InQso_SeparateChoices()
    {
        Assert.True(SpotFilter.SkimmerShows(false, false, false, true, false));
        Assert.False(SpotFilter.SkimmerShows(false, false, true, true, false));
    }
}
