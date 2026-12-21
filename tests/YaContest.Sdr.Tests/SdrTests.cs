using Xunit;
using YaContest.Sdr;

namespace YaContest.Sdr.Tests;

public class SdrTests
{
    static double ToneLevel(float[] x, int from, double f, double rate)
    {
        double re = 0, im = 0; int n = x.Length - from;
        for (int i = from; i < x.Length; i++) { re += x[i] * Math.Cos(2 * Math.PI * f * i / rate); im += x[i] * Math.Sin(2 * Math.PI * f * i / rate); }
        return Math.Sqrt(re * re + im * im) / n;
    }

    [Fact]
    public void Disposizione_delle_strutture_API_3_15()
    {
        Assert.Equal(88, Sdrplay.DevHandle); Assert.Equal(40, Sdrplay.TunRfHz); Assert.Equal(72, Sdrplay.CtlDcEnable); Assert.Equal(80, Sdrplay.CtlAgcEnable);
        var (fs, d) = Sdrplay.Plan(192000);
        Assert.Equal(16, d); Assert.Equal(3.072e6, fs);
        Assert.Equal((2.0e6, 32), Sdrplay.Plan(62500));
    }

    [Fact]
    public void Canale_CW_dall_IQ()
    {
        double fs = 192000, off = 7300;   // segnale 7,3 kHz sopra il centro dell'SDR
        int n = (int)fs;                  // 1 s
        var i = new float[n]; var q = new float[n];
        var rnd = new Random(1);
        for (int k = 0; k < n; k++)
        {
            i[k] = (float)(0.3 * Math.Cos(2 * Math.PI * off * k / fs) + 0.3 * Math.Cos(2 * Math.PI * (off + 3000) * k / fs) + 0.01 * (rnd.NextDouble() - 0.5));
            q[k] = (float)(0.3 * Math.Sin(2 * Math.PI * off * k / fs) + 0.3 * Math.Sin(2 * Math.PI * (off + 3000) * k / fs));
        }
        var ch = new IqCwChannel(fs, off, 600, 12000, 500);
        var y = new List<float>();
        for (int k = 0; k < n; k += 4096) { int m = Math.Min(4096, n - k); y.AddRange(ch.Process(i[k..(k + m)], q[k..(k + m)], m)); }
        var a = y.ToArray();
        Assert.InRange(a.Length, 11900, 12100);
        double atPitch = ToneLevel(a, 3000, 600, 12000), atOther = ToneLevel(a, 3000, 3600, 12000), mirror = ToneLevel(a, 3000, 1800, 12000);
        Assert.True(atPitch > 0.1, $"tono alla nota {atPitch}");
        Assert.True(atOther < atPitch / 100, "il segnale a +3 kHz va tolto dal filtro");
        Assert.True(mirror < atPitch / 100);
    }

    [Fact]
    public void Conversione_del_transverter()
    {
        var t = new Transverter(true, 116e6);
        Assert.Equal(144.3e6, t.ToRf(28.3e6), 1); Assert.Equal(28.3e6, t.ToIf(144.3e6), 1);
        var inv = new Transverter(true, 172.3e6, true);
        Assert.Equal(144.0e6, inv.ToRf(28.3e6), 1);
        Assert.Equal(14.025e6, Transverter.None.ToRf(14.025e6));
    }

    /// <summary>Due ricevitori: A con evanescenze profonde, B costante ma in ritardo di 120 ms. Il combinato non perde i punti.</summary>
    [Fact]
    public void Diversity_ritardo_e_scelta()
    {
        int rate = 12000, sec = 12, n = rate * sec, lag = (int)(0.12 * rate);
        var key = new bool[n];
        // manipolazione: punti e linee irregolari a ~20 WPM
        var rnd = new Random(3); int p = 0;
        while (p < n) { int on = rnd.Next(2) == 0 ? 720 : 2160; for (int k = 0; k < on && p < n; k++) key[p++] = true; p += 720 + rnd.Next(3) * 720; }
        float[] A = new float[n], B = new float[n];
        for (int k = 0; k < n; k++)
        {
            double fadeA = (k / (rate * 2)) % 2 == 0 ? 1 : 0.02;                 // A va giù ogni due secondi
            double tone = Math.Sin(2 * Math.PI * 600 * k / rate);
            A[k] = (float)((key[k] ? tone * fadeA * 0.5 : 0) + 0.02 * (rnd.NextDouble() - 0.5));
            int kb = k - lag;
            B[k] = (float)((kb >= 0 && key[kb] ? Math.Sin(2 * Math.PI * 600 * kb / rate) * 0.3 : 0) + 0.02 * (rnd.NextDouble() - 0.5));
        }
        var c = new DiversityCombiner(rate, 600);
        var outp = new List<float>();
        int usedB = 0, steps = 0;
        for (int k = 0; k < n; k += 600) { c.PushA(A[k..(k + 600)], 600); c.PushB(B[k..(k + 600)], 600); outp.AddRange(c.Pull()); if (k > n / 2) { steps++; if (c.UsingB) usedB++; } }
        Assert.InRange(c.LagMs, 100, 140);
        // A è giù metà del tempo: B deve vincere per una parte consistente
        Assert.InRange(usedB / (double)steps, 0.2, 0.9);
        // nella seconda metà (ritardo già stimato) il combinato ha il tono anche quando A è giù. L'uscita è allineata
        // alla manipolazione con uno spostamento ignoto (campioni scartati per il ritardo): si prova quello migliore.
        var o = outp.ToArray();
        int Bad(int shift, out int tot)
        {
            int bad = 0; tot = 0;
            for (int blk = o.Length / 2; blk + 120 < o.Length; blk += 120)
            {
                int k = blk + shift + 60;
                if (k < 0 || k >= n || !key[k]) continue;
                // solo blocchi a tono pieno (non ai bordi di un elemento)
                if (!key[Math.Max(0, k - 60)] || !key[Math.Min(n - 1, k + 59)]) continue;
                double e = 0; for (int j = 0; j < 120; j++) e += o[blk + j] * o[blk + j];
                tot++; if (Math.Sqrt(e / 120) < 0.05) bad++;
            }
            return bad;
        }
        int best = int.MaxValue, bestTot = 0;
        for (int shift = 0; shift <= n - o.Length + 2 * lag; shift += 12) { var b = Bad(shift, out var t); if (t > 50 && b < best) { best = b; bestTot = t; } }
        Assert.True(bestTot > 50);
        Assert.True(best < bestTot / 10, $"{best}/{bestTot} blocchi di tono persi");
    }

