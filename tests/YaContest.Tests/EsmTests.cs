using YaContest.Core.Contest;
using Xunit;

namespace YaContest.Tests;

public class EsmTests
{
    static EsmStep Go(bool run, string call, bool dupe = false, bool complete = false, bool typed = false, string answered = "", bool inEx = false, bool force = false, bool workDupes = false)
        => EsmFlow.Next(new EsmState(run, call, dupe, complete, typed, answered, inEx, force, workDupes));

    [Fact]
    public void Run_WholeQso()
    {
        Assert.Equal(new[] { 1 }, Go(true, "").Keys);
        var a = Go(true, "DL1ABC");
        Assert.Equal(new[] { 5, 2 }, a.Keys); Assert.False(a.Log); Assert.True(a.ToExchange);
        var tu = Go(true, "DL1ABC", complete: true, typed: true, answered: "DL1ABC", inEx: true);
        Assert.Equal(new[] { 3 }, tu.Keys); Assert.True(tu.Log);
    }

    [Fact]
    public void Run_ProposedExchangeIsNotReceived()   // CQ WW: 599 e zona già scritti dal programma
    {
        var first = Go(true, "DL1ABC", complete: true);
        Assert.Equal(new[] { 5, 2 }, first.Keys); Assert.False(first.Log);
        Assert.True(Go(true, "DL1ABC", complete: true, answered: "DL1ABC", inEx: true).Log);
    }

    [Fact]
    public void Run_AgnDupeAndCorrectedCall()
    {
        Assert.Equal(new[] { 8 }, Go(true, "DL1ABC", answered: "DL1ABC", inEx: true).Keys);
        Assert.Equal(new[] { 5, 2 }, Go(true, "DL1ABD", answered: "DL1ABC", inEx: true).Keys);
        Assert.Equal(new[] { 5, 3 }, Go(true, "DL1ABD", complete: true, typed: true, answered: "DL1ABC").Keys);
        Assert.Equal(new[] { 6 }, Go(true, "DL1ABC", dupe: true).Keys);
    }

    [Fact]
    public void AltraStazione_SiRicomincia()   // chiamato DL1ABC, nessuna risposta, poi lo spot di OK2XYZ (zona già proposta)
    {
        var s = Go(false, "OK2XYZ", complete: true, answered: "DL1ABC"); Assert.Equal(new[] { 4 }, s.Keys); Assert.False(s.Log);
        var r = Go(true, "OK2XYZ", complete: true, answered: "DL1ABC", inEx: true); Assert.Equal(new[] { 5, 2 }, r.Keys); Assert.False(r.Log);
    }

    [Fact]
    public void CtrlInvio_RegistraAncheIlDoppio()
    {
        var s = Go(true, "DL1ABC", dupe: true, complete: true, force: true); Assert.Equal(new[] { 3 }, s.Keys); Assert.True(s.Log);
        Assert.Equal(new[] { 6 }, Go(true, "DL1ABC", dupe: true, force: true).Keys);   // manca lo scambio
    }

    [Fact]
    public void SearchAndPounce()
    {
        Assert.Empty(Go(false, "").Keys);
        // dal nominativo si chiama sempre e il cursore resta lì, anche con lo scambio già pieno e dopo aver chiamato
        foreach (var s in new[] { Go(false, "DL1ABC"), Go(false, "DL1ABC", complete: true, answered: "DL1ABC"), Go(false, "DL1ABC", complete: true, typed: true) })
        { Assert.Equal(new[] { 4 }, s.Keys); Assert.False(s.Log); Assert.False(s.ToExchange); }
        // dallo scambio: completo, anche solo proposto, registra; incompleto richiama
        var ok = Go(false, "DL1ABC", complete: true, inEx: true); Assert.Equal(new[] { 2 }, ok.Keys); Assert.True(ok.Log);
        Assert.Equal(new[] { 4 }, Go(false, "DL1ABC", answered: "DL1ABC", inEx: true).Keys);
        Assert.True(Go(false, "DL1ABC", complete: true, force: true).Log);   // Ctrl+Invio
    }

    [Fact]
    public void Run_DoppioLavoratoNormalmente()
    {
        var a = Go(true, "DL1ABC", dupe: true, workDupes: true); Assert.Equal(new[] { 5, 2 }, a.Keys); Assert.True(a.ToExchange);
        var tu = Go(true, "DL1ABC", dupe: true, complete: true, answered: "DL1ABC", inEx: true, workDupes: true); Assert.Equal(new[] { 3 }, tu.Keys); Assert.True(tu.Log);
    }

    [Fact]
    public void LogWord()
    {
        Assert.True(MacroActions.HasLog("TU * {log}"));
        Assert.Equal("TU *", MacroActions.WithoutLog("TU * {LOG}"));
        Assert.Equal("{LOG}", MacroActions.SetLog("", true));
        Assert.Equal("ciao {LOG}", MacroActions.SetLog("ciao {LOG}", true));
        Assert.Equal("ciao", MacroActions.SetLog("ciao {LOG}", false));
    }
}
