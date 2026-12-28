// YA-CONTEST — GPL-3.0-or-later
// Amplificatori SPE Expert 1.3K-FA, 1.5K-FA e 2K-FA: lettura dello stato e comandi dal PC.
//
// PROTOCOLLO (fonte: SPE s.r.l., "EXPERT 1.3K-FA / EXPERT 2K-FA Application Programmer's Guide", Rev. 1.1 del
// 15.10.2015, firmware 15_05_15_A_3s per il 2K-FA e 15_05_15_A_15s per l'1.3K-FA; copia pubblica in
// https://www.radioamatore.info/attachments/article/2134/Application-Programmers-Guide-1.3K-2K-1.1.pdf).
// Il documento dice che le informazioni sono pubblicate perché chiunque scriva il proprio programma di controllo.
//  - Porta USB (seriale virtuale) oppure RS-232 (2K-FA dalla matricola xxxx102): 8N1, senza controllo di flusso,
//    fino a 115200 baud; l'amplificatore si adatta da solo alle velocità più basse. USB e RS-232 non insieme.
//  - Pacchetto: 3 byte di sincronismo (0x55 dal PC, 0xAA dall'amplificatore), CNT = numero di byte di dati,
//    i dati, la somma modulo 256 dei dati. Con un solo byte di dati la somma è il byte stesso.
//  - I comandi sono i tasti del pannello: INPUT 01, BAND- 02, BAND+ 03, ANTENNA 04, L- 05, L+ 06, C- 07, C+ 08,
//    TUNE 09, SWITCH OFF 0A, POWER 0B, DISPLAY 0C, OPERATE 0D, CAT 0E, ◄ 0F, ► 10, SET 11, retroilluminazione
//    accesa 82 / spenta 83, STATUS 90. Es. OPERATE: 55 55 55 01 0D 0D; risposta ACK AA AA AA 01 0D 0D.
//  - Stato: si manda 55 55 55 01 90 90; risponde AA AA AA 43, 67 caratteri ASCII separati da virgole, due byte di
//    somma (SUM % 256, SUM / 256), CR LF. Campi a lunghezza fissa: ID (20K/13K; 15K per l'1.5K-FA, dedotto),
//    S/O (standby/operate), R/T, banco memorie (A/B, sul 2K-FA sempre x), ingresso 1/2, banda 00 (160 m) … 10 (6 m)
//    … 11 (4 m, solo 1.3K-FA), antenna TX + stato ATU (t sintonizzabile, b ATU escluso, a ATU inserito), antenna
//    RX, livello di potenza L/M/H, potenza d'uscita (W), ROS prima dell'ATU, ROS d'antenna, tensione PA, corrente
//    PA, temperatura dissipatore superiore, inferiore, combinatore (°C oppure °F secondo il menu), avvisi, allarmi.
//    Esempio del documento: ",20K,S,R,x,1,00,1a,0r,L,0000, 0.00, 0.00, 0.0, 0.0, 33,  0,  0,N,N," (somma 0x25 0x0D).
//  - Non c'è un comando diretto per la banda o per il livello di potenza: si premono BAND± e POWER finché lo stato
//    non dice il valore voluto (di solito la banda la sceglie l'amplificatore dal CAT della radio).
//  - Serie Taurus: stesso protocollo, identificativi 15T (1.5K-Taurus) e 10T (1.0K-Taurus). Il dato viene da AmpSuite di
//    M9XDT (solo il fatto, nessun codice: https://github.com/Craig-M-M9XDT/M9XDT-SPE-Firmware-Editor), non da SPE.
//  - Il vecchio Expert 1K-FA usa un altro protocollo (stato binario di 35 byte): non è gestito qui.
// NON PROVATO SU UN AMPLIFICATORE VERO: le prove usano le risposte d'esempio del documento.
using System.Globalization;
using System.Text;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

/// <summary>Impostazioni del collegamento con un SPE Expert.</summary>
public sealed record SpeExpertSettings
{
    /// <summary>Intervallo fra due richieste di stato (ms). Il documento ammette "più volte al secondo".</summary>
    public int PollMs { get; init; } = 200;
    /// <summary>Attesa massima di una risposta (ms).</summary>
    public int ReplyTimeoutMs { get; init; } = 500;
    /// <summary>Risposte mancate di fila prima di dichiarare caduto il collegamento e ricollegarsi.</summary>
    public int MaxMissedReplies { get; init; } = 3;
    /// <summary>Attesa prima di ritentare il collegamento (ms).</summary>
    public int ReconnectDelayMs { get; init; } = 3000;
    /// <summary>Vero se nel menu dell'amplificatore le temperature sono in gradi Fahrenheit.</summary>
    public bool TemperatureFahrenheit { get; init; }
}

