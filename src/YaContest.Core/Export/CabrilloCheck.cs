// YA-CONTEST — GPL-3.0-or-later
// Controlli prima di mandare il Cabrillo: quello che il robot del contest segnala più spesso (scambi con un «-», zone a 00,
// QSO fuori orario, intestazione vuota) più le regole già controllate da RulesChecker. Sono avvisi: il file si salva comunque.
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

public static class CabrilloCheck
{
    /// <summary>Righe al massimo per uno stesso tipo di problema: le altre si contano soltanto.</summary>
    public const int MaxPerRule = 100;

    /// <summary>I problemi del log per come uscirebbe nel file: prima quelli dell'intestazione, poi i QSO in ordine di gravità e di tempo.</summary>
    /// <param name="o">Le opzioni con cui si scrive il file: gli scambi si guardano come verrebbero scritti.</param>
    /// <param name="category">Categoria scelta, in parole Cabrillo.</param>
    /// <param name="qtcs">QTC del WAE: quelli mandati si confrontano coi loro QSO.</param>
    public static List<EdiFinding> Check(ScoringEngine engine, StationInfo me, IReadOnlyList<Qso> log, CabrilloOptions o, string category, (DateTime Start, DateTime End)? period, IReadOnlyCollection<Qtc>? qtcs = null)
    {
        var def = engine.Def;
        var res = new List<EdiFinding>();
        void Head(EdiSeverity s, string text) => res.Add(new EdiFinding(s, "", null, "", text));
        void Row(EdiSeverity s, Qso q, string text, string rule) => res.Add(new EdiFinding(s, q.Band, q.TimeUtc, q.Call, text, q.Id, rule));

        // ---------------------------------------------------------------- intestazione
        if (me.Call.Trim().Length == 0) Head(EdiSeverity.Error, "Manca il nominativo della stazione.");
        if (me.Name.Trim().Length == 0) Head(EdiSeverity.Warning, "Manca il nome dell'operatore (NAME).");
        if (me.Email.Trim().Length == 0) Head(EdiSeverity.Warning, "Manca l'indirizzo e-mail (EMAIL): serve all'organizzatore per la conferma e per scriverti.");
        if (o.Location.Trim().Length == 0) Head(EdiSeverity.Warning, "Manca la sezione o lo stato (LOCATION) nei dati della stazione.");
        if (o.Category.Operator.StartsWith("MULTI", StringComparison.OrdinalIgnoreCase) && me.Operators.Trim().Length == 0)
            Head(EdiSeverity.Warning, "Categoria multi-operatore senza l'elenco degli operatori (OPERATORS).");
        if (PowerCheck.Warning(def, category, me.PowerW) is { } pw) Head(EdiSeverity.Warning, pw + ": controlla la potenza nei dati della stazione o la categoria.");
        var format = def.Rules?.Submission?.Format is { Length: > 0 } sf ? sf : def.LogFormat;
        if (format.Equals("edi", StringComparison.OrdinalIgnoreCase) || format.Equals("adif", StringComparison.OrdinalIgnoreCase))
            Head(EdiSeverity.Warning, $"Questo contest vuole il log in formato {format.ToUpperInvariant()}, non Cabrillo.");

        // dati della stazione che entrano nello scambio e non ci sono: mancherebbero in tutti i QSO
        var spec = engine.MyTypes.Select(t => def.Sent.GetValueOrDefault(t)).FirstOrDefault(l => l != null) ?? def.SentFor("*");
        var have = engine.SentExchangeParts(1, Mode.CW).Select(p => p.Kind).ToHashSet();
        foreach (var k in spec.Where(k => k != "memberOpt").Distinct())
            if (SentExchangeAudit.FieldName(k) is { } name && (!have.Contains(k) || k == "cqzone" && engine.Me.CqZone <= 0 || k == "ituzone" && engine.Me.ItuZone <= 0))
                Head(EdiSeverity.Error, $"Nei dati di questo contest manca un dato che si manda nello scambio: {name}.");

        // ---------------------------------------------------------------- QSO per QSO
        if (log.Count == 0) Head(EdiSeverity.Warning, "Il log è vuoto.");
        var sent = o.SentFields ?? (q => CabrilloWriter.DefaultSent(q, o));
        var rows = log.Where(q => !q.XQso).OrderBy(q => q.TimeUtc).ThenBy(q => q.Id).ToList();
        foreach (var q in rows)
        {
            if (q.Call.Trim().Length == 0) Row(EdiSeverity.Error, q, "QSO senza nominativo", "call");
            Sent(engine, q, sent(q), (s, t) => Row(s, q, t, "sent"));
            var f = engine.FieldsFor(q.Call, q.RcvdExch);
            var miss = f.Select((x, i) => (x, i)).Where(t => !t.x.Optional && q.Exch(t.i).Trim().Length == 0 && !(t.x.Kind == "rst" && q.RcvdRst.Length > 0)).Select(t => t.x.Label.Length > 0 ? t.x.Label : t.x.Id).ToList();
            if (miss.Count > 0) Row(EdiSeverity.Error, q, "Scambio ricevuto incompleto, manca: " + string.Join(", ", miss), "rcvd");
            if (def.Bands.Count > 0 && !def.Bands.Contains(q.Band, StringComparer.OrdinalIgnoreCase)) Row(EdiSeverity.Warning, q, $"Banda non prevista dal contest: {(q.Band.Length > 0 ? q.Band : "nessuna")}", "band");
            else if (q.FreqKHz > 0 && (q.FreqKHz < 30000 || o.ExactVhfFrequency) && Band.FromKHz(q.FreqKHz)?.Name != q.Band)
                Row(EdiSeverity.Error, q, FormattableString.Invariant($"La frequenza {q.FreqKHz:0.#} kHz non è nella banda {q.Band}: nel file esce la frequenza"), "freq");
            if (!ModeAllowed(def, q.Mode)) Row(EdiSeverity.Warning, q, $"Modo non previsto dal contest: {q.Mode}", "mode");
        }

        // ---------------------------------------------------------------- QTC mandati e poi corretti nel log
        if (qtcs is { Count: > 0 })
        {
            var link = new QtcLink(log);
            foreach (var t in qtcs.OrderBy(t => t.TimeUtc))
                if (link.Difference(engine, t) is { } d) res.Add(new EdiFinding(EdiSeverity.Warning, t.Band, t.TimeUtc, t.ReceiverCall, $"QTC {t.Group}: {d}. Nel file resta com'è stato mandato", link.QsoOf(t)?.Id, "qtc"));
        }

        // ---------------------------------------------------------------- periodo di gara
        if (period is { } p)
        {
            var outside = rows.Where(q => (q.TimeUtc < p.Start || q.TimeUtc >= p.End) && ContestRounds.For(engine.Def, q) == null).ToList();   // le altre bande hanno la loro tornata
            if (outside.Count * 2 > rows.Count) Head(EdiSeverity.Warning, $"{outside.Count} QSO su {rows.Count} sono fuori dal periodo {p.Start:dd/MM/yyyy HH:mm}–{p.End:dd/MM HH:mm} UTC: controlla le date e l'inizio del contest (Ore di attività e pause).");
            else foreach (var q in outside) Row(EdiSeverity.Warning, q, $"Fuori dal periodo di gara ({p.Start:dd/MM HH:mm}–{p.End:dd/MM HH:mm} UTC)", "time");
        }
        else if (rows.Count > 0) Head(EdiSeverity.Info, "La definizione del contest non dà inizio e durata: non si può controllare se ci sono QSO fuori orario.");

        // ---------------------------------------------------------------- scambio inviato di prima e regolamento
        foreach (var s in SentExchangeAudit.Find(engine, rows)) Head(EdiSeverity.Warning, $"Scambio inviato diverso dai dati di adesso — {s}.");
        foreach (var n in RulesChecker.Notes(engine, log, category, period?.End, period?.Start))
        {
            if (n.IsSubmission || n.Text.Contains("fuori dall'orario del contest", StringComparison.Ordinal)) continue;   // già detti qui sopra
            var sev = n.Warn ? EdiSeverity.Warning : EdiSeverity.Info;
            if (n.Qsos is { Count: > 0 } l && n.Warn) foreach (var q in l) Row(sev, q, n.Each, n.Each);
            else Head(sev, n.Text);
        }
        return Cap(res);
    }

