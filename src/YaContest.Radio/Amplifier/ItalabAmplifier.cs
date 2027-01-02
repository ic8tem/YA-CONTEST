// YA-CONTEST — GPL-3.0-or-later
// Derivato da PC Controller 1K di IC8TEM (MainWindow.cs, SerialLink.cs, BandSource.cs, UsageLog.cs), il pannello di
// controllo dell'amplificatore Italab con "Silent Remote Control ITB 2023", riusato con il permesso dell'autore.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

/// <summary>
/// Controllo di un amplificatore Italab tramite l'interfaccia "Silent Remote Control ITB 2023" (un Arduino sulla
/// porta USB-seriale), come PC Controller 1K di IC8TEM.
///
/// <para><b>Porta seriale.</b> 115200 baud, 8N1, nessun controllo di flusso, testo Latin-1. All'apertura DTR e RTS
/// vengono ALZATI (come jssc nello sketch Processing originale: servono all'interfaccia). Su Windows la porta si apre
/// prima con le API Win32 "come jssc" (<see cref="Win32SerialTransport"/>: alcuni adattatori CH340 rifiutano
/// System.IO.Ports), poi con System.IO.Ports; se il driver non accetta DTR/RTS si resta con le linee basse.
/// L'apertura della porta resetta l'Arduino: si aspettano 2 s prima di interrogarlo.</para>
///
/// <para><b>Comandi PC → amplificatore</b> (terminati da "\n"):
/// <list type="bullet">
/// <item><c>OP_ON</c> / <c>OP_OFF</c>: OPERATE / STANDBY.</item>
/// <item><c>reset</c>, dopo 1 s <c>reset_off</c>: impulso di reset delle protezioni (tasto RESET).</item>
/// <item><c>B0</c>..<c>B6</c>: posizione del filtro (0=160, 1=80, 2=40, 3=30/20, 4=17/15, 5=12/10, 6=6 m).
///       Vale SOLO in MANUALE: in AUTO l'amplificatore sceglie la banda da sé e ignora il comando.</item>
/// <item><c>A0</c>: COMMUTA AUTO ↔ MANUALE (è un interruttore: la cifra non indica lo stato voluto).</item>
/// </list>
/// Richieste di stato dopo l'apertura, inviate SENZA "\n" come nello sketch originale, a 2 s dall'apertura e poi a
/// 1,5 s l'una dall'altra: <c>nominativo</c>, <c>banda</c>, <c>auto</c>.</para>
///
/// <para><b>Messaggi amplificatore → PC</b> (righe terminate da "\n", spazi e "\r" ignorati). L'amplificatore li
/// manda da sé, non si interroga periodicamente (nessun polling):
/// <list type="bullet">
/// <item><c>P&lt;n&gt;&lt;0|1&gt;</c>: spie, n = 2 RESET, 3 ON AIR (in trasmissione), 4 allarme SWR, 5 allarme PWR,
///       6 allarme CURR (corrente), 7 allarme TEMP.</item>
/// <item><c>S1&lt;v&gt;</c> / <c>S2&lt;v&gt;</c>: potenza diretta / riflessa grezza 0..255; watt = fondo scala ×
///       (v/255)². Fondo scala: diretta 1200 W, riflessa 103 W (taratura IC8TEM; lo sketch originale usava 300 W).
///       ROS = (1+g)/(1−g) con g = √(rifl/dir), calcolato solo sopra 5 W, "---" se g ≥ 0,99.</item>
/// <item><c>A&lt;0|1&gt;</c>: 1 = AUTO, 0 = MANUALE.</item>
/// <item><c>B&lt;0..6&gt;</c>: posizione del filtro attiva.</item>
/// <item><c>N&lt;testo&gt;</c>: nominativo memorizzato nel firmware.</item>
/// <item><c>T1&lt;0|1&gt;</c>: OPERATE (1) / STANDBY (0).</item>
/// <item><c>U&lt;n&gt;</c>: temperatura in °C (anche con decimali).</item>
/// </list>
/// Il protocollo non fornisce letture di tensione o corrente: solo l'allarme di corrente (P6).</para>
///
/// <para><b>Cambio banda dalla frequenza della radio</b> (<see cref="FollowFrequency"/>): la frequenza va nella banda
/// radioamatoriale (limiti larghi, <see cref="ItalabBands"/>) e da lì, con una tabella modificabile, alla posizione
/// dell'amplificatore. Si comanda solo quando la radio CAMBIA banda (fuori banda nessun cambio); la banda deve restare
/// stabile per 400 ms; MAI durante la trasmissione (ON AIR dell'amplificatore o TX della radio). Se l'amplificatore è in
/// AUTO si manda prima <c>A0</c> (al massimo ogni 3 s), si aspetta 1 s, poi <c>B&lt;n&gt;</c> ogni 1,5 s finché
/// l'amplificatore non conferma con <c>B&lt;n&gt;</c>, al massimo 3 tentativi.</para>
///
/// <para><b>Errori della porta.</b> Dopo un errore di scrittura (o di lettura) la porta si chiude e si riapre (come
/// scollegare e ricollegare il cavo), mai durante ON AIR: si aspetta il ritorno in ricezione. Primo tentativo dopo 1,5 s,
/// poi ogni 5 s (nell'originale fino a 12 tentativi; qui senza limite salvo
/// <see cref="ItalabSettings.MaxReconnectAttempts"/>). Durante il reset i comandi vengono scartati.</para>
///
/// <para><b>Registro d'uso</b> facoltativo (<see cref="UsageLog"/>): eventi, trasmissioni, allarmi, ore di utilizzo.</para>
///
/// Thread: comandi accodati e scritti da un thread dedicato, lettura su un altro, un terzo thread gestisce cambio
/// banda, richieste iniziali e ricollegamento. Gli eventi arrivano da thread secondari: chi aggiorna l'interfaccia deve
/// passare al thread grafico (e conviene accorpare gli aggiornamenti: S1/S2 arrivano molte volte al secondo).
/// </summary>
public sealed class ItalabAmplifier : IDisposable
{
    public const int DefaultBaud = 115200;