/// <summary>Stato letto da un SPE Expert (stessa forma degli altri amplificatori).</summary>
public sealed record SpeExpertStatus
{
    /// <summary>"Expert 2K-FA", "Expert 1.3K-FA", "Expert 1.5K-FA", "Expert 1.5K-Taurus", "Expert 1.0K-Taurus" o l'identificativo così com'è.</summary>
    public string Model { get; init; } = "";
    public bool Operate { get; init; }
    public bool Transmitting { get; init; }
    /// <summary>Banda col nome usato nel log ("160", "20", "6", "4"), vuoto se sconosciuta.</summary>
    public string Band { get; init; } = "";
    public double? ForwardW { get; init; }
    /// <summary>Calcolata da potenza diretta e ROS d'antenna (l'amplificatore non la manda).</summary>
    public double? ReflectedW { get; init; }
    /// <summary>ROS d'antenna; null in ricezione.</summary>
    public double? Swr { get; init; }
    /// <summary>Temperatura più alta fra i dissipatori e il combinatore (°C).</summary>
    public double? TemperatureC { get; init; }
    public double? VoltageV { get; init; }
    public double? CurrentA { get; init; }
    /// <summary>Codice dell'allarme ('N' = nessuno).</summary>
    public char FaultCode { get; init; } = 'N';
    /// <summary>Allarme in italiano, vuoto se nessuno.</summary>
    public string Fault { get; init; } = "";
    /// <summary>Avviso in italiano, vuoto se nessuno.</summary>
    public string Warning { get; init; } = "";
    // --- proprie dell'Expert
    public char WarningCode { get; init; } = 'N';
    /// <summary>Indice di banda dell'amplificatore (0 = 160 m … 11 = 4 m), -1 se sconosciuto.</summary>
    public int BandIndex { get; init; } = -1;
    public int Input { get; init; }
    public string TxAntenna { get; init; } = "";
    /// <summary>'a' ATU inserito, 'b' escluso, 't' antenna sintonizzabile.</summary>
    public char AtuState { get; init; }
    public string RxAntenna { get; init; } = "";
    /// <summary>'L', 'M' o 'H'.</summary>
    public char PowerLevel { get; init; }
    public double? SwrAtu { get; init; }
    public double? TemperatureUpperC { get; init; }
    public double? TemperatureLowerC { get; init; }
    public double? TemperatureCombinerC { get; init; }
    public char MemoryBank { get; init; }
}

/// <summary>Costruzione e lettura dei pacchetti SPE Expert (1.3K-FA / 1.5K-FA / 2K-FA).</summary>
public static class SpeExpertProtocol
{
    public const byte Input = 0x01, BandDown = 0x02, BandUp = 0x03, Antenna = 0x04, LMinus = 0x05, LPlus = 0x06,
        CMinus = 0x07, CPlus = 0x08, Tune = 0x09, SwitchOff = 0x0A, Power = 0x0B, Display = 0x0C, Operate = 0x0D,
        Cat = 0x0E, Left = 0x0F, Right = 0x10, Set = 0x11, BacklightOn = 0x82, BacklightOff = 0x83, Status = 0x90;

    /// <summary>Nomi di banda nell'ordine dell'amplificatore (00 = 160 m … 11 = 4 m).</summary>
    public static readonly string[] Bands = { "160", "80", "60", "40", "30", "20", "17", "15", "12", "10", "6", "4" };

    /// <summary>Pacchetto dal PC: 55 55 55 CNT dati SOMMA.</summary>
    public static byte[] Command(params byte[] data)
    {
        var b = new byte[data.Length + 5];
        b[0] = b[1] = b[2] = 0x55; b[3] = (byte)data.Length;
        int sum = 0;
        for (int i = 0; i < data.Length; i++) { b[4 + i] = data[i]; sum += data[i]; }
        b[^1] = (byte)(sum & 0xFF);
        return b;
    }

    /// <summary>Un pacchetto dall'amplificatore: dati e se la somma di controllo torna.</summary>
    public readonly record struct Frame(byte[] Data, bool ChecksumOk);

