// YA-CONTEST — GPL-3.0-or-later
// Che fine ha fatto un messaggio: è andato in aria, non è partito (e perché), o l'ha fermato l'operatore. Serve a non mettere
// nel log un QSO il cui «TU» o scambio non è mai uscito.
namespace YaContest.Core.Contest;

public sealed class TxAttempt
{
    readonly TaskCompletionSource<bool> _started = new(TaskCreationOptions.RunContinuationsAsynchronously), _ended = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Vero quando il messaggio è in aria (o lo trasmette l'operatore a mano); falso se non è partito.</summary>
    public Task<bool> Started => _started.Task;
    /// <summary>Il messaggio è finito, o non partirà più.</summary>
    public Task Ended => _ended.Task;
    /// <summary>Perché non è partito o non è finito.</summary>
    public string Reason { get; private set; } = "";
    /// <summary>Fermato dall'operatore (Esc).</summary>
    public bool Stopped { get; private set; }

    /// <summary>Il programma non trasmette niente (tasto a mano, microfono): il QSO segue la sua strada di sempre.</summary>
    public static TxAttempt ByHand() { var t = new TxAttempt(); t.OnAir(); t.End(); return t; }
    public static TxAttempt Failed(string why) { var t = new TxAttempt(); t.Fail(why); t.End(); return t; }

    public void OnAir() => _started.TrySetResult(true);

    /// <summary>Errore o permesso negato: se non era ancora in aria, non è partito.</summary>
    public void Fail(string why)
    {
        if (Ended.IsCompleted || Stopped) return;
        if (Reason.Length == 0) Reason = why;
        _started.TrySetResult(false);
    }

    /// <summary>Esc. Già in aria: il QSO l'operatore l'ha chiuso e il resto lo può dire lui. Ancora in coda: il corrispondente non ha sentito niente.</summary>
    public void Stop()
    {
        if (Ended.IsCompleted || Reason.Length > 0) return;
        if (_started.TrySetResult(false)) Reason = "fermato con Esc prima di partire";
        else Stopped = true;
    }

    public void End()
    {
        if (!Started.IsCompleted) Fail("la trasmissione non è partita");
        _ended.TrySetResult(true);
    }

    /// <summary>
    /// Segue il keyer: dice solo alla fine com'è andata, ma una porta o un PTT che non rispondono danno l'errore subito. Se dopo
    /// <paramref name="ms"/> sta ancora trasmettendo, il messaggio è in aria.
    /// </summary>
    public async Task<bool> Follow(Task<bool> send, int ms = 80)
    {
        if (await Task.WhenAny(send, Task.Delay(ms)).ConfigureAwait(false) != send || send.Status == TaskStatus.RanToCompletion && send.Result) OnAir();
        return await send.ConfigureAwait(false);
    }

    /// <summary>Avviso quando il QSO resta nei campi perché il messaggio non è partito.</summary>
    public string NotLogged(string call) => $"⚠ {call} non registrato, il messaggio non è partito: {Reason} — Ctrl+Invio registra comunque";

    /// <summary>A messaggio finito, per un QSO già nel log: fermato, non partito (Ctrl+Invio) o interrotto da un errore; null se è uscito tutto.</summary>
    public string? AfterLog(string call) => Stopped ? $"{call}: messaggio fermato, il QSO è nel log"
        : Started.IsCompleted && !Started.Result ? $"{call}: messaggio non partito ({Reason}), il QSO è nel log"
        : Reason.Length > 0 ? $"{call}: messaggio non trasmesso per intero ({Reason}), il QSO è nel log" : null;
}
