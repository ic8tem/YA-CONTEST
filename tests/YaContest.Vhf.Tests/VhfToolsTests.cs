using System.Net;
using Xunit;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Vhf;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tools;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tests;

public class BeamLobeTests
{
    [Fact]
    public void Differenza_di_azimut_e_lobo()
    {
        Assert.Equal(20, BeamLobe.AngleDiff(350, 10), 6);
        Assert.Equal(180, BeamLobe.AngleDiff(0, 180), 6);
        Assert.True(BeamLobe.InLobe(5, 355, 30));
        Assert.True(BeamLobe.InLobe(15, 0, 30));      // bordo del lobo compreso
        Assert.False(BeamLobe.InLobe(16, 0, 30));
        Assert.Equal(30, BeamLobe.Beamwidth(new Dictionary<string, double>(), "2"));
        Assert.Equal(25, BeamLobe.Beamwidth(new Dictionary<string, double> { ["2"] = 25 }, "2"));
    }

    [Fact]
    public void Stazioni_nel_fascio_con_punti_e_quadrati_nuovi()
    {
        // da JN70 (Napoli) verso nord-est: Croazia/Serbia dentro un lobo di 40° a 40°; Spagna e Sardegna fuori
        var c = new[]
        {
            new BeamCandidate("9A1AA", "JN95AA", BeamSource.Kst),
            new BeamCandidate("YU1AA", "KN04FS", BeamSource.Database),
            new BeamCandidate("YU1AA", "KN04FS", BeamSource.Cluster),   // stessa stazione: vince il cluster sulla banca dati
            new BeamCandidate("EA3XX", "JN11AA", BeamSource.Kst),
            new BeamCandidate("IS0XX", "JM49AA", BeamSource.Database),
            new BeamCandidate("BAD", "XX99", BeamSource.Database),
        };
        var worked = new Dictionary<string, string[]> { ["9A1AA"] = new[] { "2" } };
        var rows = BeamLobe.Filter("JN70FQ", 40, 40, c, call => worked.TryGetValue(call, out var b) ? b : Array.Empty<string>(), "2",
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "JN95" });
        Assert.Equal(new[] { "9A1AA", "YU1AA" }, rows.Select(r => r.Call).OrderBy(x => x));
        var yu = rows.Single(r => r.Call == "YU1AA");
        Assert.Equal(BeamSource.Cluster, yu.Source);
        Assert.True(yu.NewSquare); Assert.False(yu.WorkedHere); Assert.Equal(yu.Km, yu.Points);
        var a9 = rows.Single(r => r.Call == "9A1AA");
        Assert.True(a9.WorkedHere); Assert.Equal(0, a9.Points); Assert.False(a9.NewSquare);
        Assert.Equal("YU1AA", BeamLobe.Sort(rows, byPoints: true)[0].Call);
        Assert.Equal(rows.OrderBy(r => r.Km).First().Call, BeamLobe.Sort(rows, byPoints: false)[0].Call);
        Assert.Equal(new[] { "KN04" }, BeamLobe.NewSquares(rows));
    }
}

public class TropoOutlookTests
{
    static readonly GeoPoint Napoli = Geo.FromLocator("JN70FQ");

