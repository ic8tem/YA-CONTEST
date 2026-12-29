// YA-CONTEST — GPL-3.0-or-later
// Skimmer audio (banda passante del ricevitore) e nominativi dal testo sporco del decodificatore CW.
using Xunit;
using Xunit.Abstractions;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class AudioSkimmerTests
{
    readonly ITestOutputHelper _out;
    public AudioSkimmerTests(ITestOutputHelper output) => _out = output;

    /// <summary>Audio reale a <paramref name="rate"/> con più CW (nota Hz, testo, WPM, ampiezza, partenza s) e rumore gaussiano.</summary>
    internal static float[] SynthAudio(int rate, double seconds, (double Hz, string Text, double Wpm, double Amp, double Start)[] tones, double noise = 0.02, int seed = 11)
    {
        int n = (int)(rate * seconds);
        var x = new float[n];
        var rnd = new Random(seed);
        for (int k = 0; k < n; k++)
        {
            double u1 = 1 - rnd.NextDouble(), u2 = rnd.NextDouble();
            x[k] = (float)(noise * Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2));
        }
        foreach (var (hz, text, wpm, amp, start) in tones)
        {
            var key = new MorseKeying(text, wpm, 1.2);
            double ph = rnd.NextDouble() * 2 * Math.PI, dph = 2 * Math.PI * hz / rate;
            for (int k = 0; k < n; k++)
            {
                double e = key.Envelope(k / (double)rate, start);
                if (e > 0) x[k] += (float)(amp * e * Math.Sin(ph));
                ph += dph; if (ph > Math.PI) ph -= 2 * Math.PI;
            }
        }
        return x;
    }

    static readonly (double, string, double, double, double)[] Three =
    {
        (450.0, "CQ TEST W3RJ W3RJ", 22.0, 0.10, 0.2),
        (800.0, "TEST IZ0JNY IZ0JNY", 28.0, 0.07, 0.9),
        (1900.0, "CQ CQ DL1ABC", 18.0, 0.05, 0.5),
    };

    List<SkimmerSpot> Run(int rate, float[] x, CwSkimmer sk)
    {
        var spots = new List<SkimmerSpot>();
        sk.Spot += s => spots.Add(s);
        int blk = rate / 10;
        var b = new float[blk];
        for (int p = 0; p < x.Length; p += blk)
        {
            int m = Math.Min(blk, x.Length - p);
            Array.Copy(x, p, b, 0, m);
            sk.PushAudio(b, m, rate);
        }
        foreach (var c in sk.Channels()) _out.WriteLine($"canale {c.OffsetHz:0} Hz {c.SnrDb:0} dB {c.Wpm:0} wpm: {c.Text}");
        foreach (var s in spots) _out.WriteLine($"spot {s.OffsetHz:0} Hz {s.Call} ({s.Why}) {s.Wpm} wpm {s.SnrDb} dB rip={s.Repeated}");
        return spots;
    }

    [Theory]
    [InlineData(12000)]
    [InlineData(48000)]
    public void Three_cw_signals_in_the_passband(int rate)
    {
        var x = SynthAudio(rate, 40, Three);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        using var sk = CwSkimmer.ForAudio(8000, maxChannels: 8, minSnrDb: 10, threaded: false);
        var spots = Run(rate, x, sk);
        sw.Stop();
        _out.WriteLine($"FFT {sk.FftSize}, bin {sk.BinHz:0.0} Hz, passo {sk.TickMs:0.00} ms, {sw.ElapsedMilliseconds} ms per 40 s di audio a {rate} Hz");

        void Has(string call, double hz)
        {
            var s = spots.FirstOrDefault(s => s.Call == call);
            Assert.True(s != null, $"manca {call}");
            Assert.InRange(s!.OffsetHz, hz - 30, hz + 30);
        }
        Has("W3RJ", 450); Has("IZ0JNY", 800); Has("DL1ABC", 1900);
        Assert.Contains(spots, s => s.Call == "DL1ABC" && s.Why == "CQ");
        // la prima chiamata può arrivare prima che il canale si apra: allora vale la ripetizione
        Assert.Contains(spots, s => s.Call == "IZ0JNY" && s.Why is "TEST" or "ripetuto");
        var w3 = spots.First(s => s.Call == "W3RJ");
        Assert.InRange(w3.Wpm, 18, 26);
        Assert.All(spots, s => Assert.Contains(s.Call, new[] { "W3RJ", "IZ0JNY", "DL1ABC" }));
        Assert.True(sw.Elapsed.TotalSeconds < 10, $"troppo lento: {sw.Elapsed.TotalSeconds:0.0} s");
    }

    [Fact]
    public void Two_signals_70_Hz_apart_and_a_fast_one()
    {
        var x = SynthAudio(12000, 40, new[]
        {
            (450.0, "CQ TEST W3RJ W3RJ", 22.0, 0.015, 0.2),
            (520.0, "TEST IZ0JNY IZ0JNY", 28.0, 0.015, 0.9),
            (1500.0, "CQ CQ DL1ABC", 38.0, 0.015, 0.5),
        });
        using var sk = CwSkimmer.ForAudio(8000, 8, 10, threaded: false);
        var spots = Run(12000, x, sk);
        Assert.Contains(spots, s => s.Call == "W3RJ" && Math.Abs(s.OffsetHz - 450) <= 15);
        Assert.Contains(spots, s => s.Call == "IZ0JNY" && Math.Abs(s.OffsetHz - 520) <= 15);
        Assert.Contains(spots, s => s.Call == "DL1ABC" && Math.Abs(s.OffsetHz - 1500) <= 15);
        Assert.All(spots, s => Assert.Contains(s.Call, new[] { "W3RJ", "IZ0JNY", "DL1ABC" }));
    }

    [Fact]
    public void Noise_alone_gives_no_spots()
    {
        var x = SynthAudio(12000, 20, Array.Empty<(double, string, double, double, double)>(), seed: 5);
        using var sk = CwSkimmer.ForAudio(8000, 8, 10, threaded: false);
        Assert.Empty(Run(12000, x, sk));
    }

    [Fact]
    public void Threaded_audio_skimmer_resamples_and_delivers()
    {
        const int rate = 48000;
        var x = SynthAudio(rate, 20, new[] { (700.0, "CQ TEST W3RJ W3RJ", 24.0, 0.1, 0.2) });
        using var sk = CwSkimmer.ForAudio(8000, 4, 10, threaded: true);
        var got = new List<SkimmerSpot>();
        sk.Spot += s => { lock (got) got.Add(s); };
        for (int p = 0; p < x.Length; p += 4800)
        {
            int m = Math.Min(4800, x.Length - p);
            sk.PushAudio(x[p..(p + m)], m, rate);
            for (int w = 0; w < 2000 && sk.QueuedBlocks > 4; w++) Thread.Sleep(1);
        }
        for (int t = 0; t < 100; t++) { lock (got) if (got.Any(s => s.Call == "W3RJ")) break; Thread.Sleep(50); }
        lock (got)
        {
            var s = got.FirstOrDefault(s => s.Call == "W3RJ");
            Assert.NotNull(s);
            Assert.InRange(s!.OffsetHz, 670, 730);
        }
    }

    [Fact]
    public void Garbled_text_from_the_decoder_gives_the_call()
    {
        var p = new CwCallPicker();
        var got = p.AddText("CQCQW3RJ W3R J W3RJ ");
        Assert.Single(got);
        Assert.Equal("W3RJ", got[0].Call);
        Assert.Equal("CQ", got[0].Why);
        Assert.Empty(p.AddText("W3RJ "));   // già segnalato
        Assert.Equal(new[] { "W3RJ" }, p.Recognized);
    }

    [Fact]
    public void Real_decoder_text_from_the_report()
    {
        // testo decodificato da IC8TEM a 7019 kHz (W3RJ in CQ, segnale debole): W3RJ e nient'altro
        var p = new CwCallPicker();
        var got = p.AddText("CQ CQW MRJWSARJ N W3RJ W3R T RZ CQCQ CQWI RJ W3RJ CQCQW3RJ W3R J ");
        Assert.Equal(new[] { "W3RJ" }, got.Select(g => g.Call).ToArray());
        Assert.Equal("ripetuto", got[0].Why);   // la seconda volta arriva prima di «CQCQW3RJ»
    }

    [Fact]
    public void Picker_uses_the_databases()
    {
        var db = new HashSet<string> { "IZ0JNY", "DL1ABC" };
        Func<string, bool?> known = c => db.Contains(c);
        // nel database: basta la parola dopo TEST
        var p = new CwCallPicker { Known = known };
        Assert.Contains(p.AddText("TEST IZ0JNY "), g => g.Call == "IZ0JNY" && g.Known == true);
        // spezzato: «IZ0 JNY» si ricompone
        p = new CwCallPicker { Known = known };
        p.AddText("CQ IZ0 JNY ");
        Assert.Equal(new[] { "IZ0JNY" }, p.Recognized);
        // sconosciuto ai database: una volta dopo CQ non basta, ripetuto dopo CQ sì
        p = new CwCallPicker { Known = known };
        Assert.Empty(p.AddText("CQ K9XYZ "));
        Assert.Contains(p.AddText("K9XYZ "), g => g.Call == "K9XYZ" && g.Known == false);
        // CQ7ABC (Portogallo) non si spezza
        Assert.Equal(("CQ7ABC", ""), CwCallPicker.StripContext("CQ7ABC"));
        Assert.Equal(("DL1ABC", "TEST"), CwCallPicker.StripContext("TESTDL1ABC"));
        Assert.True(CwCallPicker.IsContextWord("CQCQ"));
        Assert.True(CwCallPicker.IsContextWord("CQTEST"));
        Assert.False(CwCallPicker.IsContextWord("CQW"));
    }
}
