// YA-CONTEST — GPL-3.0-or-later
// Accesso alla libreria D3XX di FTDI (FT60x "SuperSpeed-FIFO Bridge", la porta USB 3 dell'IC-7610). La libreria è
// proprietaria e NON è inclusa nei pacchetti di YA-CONTEST: si installa il driver D3XX di FTDI
// (https://ftdichip.com/drivers/d3xx-drivers/) e qui si carica a runtime, come l'API SDRplay; senza, la funzione resta spenta.
// Le chiamate passano per ID3xx / IFtDevice, così i test e le prove senza radio usano un simulatore (Ic7610Simulator).
//
// Firme (ftd3xx.h di FTDI; su Windows WINAPI = __stdcall, su Linux/macOS cdecl → CallingConvention.Winapi):
//   FT_STATUS FT_CreateDeviceInfoList(LPDWORD lpdwNumDevs)
//   FT_STATUS FT_GetDeviceInfoList(FT_DEVICE_LIST_INFO_NODE* ptDest, LPDWORD lpdwNumDevs)
//   FT_STATUS FT_Create(PVOID pvArg, DWORD dwFlags, FT_HANDLE* pftHandle)          (FT_OPEN_BY_INDEX = 0x10)
//   FT_STATUS FT_Close(FT_HANDLE)
//   FT_STATUS FT_WritePipe/FT_ReadPipe(FT_HANDLE, UCHAR pipe, PUCHAR buf, ULONG len, PULONG done, <ultimo>)
//       ultimo = LPOVERLAPPED su Windows (NULL = chiamata bloccante con il timeout di FT_SetPipeTimeout),
//                DWORD dwTimeoutInMs su Linux/macOS
//   FT_STATUS FT_AbortPipe(FT_HANDLE, UCHAR pipe)
//   FT_STATUS FT_SetPipeTimeout(FT_HANDLE, UCHAR pipe, DWORD ms)                    (facoltativa)
// Incertezze, da verificare alla prima prova reale: su Linux/macOS ULONG può essere a 32 o a 64 bit secondo la
// versione di WinTypes.h di FTDI. Per non dipenderne: i parametri interi in ingresso si passano come nuint (allargati
// con zeri, giusti in entrambi i casi), i contatori in uscita puntano a 8 byte azzerati (si legge la parte bassa) e la
// disposizione di FT_DEVICE_LIST_INFO_NODE si riconosce dai dati (ParseNodes prova le due disposizioni).
using System.Runtime.InteropServices;
using System.Text;

namespace YaContest.Sdr;

/// <summary>Codici FT_STATUS di D3XX usati qui.</summary>
public static class FtStatus
{
    public const int Ok = 0, InvalidHandle = 1, DeviceNotFound = 2, DeviceNotOpened = 3, IoError = 4, InsufficientResources = 5,
        InvalidParameter = 6, NotSupported = 17, Timeout = 19, OperationAborted = 20, Busy = 27, DeviceNotConnected = 30, OtherError = 32;

    public static string Text(int s) => s switch
    {
        Ok => "OK", InvalidHandle => "handle non valido", DeviceNotFound => "dispositivo non trovato", DeviceNotOpened => "dispositivo non aperto",
        IoError => "errore di I/O USB", InsufficientResources => "risorse insufficienti", InvalidParameter => "parametro non valido",
        NotSupported => "non supportato", Timeout => "tempo scaduto", OperationAborted => "operazione interrotta", Busy => "occupato",
        DeviceNotConnected => "dispositivo scollegato", OtherError => "altro errore",
        _ => "codice " + s,
    };
}

/// <summary>Un dispositivo D3XX dell'elenco (FT_DEVICE_LIST_INFO_NODE).</summary>
public sealed record FtDeviceInfo(int Index, uint Flags, uint Type, uint Id, string Serial, string Description)
{
    public const uint FlagOpened = 1, FlagHiSpeed = 2, FlagSuperSpeed = 4;
    public bool Opened => (Flags & FlagOpened) != 0;
}

/// <summary>Un dispositivo D3XX aperto: tubi (pipe) in scrittura e lettura.</summary>
public interface IFtDevice : IDisposable
{
    int WritePipe(byte pipe, byte[] buf, int len, out int written, int timeoutMs);
    int ReadPipe(byte pipe, byte[] buf, int len, out int got, int timeoutMs);
    int AbortPipe(byte pipe);
    int SetPipeTimeout(byte pipe, int ms);
}

/// <summary>La libreria D3XX (vera o simulata).</summary>
public interface ID3xx
{
    int ListDevices(out List<FtDeviceInfo> devices);
    int Open(FtDeviceInfo device, out IFtDevice? handle);
    /// <summary>Nome da mostrare (percorso della libreria caricata, "simulatore"…).</summary>
    string Name { get; }
}