    readonly ItalabTiming _tm;
    readonly Func<string, IPortTransport>? _factory;
    readonly object _lock = new();       // stato
    readonly object _connLock = new();   // apertura/chiusura (mai tenuto insieme a join dentro _lock)
    readonly Stopwatch _clock = Stopwatch.StartNew();
    Thread? _supervisor;
    volatile bool _disposed;

    sealed class Link
    {
        public IPortTransport T = null!;
        public BlockingCollection<string> Q = new();
        public Thread? Reader, Writer;
        public volatile bool Run = true;
        public readonly StringBuilder Rx = new();
    }

    Link? _link;
    ItalabSettings _settings;

    // ---- stato (sotto _lock) ----
    string _mode = "";
    bool? _operate, _auto;
    bool? _operateSaid;   // ultimo T1x arrivato dopo l'ultimo comando: l'ha detto l'amplificatore
    int _ampBand = -1;
    string _callsign = "";
    readonly bool[] _ind = new bool[8];
    double _rawF, _rawR, _temp = double.NaN;
    string _tempText = "";
    DateTime _lastMsg;
    readonly Queue<(long t, double f, double r)> _rawHist = new();

    // richieste iniziali
    readonly Queue<(long due, string text)> _queries = new();
    long _initDoneAt = long.MaxValue;

    // cambio banda
    int _lastHam = -2, _wantBand = -1, _bandTries;
    long _wantSince, _lastBandCmd = -1_000_000, _lastAutoCmd = -1_000_000;
    bool _radioTx;
    double _followKHz;

    // errori e ricollegamento
    bool _resetPending, _resetIsWrite, _reconnecting;
    string _resetWhy = "";
    long _resetSince, _reconnectDue, _lastLogTick;
    int _reconnectTries;
    bool _onAirWaitNoted;

    /// <param name="settings">porta, velocità, tabella delle bande, taratura…</param>
    /// <param name="timing">tempi del protocollo (null = quelli dell'originale)</param>
    /// <param name="transportFactory">per prove/simulatori: crea il trasporto (non aperto) per il nome della porta;
    /// null = porta seriale vera (Win32 "come jssc" su Windows, poi System.IO.Ports)</param>
    public ItalabAmplifier(ItalabSettings? settings = null, ItalabTiming? timing = null, Func<string, IPortTransport>? transportFactory = null)
    {
        _settings = Normalize(settings ?? new ItalabSettings());
        _tm = timing ?? ItalabTiming.Default;
        _factory = transportFactory;
    }

    // ================= proprietà ed eventi =================

    public ItalabSettings Settings { get { lock (_lock) return _settings; } }

    /// <summary>Registro d'uso facoltativo: impostarlo prima di Open. Viene avviato all'apertura e chiuso con Dispose.</summary>
    public ItalabUsageLog? UsageLog { get; set; }

    public bool IsConnected { get { lock (_lock) return _link != null && !_resetPending; } }

    /// <summary>Stato attuale (istantanea).</summary>
    public ItalabStatus Status { get { lock (_lock) return Snapshot(); } }

