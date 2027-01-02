// YA-CONTEST — GPL-3.0-or-later
// Controlli del simulatore: punteggio, doppi, Evaluate, prestazioni, Cabrillo, ADIF, EDI e diario della sessione.
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Tests.Sim;

public sealed record SimProblem(string Code, string Message)
{
    public override string ToString() => $"{Code}: {Message}";
}

public sealed class SimResult
{
    public required string ContestFile { get; init; }
    public required string Station { get; init; }
    public int Qsos { get; set; }
    public int Dupes { get; set; }
    public int InjectedDupes { get; set; }
    public long Points { get; set; }
    public double Mults { get; set; }
    public long Score { get; set; }
    public int Qtcs { get; set; }
    public long ScoreMs { get; set; }
    public double EvalMs { get; set; }
    public int Placeholders { get; set; }
    public List<SimProblem> Problems { get; } = new();
    public List<string> Notes { get; } = new();
    public void P(string code, string msg) { if (Problems.Count(p => p.Code == code) < 4) Problems.Add(new SimProblem(code, msg)); }
}

public static class SimChecker
{
    // Cabrillo 3.0 (wwrof.org/cabrillo/cabrillo-v3-header): valori ammessi delle righe CATEGORY-*
    static readonly Dictionary<string, string[]> CatValues = new()
    {
        ["CATEGORY-OPERATOR"] = new[] { "SINGLE-OP", "MULTI-OP", "CHECKLOG" },
        ["CATEGORY-ASSISTED"] = new[] { "ASSISTED", "NON-ASSISTED" },
        ["CATEGORY-BAND"] = new[] { "ALL", "160M", "80M", "40M", "20M", "15M", "10M", "6M", "4M", "2M", "222", "432", "902", "1.2G", "2.3G", "3.4G", "5.7G", "10G", "24G", "47G", "75G", "122G", "134G", "241G", "LIGHT", "VHF-3-BAND", "VHF-FM-ONLY" },
        ["CATEGORY-MODE"] = new[] { "CW", "DIGI", "FM", "RTTY", "SSB", "MIXED" },
        ["CATEGORY-POWER"] = new[] { "HIGH", "LOW", "QRP" },
        ["CATEGORY-STATION"] = new[] { "DISTRIBUTED", "FIXED", "MOBILE", "PORTABLE", "ROVER", "ROVER-LIMITED", "ROVER-UNLIMITED", "EXPEDITION", "HQ", "SCHOOL", "EXPLORER" },
        ["CATEGORY-TIME"] = new[] { "6-HOURS", "8-HOURS", "12-HOURS", "24-HOURS" },
        ["CATEGORY-TRANSMITTER"] = new[] { "ONE", "TWO", "LIMITED", "UNLIMITED", "SWL" },
        ["CATEGORY-OVERLAY"] = new[] { "CLASSIC", "ROOKIE", "TB-WIRES", "YOUTH", "NOVICE-TECH", "YL" },
    };
    static readonly HashSet<string> VhfDesignators = new(StringComparer.OrdinalIgnoreCase) { "50", "70", "144", "222", "432", "902", "1.2G", "2.3G", "3.4G", "5.7G", "10G", "24G", "47G", "75G", "122G", "134G", "241G", "LIGHT" };
    static readonly HashSet<string> EdiBands = new() { "50 MHz", "70 MHz", "145 MHz", "435 MHz", "1,3 GHz", "2,3 GHz", "3,4 GHz", "5,7 GHz", "10 GHz", "24 GHz", "47 GHz", "76 GHz", "122 GHz", "134 GHz", "248 GHz" };

    /// <summary>Categoria come la compone l'app (AppServices.Category) dall'impostazione predefinita "SINGLE-OP ALL HIGH".</summary>
    public static ContestCategory AppCategory(ContestDefinition def)
    {
        var c = new ContestCategory { Operator = "SINGLE-OP", Band = "ALL", Power = "HIGH" };
        if (def.Modes.Count == 1)
        {
            var m = def.Modes[0].ToUpperInvariant();
            c.Mode = m switch { "CW" or "SSB" or "FM" or "RTTY" => m, "PH" or "AM" => "SSB", _ => "DIGI" };
        }
        return c;
    }

