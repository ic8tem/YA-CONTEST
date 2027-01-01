// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;

namespace YaContest.Tests;

/// <summary>Sigle equivalenti (NL = NF, Terranova): lo scambio già noto si propone com'è stato dato, anche se in elenco c'è l'altra sigla.</summary>
public class KnownExchangeSameTests
{
    static readonly ExchangeField Field = new() { Id = "state", Kind = "state", List = "prova", Same = new() { ["NL"] = "NF" } };
    static bool InList(string list, string v) => v is "NF" or "ON";

    [Theory]
    [InlineData("NL", "NL")]
    [InlineData("NF", "NF")]
    [InlineData("XX", "")]
    public void DalLogEDallaCallHistory(string dato, string atteso)
    {
        Assert.Equal(atteso, KnownExchange.Values("VO1ABC", new[] { Field }, _ => dato, null, null, InList)[0]);
        var h = new Dictionary<string, string> { ["state"] = dato };
        Assert.Equal(atteso, KnownExchange.Values("VO1ABC", new[] { Field }, _ => null, h, null, InList)[0]);
    }
}
