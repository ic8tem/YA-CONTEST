// YA-CONTEST — GPL-3.0-or-later
// Tappe e serate dei contest: date dal calendario (ContestDates) e orari delle tornate della definizione (ContestRounds). Solo se la
// definizione non ha tornate né ora d'inizio si leggono dal testo «when», che per data, stagione, giorno della settimana o ora legale può
// darne di diversi («432 MHz … 08:00–12:00», «novembre–marzo 18:00–22:00 UTC»).
// Servono a sapere a quale tappa appartiene un log e se all'avvio ne comincia un'altra. Nessun orologio interno: l'ora si passa da fuori.
using System.Globalization;
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Una tappa: inizio e fine in UTC. Fine null = il testo non basta a saperla; non certa = l'ora è solo la prima letta nel testo.</summary>
public readonly record struct ContestStage(DateTime Start, DateTime? End, bool Sure = true);

public enum StageAction { None, NewLog, Notice }

/// <summary>Che cosa fare del log riaperto all'avvio: <see cref="Next"/> è la tappa in corso o che sta per cominciare.</summary>
public readonly record struct StageAdvice(StageAction Action, DateTime LastQsoUtc, DateTime? NextStart, DateTime? NextEnd);

public static class ContestStages
{
    /// <summary>È un altro log rispetto a quello aperto prima? (L'operatore di OPON vale solo per il suo.)</summary>
    public static bool OtherLog(string? before, string now) =>
        !string.IsNullOrEmpty(before) && !string.Equals(Path.GetFullPath(before), Path.GetFullPath(now), StringComparison.OrdinalIgnoreCase);

    /// <summary>La tappa dopo deve cominciare entro questo tempo: prima, all'avvio resta aperto il log di quella finita.</summary>
    public static readonly TimeSpan Ahead = TimeSpan.FromHours(6);
    /// <summary>Un log aperto a mano da meno di così resta quello che l'operatore ha scelto.</summary>
    public static readonly TimeSpan ByHand = TimeSpan.FromHours(24);
    /// <summary>Senza date nel calendario si avvisa soltanto, e solo se il log è più vecchio di così (nei giorni dopo la gara serve per l'invio).</summary>
    public static readonly TimeSpan OldLog = TimeSpan.FromDays(10);
    /// <summary>Contest in più giornate con un log solo: le giornate non sono tappe.</summary>
    static readonly HashSet<string> OneLog = new(StringComparer.OrdinalIgnoreCase) { "ARRLEME", "ARRL10G" };
    /// <summary>«(il regolamento del Trofeo riporta invece 03/01, …)»: la stessa gara con un'altra data, non una tappa in più.</summary>
    static readonly Regex OtherDatesRx = new(@"\([^()]*\binvece\b[^()]*\)", O);
    /// <summary>Due orari dello stesso giorno con una pausa più corta sono la stessa tappa.</summary>
    static readonly TimeSpan SameStage = TimeSpan.FromHours(1);

    const RegexOptions O = RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    const string Mon = @"gen(?:naio)?|feb(?:braio)?|mar(?:zo)?|apr(?:ile)?|mag(?:gio)?|giu(?:gno)?|lug(?:lio)?|ago(?:sto)?|set(?:tembre)?|ott(?:obre)?|nov(?:embre)?|dic(?:embre)?";
    const string Dow = @"domenica|lunedì|martedì|mercoledì|giovedì|venerdì|sabato|dom|sab";
    static readonly string[] M3 = { "gen", "feb", "mar", "apr", "mag", "giu", "lug", "ago", "set", "ott", "nov", "dic" };

