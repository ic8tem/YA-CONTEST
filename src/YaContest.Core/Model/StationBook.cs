// YA-CONTEST — GPL-3.0-or-later
// Più stazioni sullo stesso PC: il proprio nominativo, quello di sezione, uno speciale. L'elenco sta in stazioni.json, che nasce con la
// seconda stazione; quella in uso è anche in impostazioni.json (GeneralCall, GeneralLocator, General), dove la cercano le versioni 0.9.x.
// Ogni log ha i suoi dati scritti dentro: da qui non li si cambia mai. Solo dati e regole, senza finestre.
using System.Text.Json;
using System.Text.Json.Nodes;
using YaContest.Core.Export;

namespace YaContest.Core.Model;

public sealed class StationProfile
{
    public StationInfo Info { get; set; } = new();
    /// <summary>Nome del file del suo log di stazione. Resta quello anche se il nominativo si corregge.</summary>
    public string StationLog { get; set; } = "";
    /// <summary>Dati e categoria scelti con questa stazione, contest per contest, mentre se ne usa un'altra. Qui non si guardano.</summary>
    public Dictionary<string, JsonObject> Contests { get; set; } = new();
}

public sealed class StationBook
{
    /// <summary>Il log di stazione di sempre: è della stazione che c'era prima dell'elenco.</summary>
    public const string FirstLog = "STATION_log.yalog";

    /// <summary>Chiave («s1», «s2»…) → stazione: non un elenco, così due copie del programma aperte insieme non si cancellano le voci.</summary>
    public Dictionary<string, StationProfile> Stations { get; set; } = new();
    /// <summary>Chiave della stazione in uso.</summary>
    public string Now { get; set; } = "";
    /// <summary>Nominativo della stazione che c'era prima dell'elenco: sono suoi il log di stazione di sempre, i log vecchi senza nominativo e la chiave QRZ.</summary>
    public string First { get; set; } = "";
    /// <summary>Nome del file WAV → nominativi per cui va bene.</summary>
    public Dictionary<string, List<string>> Voices { get; set; } = new();

    /// <summary>Più di una stazione: solo allora si vede qualcosa.</summary>
    public bool Many => Stations.Count > 1;
    public bool IsDefault => Stations.Count == 0;
    public StationProfile? Current => Stations.GetValueOrDefault(Now);

