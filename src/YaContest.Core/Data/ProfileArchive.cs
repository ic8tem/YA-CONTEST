// YA-CONTEST — GPL-3.0-or-later
// «Porta tutto su un altro PC»: un file solo (uno zip) con log, impostazioni, macro, messaggi vocali, banche dati ed eccezioni dei paesi.
// Chi lo legge non si fida: nomi fuori dal profilo, collegamenti, programmi e grandezze dichiarate male fanno rifiutare tutto il file, e
// ogni pezzo si confronta con la sua impronta. Da qui il profilo in uso non si tocca mai: lo scambio sta in ProfileArrival.
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using YaContest.Core.Geo;

namespace YaContest.Core.Data;

/// <summary>Che cosa del profilo passa da un PC all'altro, e quali nomi sono ammessi.</summary>
public static class ProfileNames
{
    // solo ciò che si conosce: le copie delle impostazioni («buona», «illeggibile») hanno dentro le password, mappe e registri si rifanno
    static readonly string[] Files = { ProfileSettings.Main, ProfileSettings.Vhf, ProfileSettings.Messages, ProfileSettings.Stations, "cty.dat", "regolamenti.json", CallExceptions.FileName };
    static readonly string[] Folders = { "log", "dati", "voce", "WAV", "contest", "lingue", "sked" };
    static readonly HashSet<string> Programs = new(StringComparer.OrdinalIgnoreCase)
    {
        "exe", "dll", "com", "scr", "bat", "cmd", "ps1", "psm1", "vbs", "vbe", "js", "jse", "wsf", "wsh", "hta", "msi", "msp", "lnk", "url", "pif", "cpl",
        "jar", "sh", "so", "dylib", "app", "command", "desktop", "reg", "inf", "py", "sys", "ocx",
    };
    static readonly Regex Reserved = new(@"^(CON|PRN|AUX|NUL|COM\d|LPT\d)(\.|$)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    const string Bad = "<>:\"|?*\\";
    const int MaxPart = 180, MaxDepth = 6;

    public static bool IsProgram(string name)
    {
        var f = name[(name.LastIndexOf('/') + 1)..];
        return f.Contains(".so.", StringComparison.OrdinalIgnoreCase) || f.LastIndexOf('.') is >= 0 and var dot && Programs.Contains(f[(dot + 1)..]);
    }

    /// <summary>Nome dentro l'archivio ammesso su tutti i sistemi: «cartella/file», mai fuori dal profilo.</summary>
    public static bool Ok(string name)
    {
        var p = name.Split('/');
        return p.Length <= MaxDepth && p.All(OkPart) && !IsProgram(name) && !IsJunk(p[^1])
            && (p.Length == 1 ? Files.Contains(name) : Folders.Contains(p[0]));
    }
    static bool OkPart(string s) => s.Length is > 0 and <= MaxPart && s[^1] is not ('.' or ' ') && s[0] != ' ' && !s.Any(c => char.IsControl(c) || Bad.Contains(c)) && !Reserved.IsMatch(s);

    static bool IsJunk(string file) =>
        new[] { ".lock", ".tmp", ".yaprofilo" }.Any(e => file.EndsWith(e, StringComparison.OrdinalIgnoreCase)) || file.StartsWith("._", StringComparison.Ordinal)
        || file.ToLowerInvariant() is ".ds_store" or "thumbs.db" or "desktop.ini";

    /// <summary>Il nome più vicino che va bene anche sugli altri sistemi (su Linux un file può chiamarsi «a:b»).</summary>
    public static string Clean(string name) => string.Join('/', name.Split('/').Select(s =>
    {
        s = string.Concat(s.Select(c => char.IsControl(c) || Bad.Contains(c) ? '-' : c)).TrimStart(' ').TrimEnd('.', ' ');
        return s.Length == 0 ? "-" : Reserved.IsMatch(s) ? "_" + s : s;
    }));

    /// <summary>Registrazioni dei QSO e ascolti salvati («log/NOME_audio/…»): possono essere molti GB.</summary>
    public static bool IsRecording(string name) => name.StartsWith("log/", StringComparison.Ordinal) && name.Split('/') is { Length: > 2 } p && p[1].EndsWith("_audio", StringComparison.Ordinal);

    /// <summary>Un log e i file che lo accompagnano cambiano nome insieme: la parte in comune («log/CQWWCW_2026»); null se non è di un log.</summary>
    public static string? LogStem(string name)
    {
        if (!name.StartsWith("log/", StringComparison.Ordinal)) return null;
        if (IsRecording(name)) return name[..(name.IndexOf('/', 4) - "_audio".Length)];
        int i = name.IndexOf(".yalog", StringComparison.OrdinalIgnoreCase);
        return i > 4 && name.IndexOf('/', 4) < 0 ? name[..i] : null;
    }
    public static bool IsLog(string name) => LogStem(name) != null && name.EndsWith(".yalog", StringComparison.OrdinalIgnoreCase);

    /// <summary>I file del profilo che passano, in ordine, con il nome che hanno. I collegamenti non si seguono.</summary>
    public static List<ProfileItem> Scan(string profile)
    {
        var l = new List<ProfileItem>();
        foreach (var f in Files) if (new FileInfo(Path.Combine(profile, f)) is { Exists: true } i) l.Add(new(i.FullName, f, i.Length));
        void Walk(DirectoryInfo d, string rel, int depth)
        {
            foreach (var e in d.GetFileSystemInfos().OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                var name = rel + "/" + e.Name;
                if (e.LinkTarget != null || name == "log/statistiche" || IsJunk(e.Name)) continue;   // le statistiche si rifanno dai log
                if (e is FileInfo f) l.Add(new(f.FullName, name, f.Length)); else if (depth < MaxDepth - 1) Walk((DirectoryInfo)e, name, depth + 1);
            }
        }
        foreach (var d in Folders) if (new DirectoryInfo(Path.Combine(profile, d)) is { Exists: true } i) Walk(i, d, 1);
        return l;
    }

    public static StringComparer Same => StringComparer.OrdinalIgnoreCase;   // due nomi che cambiano solo per le maiuscole su Windows sono lo stesso file
}

/// <param name="Source">Percorso sul disco.</param>
/// <param name="Name">Nome nell'archivio, con «/».</param>
public sealed record ProfileItem(string Source, string Name, long Size);

/// <summary>Il riepilogo che si vede prima di salvare e prima di riprendere.</summary>
public sealed record ProfileSummary
{
    public int Logs { get; init; }
    public int Qsos { get; init; }
    public int Voices { get; init; }
    public int Files { get; init; }
    public long Bytes { get; init; }
    public long Recordings { get; init; }        // registrazioni dei QSO comprese, byte
    public bool Secrets { get; init; }
    public string Program { get; init; } = "";
    public DateTime? CreatedUtc { get; init; }
    /// <summary>Fatto da una versione più nuova di questa.</summary>
    public bool Newer { get; init; }

