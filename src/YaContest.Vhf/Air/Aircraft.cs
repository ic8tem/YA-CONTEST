// YA-CONTEST — GPL-3.0-or-later
// Aerei per l'aircraft scatter: formati delle fonti (v2 di airplanes.live / adsb.fi, OpenSky, Virtual Radar Server)
// e lettura del file .feed di AirScout. Parser riscritti in C# sul modello di NBMODES-IC8TEM (widgets/NbmAircraft.cpp,
// NbmAirData.cpp, GPL-3) e delle documentazioni pubbliche delle API.
using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;

namespace YaContest.Vhf.Air;

/// <summary>Aereo: quota in metri (barometrica o geometrica), velocità in m/s, rotta in gradi veri.</summary>
public sealed record Aircraft(string Hex, string Flight, string Type, double Lat, double Lon, double AltM, double SpeedMs, double Track, DateTime SeenUtc)
{
    public string Label => Flight.Length > 0 ? Flight : Hex.ToUpperInvariant();
}

public static class AircraftParsers
{
    const double Ft = 0.3048, Kt = 0.514444;

    static double D(JsonElement e, string name)
    {
        if (!e.TryGetProperty(name, out var v)) return double.NaN;
        return v.ValueKind == JsonValueKind.Number ? v.GetDouble() : v.ValueKind == JsonValueKind.String && double.TryParse(v.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : double.NaN;
    }
    static string S(JsonElement e, string name) => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "").Trim() : "";

    /// <summary>Formato "v2" (airplanes.live, adsb.fi, ADSBExchange): {"ac":[{hex, flight, t, lat, lon, alt_baro, alt_geom, gs, track}]}.</summary>
    public static List<Aircraft> ParseV2(string json, DateTime nowUtc)
    {
        var l = new List<Aircraft>();
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("ac", out var ac) && !doc.RootElement.TryGetProperty("aircraft", out ac)) return l;
        if (ac.ValueKind != JsonValueKind.Array) return l;
        foreach (var a in ac.EnumerateArray())
        {
            double lat = D(a, "lat"), lon = D(a, "lon");
            if (double.IsNaN(lat) || double.IsNaN(lon)) continue;
            if (a.TryGetProperty("alt_baro", out var ab) && ab.ValueKind == JsonValueKind.String) continue;   // "ground"
            var alt = D(a, "alt_geom"); if (double.IsNaN(alt)) alt = D(a, "alt_baro");
            if (double.IsNaN(alt)) continue;
            var seen = D(a, "seen_pos"); if (double.IsNaN(seen)) seen = 0;
            l.Add(new Aircraft(S(a, "hex"), S(a, "flight"), S(a, "t"), lat, lon, alt * Ft, Nz(D(a, "gs")) * Kt, Nz(D(a, "track")), nowUtc.AddSeconds(-seen)));
        }
        return l;
    }

    static double Nz(double v) => double.IsNaN(v) ? 0 : v;

    /// <summary>OpenSky /api/states/all: vettori [icao24, callsign, paese, t_pos, t_last, lon, lat, baro_alt(m), on_ground, velocity(m/s), track, vrate, sensori, geo_alt(m), ...].</summary>
    public static List<Aircraft> ParseOpenSky(string json)
    {
        var l = new List<Aircraft>();
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("states", out var st) || st.ValueKind != JsonValueKind.Array) return l;
        foreach (var v in st.EnumerateArray())
        {
            if (v.ValueKind != JsonValueKind.Array || v.GetArrayLength() < 11) continue;
            double N(int i) => i < v.GetArrayLength() && v[i].ValueKind == JsonValueKind.Number ? v[i].GetDouble() : double.NaN;
            string T(int i) => i < v.GetArrayLength() && v[i].ValueKind == JsonValueKind.String ? (v[i].GetString() ?? "").Trim() : "";
            if (v[8].ValueKind == JsonValueKind.True) continue;
            double lat = N(6), lon = N(5), alt = N(13); if (double.IsNaN(alt)) alt = N(7);
            if (double.IsNaN(lat) || double.IsNaN(lon) || double.IsNaN(alt)) continue;
            var t = N(3); var seen = double.IsNaN(t) ? DateTime.UtcNow : DateTimeOffset.FromUnixTimeSeconds((long)t).UtcDateTime;
            l.Add(new Aircraft(T(0), T(1), "", lat, lon, alt, Nz(N(9)), Nz(N(10)), seen));
        }
        return l;
    }

    /// <summary>Virtual Radar Server AircraftList.json: {"acList":[{Icao, Call, Type, Lat, Long, Alt, GAlt, Spd, Trak, Gnd, PosTime}]}.</summary>
    public static List<Aircraft> ParseVrs(string json, bool useGeoAlt = true)
    {
        var l = new List<Aircraft>();
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("acList", out var ac) || ac.ValueKind != JsonValueKind.Array) return l;
        foreach (var a in ac.EnumerateArray())
        {
            double lat = D(a, "Lat"), lon = D(a, "Long");
            if (double.IsNaN(lat) || double.IsNaN(lon)) continue;
            if (a.TryGetProperty("Gnd", out var g) && g.ValueKind == JsonValueKind.True) continue;
            var alt = useGeoAlt ? D(a, "GAlt") : double.NaN; if (double.IsNaN(alt)) alt = D(a, "Alt");
            if (double.IsNaN(alt)) continue;
            var pt = D(a, "PosTime");
            var seen = double.IsNaN(pt) ? DateTime.UtcNow : DateTimeOffset.FromUnixTimeMilliseconds((long)pt).UtcDateTime;
            l.Add(new Aircraft(S(a, "Icao"), S(a, "Call"), S(a, "Type"), lat, lon, alt * Ft, Nz(D(a, "Spd")) * Kt, Nz(D(a, "Trak")), seen));
        }
        return l;
    }
}

