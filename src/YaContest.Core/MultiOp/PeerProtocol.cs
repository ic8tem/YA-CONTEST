// YA-CONTEST — GPL-3.0-or-later
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.MultiOp;

/// <summary>Stato di una stazione della rete: banda, modo, frequenza, ruolo run/mult, trasmettitore, se sta trasmettendo.</summary>
public sealed class StationStatus
{
    public string Station { get; set; } = "";
    public string Operator { get; set; } = "";
    public string Band { get; set; } = "";
    public Mode Mode { get; set; }
    public double FreqKHz { get; set; }
    public TxRole Role { get; set; }
    /// <summary>Numero del trasmettitore (Qso.Radio) usato da questa stazione.</summary>
    public int Tx { get; set; } = 1;
    public bool Transmitting { get; set; }
    /// <summary>In RUN o in S&amp;P; null = versione vecchia, che non lo dice.</summary>
    public bool? Run { get; set; }
    /// <summary>Bande che la postazione può usare; null = versione vecchia, o non le ha scelte.</summary>
    public List<string>? Bands { get; set; }
    /// <summary>Stazione con cui è in QSO adesso (<see cref="QsoTrack"/>): il CQ automatico degli altri sulla stessa banda aspetta. Vuoto = nessuna.</summary>
    public string QsoCall { get; set; } = "";
    /// <summary>Stazione a cui sta mandando una serie di QTC non ancora salvata (<see cref="QtcTurn"/>); vuoto = nessuna, null = versione vecchia, che non lo dice.</summary>
    public string? QtcTo { get; set; }
    public string Version { get; set; } = "";
    public DateTime TimeUtc { get; set; }

    public StationStatus Clone() => (StationStatus)MemberwiseClone();
}

/// <summary>Messaggio di chat fra le istanze; <see cref="To"/> vuoto = a tutti.</summary>
public sealed record PeerChatMessage(DateTime TimeUtc, string From, string To, string Text, PassedCall? Pass = null)
{
    /// <summary>Riga dello storico: l'asterisco dice che è scritto solo a questa postazione; i propri dicono a chi sono andati.</summary>
    public string Line(string me) => TimeUtc.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture) + " "
        + (string.Equals(From, me, StringComparison.OrdinalIgnoreCase) ? $"a {(To.Length > 0 ? To : "tutti")}" : (To.Length > 0 ? "*" : "") + From) + ": " + Text;
}

/// <summary>Nominativo passato a un'altra postazione, con la frequenza a cui andare.</summary>
public sealed record PassedCall(string Call, double FreqKHz, Mode Mode)
{
    /// <summary>Testo del messaggio: è tutto quello che vede una versione vecchia.</summary>
    public override string ToString() => $"{Call} a {FreqKHz.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} kHz {Mode}";
}

/// <summary>
/// Protocollo fra istanze: una riga JSON per messaggio, terminata da '\n', su TCP.
/// Busta: { "t": tipo, "from": stazione mittente, "seq": progressivo per connessione, "ts": ms unix, "b": corpo JSON (stringa), "mac": HMAC }.
/// Con un segreto condiviso, "mac" = Base64(HMAC-SHA256(segreto, t \n from \n seq \n ts \n b)); i messaggi senza mac valido,
/// con seq non crescente o con ora fuori di ±10 minuti vengono scartati.
/// Tipi: hello, welcome, qso, sync, serialreq, serial, chat, status, peers, txreq, txres, txrel, txstate, ping, pong, error, qtc, qtcsync, qtcturn, calls, spots, ctry, ctrysync.
/// Con le chiavi dei PC (<see cref="PeerTrust"/>): chal e proof fra hello e welcome; join1, join2, join3, joinwait, joinok per chi non ha la parola.
/// Un tipo sconosciuto e i campi in più si ignorano: così una versione vecchia resta in rete con una nuova.
/// </summary>
public static class PeerProtocol
{
    public const int Version = 1;
    public const int DefaultPort = 12070;
    public const int MaxLineBytes = 64 * 1024 * 1024;
    /// <summary>Limite per chi non si è ancora fatto riconoscere.</summary>
    public const int MaxFirstLine = 64 * 1024;
    /// <summary>Porta proposta per chi si collega da internet: non è quella della rete locale, così sul router si apre solo questa.</summary>
    public const int DefaultInternetPort = 12073;
    public static readonly TimeSpan MaxClockSkew = TimeSpan.FromMinutes(10);

