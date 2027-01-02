// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.MultiOp;

/// <summary>
/// "Gettone di trasmissione": chi vuole trasmettere chiede il permesso (Request), lo rilascia a fine trasmissione (Release).
/// Il permesso (lease) scade se non viene rinnovato entro <see cref="LeaseTimeout"/> (Renew, o una nuova Request),
/// così una stazione che sparisce dalla rete non blocca le altre. Thread-safe; nessun socket: lo usa il master del
/// collegamento fra istanze, o direttamente l'interfaccia quando tutte le radio sono sullo stesso computer.
/// </summary>
public sealed class TransmitInterlock
{
    readonly object _lock = new();
    readonly Dictionary<string, TxLease> _leases = new(StringComparer.OrdinalIgnoreCase);
    readonly Func<IReadOnlyCollection<TxLogEntry>> _log;
    readonly Func<DateTime> _clock;
    InterlockRules _rules;

    /// <param name="log">Fornisce il log condiviso al momento della richiesta.</param>
    /// <param name="clock">Orologio UTC (per i test); predefinito DateTime.UtcNow.</param>
    public TransmitInterlock(InterlockRules rules, Func<IReadOnlyCollection<TxLogEntry>> log, Func<DateTime>? clock = null)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _log = log ?? throw new ArgumentNullException(nameof(log));
        _clock = clock ?? (() => DateTime.UtcNow);
    }

    /// <summary>Durata di un permesso senza rinnovi.</summary>
    public TimeSpan LeaseTimeout { get; set; } = TimeSpan.FromSeconds(15);

    public InterlockRules Rules
    {
        get { lock (_lock) return _rules; }
        set { lock (_lock) _rules = value ?? throw new ArgumentNullException(nameof(value)); }
    }

    /// <summary>Cambiano le stazioni che hanno il permesso di trasmettere (sollevato fuori dal lock, da qualunque thread).</summary>
    public event Action<IReadOnlyList<TxLease>>? HoldersChanged;

    /// <summary>La stazione indicata sta chiamando CQ e un'altra (la seconda) deve mandare un messaggio di QSO.</summary>
    public event Action<string, string>? CqMustStop;

    public IReadOnlyList<TxLease> Holders { get { lock (_lock) return _leases.Values.ToList(); } }

    /// <summary>Chiede il permesso di trasmettere. Se la stazione lo ha già sulla stessa banda, lo rinnova.</summary>
    public TxDecision Request(TxRequest req, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? _clock();
        TxDecision d;
        IReadOnlyList<TxLease>? changed = null;
        string stopCq = "";
        lock (_lock)
        {
            bool expired = ExpireLocked(now);
            var others = _leases.Values.Where(l => !string.Equals(l.Station, req.Station, StringComparison.OrdinalIgnoreCase)).ToList();
            d = InterlockEngine.CanTransmit(_rules, req, _log(), others, now);
            if (d.Allowed)
            {
                _leases.TryGetValue(req.Station, out var old);
                bool renew = old != null && string.Equals(old.Band, req.Band, StringComparison.OrdinalIgnoreCase) && old.Tx == req.Tx && old.Mode == req.Mode;
                _leases[req.Station] = new TxLease(req.Station, req.Band, req.Tx, _rules.RoleOf(req.Tx), renew ? old!.GrantedUtc : now, now + LeaseTimeout, req.Mode,
                    old?.Cq == false ? false : req.Cq);   // un CQ messo in coda dietro un messaggio di QSO non lo fa diventare interrompibile
                if (!renew || expired) changed = _leases.Values.ToList();
            }
            else
            {
                if (expired) changed = _leases.Values.ToList();
                // il QSO vince sul CQ di un'altra radio; dietro un altro QSO aspetta solo il singolo operatore, che fa tutto da sé
                if (d.Block == TxBlock.Signal && req.Cq == false && (d.ByCq || _rules.SingleOperator))
                {
                    d = d with { Wait = true };
                    if (d.ByCq) stopCq = d.By;
                }
            }
        }
        if (changed != null) HoldersChanged?.Invoke(changed);
        if (stopCq.Length > 0) CqMustStop?.Invoke(stopCq, req.Station);
        return d;
    }

    /// <summary>Verifica senza prendere il permesso (per mostrare all'operatore se può passare in trasmissione).</summary>
    public TxDecision Check(TxRequest req, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? _clock();
        lock (_lock)
        {
            var others = _leases.Values.Where(l => l.ExpiresUtc > now && !string.Equals(l.Station, req.Station, StringComparison.OrdinalIgnoreCase)).ToList();
            return InterlockEngine.CanTransmit(_rules, req, _log(), others, now);
        }
    }

    /// <summary>Rinnova il permesso della stazione, se lo ha (chiamato a ogni segno di vita della stazione).</summary>
    public bool Renew(string station, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? _clock();
        lock (_lock)
        {
            if (!_leases.TryGetValue(station, out var l) || l.ExpiresUtc <= now) return false;
            _leases[station] = l with { ExpiresUtc = now + LeaseTimeout };
            return true;
        }
    }

    /// <summary>Fine trasmissione.</summary>
    public void Release(string station) => Remove(station);

    /// <summary>La stazione è uscita dalla rete: il suo permesso viene revocato subito.</summary>
    public void StationLost(string station) => Remove(station);

    void Remove(string station)
    {
        IReadOnlyList<TxLease>? changed = null;
        lock (_lock) if (_leases.Remove(station)) changed = _leases.Values.ToList();
        if (changed != null) HoldersChanged?.Invoke(changed);
    }

    /// <summary>Revoca i permessi scaduti; restituisce quanti.</summary>
    public int Expire(DateTime? nowUtc = null)
    {
        var now = nowUtc ?? _clock();
        IReadOnlyList<TxLease>? changed = null;
        int n;
        lock (_lock)
        {
            int before = _leases.Count;
            if (ExpireLocked(now)) changed = _leases.Values.ToList();
            n = before - _leases.Count;
        }
        if (changed != null) HoldersChanged?.Invoke(changed);
        return n;
    }

    bool ExpireLocked(DateTime now)
    {
        var dead = _leases.Values.Where(l => l.ExpiresUtc <= now).Select(l => l.Station).ToList();
        foreach (var s in dead) _leases.Remove(s);
        return dead.Count > 0;
    }
}
