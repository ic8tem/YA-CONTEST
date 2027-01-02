// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Vhf.Tools;

namespace YaContest.Vhf.Tests;

public class PointingTests
{
    static AimTarget T(string c, double az, int km, double w = 1, bool live = true) => new(c, az, km, w, live);

    [Fact]
    public void Consiglia_dove_ci_sono_piu_km_e_passa_per_il_nord()
    {
        var t = new[] { T("A", 355, 600), T("B", 5, 700), T("C", 180, 800) };
        var b = new PointingAdvisor().Best(t, 30, null);
        Assert.Equal(5, b[0].Az); Assert.Equal(2, b[0].Live); Assert.Equal(1300, b[0].LiveKm); Assert.Equal("B", b[0].FarCall);
        Assert.Equal(180, b[1].Az);
        Assert.All(b.Skip(1), x => Assert.True(BeamLobe.AngleDiff(x.Az, 5) >= 30));
    }

    [Fact]
    public void La_banca_dati_non_copre_chi_e_in_chat_e_lo_sked_vince()
    {
        var t = Enumerable.Range(0, 9000).Select(i => T("D" + i, 90, 500, PointingAdvisor.DbWeight, false)).Append(T("X", 300, 500)).ToList();
        var a = new PointingAdvisor();
        var b = a.Best(t, 30, null);
        Assert.Equal(300, b[0].Az); Assert.Equal(9000, b[1].InDb); Assert.Equal(0, b[1].Live);
        t.Add(T("S", 200, 300, PointingAdvisor.SkedWeight));
        Assert.Equal(200, a.Best(t, 30, null)[0].Az);
    }

    [Fact]
    public void Una_direzione_ascoltata_a_lungo_scende_e_poi_risale()
    {
        var t = new[] { T("A", 0, 700), T("B", 180, 600) }; var a = new PointingAdvisor();
        Assert.Equal(0, a.Best(t, 30, 0)[0].Az);
        for (int i = 0; i < 300; i++) a.Listened(0, 30);
        Assert.Equal(180, a.Best(t, 30, 0)[0].Az);
        for (int i = 0; i < 7200; i++) a.Listened(null, 30);
        Assert.Equal(0, a.Best(t, 30, 0)[0].Az);
    }

    [Fact]
    public void Nessuna_stazione_nessun_consiglio() => Assert.Empty(new PointingAdvisor().Best(Array.Empty<AimTarget>(), 30, 10));

    [Theory]
    [InlineData(14000, true, false)]
    [InlineData(50000, false, false)]
    [InlineData(50000, true, true)]
    [InlineData(70000, true, true)]
    [InlineData(144000, false, true)]
    [InlineData(1296000, false, true)]
    public void Mai_in_hf_facoltativo_a_50_sempre_da_144(double khz, bool also50, bool on) => Assert.Equal(on, VhfTools.PointingFor(khz, also50));

    [Fact]
    public void Tappe_scritte_e_rilette()
    {
        var l = ListenTour.Parse("325/60, 0/40 ; 30", out var ok);
        Assert.True(ok); Assert.Equal("325/60, 0/40, 30/60", ListenTour.Format(l));
        foreach (var bad in new[] { "abc", "400/10", "10/x", "1/2/3" }) { ListenTour.Parse(bad, out ok); Assert.False(ok); }
    }

    static readonly TourStep[] Two = { new(0, 10), new(90, 10) };

    [Fact]
    public void Il_giro_aspetta_l_arrivo_e_si_ferma_mentre_si_lavora()
    {
        var t = new ListenTour();
        Assert.Equal(0, t.Start(Two));
        for (double a = 40; a > 4; a -= 4) Assert.Null(t.Tick(a, false));
        Assert.Equal(TourState.Turning, t.State);
        t.Tick(0, false); Assert.Equal(TourState.Listening, t.State);
        for (int i = 0; i < 50; i++) Assert.Null(t.Tick(0, true));
        Assert.Equal(TourState.Waiting, t.State); Assert.Equal(10, t.Left);
        for (int i = 0; i < 9; i++) Assert.Null(t.Tick(0, false));
        Assert.Equal(90, t.Tick(0, false)); Assert.Equal(1, t.Index);
    }

    [Fact]
    public void Girata_a_mano_va_in_pausa_e_riprende()
    {
        var t = new ListenTour(); t.Start(Two); t.Tick(0, false); t.Tick(0, false);
        Assert.Null(t.Tick(30, false)); Assert.Equal(TourState.PausedByHand, t.State);
        Assert.Null(t.Tick(30, false));
        Assert.Equal(0, t.Resume()); Assert.True(t.Running);
    }

