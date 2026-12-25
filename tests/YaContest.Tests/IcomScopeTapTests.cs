// YA-CONTEST — GPL-3.0-or-later
// Scopio Icom sulla porta USB condivisa: le righe vanno al panadapter, il resto passa intatto a Hamlib.
using Xunit;
using YaContest.Radio.Icom;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class IcomScopeTapTests
{
    static byte[] Bcd(long hz, int n) { var b = new byte[n]; for (int i = 0; i < n; i++) { b[i] = (byte)(hz % 10 | (hz / 10 % 10) << 4); hz /= 100; } return b; }

    /// <summary>Riga intera dell'IC-7300: 11 frame (il primo con le frequenze, poi 50 punti l'uno, l'ultimo 25).</summary>
    static List<byte[]> Sweep(long centre, long half, Func<int, byte> amp)
    {
        var l = new List<byte[]>();
        byte[] F(IEnumerable<byte> body) => new byte[] { 0xFE, 0xFE, 0xE0, 0x94, 0x27, 0x00, 0x00 }.Concat(body).Append((byte)0xFD).ToArray();
        l.Add(F(new byte[] { 0x01, 0x11, 0x00 }.Concat(Bcd(centre, 5)).Concat(Bcd(half, 5)).Append((byte)0)));
        for (int s = 2, k = 0; s <= 11; s++) { int n = s == 11 ? 25 : 50; l.Add(F(new[] { (byte)(s % 10 | s / 10 << 4), (byte)0x11 }.Concat(Enumerable.Range(k, n).Select(amp)))); k += n; }
        return l;
    }

    [Fact]
    public void Le_righe_dello_scopio_non_arrivano_a_Hamlib()
    {
        var (mine, radio) = MemoryPortTransport.CreatePair(); radio.Open();
        var port = new SharedPort(mine); port.Open();
        var sent = new List<byte>(); var buf = new byte[256];
        bool Has(byte on) { int n; while ((n = radio.Read(buf, 0, buf.Length, 1)) > 0) sent.AddRange(buf.Take(n)); return Convert.ToHexString(sent.ToArray()).Contains($"FEFE94E02711{on:X2}FD"); }
        try
        {
            var ham = new List<byte>(); port.DataReceived += b => { lock (ham) ham.AddRange(b); };
            var lines = new List<IcomScopeLine>();
            using (var tap = new IcomScopeTap(port, IcomRadioProfiles.ByHamlib(3073)!))
            {
                tap.Line += l => { lock (lines) lines.Add(l); };
                var freq = new byte[] { 0xFE, 0xFE, 0xE0, 0x94, 0x03, 0x00, 0x40, 0x02, 0x14, 0x00, 0xFD };
                var all = new List<byte>(); int k = 0;
                foreach (var f in Sweep(14025000, 25000, x => (byte)(x == 300 ? 150 : 10))) { all.AddRange(f); if (k++ % 3 == 0) all.AddRange(freq); }
                for (int p = 0; p < all.Count; p += 7) { var c = all.Skip(p).Take(7).ToArray(); radio.Write(c, 0, c.Length); }   // pezzi a caso, frame spezzati
                for (int w = 0; w < 100; w++) { lock (ham) lock (lines) if (lines.Count == 1 && ham.Count == freq.Length * 4) break; Thread.Sleep(20); }
                lock (ham) Assert.Equal(Enumerable.Repeat(freq, 4).SelectMany(x => x), ham);
                var one = Assert.Single(lines);
                Assert.Equal(475, one.Bins.Length);
                Assert.True(Array.IndexOf(one.Bins, one.Bins.Max()) == 300);
            }
            Assert.Null(port.RxFilter);
            for (int w = 0; w < 100 && !Has(0); w++) Thread.Sleep(20);
            Assert.True(Has(1)); Assert.True(Has(0));   // scopio acceso e poi spento
        }
        finally { port.Dispose(); }
    }

    [Fact]
    public void Modelli_con_lo_scopio_via_usb()
    {
        foreach (var m in new[] { 3073, 3078, 3081, 3085, 3092, 3094, 3075, 3079, 3090 }) Assert.NotNull(IcomRadioProfiles.ByHamlib(m));
        Assert.Null(IcomRadioProfiles.ByHamlib(3070));
    }
}
