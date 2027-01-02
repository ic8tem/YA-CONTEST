// YA-CONTEST — GPL-3.0-or-later
// Modello digitale del terreno Copernicus GLO-90 (3″) o GLO-30 (1″), tessere 1°×1° in GeoTIFF COG (float32, DEFLATE,
// predittore 3) dai bucket pubblici AWS, senza account. Le tessere si scaricano solo se l'operatore lo permette e si
// convertono una volta in una cache locale int16 (.q16). In mare non ci sono tessere: quota 0.
// Attribuzione: © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the
// European Union and ESA; all rights reserved. Copernicus DEM accessed from https://registry.opendata.aws/copernicus-dem.
using System.Buffers.Binary;
using System.IO.Compression;
using System.Runtime.InteropServices;
using YaContest.Core.Net;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Dem;

public sealed class DemTile
{
    public int Width { get; }
    public int Height { get; }
    public double West { get; }
    public double North { get; }
    public double StepLon { get; }
    public double StepLat { get; }
    readonly short[] _h;

    public DemTile(int w, int h, double west, double north, double stepLon, double stepLat, short[] data)
    { Width = w; Height = h; West = west; North = north; StepLon = stepLon; StepLat = stepLat; _h = data; }

    public double At(double lat, double lon)
    {
        int c = (int)Math.Round((lon - West) / StepLon), r = (int)Math.Round((North - lat) / StepLat);
        c = Math.Clamp(c, 0, Width - 1); r = Math.Clamp(r, 0, Height - 1);
        return _h[r * Width + c];
    }

    /// <summary>Memoria occupata (byte).</summary>
    public long Bytes => _h.Length * 2L;

    const int Magic = 0x36315159, HeaderBytes = 44;

    /// <summary>Si scrive accanto e si mette al suo posto solo intera: interrotta a metà non lascia una zona rotta.</summary>
    public void Save(string path)
    {
        var tmp = path + ".tmp";
        using (var f = new BinaryWriter(File.Create(tmp)))
        {
            f.Write(Magic); f.Write(Width); f.Write(Height); f.Write(West); f.Write(North); f.Write(StepLon); f.Write(StepLat);
            f.Write(MemoryMarshal.AsBytes(_h.AsSpan()));
        }
        File.Move(tmp, path, true);
    }

    /// <summary>Null se il file è rotto o tronco.</summary>
    public static DemTile? Load(string path)
    {
        using var f = new BinaryReader(File.OpenRead(path));
        if (Header(f) is not { } x) return null;
        var d = new short[x.W * x.H]; var b = MemoryMarshal.AsBytes(d.AsSpan());
        while (b.Length > 0) { int n = f.Read(b); if (n == 0) return null; b = b[n..]; }
        return new DemTile(x.W, x.H, x.West, x.North, x.Sx, x.Sy, d);
    }

    /// <summary>Il file c'è tutto? Si guardano solo l'inizio e la lunghezza.</summary>
    public static bool Intact(string path) { using var f = new BinaryReader(File.OpenRead(path)); return Header(f) != null; }

    static (int W, int H, double West, double North, double Sx, double Sy)? Header(BinaryReader f)
    {
        long len = f.BaseStream.Length;
        if (len < HeaderBytes || f.ReadInt32() != Magic) return null;
        int w = f.ReadInt32(), h = f.ReadInt32();
        if (w is <= 0 or > 20000 || h is <= 0 or > 20000 || len != HeaderBytes + 2L * w * h) return null;
        return (w, h, f.ReadDouble(), f.ReadDouble(), f.ReadDouble(), f.ReadDouble());
    }

