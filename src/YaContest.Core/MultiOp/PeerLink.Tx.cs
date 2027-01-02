// YA-CONTEST — GPL-3.0-or-later
// Permesso di trasmettere chiesto alla principale, anche su una linea lenta o che cade: mai due segnali insieme.
// Rete locale: se la principale non c'è si trasmette lo stesso, con un avviso, e a chi cade il permesso si toglie subito (come sempre).
// Da un'altra casa: la principale tiene il permesso a chi non sente più finché non scade, e chi trasmette si ferma prima di quella scadenza.
// Chi non sente la principale non comincia a trasmettere, se l'operatore non lo decide.
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

public sealed partial class PeerLink
{
    readonly object _txLock = new();
    volatile PeerConnection? _inNet;   // secondaria: il collegamento su cui è arrivato il benvenuto
    PeerConnection? _grantOn;          // quello su cui è arrivato il permesso di adesso
    PeerProtocol.TxReqBody? _lastReq;
    bool _onAir, _stray, _everAsked;
    int _askingTx, _released;
    long _leaseMs, _okUntil = long.MaxValue;   // orologio PeerConnection.NowMs
    volatile bool _aloneOk;

    /// <summary>Secondaria in un'altra casa: il permesso di trasmettere non vale più (linea caduta, o dato a un'altra). Va fermata la trasmissione.</summary>
    public event Action<string>? TxLeaseLost;

    const string AloneText = "la linea con la postazione principale è caduta e non si sa chi sta trasmettendo: se vuoi trasmettere lo stesso, premi «Trasmetti lo stesso» nella striscia in alto";
    const string LateText = "la postazione principale non ha risposto in tempo: riprova";
    const string LostText = "linea caduta: il permesso di trasmettere è scaduto";

    /// <summary>La principale è in un'altra casa: a linea caduta qui non si trasmette senza dirlo.</summary>
    bool FarMaster => _far || Interlocked.Read(ref _leaseMs) > 0;

    /// <summary>A linea caduta qui non si può trasmettere, finché l'operatore non dice di sì (<see cref="AllowAlone"/>).</summary>
    public bool TxStopped => !IsMaster && _inNet == null && FarMaster && !AloneAllowed;
    bool AloneAllowed => Options.FailOpenWhenDisconnected && (!FarMaster || Options.AloneWhenFar || _aloneOk);

    /// <summary>L'operatore ha sentito gli altri, o ha deciso: da qui si trasmette senza permesso finché la linea non torna.</summary>
    public void AllowAlone() => _aloneOk = true;

    async Task<TxDecision> AskTransmitAsync(string band, int tx, bool? isNewMult, Mode? mode, bool? cq, CancellationToken ct)
    {
        if (IsMaster) return Interlock!.Request(new TxRequest(Station, band, tx, isNewMult, mode, cq));
        var body = new PeerProtocol.TxReqBody { Band = band ?? "", Tx = tx, IsNewMult = isNewMult, Mode = mode, Cq = cq };
        // principale muta: chi trasmette non si sa, ma i tempi e i cambi di banda si contano anche dal log di qui
        TxDecision Alone()
        {
            if (!AloneAllowed) return TxDecision.Deny(FarMaster ? AloneText : "Interlock: master non raggiungibile");
            var d = Check(body.Band, tx, isNewMult, mode);
            if (!d.Allowed) return d;
            lock (_txLock) { _onAir = true; _lastReq = body; _grantOn = null; _okUntil = long.MaxValue; }   // quando la linea torna si chiede il permesso
            return TxDecision.Ok("Interlock non attivo: master non raggiungibile");
        }
        if (_inNet is not { IsOpen: true } c) return Alone();
        var r = await AskMasterAsync(c, body, ct).ConfigureAwait(false);
        if (r != null) return r;
        // collegati ma senza risposta: il permesso può averlo un'altra, quindi no. Se la principale è morta fra poco cade anche il collegamento
        return c.IsOpen && _inNet == c ? TxDecision.Deny(LateText) : Alone();
    }

