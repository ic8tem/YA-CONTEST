// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Tests;

/// <summary>Frequenza di CQ per banda, passaggio automatico in S&amp;P, QSO completo da non perdere.</summary>
public class CqMemoryTests
{
    [Fact]
    public void Ricorda_il_CQ_di_ogni_banda_e_l_ultimo()
    {
        var m = new CqMemory();
        Assert.Null(m.Return("20")); Assert.False(m.Left(14050, 14050, Mode.CW));
        m.Note("20", 14032, 14032, Mode.CW); m.Note("40", 7130, 7130, Mode.SSB);
        Assert.Equal(14032, m.Return("20")!.TxKHz); Assert.Equal(Mode.SSB, m.Return("40")!.Mode);
        Assert.Equal("40", m.Return("15")!.Band);   // qui nessun CQ: l'ultimo
        Assert.Null(m.On("15")); Assert.Null(m.On(null));
        m.Back(m.On("20")!); Assert.Equal("20", m.Return("15")!.Band); Assert.Equal(14032, m.Active!.TxKHz);
        m.Clear(); Assert.Null(m.Return("20"));
    }

    [Fact]
    public void Girando_il_VFO_si_lascia_il_CQ()
    {
        var m = new CqMemory(); m.Note("20", 14032, 14032, Mode.CW);
        Assert.False(m.Left(14032.3, 14032.3, Mode.CW)); Assert.True(m.Left(14032.4, 14032.4, Mode.CW));
        Assert.False(m.Left(14032.9, 14032.9, Mode.CW, wide: true));   // IF a 12 kHz
        Assert.False(m.Left(14033, 14033, Mode.SSB)); Assert.True(m.Left(14033.2, 14033.2, Mode.SSB));
        m.Leave(); Assert.False(m.Left(14100, 14100, Mode.CW));        // RUN a mano, senza F1
        Assert.NotNull(m.On("20"));                                    // ma Ctrl+Q sa ancora dove tornare
    }

    [Fact]
    public void Lo_split_non_fa_lasciare_il_CQ()
    {
        var m = new CqMemory(); m.Note("20", 14032, 14032, Mode.CW);
        Assert.False(m.Left(14040, 14032, Mode.CW));   // split acceso
        Assert.False(m.Left(14032, 14037, Mode.CW));   // ascolto spostato
        m.Note("20", 14032, 14037, Mode.CW);
        Assert.False(m.Left(14037, 14037, Mode.CW));   // split spento, o non letto per un momento
        Assert.True(m.Left(14060, 14060, Mode.CW));
    }

    [Fact]
    public void QSO_completo_al_primo_clic_si_avvisa()
    {
        var g = new LeaveGuard(); var t = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
        Assert.True(g.MayGo(false, "A", t));
        Assert.False(g.MayGo(true, "A", t)); Assert.True(g.MayGo(true, "A", t.AddSeconds(2)));
        Assert.False(g.MayGo(true, "A", t.AddSeconds(3)));                       // un'altra volta, daccapo
        Assert.False(g.MayGo(true, "B", t.AddSeconds(4)));                       // un altro spot
        Assert.False(g.MayGo(true, "B", t.AddSeconds(20)));                      // troppo tardi
        Assert.True(g.MayGo(false, "C", t.AddSeconds(21)));
    }
}
