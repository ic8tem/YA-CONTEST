// YA-CONTEST — GPL-3.0-or-later
using System.Net.Http;
using System.Text;

namespace YaContest.Core.Net;

/// <summary>Come inviare l'XML: campo di form "xml=" (come N1MM verso contestonlinescore) o corpo XML grezzo.</summary>
public enum ScorePostFormat { FormXml, RawXml }

/// <summary>Un server di punteggio live.</summary>
public sealed class ScoreServer
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public bool Enabled { get; set; } = true;
    public ScorePostFormat Format { get; set; } = ScorePostFormat.FormXml;
}

/// <summary>
/// Invio periodico del punteggio live (&lt;dynamicresults&gt;) ai server configurati. Non solleva mai eccezioni verso il chiamante:
/// gli errori finiscono in <see cref="LastStatus"/>. Se la rete manca, conserva l'ultimo XML non inviato per ogni server
/// e lo ritenta al giro successivo (non serve inviare gli intermedi: conta solo l'ultimo punteggio).
/// </summary>
public sealed class ScoreUploader : IDisposable
{
    public static List<ScoreServer> DefaultServers() => new()
    {
        new ScoreServer { Name = "Contest Online ScoreBoard", Url = "https://contestonlinescore.com/post/" },
        // cqcontest.ru: URL di invio NON verificato (sito con certificato scaduto al 2026-12-19, non raggiungibile per la verifica).
        // Va inserito dall'utente nelle impostazioni; finché è vuoto il server è disattivato.
        new ScoreServer { Name = "cqcontest.ru", Url = "", Enabled = false },
    };

    readonly HttpClient _http;
    readonly bool _ownsHttp;
    readonly Dictionary<string, string> _pending = new();
    readonly object _lock = new();
    CancellationTokenSource? _cts;
    Task? _loop;
    TimeSpan _interval = TimeSpan.FromMinutes(5);

    public List<ScoreServer> Servers { get; } = DefaultServers();
    /// <summary>Stato dell'ultimo invio, leggibile dall'interfaccia (in italiano).</summary>
    public string LastStatus { get; private set; } = "Mai inviato";
    public DateTime? LastSuccessUtc { get; private set; }
    public int PendingCount { get { lock (_lock) return _pending.Count; } }

    /// <summary>Intervallo di invio, limitato tra 2 e 60 minuti.</summary>
    public TimeSpan Interval
    {
        get => _interval;
        set => _interval = value < TimeSpan.FromMinutes(2) ? TimeSpan.FromMinutes(2) : value > TimeSpan.FromMinutes(60) ? TimeSpan.FromMinutes(60) : value;
    }

    public ScoreUploader(HttpClient? http = null)
    {
        _ownsHttp = http == null;
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        if (_ownsHttp) _http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/0.1");
    }

    /// <summary>Avvia l'invio periodico; <paramref name="xmlProvider"/> restituisce l'XML aggiornato (o null se non c'è nulla da inviare).</summary>
    public void Start(Func<string?> xmlProvider)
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
                    string? xml = null;
                    try { xml = xmlProvider(); } catch (Exception ex) { LastStatus = "Errore nel calcolo del punteggio: " + ex.Message; }
                    if (xml != null) await UploadAsync(xml, ct).ConfigureAwait(false);
                    await Task.Delay(Interval, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { LastStatus = "Errore: " + ex.Message; }
            }
        });
    }

    public void Stop()
    {
        try { _cts?.Cancel(); _loop?.Wait(TimeSpan.FromSeconds(2)); } catch { /* ignora */ }
        _cts?.Dispose(); _cts = null; _loop = null;
    }

    /// <summary>Invia subito l'XML a tutti i server attivi. Restituisce vero se almeno un server l'ha accettato. Non solleva eccezioni.</summary>
    public async Task<bool> UploadAsync(string xml, CancellationToken ct = default)
    {
        var active = Servers.Where(s => s.Enabled && Uri.TryCreate(s.Url, UriKind.Absolute, out _)).ToList();
        if (active.Count == 0) { LastStatus = "Nessun server di punteggio configurato"; return false; }
        lock (_lock) foreach (var s in active) _pending[s.Url] = xml;   // l'ultimo XML sostituisce quelli non inviati
        bool any = false;
        var msgs = new List<string>();
        foreach (var s in active)
        {
            string body;
            lock (_lock) { if (!_pending.TryGetValue(s.Url, out body!)) continue; }
            try
            {
                using var content = s.Format == ScorePostFormat.FormXml
                    ? (HttpContent)new FormUrlEncodedContent(new[] { new KeyValuePair<string, string>("xml", body) })
                    : new StringContent(body, Encoding.UTF8, "text/xml");
                using var resp = await _http.PostAsync(s.Url, content, ct).ConfigureAwait(false);
                if (resp.IsSuccessStatusCode)
                {
                    lock (_lock) { if (_pending.TryGetValue(s.Url, out var cur) && ReferenceEquals(cur, body)) _pending.Remove(s.Url); }
                    any = true;
                    msgs.Add($"{s.Name}: OK");
                }
                else msgs.Add($"{s.Name}: errore HTTP {(int)resp.StatusCode}");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { msgs.Add($"{s.Name}: annullato"); }
            catch (Exception ex) { msgs.Add($"{s.Name}: non raggiungibile ({ex.GetType().Name})"); }
        }
        if (any) LastSuccessUtc = DateTime.UtcNow;
        LastStatus = $"{DateTime.UtcNow:HH:mm}Z " + string.Join("; ", msgs);
        return any;
    }

    public void Dispose()
    {
        Stop();
        if (_ownsHttp) _http.Dispose();
    }
}
