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
/// Linux con un pacchetto (.deb, .rpm, Arch, Slackware): scarica quello nuovo in una cartella privata e, chiuso il programma, lo fa installare
/// al gestore del sistema. La password la chiede il sistema (pkexec): il programma non la vede mai. Vedi packaging/linux/aggiorna-pacchetto.
/// Cartella portatile (zip di Windows, tar.gz di Linux, zip di macOS): scarica il pacchetto e lo ricopia sopra la cartella quando chiudi.
/// Mai durante il contest: si installa alla chiusura, o subito se lo chiedi.
/// </summary>
public sealed partial class AppServices
{
    string _offered = "";
    /// <summary>Aggiornamento scaricato e controllato, da installare alla chiusura.</summary>
    PendingUpdate? _pending;
    bool _downloading;

    /// <summary>Auto: scaricato da solo, quindi non si installa se intanto l'aggiornamento automatico è stato spento.</summary>
    sealed record PendingUpdate(AppRelease Release, InstallKind Kind, string Path, string Sha256, bool Auto);

    public bool HasPendingUpdate => _pending != null;

    static InstallKind Kind => Updater.Detect(AppContext.BaseDirectory);

    static string PackageScript => Path.Combine(AppContext.BaseDirectory, "aggiorna-pacchetto");
    /// <summary>Su questo sistema il programma può far installare un pacchetto Linux (pkexec e il copione ci sono).</summary>
    static bool CanInstallPackage => Updater.CanElevate && File.Exists(PackageScript);

    static string OutcomeFile => Path.Combine(Updater.DownloadRoot(), "esito");
    static PackageOutcome? ReadOutcome() { try { return PackageOutcome.Parse(File.ReadAllText(OutcomeFile)); } catch { return null; } }
    static void WriteOutcome(PackageOutcome o)
    {
        try { Updater.CreatePrivate(Updater.DownloadRoot()); File.WriteAllText(OutcomeFile, o + "\n"); }
        catch (Exception ex) { Diagnostics.Write("Esito dell'aggiornamento", ex); }
    }

    /// <summary>Comando a mano per il pacchetto scaricato di questa versione; vuoto se il file non c'è.</summary>
    static string ManualCommandFor(System.Version v)
    {
        try
        {
            var suffix = Updater.AssetSuffix(Kind);
            var dir = Path.Combine(Updater.DownloadRoot(), v.ToString(3));
            return suffix.Length > 0 && Directory.Exists(dir) && Directory.GetFiles(dir).FirstOrDefault(f => f.EndsWith(suffix)) is { } file
                ? Updater.ManualCommand(Updater.LinuxManager(Kind), file) : "";
        }
        catch { return ""; }
    }

