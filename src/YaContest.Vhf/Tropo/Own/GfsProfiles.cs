// YA-CONTEST — GPL-3.0-or-later
// Scaricamento dei profili GFS ripreso da LIVETROPOVHF di IC8TEM (https://github.com/ic8tem/LIVETROPOVHF, GPL-3.0), file
// Forecast/Nomads.cs e Forecast/OwnForecast.cs (FromOpenMeteo, SstMemory) della versione 1.8.3: stessi servizi, stessi
// ritagli GRIB2, stesse pause e stesse regole quando il servizio rifiuta. Differenze: solo il GFS a 1° ogni 3 ore (la
// griglia ha quel passo), niente neve (non entra nell'indice), i valori restano in memoria invece di passare dal JSON
// (con gli stessi arrotondamenti), la prima ora è quella appena passata e non la più vicina, limite ai byte letti,
// un errore del server o di rete si riprova due volte dopo 5 s.
using System.Globalization;
using System.Text;
using System.Text.Json;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tropo;

/// <summary>Serie di un punto della griglia: V[grandezza, istante], NaN dove manca.</summary>
internal sealed class WxSeries
{
    public const int Ps = 0, T2 = 1, Rh2 = 2, W10 = 3, Blh = 4, Cape = 5, Wind850 = 6, W850 = 7, W700 = 8, Sst = 9, T80 = 10, Rh80 = 11, TL30 = 12, RhL30 = 13, TLev = 14;
    public static readonly int RhLev = TLev + Refractivity.PLevels.Length, Count = RhLev + Refractivity.PLevels.Length;
    public readonly GeoPoint At;
    public double Elev;
    public readonly double[,] V;
    public WxSeries(GeoPoint at, int times) { At = at; V = new double[Count, times]; for (int i = 0; i < Count; i++) for (int t = 0; t < times; t++) V[i, t] = double.NaN; }

    public ProfileResult? Profile(int t)
    {
        int n = Refractivity.PLevels.Length;
        var tl = new double[n]; var rl = new double[n];
        for (int j = 0; j < n; j++) { tl[j] = V[TLev + j, t]; rl[j] = V[RhLev + j, t]; }
        return Refractivity.Analyze(Elev, V[Ps, t], V[T2, t], V[Rh2, t], tl, rl, V[W10, t], V[Blh, t], V[Cape, t], At.Lat, At.Lon, new WxExtra
        {
            W850 = V[W850, t], W700 = V[W700, t], Wind850 = V[Wind850, t], Sst = V[Sst, t], T80 = V[T80, t], Rh80 = V[Rh80, t], TL30 = V[TL30, t], RhL30 = V[RhL30, t],
        });
    }
}

/// <summary>Profili di tutti i punti: istanti, serie (null dove il servizio non ha dato niente), corsa e servizio usato.</summary>
internal sealed record WxGrid(DateTime[] Times, WxSeries?[] Series, DateTime RunUtc, string Source);

internal static class GfsProfiles
{
    /// <summary>Ore di previsione scaricate (come LIVETROPOVHF).</summary>
    public const int Hours = 78;
    /// <summary>NOMADS blocca chi supera circa 120 richieste al minuto: una ogni mezzo secondo.</summary>
    const int NomadsDelayMs = 550, StepH = 3;
    const int MaxBytes = 24 << 20;
    static readonly CultureInfo Ci = CultureInfo.InvariantCulture;
    /// <summary>Pausa (sostituibile nelle prove, che non devono aspettare).</summary>
    internal static Func<int, CancellationToken, Task> Delay = Task.Delay;
    /// <summary>Tempo per una risposta intera, corpo compreso: HttpClient.Timeout si ferma alle intestazioni (più corto nelle prove).</summary>
    internal static int ReplyMs = 60000;

    public static DateTime Floor6(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour / 6 * 6, 0, 0, DateTimeKind.Utc);
    /// <summary>Corsa GFS che a quest'ora è di sicuro uscita su NOMADS (circa 5 ore dopo la sua ora).</summary>
    public static DateTime ExpectedRun(DateTime nowUtc) => Floor6(nowUtc.AddHours(-5));

    static string F(double v) => v.ToString("0.##", Ci);

