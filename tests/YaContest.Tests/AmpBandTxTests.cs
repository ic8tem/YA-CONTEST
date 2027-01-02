// YA-CONTEST — GPL-3.0-or-later
// Prima del PTT l'amplificatore deve dire di essere sulla banda (D4), e quello che cambia mentre si trasmette si rimanda in
// ricezione (C7). Amplificatore finto: conferma quando lo decide la prova.
using System.Collections.Concurrent;
using System.Diagnostics;
using Xunit;
using YaContest.App;
using YaContest.Radio.Amplifier;

namespace YaContest.Tests;

public class AmpBandTxTests
{
    sealed class Amp : IAmpTarget
    {
        public bool Connected { get; set; } = true;
        public bool? Operate { get; set; } = true;
        public bool Transmitting { get; set; }
        public string Band { get; set; } = "20";
        public string Fault { get; set; } = "";
        public bool SwitchesBand { get; set; } = true;
        public bool Standby = true;      // conferma lo STBY
        public int BandAfterMs = -1;     // conferma la banda dopo tanto; -1 = mai
        public readonly ConcurrentQueue<string> Log = new();
        public Task SetOperate(bool on) { Log.Enqueue(on ? "OPER" : "STBY"); if (on || Standby) Operate = on; return Task.CompletedTask; }
        public void FollowKHz(double khz)
        {
            var b = YaContest.Core.Model.Band.FromKHz(khz)!.Name; Log.Enqueue("BAND " + b);
            if (BandAfterMs == 0) Band = b; else if (BandAfterMs > 0) _ = Task.Delay(BandAfterMs).ContinueWith(_ => Band = b);
        }
        public void SetTransmitting(bool tx) => Log.Enqueue(tx ? "TX" : "RX");
        public string All => string.Join(",", Log);
    }

    static (AmpBandGuard G, Amp A, List<string> Toasts, AmpBandOptions O) Make(params string[] excluded)
    {
        var a = new Amp(); var t = new List<string>(); var o = new AmpBandOptions { AmpType = "spe", Excluded = excluded.ToList() };
        return (new AmpBandGuard(a, () => o, () => null, t.Add), a, t, o);
    }

    [Fact]
    public async Task Banda_gia_giusta_si_trasmette_subito()
    {
        var (g, a, _, _) = Make(); var sw = Stopwatch.StartNew();
        Assert.Equal((true, ""), await g.BeforeTransmitAsync(14025)); Assert.InRange(sw.ElapsedMilliseconds, 0, 300); Assert.Empty(a.Log);
    }

    [Fact]
    public async Task Si_aspetta_la_conferma_e_si_trasmette_con_l_amplificatore()
    {
        var (g, a, _, _) = Make(); a.BandAfterMs = 150;
        Assert.Equal((true, ""), await g.BeforeTransmitAsync(7025, 3000));
        Assert.Equal("BAND 40", a.All); Assert.True(a.Operate);
    }

    [Fact]
    public async Task Senza_conferma_STBY_e_sola_radio_poi_OPER_quando_arriva()
    {
        var (g, a, toasts, _) = Make(); var sw = Stopwatch.StartNew();
        var (ok, msg) = await g.BeforeTransmitAsync(7025, 200);
        Assert.True(ok); Assert.Contains("non conferma i 40 m", msg); Assert.Contains("sola radio", msg); Assert.True(sw.ElapsedMilliseconds >= 190);
        Assert.Equal("BAND 40,STBY", a.All); Assert.False(a.Operate);
        // la conferma arriva mentre il PTT si sta chiudendo, e poi in trasmissione: OPER mai adesso
        a.Band = "40"; g.OnStateChanged(); Assert.DoesNotContain("OPER", a.All);
        g.SetTransmitting(true); g.OnStateChanged(); Assert.DoesNotContain("OPER", a.All);
        g.SetTransmitting(false); Assert.EndsWith("RX,OPER", a.All); Assert.Contains(toasts, t => t.Contains("di nuovo in OPER"));
    }

    [Fact]
    public async Task Finita_la_trasmissione_la_banda_si_richiede_e_intanto_resta_in_STBY()
    {
        var (g, a, _, _) = Make(); await g.BeforeTransmitAsync(7025, 100); g.OnStateChanged();
        g.SetTransmitting(true); g.SetTransmitting(false); Assert.Equal("BAND 40,STBY,TX,RX,BAND 40", a.All); Assert.False(a.Operate);
        a.Band = "40"; g.OnStateChanged(); Assert.EndsWith("OPER", a.All);
    }

