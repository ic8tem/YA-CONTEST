// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

public class SpotRulesTests
{
    static readonly DateTime Now = new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    static Qso Q(string call, double khz, double minAgo, long id = 0) => new() { Id = id, Call = call, FreqKHz = khz, Band = Band.FromKHz(khz)!.Name, Mode = Mode.CW, TimeUtc = Now.AddMinutes(-minAgo) };

    [Fact]
    public void LastQso_WithItsOwnFrequency()
    {
        var q = SpotRules.LastQso(new[] { Q("VK9XX", 21018, 3), Q("DL1ABC", 14020, 8) }, Now, out var why);
        Assert.Equal("VK9XX", q!.Call); Assert.Equal(21018, q.FreqKHz); Assert.Equal("", why);
    }

    [Fact]
    public void OlderThanTenMinutes_IsNotSent()
    {
        Assert.NotNull(SpotRules.LastQso(new[] { Q("VK9XX", 21018, 10) }, Now, out _));
        Assert.Null(SpotRules.LastQso(new[] { Q("VK9XX", 21018, 10.1) }, Now, out var why));
        Assert.Contains("VK9XX", why); Assert.Contains("10 minuti", why);
    }

    [Fact]
    public void EmptyLog_XQso_AndMissingFrequency()
    {
        Assert.Null(SpotRules.LastQso(Array.Empty<Qso>(), Now, out var why)); Assert.Contains("nominativo", why);
        var x = Q("VK9XX", 21018, 1); x.XQso = true;
        Assert.Equal("DL1ABC", SpotRules.LastQso(new[] { Q("DL1ABC", 21020, 4), x }, Now, out _)!.Call);
        Assert.Null(SpotRules.LastQso(new[] { Q("VK9XX", 21000, 1) }, Now, out why)); Assert.Contains("frequenza", why);   // 21000 = segnaposto
    }

    [Fact]
    public void MultiOp_OnlyOwnQsos() =>
        Assert.Equal("DL1ABC", SpotRules.LastQso(new[] { Q("DL1ABC", 14020, 4, 1), Q("VK9XX", 21018, 1, 2) }, Now, out _, q => q.Id == 1)!.Call);

    static string Dir() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return Path.Combine(d, "data", "contests"); }
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Dir(), id + ".json")));

    [Theory]
    [InlineData("CQWWCW", Mode.CW, true)]
    [InlineData("CQWWSSB", Mode.SSB, true)]
    [InlineData("CQWPXRTTY", Mode.RTTY, true)]
    [InlineData("9ADX", Mode.CW, true)]
    [InlineData("9ADX", Mode.SSB, false)]
    [InlineData("WWPMC", Mode.CW, true)]
    [InlineData("WWPMC", Mode.SSB, false)]
    [InlineData("IOTA", Mode.CW, false)]
    [InlineData("SPDX", Mode.SSB, false)]
    [InlineData("NAQPCW", Mode.CW, false)]   // dipende dalla categoria: resta l'avviso generico
    public void SelfSpot_ByDefinition(string id, Mode mode, bool forbidden) => Assert.Equal(forbidden, SpotRules.SelfSpotForbidden(Def(id).Rules, mode));

    [Fact]   // il divieto c'è solo dove le note della definizione ne parlano già
    public void SelfSpot_OnlyWhereTheNotesSayIt()
    {
        int n = 0;
        foreach (var f in Directory.GetFiles(Dir(), "*.json"))
        {
            var text = File.ReadAllText(f);
            var list = ContestDefinition.FromJson(text).Rules?.SelfSpotForbidden;
            if (list is not { Count: > 0 }) continue;
            n++;
            Assert.All(list, x => Assert.Contains(x, new[] { "*", "CW", "SSB", "DIGI" }));
            Assert.Matches("(?i)auto-?spot|self-? ?spot", text.Replace("selfSpotForbidden", ""));
        }
        Assert.True(n > 80, n + " definizioni");
    }

    [Fact]
    public void SelfSpot_NoContest() => Assert.False(SpotRules.SelfSpotForbidden(null, Mode.CW));
}
