// YA-CONTEST — GPL-3.0-or-later
// Skimmer RTTY sull'I/Q e skimmer CW dallo scopio, con segnali sintetici.
using Xunit;
using Xunit.Abstractions;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class RttySkimmerTests
{
    readonly ITestOutputHelper _out;
    public RttySkimmerTests(ITestOutputHelper o) => _out = o;

    static (float[] I, float[] Q) Fsk(double rate, double sec, (double MarkHz, string Text, double Amp)[] sig, double noise = 0.01, bool inv = false)
    {
        var (i, q) = CwSkimmerTests.SynthIq(rate, sec, Array.Empty<(double, string, double, double, double)>(), noise);
        foreach (var (mark, text, amp) in sig)
        {
            var key = new RttyKeying(text); double ph = 0;
            for (int k = 0; k < i.Length; k++)
            {
                ph += 2 * Math.PI * (key.Mark(k / rate) ? mark : mark + (inv ? 170 : -170)) / rate; if (ph > Math.PI) ph -= 2 * Math.PI; else if (ph < -Math.PI) ph += 2 * Math.PI;
                i[k] += (float)(amp * Math.Cos(ph)); q[k] += (float)(amp * Math.Sin(ph));
            }
        }
        return (i, q);
    }

    List<SkimmerSpot> Run(RttySkimmer sk, float[] i, float[] q)
    {
        var l = new List<SkimmerSpot>(); sk.Spot += l.Add;
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (int p = 0; p < i.Length; p += 8192) { int m = Math.Min(8192, i.Length - p); sk.Push(i[p..(p + m)], q[p..(p + m)], m); }
        _out.WriteLine($"{sk.SampleRate} S/s: {sw.ElapsedMilliseconds} ms per {i.Length / sk.SampleRate:0} s");
        foreach (var c in sk.Channels()) _out.WriteLine($"canale {c.OffsetHz:0} Hz {c.SnrDb:0} dB: {c.Text}");
        foreach (var s in l) _out.WriteLine($"spot {s.OffsetHz:0} {s.Call} CQ={s.Calling} una volta={s.Weak} {s.SnrDb} dB");
        return l;
    }

    [Theory]
    [InlineData(48000)]
    [InlineData(192000)]
    [InlineData(480000)]
    public void Trova_le_stazioni_rtty(double rate)
    {
        double k = rate / 48000;
        var (i, q) = Fsk(rate, 25, new[] { (-6000.0 * k, "CQ TEST IK1ABC IK1ABC CQ", 0.02), (5000.0 * k, "TEST OE3XYZ OE3XYZ TEST", 0.008), (5400.0 * k, "DL1ABC 599 14 14 DE S51DX S51DX", 0.02) });
        using var sk = new RttySkimmer(rate, 8, 8, threaded: false);
        var l = Run(sk, i, q);
        foreach (var (call, f) in new[] { ("IK1ABC", -6000 * k), ("OE3XYZ", 5000 * k), ("S51DX", 5400 * k) })
            Assert.Contains(l, s => s.Call == call && !s.Weak && Math.Abs(s.OffsetHz - f) < 25);
        Assert.All(l.Where(s => !s.Weak), s => Assert.Contains(s.Call, new[] { "IK1ABC", "OE3XYZ", "S51DX", "DL1ABC" }));
    }

    [Fact]
    public void Spettro_capovolto()
    {
        var (i, q) = Fsk(96000, 20, new[] { (9000.0, "CQ TEST IK1ABC IK1ABC CQ", 0.02) }, inv: true);
        using var sk = new RttySkimmer(96000, 8, 8, threaded: false, inverted: true);
        Assert.Contains(Run(sk, i, q), s => s.Call == "IK1ABC" && Math.Abs(s.OffsetHz - 9000) < 25);
    }

    [Fact]
    public void Rumore_e_cw_non_danno_spot_rtty()
    {
        var (i, q) = CwSkimmerTests.SynthIq(96000, 25, new[] { (7000.0, "CQ TEST IK1ABC IK1ABC", 28.0, 0.02, 0.1), (7170.0, "TEST OE3XYZ OE3XYZ", 30.0, 0.02, 0.1), (-9000.0, "CQ CQ DE DL1ABC DL1ABC", 24.0, 0.02, 0.5) });
        using var sk = new RttySkimmer(96000, 8, 8, threaded: false);
        Assert.Empty(Run(sk, i, q).Where(s => !s.Weak));
    }

    /// <summary>Righe dello scopio: 475 punti su 50 kHz, arrivo irregolare; ogni riga media l'inviluppo su mezzo periodo.</summary>
    (List<SkimmerSpot> Spots, double Max) Scope(double wpm, double lps, bool deep = false)
    {
        using var sk = ScopeCwSkimmer.Create(deep); Assert.Equal(deep, sk.Deep); var l = new List<SkimmerSpot>(); sk.Spot += s => { lock (l) l.Add(s); };
        var key = new MorseKeying("CQ TEST IK1ABC IK1ABC", wpm, 1.2); var rnd = new Random(4);
        const long lo = 14000000, hi = 14050000; const int n = 475; int at = (int)((14021000 - lo) / (double)(hi - lo) * n);
        for (int k = 0; k < 90 * lps; k++)
        {
            double t = k / lps, e = 0; for (int j = 0; j < 8; j++) e += key.Envelope(t + j / 16.0 / lps) / 8;
            var b = new byte[n];
            for (int j = 0; j < n; j++) b[j] = (byte)(30 + rnd.Next(14));
            double s = Math.Max(0, 120 + 20 * Math.Log10(e + 1e-4) * 255 / 80);
            for (int d = -1; d <= 1; d++) b[at + d] = (byte)Math.Max(b[at + d], s - 45 * Math.Abs(d));
            sk.Push(lo, hi, b, t * 1000 + rnd.NextDouble() * 12);
            while (sk.Pending > 500) Thread.Sleep(2);
        }
        while (sk.Pending > 0) Thread.Sleep(5);
        if (deep) Thread.Sleep(300);
        foreach (var c in sk.Channels()) _out.WriteLine($"{wpm} WPM, {lps} righe/s: {c.OffsetHz:0} Hz {c.Wpm:0} wpm {c.Text}");
        return (l, sk.MaxWpm);
    }

    [Theory]
    [InlineData(12, 25)]
    [InlineData(20, 40)]
    [InlineData(28, 50)]
    public void Scopio_legge_il_cw_se_le_righe_bastano(double wpm, double lps)
    {
        var (l, max) = Scope(wpm, lps);
        Assert.InRange(max, 0.6 * lps * 0.95, 0.6 * lps * 1.05);
        Assert.Contains(l, s => s.Call == "IK1ABC" && !s.Weak && Math.Abs(s.OffsetHz - 14021000) < 110);
        Assert.All(l.Where(s => !s.Weak), s => Assert.Equal("IK1ABC", s.Call));
    }

    [Fact]
    public void Scopio_troppo_lento_non_inventa_nominativi() => Assert.Empty(Scope(30, 15).Spots.Where(s => !s.Weak));

    /// <summary>Con la rete DeepCW: velocità in WPM circa pari alle righe al secondo, quasi il doppio di prima.</summary>
    [Theory]
    [InlineData(20, 20)]
    [InlineData(25, 25)]
    [InlineData(30, 30)]
    public void Scopio_con_la_rete_legge_piu_veloce(double wpm, double lps)
    {
        var (l, max) = Scope(wpm, lps, true);
        Assert.InRange(max, 1.1 * lps * 0.95, 1.1 * lps * 1.05);
        Assert.Contains(l, s => s.Call == "IK1ABC" && !s.Weak && Math.Abs(s.OffsetHz - 14021000) < 110);
        Assert.All(l.Where(s => !s.Weak), s => Assert.Equal("IK1ABC", s.Call));
    }

    [Theory]
    [InlineData(30, 15)]
    [InlineData(35, 20)]
    public void Scopio_con_la_rete_troppo_lento_non_inventa_nominativi(double wpm, double lps) => Assert.Empty(Scope(wpm, lps, true).Spots.Where(s => !s.Weak));
}
