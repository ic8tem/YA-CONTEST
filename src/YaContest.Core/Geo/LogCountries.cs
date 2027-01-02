// YA-CONTEST — GPL-3.0-or-later
// Paesi corretti a mano che valgono per un log solo, uguali su tutte le postazioni del multi-operatore. Stanno nel log, non fra le
// eccezioni personali (CallExceptions): finita la gara i dati di ogni operatore restano i suoi.
//
// REGOLA per due correzioni diverse dello stesso nominativo: vale l'ultima fatta. «Ultima» = versione più alta, che è l'ora della correzione
// ma sempre più alta di quelle già viste: chi corregge dopo aver visto l'altra vince anche con l'orologio indietro. A pari versione vince la
// postazione più avanti in ordine alfabetico, poi il paese e le zone: un ordine completo, quindi il risultato è lo stesso su tutti i PC
// qualunque sia l'ordine d'arrivo. Togliere una correzione è una correzione anche lei («come in cty.dat») e segue la stessa regola.
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace YaContest.Core.Geo;

/// <summary>Il paese di un nominativo in un log. <see cref="Prefix"/> vuoto = come in cty.dat, anche per chi ha un'eccezione sua.</summary>
public sealed record LogCountry
{
    public string Call { get; init; } = "";
    public string Prefix { get; init; } = "";
    public int? Cq { get; init; }
    public int? Itu { get; init; }
    /// <summary>La postazione che l'ha deciso.</summary>
    public string By { get; init; } = "";
    public long Rev { get; init; }

    /// <summary>Tolta: vale cty.dat.</summary>
    [JsonIgnore] public bool Off => Prefix.Length == 0;

    public CallException? ToException() => Off ? null : new CallException(Call, Prefix, Cq, Itu);

    internal static int Compare(LogCountry a, LogCountry b)
    {
        int c = a.Rev.CompareTo(b.Rev);
        if (c == 0) c = string.CompareOrdinal(a.By, b.By);
        if (c == 0) c = string.CompareOrdinal(a.Prefix, b.Prefix);
        if (c == 0) c = (a.Cq ?? 0).CompareTo(b.Cq ?? 0);
        return c != 0 ? c : (a.Itu ?? 0).CompareTo(b.Itu ?? 0);
    }

    static readonly Regex CallRx = new(@"^[A-Z0-9/]{3,20}\z", RegexOptions.CultureInvariant), PrefixRx = new(@"^[A-Za-z0-9/]{0,12}\z", RegexOptions.CultureInvariant);

    /// <summary>Arriva da un altro PC: si prende solo se è scritto come si deve.</summary>
    internal bool IsValid => CallRx.IsMatch(Call ?? "") && PrefixRx.IsMatch(Prefix ?? "") && (By ?? "").Length is > 0 and <= 40 && Rev is >= 0 and < long.MaxValue / 2 && Cq is null or (>= 1 and <= 40) && Itu is null or (>= 1 and <= 90);
}

/// <summary>Una correzione cambiata: com'era prima (null = non ce n'era una) e com'è adesso.</summary>
public sealed record CountryChange(LogCountry? Before, LogCountry Now);

/// <summary>Le correzioni di un log. Si legge da più thread: ogni modifica mette un elenco nuovo al posto del vecchio.</summary>
public sealed class LogCountries
{
    /// <summary>Oltre non si va: un PC impazzito non deve riempire il log degli altri.</summary>
    public const int Max = 2000;
    /// <summary>Le eccezioni che l'operatore aveva già entrano con versioni piccole: perdono sempre contro una correzione fatta in questo log.</summary>
    const long FirstReal = 1L << 32;

    readonly object _lock = new();
    volatile Dictionary<string, (LogCountry Rec, CallException? As)> _by = new(StringComparer.Ordinal);

    public int Count => _by.Count;
    public List<LogCountry> All => _by.Values.Select(x => x.Rec).OrderBy(x => x.Call, StringComparer.Ordinal).ToList();
    public LogCountry? Find(string call) => _by.TryGetValue(call, out var r) ? r.Rec : null;
    internal bool TryGet(string call, out CallException? mine) { bool ok = _by.TryGetValue(call, out var r); mine = r.As; return ok; }

