// YA-CONTEST — GPL-3.0-or-later
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using YaContest.Core.Model;

namespace YaContest.Core.MultiOp;

/// <summary>Configurazione del collegamento fra istanze.</summary>
public sealed class PeerLinkOptions
{
    /// <summary>Nome della stazione (unico nella rete, es. "RUN1", "MULT"): prefisso dei Gid dei QSO.</summary>
    public string Station { get; set; } = "";
    public string Operator { get; set; } = "";
    /// <summary>Contest in corso (es. "CQWWCW"): un'istanza con un contest diverso viene rifiutata.</summary>
    public string ContestId { get; set; } = "";
    public string Version { get; set; } = "";
    /// <summary>Segreto condiviso: se impostato ogni messaggio è firmato (HMAC-SHA256). Consigliato, obbligatorio via internet.</summary>
    public string Secret { get; set; } = "";
    /// <summary>Vero = questa istanza è il master (server TCP); falso = si collega a <see cref="MasterHost"/>.</summary>
    public bool IsMaster { get; set; }
    public string MasterHost { get; set; } = "";
    /// <summary>Porta TCP (master: in ascolto, 0 = scelta dal sistema; client: del master).</summary>
    public int Port { get; set; } = PeerProtocol.DefaultPort;
    public IPAddress BindAddress { get; set; } = IPAddress.Any;
    /// <summary>Regole di interlock applicate dal master.</summary>
    public InterlockRules Rules { get; set; } = InterlockPresets.Unlimited;
    /// <summary>Progressivi per banda (VHF IARU) invece di un'unica sequenza.</summary>
    public bool SerialPerBand { get; set; }
    /// <summary>Il contest ha i QTC (WAE): si avvisa se dall'altra parte c'è una versione che non li scambia.</summary>
    public bool UsesQtc { get; set; }
    /// <summary>I QTC li manda una postazione sola, scelta sulla principale (<see cref="QtcTurn"/>). Le secondarie seguono la principale.</summary>
    public bool QtcOneStation { get; set; }
    /// <summary>Impronta delle regole del contest di questo log: se dall'altra parte sono diverse si avvisa. Vuota = non si confronta.</summary>
    public string Defs { get; set; } = "";
    /// <summary>Nominativo scritto nel log, per il controllo di <see cref="LogCheck"/>.</summary>
    public string LogCall { get; set; } = "";
    /// <summary>Ogni postazione col suo nominativo (IAC in gruppo): un nominativo diverso non è un errore.</summary>
    public bool OwnCalls { get; set; }
    /// <summary>La chiave di questo PC e i PC di fiducia (<see cref="PeerTrust"/>); null = come le versioni vecchie, conta solo la parola.</summary>
    public PeerIdentity? Identity { get; set; }
    public PeerTrust? Trust { get; set; }
    /// <summary>Quanto si aspetta che l'operatore della principale accetti un PC nuovo.</summary>
    public TimeSpan JoinTimeout { get; set; } = TimeSpan.FromMinutes(3);
    /// <summary>Dopo un rifiuto, per quanto non si ascoltano altre richieste dallo stesso indirizzo.</summary>
    public TimeSpan RefusedPause { get; set; } = TimeSpan.FromMinutes(2);
    /// <summary>Annuncia la postazione principale in rete locale (UDP) e ascolta gli annunci: così le secondarie trovano quella nuova,
    /// e una principale si accorge se ce n'è già un'altra.</summary>
    public bool Discovery { get; set; }
    public int DiscoveryPort { get; set; } = PeerProtocol.DefaultPort;
    /// <summary>Destinatari dell'annuncio (null = broadcast di ogni scheda di rete).</summary>
    public IReadOnlyList<IPEndPoint>? DiscoveryTargets { get; set; }
    public TimeSpan DiscoveryInterval { get; set; } = TimeSpan.FromSeconds(2);
    /// <summary>Distingue questo programma acceso da un altro PC con lo stesso nome di postazione.</summary>
    public string Instance { get; set; } = ProcessInstance;
    static readonly string ProcessInstance = Guid.NewGuid().ToString("N");
    /// <summary>Se il master non risponde, la trasmissione è permessa (con avviso) invece di essere bloccata.</summary>
    public bool FailOpenWhenDisconnected { get; set; } = true;
    /// <summary>Lo stesso anche quando la principale è in un'altra casa: di serie no, perché lì una linea caduta non vuol dire che le altre tacciono.</summary>
    public bool AloneWhenFar { get; set; }
    /// <summary>Collegamento cifrato con chi lo sa fare (serve <see cref="Identity"/>).</summary>
    public bool Cipher { get; set; } = true;
    /// <summary>Niente collegamenti in chiaro, nemmeno in rete locale: le versioni vecchie restano fuori.</summary>
    public bool CipherOnly { get; set; }
    /// <summary>Principale: ascolta anche chi viene da internet, su una porta sua (0 = scelta dal sistema). Spento di serie.</summary>
    public bool InternetListen { get; set; }
    public int InternetPort { get; set; } = PeerProtocol.DefaultInternetPort;
    /// <summary>L'indirizzo della principale è fuori casa? (le prove ne mettono uno finto)</summary>
    public Func<string, bool> IsInternet { get; set; } = PeerPlace.IsInternetHost;
    public TimeSpan PingInterval { get; set; } = TimeSpan.FromSeconds(3);
    /// <summary>Ora del PC mandata agli altri per il confronto degli orologi.</summary>
    public Func<DateTime> Clock { get; set; } = () => DateTime.UtcNow;
    public TimeSpan PeerTimeout { get; set; } = TimeSpan.FromSeconds(12);
    public TimeSpan ReconnectMinDelay { get; set; } = TimeSpan.FromSeconds(1);
    public TimeSpan ReconnectMaxDelay { get; set; } = TimeSpan.FromSeconds(30);
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(3);
    /// <summary>Durata del permesso di trasmettere senza segni di vita della stazione.</summary>
    public TimeSpan TxLeaseTimeout { get; set; } = TimeSpan.FromSeconds(15);
    /// <summary>QSO per messaggio nella sincronizzazione. Pochi: una versione vecchia si crede scollegata se un messaggio solo ci mette più di <see cref="PeerTimeout"/>,
    /// e fra un pezzo e l'altro passano i permessi di trasmettere e i progressivi.</summary>
    public int SyncChunk { get; set; } = 50;
}

