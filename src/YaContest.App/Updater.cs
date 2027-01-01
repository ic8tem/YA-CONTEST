// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace YaContest.App;

/// <summary>Come è installato il programma: decide come si aggiorna.</summary>
public enum InstallKind
{
    /// <summary>Windows, installato col setup (c'è unins000.exe): si scarica il setup e si avvia in silenzio alla chiusura.</summary>
    WindowsSetup,
    /// <summary>Linux, pacchetto .deb: alla chiusura si installa con apt quello scaricato; arriva anche dall'archivio firmato, con gli aggiornamenti del sistema.</summary>
    Apt,
    /// <summary>Cartella scrivibile (zip di Windows, tar.gz di Linux, zip di macOS): si scarica il pacchetto e si ricopia alla chiusura.</summary>
    Folder,
    /// <summary>Linux, pacchetto rpm, Arch o Slackware: si scarica quello nuovo e si installa alla chiusura col gestore del sistema.</summary>
    Package,
    /// <summary>Linux, file .AppImage: si scarica quello nuovo e si mette al posto del vecchio alla chiusura.</summary>
    AppImage,
    /// <summary>macOS, YA-CONTEST.app (dal .dmg o dallo zip dell'app): si sostituisce tutta l'app alla chiusura.</summary>
    MacApp,
    /// <summary>Cartella non scrivibile: si apre solo la pagina della release.</summary>
    None,
}

public sealed record ReleaseAsset(string Name, string Url, string? Sha256);

public sealed record AppRelease(Version Version, string Tag, string PageUrl, bool Prerelease, string Notes, IReadOnlyList<ReleaseAsset> Assets)
{
    public ReleaseAsset? Asset(string suffix) => suffix.Length == 0 ? null : Assets.FirstOrDefault(a => a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
}

/// <summary>Esito dell'ultima installazione di un pacchetto Linux (codici in packaging/linux/aggiorna-pacchetto). Told: l'utente è già stato avvisato.</summary>
public sealed record PackageOutcome(Version Version, int Code, bool Told)
{
    /// <summary>Il programma era stato riaperto prima dell'installazione: nessuno ha rifiutato, si riprova alla prossima chiusura.</summary>
    public bool Retry => Code == 13;

    /// <summary>Testo del file «esito»: «1.0.0 126», con «detto» in fondo dopo l'avviso.</summary>
    public static PackageOutcome? Parse(string? text)
    {
        var p = (text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return p.Length >= 2 && Version.TryParse(p[0], out var v) && int.TryParse(p[1], out var c) ? new(v, c, p.Length > 2) : null;
    }

    public override string ToString() => $"{Version} {Code}{(Told ? " detto" : "")}";

    public string Reason => Code switch
    {
        126 => "richiesta della password annullata",
        127 => "il sistema non ha dato il permesso o non può chiedere la password",
        0 => "il gestore dei pacchetti non ha cambiato la versione",
        10 => "il file non corrisponde (SHA-256)",
        11 => "il gestore dei pacchetti era occupato",
        13 => "il programma era stato riaperto",
        _ => $"errore {Code} del gestore dei pacchetti",
    };
}

/// <summary>Parti dell'aggiornamento senza interfaccia (si provano nei test).</summary>
public static class Updater
{
    /// <summary>Elenco delle release di GitHub (YA_UPDATE_API lo sostituisce, solo per le prove).</summary>
    public static string ReleasesApi => Environment.GetEnvironmentVariable("YA_UPDATE_API") is { Length: > 0 } u ? u
        : "https://api.github.com/repos/ic8tem/YA-CONTEST/releases?per_page=15";

