// YA-CONTEST — GPL-3.0-or-later
// Multi-operatore: il progressivo lo dà la postazione principale, e arriva dopo un po' (o mai). Quello che si preme intanto si tiene da parte.
using YaContest.Core.Contest;

namespace YaContest.Core.MultiOp;

/// <summary>
/// Una richiesta di numero alla volta. Il numero arrivato per un QSO che intanto è cambiato non è andato in aria: serve al prossimo, così non si salta.
/// Tutto sul thread dell'interfaccia.
/// </summary>
public sealed class SerialWait
{
    readonly Func<(object? Log, string Band, string Call)> _now;
    readonly Func<string, Task<int?>> _ask;
    readonly Action<Action> _ui;
    readonly KeptAction _kept = new();
    readonly Dictionary<(object?, string), int> _spare = new();
    int _age;

    /// <param name="now">Log aperto, banda e nominativo nel campo.</param>
    /// <param name="ask">Chiede il numero per una banda; null = la principale non risponde.</param>
    /// <param name="ui">Esegue sul thread dell'interfaccia.</param>
    public SerialWait(Func<(object? Log, string Band, string Call)> now, Func<string, Task<int?>> ask, Action<Action> ui) { _now = now; _ask = ask; _ui = ui; }

    public bool Busy { get; private set; }

    /// <summary>La principale ha risposto, o no.</summary>
    public event Action<bool>? Answered;
    /// <summary>Fine di un'attesa in cui un'azione è rimasta indietro.</summary>
    public event Action<KeptAction.Result>? LeftBehind;

    object Key() { var n = _now(); return (n.Log, n.Band, _age); }

    /// <summary>I numeri avuti e non usati non valgono più: principale caduta o cambiata (potrebbe ridarli), log svuotato.</summary>
    public void DropSpare() => _spare.Clear();

    /// <summary>Cambiano ruolo, log o operatore: nemmeno quello che si sta aspettando vale più, e l'azione non si esegue.</summary>
    public void Forget() { _age++; DropSpare(); }

    /// <summary>Se si sta aspettando un numero tiene da parte l'azione; falso = non si aspetta niente.</summary>
    public bool Keep(Action? then, bool logs) { if (Busy) _kept.Start(Key(), _now().Call, then, logs); return Busy; }

    /// <summary>Chiede un numero, lo dà a <paramref name="got"/> e poi esegue.</summary>
    /// <param name="perBand">Una numerazione per banda.</param>
    /// <param name="got">Il numero, null se la principale non risponde.</param>
    /// <param name="again">Alla fine c'è da fare un'altra azione, e il numero non è per lei: si ricomincia.</param>
    /// <param name="next">Il numero è per la stazione dopo, non per quella nel campo: vale solo per <paramref name="then"/>.</param>
    public void Get(bool perBand, Action? then, bool logs, Action<int?> got, Action<Action?, bool> again, bool next = false)
    {
        var (log, band, call) = _now(); var slot = (log, perBand ? band : "");
        if (_spare.Remove(slot, out int spare)) { got(spare); then?.Invoke(); return; }
        var t = _ask(band);
        if (t.IsCompletedSuccessfully) { Answered?.Invoke(t.Result != null); got(t.Result); then?.Invoke(); return; }
        int age = _age; var key = Key();
        _kept.Start(key, call, then, logs); Busy = true;
        _ = t.ContinueWith(x => _ui(() =>
        {
            int? nr = x.IsCompletedSuccessfully ? x.Result : null;
            var here = _now(); var now = Key(); var end = _kept.End(now, here.Call);
            Busy = false; Answered?.Invoke(nr != null);
            bool mine = end.Go && age == _age && (next ? now.Equals(key) && here.Call == call : Equals(here.Log, log) && (!perBand || here.Band == band));
            if (!mine && nr is int n && age == _age && Equals(here.Log, log)) _spare[slot] = n;
            if (end.Lost.Length > 0) LeftBehind?.Invoke(end);
            if (mine) { got(nr); end.Then?.Invoke(); }
            else if (end.Go) again(end.Then, end.Logs);
        }), TaskScheduler.Default);
    }
}
