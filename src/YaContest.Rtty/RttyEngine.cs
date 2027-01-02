// YA-CONTEST — RTTY engine: managed wrapper of the native "yartty" library
// (IonoTTY by OK2ZAW: decoders A and B from IonoSpotter by OK1HRA, decoder C
// = e04's DeepRTTY; miniaudio for the sound card).
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text;

namespace YaContest.Rtty;

/// <summary>Which decoders run (bit mask, yartty.h YARTTY_DEC_*).</summary>
[Flags]
public enum RttyDecoders
{
    None = 0,
    /// <summary>A: ML slicer with soft frame sync — noise, QRM, slow fading.</summary>
    A = 1,
    /// <summary>B: ATC + Bayes timing — flutter, multipath.</summary>
    B = 2,
    /// <summary>C: DeepRTTY neural network — weakest signals; 45.45 Bd / 170 Hz only, ~1 s late.</summary>
    C = 4,
    All = 7,
}

/// <summary>Decoder options (bit mask, yartty.h YARTTY_F_*).</summary>
[Flags]
public enum RttyFlags
{
    None = 0,
    Reverse = 1,
    Afc = 2,
    UnshiftOnSpace = 4,
    NoSquelch = 8,
    /// <summary>Decoder C: 8 s windows every 2 s (~2 % CPU instead of ~15 %), ~4 s late.</summary>
    DeepLowCpu = 16,
    /// <summary>Decoder C runs inside Process (blocking) instead of its worker thread: offline files, tests.</summary>
    DeepInline = 32,
    /// <summary>Decoder A e B senza ATC (né livellamento per tono): decisione su mark − space, come MMTTY con ATC spento.</summary>
    NoAtc = 64,
    /// <summary>Decoder A: filtro dei toni raised cosine (−6 dB = baud) invece della somma mobile, come 2Tone.</summary>
    RcFilter = 128,
}

/// <summary>Tono della coppia RTTY.</summary>
public enum RttyTone { None = 0, Mark = 1, Space = 2 }

/// <summary>Unshift-on-space rule for transmitting (yartty.h YARTTY_USOS_*).</summary>
public enum TxUsos { Off = 0, On = 1, Mmtty = 2 }

/// <summary>Decoder id of a character.</summary>
public enum RttyDecoderId { A = 0, B = 1, C = 2 }

/// <summary>One decoded character.</summary>
public readonly record struct RttyChar(RttyDecoderId Decoder, char Ch, float Confidence, int Ita2Code, bool Figures)
{
    /// <summary>Decoder A/B: LLR dei 5 bit di dati (primo trasmesso per primo; &gt; 0 = mark); null per C.</summary>
    public float[]? Llr { get; init; }
}

/// <summary>Decoder status.</summary>
public readonly record struct RttyStatus(
    bool Acquired, bool SquelchOpen, double CentreHz, double SnrDb, double Quality,
    bool Reversed, bool Figures, float Peak,
    int DeepState /* decoder C: 0 off, 1 running, 2 not 45.45 Bd/170 Hz, 3 network unavailable */, int DeepLagMs, int SampleRate);

/// <summary>A sound-card device.</summary>
public readonly record struct AudioDevice(int Index, string Name, bool IsDefault);

/// <summary>Su che scheda riascoltare: mai su quella verso la radio. «Predefinito» è la scheda che Windows dà adesso a tutti e due.</summary>
public static class ListenOutput
{
    const string Where = "Impostazioni › Radio, keyer e audio › Audio";

