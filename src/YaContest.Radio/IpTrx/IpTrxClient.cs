// YA-CONTEST — GPL-3.0-or-later
// Client del protocollo di IP-TRX-CTRL (di IC8TEM): YA-CONTEST prende il posto del client grafico di IP-TRX-CTRL e
// comanda la radio della stazione attraverso il server IP-TRX-CTRL che le sta accanto.
//  - due canali TCP cifrati (controllo e audio) con la chiave dell'abbinamento, come il client di IP-TRX-CTRL 0.5.x
//    (SecureChannel, messaggi del protocollo P3);
//  - comandi: frequenza e modo, VFO B e split, potenza, PTT (rinnovato ogni 250 ms: il server lo toglie da solo dopo 1 s),
//    CW come testo (il server lo manda col keyer della radio via CAT o col tasto su DTR/RTS, come è impostato lì);
//  - audio in cuffia dal server (Opus 16 kbit/s o PCM, 8 kHz) e audio dal PC verso la radio durante il PTT;
//  - panadapter (righe dello spettro) solo se il flusso a banda larga è permesso (WidebandPolicy).
// Il ciclo delle porte, UPnP e il ritrovo sui broker MQTT del client di IP-TRX-CTRL non sono qui: l'indirizzo e le due
// porte del server si scrivono nelle impostazioni (porte fisse impostate sul server, rete locale o VPN).
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.IpTrx;

public enum IpTrxState { Stopped, Connecting, Connected, Busy, Error }

public sealed class IpTrxClientSettings
{
    public string Host { get; init; } = "";
    public int ControlPort { get; init; }
    public int AudioPort { get; init; }
    /// <summary>Chiave dell'abbinamento (32 byte), ottenuta con <see cref="IpTrxClient.PairAsync"/>.</summary>
    public byte[] MasterKey { get; init; } = Array.Empty<byte>();
    /// <summary>Nominativo mostrato al server (e agli altri client).</summary>
    public string Callsign { get; init; } = "";
    /// <summary>Versione di YA-CONTEST, mostrata nel campo «rete» del saluto.</summary>
    public string AppVersion { get; init; } = "";
    public WidebandMode Wideband { get; init; } = WidebandMode.Auto;
}

public sealed class IpTrxClient : IDisposable
{
    /// <summary>Protocollo e versione di IP-TRX-CTRL di cui YA-CONTEST parla i messaggi (saluto «P3 0.5.4»).</summary>
    public const string ProtocolTag = "P3 0.5.4";
    public const int DefaultTimeoutMs = 6000;

    readonly IpTrxClientSettings _s;
    readonly object _lock = new();
    CancellationTokenSource? _cts;
    IMsgChannel? _control, _audio;
    readonly OpusTx _opusTx = new();
    readonly OpusRx _opusRx = new();
    uint _txSeq;
    volatile bool _ptt;
    DateTime _pttChanged = DateTime.MinValue;
    DateTime _busyUntil = DateTime.MinValue;
    long _pingSentTicks;      // ping in attesa di risposta (0 = nessuno)
    bool _spectrumAsked;
    volatile bool _spectrumWanted;

    public IpTrxClient(IpTrxClientSettings s)
    {
        _s = s;
        Policy.Mode = s.Wideband;
    }

    public IpTrxClientSettings Settings => _s;
    public IpTrxState State { get; private set; } = IpTrxState.Stopped;
    public string Status { get; private set; } = "";
    public RigTelemetry Telemetry { get; private set; } = new();
    public bool HasTelemetry { get; private set; }
    public bool ListenOnly { get; private set; }
    public string ListenOnlyOperator { get; private set; } = "";
    public string PeerCallsign { get; private set; } = "";
    public string PeerVersion { get; private set; } = "";
    public bool AudioConnected => _audio != null;
    public bool Ptt => _ptt;
    public WidebandPolicy Policy { get; } = new();
    public LinkMeter Meter { get; } = new();
    public LinkSample LastSample { get; private set; }
    /// <summary>Il panadapter è aperto: lo spettro serve (arriva solo se la banda larga è permessa).</summary>
    public bool SpectrumWanted { get => _spectrumWanted; set { _spectrumWanted = value; ApplyWideband(force: false); } }
    /// <summary>Lo spettro è stato chiesto al server in questo momento.</summary>
    public bool SpectrumActive => _spectrumAsked;
    public long AudioPackets { get; private set; }
    public long SpectrumLines { get; private set; }
    public long TxFrames => _txSeq;

