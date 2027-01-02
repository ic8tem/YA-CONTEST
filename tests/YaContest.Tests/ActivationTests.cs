// YA-CONTEST — GPL-3.0-or-later
// Log «Attivazione»: forma delle referenze, conti di ogni programma, mezzanotte UTC, doppi cambiando parco e file per i siti.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using YaContest.Tests.Sim;
using Xunit;

namespace YaContest.Tests;

public sealed class ActivationTests : IDisposable
{
    readonly string _dir = Directory.CreateTempSubdirectory("ya-attivazione").FullName;
    public void Dispose() { try { Directory.Delete(_dir, true); } catch (IOException) { } }

    static readonly DateTime Day = new(2027, 1, 2, 10, 0, 0, DateTimeKind.Utc);
    static readonly StationInfo Me = new() { Call = "IC8XYZ/P", Locator = "JN70CN" };
    static ContestDefinition Def => SimWorld.Instance.Defs.First(d => d.File == Activation.ContestId).Def;

    static Qso Q(string call, string band = "20", Mode mode = Mode.CW, int min = 0, string their = "", string? my = null) => new()
    {
        Call = call, Band = band, FreqKHz = Band.FromName(band)!.LowKHz + 20, Mode = mode, TimeUtc = Day.AddMinutes(min), SentRst = "599", SentExch = "599", RcvdRst = "599",
        RcvdExch = their.Length > 0 ? new[] { "599", their } : new[] { "599" }, MyRefs = my,
    };
    static List<Qso> Many(int n, int from = 0, string band = "20") => Enumerable.Range(0, n).Select(i => Q($"DL{1 + i % 9}A{(char)('A' + i / 26)}{(char)('A' + i % 26)}", band, min: from + i)).ToList();
    static ActivationProgress P(IReadOnlyCollection<Qso> log, string own, DateTime? now = null) => Assert.Single(Activation.Progress(log, own, now ?? Day));
    static List<ActivationFile> Files(IEnumerable<Qso> log, string own) => ActivationFiles.Build(log, Me, own, "1.0").Files;

    /// <summary>Cambiata solo la mia referenza: è una correzione (va in rete e ferma chi salva sopra), e il conto dei doppi si rifà.</summary>
    [Fact]
    public void Cambiare_la_mia_referenza_e_una_correzione()
    {
        var a = Q("DL1ABC", my: "IT-1234"); var b = Q("DL1ABC", min: 30, my: "IT-1234");
        Assert.True(QsoEdit.Same(a, Q("DL1ABC", my: "IT-1234"))); Assert.False(QsoEdit.Same(a, Q("DL1ABC", my: "IT-5678")));
        var e = new ScoringEngine(Def, Me, null); var log = new List<Qso> { a, b };
        Assert.Equal(1, e.Score(log).Dupes);
        b.MyRefs = "IT-5678";
        Assert.Equal(0, e.Score(log).Dupes);
    }

    // ------------------------------------------------------------------ forma
    [Theory]
    [InlineData("it-1234", RefProgram.Pota, "IT-1234")]
    [InlineData("IT1234", RefProgram.Pota, "IT-1234")]
    [InlineData("US-12345", RefProgram.Pota, "US-12345")]
    [InlineData("IT12345", RefProgram.Pota, "IT-12345")]
    [InlineData("US-4567@US-CA", RefProgram.Pota, "US-4567@US-CA")]
    [InlineData("I/LO-001", RefProgram.Sota, "I/LO-001")]
    [InlineData("i/lo001", RefProgram.Sota, "I/LO-001")]
    [InlineData("W2/WE-003", RefProgram.Sota, "W2/WE-003")]
    [InlineData("IFF-0001", RefProgram.Wwff, "IFF-0001")]
    [InlineData("DLFF0123", RefProgram.Wwff, "DLFF-0123")]
    [InlineData("DCI-CN001", RefProgram.Dci, "DCI-CN001")]
    [InlineData("dci-cn-001", RefProgram.Dci, "DCI-CN001")]
    [InlineData("I-00001", RefProgram.Wca, "I-00001")]
    [InlineData("EU-031", RefProgram.Unknown, "EU-031")]
    [InlineData("IT-12", RefProgram.Unknown, "IT-12")]
    public void Il_programma_si_capisce_dalla_forma(string text, RefProgram p, string code) => Assert.Equal(new ActivationRef(p, code), Activation.One(text));

