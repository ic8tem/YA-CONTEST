// YA-CONTEST — GPL-3.0-or-later
// Pacchetti delle regole su GitHub (docs/PUBBLICARE.md, «Le regole dei contest»): release col tag «regole-N», sempre «pre-release», con tre file.
// Il tag non è un numero di versione e il nome dello zip non ne contiene uno: nessuna versione del programma li scambia per un aggiornamento
// (Updater.Releases, UpdateSignature.VersionIn), e la firma di un pacchetto non vale per il programma né quella del programma per un pacchetto.
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace YaContest.Core.Update;

/// <summary>Un pacchetto coi suoi controlli: lo zip, l'elenco delle impronte e la firma dell'autore.</summary>
public sealed record RulesBundle(int Number, byte[] Zip, byte[] Sums, string Signature)
{
    public const string Prefix = "YA-CONTEST-regole-";
    public static string ZipName(int n) => $"{Prefix}{n}.zip";
    public static string SumsName(int n) => $"SHA256SUMS-regole-{n}.txt";
    public static string SigName(int n) => SumsName(n) + ".sig";
    /// <summary>Numero nel nome dello zip; 0 se il nome è un altro.</summary>
    public static int NumberIn(string zipName) => Regex.Match(zipName, $@"^{Prefix}([1-9]\d{{0,5}})\.zip$") is { Success: true } m ? int.Parse(m.Groups[1].Value) : 0;

    /// <summary>L'impronta che lo zip deve avere, dall'elenco firmato. Lancia <see cref="UpdateRefusedException"/> se la firma non è dell'autore.</summary>
    public static string SignedHash(int number, byte[] sums, string? signature, string key)
    {
        if (string.IsNullOrWhiteSpace(signature)) throw new UpdateRefusedException($"manca la firma dell'autore ({SigName(number)})");
        if (!UpdateSignature.Verify(sums, signature, key)) throw new UpdateRefusedException("la firma dell'autore non è valida");
        return UpdateSignature.HashOf(Encoding.UTF8.GetString(sums), ZipName(number)) ?? throw new UpdateRefusedException($"{ZipName(number)} non è nell'elenco firmato");
    }

    /// <summary>Firma, impronta, numero, contenuto e versione del programma: se tutto torna, le regole; altrimenti <see cref="UpdateRefusedException"/> col motivo.</summary>
    public RulesData Open(string key, Version program)
    {
        var hash = SignedHash(Number, Sums, Signature, key);
        if (!Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Zip)).Equals(hash, StringComparison.OrdinalIgnoreCase)) throw new UpdateRefusedException("il pacchetto delle regole non corrisponde alla sua impronta");
        var d = RulesData.FromZip(Zip);
        if (d.Manifest.Number != Number) throw new UpdateRefusedException($"dentro il pacchetto {Number} c'è il numero {d.Manifest.Number}");
        return d.NotFor(program) is { } why ? throw new UpdateRefusedException(why) : d;
    }
}

/// <param name="Sig">Vuoto se la firma non è stata caricata.</param>
public sealed record RulesRelease(int Number, string Zip, string Sums, string Sig);

public static class RulesFeed
{
    public const string TagPrefix = "regole-";
    const int MaxZip = 20_000_000, MaxText = 20_000;

    /// <summary>I numeri dei pacchetti pubblicati, dal più alto, letti dall'elenco dei tag «regole-…» (pochi byte: l'elenco delle release pesa
    /// molto di più, e coi pacchetti in mezzo finirebbe per non contenere tutto).</summary>
    public static List<int> Numbers(string tagsJson)
    {
        using var doc = JsonDocument.Parse(tagsJson);
        return doc.RootElement.EnumerateArray().Select(r => Regex.Match(r.GetProperty("ref").GetString() ?? "", $@"^refs/tags/{TagPrefix}([1-9]\d{{0,5}})$"))
            .Where(m => m.Success).Select(m => int.Parse(m.Groups[1].Value)).OrderByDescending(n => n).ToList();
    }