    /// <summary>Versione più alta tra le release pubblicate (bozze escluse; il tag «apt» e gli altri non numerici si saltano).</summary>
    public static AppRelease? PickLatest(string json, bool includePrereleases = true)
    {
        using var doc = JsonDocument.Parse(json);
        AppRelease? best = null;
        foreach (var r in doc.RootElement.EnumerateArray())
        {
            if (r.TryGetProperty("draft", out var d) && d.GetBoolean()) continue;
            bool pre = r.TryGetProperty("prerelease", out var p) && p.GetBoolean();
            if (pre && !includePrereleases) continue;
            var tag = r.GetProperty("tag_name").GetString() ?? "";
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out var v)) continue;
            var assets = new List<ReleaseAsset>();
            if (r.TryGetProperty("assets", out var arr))
                foreach (var a in arr.EnumerateArray())
                {
                    string? sha = null;
                    if (a.TryGetProperty("digest", out var dg) && dg.ValueKind == JsonValueKind.String && dg.GetString() is { } ds && ds.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
                        sha = ds[7..].ToLowerInvariant();
                    assets.Add(new ReleaseAsset(a.GetProperty("name").GetString() ?? "", a.GetProperty("browser_download_url").GetString() ?? "", sha));
                }
            var rel = new AppRelease(v, tag, r.GetProperty("html_url").GetString() ?? "", pre,
                r.TryGetProperty("body", out var b) ? b.GetString() ?? "" : "", assets);
            if (best == null || v > best.Version) best = rel;
        }
        return best;
    }

    /// <summary>Come è installato questo programma.</summary>
    public static InstallKind Detect(string baseDir)
    {
        if (OperatingSystem.IsWindows() && File.Exists(Path.Combine(baseDir, "unins000.exe"))) return InstallKind.WindowsSetup;
        if (OperatingSystem.IsLinux() && File.Exists(Path.Combine(baseDir, "installato-con-apt"))) return InstallKind.Apt;
        if (OperatingSystem.IsLinux() && File.Exists(Path.Combine(baseDir, "installato-con-pacchetto"))) return InstallKind.Package;
        if (OperatingSystem.IsLinux() && AppImageFile(baseDir) is { } ai) return CanWrite(Path.GetDirectoryName(ai)!) ? InstallKind.AppImage : InstallKind.None;
        if (OperatingSystem.IsMacOS() && MacBundle(baseDir) is { } app)
            return CanWrite(Path.GetDirectoryName(app)!) && CanWrite(baseDir) ? InstallKind.MacApp : InstallKind.None;
        return CanWrite(baseDir) ? InstallKind.Folder : InstallKind.None;
    }

    /// <summary>File .AppImage da cui gira il programma, o null (APPIMAGE può venire da un'altra AppImage: si guarda anche APPDIR).</summary>
    public static string? AppImageFile(string baseDir)
    {
        var f = Environment.GetEnvironmentVariable("APPIMAGE");
        var d = Environment.GetEnvironmentVariable("APPDIR");
        return f is { Length: > 0 } && d is { Length: > 0 } && baseDir.StartsWith(d.TrimEnd('/') + "/", StringComparison.Ordinal) && File.Exists(f) ? f : null;
    }

    /// <summary>Cartella «….app» che contiene il programma, o null se non è un'app di macOS.</summary>
    public static string? MacBundle(string baseDir)
    {
        int i = baseDir.IndexOf(".app/Contents/", StringComparison.OrdinalIgnoreCase);
        return i < 0 ? null : baseDir[..(i + 4)];
    }

    static bool CanWrite(string dir)
    {
        try
        {
            var f = Path.Combine(dir, ".prova-scrittura-" + Environment.ProcessId);
            File.WriteAllText(f, "");
            File.Delete(f);
            return true;
        }
        catch { return false; }
    }

    /// <summary>Nome del pacchetto di questo programma (tools/publish.sh): win-x64, win7-x86, linux-arm64, alpine-x64, osx-arm64…</summary>
    public static string PackageName() => PackageName(
        OperatingSystem.IsWindows() ? "win" : OperatingSystem.IsMacOS() ? "osx" : "linux",
        RuntimeInformation.ProcessArchitecture, Environment.Version.Major, RuntimeInformation.RuntimeIdentifier.Contains("musl"));

    public static string PackageName(string os, Architecture arch, int net, bool musl)
    {
        string a = arch switch { Architecture.X86 => "x86", Architecture.Arm64 => "arm64", Architecture.Arm => "armv7l", _ => "x64" };
        // i pacchetti per Windows 7 sono quelli con .NET 6: restano tali anche su un Windows più nuovo
        if (os == "win") return (net < 8 ? "win7-" : "win-") + a;
        return (os == "osx" ? "osx-" : musl ? "alpine-" : "linux-") + a;
    }