    /// <summary>
    /// Estrae il primo pacchetto completo (AA AA AA CNT …) dal buffer e lo toglie; i byte prima del sincronismo e il
    /// CR LF finale dello stato vengono scartati. Con un solo byte di dati la somma è di 1 byte (ACK), con più dati è
    /// di 2 byte (stato). Restituisce null se manca ancora qualcosa.
    /// </summary>
    public static Frame? TryExtract(List<byte> buf)
    {
        int i = 0;
        while (true)
        {
            for (; i + 2 < buf.Count; i++) if (buf[i] == 0xAA && buf[i + 1] == 0xAA && buf[i + 2] == 0xAA) break;
            if (i + 2 >= buf.Count) { if (buf.Count > 2) buf.RemoveRange(0, buf.Count - 2); return null; }
            // più di tre AA di fila: il pacchetto comincia agli ultimi tre
            while (i + 3 < buf.Count && buf[i + 3] == 0xAA) i++;
            if (i + 3 >= buf.Count) { buf.RemoveRange(0, i); return null; }
            int cnt = buf[i + 3];
            if (cnt == 0) { i += 4; continue; }
            int chkLen = cnt == 1 ? 1 : 2;
            int total = 4 + cnt + chkLen;
            if (buf.Count < i + total) { buf.RemoveRange(0, i); return null; }
            var data = buf.GetRange(i + 4, cnt).ToArray();
            int sum = 0; foreach (var d in data) sum += d;
            bool ok = cnt == 1
                ? buf[i + 4 + cnt] == (byte)(sum & 0xFF)
                : buf[i + 4 + cnt] == (byte)(sum & 0xFF) && buf[i + 5 + cnt] == (byte)((sum >> 8) & 0xFF);
            buf.RemoveRange(0, i + total);
            return new Frame(data, ok);
        }
    }

    /// <summary>Somma di controllo a 2 byte dello stato (per i simulatori e le prove).</summary>
    public static (byte Lo, byte Hi) StatusChecksum(byte[] data)
    {
        int sum = 0; foreach (var d in data) sum += d;
        return ((byte)(sum & 0xFF), (byte)((sum >> 8) & 0xFF));
    }

    /// <summary>Pacchetto di stato completo come lo manda l'amplificatore (per i simulatori e le prove).</summary>
    public static byte[] StatusFrame(string csv)
    {
        var d = Encoding.ASCII.GetBytes(csv);
        var (lo, hi) = StatusChecksum(d);
        var r = new List<byte> { 0xAA, 0xAA, 0xAA, (byte)d.Length };
        r.AddRange(d); r.Add(lo); r.Add(hi); r.Add(13); r.Add(10);
        return r.ToArray();
    }

    static readonly Dictionary<char, string> WarningText = new()
    {
        ['M'] = "allarme dell'amplificatore", ['A'] = "nessuna antenna selezionata", ['S'] = "ROS d'antenna alto",
        ['B'] = "banda non valida", ['P'] = "limite di potenza superato", ['O'] = "surriscaldamento",
        ['Y'] = "accordatore non disponibile", ['W'] = "accordo senza potenza", ['K'] = "accordatore escluso",
        ['R'] = "interruttore tenuto dal comando remoto", ['T'] = "surriscaldamento del combinatore",
        ['C'] = "guasto del combinatore",
    };

    static readonly Dictionary<char, string> AlarmText = new()
    {
        ['S'] = "ROS oltre i limiti", ['A'] = "protezione dell'amplificatore intervenuta",
        ['D'] = "pilotaggio eccessivo in ingresso", ['H'] = "temperatura eccessiva", ['C'] = "guasto del combinatore",
    };

    public static string WarningItalian(char c) => c == 'N' || c == '\0' ? "" : WarningText.TryGetValue(c, out var t) ? t : $"avviso sconosciuto '{c}'";
    public static string AlarmItalian(char c) => c == 'N' || c == '\0' ? "" : AlarmText.TryGetValue(c, out var t) ? t : $"allarme sconosciuto '{c}'";

    public static string ModelName(string id) => id switch
    {
        "20K" => "Expert 2K-FA", "13K" => "Expert 1.3K-FA", "15K" => "Expert 1.5K-FA",
        "15T" => "Expert 1.5K-Taurus", "10T" => "Expert 1.0K-Taurus", _ => id,
    };

    static double? Num(string s)
    {
        s = s.Trim();
        return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
    }

