// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Data;
using YaContest.Rtty;
using YaContest.Rtty.Cw;
using Xunit;

namespace YaContest.Tests;

/// <summary>I calcoli vettoriali (FFT, filtri, ricampionatore) devono dare gli stessi risultati della definizione.</summary>
public class CalcoloTests
{
    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(16)]
    [InlineData(64)]
    [InlineData(512)]
    public void Fft_uguale_alla_definizione(int n)
    {
        var r = new Random(1);
        var x = Enumerable.Range(0, n).Select(_ => (Re: (float)r.NextDouble() - 0.5f, Im: (float)r.NextDouble() - 0.5f)).ToArray();
        var re = x.Select(v => v.Re).ToArray(); var im = x.Select(v => v.Im).ToArray();
        new Radix2Fft(n).Run(re, im);
        for (int k = 0; k < n; k++)
        {
            double sr = 0, si = 0;
            for (int t = 0; t < n; t++) { double a = -2 * Math.PI * k * t / n; sr += x[t].Re * Math.Cos(a) - x[t].Im * Math.Sin(a); si += x[t].Re * Math.Sin(a) + x[t].Im * Math.Cos(a); }
            Assert.InRange(re[k], sr - 1e-3, sr + 1e-3); Assert.InRange(im[k], si - 1e-3, si + 1e-3);
        }
    }

    [Theory]
    [InlineData(48000, 8000)]
    [InlineData(44100, 8000)]
    [InlineData(8000, 48000)]
    public void Ricampionatore_non_dipende_dai_blocchi(int da, int a)
    {
        var x = Enumerable.Range(0, da).Select(k => (float)Math.Sin(2 * Math.PI * 700 * k / da)).ToArray();
        var uno = new StreamResampler(da, a).Process(x, x.Length);
        var pezzi = new List<float>(); var rs = new StreamResampler(da, a); var r = new Random(2);
        for (int at = 0; at < x.Length;) { int n = Math.Min(r.Next(0, 900), x.Length - at); pezzi.AddRange(rs.Process(x[at..(at + n)], n)); at += n; }
        Assert.InRange(pezzi.Count, uno.Length - 1, uno.Length + 1);
        for (int k = 0; k < Math.Min(uno.Length, pezzi.Count); k++) Assert.InRange(pezzi[k], uno[k] - 1e-4f, uno[k] + 1e-4f);
        // la nota passa intera e alla frequenza giusta
        double c = 0, s = 0; int m = uno.Length / 2;
        for (int k = m; k < uno.Length; k++) { double w = 2 * Math.PI * 700 * k / a; c += uno[k] * Math.Cos(w); s += uno[k] * Math.Sin(w); }
        Assert.InRange(2 * Math.Sqrt(c * c + s * s) / (uno.Length - m), 0.97, 1.03);
    }

    [Fact]
    public void Locatori_condivisi_ma_conteggi_separati()
    {
        var db = new LocatorDatabase();
        db.Add("IK1ABC", "JN45AA", LocatorSource.Call3); db.Add("IK1XYZ", "JN45AA", LocatorSource.Call3); db.Add("IK1ABC", "JN45AA", LocatorSource.Call3);
        db.Add("IK1ABC", "JN44BB", LocatorSource.VhfCsv);
        Assert.Equal(2, db.Lookup("IK1ABC").Candidates.Count); Assert.Equal(2, db.Lookup("IK1ABC").Candidates[0].Count);
        Assert.Equal(1, Assert.Single(db.Lookup("IK1XYZ").Candidates).Count);
        Assert.Equal(new[] { "IK1ABC", "IK1XYZ" }, db.CallsInLocator("JN45"));
    }
}