    /// <summary>Fine del nome del file da scaricare per questo sistema; vuota se non c'è.</summary>
    public static string AssetSuffix(InstallKind kind) =>
        IsPackage(kind) ? PackageSuffix(LinuxManager(kind), PackageName()) : AssetSuffix(kind, PackageName());

    public static bool IsPackage(InstallKind kind) => kind is InstallKind.Apt or InstallKind.Package;

    /// <summary>Gestore dei pacchetti di questo sistema: apt, dnf, zypper, pacman, slackware; null se non si sa usare.</summary>
    public static string? LinuxManager(InstallKind kind)
    {
        if (!IsPackage(kind)) return null;
        static string Read(string f) { try { return File.ReadAllText(f); } catch { return ""; } }
        var os = Read("/etc/os-release");
        return LinuxManager(kind, Read(Path.Combine(AppContext.BaseDirectory, "installato-con-pacchetto")), os.Length > 0 ? os : Read("/usr/lib/os-release"),
            HasTool, File.Exists("/run/ostree-booted"));
    }

    /// <summary>
    /// Il tipo lo dice il segno lasciato dal pacchetto (se manca, la distribuzione); tra dnf e zypper decide la distribuzione.
    /// I sistemi immutabili (Silverblue, Kinoite…) non installano così: null.
    /// </summary>
    public static string? LinuxManager(InstallKind kind, string marker, string osRelease, Func<string, bool> has, bool immutable = false)
    {
        if (immutable) return null;
        // ID e ID_LIKE di /etc/os-release
        var ids = osRelease.Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith("ID=") || l.StartsWith("ID_LIKE="))
            .SelectMany(l => l[(l.IndexOf('=') + 1)..].Trim('"', '\'').ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
        bool Is(params string[] names) => ids.Any(names.Contains);
        bool suse = ids.Any(i => i.Contains("suse")) || Is("sles");
        string type = kind == InstallKind.Apt ? "deb"
            : marker.Contains(".rpm") ? "rpm" : marker.Contains("Arch") ? "arch" : marker.Contains("Slackware") ? "slackware"
            : suse || Is("fedora", "rhel", "centos") ? "rpm" : Is("arch") ? "arch" : Is("slackware") ? "slackware" : "";
        return type switch
        {
            "deb" when has("apt-get") => "apt",
            "rpm" when suse && has("zypper") => "zypper",
            "rpm" when !suse && has("dnf") => "dnf",
            "arch" when has("pacman") => "pacman",
            "slackware" when has("upgradepkg") => "slackware",
            _ => null,
        };
    }

    static bool HasTool(string name) => new[] { "/usr/bin", "/usr/sbin", "/bin", "/sbin" }.Any(d => File.Exists(Path.Combine(d, name)));

    /// <summary>Il sistema può chiedere la password per il programma (se manca la finestra, pkexec risponde 127 e si dà il comando a mano).</summary>
    public static bool CanElevate => HasTool("pkexec") || Environment.UserName == "root";

    /// <summary>Fine del nome del pacchetto Linux (packaging/linux/make-*.sh); vuota se non si pubblica.</summary>
    public static string PackageSuffix(string? manager, string package)
    {
        var (deb, gnu) = package switch
        {
            "linux-x64" => ("amd64", "x86_64"),
            "linux-arm64" => ("arm64", "aarch64"),
            "linux-armv7l" => ("armhf", "armv7hl"),
            _ => ("", ""),
        };
        if (deb.Length == 0) return "";
        return manager switch
        {
            "apt" => $"_{deb}.deb",
            "dnf" or "zypper" => $".{gnu}.rpm",
            "pacman" when deb != "armhf" => $"-1-{gnu}.pkg.tar.zst",
            "slackware" when deb != "armhf" => $"-{gnu}-1_ic8tem.txz",
            _ => "",
        };
    }

    /// <summary>Comando da dare a mano quando il programma non può installare il pacchetto da solo.</summary>
    public static string ManualCommand(string? manager, string file)
    {
        var f = file.All(c => char.IsLetterOrDigit(c) || "/._-+".Contains(c)) ? file : "'" + file.Replace("'", "'\\''") + "'";
        return manager switch
        {
            "apt" => "sudo apt-get install " + f,
            "dnf" => "sudo dnf install " + f,
            "zypper" => "sudo zypper install --allow-unsigned-rpm " + f,
            "pacman" => "sudo pacman -U " + f,
            "slackware" => "sudo upgradepkg " + f,
            _ => "",
        };
    }

