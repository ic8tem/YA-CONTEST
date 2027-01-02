// YA-CONTEST — GPL-3.0-or-later
// Messaggio che chiude il QSO: il QSO va nel log solo se il messaggio è partito davvero; altrimenti i campi restano pieni.
using Avalonia.Controls;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    bool _txWait;      // si aspetta di sapere se il messaggio è partito: un secondo Invio non fa niente
    string _txWaitCall = "";
    bool _txClosing;   // il messaggio che parte adesso è quello che chiude il QSO

    /// <summary>Esc premuto in un'altra finestra: ferma la trasmissione e il CQ automatico, come nella principale.</summary>
    public void StopSending() { StopCqLoop(); Services?.AbortTx(); }

    string[] LineNow() => _exch.Prepend(_call).Select(t => t.Text ?? "").ToArray();

    /// <summary>
    /// Manda il messaggio che chiude il QSO e registra quando è partito. Se è negato (multi-op, amplificatore, beacon) o non parte
    /// (keyer, porta, radio, file vocale) il QSO non va nel log e si dice perché. Niente da trasmettere (macro vuota, fonia senza
    /// WAV, tasto a mano): si registra subito. <paramref name="force"/>, Ctrl+Invio: si registra comunque.
    /// </summary>
    /// <param name="logged">Dopo la registrazione, se nel frattempo la riga non è di un'altra stazione.</param>
    /// <param name="called">Il messaggio chiama già il primo in attesa («TU NOW»): nel campo va lui, e in attesa quello scritto intanto.</param>
    void SendThenLog(Func<TxAttempt?> send, bool force = false, Action? logged = null, bool called = false)
    {
        if (_txWait || _session is not { } s) return;
        var call = EntryCall; var q = Candidate(); var line = LineNow(); var todo = _taken;   // com'è adesso: mentre si aspetta si può già scrivere il prossimo
        TxAttempt? tx;
        _txClosing = true;
        try { tx = send(); } finally { _txClosing = false; }
        void Log()
        {
            var ahead = EntryLine.TypedAhead(line, LineNow())?.TrimStart();   // con la scrittura libera fra i due nominativi c'è uno spazio
            LogNow(q, keep: ahead == null, waiting: EntryLine.TakesWaiting(ahead, called), taken: todo);
            if (ahead != null) logged?.Invoke();
            if (ahead is { Length: > 0 })
            {
                if (EntryCall.Length == 0) { _call.Text = ahead; _call.CaretIndex = ahead.Length; }
                else if (!EntryLine.SameStation(ahead, EntryCall)) StackAdd(FirstCall(ahead));
            }
            ShowEsm();
            if (tx != null) _ = tx.Ended.ContinueWith(_ => { if (tx.AfterLog(call) is { } m) Toast(m); }, TaskScheduler.Default);
        }
        if (tx == null || force || tx.Started.IsCompleted && tx.Started.Result) { Log(); return; }
        _txWait = true; _txWaitCall = call; int mine = _line;
        _ = tx.Started.ContinueWith(t => Dispatcher.UIThread.Post(() => InLine(mine, () =>
        {
            _txWait = false;
            if (!t.Result)
            {
                _info2.Text = tx.NotLogged(call);
                _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
                ShowEsm(); return;
            }
            if (_session == s) Log();
            else Toast($"{call} non registrato: nel frattempo è stato aperto un altro log");
        })), TaskScheduler.Default);
    }

    // ------------------------------------------------------------------ «NR?» dopo la registrazione
    (ContestSession? Session, long Id) _lastLogged;

    /// <summary>A campo vuoto, l'ultimo QSO registrato da qui: F2, Ins e i messaggi col progressivo ripetono il suo scambio. Null = si manda il numero nuovo.</summary>
    Qso? Repeated() => _session is { } s && _lastLogged.Session == s && EntryCall.Length == 0 && !_qtc.Active ? s.Log.LastOrDefault(q => q.Id == _lastLogged.Id) : null;

    TxAttempt? SendRepeat(string text, Qso q)
    {
        var rst = q.SentRst is "59" or "599" or "" ? SentRstDefault : q.SentRst;
        return SendExpanded(Expand(text, "", q.SentNr, rst), EntryLine.RepeatLabel(_session!.Engine, q));
    }

    /// <summary>Un messaggio mandato col nominativo nel campo: se poi non parte, quella stazione non ha sentito niente.</summary>
    TxAttempt? NoteTx(TxAttempt? tx)
    {
        var call = EntryCall;
        if (tx == null || call.Length < 3) return tx;
        bool first = _place.Sent(call); int mine = _line;
        if (_txClosing) return tx;
        _ = tx.Started.ContinueWith(t =>
        {
            if (t.Result) return;
            Dispatcher.UIThread.Post(() => InLine(mine, () => { if (first && _place.Call == call) _place.NotSent(); if (_esmCall.Equals(call, StringComparison.OrdinalIgnoreCase)) { _esmCall = ""; ShowEsm(); } }));
        }, TaskScheduler.Default);
        return tx;
    }
}