    [Fact]
    public void Azimut_delle_direzioni_dalla_stazione()
    {
        var dirs = TropoOutlook.Directions((_, _, _) => 0, Napoli, new[] { new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc) });
        double Az(string p) => dirs.Single(d => d.Target.Prefix == p).AzDeg;
        Assert.InRange(Az("9A"), 5, 25);       // Croazia: quasi a nord
        Assert.InRange(Az("YU"), 35, 60);      // Serbia: nord-est
        Assert.InRange(Az("F"), 295, 320);     // Francia: nord-ovest
        Assert.InRange(Az("EA"), 270, 290);    // Spagna: ovest
        Assert.InRange(Az("SV"), 95, 125);     // Grecia: est-sud-est
        Assert.All(dirs, d => Assert.InRange(d.Km, 80, TropoOutlook.MaxKm));
        Assert.True(dirs.SequenceEqual(dirs.OrderBy(d => d.AzDeg)));
    }

    [Fact]
    public void Indice_lungo_il_percorso_e_raggiunta()
    {
        var t = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);
        // indice 6 fino a 200 km dalla stazione, poi 0: la media resta ≥ 3 fino a 400 km
        double V(double la, double lo) => Geo.Km(Napoli, new GeoPoint(la, lo)) <= 200.5 ? 6 : 0;
        var c = TropoOutlook.Along(V, Napoli, 0, 600, t, 50);
        Assert.Equal(12, c.Samples);
        Assert.Equal(400, c.ReachKm, 6);
        Assert.Equal(6, c.Max);
        Assert.Equal(2, c.Mean, 6);
        var none = TropoOutlook.Along((_, _) => double.NaN, Napoli, 0, 600, t);
        Assert.False(none.HasData); Assert.Equal(0, none.ReachKm);
    }

    [Fact]
    public void Bande_consigliate_e_migliore_apertura()
    {
        Assert.Empty(TropoOutlook.Bands(1));
        Assert.Equal(new[] { "2" }, TropoOutlook.Bands(3));
        Assert.Equal(new[] { "2", "70cm", "23cm" }, TropoOutlook.Bands(7));
        Assert.Equal(new[] { "2", "70cm" }, TropoOutlook.Bands(9, new[] { "2", "70cm" }));
        var steps = TropoOutlook.Steps(new DateTime(2026, 12, 21, 13, 40, 0, DateTimeKind.Utc));
        Assert.Equal(13, steps.Count);
        Assert.Equal(new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc), steps[0]);
        Assert.Equal(steps[0].AddHours(72), steps[^1]);
        // apertura verso est dopo 24 ore
        var dirs = TropoOutlook.Directions((la, lo, t) => lo > 18 && t >= steps[4] ? 7 : 1, Napoli, steps);
        var best = TropoOutlook.Best(dirs);
        Assert.NotNull(best);
        Assert.True(best!.Value.Dir.Target.Lon > 18);
        Assert.Equal(steps[4], best.Value.Cell.ValidUtc);
        Assert.Null(TropoOutlook.Best(TropoOutlook.Directions((_, _, _) => 1, Napoli, steps)));
    }
}

