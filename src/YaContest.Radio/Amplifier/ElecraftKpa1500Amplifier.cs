// YA-CONTEST — GPL-3.0-or-later
// Elecraft KPA1500: lettura dello stato e comandi dal PC, via USB "Host PC" oppure via rete (TCP 1500).
//
// PROTOCOLLO (fonte ufficiale Elecraft: "KPA1500 Programming Reference", firmware 03.02, rev. 5/5/2024,
// https://ftp.elecraft.com/KPA1500/Manuals%20Downloads/archive/KPA1500ProgrammingReferenceV3.pdf).
//  - USB "Host PC" (seriale virtuale): 4800 … 230400 baud, 8N1, senza controllo di flusso; si cambia col menu
//    SERIAL SPEED HOST o con ^BRP. Server TCP sulla porta 1500 (cambiabile con ^CP) con gli stessi comandi; un
//    solo client TCP alla volta (più USB e UDP insieme). Bisogna aspettare la risposta prima del comando successivo.
//  - Comandi "^XX…;" come il KPA500; i SET di solito non rispondono, il GET si usa per verificare.
//  - Usati qui: ^OSx; (0 standby, 1 operate; ^OS1 azzera anche i guasti tranne la temperatura) · ^BNbb;
//    (00 = 160 m … 10 = 6 m) · ^WSwwww swr; (es. "^WS1204 014;" = 1204 W, ROS 1,4) · ^PWRnnnn; (riflessa, W) ·
//    ^PWInnnn; (ingresso, W) · ^TMxxx; (°C) · ^VIvvv iii; (es. "^VI513 061;" = 51,3 V e 61 A: tensione in decimi,
//    corrente in ampere interi, diverso dal KPA500) · ^FLhh; (guasto in esadecimale) e ^FLC; (azzera) ·
//    ^FRfffff; (frequenza in kHz per le memorie dell'accordatore) · ^FT; (accordo) · ^TP; (accordo in corso) ·
//    ^ANa; (antenna) · ^ON1; / ^ON0; (accensione/spegnimento; da spento mandare prima qualche ';' per svegliarlo).
//  - Codici dei guasti (^FL, tabella del documento): 10 watchdog, 20 corrente PA, 40 temperatura, 60 ingresso,
//    61 guadagno basso, 70 frequenza non valida, 80-85 alimentazioni, 90 riflessa, 91 ROS altissimo, 92 nessun
//    accordo, B0 dissipazione, C0 potenza diretta, C1 potenza eccessiva per l'accordo, F0 guadagno alto.
// NON PROVATO SU UN AMPLIFICATORE VERO: le prove usano gli esempi del documento.
using System.Globalization;
using System.Text;
using YaContest.Radio.Ports;
using YaContest.Radio.Rotators;

namespace YaContest.Radio.Amplifier;

/// <summary>Impostazioni del collegamento con un KPA1500.</summary>
public sealed record ElecraftKpa1500Settings
{
    public int PollMs { get; init; } = 250;
    public int ReplyTimeoutMs { get; init; } = 500;
    public int MaxMissedReplies { get; init; } = 3;
    public int ReconnectDelayMs { get; init; } = 3000;
    /// <summary>Legge anche potenza d'ingresso e stato dell'accordatore a ogni giro (due domande in più).</summary>
    public bool PollExtended { get; init; } = true;
}

/// <summary>Stato letto da un KPA1500 (stessa forma degli altri amplificatori).</summary>
public sealed record ElecraftKpa1500Status
{
    public string Model { get; init; } = "Elecraft KPA1500";
    public bool Operate { get; init; }
    /// <summary>Dedotto dalla potenza d'uscita.</summary>
    public bool Transmitting { get; init; }
    public string Band { get; init; } = "";
    public double? ForwardW { get; init; }
    public double? ReflectedW { get; init; }
    public double? Swr { get; init; }
    public double? TemperatureC { get; init; }
    public double? VoltageV { get; init; }
    public double? CurrentA { get; init; }
    public int FaultCode { get; init; }
    public string Fault { get; init; } = "";
    public string Warning { get; init; } = "";
    // --- proprie del KPA1500
    public int BandIndex { get; init; } = -1;
    public double? InputW { get; init; }
    public bool Tuning { get; init; }
    public string Firmware { get; init; } = "";
    public string Serial { get; init; } = "";
}

