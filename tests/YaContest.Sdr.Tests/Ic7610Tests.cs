using Xunit;
using YaContest.Sdr;

namespace YaContest.Sdr.Tests;

public class Ic7610Tests
{
    [Fact]
    public void Trame_CI_V_riempite_a_multipli_di_4()
    {
        Assert.Equal(new byte[] { 0xFE, 0xFE, 0x98, 0xE0, 0x1A, 0x0B, 0x01, 0xFD }, Ic7610Iq.CivFrame(0x1A, 0x0B, 0x01));
        Assert.Equal(new byte[] { 0xFE, 0xFE, 0x98, 0xE0, 0x1A, 0x0B, 0x00, 0xFD }, Ic7610Iq.CivFrame(0x1A, 0x0B, 0x00));
        Assert.Equal(new byte[] { 0xFE, 0xFE, 0x98, 0xE0, 0x1A, 0x0B, 0xFD, 0xFF }, Ic7610Iq.CivFrame(0x1A, 0x0B));
        Assert.Equal(12, Ic7610Iq.CivFrame(0x1A, 0x0B, 0x01, 0x02).Length);
        Assert.All(new[] { 1, 2, 3, 4, 5 }, n => Assert.Equal(0, Ic7610Iq.CivFrame(new byte[n]).Length % 4));
    }

