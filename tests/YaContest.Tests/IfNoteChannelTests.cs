// YA-CONTEST — GPL-3.0-or-later
// RTTY dalla IF a 12 kHz: dal segnale reale a 48 kHz (come esce dal cavo USB) al testo, per FSK e AFSK.
using Xunit;
using YaContest.Rtty;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.Tests;

public class IfNoteChannelTests
{
    /// <summary>IF reale a 12 kHz con una stazione RTTY: mark a <paramref name="markOff"/> Hz dalla radio, space 170 Hz sotto.</summary>
    static float[] If(double sec, params (double MarkOff, string Text, double Amp)[] sig)
    {
        var x = new float[(int)(48000 * sec)]; var rnd = new Random(7);
        for (int k = 0; k < x.Length; k++) x[k] = (float)((rnd.NextDouble() - 0.5) * 0.02);
        foreach (var (m, text, amp) in sig)
        {
            var key = new RttyKeying(text); double ph = 0;
            for (int k = 0; k < x.Length; k++) { ph += 2 * Math.PI * (12000 + m - (key.Mark(k / 48000.0) ? 0 : 170)) / 48000; if (ph > Math.PI) ph -= 2 * Math.PI; x[k] += (float)(amp * Math.Cos(ph)); }
        }
        return x;
    }

    [Theory]
    [InlineData("RTTY", 0, 0)]          // FSK: la radio dice il mark
    [InlineData("RTTY", 0, 1500)]       // e con la radio 1,5 kHz più giù di prima
    [InlineData("PKTLSB", -2125, 0)]    // AFSK in LSB: il mark sta 2125 Hz sotto
    public void Il_testo_esce_dal_motore_RTTY(string raw, double markOff, double moved)
    {
        const double rig = 14_080_000, mark = 2125, shift = 170;
        var x = If(16, (markOff + moved, "CQ TEST IK1ABC IK1ABC CQ ", 0.05), (markOff + moved + 1200, "DE OE3XYZ OE3XYZ ", 0.1));
        using var src = new RealToIq(12000, 16000); using var tap = new IfTapIq(src, 12000, rig, false);
        var (note, inv) = AudioAxis.For(raw, "RTTY", rig, 600, mark);
        var ch = new IfNoteChannel(16000, 0, note, inv, mark + shift / 2, 12000, 700);
        ch.Follow(rig + moved - tap.CenterHz);
        using var e = new RttyEngine(12000, mark, mark + shift, 45.45, RttyDecoders.A, RttyFlags.UnshiftOnSpace);
        tap.Samples += (i, q, n) => { var y = ch.Process(i, q, n); e.Process(y, y.Length); };
        for (int p = 0; p < x.Length; p += 2400) { var b = x[p..Math.Min(x.Length, p + 2400)]; src.Push(b, b.Length, 48000); }
        var text = e.ReadText(RttyDecoderId.A);
        Assert.Contains("IK1ABC IK1ABC", text); Assert.DoesNotContain("OE3XYZ", text);
    }

    [Fact]
    public void Lo_skimmer_RTTY_lavora_sulla_IF_da_16_kHz()
    {
        const double rig = 14_080_000;
        var x = If(25, (3000, "CQ TEST IK1ABC IK1ABC CQ ", 0.05), (-3500, "TEST OE3XYZ OE3XYZ TEST ", 0.03), (0, "DL1ABC 599 14 DE S51DX S51DX ", 0.05));
        using var src = new RealToIq(12000, 16000); using var tap = new IfTapIq(src, 12000, rig, false);
        using var sk = new RttySkimmer(16000, 8, 8, threaded: false); var l = new List<SkimmerSpot>(); sk.Spot += l.Add;
        tap.Samples += (i, q, n) => sk.Push(i, q, n);
        for (int p = 0; p < x.Length; p += 4800) { var b = x[p..Math.Min(x.Length, p + 4800)]; src.Push(b, b.Length, 48000); }
        foreach (var (call, f) in new[] { ("IK1ABC", 3000), ("OE3XYZ", -3500), ("S51DX", 0) })
            Assert.Contains(l, s => s.Call == call && Math.Abs(tap.CenterHz + s.OffsetHz - rig - f) < 25);
    }
}
