// YA-CONTEST — GPL-3.0-or-later
// Controlli del regolamento sul log intero (ContestRules, docs/REGOLE-SCHEMA.md): ore di attività e pause,
// regola dei 10 minuti e cambi di banda, progressivi che crescono, QSO non ammessi, segmenti, scadenza d'invio.
// Sono avvisi per l'operatore: il log resta com'è e lo giudica il log checker dell'organizzatore.
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Core.Contest;

/// <summary>Una riga del controllo: testo, se è un avviso (o solo un'informazione), i QSO che riguarda e cosa dire accanto a ciascuno.</summary>
public sealed record RuleNote(string Text, bool Warn = false, IReadOnlyList<Qso>? Qsos = null, string Each = "", bool IsSubmission = false);

public static class RulesChecker
{
    /// <summary>Categoria del regolamento che corrisponde alla categoria Cabrillo scelta (es. "SINGLE-OP ALL HIGH").</summary>
    /// <param name="myTypes">Tipi della mia stazione: si scartano le categorie riservate ad altri (<see cref="CategoryRule.For"/>). Null = tutte.</param>
    public static CategoryRule? MatchCategory(ContestDefinition def, string cabrilloCategory, IReadOnlyCollection<string>? myTypes = null)
    {
        if (def.Rules?.Categories is not { Count: > 0 } cats) return null;
        if (myTypes != null) cats = cats.Where(c => string.IsNullOrEmpty(c.For) || (c.For[0] == '!' ? !myTypes.Contains(c.For[1..]) : myTypes.Contains(c.For))).ToList();
        if (cats.Count == 0) return null;
        var words = cabrilloCategory.ToUpperInvariant().Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        bool Says(string? f) => !string.IsNullOrEmpty(f) && f.ToUpperInvariant().Split('|').Any(words.Contains);
        // voci di cui la categoria scelta non dice niente di noto al regolamento («SINGLE-OP 20M HIGH» dove c'è solo ALL): non sono contro chi ha operatore e potenza giusti
        bool txSilent = !cats.Any(c => Says(c.Transmitter)), asSilent = !cats.Any(c => Says(c.Assisted)), bandSilent = !cats.Any(c => Says(c.Band)), modeSilent = !cats.Any(c => Says(c.Mode));
        int Score(CategoryRule c, bool strict)
        {
            int n = 0; strict |= !Says(c.Operator) || !string.IsNullOrEmpty(c.Power) && !Says(c.Power);
            foreach (var (f, silent) in new[] { (c.Operator, false), (c.Transmitter, txSilent), (c.Power, false), (c.Assisted, asSilent), (c.Band, bandSilent), (c.Mode, modeSilent), (c.Overlay, false), (c.Station, false), (c.Time, false) })
            {
                if (string.IsNullOrEmpty(f)) continue;
                if (Says(f)) n += 2; else if (strict || !silent) n -= 1;
            }
            // categorie a tempo senza CATEGORY-TIME nella definizione («12 ore», con il solo limite): «12-HOURS» le indica lo stesso
            if (string.IsNullOrEmpty(c.Time) && c.MaxOperatingHours is double h && (words.Contains($"{h:0}-HOURS") || words.Contains($"{h:0}H"))) n += 2;
            if (words.Contains(c.Id.ToUpperInvariant())) n += 5;
            // sezioni con spazi nel nome (robot HRS: «Single 144 HP»): conta la stringa intera
            else if (c.Id.Contains(' ') && (" " + cabrilloCategory.ToUpperInvariant() + " ").Contains(" " + c.Id.ToUpperInvariant() + " ")) n += 5;
            return n;
        }
        // chi dice di meno non vince solo perché ha meno voci che mancano (un overlay col solo operatore toglieva le ore all'ARRL RTTY)
        return cats.Where(c => Score(c, true) > 0 || Says(c.Power) && Score(c, false) > 0 || words.Contains(c.Id.ToUpperInvariant()))
            .OrderByDescending(c => Score(c, false)).ThenByDescending(c => Score(c, true)).FirstOrDefault();
    }

