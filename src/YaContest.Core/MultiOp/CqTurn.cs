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

    /// <param name="sending">In trasmissione, e non è un CQ né il TUNE.</param>
    /// <returns>Nominativo della stazione in QSO; vuoto = nessun QSO in corso.</returns>
    public string Update(DateTime now, string call, double kHz, bool sending)
    {
        if (call.Length < 3 || Math.Abs(kHz - _kHz) > 1) _on = false;   // registrato, cancellato, o radio andata altrove
        if (sending && call.Length >= 3) { _on = true; _kHz = kHz; _last = now; }
        if (_on && now - _last > Idle) _on = false;
        return _on ? call : "";
    }
}

public static class CqTurn
{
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
