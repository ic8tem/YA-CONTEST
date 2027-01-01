// YA-CONTEST — GPL-3.0-or-later
// «Modifica QSO»: il rapporto di serie segue il modo, e i dati impossibili si segnalano come alla registrazione.
using YaContest.Core.Contest;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class QsoEditCheckTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static readonly YaContest.Core.Data.ValueLists Lists = YaContest.Core.Data.ValueLists.LoadFolder(Path.Combine(Root(), "data", "lists"));
    static ScoringEngine Eng(string id) => new(ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json"))), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28, Locator = "JN70CN", Province = "NA" }, Cty);

    [Theory]
    [InlineData("599", Mode.CW, Mode.SSB, "59")]
    [InlineData("59", Mode.SSB, Mode.CW, "599")]
    [InlineData("599", Mode.CW, Mode.RTTY, "599")]
    [InlineData("579", Mode.CW, Mode.SSB, "579")]   // scritto apposta: non si tocca
    [InlineData("-12", Mode.FT8, Mode.SSB, "-12")]
    [InlineData("59", Mode.CW, Mode.SSB, "59")]     // non era quello di serie del CW
    [InlineData("", Mode.CW, Mode.SSB, "")]
    public void RapportoSegueIlModo(string rst, Mode from, Mode to, string want) => Assert.Equal(want, QsoEdit.RstForMode(rst, from, to));

    [Fact]
    public void RapportoDentroLoScambioInviato()
    {
        Assert.Equal("59 15", QsoEdit.SentForMode("599 15", Mode.CW, Mode.SSB));
        Assert.Equal("599 123", QsoEdit.SentForMode("59 123", Mode.SSB, Mode.CW));
        Assert.Equal("579 15", QsoEdit.SentForMode("579 15", Mode.CW, Mode.SSB));
        Assert.Equal("", QsoEdit.SentForMode("", Mode.CW, Mode.SSB));
    }

    [Theory]
    [InlineData("CQWWCW", "K1ABC", "20", new[] { "599", "05" }, null)]
    [InlineData("CQWWCW", "K1ABC", "20", new[] { "599", "82" }, "«82» non è una zona CQ (1–40)")]
    [InlineData("CQWWCW", "K1ABC", "20", new[] { "599", "" }, null)]   // vuoto: lo dicono gli altri controlli
    [InlineData("IAC", "IK1ABC", "2", new[] { "59", "001", "JN61F" }, "«JN61F» non è un locatore")]
    [InlineData("ARIDX", "IK1ABC", "20", new[] { "599", "TO" }, null)]
    [InlineData("ARIDX", "IK1ABC", "20", new[] { "599", "QQ" }, "«QQ» non è nell'elenco ammesso")]
    public void DatoImpossibile(string id, string call, string band, string[] v, string? text)
    {
        var bad = ExchangeCheck.Invalid(Eng(id), call, v, band, false, Lists);
        if (text == null) Assert.Null(bad); else Assert.Contains(text, bad!.Value.Message);
    }

    [Fact]
    public void NumeriTagliati_SoloAllaRegistrazione()
    {
        var v = new[] { "5NN", "TN" };
        Assert.NotNull(ExchangeCheck.Invalid(Eng("CQWWCW"), "K1ABC", v, "20", false, Lists));
        Assert.Equal("TN", v[1]);
        Assert.Null(ExchangeCheck.Invalid(Eng("CQWWCW"), "K1ABC", v, "20", true, Lists));
        Assert.Equal("09", v[1]);
    }

    /// <summary>IARU HF: la sigla di una stazione HQ è ammessa e non diventa un numero, neanche coi numeri tagliati.</summary>
    [Theory]
    [InlineData("DARC")]
    [InlineData("AC")]
    [InlineData("NATO")]
    public void IaruHf_SiglaHq_AmmessaENonTagliata(string sigla)
    {
        var v = new[] { "599", sigla };
        Assert.Null(ExchangeCheck.Invalid(Eng("IARUHF"), "DA0HQ", v, "20", true, Lists));
        Assert.Equal(sigla, v[1]);
    }
}
