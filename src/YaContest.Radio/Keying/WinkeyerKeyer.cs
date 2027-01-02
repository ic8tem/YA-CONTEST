// YA-CONTEST — GPL-3.0-or-later
// K1EL WinKeyer 2 / 3 (WKUSB, WKmini, WK3, e i keyer compatibili). Porta seriale 1200 baud, 8 bit, nessuna parità,
// 2 bit di stop (i WK3 accettano anche 1 bit di stop). Comandi usati (dal manuale K1EL WK2/WK3):
//   0x00 0x04 nn  echo test (risponde nn)              0x00 0x02  host open (risponde con la revisione, es. 23 = WK2.3, 31 = WK3.1)
//   0x00 0x03     host close                           0x02 nn    velocità in WPM (5…99)
//   0x03 nn       peso (10…90, 50 normale)             0x04 a c   PTT lead / tail in unità di 10 ms
//   0x09 nn       configurazione pin (bit0 PTT, bit1 sidetone, bit2 KEY2, bit3 KEY1)
//   0x0A          svuota il buffer (abort)             0x0D nn    velocità Farnsworth (10…99; 0 = spenta)
//   0x0E nn       modo: bit2 eco seriale dei caratteri trasmessi, bit3 paddle invertiti, bit0 spaziatura contest,
//                 bit5-4 modo paddle (00 iambic B, 01 iambic A, 10 ultimatic, 11 bug), bit7 disattiva il watchdog
//   0x1B c1 c2    fonde due lettere in un prosegno (AR, SK, BT, KN…)
//   0x15          richiede lo stato
// Byte che arrivano dal WinKeyer: 11xxxxxx = stato (bit0 XOFF buffer quasi pieno, bit1 BREAKIN paddle, bit2 BUSY in
// trasmissione, bit3 KEYDOWN, bit4 WAIT); 10xxxxxx = valore del potenziometro di velocità (0…63, da sommare al minimo);
// altrimenti = eco del carattere appena trasmesso.
using System.Collections.Concurrent;
using System.IO.Ports;
using System.Text;
using YaContest.Radio.Ports;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Keying;

public static class WinkeyerProtocol
{
    public static readonly SerialSettings Serial = new(1200, Parity.None, 8, StopBits.Two);

    public static byte[] EchoTest(byte b = 0x55) => new byte[] { 0x00, 0x04, b };
    public static byte[] HostOpen() => new byte[] { 0x00, 0x02 };
    public static byte[] HostClose() => new byte[] { 0x00, 0x03 };
    public static byte[] SetSpeed(int wpm) => new byte[] { 0x02, (byte)Math.Clamp(wpm, 5, 99) };
    public static byte[] SetWeight(int weight) => new byte[] { 0x03, (byte)Math.Clamp(weight, 10, 90) };
    public static byte[] SetPttTiming(int leadMs, int tailMs) => new byte[] { 0x04, (byte)Math.Clamp(leadMs / 10, 0, 250), (byte)Math.Clamp(tailMs / 10, 0, 250) };
    public static byte[] SetPinConfig(byte cfg) => new byte[] { 0x09, cfg };
    public static byte[] ClearBuffer() => new byte[] { 0x0A };
    public static byte[] SetFarnsworth(int wpm) => new byte[] { 0x0D, (byte)(wpm <= 0 ? 0 : Math.Clamp(wpm, 10, 99)) };
    public static byte[] SetMode(byte mode) => new byte[] { 0x0E, mode };
    public static byte[] RequestStatus() => new byte[] { 0x15 };

    /// <summary>Modo di serie: iambic B, eco seriale acceso (bit2).</summary>
    public const byte ModeSerialEcho = 0x04;
    public const byte StatusXoff = 0x01, StatusBreakIn = 0x02, StatusBusy = 0x04, StatusKeyDown = 0x08, StatusWait = 0x10;

    const string Allowed = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789\"'()+,-./:;=?@ ";

