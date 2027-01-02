// YA-CONTEST — GPL-3.0-or-later
// Motore dell'indice tropo ripreso da LIVETROPOVHF di IC8TEM (https://github.com/ic8tem/LIVETROPOVHF, GPL-3.0),
// file Core/TropoIndex.cs della versione 1.7.5: tarature dei colori (Tarature/hepburn-europa.json e f5len-mondo.json,
// qui incluse nel codice), lettura delle immagini, scelta dell'immagine con l'ora valida più vicina.
// Differenze rispetto a LIVETROPOVHF: niente lettura degli assi con l'OCR (le regioni usate qui hanno gli estremi di
// fabbrica), immagini salvate in una cartella del modulo VHF con un indice, così entro 6 ore (lo stesso intervallo di
// aggiornamento di LIVETROPOVHF) si riusano senza riscaricarle; si possono anche leggere le immagini già scaricate da
// un LIVETROPOVHF installato (cartella Dati), senza nessun accesso alla rete.
#nullable disable
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Avalonia.Media.Imaging;

namespace YaContest.Vhf.Tropo;

/// <summary>Taratura di un tipo di mappa (Hepburn o F5LEN): come leggere i colori.</summary>
public sealed class TropoCalibration
{
    public string Nome = "";
    public string Fonte = "";            // "hepburn" o "f5len"
    public bool Attivo;
    public List<(double x, double y, double lat, double lon)> Punti = new();
    public List<(byte r, byte g, byte b, double valore)> Legenda = new();
    public int Tolleranza = 40;
    public double ScalaA = 1, ScalaB = 0;   // valore finale = A · valore letto + B

    double[] _fx, _fy;   // pixel = f(lon, lat)
    public bool HasFit => _fx != null && _fy != null;

    /// <summary>Tarature di fabbrica di LIVETROPOVHF 1.7.5 (cartella Tarature).</summary>
    public const string HepburnJson = """
    { "nome": "Hepburn", "fonte": "hepburn", "attivo": true, "tolleranza": 24, "scala_a": 1, "scala_b": 0,
      "legenda": [
        { "colore": "#8200DC", "valore": 1 }, { "colore": "#3377FF", "valore": 2 }, { "colore": "#02D0A1", "valore": 3 },
        { "colore": "#A0E632", "valore": 4 }, { "colore": "#E6DC32", "valore": 5 }, { "colore": "#E6AF2D", "valore": 6 },
        { "colore": "#F08228", "valore": 7 }, { "colore": "#FA3C3C", "valore": 8 }, { "colore": "#FF80C0", "valore": 9 },
        { "colore": "#FFB4DC", "valore": 10 }, { "colore": "#CC86CC", "valore": 11 } ] }
    """;
    public const string F5lenJson = """
    { "nome": "F5LEN", "fonte": "f5len", "attivo": true, "tolleranza": 24, "scala_a": 1, "scala_b": 0,
      "legenda": [
        { "colore": "#AAAAAA", "valore": 0 }, { "colore": "#FFFFFF", "valore": 0 }, { "colore": "#A000C8", "valore": 0.5 },
        { "colore": "#8200DC", "valore": 1 }, { "colore": "#00DC00", "valore": 3.5 }, { "colore": "#E6DC32", "valore": 5 },
        { "colore": "#F08228", "valore": 7 }, { "colore": "#FA3C3C", "valore": 8 } ] }
    """;

    public static List<TropoCalibration> Defaults() => new() { Parse(HepburnJson), Parse(F5lenJson) };

