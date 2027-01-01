// YA-CONTEST — GPL-3.0-or-later
// Rilascio della trasmissione (PTT, tasto, TCI) che si ripete finché la radio o la porta non lo confermano: con la
// radiofrequenza nell'USB il comando può perdersi e la radio resta in aria. Finché manca la conferma lo stato è «forse in
// trasmissione» (Stuck). Una trasmissione nuova, voluta, annulla i ritenti: da lì in poi vale il suo rilascio.
namespace YaContest.Radio.Keying;

public sealed class ReleaseRetry : IDisposable
{
    readonly object _lock = new();
    readonly Func<bool, Task> _send;
    readonly Timer _timer;
    Task? _flight;
    long _gen, _sentAt;
    bool _wanted, _disposed;
    volatile bool _stuck;

    /// <param name="send">Manda il rilascio senza bloccare; vero = è un ritento (si può riaprire la porta). Un errore = non riuscito.</param>
    public ReleaseRetry(Func<bool, Task> send) { _send = send; _timer = new Timer(_ => Tick()); }

    /// <summary>Attesa fra un tentativo e l'altro (ms).</summary>
    public int RetryMs { get; set; } = 1000;
    /// <summary>Senza risposta per questo tempo il rilascio vale come non riuscito (ms).</summary>
    public int WaitMs { get; set; } = 3000;
    /// <summary>È in corso un'altra trasmissione voluta: il ritento aspetta che finisca.</summary>
    public Func<bool>? Busy { get; set; }
    /// <summary>Il rilascio non è confermato: la radio può essere ancora in trasmissione.</summary>
    public bool Stuck => _stuck;
    /// <summary>Rilascio chiesto e non ancora confermato (anche se ancora nei tempi).</summary>
    public bool Pending { get { lock (_lock) return _wanted; } }

    /// <summary>Chiede il rilascio; l'esito si aspetta con <see cref="Wait"/>, e se non riesce si ritenta da solo.</summary>
    public void Request() { lock (_lock) { if (_disposed) return; _wanted = true; Arm(); Send(false); } }

    /// <summary>Vero se il rilascio è confermato entro il tempo massimo. Bloccante.</summary>
    public bool Wait() { try { Flight()?.Wait(WaitMs); } catch { } return Settle(); }
    public async Task<bool> WaitAsync()
    {
        if (Flight() is { } f) await Task.WhenAny(f, Task.Delay(WaitMs)).ConfigureAwait(false);
        return Settle();
    }

    /// <summary>Esc: ritenta subito, se c'è un rilascio in sospeso.</summary>
    public void Now() { lock (_lock) { Collect(); if (_wanted && !_disposed) Send(true); } }

    /// <summary>Parte una trasmissione voluta: niente più ritenti. Restituisce il tentativo ancora in viaggio, da lasciar finire prima.</summary>
    public Task? Started()
    {
        lock (_lock)
        {
            var f = _flight is { IsCompleted: false } ? _flight : null;
            _gen++; _wanted = false; _stuck = false; _flight = null;
            return f;
        }
    }

    Task? Flight() { lock (_lock) return _flight; }
    bool Settle() { lock (_lock) { Collect(); if (_wanted) _stuck = true; return !_wanted; } }
    /// <summary>L'esito c'è già ma il suo avviso non è ancora arrivato: vale subito, senza un altro comando.</summary>
    void Collect() { if (_wanted && _flight is { IsCompleted: true } f) Ended(_gen, f); }
    void Arm() { try { _timer.Change(RetryMs, Timeout.Infinite); } catch (ObjectDisposedException) { } }

    void Send(bool again)
    {
        if (_flight is { IsCompleted: false }) return;   // la radio tace: un altro comando in coda non serve
        Task t;
        try { t = _send(again); } catch (Exception ex) { t = Task.FromException(ex); }
        _flight = t; _sentAt = Environment.TickCount64;
        long gen = _gen;
        if (t.IsCompleted) Ended(gen, t);
        else _ = t.ContinueWith(x => Ended(gen, x), TaskScheduler.Default);
    }

    void Ended(long gen, Task t)
    {
        bool ok = t.Exception == null && !t.IsCanceled;
        lock (_lock)
        {
            if (gen != _gen) return;
            if (ok) { _wanted = false; _stuck = false; } else _stuck = _wanted;
        }
    }

    void Tick()
    {
        bool busy = false;
        try { busy = Busy?.Invoke() == true; } catch { }
        lock (_lock)
        {
            Collect();
            if (!_wanted || _disposed) return;
            Arm();
            if (_flight is { IsCompleted: false }) { if (Environment.TickCount64 - _sentAt >= WaitMs) _stuck = true; }
            else if (!busy) Send(true);
        }
    }

    /// <summary>Chiusura: gli ultimi tentativi (circa 2 s al massimo) e poi basta.</summary>
    public void Dispose()
    {
        for (int i = 0; i < 3 && Pending; i++)
        {
            if (i > 0) Thread.Sleep(200);
            Now();
            try { Flight()?.Wait(500); } catch { }
        }
        lock (_lock) _disposed = true;
        _timer.Dispose();
    }
}