    [Fact]
    public void Piu_referenze_insieme_e_avvisi_che_non_bloccano()
    {
        Assert.Equal("IT-1234, IFF-0001, DCI-CN001", Activation.Clean(" it1234+iff-0001 ; DCI-CN001, IT-1234"));
        Assert.Empty(Activation.Warnings("IT-1234, I/LO-001"));
        Assert.Empty(Activation.Warnings(""));
        Assert.Contains("«IT-12»", Assert.Single(Activation.Warnings("IT-12")));
        Assert.Contains(Activation.Warnings("DCI-CN001, DCI-CN002, I-00001", mine: true), w => w.Contains("una sola"));
        Assert.Contains(Activation.Warnings("DCI-CN001", mine: true), w => w.Contains("WCA"));
        Assert.Empty(Activation.Warnings("DCI-CN001"));   // quella del corrispondente
    }

    [Fact]
    public void Gli_elenchi_si_possono_caricare_dopo()
    {
        var l = new RefLists(); Assert.Empty(Activation.Warnings("IT-9999", lists: l));
        l.Load(RefProgram.Pota, new[] { ("IT-1234", "Parco di prova") });
        Assert.Contains("non è nell'elenco POTA", Assert.Single(Activation.Warnings("IT-9999", lists: l)));
        Assert.Empty(Activation.Warnings("IT-1234, IFF-0001", lists: l));   // il WWFF non ha un elenco: solo la forma
        Assert.Equal("da parco a parco: POTA IT-1234 (Parco di prova)", Activation.Describe("IT1234", "IT-0001", l));
    }

    [Theory]
    [InlineData("I/LO-001", "I/LO-002", "da cima a cima: SOTA I/LO-001")]
    [InlineData("DCI-CN001", "DCI-NA001", "da castello a castello: DCI-CN001")]
    [InlineData("IT-1234", "I/LO-002", "referenza: POTA IT-1234")]
    [InlineData("BOH", "I/LO-002", null)]
    public void Referenza_del_corrispondente(string theirs, string mine, string? text) => Assert.Equal(text, Activation.Describe(theirs, mine));

    // ------------------------------------------------------------------ quanti ne mancano
    [Fact]
    public void Pota_dieci_QSO_nello_stesso_giorno_UTC()
    {
        var log = Many(7); log.Add(Q(log[0].Call)); log.Add(Q("F5XYZ", min: 20)); log[^1].XQso = true;   // un doppio e un annullato
        log.Add(Q("F5ABC")); log[^1].PropMode = "RPT";
        var p = P(log, "IT-1234"); Assert.Equal((7, 3), (p.Count, p.Missing)); Assert.Equal("POTA IT-1234: 7 di 10 oggi (UTC), mancano 3", p.Text);
        log.AddRange(new[] { Q(log[0].Call, "40"), Q(log[0].Call, mode: Mode.SSB), Q(log[0].Call, their: "IT-0002") });   // altra banda, altro modo, altro parco
        p = P(log, "IT-1234"); Assert.Equal((10, 0), (p.Count, p.Missing)); Assert.Equal("POTA IT-1234: valida, 10 QSO oggi (UTC)", p.Text);
    }

    [Fact]
    public void Pota_a_mezzanotte_UTC_si_ricomincia()
    {
        var log = Many(6, from: 13 * 60 + 50).Concat(Many(3, from: 14 * 60)).ToList();   // 23:50-23:55 e dalle 00:00
        var p = P(log, "IT-1234", Day.Date.AddDays(1).AddMinutes(5));
        Assert.Equal(3, p.Count); Assert.Equal("POTA IT-1234: 3 di 10 oggi (UTC), mancano 7; ieri 6, non bastano", p.Text);
        Assert.Equal(new[] { "IC8XYZ-P@IT-1234-20270102.adi", "IC8XYZ-P@IT-1234-20270103.adi" }, Files(log, "IT-1234").Select(f => f.FileName));
    }

