// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using YaContest.App;
using YaContest.Core.Update;
using Xunit;

namespace YaContest.Tests;

/// <summary>
/// Installazione vera degli aggiornamenti in cartelle temporanee, coi copioni di questo sistema, e firma. Le chiavi si creano al volo.
/// </summary>
public sealed class UpdateInstallTests : IDisposable
{
    static bool Win => OperatingSystem.IsWindows();
    static string Exe => Win ? "YA-CONTEST.exe" : "YA-CONTEST";
    readonly string _d = Directory.CreateTempSubdirectory("ya-inst-").FullName;
    public void Dispose()
    {
        foreach (var v in new[] { "YA_UPDATE_API", "YA_UPDATE_KEY", "YA_NONAPRIRE" }) Environment.SetEnvironmentVariable(v, null);
        try { Directory.Delete(_d, true); } catch { }
    }

    // ------------------------------------------------------------------ cartelle e pacchetti finti
    static readonly (string F, string? Old, string? New)[] Files =
    {
        (Exe, "exe vecchio", "exe nuovo"), ("YaContest.Core.dll", "core vecchio", "core nuovo"), ("YA-CONTEST.dll", null, null),
        ("data/cty.dat", "cty vecchio", "cty nuovo"), ("data/contests/nuovo contest.json", null, "{}"), ("data/solo vecchio.txt", "resta", null),
    };
    static readonly (string F, string T)[] Mine = { ("portable.txt", ""), ("profilo/impostazioni.json", "{\"a\":1}"), ("profilo/log/gara.yalog", "QSO"), ("aggiunto da me.txt", "mio"), ("data/mio.csv", "x") };

    static void Put(string root, string f, string t) { var p = Path.Combine(root, f); Directory.CreateDirectory(Path.GetDirectoryName(p)!); File.WriteAllText(p, t); }

    string App(string name)
    {
        var app = Path.Combine(_d, name);
        foreach (var (f, old, _) in Files) if (old != null) Put(app, f, old);
        foreach (var (f, t) in Mine) Put(app, f, t);
        File.Copy(typeof(UpdateSignature).Assembly.Location, Path.Combine(app, "YA-CONTEST.dll"));   // la versione si legge da qui
        return app;
    }

    static string Name(string ver) => "YA-CONTEST-" + ver + Updater.FileSuffix(InstallKind.Folder, Updater.PackageName());

    string Package(string ver, string where)
    {
        var root = Path.Combine(_d, "p" + ver, "YA-CONTEST-" + ver);
        foreach (var (f, _, neu) in Files) if (neu != null) Put(root, f, neu);
        // un pacchetto sbagliato non deve poter toccare il profilo
        Put(root, "profilo/impostazioni.json", "del pacchetto"); Put(root, "portable.txt", "del pacchetto");
        File.WriteAllText(Path.Combine(root, "YA-CONTEST.dll"), "programma " + ver);
        Directory.CreateDirectory(where);
        var file = Path.Combine(where, Name(ver));
        if (Win) ZipFile.CreateFromDirectory(Path.GetDirectoryName(root)!, file);
        else
        {
            using var gz = new GZipStream(File.Create(file), CompressionLevel.Fastest);
            System.Formats.Tar.TarFile.CreateFromDirectory(Path.GetDirectoryName(root)!, gz, false);
        }
        return file;
    }

    /// <summary>Tutti i file della cartella, tranne quelli di servizio dell'aggiornamento.</summary>
    static SortedDictionary<string, string> Photo(string app) => new(Directory.GetFiles(app, "*", SearchOption.AllDirectories)
        .Select(f => Path.GetRelativePath(app, f).Replace('\\', '/')).Where(f => !f.StartsWith(Updater.WorkName) && f != Updater.RestoreName(Win))
        .ToDictionary(f => f, f => Updater.Sha256Of(Path.Combine(app, f))), StringComparer.Ordinal);

    static void NewThere(string app)
    {
        foreach (var (f, old, neu) in Files) if ((neu ?? old) is { } t) Assert.Equal(t, File.ReadAllText(Path.Combine(app, f)));
        foreach (var (f, t) in Mine) Assert.Equal(t, File.ReadAllText(Path.Combine(app, f)));
    }

    static void Wait(Process p) { using (p) Assert.True(p.WaitForExit(90000)); }

    // ------------------------------------------------------------------ cartella
    public static IEnumerable<object[]> Nomi() => new[] { "YA-CONTEST", "Nicolò (prova)", "Łukasz & C. 100%TEMP% ^a! l'altra", "日本 cartella" }.Select(n => new object[] { n });

    [Theory, MemberData(nameof(Nomi))]
    public void Sostituisce_la_cartella_con_qualunque_percorso(string nome)
    {
        var app = App(nome);
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        Assert.Throws<InvalidDataException>(() => Updater.StartSwap(app, 0, false, expected: new Version(1, 0, 1)));   // preparata un'altra versione
        Wait(Updater.StartSwap(app, 0, false, expected: new Version(1, 0, 0)));
        Assert.Equal("fatto", Updater.SwapState(app));
        NewThere(app);
        // la vecchia resta da parte finché il programma non è partito
        Assert.Equal("exe vecchio", File.ReadAllText(Path.Combine(app, Updater.WorkName, "vecchia", Exe)));
        Assert.True(File.Exists(Path.Combine(app, Updater.RestoreName(Win))));
        Assert.Null(Updater.FinishSwap(app));
        Assert.False(Directory.Exists(Path.Combine(app, Updater.WorkName)));
        Assert.False(File.Exists(Path.Combine(app, Updater.RestoreName(Win))));
        NewThere(app);
    }