public class TropoIndexTests
{
    // immagine sintetica nello stile di Hepburn: fondo (20,20,20), cornice bianca sottile, una zona gialla (indice 5)
    static (int w, int h, int stride, byte[] px, bool rgba) Image(int x0 = 20, int y0 = 15, int x1 = 180, int y1 = 135)
    {
        int w = 200, h = 150, stride = w * 4;
        var px = new byte[stride * h];
        void Set(int x, int y, byte r, byte g, byte b) { int o = y * stride + x * 4; px[o] = r; px[o + 1] = g; px[o + 2] = b; px[o + 3] = 255; }
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) Set(x, y, 20, 20, 20);
        for (int x = x0; x <= x1; x++) { Set(x, y0, 255, 255, 255); Set(x, y1, 255, 255, 255); }
        for (int y = y0; y <= y1; y++) { Set(x0, y, 255, 255, 255); Set(x1, y, 255, 255, 255); }
        // metà destra (est) gialla
        for (int y = y0 + 1; y < y1; y++) for (int x = (x0 + x1) / 2; x < x1; x++) Set(x, y, 0xE6, 0xDC, 0x32);
        return (w, h, stride, px, true);
    }

    [Fact]
    public void Cornice_e_valori_letti_dai_colori()
    {
        var img = Image();
        var f = TropoSources.FindFrame(img);
        Assert.NotNull(f);
        Assert.Equal(new TropoSources.Frame(20, 15, 180, 135), f!.Value);
        var idx = new TropoIndex();
        var reg = TropoSources.Regions.Single(r => r.Key == "hep_eur");   // −10…40 E, 27…56 N
        var run = new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc);
        var r = idx.Build(reg, "hepburn", img, 24, run, "x", out var why);
        Assert.NotNull(r);
        Assert.Equal(run.AddHours(24), r!.ValidUtc);
        Assert.Equal(5, r.Sample(42, 30), 6);         // est: giallo = 5
        Assert.Equal(0, r.Sample(42, 0), 6);          // ovest: fondo = atmosfera normale
        Assert.True(double.IsNaN(r.Sample(60, 0)));   // fuori dalla regione: nessun dato
        idx.SetRasters(new[] { r });
        Assert.Equal(5, idx.Value("hepburn", 42, 30, run.AddHours(25)), 6);
        Assert.Equal(5, idx.Value("media", 42, 30, run.AddHours(25)), 6);   // F5LEN assente: vale Hepburn
        Assert.True(double.IsNaN(idx.Value("hepburn", 42, 30, run.AddHours(40))));   // nessuna mappa entro 6 ore
    }

    [Fact]
    public async Task Mappe_lette_da_LIVETROPOVHF_e_dalla_cartella_del_modulo()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-tropo-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var old = TropoIndex.Decoder;
        try
        {
            TropoIndex.Decoder = _ => Image();   // niente PNG veri nelle prove
            // LIVETROPOVHF: Dati/tropo_{regione}_{ore}.png, corsa stimata dall'ora del file. +48: la +24 dopo le 15 UTC è già passata, e si scarta
            File.WriteAllBytes(Path.Combine(dir, "tropo_hep_eur_048.png"), new byte[] { 1 });
            File.WriteAllBytes(Path.Combine(dir, "tropo_hep_nwe_048.png"), new byte[] { 1 });   // regione spenta: ignorata
            var idx = new TropoIndex();
            var made = DateTime.UtcNow.AddHours(-9);
            using var http = new HttpClient(new FakeHead(1, made));
            Assert.Equal((true, false), await idx.LoadLiveTropoAsync(dir, 72, http, CancellationToken.None));   // manca F5LEN
            var r = Assert.Single(idx.Rasters);
            Assert.Equal(TropoSources.EstimateRun("hepburn", made), r.RunUtc);
            Assert.Equal("hep_eur", r.Region);
            Assert.Equal(r.RunUtc.AddHours(48), r.ValidUtc);
            Assert.Equal(5, idx.Value("hepburn", 42, 30, r.ValidUtc), 6);
            // indice del modulo: valido 6 ore
            var entries = new[] { new TropoCacheEntry { Region = "hep_eur", Fonte = "hepburn", Hours = 48, File = "tropo_hep_eur_048.png", RunUtc = r.RunUtc, FetchedUtc = DateTime.UtcNow.AddHours(-1) } };
            File.WriteAllText(Path.Combine(dir, "tropo_indice.json"), System.Text.Json.JsonSerializer.Serialize(entries));
            var idx2 = new TropoIndex();
            Assert.True(idx2.LoadCache(dir));
            Assert.Single(idx2.Rasters);
            entries[0].FetchedUtc = DateTime.UtcNow.AddHours(-7);
            File.WriteAllText(Path.Combine(dir, "tropo_indice.json"), System.Text.Json.JsonSerializer.Serialize(entries));
            Assert.False(new TropoIndex().LoadCache(dir));   // vecchie: si riscaricano
        }
        finally { TropoIndex.Decoder = old; try { Directory.Delete(dir, true); } catch { } }
    }

    /// <summary>Sito che risponde solo con l'intestazione: lunghezza e ora di produzione dell'immagine.</summary>
    sealed class FakeHead(long length, DateTime made) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Assert.Equal(HttpMethod.Head, request.Method);
            var c = new ByteArrayContent(Array.Empty<byte>()); c.Headers.ContentLength = length; c.Headers.LastModified = made;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = c });
        }
    }

    /// <summary>Hepburn finto: la pagina e due mappe; prima di dare la seconda chiama BeforeSecond.</summary>
    sealed class FakeMaps(string html) : HttpMessageHandler
    {
        public Action? BeforeSecond;
        public Func<string, HttpStatusCode?> Fail = _ => null;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var u = request.RequestUri!.ToString();
            if (u.EndsWith(".html")) return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html) });
            if (u.Contains("eur030")) BeforeSecond?.Invoke();
            ct.ThrowIfCancellationRequested();
            if (Fail(u) is { } bad) return Task.FromResult(new HttpResponseMessage(bad));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(new byte[] { 2 }) });
        }
    }

    [Fact]
    public async Task Scaricamento_interrotto_lascia_intatte_le_mappe_salvate()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-tropo-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var old = TropoIndex.Decoder;
        try
        {
            TropoIndex.Decoder = _ => Image();
            DateTime run = DateTime.UtcNow.Date.AddHours(12), oldRun = run.AddDays(-1);
            var png = Path.Combine(dir, "tropo_hep_eur_024.png");
            File.WriteAllBytes(png, new byte[] { 1 });
            var entries = new[] { new TropoCacheEntry { Region = "hep_eur", Fonte = "hepburn", Hours = 24, File = "tropo_hep_eur_024.png", RunUtc = oldRun, FetchedUtc = DateTime.UtcNow.AddHours(-3) } };
            File.WriteAllText(Path.Combine(dir, "tropo_indice.json"), System.Text.Json.JsonSerializer.Serialize(entries));
            var fake = new FakeMaps($"<img src=\"tr_map/fcst/eur024.png?v{run:yyyyMMdd}\"><img src=\"tr_map/fcst/eur030.png?v{run:yyyyMMdd}\">");
            using var http = new HttpClient(fake);
            TropoIndex Idx() => new() { RegionEnabled = r => r.Key == "hep_eur" };

            using var cts = new CancellationTokenSource();
            fake.BeforeSecond = cts.Cancel;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Idx().UpdateAsync(http, dir, 72, cts.Token));
            Assert.Equal(new byte[] { 1 }, File.ReadAllBytes(png));
            var kept = Idx();
            Assert.True(kept.LoadCache(dir));
            Assert.Equal(oldRun, Assert.Single(kept.Rasters).RunUtc);

            fake.BeforeSecond = null;
            await Idx().UpdateAsync(http, dir, 72, CancellationToken.None);
            Assert.False(File.Exists(png));   // non serve più
            Assert.Equal(new byte[] { 2 }, File.ReadAllBytes(Path.Combine(dir, $"tropo_hep_eur_{run:yyyyMMddHH}_024.png")));
            var done = Idx();
            Assert.True(done.LoadCache(dir));
            Assert.Equal(2, done.Rasters.Count);
            Assert.All(done.Rasters, r => Assert.Equal(run, r.RunUtc));
        }
        finally { TropoIndex.Decoder = old; try { Directory.Delete(dir, true); } catch { } }
    }

    [Fact]
    public async Task Scaricamento_a_meta_tiene_le_mappe_buone()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-tropo-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        var old = TropoIndex.Decoder;
        try
        {
            TropoIndex.Decoder = _ => Image();
            DateTime now = DateTime.UtcNow, run = now.Date.AddHours(12), oldRun = run.AddDays(-1);
            string Page(DateTime r, params int[] h) => string.Concat(h.Select(x => $"<img src=\"tr_map/fcst/eur{x:000}.png?v{r:yyyyMMdd}\">"));
            TropoIndex Idx() => new() { RegionEnabled = r => r.Key == "hep_eur" };
            List<string> Have(TropoIndex x) => x.Rasters.Select(r => $"{(r.RunUtc == run ? "nuova" : "prima")} +{(r.ValidUtc - run).TotalHours:0}").OrderBy(x => x).ToList();
            var idx = Idx();
            using (var h0 = new HttpClient(new FakeMaps(Page(oldRun, 48, 54, 60)))) await idx.UpdateAsync(h0, dir, 72, CancellationToken.None);
            Assert.Equal(new[] { "prima +24", "prima +30", "prima +36" }, Have(idx));

            // arriva solo la prima delle tre: le altre due restano quelle di prima, in memoria e sul disco
            var fake = new FakeMaps(Page(run, 24, 30, 36)) { Fail = u => u.Contains("eur024") ? null : HttpStatusCode.ServiceUnavailable };
            using var http = new HttpClient(fake);
            await idx.UpdateAsync(http, dir, 72, CancellationToken.None);
            Assert.Equal(new[] { "nuova +24", "prima +30", "prima +36" }, Have(idx));
            Assert.InRange((now - idx.LastUpdateUtc).TotalHours, 4.9, 5.1);   // si riprova fra un'ora, non fra sei
            var disk = Idx(); Assert.True(disk.LoadCache(dir)); Assert.Equal(Have(idx), Have(disk));
            // programma appena aperto, niente in memoria: le mappe di prima si riprendono dal disco
            var fresh = Idx(); await fresh.UpdateAsync(http, dir, 72, CancellationToken.None); Assert.Equal(Have(idx), Have(fresh));
            // non arriva niente: resta tutto com'era
            fake.Fail = _ => HttpStatusCode.ServiceUnavailable;
            await idx.UpdateAsync(http, dir, 72, CancellationToken.None);
            Assert.Equal(new[] { "nuova +24", "prima +30", "prima +36" }, Have(idx));
            var empty = Idx(); await empty.UpdateAsync(http, dir, 72, CancellationToken.None); Assert.Equal(Have(idx), Have(empty));
            // una mappa che il sito non ha (404): si tiene quella di prima, ma non si torna a chiederla ogni ora
            fake.Fail = u => u.Contains("eur036") ? HttpStatusCode.NotFound : null;
            await idx.UpdateAsync(http, dir, 72, CancellationToken.None);
            Assert.Equal(new[] { "nuova +24", "nuova +30", "prima +36" }, Have(idx));
            Assert.InRange((DateTime.UtcNow - idx.LastUpdateUtc).TotalHours, 0, 0.1);
            // completo: solo quelle nuove, e sul disco non avanza niente
            fake.Fail = _ => null;
            await idx.UpdateAsync(http, dir, 72, CancellationToken.None);
            Assert.Equal(new[] { "nuova +24", "nuova +30", "nuova +36" }, Have(idx));
            Assert.Equal(3, Directory.GetFiles(dir, "*.png").Length); Assert.Empty(Directory.GetFiles(dir, "*.tmp"));
        }
        finally { TropoIndex.Decoder = old; try { Directory.Delete(dir, true); } catch { } }
    }

    [Theory]
    [InlineData("media", "hepburn", false)]
    [InlineData("f5len", "media", false)]
    [InlineData("propria", "propria", false)]
    [InlineData("media", "propria", true)]
    [InlineData("propria", "f5len", true)]
    public void Lo_scaricamento_si_interrompe_solo_se_cambiano_i_dati(string a, string b, bool other) => Assert.Equal(other, VhfTools.OtherData(a, b));

    [Fact]
    public void Colori_della_taratura_di_LIVETROPOVHF()
    {
        var cals = TropoCalibration.Defaults();
        var hep = cals.Single(c => c.Fonte == "hepburn"); var f5 = cals.Single(c => c.Fonte == "f5len");
        Assert.Equal(8, hep.ColorToValue(0xFA, 0x3C, 0x3C));
        Assert.Equal(3, hep.ColorToValue(0x02, 0xD0, 0xA1));
        Assert.True(double.IsNaN(hep.ColorToValue(20, 20, 20)));
        Assert.Equal(3.5, f5.ColorToValue(0x00, 0xDC, 0x00));
    }

    [Fact]
    public void Ore_dai_nomi_dei_file()
    {
        Assert.Equal(6, TropoSources.HoursFromName("f5len", "https://tropo.f5len.org/wp-content/tools/Tropo/maps/atleakp406.png"));
        Assert.Equal(6, TropoSources.HoursFromName("f5len", TropoSources.F5Url("atleakp4", 6), "atleakp4"));
        Assert.Equal(144, TropoSources.HoursFromName("hepburn", "https://www.dxinfocentre.com/tr_map/fcst/eur144.png?v20261220"));
        Assert.Equal(TropoSources.F5Maps + "03.png", TropoSources.F5Url("", 3));
    }

    sealed class Fake(string html) : HttpMessageHandler
    {
        public readonly List<string> Asked = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Asked.Add(request.RequestUri!.ToString());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(html) });
        }
    }

    [Fact]
    public async Task Elenco_delle_immagini_dalla_pagina_di_Hepburn_registrata()
    {
        // estratto della pagina tropo_eur.html (struttura delle immagini di previsione)
        const string html = """
            <img src="tr_map/fcst/eur006.png?v20261220" name="fcst"><a onmouseover="document.fcst.src='tr_map/fcst/eur012.png?v20261220'">
            <a onmouseover="document.fcst.src='tr_map/fcst/eur144.png?v20261220'"> <img src="tr_map/fcst/nwe006.png?v20261220">
            """;
        var fake = new Fake(html);
        using var http = new HttpClient(fake);
        var reg = TropoSources.Regions.Single(r => r.Key == "hep_eur");
        var list = await TropoSources.ListImages(http, reg);
        Assert.Equal(new[] { 6, 12, 144 }, list.Select(x => x.Hours));
        Assert.Equal("https://www.dxinfocentre.com/tr_map/fcst/eur006.png?v20261220", list[0].Url);
        Assert.Equal(new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc), list[0].RunUtc);
        Assert.Equal(new[] { "https://www.dxinfocentre.com/tropo_eur.html" }, fake.Asked);
        // F5LEN: nomi fissi, nessuna richiesta
        var f5 = await TropoSources.ListImages(http, TropoSources.Regions.Single(r => r.Key == "f5_eu"));
        Assert.Equal(TropoSources.F5Hours.Length, f5.Count);
        Assert.Single(fake.Asked);
    }

    [Fact]
    public void Corsa_stimata_dall_ora_di_produzione()
    {
        Assert.Equal(new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc), TropoSources.EstimateRun("hepburn", new DateTime(2026, 12, 20, 18, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(new DateTime(2026, 12, 19, 12, 0, 0, DateTimeKind.Utc), TropoSources.EstimateRun("hepburn", new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc)));
        Assert.Equal(new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc), TropoSources.EstimateRun("f5len", new DateTime(2026, 12, 20, 7, 39, 0, DateTimeKind.Utc)));
    }
}