    /// <param name="listen">Nome dell'uscita per l'ascolto; vuoto = predefinito.</param>
    /// <param name="tx">Uscita verso la radio; −1 = predefinito.</param>
    /// <returns>La scheda, sempre col suo numero; −1, col motivo, se è quella della radio o non si può sapere.</returns>
    public static (int Index, string Why) Pick(IReadOnlyList<AudioDevice> outs, string listen, int tx)
    {
        AudioDevice? At(Func<AudioDevice, bool> f) => outs.Where(f).Select(d => (AudioDevice?)d).FirstOrDefault();
        if (listen.Length == 0 && tx < 0) return (-1, $"Riascolto fermo: le due uscite sono su «predefinito», potrebbe essere la scheda della radio. Scegli l'uscita per l'ascolto in {Where}");
        if ((listen.Length > 0 ? At(d => d.Name == listen) : At(d => d.IsDefault)) is not { } l)
            return (-1, listen.Length > 0 ? $"Riascolto fermo: l'uscita «{listen}» non c'è" : $"Riascolto fermo: non si sa qual è la scheda predefinita. Scegli l'uscita per l'ascolto in {Where}");
        if ((tx < 0 ? At(d => d.IsDefault) : At(d => d.Index == tx)) is not { } r) return (-1, $"Riascolto fermo: non si sa qual è la scheda verso la radio. Sceglila in {Where}");
        // due schede con lo stesso nome (due radio USB) non si distinguono
        return l.Index == r.Index || l.Name == r.Name ? (-1, $"Riascolto fermo: «{l.Name}» è anche l'uscita verso la radio. Scegli due schede diverse in {Where}") : (l.Index, "");
    }
}

/// <summary>
/// RTTY receiver (three decoders) on a native handle. Thread-safe: feed audio
/// (<see cref="Process(float[], int)"/>) or let the engine capture from a
/// sound card (<see cref="StartCapture"/>), and poll <see cref="ReadChars"/>
/// / <see cref="ReadText"/> from the UI thread.
/// </summary>
public sealed class RttyEngine : IDisposable
{
    IntPtr _h;
    readonly object _gate = new();

    public int SampleRate { get; }
    public double MarkHz { get; private set; }
    public double SpaceHz { get; private set; }
    public double Baud { get; private set; }
    public RttyDecoders Decoders { get; private set; }
    public RttyFlags Flags { get; private set; }

    /// <summary>Raised by <see cref="Poll"/> for every decoded character.</summary>
    public event Action<RttyChar>? CharReceived;

    /// <param name="sampleRate">audio rate you will feed / capture at, e.g. 11025, 12000, 48000</param>
    /// <param name="markHz">mark tone (AFSK convention 2125)</param>
    /// <param name="spaceHz">space tone (2295 for 170 Hz shift)</param>
    public RttyEngine(int sampleRate = 12000, double markHz = 2125, double spaceHz = 2295, double baud = 45.45,
                      RttyDecoders decoders = RttyDecoders.All, RttyFlags flags = RttyFlags.Afc | RttyFlags.UnshiftOnSpace)
    {
        NativeMethods.EnsureLoaded();
        _h = NativeMethods.yartty_create(sampleRate, markHz, spaceHz, baud, (int)decoders, (int)flags);
        if (_h == IntPtr.Zero)
            throw new ArgumentException("yartty_create failed: " + LastError);
        SampleRate = sampleRate; MarkHz = markHz; SpaceHz = spaceHz; Baud = baud; Decoders = decoders; Flags = flags;
        _deepRunning = Status.DeepState == 1;
    }

    bool _deepRunning;

    /// <summary>Decoder C runs on this handle (45.45 Bd / 170 Hz, network available, C among the decoders).</summary>
    public bool DeepRunning => _deepRunning;

    /// <summary>
    /// The decoder whose text to show when the user picked <paramref name="wanted"/>: C falls back to A when C does
    /// not run (another baud rate or shift), so the receive window is never silent. tools/bench: 50 Bd or 200 Hz
    /// shift, CER of the default choice from 100 % (no text) to 6–8 %.
    /// </summary>
    public RttyDecoderId Shown(RttyDecoderId wanted) =>
        // C non attivo, o un tono escluso (il mute vale per A e B, non per la rete neurale): si mostra A
        wanted == RttyDecoderId.C && (!_deepRunning || MutedTone != RttyTone.None) && (Decoders & RttyDecoders.A) != 0 ? RttyDecoderId.A : wanted;

