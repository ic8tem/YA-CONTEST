// YA-CONTEST — GPL-3.0-or-later
// Log «Attivazione»: referenze di POTA, SOTA, WWFF e castelli (DCI) riconosciute dalla forma, e quanti QSO mancano per l'attivazione
// valida. Le referenze si scrivono a mano: una forma strana dà un avviso, mai un blocco. Gli elenchi si potranno caricare (RefLists).
// Regole lette il 2/1/2027: docs.pota.app/docs/rules.html, SOTA General Rules 1.21, WWFF Global Rules 5.10, regolamento DCI di dcia.it.
using System.Text.RegularExpressions;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Programma di una referenza. Wca: numero mondiale del castello (I-00001), che il DCI chiede insieme al suo.</summary>
public enum RefProgram { Unknown, Pota, Sota, Wwff, Dci, Wca }

/// <summary>Una referenza nella forma ufficiale (IT-1234, I/LO-001, IFF-0001, DCI-CN001).</summary>
public sealed record ActivationRef(RefProgram Program, string Code)
{
    public string Name => Activation.NameOf(Program);
}

/// <summary>Posto per gli elenchi delle referenze: finché un programma non ne ha uno si controlla solo la forma.</summary>
public sealed class RefLists
{
    readonly Dictionary<RefProgram, Dictionary<string, string>> _all = new();
    public void Load(RefProgram p, IEnumerable<(string Code, string Name)> items)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (c, n) in items) d[c.Trim()] = n.Trim();
        _all[p] = d;
    }
    public bool Has(RefProgram p) => _all.TryGetValue(p, out var d) && d.Count > 0;
    /// <summary>Nome del posto; null = non è nell'elenco, o l'elenco non c'è.</summary>
    public string? PlaceOf(ActivationRef r) => _all.TryGetValue(r.Program, out var d) && d.TryGetValue(r.Code.Split('@')[0], out var n) ? n : null;
}

/// <summary>A che punto è l'attivazione di una mia referenza.</summary>
/// <param name="Count">QSO (nel SOTA stazioni diverse) che contano.</param>
public sealed record ActivationProgress(ActivationRef Ref, int Count, int Needed, string Text)
{
    public int Missing => Math.Max(0, Needed - Count);
}

public static class Activation
{
    public const string ContestId = "ATTIVAZIONE";
    /// <summary>Posto della referenza del corrispondente fra i campi ricevuti, dopo l'RST.</summary>
    public const int TheirField = 1;

    public static bool Is(ContestDefinition d) => d.Id == ContestId;

    /// <summary>
    /// Perché il log non esce in Cabrillo; null = si può. I siti dei programmi vogliono ADIF o CSV, e nel Cabrillo si perderebbero le mie
    /// referenze e il modo digitale preciso (FT8 e FT4 diventano «DG»): QSO buoni sembrerebbero doppi.
    /// </summary>
    public static string? NoCabrillo(ContestDefinition d) => Is(d) ? "Un'attivazione non si manda in Cabrillo: usa File › Esporta › File per POTA, SOTA, WWFF e castelli" : null;

    // col trattino il prefisso può avere cifre; senza (in CW capita) solo lettere, se no «IT12345» si leggerebbe in due modi
    static readonly Regex Wwff = new(@"^([A-Z0-9]{1,3}FF)-?(\d{4})$"), Dci = new(@"^DCI-?([A-Z]{2})-?(\d{3})$"), Wca = new(@"^([A-Z])-(\d{5})$"),
        Sota = new(@"^([A-Z0-9]{1,5}/[A-Z0-9]{2})-?(\d{3})$"), Pota = new(@"^(?=.*[A-Z].*-)([A-Z0-9]{1,4})-(\d{4,5})(@[A-Z0-9-]{4,6})?$"), PotaShort = new(@"^([A-Z]{1,4})(\d{4,5})()$");

    public static string NameOf(RefProgram p) => p switch { RefProgram.Pota => "POTA", RefProgram.Sota => "SOTA", RefProgram.Wwff => "WWFF", RefProgram.Dci => "DCI", RefProgram.Wca => "WCA", _ => "" };

    /// <summary>Una referenza scritta a mano; quella di forma sconosciuta resta com'è, con <see cref="RefProgram.Unknown"/>.</summary>
    public static ActivationRef One(string text)
    {
        var t = text.Trim().ToUpperInvariant();
        if (Wwff.Match(t) is { Success: true } w) return new(RefProgram.Wwff, $"{w.Groups[1].Value}-{w.Groups[2].Value}");
        if (Dci.Match(t) is { Success: true } d) return new(RefProgram.Dci, $"DCI-{d.Groups[1].Value}{d.Groups[2].Value}");
        if (Sota.Match(t) is { Success: true } s) return new(RefProgram.Sota, $"{s.Groups[1].Value}-{s.Groups[2].Value}");
        if (Wca.IsMatch(t)) return new(RefProgram.Wca, t);
        var p = Pota.Match(t); if (!p.Success) p = PotaShort.Match(t);
        return p.Success ? new(RefProgram.Pota, $"{p.Groups[1].Value}-{p.Groups[2].Value}{p.Groups[3].Value}") : new(RefProgram.Unknown, t);
    }

