// YA-CONTEST — GPL-3.0-or-later
// DeepCW (rete neurale di e04, porting di IZ0JNY in CWKey) dentro CwAudioDecoder: audio sintetico.
using Xunit;
using Xunit.Abstractions;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class DeepCwTests
{
    readonly ITestOutputHelper _out;
    public DeepCwTests(ITestOutputHelper output) => _out = output;

    static string Norm(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    static (string classic, string deep) Run(float[] x, int rate, double pitch)
    {
        using var dec = new CwAudioDecoder(pitch) { UseDeep = false };
        using var deep = new CwAudioDecoder(pitch) { UseDeep = true };
        Assert.True(deep.UseDeep);
        var a = new System.Text.StringBuilder(); var b = new System.Text.StringBuilder();
        int block = rate / 50; var buf = new float[block];
        for (int p = 0; p < x.Length; p += block)
        {
            int n = Math.Min(block, x.Length - p);
            Array.Copy(x, p, buf, 0, n);
            dec.Feed(buf, n, rate); deep.Feed(buf, n, rate);
            if ((p / block) % 5 == 0) { a.Append(dec.Poll()); b.Append(deep.Poll()); }
        }
        deep.FinishInput();
        a.Append(dec.Poll()); b.Append(deep.Poll());
        return (Norm(a.ToString()), Norm(b.ToString()));
    }

    [Fact]
    public void Disponibile_ConNet8()
    {
        Assert.True(CwAudioDecoder.DeepAvailable, CwAudioDecoder.DeepUnavailableReason);
        Assert.Equal("", CwAudioDecoder.DeepUnavailableReason);
    }

    [Theory]
    [InlineData(20, 0.05, 1)]   // segnale pulito
    [InlineData(25, 1.0, 1)]    // circa +2 dB in 500 Hz
    [InlineData(25, 2.0, 2)]    // circa −4 dB: il classico non copia
    [InlineData(30, 2.0, 3)]
    public void Decodifica_SegnaleDebole(int wpm, double noise, int seed)
    {
        const string msg = "CQ TEST IC8TEM";
        var x = CwTests.Synth(msg + " " + msg + " " + msg, wpm, 12000, noise: noise, seed: seed);
        var (classic, deep) = Run(x, 12000, 600);
        string want = msg + " " + msg + " " + msg;
        double cc = Cer(want, classic), cd = Cer(want, deep);
        _out.WriteLine($"classico «{classic}» errori {cc:P0}");
        _out.WriteLine($"DeepCW   «{deep}» errori {cd:P0}");
        if (noise <= 1.0) Assert.Contains("IC8TEM", deep);
        Assert.Contains("CQ TEST", deep);
        Assert.True(cd < 0.35, $"DeepCW: {cd:P0} di errori");
        Assert.True(cd <= cc, "DeepCW peggio del classico");
    }

    /// <summary>Errori per carattere: distanza di modifica / lunghezza del testo atteso.</summary>
    static double Cer(string want, string got)
    {
        var d = new int[want.Length + 1, got.Length + 1];
        for (int i = 0; i <= want.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= got.Length; j++) d[0, j] = j;
        for (int i = 1; i <= want.Length; i++)
            for (int j = 1; j <= got.Length; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (want[i - 1] == got[j - 1] ? 0 : 1));
        return Math.Min(1.0, (double)d[want.Length, got.Length] / want.Length);
    }

    [Fact]
    public void SoloRumore_PocheLettere()
    {
        var x = CwTests.Synth("", 20, 12000, amp: 0, noise: 1.0);
        var x2 = new float[x.Length * 10];
        for (int i = 0; i < x2.Length; i++) x2[i] = x[i % x.Length];   // circa 20 s
        var (_, deep) = Run(x2, 12000, 600);
        _out.WriteLine($"DeepCW su solo rumore: «{deep}»");
        Assert.True(deep.Replace(" ", "").Length <= 4, deep);
    }
}
