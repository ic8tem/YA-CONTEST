// YA-CONTEST — GPL-3.0-or-later
// Tasti premuti mentre si aspetta (la banda del MAIN dell'IC-9700, il numero dalla postazione principale): nessun Invio va perso in silenzio.
namespace YaContest.Core.Contest;

/// <summary>
/// Che cosa fare alla fine dell'attesa: un messaggio e una registrazione al massimo, nell'ordine in cui sono stati premuti. Lo stesso tasto
/// premuto due volte conta uno. La sola prenotazione del numero, che parte da sé passando allo scambio, lascia il posto a quello che la segue.
/// </summary>
public sealed class KeptAction
{
    /// <param name="Go">Il QSO è ancora quello: si prosegue con Then (null = prenotazione).</param>
    /// <param name="Logs">Then registra il QSO.</param>
    /// <param name="Lost">Nominativo rimasto indietro, vuoto se nessuno; LostLog = non è stato registrato, altrimenti è solo un messaggio non partito.</param>
    public readonly record struct Result(bool Go, Action? Then, bool Logs, string Lost, bool LostLog);

    object? _key; string _call = "", _lost = ""; Action? _then; bool _busy, _logs, _lostLog;

    /// <param name="key">Log, e quello che non deve cambiare nell'attesa.</param>
    /// <param name="then">null = solo la prenotazione del numero.</param>
    /// <param name="logs">L'azione registra il QSO: dopo non si aggiunge altro.</param>
    /// <returns>Falso se si sta già aspettando: l'azione è tenuta da parte.</returns>
    public bool Start(object? key, string call, Action? then, bool logs = false)
    {
        if (_busy && Same(key, call))
        {
            if (then == null || _logs || _then != null && !logs) return false;
            _then += then; _logs = logs; return false;
        }
        if (_busy && _then != null) (_lost, _lostLog) = (_call, _logs);   // intanto è stato scritto un altro nominativo
        bool first = !_busy;
        (_busy, _key, _call, _then, _logs) = (true, key, call, then, logs);
        return first;
    }

    bool Same(object? key, string call) => Equals(key, _key) && call == _call;

    public Result End(object? key, string call)
    {
        var r = Same(key, call) ? new Result(true, _then, _logs, _lost, _lostLog) : _then != null ? new Result(false, null, false, _call, _logs) : new Result(false, null, false, _lost, _lostLog);
        (_busy, _key, _call, _then, _logs, _lost, _lostLog) = (false, null, "", null, false, "", false);
        return r;
    }
}