    public static TropoCalibration Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var r = doc.RootElement;
        var c = new TropoCalibration();
        if (r.TryGetProperty("nome", out var v)) c.Nome = v.GetString() ?? "";
        if (r.TryGetProperty("fonte", out v)) c.Fonte = (v.GetString() ?? "").ToLowerInvariant();
        if (r.TryGetProperty("attivo", out v)) c.Attivo = v.ValueKind == JsonValueKind.True;
        if (r.TryGetProperty("tolleranza", out v) && v.ValueKind == JsonValueKind.Number) c.Tolleranza = v.GetInt32();
        if (r.TryGetProperty("scala_a", out v) && v.ValueKind == JsonValueKind.Number) c.ScalaA = v.GetDouble();
        if (r.TryGetProperty("scala_b", out v) && v.ValueKind == JsonValueKind.Number) c.ScalaB = v.GetDouble();
        if (r.TryGetProperty("punti_controllo", out v))
            foreach (var p in v.EnumerateArray())
                c.Punti.Add((p.GetProperty("x").GetDouble(), p.GetProperty("y").GetDouble(), p.GetProperty("lat").GetDouble(), p.GetProperty("lon").GetDouble()));
        if (r.TryGetProperty("legenda", out v))
            foreach (var p in v.EnumerateArray())
            {
                var hex = (p.GetProperty("colore").GetString() ?? "#000000").TrimStart('#');
                byte R = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
                byte G = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
                byte B = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
                c.Legenda.Add((R, G, B, p.GetProperty("valore").GetDouble()));
            }
        c.Fit();
        return c;
    }

    public void Fit()
    {
        int n = Punti.Count;
        if (n < 3) return;
        bool quad = n >= 6;
        int m = quad ? 6 : 3;
        double[] Row(double lon, double lat) => quad
            ? new[] { 1, lon, lat, lon * lon, lat * lat, lon * lat }
            : new[] { 1, lon, lat };
        var A = Punti.Select(p => Row(p.lon, p.lat)).ToArray();
        _fx = LeastSquares(A, Punti.Select(p => p.x).ToArray(), m);
        _fy = LeastSquares(A, Punti.Select(p => p.y).ToArray(), m);
    }

    static double[] LeastSquares(double[][] A, double[] b, int m)
    {
        var N = new double[m, m + 1];
        for (int i = 0; i < A.Length; i++)
            for (int r = 0; r < m; r++)
            {
                for (int c = 0; c < m; c++) N[r, c] += A[i][r] * A[i][c];
                N[r, m] += A[i][r] * b[i];
            }
        for (int col = 0; col < m; col++)
        {
            int piv = col;
            for (int r = col + 1; r < m; r++) if (Math.Abs(N[r, col]) > Math.Abs(N[piv, col])) piv = r;
            if (Math.Abs(N[piv, col]) < 1e-12) return null;
            for (int c = 0; c <= m; c++) { var t = N[col, c]; N[col, c] = N[piv, c]; N[piv, c] = t; }
            for (int r = 0; r < m; r++)
            {
                if (r == col) continue;
                double f = N[r, col] / N[col, col];
                for (int c = col; c <= m; c++) N[r, c] -= f * N[col, c];
            }
        }
        var x = new double[m];
        for (int i = 0; i < m; i++) x[i] = N[i, m] / N[i, i];
        return x;
    }

    public (double x, double y) ToPixel(double lat, double lon)
    {
        double[] row = _fx.Length == 6 ? new[] { 1, lon, lat, lon * lon, lat * lat, lon * lat } : new[] { 1, lon, lat };
        double x = 0, y = 0;
        for (int i = 0; i < row.Length; i++) { x += _fx[i] * row[i]; y += _fy[i] * row[i]; }
        return (x, y);
    }

    public double ColorToValue(byte r, byte g, byte b)
    {
        double best = double.NaN; int bd = int.MaxValue;
        foreach (var l in Legenda)
        {
            int d = Math.Abs(l.r - r) + Math.Abs(l.g - g) + Math.Abs(l.b - b);
            if (d < bd) { bd = d; best = l.valore; }
        }
        return bd <= Tolleranza ? ScalaA * best + ScalaB : double.NaN;
    }
}

/// <summary>Voce dell'indice delle immagini salvate (per riusarle senza riscaricarle).</summary>
public sealed class TropoCacheEntry
{
    public string Region { get; set; } = "";
    public string Fonte { get; set; } = "";
    public int Hours { get; set; }
    public string Url { get; set; } = "";
    public string File { get; set; } = "";
    public DateTime RunUtc { get; set; }
    public DateTime FetchedUtc { get; set; }
    /// <summary>Lo scaricamento non era completo: si riprova prima (<see cref="TropoIndex.RetryHours"/>).</summary>
    public bool Partial { get; set; }
}

