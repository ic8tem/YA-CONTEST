// YA-CONTEST — GPL-3.0-or-later
// Club Log (clublog.org): invio dei QSO in tempo reale (realtime.php) e in blocco (putlogs.php), paese DXCC di un
// nominativo a una data (dxcc) e tabella dei DXCC lavorati per banda (json_dxccchart.php).
// Interfaccia descritta da Club Log (clublog.freshdesk.com, «Real-time uploads», «How to query Club Log for DXCC info»,
// «API keys»); comportamento sugli errori come Wavelog (MIT) e cloudlog-helper (pubblico dominio): un rifiuto
// dell'accesso (HTTP 403 o «Login rejected») ferma gli invii, perché Club Log blocca chi riprova con credenziali sbagliate.
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Net;

/// <summary>Esito di un invio a Club Log.</summary>
public enum ClubLogStatus
{
    /// <summary>Accettato (anche «Dupe» e «Updated QSO»).</summary>
    Ok,
    /// <summary>Accesso rifiutato (credenziali, chiave API o nominativo non abilitato): gli invii si fermano.</summary>
    Rejected,
    /// <summary>Errore momentaneo (rete, server): si riprova più tardi.</summary>
    Error,
    /// <summary>È questo QSO a non andare bene (HTTP 400): rimandarlo uguale non serve, gli altri sì.</summary>
    Refused,
}

public sealed record ClubLogResult(ClubLogStatus Status, string Message);

/// <summary>Paese DXCC secondo Club Log (con le eccezioni per data: DXpedition, prefissi speciali).</summary>
public sealed record ClubLogDxcc(int Dxcc, string Name, string Continent, int CqZone, double Lat, double Lon);

public sealed class ClubLogClient
{
    readonly HttpClient _http;
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
    /// <summary>Nominativo del log su Club Log (es. il nominativo della DXpedition).</summary>
    public string Callsign { get; set; } = "";
    /// <summary>
    /// Chiave API di YA-CONTEST: Club Log ne dà una per ogni programma, su richiesta (helpdesk di Club Log);
    /// non si usa quella di un altro programma.
    /// </summary>
    public string ApiKey { get; set; } = "";
    public string BaseUrl { get; set; } = "https://clublog.org";
    public string ProgramVersion { get; set; } = "0.1";

    /// <summary>Accesso rifiutato da Club Log: nessun altro invio finché non si cambiano le credenziali (<see cref="Reset"/>).</summary>
    public bool Blocked { get; private set; }
    public string LastMessage { get; private set; } = "";

    public ClubLogClient(HttpMessageHandler? handler = null)
    {
        _http = handler != null ? new HttpClient(handler, false) : new HttpClient();
        _http.Timeout = TimeSpan.FromSeconds(20);
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST");
    }

    public bool Configured => Email.Length > 0 && Password.Length > 0 && Callsign.Length > 0 && ApiKey.Length > 0;

    /// <summary>Dopo aver corretto le credenziali.</summary>
    public void Reset() { Blocked = false; LastMessage = ""; }

    string Adif(IEnumerable<Qso> qsos, StationInfo me, string? callsign, bool sign) => AdifWriter.Write(me, new AdifOptions
    {
        ProgramVersion = ProgramVersion, StationOf = callsign == null || !sign ? null : _ => (callsign, me.Locator),
    }, qsos);

