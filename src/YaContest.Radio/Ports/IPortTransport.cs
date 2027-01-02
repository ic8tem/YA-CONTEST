// YA-CONTEST — GPL-3.0-or-later
// Trasporto a byte sotto una SharedPort: porta seriale vera, socket TCP (ser2net, convertitori seriale-Ethernet)
// oppure tubo in memoria (prove e simulatori). Le linee DTR/RTS esistono solo sulla porta seriale vera.
using System.IO.Ports;
using System.Net.Sockets;

namespace YaContest.Radio.Ports;

/// <summary>Un canale a byte bidirezionale, con le linee di controllo DTR/RTS se presenti.</summary>
public interface IPortTransport : IDisposable
{
    string Name { get; }
    bool IsOpen { get; }
    void Open();
    void Close();
    /// <summary>Scrive tutti i byte (bloccante). Chiamata da un solo thread alla volta (la coda di SharedPort).</summary>
    void Write(byte[] buffer, int offset, int count);
    /// <summary>Legge fino a count byte; restituisce 0 se nel tempo massimo non arriva niente. Lancia se la porta cade.</summary>
    int Read(byte[] buffer, int offset, int count, int timeoutMs);
    bool Dtr { get; set; }
    bool Rts { get; set; }
    bool HasControlLines { get; }
}

/// <summary>Impostazioni di una porta seriale (sempre senza controllo di flusso).</summary>
public sealed record SerialSettings(int Baud = 9600, Parity Parity = Parity.None, int DataBits = 8, StopBits StopBits = StopBits.One)
{
    public override string ToString() => $"{Baud} {DataBits}{Parity.ToString()[0]}{(StopBits == StopBits.One ? "1" : StopBits == StopBits.Two ? "2" : "1.5")}";
}

/// <summary>Porta seriale del sistema (COMx, /dev/ttyUSBx, /dev/cu.usbserial-x).</summary>
public sealed class SerialPortTransport : IPortTransport
{
    readonly SerialPort _p;
    public SerialPortTransport(string name, SerialSettings s)
    {
        Settings = s;
        _p = new SerialPort(name, s.Baud, s.Parity, s.DataBits, s.StopBits)
        {
            Handshake = Handshake.None, DtrEnable = false, RtsEnable = false, ReadTimeout = 100, WriteTimeout = 2000,
            ReadBufferSize = 16384, WriteBufferSize = 4096,
        };
    }

    public SerialSettings Settings { get; }
    public string Name => _p.PortName;
    public bool IsOpen => _p.IsOpen;
    public bool HasControlLines => true;

    public void Open()
    {
        try
        {
            // staccata mentre trasmetteva, SerialPort ricorda le linee alte e le rialzerebbe all'apertura
            if (!_p.IsOpen) { _p.DtrEnable = false; _p.RtsEnable = false; }
            _p.Open();
            // DTR e RTS bassi all'apertura: niente PTT o tasto abbassati per sbaglio
            _p.DtrEnable = false; _p.RtsEnable = false;
        }
        catch (UnauthorizedAccessException)
        {
            if (!OperatingSystem.IsWindows())
                throw new IOException($"{Name}: permesso negato. Su Linux aggiungi l'utente al gruppo dialout (sudo usermod -aG dialout $USER) e rientra nella sessione; oppure la porta è usata da un altro programma");
            throw new IOException($"{Name} è già usata da un altro programma (un altro logger, Omni-Rig, WSJT-X, fldigi…): chiudilo o lascia la porta a YA-CONTEST");
        }
        catch (FileNotFoundException) { throw new IOException($"{Name} non esiste: numero di porta sbagliato o cavo scollegato"); }
        catch (ArgumentOutOfRangeException ex) { throw new IOException($"{Name}: impostazioni non supportate dall'adattatore ({Settings}): {ex.Message}"); }
    }

    public void Close() { try { if (_p.IsOpen) { _p.DtrEnable = false; _p.RtsEnable = false; } } catch { } try { _p.Close(); } catch { } }

    public void Write(byte[] buffer, int offset, int count) => _p.Write(buffer, offset, count);

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        if (!_p.IsOpen) throw new IOException($"{Name} chiusa");
        int avail;
        try { avail = _p.BytesToRead; } catch (InvalidOperationException) { throw new IOException($"{Name} chiusa"); }
        if (avail == 0)
        {
            _p.ReadTimeout = Math.Max(1, timeoutMs);
            try { return _p.Read(buffer, offset, count); }
            catch (TimeoutException) { return 0; }
        }
        return _p.Read(buffer, offset, Math.Min(count, avail));
    }

    public bool Dtr { get => _p.DtrEnable; set { if (_p.IsOpen) _p.DtrEnable = value; } }
    public bool Rts { get => _p.RtsEnable; set { if (_p.IsOpen) _p.RtsEnable = value; } }
    public void Dispose() { Close(); _p.Dispose(); }
}

