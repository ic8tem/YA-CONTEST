// YA-CONTEST — GPL-3.0-or-later
// Pannello SPE Expert con un amplificatore simulato: permessi, un tasto mai ripetuto se l'esito è incerto, accensione.
#pragma warning disable xUnit1031 // prove con thread: le attese bloccanti con tempo massimo sono volute
using System.Collections.Concurrent;
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Amplifier;
using YaContest.Radio.Ports;
using P = YaContest.Radio.Amplifier.SpeExpertProtocol;

namespace YaContest.Tests;

public class SpePanelTests
{
    /// <summary>Expert simulato: risponde allo stato, conferma i tasti ed esegue; si può fare sordo, muto o spento.</summary>
    sealed class Sim : IDisposable
    {
        readonly MemoryPortTransport _t; readonly Thread _th; volatile bool _stop;
        public volatile bool Off, NoAck, Ignore, Tx, Operate; public volatile int Band = 5, Input = 1, Ant = 1; public char Level = 'L'; public string Id = "20K";
        public int DelayMs; public Action<byte>? Pressed;
        /// <summary>L'impulso su RTS è finito: dal registro delle linee, che non ne perde anche col PC carico.</summary>
        public Func<bool> Pulsed = () => false;
        public ConcurrentQueue<byte> Keys { get; } = new();
        public Sim(MemoryPortTransport t) { _t = t; t.Open(); _th = new Thread(Run) { IsBackground = true }; _th.Start(); }
        void Run()
        {
            var buf = new List<byte>(); var rd = new byte[256];
            while (!_stop)
            {
                int n; try { n = _t.Read(rd, 0, rd.Length, 5); } catch { return; }
                if (Off) { buf.Clear(); if (Pulsed()) Off = false; continue; }   // si accende alla fine dell'impulso
                for (int i = 0; i < n; i++) buf.Add(rd[i]);
                while (buf.Count >= 6) { byte c = buf[4]; buf.RemoveRange(0, 6); Do(c); }
            }
        }
        void Do(byte c)
        {
            byte[] r;
            if (c == P.Status)
                r = P.StatusFrame($",{Id},{(Operate ? 'O' : 'S')},{(Tx ? 'T' : 'R')},x,{Input},{Band:00},{Ant}a,0r,{Level},0000, 0.00, 0.00, 0.0, 0.0, 33,  0,  0,N,N,");
            else
            {
                Keys.Enqueue(c); Pressed?.Invoke(c);
                if (!Ignore)
                {
                    if (DelayMs > 0) Thread.Sleep(DelayMs);
                    if (c == P.Operate) Operate = !Operate; else if (c == P.BandUp) Band++; else if (c == P.BandDown) Band--;
                    else if (c == P.Power) Level = Level == 'L' ? 'M' : Level == 'M' ? 'H' : 'L';
                    else if (c == P.Antenna) Ant = Ant % 4 + 1; else if (c == P.Input) Input = 3 - Input; else if (c == P.SwitchOff) Off = true;
                }
                if (NoAck || Off) return;
                r = new byte[] { 0xAA, 0xAA, 0xAA, 1, c, c };
            }
            try { _t.Write(r, 0, r.Length); } catch { }
        }
        public int Count(byte k) => Keys.Count(x => x == k);
        public void Dispose() { _stop = true; _th.Join(1000); }
    }

    sealed class Bench : IDisposable
    {
        public readonly MemoryPortTransport Near; public readonly SharedPort Port; public readonly Sim S; public readonly SpeExpertAmplifier A;
        public Bench(bool off = false, string id = "20K", Action<Sim>? set = null)
        {
            var (a, b) = MemoryPortTransport.CreatePair("SPE"); Near = a; Port = new SharedPort(a); S = new Sim(b) { Off = off, Id = id }; set?.Invoke(S);
            S.Pulsed = () => { lock (a.LineLog) return a.LineLog.Any(x => x is { Line: "RTS", Level: false }); };
            A = new SpeExpertAmplifier(Port, new SpeExpertSettings { PollMs = 30, ReplyTimeoutMs = 150, MaxMissedReplies = 3, ReconnectDelayMs = 100 }, false) { PowerOnPulseMs = 120, PowerOnWaitMs = 3000 };
            var t = A.OpenAsync(); try { t.Wait(4000); } catch (AggregateException) { } Assert.Equal(!off, t.IsCompletedSuccessfully);
        }
        public void Dispose() { A.Dispose(); S.Dispose(); Port.Dispose(); }
    }

    static void Ok(Task t) => Assert.True(t.Wait(6000));
    static Exception Bad(Task t) { try { Assert.True(t.Wait(6000)); } catch (AggregateException ex) { return ex.InnerException!; } throw new Xunit.Sdk.XunitException("doveva fallire"); }