    public static string Size(long b) => b < 1_000_000 ? $"{(b + 999) / 1000} kB" : (b < 1_000_000_000 ? $"{b / 1e6:0.0} MB" : $"{b / 1e9:0.0} GB").Replace('.', ',');

    public string Text()
    {
        var l = new List<string>
        {
            Logs == 1 ? $"• 1 log, {Qsos} QSO" : $"• {Logs} log, {Qsos} QSO",
            "• impostazioni e macro, banche dati, eccezioni dei paesi",
            Voices == 1 ? "• 1 file di voce" : $"• {Voices} file di voce",
        };
        if (Recordings > 0) l.Add("• registrazioni dei QSO: " + Size(Recordings));
        l.Add(Secrets ? "• password e chiavi: COMPRESE, in chiaro" : "• password e chiavi: non comprese");
        l.Add($"In tutto {Files} file, {Size(Bytes)}.");
        return string.Join("\n", l);
    }

    public string NewerText(string mine) =>
        $"Questo file è stato fatto da YA-CONTEST {(Program.Length > 0 ? Program + ", più nuovo" : "più nuovo")} di questo ({mine}): qualche impostazione può perdersi e qualche dato può non vedersi. Meglio aggiornare prima questo programma.";
}

/// <summary>Il foglio dentro l'archivio: chi l'ha fatto e l'elenco dei file con la loro impronta.</summary>
sealed class ProfileManifest
{
    public const string Name = "passaggio.json";
    /// <summary>Si alza solo se un programma più vecchio leggerebbe male il file.</summary>
    public const int Current = 1;
    public int Format { get; set; } = Current;
    public string Program { get; set; } = "";
    public DateTime CreatedUtc { get; set; }
    public bool Secrets { get; set; }
    /// <summary>Password e chiavi che c'erano e sono rimaste fuori (solo i nomi).</summary>
    public List<string> Removed { get; set; } = new();
    public List<Entry> Files { get; set; } = new();
    public sealed class Entry { public string Name { get; set; } = ""; public long Size { get; set; } public string Sha256 { get; set; } = ""; public DateTime WhenUtc { get; set; } }
}

static class ProfilePump
{
    /// <summary>Copia al massimo <paramref name="max"/> byte; restituisce quanti e l'impronta. Con <paramref name="qsos"/> conta i QSO di un log.</summary>
    public static (long Bytes, string Sha) Run(Stream from, Stream to, long max, QsoCounter? qsos = null)
    {
        using var h = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buf = new byte[128 * 1024]; long tot = 0;
        while (tot < max && from.Read(buf, 0, (int)Math.Min(buf.Length, max - tot)) is > 0 and var n)
        {
            h.AppendData(buf, 0, n); to.Write(buf, 0, n); qsos?.Add(buf.AsSpan(0, n)); tot += n;
        }
        return (tot, Convert.ToHexString(h.GetHashAndReset()));
    }
}

/// <summary>QSO di un log, contati dalle righe del diario: aggiunti meno tolti.</summary>
sealed class QsoCounter
{
    static readonly byte[] AddRow = Encoding.ASCII.GetBytes("{\"Op\":\"add\""), DelRow = Encoding.ASCII.GetBytes("{\"Op\":\"del\"");
    readonly byte[] _head = new byte[10 + 1];
    int _at, _count;
    public int Count => Math.Max(0, _count);

