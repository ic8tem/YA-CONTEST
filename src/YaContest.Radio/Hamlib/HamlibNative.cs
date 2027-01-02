// YA-CONTEST — GPL-3.0-or-later
// Accesso alla libreria Hamlib (C, LGPL-2.1) via P/Invoke dinamico (NativeLibrary): radio (rig_*) e rotori (rot_*).
// Caricamento e parte rotori adattati da YA-ROT, src/Rotors/HamlibLib.cs (GPL-3, di IC8TEM).
//
// Librerie cercate:
//   Windows: libhamlib-4.dll (o libhamlib-5.dll), stessa architettura del programma (x86 con la versione a 32 bit,
//            x64 con quella a 64 bit), nella cartella del programma, in quella scelta o in C:\Program Files\hamlib-*\bin
//   Linux:   libhamlib.so.4 / .so.5 (pacchetto libhamlib4, su Ubuntu 24.04 libhamlib4t64)
//   macOS:   libhamlib.4.dylib (Homebrew: /opt/homebrew/lib o /usr/local/lib)
//
// ABI C (include/hamlib/rig.h, Hamlib 4.x e 5): freq_t = double, rmode_t = uint64_t, setting_t = uint64_t,
// pbwidth_t = shortfreq_t = long (32 bit su Windows, 64 bit su Linux/macOS a 64 bit: CLong), token = long (CLong),
// vfo_t = unsigned int, rig_model_t = uint32_t, rot_model_t = int, ptt_t/split_t = enum (int), azimuth_t = float.
// rig_set_freq, rig_get_freq e rig_set_vfo, se la libreria è compilata con BUILTINFUNC=1, hanno un argomento in più
// (const char *func): lo passiamo sempre; con la convenzione cdecl un argomento in più è innocuo per le librerie
// compilate senza.
using System.Runtime.InteropServices;

namespace YaContest.Radio.Hamlib;

public static class HamlibNative
{
    // ---------------------------------------------------------------- costanti (rig.h)
    public const uint RIG_VFO_NONE = 0, RIG_VFO_A = 1u << 0, RIG_VFO_B = 1u << 1, RIG_VFO_MAIN = 1u << 26, RIG_VFO_SUB = 1u << 25,
        RIG_VFO_CURR = 1u << 29, RIG_VFO_TX = RIG_VFO_CURR | (1u << 30);
    public const ulong RIG_MODE_NONE = 0, RIG_MODE_AM = 1ul << 0, RIG_MODE_CW = 1ul << 1, RIG_MODE_USB = 1ul << 2, RIG_MODE_LSB = 1ul << 3,
        RIG_MODE_RTTY = 1ul << 4, RIG_MODE_FM = 1ul << 5, RIG_MODE_WFM = 1ul << 6, RIG_MODE_CWR = 1ul << 7, RIG_MODE_RTTYR = 1ul << 8,
        RIG_MODE_AMS = 1ul << 9, RIG_MODE_PKTLSB = 1ul << 10, RIG_MODE_PKTUSB = 1ul << 11, RIG_MODE_PKTFM = 1ul << 12;
    public const ulong RIG_FUNC_RIT = 1ul << 24, RIG_FUNC_XIT = 1ul << 31;
    public const int RIG_PTT_OFF = 0, RIG_PTT_ON = 1, RIG_SPLIT_OFF = 0, RIG_SPLIT_ON = 1;
    public const int RIG_PASSBAND_NORMAL = 0, RIG_PASSBAND_NOCHANGE = -1;
    /// <summary>vfo_op_t: scambio dei due VFO (o ricevitori).</summary>
    public const uint RIG_OP_XCHG = 1u << 1;
    public const int RIG_OK = 0;

    static readonly object Sync = new();
    static IntPtr _lib;
    static bool _loaded5;
    static readonly IntPtr FuncName = Marshal.StringToHGlobalAnsi("YaContest");

