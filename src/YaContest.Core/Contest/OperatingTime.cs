// YA-CONTEST — GPL-3.0-or-later
// Ore di attività e pause (off-time) secondo il regolamento: limiti per categoria, minuti di attività ricavati dal log,
// pause valide e troppo corte, ore che restano, pause dichiarate dall'operatore, regola dei 10 minuti e cambi di banda.
// Tutto puro (nessun orologio interno): l'ora attuale si passa dall'esterno, così si prova con i test.
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Pausa dichiarata dall'operatore (pulsanti «Inizio pausa» / «Fine pausa» o inserita a mano).</summary>
public sealed class DeclaredPause
{
    public long Id { get; set; }
    public DateTime StartUtc { get; set; }
    /// <summary>null = pausa in corso.</summary>
    public DateTime? EndUtc { get; set; }
    public string Note { get; set; } = "";
}

/// <summary>Limiti di tempo che valgono per un contest e una categoria (dalla definizione, categoria prima del contest).</summary>
public sealed class TimeLimits
{
    /// <summary>Pausa minima usata quando il regolamento limita le ore ma non dice quanto deve durare una pausa:
    /// 30 minuti, la definizione generale delle regole ARRL («unless otherwise specified… at least 30 consecutive minutes»).</summary>
    public const int DefaultMinOffMinutes = 30;

