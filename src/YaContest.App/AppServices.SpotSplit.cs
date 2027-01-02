// YA-CONTEST — GPL-3.0-or-later
// Split e RIT cambiando stazione: si spengono andando su uno spot, scrivendo una frequenza o cambiando banda (non girando il
// VFO, non ascoltando chi chiama in split). Se lo spot dice «UP 2» un secondo clic sullo stesso spot accende lo split.
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly SplitHints _splitHints = new();
    (string Call, double RxKHz, double TxKHz)? _splitOffer;

    /// <summary>Indicazione «UP 2», «QSX 14205» dello spot, letta nell'ultima mezz'ora; null se non c'è (o con l'opzione spenta).</summary>
    public SplitHint? SplitHintOf(SpotItem s) => !_s.SplitResetOnQsy || s.IsBeacon || s.IsPresence ? null : _splitHints.For(s.Call, s.FreqKHz, DateTime.UtcNow);

    /// <summary>Spegne split e RIT rimasti dalla stazione di prima. Se sono già spenti alla radio non va niente.</summary>
    void SplitRitOff()
    {
        _splitOffer = null;
        if (!_s.SplitResetOnQsy) return;
        if (_rig?.Split == true) SplitOff();
        if (_ritHz != 0 || _rig is { } r && r.RitHz != 0) SetRit(0);
    }

    /// <summary>Frequenza scritta dall'operatore: si va su un'altra stazione.</summary>
    public void QsyTyped(double khz)
    {
        if (!FreqPossible(khz)) return;
        SplitRitOff();
        SetFrequency(khz, splitDone: true);
    }

    /// <summary>Primo clic su uno spot con «UP»: si dice che cosa fa il secondo.</summary>
    void OfferSplit(SpotItem s, double dialKHz)
    {
        if (SplitHintOf(s) is not { } h) return;
        double tx = Math.Round(h.TxKHz - s.FreqKHz + dialKHz, 2);
        _splitOffer = (s.Call, dialKHz, tx);
        _w.Toast(FormattableString.Invariant($"{s.Call} ascolta «{h.Label}»: un altro clic sullo spot accende lo split, TX {tx:0.0} kHz"));
    }

    /// <summary>Secondo clic sullo stesso spot, con la radio ancora lì: split acceso. Vero se il clic è servito a questo.</summary>
    bool SplitClick(SpotItem s)
    {
        if (_splitOffer is not { } o || !o.Call.Equals(s.Call, StringComparison.OrdinalIgnoreCase) || Math.Abs(_w.FreqKHz - o.RxKHz) > 0.5 || SplitHintOf(s) == null) return false;
        if (SplitTxKHz is { } tx && Math.Abs(tx - o.TxKHz) < 0.05) _w.Toast(FormattableString.Invariant($"Split già acceso: TX {tx:0.00} kHz"));
        else SetSplitTx(o.TxKHz);
        if (!s.Call.Equals(_w.EntryCall, StringComparison.OrdinalIgnoreCase)) _w.PutText(s.Call, spot: true);
        return true;
    }
}
