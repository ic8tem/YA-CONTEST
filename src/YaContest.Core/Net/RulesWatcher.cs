// YA-CONTEST — GPL-3.0-or-later
// Controllo periodico dei regolamenti: scarica la pagina o il PDF ufficiale di ogni contest (rulesUrl delle
// definizioni) e confronta il contenuto con quello della volta precedente. Non interpreta i regolamenti: segnala
// solo quelli cambiati, da ricontrollare.
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

public sealed record RulesCheckResult(string ContestId, string Name, string Url, string Status, string Detail = "");

public sealed class RulesWatcher
{
    readonly HttpClient _http;
    public TimeSpan Pause { get; set; } = TimeSpan.FromSeconds(1);

    public RulesWatcher(HttpMessageHandler? handler = null)
    {
        _http = handler != null ? new HttpClient(handler, false) : new HttpClient();
        _http.Timeout = TimeSpan.FromSeconds(25);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST (controllo mensile dei regolamenti)");
    }

    /// <summary>Impronte salvate: indirizzo → hash del contenuto e data dell'ultimo controllo.</summary>
    public sealed class Store
    {
        public Dictionary<string, string> Hashes { get; set; } = new();
        public DateTime LastCheckUtc { get; set; }
        public List<RulesCheckResult> LastChanged { get; set; } = new();

        public static Store Load(string path)
        {
            try { if (File.Exists(path)) return JsonSerializer.Deserialize<Store>(File.ReadAllText(path)) ?? new(); } catch { }
            return new();
        }
        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
            File.WriteAllText(path, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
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

    /// <summary>
    /// Controlla i regolamenti (contest id, nome, indirizzo). Le pagine già viste e cambiate tornano con «cambiato»;
    /// quelle nuove con «nuovo» (prima volta), quelle irraggiungibili con «errore». Aggiorna <paramref name="store"/>.
    /// </summary>
    public async Task<List<RulesCheckResult>> CheckAsync(IEnumerable<(string Id, string Name, string Url)> contests, Store store,
        IProgress<int>? progress = null, CancellationToken ct = default)
    {
        var res = new List<RulesCheckResult>();
        int n = 0;
        foreach (var group in contests.Where(c => Uri.TryCreate(c.Url, UriKind.Absolute, out var u) && (u.Scheme == "http" || u.Scheme == "https"))
                                      .GroupBy(c => c.Url.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            ct.ThrowIfCancellationRequested();
            var url = group.Key; var first = group.First();
            string status, detail = "";
            try
            {
                using var resp = await _http.GetAsync(url, ct).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode) { status = "errore"; detail = $"HTTP {(int)resp.StatusCode}"; }
                else
                {
                    var data = await resp.Content.ReadAsByteArrayAsync(ct).ConfigureAwait(false);
                    var h = Hash(Normalize(data, resp.Content.Headers.ContentType?.MediaType));
                    if (!store.Hashes.TryGetValue(url, out var old)) status = "nuovo";
                    else status = old == h ? "uguale" : "cambiato";
                    store.Hashes[url] = h;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex) { status = "errore"; detail = ex.GetType().Name; }
            foreach (var c in group) res.Add(new RulesCheckResult(c.Id, c.Name, url, status, detail));
            progress?.Report(++n);
            if (Pause > TimeSpan.Zero) await Task.Delay(Pause, ct).ConfigureAwait(false);
        }
        store.LastCheckUtc = DateTime.UtcNow;
        store.LastChanged = res.Where(r => r.Status == "cambiato").ToList();
        return res;
    }
}