    public void Add(ReadOnlySpan<byte> d)
    {
        foreach (var b in d)
        {
            if (b == '\n') { End(); continue; }
            if (_at < _head.Length) _head[_at] = b;
            if (_at < int.MaxValue) _at++;
        }
    }
    void End()
    {
        if (_at >= _head.Length) { if (_head.AsSpan().SequenceEqual(AddRow)) _count++; else if (_head.AsSpan().SequenceEqual(DelRow)) _count--; }
        _at = 0;
    }
}

/// <summary>Il file da portare sull'altro PC: prima si guarda che cosa c'è, poi si scrive. Il profilo si legge e basta.</summary>
public sealed class ProfileExport
{
    readonly List<ProfileItem> _items = new();
    readonly Dictionary<string, string> _texts = new();
    readonly List<string> _removed = new();
    readonly bool _secrets;
    readonly string _program;

    public ProfileSummary Summary { get; }
    /// <summary>File che non si possono portare (nome o tipo non ammesso).</summary>
    public List<string> Left { get; } = new();
    /// <summary>Password e chiavi che nel profilo ci sono ma qui non si aprono.</summary>
    public IReadOnlyList<string> Lost { get; }
    internal IReadOnlyList<ProfileItem> Items => _items;
    internal IReadOnlyDictionary<string, string> Texts => _texts;
    /// <summary>Registrazioni dei QSO che ci sono nel profilo, byte: per la casella che le comprende.</summary>
    public long RecordingsHere { get; }

    /// <param name="profile">Cartella del profilo.</param>
    /// <param name="secrets">Anche password e chiavi, in chiaro.</param>
    /// <param name="recordings">Anche le registrazioni dei QSO.</param>
    public ProfileExport(string profile, string program, bool secrets = false, bool recordings = false)
    {
        _secrets = secrets; _program = program;
        var used = new HashSet<string>(ProfileNames.Same) { ProfileManifest.Name }; var stems = new Dictionary<string, string>(StringComparer.Ordinal);
        var settings = new List<ProfileItem>(); var given = new Dictionary<string, string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);

        string? Put(ProfileItem i, string? group = null)
        {
            var name = ProfileNames.Clean(i.Name);
            if (ProfileNames.LogStem(name) is { } stem)
            {
                // un log e i suoi file insieme, anche se due nomi cambiano solo per le maiuscole
                var key = group ?? ProfileNames.LogStem(i.Name) ?? i.Name;
                if (!stems.TryGetValue(key, out var to)) { to = stem; for (int n = 2; stems.ContainsValue(to) || used.Contains(to + "?"); n++) to = $"{stem}_{n}"; stems[key] = to; used.Add(to + "?"); }
                name = to + name[stem.Length..];
            }
            else for (int n = 2; used.Contains(name); n++) { var c = ProfileNames.Clean(i.Name); int dot = c.LastIndexOf('.'); name = dot > c.LastIndexOf('/') ? $"{c[..dot]}_{n}{c[dot..]}" : $"{c}_{n}"; }
            if (!ProfileNames.Ok(name) || !used.Add(name)) { Left.Add(i.Name); return null; }
            _items.Add(i with { Name = name }); given[Path.GetFullPath(i.Source)] = name;
            return name;
        }

