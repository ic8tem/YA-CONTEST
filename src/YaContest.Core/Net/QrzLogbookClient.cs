// YA-CONTEST — GPL-3.0-or-later
// Client per il QRZ Logbook API, scritto dalla guida ufficiale "QRZ Logbook API Developer Guide"
// (https://www.qrz.com/docs/logbook/QRZLogbookAPI.html). Interfaccia: HTTP POST name=value verso https://logbook.qrz.com/api,
// risposta name=value separati da '&'. La chiave d'accesso (KEY) si trova nelle impostazioni del logbook su qrz.com.
using System.Net;
using System.Net.Http;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.Core.Net;

/// <summary>Esito di un'operazione sul logbook QRZ.</summary>
public enum QrzLogbookStatus
{
    /// <summary>QSO inserito (RESULT=OK) o sostituito (RESULT=REPLACE).</summary>
    Ok,
    /// <summary>Il QSO era già nel logbook: trattato come successo.</summary>
    Duplicate,
    /// <summary>RESULT=FAIL per questo QSO (motivo in Reason).</summary>
    Fail,
    /// <summary>RESULT=AUTH o chiave non valida / privilegi insufficienti: inutile continuare.</summary>
    Auth,
    /// <summary>Errore di rete o risposta non riconosciuta.</summary>
    Network,
}

/// <summary>Risposta decodificata del Logbook API.</summary>
public sealed class QrzLogbookResult
{
    public QrzLogbookStatus Status { get; set; }
    /// <summary>Valore grezzo di RESULT (OK, FAIL, AUTH, REPLACE, PARTIAL...).</summary>
    public string Result { get; set; } = "";
    public string Reason { get; set; } = "";
    public string LogId { get; set; } = "";
    public string LogIds { get; set; } = "";
    public int? Count { get; set; }
    /// <summary>Tutte le coppie nome=valore di primo livello.</summary>
    public Dictionary<string, string> Fields { get; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Per STATUS: parametri del logbook contenuti in DATA (nome → valore).</summary>
    public Dictionary<string, string> Data { get; } = new(StringComparer.OrdinalIgnoreCase);
    public bool IsSuccess => Status is QrzLogbookStatus.Ok or QrzLogbookStatus.Duplicate;
    public override string ToString() => Reason.Length > 0 ? $"{Result}: {Reason}" : Result;
}

/// <summary>Avanzamento dell'invio in blocco.</summary>
public sealed class QrzUploadProgress
{
    public int Done { get; set; }
    public int Total { get; set; }
    public int Inserted { get; set; }
    public int Duplicates { get; set; }
    public int Failed { get; set; }
    public Qso? Current { get; set; }
    public QrzLogbookResult? LastResult { get; set; }
}

/// <summary>Riepilogo dell'invio in blocco.</summary>
public sealed class QrzUploadSummary
{
    public int Total { get; set; }
    public int Inserted { get; set; }
    public int Duplicates { get; set; }
    /// <summary>QSO rifiutati, con il motivo indicato da QRZ.</summary>
    public List<(Qso Qso, string Reason)> Failed { get; } = new();
    /// <summary>Vero se l'invio si è fermato prima della fine (AUTH, chiave errata, logbook di un altro nominativo, annullato, rete).</summary>
    public bool Aborted { get; set; }
    public string AbortReason { get; set; } = "";
    /// <summary>QSO non tentati perché l'invio si è fermato.</summary>
    public int NotSent { get; set; }
}

/// <summary>
/// QRZ Logbook API: INSERT di un QSO (ADIF), STATUS del logbook, invio in blocco QSO per QSO con una pausa tra i QSO.
/// La guida richiede un User-Agent identificabile ("NomeApplicazione/versione"): si invia "YA-CONTEST/&lt;versione&gt;".
/// </summary>
public sealed class QrzLogbookClient : IDisposable
{
    public const string DefaultUrl = "https://logbook.qrz.com/api";

    readonly HttpClient _http;
    readonly bool _ownsHttp;

    public string Url { get; set; } = DefaultUrl;
    /// <summary>Chiave d'accesso del logbook (formato tipo XXXX-XXXX-XXXX-XXXX), dalle impostazioni del logbook QRZ.</summary>
    public string ApiKey { get; set; } = "";
    /// <summary>User-Agent (massimo 128 caratteri secondo la guida).</summary>
    public string UserAgent { get; set; } = "YA-CONTEST/" + QrzClient.ProgramVersion;
    /// <summary>Pausa tra due QSO nell'invio in blocco.</summary>
    public TimeSpan UploadDelay { get; set; } = TimeSpan.FromMilliseconds(500);
    public AdifOptions AdifOptions { get; set; } = new();

