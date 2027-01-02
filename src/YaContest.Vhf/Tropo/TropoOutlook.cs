// YA-CONTEST — GPL-3.0-or-later
// Previsione tropo "per direzione": dall'indice tropo (Hepburn/F5LEN, motore di LIVETROPOVHF) lungo il cerchio
// massimo dalla stazione verso i paesi principali, ora per ora fino a 72 h. Dice dove si apre il condotto, dove girare
// l'antenna e quali bande provare.
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tropo;

/// <summary>Direzione di riferimento: prefisso, nome e punto rappresentativo del paese (centro dell'area abitata).</summary>
public sealed record TropoTarget(string Prefix, string Name, double Lat, double Lon);

/// <summary>Indice lungo una direzione a un'ora: media e massimo sul percorso, fin dove resta aperto. Con meno di metà percorso coperto dai dati non c'è valore.</summary>
public sealed record TropoCell(DateTime ValidUtc, double Mean, double Max, double ReachKm, int Samples)
{
    public bool HasData => !double.IsNaN(Mean);
}

public sealed record TropoDirection(TropoTarget Target, double AzDeg, double Km, IReadOnlyList<TropoCell> Cells);

public static class TropoOutlook
{
    /// <summary>Indice dal quale si considera aperto il condotto (scala di Hepburn: 3 = miglioramento, 5 = forte, 8 = condotto).</summary>
    public const double OpenThreshold = 3;

    public static readonly TropoTarget[] Targets =
    {
        new("I", "Italia", 42.5, 12.5), new("IS0", "Sardegna", 40.1, 9.0), new("IT9", "Sicilia", 37.5, 14.1),
        new("9A", "Croazia", 45.3, 16.0), new("S5", "Slovenia", 46.1, 14.8), new("OE", "Austria", 47.6, 14.5),
        new("HA", "Ungheria", 47.2, 19.4), new("YU", "Serbia", 44.0, 20.9), new("OK", "Rep. Ceca", 49.8, 15.5),
        new("OM", "Slovacchia", 48.7, 19.7), new("SP", "Polonia", 52.0, 19.4), new("YO", "Romania", 45.9, 24.9),
        new("LZ", "Bulgaria", 42.7, 25.3), new("SV", "Grecia", 39.3, 22.0), new("Z3", "Macedonia del N.", 41.6, 21.7),
        new("E7", "Bosnia-Erz.", 44.0, 17.8), new("9H", "Malta", 35.9, 14.4), new("HB9", "Svizzera", 46.8, 8.2),
        new("F", "Francia", 46.6, 2.4), new("DL", "Germania", 51.0, 10.3), new("PA", "Paesi Bassi", 52.2, 5.5),
        new("ON", "Belgio", 50.6, 4.6), new("G", "Inghilterra", 52.5, -1.5), new("EA", "Spagna", 40.3, -3.7),
        new("EA6", "Baleari", 39.6, 2.9), new("CT", "Portogallo", 39.6, -8.0), new("OZ", "Danimarca", 56.0, 9.5),
        new("TA", "Turchia (europea)", 41.2, 28.0), new("CN", "Marocco", 33.5, -6.5), new("7X", "Algeria", 36.0, 3.5),
        new("3V", "Tunisia", 35.5, 10.0), new("5A", "Libia", 32.5, 15.0),
    };

    /// <summary>Distanza massima considerata (km): oltre, l'indice delle mappe non dice più molto per un QSO in tropo.</summary>
    public const double MaxKm = 2000;

