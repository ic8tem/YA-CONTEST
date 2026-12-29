// YA-CONTEST — GPL-3.0-or-later
// SDRplay RSP con l'API 3.x di SDRplay. L'API NON è inclusa nei pacchetti di YA-CONTEST: si installa dal sito
// SDRplay (https://www.sdrplay.com/api/) e qui si carica a runtime; senza, la funzione resta spenta.
// Disposizione dei campi usati come da specifica pubblica dell'API 3.15 (sdrplay_api_DeviceT, DevParamsT,
// RxChannelParamsT fino a ctrlParams.agc), la stessa di NBMODES-IC8TEM (Audio/NbmSdrPlay.cpp, GPL-3, IC8TEM).
using System.Runtime.InteropServices;
using System.Text;

namespace YaContest.Sdr;

public interface IIqSource : IDisposable
{
    double SampleRate { get; }
    double CenterHz { get; }
    bool SetCenterHz(double hz);
    /// <summary>Campioni I/Q interi (−1..1), sul thread del driver: copiare subito.</summary>
    event Action<float[], float[], int>? Samples;
}

public sealed unsafe class Sdrplay : IIqSource
{
    // offset in byte nelle strutture dell'API (64 bit; per x86 cambiano solo i puntatori)
    internal const int DevSerNo = 0, DevHwVer = 64, DevTuner = 68, DevRspDuoMode = 72, DevValid = 76, DevHandle = 88, DevSize = 96;
    internal const int FsHz = 8;                                   // DevParamsT.fsFreq.fsHz
    internal const int TunBwType = 0, TunIfType = 4, TunGrdB = 12, TunLna = 16, TunRfHz = 40;
    internal const int CtlDcEnable = 72, CtlIqEnable = 73, CtlDecEnable = 74, CtlDecFactor = 75, CtlDecWide = 76, CtlAgcEnable = 80;
    const int UpdateTunerFrf = 0x00020000, TunerA = 1, RspDuoSingle = 1;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnVoid();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnVer(float* v);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnGetDevices(byte* devs, uint* n, uint max);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnDev(byte* dev);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnParams(IntPtr h, IntPtr* p);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnInit(IntPtr h, IntPtr* cbs, IntPtr ctx);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnHandle(IntPtr h);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnUpdate(IntPtr h, int tuner, int reason, int ext);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void StreamCb(short* xi, short* xq, IntPtr p, uint n, uint reset, IntPtr ctx);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void EventCb(int id, int tuner, IntPtr p, IntPtr ctx);

    IntPtr _lib;
    FnVoid? _open, _close, _lock, _unlock; FnVer? _ver; FnGetDevices? _get; FnDev? _select, _release;
    FnParams? _params; FnInit? _init; FnHandle? _uninit; FnUpdate? _update;
    readonly StreamCb _streamCb; readonly EventCb _eventCb;
    readonly byte[] _dev = new byte[DevSize];
    IntPtr _rx;
    bool _apiOpen, _selected, _running;
    float[] _i = Array.Empty<float>(), _q = Array.Empty<float>();

    public double SampleRate { get; private set; }
    public double CenterHz { get; private set; }
    public string Serial { get; private set; } = "";
    public int HwVersion { get; private set; }
    public float ApiVersion { get; private set; }
    public event Action<float[], float[], int>? Samples;

    public Sdrplay() { _streamCb = OnStream; _eventCb = (_, _, _, _) => { }; }

    static readonly string[] LibNames = OperatingSystem.IsWindows()
        ? new[] { "sdrplay_api", @"C:\Program Files\SDRplay\API\" + (Environment.Is64BitProcess ? "x64" : "x86") + @"\sdrplay_api.dll" }
        : OperatingSystem.IsMacOS()
            ? new[] { "/usr/local/lib/libsdrplay_api.so.3", "/usr/local/lib/libsdrplay_api.so", "libsdrplay_api" }
            : new[] { "libsdrplay_api.so.3", "/usr/local/lib/libsdrplay_api.so.3", "/usr/local/lib/libsdrplay_api.so" };

    /// <summary>True se l'API SDRplay è installata su questo computer (non apre il dispositivo).</summary>
    public static bool ApiInstalled()
    {
        foreach (var n in LibNames) if (NativeLibrary.TryLoad(n, out var h)) { NativeLibrary.Free(h); return true; }
        return false;
    }

    T Fn<T>(string name) where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.TryGetExport(_lib, name, out var p) ? p : throw new EntryPointNotFoundException(name));

