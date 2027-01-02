// YA-CONTEST — GPL-3.0-or-later
// Collegamento locale con il modulo VHF (YA-CONTEST-VHF, secondo eseguibile per il secondo schermo).
// JSON a righe su TCP 127.0.0.1:12071, solo loopback. Il principale fa da server:
//   → {"t":"hello","myCall","myLoc","contest","session","bands":[..],"band","freqKHz","qsos":[{"call","loc","band"}]}  appena il modulo si collega
//   → {"t":"qso","call","loc","band"}   ogni QSO registrato (non i doppi)
//   → {"t":"qsos","qsos":[..]}           tutte le stazioni collegate, se il log è cambiato in altro modo (correzioni, cancellazioni,
//                                        QSO delle altre postazioni)
//   → {"t":"band","band","freqKHz"}      quando cambia la banda
//   → {"t":"dx","call"}                  nominativo nel campo (la stazione che sto cercando)
//   → {"t":"contest"} + nuovo hello      quando si apre un altro contest
//   → {"t":"rotaz","az"}                 azimut attuale del rotore (quando cambia di almeno 1°; anche "rotorAz" nell'hello)
//   → {"t":"rotaznone"}                 la posizione del rotore non è più nota (mai "rotaz" con az null: i moduli vecchi si scollegano)
//   → {"t":"rotorhand"}                 rotore comandato o fermato dal principale: il giro d'ascolto va in pausa
//   → {"t":"spot","call","loc","freqKHz","time"}  spot del cluster da 50 MHz in su (loc = locatore nel commento o "")
//   ← {"t":"call","call","loc"}          il modulo mette nominativo e locatore nel campo
//   ← {"t":"rotor","az"}                 il modulo chiede di girare il rotore
//   ← {"t":"rotorstop"}                 il modulo chiede di fermare tutti i rotori
//   ← {"t":"rotorfree","dir"}           giro libero: 1 orario, -1 antiorario, fino allo STOP
//   ← {"t":"rotorstep","deg"}           passo di pochi gradi da dov'è l'antenna (+ orario, - antiorario)
//   ← {"t":"moon","on"}                 accende o spegne l'inseguimento della Luna
//   → {"t":"moon","on","waiting"}       inseguimento acceso o spento; waiting = la Luna è ancora bassa
//   ← {"t":"aim","az","count"}           direzione consigliata dal modulo (az -1 = nessuna) e stazioni da collegare lì
//   ← {"t":"kstfreq","call","loc","freqKHz","text","time"}   frequenza annunciata nella chat ON4KST (per il panadapter);
//   ← {"t":"sked","call","loc","freqKHz","mode","rotate","longPath","id"}  clic su uno sked: QSY (frequenza vera), modo,
//                                        nominativo e locatore nel campo, rotore verso il locatore (se chiesto)
//   ← {"t":"alerts","items":[..]}        avvisi aperti: sked vicini, messaggi a me, chat caduta (vedi VhfAlerts.cs)
//   → {"t":"alert","id","action","minutes"}  risposta data nel principale: "go" (ci è andato), "wait", "close", "reply"
//   → {"t":"notice","text"}              perché un comando del modulo non è stato eseguito (si trasmette, QSO non registrato)
//                                        un principale più vecchio ignora i tipi che non conosce (e viceversa)
//   panadapter nel modulo (proprietà dell'SDR, stato della radio, etichette, QSY/split, skimmer): vedi VhfLinkPan.cs
//   rotore e CQ (settori vietati, CQ in corso, giro in pausa, larghezza del fascio): vedi VhfLinkRotor.cs
// Il modulo VHF capisce che il principale è avviato perché questa porta risponde. YA_VHF_PORT (solo prove) cambia
// la porta in entrambi, per due copie sulla stessa macchina.
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Channels;

namespace YaContest.Core.Net;

public sealed class VhfLinkQso
{
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("loc")] public string Loc { get; set; } = "";
    [JsonPropertyName("band")] public string Band { get; set; } = "";
}