    /// <summary>Legge la stringa di stato (i 67 caratteri fra CNT e la somma). Null se non ha i 19 campi.</summary>
    public static SpeExpertStatus? ParseStatus(string csv, bool fahrenheit = false)
    {
        var f = csv.Split(',');
        int o = f.Length > 0 && f[0].Trim().Length == 0 ? 1 : 0;   // la stringa comincia con una virgola
        if (f.Length - o < 19) return null;
        string F(int k) => f[o + k];
        char C(int k) { var s = F(k).Trim(); return s.Length > 0 ? s[0] : '\0'; }
        double? T(int k)
        {
            var v = Num(F(k));
            if (v == null) return null;
            return fahrenheit ? Math.Round((v.Value - 32) * 5 / 9, 1) : v;
        }

        string bandField = F(5).Trim();
        int bandIdx = int.TryParse(bandField, NumberStyles.Integer, CultureInfo.InvariantCulture, out var bi) && bi >= 0 && bi < Bands.Length ? bi : -1;
        string ant = F(6).Trim();
        bool tx = C(2) == 'T';
        double? fwd = Num(F(9));
        double? swrAnt = Num(F(11)), swrAtu = Num(F(10));
        if (!tx || swrAnt is null or < 1) swrAnt = null;
        if (!tx || swrAtu is null or < 1) swrAtu = null;
        double? refl = null;
        if (fwd != null && swrAnt != null) { double g = (swrAnt.Value - 1) / (swrAnt.Value + 1); refl = Math.Round(fwd.Value * g * g, 1); }
        var tu = T(14); var tl = T(15); var tc = T(16);
        var temps = new[] { tu, tl, tc }.Where(x => x is > 0).Select(x => x!.Value).ToList();
        double? tmax = temps.Count > 0 ? temps.Max() : tu ?? tl ?? tc;
        char warn = C(17), alarm = C(18);

        return new SpeExpertStatus
        {
            Model = ModelName(F(0).Trim()),
            Operate = C(1) == 'O',
            Transmitting = tx,
            MemoryBank = C(3),
            Input = int.TryParse(F(4).Trim(), out var inp) ? inp : 0,
            BandIndex = bandIdx,
            Band = bandIdx >= 0 ? Bands[bandIdx] : "",
            TxAntenna = ant.Length > 0 ? ant[..1] : "",
            AtuState = ant.Length > 1 ? ant[1] : '\0',
            RxAntenna = F(7).Trim(),
            PowerLevel = C(8),
            ForwardW = fwd,
            SwrAtu = swrAtu,
            Swr = swrAnt,
            ReflectedW = refl,
            VoltageV = Num(F(12)),
            CurrentA = Num(F(13)),
            TemperatureUpperC = tu, TemperatureLowerC = tl, TemperatureCombinerC = tc,
            TemperatureC = tmax,
            WarningCode = warn == '\0' ? 'N' : warn,
            Warning = WarningItalian(warn),
            FaultCode = alarm == '\0' ? 'N' : alarm,
            Fault = AlarmItalian(alarm),
        };
    }

    /// <summary>Indice di banda dell'amplificatore da un nome ("20", "20m") o da una frequenza in kHz.</summary>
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
/// SPE Expert 1.3K-FA / 1.5K-FA / 2K-FA su porta USB o RS-232 (anche via TCP con un convertitore seriale-rete).
/// Tutte le operazioni avvengono su un thread in sottofondo con lettura periodica e ricollegamento automatico.
/// Gli eventi arrivano da quel thread: l'interfaccia deve passare al proprio thread.
/// </summary>
public sealed class SpeExpertAmplifier : IDisposable
{
    /// <summary>115200 8N1: l'amplificatore si adatta da solo anche alle velocità più basse.</summary>
    public static SerialSettings DefaultSerial => new(115200);

    readonly SharedPort _port;
    readonly bool _release;
    readonly Worker _w;
    volatile bool _portFaulted;
    bool _triedOnce;
    readonly List<byte> _rx = new();
    readonly AutoResetEvent _arrived = new(false);
    int _misses;
    bool _subscribed;

    public SpeExpertAmplifier(SharedPort port, SpeExpertSettings? settings = null, bool releasePortOnDispose = true)
    {
        _port = port; _release = releasePortOnDispose;
        Settings = settings ?? new SpeExpertSettings();
        _w = new Worker(this, "SPE Expert " + port.Name) { PollIntervalMs = Settings.PollMs, ReconnectDelayMs = Settings.ReconnectDelayMs };
        _w.StatusChanged += (s, e) => { try { ConnectionChanged?.Invoke(s, e); } catch { } };
        _port.Faulted += OnPortFaulted;
    }

