// YA-CONTEST — GPL-3.0-or-later
// Decodificatore CW (portato da CWKey di IZ0JNY): audio sintetico, senza scheda audio.
using Xunit;
using Xunit.Abstractions;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaContest.Tests;

public class CwTests
{
    readonly ITestOutputHelper _out;
    public CwTests(ITestOutputHelper output) => _out = output;

    /// <summary>
    /// CW con temporizzazione standard (punto 1, linea 3, pause 1/3/7 unità, unità = 1200/WPM ms), fronti a
    /// coseno di 5 ms, rumore gaussiano (seme fisso), 1 s di solo rumore prima e dopo.
    /// </summary>
    internal static float[] Synth(string text, double wpm, int rate, double pitchHz = 600, double amp = 0.5,
                                  double noise = 0.05, int seed = 1)
    {
        double unit = 1.2 / wpm;
        var keyed = new List<(bool on, double s)>();
        keyed.Add((false, 1.0));
        string sym = MorseCode.ToSymbols(text);   // «.-» «-...», « » tra caratteri, « / » tra parole
        foreach (string word in sym.Split(" / "))
        {
            foreach (string ch in word.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                foreach (char e in ch)
                {
                    keyed.Add((true, (e == '-' ? 3 : 1) * unit));
                    keyed.Add((false, unit));
                }
                keyed[^1] = (false, 3 * unit);
            }
            keyed[^1] = (false, 7 * unit);
        }
        keyed.Add((false, 1.0));
        int total = (int)(keyed.Sum(k => k.s) * rate) + rate;
        var x = new float[total];
        var rnd = new Random(seed);
        double ramp = 0.005 * rate;
        int pos = 0;
        double ph = 0, dph = 2 * Math.PI * pitchHz / rate;
        foreach (var (on, s) in keyed)
        {
            int n = (int)Math.Round(s * rate);
            for (int i = 0; i < n && pos < total; i++, pos++)
            {
                double env = 0;
                if (on)
                {
                    env = 1;
                    if (i < ramp) env = 0.5 - 0.5 * Math.Cos(Math.PI * i / ramp);
                    else if (n - i < ramp) env = 0.5 - 0.5 * Math.Cos(Math.PI * (n - i) / ramp);
                }
                x[pos] = (float)(amp * env * Math.Sin(ph));
                ph += dph;
            }
        }
        for (int i = 0; i < total; i++)
        {
            // Box–Muller
            double u1 = 1 - rnd.NextDouble(), u2 = rnd.NextDouble();
            x[i] += (float)(noise * Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2));
        }
        return x;
    }

    static string Decode(float[] x, int rate, double pitchHz, out CwAudioDecoder dec)
    {
        dec = new CwAudioDecoder(pitchHz);
        var sb = new System.Text.StringBuilder();
        // a blocchi di 20 ms, come la cattura
        int block = rate / 50;
        var buf = new float[block];
        for (int p = 0; p < x.Length; p += block)
        {
            int n = Math.Min(block, x.Length - p);
            Array.Copy(x, p, buf, 0, n);
            dec.Feed(buf, n, rate);
            if ((p / block) % 5 == 0) sb.Append(dec.Poll());
        }
        sb.Append(dec.Poll());
        return sb.ToString();
    }

    static string Norm(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    [Theory]
    [InlineData(20, 8000, 600, 600)]
    [InlineData(30, 8000, 600, 600)]
    [InlineData(20, 12000, 600, 600)]
    [InlineData(30, 48000, 600, 600)]
    [InlineData(25, 12000, 640, 600)]   // segnale 40 Hz sopra il pitch: aggancio automatico
    [InlineData(20, 12000, 600, 600, 0.35)]   // rumore forte (circa 12 dB nel filtro)
    [InlineData(30, 12000, 600, 600, 0.35)]
    public void Decodes_CqTest(int wpm, int rate, double toneHz, double pitchHz, double noise = 0.05)
    {
        const string msg = "CQ TEST IC8TEM";
        var x = Synth(msg + " " + msg, wpm, rate, toneHz, noise: noise);
        string got = Decode(x, rate, pitchHz, out var dec);
        _out.WriteLine($"{wpm} WPM @{rate} Hz tono {toneHz} rumore {noise}: «{got}» (misurati {dec.Wpm:F1} WPM, {dec.DecodeHz:F0} Hz, SNR {dec.SnrDb:F0} dB)");
        string norm = Norm(got);
        // la seconda ripetizione dev'essere esatta (la prima serve ad agganciare la velocità)
        Assert.EndsWith(msg, norm);
        Assert.InRange(dec.Wpm, wpm * 0.85, wpm * 1.15);
    }

    [Fact]
    public void Decodes_FirstCall_At20Wpm()
    {
        // a 20 WPM (la velocità di partenza) già la prima volta
        var x = Synth("CQ TEST IC8TEM", 20, 8000);
        string got = Norm(Decode(x, 8000, 600, out _));
        _out.WriteLine(got);
        Assert.Equal("CQ TEST IC8TEM", got);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Decodes_WeakSignal(int seed)
    {
        // circa +2 dB in 500 Hz (tools/bench): con il filtro di CWKey (WidthFactor 2,5, soglia a 4× il rumore) non usciva niente
        const string msg = "CQ TEST IC8TEM";
        var x = Synth(msg + " " + msg + " " + msg, 25, 12000, noise: 1.0, seed: seed);
        string got = Norm(Decode(x, 12000, 600, out var dec));
        _out.WriteLine($"«{got}» ({dec.Wpm:F1} WPM, SNR {dec.SnrDb:F0} dB)");
        Assert.Contains("IC8TEM", got);
    }

    [Fact]
    public void RttyShown_FallsBackToA_WhenDeepDoesNotRun()
    {
        RttyEngine e170, e200;
        try { e170 = new RttyEngine(12000, 2125, 2295); }
        catch (DllNotFoundException) { _out.WriteLine("libreria yartty assente: prova saltata"); return; }
        using (e170)
        using (e200 = new RttyEngine(12000, 2125, 2325))
        {
            Assert.False(e200.DeepRunning);   // decoder C solo a 45,45 Bd / 170 Hz
            Assert.Equal(RttyDecoderId.A, e200.Shown(RttyDecoderId.C));
            Assert.Equal(RttyDecoderId.B, e200.Shown(RttyDecoderId.B));
            Assert.Equal(RttyEngine.DeepAvailable ? RttyDecoderId.C : RttyDecoderId.A, e170.Shown(RttyDecoderId.C));
        }
    }

    [Fact]
    public void NoiseOnly_GivesLittleText()
    {
        var x = Synth("", 20, 8000, amp: 0);
        string got = Decode(x, 8000, 600, out _).Trim();
        Assert.True(got.Length <= 2, $"rumore decodificato come «{got}»");
    }

    [Fact]
    public void MorseCode_Table_RoundTrip()
    {
        foreach (var kv in MorseCode.Encode)
            if (kv.Key != '(')   // «-.--.» si legge come <KN>, come in CWKey
                Assert.Equal(kv.Key.ToString(), MorseCode.Decode[kv.Value]);
        Assert.Equal("-.-. --.- / - . ... -", MorseCode.ToSymbols("CQ TEST"));
    }

    [Fact]
    public void NativeRawTap_ReturnsFedSamples()
    {
        RttyEngine eng;
        try { eng = new RttyEngine(8000, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None); }
        catch (DllNotFoundException) { _out.WriteLine("libreria yartty assente: prova saltata"); return; }
        using (eng)
        {
            if (RttyEngine.Abi < 2) { _out.WriteLine("yartty ABI < 2: prova saltata"); return; }
            var x = Synth("TEST", 30, 8000);
            eng.Process(x, x.Length);
            var raw = new float[x.Length];
            int n = 0, k;
            while ((k = eng.ReadRaw(raw.AsSpan(n))) > 0) n += k;
            Assert.Equal(16000, n);   // ring di 2 s: restano gli ultimi 2 s
            for (int i = 0; i < n; i++) Assert.Equal(x[x.Length - n + i], raw[i]);
            eng.Process(x, 100);
            eng.ClearRaw();
            Assert.Equal(0, eng.ReadRaw(raw));
        }
    }
}
