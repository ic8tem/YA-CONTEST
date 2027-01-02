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
    /// <summary>Nominativo del file: dove ognuno usa il suo, c'è un gruppo di file per ogni operatore.</summary>
    public string Call { get; init; } = "";
    /// <summary>Sottocategoria scritta nelle note.</summary>
    public string Remark { get; init; } = "";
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
    /// <summary>Scadenza del file di ogni banda, quando le bande scadono in giorni diversi; altrimenti vuoto.</summary>
    public Dictionary<string, (DateTime? Deadline, DateOnly? Robot)> SendBy { get; init; } = new();
    public LogSubmission? Submission { get; init; }
    public string RulesUrl { get; init; } = "";
}

public sealed partial class AppServices
{
    /// <summary>Il titolare del log, anche mentre opera un altro del gruppo.</summary>
    StationInfo LogOwner(ContestSession s) => StationOf(s, s.Engine.Group?.Owner ?? "");

    StationInfo StationOf(ContestSession s, string call)
    {
        if (s.Engine.Group == null) return _s.Station;
        var h = _s.HeaderFor(s.Def.Id); var st = new StationInfo();
        h.ApplyTo(st, _s.GeneralStation()); h.ApplyOperator(st, call);
        return st;
    }

    /// <summary>File EDI di un operatore del contest aperto (gli stessi per l'esportazione e per i log da inviare): i suoi QSO, i suoi dati.</summary>
    EdiContest EdiFor(ContestSession s, StationInfo me, IReadOnlyList<Qso> log)
    {
        var h = _s.HeaderFor(s.Def.Id); var g = s.Engine.Group == null ? null : h.Operator(me.Call);
        IReadOnlyDictionary<string, BandStation> st = _s.BandStations;
        // i watt dell'operatore valgono più di quelli della tabella per banda, che sono della stazione
        if (g?.PowerW is double w) st = st.ToDictionary(x => x.Key, x => new BandStation { PowerW = w, Antenna = x.Value.Antenna, HeightM = x.Value.HeightM, Radio = x.Value.Radio });
        return new(s.Engine.Group == null ? s.Engine : s.Engine.Alone(me), me, log)
        {
            Section = h.EdiSection, BandSections = Sections(h, g), BandOperators = g == null ? h.EdiOperators : new(), Category = RulesCategory(s), Stations = st, StartOverrideUtc = s.StartOverrideUtc,
            Remark = g == null ? h.EdiRemark : g.Remark,
        };
    }

    /// <summary>Le sezioni scelte banda per banda: quelle dell'operatore, se ne ha.</summary>
    static Dictionary<string, string> Sections(ContestHeader h, GroupOperator? g) => g == null ? h.EdiSections : h.EdiSections.Where(x => !g.EdiSections.ContainsKey(x.Key)).Concat(g.EdiSections).ToDictionary(x => x.Key, x => x.Value);

