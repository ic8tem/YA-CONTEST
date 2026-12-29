// YA-CONTEST — GPL-3.0-or-later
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
    /// <summary>Linux, pacchetto .deb: si aggiorna con apt (archivio firmato di YA-CONTEST).</summary>
    Apt,
    /// <summary>Cartella scrivibile (zip di Windows, tar.gz di Linux, zip di macOS): si scarica il pacchetto e si ricopia alla chiusura.</summary>
    Folder,
    /// <summary>Linux, pacchetto rpm, Arch o Slackware: non c'è un archivio, il pacchetto nuovo si prende dalla pagina della release.</summary>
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
    public ReleaseAsset? Asset(string suffix) => Assets.FirstOrDefault(a => a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));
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

    /// <summary>Fine del nome del file da scaricare per questo sistema.</summary>
    public static string AssetSuffix(InstallKind kind) => AssetSuffix(kind, PackageName());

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