    [Fact]
    public void Ogni_pulsante_preme_il_suo_tasto_una_volta()
    {
        using var b = new Bench();
        Ok(b.A.PanelTune()); Ok(b.A.PanelAntenna()); Ok(b.A.PanelInput()); Ok(b.A.PanelBacklight(true)); Ok(b.A.PanelBacklight(false)); Ok(b.A.PanelOperate()); Ok(b.A.PanelOperate());
        Assert.Equal(new[] { P.Tune, P.Antenna, P.Input, P.BacklightOn, P.BacklightOff, P.Operate }, b.S.Keys.ToArray());   // già in OPER: nessun secondo tasto
        Assert.Equal("2", b.A.Current.TxAntenna); Assert.Equal(2, b.A.Current.Input); Assert.True(b.A.Current.Operate);
        Ok(b.A.PanelPower('H')); Assert.Equal('H', b.A.Current.PowerLevel); Assert.Equal(2, b.S.Count(P.Power));
        Ok(b.A.PanelPower('L')); Assert.Equal(3, b.S.Count(P.Power));
        Ok(b.A.PanelPowerOff()); Assert.True(b.S.Off); Assert.Equal(1, b.S.Count(P.SwitchOff));
    }

    [Theory] [InlineData(0)] [InlineData(1)] [InlineData(2)]
    public void In_trasmissione_passano_solo_STBY_e_luce(int who)
    {
        using var b = new Bench(set: s => s.Operate = true);
        if (who == 0) b.S.Tx = true; else if (who == 1) b.A.RadioOnAir = () => true; else b.A.ProgramOnAir = () => true;
        foreach (var t in new[] { b.A.PanelTune(), b.A.PanelAntenna(), b.A.PanelInput(), b.A.PanelPower('H'), b.A.PanelPowerOff(), b.A.PanelOperate() }) Assert.Contains("ricezione", Bad(t).Message);
        Assert.Empty(b.S.Keys);
        Ok(b.A.PanelBacklight(true)); Ok(b.A.Standby()); Assert.False(b.S.Operate);
    }

    [Fact]
    public void TUNE_solo_in_STBY()
    {
        using var b = new Bench(set: s => s.Operate = true);
        Assert.Contains("STBY", Bad(b.A.PanelTune()).Message); Assert.Empty(b.S.Keys);
        Ok(b.A.Standby()); Ok(b.A.PanelTune()); Assert.Equal(1, b.S.Count(P.Tune));
    }

    [Fact]
    public void Tasto_senza_conferma_non_si_ripete()
    {
        using var b = new Bench(); b.S.NoAck = b.S.Ignore = true;
        foreach (var (t, k) in new (Func<Task>, byte)[] { (b.A.PanelTune, P.Tune), (b.A.PanelAntenna, P.Antenna), (b.A.PanelInput, P.Input), (() => b.A.PanelPower('H'), P.Power), (b.A.PanelOperate, P.Operate), (() => b.A.SetBand("10"), P.BandUp) })
        { Assert.Contains("Non lo ripeto", Bad(t()).Message); Assert.Equal(1, b.S.Count(k)); }
        Assert.Equal(DeviceStatus.Connected, b.A.Connection);
    }

    [Fact]
    public void Conferma_persa_ma_tasto_eseguito_va_bene()
    {
        using var b = new Bench(); b.S.NoAck = true;
        Ok(b.A.PanelAntenna()); Ok(b.A.PanelOperate()); Ok(b.A.PanelPower('H'));
        Assert.Equal(1, b.S.Count(P.Antenna)); Assert.Equal(1, b.S.Count(P.Operate)); Assert.Equal(2, b.S.Count(P.Power));
    }

    [Fact]
    public void Senza_stato_di_adesso_non_si_preme_niente()
    {
        using var b = new Bench(); b.S.Off = true;
        Assert.IsType<IOException>(Bad(b.A.PanelOperate())); Assert.IsType<IOException>(Bad(b.A.PanelAntenna())); Assert.Empty(b.S.Keys);
    }

    [Fact]
    public void Potenza_si_ferma_se_parte_la_trasmissione_a_meta()
    {
        using var b = new Bench(); b.S.Pressed = k => { if (k == P.Power) b.S.Tx = true; };
        Assert.Contains("ricezione", Bad(b.A.PanelPower('H')).Message); Assert.Equal(1, b.S.Count(P.Power));
    }

    [Fact]
    public void Lo_STBY_e_una_banda_nuova_interrompono_il_cambio_di_banda()
    {
        using var b = new Bench(set: s => { s.Operate = true; s.Band = 0; s.DelayMs = 60; });
        var up = b.A.SetBand("10"); Assert.True(SpinWait.SpinUntil(() => b.S.Count(P.BandUp) >= 1, 3000)); Ok(b.A.Standby());
        Assert.IsAssignableFrom<OperationCanceledException>(Bad(up)); Assert.False(b.S.Operate); Assert.True(b.S.Count(P.BandUp) < 5);
        int n = b.S.Count(P.BandUp);
        var old = b.A.SetBand("10"); Assert.True(SpinWait.SpinUntil(() => b.S.Count(P.BandUp) > n, 3000)); Ok(b.A.SetBand("80"));
        Assert.IsAssignableFrom<OperationCanceledException>(Bad(old)); Assert.Equal(1, b.S.Band);
    }