    /// <summary>Sottocategoria nelle note del file (IAC: NEWBIE, PORTATILE); vuota = nessuna.</summary>
    public void SetEdiRemark(string call, string remark, Action after)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        var h = _s.HeaderFor(s.Def.Id);
        if (h.Operator(call) is { } g) g.Remark = remark; else h.EdiRemark = remark;
        _s.Save();
        _w.ApplyHeader(after);
    }

    /// <summary>Sezione di una banda scelta dall'operatore; vuota = di nuovo quella che corrisponde alla sezione del contest.</summary>
    public void SetEdiSection(string call, string band, string id, Action after)
    {
        if (_w.Session is not { } s || _w.Refused()) return;
        var h = _s.HeaderFor(s.Def.Id); var secs = h.Operator(call)?.EdiSections ?? h.EdiSections;
        if (id.Length == 0) secs.Remove(band); else secs[band] = id;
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
    static Dictionary<string, string> EdiNames(EdiContest ec, string call, string ours) => EdiFileName.All(ec, call, b => EdiWriter.FileName(ours, b));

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
        return Path.Combine(root, "EDI", $"{LogNames.Stem(id, s == null ? _s.Station.Call : LogOwner(s).Call, s == null ? _s.Station.Locator : LogOwner(s).Locator)}_{date}");
    }

    /// <summary>Prepara (in memoria) i file EDI di tutte le bande lavorate e li controlla: un pacchetto solo, o uno per ogni operatore che ha
    /// fatto QSO dove ognuno usa il suo nominativo. Vuoto se non c'è un contest aperto.</summary>
    public List<EdiPackage> BuildEdiPackages()
    {
        if (_w.Session is not { } s) return new();
        var calls = s.Engine.Group?.Calls.Where(c => c != "?" && s.LogOf(c).Count > 0).ToList() ?? new() { _s.Station.Call };
        if (calls.Count == 0) calls.Add(s.Engine.Group!.Owner);
        var l = calls.Select(c => BuildEdiPackage(s, StationOf(s, c), s.LogOf(c).OrderBy(q => q.TimeUtc).ToList())).ToList();
        // il regolamento può volere lo stesso nome per tutti: allora ogni operatore ha la sua cartella
        var twice = l.SelectMany(p => p.FileNames.Values).GroupBy(n => n, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1);
        if (twice && l.Count > 1) foreach (var p in l) foreach (var b in p.FileNames.Keys.ToList()) p.FileNames[b] = Path.Combine(p.Call.Replace('/', '-'), p.FileNames[b]);
        return l;
    }

    EdiPackage BuildEdiPackage(ContestSession s, StationInfo me, List<Qso> log)
    {
        var ec = EdiFor(s, me, log);
        var files = ec.Write();
        var call = LogNames.Export(me.Call, me.Locator, "", log.FirstOrDefault()?.TimeUtc ?? DateTime.UtcNow);
        var names = EdiNames(ec, me.Call, call);
        var co = ec.CheckOptions();
        co.KnownLocator = DatabaseLocator; co.KnownCall = KnownInDatabases; co.CallsFrom = CallsByLocator(); co.LocatorHistory = LocatorCounts;
        var secs = files.Keys.ToDictionary(b => b, b => ec.SectionOf(b), StringComparer.OrdinalIgnoreCase);
        var sect = string.Join(", ", secs.Values.Select(x => x.Code).Distinct());
        var h = _s.HeaderFor(s.Def.Id); var g = s.Engine.Group == null ? null : h.Operator(me.Call); var own = g?.EdiSections ?? h.EdiSections;
        var now = DateTime.UtcNow; var rc = RulesCategory(s);
        var sendBy = ContestPeriod.SendBy(s.Def, rc, log, now, s.StartOverrideUtc);
        if (sendBy == default && ContestPeriod.Find(s.Def, rc, log, s.StartOverrideUtc) is { } f) sendBy = (ContestPeriod.Deadline(s.Def, f.End), ContestPeriod.RobotDeadline(s.Def, f.Start));   // gara ancora in corso
        var byBand = files.Keys.ToDictionary(b => b, b => ContestPeriod.SendBy(s.Def, rc, log, now, s.StartOverrideUtc, b), StringComparer.OrdinalIgnoreCase);
        if (byBand.Values.Where(x => x != default).Distinct().Count() < 2) byBand.Clear();
        var findings = EdiChecker.CheckAll(files, log, co);
        if (s.Engine.Group is { } grp)
        {
            if (grp.IsUnknown(me.Call)) findings.Insert(0, new EdiFinding(EdiSeverity.Warning, "", null, me.Call, $"QSO arrivati da un'altra postazione o da un file: {me.Call} qui non è dichiarato. Controlla locatore, sezione e dati in Operatori del gruppo.", Rule: "operatore"));
            if (s.LogOf("?") is { Count: > 0 and var lost } && grp.IsUnknown("?")) findings.Insert(0, new EdiFinding(EdiSeverity.Warning, "", null, "", $"{lost} QSO arrivati senza operatore non sono in nessun file: scrivi di chi sono in Operatori del gruppo.", Rule: "operatore"));
        }
        var title = $"{s.Def.Name} — {me.Call} — {me.Locator}";
        var cat = _s.Category;
        var reportName = $"{call}_{s.Def.Id}_controllo.txt";
        return new EdiPackage
        {
            Call = me.Call, Remark = ec.Remark, Title = title, Category = cat, Section = sect, SectionMissing = !co.SectionChosen, BandSections = secs.ToDictionary(x => x.Key, x => (x.Value.Rule?.Id ?? "", own.ContainsKey(x.Key)), StringComparer.OrdinalIgnoreCase),
            Files = files, FileNames = names, Findings = findings, Operators = files.Keys.ToDictionary(b => b, b => (ec.OperatorsOf(b), g == null && h.EdiOperators.ContainsKey(b)), StringComparer.OrdinalIgnoreCase),
            Summaries = files.Keys.OrderBy(b => Band.FromName(b)?.LowKHz ?? double.MaxValue).Select(b => EdiChecker.Summarize(b, files[b], findings)).ToList(),
            ReportName = reportName, NotCounted = log.Count(q => q.XQso && EdiWriter.BandOf(q).Length > 0),
            DeadlineUtc = sendBy.Deadline, RobotDeadline = sendBy.Robot, SendBy = byBand, Submission = s.Def.Rules?.Submission, RulesUrl = s.Def.RulesUrl,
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