    /// <summary>Ore d'orologio che contano nella categoria scelta (null = tutte).</summary>
    public static int? BestClockHours(ContestDefinition def, string? cabrilloCategory) =>
        def.Rules?.Categories.Any(c => c.BestClockHours != null) == true ? MatchCategory(def, cabrilloCategory ?? "")?.BestClockHours : null;

    /// <summary>
    /// Tempo di attività: i QSO separati da pause più corte di <paramref name="minOffMinutes"/> sono attività continua
    /// (ogni QSO conta almeno un minuto); restituisce le ore di attività e le pause valide.
    /// </summary>
    public static (double Hours, List<(DateTime From, DateTime To)> Breaks) OperatingTime(IReadOnlyList<Qso> log, int minOffMinutes)
    {
        var t = log.Select(q => q.TimeUtc).OrderBy(x => x).ToList();
        var breaks = new List<(DateTime, DateTime)>();
        if (t.Count == 0) return (0, breaks);
        double minutes = 1;
        for (int i = 1; i < t.Count; i++)
        {
            var gap = (t[i] - t[i - 1]).TotalMinutes;
            if (minOffMinutes > 0 && gap >= minOffMinutes) { breaks.Add((t[i - 1], t[i])); minutes += 1; }
            else minutes += Math.Max(gap, 0);
        }
        return (minutes / 60.0, breaks);
    }

    /// <summary>I QSO di ogni trasmettitore, in ordine di tempo: run e mult, TX1 e TX2 hanno tempi e cambi di banda ciascuno per conto suo.</summary>
    static IEnumerable<IGrouping<int, Qso>> PerTx(IEnumerable<Qso> log, InterlockRules? rules) => log.OrderBy(q => q.TimeUtc).GroupBy(q => rules?.TxGroupOf(q.Radio) ?? 1);

    /// <summary>Stessa banda, e stesso modo dove la definizione conta anche i cambi di modo (EUHFC, IARU HF multi, LZ DX multi).</summary>
    static bool SameSlot(Qso a, Qso b, InterlockRules? rules) => a.Band == b.Band && (rules?.ModeIsChange != true || InterlockEngine.SameMode(a.Mode, b.Mode));

    /// <summary>Violazioni della regola dei 10 minuti: QSO su un'altra banda prima di 10 minuti dal primo QSO sulla banda corrente.</summary>
    /// <param name="rules">Regole della categoria (trasmettitori, minuti, stazione mult libera); null = un solo trasmettitore e 10 minuti.</param>
    public static List<Qso> TenMinuteViolations(IReadOnlyList<Qso> log, InterlockRules? rules = null)
    {
        var bad = new List<Qso>();
        var min = rules?.MinTimeOnBand ?? TimeSpan.FromMinutes(10);
        foreach (var tx in PerTx(log, rules))
        {
            if (rules is { MinTimeAppliesToMult: false } && rules.RoleOf(tx.Key) == TxRole.Mult) continue;
            Qso? first = null;   // primo QSO sulla banda corrente
            foreach (var q in tx)
            {
                if (first != null && SameSlot(first, q, rules)) continue;
                if (first != null && q.TimeUtc - first.TimeUtc < min) bad.Add(q);
                else first = q;
            }
        }
        return bad.OrderBy(q => q.TimeUtc).ToList();
    }

    /// <summary>Ore d'orologio in cui un trasmettitore ha più cambi di banda di <paramref name="max"/>; banda e modo cambiati insieme sono un cambio solo.</summary>
    public static List<(DateTime Hour, int Changes, int Tx)> BandChangesOver(IReadOnlyList<Qso> log, int max, InterlockRules? rules = null)
    {
        var perHour = new Dictionary<(DateTime Hour, int Tx), int>();
        foreach (var tx in PerTx(log, rules))
        {
            Qso? prev = null;
            foreach (var q in tx)
            {
                if (prev != null && !SameSlot(prev, q, rules))
                {
                    var k = (new DateTime(q.TimeUtc.Year, q.TimeUtc.Month, q.TimeUtc.Day, q.TimeUtc.Hour, 0, 0, DateTimeKind.Utc), tx.Key);
                    perHour[k] = perHour.GetValueOrDefault(k) + 1;
                }
                prev = q;
            }
        }
        return perHour.Where(k => k.Value > max).OrderBy(k => k.Key).Select(k => (k.Key.Hour, k.Value, k.Key.Tx)).ToList();
    }

