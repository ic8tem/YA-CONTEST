// YA-CONTEST — GPL-3.0-or-later
// Controllo dei Kenwood TS-890S e TS-990S attraverso la presa LAN della radio (KENWOOD NETWORK COMMAND SYSTEM, KNS).
//
// Fonti (documenti ufficiali JVC KENWOOD):
//  - "PC CONTROL COMMAND Reference Guide TS-890S" (B5A-2944-00, 2018), pag. 1 "LAN COMMUNICATION PROCEDURES" e
//    pag. 70-75 "LAN EXCLUSIVE COMMAND TABLES" (##CN, ##ID, ##KN0…##KNE, ##ST, ##TI, ##UE, ##VP)
//    https://kasc-cdn.novena.hr/files/prod/3340/5/ts890_pc_command_e.pdf
//  - "KENWOOD NETWORK COMMAND SYSTEM Setting Manual" TS-890S, cap. 4.4.2: comandi su TCP 60000, audio VoIP su UDP 60001
//    https://kasc.kenwood.com/files/prod/3340/5/ts890_kns_manual_e.pdf
//  - "TS-990S PC Control Command Reference", pag. 1 e pag. 61 (##CN, ##ID con lunghezze di una cifra, massimo 8)
//
// Procedura (identica nei due manuali): collegamento TCP, "##CN;" → "##CN1;" (permesso) o "##CN0;" (rifiutato: c'è già
// un collegamento LAN), poi "##ID…;" con nome e parola d'ordine → "##ID1;" (autenticato) o "##ID0;" (rifiutato). Dopo
// l'accesso passano i normali comandi CAT ("FA;", "IF;", "TX;"…). Senza traffico per 10 secondi la radio chiude il TCP:
// qui si manda da soli un comando innocuo quando il programma tace, e la risposta non arriva a Hamlib.
//
// Formato ##ID:
//  TS-890S: "##ID" + tipo (0 = amministratore, 1 = utente registrato) + lunghezza nome (2 cifre, 01-32)
//           + lunghezza parola d'ordine (2 cifre, 01-32) + nome + parola d'ordine + ";"   es. "##ID00705kenwoodadmin;"
//  TS-990S: "##ID" + lunghezza nome (1 cifra, 1-8) + lunghezza parola d'ordine (1 cifra, 1-8) + nome + parola + ";"
//           es. "##ID75kenwoodadmin;" (il TS-990S ha un solo account, quello impostato nel menu LAN)
//
// I messaggi "##…" che la radio manda dopo l'accesso (##UE, ##TI, ##ST, ##DD2/##DD3, ##VP…) vengono tolti dal flusso,
// interpretati dove serve e pubblicati con LanMessage: Hamlib vede solo risposte CAT normali. Le linee DTR/RTS non
// esistono: il PTT va comandato via CAT (TX;/RX;), in Hamlib PTT = RIG.
//
// Fuori portata: l'audio in rete (VoIP integrato, "##VP1;"/"##VP2;" e flusso su UDP 60001 con formato non pubblicato
// nei manuali). Per averlo servirebbe ricostruire il formato dei pacchetti audio di ARCP-890 o usare ARHP/ARCP.
using System.Net.Sockets;
using System.Text;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Kenwood;

/// <summary>Formato del comando di accesso: cambia tra TS-890S e TS-990S.</summary>
public enum KenwoodLanModel
{
    /// <summary>TS-890S: tipo di account + lunghezze a 2 cifre (fino a 32 caratteri).</summary>
    Ts890,
    /// <summary>TS-990S: lunghezze a 1 cifra (fino a 8 caratteri), un solo account.</summary>
    Ts990,
}

public enum KenwoodLanStatus
{
    Disconnected,
    Connecting,
    Connected,
    /// <summary>Collegamento caduto: nuovo tentativo in corso (con attesa crescente).</summary>
    Reconnecting,
    /// <summary>Nome o parola d'ordine rifiutati ("##ID0;"): non si ritenta.</summary>
    AuthFailed,
    /// <summary>"##CN0;": la radio ha già un altro collegamento LAN (ARCP-890, un altro programma…).</summary>
    Refused,
    Failed,
}

