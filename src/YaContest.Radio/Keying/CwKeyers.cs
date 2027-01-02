// YA-CONTEST — GPL-3.0-or-later
// Manipolatori CW: linea DTR o RTS di una porta (anche condivisa con il CAT, es. IC-7300 "USB Keying (CW) = DTR"),
// K1EL WinKeyer (file WinkeyerKeyer.cs) e CW via CAT con Hamlib (rig_send_morse, opzionale).
using System.Collections.Concurrent;
using System.Diagnostics;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Keying;

public interface ICwKeyer : IDisposable
{
    string Name { get; }
    int Wpm { get; }
    bool IsSending { get; }
    /// <summary>Accoda il testo; il Task finisce quando è stato trasmesso (true) o interrotto (false).</summary>
    Task<bool> SendAsync(string text);
    /// <summary>Interrompe subito: svuota la coda, tasto su, PTT giù.</summary>
    void Abort();
    void SetSpeed(int wpm);
    /// <summary>Carattere appena trasmesso (per evidenziare il testo inviato).</summary>
    event Action<char>? Echo;
    event Action<bool>? SendingChanged;
    /// <summary>
    /// Accordatura: tasto giù (portante) per <paramref name="duration"/>, PTT compreso; false se questo keyer non sa farlo.
    /// Si ferma prima con <paramref name="ct"/> o <see cref="Abort"/>.
    /// </summary>
    Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct) => Task.FromResult(false);
    /// <summary>Rilascio del tasto che si ripete finché non riesce; null = questo keyer non ha un tasto suo che possa restare giù.</summary>
    ReleaseRetry? Retry => null;
}

/// <summary>
/// CW su una linea di controllo (DTR o RTS) con i tempi generati qui, su un thread ad alta priorità con Stopwatch.
/// Linea alzata = tasto giù (Invert per il contrario). PTT facoltativo (PttController, es. sull'altra linea).
/// </summary>
public sealed class SerialLineCwKeyer : ICwKeyer
{
    readonly SharedPort _port;
    readonly PortLine _line;
    readonly PttController? _ptt;
    readonly IDisposable _claim;
    readonly BlockingCollection<(string Text, TaskCompletionSource<bool> Done)> _q = new();
    readonly Thread _thread;
    volatile bool _abort, _disposed;
    volatile int _wpm = 28;

