// YA-CONTEST — GPL-3.0-or-later
// «Quale categoria?»: lo stesso log calcolato per tutte le bande, per ogni banda e per ogni modo, ma solo nelle categorie
// che la definizione del contest prevede per l'operatore, la potenza e l'assistenza scelti. Serve a chi è iscritto
// monobanda (o monomodo) e ha QSO anche altrove: nella sua categoria conta solo una parte del log.
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Il log visto da una categoria: banda e modo (parole Cabrillo), con quello che ci conta dentro.</summary>
public sealed class CategoryOption
{
    public string Band { get; init; } = "ALL";
    /// <summary>"" = il contest non distingue i modi (o ne ha uno solo).</summary>
    public string Mode { get; init; } = "";
    public string Label { get; init; } = "";
    /// <summary>La categoria del regolamento che ci corrisponde (vuoti se il contest non la prevede).</summary>
    public string RuleId { get; init; } = "";
    public string RuleLabel { get; init; } = "";
    public bool InRules => RuleId.Length > 0;
    public bool Current { get; init; }
    public int Qsos { get; init; }
    public long Points { get; init; }
    public double Mults { get; init; }
    public long Score { get; init; }
    /// <summary>QSO validi del log che in questa categoria non contano.</summary>
    public int Outside { get; init; }
}

public sealed class CategoryReport
{
    public List<CategoryOption> Options { get; } = new();
    /// <summary>La categoria scelta adesso (sempre anche in <see cref="Options"/>).</summary>
    public CategoryOption Current { get; set; } = new();
    /// <summary>QSO validi e punteggio di tutto il log.</summary>
    public int AllQsos { get; set; }
    public long AllScore { get; set; }
    /// <summary>La definizione del contest ha l'elenco delle categorie.</summary>
    public bool HasRules { get; set; }
    /// <summary>Spiegazione per l'operatore, una frase per riga.</summary>
    public List<string> Texts { get; } = new();
}

public static class CategoryAdvisor
{
    static readonly string[] ModeOrder = { "", "MIXED", "CW", "SSB", "FM", "RTTY", "DIGI" };

    static string BandWord(Band b) => b.LowKHz < 30000 || b.Name is "6" or "4" or "2" ? b.Name + "M" : b.CabrilloFreq;

    /// <summary>Il QSO su questa banda sta nella categoria di banda Cabrillo <paramref name="cat"/> («ALL», «20M», «432», «VHF-3-BAND»…).</summary>
    public static bool InBand(string cat, string band) => cat switch
    {
        "" or "ALL" => true,
        "VHF-3-BAND" => band is "6" or "2" or "70cm",
        "VHF-FM-ONLY" => band is "6" or "2" or "1.25m" or "70cm",
        _ => Band.FromName(band) is { } b && BandWord(b).Equals(cat, StringComparison.OrdinalIgnoreCase),
    };

    public static bool InMode(string cat, Mode m) => cat switch
    {
        "" or "MIXED" => true,
        "CW" => m == Mode.CW,
        "SSB" => m is Mode.SSB or Mode.AM or Mode.FM,
        "FM" => m == Mode.FM,
        "RTTY" => m == Mode.RTTY,
        _ => m is not (Mode.CW or Mode.SSB or Mode.AM or Mode.FM),
    };

    static bool Includes(string band, string mode, Qso q) => InBand(band, q.Band) && InMode(mode, q.Mode) && (band != "VHF-FM-ONLY" || q.Mode == Mode.FM);

    static string BandName(string word)
    {
        if (Band.All.FirstOrDefault(b => BandWord(b).Equals(word, StringComparison.OrdinalIgnoreCase)) is not { } b) return word;
        return char.IsDigit(b.Name[^1]) ? b.Name + " m" : b.Name.Replace("cm", " cm").Replace("mm", " mm").Replace("5m", "5 m");
    }

    static string LabelOf(string band, string mode) =>
        (band is "" or "ALL" ? "tutte le bande" : band is "VHF-3-BAND" ? "tre bande (50, 144 e 432 MHz)" : band is "VHF-FM-ONLY" ? "solo FM" : "solo " + BandName(band))
        + (mode is "" ? "" : mode is "MIXED" ? ", tutti i modi" : ", solo " + mode);

    /// <summary>Un campo della regola va bene per la scelta dell'operatore: vuoto = qualunque; più valori separati da «|».</summary>
    static bool Fits(string? field, string value) => string.IsNullOrEmpty(field) || field.Split('|').Contains(value, StringComparer.OrdinalIgnoreCase);