    /// <summary>Qualcosa è cambiato (messaggio ricevuto, comando, collegamento).</summary>
    public event Action<ItalabStatus>? StatusChanged;
    /// <summary>Spia di allarme (RESET, SWR, PWR, CURR, TEMP) accesa (true) o spenta (false): solo sui cambi.</summary>
    public event Action<ItalabIndicator, bool, ItalabStatus>? Fault;
    /// <summary>Porta collegata (true) o scollegata (false), con il messaggio in italiano.</summary>
    public event Action<bool, string>? ConnectionChanged;
    /// <summary>Messaggi informativi in italiano (reset della porta, banda non confermata…).</summary>
    public event Action<string>? Message;
    /// <summary>L'amplificatore non ha confermato la banda e il programma ha rinunciato a cambiarla (testo in italiano).</summary>
    public event Action<string>? BandGivenUp;
    /// <summary>Diagnosi: "TX testo" / "RX riga".</summary>
    public Action<string>? Trace { get; set; }

    // ================= collegamento =================

    /// <summary>Apre la porta (quella delle impostazioni o quella indicata). Lancia un'eccezione se non si apre.</summary>
    public void Open(string? port = null)
    {
        ThrowIfDisposed();
        lock (_lock)
        {
            if (port != null) _settings = _settings with { Port = port.Trim() };
            if (string.IsNullOrWhiteSpace(_settings.Port)) throw new ArgumentException("indicare la porta dell'amplificatore");
        }
        try { UsageLog?.Start(); } catch { }
        lock (_connLock)
        {
            lock (_lock) { _reconnecting = false; _resetPending = false; }
            CloseLink("cambio porta");
            try { OpenLink(); }
            catch (Exception ex)
            {
                string msg = $"errore {Settings.Port}: {ex.Message}";
                try { UsageLog?.PortError(msg); } catch { }
                throw new IOException(msg, ex);
            }
        }
        EnsureSupervisor();
    }

    /// <summary>Chiude la porta e annulla i ricollegamenti in corso.</summary>
    public void Close()
    {
        lock (_connLock)
        {
            lock (_lock) { _reconnecting = false; _resetPending = false; }
            CloseLink("chiusura");
        }
    }

    /// <summary>
    /// Nuove impostazioni (tabella bande, taratura, ricollegamento, banda automatica…). Il cambio di porta o velocità
    /// vale dalla prossima apertura: chiamare Open() per applicarlo subito.
    /// </summary>
    public void UpdateSettings(ItalabSettings settings)
    {
        lock (_lock)
        {
            _settings = Normalize(settings);
            if (!_settings.FollowBand) _wantBand = -1;
            _lastHam = -2;   // la tabella può essere cambiata: la prossima frequenza ricalcola la banda
        }
        RaiseStatus();
    }

    static ItalabSettings Normalize(ItalabSettings s) => s with
    {
        BandMap = ItalabBands.ValidMap(s.BandMap),
        Baud = s.Baud > 0 ? s.Baud : DefaultBaud,
        Calibration = s.Calibration ?? ItalabCalibration.Default,
    };

    void OpenLink()
    {
        var s = Settings;
        var (t, mode) = OpenTransport(s.Port, s.Baud, s.RaiseDtrRts);
        var link = new Link { T = t };
        lock (_lock)
        {
            _link = link;
            _mode = mode;
            ResetDeviceState();
            long now = Now;
            _queries.Clear();
            _queries.Enqueue((now + _tm.StartupDelayMs, ItalabProtocol.QueryCallsign));
            _queries.Enqueue((now + _tm.StartupDelayMs + _tm.QueryGapMs, ItalabProtocol.QueryBand));
            _queries.Enqueue((now + _tm.StartupDelayMs + 2L * _tm.QueryGapMs, ItalabProtocol.QueryAuto));
            _initDoneAt = now + _tm.StartupDelayMs + 3L * _tm.QueryGapMs;
            _lastHam = -2;   // la prossima frequenza riallinea la banda
        }
        link.Reader = new Thread(() => ReadLoop(link)) { IsBackground = true, Name = "YaContest Italab RX " + s.Port, Priority = ThreadPriority.AboveNormal };
        link.Writer = new Thread(() => WriteLoop(link)) { IsBackground = true, Name = "YaContest Italab TX " + s.Port };
        link.Reader.Start(); link.Writer.Start();
        string msg = $"connesso a {s.Port} ({mode})";
        try { UsageLog?.Connected(s.Port, mode); } catch { }
        Raise(() => ConnectionChanged?.Invoke(true, msg));
        RaiseStatus();
    }

    (IPortTransport t, string mode) OpenTransport(string name, int baud, bool raise)
    {
        if (_factory != null)
        {
            var t = _factory(name);
            t.Open();
            string mode = OperatingSystem.IsWindows() && t is Win32SerialTransport w ? w.Mode : t is SerialPortTransport ? ".NET" : t.GetType().Name;
            if (raise && t.HasControlLines && t is not Win32SerialTransport)
            {
                try { t.Dtr = true; t.Rts = true; }
                catch { mode += " (senza DTR/RTS)"; }
            }
            return (t, mode);
        }
        return OpenSerial(name, baud, raise);
    }

