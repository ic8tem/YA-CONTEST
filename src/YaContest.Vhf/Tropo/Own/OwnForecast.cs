// YA-CONTEST — GPL-3.0-or-later
// Previsione propria («Propria» di LIVETROPOVHF) dai profili del modello GFS, ripresa da LIVETROPOVHF di IC8TEM
// (https://github.com/ic8tem/LIVETROPOVHF, GPL-3.0), file Forecast/OwnForecast.cs della versione 1.8.3 (classe
// OwnForecast): griglia, alta pressione estesa, persistenza, indice 0–10 interpolato fra le quattro celle vicine.
// Differenze: la zona è fissa (circa 1000 km intorno al quadratone a 4 caratteri della stazione) con passo di 1°; si
// tengono solo l'indice su cinque bande e i condotti di ogni cella (DuctCheck.cs), non i profili; su disco resta un file solo, l'ultima griglia calcolata; niente
// correzione dagli spot, casi storici, altri modelli meteo, percorsi col terreno.
using YaContest.Core.Geo;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tropo;

internal sealed class OwnForecast
{
    public const double RadiusKm = 1000, FreqMHz = 144.3;
    /// <summary>Punti al massimo quando si ripiega su Open-Meteo (conta ogni punto come una richiesta).</summary>
    const int OpenMeteoMaxPoints = 240;
    /// <summary>Pausa fra due tentativi: per la stessa zona e, più corta, fra zone diverse.</summary>
    public static readonly TimeSpan RetryEvery = TimeSpan.FromMinutes(15), RetryGap = TimeSpan.FromSeconds(60);
    /// <summary>Frequenze dell'indice salvato (MHz); <see cref="Main"/> è quella della tabella e del puntamento.</summary>
    public static readonly double[] Freqs = { 50.2, FreqMHz, 432.2, 1296.2, 10368.1 };
    public const int Main = 1;
    /// <summary>La frequenza salvata più vicina.</summary>
    public static int FreqIndex(double mhz) => Enumerable.Range(0, Freqs.Length).OrderBy(i => Math.Abs(Math.Log(Freqs[i] / mhz))).First();
    const string Magic = "YA-GFS-3", FileName = "propria_gfs.bin";

    /// <summary>Riquadro in gradi interi.</summary>
    internal readonly record struct Box(int LatMin, int LatMax, int LonMin, int LonMax);

    /// <summary>Griglia pronta: non cambia più dopo la pubblicazione, quindi si legge senza blocchi.</summary>
    internal sealed class Snapshot
    {
        public Box Area;
        public double Step;
        public int Rows, Cols;
        public DateTime RunUtc, FetchedUtc;
        public string Source = "";
        public DateTime[] Times = Array.Empty<DateTime>();
        public float[][][,] Bands = Array.Empty<float[][,]>();   // [frequenza][istante][riga da sud, colonna da ovest]
        public float[][,] Index => Bands[Main];
        public DuctCell?[][,] Ducts = Array.Empty<DuctCell?[,]>();   // stesse celle; null = profilo mancante
    }

    volatile Snapshot? _snap;
    readonly Dictionary<Box, DateTime> _tries = new();   // ultimo tentativo per zona (anche come blocco per _lastTry)
    DateTime _lastTry;
    int _busy;
    /// <summary>Aumenta a ogni griglia nuova (chi tiene valori calcolati sa che sono vecchi).</summary>
    public int Version { get; private set; }
    public string Status { get; private set; } = "Previsione propria: nessun dato";
    /// <summary>Stato cambiato (anche da un altro thread).</summary>
    public event Action? Changed;

    public Snapshot? Current => _snap;
    /// <summary>Scaricamento o calcolo in corso.</summary>
    public bool Busy => _busy != 0;
    void Say(string s) { Status = s; Changed?.Invoke(); }

