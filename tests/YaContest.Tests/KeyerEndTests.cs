// YA-CONTEST — GPL-3.0-or-later
// Keyer CW, FSK e CW audio: porta staccata, fine del messaggio col PTT aperto, Esc che non blocca l'interfaccia, messaggi in coda.
using System.Diagnostics;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Radio.IpTrx;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class KeyerEndTests
{
    static (Func<string, Task<bool>> Send, Action Abort, Func<bool> Busy, IDisposable K) Keyer(string kind, SharedPort port, PttController? ptt)
    {
        if (kind == "FSK") { var f = new FskKeyer(port, PortLine.Dtr, ptt) { PreambleLtrs = 0, Baud = 300 }; return (f.SendAsync, f.Abort, () => f.IsSending, f); }
        var k = new SerialLineCwKeyer(port, PortLine.Dtr, ptt); k.SetSpeed(60); return (k.SendAsync, k.Abort, () => k.IsSending, k);
    }

    [Theory, InlineData("CW"), InlineData("FSK")]
    public async Task Esc_non_aspetta_una_radio_che_tace(string kind)
    {
        using var rig = new FakeRig(); await rig.ConnectAsync();
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var ptt = new PttController(PttMethod.Cat, null, rig) { LeadMs = 0, TailMs = 0 };
        var k = Keyer(kind, port, ptt); using var kk = k.K;
        var t = k.Send("PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS");
        Assert.True(await PlugPort.Wait(() => rig.Tx));
        rig.Answers.Reset();
        var sw = Stopwatch.StartNew(); k.Abort(); _ = ptt.ForceOffAsync();
        Assert.True(sw.ElapsedMilliseconds < 1000, $"Esc ha aspettato {sw.ElapsedMilliseconds} ms");   // prima: 3000
        Assert.False(ptt.IsOn); Assert.True(ptt.Retry.Pending);
        rig.Answers.Set();
        Assert.False(await t); Assert.True(await PlugPort.Wait(() => !rig.Tx && !ptt.Retry.Pending));
        port.Close();
    }

    [Fact]
    public async Task Esc_mentre_il_PTT_si_sta_chiudendo_non_aspetta_e_non_taglia_la_trasmissione_dopo()
    {
        using var rig = new FakeRig(mute: false); await rig.ConnectAsync();
        using var ptt = new PttController(PttMethod.Cat, null, rig) { LeadMs = 0, TailMs = 0 };
        rig.Answers.Reset();
        var on = ptt.OnAsync(); await Task.Delay(200);
        var sw = Stopwatch.StartNew(); var off = ptt.ForceOffAsync(); Assert.True(sw.ElapsedMilliseconds < 1000);
        rig.Answers.Set(); await on; await off;
        Assert.True(await PlugPort.Wait(() => !rig.Tx)); Assert.False(ptt.IsOn);
        ptt.On(); await Task.Delay(100); Assert.True(rig.Tx); ptt.Off(); Assert.False(rig.Tx);
    }

    [Theory, InlineData("CW"), InlineData("FSK")]
    public async Task Porta_staccata_il_messaggio_non_sembra_trasmesso(string kind)
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        var k = Keyer(kind, port, ptt); using var kk = k.K;
        Assert.True(await k.Send("E"));
        // staccata prima: non parte, e il QSO resta nei campi
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => !port.IsOpen));
        var tx = new TxAttempt();
        var ex = await Assert.ThrowsAsync<IOException>(() => tx.Follow(k.Send("TU"), 5000)); Assert.Contains("COM8", ex.Message); Assert.False(tx.Started.IsCompleted);
        Assert.False(ptt.Retry.Pending);                                     // mai andata in aria: nessun allarme
        // riattaccata: il messaggio dopo va in aria senza riaprire le impostazioni
        usb.Plugged = true; int n = usb.Lines.Count;
        Assert.True(await k.Send("E")); Assert.Contains("DTR+", usb.Lines.Skip(n)); Assert.Contains("RTS+", usb.Lines.Skip(n));
        // staccata a metà: interrotto, non trasmesso
        var t = k.Send("PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS PARIS");
        Assert.True(await PlugPort.Wait(() => usb.Rts)); await Task.Delay(50); usb.Unplug();
        await Assert.ThrowsAnyAsync<IOException>(() => t);
        usb.Plugged = true; Assert.True(await PlugPort.Wait(() => !ptt.Retry.Pending)); Assert.False(usb.Dtr || usb.Rts);
        port.Close();
    }

    [Theory, InlineData("CW"), InlineData("FSK")]
    public async Task Un_messaggio_finisce_quando_il_PTT_e_aperto(string kind)
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 150 };
        var k = Keyer(kind, port, ptt); using var kk = k.K;
        Assert.True(await k.Send("E")); Assert.False(usb.Rts); Assert.False(ptt.IsOn); Assert.False(k.Busy());
        // due in coda: un PTT solo, e il secondo finisce a PTT aperto
        int n = usb.Lines.Count; var a = k.Send("PARIS"); var b = k.Send("E");
        Assert.True(await a); Assert.True(await b); Assert.False(usb.Rts);
        Assert.Equal("RTS+ RTS-", string.Join(" ", usb.Lines.Skip(n).Where(x => x.StartsWith("RTS"))));
        port.Close();
    }

    [Fact]
    public async Task FSK_su_UART_assente_si_dice_e_si_riprova()
    {
        using var f = new FskKeyer(OperatingSystem.IsWindows() ? "COM251" : "/dev/ttyPROVA251");
        Assert.NotEqual("", f.UartError);
        await Assert.ThrowsAsync<IOException>(() => f.SendAsync("TU")); await Assert.ThrowsAsync<IOException>(() => f.SendAsync("TU"));
    }

    // ------------------------------------------------------------------ CW audio

    /// <summary>Scheda audio finta: suona per la durata dei campioni (accorciata) e segna chi taglia chi.</summary>
    sealed class Sound
    {
        long _end; public int Cuts, Stops; public readonly List<double> Seconds = new();
        public bool Playing => Environment.TickCount64 < Interlocked.Read(ref _end);
        public void Play(float[] a, int rate) { if (Playing) Cuts++; lock (Seconds) Seconds.Add(a.Length / (double)rate); Interlocked.Exchange(ref _end, Environment.TickCount64 + a.Length * 1000L / rate); }
        public void Stop() { if (Playing) Stops++; Interlocked.Exchange(ref _end, 0); }
    }

    [Fact]
    public async Task CW_audio_il_secondo_messaggio_aspetta_il_primo_col_PTT_chiuso()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open(); var s = new Sound();
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 50 };
        using var k = new AudioCwKeyer(s.Play, () => s.Playing, s.Stop, ptt); k.SetSpeed(60);
        var echo = new System.Text.StringBuilder(); k.Echo += c => echo.Append(c);
        var a = k.SendAsync("TEST "); var b = k.SendAsync("TU ");
        Assert.True(await a); Assert.False(b.IsCompleted); Assert.True(await b);
        Assert.Equal(0, s.Cuts); Assert.Equal(2, s.Seconds.Count); Assert.Equal("TEST TU ", echo.ToString());
        Assert.Equal("RTS+ RTS-", usb.LineLog); Assert.False(k.IsSending);
        // tastiera: le lettere battute mentre una suona escono tutte, unite
        s.Seconds.Clear(); int full = AudioCwKeyer.Samples("PARIS", 60, 50, 700, 48000).Length;
        Assert.All(await Task.WhenAll("PARIS".Select(c => k.SendAsync(c.ToString()))), Assert.True);
        Assert.Equal(0, s.Cuts); Assert.True(s.Seconds.Count < 5); Assert.Equal(full / 48000.0, s.Seconds.Sum(), 2);
        port.Close();
    }

    [Fact]
    public async Task CW_audio_Esc_ferma_tutto_e_TUNE_non_taglia()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open(); var s = new Sound();
        using var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        using var k = new AudioCwKeyer(s.Play, () => s.Playing, s.Stop, ptt); k.SetSpeed(10);
        var a = k.SendAsync("PARIS PARIS PARIS"); var b = k.SendAsync("TU");
        Assert.True(await PlugPort.Wait(() => s.Playing));
        Assert.False(await k.TuneAsync(TimeSpan.FromSeconds(1), default));   // c'è un messaggio: TUNE non parte
        k.Abort(); Assert.False(await a); Assert.False(await b); Assert.Single(s.Seconds); Assert.False(usb.Rts);
        k.SetSpeed(60); Assert.True(await k.SendAsync("E"));                 // e dopo si trasmette ancora
        using var stop = new CancellationTokenSource(150);
        Assert.True(await k.TuneAsync(TimeSpan.FromSeconds(20), stop.Token)); Assert.False(s.Playing); Assert.False(usb.Rts);
        port.Close();
    }

    // ------------------------------------------------------------------ TUNE e IP-TRX-CTRL

    [Fact]
    public async Task TUNE_durante_una_macro_CW_non_parte_e_la_macro_continua()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var k = new SerialLineCwKeyer(port, PortLine.Dtr); k.SetSpeed(40);
        var t = k.SendAsync("PARIS"); Assert.True(await PlugPort.Wait(() => k.IsSending));
        Assert.False(await k.TuneAsync(TimeSpan.FromSeconds(1), default)); Assert.True(k.IsSending);   // «occupato», non «non so farlo»
        Assert.True(await t); port.Close();
    }

    [Fact]
    public async Task Una_macro_durante_il_TUNE_parte_dopo()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using var k = new SerialLineCwKeyer(port, PortLine.Dtr); k.SetSpeed(60);
        var tune = k.TuneAsync(TimeSpan.FromMilliseconds(400), default); var t = k.SendAsync("E");
        Assert.True(await tune); Assert.True(await t); Assert.Equal("DTR+ DTR- DTR+ DTR-", usb.LineLog);   // prima: il punto apriva il tasto a metà TUNE
        port.Close();
    }

    [Fact]
    public async Task Due_macro_con_IP_TRX_CTRL_durano_la_somma()
    {
        using var srv = new FakeIpTrxServer();
        var key = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32); srv.ClientKey = key;
        using var client = new IpTrxClient(new IpTrxClientSettings { Host = "127.0.0.1", ControlPort = srv.ControlPort, AudioPort = srv.AudioPort, MasterKey = key, Callsign = "IK0TEST", AppVersion = "0.5.0", Wideband = WidebandMode.Never });
        var rig = new IpTrxRig(client); await rig.ConnectAsync(); Assert.True(await PlugPort.Wait(() => rig.CanSendMorse));
        using var k = new IpTrxCwKeyer(rig); k.SetSpeed(40); int one = MorseTiming.DurationMs("PARIS PARIS", 40);
        var on = new List<bool>(); k.SendingChanged += v => on.Add(v);
        var sw = Stopwatch.StartNew(); var a = k.SendAsync("PARIS PARIS "); var b = k.SendAsync("PARIS PARIS ");
        Assert.True(await a); long first = sw.ElapsedMilliseconds; Assert.True(k.IsSending);
        Assert.True(await b); long both = sw.ElapsedMilliseconds;
        Assert.True(first >= one - 30, $"{first} ms"); Assert.True(both >= 2 * one - 30, $"{both} ms, attesi almeno {2 * one}");   // prima: la durata di una
        Assert.False(k.IsSending); Assert.Equal(new[] { true, false }, on);
        a = k.SendAsync("PARIS PARIS PARIS "); b = k.SendAsync("PARIS PARIS PARIS "); k.Abort();
        Assert.False(await a); Assert.False(await b); Assert.False(k.IsSending);   // Esc le ferma tutte e due
        sw.Restart(); Assert.True(await k.SendAsync("E ")); Assert.True(sw.ElapsedMilliseconds < one, "il tempo di quelle fermate non conta più");
    }
}