    internal static string NomadsUrl(DateTime run, int fh, double top, double bottom, double left, double right, int part)
    {
        var sb = new StringBuilder("https://nomads.ncep.noaa.gov/cgi-bin/filter_gfs_1p00.pl");
        sb.Append("?dir=%2Fgfs.").Append(run.ToString("yyyyMMdd", Ci)).Append("%2F").Append(run.ToString("HH", Ci)).Append("%2Fatmos");
        sb.Append("&file=gfs.t").Append(run.ToString("HH", Ci)).Append("z.pgrb2.1p00.f").Append(fh.ToString("000", Ci));
        if (part == 2)        // superficie (sul mare = SST), 80 m e strato 30–0 hPa sopra il suolo
            sb.Append("&var_TMP=on&var_RH=on&var_SPFH=on&lev_surface=on&lev_80_m_above_ground=on&lev_30-0_mb_above_ground=on");
        else if (part == 0)   // temperatura e umidità a 2 m e ai livelli
        {
            sb.Append("&var_TMP=on&var_RH=on&lev_2_m_above_ground=on");
            foreach (var p in Refractivity.PLevels) sb.Append("&lev_").Append(p).Append("_mb=on");
        }
        else                  // suolo, vento, moto verticale
            sb.Append("&var_PRES=on&var_HGT=on&var_HPBL=on&var_CAPE=on&var_UGRD=on&var_VGRD=on&var_VVEL=on")
              .Append("&lev_surface=on&lev_10_m_above_ground=on&lev_850_mb=on&lev_700_mb=on");
        return sb.Append("&subregion=&toplat=").Append(F(top)).Append("&leftlon=").Append(F(left))
                 .Append("&rightlon=").Append(F(right)).Append("&bottomlat=").Append(F(bottom)).ToString();
    }

    static async Task<byte[]> Body(HttpResponseMessage resp, CancellationToken ct)
    {
        if (resp.Content.Headers.ContentLength > MaxBytes) throw new IOException("risposta troppo grande");
        using var src = await resp.Content.ReadAsStreamAsync(ct);
        using var ms = new MemoryStream();
        var buf = new byte[32768];
        for (int n; (n = await src.ReadAsync(buf.AsMemory(), ct)) > 0;)
        {
            if (ms.Length + n > MaxBytes) throw new IOException("risposta troppo grande");
            ms.Write(buf, 0, n);
        }
        return ms.ToArray();
    }