    /// <summary>
    /// Testo per il WinKeyer: maiuscole, i prosegni [AR] [SK] [BT] [KN] e i caratteri '&lt;' (AR), '&gt;' e '*' (SK)
    /// diventano 0x1B c1 c2; prosegni di tre lettere o più si mandano come due lettere fuse + resto. Il resto si scarta.
    /// </summary>
    public static byte[] EncodeText(string text)
    {
        var b = new List<byte>();
        void Merge(char a, char c) { b.Add(0x1B); b.Add((byte)a); b.Add((byte)c); }
        foreach (var tok in Morse.Tokens(text))
        {
            if (tok.Length == 1)
            {
                char c = tok[0];
                if (c == '<') Merge('A', 'R');
                else if (c == '>' || c == '*') Merge('S', 'K');
                else if (c == 'Ø') b.Add((byte)'0');
                else if (Allowed.IndexOf(c) >= 0) b.Add((byte)c);
            }
            else if (tok.Length >= 2 && tok.All(ch => ch < 128 && char.IsLetterOrDigit(ch)))
            {
                Merge(tok[0], tok[1]);
                // WK fonde solo due caratteri: per prosegni più lunghi (es. [SOS]) il resto segue attaccato
                foreach (var ch in tok.Skip(2)) b.Add((byte)ch);
            }
        }
        return b.ToArray();
    }

    public enum ByteKind { Status, SpeedPot, Echo }

    public static ByteKind Classify(byte b) => (b & 0xC0) == 0xC0 ? ByteKind.Status : (b & 0xC0) == 0x80 ? ByteKind.SpeedPot : ByteKind.Echo;
}

public sealed class WinkeyerKeyer : ICwKeyer
{
    readonly SharedPort _port;
    readonly bool _ownsPort;
    readonly BlockingCollection<Job> _q = new();
    readonly Thread _sender;
    readonly object _lock = new();
    readonly AutoResetEvent _statusEvent = new(false);
    readonly List<Job> _inFlight = new();
    volatile bool _xoff, _busy, _abort, _disposed;
    long _echoCount;
    int _wpm = 28;

    sealed class Job
    {
        public byte[] Bytes = Array.Empty<byte>();
        public long EchoTarget;
        public TaskCompletionSource<bool> Done = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public bool Written;
        /// <summary>Ritento di rilascio ancora in viaggio alla partenza: svuoterebbe anche questo testo, si lascia finire.</summary>
        public Task? After;
    }

    /// <summary>WinKeyer su una porta già aperta (1200 8N2). Chiamare <see cref="OpenAsync"/> prima di trasmettere.</summary>
    public WinkeyerKeyer(SharedPort port, bool ownsPort = false)
    {
        _port = port; _ownsPort = ownsPort;
        _port.DataReceived += OnData;
        Retry = new ReleaseRetry(again => again || _needInit ? Task.Run(ReleaseAgain) : _port.WriteAsync(_tuning ? KeyUp : WinkeyerProtocol.ClearBuffer()));
        _sender = new Thread(SendLoop) { IsBackground = true, Name = "YaContest WinKeyer", Priority = ThreadPriority.AboveNormal };
        _sender.Start();
    }

    /// <summary>Apre la porta (dal gestore delle porte) e il WinKeyer.</summary>
    public static async Task<WinkeyerKeyer> OpenAsync(string portName, SerialPortManager? manager = null)
    {
        var p = (manager ?? SerialPortManager.Default).Acquire(portName, WinkeyerProtocol.Serial);
        var k = new WinkeyerKeyer(p, ownsPort: true);
        try { await k.OpenAsync().ConfigureAwait(false); }
        catch { k.Dispose(); throw; }
        return k;
    }