/// <summary>Comandi e risposte del KPA1500.</summary>
public static class ElecraftKpa1500Protocol
{
    public static readonly string[] Bands = { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10", "6" };

    public static string SetOperate(bool on) => on ? "^OS1;" : "^OS0;";
    public static string SetBand(int idx) => $"^BN{idx:00};";
    public static string SetFrequencyKhz(double khz) => $"^FR{(int)Math.Round(Math.Clamp(khz, 0, 99999)):00000};";
    public static string SelectAntenna(int n) => n is >= 1 and <= 9 ? $"^AN{n};" : $"^AN{Math.Clamp(n, 1, 32):00};";
    public const string ClearFault = "^FLC;", StartTune = "^FT;", PowerOff = "^ON0;", Null = ";";
    /// <summary>Accensione: qualche ';' per svegliare il microcontrollore e poi ^ON1;.</summary>
    public const string WakeAndPowerOn = ";;;^ON1;";

    static int? Int(string s) => int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : null;

    public static string? Body(string reply, string prefix)
    {
        reply = reply.Trim();
        if (!reply.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !reply.EndsWith(";")) return null;
        return reply.Substring(prefix.Length, reply.Length - prefix.Length - 1);
    }

    public static int? ParseInt(string reply, string prefix) => Body(reply, prefix) is string b ? Int(b) : null;

    /// <summary>^WSwwww swr; → watt e ROS in decimi (null quando è 0).</summary>
    public static (double W, double? Swr)? ParseWs(string reply)
    {
        var b = Body(reply, "^WS"); if (b == null) return null;
        var p = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 2 || Int(p[0]) is not int w || Int(p[1]) is not int s) return null;
        return (w, s == 0 ? null : s / 10.0);
    }

    /// <summary>^VIvvv iii; → volt (decimi) e ampere (interi).</summary>
    public static (double V, double A)? ParseVi(string reply)
    {
        var b = Body(reply, "^VI"); if (b == null) return null;
        var p = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 2 || Int(p[0]) is not int v || Int(p[1]) is not int a) return null;
        return (v / 10.0, a);
    }

    /// <summary>^FLhh; → codice (esadecimale).</summary>
    public static int? ParseFault(string reply)
        => Body(reply, "^FL") is string b && int.TryParse(b.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v) ? v : null;

    static readonly Dictionary<int, string> Faults = new()
    {
        [0x10] = "riavvio del watchdog",
        [0x20] = "corrente dei finali troppo alta",
        [0x40] = "temperatura troppo alta (si azzera raffreddandosi)",
        [0x60] = "potenza d'ingresso troppo alta",
        [0x61] = "guadagno troppo basso",
        [0x70] = "frequenza non valida (fuori banda radioamatoriale)",
        [0x80] = "alimentazione 50 V fuori tolleranza",
        [0x81] = "alimentazione 5 V fuori tolleranza",
        [0x82] = "alimentazione 10 V fuori tolleranza",
        [0x83] = "alimentazione 12 V fuori tolleranza",
        [0x84] = "alimentazione -12 V fuori tolleranza",
        [0x85] = "alimentazioni 5 V / 400 V della scheda filtri assenti",
        [0x90] = "potenza riflessa troppo alta",
        [0x91] = "ROS altissimo (antenna scollegata?)",
        [0x92] = "l'accordatore non trova un accordo sotto il ROS massimo",
        [0xB0] = "dissipazione dei finali troppo alta",
        [0xC0] = "potenza diretta troppo alta",
        [0xC1] = "potenza diretta troppo alta per questo accordo dell'ATU",
        [0xF0] = "guadagno troppo alto",
    };

    public static string FaultItalian(int code) => code == 0 ? "" : Faults.TryGetValue(code, out var t) ? t : $"guasto 0x{code:X2} sconosciuto";

    public static int BandIndexOf(string band)
    {
        var n = band.Trim().ToLowerInvariant();
        if (n.EndsWith("m")) n = n[..^1];
        if (double.TryParse(n, NumberStyles.Float, CultureInfo.InvariantCulture, out var khz) && khz > 1000)
            n = YaContest.Core.Model.Band.FromKHz(khz)?.Name ?? "";
        return Array.IndexOf(Bands, n);
    }
}

