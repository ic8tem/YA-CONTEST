using System.Net.Sockets;
using System.Text.Json;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class KstFreqTests
{
    static readonly Band[] Two = { Band.FromName("2")! };

    [Theory]
    [InlineData("QRV 144.300", 144300)]
    [InlineData("cq 144.050 cw JN61", 144050)]
    [InlineData("pse 144,370 ssb", 144370)]
    [InlineData("now 144.3 ssb", 144300)]
    [InlineData("listening 144174 FT8", 144174)]
    [InlineData("QRV 144.300.", 144300)]
    [InlineData("on 144.2905 cw", 144290.5)]
    public void Frequenza_nella_banda(string text, double khz)
    {
        var f = KstFreq.Find(text, Two, "2");
        Assert.Equal(new[] { khz }, f);
    }

    [Theory]
    [InlineData("tnx 59 JN75 73")]
    [InlineData("QSO at 14.30 utc")]
    [InlineData("432.200 now")]          // fuori dai 2 m
    [InlineData("call 9A2AA locator JN75AA")]
    [InlineData("1.2.2026 test")]
    [InlineData("")]
    public void Niente_fuori_banda(string text) => Assert.Empty(KstFreq.Find(text, Two, "2"));

    [Fact]
    public void Abbreviazione_nella_banda_attuale()
    {
        Assert.Equal(new[] { 144370.0 }, KstFreq.Find("sked .370 cw?", Two, "2"));
        Assert.Equal(new[] { 432370.0 }, KstFreq.Find("sked .370 cw?", new[] { Band.FromName("70cm")! }, "70cm"));
        Assert.Empty(KstFreq.Find("sked .370 cw?", Two, null));   // senza banda non si indovina
    }

    [Fact]
    public void Piu_frequenze_e_tutte_le_bande_vhf()
    {
        var f = KstFreq.Find("QRV 144.300 + 432.200 + 1296.150, 10368.100 later; 7.074 no", null, "2");
        Assert.Equal(new[] { 144300.0, 432200.0, 1296150.0, 10368100.0 }, f);
        Assert.Equal(new[] { 144300.0 }, KstFreq.Find("144.300 144300 144,30", null, "2"));   // stessa frequenza una volta
    }

    [Fact]
    public void Locatore_nel_testo()
    {
        Assert.Equal("JN75AA", KstFreq.Locator("cq 144.300 jn75aa"));
        Assert.Equal("", KstFreq.Locator("cq 144.300 JN75"));
    }

    [Fact]
    public async Task Messaggio_kstfreq_dal_modulo()
    {
        var port = 12771 + Random.Shared.Next(90);
        using var srv = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM", Band = "2" }, port);
        var got = new TaskCompletionSource<(string, JsonElement)>();
        srv.Command += (t, e) => got.TrySetResult((t, e));
        srv.Start();
        using var c = new TcpClient(); await c.ConnectAsync("127.0.0.1", port);
        var r = new StreamReader(c.GetStream()); var w = new StreamWriter(c.GetStream()) { AutoFlush = true, NewLine = "\n" };
        await r.ReadLineAsync();   // hello
        var msg = new VhfLinkKstSpot { Call = "9A2AA", Loc = "JN75AA", FreqKHz = 144300, Text = "cq 144.300", TimeUtc = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc) };
        await w.WriteLineAsync(JsonSerializer.Serialize(msg));
        var (t, e) = await got.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("kstfreq", t);
        Assert.Equal("9A2AA", e.GetProperty("call").GetString());
        Assert.Equal(144300, e.GetProperty("freqKHz").GetDouble());
        Assert.Equal(new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc), e.GetProperty("time").GetDateTime().ToUniversalTime());
    }
}