/// <summary>
/// Indice tropo. Ogni immagine diventa un TropoRaster collocato sulla Terra; il valore in un punto si ricava, per ogni
/// fonte, dalle immagini che coprono quel punto, scegliendo quella con l'ora valida più vicina (a parità, la più
/// dettagliata e poi la più recente). Dove nessuna immagine copre il punto il valore è NaN: nessun dato.
/// </summary>
public sealed class TropoIndex
{
    /// <summary>Stesso intervallo di aggiornamento di LIVETROPOVHF (Pressure.RefreshHours = 6).</summary>
    public const double RefreshHours = 6;
    /// <summary>Dopo uno scaricamento a metà si riprova dopo un'ora.</summary>
    public const double RetryHours = 1;
    static DateTime Age(DateTime fetchedUtc, bool partial) => partial ? fetchedUtc.AddHours(RetryHours - RefreshHours) : fetchedUtc;

    public List<TropoCalibration> Calibrations = TropoCalibration.Defaults();
    public string Status = "Indice tropo: nessun dato";
    public DateTime LastUpdateUtc;
    public event Action Changed;
    public event Action<string> Log;

    /// <summary>Quali regioni usare (impostazione del modulo VHF).</summary>
    public Func<TropoRegion, bool> RegionEnabled = r => r.Key is "hep_eur" or "f5_eu";

    List<TropoRaster> _rasters = new();
    readonly Dictionary<(string, long), List<TropoRaster>> _cand = new();
    readonly object _lock = new();
    public IReadOnlyList<TropoRaster> Rasters { get { lock (_lock) return _rasters.ToList(); } }
    public bool HasData { get { lock (_lock) return _rasters.Count > 0; } }
    public int Version { get; private set; }

    /// <summary>Decodifica di un'immagine (sostituibile nelle prove).</summary>
    public static Func<byte[], (int w, int h, int stride, byte[] px, bool rgba)> Decoder = ReadPixels;

    /// <summary>Sostituisce le immagini lette (per fonte e regione). <paramref name="fetchedUtc"/> = quando sono state scaricate (adesso, se manca).</summary>
    public void SetRasters(IEnumerable<TropoRaster> list, DateTime? fetchedUtc = null)
    {
        lock (_lock) { _rasters = list.ToList(); _cand.Clear(); Version++; }
        LastUpdateUtc = fetchedUtc ?? DateTime.UtcNow;   // lette dal disco restano vecchie come sono: a 6 ore si riscaricano
        Changed?.Invoke();
    }

    /// <summary>Raster da un'immagine già in memoria (null se non è collocabile).</summary>
    public TropoRaster Build(TropoRegion reg, string fonte, (int w, int h, int stride, byte[] px, bool rgba) img, int hours, DateTime runUtc, string url, out string why)
    {
        why = "";
        var cal = Calibrations.FirstOrDefault(c => c.Fonte == fonte);
        if (cal == null || !cal.Attivo || cal.Legenda.Count < 2) { why = "taratura assente"; return null; }
        var r = TropoRaster.Build(cal, reg, img, TropoSources.FindFrame(img), out why);
        if (r == null) return null;
        r.Url = url; r.Hours = hours; r.FetchedUtc = DateTime.UtcNow;
        r.RunUtc = runUtc; r.ValidUtc = runUtc.AddHours(hours);
        return r;
    }

    /// <summary>Scarica un'immagine e ne restituisce i byte con l'ora di produzione (Last-Modified, se c'è).</summary>
    public static async Task<(byte[] bytes, DateTime produced)> Download(HttpClient http, string url, CancellationToken ct)
    {
        using var resp = await http.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();
        var bytes = await resp.Content.ReadAsByteArrayAsync(ct);
        var lm = resp.Content.Headers.LastModified;
        return (bytes, lm.HasValue ? lm.Value.UtcDateTime : DateTime.UtcNow);
    }

    /// <summary>L'ora valida di una mappa serve: non è passata da più di 3 ore e sta nell'orizzonte (più 6 ore, per l'ultima colonna).</summary>
    internal static bool Useful(DateTime validUtc, DateTime nowUtc, int maxHours) => validUtc >= nowUtc.AddHours(-3) && validUtc <= nowUtc.AddHours(maxHours + 6);