    [Fact]
    public async Task Se_l_operatore_non_vuole_OPER_da_solo_resta_in_STBY()
    {
        var (g, a, _, o) = Make(); o.AutoOperate = false; await g.BeforeTransmitAsync(7025, 100);
        g.SetTransmitting(true); g.SetTransmitting(false); a.Band = "40"; g.OnStateChanged(); Assert.False(a.Operate);
    }

    [Fact]
    public async Task OPER_rimesso_a_mano_toglie_la_mano_al_programma()
    {
        var (g, a, _, _) = Make(); await g.BeforeTransmitAsync(7025, 100); g.OnStateChanged();
        a.Operate = true; g.OnStateChanged(); Assert.False(g.StandbyByProgram);      // OPER a mano
        a.Operate = false; a.Band = "40"; g.OnStateChanged(); Assert.False(a.Operate);   // e poi STBY a mano: resta
        // ma la banda comandata dal programma si controlla sempre
        a.Operate = true; a.Band = "20"; Assert.Contains("STBY", (await g.BeforeTransmitAsync(7025, 100)).Message);
    }

    [Fact]
    public async Task Amplificatore_che_sente_la_banda_dalla_radiofrequenza_OPER_a_mano_vale()
    {
        var (g, a, _, _) = Make(); a.SwitchesBand = false;
        Assert.Contains("STBY", (await g.BeforeTransmitAsync(7025, 100)).Message); g.OnStateChanged();
        a.Operate = true; g.OnStateChanged();
        var sw = Stopwatch.StartNew(); Assert.Equal((true, ""), await g.BeforeTransmitAsync(7025, 5000)); Assert.True(sw.ElapsedMilliseconds < 1000);
        Assert.Contains("STBY", (await g.BeforeTransmitAsync(21025, 100)).Message);   // su un'altra banda si ricontrolla
    }

    [Fact]
    public async Task Se_non_conferma_nemmeno_lo_STBY_non_si_trasmette()
    {
        var (g, a, _, _) = Make(); a.Standby = false; var (ok, msg) = await g.BeforeTransmitAsync(7025, 100);
        Assert.False(ok); Assert.Contains("non conferma lo STBY", msg);
    }

    [Fact]
    public async Task In_STBY_scollegato_o_gia_in_trasmissione_non_si_aspetta()
    {
        var sw = Stopwatch.StartNew();
        var (g, a, _, _) = Make(); a.Operate = false; Assert.Equal((true, ""), await g.BeforeTransmitAsync(7025, 5000));
        a.Operate = true; a.Connected = false; Assert.Equal((true, ""), await g.BeforeTransmitAsync(7025, 5000));
        a.Connected = true; g.SetTransmitting(true); Assert.Equal((true, ""), await g.BeforeTransmitAsync(7025, 5000));
        Assert.True(sw.ElapsedMilliseconds < 2000); Assert.Equal("TX", a.All);
    }

    [Fact]
    public async Task Amplificatore_gia_in_trasmissione_sulla_banda_sbagliata_mai_STBY()
    {
        var (g, a, _, _) = Make(); a.Transmitting = true; var (ok, _) = await g.BeforeTransmitAsync(7025, 100);
        Assert.False(ok); Assert.Empty(a.Log);
    }

    // ------------------------------------------------------------------ C7

    [Fact]
    public void Banda_cambiata_in_trasmissione_si_rimanda_in_ricezione()
    {
        var (g, a, _, _) = Make(); g.OnFrequency(14025); g.SetTransmitting(true); a.Log.Clear();
        g.OnFrequency(7025); a.Log.Clear();             // l'adattatore vero qui la scarta
        g.SetTransmitting(false); Assert.Equal("RX,BAND 40", a.All);
    }

    [Fact]
    public void STBY_su_banda_esclusa_scelta_in_trasmissione()
    {
        var (g, a, toasts, _) = Make("6"); g.OnFrequency(14025); g.SetTransmitting(true); g.OnFrequency(50150); Assert.DoesNotContain("STBY", a.All);
        g.SetTransmitting(false); Assert.EndsWith("RX,STBY", a.All); Assert.Contains(toasts, t => t.StartsWith("Ampli in STBY"));
    }