    public double DurationHours { get; set; }
    public double? MaxOperatingHours { get; set; }
    /// <summary>Che cosa dice il regolamento dei QSO oltre le ore ammesse (<see cref="ContestTiming.OverHours"/>); null = non lo dice.</summary>
    public string? OverHours { get; set; }
    /// <summary>Pausa minima effettiva (dal regolamento o <see cref="DefaultMinOffMinutes"/>).</summary>
    public int MinOffMinutes { get; set; } = DefaultMinOffMinutes;
    /// <summary>Vero se la pausa minima è scritta nel regolamento (falso = valore di serie).</summary>
    public bool MinOffFromRules { get; set; }
    public int? MaxOffPeriods { get; set; }
    public int? MaxOperatingPeriods { get; set; }
    public bool CalendarMinutes { get; set; }
    /// <summary>Ora d'inizio UTC del contest (dalla definizione o dal testo «when»); null = sconosciuta.</summary>
    public TimeSpan? StartTimeOfDay { get; set; }
    /// <summary>L'ora d'inizio è certa: scritta nella definizione, di una tornata, o l'unica fascia UTC del testo «when» e lunga quanto il
    /// contest. Falso = è solo la prima ora letta nel testo: non basta per dire che un QSO è fuori orario.</summary>
    public bool StartIsSure { get; set; }
    /// <summary>Ore di seguito dal primo QSO, pause comprese.</summary>
    public bool Consecutive { get; set; }
    /// <summary>Contano solo le prime ore dal primo QSO (<see cref="CountedHours"/>): vale la prima pausa abbastanza lunga, non la più lunga.</summary>
    public bool CountFirst { get; set; }
    /// <summary>Le ore si contano per ogni banda, non su tutto il log.</summary>
    public bool PerBand { get; set; }
    /// <summary>Bande a cui vale il limite, se non tutte.</summary>
    public IReadOnlyList<string> Bands { get; set; } = Array.Empty<string>();
    public bool TenMinuteRule { get; set; }
    /// <summary>Il cambio di modo conta come quello di banda, per i 10 minuti e per i cambi all'ora.</summary>
    public bool TenMinuteIncludesMode { get; set; }
    public int? MaxBandChangesPerHour { get; set; }
    /// <summary>Contatori dei cambi di banda e regola dei 10 minuti per trasmettitore (colonna radio del log) invece che per stazione.</summary>
    public bool PerTransmitter { get; set; }
    /// <summary>Regole di trasmissione della categoria: quali numeri di radio sono lo stesso trasmettitore. Null = ognuno per conto suo.</summary>
    public MultiOp.InterlockRules? TxRules { get; set; }
    /// <summary>La stazione mult (radio 2) è libera dalla regola dei 10 minuti (WAE, UBA, HA-DX: vale solo per la run).</summary>
    public bool MultFreeOfTimes { get; set; }
    public List<BandSession> BandSessions { get; set; } = new();
    public bool Provisional { get; set; }
    public string Notes { get; set; } = "";
    public string Source { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string CategoryLabel { get; set; } = "";
    public string CategoryNotes { get; set; } = "";

    /// <summary>C'è davvero un limite di ore (non «48 su 48»).</summary>
    public bool HasHourLimit => MaxOperatingHours is double m && (DurationHours <= 0 || m < DurationHours - 0.01);
    public bool HasBandRules => TenMinuteRule || MaxBandChangesPerHour != null;

    /// <param name="round">Tornata di cui si parla; null = quelle della categoria, se hanno tutte lo stesso orario.</param>
    /// <param name="myTypes">Tipi della mia stazione (<see cref="ScoringEngine.MyTypes"/>): le categorie riservate ad altri non contano. Null = tutte.</param>
    public static TimeLimits For(ContestDefinition def, string cabrilloCategory, ContestRound? round = null, IReadOnlyCollection<string>? myTypes = null)
    {
        var r = def.Rules;
        var t = r?.Timing;
        var cat = RulesChecker.MatchCategory(def, cabrilloCategory, myTypes);
        // overlay con un limite di ore (Classic: 24 su 48) aggiunto alla categoria: ore e pause sono le sue, il resto della categoria
        var ovl = OverlayScore.DeclaredHourOverlay(def, cabrilloCategory);
        var l = new TimeLimits
        {
            DurationHours = t?.DurationHours ?? 0,
            MaxOperatingHours = (ovl ?? cat)?.MaxOperatingHours ?? t?.MaxOperatingHours,
            OverHours = (ovl ?? cat)?.OverHours ?? t?.OverHours,
            MaxOffPeriods = ovl != null ? ovl.MaxOffPeriods : cat?.MaxOffPeriods ?? t?.MaxOffPeriods,
            MaxOperatingPeriods = ovl != null ? ovl.MaxOperatingPeriods : cat?.MaxOperatingPeriods ?? t?.MaxOperatingPeriods,
            CalendarMinutes = t?.CalendarMinutes == true,
            TenMinuteRule = cat?.TenMinuteRule == true,
            MaxBandChangesPerHour = cat?.MaxBandChangesPerHour,
            BandSessions = t?.BandSessions ?? new(),
            Provisional = t?.Provisional == true,
            Notes = t?.Notes ?? "",
            Source = r?.Source ?? "",
            CategoryId = cat?.Id ?? "",
            CategoryLabel = cat?.Label ?? "",
            CategoryNotes = cat?.Notes ?? "",
        };
        if (ovl != null && ovl != cat)
        {
            l.CategoryId = (l.CategoryId + " + " + ovl.Id).Trim(' ', '+');
            l.CategoryLabel = (l.CategoryLabel + " + " + ovl.Label).Trim(' ', '+');
            l.CategoryNotes = (l.CategoryNotes + " " + ovl.Notes).Trim();
        }
        var off = (ovl ?? cat)?.MinOffTimeMinutes ?? t?.MinOffTimeMinutes;
        l.MinOffFromRules = off != null;
        l.MinOffMinutes = off ?? DefaultMinOffMinutes;
        // M2 e simili: «each transmitter»; multi-single CQ WW: run e mult con regole dei 10 minuti indipendenti
        var tx = cat?.Transmitter?.ToUpperInvariant();
        var mult = MultiOp.InterlockDefinition.MultStation(def.Id, cat?.Id);
        l.TxRules = cat == null ? null : MultiOp.InterlockDefinition.For(def, cabrilloCategory, cat);
        l.TenMinuteIncludesMode = l.TxRules?.ModeIsChange == true;
        l.MultFreeOfTimes = mult.FreeOfTimes;
        l.PerTransmitter = tx is "TWO" or "UNLIMITED" or "LIMITED" || l.TenMinuteRule || mult.Allowed || (cat?.Id ?? "").ToUpperInvariant() is "M2" or "MO2T" or "MULTI-TWO";
        l.Consecutive = (ovl ?? cat)?.ConsecutiveHours == true;
        if (ovl == null && cat?.CountFirstHours != null) { l.CountFirst = true; l.PerBand = cat.CountFirstHours != "log"; l.MaxOffPeriods ??= l.MaxOperatingPeriods - 1; l.Bands = ContestRounds.BandsOf(cat); }
        l.StartTimeOfDay = ParseTime(t?.StartTimeUtc);
        l.StartIsSure = l.StartTimeOfDay != null || SureFromWhen(def.When, l.DurationHours);
        if (l.StartTimeOfDay == null) l._when = def.When;
        l.StartTimeOfDay ??= StartFromWhen(def.When);
        if (ContestRounds.Any(def)) SetRound(l, l._rounds = round != null ? new() { round } : ContestRounds.Of(def, cat), round != null);
        l._def = def;
        return l;
    }

    ContestDefinition? _def;
    List<ContestRound>? _rounds;
    string? _when;

    /// <summary>
    /// Inizi possibili in quel giorno (l'ora può cambiare con la tappa, la stagione o l'ora legale): è la strada di tutti quelli che
    /// ragionano sul giorno e non su una banda. Prima le tornate della definizione; senza tornate l'ora scritta nella definizione, poi
    /// quella del testo «when» per quel giorno, poi la prima del testo.
    /// </summary>
    public IReadOnlyList<DateTime> StartsOn(DateOnly day)
    {
        if (_rounds != null) return ContestStages.OfDay(_def!, _rounds, day).Select(s => s.Start).ToList();
        if (_when != null && ContestStages.StartsOn(_when, DurationHours, day) is { Count: > 0 } l) return l;
        return StartTimeOfDay is TimeSpan tod ? new[] { DateTime.SpecifyKind(day.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc) + tod } : Array.Empty<DateTime>();
    }

    /// <summary>L'ultimo inizio possibile fino a <paramref name="utc"/> compreso.</summary>
    public DateTime? LastStart(DateTime utc)
    {
        var d = DateOnly.FromDateTime(utc);
        return Enumerable.Range(-2, 3).SelectMany(k => StartsOn(d.AddDays(k))).Where(s => s <= utc).Cast<DateTime?>().Max();
    }

    /// <summary>Orario delle tornate: senza sapere quale, vale solo ciò che hanno in comune e che non dipende da date di un anno solo.</summary>
    static void SetRound(TimeLimits l, List<ContestRound> rounds, bool known)
    {
        // «5 ore» in una tornata di 5 ore non è un limite di attività: le pause non allungano la gara
        if (l.MaxOperatingHours is double m && rounds.Any(r => m >= r.DurationHours - 0.01)) l.MaxOperatingHours = null;
        var use = rounds.Where(r => known || r.Dates.Count == 0).ToList();
        l.DurationHours = use.Select(r => r.DurationHours).Distinct().Count() == 1 ? use[0].DurationHours : use.Count == 0 ? l.DurationHours : 0;
        l.StartIsSure = use.Select(r => r.Start).Distinct().Count() == 1;
        l.StartTimeOfDay = l.StartIsSure ? use[0].Start : null;
    }

    /// <summary>Il testo ha una sola fascia oraria, in UTC, lunga quanto il contest.</summary>
    static bool SureFromWhen(string when, double hours)
    {
        if (hours <= 0 || !Regex.IsMatch(when, @"UTC|\dZ") || Regex.IsMatch(when, @"\bora(?:rio)?\s+(?:local|legal|solar|estiv|invernal|danes|italian|polacc|olandes|di\s)", RegexOptions.IgnoreCase)) return false;
        const string T = @"(?<![\d/.])([01]\d|2[0-4])[:.]([0-5]\d)Z?(?!\d)";
        var r = Regex.Matches(when, T + @"(?:\s*UTC)?\s*[–-]\s*(?:\p{L}+\.?\s+)?" + T);
        if (r.Count == 0 || Regex.Matches(when, T).Count != 2 * r.Count || r.Select(m => string.Join(":", m.Groups.Cast<Group>().Skip(1).Select(g => g.Value))).Distinct().Count() != 1) return false;
        int M(int g) => int.Parse(r[0].Groups[g].Value, CultureInfo.InvariantCulture) * 60 + int.Parse(r[0].Groups[g + 1].Value, CultureInfo.InvariantCulture);
        int len = (M(3) - M(1) + 1440) % 1440, want = (int)Math.Round(hours * 60) % 1440, diff = Math.Abs(len - want);
        return Math.Min(diff, 1440 - diff) <= 1;   // «14:00–13:59» e «14:00–14:00» sono 24 ore
    }

    static TimeSpan? ParseTime(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        var m = Regex.Match(s, @"^\s*([01]?\d|2[0-3])[:.]?([0-5]\d)\s*$");
        return m.Success ? new TimeSpan(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture), 0) : null;
    }

