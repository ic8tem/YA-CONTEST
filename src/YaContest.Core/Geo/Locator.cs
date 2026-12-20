// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;

namespace YaContest.Core.Geo;

/// <summary>Locatore Maidenhead (WW Locator): validazione, centro, distanza e azimut.</summary>
public static class Locator
{
    static readonly Regex Rx = new(@"^[A-R]{2}[0-9]{2}([A-X]{2}([0-9]{2})?)?$", RegexOptions.Compiled);

    public static bool IsValid(string? loc) => loc != null && Rx.IsMatch(loc.Trim().ToUpperInvariant());

    /// <summary>Centro del quadrato indicato (2, 4, 6 o 8 caratteri). Restituisce (lon, lat) in gradi.</summary>
    public static (double Lon, double Lat) Center(string loc)
    {
        loc = loc.Trim().ToUpperInvariant();
        if (!IsValid(loc)) throw new ArgumentException($"Locatore non valido: {loc}");
        double lon = (loc[0] - 'A') * 20 - 180, lat = (loc[1] - 'A') * 10 - 90;
        double w = 20, h = 10;
        lon += (loc[2] - '0') * 2; lat += loc[3] - '0'; w = 2; h = 1;
        if (loc.Length >= 6)
        {
            lon += (loc[4] - 'A') * (2.0 / 24); lat += (loc[5] - 'A') * (1.0 / 24); w = 2.0 / 24; h = 1.0 / 24;
            if (loc.Length >= 8) { lon += (loc[6] - '0') * (w / 10); lat += (loc[7] - '0') * (h / 10); w /= 10; h /= 10; }
        }
        return (lon + w / 2, lat + h / 2);
    }

    /// <summary>Locatore a 6 caratteri del punto indicato.</summary>
    public static string FromLonLat(double lon, double lat)
    {
        lon += 180; lat += 90;
        var c = new char[6];
        c[0] = (char)('A' + (int)(lon / 20)); c[1] = (char)('A' + (int)(lat / 10));
        c[2] = (char)('0' + (int)(lon % 20 / 2)); c[3] = (char)('0' + (int)(lat % 10));
        c[4] = (char)('A' + (int)(lon % 2 * 12)); c[5] = (char)('A' + (int)(lat % 1 * 24));
        return new string(c);
    }

    /// <summary>
    /// Distanza come la calcolano i robot IARU Regione 1: formula sferica sui centri dei quadrati,
    /// 111,2 km per grado, troncata all'intero e +1 (VHF Handbook 11.01, §9.10.1). Si usa il centro del quadrato a
    /// 6 caratteri anche se il locatore ne ha 8.
    /// </summary>
    public static int IaruKm(string a, string b)
    {
        a = a.Length > 6 ? a[..6] : a; b = b.Length > 6 ? b[..6] : b;
        var (lo1, la1) = Center(a); var (lo2, la2) = Center(b);
        double deg = Rad2Deg(Math.Acos(Math.Clamp(
            Math.Sin(Deg2Rad(la1)) * Math.Sin(Deg2Rad(la2)) +
            Math.Cos(Deg2Rad(la1)) * Math.Cos(Deg2Rad(la2)) * Math.Cos(Deg2Rad(lo2 - lo1)), -1, 1)));
        return (int)Math.Floor(deg * 111.2) + 1;
    }

    /// <summary>Distanza in km (vera, non arrotondata) tra due locatori.</summary>
    public static double Km(string a, string b)
    {
        var (lo1, la1) = Center(a); var (lo2, la2) = Center(b);
        return GreatCircleKm(la1, lo1, la2, lo2);
    }

    public static double GreatCircleKm(double lat1, double lon1, double lat2, double lon2)
    {
        double deg = Rad2Deg(Math.Acos(Math.Clamp(
            Math.Sin(Deg2Rad(lat1)) * Math.Sin(Deg2Rad(lat2)) +
            Math.Cos(Deg2Rad(lat1)) * Math.Cos(Deg2Rad(lat2)) * Math.Cos(Deg2Rad(lon2 - lon1)), -1, 1)));
        return deg * 111.2;
    }

    /// <summary>Azimut iniziale (gradi 0–359) da a verso b.</summary>
    public static int Azimuth(string a, string b)
    {
        var (lo1, la1) = Center(a); var (lo2, la2) = Center(b);
        return AzimuthDeg(la1, lo1, la2, lo2);
    }

    public static int AzimuthDeg(double lat1, double lon1, double lat2, double lon2)
    {
        double p1 = Deg2Rad(lat1), p2 = Deg2Rad(lat2), dl = Deg2Rad(lon2 - lon1);
        double y = Math.Sin(dl) * Math.Cos(p2), x = Math.Cos(p1) * Math.Sin(p2) - Math.Sin(p1) * Math.Cos(p2) * Math.Cos(dl);
        return (int)Math.Round((Rad2Deg(Math.Atan2(y, x)) + 360) % 360) % 360;
    }

    static double Deg2Rad(double d) => d * Math.PI / 180;
    static double Rad2Deg(double r) => r * 180 / Math.PI;
}
