// YA-CONTEST — GPL-3.0-or-later
// Elecraft KPA500: lettura dello stato e comandi dal PC.
//
// PROTOCOLLO (fonti ufficiali Elecraft: "KPA500 Programmer's Reference" Rev. A2,
// https://ftp.elecraft.com/KPA/Manuals%20Downloads/KPA500%20Programmers%20Ref.pdf, e "KPA500 Owner's Manual"
// Rev. E1, https://ftp.elecraft.com/KPA/Manuals%20Downloads/E740150%20KPA500%20Owner's%20Manual%20Rev%20E1.pdf,
// per i codici dei guasti e la velocità di serie).
//  - Porta RS232 "PC" (cavo KUSB): 38400 8N1 di serie (menu RS232 P: 4800, 9600, 19200, 38400). I comandi mandati
//    alla porta XCVR vengono ignorati.
//  - Comandi ASCII "^XX…;", maiuscole o minuscole; le risposte sono maiuscole. GET = solo le lettere e il ';',
//    risposta nello stesso formato del SET. Un ';' da solo torna indietro come eco: serve a vedere se c'è.
//  - Usati qui: ^OSn; (0 standby, 1 operate) · ^BNnn; (00 = 160 m … 10 = 6 m) · ^WSppp sss; (watt, ROS con la
//    virgola dopo la seconda cifra, 000 in ricezione) · ^TMnnn; (°C) · ^VIvvv iii; (volt e ampere, entrambi con
//    la virgola dopo la seconda cifra) · ^FLnn; (guasto, 00 = nessuno) e ^FLC; (azzera) · ^ON0; (spegne) ·
//    ^RVMnn.nn; (firmware) · ^SNnnnnn; (matricola). In modo bootloader "P" (maiuscola, senza ';') accende.
//  - Codici dei guasti (manuale, tabella dei guasti): 2 HI CURR, 4 HI TEMP, 6 PWRIN HI, 8 60V HIGH, 9 REFL HI,
//    11 PA DISS, 12 POUT HI, 13 60V FAIL, 14 270V ERR.
// NON PROVATO SU UN AMPLIFICATORE VERO: le prove usano gli esempi del documento.
using System.Globalization;
using System.Text;
using YaContest.Radio.Ports;
using YaContest.Radio.Rotators;

namespace YaContest.Radio.Amplifier;

/// <summary>Impostazioni del collegamento con un KPA500.</summary>
public sealed record ElecraftKpa500Settings
{
    public int PollMs { get; init; } = 250;
    public int ReplyTimeoutMs { get; init; } = 500;
    public int MaxMissedReplies { get; init; } = 3;
    public int ReconnectDelayMs { get; init; } = 3000;
}

/// <summary>Stato letto da un KPA500 (stessa forma degli altri amplificatori).</summary>
public sealed record ElecraftKpa500Status
{
    public string Model { get; init; } = "Elecraft KPA500";
    public bool Operate { get; init; }
    /// <summary>Dedotto dalla potenza d'uscita (il KPA500 non dice se è in trasmissione).</summary>
    public bool Transmitting { get; init; }
    public string Band { get; init; } = "";
    public double? ForwardW { get; init; }
    /// <summary>Calcolata da potenza e ROS.</summary>
    public double? ReflectedW { get; init; }
    public double? Swr { get; init; }
    public double? TemperatureC { get; init; }
    public double? VoltageV { get; init; }
    public double? CurrentA { get; init; }
    public int FaultCode { get; init; }
    public string Fault { get; init; } = "";
    public string Warning { get; init; } = "";
    // --- proprie del KPA500
    /// <summary>Numero di banda Elecraft (0 = 160 m … 10 = 6 m), -1 se sconosciuto.</summary>
    public int BandIndex { get; init; } = -1;
    public string Firmware { get; init; } = "";
    public string Serial { get; init; } = "";
}

/// <summary>Comandi e risposte del KPA500.</summary>
public static class ElecraftKpa500Protocol
{
    /// <summary>Numeri di banda Elecraft (^BN).</summary>
    public static readonly string[] Bands = { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10", "6" };

    public static string SetOperate(bool on) => on ? "^OS1;" : "^OS0;";
    public static string SetBand(int idx) => $"^BN{idx:00};";
    public const string ClearFault = "^FLC;", PowerOff = "^ON0;", Null = ";";
    /// <summary>Comando del bootloader che accende l'amplificatore (senza ';').</summary>
    public const string BootPowerOn = "P";

    static int? Int(string s) => int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : null;

    /// <summary>Corpo della risposta senza prefisso e ';' ("^TM045;" con "^TM" → "045"), null se non è quella.</summary>
    public static string? Body(string reply, string prefix)
    {
        reply = reply.Trim();
        if (!reply.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !reply.EndsWith(";")) return null;
        return reply.Substring(prefix.Length, reply.Length - prefix.Length - 1);
    }

    /// <summary>^WSppp sss; → watt e ROS (null quando vale 000, cioè in ricezione).</summary>
    public static (double W, double? Swr)? ParseWs(string reply)
    {
        var b = Body(reply, "^WS"); if (b == null) return null;
        var p = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 2 || Int(p[0]) is not int w || Int(p[1]) is not int s) return null;
        return (w, s == 0 ? null : s / 10.0);
    }

