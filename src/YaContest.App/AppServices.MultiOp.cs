// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: QTC del WAE condivisi, regole di trasmissione dalla definizione del contest, messaggi in coda.
using YaContest.Core.Contest;
using YaContest.Core.Model;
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

    /// <summary>QTC del log aperto in comune con le altre postazioni. Prima di link.Start().</summary>
    /// <summary>Nome dell'altra postazione che ha registrato il QSO; null se è di questa o non si sa.</summary>
    public string? OtherStationOf(Qso q) => _link is { } l && l.Log.GidOf(q.Id) is { } g && l.Log.Get(g)?.Origin is { Length: > 0 } o && !o.Equals(l.Log.Station, StringComparison.OrdinalIgnoreCase) ? o : null;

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
