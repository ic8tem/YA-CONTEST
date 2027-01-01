// YA-CONTEST — GPL-3.0-or-later
using YaContest.Sdr;
using Xunit;

/// <summary>Presenze SSB dallo spettro: voci finte (armoniche con formanti e sillabe) fra rumore, CW e segnali costanti.</summary>
public class SsbPresenceTests
{
    const double Rate = 96000; const int Size = 2048;

    static List<SsbHit> Run(double seconds, Action<float[], float[], Random> add)
    {
        var rnd = new Random(7); int n = (int)(Rate * seconds); var I = new float[n]; var Q = new float[n];
        for (int k = 0; k < n; k++) { double u = Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())), a = 2 * Math.PI * rnd.NextDouble(); I[k] = (float)(u * Math.Cos(a)); Q[k] = (float)(u * Math.Sin(a)); }
        add(I, Q, rnd);
        var hits = new List<SsbHit>(); double t = 0; var det = new SsbPresence(); det.Heard += l => hits.AddRange(l);
        var sp = new IqSpectrum(Size) { Fast = (r, sr) => det.Push(r, 144_300_000, sr, 1000 + (long)(t * 1000)) };
        for (int k = 0; k + Size <= n; k += Size) { t = k / Rate; sp.Push(I[k..(k + Size)], Q[k..(k + Size)], Size, Rate); }
        return hits;
    }

    internal static void Voice(float[] I, float[] Q, double f, double amp, int seed)
    {
        var r = new Random(seed); double t0 = 0, len = 0, pitch = 120, f1 = 500, f2 = 1500, loud = 0;
        var ph = new double[26];
        for (int k = 0; k < I.Length; k++)
        {
            double t = k / Rate;
            if (t >= t0 + len) { t0 = t; bool gap = r.Next(3) == 0; len = gap ? 0.08 + 0.15 * r.NextDouble() : 0.12 + 0.12 * r.NextDouble(); loud = gap ? 0 : 0.5 + r.NextDouble(); pitch = 100 + 50 * r.NextDouble(); f1 = 350 + 450 * r.NextDouble(); f2 = 1000 + 1400 * r.NextDouble(); }
            double env = loud * Math.Sin(Math.PI * (t - t0) / len), x = 0, y = 0;
            for (int h = 0; h < ph.Length; h++)
            {
                double hz = pitch * (h + 1); ph[h] += 2 * Math.PI * (f + hz) / Rate;
                if (hz is < 300 or > 2700) continue;
                double a = 0.12 + Math.Exp(-Math.Pow((hz - f1) / 200, 2)) + 0.5 * Math.Exp(-Math.Pow((hz - f2) / 250, 2));
                x += a * Math.Cos(ph[h]); y += a * Math.Sin(ph[h]);
            }
            I[k] += (float)(amp * env * x); Q[k] += (float)(amp * env * y);
        }
    }

    static void Tone(float[] I, float[] Q, double f, double amp, Func<double, bool> on)
    {
        for (int k = 0; k < I.Length; k++) if (on(k / Rate)) { double p = 2 * Math.PI * f * k / Rate; I[k] += (float)(amp * Math.Cos(p)); Q[k] += (float)(amp * Math.Sin(p)); }
    }

    [Fact]
    public void Trova_le_voci_alla_frequenza_giusta()
    {
        var hits = Run(8, (i, q, _) => { Voice(i, q, 10000, 1, 3); Voice(i, q, -20000, 0.7, 4); });
        foreach (var f in new[] { 10000, -20000 })
        {
            var h = hits.Where(x => Math.Abs(x.LoHz - 144_300_000 - f) < 600).ToList();
            Assert.True(h.Count >= 4, $"{f}: {h.Count}");
            Assert.InRange(h.Select(x => x.LoHz).OrderBy(x => x).ElementAt(h.Count / 2) - 144_300_000 - f, 50, 450);
        }
        Assert.DoesNotContain(hits, x => Math.Abs(x.LoHz - 144_300_000 - 10000) > 1500 && Math.Abs(x.LoHz - 144_300_000 + 20000) > 1500);
    }

    [Fact]
    public void Rumore_CW_e_segnali_costanti_non_sono_voci()
    {
        Assert.Empty(Run(10, (i, q, _) => { }));
        Assert.Empty(Run(10, (i, q, r) =>
        {
            for (int s = 0; s < 6; s++) { int k = s; double dit = 0.045 + 0.005 * s; Tone(i, q, 5000 + 250 * s, 0.5, t => (((int)(t / dit) * 7 + k) % 11) % 3 != 0); }
            for (int s = 0; s < 30; s++) Tone(i, q, -15000 + 2600 * r.NextDouble(), 0.2, _ => true);   // finestra piena di segnali costanti (FT8)
            Tone(i, q, 25000, 5, _ => true);
        }));
    }

    [Fact]
    public void Dopo_un_azzeramento_riparte_da_capo()
    {
        var d = new SsbPresence(); int n = 0; d.Heard += _ => n++;
        var row = Enumerable.Repeat(1f, 1024).ToArray();
        for (int k = 0; k < 40; k++) d.Push(row, 0, 48000, 1000 + 60 * k);
        d.Reset(); d.Push(row, 0, 48000, 5000);
        Assert.Equal(0, n);
    }
}
