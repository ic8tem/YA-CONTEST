// YA-CONTEST — GPL-3.0-or-later
// Scarica gli aerei vicini al percorso, provando le fonti in ordine: server VRS dell'operatore, airplanes.live (solo
// con chiave), adsb.fi (senza chiave, uso personale, 1 richiesta/s), OpenSky (OAuth2 client credentials, a crediti).
// Una richiesta ogni 30 s di norma; una fonte che fallisce resta in pausa 2 minuti.
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace YaContest.Vhf.Air;

public sealed class AircraftFeed
{
    readonly HttpClient _http;
    readonly VhfSettings _s;
    readonly Dictionary<string, DateTime> _pause = new();
    string? _osToken; DateTime _osExp;
    public string LastSource { get; private set; } = "";
    public string LastError { get; private set; } = "";

    public AircraftFeed(VhfSettings s, HttpClient? http = null)
    {
        _s = s;
        _http = http ?? new HttpClient(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(20) };
        if (!_http.DefaultRequestHeaders.UserAgent.Any()) _http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST-VHF");
    }

    static string F(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    public async Task<List<Aircraft>> FetchAsync(GeoPoint me, GeoPoint dx, CancellationToken ct = default)
    {
        var box = Scatter.Box(me, dx);
        var mid = Geo.Destination(me, Geo.Bearing(me, dx), Geo.Km(me, dx) / 2);
        var nm = Math.Clamp(Geo.Km(me, dx) / 2 / 1.852 + 60, 50, 250);
        var tries = new List<(string Name, Func<Task<List<Aircraft>>> Get)>();
        if (_s.VrsUrl.Length > 0) tries.Add(("VRS", async () =>
        {
            var feed = new VrsFeed(_s.VrsUrl, _s.VrsUser, _s.VrsPassword, _s.VrsUseGeoAlt);
            using var req = new HttpRequestMessage(HttpMethod.Get, feed.RequestUrl(box.S, box.W, box.N, box.E));
            if (_s.VrsUser.Length > 0) req.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(_s.VrsUser + ":" + _s.VrsPassword)));
            using var r = await _http.SendAsync(req, ct);
            if ((int)r.StatusCode != 200) throw new HttpRequestException("HTTP " + (int)r.StatusCode);
            return AircraftParsers.ParseVrs(await r.Content.ReadAsStringAsync(ct), _s.VrsUseGeoAlt);
        }));
        if (_s.AirplanesLiveKey.Length > 0) tries.Add(("airplanes.live", async () =>
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.airplanes.live/v2/point/{F(mid.Lat)}/{F(mid.Lon)}/{nm:0}");
            req.Headers.Add("X-API-Key", _s.AirplanesLiveKey);
            using var r = await _http.SendAsync(req, ct);
            r.EnsureSuccessStatusCode();
            return AircraftParsers.ParseV2(await r.Content.ReadAsStringAsync(ct), DateTime.UtcNow);
        }));
        if (_s.AdsbFi) tries.Add(("adsb.fi", async () =>
        {
            using var r = await _http.GetAsync($"https://opendata.adsb.fi/api/v3/lat/{F(mid.Lat)}/lon/{F(mid.Lon)}/dist/{nm:0}", ct);
            r.EnsureSuccessStatusCode();
            return AircraftParsers.ParseV2(await r.Content.ReadAsStringAsync(ct), DateTime.UtcNow);
        }));
        if (_s.OpenSkyClientId.Length > 0) tries.Add(("OpenSky", async () =>
        {
            await OpenSkyTokenAsync(ct);
            using var req = new HttpRequestMessage(HttpMethod.Get, $"https://opensky-network.org/api/states/all?lamin={F(box.S)}&lomin={F(box.W)}&lamax={F(box.N)}&lomax={F(box.E)}&extended=1");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _osToken);
            using var r = await _http.SendAsync(req, ct);
            if ((int)r.StatusCode == 429) throw new HttpRequestException("crediti OpenSky esauriti");
            r.EnsureSuccessStatusCode();
            return AircraftParsers.ParseOpenSky(await r.Content.ReadAsStringAsync(ct));
        }));
        foreach (var (name, get) in tries)
        {
            if (_pause.TryGetValue(name, out var until) && until > DateTime.UtcNow) continue;
            try { var l = await get(); LastSource = name; LastError = ""; return l; }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex) { LastError = $"{name}: {ex.Message}"; _pause[name] = DateTime.UtcNow.AddMinutes(2); }
        }
        LastSource = "";
        return new();
    }

    async Task OpenSkyTokenAsync(CancellationToken ct)
    {
        if (_osToken != null && DateTime.UtcNow < _osExp) return;
        using var r = await _http.PostAsync("https://auth.opensky-network.org/auth/realms/opensky-network/protocol/openid-connect/token",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["grant_type"] = "client_credentials", ["client_id"] = _s.OpenSkyClientId, ["client_secret"] = _s.OpenSkyClientSecret }), ct);
        r.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await r.Content.ReadAsStringAsync(ct));
        _osToken = doc.RootElement.GetProperty("access_token").GetString();
        var exp = doc.RootElement.TryGetProperty("expires_in", out var e) ? e.GetInt32() : 1800;
        _osExp = DateTime.UtcNow.AddSeconds(Math.Max(60, exp - 60));
    }
}
