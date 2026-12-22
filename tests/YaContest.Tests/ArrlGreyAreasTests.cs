// YA-CONTEST — GPL-3.0-or-later
// Zone grigie dei contest ARRL decise dall'utente: potenza nell'ARRL DX esattamente come scritta, Sweepstakes oltre
// le 24 ore solo avviso, ARRL 10 m con lo scambio dell'altro tipo accettato come scritto con un avviso.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

public class ArrlGreyAreasTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static readonly DateTime T0 = new(2026, 12, 12, 0, 0, 0, DateTimeKind.Utc);
    static int _t;
    static Qso Q(string call, Mode mode, params string[] x) => new() { Call = call, Band = "10", Mode = mode, FreqKHz = mode == Mode.CW ? 28025 : 28450, RcvdExch = x, TimeUtc = T0.AddMinutes(_t++) };

    // ------------------------------------------------------------------ ARRL DX: potenza come scritta
    [Theory]
    [InlineData(100, "", "599 100", "5NN 100")]
    [InlineData(100, "TN", "599 100", "5NN 100")]      // i numeri tagliati valgono solo per il progressivo: mai «1TT»
    [InlineData(1000, "TN", "599 1000", "5NN 1000")]   // niente «1K» automatico
    [InlineData(1500, "T", "599 1500", "5NN 1500")]
    [InlineData(400, "TN", "599 400", "5NN 400")]
    [InlineData(5, "TN", "599 5", "5NN 5")]
    public void ArrlDx_potenza_esattamente_come_nei_dati_della_stazione(double w, string cut, string ssbLike, string cw)
    {
        var e = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "IK8ABC", PowerW = w }, Cty);
        Assert.Equal(ssbLike, e.SentExchange(1, Mode.CW));
        Assert.Equal(cw, e.SentExchangeCw(1, cut, leadingZeros: false));
        var ssb = new ScoringEngine(Def("ARRLDXSSB"), new StationInfo { Call = "IK8ABC", PowerW = w }, Cty);
        Assert.Equal("59 " + ssbLike[4..], ssb.SentExchange(1, Mode.SSB));
    }

    // ------------------------------------------------------------------ Sweepstakes: oltre le 24 ore solo avviso
    [Fact]
    public void Sweepstakes_oltre_24_ore_avvisa_ma_i_QSO_restano_nel_punteggio()
    {
        var def = Def("ARRLSSCW");
        var start = new DateTime(2026, 11, 7, 21, 0, 0, DateTimeKind.Utc);
        var secs = new[] { "CT", "EMA", "WMA", "ME", "NH", "RI", "VT", "ENY", "NLI", "NNJ", "NNY", "SNJ", "WNY", "DE", "EPA" };
        var log = new List<Qso>();
        // un QSO ogni 10 minuti per 26 ore, senza pause valide: il limite di 24 ore scatta alle 21:00 dell'8
        for (int i = 0; i < 26 * 6; i++)
            log.Add(new Qso
            {
                Call = $"W{i % 10}{(char)('A' + i / 26 % 26)}{(char)('A' + i % 26)}X", Band = "20", Mode = Mode.CW, FreqKHz = 14030,
                TimeUtc = start.AddMinutes(10 * i), RcvdExch = new[] { (i + 1).ToString(), "A", "99", secs[i % secs.Length] },
            });
        var e = new ScoringEngine(def, new StationInfo { Call = "W1XYZ", Section = "CT" }, Cty);
        var r = e.Score(log);
        Assert.Equal(log.Count, r.Qsos);              // nessun QSO tolto dal punteggio
        Assert.Equal(2L * log.Count, r.Points);
        Assert.Equal(secs.Length, r.MultsById["sec"]);

        var lim = TimeLimits.For(def, "SINGLE-OP ALL LOW CW");
        Assert.Equal(24, lim.MaxOperatingHours);
        var rep = OperatingTimeCalc.Compute(lim, log, null, null, start.AddDays(10));
        Assert.True(rep.Exhausted);
        Assert.Equal(start.AddHours(24), rep.LimitReachedAtUtc);
        Assert.Equal(12, rep.QsosAfterLimit);          // le ultime 2 ore, un QSO ogni 10 minuti
        var w = Assert.Single(rep.Warnings, x => x.StartsWith("Superate le ore"));
        Assert.Contains("(12 QSO)", w);
        Assert.Contains("Restano nel log e nel punteggio", w);

        var msgs = RulesChecker.Check(e, log, "SINGLE-OP ALL LOW CW");
        Assert.Contains(msgs, m => m.StartsWith("Superate le ore") && m.Contains("(12 QSO)"));
        Assert.Equal(log.Count, e.Score(log).Qsos);   // la verifica non tocca il log
    }

    // ------------------------------------------------------------------ ARRL 10 m: scambio dell'altro tipo
    [Fact]
    public void Arrl10_dx_con_una_sigla_accettato_con_avviso()
    {
        var e = new ScoringEngine(Def("ARRL10"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal(new[] { "rst", "serial" }, e.FieldsFor("DL1ABC").Select(f => f.Kind));
        Assert.True(e.IsMixedExchangeValue("serial", "CT"));
        Assert.False(e.IsMixedExchangeValue("serial", "123"));
        var q = Q("DL1ABC", Mode.CW, "599", "CT");
        var ev = e.Evaluate(q, new List<Qso>());
        Assert.Equal(4, ev.Points);
        Assert.Contains(ev.RuleWarnings, w => w.Contains("progressivo") && w.Contains("«CT»") && w.Contains("accettato come scritto"));
        var r = e.Score(new[] { q });
        Assert.Equal(4, r.Points);
        Assert.Equal(1, r.MultsById["dxcc"]);        // il moltiplicatore DX viene dal nominativo
        Assert.False(r.MultsById.ContainsKey("st"));  // la sigla non diventa uno stato
    }

    [Fact]
    public void Arrl10_wve_con_un_numero_accettato_senza_moltiplicatore()
    {
        var e = new ScoringEngine(Def("ARRL10"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal(new[] { "rst", "state" }, e.FieldsFor("K1ABC").Select(f => f.Kind));
        var num = Q("K1ABC", Mode.SSB, "59", "123");
        var ev = e.Evaluate(num, new List<Qso>());
        Assert.Equal(2, ev.Points);
        Assert.Empty(ev.NewMults);
        Assert.Contains(ev.RuleWarnings, w => w.Contains("stato o provincia") && w.Contains("«123»") && w.Contains("senza moltiplicatore"));
        var ok = Q("W2XYZ", Mode.SSB, "59", "NY");
        var xe = Q("XE1ABC", Mode.CW, "599", "JAL");
        var kh6 = Q("KH6ABC", Mode.CW, "599", "HI");
        Assert.Null(e.MixedExchangeWarning(ok));
        Assert.Null(e.MixedExchangeWarning(xe));
        var r = e.Score(new[] { num, ok, xe, kh6 });
        Assert.Equal(2 + 2 + 4 + 4, r.Points);          // il QSO col numero vale i suoi punti
        Assert.Equal(3, r.MultsById["st"]);              // NY in SSB, JAL e HI in CW; «123» no
        Assert.False(r.MultsById.ContainsKey("dxcc"));

        var msgs = RulesChecker.Check(e, new[] { num, ok, xe, kh6 }, "SINGLE-OP ALL LOW MIXED");
        Assert.Contains(msgs, m => m.StartsWith("1 QSO con lo scambio dell'altro tipo") && m.Contains("K1ABC"));
    }

    [Fact]
    public void Scambio_misto_solo_dove_la_definizione_lo_chiede()
    {
        var dx = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.False(dx.IsMixedExchangeValue("state", "123"));
        Assert.Null(dx.MixedExchangeWarning(new Qso { Call = "K1ABC", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", "123" }, TimeUtc = T0 }));
        var wpx = new ScoringEngine(Def("CQWPXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.False(wpx.IsMixedExchangeValue("serial", "CT"));
    }

    // ------------------------------------------------------------------ ARRL 160 m: sezione che non torna con l'area
    [Fact]
    public void Arrl160_sezione_fuori_area_accettata_con_avviso_e_da_rivedere()
    {
        var e = new ScoringEngine(Def("ARRL160"), new StationInfo { Call = "IK8ABC" }, Cty);
        Qso S(string call, string sec) => new() { Call = call, Band = "160", Mode = Mode.CW, FreqKHz = 1825, RcvdExch = new[] { "599", sec }, TimeUtc = T0.AddMinutes(_t++) };
        var bad = S("W1ABC", "STX");
        var ev = e.Evaluate(bad, new List<Qso>());
        Assert.Equal(5, ev.Points);
        Assert.Contains("Sezione STX", ev.NewMults);                   // vale come scritta
        var w = Assert.Single(ev.RuleWarnings);
        Assert.Contains("sezione STX", w); Assert.Contains("area 1", w); Assert.EndsWith("accettata come scritta", w);
        Assert.Null(e.SectionWarning(S("W1ABC", "CT")));
        Assert.Null(e.SectionWarning(S("W1ABC/5", "STX")));             // portatile nell'area 5
        Assert.Null(e.SectionWarning(S("KH6ABC", "PAC")));
        Assert.Null(e.SectionWarning(S("KL7XYZ", "AK")));
        Assert.Null(e.SectionWarning(S("KP4AA", "PR")));
        Assert.Null(e.SectionWarning(S("VE3ABC", "ONS")));
        Assert.Null(e.SectionWarning(S("VA7XYZ", "BC")));
        Assert.Null(e.SectionWarning(S("VO1AA", "NL")));
        Assert.NotNull(e.SectionWarning(S("VE3ABC", "BC")));
        Assert.NotNull(e.SectionWarning(S("KH6ABC", "CT")));

        var log = new List<Qso> { bad, S("K2XYZ", "ENY") };
        var r = e.Score(log);
        Assert.Equal(10, r.Points);
        Assert.Equal(2, r.MultsById["sec"]);
        var risky = RiskyQsos.Find(e, log, _ => true);
        var rq = Assert.Single(risky);
        Assert.Equal("W1ABC", rq.Q.Call);
        Assert.Contains(rq.Reasons, x => x.StartsWith("sezione STX, attesa CT/EMA"));
        // altri contest senza il controllo: nessun avviso
        Assert.Null(new ScoringEngine(Def("ARRLSSCW"), new StationInfo { Call = "W1XYZ" }, Cty).SectionMismatch(new Qso { Call = "W1ABC", Band = "20", Mode = Mode.CW, RcvdExch = new[] { "1", "A", "99", "STX" } }));
    }

    // ------------------------------------------------------------------ ARRL DX: potenza inviata e categoria
    [Theory]
    [InlineData(1000, "SINGLE-OP ALL LOW CW", "Potenza inviata 1000 W, categoria LOW (max 100 W)")]
    [InlineData(100, "SINGLE-OP ALL QRP CW", "Potenza inviata 100 W, categoria QRP (max 5 W)")]
    [InlineData(100, "SINGLE-OP ALL LOW CW", null)]
    [InlineData(1500, "SINGLE-OP ALL HIGH CW", null)]
    [InlineData(5, "SINGLE-OP ALL QRP CW", null)]
    public void ArrlDx_verifica_potenza_inviata_e_categoria(double w, string cat, string? expected)
    {
        var e = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "IK8ABC", PowerW = w }, Cty);
        var q = new Qso { Call = "K1ABC", Band = "20", Mode = Mode.CW, FreqKHz = 14025, RcvdExch = new[] { "599", "CT" }, TimeUtc = T0, SentExch = e.SentExchange(1, Mode.CW) };
        var msgs = RulesChecker.Check(e, new[] { q }, cat);
        if (expected == null) Assert.DoesNotContain(msgs, m => m.StartsWith("Potenza inviata"));
        else Assert.Contains(msgs, m => m.StartsWith(expected) && m.Contains("(1 QSO)"));
    }

    [Fact]
    public void ArrlDx_potenza_scritta_nelle_macro_si_legge()
    {
        Assert.Equal(1000, RulesChecker.ParsePower("KW"));
        Assert.Equal(1000, RulesChecker.ParsePower("1K"));
        Assert.Equal(1500, RulesChecker.ParsePower("1K5"));
        Assert.Equal(100, RulesChecker.ParsePower("1TT"));
        Assert.Equal(100, RulesChecker.ParsePower("100W"));
        Assert.Null(RulesChecker.ParsePower("CT"));
        // W/VE non mandano la potenza: nessun controllo
        var wve = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "W1XYZ", Section = "CT", PowerW = 1500 }, Cty);
        Assert.Null(RulesChecker.SentPowerOver(wve, Array.Empty<Qso>(), 100));
    }

    // ------------------------------------------------------------------ ARRL DX: spot non collegabili in grigio
    [Fact]
    public void ArrlDx_spot_non_collegabili_grigi_ma_occupano_la_frequenza()
    {
        var e = new ScoringEngine(Def("ARRLDXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Qso Spot(string call, double f) => new() { Call = call, Band = "20", Mode = Mode.CW, FreqKHz = f, RcvdExch = Array.Empty<string>(), TimeUtc = T0 };
        Assert.NotNull(e.ForbiddenReason(Spot("DL1ABC", 14010)));   // da fuori W/VE un DX non si collega: grigio
        Assert.NotNull(e.ForbiddenReason(Spot("KH6ABC", 14015)));   // KH6 conta come DX
        Assert.Null(e.ForbiddenReason(Spot("K1ABC", 14020)));

        // spazi liberi per il CQ: lo spot grigio a 14010 occupa la frequenza come gli altri
        var spots = new[] { 14010.0, 14020.0 };
        var gaps = BandGaps.Free(spots, 14000, 14030, 1.0);
        Assert.Equal(new[] { (14000.0, 14009.0), (14011.0, 14019.0), (14021.0, 14030.0) }, gaps);
        Assert.DoesNotContain(gaps, g => g.FromKHz <= 14010 && g.ToKHz >= 14010);
    }
}
