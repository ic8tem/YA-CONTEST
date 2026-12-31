// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using YaContest.Core.Contest;
using YaContest.Core.Geo;

namespace YaContest.Core.LogCheck;

/// <summary>Dalla cartella dei log al sito: usato dalla finestra e dalla riga di comando.</summary>
public sealed class StatsRun
{
    public ContestDefinition? Def { get; private set; }
    public List<StationResult> Results { get; private set; } = new();
    public IReadOnlyList<ComparedLog> Compared { get; private set; } = Array.Empty<ComparedLog>();
    /// <summary>File scartati e log non interi, da mostrare a chi ha lanciato il controllo.</summary>
    public List<string> Problems { get; } = new();
    public string SiteDir { get; private set; } = "";
    public string ReportsDir { get; private set; } = "";
    public string Index { get; private set; } = "";

    /// <param name="input">Un log o una cartella di log.</param>
    /// <param name="def">Contest; null = riconosciuto dai log.</param>
    public static StatsRun Go(string input, string outDir, IReadOnlyList<ContestDefinition> defs, CtyDat? cty, ContestDefinition? def, CheckOptions o, SiteOptions site)
    {
        var r = new StatsRun();
        outDir = Path.GetFullPath(outDir);
        bool one = File.Exists(input);
        if (!one && !Directory.Exists(input)) throw new DirectoryNotFoundException(input);
        var logs = one ? new List<StationLog>() : LogFolder.Read(input, r.Problems);
        if (one && LogFolder.ReadFile(input) is { } single) logs.Add(single);
        logs.RemoveAll(l => l.Qsos.Count == 0 && Drop(r, l, Lang.T("nessun QSO")));
        if (logs.Count == 0) throw new InvalidDataException(Lang.T("Non c'è nessun log leggibile (Cabrillo, EDI o .yalog)."));

        r.Def = def ?? logs.Select(l => LogFolder.Detect(l, defs)).Where(d => d != null).GroupBy(d => d!.Id).OrderByDescending(g => g.Count()).FirstOrDefault()?.First()
            ?? throw new InvalidDataException(Lang.T($"Contest non riconosciuto ({logs[0].ContestName}): sceglilo dall'elenco."));
        if (def == null) logs.RemoveAll(l => l.ContestName.Length > 0 && LogFolder.Detect(l, defs) is { } d && d.Id != r.Def.Id && Drop(r, l, Lang.T($"è di un altro contest ({l.ContestName})")));
        // log di un altro anno rimasti nella cartella
        static DateTime Mid(StationLog l) => l.Qsos.Select(q => q.TimeUtc).OrderBy(t => t).ElementAt(l.Qsos.Count / 2);
        var mids = logs.Select(Mid).OrderBy(t => t).ToList(); var mid = mids[mids.Count / 2];
        logs.RemoveAll(l => (Mid(l) - mid).Duration() > TimeSpan.FromDays(Math.Max(3, r.Def.Rules?.Timing?.DurationHours is > 0 and var h ? h / 24.0 + 2 : 3)) && Drop(r, l, Lang.T($"è di un'altra data ({Mid(l):yyyy-MM-dd})")));
        foreach (var l in logs.Where(l => l.Errors.Count > 0)) r.Problems.Add(Lang.T($"{l.Call}: {l.Errors.Count} righe non lette"));
        if (o.StartUtc is DateTime s && o.EndUtc == null && r.Def.Rules?.Timing?.DurationHours is > 0 and var dur) o.EndUtc = s.AddHours(dur);

        if (site.Iota == null && r.Def.Rcvd.Values.Any(l => l.Any(f => f.Kind == "iota"))) r.Problems.Add(Lang.T("Manca l'elenco IOTA (groups.json): le isole non saranno sulla mappa. Si scarica da Impostazioni › Banche dati."));
        r.Results = CrossCheck.Run(r.Def, cty, logs, o);
        r.SiteDir = Path.Combine(outDir, "sito"); Directory.CreateDirectory(r.SiteDir);
        if (r.Results.Count == 1) r.Index = StatsSite.WriteSingle(r.SiteDir, r.Def, cty, r.Results[0], site);
        else
        {
            r.Index = StatsSite.Write(r.SiteDir, r.Def, cty, r.Results, site);
            r.ReportsDir = Path.Combine(outDir, "rapporti-privati"); StatsSite.WriteReports(r.ReportsDir, r.Def, r.Results);
        }
        return r;
    }

    /// <summary>Confronto fra 2–4 log dello stesso contest: una pagina sola in «confronto».</summary>
    public static StatsRun Compare(IReadOnlyList<string> files, string outDir, IReadOnlyList<ContestDefinition> defs, CtyDat? cty, ContestDefinition? def, SiteOptions site)
    {
        var r = new StatsRun(); var logs = new List<StationLog>();
        foreach (var f in files)
        {
            if (LogFolder.ReadFile(f) is not { } l || l.Qsos.Count == 0) { r.Problems.Add($"{Path.GetFileName(f)}: {Lang.T("nessun QSO")}"); continue; }
            if (l.Errors.Count > 0) r.Problems.Add(Lang.T($"{l.Call}: {l.Errors.Count} righe non lette"));
            logs.Add(l);
        }
        if (logs.Count is < 2 or > LogCompare.Max) throw new InvalidDataException(Lang.T("Per il confronto servono da 2 a 4 log leggibili."));
        var found = logs.Select(l => LogFolder.Detect(l, defs)).ToList();
        r.Def = def ?? found.FirstOrDefault(d => d != null) ?? throw new InvalidDataException(Lang.T($"Contest non riconosciuto ({logs[0].ContestName}): sceglilo dall'elenco."));
        if (found.Any(d => d != null && d.Id != r.Def.Id)) throw new InvalidDataException(Lang.T("I log sono di contest diversi: non si possono confrontare."));
        var res = LogCompare.Run(r.Def, cty, logs, out var t0);
        r.SiteDir = Path.Combine(Path.GetFullPath(outDir), "confronto");
        r.Index = StatsSite.WriteCompare(r.SiteDir, r.Def, res, t0, site); r.Compared = res;
        return r;
    }

    static bool Drop(StatsRun r, StationLog l, string why) { r.Problems.Add($"{Path.GetFileName(l.File)}: {l.Call} {why}"); return true; }

    public static DateTime? ParseStart(string s) => DateTime.TryParseExact(s.Trim(), new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm", "dd/MM/yyyy HH:mm" }, CultureInfo.InvariantCulture,
        DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var t) ? t : null;
}