    /// <summary>Creates by centre frequency and shift (mark = centre − shift/2).</summary>
    public static RttyEngine FromCenter(int sampleRate, double centerHz, double shiftHz = 170, double baud = 45.45,
                                       RttyDecoders decoders = RttyDecoders.All, RttyFlags flags = RttyFlags.Afc | RttyFlags.UnshiftOnSpace)
        => new(sampleRate, centerHz - shiftHz / 2, centerHz + shiftHz / 2, baud, decoders, flags);

    // ---- library info

    public static string Version { get { NativeMethods.EnsureLoaded(); return NativeMethods.Str(NativeMethods.yartty_version()); } }
    public static int Abi { get { NativeMethods.EnsureLoaded(); return NativeMethods.yartty_abi(); } }
    /// <summary>Decoder C (DeepRTTY) is built in and its network loaded.</summary>
    public static bool DeepAvailable { get { NativeMethods.EnsureLoaded(); return NativeMethods.yartty_deep_available() != 0; } }
    /// <summary>"avx2" / "sse" / "generic" (encoder in use), or why C is unavailable.</summary>
    public static string DeepInfo { get { NativeMethods.EnsureLoaded(); return NativeMethods.Str(NativeMethods.yartty_deep_info()); } }
    public static string LastError => AudioError(NativeMethods.Str(NativeMethods.yartty_last_error()));

    /// <summary>Errori delle schede audio in italiano: arrivano in inglese dalla libreria e si leggono nelle finestre.</summary>
    public static string AudioError(string e)
    {
        int i = e.IndexOf('('); var why = i >= 0 ? " " + e[i..] : "";
        return e.StartsWith("audio: no capture device", StringComparison.Ordinal) ? "l'ingresso audio scelto non c'è"
            : e.StartsWith("audio: no playback device", StringComparison.Ordinal) ? "l'uscita audio scelta non c'è"
            : e.StartsWith("audio: cannot open the capture device", StringComparison.Ordinal) ? "l'ingresso audio non si apre" + why
            : e.StartsWith("audio: cannot start the capture device", StringComparison.Ordinal) ? "l'ingresso audio non parte"
            : e.StartsWith("audio: cannot play", StringComparison.Ordinal) ? "l'uscita audio non si apre" + why
            : e.StartsWith("audio: cannot list devices", StringComparison.Ordinal) ? "non riesco a leggere l'elenco delle schede audio"
            : e.StartsWith("audio: no backend", StringComparison.Ordinal) ? "il sistema audio del PC non risponde" : e;
    }

    IntPtr H => _h != IntPtr.Zero ? _h : throw new ObjectDisposedException(nameof(RttyEngine));

    /// <summary>Retune or change decoders/options (decoders restart, queued text kept).</summary>
    public void Configure(double markHz, double spaceHz, double baud, RttyDecoders decoders, RttyFlags flags)
    {
        if (NativeMethods.yartty_configure(H, markHz, spaceHz, baud, (int)decoders, (int)flags) != 0)
            throw new ArgumentException("yartty_configure: bad parameters");
        MarkHz = markHz; SpaceHz = spaceHz; Baud = baud; Decoders = decoders; Flags = flags; MutedTone = RttyTone.None;
        _deepRunning = Status.DeepState == 1;
    }

    /// <summary>Tono escluso (QRM sopra): i decoder A e B decidono sull'altro tono da solo, come il mute di 2Tone.</summary>
    public RttyTone MutedTone { get; private set; }

    /// <summary>Esclude il mark o lo space (o nessuno); il decoder C non cambia. <see cref="Configure"/> lo azzera.</summary>
    public void MuteTone(RttyTone tone)
    {
        double hz = tone switch { RttyTone.Mark => MarkHz, RttyTone.Space => SpaceHz, _ => 0 };
        int r = NativeMethods.yartty_mute_tone(H, hz);
        MutedTone = r switch { 1 => RttyTone.Mark, 2 => RttyTone.Space, _ => RttyTone.None };
    }

    /// <summary>Feed mono float samples (−1..1) at <see cref="SampleRate"/>.</summary>
    public unsafe void Process(float[] samples, int count)
    {
        if ((uint)count > (uint)samples.Length) throw new ArgumentOutOfRangeException(nameof(count));
        fixed (float* p = samples) NativeMethods.yartty_process(H, p, count);
    }