    public event Action<IpTrxState, string>? StateChanged;
    public event Action<RigTelemetry>? TelemetryReceived;
    /// <summary>Rotori della stazione remota (server 0.6.5 o successivo); vuoto se non ne ha o non è collegato.</summary>
    public IReadOnlyList<RemoteRotor> Rotors { get; private set; } = Array.Empty<RemoteRotor>();
    public event Action? RotorsChanged;
    public event Action<SpectrumLine>? SpectrumReceived;
    /// <summary>Audio dal server: PCM 16 bit mono a 8 kHz, un blocco (di solito 320 campioni).</summary>
    public event Action<short[]>? AudioReceived;
    /// <summary>Avvisi del server (QSY rifiutato, trasmissione non permessa, ROS…) da mostrare all'operatore.</summary>
    public event Action<string>? Notice;
    /// <summary>Ogni 2 s: misure della linea e stato della banda larga.</summary>
    public event Action<LinkSample, bool>? LinkEvaluated;
    /// <summary>Registro (diagnostica). Mai chiavi né codici.</summary>
    public Action<string>? Log { get; set; }

    // ================================================================ abbinamento

    /// <summary>
    /// Abbinamento diretto con il server (senza broker MQTT): il server deve mostrare il numero di 10 cifre
    /// (Abbinamento) o avere attivo il codice fisso di 12 cifre. Restituisce la chiave dell'abbinamento.
    /// </summary>
    public static async Task<byte[]> PairAsync(string host, int controlPort, string code, CancellationToken ct, Action<string>? log = null)
    {
        if (!IpTrxCrypto.TryNormalizeAnyCode(code, out var digits))
            throw new ArgumentException($"Servono {IpTrxCrypto.PairingDigits} cifre (numero di abbinamento) o {IpTrxCrypto.FixedCodeDigits} (codice fisso del server).");
        var ip = await ResolveAsync(host, ct).ConfigureAwait(false);
        log?.Invoke(digits.Length == IpTrxCrypto.FixedCodeDigits ? "abbinamento con il codice fisso: calcolo la chiave…" : "abbinamento con il numero temporaneo: calcolo le chiavi…");
        var secrets = await Task.Run(() => IpTrxCrypto.PairingSecrets(digits, DateTime.UtcNow), ct).ConfigureAwait(false);
        Exception? last = null;
        // ogni tentativo apre una connessione nuova: il server confronta il codice e chiude se non è quello
        foreach (var secret in secrets)
        {
            try
            {
                var master = await SecureChannel.PairAsClientAsync(new ServerAddress(ip, controlPort, controlPort), secret, ct).ConfigureAwait(false);
                log?.Invoke("abbinamento riuscito, impronta " + IpTrxCrypto.Fingerprint(master));
                return master;
            }
            catch (Exception ex) when (ex is System.Security.Cryptography.CryptographicException or IOException)
            {
                last = ex;   // codice di un'altra finestra o rifiutato: si prova il prossimo
            }
        }
        throw new InvalidOperationException("Abbinamento non riuscito: numero sbagliato o scaduto, server non in attesa di abbinamento, o codice fisso spento sul server"
            + (last != null ? $" ({last.Message})" : "") + ".");
    }

