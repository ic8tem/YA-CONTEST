// YA-CONTEST — GPL-3.0-or-later
// Previsione tropo propria (motore di LIVETROPOVHF): fisica del profilo, lettore GRIB2 e giro completo con un NOMADS finto.
using System.Net;
using System.Text.RegularExpressions;
using Xunit;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tests;

public class OwnForecastTests
{
    static readonly int[] P = Refractivity.PLevels;

    // ---- profili sintetici ----

    static double StdT(double p) => 288.15 * Math.Pow(p / 1013.25, 0.190263) - 273.15;
    static (double[] T, double[] Rh) Standard() => (P.Select(p => StdT(p)).ToArray(), P.Select(p => p >= 850 ? 60.0 : 40).ToArray());
    /// <summary>Aria umida fino a 925 hPa, sopra aria calda e secca: inversione da subsidenza.</summary>
    static (double[] T, double[] Rh) Inversion() => (P.Select(p => p >= 925 ? StdT(p) + 2 : StdT(p) + 12).ToArray(), P.Select(p => p >= 925 ? 90.0 : 12).ToArray());

    static ProfileResult Analyze((double[] T, double[] Rh) x, double rh2, double elev = 100) =>
        Refractivity.Analyze(elev, 1013.25 * Math.Pow(1 - 2.25577e-5 * elev, 5.2559), StdT(1001.3), rh2, x.T, x.Rh, 2, 500, 0)!;

    [Fact]
    public void Rifrattivita_come_nella_raccomandazione_P453()
    {
        Assert.Equal(6.14, Refractivity.Es(0), 1);          // pressione di saturazione a 0 e 20 °C
        Assert.Equal(23.5, Refractivity.Es(20), 1);
        Assert.InRange(Refractivity.N(1013.25, 15, 60), 315, 330);
        Assert.Equal(77.6 / 288.15 * 1013.25, Refractivity.N(1013.25, 15, 0), 6);   // aria secca
        Assert.Equal(0, Refractivity.Kerr(0, 100));
        Assert.Equal(1.8856 * Math.Sqrt(20e-6) * 200, Refractivity.Kerr(20, 200), 3);
    }

    [Fact]
    public void Atmosfera_standard_normale_inversione_forte_condotto()
    {
        var std = Analyze(Standard(), 60);
        Assert.False(std.HasDuct);
        Assert.False(std.DuctLike(144.3));
        Assert.InRange(std.Index(144.3), 0, 1.5);

        var inv = Analyze(Inversion(), 90);
        Assert.Contains(inv.Layers, l => l.Inversion && l.Deficit > 0);
        Assert.All(inv.Layers, l => Assert.Equal(!l.Resolved, l.Guess));   // qui la climatologia non c'è
        Assert.True(inv.DuctLike(144.3));
        Assert.InRange(inv.Index(144.3), 7, 10);
        Assert.True(inv.Index(1296) >= inv.Index(144.3) - 0.5);   // un condotto che porta i 2 m porta anche i 23 cm
    }

    [Fact]
    public void Profilo_senza_dati_e_sub_rifrazione()
    {
        var nan = P.Select(_ => double.NaN).ToArray();
        Assert.Null(Refractivity.Analyze(0, double.NaN, 15, 70, nan, nan, 2, 500, 0));
        Assert.Null(Refractivity.Analyze(0, 1013, 15, 70, nan, nan, 2, 500, 0));
        var (t, h) = Standard();
        var sub = Refractivity.Analyze(100, 1001, 15, 5, t, h, 2, 500, 0)!;   // secco al suolo, umido sopra
        Assert.True(sub.Sub);
        Assert.Equal(0, sub.Index(144.3));
    }