    /// <summary>Legge una tessera GeoTIFF (prima immagine, a piena risoluzione) e la porta in int16 (metri).</summary>
    public static DemTile FromGeoTiff(byte[] tif)
    {
        bool le = tif[0] == 'I';
        ushort U16(int o) => le ? BinaryPrimitives.ReadUInt16LittleEndian(tif.AsSpan(o)) : BinaryPrimitives.ReadUInt16BigEndian(tif.AsSpan(o));
        uint U32(int o) => le ? BinaryPrimitives.ReadUInt32LittleEndian(tif.AsSpan(o)) : BinaryPrimitives.ReadUInt32BigEndian(tif.AsSpan(o));
        double F64(int o) => le ? BinaryPrimitives.ReadDoubleLittleEndian(tif.AsSpan(o)) : BinaryPrimitives.ReadDoubleBigEndian(tif.AsSpan(o));
        if (U16(2) != 42) throw new InvalidDataException("solo TIFF classico (non BigTIFF)");
        int ifd = (int)U32(4);
        int n = U16(ifd);
        var tags = new Dictionary<int, (int Type, int Count, int ValueOff)>();
        for (int i = 0; i < n; i++)
        {
            int e = ifd + 2 + i * 12;
            int tag = U16(e), type = U16(e + 2), count = (int)U32(e + 4);
            int size = type switch { 3 => 2, 4 => 4, 12 => 8, 16 => 8, _ => 1 } * count;
            tags[tag] = (type, count, size <= 4 ? e + 8 : (int)U32(e + 8));
        }
        long[] Arr(int tag)
        {
            if (!tags.TryGetValue(tag, out var t)) return Array.Empty<long>();
            var r = new long[t.Count];
            for (int i = 0; i < t.Count; i++) r[i] = t.Type == 3 ? U16(t.ValueOff + i * 2) : U32(t.ValueOff + i * 4);
            return r;
        }
        long One(int tag, long def = 0) { var a = Arr(tag); return a.Length > 0 ? a[0] : def; }
        double[] Dbl(int tag) { if (!tags.TryGetValue(tag, out var t)) return Array.Empty<double>(); var r = new double[t.Count]; for (int i = 0; i < t.Count; i++) r[i] = F64(t.ValueOff + i * 8); return r; }

        int w = (int)One(256), h = (int)One(257), comp = (int)One(259, 1), pred = (int)One(317, 1), fmt = (int)One(339, 1), bps = (int)One(258, 32);
        if (bps != 32 || fmt != 3) throw new InvalidDataException("atteso float32");
        var scale = Dbl(33550); var tie = Dbl(33922);
        if (scale.Length < 2 || tie.Length < 6) throw new InvalidDataException("georeferenziazione assente");
        int tw, th; long[] offs, cnts;
        if (tags.ContainsKey(322)) { tw = (int)One(322); th = (int)One(323); offs = Arr(324); cnts = Arr(325); }
        else { tw = w; th = (int)One(278, h); offs = Arr(273); cnts = Arr(279); }
        var outp = new short[w * h];
        int across = (w + tw - 1) / tw;
        if (offs.Length < across * ((h + th - 1) / th) || cnts.Length < offs.Length) throw new InvalidDataException("immagine del terreno incompleta");
        var buf = new byte[tw * th * 4];
        for (int ti = 0; ti < offs.Length; ti++)
        {
            int tx = (ti % across) * tw, ty = (ti / across) * th;
            if (ty >= h) break;
            var raw = tif.AsSpan((int)offs[ti], (int)cnts[ti]).ToArray();
            int len;
            if (comp == 8 || comp == 32946)
            {
                using var z = new ZLibStream(new MemoryStream(raw), CompressionMode.Decompress);
                len = 0; int k; while (len < buf.Length && (k = z.Read(buf, len, buf.Length - len)) > 0) len += k;
            }
            else if (comp == 1) { len = Math.Min(raw.Length, buf.Length); Array.Copy(raw, buf, len); }
            else throw new InvalidDataException("compressione non gestita: " + comp);
            int rows = Math.Min(th, len / (tw * 4));
            if (rows < Math.Min(th, h - ty)) throw new InvalidDataException("immagine del terreno incompleta");   // altrimenti il resto passerebbe per pianura a quota 0
            var row = new byte[tw * 4];
            for (int r = 0; r < rows; r++)
            {
                var src = buf.AsSpan(r * tw * 4, tw * 4);
                if (pred == 3)
                {
                    // predittore in virgola mobile: somma orizzontale sui byte, poi i 4 piani di byte tornano campioni
                    for (int i = 1; i < src.Length; i++) src[i] = (byte)(src[i] + src[i - 1]);
                    for (int i = 0; i < tw; i++)
                        for (int b = 0; b < 4; b++)
                            row[i * 4 + b] = src[(4 - b - 1) * tw + i];   // campione little-endian: byte meno significativo per primo
                }
                else if (le) src.CopyTo(row);
                else for (int i = 0; i < tw; i++) { row[i * 4] = src[i * 4 + 3]; row[i * 4 + 1] = src[i * 4 + 2]; row[i * 4 + 2] = src[i * 4 + 1]; row[i * 4 + 3] = src[i * 4]; }
                int y = ty + r; if (y >= h) break;
                for (int i = 0; i < tw && tx + i < w; i++)
                {
                    var v = BinaryPrimitives.ReadSingleLittleEndian(row.AsSpan(i * 4));
                    outp[y * w + tx + i] = float.IsNaN(v) || v < -1000 ? (short)0 : (short)Math.Clamp(Math.Round(v), short.MinValue, short.MaxValue);
                }
            }
        }
        // tiepoint: (i, j, k, x, y, z) — pixel (i,j) ha coordinate (x=lon, y=lat); con PixelIsArea il centro è mezzo passo dentro
        double west = tie[3] - tie[0] * scale[0], north = tie[4] + tie[1] * scale[1];
        return new DemTile(w, h, west + scale[0] / 2, north - scale[1] / 2, scale[0], scale[1], outp);
    }
}

