// YA-CONTEST — GPL-3.0-or-later
// PTT che la radio o la porta non rilasciano: stato «forse in trasmissione», ritenti, tempo massimo di trasmissione.
using Xunit;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

public class PttReleaseTests
{
    /// <summary>Radio finta: può rifiutare i comandi, tacere o perdere il CAT.</summary>
    sealed class PttRig : RigBase
    {
        public volatile bool Fail, FailOff, CatDown, Tx;
        public readonly ManualResetEventSlim Answers = new(true);
        public readonly System.Collections.Concurrent.ConcurrentQueue<bool> Cmds = new();
        public PttRig() : base("prova") { PollIntervalMs = 20; ReconnectDelayMs = 50; }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() { if (CatDown) throw new IOException("CAT caduto"); Publish(State with { FreqKHz = 14025, RawMode = "CW", Mode = Mode.CW }); }
        protected override void DoSetPtt(bool on)
        {
            Answers.Wait(20000);
            if (Fail || FailOff && !on) throw new IOException("nessuna risposta");
            Tx = on; Cmds.Enqueue(on);
        }
        protected override void DoSetFreq(double khz) { }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    static async Task<bool> Aspetta(Func<bool> ok)
    {
        for (int i = 0; i < 1000 && !ok(); i++) await Task.Delay(20);
        return ok();
    }

    static PttController Cat(IRig r, int retryMs = 30, int waitMs = 3000)
    {
        var p = new PttController(PttMethod.Cat, null, r) { LeadMs = 0, TailMs = 0 };
        p.Retry.RetryMs = retryMs; p.Retry.WaitMs = waitMs;
        return p;
    }

    [Fact]
    public async Task La_radio_rifiuta_il_rilascio_e_si_ritenta_finche_riesce()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        using var p = Cat(r);
        p.On(); Assert.True(r.Tx); Assert.False(p.Retry.Stuck);
        r.FailOff = true;
        p.Off();
        Assert.True(p.Retry.Stuck); Assert.True(r.Tx);          // non confermato: forse in trasmissione
        await Task.Delay(200); Assert.True(p.Retry.Stuck);
        r.FailOff = false;
        Assert.True(await Aspetta(() => !p.Retry.Stuck)); Assert.False(r.Tx);
        p.On(); p.Off(); Assert.False(p.Retry.Stuck); Assert.False(r.Tx);   // giro normale
    }