    static readonly Regex TokenRx = new(
        @"(?<sep>;|\n|\.\s)"
        + @"|(?<![\d/.:])(?<h1>[01]\d|2[0-4])(?:[:.](?<m1>[0-5]\d)Z?\s*[–-]\s*(?<h2>[01]\d|2[0-4])[:.](?<m2>[0-5]\d)(?!\d)|(?<m1>[0-5]\d)Z?\s*[–-]\s*(?<h2>[01]\d|2[0-4])(?<m2>[0-5]\d)(?=\s*(?:Z|UTC)))"
        + $@"|(?<![\d/.,:–-])(?<d>\d{{1,2}})[°ª]?(?:\s*[–-]\s*(?<e>\d{{1,2}})|\s+e\s+(?<e>\d{{1,2}}))?\s+(?<dm>{Mon})\b(?:\s+(?<dy>20\d\d)\b)?"
        + @"|(?<![\d/.,:])(?<d>\d{1,2})(?:[–-](?<e>\d{1,2}))?/(?<dn>1[0-2]|0?[1-9])(?![\d/]|\s*(?:cm|m|MHz|GHz)\b)"
        + @"|(?<![\d–/-])(?<y>20\d\d)(?!\d)"
        + $@"|(?:(?<n>prim[oa]|second[oa]|terz[oa]|quart[oa]|quint[oa]|[1-5][°ª])\s+)?\b(?<w>{Dow})\b"
        + $@"|\b(?<a>{Mon})(?:\s*[–-]\s*(?<b>{Mon}))?\b", O);

