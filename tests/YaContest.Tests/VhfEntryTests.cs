using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

/// <summary>Inserimento in VHF: QSO da finire, locatori mai sentiti o a metà, rapporti veri, modi e bande non ammessi, fine della gara.</summary>
public class VhfEntryTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root, "data", "contests", id + ".json")));
    static StationInfo Me => new() { Call = "IC8TST", Locator = "JN70CN", PowerW = 100 };
    static ScoringEngine Engine(string id) => new(Def(id), Me, Cty);
    static readonly DateTime Sept = new(2026, 9, 5, 15, 0, 0, DateTimeKind.Utc);
    static Qso Q(string call, string band, string loc, int min = 0, Mode mode = Mode.SSB, string nr = "001") =>
        new() { Id = min + 1, Call = call, Band = band, Mode = mode, RcvdExch = new[] { mode is Mode.CW ? "599" : "59", nr, loc }, RcvdRst = mode is Mode.CW ? "599" : "59", SentRst = mode is Mode.CW ? "599" : "59", TimeUtc = Sept.AddMinutes(min) };

    static void InTemp(Action<string> body)
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-vhfentry-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try { body(dir); } finally { try { Directory.Delete(dir, true); } catch { } }
    }

    // ------------------------------------------------------------------ I1: QSO da finire
    [Theory]
    [InlineData(144300, true, false, true, true)]     // RUN, già risposto
    [InlineData(144300, true, true, false, true)]     // RUN, qualcosa copiato
    [InlineData(144300, true, false, false, false)]   // RUN, solo il nominativo: resta l'attesa di sempre
    [InlineData(144300, false, false, false, true)]   // S&P
    [InlineData(50000, false, false, false, true)]
    [InlineData(28300, true, true, true, false)]      // in HF non cambia niente
    public void AltA_QuandoVaFraIQsoDaFinire(double khz, bool run, bool typed, bool answered, bool todo) => Assert.Equal(todo, UnfinishedQsos.Instead(khz, run, typed, answered));

    [Fact]
    public void DaFinire_RestaNelLogAnchePeriavviato_SenzaToccareQsoENumeri() => InTemp(dir =>
    {
        var file = Path.Combine(dir, "a.yalog");
        var s = new ContestSession(Def("IARUR1VHF"), Me, Cty, file);
        var q = Q("DL1ABC", "2", "JN48AA"); q.SentNr = s.NextSerial("2"); s.Add(q);
        var u = new UnfinishedQso { TimeUtc = Sept, Call = "OK1XYZ", FreqKHz = 144287.5, Band = "2", Mode = Mode.SSB, SentRst = "52", Azimuth = 15, Note = "debole" };
        u.Got["rst"] = "59"; u.Got["nr"] = "017"; u.Got["loc"] = "JO70AA"; u.Proposed.Add("loc");
        s.SaveUnfinished(UnfinishedQsos.Add(s.Unfinished, u));
        Assert.Equal(2, s.NextSerial("2"));   // il numero non è consumato
        Assert.Equal("OK1XYZ 2 m 017", u.Text);

        var back = new ContestSession(Def("IARUR1VHF"), Me, Cty, file);
        Assert.Single(back.Log); Assert.Equal(2, back.NextSerial("2"));
        var b = Assert.Single(back.Unfinished);
        Assert.Equal(("OK1XYZ", 144287.5, Mode.SSB, "52", (int?)15, "debole"), (b.Call, b.FreqKHz, b.Mode, b.SentRst, b.Azimuth, b.Note));
        Assert.Equal("JO70AA", b.Got["loc"]); Assert.Equal(new[] { "loc" }, b.Proposed);

        back.SaveUnfinished(UnfinishedQsos.Remove(back.Unfinished, "ok1xyz", "2"));
        Assert.Empty(new ContestSession(Def("IARUR1VHF"), Me, Cty, file).Unfinished);
    });

    [Fact]
    public void DaFinire_StessaStazioneStessaBanda_UnaVoceSola()
    {
        UnfinishedQso U(string call, string band) => new() { Call = call, Band = band };
        var l = UnfinishedQsos.Add(UnfinishedQsos.Add(UnfinishedQsos.Add(new List<UnfinishedQso>(), U("DL1ABC", "2")), U("DL1ABC", "70cm")), U("DL1ABC", "2"));
        Assert.Equal(new[] { "2", "70cm" }, l.Select(x => x.Band));
        for (int i = 0; i < 80; i++) l = UnfinishedQsos.Add(l, U($"DL{i % 10}A{(char)('A' + i / 10)}", "2"));
        Assert.Equal(UnfinishedQsos.Max, l.Count);
    }

    // ------------------------------------------------------------------ I2: locatore non confermato
    [Fact]
    public void LocatoreProposto_SegnatoFinoAllaConferma()
    {
        var log = new List<Qso> { Q("OK1XYZ", "2", "JO70AA") };
        Assert.True(LocatorConfirm.Unconfirmed(true, "DL1ABC", "JN48AA", log));
        Assert.False(LocatorConfirm.Unconfirmed(false, "DL1ABC", "JN48AA", log));       // scritto o confermato
        Assert.False(LocatorConfirm.Unconfirmed(true, "OK1XYZ", "JO70AA", log));        // l'ha già dato su un'altra banda
        log[0].LocUnconfirmed = true;
        Assert.True(LocatorConfirm.Unconfirmed(true, "OK1XYZ", "JO70AA", log));         // ma nemmeno quello era sentito
    }

    [Fact]
    public void LocatoreNonConfermato_NelLogEDaRivedere_MaiNeiFile() => InTemp(dir =>
    {
        var file = Path.Combine(dir, "a.yalog");
        var s = new ContestSession(Def("IARUR1VHF"), Me, Cty, file);
        var q = Q("DL1ABC", "2", "JN48AA"); q.LocUnconfirmed = true; s.Add(q);
        var clean = Q("DL1ABC", "2", "JN48AA"); clean.Points = q.Points; clean.DistanceKm = q.DistanceKm;
        var b = new ContestSession(Def("IARUR1VHF"), Me, Cty, file).Log.Single();
        Assert.True(b.LocUnconfirmed); Assert.True(b.Points > 0);
        Assert.Contains(RiskyQsos.LocReason, RiskyQsos.Find(s.Engine, s.Log, null).Single().Reasons);
        foreach (var write in new Func<IEnumerable<Qso>, string>[]
        {
            l => EdiWriter.Write(Me, new EdiOptions { TName = "x" }, "2", l), l => CabrilloWriter.Write(Me, new CabrilloOptions(), l), l => AdifWriter.Write(Me, new AdifOptions(), l),
        })
        {
            var t = write(new[] { b });
            Assert.DoesNotContain("confermat", t, StringComparison.OrdinalIgnoreCase); Assert.DoesNotContain("LocUnconfirmed", t, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("DL1ABC", t);
        }
    });

    // ------------------------------------------------------------------ I3, X4.5: rapporti
    [Theory]
    [InlineData("59", Mode.SSB, true)] [InlineData("52", Mode.SSB, true)] [InlineData("41", Mode.FM, true)] [InlineData("599", Mode.CW, true)] [InlineData("5NN", Mode.CW, true)]
    [InlineData("59s", Mode.SSB, true)] [InlineData("59S", Mode.FM, true)] [InlineData("58a", Mode.SSB, true)] [InlineData("55A", Mode.CW, true)] [InlineData("59m", Mode.SSB, true)] [InlineData("599a", Mode.CW, true)]
    [InlineData("-12", Mode.FT8, true)] [InlineData("R-07", Mode.FT8, true)] [InlineData("", Mode.SSB, true)]
    [InlineData("5", Mode.SSB, false)] [InlineData("99", Mode.SSB, false)] [InlineData("013", Mode.SSB, false)] [InlineData("95", Mode.CW, false)] [InlineData("50", Mode.SSB, false)] [InlineData("59x", Mode.SSB, false)] [InlineData("s", Mode.SSB, false)]
    public void Rapporti(string rst, Mode m, bool ok) => Assert.Equal(ok, RstCheck.Warning(rst, m) == null);

    [Fact]
    public void RapportoImpossibile_AncheFraIQsoDaRivedere()
    {
        var e = Engine("IARUR1VHF");
        var q = Q("DL1ABC", "2", "JN48AA"); q.RcvdRst = q.RcvdExch[0] = "99"; q.SentRst = "5";
        e.Score(new[] { q });
        var r = RiskyQsos.Find(e, new[] { q }, null).Single().ReasonText;
        Assert.Contains("rapporto ricevuto «99» impossibile", r); Assert.Contains("rapporto inviato «5» impossibile", r);
        Assert.True(q.Points > 0);
    }

    // ------------------------------------------------------------------ X4.3: nominativo sentito a metà
    [Theory]
    [InlineData("IK8?", true)] [InlineData("IK8", true)] [InlineData("DL?ABC", true)]
    [InlineData("IK8ABC", false)] [InlineData("IK8ABC/P", false)] [InlineData("IS0/DL1ABC", false)] [InlineData("TM5A", false)] [InlineData("II8R", false)] [InlineData("9A1A", false)]
    public void NominativoAMeta(string call, bool broken) => Assert.Equal(broken, EntryLine.BrokenCall(call) != null);

    // ------------------------------------------------------------------ P1, X5.2, X6.8: modi e bande
    [Theory]
    [InlineData("IARUR1VHF", "6", Mode.FM, true)] [InlineData("IARUR1VHF", "4", Mode.FM, true)] [InlineData("IARUR1VHF", "2", Mode.FM, false)] [InlineData("IARUR1VHF", "3cm", Mode.FM, false)] [InlineData("IARUR1VHF", "6mm", Mode.FM, false)]
    [InlineData("IARUR1VHF", "6", Mode.SSB, false)] [InlineData("IARUR1VHF", "2", Mode.AM, true)]
    [InlineData("IARUR170", "4", Mode.FM, true)] [InlineData("IARUR170", "4", Mode.CW, false)]
    [InlineData("ZRSUKV", "2", Mode.FM, true)] [InlineData("ZRSUKV", "70cm", Mode.FM, true)] [InlineData("ZRSUKV", "23cm", Mode.FM, false)] [InlineData("ZRSUKV", "3cm", Mode.FM, false)]
    [InlineData("ZRSOKT", "3cm", Mode.FM, false)]
    [InlineData("SPSUBREG", "6", Mode.FM, true)] [InlineData("SPSUBREG", "3cm", Mode.FM, false)]
    [InlineData("LZ6M", "6", Mode.FM, true)] [InlineData("MIE33", "20", Mode.FM, true)] [InlineData("MIE33", "10", Mode.FM, false)]
    [InlineData("NAC", "3cm", Mode.FM, false)] [InlineData("IAC", "3cm", Mode.FM, true)] [InlineData("ALPEADRIA", "3cm", Mode.FM, false)]
    public void ModoAmmessoBandaPerBanda(string id, string band, Mode m, bool warned) => Assert.Equal(warned, Engine(id).NotAllowed(band, m, Sept) != null);

    [Fact]
    public void FmDovunqueDa10GHz_AvvisoSoloDoveLaDefinizioneLaVieta()
    {
        foreach (var f in Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json"))
        {
            var d = ContestDefinition.FromJson(File.ReadAllText(f));
            if (!d.Bands.Contains("3cm") || !d.Modes.Any(m => m is "SSB" or "FM")) continue;
            var w = new ScoringEngine(d, Me, Cty).NotAllowed("3cm", Mode.FM, Sept);
            if (w != null) Assert.Contains(d.Rules!.Forbidden, r => r.Reason == w && r.When?.Mode?.Contains("FM") == true);   // mai un avviso inventato
        }
    }

    [Fact]
    public void BandaNonPrevista_Avviso_PuntiComeOggi()
    {
        var e = Engine("SEZVUSHF");
        var band = new[] { "10", "6", "20" }.First(b => !e.Def.Bands.Contains(b));
        Assert.Contains("non è fra le bande di questo contest", e.BandWarning(band));
        Assert.Null(e.BandWarning(e.Def.Bands[0]));
        var q = Q("IK2ABC", band, "JN45AA"); e.Score(new[] { q });
        Assert.True(q.Points > 0);
        Assert.Contains("non è fra le bande", RiskyQsos.Find(e, new[] { q }, null).Single().ReasonText);
        Assert.Contains(RulesChecker.Check(e, new List<Qso> { q }, ""), m => m.Contains("non è fra le bande"));
        Assert.Contains(e.Evaluate(Q("IK2XYZ", band, "JN45AA", 1), new[] { q }).RuleWarnings, w => w.Contains("non è fra le bande"));
        Assert.Null(Engine("DX").BandWarning("60"));
    }

    [Fact]
    public void FmAMenoDelPrevisto_IlPunteggioNonCambia()
    {
        foreach (var id in new[] { "IARUR1VHF", "ZRSUKV" })
        {
            var band = id == "ZRSUKV" ? "2" : "6";
            var a = Q("DL1ABC", band, "JN48AA"); var b = Q("DL1ABC", band, "JN48AA", mode: Mode.FM);
            Engine(id).Score(new[] { a }); Engine(id).Score(new[] { b });
            Assert.Equal(a.Points, b.Points); Assert.True(b.Points > 0);
        }
    }

    [Fact]
    public void Regione1_BandeMillimetriche()
    {
        var e = Engine("IARUR1VHF");
        int P(string band) { var q = Q("IK8XYZ", band, "JN71AA"); Engine("IARUR1VHF").Score(new[] { q }); return q.Points; }
        int km = P("2");
        Assert.Equal(new[] { km, km * 2, km * 3, km * 4, km * 8, km * 10 }, new[] { "1.2cm", "6mm", "4mm", "2.5mm", "2mm", "1.2mm" }.Select(P).ToArray());
        Assert.Null(e.BandWarning("6mm"));
    }

    // ------------------------------------------------------------------ X6.7, I5: locatore di 4 caratteri
    [Theory]
    [InlineData("IARUR1VHF", "6", "W1AW", true)] [InlineData("IARUR1VHF", "6", "DL1ABC", false)] [InlineData("IARUR1VHF", "4", "W1AW", false)] [InlineData("IARUR1VHF", "2", "W1AW", false)] [InlineData("IARUR170", "4", "W1AW", false)]
    [InlineData("NAC", "6", "DL1ABC", true)] [InlineData("NAC", "4", "DL1ABC", true)] [InlineData("NAC", "2", "DL1ABC", false)] [InlineData("UKSMGSUMMER", "6", "DL1ABC", true)] [InlineData("ZRS50", "6", "W1AW", false)]
    public void Locatore4_Dove(string id, string band, string call, bool ok)
    {
        var e = Engine(id);
        Assert.Equal(ok, e.AllowsLocator4(band, call));
        var q = Q(call, band, call == "W1AW" ? "FN31" : "JN48");
        q.RcvdExch = e.FieldsFor(call, Array.Empty<string>()).Select(f => f.Kind switch { "rst" => "59", "serial" => "001", "locator" or "locator4" => call == "W1AW" ? "FN31" : "JN48", _ => "" }).ToArray();
        e.Score(new[] { q });
        Assert.Equal(ok, q.Points > 0);
        Assert.Equal(!ok, IncompleteQso.Missing(e, q).Count > 0);
    }

    [Fact]
    public void SoloIlQuadrato_ZeroPunti_ENonRendeDoppioQuelloBuono()
    {
        var e = Engine("IARUR1VHF");
        var half = Q("DL1ABC", "2", "JN48"); var good = Q("DL1ABC", "2", "JN48AA", 30);
        var r = e.Score(new[] { half, good });
        Assert.Equal((0, false), (half.Points, half.IsDupe)); Assert.Equal(0, half.DistanceKm);
        Assert.False(good.IsDupe); Assert.True(good.Points > 500); Assert.Equal(good.Points, r.Points);
        Assert.False(e.Evaluate(Q("DL1ABC", "2", "JN48AA", 20), new[] { half }).IsDupe);
        Assert.Equal(0, e.Evaluate(Q("OK1XYZ", "2", "JO70", 21), new[] { half }).Points);
        Assert.Contains("da completare, 0 punti", RiskyQsos.Find(e, new[] { half, good }, null).Single().ReasonText);

        // completandolo riprende i punti, e allora è il secondo a essere doppio
        half.RcvdExch[2] = "JN48AA"; e.Score(new[] { half, good });
        Assert.True(half.Points > 500); Assert.True(good.IsDupe);

        // anche senza il locatore del tutto (X4.1)
        var none = Q("F1ABC", "2", ""); var ok = Q("F1ABC", "2", "JN18AA", 5);
        Engine("IARUR1VHF").Score(new[] { none, ok });
        Assert.Equal(0, none.Points); Assert.True(ok.Points > 0); Assert.False(ok.IsDupe);
    }

    [Fact]
    public void Incompleto_NienteMoltiplicatori_ComeLIncrementale()
    {
        var def = Directory.GetFiles(Path.Combine(Root, "data", "contests"), "*.json").Select(f => ContestDefinition.FromJson(File.ReadAllText(f)))
            .First(d => d.Distance != null && d.Mults.Any(m => m.Source == "locator4") && new ScoringEngine(d, Me, Cty).FieldsFor("DL1ABC", Array.Empty<string>()).Any(f => f.Kind == "locator") && d.Bands.Contains("2"));
        var e = new ScoringEngine(def, Me, Cty);
        string[] X(string loc) => e.FieldsFor("DL1ABC", Array.Empty<string>()).Select(f => f.Kind switch { "rst" => "59", "serial" => "001", "locator" => loc, _ => "" }).ToArray();
        var half = Q("DL1ABC", "2", ""); half.RcvdExch = X("JN48"); var good = Q("DL1ABC", "2", "", 5); good.RcvdExch = X("JN48AA");
        e.Score(new[] { half, good });
        Assert.Empty(half.NewMults); Assert.NotEmpty(good.NewMults);
    }

    [Fact]
    public void LocatoreIntero_VinceSulSoloQuadrato()
    {
        var db = new LocatorDatabase();
        db.LoadCall3("IK4ABC,JN54,,,\nIK4XYZ,JN54,,,\n"); db.LoadVhfCsv("\"IK4ABC\";\"JN54AA\"\n\"IK4XYZ\";\"JN63AA\"\n");
        Assert.Equal("JN54AA", db.Lookup("IK4ABC").Best);
        Assert.Equal("JN54", db.Lookup("IK4XYZ").Best);     // un altro quadrato non è «quello intero»
        var t = LocatorDatabase.ConflictText(db.Lookup("IK4XYZ"));
        Assert.Contains("JN54 (", t); Assert.Contains("JN63AA (vhf.csv)", t); Assert.DoesNotContain("{", t);
        Assert.Equal("JN54AA", LocatorConfirm.Fuller("JN54", "JN54AA")); Assert.Equal("JN54", LocatorConfirm.Fuller("JN54", "JN63AA")); Assert.Equal("JN54BB", LocatorConfirm.Fuller("JN54BB", "JN54AA"));
    }

    // ------------------------------------------------------------------ X6.5: Contest MQC
    [Fact]
    public void Mqc_QrpNelloScambioEKmDoppiUnaVoltaSola()
    {
        (string Sent, int Points) Go(double w, string cls)
        {
            var e = new ScoringEngine(Def("MQC144"), new StationInfo { Call = "IC8TST", Locator = "JN70CN", PowerW = w }, Cty);
            var q = Q("IK2ABC", "2", "");
            q.RcvdExch = e.FieldsFor("IK2ABC", Array.Empty<string>()).Select(f => f.Kind switch { "rst" => "59", "serial" => "001", "locator" => "JN45AA", _ => cls }).ToArray();
            e.Score(new[] { q });
            return (e.SentExchange(7, Mode.SSB), q.Points);
        }
        var qro = Go(100, "QRO"); var me = Go(5, "QRO"); var him = Go(100, "QRP"); var both = Go(5, "QRP");
        Assert.Contains("QRO", qro.Sent); Assert.Contains("QRP", me.Sent); Assert.DoesNotContain("QRO", me.Sent);
        Assert.True(qro.Points > 0);
        Assert.Equal(new[] { qro.Points * 2, qro.Points * 2, qro.Points * 2 }, new[] { me.Points, him.Points, both.Points });
    }

    // ------------------------------------------------------------------ I7: ESM chiede il pezzo che manca
    [Fact]
    public void Esm_ChiedeIlPezzoCheManca()
    {
        EsmStep Go(string missing, string answered = "DL1ABC", bool inEx = true, bool run = true) => EsmFlow.Next(new EsmState(run, "DL1ABC", false, false, true, answered, inEx, false, Missing: missing));
        Assert.Equal(new[] { EsmFlow.LocKey }, Go("loc").Keys); Assert.Equal(new[] { 9 }, Go("nr").Keys); Assert.Equal(new[] { 8 }, Go("").Keys);
        Assert.False(Go("loc").Log);
        Assert.Equal(new[] { 5, 2 }, Go("loc", answered: "", inEx: false).Keys);   // prima gli si risponde
    }

    /// <summary>F9 cambiato («73 TU») o vuoto: al posto del numero si manda AGN, mai quello che c'è su F9. In fonia si chiede a voce.</summary>
    [Fact]
    public void Esm_SenzaTastoNr_MandaAgn()
    {
        string? Keys(int k) => k switch { 8 => "AGN", 9 => "73 TU", _ => "" };
        int[] Go(int nrKey) => EsmFlow.Next(new EsmState(true, "DL1ABC", false, false, true, "DL1ABC", true, Missing: "nr", NrKey: nrKey)).Keys;
        Assert.Equal(new[] { 8 }, Go(EsmFlow.NrKeyOf(Keys, phone: false)));
        Assert.Equal(new[] { EsmFlow.ByVoice }, Go(EsmFlow.NrKeyOf(Keys, phone: true)));
        Assert.Equal(new[] { 11 }, Go(EsmFlow.NrKeyOf(k => k == 11 ? "nr?" : Keys(k), phone: false)));
    }

    // ------------------------------------------------------------------ da finire: pezzi a metà, nominativo corretto, annulla
    [Fact]
    public void DaFinire_ConservaIPezziNonRiconosciuti()
    {
        var u = new UnfinishedQso { Call = "DL1ABC", Band = "2", Rest = "JN5", Note = "debole", Got = { ["rst"] = "59", ["nr"] = "017" } };
        Assert.Equal("DL1ABC 2 m 017 JN5", u.Text);
        Assert.Equal(("JN5", "debole"), u.RestInFields(locEmpty: true));
        Assert.Equal(("", "debole JN5"), u.RestInFields(locEmpty: false));
        u.Rest = "XYZ JN54A"; u.Note = "";
        Assert.Equal(("JN54A", "XYZ"), u.RestInFields(locEmpty: true));
        u.Rest = "";
        Assert.Equal(("", ""), u.RestInFields(locEmpty: true)); Assert.Equal("DL1ABC 2 m 017", u.Text);
        u.Rest = "JN5";
        Assert.Equal("JN5", System.Text.Json.JsonSerializer.Deserialize<UnfinishedQso>(System.Text.Json.JsonSerializer.Serialize(u))!.Rest);
    }

    [Fact]
    public void DaFinire_RegistratoColNominativoCorretto_EAnnullato()
    {
        UnfinishedQso U(string call, string band) => new() { Call = call, Band = band };
        var a = U("DL1AB", "2"); var near = U("DL1AC", "2"); var other = U("DL1AB", "70cm");
        var l = new List<UnfinishedQso> { a, near, other };
        Assert.Empty(UnfinishedQsos.Done(l, "DL1ABC", "2", null));              // non ripreso dall'elenco: non si indovina
        Assert.Same(a, Assert.Single(UnfinishedQsos.Done(l, "DL1ABC", "2", a)));
        Assert.Empty(UnfinishedQsos.Done(l, "DL1ABC", "70cm", a));              // un'altra banda
        Assert.Empty(UnfinishedQsos.Done(l, "OK2XYZ", "2", a));                 // un'altra stazione
        Assert.Same(near, Assert.Single(UnfinishedQsos.Done(l, "dl1ac", "2", null)));

        var left = l.Except(new[] { a }).ToList();
        Assert.Equal(new[] { a, near, other }, UnfinishedQsos.Back(left, new[] { a }));
        var again = U("DL1AB", "2");
        Assert.Equal(new[] { again }, UnfinishedQsos.Back(new[] { again }, new[] { a }));   // rifatto intanto: vale il nuovo
    }

    [Theory]
    [InlineData("017", "", "loc")] [InlineData("", "JN48AA", "nr")] [InlineData("", "", "")] [InlineData("017", "JN48AA", "")] [InlineData("017", "JN48", "loc")] [InlineData("017", "JN4", "loc")]
    public void PezzoCheManca(string nr, string loc, string piece) => Assert.Equal(piece, IncompleteQso.Piece(Engine("IARUR1VHF"), "DL1ABC", new[] { "59", nr, loc }, "2"));

    [Fact]
    public void PezzoCheManca_SoloNeiContestColLocatore() => Assert.Equal("", IncompleteQso.Piece(Engine("CQWPXCW"), "DL1ABC", new[] { "599", "" }, "20"));

    // ------------------------------------------------------------------ X5.1: WSJT-X aperto mentre si lavora in altri modi
    [Fact]
    public void WsjtX_NonCambiaIlModoDellaRadio()
    {
        var iaru = new[] { "CW", "SSB", "FM" }; var ft = new[] { "FT8", "FT4" };
        foreach (var rig in new[] { Mode.CW, Mode.FM, Mode.AM, Mode.SSB }) Assert.Null(WsjtxModes.Follow(Mode.FT8, rig, iaru));
        Assert.Equal(Mode.FT8, WsjtxModes.Follow(Mode.FT8, Mode.SSB, ft));      // radio in USB normale, contest solo digitale
        Assert.Equal(Mode.FT8, WsjtxModes.Follow(Mode.FT8, Mode.RTTY, iaru));   // radio in DATA
        Assert.Equal(Mode.FT4, WsjtxModes.Follow(Mode.FT4, null, iaru));        // senza CAT si segue WSJT-X, come prima
    }
}
