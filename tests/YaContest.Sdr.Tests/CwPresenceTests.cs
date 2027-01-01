// YA-CONTEST — GPL-3.0-or-later
using YaContest.Sdr;
using Xunit;

public class CwPresenceTests
{
    const double Rate = 96000; const int Size = 2048;

    static int Run(Action<float[], float[], Random> add, double seconds = 9)
    {
        var rnd = new Random(5); int n = (int)(Rate * seconds), seen = 0; var I = new float[n]; var Q = new float[n];
        for (int k = 0; k < n; k++) { double u = Math.Sqrt(-2 * Math.Log(1 - rnd.NextDouble())), a = 2 * Math.PI * rnd.NextDouble(); I[k] = (float)(u * Math.Cos(a)); Q[k] = (float)(u * Math.Sin(a)); }
        add(I, Q, rnd);
        double t = 0; var det = new CwPresence(); det.Seen += () => seen++;
        var sp = new IqSpectrum(Size) { Fast = (r, sr) => det.Push(r, 144_050_000, sr, 1000 + (long)(t * 1000)) };
        for (int k = 0; k + Size <= n; k += Size) { t = k / Rate; sp.Push(I[k..(k + Size)], Q[k..(k + Size)], Size, Rate); }
        return seen;
    }

    static void Tone(float[] I, float[] Q, double f, double amp, Func<double, bool> on)
    { for (int k = 0; k < I.Length; k++) if (on(k / Rate)) { double p = 2 * Math.PI * f * k / Rate; I[k] += (float)(amp * Math.Cos(p)); Q[k] += (float)(amp * Math.Sin(p)); } }

    static Func<double, bool> Morse(string s, double wpm)
    {
        var c = new System.Text.StringBuilder(); foreach (var x in s) c.Append(x == '.' ? "10" : x == '-' ? "1110" : x == ' ' ? "00" : "0000");
        var m = c.ToString(); return t => m[(int)(t / (1.2 / wpm)) % m.Length] == '1';
    }

    [Theory]
    [InlineData(18, 0.3)]
    [InlineData(25, 0.3)]
    [InlineData(32, 0.5)]
    public void Il_CW_si_vede(double wpm, double amp) => Assert.True(Run((i, q, _) => Tone(i, q, 7000, amp, Morse("-.-. --.- / -.. . / .. -.-. ---.. - . -- /", wpm))) > 0);

    [Fact]
    public void Rumore_portanti_e_digitali_no()
    {
        Assert.Equal(0, Run((i, q, _) => { }));
        Assert.Equal(0, Run((i, q, r) => { Tone(i, q, 20000, 2, _ => true); for (int s = 0; s < 20; s++) Tone(i, q, -15000 + 2600 * r.NextDouble(), 0.3, _ => true); }));
    }

    [Fact]
    public void Una_voce_non_e_CW() => Assert.Equal(0, Run((i, q, _) => SsbPresenceTests.Voice(i, q, 10000, 1, 3)));
}