    /// <summary>
    /// Dopo un'installazione non riuscita (password annullata, pkexec assente, gestore occupato…): lo dice una volta sola, col comando
    /// da dare a mano. Quella versione non si ripropone più da sola, solo da Aiuto › Aggiornamenti.
    /// </summary>
    void ReportPackageOutcome()
    {
        if (ReadOutcome() is not { } o) return;
        if (!System.Version.TryParse(Version, out var mine) || o.Version <= mine)
        {
            try { File.Delete(OutcomeFile); } catch { }
            return;
        }
        if (o.Told || o.Retry) return;
        WriteOutcome(o with { Told = true });
        Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"{o}; dettagli in {Path.Combine(Updater.DownloadRoot(), "registro.txt")}");
        _w.Toast($"YA-CONTEST {o.Version.ToString(3)} non si è installato: {o.Reason}. Come fare è in Impostazioni › Rete › Aggiornamento automatico");
    }

    /// <summary>Impostazioni › Rete › Aggiornamento automatico: come si aggiorna questa installazione, ultimo controllo ed eventuale comando a mano.</summary>
    internal static string UpdateSummary(Settings s)
    {
        var kind = Kind;
        var t = (Updater.KindText(kind) + "\n" + Updater.HowItUpdates(kind, Updater.LinuxManager(kind), CanInstallPackage)).Trim()
            + "\nUltimo controllo riuscito: " + (s.LastAppUpdateCheck is { } d ? d.ToString("dd/MM/yyyy HH:mm") + " UTC" : "mai") + ".";
        if (Updater.IsPackage(kind) && ReadOutcome() is { } o && System.Version.TryParse(Version, out var mine) && o.Version > mine)
        {
            t += $"\nYA-CONTEST {o.Version.ToString(3)} non si è installato: {o.Reason}. Riprova da Aiuto › Aggiornamenti del programma › Controlla adesso";
            var cmd = ManualCommandFor(o.Version);
            t += cmd.Length > 0 ? ", oppure chiudi il programma e dai questo comando:\n" + cmd : ".";
        }
        return t;
    }

    void ScheduleAppUpdateCheck()
    {
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(15)).ConfigureAwait(false);
            CleanOldDownloads();
            if (OperatingSystem.IsLinux()) ReportPackageOutcome();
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
            var root = Updater.DownloadRoot();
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
        bool package = Updater.IsPackage(kind);
        // pacchetto già rifiutato o non riuscito: non si ripropone a ogni chiusura né a ogni avvio
        if (!manual && package && ReadOutcome() is { Retry: false } o && o.Version == rel.Version) return;
        if (!manual && _s.AppUpdateAuto && CanDownload(rel, kind))
        {
            // in sottofondo: niente finestre durante il contest, solo un avviso quando è pronto
            if (await DownloadAsync(rel, kind, null, true).ConfigureAwait(false) is { } p)
            {
                if (package && !CanInstallPackage)
                {
                    WriteOutcome(new PackageOutcome(rel.Version, 127, true));
                    _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} è scaricato, ma qui manca pkexec: il comando per installarlo è in Impostazioni › Rete › Aggiornamento automatico");
                    return;
                }
                _pending = p;
                _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} è pronto: si installa quando chiudi il programma (Aiuto › Aggiornamenti › Installa ora)");
                return;
            }
            // senza rete non si apre niente: in gara una finestra toglierebbe la tastiera al log
            _offered = "";
            _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} non si è scaricato: riprovo fra 6 ore");
            return;
        }
        Dispatcher.UIThread.Post(() => ShowUpdateDialog(rel));
    }

    /// <summary>Nella release c'è il file per questo sistema (None: cartella non scrivibile, si apre solo la pagina).</summary>
    static bool CanDownload(AppRelease rel, InstallKind kind) => kind != InstallKind.None && rel.Asset(Updater.AssetSuffix(kind)) != null;

    /// <summary>Scarica il file giusto, controlla lo SHA-256 dichiarato da GitHub e (cartella) lo estrae. Null se non riesce.</summary>
    async Task<PendingUpdate?> DownloadAsync(AppRelease rel, InstallKind kind, Action<string>? progress, bool auto)
    {
        if (_downloading) return null;
        _downloading = true;
        try
        {
            var asset = rel.Asset(Updater.AssetSuffix(kind)) ?? throw new InvalidOperationException("nella release non c'è il pacchetto per questo sistema");
            if (asset.Sha256 == null) throw new InvalidOperationException("la release non dichiara lo SHA-256 del pacchetto");
            var dir = Path.Combine(Updater.DownloadRoot(), rel.Version.ToString(3));
            Updater.CreatePrivate(Updater.DownloadRoot());
            Updater.CreatePrivate(dir);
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
            PendingUpdate Done(string path) => new(rel, kind, path, asset.Sha256, auto);
            if (kind is InstallKind.WindowsSetup or InstallKind.AppImage || Updater.IsPackage(kind)) return Done(file);
            progress?.Invoke("Estraggo il pacchetto…");
            var ex = Path.Combine(dir, "estratto");
            if (Directory.Exists(ex)) Directory.Delete(ex, true);
            Directory.CreateDirectory(ex);
            await Task.Run(() => Extract(file, ex)).ConfigureAwait(false);
            if (kind == InstallKind.MacApp)
            {
                var app = Path.Combine(ex, "YA-CONTEST.app");
                if (!File.Exists(Path.Combine(app, "Contents", "MacOS", "YA-CONTEST"))) throw new InvalidDataException("nel pacchetto manca " + Path.GetFileName(app));
                return Done(app);
            }
            var root = Updater.PackageRoot(ex);
            var exe = OperatingSystem.IsWindows() ? "YA-CONTEST.exe" : "YA-CONTEST";
            if (!File.Exists(Path.Combine(root, exe))) throw new InvalidDataException("nel pacchetto manca " + exe);
            return Done(root);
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
        if (Updater.OtherCopy() is { } other)
        {
            // resta in attesa: il file scaricato non si cancella e si riprova alla prossima chiusura
            Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"rimandato: dalla stessa cartella è aperto {other}");
            return false;
        }
        _pending = null;
        if (!restart && p.Auto && !(_s.AutoCheckAppUpdates && _s.AppUpdateAuto)) return false;   // spento dopo averlo scaricato
        try
        {
            int pid = Environment.ProcessId;
            if (Updater.IsPackage(p.Kind)) return StartPackageInstall(p, pid, restart);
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
                var sh = Path.Combine(Updater.DownloadRoot(), "ya-contest-aggiorna.sh");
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

    /// <summary>
    /// Pacchetto Linux: ricontrolla il file e avvia il copione del pacchetto installato, che aspetta la chiusura di questo processo e fa
    /// chiedere la password al sistema. Il copione ricontrolla lo SHA-256 sulla copia di root, che nessun altro può cambiare.
    /// </summary>
    static bool StartPackageInstall(PendingUpdate p, int pid, bool restart)
    {
        if (!CanInstallPackage || Updater.LinuxManager(p.Kind) is not { } manager) return false;
        // il sistema può averlo già aggiornato mentre il programma era aperto (apt): niente password per niente
        var onDisk = FileVersionInfo.GetVersionInfo(Path.Combine(AppContext.BaseDirectory, "YA-CONTEST.dll")).FileVersion;
        if (!restart && System.Version.TryParse(onDisk, out var have) && have >= p.Release.Version) return false;
        if (Updater.Sha256Of(p.Path) != p.Sha256)
        {
            File.Delete(p.Path);
            throw new InvalidDataException("il file scaricato non corrisponde più (SHA-256)");
        }
        var psi = new ProcessStartInfo("/bin/sh") { UseShellExecute = false };
        foreach (var a in Updater.PackageInstallArgs(PackageScript, pid, restart, Updater.DownloadRoot(), p.Release.Version, manager, Path.GetFileName(p.Path), p.Sha256))
            psi.ArgumentList.Add(a);
        Process.Start(psi);
        return true;
    }

    /// <summary>Aiuto › Aggiornamenti › Installa ora: installa e riapre il programma.</summary>
    public void InstallPendingNow()
    {
        if (_pending == null) { _ = CheckAppUpdateAsync(true); return; }
        if (OtherCopyText() is { } t) { _ = new NoticeDialog("Aggiornamento di YA-CONTEST", t).ShowDialog(_w); return; }
        if (RunPendingUpdate(true)) _w.Close();
        else _w.Toast("L'aggiornamento non è partito: riprova da Aiuto › Aggiornamenti del programma › Controlla adesso");
    }

    /// <summary>Cosa chiudere prima di installare; null se si può procedere.</summary>
    static string? OtherCopyText() => Updater.OtherCopy() switch
    {
        null => null,
        "YA-CONTEST-VHF" => "Chiudi prima il modulo YA-CONTEST-VHF, poi scegli di nuovo «Installa ora».",
        _ => "Chiudi prima l'altra copia di YA-CONTEST, poi scegli di nuovo «Installa ora».",
    };

    void ShowUpdateDialog(AppRelease rel)
    {
        if (_w.GuideOpen) { _w.AfterGuide(() => ShowUpdateDialog(rel)); return; }   // un avviso alla volta: prima finisce la verifica guidata
        var kind = Kind;
        bool canInstall = CanDownload(rel, kind);
        bool byHand = canInstall && Updater.IsPackage(kind) && !CanInstallPackage;   // si scarica, poi il comando lo dà l'utente
        var w = new Window { Title = "Aggiornamento di YA-CONTEST", Width = 560, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var status = new SelectableTextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var now = new Button { Content = byHand ? "Scarica" : "Installa ora e riapri", IsDefault = canInstall, IsVisible = canInstall };
        var atClose = new Button { Content = "Alla chiusura", IsVisible = canInstall && !byHand };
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
            var p = await DownloadAsync(rel, kind, s => Dispatcher.UIThread.Post(() => status.Text = s), false);
            if (p == null) { page.IsVisible = true; now.IsVisible = atClose.IsVisible = false; skip.IsEnabled = true; return false; }
            if (byHand)
            {
                now.IsVisible = false; skip.IsEnabled = true;
                status.Text = "Scaricato e controllato. Chiudi il programma e dai questo comando:\n" + Updater.ManualCommand(Updater.LinuxManager(kind), p.Path);
                return false;
            }
            _pending = p;
            return true;
        }
        now.Click += async (_, _) =>
        {
            if (!await Ready()) return;
            if (OtherCopyText() is { } t) { status.Text = t; now.IsEnabled = atClose.IsEnabled = skip.IsEnabled = true; return; }
            status.Text = Updater.IsPackage(kind) ? "Installo: YA-CONTEST si chiude, il sistema chiede la password e poi il programma si riapre." : "Installo: YA-CONTEST si chiude e si riapre.";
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
        string how = Updater.HowItUpdates(kind, Updater.LinuxManager(kind), CanInstallPackage);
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
