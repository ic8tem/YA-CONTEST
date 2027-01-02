// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorAutoRuleTests
{
    [Theory]
    [InlineData(1800, RotorBandGroup.Hf)]
    [InlineData(28000, RotorBandGroup.Hf)]
    [InlineData(50000, RotorBandGroup.Vhf50)]
    [InlineData(70000, RotorBandGroup.Vhf50)]
    [InlineData(144000, RotorBandGroup.Vhf144)]
    public void Gruppi(double khz, RotorBandGroup g) => Assert.Equal(g, RotorAutoRule.Group(khz));

    static void Type(RotorAutoMemory m, string call) { for (int i = 1; i <= call.Length; i++) m.Typed(call[..i]); }

    [Fact]
    public void Dopo_lo_STOP_riparte_solo_per_un_altra_stazione()
    {
        var m = new RotorAutoMemory(); Type(m, "IK2ABC");
        Assert.False(m.Skip("IK2ABC", "2", 330, false)); m.Sent("IK2ABC", "2", 330, true);
        m.Hand("IK2ABC");                                                                     // STOP a metà giro
        Assert.True(m.Skip("IK2ABC", "2", 330, false));                                       // QSO di un'altra postazione, refresh
        Assert.True(m.Skip("IK2ABC", "70cm", 330, false)); Assert.True(m.Skip("IK2ABC", "2", 200, false));   // altra banda, altro locatore
        m.Typed("IK2AB"); m.Typed("IK2ABD"); Assert.True(m.Skip("IK2ABD", "2", 330, false));   // lettera corretta
        m.Typed(""); Type(m, "IK2"); Assert.True(m.Skip("IK2", "2", 330, false)); Type(m, "IK2ABC"); Assert.True(m.Skip("IK2ABC", "2", 330, false));   // riscritto da capo
        m.Typed(""); Type(m, "IK2XYZ"); Assert.False(m.Skip("IK2XYZ", "2", 330, false));       // altra stazione, anche nella stessa direzione
        m.Sent("IK2XYZ", "2", 330, true); Assert.False(m.Skip("IK2ABC", "2", 100, false));     // girata altrove: lo STOP di prima non conta più
    }

    [Fact]
    public void STOP_nell_attesa_o_col_campo_vuoto()
    {
        var m = new RotorAutoMemory(); Type(m, "DL1AB"); m.Hand("DL1AB");                      // prima che il comando parta
        Assert.True(m.Skip("DL1AB", "2", 350, false)); m.Typed("DL1ABC"); Assert.True(m.Skip("DL1ABC", "2", 350, false));
        m.Typed("DL1XYZ"); Assert.False(m.Skip("DL1XYZ", "2", 350, false));                    // uno spot cliccato
        m.Sent("DL1XYZ", "2", 350, true); m.Typed(""); m.Hand("");                            // campo già pulito, l'antenna va ancora là
        Type(m, "DL1XYZ"); Assert.True(m.Held("DL1XYZ")); Assert.False(m.Held("")); Assert.False(m.Held("F1ABC"));
    }

    [Fact]
    public void Una_tappa_del_giro_dascolto_non_e_uno_STOP()
    {
        var m = new RotorAutoMemory(); m.Typed("IK2ABC"); m.Sent("IK2ABC", "2", 330, true); m.Typed("");   // spot cliccato, poi campo pulito
        m.Moved(); Assert.False(m.Held("IK2ABC"));                                                        // «Riprendi»: l'antenna va alla tappa
        m.Typed("IK"); m.Moved(); m.Typed("IK2ABC"); Assert.False(m.Skip("IK2ABC", "2", 330, false));     // di nuovo il suo spot: si gira
        Assert.False(m.Skip("IK2ABC", "2", 330, true));
        m.Hand("IK2ABC"); m.Moved(); Assert.True(m.Skip("IK2ABC", "2", 330, false));                      // lo STOP vero resta
    }

    [Fact]
    public void Senza_STOP_la_stessa_direzione_non_si_ripete()
    {
        var m = new RotorAutoMemory(); m.Sent("IK2ABC", "2", 330, true);
        Assert.True(m.Skip("IK2ABC", "2", 331, false)); Assert.False(m.Skip("IK2ABC", "2", 300, false));   // spostata dal suo controllore; locatore migliore
        Assert.False(m.Skip("IK2ABC", "70cm", 330, false)); Assert.True(m.Skip("IK2ABC", "70cm", 330, true));   // l'altro rotore è altrove, o è già lì
        Assert.False(m.Skip("IK2XYZ", "2", 330, false));
        m.Sent("IK2ABC", "2", 330, false); Assert.True(m.Skip("IK2XYZ", "2", 330, false));                   // rifiutata: non si insiste
    }

    [Fact]
    public void Regole()
    {
        Assert.False(RotorAutoRule.Turn(RotorAutoMode.Never, 90, 0, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.Always, 1, 0, 30));
        Assert.False(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 355, 8, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 340, 8, 30));
        Assert.True(RotorAutoRule.Turn(RotorAutoMode.OutOfLobe, 340, null, 30));
        Assert.False(RotorAutoRule.OutOfLobe(190, 8, 60, bidirectional: true));
        Assert.False(RotorAutoRule.OutOfLobe(90, null, 30));
    }
}
