// YA-CONTEST — GPL-3.0-or-later
// Radio che rifiuta una frequenza, messaggi AFSK in coda e CAT che cade in gara.
using YaContest.Core.Model;
using YaContest.Radio.Rig;

namespace YaContest.Tests;

public class CatLostTests
{
    /// <summary>Radio finta: rifiuta le frequenze oltre i 30 MHz.</summary>
    sealed class HfRig : RigBase
    {
        public double Now = 14025;
        public HfRig() : base("prova") { }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() => Publish(State with { FreqKHz = Now, RawMode = "CW", Mode = Mode.CW });
        protected override void DoSetFreq(double khz) { if (khz > 30000) throw new InvalidOperationException("fuori dalle bande della radio"); Now = khz; }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    [Fact]
    public async Task Frequenza_rifiutata_la_radio_ripete_quella_vera()
    {
        using var r = new HfRig { PollIntervalMs = 20 };
        await r.ConnectAsync();
        var seen = new System.Collections.Concurrent.ConcurrentQueue<double>();
        r.FrequencyChanged += x => seen.Enqueue(x.FreqKHz);
        await r.SetFreqAsync(21010);
        Assert.Equal(new[] { 21010.0 }, seen);          // accettata: un avviso solo
        await Assert.ThrowsAsync<InvalidOperationException>(() => r.SetFreqAsync(50100));
        Assert.Equal(new[] { 21010.0, 21010.0 }, seen); // rifiutata: chi aveva già scritto 50100 torna a 21010
        Assert.Equal(21010, r.FreqKHz);
    }
}