    /// <summary>Prima ora «HH:MM» (o «HHMM UTC», «HHMMZ») nel testo della data del contest.</summary>
    public static TimeSpan? StartFromWhen(string? when)
    {
        if (string.IsNullOrEmpty(when)) return null;
        var m = Regex.Match(when, @"(?<![\d/.])([01]\d|2[0-3])[:.]([0-5]\d)(?!\d)");
        if (!m.Success) m = Regex.Match(when, @"(?<!\d)([01]\d|2[0-3])([0-5]\d)\s*(?:Z|UTC)", RegexOptions.IgnoreCase);
        return m.Success ? new TimeSpan(int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), int.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture), 0) : null;
    }

    /// <summary>
    /// Inizio del contest stimato: l'ultima volta che è scattata l'ora d'inizio prima del primo QSO (o di adesso, se il log è vuoto;
    /// se manca meno di 3 ore all'ora d'inizio e il log è vuoto, la prossima). Senza ora d'inizio: l'ora intera del primo QSO.
    /// </summary>
    public DateTime GuessStart(DateTime? firstActivityUtc, DateTime nowUtc)
    {
        var refT = firstActivityUtc ?? nowUtc;
        if (LastStart(refT) is not DateTime cand)
            return new DateTime(refT.Year, refT.Month, refT.Day, refT.Hour, 0, 0, DateTimeKind.Utc);
        var day = DateOnly.FromDateTime(refT);
        if (StartsOn(day).Concat(StartsOn(day.AddDays(1))).Where(s => s > refT).Cast<DateTime?>().Min() is not DateTime next) return cand;
        // un QSO di pochi minuti prima dell'ora d'inizio (orologio avanti) non deve spostare il contest al giorno prima
        return (next - refT).TotalMinutes < (firstActivityUtc == null ? 180 : 10.0001) ? next : cand;
    }

    /// <summary>Riassunto in italiano, una riga per regola.</summary>
    public List<string> Summary()
    {
        var l = new List<string>();
        if (CategoryLabel.Length > 0) l.Add($"Categoria: {CategoryLabel} ({CategoryId})");
        if (DurationHours > 0) l.Add($"Durata del contest: {DurationHours:0.#} ore" + (StartTimeOfDay is TimeSpan s ? $", inizio alle {s:hh\\:mm} UTC" : ""));
        if (HasHourLimit && Consecutive) l.Add($"Ore di attività: {MaxOperatingHours:0.#} di seguito dal primo QSO, le pause non si tolgono");
        else if (HasHourLimit) l.Add($"Ore di attività al massimo: {MaxOperatingHours:0.#}" + (DurationHours > 0 ? $" su {DurationHours:0.#}" : "") + (PerBand && Bands.Count != 1 ? ", contate per ogni banda" : ""));
        else l.Add("Nessun limite di ore di attività per questa categoria");
        if (HasHourLimit && !Consecutive || MinOffFromRules)
            l.Add(MinOffFromRules
                ? CountFirst ? $"Pausa valida: almeno {MinOffMinutes} minuti fra un QSO e il successivo" : $"Pausa (off-time) valida: almeno {MinOffMinutes} minuti senza QSO (fra due QSO lascia almeno {MinOffMinutes + 1} minuti)"
                : $"Pausa minima non scritta nel regolamento: si usano {MinOffMinutes} minuti (regola generale ARRL)");
        if (MaxOffPeriods is int mo) l.Add($"Pause al massimo: {mo} ({(CountFirst ? mo == 1 ? "la prima" : "le prime" : "le più lunghe")}; le altre contano come attività)");
        if (HasHourLimit && CountFirst) l.Add($"I QSO fatti dopo le {MaxOperatingHours:0.#} ore restano nel log e valgono 0 punti");
        if (MaxOperatingPeriods is int mp) l.Add($"Periodi di attività al massimo: {mp}");
        if (CalendarMinutes) l.Add("Ogni minuto del contest è attività o pausa, anche prima del primo QSO e dopo l'ultimo");
        if (TenMinuteRule) l.Add("Regola dei 10 minuti: si resta su una banda" + (TenMinuteIncludesMode ? " e un modo" : "") + " almeno 10 minuti dal primo QSO" + (PerTransmitter ? " (per trasmettitore)" : ""));
        if (MaxBandChangesPerHour is int bc) l.Add($"Cambi di banda{(TenMinuteIncludesMode ? " e di modo" : "")} al massimo: {bc} per ora d'orologio" + (PerTransmitter ? " per trasmettitore" : ""));
        foreach (var b in BandSessions) l.Add($"{b.Band} m: al massimo {b.MaxMinutes} minuti dal primo QSO, poi {b.PauseMinutes} minuti di pausa; un QSO su un'altra banda chiude la sessione");
        if (Provisional) l.Add("Limiti provvisori: da confermare sul regolamento ufficiale");
        return l;
    }
}

