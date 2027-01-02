// YA-CONTEST — GPL-3.0-or-later
// Più operatori sulla stessa banda: il QSO in corso di uno vince sul CQ automatico dell'altro, che aspetta e riprende da solo.
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>QSO in corso di questa postazione: dal primo messaggio col nominativo nel campo a quando il campo si svuota.</summary>
public sealed class QsoTrack
{
    /// <summary>Senza trasmettere per tanto tempo il QSO non c'è più (nominativo lasciato nel campo): il CQ dell'altro non resta fermo.</summary>
    public static readonly TimeSpan Idle = TimeSpan.FromSeconds(45);

    bool _on; double _kHz; DateTime _last;
    /// <summary>Un messaggio di QSO aspetta il permesso: conta come se fosse in aria, così il CQ dell'altro non riparte prima.</summary>
    public bool Waiting { get; set; }

    /// <param name="sending">In trasmissione, e non è un CQ né il TUNE.</param>
    /// <returns>Nominativo della stazione in QSO; vuoto = nessun QSO in corso.</returns>
    public string Update(DateTime now, string call, double kHz, bool sending)
    {
        if (call.Length < 3 || Math.Abs(kHz - _kHz) > 1) _on = false;   // registrato, cancellato, o radio andata altrove
        if ((sending || Waiting) && call.Length >= 3) { _on = true; _kHz = kHz; _last = now; }
        if (_on && now - _last > Idle) _on = false;
        return _on ? call : "";
    }
}

public static class CqTurn
{
    /// <summary>
    /// Messaggio negato perché un'altra postazione è in aria: aspetta che smetta quella, non chiunque trasmetta altrove, e richiede.
    /// </summary>
    /// <param name="onAir">La postazione indicata ha ancora il permesso.</param>
    /// <param name="giveUp">Perché smettere di aspettare; null = si aspetta ancora.</param>
    public static async Task<TxDecision> WaitAsync(TxDecision d, Func<Task<TxDecision>> ask, Func<string, bool> onAir, Func<string, string?> giveUp)
    {
        while (d.Wait)
        {
            do await Task.Delay(30).ConfigureAwait(false);
            while (onAir(d.By) && giveUp(d.By) == null);
            if (giveUp(d.By) is { } why) return TxDecision.Deny(why);
            d = await ask().ConfigureAwait(false);
        }
        return d;
    }

    /// <summary>Permesso avuto dopo un'attesa: intanto la radio può essere andata altrove. Se <paramref name="why"/> dà un motivo il permesso si restituisce e non si trasmette.</summary>
    public static async Task<TxDecision> RecheckAsync(TxDecision d, Func<Task<string?>> why, Action release)
    {
        if (!d.Allowed || await why().ConfigureAwait(false) is not { } no) return d;
        release();
        return TxDecision.Deny(no);
    }

    /// <summary>
    /// Chi deve finire prima che parta il CQ automatico: la postazione in QSO sulla stessa banda, o quella che sta mandando un messaggio
    /// (non un CQ) dove le regole ammettono un segnale solo. Call vuoto = non si sa con chi. Il singolo operatore con due PC si regola da sé.
    /// </summary>
    public static (string Station, string Call)? WaitsFor(InterlockRules rules, string me, string band, int tx, Mode mode,
        IEnumerable<StationStatus> peers, IEnumerable<TxLease> onAir, DateTime now)
    {
        if (rules.SingleOperator) return null;
        static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
        bool Busy(TxLease l) => InterlockEngine.CanTransmit(rules, new TxRequest(me, band, tx, null, mode), Array.Empty<TxLogEntry>(), new[] { l }, now).Block == TxBlock.Signal;
        foreach (var p in peers)
            if (p.QsoCall.Length > 0 && !Same(p.Station, me) && Same(p.Band, band) && Busy(new TxLease(p.Station, p.Band, p.Tx, p.Role, now, now, p.Mode))) return (p.Station, p.QsoCall);
        return onAir.FirstOrDefault(l => l.Cq != true && !Same(l.Station, me) && Busy(l)) is { } o ? (o.Station, "") : null;
    }
}
