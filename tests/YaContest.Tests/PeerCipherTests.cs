// YA-CONTEST — GPL-3.0-or-later
// Collegamento cifrato fra due postazioni, tutto su 127.0.0.1: chi sta in mezzo, pezzi ripetuti o tolti, sconosciuti, versioni vecchie, limiti.
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

/// <summary>Una linea finta fra due programmi: ritardo, caduta, e qualcuno in mezzo che legge o cambia quello che passa.</summary>
sealed class FakeLine : IDisposable
{
    readonly TcpListener _l = new(IPAddress.Loopback, 0);
    readonly CancellationTokenSource _cts = new();
    readonly ConcurrentBag<TcpClient> _open = new();
    public int Port => ((IPEndPoint)_l.LocalEndpoint).Port;
    /// <summary>Solo andata: andata e ritorno è il doppio.</summary>
    public volatile int DelayMs;
    /// <summary>Caduta senza dirlo a nessuno dei due: i dati si perdono e chi richiama non trova risposta.</summary>
    public bool Dead { get => _dead; set { _dead = value; if (!value) while (_parked.TryTake(out var t)) t.Dispose(); } }
    volatile bool _dead;
    readonly ConcurrentBag<TcpClient> _parked = new();
    /// <summary>Chi sta in mezzo: verso la principale?, numero del pezzo in quel verso, dati → che cosa passa davvero.</summary>
    public Func<bool, int, byte[], byte[][]>? Middle;
    /// <summary>Quello che è passato, nei due versi.</summary>
    public readonly ConcurrentQueue<byte[]> Seen = new();
    public string SeenText => Encoding.Latin1.GetString(Seen.SelectMany(x => x).ToArray());

    public FakeLine(int to)
    {
        _l.Start();
        _ = Task.Run(async () =>
        {
            while (!_cts.IsCancellationRequested)
            {
                TcpClient a; try { a = await _l.AcceptTcpClientAsync(_cts.Token); } catch { return; }
                _open.Add(a);
                if (Dead) { _parked.Add(a); continue; }
                var b = new TcpClient();
                try { await b.ConnectAsync(IPAddress.Loopback, to); } catch { a.Dispose(); continue; }
                _open.Add(b); a.NoDelay = b.NoDelay = true;
                _ = Pipe(a, b, true); _ = Pipe(b, a, false);
            }
        });
    }

    async Task Pipe(TcpClient from, TcpClient to, bool up)
    {
        var q = System.Threading.Channels.Channel.CreateUnbounded<(long Due, byte[] Data)>();
        var send = Task.Run(async () =>
        {
            try
            {
                await foreach (var (due, data) in q.Reader.ReadAllAsync(_cts.Token))
                {
                    var wait = due - Environment.TickCount64; if (wait > 0) await Task.Delay((int)wait, _cts.Token);
                    if (!Dead) await to.GetStream().WriteAsync(data, _cts.Token);
                }
            }
            catch { }
            if (!Dead) to.Dispose();
        });
        int n = 0;
        try
        {
            var buf = new byte[65536];
            while (true)
            {
                int r = await from.GetStream().ReadAsync(buf, _cts.Token); if (r <= 0) break;
                var x = buf[..r]; Seen.Enqueue(x);
                foreach (var y in Middle?.Invoke(up, n, x) ?? new[] { x }) q.Writer.TryWrite((Environment.TickCount64 + DelayMs, y));
                n++;
            }
        }
        catch { }
        q.Writer.TryComplete(); await send;
    }

    public void Dispose() { _cts.Cancel(); _l.Stop(); foreach (var t in _open) t.Dispose(); }
}

public class PeerCipherTests
{
    static PeerIdentity Id() => PeerIdentity.Load(PeerIdentity.NewKey())!;
    static readonly TimeSpan Max = TimeSpan.FromSeconds(10);