    public const string StopCq = "stopcq";
    /// <summary>Stazioni viste in casa; paesi corretti a mano, uno per volta o tutti (chi si collega li manda, la principale risponde coi suoi).</summary>
    public const string Spots = "spots", Countries = "ctry", CountrySync = "ctrysync";
    public const string Hello = "hello", Welcome = "welcome", QsoMsg = "qso", Sync = "sync", SerialReq = "serialreq", Serial = "serial",
        Chat = "chat", Status = "status", Peers = "peers", TxReq = "txreq", TxRes = "txres", TxRel = "txrel", TxState = "txstate",
        Ping = "ping", Pong = "pong", Error = "error", QtcMsg = "qtc", QtcSync = "qtcsync", QtcTurn = "qtcturn", Calls = "calls",
        Chal = "chal", Proof = "proof", Join1 = "join1", Join2 = "join2", Join3 = "join3", JoinWait = "joinwait", JoinOk = "joinok";

    /// <summary>Perché un messaggio è stato scartato.</summary>
    public enum Drop { None, Bad, Word, Replay, Clock }

    public sealed class Envelope
    {
        public string T { get; set; } = "";
        public string From { get; set; } = "";
        public long Seq { get; set; }
        public long Ts { get; set; }
        public string B { get; set; } = "{}";
        public string? Mac { get; set; }

        public T1? Body<T1>() where T1 : class
        {
            try { return JsonSerializer.Deserialize<T1>(B, PeerJson.Options); } catch (JsonException) { return null; }
        }
    }