    /// <summary>
    /// Apre la porta vera come il programma originale: su Windows prima "come jssc" (API Win32), poi System.IO.Ports;
    /// DTR/RTS alzati se <paramref name="raise"/>, altrimenti (o se il driver li rifiuta) bassi.
    /// </summary>
    public static (IPortTransport Transport, string Mode) OpenSerial(string name, int baud = DefaultBaud, bool raise = true)
    {
        Exception? first = null;
        if (OperatingSystem.IsWindows())
        {
            var w = new Win32SerialTransport(name, baud, raise);
            try { w.Open(); return (w, w.Mode); }
            catch (Exception ex) { first = ex; w.Dispose(); }
        }
        var p = new SerialPortTransport(name, new SerialSettings(baud));
        try { p.Open(); }
        catch (Exception ex)
        {
            p.Dispose();
            if (first != null) throw new IOException($"{ex.Message} (apertura Win32: {first.Message})", ex);
            throw;
        }
        if (!raise) return (p, ".NET (senza DTR/RTS)");
        try { p.Dtr = true; p.Rts = true; return (p, ".NET"); }
        catch
        {
            try { p.Dtr = false; p.Rts = false; } catch { }
            return (p, ".NET (senza DTR/RTS)");
        }
    }

    void CloseLink(string why)
    {
        Link? l;
        lock (_lock)
        {
            l = _link;
            _link = null;
            _queries.Clear();
            _initDoneAt = long.MaxValue;
            ResetDeviceState();
        }
        if (l == null) return;
        l.Run = false;
        try { l.Q.CompleteAdding(); } catch { }
        try { l.T.Close(); } catch { }
        if (l.Writer != null && l.Writer != Thread.CurrentThread) l.Writer.Join(1000);
        if (l.Reader != null && l.Reader != Thread.CurrentThread) l.Reader.Join(1000);
        try { l.T.Dispose(); } catch { }
        try { UsageLog?.Disconnected(why); } catch { }
        Raise(() => ConnectionChanged?.Invoke(false, $"scollegato ({why})"));
        RaiseStatus();
    }

    /// <summary>Stato non più noto (porta chiusa o riaperta): come ClosePort dell'originale, più le spie.</summary>
    void ResetDeviceState()
    {
        Array.Clear(_ind, 0, _ind.Length);
        _ampBand = -1;
        _operate = _operateSaid = null; _auto = null;
        _rawF = _rawR = 0;
        _temp = double.NaN; _tempText = "";
        _wantBand = -1;
    }

    // ================= lettura e scrittura =================

    void ReadLoop(Link link)
    {
        var buf = new byte[4096];
        while (link.Run)
        {
            int n;
            try { n = link.T.Read(buf, 0, buf.Length, 100); }
            catch (Exception ex)
            {
                if (link.Run) LinkError(link, "lettura", ex.Message);
                return;
            }
            if (n <= 0) continue;
            OnData(link, Encoding.Latin1.GetString(buf, 0, n));
        }
    }

    void WriteLoop(Link link)
    {
        try
        {
            foreach (var text in link.Q.GetConsumingEnumerable())
            {
                if (!link.Run) break;
                lock (_lock) if (_resetPending) continue;   // durante il reset i comandi si scartano
                try
                {
                    var b = Encoding.Latin1.GetBytes(text);
                    link.T.Write(b, 0, b.Length);
                    Trace?.Invoke("TX " + text.Replace("\n", "\\n"));
                }
                catch (Exception ex)
                {
                    if (link.Run) LinkError(link, "scrittura", ex.Message);
                }
            }
        }
        catch (ObjectDisposedException) { }
        catch (InvalidOperationException) { }
    }

    void LinkError(Link link, string what, string error)
    {
        lock (_lock)
        {
            if (link != _link || _resetPending) return;
            _resetPending = true;
            _resetIsWrite = what == "scrittura";
            _resetWhy = $"errore di {what} ({error})";
            _resetSince = Now;
            _onAirWaitNoted = false;
        }
        string msg = $"{link.T.Name}: errore di {what} ({error}) -> reset della porta";
        try { UsageLog?.PortError(msg); } catch { }
        Raise(() => Message?.Invoke(msg));
        RaiseStatus();
    }

    void OnData(Link link, string chunk)
    {
        var lines = new List<string>();
        lock (link.Rx)
        {
            link.Rx.Append(chunk);
            string all = link.Rx.ToString();
            int nl;
            while ((nl = all.IndexOf('\n')) >= 0)
            {
                lines.Add(all[..nl]);
                all = all[(nl + 1)..];
            }
            link.Rx.Clear().Append(all.Length > 4096 ? "" : all);
        }
        foreach (var l in lines)
        {
            Trace?.Invoke("RX " + l.TrimEnd('\r'));
            var m = ItalabProtocol.Parse(l);
            if (m != null && link == _link) Apply(m);
        }
    }

