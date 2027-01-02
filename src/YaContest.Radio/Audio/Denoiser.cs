// YA-CONTEST — riduzione del rumore in SSB con la rete neurale RNNoise (Xiph.Org, BSD-3-Clause)
// via la libreria nativa «yadenoise» (native/rnnoise): audio RX della radio → 48 kHz → RNNoise →
// uscita audio del PC (cuffie). Il suono pulito si sente SOLO sull'uscita del PC: altoparlante e
// cuffie della radio continuano a dare l'audio originale.
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Reflection;
using System.Runtime.InteropServices;

namespace YaContest.Radio.Audio;

/// <summary>Stato del riduttore (yadenoise.h YadnStats, 64 byte).</summary>
[StructLayout(LayoutKind.Sequential)]
public struct DenoiserStats
{
    public double AvgUs;      // tempo medio di RNNoise per trama di 10 ms
    public double PeakUs;     // trama peggiore negli ultimi ~2 s
    public double CpuPct;     // % di un core
    public double LatencyMs;  // ritardo stimato ingresso → cuffie
    public long Frames;
    public int Underruns;
    public int Overruns;
    public float Vad;         // probabilità di voce secondo RNNoise
    public int Running;
}

/// <summary>
/// Riduttore di rumore RNNoise con il percorso d'ascolto sulla scheda audio del PC.
/// Due sorgenti: la scheda audio della radio (stessa dei decodificatori, <see cref="Start"/> con il nome)
/// oppure campioni spinti dall'audio di rete della radio (<see cref="Push"/>, <see cref="Start"/> senza ingresso).
/// </summary>
public sealed class Denoiser : IDisposable
{
    IntPtr _h;

    /// <summary>Miscela predefinita: 70 % pulito + 30 % originale (misure in native/rnnoise/README.md).</summary>
    public const int DefaultMixPercent = 70;

    /// <summary>Modi in cui la rete lavora: solo fonia. In CW, RTTY e digitali l'audio passa com'è (la rete li cancellerebbe).</summary>
    public static bool IsVoiceMode(YaContest.Core.Model.Mode m) => m is YaContest.Core.Model.Mode.SSB or YaContest.Core.Model.Mode.AM or YaContest.Core.Model.Mode.FM;

    public Denoiser()
    {
        Native.EnsureLoaded();
        _h = Native.yadn_create();
        if (_h == IntPtr.Zero) throw new InvalidOperationException("RNNoise: " + LastError);
    }

    /// <summary>La libreria nativa c'è e si carica.</summary>
    public static bool Available
    {
        get { try { Native.EnsureLoaded(); return Native.yadn_abi() == 1; } catch { return false; } }
    }

    public static string Version { get { try { return Native.Str(Native.yadn_version()); } catch { return ""; } } }
    static string LastError { get { try { return Native.Str(Native.yadn_last_error()); } catch { return "libreria yadenoise mancante"; } } }

    /// <summary>true = riduzione attiva (fonia); false = passa l'audio originale.</summary>
    public bool Active { set => Native.yadn_set_active(H, value ? 1 : 0); }
    /// <summary>Quantità di audio pulito, 0..100 %.</summary>
    public int MixPercent { set => Native.yadn_set_mix(H, Math.Clamp(value, 0, 100) / 100f); }
    /// <summary>Volume d'uscita lineare (0 = muto, per esempio in trasmissione).</summary>
    public float Gain { set => Native.yadn_set_gain(H, value); }

    /// <summary>
    /// Avvia l'ascolto. <paramref name="captureName"/>: nome della scheda d'ingresso ("" = predefinita,
    /// null = nessuna: l'audio arriva da <see cref="Push"/>). <paramref name="playbackName"/>: uscita del PC
    /// ("" = predefinita). <paramref name="channel"/>: 0 = media, 1 = sinistro, 2 = destro.
    /// </summary>
    public void Start(string? captureName, string playbackName, int channel = 0, int bufferMs = 30)
    {
        if (Native.yadn_monitor_start(H, captureName == null ? null : Utf8(captureName), channel, Utf8(playbackName), bufferMs) != 0)
            throw new InvalidOperationException(LastError);
    }

    public void Stop() { if (_h != IntPtr.Zero) Native.yadn_monitor_stop(_h); }

    /// <summary>Campioni mono dall'audio di rete della radio (qualsiasi frequenza di campionamento).</summary>
    public unsafe void Push(float[] x, int n, int rate)
    {
        if (_h == IntPtr.Zero || n <= 0) return;
        fixed (float* p = x) Native.yadn_push(_h, p, Math.Min(n, x.Length), rate);
    }

    /// <summary>Elaborazione in linea a 48 kHz (prove): l'uscita è in ritardo di 959 campioni.</summary>
    public unsafe void Process(float[] input, float[] output, int n)
    {
        fixed (float* i = input) fixed (float* o = output) Native.yadn_process(H, i, o, n);
    }