public sealed class KenwoodLanSettings
{
    public string Host { get; set; } = "";
    /// <summary>Porta TCP dei comandi (KNS: 60000; il VoIP usa UDP 60001).</summary>
    public int Port { get; set; } = 60000;
    /// <summary>Nome dell'account (amministratore o utente registrato del server KNS).</summary>
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    /// <summary>Solo TS-890S: true = account amministratore, false = utente registrato nella lista KNS.</summary>
    public bool IsAdmin { get; set; } = true;
    public KenwoodLanModel Model { get; set; } = KenwoodLanModel.Ts890;
    /// <summary>Comando mandato quando il programma tace (la radio chiude dopo 10 s senza traffico).</summary>
    public string KeepAliveCommand { get; set; } = "PS;";
    public int KeepAliveIntervalMs { get; set; } = 4000;
    public int ConnectTimeoutMs { get; set; } = 4000;
    /// <summary>Tempo massimo per ciascuna risposta di ##CN e ##ID.</summary>
    public int LoginTimeoutMs { get; set; } = 5000;
    /// <summary>Se il collegamento cade dopo l'accesso, ci si ricollega da soli (le letture tornano vuote nel frattempo).</summary>
    public bool AutoReconnect { get; set; } = true;
    public int ReconnectInitialDelayMs { get; set; } = 1000;
    public int ReconnectMaxDelayMs { get; set; } = 30000;

    public KenwoodLanSettings Clone() => (KenwoodLanSettings)MemberwiseClone();
}

public enum KenwoodLanError { Network, Timeout, Refused, AuthFailed, Closed, BadSettings }

/// <summary>Errore del collegamento LAN, con il tipo per decidere se ritentare.</summary>
public sealed class KenwoodLanException : IOException
{
    public KenwoodLanException(KenwoodLanError kind, string message, Exception? inner = null) : base(message, inner) { Kind = kind; }
    public KenwoodLanError Kind { get; }
}

/// <summary>
/// Trasporto per <see cref="SharedPort"/> verso la presa LAN di un TS-890S / TS-990S: fa l'accesso KNS e poi porta i
/// comandi CAT Kenwood così come sono. Con <see cref="HamlibBridge"/> Hamlib usa il modello normale (TS-890S 2041,
/// TS-990S 2039) senza sapere niente della rete.
/// </summary>
public sealed class KenwoodLanTransport : IPortTransport
{
    /// <summary>Numeri di modello Hamlib (riglist.h: RIG_MAKE_MODEL(RIG_KENWOOD, 41) e (RIG_KENWOOD, 39)).</summary>
    public const int HamlibModelTs890S = 2041, HamlibModelTs990S = 2039;

    static readonly Encoding Latin1 = Encoding.Latin1;
    const int MaxFrame = 8192;   // ##DD2 è lungo 1286 caratteri

    readonly KenwoodLanSettings _s;
    readonly object _sockLock = new();
    TcpClient? _c;
    NetworkStream? _ns;
    readonly List<byte> _frame = new();

    readonly object _rxLock = new();
    readonly Queue<byte[]> _rx = new();
    int _rxOffset;

    readonly ManualResetEventSlim _stop = new(false);
    Thread? _pump;
    volatile bool _open;
    volatile string? _fatal;
    long _lastTxTicks;
    readonly Queue<long> _pendingKeepAlive = new();   // istanti (Environment.TickCount64) delle richieste in attesa
    readonly string _kaAnswerPrefix;
    KenwoodLanStatus _status = KenwoodLanStatus.Disconnected;

    public KenwoodLanTransport(KenwoodLanSettings settings)
    {
        _s = (settings ?? throw new ArgumentNullException(nameof(settings))).Clone();
        if (string.IsNullOrWhiteSpace(_s.KeepAliveCommand) || !_s.KeepAliveCommand.EndsWith(';')) _s.KeepAliveCommand = "PS;";
        _kaAnswerPrefix = _s.KeepAliveCommand.TrimEnd(';');
    }