/// <summary>Impostazioni di un server Virtual Radar Server, come nel file .feed di AirScout (radice VRSWebServerServerSettings).</summary>
public sealed record VrsFeed(string Url, string User, string Password, bool UseGeoAlt)
{
    /// <summary>Legge il file .feed (XML). Le credenziali restano nelle impostazioni locali: mai nei log o nei file di diagnosi.</summary>
    public static VrsFeed? Parse(string xml)
    {
        try
        {
            var root = XDocument.Parse(xml).Root;
            if (root == null) return null;
            string V(string n) => root.Descendants().FirstOrDefault(e => e.Name.LocalName.Equals(n, StringComparison.OrdinalIgnoreCase))?.Value.Trim() ?? "";
            var url = V("URL"); if (url.Length == 0) url = V("Url");
            if (url.Length == 0) return null;
            var geo = V("UseGeoAlt");
            return new VrsFeed(url, V("Username"), V("Password"), geo.Length == 0 || geo.Equals("true", StringComparison.OrdinalIgnoreCase));
        }
        catch { return null; }
    }

    /// <summary>URL della richiesta: senza i parametri di AirScout (ldv, stm) e con il riquadro richiesto.</summary>
    public string RequestUrl(double south, double west, double north, double east)
    {
        var u = Url.Replace("%LASTDV%", "-1", StringComparison.OrdinalIgnoreCase)
            .Replace("%MINLAT%", F(south)).Replace("%MAXLAT%", F(north)).Replace("%MINLON%", F(west)).Replace("%MAXLON%", F(east));
        var q = u.IndexOf('?');
        var path = q < 0 ? u : u[..q];
        var keep = q < 0 ? new List<string>() : u[(q + 1)..].Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => !p.StartsWith("ldv=", StringComparison.OrdinalIgnoreCase) && !p.StartsWith("stm=", StringComparison.OrdinalIgnoreCase)
                     && !p.StartsWith("fNBnd=", StringComparison.OrdinalIgnoreCase) && !p.StartsWith("fSBnd=", StringComparison.OrdinalIgnoreCase)
                     && !p.StartsWith("fWBnd=", StringComparison.OrdinalIgnoreCase) && !p.StartsWith("fEBnd=", StringComparison.OrdinalIgnoreCase)).ToList();
        keep.Add("fSBnd=" + F(south)); keep.Add("fNBnd=" + F(north)); keep.Add("fWBnd=" + F(west)); keep.Add("fEBnd=" + F(east));
        return path + "?" + string.Join("&", keep);
    }

    static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);

    /// <summary>Indirizzo da mostrare: solo schema e host, mai utente e password.</summary>
    public string SafeHost => Uri.TryCreate(Url, UriKind.Absolute, out var u) ? u.Scheme + "://" + u.Host : "(indirizzo non valido)";
}