/// <summary>
/// Terreno in memoria e sul disco. In memoria al massimo <see cref="MemoryLimit"/>: oltre, escono le zone usate meno di
/// recente. Anche le zone che mancano si ricordano, così non si torna sul disco a ogni punto.
/// </summary>
public sealed class CopernicusDem
{
    readonly string _dir;
    readonly bool _glo30;
    readonly HttpClient _http;
    public bool AllowDownload { get; set; }
    public event Action<string>? Status;
    /// <summary>È pronto del terreno chiesto senza aspettare (<see cref="LineOfSight"/>): si può rifare il conto.</summary>
    public event Action? Loaded;
    public long MemoryLimit { get; init; } = 300L * 1024 * 1024;
    /// <summary>Silenzio della linea dopo cui uno scaricamento si dà per perso. Una linea lenta ma viva ha tutto il tempo che le serve.</summary>
    internal TimeSpan Stall { get; init; } = TimeSpan.FromSeconds(60);
    /// <summary>Attesa prima di richiedere una zona non riuscita.</summary>
    internal TimeSpan RetryAfter { get; init; } = TimeSpan.FromMinutes(5);

    public CopernicusDem(string cacheDir, bool glo30 = false, HttpClient? http = null)
    {
        _dir = cacheDir; _glo30 = glo30; Directory.CreateDirectory(cacheDir);
        _http = http ?? Https.Client(TimeSpan.FromMinutes(5));
    }

    public static string TileName(int lat, int lon, bool glo30)
    {
        var la = (lat >= 0 ? "N" : "S") + Math.Abs(lat).ToString("00");
        var lo = (lon >= 0 ? "E" : "W") + Math.Abs(lon).ToString("000");
        return $"Copernicus_DSM_COG_{(glo30 ? "10" : "30")}_{la}_00_{lo}_00_DEM";
    }

    public static string TileUrl(int lat, int lon, bool glo30)
    {
        var n = TileName(lat, lon, glo30);
        return $"https://copernicus-dem-{(glo30 ? "30" : "90")}m.s3.amazonaws.com/{n}/{n}.tif";
    }

    string Cache((int La, int Lo) k) => Path.Combine(_dir, TileName(k.La, k.Lo, _glo30) + ".q16");
    string Sea((int La, int Lo) k) => Path.Combine(_dir, TileName(k.La, k.Lo, _glo30) + ".mare");

    // ---- memoria ----
    sealed class Slot { public DemTile? Tile; public bool Sea; public long Used; public DateTime? Retry; }
    readonly object _lock = new();
    readonly Dictionary<(int La, int Lo), Slot> _mem = new();
    readonly Dictionary<(GeoPoint St, int Az), float[]> _profiles = new();
    readonly HashSet<(GeoPoint St, int Az)> _wanted = new();
    bool _working;
    long _clock;
    int _version;   // cambia quando arriva terreno nuovo

