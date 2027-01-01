// YA-CONTEST — GPL-3.0-or-later
// Spot ricevuti: nessun limite di numero, spariscono solo per età. Con l'RBN possono essere migliaia, perciò si cancellano a
// blocchi e lo stato (doppio, moltiplicatore…) si ricalcola solo quando serve.
namespace YaContest.Core.Contest;

/// <summary>Quanto resta uno spot, in minuti: una durata per quelli scritti da persone e una per quelli automatici.</summary>
public static class SpotAge
{
    public const int Min = 5, Max = 240, Default = 30;
    public static TimeSpan Keep(SpotSource source, int peopleMinutes, int autoMinutes) =>
        TimeSpan.FromMinutes(Math.Clamp(source is SpotSource.Rbn or SpotSource.Skimmer ? autoMinutes : peopleMinutes, Min, Max));
}

/// <summary>Elenco degli spot in ordine d'arrivo.</summary>
public sealed class SpotBook<T> where T : class
{
    readonly Func<T, string> _call;
    readonly Func<T, SpotPlace> _place;
    readonly Func<T, double, T> _at;
    readonly List<T> _all = new();
    Dictionary<string, List<T>>? _byCall = new();   // null = da rifare
    DateTime _swept;

    /// <param name="at">Copia dello spot con un'altra frequenza.</param>
    public SpotBook(Func<T, string> call, Func<T, SpotPlace> place, Func<T, double, T> at) { _call = call; _place = place; _at = at; }

    public IReadOnlyList<T> Items => _all;
    public int Count => _all.Count;
    public int RemoveAll(Predicate<T> match) { int n = _all.RemoveAll(match); if (n > 0) _byCall = null; return n; }

    /// <summary>Spot nuovo. Con <paramref name="onePlace"/> un posto solo per stazione, banda e modo (<see cref="OneSpot"/>);
    /// altrimenti sostituisce solo quello alla stessa frequenza.</summary>
    public void Add(T s, bool onePlace)
    {
        var p = _place(s);
        _byCall ??= _all.GroupBy(_call).ToDictionary(g => g.Key, g => g.ToList());
        if (!_byCall.TryGetValue(_call(s), out var mine)) _byCall[_call(s)] = mine = new();
        var same = mine.ToList();
        List<int> gone; double khz = p.FreqKHz; bool add = true;
        if (onePlace) (add, khz, gone) = OneSpot.Merge(same.Select(_place).ToList(), p);
        else gone = Enumerable.Range(0, same.Count).Where(i => Math.Abs(_place(same[i]).FreqKHz - p.FreqKHz) < OneSpot.SameKHz).ToList();
        foreach (var i in gone)
        {
            var g = same[i];
            mine.RemoveAll(x => ReferenceEquals(x, g));
            int at = _all.FindIndex(x => ReferenceEquals(x, g));
            if (at >= 0) _all.RemoveAt(at);
        }
        if (!add) return;
        if (khz != p.FreqKHz) s = _at(s, khz);
        _all.Add(s); mine.Add(s);
    }

    /// <summary>Toglie gli spot scaduti, tutti insieme e non più di una volta al minuto: chi mostra gli spot guarda comunque l'età.</summary>
    public int Sweep(DateTime now, Func<T, TimeSpan> keep)
    {
        if (now - _swept < TimeSpan.FromMinutes(1) && now >= _swept) return 0;
        _swept = now;
        return RemoveAll(x => now - _place(x).Time >= keep(x));
    }
}

/// <summary>
/// Risultati già calcolati per gli spot. Valgono finché non cambia <typeparamref name="TState"/> (log, modo, contest…) e comunque
/// non più di mezzo minuto; scadono un po' alla volta, per non ricalcolare tutta la banda in un colpo.
/// </summary>
public sealed class SpotMemo<TKey, TState, TValue> where TKey : notnull
{
    readonly Dictionary<TKey, (TValue Value, long Turn, DateTime Until)> _by = new();
    TState? _state;
    long _turn;

    void Check(TState state, DateTime now)
    {
        if (EqualityComparer<TState>.Default.Equals(_state!, state)) return;
        _state = state; _turn++;
        foreach (var k in _by.Where(x => now - x.Value.Until > TimeSpan.FromMinutes(5)).Select(x => x.Key).ToList()) _by.Remove(k);
    }

    public TValue Get(TKey key, TState state, DateTime now, Func<TKey, TValue> make)
    {
        lock (_by)
        {
            Check(state, now);
            if (_by.Count > 20000) _by.Clear();   // solo per la memoria: si ricalcola
            if (_by.TryGetValue(key, out var v) && v.Turn == _turn && now < v.Until) return v.Value;
        }
        var made = make(key);
        lock (_by)
            if (EqualityComparer<TState>.Default.Equals(_state!, state)) _by[key] = (made, _turn, now.AddSeconds(15 + (key.GetHashCode() & 0xF)));
        return made;
    }

    /// <summary>L'ultimo risultato noto, anche vecchio (<paramref name="fresh"/> falso); falso se non è mai stato calcolato.</summary>
    public bool TryLast(TKey key, TState state, DateTime now, out TValue value, out bool fresh)
    {
        lock (_by)
        {
            Check(state, now);
            bool known = _by.TryGetValue(key, out var v);
            value = v.Value; fresh = known && v.Turn == _turn && now < v.Until;
            return known;
        }
    }

    /// <summary>È arrivato qualcosa di nuovo su questi spot: si ricalcolano.</summary>
    public void Forget(Predicate<TKey> match) { lock (_by) foreach (var k in _by.Keys.Where(k => match(k)).ToList()) _by[k] = _by[k] with { Turn = -1 }; }

    /// <summary>Altro contest: niente di quello che si sapeva vale ancora.</summary>
    public void Clear() { lock (_by) _by.Clear(); }
}