    public string Name => $"WinKeyer {(Version > 0 ? (Version / 10.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "")} su {_port.Name}".Replace("  ", " ");
    public int Version { get; private set; }
    public int Wpm => _wpm;
    public bool IsSending => _busy || !_q.IsCompleted && _q.Count > 0;
    public int Weight { get; set; } = 50;
    public int FarnsworthWpm { get; set; }
    public int PttLeadMs { get; set; }
    public int PttTailMs { get; set; }
    /// <summary>Configurazione dei pin (comando 0x09); null = lasciare quella del WinKeyer.</summary>
    public byte? PinConfig { get; set; }
    /// <summary>Registro di modo (0x0E). L'eco seriale (bit2) serve per sapere quando un messaggio è finito.</summary>
    public byte ModeRegister { get; set; } = WinkeyerProtocol.ModeSerialEcho;
    /// <summary>DTR alzato all'apertura (alcune interfacce seriali alimentano il WinKeyer da DTR).</summary>
    public bool DtrHigh { get; set; } = true;
    public byte LastStatus { get; private set; }
    /// <summary>Paddle toccati durante la trasmissione (BREAKIN): il WinKeyer ha già interrotto il messaggio.</summary>
    public event Action? PaddleBreakIn;
    /// <summary>Potenziometro di velocità mosso: valore 0…63 da sommare al minimo impostato.</summary>
    public event Action<int>? SpeedPotChanged;
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    TaskCompletionSource<int>? _versionTcs;
    TaskCompletionSource<byte>? _echoTestTcs;
    /// <summary>La porta è caduta e il WinKeyer non è ancora tornato in modo host: il testo lo ignorerebbe senza dirlo.</summary>
    volatile bool _needInit;
    volatile bool _lost, _released;

    public Task OpenAsync() => InitAsync();

    /// <summary>Apertura del WinKeyer, anche dopo che l'USB è caduta (alimentato da lì riparte da zero).</summary>
    async Task InitAsync()
    {
        if (DtrHigh) _port.Dtr = true;
        // prova d'eco: c'è un WinKeyer su questa porta?
        _echoTestTcs = new TaskCompletionSource<byte>(TaskCreationOptions.RunContinuationsAsynchronously);
        _port.Write(WinkeyerProtocol.EchoTest(0x55));
        var echo = await Task.WhenAny(_echoTestTcs.Task, Task.Delay(1500)).ConfigureAwait(false);
        _echoTestTcs = null;
        if (echo is not Task<byte> { Status: TaskStatus.RanToCompletion } et || et.Result != 0x55)
            throw new IOException($"Il WinKeyer non risponde su {_port.Name} (controlla porta, cavo e alimentazione; 1200 baud)");
        var ver = _versionTcs = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        _port.Write(WinkeyerProtocol.HostOpen());
        var v = await Task.WhenAny(ver.Task, Task.Delay(1500)).ConfigureAwait(false);
        _versionTcs = null;
        if (v != ver.Task) throw new IOException($"Il WinKeyer su {_port.Name} non ha risposto all'apertura (host open)");
        Version = ver.Task.Result;
        var init = new List<byte>();
        init.AddRange(WinkeyerProtocol.SetMode(ModeRegister));
        init.AddRange(WinkeyerProtocol.SetSpeed(_wpm));
        if (Weight != 50) init.AddRange(WinkeyerProtocol.SetWeight(Weight));
        init.AddRange(WinkeyerProtocol.SetPttTiming(PttLeadMs, PttTailMs));
        if (PinConfig.HasValue) init.AddRange(WinkeyerProtocol.SetPinConfig(PinConfig.Value));
        if (FarnsworthWpm > 0) init.AddRange(WinkeyerProtocol.SetFarnsworth(FarnsworthWpm));
        await _port.WriteAsync(init.ToArray()).ConfigureAwait(false);
    }

