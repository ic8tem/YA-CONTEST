// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Model;
using YaContest.Radio.Icom;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

public class IfAmFilterTests
{
    /// <summary>Radio che ricorda un filtro per ogni modo, come le Icom.</summary>
    sealed class ModeRig : RigBase
    {
        public readonly Dictionary<string, int> W = new() { ["CW"] = 500, ["AM"] = 6000, ["LSB"] = 2400 };
        public string Now = "CW"; public bool Mute;
        public ModeRig() : base("prova") { PollIntervalMs = 20; }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() => Publish(State with { FreqKHz = 7000, RawMode = Now, Mode = MapReadMode(Now), FilterHz = Mute ? 0 : W[Now] });
        protected override void DoSetFreq(double khz) { }
        protected override void DoSetMode(string m) => Now = m;
        protected override void DoSetFilter(string m, int hz) { Now = m; W[m] = hz; }
        protected override (string Raw, int Hz)? DoGetFilter() => (Now, Mute ? 0 : W[Now]);
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    int _saved; bool _on = true;
    IfAmFilter New() => new(() => _saved, hz => _saved = hz, () => _on) { ReadDelayMs = 60 };

    [Fact]
    public async Task Alla_chiusura_torna_il_filtro_di_prima_e_quello_del_CW_non_si_tocca()
    {
        using var r = new ModeRig(); await r.ConnectAsync(); var f = New();
        await f.WidenAsync(r);
        Assert.Equal(("AM", 10000, 6000), (r.Now, r.W["AM"], _saved));
        await r.SetModeAsync(Mode.CW); await f.WidenAsync(r);   // un messaggio: il 10000 non prende il posto del 6000
        Assert.Equal((10000, 6000), (r.W["AM"], _saved));
        _on = false; await f.RestoreAsync(r); await r.SetModeAsync(Mode.CW);
        Assert.Equal((6000, 500, 0), (r.W["AM"], r.W["CW"], _saved));
    }

    [Fact]
    public async Task Modo_cambiato_dall_operatore_si_rimette_quando_la_radio_torna_in_AM()
    {
        using var r = new ModeRig(); await r.ConnectAsync(); var f = New();
        await f.WidenAsync(r); await r.SetModeAsync(Mode.SSB); await Task.Delay(100);
        _on = false; await f.RestoreAsync(r);
        Assert.Equal((10000, 2400, 6000, "LSB"), (r.W["AM"], r.W["LSB"], _saved, r.Now));
        await r.SetModeAsync(Mode.AM); await f.RestoreAsync(r);
        Assert.Equal((6000, 0), (r.W["AM"], _saved));
    }

    [Fact]
    public async Task Messaggio_o_chiusura_durante_la_lettura_non_salvano_un_valore_sbagliato()
    {
        using var r = new ModeRig(); await r.ConnectAsync(); var f = New();
        var t = f.WidenAsync(r); await Task.Delay(20); await r.SetModeAsync(Mode.CW); await t;
        Assert.Equal((6000, 0, "CW"), (r.W["AM"], _saved, r.Now));
        await Task.WhenAll(f.WidenAsync(r), f.WidenAsync(r));   // due ritorni insieme
        Assert.Equal((10000, 6000), (r.W["AM"], _saved));
        await f.RestoreAsync(r);
        t = f.WidenAsync(r); await Task.Delay(20); _on = false; await r.SetModeAsync(Mode.CW); await t;
        Assert.Equal((6000, 0), (r.W["AM"], _saved));
    }

    [Fact]
    public async Task Radio_che_non_dice_il_filtro_si_allarga_lo_stesso()
    {
        using var r = new ModeRig { Mute = true }; await r.ConnectAsync(); var f = New();
        await f.WidenAsync(r);
        Assert.Equal((10000, 0), (r.W["AM"], _saved));
    }
}
