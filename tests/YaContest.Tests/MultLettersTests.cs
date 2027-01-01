// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Lettere dei modi nelle caselle della finestra dei moltiplicatori (Ctrl+M).</summary>
public class MultLettersTests
{
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static string Text(IEnumerable<MultLetter> c) => string.Concat(c.Select(x => x.Done ? x.Letter : char.ToLowerInvariant(x.Letter)));

    [Theory]
    [InlineData("ARIDX", "CSR")]
    [InlineData("ARISEZHF", "CSR")]
    [InlineData("IOTA", "CS")]
    [InlineData("RUSWWMM", "CSD")]      // RTTY e PSK insieme: digitali
    [InlineData("QP_SC", "CSD")]
    [InlineData("CQWWRTTY", "R")]
    [InlineData("ONCONTESTVHF", "CS")]  // FM è fonia
    public void Lettere_DaiModiDellaDefinizione(string id, string want) => Assert.Equal(want, string.Concat(MultLetters.Of(Def(id)).Select(x => x.Letter)));

    [Fact]
    public void Casella_OrdineFisso_EMancanti()
    {
        var d = Def("ARISEZHF"); var per = d.Mults.First(m => m.Per == "bandmode");
        Assert.Equal("csr", Text(MultLetters.Cell(d, Array.Empty<Mode>())));
        Assert.Equal("cSR", Text(MultLetters.Cell(d, new[] { Mode.RTTY, Mode.SSB, Mode.SSB })));
        Assert.Equal("CSR", Text(MultLetters.Cell(d, new[] { Mode.RTTY, Mode.FM, Mode.CW })));
        Assert.Equal("20 m: fatto in SSB e RTTY, manca in CW", MultLetters.Tip("20", per, MultLetters.Cell(d, new[] { Mode.RTTY, Mode.SSB })));
        Assert.Equal("20 m: fatto in tutti i modi", MultLetters.Tip("20", per, MultLetters.Cell(d, new[] { Mode.RTTY, Mode.SSB, Mode.CW })));
        Assert.Equal("20 m: non ancora fatto", MultLetters.Tip("20", per, MultLetters.Cell(d, Array.Empty<Mode>())));
    }

    [Fact]
    public void DoveSiVedono()
    {
        bool On(string id) => Def(id).Mults.Any(m => MultLetters.Applies(Def(id), m));
        Assert.True(On("IOTA")); Assert.True(On("PACC"));
        Assert.False(On("IARUHF")); Assert.False(On("CQWWCW"));          // solo per banda: la spunta di prima
        // ARI DX: per il regolamento il moltiplicatore vale una volta per banda, ma le lettere dicono in che modi è fatto
        var ari = Def("ARIDX");
        Assert.All(ari.Mults, m => { Assert.Equal("band", m.Per); Assert.True(MultLetters.Applies(ari, m)); });
        Assert.Equal("15 m: fatto in CW (vale una volta per banda)", MultLetters.Tip("15", ari.Mults[0], MultLetters.Cell(ari, new[] { Mode.CW })));
    }
}