    static void Sent(ScoringEngine engine, Qso q, IList<string> written, Action<EdiSeverity, string> add)
    {
        if (written.Count == 0) { add(EdiSeverity.Error, "Manca lo scambio inviato"); return; }
        // nella riga di una stazione del multi-op con un altro nominativo lo scambio può essere diverso: si guarda solo se c'è
        if (q.Station.Length > 0 && !q.Station.Equals(engine.Me.Call, StringComparison.OrdinalIgnoreCase)) return;
        var parts = engine.SentExchangeParts(Math.Max(1, q.SentNr), q.Mode);
        if (written.Count < parts.Count) { add(EdiSeverity.Error, $"Scambio inviato incompleto: «{string.Join(" ", written)}», di regola è «{string.Join(" ", parts.Select(p => p.Text))}»"); return; }
        for (int i = 0; i < parts.Count; i++)
            if (parts[i].Kind is "cqzone" or "ituzone" or "serial" && int.TryParse(written[i], out var n) && n == 0)
                add(EdiSeverity.Error, parts[i].Kind == "serial" ? "Progressivo inviato 000" : $"{SentExchangeAudit.FieldName(parts[i].Kind)} inviata 00");
    }

    static bool ModeAllowed(ContestDefinition def, Mode m)
    {
        if (def.Modes.Count == 0) return true;
        bool Has(string x) => def.Modes.Contains(x, StringComparer.OrdinalIgnoreCase);
        return Has(m.ToString()) || m is Mode.AM or Mode.FM && Has("SSB") || m is not (Mode.CW or Mode.SSB or Mode.AM or Mode.FM) && Has("DIGI");
    }

    static List<EdiFinding> Cap(List<EdiFinding> all)
    {
        var res = all.Where(f => f.QsoId == null).OrderBy(f => f.Severity).ToList();
        foreach (var g in all.Where(f => f.QsoId != null).GroupBy(f => (f.Severity, f.Rule)).OrderBy(g => g.Key.Severity))
        {
            res.AddRange(g.Take(MaxPerRule));
            if (g.Count() > MaxPerRule) res.Add(new EdiFinding(g.Key.Severity, "", null, "", $"…e altri {g.Count() - MaxPerRule} QSO con lo stesso problema: {g.First().Message}"));
        }
        return res;
    }
}