    internal (int Tiles, long Bytes) InMemory { get { lock (_lock) return (_mem.Values.Count(s => s.Tile != null), _mem.Values.Sum(s => s.Tile?.Bytes ?? 0)); } }
    /// <summary>Quante volte si è guardato il disco (per le prove).</summary>
    internal int DiskReads;

    static (int, int) Key(double lat, double lon) => ((int)Math.Floor(lat), (int)Math.Floor(lon));

    /// <summary>La zona: dalla memoria, o dal disco. Senza <paramref name="wait"/> un file da leggere non si legge: null.</summary>
    Slot? Get((int La, int Lo) k, bool wait)
    {
        int version;
        lock (_lock)
        {
            if (_mem.TryGetValue(k, out var m) && !(m.Retry is { } r && DateTime.UtcNow > r)) { m.Used = ++_clock; return m; }
            version = _version;
        }
        Interlocked.Increment(ref DiskReads);
        var p = Cache(k); bool there = File.Exists(p);
        if (there && !wait) return null;
        var s = new Slot();
        if (there)
            try { s.Tile = DemTile.Load(p); if (s.Tile == null) File.Delete(p); }   // rotta: via, così si riscarica
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { s.Retry = DateTime.UtcNow.AddMinutes(1); }
        s.Sea = s.Tile == null && File.Exists(Sea(k));
        lock (_lock)
        {
            if (version != _version) return s;   // intanto è arrivato terreno nuovo: questa lettura può essere vecchia
            s.Used = ++_clock; _mem[k] = s;
            long sum = _mem.Values.Sum(x => x.Tile?.Bytes ?? 0);
            while (sum > MemoryLimit && _mem.Where(x => x.Value.Tile != null && x.Value != s).OrderBy(x => x.Value.Used).Select(x => (KeyValuePair<(int La, int Lo), Slot>?)x).FirstOrDefault() is { } old)
            { sum -= old.Value.Tile!.Bytes; _mem.Remove(old.Key); }
        }
        return s;
    }

    void Forget((int, int) k) { lock (_lock) { _version++; _mem.Remove(k); _profiles.Clear(); } }

    /// <summary>Quota (m) dalla cache; null se la tessera non c'è ancora (si considera terra liscia).</summary>
    public double? Elevation(double lat, double lon) => At(Get(Key(lat, lon), true)!, lat, lon);
    static double? At(Slot s, double lat, double lon) => s.Tile != null ? s.Tile.At(lat, lon) : s.Sea ? 0 : null;

    // ---- scaricamento ----
    readonly SemaphoreSlim _gate = new(1, 1);
    readonly HashSet<(int, int)> _intact = new();                  // file già guardati
    readonly Dictionary<(int, int), DateTime> _retry = new();

    /// <summary>
    /// Scarica (se permesso) le tessere che toccano il percorso fra due punti, allargato di <paramref name="padKm"/>, fuori dal
    /// thread di chi chiama. Una richiesta alla volta. <paramref name="ct"/> ferma fra una tessera e l'altra: quella cominciata
    /// si finisce sempre, così anche una linea lenta va avanti.
    /// </summary>
    public Task EnsurePathAsync(GeoPoint a, GeoPoint b, double padKm = 50, CancellationToken ct = default) =>
        AllowDownload ? Task.Run(() => EnsureAsync(a, b, padKm, ct), ct) : Task.CompletedTask;

