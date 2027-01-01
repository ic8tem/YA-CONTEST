// YA-CONTEST — GPL-3.0-or-later
// Radio che rifiuta una frequenza, messaggi AFSK in coda e CAT che cade in gara.
using YaContest.Core.Model;
using YaContest.Radio.Keying;
using YaContest.Radio.Rig;
using Xunit;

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

    [Fact]
    public async Task Messaggi_AFSK_uno_alla_volta_e_Esc_svuota_la_coda()
    {
        // stesso giro di AppServices.SendRtty: chi trova libero trasmette e prende i seguenti prima di lasciare il turno
        var q = new TxQueue<string>(); var air = new List<string>(); int on = 0, most = 0;
        var go = new SemaphoreSlim(0);
        async Task Send(string text)
        {
            if (!q.Enter(text)) return;
            for (string? t = text; t != null; t = q.Leave())
                for (string? m = t; m != null; m = q.Next())
                {
                    most = Math.Max(most, Interlocked.Increment(ref on));
                    lock (air) air.Add(m);
                    await go.WaitAsync();
                    Interlocked.Decrement(ref on);
                }
        }
        var first = Send("F1"); _ = Send("F2"); _ = Send("F3");
        Assert.Equal(new[] { "F1" }, air);      // il secondo tasto non taglia il primo
        go.Release(3); await first;
        Assert.Equal(new[] { "F1", "F2", "F3" }, air);
        Assert.Equal(1, most);

        air.Clear();
        first = Send("F1"); _ = Send("F2");
        q.Clear();                              // Esc
        _ = Send("F4");                         // premuto subito dopo Esc: parte
        go.Release(2); await first;
        Assert.Equal(new[] { "F1", "F4" }, air);
        Assert.True(q.Enter("F5")); Assert.Null(q.Leave());   // coda libera
    }
}