    [Fact]
    public void Sota_quattro_stazioni_diverse()
    {
        var log = new List<Qso> { Q("DL1ABC"), Q("DL1ABC", "40"), Q("DL1ABC/P", "15"), Q("F5ABC"), Q("F5DEF") };
        var p = P(log, "I/LO-001"); Assert.Equal((3, 1), (p.Count, p.Missing)); Assert.Contains("manca 1 per i punti", p.Text);
        log.Add(Q("EA1ABC")); Assert.Equal(0, P(log, "I/LO-001").Missing);
    }

    [Fact]
    public void Wwff_quarantaquattro_anche_in_piu_giorni()
    {
        var log = Many(20).Concat(Many(20, from: 24 * 60)).ToList();
        Assert.Equal((40, 4), (P(log, "IFF-0001").Count, P(log, "IFF-0001").Missing));   // un altro giorno conta di nuovo
    }

    [Fact]
    public void Dci_in_HF_e_in_VHF()
    {
        var log = Many(12).Concat(Many(12, from: 24 * 60)).ToList();   // gli stessi il giorno dopo sono doppi
        var p = P(log, "DCI-CN001"); Assert.Equal((12, 50), (p.Count, p.Needed)); Assert.Contains("nessun QSO in 40 m", p.Text); Assert.DoesNotContain("in 20 m", p.Text);
        p = P(Many(15, band: "2"), "DCI-CN001"); Assert.Equal((15, 15), (p.Count, p.Needed)); Assert.Contains("serve più di mezz'ora", p.Text);
    }

    [Fact]
    public void Due_referenze_due_conti_e_la_WCA_non_ne_ha()
    {
        var p = Activation.Progress(Many(5), "IT-1234, IFF-0001, I-00001, BOH", Day);
        Assert.Equal(new[] { (RefProgram.Pota, 5), (RefProgram.Wwff, 39) }, p.Select(x => (x.Ref.Program, x.Missing)));
    }

    // ------------------------------------------------------------------ doppi nel log
    [Fact]
    public void Doppio_per_banda_modo_giorno_e_parco()
    {
        var e = new ScoringEngine(Def, Me, SimWorld.Instance.Cty) { OwnRefs = "IT-1234" };
        var log = new List<Qso> { Q("DL1ABC", my: "IT-1234") }; e.Score(log);
        Assert.True(e.Evaluate(Q("DL1ABC", min: 5), log).IsDupe);
        Assert.False(e.Evaluate(Q("DL1ABC", "40"), log).IsDupe);
        Assert.False(e.Evaluate(Q("DL1ABC", mode: Mode.SSB), log).IsDupe);
        Assert.False(e.Evaluate(Q("DL1ABC", min: 14 * 60), log).IsDupe);   // dopo mezzanotte UTC
        e.OwnRefs = "IT-0002"; Assert.False(e.Evaluate(Q("DL1ABC", min: 5), log).IsDupe);   // un altro parco
        foreach (var m in Enum.GetValues<Mode>()) Assert.True(Def.AllowsMode(m), m.ToString());
        Assert.Equal(InterlockCategory.Unlimited, InterlockDefinition.For(Def, "SINGLE-OP ALL HIGH").Category);
    }

    [Fact]
    public void La_referenza_del_corrispondente_non_si_propone_la_volta_dopo()
    {
        var f = Def.Rcvd["*"]; Assert.True(f[Activation.TheirField] is { Kind: "ref", Optional: true });
        var known = new KnownExchange(new ScoringEngine(Def, Me, SimWorld.Instance.Cty), new[] { Q("DL1ABC", their: "DE-0001") });
        Assert.Null(known.FromLog("DL1ABC", f[Activation.TheirField]));
        Assert.Equal("", KnownExchange.Values("DL1ABC", f, x => known.FromLog("DL1ABC", x), new Dictionary<string, string> { ["Exch1"] = "NA" }, null)[Activation.TheirField]);
    }

