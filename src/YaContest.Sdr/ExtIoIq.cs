// YA-CONTEST — GPL-3.0-or-later
// I/Q da una DLL ExtIO (l'interfaccia di Winrad e HDSDR: Perseus, RTL-SDR, Airspy, Elad, Afedri…). La DLL è dell'utente e
// non è inclusa. Gira in un processo a parte (native/extio: yaextio32.exe o yaextio64.exe secondo la DLL), perché quasi
// tutte sono a 32 bit; qui arrivano i campioni già in virgola mobile. Solo Windows.
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace YaContest.Sdr;

public sealed class ExtIoIq : IIqSource
{
    const uint Magic = 0x4F495859;
    readonly Process _p;
    readonly TaskCompletionSource<string> _ready = new(TaskCreationOptions.RunContinuationsAsynchronously);
    double _center, _rate;
    float[] _i = Array.Empty<float>(), _q = Array.Empty<float>();
    volatile bool _closing;

    public double SampleRate => Volatile.Read(ref _rate);
    public double CenterHz => Volatile.Read(ref _center);
    /// <summary>Nome del ricevitore dato dalla DLL.</summary>
    public string Name { get; private set; } = "";
    public string Status { get; private set; } = "";
    public event Action<float[], float[], int>? Samples;
    public event Action<string>? StatusChanged;

    /// <summary>True se la DLL è a 64 bit, false a 32, null se non è una DLL di Windows per PC.</summary>
    public static bool? Is64Bit(string dll)
    {
        try
        {
            using var f = File.OpenRead(dll); using var r = new BinaryReader(f);
            if (r.ReadUInt16() != 0x5A4D) return null;
            f.Position = 0x3C; f.Position = r.ReadInt32();
            if (r.ReadUInt32() != 0x4550) return null;
            return r.ReadUInt16() switch { 0x8664 => true, 0x014C => false, _ => null };
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException) { return null; }
    }

    /// <summary>Il programma che ospita la DLL, accanto a YA-CONTEST (o in YA_EXTIO_HOST per le prove).</summary>
    public static string HostPath(bool x64) =>
        Path.Combine(Environment.GetEnvironmentVariable("YA_EXTIO_HOST") is { Length: > 0 } d ? d : AppContext.BaseDirectory, x64 ? "yaextio64.exe" : "yaextio32.exe");

    ExtIoIq(Process p, double center, double rate) { _p = p; _center = center; _rate = rate; }

    /// <summary>
    /// Avvia la DLL e aspetta che il ricevitore parta (al massimo 20 s: alcune caricano il firmware). Errori in italiano.
    /// </summary>
    /// <param name="fallbackRate">campioni/s da usare se la DLL non li comunica</param>
    /// <param name="showGui">mostra la finestra della DLL (guadagno, antenna, campionamento)</param>
    /// <param name="settingsFile">dove si ricordano le impostazioni della DLL</param>
    public static ExtIoIq Open(string dll, double centerHz, double fallbackRate, bool showGui, string? settingsFile)
    {
        if (!OperatingSystem.IsWindows()) throw new InvalidOperationException("le DLL ExtIO funzionano solo su Windows");
        dll = (dll ?? "").Trim().Trim('"');
        if (dll.Length == 0) throw new InvalidOperationException("scegli la DLL ExtIO del tuo ricevitore in Impostazioni › Radio, keyer e audio › Panadapter");
        if (!File.Exists(dll)) throw new InvalidOperationException($"DLL ExtIO non trovata: {dll}");
        dll = Path.GetFullPath(dll);
        if (Is64Bit(dll) is not bool x64) throw new InvalidOperationException($"{Path.GetFileName(dll)} non è una DLL di Windows");
        if (x64 && !Environment.Is64BitOperatingSystem) throw new InvalidOperationException("la DLL è a 64 bit e questo Windows è a 32 bit");
        var host = HostPath(x64);
        if (!File.Exists(host)) throw new InvalidOperationException($"manca {Path.GetFileName(host)} nella cartella di YA-CONTEST");
        var psi = new ProcessStartInfo(host) { UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true, CreateNoWindow = true };
        foreach (var a in new[] { dll, ((long)centerHz).ToString(CultureInfo.InvariantCulture), ((long)fallbackRate).ToString(CultureInfo.InvariantCulture), showGui ? "1" : "0", settingsFile ?? "" })
            psi.ArgumentList.Add(a);
        var s = new ExtIoIq(Process.Start(psi) ?? throw new InvalidOperationException("il programma delle DLL ExtIO non parte"), centerHz, fallbackRate);
        new Thread(s.ReadLoop) { IsBackground = true, Name = "ExtIO I/Q", Priority = ThreadPriority.AboveNormal }.Start();
        try
        {
            if (!s._ready.Task.Wait(20000)) throw new InvalidOperationException("la DLL ExtIO non risponde");
            s.Name = s._ready.Task.Result;
            return s;
        }
        catch (AggregateException e) { s.Dispose(); throw e.InnerException ?? e; }
        catch { s.Dispose(); throw; }
    }

    void SetStatus(string s) { if (s == Status) return; Status = s; try { StatusChanged?.Invoke(s); } catch { } }