    public sealed class HelloBody { public string Station { get; set; } = ""; public string Operator { get; set; } = ""; public string Version { get; set; } = ""; public string Contest { get; set; } = ""; public int Proto { get; set; } = PeerProtocol.Version;
        /// <summary>Cambia a ogni avvio del programma: distingue chi si ricollega da un altro PC con lo stesso nome. Null = versione vecchia.</summary>
        public string? Instance { get; set; }
        /// <summary>Sa scambiare i QTC (versioni vecchie: no).</summary>
        public bool Qtc { get; set; }
        /// <summary>Sa che i QTC li manda una postazione sola (versioni vecchie: no).</summary>
        public bool QtcTurn { get; set; }
        /// <summary>L'ultima postazione principale conosciuta (<see cref="PeerLog.Term"/>) e il suo nome.</summary>
        public long Term { get; set; }
        public string Master { get; set; } = "";
        /// <summary>Il log di chi si collega (null = versione vecchia: manda i QSO senza aspettare risposta).</summary>
        public LogSummary? Log { get; set; }
        /// <summary>Impronta delle regole del contest in uso (<see cref="YaContest.Core.Data.LogRules.Fingerprint"/>; null = versione vecchia, non si sa).</summary>
        public string? Defs { get; set; }
        /// <summary>Chiave pubblica di questo PC e numero a caso da firmare (null = versione vecchia).</summary>
        public byte[]? Key { get; set; } public byte[]? Nonce { get; set; }
        /// <summary>Sa fare il collegamento cifrato: se arriva in chiaro glielo si dice, e riprova.</summary>
        public bool Enc { get; set; }
        /// <summary>Chi si collega è in un'altra casa: il suo permesso di trasmettere scade da solo (<see cref="WelcomeBody.LeaseMs"/>).</summary>
        public bool Far { get; set; }
        /// <summary>Non conosce ancora la chiave della principale: anche se lei lo conosce, il codice va confrontato.</summary>
        public bool NewHere { get; set; }
        /// <summary>Sa scambiare le stazioni viste in casa e i paesi corretti (versioni vecchie: no).</summary>
        public bool Share { get; set; } }
    public sealed class WelcomeBody { public string Station { get; set; } = ""; public string Contest { get; set; } = ""; public string Rules { get; set; } = ""; public List<StationStatus> Peers { get; set; } = new(); public bool Qtc { get; set; }
        /// <summary>Le regole che applica il master: le secondarie ci calcolano «TX vietato» (null = versione vecchia).</summary>
        public InterlockRules? RuleSet { get; set; }
        /// <summary>Vedi <see cref="PeerLog.Term"/>; null = versione vecchia.</summary>
        public long? Term { get; set; }
        /// <summary>Il log della principale: la secondaria controlla che sia della stessa gara prima di scambiare QSO (null = versione vecchia).</summary>
        public LogSummary? Log { get; set; }
        /// <summary>Come in <see cref="HelloBody"/>: le regole del contest di chi risponde.</summary>
        public string? Defs { get; set; }
        /// <summary>La firma della principale (<see cref="PeerPairing.Proof"/>); null = versione vecchia.</summary>
        public byte[]? Sig { get; set; }
        /// <summary>Per quanti ms dall'ultimo segno di vita la principale tiene alla secondaria il permesso di trasmettere; 0 = rete locale, a linea caduta lo libera subito.</summary>
        public long LeaseMs { get; set; }
        /// <summary>Vedi <see cref="HelloBody.Share"/>.</summary>
        public bool Share { get; set; }
        /// <summary>Chi manda i QTC; null = versione vecchia.</summary>
        public QtcTurnBody? QtcTurn { get; set; } }
    /// <summary>I dati delle chiavi: ogni messaggio usa quelli che gli servono.</summary>
    public sealed class KeyBody { public byte[]? Commit { get; set; } public byte[]? Eph { get; set; } public byte[]? Nonce { get; set; } public byte[]? Key { get; set; } public byte[]? Sig { get; set; } public byte[]? Word { get; set; } }
    public sealed class QsoBody { public SharedQso Rec { get; set; } = new(); }
    public sealed class SyncBody { public List<SharedQso> Records { get; set; } = new(); public bool Final { get; set; } }
    public sealed class QtcBody { public List<SharedQtc> Records { get; set; } = new(); }
    /// <summary>La postazione che manda i QTC (vuoto = non ancora scelta); <see cref="One"/> falso = la regola è spenta. Una versione vecchia lo ignora.</summary>
    public sealed class QtcTurnBody { public bool One { get; set; } public string Station { get; set; } = ""; }
    /// <summary>Nominativi di operatori corretti (vecchio → nuovo), dove ognuno usa il suo. Va prima dei QSO cambiati. Una versione vecchia lo ignora.</summary>
    public sealed class CallsBody { public Dictionary<string, string> To { get; set; } = new(); }
    public sealed class SerialReqBody { public long Id { get; set; } public string Band { get; set; } = ""; }
    public sealed class SerialBody { public long Id { get; set; } public string Band { get; set; } = ""; public int Nr { get; set; } }
    public sealed class ChatBody { public string From { get; set; } = ""; public string To { get; set; } = ""; public string Text { get; set; } = ""; public DateTime TimeUtc { get; set; } public PassedCall? Pass { get; set; } }
    public sealed class PeersBody { public List<StationStatus> Peers { get; set; } = new(); }
    public sealed class TxReqBody { public long Id { get; set; } public string Band { get; set; } = ""; public int Tx { get; set; } = 1; public bool? IsNewMult { get; set; } public Mode? Mode { get; set; } public bool? Cq { get; set; } }
    public sealed class TxResBody { public long Id { get; set; } public bool Allowed { get; set; } public string Reason { get; set; } = ""; public string Warning { get; set; } = ""; public DateTime? RetryAtUtc { get; set; } public bool Wait { get; set; } public string By { get; set; } = ""; }
    /// <summary>Master → stazione che chiama CQ: smetti, <see cref="For"/> deve mandare un messaggio di QSO.</summary>
    public sealed class StopCqBody { public string For { get; set; } = ""; }
    public sealed class TxStateBody { public List<TxLease> Holders { get; set; } = new(); }
    public sealed class ErrorBody { public string Text { get; set; } = "";
        /// <summary>«word» = parola diversa, «clock» = orologio, «no» = ha detto di no l'operatore, «cipher» = ci vuole il collegamento cifrato; vuoto = il resto.</summary>
        public string Code { get; set; } = "";
        /// <summary>Si può chiedere di entrare (join1).</summary>
        public bool Join { get; set; }
        public string Station { get; set; } = ""; }
    public sealed class Empty { }
    /// <summary>Ping e pong con le ore per confrontare gli orologi: T1 partenza del ping, T2 suo arrivo, T3 partenza del pong. Un ping senza T1 viene da una versione vecchia.</summary>
    public sealed class ClockBody { public DateTime? T1 { get; set; } public DateTime? T2 { get; set; } public DateTime? T3 { get; set; } }

