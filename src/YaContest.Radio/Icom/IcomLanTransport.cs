// YA-CONTEST — GPL-3.0-or-later
// Trasporto a byte verso una radio Icom collegata in rete (protocollo UDP di RS-BA1): accede alla radio, apre il
// flusso CI-V e lo presenta come una porta seriale CI-V qualsiasi. Sopra si mette una SharedPort e, per Hamlib, un
// HamlibBridge con il modello Icom normale (IC-7610 = 3078, IC-9700 = 3081, IC-705 = 3085…).
// Il protocollo è quello documentato e implementato da wfview (https://gitlab.com/eliggett/wfview, GPL-3, di
// Phil Taylor M0VSE, Elliott Liggett W6EL e collaboratori), a sua volta basato su "kappanhang" (HA2NON, ES1AKOS, W6EL).
//
// Caduta del collegamento: se dalla radio non arriva niente per LinkTimeoutMs si chiude tutto (inviando comunque i
// pacchetti di chiusura) e si ritenta con attese crescenti; intanto Read restituisce 0 e Write scarta i byte (Hamlib
// va in timeout e ritenta da solo). Open() invece lancia IOException con un messaggio chiaro se il primo accesso non
// riesce (radio che non risponde, utente/password errati, radio occupata da un altro programma).
// Niente DTR/RTS: il PTT passa dal CAT. Audio (porta 50003) solo con IcomLanSettings.EnableAudio: vedi
// IcomAudioStream.cs e la proprietà Audio; senza, il comportamento è quello di solo CAT.
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace YaContest.Radio.Icom;

/// <summary>Radio Icom sulla LAN come <see cref="Ports.IPortTransport"/> che trasporta il flusso CI-V grezzo.</summary>
public sealed class IcomLanTransport : Ports.IPortTransport
{
    readonly object _lock = new();
    readonly Stopwatch _clock = Stopwatch.StartNew();
    IcomControlStream? _ctl;
    IcomCivStream? _civ;
    IcomAudioStream? _aud;
    Socket? _audioReserve;
    readonly IcomLanAudio? _audio;
    int _generation;
    BlockingCollection<byte[]>? _rxq;
    byte[]? _left; int _leftOff;
    volatile bool _open;
    Timer? _supervisor;
    int _supBusy;
    long _attemptDeadline, _nextAttempt;
    int _failures;
    ManualResetEventSlim? _outcome;
    string? _failure; bool _failurePermanent;
    IcomLanState _state = IcomLanState.Closed;
    string _status = "chiuso";
    string _lastError = "";
    IPAddress? _address;

    public IcomLanTransport(IcomLanSettings settings)
    {
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        if (Settings.EnableAudio) _audio = new IcomLanAudio(Settings);
    }

    /// <summary>Audio della radio (null se <see cref="IcomLanSettings.EnableAudio"/> è falso). Vive quanto il trasporto.</summary>
    public IcomLanAudio? Audio => _audio;

    public IcomLanSettings Settings { get; }
    public string Name => $"LAN {Settings.Host}";
    /// <summary>true tra Open e Close, anche mentre si ricollega (la "porta" resta aperta per chi la usa).</summary>
    public bool IsOpen => _open;
    /// <summary>true quando il flusso CI-V è aperto e i comandi passano.</summary>
    public bool IsConnected { get { lock (_lock) return _state == IcomLanState.Connected; } }
    public bool HasControlLines => false;
    public bool Dtr { get; set; }
    public bool Rts { get; set; }

    public IcomLanState State { get { lock (_lock) return _state; } }
    /// <summary>Descrizione dello stato in italiano, per la barra di stato o la finestra delle impostazioni.</summary>
    public string Status { get { lock (_lock) return _status; } }
    /// <summary>Ultimo errore (vuoto se non ce ne sono stati dall'ultimo Open).</summary>
    public string LastError { get { lock (_lock) return _lastError; } }
    /// <summary>Nome della radio annunciato dal server (es. "IC-7610"), dopo l'accesso.</summary>
    public string? RadioName { get; private set; }
    /// <summary>Indirizzo CI-V della radio annunciato dal server, dopo l'accesso.</summary>
    public byte? RadioCivAddress { get; private set; }
    /// <summary>Quante volte si è ricollegato da solo dopo una caduta.</summary>
    public int Reconnects { get; private set; }

