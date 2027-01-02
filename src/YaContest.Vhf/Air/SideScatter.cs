// YA-CONTEST — GPL-3.0-or-later
// Riflessi laterali e zona forte dell'aircraft scatter. Da «Aereoriflessioni VHFESUPERIORI» di IC8TEM (GPL-3.0), riscritto in C#.
//  · Zona forte: vicino alla linea fra le due stazioni l'aereo riflette in avanti e guadagna 27–33 dB, ma solo per pochi km.
//  · Riflessi laterali: se un monte chiude la linea diretta, un aereo fuori linea visto da tutti e due può bastare; tutti e
//    due puntano l'aereo, non l'altra stazione. Quanto si perde non è misurato: si danno una stima prudente e una ottimista.
namespace YaContest.Vhf.Air;

/// <summary>Stazione col suo orizzonte: quota dell'antenna sul mare (m) e, per ogni grado di azimut, l'elevazione (°) sotto cui il terreno copre.</summary>
public sealed record ScatterStation(GeoPoint P, double HeightM, double[] Horizon)
{
    public static ScatterStation Smooth(GeoPoint p, double hM, double k = 4.0 / 3) => new(p, hM, Enumerable.Repeat(SmoothHorizon(hM, k), 360).ToArray());
    /// <summary>Orizzonte (°, negativo) della terra liscia vista da <paramref name="hM"/> metri.</summary>
    public static double SmoothHorizon(double hM, double k) => -Math.Sqrt(2 * Math.Max(0, hM) / 1000 / (Geo.R * k)) * 180 / Math.PI;
    public bool Sees(GeoPoint plane, double altM, double k)
        => Geo.Elevation(HeightM, altM, Geo.Km(P, plane), k) > Horizon[(int)Math.Round(Geo.Bearing(P, plane)) % 360];
}

/// <summary>Riflesso laterale: dove puntano le due stazioni, di quanti gradi piega l'onda, perdita rispetto al riflesso in avanti (dB, null = banda senza dati).</summary>
public sealed record SideWindow(Aircraft Plane, DateTime StartUtc, DateTime EndUtc, double MyAz, double DxAz, double MyElev, double DxElev, double DeviationDeg, double? BestLossDb, double? WorstLossDb)
{
    public int Seconds => (int)(EndUtc - StartUtc).TotalSeconds;
    public bool Now(DateTime nowUtc) => StartUtc <= nowUtc && EndUtc >= nowUtc;
}

public static class SideScatter
{
    /// <summary>Sotto questa deviazione è ancora riflessione in avanti.</summary>
    public const double FromDeg = 10;

    /// <summary>Mezza larghezza (km) della zona forte in un punto a <paramref name="d1"/> e <paramref name="d2"/> km dai capi: 1,7 km a 432 MHz a metà di 650 km.</summary>
    public static double StrongHalfKm(double mhz, double d1, double d2) => d1 + d2 <= 0 || mhz <= 0 ? 0 : 1.7 * (432 / mhz) * (d1 * d2 / (d1 + d2)) / 162.5;

    /// <summary>Secondi in cui l'aereo sta nella zona forte durante una finestra.</summary>
    public static int StrongSeconds(GeoPoint me, GeoPoint dx, ScatterWindow w, double mhz) => Strong(me, dx, w, mhz).Seconds;

    /// <summary>Quando comincia la zona forte durante una finestra, e per quanti secondi ci sta l'aereo (0 = non ci passa).</summary>
    public static (DateTime StartUtc, int Seconds) Strong(GeoPoint me, GeoPoint dx, ScatterWindow w, double mhz)
    {
        double path = Geo.Km(me, dx); int n = 0; var a = w.Plane; var start = w.StartUtc;
        for (var t = w.StartUtc; t <= w.EndUtc; t = t.AddSeconds(1))
        {
            var (cross, along) = Geo.Track(me, dx, Geo.Destination(new GeoPoint(a.Lat, a.Lon), a.Track, a.SpeedMs * (t - a.SeenUtc).TotalSeconds / 1000));
            if (along > 0 && along < path && Math.Abs(cross) <= StrongHalfKm(mhz, along, path - along) && n++ == 0) start = t;
        }
        return (start, Math.Min(n, w.Seconds));
    }

    /// <summary>Di quanti gradi piega l'onda passando dall'aereo (0 = in avanti, 180 = torna indietro).</summary>
    public static double Deviation(ScatterStation me, ScatterStation dx, GeoPoint plane, double altM, double k = 4.0 / 3)
    {
        const double rad = Math.PI / 180;
        double Down(ScatterStation s) { var d = Math.Max(0.1, Geo.Km(s.P, plane)); return Math.Atan((altM - s.HeightM) / 1000 / d + d / (2 * Geo.R * k)); }
        double e1 = Down(me), e2 = Down(dx), z = (Geo.Bearing(plane, me.P) - Geo.Bearing(plane, dx.P)) * rad;
        return 180 - Math.Acos(Math.Clamp(Math.Cos(e1) * Math.Cos(e2) * Math.Cos(z) + Math.Sin(e1) * Math.Sin(e2), -1, 1)) / rad;
    }