/// <summary>Un tratto senza QSO.</summary>
public sealed class OffPeriod
{
    public DateTime FromUtc { get; set; }
    /// <summary>Fine esclusa (il minuto del QSO successivo, o la fine del contest, o adesso).</summary>
    public DateTime ToUtc { get; set; }
    public int Minutes { get; set; }
    /// <summary>pausa | inizio | fine | in corso</summary>
    public string Kind { get; set; } = "pausa";
    /// <summary>Conta come pausa (off-time); falso = conta come attività.</summary>
    public bool Counted { get; set; }
    /// <summary>Pausa in corso quando quelle ammesse sono già state usate tutte, e non più lunga di quelle: riprendendo conta come attività.</summary>
    public bool Extra { get; set; }
    public string Note { get; set; } = "";
}

/// <summary>Stato di un trasmettitore per la regola dei 10 minuti e i cambi di banda.</summary>
public sealed class TxBandStatus
{
    public int Radio { get; set; }
    public string Band { get; set; } = "";
    public Mode Mode { get; set; }
    /// <summary>Primo QSO sulla banda (e modo) attuale.</summary>
    public DateTime SinceUtc { get; set; }
    /// <summary>Da quando si può cambiare banda senza violare la regola dei 10 minuti (null = regola non applicata).</summary>
    public DateTime? FreeChangeAtUtc { get; set; }
    public int ChangesThisHour { get; set; }
    public int? MaxChangesPerHour { get; set; }
    public int TenMinuteViolations { get; set; }
    public int HoursOverChangeLimit { get; set; }
}

public sealed class PauseCheck
{
    public DeclaredPause Pause { get; set; } = new();
    public int Minutes { get; set; }
    public int QsosInside { get; set; }
    public bool Valid { get; set; }
    public string Message { get; set; } = "";
}

/// <summary>Risultato del calcolo: tutto quello che serve alla finestra «Ore di attività e pause».</summary>
public sealed class TimeReport
{
    public TimeLimits Limits { get; set; } = new();
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public DateTime NowUtc { get; set; }
    public bool Started => NowUtc >= StartUtc;
    public bool Ended => NowUtc >= EndUtc;
    /// <summary>Minuti di attività (compresa la pausa in corso finché è più corta della minima: se riprendi adesso, conta come attività).</summary>
    public int OnMinutes { get; set; }
    public int? MaxMinutes { get; set; }
    public int? RemainingMinutes => MaxMinutes is int m ? m - OnMinutes : null;
    public bool Exhausted => RemainingMinutes is int r && r <= 0;
    /// <summary>Tratti di attività (fine esclusa).</summary>
    public List<(DateTime From, DateTime To)> OnPeriods { get; } = new();
    /// <summary>Tratti senza QSO: pause valide, iniziali e finali, quelle troppo corte (Counted = false) e quella in corso.</summary>
    public List<OffPeriod> OffPeriods { get; } = new();
    public OffPeriod? Current { get; set; }
    public int CountedOffPeriods { get; set; }
    public int? OffPeriodsLeft { get; set; }
    /// <summary>Minuto in cui le ore ammesse si sono esaurite (fine del minuto); null = non ancora.</summary>
    public DateTime? LimitReachedAtUtc { get; set; }
    public int QsosAfterLimit { get; set; }
    public int QsosOutsideContest { get; set; }
    /// <summary>Operando di continuo da adesso, ora in cui finiscono le ore ammesse (null = arrivi alla fine del contest).</summary>
    public DateTime? StopAtIfContinuousUtc { get; set; }
    /// <summary>Pausa che resta ancora da fare per non superare il limite operando fino alla fine.</summary>
    public int? MandatoryOffMinutes { get; set; }
    /// <summary>Ore UTC del giorno con meno QSO finora, ancora da venire nel contest (posti buoni per le pause).</summary>
    public List<(int Hour, double QsoPerHour)> QuietHours { get; } = new();
    public List<TxBandStatus> Transmitters { get; } = new();
    public List<PauseCheck> Pauses { get; } = new();
    public List<string> Warnings { get; } = new();
    public List<string> Hints { get; } = new();

    public static string Hm(int minutes) => minutes < 0 ? "−" + Hm(-minutes) : $"{minutes / 60}:{minutes % 60:00}";
}

public static class OperatingTimeCalc
{
    static DateTime Floor(DateTime t) => new(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0, DateTimeKind.Utc);

