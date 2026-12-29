// YA-CONTEST — GPL-3.0-or-later
// Sciami meteorici principali per il meteor scatter: data del massimo calcolata ogni anno dalla longitudine solare,
// posizione del radiante vista dal punto medio del collegamento, ore migliori.
// Valori (longitudine solare del massimo, radiante, velocità, ZHR) dalla "Working List of Visual Meteor Showers" e dal
// Meteor Shower Calendar dell'International Meteor Organization (IMO, https://www.imo.net/resources/calendar/);
// per gli sciami diurni (Arietidi, zeta Perseidi) i valori sono quelli radio dello stesso calendario.
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

/// <summary>Uno sciame: codice IMO, nome, periodo di attività (mese/giorno), longitudine solare del massimo, radiante, velocità, ZHR.</summary>
public sealed record MeteorShower(string Code, string Name, (int M, int D) From, (int M, int D) To, double SolarLongitude,
    double RaDeg, double DecDeg, double VKms, int Zhr, bool Daytime = false)
{
    /// <summary>Ora del massimo nell'anno indicato (quando il Sole raggiunge la longitudine del massimo).</summary>
    public DateTime PeakUtc(int year) => MeteorCalendar.WhenSolarLongitude(SolarLongitude, year);

    public bool ActiveOn(DateTime utc)
    {
        int d = utc.Month * 100 + utc.Day, a = From.M * 100 + From.D, b = To.M * 100 + To.D;
        return a <= b ? d >= a && d <= b : d >= a || d <= b;   // a cavallo di capodanno (Quadrantidi)
    }
}

/// <summary>Ora UTC con la posizione del radiante e la stima del meteor scatter.</summary>
public sealed record MsHour(DateTime Utc, double RadiantAz, double RadiantEl, double Score, string Side);

public static class MeteorCalendar
{
    public const string Source = "IMO — International Meteor Organization, Meteor Shower Calendar e Working List of Visual Meteor Showers (imo.net)";

    public static readonly MeteorShower[] Showers =
    {
        new("QUA", "Quadrantidi",          (12, 28), (1, 12), 283.15, 230, +49, 41, 80),
        new("LYR", "Liridi",               (4, 14),  (4, 30), 32.32,  271, +34, 49, 18),
        new("ETA", "Eta Aquaridi",         (4, 19),  (5, 28), 45.5,   338, -1,  66, 50),
        new("ARI", "Arietidi (diurne)",    (5, 14),  (6, 24), 76.6,   44,  +24, 38, 30, Daytime: true),
        new("ZPE", "Zeta Perseidi (diurne)", (5, 20), (7, 5), 78.6,   62,  +23, 29, 20, Daytime: true),
        new("SDA", "Delta Aquaridi Sud",   (7, 12),  (8, 23), 127.0,  340, -16, 41, 25),
        new("PER", "Perseidi",             (7, 17),  (8, 24), 140.0,  48,  +58, 59, 100),
        new("DRA", "Draconidi",            (10, 6),  (10, 10), 195.4, 262, +54, 20, 10),
        new("ORI", "Orionidi",             (10, 2),  (11, 7), 208.0,  95,  +16, 66, 20),
        new("LEO", "Leonidi",              (11, 6),  (11, 30), 235.27, 152, +22, 70, 15),
        new("GEM", "Geminidi",             (12, 4),  (12, 20), 262.2, 112, +33, 35, 150),
        new("URS", "Ursidi",               (12, 17), (12, 26), 270.7, 217, +76, 33, 10),
    };

    static double R(double d) => d * Math.PI / 180;

    /// <summary>Longitudine apparente del Sole (gradi, formula a bassa precisione dell'Astronomical Almanac, ±0,01°).</summary>
    public static double SolarLongitude(DateTime utc)
    {
        double n = Moon.DaysJ2000(utc);
        double L = 280.460 + 0.9856474 * n, g = R(357.528 + 0.9856003 * n);
        double lam = L + 1.915 * Math.Sin(g) + 0.020 * Math.Sin(2 * g);
        lam %= 360; return lam < 0 ? lam + 360 : lam;
    }