    void ReadLoop()
    {
        var st = _p.StandardOutput.BaseStream;
        var h = new byte[12]; var d = new byte[1 << 16];
        try
        {
            while (Fill(st, h, 12))
            {
                if (BitConverter.ToUInt32(h, 0) != Magic) throw new IOException("dati non validi");
                uint type = BitConverter.ToUInt32(h, 4); int n = (int)BitConverter.ToUInt32(h, 8);
                if (n < 0 || n > 1 << 26) throw new IOException("dati non validi");
                if (d.Length < n) d = new byte[n];
                if (!Fill(st, d, n)) break;
                switch (type)
                {
                    case 1:
                        int m = n / 8;
                        if (_i.Length < m) { _i = new float[m]; _q = new float[m]; }
                        var f = MemoryMarshal.Cast<byte, float>(d.AsSpan(0, m * 8));
                        for (int k = 0; k < m; k++) { _i[k] = f[2 * k]; _q[k] = f[2 * k + 1]; }
                        if (m > 0) try { Samples?.Invoke(_i, _q, m); } catch { }
                        break;
                    case 2: Volatile.Write(ref _center, BitConverter.ToInt64(d, 0)); break;
                    case 3: Volatile.Write(ref _rate, BitConverter.ToDouble(d, 0)); break;
                    case 4: SetStatus(Encoding.UTF8.GetString(d, 0, n)); break;
                    case 5: var msg = Encoding.UTF8.GetString(d, 0, n); if (!_ready.TrySetException(new InvalidOperationException(msg))) SetStatus(msg); break;
                    case 6: _ready.TrySetResult(Encoding.UTF8.GetString(d, 0, n).Trim()); break;
                }
            }
        }
        catch (Exception) { }
        _ready.TrySetException(new InvalidOperationException("la DLL ExtIO si è chiusa da sola"));
        if (!_closing) SetStatus("la DLL ExtIO si è chiusa: riapri il panadapter");
    }

    static bool Fill(Stream s, byte[] b, int n)
    {
        for (int o = 0; o < n;) { int r = s.Read(b, o, n - o); if (r <= 0) return false; o += r; }
        return true;
    }

    bool Command(string c)
    {
        try { lock (_p) { _p.StandardInput.Write(c + "\n"); _p.StandardInput.Flush(); } return true; }
        catch (Exception e) when (e is IOException or InvalidOperationException or ObjectDisposedException) { return false; }
    }

    /// <summary>Chiede il nuovo centro; quello vero (la DLL può arrotondare o rifiutare) torna subito dopo.</summary>
    public bool SetCenterHz(double hz)
    {
        if (!Command("lo " + ((long)Math.Round(hz)).ToString(CultureInfo.InvariantCulture))) return false;
        Volatile.Write(ref _center, Math.Round(hz));
        return true;
    }

    /// <summary>Mostra o nasconde la finestra della DLL.</summary>
    public void ShowGui(bool on) => Command(on ? "gui 1" : "gui 0");

    public void Dispose()
    {
        if (_closing) return;
        _closing = true;
        Command("quit");
        try { _p.StandardInput.Close(); } catch { }
        try { if (!_p.WaitForExit(4000)) _p.Kill(); } catch { }
        _p.Dispose();
    }
}

/// <summary>
/// Sorgente I/Q che si apre in un altro thread: una DLL ExtIO può metterci molti secondi (firmware, finestre sue) e il
/// programma non deve fermarsi. Fino ad allora non arrivano campioni; se non parte, il motivo è in <see cref="Status"/>.
/// </summary>
public sealed class BackgroundIqSource : IIqSource
{
    readonly object _lk = new();
    IIqSource? _in; bool _closed;
    double _center; readonly double _rate;

    public double SampleRate => _in?.SampleRate ?? _rate;
    public double CenterHz => _in?.CenterHz ?? Volatile.Read(ref _center);
    public string Status { get; private set; } = "";
    /// <summary>Aperta (true) o non riuscita (false); null = si sta aprendo.</summary>
    public bool? Opened { get; private set; }
    public event Action<float[], float[], int>? Samples;
    public event Action<string>? StatusChanged;

    public BackgroundIqSource(double centerHz, double rate, Func<double, Action<string>, IIqSource> open)
    {
        _center = centerHz; _rate = rate; Status = "apro il ricevitore…";
        _ = Task.Run(() =>
        {
            try
            {
                double c = CenterHz;
                var s = open(c, Set);
                lock (_lk)
                {
                    if (_closed) { s.Dispose(); return; }
                    s.Samples += (i, q, n) => { if (!_closed) Samples?.Invoke(i, q, n); };
                    double now = Volatile.Read(ref _center);
                    _in = s; Opened = true;
                    if (Math.Abs(now - c) > 1) s.SetCenterHz(now);   // la radio si è spostata nel frattempo
                }
            }
            catch (Exception e) { Opened = false; Set(e.Message); }
        });
    }

    void Set(string s) { Status = s; if (!_closed) try { StatusChanged?.Invoke(s); } catch { } }

    public bool SetCenterHz(double hz)
    {
        lock (_lk) { Volatile.Write(ref _center, hz); return _in?.SetCenterHz(hz) ?? true; }
    }

    public void Dispose()
    {
        IIqSource? s;
        lock (_lk) { if (_closed) return; _closed = true; s = _in; }
        if (s != null) Task.Run(s.Dispose).Wait(6000);
    }
}