    [Fact]
    public void Il_cambio_di_banda_si_ferma_in_trasmissione()
    {
        using var b = new Bench(); b.A.RadioOnAir = () => true; Assert.IsAssignableFrom<OperationCanceledException>(Bad(b.A.SetBand("10"))); Assert.Empty(b.S.Keys);
        b.A.RadioOnAir = () => false; b.A.ProgramOnAir = () => true; Ok(b.A.SetBand("10")); Assert.Equal(9, b.S.Band);   // prima del PTT decide il guardiano
    }

    [Fact]
    public void Taurus_1K0_comandi_ridotti()
    {
        using var b = new Bench(id: "10T");
        foreach (var t in new[] { b.A.PanelTune(), b.A.PanelAntenna(), b.A.PanelInput(), b.A.PanelPower('H'), b.A.PanelPowerOff() }) Assert.Contains("Taurus", Bad(t).Message);
        Assert.Empty(b.S.Keys); Assert.Contains("Taurus", b.A.WhyNoPowerOn);
        Ok(b.A.PanelOperate()); Ok(b.A.Standby()); Ok(b.A.PanelBacklight(true));
        using var c = new Bench(id: "15T"); Ok(c.A.PanelTune());
    }

    [Fact]
    public void Accensione_un_solo_impulso_nell_ordine_giusto()
    {
        using var b = new Bench(off: true); lock (b.Near.LineLog) b.Near.LineLog.Clear();
        Ok(b.A.PowerOnAsync()); Assert.Equal(DeviceStatus.Connected, b.A.Connection);
        (double Ms, string Line, bool Level)[] l; lock (b.Near.LineLog) l = b.Near.LineLog.ToArray();
        Assert.Equal(new[] { ("DTR", true), ("DTR", false), ("RTS", true), ("DTR", true), ("RTS", false), ("DTR", false) }, l.Select(x => (x.Line, x.Level)).ToArray());
        Assert.True(l[3].Ms - l[2].Ms >= 110); Assert.False(b.Near.Dtr); Assert.False(b.Near.Rts); Assert.Empty(b.S.Keys);
    }

    [Fact]
    public void Accensione_rifiutata_se_e_gia_acceso()
    {
        using var b = new Bench(); lock (b.Near.LineLog) b.Near.LineLog.Clear();
        Assert.Contains("acceso", Bad(b.A.PowerOnAsync()).Message);
        // il programma non l'ha ancora visto, ma prima dell'impulso l'Expert risponde
        using var c = new Bench(off: true); lock (c.Near.LineLog) c.Near.LineLog.Clear();
        c.A.Close(); c.S.Off = false; Assert.Contains("acceso", Bad(c.A.PowerOnAsync()).Message);
        Assert.Empty(b.Near.LineLog); Assert.Empty(c.Near.LineLog);
        Assert.True(SpinWait.SpinUntil(() => c.A.Connection == DeviceStatus.Connected, 3000));
    }

    [Fact]
    public void Accensione_senza_risposta_si_dice_e_non_si_ripete()
    {
        var (near, far) = MemoryPortTransport.CreatePair("SPE"); far.Open(); using var port = new SharedPort(near);   // dall'altra parte nessuno
        using var a = new SpeExpertAmplifier(port, new SpeExpertSettings { ReplyTimeoutMs = 50, ReconnectDelayMs = 100 }, false) { PowerOnPulseMs = 50, PowerOnWaitMs = 600 };
        try { a.OpenAsync().Wait(2000); } catch (AggregateException) { }
        lock (near.LineLog) near.LineLog.Clear();
        Assert.Contains("non risponde", Bad(a.PowerOnAsync()).Message); Assert.Equal(1, near.LineLog.Count(x => x is { Line: "RTS", Level: true }));
    }

    [Fact]
    public void Accensione_non_per_rete_ne_su_porta_condivisa()
    {
        using var tcp = new SharedPort(new TcpPortTransport("127.0.0.1", 1)); using var a = new SpeExpertAmplifier(tcp, null, false);
        Assert.Contains("USB", Bad(a.PowerOnAsync()).Message);
        using var b = new Bench(off: true); b.Port.Acquire(); b.Port.Acquire(); Assert.Contains("altra funzione", Bad(b.A.PowerOnAsync()).Message); b.Port.Release(); b.Port.Release();
    }

    [Fact]
    public void Dopo_un_ricollegamento_lo_stato_si_ridice_anche_se_uguale()
    {
        using var b = new Bench(); int n = 0; b.A.StatusChanged += _ => Interlocked.Increment(ref n); b.S.Off = true;
        Assert.True(SpinWait.SpinUntil(() => b.A.Connection == DeviceStatus.Error, 4000)); b.S.Off = false;
        Assert.True(SpinWait.SpinUntil(() => b.A.Connection == DeviceStatus.Connected, 4000)); Assert.True(n >= 1);
    }

    [Fact]
    public void Scala_della_potenza_per_modello()
    {
        Assert.Equal(new double[] { 2000, 1300, 1500, 1500, 1000 }, new[] { "20K", "13K", "15K", "15T", "10T" }.Select(x => SpePanelRules.RatedW(P.ModelName(x))).ToArray());
    }
}
