// YA-CONTEST — GPL-3.0-or-later
// Controllo dei regolamenti cambiati: legge la pagina o il PDF ufficiale di ogni contest (rulesUrl delle definizioni) e ne confronta il
// contenuto con quello della volta prima. Non interpreta i regolamenti: segnala quali riguardare. Lo fa un posto solo, GitHub, una volta al
// mese (.github/workflows/regolamenti.yml, tools/regole), per chi cura le definizioni; il programma degli utenti non lo fa più.
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

/// <param name="Status">nuovo (prima volta) | uguale | cambiato | variabile (diverso a ogni lettura: non si può confrontare) | vietato (robots.txt)
/// | escluso (sito da non leggere) | errore</param>
public sealed record RulesCheckResult(string ContestId, string Name, string Url, string Status, string Detail = "");

public sealed class RulesWatcher
{
    /// <summary>Nome con cui i siti ci riconoscono nel loro robots.txt.</summary>
    public const string Agent = "YA-CONTEST";
    /// <summary>Siti che non si leggono mai: www.ari.it non risponde ai programmi (gli altri indirizzi dell'ARI sì).</summary>
    public static readonly string[] ExcludedHosts = { "www.ari.it" };

    readonly HttpClient _http;
    public TimeSpan Pause { get; set; } = TimeSpan.FromSeconds(1);
    /// <summary>La pausa chiesta da un sito (Crawl-delay) vale fino a questo limite.</summary>
    public TimeSpan MaxPause { get; set; } = TimeSpan.FromSeconds(30);
    readonly Dictionary<string, RobotsTxt?> _robots = new();   // null: il sito non lo fa leggere, quindi non si legge niente
    readonly Dictionary<string, DateTime> _last = new();

    public RulesWatcher(HttpMessageHandler? handler = null)
    {
        _http = handler != null ? new HttpClient(handler, false) : Https.Client(redirect: false);   // i rinvii si seguono qui: anche l'arrivo va controllato
        _http.Timeout = TimeSpan.FromSeconds(25);
        _http.MaxResponseContentBufferSize = 30_000_000;
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(Agent + " (controllo mensile dei regolamenti)");
    }

    /// <summary>Un regolamento cambiato e non ancora riguardato. Def: impronta della definizione quando è stato visto il cambiamento.</summary>
    public sealed class Pending
    {
        public string ContestId { get; set; } = ""; public string Name { get; set; } = ""; public string Url { get; set; } = "";
        public DateTime SinceUtc { get; set; } public string Def { get; set; } = "";
    }

    /// <summary>Quello che si ricorda fra un controllo e l'altro: indirizzo → impronta del contenuto, e i regolamenti da riguardare.</summary>
    public sealed class Store
    {
        public Dictionary<string, string> Hashes { get; set; } = new();
        public DateTime LastCheckUtc { get; set; }
        public List<RulesCheckResult> LastChanged { get; set; } = new();
        public List<Pending> Review { get; set; } = new();

        public static Store Load(string path)
        {
            try { if (File.Exists(path)) return JsonSerializer.Deserialize<Store>(File.ReadAllText(path)) ?? new(); } catch (JsonException) { }
            return new();
        }
        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllText(path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }

        /// <summary>Aggiunge all'elenco i cambiati di oggi, e ne toglie i contest la cui definizione è stata corretta dopo (o che non ci sono più).</summary>
        /// <param name="defs">Contest → impronta della definizione di adesso.</param>
        public void Update(IReadOnlyDictionary<string, string> defs, DateTime nowUtc)
        {
            Review.RemoveAll(p => !defs.TryGetValue(p.ContestId, out var d) || d != p.Def);
            foreach (var c in LastChanged.Where(c => defs.ContainsKey(c.ContestId)))
            {
                Review.RemoveAll(p => p.ContestId == c.ContestId);
                Review.Add(new() { ContestId = c.ContestId, Name = c.Name, Url = c.Url, SinceUtc = nowUtc, Def = defs[c.ContestId] });
            }
        }
    }

    /// <summary>Testo confrontabile: senza script, stili, tag e spazi in più (le pagine cambiano spesso solo lì).</summary>
    public static string Normalize(byte[] data, string? mediaType)
    {
        if (mediaType != null && mediaType.Contains("pdf", StringComparison.OrdinalIgnoreCase)) return Convert.ToBase64String(SHA256.HashData(data));
        var s = Encoding.UTF8.GetString(data);
        s = Regex.Replace(s, @"<script[\s\S]*?</script>|<style[\s\S]*?</style>|<!--[\s\S]*?-->", " ", RegexOptions.IgnoreCase);
        s = Regex.Replace(s, @"<[^>]+>", " ");
        s = System.Net.WebUtility.HtmlDecode(s);
        s = Regex.Replace(s, @"\s+", " ").Trim();
        return s;
    }