    async Task EnsureAsync(GeoPoint a, GeoPoint b, double padKm, CancellationToken ct)
    {
        var need = new HashSet<(int, int)>();
        var d = Geo.Km(a, b); var brg = Geo.Bearing(a, b);
        for (double x = 0; x <= d; x += 20)
        {
            var p = Geo.Destination(a, brg, x);
            foreach (var side in new[] { -padKm, 0, padKm })
            {
                var q = Geo.Destination(p, brg + 90, side);
                need.Add(Key(q.Lat, q.Lon));
            }
        }
        await _gate.WaitAsync(ct);
        try
        {
            int failed = 0;
            foreach (var k in need)
            {
                if (ct.IsCancellationRequested || !AllowDownload) return;
                try
                {
                    if (File.Exists(Cache(k)))
                    {
                        if (_intact.Contains(k) || DemTile.Intact(Cache(k))) { _intact.Add(k); continue; }
                        File.Delete(Cache(k)); Forget(k);
                    }
                    // «mare» vale se l'ha detto il deposito. I segni vuoti delle versioni di prima potevano venire da un errore: si richiede una volta
                    var sea = new FileInfo(Sea(k));
                    if (sea.Exists && sea.Length > 0) continue;
                    if (_retry.TryGetValue(k, out var at) && DateTime.UtcNow < at) { failed++; continue; }
                    Status?.Invoke("DEM: scarico " + TileName(k.Item1, k.Item2, _glo30));
                    if (await FetchAsync(TileUrl(k.Item1, k.Item2, _glo30)) is { } tile) { tile.Save(Cache(k)); sea.Delete(); _intact.Add(k); }
                    else File.WriteAllText(sea.FullName, "404");
                    _retry.Remove(k); Forget(k);
                }
                catch (Exception ex) { failed++; _retry[k] = DateTime.UtcNow + RetryAfter; Status?.Invoke("DEM: " + ex.Message); }
            }
            Status?.Invoke(failed == 0 ? "DEM pronto" : $"DEM: {failed} zone non scaricate, riprovo fra qualche minuto");
        }
        finally { _gate.Release(); }
    }

