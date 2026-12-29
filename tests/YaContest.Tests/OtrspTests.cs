// YA-CONTEST — GPL-3.0-or-later
// Prove del dispositivo SO2R OTRSP con un dispositivo finto sull'altro capo di una MemoryPortTransport: testo dei
// comandi (spec. OTRSP 0.9), CR finale, query ?NAME/?FW con le risposte di SO2R MINI, query sconosciuta, ping,
// eventi $TX/$AB, TX rifiutato durante la trasmissione, BAND/AUX e BCD Yaesu.
#pragma warning disable xUnit1031 // porte simulate: attese bloccanti con tempo massimo volute
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using Xunit;
using YaContest.Radio.Ports;
using YaContest.Radio.So2r;

namespace YaContest.Tests;

public class OtrspTests
{
    /// <summary>Dispositivo finto: raccoglie le righe ricevute e risponde come SO2R MINI (più ?TX).</summary>
    sealed class FakeOtrsp : IDisposable
    {
        readonly MemoryPortTransport _far;
        readonly Thread _t; volatile bool _stop;
        public readonly ConcurrentQueue<string> Lines = new();
        public string Tx = "1";
        public FakeOtrsp(MemoryPortTransport far)
        {
            _far = far;
            _t = new Thread(() =>
            {
                var sb = new StringBuilder(); var buf = new byte[64];
                while (!_stop)
                {
                    int n; try { n = _far.Read(buf, 0, buf.Length, 20); } catch { Thread.Sleep(20); continue; }
                    for (int i = 0; i < n; i++)
                    {
                        if (buf[i] != 13) { sb.Append((char)buf[i]); continue; }
                        var l = sb.ToString(); sb.Clear(); Lines.Enqueue(l);
                        if (l == "?NAME") Reply("NAME SO2R MINI - YO3HEX (C) 2025");
                        else if (l == "?FW") Reply("FW2.0.1");
                        else if (l == "?TX") Reply("TX" + Tx);
                        else if (l == "?") Reply("?");
                        else if (l.StartsWith('?')) Reply(l);            // query sconosciuta: torna uguale
                        else if (l.StartsWith("TX")) Tx = l[2..];
                    }
                }
            }) { IsBackground = true };
            _t.Start();
        }
        public void Reply(string s) { var b = Encoding.ASCII.GetBytes(s + "\r"); _far.Write(b, 0, b.Length); }
        public void Dispose() { _stop = true; _t.Join(1000); }
    }

    static (OtrspDevice Dev, FakeOtrsp Fake) Create()
    {
        var (a, b) = MemoryPortTransport.CreatePair("OTRSP");
        b.Open();
        var port = new SharedPort(a);
        var dev = new OtrspDevice(new OtrspSettings { PortName = "MEM" }, () => port.Acquire());
        dev.Open();
        return (dev, new FakeOtrsp(b));
    }

    static bool Wait(Func<bool> c, int ms = 3000) { var sw = Stopwatch.StartNew(); while (sw.ElapsedMilliseconds < ms) { if (c()) return true; Thread.Sleep(10); } return c(); }

    [Fact]
    public void Commands_Text()
    {
        Assert.Equal("TX1", Otrsp.Tx(1));
        Assert.Equal("TX2", Otrsp.Tx(2));
        Assert.Equal("RX1", Otrsp.Rx(1, OtrspHeadphones.Mono));
        Assert.Equal("RX2S", Otrsp.Rx(2, OtrspHeadphones.Stereo));
        Assert.Equal("RX1R", Otrsp.Rx(1, OtrspHeadphones.ReverseStereo));
        Assert.Equal("AUX125", Otrsp.Aux(1, 25));
        Assert.Equal("BAND13.5", Otrsp.Band(1, 3525));
        Assert.Equal("BAND2144", Otrsp.Band(2, 144300));
        Assert.Null(Otrsp.Band(1, 4500));
        Assert.Throws<ArgumentOutOfRangeException>(() => Otrsp.Tx(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Otrsp.Aux(1, 256));
        Assert.Equal(1, Otrsp.YaesuBcd(1830));
        Assert.Equal(5, Otrsp.YaesuBcd(14025));
        Assert.Equal(9, Otrsp.YaesuBcd(28500));
        Assert.Equal(10, Otrsp.YaesuBcd(50100));
        Assert.Equal(0, Otrsp.YaesuBcd(144300));
    }

    [Fact]
    public void Device_Commands_Queries_Events()
    {
        var (dev, fake) = Create();
        using var _d = dev; using var _f = fake;

        Assert.True(dev.IdentifyAsync().Wait(3000));
        Assert.Equal("SO2R MINI - YO3HEX (C) 2025", dev.Name);
        Assert.Equal("2.0.1", dev.Firmware);
        Assert.True(dev.PingAsync().Result);
        Assert.Equal("?AUX0", dev.QueryAsync("AUX0").Result);   // comando che il dispositivo non conosce

        dev.SetTx(2);
        dev.SetRx(1, OtrspHeadphones.Stereo);
        dev.SetAux(1, 5);
        Assert.True(Wait(() => fake.Lines.Contains("TX2") && fake.Lines.Contains("RX1S") && fake.Lines.Contains("AUX15")));
        Assert.Equal(2, dev.TxRadio);
        Assert.Equal("TX2", dev.QueryAsync("TX").Result);

        // fuoco già sulla radio giusta: nessun comando
        Assert.False(dev.EnsureTx(2));
        Assert.True(dev.EnsureTx(1));
        Assert.True(Wait(() => fake.Lines.Contains("TX1")));

        // mai TX durante la trasmissione
        dev.Transmitting = true;
        Assert.Throws<InvalidOperationException>(() => dev.SetTx(2));
        Assert.Throws<InvalidOperationException>(() => dev.EnsureTx(2));
        Thread.Sleep(100);
        Assert.Equal(1, fake.Lines.Count(l => l == "TX1"));
        Assert.DoesNotContain("TX2", fake.Lines.Skip(fake.Lines.ToList().IndexOf("TX1")));
        dev.Transmitting = false;

        // eventi: cambio di fuoco dal pannello del dispositivo e richiesta di interrompere la trasmissione
        int aborts = 0; var events = new ConcurrentQueue<string>();
        dev.Abort += () => Interlocked.Increment(ref aborts);
        dev.DeviceEvent += e => events.Enqueue(e);
        fake.Reply("$TX2");
        fake.Reply("$AB");
        Assert.True(Wait(() => aborts == 1 && events.Contains("TX2")));
        Assert.Equal(2, dev.TxRadio);
    }

    [Fact]
    public void Query_NoAnswer_ReturnsNull()
    {
        var (a, b) = MemoryPortTransport.CreatePair("OTRSP");
        b.Open();
        var port = new SharedPort(a);
        using var dev = new OtrspDevice(new OtrspSettings { PortName = "MEM", QueryTimeoutMs = 150 }, () => port.Acquire());
        dev.Open();
        Assert.Null(dev.QueryAsync("NAME").Result);
        Assert.False(dev.IdentifyAsync().Result);
        Assert.Throws<ArgumentException>(() => dev.Send("TROPPOLUNGO12345"));
    }
}