    [Fact]
    public void Cambiando_parco_i_QSO_fatti_tengono_le_referenze_di_prima()
    {
        var file = Path.Combine(_dir, "ATTIVAZIONE_a.yalog");
        ContestSession.Create(file, Activation.ContestId, new ContestHeader { Call = Me.Call });
        var s = new ContestSession(Def, Me, null, file);
        s.Add(Q("DL1ABC")); Assert.Null(s.Log[0].MyRefs);   // referenze non ancora scritte: prenderà le prime
        s.SaveHeader(new ContestHeader { Call = Me.Call, MyRefs = "IT-1234" });
        s.Add(Q("F5ABC", min: 1)); Assert.Equal("IT-1234", s.Log[1].MyRefs);
        s.SaveHeader(new ContestHeader { Call = Me.Call, MyRefs = "IT-0002" });
        s.Add(Q("DL1ABC", min: 2)); Assert.False(s.Log[2].IsDupe);
        s = new ContestSession(Def, Me, null, file);   // riletto dal disco
        Assert.Equal(new[] { "IT-1234", "IT-1234", "IT-0002" }, s.Log.Select(q => q.MyRefs));
        Assert.Equal("IT-0002", s.Engine.OwnRefs);
        Assert.Equal(new[] { ("IT-1234", 2), ("IT-0002", 1) }, ActivationFiles.Build(s.Log, Me, s.Header!.MyRefs, "1.0").Files.Select(x => (x.Ref.Code, x.Qsos)));
    }

    /// <summary>Stessa stazione, banda e giorno in FT8, FT4, altro digitale e poi da un altro parco: quattro QSO buoni. L'ADIF li tiene, il Cabrillo no.</summary>
    [Fact]
    public void In_ADIF_restano_modo_preciso_e_referenze_e_il_Cabrillo_non_si_fa()
    {
        var log = new List<Qso> { Q("OK4AG", "6", Mode.FT8, 0, my: "IT-1234"), Q("OK4AG", "6", Mode.FT4, 1, my: "IT-1234"), Q("OK4AG", "6", Mode.DIGI, 2, my: "IT-1234"), Q("OK4AG", "6", Mode.DIGI, 3, my: "IT-5678") };
        int Dupes(List<Qso> l) => new ScoringEngine(Def, Me, null).Score(l).Dupes;
        Assert.Equal(0, Dupes(log));
        var back = AdifReader.Parse(AdifWriter.Write(Me, new AdifOptions(), log));
        Assert.Equal(log.Select(q => (q.Mode, q.MyRefs)), back.Select(q => (q.Mode, q.MyRefs))); Assert.Equal(0, Dupes(back));
        Assert.Equal(3, Dupes(CabrilloReader.Parse(CabrilloWriter.Write(Me, new CabrilloOptions(), log)).Qsos));   // perciò non si offre
        Assert.Contains("non si manda in Cabrillo", Activation.NoCabrillo(Def));
        Assert.All(SimWorld.Instance.Defs.Where(d => d.File != Activation.ContestId), d => Assert.Null(Activation.NoCabrillo(d.Def)));
    }

    // ------------------------------------------------------------------ file
    [Fact]
    public void Pota_un_file_per_parco_e_un_record_per_ogni_parco_del_corrispondente()
    {
        var log = new[] { Q("DL1ABC", their: "DE-0001, DE-0002, DLFF-0003"), Q("F5ABC", mode: Mode.SSB, min: 1), Q("F5ABC", mode: Mode.SSB, min: 2) };
        log[0].Operator = "IC8ABC";
        var f = Files(log, "IT-1234, IT-5678"); Assert.Equal(new[] { "IT-1234", "IT-5678" }, f.Select(x => x.Ref.Code));
        Assert.All(f, x => Assert.Equal((2, 1), (x.Qsos, x.Left)));   // l'ultimo è un doppio
        var r = AdifReader.ParseRecords(f[0].Text); Assert.Equal(3, r.Count);
        Assert.Equal(new[] { "DE-0001", "DE-0002" }, r.Take(2).Select(x => x["SIG_INFO"]));
        Assert.All(r, x => Assert.Equal(("POTA", "IT-1234", "IC8XYZ/P"), (x["MY_SIG"], x["MY_SIG_INFO"], x["STATION_CALLSIGN"])));
        Assert.Equal(("IC8ABC", "20m", "CW", "20270102", "100000"), (r[0]["OPERATOR"], r[0]["BAND"], r[0]["MODE"], r[0]["QSO_DATE"], r[0]["TIME_ON"]));
        Assert.Equal("SSB", r[2]["MODE"]); Assert.False(r[2].ContainsKey("SUBMODE")); Assert.False(r[2].ContainsKey("SIG"));
    }

