// YA-CONTEST — GPL-3.0-or-later
// IC-9700 con i due ricevitori (log sempre sul MAIN) e trasmissione letta dalla radio. Con Hamlib vera e una radio finta;
// senza Hamlib quelle prove si dichiarano saltate, restano quelle sulla sola logica.
#pragma warning disable xUnit1031
using System.Net;
using System.Net.Sockets;
using Xunit;
using Xunit.Abstractions;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

public class Ic9700Tests
{
    readonly ITestOutputHelper _out;
    public Ic9700Tests(ITestOutputHelper o) { _out = o; }

    static bool Wait(Func<bool> ok, int ms = 6000) { var t = Environment.TickCount64; while (Environment.TickCount64 - t < ms) { if (ok()) return true; Thread.Sleep(20); } return ok(); }

    void WithRadio(Action<HamlibRig, Ic9700Simulator> test, bool followMain = true, HamlibPttType ptt = HamlibPttType.Rig, Action<Ic9700Simulator>? before = null, double start = 144300, bool? old = false)
    {
        if (!HamlibNative.Load()) { _out.WriteLine("SALTATO: " + HamlibNative.Error); return; }
        // old: false = la prova chiede una Hamlib che sceglie MAIN e SUB, true = una che non lo fa, null = vanno bene tutte
        if (followMain && old is bool o && o == HamlibNative.SelectsMainSub) { _out.WriteLine("SALTATO: " + HamlibNative.Version); return; }
        var (near, far) = MemoryPortTransport.CreatePair("IC9700"); far.Open();
        var p = new SharedPort(near); p.Acquire();
        var sim = new Ic9700Simulator(far); before?.Invoke(sim); sim.Start();
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3081, SharedPort = p, PttType = ptt, FollowMain = followMain, ReadTx = true }) { PollIntervalMs = 100 };
            Assert.True(rig.ConnectAsync().Wait(15000));
            Assert.Equal(start, rig.FreqKHz, 3);
            Thread.Sleep(600);   // passa la memoria di Hamlib
            lock (sim.Log) sim.Log.Clear();   // quello che Hamlib manda da sola collegandosi non conta
            test(rig, sim);
        }
        finally { sim.Stop(); p.Release(); }
    }

    [Fact]
    public void Scelto_il_SUB_sulla_radio_il_log_resta_sul_MAIN() => WithRadio((rig, sim) =>
    {
        int freq = 0, modes = 0; rig.ModeChanged += _ => modes++; rig.FrequencyChanged += r => { if (Math.Abs(r.FreqKHz - 144300) > 0.01) freq++; };
        sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.Equal(432200, rig.ListenKHz, 3);
        Assert.Equal(144300, rig.FreqKHz, 3);
        Assert.Equal(Mode.SSB, rig.Mode);   // il SUB è in CW
        Assert.Equal(0, modes);
        sim.Sub.Hz = 432_210_000;
        Assert.True(Wait(() => Math.Abs(rig.ListenKHz - 432210) < 0.01));
        sim.SubSelected = false;
        Assert.True(Wait(() => rig.ListenKHz == 0));
        sim.Main.Hz = 144_320_000;
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 144320) < 0.01));
        Assert.Equal("", sim.Selections());   // nessun comando ai ricevitori senza un clic
    });

    [Fact]
    public void Il_clic_scambia_MAIN_e_SUB() => WithRadio((rig, sim) =>
    {
        Assert.False(rig.SwapMainSubAsync().Result);   // si ascolta il MAIN: niente da scambiare
        sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.True(rig.SwapMainSubAsync().Result);
        Assert.Equal("07 D0,07 B0", sim.Selections());
        Assert.Equal((432_200_000, 144_300_000, false), (sim.Main.Hz, sim.Sub.Hz, sim.SubSelected));
        Assert.Equal(432200, rig.FreqKHz, 3);
        Assert.Equal(0, rig.ListenKHz);
        Thread.Sleep(1200);   // e resta così alle letture dopo
        Assert.Equal((432200, 0), (Math.Round(rig.FreqKHz), rig.ListenKHz));
    });

    [Fact]
    public void Banda_del_MAIN_cambiata_sul_pannello_il_clic_non_scambia_niente() => WithRadio((rig, sim) =>
    {
        // l'operatore porta il MAIN a 432 e il SUB a 1296: dalla sola frequenza sembra il SUB
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.False(rig.SwapMainSubAsync().Result);
        Assert.Equal("07 D0", sim.Selections());
        Assert.Equal(432_200_000, sim.Main.Hz);
        Assert.Equal((432200, 0), (Math.Round(rig.FreqKHz), rig.ListenKHz));
    });

    // ------------------------------------------------------------------ il MAIN dev'essere certo prima di trasmettere e di registrare

    [Fact]
    public void Banda_del_MAIN_cambiata_sul_pannello_prima_di_trasmettere_si_scopre() => WithRadio((rig, sim) =>
    {
        Assert.Equal(MainCheck.Same, rig.CheckMainAsync().Result);   // al collegamento: si accerta una volta
        Assert.False(rig.MainDoubt); Assert.Equal("07 D0", sim.Selections());
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000; sim.Main.Mode = 3;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.True(rig.MainDoubt); Assert.Equal(144300, rig.FreqKHz, 3);   // sembra il SUB: non ci si fida
        Assert.Equal(MainCheck.Moved, rig.CheckMainAsync().Result);
        Assert.Equal((432200, 0, false), (Math.Round(rig.FreqKHz), rig.ListenKHz, rig.MainDoubt));
        Assert.Equal(Mode.CW, rig.Mode);
        Assert.Equal(MainCheck.Same, rig.CheckMainAsync().Result);   // adesso è certo: nessun altro comando
        Assert.Equal("07 D0,07 D0", sim.Selections());
        Thread.Sleep(1200); Assert.Equal((432200, 0, false), (Math.Round(rig.FreqKHz), rig.ListenKHz, rig.MainDoubt));
    });

    /// <summary>Un messaggio non aspetta la radio se un giro di letture ha appena visto la banda; col dubbio, o dopo un cambio di banda, sì.</summary>
    [Fact]
    public void Banda_appena_letta_si_risponde_senza_aspettare_la_radio() => WithRadio((rig, sim) =>
    {
        sim.Baud = 19200; rig.CheckMainAsync().Wait(5000); Thread.Sleep(600);
        int subito = 0; for (int i = 0; i < 20; i++) { Thread.Sleep(37); var t = rig.CheckMainAsync(); if (t.IsCompleted) subito++; Assert.Equal(MainCheck.Same, t.Result); }
        Assert.InRange(subito, 15, 20);
        sim.SubSelected = true; Assert.True(Wait(() => rig.MainDoubt));
        var q = rig.CheckMainAsync(); Assert.False(q.IsCompleted); Assert.Equal(MainCheck.Same, q.Result); Assert.EndsWith("07 D0,07 D1", sim.Selections());
    });

    [Fact]
    public void Anche_un_cambio_dopo_lultima_lettura_si_scopre() => WithRadio((rig, sim) =>
    {
        Assert.Equal(MainCheck.Same, rig.CheckMainAsync().Result);
        rig.PollIntervalMs = 60_000; Thread.Sleep(2000);   // nessun altro giro di letture, e l'ultimo è vecchio (oltre 400 ms: a PC carico 800 non bastavano)
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000;
        Assert.False(rig.MainDoubt);
        Assert.Equal(MainCheck.Moved, rig.CheckMainAsync().Result); Assert.Equal(432200, rig.FreqKHz, 3);
    });

    [Fact]
    public void Se_era_davvero_il_SUB_si_torna_ad_ascoltarlo() => WithRadio((rig, sim) =>
    {
        sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0 && rig.MainDoubt));
        Assert.Equal("", sim.Selections());
        Assert.Equal(MainCheck.Same, rig.CheckMainAsync().Result);
        Assert.Equal("07 D0,07 D1", sim.Selections()); Assert.True(sim.SubSelected);
        Thread.Sleep(1200);
        Assert.Equal((144300, 432200, false), (Math.Round(rig.FreqKHz), Math.Round(rig.ListenKHz), rig.MainDoubt));
        Assert.Equal(Mode.SSB, rig.Mode);
        rig.SetPttAsync(true).Wait(3000); Assert.True(sim.Ptt); rig.SetPttAsync(false).Wait(3000);
        Assert.Equal("07 D0,07 D1", sim.Selections());   // finché la banda letta non cambia non si tocca più niente
    });

    [Fact]
    public void Il_PTT_dal_CAT_non_parte_su_una_banda_che_il_log_non_sa() => WithRadio((rig, sim) =>
    {
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.ThrowsAny<AggregateException>(() => rig.SetPttAsync(true).Wait(3000));
        Assert.False(sim.Ptt); Assert.Equal(432200, rig.FreqKHz, 3);
        Assert.True(rig.SetPttAsync(true).Wait(3000)); Assert.True(sim.Ptt);   // il log lo segue: si può
        rig.SetPttAsync(false).Wait(3000);
    });

    [Fact]
    public void Con_la_radio_in_trasmissione_i_ricevitori_non_si_toccano() => WithRadio((rig, sim) =>
    {
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000; sim.Ptt = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.Equal(MainCheck.OnAir, rig.CheckMainAsync().Result);
        Assert.Equal("", sim.Selections()); Assert.True(rig.MainDoubt);
        sim.Ptt = false; Assert.Equal(MainCheck.Moved, rig.CheckMainAsync().Result);
    });

    [Fact]
    public void Collegata_col_SUB_gia_scelto_il_primo_controllo_trova_il_MAIN() => WithRadio((rig, sim) =>
    {
        Assert.True(rig.MainDoubt); Assert.Equal(Mode.CW, rig.Mode);   // quelli del SUB
        Assert.Equal(MainCheck.Moved, rig.CheckMainAsync().Result);
        Assert.Equal((144300, 432200), (Math.Round(rig.FreqKHz), Math.Round(rig.ListenKHz)));
        Assert.Equal(Mode.SSB, rig.Mode); Assert.True(sim.SubSelected);
    }, before: s => s.SubSelected = true, start: 432200);

    [Fact]
    public void Collegata_col_SUB_gia_scelto_il_QSY_non_sposta_il_SUB() => WithRadio((rig, sim) =>
    {
        Assert.True(rig.SetFreqAsync(144350).Wait(5000));
        Assert.Equal((144_350_000, 432_200_000), (sim.Main.Hz, sim.Sub.Hz));
        Assert.Equal((144350, false), (Math.Round(rig.FreqKHz), rig.MainDoubt));
    }, before: s => s.SubSelected = true, start: 432200);

    [Fact]
    public void Un_comando_al_MAIN_rilegge_dove_sta_invece_di_rimettere_la_frequenza_di_prima() => WithRadio((rig, sim) =>
    {
        sim.Sub.Hz = 1_296_200_000; sim.Main.Hz = 432_200_000;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.True(rig.SetModeAsync(Mode.CW).Wait(5000));
        Assert.Equal((432200, 0), (Math.Round(rig.FreqKHz), rig.ListenKHz)); Assert.Equal(3, sim.Main.Mode);
    });

    [Fact]
    public void QSY_dal_programma_col_SUB_scelto_muove_il_MAIN() => WithRadio((rig, sim) =>
    {
        sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.True(rig.SetFreqAsync(144350).Wait(5000));
        Assert.Equal((144_350_000, 432_200_000), (sim.Main.Hz, sim.Sub.Hz));
        Assert.Equal((144350, 0), (Math.Round(rig.FreqKHz), rig.ListenKHz));
        // e sulla banda dove sta il SUB: prima si scambiano, altrimenti la radio rifiuta
        Thread.Sleep(800); sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        Assert.True(rig.SetFreqAsync(432250).Wait(5000));
        Assert.Equal((432_250_000, 144_350_000), (sim.Main.Hz, sim.Sub.Hz));
    });

    [Fact]
    public void In_satellite_e_in_split_tutto_come_prima() => WithRadio((rig, sim) =>
    {
        sim.SubSelected = true;
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 432200) < 0.01));
        Assert.Equal(0, rig.ListenKHz);
        Assert.False(rig.SwapMainSubAsync().Result);
        Assert.Equal("", sim.Selections());
        sim.Sat = false; sim.SplitOn = true;
        Assert.True(Wait(() => rig.Split, 12000));
        sim.SubSelected = false;
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 144300) < 0.01));
        Assert.Equal(0, rig.ListenKHz);
    }, before: s => s.Sat = true);

    [Fact]
    public void Satellite_acceso_con_il_SUB_gia_scelto_torna_come_prima() => WithRadio((rig, sim) =>
    {
        sim.SubSelected = true;
        Assert.True(Wait(() => rig.ListenKHz > 0));
        sim.Sat = true;
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 432200) < 0.01 && rig.ListenKHz == 0, 12000));
    });

    [Fact]
    public void Voce_spenta_si_segue_il_ricevitore_scelto() => WithRadio(FollowsSelected, followMain: false);

    /// <summary>La Hamlib 4.5 di Ubuntu 24.04 non sa scegliere il MAIN: la voce accesa non cambia niente, e niente si sposta da solo.</summary>
    [Fact]
    public void Con_una_Hamlib_vecchia_si_segue_il_ricevitore_scelto() => WithRadio(FollowsSelected, old: true);

    [Theory]
    [InlineData("Hamlib 4.5.5 2023-04-05T", false), InlineData("Hamlib 4.3.1", false), InlineData("Hamlib 4.6", true), InlineData("Hamlib 4.6.5 2025", true), InlineData("Hamlib 4.10", true), InlineData("Hamlib 5.0~git", true), InlineData("", true)]
    public void Quali_Hamlib_scelgono_il_MAIN(string version, bool yes) => Assert.Equal(yes, HamlibNative.MainSubSince46(version));

    static void FollowsSelected(HamlibRig rig, Ic9700Simulator sim)
    {
        sim.SubSelected = true;
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 432200) < 0.01));
        Assert.Equal(0, rig.ListenKHz); Assert.False(rig.MainDoubt);
        Assert.Equal(MainCheck.Same, rig.CheckMainAsync().Result); Assert.Equal("", sim.Selections());
    }

    [Fact]
    public void Solo_lIC9700_ha_MAIN_e_SUB() { Assert.True(HamlibRig.HasMainSub(3081)); Assert.False(HamlibRig.HasMainSub(3073)); Assert.False(HamlibRig.HasMainSub(3078)); }

    [Fact]
    public void Chi_e_il_MAIN_si_capisce_dalla_banda()
    {
        var t = new MainSubTracker();
        Assert.True(t.Read(144300)); Assert.True(t.Read(144350));
        Assert.False(t.Read(432200)); Assert.Equal((144350, 432200, true), (t.MainKHz, t.SubKHz, t.OnSub));
        Assert.False(t.Read(1296200)); Assert.Equal(1296200, t.SubKHz);
        Assert.True(t.Read(145500)); Assert.False(t.OnSub);
        t.Swapped(); Assert.Equal((1296200, 145500, false), (t.MainKHz, t.SubKHz, t.OnSub));
        t.SetMain(144200); Assert.Equal((144200, 0), (t.MainKHz, t.SubKHz));   // il SUB non può essere lì
        t.Reset(); Assert.True(t.Read(432200));
    }

    [Fact]
    public void Dopo_un_cambio_di_banda_sul_pannello_non_e_certo_chi_e_il_MAIN()
    {
        var t = new MainSubTracker();
        t.Read(144300); Assert.False(t.Sure);   // al collegamento può essere scelto il SUB
        t.Verified(144300, 144300); Assert.Equal((144300, false, true), (t.MainKHz, t.OnSub, t.Sure));
        t.Read(144350); Assert.True(t.Sure);
        t.Read(432200); Assert.False(t.Sure);
        t.Verified(144350, 432200); Assert.Equal((144350, 432200, true, true), (t.MainKHz, t.SubKHz, t.OnSub, t.Sure));
        t.Read(432250); Assert.True(t.Sure);
        t.Read(144350); Assert.False(t.Sure);   // scambiati sul pannello col SUB scelto: il MAIN può essere a 432
        t.Verified(432250, 144350); Assert.Equal((432250, 144350, true), (t.MainKHz, t.SubKHz, t.OnSub));
        t.Swapped(); Assert.True(t.Sure); t.Read(432250); t.SetMain(432250); Assert.True(t.Sure);
    }

    // ------------------------------------------------------------------ trasmissione letta dalla radio (F52)

    [Theory]
    [InlineData(HamlibPttType.Rig)]
    [InlineData(HamlibPttType.None)]   // PTT a pedale o su DTR/RTS: la radio si legge lo stesso
    public void PTT_premuto_sulla_radio_si_vede_e_non_e_del_programma(HamlibPttType type) => WithRadio((rig, sim) =>
    {
        Assert.False(rig.RadioTx);
        sim.Ptt = true;
        Assert.True(Wait(() => rig.RadioTx));
        Assert.False(rig.Ptt);
        sim.Main.Hz = 144_310_000;   // la frequenza si legge anche in trasmissione
        Assert.True(Wait(() => Math.Abs(rig.FreqKHz - 144310) < 0.01));
        sim.Ptt = false;
        Assert.True(Wait(() => !rig.RadioTx));
        if (type == HamlibPttType.None) { Assert.ThrowsAny<AggregateException>(() => rig.SetPttAsync(true).Wait(3000)); Assert.False(sim.Ptt); return; }
        rig.SetPttAsync(true).Wait(3000);
        Assert.True(sim.Ptt); Thread.Sleep(700);
        Assert.True(rig.Ptt); Assert.False(rig.RadioTx);   // quello del programma resta quello del programma
        rig.SetPttAsync(false).Wait(3000);
        Assert.False(sim.Ptt);
    }, ptt: type, old: null);

    sealed class FakeRig : RigBase
    {
        public int Polls, Reads; public Func<bool?> Tx = () => false;
        public FakeRig() : base("finta") { }
        public override string Name => "finta";
        protected override void DoConnect() { TxReadReset(); DoPoll(); }
        public void Poll() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() { Polls++; Publish(State with { FreqKHz = 14000 + Polls, RadioTx = PollTx(() => { Reads++; return Tx(); }) }); }
        protected override void DoSetFreq(double khz) { }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    /// <summary>41 giri di lettura chiamati qui, senza thread né orologio: il risultato non dipende dal carico del PC.</summary>
    static FakeRig Fake(Func<bool?> tx, bool read = true)
    {
        var r = new FakeRig { Tx = tx, ReadTx = read };
        for (int i = 0; i < 41; i++) r.Poll();
        return r;
    }

    [Fact]
    public void Si_chiede_un_giro_su_due_e_si_smette_se_la_radio_non_lo_dice()
    {
        using (var r = Fake(() => true)) { Assert.True(r.RadioTx); Assert.Equal(21, r.Reads); }
        using (var r = Fake(() => null)) { Assert.False(r.RadioTx); Assert.Equal(1, r.Reads); }
        using (var r = Fake(() => throw new IOException("nessuna risposta"))) { Assert.False(r.RadioTx); Assert.Equal(3, r.Reads); Assert.Equal(41, r.Polls); }   // le letture continuano
        using (var r = Fake(() => true, read: false)) { Assert.False(r.RadioTx); Assert.Equal(0, r.Reads); }
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("RPRT -11", false)]
    public void Rigctld_si_legge_con_t(string answer, bool tx)
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); int asked = 0;
        var th = new Thread(() =>
        {
            try
            {
                using var c = l.AcceptTcpClient(); using var rd = new StreamReader(c.GetStream()); using var wr = new StreamWriter(c.GetStream()) { AutoFlush = true, NewLine = "\n" };
                while (rd.ReadLine() is { } q)
                {
                    if (q == "t") Interlocked.Increment(ref asked);
                    wr.Write(q switch { "f" => "144300000\n", "m" => "USB\n2400\n", "s" => "0\nVFOA\n", "j" => "0\n", "t" => answer + "\n", _ => "RPRT 0\n" });
                }
            }
            catch { }
        }) { IsBackground = true };
        th.Start();
        using var r = new RigctldRig("127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port) { ReadTx = true, PollIntervalMs = 20 };
        r.ConnectAsync().Wait(5000);
        if (tx) Assert.True(Wait(() => r.RadioTx)); else { Thread.Sleep(400); Assert.False(r.RadioTx); Assert.Equal(1, asked); }
        Assert.Equal(144300, r.FreqKHz, 3); Assert.Equal(DeviceStatus.Connected, r.Status);
        l.Stop();
    }
}