    /// <summary>Più referenze insieme, separate da virgola, punto e virgola, «+» o spazio.</summary>
    public static List<ActivationRef> Parse(string? text) =>
        (text ?? "").Split(new[] { ',', ';', '+', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select(One).Distinct().ToList();

    /// <summary>Come si scrive nel log: «IT-1234, IFF-0001».</summary>
    public static string Clean(string? text) => string.Join(", ", Parse(text).Select(r => r.Code));

    /// <summary>Le mie referenze di un QSO: quelle scritte nel QSO, altrimenti quelle del log (<paramref name="own"/>).</summary>
    public static List<ActivationRef> Mine(Qso q, string? own) => Parse(string.IsNullOrEmpty(q.MyRefs) ? own : q.MyRefs);
    public static List<ActivationRef> Theirs(Qso q) => Parse(q.Exch(TheirField));

    const string Shapes = "POTA (IT-1234), SOTA (I/LO-001), WWFF (IFF-0001) o DCI (DCI-CN001)";

    /// <summary>Che cosa non torna nelle referenze scritte. Solo avvisi: si registra lo stesso.</summary>
    /// <param name="mine">Sono le mie: il DCI ne ammette una per volta.</param>
    public static List<string> Warnings(string? text, bool mine = false, RefLists? lists = null)
    {
        var l = Parse(text);
        var res = l.Where(r => r.Program == RefProgram.Unknown).Select(r => $"«{r.Code}» non ha la forma di una referenza {Shapes}").ToList();
        res.AddRange(l.Where(r => lists?.Has(r.Program) == true && lists.PlaceOf(r) == null).Select(r => $"{r.Code} non è nell'elenco {r.Name}"));
        if (mine && l.Count(r => r.Program == RefProgram.Dci) > 1) res.Add("il regolamento DCI ammette una sola referenza DCI per volta");
        if (mine && l.Any(r => r.Program == RefProgram.Dci) && !l.Any(r => r.Program == RefProgram.Wca)) res.Add("il DCI chiede anche la referenza WCA del castello (es. I-00001)");
        return res;
    }

    /// <summary>«da parco a parco: POTA IT-1234», o «referenza: …» se il programma non è uno dei miei. Null = niente da dire.</summary>
    public static string? Describe(string? theirs, string? mine, RefLists? lists = null)
    {
        var t = Parse(theirs).Where(r => r.Program != RefProgram.Unknown).ToList();
        if (t.Count == 0) return null;
        var my = Parse(mine).Select(r => r.Program).ToHashSet();
        var both = t.Where(r => my.Contains(r.Program)).Select(r => r.Program).ToHashSet();
        var what = both.Count == 0 ? "referenza" : both.Contains(RefProgram.Pota) || both.Contains(RefProgram.Wwff) ? "da parco a parco" : both.Contains(RefProgram.Sota) ? "da cima a cima" : "da castello a castello";
        return what + ": " + string.Join(", ", t.Select(r => (r.Program == RefProgram.Dci ? "" : r.Name + " ") + r.Code + (lists?.PlaceOf(r) is { Length: > 0 } n ? $" ({n})" : "")));
    }

    // ------------------------------------------------------------------ che cosa conta
    /// <summary>Il QSO conta per il programma: non annullato, e nel POTA e nel SOTA non fatto con un ripetitore terrestre.</summary>
    public static bool Valid(RefProgram p, Qso q) => !q.XQso && !(q.PropMode == "RPT" && p is RefProgram.Pota or RefProgram.Sota);

    static string ModeName(Qso q) { var (m, s) = AdifWriter.AdifMode(q); return m != "SSB" && s.Length > 0 ? s : m; }

    /// <summary>
    /// Chiave dei doppi di ogni programma. POTA: nominativo, banda, modo, giorno UTC e parco del corrispondente. WWFF: nominativo, banda,
    /// modo e giorno. DCI: nominativo, banda e modo, anche in giorni diversi. Nel SOTA si manda tutto il log: null.
    /// </summary>
    public static string? DupeKey(RefProgram p, Qso q)
    {
        var k = $"{q.Call.ToUpperInvariant()}|{q.Band}|{ModeName(q)}";
        return p switch
        {
            RefProgram.Pota => $"{k}|{q.TimeUtc:yyyyMMdd}|{string.Join("+", Theirs(q).Where(r => r.Program == p).Select(r => r.Code))}",
            RefProgram.Wwff => $"{k}|{q.TimeUtc:yyyyMMdd}",
            RefProgram.Dci => k,
            _ => null,
        };
    }

    static string Left(int n) => n == 1 ? "manca 1" : $"mancano {n}";

    /// <summary>A che punto sono le mie referenze di adesso; WCA e forme sconosciute non hanno un conto.</summary>
    public static List<ActivationProgress> Progress(IReadOnlyCollection<Qso> log, string? own, DateTime nowUtc) =>
        Parse(own).Where(r => r.Program is not (RefProgram.Unknown or RefProgram.Wca)).Select(r => Of(r, log.Where(q => Valid(r.Program, q) && Mine(q, own).Contains(r)).ToList(), nowUtc.Date)).ToList();

    static ActivationProgress Of(ActivationRef r, List<Qso> l, DateTime today)
    {
        int Keys(IEnumerable<Qso> x) => x.Select(q => DupeKey(r.Program, q)).Distinct().Count();
        switch (r.Program)
        {
            case RefProgram.Pota:
            {
                const int need = 10;
                int n = Keys(l.Where(q => q.TimeUtc.Date == today)), y = Keys(l.Where(q => q.TimeUtc.Date == today.AddDays(-1)));
                return new(r, n, need, $"POTA {r.Code}: " + (n >= need ? $"valida, {n} QSO oggi (UTC)" : $"{n} di {need} oggi (UTC), {Left(need - n)}") + (y > 0 ? $"; ieri {y}{(y < need ? ", non bastano" : "")}" : ""));
            }
            case RefProgram.Sota:
            {
                // un QSO vale già come attivazione, i punti vogliono 4 stazioni diverse; il giorno solo per prudenza
                const int need = 4;
                int Calls(DateTime d) => l.Where(q => q.TimeUtc.Date == d).Select(q => CallVariants.Base(q.Call)).Distinct().Count();
                int n = Calls(today), y = Calls(today.AddDays(-1));
                return new(r, n, need, $"SOTA {r.Code}: " + (n >= need ? $"punti presi, {n} stazioni oggi (UTC)" : $"{n} stazioni di {need} oggi (UTC), {Left(need - n)} per i punti") + (y > 0 ? $"; ieri {y}" : ""));
            }
            case RefProgram.Wwff:
            {
                const int need = 44; int n = Keys(l);
                return new(r, n, need, $"WWFF {r.Code}: " + (n >= need ? $"valida, {n} QSO" : $"{n} di {need} in questo log, {Left(need - n)}"));
            }
            default:
            {
                // 50 QSO in HF o 15 in VHF (50 e 144 MHz); in HF i 40 e i 20 m sono obbligatori; più di 30 minuti
                var vhf = l.Where(q => q.Band is "6" or "2").ToList(); var hf = l.Where(q => Band.FromName(q.Band) is { HighKHz: < 30000 }).ToList();
                int h = Keys(hf), v = Keys(vhf); bool useV = v >= 15 && h < 50 || h == 0 && v > 0;
                int n = useV ? v : h, need = useV ? 15 : 50; var use = useV ? vhf : hf; var more = new List<string>();
                if (!useV && h > 0) more.AddRange(new[] { "40", "20" }.Where(b => !hf.Any(q => q.Band == b)).Select(b => $"nessun QSO in {b} m"));
                if (use.Count > 0 && use.Max(q => q.TimeUtc) - use.Min(q => q.TimeUtc) <= TimeSpan.FromMinutes(30)) more.Add("serve più di mezz'ora");
                var band = useV ? "VHF" : "HF";
                return new(r, n, need, $"{r.Code}: " + (n >= need ? $"{n} QSO in {band}, bastano" : $"{n} di {need} in {band}, {Left(need - n)}") + string.Concat(more.Select(m => "; " + m)));
            }
        }
    }

    // ------------------------------------------------------------------ esportazione ADIF di tutto il log
    /// <summary>Campi ADIF delle referenze per l'esportazione normale e gli altri programmi; i file per i siti li fa <see cref="ActivationFiles"/>.</summary>
    public static IEnumerable<(string Name, string Value)> AdifFields(Qso q, string? own)
    {
        var my = Mine(q, own); if (my.Count == 0) yield break;
        foreach (var f in Fields("MY_", my)) yield return f;
        foreach (var f in Fields("", Theirs(q))) yield return f;
        yield return ("APP_YACONTEST_MYREFS", string.Join(", ", my.Select(r => r.Code)));
    }

    static IEnumerable<(string, string)> Fields(string pre, List<ActivationRef> l)
    {
        var known = l.Where(r => r.Program != RefProgram.Unknown).ToList(); if (known.Count == 0) yield break;
        yield return (pre + "SIG", known[0].Name); yield return (pre + "SIG_INFO", known[0].Code);
        if (known.Where(r => r.Program == RefProgram.Pota).Select(r => r.Code).ToList() is { Count: > 0 } p) yield return (pre + "POTA_REF", string.Join(",", p));
        if (known.FirstOrDefault(r => r.Program == RefProgram.Sota) is { } s) yield return (pre + "SOTA_REF", s.Code);
        if (known.FirstOrDefault(r => r.Program == RefProgram.Wwff) is { } w) yield return (pre + "WWFF_REF", w.Code);
    }
}
