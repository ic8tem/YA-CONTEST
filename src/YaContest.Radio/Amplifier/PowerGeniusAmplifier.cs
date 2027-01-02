// YA-CONTEST — GPL-3.0-or-later
// FlexRadio / 4O3A Power Genius XL (PGXL): stato e operate/standby via rete.
//
// PROTOCOLLO
//  - Fonte ufficiale: FlexRadio, wiki "PowerGenius Ethernet API" di smartsdr-api-docs,
//    https://github.com/flexradio/smartsdr-api-docs/wiki/PowerGenius-Ethernet-API (firmware 3.8.8).
//    TCP porta 9008. All'apertura l'amplificatore manda "V<a.b.c>[ AUTH]" (AUTH = collegamento da WAN, serve
//    l'autenticazione: non gestita). Comando "C<seq>|<comando>" con seq 1…255; risposta "R<seq>|<esadecimale>|<testo>"
//    (0 = riuscito); stato spontaneo "S<n>|<testo>". Comando "status" → "state=STANDBY … meffa=OFF".
//    Avvertenza del documento: al massimo 10 collegamenti TCP, non interrogare troppo spesso (di serie qui 500 ms).
//  - Nomi e unità dei campi di stato e il comando "operate=0|1" non sono nel documento ufficiale: vengono dal
//    pacchetto node-red-contrib-power-genius 1.0.0 (licenza MIT, https://github.com/sm6srw/node-red-contrib-power-genius),
//    osservati su un amplificatore vero con firmware 3.9.9. Qui sono presi solo i fatti del protocollo:
//    state = STANDBY | IDLE (operate, in ricezione) | TRANSMIT_A | TRANSMIT_B | (FAULT); bandA/bandB in metri;
//    fwd in dBm (30 = nessuna RF); swr = perdita di ritorno in dB (negativa, -60 = nessuna RF); temp °C; vdd V;
//    id A; meffa OFF | ACTIVE | nome del guasto (SWR, TEMP, CURRENT…); unkey 1 = protezione intervenuta.
//    Il terminatore documentato è CR; quel pacchetto manda LF e dice che funziona: qui di serie LF, impostabile.
//  - La banda la sceglie l'amplificatore dalla radio (Flex in rete, CAT/CI-V, BCD): non c'è un comando per cambiarla.
// NON PROVATO SU UN AMPLIFICATORE VERO: le prove usano un server TCP finto con le righe d'esempio.
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

/// <summary>Impostazioni del collegamento con un Power Genius XL.</summary>
public sealed record PowerGeniusSettings
{
    public int PollMs { get; init; } = 500;
    public int ReplyTimeoutMs { get; init; } = 1000;
    public int MaxMissedReplies { get; init; } = 3;
    public int ReconnectDelayMs { get; init; } = 5000;
    /// <summary>Fine riga dei comandi: "\n" (provato sull'apparecchio da altri) oppure "\r" (documento).</summary>
    public string LineTerminator { get; init; } = "\n";
    /// <summary>Attesa della riga "V…" dopo l'apertura (ms).</summary>
    public int BannerTimeoutMs { get; init; } = 1500;
}

/// <summary>Stato letto da un PGXL (stessa forma degli altri amplificatori).</summary>
public sealed record PowerGeniusStatus
{
    public string Model { get; init; } = "Power Genius XL";
    public bool Operate { get; init; }
    public bool Transmitting { get; init; }
    /// <summary>Banda dell'ingresso in trasmissione (A se nessuno trasmette).</summary>
    public string Band { get; init; } = "";
    public double? ForwardW { get; init; }
    public double? ReflectedW { get; init; }
    public double? Swr { get; init; }
    public double? TemperatureC { get; init; }
    public double? VoltageV { get; init; }
    public double? CurrentA { get; init; }
    /// <summary>Testo grezzo del guasto (meffa o "UNKEY"), vuoto se nessuno.</summary>
    public string FaultCode { get; init; } = "";
    public string Fault { get; init; } = "";
    public string Warning { get; init; } = "";
    // --- proprie del PGXL
    /// <summary>STANDBY, IDLE, TRANSMIT_A, TRANSMIT_B…</summary>
    public string State { get; init; } = "";
    public string BandA { get; init; } = "";
    public string BandB { get; init; } = "";
    public double? ForwardDbm { get; init; }
    public double? ReturnLossDb { get; init; }
    public double? MainsV { get; init; }
    public string FanMode { get; init; } = "";
    public string Meffa { get; init; } = "";
    public string Firmware { get; init; } = "";
}