/// <summary>
/// Elecraft KPA1500 su USB (seriale) o TCP. Thread in sottofondo con lettura periodica e ricollegamento automatico;
/// gli eventi arrivano da quel thread.
/// </summary>
public sealed class ElecraftKpa1500Amplifier : IDisposable
{
    /// <summary>38400 8N1 (verificare il menu SERIAL SPEED HOST: il KPA1500 accetta da 4800 a 230400).</summary>
    public static SerialSettings DefaultSerial => new(38400);
    public const int DefaultTcpPort = 1500;

    readonly SharedPort _port;
    readonly bool _release;
    readonly Worker _w;
    volatile bool _portFaulted;
    bool _triedOnce;
    PortLink? _link;
    int _misses;
    bool _again;
    string _fw = "", _sn = "";

    public ElecraftKpa1500Amplifier(SharedPort port, ElecraftKpa1500Settings? settings = null, bool releasePortOnDispose = true)
    {
        _port = port; _release = releasePortOnDispose;
        Settings = settings ?? new ElecraftKpa1500Settings();
        _w = new Worker(this, "KPA1500 " + port.Name) { PollIntervalMs = Settings.PollMs, ReconnectDelayMs = Settings.ReconnectDelayMs };
        _w.StatusChanged += (s, e) => { try { ConnectionChanged?.Invoke(s, e); } catch { } };
        _port.Faulted += OnPortFaulted;
    }

    public static ElecraftKpa1500Amplifier OverSerial(string portName, SerialSettings? serial = null, ElecraftKpa1500Settings? settings = null)
        => new(SerialPortManager.Default.Acquire(portName, serial ?? DefaultSerial), settings);

    public static ElecraftKpa1500Amplifier OverTcp(string host, int tcpPort = DefaultTcpPort, ElecraftKpa1500Settings? settings = null)
        => new(SerialPortManager.Default.Acquire($"{host}:{tcpPort}", () => new TcpPortTransport(host, tcpPort)), settings);

    public ElecraftKpa1500Settings Settings { get; }
    public string Name => "Elecraft KPA1500 (" + _port.Name + ")";
    public SharedPort Port => _port;
    public DeviceStatus Connection => _w.Status;
    public string LastError => _w.LastError;
    public ElecraftKpa1500Status Current { get; private set; } = new();
    public bool CanSetBand => true;
    public bool CanResetFault => true;
    public Action<string>? Trace { get => _w.Trace; set => _w.Trace = value; }

    public event Action<ElecraftKpa1500Status>? StatusChanged;
    public event Action<string>? Fault;
    public event Action<DeviceStatus, string>? ConnectionChanged;

    public Task OpenAsync(CancellationToken ct = default) => _w.Start(ct);
    public void Close() => _w.Stop();

