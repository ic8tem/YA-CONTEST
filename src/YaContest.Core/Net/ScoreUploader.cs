// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using YaContest.Core.Export;

namespace YaContest.Core.Net;

/// <summary>Come inviare l'XML: corpo XML grezzo (text/xml, come not1mm e la specifica COSB) o campo di form "xml=" (come TR4W).</summary>
public enum ScorePostFormat { RawXml, FormXml }

/// <summary>Servizio di destinazione: decide come leggere le risposte e quali nomi di contest usare.</summary>
public enum ScoreService { Custom, Cosb, ContestRun }

/// <summary>Un server di punteggio live.</summary>
public sealed class ScoreServer
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public ScorePostFormat Format { get; set; } = ScorePostFormat.RawXml;
    public ScoreService Service { get; set; } = ScoreService.Custom;
    /// <summary>Autenticazione HTTP Basic: nominativo (o utente) e password del profilo sul server. Vuoti = invio senza autenticazione.</summary>
    public string User { get; set; } = "";
    public string Password { get; set; } = "";

    /// <summary>contestonlinescore.com: POST https://contestonlinescore.com/post/ con autenticazione Basic (nominativo + password del profilo).</summary>
    public static ScoreServer Cosb(string user, string password) => new()
    {
        Name = "contestonlinescore.com", Url = "https://contestonlinescore.com/post/", Service = ScoreService.Cosb, User = user, Password = password,
    };

    /// <summary>contest.run: POST all'indirizzo documentato http://contest.run ; autenticazione facoltativa (senza = invio anonimo).</summary>
    public static ScoreServer ContestRun(string user, string password) => new()
    {
        Name = "contest.run", Url = "http://contest.run/", Service = ScoreService.ContestRun, User = user, Password = password,
    };

    /// <summary>Identificativo del contest per questo server: dove i nomi differiscono da quelli Cabrillo delle nostre definizioni.</summary>
    public string ContestIdFor(string cabrillo, string categoryBand = "")
    {
        var c = (cabrillo ?? "").ToUpperInvariant();
        var band = (categoryBand ?? "").ToUpperInvariant();
        switch (Service)
        {
            case ScoreService.Cosb:   // https://contestonlinescore.com/settings/
                return c switch
                {
                    "ARI-SEZ" => "ARI-SEZIONI",
                    "IARU-R1-VHF" or "IARU-R1-70" => "VHF-REG-1",
                    "IARU-FD-R1-DARC-CW" or "IARU-FD-R1-DARC-SSB" => "FIELDDAY-REGION-1",
                    _ => cabrillo ?? "",
                };
            case ScoreService.ContestRun:   // https://contest.run/#/help/develop
                return c switch
                {
                    "ARI-SEZ" => "ARI-SEZIONI",
                    "IARU-R1-70" => "REG1-70",
                    "IARU-R1-VHF" => band switch { "6M" => "REG1-50", "4M" => "REG1-70", "2M" => "REG1-145", _ => "REG1-432-UP" },
                    "IARU-FD-R1-DARC-CW" => "REG1-FD-CW",
                    "IARU-FD-R1-DARC-SSB" => "REG1-FD-SSB",
                    _ => cabrillo ?? "",
                };
            default: return cabrillo ?? "";
        }
    }
}

/// <summary>Esito di un invio, già tradotto in un messaggio per l'operatore.</summary>
public readonly record struct ScorePostResult(bool Ok, bool Retry, string Message);

