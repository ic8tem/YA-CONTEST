// YA-CONTEST — GPL-3.0-or-later
// FT4222H di FTDI (USB → SPI), il chip dentro l'FT-710 da cui esce lo spettro. Le librerie D2XX e LibFT4222 sono
// proprietarie e NON sono incluse nei pacchetti di YA-CONTEST: le scarica l'utente dal sito FTDI. Qui si caricano a
// runtime, se ci sono. Sequenza di apertura e parametri da wfview (GPL-3).
using System.Runtime.InteropServices;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Yaesu;

public sealed unsafe class Ft4222Transport : IPortTransport
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnOpenEx(byte* arg, uint flags, IntPtr* h);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnHandle(IntPtr h);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnTimeouts(IntPtr h, uint read, uint write);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnLatency(IntPtr h, byte ms);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnClock(IntPtr h, int clk);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnInit(IntPtr h, int lines, int div, int cpol, int cpha, byte ss);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnRead(IntPtr h, byte* buf, ushort n, ushort* got, int end);

    sealed record Lib(FnOpenEx Open, FnHandle Close, FnTimeouts Timeouts, FnLatency Latency, FnClock Clock, FnInit Init, FnRead Read, FnHandle Un);

    const int OpenByDescription = 2, SpiSingle = 1, ClkDiv64 = 6, ClkIdleHigh = 1, ClkLeading = 0, SysClk24 = 1;
    readonly string? _path; Lib? _l; IntPtr _h;

    public Ft4222Transport(string? path) { _path = path; }

    static string[] Ft4222Names => OperatingSystem.IsWindows()
        ? (Environment.Is64BitProcess ? new[] { "LibFT4222-64.dll", "LibFT4222.dll" } : new[] { "LibFT4222.dll" })
        : OperatingSystem.IsMacOS() ? new[] { "libft4222.dylib" } : new[] { "libft4222.so" };
    static string[] D2xxNames => OperatingSystem.IsWindows() ? new[] { "ftd2xx.dll", "ftd2xx64.dll" } : OperatingSystem.IsMacOS() ? new[] { "libftd2xx.dylib" } : new[] { "libftd2xx.so" };

    static IntPtr Load(string? path, string[] names)
    {
        if (!string.IsNullOrWhiteSpace(path))
        {
            var dir = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) foreach (var n in names) if (NativeLibrary.TryLoad(Path.Combine(dir, n), out var h)) return h;
        }
        foreach (var n in names)
        {
            if (NativeLibrary.TryLoad(n, out var h)) return h;
            if (NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, n), out h)) return h;
            if (!OperatingSystem.IsWindows() && NativeLibrary.TryLoad("/usr/local/lib/" + n, out h)) return h;
        }
        return IntPtr.Zero;
    }

    /// <summary>True se le librerie FTDI si trovano (non apre la radio).</summary>
    public static bool Installed(string? path) { try { return TryLoad(path) != null; } catch { return false; } }

    static Lib? TryLoad(string? path)
    {
        // prima D2XX: LibFT4222 su Windows ne ha bisogno e la trova già caricata; su Linux sta dentro libft4222
        IntPtr d2 = Load(path, D2xxNames), ft = Load(path, Ft4222Names);
        if (ft == IntPtr.Zero) return null;
        T? Fn<T>(string f) where T : Delegate
        {
            foreach (var lib in new[] { d2, ft }) if (lib != IntPtr.Zero && NativeLibrary.TryGetExport(lib, f, out var p)) return Marshal.GetDelegateForFunctionPointer<T>(p);
            return null;
        }
        return Fn<FnOpenEx>("FT_OpenEx") is { } o && Fn<FnHandle>("FT_Close") is { } c && Fn<FnTimeouts>("FT_SetTimeouts") is { } t && Fn<FnLatency>("FT_SetLatencyTimer") is { } la &&
               Fn<FnClock>("FT4222_SetClock") is { } k && Fn<FnInit>("FT4222_SPIMaster_Init") is { } i && Fn<FnRead>("FT4222_SPIMaster_SingleRead") is { } r && Fn<FnHandle>("FT4222_UnInitialize") is { } u
            ? new Lib(o, c, t, la, k, i, r, u) : null;
    }

    public string Name => "FT4222";
    public bool IsOpen => _h != IntPtr.Zero;
    public bool HasControlLines => false;
    public bool Dtr { get; set; }
    public bool Rts { get; set; }

    public void Open()
    {
        _l ??= TryLoad(_path) ?? throw new IOException("librerie FTDI (D2XX e LibFT4222) non trovate: si scaricano dal sito FTDI, non sono incluse in YA-CONTEST");
        IntPtr h; int rc;
        fixed (byte* d = "FT4222 A\0"u8.ToArray()) rc = _l.Open(d, OpenByDescription, &h);
        if (rc != 0) throw new IOException($"la radio non mostra la presa dello spettro (FT4222, errore {rc}), oppure la usa un altro programma");
        _h = h;
        if ((rc = _l.Timeouts(h, 100, 100)) != 0 || (rc = _l.Latency(h, 2)) != 0 ||
            (rc = _l.Init(h, SpiSingle, ClkDiv64, ClkIdleHigh, ClkLeading, 1)) != 0 || (rc = _l.Clock(h, SysClk24)) != 0)
        { Close(); throw new IOException($"FT4222: avvio non riuscito (errore {rc})"); }
    }

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        if (_l == null || _h == IntPtr.Zero) throw new IOException("FT4222 chiuso");
        ushort got = 0; int rc;
        fixed (byte* b = buffer) rc = _l.Read(_h, b + offset, (ushort)Math.Min(count, 65535), &got, 0);
        if (rc != 0) throw new IOException($"FT4222: lettura non riuscita (errore {rc})");
        if (got == 0) Thread.Sleep(5);
        return got;
    }

    public void Write(byte[] buffer, int offset, int count) { }   // alla radio non si manda niente

    public void Close()
    {
        var h = _h; _h = IntPtr.Zero;
        if (h == IntPtr.Zero || _l == null) return;
        _l.Un(h); _l.Close(h);
    }

    public void Dispose() => Close();
}