    static string MacOf(string secret, Envelope e)
    {
        var data = Encoding.UTF8.GetBytes($"{e.T}\n{e.From}\n{e.Seq}\n{e.Ts}\n{e.B}");
        return Convert.ToBase64String(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), data));
    }

    /// <summary>Codifica un messaggio come riga JSON (senza '\n').</summary>
    public static string Encode(string type, string from, long seq, object body, string secret, DateTime? nowUtc = null)
    {
        var e = new Envelope
        {
            T = type, From = from, Seq = seq, Ts = new DateTimeOffset(nowUtc ?? DateTime.UtcNow).ToUnixTimeMilliseconds(),
            B = JsonSerializer.Serialize(body, body.GetType(), PeerJson.Options),
        };
        if (!string.IsNullOrEmpty(secret)) e.Mac = MacOf(secret, e);
        return JsonSerializer.Serialize(e, PeerJson.Options);
    }

    /// <summary>Decodifica e verifica una riga. Null (con il motivo in <paramref name="error"/>) se non valida.</summary>
    public static Envelope? Decode(string line, string secret, long lastSeq, out string error, DateTime? nowUtc = null) => Decode(line, secret, lastSeq, out error, out _, out _, nowUtc);

    /// <param name="raw">Il messaggio com'è arrivato, anche se scartato: serve solo a dire all'operatore che cosa non va.</param>
    public static Envelope? Decode(string line, string secret, long lastSeq, out string error, out Drop why, out Envelope? raw, DateTime? nowUtc = null)
    {
        error = ""; why = Drop.Bad; raw = null;
        Envelope? e;
        try { e = JsonSerializer.Deserialize<Envelope>(line, PeerJson.Options); }
        catch (JsonException) { error = "JSON non valido"; return null; }
        if (e == null || e.T.Length == 0) { error = "messaggio vuoto"; return null; }
        raw = e;
        if (!string.IsNullOrEmpty(secret))
        {
            why = Drop.Word;
            if (string.IsNullOrEmpty(e.Mac)) { error = "messaggio senza firma"; return null; }
            var want = Convert.FromBase64String(MacOf(secret, e));
            byte[] got;
            try { got = Convert.FromBase64String(e.Mac); } catch (FormatException) { error = "firma non valida"; return null; }
            if (!CryptographicOperations.FixedTimeEquals(want, got)) { error = "firma non valida (segreto diverso?)"; return null; }
            why = Drop.Replay;
            if (e.Seq <= lastSeq) { error = "messaggio ripetuto"; return null; }
            why = Drop.Clock;
            if ((TimeOf(e) - (nowUtc ?? DateTime.UtcNow)).Duration() > MaxClockSkew) { error = "ora del messaggio fuori tolleranza (orologi sincronizzati?)"; return null; }
        }
        why = Drop.None;
        return e;
    }

    /// <summary>L'ora del PC che ha mandato il messaggio.</summary>
    public static DateTime TimeOf(Envelope e)
    {
        try { return DateTimeOffset.FromUnixTimeMilliseconds(e.Ts).UtcDateTime; } catch (ArgumentOutOfRangeException) { return DateTime.MinValue; }
    }
}

/// <summary>Una connessione TCP del protocollo: lettura a righe con limite di lunghezza, scrittura serializzata, firma.</summary>
internal sealed class PeerConnection : IDisposable
{
    readonly TcpClient _tcp;
    readonly Stream _s;
    readonly SemaphoreSlim _wl = new(1, 1);
    readonly string _self, _address;
    /// <summary>La parola con cui si firma e si controlla; vuota mentre un PC chiede di entrare.</summary>
    public string Secret { get; set; }
    readonly byte[] _buf = new byte[65536];
    int _bufLen, _bufPos;
    long _seqOut, _lastSeqIn;
    volatile bool _closed;

    public string Remote { get; set; } = "";
    long _lastRx = DateTime.UtcNow.Ticks;
    /// <summary>Ultimi byte arrivati: anche a metà messaggio. Un pezzo di log su una linea lenta ci mette parecchio, ma l'altro è vivo.</summary>
    public DateTime LastRxUtc => new(Interlocked.Read(ref _lastRx), DateTimeKind.Utc);
    public bool Synced { get; set; }
    /// <summary>Avvio del programma dall'altra parte (hello) e suo indirizzo.</summary>
    public string? Instance { get; set; }
    public string Address => _address;
    public bool IsOpen => !_closed;
    public string LastDropReason { get; private set; } = "";
    public PeerProtocol.Drop LastDrop { get; private set; }
    /// <summary>L'ultimo messaggio scartato, com'è arrivato.</summary>
    public PeerProtocol.Envelope? LastInvalid { get; private set; }
    /// <summary>È arrivato almeno un messaggio, buono o no.</summary>
    public bool Heard { get; private set; }
    public int Dropped { get; private set; }