    /// <summary>Zona da scaricare: gradi interi intorno al centro del quadratone (4 caratteri), mai il locatore preciso. Null se non ha senso.</summary>
    public static Box? AreaFor(string locator)
    {
        if (locator.Length < 4 || !Locator.IsValid(locator[..4])) return null;
        var c = Geo.FromLocator(locator[..4]);
        double dLat = RadiusKm / 111.2, dLon = Math.Min(16, dLat / Math.Max(0.1, Math.Cos(c.Lat * Math.PI / 180)));
        var b = new Box((int)Math.Max(-70, Math.Floor(c.Lat - dLat)), (int)Math.Min(75, Math.Ceiling(c.Lat + dLat)),
                        (int)Math.Max(-179, Math.Floor(c.Lon - dLon)), (int)Math.Min(179, Math.Ceiling(c.Lon + dLon)));
        return b.LatMax - b.LatMin >= 2 && b.LonMax - b.LonMin >= 2 ? b : null;
    }

    /// <summary>C'è una griglia per questa zona con un istante vicino a quest'ora.</summary>
    public bool Covers(string locator, DateTime utc) => _snap is { } s && AreaFor(locator) == s.Area && TimeIndex(s, utc) >= 0;

    /// <summary>Serve scaricare: niente dati per la zona o corsa più nuova uscita su NOMADS. Al massimo un tentativo ogni 15 minuti per la stessa zona e uno al minuto in tutto.</summary>
    public bool NeedsUpdate(string locator, DateTime nowUtc)
    {
        if (_busy != 0 || AreaFor(locator) is not { } box || UpToDate(locator, nowUtc)) return false;
        lock (_tries) return nowUtc - _lastTry >= RetryGap && (!_tries.TryGetValue(box, out var t) || nowUtc - t >= RetryEvery);
    }

    bool UpToDate(string locator, DateTime nowUtc) => Covers(locator, nowUtc) && _snap!.RunUtc >= GfsProfiles.ExpectedRun(nowUtc);

    /// <summary>
    /// Scarica e calcola. Vero se alla fine ci sono dati buoni per adesso. Con la corsa già scaricata non chiede niente alla
    /// rete. Da chiamare fuori dal thread dell'interfaccia; annullare con <paramref name="ct"/> (OperationCanceledException).
    /// </summary>
    public async Task<bool> UpdateAsync(HttpClient http, string cacheDir, string locator, CancellationToken ct, DateTime? now = null)
    {
        var nowUtc = now ?? DateTime.UtcNow;
        if (AreaFor(locator) is not { } box) { Say("Previsione propria: zona della stazione non valida"); return false; }
        if (UpToDate(locator, nowUtc)) { Say(Describe(_snap!)); return true; }
        if (Interlocked.Exchange(ref _busy, 1) != 0) return Covers(locator, nowUtc);
        lock (_tries) _tries[box] = _lastTry = nowUtc;
        try
        {
            Say("Previsione propria: scarico i profili GFS…");
            var have = Covers(locator, nowUtc) ? _snap!.RunUtc : DateTime.MinValue;
            var run = GfsProfiles.ExpectedRun(nowUtc);
            WxGrid? wx; double step = 1;
            try
            {
                wx = await GfsProfiles.FromNomads(http, Points(box, step), run, have, nowUtc, Say, ct);
                if (wx == null) { Say(Describe(_snap!)); return true; }      // la corsa nuova non c'è ancora: resta quella che c'è
            }
            catch (Exception ex) when (ex is IOException or HttpRequestException)
            {
                // con dati ancora buoni si aspetta NOMADS; Open-Meteo solo se non c'è niente
                if (have != DateTime.MinValue) { Say(Describe(_snap!) + " · " + ex.Message); return true; }
                Say("NOMADS non risponde: continuo con Open-Meteo…");
                // passi interi: anche qui in rete vanno solo gradi interi
                foreach (var s in new[] { 1.0, 2, 3, 4, 5 }) { step = s; if (Dim(box, s) is var (r, c) && r * c <= OpenMeteoMaxPoints) break; }
                wx = await GfsProfiles.FromOpenMeteo(http, Points(box, step), run, Say, ct);
            }
            var snap = await ComputeAsync(http, wx, box, step, nowUtc, ct);
            if (!snap.Index.Any(g => g.Cast<float>().Any(v => !float.IsNaN(v)))) throw new IOException("i dati ricevuti non contengono profili validi");
            Publish(snap);
            lock (_tries) { _tries.Clear(); _tries[box] = nowUtc; }   // il servizio risponde: le altre zone non devono più aspettare
            Save(snap, cacheDir);
            return Covers(locator, nowUtc);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { lock (_tries) _tries.Remove(box); Status = "Previsione propria: interrotta"; throw; }
        catch (Exception ex)
        {
            Say("Previsione propria non riuscita: " + (ex is OperationCanceledException ? "tempo scaduto" : ex.Message));
            return Covers(locator, nowUtc);
        }
        finally { Interlocked.Exchange(ref _busy, 0); }
    }

    void Publish(Snapshot s) { _snap = s; Version++; Say(Describe(s)); }

    static string Describe(Snapshot s) => $"Previsione propria: GFS delle {s.RunUtc:dd/MM HH} UTC da {s.Source}, {s.Rows * s.Cols} punti, calcolata alle {s.FetchedUtc:HH:mm} UTC";

    static (int Rows, int Cols) Dim(Box b, double step) => ((int)Math.Ceiling((b.LatMax - b.LatMin) / step) + 1, (int)Math.Ceiling((b.LonMax - b.LonMin) / step) + 1);

    static List<GeoPoint> Points(Box b, double step)
    {
        var (rows, cols) = Dim(b, step);
        var l = new List<GeoPoint>(rows * cols);
        for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++) l.Add(new GeoPoint(b.LatMin + r * step, b.LonMin + c * step));
        return l;
    }