    void Apply(ItalabMessage m)
    {
        (ItalabIndicator which, bool on)? fault = null;
        var log = UsageLog;
        lock (_lock)
        {
            _lastMsg = DateTime.UtcNow;
            switch (m)
            {
                case ItalabMessage.Indicator i:
                    int n = (int)i.Which;
                    bool changed = _ind[n] != i.On;
                    _ind[n] = i.On;
                    if (changed && i.Which != ItalabIndicator.OnAir) fault = (i.Which, i.On);
                    try { log?.Indicator(n, i.On); } catch { }
                    break;
                case ItalabMessage.Power p:
                    if (p.Forward) _rawF = p.Raw; else _rawR = p.Raw;
                    long now = Now;
                    _rawHist.Enqueue((now, _rawF, _rawR));
                    while (_rawHist.Count > 0 && now - _rawHist.Peek().t > 30_000) _rawHist.Dequeue();
                    try { log?.Power(_settings.Calibration.ForwardW(_rawF), _settings.Calibration.ReflectedW(_rawR)); } catch { }
                    break;
                case ItalabMessage.AutoMode a:
                    if (_auto != a.Auto) try { log?.AutoMode(a.Auto); } catch { }
                    _auto = a.Auto;
                    break;
                case ItalabMessage.Band b:
                    _ampBand = b.Position;
                    try { log?.Band(b.Position); } catch { }
                    break;
                case ItalabMessage.Callsign c:
                    _callsign = c.Text;
                    break;
                case ItalabMessage.Operate o:
                    if (_operate != o.On) try { log?.Operate(o.On); } catch { }
                    _operate = _operateSaid = o.On;
                    break;
                case ItalabMessage.Temperature t:
                    _temp = t.Celsius; _tempText = t.Text;
                    if (!double.IsNaN(t.Celsius)) try { log?.Temperature(t.Celsius); } catch { }
                    break;
            }
        }
        var st = Status;
        if (fault is { } f) Raise(() => Fault?.Invoke(f.which, f.on, st));
        Raise(() => StatusChanged?.Invoke(st));
    }

    // ================= comandi =================

    bool Send(string text)
    {
        Link? l;
        lock (_lock) { l = _link; if (l == null || _resetPending) return false; }
        try { l.Q.Add(text); return true; }
        catch (InvalidOperationException) { return false; }
    }

    bool Command(string cmd, string logText)
    {
        if (!Send(cmd + "\n")) return false;
        try { UsageLog?.Command(logText); } catch { }
        return true;
    }

    /// <summary>Invia una riga così com'è (diagnosi); aggiunge "\n" se <paramref name="newline"/>.</summary>
    public bool SendRaw(string text, bool newline = true) => Send(newline ? text + "\n" : text);

    /// <summary>OPERATE (true) o STANDBY (false). Lo stato mostrato cambia subito e viene confermato da T1x.</summary>
    public bool Operate(bool on)
    {
        lock (_lock) _operateSaid = null;   // prima del comando: la conferma può arrivare subito
        if (!Command(on ? ItalabProtocol.OperateOn : ItalabProtocol.OperateOff, on ? "OPERATE ON" : "OPERATE OFF")) return false;
        lock (_lock) _operate = on;
        RaiseStatus();
        return true;
    }

    public bool Standby() => Operate(false);

    /// <summary>Reset delle protezioni: "reset", 1 s, "reset_off".</summary>
    public async Task<bool> ResetAsync()
    {
        if (!Command(ItalabProtocol.Reset, "RESET")) return false;
        await Task.Delay(_tm.ResetPulseMs).ConfigureAwait(false);
        Send(ItalabProtocol.ResetOff + "\n");
        return true;
    }

    /// <summary>Ripete le richieste di stato (nominativo, banda, AUTO/MANUALE).</summary>
    public bool RequestState()
    {
        lock (_lock)
        {
            if (_link == null || _resetPending) return false;
            long now = Now;
            _queries.Clear();
            _queries.Enqueue((now, ItalabProtocol.QueryCallsign));
            _queries.Enqueue((now + _tm.QueryGapMs, ItalabProtocol.QueryBand));
            _queries.Enqueue((now + 2L * _tm.QueryGapMs, ItalabProtocol.QueryAuto));
        }
        return true;
    }