    /// <summary>Una tessera; null = mare. In mare il deposito risponde 404 con la sua intestazione: un 403, o il 404 di un portale Wi-Fi, è un errore.</summary>
    async Task<DemTile?> FetchAsync(string url)
    {
        using var stall = new CancellationTokenSource(Stall);
        try
        {
            using var r = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, stall.Token);
            if (r.StatusCode == System.Net.HttpStatusCode.NotFound && r.Headers.Contains("x-amz-request-id")) return null;
            r.EnsureSuccessStatusCode();
            var len = r.Content.Headers.ContentLength;
            using var s = await r.Content.ReadAsStreamAsync(stall.Token);
            var ms = new MemoryStream((int)(len ?? 0)); var buf = new byte[65536]; int n;
            while ((n = await s.ReadAsync(buf, stall.Token)) > 0) { ms.Write(buf, 0, n); stall.CancelAfter(Stall); }
            if (len is { } l && ms.Length != l) throw new IOException("scaricamento interrotto");
            return DemTile.FromGeoTiff(ms.ToArray());
        }
        catch (OperationCanceledException) { throw new IOException("la linea non risponde"); }
    }

    // ---- disco ----
    static IEnumerable<FileInfo> Files(string dir) => !Directory.Exists(dir) ? Array.Empty<FileInfo>()
        : new DirectoryInfo(dir).EnumerateFiles("Copernicus_DSM_COG_*").Where(f => f.Extension is ".q16" or ".mare" or ".tmp");

    /// <summary>Spazio occupato sul disco dal terreno scaricato (byte), di tutte e due le risoluzioni.</summary>
    public static long DiskBytes(string dir) => Files(dir).Sum(f => f.Length);

    /// <summary>Toglie dal disco il terreno scaricato (solo quei file) e dice quanti byte restano. Quello in memoria resta buono.</summary>
    public static long EmptyDisk(string dir)
    {
        foreach (var f in Files(dir).ToList()) try { f.Delete(); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        return DiskBytes(dir);
    }

    // ---- profili: quote lungo una direzione, a passi di 250 m fino a 20 km, 500 m fino a 60, poi 1 km fino a 200 ----
    static readonly double[] Xs = Steps().ToArray();
    static IEnumerable<double> Steps() { for (double x = 0.25; x < 200; x += x < 20 ? 0.25 : x < 60 ? 0.5 : 1.0) yield return x; }
    const int PerDegree = 4;   // un profilo ogni quarto di grado: al massimo 440 m di lato a 200 km

    /// <summary>
    /// Quote dalla stazione in una direzione (la prima è la stazione, NaN = tessera mancante). Si calcola una volta sola. Senza
    /// <paramref name="wait"/>, se c'è da leggere il disco si fa in sottofondo e per adesso è null.
    /// </summary>
    float[]? Profile(GeoPoint st, double az, bool wait)
    {
        int q = (int)Math.Round(az * PerDegree) % (360 * PerDegree); int version;
        lock (_lock) { if (_profiles.TryGetValue((st, q), out var have)) return have; if (!wait && _wanted.Contains((st, q))) return null; version = _version; }
        var h = new float[Xs.Length + 1]; bool keep = true;
        for (int i = 0; i < h.Length; i++)
        {
            var p = i == 0 ? st : Geo.Destination(st, (double)q / PerDegree, Xs[i - 1]);
            if (Get(Key(p.Lat, p.Lon), wait) is not { } s) { Want(st, q); return null; }
            keep &= s.Retry == null;   // file occupato: si riprova
            h[i] = (float)(At(s, p.Lat, p.Lon) ?? double.NaN);
        }
        lock (_lock) if (keep && version == _version) { if (_profiles.Count >= 6000) _profiles.Clear(); _profiles[(st, q)] = h; }   // 6000 = circa 7 MB
        return h;
    }

    void Want(GeoPoint st, int q)
    {
        lock (_lock) { _wanted.Add((st, q)); if (_working) return; _working = true; }
        Task.Run(() =>
        {
            while (true)
            {
                List<(GeoPoint St, int Az)> todo;
                lock (_lock) { todo = _wanted.ToList(); if (todo.Count == 0) { _working = false; break; } }
                // una stazione alla volta: le sue zone restano in memoria finché servono
                foreach (var g in todo.GroupBy(x => x.St)) foreach (var x in g.OrderBy(x => x.Az)) { Profile(x.St, (double)x.Az / PerDegree, true); lock (_lock) _wanted.Remove(x); }
            }
            Loaded?.Invoke();
        });
    }

    /// <summary>
    /// Stazione col suo orizzonte a 360° (un valore al grado), dal terreno fino a 200 km. Dove le tessere mancano vale la terra
    /// liscia. Serve a guardare centinaia di aerei in ogni direzione senza rifare il profilo per ciascuno.
    /// </summary>
    public ScatterStation Station(GeoPoint st, double antM, double k = 4.0 / 3)
    {
        double h1 = (Elevation(st.Lat, st.Lon) ?? 0) + antM, re = Geo.R * k; var hor = new double[360];
        for (int az = 0; az < 360; az++)
        {
            double top = Math.Tan(ScatterStation.SmoothHorizon(h1, k) * Math.PI / 180); var h = Profile(st, az, true)!;
            for (int i = 0; i < Xs.Length; i++)
                if (h[i + 1] > 0) top = Math.Max(top, (h[i + 1] - h1) / 1000 / Xs[i] - Xs[i] / (2 * re));
            hor[az] = Math.Atan(top) * 180 / Math.PI;
        }
        return new ScatterStation(st, h1, hor);
    }

    /// <summary>
    /// Linea di vista dalla stazione (suolo + antenna) all'aereo (quota s.l.m.), con curvatura e rifrazione (raggio k·R):
    /// ostruita se terreno + rigonfiamento supera il raggio retto, entro 200 km. Tessere mancanti = terra liscia. Dalla
    /// finestra si chiama senza <paramref name="wait"/>: il disco si legge in sottofondo, per adesso vale la terra liscia e
    /// <see cref="Loaded"/> dice quando rifare il conto.
    /// </summary>
    public bool LineOfSight(GeoPoint st, double antM, GeoPoint plane, double planeAltM, double k = 4.0 / 3, bool wait = true)
    {
        var d = Geo.Km(st, plane);
        if (d < 0.5 || Profile(st, Geo.Bearing(st, plane), wait) is not { } h) return true;
        double h1 = (float.IsNaN(h[0]) ? 0 : h[0]) + antM, re = Geo.R * k;
        for (int i = 0; i < Xs.Length && Xs[i] < d; i++)
        {
            double x = Xs[i];   // NaN (tessera mancante): il confronto è falso
            if (h[i + 1] + x * (d - x) / (2 * re) * 1000 > h1 + (planeAltM - h1) * x / d) return false;
        }
        return true;
    }
}