    [Fact]
    public void Persistenza_fino_a_due_dB_e_mai_oltre_sedici_senza_condotto()
    {
        var g = Enumerable.Range(0, 20).Select(_ => new double[1, 1] { { 15 } }).ToArray();
        Assert.Equal(0, OwnForecast.PersistBonus(g, 0, 0, 0, true));
        Assert.Equal(1, OwnForecast.PersistBonus(g, 6, 0, 0, true), 9);     // 6 istanti su un minimo di 12
        Assert.Equal(2, OwnForecast.PersistBonus(g, 19, 0, 0, true), 9);
        Assert.Equal(1, OwnForecast.PersistBonus(g, 19, 0, 0, false), 9);   // 15 + 1 = 16
        g[19][0, 0] = 9; Assert.Equal(0, OwnForecast.PersistBonus(g, 19, 0, 0, true));
        g[19][0, 0] = double.NaN; Assert.Equal(0, OwnForecast.PersistBonus(g, 19, 0, 0, true));
    }

    // ---- GRIB2 scritto a mano ----

    sealed class BitWriter
    {
        readonly List<byte> _b = new(); int _n;
        public void Put(long v, int bits) { for (int i = bits - 1; i >= 0; i--) { if (_n % 8 == 0) _b.Add(0); if (((v >> i) & 1) != 0) _b[^1] |= (byte)(0x80 >> (_n % 8)); _n++; } }
        public void Signed(long v, int bits) { Put(v < 0 ? 1 : 0, 1); Put(Math.Abs(v), bits - 1); }
        public void Align() { while (_n % 8 != 0) Put(0, 1); }
        public byte[] Bytes => _b.ToArray();
    }

    static byte[] Be(ulong v, int n) => Enumerable.Range(0, n).Select(i => (byte)(v >> (8 * (n - 1 - i)))).ToArray();
    static byte[] Sm(long v, int n) => Be(v < 0 ? (ulong)-v | 1UL << (8 * n - 1) : (ulong)v, n);
    static byte[] Section(int num, params byte[][] parts) { var body = parts.SelectMany(x => x).ToArray(); return Be((ulong)body.Length + 5, 4).Append((byte)num).Concat(body).ToArray(); }

    /// <summary>Un messaggio su griglia di 1° da nord a sud; valori = interi / 10^dec. complex = impacchettamento 5.3 con differenze seconde.</summary>
    static byte[] Message(int cat, int num, int levType, long level, int latN, int lonW, int nj, int ni, int[] v, int dec, bool complex = false, bool[]? present = null)
    {
        byte[] s5, s7;
        int n = v.Length, min = v.Min();
        var w = new BitWriter();
        if (!complex)
        {
            foreach (var x in v) w.Put(x - min, 24);
            s5 = Section(5, Be((ulong)n, 4), Be(0, 2), Be((uint)BitConverter.SingleToInt32Bits(min), 4), Sm(0, 2), Sm(dec, 2), new byte[] { 24, 0 });
        }
        else
        {
            const int groupLen = 4;
            var u = v.Select(x => (long)x - min).ToArray();
            var d = u.Select((x, i) => i < 2 ? 0 : x - 2 * u[i - 1] + u[i - 2]).ToArray();
            long minsd = d.Skip(2).Min();
            for (int i = 2; i < n; i++) d[i] -= minsd;
            var groups = d.Chunk(groupLen).ToArray();
            var refs = groups.Select(x => x.Min()).ToArray();
            var widths = groups.Select((x, j) => { long m = x.Max() - refs[j]; int b = 0; while (m >> b != 0) b++; return b; }).ToArray();
            w.Signed(u[0], 32); w.Signed(u[1], 32); w.Signed(minsd, 32);
            foreach (var x in refs) w.Put(x, 20); w.Align();
            foreach (var x in widths) w.Put(x, 6); w.Align();
            for (int j = 0; j < groups.Length; j++) w.Put(0, 3); w.Align();      // lunghezze: tutte uguali al riferimento
            for (int j = 0; j < groups.Length; j++) foreach (var x in groups[j]) w.Put(x - refs[j], widths[j]);
            s5 = Section(5, Be((ulong)n, 4), Be(3, 2), Be((uint)BitConverter.SingleToInt32Bits(min), 4), Sm(0, 2), Sm(dec, 2), new byte[] { 20, 0, 1, 0 }, new byte[8],
                         Be((ulong)groups.Length, 4), new byte[] { 0, 6 }, Be(groupLen, 4), new byte[] { 1 }, Be((ulong)groups[^1].Length, 4), new byte[] { 3, 2, 4 });
        }
        s7 = Section(7, w.Bytes);
        int points = ni * nj;
        var bm = new BitWriter();
        if (present != null) foreach (var b in present) bm.Put(b ? 1 : 0, 1);
        var s6 = present == null ? Section(6, new byte[] { 255 }) : Section(6, new byte[] { 0 }, bm.Bytes);
        var s3 = Section(3, new byte[] { 0 }, Be((ulong)points, 4), new byte[] { 0, 0, 0, 0 }, new byte[16], Be((ulong)ni, 4), Be((ulong)nj, 4), new byte[8],
                         Sm(latN * 1000000L, 4), Sm(((lonW % 360) + 360) % 360 * 1000000L, 4), new byte[] { 0x30 }, Sm((latN - nj + 1) * 1000000L, 4), Sm((((lonW + ni - 1) % 360) + 360) % 360 * 1000000L, 4),
                         Be(1000000, 4), Be(1000000, 4), new byte[] { 0 });
        var s4 = Section(4, Be(0, 2), Be(0, 2), new[] { (byte)cat, (byte)num }, new byte[11], new[] { (byte)levType }, new byte[] { 0 }, Be((ulong)level, 4), new byte[] { 255, 0, 0, 0, 0, 0 });
        var body = Section(1, new byte[16]).Concat(s3).Concat(s4).Concat(s5).Concat(s6).Concat(s7).Concat("7777"u8.ToArray()).ToArray();
        return "GRIB"u8.ToArray().Concat(new byte[] { 0, 0, 0, 2 }).Concat(Be((ulong)body.Length + 16, 8)).Concat(body).ToArray();
    }

