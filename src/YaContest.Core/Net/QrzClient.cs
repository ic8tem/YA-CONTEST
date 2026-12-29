// YA-CONTEST — GPL-3.0-or-later
// Client per il servizio QRZ.com "XML Logbook Data", scritto dalla specifica ufficiale
// "The QRZ XML Interface Specification" v1.34 (https://www.qrz.com/XML/current_spec.html).
using System.Globalization;
using System.Net.Http;
using System.Reflection;
using System.Xml.Linq;

namespace YaContest.Core.Net;

/// <summary>Tipo di errore QRZ.</summary>
public enum QrzErrorKind
{
    /// <summary>Utente o password errati (non si riprova finché le credenziali non cambiano).</summary>
    Auth,
    /// <summary>"Connection refused": QRZ rifiuta il servizio all'utente; secondo la specifica non si potrà accedere per almeno 24 ore.</summary>
    ConnectionRefused,
    /// <summary>Credenziali non impostate.</summary>
    NotConfigured,
    /// <summary>Rete assente, errore HTTP, risposta non XML.</summary>
    Network,
    /// <summary>Altro errore restituito dal server nel nodo &lt;Error&gt;.</summary>
    Server,
}

public sealed class QrzException : Exception
{
    public QrzErrorKind Kind { get; }
    public QrzException(QrzErrorKind kind, string message, Exception? inner = null) : base(message, inner) { Kind = kind; }
}