    void Put(IEnumerable<LogCountry> recs)
    {
        var d = new Dictionary<string, (LogCountry, CallException?)>(_by, StringComparer.Ordinal);
        foreach (var r in recs) d[r.Call] = (r, r.ToException());
        _by = d;
    }

    static string Name(string station) => station.Trim().ToUpperInvariant() is { Length: > 0 } s ? s : "?";
    long NextRev(DateTime nowUtc) => Math.Max(nowUtc.Ticks, _by.Count == 0 ? 0 : _by.Values.Max(x => x.Rec.Rev) + 1);

    LogCountry Write(LogCountry r, string by, DateTime nowUtc)
    {
        lock (_lock)
        {
            r = r with { Call = r.Call.Trim().ToUpperInvariant(), By = Name(by), Rev = NextRev(nowUtc) };
            Put(new[] { r });
            return r;
        }
    }

    /// <summary>L'operatore di questa postazione ha detto di che paese è.</summary>
    public LogCountry Set(CallException e, string by, DateTime nowUtc) => Write(new LogCountry { Call = e.Call, Prefix = e.Prefix, Cq = e.CqZone, Itu = e.ItuZone }, by, nowUtc);

    /// <summary>Di nuovo come in cty.dat, per tutti.</summary>
    public LogCountry Remove(string call, string by, DateTime nowUtc) => Write(new LogCountry { Call = call }, by, nowUtc);

    /// <summary>
    /// Le eccezioni che questo operatore aveva già, all'inizio del collegamento: entrano nel log, o i punti degli altri PC non tornerebbero.
    /// Non tolgono niente di quello che si è deciso in questo log. Restituisce quelle entrate o cambiate.
    /// </summary>
    public List<LogCountry> Seed(IEnumerable<CallException> mine, string by)
    {
        var res = new List<LogCountry>(); by = Name(by);
        lock (_lock)
        {
            foreach (var e in mine)
            {
                if (_by.Count + res.Count >= Max) break;
                var r = new LogCountry { Call = e.Call.Trim().ToUpperInvariant(), Prefix = e.Prefix, Cq = e.CqZone, Itu = e.ItuZone, By = by };
                if (!r.IsValid) continue;
                if (Find(r.Call) is { } old)
                {
                    if (old.Rev >= FirstReal || (old.Prefix, old.Cq, old.Itu) == (r.Prefix, r.Cq, r.Itu)) continue;
                    if (old.By == by) r = r with { Rev = old.Rev + 1 };   // cambiata da questo operatore a collegamento spento
                    else if (LogCountry.Compare(r, old) <= 0) continue;
                }
                res.Add(r);
            }
            if (res.Count > 0) Put(res);
        }
        return res;
    }

    /// <summary>Correzioni arrivate da altre postazioni: restano quelle che vincono. Restituisce quelle cambiate qui.</summary>
    public List<CountryChange> Apply(IEnumerable<LogCountry?> incoming)
    {
        var res = new Dictionary<string, CountryChange>(StringComparer.Ordinal);
        lock (_lock)
        {
            foreach (var r in incoming)
            {
                if (r is not { IsValid: true }) continue;
                var old = res.TryGetValue(r.Call, out var c) ? c.Now : Find(r.Call);
                if (old == null ? _by.Count + res.Count >= Max : LogCountry.Compare(r, old) <= 0) continue;
                res[r.Call] = new CountryChange(c?.Before ?? Find(r.Call), r);
            }
            if (res.Count > 0) Put(res.Values.Select(x => x.Now));
        }
        return res.Values.ToList();
    }

    /// <summary>Rimette com'era prima di <paramref name="c"/>. Null se intanto è già cambiata di nuovo.</summary>
    public LogCountry? Undo(CountryChange c, string by, DateTime nowUtc)
    {
        lock (_lock)
        {
            if (Find(c.Now.Call) != c.Now) return null;
            return Write(c.Before ?? new LogCountry { Call = c.Now.Call }, by, nowUtc);
        }
    }

    /// <summary>Rilegge quelle scritte nel log.</summary>
    public void Load(IEnumerable<LogCountry?> saved) => Apply(saved);
}