        foreach (var i in ProfileNames.Scan(profile))
        {
            if (ProfileSettings.IsSettings(i.Name)) { settings.Add(i); used.Add(i.Name); continue; }
            if (ProfileNames.IsRecording(i.Name)) { RecordingsHere += i.Size; if (!recordings) continue; }
            Put(i);
        }
        // un messaggio vocale o il log aperto tenuti fuori dal profilo: entrano anche loro, e le impostazioni li cercheranno lì
        string? Pack(string path, string folder)
        {
            string full; try { full = Path.GetFullPath(path); } catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException) { return null; }
            if (given.TryGetValue(full, out var had) && had.StartsWith(folder + "/", StringComparison.Ordinal)) return had;
            if (new FileInfo(full) is not { Exists: true } f) return null;
            var name = Put(new(full, folder + "/" + f.Name, f.Length), full);
            if (name != null && ProfileNames.IsLog(name))
                foreach (var x in new[] { LogBackup.ShareExt, ".qtc.json", ".qtc2.json", ".qtctx.json", ".qtctx2.json" }) if (new FileInfo(full + x) is { Exists: true } s) Put(new(s.FullName, folder + "/" + s.Name, s.Length), full);
            return name;
        }
        var lost = new List<string>();
        foreach (var i in settings)
        {
            var keys = SettingsSecrets.For(profile);   // sul disco sono cifrate per questo PC
            _texts[i.Name] = ProfileSettings.ForTravel(keys.Open(ReadText(i.Source)), secrets, Pack, _removed); lost.AddRange(keys.Lost);
        }
        Lost = lost;