    static string IndexPath(string dir) => Path.Combine(dir, "tropo_indice.json");

    /// <summary>
    /// Scarica le immagini delle regioni scelte (come LIVETROPOVHF: per Hepburn legge la pagina della regione, per
    /// F5LEN i nomi fissi), solo le ore fino a <paramref name="maxHours"/>; le salva in <paramref name="cacheDir"/>.
    /// Se ne arriva solo una parte, per le altre restano le mappe di prima che valgono ancora.
    /// </summary>
    public async Task UpdateAsync(HttpClient http, string cacheDir, int maxHours, CancellationToken ct)
    {
        var fresh = new List<TropoRaster>(); var index = new List<TropoCacheEntry>(); var problems = new List<string>(); var files = new List<byte[]>();
        var holes = new HashSet<string>(); bool retry = false;   // regioni a cui manca qualcosa; mancanze da riprovare presto
        Directory.CreateDirectory(cacheDir);
        foreach (var fonte in new[] { "hepburn", "f5len" })
        {
            foreach (var reg in TropoSources.For(fonte).Where(r => RegionEnabled(r) && r.HasExtents))
            {
                List<TropoImageRef> refs;
                try { refs = await TropoSources.ListImages(http, reg); }
                catch (Exception ex) { problems.Add($"{fonte} {reg.Nome}: {ex.Message}"); holes.Add(reg.Key); retry = true; continue; }
                if (refs.Count == 0) { problems.Add($"{fonte} {reg.Nome}: nessuna mappa in elenco"); holes.Add(reg.Key); retry = true; }
                // ore già passate e oltre l'orizzonte richiesto: non servono. L'orizzonte si conta da adesso e non dalla corsa, che può
                // avere più di un giorno (Hepburn ne fa una sola): contato dalla corsa mancavano le ultime ore
                DateTime? regRun = null;   // F5LEN: la corsa si sa dalla prima immagine
                foreach (var im in refs)
                {
                    ct.ThrowIfCancellationRequested();
                    try
                    {
                        var known = im.RunUtc ?? regRun;
                        if (known is DateTime k ? !Useful(k.AddHours(im.Hours), DateTime.UtcNow, maxHours) : im.Hours > maxHours + 6) continue;
                        var (bytes, produced) = await Download(http, im.Url, ct);
                        var run = im.RunUtc ?? TropoSources.EstimateRun(fonte, produced);
                        var file = $"tropo_{reg.Key}_{run:yyyyMMddHH}_{im.Hours:000}.png";   // con la corsa: le mappe nuove non coprono quelle di prima
                        var r = Build(reg, fonte, Decoder(bytes), im.Hours, run, im.Url, out var why);
                        if (r == null) { problems.Add($"{fonte} {reg.Nome} +{im.Hours} h: {why}"); holes.Add(reg.Key); continue; }
                        regRun ??= run;
                        fresh.Add(r);
                        index.Add(new TropoCacheEntry { Region = reg.Key, Fonte = fonte, Hours = im.Hours, Url = im.Url, File = file, RunUtc = run, FetchedUtc = DateTime.UtcNow });
                        files.Add(bytes);
                    }
                    catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }   // un tempo scaduto (40 s) è un'immagine persa, non un annullamento
                    catch (Exception ex)
                    {
                        problems.Add($"{fonte} {reg.Nome} +{im.Hours} h: {ex.Message}"); holes.Add(reg.Key);
                        retry |= ex is not HttpRequestException { StatusCode: System.Net.HttpStatusCode.NotFound };   // una mappa che il sito non ha non si richiede ogni ora
                    }
                }
                Log?.Invoke($"{DateTime.UtcNow:HH:mm:ss}  {(fonte == "hepburn" ? "Hepburn" : "F5LEN")} {reg.Nome}: {fresh.Count(x => x.Region == reg.Key)} mappe lette");
            }
        }
        foreach (var p in problems.Take(12)) Log?.Invoke($"{DateTime.UtcNow:HH:mm:ss}  {p}");
        int got = fresh.Count;
        if (holes.Count > 0) KeepOld(cacheDir, maxHours, holes, fresh, index, files);
        if (got > 0)
        {
            foreach (var e in index) e.Partial = retry;
            SaveCache(cacheDir, index, files);
            SetRasters(fresh, Age(DateTime.UtcNow, retry));
        }
        else if (fresh.Count > 0 && !HasData) SetRasters(fresh, fresh.Max(x => x.FetchedUtc));   // niente di nuovo: meglio quelle di prima, con la loro età
        Status = got > 0 ? $"Indice tropo: {got} mappe scaricate alle {DateTime.UtcNow:HH:mm} UTC" + (fresh.Count > got ? $", {fresh.Count - got} tenute da prima (scaricamento incompleto)" : "") : "Indice tropo: nessuna mappa letta" + (problems.Count > 0 ? " (" + problems[0] + ")" : "");
        Changed?.Invoke();
    }

    /// <summary>Aggiunge a quelle nuove le mappe di prima delle regioni <paramref name="holes"/>, dal disco e dalla memoria: solo le ore che mancano e che servono ancora.</summary>
    void KeepOld(string dir, int maxHours, HashSet<string> holes, List<TropoRaster> fresh, List<TropoCacheEntry> index, List<byte[]> files)
    {
        var now = DateTime.UtcNow; var mem = Rasters;
        bool Missing(string region, DateTime valid) => holes.Contains(region) && Useful(valid, now, maxHours) && !fresh.Any(x => x.Region == region && Math.Abs((x.ValidUtc - valid).TotalMinutes) < 1);
        try
        {
            foreach (var e in ReadIndex(dir).OrderByDescending(x => x.RunUtc))
            {
                if (!Missing(e.Region, e.RunUtc.AddHours(e.Hours)) || !File.Exists(Path.Combine(dir, e.File))) continue;
                var r = mem.FirstOrDefault(x => x.Region == e.Region && x.RunUtc == e.RunUtc && x.Hours == e.Hours) ?? FromDisk(dir, e);
                if (r != null) { fresh.Add(r); index.Add(e); files.Add(null); }
            }
        }
        catch (Exception ex) { Log?.Invoke("Indice tropo salvato non leggibile: " + ex.Message); }
        foreach (var r in mem.OrderByDescending(x => x.RunUtc)) if (Missing(r.Region, r.ValidUtc)) fresh.Add(r);   // prese da LIVETROPOVHF: qui sul disco non ci sono
    }

    static List<TropoCacheEntry> ReadIndex(string dir) => File.Exists(IndexPath(dir)) ? JsonSerializer.Deserialize<List<TropoCacheEntry>>(File.ReadAllText(IndexPath(dir))) ?? new() : new();

    TropoRaster FromDisk(string dir, TropoCacheEntry e)
    {
        var reg = TropoSources.Regions.FirstOrDefault(r => r.Key == e.Region); var p = Path.Combine(dir, e.File);
        if (reg == null || !RegionEnabled(reg) || !File.Exists(p)) return null;
        var r = Build(reg, e.Fonte, Decoder(File.ReadAllBytes(p)), e.Hours, e.RunUtc, e.Url, out _);
        if (r != null) r.FetchedUtc = e.FetchedUtc;
        return r;
    }

    /// <summary>
    /// Immagini e indice su disco, solo a scaricamento finito: uno interrotto lascia intatto quello che c'era. Prima le immagini
    /// nuove (hanno la corsa nel nome, non coprono quelle di prima), poi l'indice tutto insieme, infine si tolgono quelle che non servono più.
    /// </summary>
    static void SaveCache(string dir, List<TropoCacheEntry> index, List<byte[]> files)
    {
        try
        {
            for (int i = 0; i < index.Count; i++) if (files[i] != null) File.WriteAllBytes(Path.Combine(dir, index[i].File), files[i]);
            var tmp = IndexPath(dir) + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(index)); File.Move(tmp, IndexPath(dir), true);
            var used = index.Select(x => x.File).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var f in Directory.GetFiles(dir, "tropo_*.png")) if (!used.Contains(Path.GetFileName(f))) File.Delete(f);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>Immagini salvate dal modulo VHF: valide se scaricate da meno di <see cref="RefreshHours"/> ore.</summary>
    public bool LoadCache(string cacheDir)
    {
        try
        {
            var idx = ReadIndex(cacheDir);
            if (idx.Count == 0) return false;
            var age = Age(idx.Max(x => x.FetchedUtc), idx.Any(x => x.Partial));
            if (DateTime.UtcNow - age > TimeSpan.FromHours(RefreshHours)) return false;
            var list = idx.Select(e => FromDisk(cacheDir, e)).Where(r => r != null).ToList();
            if (list.Count == 0) return false;
            SetRasters(list, age);
            Status = $"Indice tropo: {list.Count} mappe (scaricate alle {idx.Max(x => x.FetchedUtc):HH:mm} UTC)";
            Changed?.Invoke();
            return true;
        }
        catch (Exception ex) { Log?.Invoke("Indice tropo salvato non leggibile: " + ex.Message); return false; }
    }

    /// <summary>
    /// Corsa di Hepburn dall'ora in cui la mappa è stata scaricata, senza la rete: esce una volta al giorno verso le 17:50 UTC.
    /// Scaricata fra le 16 e le 18:30 può essere quella di oggi o di ieri: null, non si sa.
    /// </summary>
    internal static DateTime? HepburnRunAt(DateTime savedUtc)
    {
        var h = savedUtc.TimeOfDay.TotalHours;
        return h is >= 16 and < 18.5 ? null : savedUtc.Date.AddHours(h < 16 ? -12 : 12);
    }

    /// <summary>
    /// Immagini già scaricate da LIVETROPOVHF (cartella Dati, file tropo_{regione}_{ore}.png). L'ora del file è quella dello
    /// scaricamento, non della mappa: fra le due possono passare 12 ore, quindi da sola non dice la corsa. Con
    /// <paramref name="http"/> si chiede al sito la sola intestazione di un'immagine per regione: se è ancora la stessa
    /// (stessa lunghezza) dà l'ora di produzione; se il sito ne ha una più nuova quelle sul disco si lasciano stare. Senza risposta
    /// si usano solo le mappe di Hepburn scaricate in ore in cui la corsa è certa. Any = qualcosa di letto, All = tutte le regioni.
    /// </summary>
    public async Task<(bool Any, bool All)> LoadLiveTropoAsync(string dataDir, int maxHours, HttpClient http, CancellationToken ct)
    {
        try
        {
            if (!Directory.Exists(dataDir)) return (false, false);
            var list = new List<TropoRaster>();
            DateTime newest = default, now = DateTime.UtcNow; bool all = true, asked = http != null;
            foreach (var reg in TropoSources.Regions.Where(r => RegionEnabled(r) && r.HasExtents))
            {
                var files = new List<(string Path, int Hours, DateTime Saved)>();
                foreach (var f in Directory.EnumerateFiles(dataDir, $"tropo_{reg.Key}_*.png"))
                {
                    var name = Path.GetFileNameWithoutExtension(f);
                    if (!int.TryParse(name.Substring(name.LastIndexOf('_') + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var h)) continue;
                    var when = File.GetLastWriteTimeUtc(f);
                    if (now - when <= TimeSpan.FromHours(RefreshHours * 2)) files.Add((f, h, when));   // più vecchie: LIVETROPOVHF spento da tempo
                }
                DateTime? run = null;
                if (files.Count > 0)
                {
                    var probe = files.OrderBy(x => x.Hours).First();
                    var (answered, made) = http == null ? (false, null) : await Produced(http, TropoSources.ImageUrl(reg, probe.Hours), new FileInfo(probe.Path).Length, ct);
                    if (made is DateTime m) run = TropoSources.EstimateRun(reg.Fonte, m);
                    else if (!answered) { asked = false; run = reg.Fonte == "hepburn" ? HepburnRunAt(probe.Saved) : null; }
                    // scaricate in più volte: la corsa vale solo per quelle prese insieme
                    files.RemoveAll(x => Math.Abs((x.Saved - probe.Saved).TotalMinutes) > 20);
                }
                int before = list.Count;
                if (run is DateTime rr)
                    foreach (var (path, h, when) in files.Where(x => Useful(rr.AddHours(x.Hours), now, maxHours)))
                    {
                        ct.ThrowIfCancellationRequested();
                        var r = Build(reg, reg.Fonte, Decoder(File.ReadAllBytes(path)), h, rr, path, out _);
                        if (r != null) { r.FetchedUtc = when; list.Add(r); if (when > newest) newest = when; }
                    }
                if (list.Count == before) all = false;
            }
            if (list.Count == 0) return (false, false);
            // con la rete le mappe sono state appena confrontate col sito: valgono come scaricate adesso
            SetRasters(list, asked ? now : newest);
            Status = $"Indice tropo: {list.Count} mappe da LIVETROPOVHF (scaricate alle {newest:HH:mm} UTC)";
            Changed?.Invoke();
            return (true, all);
        }
        catch (OperationCanceledException) { throw; }
        catch (Exception ex) { Log?.Invoke("LIVETROPOVHF: " + ex.Message); return (false, false); }
    }

    /// <summary>Il sito ha risposto? E l'ora di produzione (Last-Modified) dell'immagine, se è ancora lunga quanto quella sul disco.</summary>
    static async Task<(bool Answered, DateTime? Made)> Produced(HttpClient http, string url, long length, CancellationToken ct)
    {
        try
        {
            using var q = new HttpRequestMessage(HttpMethod.Head, url);
            using var resp = await http.SendAsync(q, ct);
            if (!resp.IsSuccessStatusCode) return (false, null);
            return (true, resp.Content.Headers.ContentLength == length ? resp.Content.Headers.LastModified?.UtcDateTime : null);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException || ex is OperationCanceledException && !ct.IsCancellationRequested) { return (false, null); }
    }

    /// <summary>Pixel di un'immagine: larghezza, altezza, riga in byte, dati, ordine RGBA (altrimenti BGRA).</summary>
    public static (int w, int h, int stride, byte[] px, bool rgba) ReadPixels(byte[] png)
    {
        using var ms = new MemoryStream(png);
        using var wb = WriteableBitmap.Decode(ms);
        int w = wb.PixelSize.Width, h = wb.PixelSize.Height;
        using var fb = wb.Lock();
        var px = new byte[fb.RowBytes * h];
        Marshal.Copy(fb.Address, px, 0, px.Length);
        return (w, h, fb.RowBytes, px, fb.Format.ToString().StartsWith("Rgba", StringComparison.OrdinalIgnoreCase));
    }

    public static (byte r, byte g, byte b) PixelAt((int w, int h, int stride, byte[] px, bool rgba) img, int x, int y)
    {
        x = Math.Clamp(x, 0, img.w - 1); y = Math.Clamp(y, 0, img.h - 1);
        int o = y * img.stride + x * 4;
        return img.rgba ? (img.px[o], img.px[o + 1], img.px[o + 2]) : (img.px[o + 2], img.px[o + 1], img.px[o]);
    }

    /// <summary>Valore in un punto: fonte "hepburn", "f5len" o "media"; ora valida in UTC.</summary>
    public double Value(string fonte, double lat, double lon, DateTime utc)
    {
        if (fonte == "media")
        {
            double h = Value("hepburn", lat, lon, utc), f = Value("f5len", lat, lon, utc);
            if (double.IsNaN(h)) return f;
            if (double.IsNaN(f)) return h;
            return (h + f) / 2;
        }
        var key = (fonte, utc.Ticks / TimeSpan.TicksPerMinute);
        List<TropoRaster> cand;
        lock (_lock)
        {
            if (!_cand.TryGetValue(key, out cand))
            {
                cand = _rasters.Where(r => r.Fonte == fonte && Math.Abs((r.ValidUtc - utc).TotalHours) <= 6.01)
                    .OrderBy(r => Math.Abs((r.ValidUtc - utc).TotalHours) <= 1.51 ? 0 : 1)
                    .ThenBy(r => Math.Round(r.DegPerPx, 4))
                    .ThenBy(r => Math.Round(Math.Abs((r.ValidUtc - utc).TotalHours), 2))
                    .ThenByDescending(r => r.RunUtc).ToList();
                if (_cand.Count > 256) _cand.Clear();
                _cand[key] = cand;
            }
        }
        TropoRaster best = null;
        foreach (var r in cand) if (r.Covers(lat, lon)) { best = r; break; }
        return best == null ? double.NaN : best.Sample(lat, lon);
    }
}
