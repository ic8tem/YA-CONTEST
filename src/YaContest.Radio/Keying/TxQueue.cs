// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Radio.Keying;

/// <summary>
/// Messaggi uno alla volta, per le trasmissioni senza un keyer che tenga la coda (AFSK, voce): chi trova libero trasmette, gli altri
/// aspettano nell'ordine in cui sono arrivati e li prende chi sta trasmettendo, col PTT ancora chiuso. Thread-safe.
/// </summary>
public sealed class TxQueue<T> where T : class
{
    readonly object _lock = new();
    readonly Queue<T> _q = new();
    bool _busy;

    /// <summary>Quanti aspettano.</summary>
    public int Count { get { lock (_lock) return _q.Count; } }

    /// <summary>Vero se tocca subito a questo messaggio; altrimenti è in coda.</summary>
    public bool Enter(T item)
    {
        lock (_lock)
        {
            if (_busy) { _q.Enqueue(item); return false; }
            return _busy = true;
        }
    }

    /// <summary>Messaggio seguente senza lasciare il turno; null se non aspetta nessuno.</summary>
    public T? Next() { lock (_lock) return _q.Count > 0 ? _q.Dequeue() : null; }

    /// <summary>Fine della trasmissione: null e si libera, o il messaggio arrivato proprio all'ultimo (il turno resta a chi chiama).</summary>
    public T? Leave()
    {
        lock (_lock)
        {
            if (_q.Count > 0) return _q.Dequeue();
            _busy = false;
            return null;
        }
    }

    /// <summary>Esc: chi aspetta non parte più. Restituisce quelli tolti.</summary>
    public T[] Clear() { lock (_lock) { var gone = _q.ToArray(); _q.Clear(); return gone; } }
}
