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
}