    /// <summary>Minuti liberi che fanno una pausa valida.</summary>
    public static int MinOff(TimeLimits lim) => Math.Max(1, lim.MinOffMinutes - (lim.CountFirst ? 1 : 0));   // ore dal primo QSO: la pausa si misura fra i due QSO

    /// <summary>I soli minuti di attività di chi ha fatto questi QSO, con le regole di <see cref="Compute"/>: ogni minuto con un QSO, più i buchi
    /// fra due QSO troppo corti per essere una pausa. Limiti di ore e numero di pause sono della stazione, e qui non entrano.</summary>
    /// <param name="within">Inizio e fine della gara: i QSO fuori non contano.</param>
    public static int ActiveMinutes(IEnumerable<DateTime> times, int minOff, (DateTime Start, DateTime End)? within = null)
    {
        int on = 0; DateTime? prev = null;
        foreach (var t in times.Select(Floor).Where(t => within is not { } w || t >= Floor(w.Start) && t < w.End).Distinct().OrderBy(t => t))
        {
            int free = prev is { } p ? (int)Math.Round((t - p).TotalMinutes) - 1 : 0;
            on += free < minOff ? free + 1 : 1;
            prev = t;
        }
        return on;
    }

    /// <summary>
    /// Ore di attività col metodo «a minuti» dei log checker: ogni minuto del contest è attività o pausa. Un minuto con almeno un QSO
    /// (o QTC) è attività; una serie di minuti senza QSO è una pausa valida se dura almeno <see cref="TimeLimits.MinOffMinutes"/>
    /// minuti, altrimenti conta come attività. Quindi con pausa minima 60 fra due QSO servono almeno 61 minuti (12:00 → 13:01);
    /// 12:00 → 13:00 lascia solo 59 minuti liberi e la pausa non vale (così fanno NAQP e Stew Perry, e il calcolo resta prudente
    /// per gli altri). Il tempo prima del primo QSO e dopo l'ultimo è pausa (non attività), salvo <see cref="TimeLimits.CalendarMinutes"/>.
    /// </summary>
    /// <param name="qsos">Il log (anche i doppi: un QSO registrato è attività).</param>
    /// <param name="extraActivityUtc">Altra attività registrata (QTC del WAE).</param>
    /// <param name="pauses">Pause dichiarate dall'operatore.</param>
    /// <param name="nowUtc">Adesso (per il contest in corso).</param>
    /// <param name="startOverrideUtc">Inizio del contest scelto dall'operatore; null = stimato.</param>
    public static TimeReport Compute(TimeLimits lim, IReadOnlyList<Qso> qsos, IEnumerable<DateTime>? extraActivityUtc, IReadOnlyList<DeclaredPause>? pauses,
        DateTime nowUtc, DateTime? startOverrideUtc = null)
    {
        var all = qsos.Select(q => q.TimeUtc).Concat(extraActivityUtc ?? Array.Empty<DateTime>()).Select(Floor).OrderBy(x => x).ToList();
        var start = Floor(startOverrideUtc ?? lim.GuessStart(all.Count > 0 ? all[0] : null, nowUtc));
        var durMin = (int)Math.Round((lim.DurationHours > 0 ? lim.DurationHours : 24) * 60);
        var end = start.AddMinutes(durMin);
        var rep = new TimeReport { Limits = lim, StartUtc = start, EndUtc = end, NowUtc = nowUtc };
        if (lim.HasHourLimit) rep.MaxMinutes = (int)Math.Round(lim.MaxOperatingHours!.Value * 60);
        int minOff = MinOff(lim);
        bool inARow = lim.Consecutive && lim.HasHourLimit;   // ore di seguito dal primo QSO: dal primo minuto in poi è tutta attività

        // minuti attivi dentro il contest
        rep.QsosOutsideContest = qsos.Count(q => q.TimeUtc < start.AddMinutes(-0.5) || q.TimeUtc >= end);
        var act = all.Where(t => t >= start && t < end).Select(t => (int)(t - start).TotalMinutes).Distinct().ToList();
        // orizzonte: fino ad adesso (contest in corso) o alla fine; mai prima dell'ultimo QSO (orologio indietro)
        int nowIdx = (int)Math.Floor((nowUtc - start).TotalMinutes);
        int horizon = Math.Clamp(nowIdx, 0, durMin);
        if (act.Count > 0) horizon = Math.Max(horizon, act[^1] + 1);
        bool ended = nowIdx >= durMin;
        if (inARow && act.Count > 0)
        {
            horizon = Math.Min(horizon, Math.Max(act[^1] + 1, act[0] + rep.MaxMinutes!.Value));
            act = Enumerable.Range(act[0], horizon - act[0]).ToList();
        }

        // stato di ogni minuto: 0 = ancora da venire, 1 = attività, 2 = pausa
        var state = new byte[durMin];
        if (act.Count > 0)
        {
            int first = act[0], last = act[^1];
            for (int m = first; m <= last; m++) state[m] = 1;
            // buchi interni
            var gaps = new List<(int From, int Len)>();
            for (int i = 1; i < act.Count; i++)
            {
                int free = act[i] - act[i - 1] - 1;
                if (free > 0) gaps.Add((act[i - 1] + 1, free));
            }
            var valid = gaps.Where(g => g.Len >= minOff).ToList();
            var counted = valid;
            if (lim.MaxOffPeriods is int maxOff && valid.Count > maxOff)
                counted = (lim.CountFirst ? valid.OrderBy(g => g.From) : valid.OrderByDescending(g => g.Len).ThenBy(g => g.From)).Take(maxOff).ToList();
            var countedSet = counted.ToHashSet();
            foreach (var g in gaps)
            {
                bool isValid = g.Len >= minOff, isCounted = countedSet.Contains(g);
                if (isCounted) for (int m = g.From; m < g.From + g.Len; m++) state[m] = 2;
                if (isCounted || isValid || g.Len >= Math.Max(10, minOff / 3))
                    rep.OffPeriods.Add(new OffPeriod
                    {
                        FromUtc = start.AddMinutes(g.From), ToUtc = start.AddMinutes(g.From + g.Len), Minutes = g.Len, Kind = "pausa", Counted = isCounted,
                        Note = isCounted ? "pausa valida" : isValid ? $"oltre le {lim.MaxOffPeriods} pause ammesse" : $"troppo corta (meno di {minOff} minuti)",
                    });
            }
            rep.CountedOffPeriods = counted.Count;
            // prima del primo QSO
            if (first > 0)
            {
                bool c = !lim.CalendarMinutes || first >= minOff;
                for (int m = 0; m < first; m++) state[m] = c ? (byte)2 : (byte)1;
                rep.OffPeriods.Insert(0, new OffPeriod { FromUtc = start, ToUtc = start.AddMinutes(first), Minutes = first, Kind = "inizio", Counted = c, Note = c ? "prima del primo QSO" : "prima del primo QSO, troppo corta" });
            }
            // dopo l'ultimo QSO: fine del contest o pausa in corso
            int tail = horizon - last - 1;
            if (tail > 0)
            {
                bool c = ended ? (!lim.CalendarMinutes || tail >= minOff) : tail >= minOff;
                for (int m = last + 1; m < horizon; m++) state[m] = c ? (byte)2 : (byte)1;
                // ARRL RTTY, terza pausa: il log checker tiene le due più lunghe
                bool extra = !ended && lim.MaxOffPeriods is int mxp && counted.Count >= mxp && (lim.CountFirst || counted.All(g => g.Len >= tail));
                var op = new OffPeriod
                {
                    Extra = extra, FromUtc = start.AddMinutes(last + 1), ToUtc = start.AddMinutes(horizon), Minutes = tail, Kind = ended ? "fine" : "in corso", Counted = c,
                    Note = ended ? (c ? "dopo l'ultimo QSO" : "dopo l'ultimo QSO, troppo corta")
                        : extra ? $"oltre le {lim.MaxOffPeriods} pause ammesse"
                        : c ? "pausa in corso, già valida" : $"pausa in corso: diventa valida alle {start.AddMinutes(last + 1 + minOff):HH:mm} UTC",
                };
                rep.OffPeriods.Add(op);
                if (!ended) rep.Current = op;
            }
        }
        else if (horizon > 0)
        {
            for (int m = 0; m < horizon; m++) state[m] = 2;
            var op = new OffPeriod { FromUtc = start, ToUtc = start.AddMinutes(horizon), Minutes = horizon, Kind = ended ? "fine" : "in corso", Counted = true, Note = "nessun QSO" };
            rep.OffPeriods.Add(op);
            if (!ended) rep.Current = op;
        }

        // attività: totale, tratti, limite raggiunto
        int on = 0, runStart = -1;
        int? limitIdx = null;
        for (int m = 0; m <= durMin; m++)
        {
            bool isOn = m < durMin && state[m] == 1;
            if (isOn)
            {
                on++;
                if (runStart < 0) runStart = m;
                if (rep.MaxMinutes is int mx && on == mx && limitIdx == null) limitIdx = m;
            }
            else if (runStart >= 0) { rep.OnPeriods.Add((start.AddMinutes(runStart), start.AddMinutes(m))); runStart = -1; }
        }
        rep.OnMinutes = on;
        if (limitIdx is int li)
        {
            rep.LimitReachedAtUtc = start.AddMinutes(li + 1);
            rep.QsosAfterLimit = qsos.Count(q => q.TimeUtc >= rep.LimitReachedAtUtc && q.TimeUtc < end);
        }

        // pause rimaste e piano per il resto del contest
        int curCounted = rep.Current?.Counted == true && act.Count > 0 ? 1 : 0;
        if (lim.MaxOffPeriods is int mxo) rep.OffPeriodsLeft = Math.Max(0, mxo - rep.CountedOffPeriods - curCounted);
        int fromIdx = Math.Clamp(nowIdx, 0, durMin);
        int left = durMin - fromIdx;
        if (rep.RemainingMinutes is int rem && !ended)
        {
            if (inARow) { if (act.Count > 0 && act[0] + rep.MaxMinutes!.Value < durMin) rep.StopAtIfContinuousUtc = start.AddMinutes(act[0] + rep.MaxMinutes.Value); }
            else if (rem <= 0) rep.StopAtIfContinuousUtc = nowUtc;
            else if (rem < left) rep.StopAtIfContinuousUtc = start.AddMinutes(fromIdx + rem);
            if (!inARow) rep.MandatoryOffMinutes = Math.Max(0, left - Math.Max(rem, 0));
        }

        Warn(rep, lim, act, minOff);
        CheckPauses(rep, qsos, pauses, act, start, minOff, nowUtc);
        QuietHours(rep, qsos, start, end, nowUtc);
        if (lim.HasBandRules) BandStatus(rep, lim, qsos, nowUtc);
        return rep;
    }

