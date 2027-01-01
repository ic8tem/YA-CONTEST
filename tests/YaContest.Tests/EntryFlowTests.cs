// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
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
        var early = new TxAttempt(); early.Stop(); early.End(); Assert.False(await early.Started);  // Esc prima che partisse: nessuno l'ha sentito
        Assert.Contains("fermato con Esc prima di partire", early.NotLogged("DL1ABC"));
        var denied = new TxAttempt(); denied.Fail("no"); denied.Stop(); denied.End(); Assert.False(await denied.Started);   // negato prima dell'Esc
        var done = new TxAttempt(); done.OnAir(); done.End(); done.Stop(); Assert.Null(done.AfterLog("DL1ABC"));
    }

    [Fact]
    public async Task Messaggio_AFSK_in_coda_il_QSO_segue_il_suo_turno()
    {
        var q = new YaContest.Radio.Keying.TxQueue<TxAttempt>();
        TxAttempt call = new(), tu = new(), cq = new();
        Assert.True(q.Enter(call)); call.OnAir(); Assert.False(q.Enter(tu)); Assert.False(q.Enter(cq));
        Assert.False(tu.Started.IsCompleted);                                  // aspetta: il QSO non è ancora nel log
        call.End(); Assert.Same(tu, q.Next()); tu.OnAir(); Assert.True(await tu.Started); tu.End(); Assert.Null(tu.AfterLog("DL1ABC"));
        Assert.False(cq.Started.IsCompleted);
        foreach (var m in q.Clear()) { m.Stop(); m.End(); }                    // Esc svuota la coda
        Assert.False(await cq.Started); Assert.True(cq.Ended.IsCompleted); Assert.StartsWith("⚠ DL1ABC non registrato", cq.NotLogged("DL1ABC"));
        Assert.Null(q.Leave()); Assert.True(q.Enter(new TxAttempt()));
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

    // ------------------------------------------------------------------ VFO girato in S&P
    static readonly DateTime T = new(2027, 1, 1, 12, 0, 0, DateTimeKind.Utc);
    static EntryPlace At(double khz, Mode m = Mode.CW, bool run = false) { var p = new EntryPlace(); p.Typed("DL1ABC", khz, "20", m, run, T); return p; }

    [Theory]
    [InlineData(Mode.CW, 14025.3, false)] [InlineData(Mode.CW, 14025.4, true)] [InlineData(Mode.RTTY, 14024.6, true)]
    [InlineData(Mode.SSB, 14026.0, false)] [InlineData(Mode.SSB, 14026.1, true)]
    public void Stazione_non_chiamata_lasciata(Mode m, double now, bool left) => Assert.Equal(left, At(14025, m).Left(now, "20", m));

    [Fact]
    public void Chiamata_in_RUN_o_su_un_altra_banda_resta()
    {
        var p = At(14025); Assert.True(p.Sent("DL1ABC")); Assert.False(p.Sent("DL1ABC"));
        Assert.False(p.Left(14030, "20", Mode.CW));
        p.NotSent(); Assert.True(p.Left(14030, "20", Mode.CW));                // la chiamata non è partita
        Assert.False(At(14025, run: true).Left(14030, "20", Mode.CW));
        var q = At(14025); Assert.False(q.Left(7025, "40", Mode.CW)); Assert.False(q.Left(7028, "40", Mode.CW));   // spostata di banda: si cerca la frequenza
        Assert.Equal("DL1ABC", q.Call);
        Assert.False(At(14025).Left(14025.7, "20", Mode.CW, wide: true));      // IF a 12 kHz
        Assert.False(At(14025).Left(14025.7, "20", Mode.SSB));                 // cambio di modo: la frequenza mostrata salta della nota
    }

    [Fact]
    public void La_frequenza_e_quella_dell_ultima_lettera_scritta()
    {
        var p = new EntryPlace();
        p.Typed("DL", 14025, "20", Mode.CW, false, T); p.Typed("DL1", 14025.5, "20", Mode.CW, false, T.AddSeconds(3));
        Assert.False(p.Left(14025.6, "20", Mode.CW)); Assert.Equal(14025.5, p.KHz);
        p.Typed("DL1", 14030, "20", Mode.CW, false, T.AddSeconds(9)); Assert.Equal(14025.5, p.KHz);   // stesso testo: non si è mossa
        Assert.True(p.Wait(T.AddSeconds(4)) > TimeSpan.Zero); Assert.True(p.Wait(T.AddSeconds(5)) < TimeSpan.Zero);
        p.Sent("DL1"); p.Typed("DL1ABC", 14025.5, "20", Mode.CW, false, T); Assert.False(p.Left(14030, "20", Mode.CW));   // corretta: è sempre lei
        p.Typed("OK2XYZ", 14030, "20", Mode.CW, false, T); Assert.True(p.Left(14035, "20", Mode.CW));
        p.Typed("", 14030, "20", Mode.CW, false, T); Assert.False(p.Left(14035, "20", Mode.CW));
    }

    // ------------------------------------------------------------------ «NR?» dopo la registrazione
    [Fact]
    public void Si_ripete_lo_scambio_dell_ultimo_QSO()
    {
        var wpx = new ScoringEngine(Def("CQWPXCW"), Me(), null);
        var q = new Qso { Call = "DL1ABC", SentNr = 123, SentRst = "579", Mode = Mode.CW };
        Assert.Equal("Ripeto 123 a DL1ABC", EntryLine.RepeatLabel(wpx, q));
        Assert.Equal("579 123", EntryLine.SentExchange(wpx, q.SentNr, Mode.CW, q.SentRst, "", false));
        var ww = new ScoringEngine(Def("CQWWCW"), Me(), null);
        Assert.Equal("Ripeto 15 a DL1ABC", EntryLine.RepeatLabel(ww, q));
    }

    // ------------------------------------------------------------------ coda: il clic che avvisa non fa perdere chi aspetta
    [Fact]
    public void In_attesa_torna_al_suo_posto()
    {
        var s = new CallStack(); foreach (var c in new[] { "DL1ABC", "OK2XYZ", "K1AR" }) s.Add(c, 14085);
        s.Remove("OK2XYZ"); Assert.True(s.Taken("OK2XYZ")); s.PutBack("OK2XYZ");
        Assert.Equal(new[] { "DL1ABC", "OK2XYZ", "K1AR" }, s.Calls);
        s.PutBack("OK2XYZ"); Assert.Equal(3, s.Count);
        Assert.Equal("DL1ABC", s.Next()); s.PutBack("DL1ABC"); Assert.Equal("DL1ABC", s.Calls[0]);
    }

    // ------------------------------------------------------------------ scambio proposto: log, call history, cty.dat
    static ExchangeField Fld(string id, string kind, string label = "", string? list = null) => new() { Id = id, Kind = kind, Label = label, List = list };
    static Qso Q(string call, int min, params string[] exch) => new() { Id = min, TimeUtc = T.AddMinutes(min), Band = "20", Mode = Mode.CW, Call = call, RcvdExch = exch };
    static IReadOnlyDictionary<string, string> Hist(params string[] kv)
    { var d = new Dictionary<string, string>(); for (int i = 0; i < kv.Length; i += 2) d[kv[i]] = kv[i + 1]; return d; }

    [Fact]
    public void Scambio_dal_log_poi_dalla_call_history_poi_da_cty()
    {
        var w = SimWorld.Instance; var e = new ScoringEngine(Def("CQWWCW"), Me(), w.Cty);
        var fields = e.FieldsFor("K5ZD"); int z = fields.ToList().FindIndex(f => f.Kind == "cqzone");
        var h = Hist("CqZone", "4"); var cty = w.Cty.Lookup("K5ZD");
        string[] Ask(KnownExchange k, IReadOnlyDictionary<string, string>? hist, CtyMatch? c) => KnownExchange.Values("K5ZD", fields, f => k.FromLog("K5ZD", f), hist, c, w.Lists.IsValid);
        var log = new KnownExchange(e, new[] { Q("k5zd", 9, "599", "3"), Q("K5ZD", 5, "599", "5"), Q("K1AR", 20, "599", "5") });
        Assert.Equal("3", Ask(log, h, cty)[z]);                                                  // il QSO più recente, non l'ultimo in elenco
        var none = new KnownExchange(e, Array.Empty<Qso>());
        Assert.Equal("4", Ask(none, h, cty)[z]);
        Assert.Equal(cty!.CqZone.ToString(), Ask(none, null, cty)[z]);
        Assert.Equal("", Ask(none, null, null)[z]);
        Assert.Equal("", Ask(log, h, cty)[fields.ToList().FindIndex(f => f.Kind == "rst")]);      // il rapporto non si propone
        var x = Q("K5ZD", 30, "599", "8"); x.XQso = true; var empty = Q("K5ZD", 40, "599", "");
        Assert.Equal("3", Ask(new KnownExchange(e, new[] { x, empty, Q("K5ZD", 9, "599", "3") }), h, cty)[z]);   // X-QSO e QSO da completare non dicono niente
        Assert.Equal("", KnownExchange.Values("K5ZD/MM", fields, f => log.FromLog("K5ZD", f), h, cty, zoneOnly: true)[z]);
    }

    [Fact]
    public void Numeri_che_cambiano_non_si_propongono()
    {
        var wpx = new ScoringEngine(Def("CQWPXCW"), Me(), null); var f = wpx.FieldsFor("DL1ABC");
        var k = new KnownExchange(wpx, new[] { Q("DL1ABC", 1, "599", "123") });
        Assert.All(KnownExchange.Values("DL1ABC", f, x => k.FromLog("DL1ABC", x), null, null), v => Assert.Equal("", v));
        var mc = new ScoringEngine(Def("INORC"), Me(), null);                                    // «Club+nr / Nr»
        var nr = mc.FieldsFor("DL1ABC").First(x => x.Id == "nr");
        Assert.Null(new KnownExchange(mc, new[] { Q("DL1ABC", 1, "599", "045") }).FromLog("DL1ABC", nr));
        Assert.Equal("CA123", new KnownExchange(mc, new[] { Q("DL1ABC", 1, "599", "CA123") }).FromLog("DL1ABC", nr));
        var trc = new ScoringEngine(Def("TRCDX"), Me(), null);
        Assert.Null(new KnownExchange(trc, new[] { Q("DL1ABC", 1, "599", "TRC45") }).FromLog("DL1ABC", trc.FieldsFor("DL1ABC").First(x => x.Id == "nr")));
        var cwt = new ScoringEngine(Def("CWT"), Me(), null); var cf = cwt.FieldsFor("K5ZD");     // nome e numero di socio restano quelli
        var ck = new KnownExchange(cwt, new[] { Q("K5ZD", 1, "RANDY", "123"), Q("K5ZD/M", 1, "RANDY", "123") });
        Assert.Equal(new[] { "RANDY", "123" }, KnownExchange.Values("K5ZD", cf, x => ck.FromLog("K5ZD", x), Hist("Name", "Bob", "Exch1", "99"), null));
    }

    [Fact]
    public void Valore_fuori_elenco_o_stazione_mobile()
    {
        var lists = SimWorld.Instance.Lists; var f = new[] { Fld("sec", "section", "", "arrl_sections") };
        Assert.Equal("CT", KnownExchange.Values("W1AW", f, _ => "ZZZ", Hist("Sect", "ct"), null, lists.IsValid)[0]);   // registrato a forza: non si ripropone
        Assert.Equal("EMA", KnownExchange.Values("W1AW", f, _ => "EMA", Hist("Sect", "ct"), null, lists.IsValid)[0]);
        Assert.Equal("CT", KnownExchange.Values("W1AW", f, _ => null, Hist("section", "qq", "Sect", "ct"), null, lists.IsValid)[0]);
        var ww = new ScoringEngine(Def("CQWWCW"), Me(), SimWorld.Instance.Cty); var z = ww.FieldsFor("K5ZD").First(x => x.Kind == "cqzone");
        Assert.Null(new KnownExchange(ww, new[] { Q("K5ZD/M", 1, "599", "3") }).FromLog("K5ZD/M", z));
        Assert.Equal("JN61", KnownExchange.Values("IK0ABC", new[] { Fld("loc", "locator4") }, _ => null, Hist("Grid", "jn61fw"), null)[0]);
    }

    [Fact]
    public void Stazione_HQ_ripropone_la_sigla_data_non_la_zona()
    {
        var iaru = new ScoringEngine(Def("IARUHF"), Me(), SimWorld.Instance.Cty); var f = iaru.FieldsFor("DA0HQ"); int i = f.ToList().FindIndex(x => x.Kind == "ituzone");
        var cty = SimWorld.Instance.Cty.Lookup("DA0HQ");
        Assert.Equal("", KnownExchange.Values("DA0HQ", f, _ => null, null, cty)[i]);
        var k = new KnownExchange(iaru, new[] { Q("DA0HQ", 1, "599", "DARC") });
        Assert.Equal("DARC", KnownExchange.Values("DA0HQ", f, x => k.FromLog("DA0HQ", x), null, cty)[i]);
    }

    // ------------------------------------------------------------------ QSO incompleto
    [Fact]
    public void QSO_incompleto_cosa_manca_e_cosa_vale()
    {
        var w = SimWorld.Instance;
        var wpx = new ScoringEngine(Def("CQWPXCW"), Me(), w.Cty); var q = Q("DL1ABC", 1, "599", "");
        Assert.Single(IncompleteQso.Missing(wpx, q)); Assert.Empty(IncompleteQso.Missing(wpx, Q("DL1ABC", 1, "599", "127")));
        Assert.Equal(2, IncompleteQso.Missing(wpx, Q("DL1ABC", 1)).Count);                 // neanche il rapporto
        Assert.True(wpx.Evaluate(q, Array.Empty<Qso>()).Points > 0);                       // i punti sì
        var ari = new ScoringEngine(Def("ARIDX"), new StationInfo { Call = "DL1ABC", CqZone = 14, ItuZone = 28 }, w.Cty);
        var full = ari.Evaluate(Q("IK8ABC", 1, "599", "NA"), Array.Empty<Qso>()); var half = ari.Evaluate(Q("IK8ABC", 1, "599", ""), Array.Empty<Qso>());
        Assert.Single(IncompleteQso.Missing(ari, Q("IK8ABC", 1, "599", "")));
        Assert.Equal(full.Points, half.Points); Assert.True(half.NewMults.Count < full.NewMults.Count);   // la provincia che manca non è un moltiplicatore
    }

    [Fact]
    public void QSO_incompleto_la_spiegazione()
    {
        Assert.Equal("QSO non valido: manca Nr", IncompleteQso.Title(new[] { "Nr" }));
        Assert.Equal("Se lo salvi: il numero 124 è usato, DL1ABC ha il QSO buono nel suo log e l'errore resta nel tuo.", IncompleteQso.IfSaved("DL1ABC", true, 124));
        Assert.Equal("Se non lo salvi: DL1ABC non ti trova quando controllano il suo log, e il numero 124 resta per il prossimo.", IncompleteQso.IfNotSaved("DL1ABC", true, 124));
        Assert.Equal("Se lo salvi: DL1ABC ha il QSO buono nel suo log e l'errore resta nel tuo.", IncompleteQso.IfSaved("DL1ABC", false, 124));
        Assert.DoesNotContain("numero", IncompleteQso.IfNotSaved("DL1ABC", false, null));
        Assert.Contains("il numero resta", IncompleteQso.IfNotSaved("DL1ABC", true, null));   // multi-op, numero non ancora chiesto
    }

    // ------------------------------------------------------------------ pile-up: un pezzo del nominativo, poi tutto
    [Theory]
    [InlineData("IK8")] [InlineData("IK8?")] [InlineData("8ABC")] [InlineData("?8ABC")] [InlineData("?ABC")]
    public void RUN_pezzo_di_nominativo_poi_suo_call_e_TU(string piece)
    {
        var first = EsmFlow.Next(new EsmState(true, piece, false, true, false, "", false));       // zona già proposta: non è ancora ricevuta
        Assert.Equal(new[] { 5, 2 }, first.Keys); Assert.False(first.Log); Assert.True(first.ToExchange);
        Assert.True(EntryLine.SameStation(piece, "IK8ABC"));
        foreach (bool typed in new[] { true, false })
        {
            var end = EsmFlow.Next(new EsmState(true, "IK8ABC", false, true, typed, piece, true));
            Assert.Equal(new[] { 5, 3 }, end.Keys); Assert.True(end.Log);
        }
        Assert.Equal(new[] { 3 }, EsmFlow.Next(new EsmState(true, "IK8ABC", false, true, true, "IK8ABC", true)).Keys);   // nominativo già giusto: solo TU
    }

    // ------------------------------------------------------------------ nominativo dubbio: si dice, non si ferma
    [Fact]
    public void Nominativo_dubbio()
    {
        string? D(string c, bool? known = false, bool log = false, params string[] near) => EntryLine.DoubtfulCall(c, _ => known, _ => log, _ => near);
        Assert.Equal("DL1ABX non è nel database; forse DL1ABC, DL1AX", D("DL1ABX", false, false, "DL1ABC", "DL1AX"));
        Assert.Null(D("DL1ABX", true, false, "DL1ABC")); Assert.Null(D("DL1ABX", null, false, "DL1ABC"));   // conosciuto, o nessun database
        Assert.Null(D("DL1ABX", false, true, "DL1ABC")); Assert.Null(D("DL1ABX"));                          // già a log, o niente di simile
        Assert.Null(D("IK8", false, false, "IK8ABC")); Assert.Null(D("IK8?", false, false, "IK8ABC"));      // si sta ancora scrivendo
    }

    // ------------------------------------------------------------------ F6 «?» e F7 «QSO B4»
    [Fact]
    public void QSO_B4_dal_tasto_che_lo_contiene()
    {
        string[] old = { "CQ", "{EXCH}", "TU", "*", "!", "qso b4", "?" };
        Assert.Equal(6, MacroActions.KeyWith("B4", 7, k => k <= old.Length ? old[k - 1] : null));
        Assert.Equal(7, MacroActions.KeyWith("B4", 7, _ => "?"));                                  // tolto dalle macro: F7
        var dupe = new EsmState(true, "DL1ABC", true, false, false, "", false);
        Assert.Equal(new[] { 7 }, EsmFlow.Next(dupe).Keys); Assert.Equal(new[] { 6 }, EsmFlow.Next(dupe with { B4Key = 6 }).Keys);
    }

    [Fact]
    public void Tasti_di_serie_vecchi_scambiati_quelli_cambiati_no()
    {
        static bool B4(string t) => t == "QSO B4"; static bool Q(string t) => t == "?";
        var d = new Dictionary<string, string> { ["CW.F6"] = "QSO B4", ["CW.F7"] = "?" };
        Assert.True(MacroActions.SwapIfDefault(d, "CW.F6", "CW.F7", B4, Q)); Assert.Equal(("?", "QSO B4"), (d["CW.F6"], d["CW.F7"]));
        Assert.False(MacroActions.SwapIfDefault(d, "CW.F6", "CW.F7", B4, Q)); Assert.Equal("?", d["CW.F6"]);   // una volta sola
        var mine = new Dictionary<string, string> { ["CW.F6"] = "QSO B4", ["CW.F7"] = "? ?" };
        Assert.False(MacroActions.SwapIfDefault(mine, "CW.F6", "CW.F7", B4, Q)); Assert.Equal("QSO B4", mine["CW.F6"]);
        Assert.False(MacroActions.SwapIfDefault(new Dictionary<string, string>(), "CW.F6", "CW.F7", B4, Q));
    }

    // ------------------------------------------------------------------ serie S&P facoltativa
    [Fact]
    public void Serie_SP_facoltativa()
    {
        var m = new Dictionary<string, string> { ["CW.F2"] = "{EXCH}", ["RTTY.F2"] = "! {EXCH} {EXCH} !", ["SP.RTTY.F2"] = "{EXCH} {EXCH}" };
        Assert.Equal("SP.RTTY.F2", MacroSeries.Key("RTTY.F2", false, m.ContainsKey)); Assert.Equal("RTTY.F2", MacroSeries.Key("RTTY.F2", true, m.ContainsKey));
        Assert.Equal("CW.F2", MacroSeries.Key("CW.F2", false, m.ContainsKey));               // senza versione S&P: quella di RUN
        Assert.Equal(("F2", "SP.F2", "F19"), (MacroSeries.VoiceName(2), MacroSeries.VoiceName(102), MacroSeries.VoiceName(19)));
        Assert.Equal("F5+F2", MacroSeries.KeyNames(new[] { 5, 102 }));
        Assert.True(MacroSeries.F1CallsCq(true, "QRL?")); Assert.True(MacroSeries.F1CallsCq(false, " ")); Assert.True(MacroSeries.F1CallsCq(false, "CQ TEST *"));
        Assert.False(MacroSeries.F1CallsCq(false, "QRL?"));                                   // in S&P resta in S&P
    }

    [Fact]
    public void File_mc_con_le_due_sezioni()
    {
        var (run, sp) = MacroFile.Parse(new[] { "# RUN Messages e S&P Messages", "F1 CQ,cq test * test", "F2 Exch,{EXCH}", "F12 Wipe,{WIPE}", "#", "# S&P Messages", "F1 QRL,qrl?", "F2 Exch,tu {EXCH}", "F13 No,x", "testo" });
        Assert.Equal(3, run.Count); Assert.Equal(("CQ", "cq test * test"), run[1]); Assert.Equal(2, sp.Count); Assert.Equal("qrl?", sp[1].Text); Assert.Equal("tu {EXCH}", sp[2].Text);
        var (r2, s2) = MacroFile.Parse(new[] { "F1 CQ,cq", "F2 A && B,x,y", "F1 S&&P,qrl?", "F2 B,z" });                                    // senza titoli
        Assert.Equal(("A & B", "x,y"), r2[2]); Assert.Equal("qrl?", s2[1].Text); Assert.Equal("z", s2[2].Text);
        Assert.Empty(MacroFile.Parse(new[] { "F1 CQ,cq" }).Sp);
    }

    // ------------------------------------------------------------------ nominativi in attesa in CW e fonia
    [Theory]
    [InlineData(Mode.CW)] [InlineData(Mode.SSB)] [InlineData(Mode.RTTY)]
    public void Coda_vale_qui_in_questo_modo_e_in_RUN(Mode mode)
    {
        CallStack Two() { var s = new CallStack(); Assert.Null(s.Check(14025, mode, true)); s.Add("DL1ABC", 14025); s.Add("OK2XYZ", 14025); return s; }
        var q = Two(); Assert.Null(q.Check(14025.4, mode, true)); Assert.Equal(2, q.Count); Assert.Equal("DL1ABC", q.Next());
        Assert.Equal("Frequenza cambiata", q.Check(14027, mode, true)); Assert.Equal(0, q.Count); Assert.Null(q.Check(14030, mode, true));   // vuota: niente da dire
        q = Two(); Assert.Equal("Frequenza cambiata", q.Check(7025, mode, true));                                                           // altra banda
        q = Two(); Assert.Equal("Modo cambiato", q.Check(14025, mode == Mode.CW ? Mode.SSB : Mode.CW, true)); Assert.Equal(0, q.Count);
        q = Two(); Assert.Equal("S&P", q.Check(14025, mode, false)); Assert.Equal(0, q.Count);
    }

    // ------------------------------------------------------------------ prossimo già scritto e nominativi in attesa
    [Fact]
    public void Il_prossimo_gia_scritto_va_nel_campo_e_chi_aspetta_resta_in_coda()
    {
        var line = new[] { "DL1ABC", "599", "14" };
        var s = new CallStack(); s.Add("OK2XYZ", 14025);
        void After(string[] now, bool called) { if (EntryLine.TakesWaiting(EntryLine.TypedAhead(line, now), called)) s.Next(); }
        After(new[] { "DL1ABC", "599", "14K1AR" }, false); Assert.Equal(new[] { "OK2XYZ" }, s.Calls);   // si era già scritto K1AR
        After(new[] { "K1AR", "599", "15" }, false); Assert.Equal(new[] { "OK2XYZ" }, s.Calls);          // riga di un'altra stazione
        After(new[] { "DL1ABC", "599", "14K1AR" }, true); Assert.Empty(s.Calls);                         // «TU NOW OK2XYZ» è già in aria
        s.Add("OK2XYZ", 14025); After(line, false); Assert.Empty(s.Calls);                               // niente di scritto: il primo in attesa
    }

    [Fact]
    public void Prossimo_nominativo_scritto_nel_progressivo_resta_intero()
    {
        string Type(string field, string keys, bool ahead) { foreach (var c in keys) field = EntryLine.SerialTyped(field + c, true, ahead); return field; }
        var line = new[] { "DL1ABC", "599", "14" };
        Assert.Equal("OK1ABC", EntryLine.TypedAhead(line, new[] { "DL1ABC", "599", Type("14", "OK1ABC", true) }));
        Assert.Equal("009", Type("", "TTN", false)); Assert.Equal("TTN", EntryLine.SerialTyped("TTN", false, false));
    }
}