    /// <summary>^VIvvv iii; → volt e ampere (entrambi in decimi).</summary>
    public static (double V, double A)? ParseVi(string reply)
    {
        var b = Body(reply, "^VI"); if (b == null) return null;
        var p = b.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 2 || Int(p[0]) is not int v || Int(p[1]) is not int a) return null;
        return (v / 10.0, a / 10.0);
    }

    public static int? ParseInt(string reply, string prefix) => Body(reply, prefix) is string b ? Int(b) : null;

    static readonly Dictionary<int, string> Faults = new()
    {
        [2] = "HI CURR: corrente dei finali eccessiva",
        [4] = "HI TEMP: temperatura dei finali oltre il limite",
        [6] = "PWRIN HI: pilotaggio eccessivo",
        [8] = "60V HIGH: alimentazione 60 V oltre il limite",
        [9] = "REFL HI: potenza riflessa eccessiva (ROS alto)",
        [11] = "PA DISS: dissipazione dei finali eccessiva",
        [12] = "POUT HI: potenza d'uscita eccessiva",
        [13] = "60V FAIL: guasto dell'alimentazione 60 V (spegnere e riaccendere dall'interruttore posteriore)",
        [14] = "270V ERR: guasto dell'alimentazione 270 V (spegnere e riaccendere dall'interruttore posteriore)",
    };

    public static string FaultItalian(int code) => code == 0 ? "" : Faults.TryGetValue(code, out var t) ? t : $"guasto {code:00} sconosciuto";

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
/// Elecraft KPA500 sulla porta PC (seriale o TCP con un convertitore). Thread in sottofondo con lettura periodica e
/// ricollegamento automatico; gli eventi arrivano da quel thread.
/// </summary>
public sealed class ElecraftKpa500Amplifier : IDisposable
{
    public static SerialSettings DefaultSerial => new(38400);

    readonly SharedPort _port;
    readonly bool _release;
    readonly Worker _w;
    volatile bool _portFaulted;
    bool _triedOnce;
    PortLink? _link;
    int _misses;
    bool _again;
    string _fw = "", _sn = "";

    public ElecraftKpa500Amplifier(SharedPort port, ElecraftKpa500Settings? settings = null, bool releasePortOnDispose = true)
    {
        _port = port; _release = releasePortOnDispose;
        Settings = settings ?? new ElecraftKpa500Settings();
        _w = new Worker(this, "KPA500 " + port.Name) { PollIntervalMs = Settings.PollMs, ReconnectDelayMs = Settings.ReconnectDelayMs };
        _w.StatusChanged += (s, e) => { try { ConnectionChanged?.Invoke(s, e); } catch { } };
        _port.Faulted += OnPortFaulted;
    }

    public static ElecraftKpa500Amplifier OverSerial(string portName, SerialSettings? serial = null, ElecraftKpa500Settings? settings = null)
        => new(SerialPortManager.Default.Acquire(portName, serial ?? DefaultSerial), settings);

    public static ElecraftKpa500Amplifier OverTcp(string host, int tcpPort, ElecraftKpa500Settings? settings = null)
        => new(SerialPortManager.Default.Acquire($"{host}:{tcpPort}", () => new TcpPortTransport(host, tcpPort)), settings);

    public ElecraftKpa500Settings Settings { get; }
    public string Name => "Elecraft KPA500 (" + _port.Name + ")";
    public SharedPort Port => _port;
    public DeviceStatus Connection => _w.Status;
    public string LastError => _w.LastError;
    public ElecraftKpa500Status Current { get; private set; } = new();
    public bool CanSetBand => true;
    public bool CanResetFault => true;
    public Action<string>? Trace { get => _w.Trace; set => _w.Trace = value; }

    public event Action<ElecraftKpa500Status>? StatusChanged;
    public event Action<string>? Fault;
    public event Action<DeviceStatus, string>? ConnectionChanged;

    public Task OpenAsync(CancellationToken ct = default) => _w.Start(ct);
    public void Close() => _w.Stop();

