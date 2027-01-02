// YA-CONTEST — GPL-3.0-or-later
// Finestre di aircraft scatter fra me e una stazione DX: per ogni aereo si prolunga la rotta in linea retta
// (grande cerchio) per 15 minuti e si cercano gli istanti in cui l'aereo è sopra l'orizzonte radio di entrambi,
// vicino al percorso (corridoio) e fra i due capi. Stessa idea di NBMODES-IC8TEM (NbmAircraft::windows, GPL-3),
// riscritta in C#; la visibilità sul terreno (DEM) si aggiunge con <see cref="ScatterOptions.LineOfSight"/>.
namespace YaContest.Vhf.Air;

public readonly record struct GeoPoint(double Lat, double Lon);

public static class Geo
{
    public const double R = 6371.0;
    const double Rad = Math.PI / 180;

    public static GeoPoint FromLocator(string loc) { var (lon, lat) = YaContest.Core.Geo.Locator.Center(loc); return new(lat, lon); }

    public static double Km(GeoPoint a, GeoPoint b)
    {
        double p1 = a.Lat * Rad, p2 = b.Lat * Rad, dp = p2 - p1, dl = (b.Lon - a.Lon) * Rad;
        var h = Math.Sin(dp / 2) * Math.Sin(dp / 2) + Math.Cos(p1) * Math.Cos(p2) * Math.Sin(dl / 2) * Math.Sin(dl / 2);
        return 2 * R * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    public static double Bearing(GeoPoint a, GeoPoint b)
    {
        double p1 = a.Lat * Rad, p2 = b.Lat * Rad, dl = (b.Lon - a.Lon) * Rad;
        var y = Math.Sin(dl) * Math.Cos(p2);
        var x = Math.Cos(p1) * Math.Sin(p2) - Math.Sin(p1) * Math.Cos(p2) * Math.Cos(dl);
        return (Math.Atan2(y, x) / Rad + 360) % 360;
    }

    public static GeoPoint Destination(GeoPoint a, double bearingDeg, double km)
    {
        double d = km / R, b = bearingDeg * Rad, p1 = a.Lat * Rad, l1 = a.Lon * Rad;
        var p2 = Math.Asin(Math.Sin(p1) * Math.Cos(d) + Math.Cos(p1) * Math.Sin(d) * Math.Cos(b));
        var l2 = l1 + Math.Atan2(Math.Sin(b) * Math.Sin(d) * Math.Cos(p1), Math.Cos(d) - Math.Sin(p1) * Math.Sin(p2));
        return new(p2 / Rad, ((l2 / Rad) + 540) % 360 - 180);
    }

    /// <summary>Distanza (km, con segno) di P dal grande cerchio A→B, e distanza lungo il percorso dal punto A.</summary>
    public static (double Cross, double Along) Track(GeoPoint a, GeoPoint b, GeoPoint p)
    {
        var d13 = Km(a, p) / R;
        var t13 = Bearing(a, p) * Rad; var t12 = Bearing(a, b) * Rad;
        var xt = Math.Asin(Math.Clamp(Math.Sin(d13) * Math.Sin(t13 - t12), -1, 1));
        var at = Math.Acos(Math.Clamp(Math.Cos(d13) / Math.Cos(xt), -1, 1));
        if (Math.Cos(t13 - t12) < 0) at = -at;
        return (xt * R, at * R);
    }

    /// <summary>Orizzonte radio (km) di un punto a quota h (m) con raggio terrestre equivalente k·R.</summary>
    public static double Horizon(double hM, double k = 4.0 / 3) => Math.Sqrt(2 * R * k * Math.Max(0, hM) / 1000.0);

    /// <summary>Elevazione apparente (gradi) di un oggetto a quota h2 visto da quota h1 a distanza d (km), con curvatura e rifrazione.</summary>
    public static double Elevation(double h1M, double h2M, double dKm, double k = 4.0 / 3)
    {
        if (dKm < 0.01) return 90;
        var re = R * k;
        return Math.Atan(((h2M - h1M) / 1000.0) / dKm - dKm / (2 * re)) / Rad;
    }
}

public sealed class ScatterOptions
{
    public double CorridorKm { get; set; } = 25;
    public double MinAltM { get; set; } = 1500;        // circa 5000 ft
    public double MinSpeedMs { get; set; } = 31;       // circa 60 nodi
    public int HorizonSeconds { get; set; } = 900;      // 15 minuti di previsione
    public int StepSeconds { get; set; } = 5;
    public double K { get; set; } = 4.0 / 3;
    public double MyAntM { get; set; } = 10;
    public double DxAntM { get; set; } = 10;
    /// <summary>Facoltativo: visibilità sul terreno (stazione, aereo, quota aereo m) → true se libero. Senza, terra liscia.</summary>
    public Func<GeoPoint, GeoPoint, double, bool>? LineOfSight { get; set; }
}

/// <summary>Finestra di scatter: inizio e fine (UTC), punto migliore (minima distanza dal percorso), elevazioni dai due capi.</summary>
public sealed record ScatterWindow(Aircraft Plane, DateTime StartUtc, DateTime EndUtc, double CrossKm, double AlongKm, double MyElev, double DxElev, double AltM)
{
    public int Seconds => (int)(EndUtc - StartUtc).TotalSeconds;
    public bool Now(DateTime nowUtc) => StartUtc <= nowUtc && EndUtc >= nowUtc;
}

public static class Scatter
{
    public static List<ScatterWindow> Windows(GeoPoint me, GeoPoint dx, IEnumerable<Aircraft> planes, DateTime nowUtc, ScatterOptions? o = null)
    {
        o ??= new ScatterOptions();
        var path = Geo.Km(me, dx);
        var mid = Geo.Destination(me, Geo.Bearing(me, dx), path / 2);
        var res = new List<ScatterWindow>();
        foreach (var p in planes)
        {
            if (p.AltM < o.MinAltM || p.SpeedMs < o.MinSpeedMs) continue;
            var hor = Geo.Horizon(p.AltM, o.K);
            // prefiltro: in 15 minuti l'aereo non può arrivare a portata se è troppo lontano dal punto medio
            var reach = p.SpeedMs * o.HorizonSeconds / 1000.0;
            var age = Math.Max(0, (nowUtc - p.SeenUtc).TotalSeconds);
            if (Geo.Km(mid, new GeoPoint(p.Lat, p.Lon)) > path / 2 + hor + reach + p.SpeedMs * age / 1000.0) continue;
            DateTime? start = null; DateTime last = default;
            double bestX = double.MaxValue, bestA = 0, bestMy = 0, bestDx = 0;
            bool losOk = true; int losAt = -1;   // terreno controllato ogni 10 s: fra un controllo e l'altro vale l'ultimo esito
            void Close() { res.Add(new ScatterWindow(p, start!.Value, last, bestX, bestA, bestMy, bestDx, p.AltM)); start = null; bestX = double.MaxValue; }
            for (int t = 0; t <= o.HorizonSeconds; t += o.StepSeconds)
            {
                var pos = Geo.Destination(new GeoPoint(p.Lat, p.Lon), p.Track, p.SpeedMs * (t + age) / 1000.0);
                double dMe = Geo.Km(me, pos), dDx = Geo.Km(dx, pos);
                var (cross, along) = Geo.Track(me, dx, pos);
                bool ok = dMe < hor + Geo.Horizon(o.MyAntM, o.K) && dDx < hor + Geo.Horizon(o.DxAntM, o.K)
                          && Math.Abs(cross) < o.CorridorKm && along >= 0 && along <= path;
                if (ok && o.LineOfSight != null)
                {
                    if (losAt < 0 || t - losAt >= 10) { losOk = o.LineOfSight(me, pos, p.AltM) && o.LineOfSight(dx, pos, p.AltM); losAt = t; }
                    ok = losOk;
                }
                var at = nowUtc.AddSeconds(t);
                if (ok)
                {
                    start ??= at; last = at;
                    if (Math.Abs(cross) < bestX) { bestX = Math.Abs(cross); bestA = along; bestMy = Geo.Elevation(o.MyAntM, p.AltM, dMe, o.K); bestDx = Geo.Elevation(o.DxAntM, p.AltM, dDx, o.K); }
                }
                else if (start != null) Close();   // con il terreno un aereo può sparire e ricomparire: più finestre
            }
            if (start != null) Close();
        }
        return res.OrderBy(w => w.StartUtc).ThenBy(w => w.CrossKm).ToList();
    }

