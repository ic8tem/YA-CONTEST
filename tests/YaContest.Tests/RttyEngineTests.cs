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

    static (string a, string b, RttyStatus st) Decode(float[] x, RttyFlags flags, double mark = 2125, RttyTone mute = RttyTone.None)
    {
        using var e = new RttyEngine(Rate, mark, mark + 170, 45.45, RttyDecoders.A | RttyDecoders.B, flags);
        e.MuteTone(mute);
        Assert.Equal(mute, e.MutedTone);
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

    /// <summary>Portante forte (QRM) fissa sopra un tono: il tono è sempre «acceso».</summary>
    static float[] WithCarrier(float[] x, double hz, float amp)
    {
        var o = (float[])x.Clone();
        for (int i = 0; i < o.Length; i++) o[i] += amp * (float)Math.Sin(2 * Math.PI * hz * i / Rate);
        return o;
    }

    [Theory]
    [InlineData(true, RttyTone.Space, 2295)]
    [InlineData(false, RttyTone.Space, 2295)]
    [InlineData(true, RttyTone.Mark, 2125)]
    [InlineData(false, RttyTone.Mark, 2125)]
    public void Mute_del_tono_con_QRM_alla_2Tone(bool atc, RttyTone qrmTone, double qrmHz)
    {
        const string text = "CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST ";
        // segnale 0,4 di picco (0,5 × 0,8 del generatore), portante del QRM il doppio: +6 dB sopra il segnale
        var x = WithCarrier(Signal(2125, text, 3), qrmHz + 4, 0.8f);
        var flags = RttyFlags.UnshiftOnSpace | (atc ? RttyFlags.None : RttyFlags.NoAtc);
        var (a0, b0, _) = Decode(x, flags);
        var (a1, b1, _) = Decode(x, flags, mute: qrmTone);
        int Hits(string s) => (s.Length - s.Replace("IC8TEM", "").Length) / 6;
        // col mute il decoder A copia; con ATC anche il B (senza ATC il B resta il più fragile)
        Assert.True(Hits(a1) >= 4 && (!atc || Hits(b1) >= 4), $"con mute A: [{a1}] B: [{b1}]");
        Assert.True(Hits(a1) > Hits(a0), $"senza mute A: [{a0}] B: [{b0}]");
    }

    [Fact]
    public void Mute_con_altra_stazione_RTTY_sopra_lo_space()
    {
        // un'altra stazione allo stesso livello, col suo mark esattamente sul nostro space (2295 Hz)
        const string text = "CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST CQ TEST IC8TEM IC8TEM TEST ";
        var x = Signal(2125, text, 5);
        var q = RttyEngine.TxAfsk("RYRYRYRYRY DE DL1ABC DL1ABC TEST 599 14 14 TU RYRYRYRY QRZ DE DL1ABC DL1ABC TEST TEST ", Rate, 2295, 2465);
        for (int i = 0; i < x.Length; i++) x[i] += 0.5f * q[(i + 3000) % q.Length];
        var (a0, b0, _) = Decode(x, RttyFlags.UnshiftOnSpace);
        var (a1, b1, _) = Decode(x, RttyFlags.UnshiftOnSpace, mute: RttyTone.Space);
        int Hits(string s) => (s.Length - s.Replace("IC8TEM", "").Length) / 6;
        Assert.True(Math.Max(Hits(a1), Hits(b1)) >= 4, $"con mute A: [{a1}] B: [{b1}]");
        Assert.True(Math.Max(Hits(a1), Hits(b1)) > Math.Max(Hits(a0), Hits(b0)), $"senza mute A: [{a0}] B: [{b0}] — con mute A: [{a1}] B: [{b1}]");
    }
}