    public SerialLineCwKeyer(SharedPort port, PortLine keyLine, PttController? ptt = null)
    {
        if (keyLine == PortLine.None) throw new ArgumentException("scegli DTR o RTS per il CW");
        _port = port; _line = keyLine; _ptt = ptt;
        _claim = port.ClaimLine(keyLine, "CW");
        Retry = new ReleaseRetry(again =>
        {
            if (again) return PttController.SetLineAgain(_port, _line, Invert);
            PttController.SetLine(_port, _line, Invert);
            return Task.CompletedTask;
        });
        _thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.Highest, Name = "YaContest CW " + port.Name };
        _thread.Start();
    }

    public string Name => $"CW su {_line.ToString().ToUpperInvariant()} di {_port.Name}";
    public int Wpm => _wpm;
    public int Weight { get; set; } = 50;
    /// <summary>Velocità media Farnsworth (0 = spenta).</summary>
    public int FarnsworthWpm { get; set; }
    public bool Invert { get; set; }
    public bool IsSending { get; private set; }
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    public void SetSpeed(int wpm) => _wpm = Math.Clamp(wpm, 5, 99);

    public Task<bool> SendAsync(string text)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (_disposed || PracticeLog.Active) { tcs.SetResult(false); return tcs.Task; }
        _abort = false;
        _q.Add((text, tcs));
        return tcs.Task;
    }

    public void Abort()
    {
        _abort = true;
        while (_q.TryTake(out var j)) j.Done.TrySetResult(false);
        if (IsSending) Retry.Request(); else if (Retry.Pending) Retry.Now(); else Key(false);
        _ = _ptt?.ForceOffAsync();   // Esc arriva dal thread dell'interfaccia: non si aspetta la radio
    }

    /// <summary>Tasto su alla fine della trasmissione: se la porta è persa si ritenta.</summary>
    public ReleaseRetry Retry { get; }
    void Starting() { if (Retry.Started() is { } f) try { f.Wait(Retry.WaitMs); } catch { } }

    void Key(bool down) { try { _port.SetLine(_line, down ^ Invert); } catch { } }
    /// <summary>Tasto giù: su una porta caduta non esce niente, e il messaggio non deve sembrare trasmesso.</summary>
    void Down()
    {
        if (!_port.IsOpen) throw new IOException($"{_port.Name} non è aperta");
        _port.SetLine(_line, !Invert);
    }

    public async Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct)
    {
        if (IsSending || PracticeLog.Active) return false;
        _tuning = true; IsSending = true; SendingChanged?.Invoke(true);
        bool pttUp = false, keyed = Retry.Pending;
        try
        {
            Starting();
            _port.Ready(); keyed = true;
            if (_ptt != null) { _ptt.On(); pttUp = true; await Task.Delay(30, CancellationToken.None).ConfigureAwait(false); }
            Down();
            try { await Task.Delay(duration, ct).ConfigureAwait(false); } catch (OperationCanceledException) { }
            return true;
        }
        finally
        {
            if (keyed) Retry.Request();   // porta assente: il tasto non si è mai abbassato, niente allarme
            if (pttUp) { try { _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
            IsSending = false; _tuning = false; SendingChanged?.Invoke(false);
        }
    }
    volatile bool _tuning;

    void SetSending(bool s) { if (IsSending == s) return; IsSending = s; try { SendingChanged?.Invoke(s); } catch { } }

    void Run()
    {
        foreach (var job in _q.GetConsumingEnumerable())
        {
            while (_tuning && !_abort && !_disposed) Thread.Sleep(10);   // macro premuta durante il TUNE: dopo, non sopra
            using var hi = PrecisionClock.HighResolution();
            SetSending(true);
            bool pttUp = false, ok = false, keyed = Retry.Pending;
            var current = job; Exception? lost = null;
            try
            {
                Starting();
                _port.Ready(); keyed = true;
                if (_ptt != null && !_abort)
                {
                    try { _ptt.On(); pttUp = true; } catch (IOException) { continue; }   // il motivo l'ha già detto il PTT
                }
                while (true)
                {
                    ok = SendOne(current.Text);
                    // messaggi accodati uno dopo l'altro: niente PTT su e giù in mezzo
                    if (!ok || _abort || !_q.TryTake(out var next, 0)) break;
                    current.Done.TrySetResult(true);
                    current = next; ok = false;
                }
            }
            catch (Exception ex) { ok = false; lost = ex; }
            finally
            {
                if (keyed) Retry.Request();   // porta assente: il tasto non si è mai abbassato, niente allarme
                if (pttUp) { try { if (_abort) _ptt!.ForceOff(); else _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
                SetSending(false);
                // finito solo adesso, col PTT aperto: da qui si lasciano il permesso del multi-operatore e l'amplificatore
                if (lost != null) current.Done.TrySetException(lost); else current.Done.TrySetResult(ok);
            }
        }
    }

    bool SendOne(string text)
    {
        var sw = Stopwatch.StartNew();
        double t = 0;
        bool Aborted() => _abort || _disposed;
        foreach (var tok in Morse.Tokens(text))
        {
            // la velocità si rilegge a ogni carattere: un cambio a metà messaggio vale dal carattere dopo
            var timing = new CwTiming(_wpm, Weight, FarnsworthWpm);
            if (tok == " ")
            {
                t += timing.WordSpaceMs - timing.CharSpaceMs;
                if (!PrecisionClock.WaitUntil(sw, t, Aborted)) return false;
                try { Echo?.Invoke(' '); } catch { }
                continue;
            }
            var code = Morse.Code(tok);
            if (code == null) continue;
            for (int i = 0; i < code.Length; i++)
            {
                Down();
                t += code[i] == '.' ? timing.DitMs : timing.DahMs;
                if (!PrecisionClock.WaitUntil(sw, t, Aborted)) { Key(false); return false; }
                Key(false);
                t += i == code.Length - 1 ? timing.CharSpaceMs : timing.ElementSpaceMs;
                if (!PrecisionClock.WaitUntil(sw, t, Aborted)) return false;
            }
            try { foreach (var ch in tok) Echo?.Invoke(ch); } catch { }
        }
        return true;
    }

    public void Dispose()
    {
        if (_disposed) return;
        Abort();
        _disposed = true;
        _q.CompleteAdding();
        _thread.Join(2000);
        Retry.Dispose();
        _claim.Dispose();
    }
}

/// <summary>Come partono verso la radio i caratteri scritti sulla tastiera CW quando il CW è via CAT.</summary>
public enum RigCwPacing
{
    /// <summary>Lettera per lettera con le radio che accodano (Icom, Kenwood, Elecraft), a parole con le altre.</summary>
    Auto,
    Letters,
    Words,
}

/// <summary>
/// CW inviato dalla radio con il comando CAT di Hamlib (rig_send_morse). Facoltativo: non tutte le radio lo hanno.
/// Sulle Yaesu il testo passa da una memoria del keyer: Hamlib prende un carattere solo come «suona la memoria n»
/// (una lettera è un errore, una cifra 1–5 suona quella memoria) e un testo nuovo copre quello ancora in trasmissione.
/// Per questo le lettere battute si raccolgono in parole, mai un carattere da solo, e si aspetta la fine della parola prima.
/// </summary>
public sealed class RigCwKeyer : ICwKeyer
{
    sealed record Item(string Text, TaskCompletionSource<bool> Done);

    readonly IRig _rig;
    readonly object _lock = new();
    readonly Queue<Item> _q = new();
    CancellationTokenSource _cts = new();
    bool _running, _speedRefused;
    int _wpm = 28, _rigWpm;
    long _lastTyped;

    public RigCwKeyer(IRig rig, RigCwPacing pacing = RigCwPacing.Auto)
    {
        _rig = rig;
        ByWords = pacing == RigCwPacing.Words || pacing == RigCwPacing.Auto && !QueuesLetters(rig.Name);
    }

    public string Name => "CW via CAT (" + _rig.Name + ")";
    public int Wpm => _wpm;
    public bool IsSending { get; private set; }
    public event Action<char>? Echo { add { } remove { } }
    public event Action<bool>? SendingChanged;
    /// <summary>Vero se il testo battuto parte a parole intere e una alla volta.</summary>
    public bool ByWords { get; }
    /// <summary>Pausa della battuta (ms) dopo la quale parte anche una parola senza lo spazio finale.</summary>
    public int WordPauseMs { get; init; } = 600;
    /// <summary>Caratteri al massimo per comando: le Yaesu ne tengono 50, le Icom 30.</summary>
    public int MaxChunk => ByWords ? 45 : 28;
    /// <summary>Registro dettagliato (se acceso nelle impostazioni): cosa parte, quando e gli errori.</summary>
    public Action<string>? Trace { get; set; }

    /// <summary>Radio che accodano da sole i caratteri mandati uno per volta.</summary>
    public static bool QueuesLetters(string rigName)
    {
        var n = " " + (rigName ?? "").ToUpperInvariant();
        return n.Contains("ICOM") || n.Contains(" IC-") || n.Contains("KENWOOD") || n.Contains(" TS-") || n.Contains("ELECRAFT");
    }

    /// <summary>Solo caratteri che si trasmettono: «;» chiuderebbe il comando CAT a metà.</summary>
    public static string Clean(string text)
    {
        var sb = new System.Text.StringBuilder(text.Length);
        foreach (var c in text.ToUpperInvariant()) if (c >= ' ' && c < 127 && c != ';') sb.Append(c); else if (c is '\n' or '\r' or '\t') sb.Append(' ');
        return sb.ToString();
    }

    /// <summary>
    /// Quanti caratteri di <paramref name="pending"/> mandare adesso: 0 = si aspetta il resto della parola.
    /// </summary>
    public static int ChunkLength(string pending, bool byWords, int max, bool paused)
    {
        if (pending.Length == 0) return 0;
        if (pending.Length > max)
        {
            int sp = pending.LastIndexOf(' ', max - 1);
            return sp > 0 ? sp + 1 : max;
        }
        if (!byWords || paused) return pending.Length;
        return pending.LastIndexOf(' ') + 1;
    }

    public Task<bool> SendAsync(string text)
    {
        if (PracticeLog.Active) return Task.FromResult(false);
        if (!_rig.CanSendMorse) throw new NotSupportedException("questa radio o questa versione di Hamlib non inviano CW via CAT");
        var it = new Item(Clean(text), new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously));
        lock (_lock)
        {
            _q.Enqueue(it);
            _lastTyped = Environment.TickCount64;
            if (!_running) { _running = true; var ct = _cts.Token; _ = Task.Run(() => PumpAsync(ct)); }
        }
        return it.Done.Task;
    }

    async Task PumpAsync(CancellationToken ct)
    {
        IsSending = true; SendingChanged?.Invoke(true);
        var pending = new System.Text.StringBuilder();
        var waiting = new Queue<(TaskCompletionSource<bool> Done, int End)>();   // fine di ogni testo, in caratteri ancora da mandare
        long busyUntil = Environment.TickCount64;
        try
        {
            while (true)
            {
                long typed;
                lock (_lock)
                {
                    ct.ThrowIfCancellationRequested();   // interrotto: quello che arriva dopo è della coda nuova
                    while (_q.Count > 0) { var it = _q.Dequeue(); pending.Append(it.Text); waiting.Enqueue((it.Done, pending.Length)); }
                    typed = _lastTyped;
                    if (pending.Length == 0 && Environment.TickCount64 >= busyUntil && !ct.IsCancellationRequested)
                    {
                        foreach (var w in waiting) w.Done.TrySetResult(true);
                        waiting.Clear();
                        _running = false;   // sotto lo stesso lock di SendAsync: un testo nuovo fa ripartire la coda
                        return;
                    }
                }
                ct.ThrowIfCancellationRequested();
                long now = Environment.TickCount64;
                // a parole: una alla volta; a lettere: la radio accoda, ma non le si riempie la memoria
                bool free = now >= busyUntil - (ByWords ? 0 : 1200);
                int n = free ? ChunkLength(pending.ToString(), ByWords, MaxChunk, now - typed >= WordPauseMs) : 0;
                if (n == 0) { await Task.Delay(20, ct).ConfigureAwait(false); continue; }

                var chunk = pending.ToString(0, n);
                pending.Remove(0, n);
                if (chunk.Trim().Length > 0)
                {
                    await SyncSpeedAsync().ConfigureAwait(false);
                    ct.ThrowIfCancellationRequested();
                    var send = ByWords ? chunk.Trim() + " " : chunk;   // mai un carattere da solo
                    Trace?.Invoke($"CW via CAT: «{send}» a {_wpm} WPM");
                    await _rig.SendMorseAsync(send).ConfigureAwait(false);
                    // la radio accetta il testo subito e lo trasmette dopo: si aspetta la durata stimata, così chi aspetta
                    // la fine del messaggio (es. il CQ automatico) non riparte mentre la radio sta ancora trasmettendo
                    busyUntil = Math.Max(Environment.TickCount64, busyUntil) + MorseTiming.DurationMs(send, _wpm) + (ByWords ? 7 * 1200 / Math.Clamp(_wpm, 5, 60) : 0);
                }
                // i testi usciti per intero finiscono quando la radio li ha trasmessi
                var rest = new Queue<(TaskCompletionSource<bool>, int)>();
                foreach (var (done, end) in waiting)
                    if (end <= n) _ = FinishAsync(done, busyUntil - Environment.TickCount64, ct);
                    else rest.Enqueue((done, end - n));
                waiting = rest;
            }
        }
        catch (OperationCanceledException)
        {
            foreach (var w in waiting) w.Done.TrySetResult(false);
            lock (_lock) RestartAfterAbort();
        }
        catch (Exception ex)
        {
            Trace?.Invoke("CW via CAT: errore " + ex.Message);
            foreach (var w in waiting) w.Done.TrySetException(ex);
            lock (_lock)
            {
                while (_q.Count > 0) _q.Dequeue().Done.TrySetException(ex);
                _running = false;
            }
        }
        finally { if (!_running) { IsSending = false; SendingChanged?.Invoke(false); } }
    }

    // un testo arrivato fra l'interruzione e la fine della coda vecchia non va perso
    void RestartAfterAbort()
    {
        _running = _q.Count > 0;
        if (_running) { var ct = _cts.Token; _ = Task.Run(() => PumpAsync(ct)); }
    }

    static async Task FinishAsync(TaskCompletionSource<bool> done, long ms, CancellationToken ct)
    {
        try { if (ms > 0) await Task.Delay((int)Math.Min(ms, 600000), ct).ConfigureAwait(false); done.TrySetResult(true); }
        catch (OperationCanceledException) { done.TrySetResult(false); }
    }

    /// <summary>La velocità di YA-CONTEST va anche al keyer della radio, se accetta il comando; altrimenti resta la sua.</summary>
    async Task SyncSpeedAsync()
    {
        int wpm = _wpm;
        if (_speedRefused || wpm == _rigWpm) return;
        try
        {
            if (await _rig.SetKeySpeedAsync(wpm).ConfigureAwait(false)) { _rigWpm = wpm; Trace?.Invoke($"velocità del keyer della radio: {wpm} WPM"); return; }
        }
        catch (Exception ex) { Trace?.Invoke("velocità del keyer rifiutata: " + ex.Message); }
        _speedRefused = true;
    }

    public void Abort()
    {
        lock (_lock)
        {
            while (_q.Count > 0) _q.Dequeue().Done.TrySetResult(false);
            _cts.Cancel(); _cts = new CancellationTokenSource();
        }
        Trace?.Invoke("CW via CAT: interrotto");
        _ = _rig.StopMorseAsync();
    }

    /// <summary>Vale dalla parola seguente, anche per il keyer della radio.</summary>
    public void SetSpeed(int wpm) => _wpm = Math.Clamp(wpm, 5, 60);
    public void Dispose() { lock (_lock) { while (_q.Count > 0) _q.Dequeue().Done.TrySetResult(false); _cts.Cancel(); } }
}

/// <summary>Durata del CW (PARIS: un punto = 1200/WPM ms; linea 3, spazio fra elementi 1, fra caratteri 3, fra parole 7).</summary>
public static class MorseTiming
{
    static readonly Dictionary<char, string> Code = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".", ['F'] = "..-.", ['G'] = "--.", ['H'] = "....", ['I'] = "..",
        ['J'] = ".---", ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--", ['N'] = "-.", ['O'] = "---", ['P'] = ".--.", ['Q'] = "--.-", ['R'] = ".-.",
        ['S'] = "...", ['T'] = "-", ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-", ['Y'] = "-.--", ['Z'] = "--..",
        ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-", ['5'] = ".....", ['6'] = "-....", ['7'] = "--...",
        ['8'] = "---..", ['9'] = "----.", ['/'] = "-..-.", ['?'] = "..--..", ['='] = "-...-", ['.'] = ".-.-.-", [','] = "--..--", ['+'] = ".-.-.",
    };

    /// <summary>Millisecondi per trasmettere <paramref name="text"/> a <paramref name="wpm"/> parole al minuto.</summary>
    public static int DurationMs(string text, int wpm)
    {
        double dit = 1200.0 / Math.Clamp(wpm, 5, 60);
        int units = 0;
        foreach (var w in (text ?? "").ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (units > 0) units += 7;
            int ci = 0;
            foreach (var ch in w)
            {
                if (!Code.TryGetValue(ch, out var c)) continue;
                if (ci++ > 0) units += 3;
                for (int k = 0; k < c.Length; k++) units += (c[k] == '-' ? 3 : 1) + (k > 0 ? 1 : 0);
            }
        }
        return (int)Math.Round(units * dit);
    }
}

