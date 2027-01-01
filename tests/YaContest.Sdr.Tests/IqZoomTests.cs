// YA-CONTEST — GPL-3.0-or-later
using YaContest.Sdr;
using Xunit;

public class IqZoomTests
{
    /// <summary>Ultima riga media della lente su rumore e toni (frequenza rispetto al centro, ampiezza).</summary>
    static (double[] Row, double Center, double Band, int Rows) Run(double rate, double off, double span, params (double F, double A)[] tones)
    {
        var rnd = new Random(3); int block = 4096, n = (int)(rate * 2); var z = new IqZoom(); z.Set(off, span);
        double[]? sum = null; double c = 0, b = 0; int rows = 0;
        z.Row += (r, ce, ba) => { c = ce; b = ba; if (++rows > 4) { sum ??= new double[r.Length]; for (int i = 0; i < r.Length; i++) sum[i] += Math.Pow(10, r[i] / 10); } };
        var I = new float[block]; var Q = new float[block];
        for (int s = 0; s + block <= n; s += block)
        {
            for (int k = 0; k < block; k++)
            {
                double u = 0.01 * Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())), a = 2 * Math.PI * rnd.NextDouble(), x = u * Math.Cos(a), y = u * Math.Sin(a);
                foreach (var (f, amp) in tones) { double p = 2 * Math.PI * ((f * (s + k) / rate) % 1); x += amp * Math.Cos(p); y += amp * Math.Sin(p); }
                I[k] = (float)x; Q[k] = (float)y;
            }
            z.Push(I, Q, block, rate, 12, rate / block);
        }
        return (sum!.Select(v => 10 * Math.Log10(v / (rows - 4))).ToArray(), c, b, rows);
    }

    static double At(double[] r, double c, double band, double f, double half = 12)
    { double w = band / r.Length; int i = (int)Math.Round((f - c) / w) + r.Length / 2, h = (int)Math.Ceiling(half / w); return r[(i - h)..(i + h + 1)].Max(); }

    [Theory]
    [InlineData(192000, 5000, 50)]
    [InlineData(2000000, 3000, 50)]
    [InlineData(1920000, 20000, 130)]
    public void Due_CW_vicini_restano_distinti(double rate, double span, double gap)
    {
        double f = rate * 0.21;
        var (r, c, b, rows) = Run(rate, f + 300, span, (f, 0.01), (f + gap, 0.01));
        Assert.Equal(f + 300, c); Assert.True(b >= span * 1.25, $"banda {b}"); Assert.InRange(rows, 19, 26);
        double dip = At(r, c, b, f + gap / 2, 0); Assert.True(At(r, c, b, f) > dip + 6 && At(r, c, b, f + gap) > dip + 6, $"{At(r, c, b, f):0.0} {dip:0.0} {At(r, c, b, f + gap):0.0}");
    }

    [Fact]
    public void Un_segnale_fuori_dalla_fetta_non_rientra()
    {
        var (r, c, b, _) = Run(192000, 20000, 5000, (20500, 0.003), (20500 + 9000, 0.3), (-40000, 0.3), (60000, 0.3));
        double own = At(r, c, b, 20500), rest = 0; int n = r.Length; rest = Enumerable.Range(0, n).Where(i => Math.Abs((i - n / 2) * b / n) < 2500 && Math.Abs((i - n / 2) * b / n - 500) > 60).Max(i => r[i]);
        Assert.True(own > rest + 15, $"{own:0} contro {rest:0}");
    }

    [Fact]
    public void Il_fondo_e_quello_della_vista_larga()
    {
        double Wide()
        {
            var rnd = new Random(3); var sp = new IqSpectrum(4096); double s = 0; int n = 0; sp.Row += r => { s += r.Average(v => Math.Pow(10, v / 10)); n++; };
            for (int j = 0; j < 90; j++) { var I = new float[4096]; var Q = new float[4096]; for (int k = 0; k < 4096; k++) { double u = 0.01 * Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())), a = 2 * Math.PI * rnd.NextDouble(); I[k] = (float)(u * Math.Cos(a)); Q[k] = (float)(u * Math.Sin(a)); } sp.Push(I, Q, 4096, 192000); }
            return 10 * Math.Log10(s / n);
        }
        var (r, _, b, _) = Run(192000, 30000, 5000); int c = r.Length / 2, h = (int)(2500 / b * r.Length);
        Assert.InRange(10 * Math.Log10(r[(c - h)..(c + h)].Average(v => Math.Pow(10, v / 10))) - Wide(), -2.5, 2.5);
    }

    /// <summary>
    /// IC-7610 e presa IF: la radio si sposta a ogni lettura del CAT e il centro con lei. A 2 righe/s la lente non deve ripartire
    /// a ogni passo (non uscirebbe nessuna riga) e il segnale resta alla sua frequenza vera.
    /// </summary>
    [Fact]
    public void Girando_la_manopola_le_righe_continuano_e_il_segnale_resta_al_suo_posto()
    {
        const double rate = 192000, span = 5000, side = 10000, tone = 14_026_500;
        const int block = 4096;
        double rig = 14_025_000, center = rig + side, ph = 0; int blocks = (int)(4 * rate / block) + 1;
        var z = new IqZoom(); var slice = new ZoomSlice(); var seen = new List<double>();
        z.Row += (r, off, band) => seen.Add(center + off + (Array.IndexOf(r, r.Max()) - r.Length / 2) * band / r.Length);
        var I = new float[block]; var Q = new float[block];
        for (int b = 0; b < blocks; b++)
        {
            if (b > 0 && b % 12 == 0) { rig += 60.7; center = rig + side; }   // ogni 256 ms, oltre il 15% della larghezza in tutto
            z.Set(slice.OffsetHz(rig, center, span, true), span);
            double step = 2 * Math.PI * (tone - center) / rate;
            for (int k = 0; k < block; k++) { I[k] = (float)(0.01 * Math.Cos(ph)); Q[k] = (float)(0.01 * Math.Sin(ph)); ph = (ph + step) % (2 * Math.PI); }
            z.Push(I, Q, block, rate, 2, rate / block);
        }
        Assert.InRange(seen.Count, 7, 8);
        Assert.All(seen, f => Assert.InRange(f, tone - 15, tone + 15));
    }

    [Fact]
    public void Con_il_centro_fermo_la_fetta_si_sposta_solo_vicino_al_bordo()
    {
        var s = new ZoomSlice();
        Assert.Equal(20000, s.OffsetHz(7_020_000, 7_000_000, 5000, false));
        Assert.Equal(20000, s.OffsetHz(7_020_700, 7_000_000, 5000, false));   // entro il 15%
        Assert.Equal(20800, s.OffsetHz(7_020_800, 7_000_000, 5000, false));
        Assert.Equal(-9200, s.OffsetHz(7_020_900, 7_030_000, 5000, false));   // SDR ricentrato: stessa frequenza, altro scarto
        Assert.Equal(-9100, s.OffsetHz(7_020_900, 7_030_000, 3000, false));   // larghezza cambiata
        s.Reset(); Assert.Equal(-9000, s.OffsetHz(7_021_000, 7_030_000, 3000, false));
    }

    [Fact]
    public void Spenta_non_lavora() { var z = new IqZoom(); z.Row += (_, _, _) => Assert.Fail("riga"); z.Push(new float[4096], new float[4096], 4096, 192000, 12, 47); Assert.False(z.On); }
}