/// <summary>Righe e conversioni del protocollo PGXL.</summary>
public static class PowerGeniusProtocol
{
    public static string Command(int seq, string cmd, string terminator = "\n") => $"C{seq}|{cmd}{terminator}";
    public static string SetOperate(bool on) => on ? "operate=1" : "operate=0";
    public const string Status = "status";

    static readonly Regex Kv = new(@"([\w-]+)=(\S*)", RegexOptions.Compiled);

    public static Dictionary<string, string> ParseKeyValues(string msg)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (Match m in Kv.Matches(msg)) d[m.Groups[1].Value] = m.Groups[2].Value;
        return d;
    }

    /// <summary>Riga di risposta "R&lt;seq&gt;|&lt;hex&gt;|&lt;testo&gt;" (anche senza hex come negli esempi del documento).</summary>
    public static (int Seq, uint Result, string Message)? ParseReply(string line)
    {
        if (line.Length < 2 || line[0] != 'R') return null;
        int p1 = line.IndexOf('|'); if (p1 < 0) return null;
        if (!int.TryParse(line.Substring(1, p1 - 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int seq)) return null;
        int p2 = line.IndexOf('|', p1 + 1);
        string first = line.Substring(p1 + 1, (p2 < 0 ? line.Length : p2) - p1 - 1);
        if (p2 >= 0 && first.Length > 0 && uint.TryParse(first, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
            return (seq, hex, line[(p2 + 1)..]);
        return (seq, 0, line[(p1 + 1)..]);
    }

    /// <summary>dBm → watt; 30 dBm (minimo dello strumento) o meno = nessuna RF.</summary>
    public static double DbmToWatts(double dbm) => dbm <= 30.0 ? 0 : Math.Round(Math.Pow(10, (dbm - 30) / 10), 1);

    /// <summary>Perdita di ritorno (dB, anche negativa) → ROS; null se non c'è RF (|RL| ≥ 60).</summary>
    public static double? ReturnLossToSwr(double rlDb)
    {
        double rl = Math.Abs(rlDb);
        if (rl >= 60 || rl <= 0) return null;
        double g = Math.Pow(10, -rl / 20);
        return Math.Round((1 + g) / (1 - g), 2);
    }

    static double? Num(Dictionary<string, string> d, string k)
        => d.TryGetValue(k, out var s) && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;

    static string BandName(string metres)
    {
        if (string.IsNullOrEmpty(metres) || metres == "0") return "";
        var b = YaContest.Core.Model.Band.FromName(metres.Trim().TrimEnd('m', 'M'));
        return b?.Name ?? metres;
    }

    static string MeffaItalian(string m) => m.ToUpperInvariant() switch
    {
        "SWR" => "protezione per ROS alto",
        "TEMP" => "protezione per temperatura",
        "CURRENT" => "protezione per corrente eccessiva",
        "DRIVE" or "INPUT" => "protezione per pilotaggio eccessivo",
        "VOLTAGE" => "protezione per tensione",
        _ => "protezione MeFFA: " + m,
    };

    /// <summary>Aggiorna lo stato con le coppie chiave=valore di una risposta a "status" o di una riga S.</summary>
    public static PowerGeniusStatus Apply(PowerGeniusStatus c, string msg)
    {
        var d = ParseKeyValues(msg);
        if (d.Count == 0) return c;
        string state = d.TryGetValue("state", out var st) ? st.ToUpperInvariant() : c.State;
        string bandA = d.TryGetValue("bandA", out var ba) ? BandName(ba) : c.BandA;
        string bandB = d.TryGetValue("bandB", out var bb) ? BandName(bb) : c.BandB;
        double? dbm = Num(d, "fwd") ?? c.ForwardDbm;
        double? rl = Num(d, "swr") ?? c.ReturnLossDb;
        double? fwdW = dbm is double x ? DbmToWatts(x) : null;
        double? swr = fwdW > 0 && rl is double r ? ReturnLossToSwr(r) : null;
        double? refl = fwdW > 0 && rl is double r2 ? Math.Round(fwdW.Value * Math.Pow(10, -Math.Abs(r2) / 10), 1) : (fwdW == 0 ? 0 : null);
        string meffa = d.TryGetValue("meffa", out var mf) ? mf : c.Meffa;
        bool unkey = d.TryGetValue("unkey", out var uk) ? uk == "1" : c.FaultCode == "UNKEY";
        bool meffaFault = meffa.Length > 0 && !meffa.Equals("OFF", StringComparison.OrdinalIgnoreCase) && !meffa.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase);
        string faultCode = meffaFault ? meffa.ToUpperInvariant() : unkey ? "UNKEY" : state == "FAULT" ? "FAULT" : "";
        string fault = meffaFault ? MeffaItalian(meffa) : unkey ? "protezione intervenuta (trasmissione bloccata)" : state == "FAULT" ? "amplificatore in guasto" : "";
        bool tx = state.StartsWith("TRANSMIT", StringComparison.Ordinal);
        return c with
        {
            State = state,
            Operate = state is "IDLE" || tx,
            Transmitting = tx,
            BandA = bandA, BandB = bandB,
            Band = state == "TRANSMIT_B" && bandB != "" ? bandB : bandA,
            ForwardDbm = dbm, ReturnLossDb = rl,
            ForwardW = fwdW, Swr = swr, ReflectedW = refl,
            TemperatureC = Num(d, "temp") ?? c.TemperatureC,
            VoltageV = Num(d, "vdd") ?? c.VoltageV,
            CurrentA = Num(d, "id") ?? c.CurrentA,
            MainsV = Num(d, "vac") ?? c.MainsV,
            FanMode = d.TryGetValue("fanmode", out var fm) ? fm : c.FanMode,
            Meffa = meffa,
            FaultCode = faultCode, Fault = fault,
        };
    }
}

/// <summary>
/// Power Genius XL sulla rete (TCP 9008). Thread in sottofondo con lettura periodica di "status" e ricollegamento
/// automatico; gli eventi arrivano da quel thread.
/// </summary>
public sealed class PowerGeniusAmplifier : IDisposable
{
    public const int DefaultTcpPort = 9008;

    readonly SharedPort _port;
    readonly bool _release;
    readonly Worker _w;
    volatile bool _portFaulted;
    bool _triedOnce;
    readonly StringBuilder _partial = new();
    readonly Queue<string> _lines = new();
    readonly AutoResetEvent _arrived = new(false);
    int _seq, _misses;
    bool _again;
    bool _subscribed;
    string _fw = "";

    public PowerGeniusAmplifier(SharedPort port, PowerGeniusSettings? settings = null, bool releasePortOnDispose = true)
    {
        _port = port; _release = releasePortOnDispose;
        Settings = settings ?? new PowerGeniusSettings();
        _w = new Worker(this, "PGXL " + port.Name) { PollIntervalMs = Settings.PollMs, ReconnectDelayMs = Settings.ReconnectDelayMs };
        _w.StatusChanged += (s, e) => { try { ConnectionChanged?.Invoke(s, e); } catch { } };
        _port.Faulted += OnPortFaulted;
    }

    public static PowerGeniusAmplifier OverTcp(string host, int tcpPort = DefaultTcpPort, PowerGeniusSettings? settings = null)
        => new(SerialPortManager.Default.Acquire($"{host}:{tcpPort}", () => new TcpPortTransport(host, tcpPort)), settings);

    public PowerGeniusSettings Settings { get; }
    public string Name => "Power Genius XL (" + _port.Name + ")";
    public SharedPort Port => _port;
    public DeviceStatus Connection => _w.Status;
    public string LastError => _w.LastError;
    public PowerGeniusStatus Current { get; private set; } = new();
    public bool CanSetBand => false;
    public bool CanResetFault => false;
    public Action<string>? Trace { get => _w.Trace; set => _w.Trace = value; }

    public event Action<PowerGeniusStatus>? StatusChanged;
    public event Action<string>? Fault;
    public event Action<DeviceStatus, string>? ConnectionChanged;

    public Task OpenAsync(CancellationToken ct = default) => _w.Start(ct);
    public void Close() => _w.Stop();

    public Task Operate() => _w.Run(() => { Do(PowerGeniusProtocol.SetOperate(true)); PollStatus(true); });
    public Task Standby() => _w.Run(() => { Do(PowerGeniusProtocol.SetOperate(false)); PollStatus(true); });
    public Task SetBand(string band) => Task.FromException(new NotSupportedException("il PGXL prende la banda dalla radio: non c'è un comando per cambiarla"));
    public Task SetBandKhz(double khz) => SetBand(khz.ToString(CultureInfo.InvariantCulture));
    public Task ResetFault() => Task.FromException(new NotSupportedException("il protocollo del PGXL non documenta un comando per azzerare i guasti"));
    /// <summary>Un comando qualsiasi ("setup read", "setup fanmode=CONTEST"…): restituisce il testo della risposta.</summary>
    public Task<string> Command(string command)
    {
        var t = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        _w.Run(() => t.TrySetResult(Do(command)))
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
        // iscritti prima di aprire: la riga "V…" arriva subito dopo il collegamento
        lock (_lines) { _lines.Clear(); _partial.Clear(); }
        if (!_subscribed) { _port.DataReceived += OnData; _subscribed = true; }
        EnsurePort();
        _misses = 0; _again = true;   // dopo un ricollegamento lo stato si ridice anche se è uguale a prima
        // la riga "V…" arriva all'apertura; un collegamento già aperto da prima non la ripete
        var until = DateTime.UtcNow.AddMilliseconds(Settings.BannerTimeoutMs);
        while (NextLine(until) is string l)
        {
            if (l.StartsWith("V", StringComparison.Ordinal))
            {
                var tok = l.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                _fw = tok[0][1..];
                if (tok.Contains("AUTH")) throw new IOException($"{_port.Name}: il PGXL chiede l'autenticazione (collegamento da Internet): non gestita, usare la rete locale");
                break;
            }
            Handle(l);
        }
        if (PollStatus(false) == null) throw new IOException($"{_port.Name}: il PGXL non risponde a \"status\"");
    }

    void DoDisconnect()
    {
        if (_subscribed) { _port.DataReceived -= OnData; _subscribed = false; }
    }

    void DoPoll() => PollStatus(true);

    void OnData(byte[] d)
    {
        lock (_lines)
        {
            foreach (char ch in Encoding.UTF8.GetString(d))
            {
                if (ch == '\r' || ch == '\n') { if (_partial.Length > 0) { _lines.Enqueue(_partial.ToString()); _partial.Clear(); } }
                else _partial.Append(ch);
            }
        }
        _arrived.Set();
    }

    string? NextLine(DateTime until)
    {
        while (true)
        {
            lock (_lines) if (_lines.Count > 0) { var l = _lines.Dequeue(); Trace?.Invoke("RX " + l); return l; }
            int left = (int)(until - DateTime.UtcNow).TotalMilliseconds;
            if (left <= 0) return null;
            _arrived.WaitOne(Math.Min(left, 50));
        }
    }

    /// <summary>Righe spontanee (S…) e risposte vecchie.</summary>
    void Handle(string line)
    {
        if (line.StartsWith("S", StringComparison.Ordinal))
        {
            int p = line.IndexOf('|');
            if (p >= 0) Publish(PowerGeniusProtocol.Apply(Current, line[(p + 1)..]));
        }
    }

    /// <summary>Manda un comando e aspetta la sua risposta; null se non arriva. Lancia se il PGXL dice errore.</summary>
    string? Exchange(string cmd)
    {
        _seq = _seq % 255 + 1;
        int seq = _seq;
        var text = PowerGeniusProtocol.Command(seq, cmd, Settings.LineTerminator);
        Trace?.Invoke("TX " + text.TrimEnd());
        _port.WriteAsync(Encoding.ASCII.GetBytes(text)).Wait(2000);
        var until = DateTime.UtcNow.AddMilliseconds(Settings.ReplyTimeoutMs);
        while (NextLine(until) is string l)
        {
            var r = PowerGeniusProtocol.ParseReply(l);
            if (r == null) { Handle(l); continue; }
            if (r.Value.Seq != seq) continue;
            if (r.Value.Result != 0) throw new InvalidOperationException($"il PGXL ha rifiutato \"{cmd}\": 0x{r.Value.Result:X8} {r.Value.Message}");
            return r.Value.Message;
        }
        return null;
    }

    string Do(string cmd) => Exchange(cmd) ?? throw new IOException($"il PGXL non ha risposto a \"{cmd}\"");

    PowerGeniusStatus? PollStatus(bool strict)
    {
        var msg = Exchange(PowerGeniusProtocol.Status);
        if (msg == null)
        {
            if (strict && ++_misses >= Settings.MaxMissedReplies)
                throw new IOException($"{_port.Name}: il PGXL non risponde più ({_misses} richieste senza risposta)");
            return null;
        }
        _misses = 0;
        var s = PowerGeniusProtocol.Apply(Current, msg) with { Firmware = _fw };
        Publish(s);
        return s;
    }

    void Publish(PowerGeniusStatus s)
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
        readonly PowerGeniusAmplifier _o;
        public Worker(PowerGeniusAmplifier o, string name) : base(name) { _o = o; }
        public Task Start(CancellationToken ct) => StartWorkerAsync(ct);
        public void Stop() => StopWorker();
        public Task Run(Action a) => Enqueue(a);
        protected override void DoConnect() => _o.DoConnect();
        protected override void DoDisconnect() => _o.DoDisconnect();
        protected override void DoPoll() => _o.DoPoll();
    }
}
