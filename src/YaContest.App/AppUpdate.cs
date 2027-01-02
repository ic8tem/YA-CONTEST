// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.Net.Http;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using YaContest.Core.Net;
using YaContest.Core.Update;

namespace YaContest.App;

/// <summary>
/// Aggiornamento dell'applicazione dalle release di GitHub, all'avvio dopo 15 s e poi ogni 6 ore.
/// Windows col setup: scarica il setup giusto (win-x64 o win7-x86), controlla lo SHA-256 e lo avvia in silenzio quando chiudi.
/// Linux con un pacchetto (.deb, .rpm, Arch, Slackware): scarica quello nuovo in una cartella privata e, chiuso il programma, lo fa installare
/// al gestore del sistema. La password la chiede il sistema (pkexec): il programma non la vede mai. Vedi packaging/linux/aggiorna-pacchetto.
/// Cartella portatile (zip di Windows, tar.gz di Linux, zip di macOS): scarica il pacchetto e alla chiusura mette da parte la versione vecchia e
/// al suo posto la nuova; se non ci riesce torna la vecchia (UpdateInstall.cs).
/// Mai durante il contest: si installa alla chiusura, se il contest è finito, o subito se lo chiedi.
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
    /// da dare a mano. Quella versione non si ripropone più da sola, solo da Aiuto › Aggiornamenti. Vale per tutti i tipi di installazione.
    /// </summary>
    void ReportOutcome()
    {
        ConfirmStarted();
        // la sostituzione della cartella lascia l'esito lì: il programma è partito, quindi la copia vecchia si può togliere
        if (_pending == null && !_downloading && Updater.FinishSwap(AppContext.BaseDirectory) is { } swap)
        {
            Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"sostituzione della cartella: {swap}");
            if (swap.Code == PackageOutcome.SwapBroken)
            {
                _w.Toast($"YA-CONTEST {swap.Version.ToString(3)} non si è installato: {swap.Reason}. Chiudi il programma e avvia {Updater.RestoreName(OperatingSystem.IsWindows())} nella sua cartella");
                return;
            }
            WriteOutcome(swap);
        }
        if (ReadOutcome() is not { } o) return;
        if (!System.Version.TryParse(Version, out var mine) || o.Version <= mine)
        {
            // «Torna alla versione precedente» non riuscito (questa versione era già segnata da saltare)
            if (o.Version < mine && !o.Told && _s.SkipAppVersion.TrimStart('v', 'V') == Version) _w.Toast($"Non sono tornato alla {o.Version.ToString(3)}: {o.Reason}");
            try { File.Delete(OutcomeFile); } catch { }
            return;
        }
        if (o.Told || o.Code == 13) return;
        WriteOutcome(o with { Told = true });
        Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"{o}; dettagli in {Path.Combine(Updater.DownloadRoot(), "registro.txt")}");
        _w.Toast($"YA-CONTEST {o.Version.ToString(3)} non si è installato: {o.Reason}. Come fare è in Impostazioni › Rete › Aggiornamento automatico");
    }

    /// <summary>AppImage e app di macOS: questa versione si apre, quindi quella di prima tenuta accanto non serve più (Updater.ReplaceScript).</summary>
    static void ConfirmStarted() => Updater.ConfirmReplace(Kind switch
    {
        InstallKind.AppImage => Updater.AppImageFile(AppContext.BaseDirectory),
        InstallKind.MacApp => Updater.MacBundle(AppContext.BaseDirectory),
        _ => null,
    });

    /// <summary>Impostazioni › Rete › Aggiornamento automatico: come si aggiorna questa installazione, ultimo controllo ed eventuale comando a mano.</summary>
    internal static string UpdateSummary(Settings s)
    {
        var kind = Kind;
        var t = (Updater.KindText(kind) + "\n" + Updater.HowItUpdates(kind, Updater.LinuxManager(kind), CanInstallPackage)).Trim()
            + "\nUltimo controllo riuscito: " + (s.LastAppUpdateCheck is { } d ? d.ToString("dd/MM/yyyy HH:mm") + " UTC" : "mai") + ".";
        if (ReadOutcome() is { } o && System.Version.TryParse(Version, out var mine) && o.Version > mine)
        {
            t += $"\nYA-CONTEST {o.Version.ToString(3)} non si è installato: {o.Reason}. Riprova da Aiuto › Aggiornamenti del programma › Controlla adesso";
            var cmd = ManualCommandFor(o.Version);
            t += cmd.Length > 0 ? ", oppure chiudi il programma e dai questo comando:\n" + cmd : ".";
        }
        return t;
    }

    void ScheduleAppUpdateCheck()
    {
        // da quale versione si arriva: serve a «Torna alla versione precedente»
        if (_s.LastAppVersion != Version)
        {
            _s.PreviousAppVersion = _s.LastAppVersion; _s.LastAppVersion = Version;
            try { _s.Save(); } catch { }
        }
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(15)).ConfigureAwait(false);
            CleanOldDownloads();
            try { ReportOutcome(); } catch (Exception ex) { Diagnostics.Write("Esito dell'aggiornamento", ex); }
            await UpdateLoop.Run(() => _s.AutoCheckAppUpdates, InContestAsync, () => CheckAppUpdateAsync(false), Task.Delay).ConfigureAwait(false);
        });
    }

    /// <summary>Contest in corso? Nel dubbio sì: il controllo automatico può aspettare.</summary>
    async Task<bool> InContestAsync()
    {
        if (YaContest.Core.Contest.PracticeLog.Held) return true;   // versione di prova con l'altro programma aperto: può essere in gara lui
        try { return await Dispatcher.UIThread.InvokeAsync(() => _w.ContestForUpdate()); } catch { return true; }
    }

    /// <summary>Via gli aggiornamenti già installati (versione uguale o più vecchia di questa) dalla cartella temporanea.</summary>
    static void CleanOldDownloads()
    {
        try
        {
            var root = Updater.DownloadRoot();
            if (!Directory.Exists(root) || !System.Version.TryParse(Version, out var mine)) return;
            foreach (var d in Directory.GetDirectories(root))
            {
                // quelli di un ritorno indietro restano qualche giorno: con i pacchetti Linux il comando lo dà l'utente, anche dopo
                var n = Path.GetFileName(d); bool back = n.StartsWith(BackPrefix);
                if (System.Version.TryParse(back ? n[BackPrefix.Length..] : n, out var v) && (back ? v == mine || Directory.GetLastWriteTimeUtc(d) < DateTime.UtcNow.AddDays(-7) : v <= mine))
                    try { Directory.Delete(d, true); } catch { }
            }
        }
        catch { }
    }

    const string BackPrefix = "prec-";

    static HttpClient Http(TimeSpan timeout)
    {
        var http = Https.Client(timeout);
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
        // file di due versioni: lo scaricamento cancellerebbe la copia vecchia che l'avviso all'avvio dice di rimettere
        if (!manual && kind == InstallKind.Folder && Updater.Broken(AppContext.BaseDirectory)) return;
        // installazione già rifiutata o non riuscita: non si ripropone a ogni chiusura né a ogni avvio
        if (!manual && ReadOutcome() is { Retry: false } o && o.Version == rel.Version) return;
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
            if (_refused.Length > 0)
            {
                _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} non si installa: {_refused}");
                return;
            }
            // senza rete non si apre niente: in gara una finestra toglierebbe la tastiera al log
            _offered = "";
            if (await InContestAsync().ConfigureAwait(false)) return;   // fermato perché è cominciata la gara: si riprende alla fine (UpdateLoop)
            _w.Toast($"YA-CONTEST {rel.Version.ToString(3)} non si è scaricato: riprovo fra 6 ore");
            return;
        }
        Dispatcher.UIThread.Post(() => ShowUpdateDialog(rel));
    }

    /// <summary>Nella release c'è il file per questo sistema (None: cartella non scrivibile, si apre solo la pagina).</summary>
    static bool CanDownload(AppRelease rel, InstallKind kind) => kind != InstallKind.None && rel.Asset(Updater.AssetSuffix(kind)) != null;

    /// <summary>Motivo per cui l'ultimo file scaricato non si installa (firma, impronta); vuoto se i controlli tornano.</summary>
    string _refused = "";

    /// <summary>Scarica il file giusto, ne controlla firma e impronta e (cartella) lo estrae. Null se non riesce.</summary>
    async Task<PendingUpdate?> DownloadAsync(AppRelease rel, InstallKind kind, Action<string>? progress, bool auto, bool back = false)
    {
        if (_downloading) return null;
        _downloading = true; _refused = "";
        if (kind == InstallKind.Folder) _pending = null;   // la cartella preparata è una sola: quella di prima non c'è più
        try
        {
            Updater.CreatePrivate(Updater.DownloadRoot());
            var job = new Updater.FetchJob(rel, kind, Updater.AssetSuffix(kind), Path.Combine(Updater.DownloadRoot(), (back ? BackPrefix : "") + rel.Version.ToString(3)),
                AppContext.BaseDirectory, Updater.BuiltInKey(), back);
            using var http = Http(TimeSpan.FromMinutes(20));
            // da solo non scarica in gara, nemmeno se comincia adesso; chiesto a mano sì
            var stop = new CancellationTokenSource();
            using var watch = auto ? new Timer(async _ => { if (await InContestAsync().ConfigureAwait(false)) stop.Cancel(); }, null, 20000, 20000) : null;
            var f = await Task.Run(() => Updater.FetchAsync(job, http, progress, stop.Token)).ConfigureAwait(false);
            Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"{rel.Tag} scaricato: impronta giusta, {(f.Signed ? "firma valida" : "senza firma")}");
            return new(rel, kind, f.Path, f.Sha256, auto);
        }
        catch (Exception e)
        {
            if (e is UpdateRefusedException) _refused = e.Message;
            Diagnostics.Write("Scaricamento aggiornamento", e);
            progress?.Invoke("Non riuscito: " + ErrorText.Of(e));
            return null;
        }
        finally { _downloading = false; }
    }

    /// <summary>
    /// Avvia l'installazione, che aspetta la chiusura di questo processo. Alla chiusura del programma (restart = false)
    /// o da «Installa ora» (restart = true: poi il programma si chiude e si riapre aggiornato). hold: perché adesso non si può (contest in
    /// corso…): l'aggiornamento resta scaricato e si riprova alla chiusura dopo, anche se intanto il programma si riapre.
    /// </summary>
    public bool RunPendingUpdate(bool restart, string? hold = null)
    {
        ConfirmStarted();   // chiusa da chi la usa prima dei 15 secondi: partita, non guasta
        var p = _pending;
        if (p == null) return false;
        if (!restart && hold != null)
        {
            Diagnostics.Trace(LogTopic.All, "Aggiornamento", $"{p.Release.Tag} rimandato alla prossima chiusura: {hold}");
            return false;
        }
        CloseOwnVhfModule();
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
            if (p.Kind is InstallKind.WindowsSetup or InstallKind.AppImage && Updater.Sha256Of(p.Path) != p.Sha256)
            {
                File.Delete(p.Path);
                throw new InvalidDataException("il file scaricato non corrisponde più (SHA-256)");
            }
            using var script = p.Kind switch
            {
                InstallKind.WindowsSetup => Updater.StartSetup(p.Path, AppContext.BaseDirectory, pid, restart, OutcomeFile, p.Release.Version),
                InstallKind.AppImage => Updater.StartReplace(p.Path, Updater.AppImageFile(AppContext.BaseDirectory)!, pid, restart, false, OutcomeFile, p.Release.Version),
                InstallKind.MacApp => Updater.StartReplace(p.Path, Updater.MacBundle(AppContext.BaseDirectory)!, pid, restart, true, OutcomeFile, p.Release.Version),
                _ => Updater.StartSwap(AppContext.BaseDirectory, pid, restart, expected: p.Release.Version),
            };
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
        if (RunPendingUpdate(true)) _w.CloseNow();
        else _w.Toast("L'aggiornamento non è partito: riprova da Aiuto › Aggiornamenti del programma › Controlla adesso");
    }

    /// <summary>Cosa chiudere prima di installare; null se si può procedere.</summary>
    string? OtherCopyText(string command = "Installa ora") => Updater.OtherCopy(OwnVhfModule) switch
    {
        null => null,
        "YA-CONTEST-VHF" => $"Chiudi prima il modulo YA-CONTEST-VHF, poi scegli di nuovo «{command}».",
        _ => $"Chiudi prima l'altra copia di YA-CONTEST, poi scegli di nuovo «{command}».",
    };

    /// <summary>
    /// Aiuto › Aggiornamenti › Torna alla versione precedente: la scarica con gli stessi controlli, la mette al posto di questa e riapre. Questa
    /// versione poi si salta (SkipAppVersion, che conoscono anche le versioni vecchie) finché non ne esce un'altra.
    /// </summary>
    public async Task GoBackAsync(bool contest)
    {
        const string title = "Torna alla versione precedente";
        void Say(string t) => _ = new NoticeDialog(title, t).ShowDialog(_w);
        if (_downloading) { Say("Sto già scaricando un aggiornamento: riprova fra poco."); return; }
        if (OtherCopyText(title) is { } open) { Say(open); return; }
        var kind = Kind;
        AppRelease? rel; string tag = "v" + Version;
        try
        {
            using var http = Http(TimeSpan.FromSeconds(30));
            http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            var json = await http.GetStringAsync(Updater.ReleasesApi);
            var mine = System.Version.Parse(Version);
            rel = Updater.PickPrevious(json, mine, System.Version.TryParse(_s.PreviousAppVersion, out var had) ? had : null, _s.AppUpdatePrereleases);
            tag = Updater.Releases(json).FirstOrDefault(r => r.Version == mine)?.Tag ?? tag;
        }
        catch (Exception ex) { Diagnostics.Write(title, ex); Say("Non riesco a leggere l'elenco delle versioni: " + ErrorText.Of(ex)); return; }
        if (rel == null) { Say($"Non c'è una versione precedente a cui tornare (non si scende sotto la {Updater.OldestToGoBack})."); return; }
        if (!CanDownload(rel, kind)) { Say("Da qui non si può: scarica la versione che vuoi dalla pagina " + rel.PageUrl); return; }

        bool package = Updater.IsPackage(kind);
        var ver = rel.Version.ToString(3);
        var text = $"Hai la {Version}: vuoi tornare alla {ver}? Log e impostazioni restano. La {Version} poi non si installa più da sola: aspetto la versione dopo.\n\n" +
                   $"Se con la {Version} hai aperto dei log, fanne prima una copia: la {ver} può non conoscere tutti i loro dati.";
        if (Updater.BuiltInKey() != null && rel.Version < UpdateSignature.FirstSigned) text += $"\n\nLa {ver} è uscita prima della firma dell'autore: controllo solo l'impronta (SHA-256) dichiarata da GitHub.";
        if (contest) text = "ATTENZIONE: c'è un contest in corso. Il programma si chiude e per qualche minuto non puoi registrare QSO.\n\n" + text;
        var w = new Window { Title = title, Width = 560, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var status = new SelectableTextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
        var go = new Button { Content = package ? "Scarica la " + ver : "Torna alla " + ver };
        var no = new Button { Content = "Annulla", IsCancel = true, IsDefault = true };
        no.Click += (_, _) => w.Close();
        go.Click += async (_, _) =>
        {
            go.IsEnabled = false;
            var p = await DownloadAsync(rel, kind, s => Dispatcher.UIThread.Post(() => status.Text = s), false, back: true);
            if (!w.IsVisible || p == null) { go.IsEnabled = true; return; }   // chiusa intanto: ci ha ripensato
            if (!package && OtherCopyText(title) is { } t) { status.Text = t; go.IsEnabled = true; return; }
            var skipped = _s.SkipAppVersion;
            _s.SkipAppVersion = tag; try { _s.Save(); } catch { }
            if (package)
            {
                go.IsVisible = false; no.Content = "Chiudi";
                status.Text = "Scaricata e controllata. Chiudi il programma e dai questo comando:\n" + Updater.GoBackCommand(Updater.LinuxManager(kind), p.Path)
                    + (Updater.LinuxManager(kind) == "apt" ? "\n\nLa seconda riga ferma gli aggiornamenti di apt; per riprenderli: sudo apt-mark unhold ya-contest" : "");
                return;
            }
            _pending = p;
            if (RunPendingUpdate(true)) { w.Close(); _w.CloseNow(); return; }
            _pending = null; _s.SkipAppVersion = skipped; try { _s.Save(); } catch { }
            status.Text = "Non è partito: resta la " + Version + "."; go.IsEnabled = true;
        };
        w.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20), Spacing = 12,
            Children =
            {
                new TextBlock { Text = text, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                status,
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { no, go } },
            },
        };
        _ = w.ShowDialog(_w);
    }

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
            if (p == null) { page.IsVisible = _refused.Length == 0;   // controlli falliti: non si manda a scaricarlo a mano
                now.IsVisible = atClose.IsVisible = false; skip.IsEnabled = true; return false; }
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
