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
    DateTime _swept;

    /// <param name="at">Copia dello spot con un'altra frequenza.</param>
    public SpotBook(Func<T, string> call, Func<T, SpotPlace> place, Func<T, double, T> at) { _call = call; _place = place; _at = at; }

    public IReadOnlyList<T> Items => _all;
    public int Count => _all.Count;
    public int RemoveAll(Predicate<T> match) => _all.RemoveAll(match);

    /// <summary>Spot nuovo. Con <paramref name="onePlace"/> un posto solo per stazione, banda e modo (<see cref="OneSpot"/>);
    /// altrimenti sostituisce solo quello alla stessa frequenza.</summary>
    public void Add(T s, bool onePlace)
    {
        var call = _call(s); var p = _place(s);
        var same = _all.Where(x => _call(x) == call).ToList();
        List<int> gone; double khz = p.FreqKHz; bool add = true;
        if (onePlace) (add, khz, gone) = OneSpot.Merge(same.Select(_place).ToList(), p);
        else gone = Enumerable.Range(0, same.Count).Where(i => Math.Abs(_place(same[i]).FreqKHz - p.FreqKHz) < OneSpot.SameKHz).ToList();
        if (gone.Count > 0) { var set = gone.Select(i => same[i]).ToList(); _all.RemoveAll(x => set.Any(g => ReferenceEquals(g, x))); }
        if (add) _all.Add(khz == p.FreqKHz ? s : _at(s, khz));
    }

    /// <summary>Toglie gli spot scaduti, tutti insieme e non più di una volta al minuto: chi mostra gli spot guarda comunque l'età.</summary>
    public int Sweep(DateTime now, Func<T, TimeSpan> keep)
    {
        if (now - _swept < TimeSpan.FromMinutes(1) && now >= _swept) return 0;
        _swept = now;
        return _all.RemoveAll(x => now - _place(x).Time >= keep(x));
    }
}

/// <summary>
/// Risultati già calcolati per gli spot. Valgono finché non cambia <typeparamref name="TState"/> (log, modo, contest…) e comunque
/// non più di mezzo minuto; scadono un po' alla volta, per non ricalcolare tutta la banda in un colpo.
/// </summary>
public sealed class SpotMemo<TKey, TState, TValue> where TKey : notnull
{
    readonly Dictionary<TKey, (TValue Value, DateTime Until)> _by = new();
    TState? _state;

    public TValue Get(TKey key, TState state, DateTime now, Func<TKey, TValue> make)
    {
        lock (_by)
        {
            if (!EqualityComparer<TState>.Default.Equals(_state!, state) || _by.Count > 20000) { _by.Clear(); _state = state; }
            else if (_by.TryGetValue(key, out var v) && now < v.Until) return v.Value;
        }
        var made = make(key);
        lock (_by)
            if (EqualityComparer<TState>.Default.Equals(_state!, state)) _by[key] = (made, now.AddSeconds(15 + (key.GetHashCode() & 0xF)));
        return made;
    }

    /// <summary>È arrivato qualcosa di nuovo su questi spot: si ricalcolano.</summary>
    public void Forget(Predicate<TKey> match) { lock (_by) foreach (var k in _by.Keys.Where(k => match(k)).ToList()) _by.Remove(k); }
}
