// YA-CONTEST — GPL-3.0-or-later
// Password e chiavi scritte dentro un indirizzo: «https://utente:password@server/…», «…?key=…», «…/gancio/a1b2c3…».
// Il nome dell'impostazione lì non aiuta: si guarda l'indirizzo.
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace YaContest.Core.Diag;

public static class UrlSecrets
{
    const RegexOptions Opt = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    static readonly Regex Url = new(@"^\s*[a-z][a-z0-9+.\-]*://(?:([^/?#]*)@)?([^?#]*)(?:\?([^#]*))?(?:#(.*))?$", Opt | RegexOptions.Singleline);
    static readonly Regex KeyName = new(@"pass|pwd|key|token|secret|signature|credential|(^|[_\-.])(auth|sig|code|pin|psk)($|[_\-.])", Opt);
    static readonly Regex UserName = new(@"^(user(name|_?id)?|login|e?mail)$", Opt);
    static readonly Regex KeyLike = new(@"^(?=.*[0-9])(?=.*[a-z])[a-z0-9_\-+=%~]{16,}$", Opt);

    /// <summary>I pezzi segreti di un indirizzo, come sono scritti; vuoto se non ne ha o se non è un indirizzo.</summary>
    public static IEnumerable<string> Parts(string? url)
    {
        if (url == null || !url.Contains("://", StringComparison.Ordinal) || Url.Match(url) is not { Success: true } m) yield break;
        if (m.Groups[1].Value is { Length: > 0 } who)
        {
            int i = who.IndexOf(':');
            if (i >= 0 && i + 1 < who.Length) yield return who[(i + 1)..];
            var user = i < 0 ? who : who[..i];
            if (user.Length > 0 && !DetailLog.CallLike.IsMatch(user)) yield return user;
        }
        foreach (var dir in m.Groups[2].Value.Split('/').Skip(1)) if (dir.Length >= 20 && KeyLike.IsMatch(dir)) yield return dir;
        foreach (var pair in m.Groups[3].Value.Split('&', ';'))
        {
            int i = pair.IndexOf('='); var value = pair[(i + 1)..];
            if (value.Length == 0) continue;
            if (KeyLike.IsMatch(value) || i > 0 && (KeyName.IsMatch(pair[..i]) || UserName.IsMatch(pair[..i]) && !DetailLog.CallLike.IsMatch(value))) yield return value;
        }
        if (m.Groups[4].Value is { Length: > 0 } end && KeyLike.IsMatch(end)) yield return end;
    }

    public static bool Has(string? url) => Parts(url).Any();

    /// <summary>I pezzi segreti da togliere da un registro, anche come sono senza i «%40» dell'indirizzo.</summary>
    public static IEnumerable<string> Find(string? url) => Parts(url).SelectMany(p => new[] { p, Uri.UnescapeDataString(p) }).Distinct();

    /// <summary>L'indirizzo senza i pezzi segreti.</summary>
    public static string Hide(string url)
    {
        foreach (var p in Parts(url).OrderByDescending(p => p.Length).ToList()) url = url.Replace(p, "(tolto)", StringComparison.Ordinal);
        return url;
    }

    /// <summary>Toglie i pezzi segreti da tutti gli indirizzi di un JSON, anche dentro gli elenchi.</summary>
    public static void Hide(JsonNode? n)
    {
        static string? Url(JsonNode? v) => v is JsonValue x && x.TryGetValue<string>(out var s) && Has(s) ? s : null;
        if (n is JsonObject o) foreach (var (k, v) in o.ToList()) { if (Url(v) is { } u) o[k] = Hide(u); else Hide(v); }
        else if (n is JsonArray a) for (int i = 0; i < a.Count; i++) { if (Url(a[i]) is { } u) a[i] = Hide(u); else Hide(a[i]); }
    }
}