    static async Task<IPAddress> ResolveAsync(string host, CancellationToken ct)
    {
        host = (host ?? "").Trim();
        if (host.Length == 0) throw new ArgumentException("Manca l'indirizzo del server IP-TRX-CTRL.");
        if (IPAddress.TryParse(host, out var ip)) return ip;
        var all = await Dns.GetHostAddressesAsync(host, ct).ConfigureAwait(false);
        return all.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork) ?? all.FirstOrDefault()
            ?? throw new IOException($"indirizzo {host} non trovato");
    }

    // ================================================================ ciclo di collegamento

    public void Start()
    {
        lock (_lock)
        {
            if (_cts != null) return;
            if (_s.MasterKey.Length != IpTrxCrypto.KeySize) { SetState(IpTrxState.Error, "non abbinato: fai l'abbinamento con il server IP-TRX-CTRL (Impostazioni › Radio)"); return; }
            _cts = new CancellationTokenSource();
            var ct = _cts.Token;
            _ = Task.Run(() => RunAsync(ct));
            _ = Task.Run(() => HousekeepingAsync(ct));
        }
    }

    public void Stop()
    {
        CancellationTokenSource? c;
        lock (_lock) { c = _cts; _cts = null; }
        if (c == null) return;
        try { if (_ptt) SendNow(new MsgWriter(Msg.Ptt).U8(0).Build()); } catch { }
        _ptt = false;
        c.Cancel();
        CloseChannels();
        SetState(IpTrxState.Stopped, "scollegato");
    }

    public void Dispose() => Stop();

    void SetState(IpTrxState st, string text)
    {
        State = st; Status = text;
        Log?.Invoke("IP-TRX-CTRL: " + text);
        try { StateChanged?.Invoke(st, text); } catch { }
    }

    void CloseChannels()
    {
        try { Interlocked.Exchange(ref _audio, null)?.Dispose(); } catch { }
        try { Interlocked.Exchange(ref _control, null)?.Dispose(); } catch { }
    }

    async Task RunAsync(CancellationToken ct)
    {
        int failures = 0;
        while (!ct.IsCancellationRequested)
        {
            var wait = _busyUntil - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) { try { await Task.Delay(wait, ct).ConfigureAwait(false); } catch { break; } }
            IMsgChannel? ctl = null;
            ServerAddress addr = default;
            try
            {
                var ip = await ResolveAsync(_s.Host, ct).ConfigureAwait(false);
                addr = new ServerAddress(ip, _s.ControlPort, _s.AudioPort);
                SetState(IpTrxState.Connecting, $"collegamento a {_s.Host}:{_s.ControlPort}…");
                ctl = await SecureChannel.ConnectAsync(addr, ChannelKind.Control, _s.MasterKey, ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                failures++;
                // la porta risponde ma la sessione cifrata si chiude: il server non conosce questa chiave (o è occupato
                // in un abbinamento); connessione rifiutata o scaduta = server spento o porta sbagliata
                bool auth = ex is System.Security.Cryptography.CryptographicException || (ex is IOException && ex is not SocketException);
                SetState(IpTrxState.Error, auth ? "il server ha chiuso la sessione cifrata: non riconosce questo abbinamento (rifai l'abbinamento) o è una versione troppo vecchia" : $"server non raggiungibile ({ex.Message}), riprovo");
                try { await Task.Delay(TimeSpan.FromSeconds(Math.Min(30, 3 * failures)), ct).ConfigureAwait(false); } catch { break; }
                continue;
            }

            failures = 0;
            ListenOnly = false; ListenOnlyOperator = ""; HasTelemetry = false;
            SetRotors(Array.Empty<RemoteRotor>());
            _spectrumAsked = false;
            Meter.Reset(); Policy.Reset(); _opusRx.Reset();
            Interlocked.Exchange(ref _pingSentTicks, 0);
            _control = ctl;
            SetState(IpTrxState.Connected, $"collegato a {_s.Host} (controllo)");
            await SendAsync(ctl, new MsgWriter(Msg.Hello).Str(_s.Callsign).Str(("YA-CONTEST " + _s.AppVersion).Trim()).Str(ProtocolTag).Build()).ConfigureAwait(false);
            var recv = Task.Run(() => ReceiveLoopAsync(ctl, ct));

            // canale audio: se la porta non risponde il server ne apre un'altra (NewAudioPort)
            for (int attempt = 0; attempt < 3 && !ct.IsCancellationRequested && ReferenceEquals(_control, ctl); attempt++)
            {
                try
                {
                    var aud = await SecureChannel.ConnectAsync(addr, ChannelKind.Audio, _s.MasterKey, ct).ConfigureAwait(false);
                    _audio = aud;
                    _ = Task.Run(() => ReceiveLoopAsync(aud, ct));
                    SetState(IpTrxState.Connected, $"collegato a {_s.Host} (controllo e audio)");
                    break;
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
                catch (Exception ex)
                {
                    Log?.Invoke($"IP-TRX-CTRL: porta audio {addr.AudioPort} non raggiungibile ({ex.Message}), chiedo una nuova porta");
                    _newAudioPort = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
                    await SendAsync(ctl, new MsgWriter(Msg.AudioUnreachable).Build()).ConfigureAwait(false);
                    var done = await Task.WhenAny(_newAudioPort.Task, Task.Delay(15000, ct)).ConfigureAwait(false);
                    if (done != _newAudioPort.Task) break;
                    addr = addr with { AudioPort = _newAudioPort.Task.Result };
                }
            }
            if (_audio == null && !ct.IsCancellationRequested) SetState(IpTrxState.Connected, $"collegato a {_s.Host}: solo comandi, l'audio non passa (porta {addr.AudioPort})");
            ApplyWideband(force: true);

            try { await recv.ConfigureAwait(false); } catch { }
            CloseChannels();
            SetRotors(Array.Empty<RemoteRotor>());
            if (ct.IsCancellationRequested) break;
            if (State != IpTrxState.Busy) SetState(IpTrxState.Connecting, "collegamento interrotto, riconnessione…");
            try { await Task.Delay(2000, ct).ConfigureAwait(false); } catch { break; }
        }
    }

    TaskCompletionSource<int>? _newAudioPort;

    async Task ReceiveLoopAsync(IMsgChannel ch, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                byte[]? data = await ch.ReceiveAsync(ct).ConfigureAwait(false);
                if (data == null || data.Length == 0) break;
                Handle(ch, data);
            }
        }
        catch { }
        finally
        {
            if (ReferenceEquals(ch, _control))
            {
                Interlocked.CompareExchange(ref _control, null, ch);
                ch.Dispose();
                Interlocked.Exchange(ref _audio, null)?.Dispose();
            }
            else if (ReferenceEquals(ch, _audio))
            {
                Interlocked.CompareExchange(ref _audio, null, ch);
                ch.Dispose();
            }
            else ch.Dispose();
        }
    }

    void Handle(IMsgChannel ch, byte[] data)
    {
        var r = new MsgReader(data);
        switch (r.Type)
        {
            case Msg.Audio:
            {
                uint seq = r.U32();
                var pcm = r.Rest();
                Meter.OnAudio(seq, data.Length);
                EmitAudio(pcm);
                break;
            }
            case Msg.AudioOpus:
            {
                uint seq = r.U32();
                var pkt = r.Rest();
                Meter.OnAudio(seq, data.Length);
                foreach (var (_, pcm) in _opusRx.Decode(seq, pkt)) if (pcm.Length > 0) EmitAudio(pcm);
                break;
            }
            case Msg.Hello:
                PeerCallsign = r.Str();
                if (!r.AtEnd) r.Str();   // rete dell'altro PC
                PeerVersion = r.AtEnd ? "" : r.Str();
                Log?.Invoke($"IP-TRX-CTRL: server {PeerCallsign} versione {PeerVersion}");
                if (PeerVersion.Length > 0 && !PeerVersion.StartsWith("P3 ", StringComparison.Ordinal))
                    Notice?.Invoke($"Il server IP-TRX-CTRL usa un protocollo diverso ({PeerVersion}): serve la 0.3.x o successiva.");
                break;
            case Msg.Busy:
            {
                string who = r.Str();
                _busyUntil = DateTime.UtcNow.AddSeconds(30);
                SetState(IpTrxState.Busy, $"il server è occupato: è collegato {who}; riprovo tra 30 s");
                Notice?.Invoke($"Server IP-TRX-CTRL occupato: è collegato {who}. Riprovo da solo tra 30 secondi.");
                break;
            }
            case Msg.ListenOnly:
                ListenOnly = true;
                ListenOnlyOperator = r.Str();
                Notice?.Invoke($"IP-TRX-CTRL: sei in solo ascolto (trasmette {ListenOnlyOperator}).");
                break;
            case Msg.Ping:
                _ = SendAsync(ch, new MsgWriter(Msg.Pong).I64(r.I64()).Build());
                break;
            case Msg.Pong:
            {
                long sent = r.I64();
                Interlocked.Exchange(ref _pingSentTicks, 0);
                Meter.OnRtt((DateTime.UtcNow.Ticks - sent) / (double)TimeSpan.TicksPerMillisecond);
                break;
            }
            case Msg.Telemetry:
            {
                Meter.OnBytes(data.Length);
                var tel = RigTelemetry.Decode(r);
                if (tel.TxBlocked && !Telemetry.TxBlocked && _ptt)
                {
                    _ptt = false;   // ROS alto: il server ha bloccato la trasmissione, si rilascia anche qui
                    Notice?.Invoke("IP-TRX-CTRL: trasmissione bloccata dal server per ROS alto.");
                }
                Telemetry = tel; HasTelemetry = true;
                try { TelemetryReceived?.Invoke(tel); } catch { }
                break;
            }
            case Msg.Spectrum:
                Meter.OnBytes(data.Length);
                SpectrumLines++;
                if (_spectrumAsked) { try { SpectrumReceived?.Invoke(SpectrumLine.Decode(r)); } catch { } }
                break;
            case Msg.RotorList: SetRotors(RemoteRotor.DecodeList(r)); break;
            case Msg.RotorStatus: SetRotors(RemoteRotor.DecodeStatus(r, Rotors)); break;
            case Msg.ServerNotice:
            case Msg.RadioStatus:
                Notice?.Invoke(r.Str());
                break;
            case Msg.NewAudioPort:
                _newAudioPort?.TrySetResult(r.I32());
                break;
            // UdpOffer: l'audio resta su TCP (il server ci rimane finché il client non conferma l'UDP).
            // DeviceState, Memories, Note, PeerInfo: non servono a YA-CONTEST.
        }
    }

    void SetRotors(IReadOnlyList<RemoteRotor> l)
    {
        if (l.Count == 0 && Rotors.Count == 0) return;
        Rotors = l;
        try { RotorsChanged?.Invoke(); } catch { }
    }

    void EmitAudio(byte[] pcm)
    {
        AudioPackets++;
        int n = pcm.Length / 2;
        var s = new short[n];
        for (int i = 0; i < n; i++) s[i] = (short)(pcm[2 * i] | pcm[2 * i + 1] << 8);
        try { AudioReceived?.Invoke(s); } catch { }
    }

    /// <summary>Ogni 250 ms: PTT rinnovato; ogni 2 s ping e valutazione della linea.</summary>
    async Task HousekeepingAsync(CancellationToken ct)
    {
        int tick = 0;
        while (!ct.IsCancellationRequested)
        {
            try { await Task.Delay(250, ct).ConfigureAwait(false); } catch { break; }
            tick++;
            var ctl = _control;
            if (ctl == null) continue;
            try
            {
                if (_ptt && !PracticeLog.Active) await SendAsync(ctl, new MsgWriter(Msg.Ptt).U8(1).Build()).ConfigureAwait(false);
                if (tick % 8 == 0)
                {
                    if (Interlocked.Read(ref _pingSentTicks) == 0)
                    {
                        long now = DateTime.UtcNow.Ticks;
                        Interlocked.Exchange(ref _pingSentTicks, now);
                        await SendAsync(ctl, new MsgWriter(Msg.Ping).I64(now).Build()).ConfigureAwait(false);
                    }
                    EvaluateLink();
                }
            }
            catch { }
        }
    }

    void EvaluateLink()
    {
        // il server non manda la ricezione mentre trasmettiamo (e per un attimo dopo): lì niente giudizio sulla portata
        bool expectAudio = _audio != null && !_ptt && DateTime.UtcNow - _pttChanged > TimeSpan.FromSeconds(1.5);
        var s = Meter.TakeWindow(expectAudio);
        long pending = Interlocked.Read(ref _pingSentTicks);
        if (pending != 0)
        {
            // ping senza risposta: la linea è ferma almeno da tanto (TCP trattiene tutto in coda)
            double age = (DateTime.UtcNow.Ticks - pending) / (double)TimeSpan.TicksPerMillisecond;
            if (double.IsNaN(s.RttMs) || age > s.RttMs) s = s with { RttMs = age };
        }
        LastSample = s;
        if (Policy.Evaluate(s)) Log?.Invoke("IP-TRX-CTRL banda larga " + (Policy.Enabled ? "riattivata: " : "sospesa: ") + Policy.LastReason);
        _opusTx.SetBitrate(Policy.Enabled ? 24000 : 16000);   // con linea buona anche l'audio verso la radio un po' migliore
        ApplyWideband(force: false);
        try { LinkEvaluated?.Invoke(s, Policy.Enabled); } catch { }
    }

    /// <summary>Cambio di modo della banda larga dalle impostazioni (senza ricollegare).</summary>
    public void SetWidebandMode(WidebandMode m) { Policy.Mode = m; ApplyWideband(force: false); }

    void ApplyWideband(bool force)
    {
        bool on = _spectrumWanted && Policy.Enabled;
        var ctl = _control;
        if (ctl == null) { _spectrumAsked = false; return; }
        if (!force && on == _spectrumAsked) return;
        _spectrumAsked = on;
        _ = SendAsync(ctl, new MsgWriter(Msg.SpectrumOn).Bool(on).Build());
    }

    // ================================================================ comandi

    async Task SendAsync(IMsgChannel ch, byte[] msg)
    {
        try { await ch.SendAsync(msg).ConfigureAwait(false); }
        catch (Exception ex) { Log?.Invoke("IP-TRX-CTRL: invio non riuscito (" + ex.Message + ")"); }
    }

    void SendNow(byte[] msg) { var c = _control; if (c != null) _ = SendAsync(c, msg); }

    public bool Connected => _control != null;

    /// <summary>Frequenza (Hz, 0 = invariata) e modo Hamlib (USB, CW, PKTUSB…; "" = invariato).</summary>
    public void SetFreqMode(long hz, string mode) => SendNow(new MsgWriter(Msg.SetFreqMode).I64(hz).Str(mode ?? "").Build());
    /// <summary>Larghezza (Hz) del filtro della radio per un modo Hamlib.</summary>
    public void SetPassband(string mode, int hz) => SendNow(new MsgWriter(Msg.SetPassband).Str(mode).I32(hz).Build());
    /// <summary>Comando della radio del server: TUNER 0/1 (accordatore), TUNE (avvia l'accordatura), NR, NB, ANF, COMP…</summary>
    public void SetRadioCtl(string name, float value) { if (name != "TUNE" || value == 0 || !PracticeLog.Active) SendNow(new MsgWriter(Msg.SetRadioCtl).Str(name).F32(value).Build()); }
    /// <summary>Sblocca la trasmissione che il server ha fermato per ROS alto.</summary>
    public void SwrUnlock() => SendNow(new MsgWriter(Msg.SwrUnlock).Build());
    /// <summary>Gira un rotore remoto (indice da 0; -1 = tutti, ognuno con lo scostamento impostato sul server).</summary>
    public void RotorGoto(int index, double az) => SendNow(new MsgWriter(Msg.RotorGoto).I32(index).F32((float)az).F32(float.NaN).Build());
    public void RotorStop(int index) => SendNow(new MsgWriter(Msg.RotorStop).I32(index).Build());
    public void SetVfoB(long hz) => SendNow(new MsgWriter(Msg.SetVfoB).I64(hz).Build());
    public void SetSplit(bool on) => SendNow(new MsgWriter(Msg.SetSplit).Bool(on).Build());
    /// <summary>Potenza: in watt oppure relativa 0..1.</summary>
    public void SetPower(float value, bool watts) => SendNow(new MsgWriter(Msg.SetPower).F32(value).Bool(watts).Build());
    public void SetKeySpeed(int wpm) => SendNow(new MsgWriter(Msg.SetKeySpeed).I32(Math.Clamp(wpm, 5, 60)).Build());
    public void SendMorse(string text, int wpm) { if (!PracticeLog.Active) SendNow(new MsgWriter(Msg.SendMorse).Str(text).I32(Math.Clamp(wpm, 5, 60)).Build()); }
    public void StopMorse() => SendNow(new MsgWriter(Msg.StopMorse).Build());

    public void SetPtt(bool on)
    {
        if (on == _ptt || on && PracticeLog.Active) return;
        _ptt = on;
        _pttChanged = DateTime.UtcNow;
        SendNow(new MsgWriter(Msg.Ptt).U8((byte)(on ? 1 : 0)).Build());
    }

    /// <summary>Un blocco di audio verso la radio (PCM 16 bit mono a 8 kHz, 320 campioni = 40 ms), compresso con Opus.</summary>
    public void SendTxFrame(short[] frame)
    {
        var a = _audio;
        if (a == null || PracticeLog.Active) return;
        var pcm = new byte[frame.Length * 2];
        for (int i = 0; i < frame.Length; i++) { pcm[2 * i] = (byte)frame[i]; pcm[2 * i + 1] = (byte)(frame[i] >> 8); }
        var opus = _opusTx.Encode(pcm, pcm.Length);
        _ = SendAsync(a, new MsgWriter(Msg.AudioOpus).U32(++_txSeq).Bytes(opus).Build());
    }
}
