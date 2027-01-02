// YA-CONTEST — GPL-3.0-or-later
// Bande di questa postazione: quelle che si possono usare da questo PC. Le altre si nascondono e non si bloccano mai: se la radio
// ci va il programma la segue, e i QSO già a log si vedono e contano. Qui c'è solo la logica, senza finestre e senza radio.
using System.Text.RegularExpressions;

namespace YaContest.Core.Model;

public static class StationBands
{
    /// <summary>Opzione data al modulo VHF aperto dal programma: si chiude insieme a lui, e la finestra non prende la tastiera.</summary>
    public const string ModuleAutoArg = "--aperto-da-ya-contest";

    static readonly IReadOnlyList<string> AllNames = Band.All.Select(b => b.Name).ToList();
    static double Low(string band) => Band.FromName(band)?.LowKHz ?? 0;

    /// <summary>Da 50 MHz in su: le bande del modulo VHF.</summary>
    public static bool IsVhf(string band) => Low(band) >= 50000;

    public static IReadOnlyList<string> Everything => AllNames;
    public static IReadOnlyList<string> Hf { get; } = AllNames.Where(b => !IsVhf(b)).ToList();
    public static IReadOnlyList<string> Vhf { get; } = AllNames.Where(IsVhf).ToList();

    /// <summary>I gruppi della finestra, in ordine di frequenza.</summary>
    public static IReadOnlyList<(string Title, IReadOnlyList<string> Bands)> Groups { get; } = new (string, IReadOnlyList<string>)[]
    {
        ("HF", Hf),
        ("50 e 70 MHz", Vhf.Where(b => Low(b) < 100000).ToList()),
        ("144, 432 e 1296 MHz", Vhf.Where(b => Low(b) is >= 100000 and < 2000000).ToList()),
        ("Microonde", Vhf.Where(b => Low(b) >= 2000000).ToList()),
    };

    /// <summary>«20 m», «144 MHz», «10 GHz»: come si chiama la banda parlando.</summary>
    public static string Label(string band) => band switch
    {
        "6" => "50 MHz", "4" => "70 MHz", "2" => "144 MHz", "1.25m" => "222 MHz", "70cm" => "432 MHz", "33cm" => "902 MHz", "23cm" => "1296 MHz",
        "13cm" => "2,3 GHz", "9cm" => "3,4 GHz", "6cm" => "5,7 GHz", "3cm" => "10 GHz", "1.2cm" => "24 GHz", "6mm" => "47 GHz", "4mm" => "76 GHz",
        "2.5mm" => "122 GHz", "2mm" => "134 GHz", "1.2mm" => "241 GHz", _ => band + " m",
    };

    /// <summary>Il PC: chi porta il profilo (o la chiavetta) su un altro computer lì sceglie di nuovo.</summary>
    public static string PcKey(string machineName) => machineName.Trim().ToUpperInvariant();

    /// <summary>La scelta di questo PC in ordine di frequenza; null = mai fatta (o nessuna banda conosciuta): valgono tutte.</summary>
    public static List<string>? Chosen(IReadOnlyDictionary<string, List<string>>? saved, string machineName)
    {
        if (saved == null || !saved.TryGetValue(PcKey(machineName), out var l) || l == null) return null;
        var ok = Sort(l);
        return ok.Count > 0 ? ok : null;
    }

    public static List<string> Sort(IEnumerable<string> bands)
    {
        var set = bands.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return AllNames.Where(set.Contains).ToList();
    }

    // ------------------------------------------------------------------ quando si chiede
    /// <summary>All'avvio la finestra si apre? Mai in gara né aprendo un log col doppio clic: si chiede la volta dopo.</summary>
    public static bool AskAtStart(bool enabled, List<string>? chosen, bool openedWithFile, bool contestRunning) =>
        enabled && chosen == null && !openedWithFile && !contestRunning;