    void OnData(byte[] data)
    {
        foreach (var b in data)
        {
            // lo stato (da 0x80 in su) può arrivare in mezzo: non è né l'eco di prova né la versione
            if (_echoTestTcs is { } et) { if (b < 0x80) et.TrySetResult(b); continue; }
            if (_versionTcs is { } vt && b < 0x80) { _versionTcs = null; vt.TrySetResult(b); continue; }
            switch (WinkeyerProtocol.Classify(b))
            {
                case WinkeyerProtocol.ByteKind.Status:
                    LastStatus = b;
                    bool wasBusy = _busy;
                    _xoff = (b & WinkeyerProtocol.StatusXoff) != 0;
                    _busy = (b & WinkeyerProtocol.StatusBusy) != 0;
                    if ((b & WinkeyerProtocol.StatusBreakIn) != 0) { try { PaddleBreakIn?.Invoke(); } catch { } }
                    if (wasBusy != _busy) try { SendingChanged?.Invoke(_busy); } catch { }
                    if (!_busy)
                    {
                        // con l'eco seriale la fine di un messaggio la dice l'eco dell'ultimo carattere; lo stato "fermo"
                        // può arrivare prima che l'ultimo byte sia nel buffer, quindi vale solo se resta fermo per un po'
                        if ((ModeRegister & WinkeyerProtocol.ModeSerialEcho) == 0) CompleteWritten(all: true);
                        else _ = Task.Delay(400).ContinueWith(_ => { if (!_busy) CompleteWritten(all: true); }, TaskScheduler.Default);
                    }
                    _statusEvent.Set();
                    break;
                case WinkeyerProtocol.ByteKind.SpeedPot:
                    try { SpeedPotChanged?.Invoke(b & 0x3F); } catch { }
                    break;
                default:
                    char c = (char)b;
                    if (c != ' ') Interlocked.Increment(ref _echoCount);
                    try { Echo?.Invoke(c); } catch { }
                    CompleteWritten(all: false);
                    break;
            }
        }
    }

    void CompleteWritten(bool all)
    {
        lock (_lock)
        {
            long echoed = Interlocked.Read(ref _echoCount);
            while (_inFlight.Count > 0)
            {
                var j = _inFlight[0];
                if (!j.Written) break;
                if (!all && echoed < j.EchoTarget) break;
                _inFlight.RemoveAt(0);
                // l'ultimo carattere è uscito ma il PTT del WinKeyer resta chiuso per la sua coda: finito solo dopo
                if (!all && _inFlight.Count == 0 && PttTailMs > 0) _ = Task.Delay(PttTailMs).ContinueWith(_ => j.Done.TrySetResult(true), TaskScheduler.Default);
                else j.Done.TrySetResult(true);
            }
        }
    }

    long _echoPlanned;

    public Task<bool> SendAsync(string text)
    {
        if (PracticeLog.Active) return Task.FromResult(false);
        var bytes = WinkeyerProtocol.EncodeText(text);
        var job = new Job { Bytes = bytes };
        if (bytes.Length == 0 || _disposed) { job.Done.SetResult(!_disposed); return job.Done.Task; }
        if (_needInit) { job.Done.SetResult(false); return job.Done.Task; }   // non pronto: il ritento continua
        _abort = false; job.After = Retry.Started();
        lock (_lock)
        {
            // caratteri che torneranno come eco (i comandi 0x1B non tornano, le lettere fuse sì)
            long n = bytes.Count(x => x >= 0x21 && x < 0x80);
            _echoPlanned += n;
            job.EchoTarget = _echoPlanned;
            _inFlight.Add(job);
        }
        _q.Add(job);
        return job.Done.Task;
    }

    void SendLoop()
    {
        foreach (var job in _q.GetConsumingEnumerable())
        {
            if (_abort) continue;
            int sent = 0;
            try
            {
                if (job.After is { } before) try { before.Wait(Retry.WaitMs); } catch { }
                if (_needInit) throw new IOException("WinKeyer non pronto");
                foreach (var b in job.Bytes)
                {
                    // controllo di flusso: con XOFF il buffer del WinKeyer è quasi pieno, si aspetta lo stato successivo
                    while (_xoff && !_abort && !_disposed) _statusEvent.WaitOne(100);
                    if (_abort || _disposed) break;
                    _port.WriteAsync(new[] { b }).Wait(2000);
                    sent++;
                }
                lock (_lock) job.Written = true;
            }
            catch (Exception)
            {
                _lost = true;
                if (_needInit || !_port.IsOpen) Retry.Request();   // questo messaggio aveva tolto il ritento: si continua a riaprire
                lock (_lock)
                {
                    // via dalla fila, e i caratteri mai partiti non torneranno come eco: i messaggi seguenti non li aspettano
                    int at = _inFlight.IndexOf(job);
                    if (at >= 0)
                    {
                        long never = job.Bytes.Skip(sent).Count(x => x >= 0x21 && x < 0x80);
                        _inFlight.RemoveAt(at); _echoPlanned -= never;
                        foreach (var j in _inFlight.Skip(at)) j.EchoTarget -= never;
                    }
                }
                job.Done.TrySetResult(false);
            }
        }
    }

