// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorFreeTests
{
    sealed class Fake : IRotator
    {
        public string Name => "finto"; public DeviceStatus Status => DeviceStatus.Connected; public string LastError => "";
        public double? AzimuthDeg { get; set; } public double? ElevationDeg => null; public double? TargetDeg => null; public bool CanReadPosition => true;
        public List<double> Sent = new(); public int Stops;
#pragma warning disable CS0067
        public event Action<IRotator>? PositionChanged; public event Action<DeviceStatus, string>? StatusChanged;
#pragma warning restore CS0067
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask; public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double a, double? e = null) { Sent.Add(a); return Task.CompletedTask; }
        public void Stop() => Stops++; public void Dispose() { }
    }

    static RotorConfig C(Action<RotorConfig>? set = null) { var c = new RotorConfig { Type = "gs232" }; set?.Invoke(c); return c; }

    [Fact]
    public void Va_fino_al_fine_corsa_nel_verso_chiesto()
    {
        Assert.Equal(359, RotorPlanner.FreeEnd(C(), 100, 1)); Assert.Equal(0, RotorPlanner.FreeEnd(C(), 350, -1));
        Assert.Equal(450, RotorPlanner.FreeEnd(C(c => c.MaxAz = 450), 100, 1));
        Assert.Null(RotorPlanner.FreeEnd(C(), 359, 1)); Assert.Null(RotorPlanner.FreeEnd(C(), 1, -1));
        Assert.Equal(539, RotorPlanner.FreeEnd(C(c => c.NorthPassing = true), 350, 1));
        Assert.Equal(180, RotorPlanner.FreeEnd(C(c => c.NorthPassing = true), 10, -1));
    }

    [Fact]
    public void Si_ferma_al_bordo_del_settore_vietato()
    {
        var c = C(x => x.Sectors = "200-240");
        Assert.Equal(200, RotorPlanner.FreeEnd(c, 100, 1)); Assert.Equal(240, RotorPlanner.FreeEnd(c, 300, -1));
        Assert.Equal(359, RotorPlanner.FreeEnd(c, 300, 1)); Assert.Null(RotorPlanner.FreeEnd(c, 200, 1));
        Assert.Equal(200, RotorPlanner.FreeEnd(C(x => { x.Type = "ya-rot"; x.Sectors = "200-240"; }), 150, 1));
    }

    [Fact]
    public void Un_giro_quasi_intero_non_sembra_gia_arrivato_e_si_ferma_con_STOP()
    {
        var f = new Fake { AzimuthDeg = 355 }; var u = new RotorUnit(C(), f); var t = DateTime.UtcNow;
        Assert.True(u.Free(-1, t)); Assert.Equal(new[] { 0.0 }, f.Sent);
        u.Tick(t.AddSeconds(1), 10, 120); Assert.True(u.Moving);
        f.AzimuthDeg = 200; u.Tick(t.AddSeconds(5), 10, 120); Assert.Equal(-1, u.FreeTurn);
        u.Stop(); Assert.Equal(1, f.Stops); Assert.False(u.Moving); Assert.Equal(0, u.FreeTurn);
        u.Free(-1, t); f.AzimuthDeg = 3; u.Tick(t.AddSeconds(2), 10, 120); Assert.False(u.Moving);
    }

    [Fact]
    public void Bloccato_si_ferma_e_senza_posizione_non_parte()
    {
        var f = new Fake { AzimuthDeg = 100 }; var u = new RotorUnit(C(), f); var t = DateTime.UtcNow; u.Free(1, t);
        RotorAlarm a = 0; for (int s = 1; s <= 12 && a != RotorAlarm.Stalled; s++) a = u.Tick(t.AddSeconds(s), 10, 120);
        Assert.Equal(RotorAlarm.Stalled, a); Assert.Equal(1, f.Stops); Assert.Equal(0, u.FreeTurn);
        f.AzimuthDeg = null; Assert.False(u.Free(1, t));
    }

    [Fact]
    public void Con_la_strada_decisa_da_altri_la_meta_si_sposta_avanti()
    {
        var f = new Fake { AzimuthDeg = 300 }; var u = new RotorUnit(C(c => c.Type = "ya-rot"), f); var t = DateTime.UtcNow;
        u.Free(1, t); Assert.Equal(30, f.Sent[^1]);
        f.AzimuthDeg = 350; Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(5), 10, 120)); Assert.Equal(80, f.Sent[^1]); Assert.True(u.Moving);
        f.AzimuthDeg = 50; u.Tick(t.AddSeconds(9), 10, 120); Assert.Equal(140, f.Sent[^1]);
    }

    [Fact]
    public void Un_altra_copia_del_settore_vietato_ferma_lo_stesso()
    {
        Assert.Equal(360, RotorPlanner.FreeEnd(C(c => { c.MaxAz = 450; c.Sectors = "0-40"; }), 20, 1));
        Assert.Equal(300, RotorPlanner.FreeEnd(C(c => c.Sectors = "300-20"), 10, 1));
        Assert.Equal(40, RotorPlanner.FreeEnd(C(c => { c.MaxAz = 450; c.Sectors = "0-40"; }), 380, -1));
    }

    [Theory]
    [InlineData(1)] [InlineData(-1)]
    public void Un_programma_esterno_che_gira_dalla_parte_opposta_viene_fermato(int dir)
    {
        var f = new Fake { AzimuthDeg = 100 }; var u = new RotorUnit(C(c => c.Type = "ya-rot"), f); var t = DateTime.UtcNow; u.Free(dir, t);
        f.AzimuthDeg = 100 + 20 * dir; Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(3), 10, 0));
        f.AzimuthDeg = 100 + 15 * dir; Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(4), 10, 0));   // un gioco di pochi gradi non conta
        f.AzimuthDeg = 100 + 10 * dir; Assert.Equal(RotorAlarm.WrongWay, u.Tick(t.AddSeconds(5), 10, 0));
        Assert.Equal(1, f.Stops); Assert.False(u.Moving);
        var n = new RotorUnit(C(c => c.Type = "ya-rot"), f); f.AzimuthDeg = 178; n.Nudge(5 * dir, t);
        f.AzimuthDeg = 178 - 10 * dir; Assert.Equal(RotorAlarm.WrongWay, n.Tick(t.AddSeconds(2), 10, 0)); Assert.Equal(2, f.Stops);
    }

    [Fact]
    public void Passo_corto_verso_un_programma_che_prende_la_strada_lunga()
    {
        var f = new Fake { AzimuthDeg = 358 }; var u = new RotorUnit(C(c => c.Type = "ya-rot"), f); var t = DateTime.UtcNow; u.Nudge(5, t);
        Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(1), 10, 120)); Assert.True(u.Moving);   // lettura ancora di prima
        f.AzimuthDeg = 345; Assert.Equal(RotorAlarm.WrongWay, u.Tick(t.AddSeconds(4), 10, 120)); Assert.Equal(1, f.Stops);
        f.AzimuthDeg = 358; u.Nudge(2, t.AddMinutes(1)); Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(67), 10, 120)); Assert.False(u.Moving); Assert.Equal(1, f.Stops);
    }

    [Fact]
    public void Invertendo_il_giro_libero_l_inerzia_non_e_un_errore()
    {
        var f = new Fake { AzimuthDeg = 60 }; var u = new RotorUnit(C(c => c.Type = "ya-rot"), f); var t = DateTime.UtcNow; u.Free(1, t);
        f.AzimuthDeg = 100; u.Tick(t.AddSeconds(5), 10, 120); u.Free(-1, t.AddSeconds(6));
        f.AzimuthDeg = 111; Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(8), 10, 120));
        f.AzimuthDeg = 95; Assert.Equal(RotorAlarm.None, u.Tick(t.AddSeconds(12), 10, 120)); Assert.Equal(-1, u.FreeTurn);
        f.AzimuthDeg = 110; Assert.Equal(RotorAlarm.WrongWay, u.Tick(t.AddSeconds(14), 10, 120));
    }

    [Fact]
    public void Un_passo_non_usa_l_altro_capo_dell_antenna()
    {
        var f = new Fake { AzimuthDeg = 195 }; var u = new RotorUnit(C(c => { c.Type = "ya-rot"; c.Bidirectional = true; c.Sectors = "200-240"; }), f);
        Assert.Equal(RotorRefusal.ForbiddenSector, u.Nudge(10)); Assert.Empty(f.Sent);
    }

    [Fact]
    public void Allo_scadere_del_tempo_si_ferma_anche_mentre_la_meta_avanza()
    {
        var f = new Fake { AzimuthDeg = 0 }; var u = new RotorUnit(C(c => c.Type = "ya-rot"), f); var t = DateTime.UtcNow; u.Free(1, t);
        f.AzimuthDeg = 60; int sent = f.Sent.Count;
        Assert.Equal(RotorAlarm.TooLong, u.Tick(t.AddSeconds(200), 10, 120)); Assert.Equal(1, f.Stops); Assert.Equal(sent, f.Sent.Count);
    }

    [Fact]
    public void Alla_chiusura_il_giro_libero_si_ferma()
    {
        var f = new Fake { AzimuthDeg = 10 }; var u = new RotorUnit(C(), f); u.Free(1); u.Dispose(); Assert.Equal(1, f.Stops);
        u = new RotorUnit(C(), f); u.Goto(90); u.Dispose(); Assert.Equal(1, f.Stops);   // verso una meta: ci arriva da solo
    }

    sealed class Slow : RotatorBase
    {
        public Slow() : base("lento") { PollIntervalMs = 20; }
        public List<string> Did = new(); public bool Blind;
        public override string Name => "lento"; public override bool CanReadPosition => !Blind;
        protected override void DoOpen() { } protected override void DoClose() { }
        protected override (double Az, double? El)? DoRead() => (100, null);
        protected override void DoSet(double az, double? el) { Thread.Sleep(150); lock (Did) Did.Add("M" + az); }
        protected override void DoStop() { lock (Did) Did.Add("S"); }
        protected override bool HasSpeed => true; protected override bool DoSpeed(int p) { lock (Did) Did.Add("X" + p); return true; }
    }

    [Fact]
    public async Task Lo_STOP_scavalca_i_comandi_in_coda_e_alla_chiusura_arriva()
    {
        var s = new Slow(); await s.ConnectAsync();
        for (int i = 0; i < 8; i++) _ = s.SetAzimuthAsync(110 + i);
        s.SetSpeed(50); s.Stop(); s.SetSpeed(100); s.Dispose();
        Assert.Equal(new[] { "S", "X100" }, s.Did.Skip(s.Did.Count - 2)); Assert.InRange(s.Did.Count(x => x[0] == 'M'), 0, 1); Assert.DoesNotContain("X50", s.Did);
    }

    [Fact]
    public async Task Chi_non_legge_la_posizione_non_fa_giro_libero_ne_passi()
    {
        var s = new Slow { Blind = true }; await s.ConnectAsync(); var u = new RotorUnit(C(c => c.Type = "dcu1"), s);
        await s.SetAzimuthAsync(200); Assert.Equal(200, s.AzimuthDeg);
        Assert.False(u.Free(1)); Assert.NotEqual(RotorRefusal.None, u.Nudge(5)); u.Dispose();
    }
}