    public Task Operate() => _w.Run(() => { Send(ElecraftKpa1500Protocol.SetOperate(true)); PollAll(true); });
    public Task Standby() => _w.Run(() => { Send(ElecraftKpa1500Protocol.SetOperate(false)); PollAll(true); });
    public Task SetBand(string band) => _w.Run(() =>
    {
        int idx = ElecraftKpa1500Protocol.BandIndexOf(band);
        if (idx < 0) throw new ArgumentException($"banda non gestita dal KPA1500: {band}");
        Send(ElecraftKpa1500Protocol.SetBand(idx));
        PollAll(true);
    });
    /// <summary>Frequenza in kHz (^FR): sceglie banda e memoria dell'accordatore senza trasmettere.</summary>
    public Task SetBandKhz(double khz) => _w.Run(() =>
    {
        if (ElecraftKpa1500Protocol.BandIndexOf(khz.ToString(CultureInfo.InvariantCulture)) < 0) throw new ArgumentException($"frequenza fuori dalle bande del KPA1500: {khz} kHz");
        Send(ElecraftKpa1500Protocol.SetFrequencyKhz(khz));
        PollAll(true);
    });
    public Task ResetFault() => _w.Run(() => { Send(ElecraftKpa1500Protocol.ClearFault); PollAll(true); });
    public Task Tune() => _w.Run(() => Send(ElecraftKpa1500Protocol.StartTune));
    public Task SelectAntenna(int n) => _w.Run(() => Send(ElecraftKpa1500Protocol.SelectAntenna(n)));
    public Task PowerOff() => _w.Run(() => Send(ElecraftKpa1500Protocol.PowerOff));
    /// <summary>Sveglia e accende (^ON1;): funziona anche da scollegato, basta la porta aperta.</summary>
    public void PowerOn()
    {
        if (!_port.IsOpen) _port.Open();
        _port.Write(Encoding.ASCII.GetBytes(ElecraftKpa1500Protocol.WakeAndPowerOn));
    }
    public Task<string?> Command(string command, string? replyPrefix = null)
    {
        var t = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        _w.Run(() => t.TrySetResult(replyPrefix == null ? Send(command) : Query(command, replyPrefix)))
          .ContinueWith(x => { if (x.IsFaulted) t.TrySetException(x.Exception!.InnerExceptions); }, TaskScheduler.Default);
        return t.Task;
    }

    // ------------------------------------------------------------------ thread di lavoro

    void OnPortFaulted(string why) => _portFaulted = true;

    /// <summary>
    /// Apre la porta; a ogni nuovo tentativo (o se è caduta) la richiude e riapre, così un collegamento TCP chiuso
    /// dall'altra parte o un adattatore USB staccato e riattaccato ripartono puliti. Una porta usata anche da altre
    /// funzioni non viene richiusa.
    /// </summary>
    void EnsurePort()
    {
        bool cycle = _portFaulted || !_port.IsOpen || (_triedOnce && _port.RefCount <= 1);
        _triedOnce = true;
        if (!cycle) return;
        try { _port.Close(); } catch { }
        _portFaulted = false;
        _port.Open();
    }

    void DoConnect()
    {
        EnsurePort();
        _link?.Dispose();
        _link = new PortLink(_port) { Trace = Trace };
        _misses = 0; _again = true;   // dopo un ricollegamento lo stato si ridice anche se è uguale a prima
        _link.Discard();
        _link.Write(ElecraftKpa1500Protocol.Null);   // sveglia il microcontrollore se dorme
        if (Query("^OS;", "^OS") == null && Query("^OS;", "^OS") == null)
            throw new IOException($"{_port.Name}: il KPA1500 non risponde (spento dall'interruttore posteriore, velocità SERIAL SPEED HOST diversa, oppure c'è già un altro client TCP)");
        _fw = ElecraftKpa1500Protocol.Body(Query("^RVM;", "^RVM") ?? "", "^RVM") ?? "";
        _sn = ElecraftKpa1500Protocol.Body(Query("^SN;", "^SN") ?? "", "^SN") ?? "";
        PollAll(false);
    }

    void DoDisconnect() { try { _link?.Dispose(); } catch { } _link = null; }

    void DoPoll() => PollAll(true);

    string? Send(string cmd) { _link!.Write(cmd); return null; }

    string? Query(string cmd, string prefix)
    {
        var l = _link!;
        l.Discard();
        l.Write(cmd);
        var until = DateTime.UtcNow.AddMilliseconds(Settings.ReplyTimeoutMs);
        while (true)
        {
            int left = (int)(until - DateTime.UtcNow).TotalMilliseconds;
            if (left <= 0) return null;
            var r = l.ReadUntil((byte)';', left);
            if (r == null) return null;
            var s = Encoding.ASCII.GetString(r).Trim();
            if (s.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && s.EndsWith(";")
                && (s.Length == prefix.Length + 1 || !char.IsLetter(s[prefix.Length]) || prefix == "^FL")) return s;
        }
    }

