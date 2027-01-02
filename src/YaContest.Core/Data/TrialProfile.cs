// YA-CONTEST — GPL-3.0-or-later
// Versione di prova («PROVA 1.0»): si apre dalla sua cartella con un profilo suo, e il YA-CONTEST che si usa in gara non viene toccato.
// La strada è quella della versione portatile (profilo nella cartella del programma); in più c'è un segno, il file «profilo-di-prova»:
//  · dal profilo vero si può copiare, leggendo e basta: impostazioni, log, messaggi e banche dati (Stage; lo scambio lo fa ProfileArrival);
//  · gli invii a nome dell'operatore partono spenti (Quiet), nella copia e in un profilo nuovo: si riaccendono uno per uno;
//  · finché è aperto un altro YA-CONTEST la prova non prende radio, porte né rete (OtherVersion, PracticeLog.Held).
// Per toglierla basta cancellare la sua cartella: il profilo è lì dentro.
using System.Text.Json;
using System.Text.Json.Nodes;

namespace YaContest.Core.Data;

public static class TrialProfile
{
    /// <summary>Il segno: un file con questo nome accanto al programma. Il contenuto non conta.</summary>
    public const string MarkFile = "profilo-di-prova";
    public const string PortableFile = "portable.txt";
    public const string Name = "PROVA 1.0";
    /// <summary>Porta del collegamento col modulo VHF: un'altra, così il modulo della prova e quello in uso non si scambiano programma.</summary>
    public const int VhfPort = 12171;
    /// <summary>Voce delle impostazioni: gli invii sono già stati spenti una volta, da lì in poi decide l'operatore.</summary>
    public const string QuietKey = "TrialQuiet";

    static readonly StringComparison PathCase = OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    public static bool IsTrial(string program) => File.Exists(Path.Combine(program, MarkFile));
    /// <summary>Questo programma è la versione di prova.</summary>
    public static bool On { get; } = IsTrial(AppContext.BaseDirectory);

    /// <summary>Il profilo della prova: sempre nella sua cartella, mai quello vero.</summary>
    public static string For(string program) => Path.Combine(program, "profilo");

    /// <summary>Il profilo di YA-CONTEST installato su questo PC.</summary>
    public static string Real() => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YA-CONTEST");

    /// <summary>Prepara la cartella: il modulo VHF guarda solo portable.txt, e senza userebbe il profilo vero. Torna perché non si può, o null.</summary>
    public static string? Prepare(string program)
    {
        try
        {
            var p = For(program); Directory.CreateDirectory(p);
            if (!File.Exists(Path.Combine(program, PortableFile))) File.WriteAllText(Path.Combine(program, PortableFile), "");
            var t = Path.Combine(p, ".scrivo"); File.WriteAllText(t, ""); File.Delete(t);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return $"Nella cartella della versione di prova non si può scrivere, e impostazioni e log non si salverebbero:\n{program}\n\nChiudi il programma e sposta tutta la cartella in un posto tuo (Documenti, Scrivania). Il tuo YA-CONTEST non c'entra e non è stato toccato.";
        }
    }

