// YA-CONTEST — GPL-3.0-or-later
// Log EDI pronti per l'invio: un file per banda lavorata in una cartella, controllati con EdiChecker (le cose che
// segnalano più spesso i robot di correzione) e un rapporto di testo nella stessa cartella.
using System.Text;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>File EDI di un contest con il loro controllo.</summary>
public sealed class EdiPackage
{
    public string Title { get; init; } = "";
    public string Category { get; init; } = "";
    public string Section { get; init; } = "";
    /// <summary>La sezione non è stata scelta in «Dati e categoria di questo contest» (in PSect c'è un ripiego).</summary>
    public bool SectionMissing { get; init; }
    public Dictionary<string, string> Files { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> FileNames { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public List<EdiFinding> Findings { get; init; } = new();
    public List<EdiBandSummary> Summaries { get; init; } = new();
    public string ReportName { get; init; } = "";
    public string Report { get; init; } = "";
}

public sealed partial class AppServices
{
    /// <summary>Intestazione EDI del contest aperto (la stessa per l'esportazione e per i log da inviare).</summary>
    EdiOptions EdiOptionsFor(ContestSession s, IReadOnlyList<Qso> log) => new()
    {
        TName = s.Def.Name, StartDate = log.FirstOrDefault()?.TimeUtc, EndDate = log.LastOrDefault()?.TimeUtc,
        PSect = EdiSection(s.Def), PClub = _s.Station.Club, RName = _s.Station.Name, RCall = _s.Station.Call,
        RAdr1 = _s.Station.Address,
    };

    /// <summary>Locatore del nominativo nelle banche dati (call history, MasterVHF, CALL3, EME, vhf.csv), senza guardare il log.</summary>
    string? DatabaseLocator(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (call.Length < 3) return null;
        try
        {
            if (_history?.Lookup(call) is { } h)
                foreach (var k in new[] { "locator", "Loc1", "LOC1", "Grid", "GRID", "Locator", "loc1" })
                    if (h.TryGetValue(k, out var v) && v.Length >= 4 && Locator.IsValid(v)) return v.ToUpperInvariant();
            lock (_locLock) return _locators.Lookup(call).Best;
        }
        catch { return null; }
    }

    /// <summary>Il nominativo è in una banca dati (Master, call history, locatori), senza guardare il log.</summary>
    bool KnownInDatabases(string call)
    {
        if (_scp.Contains(call) || _history?.Lookup(call) != null) return true;
        lock (_locLock) return _locators.Lookup(call).Best != null;
    }

    /// <summary>Nominativi per locatore di 6 caratteri: l'indice si fa una volta per ogni controllo.</summary>
    Func<string, IEnumerable<string>> CallsByLocator()
    {
        ILookup<string, string>? idx = null;
        return loc =>
        {
            if (idx == null)
                lock (_locLock)
                    idx = _locators.Calls.SelectMany(c => _locators.Lookup(c).Candidates.Where(x => x.Locator.Length >= 6).Select(x => (L: x.Locator[..6], C: c))).Distinct().ToLookup(x => x.L, x => x.C);
            return idx[loc];
        };
    }

    IReadOnlyList<(string, int)> LocatorCounts(string call)
    {
        lock (_locLock) return _locators.Lookup(call).Candidates.Select(x => (x.Locator, x.Count)).ToList();
    }

    /// <summary>Punti attesi di un QSO nei contest a distanza con un metodo che il controllo sa rifare (IARU e ARI, con fattore di banda).</summary>
    static Func<string, string, string, int?>? ExpectedPoints(ContestDefinition def)
    {
        var d = def.Distance;
        if (d == null || d.ItalianAreaFactor || d.Method is not ("iaru" or "ari")) return null;
        return (band, my, his) =>
        {
            double km = d.Method == "ari"
                ? Math.Max(1, (int)Math.Round(Locator.Km(my, his) / 111.2 * (6378.137 * Math.PI / 180), MidpointRounding.AwayFromZero))
                : Locator.IaruKm(my, his);
            if (d.BandFactor.TryGetValue(band, out var bf)) km *= bf;
            return (int)Math.Round(km);
        };
    }

    /// <summary>Cartella proposta (nella versione portatile, dentro il profilo): Documenti/YA-CONTEST/EDI/&lt;contest&gt;_&lt;nominativo&gt;_&lt;locatore&gt;_&lt;data del primo QSO&gt;.</summary>
    public string DefaultEdiFolder()
    {
        var s = _w.Session;
        var docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        if (string.IsNullOrEmpty(docs)) docs = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var date = (s?.Log.Count > 0 ? s.Log.Min(q => q.TimeUtc) : DateTime.UtcNow).ToString("yyyyMMdd");
        var id = string.Concat((s?.Def.Id ?? "contest").Select(c => Path.GetInvalidFileNameChars().Contains(c) || c == ' ' ? '_' : c));
        var root = Settings.Portable ? Settings.ConfigDir : Path.Combine(docs, "YA-CONTEST");   // portatile: nel profilo, accanto ai log
        return Path.Combine(root, "EDI", $"{LogNames.Stem(id, _s.Station.Call, _s.Station.Locator)}_{date}");
    }

    /// <summary>Prepara (in memoria) i file EDI di tutte le bande lavorate e li controlla; null se non c'è un contest aperto.</summary>
    public EdiPackage? BuildEdiPackage()
    {
        var s = _w.Session;
        if (s == null) return null;
        var log = s.Log.OrderBy(q => q.TimeUtc).ToList();
        var o = EdiOptionsFor(s, log);
        var files = EdiWriter.WriteAll(_s.Station, o, log);
        var call = LogNames.Export(_s.Station.Call, _s.Station.Locator, "", log.FirstOrDefault()?.TimeUtc ?? DateTime.UtcNow);
        var names = files.Keys.ToDictionary(b => b, b => EdiWriter.FileName(call, b), StringComparer.OrdinalIgnoreCase);
        var cats = s.Def.Rules?.Categories.Select(c => c.Id).Where(x => x.Length > 0).ToList() ?? new List<string>();
        bool chosen = _s.EdiSectionFor(s.Def.Id).Length > 0;
        var co = new EdiCheckOptions
        {
            KnownLocator = DatabaseLocator, KnownCall = KnownInDatabases, CallsFrom = CallsByLocator(), LocatorHistory = LocatorCounts,
            DurationHours = s.Def.Rules?.Timing?.DurationHours,
            AllowedSections = cats,
            // senza categorie nel regolamento SINGLE/MULTI vanno bene; con le categorie la sezione va scelta
            SectionChosen = chosen || cats.Count == 0,
            MultiOp = _s.Category.Contains("MULTI", StringComparison.OrdinalIgnoreCase),
            ExpectedPoints = ExpectedPoints(s.Def),
        };
        var findings = EdiChecker.CheckAll(files, log, co);
        var title = $"{s.Def.Name} — {_s.Station.Call} — {_s.Station.Locator}";
        var cat = _s.Category;
        var reportName = $"{call}_{s.Def.Id}_controllo.txt";
        return new EdiPackage
        {
            Title = title, Category = cat, Section = o.PSect, SectionMissing = !co.SectionChosen, Files = files, FileNames = names, Findings = findings,
            Summaries = files.Keys.OrderBy(b => Band.FromName(b)?.LowKHz ?? double.MaxValue).Select(b => EdiChecker.Summarize(b, files[b], findings)).ToList(),
            ReportName = reportName,
            Report = EdiChecker.Report(title, $"{cat}   sezione EDI (PSect): {o.PSect}", files, names, findings) + $"\r\nCreato con YA-CONTEST {Version}\r\n",
        };
    }

    /// <summary>Scrive i file EDI e il rapporto nella cartella (creata se manca). Restituisce quanti file EDI ha scritto.</summary>
    public static async Task<int> WriteEdiPackageAsync(EdiPackage p, string dir)
    {
        Directory.CreateDirectory(dir);
        foreach (var (band, text) in p.Files)
            await File.WriteAllTextAsync(Path.Combine(dir, p.FileNames[band]), text, Encoding.Latin1);
        await File.WriteAllTextAsync(Path.Combine(dir, p.ReportName), p.Report.Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(true));
        return p.Files.Count;
    }
}