    void PollAll(bool strict)
    {
        var os = Query("^OS;", "^OS");
        if (os == null)
        {
            if (strict && ++_misses >= Settings.MaxMissedReplies)
                throw new IOException($"{_port.Name}: il KPA1500 non risponde più ({_misses} richieste senza risposta)");
            return;
        }
        _misses = 0;
        var c = Current;
        int? opv = ElecraftKpa1500Protocol.ParseInt(os, "^OS");
        int? bn = Query("^BN;", "^BN") is string b ? ElecraftKpa1500Protocol.ParseInt(b, "^BN") : null;
        var ws = Query("^WS;", "^WS") is string w ? ElecraftKpa1500Protocol.ParseWs(w) : null;
        int? pr = Query("^PWR;", "^PWR") is string r ? ElecraftKpa1500Protocol.ParseInt(r, "^PWR") : null;
        int? tm = Query("^TM;", "^TM") is string t ? ElecraftKpa1500Protocol.ParseInt(t, "^TM") : null;
        var vi = Query("^VI;", "^VI") is string v ? ElecraftKpa1500Protocol.ParseVi(v) : null;
        int? fl = Query("^FL;", "^FL") is string f ? ElecraftKpa1500Protocol.ParseFault(f) : null;
        int? pin = null, tp = null;
        if (Settings.PollExtended)
        {
            pin = Query("^PWI;", "^PWI") is string i ? ElecraftKpa1500Protocol.ParseInt(i, "^PWI") : null;
            tp = Query("^TP;", "^TP") is string p ? ElecraftKpa1500Protocol.ParseInt(p, "^TP") : null;
        }

        int bandIdx = bn is int bi && bi >= 0 && bi < ElecraftKpa1500Protocol.Bands.Length ? bi : c.BandIndex;
        double? fwd = ws?.W ?? c.ForwardW, swr = ws != null ? ws.Value.Swr : c.Swr;
        double? refl = pr ?? c.ReflectedW;
        int fault = fl ?? c.FaultCode;
        Publish(c with
        {
            Operate = opv == 1,
            BandIndex = bandIdx,
            Band = bandIdx >= 0 ? ElecraftKpa1500Protocol.Bands[bandIdx] : "",
            ForwardW = fwd, Swr = swr, ReflectedW = refl,
            Transmitting = fwd > 0,
            TemperatureC = tm ?? c.TemperatureC,
            VoltageV = vi?.V ?? c.VoltageV, CurrentA = vi?.A ?? c.CurrentA,
            InputW = pin ?? c.InputW,
            Tuning = tp != null ? tp == 1 : c.Tuning,
            FaultCode = fault, Fault = ElecraftKpa1500Protocol.FaultItalian(fault),
            Firmware = _fw, Serial = _sn,
        });
    }

    void Publish(ElecraftKpa1500Status s)
    {
        var old = Current;
        if (s == old && !_again) return;
        _again = false; Current = s;
        try { StatusChanged?.Invoke(s); } catch { }
        if (s.Fault != "" && s.Fault != old.Fault) try { Fault?.Invoke(s.Fault); } catch { }
    }

    public void Dispose()
    {
        Close();
        _port.Faulted -= OnPortFaulted;
        DoDisconnect();
        if (_release) try { _port.Release(); } catch { }
    }

    sealed class Worker : DeviceWorker
    {
        readonly ElecraftKpa1500Amplifier _o;
        public Worker(ElecraftKpa1500Amplifier o, string name) : base(name) { _o = o; }
        public Task Start(CancellationToken ct) => StartWorkerAsync(ct);
        public void Stop() => StopWorker();
        public Task Run(Action a) => Enqueue(a);
        protected override void DoConnect() => _o.DoConnect();
        protected override void DoDisconnect() => _o.DoDisconnect();
        protected override void DoPoll() => _o.DoPoll();
    }
}