    [Fact]
    public void Grib2_impacchettamento_semplice_complesso_e_bitmap()
    {
        const int ni = 5, nj = 4;
        var v = Enumerable.Range(0, ni * nj).Select(i => 2800 + i * 7 + (i % 3) * 11 - (i % 7) * 23).ToArray();
        var a = Message(0, 0, 103, 2, 43, -2, nj, ni, v, 1);
        var b = Message(1, 1, 100, 85000, 43, -2, nj, ni, v, 1, complex: true);
        var on = Enumerable.Range(0, ni * nj).Select(i => i != 6).ToArray();
        var c = Message(3, 0, 1, 0, 43, -2, nj, ni, v.Where((_, i) => i != 6).ToArray(), 0, present: on);
        var f = Grib2.Read(a.Concat(b).Concat(c).ToArray());
        Assert.Equal(3, f.Count);
        for (int j = 0; j < nj; j++)
            for (int i = 0; i < ni; i++)
            {
                Assert.Equal(v[j * ni + i] / 10.0, f[0].At(43 - j, -2 + i), 3);        // da nord a sud, longitudini negative
                Assert.Equal(v[j * ni + i] / 10.0, f[1].At(43 - j, -2 + i), 3);
                Assert.Equal(j * ni + i == 6 ? double.NaN : v[j * ni + i], f[2].At(43 - j, -2 + i), 3);
            }
        Assert.Equal((1, 1, 100, 85000.0), (f[1].Category, f[1].Number, f[1].LevelType, f[1].LevelValue));
        Assert.True(double.IsNaN(f[0].At(45, 0)));
        Assert.True(double.IsNaN(f[0].At(42, 9)));
    }

    [Fact]
    public void Grib2_rovinato_non_fa_danni()
    {
        var good = Message(0, 0, 103, 2, 43, 10, 3, 3, Enumerable.Range(0, 9).ToArray(), 0, complex: true);
        Assert.Empty(Grib2.Read(Array.Empty<byte>()));
        Assert.Empty(Grib2.Read(good[..^20]));
        var rnd = new Random(1);
        for (int k = 0; k < 3000; k++)
        {
            var bad = (byte[])good.Clone();
            for (int q = 0; q < 4; q++) bad[16 + rnd.Next(bad.Length - 16)] = (byte)rnd.Next(256);
            Grib2.Read(bad);                                                        // nessuna eccezione, nessuna allocazione enorme
        }
    }

