using YaContest.Core.Model;
using YaContest.Radio.Audio;
using Xunit;

namespace YaContest.Tests;

/// <summary>Riduzione del rumore in SSB (RNNoise via native/rnnoise): ritardo, miscela, modi.</summary>
public class DenoiserTests
{
    const int Rate = 48000, Delay = 959;   // 2 trame da 480 meno 1

    static float[] Noise(int n, float amp, int seed = 3)
    {
        var r = new Random(seed); var x = new float[n];
        for (int i = 0; i < n; i++) x[i] = amp * (float)(r.NextDouble() * 2 - 1);
        return x;
    }
    /// <summary>Rumore bianco filtrato 300–2700 Hz (due passa-alto e due passa-basso del 2° ordine, RBJ).</summary>
    static float[] BandNoise(int n, float amp)
    {
        var x = Noise(n, amp);
        foreach (var (f, hp) in new[] { (300.0, true), (300.0, true), (2700.0, false), (2700.0, false) })
        {
            double w = 2 * Math.PI * f / Rate, c = Math.Cos(w), al = Math.Sin(w) / (2 * 0.7071);
            double b0 = hp ? (1 + c) / 2 : (1 - c) / 2, b1 = hp ? -(1 + c) : 1 - c, b2 = b0, a0 = 1 + al, a1 = -2 * c, a2 = 1 - al;
            double x1 = 0, x2 = 0, y1 = 0, y2 = 0;
            for (int i = 0; i < n; i++)
            {
                double y = (b0 * x[i] + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2) / a0;
                x2 = x1; x1 = x[i]; y2 = y1; y1 = y; x[i] = (float)y;
            }
        }
        return x;
    }
    static double Rms(float[] x, int from) { double s = 0; for (int i = from; i < x.Length; i++) s += x[i] * (double)x[i]; return Math.Sqrt(s / (x.Length - from)); }
    static double Db(double a, double b) => 20 * Math.Log10(a / b);

    static float[] Run(float[] x, bool active, int mix)
    {
        using var d = new Denoiser { Active = active, MixPercent = mix };
        var y = new float[x.Length];
        d.Process(x, y, x.Length);
        return y;
    }

    [Fact]
    public void Spenta_passa_l_audio_identico_in_ritardo_di_due_trame()
    {
        var x = new float[Rate * 2];
        for (int i = 0; i < x.Length; i++) x[i] = 0.3f * MathF.Sin(2 * MathF.PI * 1000 * i / Rate);
        var y = Run(x, active: false, mix: 100);
        for (int i = Delay + 480; i < x.Length; i++) Assert.Equal(x[i - Delay], y[i], 6);
    }

    [Theory]
    [InlineData(100, -12, -40)]   // solo rete: il soffio sparisce (misurato −17 dB)
    [InlineData(70, -6, -12)]     // 30 % di originale: al massimo −10,5 dB
    [InlineData(50, -4, -6.5)]    // metà e metà: al massimo −6 dB
    public void Il_soffio_si_abbassa_secondo_la_miscela(int mix, double atMost, double atLeast)
    {
        var x = Noise(Rate * 6, 0.1f);
        var y = Run(x, active: true, mix);
        var db = Db(Rms(y, Rate * 2), Rms(x, Rate * 2));
        Assert.InRange(db, atLeast, atMost);
    }

    [Fact]
    public void In_CW_la_rete_cancellerebbe_la_nota_per_questo_lavora_solo_in_fonia()
    {
        // nota fissa a 700 Hz (come una portante RTTY o un tratto di CW) nel soffio di un ricevitore SSB
        // (300–2700 Hz): la rete la scambia per rumore e la toglie quasi tutta. Con altri livelli il risultato
        // cambia molto (da 0 a −50 dB): imprevedibile, quindi in CW, RTTY e digitali l'audio passa com'è.
        var x = BandNoise(Rate * 4, 0.1f);
        for (int i = 0; i < x.Length; i++) x[i] += 0.3f * MathF.Sin(2 * MathF.PI * 700 * i / Rate);
        var db = Db(Rms(Run(x, true, 100), Rate), Rms(x, Rate));
        Assert.True(db < -10, $"{db:0.0} dB");
        Assert.False(Denoiser.IsVoiceMode(Mode.CW));
        Assert.False(Denoiser.IsVoiceMode(Mode.RTTY));
        Assert.False(Denoiser.IsVoiceMode(Mode.FT8));
        Assert.True(Denoiser.IsVoiceMode(Mode.SSB));
        Assert.True(Denoiser.IsVoiceMode(Mode.AM));
        Assert.True(Denoiser.IsVoiceMode(Mode.FM));
    }

    [Fact]
    public void Statistiche_della_CPU()
    {
        using var d = new Denoiser { Active = true, MixPercent = 100 };
        var x = Noise(Rate * 2, 0.05f); var y = new float[x.Length];
        d.Process(x, y, x.Length);
        var st = d.Stats;
        Assert.Equal(200, st.Frames);
        Assert.True(st.AvgUs > 0 && st.CpuPct > 0 && st.CpuPct < 50, $"{st.AvgUs} µs, {st.CpuPct} %");
        Assert.Contains("RNNoise", Denoiser.Version);
    }
}