    [Fact]
    public async Task CAT_caduto_in_trasmissione_si_rilascia_quando_torna()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        using var p = Cat(r);
        p.On();
        r.CatDown = true; Assert.True(await Aspetta(() => r.Status != DeviceStatus.Connected));
        p.ForceOff(); Assert.True(p.Retry.Stuck); Assert.True(r.Tx);
        r.CatDown = false;
        Assert.True(await Aspetta(() => !p.Retry.Stuck)); Assert.False(r.Tx);
    }

    [Fact]
    public async Task La_radio_tace_l_attesa_scaduta_si_segnala()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        using var p = Cat(r, waitMs: 200);
        p.On();
        r.Answers.Reset();
        p.Off(); Assert.True(p.Retry.Stuck);
        r.Answers.Set();
        Assert.True(await Aspetta(() => !p.Retry.Stuck)); Assert.False(r.Tx);

        // PTT chiuso senza risposta: il messaggio non parte, e se la radio ci arriva tardi si rilascia
        string why = ""; p.Refused += s => why = s;
        r.Answers.Reset();
        Assert.Throws<IOException>(p.On);
        Assert.NotEqual("", why); Assert.False(p.IsOn); Assert.True(p.Retry.Pending);
        r.Answers.Set();
        Assert.True(await Aspetta(() => !p.Retry.Pending)); Assert.False(r.Tx);
        Assert.Equal("TFTF", string.Concat(r.Cmds.Select(x => x ? "T" : "F")));
    }

    [Fact]
    public async Task Una_trasmissione_nuova_ferma_i_ritenti()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        using var p = Cat(r);
        p.On(); r.FailOff = true; p.Off(); Assert.True(p.Retry.Stuck);
        p.On(); Assert.False(p.Retry.Stuck);
        r.FailOff = false; int n = r.Cmds.Count;
        await Task.Delay(300);
        Assert.Equal(n, r.Cmds.Count); Assert.True(r.Tx);       // nessun ritento l'ha tagliata
        p.Off(); Assert.False(r.Tx);

        // trasmissione voluta per un'altra via (keyer): si aspetta che finisca; Esc invece ritenta subito
        bool busy = true; p.Retry.Busy = () => busy;
        p.On(); r.FailOff = true; p.Off(); r.FailOff = false;
        await Task.Delay(300); Assert.True(p.Retry.Stuck); Assert.True(r.Tx);
        p.ForceOff(); Assert.True(await Aspetta(() => !p.Retry.Stuck)); Assert.False(r.Tx);
    }

    [Fact]
    public async Task Senza_trasmettere_non_ci_sono_allarmi_e_un_no_della_radio_non_e_un_dubbio()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        using var p = Cat(r);
        r.Fail = true;
        p.ForceOff(); await Task.Delay(100); Assert.False(p.Retry.Pending);           // Esc in ricezione
        r.CatDown = true; Assert.True(await Aspetta(() => r.Status != DeviceStatus.Connected));
        Assert.Throws<IOException>(p.On); Assert.False(p.Retry.Pending);              // il comando non è nemmeno partito
    }

    [Fact]
    public async Task Alla_chiusura_si_prova_ancora()
    {
        using var r = new PttRig(); await r.ConnectAsync();
        var p = Cat(r, retryMs: 60000);
        p.On(); r.FailOff = true; p.Off(); Assert.True(p.Retry.Stuck);
        r.FailOff = false;
        p.Dispose();
        Assert.False(r.Tx); Assert.False(p.Retry.Stuck);
    }

    /// <summary>Porta USB che si può staccare: le linee restano com'erano finché non la si riapre.</summary>
    sealed class UsbPort : IPortTransport
    {
        public volatile bool Plugged = true, Dead; bool _open, _dtr, _rts;
        public string Name => "COM9";
        /// <summary>Chiamata una volta, mentre si guarda se la porta è aperta: in quel momento la chiude un altro.</summary>
        public Action? Meanwhile;
        public bool IsOpen { get { bool was = _open; Interlocked.Exchange(ref Meanwhile, null)?.Invoke(); return was; } }
        public bool HasControlLines => true;
        public void Open() { if (!Plugged) throw new IOException("COM9 non esiste"); _open = true; Dead = false; _dtr = _rts = false; }
        public void Close() => _open = false;
        public void Write(byte[] b, int o, int n) { if (Dead) throw new IOException("staccata"); }
        public int Read(byte[] b, int o, int n, int ms) { Thread.Sleep(Math.Min(ms, 20)); return 0; }
        public bool Dtr { get => _dtr; set { if (Dead) throw new IOException("staccata"); _dtr = value; } }
        public bool Rts { get => _rts; set { if (Dead) throw new IOException("staccata"); _rts = value; } }
        public void Dispose() { }
        public void Unplug() { Plugged = false; Dead = true; }
    }

    [Fact]
    public async Task Porta_staccata_in_trasmissione_PTT_e_tasto_si_rilasciano_al_ritorno()
    {
        var usb = new UsbPort(); var port = new SharedPort(usb); port.Open();
        using var p = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        using var k = new SerialLineCwKeyer(port, PortLine.Dtr, p);
        p.Retry.RetryMs = k.Retry.RetryMs = 30;
        using var stop = new CancellationTokenSource();
        var tune = k.TuneAsync(TimeSpan.FromSeconds(60), stop.Token);
        Assert.True(await Aspetta(() => usb.Dtr && usb.Rts));
        usb.Unplug(); stop.Cancel(); await tune;
        Assert.True(k.Retry.Stuck); Assert.True(p.Retry.Stuck);
        await Task.Delay(200); Assert.True(k.Retry.Stuck && p.Retry.Stuck);
        usb.Plugged = true;
        Assert.True(await Aspetta(() => !k.Retry.Stuck && !p.Retry.Stuck));
        Assert.True(port.IsOpen); Assert.False(usb.Dtr || usb.Rts);
        port.Close();
    }

    /// <summary>PTT e CW sulla stessa porta caduta: il ritento di uno la chiude mentre l'altro sta per abbassare la sua linea. Non è un rilascio riuscito.</summary>
    [Fact]
    public async Task Porta_chiusa_da_un_altro_mentre_si_rilascia_resta_in_dubbio()
    {
        var usb = new UsbPort(); var port = new SharedPort(usb); port.Open();
        using var p = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 };
        p.Retry.RetryMs = 30;
        p.On(); usb.Unplug(); usb.Meanwhile = port.Close;
        p.Off(); Assert.Null(usb.Meanwhile); Assert.True(p.Retry.Stuck);
        await Task.Delay(200); Assert.True(p.Retry.Stuck);
        usb.Plugged = true;
        Assert.True(await Aspetta(() => !p.Retry.Stuck)); Assert.True(port.IsOpen); Assert.False(usb.Rts);
        port.Close();
    }

    [Fact]
    public async Task Keyer_su_linea_un_messaggio_normale_non_lascia_niente_in_sospeso()
    {
        var usb = new UsbPort(); var port = new SharedPort(usb); port.Open();
        using var k = new SerialLineCwKeyer(port, PortLine.Dtr); k.SetSpeed(60);
        Assert.True(await k.SendAsync("E E"));
        Assert.True(await Aspetta(() => !k.IsSending)); Assert.False(k.Retry.Pending); Assert.False(usb.Dtr);
        k.Abort(); Assert.False(k.Retry.Pending);
        port.Close();
    }

    [Fact]
    public void Tempo_massimo_avvisa_ferma_e_riparte_a_ogni_messaggio_o_carattere()
    {
        var t0 = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        DateTime At(double s) => t0.AddSeconds(s);
        var l = new TxLimit();
        Assert.Equal(TxLimitStep.None, l.Check(true, 120, At(0)));
        Assert.Equal(TxLimitStep.None, l.Check(true, 120, At(109)));
        Assert.Equal(TxLimitStep.Warn, l.Check(true, 120, At(110)));
        Assert.Equal(TxLimitStep.None, l.Check(true, 120, At(111)));   // avvisa una volta
        l.Touch(At(115));                                             // un carattere scritto
        Assert.Equal(TxLimitStep.None, l.Check(true, 120, At(130)));
        Assert.Equal(TxLimitStep.Warn, l.Check(true, 120, At(225)));
        Assert.Equal(TxLimitStep.Stop, l.Check(true, 120, At(235)));
        Assert.Equal(TxLimitStep.None, l.Check(true, 120, At(236)));
        Assert.Equal(TxLimitStep.Stop, l.Check(true, 120, At(355)));   // ancora in aria: si ferma di nuovo

        l = new TxLimit();                                            // CQ ripetuto: un messaggio da 8 s ogni 11
        for (int i = 0; i < 100; i++)
        {
            Assert.Equal(TxLimitStep.None, l.Check(true, 20, At(i * 11))); Assert.Equal(TxLimitStep.None, l.Check(true, 20, At(i * 11 + 8)));
            Assert.Equal(TxLimitStep.None, l.Check(false, 20, At(i * 11 + 9)));
        }
        for (int i = 0; i < 1000; i++) Assert.Equal(TxLimitStep.None, l.Check(true, 0, At(i * 10)));   // spento
    }
}
