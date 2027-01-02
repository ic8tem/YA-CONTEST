// YA-CONTEST — GPL-3.0-or-later
// Tasti premuti mentre si accerta la banda del MAIN dell'IC-9700.
using Xunit;
using YaContest.Core.Contest;

namespace YaContest.Tests;

public class KeptActionTests
{
    static readonly object Log = new();
    readonly List<string> _done = new();
    Action Do(string s) => () => _done.Add(s);

    (bool Go, string Lost) End(KeptAction k, string call, object? log = null) { var (go, then, lost) = k.End(log ?? Log, call); then?.Invoke(); return (go, lost); }

    [Fact]
    public void L_Invio_dopo_la_prenotazione_del_numero_non_si_perde()
    {
        var k = new KeptAction(); Assert.True(k.Start(Log, "DL1ABC", null)); Assert.False(k.Start(Log, "DL1ABC", Do("log")));
        Assert.Equal((true, ""), End(k, "DL1ABC")); Assert.Equal(new[] { "log" }, _done);
    }

    [Fact]
    public void Invio_due_volte_conta_uno_e_la_prenotazione_non_lo_sostituisce()
    {
        var k = new KeptAction(); Assert.True(k.Start(Log, "DL1ABC", Do("log"))); Assert.False(k.Start(Log, "DL1ABC", Do("ancora"))); Assert.False(k.Start(Log, "DL1ABC", null));
        Assert.Equal((true, ""), End(k, "DL1ABC")); Assert.Equal(new[] { "log" }, _done);
        Assert.True(k.Start(Log, "DL1ABC", Do("dopo"))); End(k, "DL1ABC"); Assert.Equal(new[] { "log", "dopo" }, _done);   // finita l'attesa si riparte
    }

    [Fact]
    public void Nominativo_o_log_cambiato_si_dice_quale_QSO_manca()
    {
        var k = new KeptAction(); k.Start(Log, "DL1ABC", Do("log")); Assert.Equal((false, "DL1ABC"), End(k, "DL2XYZ"));
        k.Start(Log, "DL1ABC", Do("log")); Assert.Equal((false, "DL1ABC"), End(k, "DL1ABC", new object()));
        k.Start(Log, "DL1ABC", null); Assert.Equal((false, ""), End(k, "DL2XYZ"));                                       // era solo il numero: niente da dire
        k.Start(Log, "DL1ABC", null); k.Start(Log, "DL2XYZ", Do("secondo")); Assert.Equal((true, ""), End(k, "DL2XYZ"));
        k.Start(Log, "DL1ABC", Do("primo")); k.Start(Log, "DL2XYZ", Do("terzo")); Assert.Equal((true, "DL1ABC"), End(k, "DL2XYZ"));
        Assert.Equal(new[] { "secondo", "terzo" }, _done);
    }
}
