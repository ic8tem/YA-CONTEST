// YA-CONTEST — GPL-3.0-or-later
// RTTY in diretta (facoltativa): il testo del riquadro parte mentre lo si scrive, col PTT chiuso fino a Invio.
// FSK: fra un carattere e l'altro il keyer tiene agganciato chi riceve con i caratteri LTRS a riposo.
// AFSK: quello che si è scritto parte a gruppi, uno dopo l'altro; quando non si scrive non c'è nota.
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Senza scrivere nulla per questo tempo la trasmissione si chiude da sola (PTT dimenticato).</summary>
    const int RttyLiveIdleMs = 20000;
    readonly System.Text.StringBuilder _liveText = new();
    const char LiveEnd = '\u0004';   // Invio, in mezzo al testo: quello che segue è la trasmissione dopo
    volatile bool _live;
    long _liveLast;

    public bool RttyLiveOn => _live;

    /// <summary>Caratteri appena scritti nel riquadro RTTY: il primo chiude il PTT e comincia la trasmissione.</summary>
    public void RttyLiveType(string text)
    {
        if (text.Length == 0 || TypingBanned()) return;
        _txLimit.Touch(DateTime.UtcNow);
        lock (_liveText) { _liveText.Append(text); _liveLast = Environment.TickCount64; }
        if (_live) return;
        _live = true;
        _ = RttyLiveAsync();
    }

    /// <summary>Invio: si chiude dopo l'ultimo carattere scritto.</summary>
    public void RttyLiveFinish() { lock (_liveText) if (_live) _liveText.Append(LiveEnd); }

    (string Text, bool End) TakeLive()
    {
        lock (_liveText)
        {
            var t = _liveText.ToString();
            int k = t.IndexOf(LiveEnd);
            _liveText.Remove(0, k < 0 ? t.Length : k + 1);
            return (k < 0 ? t : t[..k], k >= 0);
        }
    }
    bool LiveIdle() { lock (_liveText) return _liveText.Length == 0 && Environment.TickCount64 - _liveLast > RttyLiveIdleMs; }

    async Task RttyLiveAsync()
    {
        int gen = Volatile.Read(ref _txGen);
        bool gate = false;
        bool Stopped() => gen != Volatile.Read(ref _txGen);
        try
        {
            if (_fsk == null && _s.RttyTx != "afsk")
            {
                Ui(() => _w.Toast("RTTY in FSK non attivo (linea o porta non disponibile): controlla Impostazioni › Radio, oppure scegli AFSK"));
                return;
            }
            if (!(gate = await TxGate().ConfigureAwait(false)) || Stopped()) return;
            HookEcho(); _txEchoLive = false;
            Ui(() => _w.Digital.BeginTx());
            _rtty?.SetTransmitting(true);
            bool first = true, last = false;
            // testo da mandare adesso; null = finito. Aspetta che si scriva qualcosa.
            string? Next()
            {
                while (!Stopped() && !last)
                {
                    var (t, end) = TakeLive();
                    if (end || t.Length == 0 && LiveIdle()) { t += _s.RttyAutoCrLf ? " \n" : " "; last = true; }
                    if (first && _s.RttyAutoCrLf) t = "\n" + t;
                    if (t.Length > 0) { first = false; return t; }
                    Thread.Sleep(15);
                }
                return null;
            }
            if (_fsk is { } fsk)
            {
                var ptt = _ptt;
                if (ptt != null) ptt.LeadMs = RttyLead;
                fsk.Hold = true;
                try
                {
                    Task<bool>? sent = null;
                    await Task.Run(() => { while (Next() is { } t) sent = fsk.SendAsync(t); }).ConfigureAwait(false);
                    fsk.Hold = false;
                    if (sent != null) await sent.ConfigureAwait(false);
                    while (fsk.IsSending && !Stopped()) await Task.Delay(20).ConfigureAwait(false);   // finché il PTT non si apre
                }
                finally { fsk.Hold = false; if (ptt != null) ptt.LeadMs = PttTimes.Lead; }
                return;
            }
            const int rate = 48000;
            (float[] s, int rate)? Chunk(bool lead)
            {
                if (Next() is not { } t) return null;
                var a = RttyEngine.TxAfsk(t, rate, _s.RttyMark, _s.RttyMark + _s.RttyShift);
                if (lead && _s.RttyLeadMs > 0) a = Tone(_s.RttyMark, Math.Clamp(_s.RttyLeadMs, 0, 2000) / 1000.0, rate).Concat(a).ToArray();
                Ui(() => _w.Digital.TxChars(t));
                return (a, rate);
            }
            if (await Task.Run(() => Chunk(true)).ConfigureAwait(false) is { } head)
                await PlayWithPtt(head.s, head.rate, gen, () => Chunk(false)).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException)
        { Ui(() => _w.Toast("Libreria RTTY (yartty) non trovata")); }
        catch (Exception ex) { Ui(() => _w.Toast("RTTY: " + ErrorText.Of(ex))); }
        finally
        {
            _rtty?.SetTransmitting(false);
            if (gate) TxDone();
            string rest;
            lock (_liveText) { rest = gate && !Stopped() ? _liveText.ToString() : ""; _liveText.Clear(); _live = false; }
            Ui(() =>
            {
                _w.Digital.EndTx();
                if (rest.Length > 0) RttyLiveType(rest);   // scritto dopo l'Invio: è già la trasmissione seguente
                else _w.Digital.LiveEnded();
            });
        }
    }
}
