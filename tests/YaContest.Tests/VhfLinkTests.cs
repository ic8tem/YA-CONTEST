using System.Net.Sockets;
using System.Text.Json;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class VhfLinkTests
{
    [Fact]
    public async Task Hello_qso_e_comandi()
    {
        var port = 12871 + Random.Shared.Next(100);
        using var srv = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM", MyLoc = "JN70DS", Band = "2", Qsos = { new VhfLinkQso { Call = "9A1A", Loc = "JN75AA", Band = "2" } } }, port);
        var got = new TaskCompletionSource<(string, JsonElement)>();
        srv.Command += (t, e) => got.TrySetResult((t, e));
        srv.Start();
        using var c = new TcpClient(); await c.ConnectAsync("127.0.0.1", port);
        var r = new StreamReader(c.GetStream()); var w = new StreamWriter(c.GetStream()) { AutoFlush = true, NewLine = "\n" };
        var hello = JsonDocument.Parse((await r.ReadLineAsync())!).RootElement;
        Assert.Equal("hello", hello.GetProperty("t").GetString());
        Assert.Equal("9A1A", hello.GetProperty("qsos")[0].GetProperty("call").GetString());
        for (int i = 0; i < 50 && srv.Clients == 0; i++) await Task.Delay(20);
        srv.SendQso("S51A", "JN76AA", "2");
        var q = JsonDocument.Parse((await r.ReadLineAsync())!).RootElement;
        Assert.Equal("qso", q.GetProperty("t").GetString()); Assert.Equal("S51A", q.GetProperty("call").GetString());
        await w.WriteLineAsync("{\"t\":\"rotor\",\"az\":45}");
        var (t, e) = await got.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal("rotor", t); Assert.Equal(45, e.GetProperty("az").GetDouble());
    }
}