    /// <summary>Opzioni Cabrillo come le compone l'app (AppServices.ExportAsync, caso "cabrillo").</summary>
    public static CabrilloOptions AppCabrilloOptions(ContestDefinition def, SimStation st, long score)
    {
        var mp = SimWorld.Instance.Cty.Lookup(st.Info.Call)?.Entity.MainPrefix ?? "";
        string loc = def.Cabrillo is "ARI-SEZ" or "ARI-40-80" ? (st.Info.AriAsc.Length > 0 ? st.Info.AriAsc : "NM") : mp is "K" or "VE" or "KL" or "KH6" ? st.Info.Section : "DX";
        var o = new CabrilloOptions
        {
            Contest = def.Cabrillo.Length > 0 ? def.Cabrillo : def.Id, Category = AppCategory(def), ClaimedScore = score, CreatedBy = "YA-CONTEST 0.1",
            ExactVhfFrequency = def.Distance != null, Location = loc,
            ModeCodes = new Dictionary<string, string>(def.CabrilloModes, StringComparer.OrdinalIgnoreCase),
            TransmitterId = def.Id.StartsWith("WRTC"), PointsColumn = def.CabrilloPoints,
            SentRst = def.Sent.Count == 0 || def.Sent.Values.Any(l => l.Contains("rst")),
            RcvdRst = def.Rcvd.Count == 0 || def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "rst")),
            IotaForm = def.Sent.Values.Any(l => l.Contains("iota")) || def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota")),
            RcvdExchOf = new ScoringEngine(def, st.Info, SimWorld.Instance.Cty).RcvdWithPaddedSerials,
        };
        if (def.Cabrillo == "CQ-WW-RTTY")
        {
            static IList<string> Dx(IList<string> f) { var l = f.ToList(); if (l.Count == 2) l.Add("DX"); return l; }
            o.SentFields = q => Dx(CabrilloWriter.DefaultSent(q, o));
            o.RcvdFields = q => Dx(CabrilloWriter.DefaultRcvd(q, o));
        }
        if (def.Cabrillo == "RSGB-IOTA") o.ExtraHeaders.Add(new("CATEGORY-DXPEDITION", "NON-DXPEDITION"));
        return o;
    }

    static string Fmt(Qso q) => $"{q.TimeUtc:HHmm} {q.Band} {q.Mode} {q.Call} [{string.Join(" ", q.RcvdExch)}]";

    public static SimResult Run(SimWorld w, string file, ContestDefinition def, SimStation st, string tmpDir)
    {
        var res = new SimResult { ContestFile = file, Station = st.Label };
        SimLog? log = null;
        try { log = SimGenerator.Generate(w, file, def, st); }
        catch (Exception ex) { res.P("GEN", ex.GetType().Name + ": " + ex.Message); return res; }
        res.InjectedDupes = log.InjectedDupeIds.Count;
        res.Qtcs = log.Qtcs.Count;
        var qsos = log.Qsos;
        ScoringEngine eng; ScoreResult sc;
        try
        {
            eng = new ScoringEngine(def, st.Clone(), w.Cty);
            eng.Score(qsos.Select(SimGenerator.CloneInput).ToList(), log.Qtcs);   // riscaldamento (JIT, regex)
            var sw = Stopwatch.StartNew();
            sc = eng.Score(qsos, log.Qtcs);
            res.ScoreMs = sw.ElapsedMilliseconds;
            // sopra il limite può essere il PC occupato da altro: si rifà, vale il migliore
            for (int i = 0; i < 3 && res.ScoreMs > 1500; i++)
            {
                var again = qsos.Select(SimGenerator.CloneInput).ToList();
                sw.Restart(); eng.Score(again, log.Qtcs); res.ScoreMs = Math.Min(res.ScoreMs, sw.ElapsedMilliseconds);
            }
        }
        catch (Exception ex) { res.P("EXC-SCORE", ex.ToString().Split('\n')[0] + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim()); return res; }
        res.Qsos = qsos.Count; res.Dupes = sc.Dupes; res.Points = sc.Points; res.Mults = sc.Mults; res.Score = sc.Score;

        Try(res, "PLAUS", () => CheckPlausibility(def, st, log, sc, res));
        Try(res, "DUPE", () => CheckDupes(def, log, res));
        Try(res, "EVAL", () => CheckEvaluate(def, log, eng, res));
        if (Activation.NoCabrillo(def) == null) Try(res, "CAB", () => CheckCabrillo(w, def, st, log, sc, res));
        else Try(res, "ATTIV", () => CheckActivation(w, def, st, log, res));   // il programma non fa il Cabrillo: si controllano i suoi file
        Try(res, "ADIF", () => CheckAdif(w, def, st, log, sc, res));
        if (def.LogFormat == "edi") Try(res, "EDI", () => CheckEdi(def, st, log, sc, res));
        Try(res, "JOURNAL", () => CheckJournal(w, file, def, st, log, sc, tmpDir, res));
        return res;
    }

    static void Try(SimResult res, string code, Action a)
    {
        try { a(); }
        catch (Exception ex) { res.P("EXC-" + code, ex.GetType().Name + ": " + ex.Message + " @ " + ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim()); }
    }

    // ------------------------------------------------------------------ punteggio plausibile
    static readonly string[] NotEligiblePhrases = { "non possono partecipare", "non fa punti", "non fanno punti", "dx–dx vale 0", "dx-dx vale 0", "non danno punti", "valgono 0", "non partecipano" };

    /// <summary>Le note dicono che le stazioni come questa (paese fuori dai tipi del contest) non fanno punti (es. ARRL Sweepstakes, VK-ZL Trans-Tasman).</summary>
    public static bool NotEligible(ContestDefinition def, SimStation st)
    {
        var mp = SimWorld.Instance.Cty.Lookup(st.Info.Call)?.Entity.MainPrefix ?? "";
        if (def.StationTypes.Values.Any(t => t.Countries.Contains(mp, StringComparer.OrdinalIgnoreCase))) return false;
        var n = (def.Notes ?? "").ToLowerInvariant();
        return NotEligiblePhrases.Any(n.Contains);
    }

    /// <summary>Le note dicono che i /MM non valgono come moltiplicatore (CQ 160, CQMM, PACC...).</summary>
    public static bool NotesSayMmNoMult(ContestDefinition def) =>
        (def.Notes ?? "").Split('.', ';').Any(x => x.Contains("/MM") && !x.Contains("/MM compres") && x.Contains("moltiplicator", StringComparison.OrdinalIgnoreCase)
            && !x.Contains("zona", StringComparison.OrdinalIgnoreCase)
            && System.Text.RegularExpressions.Regex.IsMatch(x, @"\b(nessun|niente|senza|non)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase));

    /// <summary>CQ WW e simili: le /MM non hanno DXCC e valgono solo come zona.</summary>
    public static bool NotesSayMmZoneOnly(ContestDefinition def) =>
        (def.Notes ?? "").Split('.', ';').Any(x => x.Contains("/MM") && x.Contains("zona", StringComparison.OrdinalIgnoreCase) && x.Contains("moltiplicator", StringComparison.OrdinalIgnoreCase));

    static void CheckPlausibility(ContestDefinition def, SimStation st, SimLog log, ScoreResult sc, SimResult res)
    {
        bool zeroOk = st.ZeroScoreExpected || (sc.Score == 0 && NotEligible(def, st));
        if (zeroOk && sc.Score == 0 && !st.ZeroScoreExpected) res.Notes.Add("stazione non ammessa secondo le note: punteggio 0");
        if (sc.Score <= 0 && !zeroOk) res.P("SCORE0", $"punteggio {sc.Score} ({sc.Formula})");
        if (sc.Score > 0 && st.ZeroScoreExpected) res.P("SCORE-NOT0", $"atteso 0 per questa stazione, ottenuto {sc.Score}");
        if (sc.Score < 0) res.P("SCORE-NEG", $"{sc.Score}");
        var valid = log.Qsos.Where(q => !q.IsDupe).ToList();
        foreach (var q in valid.Where(q => q.Points < 0).Take(2)) res.P("PTS-NEG", Fmt(q) + $" = {q.Points}");
        // Con i fattori di banda (es. ×100 sulle mm) i QSO lunghi del simulatore superano di molto 60000.
        int maxPts = def.Distance != null ? (int)Math.Max(60000, 3000 * def.Distance.BandFactor.Values.DefaultIfEmpty(1).Max()) : 200;
        foreach (var q in valid.Where(q => q.Points > maxPts).Take(2)) res.P("PTS-RANGE", Fmt(q) + $" = {q.Points}");
        if (!zeroOk && valid.Count > 0 && valid.Count(q => q.Points > 0) == 0)
            res.P("PTS-FEW", $"solo {valid.Count(q => q.Points > 0)} QSO su {valid.Count} con punti > 0");
        if (def.Mults.Count > 0)
        {
            double maxW = def.Mults.Max(m => m.BandWeight.Count > 0 ? m.BandWeight.Values.Max() : 1);
            double upper = valid.Count * def.Mults.Count * maxW + def.Mults.Count(m => m.ExtraAtBands != null) * valid.Count;
            if (sc.Mults > upper) res.P("MULT-RANGE", $"{sc.Mults} moltiplicatori con {valid.Count} QSO");
            if (sc.Mults <= 0 && !zeroOk && def.Score is not ("sumPoints" or "pointsPlusBonus")) res.P("MULT0", "nessun moltiplicatore");
            int newm = log.Qsos.Sum(q => q.NewMults.Count);
            int counted = sc.MultsById.Values.Sum();
            if (newm != counted) res.P("MULT-FLAGS", $"QSO marcati con moltiplicatore nuovo {newm}, moltiplicatori contati {counted}");
        }
        if (def.Qtc != null && sc.Qtcs != log.Qtcs.Count) res.P("QTC", $"QTC contati {sc.Qtcs}, generati {log.Qtcs.Count}");
        if (def.Qtc != null)
            foreach (var g in log.Qtcs.GroupBy(t => t.Sent ? t.ReceiverCall : t.SenderCall).Where(g => g.Count() > def.Qtc.MaxPerStation).Take(1))
                res.P("QTC-MAX", $"{g.Key}: {g.Count()} QTC");
        // /MM: nessun moltiplicatore quando il regolamento lo esclude
        if (log.MmIds.Count > 0 && NotesSayMmNoMult(def))
        {
            foreach (var q in log.Qsos.Where(q => log.MmIds.Contains(q.Id) && !q.IsDupe && q.NewMults.Count > 0).Take(2))
                res.P("MM-MULT", $"{Fmt(q)} conta come moltiplicatore: {string.Join(", ", q.NewMults)}");
        }
        if (log.MmIds.Count > 0 && NotesSayMmZoneOnly(def))
        {
            foreach (var q in log.Qsos.Where(q => log.MmIds.Contains(q.Id) && !q.IsDupe && q.NewMults.Any(m => !m.StartsWith("Zona", StringComparison.OrdinalIgnoreCase))).Take(2))
                res.P("MM-COUNTRY", $"{Fmt(q)} /MM conta come paese: {string.Join(", ", q.NewMults)}");
        }
        if (res.ScoreMs > 1500) res.P("PERF", $"punteggio di {log.Qsos.Count} QSO in {res.ScoreMs} ms");
    }

    // ------------------------------------------------------------------ doppi
    static void CheckDupes(ContestDefinition def, SimLog log, SimResult res)
    {
        var flagged = log.Qsos.Where(q => q.IsDupe).Select(q => q.Id).ToHashSet();
        foreach (var id in log.InjectedDupeIds.Where(id => !flagged.Contains(id)).Take(2))
            res.P("DUPE-MISSED", "doppio non rilevato: " + Fmt(log.Qsos.First(q => q.Id == id)));
        foreach (var id in flagged.Where(id => !log.InjectedDupeIds.Contains(id) && !log.RoverMoveIds.Contains(id)).Take(2))
            res.P("DUPE-FALSE", "QSO valido segnato doppio: " + Fmt(log.Qsos.First(q => q.Id == id)));
        foreach (var id in log.RoverMoveIds.Where(flagged.Contains).Take(2))
            res.P("ROVER-DUPE", "rover /R da un quadrato nuovo segnato doppio (le note dicono che vale come QSO nuovo): " + Fmt(log.Qsos.First(q => q.Id == id)));
    }

    // ------------------------------------------------------------------ Evaluate (riga di inserimento) = punteggio finale
    static void CheckEvaluate(ContestDefinition def, SimLog log, ScoringEngine eng, SimResult res)
    {
        var sorted = log.Qsos.OrderBy(q => q.TimeUtc).ToList();
        var r = new Random(SimGenerator.StableHash("eval" + res.ContestFile + res.Station));
        var idx = new SortedSet<int>(Enumerable.Range(0, Math.Min(5, sorted.Count)));
        while (idx.Count < Math.Min(40, sorted.Count)) idx.Add(r.Next(sorted.Count));
        foreach (var d in sorted.Select((q, i) => (q, i)).Where(x => log.InjectedDupeIds.Contains(x.q.Id) || log.RoverMoveIds.Contains(x.q.Id)).Take(8)) idx.Add(d.i);
        // QSO con bonus una tantum (IAC) e con moltiplicatori extra: i casi più delicati
        foreach (var d in sorted.Select((q, i) => (q, i)).Where(x => x.q.NewMults.Any(m => m.StartsWith("Extra"))).Take(4)) idx.Add(d.i);
        int bad = 0;
        foreach (var i in idx)
        {
            var q = sorted[i];
            var prefix = sorted.Take(i).ToList();
            var cand = SimGenerator.CloneInput(q);
            var ev = eng.Evaluate(cand, prefix);
            var why = new List<string>();
            if (ev.IsDupe != q.IsDupe) why.Add($"doppio {ev.IsDupe}≠{q.IsDupe}");
            if (!q.IsDupe)
            {
                var a = ev.NewMults.OrderBy(x => x, StringComparer.Ordinal).ToList(); var b = q.NewMults.OrderBy(x => x, StringComparer.Ordinal).ToList();
                if (!a.SequenceEqual(b)) why.Add($"nuovi molt. Evaluate [{string.Join(",", a)}] ≠ Score [{string.Join(",", b)}]");
                if (ev.Points != q.Points) why.Add($"punti Evaluate {ev.Points} ≠ Score {q.Points}");
            }
            var bs = ev.BandStatus.GetValueOrDefault(q.Band, "");
            var expect = q.IsDupe ? "dupe" : q.NewMults.Any(m => !m.StartsWith("Extra")) ? "mult" : "new";
            if (bs != expect) why.Add($"BandStatus[{q.Band}]={bs}, atteso {expect}");
            if (why.Count > 0 && bad++ < 3) res.P("EVAL", Fmt(q) + ": " + string.Join("; ", why));
        }
        // tempo della valutazione di un QSO nuovo sul log intero (riga di inserimento mentre si scrive)
        var probe = SimGenerator.CloneInput(sorted[^1]); probe.Call = "ZZ9ZZZ"; probe.TimeUtc = probe.TimeUtc.AddMinutes(1);
        eng.Evaluate(probe, sorted);
        var sw = Stopwatch.StartNew();
        for (int k = 0; k < 3; k++) eng.Evaluate(probe, sorted);
        res.EvalMs = sw.Elapsed.TotalMilliseconds / 3;
        if (res.EvalMs > 500) res.P("PERF-EVAL", $"Evaluate su {sorted.Count} QSO: {res.EvalMs:0} ms");
        // Evaluate ha rifatto Prepare sui QSO del log: punteggio invariato
        var again = eng.Score(sorted.Select(SimGenerator.CloneInput).ToList(), log.Qtcs);
        if (again.Score != res.Score) res.P("SCORE-STABLE", $"secondo calcolo {again.Score} ≠ {res.Score}");
    }

    // ------------------------------------------------------------------ Cabrillo
    static readonly Regex DateRx = new(@"^\d{4}-\d{2}-\d{2}$"), TimeRx = new(@"^\d{4}$");

    static void CheckCabrillo(SimWorld w, ContestDefinition def, SimStation st, SimLog log, ScoreResult sc, SimResult res)
    {
        var o = AppCabrilloOptions(def, st, sc.Score);
        var text = CabrilloWriter.Write(st.Info, o, log.Qsos, log.Qtcs);
        var lines = text.Split("\r\n");
        if (lines[0] != "START-OF-LOG: 3.0") res.P("CAB-HEADER", "prima riga: " + lines[0]);
        if (!text.EndsWith("END-OF-LOG:\r\n")) res.P("CAB-HEADER", "manca END-OF-LOG in fondo");
        string H(string k) => lines.FirstOrDefault(l => l.StartsWith(k + ": "))?[(k.Length + 2)..] ?? "";
        if (H("CONTEST").Length == 0) res.P("CAB-HEADER", "CONTEST mancante");
        if (H("CALLSIGN") != st.Info.Call.ToUpperInvariant()) res.P("CAB-HEADER", "CALLSIGN " + H("CALLSIGN"));
        if (H("CLAIMED-SCORE") != sc.Score.ToString(CultureInfo.InvariantCulture)) res.P("CAB-HEADER", "CLAIMED-SCORE " + H("CLAIMED-SCORE"));
        foreach (var (k, vals) in CatValues)
        {
            var v = H(k);
            if (v.Length > 0 && !vals.Contains(v, StringComparer.OrdinalIgnoreCase)) res.P("CAB-" + k, $"{v} non è un valore Cabrillo 3.0");
        }
        var modeCodes = new HashSet<string>(new[] { "CW", "PH", "FM", "RY", "DG" }.Concat(def.CabrilloModes.Values), StringComparer.OrdinalIgnoreCase);
        var qsoLines = lines.Where(l => l.StartsWith("QSO:")).ToList();
        var mycall = st.Info.Call.ToUpperInvariant();
        foreach (var l in lines.Where(l => l.Length > 0 && !l.Contains(':')).Take(1)) res.P("CAB-LINE", "riga senza etichetta: " + l);
        int nbad = 0;
        foreach (var l in qsoLines)
        {
            var t = l[4..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var why = new List<string>();
            if (!l.StartsWith("QSO: ")) why.Add("non inizia con 'QSO: '");
            if (t.Length < 7) why.Add($"{t.Length} campi");
            else
            {
                if (!(long.TryParse(t[0], out var kh) && kh >= 1800) && !VhfDesignators.Contains(t[0])) why.Add("frequenza " + t[0]);
                if (!modeCodes.Contains(t[1])) why.Add("modo " + t[1]);
                if (!DateRx.IsMatch(t[2])) why.Add("data " + t[2]);
                if (!TimeRx.IsMatch(t[3])) why.Add("ora " + t[3]);
                if (t[4] != mycall) why.Add("mio nominativo " + t[4]);
            }
            res.Placeholders += t.Count(x => x == "-");
            if (why.Count > 0 && nbad++ < 2) res.P("CAB-QSO", string.Join(", ", why) + " → " + l);
        }
        // l'RST nella colonna inviata solo se lo scambio del contest lo prevede (Sweepstakes, BARTG Sprint, CQ VHF, RAEM: niente RST)
        var myTypes = new ScoringEngine(def, st.Clone(), w.Cty).MyTypes;
        List<string>? spec = null;
        foreach (var ty in myTypes) if (def.Sent.TryGetValue(ty, out var l0)) { spec = l0; break; }
        spec ??= def.SentFor("*");
        if (!spec.Contains("rst"))
        {
            var q0 = log.Qsos.OrderBy(q => q.TimeUtc).First();
            var s0 = (o.SentFields ?? (q => CabrilloWriter.DefaultSent(q, o)))(q0);
            if (s0.Count > 0 && s0[0] == q0.SentRst && !q0.SentExch.StartsWith(q0.SentRst))
                res.P("CAB-SENT-RST", $"scambio senza RST ({string.Join(" ", spec)}) ma il Cabrillo scrive '{string.Join(" ", s0)}'");
        }
        if (qsoLines.Count != log.Qsos.Count) res.P("CAB-COUNT", $"{qsoLines.Count} righe QSO per {log.Qsos.Count} QSO");
        if (log.Qtcs.Count > 0 && lines.Count(l => l.StartsWith("QTC: ")) != log.Qtcs.Count) res.P("CAB-QTC", $"{lines.Count(l => l.StartsWith("QTC: "))} righe QTC per {log.Qtcs.Count}");

        // rilettura
        var rd = CabrilloReader.Parse(text);
        if (rd.Errors.Count > 0) res.P("CAB-READ", $"{rd.Errors.Count} errori, es. {rd.Errors[0]}");
        if (rd.Qsos.Count != log.Qsos.Count) { res.P("CAB-READ", $"riletti {rd.Qsos.Count} QSO su {log.Qsos.Count}"); return; }
        if (rd.Qtcs.Count != log.Qtcs.Count) res.P("CAB-QTC", $"riletti {rd.Qtcs.Count} QTC su {log.Qtcs.Count}");
        if (rd.Contest != o.Contest) res.P("CAB-READ", $"CONTEST riletto '{rd.Contest}'");
        var sorted = log.Qsos.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).ToList();
        var sent = o.SentFields ?? (q => CabrilloWriter.DefaultSent(q, o)); var rcvd = o.RcvdFields ?? (q => CabrilloWriter.DefaultRcvd(q, o));
        int ns = sorted.Max(q => sent(q).Count), nr = sorted.Max(q => rcvd(q).Count);
        int mism = 0;
        for (int i = 0; i < sorted.Count; i++)
        {
            var a = sorted[i]; var b = rd.Qsos[i];
            var why = new List<string>();
            if (!string.Equals(a.Call, b.Call, StringComparison.OrdinalIgnoreCase)) why.Add($"call {b.Call}");
            if (a.Band != b.Band) why.Add($"banda {b.Band}");
            // contest che scrivono DG per tutti i digitali (ARRL VHF): il Cabrillo non distingue più RTTY, che torna DIGI
            bool dgOnly = def.CabrilloModes.TryGetValue("RTTY", out var rc) && rc == "DG";
            if (SimGenerator.ModeGroup(a.Mode) != SimGenerator.ModeGroup(b.Mode) || (!dgOnly && (a.Mode is Mode.RTTY) != (b.Mode is Mode.RTTY))) why.Add($"modo {b.Mode}");
            if (a.TimeUtc.ToString("yyyyMMddHHmm") != b.TimeUtc.ToString("yyyyMMddHHmm")) why.Add($"ora {b.TimeUtc:HHmm}");
            var expS = Pad(sent(a), ns); var expR = Pad(rcvd(a), nr);
            if (o.PointsColumn) expR.Add(a.Points.ToString("000"));
            var gotS = b.SentExch.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            if (!gotS.SequenceEqual(expS, StringComparer.OrdinalIgnoreCase)) why.Add($"inviato [{string.Join(" ", gotS)}] ≠ [{string.Join(" ", expS)}]");
            expR = expR.Select(v => v == "-" ? "" : v).ToList();   // il lettore legge "-" come campo vuoto
            if (!b.RcvdExch.SequenceEqual(expR, StringComparer.OrdinalIgnoreCase)) why.Add($"ricevuto [{string.Join(" ", b.RcvdExch)}] ≠ [{string.Join(" ", expR)}]");
            if (why.Count == 0) continue;
            // cause già note: colonna del trasmettitore indovinata male, nominativo cercato nella colonna sbagliata (colonne inviate/ricevute asimmetriche)
            string code = expR.Count == expS.Count + 1 && expR[^1] is "0" or "1" && b.RcvdExch.SequenceEqual(expR.Take(expR.Count - 1), StringComparer.OrdinalIgnoreCase) ? "CAB-READER-TXID"
                : !string.Equals(a.Call, b.Call, StringComparison.OrdinalIgnoreCase) && expS.Count != expR.Count - (o.PointsColumn ? 1 : 0) ? "CAB-READER-CALL" : "CAB-ROUNDTRIP";
            if (mism++ < 2 || code != "CAB-ROUNDTRIP") res.P(code, Fmt(a) + ": " + string.Join("; ", why));
        }
        // controlli diretti dello scambio ricevuto scritto
        var eng0 = new ScoringEngine(def, st.Clone(), w.Cty);
        foreach (var a in sorted)
        {
            // RST ricevuto non in prima posizione (YLRL: progressivo, RST, sezione): DefaultRcvd lo ripete in testa
            if (a.RcvdRst.Length > 0 && rcvd(a).Count(v => v == a.RcvdRst) > a.RcvdExch.Count(v => v == a.RcvdRst) && a.RcvdExch.Contains(a.RcvdRst))
            { res.P("CAB-RST-DUP", $"{Fmt(a)} scritto come [{string.Join(" ", rcvd(a))}]"); break; }
        }
        if (o.IotaForm) foreach (var a in sorted)
        {
            var fl = eng0.FieldsFor(a.Call, a.RcvdExch);
            int k = Enumerable.Range(0, Math.Min(fl.Count, a.RcvdExch.Length)).FirstOrDefault(i => fl[i].Kind != "iota" && CabrilloWriter.IotaForm(a.RcvdExch[i]) != a.RcvdExch[i], -1);
            if (k >= 0) { res.P("CAB-IOTAFORM", $"{Fmt(a)}: il campo {fl[k].Id} '{a.RcvdExch[k]}' diventa '{CabrilloWriter.IotaForm(a.RcvdExch[k])}'"); break; }
        }
        // il log riletto dà lo stesso punteggio? (importazione / log obiettivo)
        var rl = rd.Qsos.Select(q => { if (o.PointsColumn && q.RcvdExch.Length > 0) q.RcvdExch = q.RcvdExch[..^1]; return q; }).ToList();
        var sc2 = new ScoringEngine(def, st.Clone(), w.Cty).Score(rl, rd.Qtcs);
        if (sc2.Score != sc.Score)
        {
            var (x, y) = FirstDiffPair(sorted, rl);
            string code = x == null || y == null ? "CAB-RESCORE"
                : !string.Equals(x.Call, y.Call, StringComparison.OrdinalIgnoreCase) ? "CAB-RESCORE-CALL"
                : y.RcvdExch.Contains("-") && !x.RcvdExch.Contains("-") ? "CAB-RESCORE-DASH"
                : x.Mode != y.Mode ? "CAB-RESCORE-MODE"
                : x.RcvdExch.Any(v => CabrilloWriter.IotaForm(v) != v) ? "CAB-RESCORE-IOTAFORM"
                : x.RcvdRst.Length > 0 && x.RcvdExch.Length > 0 && x.RcvdExch[0] != x.RcvdRst ? "CAB-RESCORE-RSTDUP"
                : y.RcvdExch.Length + 1 == x.RcvdExch.Length && x.RcvdExch[^1] is "0" or "1" ? "CAB-RESCORE-TXID"
                : "CAB-RESCORE";
            res.P(code, $"log riletto: {sc2.Score} ({sc2.Formula}) ≠ {sc.Score} ({sc.Formula}); doppi {sc2.Dupes}/{sc.Dupes}; {FirstDiff(sorted, rl)}");
        }
    }

    /// <summary>Primo QSO che dopo la rilettura ha punti, doppio o moltiplicatori diversi.</summary>
    static (Qso?, Qso?) FirstDiffPair(List<Qso> a, List<Qso> b)
    {
        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
            if (a[i].Points != b[i].Points || a[i].IsDupe != b[i].IsDupe || !a[i].NewMults.SequenceEqual(b[i].NewMults)) return (a[i], b[i]);
        return (null, null);
    }

    static string FirstDiff(List<Qso> a, List<Qso> b)
    {
        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
            if (a[i].Points != b[i].Points || a[i].IsDupe != b[i].IsDupe || !a[i].NewMults.SequenceEqual(b[i].NewMults))
                return $"primo QSO diverso: {Fmt(a[i])} {a[i].Points}p [{string.Join(",", a[i].NewMults)}]{(a[i].IsDupe ? " D" : "")} → riletto {Fmt(b[i])} {b[i].Points}p [{string.Join(",", b[i].NewMults)}]{(b[i].IsDupe ? " D" : "")}";
        return "";
    }

    static List<string> Pad(IList<string> l, int n) { var r = l.ToList(); while (r.Count < n) r.Add("-"); return r; }

    // ------------------------------------------------------------------ ADIF
    static void CheckAdif(SimWorld w, ContestDefinition def, SimStation st, SimLog log, ScoreResult sc, SimResult res)
    {
        var text = AdifWriter.Write(st.Info, new AdifOptions { ContestId = def.Cabrillo }, log.Qsos);
        var back = AdifReader.Parse(text);
        if (back.Count != log.Qsos.Count) { res.P("ADIF-COUNT", $"{back.Count} record per {log.Qsos.Count} QSO"); return; }
        var sorted = log.Qsos.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).ToList();
        int mism = 0;
        for (int i = 0; i < sorted.Count; i++)
        {
            var a = sorted[i]; var b = back[i];
            var why = new List<string>();
            if (a.Call != b.Call) why.Add("call " + b.Call);
            if (a.Band != b.Band) why.Add("banda " + b.Band);
            if (a.Mode != b.Mode) why.Add("modo " + b.Mode);
            if (a.TimeUtc != b.TimeUtc) why.Add($"ora {b.TimeUtc:O}");
            if (Math.Abs(a.FreqKHz - b.FreqKHz) > 0.001) why.Add($"freq {b.FreqKHz}");
            if (a.SentRst != b.SentRst) why.Add("rst inviato " + b.SentRst);
            if (a.RcvdRst != b.RcvdRst) why.Add("rst ricevuto " + b.RcvdRst);
            if (a.SentExch != b.SentExch) why.Add("scambio inviato " + b.SentExch);
            if (a.SentNr != b.SentNr) why.Add("progressivo " + b.SentNr);
            var ea = Enumerable.Reverse(Enumerable.Reverse(a.RcvdExch).SkipWhile(x => x.Length == 0)).ToArray();
            if (!ea.SequenceEqual(b.RcvdExch)) why.Add($"ricevuto [{string.Join(" ", b.RcvdExch)}] ≠ [{string.Join(" ", a.RcvdExch)}]");
            if (why.Count == 0) continue;
            // RST ricevuto non in prima posizione: AdifReader lo rimette in testa (Adif.cs, RST_RCVD + SRX_STRING)
            bool rstDup = a.RcvdRst.Length > 0 && ea.Length > 0 && ea[0] != a.RcvdRst && b.RcvdExch.Length == ea.Length + 1 && b.RcvdExch[0] == a.RcvdRst;
            string code = rstDup ? "ADIF-RST-DUP" : a.Band != b.Band && !string.IsNullOrEmpty(a.Band) && AdifWriter.AdifBand(a.Band) == a.Band ? "ADIF-BAND" : "ADIF-ROUNDTRIP";
            if (mism++ < 2 || code != "ADIF-ROUNDTRIP") res.P(code, Fmt(a) + ": " + string.Join("; ", why));
        }
        var sc2 = new ScoringEngine(def, st.Clone(), w.Cty).Score(back, log.Qtcs);
        if (sc2.Score != sc.Score)
        {
            var (x, y) = FirstDiffPair(sorted, back);
            string code = x == null || y == null ? "ADIF-RESCORE" : x.Band != y.Band ? "ADIF-RESCORE-BAND"
                : x.RcvdRst.Length > 0 && x.RcvdExch.Length > 0 && x.RcvdExch[0] != x.RcvdRst ? "ADIF-RESCORE-RSTDUP" : "ADIF-RESCORE";
            res.P(code, $"log riletto: {sc2.Score} ≠ {sc.Score}; {FirstDiff(sorted, back)}");
        }
    }

    // ------------------------------------------------------------------ attivazione
    /// <summary>A metà log cambia parco: l'ADIF riletto deve dare gli stessi punti e doppi, e i file per i siti avere tutti i QSO buoni.</summary>
    static void CheckActivation(SimWorld w, ContestDefinition def, SimStation st, SimLog log, SimResult res)
    {
        const string first = "IT-1234, IFF-0001", then = "IT-5678, I/LO-001";
        var qsos = log.Qsos.OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).Select(SimGenerator.CloneInput).ToList();
        for (int i = 0; i < qsos.Count; i++) qsos[i].MyRefs = i < qsos.Count / 2 ? first : then;
        var sc = new ScoringEngine(def, st.Clone(), w.Cty).Score(qsos);
        var back = AdifReader.Parse(AdifWriter.Write(st.Info, new AdifOptions { OwnRefs = then }, qsos));
        if (back.Count != qsos.Count) { res.P("ATTIV-ADIF", $"{back.Count} record per {qsos.Count} QSO"); return; }
        var sc2 = new ScoringEngine(def, st.Clone(), w.Cty).Score(back);
        if (sc2.Score != sc.Score || sc2.Dupes != sc.Dupes) res.P("ATTIV-ADIF", $"log riletto: {sc2.Score} ≠ {sc.Score}; doppi {sc2.Dupes}/{sc.Dupes}; {FirstDiff(qsos, back)}");

        var (files, without) = ActivationFiles.Build(qsos, st.Info, then, "1.0");
        if (without.Count > 0) res.P("ATTIV-FILE", "senza file: " + string.Join("; ", without));
        foreach (var g in files.GroupBy(f => f.Ref))
        {
            int want = qsos.Count(q => Activation.Mine(q, then).Contains(g.Key)), got = g.Sum(f => f.Qsos + f.Left);
            if (got != want) res.P("ATTIV-FILE", $"{g.Key.Code}: {got} QSO nei file su {want}");
        }
        var pota = files.Where(f => f.Ref.Program == RefProgram.Pota).ToList();
        if (pota.Select(f => f.Ref.Code).Distinct().Count() != 2) res.P("ATTIV-FILE", $"{pota.Count} file POTA per due parchi");
        if (pota.Sum(f => f.Left) != sc.Dupes) res.P("ATTIV-FILE", $"POTA: {pota.Sum(f => f.Left)} lasciati fuori, {sc.Dupes} doppi nel log");
        var source = qsos.Select(q => (q.Call, q.Band, q.Mode, q.TimeUtc)).ToHashSet();
        foreach (var f in files)
        {
            bool csv = f.Ref.Program == RefProgram.Sota;
            var l = csv ? new List<Qso>() : AdifReader.Parse(f.Text);
            int n = csv ? f.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length : l.Count;
            if (n != f.Qsos) res.P("ATTIV-FILE", $"{f.FileName}: {n} righe per {f.Qsos} QSO");
            if (l.FirstOrDefault(q => !source.Contains((q.Call, q.Band, q.Mode, q.TimeUtc))) is { } odd) res.P("ATTIV-FILE", $"{f.FileName}: {Fmt(odd)} non è nel log");
        }
    }

    // ------------------------------------------------------------------ EDI
    static void CheckEdi(ContestDefinition def, SimStation st, SimLog log, ScoreResult sc, SimResult res)
    {
        var sorted = log.Qsos.OrderBy(q => q.TimeUtc).ToList();
        var o = new EdiOptions { TName = def.Name, StartDate = sorted[0].TimeUtc, EndDate = sorted[^1].TimeUtc, PSect = "SINGLE", PClub = st.Info.Club, RName = st.Info.Name, RCall = st.Info.Call, RAdr1 = st.Info.Address };
        var files = EdiWriter.WriteAll(st.Info, o, sorted);
        var bands = sorted.Select(q => q.Band).Distinct().ToList();
        if (files.Count != bands.Count) res.P("EDI-FILES", $"{files.Count} file per {bands.Count} bande");
        foreach (var (band, text) in files)
        {
            var lines = text.Split("\r\n").Where(l => l.Length > 0).ToList();
            if (lines[0] != "[REG1TEST;1]") res.P("EDI-HEADER", $"{band}: prima riga {lines[0]}");
            if (text.Any(c => c > 126 || (c < 32 && c != '\r' && c != '\n'))) res.P("EDI-ASCII", $"{band}: caratteri non ASCII 7 bit");
            string H(string k) => lines.FirstOrDefault(l => l.StartsWith(k + "="))?[(k.Length + 1)..] ?? "\u0000";
            foreach (var k in new[] { "TName", "TDate", "PCall", "PWWLo", "PExch", "PAdr1", "PSect", "PBand", "PClub", "RName", "RCall", "RHBBS", "MOpe1", "SPowe", "SAnte", "CQSOs", "CQSOP", "CWWLs", "CExcs", "CDXCs", "CToSc", "CODXC" })
                if (H(k) == "\u0000") res.P("EDI-HEADER", $"{band}: manca {k}=");
            foreach (var k in new[] { "TName", "TDate", "PCall", "PWWLo", "PSect", "PBand", "RCall" })
                if (H(k).Length == 0) res.P("EDI-HEADER", $"{band}: {k}= vuoto");
            if (!Regex.IsMatch(H("TDate"), @"^\d{8};\d{8}$")) res.P("EDI-HEADER", $"{band}: TDate={H("TDate")}");
            if (!(H("PWWLo").Length == 6 && YaContest.Core.Geo.Locator.IsValid(H("PWWLo")))) res.P("EDI-HEADER", $"{band}: PWWLo={H("PWWLo")}");
            if (!EdiBands.Contains(H("PBand"))) res.P("EDI-PBAND", $"banda {band}: PBand={H("PBand")} non è una banda EDI");
            int hdr = lines.FindIndex(l => l.StartsWith("[QSORecords;"));
            if (hdr < 0) { res.P("EDI-RECORDS", $"{band}: manca [QSORecords;n]"); continue; }
            int declared = int.Parse(Regex.Match(lines[hdr], @"\d+").Value);
            var recs = lines.Skip(hdr + 1).ToList();
            var bq = sorted.Where(q => q.Band == band).ToList();
            if (declared != recs.Count || recs.Count != bq.Count) res.P("EDI-RECORDS", $"{band}: dichiarati {declared}, righe {recs.Count}, QSO {bq.Count}");
            int nbad = 0; long pts = 0; int dupes = 0;
            for (int i = 0; i < recs.Count; i++)
            {
                var f = recs[i].Split(';');
                var why = new List<string>();
                if (f.Length != 15) why.Add($"{f.Length} campi invece di 15");
                else
                {
                    if (!Regex.IsMatch(f[0], @"^\d{6}$")) why.Add("data " + f[0]);
                    if (!Regex.IsMatch(f[1], @"^\d{4}$")) why.Add("ora " + f[1]);
                    if (f[2].Length == 0) why.Add("call vuoto");
                    if (!Regex.IsMatch(f[3], @"^\d$")) why.Add("modo " + f[3]);
                    if (f[9].Length > 0 && !YaContest.Core.Geo.Locator.IsValid(f[9])) why.Add("locatore " + f[9]);
                    if (!int.TryParse(f[10], out var p)) why.Add("punti " + f[10]); else if (f[14] != "D") pts += p;
                    if (f[14] == "D") dupes++;
                    if (i < bq.Count && bq[i].IsDupe != (f[14] == "D")) why.Add("flag doppio");
                }
                if (why.Count > 0 && nbad++ < 2) res.P("EDI-QSO", $"{band}: {string.Join(", ", why)} → {recs[i]}");
            }
            var engPts = sc.ByBand.FirstOrDefault(b => b.Band == band)?.Points ?? 0;
            var cqsop = long.Parse(H("CQSOP"));
            if (cqsop != pts) res.P("EDI-POINTS", $"{band}: CQSOP={cqsop} ≠ somma righe {pts}");
            if (cqsop != engPts) res.P("EDI-POINTS", $"{band}: CQSOP={cqsop} ≠ punti del motore {engPts}");
            var nvalid = bq.Count(q => !q.IsDupe);
            if (H("CQSOs") != $"{nvalid};1") res.P("EDI-HEADER", $"{band}: CQSOs={H("CQSOs")}, QSO validi {nvalid}");
        }
    }

    // ------------------------------------------------------------------ diario JSONL della sessione
    static void CheckJournal(SimWorld w, string file, ContestDefinition def, SimStation st, SimLog log, ScoreResult sc, string tmpDir, SimResult res)
    {
        var path = Path.Combine(tmpDir, $"{file}_{st.Info.Call.Replace('/', '_')}_{Guid.NewGuid():N}.jsonl");
        try
        {
            var s1 = new ContestSession(def, st.Clone(), w.Cty, path);
            var input = log.Qsos.OrderBy(q => q.TimeUtc).Select(SimGenerator.CloneInput).ToList();
            s1.AddRange(input);
            // la simulazione parte sempre il 19/12/2026: chi ha la gara quel giorno ha QSO dopo la fine, che nella sessione valgono 0
            var noQtc = new ScoringEngine(def, st.Clone(), w.Cty) { End = s1.Engine.End }.Score(input.Select(SimGenerator.CloneInput).ToList());
            if (s1.Score.Score != noQtc.Score) res.P("JOURNAL", $"punteggio della sessione {s1.Score.Score} ≠ {noQtc.Score}");
            // modifiche, cancellazioni, annullamenti e QTC, come al tavolo
            var r = new Random(SimGenerator.StableHash("j" + file + st.Label));
            var u = SimGenerator.CloneInput(s1.Log[r.Next(s1.Log.Count)]); u.Call += "X"; s1.Update(u); s1.Undo();
            var u2 = SimGenerator.CloneInput(s1.Log[r.Next(s1.Log.Count)]);
            if (u2.RcvdExch.Length > 0) u2.RcvdExch[^1] = u2.RcvdExch[^1] + "1";
            s1.Update(u2);
            var del = s1.Log[r.Next(s1.Log.Count)].Id; s1.Delete(del); s1.Undo();
            var del2 = s1.Log[r.Next(s1.Log.Count)].Id; s1.Delete(del2);
            var extra = SimGenerator.CloneInput(input[^1]); extra.TimeUtc = extra.TimeUtc.AddMinutes(2); extra.Call = "ZZ9ZZZ"; s1.Add(extra);
            foreach (var t in log.Qtcs.Take(25)) s1.AddQtc(new Qtc { TimeUtc = t.TimeUtc, Band = t.Band, Mode = t.Mode, ReceiverCall = t.ReceiverCall, SenderCall = t.SenderCall, Group = t.Group, QsoTime = t.QsoTime, QsoCall = t.QsoCall, QsoNr = t.QsoNr, Sent = t.Sent });
            // ultima riga troncata da un "crash": va ignorata alla riapertura
            File.AppendAllText(path, "{\"Op\":\"add\",\"Q\":{\"Id\":99999,\"Ca");
            var s2 = new ContestSession(def, st.Clone(), w.Cty, path);
            if (s2.Log.Count != s1.Log.Count) { res.P("JOURNAL", $"riaperto: {s2.Log.Count} QSO invece di {s1.Log.Count}"); return; }
            int mism = 0;
            for (int i = 0; i < s1.Log.Count; i++)
            {
                var a = s1.Log[i]; var b = s2.Log[i];
                string A(Qso q) => string.Join("|", q.Id, q.TimeUtc.ToString("O"), q.FreqKHz.ToString(CultureInfo.InvariantCulture), q.Band, q.Mode, q.Call, q.SentRst, q.SentExch, q.RcvdRst, string.Join(",", q.RcvdExch), q.SentNr, q.Operator, q.Radio, q.IsRun, q.Comment, q.Station);
                if (A(a) != A(b) && mism++ < 2) res.P("JOURNAL", $"QSO {i}: {A(b)} ≠ {A(a)}");
            }
            if (s2.Qtcs.Count != s1.Qtcs.Count) res.P("JOURNAL", $"QTC riaperti {s2.Qtcs.Count} ≠ {s1.Qtcs.Count}");
            if (s2.Score.Score != s1.Score.Score || s2.Score.Dupes != s1.Score.Dupes) res.P("JOURNAL", $"punteggio riaperto {s2.Score.Score} ≠ {s1.Score.Score}");
            // dopo la riapertura si continua a registrare: Id nuovi senza collisioni
            var more = SimGenerator.CloneInput(input[^1]); more.TimeUtc = more.TimeUtc.AddMinutes(3); more.Call = "ZZ8ZZZ";
            var added = s2.Add(more);
            if (s2.Log.Count(q => q.Id == added.Id) != 1) res.P("JOURNAL", $"Id {added.Id} duplicato dopo la riapertura");
            var s3 = new ContestSession(def, st.Clone(), w.Cty, path);
            if (s3.Log.Count != s2.Log.Count) res.P("JOURNAL", $"dopo un QSO aggiunto alla riapertura: {s3.Log.Count} QSO invece di {s2.Log.Count}");
        }
        finally { try { File.Delete(path); } catch { } }
    }
}
