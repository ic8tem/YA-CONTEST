// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

/// <summary>robots.txt (RFC 9309): cosa un sito lascia leggere ai programmi. Vale il gruppo col nostro nome, altrimenti «*»; fra le regole vince la più
/// lunga, e a parità «Allow».</summary>
public sealed class RobotsTxt
{
    readonly List<(bool Allow, string Path)> _rules = new();
    /// <summary>Secondi fra una pagina e l'altra chiesti dal sito; null = non lo dice.</summary>
    public double? CrawlDelay { get; private set; }

    public static RobotsTxt Parse(string text, string agent)
    {
        var mine = new RobotsTxt(); var all = new RobotsTxt(); bool found = false;
        var now = new List<RobotsTxt>(); bool names = false;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Split('#')[0]; int i = line.IndexOf(':');
            if (i < 0) continue;
            string k = line[..i].Trim().TrimStart('\uFEFF').ToLowerInvariant(), v = line[(i + 1)..].Trim();
            if (k == "user-agent")
            {
                if (!names) now.Clear();   // comincia un altro gruppo
                names = true;
                if (v == "*") now.Add(all);
                else if (v.Length > 0 && v.Split('/')[0].Equals(agent, StringComparison.OrdinalIgnoreCase)) { now.Add(mine); found = true; }
                continue;
            }
            if (k is not ("allow" or "disallow" or "crawl-delay")) continue;
            names = false;
            foreach (var g in now)
                if (k == "crawl-delay") { if (double.TryParse(v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s) && s >= 0) g.CrawlDelay = s; }
                else if (v.Length > 0) g._rules.Add((k == "allow", v));
        }
        return found ? mine : all;
    }

    /// <param name="pathAndQuery">Parte dell'indirizzo dopo il nome del sito, con la barra davanti.</param>
    public bool Allows(string pathAndQuery)
    {
        var best = (Len: -1, Allow: true);
        foreach (var (allow, path) in _rules)
        {
            var rx = "^" + Regex.Escape(path.TrimEnd('$')).Replace("\\*", ".*") + (path.EndsWith('$') ? "$" : "");
            if ((path.Length > best.Len || path.Length == best.Len && allow) && Regex.IsMatch(pathAndQuery, rx, RegexOptions.Singleline)) best = (path.Length, allow);
        }
        return best.Allow;
    }
}