    /// <summary>Dai profili all'indice: un istante alla volta, così in memoria restano i profili di un istante solo.</summary>
    static async Task<Snapshot> ComputeAsync(HttpClient http, WxGrid wx, Box box, double step, DateTime nowUtc, CancellationToken ct)
    {
        var (rows, cols) = Dim(box, step);
        // mare: celle con la SST; il calo delle ultime 72 ore è facoltativo (60 s di tempo, se non risponde si va avanti)
        var sea = new List<(GeoPoint, int)>();
        for (int i = 0; i < wx.Series.Length; i++)
            if (wx.Series[i] is { Elev: < 5 } s)
                for (int t = 0; t < wx.Times.Length; t++)
                    if (s.Profile(t) is { } p) { if (p.Sea && !double.IsNaN(p.Sst)) sea.Add((s.At, i)); break; }
        var drop = new Dictionary<int, double>();
        using (var cts = CancellationTokenSource.CreateLinkedTokenSource(ct))
        {
            cts.CancelAfter(TimeSpan.FromSeconds(60));
            try { await GfsProfiles.SstMemory(http, sea, drop, nowUtc, cts.Token); }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { }
        }
        int nt = wx.Times.Length;
        var gain = Freqs.Select(_ => new double[nt][,]).ToArray(); var index = Freqs.Select(_ => new float[nt][,]).ToArray(); var ducts = new DuctCell?[nt][,];
        for (int t = 0; t < nt; t++)
        {
            ct.ThrowIfCancellationRequested();
            var g = new ProfileResult?[rows, cols];
            for (int i = 0; i < wx.Series.Length; i++)
            {
                var p = g[i / cols, i % cols] = wx.Series[i]?.Profile(t);
                if (p != null && drop.TryGetValue(i, out var d)) p.SstDrop = d;
            }
            MarkHighPressure(g, rows, cols);
            ducts[t] = new DuctCell?[rows, cols];
            for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++) ducts[t][r, c] = DuctCell.From(g[r, c]);
            for (int f = 0; f < Freqs.Length; f++)
            {
                var gf = gain[f]; gf[t] = new double[rows, cols]; var x = index[f][t] = new float[rows, cols];
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < cols; c++)
                    {
                        gf[t][r, c] = g[r, c]?.GainDb(Freqs[f]) ?? double.NaN;
                        x[r, c] = (float)Math.Max(0, Math.Min(10, (gf[t][r, c] + PersistBonus(gf, t, r, c, g[r, c]?.DuctLike(Freqs[f]) ?? false)) / 2.5));   // NaN resta NaN
                    }
            }
        }
        return new Snapshot { Area = box, Step = step, Rows = rows, Cols = cols, RunUtc = wx.RunUtc, FetchedUtc = nowUtc, Source = wx.Source, Times = wx.Times, Bands = index, Ducts = ducts };
    }

    /// <summary>
    /// Persistenza: fino a +2 dB in proporzione ai 24 istanti precedenti con guadagno di almeno 13 dB, solo se la cella è già
    /// sopra 10 dB. Senza condotto il totale resta entro 16 dB.
    /// </summary>
    internal static double PersistBonus(double[][,] gain, int t, int r, int c, bool duct)
    {
        double g = gain[t][r, c];
        if (!(g >= 10) || t <= 0) return 0;
        int n = 0, hi = 0;
        for (int k = Math.Max(0, t - Refractivity.PersistSteps); k < t; k++)
        {
            double q = gain[k][r, c]; if (double.IsNaN(q)) continue;
            n++; if (q >= Refractivity.PersistThrDb) hi++;
        }
        double b = n > 0 ? Refractivity.PersistMaxDb * hi / Math.Max(n, 12) : 0;
        return duct ? b : Math.Max(0, Math.Min(b, Refractivity.NoDuctCapDb - g));
    }

    /// <summary>Alta pressione estesa: almeno 7 celle su 9 con 1020 hPa o più al mare, e vento debole nei bassi strati nella cella.</summary>
    static void MarkHighPressure(ProfileResult?[,] g, int rows, int cols)
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                var p = g[r, c]; if (p == null) continue;
                int hi = 0, n = 0;
                for (int rr = Math.Max(0, r - 1); rr <= Math.Min(rows - 1, r + 1); rr++)
                    for (int cc = Math.Max(0, c - 1); cc <= Math.Min(cols - 1, c + 1); cc++)
                    {
                        if (g[rr, cc] is not { } q || double.IsNaN(q.Pmsl)) continue;
                        n++; if (q.Pmsl >= Refractivity.HighPHpa) hi++;
                    }
                bool calm = !(p.Wind10 >= Refractivity.HighPWind10) && !(p.Wind850 >= Refractivity.HighPWind850);
                p.HighP = n >= 4 && hi >= Math.Ceiling(n * 7.0 / 9) && calm;
            }
    }

    internal static int TimeIndex(Snapshot s, DateTime utc)
    {
        int best = -1; double bd = 90.001;
        for (int i = 0; i < s.Times.Length; i++) { double d = Math.Abs((s.Times[i] - utc).TotalMinutes); if (d < bd) { bd = d; best = i; } }
        return best;
    }

    /// <summary>Indice 0–10 (scala di Hepburn) interpolato fra le quattro celle vicine; NaN fuori dalla zona o dalle ore scaricate.</summary>
    public double Value(double lat, double lon, DateTime utc) => _snap is { } s ? Value(s, lat, lon, utc) : double.NaN;

    internal static double Value(Snapshot s, double lat, double lon, DateTime utc, int freq = Main)
    {
        int t = TimeIndex(s, utc);
        if (t < 0 || s.Rows < 2 || s.Cols < 2) return double.NaN;
        double fr = (lat - s.Area.LatMin) / s.Step, fc = (lon - s.Area.LonMin) / s.Step;
        if (!(fr >= 0 && fc >= 0 && fr <= s.Rows - 1 && fc <= s.Cols - 1)) return double.NaN;
        int r0 = Math.Min(s.Rows - 2, (int)fr), c0 = Math.Min(s.Cols - 2, (int)fc);
        double tr = fr - r0, tc = fc - c0, sum = 0, wsum = 0;
        var cell = s.Bands[freq][t];
        void Add(int r, int c, double w) { double v = cell[r, c]; if (double.IsNaN(v) || w <= 0) return; sum += w * v; wsum += w; }
        Add(r0, c0, (1 - tr) * (1 - tc)); Add(r0, c0 + 1, (1 - tr) * tc); Add(r0 + 1, c0, tr * (1 - tc)); Add(r0 + 1, c0 + 1, tr * tc);
        return wsum < 0.25 ? double.NaN : sum / wsum;
    }

    /// <summary>Cella più vicina al punto a un istante della griglia; null fuori dalla zona o senza profilo.</summary>
    internal static DuctCell? Cell(Snapshot s, int t, double lat, double lon)
    {
        int r = (int)Math.Round((lat - s.Area.LatMin) / s.Step), c = (int)Math.Round((lon - s.Area.LonMin) / s.Step);
        return t < 0 || t >= s.Ducts.Length || r < 0 || c < 0 || r >= s.Rows || c >= s.Cols ? null : s.Ducts[t][r, c];
    }

    // ---- ultima griglia su disco: riaprendo il modulo non si riscarica la stessa corsa ----

    static void Save(Snapshot s, string dir)
    {
        try
        {
            Directory.CreateDirectory(dir);
            var tmp = Path.Combine(dir, FileName + ".tmp");
            using (var w = new BinaryWriter(File.Create(tmp)))
            {
                w.Write(Magic); w.Write(s.Area.LatMin); w.Write(s.Area.LatMax); w.Write(s.Area.LonMin); w.Write(s.Area.LonMax);
                w.Write(s.Step); w.Write(s.RunUtc.Ticks); w.Write(s.FetchedUtc.Ticks); w.Write(s.Source); w.Write(s.Times.Length);
                foreach (var t in s.Times) w.Write(t.Ticks);
                foreach (var b in s.Bands) foreach (var g in b) foreach (var v in g) w.Write(v);
                foreach (var g in s.Ducts) foreach (var x in g) WriteCell(w, x);
            }
            File.Move(tmp, Path.Combine(dir, FileName), true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    static void WriteCell(BinaryWriter w, DuctCell? x)
    {
        if (x == null) { w.Write((byte)255); return; }
        w.Write((byte)x.Ducts.Length); w.Write(x.Elev);
        foreach (var d in x.Ducts) { w.Write(d.Base); w.Write(d.Top); w.Write(d.Lambda); w.Write(d.Deficit); w.Write(d.Surface); w.Write(d.Weak); w.Write(d.Guess); }
    }

    static DuctCell? ReadCell(BinaryReader r)
    {
        int n = r.ReadByte();
        if (n == 255) return null;
        if (n > DuctCell.MaxDucts) throw new FormatException("griglia salvata rovinata");
        float elev = r.ReadSingle(); var l = new CellDuct[n];
        for (int i = 0; i < n; i++) l[i] = new CellDuct(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadBoolean(), r.ReadBoolean(), r.ReadBoolean());
        return new DuctCell(elev, l);
    }

    /// <summary>Griglia salvata, se è di questa zona e copre ancora quest'ora.</summary>
    public bool LoadCache(string dir, string locator, DateTime? now = null)
    {
        try
        {
            var f = Path.Combine(dir, FileName);
            if (!File.Exists(f) || new FileInfo(f).Length > 8 << 20) return false;
            using var r = new BinaryReader(File.OpenRead(f));
            if (r.ReadString() != Magic) return false;
            var box = new Box(r.ReadInt32(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
            double step = r.ReadDouble();
            if (AreaFor(locator) != box || !(step is >= 1 and <= 5)) return false;
            DateTime Utc() => new(r.ReadInt64(), DateTimeKind.Utc);
            var (rows, cols) = Dim(box, step);
            var s = new Snapshot { Area = box, Step = step, Rows = rows, Cols = cols, RunUtc = Utc(), FetchedUtc = Utc(), Source = r.ReadString() };
            int nt = r.ReadInt32();
            if (nt is < 1 or > GfsProfiles.Hours) return false;
            s.Times = Enumerable.Range(0, nt).Select(_ => Utc()).ToArray();
            s.Bands = Freqs.Select(_ => new float[nt][,]).ToArray();
            foreach (var b in s.Bands) for (int t = 0; t < nt; t++) { var g = b[t] = new float[rows, cols]; for (int i = 0; i < rows; i++) for (int c = 0; c < cols; c++) g[i, c] = r.ReadSingle(); }
            s.Ducts = new DuctCell?[nt][,];
            for (int t = 0; t < nt; t++) { var g = s.Ducts[t] = new DuctCell?[rows, cols]; for (int i = 0; i < rows; i++) for (int c = 0; c < cols; c++) g[i, c] = ReadCell(r); }
            if (TimeIndex(s, now ?? DateTime.UtcNow) < 0) return false;
            Publish(s);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or FormatException) { return false; }
    }
}
