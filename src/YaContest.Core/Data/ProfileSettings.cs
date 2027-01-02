// YA-CONTEST — GPL-3.0-or-later
// Le impostazioni che passano da un PC a un altro: che cosa non parte mai (identità in rete), che cosa parte solo se lo si chiede
// (password e chiavi) e che cosa sul PC nuovo si sceglie di nuovo (porte, schede audio, programmi, cartelle). Niente file, solo testo JSON.
// I nomi si confrontano senza badare alle maiuscole, come fa il programma quando legge il file.
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using YaContest.Core.Diag;

namespace YaContest.Core.Data;

public static class ProfileSettings
{
    public const string Main = "impostazioni.json", Vhf = "modulo-vhf.json", Messages = "messaggi.json", Stations = "stazioni.json";
    /// <summary>File di impostazioni: non si copia com'è, si adatta alla partenza e all'arrivo.</summary>
    public static bool IsSettings(string name) => name is Main or Vhf or Messages or Stations;
    /// <summary>Al posto della cartella del profilo, che su ogni PC è diversa.</summary>
    public const string Here = "{profilo}/";

    /// <summary>L'identità di questo PC fra le postazioni in rete: non parte mai, neanche con le password. Due PC con la stessa chiave
    /// sarebbero lo stesso PC per gli altri; quello nuovo si presenta da solo e lo si accetta una volta.</summary>
    public static readonly string[] Identity = { "MultiOpKey", "MultiOpSecret", "MultiOpTrusted", "MultiOpEnabled", "MultiOpMaster", "MultiOpStation", "MultiOpInternet" };

    /// <summary>Posto delle finestre, disegno e versioni: di quel PC e basta, si tolgono senza dirlo.</summary>
    static readonly string[] Silent =
    {
        "PanX", "PanY", "PanW", "PanH", "NetWinX", "NetWinY", "NetWinW", "NetWinH", "X", "Y", "Width", "Height", "TropoMapX", "TropoMapY",
        "RenderMode", "LastAppVersion", "PreviousAppVersion", "LastAppUpdateCheck", "MissingLog", "LogByHandUtc",
        "Radio2",   // SO2R: porte e linee della seconda radio si rifanno tutte insieme
    };
    static readonly string[] Audio = { "AudioInDevice", "AudioOutDevice", "DenoiseOutDevice", "RemoteAudioOut", "RemoteMicIn" };

    /// <summary>Dati personali, non segreti: servono nei log da mandare e per collegarsi. Gli utenti («…User») restano: manca solo la password.</summary>
    static readonly string[] Personal = { "RemoteHost", "VrsUrl", "Address" };
    static readonly string[] MoreSecret = { "Passwd", "Passphrase", "Pwd" };