    /// <summary>Categorie del regolamento adatte a operatore, potenza, assistenza, trasmettitori, stazione e tempo scelti; se non ce n'è
    /// nessuna si guardano sempre meno voci, fino al solo operatore. Gli overlay si aggiungono alla categoria: qui non contano.</summary>
    static List<CategoryRule> ForMe(ContestDefinition def, ContestCategory c)
    {
        var all = (def.Rules?.Categories ?? new()).Where(r => string.IsNullOrEmpty(r.Overlay) && !(string.IsNullOrEmpty(r.Operator) && string.IsNullOrEmpty(r.Band) && string.IsNullOrEmpty(r.Mode))).ToList();
        for (int strict = 2; strict >= 0; strict--)
        {
            var l = all.Where(r => Fits(r.Operator, c.Operator)
                && (strict < 1 || Fits(r.Power, c.Power) && Fits(r.Assisted, c.Assisted) && Fits(r.Transmitter, c.Transmitter))
                && (strict < 2 || Fits(r.Station, c.Station) && Fits(r.Time, c.Time))).ToList();
            if (l.Count > 0) return l;
        }
        return new();
    }

    /// <summary>Copia dei dati del QSO: il motore scrive punti e doppi dentro i QSO, quelli del log non si toccano.</summary>
    internal static Qso Copy(Qso q) => new()
    {
        Id = q.Id, TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentExch,
        RcvdRst = q.RcvdRst, RcvdExch = q.RcvdExch, RcvdAs = q.RcvdAs, MyRefs = q.MyRefs, SentNr = q.SentNr, Operator = q.Operator, Radio = q.Radio, IsRun = q.IsRun, Station = q.Station, XQso = q.XQso,
    };

    /// <summary>La categoria di una regola (sezione EDI scelta); le voci che la regola non dice, o lascia libere, restano quelle di <paramref name="c"/>.</summary>
    public static ContestCategory FromRule(CategoryRule r, ContestCategory c)
    {
        static string Or(string? rule, string mine) => string.IsNullOrEmpty(rule) || Fits(rule, mine) ? mine : rule.Split('|')[0];
        return new ContestCategory
        {
            Operator = Or(r.Operator, c.Operator), Assisted = Or(r.Assisted, c.Assisted), Power = Or(r.Power, c.Power), Station = Or(r.Station, c.Station), Time = Or(r.Time, c.Time),
            Transmitter = Or(r.Transmitter, c.Transmitter), Overlay = c.Overlay, Band = string.IsNullOrEmpty(r.Band) ? "ALL" : Or(r.Band, c.Band), Mode = string.IsNullOrEmpty(r.Mode) ? "MIXED" : Or(r.Mode, c.Mode),
        };
    }

