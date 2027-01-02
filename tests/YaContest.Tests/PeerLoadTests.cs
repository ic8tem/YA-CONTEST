// YA-CONTEST — GPL-3.0-or-later
// Rete fra postazioni con log grandi e linee lente: la finestra non si deve fermare e la sincronizzazione deve arrivare in fondo.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Xunit;
using Xunit.Abstractions;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerLoadTests
{
    readonly ITestOutputHelper _out;
    public PeerLoadTests(ITestOutputHelper o) => _out = o;

    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static Qso Q(int i, string pre, int sec = 0) => new()
    {
        Call = pre + i, Band = i % 2 == 0 ? "20" : "40", FreqKHz = i % 2 == 0 ? 14025.1 : 7012.3, Mode = Mode.CW, TimeUtc = T0.AddSeconds(i * 20 + sec), SentNr = i + 1,
        SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "5" }, Operator = "IC8TEM", Station = "IC8TEM", Country = "United States", Continent = "NA", CqZone = 5,
    };

    static ContestDefinition Def()
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "data", "cty.dat"))) d = Path.GetDirectoryName(d)!;
        return ContestDefinition.FromJson(File.ReadAllText(Path.Combine(d, "data", "contests", "CQWWCW.json")));
    }

    static QsoShare Share(PeerLog l, ContestSession s) => new(l, () => s.Log, q => s.FromNetwork(() => s.Add(q)), q => s.FromNetwork(() => s.Update(q)),
        id => s.FromNetwork(() => s.Delete(id)), s.ForgetUndo, null, s.WasDeleted, many => s.FromNetwork(() => s.AddRange(many)));

    /// <summary>3000 QSO in arrivo su un log di 3000. Prima (2/1/2027, stesso PC): 203 ms di finestra ferma per QSO, 610 s in tutto.</summary>
    [Fact]
    public void UnLogIntero_EntraAGruppi_SenzaFermareLaFinestra()
    {
        var dir = Directory.CreateTempSubdirectory("yaload").FullName;
        try
        {
            const int Here = 3000, New = 3000;
            var s = new ContestSession(Def(), new StationInfo { Call = "IC8TEM", CqZone = 15 }, null, Path.Combine(dir, "a.yalog"));
            s.AddRange(Enumerable.Range(0, Here).Select(i => Q(i, "K1A")));
            var log = new PeerLog("PC2"); var share = Share(log, s); share.Start();
            var other = new PeerLog("RUN");
            for (int i = 0; i < New; i++) other.RecordLocal(PeerChangeKind.Added, Q(i, "W2B", 7), i + 1);
            var file = Path.Combine(dir, "a.multiop.json");
            using var saver = new PeerLogSaver(log, file, e => throw e, TimeSpan.FromMilliseconds(200));
            var queue = new ConcurrentQueue<string>();
            foreach (var r in other.Snapshot()) queue.Enqueue(log.Apply(r)!.Gid);
            long max = 0; int turns = 0; var all = Stopwatch.StartNew();
            while (!queue.IsEmpty)
            {
                var ui = Stopwatch.StartNew();
                Assert.Null(share.Remote(queue, TimeSpan.FromMilliseconds(40))); saver.Touch();
                max = Math.Max(max, ui.ElapsedMilliseconds); turns++;
            }
            _out.WriteLine($"DOPO, {New} QSO ricevuti su un log di {Here}: {all.ElapsedMilliseconds} ms in tutto, {turns} riprese, la più lunga {max} ms");
            Assert.Equal(Here + New, s.Log.Count); Assert.Equal(Here + New, s.Log.Select(q => q.Id).Distinct().Count());
            Assert.All(other.Snapshot(), r => Assert.Equal(r.Qso!.Call, s.Log.Single(q => q.Id == log.LocalIdOf(r.Gid)).Call));
            Assert.DoesNotContain(log.Snapshot(), r => log.IsPending(r.Gid));
            Assert.True(all.Elapsed.TotalSeconds < 20, $"{all.Elapsed.TotalSeconds:0} s");
            // un QSO solo, mentre si lavora
            var one = other.RecordLocal(PeerChangeKind.Added, Q(New, "W2B", 7), New + 1); queue.Enqueue(log.Apply(one)!.Gid);
            var w = Stopwatch.StartNew(); share.Remote(queue, TimeSpan.FromMilliseconds(40)); saver.Touch(); _out.WriteLine($"DOPO, un QSO ricevuto: {w.Elapsed.TotalMilliseconds:0.0} ms di finestra");
            w.Restart(); for (int i = 0; i < 5; i++) StationRow.Build("PC2", Array.Empty<StationStatus>(), Array.Empty<TxLease>(), log.Snapshot());
            _out.WriteLine($"DOPO, finestra «Postazioni in rete»: {w.Elapsed.TotalMilliseconds / 5:0.0} ms ogni secondo ({log.Count} QSO)");
            w.Restart(); for (int i = 0; i < 5; i++) log.LastSerial(null); _out.WriteLine($"DOPO, ogni progressivo: {w.Elapsed.TotalMilliseconds / 5:0.00} ms");
            Assert.Equal(log.Count, log.LastSerial(null));
            // il file scritto ha tutto, e riaperto non aggiunge niente
            saver.Dispose(); int writes = saver.Writes; saver.Touch(); saver.Flush(); Assert.Equal(writes, saver.Writes);
            var again = new PeerLog("PC2"); again.Load(file); Assert.Null(Share(again, s).Start()); Assert.Equal(Here + New + 1, s.Log.Count); Assert.Equal(log.Count, again.Count);
        }
        finally { Directory.Delete(dir, true); }
    }

    [Fact]
    public void AGruppi_UnDiscoCheRifiuta_LegaLoStesso_ERiprova()
    {
        var local = new List<Qso>(); bool full = true; long id = 0;
        var log = new PeerLog("PC2"); var other = new PeerLog("RUN");
        var share = new QsoShare(log, () => local, _ => Assert.Fail("uno per volta"), _ => { }, _ => { }, _ => { }, null, null, many =>
        {
            foreach (var q in many) { q.Id = ++id; local.Add(q); }
            if (full) throw new IOException("disco pieno");
        });
        var queue = new ConcurrentQueue<string>(); var bad = new List<string>();
        for (int i = 0; i < 5; i++) queue.Enqueue(log.Apply(other.RecordLocal(PeerChangeKind.Added, Q(i, "K1A"), i + 1))!.Gid);
        Assert.IsType<IOException>(share.Remote(queue, TimeSpan.FromSeconds(5), bad.Add));
        Assert.Equal(5, bad.Count); Assert.All(bad, g => { Assert.True(log.IsPending(g)); Assert.NotNull(log.LocalIdOf(g)); });
        full = false; Assert.Null(share.Start()); Assert.Equal(5, local.Count); Assert.DoesNotContain(bad, log.IsPending);
    }

    /// <summary>La copia è scritta a mano per essere veloce: un campo nuovo del QSO dimenticato lì si perderebbe passando in rete.</summary>
    [Fact]
    public void LaCopiaDelQso_HaTuttiICampi()
    {
        var q = new Qso();
        foreach (var p in typeof(Qso).GetProperties().Where(p => p.CanWrite && p.Name != nameof(Qso.Extra)))
            p.SetValue(q, p.PropertyType == typeof(string) ? p.Name : p.PropertyType == typeof(string[]) ? new[] { "a", "b" } : p.PropertyType == typeof(bool) ? true : p.PropertyType == typeof(DateTime) ? T0
                : p.PropertyType == typeof(Mode) ? Mode.FT8 : Convert.ChangeType(7, p.PropertyType));
        var l = new PeerLog("A"); q.NewMults.Add("dxcc:I"); var id = q.Id;
        var c = l.RecordLocal(PeerChangeKind.Added, q, id).Qso!;
        foreach (var p in typeof(Qso).GetProperties().Where(p => p.CanWrite && p.Name != nameof(Qso.Extra))) Assert.Equal(p.GetValue(q), p.GetValue(c));
        Assert.Equal(q.NewMults, c.NewMults); Assert.NotSame(q.RcvdExch, c.RcvdExch);
        foreach (var p in typeof(SharedQso).GetProperties().Where(p => p.CanWrite)) Assert.Contains(p.Name, "Gid Origin Editor Rev Deleted Qso Mults Found Was".Split(' '));
    }

    /// <summary>Linea lenta fra le due postazioni: lascia passare <paramref name="bytesPerSec"/> byte al secondo per verso.</summary>
    sealed class SlowLine : IDisposable
    {
        readonly TcpListener _l = new(IPAddress.Loopback, 0);
        readonly CancellationTokenSource _cts = new();
        public int Connections;
        public int Port => ((IPEndPoint)_l.LocalEndpoint).Port;
        public SlowLine(int to, int bytesPerSec)
        {
            _l.Start();
            _ = Task.Run(async () =>
            {
                while (!_cts.IsCancellationRequested)
                {
                    TcpClient a; try { a = await _l.AcceptTcpClientAsync(_cts.Token); } catch { return; }
                    Interlocked.Increment(ref Connections);
                    var b = new TcpClient(); await b.ConnectAsync(IPAddress.Loopback, to);
                    foreach (var c in new[] { a, b }) { c.NoDelay = true; c.ReceiveBufferSize = c.SendBufferSize = 65536; }   // se no il log parte tutto subito nella memoria del sistema; con 4096 Linux passava un quarto del dovuto
                    _ = Pipe(a, b, bytesPerSec); _ = Pipe(b, a, bytesPerSec);
                }
            });
        }
        async Task Pipe(TcpClient from, TcpClient to, int rate)
        {
            try
            {
                var buf = new byte[Math.Max(256, rate / 20)];
                while (!_cts.IsCancellationRequested)
                {
                    int n = await from.GetStream().ReadAsync(buf, _cts.Token); if (n <= 0) break;
                    await to.GetStream().WriteAsync(buf.AsMemory(0, n), _cts.Token);
                    await Task.Delay(TimeSpan.FromSeconds((double)n / rate), _cts.Token);
                }
            }
            catch { }
            from.Dispose(); to.Dispose();
        }
        public void Dispose() { _cts.Cancel(); _l.Stop(); }
    }

    static PeerLinkOptions Opts(string st, bool master, int port, TimeSpan timeout) => new()
    {
        Station = st, IsMaster = master, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "CQWWCW", Secret = "parola-finta", Instance = st,
        PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = timeout, ReconnectMinDelay = TimeSpan.FromMilliseconds(100), ReconnectMaxDelay = TimeSpan.FromMilliseconds(300),
    };

    /// <summary>Tempi ridotti di otto volte: 1,5 s di silenzio invece di 12, e il log ci mette parecchio di più a passare.</summary>
    [Theory]
    [InlineData(true), InlineData(false)]
    public async Task LineaLenta_IlLogArrivaInFondo_SenzaCadere(bool onMaster)
    {
        PeerLog a = new("RUN"), b = new("PC2");
        var full = onMaster ? a : b;
        for (int i = 0; i < 1000; i++) full.RecordLocal(PeerChangeKind.Added, Q(i, "K1A"), i + 1);
        using var m = new PeerLink(Opts("RUN", true, 0, TimeSpan.FromSeconds(1.5)), a); m.Start();
        using var line = new SlowLine(m.Port, 250_000);
        using var c = new PeerLink(Opts("PC2", false, line.Port, TimeSpan.FromSeconds(1.5)), b); c.Start();
        var t = Stopwatch.StartNew(); var said = new ConcurrentQueue<string>();
        m.StateChanged += s => said.Enqueue($"{t.Elapsed.TotalSeconds:0.0} principale: {s}"); c.StateChanged += s => said.Enqueue($"{t.Elapsed.TotalSeconds:0.0} secondaria: {s}");
        while (t.Elapsed.TotalSeconds < 45 && !(c.IsConnected && a.Count == 1000 && b.Count == 1000)) await Task.Delay(50);
        _out.WriteLine($"log sulla {(onMaster ? "principale" : "secondaria")}: {(c.IsConnected ? "sincronizzato" : "MAI SINCRONIZZATO")} in {t.Elapsed.TotalSeconds:0.0} s, {line.Connections} collegamenti, qui {a.Count} QSO, là {b.Count}");
        foreach (var s in said.Take(30)) _out.WriteLine(s);
        Assert.True(c.IsConnected); Assert.Equal(1000, a.Count); Assert.Equal(1000, b.Count);
        Assert.Equal(1, line.Connections);
        Assert.True(t.Elapsed.TotalSeconds > 2.5, "la prova deve durare più del silenzio ammesso");
    }
}
