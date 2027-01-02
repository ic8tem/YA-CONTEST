// YA-CONTEST — GPL-3.0-or-later
// Contest in cui ognuno opera solo col suo nominativo (IAC): in gruppo lo stesso log tiene i QSO di più operatori, e ognuno ha i suoi
// doppi, i suoi numeri, i suoi punti e il suo file EDI. La regola sta nella definizione (rules.ownCalls).
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Il nominativo personale lo usa solo chi ne è titolare. I testi sono quelli mostrati all'operatore.</summary>
public sealed class OwnCallRule
{
    /// <summary>Nominativi che fanno eccezione (espressione regolare; IAC: sezioni IQ): un log solo, con gli operatori nel campo operatori.</summary>
    public string ClubCall { get; set; } = "";
    /// <summary>Perché il QSO va rifatto con ogni nominativo.</summary>
    public string Reason { get; set; } = "";
    /// <summary>Aggiunte al proprio nominativo che il regolamento vieta («/P»).</summary>
    public List<string> Suffixes { get; set; } = new();
    public string SuffixReason { get; set; } = "";
    /// <summary>Gruppi di modo vietati quando si opera in gruppo («CW», «DIG»).</summary>
    public List<string> GroupModes { get; set; } = new();
    public string GroupModeReason { get; set; } = "";
    /// <summary>Le altre cose da sapere prima di cominciare in gruppo.</summary>
    public List<string> GroupNotes { get; set; } = new();
}

/// <summary>Gli operatori di un log: il titolare (nominativo del log) e gli altri. Di chi è un QSO lo dice il QSO: se il suo operatore non è fra
/// questi resta suo, mai del titolare. Solo un QSO senza operatore è del titolare.</summary>
public sealed class OperatorGroup
{
    public string Owner { get; }
    readonly string _ownerLocator;
    readonly Dictionary<string, string> _names = new(StringComparer.OrdinalIgnoreCase), _locators = new(StringComparer.OrdinalIgnoreCase);

    readonly HashSet<string> _unknown;

    /// <param name="unknown">Fra gli altri, quelli arrivati con un QSO (rete, file) e che nessuno ha ancora dichiarato.</param>
    /// <param name="others">Nominativo, locatore (vuoto = quello del log) e nominativi scritti prima di una correzione.</param>
    public OperatorGroup(string owner, string ownerLocator, IEnumerable<(string Call, string Locator, IEnumerable<string> Was)> others, IEnumerable<string>? unknown = null)
    {
        _unknown = new(unknown ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        Owner = owner.Trim().ToUpperInvariant(); _ownerLocator = ownerLocator; _names[Owner] = Owner;
        foreach (var (c, loc, was) in others)
        {
            var call = c.Trim().ToUpperInvariant();
            if (call.Length == 0 || call == Owner || !_locators.TryAdd(call, loc.Trim())) continue;
            _names[call] = call;
            foreach (var w in was) _names.TryAdd(w.Trim(), call);
        }
    }

    /// <summary>Tutti gli operatori, il titolare per primo.</summary>
    public IReadOnlyList<string> Calls => _locators.Keys.Prepend(Owner).ToList();
    public string Of(Qso q) => Of(q.Operator);
    string Of(string op) => op.Trim() is not { Length: > 0 } o ? Owner : _names.TryGetValue(o, out var c) ? c : o.ToUpperInvariant();
    /// <summary>L'operatore è nell'elenco (o il QSO non ne ha).</summary>
    public bool Lists(Qso q) => _names.ContainsKey(Of(q));
    public bool IsUnknown(string op) => _unknown.Contains(op);
    public string LocatorOf(string op) => _locators.TryGetValue(op, out var l) && l.Length > 0 ? l : _ownerLocator;
}

/// <summary>I QSO che possono uscire con un nominativo solo (un log in rete, una chiave, un file), e quanti restano fuori perché li ha fatti un altro.</summary>
public sealed record CallShare(string Call, List<Qso> Qsos, List<(string Call, int Qsos)> Out)
{
    public const string Why = "un QSO esce solo col nominativo di chi l'ha fatto";
    /// <summary>Quanti restano fuori, di chi e perché; vuoto se non ne resta nessuno.</summary>
    public string Left => Out.Count == 0 ? "" : $"{(Out.Sum(o => o.Qsos) is var n && n == 1 ? "Resta fuori 1 QSO" : $"Restano fuori {n} QSO")} ({string.Join(", ", Out.Select(o => $"{o.Qsos} di {o.Call}"))}): {Why}.";
    /// <summary>Avviso per i QSO di <paramref name="op"/> che non partono, uno per uno, mentre si opera.</summary>
    public static string Live(string service, string op, string of) => $"{service}: i QSO di {op} non partono, qui vanno solo quelli di {of} ({Why}).";
}

/// <summary>Una stazione collegata da un altro operatore e ancora da fare. Non è un QSO: entra nel log solo quando lo si fa.</summary>
public sealed record StationToDo(string Call, string Locator, DateTime TimeUtc);

public static class OwnCalls
{
    /// <summary>
    /// QSO di un file da importare: scrive in ognuno chi l'ha fatto, cioè il nominativo usato in aria (STATION_CALLSIGN, intestazione del
    /// Cabrillo). L'operatore del file vale se è uno di <paramref name="calls"/> o se non c'è altro. «IC8AAA/P» è IC8AAA.
    /// </summary>
    /// <param name="calls">Gli operatori di questo log, il titolare per primo.</param>
    public static void Sign(IEnumerable<Qso> qsos, string fileCall, IReadOnlyList<string> calls)
    {
        static string Base(string c) => c.Trim().ToUpperInvariant() is var u && u.LastIndexOf('/') is var i && i >= 3 && u.Length - i <= 3 ? u[..i] : u;
        string? Known(string c) => calls.FirstOrDefault(k => Base(k) == Base(c));
        foreach (var q in qsos)
        {
            var op = q.Station.Trim().Length > 0 ? q.Station : Known(q.Operator) ?? (fileCall.Trim().Length > 0 ? fileCall : q.Operator);
            q.Operator = op.Trim().Length == 0 ? calls[0] : Known(op) ?? op.Trim().ToUpperInvariant();
        }
    }