    [Fact]
    public void Risposte_della_radio()
    {
        var ok = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0xFB, 0xFD, 0xFF, 0xFF };
        var ng = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0xFA, 0xFD, 0xFF, 0xFF };
        var state = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0x1A, 0x0B, 0x00, 0xFD };
        Assert.Equal(Ic7610Iq.CivReply.Ok, Ic7610Iq.ParseReply(ok, ok.Length));
        Assert.Equal(Ic7610Iq.CivReply.Ng, Ic7610Iq.ParseReply(ng, ng.Length));
        Assert.Equal(Ic7610Iq.CivReply.Other, Ic7610Iq.ParseReply(state, state.Length));
        // prima una trama di altri (eco o transceive verso 00), poi l'OK
        var mixed = new byte[] { 0xFE, 0xFE, 0x00, 0x98, 0x00, 0x01, 0xFD, 0xFF, 0xFE, 0xFE, 0xE0, 0x98, 0xFB, 0xFD, 0xFF, 0xFF };
        Assert.Equal(Ic7610Iq.CivReply.Ok, Ic7610Iq.ParseReply(mixed, mixed.Length));
        Assert.Equal(Ic7610Iq.CivReply.None, Ic7610Iq.ParseReply(new byte[8], 8));
    }

    [Fact]
    public void Conversione_int16_con_campioni_spezzati()
    {
        // I = 16384 (0,5), Q = −32768 (−1); poi I = −1, Q = 1
        var all = new byte[] { 0x00, 0x40, 0x00, 0x80, 0xFF, 0xFF, 0x01, 0x00 };
        var i = new float[4]; var q = new float[4]; var carry = new byte[4]; int cn = 0;
        int n1 = Ic7610Iq.ConvertInterleaved(all[..3], 3, carry, ref cn, i, q, false);
        Assert.Equal(0, n1); Assert.Equal(3, cn);
        int n2 = Ic7610Iq.ConvertInterleaved(all[3..], 5, carry, ref cn, i, q, false);
        Assert.Equal(2, n2); Assert.Equal(0, cn);
        Assert.Equal(0.5f, i[0]); Assert.Equal(-1f, q[0]); Assert.Equal(-1 / 32768f, i[1]); Assert.Equal(1 / 32768f, q[1]);
        int n3 = Ic7610Iq.ConvertInterleaved(all, 8, carry, ref cn, i, q, true);
        Assert.Equal(2, n3); Assert.Equal(1f, q[0]); Assert.Equal(-1 / 32768f, q[1]);
    }

    [Fact]
    public void Elenco_D3XX_con_ULONG_a_32_e_64_bit()
    {
        static void Put(byte[] b, int off, string s) { for (int k = 0; k < s.Length; k++) b[off + k] = (byte)s[k]; }
        // 32 bit (Windows): 72 byte per nodo su x64
        var a = new byte[2 * 72];
        BitConverter.GetBytes(4u).CopyTo(a, 0); BitConverter.GetBytes(600u).CopyTo(a, 4); BitConverter.GetBytes(0x0C260029u).CopyTo(a, 8);
        Put(a, 16, "23001123"); Put(a, 32, "IC-7610 SuperSpeed-FIFO Bridge");
        Put(a, 72 + 16, "X1"); Put(a, 72 + 32, "FTDI SuperSpeed-FIFO Bridge");
        var la = D3xxNative.ParseNodes(a, 2, 8);
        Assert.Equal(0x0C260029u, la[0].Id); Assert.Equal("23001123", la[0].Serial); Assert.Equal(Ic7610Iq.DeviceDescription, la[0].Description);
        Assert.Equal("FTDI SuperSpeed-FIFO Bridge", la[1].Description); Assert.Equal(1, la[1].Index);
        // 64 bit (ULONG = unsigned long su Linux): 88 byte per nodo
        var b = new byte[88];
        BitConverter.GetBytes(4UL).CopyTo(b, 0); BitConverter.GetBytes(600UL).CopyTo(b, 8); BitConverter.GetBytes(0x0C260029UL).CopyTo(b, 16);
        Put(b, 28, "23001123"); Put(b, 44, "IC-7610 SuperSpeed-FIFO Bridge");
        var lb = D3xxNative.ParseNodes(b, 1, 8);
        Assert.Equal(0x0C260029u, lb[0].Id); Assert.Equal(Ic7610Iq.DeviceDescription, lb[0].Description); Assert.Equal(4u, lb[0].Flags);
        // su Windows non si prova la disposizione larga
        Assert.NotEqual(Ic7610Iq.DeviceDescription, D3xxNative.ParseNodes(b, 1, 8, allowWide: false)[0].Description);
    }

    /// <summary>Picco dello spettro (Hz dal centro) dopo aver letto un po' di I/Q dal simulatore.</summary>
    static double PeakOffset(bool invert, double toneHz, out Ic7610Simulator sim)
    {
        var s = sim = new Ic7610Simulator();
        s.Tones.Add((toneHz, 0.3));
        using var src = new Ic7610Iq(() => s, invert);
        src.SetCenterHz(14_100_000);
        var spec = new IqSpectrum(16384, 40);
        float[]? last = null;
        using var got = new ManualResetEventSlim();
        spec.Row += r => { last = r; got.Set(); };
        src.Samples += (i, q, n) => spec.Push(i, q, n, src.SampleRate);
        src.Start();
        Assert.True(got.Wait(TimeSpan.FromSeconds(20)), "nessuna riga dello spettro: " + src.Status);
        src.Stop();
        var row = last!;
        int peak = Array.IndexOf(row, row.Max());
        return IqSpectrum.BinOffsetHz(peak, row.Length, src.SampleRate);
    }

    [Fact]
    public void Portante_a_piu_100_kHz_nello_spettro()
    {
        double off = PeakOffset(false, 100_000, out var sim);
        Assert.InRange(off, 100_000 - 200, 100_000 + 200);
        // accensione dell'I/Q all'apertura e spegnimento alla chiusura, con le trame giuste
        Assert.Equal(Ic7610Iq.CivFrame(0x1A, 0x0B, 0x01), sim.Frames.First());
        Assert.Equal(Ic7610Iq.CivFrame(0x1A, 0x0B, 0x00), sim.Frames.Last());
        Assert.False(sim.IqOn);
    }

    [Fact]
    public void Spettro_invertito_specchiato_sul_centro()
    {
        double off = PeakOffset(true, 100_000, out _);
        Assert.InRange(off, -100_000 - 200, -100_000 + 200);
    }

    [Fact]
    public void Radio_assente_poi_collegata_poi_scollegata()
    {
        var sim = new Ic7610Simulator { Present = false };
        sim.Tones.Add((5000, 0.1));
        using var src = new Ic7610Iq(() => sim) { RetrySeconds = 1 };
        var states = new List<string>();
        long samples = 0;
        src.StatusChanged += st => { lock (states) states.Add(st); };
        src.Samples += (_, _, n) => Interlocked.Add(ref samples, n);
        src.Start();
        bool Until(Func<bool> c, int ms = 8000) { var t0 = Environment.TickCount64; while (!c()) { if (Environment.TickCount64 - t0 > ms) return false; Thread.Sleep(20); } return true; }
        Assert.True(Until(() => { lock (states) return states.Any(x => x.Contains("non trovato")); }));
        Assert.Equal(0, Interlocked.Read(ref samples));
        sim.Present = true;
        Assert.True(Until(() => Interlocked.Read(ref samples) > 0 && src.Streaming), src.Status);
        int opens = sim.Opens;
        sim.FailReads = true;
        Assert.True(Until(() => { lock (states) return states.Any(x => x.Contains("scollegata")); }), src.Status);
        sim.FailReads = false;
        Assert.True(Until(() => sim.Opens > opens && src.Streaming), src.Status);   // riaperta da sola
        src.Stop();
        Assert.Equal(Ic7610Iq.CivFrame(0x1A, 0x0B, 0x00), sim.Frames.Last());
        Assert.Equal("spento", src.Status);
    }

    [Fact]
    public void Permessi_mancanti_e_libreria_assente()
    {
        var sim = new Ic7610Simulator { DenyOpen = true };
        using var src = new Ic7610Iq(() => sim) { RetrySeconds = 1 };
        using var seen = new ManualResetEventSlim();
        string msg = "";
        src.StatusChanged += st => { if (st.Contains("non si apre")) { msg = st; seen.Set(); } };
        src.Start();
        Assert.True(seen.Wait(TimeSpan.FromSeconds(5)));
        Assert.Contains(OperatingSystem.IsWindows() ? "driver D3XX" : "udev", msg);
        src.Stop();

        var ex = Assert.Throws<Ic7610Exception>(() => new Ic7610Iq(Ic7610Iq.NativeLibraryLoader("/percorso/che/non/esiste/libftd3xx.so")).Start());
        Assert.Equal(Ic7610Problem.LibraryMissing, ex.Problem);
        Assert.Contains("D3XX", ex.Message);
    }
}