    public QrzLogbookClient(HttpMessageHandler? handler = null)
    {
        _ownsHttp = true;
        _http = handler == null ? new HttpClient() : new HttpClient(handler, disposeHandler: false);
        _http.Timeout = TimeSpan.FromSeconds(30);
    }

    public QrzLogbookClient(HttpClient http) { _http = http; _ownsHttp = false; }

    /// <summary>Record ADIF di un solo QSO (senza intestazione), costruito con <see cref="AdifWriter"/>.</summary>
    public static string BuildAdifRecord(StationInfo me, Qso q, AdifOptions? o = null)
    {
        var full = AdifWriter.Write(me, o ?? new AdifOptions(), new[] { q });
        int eoh = full.IndexOf("<EOH>", StringComparison.OrdinalIgnoreCase);
        return (eoh >= 0 ? full[(eoh + 5)..] : full).Trim();
    }

    /// <summary>Inserisce un QSO. Con <paramref name="replace"/> usa OPTION=REPLACE (sovrascrive i duplicati, anche confermati!).</summary>
    public Task<QrzLogbookResult> InsertAsync(StationInfo me, Qso q, bool replace = false, CancellationToken ct = default) =>
        InsertAdifAsync(BuildAdifRecord(me, q, AdifOptions), replace, ct);

    public Task<QrzLogbookResult> InsertAdifAsync(string adifRecord, bool replace = false, CancellationToken ct = default)
    {
        var args = new List<(string, string)> { ("ACTION", "INSERT"), ("ADIF", adifRecord) };
        if (replace) args.Add(("OPTION", "REPLACE"));
        return PostAsync(args, ct);
    }

    /// <summary>Stato del logbook (DATA: totale QSO, confermati, DXCC, proprietario, bookid...). Utile per verificare la chiave.</summary>
    public Task<QrzLogbookResult> StatusAsync(CancellationToken ct = default) => PostAsync(new List<(string, string)> { ("ACTION", "STATUS") }, ct);

    /// <summary>
    /// Invia i QSO uno alla volta con <see cref="UploadDelay"/> tra l'uno e l'altro. I duplicati contano come inviati.
    /// Si ferma su AUTH (chiave errata o senza privilegi), su un logbook di un altro nominativo, su errore di rete o annullamento.
    /// Non solleva eccezioni (tranne per <paramref name="ct"/> non annullato: mai).
    /// </summary>
    public async Task<QrzUploadSummary> UploadAsync(StationInfo me, IEnumerable<Qso> qsos, IProgress<QrzUploadProgress>? progress = null,
        CancellationToken ct = default)
    {
        var list = qsos.ToList();
        var sum = new QrzUploadSummary { Total = list.Count };
        for (int i = 0; i < list.Count; i++)
        {
            if (ct.IsCancellationRequested) { Abort(sum, "Invio annullato", list.Count - i); break; }
            var q = list[i];
            QrzLogbookResult r;
            try { r = await InsertAsync(me, q, false, ct).ConfigureAwait(false); }
            catch (OperationCanceledException) { Abort(sum, "Invio annullato", list.Count - i); break; }
            switch (r.Status)
            {
                case QrzLogbookStatus.Ok: sum.Inserted++; break;
                case QrzLogbookStatus.Duplicate: sum.Duplicates++; break;
                case QrzLogbookStatus.Fail: sum.Failed.Add((q, r.Reason.Length > 0 ? r.Reason : r.Result)); break;
            }
            progress?.Report(new QrzUploadProgress
            {
                Done = i + 1, Total = list.Count, Inserted = sum.Inserted, Duplicates = sum.Duplicates, Failed = sum.Failed.Count,
                Current = q, LastResult = r,
            });
            if (r.Status == QrzLogbookStatus.Auth) { Abort(sum, "Chiave QRZ Logbook non valida o senza privilegi: " + r, list.Count - i - 1); sum.Failed.Add((q, r.ToString())); break; }
            if (r.Status == QrzLogbookStatus.Network) { Abort(sum, "QRZ Logbook non raggiungibile: " + r.Reason, list.Count - i); break; }
            if (r.Status == QrzLogbookStatus.Fail && IsWrongLogbook(r.Reason))
            { Abort(sum, "Il nominativo del QSO non corrisponde al logbook della chiave: " + r.Reason, list.Count - i - 1); break; }
            if (i < list.Count - 1 && UploadDelay > TimeSpan.Zero)
            {
                try { await Task.Delay(UploadDelay, ct).ConfigureAwait(false); }
                catch (OperationCanceledException) { Abort(sum, "Invio annullato", list.Count - i - 1); break; }
            }
        }
        return sum;
    }

