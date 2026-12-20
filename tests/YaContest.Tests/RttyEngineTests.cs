using System.Text;
using YaContest.Rtty;
using Xunit;

namespace YaContest.Tests;

public class RttyEngineTests
{
    const int Rate = 12000;

    static float[] Signal(double mark, string text, int seed = 1)
    {
        var s = RttyEngine.TxAfsk(text, Rate, mark, mark + 170);
        var rnd = new Random(seed);
        var o = new float[s.Length + Rate];   // un secondo di coda per svuotare i decoder
        for (int i = 0; i < o.Length; i++) o[i] = (i < s.Length ? 0.5f * s[i] : 0) + (float)(0.05 * (rnd.NextDouble() * 2 - 1));
        return o;
    }

    static (string a, string b, RttyStatus st) Decode(float[] x, RttyFlags flags, double mark = 2125)
    {
        using var e = new RttyEngine(Rate, mark, mark + 170, 45.45, RttyDecoders.A | RttyDecoders.B, flags);
        var a = new StringBuilder(); var b = new StringBuilder();
        e.CharReceived += c => (c.Decoder == RttyDecoderId.A ? a : b).Append(c.Ch);
        RttyStatus st = default;
        for (int i = 0; i < x.Length; i += 600) { e.Process(x[i..Math.Min(x.Length, i + 600)], Math.Min(600, x.Length - i)); e.Poll(); if (i == x.Length / 2 / 600 * 600) st = e.Status; }
        return (a.ToString(), b.ToString(), st);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Decodifica_con_e_senza_ATC(bool atc)
    {
        var flags = RttyFlags.Afc | RttyFlags.UnshiftOnSpace | (atc ? RttyFlags.None : RttyFlags.NoAtc);
        var (a, b, _) = Decode(Signal(2125, "CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST "), flags);
        Assert.True(a.Contains("IC8TEM"), $"A: [{a}] B: [{b}]");
        Assert.Contains("IC8TEM", b);
    }

    [Fact]
    public void Segno_AFC_positivo_verso_il_mark()
    {
        // segnale 30 Hz più alto della sintonia: con mark sotto lo space il motore dà CentreHz negativo
        var (_, _, st) = Decode(Signal(2155, "RYRYRYRYRY CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST "), RttyFlags.Afc | RttyFlags.UnshiftOnSpace);
        Assert.True(st.CentreHz < -10, $"CentreHz {st.CentreHz}");
    }
}
