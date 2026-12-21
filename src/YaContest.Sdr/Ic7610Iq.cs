// YA-CONTEST — GPL-3.0-or-later
// IC-7610: uscita I/Q della porta USB 3 posteriore come sorgente del panadapter e dello skimmer (accanto a SDRplay).
// Fatti del protocollo presi come riferimento da ic7610ftdi di Christoph Berg DF7CB (MIT,
// https://github.com/df7cb/ic7610ftdi): la porta USB 3 è un FTDI FT60x «IC-7610 SuperSpeed-FIFO Bridge» (VID/PID
// 0C26:0029) letto con la libreria D3XX; comandi CI-V sul tubo 0x02, risposte sul 0x82, trama FE FE 98 E0 … FD
// riempita con 0xFF fino a un multiplo di 4 byte; 1A 0B 01 accende l'uscita I/Q, 1A 0B 00 la spegne (risposta FB = OK);
// I/Q sul tubo 0x84: int16 little-endian I,Q alternati a 1.920.000 campioni/s (circa ±960 kHz).
// Da verificare alla prima prova con la radio: dove sta il centro (ricevitore MAIN o SUB, frequenza del VFO mostrata:
// qui il centro è la frequenza della radio letta via CAT più uno spostamento impostabile) e se lo spettro è invertito.
namespace YaContest.Sdr;

/// <summary>Errore dell'IC-7610 con il motivo per l'operatore (in italiano).</summary>
public sealed class Ic7610Exception : Exception
{
    public Ic7610Problem Problem { get; }
    public Ic7610Exception(Ic7610Problem p, string msg) : base(msg) { Problem = p; }
}

public enum Ic7610Problem { LibraryMissing, DeviceNotFound, AlreadyOpen, AccessDenied, OpenFailed, Rejected, Io }

/// <summary>
/// Sorgente I/Q dell'IC-7610. <see cref="Start"/> carica la libreria (se manca: eccezione subito) e avvia un thread
/// che apre la radio, accende l'I/Q e legge i campioni; se la radio non c'è o si scollega, lo dice in
/// <see cref="StatusChanged"/> e riprova ogni <see cref="RetrySeconds"/> secondi. <see cref="Stop"/> spegne sempre l'I/Q
/// (1A 0B 00) prima di chiudere. Il centro lo decide la radio: il programma lo comunica con <see cref="SetCenterHz"/>.
/// </summary>
public sealed class Ic7610Iq : IIqSource
{
    public const double Rate = 1_920_000;
    public const uint DeviceId = 0x0C260029;
    public const string DeviceDescription = "IC-7610 SuperSpeed-FIFO Bridge";
    internal const byte PipeCmdOut = 0x02, PipeCmdIn = 0x82, PipeIq = 0x84;
    internal const int ReadBytes = 256 * 1024;      // multiplo di 4 (≈ 34 ms di I/Q)

    readonly Func<ID3xx> _lib;
    ID3xx? _d3xx;
    IFtDevice? _dev;
    readonly object _devLock = new();
    Thread? _thread;
    volatile bool _stop;
    readonly ManualResetEventSlim _wake = new(false);
    double _center;
    readonly byte[] _carry = new byte[4]; int _carryN;
    float[] _i = Array.Empty<float>(), _q = Array.Empty<float>();

    public double SampleRate => Rate;
    public double CenterHz => Volatile.Read(ref _center);
    /// <summary>Spettro invertito (si scambia il segno di Q): da provare con la radio, di serie spento.</summary>
    public volatile bool Invert;
    public int RetrySeconds { get; set; } = 3;
    /// <summary>I campioni arrivano (radio aperta e I/Q acceso).</summary>
    public bool Streaming { get; private set; }
    public string Status { get; private set; } = "spento";
    public string Serial { get; private set; } = "";
    public string LibraryName => _d3xx?.Name ?? "";
    public long BytesRead { get; private set; }
    public event Action<float[], float[], int>? Samples;
    /// <summary>Stato cambiato (thread di lettura): testo per l'operatore.</summary>
    public event Action<string>? StatusChanged;

    /// <param name="library">Fabbrica della libreria D3XX: la vera (<see cref="D3xxNative"/>) o il simulatore.</param>
    public Ic7610Iq(Func<ID3xx> library, bool invert = false) { _lib = library; Invert = invert; }

    /// <summary>Libreria D3XX vera, dal percorso indicato o da quelli standard.</summary>
    public static Func<ID3xx> NativeLibraryLoader(string? path) => () =>
        D3xxNative.TryLoad(path, out var err) ?? throw new Ic7610Exception(Ic7610Problem.LibraryMissing, err);

    public bool SetCenterHz(double hz) { Volatile.Write(ref _center, hz); return true; }