    // ------------------------------------------------------------------ cosa si propone
    static readonly Regex LogBand = new("\"Band\":\"([^\"]{1,6})\"", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    /// <summary>Bande dei QSO negli ultimi log della cartella (al massimo un anno indietro). Un log che non si legge si salta.</summary>
    public static HashSet<string> FromLogs(string folder, DateTime nowUtc, int maxFiles = 20)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            if (!Directory.Exists(folder)) return found;
            foreach (var f in new DirectoryInfo(folder).GetFiles("*.yalog").Where(f => f.LastWriteTimeUtc > nowUtc.AddDays(-366)).OrderByDescending(f => f.LastWriteTimeUtc).Take(maxFiles))
                try
                {
                    using var r = new StreamReader(new FileStream(f.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
                    while (r.ReadLine() is { } line)
                        if (LogBand.Match(line) is { Success: true } m && Band.FromName(m.Groups[1].Value) is { } b) found.Add(b.Name);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return found;
    }

    /// <summary>Radio con bande diverse dal solito «HF e 50 MHz». Il nome più lungo viene prima di quello che ne è l'inizio.</summary>
    static readonly (string Name, bool Hf, string[] Bands)[] Radios =
    {
        ("IC-9700", false, new[] { "2", "70cm", "23cm" }), ("IC-910", false, new[] { "2", "70cm", "23cm" }), ("IC-970", false, new[] { "2", "70cm", "23cm" }),
        ("IC-905", false, new[] { "2", "70cm", "23cm", "13cm", "6cm" }), ("IC-820", false, new[] { "2", "70cm" }), ("IC-821", false, new[] { "2", "70cm" }),
        ("TS-790", false, new[] { "2", "70cm" }), ("FT-736", false, new[] { "2", "70cm" }),
        ("IC-7000", true, new[] { "6", "2", "70cm" }), ("IC-7100", true, new[] { "6", "2", "70cm" }), ("IC-705", true, new[] { "6", "2", "70cm" }),
        ("IC-706", true, new[] { "6", "2", "70cm" }), ("IC-746", true, new[] { "6", "2" }), ("TS-2000", true, new[] { "6", "2", "70cm", "23cm" }),
        ("FT-817", true, new[] { "6", "2", "70cm" }), ("FT-818", true, new[] { "6", "2", "70cm" }), ("FT-847", true, new[] { "6", "2", "70cm" }),
        ("FT-857", true, new[] { "6", "2", "70cm" }), ("FT-897", true, new[] { "6", "2", "70cm" }), ("FT-991", true, new[] { "6", "2", "70cm" }),
        ("FTX-1", true, new[] { "6", "2", "70cm" }),
    };
    static readonly Regex HfRadio = new(@"(IC-7|FT-?DX|FT-[4-9]|FT-[12]000|TS-[4-9]|K2|K3|K4|KX|Flex)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Le bande già segnate la prima volta: quelle dei log recenti, della radio (<paramref name="rigName"/>, e dove sta adesso) e del transverter.
    /// Se fra queste c'è una banda HF si propongono tutte le HF. Se non si sa niente: tutte, come senza scelta.
    /// </summary>
    public static List<string> Propose(IEnumerable<string> fromLogs, string rigName, double rigKHz = 0, double? transverterLoMHz = null, bool transverterInverted = false)
    {
        var set = fromLogs.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var radio = Radios.FirstOrDefault(r => rigName.Contains(r.Name, StringComparison.OrdinalIgnoreCase));
        if (radio.Name != null) { set.UnionWith(radio.Bands); if (radio.Hf) set.UnionWith(Hf); }
        else if (HfRadio.IsMatch(rigName)) { set.UnionWith(Hf); set.Add("6"); }
        if (rigKHz > 0 && Band.FromKHz(rigKHz) is { } now) set.Add(now.Name);
        // transverter con la radio sui 28 MHz
        if (transverterLoMHz is { } lo && Band.FromKHz((transverterInverted ? lo - 28.5 : lo + 28.5) * 1000) is { } up) set.Add(up.Name);
        if (set.Any(b => Band.FromName(b) != null && !IsVhf(b))) set.UnionWith(Hf);
        var l = Sort(set);
        return l.Count > 0 ? l : AllNames.ToList();
    }

    /// <summary>Le bande che nella tabella si lavorano con un transverter: la postazione ce le ha.</summary>
    public static IEnumerable<string> FromTable(IEnumerable<BandRow>? rows) => rows?.Where(r => r.Xvtr).Select(r => r.Band) ?? Array.Empty<string>();

    // ------------------------------------------------------------------ cosa si vede
    /// <summary>Banda fuori dalla scelta di questo PC (mai, se la scelta non è fatta).</summary>
    public static bool IsHidden(string band, List<string>? chosen) =>
        chosen != null && Band.FromName(band) != null && !chosen.Contains(band, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Le bande da mostrare fra <paramref name="bands"/>, nello stesso ordine: quelle scelte, più quella dove sta la radio e quelle con QSO a log.
    /// Se nessuna è fra quelle scelte si vedono tutte: il contest si deve poter fare lo stesso.
    /// </summary>
    public static List<string> Visible(IEnumerable<string> bands, List<string>? chosen, string? current = null, IEnumerable<string>? logged = null)
    {
        var all = bands.ToList();
        if (chosen == null || all.All(b => IsHidden(b, chosen))) return all;
        var also = (logged ?? Array.Empty<string>()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return all.Where(b => !IsHidden(b, chosen) || also.Contains(b) || string.Equals(b, current, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    /// <summary>La banda da cui parte un contest appena aperto: i 2 m se ci sono, altrimenti la prima; fra quelle scelte, se ce n'è.</summary>
    public static string? First(IReadOnlyList<string> contest, List<string>? chosen)
    {
        var v = Visible(contest, chosen);
        return v.Count == 0 ? null : v.Contains("2") ? "2" : v[0];
    }

    public static string HiddenText(string band) => $"{Label(band)} non è fra le bande di questa postazione";

    // ------------------------------------------------------------------ più postazioni
    /// <summary>Riassunto per la tabella delle postazioni: «HF, 144, 432 MHz», «80, 40, 20 m», «tutte». Null (versione vecchia o non scelte) = vuoto.</summary>
    public static string Summary(List<string>? bands)
    {
        if (bands == null) return "";
        var l = Sort(bands);
        if (l.Count == AllNames.Count) return "tutte";
        var parts = new List<string>();
        var hf = l.Where(b => !IsVhf(b)).ToList();
        if (hf.Count == Hf.Count) parts.Add("HF"); else if (hf.Count > 0) parts.Add(string.Join(", ", hf) + " m");
        foreach (var unit in new[] { " MHz", " GHz" })
        {
            var v = l.Where(IsVhf).Select(Label).Where(x => x.EndsWith(unit, StringComparison.Ordinal)).Select(x => x[..^unit.Length]).ToList();
            if (v.Count > 0) parts.Add(string.Join(", ", v) + unit);
        }
        return string.Join(", ", parts);
    }

    /// <summary>Le altre postazioni che hanno bande anche nostre. <see cref="Key"/> è la situazione intera (non cambia col contest):
    /// chi ha detto «Va bene così» non viene avvisato di nuovo finché è la stessa. <see cref="Text"/> parla solo delle bande del contest.</summary>
    public sealed record SharedBands(string Key, string Text)
    {
        public static readonly SharedBands None = new("", "");
    }

    public static SharedBands Shared(string me, List<string>? mine, IEnumerable<(string Station, List<string>? Bands)> peers, IReadOnlyCollection<string> contest)
    {
        if (mine == null) return SharedBands.None;
        var both = peers.Where(p => p.Bands != null && !string.Equals(p.Station, me, StringComparison.OrdinalIgnoreCase))
            .Select(p => (p.Station, Bands: Sort(mine.Intersect(p.Bands!, StringComparer.OrdinalIgnoreCase)))).Where(p => p.Bands.Count > 0)
            .OrderBy(p => p.Station, StringComparer.OrdinalIgnoreCase).ToList();
        var now = both.Select(p => (p.Station, Bands: p.Bands.Where(b => contest.Count == 0 || contest.Contains(b, StringComparer.OrdinalIgnoreCase)).ToList())).Where(p => p.Bands.Count > 0).ToList();
        if (now.Count == 0) return SharedBands.None;
        return new(string.Join(";", both.Select(p => p.Station.ToUpperInvariant() + "=" + string.Join(",", p.Bands))),
            "Stesse bande su più postazioni: " + string.Join("; ", now.Select(p => $"{p.Station} ha anche {Summary(p.Bands)}")));
    }

    // ------------------------------------------------------------------ modulo VHF
    /// <summary>
    /// Il contest usa almeno una delle bande scelte da 50 MHz in su. Se ha anche bande HF (QSO party, Field Day, DX…) serve solo quando si va su
    /// una di quelle: <paramref name="current"/> è la banda della radio, o scelta a mano. Senza una scelta: no, come prima di questa finestra.
    /// </summary>
    public static bool WantsVhfModule(IReadOnlyCollection<string> contest, List<string>? chosen, string current)
    {
        if (chosen == null) return false;
        var vhf = contest.Where(b => IsVhf(b) && !IsHidden(b, chosen)).ToList();
        return contest.All(IsVhf) ? vhf.Count > 0 : vhf.Contains(current, StringComparer.OrdinalIgnoreCase);
    }
}

public enum VhfModuleStep { None, Wait, Open }

/// <summary>Quando il programma apre da solo il modulo VHF: una volta per contest. Se l'utente lo chiude non torna finché non si cambia contest.</summary>
public sealed class VhfModuleGate
{
    /// <summary>Attese per un modulo ancora in chiusura (programma chiuso e riaperto subito).</summary>
    public const int MaxWaits = 4;
    string? _contest; bool _done; int _waits;

    /// <param name="wanted">Il contest lo vuole, e non è spento nelle impostazioni.</param>
    /// <param name="connected">Un modulo è già collegato a questo programma.</param>
    /// <param name="running">C'è un processo del modulo, anche non collegato.</param>
    public VhfModuleStep Next(string contest, bool wanted, bool connected, bool running)
    {
        if (contest != _contest) { _contest = contest; _done = false; _waits = 0; }
        if (!wanted || _done) return VhfModuleStep.None;
        if (!connected && running && _waits < MaxWaits) { _waits++; return VhfModuleStep.Wait; }
        _done = true;
        return connected || running ? VhfModuleStep.None : VhfModuleStep.Open;
    }
}
