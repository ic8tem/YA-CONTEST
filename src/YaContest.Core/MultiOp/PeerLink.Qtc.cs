// YA-CONTEST — GPL-3.0-or-later
// Quale postazione manda i QTC (vedi QtcTurn): la sceglie la principale e lo dice a tutte, subito e a ogni collegamento.
namespace YaContest.Core.MultiOp;

public sealed partial class PeerLink
{
    const string OldQtcTurn = ", ma con una versione vecchia che non sa quale postazione manda i QTC: da lì non mandarne, o aggiornala";
    const string OldQtcMaster = ", ma con una versione vecchia che non fa scegliere chi manda i QTC: mettetevi d'accordo a voce, o aggiornala";

    volatile PeerProtocol.QtcTurnBody? _qtcTurn;   // secondaria: quello che ha detto la principale
    volatile bool _qtcOldMaster;

    /// <summary>È cambiata la postazione che manda i QTC (anche per scelta fatta qui).</summary>
    public event Action<string>? QtcSenderChanged;

    /// <summary>La regola in vigore: quella della principale, se l'ha detta.</summary>
    public QtcTurnRule QtcTurnRule => !Options.UsesQtc ? QtcTurnRule.Free : !IsMaster && _qtcOldMaster ? QtcTurnRule.OldMaster : _qtcTurn?.One ?? Options.QtcOneStation ? QtcTurnRule.One : QtcTurnRule.Free;
    /// <summary>La postazione che manda i QTC; vuoto = non ancora scelta.</summary>
    public string QtcSender => Log.QtcSender;

    /// <summary>Questa postazione può cominciare una serie di QTC?</summary>
    public QtcTurn MayStartQtc() => QtcTurn.Of(QtcTurnRule, Station, IsMaster, IsConnected, QtcSender, Peers);

    public string QtcLine => QtcTurn.Line(QtcTurnRule, Station, QtcSender, Peers);

    /// <summary>Principale: l'avviso per l'operatore, vuoto se non serve.</summary>
    public string QtcNotice => IsMaster ? QtcTurn.Notice(QtcTurnRule, QtcSender, Peers) : "";

    /// <summary>Principale: da adesso i QTC li manda <paramref name="station"/>. Restituisce perché no, null se è fatto.</summary>
    public string? ChooseQtcSender(string station)
    {
        if (!IsMaster) return "La postazione che manda i QTC si sceglie sulla postazione principale";
        var peers = Peers;
        if (QtcTurn.WhyNotChange(QtcSender, station, peers) is { } no) return no;
        Log.QtcSender = peers.First(p => Same(p.Station, station)).Station;
        Broadcast(PeerProtocol.QtcTurn, TurnBody(), null);
        Raise(QtcSenderChanged, Log.QtcSender);
        return null;
    }

    PeerProtocol.QtcTurnBody TurnBody() => new() { One = QtcTurnRule == QtcTurnRule.One, Station = QtcSender };

    /// <summary>Secondaria: la scelta della principale; null = versione vecchia, che non la conosce.</summary>
    void TakeQtcTurn(PeerProtocol.QtcTurnBody? b)
    {
        _qtcOldMaster = b == null;
        if (b == null) return;
        _qtcTurn = b;
        var now = b.Station ?? "";
        bool changed = !Same(Log.QtcSender, now);
        Log.QtcSender = now;
        if (changed && b.One) Raise(QtcSenderChanged, now);
    }
}
