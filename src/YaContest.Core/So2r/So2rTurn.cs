// YA-CONTEST — GPL-3.0-or-later
// SO2R: chi trasmette fra le due radio dello stesso PC. Le stesse regole del singolo operatore con due PC (TransmitInterlock):
// il QSO interrompe il CQ dell'altra radio, dietro un altro messaggio di QSO aspetta; il CQ non interrompe e non aspetta.
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Core.So2r;

/// <summary>
/// Il turno fra le due radio: prima di ogni trasmissione <see cref="EnterAsync"/>, alla fine <see cref="Leave"/>, sempre con la radio da cui è
/// partito il messaggio. Una radio in trasmissione a mano (pedale, VOX) tiene il turno finché la radio lo dice. Thread-safe.
/// </summary>
public sealed class So2rTurn
{
    /// <summary>Quanto aspetta un messaggio prima di rinunciare, come fra due PC.</summary>
    public static readonly TimeSpan MaxWait = TimeSpan.FromSeconds(30);
    /// <summary>Un turno preso e mai restituito non tiene ferma l'altra radio: dopo tanto vale solo se la radio trasmette davvero.</summary>
    public static readonly TimeSpan Unused = TimeSpan.FromSeconds(15);

    sealed record Turn(string Band, Mode Mode, bool? Cq, DateTime Since);

    readonly object _lock = new();
    readonly Turn?[] _turn = new Turn?[3];
    readonly Func<int, string?> _onAir;
    readonly Func<DateTime> _clock;
    readonly SemaphoreSlim _queue = new(1, 1);
    InterlockRules _rules;
    int _waiting;

    /// <param name="rules">Da <see cref="Rules"/>.</param>
    /// <param name="onAir">Banda della radio (1 o 2) se sta trasmettendo davvero, per mano del programma o no; null = non trasmette.</param>
    public So2rTurn(InterlockRules rules, Func<int, string?> onAir, Func<DateTime>? clock = null)
    { _rules = rules; _onAir = onAir; _clock = clock ?? (() => DateTime.UtcNow); }

    /// <summary>La radio sta chiamando CQ e l'altra deve mandare un messaggio di QSO: il CQ va fermato subito. Da qualunque thread.</summary>
    public event Action<int>? CqMustStop;

    /// <summary>
    /// Un segnale alla volta. Due insieme, su bande diverse, solo se il regolamento li ammette e <paramref name="two"/> lo chiede (servono keyer e
    /// audio separati). I tempi di banda non stanno qui: con un PC solo sono un avviso, non un blocco.
    /// </summary>
    public static InterlockRules Rules(InterlockRules contest, bool two = false) => two && contest.MaxSignals != 1
        ? InterlockPresets.Unlimited with { SingleOperator = true }
        : InterlockPresets.OneSignal with { SingleOperator = true };

    /// <summary>Le regole adesso: cambiano col contest e con la categoria.</summary>
    public InterlockRules Now { get { lock (_lock) return _rules; } set { lock (_lock) _rules = value; } }

    static string Name(int radio) => "Radio " + radio;

    /// <summary>La radio ha il turno, o trasmette a mano.</summary>
    public bool Busy(int radio) { lock (_lock) return Of(radio) != null; }

    Turn? Of(int radio)
    {
        var air = _onAir(radio);
        if (_turn[radio] is { } t)
        {
            if (air != null || _clock() - t.Since < Unused) return t;
            _turn[radio] = null;
        }
        return air == null ? null : new Turn(air, Mode.SSB, null, _clock());
    }

    /// <summary>Chiede il turno senza aspettare. <paramref name="cq"/>: vero = CQ, falso = messaggio di QSO, null = altro (TUNE, tastiera), che non aspetta.</summary>
    public TxDecision Ask(int radio, string band, Mode mode, bool? cq)
    {
        int o = So2rFocus.Other(radio);
        TxDecision d;
        lock (_lock)
        {
            var now = _clock();
            var others = Of(o) is { } t ? new[] { new TxLease(Name(o), t.Band, 1, TxRole.Run, t.Since, now, t.Mode, t.Cq) } : Array.Empty<TxLease>();
            d = InterlockEngine.CanTransmit(_rules, new TxRequest(Name(radio), band, 1, null, mode, cq), Array.Empty<TxLogEntry>(), others, now);
            if (d.Allowed) _turn[radio] = new Turn(band, mode, _turn[radio]?.Cq == false ? false : cq, now);   // un CQ in coda dietro un messaggio di QSO non lo rende interrompibile
            else if (d.Block == TxBlock.Signal && cq == false) d = d with { Wait = true };
        }
        if (d.Wait && d.ByCq) CqMustStop?.Invoke(o);
        return d;
    }

    /// <summary>Chiede il turno; un messaggio di QSO aspetta che l'altra radio finisca, e chi aspetta passa davanti a un CQ nuovo.</summary>
    /// <param name="giveUp">Perché smettere di aspettare (Esc, radio spostata); null = si aspetta ancora.</param>
    /// <param name="waiting">Comincia l'attesa: per dirlo a chi opera.</param>
    public async Task<TxDecision> EnterAsync(int radio, string band, Mode mode, bool? cq, Func<string?> giveUp, Action? waiting = null)
    {
        int o = So2rFocus.Other(radio);
        bool behind = Volatile.Read(ref _waiting) > 0 && !Busy(radio);
        if (behind && cq != false) return TxDecision.Deny($"Un messaggio della {Name(o)} aspetta il turno");
        if (!behind && Ask(radio, band, mode, cq) is var d && !d.Wait) return d;
        Interlocked.Increment(ref _waiting);
        try
        {
            waiting?.Invoke();
            var end = _clock() + MaxWait;
            await _queue.WaitAsync().ConfigureAwait(false);   // due messaggi in attesa partono nell'ordine in cui sono stati premuti
            try
            {
                string? Stop() => giveUp() ?? (_clock() >= end ? $"La {Name(o)} trasmette ancora: messaggio non mandato" : null);
                return Stop() is { } no ? TxDecision.Deny(no)
                    : await CqTurn.WaitAsync(Ask(radio, band, mode, cq), () => Task.FromResult(Ask(radio, band, mode, cq)), _ => Busy(o), _ => Stop()).ConfigureAwait(false);
            }
            finally { _queue.Release(); }
        }
        finally { Interlocked.Decrement(ref _waiting); }
    }

    /// <summary>Fine della trasmissione di quella radio (anche interrotta, anche non partita).</summary>
    public void Leave(int radio) { lock (_lock) _turn[radio] = null; }
}
