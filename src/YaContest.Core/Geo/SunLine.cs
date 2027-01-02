// YA-CONTEST — GPL-3.0-or-later
// Linea grigia: dove il Sole è allo zenit, quanto è alto in un punto, e la parte di mondo al buio, per disegnarla sul planisfero.
// Posizione del Sole con le formule brevi dell'Astronomical Almanac (circa 0,01° fra il 1950 e il 2050): niente rete e niente tabelle.
namespace YaContest.Core.Geo;

public static class SunLine
{
    /// <summary>Gradi sotto l'orizzonte all'alba e al tramonto: rifrazione e mezzo disco del Sole, come negli almanacchi.</summary>
    public const double Sunset = 0.833;
    /// <summary>Gradi sotto l'orizzonte dove finisce il crepuscolo disegnato (quello nautico): oltre è notte.</summary>
    public const double Dark = 12;
    const double Rad = Math.PI / 180;

    /// <summary>Punto col Sole allo zenit (gradi, est e nord positivi).</summary>
    public static (double Lat, double Lon) SubSolar(DateTime utc)
    {
        double n = MoonEphemeris.JulianDay(utc) - 2451545.0;
        double g = (357.529 + 0.98560028 * n) * Rad;                                                        // anomalia media
        double l = (280.459 + 0.98564736 * n + 1.915 * Math.Sin(g) + 0.020 * Math.Sin(2 * g)) * Rad;        // longitudine eclittica
        double e = (23.439 - 0.00000036 * n) * Rad;                                                         // obliquità
        double ra = Math.Atan2(Math.Cos(e) * Math.Sin(l), Math.Cos(l)) / Rad;
        return (Math.Asin(Math.Sin(e) * Math.Sin(l)) / Rad, Wrap(ra - (280.46061837 + 360.98564736629 * n)));
    }

    /// <summary>Altezza del Sole sull'orizzonte (gradi), senza rifrazione.</summary>
    public static double Elevation(DateTime utc, double lat, double lon)
    {
        var s = SubSolar(utc);
        return Math.Asin(Math.Clamp(Math.Sin(lat * Rad) * Math.Sin(s.Lat * Rad) + Math.Cos(lat * Rad) * Math.Cos(s.Lat * Rad) * Math.Cos((lon - s.Lon) * Rad), -1, 1)) / Rad;
    }

    /// <summary>Linea dove il Sole è <paramref name="depth"/> gradi sotto l'orizzonte: un cerchio sulla Terra, chiuso. Sul planisfero si
    /// spezza dove la longitudine salta da 180 a −180.</summary>
    public static List<(double Lon, double Lat)> Line(DateTime utc, double depth, double step = 3)
    {
        var s = SubSolar(utc);
        double d = s.Lat * Rad, r = (90 + depth) * Rad;
        var res = new List<(double, double)>();
        for (double b = 0; b <= 360; b += step)
        {
            double lat = Math.Asin(Math.Clamp(Math.Sin(d) * Math.Cos(r) + Math.Cos(d) * Math.Sin(r) * Math.Cos(b * Rad), -1, 1));
            double dl = Math.Atan2(Math.Sin(b * Rad) * Math.Sin(r) * Math.Cos(d), Math.Cos(r) - Math.Sin(d) * Math.Sin(lat));
            res.Add((Wrap(s.Lon + dl / Rad), lat / Rad));
        }
        return res;
    }

    /// <summary>
    /// Parte di mondo col Sole più di <paramref name="depth"/> gradi sotto l'orizzonte, come poligoni da riempire in longitudine e latitudine:
    /// uno, o due se il buio passa per i 180°. Chiusi ai poli e ai bordi del planisfero.
    /// </summary>
    public static List<List<(double Lon, double Lat)>> Night(DateTime utc, double depth, double step = 2)
    {
        var sun = SubSolar(utc);
        var res = new List<List<(double, double)>>();
        List<(double, double)> top = new(), bottom = new();
        void Add(double lon) { if (NightAt(sun, lon, depth) is { } n) { top.Add((lon, n.Hi)); bottom.Add((lon, n.Lo)); } }
        void Close()
        {
            if (top.Count > 1) { bottom.Reverse(); top.AddRange(bottom); res.Add(top); }
            top = new(); bottom = new();
        }
        // dove il buio comincia la curva è ripida: si cerca il punto esatto e lì i campioni sono più fitti
        double Edge(double dark, double light)
        {
            for (int i = 0; i < 40; i++) { double m = (dark + light) / 2; if (NightAt(sun, m, depth) != null) dark = m; else light = m; }
            return dark;
        }
        bool was = false; double last = -180;
        for (int i = 0; ; i++)
        {
            double lon = Math.Min(-180 + i * step, 180);
            bool dark = NightAt(sun, lon, depth) != null;
            if (i > 0 && dark && !was) { double e = Edge(lon, last); foreach (var t in Near) Add(e + (lon - e) * t); }
            if (i > 0 && !dark && was) { double e = Edge(last, lon); foreach (var t in Enumerable.Reverse(Near)) Add(e + (last - e) * t); Close(); }
            if (dark) Add(lon);
            was = dark; last = lon;
            if (lon >= 180) break;
        }
        Close();
        return res;
    }

    static readonly double[] Near = { 0, 0.04, 0.16, 0.36, 0.64 };

    /// <summary>Latitudini al buio su un meridiano: sempre un tratto solo, o niente.</summary>
    static (double Lo, double Hi)? NightAt((double Lat, double Lon) sun, double lon, double depth)
    {
        // sin(altezza) = a·sin(lat) + b·cos(lat) = r·cos(lat − mezzo): è giorno attorno a «mezzo», notte nel resto del giro
        double a = Math.Sin(sun.Lat * Rad), b = Math.Cos(sun.Lat * Rad) * Math.Cos((lon - sun.Lon) * Rad), r = Math.Sqrt(a * a + b * b), c = -Math.Sin(depth * Rad);
        if (r < 1e-9 || c / r <= -1) return null;
        double mid = Math.Atan2(a, b) / Rad, half = Math.Acos(c / r) / Rad, lo = mid + half, hi = mid - half + 360;
        foreach (var turn in new[] { 0, 360 })
        {
            double x = Math.Max(lo, turn - 90), y = Math.Min(hi, turn + 90);
            if (y - x > 1e-6) return (x - turn, y - turn);
        }
        return null;
    }

    static double Wrap(double lon) { lon = (lon + 180) % 360; return (lon < 0 ? lon + 360 : lon) - 180; }
}