    /// <summary>
    /// Sceglie la posizione del filtro (0..6). In MANUALE il comando parte subito; in AUTO (se
    /// <paramref name="forceManual"/>) l'amplificatore viene prima messo in MANUALE e la banda confermata con i
    /// tentativi del cambio automatico; senza forceManual in AUTO non si fa niente (come il tasto dell'originale).
    /// </summary>
    public bool SetBand(int position, bool forceManual = true)
    {
        if (position < 0 || position >= ItalabBands.PositionCount) return false;
        bool sendNow;
        lock (_lock)
        {
            if (_link == null || _resetPending) return false;
            sendNow = _auto == false;
            if (!sendNow)
            {
                if (!forceManual) return false;
                _wantBand = position;
                _wantSince = Now - _tm.BandSettleMs;
                _bandTries = 0;
            }
            else _wantBand = -1;   // scelta a mano: vale finché la radio non cambia banda
        }
        if (sendNow) return Command(ItalabProtocol.Band(position), "banda " + ItalabBands.PositionName(position) + " m");
        RaiseStatus();
        return true;
    }

    /// <summary>Posizione per il nome della banda ("20", "40m"…), secondo la tabella delle impostazioni.</summary>
    public bool SetBand(string band, bool forceManual = true)
    {
        int p = ItalabBands.PositionForBand(band, Settings.BandMap);
        return p >= 0 && SetBand(p, forceManual);
    }

    /// <summary>Posizione per la frequenza in kHz, secondo la tabella delle impostazioni.</summary>
    public bool SetBandForKHz(double kHz, bool forceManual = true)
    {
        int p = ItalabBands.PositionForKHz(kHz, Settings.BandMap);
        return p >= 0 && SetBand(p, forceManual);
    }

    /// <summary>Mette l'amplificatore in AUTO (true) o MANUALE (false). Se lo stato non è noto non fa niente.</summary>
    public bool SetAuto(bool auto)
    {
        lock (_lock)
        {
            if (_auto == null || _auto == auto) return false;
        }
        return ToggleAuto();
    }

    /// <summary>Commuta AUTO ↔ MANUALE (comando A0, come il tasto AUTO).</summary>
    public bool ToggleAuto()
    {
        if (!Command(ItalabProtocol.ToggleAuto, "commutazione AUTO/MANUALE")) return false;
        lock (_lock)
        {
            _auto = _auto == false;   // MANUALE -> AUTO; AUTO o sconosciuto (supposto AUTO come nell'originale) -> MANUALE
            if (_auto == true) _wantBand = -1;
            _lastAutoCmd = Now;
        }
        RaiseStatus();
        return true;
    }

    /// <summary>
    /// Frequenza della radio in kHz (da chiamare a ogni lettura CAT, anche spesso): l'amplificatore viene commutato solo
    /// quando la radio cambia banda, dopo 400 ms di banda stabile e mai in trasmissione. Fuori banda non cambia niente.
    /// </summary>
    public void FollowFrequency(double kHz)
    {
        bool changed = false;
        lock (_lock)
        {
            _followKHz = kHz;
            if (!_settings.FollowBand) return;
            int ham = ItalabBands.HamBandIndexKHz(kHz);
            if (ham >= 0 && ham != _lastHam)
            {
                _lastHam = ham;
                int pos = _settings.BandMap[ham];
                if (pos >= 0)
                {
                    _wantBand = pos;
                    _wantSince = Now;
                    _bandTries = 0;
                    changed = true;
                }
            }
        }
        if (changed) RaiseStatus();
    }

    /// <summary>
    /// Si sta per trasmettere su questa frequenza: la banda si chiede subito, senza aspettare che il VFO si fermi, e coi tentativi da
    /// capo anche se prima si era rinunciato.
    /// </summary>
    public void BandNow(double kHz)
    {
        lock (_lock)
        {
            if (!_settings.FollowBand) return;
            int pos = ItalabBands.PositionForKHz(kHz, _settings.BandMap);
            if (pos < 0 || _wantBand < 0 && _ampBand == pos) return;
            if (_wantBand != pos) { _wantBand = pos; _bandTries = 0; _lastHam = ItalabBands.HamBandIndexKHz(kHz); _followKHz = kHz; }
            _wantSince = Now - _tm.BandSettleMs;
        }
        RaiseStatus();
    }

    /// <summary>L'amplificatore dice di essere sul filtro di questa frequenza (o la tabella dice di non cambiarlo mai per lei).</summary>
    public bool OnBand(double kHz)
    {
        lock (_lock)
        {
            int pos = ItalabBands.PositionForKHz(kHz, _settings.BandMap);
            return pos < 0 || _ampBand == pos && (_wantBand < 0 || _wantBand == pos);
        }
    }

    /// <summary>La radio trasmette (PTT dal programma o letto via CAT): il cambio banda aspetta la ricezione.</summary>
    public void SetTransmitting(bool tx)
    {
        bool changed;
        lock (_lock) { changed = _radioTx != tx; _radioTx = tx; }
        if (changed) RaiseStatus();
    }

