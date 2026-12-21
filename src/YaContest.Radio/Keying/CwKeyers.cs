// YA-CONTEST — GPL-3.0-or-later
// Manipolatori CW: linea DTR o RTS di una porta (anche condivisa con il CAT, es. IC-7300 "USB Keying (CW) = DTR"),
// K1EL WinKeyer (file WinkeyerKeyer.cs) e CW via CAT con Hamlib (rig_send_morse, opzionale).
using System.Collections.Concurrent;
using System.Diagnostics;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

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
        if (_disposed) { tcs.SetResult(false); return tcs.Task; }
        _abort = false;
        _q.Add((text, tcs));
        return tcs.Task;
    }

    public void Abort()
    {
        _abort = true;
        while (_q.TryTake(out var j)) j.Done.TrySetResult(false);
        Key(false);
        _ptt?.ForceOff();
    }

    void Key(bool down) { try { _port.SetLine(_line, down ^ Invert); } catch { } }

    public async Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct)
    {
        if (IsSending) return false;
        IsSending = true; SendingChanged?.Invoke(true);
        bool pttUp = false;
        try
        {
            if (_ptt != null) { _ptt.On(); pttUp = true; await Task.Delay(30, CancellationToken.None).ConfigureAwait(false); }
            Key(true);
            try { await Task.Delay(duration, ct).ConfigureAwait(false); } catch (OperationCanceledException) { }
            return true;
        }
        finally
        {
            Key(false);
            if (pttUp) { try { _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
            IsSending = false; SendingChanged?.Invoke(false);
        }
    }

    void SetSending(bool s) { if (IsSending == s) return; IsSending = s; try { SendingChanged?.Invoke(s); } catch { } }

    void Run()
    {
        foreach (var job in _q.GetConsumingEnumerable())
        {
            using var hi = PrecisionClock.HighResolution();
            SetSending(true);
            bool pttUp = false;
            try
            {
                if (_ptt != null && !_abort) { _ptt.On(); pttUp = true; }
                var current = job;
                while (true)
                {
                    bool ok = SendOne(current.Text);
                    current.Done.TrySetResult(ok);
                    if (!ok || _abort) break;
                    // messaggi accodati uno dopo l'altro: niente PTT su e giù in mezzo
                    if (!_q.TryTake(out current, 0)) break;
                }
            }
            catch (Exception) { job.Done.TrySetResult(false); }
            finally
            {
                Key(false);
                if (pttUp) { try { if (_abort) _ptt!.ForceOff(); else _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
                SetSending(false);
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
                Key(true);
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
        _claim.Dispose();
    }
}

/// <summary>CW inviato dalla radio con il comando CAT di Hamlib (rig_send_morse). Facoltativo: non tutte le radio lo hanno.</summary>
public sealed class RigCwKeyer : ICwKeyer
{
    readonly IRig _rig;
    int _wpm = 28;
    public RigCwKeyer(IRig rig) { _rig = rig; }
    public string Name => "CW via CAT (" + _rig.Name + ")";
    public int Wpm => _wpm;
    public bool IsSending { get; private set; }
    public event Action<char>? Echo { add { } remove { } }
    public event Action<bool>? SendingChanged;

    public async Task<bool> SendAsync(string text)
    {
        if (!_rig.CanSendMorse) throw new NotSupportedException("questa radio o questa versione di Hamlib non inviano CW via CAT");
        IsSending = true; SendingChanged?.Invoke(true);
        try
        {
            await _rig.SendMorseAsync(text.ToUpperInvariant()).ConfigureAwait(false);
            // la radio accetta il testo subito e lo trasmette dopo: si aspetta la durata stimata, così chi aspetta
            // la fine del messaggio (es. il CQ automatico) non riparte mentre la radio sta ancora trasmettendo
            await Task.Delay(MorseTiming.DurationMs(text, _wpm)).ConfigureAwait(false);
            return true;
        }
        finally { IsSending = false; SendingChanged?.Invoke(false); }
    }

    public void Abort() { _ = _rig.StopMorseAsync(); }
    /// <summary>La velocità del CW via CAT è quella del keyer della radio (si imposta dalla radio).</summary>
    public void SetSpeed(int wpm) => _wpm = wpm;
    public void Dispose() { }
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

