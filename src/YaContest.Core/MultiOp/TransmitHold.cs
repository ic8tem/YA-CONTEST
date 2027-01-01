// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.MultiOp;

/// <summary>
/// Conta i messaggi in trasmissione o in coda su questo PC: il permesso di trasmettere e lo stato TX dell'amplificatore si
/// tolgono quando finisce l'ultimo, non il primo di due macro in fila. Le azioni girano dentro il blocco, così la fine di un
/// messaggio non può scavalcare la partenza del seguente. Thread-safe.
/// </summary>
public sealed class TransmitHold
{
    readonly object _lock = new();
    int _count;

    public int Count { get { lock (_lock) return _count; } }

    /// <summary>Parte (o si mette in coda) un messaggio.</summary>
    public void Enter(Action onAir) { lock (_lock) { _count++; onAir(); } }

    /// <summary>Un messaggio è finito, o non è partito; vero se era l'ultimo.</summary>
    public bool Leave(Action onLast)
    {
        lock (_lock)
        {
            if (_count > 0) _count--;
            if (_count > 0) return false;
            onLast();
            return true;
        }
    }
}
