// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Radio.Keying;

public enum TxLimitStep { None, Warn, Stop }

/// <summary>
/// Tempo massimo di una trasmissione comandata dal programma. Riparte a ogni messaggio e a ogni carattere scritto in diretta;
/// 10 s prima della fine avvisa. Chi trasmette col microfono o col tasto della radio non passa di qui. Thread-safe.
/// </summary>
public sealed class TxLimit
{
    public const int WarnSec = 10;
    readonly object _lock = new();
    DateTime _from;
    bool _on, _warned;

    /// <summary>Comincia un messaggio, o si è scritto un carattere: il tempo riparte.</summary>
    public void Touch(DateTime nowUtc) { lock (_lock) { _from = nowUtc; _warned = false; } }

    /// <summary>Da chiamare più volte al secondo. <paramref name="maxSec"/> 0 = nessun limite.</summary>
    public TxLimitStep Check(bool transmitting, int maxSec, DateTime nowUtc)
    {
        lock (_lock)
        {
            if (!transmitting) { _on = false; return TxLimitStep.None; }
            if (!_on) { _on = true; _from = nowUtc; _warned = false; }
            if (maxSec <= 0) return TxLimitStep.None;
            double s = (nowUtc - _from).TotalSeconds;
            // se qualcosa resta in aria lo stesso, dopo un altro giro si ferma di nuovo
            if (s >= maxSec) { _from = nowUtc; _warned = false; return TxLimitStep.Stop; }
            if (_warned || maxSec <= WarnSec || s < maxSec - WarnSec) return TxLimitStep.None;
            _warned = true;
            return TxLimitStep.Warn;
        }
    }
}
