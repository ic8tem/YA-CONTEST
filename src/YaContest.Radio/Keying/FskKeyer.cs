// YA-CONTEST — GPL-3.0-or-later
// Trasmissione RTTY in FSK (Baudot, 45,45 baud di serie, 1 start, 5 dati, 1,5 stop) in due modi:
//  · Linea: i bit si generano qui su DTR o RTS di una SharedPort, con un thread ad alta priorità e Stopwatch
//    (22 ms per bit a 45,45 baud). Funziona anche sulla porta condivisa con il CAT (es. IC-7300 "USB Keying (RTTY) = DTR").
//    Di serie linea alzata = SPACE (il riposo, MARK, è a linea bassa come all'apertura della porta); Invert per il contrario.
//  · UART: una porta dedicata aperta a 45 baud, 5 bit, 1,5 stop: i byte li serializza l'UART dell'adattatore (TXD).
//    Attenzione: molti adattatori USB-seriale non scendono a 45 baud (gli FTDI sì, i CH340/PL2303 spesso no) e su
//    Linux/macOS 1,5 bit di stop non sono gestiti da termios: si ripiega su 2 bit di stop, che le radio accettano.
//    La porta UART non può essere quella del CAT (servirebbe un'altra velocità).
// PTT con PttController (CAT, DTR, RTS o nessuno). Coda di trasmissione con interruzione immediata.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Ports;
using YaContest.Radio.Ports;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Keying;

public enum FskOutput { Line, Uart }

public sealed class FskKeyer : IDisposable
{
    readonly SharedPort? _linePort;
    readonly PortLine _line;
    SerialPort? _uart;
    readonly string _uartName = ""; readonly int _uartBaud;
    readonly PttController? _ptt;
    readonly IDisposable? _claim;
    readonly BlockingCollection<(string Text, TaskCompletionSource<bool> Done)> _q = new();
    readonly Thread _thread;
    volatile bool _abort, _disposed;

