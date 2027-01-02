// YA-CONTEST — GPL-3.0-or-later
// Tasti premuti mentre si aspetta la radio (IC-9700: la banda del MAIN): una sola azione alla volta, ma nessun Invio va perso in silenzio.
namespace YaContest.Core.Contest;

/// <summary>
/// La prima azione vera aspetta e si esegue una volta (Invio premuto due volte conta uno). La sola prenotazione del numero, che parte da sé
/// passando allo scambio, lascia il posto all'Invio che la segue.
/// </summary>
public sealed class KeptAction
{
    object? _log; string _call = "", _lost = ""; Action? _then; bool _busy;

    /// <param name="then">null = solo la prenotazione del numero.</param>
    /// <returns>Falso se si sta già aspettando: l'azione è tenuta da parte.</returns>
    public bool Start(object? log, string call, Action? then)
    {
        bool same = ReferenceEquals(log, _log) && call == _call;
        if (_busy && (then == null || _then != null && same)) return false;
        if (_busy && _then != null) _lost = _call;   // intanto è stato scritto un altro nominativo
        bool first = !_busy;
        (_busy, _log, _call, _then) = (true, log, call, then);
        return first;
    }

    /// <summary>Fine dell'attesa: se il QSO è ancora quello si prosegue con l'azione tenuta (null = prenotazione).</summary>
    /// <returns>Lost = nominativo del QSO rimasto indietro, vuoto se nessuno.</returns>
    public (bool Go, Action? Then, string Lost) End(object? log, string call)
    {
        bool go = ReferenceEquals(log, _log) && call == _call;
        var r = (go, go ? _then : null, !go && _then != null ? _call : _lost);
        (_busy, _log, _call, _then, _lost) = (false, null, "", null, "");
        return r;
    }
}