    public KenwoodLanSettings Settings => _s.Clone();
    public string Name => $"{RadioName} LAN {_s.Host}:{_s.Port}";
    string RadioName => _s.Model == KenwoodLanModel.Ts990 ? "TS-990S" : "TS-890S";
    public int HamlibModel => _s.Model == KenwoodLanModel.Ts990 ? HamlibModelTs990S : HamlibModelTs890S;

    /// <summary>Vero finché il trasporto è aperto, anche durante una ricollegata (le letture tornano 0).</summary>
    public bool IsOpen => _open && _fatal == null;
    /// <summary>Accesso fatto e TCP collegato in questo momento.</summary>
    public bool IsLoggedIn { get { lock (_sockLock) return _ns != null; } }
    public bool HasControlLines => false;
    public bool Dtr { get; set; }
    public bool Rts { get; set; }

    public KenwoodLanStatus Status { get { lock (_rxLock) return _status; } }
    public string LastError { get; private set; } = "";
    /// <summary>Cambi di stato, con un messaggio in italiano. Chiamato da thread interni: non bloccare.</summary>
    public event Action<KenwoodLanStatus, string>? StatusChanged;
    /// <summary>Messaggi "##…;" della radio tolti dal flusso CAT (##UE, ##TI, ##ST, ##VP, ##KN…, ##DD2…).</summary>
    public event Action<string>? LanMessage;
    /// <summary>Registro di diagnosi (la parola d'ordine non compare mai).</summary>
    public Action<string>? Trace { get; set; }

    /// <summary>"##TI": la radio permette di trasmettere (null = non comunicato; lo manda agli utenti del server KNS).</summary>
    public bool? TxAuthorized { get; private set; }
    /// <summary>"##UE": utente abilitato (null = non comunicato).</summary>
    public bool? UserEnabled { get; private set; }
    public int LoginCount => Volatile.Read(ref _logins);
    int _logins;
    /// <summary>Scritture scartate perché il collegamento era giù (Hamlib ritenta da solo).</summary>
    public long DroppedWrites => Interlocked.Read(ref _dropped);
    long _dropped;

    // ------------------------------------------------------------------ comando di accesso

    /// <summary>Costruisce "##ID…;" secondo il manuale del modello scelto. Lancia se nome o parola non vanno bene.</summary>
    public static string BuildLoginCommand(KenwoodLanSettings s)
    {
        string u = s.User ?? "", p = s.Password ?? "";
        int max = s.Model == KenwoodLanModel.Ts990 ? 8 : 32;
        if (u.Length < 1 || u.Length > max) throw new KenwoodLanException(KenwoodLanError.BadSettings, $"Il nome dell'account deve avere da 1 a {max} caratteri");
        if (p.Length < 1 || p.Length > max) throw new KenwoodLanException(KenwoodLanError.BadSettings, $"La parola d'ordine deve avere da 1 a {max} caratteri");
        foreach (var ch in u + p)
            if (ch == ';' || ch < 0x20 || ch > 0xFF)
                throw new KenwoodLanException(KenwoodLanError.BadSettings, "Nome e parola d'ordine non possono contenere ';' o caratteri speciali");
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        return s.Model == KenwoodLanModel.Ts990
            ? "##ID" + u.Length.ToString(inv) + p.Length.ToString(inv) + u + p + ";"
            : "##ID" + (s.IsAdmin ? "0" : "1") + u.Length.ToString("00", inv) + p.Length.ToString("00", inv) + u + p + ";";
    }

    // ------------------------------------------------------------------ apertura e chiusura

    /// <summary>Collega e fa l'accesso (bloccante). Lancia <see cref="KenwoodLanException"/> con il motivo.</summary>
    public void Open()
    {
        if (_open) return;
        BuildLoginCommand(_s);   // controlla subito le impostazioni
        _fatal = null;
        _stop.Reset();
        lock (_rxLock) { _rx.Clear(); _rxOffset = 0; }
        try { ConnectAndLogin(false); }
        catch (KenwoodLanException ex)
        {
            SetStatus(ex.Kind switch
            {
                KenwoodLanError.AuthFailed => KenwoodLanStatus.AuthFailed,
                KenwoodLanError.Refused => KenwoodLanStatus.Refused,
                _ => KenwoodLanStatus.Failed,
            }, ex.Message);
            throw;
        }
        _open = true;
        _pump = new Thread(PumpLoop) { IsBackground = true, Name = "YaContest Kenwood LAN " + _s.Host, Priority = ThreadPriority.AboveNormal };
        _pump.Start();
    }