/// <summary>
/// Collegamento fra istanze di YA-CONTEST (rete locale o internet): un'istanza fa da master (server TCP), le altre si
/// collegano. Si scambiano QSO (aggiunta/modifica/cancellazione, risolti con "vince l'ultima"), progressivi assegnati dal
/// master, chat, stato delle stazioni e il "gettone" di trasmissione dell'interlock multi-operatore; a ogni (ri)connessione
/// il log viene risincronizzato nei due sensi. I client si ricollegano da soli con attesa crescente.
/// Gli eventi arrivano da thread di rete: l'interfaccia deve riportarli sul proprio thread (Dispatcher.UIThread.Post).
/// </summary>
/// <example>
/// var link = new PeerLink(new PeerLinkOptions { Station = "RUN1", IsMaster = true, Rules = InterlockPresets.CqWwMultiSingle });
/// link.QsoChanged += c => ...; link.Start();
/// // dopo session.Add(q):  link.PublishAdd(q);   dopo session.Update(q): link.PublishUpdate(q);   dopo Delete: link.PublishDelete(id);
/// </example>
public sealed partial class PeerLink : IDisposable
{
    readonly object _lock = new();
    readonly Dictionary<string, PeerConnection> _clients = new(StringComparer.OrdinalIgnoreCase);   // master
    readonly Dictionary<string, StationStatus> _peers = new(StringComparer.OrdinalIgnoreCase);
    readonly Dictionary<string, int> _serials = new(StringComparer.OrdinalIgnoreCase);
    readonly ConcurrentDictionary<long, TaskCompletionSource<int?>> _serialWait = new();
    readonly ConcurrentDictionary<long, TaskCompletionSource<TxDecision?>> _txWait = new();
    volatile IReadOnlyList<TxLease> _holders = Array.Empty<TxLease>();   // client: chi trasmette, secondo il master
    volatile InterlockRules? _masterRules;
    readonly ConcurrentQueue<PeerProtocol.ChatBody> _chatQueue = new();
    StationStatus _self;
    volatile PeerConnection? _conn;              // client
    TcpListener? _listener;
    CancellationTokenSource? _cts;
    readonly List<Task> _tasks = new();
    long _reqId;
    bool _selfTransmitting;
    volatile bool _selfCq, _selfQso;   // che cosa sta mandando questa stazione
    PeerDiscovery? _announce, _listen;
    DiscoveredMaster? _rival;
    DateTime _startUtc;
    DateTime? _downSince;
    readonly SemaphoreSlim _wake = new(0, 1);
    volatile bool _joined;             // client: i due log si possono fondere, lo scambio dei QSO è cominciato
    volatile LogDifference? _joinAsk;
    string _masterStation = "", _refused = "", _noQtc = "", _oldLog = "", _otherDefs = "";

    public PeerLinkOptions Options { get; }
    public PeerLog Log { get; }
    /// <summary>Interlock di trasmissione (solo sul master; i client lo interrogano via rete con RequestTransmitAsync).</summary>
    public TransmitInterlock? Interlock { get; }
    public bool IsMaster => Options.IsMaster;
    public string Station => Log.Station;
    /// <summary>Porta TCP effettiva (master: quella in ascolto, utile se Options.Port = 0).</summary>
    public int Port { get; private set; }
    /// <summary>Client: collegato e sincronizzato. Master: in ascolto.</summary>
    public bool IsConnected { get; private set; }
    public string StatusText { get; private set; } = "Non attivo";
    /// <summary>Master: chiamato per il primo progressivo di una banda (es. b => session.NextSerial(b) - 1); il master usa il massimo fra questo e il log condiviso.</summary>
    public Func<string, int>? SerialFloor { get; set; }
    /// <summary>Messaggi scartati (firma errata, ripetuti...), per diagnosi.</summary>
    public int DroppedMessages { get; private set; }

    /// <summary>QSO aggiunto, modificato o cancellato da un'altra istanza.</summary>
    public event Action<PeerQsoChange>? QsoChanged;
    /// <summary>QTC aggiunto, corretto o cancellato da un'altra istanza (il suo Gid): vedi <see cref="QtcShare"/>.</summary>
    public event Action<string>? QtcChanged;
    /// <summary>Nominativi corretti su un'altra postazione (vecchio → nuovo). Chi li riceve li applica e non li rimanda: agli altri li gira la principale.</summary>
    public event Action<Dictionary<string, string>>? CallsCorrected;
    public event Action<PeerChatMessage>? ChatReceived;
    /// <summary>Ora di un'altra postazione a confronto: nome, T1 (di qui), T2 e T3 (di là), T4 (di qui).</summary>
    public event Action<string, DateTime, DateTime, DateTime, DateTime>? ClockSample;
    /// <summary>Nuovo stato di una stazione (banda, modo, trasmissione...).</summary>
    public event Action<StationStatus>? StatusReceived;
    /// <summary>Cambia l'elenco delle stazioni collegate.</summary>
    public event Action<IReadOnlyList<StationStatus>>? PeersChanged;
    /// <summary>Testo di stato del collegamento ("Collegato a ...", "Riconnessione fra 4 s"...).</summary>
    public event Action<string>? StateChanged;
    /// <summary>Fine di una risincronizzazione completa del log (client: numero di QSO cambiati localmente; master: QSO del log).</summary>
    public event Action<int>? SyncCompleted;
    /// <summary>Cambiano le stazioni che hanno il permesso di trasmettere.</summary>
    public event Action<IReadOnlyList<TxLease>>? TransmitHoldersChanged;
    /// <summary>Il CQ in aria va interrotto, la stazione indicata deve mandare un messaggio di QSO.</summary>
    public event Action<string>? CqPreempted;
    /// <summary>Secondaria: la postazione principale è un'altra, con questo indirizzo; il collegamento ci va da solo.</summary>
    public event Action<DiscoveredMaster>? MasterMoved;

    /// <summary>Secondaria: il log di qui non sembra quello della principale. Finché non si chiama <see cref="Join"/> non si scambiano QSO.</summary>
    public event Action<LogDifference>? JoinAsked;
    public LogDifference? JoinPending => _joinAsk;

    /// <summary>L'operatore ha scelto di unire i due log.</summary>
    public void Join()
    {
        if (_joinAsk is not { } d) return;
        Log.LogId = d.Theirs.Id; _joinAsk = null;   // se intanto la rete è caduta, alla prossima connessione non si chiede più
        if (_conn is { } c) SendLog(c);
    }

    /// <summary>Il log parte senza fermare la lettura: su una linea lenta ci vogliono minuti, e intanto i segni di vita dell'altro vanno letti.</summary>
    void SendLog(PeerConnection conn) { _joined = true; _ = Task.Run(() => JoinAsync(conn)); }

    /// <summary>Da un'altra casa pezzi più piccoli: in mezzo devono passare i permessi di trasmettere e i segni di vita.</summary>
    int ChunkFor(PeerConnection conn) => Math.Max(1, conn.Far ? Math.Min(Options.SyncChunk, 10) : Options.SyncChunk);

    /// <summary>Il proprio log, a pezzi: il master fonde e risponde con il log completo.</summary>
    async Task JoinAsync(PeerConnection conn)
    {
        await SendCountriesAsync(conn).ConfigureAwait(false);   // prima dei QSO: si contano già col paese giusto
        await conn.SendAsync(PeerProtocol.QtcSync, new PeerProtocol.QtcBody { Records = Log.Qtcs.Snapshot() }).ConfigureAwait(false);   // un master vecchio li ignora
        var mine = Log.Snapshot();
        int chunk = ChunkFor(conn);
        for (int i = 0; ; i += chunk)
        {
            bool final = i + chunk >= mine.Count;
            await conn.SendAsync(PeerProtocol.Sync, new PeerProtocol.SyncBody { Records = mine.Skip(i).Take(chunk).ToList(), Final = final }).ConfigureAwait(false);
            if (final) break;
        }
    }

    /// <summary>La connessione su cui viaggiano i QSO; null anche mentre si aspetta di sapere se i log si uniscono.</summary>
    PeerConnection? LogConn => _joined ? _conn : null;

    /// <summary>Secondaria: da quando la postazione principale non risponde; null = collegata, o rifiutata con un motivo suo.</summary>
    public DateTime? DownSinceUtc { get { lock (_lock) return _downSince; } }
    /// <summary>Secondaria: nome dell'ultima postazione principale a cui è stata collegata.</summary>
    public string MasterStation => _masterStation;
    /// <summary>Principale: un'altra postazione lo è già e ha la precedenza (annuncio degli ultimi secondi). Host vuoto = lo ha detto una secondaria.</summary>
    public DiscoveredMaster? Rival { get { lock (_lock) return _rival is { } r && (DateTime.UtcNow - r.SeenUtc).TotalSeconds < (r.Host.Length > 0 ? 10 : 60) ? r : null; } }

    /// <summary>Resta principale: da adesso ha la precedenza questa, e l'altra si trova la domanda.</summary>
    public void KeepMaster()
    {
        lock (_lock) { Log.Term = Math.Max(Log.Term, _rival?.Term ?? 0) + 1; _rival = null; }
        _announce?.Update(Log.Term, _startUtc, Options.Instance);
    }