public class MoonTests
{
    [Fact]
    public void Posizione_della_Luna_esempio_di_Meeus()
    {
        // Meeus, Astronomical Algorithms, esempio 47.a: 12/4/1992 0h TD → RA 134,688°, Dec +13,768° (bassa precisione: ±0,3°)
        var (ra, dec, par) = Moon.Equatorial(new DateTime(1992, 4, 11, 23, 59, 1, DateTimeKind.Utc));
        Assert.InRange(ra, 134.688 - 0.3, 134.688 + 0.3);
        Assert.InRange(dec, 13.768 - 0.3, 13.768 + 0.3);
        Assert.InRange(par, 0.98, 1.0);   // distanza 368 410 km → parallasse 0,992°
    }

    [Fact]
    public void Coordinate_orizzontali_esempio_di_Meeus()
    {
        // Meeus, esempio 13.b: Venere da Washington (38°55'17"N, 77°03'56"W) il 10/4/1987 alle 19:21 UT
        // → altezza 15,1249°, azimut 68,0337° da sud = 248,0337° da nord
        var (az, el) = Moon.Horizontal(347.3193, -6.7198, 38.92139, -77.06556, new DateTime(1987, 4, 10, 19, 21, 0, DateTimeKind.Utc));
        Assert.Equal(15.1249, el, 1);
        Assert.Equal(248.0337, az, 1);
    }

