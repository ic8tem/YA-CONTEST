// YA-CONTEST — GPL-3.0-or-later
// Dal regolamento al file EDI: intestazione di ogni banda (date, nome della gara, sezione, potenza, scambio, punteggio dichiarato) e che
// cosa deve aspettarsi il controllo in questo contest. Così un contest senza progressivo o con i doppi per modo non dà errori falsi.
using System.Globalization;
using YaContest.Core.Contest;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Export;

/// <summary>Quello che serve per preparare i file EDI di un log.</summary>
public sealed class EdiContest
{
    public ContestDefinition Def { get; }
    readonly ScoringEngine _engine;
    readonly StationInfo _me;
    readonly IReadOnlyList<Qso> _log;
    /// <summary>Sezione scelta per il contest (vuota = non scelta) e categoria Cabrillo.</summary>
    public string Section { get; init; } = "";
    public string Category { get; init; } = "";
    /// <summary>Sezioni scelte a mano banda per banda.</summary>
    public IReadOnlyDictionary<string, string> BandSections { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, BandStation> Stations { get; init; } = new Dictionary<string, BandStation>();
    /// <summary>Operatori scelti per una banda al posto dell'elenco della stazione.</summary>
    public IReadOnlyDictionary<string, string> BandOperators { get; init; } = new Dictionary<string, string>();
    public DateTime? StartOverrideUtc { get; init; }
    /// <summary>Sottocategoria da scrivere nelle note del file (IAC: NEWBIE o PORTATILE); vuota = nessuna.</summary>
    public string Remark { get; init; } = "";

    HashSet<Qso>? _late;
    /// <summary>QSO che nel file ci sono, con 0 punti, e nei totali no: dopo la fine, senza il locatore intero, oltre le ore della categoria.</summary>
    bool OutOfTotals(Qso q) => _engine.IsVoid(q) || (_late ??= _engine.Late(_log)).Contains(q);

    public EdiContest(ScoringEngine engine, StationInfo me, IReadOnlyList<Qso> log) { _engine = engine; Def = engine.Def; _me = me; _log = log; }

    public IReadOnlyList<string> Bands => _log.Select(EdiWriter.BandOf).Where(b => b.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(b => Band.FromName(b)?.LowKHz ?? double.MaxValue).ToList();
    List<Qso> On(string band) => _log.Where(q => EdiWriter.BandOf(q).Equals(band, StringComparison.OrdinalIgnoreCase)).OrderBy(q => q.TimeUtc).ToList();

    public DateTime FirstOn(string band) => On(band).FirstOrDefault()?.TimeUtc ?? default;

    string ListedOn(string band) => BandOperators.FirstOrDefault(k => k.Key.Equals(band, StringComparison.OrdinalIgnoreCase)).Value is { Length: > 0 } o ? o : _me.Operators;

    /// <summary>Operatori scritti nel file di una banda e chi ha fatto i QSO.</summary>
    public EdiOperators OperatorsOf(string band) => EdiOperators.Compare(ListedOn(band), _me.Call, On(band));

    // ---------------------------------------------------------------- sezione

    /// <summary>Sezione di una banda: quella scelta per la banda, quella del contest se ci sta, o la corrispondente (proposta).</summary>
    public (CategoryRule? Rule, string Code, bool Proposed) SectionOf(string band) => EdiSections.Of(Def, Section, Category, BandSections, band);

    bool Multi(CategoryRule? c) => c?.Operator is { Length: > 0 } op ? op.Contains("MULTI", StringComparison.OrdinalIgnoreCase) : Category.Contains("MULTI", StringComparison.OrdinalIgnoreCase);

    // ---------------------------------------------------------------- periodo

    /// <summary>Tornata o periodo di gara dei QSO di una banda; null se il regolamento non dà l'orario con certezza.</summary>
    public (DateTime Start, DateTime End, string Name)? PeriodOf(string band)
    {
        var l = On(band);
        if (l.Count == 0) return null;
        if (StartOverrideUtc == null && ContestRounds.Any(Def))
        {
            var r = ContestRounds.Played(Def, l).OrderByDescending(p => p.Qsos.Count).ThenByDescending(p => p.Period.Start).FirstOrDefault().Period
                ?? ContestRounds.LastStarted(Def, band, l[0].TimeUtc);   // tutti fuori orario: la tornata appena chiusa
            return r == null ? null : (r.Start, r.End, r.Round.Name);
        }
        return l.DistinctBy(q => q.TimeUtc.Ticks / TimeSpan.TicksPerHour).Select(q => ContestPeriod.ForQso(Def, Category, l, q, StartOverrideUtc)).Where(p => p != null).Distinct()
            .OrderByDescending(p => l.Count(q => q.TimeUtc >= p!.Value.Start && q.TimeUtc < p.Value.End)).FirstOrDefault() is { } f ? (f.Start, f.End, "") : null;
    }

    // ---------------------------------------------------------------- punteggio

    /// <summary>Punteggio dichiarato di una banda. <c>Score</c> null = somma dei punti e basta, come nei contest senza moltiplicatori.</summary>
    /// <param name="Note">Perché il punteggio scritto non è quello della classifica, se il regolamento non dice come dividerlo per file.</param>
    public sealed record Claim(long? Score, int Wwl, int Exc, int Dxcc, Func<Qso, (bool? Wwl, bool? Exc, bool? Dxcc)>? News, string Note);

    static readonly Claim Plain = new(null, 0, 0, 0, null, "");

    public Claim ClaimOf(string band)
    {
        var c = Claimed(band);
        if (_engine.Hours?.HoursOn(band) is not double max || _engine.Late(_log).Count(q => EdiWriter.BandOf(q).Equals(band, StringComparison.OrdinalIgnoreCase)) is not (> 0 and var n)) return c;
        string late = n == 1 ? "1 QSO fatto" : $"{n} QSO fatti", stay = n == 1 ? "resta" : "restano";
        return c with { Note = c.Note.Length == 0
            ? $"{late} dopo le {max:0.#} ore di gara: {stay} nel file con 0 punti, il punteggio dichiarato è quello delle {max:0.#} ore."
            : $"{late} dopo le {max:0.#} ore di gara: {stay} nel file con 0 punti, il punteggio dichiarato è quello delle {max:0.#} ore. {c.Note}" };
    }

    Claim Claimed(string band)
    {
        if (Def.Mults.Count == 0 && Def.Score is "sumPoints" or "pointsTimesMults" && Def.PowerScoreFactor.Count == 0 && Def.MultOffset == 0) return Plain;
        var bands = Bands; var mine = On(band);
        var covers = SectionOf(band).Rule is { } c ? ContestRounds.BandsOf(c) : Array.Empty<string>();
        // ogni file ha il suo punteggio se si somma banda per banda, o se la classifica è di una banda sola
        if (!(bands.Count == 1 || covers.Count == 1 || Def.Score is "sumPoints" or "pointsPlusBonus" or "sumBandPointsTimesMults"))
            return Plain with { Note = "Il regolamento non dice come dichiarare il punteggio quando la sezione unisce più bande: nel file c'è la somma dei punti di questa banda, i moltiplicatori li mette l'organizzatore." };
        var twin = _engine.Twin();
        var copies = mine.Select(CategoryAdvisor.Copy).ToList();
        var res = twin.Score(copies);
        if (copies.Zip(mine).Any(x => x.First.Points != x.Second.Points || x.First.IsDupe != x.Second.IsDupe))
            return Plain with { Note = "I punti di questa banda dipendono anche dai QSO delle altre: il punteggio dichiarato è la somma dei punti." };

        static string Field(MultRule r) => r.Source switch { "locator4" => "W", "dxcc" or "waeDxcc" => "D", var s when s.StartsWith("rcvd:", StringComparison.Ordinal) => "E", _ => "" };
        var rules = Def.Mults.Where(r => r.When?.Band is not { Count: > 0 } wb || wb.Contains(band, StringComparer.OrdinalIgnoreCase)).ToList();
        var byField = rules.GroupBy(Field).ToDictionary(g => g.Key, g => g.ToList());
        // il campo del file conta un solo tipo di moltiplicatore: due regole sullo stesso campo, o una che non ha campo, restano fuori
        bool fits = !byField.ContainsKey("") && byField.Values.All(g => g.Count == 1 && g[0].BonusCount == 1);
        int Bonus(string f) => fits && Def.Score == "pointsPlusBonus" && byField.TryGetValue(f, out var g) ? g[0].BonusPoints : 0;
        var news = copies.ToDictionary(q => q.Id, q => q.NewMults.ToList());
        bool? New(Qso q, string f) => fits && byField.TryGetValue(f, out var g) ? news.TryGetValue(q.Id, out var l) && l.Any(x => x.StartsWith((g[0].Label.Length > 0 ? g[0].Label : g[0].Id) + " ", StringComparison.Ordinal)) : null;
        return new(res.Score, Bonus("W"), Bonus("E"), Bonus("D"), news.Count == copies.Count ? q => (New(q, "W"), New(q, "E"), New(q, "D")) : null, "");
    }

    // ---------------------------------------------------------------- intestazione

    public EdiOptions OptionsFor(string band)
    {
        var mine = On(band); var claim = ClaimOf(band); var (_, code, _) = SectionOf(band); var st = BandStation.Of(Stations, band);
        var o = new EdiOptions
        {
            TName = Def.Name, StartDate = mine.FirstOrDefault()?.TimeUtc, EndDate = mine.LastOrDefault()?.TimeUtc, PSect = code,
            PClub = _me.Club, RName = _me.Name, RCall = _me.Call, RAdr1 = _me.Address, Operators = ListedOn(band),
            // quello che mando oltre a rapporto, numero e locatore (sezione ARI, provincia, QRP)
            PExch = string.Join(" ", _engine.SentExchangeParts(1, Mode.SSB).Where(p => p.Kind is not ("rst" or "serial" or "locator" or "locator4")).Select(p => p.Text)),
            NotCounted = OutOfTotals, ClaimedScore = claim.Score, WwlBonus = claim.Wwl, ExcBonus = claim.Exc, DxccBonus = claim.Dxcc, NewMults = claim.News,
        };
        // chi ha scelto NEWBIE come categoria del contest la ritrova qui: in PSect ci va la sezione della banda
        var note = Remark.Length > 0 ? Remark : EdiSections.Find(Def, Section) is { } sc && EdiSections.IsRemark(Def, sc) ? sc.Id : "";
        if (note.Length > 0) o.Remarks.Add(note);
        if (PeriodOf(band) is { } p)
        {
            o.StartDate = p.Start; o.EndDate = p.End.AddMinutes(-1);
            if (p.Name.Length > 0) o.TName = $"{Def.Name} - {p.Name}";
        }
        if (st != null)
        {
            if (st.PowerW > 0) o.SPowe = Watt(st.PowerW);
            o.SAnte = st.Antenna.Trim(); o.STXEq = o.SRXEq = st.Radio.Trim();
            if (st.HeightM > 0) o.SAntH = st.HeightM.ToString("0.#", CultureInfo.InvariantCulture) + ";";   // dal suolo; sul mare non si sa
        }
        return o;
    }

    public static string Watt(double w) => w.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>I file di tutte le bande lavorate.</summary>
    public Dictionary<string, string> Write() => EdiWriter.WriteAll(_me, OptionsFor, _log);

    // ---------------------------------------------------------------- controllo

    /// <summary>Regole del controllo per questo contest; le banche dati le aggiunge chi chiama.</summary>
    public EdiCheckOptions CheckOptions()
    {
        bool Rcvd(string kind) => Def.Rcvd.Count == 0 && kind is "serial" || Def.Rcvd.Values.Any(l => l.Any(f => f.Kind == kind));
        bool six = Rcvd("locator"), four = Rcvd("locator4");
        bool sections = Def.Rules?.Categories.Count > 0;
        return new EdiCheckOptions
        {
            DurationHours = ContestRounds.Any(Def) ? null : Def.Rules?.Timing?.DurationHours,
            AllowedSections = EdiSections.Codes(Def),
            SectionChosen = !sections || Section.Length > 0 || Bands.Count > 0 && Bands.All(b => BandSections.Keys.Contains(b, StringComparer.OrdinalIgnoreCase)),
            MultiOp = Category.Contains("MULTI", StringComparison.OrdinalIgnoreCase),
            SerialExchanged = Rcvd("serial"),
            LocatorExchanged = six || four || Def.Distance != null,
            Locator4Allowed = (band, call) => four || _engine.AllowsLocator4(band, call),
            DupeByMode = Def.Dupe is "bandmode" or "bandExactMode" or "mode",
            ExpectedPoints = Points(Def),
            BonusPoints = Def.Bonuses.SelectMany(b => b.Values.Values).ToHashSet(),
            SkipPoints = q => q.Points == 0 || !Def.AllowsMode(q.Mode),
            NotCounted = OutOfTotals, NoPlace = _engine.IsVoid,
            ClubPattern = Def.Rules?.Submission?.ClubPattern ?? "", ClubNote = Def.Rules?.Submission?.ClubNote ?? "", BadCall = c => OwnCalls.SuffixWarning(Def, c),
            ForBand = BandCheck,
        };
    }

    EdiBandCheck BandCheck(string band)
    {
        var (rule, code, proposed) = SectionOf(band); var p = PeriodOf(band); var claim = ClaimOf(band); var st = BandStation.Of(Stations, band);
        var covers = rule == null ? Array.Empty<string>() : ContestRounds.BandsOf(rule);
        return new EdiBandCheck
        {
            StartUtc = p?.Start, EndUtc = p?.End, ExpectedScore = claim.Score, ScoreNote = claim.Note,
            SectionOfOtherBand = covers.Count > 0 && !covers.Contains(band, StringComparer.OrdinalIgnoreCase),
            SectionProposed = proposed && Section.Length > 0, SectionMaxPowerW = rule?.PowerMaxW, MultiOp = Multi(rule),
            Operators = OperatorsOf(band), StationMissing = st == null && Bands.Count > 1,
        };
    }

    /// <summary>Punti attesi di un QSO nei contest a distanza con un metodo che il controllo sa rifare (IARU e ARI, con fattore di banda);
    /// null dove contano anche modo, categoria o area dell'altra stazione.</summary>
    public static Func<string, string, string, int?>? Points(ContestDefinition def)
    {
        if (def.Distance is not { ItalianAreaFactor: false, Method: "iaru" or "ari" } d || def.PointFactors.Count > 0 || def.PointAdds.Count > 0) return null;
        return (band, my, his) =>
        {
            double km = d.Method == "ari" ? ScoringEngine.AriKm(my, his) : Locator.IaruKm(my, his);
            if (d.BandFactor.TryGetValue(band, out var bf)) km *= bf;
            return (int)Math.Round(km);
        };
    }
}