    /// <summary>Peso del CW (10…90, 50 = normale).</summary>
    public void SetWeight(int weight)
    {
        Weight = Math.Clamp(weight, 10, 90);
        try { _port.Write(WinkeyerProtocol.SetWeight(Weight)); } catch { }
    }

    /// <summary>Ritardo e coda del PTT gestito dal WinKeyer (unità di 10 ms).</summary>
    public void SetPttTiming(int leadMs, int tailMs)
    {
        PttLeadMs = leadMs; PttTailMs = tailMs;
        try { _port.Write(WinkeyerProtocol.SetPttTiming(leadMs, tailMs)); } catch { }
    }

    /// <summary>Accordatura: comando «Key Immediate» del WinKeyer (0x0B 01 … 0x0B 00); il PTT lo gestisce il WinKeyer.</summary>
    public async Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct)
    {
        if (_needInit || PracticeLog.Active) return false;
        if (Retry.Started() is { } f) try { await f.ConfigureAwait(false); } catch { }
        if (_needInit) { Retry.Request(); return false; }
        try { _port.Write(new byte[] { 0x0B, 0x01 }); } catch { return false; }
        _tuning = true;
        try { await Task.Delay(duration, ct).ConfigureAwait(false); } catch (OperationCanceledException) { }
        finally { Retry.Request(); _tuning = false; }
        return true;
    }

    static readonly byte[] KeyUp = { 0x0B, 0x00 };
    volatile bool _tuning;
    /// <summary>Tasto su e buffer vuoto, finché il WinKeyer non li ha presi: un comando perso lascia la portante accesa.</summary>
    public ReleaseRetry Retry { get; }

    async Task ReleaseAgain()
    {
        var b = KeyUp.Concat(WinkeyerProtocol.ClearBuffer()).ToArray();
        if (!_needInit) try { await _port.WriteAsync(b).ConfigureAwait(false); return; } catch { }
        // USB staccata e riattaccata: finché il WinKeyer non risponde si ricomincia da qui, una scrittura riuscita non basta
        _needInit = true;
        _port.Close();
        if (_released) return;
        _port.Open();
        bool was = _busy; _busy = _xoff = false; _statusEvent.Set();
        if (was) try { SendingChanged?.Invoke(false); } catch { }
        if (DtrHigh) _port.Dtr = true;
        await _port.WriteAsync(WinkeyerProtocol.ClearBuffer()).ConfigureAwait(false);   // alimentato a parte sta ancora trasmettendo: si ferma subito
        await InitAsync().ConfigureAwait(false);
        await _port.WriteAsync(b).ConfigureAwait(false);
        _needInit = false;
    }

    public void SetSpeed(int wpm)
    {
        _wpm = Math.Clamp(wpm, 5, 99);
        try { _port.Write(WinkeyerProtocol.SetSpeed(_wpm)); } catch { }
    }

    public void Abort()
    {
        _abort = true;
        while (_q.TryTake(out _)) { }
        bool air = _tuning || _busy || _lost; _lost = false; lock (_lock) air |= _inFlight.Count > 0;
        if (air) Retry.Request(); else if (Retry.Pending) Retry.Now(); else try { _port.Write(WinkeyerProtocol.ClearBuffer()); } catch { }
        lock (_lock)
        {
            foreach (var j in _inFlight) j.Done.TrySetResult(false);
            _inFlight.Clear();
            _echoPlanned = Interlocked.Read(ref _echoCount);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        Abort();
        _disposed = true;
        _q.CompleteAdding();
        Retry.Dispose();
        try { _port.WriteAsync(WinkeyerProtocol.HostClose()).Wait(500); } catch { }
        _port.DataReceived -= OnData;
        _sender.Join(1000);
        _released = true;   // un ritento ancora in viaggio non riapre la porta
        if (_ownsPort) _port.Release();
    }
}