    // ------------------------------------------------------------------ cartelle
    static string Full(string p) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(p));
    /// <summary><paramref name="path"/> è quella cartella o sta dentro.</summary>
    public static bool Inside(string path, string folder)
    {
        string p = Full(path), f = Full(folder);
        return p.Equals(f, PathCase) || p.StartsWith(Path.EndsInDirectorySeparator(f) ? f : f + Path.DirectorySeparatorChar, PathCase);
    }

    public static bool HasProfile(string folder)
    {
        try { return File.Exists(Path.Combine(folder, ProfileSettings.Main)) || Path.Combine(folder, "log") is var l && Directory.Exists(l) && Directory.EnumerateFiles(l, "*.yalog").Any(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>Il profilo nella cartella scelta a mano: lei stessa, o quella di un YA-CONTEST portatile. Null se non c'è.</summary>
    public static string? Find(string chosen) => new[] { chosen, For(chosen), Path.Combine(chosen, "YA-CONTEST") }.FirstOrDefault(HasProfile);

    // ------------------------------------------------------------------ invii spenti
    static void Set(JsonObject o, string name, JsonNode value) { ProfileSettings.Drop(o, name); o[name] = value; }
    static JsonNode? Get(JsonObject o, string name) => o.FirstOrDefault(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase)).Value;

    static readonly string[] Sends =
    {
        "ScoreUpload", "ClubLogEnabled", "ClubLogAllContests", "QrzLogbookUpload", "QrzAllContests", "N1mmUdp", "ClusterAutoConnect",
        "AutoCheckAppUpdates", "AppUpdateAuto", "MultiOpEnabled",
    };

    static void Quiet(JsonObject root)
    {
        foreach (var n in Sends) Set(root, n, false);
        if (Get(root, "OnlineScore") is JsonObject os) { Set(os, "AllContests", false); Set(os, "Contests", new JsonArray()); }
        if (Get(root, "QLog") is JsonObject q) Set(q, "Enabled", false);
        if (Get(root, "QsoRoutes") is JsonArray routes) foreach (var r in routes.OfType<JsonObject>()) Set(r, "Enabled", false);
        Set(root, QuietKey, true);
    }

    /// <summary>Le impostazioni con gli invii spenti, se non lo sono già stati una volta: quelli che l'operatore ha riacceso restano accesi.
    /// Vale per qualsiasi profilo che entri nella prova, anche vuoto («{}») o copiato a mano.</summary>
    public static string QuietOnce(string json)
    {
        var root = ProfileSettings.Parse(json);
        if (Get(root, QuietKey) is JsonValue v && v.TryGetValue<bool>(out var done) && done) return json;
        Quiet(root);
        return ProfileSettings.Out(root);
    }

    public const string QuietText = "punteggio in linea, Club Log, QRZ.com, QLog, invio dei QSO ad altri programmi, collegamento al cluster, multi-operatore e aggiornamento del programma";

    // ------------------------------------------------------------------ copia dal profilo vero
    static T Again<T>(TimeSpan patience, Func<T> read)
    {
        for (var until = DateTime.UtcNow + patience; ;)
            try { return read(); }
            // il programma in uso lo sta scrivendo proprio adesso: fra un attimo è intero
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException && DateTime.UtcNow < until) { Thread.Sleep(150); }
    }

    /// <summary>
    /// Copia un profilo nella cartella d'attesa della prova; va al suo posto alla prossima apertura (ProfileArrival.Apply). L'originale si
    /// legge e basta, anche mentre è in uso: di un log scritto a metà si prendono le righe intere, un file a metà si rilegge per
    /// <paramref name="patience"/> e poi si dice. Password e chiavi si cifrano nella copia; là restano com'erano. Se non riesce non resta niente.
    /// </summary>
    public static ArrivalResult Stage(string source, string profile, DateTime nowUtc, Action<int>? percent = null, TimeSpan? patience = null)
    {
        source = Full(source); profile = Full(profile); var wait = patience ?? TimeSpan.FromSeconds(3);
        if (Inside(source, profile) || Inside(profile, source)) throw new InvalidDataException("è la cartella della versione di prova: scegli quella del tuo YA-CONTEST");
        if (!HasProfile(source)) throw new InvalidDataException("lì non c'è un profilo di YA-CONTEST");
        var all = Again(wait, () => new ProfileExport(source, "", secrets: true));
        Directory.CreateDirectory(profile);
        ProfileSpace.Need(profile, all.Summary.Bytes + ProfileNames.Scan(profile).Where(i => !ProfileNames.IsRecording(i.Name)).Sum(i => i.Size));
        if (!ProfileArrival.Cancel(profile)) throw new IOException("c'è già una copia a metà strada: chiudi e riapri, poi riprova");
        var fresh = ProfileArrival.Fresh(profile); var a = new ProfileArrival.Note { PreparedUtc = nowUtc, Trial = true };
        var left = new List<string>(all.Left); long done = 0, total = Math.Max(1, all.Items.Sum(i => i.Size));
        try
        {
            Directory.CreateDirectory(fresh);
            foreach (var i in all.Items)
            {
                var to = Path.Combine(fresh, i.Name.Replace('/', Path.DirectorySeparatorChar)); Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                try
                {
                    int qsos = Again(wait, () => CopyFile(i, to));
                    if (ProfileNames.IsLog(i.Name)) { a.Logs++; a.Qsos += qsos; }
                    a.Files.Add(i.Name);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { File.Delete(to); left.Add(i.Name); }
                done += i.Size; percent?.Invoke((int)Math.Min(100, done * 100 / total));
            }
            var seal = SettingsSecrets.For(profile); bool clear = false;
            foreach (var (name, text) in all.Texts)
            {
                var to = Path.Combine(fresh, name);
                using (var w = new FileStream(to, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    PrivateFile.Restrict(to);   // prima di scriverci
                    var t = seal.Seal(Adapt(text, name, source, profile));
                    w.Write(new System.Text.UTF8Encoding(false).GetBytes(t)); w.Flush(true);
                    if (name == ProfileSettings.Vhf && t.Contains("\"" + SettingsSecrets.Mark)) a.Notes.Add("Modulo VHF: nella copia le sue password (ON4KST, VRS, OpenSky…) sono cifrate e lui per ora non le legge. Se ti servono in prova, riscrivile nelle sue impostazioni.");
                }
                clear |= seal.LeftClear; a.Files.Add(name);
            }
            if (left.Count > 0) a.Notes.Add($"Non copiati ({left.Count}), perché occupati, scritti a metà o di un tipo che non passa: {string.Join(", ", left.Take(8))}{(left.Count > 8 ? "…" : "")}");
            if (all.Lost.Count > 0) a.Notes.Add("Password da riscrivere (là sono cifrate e da qui non si aprono): " + string.Join(", ", all.Lost.Select(SettingsSecrets.Label).Distinct()));
            if (clear) a.Notes.Add("Il sistema non ha cifrato qualche password: nella copia è in chiaro, come forse era nell'originale.");
            if (all.RecordingsHere > 0) a.Notes.Add($"Le registrazioni dei QSO ({ProfileSummary.Size(all.RecordingsHere)}) restano dove sono: non si copiano.");
            a.Notes.Add("Spenti nella copia: " + QuietText + ". Si riaccendono uno per uno nelle Impostazioni.");
            ProfileArrival.Save(profile, a);   // per ultimo: senza questo la cartella non vale
        }
        catch { ProfileArrival.Cancel(profile); throw; }
        return new(ArrivalState.Waiting, $"Copiati {a.Logs} log con {a.Qsos} QSO, le impostazioni, i messaggi e le banche dati. L'originale è rimasto com'era:\n{source}", a.Notes, "") { Trial = true };
    }

    /// <summary>I QSO copiati, se è un log.</summary>
    static int CopyFile(ProfileItem i, string to)
    {
        using var from = ProfileExport.Open(i.Source); QsoCounter? q = null;
        if (i.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            var b = new MemoryStream(); from.CopyTo(b);
            var t = b.ToArray().AsMemory(); if (t.Length > 2 && t.Span[0] == 0xEF && t.Span[1] == 0xBB && t.Span[2] == 0xBF) t = t[3..];
            try { using var _ = JsonDocument.Parse(t); } catch (JsonException) { throw new InvalidDataException("scritto a metà"); }
            File.WriteAllBytes(to, b.ToArray());
        }
        else
        {
            q = ProfileNames.IsLog(i.Name) ? new QsoCounter() : null;
            using var w = new FileStream(to, FileMode.Create, FileAccess.Write, FileShare.None);
            ProfilePump.Run(from, w, q != null ? ProfileExport.WholeLines(from) : from.Length, q); if (q != null) w.Flush(true);
        }
        File.SetLastWriteTimeUtc(to, File.GetLastWriteTimeUtc(i.Source));
        return q?.Count ?? 0;
    }

    /// <summary>Le impostazioni copiate guardano dentro la prova, mai nel profilo vero; gli invii sono spenti.</summary>
    internal static string Adapt(string json, string name, string source, string profile)
    {
        var root = ProfileSettings.Parse(json);
        static bool Rooted(string s) { try { return s.Length > 2 && Path.IsPathFullyQualified(s) && Path.GetFullPath(s).Length > 0; } catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return false; } }
        ProfileSettings.Walk(root, "", (_, text, set) =>
        {
            if (text.StartsWith(ProfileSettings.Here, StringComparison.Ordinal)) set(Path.Combine(profile, text[ProfileSettings.Here.Length..].Replace('/', Path.DirectorySeparatorChar)));
            else if (Rooted(text) && Inside(text, source)) set(profile + Full(text)[source.Length..]);
        });
        if (name == ProfileSettings.Vhf) Set(root, "KstAutoConnect", false);   // la chat ON4KST, a nome suo
        if (name != ProfileSettings.Main) return ProfileSettings.Out(root);
        // la cartella delle copie è quella delle copie vere; un log fuori dal profilo si copia quando lo si apre (Log)
        foreach (var n in new[] { "BackupFolder", "MissingLog", "LogBeforePractice", "Icom12kToRestore", "LastAppVersion", "PreviousAppVersion" })
            if (!(ProfileSettings.Value(root, n) is { Length: > 0 } v && Rooted(v) && Inside(v, profile))) ProfileSettings.Drop(root, n);
        if (ProfileSettings.Value(root, "LastLogFile").Length == 0) ProfileSettings.Drop(root, "LastLogSeen");
        Quiet(root); Set(root, "TrialAsked", true);   // la copia è fatta: alla riapertura non si chiede di nuovo
        return ProfileSettings.Out(root);
    }

    // ------------------------------------------------------------------ log aperto da fuori
    /// <summary>
    /// Un log che sta fuori dal profilo della prova è uno vero: se ne apre una copia, e su quello non si scrive mai. Riaprendo lo stesso si
    /// ritrova la copia di prima, coi QSO aggiunti in prova; se intanto l'originale è andato avanti se ne fa un'altra.
    /// </summary>
    /// <returns>Il log da aprire; lo stesso se è già della prova o non esiste ancora.</returns>
    public static string Log(string file, string profile)
    {
        if (Inside(file, profile) || !File.Exists(file)) return file;
        var dir = Path.Combine(profile, "log"); Directory.CreateDirectory(dir);
        string stem = Path.GetFileNameWithoutExtension(file), ext = Path.GetExtension(file), to = Path.Combine(dir, stem + ext);
        using (var from = ProfileExport.Open(file))
        {
            long whole = ProfileExport.WholeLines(from);
            for (int n = 2; File.Exists(to); n++)
            {
                if (Begins(to, from, whole)) return to;
                to = Path.Combine(dir, $"{stem}_{n}{ext}");
            }
            from.Seek(0, SeekOrigin.Begin);
            var tmp = to + ".tmp";
            using (var w = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None)) { ProfilePump.Run(from, w, whole); w.Flush(true); }
            File.Move(tmp, to);
        }
        foreach (var x in new[] { ".qtc.json", ".qtc2.json", ".qtctx.json", ".qtctx2.json" })   // non le prese della rete: la prova non è una di quelle postazioni
            if (File.Exists(file + x))
                try { Again(TimeSpan.FromSeconds(3), () => CopyFile(new(file + x, "log/" + Path.GetFileName(file) + x, 0), to + x)); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException) { }
        return to;
    }

    /// <summary>La copia comincia con gli stessi byte dell'originale: è la sua, magari con dei QSO in più.</summary>
    static bool Begins(string copy, FileStream from, long whole)
    {
        using var c = ProfileExport.Open(copy);
        if (c.Length < whole) return false;
        from.Seek(0, SeekOrigin.Begin);
        return ProfilePump.Run(from, Stream.Null, whole).Sha == ProfilePump.Run(c, Stream.Null, whole).Sha;
    }
}

