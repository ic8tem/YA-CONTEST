// YA-CONTEST — GPL-3.0-or-later
// Dati di base di un log (nominativo, locatore, intestazione Cabrillo ed EDI, categoria). Ogni log ha i suoi: stanno anche
// dentro il file .yalog, così riaprendolo tornano quelli con cui è stato fatto. Solo dati, senza Avalonia: lo usano anche i test.
using System.Text.Json;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>Un operatore che in questo log usa il suo nominativo (IAC in gruppo). Quello che è vuoto è come per il log.</summary>
public sealed class GroupOperator
{
    public string Call { get; set; } = "";
    public string Locator { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    /// <summary>Codice della sua sezione (PClub).</summary>
    public string Club { get; set; } = "";
    public double? PowerW { get; set; }
    /// <summary>Sottocategoria nelle note del file EDI.</summary>
    public string Remark { get; set; } = "";
    /// <summary>Sezioni scelte per i suoi file, banda per banda.</summary>
    public Dictionary<string, string> EdiSections { get; set; } = new();
    /// <summary>Nominativi scritti prima di una correzione: i QSO fatti con quelli sono suoi.</summary>
    public List<string> Was { get; set; } = new();
    /// <summary>Arrivato con un QSO (dalla rete o da un file) e non ancora dichiarato qui: i suoi dati sono da completare.</summary>
    public bool Unknown { get; set; }
}

public sealed class ContestHeader
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Club { get; set; } = "";
    public string Operators { get; set; } = "";
    public string Category { get; set; } = "SINGLE-OP ALL HIGH";
    /// <summary>Contest con log EDI: sezione del regolamento (id della categoria, es. "01", "1E", "S1", "SO"), scritta in PSect.</summary>
    public string EdiSection { get; set; } = "";
    /// <summary>Sezione scelta a mano per una banda (banda → id della categoria); le bande assenti seguono <see cref="EdiSection"/>.</summary>
    public Dictionary<string, string> EdiSections { get; set; } = new();
    /// <summary>Operatori di una banda accettati dal confronto col log (banda → nominativi); le bande assenti seguono <see cref="Operators"/>.</summary>
    public Dictionary<string, string> EdiOperators { get; set; } = new();
    /// <summary>Gli altri operatori, dove ognuno usa il suo nominativo; il titolare del log è in <see cref="Call"/>.</summary>
    public List<GroupOperator> Group { get; set; } = new();
    /// <summary>Chi del gruppo opera adesso; vuoto = il titolare.</summary>
    public string OnAir { get; set; } = "";
    /// <summary>Sottocategoria del titolare nelle note del file EDI.</summary>
    public string EdiRemark { get; set; } = "";
    /// <summary>Nominativo e locatore usati in questo contest; vuoti = quelli generali di Impostazioni › Stazione.</summary>
    public string Call { get; set; } = "";
    public string Locator { get; set; } = "";
    /// <summary>Bande e modi che usi in questo contest (vuoto = tutti quelli del regolamento).</summary>
    public List<string> Bands { get; set; } = new();
    public List<string> Modes { get; set; } = new();
    // altri dati della stazione che cambiano col posto o col contest; null = quelli generali
    public int? CqZone { get; set; }
    public int? ItuZone { get; set; }
    public string? Section { get; set; }
    public string? Province { get; set; }
    public string? AriAsc { get; set; }
    public string? IotaRef { get; set; }
    /// <summary>Log «Attivazione»: le mie referenze («IT-1234, IFF-0001»); valgono per i QSO da adesso in poi.</summary>
    public string? MyRefs { get; set; }
    public string? MemberNr { get; set; }
    public double? PowerW { get; set; }
    public string? Antenna { get; set; }
    public string? Address { get; set; }

    /// <summary>
    /// Le scelte fatte banda per banda nella finestra EDI valgono per il log in cui sono state fatte e per i dati di allora: un log nuovo
    /// riparte da zero, e chi cambia la sezione o gli operatori vuole quelli nuovi su tutte le bande.
    /// </summary>
    public void DropBandChoices(bool newLog, string oldSection, string oldOperators)
    {
        if (newLog || EdiSection != oldSection) EdiSections.Clear();
        if (newLog || Operators != oldOperators) EdiOperators.Clear();
        if (!newLog) return;
        OnAir = "";   // un log nuovo lo comincia il titolare
        foreach (var g in Group) g.EdiSections.Clear();
    }

