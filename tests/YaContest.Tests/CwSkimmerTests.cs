// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW sull'IQ dell'SDR: IQ sintetico con più portanti manipolate e rumore, senza SDR.
using Xunit;
using Xunit.Abstractions;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class CwSkimmerTests
{
    readonly ITestOutputHelper _out;
    public CwSkimmerTests(ITestOutputHelper output) => _out = output;

    /// <summary>IQ a <paramref name="rate"/> con portanti CW (offset Hz, testo, WPM, ampiezza, partenza s) e rumore gaussiano.</summary>
    internal static (float[] I, float[] Q) SynthIq(double rate, double seconds, (double OffsetHz, string Text, double Wpm, double Amp, double Start)[] tones,
                                                   double noise = 0.01, int seed = 7)
    {
        int n = (int)(rate * seconds);
        var i = new float[n]; var q = new float[n];
        var rnd = new Random(seed);
        var keys = tones.Select(t => new MorseKeying(t.Text, t.Wpm, 1.2)).ToArray();
        for (int k = 0; k < n; k++)
        {
            double u1 = 1 - rnd.NextDouble(), u2 = rnd.NextDouble(), r = noise * Math.Sqrt(-2 * Math.Log(u1));
            i[k] = (float)(r * Math.Cos(2 * Math.PI * u2)); q[k] = (float)(r * Math.Sin(2 * Math.PI * u2));
        }
        for (int t = 0; t < tones.Length; t++)
        {
            var (off, _, _, amp, start) = tones[t];
            double ph = rnd.NextDouble() * 2 * Math.PI, dph = 2 * Math.PI * off / rate;
            for (int k = 0; k < n; k++)
            {
                double e = keys[t].Envelope(k / rate, start);
                if (e > 0) { i[k] += (float)(amp * e * Math.Cos(ph)); q[k] += (float)(amp * e * Math.Sin(ph)); }
                ph += dph; if (ph > Math.PI) ph -= 2 * Math.PI;
            }
        }
        return (i, q);
    }

    static List<SkimmerSpot> Run(CwSkimmer sk, float[] i, float[] q)
    {
        var spots = new List<SkimmerSpot>();
        sk.Spot += s => spots.Add(s);
        const int blk = 4096;
        var bi = new float[blk]; var bq = new float[blk];
        for (int p = 0; p < i.Length; p += blk)
        {
            int m = Math.Min(blk, i.Length - p);
            Array.Copy(i, p, bi, 0, m); Array.Copy(q, p, bq, 0, m);
            sk.Push(bi, bq, m);
        }
        return spots;
    }

    [Fact]
    public void Three_carriers_give_calls_frequencies_and_beacon()
    {
        const double rate = 192000;
        var tones = new[]
        {
            (-41250.0, "CQ TEST IK1ABC IK1ABC JN45", 24.0, 0.010, 0.3),
            (12300.0, "VVV DE IQ8BB/B IQ8BB/B JN70MF", 16.0, 0.006, 1.1),
            (57800.0, "TEST OE3XYZ OE3XYZ JN88EF", 32.0, 0.004, 0.7),
        };
        var (i, q) = SynthIq(rate, 40, tones);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        using var sk = new CwSkimmer(rate, maxChannels: 8, minSnrDb: 10, threaded: false);
        var spots = Run(sk, i, q);
        sw.Stop();
        _out.WriteLine($"FFT {sk.FftSize}, bin {sk.BinHz:0.0} Hz, passo {sk.TickMs:0.00} ms, {sw.ElapsedMilliseconds} ms per 40 s di IQ");
        foreach (var c in sk.Channels()) _out.WriteLine($"canale {c.OffsetHz:0} Hz {c.SnrDb:0} dB {c.Wpm:0} wpm: {c.Text}");
        foreach (var s in spots) _out.WriteLine($"spot {s.OffsetHz:0} Hz {s.Call} {s.Locator} beacon={s.Beacon} {s.Wpm} wpm {s.SnrDb} dB");

        var ik = spots.FirstOrDefault(s => s.Call == "IK1ABC");
        Assert.NotNull(ik);
        Assert.InRange(ik!.OffsetHz, -41250 - 30, -41250 + 30);
        Assert.False(ik.Beacon);
        Assert.InRange(ik.Wpm, 20, 28);
        Assert.Contains(spots, s => s.Call == "IK1ABC" && s.Locator == "JN45");

        var bcn = spots.FirstOrDefault(s => s.Call == "IQ8BB/B");
        Assert.NotNull(bcn);
        Assert.True(bcn!.Beacon);
        Assert.InRange(bcn.OffsetHz, 12300 - 30, 12300 + 30);
        Assert.Contains(spots, s => s.Call == "IQ8BB/B" && s.Locator == "JN70MF");

        var oe = spots.FirstOrDefault(s => s.Call == "OE3XYZ");
        Assert.NotNull(oe);
        Assert.InRange(oe!.OffsetHz, 57800 - 30, 57800 + 30);

        // niente nominativi inventati
        Assert.All(spots, s => Assert.Contains(s.Call, new[] { "IK1ABC", "IQ8BB/B", "OE3XYZ" }));
        // abbastanza leggero da stare molto sotto il tempo reale
        Assert.True(sw.Elapsed.TotalSeconds < 20, $"troppo lento: {sw.Elapsed.TotalSeconds:0.0} s");
    }

    /// <summary>Un collegamento di cui si sente un corrispondente solo, senza CQ: escono lo stesso i nominativi.</summary>
    [Fact]
    public void Hears_calls_inside_a_qso()
    {
        const double rate = 96000;
        var (i, q) = SynthIq(rate, 22, new[] { (9000.0, "R TU IK1ABC 599012 JN61GV   TU 73 DE IZ0JNY", 26.0, 0.01, 0.2), (-20000.0, "CQ TEST OE3XYZ OE3XYZ", 24.0, 0.01, 0.4) });
        using var sk = new CwSkimmer(rate, 8, 10, threaded: false);
        var spots = Run(sk, i, q);
        foreach (var s in spots) _out.WriteLine($"{s.Call} {s.Locator} CQ={s.Calling} letto una volta={s.Weak}");
        Assert.Contains(spots, s => s.Call == "IK1ABC" && s.Weak && !s.Calling && s.Locator == "");
        Assert.Contains(spots, s => s.Call == "IZ0JNY" && !s.Weak && !s.Calling);
        Assert.Contains(spots, s => s.Call == "OE3XYZ" && s.Calling);
    }

    [Fact]
    public void Noise_alone_gives_no_spots()
    {
        const double rate = 192000;
        var (i, q) = SynthIq(rate, 20, Array.Empty<(double, string, double, double, double)>(), seed: 3);
        using var sk = new CwSkimmer(rate, 12, 10, threaded: false);
        var spots = Run(sk, i, q);
        Assert.Empty(spots);
    }

    [Fact]
    public void Threaded_skimmer_delivers_spots()
    {
        const double rate = 96000;
        var (i, q) = SynthIq(rate, 25, new[] { (8000.0, "CQ TEST IK1ABC IK1ABC JN45", 26.0, 0.01, 0.2) });
        using var sk = new CwSkimmer(rate, 4, 10, threaded: true);
        var got = new List<SkimmerSpot>();
        sk.Spot += s => { lock (got) got.Add(s); };
        for (int p = 0; p < i.Length; p += 8192)
        {
            int m = Math.Min(8192, i.Length - p);
            sk.Push(i[p..(p + m)], q[p..(p + m)], m);
            // più veloce del tempo reale, ma senza superare l'arretrato che lo skimmer butta (PC carico durante i test)
            for (int w = 0; w < 2000 && sk.QueuedBlocks > 4; w++) Thread.Sleep(1);
        }
        for (int t = 0; t < 100; t++) { lock (got) if (got.Any(s => s.Call == "IK1ABC")) break; Thread.Sleep(50); }
        lock (got) Assert.Contains(got, s => s.Call == "IK1ABC");
    }

    [Theory]
    [InlineData("IK1ABC", true)]
    [InlineData("IQ8BB/B", true)]
    [InlineData("I3ABC/P", true)]
    [InlineData("JN45", false)]
    [InlineData("JN45FX", false)]
    [InlineData("5NN", false)]
    [InlineData("TEST", false)]
    [InlineData("EE5", false)]
    public void Call_shapes(string w, bool call) => Assert.Equal(call, SkimmerCalls.IsCall(w));

    [Fact]
    public void Calls_need_repeat_or_context()
    {
        var c = new SkimmerCalls();
        Assert.Empty(c.AddWord("TU"));
        var r = c.AddWord("IK2XYZ");           // una volta sola, senza CQ/DE prima: solo se chi lo riceve lo conosce
        Assert.True(Assert.Single(r).Weak);
        Assert.Empty(c.AddWord("5NN"));
        r = c.AddWord("IK2XYZ");
        Assert.False(Assert.Single(r).Weak);
        Assert.False(r[0].Calling);
        Assert.Equal("IK2XYZ", r[0].Call);
        Assert.Equal("", r[0].Locator);
        r = c.AddWord("JN54AB");               // il locatore arriva dopo: si segnala di nuovo con il locatore
        Assert.Single(r);
        Assert.Equal("JN54AB", r[0].Locator);
        Assert.Empty(c.AddWord("IK2XYZ"));     // già segnalato

        var d = new SkimmerCalls();
        d.AddWord("CQ");
        r = d.AddWord("I8ABC/B");
        Assert.Single(r);
        Assert.True(r[0].Beacon);
        Assert.False(r[0].Repeated);           // solo dopo CQ
        d.AddWord("JN70MF");
        r = d.AddWord("I8ABC/B");
        Assert.Single(r);                      // ora ripetuto (e con il locatore)
        Assert.True(r[0].Repeated);
        Assert.Equal("JN70MF", r[0].Locator);
        Assert.Empty(new SkimmerCalls().AddWord("I*ABC"));
    }

    static List<SkimmedCall> Words(string text)
    {
        var c = new SkimmerCalls();
        return text.Split(' ').SelectMany(w => c.AddWord(w)).ToList();
    }

    [Theory]
    [InlineData("CQ TEST IZ0JNY IZ0JNY TEST", "IZ0JNY", true)]
    [InlineData("CQ CQ DE IZ0JNY IZ0JNY K", "IZ0JNY", true)]
    [InlineData("IZ0JNY TEST", "IZ0JNY", true)]
    [InlineData("QRZ DE IZ0JNY", "IZ0JNY", true)]
    [InlineData("IK1ABC DE IZ0JNY 599 012 JN61", "IZ0JNY", false)]
    [InlineData("IK1ABC 599012 JN61GV", "IK1ABC", false)]           // si sente solo uno dei due
    [InlineData("R TU 599045 JN45FX DE IK1ABC", "IK1ABC", false)]
    public void Tells_who_calls_from_who_is_in_a_qso(string text, string call, bool calling) =>
        Assert.Equal(calling, Words(text).Last(x => x.Call == call).Calling);

    [Fact]
    public void Single_unsigned_call_is_reported_as_weak_and_then_confirmed()
    {
        var one = Assert.Single(Words("IK1ABC 599012 JN61GV"));       // il locatore è di chi trasmette, non di IK1ABC
        Assert.True(one.Weak); Assert.False(one.Repeated); Assert.Equal("", one.Locator);
        var two = Words("IK1ABC DE IZ0JNY 599012");
        Assert.True(two.Single(x => x.Call == "IK1ABC").Weak); Assert.False(two.Single(x => x.Call == "IZ0JNY").Weak);
        Assert.Empty(Words("K1A 599 001"));                            // troppo corto per una lettura sola
        // prima dentro un collegamento, poi si mette a chiamare
        var later = Words("TU IK1ABC 73 CQ IK1ABC");
        Assert.Equal(new[] { false, true }, later.Select(x => x.Calling));
    }
}
