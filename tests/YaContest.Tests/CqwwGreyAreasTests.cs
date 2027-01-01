// YA-CONTEST — GPL-3.0-or-later
// Zone grigie del CQ WW decise dall'utente: /MM solo zona, overlay Classic, zona inviata in cifre in CW, QSO da rivedere.
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

public class CqwwGreyAreasTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static int _t;
    static Qso Q(string call, string band, params string[] x) => new() { Call = call, Band = band, Mode = Mode.CW, RcvdExch = x, TimeUtc = T0.AddSeconds(_t++) };
    static ScoringEngine E(string id = "CQWWCW", string call = "IK8ABC") => new(Def(id), new StationInfo { Call = call }, Cty);

    // ------------------------------------------------------------------ /MM: solo zona
    [Fact] public void MM_solo_zona_punti_dal_continente_della_zona()
    {
        var e = E();
        var r = e.Score(new[] { Q("DL1ABC/MM", "20", "599", "33"), Q("I2XYZ/MM", "20", "599", "15"), Q("G4ABC/MM", "40", "599", "20"), Q("F5ABC/MM", "15", "599") });
        // zona 33 = Africa: 3 punti; I2XYZ/MM in zona 15 non è «stesso paese» (non ha paese): Europa, 1 punto;
        // zona 20 a cavallo di Europa e Asia: altro continente, 3 punti; senza zona ricevuta: 3 punti
        Assert.Equal(3 + 1 + 3 + 3, r.Points);
        Assert.Equal(3, r.Mults);                       // zone 33 e 15 su 20 m, 20 su 40 m; nessun paese
        Assert.Equal(3, r.MultsById["zone"]);
        Assert.False(r.MultsById.ContainsKey("country"));
    }

    [Fact] public void MM_zona_solo_dallo_scambio_e_nessun_paese_in_valutazione()
    {
        var e = E();
        e.Score(Array.Empty<Qso>());
        var ev = e.Evaluate(Q("DL1ABC/MM", "20", "599", "33"), new List<Qso>());
        Assert.Equal("", ev.Country);
        Assert.Equal(33, ev.CqZone);
        Assert.Equal(new[] { "Zona 33" }, ev.NewMults);
        Assert.True(e.IsZoneOnly("dl1abc/mm"));
        Assert.False(e.IsZoneOnly("DL1ABC/M"));
        Assert.False(E("CQWPXCW").IsZoneOnly("DL1ABC/MM"));   // il WPX non ha la regola: /MM conta col prefisso di casa
        Assert.Equal("DL1", Wpx.Prefix("DL1ABC/MM"));
    }

    [Fact] public void MM_rtty_niente_stato_per_un_americano_in_mare()
    {
        var e = E("CQWWRTTY");
        Assert.Equal(new[] { "rst", "cqzone" }, e.FieldsFor("K1ABC/MM", new[] { "599", "8" }).Select(f => f.Kind));
        var q = Q("K1ABC/MM", "20", "599", "8"); q.Mode = Mode.RTTY;
        var r = e.Score(new[] { q });
        Assert.Equal(1, r.Mults);   // solo la zona 8, né paese K né stato
    }

    [Fact] public void Zona_continente()
    {
        Assert.Equal("NA", ScoringEngine.CqZoneContinent(5));
        Assert.Equal("SA", ScoringEngine.CqZoneContinent(11));
        Assert.Equal("EU", ScoringEngine.CqZoneContinent(15));
        Assert.Equal("AS", ScoringEngine.CqZoneContinent(25));
        Assert.Equal("OC", ScoringEngine.CqZoneContinent(32));
        Assert.Equal("AF", ScoringEngine.CqZoneContinent(38));
        Assert.Equal("", ScoringEngine.CqZoneContinent(20));
        Assert.Equal("", ScoringEngine.CqZoneContinent(40));
        Assert.Equal("", ScoringEngine.CqZoneContinent(0));
    }

    // ------------------------------------------------------------------ Classic
    static List<Qso> ClassicLog()
    {
        // 00:00–12:00 un QSO al minuto (721 minuti), pausa fino alle 20:00, poi dalle 20:00 alle 08:00 (721 minuti): 1442 minuti
        var log = new List<Qso>();
        int n = 0;
        void Run(DateTime from, int minutes)
        {
            for (int i = 0; i < minutes; i++, n++)
                log.Add(new Qso { Call = $"DL{n % 10}{(char)('A' + n / 260 % 26)}{(char)('A' + n / 10 % 26)}{(char)('A' + n % 26)}", Band = "20", Mode = Mode.CW, TimeUtc = from.AddMinutes(i), RcvdExch = new[] { "599", "14" } });
        }
        Run(T0, 721);
        Run(T0.AddHours(20), 721);
        return log;
    }

    [Fact] public void Classic_solo_se_dichiarato()
    {
        var e = E();
        var log = ClassicLog();
        Assert.Null(OverlayScore.Compute(e, log, "SINGLE-OP NON-ASSISTED ALL HIGH"));
        Assert.Null(OverlayScore.Compute(e, log, "SINGLE-OP NON-ASSISTED ALL HIGH ROOKIE"));   // overlay senza limite di ore
        Assert.NotNull(OverlayScore.Compute(e, log, "SINGLE-OP NON-ASSISTED ALL HIGH CLASSIC"));
    }

    [Fact] public void Classic_contano_solo_le_prime_24_ore()
    {
        var e = E();
        var log = ClassicLog();
        var full = e.Score(log);
        Assert.Equal(1442, full.Qsos);
        var ov = OverlayScore.Compute(e, log, "SINGLE-OP NON-ASSISTED ALL HIGH CLASSIC")!;
        Assert.Equal("CLASSIC", ov.Overlay);
        Assert.Equal(24, ov.MaxHours);
        Assert.Equal(60, ov.MinOffMinutes);
        Assert.Equal(1442, ov.OnMinutes);
        // 721 minuti il primo giorno + 719 dalle 20:00: l'ultimo minuto che conta è le 07:58
        Assert.Equal(T0.AddDays(1).AddHours(7).AddMinutes(59), ov.CutoffUtc);
        Assert.Equal(2, ov.ExcludedQsos);
        Assert.Equal(1440, ov.Score.Qsos);
        Assert.True(ov.Score.Score < full.Score);
        Assert.Contains("Classic (prime 24 h di attività)", ov.Text());
        // il calcolo dell'overlay non tocca il log né il calcolo incrementale del motore
        Assert.All(log, q => Assert.Equal(1, q.Points));
        Assert.NotNull(e.ScoreAppended(log));
    }

    [Fact] public void Classic_entro_il_limite_conta_tutto()
    {
        var e = E("CQWWSSB");
        var log = ClassicLog().Take(600).ToList();
        var ov = OverlayScore.Compute(e, log, "SINGLE-OP ALL LOW CLASSIC")!;
        Assert.Null(ov.CutoffUtc);
        Assert.Equal(e.Score(log).Score, ov.Score.Score);
        Assert.Contains("entro il limite", ov.Text());
    }

    [Fact] public void Classic_nella_verifica_del_regolamento()
    {
        var e = E();
        var msgs = RulesChecker.Check(e, ClassicLog(), "SINGLE-OP NON-ASSISTED ALL HIGH CLASSIC");
        Assert.Contains(msgs, m => m.StartsWith("Classic (prime 24 h") && m.Contains("2 QSO dopo le 07:59 UTC"));
    }

    // ------------------------------------------------------------------ zona inviata in CW: «5NN 15»
    [Fact] public void Cw_rst_tagliato_zona_in_cifre()
    {
        var e = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "IK8ABC", CqZone = 15 }, Cty);
        Assert.Equal("5NN 15", e.SentExchangeCw(1));
        Assert.Equal("5NN 15", e.SentExchangeCw(15, "TN"));
        var z10 = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "UA0ABC", CqZone = 10 }, Cty);
        Assert.Equal("5NN 10", z10.SentExchangeCw(10, "T"));    // il progressivo 10 non deve tagliare la zona 10
        var z9 = new ScoringEngine(Def("CQWWCW"), new StationInfo { Call = "PY1ABC", CqZone = 9 }, Cty);
        Assert.Equal("5NN 09", z9.SentExchangeCw(9, "TN", leadingZeros: false));
        Assert.Equal("599 15", e.SentExchange(1, Mode.CW));      // nel log e nel Cabrillo in cifre
    }

    [Fact] public void Cw_progressivo_tagliato_solo_nel_progressivo()
    {
        var e = new ScoringEngine(Def("CQWPXCW"), new StationInfo { Call = "IK8ABC" }, Cty);
        Assert.Equal("5NN 009", e.SentExchangeCw(9));
        Assert.Equal("5NN TTN", e.SentExchangeCw(9, "TN"));
        Assert.Equal("5NN 1T9", e.SentExchangeCw(109, "T"));
        Assert.Equal("5NN N", e.SentExchangeCw(9, "TN", leadingZeros: false));
    }

    // ------------------------------------------------------------------ QSO da rivedere prima dell'invio
    [Fact] public void Qso_a_rischio_con_master_scp()
    {
        var e = E();
        var scp = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "K1AR", "DL1ABC", "I2ABC", "K3ABC" };
        var log = new List<Qso>
        {
            Q("K1AR", "20", "599", "5"),
            Q("DL1XYZ", "20", "599", "14"),          // unico, non in SCP
            Q("DL2ABC", "20", "599", "14"), Q("DL2ABC", "40", "599", "14"),   // non in SCP, due volte
            Q("I2ABC", "20", "599", "14"),           // zona sbagliata: l'Italia è tutta in zona 15
            Q("K3ABC", "20", "599", "4"),            // USA: più zone, nessuna call history → nessun avviso
            Q("DL1ABC/MM", "20", "599", "33"),       // /MM: zona del mare, nessun avviso; il nominativo di casa è in SCP
            Q("K1AR", "20", "599", "5"),             // doppio: non si guarda
        };
        e.Score(log);
        var r = RiskyQsos.Find(e, log, scp.Contains, c => c == "K3ABC" ? new Dictionary<string, string> { ["CQZone"] = "5" } : null);
        Assert.Equal(new[] { "DL1XYZ", "DL2ABC", "DL2ABC", "I2ABC", "K3ABC" }, r.Select(x => x.Q.Call));
        Assert.Equal("unico, non in MASTER.SCP", r[0].ReasonText);
        Assert.Equal("non in MASTER.SCP (lavorato 2 volte)", r[1].ReasonText);
        Assert.Equal("zona CQ 14, attesa 15 (cty.dat)", r[3].ReasonText);
        Assert.Equal("zona CQ 4, attesa 5 (call history)", r[4].ReasonText);
    }

    [Fact] public void Qso_a_rischio_senza_master_scp()
    {
        var e = E();
        var log = new List<Qso> { Q("K1AR", "20", "599", "5"), Q("K1AR", "40", "599", "5"), Q("DL1XYZ", "20", "599", "14") };
        e.Score(log);
        var r = RiskyQsos.Find(e, log, null);
        Assert.Single(r);
        Assert.Equal("DL1XYZ", r[0].Q.Call);
        Assert.Equal("unico (MASTER.SCP non caricato)", r[0].ReasonText);
    }
}