    // subito dopo l'orario: fuso locale, giorno dopo, stagione
    static readonly Regex LocalRx = new(@"^\s*(?:ora|ore locali|[A-Z]ST|[A-Z]DT|CEST|CET)\b", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    static readonly Regex NextDayRx = new($@"^\s*(?:Z|UTC)?\s+(?<w>{Dow})\b", O);
    static readonly Regex SeasonRx = new($@"^\s*(?:Z|UTC)?\s*(?:\(?con\s+)?(?<s>l'ora solare|l'ora legale|in inverno|in estate|da\s+(?:{Mon})\s+a\s+(?:{Mon})|(?:{Mon})\s*[–-]\s*(?:{Mon})(?:\s+e\s+(?:{Mon})\s*[–-]\s*(?:{Mon}))*|\(\d{{1,2}}/\d{{1,2}}\s*[–-]\s*\d{{1,2}}/\d{{1,2}}\))", O);
    static readonly Regex LeftSeasonRx = new(@"\b(?<s>inverno|estate)\s+$", O);

    static int MonthNo(string s) => Array.IndexOf(M3, s.ToLowerInvariant()[..3]) + 1;
    static DayOfWeek Day(string s) => s.ToLowerInvariant()[..3] switch
    {
        "dom" => DayOfWeek.Sunday, "lun" => DayOfWeek.Monday, "mar" => DayOfWeek.Tuesday, "mer" => DayOfWeek.Wednesday,
        "gio" => DayOfWeek.Thursday, "ven" => DayOfWeek.Friday, _ => DayOfWeek.Saturday,
    };
    static int NthNo(string s) => char.IsDigit(s[0]) ? s[0] - '0' : s.ToLowerInvariant()[..3] switch { "pri" => 1, "sec" => 2, "ter" => 3, "qua" => 4, _ => 5 };
    static bool InMonths(int m, int a, int b) => a <= b ? m >= a && m <= b : m >= a || m <= b;

    /// <summary>Ora legale europea: dall'ultima domenica di marzo all'ultima di ottobre.</summary>
    static bool SummerTime(DateOnly d)
    {
        static DateOnly Last(int y, int m) { var x = new DateOnly(y, m, 31); return x.AddDays(-(int)x.DayOfWeek); }
        return d >= Last(d.Year, 3) && d < Last(d.Year, 10);
    }

    static bool InSeason(string s, DateOnly d)
    {
        s = s.ToLowerInvariant();
        if (s.Contains("solare")) return !SummerTime(d);
        if (s.Contains("legale")) return SummerTime(d);
        if (s.Contains("inverno")) return d.Month is >= 11 or <= 3;
        if (s.Contains("estate")) return d.Month is >= 4 and <= 10;
        if (s[0] == '(')
        {
            var n = Regex.Matches(s, @"\d+").Select(x => int.Parse(x.Value, CultureInfo.InvariantCulture)).ToArray();
            return InMonths(d.Month * 100 + d.Day, n[1] * 100 + n[0], n[3] * 100 + n[2]);
        }
        var m = Regex.Matches(s, Mon, O).Select(x => MonthNo(x.Value)).ToArray();
        for (int i = 0; i + 1 < m.Length; i += 2) if (InMonths(d.Month, m[i], m[i + 1])) return true;
        return false;
    }

    /// <summary>Gli orari «HH:MM–HH:MM» in UTC che il testo dà per quel giorno, nell'ordine in cui sono scritti. Vuoto se non ce n'è nessuno che va bene.</summary>
    public static List<(DateTime Start, DateTime End)> TimesOn(string? when, DateOnly day)
    {
        var res = new List<(DateTime, DateTime)>();
        if (string.IsNullOrEmpty(when)) return res;
        var t = when.Replace('’', '\'');
        int? year = null;
        (int M, int D, int E, int? Y)? date = null;
        var months = new HashSet<int>();
        var week = new List<(DayOfWeek W, int N)>(); bool weekUsed = false;
        for (var m = TokenRx.Match(t); m.Success;)
        {
            int next = m.Index + m.Length;
            int I(string g) => int.Parse(m.Groups[g].Value, CultureInfo.InvariantCulture);
            if (m.Groups["sep"].Success) { date = null; months.Clear(); week.Clear(); weekUsed = false; }
            else if (m.Groups["h1"].Success)
            {
                var tail = t[next..];
                if (!LocalRx.IsMatch(tail))
                {
                    bool ok = true;
                    string season = "";
                    if (SeasonRx.Match(tail) is { Success: true } s) { season = s.Groups["s"].Value; next += s.Length; }
                    else if (LeftSeasonRx.Match(t[..m.Index]) is { Success: true } ls) season = ls.Groups["s"].Value;
                    if (season.Length > 0) ok = InSeason(season, day);
                    bool exact = date is { } x && (x.Y ?? day.Year) == day.Year;
                    if (exact) ok &= date!.Value.M == day.Month && day.Day >= date.Value.D && day.Day <= date.Value.E;
                    else
                    {
                        if (date is { } o) ok &= o.M == day.Month;   // data di un altro anno: resta il mese
                        if (week.Count > 0) ok &= week.Any(w => w.W == day.DayOfWeek && (w.N == 0 || (day.Day + 6) / 7 == w.N));
                    }
                    if (months.Count > 0) ok &= months.Contains(day.Month);
                    int shift = 0;
                    if (NextDayRx.Match(tail) is { Success: true } nd)
                    {
                        // «18:00Z sabato – 03:59Z domenica e 14:00Z – 23:59Z domenica»: è il giorno dell'orario; «seconda domenica … (01:00–03:00Z lunedì»: il giorno dopo
                        var w = Day(nd.Groups["w"].Value);
                        if (w != day.DayOfWeek && week.Any(x => x.W == w)) ok = false;
                        else if (w != day.DayOfWeek) { shift = 1; ok &= w == day.AddDays(1).DayOfWeek; }
                    }
                    if (ok)
                    {
                        var z = DateTime.SpecifyKind(day.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc).AddDays(shift);
                        var a = z.AddMinutes(I("h1") * 60 + I("m1")); var b = z.AddMinutes(I("h2") * 60 + I("m2"));
                        if (b.Minute is 59 or 29) b = b.AddMinutes(1);   // «13:59» è compreso
                        res.Add((a, b <= a ? b.AddDays(1) : b));
                    }
                    months.Clear(); weekUsed = true;
                }
            }
            else if (m.Groups["d"].Success)
            {
                int mo = m.Groups["dn"].Success ? I("dn") : MonthNo(m.Groups["dm"].Value), d = I("d"), e = m.Groups["e"].Success ? I("e") : d;
                date = (mo, d, e > d && e - d <= 3 ? e : d, m.Groups["dy"].Success ? I("dy") : year);
            }
            else if (m.Groups["y"].Success) year = I("y");
            else if (m.Groups["w"].Success)
            {
                if (weekUsed) { week.Clear(); weekUsed = false; }
                week.Add((Day(m.Groups["w"].Value), m.Groups["n"].Success ? NthNo(m.Groups["n"].Value) : 0));
            }
            else if (m.Groups["a"].Success)
            {
                int a = MonthNo(m.Groups["a"].Value), b = m.Groups["b"].Success ? MonthNo(m.Groups["b"].Value) : a;
                for (int k = 1; k <= 12; k++) if (InMonths(k, a, b)) months.Add(k);
            }
            m = TokenRx.Match(t, next);
        }
        return res;
    }

    /// <summary>
    /// Inizi delle tappe di quel giorno. Più d'uno solo se ogni orario dura quanto il contest (CW Open, CWT): le fasce per banda o
    /// con una pausa in mezzo sono una tappa sola, che comincia dal primo orario scritto. Vuoto = il testo non dice l'ora di quel giorno.
    /// </summary>
    public static List<DateTime> StartsOn(string? when, double durationHours, DateOnly day)
    {
        var l = TimesOn(when, day);
        if (l.Count < 2) return l.Select(x => x.Start).ToList();
        var res = new List<DateTime> { l[0].Start };
        if (durationHours <= 0 || l.Any(x => Math.Abs((x.End - x.Start).TotalHours - durationHours) > 0.1)) return res;
        var end = l[0].End;
        foreach (var (s, e) in l.Skip(1).OrderBy(x => x.Start))
        {
            if (s - end > SameStage) res.Add(s);
            if (e > end) end = e;
        }
        return res;
    }

    // un'ora «12:00», «12:00Z» o «1200Z», col giorno che la segue
    static readonly Regex AnyTimeRx = new($@"(?<![\d/.])(?<t>(?:[01]\d|2[0-4])(?:[:.][0-5]\d(?!\d)|[0-5]\d(?=\s*(?:Z|UTC))))\s*(?<z>Z|UTC)?(?:\s+(?<w>{Dow})\b)?", O);

    /// <summary>
    /// La prima ora del testo vale di sicuro per quel giorno? Serve per «12:00 sab – 11:59 dom UTC», che non è una fascia di un giorno: sì se
    /// porta il nome di quel giorno, o se il testo non ha altri orari che inizio e fine. No se è ora locale o se il testo dà fasce per altri giorni.
    /// </summary>
    static bool FirstTimeHolds(string when, DateOnly day)
    {
        var l = AnyTimeRx.Matches(when);
        if (l.Count == 0 || !l[0].Groups["z"].Success && (!when.Contains("UTC") && !l.Any(m => m.Groups["z"].Success) || when.Contains("local", StringComparison.OrdinalIgnoreCase))) return false;
        if (l[0].Groups["w"].Success) return Day(l[0].Groups["w"].Value) == day.DayOfWeek;
        return l.Select(m => m.Groups["t"].Value).Distinct().Count() <= 2 && !TokenRx.Matches(when).Any(m => m.Groups["h1"].Success);
    }

    /// <summary>
    /// Tappe che cominciano in quel giorno secondo le tornate: le bande che si seguono o si accavallano (Lazio: 144 alle 8, 432 alle 12)
    /// sono una tappa sola, che comincia con la prima tornata scritta nella definizione e finisce con l'ultima.
    /// </summary>
    internal static List<(DateTime Start, DateTime End)> OfDay(ContestDefinition def, IReadOnlyList<ContestRound> rounds, DateOnly day)
    {
        var on = def.Bands.SelectMany(b => ContestRounds.Starting(def, day, b)).Distinct().Where(p => rounds.Contains(p.Round)).ToList();
        var groups = new List<List<RoundPeriod>>();
        foreach (var p in on.OrderBy(p => p.Start))
            if (groups.Count == 0 || p.Start - groups[^1].Max(x => x.End) > SameStage) groups.Add(new() { p }); else groups[^1].Add(p);
        var order = ContestRounds.Of(def).ToList();
        return groups.Select(g => (g.MinBy(p => order.IndexOf(p.Round))!.Start, g.Max(p => p.End))).ToList();
    }

    /// <summary>Le tappe secondo le tornate: le giornate di una stessa data del calendario (Vecchiacchi: sabato 144, domenica 432 e SHF) sono
    /// una tappa sola; le date scritte nelle tornate valgono anche se il calendario non le ha.</summary>
    static IEnumerable<ContestStage> ByRounds(ContestDefinition def, List<ContestDate> dates, DateOnly from, DateOnly to)
    {
        var rounds = ContestRounds.Of(def);
        foreach (var c in dates)
        {
            var l = Enumerable.Range(0, c.End.DayNumber - c.Start.DayNumber + 1).SelectMany(k => OfDay(def, rounds, c.Start.AddDays(k))).ToList();
            if (c.Start != c.End && l.Count > 0) yield return new(l[0].Start, l.Max(x => x.End));
            else foreach (var (s, e) in l) yield return new(s, e);
        }
        for (var d = from; d <= to; d = d.AddDays(1))
            if (!dates.Any(c => c.Start <= d && d <= c.End) && rounds.Any(r => r.Dates.Count > 0 && r.Fits(d)))
                foreach (var (s, e) in OfDay(def, rounds, d)) yield return new(s, e);
    }

    /// <summary>Le tappe del contest che toccano il periodo dato, in ordine.</summary>
    public static List<ContestStage> Between(ContestDefinition def, DateTime fromUtc, DateTime toUtc)
    {
        var res = new List<ContestStage>();
        var lim = TimeLimits.For(def, "");
        DateOnly from = DateOnly.FromDateTime(fromUtc).AddDays(-2), to = DateOnly.FromDateTime(toUtc).AddDays(1);
        var dates = ContestDates.Between(OtherDatesRx.Replace(def.When, " "), def.Modes, from, to);
        if (ContestRounds.Any(def)) return ByRounds(def, dates, from, to).Where(s => s.Start <= toUtc && s.End >= fromUtc).Distinct().OrderBy(x => x.Start).ToList();
        foreach (var d in dates)
        {
            bool sure = lim.StartIsSure || TimesOn(def.When, d.Start).Count > 0 || FirstTimeHolds(def.When, d.Start);
            foreach (var s in lim.StartsOn(d.Start))
            {
                DateTime? e = null;
                if (lim.DurationHours > 0) e = s.AddHours(lim.DurationHours);
                else if (TimesOn(def.When, d.End) is { Count: > 0 } l) e = l.Max(x => x.End);
                if (s <= toUtc && (e ?? s.AddDays(1)) >= fromUtc) res.Add(new(s, e, sure));
            }
        }
        return res.Distinct().OrderBy(x => x.Start).ToList();
    }

    /// <summary>
    /// Log riaperto da solo all'avvio: un log nuovo solo se la tappa dei suoi QSO è finita e un'altra dello stesso contest è in corso o
    /// comincia entro <see cref="Ahead"/>, e l'orario è certo. Se i dati non bastano si avvisa soltanto.
    /// </summary>
    /// <param name="openedByHandUtc">Ultima volta che questo log è stato aperto a mano.</param>
    public static StageAdvice AtStartup(ContestDefinition def, IReadOnlyCollection<Qso> log, DateTime nowUtc, DateTime? startOverrideUtc = null, DateTime? openedByHandUtc = null)
    {
        if (def.IsStationLog || log.Count == 0) return default;
        DateTime first = log.Min(q => q.TimeUtc), last = log.Max(q => q.TimeUtc);
        if (last > nowUtc || OneLog.Contains(def.Id)) return default;
        var lim = TimeLimits.For(def, "");
        // inizio scelto a mano: quella gara dura da lì
        if (startOverrideUtc is DateTime o && (lim.DurationHours <= 0 ? nowUtc < o.AddDays(1) : nowUtc < o.AddHours(lim.DurationHours))) return default;
        List<ContestStage> all; bool dated;
        try
        {
            all = Between(def, first.AddDays(-1), nowUtc + Ahead);
            dated = ContestDates.Next(def, DateOnly.FromDateTime(nowUtc)).Kind is DateKind.Published or DateKind.Computed;
        }
        catch (ArgumentException) { return default; }
        StageAdvice Say(StageAction a, ContestStage? n = null) => new(a, last, n?.Start, n?.End);

        // la tappa di adesso o delle prossime ore (senza la fine nel testo: quella di oggi)
        var next = all.Where(s => (s.End ?? s.Start.Date.AddDays(1)) > nowUtc && s.Start - nowUtc <= Ahead).Cast<ContestStage?>().FirstOrDefault();
        if (next is not { } nx)
            return !dated && all.Count == 0 && nowUtc - last > OldLog ? Say(StageAction.Notice) : default;
        // il log ha già QSO di questa tappa, o di prova fatti poco prima: è il suo
        if (last >= nx.Start - PreContestQsos.MaxLead) return default;
        // una tappa precedente ancora aperta (weekend intero, mezzanotte): non si tocca niente
        var done = all.Where(s => s.Start < nx.Start && log.Any(q => q.TimeUtc >= s.Start && q.TimeUtc < (s.End ?? s.Start.Date.AddDays(1)))).ToList();
        if (done.Any(s => (s.End ?? s.Start.Date.AddDays(1)) > nowUtc)) return default;
        if (openedByHandUtc is DateTime h && nowUtc - h < ByHand && h >= last) return Say(StageAction.Notice, nx);
        return Say(done.Count > 0 && done.All(s => s.End != null) && nx is { End: not null, Sure: true } ? StageAction.NewLog : StageAction.Notice, nx);
    }
}