    /// <summary>I file di un pacchetto, dalla sua release; null se è una bozza o se manca lo zip o l'elenco delle impronte.</summary>
    public static RulesRelease? Parse(int n, string releaseJson)
    {
        using var doc = JsonDocument.Parse(releaseJson);
        var r = doc.RootElement;
        if (r.TryGetProperty("draft", out var d) && d.GetBoolean() || !r.TryGetProperty("assets", out var assets)) return null;
        string Url(string name) => assets.EnumerateArray().Where(a => a.GetProperty("name").GetString() == name).Select(a => a.GetProperty("browser_download_url").GetString()).FirstOrDefault() ?? "";
        return Url(RulesBundle.ZipName(n)) is { Length: > 0 } zip && Url(RulesBundle.SumsName(n)) is { Length: > 0 } sums ? new(n, zip, sums, Url(RulesBundle.SigName(n))) : null;
    }

    /// <summary>Il pacchetto più nuovo con un numero sopra <paramref name="have"/>; null se non ce n'è.</summary>
    static async Task<RulesRelease?> FindAsync(HttpClient http, string api, int have, CancellationToken ct)
    {
        foreach (var n in Numbers(await http.GetStringAsync(api + "/git/matching-refs/tags/" + TagPrefix, ct).ConfigureAwait(false)).Where(n => n > have).Take(3))
        {
            using var resp = await http.GetAsync($"{api}/releases/tags/{TagPrefix}{n}", ct).ConfigureAwait(false);
            if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) continue;   // pacchetto ritirato: resta il tag
            resp.EnsureSuccessStatusCode();
            if (Parse(n, await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false)) is { } r) return r;
        }
        return null;
    }

    /// <summary>Scarica e controlla. Prima la firma: di un elenco non firmato lo zip non si scarica nemmeno.</summary>
    public static async Task<RulesBundle> FetchAsync(RulesRelease r, HttpClient http, string key, Version program, CancellationToken ct = default)
    {
        if (r.Sig.Length == 0) throw new UpdateRefusedException($"manca la firma dell'autore ({RulesBundle.SigName(r.Number)})");
        var sums = await GetAsync(http, r.Sums, MaxText, ct).ConfigureAwait(false);
        var sig = Encoding.UTF8.GetString(await GetAsync(http, r.Sig, MaxText, ct).ConfigureAwait(false)).Trim();
        RulesBundle.SignedHash(r.Number, sums, sig, key);
        var b = new RulesBundle(r.Number, await GetAsync(http, r.Zip, MaxZip, ct).ConfigureAwait(false), sums, sig);
        b.Open(key, program);
        return b;
    }

    static async Task<byte[]> GetAsync(HttpClient http, string url, int max, CancellationToken ct)
    {
        using var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        resp.EnsureSuccessStatusCode();
        using var s = await resp.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        var ms = new MemoryStream(); var buf = new byte[65536]; int n;
        while ((n = await s.ReadAsync(buf, ct).ConfigureAwait(false)) > 0)
        {
            ms.Write(buf, 0, n);
            if (ms.Length > max) throw new UpdateRefusedException("il file delle regole è troppo grande");
        }
        return ms.ToArray();
    }

    /// <summary>
    /// Cerca un pacchetto più nuovo di <paramref name="have"/>, lo controlla e lo mette nella cartella. Null = niente di nuovo. Se qualcosa non
    /// torna lancia un'eccezione e la cartella resta com'era. Annullando <paramref name="ct"/> (è cominciata la gara) non si mette via niente.
    /// </summary>
    /// <param name="api">Indirizzo del progetto: https://api.github.com/repos/…</param>
    public static async Task<RulesBundle?> UpdateAsync(HttpClient http, string api, RulesFolder folder, string key, Version program, int have, CancellationToken ct = default)
    {
        if (await FindAsync(http, api, have, ct).ConfigureAwait(false) is not { } r) return null;
        var b = await FetchAsync(r, http, key, program, ct).ConfigureAwait(false);
        ct.ThrowIfCancellationRequested();
        folder.Install(b);
        return b;
    }
}