    static void Warn(TimeReport rep, TimeLimits lim, List<int> act, int minOff)
    {
        if (rep.QsosOutsideContest > 0)
            rep.Warnings.Add($"{rep.QsosOutsideContest} QSO fuori dall'orario del contest ({rep.StartUtc:dd/MM HH:mm}–{rep.EndUtc:dd/MM HH:mm} UTC): controlla l'inizio del contest o l'orologio.");
        if (rep.RemainingMinutes is int rem && rem < 0)
            rep.Warnings.Add($"Superate le ore di attività ammesse di {TimeReport.Hm(-rem)}: dalle {rep.LimitReachedAtUtc:HH:mm} UTC ({rep.QsosAfterLimit} QSO) " + (lim.CountFirst ? $"i QSO restano nel log e valgono 0 punti: il regolamento conta le prime {lim.MaxOperatingHours:0.#} ore."
                : $"i QSO rischiano di non contare (molti regolamenti contano solo le prime {lim.MaxOperatingHours:0.#} ore). Restano nel log e nel punteggio: decide il log checker."));
        else if (rep.Exhausted)
            rep.Warnings.Add($"Ore di attività esaurite alle {rep.LimitReachedAtUtc:HH:mm} UTC: un altro QSO supera il limite.");
        var notCounted = rep.OffPeriods.Where(p => p.Kind == "pausa" && !p.Counted).ToList();
        int overMax = notCounted.Count(p => p.Minutes >= minOff);
        if (overMax > 0)
            rep.Warnings.Add($"{rep.CountedOffPeriods + overMax} pause valide ma ne sono ammesse {lim.MaxOffPeriods}: {(lim.CountFirst ? $"vale solo la prima" : $"valgono le {lim.MaxOffPeriods} più lunghe")}, le altre {overMax} contano come attività.");
        int shortN = notCounted.Count - overMax;
        if (shortN > 0 && lim.HasHourLimit)
            rep.Warnings.Add((shortN == 1 ? $"1 pausa più corta di {minOff} minuti: conta" : $"{shortN} pause più corte di {minOff} minuti: contano") + $" come attività ({TimeReport.Hm(notCounted.Where(p => p.Minutes < minOff).Sum(p => p.Minutes))} in tutto).");
        if (lim.MaxOperatingPeriods is int mp)
        {
            int periods = rep.OnPeriods.Count;
            if (periods > mp) rep.Warnings.Add($"{periods} periodi di attività, ne sono ammessi {mp} (separati da pause di almeno {minOff} minuti).");
            else if (periods == mp && rep.Current?.Counted == true)
                rep.Hints.Add($"Hai già usato i {mp} periodi di attività: se riprendi apri un periodo in più.");
        }
        if (rep.Current is { } cur && act.Count > 0 && !rep.Ended && lim.HasHourLimit)
            rep.Hints.Add(cur.Extra
                ? $"Pausa in corso da {TimeReport.Hm(cur.Minutes)}: le {lim.MaxOffPeriods} pause ammesse sono già usate. Se riprendi, questa conta come attività."
                : cur.Counted
                ? $"Pausa in corso da {TimeReport.Hm(cur.Minutes)}: è già valida."
                : $"Pausa in corso da {cur.Minutes} min: vale come pausa solo dopo {minOff} minuti senza QSO, alle {cur.FromUtc.AddMinutes(minOff):HH:mm} UTC (se riprendi prima, conta come attività).");
        if (lim.Consecutive && rep.RemainingMinutes > 0 && !rep.Ended)
        {
            if (rep.StopAtIfContinuousUtc is DateTime stop) rep.Hints.Add($"Le {lim.MaxOperatingHours:0.#} ore di seguito dal primo QSO finiscono alle {stop:HH:mm} UTC, anche se ti fermi.");
        }
        else if (rep.RemainingMinutes is int r2 && r2 > 0 && !rep.Ended)
        {
            if (rep.StopAtIfContinuousUtc is DateTime stop)
                rep.Hints.Add($"Se operi senza fermarti le ore finiscono alle {stop:HH:mm} UTC; per arrivare alla fine del contest servono ancora {TimeReport.Hm(rep.MandatoryOffMinutes ?? 0)} di pausa, in pause di almeno {minOff} minuti.");
            else rep.Hints.Add("Ti bastano le ore che restano per operare fino alla fine del contest senza altre pause.");
            if (rep.OffPeriodsLeft is int ol && rep.MandatoryOffMinutes > 0)
                rep.Hints.Add(ol == 0 ? "Non hai più pause a disposizione: ti conviene smettere in anticipo (dopo l'ultimo QSO il tempo non conta)." : $"Pause ancora a disposizione: {ol}.");
        }
    }

