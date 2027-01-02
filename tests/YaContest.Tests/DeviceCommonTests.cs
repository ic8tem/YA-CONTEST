// YA-CONTEST — GPL-3.0-or-later
// Prova comune agli apparati su porta: un comando durante la trasmissione non tocca il PTT, il cavo staccato si vede, e quando torna
// l'apparato riprende da solo. Un apparato nuovo si aggiunge alla tabella.
using System.Text;
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class DeviceCommonTests
{
    static byte[] T(string s) => Encoding.Latin1.GetBytes(s);

    /// <summary>Rotore a 123° e i byte che devono uscire per mandarlo a 90°.</summary>
    static (Func<SharedPort, IRotator> Make, Func<byte[], byte[]?> Answer, string Go) Rotor(string name) => name switch
    {
        "GS-232" => (p => new Gs232Rotator(p), d => d[0] == 'C' ? T("AZ=123\r") : null, "M090\r"),
        "SPID" => (p => new SpidRotator(p), d => d.Length == 13 && d[11] == 0x1F ? new byte[] { 0x57, 4, 8, 3, 0, 1, 3, 6, 0, 0, 1, 0x20 } : null, "W0450"),
        "EasyComm" => (p => new EasyCommRotator(p), d => T("AZ EL").SequenceEqual(d.Take(5)) ? T("AZ123.0 EL0.0\n") : null, "AZ90.0"),
        "Prosistel" => (p => new ProsistelRotator(p), d => d[2] == '?' ? T("\x02" + "A,?,123,R\r") : T("\x02" + "A,ok\r"), "AG90\r"),
        "DCU-1" => (p => new Dcu1Rotator(p), d => T("AI1;").SequenceEqual(d) ? T(";123") : null, "AP1090\r"),
        _ => throw new ArgumentException(name),
    };

    [Theory, InlineData("GS-232"), InlineData("SPID"), InlineData("EasyComm"), InlineData("Prosistel"), InlineData("DCU-1")]
    public async Task Rotore(string name)
    {
        var (make, answer, go) = Rotor(name);
        var usb = new PlugPort { Answer = answer }; var port = new SharedPort(usb).Acquire(); port.Acquire();   // stessa porta per rotore e PTT
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        using var r = make(port); if (r is DeviceWorker w) { w.PollIntervalMs = 20; w.ReconnectDelayMs = 50; }
        int Sent() { lock (usb.Sent) return Encoding.Latin1.GetString(usb.Sent.ToArray()).Split(go).Length - 1; }
        await r.ConnectAsync(); Assert.True(await PlugPort.Wait(() => r.AzimuthDeg == 123.0));
        // comando in trasmissione
        ptt.On(); await r.SetAzimuthAsync(90); r.Stop();
        Assert.True(await PlugPort.Wait(() => Sent() == 1)); Assert.True(usb.Rts); Assert.Equal("RTS+", usb.LineLog);
        ptt.Off(); Assert.False(usb.Rts);
        // cavo staccato: si vede, e il comando non finge di essere riuscito
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Error), r.Status.ToString());
        try { await r.SetAzimuthAsync(90).WaitAsync(TimeSpan.FromSeconds(10)); } catch (Exception ex) when (ex is not TimeoutException) { }
        Assert.Equal(1, Sent());
        // cavo tornato: riprende da solo, posizione compresa
        int reads = 0; r.PositionChanged += _ => Interlocked.Increment(ref reads);
        usb.Plugged = true; Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Connected)); Assert.Equal(2, usb.Opens);
        Assert.True(r.CanReadPosition); Assert.Equal(123.0, r.AzimuthDeg);
        int before = Sent(); await r.SetAzimuthAsync(90); Assert.True(await PlugPort.Wait(() => Sent() > before));
        port.Release();
    }

    /// <summary>Cavo davanti a un'altra porta finta: staccato, leggere e scrivere danno errore.</summary>
    sealed class Cable : IPortTransport
    {
        readonly IPortTransport _t; volatile bool _dead; public volatile bool Plugged = true;
        public Cable(IPortTransport t) => _t = t;
        public void Unplug() { Plugged = false; _dead = true; }
        void Live() { if (_dead) throw new IOException("dispositivo non connesso"); }
        public string Name => _t.Name; public bool IsOpen => _t.IsOpen; public bool HasControlLines => true;
        public void Open() { if (!Plugged) throw new IOException(Name + " non esiste"); _t.Open(); _dead = false; }
        public void Close() => _t.Close(); public void Dispose() => _t.Dispose();
        public int Read(byte[] b, int o, int n, int ms) { Live(); return _t.Read(b, o, n, ms); }
        public void Write(byte[] b, int o, int n) { Live(); _t.Write(b, o, n); }
        public bool Dtr { get => _t.Dtr; set { Live(); _t.Dtr = value; } }
        public bool Rts { get => _t.Rts; set { Live(); _t.Rts = value; } }
    }

    /// <summary>Radio con Hamlib vera (senza, la prova non si può fare): PTT via CAT, frequenza cambiata in trasmissione, cavo staccato in trasmissione.</summary>
    [Fact]
    public async Task Radio_via_CAT()
    {
        if (!HamlibNative.Load()) return;
        var (near, far) = MemoryPortTransport.CreatePair("IC9700"); far.Open(); var sim = new Ic9700Simulator(far); sim.Start();
        var usb = new Cable(near); var port = new SharedPort(usb).Acquire();
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3081, SharedPort = port }) { PollIntervalMs = 50, ReconnectDelayMs = 100 };
            using var ptt = new PttController(PttMethod.Cat, null, rig) { LeadMs = 0, TailMs = 0 };
            await rig.ConnectAsync();
            await rig.SetFreqAsync(144305);   // Hamlib 4.6 toglie il PTT da sé se la banda cambia in trasmissione, e la prima frequenza per lui è un cambio
            ptt.On(); Assert.True(sim.Ptt); await rig.SetFreqAsync(144310);
            Assert.Equal(144_310_000, sim.Main.Hz); Assert.True(sim.Ptt);
            usb.Unplug(); Assert.True(await PlugPort.Wait(() => rig.Status == DeviceStatus.Error, 30000));
            await ptt.ForceOffAsync(); Assert.True(ptt.Retry.Pending, "rilascio dato per riuscito");
            Assert.True(sim.Ptt);   // la radio è ancora in aria, e si sa
            usb.Plugged = true;
            Assert.True(await PlugPort.Wait(() => rig.Status == DeviceStatus.Connected, 30000));
            Assert.True(await PlugPort.Wait(() => !sim.Ptt && !ptt.Retry.Pending));            // rilasciata da sola
        }
        finally { sim.Stop(); port.Release(); }
    }

    /// <summary>I keyer su porta: cavo staccato in trasmissione = messaggio non riuscito, poi il tasto è su e si trasmette ancora.</summary>
    [Theory, InlineData("CW"), InlineData("FSK")]
    public async Task Keyer(string kind)
    {
        var usb = new PlugPort(); var port = new SharedPort(usb).Acquire();
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        var k = kind == "CW" ? (IDisposable)new SerialLineCwKeyer(port, PortLine.Dtr, ptt) : new FskKeyer(port, PortLine.Dtr, ptt) { PreambleLtrs = 0 };
        Task<bool> Send(string t) => k is SerialLineCwKeyer c ? c.SendAsync(t) : ((FskKeyer)k).SendAsync(t);
        var m = Send("PARIS PARIS PARIS PARIS PARIS"); Assert.True(await PlugPort.Wait(() => usb.Dtr && usb.Rts));
        usb.Unplug(); await Assert.ThrowsAnyAsync<IOException>(() => m.WaitAsync(TimeSpan.FromSeconds(20)));
        usb.Plugged = true; Assert.True(await PlugPort.Wait(() => !ptt.Retry.Pending && port.IsOpen)); Assert.False(usb.Dtr || usb.Rts);
        Assert.True(await Send("E")); Assert.False(usb.Dtr || usb.Rts);
        k.Dispose(); port.Release();
    }
}