    [Fact]
    public void Rotore_che_rifiuta_salta_la_tappa_e_alla_fine_rinuncia()
    {
        var t = new ListenTour(); t.Start(new TourStep[] { new(100, 10), new(200, 10) });
        int? next = null; for (int i = 0; i < 20 && next == null; i++) next = t.Tick(0, false);
        Assert.Equal(200, next);
        for (int i = 0; i < 20; i++) t.Tick(0, false);
        Assert.Equal(TourState.Stopped, t.State); Assert.True(t.Failed);
    }

    [Fact]
    public void Senza_rotore_il_giro_e_un_promemoria()
    {
        var t = new ListenTour(); t.Start(Two); int? n = null; int s = 0;
        while (n == null && s < 30) { n = t.Tick(null, false); s++; }
        Assert.Equal(90, n); Assert.Equal(11, s);
    }

    [Fact]
    public void La_tropo_pesa_solo_sopra_due_e_mai_oltre_il_doppio()
    {
        Assert.Equal(1, PointingAdvisor.TropoFactor(double.NaN)); Assert.Equal(1, PointingAdvisor.TropoFactor(1.9));
        Assert.Equal(1.3, PointingAdvisor.TropoFactor(4), 6); Assert.Equal(1.9, PointingAdvisor.TropoFactor(10), 6);
        // due direzioni alla pari: vince quella con la tropo aperta
        var adv = new PointingAdvisor();
        var l = new[] { new AimTarget("S51X", 10, 500, 1 * PointingAdvisor.TropoFactor(5), true), new AimTarget("IT9X", 200, 500, 1 * PointingAdvisor.TropoFactor(1), true) };
        Assert.InRange(BeamLobe.AngleDiff(adv.Best(l, 30, null, 2)[0].Az, 10), 0, 15);
    }

    [Fact]
    public void Una_tappa_rifiutata_non_si_salta_in_trasmissione()
    {
        var t = new ListenTour(); t.Start(new TourStep[] { new(100, 10), new(200, 10) });
        for (int i = 0; i < 40; i++) Assert.Null(t.Tick(0, true));
        Assert.Equal(200, t.Tick(0, false));
    }

    [Fact]
    public void Posizione_persa_per_un_momento_non_vuol_dire_arrivata()
    {
        var t = new ListenTour(); t.Start(new TourStep[] { new(100, 10), new(200, 10) });
        t.Tick(0, false); t.Tick(20, false); t.Tick(null, false); t.Tick(null, false); Assert.Equal(TourState.Turning, t.State);
        t.Tick(60, false); t.Tick(99, false); Assert.Equal(TourState.Listening, t.State); t.Tick(100, false); Assert.Equal(TourState.Listening, t.State);
    }

    /// <summary>«Avvia», «Riprendi» e «Salta» dicono che è una tappa, senza farsi rifiutare dopo un fermo di sicurezza come le tappe automatiche.</summary>
    [Fact]
    public async Task Le_tappe_chieste_con_un_clic_si_distinguono()
    {
        int port = 42000 + Random.Shared.Next(2000); var got = new System.Collections.Concurrent.ConcurrentQueue<string>();
        using var srv = new YaContest.Core.Net.VhfLinkServer(() => new YaContest.Core.Net.VhfLinkHello { MyCall = "IC8TEM" }, port);
        srv.Command += (t, e) => { if (t == "rotor") got.Enqueue($"{e.GetProperty("az").GetDouble()} {e.GetProperty("tour").GetBoolean()} {e.GetProperty("step").GetBoolean()}"); };
        srv.Start(); using var l = new MainLink(port); Assert.True(await l.ConnectAsync());
        l.Rotor(10); l.Rotor(20, tour: true); l.Rotor(30, step: true);
        for (int i = 0; i < 100 && got.Count < 3; i++) await Task.Delay(50);
        Assert.Equal(new[] { "10 False False", "20 True False", "30 False True" }, got);
    }

    [Fact]
    public void La_posizione_puo_tornare_ignota_e_il_comando_a_mano_arriva()
    {
        var l = new MainLink(0); int hand = 0; l.RotorHand += () => hand++;
        l.Handle("""{"t":"rotaz","az":90}"""); Assert.Equal(90.0, l.RotorAz);
        l.Handle("""{"t":"rotaznone"}"""); Assert.Null(l.RotorAz);
        l.Handle("""{"t":"rotaz","az":90}"""); l.Handle("""{"t":"hello","myCall":"IC8TEM","band":"70cm","rotorAz":null}"""); Assert.Null(l.RotorAz);
        l.Handle("""{"t":"rotorhand"}"""); Assert.Equal(1, hand);
    }
}