    [Fact]
    public void Finestre_EME_comuni()
    {
        var a = Geo.FromLocator("JN70FQ"); var b = Geo.FromLocator("FN42AA");   // Italia – costa est USA
        var t = new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc);
        var w = Moon.Windows(a.Lat, a.Lon, b.Lat, b.Lon, t, 48, 5);
        Assert.NotEmpty(w);
        foreach (var x in w)
        {
            var mid = x.StartUtc + TimeSpan.FromTicks(x.Length.Ticks / 2);
            Assert.True(Moon.Common(a.Lat, a.Lon, b.Lat, b.Lon, mid, 5));
            Assert.True(x.Length < TimeSpan.FromHours(13));
        }
        // stessa stazione: la finestra è il tempo con la Luna oltre 5°, circa metà della giornata
        var self = Moon.Windows(a.Lat, a.Lon, a.Lat, a.Lon, t, 24, 5);
        Assert.InRange(self.Sum(x => x.Length.TotalHours), 8, 16);
    }
}

public class MeteorTests
{
    [Fact]
    public void Massimi_dalla_longitudine_solare()
    {
        // equinozio di marzo 2026: 20/3 alle 14:46 UTC
        Assert.True(BeamLobe.AngleDiff(MeteorCalendar.SolarLongitude(new DateTime(2026, 3, 20, 14, 46, 0, DateTimeKind.Utc)), 0) < 0.05);
        var per = MeteorCalendar.Showers.Single(s => s.Code == "PER").PeakUtc(2026);
        Assert.Equal(8, per.Month); Assert.InRange(per.Day, 12, 13);
        var gem = MeteorCalendar.Showers.Single(s => s.Code == "GEM").PeakUtc(2026);
        Assert.Equal(12, gem.Month); Assert.InRange(gem.Day, 13, 14);
        var qua = MeteorCalendar.Showers.Single(s => s.Code == "QUA").PeakUtc(2027);
        Assert.Equal(2027, qua.Year); Assert.Equal(1, qua.Month); Assert.InRange(qua.Day, 3, 4);
        Assert.Equal(140.0, MeteorCalendar.SolarLongitude(per), 2);
    }