    /// <summary>
    /// Indice lungo il percorso verso un punto: campioni ogni <paramref name="stepKm"/> (escluso il punto di partenza).
    /// Raggiunta = distanza fin dove la media dall'inizio resta oltre la soglia.
    /// </summary>
    public static TropoCell Along(Func<double, double, double> value, GeoPoint me, double azDeg, double km, DateTime validUtc, double stepKm = 25)
    {
        double sum = 0, max = double.NaN, reach = 0; int n = 0, all = 0, hole = 0;
        for (double d = stepKm; d <= km + 1e-6; d += stepKm)
        {
            var p = Geo.Destination(me, azDeg, d);
            var v = value(p.Lat, p.Lon);
            all++;
            if (double.IsNaN(v)) { hole++; continue; }
            sum += v; n++;
            max = double.IsNaN(max) ? v : Math.Max(max, v);
            if (hole <= 4 && sum / n >= OpenThreshold) reach = d;   // oltre 100 km senza dati non si dice più «aperto fino a»
        }
        if (n * 2 < all) return new TropoCell(validUtc, double.NaN, double.NaN, 0, n);
        return new TropoCell(validUtc, n > 0 ? sum / n : double.NaN, max, reach, n);
    }

    /// <summary>Ore di previsione da mostrare: adesso (arrotondato alle 3 h) e poi ogni <paramref name="stepH"/> fino a <paramref name="hours"/>.</summary>
    public static List<DateTime> Steps(DateTime nowUtc, int hours = 72, int stepH = 6)
    {
        var t0 = new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour / 3 * 3, 0, 0, DateTimeKind.Utc);
        var l = new List<DateTime>();
        for (int h = 0; h <= hours; h += stepH) l.Add(t0.AddHours(h));
        return l;
    }

    /// <summary>Le direzioni (paesi oltre 80 km e entro <see cref="MaxKm"/>), con l'indice per ogni ora.</summary>
    public static List<TropoDirection> Directions(Func<double, double, DateTime, double> value, GeoPoint me, IReadOnlyList<DateTime> steps, IEnumerable<TropoTarget>? targets = null)
    {
        var res = new List<TropoDirection>();
        foreach (var t in targets ?? Targets)
        {
            var p = new GeoPoint(t.Lat, t.Lon);
            var km = Geo.Km(me, p);
            if (km < 80 || km > MaxKm) continue;
            var az = Geo.Bearing(me, p);
            var cells = steps.Select(s => Along((la, lo) => value(la, lo, s), me, az, km, s)).ToList();
            res.Add(new TropoDirection(t, az, km, cells));
        }
        return res.OrderBy(d => d.AzDeg).ToList();
    }

    /// <summary>Bande consigliate per un indice (scala di Hepburn), limitate alle bande del contest se ci sono.</summary>
    public static List<string> Bands(double index, IReadOnlyCollection<string>? contestBands = null)
    {
        string[] all = double.IsNaN(index) || index < 2 ? Array.Empty<string>()
            : index < 4 ? new[] { "2" }
            : index < 6 ? new[] { "2", "70cm" }
            : index < 8 ? new[] { "2", "70cm", "23cm" }
            : new[] { "2", "70cm", "23cm", "13cm", "3cm" };
        return contestBands is { Count: > 0 } ? all.Where(b => contestBands.Contains(b, StringComparer.OrdinalIgnoreCase)).ToList() : all.ToList();
    }

    public static string BandLabel(string b) => b switch
    {
        "6" => "50", "4" => "70", "2" => "144", "1.25m" => "222", "70cm" => "432", "23cm" => "1296", "13cm" => "2320",
        "9cm" => "3400", "6cm" => "5760", "3cm" => "10368", "1.2cm" => "24048", "6mm" => "47088", "4mm" => "76032", _ => b,
    };

    /// <summary>Descrizione dell'indice: normale, miglioramento, forte, molto forte, condotto.</summary>
    public static string Describe(double v) => double.IsNaN(v) ? "nessun dato" : v < 2 ? "normale" : v < 4 ? "miglioramento" : v < 6 ? "forte" : v < 8 ? "molto forte" : "condotto";

    /// <summary>Migliore direzione e ora: (direzione, cella) con la media più alta, se oltre la soglia.</summary>
    public static (TropoDirection Dir, TropoCell Cell)? Best(IEnumerable<TropoDirection> dirs)
    {
        (TropoDirection, TropoCell)? best = null; double bv = OpenThreshold - 1e-9;
        foreach (var d in dirs)
            foreach (var c in d.Cells)
                if (c.HasData && c.Mean > bv) { bv = c.Mean; best = (d, c); }
        return best;
    }
}