    static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["RigPort"] = "Porta della radio", ["PttPort"] = "Porta del PTT", ["CwPort"] = "Porta del CW", ["RttyFskPort"] = "Porta FSK della RTTY",
        ["AmpPort"] = "Porta dell'amplificatore", ["So2rPort"] = "Porta del dispositivo SO2R", ["RotorPort"] = "Porta del rotore", ["Port"] = "Porta del rotore",
        ["YaesuScopePort"] = "Porta dello scopio Yaesu", ["PttMethod"] = "PTT", ["CwKeyer"] = "Manipolazione CW", ["RttyTx"] = "Trasmissione RTTY",
        ["AudioInDevice"] = "Ingresso audio", ["AudioOutDevice"] = "Uscita audio", ["DenoiseOutDevice"] = "Uscita per l'ascolto",
        ["RemoteAudioOut"] = "Cuffie per la stazione remota", ["RemoteMicIn"] = "Microfono per la stazione remota",
        ["BackupFolder"] = "Cartella di copia", ["LotwTqslPath"] = "Programma TQSL", ["HamlibPath"] = "Libreria Hamlib", ["ExtIoDll"] = "Libreria ExtIO",
        ["Ic7610D3xxPath"] = "Libreria D3XX dell'IC-7610", ["Ft4222Path"] = "Libreria FT4222", ["DbPath"] = "Archivio di QLog", ["LiveTropoDir"] = "Cartella di LIVETROPOVHF",
        ["FontUi"] = "Carattere dell'interfaccia", ["WavPath"] = "Messaggio vocale", ["VoiceFolder"] = "Cartella con la voce di un operatore", ["LastLogFile"] = "Ultimo log aperto",
        ["QrzPassword"] = "QRZ.com (password)", ["QrzLogbookKey"] = "QRZ.com (chiave del logbook)", ["LogbookKey"] = "QRZ.com (chiavi degli operatori)",
        ["ClubLogPassword"] = "Club Log (password)", ["ClubLogApiKey"] = "Club Log (chiave)", ["RigLanPassword"] = "Radio in rete (password)",
        ["RemoteKey"] = "Stazione remota (abbinamento)", ["CosbPassword"] = "Punteggio online COSB (password)", ["ContestRunPassword"] = "Punteggio online ContestRun (password)",
        ["CustomUrls"] = "Punteggio online, altri server (indirizzi)", ["VrsUrl"] = "Server VRS (indirizzo)", ["CustomPassword"] = "Punteggio online, altri server (password)", ["KstPassword"] = "ON4KST (password)", ["VrsPassword"] = "Server VRS (password)",
        ["AirplanesLiveKey"] = "airplanes.live (chiave)", ["OpenSkyClientId"] = "OpenSky (identificativo)", ["OpenSkyClientSecret"] = "OpenSky (chiave)",
    };
    public static string Label(string name) => Labels.GetValueOrDefault(name, name);

    static bool Is(string name, string[] list) => list.Contains(name, StringComparer.OrdinalIgnoreCase);
    static bool Ends(string name, string end) => name.EndsWith(end, StringComparison.OrdinalIgnoreCase);

    /// <summary>Password o chiave: la regola del registro dettagliato, meno i dati personali, più qualche altro nome.</summary>
    public static bool IsSecret(string name) =>
        !Is(name, Personal) && !Ends(name, "Email") && !Ends(name, "User")
        && (DetailLog.IsPrivateName(name) || Ends(name, "Pass") || MoreSecret.Any(w => name.Contains(w, StringComparison.OrdinalIgnoreCase)));

    static bool IsPath(string name) => new[] { "Path", "Dll", "Exe", "Dir", "Folder", "File" }.Any(e => Ends(name, e)) && !Ends(name, "Profile");
    static bool IsPort(string name) => Ends(name, "Port");

    static readonly Regex Url = new(@"^([a-z][a-z0-9+.\-]*://)([^/?#]*@)?([^?#]*)([?#].*)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

    /// <summary>Un indirizzo senza utente, password e chiavi («https://utente:password@…», «…?key=…»); null se non ne ha.</summary>
    public static string? WithoutCredentials(string text) =>
        Url.Match(text.Trim()) is { Success: true } m && (m.Groups[2].Length > 0 || m.Groups[4].Length > 1) ? m.Groups[1].Value + m.Groups[3].Value : null;

    // ------------------------------------------------------------------ giro delle voci
    internal static JsonObject Parse(string json)
    {
        try { if (JsonNode.Parse(json) is JsonObject o) { _ = o.Count; return o; } }
        catch (Exception ex) when (ex is JsonException or ArgumentException) { }
        throw new InvalidDataException("il file delle impostazioni non si legge");
    }

    /// <summary>Ogni testo del file: nome della voce (per un elenco, quello dell'elenco), valore, e come cambiarlo (null = toglierlo).</summary>
    internal static void Walk(JsonNode? n, string name, Action<string, string, Action<string?>> f)
    {
        static string? Text(JsonNode? v) => v is JsonValue x && x.TryGetValue<string>(out var s) ? s : null;
        try
        {
            if (n is JsonObject o)
                foreach (var (k, v) in o.ToList())
                    if (Text(v) is { } s) f(k, s, t => { if (t == null) o.Remove(k); else o[k] = t; }); else Walk(v, k, f);
            else if (n is JsonArray a)
                for (int i = 0; i < a.Count; i++)
                { int at = i; if (Text(a[i]) is { } s) f(name, s, t => a[at] = t ?? ""); else Walk(a[i], name, f); }
        }
        catch (ArgumentException) { throw new InvalidDataException("il file delle impostazioni ha una voce scritta due volte"); }
    }

    internal static JsonNode? Drop(JsonObject o, string name)
    {
        JsonNode? had = null;
        foreach (var k in o.Select(p => p.Key).Where(k => k.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList()) { had ??= o[k]; o.Remove(k); }
        return had;
    }
    internal static string Value(JsonObject o, string name) => o.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase)).Value?.ToString() ?? "";
    internal static string Out(JsonObject o) => o.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

    /// <summary>Un percorso intero di Windows, di Linux o del Mac, qualunque sia il sistema che legge.</summary>
    public static bool IsRooted(string p) => p.Length > 0 && p[0] is '/' or '\\' || p.Length > 1 && p[1] == ':' && char.IsLetter(p[0]);

    /// <summary>Testo arrivato da fuori, da mostrare: corto e su una riga.</summary>
    public static string Show(string s)
    {
        s = string.Concat(s.Where(c => !char.IsControl(c)));
        return s.Length > 90 ? s[..90] + "…" : s;
    }

    // ------------------------------------------------------------------ partenza
    /// <param name="secrets">Anche password e chiavi.</param>
    /// <param name="pack">Un file del PC (percorso intero) che le impostazioni usano → nome nell'archivio, o null se non c'è più.</param>
    /// <param name="removed">Nomi delle voci segrete che restano fuori.</param>
    public static string ForTravel(string json, bool secrets, Func<string, string, string?> pack, ICollection<string> removed)
    {
        var root = Parse(json);
        foreach (var n in Identity) Drop(root, n);
        Walk(root, "", (name, text, set) =>
        {
            if (text.Trim().Length == 0) return;
            if (name.Equals("WavPath", StringComparison.OrdinalIgnoreCase))
            {
                if (!Path.IsPathRooted(text)) set(text.Replace('\\', '/'));
                else if (pack(text, "WAV") is { } wav) set(wav["WAV/".Length..]);   // non c'è più: resta scritto dov'era, e sul PC nuovo si dice
            }
            else if (name.Equals("LastLogFile", StringComparison.OrdinalIgnoreCase)) set(Path.IsPathRooted(text) && pack(text, "log") is { } log ? Here + log : null);
            else if (secrets) return;
            else if (IsSecret(name)) { set(null); if (!removed.Contains(name)) removed.Add(name); }
            else if (WithoutCredentials(text) is { } clean) { set(clean); if (!removed.Contains(name)) removed.Add(name); }
        });
        return Out(root);
    }

    // ------------------------------------------------------------------ arrivo
    /// <summary>Le impostazioni arrivate, adatte a questo PC. Il file non è fidato: niente identità, e nessun programma, libreria o cartella
    /// scelti da altri: si svuotano sempre, anche se qui ci fosse qualcosa con quel nome.</summary>
    /// <param name="main">Il file del programma; falso = quello del modulo VHF.</param>
    /// <param name="profile">Cartella del profilo di questo PC.</param>
    /// <param name="has">Il file con questo nome è nell'archivio?</param>
    /// <param name="notes">Che cosa va scelto di nuovo, con il valore di prima.</param>
    public static string ForThisPc(string json, bool main, string profile, Func<string, bool> has, ICollection<string> notes)
    {
        var root = Parse(json);
        foreach (var n in Identity.Concat(Silent)) Drop(root, n);
        foreach (var n in Audio)
            if (Drop(root, n)?.ToString() is { } v && v is not ("" or "-1")) notes.Add(Label(n) + (n.EndsWith("Device", StringComparison.Ordinal) && int.TryParse(v, out _) ? "" : ": era " + Show(v)));
        if (Value(root, "FontUi") is { Length: > 0 } font && font != "Inter") { Drop(root, "FontUi"); notes.Add($"{Label("FontUi")}: era {Show(font)}"); }   // se qui manca il programma non si apre
        var gone = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        Walk(root, "", (name, text, set) =>
        {
            if (name.StartsWith(SettingsSecrets.Mark, StringComparison.OrdinalIgnoreCase)) { set(null); return; }   // cifrata per un altro PC: qui non serve
            if (text.Trim().Length == 0) return;
            if (name.Equals("WavPath", StringComparison.OrdinalIgnoreCase))
            {
                var rel = text.Replace('\\', '/');
                if (!IsRooted(text) && ProfileNames.Ok("WAV/" + rel)) { set(rel); return; }
            }
            else if (name.Equals("VoiceFolder", StringComparison.OrdinalIgnoreCase))
            {
                var rel = text.Trim().Replace('\\', '/');
                if (!IsRooted(rel) && ProfileNames.Ok("WAV/" + rel + "/a.wav")) { set(rel); return; }
            }
            else if (name.Equals("LastLogFile", StringComparison.OrdinalIgnoreCase))
            {
                var rel = text.StartsWith(Here, StringComparison.Ordinal) ? text[Here.Length..] : "";
                if (rel.StartsWith("log/", StringComparison.Ordinal) && ProfileNames.Ok(rel) && has(rel)) { set(Path.Combine(profile, rel.Replace('/', Path.DirectorySeparatorChar))); return; }
                gone.Add(name); set(null); return;
            }
            else if (!IsPort(name) && !IsPath(name)) return;
            set(null); gone.Add(name);
            notes.Add($"{Label(name)}: era {Show(text)}");
        });
        if (gone.Contains("LastLogFile")) Drop(root, "LastLogSeen");
        // senza la sua porta una linea passerebbe su quella del CAT, e la radio potrebbe andare in trasmissione da sola: si torna a niente
        // (PTT e CW senza una porta propria usano quella dell'altro, e la FSK quella del PTT: basta che ne manchi una)
        void Line(string how, Func<string, bool> line, params string[] ports)
        {
            if (!ports.Any(gone.Contains) || Value(root, how) is not { Length: > 0 } v || !line(v)) return;
            Drop(root, how); notes.Add($"{Label(how)}: era {Show(v).ToUpperInvariant()}");
        }
        Line("PttMethod", v => v is "dtr" or "rts", "PttPort", "CwPort");
        Line("CwKeyer", v => v is "dtr" or "rts", "PttPort", "CwPort");
        Line("RttyTx", v => v.StartsWith("fsk", StringComparison.Ordinal), "PttPort", "CwPort", "RttyFskPort");
        if (main)
        {
            // la verifica guidata si riapre dalla radio: lì e nei passi dopo si scelgono porte e schede audio
            if (root["Guide"] is not JsonObject g) { Drop(root, "Guide"); root["Guide"] = g = new JsonObject(); }
            foreach (var n in new[] { "Pending", "Step", "Proved" }) Drop(g, n);
            g["Pending"] = true; g["Step"] = "Radio";
        }
        return Out(root);
    }

    /// <summary>L'identità in rete e le bande di questo PC restano quelle che c'erano qui. <paramref name="mine"/> illeggibile o assente: niente da tenere.</summary>
    public static string KeepIdentity(string arrived, string? mine)
    {
        if (mine == null) return arrived;
        JsonObject old; try { old = Parse(mine); } catch (InvalidDataException) { return arrived; }
        var root = Parse(arrived);
        static JsonNode? Copy(JsonNode? n) => n == null ? null : JsonNode.Parse(n.ToJsonString());
        foreach (var n in Identity.SelectMany(n => new[] { n, SettingsSecrets.Mark + n })) if (old[n] is { } v) { Drop(root, n); root[n] = Copy(v); }   // sul disco la chiave è cifrata
        if (old["StationBands"] is JsonObject b)
        {
            if (root["StationBands"] is not JsonObject to) { Drop(root, "StationBands"); root["StationBands"] = to = new JsonObject(); }
            foreach (var (pc, v) in b.ToList()) to[pc] = Copy(v);
        }
        return Out(root);
    }
}
