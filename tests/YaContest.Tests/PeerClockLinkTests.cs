// YA-CONTEST — GPL-3.0-or-later
// Ora dei PC in rete: ping e pong con le ore nei due sensi, e versioni vecchie che non ne sanno niente.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.MultiOp;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class PeerClockLinkTests
{
    static PeerLinkOptions Opt(string st, int port, double ahead = 0) => new()
    {
        Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback,
        PingInterval = TimeSpan.FromMilliseconds(50), Clock = () => DateTime.UtcNow.AddSeconds(ahead),
    };

    static async Task Until(Func<bool> f) { for (int i = 0; i < 800 && !f(); i++) await Task.Delay(10); Assert.True(f()); }

    [Fact]
    public async Task BothSidesSeeTheDifference()
    {
        PeerClock atMaster = new(), atPc2 = new();
        using var m = new PeerLink(Opt("RUN", 0)); m.ClockSample += (s, a, b, c, d) => { lock (atMaster) atMaster.Add(s, a, b, c, d); }; m.Start();
        using var p = new PeerLink(Opt("PC2", m.Port, ahead: 60)); p.ClockSample += (s, a, b, c, d) => { lock (atPc2) atPc2.Add(s, a, b, c, d); }; p.Start();
        string? W(PeerClock c, double ahead) { lock (c) return c.Warning(DateTime.UtcNow.AddSeconds(ahead)); }
        await Until(() => W(atMaster, 0) != null && W(atPc2, 60) != null);
        Assert.Contains("PC2 è avanti di", W(atMaster, 0)); Assert.Contains("RUN è indietro di", W(atPc2, 60));
        lock (atMaster) Assert.InRange(atMaster.Of("PC2")!.Value.Offset.TotalSeconds, 59, 61);
    }

    /// <summary>La versione vecchia manda un ping vuoto: nessun pong per lei, e il collegamento resta su.</summary>
    [Fact]
    public async Task OldVersion_GetsNoPong_AndStaysConnected()
    {
        int samples = 0;
        using var m = new PeerLink(Opt("RUN", 0)); m.ClockSample += (_, _, _, _, _) => samples++; m.Start();
        using var tcp = new TcpClient(); await tcp.ConnectAsync(IPAddress.Loopback, m.Port);
        using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
        long seq = 0;
        Task Send(string t, object body) => wr.WriteLineAsync(PeerProtocol.Encode(t, "OLD", ++seq, body, ""));
        await Send(PeerProtocol.Hello, new { Station = "OLD", Proto = 1, Version = "0.9.4" });
        await Send(PeerProtocol.Ping, new { });
        await Send(PeerProtocol.Pong, new { });           // vuoto: si ignora
        await Send(PeerProtocol.TxReq, new { Id = 7, Band = "20", Tx = 1 });
        var seen = new List<string>();
        while (!seen.Contains(PeerProtocol.TxRes) || !seen.Contains(PeerProtocol.Ping))
        {
            var read = rd.ReadLineAsync();
            Assert.Same(read, await Task.WhenAny(read, Task.Delay(8000)));
            seen.Add(PeerProtocol.Decode((await read)!, "", 0, out _)!.T);
        }
        Assert.DoesNotContain(PeerProtocol.Pong, seen); Assert.Equal(0, samples);
        Assert.Contains(m.Peers, x => x.Station == "OLD");
    }
}