    // ================= taratura =================

    /// <summary>Media di (v/255)² delle letture degli ultimi secondi: proporzionale alla potenza media.</summary>
    public (double f, double r, int n) RawPowerAverage(double seconds)
    {
        lock (_lock)
        {
            long from = Now - (long)(seconds * 1000);
            var pts = _rawHist.Where(p => p.t >= from).ToList();
            if (pts.Count == 0) return (0, 0, 0);
            return (pts.Average(p => Math.Pow(p.f / 255, 2)), pts.Average(p => Math.Pow(p.r / 255, 2)), pts.Count);
        }
    }

    /// <summary>Taratura con lo strumento esterno (media degli ultimi 5 s); se riesce viene applicata.</summary>
    public ItalabCalibrationResult Calibrate(double measuredSwr, double? measuredForwardW = null)
    {
        var (f, r, n) = RawPowerAverage(ItalabCalibrator.AverageSeconds);
        var res = ItalabCalibrator.Compute(f, r, n, Settings.Calibration, measuredSwr, measuredForwardW);
        if (res.Ok) ApplyCalibration(res.Calibration, res.Message);
        return res;
    }

    /// <summary>Nuovo fondo scala delle potenze (da salvare nelle impostazioni: <see cref="Settings"/>).</summary>
    public void ApplyCalibration(ItalabCalibration cal, string how = "taratura")
    {
        lock (_lock) _settings = _settings with { Calibration = cal };
        try { UsageLog?.Note("TARATURA", $"{how}: fondo scala diretta {ItalabUsageLog.Fmt(cal.ForwardFullScaleW, 0)} W, riflessa {ItalabUsageLog.Fmt(cal.ReflectedFullScaleW, 1)} W"); } catch { }
        RaiseStatus();
    }

    // ================= thread di supervisione =================

    void EnsureSupervisor()
    {
        lock (_lock)
        {
            if (_supervisor != null || _disposed) return;
            _supervisor = new Thread(SupervisorLoop) { IsBackground = true, Name = "YaContest Italab" };
            _supervisor.Start();
        }
    }

    void SupervisorLoop()
    {
        int sleep = Math.Clamp(Math.Min(_tm.BandTickMs, 50), 5, 50);
        long lastBand = 0;
        while (!_disposed)
        {
            try
            {
                long now = Now;
                SendDueQueries(now);
                HandleReset(now);
                if (now - lastBand >= _tm.BandTickMs) { lastBand = now; TryApplyBand(now); }
                if (now - _lastLogTick >= 1000) { _lastLogTick = now; try { UsageLog?.Tick(); } catch { } }
            }
            catch { /* il supervisore non deve mai fermarsi */ }
            Thread.Sleep(sleep);
        }
    }

    void SendDueQueries(long now)
    {
        var due = new List<string>();
        lock (_lock)
        {
            if (_link == null || _resetPending) return;
            while (_queries.Count > 0 && _queries.Peek().due <= now) due.Add(_queries.Dequeue().text);
        }
        foreach (var q in due) Send(q);   // senza '\n', come lo sketch originale
    }

    void HandleReset(long now)
    {
        bool close = false, reopen = false, waitNote = false;
        string why = "";
        lock (_lock)
        {
            if (_resetPending && _link != null)
            {
                // mai durante ON AIR (dopo un errore di scrittura la lettura funziona ancora): si aspetta la ricezione
                if (_resetIsWrite && _ind[(int)ItalabIndicator.OnAir] && now - _resetSince < 30_000)
                {
                    if (!_onAirWaitNoted) { _onAirWaitNoted = true; waitNote = true; }
                }
                else { close = true; why = _resetWhy; }
            }
            else if (_reconnecting && now >= _reconnectDue) reopen = true;
        }
        if (waitNote) Raise(() => Message?.Invoke($"{Settings.Port}: reset della porta dopo la trasmissione"));
        if (close)
        {
            lock (_connLock)
            {
                CloseLink("reset dopo " + why);
                lock (_lock)
                {
                    _resetPending = false;
                    if (_settings.AutoReconnect)
                    {
                        _reconnecting = true;
                        _reconnectTries = 0;
                        _reconnectDue = Now + _tm.FirstReconnectMs;
                    }
                }
            }
            return;
        }
        if (!reopen) return;
        lock (_connLock)
        {
            lock (_lock) if (!_reconnecting || _link != null) return;
            string port = Settings.Port;
            try
            {
                OpenLink();
                lock (_lock) _reconnecting = false;
                Raise(() => Message?.Invoke($"connesso a {port} dopo il reset"));
            }
            catch (Exception ex)
            {
                bool giveUp;
                int tries;
                lock (_lock)
                {
                    tries = ++_reconnectTries;
                    giveUp = _settings.MaxReconnectAttempts > 0 && tries >= _settings.MaxReconnectAttempts;
                    if (giveUp) _reconnecting = false;
                    else _reconnectDue = Now + _tm.ReconnectMs;
                }
                string msg = giveUp
                    ? $"{port}: reset non riuscito, scollega e ricollega il cavo e riapri la porta ({ex.Message})"
                    : $"{port}: riapertura in corso (tentativo {tries + 1})… ({ex.Message})";
                if (giveUp) try { UsageLog?.PortError($"{port}: reset non riuscito"); } catch { }
                Raise(() => Message?.Invoke(msg));
            }
        }
    }

