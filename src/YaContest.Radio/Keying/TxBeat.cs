// YA-CONTEST — GPL-3.0-or-later
// Il battito del programma: un filo tutto suo, che non dipende dall'interfaccia. Quattro volte al secondo dice al guardiano (TxGuard)
// se si sta trasmettendo, e se l'interfaccia resta ferma per 5 secondi con la trasmissione in corso la fa fermare da qui: la porta è
// del programma, e finché lui vive il guardiano non può usarla.
namespace YaContest.Radio.Keying;

public sealed class TxBeat : IDisposable
{
    readonly Func<bool> _onAir; readonly Action<Action> _askUi; readonly Action _uiStuck; readonly Action<string>? _send;
    readonly AutoResetEvent _wake = new(false);
    readonly Thread _thread;
    readonly int _stuckMs, _beatMs;
    long _uiSeen; int _asked;
    volatile bool _stop, _fired;

    /// <param name="onAir">Il programma sta trasmettendo, o non sa se la radio ha smesso.</param>
    /// <param name="askUi">Fa eseguire un'azione all'interfaccia, senza aspettarla.</param>
    /// <param name="uiStuck">L'interfaccia non risponde più e si trasmette: fermare (chiamata da questo filo, una volta per blocco).</param>
    /// <param name="send">Riga al guardiano; null = senza guardiano. Un errore non ferma il battito.</param>
    public TxBeat(Func<bool> onAir, Action<Action> askUi, Action uiStuck, Action<string>? send, int stuckMs = TxGuard.SilenceMs, int beatMs = 250)
    {
        _onAir = onAir; _askUi = askUi; _uiStuck = uiStuck; _send = send; _stuckMs = stuckMs; _beatMs = beatMs;
        _thread = new Thread(Run) { IsBackground = true, Name = "YaContest battito", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    /// <summary>La trasmissione è cominciata o finita: il guardiano lo sa subito.</summary>
    public void Nudge() { try { _wake.Set(); } catch (ObjectDisposedException) { } }

    void Run()
    {
        long last = Environment.TickCount64, sent = 0; bool? told = null;
        Volatile.Write(ref _uiSeen, last);
        while (!_stop)
        {
            _wake.WaitOne(_beatMs);
            if (_stop) break;
            long now = Environment.TickCount64;
            // il PC ha dormito, o il programma intero è rimasto fermo: non è l'interfaccia che non risponde
            if (now - last > 2000) Volatile.Write(ref _uiSeen, now);
            last = now;
            bool tx; try { tx = _onAir(); } catch { tx = told == true; }
            if (tx != told || tx && now - sent >= 1000) { told = tx; sent = now; try { _send?.Invoke(tx ? "1" : "0"); } catch { } }
            if (!tx) { Volatile.Write(ref _uiSeen, now); _fired = false; continue; }
            if (Interlocked.Exchange(ref _asked, 1) == 0)
                try { _askUi(() => { Volatile.Write(ref _uiSeen, Environment.TickCount64); _fired = false; Volatile.Write(ref _asked, 0); }); } catch { Volatile.Write(ref _asked, 0); }
            if (_fired || now - Volatile.Read(ref _uiSeen) < _stuckMs) continue;
            _fired = true;
            try { _uiStuck(); } catch { }
        }
    }

    /// <summary>Ferma il battito; l'ultima parola al guardiano la dice chi chiude.</summary>
    public void Dispose() { _stop = true; Nudge(); if (Thread.CurrentThread != _thread) _thread.Join(1000); }
}