    /// <summary>
    /// Perdita (dB, positiva) rispetto al riflesso in avanti dello stesso aereo. Ottimista: la riflessione in avanti prolungata,
    /// 20·log(deviazione/7°). Prudente: l'aereo è un bersaglio radar qualsiasi. Aree e sezioni si conoscono solo per 144, 432 e 1296 MHz.
    /// </summary>
    public static (double Best, double Worst)? Loss(double mhz, double devDeg, string type)
    {
        bool jumbo = type.StartsWith("B74", StringComparison.Ordinal);
        double area = mhz switch { >= 144 and < 149 => jumbo ? 106 : 37, >= 420 and < 451 => jumbo ? 64 : 24, >= 1240 and < 1326 => jumbo ? 20 : 6, _ => 0 };
        if (area == 0) return null;
        double l = 299.792458 / mhz, fwd = 10 * Math.Log10(4 * Math.PI * area * area / (l * l)), best = 20 * Math.Log10(Math.Max(1, devDeg / 7));
        return (best, Math.Max(best, fwd - RadarDbm2(type)));
    }

    static readonly string[] Big = { "B74", "A38", "B77", "A34", "A35", "A33", "B78", "B76", "A30", "A31", "MD11", "A124", "C17", "C5M", "K35", "IL76", "IL96" };
    static readonly string[] Small = { "C5", "C6", "C7", "C1", "C2", "E5", "E3", "LJ", "GL", "GA", "F2T", "F9", "FA", "PC", "BE", "SR2", "DA4", "H25", "P1", "P2", "P3", "PA", "EC", "A10", "A13", "AS", "B06" };
    /// <summary>Sezione radar (dBm²): 18 un grande quadrigetto, 9 un aereo di linea medio, 3 uno piccolo.</summary>
    static double RadarDbm2(string t) => Big.Any(x => t.StartsWith(x, StringComparison.Ordinal)) ? 18 : Small.Any(x => t.StartsWith(x, StringComparison.Ordinal)) ? 3 : 9;

    /// <summary>Aerei fuori linea visti da tutti e due nei prossimi 15 minuti, dal migliore: prima quelli di adesso, poi i prossimi.</summary>
    public static List<SideWindow> Windows(ScatterStation me, ScatterStation dx, IEnumerable<Aircraft> planes, DateTime nowUtc, double mhz, ScatterOptions? o = null)
    {
        o ??= new ScatterOptions();
        var res = new List<(SideWindow W, double Total)>(); var path = Geo.Km(me.P, dx.P);
        foreach (var a in planes)
        {
            if (a.AltM < o.MinAltM || a.SpeedMs < o.MinSpeedMs) continue;
            var from = new GeoPoint(a.Lat, a.Lon); double age = Math.Max(0, (nowUtc - a.SeenUtc).TotalSeconds);
            if (Geo.Km(me.P, from) + Geo.Km(dx.P, from) > path + 1000) continue;
            int start = -1, end = -1; GeoPoint at = default; double dev = 0;
            for (int t = 0; t <= o.HorizonSeconds; t += o.StepSeconds)
            {
                var pos = Geo.Destination(from, a.Track, a.SpeedMs * (t + age) / 1000);
                bool ok = me.Sees(pos, a.AltM, o.K) && dx.Sees(pos, a.AltM, o.K);
                double d = ok ? Deviation(me, dx, pos, a.AltM, o.K) : 0;
                if (ok && d >= FromDeg) { if (start < 0) { start = t; at = pos; dev = d; } end = t; if (d < dev) { dev = d; at = pos; } }
                else if (start >= 0) break;
            }
            if (start < 0 || end == start) continue;
            double d1 = Geo.Km(me.P, at), d2 = Geo.Km(dx.P, at); var loss = Loss(mhz, dev, a.Type);
            res.Add((new(a, nowUtc.AddSeconds(start), nowUtc.AddSeconds(end), Geo.Bearing(me.P, at), Geo.Bearing(dx.P, at), Geo.Elevation(me.HeightM, a.AltM, d1, o.K), Geo.Elevation(dx.HeightM, a.AltM, d2, o.K), dev, loss?.Best, loss?.Worst),
                20 * Math.Log10(Math.Max(1, d1) * Math.Max(1, d2)) + (loss?.Worst ?? 20 * Math.Log10(dev / 7))));
        }
        return res.OrderBy(r => r.W.StartUtc <= nowUtc ? 0 : 1).ThenBy(r => r.W.StartUtc <= nowUtc ? 0 : (r.W.StartUtc - nowUtc).TotalSeconds).ThenBy(r => r.Total).Select(r => r.W).ToList();
    }
}
