// YA-CONTEST — GPL-3.0-or-later
// Prossima data di un contest, ricavata dal testo «when» della definizione: le date scritte con l'anno («2027: 13–14 marzo»)
// valgono come pubblicate (salvo «2027 (presunta): …» o «(calcolata dalla regola)»); altrimenti si calcola dalla regola («secondo weekend completo di marzo»); se il testo dà solo
// il mese («una domenica di luglio») resta il mese. Serve a mettere in ordine l'elenco dei contest.
using System.Globalization;
using System.Text.RegularExpressions;

namespace YaContest.Core.Contest;

public enum DateKind { None, Published, Computed, MonthOnly, Past }

public readonly record struct ContestDate(DateKind Kind, DateOnly Start, DateOnly End)
{
    static readonly CultureInfo It = CultureInfo.GetCultureInfo("it-IT");
    static readonly string[] M = { "gen", "feb", "mar", "apr", "mag", "giu", "lug", "ago", "set", "ott", "nov", "dic" };
    static readonly string[] G = { "dom", "lun", "mar", "mer", "gio", "ven", "sab" };

    // nelle altre lingue i nomi brevi vengono dalla cultura (Lang): il testo serve solo a video
    static string Mese(int m) => Lang.Active ? Lang.Culture.DateTimeFormat.GetAbbreviatedMonthName(m) : M[m - 1];
    static string Giorno(DayOfWeek g) => Lang.Active ? Lang.Culture.DateTimeFormat.GetAbbreviatedDayName(g) : G[(int)g];

    /// <summary>«sab 13–14 mar 2027»; «≈» davanti se è calcolata dalla regola, solo il mese se il giorno non è fissato.</summary>
    public override string ToString() => Kind switch
    {
        DateKind.None => "—",
        DateKind.MonthOnly => $"{Mese(Start.Month)} {Start.Year} (giorno da fissare)",
        DateKind.Computed => "≈ " + Range(),
        DateKind.Past => Range() + " (passata)",
        _ => Range(),
    };

    string Range()
    {
        var a = $"{Giorno(Start.DayOfWeek)} {Start.Day}";
        if (End <= Start) return $"{a} {Mese(Start.Month)} {Start.Year}";
        if (End.Month == Start.Month && End.Year == Start.Year) return $"{a}–{End.Day} {Mese(Start.Month)} {Start.Year}";
        return $"{a} {Mese(Start.Month)} – {End.Day} {Mese(End.Month)} {End.Year}";
    }
}

public static class ContestDates
{
    const string Months = "gennaio|febbraio|marzo|aprile|maggio|giugno|luglio|agosto|settembre|ottobre|novembre|dicembre";
    const string Days = @"domenica|lunedì|martedì|mercoledì|giovedì|venerdì|sabato|dom\.|sab\.";
    const string Nth = @"prim[oa]|second[oa]|terz[oa]|quart[oa]|quint[oa]|ultim[oa]|penultim[oa]|[1-5][°ª]";
    const RegexOptions O = RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;

    // giorno e mese: «13 marzo», «13–14 marzo», «31 ottobre–1 novembre», «13/3», «13–14/3»
    static readonly Regex DayRx = new($@"(?<![\d/,.:–-])(?<d>\d{{1,2}})[°ª]?(?:(?:\s*[–-]\s*|\s+e\s+)(?<e>\d{{1,2}}))?\s+(?<m>{Months})\b(?:\s*[–-]\s*(?<e2>\d{{1,2}})\s+(?<m2>{Months})\b)?(?:\s+(?<y>20\d\d)\b)?"
        + @"|(?<![\d/,.:])(?<d>\d{1,2})(?:[–-](?<e>\d{1,2}))?/(?<n>1[0-2]|0?[1-9])(?![\d/]|\s*(?:cm|m|MHz|GHz)\b)", O);
    static readonly Regex YearRx = new(@"(?<![\d–/-])20\d\d(?![\d])", O);
    // «secondo weekend completo di marzo, maggio e luglio», «domenica del terzo weekend completo di maggio», «3° sab. giugno», «primo lunedì di ogni mese»
    static readonly Regex RuleRx = new($@"(?:(?<pre>sabato|domenica)\s+(?:de|di)l(?:l')?\s*)?(?<n>{Nth})\s+(?<w>weekend|fine settimana|{Days})(?:\s+(?:e\s+domenica\s+)?(?:complet[oi]|inter[oi]))*(?:\s+e\s+domenica)?"
        + $@"(?:\s*\([^)]*\))?(?:\s+(?:(?<all>(?:di\s+ogni|del)\s+mese)|del\s+(?<q>primo|secondo|terzo)\s+mese\s+di\s+ogni\s+trimestre|(?:di\s+|a\s+)?(?<ms>(?:{Months})(?:(?:\s*,\s*|\s+ed?\s+)(?:{Months})\b)*)))?", O);
    static readonly Regex MonthRx = new($@"\b({Months})\b", O);