    /// <summary>Su porta seriale (COMx, /dev/ttyUSBx) attraverso il gestore delle porte del programma.</summary>
    public static SpeExpertAmplifier OverSerial(string portName, SerialSettings? serial = null, SpeExpertSettings? settings = null)
        => new(SerialPortManager.Default.Acquire(portName, serial ?? DefaultSerial), settings);

    /// <summary>Attraverso un convertitore seriale-Ethernet (ser2net, ESP32…).</summary>
    public static SpeExpertAmplifier OverTcp(string host, int tcpPort, SpeExpertSettings? settings = null)
        => new(SerialPortManager.Default.Acquire($"{host}:{tcpPort}", () => new TcpPortTransport(host, tcpPort)), settings);

    public SpeExpertSettings Settings { get; }
    public string Name => "SPE Expert (" + _port.Name + ")";
    public SharedPort Port => _port;
    public DeviceStatus Connection => _w.Status;
    public string LastError => _w.LastError;
    public SpeExpertStatus Current { get; private set; } = new();
    /// <summary>Pacchetti scartati perché la somma di controllo non tornava.</summary>
    public int ChecksumErrors { get; private set; }
    public bool CanSetBand => true;
    public bool CanResetFault => false;
    public Action<string>? Trace { get => _w.Trace; set => _w.Trace = value; }

    /// <summary>Stato cambiato (dal thread di lavoro).</summary>
    public event Action<SpeExpertStatus>? StatusChanged;
    /// <summary>Nuovo allarme (testo in italiano).</summary>
    public event Action<string>? Fault;
    /// <summary>Collegamento: collegato, in collegamento, errore (con il motivo), scollegato.</summary>
    public event Action<DeviceStatus, string>? ConnectionChanged;

    /// <summary>Avvia il collegamento; finisce al primo stato letto (o al primo errore, poi ritenta da solo).</summary>
    public Task OpenAsync(CancellationToken ct = default) => _w.Start(ct);
    public void Close() => _w.Stop();

    public Task Operate() => _w.Run(() => { if (!Poll(true).Operate) Key(SpeExpertProtocol.Operate); Poll(true); });
    public Task Standby() => _w.Run(() => { if (Poll(true).Operate) Key(SpeExpertProtocol.Operate); Poll(true); });
    /// <summary>Banda per nome ("20", "20m") o frequenza in kHz ("14025"): preme BAND± finché lo stato non la mostra.</summary>
    public Task SetBand(string band) => _w.Run(() => StepTo(band));
    public Task SetBandKhz(double khz) => SetBand(khz.ToString(CultureInfo.InvariantCulture));
    /// <summary>Livello di potenza 'L', 'M' o 'H': preme POWER finché lo stato non lo mostra.</summary>
    public Task SetPowerLevel(char level) => _w.Run(() =>
    {
        level = char.ToUpperInvariant(level);
        if (level is not ('L' or 'M' or 'H')) throw new ArgumentException("livello di potenza: L, M o H");
        for (int i = 0; i < 4; i++) { if (Poll(true).PowerLevel == level) return; Key(SpeExpertProtocol.Power); }
        if (Poll(true).PowerLevel != level) throw new IOException($"l'Expert non è passato al livello {level}");
    });
    /// <summary>L'Expert non ha un comando di azzeramento degli allarmi.</summary>
    public Task ResetFault() => Task.FromException(new NotSupportedException("l'SPE Expert non ha un comando per azzerare gli allarmi"));
    public Task Tune() => _w.Run(() => Key(SpeExpertProtocol.Tune));
    public Task NextAntenna() => _w.Run(() => Key(SpeExpertProtocol.Antenna));
    public Task NextInput() => _w.Run(() => Key(SpeExpertProtocol.Input));
    public Task PowerOff() => _w.Run(() => Key(SpeExpertProtocol.SwitchOff));
    public Task Backlight(bool on) => _w.Run(() => Key(on ? SpeExpertProtocol.BacklightOn : SpeExpertProtocol.BacklightOff));
    /// <summary>Un tasto qualsiasi del pannello (codici in <see cref="SpeExpertProtocol"/>).</summary>
    public Task PressKey(byte code) => _w.Run(() => Key(code));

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
        if (!_subscribed) { _port.DataReceived += OnData; _subscribed = true; }
        EnsurePort();
        _misses = 0;
        var s = PollOrNull(false);
        if (s == null) throw new IOException($"{_port.Name}: l'Expert non risponde (spento, porta o cavo sbagliati, KTerm aperto?)");
    }

