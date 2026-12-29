using System.Collections.Concurrent;
using YaContest.App;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class AmpBandTests
{
    /// <summary>Amplificatore finto: registra i comandi; STBY/OPER e banda si confermano quando lo decide il test.</summary>
    sealed class FakeAmp : IAmpTarget
    {
        public bool Connected { get; set; } = true;
        public bool? Operate { get; set; } = true;
        public bool Transmitting { get; set; }
        public string Band { get; set; } = "20";
        public string Fault { get; set; } = "";
        public bool AutoConfirm = true;
        public readonly ConcurrentQueue<string> Log = new();
        public Task SetOperate(bool on) { Log.Enqueue(on ? "OPER" : "STBY"); if (AutoConfirm) Operate = on; return Task.CompletedTask; }
        public void FollowKHz(double khz) { Log.Enqueue("BAND " + (YaContest.Core.Model.Band.FromKHz(khz)?.Name ?? "?")); }
        public void SetTransmitting(bool tx) => Log.Enqueue(tx ? "TX" : "RX");
    }

    static (AmpBandGuard G, FakeAmp A, List<string> Toasts, AmpBandOptions O) Make(string type = "kpa500", params string[] excluded)
    {
        var a = new FakeAmp(); var t = new List<string>();
        var o = new AmpBandOptions { AmpType = type, Excluded = excluded.ToList() };
        return (new AmpBandGuard(a, () => o, () => new[] { "160", "80", "40", "20", "15", "10" }, m => t.Add(m)), a, t, o);
    }

    [Fact]
    public void Bande_coperte_ed_escluse()
    {
        Assert.Equal(AmpBandVerdict.Allowed, AmpBandPolicy.Evaluate("kpa1500", "60", Array.Empty<string>()));
        Assert.Equal(AmpBandVerdict.NotCovered, AmpBandPolicy.Evaluate("acom2000a", "60", Array.Empty<string>()));
        Assert.Equal(AmpBandVerdict.NotCovered, AmpBandPolicy.Evaluate("acom2000a", "6", Array.Empty<string>()));
        Assert.Equal(AmpBandVerdict.NotCovered, AmpBandPolicy.Evaluate("kpa500", "2", Array.Empty<string>()));
        Assert.Equal(AmpBandVerdict.Excluded, AmpBandPolicy.Evaluate("italab", "6", new[] { "6" }));
        Assert.Equal(AmpBandVerdict.Allowed, AmpBandPolicy.Evaluate("italab", "60", Array.Empty<string>()));   // a scelta dell'operatore
        Assert.Equal(AmpBandVerdict.UnknownBand, AmpBandPolicy.EvaluateKHz("spe", 26500, Array.Empty<string>()));
        // le bande del contest non bloccano mai: al più un avviso
        Assert.True(AmpBandPolicy.OutsideContest("30", new[] { "40", "20" }));
        Assert.False(AmpBandPolicy.OutsideContest("30", Array.Empty<string>()));
    }

    [Fact]
    public void Fuori_banda_STBY_e_ritorno_in_OPER_solo_con_banda_confermata()
    {
        var (g, a, toasts, _) = Make("kpa500", "6");
        g.OnFrequency(14025);
        Assert.Contains("BAND 20", a.Log);
        a.Log.Clear();
        g.OnFrequency(50150);                              // 6 m esclusi
        Assert.Equal(new[] { "STBY" }, a.Log);             // nessun comando di banda verso i 6 m
        Assert.True(g.StandbyByProgram);
        Assert.Contains(toasts, t => t.Contains("STBY") && t.Contains("6 m"));
        a.Log.Clear();
        g.OnFrequency(7025);                               // banda ammessa: comando di banda, OPER solo a banda confermata
        Assert.Equal(new[] { "BAND 40" }, a.Log);
        a.Band = "40"; g.OnStateChanged();
        Assert.Equal(new[] { "BAND 40", "OPER" }, a.Log);
        Assert.False(g.StandbyByProgram);
    }

    [Fact]
    public void Niente_OPER_automatico_se_lo_STBY_era_dell_operatore_o_con_allarme()
    {
        var (g, a, _, _) = Make("kpa1500");
        a.Operate = false;                                 // STBY messo dall'operatore
        g.OnFrequency(14025); a.Band = "20"; g.OnStateChanged();
        Assert.DoesNotContain("OPER", a.Log);

        var (g2, a2, _, _) = Make("kpa1500", "6");
        g2.OnFrequency(50100);                             // STBY del programma
        a2.Fault = "frequenza non valida";
        g2.OnFrequency(14025); a2.Band = "20"; g2.OnStateChanged();
        Assert.DoesNotContain("OPER", a2.Log);             // un allarme non si azzera mai da solo
    }

    [Fact]
    public void Mai_comandi_mentre_si_trasmette()
    {
        var (g, a, _, _) = Make("spe", "6");
        g.SetTransmitting(true);
        a.Log.Clear();
        g.OnFrequency(50100);
        Assert.DoesNotContain("STBY", a.Log);              // niente hot switching
        g.SetTransmitting(false);
    }

    [Fact]
    public async Task Prima_del_PTT_secondo_l_azione()
    {
        var (g, a, _, o) = Make("acom2000a");
        Assert.Equal((true, ""), await g.BeforeTransmitAsync(14025));              // banda ammessa
        var r = await g.BeforeTransmitAsync(5360);                                    // 60 m: il 2000A non li copre
        Assert.True(r.Ok); Assert.Contains("STBY", r.Message); Assert.Equal(false, a.Operate);

        a.Operate = true; a.AutoConfirm = false;                                      // l'ampli non conferma lo STBY
        r = await g.BeforeTransmitAsync(5360, confirmMs: 200);
        Assert.False(r.Ok);

        o.Action = "block"; a.AutoConfirm = true; a.Operate = true;
        r = await g.BeforeTransmitAsync(50100);
        Assert.False(r.Ok); Assert.Contains("bloccata", r.Message);

        o.Action = "warn";
        r = await g.BeforeTransmitAsync(50100);
        Assert.True(r.Ok); Assert.Equal(true, a.Operate);                              // solo avviso
    }
}
