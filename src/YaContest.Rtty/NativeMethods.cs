// YA-CONTEST — RTTY engine: P/Invoke into the native "yartty" library
// (native/ionotty: IonoTTY core by OK2ZAW + DeepRTTY + miniaudio).
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Reflection;
using System.Runtime.InteropServices;

namespace YaContest.Rtty;

/// <summary>One decoded character with soft information (yartty.h YarttyChar, 16 bytes).</summary>
[StructLayout(LayoutKind.Sequential)]
public struct YarttyChar
{
    public int Decoder;      // 0 = A, 1 = B, 2 = C
    public int Ch;           // ASCII: printable, '\r' or '\n'
    public float Confidence; // 0..1
    public int Code;         // bits 0..4: ITA2 code, bit 8: figures shift
    public float Llr0, Llr1, Llr2, Llr3, Llr4;   // A/B: data bits, first sent first, > 0 = mark
}

/// <summary>Decoder status (yartty.h YarttyStatus, 56 bytes; doubles first).</summary>
[StructLayout(LayoutKind.Sequential)]
public struct YarttyStatus
{
    public double CentreHz;
    public double SnrDb;
    public double Quality;
    public int Acquired;
    public int SquelchOpen;
    public int Reversed;
    public int Figures;
    public float Peak;
    public int DeepState;
    public int DeepLagMs;
    public int SampleRate;
}

internal static class NativeMethods
{
    internal const string Lib = "yartty";

    static NativeMethods()
    {
        try { NativeLibrary.SetDllImportResolver(typeof(NativeMethods).Assembly, Resolve); }
        catch (InvalidOperationException) { /* a resolver is already set for this assembly */ }
    }

    /// <summary>Forces the static constructor (resolver registration) to run.</summary>
    internal static void EnsureLoaded() { }

    /// <summary>The runtime identifier of this process, e.g. "win-x86", "linux-x64", "osx-arm64".</summary>
    internal static string CurrentRid()
    {
        string os = OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : "linux";
        string arch = RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X86 => "x86",
            Architecture.X64 => "x64",
            Architecture.Arm64 => "arm64",
            Architecture.Arm => "arm",
            _ => RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant(),
        };
        return os + "-" + arch;
    }

    static IntPtr Resolve(string name, Assembly asm, DllImportSearchPath? path)
    {
        if (name != Lib) return IntPtr.Zero;
        string file = OperatingSystem.IsWindows() ? "yartty.dll"
                    : OperatingSystem.IsMacOS() ? "libyartty.dylib" : "libyartty.so";
        string rid = CurrentRid();
        var dirs = new List<string>();
        string? env = Environment.GetEnvironmentVariable("YARTTY_LIB_DIR");
        if (!string.IsNullOrEmpty(env)) dirs.Add(env);
        string baseDir = AppContext.BaseDirectory;
        dirs.Add(baseDir);
        dirs.Add(Path.Combine(baseDir, "runtimes", rid, "native"));
        if (OperatingSystem.IsMacOS())  // a universal dylib may sit under either
        {
            dirs.Add(Path.Combine(baseDir, "runtimes", "osx", "native"));
            dirs.Add(Path.Combine(baseDir, "runtimes", rid == "osx-arm64" ? "osx-x64" : "osx-arm64", "native"));
        }
        string? asmDir = Path.GetDirectoryName(asm.Location);
        if (!string.IsNullOrEmpty(asmDir) && asmDir != baseDir.TrimEnd(Path.DirectorySeparatorChar))
        {
            dirs.Add(asmDir);
            dirs.Add(Path.Combine(asmDir, "runtimes", rid, "native"));
        }
        foreach (string d in dirs)
        {
            string p = Path.Combine(d, file);
            if (File.Exists(p) && NativeLibrary.TryLoad(p, out IntPtr h)) return h;
        }
        return IntPtr.Zero;   // fall back to the default probing
    }

    // ---- library
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yartty_version();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_abi();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_deep_available();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yartty_deep_info();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yartty_last_error();

    // ---- decoder
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr yartty_create(int sampleRate, double markHz, double spaceHz, double baud, int decoders, int flags);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_destroy(IntPtr h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int yartty_configure(IntPtr h, double markHz, double spaceHz, double baud, int decoders, int flags);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_mute_tone(IntPtr h, double toneHz);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe void yartty_process(IntPtr h, float* samples, int n);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe void yartty_process_s16(IntPtr h, short* samples, int frames, int channels);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_flush(IntPtr h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_set_tx(IntPtr h, int tx);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_clear(IntPtr h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_read(IntPtr h, int decoder, byte* buf, int bufsize);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_read_chars(IntPtr h, int decoder, YarttyChar* outp, int max);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_status(IntPtr h, out YarttyStatus st);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_spectrum(IntPtr h, float* bins, int max);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_set_callsign_list(IntPtr h, byte[]? pathUtf8);

    // ---- transmit
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    internal static extern unsafe int yartty_tx_afsk_ex(byte[] textAscii, int sampleRate, double markHz, double spaceHz, double baud,
        double stopBits, double leadS, double tailS, float amplitude, int usos, float* outp, int max);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
    internal static extern unsafe int yartty_baudot(byte[] textAscii, int usos, byte* codes, int* ascii, int max);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_tx_sendable(int c);

    // ---- sound card
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_audio_refresh();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_capture_device_count();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_capture_device_name(int index, byte* buf, int bufsize, out int isDefault);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_playback_device_count();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_playback_device_name(int index, byte* buf, int bufsize, out int isDefault);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern IntPtr yartty_audio_backend();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_capture_start(IntPtr h, int index, int channel);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_capture_stop(IntPtr h);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_capture_running(IntPtr h);
    // ABI 2: raw tap (mono samples at the handle's rate, ring of 2 s)
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_capture_read_raw(IntPtr h, float* outp, int max);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern unsafe int yartty_play(int index, int sampleRate, float* samples, int n, int channel);
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern int yartty_play_busy();
    [DllImport(Lib, CallingConvention = CallingConvention.Cdecl)] internal static extern void yartty_play_stop();

    internal static string Str(IntPtr p) => p == IntPtr.Zero ? "" : Marshal.PtrToStringUTF8(p) ?? "";
}