    static void CheckPauses(TimeReport rep, IReadOnlyList<Qso> qsos, IReadOnlyList<DeclaredPause>? pauses, List<int> act, DateTime start, int minOff, DateTime nowUtc)
    {
        if (pauses == null) return;
        foreach (var p in pauses.OrderBy(p => p.StartUtc))
        {
            var e = p.EndUtc ?? nowUtc;
            var c = new PauseCheck { Pause = p, Minutes = (int)Math.Max(0, Math.Round((e - p.StartUtc).TotalMinutes)) };
            c.QsosInside = qsos.Count(q => q.TimeUtc >= p.StartUtc && q.TimeUtc < e);
            // tratto senza QSO che contiene la pausa dichiarata: è quello che giudica il log checker
            int s = (int)Math.Floor((p.StartUtc - start).TotalMinutes), en = (int)Math.Ceiling((e - start).TotalMinutes);
            int prev = act.Where(m => m < s).DefaultIfEmpty(int.MinValue).Max();
            int next = act.Where(m => m >= s).DefaultIfEmpty(int.MaxValue).Min();
            int freeFrom = prev == int.MinValue ? Math.Min(s, 0) : prev + 1;
            if (c.QsosInside > 0)
                c.Message = $"{c.QsosInside} QSO durante la pausa dichiarata: per il regolamento la pausa è interrotta.";
            else if (next == int.MaxValue && p.EndUtc == null && rep.Current?.Extra == true)
                c.Message = $"oltre le {rep.Limits.MaxOffPeriods} pause ammesse";
            else if (next == int.MaxValue && p.EndUtc == null)
            {
                var validAt = start.AddMinutes(freeFrom + minOff);
                c.Valid = nowUtc >= validAt;
                c.Message = c.Valid ? "In corso, già valida." : $"In corso: valida dalle {validAt:HH:mm} UTC (ancora {Math.Max(1, (int)Math.Ceiling((validAt - nowUtc).TotalMinutes))} min).";
            }
            else
            {
                int freeTo = next == int.MaxValue ? Math.Max(en, 0) : next;
                int free = freeTo - freeFrom;
                c.Valid = free >= minOff;
                c.Message = c.Valid ? (c.Minutes < minOff ? $"Valida: senza QSO per {TimeReport.Hm(free)} in tutto." : "Valida.")
                    : $"Troppo corta: {free} min senza QSO, ne servono almeno {minOff}; conta come attività.";
            }
            if (c.QsosInside > 0) rep.Warnings.Add($"Pausa dichiarata delle {p.StartUtc:HH:mm}: {c.Message}");
            rep.Pauses.Add(c);
        }
    }