    /// <summary>Lunghezza massima di un messaggio: poca finché l'altro non si è fatto riconoscere.</summary>
    public int MaxLine { get; set; } = PeerProtocol.MaxLineBytes;
    /// <summary>La chiave dell'altro PC, dimostrata aprendo il collegamento cifrato; null = in chiaro.</summary>
    public byte[]? Key => (_s as PeerCipherStream)?.PeerKey;
    public bool Encrypted => _s is PeerCipherStream;
    /// <summary>L'altro PC è in un'altra casa.</summary>
    public bool Far { get; set; }
    /// <summary>Andata e ritorno dell'ultimo ping, in ms; null = non ancora, o versione vecchia.</summary>
    public int? Ms { get; private set; }
    /// <summary>Perché il collegamento cifrato si è interrotto; vuoto = non è successo.</summary>
    public string Fault { get; private set; } = "";
    /// <summary>Millisecondi di un orologio che non torna mai indietro.</summary>
    public static long NowMs => (long)(System.Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / System.Diagnostics.Stopwatch.Frequency);

    /// <param name="stream">Il collegamento cifrato; null = in chiaro.</param>
    /// <param name="first">Un byte già letto.</param>
    public PeerConnection(TcpClient tcp, string self, string secret, PeerCipherStream? stream = null, byte? first = null)
    {
        _tcp = tcp; _tcp.NoDelay = true; _s = stream ?? (Stream)tcp.GetStream(); _self = self; Secret = secret ?? "";
        if (first is { } b) { _buf[0] = b; _bufLen = 1; }
        try { _address = (tcp.Client.RemoteEndPoint as System.Net.IPEndPoint)?.Address.ToString() ?? ""; } catch (Exception) { _address = ""; }
    }

    public async Task<bool> SendAsync(string type, object body)
    {
        if (_closed || PracticeLog.Silent) return false;
        await _wl.WaitAsync().ConfigureAwait(false);
        try
        {
            var line = PeerProtocol.Encode(type, _self, ++_seqOut, body, Secret) + "\n";
            var data = Encoding.UTF8.GetBytes(line);
            await _s.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
            return true;
        }
        catch (Exception) { Dispose(); return false; }
        finally { try { _wl.Release(); } catch (ObjectDisposedException) { } }
    }

    int _clockOut;
    /// <summary>Ping o pong, senza aspettare che parta: su una linea lenta sta in fila dietro un pezzo di log, e chi legge non deve fermarsi. Se ce n'è già uno in fila basta quello.</summary>
    public void SendClock(string type, PeerProtocol.ClockBody body)
    {
        int bit = type == PeerProtocol.Ping ? 1 : 2;
        if ((Interlocked.Or(ref _clockOut, bit) & bit) != 0) return;
        if (bit == 1 && body.T1 is { } t1) lock (_pings) { if (_pings.Count >= 20) _pings.Dequeue(); _pings.Enqueue((t1.Ticks, NowMs)); }
        _ = Go();
        async Task Go() { try { await SendAsync(type, body).ConfigureAwait(false); } finally { Interlocked.And(ref _clockOut, ~bit); } }
    }

    /// <summary>Sa scambiare stazioni viste in casa e paesi corretti.</summary>
    public bool Shares { get; set; }
    /// <summary>Quante stazioni si accettano da questa postazione: il doppio di quante ne manda chi si comporta bene.</summary>
    public SpotBudget SpotsIn { get; } = new(HomeSpotBox.PerMinute * 2, HomeSpotBox.PerMessage * 2);
    int _spotsOut;
    /// <summary>Stazioni viste in casa, senza aspettare che partano. Se le ultime sono ancora in fila (un pezzo di log, una linea lenta) quelle sentite dagli
    /// skimmer si saltano, tanto si ridicono; quelle segnate dall'operatore no.</summary>
    public void SendSpots(List<HomeSpot> spots)
    {
        if (Interlocked.CompareExchange(ref _spotsOut, 1, 0) == 0) { _ = Go(); return; }
        if (spots.Where(s => !s.Heard).ToList() is { Count: > 0 } marked) _ = SendAsync(PeerProtocol.Spots, new HomeSpotsBody { Spots = marked });
        async Task Go() { try { await SendAsync(PeerProtocol.Spots, new HomeSpotsBody { Spots = spots }).ConfigureAwait(false); } finally { Volatile.Write(ref _spotsOut, 0); } }
    }