    void DoDisconnect()
    {
        if (_subscribed) { _port.DataReceived -= OnData; _subscribed = false; }
    }

    void DoPoll() => Poll(true);

    void OnData(byte[] d) { lock (_rx) _rx.AddRange(d); _arrived.Set(); }

    /// <summary>Manda un pacchetto e attende la prima risposta valida che soddisfa want.</summary>
    SpeExpertProtocol.Frame? Exchange(byte[] packet, Func<byte[], bool> want)
    {
        lock (_rx) _rx.Clear();
        Trace?.Invoke("TX " + SharedPort.Hex(packet));
        _port.WriteAsync(packet).Wait(2000);
        var until = DateTime.UtcNow.AddMilliseconds(Settings.ReplyTimeoutMs);
        while (true)
        {
            SpeExpertProtocol.Frame? f;
            lock (_rx) f = SpeExpertProtocol.TryExtract(_rx);
            if (f != null)
            {
                if (!f.Value.ChecksumOk) { ChecksumErrors++; Trace?.Invoke("RX somma di controllo errata, scartato"); continue; }
                if (want(f.Value.Data)) return f;
                continue;
            }
            int left = (int)(until - DateTime.UtcNow).TotalMilliseconds;
            if (left <= 0) return null;
            _arrived.WaitOne(Math.Min(left, 50));
        }
    }

    void Key(byte code)
    {
        var ack = Exchange(SpeExpertProtocol.Command(code), d => d.Length == 1 && d[0] == code || d.Length > 1);
        if (ack == null) Trace?.Invoke($"nessun ACK per il tasto 0x{code:X2}");
    }

    /// <summary>Chiede lo stato. Con strict, dopo MaxMissedReplies risposte mancate di fila lancia (→ ricollegamento).</summary>
    SpeExpertStatus Poll(bool strict) => PollOrNull(strict) ?? Current;

    SpeExpertStatus? PollOrNull(bool strict)
    {
        var f = Exchange(SpeExpertProtocol.Command(SpeExpertProtocol.Status), d => d.Length > 1);
        var s = f == null ? null : SpeExpertProtocol.ParseStatus(Encoding.ASCII.GetString(f.Value.Data), Settings.TemperatureFahrenheit);
        if (s == null)
        {
            if (strict && ++_misses >= Settings.MaxMissedReplies)
                throw new IOException($"{_port.Name}: l'Expert non risponde più ({_misses} richieste senza risposta)");
            return null;
        }
        _misses = 0;
        Publish(s);
        return s;
    }

    void Publish(SpeExpertStatus s)
    {
        var old = Current;
        if (s == old) return;
        Current = s;
        try { StatusChanged?.Invoke(s); } catch { }
        if (s.Fault != "" && s.Fault != old.Fault) try { Fault?.Invoke(s.Fault); } catch { }
    }

    void StepTo(string band)
    {
        int target = SpeExpertProtocol.BandIndexOf(band);
        if (target < 0) throw new ArgumentException($"banda non gestita dall'Expert: {band}");
        int lastIdx = int.MinValue, stuck = 0;
        for (int step = 0; step < 24; step++)
        {
            var s = Poll(true);
            if (s.BandIndex == target) return;
            if (s.BandIndex == lastIdx && ++stuck >= 2) break;
            if (s.BandIndex != lastIdx) stuck = 0;
            lastIdx = s.BandIndex;
            Key(s.BandIndex < 0 || s.BandIndex < target ? SpeExpertProtocol.BandUp : SpeExpertProtocol.BandDown);
        }
        if (Poll(true).BandIndex != target)
            throw new IOException($"l'Expert non è passato ai {SpeExpertProtocol.Bands[target]} m (banda forse non abilitata o comandata dal CAT)");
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
        readonly SpeExpertAmplifier _o;
        public Worker(SpeExpertAmplifier o, string name) : base(name) { _o = o; }
        public Task Start(CancellationToken ct) => StartWorkerAsync(ct);
        public void Stop() => StopWorker();
        public Task Run(Action a) => Enqueue(a);
        protected override void DoConnect() => _o.DoConnect();
        protected override void DoDisconnect() => _o.DoDisconnect();
        protected override void DoPoll() => _o.DoPoll();
    }
}