/// <summary>
/// Scelte dell'utente per il punteggio online (Impostazioni › Rete › Punteggio online). Di serie NON si invia nulla:
/// l'invio si accende per un contest (casella nei dati del contest) oppure per tutti i contest.
/// </summary>
public sealed class OnlineScoreSettings
{
    /// <summary>Invia in tutti i contest (scelta globale). Spento di serie.</summary>
    public bool AllContests { get; set; }
    /// <summary>Contest (id della definizione) per cui l'utente ha acceso l'invio. Vuoto di serie: i contest nuovi non inviano.</summary>
    public List<string> Contests { get; set; } = new();
    public int Minutes { get; set; } = 5;
    public bool Cosb { get; set; } = true;
    public string CosbUser { get; set; } = "";
    public string CosbPassword { get; set; } = "";
    public bool ContestRun { get; set; }
    public string ContestRunUser { get; set; } = "";
    public string ContestRunPassword { get; set; } = "";
    /// <summary>ContestScope non ha un indirizzo d'invio: mostra i punteggi ricevuti da contestonlinescore.com. Spuntarlo accende COSB.</summary>
    public bool ContestScope { get; set; }
    /// <summary>Altri server che accettano lo stesso XML (uno per voce, es. https://hamscore.com/postxml/).</summary>
    public List<string> CustomUrls { get; set; } = new();
    public string CustomUser { get; set; } = "";
    public string CustomPassword { get; set; } = "";

    public bool IsEnabledFor(string? contestId) =>
        AllContests || (!string.IsNullOrEmpty(contestId) && Contests.Contains(contestId, StringComparer.OrdinalIgnoreCase));

    public bool AnyEnabled => AllContests || Contests.Count > 0;

    public void SetEnabledFor(string contestId, bool on)
    {
        Contests.RemoveAll(c => string.Equals(c, contestId, StringComparison.OrdinalIgnoreCase));
        if (on) Contests.Add(contestId);
    }

    public List<ScoreServer> BuildServers()
    {
        var l = new List<ScoreServer>();
        if (Cosb || ContestScope) l.Add(ScoreServer.Cosb(CosbUser.Trim(), CosbPassword));
        if (ContestRun) l.Add(ScoreServer.ContestRun(ContestRunUser.Trim(), ContestRunPassword));
        foreach (var u in CustomUrls.Select(x => x.Trim()).Where(x => x.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Uri.TryCreate(u, UriKind.Absolute, out var uri)) continue;
            if (l.Any(s => string.Equals(s.Url, u, StringComparison.OrdinalIgnoreCase))) continue;
            l.Add(new ScoreServer { Name = uri.Host, Url = u, User = CustomUser.Trim(), Password = CustomPassword });
        }
        return l;
    }

    /// <summary>
    /// Conversione una tantum dalle vecchie impostazioni (ScoreUpload + elenco ScoreServers). Il vecchio interruttore è
    /// sempre stato spento di serie: se è acceso l'ha acceso l'utente, quindi la scelta resta (vale per tutti i contest).
    /// Restituisce un avviso per l'operatore, o null.
    /// </summary>
    public static (OnlineScoreSettings Settings, string? Notice) FromLegacy(bool legacyUpload, int legacyMinutes, IEnumerable<string>? legacyServers)
    {
        var s = new OnlineScoreSettings { AllContests = legacyUpload, Minutes = Math.Clamp(legacyMinutes <= 0 ? 5 : legacyMinutes, 2, 60) };
        var servers = (legacyServers ?? Array.Empty<string>()).Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        if (servers.Count > 0)
        {
            s.Cosb = servers.Any(u => u.Contains("contestonlinescore.com", StringComparison.OrdinalIgnoreCase));
            s.ContestRun = servers.Any(u => u.Contains("contest.run", StringComparison.OrdinalIgnoreCase));
            s.CustomUrls = servers.Where(u => !u.Contains("contestonlinescore.com", StringComparison.OrdinalIgnoreCase)
                                           && !u.Contains("contest.run", StringComparison.OrdinalIgnoreCase)).ToList();
        }
        string? notice = legacyUpload
            ? "Punteggio online: l'invio che avevi acceso resta acceso in tutti i contest. contestonlinescore.com ora vuole nominativo e password del tuo profilo: inseriscili in Impostazioni › Rete › Punteggio online."
            : null;
        return (s, notice);
    }
}