    /// <summary>Calcola il log in ogni categoria possibile. Il motore passato e i QSO del log restano come sono.</summary>
    /// <param name="chosen">La categoria scelta dall'operatore (<see cref="ContestCategory.Parse"/>).</param>
    public static CategoryReport Build(ScoringEngine engine, IReadOnlyList<Qso> log, IReadOnlyList<Qtc> qtcs, ContestCategory chosen)
    {
        var def = engine.Def;
        var twin = engine.Twin();
        var all = log.Select(Copy).ToList();
        var total = twin.Score(all, qtcs);
        var valid = all.Where(q => q.Counts).ToList();
        var rep = new CategoryReport { AllQsos = valid.Count, AllScore = total.Score, HasRules = def.Rules?.Categories.Count > 0 };

        // con una banda sola o un modo solo non c'è niente da distinguere
        bool oneBand = def.Bands.Count == 1, oneMode = def.Modes.Count <= 1;
        bool modeCats = !oneMode && def.Rules?.Categories.Any(r => r.Mode is { Length: > 0 } m && m != "MIXED") == true;
        string B(string? b) => string.IsNullOrEmpty(b) || oneBand && InBand(b, def.Bands[0]) ? "ALL" : b.ToUpperInvariant();
        string M(string? m) => oneMode ? "" : string.IsNullOrEmpty(m) || m == "MIXED" ? modeCats ? "MIXED" : "" : Array.IndexOf(ModeOrder, m.ToUpperInvariant()) >= 0 ? m.ToUpperInvariant() : "DIGI";

        var rules = new Dictionary<(string Band, string Mode), CategoryRule>();
        foreach (var r in ForMe(def, chosen))
            foreach (var b in (r.Band ?? "").Split('|'))
                foreach (var m in (r.Mode ?? "").Split('|'))
                    if (!rules.ContainsKey((B(b), M(m)))) rules[(B(b), M(m))] = r;

        var mine = (Band: B(chosen.Band), Mode: M(chosen.Mode));
        var keys = rules.Keys.Where(k => valid.Any(q => Includes(k.Band, k.Mode, q))).Append(mine).Distinct()
            .OrderBy(k => k.Band == "ALL" ? -1 : Band.All.FirstOrDefault(b => BandWord(b) == k.Band)?.LowKHz ?? double.MaxValue)
            .ThenBy(k => Array.IndexOf(ModeOrder, k.Mode));
        foreach (var k in keys)
        {
            bool whole = all.All(q => Includes(k.Band, k.Mode, q));
            var sc = whole ? total : twin.Score(log.Where(q => Includes(k.Band, k.Mode, q)).Select(Copy).ToList(), qtcs.Where(t => InBand(k.Band, t.Band) && InMode(k.Mode, t.Mode)));
            var rule = rules.GetValueOrDefault(k);
            var o = new CategoryOption
            {
                Band = k.Band, Mode = k.Mode, Label = LabelOf(k.Band, k.Mode), RuleId = rule?.Id ?? "", RuleLabel = rule?.Label ?? "", Current = k == mine,
                Qsos = sc.Qsos, Points = sc.Points, Mults = sc.Mults, Score = sc.Score, Outside = valid.Count(q => !Includes(k.Band, k.Mode, q)),
            };
            rep.Options.Add(o);
            if (o.Current) rep.Current = o;
        }
        Explain(rep, valid, def);
        return rep;
    }

    static void Explain(CategoryReport rep, List<Qso> valid, ContestDefinition def)
    {
        var c = rep.Current; var t = rep.Texts;
        if (c.Outside == 0) t.Add($"La tua categoria è «{c.Label}» e comprende tutti i {rep.AllQsos} QSO validi del log: il punteggio è {c.Score:N0}.");
        else
        {
            var where = string.Join(", ", valid.Where(q => !Includes(c.Band, c.Mode, q)).GroupBy(q => InBand(c.Band, q.Band) ? q.Mode.ToString() : BandName(Band.FromName(q.Band) is { } b ? BandWord(b) : q.Band))
                .OrderByDescending(g => g.Count()).Select(g => $"{g.Count()} in {g.Key}"));
            t.Add($"La tua categoria è «{c.Label}», ma {c.Outside} dei {rep.AllQsos} QSO validi ne sono fuori ({where}) e lì non contano. Il punteggio che vale è {c.Score:N0}, non {rep.AllScore:N0} (tutto il log).");
            t.Add("I QSO fuori categoria restano nel file del log: servono all'organizzatore per controllare i log degli altri.");
        }
        if (!rep.HasRules) t.Add("La definizione di questo contest non ha l'elenco delle categorie: guarda il regolamento prima di scegliere.");
        else if (!c.InRules) t.Add("Questa categoria non risulta fra quelle del contest per l'operatore, la potenza e l'assistenza che hai scelto: prendine una dell'elenco o controlla il regolamento.");
        var real = rep.Options.Where(o => o.InRules).ToList();
        if (real.Count < 2) { if (rep.HasRules && c.InRules) t.Add("Con questo log non ci sono altre categorie di banda o di modo fra cui scegliere."); return; }
        if (real.Any(o => o.Band == "ALL") && real.Any(o => o.Band != "ALL") && valid.Count > 0)
        {
            var top = valid.GroupBy(q => q.Band).OrderByDescending(g => g.Count()).First();
            var name = BandName(Band.FromName(top.Key) is { } b ? BandWord(b) : top.Key);
            int pct = (int)Math.Round(100.0 * top.Count() / valid.Count);
            t.Add(pct >= 80 ? $"Il {pct}% dei QSO è in {name}: hai lavorato quasi solo lì, e la categoria di una banda sola è la più vicina a quello che hai fatto."
                : $"I QSO sono divisi fra più bande (la più usata è {name}, {pct}%): la categoria con tutte le bande è la più vicina a quello che hai fatto.");
        }
        t.Add("Un punteggio più alto non vuol dire un posto migliore: in ogni categoria gareggi con stazioni diverse, e il programma non conosce i loro risultati. Per decidere confronta il tuo punteggio con le classifiche degli anni scorsi.");
    }
}