    public unsafe void Process(ReadOnlySpan<float> samples)
    {
        fixed (float* p = samples) NativeMethods.yartty_process(H, p, samples.Length);
    }

    /// <summary>Feed 16-bit PCM frames, interleaved (channel 0 is decoded).</summary>
    public unsafe void ProcessPcm16(ReadOnlySpan<short> samples, int channels = 1)
    {
        fixed (short* p = samples) NativeMethods.yartty_process_s16(H, p, samples.Length / channels, channels);
    }

    /// <summary>End of input (a file): decoder C runs its last windows now.</summary>
    public void Flush() => NativeMethods.yartty_flush(H);

    /// <summary>True while transmitting: input is ignored.</summary>
    /// <summary>Si può chiamare da qualsiasi thread: se il motore è già chiuso non fa nulla.</summary>
    public void SetTransmitting(bool tx) { lock (_gate) { if (_h != IntPtr.Zero) NativeMethods.yartty_set_tx(_h, tx ? 1 : 0); } }

    public void Clear() => NativeMethods.yartty_clear(H);

    /// <summary>Drains decoded characters of one decoder, or of all (null).</summary>
    public unsafe int ReadChars(Span<RttyChar> dest, RttyDecoderId? decoder = null)
    {
        if (dest.Length == 0) return 0;
        YarttyChar[] tmp = new YarttyChar[dest.Length];
        int n;
        fixed (YarttyChar* p = tmp) n = NativeMethods.yartty_read_chars(H, decoder is null ? -1 : (int)decoder.Value, p, tmp.Length);
        for (int i = 0; i < n; i++) dest[i] = Convert(tmp[i]);
        return n;
    }

    /// <summary>Drains all decoded characters (all decoders: A's, then B's, then C's).</summary>
    public List<RttyChar> ReadChars(RttyDecoderId? decoder = null)
    {
        var list = new List<RttyChar>();
        var buf = new RttyChar[512];
        int n;
        while ((n = ReadChars(buf, decoder)) > 0) list.AddRange(buf.AsSpan(0, n).ToArray());
        return list;
    }

    /// <summary>Drains one decoder's text.</summary>
    public unsafe string ReadText(RttyDecoderId decoder)
    {
        var sb = new StringBuilder();
        byte* buf = stackalloc byte[1024];
        int n;
        while ((n = NativeMethods.yartty_read(H, (int)decoder, buf, 1024)) > 0)
            sb.Append(Encoding.ASCII.GetString(buf, n));
        return sb.ToString();
    }

    /// <summary>Drains everything and raises <see cref="CharReceived"/> for each character. Returns how many.</summary>
    public int Poll()
    {
        var chars = ReadChars();
        var ev = CharReceived;
        if (ev != null) foreach (var c in chars) ev(c);
        return chars.Count;
    }

    static RttyChar Convert(in YarttyChar c) =>
        new((RttyDecoderId)c.Decoder, (char)c.Ch, c.Confidence, c.Code & 31, (c.Code & 256) != 0)
        {
            Llr = c.Decoder == 2 || (c.Llr0 == 0 && c.Llr1 == 0 && c.Llr2 == 0 && c.Llr3 == 0 && c.Llr4 == 0)
                ? null : new[] { c.Llr0, c.Llr1, c.Llr2, c.Llr3, c.Llr4 },
        };

    public RttyStatus Status
    {
        get
        {
            NativeMethods.yartty_status(H, out var s);
            return new RttyStatus(s.Acquired != 0, s.SquelchOpen != 0, s.CentreHz, s.SnrDb, s.Quality,
                                  s.Reversed != 0, s.Figures != 0, s.Peak, s.DeepState, s.DeepLagMs, s.SampleRate);
        }
    }

