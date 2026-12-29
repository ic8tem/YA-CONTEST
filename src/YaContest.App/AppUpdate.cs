// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;

namespace YaContest.App;

/// <summary>
/// Aggiornamento dell'applicazione dalle release di GitHub, all'avvio dopo 15 s e poi ogni 6 ore.
/// Windows col setup: scarica il setup giusto (win-x64 o win7-x86), controlla lo SHA-256 e lo avvia in silenzio quando chiudi.
/// Linux col pacchetto .deb: arriva con apt (archivio firmato di YA-CONTEST); qui solo l'avviso.
/// Cartella portatile (zip di Windows, tar.gz di Linux, zip di macOS): scarica il pacchetto e lo ricopia sopra la cartella quando chiudi.
/// Mai durante il contest: si installa alla chiusura, o subito se lo chiedi.
/// </summary>
public sealed partial class AppServices
{
    string _offered = "";
    /// <summary>Aggiornamento scaricato e controllato, da installare alla chiusura.</summary>
    PendingUpdate? _pending;
    bool _downloading;

    sealed record PendingUpdate(AppRelease Release, InstallKind Kind, string Path);

    public bool HasPendingUpdate => _pending != null;

    static InstallKind Kind => Updater.Detect(AppContext.BaseDirectory);

    void ScheduleAppUpdateCheck()
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(15)).ConfigureAwait(false);
            CleanOldDownloads();
            while (true)
            {
                if (_s.AutoCheckAppUpdates) { try { await CheckAppUpdateAsync(false).ConfigureAwait(false); } catch { } }
                await Task.Delay(TimeSpan.FromHours(6)).ConfigureAwait(false);
            }
        });
    }

    /// <summary>Via gli aggiornamenti già installati (versione uguale o più vecchia di questa) dalla cartella temporanea.</summary>
    static void CleanOldDownloads()
    {
        try
        {
            var root = Path.Combine(Path.GetTempPath(), "YA-CONTEST-aggiornamento");
            if (!Directory.Exists(root) || !System.Version.TryParse(Version, out var mine)) return;
            foreach (var d in Directory.GetDirectories(root))
                if (System.Version.TryParse(Path.GetFileName(d), out var v) && v <= mine)
                    try { Directory.Delete(d, true); } catch { }
        }
        catch { }
    }

    static HttpClient Http(TimeSpan timeout)
    {
        var http = new HttpClient { Timeout = timeout };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST/" + Version);
        return http;
    }

    public async Task CheckAppUpdateAsync(bool manual)
    {
        AppRelease? rel;
        try
        {
            using var http = Http(TimeSpan.FromSeconds(30));
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            rel = Updater.PickLatest(await http.GetStringAsync(Updater.ReleasesApi), _s.AppUpdatePrereleases);
            _s.LastAppUpdateCheck = DateTime.UtcNow; try { _s.Save(); } catch { }
        }
        catch (Exception ex)
        {
            Diagnostics.Write("Controllo aggiornamenti", ex);
            if (manual) _w.Toast("Controllo aggiornamenti non riuscito: " + ErrorText.Of(ex));
            return;
        }
        var mine = System.Version.TryParse(Version, out var mv) ? mv : new System.Version(0, 0, 0);
        if (rel == null || rel.Version <= mine)
        {
            if (manual) _w.Toast($"YA-CONTEST {Version} è l'ultima versione");
            return;
        }
        if (!manual && _pending?.Release.Version == rel.Version) return;
        if (!manual && (_s.SkipAppVersion == rel.Tag || _offered == rel.Tag)) return;   // «Più tardi»: non di nuovo nella stessa sessione
        _offered = rel.Tag;
        var kind = Kind;
        if (!manual && _s.AppUpdateAuto && kind is InstallKind.WindowsSetup or InstallKind.Folder or InstallKind.AppImage or InstallKind.MacApp)
        {
            // in sottofondo: niente finestre durante il contest, solo un avviso quando è pronto
            if (await DownloadAsync(rel, kind, null).ConfigureAwait(false) is { } p)
            {
                _pending = p;
                _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} è pronto: si installa quando chiudi il programma (Aiuto › Aggiornamenti › Installa ora)");
                return;
            }
        }
        else if (!manual && _s.AppUpdateAuto && kind == InstallKind.Apt)
        {
            _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} è uscito: arriva con gli aggiornamenti del sistema (sudo apt update && sudo apt upgrade)");
            return;
        }
        Dispatcher.UIThread.Post(() => ShowUpdateDialog(rel));
    }

    /// <summary>Scarica il file giusto, controlla lo SHA-256 dichiarato da GitHub e (cartella) lo estrae. Null se non riesce.</summary>
    async Task<PendingUpdate?> DownloadAsync(AppRelease rel, InstallKind kind, Action<string>? progress)
    {
        if (_downloading) return null;
        _downloading = true;
        try
        {
            var asset = rel.Asset(Updater.AssetSuffix(kind)) ?? throw new InvalidOperationException("nella release non c'è il pacchetto per questo sistema");
            if (asset.Sha256 == null) throw new InvalidOperationException("la release non dichiara lo SHA-256 del pacchetto");
            var dir = Path.Combine(Path.GetTempPath(), "YA-CONTEST-aggiornamento", rel.Version.ToString(3));
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, asset.Name);
            if (!File.Exists(file) || Updater.Sha256Of(file) != asset.Sha256)
            {
                progress?.Invoke("Scarico " + asset.Name + "…");
                using var http = Http(TimeSpan.FromMinutes(20));
                using (var resp = await http.GetAsync(asset.Url, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false))
                {
                    resp.EnsureSuccessStatusCode();
                    using var src = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false);
                    using var dst = File.Create(file + ".part");
                    await src.CopyToAsync(dst).ConfigureAwait(false);
                }
                File.Move(file + ".part", file, true);
                if (Updater.Sha256Of(file) != asset.Sha256) { File.Delete(file); throw new InvalidDataException("il file scaricato non corrisponde (SHA-256)"); }
            }
            if (kind is InstallKind.WindowsSetup or InstallKind.AppImage) return new PendingUpdate(rel, kind, file);
            progress?.Invoke("Estraggo il pacchetto…");
            var ex = Path.Combine(dir, "estratto");
            if (Directory.Exists(ex)) Directory.Delete(ex, true);
            Directory.CreateDirectory(ex);
            await Task.Run(() => Extract(file, ex)).ConfigureAwait(false);
            if (kind == InstallKind.MacApp)
            {
                var app = Path.Combine(ex, "YA-CONTEST.app");
                if (!File.Exists(Path.Combine(app, "Contents", "MacOS", "YA-CONTEST"))) throw new InvalidDataException("nel pacchetto manca " + Path.GetFileName(app));
                return new PendingUpdate(rel, kind, app);
            }
            var root = Updater.PackageRoot(ex);
            var exe = OperatingSystem.IsWindows() ? "YA-CONTEST.exe" : "YA-CONTEST";
            if (!File.Exists(Path.Combine(root, exe))) throw new InvalidDataException("nel pacchetto manca " + exe);
            return new PendingUpdate(rel, kind, root);
        }
        catch (Exception e)
        {
            Diagnostics.Write("Scaricamento aggiornamento", e);
            progress?.Invoke("Non riuscito: " + ErrorText.Of(e));
            return null;
        }
        finally { _downloading = false; }
    }

    static void Extract(string archive, string dest)
    {
        if (archive.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) { ZipFile.ExtractToDirectory(archive, dest, true); return; }
#if NET7_0_OR_GREATER
        using var fs = File.OpenRead(archive);
        using var gz = new GZipStream(fs, CompressionMode.Decompress);
        System.Formats.Tar.TarFile.ExtractToDirectory(gz, dest, true);
#else
        throw new PlatformNotSupportedException("tar.gz");
#endif
    }

    /// <summary>
    /// Avvia l'installazione, che aspetta la chiusura di questo processo. Alla chiusura del programma (restart = false)
    /// o da «Installa ora» (restart = true: poi il programma si chiude e si riapre aggiornato).
    /// </summary>
    public bool RunPendingUpdate(bool restart)
    {
        var p = _pending;
        if (p == null) return false;
        _pending = null;
        try
        {
            int pid = Environment.ProcessId;
            if (OperatingSystem.IsWindows())
            {
                var script = p.Kind == InstallKind.WindowsSetup
                    ? Updater.WindowsSetupScript(pid, p.Path, restart)
                    : Updater.SwapScript(true, pid, p.Path, AppContext.BaseDirectory, "YA-CONTEST.exe", restart);
                var cmd = Path.Combine(Path.GetTempPath(), "ya-contest-aggiorna.cmd");
                File.WriteAllText(cmd, script);
                Process.Start(new ProcessStartInfo("cmd.exe", $"/c \"{cmd}\"") { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetTempPath() });
            }
            else
            {
                var sh = Path.Combine(Path.GetTempPath(), "ya-contest-aggiorna.sh");
                var target = p.Kind switch
                {
                    InstallKind.AppImage => Updater.AppImageFile(AppContext.BaseDirectory),
                    InstallKind.MacApp => Updater.MacBundle(AppContext.BaseDirectory),
                    _ => null,
                };
                File.WriteAllText(sh, target != null
                    ? Updater.ReplaceScript(pid, p.Path, target, restart, p.Kind == InstallKind.MacApp)
                    : Updater.SwapScript(false, pid, p.Path, AppContext.BaseDirectory.TrimEnd('/'), "YA-CONTEST", restart));
                var psi = new ProcessStartInfo("/bin/sh") { UseShellExecute = false };
                psi.ArgumentList.Add(sh);
                Process.Start(psi);
            }
            return true;
        }
        catch (Exception ex)
        {
            Diagnostics.Write("Installazione aggiornamento", ex);
            return false;
        }
    }

    /// <summary>Aiuto › Aggiornamenti › Installa ora: installa e riapre il programma.</summary>
    public void InstallPendingNow()
    {
        if (_pending == null) { _ = CheckAppUpdateAsync(true); return; }
        if (RunPendingUpdate(true)) _w.Close();
    }

    void ShowUpdateDialog(AppRelease rel)
    {
        var kind = Kind;
        bool canInstall = kind is InstallKind.WindowsSetup or InstallKind.Folder or InstallKind.AppImage or InstallKind.MacApp && rel.Asset(Updater.AssetSuffix(kind)) != null;
        var w = new Window { Title = "Aggiornamento di YA-CONTEST", Width = 560, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var status = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var now = new Button { Content = "Installa ora e riapri", IsDefault = canInstall, IsVisible = canInstall };
        var atClose = new Button { Content = "Alla chiusura", IsVisible = canInstall };
        var page = new Button { Content = "Apri la pagina della release", IsVisible = !canInstall, IsDefault = !canInstall };
        var later = new Button { Content = "Più tardi", IsCancel = true };
        var skip = new Button { Content = "Salta questa versione" };
        later.Click += (_, _) => w.Close();
        page.Click += (_, _) => { _ = w.Launcher.LaunchUriAsync(new Uri(rel.PageUrl)); w.Close(); };
        skip.Click += (_, _) => { _s.SkipAppVersion = rel.Tag; try { _s.Save(); } catch { } w.Close(); };
        async Task<bool> Ready()
        {
            if (_pending?.Release.Version == rel.Version) return true;
            now.IsEnabled = atClose.IsEnabled = skip.IsEnabled = false;
            var p = await DownloadAsync(rel, kind, s => Dispatcher.UIThread.Post(() => status.Text = s));
            if (p == null) { page.IsVisible = true; now.IsVisible = atClose.IsVisible = false; skip.IsEnabled = true; return false; }
            _pending = p;
            return true;
        }
        now.Click += async (_, _) =>
        {
            if (!await Ready()) return;
            status.Text = "Installo: YA-CONTEST si chiude e si riapre.";
            await Task.Delay(600);
            w.Close();
            InstallPendingNow();
        };
        atClose.Click += async (_, _) =>
        {
            if (!await Ready()) return;
            _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} si installa quando chiudi il programma");
            w.Close();
        };
        // solo le novità: dopo il primo titolo c'è la tabella dei pacchetti
        var notes = rel.Notes.Replace("\r", "").Split("\n## ")[0].Trim();
        if (notes.Length > 600) notes = notes[..600] + "…";
        string how = kind switch
        {
            InstallKind.WindowsSetup or InstallKind.AppImage or InstallKind.MacApp => "Il log e le impostazioni restano: l'installazione sostituisce solo il programma.",
            InstallKind.Folder => "Il pacchetto si ricopia sopra la cartella del programma: il log, le impostazioni e il profilo portatile restano.",
            InstallKind.Apt => "Installato col pacchetto .deb: si aggiorna con il sistema (Aggiornamenti software, oppure sudo apt update && sudo apt upgrade).",
            InstallKind.Package => "Installato con un pacchetto rpm, Arch o Slackware: scarica quello nuovo dalla pagina della release e installalo sopra.",
            _ => "La cartella del programma non è scrivibile: scarica il pacchetto del tuo sistema dalla pagina della release.",
        };
        w.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20), Spacing = 12,
            Children =
            {
                new TextBlock { Text = $"È disponibile YA-CONTEST {rel.Version.ToString(3)} (tu hai la {Version}).", FontWeight = Avalonia.Media.FontWeight.Bold, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                new TextBlock { Text = notes, TextWrapping = Avalonia.Media.TextWrapping.Wrap, IsVisible = notes.Length > 0 },
                new TextBlock { Text = how, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                status,
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { skip, later, page, atClose, now } },
            },
        };
        _ = w.ShowDialog(_w);
    }
}