    void StartDiscovery()
    {
        if (!Options.Discovery) return;
        try
        {
            _listen = PeerDiscovery.CreateListener(Options.DiscoveryPort);
            _listen.MasterFound += OnMasterSeen;
            _listen.Start();
        }
        catch (SocketException) { _listen = null; /* porta UDP occupata da un altro programma: senza annunci vale l'indirizzo scritto */ }
        if (!IsMaster) return;
        _announce = PeerDiscovery.CreateAnnouncer(Station, Options.ContestId, Port, Options.Version, Options.Secret.Length > 0, Options.DiscoveryPort, Options.DiscoveryTargets, PeerWord.Group(Options.Secret), Options.LogCall);
        _announce.Interval = Options.DiscoveryInterval;
        _announce.Update(Log.Term, _startUtc, Options.Instance);
        _announce.Start();
    }

    void OnMasterSeen(DiscoveredMaster m)
    {
        if (m.Instance == Options.Instance || Same(m.Station, Station) || !Same(m.ContestId, Options.ContestId)) return;
        bool net = m.SameNetwork(Options.Secret);
        if (IsMaster)
        {
            // parola diversa ma stesso nominativo e stessa gara: sono comunque due principali della stessa stazione
            if (!net && !(m.Call.Length > 0 && Same(m.Call, Options.LogCall))) return;
            lock (_lock) if (m.Beats(Log.Term, Options.Instance)) _rival = m;
            return;
        }
        if (!net || _conn != null || m.Term < Log.Term || m.Host == Options.MasterHost && m.Port == Options.Port) return;
        bool other = m.Term > Log.Term || _masterStation.Length > 0 && !Same(m.Station, _masterStation);
        Options.MasterHost = m.Host; Options.Port = m.Port;
        try { _wake.Release(); } catch (SemaphoreFullException) { }
        if (other) Raise(MasterMoved, m);
    }