    /// <summary>Un pezzo intero a 48 kHz ripulito, della stessa lunghezza e senza il ritardo della libreria.</summary>
    public static float[] Clean(float[] x, int mixPercent)
    {
        const int delay = 959, frame = 480;
        var i = new float[(x.Length + delay + frame - 1) / frame * frame]; x.CopyTo(i, 0);
        var o = new float[i.Length];
        using var d = new Denoiser { Active = true, MixPercent = mixPercent };
        d.Process(i, o, i.Length);
        return o[delay..(delay + x.Length)];
    }

    public DenoiserStats Stats { get { Native.yadn_stats(H, out var s); return s; } }

    public static IReadOnlyList<string> CaptureDevices() => Names(false);
    public static IReadOnlyList<string> PlaybackDevices() => Names(true);

    static unsafe IReadOnlyList<string> Names(bool play)
    {
        var l = new List<string>();
        try
        {
            Native.EnsureLoaded();
            int n = play ? Native.yadn_playback_device_count() : Native.yadn_capture_device_count();
            var buf = new byte[512];
            for (int i = 0; i < n; i++)
                fixed (byte* b = buf)
                    if ((play ? Native.yadn_playback_device_name(i, b, buf.Length) : Native.yadn_capture_device_name(i, b, buf.Length)) == 0)
                        l.Add(Marshal.PtrToStringUTF8((IntPtr)b) ?? "");
        }
        catch { }
        return l;
    }

    IntPtr H => _h != IntPtr.Zero ? _h : throw new ObjectDisposedException(nameof(Denoiser));

    static byte[] Utf8(string s) { var b = System.Text.Encoding.UTF8.GetBytes(s); Array.Resize(ref b, b.Length + 1); return b; }

    public void Dispose()
    {
        var h = _h; _h = IntPtr.Zero;
        if (h != IntPtr.Zero) Native.yadn_destroy(h);
    }

    static class Native
    {
        const string Lib = "yadenoise";
        static Native()
        {
            try { NativeLibrary.SetDllImportResolver(typeof(Native).Assembly, Resolve); }
            catch (InvalidOperationException) { }
        }
        internal static void EnsureLoaded() { }

        static IntPtr Resolve(string name, Assembly asm, DllImportSearchPath? path)
        {
            if (name != Lib) return IntPtr.Zero;
            string file = OperatingSystem.IsWindows() ? "yadenoise.dll" : OperatingSystem.IsMacOS() ? "libyadenoise.dylib" : "libyadenoise.so";
            string os = OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : "linux";
            string arch = RuntimeInformation.ProcessArchitecture switch
            {
                Architecture.X86 => "x86", Architecture.X64 => "x64", Architecture.Arm64 => "arm64", Architecture.Arm => "arm",
                _ => RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant(),
            };
            string rid = os + "-" + arch, baseDir = AppContext.BaseDirectory;
            var dirs = new List<string>();
            if (Environment.GetEnvironmentVariable("YADENOISE_LIB_DIR") is { Length: > 0 } env) dirs.Add(env);
            dirs.Add(baseDir);
            dirs.Add(Path.Combine(baseDir, "runtimes", rid, "native"));
            if (OperatingSystem.IsMacOS()) dirs.Add(Path.Combine(baseDir, "runtimes", rid == "osx-arm64" ? "osx-x64" : "osx-arm64", "native"));
            string? asmDir = Path.GetDirectoryName(asm.Location);
            if (!string.IsNullOrEmpty(asmDir)) { dirs.Add(asmDir); dirs.Add(Path.Combine(asmDir, "runtimes", rid, "native")); }
            foreach (var d in dirs)
            {
                var p = Path.Combine(d, file);
                if (File.Exists(p) && NativeLibrary.TryLoad(p, out var h)) return h;
            }
            return IntPtr.Zero;
        }

        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yadn_version();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yadn_abi();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yadn_last_error();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yadn_create();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yadn_destroy(IntPtr h);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yadn_set_active(IntPtr h, int on);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yadn_set_mix(IntPtr h, float wet);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yadn_set_gain(IntPtr h, float gain);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe void yadn_process(IntPtr h, float* input, float* output, int n);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yadn_stats(IntPtr h, out DenoiserStats st);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yadn_capture_device_count();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yadn_capture_device_name(int index, byte* buf, int bufsize);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yadn_playback_device_count();
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yadn_playback_device_name(int index, byte* buf, int bufsize);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
        internal static extern int yadn_monitor_start(IntPtr h, byte[]? captureName, int channel, byte[] playbackName, int bufferMs);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yadn_monitor_stop(IntPtr h);
        [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe void yadn_push(IntPtr h, float* x, int n, int rate);
        internal static string Str(IntPtr p) => p == IntPtr.Zero ? "" : Marshal.PtrToStringUTF8(p) ?? "";
    }
}