public class IqDecimatorTests
{
    static double Level(float[] i, float[] q, int n, double f, double rate)
    {
        double re = 0, im = 0;
        for (int k = n / 4; k < n; k++) { double a = -2 * Math.PI * f * k / rate; re += i[k] * Math.Cos(a) - q[k] * Math.Sin(a); im += i[k] * Math.Sin(a) + q[k] * Math.Cos(a); }
        return Math.Sqrt(re * re + im * im) / (n - n / 4);
    }

    [Fact]
    public void Da_1_92_MS_a_480_kS_senza_spostare_il_centro()
    {
        double fs = Ic7610Iq.Rate; int n = 192000;
        var i = new float[n]; var q = new float[n];
        for (int k = 0; k < n; k++)
        {
            // +100 kHz da tenere; +600 kHz cadrebbe (alias) a +120 kHz: va tolto
            i[k] = (float)(0.5 * Math.Cos(2 * Math.PI * 100e3 * k / fs) + 0.5 * Math.Cos(2 * Math.PI * 600e3 * k / fs));
            q[k] = (float)(0.5 * Math.Sin(2 * Math.PI * 100e3 * k / fs) + 0.5 * Math.Sin(2 * Math.PI * 600e3 * k / fs));
        }
        var d = new IqDecimator(4);
        var oi = new List<float>(); var oq = new List<float>();
        for (int k = 0; k < n; k += 65536) { int m = Math.Min(65536, n - k); d.Process(i[k..(k + m)], q[k..(k + m)], m, (a, b, c) => { oi.AddRange(a.Take(c)); oq.AddRange(b.Take(c)); }); }
        Assert.Equal(n / 4, oi.Count);
        var I = oi.ToArray(); var Q = oq.ToArray();
        double keep = Level(I, Q, I.Length, 100e3, fs / 4), alias = Level(I, Q, I.Length, 120e3, fs / 4);
        Assert.InRange(keep, 0.45, 0.55);
        Assert.True(20 * Math.Log10(alias / keep) < -60, $"alias {20 * Math.Log10(alias / keep):0} dB");
    }
}