    /// <summary>I due capi, con in mezzo una linea finta.</summary>
    static async Task<(Task<PeerCipherStream> Caller, Task<PeerCipherStream> Answer, FakeLine Line)> Open(PeerIdentity pc, PeerIdentity master, Func<byte[], bool>? admit = null, Func<bool, int, byte[], byte[][]>? middle = null)
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        var line = new FakeLine(((IPEndPoint)l.LocalEndpoint).Port) { Middle = middle };
        var ct = new CancellationTokenSource(Max).Token;
        var a = Task.Run(async () =>
        {
            var t = await l.AcceptTcpClientAsync(ct); l.Stop();
            try
            {
                var s = t.GetStream(); var first = new byte[PeerCipherStream.Preface.Length];
                for (int i = 0; i < first.Length;) i += await s.ReadAsync(first.AsMemory(i), ct);
                Assert.Equal(PeerCipherStream.Preface, first);
                return await PeerCipherStream.AnswerAsync(s, master, admit ?? (_ => true), ct);
            }
            catch { t.Dispose(); throw; }
        });
        var c = new TcpClient(); await c.ConnectAsync(IPAddress.Loopback, line.Port);
        return (PeerCipherStream.CallAsync(c.GetStream(), pc, ct), a, line);
    }

    static async Task<string> Read(Stream s, int n) { var b = new byte[n]; int k = 0; while (k < n) { int r = await s.ReadAsync(b.AsMemory(k)).AsTask().WaitAsync(Max); if (r <= 0) break; k += r; } return Encoding.UTF8.GetString(b, 0, k); }
    static byte[] U(string s) => Encoding.UTF8.GetBytes(s);

    [Fact]
    public async Task SiAprono_ConLeChiaviGiuste_ESullaLineaNonSiLeggeNiente()
    {
        PeerIdentity pc = Id(), master = Id();
        var (c, a, line) = await Open(pc, master); using var _ = line;
        using var x = await c; using var y = await a;
        Assert.Equal(master.PublicKey, x.PeerKey); Assert.Equal(pc.PublicKey, y.PeerKey);
        var big = string.Concat(Enumerable.Range(0, 20_000).Select(i => $"K1ABC{i % 10}"));   // più pezzi
        var got = Read(y, big.Length); await x.WriteAsync(U(big)); Assert.Equal(big, await got);
        await y.WriteAsync(U("ciao")); Assert.Equal("ciao", await Read(x, 4));
        Assert.DoesNotContain("K1ABC", line.SeenText); Assert.DoesNotContain("ciao", line.SeenText);
    }

    /// <summary>Chi sta in mezzo cambia un byte: della chiave usa e getta, del numero a caso, della firma.</summary>
    [Theory]
    [InlineData(true, 21 + 91 + 60), InlineData(true, 21 + 2 * 91 + 3), InlineData(false, 91 + 60), InlineData(false, 2 * 91 + 3), InlineData(false, 2 * 91 + 32 + 5)]
    public async Task ChiStaInMezzo_CambiaLApertura_ESiChiude(bool up, int at)
    {
        var (c, a, line) = await Open(Id(), Id(), null, (u, n, x) => { if (u == up && n == 0) x[at] ^= 1; return new[] { x }; }); using var _ = line;
        await Assert.ThrowsAnyAsync<Exception>(async () => { using var s = await c; using var t = await a; await s.WriteAsync(U("x")); await Read(t, 1); });
        Assert.False(c.IsCompletedSuccessfully && a.IsCompletedSuccessfully);
    }

    /// <summary>Chi sta in mezzo apre due collegamenti suoi: ci riesce, ma con la sua chiave, e non con quella del PC di fiducia.</summary>
    [Fact]
    public async Task ChiStaInMezzo_ConUnaChiaveSua_NonEQuelloDiFiducia()
    {
        PeerIdentity master = Id(), evil = Id();
        var (c, a, line) = await Open(Id(), evil); using var _ = line; using var x = await c; using var y = await a;
        Assert.NotEqual(master.PublicKey, x.PeerKey); Assert.Equal(evil.PublicKey, x.PeerKey);
    }

    /// <summary>Ripetuto, tolto, cambiato: il pezzo dopo non si apre più.</summary>
    [Theory]
    [InlineData("ripetuto"), InlineData("tolto"), InlineData("cambiato"), InlineData("lungo")]
    public async Task PezzoToccatoSullaLinea_SiChiude(string what)
    {
        int data = 0;
        var (c, a, line) = await Open(Id(), Id(), null, (up, n, x) =>
        {
            if (!up || n < 2) return new[] { x };   // apertura e firma
            if (data++ > 0) return new[] { x };
            if (what == "cambiato") x[^1] ^= 1;
            if (what == "lungo") x[0] = 0x7F;
            return what switch { "ripetuto" => new[] { x, x }, "tolto" => Array.Empty<byte[]>(), _ => new[] { x } };
        });
        using var _ = line; using var s = await c; using var t = await a;
        await Task.Delay(200);   // la firma è passata da sola
        await s.WriteAsync(U("uno"));
        if (what == "ripetuto") Assert.Equal("uno", await Read(t, 3));
        if (what == "tolto") { await Task.Delay(200); await s.WriteAsync(U("due")); }
        var ex = await Assert.ThrowsAsync<PeerCipherException>(() => Read(t, 3)); Assert.False(ex.NoReply);
    }

    [Fact]
    public async Task Sconosciuto_SiChiudeSenzaRispondereNemmenoUnByte()
    {
        var (c, a, line) = await Open(Id(), Id(), _ => false); using var _ = line;
        await Assert.ThrowsAsync<PeerCipherException>(() => a);
        Assert.True((await Assert.ThrowsAsync<PeerCipherException>(() => c)).NoReply);
    }

    [Fact]
    public async Task AperturaVecchia_Rimandata_NonServe()
    {
        // si registra un'apertura buona e la si rimanda uguale: le chiavi usa e getta di chi risponde sono nuove, la firma non va più
        PeerIdentity pc = Id(), master = Id(); var sent = new List<byte[]>();
        var (c, a, line) = await Open(pc, master, null, (up, _, x) => { if (up) lock (sent) sent.Add(x.ToArray()); return new[] { x }; });
        using (line) { using var s = await c; using var t = await a; await s.WriteAsync(U("x")); await Read(t, 1); }
        byte[] all; lock (sent) all = sent.SelectMany(x => x).ToArray();
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var ct = new CancellationTokenSource(Max).Token;
        using var evil = new TcpClient(); await evil.ConnectAsync(IPAddress.Loopback, ((IPEndPoint)l.LocalEndpoint).Port);
        using var srv = await l.AcceptTcpClientAsync(ct); l.Stop();
        await evil.GetStream().WriteAsync(all.AsMemory(PeerCipherStream.Preface.Length), ct);
        await Assert.ThrowsAsync<PeerCipherException>(() => PeerCipherStream.AnswerAsync(srv.GetStream(), master, _ => true, ct));
    }

    // ------------------------------------------------------------------ porta
    [Fact]
    public void Porta_Limiti_PerIndirizzoEInTutto()
    {
        var now = new DateTime(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc); var d = new PeerDoor(() => now);
        IPAddress a = IPAddress.Parse("203.0.113.5"), b = IPAddress.Parse("203.0.113.6");
        for (int i = 0; i < PeerDoor.MaxPerAddress; i++) Assert.True(d.Enter(a));
        Assert.False(d.Enter(a)); Assert.True(d.Enter(b)); Assert.Equal(1, d.Rejected);
        for (int i = 0; i < PeerDoor.MaxPerAddress; i++) d.Leave(a, false);
        for (int i = PeerDoor.MaxPerAddress; i < PeerDoor.MaxFailures; i++) { Assert.True(d.Enter(a)); d.Leave(a, false); }
        Assert.False(d.Enter(a)); now += PeerDoor.Block; Assert.True(d.Enter(a)); d.Leave(a, true);
        d.Leave(b, true);
        int got = 0; for (int i = 1; i <= 60; i++) if (d.Enter(IPAddress.Parse("198.51.100." + i))) got++;
        Assert.Equal(PeerDoor.MaxWaiting, got);
        // una casa in IPv6 conta una volta sola, qualunque indirizzo usi
        var e = new PeerDoor(() => now); for (int i = 1; i <= PeerDoor.MaxPerAddress; i++) Assert.True(e.Enter(IPAddress.Parse("2001:db8:1:1::" + i)));
        Assert.False(e.Enter(IPAddress.Parse("2001:db8:1:1:ffff::9"))); Assert.True(e.Enter(IPAddress.Parse("2001:db8:1:2::9")));
    }

    [Theory]
    [InlineData("127.0.0.1", true), InlineData("192.168.1.10", true), InlineData("10.0.0.5", true), InlineData("172.20.1.1", true), InlineData("169.254.3.4", true), InlineData("100.100.1.1", true), InlineData("fe80::1", true), InlineData("fd00::1", true), InlineData("::ffff:192.168.1.1", true)]
    [InlineData("203.0.113.5", false), InlineData("172.32.1.1", false), InlineData("100.128.0.1", false), InlineData("2001:db8::1", false), InlineData("::ffff:203.0.113.5", false)]
    public void Indirizzi_DiCasaEDaInternet(string ip, bool local) { Assert.Equal(local, PeerPlace.IsLocal(IPAddress.Parse(ip))); Assert.Equal(!local, PeerPlace.IsInternetHost(ip)); }

    [Theory]
    [InlineData("PC-RADIO", false), InlineData("pc-radio.local", false), InlineData("radio.lan", false), InlineData("casa.esempio.net", true), InlineData("localhost", false), InlineData("", false)]
    public void Nomi_ColPuntoSonoInternet(string host, bool far) => Assert.Equal(far, PeerPlace.IsInternetHost(host));
}