    [Fact]
    public void PTT_a_mano_vale_lo_stato_dell_amplificatore()
    {
        var (g, a, _, _) = Make("6"); g.OnFrequency(14025); a.Transmitting = true; g.OnStateChanged(); g.OnFrequency(50150); Assert.DoesNotContain("STBY", a.All);
        a.Transmitting = false; g.OnStateChanged(); Assert.EndsWith("STBY", a.All);
        // banda ammessa chiesta ma interrotta dalla trasmissione: si richiede
        (g, a, _, _) = Make(); g.OnFrequency(7025); a.Transmitting = true; g.OnStateChanged(); a.Log.Clear();
        a.Transmitting = false; g.OnStateChanged(); Assert.Equal("BAND 40", a.All);
    }

    // ------------------------------------------------------------------ ultima banda chiesta (SPE, KPA, PGXL)

    [Fact]
    public async Task Vale_l_ultima_banda_chiesta_e_quella_non_riuscita_si_richiede()
    {
        var sent = new List<double>(); var ends = new List<TaskCompletionSource>(); var bad = new ConcurrentQueue<string>();
        var f = new AmpBandFollow(k => { sent.Add(k); ends.Add(new()); return ends[^1].Task; }, bad.Enqueue);
        f.Go(14025); f.Go(14100); Assert.Single(sent);                       // stessa banda
        f.Go(7025); f.Go(14025); Assert.Equal(new[] { 14025, 7025, 14025.0 }, sent);   // ripensandoci prima della fine: si torna indietro davvero
        Assert.True(f.GoingElsewhere("40")); Assert.False(f.GoingElsewhere("20"));
        ends[0].SetResult(); ends[1].SetException(new IOException("x")); ends[2].SetException(new IOException("rotto"));
        for (int i = 0; i < 200 && bad.IsEmpty; i++) await Task.Delay(10);
        Assert.Contains("rotto", Assert.Single(bad)); f.Go(14025); Assert.Equal(4, sent.Count);
        ends[3].SetResult(); for (int i = 0; i < 200 && f.GoingElsewhere(""); i++) await Task.Delay(10);
        f.Go(14025); Assert.Equal(4, sent.Count); f.Go(14025, again: true); Assert.Equal(5, sent.Count);   // spento e riacceso: si richiede
    }

    [Fact]
    public async Task OPER_aspetta_anche_il_pedale_e_il_PTT_rimasto_su()
    {
        var (g, a, _, _) = Make(); bool air = false; g.RadioBusy = () => air; g.OnFrequency(7010); a.Log.Clear();
        Assert.True((await g.BeforeTransmitAsync(7010, 50)).Ok); Assert.Contains("STBY", a.All);   // la banda non la conferma: sola radio
        g.SetTransmitting(true); air = true; g.SetTransmitting(false);   // fine del messaggio, ma la radio è ancora in aria
        a.Band = "40"; g.OnStateChanged(); g.Tick(); Assert.DoesNotContain("OPER", a.All);
        air = false; g.Tick(); Assert.Contains("OPER", a.All);
    }

    [Fact]
    public async Task Dopo_un_messaggio_in_STBY_si_lascia_il_tempo_di_leggere_il_pedale()
    {
        var (g, a, _, _) = Make(); g.HoldMs = 300; g.OnFrequency(7010);
        Assert.True((await g.BeforeTransmitAsync(7010, 50)).Ok);
        g.SetTransmitting(true); a.Band = "40"; g.SetTransmitting(false); g.Tick(); Assert.DoesNotContain("OPER", a.All);
        await Task.Delay(400); g.Tick(); Assert.Contains("OPER", a.All);
    }

    [Fact]
    public async Task Amplificatore_perso_mentre_era_in_OPER_si_dice_una_volta()
    {
        var (g, a, _, _) = Make("40"); g.OnStateChanged();
        a.Connected = false; a.Operate = null;
        var r = await g.BeforeTransmitAsync(14025, 50); Assert.True(r.Ok); Assert.Contains("non risponde", r.Message);
        Assert.Equal((true, ""), await g.BeforeTransmitAsync(7010, 50));            // già detto
        a.Connected = true; Assert.Equal((true, ""), await g.BeforeTransmitAsync(14025, 50));
        a.Operate = true; g.OnStateChanged(); a.Operate = null;                      // tornato e poi di nuovo muto, su una banda esclusa
        r = await g.BeforeTransmitAsync(7010, 50); Assert.True(r.Ok); Assert.Contains("non risponde", r.Message);
        (g, a, _, _) = Make(); a.Operate = false; g.OnStateChanged(); a.Connected = false; a.Operate = null;
        Assert.Equal((true, ""), await g.BeforeTransmitAsync(14025, 50));            // era in STBY: niente da dire
    }
}