    /// <summary>Progressivi ricevuti che non crescono, per nominativo. <paramref name="serialIndex"/> dà la posizione del
    /// progressivo nello scambio ricevuto (dal campo di tipo «serial»); senza, il primo numero che non sia un RST.</summary>
    /// <summary>Singolo operatore: QSO in cui si torna a una banda dopo un QSO su un'altra, tutto entro lo stesso minuto (A, B, A):
    /// segno di trasmissione su due bande in contemporanea. Un solo cambio di banda nel minuto è normale.</summary>
    public static List<Qso> SingleOpOverlaps(IReadOnlyList<Qso> log)
    {
        var q = log.OrderBy(x => x.TimeUtc).ToList();
        var bad = new List<Qso>();
        for (int i = 2; i < q.Count; i++)
            if (q[i].Band == q[i - 2].Band && q[i - 1].Band != q[i].Band && (q[i].TimeUtc - q[i - 2].TimeUtc).TotalSeconds < 60) bad.Add(q[i]);
        return bad;
    }

    public static List<Qso> SerialNotIncreasing(IReadOnlyList<Qso> log, Func<Qso, int>? serialIndex = null, bool perBand = false)
    {
        var bad = new List<Qso>();
        var last = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in log.OrderBy(q => q.TimeUtc))
        {
            int? nr = null;
            var i = serialIndex?.Invoke(q) ?? -1;
            if (i >= 0) { if (i < q.RcvdExch.Length && int.TryParse(q.RcvdExch[i], out var v)) nr = v; }
            else nr = q.RcvdExch.Where(e => !IsRst(e)).Select(e => int.TryParse(e, out var v) ? v : (int?)null).FirstOrDefault(v => v != null);
            if (nr is not int n) continue;
            // VHF e oltre: il progressivo riparte da 001 su ogni banda, quindi si confronta per stazione e banda
            var key = perBand ? q.Call + "|" + q.Band : q.Call;
            if (last.TryGetValue(key, out var prev) && n <= prev) bad.Add(q);
            last[key] = n;
        }
        return bad;
    }

    static bool IsRst(string? e) => e != null && (e.Length == 2 || e.Length == 3) && e[0] >= '1' && e[0] <= '5' && e[1] >= '1' && e[1] <= '9' && (e.Length == 2 || e[2] >= '1' && e[2] <= '9');

    /// <summary>
    /// Potenza mandata nello scambio (campo «power», come registrato nello scambio inviato di ogni QSO; senza QSO quella dei
    /// dati della stazione) sopra <paramref name="maxW"/>: il valore più alto e quanti QSO; null se va bene o se il
    /// contest non fa mandare la potenza. «KW»/«K» valgono 1000 W, «1K5» 1500 W.
    /// </summary>
    public static (string Text, int Count)? SentPowerOver(ScoringEngine engine, IReadOnlyList<Qso> log, double maxW)
    {
        int idx = engine.SentExchangeParts(1, Mode.CW).FindIndex(p => p.Kind == "power");
        if (idx < 0) return null;
        var vals = new List<(string Text, double W)>();
        foreach (var q in log)
        {
            var t = (q.SentExch ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (idx < t.Length && ParsePower(t[idx]) is double w) vals.Add((t[idx].ToUpperInvariant(), w));
        }
        if (log.Count == 0 || vals.Count == 0)
        {
            var me = engine.SentExchangeParts(1, Mode.CW)[idx].Text;
            if (ParsePower(me) is double w0) vals.Add((me, w0));
        }
        var bad = vals.Where(v => v.W > maxW + 1e-9).ToList();
        if (bad.Count == 0) return null;
        var top = bad.OrderByDescending(v => v.W).First();
        return (top.Text, log.Count == 0 ? 0 : bad.Count);
    }

    /// <summary>Potenza scritta nello scambio in watt: «100», «1500», «KW»/«K» = 1000, «1K5» = 1500; null se non si legge.</summary>
    public static double? ParsePower(string? s)
    {
        s = (s ?? "").Trim().ToUpperInvariant().Replace('T', '0').Replace('O', '0').Replace('N', '9');
        if (s.EndsWith("W") && s.Length > 1 && char.IsDigit(s[0])) s = s[..^1];
        if (double.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var w)) return w;
        if (s is "K" or "KW") return 1000;
        var m = System.Text.RegularExpressions.Regex.Match(s, @"^(\d+)K(\d*)$");
        if (m.Success) return int.Parse(m.Groups[1].Value) * 1000 + (m.Groups[2].Value.Length > 0 ? int.Parse(m.Groups[2].Value) * Math.Pow(10, 3 - m.Groups[2].Value.Length) : 0);
        return null;
    }

    /// <summary>Tutti gli avvisi del regolamento sul log, in testo per l'operatore.</summary>
    public static List<string> Check(ScoringEngine engine, IReadOnlyList<Qso> log, string cabrilloCategory, DateTime? contestEndUtc = null) =>
        Notes(engine, log, cabrilloCategory, contestEndUtc).Select(n => n.Text).ToList();

    /// <summary>Gli stessi avvisi di <see cref="Check"/>, ciascuno coi QSO che riguarda.</summary>
    /// <param name="contestStartUtc">Inizio del contest, se noto; altrimenti stimato dal primo QSO.</param>
    public static List<RuleNote> Notes(ScoringEngine engine, IReadOnlyList<Qso> log, string cabrilloCategory, DateTime? contestEndUtc = null, DateTime? contestStartUtc = null)
    {
        var def = engine.Def;
        var r = def.Rules;
        var msgs = new List<RuleNote>();
        void Add(string text, bool warn = false, IEnumerable<Qso>? qsos = null, string each = "") => msgs.Add(new RuleNote(text, warn, qsos?.ToList(), each));
        if (r == null) { Add("Questo contest non ha ancora il regolamento completo nella definizione: si controllano solo punti e doppi."); return msgs; }
        var valid = log.Where(q => q.Counts).ToList();
        int xq = log.Count(q => q.XQso);
        if (xq > 0) Add($"{xq} QSO segnati «Non contare»: 0 punti, nel Cabrillo escono come X-QSO.");
        var cat = MatchCategory(def, cabrilloCategory);
        if (r.Categories.Count > 0)
            Add(cat != null ? $"Categoria: {cat.Label} ({cat.Id})." : $"La categoria «{cabrilloCategory}» non corrisponde a nessuna di questo contest: " + string.Join(", ", r.Categories.Select(c => c.Label)) + ".", cat == null);

        // potenza inviata nello scambio (ARRL DX da fuori W/VE) oltre il massimo della categoria dichiarata
        if (cat?.PowerMaxW is double maxW && SentPowerOver(engine, valid, maxW) is { } pw)
            Add($"Potenza inviata {pw.Text} W, categoria {cat.Power ?? cat.Id} (max {maxW:0.#} W): controlla la potenza nei dati della stazione o la categoria ({pw.Count} QSO).", true);

        // QSO non ammessi e fuori segmento
        var forb = valid.Select(q => (q, why: engine.ForbiddenReason(q))).Where(t => t.why != null).ToList();
        foreach (var g in forb.GroupBy(t => t.why)) Add($"{g.Count()} QSO non ammessi: {g.Key} (es. {string.Join(", ", g.Take(5).Select(t => t.q.Call))}).", true, g.Select(t => t.q), $"QSO non ammesso: {g.Key}");
        foreach (var g in valid.Select(q => (q, why: engine.CautionFor(q))).Where(t => t.why != null).GroupBy(t => t.why))
            Add($"{g.Count()} QSO da controllare: {g.Key} (es. {string.Join(", ", g.Take(5).Select(t => t.q.Call))}).", true, g.Select(t => t.q), $"Da controllare: {g.Key}");
        foreach (var g in valid.Select(q => (q, why: engine.BandWarning(q.Band))).Where(t => t.why != null).GroupBy(t => t.why))
            Add($"{g.Count()} QSO: {g.Key} (es. {string.Join(", ", g.Take(5).Select(t => t.q.Call))}).", true, g.Select(t => t.q), g.Key!);
        if (valid.Where(q => engine.LateWarning(q) != null).ToList() is { Count: > 0 } late)
            Add($"{late.Count} QSO dopo la fine della gara: 0 punti (es. {string.Join(", ", late.Take(5).Select(q => $"{q.TimeUtc:HHmm} {q.Call}"))}).", true, late, "QSO dopo la fine della gara: 0 punti");
        var segs = valid.Select(q => (q, why: engine.SegmentWarning(q))).Where(t => t.why != null).ToList();
        foreach (var g in segs.GroupBy(t => t.why)) Add($"{g.Count()} QSO fuori segmento: {g.Key}.", true, g.Select(t => t.q), $"Fuori segmento: {g.Key}");

        // tempi: ore di attività e pause col metodo a minuti dei log checker (OperatingTimeCalc)
        var split = ContestRounds.Split(def, cabrilloCategory, log, contestStartUtc);
        bool perBand = split.Select(p => p.Limits.PerBand && p.Qsos.Count > 0 ? p.Qsos[0].Band : "").Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1;
        foreach (var (lim, roundStart, part) in split)
        if ((lim.HasHourLimit || lim.MinOffFromRules || lim.MaxOperatingPeriods != null) && log.Count > 0)
        {
            var now = contestEndUtc ?? log.Max(q => q.TimeUtc).AddDays(30);
            lim.TenMinuteRule = false; lim.MaxBandChangesPerHour = null;   // regola dei 10 minuti e cambi di banda: più sotto
            var rep = OperatingTimeCalc.Compute(lim, part, null, null, now, roundStart);
            var on = perBand ? AmpBandPolicy.Label(part[0].Band) + ": " : "";
            Add(on + $"Attività: {TimeReport.Hm(rep.OnMinutes)} ore" + (lim.HasHourLimit ? $" su {lim.MaxOperatingHours:0.#} ammesse" : "")
                + $", {rep.CountedOffPeriods} pause di almeno {lim.MinOffMinutes} minuti" + (rep.OnPeriods.Count > 1 ? $", {rep.OnPeriods.Count} periodi di attività" : "") + ".");
            foreach (var w in rep.Warnings) Add(on + w, true);
        }

        // bande con sessioni a tempo e pausa obbligatoria (CQ Bande Basse: 160 m)
        foreach (var bs in r.Timing?.BandSessions ?? new())
        {
            var bad = BandSessionStatus.Compute(bs, log, DateTime.MaxValue).Violations;
            Add(bad.Count == 0 ? $"{bs.Band} m: sessioni di {bs.MaxMinutes} minuti e pause di {bs.PauseMinutes} rispettate."
                : $"{bs.Band} m: {bad.Count} QSO durante la pausa obbligatoria di {bs.PauseMinutes} minuti (es. {string.Join(", ", bad.Take(5).Select(q => $"{q.TimeUtc:HHmm} {q.Call}"))}).", bad.Count > 0, bad, $"QSO durante la pausa obbligatoria di {bs.PauseMinutes} minuti in {bs.Band} m");
        }

        // overlay con limite di ore dichiarato (Classic del CQ WW e del CQ WPX): punteggio delle sole ore che contano
        if (OverlayScore.Compute(engine, log, cabrilloCategory) is { } ov) Add(ov.Text() + ".");

        // singolo operatore nei contest VHF e oltre: una banda alla volta, fa fede l'orario del log
        if ((cat?.Operator ?? (cabrilloCategory.Contains("SINGLE-OP", StringComparison.OrdinalIgnoreCase) ? "SINGLE-OP" : null)) == "SINGLE-OP" && def.Distance != null && def.Bands.Count > 1)
        {
            var par = SingleOpOverlaps(valid);
            if (par.Count > 0) Add($"Singolo operatore: {par.Count} QSO che si alternano fra due bande nello stesso minuto, come se si trasmettesse su due bande insieme (es. {string.Join(", ", par.Take(5).Select(q => $"{q.TimeUtc:HHmm} {q.Band} {q.Call}"))}). Il singolo operatore può cambiare banda quando vuole, ma una banda alla volta.", true, par, "Due bande alternate nello stesso minuto: il singolo operatore trasmette su una banda alla volta");
        }

        // tempi sulla banda e cambi di banda, per trasmettitore (run e mult, TX1 e TX2)
        var tx = cat == null ? null : InterlockDefinition.For(def, cabrilloCategory, cat);
        if (tx != null && tx.MinTimeOnBand > TimeSpan.Zero)
        {
            var ten = TenMinuteViolations(valid, tx);
            var rule = $"Regola dei {tx.MinTimeOnBand.TotalMinutes:0} minuti";
            Add(ten.Count == 0 ? rule + " rispettata." : $"{rule}: {ten.Count} QSO su un'altra banda{(tx.ModeIsChange ? " o in un altro modo" : "")} prima dei {tx.MinTimeOnBand.TotalMinutes:0} minuti (es. {string.Join(", ", ten.Take(5).Select(q => $"{q.TimeUtc:HHmm} {q.Band} {q.Call}"))}).", ten.Count > 0, ten, rule + $": cambio di banda{(tx.ModeIsChange ? " o di modo" : "")} troppo presto");
        }
        if (tx != null && tx.MaxBandChangesPerClockHour is > 0 and var mx)
        {
            var over = BandChangesOver(valid, mx, tx);
            var what = tx.ModeIsChange ? "di banda e di modo" : "di banda";
            Add(over.Count == 0 ? $"Cambi {what} entro {mx} all'ora." : $"Più di {mx} cambi {what} in {over.Count} ore (es. {string.Join(", ", over.Take(4).Select(o => $"{o.Hour:dd HH}h{(tx.LogsTransmitter ? $" TX{o.Tx}" : "")}: {o.Changes}"))}).", over.Count > 0);
        }

        // scambio
        if (r.Checks?.SerialIncreasing == true)
        {
            // per banda anche se lo è solo in certe categorie: quella del corrispondente non si sa (un M/M del CQ WPX riparte da 001 su ogni banda)
            var ser = SerialNotIncreasing(valid, q => engine.FieldsFor(q.Call, q.RcvdExch).ToList().FindIndex(f => f.Kind == "serial"), perBand: def.IsSerialPerBand || r.Categories.Any(c => c.SerialPerBand == true));
            if (ser.Count > 0) Add($"{ser.Count} progressivi ricevuti che non crescono rispetto al QSO prima con la stessa stazione (es. {string.Join(", ", ser.Take(5).Select(q => q.Call))}).", true, ser, "Il progressivo ricevuto non cresce rispetto al QSO prima con la stessa stazione");
        }

        if (r.Checks?.MixedExchange == true)
        {
            var mix = valid.Where(q => engine.MixedExchangeWarning(q) != null).ToList();
            if (mix.Count > 0) Add($"{mix.Count} QSO con lo scambio dell'altro tipo (DX con una sigla al posto del progressivo, W/VE/XE con un numero al posto dello stato), accettati come scritti (es. {string.Join(", ", mix.Take(5).Select(q => q.Call + " " + string.Join(" ", q.RcvdExch)))}).", false, mix, "Scambio dell'altro tipo, accettato come scritto");
        }

        // invio del log
        if (r.Submission is { } sub)
        {
            var when = sub.DeadlineDays is int d && contestEndUtc is DateTime end ? $" entro il {end.AddDays(d):dd/MM/yyyy}" : sub.DeadlineDays is int d2 ? $" entro {d2} giorni dalla fine" : "";
            msgs.Add(new RuleNote($"Invio del log ({sub.Format.ToUpperInvariant()}): {sub.Method} {sub.Address}{when}." + (sub.Notes.Length > 0 ? " " + sub.Notes : ""), IsSubmission: true));
        }
        return msgs;
    }
}
