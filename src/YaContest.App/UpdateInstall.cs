// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using YaContest.Core.Update;

namespace YaContest.App;

/// <summary>
/// Scaricamento, controlli e installazione, senza interfaccia: li usano il programma (AppUpdate.cs) e «--prova-aggiornamento».
/// I percorsi arrivano ai copioni come variabili d'ambiente, mai scritti nel testo: cmd legge i .cmd nella pagina codici del sistema e con un
/// accento nel percorso («Nicolò») non trovava più la cartella.
/// </summary>
public static partial class Updater
{
    // ------------------------------------------------------------------ scaricamento e controlli

    /// <summary>
    /// Chiavi pubbliche dell'autore dentro il programma, quella d'uso e quella di riserva (se c'è); null finché
    /// packaging/chiave-aggiornamenti.pub non c'è o è vuoto.
    /// </summary>
    public static string? BuiltInKey()
    {
        static string? Read(string name)
        {
            using var s = typeof(Updater).Assembly.GetManifestResourceStream(name);
            if (s == null) return null;
            using var r = new StreamReader(s);
            return r.ReadToEnd();
        }
        return UpdateSignature.Join(Read("chiave-aggiornamenti.pub"), Read("chiave-aggiornamenti-riserva.pub"));
    }

    /// <summary>Cosa scaricare e con quali regole. Dir: cartella privata per i file; App: cartella del programma da aggiornare.</summary>
    /// <param name="Key">Chiave pubblica (PEM); null: la firma non si controlla.</param>
    /// <param name="GoingBack">Ritorno chiesto a mano: le versioni nate prima della firma si accettano senza, con la sola impronta di GitHub.</param>
    public sealed record FetchJob(AppRelease Release, InstallKind Kind, string Suffix, string Dir, string App, string? Key, bool GoingBack);

    /// <summary>File pronto da installare. Path: il file scaricato, la cartella preparata (Folder) o l'app estratta (MacApp).</summary>
    public sealed record Fetched(string Path, string Sha256, bool Signed);

    /// <summary>
    /// Scarica il file per questo sistema, ne controlla firma e impronta e lo prepara. Un file già scaricato e giusto non si riscarica.
    /// Lancia <see cref="UpdateRefusedException"/> se un controllo non torna: in quel caso non resta niente da installare.
    /// </summary>
    public static async Task<Fetched> FetchAsync(FetchJob job, HttpClient http, Action<string>? progress = null, CancellationToken stop = default)
    {
        var rel = job.Release;
        var asset = rel.Asset(job.Suffix) ?? throw new FileNotFoundException("nella release non c'è il pacchetto per questo sistema");
        if (asset.Name.Length == 0 || asset.Name.IndexOfAny(new[] { '/', '\\', ':' }) >= 0) throw new UpdateRefusedException("nome del file non valido");
        if (asset.Sha256 == null) throw new UpdateRefusedException("la release non dichiara lo SHA-256 del pacchetto");

        // prima la firma, che pesa poco: senza, il pacchetto non si scarica nemmeno
        bool signed = false;
        if (job.Key != null)
        {
            ReleaseAsset? Named(string n) => rel.Assets.FirstOrDefault(a => a.Name == n);
            var sig = Named(UpdateSignature.SigName);
            if (sig != null || !job.GoingBack || rel.Version >= UpdateSignature.FirstSigned)
            {
                progress?.Invoke("Controllo la firma…");
                var sums = Named(UpdateSignature.SumsName);
                var want = UpdateSignature.Check(sums == null ? null : await http.GetByteArrayAsync(sums.Url).ConfigureAwait(false),
                    sig == null ? null : await http.GetStringAsync(sig.Url).ConfigureAwait(false), job.Key, asset.Name, rel.Version);
                if (want != asset.Sha256) throw new UpdateRefusedException("l'impronta firmata non è quella del file pubblicato");
                signed = true;
            }
        }

        CreatePrivate(job.Dir);
        var file = Path.Combine(job.Dir, asset.Name);
        if (!File.Exists(file) || Sha256Of(file) != asset.Sha256)
        {
            progress?.Invoke("Scarico " + asset.Name + "…");
            using (var resp = await http.GetAsync(asset.Url, HttpCompletionOption.ResponseHeadersRead, stop).ConfigureAwait(false))
            {
                resp.EnsureSuccessStatusCode();
                using var src = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false);
                using var dst = File.Create(file + ".part");
                await src.CopyToAsync(dst, stop).ConfigureAwait(false);
            }
            File.Move(file + ".part", file, true);
            if (Sha256Of(file) != asset.Sha256) { File.Delete(file); throw new UpdateRefusedException("il file scaricato non corrisponde (SHA-256)"); }
        }