    /// <summary>Cambio di stato (chiamato da un thread in sottofondo: nell'interfaccia passare al thread della UI).</summary>
    public event Action<IcomLanState, string>? StatusChanged;
    /// <summary>Per il registro di diagnosi.</summary>
    public Action<string>? Trace { get; set; }

    // ---------------------------------------------------------------- apertura e chiusura

    public void Open()
    {
        if (_open) return;
        if (string.IsNullOrWhiteSpace(Settings.Host)) throw new IOException("Icom LAN: manca l'indirizzo della radio");
        if (Settings.ControlPort is <= 0 or > 65535) throw new IOException($"Icom LAN: porta di controllo non valida ({Settings.ControlPort})");
        _address = Resolve(Settings.Host);
        ManualResetEventSlim outcome;
        lock (_lock)
        {
            _rxq = new BlockingCollection<byte[]>();
            _left = null;
            _lastError = "";
            _failures = 0;
            Reconnects = 0;
            _outcome = outcome = new ManualResetEventSlim(false);
            _open = true;
        }
        StartAttempt(IcomLanState.Connecting);
        outcome.Wait(Math.Max(1000, Settings.OpenTimeoutMs));
        string? fail;
        IcomControlStream? ctl;
        lock (_lock)
        {
            ctl = _ctl;
            fail = _state == IcomLanState.Connected ? null
                : _failure ?? (ctl == null || !ctl.HeardFromRemote
                    ? $"{Settings.Host}:{Settings.ControlPort} non risponde (radio spenta, indirizzo o porta sbagliati, LAN della radio disattivata)"
                    : $"accesso non completato ({ctl.Phase})");
            if (fail == null) { _outcome = null; _failure = null; }
        }
        outcome.Dispose();
        if (fail != null)
        {
            Shutdown(graceful: true);
            SetState(IcomLanState.Error, "Icom LAN: " + fail, fail);
            throw new IOException($"Icom LAN {Settings.Host}: {fail}");
        }
        lock (_lock) _supervisor = new Timer(Supervise, null, 200, 200);
    }

    public void Close()
    {
        if (!_open) return;
        Shutdown(graceful: true);
        SetState(IcomLanState.Closed, "chiuso");
    }

    public void Dispose()
    {
        Close();
        _audio?.Dispose();
    }

    void Shutdown(bool graceful)
    {
        Timer? sup;
        lock (_lock)
        {
            _open = false;
            sup = _supervisor; _supervisor = null;
        }
        if (sup != null)
        {
            using var done = new ManualResetEvent(false);
            if (sup.Dispose(done)) done.WaitOne(2000);
        }
        Teardown(graceful ? 300 : 0);
        lock (_lock) { _rxq?.CompleteAdding(); }
    }