/// <summary>IC-9700 finto: MAIN e SUB, split, satellite e PTT. Il comportamento dei comandi 25 e 26 con il SUB scelto è una supposizione, non viene dal manuale.</summary>
sealed class Ic9700Simulator
{
    public sealed class Rx { public long Hz; public byte Mode = 1, Data, Fil = 1; }
    readonly MemoryPortTransport _t; Thread? _th; volatile bool _stop;
    public readonly Rx Main = new() { Hz = 144_300_000 }, Sub = new() { Hz = 432_200_000, Mode = 3 };
    public volatile bool SubSelected, Ptt, SplitOn, Sat;
    public readonly List<string> Log = new();
    Rx Sel => SubSelected ? Sub : Main;
    public Ic9700Simulator(MemoryPortTransport t) { _t = t; }
    public void Start() { _th = new Thread(Run) { IsBackground = true }; _th.Start(); }
    public void Stop() { _stop = true; _th?.Join(1000); }
    void Reply(params byte[] b) { var f = new List<byte> { 0xFE, 0xFE, 0xE0, 0xA2 }; f.AddRange(b); f.Add(0xFD); _t.Write(f.ToArray(), 0, f.Count); }
    static byte[] Bcd(long hz) { var b = new byte[5]; for (int i = 0; i < 5; i++) { int lo = (int)(hz % 10); hz /= 10; int hi = (int)(hz % 10); hz /= 10; b[i] = (byte)(hi << 4 | lo); } return b; }
    static long Un(List<byte> d, int o) { long v = 0, m = 1; for (int i = 0; i < 5; i++) { v += (d[o + i] & 15) * m; m *= 10; v += (d[o + i] >> 4) * m; m *= 10; } return v; }
    void Run()
    {
        var fr = new List<byte>(); var buf = new byte[256];
        while (!_stop)
        {
            int n; try { n = _t.Read(buf, 0, 256, 20); } catch { return; }
            for (int i = 0; i < n; i++)
            {
                fr.Add(buf[i]); if (buf[i] != 0xFD) continue;
                int s = fr.IndexOf(0xFE);
                if (s >= 0 && fr.Count >= s + 6 && fr[s + 2] == 0xA2) Handle(fr.Skip(s + 4).Take(fr.Count - s - 5).ToList());
                fr.Clear();
            }
        }
    }
    // MAIN e SUB non stanno mai sulla stessa banda: la radio rifiuta
    void Tune(long hz)
    {
        var other = SubSelected ? Main : Sub;
        if (MainSubTracker.SameBand(hz / 1000.0, other.Hz / 1000.0)) { Reply(0xFA); return; }
        Sel.Hz = hz; Reply(0xFB);
    }
    /// <summary>Comandi 07 (scelta o scambio dei ricevitori) ricevuti finora.</summary>
    public string Selections() { lock (Log) return string.Join(",", Log.Where(x => x.StartsWith("07"))); }
    /// <summary>Velocità del CI-V (0 = risposte immediate): domanda, risposta e qualche ms della radio, per misurare le attese.</summary>
    public int Baud;
    void Handle(List<byte> c)
    {
        if (Baud > 0) { var w = System.Diagnostics.Stopwatch.StartNew(); while (w.Elapsed.TotalMilliseconds < 3 + (c.Count + 5 + 12) * 10_000.0 / Baud) Thread.SpinWait(200); }
        lock (Log) Log.Add(BitConverter.ToString(c.ToArray()).Replace('-', ' '));
        switch (c[0])
        {
            case 0x03: Reply(new byte[] { 3 }.Concat(Bcd(Sel.Hz)).ToArray()); break;
            case 0x04: Reply(4, Sel.Mode, Sel.Fil); break;
            case 0x05 when c.Count >= 6: Tune(Un(c, 1)); break;
            case 0x06 when c.Count >= 2: Sel.Mode = c[1]; Reply(0xFB); break;
            case 0x07 when c.Count == 2 && c[1] is 0xD0 or 0xD1: SubSelected = c[1] == 0xD1; Reply(0xFB); break;
            case 0x07 when c.Count == 2 && c[1] == 0xB0: (Main.Hz, Sub.Hz, Main.Mode, Sub.Mode) = (Sub.Hz, Main.Hz, Sub.Mode, Main.Mode); Reply(0xFB); break;
            case 0x07: Reply(0xFB); break;
            case 0x0F when c.Count == 1: Reply(0x0F, (byte)(SplitOn ? 1 : 0)); break;
            case 0x19: Reply(0x19, 0, 0xA2); break;
            case 0x1C when c.Count == 2 && c[1] == 0: Reply(0x1C, 0, (byte)(Ptt ? 1 : 0)); break;
            case 0x1C when c.Count == 3 && c[1] == 0: Ptt = c[2] == 1; Reply(0xFB); break;
            case 0x1A when c.Count == 2 && c[1] == 3: Reply(0x1A, 3, 0x28); break;
            case 0x1A when c.Count == 2 && c[1] == 6: Reply(0x1A, 6, Sel.Data, Sel.Fil); break;
            case 0x25 when c.Count == 2: Reply(new byte[] { 0x25, c[1] }.Concat(Bcd(c[1] == 0 ? Sel.Hz : Sel.Hz + 5000)).ToArray()); break;
            case 0x26 when c.Count == 2: Reply(0x26, c[1], Sel.Mode, Sel.Data, Sel.Fil); break;
            case 0x25 when c.Count >= 7: if (c[1] == 0) Tune(Un(c, 2)); else Reply(0xFB); break;
            case 0x26 when c.Count >= 3: if (c[1] == 0) Sel.Mode = c[2]; Reply(0xFB); break;
            case 0x16 when c.Count == 2: Reply(0x16, c[1], (byte)(c[1] == 0x5A && Sat ? 1 : 0)); break;
            default: Reply(0xFA); break;
        }
    }
}