        if (job.Kind == InstallKind.Folder)
        {
            progress?.Invoke("Estraggo il pacchetto…");
            return new(Stage(file, job.App, rel.Version), asset.Sha256, signed);
        }
        if (job.Kind == InstallKind.MacApp)
        {
            progress?.Invoke("Estraggo il pacchetto…");
            var ex = Path.Combine(job.Dir, "estratto");
            if (Directory.Exists(ex)) Directory.Delete(ex, true);
            Extract(file, ex);
            var app = Path.Combine(ex, "YA-CONTEST.app");
            if (!File.Exists(Path.Combine(app, "Contents", "MacOS", "YA-CONTEST"))) throw new InvalidDataException("nel pacchetto manca YA-CONTEST.app");
            return new(app, asset.Sha256, signed);
        }
        return new(file, asset.Sha256, signed);
    }

    static void Extract(string archive, string dest)
    {
        Directory.CreateDirectory(dest);
        if (archive.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) { ZipFile.ExtractToDirectory(archive, dest, true); return; }
#if NET7_0_OR_GREATER
        using var fs = File.OpenRead(archive);
        using var gz = new GZipStream(fs, CompressionMode.Decompress);
        System.Formats.Tar.TarFile.ExtractToDirectory(gz, dest, true);
#else
        throw new PlatformNotSupportedException("tar.gz");
#endif
    }

    // ------------------------------------------------------------------ cartella del programma: metti da parte, sostituisci, torna indietro
    //
    // Tutto sta in «_aggiornamento», dentro la cartella del programma e quindi sullo stesso disco: i file si spostano e non si copiano, e la
    // sostituzione dura un attimo. Dove sta un file dice a che punto è: in «nuova» è da mettere, in «vecchia» è messo da parte. Per questo
    // tutti e due i versi si possono riprendere dopo un'interruzione in qualunque punto.
    //   elenco.txt    i file nuovi o cambiati (solo questi si toccano)         aggiunti.txt  quelli che prima non c'erano
    //   versione      la versione nuova                                        pid           processo del copione
    //   stato         in-corso, poi fatto | annullato | interrotto | a-mano | guasto

    public const string WorkName = "_aggiornamento";

    /// <summary>Copione lasciato nella cartella del programma finché la versione nuova non è partita: rimette la vecchia se il programma non si apre.</summary>
    public static string RestoreName(bool windows) => windows ? "RIPRISTINA-YA-CONTEST.cmd" : "ripristina-ya-contest.sh";

    /// <summary>Estrae il pacchetto in «_aggiornamento/nuova». Il programma che gira non si tocca; disco pieno o altri errori si vedono già qui.</summary>
    public static string Stage(string archive, string app, Version version)
    {
        app = Path.TrimEndingDirectorySeparator(app);
        var work = Path.Combine(app, WorkName);
        if (ScriptAlive(work)) throw new IOException("un'altra installazione è in corso");
        if (Broken(app)) throw new IOException("prima va rimessa la versione di prima: chiudi il programma e avvia " + RestoreName(OperatingSystem.IsWindows()) + " nella sua cartella");
        try
        {
            if (Directory.Exists(work)) Directory.Delete(work, true);
            CreatePrivate(work);
            string tmp = Path.Combine(work, "estratto"), neu = Path.Combine(work, "nuova"), old = Path.Combine(work, "vecchia");
            Extract(archive, tmp);
            var root = PackageRoot(tmp);
            var exe = OperatingSystem.IsWindows() ? "YA-CONTEST.exe" : "YA-CONTEST";
            if (!File.Exists(Path.Combine(root, exe))) throw new InvalidDataException("nel pacchetto manca " + exe);
            Directory.Move(root, neu);
            if (Directory.Exists(tmp)) Directory.Delete(tmp, true);
            // i file uguali restano dove sono: cambiano pochi file e la sostituzione dura un attimo
            var files = PackageFiles(neu).Where(f => !SameFile(Path.Combine(neu, f), Path.Combine(app, f))).ToList();
            // i nomi li leggono i copioni: solo caratteri che cmd e sh non interpretano
            if (files.FirstOrDefault(f => f.Any(c => c is < ' ' or > '~' or '%' or '!' or '^' or '"' or ';')) is { } odd) throw new InvalidDataException("nome non ammesso nel pacchetto: " + odd);
            if (OperatingSystem.IsWindows() && files.Any(f => Path.Combine(old, f).Length > 255)) throw new PathTooLongException("il percorso della cartella del programma è troppo lungo");
            foreach (var d in files.Select(f => Path.GetDirectoryName(f) ?? "").Distinct()) Directory.CreateDirectory(Path.Combine(old, d));
#if NET7_0_OR_GREATER
            if (!OperatingSystem.IsWindows())
                foreach (var f in new[] { exe, exe + "-VHF" }.Select(f => Path.Combine(neu, f)).Where(File.Exists)) File.SetUnixFileMode(f, File.GetUnixFileMode(f) | (UnixFileMode)0b001_001_001);
#endif
            File.WriteAllText(Path.Combine(work, "elenco.txt"), string.Concat(files.Select(f => f + "\n")));
            File.WriteAllText(Path.Combine(work, "versione"), version.ToString(3));
            // sul disco adesso: se manca la corrente dopo la sostituzione i file non devono risultare vuoti
            foreach (var f in Directory.GetFiles(work, "*", SearchOption.AllDirectories))
                try { using var fs = new FileStream(f, FileMode.Open, FileAccess.ReadWrite); fs.Flush(true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            return neu;
        }
        catch { try { if (Directory.Exists(work)) Directory.Delete(work, true); } catch { } throw; }
    }

    /// <summary>File di un pacchetto estratto, senza quelli che sono dell'utente.</summary>
    public static IEnumerable<string> PackageFiles(string root) => Directory.GetFiles(root, "*", SearchOption.AllDirectories)
        .Select(f => Path.GetRelativePath(root, f)).Where(f => !IsUserFile(f)).OrderBy(f => f, StringComparer.Ordinal);

    static bool SameFile(string a, string b)
    {
        try { return File.Exists(b) && new FileInfo(a).Length == new FileInfo(b).Length && Sha256Of(a) == Sha256Of(b); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return false; }
    }

    /// <summary>File che un pacchetto non deve mai portare: quelli del profilo portatile dell'utente.</summary>
    static bool IsUserFile(string rel)
    {
        var first = rel.Split('/', '\\')[0];
        return first.Equals("profilo", StringComparison.OrdinalIgnoreCase) || rel.Equals("portable.txt", StringComparison.OrdinalIgnoreCase) || rel.Equals(YaContest.Core.Data.TrialProfile.MarkFile, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Avvia il copione della cartella, che aspetta la chiusura del processo <paramref name="pid"/> (0 = nessuno). back = true rimette la
    /// versione di prima dopo un'interruzione. expected: la versione che si vuole installare; se in «nuova» ce n'è un'altra non parte.
    /// </summary>
    public static Process StartSwap(string app, int pid, bool restart, bool back = false, Version? expected = null)
    {
        app = Path.TrimEndingDirectorySeparator(app);
        bool win = OperatingSystem.IsWindows();
        string work = Path.Combine(app, WorkName), script = Path.Combine(work, win ? "aggiorna.cmd" : "aggiorna.sh");
        if (!back)
        {
            if (expected != null && File.ReadAllText(Path.Combine(work, "versione")).Trim() != expected.ToString(3)) throw new InvalidDataException("nella cartella è preparata un'altra versione");
            File.Delete(Path.Combine(work, "stato"));
            var files = File.ReadAllLines(Path.Combine(work, "elenco.txt"));
            File.WriteAllText(Path.Combine(work, "aggiunti.txt"), string.Concat(files.Where(f => !File.Exists(Path.Combine(app, f))).Select(f => f + "\n")));
            foreach (var d in files.Select(f => Path.GetDirectoryName(f) ?? "").Distinct()) Directory.CreateDirectory(Path.Combine(app, d));
            WriteScript(Path.Combine(app, RestoreName(win)), SwapScript(win, byHand: true));
        }
        WriteScript(script, SwapScript(win, byHand: false));
        var p = StartScript(script, new()
        {
            ["YA_APP"] = app, ["YA_PID"] = pid == 0 ? "" : pid.ToString(), ["YA_RIAPRI"] = restart ? "1" : "0",
            ["YA_MODO"] = back ? "interrotto" : "", ["YA_RIPRISTINO"] = back ? "1" : "",
        });
        File.WriteAllText(Path.Combine(work, "pid"), p.Id.ToString());
        return p;
    }

    /// <summary>
    /// Prima cosa all'avvio del programma. Vero: questo processo deve finire, perché la versione giusta si apre da sola. Succede se
    /// l'installazione si era interrotta a metà (si rimette la versione di prima) o se è in corso adesso (si aspetta la fine).
    /// Usa solo le librerie di .NET: quelle del programma possono mancare.
    /// </summary>
    public static bool AtStart(string app, string[] args)
    {
        try
        {
            app = Path.TrimEndingDirectorySeparator(app);
            var work = Path.Combine(app, WorkName);
            if (!Directory.Exists(work)) return false;
            foreach (var a in args) if (a.StartsWith("--prova", StringComparison.Ordinal)) return false;
            // aperto dal copione, che ha già finito: nei programmi avviati da qui la variabile non deve restare
            bool reopened = Environment.GetEnvironmentVariable("YA_RIAPERTO") == "1";
            Environment.SetEnvironmentVariable("YA_RIAPERTO", null);
            if (reopened && SwapState(app) != "in-corso") return false;
            if (File.Exists(Path.Combine(work, "setup"))) return ResumeSetup(app, work);
            if (!ScriptAlive(work) && SwapState(app) != "in-corso") return false;
            // aspetta uno solo: con più clic d'impazienza si aprirebbero altrettante copie
            using var only = FirstWaiter(work);
            if (only == null) return true;
            // su un PC carico la sostituzione può durare più di un minuto; aprirsi prima vorrebbe dire file di due versioni
            bool waited = false;
            for (int i = 0; i < 1200 && ScriptAlive(work); i++) { waited = true; Thread.Sleep(500); }
            if (SwapState(app) == "in-corso" && !ScriptAlive(work) && Environment.GetEnvironmentVariable("YA_RIPRISTINO") != "1")
            {
                StartSwap(app, Environment.ProcessId, true, back: true).Dispose();
                return true;
            }
            if (!waited || ScriptAlive(work)) return false;
            Thread.Sleep(500);
            if (OtherCopy(app, Environment.ProcessId, RunningCopies()) == "YA-CONTEST") return true;   // l'ha già riaperto il copione (non OtherCopy(): il file di questo processo è stato spostato)
            var psi = new ProcessStartInfo(Path.Combine(app, OperatingSystem.IsWindows() ? "YA-CONTEST.exe" : "YA-CONTEST")) { UseShellExecute = false };
            foreach (var a in args) psi.ArgumentList.Add(a);
            Process.Start(psi)?.Dispose();
            return true;
        }
        catch { return false; }   // nel dubbio il programma si apre
    }

    /// <summary>
    /// Il setup di Windows sta lavorando, o si è fermato a metà (il segno «setup» lo lascia lui, installer/YA-CONTEST.iss). Questo processo finisce
    /// subito, perché tiene occupati i file da sostituire: aspetta, rimette la versione di prima se serve e riapre il programma un copione.
    /// </summary>
    static bool ResumeSetup(string app, string work)
    {
        bool alive = ScriptAlive(work);
        if (!alive && (SwapState(app) != "in-corso" || Environment.GetEnvironmentVariable("YA_RIPRISTINO") == "1")) return false;
        CreatePrivate(DownloadRoot());
        StartResume(app, alive ? File.ReadAllText(Path.Combine(work, "pid")).Trim() : "", DownloadRoot()).Dispose();
        return true;
    }

    /// <summary>Avvia ResumeScript da <paramref name="dir"/>, dove scrive anche l'esito. setup: il processo da aspettare, vuoto se non c'è.</summary>
    public static Process StartResume(string app, string setup, string dir)
    {
        var script = Path.Combine(dir, "riprendi.cmd");
        try { WriteScript(script, ResumeScript); } catch (IOException) { }   // lo sta già usando un altro avvio
        return StartScript(script, new() { ["YA_APP"] = app, ["YA_PID"] = setup, ["YA_ESITO"] = Path.Combine(dir, "esito"), ["YA_ATTESA"] = Path.Combine(dir, "attesa") });
    }

    /// <summary>Il primo che aspetta tiene aperto il file «attesa»; null se c'è già qualcuno.</summary>
    public static FileStream? FirstWaiter(string work)
    {
        try { return new FileStream(Path.Combine(work, "attesa"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
        catch (IOException) { return null; }
    }

    /// <summary>A che punto è la sostituzione (file «stato»); vuoto se non è cominciata.</summary>
    public static string SwapState(string app)
    {
        try { return File.ReadAllText(Path.Combine(app, WorkName, "stato")).Trim(); } catch { return ""; }
    }

    /// <summary>File di due versioni mischiate, e nessuno che li stia sistemando: in «vecchia» c'è la sola copia intera della versione di prima.</summary>
    public static bool Broken(string app) => SwapState(app) is not ("" or "fatto" or "interrotto" or "annullato" or "a-mano") && !ScriptAlive(Path.Combine(app, WorkName));

    /// <summary>
    /// Il copione, o il setup, sta lavorando? Dopo un riavvio del PC lo stesso numero può essere di un altro programma: chi ha scritto il
    /// file era già partito, gli altri partono dopo.
    /// </summary>
    static bool ScriptAlive(string work)
    {
        var f = Path.Combine(work, "pid");
        try
        {
            if (!File.Exists(f) || !int.TryParse(File.ReadAllText(f), out var pid)) return false;
            using var p = Process.GetProcessById(pid);
            return !p.HasExited && (p.StartTime - File.GetLastWriteTime(f)).TotalSeconds < 60;
        }
        // c'è ma non si lascia leggere (setup avviato da un amministratore): vale se il file è di dopo l'accensione del PC
        catch (System.ComponentModel.Win32Exception) { return File.GetLastWriteTimeUtc(f) > DateTime.UtcNow - TimeSpan.FromMilliseconds(Environment.TickCount64); }
        catch { return false; }
    }

    /// <summary>
    /// Il programma si è aperto bene: toglie la versione messa da parte e il copione di ripristino. Restituisce l'esito se l'installazione non
    /// era riuscita, altrimenti null. Con file di due versioni mischiate (SwapBroken) non cancella niente, perché la copia vecchia serve ancora.
    /// </summary>
    public static PackageOutcome? FinishSwap(string app)
    {
        app = Path.TrimEndingDirectorySeparator(app);
        var work = Path.Combine(app, WorkName);
        if (!Directory.Exists(work) || ScriptAlive(work)) return null;
        int code = SwapState(app) switch
        {
            "" or "fatto" => 0,
            "interrotto" => PackageOutcome.SwapInterrupted,
            "annullato" => PackageOutcome.SwapFailed,
            "a-mano" => PackageOutcome.RestoredByHand,
            _ => PackageOutcome.SwapBroken,
        };
        Version? v = null;
        try { Version.TryParse(File.ReadAllText(Path.Combine(work, "versione")).Trim(), out v); } catch (IOException) { }
        if (code != PackageOutcome.SwapBroken)
        {
            try { Directory.Delete(work, true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            try { File.Delete(Path.Combine(app, RestoreName(OperatingSystem.IsWindows()))); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
        return code == 0 ? null : new PackageOutcome(v ?? new Version(0, 0, 0), code, false);
    }

    // ------------------------------------------------------------------ copioni

    static void WriteScript(string path, string text)
    {
        File.WriteAllText(path, text, new UTF8Encoding(false));
#if NET7_0_OR_GREATER
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(path, (UnixFileMode)0b111_101_101);
#endif
    }

    /// <summary>Avvia un copione con le variabili indicate; quelle vuote si tolgono. Anche il percorso del copione passa da una variabile.</summary>
    static Process StartScript(string script, Dictionary<string, string> vars)
    {
        ProcessStartInfo psi;
        if (OperatingSystem.IsWindows())
            // /s: cmd toglie le virgolette esterne; «%YA_COPIONE%» si espande una volta sola, quindi & e % nel percorso non fanno danni
            psi = new(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /e:on /v:off /s /c \"\"%YA_COPIONE%\"\"") { CreateNoWindow = true, WorkingDirectory = Path.GetTempPath() };
        else
        {
            psi = new("/bin/sh");
            psi.ArgumentList.Add(script);
        }
        psi.UseShellExecute = false;
        vars["YA_COPIONE"] = script;
        foreach (var (k, v) in vars) if (v.Length > 0) psi.Environment[k] = v; else psi.Environment.Remove(k);
        return Process.Start(psi)!;
    }

    // aspetta la fine del processo YA_PID; programmi di sistema col percorso intero (nel PATH può esserci un altro «find»)
    const string WaitWindows = """
        set "S=%SystemRoot%\System32"
        :attendi
        if not defined YA_PID goto chiuso
        "%S%\tasklist.exe" /NH /FI "PID eq %YA_PID%" 2>nul | "%S%\find.exe" " %YA_PID% " >nul || goto chiuso
        "%S%\ping.exe" -n 2 127.0.0.1 >nul
        goto attendi
        :chiuso

        """;

    /// <summary>
    /// Copione che mette la versione nuova al posto della vecchia (i file dell'utente restano) e, se non ci riesce, rimette la vecchia.
    /// byHand: lo stesso, da avviare a mano, che fa solo il ritorno. Su Windows lo lascia anche il setup (installer/ripristina.cmd, uguale a
    /// questo): se il programma è installato per tutti chiede a Windows il permesso di amministratore.
    /// </summary>
    public static string SwapScript(bool windows, bool byHand)
    {
        if (!windows) return SwapUnix.Replace("@TESTA@", byHand
            ? "echo 'Rimetto la versione precedente di YA-CONTEST...'\nYA_APP=\"$(cd \"$(dirname \"$0\")\" && pwd -P)\"\nYA_MODO=a-mano; YA_PID=; YA_RIAPRI=1\n" : "").Replace("\r", "");
        return ("@echo off\nsetlocal EnableExtensions DisableDelayedExpansion\n" + (byHand
            ? "echo Rimetto la versione precedente di YA-CONTEST...\nset \"YA_APP=%~dp0.\"\n"
              + "if not defined YA_DASOLO set \"YA_MODO=a-mano\" & set \"YA_PID=\" & set \"YA_RIAPRI=1\"\nif \"%~1\"==\"eseguo\" set \"YA_RIAPRI=0\"\n" : "")
            + WaitWindows + (byHand ? ElevateWindows : "") + SwapWindows).Replace("\r", "").Replace("\n", "\r\n");
    }

    // il blocco fra parentesi cmd lo legge tutto prima di cominciare: la copia con i permessi cancella anche questo file
    const string ElevateWindows = """
        if "%~1"=="eseguo" goto lavora
        2>nul >"%~dp0_aggiornamento\prova" echo prova
        if exist "%~dp0_aggiornamento\prova" goto scrivibile
        if not exist "%~dp0_aggiornamento\elenco.txt" goto lavora
        rem installato per tutti: il permesso di amministratore lo chiede Windows
        set "YA_IO=%~f0"
        set "YA_RIAPERTO=1"
        set "YA_RIPRISTINO=1"
        (
          "%S%\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -NonInteractive -Command "$q=[char]34; Start-Process -FilePath $env:ComSpec -ArgumentList ('/d /s /c '+$q+$q+$env:YA_IO+$q+' eseguo'+$q) -Verb RunAs -WindowStyle Hidden -Wait"
          if "%YA_RIAPRI%"=="1" start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
          exit /b 0
        )
        :scrivibile
        del /f /q "%~dp0_aggiornamento\prova"
        :lavora

        """;

    const string SwapWindows = """
        rem pushd: anche una cartella di rete
        pushd "%YA_APP%" || exit /b 1
        set "L=_aggiornamento"
        if not exist "%L%\elenco.txt" goto apri
        set "N=0"
        if defined YA_MODO goto torna
        rem se manca un file nuovo (antivirus) non si tocca niente
        set "E="
        for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if not exist "%L%\nuova\%%F" set "E=1"
        if defined E goto intatto
        >"%L%\stato" echo in-corso
        if not exist "%L%\stato" goto apri
        :avanti
        set "E="
        for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if exist "%L%\nuova\%%F" (
          if exist "%%F" if not exist "%L%\vecchia\%%F" move /y "%%F" "%L%\vecchia\%%F" >nul 2>&1
          if not exist "%%F" move /y "%L%\nuova\%%F" "%%F" >nul 2>&1
          if exist "%L%\nuova\%%F" set "E=1"
        )
        if not defined E goto controlla
        rem file occupato (antivirus, modulo VHF che si chiude): altri tentativi
        set /a N+=1
        if %N% GEQ 10 goto torna
        "%S%\ping.exe" -n 3 127.0.0.1 >nul
        goto avanti
        :controlla
        for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if not exist "%%F" set "E=1"
        if defined E goto torna
        >"%L%\stato" echo fatto
        goto apri
        :torna
        if not defined YA_MODO set "YA_MODO=annullato"
        set "N=0"
        :indietro
        set "E="
        for /f "usebackq delims=" %%F in ("%L%\elenco.txt") do if exist "%L%\vecchia\%%F" (
          if exist "%%F" if not exist "%L%\nuova\%%F" move /y "%%F" "%L%\nuova\%%F" >nul 2>&1
          move /y "%L%\vecchia\%%F" "%%F" >nul 2>&1
          if exist "%L%\vecchia\%%F" set "E=1"
        )
        for /f "usebackq delims=" %%F in ("%L%\aggiunti.txt") do if exist "%%F" del /f /q "%%F" >nul 2>&1
        if not defined E goto tornato
        set /a N+=1
        if %N% GEQ 10 goto guasto
        "%S%\ping.exe" -n 3 127.0.0.1 >nul
        goto indietro
        :guasto
        >"%L%\stato" echo guasto
        goto apri
        :intatto
        set "YA_MODO=annullato"
        :tornato
        >"%L%\stato" echo %YA_MODO%
        rem messa da parte dal setup: il programma potrebbe non avere il permesso di cancellare
        if not exist "%L%\setup" goto apri
        set "YA_VIA=1"
        rd /s /q "%L%"
        rem i file provvisori di Inno Setup
        del /f /s /q "is-*.tmp" >nul 2>&1
        :apri
        popd
        set "YA_RIAPERTO=1"
        if "%YA_RIAPRI%"=="1" start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
        if defined YA_VIA (goto) 2>nul & del /f /q "%~f0"
        exit /b 0

        """;

    /// <summary>
    /// Dopo un setup in corso o interrotto: aspetta che finisca, rimette la versione di prima se è rimasto a metà e riapre il programma. Lavora
    /// una copia sola: le altre trovano occupato il file YA_ATTESA.
    /// </summary>
    public static readonly string ResumeScript = ("@echo off\nsetlocal EnableExtensions DisableDelayedExpansion\n2>nul (9>\"%YA_ATTESA%\" call :lavora)\nexit /b 0\n:lavora\n" + WaitWindows + """
        "%S%\ping.exe" -n 2 127.0.0.1 >nul
        set "L=%YA_APP%\_aggiornamento"
        set "YA_RIPRISTINO=1"
        "%S%\find.exe" "in-corso" "%L%\stato" >nul 2>&1 || goto apri
        set "V="
        set /p V=<"%L%\versione"
        set "YA_DASOLO=1"
        set "YA_MODO=interrotto"
        set "YA_RIAPRI=0"
        set "YA_PID="
        call "%%YA_APP%%\RIPRISTINA-YA-CONTEST.cmd"
        if not exist "%L%\elenco.txt" if defined V >"%YA_ESITO%" echo %V% 21
        :apri
        set "YA_RIAPERTO=1"
        if not defined YA_NONAPRIRE start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
        exit /b 0

        """).Replace("\r", "").Replace("\n", "\r\n");

    const string SwapUnix = """
        #!/bin/sh
        # tutto in una funzione: la shell lo legge intero prima di cominciare
        main() {
        @TESTA@trap '' HUP
        while [ -n "$YA_PID" ] && kill -0 "$YA_PID" 2>/dev/null; do sleep 1; done
        L=_aggiornamento
        cd "$YA_APP" || exit 1
        sync
        if [ -f $L/elenco.txt ]; then
          if [ -n "$YA_MODO" ]; then torna
          elif ! intera; then echo annullato > $L/stato
          elif echo in-corso > $L/stato; then
            if avanti && presenti; then echo fatto > $L/stato; else YA_MODO=annullato; torna; fi
          fi
        fi
        YA_RIAPERTO=1; export YA_RIAPERTO
        [ "$YA_RIAPRI" != 1 ] || nohup "$YA_APP/YA-CONTEST" >/dev/null 2>&1 </dev/null &
        exit 0
        }
        # se manca un file nuovo non si tocca niente
        intera() { while IFS= read -r f; do [ -f "$L/nuova/$f" ] || return 1; done < $L/elenco.txt; }
        presenti() { while IFS= read -r f; do [ -f "$f" ] || return 1; done < $L/elenco.txt; }
        # si spostano i file, non si riscrivono: su macOS un programma firmato riscritto sul posto non parte più
        avanti() {
          n=0
          while :; do
            e=0
            while IFS= read -r f; do
              [ -e "$L/nuova/$f" ] || continue
              if [ -e "$f" ] && [ ! -e "$L/vecchia/$f" ]; then mv -f "$f" "$L/vecchia/$f" 2>/dev/null; fi
              [ -e "$f" ] || mv -f "$L/nuova/$f" "$f" 2>/dev/null
              [ ! -e "$L/nuova/$f" ] || e=1
            done < $L/elenco.txt
            [ $e = 1 ] || return 0
            n=$((n + 1)); [ $n -lt 5 ] || return 1
            sleep 2
          done
        }
        torna() {
          n=0
          while :; do
            e=0
            while IFS= read -r f; do
              [ -e "$L/vecchia/$f" ] || continue
              if [ -e "$f" ] && [ ! -e "$L/nuova/$f" ]; then mv -f "$f" "$L/nuova/$f" 2>/dev/null; fi
              mv -f "$L/vecchia/$f" "$f" 2>/dev/null || e=1
            done < $L/elenco.txt
            while IFS= read -r f; do rm -f "$f"; done < $L/aggiunti.txt
            [ $e = 1 ] || { echo "$YA_MODO" > $L/stato; return; }
            n=$((n + 1)); [ $n -lt 5 ] || { echo guasto > $L/stato; return; }
            sleep 2
          done
        }
        main

        """;

    /// <summary>La prima versione che, aperta, toglie la copia di prima: da una più vecchia la conferma non arriverebbe mai.</summary>
    public static readonly Version FirstConfirms = new(0, 9, 12);

    /// <summary>La versione nuova dell'AppImage o dell'app di macOS è partita: quella di prima, tenuta accanto, si può togliere.</summary>
    public static void ConfirmReplace(string? target)
    {
        if (target == null) return;
        string old = target + ".vecchio", gone = target + ".via";
        try
        {
            // prima il nome, in un colpo solo: una copia cancellata a metà il copione non la deve poter rimettere
            if (Directory.Exists(gone)) Directory.Delete(gone, true);
            if (Directory.Exists(old)) { Directory.Move(old, gone); Directory.Delete(gone, true); }
            else File.Delete(old);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>
    /// Avvia, dopo la chiusura del processo, il setup scaricato in silenzio. Se il setup non arriva in fondo scrive «versione 1000+codice» in
    /// <paramref name="outcome"/> e, con restart, riapre la versione che c'è.
    /// </summary>
    public static Process StartSetup(string setup, string app, int pid, bool restart, string outcome, Version version)
    {
        var script = Path.Combine(Path.GetDirectoryName(setup)!, "installa.cmd");
        WriteScript(script, SetupScript);
        return StartScript(script, new()
        {
            ["YA_SETUP"] = setup, ["YA_APP"] = Path.TrimEndingDirectorySeparator(app), ["YA_PID"] = pid == 0 ? "" : pid.ToString(),
            ["YA_RIAPRI"] = restart ? "1" : "0", ["YA_ESITO"] = outcome, ["YA_VERSIONE"] = version.ToString(3),
        });
    }

    /// <summary>Il setup chiede da solo i permessi di amministratore se l'installazione era per tutti.</summary>
    public static readonly string SetupScript = ("@echo off\nsetlocal EnableExtensions DisableDelayedExpansion\n" + WaitWindows + """
        start "" /wait "%YA_SETUP%" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /CLOSEAPPLICATIONS /RIAVVIA=%YA_RIAPRI%
        set "R=%ERRORLEVEL%"
        if "%R%"=="0" exit /b 0
        set /a C=1000+%R%
        >"%YA_ESITO%" echo %YA_VERSIONE% %C%
        if "%YA_RIAPRI%"=="1" if exist "%YA_APP%\YA-CONTEST.exe" start "" /D "%YA_APP%" "%YA_APP%\YA-CONTEST.exe"
        exit /b %R%

        """).Replace("\r", "").Replace("\n", "\r\n");

    /// <summary>Sostituisce, dopo la chiusura del processo, un'AppImage o YA-CONTEST.app. Se non riesce resta quella di prima, e lo scrive in outcome.</summary>
    public static Process StartReplace(string fresh, string target, int pid, bool restart, bool macApp, string outcome, Version version)
    {
        var script = Path.Combine(Path.GetDirectoryName(outcome)!, "ya-contest-aggiorna.sh");
        WriteScript(script, ReplaceScript);
        return StartScript(script, new()
        {
            ["YA_NUOVO"] = fresh, ["YA_APP"] = target, ["YA_PID"] = pid == 0 ? "" : pid.ToString(), ["YA_RIAPRI"] = restart ? "1" : "0",
            ["YA_CONFERMA"] = version >= FirstConfirms ? "1" : "0", ["YA_MAC"] = macApp ? "1" : "0", ["YA_ESITO"] = outcome, ["YA_VERSIONE"] = version.ToString(3),
        });
    }

    /// <summary>
    /// macOS (YA-CONTEST.app) e AppImage: prima la copia accanto al programma (stesso disco), poi il cambio di nome. L'AppImage si sostituisce
    /// in un colpo solo; per l'app, che è una cartella, i cambi di nome sono due. La versione di prima resta accanto, col nome che finisce per
    /// «.vecchio», finché la nuova non è partita (ConfirmReplace). Se la nuova, riaperta da qui, si chiude senza averlo fatto, torna la vecchia.
    /// </summary>
    public static readonly string ReplaceScript = """
        #!/bin/sh
        main() {
        trap '' HUP
        while [ -n "$YA_PID" ] && kill -0 "$YA_PID" 2>/dev/null; do sleep 1; done
        n="$YA_APP.nuovo"; v="$YA_APP.vecchio"
        if sostituisci; then rm -rf "$YA_NUOVO"; [ "$YA_CONFERMA" != 0 ] || rm -rf "$v"
        else rm -rf "$n"; echo "$YA_VERSIONE 20" > "$YA_ESITO"; e=20; fi
        if [ "$YA_RIAPRI" = 1 ]; then
          apri
          if [ -z "${e:-}" ] && ! partita && torna; then echo "$YA_VERSIONE 24" > "$YA_ESITO"; e=24; apri; fi
        fi
        exit ${e:-0}
        }
        apri() { p=; if [ "$YA_MAC" = 1 ]; then open "$YA_APP"; else nohup "$YA_APP" >/dev/null 2>&1 </dev/null & p=$!; fi; }
        # aperta: su macOS l'avvia il sistema, e il processo si cerca dal percorso
        viva() { if [ -n "$p" ]; then kill -0 "$p" 2>/dev/null; else ps -axo comm= | grep -qF "$YA_APP/Contents/"; fi; }
        # vero quando la versione nuova ha tolto la vecchia; falso se si chiude, o su macOS non si apre in un minuto, e la vecchia è ancora lì
        partita() {
          i=0; [ -z "$p" ] || i=60
          while [ -e "$v" ]; do
            if viva; then i=60; elif [ $i -ge 60 ]; then [ ! -e "$v" ]; return; fi
            i=$((i + 1)); sleep 1
          done
        }
        torna() { rm -rf "$n"; mv "$YA_APP" "$n" && mv "$v" "$YA_APP" && rm -rf "$n"; }
        sostituisci() {
          rm -rf "$n" "$v"
          cp -R "$YA_NUOVO" "$n" || return 1
          if [ "$YA_MAC" != 1 ]; then
            chmod +x "$n" && sync || return 1
            ln "$YA_APP" "$v" 2>/dev/null || cp -p "$YA_APP" "$v" || { rm -f "$v"; return 1; }
            mv -f "$n" "$YA_APP" || { rm -f "$v"; return 1; }
            return 0
          fi
          sync
          mv "$YA_APP" "$v" || return 1
          mv "$n" "$YA_APP" || { mv "$v" "$YA_APP"; return 1; }
        }
        main

        """.Replace("\r", "");
}