    /// <summary>Carica la libreria (errore subito se manca) e avvia il thread di lettura.</summary>
    public void Start()
    {
        if (_thread != null) return;
        _d3xx = _lib();
        _stop = false; _wake.Reset();
        _thread = new Thread(Loop) { IsBackground = true, Name = "IC-7610 I/Q", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    void SetStatus(string s, bool streaming)
    {
        Streaming = streaming;
        if (s == Status) return;
        Status = s;
        try { StatusChanged?.Invoke(s); } catch { }
    }

    void Loop()
    {
        var buf = new byte[ReadBytes];
        int timeouts = 0;
        while (!_stop)
        {
            IFtDevice? dev;
            lock (_devLock) dev = _dev;
            if (dev == null)
            {
                try { Connect(); timeouts = 0; SetStatus($"I/Q acceso ({Rate / 1e6:0.00} MS/s)" + (Serial.Length > 0 ? " · n. " + Serial : ""), true); }
                catch (Ic7610Exception e) { SetStatus(e.Message + $" · riprovo fra {RetrySeconds} s", false); Disconnect(false); _wake.Wait(TimeSpan.FromSeconds(RetrySeconds)); }
                catch (Exception e) { SetStatus("errore: " + e.Message + $" · riprovo fra {RetrySeconds} s", false); Disconnect(false); _wake.Wait(TimeSpan.FromSeconds(RetrySeconds)); }
                continue;
            }
            int rc, got;
            try { rc = dev.ReadPipe(PipeIq, buf, buf.Length, out got, 1000); }
            catch (Exception) { rc = FtStatus.IoError; got = 0; }
            if (_stop) break;
            if (rc == FtStatus.Ok || rc == FtStatus.Timeout && got > 0)
            {
                timeouts = 0;
                if (got > 0) { BytesRead += got; Deliver(buf, got); }
                if (!Streaming) SetStatus($"I/Q acceso ({Rate / 1e6:0.00} MS/s)", true);
                continue;
            }
            if (rc == FtStatus.Timeout)
            {
                // D3XX su Windows: dopo un timeout il tubo va ripulito con FT_AbortPipe prima di rileggere
                if (OperatingSystem.IsWindows()) try { dev.AbortPipe(PipeIq); } catch { }
                // nessun dato: dopo 3 s si prova a riaccendere l'I/Q (la radio può averlo spento)
                if (++timeouts % 3 == 0)
                {
                    SetStatus("nessun dato I/Q dalla radio: riaccendo l'uscita I/Q", false);
                    try { Command(dev, 0x1A, 0x0B, 0x01); } catch { }
                }
                continue;
            }
            SetStatus($"radio scollegata o errore USB ({FtStatus.Text(rc)}): riprovo fra {RetrySeconds} s (cavo USB 3 diretto, senza hub; se serve ricollega il cavo o spegni e riaccendi la radio)", false);
            Disconnect(true);
            _wake.Wait(TimeSpan.FromSeconds(RetrySeconds));
        }
        Disconnect(true);
        SetStatus("spento", false);
    }

    void Connect()
    {
        var lib = _d3xx ?? throw new Ic7610Exception(Ic7610Problem.LibraryMissing, "libreria D3XX non caricata");
        int rc = lib.ListDevices(out var list);
        if (rc != FtStatus.Ok) throw new Ic7610Exception(Ic7610Problem.Io, "elenco dei dispositivi USB 3 non riuscito (" + FtStatus.Text(rc) + ")");
        var node = list.FirstOrDefault(d => d.Id == DeviceId) ?? list.FirstOrDefault(d => d.Description.Contains("IC-7610", StringComparison.OrdinalIgnoreCase));
        if (node == null)
            throw new Ic7610Exception(Ic7610Problem.DeviceNotFound,
                "IC-7610 non trovato sulla porta USB 3: collega la presa USB 3 posteriore della radio con un buon cavo USB 3 direttamente al PC (senza hub); se sparisce, ricollega il cavo o spegni e riaccendi la radio");
        if (node.Opened)
            throw new Ic7610Exception(Ic7610Problem.AlreadyOpen, "la porta I/Q dell'IC-7610 è già aperta da un altro programma (HDSDR o simili): chiudilo");
        rc = lib.Open(node, out var dev);
        if (rc != FtStatus.Ok || dev == null)
        {
            if (!OperatingSystem.IsWindows())
                throw new Ic7610Exception(Ic7610Problem.AccessDenied,
                    $"IC-7610 trovato ma non si apre ({FtStatus.Text(rc)}): su Linux di solito mancano i permessi sul dispositivo USB 0c26:0029 (regola udev, vedi il manuale)");
            throw new Ic7610Exception(Ic7610Problem.OpenFailed, $"IC-7610 trovato ma non si apre ({FtStatus.Text(rc)}): controlla il driver D3XX di FTDI e che nessun altro programma lo usi");
        }
        Serial = node.Serial;
        dev.SetPipeTimeout(PipeCmdOut, 500);
        dev.SetPipeTimeout(PipeCmdIn, 300);
        dev.SetPipeTimeout(PipeIq, 1000);
        lock (_devLock) _dev = dev;
        _carryN = 0;
        var reply = Command(dev, 0x1A, 0x0B, 0x01);
        if (reply == CivReply.Ng) throw new Ic7610Exception(Ic7610Problem.Rejected, "la radio ha rifiutato l'accensione dell'uscita I/Q (risposta NG)");
        // nessuna risposta: si prova lo stesso a leggere (se i dati non arrivano, il ciclo riprova)
    }

    void Disconnect(bool sendDisable)
    {
        IFtDevice? dev;
        lock (_devLock) { dev = _dev; _dev = null; }
        if (dev == null) return;
        try { dev.AbortPipe(PipeIq); } catch { }
        if (sendDisable) try { Command(dev, 0x1A, 0x0B, 0x00); } catch { }
        try { dev.AbortPipe(PipeCmdOut); dev.AbortPipe(PipeCmdIn); } catch { }
        try { dev.Dispose(); } catch { }
        Streaming = false;
    }

    public enum CivReply { None, Ok, Ng, Other }

    /// <summary>Manda un comando CI-V e legge la risposta (FB = OK, FA = NG).</summary>
    static CivReply Command(IFtDevice dev, params byte[] body)
    {
        var f = CivFrame(body);
        int rc = dev.WritePipe(PipeCmdOut, f, f.Length, out int w, 500);
        if (rc != FtStatus.Ok || w != f.Length) throw new Ic7610Exception(Ic7610Problem.Io, "comando CI-V non inviato (" + FtStatus.Text(rc) + ")");
        var buf = new byte[4096];
        // libftd3xx ≥ 1.1 su Linux riempie il buffer o aspetta il timeout: un timeout con dati arrivati va bene (come in ic7610ftdi)
        rc = dev.ReadPipe(PipeCmdIn, buf, buf.Length, out int got, 300);
        if (rc != FtStatus.Ok && !(rc == FtStatus.Timeout && got > 0)) { try { dev.AbortPipe(PipeCmdIn); } catch { } return CivReply.None; }
        return ParseReply(buf, got);
    }

    /// <summary>Trama CI-V verso la radio: FE FE 98 E0 corpo FD, poi 0xFF fino a un multiplo di 4 byte.</summary>
    public static byte[] CivFrame(params byte[] body)
    {
        var l = new List<byte> { 0xFE, 0xFE, 0x98, 0xE0 };
        l.AddRange(body);
        l.Add(0xFD);
        while (l.Count % 4 != 0) l.Add(0xFF);
        return l.ToArray();
    }

    /// <summary>Esito della risposta della radio (FE FE E0 98 … FD): FB = OK, FA = NG; le trame non per noi si saltano.</summary>
    public static CivReply ParseReply(byte[] b, int n)
    {
        var res = CivReply.None;
        for (int k = 0; k + 5 < n; k++)
        {
            if (b[k] != 0xFE || b[k + 1] != 0xFE) continue;
            if (b[k + 2] != 0xE0 || b[k + 3] != 0x98) continue;   // destinatario: il PC; mittente: la radio
            byte c = b[k + 4];
            if (c == 0xFB) return CivReply.Ok;
            if (c == 0xFA) return CivReply.Ng;
            res = CivReply.Other;
        }
        return res;
    }

    void Deliver(byte[] buf, int got)
    {
        int need = (_carryN + got) / 4;
        if (_i.Length < need) { _i = new float[Math.Max(need, ReadBytes / 4)]; _q = new float[_i.Length]; }
        int n = ConvertInterleaved(buf, got, _carry, ref _carryN, _i, _q, Invert);
        if (n > 0) try { Samples?.Invoke(_i, _q, n); } catch { }
    }

    /// <summary>
    /// int16 LE I,Q alternati → float (−1..1). I byte di un campione spezzato fra due letture restano in
    /// <paramref name="carry"/>. Con <paramref name="invert"/> si cambia il segno di Q (spettro specchiato sul centro).
    /// </summary>
    public static int ConvertInterleaved(byte[] buf, int len, byte[] carry, ref int carryN, float[] i, float[] q, bool invert)
    {
        int n = 0, k = 0;
        const float S = 1f / 32768f;
        float qs = invert ? -S : S;
        if (carryN > 0)
        {
            while (carryN < 4 && k < len) carry[carryN++] = buf[k++];
            if (carryN < 4) return 0;
            i[n] = (short)(carry[0] | carry[1] << 8) * S; q[n] = (short)(carry[2] | carry[3] << 8) * qs; n++;
            carryN = 0;
        }
        for (; k + 3 < len; k += 4, n++)
        {
            i[n] = (short)(buf[k] | buf[k + 1] << 8) * S;
            q[n] = (short)(buf[k + 2] | buf[k + 3] << 8) * qs;
        }
        while (k < len) carry[carryN++] = buf[k++];
        return n;
    }

    /// <summary>Ferma la lettura: spegne l'I/Q della radio (1A 0B 00) e chiude il dispositivo.</summary>
    public void Stop()
    {
        var t = _thread;
        if (t == null) return;
        _stop = true; _wake.Set();
        IFtDevice? dev;
        lock (_devLock) dev = _dev;
        try { dev?.AbortPipe(PipeIq); } catch { }   // sblocca la lettura in corso
        if (!t.Join(TimeSpan.FromSeconds(4))) Disconnect(true);   // il thread non risponde: si chiude da qui
        _thread = null;
    }

    public void Dispose() => Stop();
}