    [Fact]
    public void Panadapter_tono_al_suo_posto()
    {
        // tono complesso a +24 kHz dal centro con 192 kS/s: il picco deve cadere nel bin di +24 kHz (destra del centro)
        const double rate = 192000, f = 24000; const int n = 4096 * 8;
        var i = new float[n]; var q = new float[n];
        for (int k = 0; k < n; k++) { i[k] = (float)Math.Cos(2 * Math.PI * f * k / rate); q[k] = (float)Math.Sin(2 * Math.PI * f * k / rate); }
        var sp = new IqSpectrum(4096, 12);
        float[]? row = null; sp.Row += r => row = r;
        sp.Push(i, q, n, rate);
        Assert.NotNull(row);
        int peak = Array.IndexOf(row!, row!.Max());
        Assert.InRange(IqSpectrum.BinOffsetHz(peak, 4096, rate), f - 100, f + 100);
        Assert.True(row!.Max() - row!.OrderBy(v => v).ElementAt(row!.Length / 2) > 40);   // picco ben sopra il fondo
    }
}


public class PanadapterHelperTests
{
    [Fact]
    public void Tavolozze_opache_e_dal_buio_alla_luce()
    {
        foreach (var n in WaterfallPalette.Names)
        {
            var p = WaterfallPalette.Build(n);
            Assert.Equal(256, p.Length);
            Assert.All(p, c => Assert.Equal(0xFF, (c >> 24) & 0xFF));
            Assert.True(WaterfallPalette.Luma(p[0]) < 20, n);
            // la «Default» di NBMODES finisce in rosso (più scuro del giallo): conta solo che i forti non siano neri
            if (n != "NBMODES default") Assert.True(WaterfallPalette.Luma(p[255]) > WaterfallPalette.Luma(p[128]), n);
            else Assert.True(WaterfallPalette.Luma(p[255]) > WaterfallPalette.Luma(p[0]) + 50, n);
        }
        Assert.Equal(WaterfallPalette.Build("classica"), WaterfallPalette.Build("sconosciuta"));
        // blu notte come in NBMODES-IC8TEM (Palettes/Blu_notte.pal): primo e ultimo colore
        Assert.Equal(unchecked((int)0xFF0A102A), WaterfallPalette.Build("blu notte")[0]);
        Assert.Equal(unchecked((int)0xFFFFF4CE), WaterfallPalette.Build("blu notte")[255]);
    }

    [Fact]
    public void Etichette_senza_sovrapposizioni()
    {
        var labels = new List<(double X, double W)> { (100, 40), (110, 40), (120, 40), (300, 40), (5, 40), (995, 40) };
        var r = SpectrumLabels.Place(labels, 1000, 2);
        Assert.Equal(0, r[4].Row); Assert.Equal(0, r[4].Left);          // tenuta dentro a sinistra
        Assert.Equal(960, r[5].Left);                                   // e a destra
        Assert.Equal(0, r[0].Row); Assert.Equal(1, r[1].Row);           // vicine: righe diverse
        Assert.Equal(-1, r[2].Row);                                     // terza vicina con due righe: niente posto
        Assert.Equal(0, r[3].Row);
        // nessuna coppia nella stessa riga si tocca
        var placed = labels.Select((l, i) => (l.W, r[i].Row, r[i].Left)).Where(p => p.Row >= 0).ToList();
        foreach (var a in placed) foreach (var b in placed)
            if (!a.Equals(b) && a.Row == b.Row) Assert.True(a.Left + a.W <= b.Left || b.Left + b.W <= a.Left);
    }
}