    /// <summary>
    /// Argomenti di /bin/sh per installare un pacchetto Linux dopo la chiusura del programma. Il copione è nel pacchetto installato,
    /// di root (packaging/linux/aggiorna-pacchetto); un argomento per voce, nessuna stringa da interpretare.
    /// </summary>
    public static string[] PackageInstallArgs(string script, int pid, bool restart, string dir, Version version, string manager, string fileName, string sha256) =>
        new[] { script, "dopo", pid.ToString(), restart ? "1" : "0", dir, version.ToString(3), manager, fileName, sha256 };

    /// <summary>
    /// Cartella degli aggiornamenti scaricati. Su Linux è nella cartella dell'utente, perché /tmp è di tutti;
    /// su Windows e macOS la cartella temporanea è già dell'utente.
    /// </summary>
    public static string DownloadRoot()
    {
        if (!OperatingSystem.IsLinux()) return Path.Combine(Path.GetTempPath(), "YA-CONTEST-aggiornamento");
        var cache = Environment.GetEnvironmentVariable("XDG_CACHE_HOME");
        if (cache is not { Length: > 0 } || !Path.IsPathRooted(cache))
            cache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cache");
        return Path.Combine(cache, "ya-contest", "aggiornamento");
    }

    /// <summary>
    /// Un altro YA-CONTEST (o YA-CONTEST-VHF) aperto dalla stessa cartella di questo: il nome, o null se non c'è.
    /// Finché è aperto non si aggiorna: il setup lo chiuderebbe, magari in gara, e la copia dei file resterebbe a metà.
    /// Le AppImage hanno ognuna la sua cartella e non risultano: lì il file si cambia intero, senza danni per chi è aperto.
    /// </summary>
    public static string? OtherCopy()
    {
        try
        {
            int pid = Environment.ProcessId;
            // anche la propria cartella si legge dal sistema, perché i due percorsi siano scritti allo stesso modo
            var mine = Path.GetDirectoryName(ProgramPath(pid) ?? "");
            return OtherCopy(string.IsNullOrEmpty(mine) ? AppContext.BaseDirectory : mine, pid, RunningCopies());
        }
        catch { return null; }   // mai un errore alla chiusura
    }

    public static string? OtherCopy(string folder, int pid, IEnumerable<(int Pid, string? Path)> running)
    {
        var cmp = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        static string Dir(string d) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(d));
        var names = running.Where(r => r.Pid != pid && !string.IsNullOrEmpty(r.Path) && string.Equals(Dir(Path.GetDirectoryName(r.Path)!), Dir(folder), cmp))
            .Select(r => Path.GetFileName(r.Path)!).Select(n => n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? n[..^4] : n).ToList();
        return new[] { "YA-CONTEST", "YA-CONTEST-VHF" }.FirstOrDefault(n => names.Any(x => string.Equals(x, n, cmp)));
    }

    /// <summary>Processi che si chiamano YA-CONTEST…, col percorso; null se il sistema non lo fa leggere (chi chiama li ignora).</summary>
    public static List<(int Pid, string? Path)> RunningCopies()
    {
        var found = new List<(int, string?)>();
        foreach (var p in Process.GetProcesses())
            using (p)
                try { if (p.ProcessName.StartsWith("YA-CONTEST", StringComparison.OrdinalIgnoreCase)) found.Add((p.Id, ProgramPath(p.Id))); }
                catch { }   // finito intanto
        return found;
    }

