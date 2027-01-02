// YA-CONTEST — GPL-3.0-or-later
// Guardiano della trasmissione (TxGuard), battito del programma (TxBeat) e freno agli errori imprevisti (FaultBrake).
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Diag;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class TxGuardTests
{
    /// <summary>L'ingresso del guardiano: le righe del programma; Die = il programma non c'è più.</summary>
    sealed class Lines : TextReader
    {
        readonly BlockingCollection<string?> _q = new();
        public void Say(string s) => _q.Add(s);
        public void Die() => _q.Add(null);
        public override string? ReadLine() => _q.Take();
    }

    const int Silence = 600;
    static (Lines In, Task<int> Run) Start(Action<GuardTarget> release, params GuardTarget[] targets)
    {
        var i = new Lines(); i.Say(TxGuard.Line(targets));
        return (i, Task.Run(() => TxGuard.Run(i, release, null, Silence, 5000, 30)));
    }
    static readonly GuardTarget A = new("hamlib", "COM5", 19200, 3073), B = new("linea", "COM6");

    [Fact]
    public async Task Programma_caduto_in_trasmissione_si_rilascia_subito_appena_la_porta_e_libera()
    {
        int busy = 3; var done = new ConcurrentQueue<string>();
        var (i, run) = Start(t => { if (t.Name == "COM5" && Interlocked.Decrement(ref busy) >= 0) throw new IOException("COM5 occupata"); done.Enqueue(t.Name); }, A, B);
        i.Say("1"); await Task.Delay(100); Assert.Empty(done);
        var sw = Stopwatch.StartNew(); i.Die();
        Assert.Equal(1, await run); Assert.Equal(new[] { "COM5", "COM6" }, done.OrderBy(x => x));
        Assert.True(sw.ElapsedMilliseconds < 4000);
    }

    [Fact]
    public async Task Uscita_normale_o_in_ricezione_nessun_comando()
    {
        int n = 0;
        var (i, run) = Start(_ => n++, A); i.Say("1"); i.Say("0"); await Task.Delay(Silence * 2); i.Die(); Assert.Equal(0, await run);
        (i, run) = Start(_ => n++, A); i.Die(); Assert.Equal(0, await run);
        Assert.Equal(0, n);
    }

    [Fact]
    public async Task Una_trasmissione_lunga_e_regolare_non_si_tocca()
    {
        int n = 0; var (i, run) = Start(_ => n++, A);
        for (int k = 0; k < 15; k++) { i.Say("1"); await Task.Delay(100); }   // due volte e mezza il silenzio ammesso
        i.Say("0"); i.Die(); Assert.Equal(0, await run); Assert.Equal(0, n);
    }

    [Fact]
    public async Task Programma_bloccato_si_prova_finche_non_risponde_di_nuovo()
    {
        int n = 0; var (i, run) = Start(_ => { Interlocked.Increment(ref n); throw new IOException("occupata"); }, A);
        i.Say("1"); Assert.True(await PlugPort.Wait(() => Volatile.Read(ref n) > 2));
        i.Say("1"); await Task.Delay(100); int after = Volatile.Read(ref n);
        for (int k = 0; k < 5; k++) { i.Say("1"); await Task.Delay(100); }
        Assert.Equal(after, n);   // ha ripreso: la sua trasmissione è regolare
        i.Say("0"); i.Die(); Assert.Equal(0, await run);
    }

    [Fact]
    public async Task Bloccato_e_poi_chiuso_a_forza_si_rilascia_di_nuovo()
    {
        int n = 0; var (i, run) = Start(_ => Interlocked.Increment(ref n), A);
        i.Say("1"); Assert.True(await PlugPort.Wait(() => n == 1)); i.Die(); Assert.Equal(1, await run); Assert.Equal(2, n);
    }

    [Fact]
    public void Gli_apparati_passano_interi_e_la_password_non_finisce_nel_registro()
    {
        var t = new GuardTarget("icom-lan", "192.168.1.20", 50001, 3081, "", User: "u", Password: "segreta");
        Assert.DoesNotContain("segreta", t.ToString());
        GuardTarget? got = null; var i = new Lines(); i.Say(TxGuard.Line(new[] { t })); i.Say("1"); i.Die();
        TxGuard.Run(i, x => got = x); Assert.Equal(t, got);
    }

    // ------------------------------------------------------------------ rilascio vero, su porte e radio finte

    [Fact]
    public void Linea_e_WinKeyer()
    {
        var usb = new PlugPort(); TxGuard.Release(B, (_, _) => usb); Assert.Equal(1, usb.Opens); Assert.False(usb.Dtr || usb.Rts || usb.IsOpen);
        var wk = new PlugPort(); SerialSettings? s = null; TxGuard.Release(new("winkeyer", "COM7"), (_, x) => { s = x; return wk; });
        Assert.Equal(1200, s!.Baud); Assert.Equal(new byte[] { 0x0B, 0, 0x0A, 0, 3 }, wk.Sent); Assert.False(wk.IsOpen);
        wk.Plugged = false; Assert.Throws<IOException>(() => TxGuard.Release(new("winkeyer", "COM7"), (_, _) => wk));   // si riproverà
    }

    [Fact]
    public void Radio_via_CAT_con_Hamlib()
    {
        if (!HamlibNative.Load()) return;   // senza Hamlib non si può provare
        var (near, far) = MemoryPortTransport.CreatePair("IC9700"); far.Open(); var sim = new Ic9700Simulator(far) { Ptt = true }; sim.Start();
        try { TxGuard.Release(new("hamlib", "COM5", 19200, 3081), (_, _) => near); Assert.False(sim.Ptt); Assert.False(near.IsOpen); } finally { sim.Stop(); }
    }

    [Fact]
    public void Radio_via_rigctld()
    {
        using var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var got = new ConcurrentQueue<string>();
        _ = Task.Run(() =>
        {
            using var c = l.AcceptTcpClient(); using var r = new StreamReader(c.GetStream()); using var w = new StreamWriter(c.GetStream()) { NewLine = "\n", AutoFlush = true };
            while (r.ReadLine() is { } q) { got.Enqueue(q); w.WriteLine(q.TrimStart('\\') switch { "f" or "get_freq" => "14025000", "m" or "get_mode" => "CW\n500", "t" or "get_ptt" => "1", "s" or "get_split_vfo" => "0\nVFOA", "j" or "get_rit" => "0", _ => "RPRT 0" }); }
        });
        TxGuard.Release(new("rigctld", "127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port));
        Assert.Contains(got, q => q is "T 0" or "\\set_ptt 0");
    }

    [Fact]
    public async Task Ricezione_ferma_anche_il_testo_CW_in_memoria()
    {
        using var rig = new FakeRig { Tx = true }; TxGuard.Receive(rig);
        Assert.False(rig.Tx); Assert.Equal("STOP RX", rig.All);
        using var off = new FakeRig { Down = true }; await Assert.ThrowsAnyAsync<Exception>(() => Task.Run(() => TxGuard.Receive(off)));
    }

    // ------------------------------------------------------------------ battito

    [Fact]
    public async Task Interfaccia_ferma_in_trasmissione_si_ferma_una_volta_per_blocco()
    {
        bool tx = false, ui = true; int stuck = 0; var sent = new ConcurrentQueue<string>(); var late = new ConcurrentQueue<Action>();
        using var b = new TxBeat(() => Volatile.Read(ref tx), a => { if (Volatile.Read(ref ui)) a(); else late.Enqueue(a); }, () => Interlocked.Increment(ref stuck), sent.Enqueue, 500, 20);
        Volatile.Write(ref ui, false); await Task.Delay(900); Assert.Equal(0, stuck);                     // ferma ma in ricezione: niente
        Volatile.Write(ref ui, true); Volatile.Write(ref tx, true); b.Nudge(); await Task.Delay(900); Assert.Equal(0, stuck);   // trasmissione regolare
        Volatile.Write(ref ui, false); Assert.True(await PlugPort.Wait(() => stuck == 1)); await Task.Delay(700); Assert.Equal(1, stuck);
        Volatile.Write(ref ui, true); while (late.TryDequeue(out var a)) a();                              // riprende, e si blocca un'altra volta
        await Task.Delay(100); Volatile.Write(ref ui, false); Assert.True(await PlugPort.Wait(() => stuck == 2));
        Volatile.Write(ref tx, false); Assert.True(await PlugPort.Wait(() => sent.Last() == "0")); Assert.Equal("0", sent.First()); Assert.Contains("1", sent);
    }

    [Fact]
    public async Task Il_battito_si_ripete_ogni_secondo_anche_se_il_guardiano_non_c_e_piu()
    {
        int n = 0; using var b = new TxBeat(() => true, a => a(), () => { }, _ => { Interlocked.Increment(ref n); throw new IOException("chiuso"); }, 5000, 20);
        Assert.True(await PlugPort.Wait(() => n >= 3, 5000));
    }

    // ------------------------------------------------------------------ errori imprevisti

    [Fact]
    public void Lo_stesso_errore_ripetuto_si_mostra_una_volta_al_minuto()
    {
        static Exception Err(bool other) { try { if (other) throw new InvalidOperationException("a"); throw new IOException("b"); } catch (Exception ex) { return ex; } }
        var f = new FaultBrake(); var t = new DateTime(2027, 1, 2, 10, 0, 0, DateTimeKind.Utc);
        Assert.True(f.IsNew(Err(true), t, out var n)); Assert.Equal(1, n);
        for (int i = 1; i <= 100; i++) Assert.False(f.IsNew(Err(true), t.AddSeconds(i), out n));           // un timer che sbaglia ogni secondo
        Assert.Equal(101, n);
        Assert.True(f.IsNew(Err(false), t.AddSeconds(100), out _));                                         // un altro errore si vede
        Assert.True(f.IsNew(Err(true), t.AddSeconds(200), out n)); Assert.Equal(1, n);                      // tornato dopo un minuto di pace
    }
}
