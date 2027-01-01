// YA-CONTEST — GPL-3.0-or-later
// Un posto solo nella band map per stazione, banda e modo: vale l'ultimo spot. Se parla della stessa frequenza resta quella più precisa.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Uno spot da confrontare: Mode come nella band map ("CW", "PH", "DG", "RTTY"…, "" = non si sa); Source da dove viene;
/// Fixed = non si sposta (beacon, segni messi dal programma); Unsure = nominativo letto con incertezza da uno skimmer.</summary>
public readonly record struct SpotPlace(double FreqKHz, string Mode, DateTime Time, SpotSource Source, bool Fixed = false, bool Unsure = false);

public static class OneSpot
{
    /// <summary>Entro questa distanza due spot parlano della stessa frequenza.</summary>
    public const double SameKHz = 1;
    /// <summary>Uno spot più vecchio di così rispetto a quello che c'è non sposta la stazione (i nodi mandano solo ore e minuti, e non hanno tutti l'ora giusta).</summary>
    public static readonly TimeSpan Late = TimeSpan.FromMinutes(3);

    /// <summary>
    /// Spot nuovo della stessa stazione di quelli in <paramref name="old"/>: quali togliere (indici), se metterlo e a che frequenza.
    /// I beacon e i segni fissi non si toccano: sostituiscono solo lo spot sulla loro frequenza.
    /// </summary>
    public static (bool Add, double FreqKHz, List<int> Remove) Merge(IReadOnlyList<SpotPlace> old, SpotPlace s)
    {
        var remove = new List<int>();
        double f = s.FreqKHz; int best = Precision(s);
        for (int i = 0; i < old.Count; i++)
        {
            var o = old[i];
            if (Math.Abs(o.FreqKHz - s.FreqKHz) < SameKHz)
            {
                remove.Add(i);
                // lo skimmer RTTY dà il mark, gli altri spesso la frequenza letta sulla radio: non si scambiano
                bool mark = o.Mode == "RTTY" && (o.Source == SpotSource.Skimmer) != (s.Source == SpotSource.Skimmer);
                if (!o.Fixed && !s.Fixed && !mark && SameMode(o.Mode, s.Mode) && Precision(o) is var p && p > best) { best = p; f = o.FreqKHz; }
                continue;
            }
            if (o.Fixed || s.Fixed || Band.FromKHz(o.FreqKHz)?.Name != Band.FromKHz(s.FreqKHz)?.Name || !SameMode(o.Mode, s.Mode)) continue;
            if (o.Time - s.Time > Late || s.Unsure && !o.Unsure) return (false, s.FreqKHz, new());
            remove.Add(i);
        }
        return (true, f, remove);
    }

    /// <summary>CW, fonia e digitali sono posti diversi; un modo che non si sa vale per tutti quelli possibili.</summary>
    static bool SameMode(string a, string b)
    {
        static int G(string m) => m switch { "CW" => 0, "PH" => 1, "DG" => 3, "" => 4, _ => 2 };
        int x = G(a), y = G(b);
        return x == y || x == 4 || y == 4 || x == 3 && y != 1 || y == 3 && x != 1;
    }

    /// <summary>Skimmer di questo PC, poi RBN, poi un operatore coi decimali, poi una frequenza tonda. In fonia conta solo l'ultimo.</summary>
    static int Precision(SpotPlace s) => s.Mode == "PH" ? 0
        : s.Source == SpotSource.Skimmer ? 3 : s.Source == SpotSource.Rbn ? 2 : Math.Abs(s.FreqKHz - Math.Round(s.FreqKHz)) > 0.01 ? 1 : 0;
}
