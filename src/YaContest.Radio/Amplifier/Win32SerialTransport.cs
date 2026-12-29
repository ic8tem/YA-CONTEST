// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (SerialLink.cs, classe NativeSerialLink), riusato con il permesso dell'autore.
// Apertura diretta con le API Win32, con gli stessi passi di jssc (la libreria Java usata dallo sketch Processing
// originale dell'amplificatore): alcuni driver USB-seriale (es. CH340) rifiutano l'apertura di System.IO.Ports con
// "Un dispositivo collegato al sistema non è in funzione", mentre accettano questa.
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

/// <summary>
/// Porta seriale aperta "come jssc": CreateFile asincrono, parametri DCB (con varianti per i driver che ne rifiutano
/// qualcuno), DTR/RTS alzati se richiesto, ricezione guidata da WaitCommEvent(EV_RXCHAR), scrittura asincrona con
/// sblocco della porta e secondo tentativo. Read e Write vanno chiamati ciascuno da un solo thread alla volta.
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class Win32SerialTransport : IPortTransport
{
    readonly int _baud;
    readonly bool _raise;
    SafeFileHandle? _h;
    IntPtr _ovWait, _ovRead, _ovWrite, _mask, _rbuf;
    ManualResetEvent? _evWait, _evRead, _evWrite;
    const int RBufSize = 4096;
    readonly object _rd = new(), _wr = new();
    volatile bool _open;
    bool _waitPending, _dtr, _rts;
    int _waitFailures;

    /// <param name="raiseLines">true = DTR e RTS alti all'apertura (serve all'amplificatore); false = bassi.</param>
    public Win32SerialTransport(string name, int baud, bool raiseLines = true)
    {
        Name = name; _baud = baud; _raise = raiseLines;
    }

    public string Name { get; }
    /// <summary>Variante dei parametri accettata dal driver (per la diagnosi).</summary>
    public string Mode { get; private set; } = "Win32";
    public bool IsOpen => _open;
    public bool HasControlLines => true;

    public void Open()
    {
        if (_open) return;
        var h = CreateFile(@"\\.\" + Name, GENERIC_READ | GENERIC_WRITE, 0, IntPtr.Zero, OPEN_EXISTING, FILE_FLAG_OVERLAPPED, IntPtr.Zero);
        if (h.IsInvalid) { var e = Err($"{Name}: apertura"); h.Dispose(); throw e; }
        _h = h;
        int ovSize = Marshal.SizeOf<NativeOverlapped>();
        _ovWait = Marshal.AllocHGlobal(ovSize);
        _ovRead = Marshal.AllocHGlobal(ovSize);
        _ovWrite = Marshal.AllocHGlobal(ovSize);
        _mask = Marshal.AllocHGlobal(4);
        _rbuf = Marshal.AllocHGlobal(RBufSize);
        _evWait = new(false); _evRead = new(false); _evWrite = new(false);
        try
        {
            var orig = new DCB { DCBlength = (uint)Marshal.SizeOf<DCB>() };
            if (!GetCommState(h, ref orig)) throw Err($"{Name}: lettura parametri");
            ConfigurePort(orig, (uint)_baud);
            // ReadFile restituisce subito quello che c'è nel buffer
            var to = new COMMTIMEOUTS { ReadIntervalTimeout = uint.MaxValue, WriteTotalTimeoutConstant = 2000 };
            SetCommTimeouts(h, ref to);
            PurgeComm(h, PURGE_RXCLEAR | PURGE_TXCLEAR);
            if (!SetCommMask(h, EV_RXCHAR)) throw Err($"{Name}: attivazione ricezione");
        }
        catch { FreeAll(); throw; }
        _waitPending = false; _waitFailures = 0;
        _open = true;
    }

    /// <summary>
    /// Alcuni driver rifiutano certi valori del DCB: si provano varianti, dalla più completa (identica a jssc) alla
    /// minima. Se le rifiuta tutte si prosegue come jssc con i parametri attuali del driver.
    /// </summary>
    void ConfigurePort(DCB orig, uint baud)
    {
        uint lines = _raise ? 1u : 0u;   // fDtrControl / fRtsControl = ENABLE / DISABLE
        var variants = new (string name, Func<DCB, DCB> make)[]
        {
            ("jssc", d =>
            {
                Basic(ref d, baud);
                d.Flags = SetBits(d.Flags, 4, 2, lines);
                d.Flags = SetBits(d.Flags, 12, 2, lines);
                d.Flags &= ~((1u << 2) | (1u << 3) | (1u << 6) | (1u << 8) | (1u << 9) | (1u << 10) | (1u << 11) | (1u << 14));
                d.Flags |= 1u << 7;                     // fTXContinueOnXoff
                d.XonLim = 2048; d.XoffLim = 512; d.XonChar = 17; d.XoffChar = 19;
                return d;
            }),
            ("jssc senza Xon/Xoff", d =>
            {
                Basic(ref d, baud);
                d.Flags = SetBits(d.Flags, 4, 2, lines);
                d.Flags = SetBits(d.Flags, 12, 2, lines);
                d.Flags &= ~((1u << 2) | (1u << 3) | (1u << 6) | (1u << 8) | (1u << 9) | (1u << 14));
                return d;
            }),
            ("solo velocità", d =>
            {
                Basic(ref d, baud);
                if (!_raise) { d.Flags = SetBits(d.Flags, 4, 2, 0); d.Flags = SetBits(d.Flags, 12, 2, 0); }
                return d;
            }),
        };
        foreach (var (name, make) in variants)
        {
            var d = make(orig);
            if (SetCommState(_h!, ref d)) { Mode = "Win32, " + name; ApplyLines(_raise, _raise); return; }
        }
        ApplyLines(_raise, _raise);
        var now = new DCB { DCBlength = (uint)Marshal.SizeOf<DCB>() };
        GetCommState(_h!, ref now);
        Mode = $"Win32, parametri del driver {now.BaudRate} baud";
    }

    void ApplyLines(bool dtr, bool rts)
    {
        EscapeCommFunction(_h!, dtr ? SETDTR : CLRDTR);
        EscapeCommFunction(_h!, rts ? SETRTS : CLRRTS);
        _dtr = dtr; _rts = rts;
    }

    public bool Dtr
    {
        get => _dtr;
        set { if (_open && _h != null) { EscapeCommFunction(_h, value ? SETDTR : CLRDTR); _dtr = value; } }
    }

    public bool Rts
    {
        get => _rts;
        set { if (_open && _h != null) { EscapeCommFunction(_h, value ? SETRTS : CLRRTS); _rts = value; } }
    }

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        lock (_rd)
        {
            for (int round = 0; round < 3; round++)
            {
                var h = _h;
                if (!_open || h == null) throw new IOException($"{Name} chiusa");
                if (!ClearCommError(h, out _, out var st)) throw Err($"{Name}: porta non più disponibile");
                if (st.cbInQue > 0)
                {
                    uint want = Math.Min(st.cbInQue, (uint)Math.Min(count, RBufSize));
                    PrepareOverlapped(_ovRead, _evRead!);
                    bool r = ReadFile(h, _rbuf, want, IntPtr.Zero, _ovRead);
                    if (!Complete(r, _ovRead, _evRead!, 1000, out var got) || got == 0) return 0;
                    Marshal.Copy(_rbuf, buffer, offset, (int)got);
                    return (int)got;
                }
                // attende l'arrivo di caratteri (nessun polling); un'attesa scaduta resta in corso per la chiamata dopo
                if (!_waitPending)
                {
                    PrepareOverlapped(_ovWait, _evWait!);
                    Marshal.WriteInt32(_mask, 0);
                    if (WaitCommEvent(h, _mask, _ovWait)) continue;   // evento già avvenuto
                    int err = Marshal.GetLastWin32Error();
                    if (err != ERROR_IO_PENDING)
                    {
                        if (!_open) throw new IOException($"{Name} chiusa");
                        if (++_waitFailures > 20) throw new Win32Exception(err, $"{Name}: ricezione interrotta");
                        Thread.Sleep(20);   // errore transitorio del driver
                        return 0;
                    }
                    _waitPending = true;
                }
                if (!_evWait!.WaitOne(Math.Max(1, timeoutMs))) return 0;
                _waitPending = false;
                if (!GetOverlappedResult(h, _ovWait, out _, false))
                {
                    if (!_open) throw new IOException($"{Name} chiusa");
                    if (++_waitFailures > 20) throw Err($"{Name}: ricezione interrotta");
                    Thread.Sleep(20);
                    return 0;
                }
                _waitFailures = 0;
            }
            return 0;
        }
    }

    public void Write(byte[] data, int offset, int count)
    {
        lock (_wr)
        {
            var h = _h;
            if (!_open || h == null) throw new IOException($"{Name} chiusa");
            var buf = Marshal.AllocHGlobal(Math.Max(1, count));
            try
            {
                Marshal.Copy(data, offset, buf, count);
                PrepareOverlapped(_ovWrite, _evWrite!);
                bool ok = WriteFile(h, buf, (uint)count, IntPtr.Zero, _ovWrite);
                if (!Complete(ok, _ovWrite, _evWrite!, 2000, out _))
                {
                    var first = Err($"{Name}: scrittura");
                    // Sblocco della porta: errori azzerati, trasmissione svuotata, XON forzato; poi un secondo tentativo
                    Unjam(h);
                    PrepareOverlapped(_ovWrite, _evWrite!);
                    ok = WriteFile(h, buf, (uint)count, IntPtr.Zero, _ovWrite);
                    if (!Complete(ok, _ovWrite, _evWrite!, 1000, out _)) throw new IOException(first.Message, first);
                }
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
    }

    void Unjam(SafeFileHandle h)
    {
        try
        {
            ClearCommError(h, out _, out _);
            PurgeComm(h, PURGE_TXABORT | PURGE_TXCLEAR);
            EscapeCommFunction(h, SETXON);
            if (_raise) { EscapeCommFunction(h, SETDTR); EscapeCommFunction(h, SETRTS); }
        }
        catch { }
    }

    public void Close()
    {
        if (_h == null) return;
        _open = false;
        try { SetCommMask(_h, 0); } catch { }          // sblocca WaitCommEvent
        try { CancelIoEx(_h, IntPtr.Zero); } catch { }
        lock (_rd)
            lock (_wr)
            {
                if (_waitPending) { try { GetOverlappedResult(_h, _ovWait, out _, true); } catch { } _waitPending = false; }
                FreeAll();
            }
    }

    void FreeAll()
    {
        _open = false;
        try { _h?.Dispose(); } catch { }
        _h = null;
        foreach (var p in new[] { _ovWait, _ovRead, _ovWrite, _mask, _rbuf })
            if (p != IntPtr.Zero) Marshal.FreeHGlobal(p);
        _ovWait = _ovRead = _ovWrite = _mask = _rbuf = IntPtr.Zero;
        _evWait?.Dispose(); _evRead?.Dispose(); _evWrite?.Dispose();
        _evWait = _evRead = _evWrite = null;
    }

    public void Dispose() => Close();

    static void Basic(ref DCB d, uint baud)
    {
        d.DCBlength = (uint)Marshal.SizeOf<DCB>();
        d.BaudRate = baud;
        d.ByteSize = 8;
        d.Parity = 0;          // NOPARITY
        d.StopBits = 0;        // ONESTOPBIT
        d.Flags |= 1;          // fBinary
        d.Flags &= ~(1u << 1); // fParity
    }

    static uint SetBits(uint v, int shift, int width, uint value)
    {
        uint mask = ((1u << width) - 1) << shift;
        return (v & ~mask) | ((value << shift) & mask);
    }

    static void PrepareOverlapped(IntPtr ov, ManualResetEvent ev)
    {
        ev.Reset();
        Marshal.StructureToPtr(new NativeOverlapped { EventHandle = ev.SafeWaitHandle.DangerousGetHandle() }, ov, false);
    }

    /// <summary>Attende il completamento di un'operazione asincrona; false se interrotta o fallita.</summary>
    bool Complete(bool started, IntPtr ov, ManualResetEvent ev, int timeoutMs, out uint transferred)
    {
        transferred = 0;
        var h = _h!;
        if (!started)
        {
            if (Marshal.GetLastWin32Error() != ERROR_IO_PENDING) return false;
            if (!ev.WaitOne(timeoutMs))
            {
                CancelIoEx(h, ov);
                GetOverlappedResult(h, ov, out _, true);
                return false;
            }
        }
        return GetOverlappedResult(h, ov, out transferred, false);
    }

    static Win32Exception Err(string what)
    {
        int code = Marshal.GetLastWin32Error();
        return new Win32Exception(code, $"{what}: " + new Win32Exception(code).Message);
    }

    // ---- Win32 ----
    const uint GENERIC_READ = 0x80000000, GENERIC_WRITE = 0x40000000, OPEN_EXISTING = 3, FILE_FLAG_OVERLAPPED = 0x40000000;
    const uint PURGE_TXABORT = 0x0001, PURGE_TXCLEAR = 0x0004, PURGE_RXCLEAR = 0x0008, SETXON = 2;
    const uint SETRTS = 3, CLRRTS = 4, SETDTR = 5, CLRDTR = 6, EV_RXCHAR = 0x0001;
    const int ERROR_IO_PENDING = 997;

    [StructLayout(LayoutKind.Sequential)]
    struct DCB
    {
        public uint DCBlength, BaudRate, Flags;
        public ushort wReserved, XonLim, XoffLim;
        public byte ByteSize, Parity, StopBits;
        public sbyte XonChar, XoffChar, ErrorChar, EofChar, EvtChar;
        public ushort wReserved1;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct COMMTIMEOUTS
    {
        public uint ReadIntervalTimeout, ReadTotalTimeoutMultiplier, ReadTotalTimeoutConstant,
                    WriteTotalTimeoutMultiplier, WriteTotalTimeoutConstant;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct COMSTAT { public uint Flags, cbInQue, cbOutQue; }

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr sec, uint disp, uint flags, IntPtr tmpl);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool GetCommState(SafeFileHandle h, ref DCB d);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool SetCommState(SafeFileHandle h, ref DCB d);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool SetCommTimeouts(SafeFileHandle h, ref COMMTIMEOUTS t);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool SetCommMask(SafeFileHandle h, uint mask);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool WaitCommEvent(SafeFileHandle h, IntPtr mask, IntPtr ov);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool EscapeCommFunction(SafeFileHandle h, uint func);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool PurgeComm(SafeFileHandle h, uint flags);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool ClearCommError(SafeFileHandle h, out uint errors, out COMSTAT st);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool ReadFile(SafeFileHandle h, IntPtr buf, uint n, IntPtr read, IntPtr ov);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool WriteFile(SafeFileHandle h, IntPtr buf, uint n, IntPtr written, IntPtr ov);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool GetOverlappedResult(SafeFileHandle h, IntPtr ov, out uint transferred, bool wait);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool CancelIoEx(SafeFileHandle h, IntPtr ov);
}