    /// <summary>Istante dell'anno in cui il Sole raggiunge la longitudine indicata (precisione di qualche minuto).</summary>
    public static DateTime WhenSolarLongitude(double lon, int year)
    {
        // il Sole avanza di circa 0,9856°/giorno; 0° (equinozio) verso il 20 marzo
        var t = new DateTime(year, 3, 20, 12, 0, 0, DateTimeKind.Utc).AddDays(((lon % 360) + 360) % 360 / 0.98564736);
        for (int i = 0; i < 6; i++)
        {
            double diff = ((lon - SolarLongitude(t)) % 360 + 540) % 360 - 180;
            t = t.AddDays(diff / 0.98564736);
        }
        // gennaio può cadere nell'anno dopo: si riporta nell'anno chiesto
        if (t.Year > year) t = WhenSolarLongitudeNear(lon, new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        if (t.Year < year) t = WhenSolarLongitudeNear(lon, new DateTime(year, 12, 31, 0, 0, 0, DateTimeKind.Utc));
        return t;
    }

    static DateTime WhenSolarLongitudeNear(double lon, DateTime t)
    {
        for (int i = 0; i < 8; i++)
        {
            double diff = ((lon - SolarLongitude(t)) % 360 + 540) % 360 - 180;
            t = t.AddDays(diff / 0.98564736);
        }
        return t;
    }

    /// <summary>Prossimi massimi da <paramref name="fromUtc"/> (anche quello in corso fino a 2 giorni dopo).</summary>
    public static List<(MeteorShower Shower, DateTime PeakUtc)> Upcoming(DateTime fromUtc, int count = 12)
    {
        var l = new List<(MeteorShower, DateTime)>();
        foreach (var s in Showers)
            foreach (var y in new[] { fromUtc.Year - 1, fromUtc.Year, fromUtc.Year + 1 })
            {
                var p = s.PeakUtc(y);
                if (p >= fromUtc.AddDays(-2)) { l.Add((s, p)); break; }
            }
        return l.OrderBy(x => x.Item2).Take(count).ToList();
    }

    /// <summary>
    /// Meteor scatter ora per ora (24 h da <paramref name="fromUtc"/>) sul collegamento a–b con uno sciame. Il radiante si
    /// guarda dal punto medio. Modello semplificato: niente meteore con il radiante sotto l'orizzonte; resa massima con
    /// il radiante a media altezza (sin 2·elevazione) e di lato rispetto al percorso (le scie parallele al percorso
    /// riflettono poco); per scala lo ZHR. Il lato (destra/sinistra guardando il corrispondente) dice da che parte
    /// spostare di qualche grado l'antenna verso il "punto caldo".
    /// </summary>
    public static List<MsHour> Hours(MeteorShower s, GeoPoint a, GeoPoint b, DateTime fromUtc, int hours = 24)
    {
        var mid = Geo.Destination(a, Geo.Bearing(a, b), Geo.Km(a, b) / 2);
        double pathAz = Geo.Bearing(mid, b);
        var res = new List<MsHour>();
        var t0 = new DateTime(fromUtc.Year, fromUtc.Month, fromUtc.Day, fromUtc.Hour, 0, 0, DateTimeKind.Utc);
        for (int h = 0; h < hours; h++)
        {
            var t = t0.AddHours(h).AddMinutes(30);
            var (az, el) = Moon.Horizontal(s.RaDeg, s.DecDeg, mid.Lat, mid.Lon, t);
            double off = ((az - pathAz) % 360 + 540) % 360 - 180;     // −180…180: positivo = a destra
            // radiante alto: scie quasi verticali, meno favorevoli ma non nulle (minimo 0,2)
            double score = el <= 0 ? 0 : s.Zhr * Math.Max(Math.Sin(R(2 * el)), el >= 45 ? 0.2 : 0) * (0.25 + 0.75 * Math.Abs(Math.Sin(R(off))));
            res.Add(new MsHour(t0.AddHours(h), az, el, Math.Round(score, 1), el <= 0 ? "" : off >= 0 ? "destra" : "sinistra"));
        }
        return res;
    }
}
