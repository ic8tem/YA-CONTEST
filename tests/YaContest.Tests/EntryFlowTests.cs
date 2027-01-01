// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Inserimento: sigle HQ, VFO girato in S&amp;P, «NR?» dopo il QSO, messaggio che non parte.</summary>
public class EntryFlowTests
{
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static StationInfo Me() => new() { Call = "IC8TEM", CqZone = 15, ItuZone = 28 };

    // ------------------------------------------------------------------ IARU HF: zona o sigla dell'associazione
    static ExchangeField ItuField(string contest) => new ScoringEngine(Def(contest), Me(), null).FieldsFor("DA0HQ").First(f => f.Kind == "ituzone");

    [Theory]
    [InlineData("28", true)] [InlineData("90", true)] [InlineData("DARC", true)] [InlineData("AC", true)] [InlineData("R1", true)] [InlineData("NATO", true)]
    [InlineData("128", false)] [InlineData("0", false)] [InlineData("4U", false)] [InlineData("", false)] [InlineData("DA-C", false)]
    public void IARU_zona_o_sigla(string v, bool ok) => Assert.Equal(ok, EntryLine.ValidItuZone(ItuField("IARUHF"), v));

    [Fact]
    public void IARU_le_sigle_non_diventano_numeri()
    {
        var f = ItuField("IARUHF");
        Assert.True(f.Hq); Assert.True(EntryLine.IsSociety(f, "NATO")); Assert.True(EntryLine.IsSociety(f, "AC"));
        Assert.False(EntryLine.IsSociety(f, "2N"));                     // 29 abbreviato
        var plain = new ExchangeField { Kind = "ituzone" };             // contest senza sigle
        Assert.False(EntryLine.IsSociety(plain, "TN")); Assert.False(EntryLine.ValidItuZone(plain, "DARC")); Assert.True(EntryLine.ValidItuZone(plain, "28"));
    }

    [Fact]
    public void IARU_a_una_stazione_HQ_non_si_propone_la_zona()
    {
        var f = ItuField("IARUHF");
        Assert.True(EntryLine.SendsSociety(f, "DA0HQ")); Assert.True(EntryLine.SendsSociety(f, "tm0hq "));
        Assert.False(EntryLine.SendsSociety(f, "DA0H")); Assert.False(EntryLine.SendsSociety(f, "DL1ABC"));
        Assert.False(EntryLine.SendsSociety(new ExchangeField { Kind = "ituzone" }, "DA0HQ"));
    }

    [Theory]
    [InlineData("CQWWSSB", Mode.FM, false)] [InlineData("CQWWSSB", Mode.SSB, false)] [InlineData("CQWWSSB", Mode.RTTY, true)] [InlineData("CQWWCW", Mode.SSB, true)]
    public void Avviso_0_punti_secondo_il_contest(string contest, Mode m, bool warn) =>
        Assert.Equal(warn, new ScoringEngine(Def(contest), Me(), null).ModeWarning(m) != null);

    // ------------------------------------------------------------------ messaggio che chiude il QSO
    [Fact]
    public async Task Messaggio_in_aria_e_finito()
    {
        var t = new TxAttempt(); var send = new TaskCompletionSource<bool>();
        var f = t.Follow(send.Task, 10);
        Assert.True(await t.Started); Assert.False(t.Ended.IsCompleted);      // trasmette ancora: il QSO va già nel log
        send.SetResult(true); Assert.True(await f); t.End();
        Assert.Null(t.AfterLog("DL1ABC")); Assert.Equal("", t.Reason);
    }

    [Fact]
    public async Task Messaggio_non_partito_dice_perche()
    {
        var no = new TxAttempt(); no.Fail("20 m: trasmette RUN"); no.End();   // permesso negato
        Assert.False(await no.Started);
        Assert.Equal("⚠ DL1ABC non registrato, il messaggio non è partito: 20 m: trasmette RUN — Ctrl+Invio registra comunque", no.NotLogged("DL1ABC"));
        Assert.Equal("DL1ABC: messaggio non partito (20 m: trasmette RUN), il QSO è nel log", no.AfterLog("DL1ABC"));   // con Ctrl+Invio

        var key = new TxAttempt();                                            // la porta del keyer dà errore subito
        Assert.False(await key.Follow(Task.FromResult(false), 1000)); Assert.False(key.Started.IsCompleted);
        key.Fail("il keyer CW non ha trasmesso"); key.End(); Assert.False(await key.Started);

        var ex = new TxAttempt();
        await Assert.ThrowsAsync<InvalidOperationException>(() => ex.Follow(Task.FromException<bool>(new InvalidOperationException("porta")), 1000));
        ex.End(); Assert.False(await ex.Started); Assert.NotEqual("", ex.Reason);   // comunque vada, chi aspetta ha una risposta
    }

    [Fact]
    public async Task Messaggio_fermato_con_Esc_il_QSO_resta()
    {
        var t = new TxAttempt(); t.OnAir(); t.Stop(); t.Fail("il keyer CW non ha trasmesso"); t.End();
        Assert.True(await t.Started); Assert.Equal("DL1ABC: messaggio fermato, il QSO è nel log", t.AfterLog("DL1ABC"));
        var early = new TxAttempt(); early.Stop(); early.End(); Assert.True(await early.Started);   // Esc mentre si aspettava il permesso
        var denied = new TxAttempt(); denied.Fail("no"); denied.Stop(); denied.End(); Assert.False(await denied.Started);   // negato prima dell'Esc
        var done = new TxAttempt(); done.OnAir(); done.End(); done.Stop(); Assert.Null(done.AfterLog("DL1ABC"));
    }

    [Fact]
    public async Task Errore_a_meta_messaggio_e_tasto_a_mano()
    {
        var t = new TxAttempt(); t.OnAir(); t.Fail("porta COM3 chiusa"); t.End();
        Assert.True(await t.Started); Assert.Equal("DL1ABC: messaggio non trasmesso per intero (porta COM3 chiusa), il QSO è nel log", t.AfterLog("DL1ABC"));
        var hand = TxAttempt.ByHand(); Assert.True(hand.Started.Result); Assert.Null(hand.AfterLog("DL1ABC"));
        Assert.False(TxAttempt.Failed("x").Started.Result);
    }

    [Fact]
    public void Nominativo_scritto_mentre_parte_il_saluto()
    {
        var line = new[] { "DL1ABC", "599", "14" };
        Assert.Equal("", EntryLine.TypedAhead(line, line));
        Assert.Equal("OK", EntryLine.TypedAhead(line, new[] { "DL1ABC", "599", "14OK" }));
        Assert.Equal("OK", EntryLine.TypedAhead(line, new[] { "DL1ABC", "599", "OK" }));      // il campo era selezionato
        Assert.Equal("OK", EntryLine.TypedAhead(line, new[] { "DL1ABCOK", "599", "14" }));
        Assert.Null(EntryLine.TypedAhead(line, new[] { "OK2XYZ", "599", "15" }));             // un altro spot
        Assert.Null(EntryLine.TypedAhead(line, new[] { "DL1ABC", "599" }));
    }
}