    /// <summary>Waterfall: 1024 bins (bin i at i·SampleRate/2048 Hz, ~0..256). False if no new frame.</summary>
    public unsafe bool TryGetSpectrum(float[] bins)
    {
        if (bins.Length < 1024) throw new ArgumentException("needs 1024 bins", nameof(bins));
        fixed (float* p = bins) return NativeMethods.yartty_spectrum(H, p, bins.Length) > 0;
    }

    /// <summary>Decoder C: callsign list (MASTER.SCP format) to read calls with; null = none. Returns calls loaded.</summary>
    public int SetCallsignList(string? path)
    {
        byte[]? p = string.IsNullOrEmpty(path) ? null : Utf8z(path);
        int n = NativeMethods.yartty_set_callsign_list(H, p);
        if (n < 0) throw new IOException(LastError);
        return n;
    }

    // ---- capture

    /// <summary>Capture from a sound card into this engine (index −1 = default; channel 0 = L+R, 1 = L, 2 = R).</summary>
    public void StartCapture(int deviceIndex = -1, int channel = 0)
    {
        if (NativeMethods.yartty_capture_start(H, deviceIndex, channel) != 0)
            throw new InvalidOperationException(LastError);
    }

    public void StopCapture() { if (_h != IntPtr.Zero) NativeMethods.yartty_capture_stop(_h); }
    public bool IsCapturing => _h != IntPtr.Zero && NativeMethods.yartty_capture_running(_h) != 0;

    /// <summary>
    /// Raw tap (library ABI ≥ 2): drains up to <c>dest.Length</c> of the mono samples
    /// this handle received (capture or <see cref="Process(float[], int)"/>), oldest first,
    /// at <see cref="SampleRate"/>; the library keeps the last 2 s. For other decoders on
    /// the same sound card (CW): create with <see cref="RttyDecoders.None"/> for a capture-only handle.
    /// </summary>
    public unsafe int ReadRaw(Span<float> dest)
    {
        if (dest.Length == 0) return 0;
        fixed (float* p = dest) return NativeMethods.yartty_capture_read_raw(H, p, dest.Length);
    }

    /// <summary>Discards the queued raw samples.</summary>
    public unsafe void ClearRaw() => NativeMethods.yartty_capture_read_raw(H, null, 0);

    public static unsafe IReadOnlyList<AudioDevice> CaptureDevices()
    {
        NativeMethods.EnsureLoaded();
        int n = NativeMethods.yartty_capture_device_count();
        var list = new List<AudioDevice>();
        byte* buf = stackalloc byte[512];
        for (int i = 0; i < n; i++)
            if (NativeMethods.yartty_capture_device_name(i, buf, 512, out int def) == 0)
                list.Add(new AudioDevice(i, Utf8(buf), def != 0));
        return list;
    }

    public static unsafe IReadOnlyList<AudioDevice> PlaybackDevices()
    {
        NativeMethods.EnsureLoaded();
        int n = NativeMethods.yartty_playback_device_count();
        var list = new List<AudioDevice>();
        byte* buf = stackalloc byte[512];
        for (int i = 0; i < n; i++)
            if (NativeMethods.yartty_playback_device_name(i, buf, 512, out int def) == 0)
                list.Add(new AudioDevice(i, Utf8(buf), def != 0));
        return list;
    }

    /// <summary>Re-reads the device lists.</summary>
    public static void RefreshAudioDevices() { NativeMethods.EnsureLoaded(); NativeMethods.yartty_audio_refresh(); }

    public static string AudioBackend { get { NativeMethods.EnsureLoaded(); return NativeMethods.Str(NativeMethods.yartty_audio_backend()); } }

    // ---- transmit (static: no receiver needed)

    /// <summary>AFSK audio for text (1.5 stop bits, 100 ms lead, 20 ms tail, peak 0.8, USOS on).</summary>
    public static float[] TxAfsk(string text, int sampleRate, double markHz = 2125, double spaceHz = 2295, double baud = 45.45)
        => TxAfsk(text, sampleRate, markHz, spaceHz, baud, 1.5, 0.1, 0.02, 0.8f, TxUsos.On);