    // ---- giro completo con servizi finti ----

    /// <summary>NOMADS finto: inversione a est di 14° E, atmosfera standard a ovest. Open-Meteo risponde 500.</summary>
    sealed class FakeNomads : HttpMessageHandler
    {
        public readonly List<string> Asked = new();
        public DateTime? OnlyRunsUpTo;
        public bool Down, OpenMeteo;
        /// <summary>Risposta particolare: indirizzo e quante volte è già stato chiesto (da 1); null = risposta normale.</summary>
        public Func<string, int, HttpResponseMessage?>? Special;
        /// <summary>Risposta di Open-Meteo: 78 ore, inversione dappertutto.</summary>
        static byte[] OmJson(string u)
        {
            int n = Regex.Match(u, "latitude=([^&]*)").Groups[1].Value.Split(',').Length;
            var (t, h) = Inversion();
            string A(double v) => "[" + string.Join(",", Enumerable.Repeat(v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 78)) + "]";
            var hourly = "\"time\":[" + string.Join(",", Enumerable.Range(0, 78).Select(i => "\"" + new DateTime(2026, 12, 21, 13, 0, 0).AddHours(i).ToString("yyyy-MM-dd'T'HH:mm") + "\"")) + "],"
                + $"\"surface_pressure\":{A(1001)},\"temperature_2m\":{A(14.3)},\"relative_humidity_2m\":{A(90)},\"wind_speed_10m\":{A(2)},\"boundary_layer_height\":{A(500)},\"cape\":{A(0)}"
                + string.Concat(P.Select((p, j) => $",\"temperature_{p}hPa\":{A(t[j])},\"relative_humidity_{p}hPa\":{A(h[j])}"));
            return System.Text.Encoding.UTF8.GetBytes("[" + string.Join(",", Enumerable.Repeat("{\"elevation\":100,\"hourly\":{" + hourly + "}}", n)) + "]");
        }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var u = request.RequestUri!.ToString(); Asked.Add(u);
            if (Special?.Invoke(u, Asked.Count(x => x == u)) is { } special) return Task.FromResult(special);
            HttpResponseMessage R(HttpStatusCode c, byte[]? b = null) => new(c) { Content = new ByteArrayContent(b ?? Array.Empty<byte>()) };
            if (OpenMeteo && u.Contains("forecast_hours=78")) return Task.FromResult(R(HttpStatusCode.OK, OmJson(u)));
            if (!u.StartsWith("https://nomads.ncep.noaa.gov/")) return Task.FromResult(R(HttpStatusCode.InternalServerError));
            if (Down) return Task.FromResult(R(HttpStatusCode.ServiceUnavailable));
            var m = Regex.Match(Uri.UnescapeDataString(u), @"gfs\.(\d{8})/(\d\d)/");
            var run = DateTime.ParseExact(m.Groups[1].Value + m.Groups[2].Value, "yyyyMMddHH", null);
            if (run > OnlyRunsUpTo) return Task.FromResult(R(HttpStatusCode.NotFound));
            int Q(string k) => int.Parse(Regex.Match(u, k + @"=(-?\d+)").Groups[1].Value);
            int top = Q("toplat"), bot = Q("bottomlat"), left = Q("leftlon"), right = Q("rightlon"), nj = top - bot + 1, ni = right - left + 1;
            byte[] Msg(int cat, int num, int lt, long lv, double west, double east, int dec, bool complex = false) =>
                Message(cat, num, lt, lv, top, left, nj, ni, Enumerable.Range(0, ni * nj).Select(i => (int)Math.Round((left + i % ni > 14 ? east : west) * Math.Pow(10, dec))).ToArray(), dec, complex);
            var l = new List<byte[]>();
            var (ts, rs) = Standard(); var (ti, ri) = Inversion();
            if (u.Contains("lev_500_mb"))
            {
                l.Add(Msg(0, 0, 103, 2, 287.5, 287.5, 2)); l.Add(Msg(1, 1, 103, 2, 60, 90, 1));
                for (int j = 0; j < P.Length; j++) { l.Add(Msg(0, 0, 100, P[j] * 100, ts[j] + 273.15, ti[j] + 273.15, 2, true)); l.Add(Msg(1, 1, 100, P[j] * 100, rs[j], ri[j], 1)); }
            }
            else if (u.Contains("var_PRES"))
            {
                l.Add(Msg(3, 0, 1, 0, 100129, 100129, 0)); l.Add(Msg(3, 5, 1, 0, 100, 100, 0)); l.Add(Msg(3, 196, 1, 0, 500, 500, 0)); l.Add(Msg(7, 6, 1, 0, 0, 0, 0));
                l.Add(Msg(2, 2, 103, 10, 2, 2, 1)); l.Add(Msg(2, 3, 103, 10, 0, 0, 1));
            }
            else l.Add(Msg(0, 0, 1, 0, 288, 288, 1));
            return Task.FromResult(R(HttpStatusCode.OK, l.SelectMany(x => x).ToArray()));
        }
    }

    /// <summary>Corpo che manda qualche byte e poi tace, finché non si annulla la lettura.</summary>
    sealed class StuckStream : Stream
    {
        bool _sent;
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct) => ReadAsync(buffer.AsMemory(offset, count), ct).AsTask();
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken ct = default)
        {
            if (!_sent) { _sent = true; buffer.Span[0] = (byte)'['; return 1; }
            await Task.Delay(Timeout.Infinite, ct);
            return 0;
        }
    }

    static async Task WithDir(Func<string, Task> body)
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhf-gfs-" + Guid.NewGuid().ToString("N"));
        var old = GfsProfiles.Delay;
        GfsProfiles.Delay = (_, ct) => { ct.ThrowIfCancellationRequested(); return Task.CompletedTask; };
        try { await body(dir); }
        finally { GfsProfiles.Delay = old; if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    static readonly DateTime Now = new(2026, 12, 21, 13, 40, 0, DateTimeKind.Utc);

    [Fact]
    public Task Scarica_calcola_salva_e_non_richiede_la_stessa_corsa() => WithDir(async dir =>
    {
        var fake = new FakeNomads(); using var http = new HttpClient(fake);
        var own = new OwnForecast();
        Assert.True(own.NeedsUpdate("JN70CN", Now));
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal(78, fake.Asked.Count(u => u.Contains("nomads")));                        // 26 istanti, tre ritagli l'uno
        Assert.All(fake.Asked, u => Assert.DoesNotMatch(@"(lat|lon)=-?\d+\.\d", u));          // solo gradi interi
        Assert.Contains("gfs.20261221%2F06", fake.Asked[0]);
        Assert.InRange(own.Value(45, 10, Now), 0, 1.5);
        Assert.InRange(own.Value(45, 20, Now), 7, 10);
        Assert.InRange(own.Value(45, 20, Now.AddHours(72)), 7, 10);
        Assert.True(double.IsNaN(own.Value(45, 20, Now.AddHours(90))));
        Assert.True(double.IsNaN(own.Value(60, 20, Now)));
        // stessa corsa: niente rete, nemmeno col pulsante; dopo la corsa delle 12 (più 5 ore) serve di nuovo
        int n = fake.Asked.Count;
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now.AddHours(1)));
        Assert.Equal(n, fake.Asked.Count);
        Assert.False(own.NeedsUpdate("JN70CN", Now.AddHours(3)));
        Assert.True(own.NeedsUpdate("JN70CN", Now.AddHours(4)));
        // corsa nuova non ancora uscita: una richiesta sola e resta quella che c'è
        fake.OnlyRunsUpTo = new DateTime(2026, 12, 21, 6, 0, 0);
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now.AddHours(4)));
        Assert.Equal(n + 1, fake.Asked.Count);
        // un'altra istanza riparte dal disco, ma solo per la stessa zona e finché i dati coprono l'ora
        var again = new OwnForecast();
        Assert.False(again.LoadCache(dir, "JO31AA", Now));
        Assert.False(again.LoadCache(dir, "JN70CN", Now.AddDays(5)));
        Assert.True(again.LoadCache(dir, "JN70AA", Now));
        Assert.Equal(own.Value(44.3, 14.6, Now), again.Value(44.3, 14.6, Now));
        // i condotti di ogni cella vanno e tornano dal disco: inversione a est, niente a ovest
        int ti = OwnForecast.TimeIndex(own.Current!, Now);
        DuctCell e1 = OwnForecast.Cell(own.Current!, ti, 41, 20)!, e2 = OwnForecast.Cell(again.Current!, ti, 41, 20)!;
        for (int f = 0; f < OwnForecast.Freqs.Length; f++) Assert.Equal(OwnForecast.Value(own.Current!, 44.3, 14.6, Now, f), OwnForecast.Value(again.Current!, 44.3, 14.6, Now, f));
        Assert.NotEmpty(e1.Ducts);
        Assert.Equal(e1.Ducts, e2.Ducts);
        Assert.Equal(e1.Elev, e2.Elev);
        Assert.Empty(OwnForecast.Cell(again.Current!, ti, 41, 10)!.Ducts);
        Assert.Null(OwnForecast.Cell(again.Current!, ti, 60, 20));
        // direzioni: verso est il condotto, verso ovest niente
        var dirs = TropoOutlook.Directions(own.Value, YaContest.Vhf.Air.Geo.FromLocator("JN70"), TropoOutlook.Steps(Now));
        Assert.True(dirs.Single(d => d.Target.Prefix == "LZ").Cells[0].Mean > 7);
        Assert.True(dirs.Single(d => d.Target.Prefix == "EA6").Cells[0].Mean < 1.5);
    });

    [Fact]
    public Task Verifica_dei_condotti_sul_giro_completo() => WithDir(async dir =>
    {
        var fake = new FakeNomads(); using var http = new HttpClient(fake);
        var own = new OwnForecast();
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        int asked = fake.Asked.Count;
        var me = new YaContest.Vhf.Air.GeoPoint(41, 16);                                      // dentro la zona con l'inversione
        var r = DuctReport.Build(own.Current!, me, DuctReport.BandsFor(new[] { "20", "2", "70cm" }), 900, 10, Now, CancellationToken.None);
        Assert.Equal(new[] { "2", "70cm" }, r.Bands);
        Assert.Equal((910.0, false), (r.Antenna, r.AntennaFromModel));
        Assert.True(r.Climate);                                                               // inversione spessa, già risolta dai livelli del modello: nessuno strato stimato
        Assert.Equal((DuctVerdict.Likely, DuctReason.None), (r.Zone["2"].Best.Verdict, r.Zone["2"].Best.Reason));
        Assert.Equal(Now.AddHours(24).AddMinutes(-100), r.Zone["2"].To);                      // ultimo istante entro 24 ore: le 12Z di domani
        Assert.Contains(r.Open("2"), x => x.Target.Prefix == "LZ");                           // a est condotto, a ovest atmosfera normale
        Assert.Equal(DuctReason.NoDuct, DuctReport.Build(own.Current!, new(41, 8), r.Bands, null, 10, Now, CancellationToken.None).Zone["2"].Best.Reason);
        Assert.Equal(DuctVerdict.NoData, DuctReport.Build(own.Current!, new(70, 40), r.Bands, null, 10, Now, CancellationToken.None).Zone["2"].Best.Verdict);
        // lo strato sta fra 770 e 1000 m circa (925–900 hPa): dal livello del mare è troppo alto, da 3000 m troppo basso
        var low = DuctReport.Build(own.Current!, me, r.Bands, null, 10, Now, CancellationToken.None);
        Assert.True(low.AntennaFromModel);
        Assert.InRange(low.Antenna, 105, 115);                                                // suolo del modello a 100 m più 10 di antenna
        Assert.Equal((DuctVerdict.No, DuctReason.TooHigh), (low.Zone["2"].Best.Verdict, low.Zone["2"].Best.Reason));
        Assert.True(low.Zone["2"].Best.Gap > 500);
        Assert.Equal(DuctReason.TooHigh, DuctReport.Build(own.Current!, me, r.Bands, 3000, 10, Now, CancellationToken.None).Zone["2"].Best.Reason);
        Assert.Equal(new[] { "2", "70cm", "23cm" }, DuctReport.BandsFor(new[] { "20", "40" }));
        Assert.Equal(asked, fake.Asked.Count);                                                // il conto non tocca la rete
        using var cts = new CancellationTokenSource(); cts.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => DuctReport.Build(own.Current!, me, r.Bands, null, 10, Now, cts.Token));
    });

    [Fact]
    public Task Open_Meteo_di_riserva_con_pochi_punti() => WithDir(async dir =>
    {
        var fake = new FakeNomads { Down = true, OpenMeteo = true }; using var http = new HttpClient(fake);
        var own = new OwnForecast();
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal("Open-Meteo", own.Current!.Source);
        Assert.InRange(own.Current.Rows * own.Current.Cols, 100, 240);
        Assert.InRange(fake.Asked.Count(u => u.Contains("open-meteo")), 1, 4);
        Assert.All(fake.Asked, u => Assert.DoesNotMatch(@"itude=[^&]*\.", u));                // solo gradi interi
        Assert.InRange(own.Value(41, 15, Now), 7, 10);
        Assert.False(own.NeedsUpdate("JN70CN", Now.AddHours(1)));
    });

    [Fact]
    public Task Servizi_fermi_e_annullamento() => WithDir(async dir =>
    {
        var fake = new FakeNomads { Down = true }; using var http = new HttpClient(fake);
        var own = new OwnForecast();
        Assert.False(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal(3, fake.Asked.Count(u => u.Contains("nomads")));                         // tre tentativi, poi Open-Meteo
        Assert.Contains(fake.Asked, u => u.Contains("open-meteo"));
        Assert.Contains("non riuscita", own.Status);
        Assert.False(own.NeedsUpdate("JN70CN", Now.AddMinutes(10)));                          // al massimo un tentativo ogni 15 minuti
        Assert.True(own.NeedsUpdate("JN70CN", Now.AddMinutes(16)));
        fake.Down = false;
        using var cts = new CancellationTokenSource(); cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => own.UpdateAsync(http, dir, "JN70CN", cts.Token, Now));
        Assert.Null(own.Current);
        Assert.False(await own.UpdateAsync(http, dir, "", CancellationToken.None, Now));
    });

    [Fact]
    public Task Open_Meteo_che_tace_a_meta_non_blocca_la_previsione() => WithDir(async dir =>
    {
        var fake = new FakeNomads { Down = true }; using var http = new HttpClient(fake);
        fake.Special = (u, _) => u.Contains("forecast_hours=78") ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new StuckStream()) } : null;
        var own = new OwnForecast();
        var old = GfsProfiles.ReplyMs; GfsProfiles.ReplyMs = 200;
        try { Assert.False(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now).WaitAsync(TimeSpan.FromSeconds(30))); }
        finally { GfsProfiles.ReplyMs = old; }
        Assert.Contains("tempo scaduto", own.Status);
        fake.Special = null; fake.OpenMeteo = true;                                           // libera: il tentativo dopo riesce
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now.AddMinutes(16)));
    });

    [Fact]
    public Task Attesa_fra_i_tentativi_per_zona_con_un_minimo_per_tutte() => WithDir(async dir =>
    {
        var fake = new FakeNomads { Down = true }; using var http = new HttpClient(fake);
        var own = new OwnForecast();
        await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now);
        Assert.False(own.NeedsUpdate("JO31AA", Now.AddSeconds(30)));                          // mai due tentativi in meno di un minuto
        Assert.True(own.NeedsUpdate("JO31AA", Now.AddMinutes(1)));                            // zona nuova: non aspetta i 15 minuti
        Assert.False(own.NeedsUpdate("JN70AA", Now.AddMinutes(1)));                           // stesso quadratone, stessa zona
        await own.UpdateAsync(http, dir, "JO31AA", CancellationToken.None, Now.AddMinutes(1));
        Assert.False(own.NeedsUpdate("JN70CN", Now.AddMinutes(5)));                           // alternando le zone si aspetta lo stesso
        Assert.False(own.NeedsUpdate("JO31AA", Now.AddMinutes(5)));
        Assert.True(own.NeedsUpdate("JN70CN", Now.AddMinutes(15)));
        Assert.False(own.NeedsUpdate("JO31AA", Now.AddMinutes(15)));
        Assert.True(own.NeedsUpdate("JO31AA", Now.AddMinutes(16)));
    });

    [Fact]
    public Task Tornando_alla_zona_di_prima_col_servizio_che_risponde_non_si_aspetta() => WithDir(async dir =>
    {
        var fake = new FakeNomads(); using var http = new HttpClient(fake); var own = new OwnForecast();
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.True(await own.UpdateAsync(http, dir, "JO31AA", CancellationToken.None, Now.AddMinutes(5)));
        Assert.False(own.NeedsUpdate("JN70CN", Now.AddMinutes(5.5))); Assert.True(own.NeedsUpdate("JN70CN", Now.AddMinutes(8)));
        Assert.False(own.NeedsUpdate("JO31AA", Now.AddMinutes(8)));
    });

    [Fact]
    public Task Errori_passeggeri_di_NOMADS_si_riprovano() => WithDir(async dir =>
    {
        var pauses = new List<int>();
        GfsProfiles.Delay = (ms, _) => { pauses.Add(ms); return Task.CompletedTask; };         // WithDir rimette quella vera
        var fake = new FakeNomads(); using var http = new HttpClient(fake);
        fake.Special = (u, times) =>
        {
            if (u.Contains(".f012&") && u.Contains("lev_500_mb") && times == 1) throw new HttpRequestException("linea caduta");
            if (u.Contains(".f015&") && u.Contains("var_SPFH")) throw new HttpRequestException("linea caduta");      // il terzo ritaglio è facoltativo
            return u.Contains(".f009&") && u.Contains("var_PRES") && times == 1 ? new HttpResponseMessage(HttpStatusCode.BadGateway) : null;
        };
        var own = new OwnForecast();
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal("NOMADS", own.Current!.Source);
        Assert.Equal(78 + 1 + 1 + 2, fake.Asked.Count(u => u.Contains("nomads")));
        Assert.Equal(4, pauses.Count(ms => ms == 5000));
        Assert.All(own.Current.Times, t => Assert.InRange(own.Value(45, 20, t), 7, 10));       // nessun istante vuoto
    });

    [Fact]
    public Task Errori_continui_di_NOMADS_lasciano_un_buco_o_fermano_lo_scaricamento() => WithDir(async dir =>
    {
        var fake = new FakeNomads(); using var http = new HttpClient(fake);
        fake.Special = (u, _) => u.Contains(".f009&") && u.Contains("var_PRES") ? new HttpResponseMessage(HttpStatusCode.BadGateway) : null;
        var own = new OwnForecast();
        Assert.True(await own.UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal(80, fake.Asked.Count(u => u.Contains("nomads")));                         // tre tentativi, poi avanti
        Assert.True(double.IsNaN(own.Value(45, 20, own.Current!.Times[1])));
        Assert.InRange(own.Value(45, 20, own.Current.Times[2]), 7, 10);
        // sempre errore: dopo 14 istanti persi su 26 non si insiste
        fake.Asked.Clear();
        fake.Special = (u, _) => u.Contains("var_PRES") ? new HttpResponseMessage(HttpStatusCode.BadGateway) : null;
        Assert.False(await new OwnForecast().UpdateAsync(http, dir, "JN70CN", CancellationToken.None, Now));
        Assert.Equal(14 * 5, fake.Asked.Count(u => u.Contains("nomads")));
    });
}