/// <summary>
/// Invio periodico del punteggio live (&lt;dynamicresults&gt;) ai server scelti. Non solleva mai eccezioni verso il chiamante:
/// gli esiti finiscono in <see cref="LastStatus"/>. Ogni server ha il suo intervallo (minimo 2 minuti) e, se l'invio
/// fallisce per la rete o un errore temporaneo del server, ritenta con attese crescenti (1, 2, 4… minuti, mai oltre
/// l'intervallo). Conta solo l'ultimo punteggio: i valori intermedi non inviati si scartano.
/// </summary>
public sealed class ScoreUploader : IDisposable
{
    public static readonly TimeSpan MinInterval = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan MaxInterval = TimeSpan.FromMinutes(60);
    public static readonly TimeSpan FirstRetry = TimeSpan.FromMinutes(1);

    sealed class State { public DateTime NextUtc; public int Failures; public string Status = ""; }

    readonly HttpClient _http;
    readonly bool _ownsHttp;
    readonly Dictionary<ScoreServer, State> _state = new();
    readonly object _lock = new();
    CancellationTokenSource? _cts;
    Task? _loop;
    TimeSpan _interval = TimeSpan.FromMinutes(5);

    public List<ScoreServer> Servers { get; } = new();
    /// <summary>Stato dell'ultimo giro di invii, leggibile dall'interfaccia (in italiano).</summary>
    public string LastStatus { get; private set; } = "Mai inviato";
    public DateTime? LastSuccessUtc { get; private set; }
    /// <summary>Server con l'ultimo invio non riuscito (in attesa di ritentare).</summary>
    public int PendingCount { get { lock (_lock) return _state.Count(kv => kv.Value.Failures > 0); } }
    /// <summary>Nuovo stato (già in italiano); <c>true</c> = c'è un errore.</summary>
    public event Action<string, bool>? StatusChanged;
    /// <summary>Versione del programma per lo User-Agent.</summary>
    public string ProgramVersion { get; set; } = "0.1";
    /// <summary>Orologio (sostituibile nei test).</summary>
    public Func<DateTime> UtcNow { get; set; } = () => DateTime.UtcNow;

    /// <summary>Intervallo di invio, limitato tra 2 e 60 minuti.</summary>
    public TimeSpan Interval
    {
        get => _interval;
        set => _interval = value < MinInterval ? MinInterval : value > MaxInterval ? MaxInterval : value;
    }