    /// <summary>Riquadro (sud, ovest, nord, est) che contiene il percorso allargato, per chiedere gli aerei alle fonti.</summary>
    public static (double S, double W, double N, double E) Box(GeoPoint a, GeoPoint b, double padLat = 1.5, double padLon = 2.0) =>
        (Math.Max(-90, Math.Min(a.Lat, b.Lat) - padLat), Math.Max(-180, Math.Min(a.Lon, b.Lon) - padLon),
         Math.Min(90, Math.Max(a.Lat, b.Lat) + padLat), Math.Min(180, Math.Max(a.Lon, b.Lon) + padLon));

    /// <summary>Testo pronto per la chat (l'operatore lo rilegge e lo invia: nulla parte da solo).</summary>
    public static string KstText(ScatterWindow w, string band) =>
        $"AS {w.StartUtc:HH:mm}z {w.Seconds}s {w.Plane.Label} FL{w.AltM / 0.3048 / 100:000} {BandMHz(band)}";

    /// <summary>La stessa cosa con i dati di AirScout.</summary>
    public static string KstText(AsPlane p, string band, DateTime now) =>
        $"AS {(p.Minutes > 0 ? now.AddMinutes(p.Minutes) : now):HH:mm}z {p.Flight} pot {p.Potential} {BandMHz(band)}";

    /// <summary>L'aereo migliore di AirScout adesso, per l'elenco utenti (da proporre: <see cref="AsChoice.Best"/>): il potenziale più alto, poi il più vicino nel tempo. Null se nessuno serve.</summary>
    public static AsPlane? Best(AsNearest? n) => n?.Planes.Where(p => p.Potential > 0).OrderByDescending(p => p.Potential).ThenBy(p => p.Minutes).FirstOrDefault();

    /// <summary>La banda come la si scrive in chat: 144, non «2».</summary>
    public static string BandMHz(string band) => band switch
    {
        "6" => "50", "4" => "70", "2" => "144", "70cm" => "432", "23cm" => "1296", "13cm" => "2320", "9cm" => "3400", "6cm" => "5760", "3cm" => "10368", _ => band,
    };
}