    /// <summary>I QSO del log fatti col nominativo <paramref name="call"/>; se il log non è di un gruppo, tutti.</summary>
    public static CallShare Share(ScoringEngine e, IEnumerable<Qso> log, string call)
    {
        if (e.Group == null) return new(call, log.ToList(), new());
        var all = log.ToLookup(e.OperatorOf, StringComparer.OrdinalIgnoreCase);
        return new(call, all[call].ToList(), e.Group.Calls.Where(c => !c.Equals(call, StringComparison.OrdinalIgnoreCase) && all.Contains(c)).Select(c => (c, all[c].Count())).ToList());
    }

    /// <summary>La regola, se vale per il nominativo di questo log; null dove la definizione non la dice o il nominativo è di sezione.</summary>
    public static OwnCallRule? For(ContestDefinition def, string logCall) => def.Rules?.OwnCalls is { } r
        && !(r.ClubCall.Length > 0 && System.Text.RegularExpressions.Regex.IsMatch(logCall.Trim(), r.ClubCall, System.Text.RegularExpressions.RegexOptions.IgnoreCase)) ? r : null;

    /// <summary>«/P» in fondo al proprio nominativo, dove è vietato (anche a una stazione di sezione); null se va bene.</summary>
    public static string? SuffixWarning(ContestDefinition def, string call) => def.Rules?.OwnCalls is { } r
        && r.Suffixes.Any(s => call.Trim().EndsWith(s, StringComparison.OrdinalIgnoreCase)) ? r.SuffixReason : null;

    /// <summary>Modo vietato a chi opera in gruppo; null se va bene.</summary>
    public static string? GroupModeWarning(OwnCallRule r, Mode mode) => r.GroupModes.Contains(ScoringEngine.ModeGroup(mode), StringComparer.OrdinalIgnoreCase) ? r.GroupModeReason : null;

    /// <summary>Senza una tornata in corso «la stessa serata» sono le ultime ore.</summary>
    public const int EveningHours = 6;

    /// <summary>
    /// Stazioni che <paramref name="from"/> (null = l'operatore di prima) ha collegato in questa tornata e su questa banda e che
    /// l'operatore di adesso deve ancora fare, la più recente davanti; con chi altro ha fatto QSO. Solo lettura: non scrive niente.
    /// </summary>
    public static (string? From, List<string> Others, List<StationToDo> Stations) ToDo(ScoringEngine e, IReadOnlyCollection<Qso> log, string band, DateTime nowUtc, string? from = null)
    {
        var since = ContestRounds.LastStarted(e.Def, band, nowUtc) is { } p && p.Has(nowUtc) ? p.Start : nowUtc.AddHours(-EveningHours);
        var evening = log.Where(q => q.TimeUtc >= since && !q.XQso && q.Band.Equals(band, StringComparison.OrdinalIgnoreCase)).OrderByDescending(q => q.TimeUtc).ToList();
        var theirs = evening.Where(q => !e.IsMine(q)).ToList();
        var others = theirs.Select(e.OperatorOf).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        from = others.FirstOrDefault(o => from == null || o.Equals(from, StringComparison.OrdinalIgnoreCase)) ?? others.FirstOrDefault();
        // un QSO rimasto senza locatore non è fatto: la stazione resta nell'elenco
        var done = evening.Where(q => e.IsMine(q) && !e.IsVoid(q)).Select(q => q.Call).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var list = theirs.Where(q => e.OperatorOf(q).Equals(from, StringComparison.OrdinalIgnoreCase) && !done.Contains(q.Call)).DistinctBy(q => q.Call.ToUpperInvariant())
            .Select(q => new StationToDo(q.Call, q.RcvdExch.LastOrDefault(x => x is { Length: >= 4 } && Locator.IsValid(x))?.ToUpperInvariant() ?? "", q.TimeUtc)).ToList();
        return (from, others, list);
    }
}