    public ScoreUploader(HttpClient? http = null)
    {
        _ownsHttp = http == null;
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>
    /// Richiesta HTTP per un server (senza inviarla): POST, corpo XML text/xml in UTF-8 (o form "xml="),
    /// autenticazione Basic se ci sono utente e password, User-Agent del programma.
    /// </summary>
    public static HttpRequestMessage BuildRequest(ScoreServer s, string xml, string programVersion = "0.1")
    {
        var req = new HttpRequestMessage(HttpMethod.Post, s.Url)
        {
            Content = s.Format == ScorePostFormat.FormXml
                ? new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("xml", xml) })
                : new StringContent(xml, new UTF8Encoding(false), "text/xml"),
        };
        req.Headers.UserAgent.Add(new ProductInfoHeaderValue("YA-CONTEST", string.IsNullOrWhiteSpace(programVersion) ? "0.1" : programVersion));
        if (!string.IsNullOrWhiteSpace(s.User))
        {
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes((s.Service == ScoreService.Cosb ? s.User.Trim().ToUpperInvariant() : s.User.Trim()) + ":" + s.Password));
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
        }
        return req;
    }

    /// <summary>Legge la risposta del server e la traduce in un messaggio (in italiano) e nella decisione di ritentare presto.</summary>
    public static ScorePostResult Interpret(ScoreServer s, HttpStatusCode status, string body)
    {
        int code = (int)status;
        body = (body ?? "").Trim();
        bool transient = code == 408 || code == 429 || code >= 500;
        if (s.Service == ScoreService.Cosb)
        {
            // contestonlinescore risponde con JSON nel corpo: {"status":200,"status_message":"OK-Full"}
            int? js = null; string jm = "";
            try
            {
                var start = body.IndexOf('{');
                if (start >= 0)
                {
                    using var doc = JsonDocument.Parse(body[start..]);
                    if (doc.RootElement.TryGetProperty("status", out var st))
                        js = st.ValueKind == JsonValueKind.Number ? st.GetInt32() : int.TryParse(st.GetString(), out var n) ? n : null;
                    if (doc.RootElement.TryGetProperty("status_message", out var m)) jm = m.GetString() ?? "";
                }
            }
            catch (JsonException) { }
            if (code is 401 or 403) return new(false, false, "nominativo o password non accettati (controlla il profilo su contestonlinescore.com)");
            if (code >= 200 && code < 300 && (js == null || js == 200)) return new(true, false, "OK");
            if (transient) return new(false, true, $"server momentaneamente non disponibile (HTTP {code})");
            return (js ?? code) switch
            {
                404 => new(false, false, "contest chiuso o non riconosciuto dal server" + (jm.Length > 0 ? $" ({jm})" : "")),
                405 => new(false, false, "nominativo mancante"),
                401 or 403 => new(false, false, "nominativo o password non accettati (controlla il profilo su contestonlinescore.com)"),
                var n => new(false, false, $"rifiutato ({n}{(jm.Length > 0 ? ": " + jm : "")})"),
            };
        }
        if (s.Service == ScoreService.ContestRun)
        {
            if (code >= 200 && code < 300) return new(true, false, "OK");
            return code switch
            {
                401 => new(false, false, "password non accettata"),
                403 => new(false, false, "serve l'autenticazione: inserisci utente e password di contest.run, o lasciali vuoti per l'invio anonimo"),
                404 => new(false, false, "contest non supportato da contest.run"),
                400 => new(false, false, "dati rifiutati" + (body.Length > 0 && body.Length < 200 ? $": {body}" : " (nominativo, contest o categoria)")),
                405 => new(false, false, "metodo non ammesso (indirizzo sbagliato?)"),
                _ when transient => new(false, true, $"server momentaneamente non disponibile (HTTP {code})"),
                _ => new(false, false, $"errore HTTP {code}"),
            };
        }
        if (code >= 200 && code < 300) return new(true, false, "OK");
        if (code is 401 or 403) return new(false, false, $"utente o password non accettati (HTTP {code})");
        return new(false, transient, $"errore HTTP {code}");
    }

    /// <summary>
    /// Avvia l'invio periodico; <paramref name="xmlProvider"/> restituisce l'XML aggiornato per un server (con il nome
    /// del contest di quel server) o null se non c'è nulla da inviare (es. invio spento per il contest aperto).
    /// </summary>
    public void Start(Func<ScoreServer, string?> xmlProvider)
    {
        Stop();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;
        _loop = Task.Run(async () =>
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    await RunDueAsync(xmlProvider, ct).ConfigureAwait(false);
                    await Task.Delay(TimeSpan.FromSeconds(10), ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { SetStatus("Errore: " + ex.Message, true); }
            }
        });
    }

    public void Start(Func<string?> xmlProvider) => Start(_ => xmlProvider());

    public void Stop()
    {
        try { _cts?.Cancel(); _loop?.Wait(TimeSpan.FromSeconds(2)); } catch { /* ignora */ }
        _cts?.Dispose(); _cts = null; _loop = null;
    }

    /// <summary>Invia ai server il cui turno è arrivato (intervallo o ritentativo). Usato dal ciclo periodico e dai test.</summary>
    public async Task RunDueAsync(Func<ScoreServer, string?> xmlProvider, CancellationToken ct = default)
    {
        var now = UtcNow();
        var due = new List<(ScoreServer S, string Xml)>();
        foreach (var s in ActiveServers())
        {
            State st;
            lock (_lock) { if (!_state.TryGetValue(s, out st!)) _state[s] = st = new State(); }
            if (now < st.NextUtc) continue;
            string? xml = null;
            try { xml = xmlProvider(s); } catch (Exception ex) { SetStatus("Errore nel calcolo del punteggio: " + ex.Message, true); }
            if (xml != null) due.Add((s, xml));
        }
        foreach (var (s, xml) in due) await PostOneAsync(s, xml, ct).ConfigureAwait(false);
        if (due.Count > 0) PublishStatus();
    }

    List<ScoreServer> ActiveServers() => Servers.Where(s => s.Enabled && Uri.TryCreate(s.Url, UriKind.Absolute, out _)).ToList();

    /// <summary>Invia subito l'XML a tutti i server attivi (pulsante «Invia ora»). Vero se almeno un server l'ha accettato. Non solleva eccezioni.</summary>
    public async Task<bool> UploadAsync(string xml, CancellationToken ct = default) => await UploadAsync(_ => xml, ct).ConfigureAwait(false);

    public async Task<bool> UploadAsync(Func<ScoreServer, string?> xmlProvider, CancellationToken ct = default)
    {
        var active = ActiveServers();
        if (active.Count == 0) { SetStatus("Nessun server di punteggio scelto", true); return false; }
        bool any = false;
        foreach (var s in active)
        {
            lock (_lock) { if (!_state.ContainsKey(s)) _state[s] = new State(); }
            string? xml = null;
            try { xml = xmlProvider(s); } catch (Exception ex) { SetStatus("Errore nel calcolo del punteggio: " + ex.Message, true); }
            if (xml != null && await PostOneAsync(s, xml, ct).ConfigureAwait(false)) any = true;
        }
        PublishStatus();
        return any;
    }

    async Task<bool> PostOneAsync(ScoreServer s, string xml, CancellationToken ct)
    {
        State st; lock (_lock) st = _state[s];
        ScorePostResult r;
        try
        {
            using var req = BuildRequest(s, xml, ProgramVersion);
            using var resp = await _http.SendAsync(req, ct).ConfigureAwait(false);
            string body = "";
            try { body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false); } catch { /* corpo illeggibile: conta il codice */ }
            r = Interpret(s, resp.StatusCode, body);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { r = new(false, false, "annullato"); }
        catch (OperationCanceledException) { r = new(false, true, "nessuna risposta (tempo scaduto)"); }
        catch (Exception ex) { r = new(false, true, $"non raggiungibile ({ex.GetType().Name})"); }
        var now = UtcNow();
        lock (_lock)
        {
            if (r.Ok) { st.Failures = 0; st.NextUtc = now + Interval; LastSuccessUtc = now; }
            else if (r.Retry)
            {
                st.Failures++;
                var wait = TimeSpan.FromTicks(FirstRetry.Ticks * (1L << Math.Min(st.Failures - 1, 6)));
                st.NextUtc = now + (wait > Interval ? Interval : wait);
            }
            else { st.Failures++; st.NextUtc = now + Interval; }   // errore che non si risolve da solo: niente raffiche
            st.Status = $"{s.Name}: {r.Message}" + (r.Ok ? "" : $" — prossimo tentativo alle {st.NextUtc:HH:mm}Z");
        }
        return r.Ok;
    }

    /// <summary>Quando parte il prossimo invio verso un server (per i test e l'interfaccia).</summary>
    public DateTime? NextAttemptUtc(ScoreServer s) { lock (_lock) return _state.TryGetValue(s, out var st) ? st.NextUtc : null; }

    void PublishStatus()
    {
        string text; bool err;
        lock (_lock)
        {
            var parts = ActiveServers().Where(_state.ContainsKey).Select(s => _state[s]).Where(x => x.Status.Length > 0).ToList();
            text = $"{UtcNow():HH:mm}Z " + string.Join("; ", parts.Select(p => p.Status));
            err = parts.Any(p => p.Failures > 0);
        }
        SetStatus(text, err);
    }

    void SetStatus(string text, bool error)
    {
        LastStatus = text;
        try { StatusChanged?.Invoke(text, error); } catch { /* l'interfaccia non deve fermare l'invio */ }
    }

    public void Dispose()
    {
        Stop();
        if (_ownsHttp) _http.Dispose();
    }
}