    readonly Queue<(long T1, long At)> _pings = new();
    /// <summary>È tornato il ping partito a quell'ora: segna il ritardo della linea e dice quando era partito (<see cref="NowMs"/>); null = non è uno dei nostri.</summary>
    public long? PongOf(DateTime t1)
    {
        lock (_pings)
            while (_pings.Count > 0)
            {
                var p = _pings.Dequeue();
                if (p.T1 != t1.Ticks) continue;
                Ms = (int)Math.Max(0, NowMs - p.At);
                return p.At;
            }
        return null;
    }

    /// <summary>Prossimo messaggio valido; null a connessione chiusa. I messaggi non validi vengono saltati.</summary>
    public async Task<PeerProtocol.Envelope?> ReadAsync(CancellationToken ct, bool stopOnInvalid = false)
    {
        using var reg = ct.Register(Dispose);
        var acc = new MemoryStream();
        while (true)
        {
            if (_bufPos >= _bufLen)
            {
                int n;
                try { n = await _s.ReadAsync(_buf, 0, _buf.Length).ConfigureAwait(false); }
                catch (Exception) when (_closed || ct.IsCancellationRequested) { return null; }
                catch (IOException ex) { if (ex is PeerCipherException) { Fault = ex.Message; Dropped++; } return null; }
                if (n <= 0) return null;
                _bufLen = n; _bufPos = 0;
                Interlocked.Exchange(ref _lastRx, DateTime.UtcNow.Ticks);
            }
            int nl = Array.IndexOf(_buf, (byte)'\n', _bufPos, _bufLen - _bufPos);
            if (nl < 0) { acc.Write(_buf, _bufPos, _bufLen - _bufPos); _bufPos = _bufLen; }
            else { acc.Write(_buf, _bufPos, nl - _bufPos); _bufPos = nl + 1; }
            if (acc.Length > MaxLine) throw new InvalidDataException("riga troppo lunga");
            if (nl < 0) continue;

            var line = Encoding.UTF8.GetString(acc.GetBuffer(), 0, (int)acc.Length).Trim();
            acc.SetLength(0);
            if (line.Length == 0) continue;
            var e = PeerProtocol.Decode(line, Secret, _lastSeqIn, out var err, out var why, out var raw);
            Heard = true;
            if (e == null) { LastDropReason = err; LastDrop = why; LastInvalid = raw; Dropped++; if (stopOnInvalid) return null; continue; }
            _lastSeqIn = e.Seq;
            return e;
        }
    }

    /// <summary>Aspetta un messaggio di questo tipo, o un errore; null = connessione chiusa o tempo scaduto (e allora si chiude).</summary>
    public async Task<PeerProtocol.Envelope?> WaitForAsync(string type, TimeSpan timeout, CancellationToken ct, Action<PeerProtocol.Envelope>? others = null)
    {
        using var t = CancellationTokenSource.CreateLinkedTokenSource(ct);
        t.CancelAfter(timeout);
        while (await ReadAsync(t.Token).ConfigureAwait(false) is { } e)
        {
            if (e.T == type || e.T == PeerProtocol.Error) return e;
            others?.Invoke(e);
        }
        return null;
    }

    /// <summary>Dopo l'ultimo messaggio: non si manda altro e si aspetta che chiuda l'altro, al massimo un secondo. Chiudendo subito, coi suoi ping ancora
    /// da leggere, il sistema butterebbe via anche il messaggio appena partito: non saprebbe perché è stato rifiutato, e riproverebbe.</summary>
    public async Task FinishAsync()
    {
        try
        {
            _tcp.Client.Shutdown(SocketShutdown.Send);
            using var stop = new CancellationTokenSource(1000);
            var left = new byte[4096];
            while (await _tcp.GetStream().ReadAsync(left.AsMemory(), stop.Token).ConfigureAwait(false) > 0) { }
        }
        catch (Exception) { }   // già chiuso, o non ha chiuso in tempo
    }

    public void Dispose()
    {
        if (_closed) return;
        _closed = true;
        try { _tcp.Dispose(); if (_s is PeerCipherStream c) c.Dispose(); } catch { }
    }
}
