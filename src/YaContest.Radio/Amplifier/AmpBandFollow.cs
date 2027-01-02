// YA-CONTEST — GPL-3.0-or-later
// Ultima banda chiesta a un amplificatore comandato a tasti o a messaggi (SPE, KPA500, KPA1500, PGXL): non si ripete a ogni
// passo di sintonia, vale sempre l'ultima chiesta, e se il comando non riesce la prossima volta si richiede.
namespace YaContest.Radio.Amplifier;

public sealed class AmpBandFollow
{
    readonly Func<double, Task> _send;
    readonly Action<string> _failed;
    readonly object _lock = new();
    string _asked = "";
    int _n;
    bool _busy;

    /// <param name="send">Porta l'amplificatore sulla banda della frequenza (kHz).</param>
    /// <param name="failed">Il cambio non è riuscito.</param>
    public AmpBandFollow(Func<double, Task> send, Action<string> failed) { _send = send; _failed = failed; }

    /// <summary>Un comando verso un'altra banda è ancora in viaggio: quello che l'amplificatore dice adesso sta per cambiare.</summary>
    public bool GoingElsewhere(string band) { lock (_lock) return _busy && _asked != band; }

    /// <param name="again">Anche se questa banda è già stata chiesta (l'amplificatore è stato spento, o girato a mano).</param>
    public void Go(double khz, bool again = false)
    {
        var b = YaContest.Core.Model.Band.FromKHz(khz)?.Name ?? "";
        int n;
        lock (_lock)
        {
            if (b.Length == 0 || b == _asked && (_busy || !again)) return;
            _asked = b; _busy = true; n = ++_n;
        }
        Task t;
        try { t = _send(khz); } catch (Exception ex) { t = Task.FromException(ex); }
        _ = t.ContinueWith(x =>
        {
            var ex = x.Exception?.InnerException;
            lock (_lock)
            {
                if (n != _n) return;   // intanto è stata chiesta un'altra banda
                _busy = false;
                if (x.Status == TaskStatus.RanToCompletion || ex is NotSupportedException) return;   // PGXL: segue la radio da solo
                _asked = "";
            }
            if (ex is not OperationCanceledException && !x.IsCanceled) _failed("cambio banda non riuscito" + (ex == null ? "" : ": " + ex.Message));
        }, TaskScheduler.Default);
    }
}