/// <summary>Contenuto del nodo &lt;Session&gt; di una risposta QRZ.</summary>
public sealed class QrzSession
{
    public string? Key { get; set; }
    /// <summary>Ricerche eseguite dall'utente nelle ultime 24 ore.</summary>
    public int? Count { get; set; }
    /// <summary>Scadenza dell'abbonamento, oppure "non-subscriber".</summary>
    public string SubExp { get; set; } = "";
    public string GmTime { get; set; } = "";
    /// <summary>Messaggio informativo da mostrare all'utente (es. "A subscription is required to obtain the complete data").</summary>
    public string Message { get; set; } = "";
    /// <summary>Errore da mostrare all'utente (es. "Not found: XX1XX", "Session Timeout", "Username/password incorrect").</summary>
    public string Error { get; set; } = "";
    public bool IsSubscriber => SubExp.Length > 0 && !SubExp.Contains("non-subscriber", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Record di un nominativo (nodo &lt;Callsign&gt;). I campi mancanti restano vuoti/null: non tutti sono sempre presenti.</summary>
public sealed class QrzCallsign
{
    public string Call { get; set; } = "";
    /// <summary>Nominativo cercato che ha restituito questo record (riferimento incrociato).</summary>
    public string Xref { get; set; } = "";
    public string Aliases { get; set; } = "";
    public int? Dxcc { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    /// <summary>Nome completo con soprannome nel formato di QRZ (v1.34), se presente.</summary>
    public string NameFmt { get; set; } = "";
    public string Nickname { get; set; } = "";
    public string Attn { get; set; } = "";
    public string Addr1 { get; set; } = "";
    /// <summary>Città.</summary>
    public string Addr2 { get; set; } = "";
    public string State { get; set; } = "";
    public string Zip { get; set; } = "";
    /// <summary>Paese dell'indirizzo postale QSL.</summary>
    public string Country { get; set; } = "";
    /// <summary>Paese DXCC del nominativo.</summary>
    public string Land { get; set; } = "";
    public int? CCode { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public string Grid { get; set; } = "";
    /// <summary>Origine di lat/lon: user, geocode, grid, zip, state, dxcc, none.</summary>
    public string GeoLoc { get; set; } = "";
    public string County { get; set; } = "";
    public string Fips { get; set; } = "";
    public string LicenseClass { get; set; } = "";
    public string PreviousCall { get; set; } = "";
    public string QslManager { get; set; } = "";
    public string Email { get; set; } = "";
    public string Url { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    /// <summary>Lunghezza approssimativa della biografia HTML; presente solo se la bio esiste.</summary>
    public string Bio { get; set; } = "";
    public string BioDate { get; set; } = "";
    public int? CqZone { get; set; }
    public int? ItuZone { get; set; }
    public string Iota { get; set; } = "";
    /// <summary>Accetta eQSL: true/false, null se sconosciuto.</summary>
    public bool? Eqsl { get; set; }
    /// <summary>Risponde con QSL cartacea: true/false, null se sconosciuto.</summary>
    public bool? PaperQsl { get; set; }
    /// <summary>Accetta LoTW: true/false, null se sconosciuto.</summary>
    public bool? Lotw { get; set; }
    public string TimeZone { get; set; } = "";
    public string GmtOffset { get; set; } = "";
    public string Born { get; set; } = "";
    public string User { get; set; } = "";
    public string ModDate { get; set; } = "";
    /// <summary>Tutti i campi ricevuti (nome → valore), compresi quelli che questa versione non conosce.</summary>
    public Dictionary<string, string> Fields { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Vero se l'account non ha l'abbonamento XML e QRZ ha restituito solo dati parziali.</summary>
    public bool IsLimited { get; set; }
    /// <summary>Messaggio di QRZ associato alla risposta (es. abbonamento richiesto).</summary>
    public string Message { get; set; } = "";

    /// <summary>Nome da mostrare: name_fmt se c'è, altrimenti nome + cognome.</summary>
    public string DisplayName => NameFmt.Length > 0 ? NameFmt : (FirstName + " " + LastName).Trim();
    /// <summary>Indirizzo della biografia HTML sulla pagina QRZ.</summary>
    public string BioUrl => Url.Length > 0 ? Url : (Call.Length > 0 ? "https://www.qrz.com/db/" + Uri.EscapeDataString(Call) : "");
}

/// <summary>Record DXCC di QRZ (nodo &lt;DXCC&gt;).</summary>
public sealed class QrzDxcc
{
    public int Dxcc { get; set; }
    public string Cc { get; set; } = "";
    public string Ccc { get; set; } = "";
    public string Name { get; set; } = "";
    public string Continent { get; set; } = "";
    public int? ItuZone { get; set; }
    public int? CqZone { get; set; }
    public string TimeZone { get; set; } = "";
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public string Notes { get; set; } = "";
}

/// <summary>Risposta XML decodificata.</summary>
public sealed class QrzResponse
{
    public QrzSession Session { get; set; } = new();
    public QrzCallsign? Callsign { get; set; }
    public List<QrzDxcc> Dxcc { get; } = new();
}

/// <summary>
/// Client QRZ.com XML: login con utente/password e chiave di sessione riutilizzata finché è valida (nuovo login automatico
/// quando una risposta non contiene &lt;Key&gt;), ricerca nominativi con cache in memoria e limite di frequenza.
/// Le richieste sono serializzate e distanziate di almeno <see cref="MinInterval"/>. Dopo un errore di password o un
/// "Connection refused" non si ritenta il login finché non si chiama <see cref="SetCredentials"/>.
/// </summary>
public sealed class QrzClient : IDisposable
{
    public const string DefaultBaseUrl = "https://xmldata.qrz.com/xml/current/";

    readonly HttpClient _http;
    readonly bool _ownsHttp;
    readonly SemaphoreSlim _gate = new(1, 1);
    readonly SemaphoreSlim _loginLock = new(1, 1);
    readonly object _cacheLock = new();
    readonly Dictionary<string, (QrzCallsign? Rec, DateTime Expires)> _cache = new(StringComparer.OrdinalIgnoreCase);
    DateTime _lastRequestUtc = DateTime.MinValue;
    string _user = "", _password = "";
    string? _key;
    string? _blockedReason;
    QrzErrorKind _blockedKind;

    public string BaseUrl { get; set; } = DefaultBaseUrl;
    /// <summary>Stringa "agent" inviata al login (la specifica chiede nome e versione del programma, breve).</summary>
    public string Agent { get; set; } = "YA-CONTEST " + ProgramVersion;
    /// <summary>Intervallo minimo tra due richieste HTTP (predefinito 0,5 s = al massimo 2 richieste al secondo).</summary>
    public TimeSpan MinInterval { get; set; } = TimeSpan.FromMilliseconds(500);
    /// <summary>Durata in cache di un nominativo trovato.</summary>
    public TimeSpan CacheDuration { get; set; } = TimeSpan.FromHours(12);
    /// <summary>Durata in cache di un "non trovato".</summary>
    public TimeSpan NotFoundCacheDuration { get; set; } = TimeSpan.FromMinutes(30);
    public int MaxCacheEntries { get; set; } = 5000;

    /// <summary>Ultima sessione ricevuta (contatore ricerche, scadenza abbonamento, messaggi).</summary>
    public QrzSession? LastSession { get; private set; }
    public bool IsLoggedIn => _key != null;
    /// <summary>Vero se l'ultimo login indica un abbonamento XML attivo; falso se "non-subscriber" o non ancora noto.</summary>
    public bool IsSubscriber => LastLoginSubExp.Length > 0 && !LastLoginSubExp.Contains("non-subscriber", StringComparison.OrdinalIgnoreCase);
    /// <summary>SubExp ricevuto all'ultimo login riuscito (data di scadenza o "non-subscriber").</summary>
    public string LastLoginSubExp { get; private set; } = "";
    /// <summary>Stato leggibile dall'interfaccia (in italiano).</summary>
    public string LastStatus { get; private set; } = "Non collegato";
    /// <summary>Numero di richieste HTTP effettivamente inviate (diagnostica/test).</summary>
    public int RequestCount { get; private set; }

    /// <summary>Messaggio per chi non ha l'abbonamento XML.</summary>
    public const string NoSubscriptionText =
        "Account QRZ senza abbonamento XML Logbook Data: QRZ restituisce solo dati parziali (di solito nome e paese, senza indirizzo, locatore, email).";

    public QrzClient(HttpMessageHandler? handler = null)
    {
        _ownsHttp = true;
        _http = handler == null ? new HttpClient() : new HttpClient(handler, disposeHandler: false);
        _http.Timeout = TimeSpan.FromSeconds(20);
    }

    public QrzClient(HttpClient http) { _http = http; _ownsHttp = false; }

    public static string ProgramVersion
    {
        get
        {
            var v = typeof(QrzClient).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                    ?? typeof(QrzClient).Assembly.GetName().Version?.ToString() ?? "0.1";
            int plus = v.IndexOf('+');
            return plus >= 0 ? v[..plus] : v;
        }
    }

    /// <summary>Imposta (o cambia) le credenziali: azzera la sessione e sblocca un eventuale errore di login precedente.</summary>
    public void SetCredentials(string username, string password)
    {
        _user = (username ?? "").Trim();
        _password = password ?? "";
        _key = null;
        _blockedReason = null;
        LastStatus = "Non collegato";
    }

    public void ClearCache() { lock (_cacheLock) _cache.Clear(); }

    /// <summary>Esegue il login (se serve) e restituisce la sessione. Solleva <see cref="QrzException"/> in caso di errore.</summary>
    public async Task<QrzSession> LoginAsync(CancellationToken ct = default)
    {
        await LoginCoreAsync(null, ct).ConfigureAwait(false);
        return LastSession!;
    }

    async Task LoginCoreAsync(string? staleKey, CancellationToken ct)
    {
        await _loginLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_key != null && _key != staleKey) return;   // un'altra richiesta ha già rifatto il login
            if (_blockedReason != null) throw new QrzException(_blockedKind, _blockedReason);
            if (_user.Length == 0 || _password.Length == 0)
                throw new QrzException(QrzErrorKind.NotConfigured, "Utente e password QRZ.com non impostati.");
            _key = null;
            var r = await SendAsync(new[] { ("username", _user), ("password", _password), ("agent", Agent) }, ct).ConfigureAwait(false);
            LastSession = r.Session;
            if (r.Session.Key is { Length: > 0 } k)
            {
                _key = k;
                LastLoginSubExp = r.Session.SubExp;
                LastStatus = r.Session.IsSubscriber
                    ? $"Collegato a QRZ.com (abbonamento fino a {r.Session.SubExp})"
                    : "Collegato a QRZ.com: " + NoSubscriptionText;
                return;
            }
            var err = r.Session.Error.Length > 0 ? r.Session.Error : r.Session.Message.Length > 0 ? r.Session.Message : "login non riuscito";
            if (err.Contains("refused", StringComparison.OrdinalIgnoreCase))
            {
                _blockedKind = QrzErrorKind.ConnectionRefused;
                _blockedReason = "QRZ.com ha rifiutato il servizio (Connection refused): nessun nuovo login possibile per almeno 24 ore.";
            }
            else
            {
                _blockedKind = QrzErrorKind.Auth;
                _blockedReason = "Login QRZ.com non riuscito: " + err;
            }
            LastStatus = _blockedReason;
            throw new QrzException(_blockedKind, _blockedReason);
        }
        finally { _loginLock.Release(); }
    }

    /// <summary>
    /// Cerca un nominativo. Restituisce null se QRZ risponde "Not found". Usa la cache; rifà il login una volta se la sessione è scaduta.
    /// Senza abbonamento il record ha <see cref="QrzCallsign.IsLimited"/> = true.
    /// </summary>
    public async Task<QrzCallsign?> LookupAsync(string callsign, CancellationToken ct = default)
    {
        var call = (callsign ?? "").Trim().ToUpperInvariant();
        if (call.Length == 0) return null;
        lock (_cacheLock)
        {
            if (_cache.TryGetValue(call, out var c))
            {
                if (c.Expires > DateTime.UtcNow) return c.Rec;
                _cache.Remove(call);
            }
        }
        var r = await QueryAsync(("callsign", call), ct).ConfigureAwait(false);
        QrzCallsign? rec = r.Callsign;
        if (rec != null)
        {
            rec.Message = r.Session.Message;
            var sub = r.Session.SubExp.Length > 0 ? r.Session.SubExp : LastLoginSubExp;
            rec.IsLimited = sub.Contains("non-subscriber", StringComparison.OrdinalIgnoreCase)
                            || r.Session.Message.Contains("subscription", StringComparison.OrdinalIgnoreCase);
        }
        else if (!IsNotFound(r.Session.Error) && r.Session.Error.Length > 0)
            throw new QrzException(QrzErrorKind.Server, "QRZ.com: " + r.Session.Error);
        lock (_cacheLock)
        {
            if (_cache.Count >= MaxCacheEntries)
            {
                var now = DateTime.UtcNow;
                foreach (var k in _cache.Where(kv => kv.Value.Expires <= now).Select(kv => kv.Key).ToList()) _cache.Remove(k);
                if (_cache.Count >= MaxCacheEntries)
                    foreach (var k in _cache.OrderBy(kv => kv.Value.Expires).Take(_cache.Count / 4 + 1).Select(kv => kv.Key).ToList()) _cache.Remove(k);
            }
            _cache[call] = (rec, DateTime.UtcNow + (rec != null ? CacheDuration : NotFoundCacheDuration));
        }
        return rec;
    }

    /// <summary>DXCC per numero d'entità (es. "291") o per nominativo (prefisso). Null se non trovato.</summary>
    public async Task<QrzDxcc?> LookupDxccAsync(string entityOrCall, CancellationToken ct = default)
    {
        var q = (entityOrCall ?? "").Trim();
        if (q.Length == 0 || q.Equals("all", StringComparison.OrdinalIgnoreCase)) return null;   // "all" va usato con parsimonia: non esposto
        var r = await QueryAsync(("dxcc", q), ct).ConfigureAwait(false);
        return r.Dxcc.FirstOrDefault();
    }

    /// <summary>Biografia del nominativo in HTML (la richiesta html= restituisce HTML, non XML). Null se assente.</summary>
    public async Task<string?> GetBioHtmlAsync(string callsign, CancellationToken ct = default)
    {
        var call = (callsign ?? "").Trim().ToUpperInvariant();
        if (call.Length == 0) return null;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            if (_key == null) await LoginCoreAsync(null, ct).ConfigureAwait(false);
            var key = _key!;
            var text = await SendRawAsync(new[] { ("s", key), ("html", call) }, ct).ConfigureAwait(false);
            if (!text.TrimStart().StartsWith("<?xml", StringComparison.Ordinal) && !text.Contains("<QRZDatabase", StringComparison.Ordinal))
                return text;
            var r = Parse(text);
            LastSession = r.Session;
            if (r.Session.Key == null && attempt == 0) { await LoginCoreAsync(key, ct).ConfigureAwait(false); continue; }
            return null;
        }
        return null;
    }

    static bool IsNotFound(string err) =>
        err.StartsWith("Not found", StringComparison.OrdinalIgnoreCase) || err.StartsWith("No DXCC", StringComparison.OrdinalIgnoreCase);

    async Task<QrzResponse> QueryAsync((string, string) arg, CancellationToken ct)
    {
        for (int attempt = 0; ; attempt++)
        {
            if (_key == null) await LoginCoreAsync(null, ct).ConfigureAwait(false);
            var key = _key!;
            var r = await SendAsync(new[] { ("s", key), arg }, ct).ConfigureAwait(false);
            LastSession = r.Session;
            if (r.Session.Key is { Length: > 0 } nk) { _key = nk; return r; }
            // nessuna <Key>: sessione scaduta o non valida → nuovo login, una sola volta
            if (attempt >= 1)
                throw new QrzException(QrzErrorKind.Server, "QRZ.com: sessione non valida" + (r.Session.Error.Length > 0 ? " (" + r.Session.Error + ")" : ""));
            await LoginCoreAsync(key, ct).ConfigureAwait(false);
        }
    }

    async Task<QrzResponse> SendAsync(IEnumerable<(string, string)> args, CancellationToken ct)
    {
        var text = await SendRawAsync(args, ct).ConfigureAwait(false);
        try { return Parse(text); }
        catch (Exception ex) when (ex is System.Xml.XmlException or InvalidDataException)
        {
            LastStatus = "QRZ.com: risposta non valida";
            throw new QrzException(QrzErrorKind.Network, "Risposta di QRZ.com non valida (non XML).", ex);
        }
    }

    /// <summary>POST (consentito dalla specifica) così la password non finisce nell'URL. Serializzato e limitato in frequenza.</summary>
    async Task<string> SendRawAsync(IEnumerable<(string Name, string Value)> args, CancellationToken ct)
    {
        await _gate.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            var wait = _lastRequestUtc + MinInterval - DateTime.UtcNow;
            if (wait > TimeSpan.Zero) await Task.Delay(wait, ct).ConfigureAwait(false);
            using var req = new HttpRequestMessage(HttpMethod.Post, BaseUrl)
            {
                Content = new FormUrlEncodedContent(args.Select(a => new KeyValuePair<string, string>(a.Name, a.Value))),
            };
            req.Headers.UserAgent.ParseAdd("YA-CONTEST/" + ProgramVersion);
            RequestCount++;
            try
            {
                using var resp = await _http.SendAsync(req, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                {
                    LastStatus = $"QRZ.com: errore HTTP {(int)resp.StatusCode}";
                    throw new QrzException(QrzErrorKind.Network, LastStatus);
                }
                return await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            }
            catch (HttpRequestException ex)
            {
                LastStatus = "QRZ.com non raggiungibile";
                throw new QrzException(QrzErrorKind.Network, "QRZ.com non raggiungibile: " + ex.Message, ex);
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                LastStatus = "QRZ.com: tempo scaduto";
                throw new QrzException(QrzErrorKind.Network, "QRZ.com: tempo di risposta scaduto.", ex);
            }
            finally { _lastRequestUtc = DateTime.UtcNow; }
        }
        finally { _gate.Release(); }
    }

    // ---------- decodifica XML ----------

    /// <summary>Decodifica una risposta XML di QRZ. Ignora nodi sconosciuti e ordine dei nodi, come chiede la specifica.</summary>
    public static QrzResponse Parse(string xml)
    {
        var doc = XDocument.Parse(xml);
        var root = doc.Root;
        if (root == null || !root.Name.LocalName.Equals("QRZDatabase", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("radice QRZDatabase mancante");
        var res = new QrzResponse();
        foreach (var node in root.Elements())
        {
            var f = Fields(node);
            switch (node.Name.LocalName.ToLowerInvariant())
            {
                case "session":
                    res.Session = new QrzSession
                    {
                        Key = f.TryGetValue("Key", out var k) && k.Length > 0 ? k : null,
                        Count = Int(f, "Count"),
                        SubExp = S(f, "SubExp"),
                        GmTime = S(f, "GMTime"),
                        Message = S(f, "Message"),
                        Error = S(f, "Error"),
                    };
                    break;
                case "callsign":
                    var c = new QrzCallsign
                    {
                        Call = S(f, "call"), Xref = S(f, "xref"), Aliases = S(f, "aliases"), Dxcc = Int(f, "dxcc"),
                        FirstName = S(f, "fname"), LastName = S(f, "name"), NameFmt = S(f, "name_fmt"), Nickname = S(f, "nickname"),
                        Attn = S(f, "attn"), Addr1 = S(f, "addr1"), Addr2 = S(f, "addr2"), State = S(f, "state"), Zip = S(f, "zip"),
                        Country = S(f, "country"), Land = S(f, "land"), CCode = Int(f, "ccode"), Lat = Dbl(f, "lat"), Lon = Dbl(f, "lon"),
                        Grid = S(f, "grid"), GeoLoc = S(f, "geoloc"), County = S(f, "county"), Fips = S(f, "fips"),
                        LicenseClass = S(f, "class"), PreviousCall = S(f, "p_call"), QslManager = S(f, "qslmgr"), Email = S(f, "email"),
                        Url = S(f, "url"), ImageUrl = S(f, "image"), Bio = S(f, "bio"), BioDate = S(f, "biodate"),
                        CqZone = Int(f, "cqzone"), ItuZone = Int(f, "ituzone"), Iota = S(f, "iota"),
                        Eqsl = Flag(f, "eqsl"), PaperQsl = Flag(f, "mqsl"), Lotw = Flag(f, "lotw"),
                        TimeZone = S(f, "TimeZone"), GmtOffset = S(f, "GMTOffset"), Born = S(f, "born"), User = S(f, "user"), ModDate = S(f, "moddate"),
                    };
                    foreach (var kv in f) c.Fields[kv.Key] = kv.Value;
                    res.Callsign = c;
                    break;
                case "dxcc":
                    res.Dxcc.Add(new QrzDxcc
                    {
                        Dxcc = Int(f, "dxcc") ?? 0, Cc = S(f, "cc"), Ccc = S(f, "ccc"), Name = S(f, "name"), Continent = S(f, "continent"),
                        ItuZone = Int(f, "ituzone"), CqZone = Int(f, "cqzone"), TimeZone = S(f, "timezone"),
                        Lat = Dbl(f, "lat"), Lon = Dbl(f, "lon"), Notes = S(f, "notes"),
                    });
                    break;
            }
        }
        return res;
    }

    static Dictionary<string, string> Fields(XElement e)
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in e.Elements()) d[c.Name.LocalName] = c.Value.Trim();
        return d;
    }

    static string S(Dictionary<string, string> f, string k) => f.TryGetValue(k, out var v) ? v : "";

    static int? Int(Dictionary<string, string> f, string k) =>
        f.TryGetValue(k, out var v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) ? i : null;

    static double? Dbl(Dictionary<string, string> f, string k) =>
        f.TryGetValue(k, out var v) && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null;

    /// <summary>eqsl/mqsl/lotw: la specifica dice 0/1 o vuoto se sconosciuto; l'esempio usa Y/N. Si accettano entrambi.</summary>
    static bool? Flag(Dictionary<string, string> f, string k)
    {
        if (!f.TryGetValue(k, out var v) || v.Length == 0) return null;
        return v.ToUpperInvariant() switch { "1" or "Y" or "YES" => true, "0" or "N" or "NO" => false, _ => null };
    }

    public void Dispose()
    {
        if (_ownsHttp) _http.Dispose();
        _gate.Dispose(); _loginLock.Dispose();
    }
}
