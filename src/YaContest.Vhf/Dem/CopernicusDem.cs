// YA-CONTEST — GPL-3.0-or-later
// Modello digitale del terreno Copernicus GLO-90 (3″) o GLO-30 (1″), tessere 1°×1° in GeoTIFF COG (float32, DEFLATE,
// predittore 3) dai bucket pubblici AWS, senza account. Le tessere si scaricano solo se l'operatore lo permette e si
// convertono una volta in una cache locale int16 (.q16). In mare non ci sono tessere: quota 0.
// Attribuzione: © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the
// European Union and ESA; all rights reserved. Copernicus DEM accessed from https://registry.opendata.aws/copernicus-dem.
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO.Compression;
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

    public void Save(string path)
    {
        using var f = new BinaryWriter(File.Create(path));
        f.Write(0x36315159); f.Write(Width); f.Write(Height); f.Write(West); f.Write(North); f.Write(StepLon); f.Write(StepLat);
        foreach (var v in _h) f.Write(v);
    }

    public static DemTile? Load(string path)
    {
        using var f = new BinaryReader(File.OpenRead(path));
        if (f.ReadInt32() != 0x36315159) return null;
        int w = f.ReadInt32(), h = f.ReadInt32();
        double west = f.ReadDouble(), north = f.ReadDouble(), sx = f.ReadDouble(), sy = f.ReadDouble();
        var d = new short[w * h];
        for (int i = 0; i < d.Length; i++) d[i] = f.ReadInt16();
        return new DemTile(w, h, west, north, sx, sy, d);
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

public sealed class CopernicusDem
{
    readonly string _dir;
    readonly bool _glo30;
    readonly ConcurrentDictionary<(int, int), DemTile?> _mem = new();
    readonly HttpClient _http;
    public bool AllowDownload { get; set; }
    public event Action<string>? Status;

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

    string Cache(int lat, int lon) => Path.Combine(_dir, TileName(lat, lon, _glo30) + ".q16");
    string Sea(int lat, int lon) => Path.Combine(_dir, TileName(lat, lon, _glo30) + ".mare");

    /// <summary>Quota (m) dalla cache; null se la tessera non c'è ancora (si considera terra liscia).</summary>
    public double? Elevation(double lat, double lon)
    {
        int la = (int)Math.Floor(lat), lo = (int)Math.Floor(lon);
        var t = _mem.GetOrAdd((la, lo), k =>
        {
            var p = Cache(k.Item1, k.Item2);
            if (File.Exists(p)) try { return DemTile.Load(p); } catch { }
            return null;
        });
        if (t != null) return t.At(lat, lon);
        if (File.Exists(Sea(la, lo))) return 0;
        _mem.TryRemove((la, lo), out _);   // riprovare dopo uno scaricamento
        return null;
    }

    /// <summary>Scarica (se permesso) le tessere che toccano il percorso fra due punti, allargato di <paramref name="padKm"/>.</summary>
    public async Task EnsurePathAsync(GeoPoint a, GeoPoint b, double padKm = 50, CancellationToken ct = default)
    {
        if (!AllowDownload) return;
        var need = new HashSet<(int, int)>();
        var d = Geo.Km(a, b); var brg = Geo.Bearing(a, b);
        for (double x = 0; x <= d; x += 20)
        {
            var p = Geo.Destination(a, brg, x);
            foreach (var side in new[] { -padKm, 0, padKm })
            {
                var q = Geo.Destination(p, brg + 90, side);
                need.Add(((int)Math.Floor(q.Lat), (int)Math.Floor(q.Lon)));
            }
        }
        foreach (var (la, lo) in need)
        {
            if (ct.IsCancellationRequested) return;
            if (File.Exists(Cache(la, lo)) || File.Exists(Sea(la, lo))) continue;
            try
            {
                Status?.Invoke("DEM: scarico " + TileName(la, lo, _glo30));
                using var r = await _http.GetAsync(TileUrl(la, lo, _glo30), ct);
                if (r.StatusCode is System.Net.HttpStatusCode.NotFound or System.Net.HttpStatusCode.Forbidden) { File.WriteAllText(Sea(la, lo), ""); continue; }
                r.EnsureSuccessStatusCode();
                var tile = DemTile.FromGeoTiff(await r.Content.ReadAsByteArrayAsync(ct));
                tile.Save(Cache(la, lo));
                _mem.TryRemove((la, lo), out _);
            }
            catch (Exception ex) when (ex is not OperationCanceledException) { Status?.Invoke("DEM: " + ex.Message); }
        }
        Status?.Invoke("DEM pronto");
    }

    /// <summary>
    /// Stazione col suo orizzonte a 360° (un valore al grado), dal terreno fino a 200 km. Dove le tessere mancano vale la terra
    /// liscia. Serve a guardare centinaia di aerei in ogni direzione senza rifare il profilo per ciascuno.
    /// </summary>
    public ScatterStation Station(GeoPoint st, double antM, double k = 4.0 / 3)
    {
        var missing = new HashSet<(int, int)>();
        double Ground(GeoPoint p)
        {
            var key = ((int)Math.Floor(p.Lat), (int)Math.Floor(p.Lon));
            if (missing.Contains(key)) return 0;
            if (Elevation(p.Lat, p.Lon) is { } g) return g;
            missing.Add(key); return 0;   // non si torna sul disco per ogni punto
        }
        double h1 = Ground(st) + antM, re = Geo.R * k; var hor = new double[360];
        for (int az = 0; az < 360; az++)
        {
            double top = Math.Tan(ScatterStation.SmoothHorizon(h1, k) * Math.PI / 180);
            for (double x = 0.25; x < 200; x += x < 20 ? 0.25 : x < 60 ? 0.5 : 1.0)
                if (Ground(Geo.Destination(st, az, x)) is > 0 and var g) top = Math.Max(top, (g - h1) / 1000 / x - x / (2 * re));
            hor[az] = Math.Atan(top) * 180 / Math.PI;
        }
        return new ScatterStation(st, h1, hor);
    }

    /// <summary>
    /// Linea di vista dalla stazione (suolo + antenna) all'aereo (quota s.l.m.), con curvatura e rifrazione (raggio k·R):
    /// ostruita se terreno + rigonfiamento supera il raggio retto. Passo 250 m nei primi 20 km, poi 500 m, poi 1 km; al
    /// massimo 200 km. Tessere mancanti = terra liscia.
    /// </summary>
    public bool LineOfSight(GeoPoint st, double antM, GeoPoint plane, double planeAltM, double k = 4.0 / 3)
    {
        var d = Geo.Km(st, plane);
        if (d < 0.5) return true;
        var brg = Geo.Bearing(st, plane);
        var h1 = (Elevation(st.Lat, st.Lon) ?? 0) + antM;
        var re = Geo.R * k;
        var max = Math.Min(d, 200);
        for (double x = 0.25; x < max; x += x < 20 ? 0.25 : x < 60 ? 0.5 : 1.0)
        {
            var p = Geo.Destination(st, brg, x);
            var ground = Elevation(p.Lat, p.Lon);
            if (ground == null) continue;
            var bulgeM = x * (d - x) / (2 * re) * 1000;
            var ray = h1 + (planeAltM - h1) * x / d;
            if (ground.Value + bulgeM > ray) return false;
        }
        return true;
    }
}
