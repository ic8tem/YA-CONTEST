// YA-CONTEST — GPL-3.0-or-later
// STOP del rotore: il comando può non arrivare (porta caduta, controllore spento, rete). Si guarda l'esito, si ritenta finché
// arriva e si controlla sulla posizione che l'antenna sia ferma davvero; solo allora si dice «fermo».
namespace YaContest.Radio.Rotators;

/// <summary>Cosa c'è da dire di uno STOP. Sent: arrivato, ma la posizione non si legge e non si sa se è fermo.</summary>
public enum RotorStopNews { None, Stopped, Sent, NotSent, StillTurning, Ineffective, GivenUp }

public sealed partial class RotorUnit
{
    enum StopPhase { None, Sending, Sent, Failed }

    /// <summary>Per quanto si insiste se lo STOP non arriva (un giro intero, anche lento).</summary>
    const int StopGiveUpSec = 120;
    StopPhase _stop;
    int _stopNr, _stopTries, _still;
    bool _stopAuto, _stopTold, _stopNever;
    double _stopPos;
    DateTime _stopBegan, _stopSent;

    /// <summary>Lo STOP non è ancora arrivato al controllore, e chiudendo adesso si perde.</summary>
    internal bool StopLost { get { lock (_lock) return _stop == StopPhase.Failed || _stop == StopPhase.Sending && Rotator.Status != DeviceStatus.Connected; } }

    /// <summary>Perché l'ultimo STOP non è arrivato.</summary>
    public string StopError { get; private set; } = "";

    /// <param name="auto">Fermo di sicurezza, non un tasto dell'operatore: se va a buon fine non c'è niente da dire.</param>
    void BeginStop(DateTime now, bool auto)
    {
        lock (_lock) { _stopBegan = now; _stopTries = 0; _stopAuto = auto; _stopTold = _stopNever = false; StopError = ""; }
        SendStop();
    }

    void SendStop()
    {
        int n;
        lock (_lock) { n = ++_stopNr; _stop = StopPhase.Sending; _stopSent = default; }
        Task t;
        try { t = Rotator.StopAsync(); } catch (Exception ex) { t = Task.FromException(ex); }
        _ = t.ContinueWith(x =>
        {
            lock (_lock)
            {
                if (n != _stopNr) return;   // c'è già un comando nuovo
                if (x.Status == TaskStatus.RanToCompletion) { _stop = StopPhase.Sent; CommandError = ""; return; }
                var ex = x.Exception?.InnerException;
                _stop = StopPhase.Failed; _stopNever = ex is NotSupportedException; StopError = ex?.Message ?? "annullato"; CommandError = "STOP non arrivato: " + StopError;
            }
        }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
    }

    /// <summary>Un comando nuovo prende il posto dello STOP (da chiamare con _lock preso).</summary>
    void ForgetStop() { _stop = StopPhase.None; _stopNr++; }

    /// <summary>Una volta al secondo dopo uno STOP: ritenta se non è arrivato, e dice «fermo» solo se l'antenna non si muove più.</summary>
    public RotorStopNews TickStop(DateTime now)
    {
        RotorStopNews news;
        lock (_lock)
        {
            bool late = (now - _stopBegan).TotalSeconds > StopGiveUpSec;
            switch (_stop)
            {
                case StopPhase.Sending:
                    if (_stopTold || (now - _stopBegan).TotalSeconds < 3) return RotorStopNews.None;
                    _stopTold = true; if (StopError.Length == 0) StopError = "il controllore non risponde";
                    return RotorStopNews.NotSent;
                case StopPhase.Failed:
                    if (late || _stopNever) { ForgetStop(); NeedsHand = true; return RotorStopNews.GivenUp; }
                    news = _stopTold ? RotorStopNews.None : RotorStopNews.NotSent; _stopTold = true;
                    break;
                case StopPhase.Sent:
                    double? az = Rotator.CanReadPosition ? Rotator.AzimuthDeg : null;
                    if (_stopSent == default) { _stopSent = now; _stopPos = az ?? 0; _still = 0; if (az != null) return RotorStopNews.None; }
                    double since = (now - _stopSent).TotalSeconds;
                    if (az is not double p || !Rotator.PositionFresh)
                    {
                        // senza una posizione di adesso non si può dire che è fermo
                        if (az != null && !late && (Rotator.Status != DeviceStatus.Connected || since < 5)) { _still = -1; return RotorStopNews.None; }
                        ForgetStop(); return Good(RotorStopNews.Sent);
                    }
                    if (_still < 0) { _stopPos = p; _still = 0; return RotorStopNews.None; }   // prima lettura dopo un'interruzione: serve la seconda
                    if (Math.Abs(RotorPlanner.AngDiff(p, _stopPos)) >= 1) { _stopPos = p; _still = 0; }
                    else if (++_still >= 3) { ForgetStop(); return Good(RotorStopNews.Stopped); }
                    if (since < 6) return RotorStopNews.None;   // qualche grado per inerzia, o la rampa del controllore
                    if (_still > 0) return RotorStopNews.None;  // si sta fermando
                    _stopTold = true;
                    if (++_stopTries >= 3) { ForgetStop(); NeedsHand = true; CommandError = "gira ancora dopo lo STOP"; return RotorStopNews.Ineffective; }
                    news = RotorStopNews.StillTurning;
                    break;
                default: return RotorStopNews.None;
            }
        }
        SendStop();
        return news;

        RotorStopNews Good(RotorStopNews n) => _stopAuto && !_stopTold ? RotorStopNews.None : n;
    }
}