    public Task Operate() => _w.Run(() => { Send(ElecraftKpa500Protocol.SetOperate(true)); PollAll(true); });
    public Task Standby() => _w.Run(() => { Send(ElecraftKpa500Protocol.SetOperate(false)); PollAll(true); });
    public Task SetBand(string band) => _w.Run(() =>
    {
        int idx = ElecraftKpa500Protocol.BandIndexOf(band);
        if (idx < 0) throw new ArgumentException($"banda non gestita dal KPA500: {band}");
        Send(ElecraftKpa500Protocol.SetBand(idx));
        PollAll(true);
    });
    public Task SetBandKhz(double khz) => SetBand(khz.ToString(CultureInfo.InvariantCulture));
    public Task ResetFault() => _w.Run(() => { Send(ElecraftKpa500Protocol.ClearFault); PollAll(true); });
    public Task PowerOff() => _w.Run(() => Send(ElecraftKpa500Protocol.PowerOff));
    /// <summary>Accende un KPA500 in modo bootloader (interruttore posteriore acceso): funziona anche da scollegato.</summary>
    public void PowerOn()
    {
        if (!_port.IsOpen) _port.Open();
        _port.Write(Encoding.ASCII.GetBytes(ElecraftKpa500Protocol.BootPowerOn));
    }
    /// <summary>Un comando qualsiasi del manuale; restituisce la risposta che comincia con replyPrefix (o null).</summary>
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
        _link.Write(ElecraftKpa500Protocol.Null);
        if (Query("^OS;", "^OS") == null && Query("^OS;", "^OS") == null)
            throw new IOException($"{_port.Name}: il KPA500 non risponde (spento, porta PC sbagliata o velocità diversa da RS232 P)");
        _fw = ElecraftKpa500Protocol.Body(Query("^RVM;", "^RVM") ?? "", "^RVM") ?? "";
        _sn = ElecraftKpa500Protocol.Body(Query("^SN;", "^SN") ?? "", "^SN") ?? "";
        PollAll(false);
    }

    void DoDisconnect() { try { _link?.Dispose(); } catch { } _link = null; }

    void DoPoll() => PollAll(true);

    string? Send(string cmd) { _link!.Write(cmd); return null; }

    /// <summary>Manda un GET e aspetta la risposta col prefisso giusto (gli eco di ';' e le risposte vecchie si scartano).</summary>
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
                && (s.Length == prefix.Length + 1 || !char.IsLetter(s[prefix.Length]))) return s;
        }
    }

    void PollAll(bool strict)
    {
        var os = Query("^OS;", "^OS");
        if (os == null)
        {
            if (strict && ++_misses >= Settings.MaxMissedReplies)
                throw new IOException($"{_port.Name}: il KPA500 non risponde più ({_misses} richieste senza risposta)");
            return;
        }
        _misses = 0;
        var c = Current;
        int? opv = ElecraftKpa500Protocol.ParseInt(os, "^OS");
        int? bn = Query("^BN;", "^BN") is string b ? ElecraftKpa500Protocol.ParseInt(b, "^BN") : null;
        var ws = Query("^WS;", "^WS") is string w ? ElecraftKpa500Protocol.ParseWs(w) : null;
        int? tm = Query("^TM;", "^TM") is string t ? ElecraftKpa500Protocol.ParseInt(t, "^TM") : null;
        var vi = Query("^VI;", "^VI") is string v ? ElecraftKpa500Protocol.ParseVi(v) : null;
        int? fl = Query("^FL;", "^FL") is string f ? ElecraftKpa500Protocol.ParseInt(f, "^FL") : null;

        int bandIdx = bn is int bi && bi >= 0 && bi < ElecraftKpa500Protocol.Bands.Length ? bi : c.BandIndex;
        double? fwd = ws?.W ?? c.ForwardW, swr = ws != null ? ws.Value.Swr : c.Swr;
        double? refl = null;
        if (fwd != null && swr is double sw && sw >= 1) { double g = (sw - 1) / (sw + 1); refl = Math.Round(fwd.Value * g * g, 1); }
        int fault = fl ?? c.FaultCode;
        Publish(c with
        {
            Operate = opv == 1,
            BandIndex = bandIdx,
            Band = bandIdx >= 0 ? ElecraftKpa500Protocol.Bands[bandIdx] : "",
            ForwardW = fwd, Swr = swr, ReflectedW = refl,
            Transmitting = fwd > 0,
            TemperatureC = tm ?? c.TemperatureC,
            VoltageV = vi?.V ?? c.VoltageV, CurrentA = vi?.A ?? c.CurrentA,
            FaultCode = fault, Fault = ElecraftKpa500Protocol.FaultItalian(fault),
            Firmware = _fw, Serial = _sn,
        });
    }

    void Publish(ElecraftKpa500Status s)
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
        readonly ElecraftKpa500Amplifier _o;
        public Worker(ElecraftKpa500Amplifier o, string name) : base(name) { _o = o; }
        public Task Start(CancellationToken ct) => StartWorkerAsync(ct);
        public void Stop() => StopWorker();
        public Task Run(Action a) => Enqueue(a);
        protected override void DoConnect() => _o.DoConnect();
        protected override void DoDisconnect() => _o.DoDisconnect();
        protected override void DoPoll() => _o.DoPoll();
    }
}
