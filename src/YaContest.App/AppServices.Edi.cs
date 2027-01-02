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
    /// <summary>Sezione di ogni banda: id della categoria (vuoto = nessuna) e se l'ha scelta l'operatore per quella banda.</summary>
    public Dictionary<string, (string Id, bool Chosen)> BandSections { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> Files { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> FileNames { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    /// <summary>Operatori del file e dei QSO, banda per banda, e se l'elenco è stato scelto per quella banda.</summary>
    public Dictionary<string, (EdiOperators Who, bool Chosen)> Operators { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public List<EdiFinding> Findings { get; init; } = new();
    public List<EdiBandSummary> Summaries { get; init; } = new();
    public string ReportName { get; init; } = "";
    public string Report { get; init; } = "";
    /// <summary>QSO «Non contare», usciti come riga ERROR.</summary>
    public int NotCounted { get; init; }
    public DateTime? DeadlineUtc { get; init; }
    public DateOnly? RobotDeadline { get; init; }
    public LogSubmission? Submission { get; init; }
    public string RulesUrl { get; init; } = "";
}

public sealed partial class AppServices
{
    /// <summary>File EDI del contest aperto (gli stessi per l'esportazione e per i log da inviare).</summary>
    EdiContest EdiFor(ContestSession s, IReadOnlyList<Qso> log) => new(s.Engine, _s.Station, log)
    {
        Section = _s.EdiSectionFor(s.Def.Id), BandSections = _s.HeaderFor(s.Def.Id).EdiSections, BandOperators = _s.HeaderFor(s.Def.Id).EdiOperators, Category = RulesCategory(s), Stations = _s.BandStations, StartOverrideUtc = s.StartOverrideUtc,
    };

    /// <summary>Sezione di una banda scelta dall'operatore; vuota = di nuovo quella che corrisponde alla sezione del contest.</summary>
    public void SetEdiSection(string band, string id, Action after)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        var h = _s.HeaderFor(s.Def.Id);
        if (id.Length == 0) h.EdiSections.Remove(band); else h.EdiSections[band] = id;
        _s.Save();
        _w.ApplyHeader(after);
    }

    /// <summary>Operatori di una banda presi da chi ha fatto i QSO (lo chiede l'operatore); vuoto = di nuovo l'elenco della stazione.</summary>
    public void SetEdiOperators(string band, string ops, Action after)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        var h = _s.HeaderFor(s.Def.Id);
        if (ops.Length == 0) h.EdiOperators.Remove(band); else h.EdiOperators[band] = ops;
        _s.Save();
        _w.ApplyHeader(after);
    }

    /// <summary>Nomi dei file: quello che vuole il regolamento, altrimenti il nostro.</summary>
    Dictionary<string, string> EdiNames(EdiContest ec, string ours) => EdiFileName.All(ec, _s.Station.Call, b => EdiWriter.FileName(ours, b));

    /// <summary>Tabella «Stazione per banda»: le bande del contest aperto, o tutte quelle da 50 MHz in su.</summary>
    public async Task EditBandStationsAsync(Avalonia.Controls.Window owner, Action? after = null)
    {
        var bands = _w.Session?.Def.Bands is { Count: > 0 } b ? b : Band.All.Where(x => x.LowKHz >= 50_000).Select(x => x.Name).ToList();
        if (await new BandStationsDialog(_s, bands).ShowDialog<bool>(owner)) after?.Invoke();
    }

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
        var ec = EdiFor(s, log);
        var files = ec.Write();
        var call = LogNames.Export(_s.Station.Call, _s.Station.Locator, "", log.FirstOrDefault()?.TimeUtc ?? DateTime.UtcNow);
        var names = EdiNames(ec, call);
        var co = ec.CheckOptions();
        co.KnownLocator = DatabaseLocator; co.KnownCall = KnownInDatabases; co.CallsFrom = CallsByLocator(); co.LocatorHistory = LocatorCounts;
        var secs = files.Keys.ToDictionary(b => b, b => ec.SectionOf(b), StringComparer.OrdinalIgnoreCase);
        var sect = string.Join(", ", secs.Values.Select(x => x.Code).Distinct());
        var own = _s.HeaderFor(s.Def.Id).EdiSections;
        var end = ContestPeriod.LastEnded(s.Def, RulesCategory(s), log, DateTime.UtcNow, s.StartOverrideUtc) ?? ContestPeriod.Find(s.Def, RulesCategory(s), log, s.StartOverrideUtc);
        var findings = EdiChecker.CheckAll(files, log, co);
        var title = $"{s.Def.Name} — {_s.Station.Call} — {_s.Station.Locator}";
        var cat = _s.Category;
        var reportName = $"{call}_{s.Def.Id}_controllo.txt";
        return new EdiPackage
        {
            Title = title, Category = cat, Section = sect, SectionMissing = !co.SectionChosen, BandSections = secs.ToDictionary(x => x.Key, x => (x.Value.Rule?.Id ?? "", own.ContainsKey(x.Key)), StringComparer.OrdinalIgnoreCase),
            Files = files, FileNames = names, Findings = findings, Operators = files.Keys.ToDictionary(b => b, b => (ec.OperatorsOf(b), _s.HeaderFor(s.Def.Id).EdiOperators.ContainsKey(b)), StringComparer.OrdinalIgnoreCase),
            Summaries = files.Keys.OrderBy(b => Band.FromName(b)?.LowKHz ?? double.MaxValue).Select(b => EdiChecker.Summarize(b, files[b], findings)).ToList(),
            ReportName = reportName, NotCounted = log.Count(q => q.XQso && EdiWriter.BandOf(q).Length > 0),
            DeadlineUtc = end is { } p ? ContestPeriod.Deadline(s.Def, p.End) : null, RobotDeadline = end is { } e ? ContestPeriod.RobotDeadline(s.Def, e.Start) : null, Submission = s.Def.Rules?.Submission, RulesUrl = s.Def.RulesUrl,
            Report = EdiChecker.Report(title, $"{cat}   sezione EDI (PSect): {sect}", files, names, findings) + $"\r\nCreato con YA-CONTEST {Version}\r\n",
        };
    }

    /// <summary>Il nome può avere una cartella davanti, se il regolamento vuole lo stesso nome per ogni banda.</summary>
    static Task WriteEdiAsync(string dir, string name, string text)
    {
        var f = Path.Combine(dir, name); Directory.CreateDirectory(Path.GetDirectoryName(f)!);
        return File.WriteAllTextAsync(f, text, Encoding.Latin1);
    }

    /// <summary>Scrive i file EDI e il rapporto nella cartella (creata se manca). Restituisce quanti file EDI ha scritto.</summary>
    public static async Task<int> WriteEdiPackageAsync(EdiPackage p, string dir)
    {
        Directory.CreateDirectory(dir);
        foreach (var (band, text) in p.Files)
            await WriteEdiAsync(dir, p.FileNames[band], text);
        await File.WriteAllTextAsync(Path.Combine(dir, p.ReportName), p.Report.Replace("\r\n", "\n").Replace("\n", "\r\n"), new UTF8Encoding(true));
        return p.Files.Count;
    }
}
