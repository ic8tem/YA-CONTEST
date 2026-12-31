// YA-CONTEST — GPL-3.0-or-later
// Pagina del confronto fra 2–4 log.
using System.Text;
using YaContest.Core.Contest;

namespace YaContest.Core.LogCheck;

public static partial class StatsSite
{
    /// <summary>Moltiplicatori mancanti mostrati per stazione: prima quelli che hanno tutti gli altri.</summary>
    const int MissingShown = 400;

    public static string WriteCompare(string outDir, ContestDefinition def, IReadOnlyList<ComparedLog> logs, DateTime t0, SiteOptions o)
    {
        Directory.CreateDirectory(outDir); WriteAssets(outDir, o);
        var bands = BandsOf(def, logs.SelectMany(l => l.Qsos));
        bool hasMults = logs.Any(l => l.Score.Mults > 0);
        var data = new Dictionary<string, object?>
        {
            ["t"] = Texts(), ["bands"] = bands, ["t0"] = Ms(t0),
            ["cmp"] = logs.Select(l => new
            {
                name = l.Name, cat = l.Log.Category, qso = l.Score.Qsos, pts = l.Score.Points, mult = l.Score.Mults, score = l.Score.Score, only = l.OnlyHere, brk = (int)l.Breaks.TotalMinutes,
                q = bands.Select(b => l.Qsos.Count(q => q.Band == b)), m = bands.Select(b => l.Score.ByBand.Where(x => x.Band == b).Sum(x => x.Mults.Values.Sum())),
            }),
            ["cum"] = logs.Select(l => new { name = l.Name, c = l.QsosByHour }), ["cumScore"] = logs.Select(l => new { name = l.Name, c = l.ScoreByHour }),
            ["miss"] = logs.Select(l => new
            {
                name = l.Name, n = l.Missing.Count,
                r = l.Missing.Take(MissingShown).Select(m => new object[] { T(m.Mult), m.Band, string.Join(", ", m.Who.Select(w => $"{w.Log}: {w.Qso.Call} {w.Qso.TimeUtc:HH:mm}" + (m.Band.StartsWith(w.Qso.Band, StringComparison.Ordinal) ? "" : " " + w.Qso.Band))) }),
            }),
        };
        var sb = new StringBuilder();
        Section(sb, "cmp", T("Confronto"), T("Punteggi ricalcolati dal programma, senza incrocio dei log."));
        Section(sb, "cumScore", T("Punteggio ora per ora"), "");
        sb.Append("<div class=\"two\">"); Section(sb, "cum", T("QSO accumulati"), ""); Section(sb, "qband", T("QSO per banda"), ""); sb.Append("</div>");
        if (hasMults)
        {
            Section(sb, "mband", T("Moltiplicatori per banda"), "");
            Section(sb, "miss", T("Moltiplicatori mancati"), T("Quelli che almeno un'altra stazione ha collegato, con ora e nominativo. In cima quelli che hanno più stazioni."));
        }
        var path = Path.Combine(outDir, "index.html");
        File.WriteAllText(path, Page(string.Join(" · ", logs.Select(l => l.Name)), def.Name + " · " + Dates(logs[0].Qsos.Select(q => q.TimeUtc).ToList()), sb.ToString(), data, o, null));
        return path;
    }
}
