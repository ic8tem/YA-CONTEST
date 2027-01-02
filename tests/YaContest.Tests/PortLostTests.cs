// YA-CONTEST — GPL-3.0-or-later
// Porta caduta (cavo staccato, radio spenta) o assente all'avvio: chi la usa torna da solo quando torna la porta.
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class PortLostTests
{
    [Fact]
    public async Task Dopo_un_errore_di_lettura_la_porta_si_riapre_una_volta_sola_per_tutti()
    {
        var usb = new PlugPort { Answer = d => d }; var port = new SharedPort(usb); var faults = new List<string>();
        port.Faulted += m => { lock (faults) faults.Add(m); };
        port.Acquire(); port.Acquire();
        var rx = new List<byte>(); port.DataReceived += d => { lock (rx) rx.AddRange(d); };
        port.Dtr = true;
        usb.Unplug();
        Assert.True(await PlugPort.Wait(() => !port.IsOpen)); Assert.Single(faults);
        Assert.Throws<IOException>(() => port.Write(new byte[] { 1 }));      // non finge di aver scritto
        Assert.Throws<IOException>(() => port.Dtr = true);
        Assert.Throws<IOException>(() => port.Dtr = false);                  // tasto forse ancora giù: non è confermato
        Assert.Throws<IOException>(port.Open);                               // cavo ancora staccato
        usb.Plugged = true;
        port.Open(); port.Open(); port.Ready();                              // il secondo utente la trova già aperta
        Assert.True(port.IsOpen); Assert.Equal(2, usb.Opens); Assert.False(usb.Dtr);
        await port.WriteAsync(new byte[] { 42 });
        Assert.True(await PlugPort.Wait(() => { lock (rx) return rx.Contains(42); }));
        port.Release(); Assert.True(port.IsOpen);
        port.Release(); Assert.False(port.IsOpen); Assert.False(usb.IsOpen);
    }

    [Fact]
    public async Task Una_scrittura_persa_non_chiude_la_porta()
    {
        bool fail = true;
        var usb = new PlugPort { Answer = _ => { if (fail) { fail = false; throw new IOException("persa"); } return null; } };
        var port = new SharedPort(usb); port.Open();
        await Assert.ThrowsAsync<IOException>(() => port.WriteAsync(new byte[] { 1 }));
        await port.WriteAsync(new byte[] { 2 }); Assert.True(port.IsOpen); Assert.Equal(1, usb.Opens);
        port.Close();
    }

    [Fact]
    public async Task Il_rotore_torna_da_solo_quando_torna_il_cavo()
    {
        var usb = new PlugPort { Answer = d => d[0] == (byte)'C' ? Encoding.ASCII.GetBytes("AZ=123\r") : null };
        using var r = new Gs232Rotator(new SharedPort(usb).Acquire()) { PollIntervalMs = 20, ReconnectDelayMs = 50 };
        await r.ConnectAsync(); Assert.Equal(123.0, r.AzimuthDeg);
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Error));
        await Task.Delay(200); Assert.NotEqual(DeviceStatus.Connected, r.Status);
        usb.Plugged = true;
        Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Connected)); Assert.Equal(2, usb.Opens);
    }

    /// <summary>La radio Icom vista da Hamlib in UDP: con la porta caduta il ponte deve restare in piedi (un errore lì chiudeva il programma).</summary>
    [Fact]
    public async Task Il_ponte_di_Hamlib_resta_in_piedi_con_la_porta_caduta()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var b = new HamlibBridge(port); b.Start();
        using var u = new UdpClient(); var to = new IPEndPoint(IPAddress.Loopback, b.TcpPort);
        u.Send(new byte[] { 1 }, 1, to); Assert.True(await PlugPort.Wait(() => usb.Sent.Count == 1));
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => !port.IsOpen));
        u.Send(new byte[] { 2 }, 1, to); Assert.True(await PlugPort.Wait(() => b.BytesToPort == 2));
        usb.Plugged = true; port.Open();
        u.Send(new byte[] { 3 }, 1, to); Assert.True(await PlugPort.Wait(() => usb.Sent.Count == 2));
        Assert.Equal(new byte[] { 1, 3 }, usb.Sent);
        port.Close();
    }

    [Fact]
    public async Task Porta_assente_all_avvio_il_PTT_rifiuta_e_poi_funziona()
    {
        var usb = new PlugPort { Plugged = false }; var port = new SharedPort(usb);
        Assert.Throws<IOException>(() => port.Acquire()); Assert.Equal(0, port.RefCount);
        port.Acquire(later: true); Assert.Equal(1, port.RefCount); Assert.False(port.IsOpen); Assert.Contains("COM8", port.LastError);
        using var p = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        string why = ""; p.Refused += m => why = m;
        Assert.Throws<IOException>(p.On); Assert.Contains("non esiste", why); Assert.False(p.IsOn);   // il messaggio non parte
        usb.Plugged = true;
        p.On(); Assert.True(usb.Rts); p.Off(); Assert.False(usb.Rts);
        // staccata e riattaccata mentre si riceve: il PTT seguente la riapre
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => !port.IsOpen)); usb.Plugged = true;
        p.On(); Assert.True(usb.Rts); p.Off(); Assert.False(usb.Rts);
        port.Release();
    }

    [Fact]
    public async Task Porta_seriale_che_non_esiste_resta_registrata_e_si_lascia_senza_errori()
    {
        var m = new SerialPortManager(); var s = new SerialSettings(9600);
        string name = OperatingSystem.IsWindows() ? "COM251" : "/dev/ttyPROVA251";
        Assert.ThrowsAny<Exception>(() => m.Acquire(name, s)); Assert.Null(m.Find(name));
        var p = m.Acquire(name, s, later: true); Assert.Same(p, m.Find(name)); Assert.False(p.IsOpen);
        using (var r = new Gs232Rotator(p) { ReconnectDelayMs = 30 }) await Assert.ThrowsAnyAsync<Exception>(() => r.ConnectAsync());
        Assert.Null(m.Find(name)); Assert.Throws<IOException>(p.Ready);      // lasciata da tutti: non si riapre più
    }

    [Fact]
    public void Si_trasmette_senza_PTT_solo_se_lo_si_e_scelto()
    {
        Assert.False(PttController.Missing("vox", true, null));
        Assert.False(PttController.Missing("cat", false, null));             // nessuna radio scelta: si lavora a mano o col VOX
        Assert.True(PttController.Missing("cat", true, null));
        Assert.True(PttController.Missing("dtr", false, null)); Assert.True(PttController.Missing("rts", true, null));
        using var p = new PttController(PttMethod.None); Assert.False(PttController.Missing("rts", true, p));
    }
}