    /// <summary>Ogni 200 ms: invia all'amplificatore il cambio banda in attesa, se è sicuro farlo.</summary>
    void TryApplyBand(long now)
    {
        string? send = null, logText = null, note = null;
        bool status = false;
        lock (_lock)
        {
            if (_wantBand < 0 || _link == null || _resetPending) return;
            if (now - _wantSince < _tm.BandSettleMs) return;                       // banda stabile (VFO che scorre)
            if (_ind[(int)ItalabIndicator.OnAir] || _radioTx) return;            // mai durante la trasmissione
            if (_ampBand == _wantBand) { _wantBand = -1; status = true; }        // fatto: l'operatore torna libero
            else if (_auto != false)
            {
                // AUTO (o non ancora noto dopo le richieste iniziali): i comandi banda valgono solo in MANUALE
                if (_auto == null && now < _initDoneAt) return;
                if (now - _lastAutoCmd < _tm.AutoToggleGuardMs) return;
                send = ItalabProtocol.ToggleAuto;
                logText = "MANUALE (banda dalla radio)";
                _lastAutoCmd = now;
                _auto = false;
                status = true;
            }
            else if (now - _lastAutoCmd < _tm.AfterAutoToggleMs || now - _lastBandCmd < _tm.BandRetryMs) return;
            else if (_bandTries >= _tm.BandMaxTries)
            {
                note = $"l'amplificatore non conferma la banda {ItalabBands.PositionName(_wantBand)} m: rinuncio";
                _wantBand = -1;
                status = true;
            }
            else
            {
                send = ItalabProtocol.Band(_wantBand);
                logText = $"banda {ItalabBands.PositionName(_wantBand)} m dalla radio ({ItalabBands.MHz((long)Math.Round(_followKHz * 1000))})";
                _lastBandCmd = now;
                _bandTries++;
            }
        }
        if (send != null) Command(send, logText ?? send);
        if (note != null)
        {
            try { UsageLog?.Note("SORGENTE BANDA", note); } catch { }
            Raise(() => Message?.Invoke(note));
            Raise(() => BandGivenUp?.Invoke(note));
        }
        if (status) RaiseStatus();
    }

    // ================= utilità =================

    long Now => _clock.ElapsedMilliseconds;

    ItalabStatus Snapshot()
    {
        var cal = _settings.Calibration;
        double fw = cal.ForwardW(_rawF), rw = cal.ReflectedW(_rawR);
        double swr = ItalabStatus.ComputeSwr(fw, rw);
        return new ItalabStatus
        {
            Connected = _link != null && !_resetPending,
            PortName = _link != null ? _settings.Port : "",
            LinkMode = _link != null ? _mode : "",
            Operate = _operate,
            OperateConfirmed = _operate != null && _operate == _operateSaid,
            Auto = _auto,
            Band = _ampBand,
            Callsign = _callsign,
            ResetIndicator = _ind[2],
            OnAir = _ind[3],
            SwrAlarm = _ind[4],
            PwrAlarm = _ind[5],
            CurrAlarm = _ind[6],
            TempAlarm = _ind[7],
            RawForward = _rawF,
            RawReflected = _rawR,
            ForwardW = fw,
            ReflectedW = rw,
            Swr = swr,
            SwrHigh = !double.IsNaN(swr) && swr >= _settings.SwrWarning,
            TemperatureC = _temp,
            TemperatureText = _tempText,
            PendingBand = _wantBand,
            RadioTx = _radioTx,
            FollowKHz = _followKHz,
            LastMessageUtc = _lastMsg,
        };
    }

    void RaiseStatus()
    {
        var st = Status;
        Raise(() => StatusChanged?.Invoke(st));
    }

    static void Raise(Action a)
    {
        try { a(); } catch { /* un gestore difettoso non deve fermare l'amplificatore */ }
    }

    void ThrowIfDisposed()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(ItalabAmplifier));
    }

    public void Dispose()
    {
        if (_disposed) return;
        Close();
        _disposed = true;
        var s = _supervisor;
        if (s != null && s != Thread.CurrentThread) s.Join(1000);
        try { UsageLog?.Stop(); } catch { }
    }
}
