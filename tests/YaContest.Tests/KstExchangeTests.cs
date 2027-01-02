// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Net;
using Xunit;

public class KstExchangeTests
{
    [Theory]
    [InlineData("59 023")] [InlineData("59023")] [InlineData("599 001 JN70CN")] [InlineData("ur 59 JN70CN")] [InlineData("you are 59 nr 23")]
    [InlineData("599-045")] [InlineData("5nn 012")] [InlineData("rr 55 nr 7")] [InlineData("59+ 145")] [InlineData("52 041 JN70")]
    [InlineData("(IK2ABC) 59 023 JN70CN")] [InlineData("IK2ABC 59 23")] [InlineData("nr 45 rst 59")] [InlineData("sent 599 and 123")]
    [InlineData("144.250: 59 023")] [InlineData("JN70CN 41")]
    public void Dati_del_qso(string text) => Assert.True(KstExchange.HasQsoData(text));

    [Theory]
    [InlineData("pse 144.250 ssb")] [InlineData("sked 144.300 1430")] [InlineData("QTF 330")] [InlineData("qtf 59 now")] [InlineData("beaming 45 deg")]
    [InlineData("hi, I am in JN70CN")] [InlineData("JN70CN 100w 9 el")] [InlineData("JN70CN, 850 km")] [InlineData("JN70CN qtf 330 144.265")]
    [InlineData("JN70CN 1000m asl")] [InlineData("73 de IC8TEM JN70CN")] [InlineData("IC8TEM JN70CN 144.300 at 2130")] [InlineData("you are 59 here")]
    [InlineData("heard you 52 in qsb")] [InlineData("try 432.200 in 5 min")] [InlineData("qrv 144 432 1296")] [InlineData("59 144.300")]
    [InlineData("59 on 144")] [InlineData("AS 2 planes 14:35 144.265")] [InlineData("JN70CN 23 cm 10w")] [InlineData("nr 45?")] [InlineData("tnx qso 73")]
    [InlineData("JN70CN 50w 2x9el 45°")] [InlineData("")] [InlineData(null)]
    public void Niente_falsi_allarmi(string? text) => Assert.False(KstExchange.HasQsoData(text));

    [Fact]
    public void Primo_invio_avvisa_secondo_manda()
    {
        var g = new KstSendGuard();
        Assert.True(g.MaySend("IK2ABC", "pse 144.250", true));
        Assert.False(g.MaySend("IK2ABC", "59 023", true));
        Assert.True(g.MaySend("IK2ABC", "59 023", true));
        Assert.False(g.MaySend("IK2ABC", "59 023", true));    // mandato: il prossimo ricomincia
        Assert.False(g.MaySend("IK2ABC", "59 024", true));    // testo cambiato
        Assert.False(g.MaySend("S51ZO", "59 024", true));     // destinatario cambiato
        g.Reset(); Assert.False(g.MaySend("S51ZO", "59 024", true));
        Assert.True(g.MaySend("S51ZO", "59 025", false));     // senza contest o controllo spento
    }
}
