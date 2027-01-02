// YA-CONTEST — GPL-3.0-or-later
// Invio dei QSO in coda a Club Log, uno per volta: uno che Club Log non vuole non ferma gli altri, e non sparisce in silenzio.
namespace YaContest.Core.Net;

public sealed class ClubLogSender<T>
{
    readonly ClubLogClient _cl;
    readonly SendQueue<T> _queue;
    readonly Func<T, CancellationToken, Task<ClubLogResult>> _send;
    readonly Func<T, string> _name;
    DateTime _toldUtc;

    /// <summary>Da dire all'operatore.</summary>
    public event Action<string>? Say;
    /// <summary>Errore momentaneo, solo per il registro.</summary>
    public event Action<string>? Failed;
    /// <summary>Ogni quanto si ricorda che gli invii sono fermi.</summary>
    public TimeSpan RemindEvery { get; set; } = TimeSpan.FromMinutes(15);

    public ClubLogSender(ClubLogClient cl, SendQueue<T> queue, Func<T, CancellationToken, Task<ClubLogResult>> send, Func<T, string> name) { _cl = cl; _queue = queue; _send = send; _name = name; }

    /// <summary>Manda il primo della coda; restituisce quanto aspettare prima del prossimo giro.</summary>
    public async Task<TimeSpan> StepAsync(CancellationToken ct)
    {
        if (!_cl.Configured || !_queue.TryPeek(out var x)) return TimeSpan.FromSeconds(2);
        if (_cl.Blocked)
        {
            if (DateTime.UtcNow - _toldUtc >= RemindEvery) { _toldUtc = DateTime.UtcNow; Say?.Invoke(_cl.LastMessage); }
            return TimeSpan.FromSeconds(2);
        }
        var r = await _send(x, ct).ConfigureAwait(false);
        switch (r.Status)
        {
            case ClubLogStatus.Ok:
                _queue.Remove(x);
                return TimeSpan.FromMilliseconds(500);
            case ClubLogStatus.Rejected:
                return TimeSpan.Zero;   // adesso è bloccato: lo dice il giro dopo
            case ClubLogStatus.Refused:
                _queue.Remove(x);
                Say?.Invoke($"Club Log non accetta il QSO con {_name(x)}: {r.Message}. Gli altri continuano a partire");
                return TimeSpan.FromSeconds(2);
            default:
                _queue.ToEnd(x);   // se è il server a inciampare su questo, intanto passano gli altri
                Failed?.Invoke(r.Message);
                return TimeSpan.FromMinutes(1);
        }
    }
}
