// YA-CONTEST — GPL-3.0-or-later
// Trasmissione tenuta aperta da una finestra (tastiera CW): permesso, PTT, e poi aperta finché non la si chiude. Aprirla può
// richiedere tempo (permesso del multi-operatore, radio lenta): chiusa nel frattempo, tutto quello che arriva dopo si lascia subito.
namespace YaContest.Radio.Keying;

public sealed class HeldTx
{
    readonly object _lock = new();
    long _gen;
    bool _on, _opening;

    public bool On { get { lock (_lock) return _on; } }

    /// <summary>Vero se la trasmissione è aperta. Falso: permesso negato, oppure chiusa mentre si apriva (permesso e PTT già lasciati).</summary>
    /// <param name="gate">Chiede il permesso.</param><param name="ptt">Chiude il PTT; un errore passa a chi chiama, col permesso già lasciato.</param>
    /// <param name="off">Apre il PTT.</param><param name="done">Lascia il permesso.</param>
    public async Task<bool> StartAsync(Func<Task<bool>> gate, Func<Task> ptt, Func<Task> off, Action done)
    {
        long gen;
        lock (_lock) { if (_on) return true; if (_opening) return false; _opening = true; gen = ++_gen; }
        try
        {
            if (!await gate().ConfigureAwait(false)) return false;
            if (!Mine(gen)) { done(); return false; }
            try { await ptt().ConfigureAwait(false); } catch { done(); throw; }
            lock (_lock) if (gen == _gen) return _on = true;
            try { await off().ConfigureAwait(false); } finally { done(); }
            return false;
        }
        finally { lock (_lock) _opening = false; }
    }

    bool Mine(long gen) { lock (_lock) return gen == _gen; }

    /// <summary>Chiude, o ferma l'apertura in corso. Vero se era aperta: PTT e permesso li lascia chi chiama.</summary>
    public bool Stop() { lock (_lock) { _gen++; bool was = _on; _on = false; return was; } }

    /// <summary>Esc o arresto: ferma solo un'apertura in corso.</summary>
    public void Cancel() { lock (_lock) if (!_on) _gen++; }
}