    /// <summary>FSK su una linea di controllo di una porta (anche condivisa).</summary>
    public FskKeyer(SharedPort port, PortLine line, PttController? ptt = null)
    {
        if (line == PortLine.None) throw new ArgumentException("scegli DTR o RTS per l'FSK");
        Output = FskOutput.Line;
        _linePort = port; _line = line; _ptt = ptt;
        _claim = port.ClaimLine(line, "FSK");
        _thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.Highest, Name = "YaContest FSK " + port.Name };
        _thread.Start();
    }

    /// <summary>FSK sul TXD di una porta dedicata (UART a 45 baud, 5 bit).</summary>
    public FskKeyer(string uartPortName, PttController? ptt = null, int baud = 45)
    {
        Output = FskOutput.Uart;
        _ptt = ptt;
        _uartName = uartPortName; _uartBaud = baud;
        try { OpenUart(); } catch (IOException ex) { UartError = ex.Message; }   // cavo staccato: si riprova a ogni messaggio
        _thread = new Thread(Run) { IsBackground = true, Priority = ThreadPriority.AboveNormal, Name = "YaContest FSK UART " + uartPortName };
        _thread.Start();
    }

    void OpenUart()
    {
        if (_uart is { IsOpen: true }) return;
        CloseUart();
        _uart = OpenUart(_uartName, _uartBaud, out var note); UartNote = note; UartError = "";
    }
    void CloseUart() { var u = _uart; _uart = null; try { u?.Dispose(); } catch { } }

    static SerialPort OpenUart(string name, int baud, out string note)
    {
        note = "";
        foreach (var stop in new[] { StopBits.OnePointFive, StopBits.Two })
        {
            var p = new SerialPort(name, baud, Parity.None, 5, stop) { Handshake = Handshake.None, DtrEnable = false, RtsEnable = false, WriteTimeout = 5000 };
            try
            {
                p.Open();
                if (stop == StopBits.Two) note = "1,5 bit di stop non supportati da questa porta: si usano 2 bit di stop";
                return p;
            }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { p.Dispose(); throw new IOException($"{name} non esiste: numero di porta sbagliato o cavo scollegato"); }
            catch (Exception ex) when (ex is ArgumentOutOfRangeException or IOException or ArgumentException)
            {
                p.Dispose();
                if (stop == StopBits.Two) throw new IOException($"{name}: l'adattatore non accetta {baud} baud a 5 bit ({ex.Message}). Usa l'FSK su DTR/RTS oppure un adattatore FTDI");
            }
            catch (UnauthorizedAccessException) { p.Dispose(); throw new IOException($"{name} è già usata da un altro programma o manca il permesso (gruppo dialout su Linux)"); }
        }
        throw new IOException(name + ": apertura non riuscita");
    }

    public FskOutput Output { get; }
    /// <summary>Avviso sull'apertura UART (es. ripiego su 2 bit di stop), vuoto se tutto regolare.</summary>
    public string UartNote { get; private set; } = "";
    /// <summary>UART non aperta (motivo); vuoto se è aperta.</summary>
    public string UartError { get; private set; } = "";
    /// <summary>Velocità in baud (45,45 di serie; anche 50 e 75).</summary>
    public double Baud { get; set; } = 45.45;
    /// <summary>Bit di stop: 1,5 di serie (anche 2).</summary>
    public double StopBitsCount { get; set; } = 1.5;
    public BaudotVariant Variant { get; set; } = BaudotVariant.Ita2;
    public bool UnshiftOnSpace { get; set; } = true;
    /// <summary>Linea alzata = MARK invece di SPACE.</summary>
    public bool Invert { get; set; }
    /// <summary>Caratteri LTRS mandati all'inizio di ogni trasmissione per agganciare il ricevitore.</summary>
    public int PreambleLtrs { get; set; } = 2;
    /// <summary>
    /// Trasmissione tenuta aperta (testo scritto in diretta): con la coda vuota il PTT resta chiuso e si mandano
    /// caratteri LTRS a riposo, così chi riceve resta agganciato.
    /// </summary>
    public bool Hold { get => _hold; set => _hold = value; }
    volatile bool _hold;
    bool _figs;   // il ricevitore è rimasto in cifre dopo l'ultimo testo
    public bool IsSending { get; private set; }
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    public double BitMs => 1000.0 / Baud;

    /// <summary>Accoda il testo; il Task finisce a trasmissione completata (true) o interrotta (false).</summary>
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
        try { _uart?.DiscardOutBuffer(); } catch { }
        Mark();
        _ = _ptt?.ForceOffAsync();   // Esc arriva dal thread dell'interfaccia: non si aspetta la radio
    }

    /// <summary>Un bit sulla linea: su una porta caduta non esce niente, e il messaggio non deve sembrare trasmesso.</summary>
    void Level(bool mark)
    {
        if (!_linePort!.IsOpen) throw new IOException($"{_linePort.Name} non è aperta");
        _linePort.SetLine(_line, !mark ^ Invert);
    }
    void Mark() { try { _linePort?.SetLine(_line, Invert); } catch { } }

    void SetSending(bool s) { if (IsSending == s) return; IsSending = s; try { SendingChanged?.Invoke(s); } catch { } }

    void Run()
    {
        foreach (var job in _q.GetConsumingEnumerable())
        {
            using var hi = PrecisionClock.HighResolution();
            SetSending(true);
            bool pttUp = false, ok = false;
            var cur = job; Exception? lost = null;
            try
            {
                if (_linePort != null) _linePort.Ready(); else OpenUart();
                Mark();
                if (_ptt != null && !_abort)
                {
                    try { _ptt.On(); pttUp = true; } catch (IOException) { continue; }   // il motivo l'ha già detto il PTT
                }
                bool first = true;
                while (true)
                {
                    ok = SendText(cur.Text, first);
                    first = false;
                    if (!ok || _abort) break;
                    (string Text, TaskCompletionSource<bool> Done) next;
                    while (!_q.TryTake(out next, 0))
                    {
                        if (!_hold || _abort || _disposed) goto done;
                        cur.Done.TrySetResult(true);   // testo in diretta: questo pezzo è uscito, la trasmissione resta aperta
                        _figs = false;
                        if (!SendPlan(new List<(byte Code, char? Echo)> { (Baudot.LTRS, null) })) goto done;
                    }
                    cur.Done.TrySetResult(true);
                    cur = next; ok = false;
                }
                done:;
            }
            catch (Exception ex) { ok = false; lost = ex; if (_linePort == null) CloseUart(); }
            finally
            {
                Mark();
                if (pttUp) { try { if (_abort) _ptt!.ForceOff(); else _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
                SetSending(false);
                // finito solo adesso, col PTT aperto: da qui si lasciano il permesso del multi-operatore e l'amplificatore
                if (lost != null) cur.Done.TrySetException(lost); else cur.Done.TrySetResult(ok);
            }
        }
    }

    bool SendText(string text, bool preamble)
    {
        var codes = new List<byte>();
        if (preamble) for (int i = 0; i < PreambleLtrs; i++) codes.Add(Baudot.LTRS);
        // si codifica carattere per carattere per poter mandare l'eco al momento giusto
        var plan = new List<(byte Code, char? Echo)>();
        foreach (var c in codes) plan.Add((c, null));
        var enc = Baudot.Encode(text, Variant, UnshiftOnSpace, sendInitialShift: !preamble && (!_hold || _figs));
        string decoded = Baudot.Decode(enc, Variant, UnshiftOnSpace);
        int di = 0;
        foreach (var code in enc)
        {
            char? e = null;
            if (code != Baudot.LTRS && code != Baudot.FIGS && code != Baudot.CR && di < decoded.Length) e = decoded[di++];
            plan.Add((code, e));
        }

        _figs = enc.Length > 0 && EndsInFigures(enc, UnshiftOnSpace);
        return SendPlan(plan);
    }

    static bool EndsInFigures(byte[] codes, bool usos)
    {
        bool f = false;
        foreach (var c in codes) if (c == Baudot.FIGS) f = true; else if (c == Baudot.LTRS || c == Baudot.SPACE && usos) f = false;
        return f;
    }

    bool SendPlan(List<(byte Code, char? Echo)> plan)
    {
        if (_linePort == null) return SendUart(plan);
        var sw = Stopwatch.StartNew();
        double t = 0, bit = BitMs;
        bool Aborted() => _abort || _disposed;
        foreach (var (code, echo) in plan)
        {
            var bits = Baudot.FrameBits(code);
            for (int i = 0; i < 7; i++)
            {
                Level(bits[i]);
                t += i == 6 ? bit * StopBitsCount : bit;
                if (!PrecisionClock.WaitUntil(sw, t, Aborted)) { Mark(); return false; }
            }
            if (echo.HasValue) try { Echo?.Invoke(echo.Value); } catch { }
        }
        return true;
    }

    bool SendUart(List<(byte Code, char? Echo)> plan)
    {
        double charMs = BitMs * (6 + StopBitsCount);
        var sw = Stopwatch.StartNew();
        double t = 0;
        foreach (var (code, echo) in plan)
        {
            if (_abort || _disposed) return false;
            _uart!.Write(new[] { code }, 0, 1);
            t += charMs;
            // si segue il ritmo dell'UART per l'eco e per poter interrompere senza un buffer pieno di caratteri
            if (!PrecisionClock.WaitUntil(sw, t, () => _abort || _disposed)) return false;
            if (echo.HasValue) try { Echo?.Invoke(echo.Value); } catch { }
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
        _claim?.Dispose();
        CloseUart();
    }
}