    public void Close()
    {
        bool was = _open;
        _open = false;
        _stop.Set();
        var t = _pump;
        DropSocket(null);
        if (t != null && t != Thread.CurrentThread) t.Join(2000);
        _pump = null;
        lock (_rxLock) Monitor.PulseAll(_rxLock);
        if (was || Status != KenwoodLanStatus.Disconnected) SetStatus(KenwoodLanStatus.Disconnected, $"{Name} scollegato");
    }

    public void Dispose() { Close(); }

    void ConnectAndLogin(bool reconnect)
    {
        SetStatus(reconnect ? KenwoodLanStatus.Reconnecting : KenwoodLanStatus.Connecting, $"Collegamento a {RadioName} ({_s.Host}:{_s.Port})…");
        var c = new TcpClient { NoDelay = true };
        try
        {
            try
            {
                var task = c.ConnectAsync(_s.Host, _s.Port);
                if (!task.Wait(_s.ConnectTimeoutMs)) throw new TimeoutException();
            }
            catch (Exception ex) when (ex is TimeoutException or AggregateException or SocketException or ArgumentException)
            {
                throw new KenwoodLanException(KenwoodLanError.Network,
                    $"{RadioName} {_s.Host}:{_s.Port} non risponde: indirizzo o porta sbagliati, radio spenta o KNS spento (menu LAN: \"KNS operation\" su ON)",
                    ex is AggregateException ae ? ae.InnerException : ex);
            }
            var ns = c.GetStream();
            var frame = new List<byte>();

            Send(ns, "##CN;", "##CN;");
            var cn = ExpectLan(c, ns, frame, "##CN");
            if (cn == "##CN0;")
                throw new KenwoodLanException(KenwoodLanError.Refused,
                    $"{RadioName}: collegamento rifiutato (##CN0): la radio ha già un altro collegamento LAN (ARCP-890, un altro logger…). Chiudilo e riprova");
            if (cn != "##CN1;") throw new KenwoodLanException(KenwoodLanError.Refused, $"{RadioName}: risposta inattesa a ##CN: {cn}");

            var login = BuildLoginCommand(_s);
            Send(ns, login, "##ID… (nome e parola d'ordine nascosti)");
            string id;
            try { id = ExpectLan(c, ns, frame, "##ID"); }
            catch (KenwoodLanException ex) when (ex.Kind == KenwoodLanError.Closed)
            {
                throw new KenwoodLanException(KenwoodLanError.AuthFailed, $"{RadioName}: accesso rifiutato, la radio ha chiuso il collegamento dopo ##ID (formato o account non accettati)");
            }
            if (id != "##ID1;")
                throw new KenwoodLanException(KenwoodLanError.AuthFailed, _s.Model == KenwoodLanModel.Ts890
                    ? $"{RadioName}: accesso rifiutato (##ID0): nome o parola d'ordine sbagliati per l'account {(_s.IsAdmin ? "amministratore" : "utente")} \"{_s.User}\""
                    : $"{RadioName}: accesso rifiutato (##ID0): nome o parola d'ordine sbagliati (menu LAN della radio)");

            lock (_sockLock)
            {
                if (reconnect && !_open) throw new KenwoodLanException(KenwoodLanError.Closed, $"{Name} chiusa");
                _c = c; _ns = ns;
                _frame.Clear();
                _frame.AddRange(frame);   // eventuale coda già ricevuta dopo ##ID1;
                Interlocked.Exchange(ref _lastTxTicks, Environment.TickCount64);
                _pendingKeepAlive.Clear();
            }
            Interlocked.Increment(ref _logins);
            SetStatus(KenwoodLanStatus.Connected, $"{RadioName} collegato in rete ({_s.Host}:{_s.Port})");
            c = null!;   // ora appartiene al trasporto
            ProcessIncoming(Array.Empty<byte>(), 0);   // smaltisce l'eventuale coda
        }
        finally { c?.Dispose(); }
    }