    public static string LoadedFrom { get; private set; } = "";
    public static string Error { get; private set; } = "";
    public static bool IsLoaded => _lib != IntPtr.Zero;
    /// <summary>Hamlib 5 (in sviluppo) solo se scelta nelle impostazioni; di serie Hamlib 4.</summary>
    public static bool Use5 { get; set; }
    /// <summary>Cartella scelta dall'utente dove cercare la libreria (vuota = solo le posizioni di serie).</summary>
    public static string Folder { get; set; } = "";

    // ---------------------------------------------------------------- firme
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr InitFn(int model);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate CLong TokenLookupFn(IntPtr h, [MarshalAs(UnmanagedType.LPStr)] string name);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetConfFn(IntPtr h, CLong token, [MarshalAs(UnmanagedType.LPStr)] string val);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int HandleFn(IntPtr h);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int VoidFn();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void SetDebugFn(int level);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] public delegate int ListCb(IntPtr caps, IntPtr data);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int ListForeachFn(ListCb cb, IntPtr data);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr ErrStrFn(int code);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr CapsCptrFn(uint model, int which);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetFreqFn(IntPtr rig, uint vfo, double freq, IntPtr func);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetFreqFn(IntPtr rig, uint vfo, out double freq, IntPtr func);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetModeFn(IntPtr rig, uint vfo, ulong mode, CLong width);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetModeFn(IntPtr rig, uint vfo, out ulong mode, out CLong width);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetVfoFn(IntPtr rig, uint vfo, IntPtr func);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetVfoFn(IntPtr rig, out uint vfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetPttFn(IntPtr rig, uint vfo, int ptt);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetPttFn(IntPtr rig, uint vfo, out int ptt);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetSplitFreqFn(IntPtr rig, uint vfo, double txFreq);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetSplitFreqFn(IntPtr rig, uint vfo, out double txFreq);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetSplitVfoFn(IntPtr rig, uint rxVfo, int split, uint txVfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetSplitVfoFn(IntPtr rig, uint rxVfo, out int split, out uint txVfo);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetRitFn(IntPtr rig, uint vfo, CLong rit);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetRitFn(IntPtr rig, uint vfo, out CLong rit);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetFuncFn(IntPtr rig, uint vfo, ulong func, int status);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetFuncFn(IntPtr rig, uint vfo, ulong func, out int status);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate ulong ParseFuncFn([MarshalAs(UnmanagedType.LPStr)] string name);
    // rig_get_level(RIG*, vfo_t, setting_t (uint64), value_t*): value_t è un'unione (int/float/puntatori), 16 byte bastano
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int GetLevelFn(IntPtr rig, uint vfo, ulong level, IntPtr val);
    /// <summary>value_t di Hamlib per valore: unione di int, float, puntatore e {int, puntatore} = due parole.</summary>
    [StructLayout(LayoutKind.Sequential)] struct ValueT { public IntPtr A, B; }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SetLevelFn(IntPtr rig, uint vfo, ulong level, ValueT val);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int SendMorseFn(IntPtr rig, uint vfo, [MarshalAs(UnmanagedType.LPStr)] string msg);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int VfoFn(IntPtr rig, uint vfo);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int CacheFn(IntPtr rig, int selection, int ms);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int VfoOpFn(IntPtr rig, uint vfo, uint op);

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int RotGetPosFn(IntPtr rot, out float az, out float el);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int RotSetPosFn(IntPtr rot, float az, float el);

    static InitFn? _rigInit, _rotInit;
    static TokenLookupFn? _rigTok, _rotTok;
    static SetConfFn? _rigConf, _rotConf;
    static HandleFn? _rigOpen, _rigClose, _rigCleanup, _rotOpen, _rotClose, _rotCleanup, _rotStop;
    static VoidFn? _rigLoadAll, _rotLoadAll;
    static ListForeachFn? _rigList, _rotList;
    static ErrStrFn? _err, _err2;
    static SetDebugFn? _setDebug;
    static CapsCptrFn? _capsCptr;
    static SetFreqFn? _setFreq; static GetFreqFn? _getFreq; static SetModeFn? _setMode; static GetModeFn? _getMode;
    static SetVfoFn? _setVfo; static GetVfoFn? _getVfo; static SetPttFn? _setPtt; static GetPttFn? _getPtt;
    static GetLevelFn? _getLevel; static SetLevelFn? _setLevel;
    /// <summary>RIG_LEVEL_KEYSPD (bit 14): velocità del keyer in WPM, valore intero.</summary>
    public const ulong RIG_LEVEL_KEYSPD = 1UL << 14;
    /// <summary>RIG_LEVEL_CWPITCH (bit 11 di setting_t): nota del CW in Hz, valore intero.</summary>
    public const ulong RIG_LEVEL_CWPITCH = 1UL << 11;
    static SetSplitFreqFn? _setSplitFreq; static GetSplitFreqFn? _getSplitFreq; static SetSplitVfoFn? _setSplitVfo; static GetSplitVfoFn? _getSplitVfo;
    static SetRitFn? _setRit; static GetRitFn? _getRit; static SetFuncFn? _setFunc; static GetFuncFn? _getFunc; static ParseFuncFn? _parseFunc; static SendMorseFn? _sendMorse; static VfoFn? _stopMorse;
    static VfoOpFn? _vfoOp; static CacheFn? _cache;
    static RotGetPosFn? _rotGet; static RotSetPosFn? _rotSet;

    /// <summary>Versione della libreria caricata (es. "Hamlib 4.5.5 ..."), vuota se non disponibile.</summary>
    public static string Version { get; private set; } = "";
    public static bool CanSendMorse => _sendMorse != null;
    public static bool CanSkipCache => _cache != null;

    /// <summary>La libreria caricata sa scegliere MAIN e SUB sull'IC-9700. Fino alla 4.5 (Ubuntu 24.04, Debian 12) «MAIN» diventa «VFO A».</summary>
    public static bool SelectsMainSub => MainSubSince46(Version);
    public static bool MainSubSince46(string version)
    {
        var m = System.Text.RegularExpressions.Regex.Match(version, @"(\d+)\.(\d+)");
        return !m.Success || (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)).CompareTo((4, 6)) >= 0;
    }

    /// <summary>Nomi dei file da provare, in ordine.</summary>
    public static IEnumerable<string> Candidates(string? folder = null)
    {
        folder ??= Folder;
        string[] names = OperatingSystem.IsWindows() ? (Use5 ? new[] { "libhamlib-5.dll" } : new[] { "libhamlib-4.dll" })
            : OperatingSystem.IsMacOS() ? (Use5 ? new[] { "libhamlib.5.dylib" } : new[] { "libhamlib.4.dylib", "libhamlib.dylib" })
            : (Use5 ? new[] { "libhamlib.so.5" } : new[] { "libhamlib.so.4", "libhamlib.so" });
        var dirs = new List<string>();
        if (!string.IsNullOrWhiteSpace(folder)) dirs.Add(folder.Trim());
        dirs.Add(AppContext.BaseDirectory);
        dirs.Add(Path.Combine(AppContext.BaseDirectory, "hamlib"));
        if (OperatingSystem.IsWindows())
        {
            foreach (var pf in new[] { Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) })
                try { if (!string.IsNullOrEmpty(pf) && Directory.Exists(pf)) dirs.AddRange(Directory.GetDirectories(pf, "hamlib*").OrderByDescending(d => d).Select(d => Path.Combine(d, "bin"))); } catch { }
        }
        else if (OperatingSystem.IsMacOS()) dirs.AddRange(new[] { "/opt/homebrew/lib", "/usr/local/lib", "/opt/local/lib" });
        else dirs.AddRange(new[] { "/usr/local/lib", "/usr/lib/x86_64-linux-gnu", "/usr/lib/aarch64-linux-gnu", "/usr/lib" });
        foreach (var d in dirs.Distinct()) foreach (var n in names) yield return Path.Combine(d, n);
        foreach (var n in names) yield return n;   // percorsi di sistema (ld.so, PATH)
    }

    /// <summary>Carica la libreria (una volta). false con <see cref="Error"/> in italiano se non c'è.</summary>
    public static bool Load(string? folder = null)
    {
        lock (Sync)
        {
            if (_lib != IntPtr.Zero && _loaded5 != Use5) { try { NativeLibrary.Free(_lib); } catch { } _lib = IntPtr.Zero; }
            if (_lib != IntPtr.Zero) return true;
            _loaded5 = Use5;
            foreach (var c in Candidates(folder))
            {
                if (Path.IsPathRooted(c) && !File.Exists(c)) continue;
                if (NativeLibrary.TryLoad(c, out _lib)) { LoadedFrom = c; break; }
            }
            if (_lib == IntPtr.Zero)
            {
                Error = "libreria Hamlib non trovata" + (Use5 ? " (Hamlib 5" : " (Hamlib 4") + (Environment.Is64BitProcess ? ", 64 bit)" : ", 32 bit)") + ": "
                    + (OperatingSystem.IsWindows() ? $"metti {(Use5 ? "libhamlib-5.dll" : "libhamlib-4.dll")} (con le DLL che l'accompagnano), della stessa architettura di YA-CONTEST, nella cartella del programma o indica la cartella"
                       : OperatingSystem.IsMacOS() ? "installa Hamlib con Homebrew (brew install hamlib)"
                       : "installa il pacchetto libhamlib4 (su Ubuntu 24.04 libhamlib4t64) o libhamlib-utils");
                return false;
            }
            try { Bind(); }
            catch (Exception ex)
            {
                Error = "Hamlib: funzione mancante nella libreria (" + ex.Message + ")";
                try { NativeLibrary.Free(_lib); } catch { }
                _lib = IntPtr.Zero;
                return false;
            }
            Error = "";
            return true;
        }
    }

    static T F<T>(string n) where T : Delegate => Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(_lib, n));
    static T? Opt<T>(string n) where T : Delegate => NativeLibrary.TryGetExport(_lib, n, out var p) ? Marshal.GetDelegateForFunctionPointer<T>(p) : null;

    static void Bind()
    {
        _err = F<ErrStrFn>("rigerror"); _err2 = Opt<ErrStrFn>("rigerror2");
        _setDebug = Opt<SetDebugFn>("rig_set_debug");
        _rigInit = F<InitFn>("rig_init"); _rigTok = F<TokenLookupFn>("rig_token_lookup"); _rigConf = F<SetConfFn>("rig_set_conf");
        _rigOpen = F<HandleFn>("rig_open"); _rigClose = F<HandleFn>("rig_close"); _rigCleanup = F<HandleFn>("rig_cleanup");
        _rigLoadAll = F<VoidFn>("rig_load_all_backends"); _rigList = F<ListForeachFn>("rig_list_foreach");
        _capsCptr = Opt<CapsCptrFn>("rig_get_caps_cptr");
        _setFreq = F<SetFreqFn>("rig_set_freq"); _getFreq = F<GetFreqFn>("rig_get_freq");
        _setMode = F<SetModeFn>("rig_set_mode"); _getMode = F<GetModeFn>("rig_get_mode");
        _setVfo = F<SetVfoFn>("rig_set_vfo"); _getVfo = F<GetVfoFn>("rig_get_vfo");
        _setPtt = F<SetPttFn>("rig_set_ptt"); _getPtt = F<GetPttFn>("rig_get_ptt");
        _setSplitFreq = F<SetSplitFreqFn>("rig_set_split_freq"); _getSplitFreq = Opt<GetSplitFreqFn>("rig_get_split_freq");
        _setSplitVfo = F<SetSplitVfoFn>("rig_set_split_vfo"); _getSplitVfo = Opt<GetSplitVfoFn>("rig_get_split_vfo");
        _setRit = F<SetRitFn>("rig_set_rit"); _getRit = Opt<GetRitFn>("rig_get_rit"); _setFunc = Opt<SetFuncFn>("rig_set_func"); _getFunc = Opt<GetFuncFn>("rig_get_func"); _parseFunc = Opt<ParseFuncFn>("rig_parse_func");
        _getLevel = Opt<GetLevelFn>("rig_get_level"); _setLevel = Opt<SetLevelFn>("rig_set_level");
        _sendMorse = Opt<SendMorseFn>("rig_send_morse"); _stopMorse = Opt<VfoFn>("rig_stop_morse"); _vfoOp = Opt<VfoOpFn>("rig_vfo_op"); _cache = Opt<CacheFn>("rig_set_cache_timeout_ms");

        _rotInit = F<InitFn>("rot_init"); _rotTok = F<TokenLookupFn>("rot_token_lookup"); _rotConf = F<SetConfFn>("rot_set_conf");
        _rotOpen = F<HandleFn>("rot_open"); _rotClose = F<HandleFn>("rot_close"); _rotCleanup = F<HandleFn>("rot_cleanup"); _rotStop = F<HandleFn>("rot_stop");
        _rotGet = F<RotGetPosFn>("rot_get_position"); _rotSet = F<RotSetPosFn>("rot_set_position");
        _rotLoadAll = F<VoidFn>("rot_load_all_backends"); _rotList = F<ListForeachFn>("rot_list_foreach");

        // niente messaggi di debug su stderr (livello RIG_DEBUG_NONE)
        _setDebug?.Invoke(DebugLevel);
        try { if (NativeLibrary.TryGetExport(_lib, "hamlib_version", out var v)) Version = Marshal.PtrToStringAnsi(v) ?? ""; } catch { }
    }

    static int _debugLevel;
    /// <summary>Livello di debug di Hamlib (0 = nessuno … 5 = tutto, su stderr).</summary>
    public static int DebugLevel { get => _debugLevel; set { _debugLevel = value; if (_lib != IntPtr.Zero) _setDebug?.Invoke(value); } }

    /// <summary>
    /// Testo di un errore Hamlib. rigerror di Hamlib 4.5 accoda al messaggio le ultime righe di debug: si preferisce
    /// rigerror2 (solo il messaggio) e altrimenti si tiene l'ultima riga non vuota.
    /// </summary>
    public static string Err(int code)
    {
        try
        {
            var p = (_err2 ?? _err)?.Invoke(code);
            string s = p.HasValue && p.Value != IntPtr.Zero ? Marshal.PtrToStringAnsi(p.Value) ?? "" : "";
            var last = s.Split('\n').Select(l => l.Trim()).LastOrDefault(l => l.Length > 0);
            return last ?? code.ToString();
        }
        catch { return code.ToString(); }
    }

    static void Check(int r, string what) { if (r != RIG_OK) throw new HamlibException(what, r); }

    static void EnsureLoaded() { if (!Load()) throw new IOException(Error); }

    // ---------------------------------------------------------------- elenco modelli

    public sealed record ModelInfo(int Model, string Manufacturer, string Name)
    {
        public override string ToString() => $"{Manufacturer} {Name} ({Model})".Trim();
    }

    /// <summary>Modelli di radio della libreria: numero, costruttore, nome.</summary>
    public static List<ModelInfo> RigModels()
    {
        var list = new List<ModelInfo>();
        if (!Load()) return list;
        lock (Sync)
        {
            _rigLoadAll!();
            ListCb cb = (caps, _) =>
            {
                // struct rig_caps comincia con rig_model_t (32 bit) seguito da model_name e mfg_name (puntatori allineati)
                int model = Marshal.ReadInt32(caps);
                string? mfg = null, name = null;
                if (_capsCptr != null)
                {
                    // enum rig_caps_cptr_e: VERSION=0, MFG_NAME=1, MODEL_NAME=2, STATUS=3
                    try { mfg = Marshal.PtrToStringAnsi(_capsCptr((uint)model, 1)); name = Marshal.PtrToStringAnsi(_capsCptr((uint)model, 2)); } catch { }
                }
                if (name == null || mfg == null)
                {
                    name = Marshal.PtrToStringAnsi(Marshal.ReadIntPtr(caps, IntPtr.Size)) ?? "";
                    mfg = Marshal.PtrToStringAnsi(Marshal.ReadIntPtr(caps, 2 * IntPtr.Size)) ?? "";
                }
                list.Add(new ModelInfo(model, mfg, name));
                return 1;
            };
            _rigList!(cb, IntPtr.Zero);
            GC.KeepAlive(cb);
        }
        return list.OrderBy(m => m.Manufacturer, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Modelli di rotore della libreria.</summary>
    public static List<ModelInfo> RotatorModels()
    {
        var list = new List<ModelInfo>();
        if (!Load()) return list;
        lock (Sync)
        {
            _rotLoadAll!();
            ListCb cb = (caps, _) =>
            {
                // struct rot_caps: rot_model_t (int) seguito dai puntatori model_name e mfg_name
                int model = Marshal.ReadInt32(caps);
                string name = Marshal.PtrToStringAnsi(Marshal.ReadIntPtr(caps, IntPtr.Size)) ?? "";
                string mfg = Marshal.PtrToStringAnsi(Marshal.ReadIntPtr(caps, 2 * IntPtr.Size)) ?? "";
                list.Add(new ModelInfo(model, mfg, name));
                return 1;
            };
            _rotList!(cb, IntPtr.Zero);
            GC.KeepAlive(cb);
        }
        return list.OrderBy(m => m.Manufacturer, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToList();
    }

    // ---------------------------------------------------------------- radio

    /// <summary>
    /// Una radio aperta con Hamlib. Le chiamate di Hamlib su una stessa radio non sono rientranti: questa classe le
    /// serializza con un lucchetto, ma conviene comunque usarla da un solo thread (quello di HamlibRig).
    /// </summary>
    public sealed class RigHandle : IDisposable
    {
        IntPtr _rig;
        readonly object _lock = new();
        public int Model { get; }

        public RigHandle(int model, IEnumerable<KeyValuePair<string, string>> conf)
        {
            EnsureLoaded();
            Model = model;
            _rig = _rigInit!(model);
            if (_rig == IntPtr.Zero) throw new IOException($"Hamlib: modello di radio {model} non disponibile in questa libreria");
            try
            {
                foreach (var kv in conf)
                {
                    if (string.IsNullOrEmpty(kv.Value)) continue;
                    var t = _rigTok!(_rig, kv.Key);
                    if (t.Value == 0) throw new IOException($"Hamlib: parametro «{kv.Key}» sconosciuto per questa radio");
                    int r = _rigConf!(_rig, t, kv.Value);
                    if (r != RIG_OK) throw new HamlibException($"{kv.Key}={kv.Value}", r);
                }
                int o = _rigOpen!(_rig);
                if (o != RIG_OK) throw new HamlibException("apertura della radio", o);
            }
            catch
            {
                try { _rigCleanup!(_rig); } catch { }
                _rig = IntPtr.Zero;
                throw;
            }
        }

        IntPtr H => _rig != IntPtr.Zero ? _rig : throw new ObjectDisposedException("radio Hamlib chiusa");

        /// <summary>
        /// Letture sempre dalla radio: Hamlib per mezzo secondo ridà il valore di prima. Il parametro «cache_timeout» non basta, e subito dopo l'apertura
        /// la 4.6.5 rimette il suo mezzo secondo: si chiama prima di ogni giro di letture (non manda niente alla radio).
        /// rig_set_cache_timeout_ms(RIG*, hamlib_cache_t, int), HAMLIB_CACHE_ALL = 0 (rig.h).
        /// </summary>
        public void NoCache() { if (_cache != null) lock (_lock) _cache(H, 0, 0); }
        /// <summary>Il mezzo secondo di Hamlib, dopo una lettura che doveva essere fresca.</summary>
        public void UsualCache() { if (_cache != null) lock (_lock) _cache(H, 0, 500); }

        public double GetFreqHz(uint vfo = RIG_VFO_CURR) { lock (_lock) { Check(_getFreq!(H, vfo, out double f, FuncName), "lettura frequenza"); return f; } }
        public void SetFreqHz(double hz, uint vfo = RIG_VFO_CURR) { lock (_lock) Check(_setFreq!(H, vfo, hz, FuncName), "impostazione frequenza"); }
        public (ulong Mode, long WidthHz) GetMode(uint vfo = RIG_VFO_CURR) { lock (_lock) { Check(_getMode!(H, vfo, out ulong m, out CLong w), "lettura modo"); return (m, (long)w.Value); } }
        public void SetMode(ulong mode, long widthHz = RIG_PASSBAND_NOCHANGE, uint vfo = RIG_VFO_CURR) { lock (_lock) Check(_setMode!(H, vfo, mode, new CLong((nint)widthHz)), "impostazione modo"); }
        public uint GetVfo() { lock (_lock) { Check(_getVfo!(H, out uint v), "lettura VFO"); return v; } }
        public void SetVfo(uint vfo) { lock (_lock) Check(_setVfo!(H, vfo, FuncName), "scelta VFO"); }
        /// <summary>Scambia i due ricevitori (MAIN e SUB) con l'operazione RIG_OP_XCHG di Hamlib: il comando alla radio lo sceglie la libreria.</summary>
        public void ExchangeVfos()
        {
            if (_vfoOp == null) throw new NotSupportedException("questa versione di Hamlib non ha rig_vfo_op");
            lock (_lock) Check(_vfoOp(H, RIG_VFO_CURR, RIG_OP_XCHG), "scambio MAIN/SUB");
        }
        public void SetPtt(bool on, uint vfo = RIG_VFO_CURR) { lock (_lock) Check(_setPtt!(H, vfo, on ? RIG_PTT_ON : RIG_PTT_OFF), "PTT"); }
        public bool GetPtt(uint vfo = RIG_VFO_CURR) { lock (_lock) { Check(_getPtt!(H, vfo, out int p), "lettura PTT"); return p != 0; } }
        public void SetSplitFreqHz(double hz, uint vfo = RIG_VFO_CURR) { lock (_lock) Check(_setSplitFreq!(H, vfo, hz), "frequenza di trasmissione (split)"); }
        public double? GetSplitFreqHz(uint vfo = RIG_VFO_CURR)
        {
            if (_getSplitFreq == null) return null;
            lock (_lock) return _getSplitFreq(H, vfo, out double f) == RIG_OK ? f : null;
        }
        /// <summary>Livello intero della radio (es. RIG_LEVEL_CWPITCH); null se Hamlib o la radio non lo danno.</summary>
        public int? GetLevelInt(ulong level, uint vfo = RIG_VFO_CURR)
        {
            if (_getLevel == null) return null;
            var buf = Marshal.AllocHGlobal(16);
            try
            {
                for (int i = 0; i < 16; i++) Marshal.WriteByte(buf, i, 0);
                lock (_lock) return _getLevel(H, vfo, level, buf) == RIG_OK ? Marshal.ReadInt32(buf) : null;
            }
            finally { Marshal.FreeHGlobal(buf); }
        }
        /// <summary>Imposta un livello intero della radio; false se Hamlib o la radio non lo accettano.</summary>
        public bool SetLevelInt(ulong level, int value, uint vfo = RIG_VFO_CURR)
        {
            if (_setLevel == null) return false;
            lock (_lock) return _setLevel(H, vfo, level, new ValueT { A = (IntPtr)value }) == RIG_OK;
        }
        public void SetSplit(bool on, uint rxVfo = RIG_VFO_CURR, uint txVfo = RIG_VFO_B) { lock (_lock) Check(_setSplitVfo!(H, rxVfo, on ? RIG_SPLIT_ON : RIG_SPLIT_OFF, txVfo), "split"); }
        public bool? GetSplit(uint rxVfo = RIG_VFO_CURR)
        {
            if (_getSplitVfo == null) return null;
            lock (_lock) return _getSplitVfo(H, rxVfo, out int s, out _) == RIG_OK ? s != 0 : null;
        }
        /// <summary>Una funzione della radio, col nome che le dà Hamlib (es. «SATMODE»): accesa, spenta, o null se non si può leggere.</summary>
        public bool? GetFunc(string name, uint vfo = RIG_VFO_CURR)
        {
            if (_getFunc == null || _parseFunc == null || _parseFunc(name) is not (> 0 and var f)) return null;
            lock (_lock) return _getFunc(H, vfo, f, out int s) == RIG_OK ? s != 0 : null;
        }
        public void SetRitHz(int hz, uint vfo = RIG_VFO_CURR)
        {
            lock (_lock)
            {
                // con RIT 0 si spegne anche la funzione RIT, altrimenti si accende (se la radio la gestisce)
                if (_setFunc != null) _setFunc(H, vfo, RIG_FUNC_RIT, hz != 0 ? 1 : 0);
                Check(_setRit!(H, vfo, new CLong(hz)), "RIT");
            }
        }
        public int? GetRitHz(uint vfo = RIG_VFO_CURR)
        {
            if (_getRit == null) return null;
            lock (_lock) return _getRit(H, vfo, out CLong r) == RIG_OK ? (int)r.Value : null;
        }
        public void SendMorse(string text, uint vfo = RIG_VFO_CURR)
        {
            if (_sendMorse == null) throw new NotSupportedException("questa versione di Hamlib non ha rig_send_morse");
            lock (_lock) Check(_sendMorse(H, vfo, text), "CW via CAT");
        }
        public void StopMorse(uint vfo = RIG_VFO_CURR) { if (_stopMorse != null) lock (_lock) _stopMorse(H, vfo); }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_rig == IntPtr.Zero) return;
                try { _rigClose!(_rig); } catch { }
                try { _rigCleanup!(_rig); } catch { }
                _rig = IntPtr.Zero;
            }
        }
    }

    // ---------------------------------------------------------------- rotori

    public sealed class RotHandle : IDisposable
    {
        IntPtr _rot;
        readonly object _lock = new();
        public int Model { get; }

        public RotHandle(int model, IEnumerable<KeyValuePair<string, string>> conf)
        {
            EnsureLoaded();
            Model = model;
            _rot = _rotInit!(model);
            if (_rot == IntPtr.Zero) throw new IOException($"Hamlib: modello di rotore {model} non disponibile in questa libreria");
            try
            {
                foreach (var kv in conf)
                {
                    if (string.IsNullOrEmpty(kv.Value)) continue;
                    var t = _rotTok!(_rot, kv.Key);
                    if (t.Value == 0) throw new IOException($"Hamlib: parametro «{kv.Key}» sconosciuto per questo rotore");
                    int r = _rotConf!(_rot, t, kv.Value);
                    if (r != RIG_OK) throw new HamlibException($"{kv.Key}={kv.Value}", r);
                }
                int o = _rotOpen!(_rot);
                if (o != RIG_OK) throw new HamlibException("apertura del rotore", o);
            }
            catch
            {
                try { _rotCleanup!(_rot); } catch { }
                _rot = IntPtr.Zero;
                throw;
            }
        }

        IntPtr H => _rot != IntPtr.Zero ? _rot : throw new ObjectDisposedException("rotore Hamlib chiuso");
        public (float Az, float El) GetPosition() { lock (_lock) { Check(_rotGet!(H, out float az, out float el), "lettura posizione"); return (az, el); } }
        public void SetPosition(float az, float el) { lock (_lock) Check(_rotSet!(H, az, el), "comando di posizione"); }
        public void Stop() { lock (_lock) Check(_rotStop!(H), "arresto"); }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_rot == IntPtr.Zero) return;
                try { _rotClose!(_rot); } catch { }
                try { _rotCleanup!(_rot); } catch { }
                _rot = IntPtr.Zero;
            }
        }
    }
}

/// <summary>Errore restituito da Hamlib (codice negativo RIG_E*), con il testo di rigerror.</summary>
public sealed class HamlibException : IOException
{
    public int Code { get; }
    public HamlibException(string what, int code) : base($"Hamlib, {what}: {HamlibNative.Err(code)} ({code})") { Code = code; }
    /// <summary>Errori di comunicazione (tempo scaduto, I/O, protocollo): conviene ricollegarsi.</summary>
    public bool IsCommunication => Code is -5 or -6 or -8 or -13;   // RIG_ETIMEOUT, RIG_EIO, RIG_EPROTO, RIG_BUSERROR
    /// <summary>Funzione non disponibile su questa radio (RIG_ENIMPL / RIG_ENAVAIL).</summary>
    public bool IsNotSupported => Code is -4 or -11;
}
