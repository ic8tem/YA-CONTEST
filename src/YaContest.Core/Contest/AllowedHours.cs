// YA-CONTEST — GPL-3.0-or-later
// Ore ammesse superate in HF: accanto al totale il punteggio dei soli QSO fatti entro le ore che il regolamento permette alla
// categoria (CQ WPX: 36 su 48). Ore, pause minime e numero di pause sono quelli di OperatingTimeCalc. I QSO restano tutti nel log e nel
// Cabrillo: quale punteggio dichiarare lo sceglie l'operatore. Che cosa succede ai QSO in più si dice solo dove è scritto («overHours»).
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class AllowedHours
{
    public double MaxHours { get; init; }
    public int MinOffMinutes { get; init; }
    /// <summary>La pausa minima è scritta nel regolamento (falso = 30 minuti di serie).</summary>
    public bool MinOffFromRules { get; init; }
    public bool Provisional { get; init; }
    /// <summary>Il regolamento dice che contano solo le prime ore; falso = non si sa.</summary>
    public bool FirstHoursCount { get; init; }
    /// <summary>Minuti di attività di tutto il log.</summary>
    public int OnMinutes { get; init; }
    /// <summary>Fine delle ore ammesse (fine del minuto in cui si arriva al limite).</summary>
    public DateTime CutoffUtc { get; init; }
    /// <summary>Fine della gara: i QSO fatti dopo sono fuori orario, non oltre le ore, e li giudica il motore.</summary>
    public DateTime EndUtc { get; init; }
    /// <summary>QSO (doppi compresi) e QTC fatti oltre le ore ammesse.</summary>
    public int ExcludedQsos { get; init; }
    public int ExcludedQtcs { get; init; }
    /// <summary>Punteggio dei soli QSO entro le ore ammesse, con tutte le bande e tutti i modi.</summary>
    public ScoreResult Score { get; private set; } = new();

    int _kept, _keptQtcs;

    bool In(DateTime t) => t < CutoffUtc || t >= EndUtc;
    public List<Qso> Keep(IEnumerable<Qso> log) => log.Where(q => In(q.TimeUtc)).ToList();
    public List<Qtc> Keep(IEnumerable<Qtc> qtcs) => qtcs.Where(t => In(t.TimeUtc)).ToList();

    /// <summary>
    /// Il limite superato, senza punteggio; null se la categoria non ha un limite, se non è superato, se il motore taglia già da sé
    /// («countFirstHours»), se conta un blocco scelto dall'operatore (PODXS), nei check log, nei contest a tornate e in VHF.
    /// </summary>
    static AllowedHours? Find(ScoringEngine engine, IReadOnlyList<Qso> log, IReadOnlyCollection<Qtc> qtcs, string category, DateTime? startOverrideUtc)
    {
        var def = engine.Def;
        if (log.Count == 0 || def.IsStationLog || ContestRounds.Any(def) || !def.Bands.Any(b => Band.FromName(b)?.LowKHz < 30000)) return null;
        var cat = WithoutHourOverlay(def, category, engine.MyTypes);
        if (cat.Contains("CHECKLOG", StringComparison.OrdinalIgnoreCase)) return null;
        var lim = TimeLimits.For(def, cat, null, engine.MyTypes);
        if (!lim.HasHourLimit || lim.CountFirst || lim.OverHours == "block") return null;
        // un multi che somiglia di più a una categoria singola: il limite di quella non è il suo
        if (RulesChecker.MatchCategory(def, cat, engine.MyTypes) is { MaxOperatingHours: not null, Operator: { Length: > 0 } op } && IsMulti(op) != IsMulti(cat)) return null;
        var times = qtcs.Select(t => t.TimeUtc).ToList();
        DateTime first = log.Min(q => q.TimeUtc), last = log.Max(q => q.TimeUtc);
        if (times.Count > 0) { if (times.Min() is var a && a < first) first = a; if (times.Max() is var b && b > last) last = b; }
        // log più corto delle ore ammesse: non c'è niente da contare (i minuti di calendario aggiungono al massimo una pausa corta per parte)
        if ((last - first).TotalMinutes + 2 * lim.MinOffMinutes + 1 < lim.MaxOperatingHours!.Value * 60) return null;
        lim.TenMinuteRule = false; lim.MaxBandChangesPerHour = null;
        // i QSO di prova della sera prima non spostano l'inizio; a gara aperta conta dove stanno i QSO, non l'ora di adesso
        var start = startOverrideUtc ?? ContestPeriod.Find(def, cat, log)?.Start;
        var rep = OperatingTimeCalc.Compute(lim, log, times, null, last.AddDays(30), start);
        if (rep.LimitReachedAtUtc is not DateTime cut) return null;
        bool Over(DateTime t) => t >= cut && t < rep.EndUtc;
        int over = log.Count(q => Over(q.TimeUtc)), overQtc = times.Count(Over);
        if (over + overQtc == 0) return null;
        return new AllowedHours
        {
            MaxHours = lim.MaxOperatingHours.Value, MinOffMinutes = lim.MinOffMinutes, MinOffFromRules = lim.MinOffFromRules, Provisional = lim.Provisional,
            FirstHoursCount = lim.OverHours == "first", OnMinutes = rep.OnMinutes, CutoffUtc = cut, EndUtc = rep.EndUtc, ExcludedQsos = over, ExcludedQtcs = overQtc,
            _kept = log.Count - over, _keptQtcs = times.Count - overQtc,
        };
    }

    /// <summary>Ore ammesse superate e punteggio senza i QSO in più; null se non c'è niente da dire (<see cref="Find"/>). Il motore passato e i
    /// QSO non cambiano: si conta su un gemello e su copie.</summary>
    /// <param name="last">Risultato di prima sullo stesso log con al più QSO aggiunti in coda: se il limite è lo stesso il punteggio non si
    /// riconta (a 5000 QSO ogni QSO in più costerebbe un ricalcolo completo).</param>
    public static AllowedHours? Compute(ScoringEngine engine, IReadOnlyList<Qso> log, IReadOnlyCollection<Qtc> qtcs, string category, DateTime? startOverrideUtc = null, AllowedHours? last = null)
    {
        if (Find(engine, log, qtcs, category, startOverrideUtc) is not { } h) return null;
        h.Score = last != null && last.CutoffUtc == h.CutoffUtc && last.EndUtc == h.EndUtc && last._kept == h._kept && last._keptQtcs == h._keptQtcs
            ? last.Score : engine.Twin().Score(h.Keep(log).Select(OverlayScore.Copy).ToList(), h.Keep(qtcs));
        return h;
    }

    static bool IsMulti(string category) => category.Contains("MULTI-", StringComparison.OrdinalIgnoreCase);

    /// <summary>Un overlay con ore sue (Classic) si aggiunge alla categoria, e ha già la sua riga: qui contano le ore della categoria. Dove
    /// tutte le categorie portano l'overlay (soci TRC) resta com'è.</summary>
    static string WithoutHourOverlay(ContestDefinition def, string category, IReadOnlyCollection<string> myTypes)
    {
        if (OverlayScore.DeclaredHourOverlay(def, category)?.Overlay is not { } o || o.Equals(RulesChecker.MatchCategory(def, category, myTypes)?.Overlay, StringComparison.OrdinalIgnoreCase)) return category;
        return string.Join(" ", category.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Where(w => !w.Equals(o, StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>«45 QSO», «3 QTC» o «45 QSO e 3 QTC».</summary>
    public string Over => ExcludedQsos == 0 ? $"{ExcludedQtcs} QTC" : ExcludedQtcs == 0 ? $"{ExcludedQsos} QSO" : $"{ExcludedQsos} QSO e {ExcludedQtcs} QTC";

    /// <summary>«Sole ore ammesse (36 h di attività): 1.234.567 — 45 QSO dopo le 14:32 UTC del 31/05 sono oltre».</summary>
    /// <param name="score">Punteggio da scrivere (quello della categoria scelta); null = <see cref="Score"/>.</param>
    public string Text(long? score = null, IFormatProvider? fmt = null) =>
        $"Sole ore ammesse ({MaxHours:0.#} h di attività): {(score ?? Score.Score).ToString("N0", fmt)} — {Over} dopo le {CutoffUtc:HH:mm} UTC del {CutoffUtc:dd/MM} sono oltre";

    /// <summary>Che cosa dice il regolamento, e solo quello.</summary>
    public string Explain() =>
        $"Attività: {TimeReport.Hm(OnMinutes)} ore su {MaxHours:0.#} ammesse. "
        + (FirstHoursCount ? $"Il regolamento conta solo le prime {MaxHours:0.#} ore." : "Il regolamento, per quanto ne sa il programma, non dice che fine fanno i QSO in più: decide l'organizzatore.")
        + " I QSO restano tutti nel log e nel Cabrillo."
        + (MinOffFromRules ? "" : $" La pausa minima non è scritta nel regolamento: qui vale da {MinOffMinutes} minuti in su.")
        + (Provisional ? " I limiti di ore sono provvisori: controllali sul sito del contest." : "");
}
