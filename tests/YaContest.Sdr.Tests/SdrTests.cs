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
    public void Transverter()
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
        for (int k = 0; k < n; k += 600) { c.PushA(A[k..(k + 600)], 600); c.PushB(B[k..(k + 600)], 600); outp.AddRange(c.Pull()); }
        Assert.InRange(c.LagMs, 100, 140);
        Assert.InRange(c.ShareB, 0.2, 0.9);
        // nella seconda metà (ritardo già stimato) il combinato ha il tono anche quando A è giù
        var o = outp.ToArray();
        int bad = 0, tot = 0;
        for (int blk = o.Length / 2; blk + 120 < o.Length; blk += 120)
        {
            int kA = blk + (n - o.Length) - lag;   // posizione in A corrispondente (uscita allineata a B)
            if (kA < 0 || kA + 120 >= n) continue;
            bool on = key[kA + 60];
            double e = 0; for (int j = 0; j < 120; j++) e += o[blk + j] * o[blk + j];
            e = Math.Sqrt(e / 120);
            if (on) { tot++; if (e < 0.05) bad++; }
        }
        Assert.True(tot > 50);
        Assert.True(bad < tot / 10, $"{bad}/{tot} blocchi di tono persi");
    }
}