        int logs = 0, qsos = 0;
        foreach (var i in _items.Where(i => ProfileNames.IsLog(i.Name))) { var q = new QsoCounter(); using var s = Open(i.Source); ProfilePump.Run(s, Stream.Null, long.MaxValue, q); logs++; qsos += q.Count; }
        Summary = new()
        {
            Logs = logs, Qsos = qsos, Voices = _items.Count(IsVoice), Files = _items.Count + _texts.Count, Secrets = secrets, Program = program,
            Bytes = _items.Sum(i => i.Size) + _texts.Values.Sum(t => (long)Encoding.UTF8.GetByteCount(t)), Recordings = _items.Where(i => ProfileNames.IsRecording(i.Name)).Sum(i => i.Size),
        };
    }

    internal static bool IsVoice(ProfileItem i) => i.Name.StartsWith("WAV/", StringComparison.Ordinal) || i.Name.StartsWith("voce/", StringComparison.Ordinal);
    internal static FileStream Open(string file) => new(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    internal static string ReadText(string file) { using var r = new StreamReader(Open(file)); return r.ReadToEnd(); }

    public static string FileNameFor(string call, DateTime nowUtc) => $"YA-CONTEST_{ProfileNames.Clean(call.Trim().Length > 0 ? call.Trim().Replace('/', '-') : "profilo")}_{nowUtc:yyyyMMdd-HHmm}.yaprofilo";

    /// <summary>Scrive il file, lo rilegge tutto e solo allora gli dà il suo nome: un file a metà non resta mai.</summary>
    /// <param name="percent">A che punto è, 0–100.</param>
    public ProfileSummary Write(string file, DateTime nowUtc, Action<int>? percent = null)
    {
        ProfileSpace.Need(Path.GetDirectoryName(Path.GetFullPath(file))!, Summary.Bytes);
        var m = new ProfileManifest { Program = _program, CreatedUtc = nowUtc, Secrets = _secrets, Removed = _removed };
        var tmp = file + ".tmp"; long done = 0, all = Math.Max(1, Summary.Bytes);
        try
        {
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
            {
                ProfileSpace.OnlyMine(tmp);
                using (var zip = new ZipArchive(fs, ZipArchiveMode.Create, true))
                {
                    void Add(string name, Stream from, long max, DateTime when)
                    {
                        var e = zip.CreateEntry(name, name.EndsWith(".wav", StringComparison.OrdinalIgnoreCase) ? CompressionLevel.Fastest : CompressionLevel.Optimal);
                        using var to = e.Open();
                        var (n, sha) = ProfilePump.Run(from, to, max);
                        m.Files.Add(new() { Name = name, Size = n, Sha256 = sha, WhenUtc = when });
                        done += n; percent?.Invoke((int)Math.Min(50, done * 50 / all));
                    }
                    foreach (var (name, text) in _texts) Add(name, new MemoryStream(Encoding.UTF8.GetBytes(text)), long.MaxValue, nowUtc);
                    foreach (var i in _items) { using var s = Open(i.Source); Add(i.Name, s, ProfileNames.IsLog(i.Name) ? WholeLines(s) : s.Length, File.GetLastWriteTimeUtc(i.Source)); }
                    using var ms = zip.CreateEntry(ProfileManifest.Name).Open();
                    JsonSerializer.Serialize(ms, m);
                }
                fs.Flush(true);
            }
            var sum = ProfileImport.Inspect(tmp, _program, p => percent?.Invoke(50 + p / 2));
            File.Move(tmp, file, true);
            return sum;
        }
        catch { try { File.Delete(tmp); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { } throw; }
    }

    /// <summary>Fin dove arrivano le righe intere: una scritta a metà resta fuori, come nelle copie di sicurezza.</summary>
    internal static long WholeLines(FileStream s)
    {
        long n = s.Length; var b = new byte[1];
        for (; n > 0; n--) { s.Seek(n - 1, SeekOrigin.Begin); if (s.Read(b, 0, 1) == 1 && b[0] == '\n') break; }
        s.Seek(0, SeekOrigin.Begin);
        return n;
    }
}

static class ProfileSpace
{
    /// <summary>Eccezione se sul disco non ci stanno <paramref name="bytes"/> e un po' d'avanzo. Se non si riesce a saperlo si va avanti.</summary>
    public static void Need(string folder, long bytes)
    {
        long free;
        try { free = new DriveInfo(OperatingSystem.IsWindows() ? Path.GetPathRoot(Path.GetFullPath(folder))! : folder).AvailableFreeSpace; }
        catch (Exception ex) when (ex is IOException or ArgumentException or UnauthorizedAccessException) { return; }
        if (free < bytes + 100_000_000) throw new IOException($"sul disco non c'è posto: servono {ProfileSummary.Size(bytes + 100_000_000)}, liberi {ProfileSummary.Size(free)}");
    }

    /// <summary>Su Linux e sul Mac il file lo legge solo il suo utente: dentro ci sono dati personali.</summary>
    public static void OnlyMine(string file)
    {
#if NET7_0_OR_GREATER
        if (!OperatingSystem.IsWindows()) try { File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserWrite); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
#endif
    }
}

/// <summary>Il file portato dall'altro PC: lo si controlla tutto, poi lo si apre in una cartella a parte accanto al profilo.</summary>
public static class ProfileImport
{
    public const int MaxFiles = 50_000;
    public const long MaxFile = 4L << 30, MaxTotal = 100L << 30, MaxText = 64L << 20;

    static InvalidDataException Bad(string why) => new("Questo file non è un profilo di YA-CONTEST, oppure è rovinato: " + why + ". Non è stato toccato niente.");

    static ZipArchive OpenZip(FileStream fs)
    {
        try { var z = new ZipArchive(fs, ZipArchiveMode.Read, true); _ = z.Entries.Count; return z; }
        catch (InvalidDataException) { throw Bad("non si apre"); }
    }

    /// <summary>I nomi e le grandezze, prima di estrarre qualsiasi cosa.</summary>
    static (ProfileManifest M, List<(ZipArchiveEntry Zip, ProfileManifest.Entry Info)> Files) Check(ZipArchive zip)
    {
        if (zip.Entries.Count > MaxFiles) throw Bad("contiene troppi file");
        var sheets = zip.Entries.Where(e => e.FullName == ProfileManifest.Name).ToList();
        if (sheets.Count != 1 || sheets[0].Length > MaxText) throw Bad("manca l'elenco di ciò che contiene");
        ProfileManifest m;
        try
        {
            using var ms = new MemoryStream();
            using (var s = sheets[0].Open()) if (ProfilePump.Run(s, ms, MaxText + 1).Bytes > MaxText) throw Bad("l'elenco è troppo grande");
            m = JsonSerializer.Deserialize<ProfileManifest>(ms.ToArray()) ?? throw Bad("l'elenco è vuoto");
        }
        catch (Exception ex) when (ex is JsonException || ex is InvalidDataException && !ex.Message.StartsWith("Questo", StringComparison.Ordinal)) { throw Bad("l'elenco non si legge"); }
        if (m.Files == null || m.Files.Any(f => f?.Name == null || f.Sha256 == null)) throw Bad("l'elenco non si legge");
        m.Removed ??= new(); m.Program ??= "";

        var list = new Dictionary<string, ProfileManifest.Entry>(StringComparer.Ordinal);
        foreach (var f in m.Files) if (!list.TryAdd(f.Name, f)) throw Bad("un nome c'è due volte");
        var res = new List<(ZipArchiveEntry, ProfileManifest.Entry)>(); var seen = new HashSet<string>(ProfileNames.Same); long tot = 0;
        foreach (var e in zip.Entries)
        {
            if (e.FullName == ProfileManifest.Name) continue;
            if (!ProfileNames.Ok(e.FullName)) throw Bad($"c'è un nome non ammesso («{ProfileSettings.Show(e.FullName)}»)");
            if (((uint)e.ExternalAttributes >> 16 & 0xF000) is not (0 or 0x8000)) throw Bad($"«{ProfileSettings.Show(e.FullName)}» è un collegamento, non un file");
            if (!seen.Add(e.FullName.Normalize())) throw Bad($"«{ProfileSettings.Show(e.FullName)}» c'è due volte");
            if (!list.Remove(e.FullName, out var info) || info.Size != e.Length || info.Size < 0) throw Bad($"«{ProfileSettings.Show(e.FullName)}» non è come dice l'elenco");
            if (e.Length > MaxFile || (tot += e.Length) > MaxTotal) throw Bad("è troppo grande");
            res.Add((e, info));
        }
        if (list.Count > 0) throw Bad("mancano dei file");
        return (m, res);
    }

    static void Copy(ZipArchiveEntry e, ProfileManifest.Entry info, Stream to, QsoCounter? q = null)
    {
        try
        {
            using var s = e.Open();
            var (n, sha) = ProfilePump.Run(s, to, info.Size + 1, q);   // uno in più: la grandezza dichiarata può essere falsa
            if (n != info.Size || !sha.Equals(info.Sha256, StringComparison.OrdinalIgnoreCase)) throw Bad($"«{ProfileSettings.Show(info.Name)}» è cambiato o incompleto");
        }
        catch (InvalidDataException ex) when (!ex.Message.StartsWith("Questo", StringComparison.Ordinal)) { throw Bad($"«{ProfileSettings.Show(info.Name)}» non si legge"); }
    }

    /// <summary>Versione più nuova: «0.9.12», «1.0.0-prova» (conta la parte coi numeri).</summary>
    public static bool IsNewer(string theirs, string mine) =>
        System.Version.TryParse(theirs.Split('-', '+', ' ')[0], out var a) && System.Version.TryParse(mine.Split('-', '+', ' ')[0], out var b) && a > b;

    /// <summary>Controlla tutto il file, impronte comprese, e dice che cosa c'è. Non scrive niente. Eccezione, con il perché, se non va bene.</summary>
    public static ProfileSummary Inspect(string file, string program, Action<int>? percent = null)
    {
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var zip = OpenZip(fs);
        var (m, files) = Check(zip);
        int logs = 0, qsos = 0; long done = 0, all = Math.Max(1, files.Sum(f => f.Info.Size));
        foreach (var (e, i) in files)
        {
            var q = ProfileNames.IsLog(i.Name) ? new QsoCounter() : null;
            Copy(e, i, Stream.Null, q);
            if (q != null) { logs++; qsos += q.Count; }
            done += i.Size; percent?.Invoke((int)(done * 100 / all));
        }
        return new()
        {
            Logs = logs, Qsos = qsos, Files = files.Count, Bytes = files.Sum(f => f.Info.Size), Secrets = m.Secrets, Program = ProfileSettings.Show(m.Program), CreatedUtc = m.CreatedUtc,
            Voices = files.Count(f => ProfileExport.IsVoice(new("", f.Info.Name, 0))), Recordings = files.Where(f => ProfileNames.IsRecording(f.Info.Name)).Sum(f => f.Info.Size),
            Newer = m.Format > ProfileManifest.Current || IsNewer(m.Program, program),
        };
    }

    /// <summary>Apre il file nella cartella d'attesa accanto al profilo, con le impostazioni già adatte a questo PC. Il profilo in uso non si
    /// tocca: lo scambio lo fa <see cref="ProfileArrival.Apply"/> alla prossima apertura. Se non riesce non resta niente.</summary>
    public static ProfileSummary Stage(string file, string profile, string program, DateTime nowUtc, Action<int>? percent = null)
    {
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var zip = OpenZip(fs);
        var (m, files) = Check(zip);
        long all = files.Sum(f => f.Info.Size), done = 0;
        ProfileSpace.Need(Path.GetDirectoryName(Path.GetFullPath(profile))!, all + (Directory.Exists(profile) ? ProfileNames.Scan(profile).Where(i => !ProfileNames.IsRecording(i.Name)).Sum(i => i.Size) : 0));
        if (!ProfileArrival.Cancel(profile)) throw new IOException("c'è già un altro profilo a metà strada: chiudi e riapri YA-CONTEST, poi riprova");
        var fresh = Path.GetFullPath(ProfileArrival.Fresh(profile));
        var a = new ProfileArrival.Note { PreparedUtc = nowUtc };
        int logs = 0, qsos = 0;
        try
        {
            Directory.CreateDirectory(fresh);
            var names = files.Select(f => f.Info.Name).ToHashSet(StringComparer.Ordinal); var late = new List<string>();
            foreach (var (e, i) in files)
            {
                var to = Path.GetFullPath(Path.Combine(fresh, i.Name.Replace('/', Path.DirectorySeparatorChar)));
                if (!to.StartsWith(fresh + Path.DirectorySeparatorChar, StringComparison.Ordinal)) throw Bad("c'è un nome fuori dal profilo");   // i nomi sono già controllati: seconda chiave
                Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                if (ProfileSettings.IsSettings(i.Name))
                {
                    if (i.Size > MaxText) throw Bad("le impostazioni sono troppo grandi");
                    using var ms = new MemoryStream(); Copy(e, i, ms);
                    string text;
                    try { text = ProfileSettings.ForThisPc(new UTF8Encoding(false).GetString(ms.ToArray()).TrimStart('\uFEFF'), i.Name == ProfileSettings.Main, Path.GetFullPath(profile), names.Contains, a.Notes); }
                    catch (InvalidDataException ex) { throw Bad(ex.Message); }
                    using var w = new FileStream(to, FileMode.CreateNew, FileAccess.Write, FileShare.None); ProfileSpace.OnlyMine(to);
                    w.Write(Encoding.UTF8.GetBytes(text)); w.Flush(true);
                }
                else
                {
                    var q = ProfileNames.IsLog(i.Name) ? new QsoCounter() : null;
                    using (var w = new FileStream(to, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { Copy(e, i, w, q); if (q != null) w.Flush(true); }
                    if (q != null) { logs++; qsos += q.Count; }
                    if (i.WhenUtc.Year is > 1990 and < 2100) File.SetLastWriteTimeUtc(to, i.WhenUtc > nowUtc ? nowUtc : DateTime.SpecifyKind(i.WhenUtc, DateTimeKind.Utc));
                }
                a.Files.Add(i.Name);
                done += i.Size; percent?.Invoke((int)(done * 100 / Math.Max(1, all)));
            }
            // password e chiavi rimaste sull'altro PC: i nomi arrivano da fuori, si mostrano solo se sono nomi
            late.AddRange(m.Removed.Where(r => r != null && Regex.IsMatch(r, "^[A-Za-z0-9]{1,40}$")).Take(30).Select(ProfileSettings.Label).Distinct());
            if (late.Count > 0) a.Notes.Add("Da riscrivere (non erano nel file): " + string.Join(", ", late));
            a.Logs = logs; a.Qsos = qsos;
            ProfileArrival.Save(profile, a);   // per ultimo: senza questo la cartella non vale
        }
        catch { ProfileArrival.Cancel(profile); throw; }
        return new() { Logs = logs, Qsos = qsos, Files = files.Count, Bytes = all, Secrets = m.Secrets, Program = ProfileSettings.Show(m.Program), CreatedUtc = m.CreatedUtc };
    }
}