/// <summary>D3XX vera: FTD3XX.dll / libftd3xx caricata a runtime.</summary>
public sealed unsafe class D3xxNative : ID3xx
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnCount(ulong* n);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnList(byte* nodes, ulong* n);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnCreate(IntPtr arg, nuint flags, IntPtr* handle);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnHandle(IntPtr h);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnPipe(IntPtr h, byte pipe, byte* buf, nuint len, ulong* done, nuint last);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnAbort(IntPtr h, byte pipe);
    [UnmanagedFunctionPointer(CallingConvention.Winapi)] delegate int FnTimeout(IntPtr h, byte pipe, nuint ms);

    const uint OpenBySerial = 0x01, OpenByDescription = 0x02, OpenByIndex = 0x10;
    readonly IntPtr _lib;
    readonly FnCount _count; readonly FnList _list; readonly FnCreate _create; readonly FnHandle _close;
    readonly FnPipe _write, _read; readonly FnAbort _abort; readonly FnTimeout? _timeout;
    public string Name { get; }

    /// <summary>Nomi e percorsi in cui si cerca la libreria se non è indicato un percorso.</summary>
    public static string[] DefaultNames => OperatingSystem.IsWindows()
        ? new[] { "FTD3XX.dll", "FTD3XX", Path.Combine(Environment.SystemDirectory, "FTD3XX.dll") }
        : OperatingSystem.IsMacOS()
            ? new[] { "libftd3xx.dylib", "/usr/local/lib/libftd3xx.dylib", "/opt/homebrew/lib/libftd3xx.dylib", "libftd3xx" }
            : new[] { "libftd3xx.so", "/usr/lib/libftd3xx.so", "/usr/local/lib/libftd3xx.so", "/usr/lib/x86_64-linux-gnu/libftd3xx.so", "libftd3xx" };

    static IEnumerable<string> Candidates(string? path)
    {
        if (!string.IsNullOrWhiteSpace(path))
        {
            path = path.Trim();
            // una cartella: si cerca dentro il nome giusto per il sistema
            if (Directory.Exists(path)) foreach (var n in new[] { "FTD3XX.dll", "libftd3xx.so", "libftd3xx.dylib" }) yield return Path.Combine(path, n);
            else yield return path;
        }
        foreach (var n in DefaultNames) yield return n;
    }

    /// <summary>True se la libreria D3XX si trova (non apre la radio).</summary>
    public static bool Installed(string? path = null)
    {
        foreach (var n in Candidates(path)) if (NativeLibrary.TryLoad(n, out var h)) { NativeLibrary.Free(h); return true; }
        return false;
    }

    /// <summary>Carica la libreria; null se non c'è o è incompleta (<paramref name="error"/> dice perché, in italiano).</summary>
    public static D3xxNative? TryLoad(string? path, out string error)
    {
        error = "";
        foreach (var n in Candidates(path))
        {
            if (!NativeLibrary.TryLoad(n, out var h)) continue;
            try { return new D3xxNative(h, n); }
            catch (EntryPointNotFoundException e) { NativeLibrary.Free(h); error = $"libreria D3XX {n} incompleta ({e.Message}): serve una versione più recente del driver D3XX di FTDI"; return null; }
        }
        error = "libreria D3XX di FTDI non trovata (" + (OperatingSystem.IsWindows() ? "FTD3XX.dll" : OperatingSystem.IsMacOS() ? "libftd3xx.dylib" : "libftd3xx.so") +
                "): installa il driver D3XX dal sito FTDI (non è incluso in YA-CONTEST) oppure indica il percorso nelle impostazioni del panadapter";
        return null;
    }

    D3xxNative(IntPtr lib, string name)
    {
        _lib = lib; Name = name;
        T Fn<T>(string f) where T : Delegate =>
            Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.TryGetExport(_lib, f, out var p) ? p : throw new EntryPointNotFoundException(f));
        _count = Fn<FnCount>("FT_CreateDeviceInfoList"); _list = Fn<FnList>("FT_GetDeviceInfoList");
        _create = Fn<FnCreate>("FT_Create"); _close = Fn<FnHandle>("FT_Close");
        _write = Fn<FnPipe>("FT_WritePipe"); _read = Fn<FnPipe>("FT_ReadPipe"); _abort = Fn<FnAbort>("FT_AbortPipe");
        _timeout = NativeLibrary.TryGetExport(_lib, "FT_SetPipeTimeout", out var t) ? Marshal.GetDelegateForFunctionPointer<FnTimeout>(t) : null;
    }

    public int ListDevices(out List<FtDeviceInfo> devices)
    {
        devices = new();
        ulong n = 0;
        int rc = _count(&n);
        if (rc != FtStatus.Ok) return rc;
        int count = (int)Math.Min(n & 0xFFFFFFFF, 32);
        if (count == 0) return FtStatus.Ok;
        var buf = new byte[count * 128 + 128];   // abbondante: qualunque disposizione ci sta
        ulong m = (ulong)count;
        fixed (byte* b = buf) rc = _list(b, &m);
        if (rc != FtStatus.Ok) return rc;
        devices = ParseNodes(buf, (int)Math.Min(m & 0xFFFFFFFF, (ulong)count), IntPtr.Size, allowWide: !OperatingSystem.IsWindows());
        return FtStatus.Ok;
    }

    /// <summary>
    /// Legge l'array di FT_DEVICE_LIST_INFO_NODE: { ULONG Flags, Type, ID; DWORD LocId; char SerialNumber[16];
    /// char Description[32]; FT_HANDLE ftHandle; }. Con ULONG a 32 bit (Windows, e Linux se WinTypes.h lo definisce
    /// così) i nomi stanno a 16 e 32; con ULONG a 64 bit a 28 e 44. Vince la disposizione che dà testi leggibili.
    /// </summary>
    internal static List<FtDeviceInfo> ParseNodes(byte[] buf, int count, int ptrSize, bool allowWide = true)
    {
        List<FtDeviceInfo> Parse(int ul)
        {
            int locOff = 3 * ul, serOff = locOff + 4, descOff = serOff + 16, end = descOff + 32;
            int size = (end + ptrSize - 1) / ptrSize * ptrSize + ptrSize;
            var res = new List<FtDeviceInfo>();
            for (int i = 0; i < count; i++)
            {
                int b = i * size;
                if (b + size > buf.Length) break;
                uint U(int off) => BitConverter.ToUInt32(buf, b + off);   // little-endian: la parte bassa
                res.Add(new FtDeviceInfo(i, U(0), U(ul), U(2 * ul), Str(buf, b + serOff, 16), Str(buf, b + descOff, 32)));
            }
            return res;
        }
        var a = Parse(4);
        if (!allowWide || ptrSize == 4) return a;   // su Windows ULONG è sempre a 32 bit
        var c = Parse(8);
        return Score(c) > Score(a) ? c : a;
    }

    /// <summary>Quanto è plausibile una lettura: descrizione leggibile e lunga, ID = VID:PID entrambi non nulli.</summary>
    static int Score(List<FtDeviceInfo> l) => l.Sum(d =>
        (d.Description.Length > 0 && d.Description.All(ch => ch >= 0x20 && ch < 0x7F) && d.Serial.All(ch => ch >= 0x20 && ch < 0x7F) ? 1 : 0) +
        (d.Description.Length >= 8 ? 1 : 0) + ((d.Id >> 16) != 0 && (d.Id & 0xFFFF) != 0 ? 1 : 0));

    static string Str(byte[] b, int off, int len)
    {
        int n = 0; while (n < len && b[off + n] != 0) n++;
        return Encoding.ASCII.GetString(b, off, n);
    }

    public int Open(FtDeviceInfo device, out IFtDevice? handle)
    {
        handle = null;
        IntPtr h = IntPtr.Zero;
        int rc = _create((IntPtr)device.Index, OpenByIndex, &h);
        // di riserva (valori dei flag da verificare con la libreria vera): per numero di serie, poi per descrizione
        foreach (var (flag, text) in new[] { (OpenBySerial, device.Serial), (OpenByDescription, device.Description) })
        {
            if (rc == FtStatus.Ok && h != IntPtr.Zero) break;
            if (text.Length == 0) continue;
            var s = Marshal.StringToHGlobalAnsi(text);
            try { h = IntPtr.Zero; int rc2 = _create(s, flag, &h); if (rc2 == FtStatus.Ok) rc = rc2; }
            finally { Marshal.FreeHGlobal(s); }
        }
        if (rc != FtStatus.Ok || h == IntPtr.Zero) return rc != FtStatus.Ok ? rc : FtStatus.DeviceNotOpened;
        handle = new Dev(this, h);
        return FtStatus.Ok;
    }

    sealed class Dev : IFtDevice
    {
        readonly D3xxNative _l; IntPtr _h;
        public Dev(D3xxNative l, IntPtr h) { _l = l; _h = h; }

        // Windows: ultimo argomento = OVERLAPPED* NULL (bloccante, vale il timeout del tubo); altrove = timeout in ms
        static nuint Last(int timeoutMs) => OperatingSystem.IsWindows() ? 0 : (nuint)Math.Max(0, timeoutMs);

        public int WritePipe(byte pipe, byte[] buf, int len, out int written, int timeoutMs)
        {
            ulong done = 0; int rc;
            fixed (byte* b = buf) rc = _l._write(_h, pipe, b, (nuint)len, &done, Last(timeoutMs));
            written = (int)(done & 0xFFFFFFFF);
            return rc;
        }

        public int ReadPipe(byte pipe, byte[] buf, int len, out int got, int timeoutMs)
        {
            ulong done = 0; int rc;
            fixed (byte* b = buf) rc = _l._read(_h, pipe, b, (nuint)Math.Min(len, buf.Length), &done, Last(timeoutMs));
            got = (int)Math.Min(done & 0xFFFFFFFF, (ulong)buf.Length);
            return rc;
        }

        public int AbortPipe(byte pipe) => _h == IntPtr.Zero ? FtStatus.InvalidHandle : _l._abort(_h, pipe);
        public int SetPipeTimeout(byte pipe, int ms) => _l._timeout == null || _h == IntPtr.Zero ? FtStatus.NotSupported : _l._timeout(_h, pipe, (nuint)ms);

        public void Dispose()
        {
            var h = _h; _h = IntPtr.Zero;
            if (h != IntPtr.Zero) try { _l._close(h); } catch { }
        }
    }
}