    static int MonthNo(string s) => Array.IndexOf(Months.Split('|'), s.ToLowerInvariant()) + 1;
    static DayOfWeek? Dow(string s) => s.ToLowerInvariant()[..3] switch
    {
        "dom" => DayOfWeek.Sunday, "lun" => DayOfWeek.Monday, "mar" => DayOfWeek.Tuesday, "mer" => DayOfWeek.Wednesday,
        "gio" => DayOfWeek.Thursday, "ven" => DayOfWeek.Friday, "sab" => DayOfWeek.Saturday, _ => null,
    };
    static int NthNo(string s) => char.IsDigit(s[0]) ? s[0] - '0' : s.ToLowerInvariant()[..3] switch { "pri" => 1, "sec" => 2, "ter" => 3, "qua" => 4, "qui" => 5, "pen" => -2, _ => -1 };
    static DateOnly? Date(int y, int m, int d) => m is >= 1 and <= 12 && d >= 1 && d <= DateTime.DaysInMonth(y, m) ? new DateOnly(y, m, d) : null;

    static DateOnly? NthDay(int y, int m, DayOfWeek w, int n, bool fullWeekend = false)
    {
        var l = new List<DateOnly>();
        for (int d = 1; d <= DateTime.DaysInMonth(y, m); d++) { var x = new DateOnly(y, m, d); if (x.DayOfWeek == w && (!fullWeekend || x.AddDays(1).Month == m)) l.Add(x); }
        int i = n > 0 ? n - 1 : l.Count + n;
        return i >= 0 && i < l.Count ? l[i] : null;
    }

    static DateOnly Easter(int y)
    {
        int a = y % 19, b = y / 100, c = y % 100, d = b / 4, e = b % 4, f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30,
            i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, m = (a + 11 * h + 22 * l) / 451, n = h + l - 7 * m + 114;
        return new DateOnly(y, n / 31, n % 31 + 1);
    }

    /// <summary>Testi che valgono per due contest («CW secondo weekend… agosto, SSB secondo weekend… settembre»): resta la parte del modo giusto.</summary>
    static string OnlyMode(string t, IReadOnlyList<string> modes)
    {
        if (modes.Count != 1) return t;
        var ms = Regex.Matches(t, $@"\b(?<k>CW|SSB):?\s+(?=(?:{Nth})\s|\d{{1,2}}[–-]\d{{1,2}}\s)", O).ToList();
        if (ms.Select(m => m.Groups["k"].Value.ToUpperInvariant()).Distinct().Count() < 2 || !ms.Any(m => m.Groups["k"].Value.Equals(modes[0], StringComparison.OrdinalIgnoreCase))) return t;
        var c = t.ToCharArray();
        for (int i = 0; i < ms.Count; i++)
        {
            if (ms[i].Groups["k"].Value.Equals(modes[0], StringComparison.OrdinalIgnoreCase)) continue;
            int to = i + 1 < ms.Count ? ms[i + 1].Index : t.Length;
            for (int k = ms[i].Index; k < to; k++)
            {
                if (YearRx.Match(t, k) is { Success: true } y && y.Index == k) { k += 3; continue; }   // «(2027:» vale anche per il modo dopo
                if (c[k] is not ('(' or ')' or ':' or '\n')) c[k] = ' ';
            }
        }
        return new string(c);
    }