    [Fact]
    public void Tabella_e_prossimi_sciami()
    {
        Assert.Equal(12, MeteorCalendar.Showers.Length);
        Assert.All(MeteorCalendar.Showers, s => { Assert.InRange(s.DecDeg, -90, 90); Assert.InRange(s.RaDeg, 0, 360); Assert.True(s.Zhr > 0); });
        Assert.True(MeteorCalendar.Showers.Single(s => s.Code == "QUA").ActiveOn(new DateTime(2027, 1, 2)));   // a cavallo dell'anno
        Assert.False(MeteorCalendar.Showers.Single(s => s.Code == "PER").ActiveOn(new DateTime(2026, 12, 21)));
        var up = MeteorCalendar.Upcoming(new DateTime(2026, 12, 21, 0, 0, 0, DateTimeKind.Utc));
        Assert.Equal("URS", up[0].Shower.Code);   // Ursidi il 22/12
        Assert.Equal("QUA", up[1].Shower.Code);
        Assert.True(up.Zip(up.Skip(1)).All(p => p.First.PeakUtc <= p.Second.PeakUtc));
    }

    [Fact]
    public void Radiante_delle_Perseidi_e_ore_migliori()
    {
        var per = MeteorCalendar.Showers.Single(s => s.Code == "PER");
        var a = Geo.FromLocator("JN70FQ"); var b = Geo.FromLocator("JO62QM");   // Napoli – Berlino
        var hours = MeteorCalendar.Hours(per, a, b, new DateTime(2026, 8, 12, 0, 0, 0, DateTimeKind.Utc));
        Assert.Equal(24, hours.Count);
        // radiante circumpolare a queste latitudini (Dec +58°): sempre sopra l'orizzonte, alto al mattino, basso la sera
        Assert.All(hours, h => Assert.True(h.RadiantEl > 0));
        var morning = hours.Single(h => h.Utc.Hour == 4); var evening = hours.Single(h => h.Utc.Hour == 18);
        Assert.True(morning.RadiantEl > 55, $"el {morning.RadiantEl}");
        Assert.True(evening.RadiantEl < 30, $"el {evening.RadiantEl}");
        // Geminidi (Dec +33°) da Napoli: sotto l'orizzonte a mezzogiorno UTC del 14/12 → niente MS
        var gem = MeteorCalendar.Showers.Single(s => s.Code == "GEM");
        var g = MeteorCalendar.Hours(gem, a, b, new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc));
        Assert.Contains(g, h => h.RadiantEl < 0 && h.Score == 0 && h.Side == "");
        Assert.Contains(g, h => h.Score > 0);
    }
}

