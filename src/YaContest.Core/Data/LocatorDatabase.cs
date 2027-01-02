// YA-CONTEST — GPL-3.0-or-later
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Core.Geo;

namespace YaContest.Core.Data;

/// <summary>Fonti dei locatori, in ordine di priorità (valore più basso = più affidabile).</summary>
public enum LocatorSource { CallHistory = 0, MasterVhf = 1, Call3 = 2, EmeDb = 3, VhfCsv = 4, Other = 5 }

public sealed record LocatorCandidate(string Locator, LocatorSource Source, string Date = "", int Count = 1);

/// <summary>Risultato di una ricerca: miglior locatore, tutti i candidati e avviso se le fonti indicano quadrati (4 car.) diversi.</summary>
public sealed record LocatorResult(string Call, string? Best, IReadOnlyList<LocatorCandidate> Candidates, bool Conflict, bool Suspicious);

/// <summary>Statistiche di pulizia di un caricamento.</summary>
public sealed class LocatorLoadReport
{
    public int Lines { get; set; }
    public int Added { get; set; }
    public int EmptyCall { get; set; }
    public int ErrorCall { get; set; }
    public int InvalidCall { get; set; }
    public int InvalidLocator { get; set; }
    /// <summary>Nominativi che iniziavano con '0' corretti in 'O' (es. 0E1ABC → OE1ABC).</summary>
    public int ZeroToO { get; set; }
    public override string ToString() =>
        $"righe {Lines}, aggiunti {Added}, call vuoti {EmptyCall}, *ERROR {ErrorCall}, call non validi {InvalidCall}, locatori non validi {InvalidLocator}, 0→O {ZeroToO}";
}

/// <summary>
/// Database dei locatori VHF che combina più fonti: call history personale &gt; MasterVHF.dta &gt; CALL3.TXT &gt;
/// database EME/GHz &gt; vhf.csv del robot IARU.
/// </summary>
public sealed class LocatorDatabase
{
    // nominativo → candidati (quasi sempre uno: un vettore pesa molto meno di una lista). I candidati non si modificano, quindi
    // chi ha lo stesso locatore dalla stessa fonte usa lo stesso oggetto: su 46 000 nominativi sono parecchi MB.
    readonly Dictionary<string, LocatorCandidate[]> _db = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<(string, LocatorSource, string), LocatorCandidate> _shared = new();
    readonly HashSet<string> _suspicious = new(StringComparer.OrdinalIgnoreCase);

    static readonly Regex CallRx = new(@"^([A-Z0-9]{1,4}/)?([A-Z]{1,2}|[0-9][A-Z]{1,2}|[A-Z][0-9])[0-9]{1,4}[A-Z0-9]*[A-Z](/[A-Z0-9]{1,4})?$", RegexOptions.Compiled);

    public int Count => _db.Count;
    public IEnumerable<string> Calls => _db.Keys;
    public IReadOnlyCollection<string> SuspiciousCalls => _suspicious;

    /// <summary>Verifica (approssimata) che una stringa abbia la forma di un nominativo.</summary>
    public static bool LooksLikeCall(string call) => CallRx.IsMatch(call);

    public static bool IsUsableLocator(string loc) => loc.Length >= 4 && Locator.IsValid(loc);

    /// <summary>Pulisce un nominativo: restituisce null se va scartato; segnala la correzione 0→O.</summary>
    public static string? CleanCall(string raw, LocatorLoadReport? rep, out bool zeroFixed)
    {
        zeroFixed = false;
        var c = raw.Trim().Trim('"').Trim().ToUpperInvariant();
        if (c.Length == 0) { if (rep != null) rep.EmptyCall++; return null; }
        if (c.Contains("ERROR")) { if (rep != null) rep.ErrorCall++; return null; }
        if (c[0] == '0')
        {
            var fixedCall = "O" + c.Substring(1);
            if (LooksLikeCall(fixedCall)) { zeroFixed = true; if (rep != null) rep.ZeroToO++; return fixedCall; }
            if (rep != null) rep.InvalidCall++;
            return null;
        }
        if (!LooksLikeCall(c)) { if (rep != null) rep.InvalidCall++; return null; }
        return c;
    }

    /// <summary>Aggiunge un'associazione nominativo/locatore (con pulizia).</summary>
    public bool Add(string call, string locator, LocatorSource source, string date = "", LocatorLoadReport? rep = null)
    {
        if (rep != null) rep.Lines++;
        var c = CleanCall(call, rep, out bool zero);
        if (c == null) return false;
        var l = locator.Trim().Trim('"').Trim().ToUpperInvariant();
        if (!IsUsableLocator(l)) { if (rep != null) rep.InvalidLocator++; return false; }
        if (zero) _suspicious.Add(c);
        if (!_db.TryGetValue(c, out var list)) list = Array.Empty<LocatorCandidate>();
        int i = Array.FindIndex(list, x => x.Source == source && x.Locator == l);
        if (i >= 0) list[i] = list[i] with { Count = list[i].Count + 1, Date = string.IsNullOrEmpty(date) ? list[i].Date : date };
        else
        {
            if (!_shared.TryGetValue((l, source, date), out var cand)) _shared[(l, source, date)] = cand = new LocatorCandidate(l, source, date);
            var more = new LocatorCandidate[list.Length + 1];
            list.CopyTo(more, 0); more[^1] = cand;
            _db[c] = more;
        }
        if (rep != null) rep.Added++;
        return true;
    }