    /// <summary>
    /// Un ritaglio GRIB2; null se il file della corsa non c'è (ancora) o se il server dà errore tre volte. Dopo tre rifiuti,
    /// attese a vuoto o errori di rete: IOException.
    /// </summary>
    static async Task<byte[]?> GetNomads(HttpClient http, string url, Action<string>? progress, CancellationToken ct)
    {
        bool failed = false, waited = false;   // ultimo tentativo: errore del server (500, 502, 504…), pausa già fatta
        for (int attempt = 0; attempt < 3; attempt++)
        {
            if (attempt > 0 && !waited) await Delay(5000, ct);
            failed = waited = false;
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(ReplyMs);
                using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                int code = (int)resp.StatusCode;
                if (code is 429 or 403 or 503)
                {
                    progress?.Invoke($"NOMADS: risposta {code}, attendo 30 s");
                    await Delay(30000, ct); waited = true; continue;
                }
                if (code >= 500) { failed = true; continue; }
                if (!resp.IsSuccessStatusCode) return null;
                var data = await Body(resp, cts.Token);
                return data.Length > 4 && data[0] == 'G' && data[1] == 'R' && data[2] == 'I' && data[3] == 'B' ? data : null;
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested) { }   // tempo scaduto: si riprova
            catch (Exception ex) when (ex is HttpRequestException or IOException) { }   // linea caduta: si riprova
        }
        if (failed) return null;
        throw new IOException("NOMADS non risponde");
    }

    /// <summary>
    /// Profili GFS dei punti dal filtro GRIB di NOMADS (NOAA): tre ritagli della zona per ogni istante. Se la corsa
    /// <paramref name="run"/> non c'è si prova la precedente, fino a due volte; null se così si arriva a una corsa non più
    /// nuova di <paramref name="have"/> (già scaricata: niente da rifare).
    /// </summary>
    public static async Task<WxGrid?> FromNomads(HttpClient http, IReadOnlyList<GeoPoint> pts, DateTime run, DateTime have, DateTime nowUtc, Action<string>? progress, CancellationToken ct)
    {
        double top = pts.Max(p => p.Lat) + 1, bottom = pts.Min(p => p.Lat) - 1, left = pts.Min(p => p.Lon) - 1, right = pts.Max(p => p.Lon) + 1;
        var start = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour / StepH * StepH, 0, 0, DateTimeKind.Utc);   // i file ci sono solo ogni 3 ore
        string Url(int fh, int part) => NomadsUrl(run, fh, top, bottom, left, right, part);
        int Fh(DateTime t) => (int)Math.Round((t - run).TotalHours);
        byte[]? first = null;
        for (int tries = 0; tries < 3 && first == null; tries++)
        {
            if (run <= have) return null;
            first = await GetNomads(http, Url(Fh(start), 0), progress, ct);
            if (first == null) run = run.AddHours(-6);
            await Delay(NomadsDelayMs, ct);
        }
        if (first == null) throw new IOException("NOMADS: nessuna corsa GFS recente disponibile");

        int n = Hours / StepH, got = 0;
        var times = Enumerable.Range(0, n).Select(k => start.AddHours(k * StepH)).ToArray();
        var series = pts.Select(p => new WxSeries(p, n) { Elev = double.NaN }).ToArray();
        for (int k = 0; k < n; k++)
        {
            int fh = Fh(times[k]);
            var up = k == 0 ? first : await GetNomads(http, Url(fh, 0), progress, ct);
            if (k > 0) await Delay(NomadsDelayMs, ct);
            var lo = await GetNomads(http, Url(fh, 1), progress, ct);
            await Delay(NomadsDelayMs, ct);
            byte[]? ground = null;
            try { ground = await GetNomads(http, Url(fh, 2), progress, ct); }
            catch (IOException) { }                                   // facoltativo: senza, sul mare mancano i livelli bassi
            if (k + 1 < n) await Delay(NomadsDelayMs, ct);
            if (up != null && lo != null) { Fill(series, k, Grib2.Read(up), Grib2.Read(lo), ground == null ? new() : Grib2.Read(ground)); got++; }
            if (k + 1 - got > n - n / 2) break;                       // troppi buchi: inutile insistere
            progress?.Invoke($"Previsione propria: scarico il GFS da NOMADS, {k + 1} di {n} (corsa delle {run:HH} UTC)");
        }
        if (got < n / 2) throw new IOException("NOMADS: corsa GFS incompleta");
        foreach (var s in series) s.Elev = double.IsNaN(s.Elev) ? 0 : Math.Round(s.Elev, 1, MidpointRounding.AwayFromZero);
        return new WxGrid(times, series, run, "NOMADS");
    }

    /// <summary>Un istante: dai campi GRIB2 alle grandezze dei punti (nodo più vicino), nelle unità dell'analisi.</summary>
    internal static void Fill(IEnumerable<WxSeries> series, int k, List<Grib2Field> up, List<Grib2Field> lo, List<Grib2Field> ground)
    {
        static Grib2Field? Find(List<Grib2Field> fs, int cat, int num, int lt, double lv) =>
            fs.FirstOrDefault(x => x.Discipline == 0 && x.Category == cat && x.Number == num && x.LevelType == lt && (lt == 1 || Math.Abs(x.LevelValue - lv) < 0.5));
        Grib2Field? fPs = Find(lo, 3, 0, 1, 0), fHg = Find(lo, 3, 5, 1, 0), fT2 = Find(up, 0, 0, 103, 2), fRh2 = Find(up, 1, 1, 103, 2), fU = Find(lo, 2, 2, 103, 10), fV = Find(lo, 2, 3, 103, 10),
            fBlh = Find(lo, 3, 196, 1, 0), fCape = Find(lo, 7, 6, 1, 0), fSst = Find(ground, 0, 0, 1, 0), fT80 = Find(ground, 0, 0, 103, 80), fQ80 = Find(ground, 1, 0, 103, 80),
            fTl = Find(ground, 0, 0, 108, 3000), fRl = Find(ground, 1, 1, 108, 3000), fU85 = Find(lo, 2, 2, 100, 85000), fV85 = Find(lo, 2, 3, 100, 85000), fW85 = Find(lo, 2, 8, 100, 85000), fW70 = Find(lo, 2, 8, 100, 70000);
        var fT = Refractivity.PLevels.Select(p => Find(up, 0, 0, 100, p * 100)).ToArray();
        var fR = Refractivity.PLevels.Select(p => Find(up, 1, 1, 100, p * 100)).ToArray();
        int i850 = Array.IndexOf(Refractivity.PLevels, 850), i700 = Array.IndexOf(Refractivity.PLevels, 700);
        foreach (var s in series)
        {
            double A(Grib2Field? f) => f?.At(s.At.Lat, s.At.Lon) ?? double.NaN;
            void Set(int v, double x) => s.V[v, k] = double.IsNaN(x) || double.IsInfinity(x) ? double.NaN : Math.Round(x, 3, MidpointRounding.AwayFromZero);
            double ps = A(fPs), hg = A(fHg);
            if (!double.IsNaN(hg) && double.IsNaN(s.Elev)) s.Elev = hg;
            Set(WxSeries.Ps, ps / 100); Set(WxSeries.T2, A(fT2) - 273.15); Set(WxSeries.Rh2, A(fRh2));
            double u = A(fU), v10 = A(fV), u85 = A(fU85), v85 = A(fV85);
            Set(WxSeries.W10, Math.Sqrt(u * u + v10 * v10)); Set(WxSeries.Wind850, Math.Sqrt(u85 * u85 + v85 * v85));
            Set(WxSeries.Blh, A(fBlh)); Set(WxSeries.Cape, A(fCape)); Set(WxSeries.Sst, A(fSst) - 273.15);
            double t80 = A(fT80) - 273.15, q80 = A(fQ80);
            if (!double.IsNaN(t80) && !double.IsNaN(q80) && !double.IsNaN(ps))
            {
                double p80 = ps / 100 * Math.Exp(-80 / 8000.0), e = q80 * p80 / (0.622 + 0.378 * q80);
                Set(WxSeries.T80, t80); Set(WxSeries.Rh80, Math.Min(100, 100 * e / Refractivity.Es(t80)));
            }
            Set(WxSeries.TL30, A(fTl) - 273.15); Set(WxSeries.RhL30, A(fRl));
            for (int j = 0; j < fT.Length; j++) { Set(WxSeries.TLev + j, A(fT[j]) - 273.15); Set(WxSeries.RhLev + j, A(fR[j])); }
            // ω (Pa/s, positivo verso il basso) → w (m/s, positivo verso l'alto): w = −ω·R·T/(p·g)
            Set(WxSeries.W850, -A(fW85) * 287.05 * (s.V[WxSeries.TLev + i850, k] + 273.15) / (85000 * 9.80665));
            Set(WxSeries.W700, -A(fW70) * 287.05 * (s.V[WxSeries.TLev + i700, k] + 273.15) / (70000 * 9.80665));
        }
    }

    // ---- Open-Meteo: solo se NOMADS non risponde ----

    static readonly (string Name, int Var)[] OmVars = new[]
    {
        ("surface_pressure", WxSeries.Ps), ("temperature_2m", WxSeries.T2), ("relative_humidity_2m", WxSeries.Rh2), ("wind_speed_10m", WxSeries.W10), ("boundary_layer_height", WxSeries.Blh), ("cape", WxSeries.Cape),
        ("wind_speed_850hPa", WxSeries.Wind850), ("vertical_velocity_850hPa", WxSeries.W850), ("vertical_velocity_700hPa", WxSeries.W700), ("surface_temperature", WxSeries.Sst),
    }.Concat(Refractivity.PLevels.SelectMany((p, j) => new[] { ($"temperature_{p}hPa", WxSeries.TLev + j), ($"relative_humidity_{p}hPa", WxSeries.RhLev + j) })).ToArray();

    static string Coords(IEnumerable<double> v) => string.Join(",", v.Select(x => x.ToString("0.###", Ci)));
    static DateTime Time(JsonElement e) => DateTime.SpecifyKind(DateTime.Parse(e.GetString() ?? "", Ci), DateTimeKind.Utc);
    static double Num(JsonElement e) => e.ValueKind == JsonValueKind.Number ? e.GetDouble() : double.NaN;
    static List<JsonElement> Items(JsonElement root) => root.ValueKind == JsonValueKind.Array ? root.EnumerateArray().ToList() : new() { root };

    /// <summary>Lo stesso GFS da Open-Meteo, a lotti di 60 punti con 20 s di pausa (limiti del servizio gratuito).</summary>
    public static async Task<WxGrid> FromOpenMeteo(HttpClient http, IReadOnlyList<GeoPoint> pts, DateTime run, Action<string>? progress, CancellationToken ct)
    {
        const int batch = 60;
        var vars = OmVars.Select(v => v.Name).ToList();
        var series = new WxSeries?[pts.Count];
        DateTime[]? times = null;
        for (int i = 0; i < pts.Count; i += batch)
        {
            var part = pts.Skip(i).Take(batch).ToList();
            byte[]? json = null;
            for (int attempt = 0, dropped = 0; attempt < 3 && json == null; attempt++)
            {
                var url = $"https://api.open-meteo.com/v1/forecast?latitude={Coords(part.Select(p => p.Lat))}&longitude={Coords(part.Select(p => p.Lon))}&hourly={string.Join(",", vars)}&models=gfs_seamless&forecast_hours={Hours}&wind_speed_unit=ms&timezone=GMT";
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(ReplyMs);
                using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cts.Token);
                if ((int)resp.StatusCode == 429)
                {
                    var why = Encoding.UTF8.GetString(await Body(resp, cts.Token)).ToLowerInvariant();
                    if (why.Contains("hour")) throw new IOException("limite orario di Open-Meteo raggiunto");
                    if (why.Contains("daily") || why.Contains("day")) throw new IOException("limite giornaliero di Open-Meteo raggiunto");
                    progress?.Invoke("Open-Meteo: limite al minuto, attendo 60 s");
                    await Delay(60000, ct); continue;
                }
                if ((int)resp.StatusCode == 400 && dropped < 8)
                {
                    // il modello non ha una delle variabili: si toglie quella rifiutata e si riprova
                    var why = Encoding.UTF8.GetString(await Body(resp, cts.Token));
                    var bad = vars.FirstOrDefault(v => why.Contains(v)) ?? throw new IOException("Open-Meteo ha rifiutato la richiesta");
                    vars.Remove(bad); dropped++; attempt--; continue;
                }
                resp.EnsureSuccessStatusCode();
                json = await Body(resp, cts.Token);
            }
            if (json == null) throw new IOException("Open-Meteo continua a rifiutare per il limite al minuto");
            using (var doc = JsonDocument.Parse(json))
            {
                var items = Items(doc.RootElement);
                for (int k = 0; k < items.Count && k < part.Count; k++)
                {
                    var h = items[k].GetProperty("hourly");
                    times ??= h.GetProperty("time").EnumerateArray().Take(Hours).Select(Time).ToArray();
                    var s = series[i + k] = new WxSeries(part[k], times.Length) { Elev = items[k].TryGetProperty("elevation", out var ev) && ev.ValueKind == JsonValueKind.Number ? ev.GetDouble() : 0 };
                    foreach (var (name, v) in OmVars)
                        if (h.TryGetProperty(name, out var a) && a.ValueKind == JsonValueKind.Array)
                            for (int t = 0; t < times.Length && t < a.GetArrayLength(); t++) s.V[v, t] = Num(a[t]);
                }
            }
            progress?.Invoke($"Previsione propria: scarico il GFS da Open-Meteo, {Math.Min(pts.Count, i + batch)} punti di {pts.Count}");
            if (i + batch < pts.Count) await Delay(20000, ct);
        }
        return new WxGrid(times ?? Array.Empty<DateTime>(), series, run, "Open-Meteo");
    }

    /// <summary>
    /// Memoria della temperatura del mare: il calo fra il massimo delle 72 ore prima e adesso (Open-Meteo, una sola
    /// variabile, solo i punti di mare, lotti di 80). I modelli tengono la SST quasi ferma durante la previsione.
    /// </summary>
    public static async Task SstMemory(HttpClient http, IReadOnlyList<(GeoPoint At, int Key)> sea, IDictionary<int, double> drop, DateTime nowUtc, CancellationToken ct)
    {
        for (int i = 0; i < sea.Count; i += 80)
        {
            var part = sea.Skip(i).Take(80).ToList();
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={Coords(part.Select(p => p.At.Lat))}&longitude={Coords(part.Select(p => p.At.Lon))}&hourly=surface_temperature&past_days=3&forecast_days=1&timezone=GMT";
            using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            if (!resp.IsSuccessStatusCode) return;
            using var d = JsonDocument.Parse(await Body(resp, ct));
            var arr = Items(d.RootElement);
            for (int k = 0; k < arr.Count && k < part.Count; k++)
            {
                if (!arr[k].TryGetProperty("hourly", out var h) || !h.TryGetProperty("time", out var tj) || !h.TryGetProperty("surface_temperature", out var vj)) continue;
                double cur = double.NaN, mx = double.NaN;
                for (int j = 0; j < tj.GetArrayLength() && j < vj.GetArrayLength(); j++)
                {
                    var t = Time(tj[j]); var v = Num(vj[j]);
                    if (double.IsNaN(v) || t > nowUtc) continue;
                    if ((nowUtc - t).TotalHours <= 72) mx = double.IsNaN(mx) ? v : Math.Max(mx, v);
                    cur = v;
                }
                if (!double.IsNaN(cur) && !double.IsNaN(mx)) drop[part[k].Key] = mx - cur;
            }
        }
    }
}
