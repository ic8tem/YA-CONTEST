// YA-CONTEST — GPL-3.0-or-later
// La linea fra due postazioni: aprirla cifrata o in chiaro, la porta per chi viene da internet, e che cosa se ne vede.
// Da internet: solo cifrato, e solo PC di fiducia (uno nuovo entra nei minuti in cui l'operatore lo aspetta, col codice). Mai in chiaro.
// In rete locale: cifrato se lo sanno fare tutti e due; una versione vecchia entra in chiaro, se non si vuole solo il cifrato.
using System.Net;
using System.Net.Sockets;

namespace YaContest.Core.MultiOp;

/// <summary>Com'è la linea con un'altra postazione.</summary>
public sealed record PeerLine(bool Encrypted, bool Internet, int? Ms)
{
    public override string ToString() => (Encrypted ? "cifrato" : "NON cifrato") + (Internet ? ", internet" : "") + (Ms is { } m ? $", {m} ms" : "");
}

public sealed partial class PeerLink
{
    /// <summary>Un po' più di quanto aspetta una versione vecchia prima di chiudere a chi non si presenta.</summary>
    static readonly TimeSpan OpenTimeout = TimeSpan.FromSeconds(12);

    readonly PeerDoor _door = new();
    TcpListener? _farListener;
    bool _far;                    // secondaria: la principale è in un'altra casa. Una volta vero resta: nessun annuncio o cambio d'indirizzo riporta in chiaro
    volatile bool _oldMaster;     // la principale non sa fare il cifrato (solo rete locale)
    long _newUntil = long.MinValue;

    bool CanCipher => Options.Cipher && Options.Identity != null;

    /// <summary>Porta aperta per chi viene da internet; 0 = spenta. <see cref="InternetProblem"/> dice perché, se doveva essere accesa.</summary>
    public int InternetPort { get; private set; }
    public string InternetProblem { get; private set; } = "";
    /// <summary>Tentativi da internet respinti da quando la rete è accesa.</summary>
    public int Rejected => _door.Rejected;

    /// <summary>Principale: per questo tempo un PC mai visto può chiedere di entrare da internet. Zero = basta così.</summary>
    public void LetNewIn(TimeSpan time) => Interlocked.Exchange(ref _newUntil, time <= TimeSpan.Zero ? long.MinValue : PeerConnection.NowMs + (long)time.TotalMilliseconds);
    /// <summary>Quanto manca alla fine dell'attesa di un PC nuovo; null = non se ne aspettano.</summary>
    public TimeSpan? NewAllowedFor { get { var left = Interlocked.Read(ref _newUntil) - PeerConnection.NowMs; return Interlocked.Read(ref _newUntil) == long.MinValue || left <= 0 ? null : TimeSpan.FromMilliseconds(left); } }

    // ------------------------------------------------------------------ che cosa si vede
    /// <summary>La linea diretta con quella postazione; null = non è collegata direttamente a questa.</summary>
    public PeerLine? LineOf(string station)
    {
        var c = _inNet;
        if (IsMaster) lock (_lock) _clients.TryGetValue(station, out c);
        else if (!Same(station, _masterStation)) return null;
        return c is { IsOpen: true } ? new PeerLine(c.Encrypted, c.Far, c.Ms) : null;
    }

    /// <summary>Una riga sola per la finestra principale: la linea peggiore fra quelle di qui. Vuoto = nessun altro collegato.</summary>
    public string LineText
    {
        get
        {
            PeerConnection[] all;
            if (IsMaster) lock (_lock) all = _clients.Values.ToArray(); else all = _inNet is { IsOpen: true } c ? new[] { c } : Array.Empty<PeerConnection>();
            if (all.Length == 0) return "";
            int plain = all.Count(x => !x.Encrypted), ms = all.Max(x => x.Ms ?? -1);
            return (plain == 0 ? "Rete cifrata" : all.Length == 1 ? "Rete NON cifrata" : $"Rete: {plain} PC NON cifrati") + (ms >= 0 ? $", {ms} ms" : "");
        }
    }

    // ------------------------------------------------------------------ principale
    void StartInternet(CancellationToken ct)
    {
        InternetPort = 0; InternetProblem = "";
        if (!Options.InternetListen) return;
        if (!CanCipher || Options.Trust == null || Options.Secret.Length == 0) { InternetProblem = "servono la chiave di questo PC e la parola segreta della rete"; return; }
        if (Options.InternetPort != 0 && Options.InternetPort == Port) { InternetProblem = "la porta per internet dev'essere diversa da quella della rete locale"; return; }
        try
        {
            bool any = Options.BindAddress.Equals(IPAddress.Any), six = any && Socket.OSSupportsIPv6;
            var l = new TcpListener(six ? IPAddress.IPv6Any : Options.BindAddress, Options.InternetPort);
            if (six) l.Server.DualMode = true;   // IPv4 e IPv6 insieme
            try { l.Start(); }
            catch (SocketException) when (six) { l.Stop(); l = new TcpListener(IPAddress.Any, Options.InternetPort); l.Start(); }
            _farListener = l; InternetPort = ((IPEndPoint)l.LocalEndpoint).Port;
            _tasks.Add(Task.Run(() => AcceptLoopAsync(l, true, ct)));
        }
        catch (SocketException ex) { _farListener = null; InternetProblem = $"porta {Options.InternetPort} non disponibile: {ex.Message}"; }   // la rete locale parte lo stesso
    }