public sealed class VhfLinkHello
{
    [JsonPropertyName("t")] public string T { get; set; } = "hello";
    [JsonPropertyName("myCall")] public string MyCall { get; set; } = "";
    [JsonPropertyName("myLoc")] public string MyLoc { get; set; } = "";
    [JsonPropertyName("contest")] public string Contest { get; set; } = "";
    /// <summary>Nome del file del log aperto (senza cartella né estensione): gli sked si salvano per sessione.</summary>
    [JsonPropertyName("session")] public string Session { get; set; } = "";
    /// <summary>È il log di stazione, non un contest: le regole di gara sulla chat non valgono.</summary>
    [JsonPropertyName("stationLog")] public bool StationLog { get; set; }
    [JsonPropertyName("bands")] public List<string> Bands { get; set; } = new();
    [JsonPropertyName("band")] public string Band { get; set; } = "";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("qsos")] public List<VhfLinkQso> Qsos { get; set; } = new();
    /// <summary>Azimut del rotore se ce n'è uno configurato (null = nessun rotore o posizione non nota).</summary>
    [JsonPropertyName("rotorAz")] public double? RotorAz { get; set; }
}

/// <summary>Stazione che nella chat ON4KST ha scritto una frequenza (es. "QRV 144.300"): va sul panadapter.</summary>
public sealed class VhfLinkKstSpot
{
    [JsonPropertyName("t")] public string T { get; set; } = "kstfreq";
    [JsonPropertyName("call")] public string Call { get; set; } = "";
    [JsonPropertyName("loc")] public string Loc { get; set; } = "";
    [JsonPropertyName("freqKHz")] public double FreqKHz { get; set; }
    [JsonPropertyName("text")] public string Text { get; set; } = "";
    /// <summary>Ora UTC del messaggio (ISO 8601).</summary>
    [JsonPropertyName("time")] public DateTime TimeUtc { get; set; }
    /// <summary>Scritto a me, o da chi ha uno sked con me: nessun filtro di distanza lo nasconde.</summary>
    [JsonPropertyName("keep")] public bool Keep { get; set; }
}

public sealed class VhfLinkServer : IDisposable
{
    public const int DefaultPort = 12071;
    /// <summary>Porta in uso: <see cref="DefaultPort"/>, oppure YA_VHF_PORT solo per le prove (due copie sulla stessa macchina).</summary>
    public static int Port => int.TryParse(Environment.GetEnvironmentVariable("YA_VHF_PORT"), out var p) && p is > 1024 and < 65536 ? p : Data.TrialProfile.On ? Data.TrialProfile.VhfPort : DefaultPort;
    readonly Func<VhfLinkHello> _hello;
    readonly int _port;
    TcpListener? _listener;
    /// <summary>Un modulo collegato. Le righe si mettono in fila e le manda un altro thread: un modulo fermo non deve fermare il log.</summary>
    sealed record Client(TcpClient C, Channel<string> Out);
    readonly List<Client> _clients = new();
    const int MaxWaiting = 5000;
    /// <summary>Se una riga non passa in tanto tempo il modulo è bloccato: si scollega, e quando si riprende si ricollega da solo.</summary>
    public TimeSpan WriteTimeout { get; set; } = TimeSpan.FromSeconds(10);
    readonly object _lock = new();
    CancellationTokenSource? _cts;

    /// <summary>Comando arrivato dal modulo VHF (t = "call" | "rotor"), sul thread di rete.</summary>
    public event Action<string, JsonElement>? Command;
    /// <summary>Un modulo si è scollegato (sul thread di rete): chi aveva l'SDR in prestito lo lascia.</summary>
    public event Action? ClientDropped;
    public int Clients { get { lock (_lock) return _clients.Count; } }

