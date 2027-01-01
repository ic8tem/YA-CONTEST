// YA-CONTEST — GPL-3.0-or-later
// Quadratini a sei caratteri con più stazioni intorno alla mia, dalla banca dati dei locatori del robot IARU
// (iaru.oevsv.at, vhf.csv: le stesse stazioni del file vhf.dtb), con la città più vicina: servono a dare un nome alle
// direzioni e a costruire il giro d'ascolto.
using YaContest.Core.Geo;
using YaContest.Vhf.Air;

namespace YaContest.Vhf.Tools;

/// <summary>Quadratino: stazioni note, direzione e distanza da me, città vicina ("" se lontana da tutte).</summary>
public sealed record SquareInfo(string Loc, int Count, double Az, int Km, string City);

/// <summary>Quadratini vicini messi insieme: nome (città o quadrato), stazioni in tutto, i quadratini dal più popolato.</summary>
public sealed record SquareGroup(string Name, int Total, List<SquareInfo> Squares);

public static class PopularSquares
{
    /// <summary>
    /// Stazioni per quadratino dal file del robot («nominativo;locatore»). Chi ha trasmesso da più posti conta in ognuno: in gara
    /// si esce spesso in portatile. Le righe ripetute, senza nominativo o con quattro caratteri non contano.
    /// </summary>
    public static Dictionary<string, int> Count(string csv)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal); var d = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var raw in csv.Split('\n'))
        {
            var f = raw.Split(';'); if (f.Length < 2) continue;
            string call = f[0].Trim(' ', '"', '\r').ToUpperInvariant(), loc = f[1].Trim(' ', '"', '\r').ToUpperInvariant();
            if (call.Length < 3 || loc.Length < 6 || !Locator.IsValid(loc[..6]) || !seen.Add(call + ";" + loc[..6])) continue;
            var k = loc[..6]; d[k] = d.TryGetValue(k, out var n) ? n + 1 : 1;
        }
        return d;
    }

    /// <summary>I quadratini entro <paramref name="maxKm"/> dal mio locatore, dal più popolato.</summary>
    public static List<SquareInfo> Around(IReadOnlyDictionary<string, int> counts, string myLoc, int maxKm, int minCount = 3)
    {
        var (mlon, mlat) = Locator.Center(myLoc);
        var l = new List<SquareInfo>();
        foreach (var (loc, n) in counts)
        {
            if (n < minCount || !Locator.IsValid(loc)) continue;
            int km = Locator.IaruKm(myLoc, loc);
            if (km < 5 || km > maxKm) continue;
            var (lon, lat) = Locator.Center(loc);
            l.Add(new SquareInfo(loc, n, Locator.AzimuthDeg(mlat, mlon, lat, lon), km, Cities.Near(lat, lon)));
        }
        return l.OrderByDescending(s => s.Count).ThenBy(s => s.Km).ToList();
    }

    /// <summary>Le zone più popolate dentro il lobo, una per città (o per quadrato, lontano dalle città).</summary>
    public static List<SquareGroup> InBeam(IEnumerable<SquareInfo> squares, double az, double beam, int count = 3) =>
        squares.Where(s => BeamLobe.InLobe(s.Az, az, beam)).GroupBy(s => s.City.Length > 0 ? s.City : s.Loc[..4])
            .Select(g => new SquareGroup(g.Key, g.Sum(s => s.Count), g.ToList())).OrderByDescending(g => g.Total).Take(count).ToList();

    /// <summary>«Roma JN61FU 23, JN61GV 23 · Livorno JN53DN 31».</summary>
    public static string Text(IEnumerable<SquareGroup> groups, int each = 2) => string.Join(" · ", groups.Select(g =>
        (g.Squares[0].City.Length > 0 ? g.Name + " " : "") + string.Join(", ", g.Squares.Take(each).Select(s => s.Loc + " " + s.Count))));

    /// <summary>Tutti i quadrati intorno, dal più popolato, ognuno coi suoi quadratini.</summary>
    public static List<SquareGroup> ByField(IEnumerable<SquareInfo> squares) => squares.GroupBy(s => s.Loc[..4])
        .Select(g => new SquareGroup(g.Key, g.Sum(s => s.Count), g.ToList())).OrderByDescending(g => g.Total).ToList();

    /// <summary>
    /// Le direzioni con più stazioni, distanti almeno un lobo fra loro, in ordine di bussola: a ogni scelta conta la somma
    /// delle stazioni dentro il lobo.
    /// </summary>
    public static List<int> Directions(IReadOnlyList<SquareInfo> squares, double beam, int count = 8)
    {
        var sum = new double[360];
        int half = (int)Math.Floor(beam / 2);
        foreach (var s in squares)
            for (int d = -half; d <= half; d++) sum[(((int)Math.Round(s.Az) + d) % 360 + 360) % 360] += s.Count * (1 - 0.3 * Math.Abs(d) / Math.Max(1, beam / 2));
        int step = beam < 12 ? 1 : 5;
        var res = new List<int>();
        foreach (var a in Enumerable.Range(0, 360 / step).Select(i => i * step).Where(a => sum[a] > 0).OrderByDescending(a => sum[a]).ThenBy(a => a))
        {
            if (res.Any(x => BeamLobe.AngleDiff(x, a) < beam)) continue;
            res.Add(a); if (res.Count >= count) break;
        }
        res.Sort(); return res;
    }
}