    /// <summary>Una domanda alla principale; null = nessuna risposta in tempo. Un sì arrivato dopo si restituisce (<see cref="OnTxAnswer"/>).</summary>
    async Task<TxDecision?> AskMasterAsync(PeerConnection c, PeerProtocol.TxReqBody body, CancellationToken ct)
    {
        long id = body.Id = Interlocked.Increment(ref _reqId), at = PeerConnection.NowMs;
        var tcs = new TaskCompletionSource<TxDecision?>(TaskCreationOptions.RunContinuationsAsynchronously);
        _txWait[id] = tcs;
        TxDecision? r = null; int gen = 0;
        try
        {
            Task<bool> sent;
            lock (_txLock) { _askingTx++; _everAsked = true; gen = _released; sent = c.SendAsync(PeerProtocol.TxReq, body); }   // sotto lock: un rilascio non deve sorpassare la domanda
            if (await sent.ConfigureAwait(false)) await WaitAsync(tcs.Task, Options.RequestTimeout, ct, null).ConfigureAwait(false);
            tcs.TrySetResult(null);          // da adesso una risposta è in ritardo…
            r = await tcs.Task.ConfigureAwait(false);   // …ma se era già arrivata vale
            return r;
        }
        finally
        {
            _txWait.TryRemove(id, out _);
            lock (_txLock)
            {
                _askingTx--;
                if (r is { Allowed: true } && gen == _released) { _onAir = true; _stray = false; _lastReq = body; _grantOn = c; _okUntil = ValidUntil(at); }
            }
            DropStray();
        }
    }

    /// <summary>Fin quando vale un permesso confermato con un messaggio partito a quell'ora: un quinto meno di quanto lo tiene la principale, che lo conta da quando il messaggio arriva.</summary>
    long ValidUntil(long at) { var l = Interlocked.Read(ref _leaseMs); return l > 0 ? at + l - l / 5 : long.MaxValue; }

    void OnTxAnswer(PeerProtocol.TxResBody t)
    {
        var d = new TxDecision(t.Allowed, t.Reason, t.RetryAtUtc) { Warning = t.Warning, Wait = t.Wait, By = t.By };
        if (_txWait.TryGetValue(t.Id, out var w) && w.TrySetResult(d) || !t.Allowed) return;
        lock (_txLock) _stray = true;   // non lo aspetta più nessuno: lasciato lì bloccherebbe le altre
        DropStray();
    }

    /// <summary>Restituisce un permesso arrivato tardi, se intanto qui non si trasmette e non se ne aspetta un altro.</summary>
    void DropStray()
    {
        lock (_txLock)
        {
            if (!_stray || _onAir || _askingTx > 0) return;
            _stray = false;
            _ = _inNet?.SendAsync(PeerProtocol.TxRel, new PeerProtocol.Empty());
        }
    }

    void ReleaseFromMaster()
    {
        lock (_txLock)
        {
            _onAir = _stray = false; _grantOn = null; _okUntil = long.MaxValue; _released++;   // parte dopo le domande già mandate: una risposta ancora in viaggio non conta più
            _ = _inNet?.SendAsync(PeerProtocol.TxRel, new PeerProtocol.Empty());
        }
    }

    /// <summary>Il pong di un ping partito a quell'ora: a quell'ora la principale ci sentiva ancora.</summary>
    void KeepLease(PeerConnection c, long at)
    {
        lock (_txLock) if (_onAir && _grantOn == c && _okUntil != long.MaxValue) _okUntil = Math.Max(_okUntil, ValidUntil(at));
    }

    /// <summary>Benvenuto: un permesso rimasto di là da prima si restituisce; se qui si sta trasmettendo si richiede.</summary>
    void TxAfterWelcome(PeerConnection c, long leaseMs)
    {
        Interlocked.Exchange(ref _leaseMs, Math.Clamp(leaseMs, 0, 600_000));
        _inNet = c; _aloneOk = false;
        PeerProtocol.TxReqBody? again;
        lock (_txLock)
        {
            again = _onAir ? _lastReq : null;
            if (!_onAir && _askingTx == 0 && _everAsked) _ = c.SendAsync(PeerProtocol.TxRel, new PeerProtocol.Empty());
        }
        if (again != null) _ = AskAgainAsync(c, again);
    }

    async Task AskAgainAsync(PeerConnection c, PeerProtocol.TxReqBody b)
    {
        var d = await AskMasterAsync(c, new PeerProtocol.TxReqBody { Band = b.Band, Tx = b.Tx, IsNewMult = b.IsNewMult, Mode = b.Mode, Cq = b.Cq }, CancellationToken.None).ConfigureAwait(false);
        if (d is { Allowed: false } && FarMaster) LoseTx(d.Reason.Length > 0 ? d.Reason : LostText);
    }

    void LoseTx(string why)
    {
        lock (_txLock) { if (!_onAir) return; _onAir = false; _grantOn = null; _okUntil = long.MaxValue; }
        Raise(TxLeaseLost, why);
    }

    /// <summary>Cinque volte al secondo, anche mentre ci si ricollega: il permesso scaduto ferma la trasmissione.</summary>
    async Task TxWatchAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(200, ct).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
            bool over;
            lock (_txLock) over = _onAir && PeerConnection.NowMs > _okUntil;
            if (over) LoseTx(LostText);
        }
    }
}
