// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Net;

/// <summary>
/// Coda di cose da mandare a un servizio in rete: si guarda la prima, e si toglie proprio quella quando è andata. Intanto un altro invio può
/// averne tolte altre, o la stessa: per questo non si toglie mai «la prima» alla cieca.
/// </summary>
public sealed class SendQueue<T>
{
    readonly LinkedList<T> _l = new();

    public void Enqueue(T x) { lock (_l) _l.AddLast(x); }
    public bool TryPeek(out T x) { lock (_l) { var n = _l.First; x = n != null ? n.Value : default!; return n != null; } }
    public void Remove(T x) { lock (_l) _l.Remove(x); }
    /// <summary>In fondo, se c'è ancora: chi non passa non ferma quelli dopo.</summary>
    public void ToEnd(T x) { lock (_l) if (_l.Remove(x)) _l.AddLast(x); }
    /// <summary>Toglie quelle già mandate per un'altra via; le altre restano, nello stesso ordine.</summary>
    public void RemoveWhere(Predicate<T> sent)
    {
        lock (_l) for (var n = _l.First; n != null;) { var next = n.Next; if (sent(n.Value)) _l.Remove(n); n = next; }
    }
}