    /// <summary>Date scritte con il loro anno: l'anno davanti vale fino alla parentesi che lo chiude o all'anno dopo.</summary>
    static List<(DateOnly S, DateOnly E, bool Sure)> Published(string t)
    {
        var res = new List<(DateOnly, DateOnly, bool)>();
        // «2027 (presunta, non annunciata): 21/2», «2027 (calcolate dalla regola): …»: quell'anno non è pubblicato
        var years = YearRx.Matches(t).ToDictionary(m => m.Index, m => int.Parse(m.Value, CultureInfo.InvariantCulture)
            * (Regex.IsMatch(t[(m.Index + 4)..], @"^\s*\([^)]*(?:presunt|calcolat|dalla regola)", O) ? -1 : 1));
        var days = DayRx.Matches(t).ToDictionary(m => m.Index);
        var scope = new Stack<int?>(); int? cur = null;
        for (int i = 0; i < t.Length; i++)
        {
            if (t[i] == '(') { scope.Push(cur); continue; }
            if (t[i] == ')') { cur = scope.Count > 0 ? scope.Pop() : null; continue; }
            if (t[i] == '\n') { cur = null; scope.Clear(); continue; }
            if (days.TryGetValue(i, out var m))
            {
                int? y = m.Groups["y"].Success ? int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture) : cur;
                if (y is { } yy && One(m, Math.Abs(yy)) is { } r) res.Add((r.Item1, r.Item2, yy > 0));
                i = m.Index + m.Length - 1; continue;
            }
            if (years.TryGetValue(i, out var ny)) { cur = ny; i += 3; }
        }
        return res;
    }

    static (DateOnly, DateOnly)? One(Match m, int y)
    {
        int mo = m.Groups["n"].Success ? int.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) : MonthNo(m.Groups["m"].Value);
        int I(string g) => int.Parse(m.Groups[g].Value, CultureInfo.InvariantCulture);
        if (Date(y, mo, I("d")) is not { } s) return null;
        var e = m.Groups["e2"].Success ? Date(y, MonthNo(m.Groups["m2"].Value), I("e2")) : m.Groups["e"].Success ? Date(y, mo, I("e")) : s;
        // «7–8» e «7 e 8» sono un fine settimana; giorni lontani («6 e 20 marzo») sono due date: qui basta la prima
        return (s, e is { } x && x > s && (m.Groups["e2"].Success || x.DayNumber - s.DayNumber <= 3) ? x : s);
    }

    /// <summary>Date dell'anno <paramref name="y"/> secondo la regola scritta nel testo.</summary>
    static List<(DateOnly S, DateOnly E)> FromRule(string rule, int y, bool friday)
    {
        var res = new List<(DateOnly, DateOnly)>();
        void Add(DateOnly? s, int days = 0) { if (s is { } x) res.Add((x, x.AddDays(days))); }
        if (Regex.IsMatch(rule, @"lunedì di Pasqua", O)) { Add(Easter(y).AddDays(1)); return res; }
        if (Regex.IsMatch(rule, @"domenica di Pasqua", O)) { Add(Easter(y)); return res; }
        if (Regex.IsMatch(rule, @"ogni mese, la domenica più vicina al 15", O))
        { for (int m = 1; m <= 12; m++) Add(Enumerable.Range(12, 7).Select(d => new DateOnly(y, m, d)).First(d => d.DayOfWeek == DayOfWeek.Sunday)); return res; }
        if (Regex.Match(rule, $@"(?<n>primo) sabato dopo il 1° (?<m>{Months})", O) is { Success: true } af)
        { var d = new DateOnly(y, MonthNo(af.Groups["m"].Value), 2); while (d.DayOfWeek != DayOfWeek.Saturday) d = d.AddDays(1); Add(d); return res; }
        if (Regex.Match(rule, $@"ogni (?:settimana[^:]*:\s*)?(?<w>{Days})(?!\s+(?:di|del))", O) is { Success: true } wk && !Regex.IsMatch(rule[..wk.Index], $@"(?:{Nth})\s*$", O))
        {
            var ws = Regex.Matches(rule[wk.Index..], $@"\b({Days})", O).Select(m => Dow(m.Value)).Distinct().ToList();
            for (var d = new DateOnly(y, 1, 1); d.Year == y; d = d.AddDays(1)) if (ws.Contains(d.DayOfWeek)) Add(d);
            return res;
        }
        var ms = RuleRx.Matches(rule).ToList();
        // «144 MHz 1° martedì, 432 MHz 2° martedì»: senza mese valgono per tutti i mesi, ma solo se nessuna regola ha il suo mese
        bool named = ms.Any(m => m.Groups["ms"].Success || m.Groups["q"].Success);
        foreach (var m in ms)
        {
            IEnumerable<int> months;
            if (m.Groups["ms"].Success) months = MonthRx.Matches(m.Groups["ms"].Value).Select(x => MonthNo(x.Value));
            else if (m.Groups["q"].Success) { int q = NthNo(m.Groups["q"].Value); months = new[] { q, q + 3, q + 6, q + 9 }; }
            else if (m.Groups["all"].Success || !named && !Regex.IsMatch(rule[(m.Index + m.Length)..], @"^\s*\d{1,2}\s")) months = Enumerable.Range(1, 12);
            else continue;
            int n = NthNo(m.Groups["n"].Value); var w = m.Groups["w"].Value.ToLowerInvariant();
            foreach (var mo in months)
            {
                if (w is "weekend" or "fine settimana")
                {
                    var s = NthDay(y, mo, DayOfWeek.Saturday, n, true);
                    var pre = m.Groups["pre"].Value.ToLowerInvariant();
                    // «venerdì 2200 – domenica 1559»: comincia il giorno prima del sabato
                    if (pre.Length == 0 && friday) { if (s is { } fr) res.Add((fr.AddDays(-1), fr.AddDays(1))); continue; }
                    if (pre == "domenica") Add(s?.AddDays(1)); else Add(s, pre == "sabato" ? 0 : 1);
                }
                else Add(NthDay(y, mo, Dow(w)!.Value, n));
            }
        }
        // date fisse: «1° gennaio», «dal 1 maggio … al 31 luglio»
        var fix = DayRx.Matches(rule).Where(m => m.Groups["m"].Success && !Regex.IsMatch(rule[..m.Index], @"(?:dopo il|intorno al|mai il|prima del|metà)\s*$", O)).ToList();
        if (fix.Count >= 2 && Regex.IsMatch(rule[(fix[0].Index + fix[0].Length)..fix[1].Index], @"^(?:\s+\d\d:\d\d)?(?:\s+UTC)?\s*(?:al|–)\s*$", O)
            && One(fix[0], y) is { } a && One(fix[1], y) is { } b) { res.Add((a.Item1, b.Item2)); fix.Clear(); }
        foreach (var m in fix)
            if (One(m, y) is { } r)
            {
                if (rule[(m.Index + m.Length)..].TrimStart().StartsWith("o il sabato precedente", StringComparison.OrdinalIgnoreCase)) while (r.Item1.DayOfWeek != DayOfWeek.Saturday) r = (r.Item1.AddDays(-1), r.Item1.AddDays(-1));
                res.Add(r);
            }
        return res;
    }

    /// <summary>Il testo della regola: prima riga, senza le date con l'anno e senza le eccezioni fra parentesi.</summary>
    static string RuleText(string t)
    {
        t = t.Split('\n')[0];
        // «mercoledì 12 agosto 2026»: è una data di quell'anno, non una regola
        t = DayRx.Replace(t, m => m.Groups["y"].Success ? " " : m.Value);
        t = Regex.Replace(t, @"\((?=[^()]*(?:20\d\d|mai il|se il|lo stesso|una settimana))[^()]*(?:\([^()]*\)[^()]*)*\)", " ");
        return Regex.Replace(t, @"20\d\d\b[^.;]*", " ");
    }

    /// <summary>Tutte le date del contest che toccano il periodo dato, in ordine: serate e tappe comprese.</summary>
    public static List<ContestDate> Between(string when, IReadOnlyList<string> modes, DateOnly from, DateOnly to)
    {
        var res = new List<ContestDate>();
        if (string.IsNullOrWhiteSpace(when)) return res;
        var (pub, rule, friday) = Read(when, modes);
        for (int y = from.Year; y <= to.Year; y++)
            res.AddRange(Year(pub, rule, friday, y).Where(x => x.E >= from && x.S <= to).Select(x => new ContestDate(x.Sure ? DateKind.Published : DateKind.Computed, x.S, x.E)));
        return res.Distinct().OrderBy(x => x.Start).ToList();
    }

    static (List<(DateOnly S, DateOnly E, bool Sure)> Pub, string Rule, bool Friday) Read(string when, IReadOnlyList<string> modes)
    {
        var t = OnlyMode(when.Replace("’", "'"), modes);
        return (Published(t), RuleText(t), Regex.IsMatch(when, @"\d{4}Z?\s+venerdì\s+[–-]|venerdì\s+\d{4}Z?\s+[–-]", O));
    }

    /// <summary>Le date di un anno: quelle pubblicate, se ci sono, altrimenti quelle della regola.</summary>
    static List<(DateOnly S, DateOnly E, bool Sure)> Year(List<(DateOnly S, DateOnly E, bool Sure)> pub, string rule, bool friday, int y)
    {
        var known = pub.Where(x => x.S.Year == y).ToList();
        return known.Count > 0 ? known : FromRule(rule, y, friday).Select(x => (x.S, x.E, Sure: false)).ToList();
    }

    /// <summary>Prossima data del contest da <paramref name="today"/> (UTC) in poi; un contest in corso conta ancora.</summary>
    public static ContestDate Next(ContestDefinition d, DateOnly today) => Next(d.When, d.Modes, today);

    // interpretare il testo costa circa un millisecondo e si chiede per ogni quarto d'ora e banda del log: la risposta per quel giorno non cambia
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(string When, string Modes, DateOnly Day), ContestDate> Known = new();
    const int MaxKnown = 4000;

    public static ContestDate Next(string when, IReadOnlyList<string> modes, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(when)) return default;
        var key = (when, string.Join(",", modes), today);
        if (Known.TryGetValue(key, out var d)) return d;
        d = Compute(when, modes, today);
        if (Known.Count >= MaxKnown) Known.Clear();
        return Known[key] = d;
    }

    static ContestDate Compute(string when, IReadOnlyList<string> modes, DateOnly today)
    {
        var (pub, rule, friday) = Read(when, modes);
        bool any = false;
        for (int y = today.Year; y <= today.Year + 2; y++)
        {
            var from = Year(pub, rule, friday, y);
            any |= from.Count > 0 && !pub.Any(x => x.S.Year == y);
            var next = from.Where(x => x.E >= today).OrderBy(x => x.S).ToList();
            if (next.Count > 0) return new(next[0].Sure ? DateKind.Published : DateKind.Computed, next[0].S, next[0].E);
        }
        if (!any && MonthRx.Match(rule) is { Success: true } mm)
        {
            int mo = MonthNo(mm.Value), y = today.Year;
            // se quest'anno la data era nota ed è passata, si parla dell'anno dopo
            if (mo < today.Month || pub.Any(x => x.S.Year == y)) y++;
            return new(DateKind.MonthOnly, new DateOnly(y, mo, 1), new DateOnly(y, mo, DateTime.DaysInMonth(y, mo)));
        }
        if (pub.Count > 0) { var l = pub.OrderBy(x => x.S).Last(); return new(DateKind.Past, l.S, l.E); }
        return default;
    }
}