    static IPAddress Resolve(string host)
    {
        host = host.Trim();
        if (IPAddress.TryParse(host, out var ip)) return ip;
        try
        {
            var all = Dns.GetHostAddresses(host);
            return all.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork)
                ?? throw new IOException($"Icom LAN: {host} non ha un indirizzo IPv4");
        }
        catch (SocketException ex) { throw new IOException($"Icom LAN: nome {host} non trovato ({ex.Message})"); }
    }

    // ---------------------------------------------------------------- tentativi di collegamento

    void StartAttempt(IcomLanState state)
    {
        var s = Settings;
        int gen;
        IcomControlStream ctl;
        IcomCivStream civ;
        lock (_lock)
        {
            if (!_open) return;
            gen = ++_generation;
            _failure = null; _failurePermanent = false;
            civ = new IcomCivStream { Trace = Trace };
            int audioPort;
            if (_audio != null)
            {
                // il flusso audio deve ricevere sulla porta dichiarata nella richiesta del flusso
                _aud = new IcomAudioStream { Trace = Trace };
                audioPort = _aud.LocalPort;
            }
            else
            {
                _audioReserve = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                _audioReserve.Bind(new IPEndPoint(IPAddress.Any, 0));
                audioPort = ((IPEndPoint)_audioReserve.LocalEndPoint!).Port;
            }
            ctl = new IcomControlStream(s, () => (civ.LocalPort, audioPort)) { Trace = Trace };
            ctl.FatalError = msg => OnFailure(gen, msg, permanent: true);
            ctl.TransientError = msg => OnFailure(gen, msg, permanent: false);
            ctl.StreamReady = (civPort, audioPort) => OnStreamReady(gen, civPort, audioPort);
            civ.Ready = () => OnCivReady(gen);
            civ.Data = d => OnCivData(gen, d);
            _ctl = ctl; _civ = civ;
            _attemptDeadline = _clock.ElapsedMilliseconds + Math.Max(1000, s.OpenTimeoutMs);
        }
        SetState(state, state == IcomLanState.Connecting ? $"collegamento a {s.Host}…" : $"nuovo tentativo di collegamento a {s.Host}…");
        try { ctl.Start(new IPEndPoint(_address!, s.ControlPort)); }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { OnFailure(gen, $"rete non raggiungibile ({ex.Message})", permanent: false); }
    }

    void OnStreamReady(int gen, int civPort, int audioPort)
    {
        IcomCivStream? civ; IcomControlStream? ctl; IcomAudioStream? aud;
        lock (_lock)
        {
            if (gen != _generation) return;
            civ = _civ; ctl = _ctl; aud = _aud;
        }
        if (civ == null || ctl == null) return;
        RadioName = ctl.Radio?.Name;
        RadioCivAddress = ctl.Radio?.Civ;
        if (aud != null && aud.Remote == null && _audio != null && audioPort is > 0 and <= 65535)
        {
            // l'audio non deve mai impedire il CAT: un errore qui finisce solo nel registro
            try
            {
                _audio.Attach(aud, ctl.AudioRxRate, ctl.AudioTxRate);
                aud.Start(new IPEndPoint(_address!, audioPort));
                Trace?.Invoke($"Icom LAN: flusso audio sulla porta {audioPort}, RX {ctl.AudioRxRate} Hz, TX {(ctl.AudioTxRate > 0 ? ctl.AudioTxRate + " Hz" : "no")}");
            }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException or InvalidOperationException)
            {
                Trace?.Invoke($"Icom LAN: apertura del flusso audio non riuscita ({ex.Message})");
            }
        }
        if (civ.Remote != null) return;   // flusso già avviato (status ripetuto)
        try { civ.Start(new IPEndPoint(_address!, civPort)); }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException or InvalidOperationException)
        {
            OnFailure(gen, $"apertura del flusso CI-V non riuscita ({ex.Message})", permanent: false);
        }
    }

    void OnCivReady(int gen)
    {
        bool reconnected;
        lock (_lock)
        {
            if (gen != _generation || !_open) return;
            reconnected = _state == IcomLanState.Reconnecting;
            _failures = 0;
            _failure = null;
            if (reconnected) Reconnects++;
        }
        var radio = RadioName ?? "radio";
        var civ = RadioCivAddress is byte b ? $" (CI-V {b:X2}h)" : "";
        SetState(IcomLanState.Connected, $"collegato a {radio}{civ} su {Settings.Host}" + (reconnected ? " (ricollegato)" : ""));
        lock (_lock) _outcome?.Set();
    }

    void OnCivData(int gen, byte[] d)
    {
        BlockingCollection<byte[]>? q;
        lock (_lock)
        {
            if (gen != _generation) return;
            q = _rxq;
        }
        var sc = _scope;
        if (sc != null)
        {
            // righe dello scopio (27 00): solo al panadapter. Sono molte e lunghe e Hamlib le prenderebbe per risposte
            var lines = new List<byte[]>();
            d = IcomScopeParser.Split(d, lines);
            foreach (var f in lines)
                if (sc.Feed(f) is { } line) { try { ScopeLine?.Invoke(line); } catch { } }
            if (d.Length == 0) return;
        }
        try { q?.Add(d); } catch (InvalidOperationException) { }
    }

    // ---------------------------------------------------------------- scopio (panadapter dalla radio, come IP-TRX-CTRL 0.5.x)

    volatile IcomScopeParser? _scope;
    long _scopeKick;

    /// <summary>Righe dello spettro dallo scopio della radio (dal thread di ricezione).</summary>
    public event Action<IcomScopeLine>? ScopeLine;
    /// <summary>Profilo della radio collegata (dal nome in rete o dall'indirizzo CI-V), se è tra quelle note.</summary>
    public IcomRadioProfile? Profile => IcomRadioProfiles.Detect(RadioName, RadioCivAddress ?? 0);
    public bool ScopeEnabled => _scope != null;
    public string ScopeStatus { get; private set; } = "";

    /// <summary>
    /// Accende o spegne lo scopio sul flusso CI-V di rete (27 10 / 27 11). Acceso, le righe 27 00 non arrivano più a Hamlib
    /// ma a <see cref="ScopeLine"/>; se per 5 s non ne arrivano si riaccende l'uscita (la radio la spegne quando cambiano
    /// le impostazioni dello scopio).
    /// </summary>
    public void EnableScope(bool on)
    {
        if (on)
        {
            var prof = Profile;
            if (prof is { ScopeAmpMax: 0 }) { ScopeStatus = $"{prof.Key}: scopio in rete non ancora disponibile"; return; }
            _scope ??= new IcomScopeParser { AmpMax = prof?.ScopeAmpMax ?? 160 };
            KickScope();
        }
        else
        {
            var had = _scope != null;
            _scope = null;
            if (had && IsConnected && RadioCivAddress is byte a) foreach (var c in IcomScopeParser.EnableCommands(a, false)) WriteCiv(c);
            ScopeStatus = "";
        }
    }

    void KickScope()
    {
        var sc = _scope;
        if (sc == null || !IsConnected || RadioCivAddress is not byte a) return;
        sc.RadioAddr = a;
        _scopeKick = _clock.ElapsedMilliseconds;
        foreach (var c in IcomScopeParser.EnableCommands(a)) WriteCiv(c);
        ScopeStatus = $"scopio di {RadioName ?? "radio"} (CI-V {a:X2}h) sul flusso di rete";
    }

    void WriteCiv(byte[] frame) { try { Write(frame, 0, frame.Length); } catch (IOException) { } }

    void ScopeWatchdog()
    {
        var sc = _scope;
        if (sc == null || !IsConnected) return;
        long now = _clock.ElapsedMilliseconds;
        bool stale = (DateTime.UtcNow - sc.LastLineUtc).TotalSeconds > 5;
        if (stale && now - _scopeKick > 5000) KickScope();
    }

    void OnFailure(int gen, string msg, bool permanent)
    {
        lock (_lock)
        {
            if (gen != _generation) return;
            _failure = msg;
            _failurePermanent = permanent;
            _lastError = msg;
            _outcome?.Set();
        }
        Trace?.Invoke("Icom LAN: " + msg);
    }

    /// <summary>Ogni 200 ms: controlla che il collegamento sia vivo e gestisce i nuovi tentativi.</summary>
    void Supervise(object? _)
    {
        if (Interlocked.Exchange(ref _supBusy, 1) == 1) return;
        try
        {
            var now = _clock.ElapsedMilliseconds;
            string? lost = null; bool permanent = false; bool startNew = false;
            lock (_lock)
            {
                if (!_open) return;
                var hasStreams = _ctl != null;
                if (_state == IcomLanState.Connected)
                {
                    if (_failure != null) { lost = _failure; permanent = _failurePermanent; }
                    else if (_ctl!.MsSinceLastRx > Settings.LinkTimeoutMs || _civ!.MsSinceLastRx > Settings.LinkTimeoutMs)
                        lost = $"collegamento perso (nessuna risposta da {Settings.Host} da {Settings.LinkTimeoutMs / 1000.0:0.#} s)";
                }
                else if (_state is IcomLanState.Reconnecting or IcomLanState.Connecting)
                {
                    if (hasStreams)
                    {
                        if (_failure != null) { lost = _failure; permanent = _failurePermanent; }
                        else if (now > _attemptDeadline)
                            lost = _ctl!.HeardFromRemote ? $"accesso non completato ({_ctl.Phase})" : $"{Settings.Host} non risponde";
                    }
                    else if (now >= _nextAttempt) startNew = true;
                }
                if (lost != null)
                {
                    _lastError = lost;
                    _failures++;
                    var delay = Settings.ReconnectDelayMs * Math.Min(4, 1 << Math.Min(_failures - 1, 2));
                    _nextAttempt = now + delay;
                }
            }
            if (lost != null)
            {
                Trace?.Invoke("Icom LAN: " + lost);
                Teardown(0);
                if (permanent) SetState(IcomLanState.Error, "Icom LAN: " + lost, lost);
                else SetState(IcomLanState.Reconnecting, $"Icom LAN: {lost}; nuovo tentativo tra poco", lost);
            }
            else if (startNew) StartAttempt(IcomLanState.Reconnecting);
            else ScopeWatchdog();
        }
        catch (Exception ex) { Trace?.Invoke("Icom LAN: " + ex.Message); }
        finally { Volatile.Write(ref _supBusy, 0); }
    }

    /// <summary>Chiude i flussi in corso inviando i pacchetti di chiusura (open/close CI-V, rimozione del token, disconnect).</summary>
    void Teardown(int waitMs)
    {
        IcomControlStream? ctl; IcomCivStream? civ; Socket? audio; IcomAudioStream? aud;
        lock (_lock)
        {
            ctl = _ctl; civ = _civ; audio = _audioReserve; aud = _aud;
            _ctl = null; _civ = null; _audioReserve = null; _aud = null;
            _generation++;
        }
        _audio?.Detach(aud);
        try { if (aud?.Remote != null) aud.SendDisconnect(); } catch { }
        try { aud?.Dispose(); } catch { }
        try { if (civ?.Remote != null) civ.Close(); } catch { }
        try { if (ctl?.Remote != null) ctl.Disconnect(waitMs); } catch { }
        try { civ?.Dispose(); } catch { }
        try { ctl?.Dispose(); } catch { }
        try { audio?.Dispose(); } catch { }
    }

    void SetState(IcomLanState state, string status, string? error = null)
    {
        lock (_lock)
        {
            if (_state == state && _status == status) return;
            _state = state; _status = status;
            if (error != null) _lastError = error;
        }
        Trace?.Invoke("Icom LAN: " + status);
        try { StatusChanged?.Invoke(state, status); } catch { }
    }

    // ---------------------------------------------------------------- byte CI-V

    /// <summary>Invia byte CI-V alla radio. Mentre il collegamento è caduto i byte vengono scartati (niente eccezione).</summary>
    public void Write(byte[] buffer, int offset, int count)
    {
        if (!_open) throw new IOException($"{Name} chiusa");
        if (count <= 0) return;
        IcomCivStream? civ;
        lock (_lock) civ = _state == IcomLanState.Connected ? _civ : null;
        if (civ == null || !civ.IsOpenStream) { Trace?.Invoke($"Icom LAN: non collegato, scartati {count} byte"); return; }
        // pacchetti piccoli: un frame CI-V è al massimo qualche centinaio di byte
        for (int o = 0; o < count; o += 1000) civ.SendCiv(buffer, offset + o, Math.Min(1000, count - o));
    }

    public int Read(byte[] buffer, int offset, int count, int timeoutMs)
    {
        var q = _rxq;
        if (!_open || q == null) throw new IOException($"{Name} chiusa");
        if (_left == null)
        {
            if (!q.TryTake(out var chunk, Math.Max(0, timeoutMs)))
            {
                if (!_open) throw new IOException($"{Name} chiusa");
                return 0;
            }
            _left = chunk; _leftOff = 0;
        }
        int n = Math.Min(count, _left.Length - _leftOff);
        Buffer.BlockCopy(_left, _leftOff, buffer, offset, n);
        _leftOff += n;
        if (_leftOff >= _left.Length) _left = null;
        return n;
    }
}