public class MultibandTests
{
    [Fact]
    public void Bande_piu_alte_e_messaggio()
    {
        var plan = Multiband.Plan("2", new[] { "6", "2", "70cm", "23cm" }, new[] { "2", "70cm" }, new[] { "23cm" }, true, 350, Multiband.DefaultQsy);
        Assert.Equal(new[] { "70cm", "23cm" }, plan.Select(r => r.Band));
        Assert.True(plan[0].Worked); Assert.Equal(0, plan[0].Points);
        Assert.False(plan[1].Worked); Assert.Equal(350, plan[1].Points); Assert.True(plan[1].InPastLogs); Assert.True(plan[1].InGhzDb);
        Assert.False(plan[0].InGhzDb);   // il database EME/GHz conta da 1296 in su
        Assert.Equal("QSY 1296.200?", Multiband.Message("QSY {freq}?", "S51A", plan[1]));
        Assert.Equal("S51A pse 23cm 1296.200", Multiband.Message("{call} pse {band} {freq}", "S51A", plan[1]));
        // contest senza bande dichiarate: tutte le VHF/UHF più alte
        Assert.Equal("70cm", Multiband.Plan("2", Array.Empty<string>(), Array.Empty<string>(), Array.Empty<string>(), false, 10, Multiband.DefaultQsy)[0].Band);
    }

