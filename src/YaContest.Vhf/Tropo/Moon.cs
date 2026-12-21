// YA-CONTEST — GPL-3.0-or-later
// Posizione della Luna ripresa da LIVETROPOVHF di IC8TEM (https://github.com/ic8tem/LIVETROPOVHF, GPL-3.0), file
// Core/Moon.cs della versione 1.7.5 (formule a bassa precisione dell'Astronomical Almanac, circa 0,3°). Aggiunti qui
// l'azimut, l'ascensione retta/declinazione separate (servono anche ai radianti degli sciami) e le finestre EME.
namespace YaContest.Vhf.Tropo;

public static class Moon
{
    static double R(double d) => d * Math.PI / 180;
    static double S(double d) => Math.Sin(R(d));
    static double C(double d) => Math.Cos(R(d));

    /// <summary>Giorni dal J2000.0 (2000-01-01 12:00 UTC).</summary>
    public static double DaysJ2000(DateTime utc) => utc.ToOADate() + 2415018.5 - 2451545.0;

    /// <summary>Tempo siderale medio di Greenwich in gradi (0–360).</summary>
    public static double Gmst(DateTime utc)
    {
        var g = (280.46061837 + 360.98564736629 * DaysJ2000(utc)) % 360;
        return g < 0 ? g + 360 : g;
    }

    /// <summary>Ascensione retta e declinazione geocentriche (gradi) e parallasse orizzontale (gradi).</summary>
    public static (double Ra, double Dec, double Parallax) Equatorial(DateTime utc)
    {
        double d = DaysJ2000(utc), T = d / 36525.0;
        double lam = 218.32 + 481267.881 * T + 6.29 * S(135.0 + 477198.87 * T) - 1.27 * S(259.3 - 413335.36 * T)
                   + 0.66 * S(235.7 + 890534.22 * T) + 0.21 * S(269.9 + 954397.74 * T) - 0.19 * S(357.5 + 35999.05 * T)
                   - 0.11 * S(186.5 + 966404.03 * T);
        double bet = 5.13 * S(93.3 + 483202.02 * T) + 0.28 * S(228.2 + 960400.89 * T) - 0.28 * S(318.3 + 6003.15 * T)
                   - 0.17 * S(217.6 - 407332.21 * T);
        double par = 0.9508 + 0.0518 * C(135.0 + 477198.87 * T) + 0.0095 * C(259.3 - 413335.36 * T)
                   + 0.0078 * C(235.7 + 890534.22 * T) + 0.0028 * C(269.9 + 954397.74 * T);
        double eps = 23.439 - 0.0000004 * d;
        // eclittiche → equatoriali
        double x = C(bet) * C(lam), y = C(eps) * C(bet) * S(lam) - S(eps) * S(bet), z = S(eps) * C(bet) * S(lam) + C(eps) * S(bet);
        double ra = Math.Atan2(y, x) * 180 / Math.PI, dec = Math.Asin(z) * 180 / Math.PI;
        return ((ra + 360) % 360, dec, par);
    }

    /// <summary>Azimut (da nord, verso est) ed elevazione di un oggetto di coordinate equatoriali, senza parallasse.</summary>
    public static (double Az, double El) Horizontal(double raDeg, double decDeg, double lat, double lon, DateTime utc)
    {
        double ha = Gmst(utc) + lon - raDeg;
        double el = Math.Asin(S(lat) * S(decDeg) + C(lat) * C(decDeg) * C(ha)) * 180 / Math.PI;
        double az = Math.Atan2(-S(ha) * C(decDeg), S(decDeg) * C(lat) - C(decDeg) * S(lat) * C(ha)) * 180 / Math.PI;
        return ((az + 360) % 360, el);
    }

    /// <summary>Azimut ed elevazione topocentrica della Luna (gradi).</summary>
    public static (double Az, double El) Position(double lat, double lon, DateTime utc)
    {
        var (ra, dec, par) = Equatorial(utc);
        var (az, el) = Horizontal(ra, dec, lat, lon, utc);
        return (az, el - par * Math.Cos(R(el)));      // parallasse: la Luna vista dalla superficie è più bassa
    }

    /// <summary>Elevazione topocentrica della Luna in gradi (come in LIVETROPOVHF).</summary>
    public static double Elevation(double lat, double lon, DateTime utc) => Position(lat, lon, utc).El;

    /// <summary>Luna sopra l'orizzonte (oltre minEl) a entrambi i capi: un collegamento via Luna è possibile.</summary>
    public static bool Common(double latA, double lonA, double latB, double lonB, DateTime utc, double minEl = 0) =>
        Elevation(latA, lonA, utc) > minEl && Elevation(latB, lonB, utc) > minEl;

    /// <summary>
    /// Finestre EME comuni nelle prossime <paramref name="hours"/> ore: Luna oltre <paramref name="minEl"/> gradi a
    /// entrambe le stazioni (passo 5 minuti).
    /// </summary>
    public static List<EmeWindow> Windows(double latA, double lonA, double latB, double lonB, DateTime fromUtc, double hours = 48, double minEl = 5, int stepMin = 5)
    {
        var res = new List<EmeWindow>();
        DateTime? start = null; double maxA = -90, maxB = -90;
        var end = fromUtc.AddHours(hours);
        for (var t = fromUtc; t <= end; t = t.AddMinutes(stepMin))
        {
            double a = Elevation(latA, lonA, t), b = Elevation(latB, lonB, t);
            bool on = a > minEl && b > minEl;
            if (on)
            {
                start ??= t;
                maxA = Math.Max(maxA, a); maxB = Math.Max(maxB, b);
            }
            if ((!on || t.AddMinutes(stepMin) > end) && start != null)
            {
                res.Add(new EmeWindow(start.Value, t, maxA, maxB));
                start = null; maxA = maxB = -90;
            }
        }
        return res;
    }
}

/// <summary>Finestra EME: inizio e fine (UTC) ed elevazione massima della Luna alle due stazioni.</summary>
public sealed record EmeWindow(DateTime StartUtc, DateTime EndUtc, double MaxElA, double MaxElB)
{
    public TimeSpan Length => EndUtc - StartUtc;
}
