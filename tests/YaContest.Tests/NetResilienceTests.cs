// YA-CONTEST — GPL-3.0-or-later
// Collegamenti che si rompono senza dirlo: cluster muto, modulo VHF fermo, QSO rifiutato da Club Log, WSJT-X di un altro PC.
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class NetResilienceTests
{
    static async Task Until(Func<bool> f, string what) { for (int i = 0; i < 1000 && !f(); i++) await Task.Delay(10); Assert.True(f(), what); }

    // ------------------------------------------------------------------ C10
    [Fact]
    public async Task ClusterMuto_SiProvaConUnaRigaVuota_PoiCiSiRicollega()
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        using var cl = new ClusterClient("127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port, "IC8TEM") { ReconnectDelay = TimeSpan.FromMilliseconds(50), ProbeAfter = TimeSpan.FromMilliseconds(200), SilenceLimit = TimeSpan.FromMilliseconds(1000) };
        var said = new List<string>(); cl.StatusChanged += s => { lock (said) said.Add(s); };
        cl.Start();
        using var a = await l.AcceptTcpClientAsync(); var s = a.GetStream();
        await s.WriteAsync(Encoding.ASCII.GetBytes("login: "));
        using var r = new StreamReader(s);
        Assert.Equal("IC8TEM", await r.ReadLineAsync()); Assert.Equal("", await r.ReadLineAsync());
        // finché parla, anche poco, resta
        for (int i = 0; i < 6; i++) { await Task.Delay(300); await s.WriteAsync(Encoding.ASCII.GetBytes("ciao\r\n")); }
        lock (said) Assert.DoesNotContain(said, x => x.Contains("non manda"));
        using var b = await l.AcceptTcpClientAsync().WaitAsync(TimeSpan.FromSeconds(10));   // poi tace: si ricollega da solo
        lock (said) Assert.Contains(said, x => x.Contains("non manda più niente"));
        l.Stop();
    }

    [Fact]
    public void ClusterCheNonRisponde_NonBloccaLaChiusura()
    {
        // 192.0.2.1 è un indirizzo per la documentazione: non esiste, e chi ci si collega aspetta
        var cl = new ClusterClient("192.0.2.1", 7300, "IC8TEM") { ConnectTimeout = TimeSpan.FromSeconds(60) };
        cl.Start(); Thread.Sleep(200);
        var t = Stopwatch.StartNew(); cl.Dispose(); Assert.True(t.ElapsedMilliseconds < 1500, $"{t.ElapsedMilliseconds} ms");
        Assert.Equal("Non connesso", cl.LastStatus);
    }

    [Fact]
    public void KeepAlive_SiAccende()
    {
        using var s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        TcpKeepAlive.Set(s, 60, 10); Assert.NotEqual(0, (int)s.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive)!);
    }

    // ------------------------------------------------------------------ D14
    [Fact]
    public void WsjtxDiUnAltroPc_SiIgnora_ESiDiceUnaVolta()
    {
        using var w = new WsjtxServer(0, IPAddress.Loopback); var got = new List<string>(); var told = new List<IPAddress>();
        w.QsoLogged += q => got.Add(q.DxCall); w.Decoded += d => got.Add(d.Message); w.OtherPcIgnored += told.Add;
        byte[] Q(string call) => WsjtxCodec.Encode(new WsjtxQsoLogged("WSJT-X") { DxCall = call, TimeOn = DateTime.UtcNow, TimeOff = DateTime.UtcNow });
        var other = new IPEndPoint(IPAddress.Parse("192.0.2.7"), 5000);
        w.Handle(WsjtxCodec.Encode(new WsjtxDecode("WSJT-X", true, TimeSpan.Zero, -5, 0.1, 800, "~", "CQ DL1ABC JO62", false, false)), other); Assert.Empty(told);
        w.Handle(Q("K1A"), other); w.Handle(Q("K1B"), other);
        Assert.Empty(got); Assert.Equal(other.Address, Assert.Single(told)); Assert.Empty(w.ClientIds);
        w.Handle(Q("K1C"), new IPEndPoint(IPAddress.Loopback, 5000)); Assert.Equal("K1C", Assert.Single(got));
        // l'indirizzo di rete di questo PC: col multicast arriva così anche dal programma accanto
        var mine = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork);
        if (mine != null) { w.Handle(Q("K1D"), new IPEndPoint(mine, 5000)); Assert.Equal(2, got.Count); }
        w.ThisPcOnly = false; w.Handle(Q("K1E"), other); Assert.Contains("K1E", got);
    }

    // ------------------------------------------------------------------ C18
    sealed class Web : HttpMessageHandler
    {
        public Func<string, (HttpStatusCode, string)> Reply = _ => (HttpStatusCode.OK, "OK"); public readonly List<string> Calls = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage m, CancellationToken ct)
        {
            var b = Uri.UnescapeDataString(await m.Content!.ReadAsStringAsync(ct)); var call = new[] { "K1A", "K1B", "K1C" }.First(b.Contains); Calls.Add(call);
            var (c, t) = Reply(call); return new HttpResponseMessage(c) { Content = new StringContent(t) };
        }
    }

    static (ClubLogClient, SendQueue<Qso>, ClubLogSender<Qso>, List<string>) Sender(Web w)
    {
        var cl = new ClubLogClient(w) { Email = "op@example.org", Password = "x", Callsign = "IC8TEM", ApiKey = "K" }; var q = new SendQueue<Qso>(); var said = new List<string>();
        foreach (var c in new[] { "K1A", "K1B", "K1C" }) q.Enqueue(new Qso { Call = c, Band = "20", Mode = Mode.CW, FreqKHz = 14025, TimeUtc = new(2026, 11, 28, 3, 7, 0, DateTimeKind.Utc) });
        var s = new ClubLogSender<Qso>(cl, q, (x, ct) => cl.UploadQsoAsync(x, new StationInfo { Call = "IC8TEM" }, ct), x => $"{x.Call} delle {x.TimeUtc:HH:mm}"); s.Say += said.Add;
        return (cl, q, s, said);
    }

    [Fact]
    public async Task ClubLog_UnQsoRifiutato_SiDice_ENonFermaGliAltri()
    {
        var w = new Web { Reply = c => c == "K1A" ? (HttpStatusCode.BadRequest, "Invalid ADIF") : (HttpStatusCode.OK, "OK") }; var (_, q, s, said) = Sender(w);
        for (int i = 0; i < 4; i++) await s.StepAsync(default);
        Assert.Equal(new[] { "K1A", "K1B", "K1C" }, w.Calls); Assert.False(q.TryPeek(out _));
        var t = Assert.Single(said); Assert.Contains("K1A delle 03:07", t); Assert.Contains("Invalid ADIF", t);
    }

    [Fact]
    public async Task ClubLog_ErroreDelServer_RestaInCoda_MaPassanoGliAltri()
    {
        bool down = true;
        var w = new Web { Reply = c => down && c == "K1A" ? (HttpStatusCode.InternalServerError, "boom") : (HttpStatusCode.OK, "OK") }; var (_, q, s, said) = Sender(w);
        Assert.Equal(TimeSpan.FromMinutes(1), await s.StepAsync(default)); await s.StepAsync(default); await s.StepAsync(default);
        Assert.True(q.TryPeek(out var left)); Assert.Equal("K1A", left.Call); Assert.Empty(said);
        down = false; await s.StepAsync(default); Assert.False(q.TryPeek(out _));
    }

    [Fact]
    public async Task ClubLog_AccessoRifiutato_TieneTutto_ELoRicorda()
    {
        var w = new Web { Reply = _ => (HttpStatusCode.Forbidden, "Login rejected") }; var (cl, q, s, said) = Sender(w); s.RemindEvery = TimeSpan.FromMilliseconds(50);
        await s.StepAsync(default); await s.StepAsync(default); await s.StepAsync(default);
        Assert.Single(w.Calls); Assert.True(q.TryPeek(out _)); Assert.Contains("invii fermati", Assert.Single(said));
        await Task.Delay(80); await s.StepAsync(default); Assert.Equal(2, said.Count);
        cl.Reset(); w.Reply = _ => (HttpStatusCode.OK, "OK"); for (int i = 0; i < 3; i++) await s.StepAsync(default); Assert.False(q.TryPeek(out _));
    }

    // ------------------------------------------------------------------ C28
    [Fact]
    public async Task ModuloVhfFermo_NonFermaIlProgramma_ESiScollega()
    {
        var p = new TcpListener(IPAddress.Loopback, 0); p.Start(); int port = ((IPEndPoint)p.LocalEndpoint).Port; p.Stop();
        using var srv = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM" }, port) { WriteTimeout = TimeSpan.FromMilliseconds(500) }; srv.Start();
        int dropped = 0; srv.ClientDropped += () => Interlocked.Increment(ref dropped);
        using var stuck = new TcpClient(); await stuck.ConnectAsync(IPAddress.Loopback, port);   // non legge mai
        using var good = new TcpClient(); await good.ConnectAsync(IPAddress.Loopback, port); int lines = 0; string first = "";
        _ = Task.Run(async () => { using var r = new StreamReader(good.GetStream()); while (await r.ReadLineAsync() is { } x) { if (lines == 0) first = x; Interlocked.Increment(ref lines); } });
        await Until(() => srv.Clients == 2, "collegati");
        var big = new string('x', 100_000); var t = Stopwatch.StartNew(); long worst = 0;
        for (int i = 0; i < 300; i++) { var w = Stopwatch.StartNew(); srv.Send(new { t = "prova", big }); worst = Math.Max(worst, w.ElapsedMilliseconds); }   // 30 MB: non entrano nella memoria del sistema
        Assert.True(t.ElapsedMilliseconds < 5000 && worst < 450, $"{t.ElapsedMilliseconds} ms, il peggiore {worst}");
        await Until(() => srv.Clients == 1 && dropped == 1, "il modulo fermo è scollegato");
        await Until(() => lines == 301, "l'altro ha ricevuto tutto"); Assert.Contains("\"hello\"", first);
    }
}