    /// <summary>
    /// Nominativi corretti su un'altra postazione (vecchio → nuovo), tutti insieme: titolare, gruppo e operatore di turno. Chi non è in questo
    /// log non c'entra. Il titolare resta com'è se il nominativo nuovo qui è di un altro operatore dichiarato. Restituisce quelli che qui valgono.
    /// </summary>
    public Dictionary<string, string> Correct(IReadOnlyDictionary<string, string> corrected, string owner)
    {
        static bool Eq(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
        var to = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); foreach (var (a, b) in corrected) if (!Eq(a, b) && b.Trim().Length > 0) to[a] = b.Trim().ToUpperInvariant();
        var done = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string Now(string c) => to.TryGetValue(c, out var n) ? n : c;
        var me = Now(owner);
        if (!Eq(me, owner)) { if (Group.Any(g => !g.Unknown && Eq(Now(g.Call), me))) me = owner; else done[owner] = me; }
        // due voci per la stessa persona: resta quella dichiarata, e fra due quella che il nominativo giusto ce l'aveva già
        var group = Clone().Group.Select((g, i) => (G: g, Order: i, Was: g.Call)).Where(x => !Eq(x.Was, owner)).ToList();
        foreach (var x in group) if (to.ContainsKey(x.Was)) { x.G.Call = Now(x.Was); done[x.Was] = x.G.Call; }
        if (done.Count == 0) return done;
        Group = group.Where(x => !Eq(x.G.Call, me)).GroupBy(x => x.G.Call, StringComparer.OrdinalIgnoreCase)
            .Select(l => l.OrderBy(x => x.G.Unknown).ThenBy(x => Eq(x.Was, x.G.Call) ? 0 : 1).First()).OrderBy(x => x.Order).Select(x => x.G).ToList();
        if (!Eq(me, owner)) Call = me;
        OnAir = Operator(Now(OnAir))?.Call ?? "";
        return done;
    }

    /// <summary>I dati per un log vuoto dello stesso contest; <paramref name="call"/> vuoto = lo stesso nominativo.</summary>
    public ContestHeader ForNewLog(string call)
    {
        var h = Clone();
        if (call.Length > 0) h.Call = call;
        h.EdiOperators.Clear();   // erano di chi ha fatto i QSO dell'altro log
        h.OnAir = "";             // un log nuovo lo comincia il titolare
        return h;
    }

    /// <summary>Un log nuovo di un altro titolare: se era nel gruppo ne esce, e ci entra quello di prima coi suoi dati.</summary>
    public void TakeOver(string newOwner, ContestHeader old)
    {
        if (Group.RemoveAll(g => g.Call.Equals(newOwner, StringComparison.OrdinalIgnoreCase)) == 0 || old.Call.Length == 0) return;
        Group.Insert(0, new GroupOperator { Call = old.Call, Locator = old.Locator, Name = old.Name, Email = old.Email, Club = old.Club, PowerW = old.PowerW, Remark = old.EdiRemark });
        OnAir = "";
    }

    public ContestHeader Clone() => JsonSerializer.Deserialize<ContestHeader>(JsonSerializer.Serialize(this))!;

    /// <summary>Mette questi dati in <paramref name="st"/>; quelli non scelti vengono da <paramref name="general"/>.</summary>
    public void ApplyTo(StationInfo st, StationInfo general)
    {
        st.Name = Name; st.Email = Email; st.Club = Club; st.Operators = Operators;
        var call = Call.Length > 0 ? Call : general.Call;
        if (!string.Equals(st.Call, call, StringComparison.OrdinalIgnoreCase)) { st.Country = ""; st.Continent = ""; }
        st.Call = call; st.Locator = Locator.Length > 0 ? Locator : general.Locator;
        st.CqZone = CqZone ?? general.CqZone; st.ItuZone = ItuZone ?? general.ItuZone;
        st.Section = Section ?? general.Section; st.Province = Province ?? general.Province; st.AriAsc = AriAsc ?? general.AriAsc;
        st.IotaRef = IotaRef ?? general.IotaRef; st.IsIsland = st.IotaRef.Length > 0; st.MemberNr = MemberNr ?? general.MemberNr;
        st.PowerW = PowerW ?? general.PowerW; st.Antenna = Antenna ?? general.Antenna; st.Address = Address ?? general.Address;
    }

    public GroupOperator? Operator(string call) => Group.FirstOrDefault(g => g.Call.Equals(call, StringComparison.OrdinalIgnoreCase));