    public static unsafe float[] TxAfsk(string text, int sampleRate, double markHz, double spaceHz, double baud,
                                        double stopBits, double leadSeconds, double tailSeconds, float amplitude, TxUsos usos)
    {
        NativeMethods.EnsureLoaded();
        byte[] t = Asciiz(text);
        int n = NativeMethods.yartty_tx_afsk_ex(t, sampleRate, markHz, spaceHz, baud, stopBits, leadSeconds, tailSeconds,
                                                amplitude, (int)usos, null, 0);
        if (n < 0) throw new ArgumentException("yartty_tx_afsk: bad parameters");
        var outp = new float[n];
        fixed (float* p = outp)
            NativeMethods.yartty_tx_afsk_ex(t, sampleRate, markHz, spaceHz, baud, stopBits, leadSeconds, tailSeconds,
                                            amplitude, (int)usos, p, n);
        return outp;
    }

    /// <summary>
    /// ITA2 codes for FSK keying, LTRS (0x1F) / FIGS (0x1B) inserted; each code is sent
    /// start bit (space), bits 0..4 LSB first, stop (mark, 1.5 bits).
    /// <paramref name="chars"/> gets the text character each code carries ('\0' for a shift).
    /// </summary>
    public static unsafe byte[] BaudotCodes(string text, TxUsos usos, out char[] chars)
    {
        NativeMethods.EnsureLoaded();
        byte[] t = Asciiz(text);
        int n = NativeMethods.yartty_baudot(t, (int)usos, null, null, 0);
        var codes = new byte[n];
        var ascii = new int[n];
        fixed (byte* pc = codes) fixed (int* pa = ascii) NativeMethods.yartty_baudot(t, (int)usos, pc, pa, n);
        chars = ascii.Select(a => (char)a).ToArray();
        return codes;
    }

    public static byte[] BaudotCodes(string text, TxUsos usos = TxUsos.On) => BaudotCodes(text, usos, out _);

    /// <summary>True if the character can be sent in ITA2.</summary>
    public static bool IsSendable(char c) { NativeMethods.EnsureLoaded(); return NativeMethods.yartty_tx_sendable(c) != 0; }

    /// <summary>Plays mono samples on a sound card (index −1 = default; channel 0 both, 1 L, 2 R); returns at once.</summary>
    public static unsafe void Play(float[] samples, int sampleRate, int deviceIndex = -1, int channel = 0)
    {
        NativeMethods.EnsureLoaded();
        fixed (float* p = samples)
            if (NativeMethods.yartty_play(deviceIndex, sampleRate, p, samples.Length, channel) != 0)
                throw new InvalidOperationException(LastError);
    }

    public static bool IsPlaying { get { NativeMethods.EnsureLoaded(); return NativeMethods.yartty_play_busy() != 0; } }
    public static void StopPlaying() { NativeMethods.EnsureLoaded(); NativeMethods.yartty_play_stop(); }

    // ---- helpers

    static byte[] Asciiz(string s)
    {
        // non-ASCII (and NUL) characters are left out: ITA2 cannot send them anyway
        var b = new List<byte>(s.Length + 1);
        foreach (char c in s) if (c > 0 && c < 128) b.Add((byte)c);
        b.Add(0);
        return b.ToArray();
    }

    static byte[] Utf8z(string s)
    {
        int n = Encoding.UTF8.GetByteCount(s);
        var b = new byte[n + 1];
        Encoding.UTF8.GetBytes(s, 0, s.Length, b, 0);
        return b;
    }

    static unsafe string Utf8(byte* p)
    {
        int n = 0;
        while (p[n] != 0) n++;
        return Encoding.UTF8.GetString(p, n);
    }

    public void Dispose()
    {
        IntPtr h;
        // distrutto sotto il lucchetto: nessun'altra chiamata protetta può usare l'handle a metà
        lock (_gate) { h = _h; _h = IntPtr.Zero; if (h != IntPtr.Zero) NativeMethods.yartty_destroy(h); }
        GC.SuppressFinalize(this);
    }

    ~RttyEngine()
    {
        if (_h != IntPtr.Zero) NativeMethods.yartty_destroy(_h);
    }
}
