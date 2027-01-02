// YA-CONTEST — GPL-3.0-or-later
// Password e chiavi nel file delle impostazioni: nel programma sono in chiaro, sul disco cifrate. Si lavora sul testo JSON, così vale per ogni
// voce che dal nome (o dall'indirizzo) è un segreto, anche dentro gli elenchi, e per il file del modulo VHF.
//   "QrzPassword": "pippo"   →   "QrzPassword": "", "CifraQrzPassword": "w1:AQAA…"
// La voce di sempre resta, vuota: una versione vecchia (0.9.x) la trova vuota e non prova a entrare con la cifra, e ignora quella nuova.
// Una cifra che qui non si apre (profilo di un altro PC) non si butta: accanto si mette quella di questo PC, e di là vale ancora la sua.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace YaContest.Core.Data;

public sealed class SettingsSecrets
{
    /// <summary>Davanti al nome della voce: la fine («…Password», «…Key») resta, e il registro dettagliato la riconosce come prima.</summary>
    public const string Mark = "Cifra";
    const int OtherPcs = 3;   // cifre di altri PC da conservare per ogni voce

    static readonly JsonSerializerOptions Out = new() { WriteIndented = true };
    readonly ISecretProtector _p;
    readonly object _gate = new();
    readonly Dictionary<string, string> _entry = new(StringComparer.Ordinal);      // in chiaro → cifra: la stessa a ogni salvataggio, o due copie aperte se la cambierebbero a vicenda
    readonly Dictionary<string, string[]> _foreign = new(StringComparer.Ordinal);  // voce → cifre che qui non si aprono
    readonly Dictionary<string, string> _lost = new(StringComparer.Ordinal);       // voce rimasta vuota → le sue cifre
    readonly HashSet<string> _seen = new(StringComparer.Ordinal);                  // voci che nel file hanno già la cifra

    public SettingsSecrets(ISecretProtector protector) => _p = protector;
    /// <param name="profile">Cartella del profilo.</param>
    public static SettingsSecrets For(string profile) => new(SystemProtector.For(profile));

    /// <summary>L'ultimo salvataggio ha lasciato qualcosa in chiaro: il sistema non ha cifrato.</summary>
    public bool LeftClear { get; private set; }

    /// <summary>Il nome di una voce (di testo) dice che è una password o una chiave. Utenti, e-mail e indirizzi no: sono dati personali, non segreti.</summary>
    public static bool IsSecret(string name)
    {
        bool Has(string w) => name.Contains(w, StringComparison.OrdinalIgnoreCase);
        bool Ends(string w) => name.EndsWith(w, StringComparison.OrdinalIgnoreCase);
        return !name.StartsWith(Mark, StringComparison.Ordinal) && !Ends("PublicKey") && (Has("Password") || Has("Passphrase") || Has("Pwd") || Has("Secret") || Has("Token") || Ends("Key") || Ends("Pass"));
    }

    static string? Text(JsonNode? n) => n is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;
    /// <summary>Un operatore resta lui anche se l'elenco cambia ordine.</summary>
    static string At(JsonNode? item, int i) => item is JsonObject o && o.TryGetPropertyValue("Call", out var c) && Text(c) is { Length: > 0 } call ? call : i.ToString();