    [Fact]
    public void Sota_CSV_V2()
    {
        var f = Assert.Single(Files(new[] { Q("DL1ABC", their: "DM/BW-001"), Q("F5ABC", "2", Mode.FT8, 65) }, "I/LO-001"));
        Assert.Equal("IC8XYZ-P_I-LO-001_20270102.csv", f.FileName);
        Assert.Equal("V2,IC8XYZ/P,I/LO-001,02/01/2027,1000,14MHz,CW,DL1ABC,DM/BW-001,\r\nV2,IC8XYZ/P,I/LO-001,02/01/2027,1105,144MHz,DATA,F5ABC,,\r\n", f.Text);
    }

    [Fact]
    public void Wwff_e_castello_dallo_stesso_log()
    {
        var (f, without) = ActivationFiles.Build(new[] { Q("DL1ABC", their: "DLFF-0003") }, Me, "IFF-0001, DCI-CN001, I-00001", "1.0");
        Assert.Empty(without); Assert.Equal(new[] { "IC8XYZ-P@IFF-000120270102.adi", "cn001_ic8xyz-p_01-(i-00001).adi" }, f.Select(x => x.FileName));
        var w = Assert.Single(AdifReader.ParseRecords(f[0].Text)); Assert.Equal(("WWFF", "IFF-0001", "IFF-0001", "DLFF-0003"), (w["MY_SIG"], w["MY_SIG_INFO"], w["MY_WWFF_REF"], w["WWFF_REF"]));
        var d = Assert.Single(AdifReader.ParseRecords(f[1].Text)); Assert.Equal(("DCI", "DCI-CN001", "DCI-CN001"), (d["MY_SIG"], d["MY_SIG_INFO"], d["COMMENT"])); Assert.False(d.ContainsKey("SIG"));
    }

    [Fact]
    public void Senza_un_programma_niente_file_e_lo_si_dice()
    {
        var (f, without) = ActivationFiles.Build(new[] { Q("DL1ABC") }, Me, "BOH, I-00001", "1.0");
        Assert.Empty(f); Assert.Equal(2, without.Count);
        Assert.Empty(ActivationFiles.Build(new[] { Q("DL1ABC") }, Me, "", "1.0").Files);
    }

    [Fact]
    public void Esportazione_ADIF_di_tutto_il_log_e_rilettura()
    {
        var t = AdifWriter.Write(Me, new AdifOptions { OwnRefs = "IT-1234, IFF-0001, I/LO-001" }, new[] { Q("DL1ABC", their: "DE-0001") });
        var r = Assert.Single(AdifReader.ParseRecords(t));
        Assert.Equal(("POTA", "IT-1234", "IT-1234", "IFF-0001", "I/LO-001", "DE-0001"), (r["MY_SIG"], r["MY_SIG_INFO"], r["MY_POTA_REF"], r["MY_WWFF_REF"], r["MY_SOTA_REF"], r["POTA_REF"]));
        var q = Assert.Single(AdifReader.Parse(t)); Assert.Equal("IT-1234, IFF-0001, I/LO-001", q.MyRefs); Assert.Equal("DE-0001", q.Exch(Activation.TheirField));
        Assert.DoesNotContain("SIG:", AdifWriter.Write(Me, new AdifOptions(), new[] { Q("DL1ABC") }));   // gli altri log restano com'erano («SIG» da solo è anche dentro CALLSIGN)
        Assert.Equal("IT-1234", new PeerLog("A").RecordLocal(PeerChangeKind.Added, Q("DL1ABC", my: "IT-1234"), 1).Qso!.MyRefs);
    }
}