    void Send(NetworkStream ns, string cmd, string traceText)
    {
        var b = Latin1.GetBytes(cmd);
        try { ns.Write(b, 0, b.Length); }
        catch (Exception ex) { throw new KenwoodLanException(KenwoodLanError.Network, $"{RadioName}: invio non riuscito ({ex.Message})", ex); }
        Trace?.Invoke("LAN TX " + traceText);
    }

    /// <summary>Durante l'accesso: aspetta la risposta "prefix…;". Altri messaggi ## vengono interpretati, il resto scartato.</summary>
    string ExpectLan(TcpClient c, NetworkStream ns, List<byte> frame, string prefix)
    {
        long deadline = Environment.TickCount64 + _s.LoginTimeoutMs;
        var buf = new byte[1024];
        while (true)
        {
            // prima i frame già completi nel buffer
            int semi;
            while ((semi = frame.IndexOf((byte)';')) >= 0)
            {
                var f = Latin1.GetString(frame.GetRange(0, semi + 1).ToArray());
                frame.RemoveRange(0, semi + 1);
                Trace?.Invoke("LAN RX " + f);
                if (f.StartsWith(prefix, StringComparison.Ordinal)) return f;
                if (f.StartsWith("##", StringComparison.Ordinal)) HandleLanFrame(f);
            }
            long left = deadline - Environment.TickCount64;
            if (left <= 0) throw new KenwoodLanException(KenwoodLanError.Timeout, $"{RadioName}: nessuna risposta a {prefix} (è davvero la porta KNS della radio?)");
            bool readable;
            try { readable = c.Client.Poll((int)Math.Min(left, 200) * 1000, SelectMode.SelectRead); }
            catch (Exception ex) { throw new KenwoodLanException(KenwoodLanError.Network, ex.Message, ex); }
            if (!readable) continue;
            int n;
            try { n = ns.Read(buf, 0, buf.Length); }
            catch (Exception ex) { throw new KenwoodLanException(KenwoodLanError.Closed, $"{RadioName}: collegamento chiuso durante l'accesso ({ex.Message})", ex); }
            if (n == 0) throw new KenwoodLanException(KenwoodLanError.Closed, $"{RadioName}: la radio ha chiuso il collegamento durante l'accesso");
            for (int i = 0; i < n; i++) frame.Add(buf[i]);
            if (frame.Count > MaxFrame) frame.Clear();
        }
    }

    // ------------------------------------------------------------------ thread di ricezione, mantenimento, ricollegata