    static string? ProgramPath(int pid)
    {
        try
        {
            if (!OperatingSystem.IsWindows()) { using var p = Process.GetProcessById(pid); return p.MainModule?.FileName; }
            // MainModule non legge i programmi avviati come amministratore; questa richiesta ridotta sì
            var h = OpenProcess(0x1000, false, pid);   // PROCESS_QUERY_LIMITED_INFORMATION
            if (h == IntPtr.Zero) return null;
            try { var b = new char[2048]; int n = b.Length; return QueryFullProcessImageName(h, 0, b, ref n) ? new string(b, 0, n) : null; }
            finally { CloseHandle(h); }
        }
        catch { return null; }
    }

    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access, bool inherit, int pid);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "QueryFullProcessImageNameW")] static extern bool QueryFullProcessImageName(IntPtr h, int flags, [Out] char[] name, ref int size);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);

    /// <summary>Crea la cartella e, su Linux e macOS, la chiude agli altri utenti (0700) anche se esisteva già.</summary>
    public static void CreatePrivate(string dir)
    {
        Directory.CreateDirectory(dir);
#if NET7_0_OR_GREATER
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(dir, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
#endif
    }

    /// <summary>Tipo di installazione e cosa succede alla chiusura (Impostazioni); per i pacchetti Linux e None lo dice già HowItUpdates.</summary>
    public static string KindText(InstallKind kind) => kind switch
    {
        InstallKind.WindowsSetup => "Windows col setup: alla chiusura parte il setup nuovo, in silenzio.",
        InstallKind.Folder => "Cartella senza installazione: si aggiorna alla chiusura.",
        InstallKind.AppImage => "File AppImage: alla chiusura il nuovo prende il posto del vecchio.",
        InstallKind.MacApp => "App per macOS: alla chiusura la nuova prende il posto della vecchia.",
        _ => "",
    };

    /// <summary>Come si aggiorna questa installazione (finestra dell'aggiornamento e Impostazioni).</summary>
    public static string HowItUpdates(InstallKind kind, string? manager, bool canElevate) => kind switch
    {
        InstallKind.WindowsSetup or InstallKind.AppImage or InstallKind.MacApp => "Il log e le impostazioni restano: l'installazione sostituisce solo il programma.",
        InstallKind.Folder => "Il pacchetto si ricopia sopra la cartella del programma: il log, le impostazioni e il profilo portatile restano.",
        InstallKind.Apt or InstallKind.Package when manager == null => "Su questo sistema il pacchetto non si può installare da qui: scarica quello nuovo dalla pagina della release e installalo a mano.",
        InstallKind.Apt or InstallKind.Package when !canElevate => "Manca pkexec (polkit), che serve a chiedere la password: il pacchetto si scarica da solo, ma lo installi tu col comando indicato.",
        InstallKind.Apt => "Installato col pacchetto .deb: quello nuovo si installa alla chiusura, e il sistema ti chiede la password. Arriva anche con gli aggiornamenti del sistema.",
        InstallKind.Package => "Installato con un pacchetto rpm, Arch o Slackware: quello nuovo si installa alla chiusura, e il sistema ti chiede la password.",
        _ => "La cartella del programma non è scrivibile: scarica il pacchetto del tuo sistema dalla pagina della release.",
    };

    public static string AssetSuffix(InstallKind kind, string package) => kind switch
    {
        InstallKind.WindowsSetup => "-" + package + "-setup.exe",
        InstallKind.AppImage => package.EndsWith("arm64") ? "-aarch64.AppImage" : "-x86_64.AppImage",
        InstallKind.MacApp => package.EndsWith("arm64") ? "-mac-apple-silicon-app.zip" : "-mac-intel-app.zip",
        _ => "-" + package + (package.StartsWith("win") || package.StartsWith("osx") ? ".zip" : ".tar.gz"),
    };

    public static string Sha256Of(string path)
    {
        using var fs = File.OpenRead(path);
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(fs)).ToLowerInvariant();
    }

    /// <summary>
    /// Copione che aspetta la chiusura del programma (pid) e poi avvia il setup in silenzio (Windows):
    /// il setup chiede da solo i permessi di amministratore se l'installazione era per tutti.
    /// </summary>
    public static string WindowsSetupScript(int pid, string setup, bool restart)
    {
        var sb = new StringBuilder();
        sb.AppendLine("@echo off");
        sb.AppendLine(":attendi");
        sb.AppendLine($"tasklist /FI \"PID eq {pid}\" 2>nul | find \"{pid}\" >nul && (timeout /t 1 /nobreak >nul & goto attendi)");
        sb.AppendLine($"start \"\" \"{setup}\" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /RIAVVIA={(restart ? 1 : 0)}");
        sb.AppendLine("del \"%~f0\"");
        return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
    }

    /// <summary>
    /// Copione che aspetta la chiusura del programma e ricopia la cartella nuova sopra quella vecchia.
    /// Copia senza cancellare: il profilo portatile, portable.txt e i file aggiunti dall'utente restano.
    /// </summary>
    public static string SwapScript(bool windows, int pid, string staging, string app, string exeName, bool restart)
    {
        var sb = new StringBuilder();
        if (windows)
        {
            sb.AppendLine("@echo off");
            sb.AppendLine(":attendi");
            sb.AppendLine($"tasklist /FI \"PID eq {pid}\" 2>nul | find \"{pid}\" >nul && (timeout /t 1 /nobreak >nul & goto attendi)");
            // /R e /W: il modulo VHF può chiudersi qualche secondo dopo
            sb.AppendLine($"robocopy \"{staging}\" \"{app.TrimEnd('\\')}\" /E /R:15 /W:2 /NFL /NDL /NJH /NJS /NP >nul");
            if (restart) sb.AppendLine($"start \"\" \"{Path.Combine(app, exeName)}\"");
            sb.AppendLine($"rmdir /s /q \"{staging}\"");
            sb.AppendLine("del \"%~f0\"");
            return sb.ToString().Replace("\r\n", "\n").Replace("\n", "\r\n");
        }
        static string Q(string s) => "'" + s.Replace("'", "'\\''") + "'";
        sb.Append("#!/bin/sh\n");
        sb.Append($"while kill -0 {pid} 2>/dev/null; do sleep 1; done\n");
        // via prima i file che cambiano: su macOS un programma firmato riscritto sul posto non parte più
        sb.Append($"(cd {Q(staging)} && find . -type f) | while IFS= read -r f; do rm -f {Q(app)}/\"$f\"; done\n");
        sb.Append($"cp -Rf {Q(staging)}/. {Q(app)}/ || exit 1\n");
        sb.Append($"chmod +x {Q(Path.Combine(app, exeName))} {Q(Path.Combine(app, exeName + "-VHF"))} 2>/dev/null\n");
        sb.Append($"rm -rf {Q(staging)}\n");
        if (restart) sb.Append($"nohup {Q(Path.Combine(app, exeName))} >/dev/null 2>&1 &\n");
        sb.Append("rm -f \"$0\"\n");
        return sb.ToString();
    }

    /// <summary>
    /// Copione per macOS (YA-CONTEST.app) e per le AppImage: aspetta la chiusura e mette il nuovo al posto del vecchio, tutto intero.
    /// Il vecchio si cancella solo quando il nuovo è al suo posto; se qualcosa va storto torna quello di prima.
    /// </summary>
    public static string ReplaceScript(int pid, string fresh, string target, bool restart, bool macApp)
    {
        static string Q(string s) => "'" + s.Replace("'", "'\\''") + "'";
        string neu = Q(target + ".nuovo"), old = Q(target + ".vecchio"), t = Q(target);
        var sb = new StringBuilder();
        sb.Append("#!/bin/sh\n");
        sb.Append($"while kill -0 {pid} 2>/dev/null; do sleep 1; done\n");
        sb.Append($"rm -rf {neu} {old}\n");
        // prima la copia accanto al programma (stesso disco), poi due cambi di nome immediati
        sb.Append($"cp -R {Q(fresh)} {neu} || {{ rm -rf {neu}; exit 1; }}\n");
        if (!macApp) sb.Append($"chmod +x {neu}\n");
        sb.Append($"mv {t} {old} || {{ rm -rf {neu}; exit 1; }}\n");
        sb.Append($"mv {neu} {t} || {{ mv {old} {t}; exit 1; }}\n");
        sb.Append($"rm -rf {old} {Q(fresh)}\n");
        if (restart) sb.Append(macApp ? $"open {t}\n" : $"nohup {t} >/dev/null 2>&1 &\n");
        sb.Append("rm -f \"$0\"\n");
        return sb.ToString();
    }

    /// <summary>Nel pacchetto c'è una sola cartella YA-CONTEST-&lt;ver&gt;-&lt;rid&gt;: quella è la radice nuova.</summary>
    public static string PackageRoot(string extracted)
    {
        var dirs = Directory.GetDirectories(extracted);
        var files = Directory.GetFiles(extracted);
        return dirs.Length == 1 && files.Length == 0 ? dirs[0] : extracted;
    }
}
