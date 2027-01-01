// YA-CONTEST — GPL-3.0-or-later
// Vento forte sull'antenna, da YA-ROT di IC8TEM (GPL-3.0-or-later), src/Core/Wind.cs: vento di adesso e delle prossime ore
// da Open-Meteo (open-meteo.com, CC BY 4.0, senza chiave). Facoltativo e spento di serie. Al servizio si manda solo il centro
// del quadrato a quattro caratteri, mai la posizione della stazione.
using System.Globalization;
using System.Text.Json;

namespace YaContest.Core.Geo;

/// <summary>Raffica (km/h) e direzione da cui arriva; Forecast = prevista nelle prossime ore.</summary>
public sealed record WindReading(double GustKmh, double FromDeg, bool Forecast);

public static class WindWatch
{
    public static string Url(string locator)
    {
        var (lon, lat) = Locator.Center(locator[..4]);
        return string.Format(CultureInfo.InvariantCulture, "https://api.open-meteo.com/v1/forecast?latitude={0:0.#}&longitude={1:0.#}&current=wind_speed_10m,wind_direction_10m,wind_gusts_10m&hourly=wind_speed_10m,wind_direction_10m,wind_gusts_10m&forecast_hours=3&wind_speed_unit=kmh&timezone=UTC", lat, lon);
    }

    /// <summary>La raffica più forte fra adesso e le prossime tre ore.</summary>
    public static WindReading? Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        WindReading? best = null;
        static double? N(JsonElement e) => e.ValueKind == JsonValueKind.Number ? e.GetDouble() : null;
        void Add(double? speed, double? gust, double? dir, bool fc)
        {
            if (dir is not double d || speed == null && gust == null) return;
            double g = Math.Max(speed ?? 0, gust ?? 0);
            if (best == null || g > best.GustKmh + 0.1) best = new WindReading(g, d, fc);
        }
        if (doc.RootElement.TryGetProperty("current", out var c)) Add(N(c.GetProperty("wind_speed_10m")), N(c.GetProperty("wind_gusts_10m")), N(c.GetProperty("wind_direction_10m")), false);
        if (doc.RootElement.TryGetProperty("hourly", out var h))
        {
            var s = h.GetProperty("wind_speed_10m"); var g = h.GetProperty("wind_gusts_10m"); var d = h.GetProperty("wind_direction_10m");
            for (int i = 0; i < d.GetArrayLength(); i++) Add(N(s[i]), N(g[i]), N(d[i]), true);
        }
        return best;
    }

    /// <summary>Boom lungo il vento, dalla parte più vicina a dov'è l'antenna.</summary>
    public static double Align(double windFrom, double? antennaAz)
    {
        double a = (windFrom % 360 + 360) % 360, b = (a + 180) % 360;
        static double D(double x, double y) => Math.Abs((x - y + 540) % 360 - 180);
        return antennaAz is double r && D(b, r) < D(a, r) ? b : a;
    }
}