/// <summary>
/// C'è un altro YA-CONTEST aperto da un'altra cartella (la versione che si usa in gara, o il suo modulo VHF)? Quella non sa niente della
/// prova: si guarda l'elenco dei processi, ed è sempre la prova a farsi da parte, anche se era aperta da prima.
/// </summary>
public sealed class OtherVersion
{
    readonly string _home;
    HashSet<int> _dark = new();   // processi di cui il sistema non dice la cartella
    bool _first = true;
    int _gone;

    /// <param name="home">Cartella di questo programma.</param>
    public OtherVersion(string home) => _home = home;

    /// <summary>La cartella dell'altro; "" se il sistema non la dice; null se non c'è.</summary>
    public string? Folder { get; private set; }

    /// <summary>Un'occhiata ai processi (Updater.RunningCopies). Vero se è cambiato qualcosa: è comparso l'altro, si sa dov'è, o non c'è più.</summary>
    public bool Look(IEnumerable<(int Pid, string? Path)> running, int me)
    {
        string? seen = null; var dark = new HashSet<int>();
        foreach (var (pid, path) in running)
        {
            if (pid == me) continue;
            if (string.IsNullOrEmpty(path))
            {
                // all'avvio nel dubbio si sta fermi; dopo può essere un processo nostro appena nato: conta se c'è ancora la volta dopo
                dark.Add(pid);
                if (_first || _dark.Contains(pid)) seen ??= "";
            }
            else if (!TrialProfile.Inside(path, _home) && string.IsNullOrEmpty(seen)) seen = Path.GetDirectoryName(path) ?? "";
        }
        _first = false; _dark = dark;
        var before = Folder;
        if (seen != null) { _gone = 0; Folder = seen; }
        else if (before != null && ++_gone >= 2) { _gone = 0; Folder = null; }   // due volte: si sta riavviando, o chiude ancora le porte
        return before != Folder;
    }
}