    public VhfLinkServer(Func<VhfLinkHello> hello, int port = 0) { _hello = hello; _port = port > 0 ? port : Port; }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Loopback, _port);
        _listener.Start();
        _ = AcceptLoop(_cts.Token);
    }

    async Task AcceptLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient c;
            try { c = await _listener!.AcceptTcpClientAsync(ct); } catch { return; }
            var m = new Client(c, Channel.CreateBounded<string>(MaxWaiting));
            try { m.Out.Writer.TryWrite(Line(_hello())); } catch { c.Dispose(); continue; }   // prima di entrare nell'elenco: l'hello è la prima riga
            lock (_lock) _clients.Add(m);
            _ = WriteLoop(m, ct);
            _ = ReadLoop(c, ct);
        }
    }

    async Task ReadLoop(TcpClient c, CancellationToken ct)
    {
        try
        {
            using var r = new StreamReader(c.GetStream(), Encoding.UTF8);
            while (!ct.IsCancellationRequested)
            {
                var line = await r.ReadLineAsync().WaitAsync(ct);
                if (line == null) break;
                if (line.Length == 0 || line.Length > 65536) continue;   // un elenco di avvisi pieno passa i 4096 caratteri
                try
                {
                    using var doc = JsonDocument.Parse(line);
                    if (doc.RootElement.TryGetProperty("t", out var t) && t.GetString() is { } kind) Command?.Invoke(kind, doc.RootElement.Clone());
                }
                catch (JsonException) { }
            }
        }
        catch { }
        Drop(c);
    }

    async Task WriteLoop(Client m, CancellationToken ct)
    {
        try
        {
            var s = m.C.GetStream();
            await foreach (var line in m.Out.Reader.ReadAllAsync(ct).ConfigureAwait(false))
            {
                using var limit = CancellationTokenSource.CreateLinkedTokenSource(ct); limit.CancelAfter(WriteTimeout);
                await s.WriteAsync(Encoding.UTF8.GetBytes(line), limit.Token).ConfigureAwait(false);
            }
        }
        catch { }
        Drop(m.C);
    }

    void Drop(TcpClient c)
    {
        int n;
        lock (_lock) { foreach (var x in _clients) if (x.C == c) x.Out.Writer.TryComplete(); n = _clients.RemoveAll(x => x.C == c); }
        try { c.Dispose(); } catch { }
        if (n > 0) ClientDropped?.Invoke();
    }

    static string Line(object msg) => JsonSerializer.Serialize(msg, msg.GetType()) + "\n";

    void Broadcast(object msg)
    {
        List<Client> l;
        lock (_lock) l = _clients.ToList();
        if (l.Count == 0) return;
        var line = Line(msg);
        foreach (var m in l) if (!m.Out.Writer.TryWrite(line)) Drop(m.C);   // migliaia di righe in attesa: non legge più
    }

    public void SendQso(string call, string loc, string band) => Broadcast(new { t = "qso", call, loc, band });
    public void SendBand(string band, double freqKHz) => Broadcast(new { t = "band", band, freqKHz });
    public void SendDx(string call) => Broadcast(new { t = "dx", call });
    /// <summary>Azimut attuale del rotore (per «chi è nel mio fascio»).</summary>
    /// <summary>Inseguimento della Luna acceso o spento, e se aspetta che la Luna salga.</summary>
    public void SendMoon(bool on, bool waiting) => Broadcast(new { t = "moon", on, waiting });
    public void SendRotorNone() => Broadcast(new { t = "rotaznone" });
    public void SendRotorHand() => Broadcast(new { t = "rotorhand" });
    public void SendRotor(double az) => Broadcast(new { t = "rotaz", az = Math.Round(az, 1) });
    /// <summary>Spot del cluster da 50 MHz in su, con il locatore se il commento lo dice.</summary>
    public void SendSpot(string call, string loc, double freqKHz, DateTime timeUtc) => Broadcast(new { t = "spot", call, loc, freqKHz, time = timeUtc });
    /// <summary>Messaggio qualsiasi a tutti i moduli collegati (panadapter: rig, panspots, sdrgrant, sdrrevoke).</summary>
    public void Send(object msg) => Broadcast(msg);
    /// <summary>Nuovo contest aperto: si rimanda l'hello completo.</summary>
    public void SendHello() => Broadcast(_hello());

    public void Dispose()
    {
        _cts?.Cancel();
        try { _listener?.Stop(); } catch { }
        lock (_lock) { foreach (var m in _clients) try { m.C.Dispose(); } catch { } _clients.Clear(); }
    }
}