/// <summary>Collegamento TCP usato come porta (ser2net, ESP32, convertitori seriale-Ethernet). Niente DTR/RTS.</summary>
public sealed class TcpPortTransport : IPortTransport
{
    readonly string _host; readonly int _port;
    TcpClient? _c; NetworkStream? _ns;
    public TcpPortTransport(string host, int port) { _host = host; _port = port; }
    public string Name => $"{_host}:{_port}";
    public bool IsOpen => _c?.Connected == true;
    public bool HasControlLines => false;
    public bool Dtr { get; set; }
    public bool Rts { get; set; }

    public void Open()
    {
        var c = new TcpClient { NoDelay = true };
        try { if (!c.ConnectAsync(_host, _port).Wait(4000)) throw new TimeoutException(); }
        catch (Exception ex) when (ex is TimeoutException or AggregateException or SocketException)
        {
            c.Dispose();
            throw new IOException($"{Name} non risponde (indirizzo o porta sbagliati, apparecchio spento o porta TCP non attiva)");
        }
        _c = c; _ns = c.GetStream();
    }

    public void Close() { try { _ns?.Dispose(); } catch { } try { _c?.Dispose(); } catch { } _ns = null; _c = null; }
    public void Write(byte[] buffer, int offset, int count) => (_ns ?? throw new IOException($"{Name} chiusa")).Write(buffer, offset, count);

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        var c = _c ?? throw new IOException($"{Name} chiusa");
        if (!c.Client.Poll(timeoutMs * 1000, SelectMode.SelectRead)) return 0;
        int n = _ns!.Read(buffer, offset, count);
        if (n == 0) throw new IOException($"{Name}: collegamento chiuso dall'altra parte");
        return n;
    }

    public void Dispose() => Close();
}

/// <summary>
/// Coppia di estremi collegati in memoria: ciò che si scrive su A si legge da B e viceversa. Le linee DTR/RTS di un
/// estremo si leggono dall'altro (DtrIn/RtsIn) e ogni cambio viene registrato con l'istante: serve alle prove e ai simulatori.
/// </summary>
public sealed class MemoryPortTransport : IPortTransport
{
    readonly System.Collections.Concurrent.BlockingCollection<byte> _rx = new();
    MemoryPortTransport _peer = null!;
    volatile bool _open;
    bool _dtr, _rts;

    MemoryPortTransport(string name) { Name = name; }

    public static (MemoryPortTransport A, MemoryPortTransport B) CreatePair(string name = "MEM")
    {
        var a = new MemoryPortTransport(name + "-A"); var b = new MemoryPortTransport(name + "-B");
        a._peer = b; b._peer = a;
        return (a, b);
    }

    public string Name { get; }
    public bool IsOpen => _open;
    public bool HasControlLines => true;
    public void Open() => _open = true;
    public void Close() => _open = false;

    /// <summary>Cambi delle linee: (istante in ms da Stopwatch, "DTR"/"RTS", livello).</summary>
    public List<(double Ms, string Line, bool Level)> LineLog { get; } = new();
    static readonly System.Diagnostics.Stopwatch Clock = System.Diagnostics.Stopwatch.StartNew();

    public bool Dtr { get => _dtr; set { lock (LineLog) { if (_dtr != value) LineLog.Add((Clock.Elapsed.TotalMilliseconds, "DTR", value)); _dtr = value; } } }
    public bool Rts { get => _rts; set { lock (LineLog) { if (_rts != value) LineLog.Add((Clock.Elapsed.TotalMilliseconds, "RTS", value)); _rts = value; } } }
    /// <summary>Le linee alzate dall'altro estremo.</summary>
    public bool DtrIn => _peer._dtr;
    public bool RtsIn => _peer._rts;

    public void Write(byte[] buffer, int offset, int count)
    {
        if (!_open) throw new IOException(Name + " chiusa");
        for (int i = 0; i < count; i++) _peer._rx.Add(buffer[offset + i]);
    }

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        if (!_open) throw new IOException(Name + " chiusa");
        if (!_rx.TryTake(out var b, timeoutMs)) return 0;
        buffer[offset] = b; int n = 1;
        while (n < count && _rx.TryTake(out b)) buffer[offset + n++] = b;
        return n;
    }

    public void Dispose() => Close();
}