    [Fact]
    public void Frequenze_di_QSY_dalle_impostazioni()
    {
        var q = Multiband.ParseQsy("70cm=432.250; 23cm=1296,150; 13cm=144.300; xx=1");
        Assert.Equal(432250, q["70cm"], 3);
        Assert.Equal(1296150, q["23cm"], 3);
        Assert.Equal(2320200, q["13cm"], 3);   // frequenza fuori banda: resta quella tipica
    }

    [Fact]
    public void Bande_nei_log_dei_contest_precedenti()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-past-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            using (var st = new LogStore(Path.Combine(dir, "IAC_2026.yalog")))
            {
                st.Insert(new Qso { Call = "S51A", Band = "2", TimeUtc = DateTime.UtcNow });
                st.Insert(new Qso { Call = "S51A/P", Band = "23cm", TimeUtc = DateTime.UtcNow });
                st.Insert(new Qso { Call = "9A1AA", Band = "70cm", TimeUtc = DateTime.UtcNow });
            }
            // log veri del programma: righe JSON con correzioni e cancellazioni, l'ultima riga troncata
            static string L(string op, long id, string call, string band) => System.Text.Json.JsonSerializer.Serialize(new { Op = op, Q = new Qso { Id = id, Call = call, Band = band } });
            File.WriteAllLines(Path.Combine(dir, "MARZO.yalog"), new[]
            {
                "{\"Op\":\"head\",\"C\":\"IARU\"}", L("add", 1, "S51A", "6cm"), L("add", 2, "S51B", "3cm"), L("upd", 2, "S51A", "3cm"), L("add", 3, "S51A", "24GHz"),
                L("upd", 3, "S51X", "24GHz"), L("add", 4, "S51A/P", "9cm"), "{\"Op\":\"del\",\"Id\":4}", L("add", 5, "S51AB", "13cm"), "{\"Op\":\"add\",\"Q\":{\"Id\":6,\"Call\":\"S51A",
            });
            using (var st = new LogStore(Path.Combine(dir, "ATTUALE.yalog"))) st.Insert(new Qso { Call = "S51A", Band = "70cm", TimeUtc = DateTime.UtcNow });
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            var b = VhfData.PastBandsIn(dir, "S51A", "ATTUALE");
            Assert.Equal(new[] { "2", "23cm", "3cm", "6cm" }, b.OrderBy(x => x, StringComparer.Ordinal));
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }
}

public class MainLinkToolsTests
{
    [Fact]
    public void Rotore_spot_e_quadrati_dal_collegamento()
    {
        var l = new MainLink(1);
        l.Handle("""{"t":"hello","myCall":"IC8TEM","myLoc":"JN70FQ","band":"2","rotorAz":45.5,"qsos":[{"call":"S51A","loc":"JN76AA","band":"2"},{"call":"9A1AA","loc":"","band":"2"}]}""");
        Assert.Equal(45.5, l.RotorAz);
        Assert.Equal(new[] { "JN76" }, l.WorkedSquares("2"));
        double? got = null; l.RotorChanged += a => got = a;
        l.Handle("""{"t":"rotaz","az":120}""");
        Assert.Equal(120, l.RotorAz); Assert.Equal(120, got);
        l.Handle("""{"t":"qso","call":"OE1X","loc":"JN88AA","band":"70cm"}""");
        Assert.Contains("JN88", l.WorkedSquares("70cm"));
        l.Handle($$"""{"t":"spot","call":"yu1aa","loc":"KN04FS","freqKHz":144300,"time":"{{DateTime.UtcNow:O}}"}""");
        l.Handle($$"""{"t":"spot","call":"YU1AA","loc":"","freqKHz":144310,"time":"{{DateTime.UtcNow:O}}"}""");
        var sp = Assert.Single(l.Spots);
        Assert.Equal("KN04FS", sp.Loc); Assert.Equal(144310, sp.FreqKHz);
        // principale vecchio: hello senza rotorAz
        var old = new MainLink(1);
        old.Handle("""{"t":"hello","myCall":"IC8TEM","band":"2"}""");
        Assert.Null(old.RotorAz);
    }
}
