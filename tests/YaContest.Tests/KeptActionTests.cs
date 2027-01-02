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

    (bool Go, string Lost) End(KeptAction k, string call, object? log = null) { var r = k.End(log ?? Log, call); r.Then?.Invoke(); return (r.Go, r.Lost); }

    [Fact]
    public void L_Invio_dopo_la_prenotazione_del_numero_non_si_perde()
    {
        var k = new KeptAction(); Assert.True(k.Start(Log, "DL1ABC", null)); Assert.False(k.Start(Log, "DL1ABC", Do("log"), true));
        Assert.Equal((true, ""), End(k, "DL1ABC")); Assert.Equal(new[] { "log" }, _done);
    }

    [Fact]
    public void Invio_due_volte_conta_uno_e_la_prenotazione_non_lo_sostituisce()
    {
        var k = new KeptAction(); Assert.True(k.Start(Log, "DL1ABC", Do("log"), true)); Assert.False(k.Start(Log, "DL1ABC", Do("ancora"), true)); Assert.False(k.Start(Log, "DL1ABC", null));
        Assert.Equal((true, ""), End(k, "DL1ABC")); Assert.Equal(new[] { "log" }, _done);
        Assert.True(k.Start(Log, "DL1ABC", Do("dopo"), true)); End(k, "DL1ABC"); Assert.Equal(new[] { "log", "dopo" }, _done);   // finita l'attesa si riparte
    }

    [Fact]
    public void Un_messaggio_e_poi_Invio_si_fanno_tutti_e_due_in_ordine()
    {
        var k = new KeptAction(); k.Start(Log, "DL1ABC", Do("F2")); k.Start(Log, "DL1ABC", Do("F2 ancora")); k.Start(Log, "DL1ABC", Do("log"), true); k.Start(Log, "DL1ABC", Do("log ancora"), true); k.Start(Log, "DL1ABC", Do("F2 dopo"));
        Assert.Equal((true, ""), End(k, "DL1ABC")); Assert.Equal(new[] { "F2", "log" }, _done);
        k.Start(Log, "DL1ABC", Do("F2")); var r = k.End(Log, "DL2XYZ"); Assert.Equal(("DL1ABC", false), (r.Lost, r.LostLog));
        k.Start(Log, "DL1ABC", Do("log"), true); r = k.End(Log, "DL2XYZ"); Assert.Equal(("DL1ABC", true), (r.Lost, r.LostLog));
    }

    [Fact]
    public void Nominativo_o_log_cambiato_si_dice_quale_QSO_manca()
    {
        var k = new KeptAction(); k.Start(Log, "DL1ABC", Do("log"), true); Assert.Equal((false, "DL1ABC"), End(k, "DL2XYZ"));
        k.Start(Log, "DL1ABC", Do("log"), true); Assert.Equal((false, "DL1ABC"), End(k, "DL1ABC", new object()));
        k.Start(Log, "DL1ABC", null); Assert.Equal((false, ""), End(k, "DL2XYZ"));                                       // era solo il numero: niente da dire
        k.Start(Log, "DL1ABC", null); k.Start(Log, "DL2XYZ", Do("secondo"), true); Assert.Equal((true, ""), End(k, "DL2XYZ"));
        k.Start(Log, "DL1ABC", Do("primo"), true); k.Start(Log, "DL2XYZ", Do("terzo"), true); Assert.Equal((true, "DL1ABC"), End(k, "DL2XYZ"));
        Assert.Equal(new[] { "secondo", "terzo" }, _done);
    }
}