    public static string Hash(string normalized) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));

    sealed class Stop : Exception { public string Status { get; } public Stop(string status, string detail) : base(detail) => Status = status; }

    async Task WaitAsync(Uri u, double? delay, CancellationToken ct)
    {
        var pause = delay is { } s && TimeSpan.FromSeconds(Math.Min(s, MaxPause.TotalSeconds)) is var asked && asked > Pause ? asked : Pause;
        if (_last.TryGetValue(u.Authority, out var t) && t + pause - DateTime.UtcNow is var left && left > TimeSpan.Zero) await Task.Delay(left, ct).ConfigureAwait(false);
    }

    async Task<HttpResponseMessage> SendAsync(Uri u, CancellationToken ct)
    {
        try { return await _http.GetAsync(u, ct).ConfigureAwait(false); }
        finally { _last[u.Authority] = DateTime.UtcNow; }
    }

    async Task<RobotsTxt> RobotsAsync(Uri u, CancellationToken ct)
    {
        var site = u.GetLeftPart(UriPartial.Authority);
        if (!_robots.TryGetValue(site, out var r))
        {
            try
            {
                var at = new Uri(site + "/robots.txt");
                for (int i = 0; ; i++)
                {
                    if (ExcludedHosts.Contains(at.Host, StringComparer.OrdinalIgnoreCase)) break;
                    using var resp = await SendAsync(at, ct).ConfigureAwait(false); int code = (int)resp.StatusCode;
                    if (code is >= 300 and < 400 && resp.Headers.Location is { } to && i < 5) { at = new Uri(at, to); continue; }
                    // non c'è: si può leggere tutto. Il sito non risponde: nel dubbio non si legge niente, si riprova il mese dopo
                    r = code is >= 200 and < 300 ? RobotsTxt.Parse(await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false), Agent) : code is >= 400 and < 500 and not 429 ? new RobotsTxt() : null;
                    break;
                }
            }
            catch (Exception ex) when (ex is HttpRequestException or UriFormatException || ex is OperationCanceledException && !ct.IsCancellationRequested) { r = null; }
            _robots[site] = r;
        }
        return r ?? throw new Stop("errore", "robots.txt non si legge");
    }

    async Task<string> ReadAsync(string url, CancellationToken ct)
    {
        var u = new Uri(url);
        for (int i = 0; ; i++)
        {
            if (ExcludedHosts.Contains(u.Host, StringComparer.OrdinalIgnoreCase)) throw new Stop("escluso", u.Host);
            var robots = await RobotsAsync(u, ct).ConfigureAwait(false);
            if (!robots.Allows(u.PathAndQuery)) throw new Stop("vietato", "robots.txt di " + u.Host);
            await WaitAsync(u, robots.CrawlDelay, ct).ConfigureAwait(false);
            using var resp = await SendAsync(u, ct).ConfigureAwait(false);
            if ((int)resp.StatusCode is >= 300 and < 400 && resp.Headers.Location is { } to && i < 5)
            {
                u = new Uri(u, to);
                if (u.Scheme is not ("http" or "https")) throw new Stop("errore", "rinvio a " + u.Scheme);
                continue;
            }
            if (!resp.IsSuccessStatusCode) throw new Stop("errore", $"HTTP {(int)resp.StatusCode}");
            return Hash(Normalize(await resp.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false), resp.Content.Headers.ContentType?.MediaType));
        }
    }

    /// <summary>Controlla i regolamenti (contest id, nome, indirizzo) e aggiorna <paramref name="store"/>. Una pagina cambiata si rilegge subito: se è
    /// diversa anche dalla lettura di un attimo prima (contatori, orari) non è il regolamento che è cambiato.</summary>
    public async Task<List<RulesCheckResult>> CheckAsync(IEnumerable<(string Id, string Name, string Url)> contests, Store store,
        IProgress<int>? progress = null, CancellationToken ct = default)
    {
        var res = new List<RulesCheckResult>();
        int n = 0;
        foreach (var group in contests.Where(c => Uri.TryCreate(c.Url, UriKind.Absolute, out var u) && (u.Scheme == "http" || u.Scheme == "https"))
                                      .GroupBy(c => c.Url.Trim(), StringComparer.Ordinal))
        {
            ct.ThrowIfCancellationRequested();
            var url = group.Key;
            string status, detail = "";
            try
            {
                var h = await ReadAsync(url, ct).ConfigureAwait(false);
                if (!store.Hashes.TryGetValue(url, out var old)) status = "nuovo";
                else if (old == h) status = "uguale";
                else status = await ReadAsync(url, ct).ConfigureAwait(false) == h ? "cambiato" : "variabile";
                store.Hashes[url] = h;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Stop s) { status = s.Status; detail = s.Message; }
            catch (Exception ex) { status = "errore"; detail = ex.GetType().Name; }
            foreach (var c in group) res.Add(new RulesCheckResult(c.Id, c.Name, url, status, detail));
            progress?.Report(++n);
        }
        store.LastCheckUtc = DateTime.UtcNow;
        store.LastChanged = res.Where(r => r.Status == "cambiato").ToList();
        return res;
    }
}