    static void QuietHours(TimeReport rep, IReadOnlyList<Qso> qsos, DateTime start, DateTime end, DateTime nowUtc)
    {
        if (rep.Ended || rep.OnMinutes < 240) return;
        // QSO per ora del giorno, solo nelle ore in cui si è operato (minuti di attività)
        var qPerHour = new double[24]; var onPerHour = new double[24];
        foreach (var q in qsos.Where(q => q.Counts && q.TimeUtc >= start && q.TimeUtc < end)) qPerHour[q.TimeUtc.Hour]++;
        foreach (var (f, t) in rep.OnPeriods)
            for (var m = f; m < t; m = m.AddMinutes(1)) onPerHour[m.Hour]++;
        var future = new HashSet<int>();
        for (var h = new DateTime(Math.Max(nowUtc.Ticks, start.Ticks), DateTimeKind.Utc); h < end; h = h.AddHours(1)) future.Add(h.Hour);
        foreach (var h in Enumerable.Range(0, 24).Where(h => onPerHour[h] >= 30 && future.Contains(h))
                     .Select(h => (h, rate: qPerHour[h] / (onPerHour[h] / 60))).OrderBy(x => x.rate).Take(3))
            rep.QuietHours.Add((h.h, Math.Round(h.rate, 1)));
    }

    static void BandStatus(TimeReport rep, TimeLimits lim, IReadOnlyList<Qso> qsos, DateTime nowUtc)
    {
        var hourStart = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour, 0, 0, DateTimeKind.Utc);
        foreach (var g in qsos.Where(q => !q.IsDupe).GroupBy(q => !lim.PerTransmitter ? 0 : lim.TxRules?.TxGroupOf(q.Radio) ?? q.Radio).OrderBy(g => g.Key))
        {
            var list = g.OrderBy(q => q.TimeUtc).ToList();
            bool Same(Qso a, Qso b) => a.Band == b.Band && (!lim.TenMinuteIncludesMode || MultiOp.InterlockEngine.SameMode(a.Mode, b.Mode));
            var st = new TxBandStatus { Radio = g.Key, MaxChangesPerHour = lim.MaxBandChangesPerHour };
            bool tenMin = lim.TenMinuteRule && !(lim.MultFreeOfTimes && g.Key == 2);
            Qso? cur = null, prev = null;
            var perHour = new Dictionary<DateTime, int>();
            foreach (var q in list)
            {
                if (cur == null) cur = q;
                else if (!Same(cur, q))
                {
                    if (tenMin && (q.TimeUtc - cur.TimeUtc).TotalMinutes < 10) st.TenMinuteViolations++;
                    else cur = q;
                }
                if (prev != null && !Same(prev, q))
                {
                    var h = new DateTime(q.TimeUtc.Year, q.TimeUtc.Month, q.TimeUtc.Day, q.TimeUtc.Hour, 0, 0, DateTimeKind.Utc);
                    perHour[h] = perHour.GetValueOrDefault(h) + 1;
                }
                prev = q;
            }
            var lastQ = list[^1];
            st.Band = lastQ.Band; st.Mode = lastQ.Mode; st.SinceUtc = cur!.TimeUtc;
            if (tenMin) st.FreeChangeAtUtc = cur.TimeUtc.AddMinutes(10);
            st.ChangesThisHour = perHour.GetValueOrDefault(hourStart);
            if (lim.MaxBandChangesPerHour is int mx) st.HoursOverChangeLimit = perHour.Count(kv => kv.Value > mx);
            rep.Transmitters.Add(st);
            var who = lim.PerTransmitter ? $"Trasmettitore {g.Key}: " : "";
            if (st.TenMinuteViolations > 0) rep.Warnings.Add($"{who}{st.TenMinuteViolations} QSO su un'altra banda{(lim.TenMinuteIncludesMode ? " o in un altro modo" : "")} prima dei 10 minuti.");
            if (st.HoursOverChangeLimit > 0) rep.Warnings.Add($"{who}più di {lim.MaxBandChangesPerHour} cambi di banda{(lim.TenMinuteIncludesMode ? " e di modo" : "")} in {st.HoursOverChangeLimit} ore d'orologio.");
        }
    }
}
