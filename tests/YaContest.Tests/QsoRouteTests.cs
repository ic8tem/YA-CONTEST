using System.Net;
using System.Net.Sockets;
using System.Text;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class QsoRouteTests
{
    static Qso Q() => new() { Id = 7, Call = "DL1ABC", Band = "20", FreqKHz = 14025, Mode = Mode.CW, TimeUtc = new DateTime(2026, 12, 21, 10, 0, 0, DateTimeKind.Utc), SentExch = "599 001", RcvdExch = new[] { "599", "15" } };
    static readonly StationInfo Me = new() { Call = "IC8TEM", Locator = "JN70DS" };

    static async Task<byte[]> Receive(UdpClient u)
    {
        var r = await u.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(3));
        return r.Buffer;
    }

    [Fact]
    public async Task Due_vie_HamConnect_e_log_di_stazione()
    {
        using var hc = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var log = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        int pHc = ((IPEndPoint)hc.Client.LocalEndPoint!).Port, pLog = ((IPEndPoint)log.Client.LocalEndPoint!).Port;
        using var r = new QsoRouter(new[]
        {
            new QsoRoute { Name = "HamConnect", Enabled = true, Format = "n1mm", Target = $"127.0.0.1:{pHc}", StationCall = "ii8yac" },
            new QsoRoute { Name = "Log", Enabled = true, Format = "wsjtx", Target = $"localhost:{pLog}" },
            new QsoRoute { Name = "Spenta", Enabled = false, Format = "adif", Target = $"127.0.0.1:{pLog}" },
        });
        Assert.Equal(2, r.Count);
        r.Logged(Q(), Me, "CQ-WW-CW", new AdifOptions());

        var xml = Encoding.UTF8.GetString(await Receive(hc));
        Assert.Contains("<contactinfo>", xml);
        Assert.Contains("<mycall>II8YAC</mycall>", xml);   // stazione speciale dell'Award
        Assert.Contains("<call>DL1ABC</call>", xml);

        var m = Assert.IsType<WsjtxLoggedAdif>(WsjtxCodec.Decode(await Receive(log)));
        Assert.Equal(QsoRouter.ClientId, m.Id);
        Assert.Contains("<CALL:6>DL1ABC", m.Adif, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("IC8TEM", m.Adif);                  // senza nominativo di via: il proprio

        // correzioni e cancellazioni: solo la via N1MM
        r.Updated(Q(), Me, "CQ-WW-CW");
        Assert.Contains("<contactdelete>", Encoding.UTF8.GetString(await Receive(hc)));
        Assert.Contains("<contactreplace>", Encoding.UTF8.GetString(await Receive(hc)));
        r.Deleted(Q(), Me, "CQ-WW-CW");
        Assert.Contains("<contactdelete>", Encoding.UTF8.GetString(await Receive(hc)));
        log.Client.ReceiveTimeout = 300;
        Assert.Throws<SocketException>(() => { IPEndPoint? ep = null; log.Receive(ref ep); });
    }

    [Fact]
    public void Formato_ADIF_e_destinazioni()
    {
        var b = QsoRouter.Build(new QsoRoute { Format = "adif", StationCall = "II8YAC" }, Q(), Me, "", new AdifOptions());
        var t = Encoding.UTF8.GetString(b);
        Assert.Contains("<eor>", t, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("II8YAC", t);
        Assert.Equal("IC8TEM", Me.Call);                  // la copia non tocca la stazione vera
        var eps = QsoRouter.ParseTargets("127.0.0.1:12060; 192.168.1.10 localhost:2238", 2237);
        Assert.Equal(new[] { 12060, 2237, 2238 }, eps.Select(e => e.Port));
        Assert.Empty(QsoRouter.ParseTargets("nonunip:12", 1));
    }

    [Fact]
    public void Vie_predefinite()
    {
        var d = QsoRoute.Defaults(true, "127.0.0.1:12060");
        Assert.True(d[0].Enabled); Assert.Equal("n1mm", d[0].Format);
        Assert.False(d[1].Enabled); Assert.Equal("127.0.0.1:2237", d[1].Target);
    }
}
