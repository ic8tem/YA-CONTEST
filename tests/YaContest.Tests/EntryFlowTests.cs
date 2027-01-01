// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Inserimento: sigle HQ, VFO girato in S&amp;P, «NR?» dopo il QSO, messaggio che non parte.</summary>
public class EntryFlowTests
{
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static StationInfo Me() => new() { Call = "IC8TEM", CqZone = 15, ItuZone = 28 };

    // ------------------------------------------------------------------ IARU HF: zona o sigla dell'associazione
    static ExchangeField ItuField(string contest) => new ScoringEngine(Def(contest), Me(), null).FieldsFor("DA0HQ").First(f => f.Kind == "ituzone");

    [Theory]
    [InlineData("28", true)] [InlineData("90", true)] [InlineData("DARC", true)] [InlineData("AC", true)] [InlineData("R1", true)] [InlineData("NATO", true)]
    [InlineData("128", false)] [InlineData("0", false)] [InlineData("4U", false)] [InlineData("", false)] [InlineData("DA-C", false)]
    public void IARU_zona_o_sigla(string v, bool ok) => Assert.Equal(ok, EntryLine.ValidItuZone(ItuField("IARUHF"), v));

    [Fact]
    public void IARU_le_sigle_non_diventano_numeri()
    {
        var f = ItuField("IARUHF");
        Assert.True(f.Hq); Assert.True(EntryLine.IsSociety(f, "NATO")); Assert.True(EntryLine.IsSociety(f, "AC"));
        Assert.False(EntryLine.IsSociety(f, "2N"));                     // 29 abbreviato
        var plain = new ExchangeField { Kind = "ituzone" };             // contest senza sigle
        Assert.False(EntryLine.IsSociety(plain, "TN")); Assert.False(EntryLine.ValidItuZone(plain, "DARC")); Assert.True(EntryLine.ValidItuZone(plain, "28"));
    }

    [Fact]
    public void IARU_a_una_stazione_HQ_non_si_propone_la_zona()
    {
        var f = ItuField("IARUHF");
        Assert.True(EntryLine.SendsSociety(f, "DA0HQ")); Assert.True(EntryLine.SendsSociety(f, "tm0hq "));
        Assert.False(EntryLine.SendsSociety(f, "DA0H")); Assert.False(EntryLine.SendsSociety(f, "DL1ABC"));
        Assert.False(EntryLine.SendsSociety(new ExchangeField { Kind = "ituzone" }, "DA0HQ"));
    }

    [Theory]
    [InlineData("CQWWSSB", Mode.FM, false)] [InlineData("CQWWSSB", Mode.SSB, false)] [InlineData("CQWWSSB", Mode.RTTY, true)] [InlineData("CQWWCW", Mode.SSB, true)]
    public void Avviso_0_punti_secondo_il_contest(string contest, Mode m, bool warn) =>
        Assert.Equal(warn, new ScoringEngine(Def(contest), Me(), null).ModeWarning(m) != null);
}