    void PumpLoop()
    {
        var buf = new byte[4096];
        int delay = Math.Max(10, _s.ReconnectInitialDelayMs);
        while (_open)
        {
            TcpClient? c; NetworkStream? ns;
            lock (_sockLock) { c = _c; ns = _ns; }
            if (ns == null || c == null)
            {
                if (!_s.AutoReconnect) { Fatal(KenwoodLanStatus.Failed, LastError.Length > 0 ? LastError : $"{Name}: collegamento perso"); return; }
                if (_stop.Wait(delay)) return;
                if (!_open) return;
                try
                {
                    ConnectAndLogin(true);
                    delay = Math.Max(10, _s.ReconnectInitialDelayMs);
                }
                catch (KenwoodLanException ex) when (ex.Kind == KenwoodLanError.AuthFailed || ex.Kind == KenwoodLanError.BadSettings)
                {
                    Fatal(KenwoodLanStatus.AuthFailed, ex.Message);
                    return;
                }
                catch (Exception ex)
                {
                    // ##CN0 subito dopo una caduta è normale: la radio non ha ancora liberato la sessione precedente
                    if (!_open) return;
                    delay = Math.Min(delay * 2, Math.Max(delay, _s.ReconnectMaxDelayMs));
                    LastError = ex.Message;
                    SetStatus(KenwoodLanStatus.Reconnecting, $"{ex.Message} — nuovo tentativo fra {delay / 1000.0:0.#} s");
                }
                continue;
            }

            try
            {
                if (c.Client.Poll(100_000, SelectMode.SelectRead))
                {
                    int n = ns.Read(buf, 0, buf.Length);
                    if (n == 0) throw new IOException("collegamento chiuso dalla radio");
                    ProcessIncoming(buf, n);
                }
                KeepAlive();
            }
            catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException or InvalidOperationException)
            {
                if (!_open) return;
                DropSocket($"{Name}: collegamento perso ({ex.Message})");
            }
        }
    }

    void KeepAlive()
    {
        long now = Environment.TickCount64;
        lock (_sockLock)
        {
            // una risposta che non arriva entro 3 s non va più attesa (altrimenti si mangerebbe quella chiesta da Hamlib)
            while (_pendingKeepAlive.Count > 0 && now - _pendingKeepAlive.Peek() > 3000) _pendingKeepAlive.Dequeue();
            if (_ns == null || now - Interlocked.Read(ref _lastTxTicks) < _s.KeepAliveIntervalMs) return;
            var b = Latin1.GetBytes(_s.KeepAliveCommand);
            _ns.Write(b, 0, b.Length);
            Interlocked.Exchange(ref _lastTxTicks, now);
            if (!_s.KeepAliveCommand.StartsWith("##", StringComparison.Ordinal)) _pendingKeepAlive.Enqueue(now);
        }
        Trace?.Invoke("LAN TX " + _s.KeepAliveCommand + " (mantenimento)");
    }

    /// <summary>Divide in frame ";" i byte ricevuti: i "##" e le risposte al mantenimento si tolgono, il resto va al lettore.</summary>
    void ProcessIncoming(byte[] data, int n)
    {
        var deliver = new List<byte[]>();
        var lan = new List<string>();
        lock (_sockLock)
        {
            for (int i = 0; i < n; i++)
            {
                _frame.Add(data[i]);
                if (data[i] != (byte)';')
                {
                    if (_frame.Count > MaxFrame) { deliver.Add(_frame.ToArray()); _frame.Clear(); }
                    continue;
                }
                var f = _frame.ToArray();
                _frame.Clear();
                if (f.Length >= 2 && f[0] == (byte)'#' && f[1] == (byte)'#') { lan.Add(Latin1.GetString(f)); continue; }
                if (_pendingKeepAlive.Count > 0 && StartsWith(f, _kaAnswerPrefix)) { _pendingKeepAlive.Dequeue(); continue; }
                deliver.Add(f);
            }
            // frame completi rimasti dalla fase di accesso
            if (n == 0)
            {
                int semi;
                while ((semi = _frame.IndexOf((byte)';')) >= 0)
                {
                    var f = _frame.GetRange(0, semi + 1).ToArray();
                    _frame.RemoveRange(0, semi + 1);
                    if (f.Length >= 2 && f[0] == (byte)'#' && f[1] == (byte)'#') lan.Add(Latin1.GetString(f)); else deliver.Add(f);
                }
            }
        }
        foreach (var l in lan) { Trace?.Invoke("LAN RX " + l); HandleLanFrame(l); }
        if (deliver.Count > 0)
            lock (_rxLock) { foreach (var d in deliver) _rx.Enqueue(d); Monitor.PulseAll(_rxLock); }
    }

    static bool StartsWith(byte[] f, string prefix)
    {
        if (f.Length < prefix.Length) return false;
        for (int i = 0; i < prefix.Length; i++) if (f[i] != (byte)prefix[i]) return false;
        return true;
    }

    void HandleLanFrame(string f)
    {
        if (f.StartsWith("##TI", StringComparison.Ordinal) && f.Length >= 6)
        {
            TxAuthorized = f[4] == '1';
            if (f[4] == '0') { LastError = $"{RadioName}: trasmissione non permessa a questo utente (##TI0)"; RaiseStatus(LastError); }
        }
        else if (f.StartsWith("##UE", StringComparison.Ordinal) && f.Length >= 6)
        {
            UserEnabled = f[4] == '1';
            if (f[4] == '0') { LastError = $"{RadioName}: utente disabilitato dall'amministratore (##UE0)"; RaiseStatus(LastError); }
        }
        try { LanMessage?.Invoke(f); } catch { }
    }

    void DropSocket(string? reason)
    {
        TcpClient? c;
        lock (_sockLock)
        {
            c = _c; _c = null; _ns = null; _frame.Clear(); _pendingKeepAlive.Clear();
        }
        if (c == null) return;
        try { c.Client.Shutdown(SocketShutdown.Both); } catch { }
        try { c.Dispose(); } catch { }
        if (reason != null && _open)
        {
            LastError = reason;
            SetStatus(KenwoodLanStatus.Reconnecting, reason);
        }
    }

    void Fatal(KenwoodLanStatus st, string msg)
    {
        LastError = msg;
        _fatal = msg;
        SetStatus(st, msg);
        lock (_rxLock) Monitor.PulseAll(_rxLock);
    }

    void SetStatus(KenwoodLanStatus st, string msg)
    {
        lock (_rxLock) _status = st;
        Trace?.Invoke($"LAN stato {st}: {msg}");
        try { StatusChanged?.Invoke(st, msg); } catch { }
    }

    void RaiseStatus(string msg) { try { StatusChanged?.Invoke(Status, msg); } catch { } }

    // ------------------------------------------------------------------ IPortTransport

    /// <summary>
    /// Scrive comandi CAT. Durante una ricollegata i byte vengono scartati (Hamlib vede un tempo scaduto e ritenta);
    /// senza ricollegata automatica lancia.
    /// </summary>
    public void Write(byte[] buffer, int offset, int count)
    {
        if (_fatal != null) throw new IOException(_fatal);
        if (!_open) throw new IOException($"{Name} chiusa");
        lock (_sockLock)
        {
            if (_ns == null)
            {
                if (!_s.AutoReconnect) throw new IOException(LastError.Length > 0 ? LastError : $"{Name}: non collegato");
                Interlocked.Add(ref _dropped, count);
                return;
            }
            try
            {
                _ns.Write(buffer, offset, count);
                Interlocked.Exchange(ref _lastTxTicks, Environment.TickCount64);
            }
            catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
            {
                Interlocked.Add(ref _dropped, count);
                if (!_s.AutoReconnect) throw new IOException($"{Name}: invio non riuscito ({ex.Message})", ex);
                // la caduta la gestisce il thread di ricezione
                try { _c?.Client.Shutdown(SocketShutdown.Both); } catch { }
            }
        }
    }

    /// <summary>Manda un comando "##…;" (es. "##KN0;", "##ST;"): la risposta arriva con <see cref="LanMessage"/>.</summary>
    public void SendLanCommand(string command)
    {
        if (!command.StartsWith("##", StringComparison.Ordinal) || !command.EndsWith(';')) throw new ArgumentException("Il comando deve essere \"##…;\"", nameof(command));
        var b = Latin1.GetBytes(command);
        Write(b, 0, b.Length);
    }

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        lock (_rxLock)
        {
            long deadline = Environment.TickCount64 + Math.Max(0, timeoutMs);
            while (_rx.Count == 0)
            {
                if (_fatal != null) throw new IOException(_fatal);
                if (!_open) throw new IOException($"{Name} chiusa");
                long left = deadline - Environment.TickCount64;
                if (left <= 0) return 0;
                Monitor.Wait(_rxLock, (int)left);
            }
            int got = 0;
            while (got < count && _rx.Count > 0)
            {
                var head = _rx.Peek();
                int take = Math.Min(count - got, head.Length - _rxOffset);
                Buffer.BlockCopy(head, _rxOffset, buffer, offset + got, take);
                got += take; _rxOffset += take;
                if (_rxOffset >= head.Length) { _rx.Dequeue(); _rxOffset = 0; }
            }
            return got;
        }
    }
}
