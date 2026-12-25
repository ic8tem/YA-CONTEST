// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Sdr;

namespace YaContest.Sdr.Tests;

/// <summary>SDR sulla presa IF della radio, uscita IF 12 kHz e audio: la frequenza che si vede è sempre quella vera.</summary>
public class IfTapTests
{
    sealed class Src : IIqSource
    {
        public double SampleRate { get; init; } = 48000; public double CenterHz { get; private set; } public int Moves;
        public Src(double c) => CenterHz = c;
        public bool SetCenterHz(double hz) { Moves++; CenterHz = hz; return true; }
        public event Action<float[], float[], int>? Samples;
        public void Tone(double hz, int n) { var i = new float[n]; var q = new float[n]; for (int k = 0; k < n; k++) { double p = 2 * Math.PI * (hz - CenterHz) * k / SampleRate; i[k] = (float)Math.Cos(p); q[k] = (float)Math.Sin(p); } Samples?.Invoke(i, q, n); }
        public void Dispose() { }
    }

    /// <summary>Frequenza (Hz) del picco dello spettro, come la vedono panadapter e skimmer.</summary>
    static double Peak(IIqSource s, Action feed)
    {
        float[]? row = null; var sp = new IqSpectrum(4096, 100); sp.Row += r => row = r;
        void H(float[] i, float[] q, int n) => sp.Push(i, q, n, s.SampleRate);
        s.Samples += H; feed(); s.Samples -= H;
        return s.CenterHz + IqSpectrum.BinOffsetHz(Array.IndexOf(row!, row!.Max()), 4096, s.SampleRate);
    }

    [Theory]
    [InlineData(IfTapSide.Normal, 14025000, 14027000, 8217000)]
    [InlineData(IfTapSide.InvertedBelow50MHz, 14025000, 14027000, 8213000)]   // K3 in HF: più in alto sulla banda = più in basso sulla IF
    [InlineData(IfTapSide.InvertedBelow50MHz, 50100000, 50102000, 8217000)]   // K3 in 6 m
    [InlineData(IfTapSide.InvertedFrom50MHz, 50100000, 50102000, 8213000)]
    public void Frequenza_vera_dalla_IF(IfTapSide side, double rig, double station, double onIf)
    {
        var src = new Src(8215000 + 9600);
        using var tap = new IfTapIq(src, 8215000, rig, IfTapMath.Inverted(side, rig));
        Assert.InRange(Peak(tap, () => src.Tone(onIf, 48000)), station - 12, station + 12);
        // QSY: la stessa stazione si sposta sulla IF, l'SDR resta fermo e la frequenza vera non cambia
        rig += 1000; tap.Follow(rig, 8215000, IfTapMath.Inverted(side, rig));
        double moved = IfTapMath.Inverted(side, rig) ? onIf + 1000 : onIf - 1000;
        Assert.InRange(Peak(tap, () => src.Tone(moved, 48000)), station - 12, station + 12);
        Assert.False(tap.SetCenterHz(1)); Assert.Equal(0, src.Moves); Assert.Equal(8224600, src.CenterHz);
    }

    [Fact]
    public void Uscita_12_kHz_della_Icom()
    {
        var r = new RealToIq(12000, 16000); using var tap = new IfTapIq(r, 12000, 7010000, false);
        var x = new float[96000]; for (int k = 0; k < x.Length; k++) x[k] = (float)Math.Cos(2 * Math.PI * 14500 * k / 48000);
        r.Push(x, 480, 48000);   // il primo blocco dà il campionamento
        Assert.Equal(16000, tap.SampleRate);
        Assert.InRange(Peak(tap, () => r.Push(x, x.Length, 48000)), 7012490, 7012510);
    }

    [Theory]
    [InlineData("CW", "CW", 14025e3, 600, 800, 14025200)]
    [InlineData("CWR", "CW", 14025e3, 600, 800, 14024800)]
    [InlineData("USB", "SSB", 14200e3, 600, 1000, 14201000)]
    [InlineData("LSB", "SSB", 7100e3, 600, 1000, 7099000)]
    [InlineData("", "SSB", 7100e3, 600, 1000, 7099000)]
    [InlineData("", "SSB", 5357e3, 600, 1000, 5358000)]
    [InlineData("", "SSB", 14200e3, 600, 1000, 14201000)]
    [InlineData("RTTY", "RTTY", 14080e3, 600, 2295, 14079830)]   // FSK: la radio dice il mark, lo space sta 170 Hz sotto
    [InlineData("PKTLSB", "RTTY", 14082e3, 600, 2125, 14079875)]
    public void Audio_della_radio(string raw, string mode, double rig, double pitch, double note, double want)
    {
        var (n, inv) = AudioAxis.For(raw, mode, rig, pitch, 2125);
        Assert.Equal(want, IfTapMath.ToRigHz(note, n, rig, inv), 1);
    }
}

public class IfTapCalibrationTests
{
    [Theory]
    [InlineData(false, 340)]
    [InlineData(true, 340)]
    [InlineData(true, -1250)]
    public void Tara_qui_porta_la_stazione_sulla_radio(bool inv, double shift)
    {
        // la radio è a 14025 sulla stazione, ma la sua IF è spostata di shift Hz
        const double rig = 14025000, nominal = 8215000; double center = 8224600, seen = IfTapMath.ToRigHz(nominal + shift, nominal, rig, inv), cRf = IfTapMath.ToRigHz(center, nominal, rig, inv);
        const int n = 4096; const double rate = 192000; var row = new float[n]; var rnd = new Random(1);
        for (int k = 0; k < n; k++) { double f = cRf + IqSpectrum.BinOffsetHz(k, n, rate), d = (f - seen) / 47; row[k] = (float)Math.Max(-110 + rnd.NextDouble() * 4, -60 - 6 * d * d); }
        var p = IfTapCalibration.Peak(row, cRf, rate, rig, 3000);
        Assert.NotNull(p); Assert.InRange(p!.Value, seen - 10, seen + 10);
        double corr = IfTapCalibration.Correction(0, p.Value, rig, inv);
        Assert.InRange(corr, shift - 10, shift + 10);
        Assert.InRange(IfTapMath.ToRigHz(nominal + shift, nominal + corr, rig, inv), rig - 10, rig + 10);
        Assert.Null(IfTapCalibration.Peak(row, cRf, rate, rig + 20000, 3000));   // solo rumore
    }
}