    [Fact]
    public void Aspetta_la_chiusura_del_programma()
    {
        var app = App("YA"); var prima = Photo(app);
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        using var aperto = Process.Start(new ProcessStartInfo(Win ? "ping" : "sleep", Win ? "-n 60 127.0.0.1" : "60") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = Win })!;
        using var p = Updater.StartSwap(app, aperto.Id, false);
        Assert.False(p.WaitForExit(2500));
        Assert.Equal(prima, Photo(app));
        aperto.Kill();
        Assert.True(p.WaitForExit(30000));
        NewThere(app);
    }

    [Fact]
    public void Interrotta_in_qualunque_punto_torna_la_vecchia()
    {
        var pacchetto = Package("1.0.0", _d);
        for (int passi = 0; passi <= 11; passi++)
        {
            var app = App("i" + passi); var prima = Photo(app);
            Updater.Stage(pacchetto, app, new Version(1, 0, 0));
            string w = Path.Combine(app, Updater.WorkName);
            // gli stessi spostamenti del copione, fermati dopo «passi»
            var files = File.ReadAllLines(Path.Combine(w, "elenco.txt"));
            Assert.Equal(5, files.Length);
            File.WriteAllLines(Path.Combine(w, "aggiunti.txt"), files.Where(f => !File.Exists(Path.Combine(app, f))));
            Directory.CreateDirectory(Path.Combine(app, "data", "contests"));
            File.WriteAllText(Path.Combine(w, "stato"), "in-corso\r\n");
            int n = passi;
            foreach (var f in files)
            {
                if (File.Exists(Path.Combine(app, f)) && n-- > 0) File.Move(Path.Combine(app, f), Path.Combine(w, "vecchia", f));
                if (n > 0 && !File.Exists(Path.Combine(app, f))) { n--; File.Move(Path.Combine(w, "nuova", f), Path.Combine(app, f)); }
                if (n <= 0) break;
            }
            Wait(Updater.StartSwap(app, 0, false, back: true));
            Assert.Equal("interrotto", Updater.SwapState(app));
            Assert.Equal(prima, Photo(app));
            Wait(Updater.StartSwap(app, 0, false, back: true));   // due volte non fa danni
            Assert.Equal(prima, Photo(app));
            var o = Updater.FinishSwap(app)!;
            Assert.Equal((new Version(1, 0, 0), PackageOutcome.SwapInterrupted, true), (o.Version, o.Code, o.Retry));
        }
    }

    [Fact]
    public void File_nuovo_sparito_non_si_tocca_niente()
    {
        var app = App("YA"); var prima = Photo(app);
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        File.Delete(Path.Combine(app, Updater.WorkName, "nuova", "YaContest.Core.dll"));   // tolto dall'antivirus
        Wait(Updater.StartSwap(app, 0, false));
        Assert.Equal(prima, Photo(app));
        var o = Updater.FinishSwap(app)!;
        Assert.Equal((PackageOutcome.SwapFailed, false), (o.Code, o.Retry));
        Assert.Contains("versione di prima", o.Reason);
    }

    [Fact]
    public void File_bloccato_torna_la_vecchia()
    {
        if (!Win) return;   // su Linux e macOS un file aperto si sposta lo stesso
        var app = App("YA"); var prima = Photo(app);
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        using (File.Open(Path.Combine(app, "data", "cty.dat"), FileMode.Open, FileAccess.Read, FileShare.Read)) Wait(Updater.StartSwap(app, 0, false));
        Assert.Equal("annullato", Updater.SwapState(app));
        Assert.Equal(prima, Photo(app));
    }

    [Fact]
    public void La_nuova_non_parte_si_torna_a_mano()
    {
        // il copione lasciato nella cartella; qui senza riaprire il programma, che è finto
        var app = App("Nicolò & C 100%TEMP%"); var prima = Photo(app);
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        Wait(Updater.StartSwap(app, 0, false));
        var f = Path.Combine(app, Updater.RestoreName(Win));
        File.WriteAllText(f, File.ReadAllText(f).Replace("YA_RIAPRI=1", "YA_RIAPRI=0"));
        var psi = Win ? new ProcessStartInfo("cmd.exe", $"/c \"\"%COPIONE%\"\"") : new ProcessStartInfo("/bin/sh");
        if (!Win) psi.ArgumentList.Add(f);
        psi.Environment["COPIONE"] = f; psi.UseShellExecute = false; psi.CreateNoWindow = true;
        Wait(Process.Start(psi)!);
        Assert.Equal(prima, Photo(app));
        Assert.Equal(PackageOutcome.RestoredByHand, Updater.FinishSwap(app)!.Code);
        Assert.False(File.Exists(f));
    }

    [Fact]
    public void All_avvio_si_accorge_dell_interruzione()
    {
        var app = App("YA");
        Assert.False(Updater.AtStart(app, Array.Empty<string>()));          // niente in sospeso
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        Assert.False(Updater.AtStart(app, Array.Empty<string>()));          // scaricata e mai installata: il programma si apre e basta
        File.WriteAllText(Path.Combine(app, Updater.WorkName, "stato"), "in-corso");
        Assert.False(Updater.AtStart(app, new[] { "--prova-pacchetto" }));
        File.WriteAllText(Path.Combine(app, Updater.WorkName, "stato"), "guasto");
        Assert.False(Updater.AtStart(app, Array.Empty<string>()));          // non si gira in tondo
        Assert.Equal(PackageOutcome.SwapBroken, Updater.FinishSwap(app)!.Code);
        Assert.True(Directory.Exists(Path.Combine(app, Updater.WorkName))); // la copia vecchia serve ancora
    }

    [Fact]
    public void Aggiornamento_guasto_la_copia_vecchia_non_si_cancella()
    {
        var app = App("YA"); var work = Path.Combine(app, Updater.WorkName);
        var nuova = Package("1.0.0", _d);
        Updater.Stage(nuova, app, new Version(1, 0, 0));
        foreach (var s in new[] { "guasto", "in-corso" })
        {
            File.WriteAllText(Path.Combine(work, "stato"), s);
            File.WriteAllText(Path.Combine(work, "vecchia", "YaContest.Core.dll"), "la sola copia");
            Assert.True(Updater.Broken(app));
            var e = Assert.Throws<IOException>(() => Updater.Stage(nuova, app, new Version(1, 0, 0)));
            Assert.Contains(Updater.RestoreName(Win), e.Message);
            Assert.Equal("la sola copia", File.ReadAllText(Path.Combine(work, "vecchia", "YaContest.Core.dll")));
        }
        foreach (var s in new[] { "fatto", "annullato", "interrotto", "a-mano", "" })   // qui la versione nel programma è intera
        {
            File.WriteAllText(Path.Combine(work, "stato"), s);
            Assert.False(Updater.Broken(app));
        }
        Updater.Stage(nuova, app, new Version(1, 0, 0));
        Assert.False(File.Exists(Path.Combine(work, "vecchia", "YaContest.Core.dll")));
    }

    static string Repo() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    [Fact]
    public void Il_setup_porta_lo_stesso_copione_di_ripristino() =>
        Assert.Equal(Updater.SwapScript(true, true).Replace("\r", ""), File.ReadAllText(Path.Combine(Repo(), "installer", "ripristina.cmd")).Replace("\r", ""));

    [Theory]
    [InlineData("YA")]
    [InlineData("Nicolò & C. (x86) 100%TEMP%")]
    public void Setup_interrotto_il_programma_rimette_la_versione_di_prima(string nome)
    {
        if (!Win) return;
        // come lo lascia installer/YA-CONTEST.iss spento a metà: un file già nuovo, uno aggiunto, gli altri ancora vecchi
        var app = App(nome); var prima = Photo(app); var work = Path.Combine(app, Updater.WorkName);
        foreach (var d in new[] { "vecchia/data", "nuova/data" }) Directory.CreateDirectory(Path.Combine(work, d));
        foreach (var f in new[] { Exe, "data/cty.dat" }) File.Copy(Path.Combine(app, f), Path.Combine(work, "vecchia", f));
        File.WriteAllText(Path.Combine(app, Exe), "exe nuovo"); Put(app, "data/nuovo.txt", "nuovo");
        foreach (var (f, t) in new[] { ("setup", ""), ("elenco.txt", Exe + "\r\ndata\\cty.dat\r\n"), ("aggiunti.txt", "data\\nuovo.txt\r\n"), ("versione", "1.0.0"), ("stato", "in-corso"), ("pid", "") }) File.WriteAllText(Path.Combine(work, f), t);
        File.Copy(Path.Combine(Repo(), "installer", "ripristina.cmd"), Path.Combine(app, Updater.RestoreName(true)));
        var dir = Path.Combine(_d, "giù & su"); Directory.CreateDirectory(dir);
        Environment.SetEnvironmentVariable("YA_NONAPRIRE", "1");   // il programma è finto
        Wait(Updater.StartResume(app, "", dir));
        Assert.Equal(prima, Photo(app));
        Assert.False(Directory.Exists(work));
        Assert.False(File.Exists(Path.Combine(app, Updater.RestoreName(true))));
        var o = PackageOutcome.Parse(File.ReadAllText(Path.Combine(dir, "esito")))!;
        Assert.Equal((new Version(1, 0, 0), PackageOutcome.SwapInterrupted, true), (o.Version, o.Code, o.Retry));
        // niente da rimettere: non tocca niente e non scrive niente
        File.Delete(Path.Combine(dir, "esito"));
        Wait(Updater.StartResume(app, "", dir));
        Assert.Equal(prima, Photo(app));
        Assert.False(File.Exists(Path.Combine(dir, "esito")));
    }

    [Fact]
    public void Aperto_piu_volte_durante_lo_scambio_aspetta_uno_solo()
    {
        var app = App("YA");
        Updater.Stage(Package("1.0.0", _d), app, new Version(1, 0, 0));
        var work = Path.Combine(app, Updater.WorkName);
        File.WriteAllText(Path.Combine(work, "stato"), "in-corso");
        using (var primo = Updater.FirstWaiter(work))
        {
            Assert.NotNull(primo);
            Assert.Null(Updater.FirstWaiter(work));
            Assert.True(Updater.AtStart(app, Array.Empty<string>()));       // il secondo si chiude senza toccare niente
            Assert.Equal("in-corso", Updater.SwapState(app));
        }
        File.WriteAllText(Path.Combine(work, "stato"), "fatto");
        Environment.SetEnvironmentVariable("YA_RIAPERTO", "1");             // aperto dal copione: non aspetta
        Assert.False(Updater.AtStart(app, Array.Empty<string>()));
        Assert.Null(Environment.GetEnvironmentVariable("YA_RIAPERTO"));
        Assert.Null(Updater.FinishSwap(app));
        Assert.False(Directory.Exists(work));
    }

    [Fact]
    public void Copioni_senza_percorsi_e_senza_accenti()
    {
        foreach (var s in new[] { Updater.SwapScript(true, false), Updater.SwapScript(true, true), Updater.SetupScript, Updater.ResumeScript })
        {
            Assert.All(s, c => Assert.InRange(c, '\n', '~'));
            Assert.All(s.Split("\r\n"), l => Assert.DoesNotContain("\n", l));
            Assert.DoesNotContain(":\\", s);
            Assert.DoesNotContain("@TESTA@", s);
        }
        foreach (var s in new[] { Updater.SwapScript(false, false), Updater.SwapScript(false, true), Updater.ReplaceScript })
        {
            Assert.DoesNotContain("\r", s); Assert.DoesNotContain("@TESTA@", s);
            Assert.StartsWith("#!/bin/sh\n", s);
        }
        Assert.Contains("/VERYSILENT", Updater.SetupScript);
        Assert.Contains("/RIAVVIA=%YA_RIAPRI%", Updater.SetupScript);
    }

    [Fact]
    public void Setup_avviato_da_un_percorso_con_accenti()
    {
        if (!Win) return;
        // al posto del setup un comando di Windows che rifiuta quelle opzioni: il suo codice deve tornare nell'esito
        var dir = Path.Combine(_d, "Łukasz & 100%TEMP%"); Directory.CreateDirectory(dir);
        var setup = Path.Combine(dir, "YA-CONTEST-1.0.0-win-x64-setup.exe"); var esito = Path.Combine(dir, "esito");
        File.Copy(Path.Combine(Environment.SystemDirectory, "where.exe"), setup);
        int atteso;
        using (var p = Process.Start(new ProcessStartInfo(setup, "/VERYSILENT") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true })!) { p.StandardError.ReadToEnd(); p.WaitForExit(); atteso = p.ExitCode; }
        Assert.NotEqual(0, atteso);
        Wait(Updater.StartSetup(setup, dir, 0, false, esito, new Version(1, 0, 0)));
        var o = PackageOutcome.Parse(File.ReadAllText(esito))!;
        Assert.Equal((new Version(1, 0, 0), PackageOutcome.Setup + atteso, false), (o.Version, o.Code, o.Retry));
        Assert.Contains($"codice {atteso}", o.Reason);
    }

    [Fact]
    public void AppImage_sostituita()
    {
        if (Win) return;
        var dir = Path.Combine(_d, "l'altra casa"); Directory.CreateDirectory(dir);
        string app = Path.Combine(dir, "YA.AppImage"), neu = Path.Combine(_d, "n.AppImage"), esito = Path.Combine(_d, "esito");
        File.WriteAllText(app, "vecchia"); File.WriteAllText(neu, "nuova");
        Wait(Updater.StartReplace(neu, app, 0, false, false, esito, new Version(1, 0, 0)));
        Assert.Equal("nuova", File.ReadAllText(app));
        Assert.True(File.GetUnixFileMode(app).HasFlag(UnixFileMode.UserExecute));
        Assert.False(File.Exists(esito));
        Assert.Equal("vecchia", File.ReadAllText(app + ".vecchio"));   // resta finché la nuova non è partita
        Updater.ConfirmReplace(app);
        Assert.False(File.Exists(app + ".vecchio"));
        Wait(Updater.StartReplace(Path.Combine(_d, "non c'è"), app, 0, false, false, esito, new Version(1, 0, 1)));
        Assert.Equal("nuova", File.ReadAllText(app));
        Assert.Equal(PackageOutcome.SwapFailed, PackageOutcome.Parse(File.ReadAllText(esito))!.Code);
    }

    [Theory]
    [InlineData("exit 1", false)]                       // si chiude subito: torna la vecchia, e si riapre quella
    [InlineData("rm -f \"$0.vecchio\"", true)]          // parte e toglie la vecchia, come ConfirmStarted
    public void AppImage_che_non_parte_torna_la_vecchia(string fa, bool resta)
    {
        if (Win) return;
        string app = Path.Combine(_d, "l'altra.AppImage"), neu = Path.Combine(_d, "n.AppImage"), esito = Path.Combine(_d, "esito"), visto = Path.Combine(_d, "visto");
        File.WriteAllText(app, $"#!/bin/sh\necho vecchia > '{visto}'\n"); File.WriteAllText(neu, "#!/bin/sh\n" + fa + "\n");
        File.SetUnixFileMode(app, (UnixFileMode)0b111_101_101);
        string vecchia = File.ReadAllText(app), nuova = File.ReadAllText(neu);
        Wait(Updater.StartReplace(neu, app, 0, true, false, esito, new Version(1, 0, 0)));
        Assert.Equal(resta ? nuova : vecchia, File.ReadAllText(app));
        Assert.False(File.Exists(app + ".vecchio"));
        Assert.Equal(resta ? null : PackageOutcome.NotStarted, PackageOutcome.Parse(File.Exists(esito) ? File.ReadAllText(esito) : null)?.Code);
        for (int i = 0; !resta && i < 50 && !File.Exists(visto); i++) Thread.Sleep(100);
        Assert.Equal(!resta, File.Exists(visto));
    }

    /// <summary>Una versione che non sa confermare (fino alla 0.9.11) si chiude come vuole l'utente: non deve tornare quella da cui si scappava.</summary>
    [Fact]
    public void AppImage_tornati_a_una_versione_vecchia_si_resta_li()
    {
        if (Win) return;
        string app = Path.Combine(_d, "l'altra.AppImage"), neu = Path.Combine(_d, "n.AppImage"), esito = Path.Combine(_d, "esito");
        File.WriteAllText(app, "#!/bin/sh\n"); File.WriteAllText(neu, "#!/bin/sh\nsleep 1\n");
        Wait(Updater.StartReplace(neu, app, 0, true, false, esito, new Version(0, 9, 5)));
        Assert.Contains("sleep", File.ReadAllText(app)); Assert.False(File.Exists(app + ".vecchio")); Assert.False(File.Exists(esito));
    }

    [Fact]
    public void La_versione_di_prima_si_toglie_solo_a_programma_partito()
    {
        Updater.ConfirmReplace(null);
        var app = Path.Combine(_d, "YA-CONTEST.app");
        Put(app, "Contents/MacOS/YA-CONTEST", "nuova"); Put(app + ".vecchio", "Contents/MacOS/YA-CONTEST", "vecchia"); Put(app + ".via", "x", "resto di prima");
        Updater.ConfirmReplace(app);
        Assert.Equal(new[] { app }, Directory.GetDirectories(_d));
        Assert.Equal("nuova", File.ReadAllText(Path.Combine(app, "Contents/MacOS/YA-CONTEST")));
    }

    // ------------------------------------------------------------------ quando si controlla
    [Fact]
    public async Task In_gara_non_si_controlla_e_non_si_scarica()
    {
        // ogni attesa è un giro: acceso?, gara prima del controllo, gara dopo
        var giri = new Queue<(bool On, bool Prima, bool Dopo)>(new[] { (true, false, false), (true, true, true), (true, true, true), (true, false, true), (false, false, false), (true, false, false) });
        var visto = new List<string>(); bool dopo = false;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => UpdateLoop.Run(
            () => giri.Peek().On,
            () => Task.FromResult(dopo ? giri.Peek().Dopo : giri.Peek().Prima),
            () => { visto.Add("controllo"); dopo = true; throw new IOException("senza rete"); },   // un errore non ferma il giro
            t =>
            {
                visto.Add(t == UpdateLoop.Every ? "6 ore" : t == UpdateLoop.InContest ? "10 minuti" : t.ToString()); dopo = false; giri.Dequeue();
                return giri.Count == 0 ? Task.FromCanceled(new CancellationToken(true)) : Task.CompletedTask;
            }));
        Assert.Equal(new[] { "controllo", "6 ore", "10 minuti", "10 minuti", "controllo", "10 minuti", "6 ore", "controllo", "6 ore" }, visto);
    }

    // ------------------------------------------------------------------ firma
    static readonly ECDsa Key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    static string Pem(ECDsa k) => new(PemEncoding.Write("PUBLIC KEY", k.ExportSubjectPublicKeyInfo()));

    [Fact]
    public void Firma_valida_solo_con_la_sua_chiave_e_il_suo_testo()
    {
        var sums = Encoding.UTF8.GetBytes("abc");
        var sig = UpdateSignature.Sign(sums, Key);
        using var altra = ECDsa.Create(ECCurve.NamedCurves.nistP256); using var p384 = ECDsa.Create(ECCurve.NamedCurves.nistP384);
        Assert.True(UpdateSignature.Verify(sums, sig + "\r\n", Pem(Key)));
        Assert.False(UpdateSignature.Verify(Encoding.UTF8.GetBytes("abd"), sig, Pem(Key)));
        Assert.False(UpdateSignature.Verify(sums, sig, Pem(altra)));
        Assert.False(UpdateSignature.Verify(sums, UpdateSignature.Sign(sums, p384), Pem(p384)));
        Assert.False(UpdateSignature.Verify(sums, "non base64!", Pem(Key)));
        Assert.False(UpdateSignature.Verify(sums, sig, "non è un PEM"));
        // la stessa firma vale per la verifica normale di .NET (altri strumenti)
        using var k = ECDsa.Create(); k.ImportFromPem(Pem(Key));
        Assert.True(k.VerifyData(sums, Convert.FromBase64String(sig), HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence));
    }

    [Fact]
    public void Due_chiavi_vale_la_firma_di_una_delle_due()
    {
        using var riserva = ECDsa.Create(ECCurve.NamedCurves.nistP256); using var altra = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var sums = Encoding.UTF8.GetBytes("abc");
        bool V(ECDsa k, string? pem) => UpdateSignature.Verify(sums, UpdateSignature.Sign(sums, k), pem!);
        foreach (var due in new[] { UpdateSignature.Join(Pem(Key), Pem(riserva)), UpdateSignature.Join(Pem(Key) + "\r\n", Pem(riserva).Replace("\n", "\r\n") + "\r\n") })
        {
            Assert.True(V(Key, due)); Assert.True(V(riserva, due)); Assert.False(V(altra, due));
        }
        // senza la riserva tutto come con una chiave sola; senza quella d'uso la firma non si controlla
        Assert.Equal(Pem(Key), UpdateSignature.Join(Pem(Key), null)); Assert.Equal(Pem(Key), UpdateSignature.Join(Pem(Key), " \r\n"));
        Assert.False(V(riserva, UpdateSignature.Join(Pem(Key), null)));
        Assert.Null(UpdateSignature.Join(null, null)); Assert.Null(UpdateSignature.Join("\n", Pem(riserva)));
        // una delle due rovinata: l'altra vale ancora
        Assert.True(V(riserva, UpdateSignature.Join("-----BEGIN PUBLIC KEY-----\nrotta\n-----END PUBLIC KEY-----", Pem(riserva))));
        Assert.True(V(Key, UpdateSignature.Join(Pem(Key), "rotta")));
    }

    [Fact]
    public void Controllo_dell_elenco_firmato()
    {
        string h = new('a', 64), nome = "YA-CONTEST-1.0.0-win-x64.zip";
        byte[] B(string s) => Encoding.UTF8.GetBytes(s);
        var sums = B($"{new string('b', 64)}  ya-contest_1.0.0_amd64.deb\n{h.ToUpper()} *{nome}\n");
        var sig = UpdateSignature.Sign(sums, Key); var v = new Version(1, 0, 0);
        Assert.Equal(h, UpdateSignature.Check(sums, sig, Pem(Key), nome, v));
        string No(byte[]? s, string? g, string n, Version ver) => Assert.Throws<UpdateRefusedException>(() => UpdateSignature.Check(s, g, Pem(Key), n, ver)).Message;
        Assert.Contains("manca SHA256SUMS", No(null, sig, nome, v));
        Assert.Contains("manca la firma", No(sums, null, nome, v));
        Assert.Contains("manca la firma", No(sums, " \n", nome, v));
        Assert.Contains("non è valida", No(B("x"), sig, nome, v));
        Assert.Contains("non è nell'elenco", No(sums, sig, "YA-CONTEST-1.0.0-win-x86.zip", v));
        Assert.Contains("non è della versione 1.0.1", No(sums, sig, nome, new Version(1, 0, 1)));   // release vecchia ripresentata come nuova
        Assert.Null(UpdateSignature.HashOf($"{h}  a\n{new string('c', 64)}  a\n", "a"));
        Assert.Null(UpdateSignature.HashOf($"{h}  altro/a\n", "a"));
    }

    [Theory]
    [InlineData("YA-CONTEST-1.0.0-win-x64-setup.exe", "1.0.0")]
    [InlineData("ya-contest_1.12.3_amd64.deb", "1.12.3")]
    [InlineData("ya-contest-1.0.0.x86_64.rpm", "1.0.0")]
    [InlineData("ya-contest-1.0.0-1-x86_64.pkg.tar.zst", "1.0.0")]
    [InlineData("ya-contest-1.0.0-x86_64-1_ic8tem.txz", "1.0.0")]
    [InlineData("YA-CONTEST-1.0.0-x86_64.AppImage", "1.0.0")]
    [InlineData("YA-CONTEST-1.0.0.1-win-x64.zip", null)]
    [InlineData("senza.zip", null)]
    public void Versione_nel_nome(string nome, string? v) => Assert.Equal(v, UpdateSignature.VersionIn(nome)?.ToString());

    [Fact]
    public void La_chiave_pubblicata_se_c_e_e_buona()
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        string uso = Path.Combine(d, "packaging", "chiave-aggiornamenti.pub"), riserva = Path.Combine(d, "packaging", "chiave-aggiornamenti-riserva.pub");
        static bool Piena(string f) => File.Exists(f) && File.ReadAllText(f).Trim().Length > 0;
        // una chiave rovinata bloccherebbe per sempre gli aggiornamenti di chi la riceve
        foreach (var f in new[] { uso, riserva }.Where(Piena)) { using var k = UpdateSignature.ImportPublic(File.ReadAllText(f)); Assert.DoesNotContain("PRIVATE", File.ReadAllText(f)); }
        if (Piena(riserva)) { Assert.True(Piena(uso), "c'è la chiave di riserva ma manca quella d'uso"); Assert.NotEqual(File.ReadAllText(uso).Trim(), File.ReadAllText(riserva).Trim()); }
    }

    // ------------------------------------------------------------------ versione precedente
    [Fact]
    public void Versione_a_cui_tornare()
    {
        string json = "[" + string.Join(",", new[] { ("v1.0.1", false), ("v1.0.0", false), ("v0.9.9", false), ("v0.9.8", true), ("v0.9.5", false), ("v0.9.4", false) }
            .Select(r => $$"""{"tag_name":"{{r.Item1}}","prerelease":{{(r.Item2 ? "true" : "false")}},"html_url":"","assets":[]}""")) + "]";
        string? P(string mine, string? had, bool pre = false) => Updater.PickPrevious(json, Version.Parse(mine), had == null ? null : Version.Parse(had), pre)?.Tag;
        Assert.Equal("v1.0.0", P("1.0.1", null));
        Assert.Equal("v0.9.9", P("1.0.1", "0.9.9"));      // quella che avevi davvero
        Assert.Equal("v0.9.8", P("1.0.0", "0.9.8"));      // anche se era di prova
        Assert.Equal("v0.9.9", P("1.0.0", "1.0.1"));      // ci sono già tornato una volta
        Assert.Equal("v0.9.5", P("0.9.8", null));
        Assert.Equal("v0.9.8", P("0.9.9", null, true));
        Assert.Null(P("0.9.5", "0.9.4"));                 // non sotto la 0.9.5
    }

    [Theory]
    [InlineData("apt", "sudo apt-get install --allow-downgrades /h/a.deb\nsudo apt-mark hold ya-contest")]
    [InlineData("dnf", "sudo dnf downgrade /h/a.deb")]
    [InlineData("zypper", "sudo zypper install --oldpackage --allow-unsigned-rpm /h/a.deb")]
    [InlineData("pacman", "sudo pacman -U /h/a.deb")]
    [InlineData("slackware", "sudo upgradepkg /h/a.deb")]
    public void Comando_per_tornare_indietro(string manager, string atteso) => Assert.Equal(atteso, Updater.GoBackCommand(manager, "/h/a.deb"));

    [Fact]
    public void Col_log_vuoto_conta_il_calendario()
    {
        // prima dei QSO la verifica guidata non vede il contest: l'aggiornamento guarda anche la data
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        var def = YaContest.Core.Contest.ContestDefinition.FromJson(File.ReadAllText(Path.Combine(d, "data", "contests", "CQWWCW.json")));
        bool In(DateTime t) => YaContest.Core.Contest.ContestPeriod.Running(def, "", Array.Empty<YaContest.Core.Model.Qso>(), t, TimeSpan.Zero) == true;
        Assert.True(In(new DateTime(2026, 11, 28, 0, 5, 0, DateTimeKind.Utc)));
        Assert.False(In(new DateTime(2026, 11, 27, 23, 0, 0, DateTimeKind.Utc)));
        Assert.False(In(new DateTime(2026, 11, 30, 1, 0, 0, DateTimeKind.Utc)));
    }

    // ------------------------------------------------------------------ --prova-aggiornamento, con un server HTTP
    sealed class Server : IDisposable
    {
        readonly HttpListener _h = new();
        public readonly string Url;
        public readonly List<string> Asked = new();
        public Server(string dir)
        {
            var t = new TcpListener(IPAddress.Loopback, 0); t.Start(); int port = ((IPEndPoint)t.LocalEndpoint).Port; t.Stop();
            Url = $"http://localhost:{port}/"; _h.Prefixes.Add(Url); _h.Start();
            _ = Task.Run(async () =>
            {
                while (_h.IsListening)
                {
                    HttpListenerContext c; try { c = await _h.GetContextAsync(); } catch { return; }
                    var n = Uri.UnescapeDataString(c.Request.Url!.AbsolutePath).TrimStart('/'); lock (Asked) Asked.Add(n);
                    var f = Path.Combine(dir, n);
                    if (File.Exists(f)) { var b = File.ReadAllBytes(f); c.Response.ContentLength64 = b.Length; c.Response.OutputStream.Write(b); } else c.Response.StatusCode = 404;
                    c.Response.Close();
                }
            });
        }
        public void Dispose() => _h.Close();
    }

    /// <summary>Release finta su un server: pacchetto, SHA256SUMS.txt e firma.</summary>
    void Publish(Server s, string srv, string ver, ECDsa? key, string? nameVersion = null)
    {
        var pkg = Package(nameVersion ?? ver, Path.Combine(srv, ver)); var assets = new List<object>();
        void Add(string f) => assets.Add(new { name = Path.GetFileName(f), browser_download_url = s.Url + ver + "/" + Path.GetFileName(f), digest = "sha256:" + Updater.Sha256Of(f) });
        Add(pkg);
        var sums = Path.Combine(srv, ver, UpdateSignature.SumsName);
        File.WriteAllText(sums, $"{Updater.Sha256Of(pkg)}  {Path.GetFileName(pkg)}\n"); Add(sums);
        if (key != null) { var f = Path.Combine(srv, ver, UpdateSignature.SigName); File.WriteAllText(f, UpdateSignature.Sign(File.ReadAllBytes(sums), key) + "\n"); Add(f); }
        File.WriteAllText(Path.Combine(srv, "r" + ver), JsonSerializer.Serialize(new[] { new { tag_name = "v" + ver, draft = false, prerelease = false, html_url = "", body = "", assets } }));
        Environment.SetEnvironmentVariable("YA_UPDATE_API", s.Url + "r" + ver);
    }

    static (int Code, string Text) Trial(params string[] a) { var o = new StringWriter(); int c = UpdateTrial.Run(a.Prepend("--prova-aggiornamento").ToArray(), o); return (c, o.ToString()); }

    [Fact]
    public void Prova_dell_aggiornamento_dal_server_alla_cartella()
    {
        var srv = Path.Combine(_d, "srv"); Directory.CreateDirectory(srv); using var s = new Server(srv);
        string pub = Path.Combine(_d, "prova.pub"); File.WriteAllText(pub, Pem(Key));
        void WithKey(bool on) => Environment.SetEnvironmentVariable("YA_UPDATE_KEY", on ? pub : null);

        // senza chiave: come fino alla 0.9.9, la firma non si guarda
        Publish(s, srv, "9.0.0", null);
        var app = App("Nicolò & Łukasz");
        var (c, t) = Trial(app); Assert.True(c == UpdateTrial.Done, t); NewThere(app);
        Assert.False(Directory.Exists(Path.Combine(app, Updater.WorkName)));
        Assert.DoesNotContain(s.Asked, x => x.Contains("SHA256SUMS"));

        // con la chiave: firmata giusta
        WithKey(true); Publish(s, srv, "9.0.1", Key); app = App("due");
        (c, t) = Trial(app); Assert.True(c == UpdateTrial.Done, t); Assert.Contains("firma valida", t); NewThere(app);

        // con la chiave: senza firma, firma di un altro, pacchetto vecchio ripresentato. Non si scarica e non si tocca niente
        app = App("tre"); var prima = Photo(app);
        void Refused(string why, string file) { var (k, x) = Trial(app); Assert.Equal(UpdateTrial.Refused, k); Assert.Contains(why, x); Assert.Equal(prima, Photo(app)); Assert.DoesNotContain(file, s.Asked); }
        Publish(s, srv, "9.0.2", null); Refused("manca la firma", "9.0.2/" + Name("9.0.2"));
        using var altra = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        Publish(s, srv, "9.0.3", altra); Refused("non è valida", "9.0.3/" + Name("9.0.3"));
        Publish(s, srv, "9.0.4", Key, nameVersion: "8.0.0"); Refused("non è della versione 9.0.4", "9.0.4/" + Name("8.0.0"));
        // pacchetto cambiato sul server dopo la firma
        Publish(s, srv, "9.0.5", Key); File.AppendAllText(Path.Combine(srv, "9.0.5", Name("9.0.5")), "x");
        (c, t) = Trial(app); Assert.Equal(UpdateTrial.Refused, c); Assert.Contains("non corrisponde", t); Assert.Equal(prima, Photo(app));

        // la stessa versione non è né nuova né precedente
        var qui = typeof(UpdateSignature).Assembly.GetName().Version!.ToString(3);
        Publish(s, srv, qui, Key);
        Assert.Equal(UpdateTrial.NothingNew, Trial(app).Code); Assert.Equal(UpdateTrial.NothingNew, Trial(app, "--indietro").Code);

        // ritorno: la 0.9.6 è di prima della firma, a mano si accetta; con una firma falsa no
        Publish(s, srv, "0.9.6", null);
        Assert.Equal(UpdateTrial.NothingNew, Trial(app).Code);
        (c, t) = Trial(app, "--indietro"); Assert.True(c == UpdateTrial.Done, t); Assert.Contains("senza firma", t); NewThere(app);
        app = App("quattro"); Publish(s, srv, "0.9.7", altra); Assert.Equal(UpdateTrial.Refused, Trial(app, "--indietro").Code);

        Environment.SetEnvironmentVariable("YA_UPDATE_API", s.Url + "manca"); Assert.Equal(UpdateTrial.Network, Trial(app).Code);
        Assert.Equal(UpdateTrial.Usage, Trial(AppContext.BaseDirectory).Code);
        Assert.Equal(UpdateTrial.Usage, Trial(Path.Combine(_d, "non esiste")).Code);
    }

    [Fact]
    public async Task File_gia_scaricato_non_si_riscarica()
    {
        var srv = Path.Combine(_d, "srv"); Directory.CreateDirectory(srv); using var s = new Server(srv);
        Publish(s, srv, "9.1.0", null); var app = App("YA");
        using var http = new HttpClient();
        var rel = Updater.PickLatest(await http.GetStringAsync(Updater.ReleasesApi))!;
        var job = new Updater.FetchJob(rel, InstallKind.Folder, Updater.AssetSuffix(InstallKind.Folder), Path.Combine(_d, "scaricati"), app, null, false);
        for (int i = 0; i < 2; i++) Assert.True(File.Exists(Path.Combine((await Updater.FetchAsync(job, http)).Path, Exe)));   // la seconda è il riavvio del programma
        Assert.Single(s.Asked, x => x.EndsWith(Name("9.1.0")));
    }

    [Fact]
    public async Task Se_comincia_la_gara_lo_scaricamento_si_ferma()
    {
        var srv = Path.Combine(_d, "srv"); Directory.CreateDirectory(srv); using var s = new Server(srv);
        Publish(s, srv, "9.1.1", null); var app = App("YA"); var prima = Photo(app);
        using var http = new HttpClient();
        var rel = Updater.PickLatest(await http.GetStringAsync(Updater.ReleasesApi))!;
        var job = new Updater.FetchJob(rel, InstallKind.Folder, Updater.AssetSuffix(InstallKind.Folder), Path.Combine(_d, "scaricati"), app, null, false);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Updater.FetchAsync(job, http, null, new CancellationToken(true)));
        Assert.False(File.Exists(Path.Combine(job.Dir, Name("9.1.1"))));
        Assert.Equal(prima, Photo(app));
        Assert.True(File.Exists(Path.Combine((await Updater.FetchAsync(job, http)).Path, Exe)));   // a gara finita riprende
    }
}