    /// <summary>Il primo byte dice se è cifrato. Null = chiuso, senza aver risposto niente.</summary>
    async Task<PeerConnection?> OpenForClientAsync(TcpClient tcp, bool far, CancellationToken ct)
    {
        using var t = CancellationTokenSource.CreateLinkedTokenSource(ct);
        t.CancelAfter(StepTimeout);
        try
        {
            var s = tcp.GetStream(); var b = new byte[1];
            if (await s.ReadAsync(b.AsMemory(), t.Token).ConfigureAwait(false) <= 0) return null;
            if (b[0] != PeerCipherStream.Preface[0]) return far ? null : new PeerConnection(tcp, Station, Options.Secret, null, b[0]) { MaxLine = PeerProtocol.MaxFirstLine };
            if (!CanCipher) return null;   // chi chiama riprova in chiaro, se può
            for (int i = 1; i < PeerCipherStream.Preface.Length; i++)
                if (await s.ReadAsync(b.AsMemory(), t.Token).ConfigureAwait(false) <= 0 || b[0] != PeerCipherStream.Preface[i]) return null;
            var c = await PeerCipherStream.AnswerAsync(s, Options.Identity!, key => !far || Options.Trust!.Knows(key) || NewAllowedFor != null, t.Token).ConfigureAwait(false);
            return new PeerConnection(tcp, Station, Options.Secret, c) { MaxLine = PeerProtocol.MaxFirstLine, Far = far };
        }
        catch (Exception ex) when (ex is IOException or OperationCanceledException or ObjectDisposedException or InvalidOperationException or System.Security.Cryptography.CryptographicException) { return null; }
    }

    const string CipherText = "la postazione principale accetta solo il collegamento cifrato: aggiorna YA-CONTEST su questo PC";

    /// <summary>In chiaro chi potrebbe cifrare, o chi non può dove si vuole solo il cifrato: null = va bene così.</summary>
    string? PlainRefused(PeerConnection conn, PeerProtocol.HelloBody hello) => !conn.Encrypted && (Options.CipherOnly || hello.Enc && CanCipher) ? CipherText : null;

    // ------------------------------------------------------------------ secondaria
    /// <summary>Apre la linea con la principale, cifrata se si può. Null = non la sa fare: si riprova subito in chiaro.</summary>
    async Task<PeerConnection?> OpenToMasterAsync(TcpClient tcp, CancellationToken ct)
    {
        bool far = _far || tcp.Client.RemoteEndPoint is IPEndPoint ep && !PeerPlace.IsLocal(ep.Address), must = far || Options.CipherOnly;
        if (must && !CanCipher) { _refused = "questo PC non ha la chiave per il collegamento cifrato, e in chiaro non ci si collega"; return null; }
        if (!CanCipher || !must && _oldMaster) return new PeerConnection(tcp, Station, Options.Secret);
        using var t = CancellationTokenSource.CreateLinkedTokenSource(ct);
        t.CancelAfter(OpenTimeout);
        try { return new PeerConnection(tcp, Station, Options.Secret, await PeerCipherStream.CallAsync(tcp.GetStream(), Options.Identity!, t.Token).ConfigureAwait(false)) { Far = far }; }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested) { throw new PeerCipherException("nessuna risposta"); }
        catch (PeerCipherException ex) when (ex.NoReply)
        {
            if (!must) { _oldMaster = true; return null; }
            _refused = far ? "la postazione principale ha chiuso senza rispondere: se questo PC è nuovo, là devono premere «Fai entrare un PC nuovo» nella finestra delle postazioni; controlla anche che la porta sia quella per internet"
                : "la postazione principale non sa fare il collegamento cifrato, e qui è spuntato «Solo cifrato»: aggiorna YA-CONTEST su quel PC";
            return null;
        }
    }

    /// <summary>Prima di dire chi siamo: a quell'indirizzo internet c'è la principale di sempre? Falso = ci si ferma.</summary>
    bool HostIsKnown(PeerConnection conn, out bool newHere)
    {
        newHere = false;
        if (!conn.Far || Options.Trust is not { } trust || trust.Knows(conn.Key)) return true;
        if (trust.AtHost(Options.MasterHost) is { } before) { StopForKey(before, $"all'indirizzo di {before} risponde un PC con una chiave diversa: se è stato reinstallato, o è un altro PC della stessa stazione, confermalo"); return false; }
        newHere = true; conn.MaxLine = PeerProtocol.MaxFirstLine;   // mai stati qui: niente parola finché l'operatore non ha confrontato il codice
        return true;
    }

    TaskCompletionSource<bool>? _codeAnswer;
    /// <summary>Secondaria: la principale è nuova e lontana, quindi anche qui si deve dire se il codice è lo stesso (<see cref="ConfirmCode"/>).</summary>
    public bool CodeToConfirm => _codeAnswer is { Task.IsCompleted: false } && JoinCode.Length > 0;
    /// <summary>L'operatore della secondaria ha confrontato a voce il codice con quello della principale.</summary>
    public void ConfirmCode(bool same)
    {
        _codeAnswer?.TrySetResult(same);
        if (!same) _conn?.Dispose();   // non si aspetta più la principale
        Raise(QuestionChanged, this);
    }
}
