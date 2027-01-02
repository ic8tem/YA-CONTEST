// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using YaContest.Core.Net;
using YaContest.Core.Update;

namespace YaContest.App;

/// <summary>
/// «YA-CONTEST --prova-aggiornamento &lt;cartella&gt; [--indietro]»: aggiorna davvero il programma installato in quella cartella, con lo stesso
/// codice dell'aggiornamento automatico (scaricamento, firma, impronta, sostituzione), e controlla il risultato. Senza finestre e senza leggere
/// né scrivere impostazioni, log e cartella degli aggiornamenti dell'utente. Si avvia da un'altra copia del programma.
/// YA_UPDATE_API: elenco delle release da usare. YA_UPDATE_KEY: file PEM con una chiave pubblica di prova (solo qui). --indietro: torna alla
/// versione precedente. La cartella può essere anche un file .AppImage o un'app di macOS.
/// </summary>
public static class UpdateTrial
{
    // codici di uscita: descritti in docs/AGGIORNAMENTI.md, li usa la compilazione su GitHub
    public const int Done = 0, Failed = 1, Usage = 2, NothingNew = 3, NoFile = 4, Network = 5, Refused = 6, RolledBack = 7, Broken = 8, TimedOut = 9;

    public static int Run(string[] args, TextWriter o)
    {
        int i = Array.IndexOf(args, "--prova-aggiornamento");
        var target = i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
        int code;
        try { code = RunAsync(target, args.Contains("--indietro"), o).GetAwaiter().GetResult(); }
        catch (UpdateRefusedException ex) { o.WriteLine("  NO  " + ex.Message); code = Refused; }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException) { o.WriteLine("  NO  rete: " + ex.Message); code = Network; }
        catch (Exception ex) { o.WriteLine($"  NO  {ex.GetType().Name}: {ex.Message}"); code = Failed; }
        o.WriteLine(code == Done ? "ESITO: aggiornamento riuscito" : $"ESITO: aggiornamento non riuscito (codice {code})");
        o.Flush();
        return code;
    }

    static async Task<int> RunAsync(string target, bool back, TextWriter o)
    {
        if (target.Length == 0 || !(File.Exists(target) || Directory.Exists(target))) { o.WriteLine("Uso: YA-CONTEST --prova-aggiornamento <cartella del programma da aggiornare> [--indietro]"); return Usage; }
        target = Path.TrimEndingDirectorySeparator(Path.GetFullPath(target));
        var cmp = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if ((Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory) + Path.DirectorySeparatorChar).StartsWith(target + Path.DirectorySeparatorChar, cmp))
        { o.WriteLine("La prova si avvia da un'altra copia del programma, non da quella da aggiornare"); return Usage; }

        // il tipo di installazione è quello della cartella, non quello di questa copia
        bool image = File.Exists(target), mac = !image && target.EndsWith(".app", StringComparison.OrdinalIgnoreCase);
        var app = mac ? Path.Combine(target, "Contents", "Resources", "app") : target;
        var kind = image ? InstallKind.AppImage : mac ? InstallKind.MacApp : Updater.Detect(target);
        var mine = image ? UpdateSignature.VersionIn(Path.GetFileName(target)) : Installed(app);
        o.WriteLine($"  sì  Installata: {mine?.ToString(3) ?? "versione sconosciuta"}, {kind}");
        if (kind == InstallKind.None) { o.WriteLine("  NO  la cartella non è scrivibile"); return Failed; }

        string? key = Updater.BuiltInKey(), from = "del programma";
        if (Environment.GetEnvironmentVariable("YA_UPDATE_KEY") is { Length: > 0 } pem) { key = File.ReadAllText(pem); from = "di prova"; }
        o.WriteLine("  sì  Firma: " + (key == null ? "non si controlla (manca la chiave pubblica)" : "obbligatoria, chiave " + from));

        using var http = Https.Client(TimeSpan.FromMinutes(20));
        http.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST-prova");
        var json = await http.GetStringAsync(Updater.ReleasesApi).ConfigureAwait(false);
        var have = mine ?? new Version(0, 0, 0);
        var rel = back ? Updater.PickPrevious(json, have, null, true) : Updater.PickLatest(json);
        if (rel == null || !back && rel.Version <= have) { o.WriteLine("  NO  nessuna versione " + (back ? "precedente" : "più nuova") + $" (release: {rel?.Tag ?? "nessuna"})"); return NothingNew; }
        var suffix = Updater.AssetSuffix(kind, app);
        if (rel.Asset(suffix) is not { } asset) { o.WriteLine($"  NO  nella release {rel.Tag} non c'è il file «…{suffix}»"); return NoFile; }

        var dir = Path.Combine(Path.GetTempPath(), "ya-contest-prova-" + Environment.ProcessId);
        try
        {
            var got = await Updater.FetchAsync(new(rel, kind, suffix, dir, app, key, back), http, s => o.WriteLine("  …   " + s)).ConfigureAwait(false);
            o.WriteLine($"  sì  {asset.Name}: impronta giusta, {(got.Signed ? "firma valida" : "senza firma")}");
            return Install(rel.Version, kind, got, target, app, dir, o);
        }
        finally { try { if (Directory.Exists(dir)) Directory.Delete(dir, true); } catch { } }
    }

    static int Install(Version version, InstallKind kind, Updater.Fetched got, string target, string app, string dir, TextWriter o)
    {
        var outcome = Path.Combine(dir, "esito");
        // impronte dei file nuovi, prese prima: dopo la sostituzione nella cartella devono esserci proprio quelli
        var want = kind == InstallKind.Folder
            ? Updater.PackageFiles(got.Path).ToDictionary(f => f, f => Updater.Sha256Of(Path.Combine(got.Path, f)))
            : new();
        Process p;
        if (Updater.IsPackage(kind))
        {
            if (Updater.LinuxManager(kind, app) is not { } manager) { o.WriteLine("  NO  gestore dei pacchetti sconosciuto"); return Failed; }
            Directory.CreateDirectory(Path.Combine(dir, version.ToString(3)));
            File.Copy(got.Path, Path.Combine(dir, version.ToString(3), Path.GetFileName(got.Path)), true);
            var psi = new ProcessStartInfo("/bin/sh") { UseShellExecute = false };
            foreach (var a in Updater.PackageInstallArgs(Path.Combine(app, "aggiorna-pacchetto"), int.MaxValue, false, dir, version, manager, Path.GetFileName(got.Path), got.Sha256)) psi.ArgumentList.Add(a);
            p = Process.Start(psi)!;
        }
        else p = kind switch
        {
            InstallKind.WindowsSetup => Updater.StartSetup(got.Path, app, 0, false, outcome, version),
            InstallKind.Folder => Updater.StartSwap(app, 0, false),
            _ => Updater.StartReplace(got.Path, target, 0, false, kind == InstallKind.MacApp, outcome, version),
        };
        var t = Stopwatch.StartNew();
        using (p)
            if (!p.WaitForExit(15 * 60 * 1000)) { o.WriteLine("  NO  l'installazione non è finita in 15 minuti"); return TimedOut; }

        if (kind == InstallKind.Folder)
        {
            t.Stop();
            var state = Updater.SwapState(app);
            var wrong = want.Where(w => !File.Exists(Path.Combine(app, w.Key)) || Updater.Sha256Of(Path.Combine(app, w.Key)) != w.Value).Select(w => w.Key).ToList();
            if (Updater.FinishSwap(app) is { } bad) { o.WriteLine("  NO  " + bad.Reason); return bad.Code == PackageOutcome.SwapBroken ? Broken : RolledBack; }
            if (state != "fatto") { o.WriteLine("  NO  il copione non è partito"); return Failed; }
            if (wrong.Count > 0) { o.WriteLine($"  NO  {wrong.Count} file diversi dal pacchetto, il primo è {wrong[0]}"); return Broken; }
            o.WriteLine($"  sì  {want.Count} file come nel pacchetto; sostituzione in {t.Elapsed.TotalSeconds:0.0} s");
            return Done;
        }
        try
        {
            if (PackageOutcome.Parse(File.ReadAllText(outcome)) is { Code: not 0 } bad) { o.WriteLine("  NO  " + bad.Reason); return RolledBack; }
        }
        catch (IOException) { }
        if (kind == InstallKind.AppImage)
        {
            if (Updater.Sha256Of(target) != got.Sha256) { o.WriteLine("  NO  il file non è stato sostituito"); return RolledBack; }
        }
        else if (Installed(app)?.ToString(3) != version.ToString(3)) { o.WriteLine($"  NO  nella cartella c'è la versione {Installed(app)?.ToString(3) ?? "sconosciuta"}"); return RolledBack; }
        if (kind is InstallKind.AppImage or InstallKind.MacApp) Updater.ConfirmReplace(target);
        o.WriteLine($"  sì  Installata: {version.ToString(3)}");
        return Done;
    }

    /// <summary>Versione del programma in una cartella, con tre numeri come quelle delle release (1.0.0.0 risulterebbe più nuova di 1.0.0).</summary>
    static Version? Installed(string app)
    {
        var f = Path.Combine(app, "YA-CONTEST.dll");
        return File.Exists(f) && Version.TryParse(FileVersionInfo.GetVersionInfo(f).FileVersion, out var v) ? new Version(v.Major, v.Minor, v.Build) : null;
    }
}