    static void Abort(QrzUploadSummary s, string reason, int notSent) { s.Aborted = true; s.AbortReason = reason; s.NotSent = Math.Max(0, notSent); }

    static bool IsWrongLogbook(string reason) =>
        reason.IndexOf("station_callsign", StringComparison.OrdinalIgnoreCase) >= 0 &&
        (reason.IndexOf("wrong", StringComparison.OrdinalIgnoreCase) >= 0 || reason.IndexOf("match", StringComparison.OrdinalIgnoreCase) >= 0);

    async Task<QrzLogbookResult> PostAsync(List<(string Name, string Value)> args, CancellationToken ct)
    {
        if (ApiKey.Trim().Length == 0)
            return new QrzLogbookResult { Status = QrzLogbookStatus.Auth, Result = "AUTH", Reason = "chiave API del logbook QRZ non impostata" };
        args.Insert(0, ("KEY", ApiKey.Trim()));
        using var req = new HttpRequestMessage(HttpMethod.Post, Url)
        {
            Content = new FormUrlEncodedContent(args.Select(a => new KeyValuePair<string, string>(a.Name, a.Value))),
        };
        req.Headers.TryAddWithoutValidation("User-Agent", UserAgent.Length > 128 ? UserAgent[..128] : UserAgent);
        try
        {
            using var resp = await _http.SendAsync(req, ct).ConfigureAwait(false);
            var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
                return new QrzLogbookResult
                {
                    Status = resp.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden ? QrzLogbookStatus.Auth : QrzLogbookStatus.Network,
                    Result = "HTTP", Reason = $"errore HTTP {(int)resp.StatusCode}",
                };
            return ParseResponse(body);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new QrzLogbookResult { Status = QrzLogbookStatus.Network, Result = "NETWORK", Reason = ex.Message };
        }
    }

    static readonly HashSet<string> TopLevel = new(StringComparer.OrdinalIgnoreCase)
        { "RESULT", "REASON", "LOGID", "LOGIDS", "COUNT", "DATA", "ADIF", "EXTENDED" };

    /// <summary>
    /// Decodifica "RESULT=OK&amp;LOGIDS=130877825&amp;COUNT=1". DATA (risposta a STATUS) contiene a sua volta coppie nome=valore
    /// separate da '&amp;': tutte le coppie che seguono DATA finiscono in <see cref="QrzLogbookResult.Data"/>.
    /// </summary>
    public static QrzLogbookResult ParseResponse(string body)
    {
        var r = new QrzLogbookResult();
        bool inData = false;
        foreach (var part in (body ?? "").Trim().Split('&'))
        {
            if (part.Length == 0) continue;
            int eq = part.IndexOf('=');
            var name = WebUtility.HtmlDecode(eq >= 0 ? part[..eq] : part).Trim();
            var value = eq >= 0 ? WebUtility.HtmlDecode(part[(eq + 1)..]).Trim() : "";
            if (inData)
            {
                // dopo DATA le coppie appartengono al rapporto di stato; i nomi noti di primo livello valgono per entrambi
                r.Data[name] = value;
                if (!TopLevel.Contains(name)) continue;
            }
            r.Fields[name] = value;
            if (name.Equals("DATA", StringComparison.OrdinalIgnoreCase))
            {
                inData = true;
                int eq2 = value.IndexOf('=');
                if (eq2 > 0) r.Data[value[..eq2].Trim()] = value[(eq2 + 1)..].Trim();
            }
        }
        string G(string k) => r.Fields.TryGetValue(k, out var v) ? v : "";
        r.Result = G("RESULT").ToUpperInvariant();
        r.Reason = G("REASON");
        r.LogId = G("LOGID");
        r.LogIds = G("LOGIDS");
        if (int.TryParse(G("COUNT"), out var c)) r.Count = c;
        var reason = r.Reason.ToLowerInvariant();
        r.Status = r.Result switch
        {
            "OK" or "REPLACE" => QrzLogbookStatus.Ok,
            "AUTH" => QrzLogbookStatus.Auth,
            "FAIL" when reason.Contains("duplicate") => QrzLogbookStatus.Duplicate,
            "FAIL" when reason.Contains("invalid api key") || reason.Contains("access key") || reason.Contains("not authorized")
                        || reason.Contains("insufficient privileges") => QrzLogbookStatus.Auth,
            "FAIL" or "PARTIAL" => QrzLogbookStatus.Fail,
            _ => QrzLogbookStatus.Network,
        };
        if (r.Status == QrzLogbookStatus.Network && r.Reason.Length == 0) r.Reason = "risposta non riconosciuta: " + (body ?? "").Trim();
        return r;
    }

    public void Dispose() { if (_ownsHttp) _http.Dispose(); }
}