    /// <summary>
    /// Apre il primo RSP e avvia il flusso centrato su <paramref name="centerHz"/>, con circa <paramref name="rate"/> campioni/s
    /// (fs fra 2 e 10 MHz decimato per potenze di 2). Errori con il motivo, in italiano.
    /// </summary>
    public void Open(double centerHz, double rate = 192000, int gainReductionDb = 40, int lnaState = 2, bool agc = false)
    {
        foreach (var n in LibNames) if (NativeLibrary.TryLoad(n, out _lib)) break;
        if (_lib == IntPtr.Zero) throw new InvalidOperationException("API SDRplay non trovata: installala dal sito di SDRplay (non è inclusa in YA-CONTEST)");
        try
        {
            _open = Fn<FnVoid>("sdrplay_api_Open"); _close = Fn<FnVoid>("sdrplay_api_Close");
            _ver = Fn<FnVer>("sdrplay_api_ApiVersion"); _lock = Fn<FnVoid>("sdrplay_api_LockDeviceApi"); _unlock = Fn<FnVoid>("sdrplay_api_UnlockDeviceApi");
            _get = Fn<FnGetDevices>("sdrplay_api_GetDevices"); _select = Fn<FnDev>("sdrplay_api_SelectDevice"); _release = Fn<FnDev>("sdrplay_api_ReleaseDevice");
            _params = Fn<FnParams>("sdrplay_api_GetDeviceParams"); _init = Fn<FnInit>("sdrplay_api_Init");
            _uninit = Fn<FnHandle>("sdrplay_api_Uninit"); _update = Fn<FnUpdate>("sdrplay_api_Update");
        }
        catch (EntryPointNotFoundException e) { Close(); throw new InvalidOperationException("API SDRplay incompleta (" + e.Message + ")"); }

        if (_open() != 0) { Close(); throw new InvalidOperationException("sdrplay_api_Open: il servizio SDRplay non è avviato"); }
        _apiOpen = true;
        float v = 0; _ver!(&v); ApiVersion = v;
        if (v < 3.0f) { Close(); throw new InvalidOperationException($"API SDRplay {v} troppo vecchia (serve la 3.x)"); }
        _lock!();
        var devs = new byte[DevSize * 16];
        uint count = 0;
        fixed (byte* d = devs) _get!(d, &count, 16);
        if (count == 0) { _unlock!(); Close(); throw new InvalidOperationException("nessun RSP collegato"); }
        Array.Copy(devs, _dev, DevSize);
        HwVersion = _dev[DevHwVer];
        Serial = Encoding.ASCII.GetString(_dev, DevSerNo, 64).TrimEnd('\0');
        if (HwVersion == 3) { WriteInt(_dev, DevTuner, TunerA); WriteInt(_dev, DevRspDuoMode, RspDuoSingle); }   // RSPduo: un solo tuner
        int sel; fixed (byte* d = _dev) sel = _select!(d);
        _unlock!();
        if (sel != 0) { Close(); throw new InvalidOperationException("RSP occupato da un altro programma"); }
        _selected = true;

        IntPtr p;
        if (_params!(Handle, &p) != 0 || p == IntPtr.Zero) { Close(); throw new InvalidOperationException("sdrplay_api_GetDeviceParams non riuscita"); }
        var devParams = Marshal.ReadIntPtr(p, 0);
        _rx = Marshal.ReadIntPtr(p, IntPtr.Size);
        if (devParams == IntPtr.Zero || _rx == IntPtr.Zero) { Close(); throw new InvalidOperationException("parametri del dispositivo assenti"); }

        var (fs, decim) = Plan(rate);
        Marshal.WriteInt64(devParams, FsHz, BitConverter.DoubleToInt64Bits(fs));
        double outRate = fs / decim;
        Marshal.WriteInt32(_rx, TunBwType, outRate <= 300e3 ? 200 : outRate <= 600e3 ? 300 : outRate <= 1536e3 ? 600 : 1536);
        Marshal.WriteInt32(_rx, TunIfType, 0);
        Marshal.WriteInt64(_rx, TunRfHz, BitConverter.DoubleToInt64Bits(centerHz));
        Marshal.WriteInt32(_rx, TunGrdB, gainReductionDb);
        Marshal.WriteByte(_rx, TunLna, (byte)lnaState);
        Marshal.WriteByte(_rx, CtlDecEnable, (byte)(decim > 1 ? 1 : 0));
        Marshal.WriteByte(_rx, CtlDecFactor, (byte)decim);
        Marshal.WriteByte(_rx, CtlDecWide, 0);
        Marshal.WriteInt32(_rx, CtlAgcEnable, agc ? 3 : 0);
        Marshal.WriteByte(_rx, CtlDcEnable, 1);
        Marshal.WriteByte(_rx, CtlIqEnable, 1);
        SampleRate = outRate; CenterHz = centerHz;

        var cbs = stackalloc IntPtr[3];
        cbs[0] = Marshal.GetFunctionPointerForDelegate(_streamCb);
        cbs[1] = IntPtr.Zero;
        cbs[2] = Marshal.GetFunctionPointerForDelegate(_eventCb);
        if (_init!(Handle, cbs, IntPtr.Zero) != 0) { Close(); throw new InvalidOperationException("sdrplay_api_Init: il flusso non è partito"); }
        _running = true;
    }

