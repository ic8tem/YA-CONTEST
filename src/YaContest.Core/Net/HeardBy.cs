// YA-CONTEST — GPL-3.0-or-later
// «Dove mi sentono»: gli skimmer RBN che hanno sentito il mio CQ, per banda e continente, con l'intensità.
using YaContest.Core.Model;

namespace YaContest.Core.Net;

/// <param name="Continent">Continente dello skimmer; "" se non si riconosce.</param>
public sealed record HeardSpot(DateTime Utc, string Skimmer, string Country, string Continent, string Band, double FreqKHz, int Snr);

public sealed class HeardBy
{
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(15), History = TimeSpan.FromHours(3), Slot = TimeSpan.FromMinutes(15);
    readonly List<HeardSpot> _l = new();

    public bool Any => _l.Count > 0;

    public void Add(HeardSpot s) { _l.Add(s); _l.RemoveAll(x => s.Utc - x.Utc > History); }

    /// <summary>Ultima intensità di ogni skimmer nella finestra di tempo.</summary>
    public List<HeardSpot> Latest(DateTime now) =>
        _l.Where(x => x.Utc > now - Window && x.Utc <= now).GroupBy(x => (x.Skimmer, x.Band)).Select(g => g.OrderByDescending(x => x.Utc).First()).OrderByDescending(x => x.Snr).ToList();

    /// <summary>Quanti skimmer di un continente mi sentono adesso su una banda, e l'intensità mediana.</summary>
    public (int Count, int Snr) Now(string band, string cont, DateTime now)
    {
        var s = Latest(now).Where(x => x.Band == band && x.Continent == cont).Select(x => x.Snr).OrderBy(x => x).ToList();
        return s.Count == 0 ? (0, 0) : (s.Count, s[s.Count / 2]);
    }

    /// <summary>Skimmer diversi per quarto d'ora nelle ultime 3 ore, dal più vecchio.</summary>
    public int[] Trend(string band, string cont, DateTime now)
    {
        int n = (int)(History / Slot); var a = new int[n];
        for (int i = 0; i < n; i++) { var to = now - Slot * (n - i - 1); a[i] = _l.Where(x => x.Band == band && x.Continent == cont && x.Utc > to - Slot && x.Utc <= to).Select(x => x.Skimmer).Distinct().Count(); }
        return a;
    }
}