    /// <summary>Un QSO appena registrato (realtime.php: un QSO per chiamata, come chiede Club Log).</summary>
    /// <param name="callsign">Il log su Club Log in cui va, al posto di <see cref="Callsign"/>, che intanto può cambiare.</param>
    /// <param name="sign">Scrive quel nominativo anche nell'ADIF (log di un gruppo: è di chi ha fatto il QSO); falso = resta la stazione del QSO.</param>
    public async Task<ClubLogResult> UploadQsoAsync(Qso q, StationInfo me, CancellationToken ct = default, string? callsign = null, bool sign = true)
    {
        if (Blocked) return new(ClubLogStatus.Rejected, LastMessage);
        if (!Configured) return new(ClubLogStatus.Error, "Club Log non configurato (e-mail, password, nominativo, chiave API)");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["email"] = Email, ["password"] = Password, ["callsign"] = callsign ?? Callsign, ["api"] = ApiKey, ["adif"] = Adif(new[] { q }, me, callsign, sign),
        });
        return await Send(BaseUrl + "/realtime.php", form, ct).ConfigureAwait(false);
    }

    /// <summary>Tutto il log (putlogs.php, file ADIF): per il primo invio o dopo una lunga assenza di rete.</summary>
    public async Task<ClubLogResult> UploadLogAsync(IEnumerable<Qso> qsos, StationInfo me, CancellationToken ct = default, string? callsign = null, bool sign = true)
    {
        if (Blocked) return new(ClubLogStatus.Rejected, LastMessage);
        if (!Configured) return new(ClubLogStatus.Error, "Club Log non configurato (e-mail, password, nominativo, chiave API)");
        var form = new MultipartFormDataContent
        {
            { new StringContent(Email), "email" },
            { new StringContent(Password), "password" },
            { new StringContent(callsign ?? Callsign), "callsign" },
            { new StringContent(ApiKey), "api" },
        };
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(Adif(qsos, me, callsign, sign)));
        file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/plain");
        form.Add(file, "file", (callsign ?? Callsign).Replace('/', '_') + ".adi");
        return await Send(BaseUrl + "/putlogs.php", form, ct).ConfigureAwait(false);
    }

    async Task<ClubLogResult> Send(string url, HttpContent content, CancellationToken ct)
    {
        try
        {
            using var resp = await _http.PostAsync(url, content, ct).ConfigureAwait(false);
            var text = (await resp.Content.ReadAsStringAsync().ConfigureAwait(false)).Trim();
            return Interpret(resp.StatusCode, text);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex) { LastMessage = ex.Message; return new(ClubLogStatus.Error, ex.Message); }
    }

    ClubLogResult Interpret(HttpStatusCode code, string text)
    {
        string first = text.Length > 200 ? text[..200] : text;
        if (code == HttpStatusCode.OK && (Has(text, "OK") || Has(text, "Dupe") || text.Contains("Updated QSO", StringComparison.OrdinalIgnoreCase)
                                          || Has(text, "accepted") || text.Length == 0))
        { LastMessage = first; return new(ClubLogStatus.Ok, first); }
        if (code is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized || text.StartsWith("Login rejected", StringComparison.OrdinalIgnoreCase)
            || text.Contains("Invalid API", StringComparison.OrdinalIgnoreCase))
        {
            Blocked = true;
            LastMessage = "Club Log ha rifiutato l'accesso: " + (first.Length > 0 ? first : "HTTP 403") + " — invii fermati, controlla e-mail, password, nominativo e chiave API";
            return new(ClubLogStatus.Rejected, LastMessage);
        }
        LastMessage = $"Club Log: HTTP {(int)code} {first}";
        return new(code == HttpStatusCode.BadRequest ? ClubLogStatus.Refused : ClubLogStatus.Error, LastMessage);
    }

    static bool Has(string text, string word) =>
        System.Text.RegularExpressions.Regex.IsMatch(text, @"\b" + word + @"\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>Paese DXCC di un nominativo alla data (Club Log tiene le eccezioni delle DXpedition e dei prefissi speciali).</summary>
    public async Task<ClubLogDxcc?> LookupDxccAsync(string call, DateTime? utc = null, CancellationToken ct = default)
    {
        if (ApiKey.Length == 0 || string.IsNullOrWhiteSpace(call)) return null;
        var url = $"{BaseUrl}/dxcc?call={Uri.EscapeDataString(call.Trim().ToUpperInvariant())}&api={Uri.EscapeDataString(ApiKey)}&full=1";
        if (utc is DateTime t)
            url += string.Format(CultureInfo.InvariantCulture, "&year={0:yyyy}&month={0:MM}&day={0:dd}&hour={0:HH}&minute={0:mm}", t);
        try
        {
            var text = await _http.GetStringAsync(url, ct).ConfigureAwait(false);
            using var doc = JsonDocument.Parse(text);
            var r = doc.RootElement;
            int dxcc = Int(r, "DXCC");
            if (dxcc <= 0) return null;
            return new ClubLogDxcc(dxcc, Str(r, "Name"), Str(r, "Continent"), Int(r, "CQZ"), Dbl(r, "Lat"), Dbl(r, "Lon"));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return null; }
    }

    /// <summary>
    /// DXCC già lavorati per banda dal log su Club Log (json_dxccchart.php): numero DXCC → bande ("20", "40"...).
    /// Serve a segnalare gli spot di un paese nuovo o di una banda nuova.
    /// </summary>
    public async Task<Dictionary<int, HashSet<string>>?> DxccChartAsync(CancellationToken ct = default)
    {
        if (!Configured) return null;
        var url = $"{BaseUrl}/json_dxccchart.php?call={Uri.EscapeDataString(Callsign)}&api={Uri.EscapeDataString(ApiKey)}" +
                  $"&email={Uri.EscapeDataString(Email)}&password={Uri.EscapeDataString(Password)}&mode=0";
        try
        {
            var text = await _http.GetStringAsync(url, ct).ConfigureAwait(false);
            return ParseChart(text);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch { return null; }
    }

    public static Dictionary<int, HashSet<string>> ParseChart(string json)
    {
        var res = new Dictionary<int, HashSet<string>>();
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) return res;
        foreach (var e in doc.RootElement.EnumerateObject())
        {
            if (!int.TryParse(e.Name, out var dxcc) || e.Value.ValueKind != JsonValueKind.Object) continue;
            var bands = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var b in e.Value.EnumerateObject()) bands.Add(b.Name);
            res[dxcc] = bands;
        }
        return res;
    }

    static string Str(JsonElement r, string k) => r.TryGetProperty(k, out var v) ? (v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : v.ToString()) : "";
    static int Int(JsonElement r, string k) => r.TryGetProperty(k, out var v) ? (v.ValueKind == JsonValueKind.Number ? v.GetInt32() : int.TryParse(v.ToString(), out var i) ? i : 0) : 0;
    static double Dbl(JsonElement r, string k) => r.TryGetProperty(k, out var v) ? (v.ValueKind == JsonValueKind.Number ? v.GetDouble()
        : double.TryParse(v.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0) : 0;
}