    /// <summary>I dati di un operatore del gruppo sopra quelli del log, già in <paramref name="st"/>; il titolare li lascia come sono.</summary>
    public void ApplyOperator(StationInfo st, string call)
    {
        if (Operator(call) is not { } g) return;
        st.Call = g.Call; st.Operators = "";
        st.Name = g.Name; st.Email = g.Email; st.Club = g.Club;   // vuoti: nel file dell'altro non vanno quelli del titolare
        if (g.Locator.Length > 0) st.Locator = g.Locator;
        if (g.PowerW is double w) st.PowerW = w;
    }

    /// <summary>Copia con tutti i dati scritti per esteso, da tenere nel log: non cambia più se si cambia la stazione generale.</summary>
    public ContestHeader Resolved(StationInfo general)
    {
        var st = new StationInfo(); ApplyTo(st, general);
        var h = Clone();
        h.Call = st.Call; h.Locator = st.Locator; h.CqZone = st.CqZone; h.ItuZone = st.ItuZone; h.Section = st.Section; h.Province = st.Province;
        h.AriAsc = st.AriAsc; h.IotaRef = st.IotaRef; h.MemberNr = st.MemberNr; h.PowerW = st.PowerW; h.Antenna = st.Antenna; h.Address = st.Address;
        return h;
    }

    /// <summary>Toglie i dati uguali a quelli generali: seguiranno quelli nuovi se la stazione generale cambia.</summary>
    public void Unpin(StationInfo g)
    {
        static bool Eq(string? a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        if (Eq(Call, g.Call)) Call = "";
        if (Eq(Locator, g.Locator)) Locator = "";
        if (CqZone == g.CqZone) CqZone = null;
        if (ItuZone == g.ItuZone) ItuZone = null;
        if (Eq(Section, g.Section)) Section = null;
        if (Eq(Province, g.Province)) Province = null;
        if (Eq(AriAsc, g.AriAsc)) AriAsc = null;
        if (Eq(IotaRef, g.IotaRef)) IotaRef = null;
        if (Eq(MemberNr, g.MemberNr)) MemberNr = null;
        if (PowerW == g.PowerW) PowerW = null;
        if (Eq(Antenna, g.Antenna)) Antenna = null;
        if (Eq(Address, g.Address)) Address = null;
    }
}

/// <summary>Nomi dei file: dal nome si riconoscono contest, nominativo e locatore.</summary>
public static class LogNames
{
    /// <summary>«IC8TEM/P» → «IC8TEM-P»: la barra non può stare nel nome di un file.</summary>
    static string Safe(string s)
    {
        var bad = Path.GetInvalidFileNameChars();
        return string.Concat(s.Trim().ToUpperInvariant().Select(c => c is '/' or '\\' ? '-' : bad.Contains(c) || c is ' ' or '_' ? '-' : c));
    }

    static string Join(params string[] p) => string.Join("_", p.Where(x => x.Length > 0));

    /// <summary>Inizio del nome del log: CONTEST_NOMINATIVO_LOCATORE.</summary>
    public static string Stem(string contestId, string call, string locator) => Join(contestId, Safe(call), Safe(locator));

    /// <summary>Log nuovo: CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog.</summary>
    public static string NewLog(string contestId, string call, string locator, DateTime utc) => $"{Stem(contestId, call, locator)}_{utc:yyyyMMdd_HHmm}.yalog";

    /// <summary>Dà al log il nome nuovo, e con lui ai file che lo accompagnano. Se uno di questi non si sposta vale lo stesso: il log c'è.</summary>
    public static void Move(string log, string to, Action<Exception>? failed = null)
    {
        File.Move(log, to);
        foreach (var x in new[] { ".multiop.json", ".qtc.json", ".qtc2.json", ".qtctx.json", ".qtctx2.json" })
            try { if (File.Exists(log + x)) File.Move(log + x, to + x); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { failed?.Invoke(ex); }
    }

    /// <summary>File esportati: NOMINATIVO_LOCATORE_CONTEST_data del primo QSO (contest vuoto = senza).</summary>
    public static string Export(string call, string locator, string contestId, DateTime utc) =>
        Join(Safe(call.Trim().Length > 0 ? call : "LOG"), Safe(locator), contestId, utc.ToString("yyyyMMdd"));

    /// <summary>Contest di un log dal nome del file, il più lungo che combacia («QP_7QP_…» è QP_7QP, non QP); null se nessuno.</summary>
    public static string? ContestOf(string file, IEnumerable<string> ids)
    {
        var n = Path.GetFileNameWithoutExtension(file) + "_";
        return ids.Where(i => n.StartsWith(i + "_", StringComparison.OrdinalIgnoreCase)).OrderByDescending(i => i.Length).FirstOrDefault();
    }
}