    public PeerLink(PeerLinkOptions options, PeerLog? log = null)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
        Log = log ?? new PeerLog(options.Station);
        _self = new StationStatus { Station = Log.Station, Operator = options.Operator, Version = options.Version, QtcTo = "", TimeUtc = DateTime.UtcNow };
        if (options.IsMaster)
        {
            Interlock = new TransmitInterlock(options.Rules, Log.TxEntries) { LeaseTimeout = options.TxLeaseTimeout };
            Interlock.HoldersChanged += OnHoldersChanged;
            Interlock.CqMustStop += (station, other) =>
            {
                if (Same(station, Station)) { StopCq(other); return; }
                PeerConnection? c;
                lock (_lock) _clients.TryGetValue(station, out c);
                _ = c?.SendAsync(PeerProtocol.StopCq, new PeerProtocol.StopCqBody { For = other });
            };
        }
    }

    /// <summary>Stazioni note (compresa questa).</summary>
    public IReadOnlyList<StationStatus> Peers
    {
        get { lock (_lock) return new[] { _self.Clone() }.Concat(_peers.Values.Where(p => !Same(p.Station, Station)).Select(p => p.Clone())).ToList(); }
    }

    static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    void Raise<T>(Action<T>? ev, T arg)
    {
        if (ev == null) return;
        foreach (Action<T> h in ev.GetInvocationList())
            try { h(arg); } catch (Exception) { /* un gestore che fallisce non deve fermare la rete */ }
    }

    void SetState(string s) { StatusText = s; Raise(StateChanged, s); }

    // ===================== avvio / arresto =====================

    public void Start()
    {
        if (_cts != null) return;
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;
        _startUtc = DateTime.UtcNow;
        if (IsMaster)
        {
            _listener = new TcpListener(Options.BindAddress, Options.Port);
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            IsConnected = true;
            SetState($"Master in ascolto sulla porta {Port}");
            var lan = _listener;
            _tasks.Add(Task.Run(() => AcceptLoopAsync(lan, false, ct)));
            StartInternet(ct);
            _tasks.Add(Task.Run(() => MasterTimerAsync(ct)));
        }
        else
        {
            if (string.IsNullOrWhiteSpace(Options.MasterHost)) throw new InvalidOperationException("Indirizzo del master non impostato");
            Port = Options.Port; _far |= Options.IsInternet(Options.MasterHost);
            _tasks.Add(Task.Run(() => ClientLoopAsync(ct)));
            _tasks.Add(Task.Run(() => TxWatchAsync(ct)));
        }
        StartDiscovery();
    }

    public void Stop()
    {
        var cts = _cts;
        if (cts == null) return;
        cts.Cancel();
        try { _listener?.Stop(); } catch { }
        try { _farListener?.Stop(); } catch { }
        _farListener = null; InternetPort = 0;
        _announce?.Dispose(); _listen?.Dispose(); _announce = _listen = null;
        PeerConnection[] all;
        lock (_lock) { all = _clients.Values.ToArray(); _clients.Clear(); }
        foreach (var c in all) c.Dispose();
        _conn?.Dispose();
        try { Task.WaitAll(_tasks.ToArray(), 3000); } catch { }
        _tasks.Clear();
        _cts = null; cts.Dispose();
        IsConnected = false;
        FailPending();
        SetState("Non attivo");
    }

    public void Dispose() => Stop();

    // ===================== API per l'interfaccia =====================

    /// <summary>Pubblica un QSO appena registrato nel log locale (con l'Id già assegnato da ContestSession).</summary>
    public SharedQso PublishAdd(Qso q) => Publish(PeerChangeKind.Added, q, q.Id);
    /// <summary>Pubblica la modifica di un QSO (anche se registrato da un'altra stazione: il Gid si ricava dall'Id locale).</summary>
    public SharedQso PublishUpdate(Qso q) => Publish(PeerChangeKind.Updated, q, q.Id);
    /// <summary>Pubblica la cancellazione del QSO con l'Id locale indicato.</summary>
    public SharedQso PublishDelete(long localId) => Publish(PeerChangeKind.Deleted, null, localId);

    SharedQso Publish(PeerChangeKind kind, Qso? q, long localId)
    {
        var rec = Log.RecordLocal(kind, q, localId);
        var body = new PeerProtocol.QsoBody { Rec = rec };
        if (IsMaster) Broadcast(PeerProtocol.QsoMsg, body, except: null);
        else _ = LogConn?.SendAsync(PeerProtocol.QsoMsg, body);   // se fallisce, rimedia la risincronizzazione alla riconnessione
        return rec;
    }

    /// <summary>Dice alle altre postazioni collegate i nominativi corretti qui; finisce quando il messaggio è partito. Chi è scollegato non lo saprà.</summary>
    public Task PublishCalls(Dictionary<string, string> to)
    {
        var body = new PeerProtocol.CallsBody { To = to };
        return IsMaster ? BroadcastAsync(PeerProtocol.Calls, body, except: null) : LogConn?.SendAsync(PeerProtocol.Calls, body) ?? Task.CompletedTask;
    }

    /// <summary>Manda alle altre postazioni un QTC già registrato in <see cref="PeerLog.Qtcs"/>; se è scollegato rimedia la risincronizzazione.</summary>
    public void PublishQtc(SharedQtc rec)
    {
        var body = new PeerProtocol.QtcBody { Records = { rec } };
        if (IsMaster) Broadcast(PeerProtocol.QtcMsg, body, except: null);
        else _ = LogConn?.SendAsync(PeerProtocol.QtcMsg, body);
    }

    /// <summary>QTC arrivati dalla rete: il master li gira agli altri.</summary>
    void ApplyQtcs(PeerProtocol.QtcBody? body, PeerConnection? from)
    {
        var changed = (body?.Records ?? new()).Where(Log.Qtcs.Apply).ToList();
        if (changed.Count == 0) return;
        if (IsMaster) Broadcast(PeerProtocol.QtcMsg, new PeerProtocol.QtcBody { Records = changed }, from);
        foreach (var r in changed) Raise(QtcChanged, r.Gid);
    }

    /// <summary>Messaggio di chat; <paramref name="to"/> vuoto = a tutti. Se scollegato resta in coda.</summary>
    public void SendChat(string text, string to = "", PassedCall? pass = null)
    {
        var m = new PeerProtocol.ChatBody { From = Station, To = to ?? "", Text = text ?? "", TimeUtc = DateTime.UtcNow, Pass = pass };
        if (IsMaster) DeliverChat(m, null);
        else
        {
            var c = _conn;
            if (c != null && c.Synced) _ = c.SendAsync(PeerProtocol.Chat, m);
            else { _chatQueue.Enqueue(m); while (_chatQueue.Count > 200) _chatQueue.TryDequeue(out _); }
        }
    }

    /// <summary>Aggiorna lo stato di questa stazione (banda, modo, frequenza, ruolo, trasmettitore, in trasmissione).</summary>
    public void UpdateStatus(StationStatus st)
    {
        var s = st.Clone();
        s.Station = Station; s.Version = Options.Version; s.TimeUtc = DateTime.UtcNow; s.QtcTo ??= "";
        if (s.Operator.Length == 0) s.Operator = Options.Operator;
        lock (_lock) _self = s;
        if (IsMaster) Broadcast(PeerProtocol.Status, s, null);
        else _ = _conn?.SendAsync(PeerProtocol.Status, s);
    }

    /// <summary>
    /// Chiede al master il prossimo progressivo da inviare. Null se il master non è raggiungibile:
    /// l'interfaccia usa allora il proprio contatore locale.
    /// </summary>
    public async Task<int?> RequestSerialAsync(string band, CancellationToken ct = default)
    {
        if (IsMaster) return AllocateSerial(band);
        var c = LogConn;
        if (c == null || !c.IsOpen) return null;
        long id = Interlocked.Increment(ref _reqId);
        var tcs = new TaskCompletionSource<int?>(TaskCreationOptions.RunContinuationsAsynchronously);
        _serialWait[id] = tcs;
        try
        {
            if (!await c.SendAsync(PeerProtocol.SerialReq, new PeerProtocol.SerialReqBody { Id = id, Band = band ?? "" }).ConfigureAwait(false)) return null;
            return await WaitAsync(tcs.Task, Options.RequestTimeout, ct, null).ConfigureAwait(false);
        }
        finally { _serialWait.TryRemove(id, out _); }
    }

    /// <summary>
    /// Chiede il permesso di trasmettere (interlock). Va chiamato a ogni passaggio in trasmissione; durante la
    /// trasmissione il permesso si rinnova da solo finché la stazione è collegata; a fine trasmissione <see cref="ReleaseTransmit"/>.
    /// </summary>
    /// <param name="tx">Numero del trasmettitore (Qso.Radio): MS 1 = run, 2 = mult; M2 1/2.</param>
    /// <param name="isNewMult">Il corrispondente è un nuovo moltiplicatore? (null = non si sa, es. CQ)</param>
    /// <param name="mode">Modo in cui si trasmette (regole «banda e modo»)</param>
    /// <param name="cq">È un CQ? (falso = messaggio di QSO, null = altro). Il QSO interrompe il CQ dell'altra radio e, con un operatore solo,
    /// dietro un altro messaggio di QSO aspetta: <see cref="TxDecision.Wait"/>.</param>
    public async Task<TxDecision> RequestTransmitAsync(string band, int tx = 1, bool? isNewMult = null, Mode? mode = null, bool? cq = null, CancellationToken ct = default)
    {
        var d = await AskTransmitAsync(band, tx, isNewMult, mode, cq, ct).ConfigureAwait(false);
        if (d.Allowed)
        {
            if (cq != true) _selfQso = true;
            _selfCq = !_selfQso;
            if (IsMaster) _selfTransmitting = true;
        }
        return d;
    }

    /// <summary>Le stazioni col permesso di trasmettere in questo momento.</summary>
    public IReadOnlyList<TxLease> Holders => IsMaster ? Interlock!.Holders : _holders;

    /// <summary>Questa stazione sta trasmettendo (per chi aspetta che smetta).</summary>
    public bool OnAir(string station) => Holders.Any(h => Same(h.Station, station));
    /// <summary>Un'altra stazione, qualunque, sta trasmettendo.</summary>
    public bool OthersOnAir => Holders.Any(h => !Same(h.Station, Station));

    /// <summary>Quello che questa postazione sta mandando è un CQ.</summary>
    public bool CallingCq => _selfCq;

    /// <summary>Chi deve finire prima che parta il CQ automatico di qui: vedi <see cref="CqTurn.WaitsFor"/>.</summary>
    public (string Station, string Call)? CqWaitsFor(string band, int tx, Mode mode) => CqTurn.WaitsFor(Rules, Station, band, tx, mode, Peers, Holders, DateTime.UtcNow);

    /// <summary>Ordine arrivato in ritardo, col CQ già finito o con un messaggio di QSO in coda: non si interrompe niente.</summary>
    void StopCq(string other) { if (_selfCq) Raise(CqPreempted, other); }

    /// <summary>Regole in vigore: quelle della postazione principale, se le ha dette.</summary>
    public InterlockRules Rules => _masterRules ?? Options.Rules;

    /// <summary>Si potrebbe trasmettere adesso? Senza chiedere il permesso e senza aspettare la rete.</summary>
    public TxDecision Check(string band, int tx = 1, bool? isNewMult = null, Mode? mode = null)
    {
        var req = new TxRequest(Station, band ?? "", tx, isNewMult, mode);
        return IsMaster ? Interlock!.Check(req) : InterlockEngine.CanTransmit(Rules, req, Log.TxEntries(), _holders, DateTime.UtcNow);
    }

    /// <summary>Fine trasmissione: libera il gettone.</summary>
    public void ReleaseTransmit()
    {
        _selfCq = _selfQso = false;
        if (IsMaster) { _selfTransmitting = false; Interlock!.Release(Station); }
        else ReleaseFromMaster();
    }

    static async Task<T> WaitAsync<T>(Task<T> task, TimeSpan timeout, CancellationToken ct, T onTimeout)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var delay = Task.Delay(timeout, cts.Token);
        var done = await Task.WhenAny(task, delay).ConfigureAwait(false);
        cts.Cancel();
        return done == task ? await task.ConfigureAwait(false) : onTimeout;
    }

    void FailPending()
    {
        foreach (var kv in _serialWait) kv.Value.TrySetResult(null);
        foreach (var kv in _txWait) kv.Value.TrySetResult(null);
    }

    // ===================== master =====================

    /// <summary>Il log è stato svuotato (QSO di prova archiviati, CLEARLOG): i progressivi del master ripartono da 001.</summary>
    public void ResetSerials() { lock (_serials) _serials.Clear(); }

    int AllocateSerial(string band)
    {
        band ??= "";
        var key = Options.SerialPerBand ? band : "*";
        int floor = Log.LastSerial(Options.SerialPerBand ? band : null);
        try { if (SerialFloor != null) floor = Math.Max(floor, SerialFloor(band)); } catch { }
        lock (_serials)
        {
            _serials.TryGetValue(key, out var cur);
            cur = Math.Max(cur, floor) + 1;
            _serials[key] = cur;
            return cur;
        }
    }

    void OnHoldersChanged(IReadOnlyList<TxLease> holders)
    {
        Raise(TransmitHoldersChanged, holders);
        Broadcast(PeerProtocol.TxState, new PeerProtocol.TxStateBody { Holders = holders.ToList() }, null);
    }

    void Broadcast(string type, object body, PeerConnection? except) => _ = BroadcastAsync(type, body, except);

    Task BroadcastAsync(string type, object body, PeerConnection? except)
    {
        PeerConnection[] all;
        lock (_lock) all = _clients.Values.Where(c => c != except).ToArray();
        return Task.WhenAll(all.Select(c => c.SendAsync(type, body)).ToList());
    }

    void BroadcastPeers()
    {
        var list = Peers;
        Raise(PeersChanged, list);
        Broadcast(PeerProtocol.Peers, new PeerProtocol.PeersBody { Peers = list.ToList() }, null);
    }

    void DeliverChat(PeerProtocol.ChatBody m, PeerConnection? from)
    {
        if (m.To.Length == 0 || Same(m.To, Station)) Raise(ChatReceived, new PeerChatMessage(m.TimeUtc, m.From, m.To, m.Text, m.Pass));
        PeerConnection[] targets;
        lock (_lock) targets = _clients.Where(kv => kv.Value != from && (m.To.Length == 0 || Same(m.To, kv.Key))).Select(kv => kv.Value).ToArray();
        foreach (var c in targets) _ = c.SendAsync(PeerProtocol.Chat, m);
    }

    async Task AcceptLoopAsync(TcpListener listener, bool far, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient tcp;
            try { tcp = await listener.AcceptTcpClientAsync().ConfigureAwait(false); }
            catch (Exception) when (ct.IsCancellationRequested) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) { continue; }
            _ = Task.Run(() => ServeClientAsync(tcp, far, ct));
        }
    }

    async Task MasterTimerAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(Options.PingInterval, ct).ConfigureAwait(false); } catch (OperationCanceledException) { break; }
            if (_selfTransmitting) Interlock!.Renew(Station);
            Interlock!.Expire();
            PeerConnection[] all;
            lock (_lock) all = _clients.Values.ToArray();
            foreach (var c in all)
            {
                var quiet = DateTime.UtcNow - c.LastRxUtc;
                if (quiet > Options.PeerTimeout) { c.Dispose(); continue; }   // il ciclo del client se ne accorge
                if (quiet < Options.PingInterval * 2) Interlock!.Renew(c.Remote);   // sta mandando il log: i suoi «sono vivo» aspettano dietro
                c.SendClock(PeerProtocol.Ping, new PeerProtocol.ClockBody { T1 = Options.Clock() });
            }
        }
    }

    /// <param name="far">Arrivato dalla porta per internet: anche se l'indirizzo sembra di casa (certi router mettono il loro).</param>
    async Task ServeClientAsync(TcpClient tcp, bool far, CancellationToken ct)
    {
        PeerConnection? conn = null;
        string station = "";
        var from = IPAddress.None; bool door = false;
        try
        {
            from = (tcp.Client.RemoteEndPoint as IPEndPoint)?.Address ?? IPAddress.None;
            far |= !PeerPlace.IsLocal(from);
            if (far)
            {
                if (!_door.Enter(from)) return;
                door = true;
                if (_farListener == null) return;   // da fuori sulla porta della rete locale, con internet spento
            }
            conn = await OpenForClientAsync(tcp, far, ct).ConfigureAwait(false);
            if (conn == null) return;
            // primo messaggio: hello, entro 10 s
            PeerProtocol.Envelope? first;
            using (var hc = CancellationTokenSource.CreateLinkedTokenSource(ct))
            {
                hc.CancelAfter(TimeSpan.FromSeconds(10));
                first = await conn.ReadAsync(hc.Token, stopOnInvalid: true).ConfigureAwait(false);
            }
            var given = first ?? conn.LastInvalid;   // anche senza la parola giusta: serve a rispondere qualcosa che si capisca
            var hello = given?.T == PeerProtocol.Hello ? given.Body<PeerProtocol.HelloBody>() : null;
            if (hello == null || hello.Station.Trim().Length == 0) { if (!far) SetState("Connessione rifiutata: " + (conn.LastDropReason.Length > 0 ? conn.LastDropReason : "hello mancante")); return; }
            var name = hello.Station.Trim().ToUpperInvariant();
            conn.Instance = hello.Instance; conn.Shares = hello.Share;
            if (conn.Key is { } proven)   // la chiave è quella con cui si è aperta la linea, non quella che uno scrive
            {
                if (hello.Key is { } said && !said.AsSpan().SequenceEqual(proven)) { await RefuseAsync(conn, name, "", "la chiave di questo PC non è stata dimostrata").ConfigureAwait(false); return; }
                hello.Key = proven; conn.Far = far || hello.Far;
            }
            if (first == null && conn.LastDrop == PeerProtocol.Drop.Clock) { await RefuseAsync(conn, name, "clock", ClockText(given!)).ConfigureAwait(false); return; }
            if (PlainRefused(conn, hello) is { } plain) { await RefuseAsync(conn, name, "cipher", plain).ConfigureAwait(false); return; }
            if (RefuseText(name, hello, conn) is { } refuse) { await RefuseAsync(conn, name, "", refuse).ConfigureAwait(false); return; }
            if (first == null || far && !Options.Trust!.Knows(conn.Key)) { await WithoutWordAsync(conn, name, hello, ct).ConfigureAwait(false); return; }
            PeerProtocol.Envelope? status = null;
            var (known, sig) = await CheckKeyAsync(conn, name, hello, e => { if (e.T == PeerProtocol.Status) status = e; }, ct).ConfigureAwait(false);
            if (!known) return;
            if (RefuseText(name, hello, conn) is { } late) { await RefuseAsync(conn, name, "", late).ConfigureAwait(false); return; }   // intanto l'operatore può averci pensato su
            station = name;
            conn.Remote = station; conn.MaxLine = PeerProtocol.MaxLineBytes;
            if (door) { door = false; _door.Leave(from, true); }
            // questa secondaria ha già lavorato con una principale venuta dopo di noi, che ora può essere spenta
            if (hello.Term > Log.Term)
                lock (_lock) _rival ??= new DiscoveredMaster(hello.Master, Options.ContestId, "", 0, "", false, DateTime.UtcNow) { Term = hello.Term };
            PeerConnection? old;
            lock (_lock)
            {
                _clients.TryGetValue(station, out old);
                _clients[station] = conn;
                _peers[station] = new StationStatus { Station = station, Operator = hello.Operator, Version = hello.Version, QtcTo = hello.QtcTurn ? "" : null, TimeUtc = DateTime.UtcNow };
            }
            old?.Dispose();   // la stessa stazione si è ricollegata
            await conn.SendAsync(PeerProtocol.Welcome, new PeerProtocol.WelcomeBody { Station = Station, Contest = Options.ContestId, Rules = Options.Rules.Name, Peers = Peers.ToList(), Qtc = true, RuleSet = Options.Rules, Term = Log.Term, Log = Log.Summary(Options.LogCall), Sig = sig, LeaseMs = conn.Far ? (long)Options.TxLeaseTimeout.TotalMilliseconds : 0, Share = true, QtcTurn = TurnBody(), Defs = MyDefs }).ConfigureAwait(false);
            await conn.SendAsync(PeerProtocol.TxState, new PeerProtocol.TxStateBody { Holders = Interlock!.Holders.ToList() }).ConfigureAwait(false);
            var notes = (Options.UsesQtc && !hello.Qtc ? OldQtc : QtcTurnRule == QtcTurnRule.One && !hello.QtcTurn ? OldQtcTurn : "") + (hello.Log == null ? OldLog : "");
            SetState($"{station} collegato" + notes + (hello.Share ? "" : OldShare(notes)) + DefsText(station, hello.Defs) + CallText(hello.Log));
            BroadcastPeers();
            if (status != null) await HandleFromClientAsync(conn, station, status).ConfigureAwait(false);

            while (!ct.IsCancellationRequested)
            {
                var e = await conn.ReadAsync(ct).ConfigureAwait(false);
                if (e == null) break;
                Interlock.Renew(station);
                if (ClockMessage(conn, station, e)) continue;
                await HandleFromClientAsync(conn, station, e).ConfigureAwait(false);
            }
        }
        catch (Exception) { /* connessione persa */ }
        finally
        {
            if (door) _door.Leave(from, conn?.Key is { } k && Options.Trust?.Knows(k) == true);
            DroppedMessages += conn?.Dropped ?? 0;
            conn?.Dispose(); tcp.Dispose();
            if (conn != null && station.Length > 0)
            {
                bool removed;
                lock (_lock)
                {
                    removed = _clients.TryGetValue(station, out var cur) && cur == conn;
                    if (removed) { _clients.Remove(station); _peers.Remove(station); }
                }
                if (removed)
                {
                    // da un'altra casa può essere caduta la linea e non la stazione, che forse trasmette ancora: il permesso scade da solo (PeerLink.Tx.cs)
                    if (!conn.Far) Interlock!.StationLost(station);
                    if (!ct.IsCancellationRequested) { SetState($"{station} scollegato"); BroadcastPeers(); }
                }
            }
        }
    }

    const string ChangeName = "cambialo in Impostazioni › Rete › Nome della postazione (diverso su ogni PC)";
    const string OldLog = ", ma con una versione vecchia che non controlla se il log è della stessa gara: guardalo tu";
    const string OtherDefs = ". ATTENZIONE: ha regole del contest diverse da quelle di qui, punti e moltiplicatori possono non tornare. Su tutti i PC: Aiuto › Regole dei contest";
    string? MyDefs => Options.Defs.Length > 0 ? Options.Defs : null;
    string CallText(LogSummary? theirs) => Options.OwnCalls ? "" : LogCheck.OtherCall(Log.Summary(Options.LogCall), theirs);
    /// <summary>L'avviso se le regole dell'altra postazione sono diverse; niente se una delle due non lo dice.</summary>
    string DefsText(string station, string? theirs)
    {
        bool other = MyDefs is { } mine && theirs is { Length: > 0 } && mine != theirs;
        if (other) OtherDefsAt = station; else if (OtherDefsAt == station) OtherDefsAt = "";
        return other ? OtherDefs : "";
    }
    /// <summary>L'ultima postazione collegata con regole del contest diverse da quelle di qui; vuoto = nessuna.</summary>
    public string OtherDefsAt { get; private set; } = "";
    const string OldQtc = ", ma con una versione vecchia che non scambia i QTC: aggiornala";

    /// <summary>La connessione nuova viene da un altro PC con lo stesso nome, e non dalla stessa postazione che si ricollega?</summary>
    bool OtherPc(PeerConnection old, PeerConnection now)
    {
        if (!old.IsOpen || DateTime.UtcNow - old.LastRxUtc > Options.PeerTimeout) return false;   // quella di prima è morta: si prende il suo posto
        return old.Instance != null && now.Instance != null ? old.Instance != now.Instance : old.Address != now.Address;   // versioni vecchie: dall'indirizzo
    }

    /// <summary>Ping: si risponde subito con le ore. Pong: si segna il confronto. Falso = altro messaggio.</summary>
    bool ClockMessage(PeerConnection conn, string station, PeerProtocol.Envelope e)
    {
        if (e.T is not (PeerProtocol.Ping or PeerProtocol.Pong)) return false;
        var now = Options.Clock();
        if (e.Body<PeerProtocol.ClockBody>() is not { T1: { } t1 } b) return true;   // versione vecchia: solo «sono vivo»
        if (e.T == PeerProtocol.Pong && conn.PongOf(t1) is { } at && !IsMaster) KeepLease(conn, at);
        if (e.T == PeerProtocol.Ping) conn.SendClock(PeerProtocol.Pong, new PeerProtocol.ClockBody { T1 = t1, T2 = now, T3 = Options.Clock() });
        else if (b is { T2: { } t2, T3: { } t3 } && station.Length > 0)
            try { ClockSample?.Invoke(station, t1, t2, t3, now); } catch (Exception) { /* chi ascolta non deve far cadere il collegamento */ }
        return true;
    }

    async Task HandleFromClientAsync(PeerConnection conn, string station, PeerProtocol.Envelope e)
    {
        switch (e.T)
        {
            case PeerProtocol.QsoMsg:
                if (e.Body<PeerProtocol.QsoBody>()?.Rec is not { } rec) break;
                var send = ApplyRemote(rec);
                // il record è rimasto com'era: a chi l'ha mandato non serve; se è stato unito a un altro lo deve sapere
                bool same = send.Count == 1 && send[0].Gid == rec.Gid && send[0].Rev == rec.Rev;
                foreach (var r in send) Broadcast(PeerProtocol.QsoMsg, new PeerProtocol.QsoBody { Rec = r }, same ? conn : null);
                break;
            case PeerProtocol.Sync:
                if (e.Body<PeerProtocol.SyncBody>() is not { } sb) break;
                foreach (var r in sb.Records.SelectMany(ApplyRemote)) Broadcast(PeerProtocol.QsoMsg, new PeerProtocol.QsoBody { Rec = r }, conn);   // a chi si collega va tutto il log, qui sotto
                if (sb.Final)
                    _ = Task.Run(async () =>   // senza fermare la lettura, vedi SendLog
                    {
                        await SendSnapshotAsync(conn).ConfigureAwait(false);
                        conn.Synced = true;
                        Raise(SyncCompleted, Log.Count);
                    });
                break;
            case PeerProtocol.Calls:
                if (e.Body<PeerProtocol.CallsBody>()?.To is not { Count: > 0 } calls) break;
                Broadcast(PeerProtocol.Calls, new PeerProtocol.CallsBody { To = calls }, conn);
                Raise(CallsCorrected, calls);
                break;
            case PeerProtocol.Spots:
                OnSpots(e.Body<HomeSpotsBody>(), conn, station);
                break;
            case PeerProtocol.Countries:
                OnCountries(e.Body<CountriesBody>(), conn);
                break;
            case PeerProtocol.CountrySync:
                OnCountries(e.Body<CountriesBody>(), conn);
                await SendCountriesAsync(conn).ConfigureAwait(false);
                break;
            case PeerProtocol.QtcMsg:
                ApplyQtcs(e.Body<PeerProtocol.QtcBody>(), conn);
                break;
            case PeerProtocol.QtcSync:
                ApplyQtcs(e.Body<PeerProtocol.QtcBody>(), conn);
                await conn.SendAsync(PeerProtocol.QtcSync, new PeerProtocol.QtcBody { Records = Log.Qtcs.Snapshot() }).ConfigureAwait(false);
                break;
            case PeerProtocol.SerialReq:
                if (e.Body<PeerProtocol.SerialReqBody>() is { } sr)
                    await conn.SendAsync(PeerProtocol.Serial, new PeerProtocol.SerialBody { Id = sr.Id, Band = sr.Band, Nr = AllocateSerial(sr.Band) }).ConfigureAwait(false);
                break;
            case PeerProtocol.Chat:
                if (e.Body<PeerProtocol.ChatBody>() is { } ch) { ch.From = station; DeliverChat(ch, conn); }
                break;
            case PeerProtocol.Status:
                if (e.Body<StationStatus>() is { } st)
                {
                    st.Station = station;
                    lock (_lock) _peers[station] = st;
                    Raise(StatusReceived, st.Clone());
                    Broadcast(PeerProtocol.Status, st, conn);
                }
                break;
            case PeerProtocol.TxReq:
                if (e.Body<PeerProtocol.TxReqBody>() is { } tr)
                {
                    var d = Interlock!.Request(new TxRequest(station, tr.Band, tr.Tx, tr.IsNewMult, tr.Mode, tr.Cq));
                    await conn.SendAsync(PeerProtocol.TxRes, new PeerProtocol.TxResBody { Id = tr.Id, Allowed = d.Allowed, Reason = d.Reason, Warning = d.Warning, RetryAtUtc = d.RetryAtUtc, Wait = d.Wait, By = d.By }).ConfigureAwait(false);
                }
                break;
            case PeerProtocol.TxRel:
                Interlock!.Release(station);
                break;
        }
    }

    async Task SendSnapshotAsync(PeerConnection conn)
    {
        var all = Log.Snapshot().OrderBy(r => r.Deleted).ToList();   // prima i vivi: un QSO che ha cambiato identificativo si lega, non si cancella e rimette
        int chunk = ChunkFor(conn);
        for (int i = 0; i < all.Count || i == 0; i += chunk)
        {
            var part = all.Skip(i).Take(chunk).ToList();
            bool final = i + chunk >= all.Count;
            if (!await conn.SendAsync(PeerProtocol.Sync, new PeerProtocol.SyncBody { Records = part, Final = final }).ConfigureAwait(false)) return;
            if (final) break;
        }
    }

    /// <summary>Applica un record remoto e solleva l'evento. Restituisce i record cambiati qui (anche solo le lapidi).</summary>
    List<SharedQso> ApplyRemote(SharedQso rec)
    {
        var changed = new List<SharedQso>();
        if (Log.Apply(rec, changed) is { } ch) { _changes++; Raise(QsoChanged, ch); }
        return changed;
    }
    int _changes;   // QSO cambiati nel log locale dalla rete

    // ===================== client =====================

    async Task ClientLoopAsync(CancellationToken ct)
    {
        var delay = Options.ReconnectMinDelay;
        while (!ct.IsCancellationRequested)
        {
            bool synced = false, reached = false, again = false;
            _refused = ""; _waitForMe = false;
            try
            {
                SetState($"Connessione al master {Options.MasterHost}:{Options.Port}...");
                var tcp = new TcpClient();
                using (var cc = CancellationTokenSource.CreateLinkedTokenSource(ct))
                {
                    cc.CancelAfter(TimeSpan.FromSeconds(5));
                    try { await tcp.ConnectAsync(Options.MasterHost, Options.Port, cc.Token).ConfigureAwait(false); }
                    catch { tcp.Dispose(); throw; }
                }
                PeerConnection? conn;
                try { conn = await OpenToMasterAsync(tcp, ct).ConfigureAwait(false); }
                catch { tcp.Dispose(); throw; }
                if (conn == null) { tcp.Dispose(); again = _refused.Length == 0; }
                else
                {
                    _conn = conn; reached = true;
                    synced = await RunClientConnectionAsync(conn, ct).ConfigureAwait(false);
                    if (!conn.Heard) _oldMaster = false;   // in chiaro non ha detto niente nemmeno lì: la prossima volta si riprova cifrato
                    if (conn.Fault.Length > 0) SetState("Collegamento interrotto: " + conn.Fault);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex) { SetState($"Master non raggiungibile: {ex.Message}"); }
            finally
            {
                _inNet = null; _conn?.Dispose(); _conn = null;
                if (IsConnected) { IsConnected = false; }
                _holders = Array.Empty<TxLease>();
                _joined = false; _joinAsk = null; JoinCode = "";
                FailPending();
                if (!again) lock (_lock)
                {
                    _peers.Clear();
                    _why = _refused;
                    if (_refused.Length > 0) _downSince = null; else _downSince ??= DateTime.UtcNow;
                }
                if (!ct.IsCancellationRequested && !again) Raise(PeersChanged, Peers);
            }
            if (ct.IsCancellationRequested) break;
            if (again) continue;   // subito, in chiaro
            if (synced) delay = Options.ReconnectMinDelay;   // la connessione aveva funzionato: si riparte dall'attesa minima
            if (_refused.Length > 0) delay = Options.PeerTimeout;   // se era la nostra connessione di prima, caduta male, dopo questo tempo il posto è libero
            if (reached && _wordJustCame) { _wordJustCame = false; continue; }
            if (_waitForMe) { delay = Timeout.InfiniteTimeSpan; SetState($"Collegamento rifiutato: {_refused}"); }   // tocca all'operatore (Retry, AcceptMasterKey)
            else SetState((_refused.Length > 0 ? $"Collegamento rifiutato: {_refused}. Nuovo tentativo" : "Riconnessione") + $" fra {delay.TotalSeconds:0.#} s");
            try { await _wake.WaitAsync(delay, ct).ConfigureAwait(false); } catch (OperationCanceledException) { break; }   // un annuncio fa riprovare subito
            if (_waitForMe) delay = Options.ReconnectMinDelay;
            delay = TimeSpan.FromTicks(Math.Min(Options.ReconnectMaxDelay.Ticks, delay.Ticks * 2));
        }
        SetState("Non attivo");
    }

    /// <summary>Una sessione di connessione con il master; vero se è arrivata alla sincronizzazione completa.</summary>
    async Task<bool> RunClientConnectionAsync(PeerConnection conn, CancellationToken ct)
    {
        bool synced = false;
        int changes0 = _changes;
        var merged = new Dictionary<string, SharedQso>();   // QSO uniti qui: una principale con la versione vecchia non lo fa da sola
        bool welcomed = false; var nonce = System.Security.Cryptography.RandomNumberGenerator.GetBytes(16); PeerProtocol.KeyBody? chal = null;
        if (!HostIsKnown(conn, out bool newHere)) return false;
        if (newHere) conn.Secret = "";
        await conn.SendAsync(PeerProtocol.Hello, new PeerProtocol.HelloBody { Enc = CanCipher, Far = conn.Far, NewHere = newHere, Key = Options.Identity?.PublicKey, Nonce = Options.Identity == null ? null : nonce, Station = Station, Operator = Options.Operator, Version = Options.Version, Contest = Options.ContestId, Instance = Options.Instance, Qtc = true, QtcTurn = true, Share = true, Term = Log.Term, Master = _masterStation, Log = Log.Summary(Options.LogCall), Defs = MyDefs }).ConfigureAwait(false);
        StationStatus self;
        lock (_lock) self = _self.Clone();
        await conn.SendAsync(PeerProtocol.Status, self).ConfigureAwait(false);

        using var pingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var pinger = Task.Run(async () =>
        {
            while (!pingCts.IsCancellationRequested)
            {
                try { await Task.Delay(Options.PingInterval, pingCts.Token).ConfigureAwait(false); } catch (OperationCanceledException) { return; }
                if (DateTime.UtcNow - conn.LastRxUtc > Options.PeerTimeout) { SetState("Master muto: riconnessione"); conn.Dispose(); return; }
                conn.SendClock(PeerProtocol.Ping, new PeerProtocol.ClockBody { T1 = Options.Clock() });
            }
        });
        try
        {
            while (!ct.IsCancellationRequested)
            {
                var e = await conn.ReadAsync(ct, stopOnInvalid: !welcomed).ConfigureAwait(false);
                if (e == null && !welcomed && !ct.IsCancellationRequested && conn.LastInvalid is { T: PeerProtocol.Error } said) e = said;   // firmato con un'altra parola, o con un altro orologio: dice il perché
                if (e == null) { if (!welcomed && !ct.IsCancellationRequested) _refused = WhyNot(conn); break; }
                if (newHere && e.T != PeerProtocol.Error)   // principale mai vista e lontana: prima il codice
                {
                    if (e.T != PeerProtocol.Welcome) continue;
                    _refused = "la postazione principale non ha una parola segreta: da internet non ci si entra"; return synced;
                }
                if (ClockMessage(conn, _masterStation, e)) continue;
                switch (e.T)
                {
                    case PeerProtocol.Chal:
                        if (Options.Identity is not { } me || e.Body<PeerProtocol.KeyBody>() is not { Key: not null, Nonce: not null } ch0) break;
                        chal = ch0;
                        await conn.SendAsync(PeerProtocol.Proof, new PeerProtocol.KeyBody { Sig = me.Sign(PeerPairing.Proof(false, chal.Nonce!, chal.Key!, nonce, me.PublicKey)) }).ConfigureAwait(false);
                        break;
                    case PeerProtocol.Welcome:
                        if (e.Body<PeerProtocol.WelcomeBody>() is { } w)
                        {
                            welcomed = true;
                            if (!MasterKeyOk(conn, w, chal, nonce)) return synced;
                            if (w.Term < Log.Term) { _refused = $"{w.Station} non è più la postazione principale, lo è diventata un'altra"; return synced; }
                            Log.Term = w.Term ?? Log.Term;
                            _masterStation = w.Station; _masterRules = w.RuleSet; _noQtc = !Options.UsesQtc ? "" : !w.Qtc ? OldQtc : w.QtcTurn == null && Options.QtcOneStation ? OldQtcMaster : "";
                            TakeQtcTurn(w.QtcTurn);
                            SetPeers(w.Peers);
                            TxAfterWelcome(conn, w.LeaseMs);
                            lock (_lock) { _downSince = null; _why = ""; }
                            _oldLog = w.Log == null ? OldLog : "";
                            _masterShares = w.Share; _noShare = w.Share ? "" : OldShare(_noQtc + _oldLog); _otherDefs = DefsText(w.Station, w.Defs) + CallText(w.Log);
                            _joinAsk = w.Log is { } theirs ? LogCheck.Compare(Log.Summary(Options.LogCall), theirs) : null;
                            if (_joinAsk is { } ask)
                            {
                                SetState($"Il log di qui non sembra quello di {w.Station}: {ask.Reason}. Nessun QSO scambiato");
                                Raise(JoinAsked, ask);
                                break;
                            }
                            Log.LogId = w.Log?.Id ?? Log.LogId;
                            SetState($"Collegato al master {w.Station}" + (w.Rules.Length > 0 ? $" ({w.Rules})" : ""));
                            SendLog(conn);
                        }
                        break;
                    case PeerProtocol.Error:
                        var err = e.Body<PeerProtocol.ErrorBody>() ?? new();
                        _refused = err.Code == "clock" ? ClockText(e) : err.Text;
                        if (err.Code == "cipher" && CanCipher) _oldMaster = false;
                        if (!welcomed && err is { Code: "word", Join: true } && Options.Identity != null) await AskToJoinAsync(conn, err.Station, ct).ConfigureAwait(false);
                        return synced;
                    case PeerProtocol.QsoMsg:
                        if (_joined && e.Body<PeerProtocol.QsoBody>()?.Rec is { } rec)   // quelli di prima arrivano con la sincronizzazione
                        {
                            var ch = ApplyRemote(rec);
                            if (ch.Count > 1) foreach (var r in ch) await conn.SendAsync(PeerProtocol.QsoMsg, new PeerProtocol.QsoBody { Rec = r }).ConfigureAwait(false);
                        }
                        break;
                    case PeerProtocol.Sync:
                        if (e.Body<PeerProtocol.SyncBody>() is not { } sb) break;
                        foreach (var r in sb.Records)
                        {
                            if (merged.TryGetValue(r.Gid, out var mine) && !mine.IsNewerThan(r)) merged.Remove(r.Gid);   // lo sa già
                            if (ApplyRemote(r) is { Count: > 1 } ch) foreach (var x in ch) if (x.Gid != r.Gid || x.Rev != r.Rev) merged[x.Gid] = x;
                        }
                        if (sb.Final && !synced)
                        {
                            synced = true; conn.Synced = true; IsConnected = true;
                            foreach (var r in merged.Values.OrderBy(r => r.Deleted)) await conn.SendAsync(PeerProtocol.QsoMsg, new PeerProtocol.QsoBody { Rec = r }).ConfigureAwait(false);
                            while (_chatQueue.TryDequeue(out var m)) await conn.SendAsync(PeerProtocol.Chat, m).ConfigureAwait(false);
                            SetState($"Collegato al master {_masterStation}, log sincronizzato ({Log.Count} QSO)" + _noQtc + _oldLog + _noShare + _otherDefs);
                            Raise(SyncCompleted, _changes - changes0);
                        }
                        break;
                    case PeerProtocol.Calls:
                        if (_joined && e.Body<PeerProtocol.CallsBody>()?.To is { Count: > 0 } calls) Raise(CallsCorrected, calls);
                        break;
                    case PeerProtocol.Spots:
                        if (_joined) OnSpots(e.Body<HomeSpotsBody>(), conn, "");
                        break;
                    case PeerProtocol.Countries:
                    case PeerProtocol.CountrySync:
                        if (_joined) OnCountries(e.Body<CountriesBody>(), null);
                        break;
                    case PeerProtocol.QtcMsg:
                    case PeerProtocol.QtcSync:
                        if (_joined) ApplyQtcs(e.Body<PeerProtocol.QtcBody>(), null);
                        break;
                    case PeerProtocol.QtcTurn:
                        if (e.Body<PeerProtocol.QtcTurnBody>() is { } turn) TakeQtcTurn(turn);
                        break;
                    case PeerProtocol.Serial:
                        if (e.Body<PeerProtocol.SerialBody>() is { } s && _serialWait.TryGetValue(s.Id, out var st)) st.TrySetResult(s.Nr);
                        break;
                    case PeerProtocol.TxRes:
                        if (e.Body<PeerProtocol.TxResBody>() is { } t) OnTxAnswer(t);
                        break;
                    case PeerProtocol.StopCq:
                        StopCq(e.Body<PeerProtocol.StopCqBody>()?.For ?? "");
                        break;
                    case PeerProtocol.TxState:
                        if (e.Body<PeerProtocol.TxStateBody>() is { } ts) { _holders = ts.Holders; Raise(TransmitHoldersChanged, (IReadOnlyList<TxLease>)ts.Holders); }
                        break;
                    case PeerProtocol.Chat:
                        if (e.Body<PeerProtocol.ChatBody>() is { } c) Raise(ChatReceived, new PeerChatMessage(c.TimeUtc, c.From, c.To, c.Text, c.Pass));
                        break;
                    case PeerProtocol.Status:
                        if (e.Body<StationStatus>() is { } ps && !Same(ps.Station, Station))
                        {
                            lock (_lock) _peers[ps.Station] = ps;
                            Raise(StatusReceived, ps.Clone());
                        }
                        break;
                    case PeerProtocol.Peers:
                        if (e.Body<PeerProtocol.PeersBody>() is { } pb) SetPeers(pb.Peers);
                        break;
                }
            }
        }
        finally
        {
            pingCts.Cancel();
            try { await pinger.ConfigureAwait(false); } catch { }
            DroppedMessages += conn.Dropped;
        }
        return synced;
    }

    void SetPeers(List<StationStatus> list)
    {
        lock (_lock)
        {
            _peers.Clear();
            foreach (var p in list) if (!Same(p.Station, Station)) _peers[p.Station] = p;
        }
        Raise(PeersChanged, Peers);
    }
}
