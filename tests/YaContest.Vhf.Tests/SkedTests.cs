using Xunit;
using YaContest.Core.Net;
using YaContest.Vhf;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf.Tests;

public class SkedTests
{
    [Fact]
    public void Dialogo_ora_e_frequenza()
    {
        var now = new DateTime(2026, 9, 5, 23, 50, 0, DateTimeKind.Utc);
        Assert.Equal(new DateTime(2026, 9, 6, 0, 15, 0, DateTimeKind.Utc), SkedDialog.ParseTime("00:15", now));
        Assert.Equal(new DateTime(2026, 9, 5, 23, 55, 0, DateTimeKind.Utc), SkedDialog.ParseTime("2355", now));
        Assert.Null(SkedDialog.ParseTime("25:00", now));
        Assert.Equal(144360, SkedDialog.ParseKHz("144.360"));
        Assert.Equal(144360, SkedDialog.ParseKHz("144,36"));
        Assert.Equal(144360, SkedDialog.ParseKHz("144360"));
        Assert.Equal(1296000, SkedDialog.ParseKHz("1296"));
        Assert.Equal(24048100, SkedDialog.ParseKHz("24048.1"));
        Assert.Null(SkedDialog.ParseKHz("abc"));
    }

    [Fact]
    public void Qso_dal_principale_e_sked_dal_protocollo()
    {
        var l = new MainLink(1);
        string? got = null;
        l.QsoLogged += (c, b) => got = c + "/" + b;
        l.Handle("{\"t\":\"qso\",\"call\":\"9A2AA\",\"loc\":\"JN75AA\",\"band\":\"2\"}");
        Assert.Equal("9A2AA/2", got);
        // tipi sconosciuti (es. da un principale più nuovo) ignorati
        l.Handle("{\"t\":\"qualcosa\",\"x\":1}");

        // messaggio diretto in formato 23001 → sked
        var f = KstProtocol.Parse("CH|2|1766275200|S51A|Joze|0|(IC8TEM) sked 144.370 cw 2130z|IC8TEM|");
        var h = SkedParser.Parse(f.Chat!.Call, f.Chat.To, f.Chat.Text, "IC8TEM", f.Chat.TimeUtc, null, "2");
        Assert.NotNull(h);
        Assert.Equal("S51A", h!.Call); Assert.Equal(144370, h.FreqKHz); Assert.Equal("CW", h.Mode);
        // riga telnet
        var c = KstTelnetParser.ParseMessage("2105Z DM5KM Klaus> (IC8TEM) pse sked 432.200 at 2140", new DateTime(2026, 9, 5, 21, 6, 0, DateTimeKind.Utc));
        var h2 = SkedParser.Parse(c!.Call, c.To, c.Text, "IC8TEM", c.TimeUtc, null, "2");
        Assert.Equal("DM5KM", h2!.Call); Assert.Equal(new DateTime(2026, 9, 5, 21, 40, 0, DateTimeKind.Utc), h2.TimeUtc);
    }
}
