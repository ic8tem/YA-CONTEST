// YA-CONTEST — GPL-3.0-or-later
// Prima dell'invio: «Quale categoria?», scambio inviato di prima, periodo di gara e controlli del Cabrillo.
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Tests.Sim;
using Xunit;

namespace YaContest.Tests;

public class CabrilloPrepTests
{
    static ContestDefinition Def(string file) => SimWorld.Instance.Defs.First(d => d.File == file).Def;
    static StationInfo Me() => new() { Call = "IC8TEM", CqZone = 15, ItuZone = 28, Locator = "JN70CN", Name = "Prova", Email = "prova@example.org", Province = "NA", Section = "DX", PowerW = 100, Country = "I", Continent = "EU" };
    static ScoringEngine Engine(string file, StationInfo? me = null) => new(Def(file), me ?? Me(), SimWorld.Instance.Cty);

    static long _id;
    static Qso Q(string when, string band, string call, string sent = "599 15", string rcvd = "599 14", Mode mode = Mode.CW) => new()
    {
        Id = ++_id, TimeUtc = DateTime.SpecifyKind(DateTime.Parse(when, System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc), Band = band, FreqKHz = Band.FromName(band)!.LowKHz + 20, Mode = mode, Call = call,
        SentRst = "599", SentExch = sent, RcvdRst = "599", RcvdExch = rcvd.Split(' '),
    };

    // CQ WW CW 2026: 28-29 novembre
    static List<Qso> CqwwLog() => new()
    {
        Q("2026-11-28 08:00", "20", "DL1ABC"), Q("2026-11-28 08:01", "20", "K1ABC", rcvd: "599 5"), Q("2026-11-28 08:02", "20", "JA1ABC", rcvd: "599 25"),
        Q("2026-11-28 20:00", "40", "K1ABC", rcvd: "599 5"), Q("2026-11-28 20:01", "40", "W2XYZ", rcvd: "599 5"),
    };

    static List<EdiFinding> Check(string file, List<Qso> log, StationInfo? me = null, string cat = "SINGLE-OP NON-ASSISTED ALL HIGH CW", (DateTime, DateTime)? period = null)
    {
        var e = Engine(file, me);
        var o = new CabrilloOptions { Contest = e.Def.Cabrillo, Category = ContestCategory.Parse(cat), Location = "DX", RcvdExchOf = e.RcvdWithPaddedSerials };
        return CabrilloCheck.Check(e, e.Me, log, o, cat, period ?? ContestPeriod.Find(e.Def, cat, log));
    }

    [Fact]
    public void TornateDiAltreBande_NonFuoriOrario()
    {
        // Romagna 2027: 144 il 3/1, 432 il 6/2. Fuori orario c'è solo il QSO delle 14:04 a 144
        var log = new List<Qso>
        {
            Q("2027-01-03 09:05", "2", "IK4XYZ", "59 001 JN70CN", "59 021 JN54AA", Mode.SSB), Q("2027-01-03 10:05", "2", "I2ABC", "59 002 JN70CN", "59 022 JN45AA", Mode.SSB),
            Q("2027-01-03 14:04", "2", "IK1AAA", "59 003 JN70CN", "59 023 JN45AA", Mode.SSB), Q("2027-02-06 09:05", "70cm", "IK4XYZ", "59 001 JN70CN", "59 021 JN54AA", Mode.SSB),
        };
        Assert.Equal("IK1AAA", Assert.Single(Check("ROMAGNAVHF", log), x => x.Rule == "time").Call);
    }

    // ------------------------------------------------------------------ categoria

    [Fact]
    public void Monobanda_ConQsoAltrove_IlPunteggioEQuelloDellaBanda()
    {
        var e = Engine("CQWWCW"); var log = CqwwLog();
        var tutto = e.Score(log).Score;
        var punti = log.Select(q => q.Points).ToList();
        var r = CategoryAdvisor.Build(e, log, new List<Qtc>(), ContestCategory.Parse("SINGLE-OP NON-ASSISTED 20M HIGH CW"));

        Assert.Equal(new[] { "ALL", "40M", "20M" }, r.Options.Select(o => o.Band));   // solo le bande con QSO
        Assert.All(r.Options, o => Assert.True(o.InRules));
        Assert.Equal("SO-20M-HP", r.Current.RuleId);
        Assert.Equal((3, 2), (r.Current.Qsos, r.Current.Outside));
        Assert.Equal(Engine("CQWWCW").Score(log.Where(q => q.Band == "20").Select(q => Q(q.TimeUtc.ToString("s"), q.Band, q.Call, rcvd: string.Join(" ", q.RcvdExch))).ToList()).Score, r.Current.Score);
        Assert.Equal(tutto, r.AllScore);
        Assert.True(r.Current.Score < tutto);
        Assert.Contains(r.Texts, t => t.Contains("2 dei 5 QSO") && t.Contains("2 in 40 m"));
        Assert.Contains(r.Texts, t => t.Contains("non conosce i loro risultati"));
        Assert.Equal(punti, log.Select(q => q.Points));       // i QSO del log restano coi loro punti
    }

    [Fact]
    public void TutteLeBande_NienteFuori_EGliXQsoNonContano()
    {
        var e = Engine("CQWWCW"); var log = CqwwLog(); log[4].XQso = true;
        var r = CategoryAdvisor.Build(e, log, new List<Qtc>(), ContestCategory.Parse("SINGLE-OP NON-ASSISTED ALL HIGH CW"));
        Assert.Equal((4, 0), (r.Current.Qsos, r.Current.Outside));
        Assert.Equal(r.AllScore, r.Current.Score);
        Assert.Equal(1, r.Options.Single(o => o.Band == "40M").Qsos);
    }

    [Fact]
    public void CategorieDiModo_SoloQuellePrevisteDalContest()
    {
        var e = Engine("ARIDX");
        var log = new List<Qso> { Q("2026-05-02 13:00", "20", "DL1ABC", "599 NA", "599 001"), Q("2026-05-02 13:05", "40", "F5ABC", "59 NA", "59 002", Mode.SSB), Q("2026-05-02 13:10", "20", "OK1ABC", "59 NA", "59 003", Mode.SSB) };
        var r = CategoryAdvisor.Build(e, log, new List<Qtc>(), ContestCategory.Parse("SINGLE-OP NON-ASSISTED 20M LOW SSB"));
        // l'ARI DX non ha categorie di una banda: la scelta «20M» si vede, ma è segnata come non prevista
        Assert.Equal(new[] { "MIXED", "CW", "SSB" }, r.Options.Where(o => o.InRules).Select(o => o.Mode));
        Assert.All(r.Options.Where(o => o.InRules), o => Assert.Equal("ALL", o.Band));
        Assert.Equal(("20M", "SSB", false), (r.Current.Band, r.Current.Mode, r.Current.InRules));
        Assert.Equal(1, r.Current.Qsos);
        Assert.Contains(r.Texts, t => t.Contains("non risulta fra quelle del contest"));
    }

    [Theory]
    [InlineData("SINGLE-OP NON-ASSISTED ALL HIGH MIXED ONE", "20M", "CW", "SINGLE-OP NON-ASSISTED 20M HIGH CW ONE")]
    [InlineData("SINGLE-OP LOW", "40M", "", "SINGLE-OP LOW 40M")]
    public void CambiaSoloBandaEModo(string prima, string banda, string modo, string dopo) => Assert.Equal(dopo, ContestCategory.With(prima, banda, modo));

    /// <summary>Tutte le definizioni: il rapporto e i controlli non si fermano mai e la categoria scelta c'è sempre, una volta sola.</summary>
    [Fact]
    public void TuttiIContest_RapportoEControlliSenzaErrori()
    {
        foreach (var (file, def) in SimWorld.Instance.Defs)
        {
            var e = new ScoringEngine(def, Me(), SimWorld.Instance.Cty);
            var log = def.Bands.DefaultIfEmpty("20").Select((b, i) => Q("2026-11-28 08:00", b, i % 2 == 0 ? "DL1ABC" : "K1ABC", e.SentExchange(i + 1, Mode.CW), "599 001")).ToList();
            foreach (var c in new[] { "SINGLE-OP NON-ASSISTED ALL HIGH MIXED", "MULTI-OP ASSISTED 20M LOW CW" })
            {
                var r = CategoryAdvisor.Build(e, log, new List<Qtc>(), ContestCategory.Parse(c));
                Assert.True(r.Options.Count(o => o.Current) == 1, file);
                Assert.True(r.Current.Qsos + r.Current.Outside >= r.AllQsos, file);   // nessun QSO valido si perde per strada
                CabrilloCheck.Check(e, e.Me, log, new CabrilloOptions { Category = ContestCategory.Parse(c) }, c, ContestPeriod.Find(def, c, log));
            }
        }
    }

    // ------------------------------------------------------------------ scambio inviato di prima

    [Fact]
    public void ZonaCorretta_SiContanoIQsoConQuellaVecchia()
    {
        var log = CqwwLog(); log[0].SentExch = "599 14"; log[1].SentExch = "599 14";
        var s = Assert.Single(SentExchangeAudit.Find(Engine("CQWWCW"), log));
        Assert.Equal(("zona CQ", "14", "15", 2), (s.Name, s.Old, s.New, s.Count));
        var w = SentExchangeAudit.Warning(new[] { s });
        Assert.Contains("zona CQ: 14 invece di 15 (2 QSO)", w);
        Assert.Contains("non li ha cambiati", w);
        Assert.Equal("599 14", log[0].SentExch);
        Assert.Null(SentExchangeAudit.Warning(SentExchangeAudit.Find(Engine("CQWWCW"), CqwwLog())));
    }

    [Fact]
    public void Progressivo_RstEStazioniDiverse_NonSonoDatiVecchi()
    {
        var log = new List<Qso> { Q("2026-05-02 13:00", "20", "DL1ABC", "579 NA", "599 001"), Q("2026-05-02 13:01", "20", "F5ABC", "599 RM", "599 001"), Q("2026-05-02 13:02", "20", "OK1ABC", "599 MI", "599 001") };
        log[2].Station = "IK2XXX";   // un'altra stazione nello stesso log: il suo scambio è suo
        var s = Assert.Single(SentExchangeAudit.Find(Engine("ARIDX"), log));
        Assert.Equal(("provincia", "RM", "NA", 1), (s.Name, s.Old, s.New, s.Count));
        Assert.Empty(SentExchangeAudit.Find(Engine("CQWPXCW"), new[] { Q("2026-05-30 13:00", "20", "DL1ABC", "599 007", "599 001") }));
    }

    // ------------------------------------------------------------------ periodo e scadenza

    [Fact]
    public void Periodo_IQsoDiProvaNonSpostanoLInizio()
    {
        var log = CqwwLog(); log.Insert(0, Q("2026-11-27 18:00", "20", "DL9XX"));
        var p = ContestPeriod.Find(Def("CQWWCW"), "SINGLE-OP ALL HIGH CW", log)!.Value;
        Assert.Equal(new DateTime(2026, 11, 28), p.Start); Assert.Equal(new DateTime(2026, 11, 30), p.End);
        // il regolamento: log CW entro il 1° dicembre 2026, 23:59 UTC
        Assert.Equal(new DateTime(2026, 12, 1, 23, 59, 0), ContestPeriod.Deadline(Def("CQWWCW"), p.End));
        var f = Assert.Single(Check("CQWWCW", log), x => x.Rule == "time");
        Assert.Equal("DL9XX", f.Call);
        // l'inizio scelto dall'operatore vale più di quello ricavato
        Assert.Equal(new DateTime(2026, 11, 27), ContestPeriod.Find(Def("CQWWCW"), "", log, new DateTime(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc))!.Value.Start);
    }

    [Fact]
    public void Periodo_ConPochiQsoDomenica_ValeIlCalendario()
    {
        var p = ContestPeriod.Find(Def("CQWWCW"), "", new List<Qso> { Q("2026-11-29 10:00", "20", "DL1ABC") })!.Value;
        Assert.Equal(new DateTime(2026, 11, 28), p.Start);
    }

    [Fact]
    public void RigaDelRapporto_SenzaOra_NonHaPezziDiCodice() =>
        Assert.Equal("Avviso  20" + new string(' ', 29) + "Prova", new EdiFinding(EdiSeverity.Warning, "20", null, "", "Prova").ToString());

    // ------------------------------------------------------------------ controlli

    [Fact]
    public void LogPulito_NessunErroreNeAvviso()
    {
        var f = Check("CQWWCW", CqwwLog());
        Assert.DoesNotContain(f, x => x.Severity != EdiSeverity.Info);
    }

    [Fact]
    public void ScambiMancanti_ModoEFrequenza()
    {
        var log = CqwwLog();
        log[0].RcvdExch = new[] { "599", "" };       // senza zona: nel file uscirebbe «-»
        log[1].SentExch = "599";                     // inviato a metà
        log[2].SentExch = "599 00";                  // zona 0
        log[3].Mode = Mode.SSB;                      // CQ WW CW
        log[4].FreqKHz = 14.025;                     // MHz salvati come kHz
        var f = Check("CQWWCW", log);
        EdiFinding Of(int i, string rule) => Assert.Single(f, x => x.QsoId == log[i].Id && x.Rule == rule);
        Assert.Contains("Zona", Of(0, "rcvd").Message);
        Assert.Equal(EdiSeverity.Error, Of(0, "rcvd").Severity);
        Assert.Contains("incompleto", Of(1, "sent").Message);
        Assert.Contains("00", Of(2, "sent").Message);
        Assert.Contains("SSB", Of(3, "mode").Message);
        Assert.Equal(EdiSeverity.Error, Of(4, "freq").Severity);
        Assert.True(f.FindIndex(x => x.Severity == EdiSeverity.Error) < f.FindIndex(x => x.Rule == "mode"));   // prima gli errori
        // un X-QSO non conta: non si segnala
        log[0].XQso = true;
        Assert.DoesNotContain(Check("CQWWCW", log), x => x.QsoId == log[0].Id);
    }

    [Fact]
    public void Intestazione_DatiMancanti()
    {
        var f = Check("CQWWCW", CqwwLog(), new StationInfo { Call = "IC8TEM", Section = "DX" }, "MULTI-OP ASSISTED ALL HIGH CW ONE");
        string All() => string.Join("\n", f.Where(x => x.QsoId == null).Select(x => x.Message));
        Assert.Contains("(NAME)", All()); Assert.Contains("(EMAIL)", All()); Assert.Contains("(OPERATORS)", All());
        // ARI DX senza la provincia nei dati: mancherebbe in tutti i QSO
        var ari = new List<Qso> { Q("2026-05-02 13:00", "20", "DL1ABC", "599", "599 001") };
        Assert.Contains(Check("ARIDX", ari, new StationInfo { Call = "IC8TEM", Section = "DX" }), x => x.QsoId == null && x.Severity == EdiSeverity.Error && x.Message.EndsWith("nello scambio: provincia."));
        Assert.DoesNotContain(Check("ARIDX", ari), x => x.Message.Contains("nello scambio:"));
    }

    [Fact]
    public void Regolamento_IDieciMinutiPuntanoAlQso()
    {
        var log = new List<Qso> { Q("2026-11-28 08:00", "20", "DL1ABC"), Q("2026-11-28 08:05", "40", "K1ABC", rcvd: "599 5"), Q("2026-11-28 08:12", "20", "JA1ABC", rcvd: "599 25") };
        var me = Me(); me.Operators = "IC8TEM IC8XXX";
        var cat = Def("CQWWCW").Rules!.Categories.First(c => c.TenMinuteRule);
        var f = Check("CQWWCW", log, me, $"{cat.Id} MULTI-OP ASSISTED ALL HIGH CW ONE");
        Assert.Contains(f, x => x.QsoId == log[1].Id && x.Message.Contains("10 minuti") && x.Severity == EdiSeverity.Warning);
        // il testo di File › Verifica del regolamento resta quello
        Assert.Contains(RulesChecker.Check(Engine("CQWWCW"), log, $"{cat.Id} MULTI-OP ALL HIGH CW ONE"), m => m.StartsWith("Regola dei 10 minuti: 1 QSO"));
    }

    [Fact]
    public void TanteSegnalazioniUguali_SiAccorciano()
    {
        var t0 = new DateTime(2026, 11, 28, 0, 0, 0);
        var log = Enumerable.Range(0, 250).Select(i => Q(t0.AddMinutes(i).ToString("s"), "20", $"DL{i % 10}A{(char)('A' + i / 26)}{(char)('A' + i % 26)}", "599")).ToList();
        var f = Check("CQWWCW", log).Where(x => x.Severity == EdiSeverity.Error).ToList();
        Assert.Equal(CabrilloCheck.MaxPerRule + 1, f.Count);
        Assert.Contains("altri 150 QSO", f[^1].Message);
    }
}