    /// <summary>CALL3.TXT (WSJT-X, W7GJ...): "CALL,GRID,...", commenti "//".</summary>
    public LocatorLoadReport LoadCall3(string text)
    {
        var rep = new LocatorLoadReport();
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim();
            if (l.Length == 0 || l.StartsWith("//") || l.StartsWith("#")) continue;
            var f = l.Split(',');
            if (f.Length < 2) { rep.Lines++; rep.InvalidLocator++; continue; }
            Add(f[0], f[1], LocatorSource.Call3, f.Length > 4 ? f[4].Trim() : "", rep);
        }
        return rep;
    }

    /// <summary>vhf.csv del robot IARU: "call";"locator" in Latin-1.</summary>
    public LocatorLoadReport LoadVhfCsv(byte[] data) => LoadVhfCsv(Encoding.Latin1.GetString(data));

    public LocatorLoadReport LoadVhfCsv(string text)
    {
        var rep = new LocatorLoadReport();
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim();
            if (l.Length == 0) continue;
            var f = l.Split(';');
            if (f.Length < 2) { rep.Lines++; rep.InvalidLocator++; continue; }
            if (rep.Lines == 0 && f[0].Trim('"').Equals("call", StringComparison.OrdinalIgnoreCase)) continue;
            Add(f[0], f[1], LocatorSource.VhfCsv, "", rep);
        }
        return rep;
    }

    /// <summary>vhfdb_eme_ghz.txt: "CALL,LOCATOR,MM/YYYY".</summary>
    public LocatorLoadReport LoadEmeDb(string text)
    {
        var rep = new LocatorLoadReport();
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim();
            if (l.Length == 0 || l.StartsWith("//") || l.StartsWith("#")) continue;
            var f = l.Split(',');
            if (f.Length < 2) { rep.Lines++; rep.InvalidLocator++; continue; }
            Add(f[0], f[1], LocatorSource.EmeDb, f.Length > 2 ? f[2].Trim() : "", rep);
        }
        return rep;
    }

    /// <summary>MasterVHF.dta: voci nominativo+locatore.</summary>
    public LocatorLoadReport LoadMasterVhf(MasterDta dta)
    {
        var rep = new LocatorLoadReport();
        foreach (var e in dta.Calls)
        {
            var (c, l) = MasterDta.SplitVhf(e);
            if (l.Length == 0) { rep.Lines++; rep.InvalidLocator++; continue; }
            Add(c, l, LocatorSource.MasterVhf, dta.Version ?? "", rep);
        }
        return rep;
    }

    /// <summary>Call history personale: usa il primo campo che contiene un locatore valido tra quelli indicati.</summary>
    public LocatorLoadReport LoadCallHistory(CallHistory ch, params string[] fields)
    {
        if (fields.Length == 0) fields = new[] { "Grid", "GridSquare", "Locator", "Loc1", "Exch1" };
        var rep = new LocatorLoadReport();
        foreach (var call in ch.Calls)
        {
            var d = ch.Lookup(call)!;
            string? loc = null;
            foreach (var f in fields)
                if (d.TryGetValue(f, out var v) && IsUsableLocator(v.Trim().ToUpperInvariant())) { loc = v; break; }
            if (loc != null) Add(call, loc, LocatorSource.CallHistory, "", rep);
        }
        return rep;
    }

    public LocatorResult Lookup(string call)
    {
        var c = call.Trim().ToUpperInvariant();
        if (!_db.TryGetValue(c, out var list) || list.Length == 0) return new LocatorResult(c, null, Array.Empty<LocatorCandidate>(), false, false);
        var ordered = list.OrderBy(x => x.Source).ThenByDescending(x => x.Count).ThenByDescending(x => DateKey(x.Date)).ThenByDescending(x => x.Locator.Length).ToList();
        // solo il quadrato dalla fonte migliore («JN54»), il locatore intero da un'altra («JN54AA»): vale quello intero
        if (ordered[0].Locator.Length == 4 && ordered.Find(x => x.Locator.Length >= 6 && x.Locator.StartsWith(ordered[0].Locator, StringComparison.Ordinal)) is { } full)
        { ordered.Remove(full); ordered.Insert(0, full); }
        var squares = ordered.Select(x => x.Locator.Substring(0, 4)).Distinct().Count();
        return new LocatorResult(c, ordered[0].Locator, ordered, squares > 1, _suspicious.Contains(c));
    }

    /// <summary>«JN54AA (CALL3), JN63AA (vhf.csv)»: i locatori diversi che danno le banche dati, il migliore davanti.</summary>
    public static string ConflictText(LocatorResult r) =>
        string.Join(", ", r.Candidates.GroupBy(c => c.Locator[..4]).Take(3).Select(g => $"{g.First().Locator} ({LocatorConfirm.SourceName(g.First().Source)})"));

    /// <summary>"MM/YYYY" → YYYYMM per ordinare per data.</summary>
    static int DateKey(string d)
    {
        var m = Regex.Match(d ?? "", @"^(\d{1,2})/(\d{4})$");
        return m.Success ? int.Parse(m.Groups[2].Value) * 100 + int.Parse(m.Groups[1].Value) : 0;
    }

    /// <summary>Nominativi con più quadrati (4 car.) diversi tra le fonti.</summary>
    /// <summary>Ricerca inversa (VHF): nominativi con un locatore che comincia con <paramref name="prefix"/> (almeno 4 caratteri).</summary>
    public List<string> CallsInLocator(string prefix, int max = 30)
    {
        prefix = prefix.Trim().ToUpperInvariant();
        if (prefix.Length < 4) return new();
        return _db.Where(kv => kv.Value.Any(c => c.Locator.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                  .Select(kv => kv.Key).OrderBy(c => c).Take(max).ToList();
    }

    public IEnumerable<string> Conflicts() => _db.Where(kv => kv.Value.Select(x => x.Locator.Substring(0, 4)).Distinct().Count() > 1).Select(kv => kv.Key);
}