    /// <summary>Frequenza di campionamento fs (2–10 MHz) e decimazione (potenza di 2, al più 32) per avere circa <paramref name="want"/>.</summary>
    internal static (double Fs, int Decim) Plan(double want)
    {
        want = Math.Max(62500, want);
        int decim = 1;
        while (decim < 32 && want * decim * 2 <= 10.0e6 && want * decim < 2.0e6) decim *= 2;
        var fs = Math.Max(2.0e6, want * decim);
        return (fs, decim);
    }

    IntPtr Handle => IntPtr.Size == 8 ? (IntPtr)BitConverter.ToInt64(_dev, DevHandle) : (IntPtr)BitConverter.ToInt32(_dev, DevHandle);

    static void WriteInt(byte[] b, int off, int v) => BitConverter.TryWriteBytes(b.AsSpan(off), v);

    void OnStream(short* xi, short* xq, IntPtr p, uint n, uint reset, IntPtr ctx)
    {
        int k = (int)n;
        if (_i.Length < k) { _i = new float[k]; _q = new float[k]; }
        for (int j = 0; j < k; j++) { _i[j] = xi[j] / 32768f; _q[j] = xq[j] / 32768f; }
        try { Samples?.Invoke(_i, _q, k); } catch { }
    }

    public bool SetCenterHz(double hz)
    {
        if (!_running || _rx == IntPtr.Zero) return false;
        Marshal.WriteInt64(_rx, TunRfHz, BitConverter.DoubleToInt64Bits(hz));
        if (_update!(Handle, TunerA, UpdateTunerFrf, 0) != 0) return false;
        CenterHz = hz;
        return true;
    }

    public void Close()
    {
        try { if (_running) _uninit!(Handle); } catch { }
        _running = false;
        try { if (_selected) { _lock!(); fixed (byte* d = _dev) _release!(d); _unlock!(); } } catch { }
        _selected = false;
        try { if (_apiOpen) _close!(); } catch { }
        _apiOpen = false;
        if (_lib != IntPtr.Zero) { NativeLibrary.Free(_lib); _lib = IntPtr.Zero; }
    }

    public void Dispose() => Close();
}