    // ------------------------------------------------------------------ dal disco
    /// <summary>Il testo letto dal disco con password e chiavi in chiaro. Quello che qui non si apre resta vuoto: lo dice <see cref="Lost"/>.</summary>
    public string Open(string json)
    {
        lock (_gate)
            try { return JsonNode.Parse(json) is JsonObject root && OpenIn(root, "") ? root.ToJsonString(Out) : json; }
            catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException) { return json; }   // rotto: lo dice chi lo legge
    }

    bool OpenIn(JsonNode? n, string path)
    {
        bool any = false;
        if (n is JsonArray a) for (int i = 0; i < a.Count; i++) any |= OpenIn(a[i], $"{path}[{At(a[i], i)}].");
        if (n is not JsonObject o) return any;
        foreach (var (k, v) in o.ToList())
            if (k.Length > Mark.Length && k.StartsWith(Mark, StringComparison.Ordinal) && Text(v) is { } entries) { o.Remove(k); OpenOne(o, k[Mark.Length..], path, entries); any = true; }
            else any |= OpenIn(v, v is JsonObject ? path + k + "." : path + k);
        return any;
    }

    void OpenOne(JsonObject o, string name, string path, string entries)
    {
        var at = path + name; string? plain = null; var others = new List<string>();
        foreach (var e in entries.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            if (_p.Unprotect(e) is not { } t) others.Add(e);
            else if (plain == null) { plain = t; _entry[t] = e; }
        _seen.Add(at); _lost.Remove(at);
        if (others.Count > 0) _foreign[at] = others.ToArray(); else _foreign.Remove(at);
        if (o[name] is JsonArray list)
        {
            // degli indirizzi sono cifrati solo quelli con una password dentro: gli altri sono già lì
            if (plain != null) { foreach (var u in JsonSerializer.Deserialize<string[]>(plain) ?? Array.Empty<string>()) if (!list.Any(x => Text(x) == u)) list.Add((JsonNode?)u); }   // non Add<string>: ToJsonString con opzioni senza resolver darebbe errore
            else if (others.Count > 0) _lost[at] = string.Join(" ", others);
        }
        else if (Text(o[name]) is { Length: > 0 }) { }   // in chiaro: l'ha scritta dopo una versione vecchia, e vale lei
        else if (plain != null) o[name] = plain;
        else if (others.Count > 0) _lost[at] = string.Join(" ", others);
    }

    // ------------------------------------------------------------------ verso il disco
    /// <summary>Il testo da scrivere, con password e chiavi cifrate. Quello che il sistema non sa cifrare resta in chiaro: non si perde niente.</summary>
    public string Seal(string json)
    {
        lock (_gate)
        {
            LeftClear = false;
            if (JsonNode.Parse(json) is not JsonObject root) return json;
            SealIn(root, "");
            return root.ToJsonString(Out);
        }
    }

    void SealIn(JsonNode? n, string path)
    {
        if (n is JsonArray a) for (int i = 0; i < a.Count; i++) SealIn(a[i], $"{path}[{At(a[i], i)}].");
        if (n is not JsonObject o) return;
        foreach (var (k, v) in o.ToList())
        {
            var at = path + k;
            if (Text(v) is { } s)
            {
                bool hide = IsSecret(k) || Diag.UrlSecrets.Has(s);
                var e = hide && s.Length > 0 ? Entry(s) : null;
                if (e != null) o[k] = "";
                if (hide || _seen.Contains(at)) Put(o, k, at, e);
            }
            else if (v is JsonArray list && (_seen.Contains(at) || list.Any(x => Diag.UrlSecrets.Has(Text(x)))))
            {
                var hide = list.Where(x => Diag.UrlSecrets.Has(Text(x))).ToList();
                var e = hide.Count > 0 ? Entry(JsonSerializer.Serialize(hide.Select(x => Text(x)!))) : null;
                if (e != null) foreach (var x in hide) list.Remove(x);
                Put(o, k, at, e);
            }
            else SealIn(v, v is JsonObject ? at + "." : at);
        }
    }

    void Put(JsonObject o, string name, string at, string? mine)
    {
        var all = (mine == null ? Array.Empty<string>() : new[] { mine }).Concat((_foreign.GetValueOrDefault(at) ?? Array.Empty<string>()).Take(OtherPcs)).ToList();
        // vuota ma scritta: se la voce mancasse, unendo le modifiche di due copie aperte resterebbe la cifra di prima
        if (all.Count > 0 || _seen.Contains(at)) { o[Mark + name] = string.Join(" ", all); _seen.Add(at); }
    }

    string? Entry(string plain)
    {
        if (_entry.TryGetValue(plain, out var e)) return e;
        // si riapre subito: una cifra che non torna indietro sarebbe una password persa
        if (_p.Protect(plain) is { } made && !made.Contains(' ') && _p.Unprotect(made) == plain) return _entry[plain] = made;
        LeftClear = true;
        return null;
    }

    // ------------------------------------------------------------------ che cosa dire
    /// <summary>Voci (nome, senza percorso) che non si sono aperte e sono rimaste vuote.</summary>
    public IReadOnlyList<string> Lost { get { lock (_gate) return _lost.Keys.Select(Name).Distinct().OrderBy(x => x, StringComparer.Ordinal).ToList(); } }
    public bool IsLost(string name) { lock (_gate) return _lost.Keys.Any(k => Name(k) == name); }
    static string Name(string at) => at[(at.LastIndexOf('.') + 1)..];

    /// <summary>L'avviso sulle password da riscrivere; null se non c'è o se è già stato dato su questo PC per queste stesse cifre.</summary>
    /// <param name="told">Avvisi già dati: si aggiorna qui e si salva nelle impostazioni.</param>
    public string? LostNotice(List<string> told, string pc)
    {
        lock (_gate)
        {
            var now = _lost.Select(x => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{pc}|{x.Key}|{x.Value}")))[..12]).ToList();
            var fresh = now.Where(x => !told.Contains(x)).ToList();
            if (fresh.Count == 0) return null;
            told.AddRange(fresh);
            if (told.Count > 60) told.RemoveRange(0, told.Count - 60);
            var names = _lost.Keys.Select(Name).Distinct().ToList();
            return "Queste password e chiavi sono cifrate per un altro PC o per un altro utente, e qui non si leggono:\n\n• " + string.Join("\n• ", names.Select(Label).Distinct().OrderBy(x => x, StringComparer.Ordinal))
                + "\n\nI campi sono vuoti: con quei servizi non ci si collega finché non le riscrivi (Impostazioni › Radio e Impostazioni › Rete). Il resto delle impostazioni è al suo posto."
                + (names.Contains("MultiOpKey") ? " Nel multi-operatore questo PC si presenta come nuovo: va accettato una volta." : "")
                + "\n\nSuccede con un profilo copiato da un altro PC, o dopo aver reinstallato il sistema. Se il profilo torna sul PC di prima, là si leggono ancora.";
        }
    }

    /// <summary>Dove sono le password su questo PC, per la finestra delle impostazioni.</summary>
    public string Describe()
    {
        const string clear = "Le password restano in chiaro nel file delle impostazioni: non darlo ad altri.";
        bool left; lock (_gate) left = LeftClear;
        return left ? "Il sistema non ha potuto cifrare password e chiavi. " + clear : _p.Guard switch
        {
            SecretGuard.Windows => "Le cifra Windows: le leggi solo tu, su questo PC. Su un altro PC si riscrivono.",
            SecretGuard.Keychain => "Sono cifrate, e la chiave è nel Portachiavi del Mac: le leggi solo tu, su questo Mac. Su un altro si riscrivono.",
            SecretGuard.UserFile => "Questo sistema non custodisce password: sono cifrate con una chiave che sta in un file accanto alle impostazioni, leggibile solo dal tuo utente. Chi entra col tuo utente le può leggere. Su un altro PC si riscrivono.",
            SecretGuard.OpenFile => "⚠ Sono cifrate, ma la chiave sta in un file che su questo disco possono leggere anche gli altri utenti: tieni il profilo nella tua cartella personale.",
            _ => "Questo sistema non custodisce password. " + clear,
        };
    }

    static readonly Dictionary<string, string> Labels = new(StringComparer.Ordinal)
    {
        ["RigLanPassword"] = "Radio in rete (password)", ["RemoteKey"] = "Stazione remota (abbinamento)",
        ["QrzPassword"] = "QRZ.com (password)", ["QrzLogbookKey"] = "QRZ.com (chiave del logbook)", ["LogbookKey"] = "QRZ.com (chiavi degli operatori)",
        ["ClubLogPassword"] = "Club Log (password)", ["ClubLogApiKey"] = "Club Log (chiave)",
        ["CosbPassword"] = "Punteggio online, contestonlinescore.com (password)", ["ContestRunPassword"] = "Punteggio online, contest.run (password)",
        ["CustomPassword"] = "Punteggio online, altri server (password)", ["CustomUrls"] = "Punteggio online, altri server (indirizzi con una password o una chiave)",
        ["MultiOpSecret"] = "Multi-operatore (parola segreta)", ["MultiOpKey"] = "Multi-operatore (chiave di questo PC)",
        ["KstPassword"] = "ON4KST (password)", ["VrsUrl"] = "Server VRS (indirizzo)", ["VrsPassword"] = "Server VRS (password)",
        ["AirplanesLiveKey"] = "airplanes.live (chiave)", ["OpenSkyClientSecret"] = "OpenSky (chiave)",
    };
    public static string Label(string name) => Labels.GetValueOrDefault(name, name);
}
