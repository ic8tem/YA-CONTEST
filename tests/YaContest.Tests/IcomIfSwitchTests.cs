// YA-CONTEST — GPL-3.0-or-later
// Uscita USB AF/IF della IC-7300 letta e verificata, con la radio simulata e (se c'è) la Hamlib vera sulla stessa porta.
using Xunit;
using Xunit.Abstractions;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Icom;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

public class IcomIfSwitchTests
{
    readonly ITestOutputHelper _out;
    public IcomIfSwitchTests(ITestOutputHelper o) => _out = o;

    static (SharedPort Port, CivSimulator Sim) Radio()
    {
        var (a, b) = MemoryPortTransport.CreatePair("IF7300"); b.Open();
        var p = new SharedPort(a); p.Open();
        var sim = new CivSimulator(b) { FreqHz = 7_010_000, Mode = 0x03 }; sim.Start();
        return (p, sim);
    }

    [Fact]
    public void Si_cambia_solo_se_serve_e_si_rilegge()
    {
        var (p, sim) = Radio(); int toHamlib = 0; p.DataReceived += d => toHamlib += d.Length;
        try
        {
            var r = IcomRadioProfiles.IC7300;
            Assert.False(IcomIfSwitch.Read(p, r));
            Assert.Equal(IfSwitchResult.Already, IcomIfSwitch.Set(p, r, false)); Assert.Equal(0, sim.UsbSets);
            Assert.Equal(IfSwitchResult.Changed, IcomIfSwitch.Set(p, r, true)); Assert.True(sim.UsbIf); Assert.Equal(1, sim.UsbSets);
            Assert.Equal(IfSwitchResult.Already, IcomIfSwitch.Set(p, r, true)); Assert.Equal(1, sim.UsbSets);   // da RTTY a CW: è già su IF
            sim.UsbLocked = true; Assert.Equal(IfSwitchResult.Refused, IcomIfSwitch.Set(p, r, false));
            sim.UsbMute = true; Assert.Equal(IfSwitchResult.NoAnswer, IcomIfSwitch.Set(p, r, false, 60));
            Assert.Null(p.RxFilter); Assert.Equal(0, toHamlib);
        }
        finally { sim.Stop(); p.Dispose(); }
    }

    [Fact]
    public void L_eco_della_domanda_non_e_una_risposta()
    {
        byte[] eco = { 0xFE, 0xFE, 0x94, 0xE0, 0x1A, 0x05, 0x00, 0x59, 0xFD }, ris = { 0xFE, 0xFE, 0xE0, 0x94, 0x1A, 0x05, 0x00, 0x59, 0x01, 0xFD };
        Assert.Null(IcomIfSwitch.Find(eco, 0x0059));
        Assert.True(IcomIfSwitch.Find(eco.Concat(ris).ToArray(), 0x0059));
        Assert.Null(IcomIfSwitch.Find(ris, 0x0069));
        Assert.Null(IcomIfSwitch.Find(ris[..9], 0x0059));
    }

    [Fact]
    public async Task Con_Hamlib_vera_si_apre_si_trasmette_e_torna_tutto_com_era()
    {
        if (!HamlibNative.Load()) { _out.WriteLine("SALTATO: " + HamlibNative.Error); return; }
        var (p, sim) = Radio(); int saved = 0; bool on = true; var prof = IcomRadioProfiles.IC7300;
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3073, SharedPort = p, ExtraConf = { ["timeout"] = "500", ["retry"] = "1" } }) { PollIntervalMs = 100 };
            await rig.ConnectAsync(); IRig r = rig;
            var f = new IfAmFilter(() => saved, hz => saved = hz, () => on);
            Assert.Equal(IfSwitchResult.Changed, await r.ExclusiveAsync(() => IcomIfSwitch.Set(p, prof, true)));
            await f.WidenAsync(rig);
            Assert.Equal((0x02, 49, 6000, true), (sim.Mode, sim.AmFilterCode, saved, sim.UsbIf));
            await rig.SetModeAsync(Mode.CW); Assert.Equal(0x03, sim.Mode);   // messaggio
            await f.WidenAsync(rig); Assert.Equal((0x02, 6000), (sim.Mode, saved));
            for (int k = 0; k < 10; k++) Assert.Equal(IfSwitchResult.Already, await r.ExclusiveAsync(() => IcomIfSwitch.Set(p, prof, true)));   // fra le letture continue di Hamlib
            await Task.Delay(1500);
            Assert.Equal(DeviceStatus.Connected, rig.Status);
            on = false; await f.RestoreAsync(rig); await rig.SetModeAsync(Mode.CW);
            Assert.Equal(IfSwitchResult.Changed, await r.ExclusiveAsync(() => IcomIfSwitch.Set(p, prof, false)));
            await Task.Delay(300);
            Assert.Equal((0x03, 29, 0, false), (sim.Mode, sim.AmFilterCode, saved, sim.UsbIf));
            Assert.Equal((DeviceStatus.Connected, "CW", 7010.0), (rig.Status, rig.RawMode, rig.FreqKHz));
        }
        finally { sim.Stop(); p.Dispose(); }
    }

    [Theory]
    [InlineData(0x02, true, 0x03)]    // ancora in AM come l'ha lasciata il programma: torna in CW
    [InlineData(0x01, false, 0x01)]   // l'operatore l'aveva già messa in USB: non si tocca
    public async Task Dopo_un_blocco_si_rimette_appena_collegata(int found, bool restored, int left)
    {
        if (!HamlibNative.Load()) { _out.WriteLine("SALTATO: " + HamlibNative.Error); return; }
        var (p, sim) = Radio(); int saved = 6000; sim.Mode = found; sim.AmFilterCode = 49; sim.UsbIf = true;
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3073, SharedPort = p, ExtraConf = { ["timeout"] = "500", ["retry"] = "1" } }) { PollIntervalMs = 100 };
            Task<bool?>? t = null; string? raw = null;
            rig.StatusChanged += (st, _) => { if (st == DeviceStatus.Connected && t == null) { raw = rig.RawMode; t = Task.Run(() => new IfAmFilter(() => saved, hz => saved = hz, () => false).RecoverAsync(rig, Mode.CW)); } };
            await rig.ConnectAsync();
            while (t == null) await Task.Delay(10);
            Assert.Equal(restored, await t); _out.WriteLine($"modo al collegamento: «{raw}»");
            await Task.Delay(300);
            Assert.Equal((left, restored ? 29 : 49, restored ? 0 : 6000), (sim.Mode, sim.AmFilterCode, saved));   // il filtro AM si rimette quando torna in AM
        }
        finally { sim.Stop(); p.Dispose(); }
    }
}
