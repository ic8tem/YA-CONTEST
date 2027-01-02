// YA-CONTEST — GPL-3.0-or-later
// Terreno: niente disco a ogni punto (C11), memoria limitata e «Svuota» (D16), zone rotte o segnate mare per errore che si
// riscaricano (C24), linea lenta che va avanti (C25). E il modulo aperto una volta sola (C23).
using System.Net;
using Xunit;
using YaContest.Core.Data;
using YaContest.Vhf.Air;
using YaContest.Vhf.Dem;

namespace YaContest.Vhf.Tests;

public class DemCacheTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-dem-" + Guid.NewGuid().ToString("N"));
    public DemCacheTests() => Directory.CreateDirectory(_dir);
    public void Dispose() { try { Directory.Delete(_dir, true); } catch { } }

    static readonly GeoPoint P = new(41.5, 14.5);   // un percorso lungo zero con padKm 0 chiede questa sola zona
    string Q16(int la, int lo) => Path.Combine(_dir, CopernicusDem.TileName(la, lo, false) + ".q16");
    string Mare(int la, int lo) => Path.Combine(_dir, CopernicusDem.TileName(la, lo, false) + ".mare");
    void Tile(int la, int lo, short h, int n = 100) => new DemTile(n, n, lo, la + 1, 1.0 / n, 1.0 / n, Enumerable.Repeat(h, n * n).ToArray()).Save(Q16(la, lo));

    /// <summary>Deposito finto.</summary>
    sealed class S3(Func<string, CancellationToken, Task<HttpResponseMessage>> f) : HttpMessageHandler
    {
        public int Asked;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage q, CancellationToken ct) { Interlocked.Increment(ref Asked); return f(q.RequestUri!.ToString(), ct); }
    }
    static HttpResponseMessage Ok(HttpContent c) => new(HttpStatusCode.OK) { Content = c };
    static HttpResponseMessage Code(HttpStatusCode c, bool s3 = false) { var r = new HttpResponseMessage(c); if (s3) r.Headers.Add("x-amz-request-id", "PROVA"); return r; }
    static byte[] Good => DemTests.Tiff(64, (_, _) => 700);

    [Fact]
    public void Le_zone_mancanti_si_cercano_sul_disco_una_volta_sola()
    {
        var dem = new CopernicusDem(_dir);
        for (int i = 0; i < 3000; i++) Assert.True(dem.LineOfSight(P, 10, Geo.Destination(P, i * 0.37, 150 + i % 50), 9000, wait: false));
        // prima: due accessi per ogni punto del profilo, cioè oltre un milione. Adesso uno per zona toccata nei 200 km intorno
        Assert.InRange(dem.DiskReads, 1, 40);
        dem.Station(P, 10); int n = dem.DiskReads; dem.Station(P, 10);
        Assert.Equal(n, dem.DiskReads);
    }

    [Fact]
    public async Task Dalla_finestra_il_terreno_si_legge_in_sottofondo()
    {
        DemTests.Wall().Save(Q16(41, 14));
        var dem = new CopernicusDem(_dir); var st = new GeoPoint(41.5, 14.05); var plane = new GeoPoint(41.5, 14.95);
        var ready = new TaskCompletionSource(); dem.Loaded += () => ready.TrySetResult();
        Assert.True(dem.LineOfSight(st, 10, plane, 1000, wait: false));    // ancora da leggere: per adesso terra liscia
        await ready.Task.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.False(dem.LineOfSight(st, 10, plane, 1000, wait: false));   // il monte c'è
        Assert.False(new CopernicusDem(_dir).LineOfSight(st, 10, plane, 1000));
    }

    [Fact]
    public void Memoria_limitata_escono_le_zone_meno_usate()
    {
        for (int i = 0; i < 6; i++) Tile(41, 10 + i, (short)(100 + i));    // 20 000 byte l'una
        var dem = new CopernicusDem(_dir) { MemoryLimit = 60_000 };
        foreach (var lo in new[] { 10, 11, 12 }) Assert.Equal(90 + lo, dem.Elevation(41.5, lo + 0.5));
        Assert.Equal((3, 60_000L), dem.InMemory);
        dem.Elevation(41.5, 10.5);                                         // la 10 serve ancora: esce la 11
        Assert.Equal(103, dem.Elevation(41.5, 13.5));
        Assert.Equal((3, 60_000L), dem.InMemory);
        int n = dem.DiskReads;
        Assert.Equal(100, dem.Elevation(41.5, 10.5)); Assert.Equal(n, dem.DiskReads);
        Assert.Equal(101, dem.Elevation(41.5, 11.5)); Assert.Equal(n + 1, dem.DiskReads);
        Assert.Equal(300L * 1024 * 1024, new CopernicusDem(_dir).MemoryLimit);
    }

    [Fact]
    public async Task Una_zona_rotta_si_riscarica()
    {
        var s3 = new S3((_, _) => Task.FromResult(Ok(new ByteArrayContent(Good)))); using var http = new HttpClient(s3);
        void Break() { Tile(41, 14, 50); using var f = new FileStream(Q16(41, 14), FileMode.Open); f.SetLength(f.Length - 7); }
        var dem = new CopernicusDem(_dir, http: http) { AllowDownload = true };
        Break();
        await dem.EnsurePathAsync(P, P, 0);                                // mai letta: se ne accorge prima di dire «c'è già»
        Assert.Equal(700, dem.Elevation(P.Lat, P.Lon));
        Break();
        var again = new CopernicusDem(_dir, http: http) { AllowDownload = true };
        Assert.Null(again.Elevation(P.Lat, P.Lon)); Assert.False(File.Exists(Q16(41, 14)));   // letta: si butta
        await again.EnsurePathAsync(P, P, 0);
        Assert.Equal(700, again.Elevation(P.Lat, P.Lon)); Assert.Equal(2, s3.Asked);
        await again.EnsurePathAsync(P, P, 0); Assert.Equal(2, s3.Asked);   // buona: non si richiede
        Assert.Empty(Directory.GetFiles(_dir, "*.tmp"));
        // un'immagine tronca non diventa pianura a quota 0
        Assert.Throws<InvalidDataException>(() => DemTile.FromGeoTiff(DemTests.Tiff(64, (_, _) => 700, 40)));
    }

    [Fact]
    public async Task Mare_solo_se_lo_dice_il_deposito()
    {
        HttpResponseMessage answer = Code(HttpStatusCode.Forbidden); var said = new List<string>();
        using var http = new HttpClient(new S3((_, _) => Task.FromResult(answer)));
        var dem = new CopernicusDem(_dir, http: http) { AllowDownload = true, RetryAfter = TimeSpan.Zero }; dem.Status += said.Add;
        await dem.EnsurePathAsync(P, P, 0);
        Assert.False(File.Exists(Mare(41, 14))); Assert.Null(dem.Elevation(P.Lat, P.Lon));
        Assert.Equal("DEM: 1 zone non scaricate, riprovo fra qualche minuto", said.Last());
        answer = Code(HttpStatusCode.NotFound);                            // il portale di un Wi-Fi
        await dem.EnsurePathAsync(P, P, 0); Assert.False(File.Exists(Mare(41, 14)));
        answer = Code(HttpStatusCode.NotFound, true);
        await dem.EnsurePathAsync(P, P, 0);
        Assert.Equal(0, dem.Elevation(P.Lat, P.Lon)); Assert.Equal("DEM pronto", said.Last());
        // segno vuoto lasciato da una versione di prima: si richiede una volta, ed era terra
        File.WriteAllText(Mare(41, 14), ""); answer = Ok(new ByteArrayContent(Good));
        await dem.EnsurePathAsync(P, P, 0);
        Assert.Equal(700, dem.Elevation(P.Lat, P.Lon)); Assert.False(File.Exists(Mare(41, 14)));
    }

    /// <summary>Linea lenta: un pezzetto alla volta; con <paramref name="hang"/> a metà tace.</summary>
    sealed class Slow(byte[] data, int pieces, bool hang) : Stream
    {
        int _at;
        public override async ValueTask<int> ReadAsync(Memory<byte> b, CancellationToken ct = default)
        {
            await Task.Delay(hang && _at > data.Length / 2 ? Timeout.Infinite : 40, ct);
            int n = Math.Min(Math.Min(b.Length, data.Length / pieces + 1), data.Length - _at); data.AsMemory(_at, n).CopyTo(b); _at += n; return n;
        }
        public override int Read(byte[] b, int o, int c) => throw new NotSupportedException();
        public override bool CanRead => true; public override bool CanSeek => false; public override bool CanWrite => false; public override long Length => throw new NotSupportedException();
        public override long Position { get => _at; set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long o, SeekOrigin k) => throw new NotSupportedException();
        public override void SetLength(long v) => throw new NotSupportedException();
        public override void Write(byte[] b, int o, int c) => throw new NotSupportedException();
    }

    [Fact]
    public async Task Su_una_linea_lenta_lo_scaricamento_non_ricomincia()
    {
        var s3 = new S3((_, _) => Task.FromResult(Ok(new StreamContent(new Slow(Good, 20, false))))); using var http = new HttpClient(s3);
        var dem = new CopernicusDem(_dir, http: http) { AllowDownload = true, Stall = TimeSpan.FromSeconds(10) };
        // la finestra rifà la richiesta ogni 30 s e annulla quella di prima: qui ogni 150 ms, su un file che ne chiede circa 800
        CancellationTokenSource? cts = null; var all = new List<Task>();
        for (int i = 0; i < 12; i++) { cts?.Cancel(); cts = new CancellationTokenSource(); all.Add(dem.EnsurePathAsync(P, P, 0, cts.Token)); await Task.Delay(150); }
        await all.Last();
        foreach (var t in all) try { await t; } catch (OperationCanceledException) { }
        Assert.Equal(700, dem.Elevation(P.Lat, P.Lon)); Assert.Equal(1, s3.Asked);
    }

    [Fact]
    public async Task Una_linea_muta_si_lascia_e_si_aspetta_prima_di_riprovare()
    {
        var s3 = new S3((_, _) => Task.FromResult(Ok(new StreamContent(new Slow(Good, 10, true))))); using var http = new HttpClient(s3);
        var said = new List<string>(); var dem = new CopernicusDem(_dir, http: http) { AllowDownload = true, Stall = TimeSpan.FromMilliseconds(600) }; dem.Status += said.Add;
        await dem.EnsurePathAsync(P, P, 0).WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Contains("DEM: la linea non risponde", said); Assert.Null(dem.Elevation(P.Lat, P.Lon)); Assert.Empty(Directory.GetFiles(_dir));
        await dem.EnsurePathAsync(P, P, 0); Assert.Equal(1, s3.Asked);     // la stessa zona non si richiede subito
    }

    [Fact]
    public void Svuota_toglie_solo_il_terreno()
    {
        Tile(41, 14, 5); File.WriteAllText(Mare(41, 13), "404"); File.WriteAllText(Path.Combine(_dir, "mio.txt"), "resta");
        Assert.Equal(44 + 20_000 + 3, CopernicusDem.DiskBytes(_dir));
        Assert.Equal(0, CopernicusDem.EmptyDisk(_dir));
        Assert.Equal("mio.txt", Path.GetFileName(Assert.Single(Directory.GetFiles(_dir))));
        Assert.Equal(0, CopernicusDem.DiskBytes(Path.Combine(_dir, "manca")));
        Assert.Equal(new[] { "0 MB", "1 MB", "300 MB" }, new[] { 0L, 2000L, 300L << 20 }.Select(DemDiskButton.Size));
    }

    [Fact]
    public void Un_modulo_solo_per_profilo()
    {
        var other = LogLock.TryTake(Path.Combine(_dir, "modulo-vhf"), out _);   // un altro modulo già aperto
        Assert.NotNull(other);
        Assert.True(OneModule.AlreadyOpen(_dir));
        other!.Dispose();
        try { Assert.False(OneModule.AlreadyOpen(_dir)); Assert.Null(LogLock.TryTake(Path.Combine(_dir, "modulo-vhf"), out var busy)); Assert.True(busy); }
        finally { OneModule.Release(); }
    }
}
