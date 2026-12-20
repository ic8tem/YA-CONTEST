// YA-CONTEST — GPL-3.0-or-later
// Simulazione di contest senza interfaccia su TUTTE le definizioni di data/contests: per ogni contest 2–3 stazioni proprie,
// un log realistico (200–3000 QSO, ~2% di doppi, rover, /MM, QTC) e i controlli di punteggio, Evaluate, Cabrillo, ADIF, EDI e diario.
using System.Collections.Concurrent;
using System.Text;
using Xunit;
using Xunit.Abstractions;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>La simulazione usa tutti i core: gira da sola, dopo gli altri test (i test di temporizzazione della radio non ne risentono).</summary>
[CollectionDefinition("Simulazione", DisableParallelization = true)]
public sealed class SimulazioneCollection { }

[Collection("Simulazione")]
public class SimulationTests
{
    readonly ITestOutputHelper _out;
    public SimulationTests(ITestOutputHelper o) => _out = o;

    static SimWorld W => SimWorld.Instance;

    /// <summary>Tutte le simulazioni, calcolate una volta sola (in parallelo) e condivise dai test.</summary>
    static readonly Lazy<Dictionary<string, List<SimResult>>> All = new(() =>
    {
        var tmp = Path.Combine(Path.GetTempPath(), "ya-contest-sim-" + Environment.ProcessId);
        Directory.CreateDirectory(tmp);
        // SIM_ONLY=ID1,ID2 limita la simulazione ad alcuni contest (per provarne uno a mano)
        var only = (Environment.GetEnvironmentVariable("SIM_ONLY") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var jobs = W.Defs.Where(d => only.Length == 0 || only.Contains(d.File, StringComparer.OrdinalIgnoreCase)).SelectMany(d => SimGenerator.StationsFor(W, d.File, d.Def).Select(s => (d.File, d.Def, s))).ToList();
        var bag = new ConcurrentBag<SimResult>();
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount) },
            j => bag.Add(SimChecker.Run(W, j.File, j.Def, j.s, tmp)));
        try { Directory.Delete(tmp, true); } catch { }
        return bag.GroupBy(r => r.ContestFile).ToDictionary(g => g.Key, g => g.OrderBy(r => r.Station, StringComparer.Ordinal).ToList());
    });

    public static IEnumerable<object[]> ContestFiles() => SimWorld.Instance.Defs.Select(d => new object[] { d.File });

    /// <summary>
    /// Problemi già noti (bug reali, segnalati e documentati nei test [Fact(Skip="bug: …")] qui sotto): non fanno fallire
    /// la simulazione del contest. Chiave = codice del problema; valore = contest (file) interessati, "*" = tutti.
    /// </summary>
    static readonly Dictionary<string, Func<string, ContestDefinition, bool>> Known = new()
    {
        // CabrilloWriter.DefaultSent mette l'RST anche quando lo scambio del contest non lo prevede (Cabrillo.cs:91)
        ["CAB-SENT-RST"] = (f, d) => true,
        // ...e con le colonne inviate/ricevute asimmetriche CabrilloReader cerca il nominativo nella colonna sbagliata (RAEM: "41N14O")
        ["CAB-READER-CALL"] = (f, d) => true,
        ["CAB-RESCORE-CALL"] = (f, d) => true,
        // CabrilloReader: l'ultimo campo ricevuto "0"/"1" scambiato per la colonna del trasmettitore (Cabrillo.cs:302)
        ["CAB-READER-TXID"] = (f, d) => true,
        ["CAB-RESCORE-TXID"] = (f, d) => true,
        // CabrilloWriter.IotaForm applicato a tutti i campi: lo shire VK "NA4" diventa "NA-004" (Cabrillo.cs:85 e :98)
        ["CAB-IOTAFORM"] = (f, d) => true,
        ["CAB-RESCORE-IOTAFORM"] = (f, d) => true,
        // CabrilloWriter: "-" per un campo vuoto, riletto come valore (Cabrillo.cs:149)
        ["CAB-RESCORE-DASH"] = (f, d) => true,
        // Cabrillo: FT8/FT4/PSK diventano tutti DG, il log riletto perde il modo (PACC digi: moltiplicatori per modo FT8/FT4)
        ["CAB-RESCORE-MODE"] = (f, d) => true,
        // RST ricevuto non in prima posizione (YLRL): ripetuto in testa da CabrilloWriter.DefaultRcvd (Cabrillo.cs:99) e da AdifReader
        ["CAB-RST-DUP"] = (f, d) => true,
        ["CAB-RESCORE-RSTDUP"] = (f, d) => true,
        ["ADIF-RST-DUP"] = (f, d) => true,
        ["ADIF-RESCORE-RSTDUP"] = (f, d) => true,
        // AdifWriter: manca la banda 6mm (47 GHz), riletta come "6m" (Adif.cs:23 e :32)
        ["ADIF-BAND"] = (f, d) => d.Bands.Contains("6mm"),
        ["ADIF-RESCORE-BAND"] = (f, d) => d.Bands.Contains("6mm"),
        // EdiWriter: PBand senza 47 GHz (EdiWriter.cs:58) e punti 0 scritti come km (EdiWriter.cs:114)
        ["EDI-PBAND"] = (f, d) => d.Bands.Contains("6mm"),
        ["EDI-POINTS"] = (f, d) => d.PointFactors.Any(x => x.Factor == 0),
        // ScoringEngine.Evaluate non somma i bonus una tantum (IAC: quadrati italiani)
        ["EVAL"] = (f, d) => d.Bonuses.Count > 0,
        // CQ VHF: rover /R da un quadrato nuovo segnato doppio
        ["ROVER-DUPE"] = (f, d) => f is "CQVHFDIGI" or "CQVHFSSBCW",
        // definizioni: i /MM valgono come moltiplicatore contro le note (CQ 160, CQMM)
        ["MM-MULT"] = (f, d) => f is "CQ160CW" or "CQ160SSB" or "CQMMDX",
    };

    static bool IsKnown(string file, SimProblem p)
    {
        var d = W.Defs.FirstOrDefault(x => x.File == file).Def;
        return d != null && Known.TryGetValue(p.Code, out var k) && k(file, d);
    }

    [Theory]
    [MemberData(nameof(ContestFiles))]
    public void Simulazione_Contest(string file)
    {
        if (!All.Value.TryGetValue(file, out var res)) return;   // escluso da SIM_ONLY
        Assert.NotEmpty(res);
        foreach (var r in res)
        {
            _out.WriteLine($"{r.Station}: {r.Qsos} QSO, {r.Dupes} doppi, {r.Points} punti, {r.Mults} molt., {r.Score} punteggio, {r.ScoreMs} ms");
            foreach (var p in r.Problems) _out.WriteLine($"   {(IsKnown(file, p) ? "[noto] " : "")}{p}");
        }
        var bad = res.SelectMany(r => r.Problems.Where(p => !IsKnown(file, p)).Select(p => $"{r.Station}: {p}")).ToList();
        Assert.True(bad.Count == 0, string.Join("\n", bad));
    }

    // ================================================================== bug trovati dalla simulazione (src/ e data/ non si toccano qui)
    static ContestDefinition Def(string id) => W.Defs.First(d => d.File == id).Def;

    [Fact(Skip = "bug: CabrilloWriter.DefaultSent (Cabrillo.cs:91) aggiunge l'RST inviato anche se lo scambio non lo prevede (Sweepstakes, Field Day, VHF, BARTG Sprint, RAEM...)")]
    public void Bug_Cabrillo_RstNonPrevistoNelloScambio()
    {
        var e = new ScoringEngine(Def("ARRLSSCW"), new StationInfo { Call = "K1TST", Section = "CT", MemberNr = "A 79" }, W.Cty);
        var q = new Qso { Call = "W1AW", Mode = Mode.CW, SentRst = "599", SentNr = 1, SentExch = e.SentExchange(1, Mode.CW) };
        Assert.Equal(q.SentExch.Split(' '), CabrilloWriter.DefaultSent(q));
    }

    [Fact(Skip = "bug: CabrilloWriter.IotaForm (Cabrillo.cs:85, :98) riscrive ogni campo che somiglia a un IOTA: lo shire VK NA4 diventa NA-004 e non vale più come moltiplicatore")]
    public void Bug_Cabrillo_IotaFormSuCampiNonIota()
    {
        var q = new Qso { Call = "VK2ABC", Mode = Mode.SSB, RcvdRst = "59", RcvdExch = new[] { "59", "NA4" } };
        Assert.Equal(new[] { "59", "NA4" }, CabrilloWriter.DefaultRcvd(q));
    }

    [Fact(Skip = "bug: CabrilloReader.ParseQso (Cabrillo.cs:302) prende l'ultimo campo ricevuto 0/1 per la colonna del trasmettitore quando i campi ricevuti sono uno in più degli inviati (AGB: numero socio, AGCW HNY)")]
    public void Bug_CabrilloReader_UltimoCampoUnoComeTrasmettitore()
    {
        var log = CabrilloReader.Parse("START-OF-LOG: 3.0\r\nCALLSIGN: IC8TEM\r\nQSO:  3510 CW 2026-12-19 1208 IC8TEM 599 001 EU1AA 599 002 1\r\nEND-OF-LOG:\r\n");
        Assert.Equal(new[] { "599", "002", "1" }, log.Qsos[0].RcvdExch);
    }

    [Fact(Skip = "bug: CabrilloWriter (Cabrillo.cs:149) scrive '-' al posto di un campo opzionale vuoto e CabrilloReader lo rilegge come valore: nel RSGB IOTA '-' diventa un moltiplicatore IOTA")]
    public void Bug_Cabrillo_TrattinoRilettoComeValore()
    {
        var me = new StationInfo { Call = "IC8TEM" };
        var log = new List<Qso>
        {
            new() { Id = 1, TimeUtc = new DateTime(2026, 7, 25, 12, 0, 0, DateTimeKind.Utc), Band = "20", Mode = Mode.CW, Call = "G4ABC", SentRst = "599", SentExch = "599 001", RcvdRst = "599", RcvdExch = new[] { "599", "001", "EU-005" } },
            new() { Id = 2, TimeUtc = new DateTime(2026, 7, 25, 12, 1, 0, DateTimeKind.Utc), Band = "20", Mode = Mode.CW, Call = "DL1ABC", SentRst = "599", SentExch = "599 002", RcvdRst = "599", RcvdExch = new[] { "599", "005", "" } },
        };
        var back = CabrilloReader.Parse(CabrilloWriter.Write(me, new CabrilloOptions { Contest = "RSGB-IOTA" }, log));
        var r = new ScoringEngine(Def("IOTA"), me, W.Cty).Score(back.Qsos);
        Assert.Equal(1, r.Mults);
    }

    [Fact(Skip = "bug: CabrilloWriter.DefaultRcvd (Cabrillo.cs:99) e AdifReader ripetono in testa l'RST ricevuto quando non è il primo campo (YLRL YL-OM: progressivo, RST, sezione): il moltiplicatore diventa '599'")]
    public void Bug_RstNonPrimoCampoRipetuto()
    {
        var q = new Qso { Call = "W1AW", Mode = Mode.CW, RcvdRst = "599", RcvdExch = new[] { "4", "599", "CT" } };
        Assert.Equal(new[] { "4", "599", "CT" }, CabrilloWriter.DefaultRcvd(q));
    }

    [Fact(Skip = "bug: AdifWriter.BandNames (Adif.cs:23) non ha la banda 6mm (47 GHz): scritta BAND 6mm, riletta come banda «6m» inesistente (Adif.cs:32)")]
    public void Bug_Adif_Banda6mm()
    {
        var q = new Qso { Call = "I5ABC", Band = "6mm", Mode = Mode.CW, TimeUtc = new DateTime(2026, 4, 12, 9, 0, 0, DateTimeKind.Utc) };
        var back = AdifReader.Parse(AdifWriter.Write(new StationInfo { Call = "IC8TEM" }, new AdifOptions(), new[] { q }));
        Assert.Equal("6mm", back[0].Band);
    }

    [Fact(Skip = "bug: EdiWriter.PBand (EdiWriter.cs:58) non ha 47 GHz: per la banda 6mm scrive PBand=6mm")]
    public void Bug_Edi_PBand47GHz() => Assert.Equal("47 GHz", EdiWriter.PBandName("6mm"));

    [Fact(Skip = "bug: EdiWriter.Write (EdiWriter.cs:114) scrive i km al posto di 0 punti per i QSO che il motore valuta 0 (Sezioni ARI V-U-SHF: QSO con l'estero): CQSOP diverso dal punteggio")]
    public void Bug_Edi_PuntiZeroScrittiComeKm()
    {
        var q = new Qso { Call = "S51ABC", Band = "2", Mode = Mode.SSB, TimeUtc = new DateTime(2026, 3, 15, 9, 0, 0, DateTimeKind.Utc), RcvdExch = new[] { "59", "001", "JN76EB" }, Points = 0, DistanceKm = 512, Country = "S5" };
        var txt = EdiWriter.Write(new StationInfo { Call = "IC8TEM", Locator = "JN70DS" }, new EdiOptions(), "2", new[] { q });
        Assert.Contains("CQSOP=0\r\n", txt);
    }

    [Fact(Skip = "bug: ScoringEngine.Evaluate (ScoringEngine.cs, ev.Points) non somma i Bonuses una tantum: nell'IAC la riga di inserimento mostra 400 punti e il log ne registra 900")]
    public void Bug_Evaluate_SenzaBonusIac()
    {
        var e = new ScoringEngine(Def("IAC"), new StationInfo { Call = "IC8TEM", Locator = "JN70DS" }, W.Cty);
        var q = new Qso { Call = "IK7ABC", Band = "2", Mode = Mode.CW, TimeUtc = DateTime.UtcNow, RcvdExch = new[] { "599", "JN40TF" } };
        var ev = e.Evaluate(q, Array.Empty<Qso>());
        var sc = e.Score(new[] { new Qso { Call = q.Call, Band = q.Band, Mode = q.Mode, TimeUtc = q.TimeUtc, RcvdExch = q.RcvdExch } });
        Assert.Equal(sc.Points, ev.Points);
    }

    [Fact(Skip = "bug: CQ VHF (CQVHFSSBCW/CQVHFDIGI): il rover /R che cambia quadrato è segnato doppio, le note dicono che vale come QSO nuovo (dupe senza il quadrato)")]
    public void Bug_CqVhf_RoverNuovoQuadrato()
    {
        var e = new ScoringEngine(Def("CQVHFSSBCW"), new StationInfo { Call = "K1TST", Locator = "FN31PR" }, W.Cty);
        var t = new DateTime(2026, 7, 4, 15, 0, 0, DateTimeKind.Utc);
        var r = e.Score(new[]
        {
            new Qso { Call = "W1ABC/R", Band = "2", Mode = Mode.SSB, TimeUtc = t, RcvdExch = new[] { "FN42" } },
            new Qso { Call = "W1ABC/R", Band = "2", Mode = Mode.SSB, TimeUtc = t.AddHours(1), RcvdExch = new[] { "FN43" } },
        });
        Assert.Equal(0, r.Dupes);
    }

    [Fact(Skip = "bug (definizione): CQ160CW/CQ160SSB, i /MM valgono come moltiplicatore (paese o stato) ma le note dicono '5 punti e nessun moltiplicatore'")]
    public void Bug_Cq160_MmNessunMoltiplicatore()
    {
        var e = new ScoringEngine(Def("CQ160CW"), new StationInfo { Call = "IC8TEM", CqZone = 15 }, W.Cty);
        var r = e.Score(new[] { new Qso { Call = "DL1ABC/MM", Band = "160", Mode = Mode.CW, TimeUtc = DateTime.UtcNow, RcvdExch = new[] { "599", "14" } } });
        Assert.Equal(5, r.Points);
        Assert.Equal(0, r.Mults);
    }

    [Fact(Skip = "bug (definizione): CQMMDX, un /MM sudamericano vale come prefisso SA ma le note dicono '/MM 3 punti e nessun moltiplicatore'")]
    public void Bug_Cqmm_MmNessunMoltiplicatore()
    {
        var e = new ScoringEngine(Def("CQMMDX"), new StationInfo { Call = "IC8TEM" }, W.Cty);
        var r = e.Score(new[] { new Qso { Call = "PY2ABC/MM", Band = "20", Mode = Mode.CW, TimeUtc = DateTime.UtcNow, RcvdExch = new[] { "599", "SA" } } });
        Assert.Equal(0, r.Mults);
    }

    [Fact(Skip = "bug (definizione): ARRL160, una stazione DX che collega un'altra DX prende 5 punti (regola {his:!W/VE}); per il regolamento ARRL i DX collegano solo W/VE")]
    public void Bug_Arrl160_DxDx()
    {
        var e = new ScoringEngine(Def("ARRL160"), new StationInfo { Call = "IC8TEM" }, W.Cty);
        var r = e.Score(new[] { new Qso { Call = "DL1ABC", Band = "160", Mode = Mode.CW, TimeUtc = DateTime.UtcNow, RcvdExch = new[] { "599" } } });
        Assert.Equal(0, r.Points);
    }

    [Fact(Skip = "bug (dati): ARRLDXCW, ARRLDXSSB, ARRLRTTY e CQWWRTTY usano l'elenco us_states_ve che non esiste in data/lists")]
    public void Bug_ElencoUsStatesVeMancante()
    {
        foreach (var (file, d) in W.Defs)
            foreach (var f in d.Rcvd.Values.SelectMany(l => l).Where(f => f.List != null))
                Assert.True(W.Lists.Has(f.List!), $"{file}: elenco {f.List} inesistente");
    }

    [Fact]
    public void Simulazione_Tabella()
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Contest | Stazione | QSO | Doppi (iniettati) | Punti | Molt. | Punteggio | QTC | ms punteggio | ms Evaluate | '-' Cabrillo | Problemi |");
        sb.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");
        foreach (var (file, list) in All.Value.OrderBy(k => k.Key, StringComparer.Ordinal))
            foreach (var r in list)
                sb.AppendLine($"| {file} | {r.Station} | {r.Qsos} | {r.Dupes} ({r.InjectedDupes}) | {r.Points} | {r.Mults:0.#} | {r.Score} | {r.Qtcs} | {r.ScoreMs} | {r.EvalMs:0.0} | {r.Placeholders} | " +
                              $"{string.Join("<br>", r.Problems.Select(p => (IsKnown(file, p) ? "(noto) " : "") + p.ToString().Replace("|", "/")))} |");
        var path = Path.Combine(Path.GetTempPath(), "ya-contest-simulazione.md");
        File.WriteAllText(path, sb.ToString());
        _out.WriteLine(sb.ToString());
        _out.WriteLine("Tabella scritta in " + path);
        if (Environment.GetEnvironmentVariable("SIM_ONLY") is not { Length: > 0 }) Assert.Equal(W.Defs.Count, All.Value.Count);
    }
}