    // ------------------------------------------------------------------ file
    static readonly JsonSerializerOptions Opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true, IgnoreReadOnlyProperties = true };
    public string ToText() => JsonSerializer.Serialize(this, Opts);

    /// <summary>Null se il testo non è un elenco di stazioni.</summary>
    public static StationBook? Parse(string text)
    {
        try
        {
            if (JsonSerializer.Deserialize<StationBook>(text, Opts) is not { } b) return null;
            b.Stations ??= new(); b.Voices ??= new(); b.Now ??= ""; b.First ??= "";
            foreach (var (k, v) in b.Stations.ToList())
                if (v?.Info == null) b.Stations.Remove(k); else { v.Contests ??= new(); v.StationLog ??= ""; }
            return b;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException or InvalidOperationException) { return null; }
    }

    // ------------------------------------------------------------------ elenco
    static string Up(string s) => s.Trim().ToUpperInvariant();
    static bool Eq(string a, string b) => Up(a) == Up(b);

    /// <summary>Le stazioni nell'ordine in cui sono state aggiunte.</summary>
    public IEnumerable<(string Id, StationProfile Station)> InOrder =>
        Stations.OrderBy(x => int.TryParse(x.Key.AsSpan(Math.Min(1, x.Key.Length)), out var n) ? n : int.MaxValue).ThenBy(x => x.Key, StringComparer.Ordinal).Select(x => (x.Key, x.Value));

    /// <summary>Aggiunge una stazione e ne restituisce la chiave; quella in uso non cambia. La prima volta entra anche <paramref name="inUse"/>, la stazione che c'era già.</summary>
    public string Add(StationInfo s, StationInfo inUse)
    {
        if (Stations.Count == 0) { First = Up(inUse.Call); Now = Put(inUse, FirstLog); }
        return Put(s, LogFor(s.Call));
    }

    string Put(StationInfo s, string log)
    {
        int n = 1; while (Stations.ContainsKey("s" + n)) n++;
        Stations["s" + n] = new StationProfile { Info = s.Copy(), StationLog = log };
        return "s" + n;
    }

    string LogFor(string call)
    {
        bool Used(string f) => Stations.Values.Any(x => x.StationLog.Equals(f, StringComparison.OrdinalIgnoreCase));
        if (Eq(call, First) && !Used(FirstLog)) return FirstLog;   // tolta e rimessa: ritrova il suo log
        var bad = Path.GetInvalidFileNameChars();
        var name = "STATION_" + string.Concat(Up(call).Select(c => c is '/' or '\\' ? '-' : bad.Contains(c) || c is ' ' or '_' ? '-' : c));
        var f = name + "_log.yalog";
        for (int i = 2; Used(f); i++) f = $"{name}-{i}_log.yalog";
        return f;
    }

    /// <summary>I dati nuovi di una stazione. I log già fatti restano com'erano.</summary>
    public void Edit(string id, StationInfo s)
    {
        if (!Stations.TryGetValue(id, out var p)) return;
        if (p.StationLog == FirstLog) First = Up(s.Call);
        p.Info = s.Copy();
    }

    /// <summary>Perché una stazione non si può togliere; null se si può.</summary>
    public string? CannotRemove(string id) => !Stations.ContainsKey(id) ? "Questa stazione non c'è più." : Stations.Count == 1 ? "È l'unica stazione: si può solo cambiare."
        : id == Now ? $"{Stations[id].Info.Call} è la stazione in uso: apri prima un contest o un log di un'altra." : null;
    public bool Remove(string id) => CannotRemove(id) == null && Stations.Remove(id);

    /// <summary>Un nominativo sta nell'elenco una volta sola: dal nominativo del log si deve capire quale stazione è.</summary>
    public string? CannotUse(string call, string? id) =>
        Stations.Any(x => x.Key != id && Eq(x.Value.Info.Call, call)) ? $"{Up(call)} è già nell'elenco delle stazioni." : null;

    /// <summary>
    /// All'avvio e a ogni salvataggio: in uso c'è la stazione di impostazioni.json. Se una 0.9.x ne ha scritta un'altra, si passa a quella;
    /// se non era nell'elenco ci entra, e quella di prima resta. Vero se la stazione in uso è cambiata.
    /// </summary>
    public bool Follow(StationInfo general)
    {
        if (Stations.Count == 0 || general.Call.Trim().Length == 0) return false;
        var was = Now;
        if (Current is { } c && (Eq(c.Info.Call, general.Call) || !Many)) { Edit(Now, general); return false; }
        Now = Stations.FirstOrDefault(x => Eq(x.Value.Info.Call, general.Call)).Key ?? Put(general, LogFor(general.Call));
        Edit(Now, general);
        return Now != was;
    }

    // ------------------------------------------------------------------ quale stazione
    /// <summary>La stazione di un log, dal nominativo che ha scritto dentro: uguale, oppure lo stesso con un'aggiunta («/P», «EA8/»). Null se non è di nessuna.</summary>
    public string? Match(string call)
    {
        if (call.Trim().Length == 0) return null;
        if (Stations.FirstOrDefault(x => Eq(x.Value.Info.Call, call)).Key is { } same) return same;
        if (Current is { } c && Same(c.Info.Call, call)) return Now;
        return InOrder.FirstOrDefault(x => Same(x.Station.Info.Call, call)).Id;
    }

    /// <summary>La stazione di cui questo file è il log di stazione; null se non è di nessuna.</summary>
    public string? OfStationLog(string fileName) => Stations.FirstOrDefault(x => x.Value.StationLog.Equals(fileName, StringComparison.OrdinalIgnoreCase)).Key;

    /// <summary>La stazione di prima dell'elenco, se c'è ancora.</summary>
    public string? FirstId => Stations.FirstOrDefault(x => Eq(x.Value.Info.Call, First)).Key;

    /// <summary>È il log di stazione di una stazione tolta dall'elenco: non si apre, i QSO nuovi ci finirebbero col nominativo di un'altra.</summary>
    public bool IsOrphanLog(string fileName) => Stations.Count > 0 && OfStationLog(fileName) == null
        && fileName.StartsWith("STATION_", StringComparison.OrdinalIgnoreCase) && fileName.EndsWith("_log.yalog", StringComparison.OrdinalIgnoreCase);

    /// <summary>Nome del file del log di stazione della stazione in uso.</summary>
    public string StationLogNow => Current?.StationLog is { Length: > 0 } f ? f : FirstLog;

    // ------------------------------------------------------------------ conti in rete
    /// <summary>Lo stesso nominativo, a parte le aggiunte.</summary>
    public static bool Same(string a, string b) => EdiChecker.BaseCall(a) == EdiChecker.BaseCall(b);
    /// <summary>Un conto (o una chiave) di <paramref name="account"/> va bene per i QSO di <paramref name="station"/>? Vuoto = il conto non dice di chi è.</summary>
    public static bool Mine(string account, string station) => account.Trim().Length == 0 || Same(account, station);

    // ------------------------------------------------------------------ voce registrata
    static string VoiceKey(string file) => file[(file.LastIndexOfAny(new[] { '/', '\\' }) + 1)..].Trim().ToLowerInvariant();

    /// <summary>I file mai visti sono della stazione in uso: di quando c'era solo lei, o scelti adesso.</summary>
    public void LearnVoices(IEnumerable<string> files)
    {
        if (!Many || Current is not { } c) return;
        foreach (var k in files.Select(VoiceKey)) if (k.Length > 0) Voices.TryAdd(k, new() { Up(c.Info.Call) });
    }

    /// <summary>File appena registrato: dice il nominativo di adesso, non più quello di prima.</summary>
    public void Recorded(string file, string call) { if (Many && VoiceKey(file) is { Length: > 0 } k) Voices[k] = new() { Up(call) }; }

    /// <summary>L'operatore ha detto che questi file vanno bene anche per <paramref name="call"/>.</summary>
    public void VoicesFit(IEnumerable<string> files, string call)
    {
        foreach (var k in files.Select(VoiceKey).Distinct()) if (Voices.TryGetValue(k, out var l) && !l.Any(x => Same(x, call))) Voices[k] = l.Append(Up(call)).ToList();
    }

    /// <summary>Fra i messaggi (tasto, file) quelli registrati per un'altra stazione, e per quale.</summary>
    public List<(string Key, string File, string Call)> OtherVoices(IEnumerable<(string Key, string File)> messages, string call) =>
        !Many || call.Length == 0 ? new() : messages.Where(m => m.File.Length > 0 && Voices.TryGetValue(VoiceKey(m.File), out var l) && l.Count > 0 && !l.Any(x => Same(x, call)))
            .Select(m => (m.Key, m.File, Voices[VoiceKey(m.File)][0])).ToList();
}
