// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: QTC del WAE condivisi, regole di trasmissione dalla definizione del contest, messaggi in coda.
using YaContest.Core.Contest;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly TransmitHold _txHold = new();
    QtcShare? _qtcShare;
    ContestSession? _qtcSession;

    /// <summary>Regole di trasmissione secondo la categoria scelta nella definizione del contest.</summary>
    public static InterlockRules RulesForContest(ContestDefinition def, string category) => InterlockDefinition.For(def, category);

    // ------------------------------------------------------------------ «TX VIETATO»
    /// <summary>La regola vieta a questa postazione di trasmettere sulla banda e nel modo in cui è; null = si può.</summary>
    public TxBan? Ban { get; private set; }
    (string Band, YaContest.Core.Model.Mode Mode) _banAt;

    /// <summary>Una volta al secondo.</summary>
    void MultiOpTick()
    {
        if (_link != null) UpdateTxBan();
    }

    /// <summary>Banda o modo cambiati: il riquadro non aspetta il secondo dopo.</summary>
    public void RadioMoved() { if (_link != null && _banAt != (_w.CurrentBand, _w.CurrentMode)) UpdateTxBan(); }

    void UpdateTxBan()
    {
        _banAt = (_w.CurrentBand, _w.CurrentMode);
        Ban = _link is { } l ? TxBan.From(l.Rules, l.Check(_banAt.Band, _s.MultiOpTx, MultNow(), _banAt.Mode), _banAt.Band, _banAt.Mode) : null;
        _w.ShowTxBan(_s.TxBanBanner ? Ban : null);
    }

    /// <summary>Stazione mult: il nominativo nel campo è un moltiplicatore nuovo? Null = campo vuoto, o questa è la run.</summary>
    bool? MultNow() => _s.MultiOpTx == 2 && _w.EntryCall.Length >= 3 && _w.LastEvaluation is { } ev ? ev.NewMults.Count > 0 : null;

    /// <summary>Tastiera CW o RTTY aperta prima di cambiare banda: il permesso era di quella di prima.</summary>
    bool TypingBanned()
    {
        if (Ban is not { BreaksRule: true } b) return false;
        _w.Toast("TX vietato: " + b.Text(DateTime.UtcNow));
        return true;
    }

    // ------------------------------------------------------------------ singolo operatore con due PC: il QSO vince sul CQ
    enum TxKind { Message, Cq, Tune }
    /// <summary>Che cosa si sta mandando: segue il messaggio nelle sue attese, anche su altri thread.</summary>
    readonly AsyncLocal<TxKind> _txKind = new();
    bool? TxIsCq => _txKind.Value switch { TxKind.Cq => true, TxKind.Message => false, _ => null };
    const double WaitTurnSec = 30;
    readonly SemaphoreSlim _txTurn = new(1, 1);

    /// <summary>Quello che si manda fino a Dispose è un CQ: un messaggio di QSO dell'altra radio può interromperlo.</summary>
    public IDisposable AsCq() { _txKind.Value = TxKind.Cq; return new EndCq(this); }
    sealed record EndCq(AppServices S) : IDisposable { public void Dispose() => S._txKind.Value = TxKind.Message; }

    /// <summary>Messaggio messo in coda dietro quello in aria: se è di un QSO, da adesso il CQ davanti non si interrompe più.</summary>
    void QueuedTx()
    {
        if (_link is { } l && TxIsCq == false) _ = l.RequestTransmitAsync(_w.CurrentBand, _s.MultiOpTx, null, _w.CurrentMode, false);
    }

    /// <summary>Permesso di trasmettere. Con un operatore solo un messaggio di QSO aspetta la fine di quello dell'altra radio; Esc lo toglie dall'attesa.</summary>
    async Task<TxDecision> AskTxAsync(PeerLink l, bool? newMult)
    {
        int gen = Volatile.Read(ref _txGen);
        Task<TxDecision> Ask() => l.RequestTransmitAsync(_w.CurrentBand, _s.MultiOpTx, newMult, _w.CurrentMode, TxIsCq);
        var d = await Ask().ConfigureAwait(false);
        if (!d.Wait) return d;
        _txHold.Leave(() => SetAmpTx(false));   // in attesa non si trasmette: amplificatore e band map restano liberi
        await _txTurn.WaitAsync().ConfigureAwait(false);   // due messaggi in attesa partono nell'ordine in cui sono stati premuti
        try
        {
            Ui(() => _w.Toast($"In attesa: l'altra radio ({d.By}) sta trasmettendo. Parte da solo quando finisce, Esc lo toglie"));
            var end = DateTime.UtcNow.AddSeconds(WaitTurnSec);
            while (d.Wait)
            {
                do await Task.Delay(30).ConfigureAwait(false);
                while (l.OthersOnAir && gen == Volatile.Read(ref _txGen) && DateTime.UtcNow < end);
                if (gen != Volatile.Read(ref _txGen)) return TxDecision.Deny("Messaggio tolto dall'attesa");
                if (DateTime.UtcNow >= end) return TxDecision.Deny($"L'altra radio ({d.By}) trasmette ancora: messaggio non mandato");
                d = await Ask().ConfigureAwait(false);
            }
            return d;
        }
        finally { _txHold.Enter(() => SetAmpTx(true)); _txTurn.Release(); }
    }

    /// <summary>QTC del log aperto in comune con le altre postazioni. Prima di link.Start().</summary>
    void StartQtcShare(PeerLink link, ContestSession s)
    {
        if (s.Def.Qtc?.Enabled != true) return;
        var share = _qtcShare = new QtcShare(link, () => s.Qtcs, t => s.FromNetwork(() => s.AddQtc(t)), t => s.FromNetwork(() => s.UpdateQtc(t)), id => s.FromNetwork(() => s.DeleteQtc(id)));
        share.Start();
        _qtcSession = s;
        s.Changed += QtcsChanged;   // salvati, corretti, cancellati, importati o annullati: ogni strada passa di qui
        var queue = new System.Collections.Concurrent.ConcurrentQueue<string>();   // una sincronizzazione intera in un colpo solo
        link.QtcChanged += gid => { queue.Enqueue(gid); Ui(() => QtcsFromNetwork(share, s, queue)); };
    }

    void StopQtcShare()
    {
        if (_qtcSession is { } s) s.Changed -= QtcsChanged;
        _qtcSession = null; _qtcShare = null;
    }

    void QtcsChanged()
    {
        try { _qtcShare?.LocalChanged(); } catch (Exception ex) { Diagnostics.Write("Multi-op QTC", ex); }
    }

    void QtcsFromNetwork(QtcShare share, ContestSession s, System.Collections.Concurrent.ConcurrentQueue<string> queue)
    {
        if (!ReferenceEquals(share, _qtcShare) || queue.IsEmpty) return;
        try
        {
            while (queue.TryDequeue(out var gid))
            {
                if (share.Remote(gid) is not { } q || s.Def.Qtc is not { } r) continue;
                // due postazioni con la stessa stazione nello stesso momento: il limite è di tutte insieme
                var other = QtcRules.OtherOf(q); var (rx, tx) = QtcRules.CountWith(s.Qtcs, other);
                if (rx + tx > r.MaxPerStation) _w.Toast($"QTC con {other}: {rx + tx} su tutte le postazioni, il massimo è {r.MaxPerStation}");
            }
            if (_linkFile != null && _link is { } l) Safe(() => l.Log.Save(_linkFile));
        }
        catch (Exception ex) { Diagnostics.Write("Multi-op QTC", ex); }
    }
}
