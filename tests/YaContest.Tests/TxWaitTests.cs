// YA-CONTEST — GPL-3.0-or-later
// Messaggi che aspettano: il turno dell'altra radio (e intanto si cambia frequenza), la fine di quello fermato con Esc.
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Radio.Keying;

namespace YaContest.Tests;

public class TxWaitTests
{
    [Fact]
    public void In_attesa_la_frequenza_cambia_il_messaggio_non_vale_piu()
    {
        var cw = new TxPlace("20", 14025.0, Mode.CW);
        Assert.False(cw.Left(cw));
        Assert.False(cw.Left(cw with { TxKHz = 14025.3 }));          // ritocco del VFO
        Assert.True(cw.Left(cw with { TxKHz = 14025.4 }));           // un altro spot
        Assert.True(cw.Left(new TxPlace("40", 7012, Mode.CW)));
        Assert.True(cw.Left(new TxPlace("40", 0, Mode.CW)));         // banda cambiata a mano, senza radio
        Assert.True(cw.Left(cw with { Mode = Mode.SSB }));
        Assert.False(cw.Left(cw with { TxKHz = 14025.9 }, wide: true));   // IF a 12 kHz: la radio passa da CW ad AM
        var ssb = new TxPlace("20", 14200, Mode.SSB);
        Assert.False(ssb.Left(ssb with { TxKHz = 14201 })); Assert.True(ssb.Left(ssb with { TxKHz = 14201.1 }));
    }

    [Fact]
    public async Task Messaggio_premuto_dopo_Esc_mentre_quello_prima_si_chiude_parte()
    {
        // come PlayVoice: coda, _txGen alla pressione, Esc che cambia _txGen e svuota chi aspettava
        var q = new TxQueue<Msg>(); int txGen = 0; var air = new List<string>(); Task? worker = null;
        var closing = new TaskCompletionSource();
        async Task Now(Msg m)
        {
            if (m.Gen != Volatile.Read(ref txGen)) { m.Tx.Stop(); m.Tx.End(); return; }
            m.Tx.OnAir(); air.Add(m.Name);
            if (m.Name == "F2") await closing.Task;   // coda del PTT, scheda audio che si ferma
            if (m.Gen != Volatile.Read(ref txGen)) m.Tx.Stop();
            m.Tx.End();
        }
        Msg Press(string name)
        {
            var first = new Msg(name, new TxAttempt(), Volatile.Read(ref txGen));
            if (q.Enter(first)) worker = Task.Run(async () => { for (Msg? m = first; m != null; m = q.Leave()) await Now(m); });
            return first;
        }
        var f2 = Press("F2"); Assert.True(await f2.Tx.Started);
        var f3 = Press("F3"); Assert.Equal(1, q.Count);
        Interlocked.Increment(ref txGen); foreach (var m in q.Clear()) { m.Tx.Stop(); m.Tx.End(); }   // Esc
        var f4 = Press("F4"); var f5 = Press("F5");                   // subito dopo: F2 si sta ancora chiudendo
        Assert.False(f4.Tx.Started.IsCompleted);
        closing.SetResult(); await worker!;
        Assert.Equal(new[] { "F2", "F4", "F5" }, air);
        Assert.True(f2.Tx.Stopped); Assert.False(await f3.Tx.Started);
        Assert.True(await f4.Tx.Started); Assert.False(f4.Tx.Stopped); Assert.True(await f5.Tx.Started);
        Assert.True(q.Enter(f4));                                     // turno libero
    }
    sealed record Msg(string Name, TxAttempt Tx, int Gen);
}
