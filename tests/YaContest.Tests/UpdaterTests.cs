// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.Runtime.InteropServices;
using YaContest.App;
using Xunit;

namespace YaContest.Tests;

public class UpdaterTests
{
    const string Json = """
    [
      { "tag_name": "apt", "draft": false, "prerelease": true, "html_url": "u-apt", "body": "", "assets": [] },
      { "tag_name": "v0.5.0", "draft": true, "prerelease": false, "html_url": "u-bozza", "body": "", "assets": [] },
      { "tag_name": "v0.4.1", "draft": false, "prerelease": true, "html_url": "u-041", "body": "prova",
        "assets": [
          { "name": "YA-CONTEST-0.4.1-win-x64-setup.exe", "browser_download_url": "d-setup", "digest": "sha256:ABCDEF" },
          { "name": "YA-CONTEST-0.4.1-linux-x64.tar.gz", "browser_download_url": "d-linux", "digest": null },
          { "name": "ya-contest_0.4.1_amd64.deb", "browser_download_url": "d-deb" } ] },
      { "tag_name": "v0.4.0", "draft": false, "prerelease": false, "html_url": "u-040", "body": "", "assets": [] }
    ]
    """;

    [Fact]
    public void Ultima_versione_salta_bozze_e_tag_apt()
    {
        var r = Updater.PickLatest(Json)!;
        Assert.Equal(new Version(0, 4, 1), r.Version);
        Assert.Equal("abcdef", r.Asset("-win-x64-setup.exe")!.Sha256);
        Assert.Null(r.Asset("-linux-x64.tar.gz")!.Sha256);
        Assert.Equal("d-deb", r.Asset("_amd64.deb")!.Url);
    }

    [Fact]
    public void Senza_versioni_di_prova_resta_la_ufficiale()
    {
        var r = Updater.PickLatest(Json, includePrereleases: false)!;
        Assert.Equal(new Version(0, 4, 0), r.Version);
        Assert.False(r.Prerelease);
    }

    [Theory]
    // i nomi già usati fino alla 0.9.2 non devono cambiare: chi ha quelle versioni cerca proprio questi
    [InlineData("win", Architecture.X64, 8, false, InstallKind.WindowsSetup, "-win-x64-setup.exe")]
    [InlineData("win", Architecture.X64, 8, false, InstallKind.Folder, "-win-x64.zip")]
    [InlineData("win", Architecture.X86, 6, false, InstallKind.WindowsSetup, "-win7-x86-setup.exe")]
    [InlineData("win", Architecture.X86, 6, false, InstallKind.Folder, "-win7-x86.zip")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Folder, "-linux-x64.tar.gz")]
    [InlineData("osx", Architecture.Arm64, 8, false, InstallKind.Folder, "-osx-arm64.zip")]
    [InlineData("osx", Architecture.X64, 8, false, InstallKind.Folder, "-osx-x64.zip")]
    [InlineData("win", Architecture.X86, 8, false, InstallKind.WindowsSetup, "-win-x86-setup.exe")]
    [InlineData("win", Architecture.Arm64, 8, false, InstallKind.Folder, "-win-arm64.zip")]
    [InlineData("win", Architecture.X64, 6, false, InstallKind.WindowsSetup, "-win7-x64-setup.exe")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Folder, "-linux-arm64.tar.gz")]
    [InlineData("linux", Architecture.Arm, 8, false, InstallKind.Folder, "-linux-armv7l.tar.gz")]
    [InlineData("linux", Architecture.X64, 8, true, InstallKind.Folder, "-alpine-x64.tar.gz")]
    [InlineData("linux", Architecture.Arm64, 8, true, InstallKind.Folder, "-alpine-arm64.tar.gz")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.AppImage, "-x86_64.AppImage")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.AppImage, "-aarch64.AppImage")]
    [InlineData("osx", Architecture.Arm64, 8, false, InstallKind.MacApp, "-mac-apple-silicon-app.zip")]
    [InlineData("osx", Architecture.X64, 8, false, InstallKind.MacApp, "-mac-intel-app.zip")]
    public void Nome_del_pacchetto_per_ogni_sistema(string os, Architecture arch, int net, bool musl, InstallKind kind, string atteso) =>
        Assert.Equal(atteso, Updater.AssetSuffix(kind, Updater.PackageName(os, arch, net, musl)));

    static string Root { get { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; } }

    /// <summary>Tutti i file pubblicati: i nomi veri vengono dalla tabella della release, che il flusso confronta con i pacchetti compilati.</summary>
    static AppRelease Pubblicati()
    {
        var t = File.ReadAllText(Path.Combine(Root, "packaging", "note-release.md")).Replace("VER", "1.0.0");
        var nomi = System.Text.RegularExpressions.Regex.Matches(t, "@([^@\\s]+)@").Select(m => m.Groups[1].Value)
            .Concat(new[] { "YA-CONTEST-1.0.0-osx-arm64.zip", "YA-CONTEST-1.0.0-osx-x64.zip" }).Distinct();   // come tools/note-release.py
        return new AppRelease(new Version(1, 0, 0), "v1.0.0", "", false, "", nomi.Select(n => new ReleaseAsset(n, "u", "s")).ToList());
    }

    [Theory]
    [InlineData("win", Architecture.X64, 8, false, InstallKind.WindowsSetup, null, "YA-CONTEST-1.0.0-win-x64-setup.exe")]
    [InlineData("win", Architecture.X64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-win-x64.zip")]
    [InlineData("win", Architecture.X86, 8, false, InstallKind.WindowsSetup, null, "YA-CONTEST-1.0.0-win-x86-setup.exe")]
    [InlineData("win", Architecture.X86, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-win-x86.zip")]
    [InlineData("win", Architecture.Arm64, 8, false, InstallKind.WindowsSetup, null, "YA-CONTEST-1.0.0-win-arm64-setup.exe")]
    [InlineData("win", Architecture.Arm64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-win-arm64.zip")]
    [InlineData("win", Architecture.X64, 6, false, InstallKind.WindowsSetup, null, "YA-CONTEST-1.0.0-win7-x64-setup.exe")]
    [InlineData("win", Architecture.X64, 6, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-win7-x64.zip")]
    [InlineData("win", Architecture.X86, 6, false, InstallKind.WindowsSetup, null, "YA-CONTEST-1.0.0-win7-x86-setup.exe")]
    [InlineData("win", Architecture.X86, 6, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-win7-x86.zip")]
    [InlineData("osx", Architecture.Arm64, 8, false, InstallKind.MacApp, null, "YA-CONTEST-1.0.0-mac-apple-silicon-app.zip")]
    [InlineData("osx", Architecture.Arm64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-osx-arm64.zip")]
    [InlineData("osx", Architecture.X64, 8, false, InstallKind.MacApp, null, "YA-CONTEST-1.0.0-mac-intel-app.zip")]
    [InlineData("osx", Architecture.X64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-osx-x64.zip")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-linux-x64.tar.gz")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-linux-arm64.tar.gz")]
    [InlineData("linux", Architecture.Arm, 8, false, InstallKind.Folder, null, "YA-CONTEST-1.0.0-linux-armv7l.tar.gz")]
    [InlineData("linux", Architecture.X64, 8, true, InstallKind.Folder, null, "YA-CONTEST-1.0.0-alpine-x64.tar.gz")]
    [InlineData("linux", Architecture.Arm64, 8, true, InstallKind.Folder, null, "YA-CONTEST-1.0.0-alpine-arm64.tar.gz")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.AppImage, null, "YA-CONTEST-1.0.0-x86_64.AppImage")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.AppImage, null, "YA-CONTEST-1.0.0-aarch64.AppImage")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Apt, "apt", "ya-contest_1.0.0_amd64.deb")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Apt, "apt", "ya-contest_1.0.0_arm64.deb")]
    [InlineData("linux", Architecture.Arm, 8, false, InstallKind.Apt, "apt", "ya-contest_1.0.0_armhf.deb")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Package, "dnf", "ya-contest-1.0.0.x86_64.rpm")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Package, "zypper", "ya-contest-1.0.0.x86_64.rpm")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Package, "dnf", "ya-contest-1.0.0.aarch64.rpm")]
    [InlineData("linux", Architecture.Arm, 8, false, InstallKind.Package, "zypper", "ya-contest-1.0.0.armv7hl.rpm")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Package, "pacman", "ya-contest-1.0.0-1-x86_64.pkg.tar.zst")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Package, "pacman", "ya-contest-1.0.0-1-aarch64.pkg.tar.zst")]
    [InlineData("linux", Architecture.X64, 8, false, InstallKind.Package, "slackware", "ya-contest-1.0.0-x86_64-1_ic8tem.txz")]
    [InlineData("linux", Architecture.Arm64, 8, false, InstallKind.Package, "slackware", "ya-contest-1.0.0-aarch64-1_ic8tem.txz")]
    public void Ogni_sistema_trova_il_suo_file_fra_quelli_pubblicati(string os, Architecture arch, int net, bool musl, InstallKind kind, string? manager, string atteso)
    {
        var nome = Updater.PackageName(os, arch, net, musl);
        var suffix = Updater.IsPackage(kind) ? Updater.PackageSuffix(manager, nome) : Updater.AssetSuffix(kind, nome);
        Assert.Equal(atteso, Assert.Single(Pubblicati().Assets, a => a.Name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)).Name);
        Assert.Equal(atteso, Pubblicati().Asset(suffix)!.Name);
    }

    [Fact]
    public void Ogni_file_pubblicato_serve_a_qualcuno()
    {
        // restano fuori solo i .dmg (prima installazione) e le impronte
        var cercati = GetType().GetMethod(nameof(Ogni_sistema_trova_il_suo_file_fra_quelli_pubblicati))!
            .GetCustomAttributes(typeof(InlineDataAttribute), false).Cast<InlineDataAttribute>().Select(a => (string)a.GetData(null!).Single()[6]).ToHashSet();
        Assert.Equal(new[] { "SHA256SUMS.txt", "YA-CONTEST-1.0.0-mac-apple-silicon.dmg", "YA-CONTEST-1.0.0-mac-intel.dmg" },
            Pubblicati().Assets.Select(a => a.Name).Where(n => !cercati.Contains(n)).OrderBy(n => n, StringComparer.Ordinal));
    }

    [Fact]
    public void Senza_pacchetto_per_il_sistema_non_si_prende_un_file_a_caso()
    {
        Assert.Equal("", Updater.PackageSuffix("pacman", "linux-armv7l"));
        Assert.Equal("", Updater.PackageSuffix("dnf", "alpine-x64"));
        Assert.Equal("", Updater.PackageSuffix(null, "linux-x64"));
        Assert.Null(Pubblicati().Asset(""));
    }

    [Theory]
    // distribuzione (ID e ID_LIKE veri di /etc/os-release), segno del pacchetto, comandi presenti
    [InlineData("ID=debian", InstallKind.Apt, "", "apt-get", "apt")]
    [InlineData("ID=ubuntu\nID_LIKE=debian", InstallKind.Apt, "", "apt-get", "apt")]
    [InlineData("ID=linuxmint\nID_LIKE=\"ubuntu debian\"", InstallKind.Apt, "", "apt-get", "apt")]
    [InlineData("ID=raspbian\nID_LIKE=debian", InstallKind.Apt, "", "apt-get", "apt")]
    [InlineData("NAME=\"Fedora Linux\"\nID=fedora\nVERSION_ID=43", InstallKind.Package, ".rpm", "dnf", "dnf")]
    [InlineData("ID=\"rocky\"\nID_LIKE=\"rhel centos fedora\"", InstallKind.Package, ".rpm", "dnf", "dnf")]
    [InlineData("ID=\"opensuse-tumbleweed\"\nID_LIKE=\"opensuse suse\"", InstallKind.Package, ".rpm", "zypper dnf", "zypper")]
    [InlineData("ID=\"opensuse-leap\"\nID_LIKE=\"suse opensuse\"", InstallKind.Package, ".rpm", "zypper", "zypper")]
    [InlineData("ID=arch", InstallKind.Package, "Arch", "pacman", "pacman")]
    [InlineData("ID=manjaro\nID_LIKE=arch", InstallKind.Package, "Arch", "pacman", "pacman")]
    [InlineData("ID=endeavouros\nID_LIKE=arch", InstallKind.Package, "Arch", "pacman", "pacman")]
    [InlineData("ID=slackware", InstallKind.Package, "Slackware", "upgradepkg", "slackware")]
    // segno mancante: decide la distribuzione
    [InlineData("ID=fedora", InstallKind.Package, "", "dnf", "dnf")]
    [InlineData("ID=cachyos\nID_LIKE=arch", InstallKind.Package, "", "pacman", "pacman")]
    // distribuzione sconosciuta: decide il segno
    [InlineData("", InstallKind.Package, "Slackware", "upgradepkg", "slackware")]
    // non si sa usare: resta la pagina della release
    [InlineData("ID=fedora", InstallKind.Package, ".rpm", "rpm", null)]
    [InlineData("ID=nixos", InstallKind.Package, "", "nix", null)]
    public void Gestore_dei_pacchetti_per_distribuzione(string osRelease, InstallKind kind, string segno, string comandi, string? atteso)
    {
        bool Has(string c) => comandi.Split(' ').Contains(c);
        var marker = segno.Length > 0 ? $"Installato con un pacchetto {segno}: si aggiorna alla chiusura del programma." : "";
        Assert.Equal(atteso, Updater.LinuxManager(kind, marker, osRelease, Has));
        Assert.Null(Updater.LinuxManager(kind, marker, osRelease, Has, immutable: true));
    }

    [Theory]
    [InlineData("make-rpm.sh", ".rpm")]
    [InlineData("make-arch.sh", "Arch")]
    [InlineData("make-txz.sh", "Slackware")]
    public void Il_segno_scritto_dai_pacchetti_e_quello_che_il_programma_legge(string file, string parola) =>
        Assert.Contains($"echo \"Installato con un pacchetto {parola}: ", File.ReadAllText(Path.Combine(Root, "packaging", "linux", file)));

    [Theory]
    [InlineData("apt", "sudo apt-get install /h/a.deb")]
    [InlineData("dnf", "sudo dnf install /h/a.deb")]
    [InlineData("zypper", "sudo zypper install --allow-unsigned-rpm /h/a.deb")]
    [InlineData("pacman", "sudo pacman -U /h/a.deb")]
    [InlineData("slackware", "sudo upgradepkg /h/a.deb")]
    public void Comando_a_mano(string manager, string atteso)
    {
        Assert.Equal(atteso, Updater.ManualCommand(manager, "/h/a.deb"));
        Assert.EndsWith("'/h/l'\\''altra casa/a.deb'", Updater.ManualCommand(manager, "/h/l'altra casa/a.deb"));
    }

    [Fact]
    public void Argomenti_dell_installazione_uno_per_voce() =>
        Assert.Equal(new[] { "/opt/ya-contest/aggiorna-pacchetto", "dopo", "42", "1", "/home/a b/c", "1.0.0", "apt", "ya-contest_1.0.0_amd64.deb", "ab" },
            Updater.PackageInstallArgs("/opt/ya-contest/aggiorna-pacchetto", 42, true, "/home/a b/c", new Version(1, 0, 0), "apt", "ya-contest_1.0.0_amd64.deb", "ab"));

    [Fact]
    public void Esito_annullato_detto_una_volta_e_non_riproposto()
    {
        var o = PackageOutcome.Parse("1.0.0 126\n")!;
        Assert.Equal((new Version(1, 0, 0), 126, false, false), (o.Version, o.Code, o.Told, o.Retry));
        Assert.Contains("annullata", o.Reason);
        Assert.Equal("1.0.0 126 detto", (o with { Told = true }).ToString());
        Assert.True(PackageOutcome.Parse("1.0.0 126 detto")!.Told);
        Assert.True(PackageOutcome.Parse("1.0.0 13")!.Retry);   // programma riaperto: nessuno ha detto di no
        Assert.Null(PackageOutcome.Parse(""));
        Assert.Null(PackageOutcome.Parse("x y"));
    }

    [Fact]
    public void Copione_dei_pacchetti_con_comandi_finti()
    {
        // comandi finti in testa a PATH; come root il copione usa quelli veri, quindi non si prova
        if (!OperatingSystem.IsLinux() || Environment.UserName == "root") return;
        var d = Directory.CreateTempSubdirectory("ya-pac-").FullName;
        try
        {
            string bin = Path.Combine(d, "bin"), app = Path.Combine(d, "app"), cart = Path.Combine(d, "scaricati con spazio"), nome = "ya-contest_1.0.0_amd64.deb";
            var pacchetto = Path.Combine(cart, "1.0.0", nome);
            foreach (var x in new[] { bin, app, Path.GetDirectoryName(pacchetto)! }) Updater.CreatePrivate(x);
            Assert.Equal((UnixFileMode)448, File.GetUnixFileMode(bin));   // 0700
            File.WriteAllText(pacchetto, "pacchetto");
            void Exe(string f, string testo) { File.WriteAllText(f, "#!/bin/sh\n" + testo + "\n"); File.SetUnixFileMode(f, (UnixFileMode)448); }
            var copione = Path.Combine(app, "aggiorna-pacchetto");
            File.WriteAllText(copione, File.ReadAllText(Path.Combine(Root, "packaging", "linux", "aggiorna-pacchetto")).Replace("\r", ""));
            File.SetUnixFileMode(copione, (UnixFileMode)448);
            string riga = Path.Combine(d, "riga");
            foreach (var g in new[] { "apt-get", "dnf", "zypper", "upgradepkg" }) Exe(Path.Combine(bin, g), $"echo \"{g} $*\" >'{riga}'; eval f=\\${{$#}}; cat \"$f\" >>'{riga}'");
            string pkexec = Path.Combine(bin, "pkexec");
            string sha = Updater.Sha256Of(pacchetto);
            using var finito = Process.Start(new ProcessStartInfo("/bin/true") { UseShellExecute = false })!;
            finito.WaitForExit();

            PackageOutcome Prova(string manager, string impronta)
            {
                File.Delete(riga);
                var psi = new ProcessStartInfo("/bin/sh") { UseShellExecute = false };
                psi.Environment["PATH"] = bin + ":" + Environment.GetEnvironmentVariable("PATH");
                foreach (var a in Updater.PackageInstallArgs(copione, finito.Id, false, cart, new Version(1, 0, 0), manager, nome, impronta)) psi.ArgumentList.Add(a);
                using var p = Process.Start(psi)!;
                Assert.True(p.WaitForExit(30000));
                return PackageOutcome.Parse(File.ReadAllText(Path.Combine(cart, "esito")))!;
            }

            Exe(pkexec, "[ \"$1\" = --disable-internal-agent ] || exit 99; shift; exec \"$@\"");
            foreach (var (m, inizio) in new[]
            {
                ("apt", "apt-get -y --no-remove -o DPkg::Lock::Timeout=120 install /var/tmp/ya-contest."), ("dnf", "dnf -y install /var/tmp/ya-contest."),
                ("zypper", "zypper --non-interactive install --allow-unsigned-rpm /var/tmp/ya-contest."), ("slackware", "upgradepkg /var/tmp/ya-contest."),
            })
            {
                Assert.Equal(0, Prova(m, sha).Code);
                Assert.StartsWith(inizio, File.ReadAllText(riga));
                Assert.EndsWith("/" + nome + "\npacchetto", File.ReadAllText(riga));
            }
            Assert.Equal(10, Prova("apt", new string('0', 64)).Code);   // file cambiato dopo il controllo del programma
            Assert.False(File.Exists(riga));
            Assert.Equal(12, Prova("rm", sha).Code);
            Exe(Path.Combine(bin, "apt-get"), "exit 100");   // gestore occupato o errore: il codice passa com'è
            Assert.Equal(100, Prova("apt", sha).Code);
            Exe(pkexec, "exit 126");   // annullato dall'utente
            Assert.Equal(126, Prova("dnf", sha).Code);
            Assert.False(File.Exists(riga));
            Exe(pkexec, "exit 127");   // niente finestra della password
            Assert.Equal(127, Prova("dnf", sha).Code);
            Assert.True(File.Exists(pacchetto));   // resta per il comando a mano
        }
        finally { Directory.Delete(d, true); }
    }

    [Fact]
    public void Altra_copia_aperta_dalla_stessa_cartella()
    {
        string qui = Path.Combine(Path.GetTempPath(), "YA"), altrove = Path.Combine(Path.GetTempPath(), "YA2");
        string e = OperatingSystem.IsWindows() ? ".exe" : "", main = Path.Combine(qui, "YA-CONTEST" + e), vhf = Path.Combine(qui, "YA-CONTEST-VHF" + e);
        string? Trova(params (int, string?)[] aperti) => Updater.OtherCopy(qui + Path.DirectorySeparatorChar, 7, aperti);
        Assert.Null(Trova());
        Assert.Null(Trova((7, main)));                                            // io stesso
        Assert.Equal("YA-CONTEST", Trova((7, main), (8, main)));
        Assert.Equal("YA-CONTEST-VHF", Trova((7, main), (9, vhf)));
        Assert.Equal("YA-CONTEST", Trova((9, vhf), (8, main)));                   // prima si nomina il programma
        Assert.Null(Trova((8, Path.Combine(altrove, "YA-CONTEST" + e))));         // un'altra installazione non c'entra
        Assert.Null(Trova((8, Path.Combine(qui, "sotto", "YA-CONTEST" + e))));
        Assert.Null(Trova((8, Path.Combine(qui, "YA-CONTEST-strumento" + e))));
        Assert.Null(Trova((8, null), (9, "")));                                   // percorso non leggibile: ignorato
        if (OperatingSystem.IsWindows()) Assert.Equal("YA-CONTEST", Trova((8, main.ToUpperInvariant())));
        Assert.Null(Updater.OtherCopy());                                         // dal vivo: qui gira il motore dei test
    }

    [Fact]
    public void Altra_copia_trovata_fra_i_processi_veri()
    {
        // un comando del sistema copiato col nome del programma: il programma vero non si avvia
        if (OperatingSystem.IsMacOS()) return;
        bool win = OperatingSystem.IsWindows();
        var d = Directory.CreateTempSubdirectory("ya-copia-").FullName;
        var exe = Path.Combine(d, win ? "YA-CONTEST-VHF.exe" : "YA-CONTEST-VHF");
        File.Copy(win ? Path.Combine(Environment.SystemDirectory, "PING.EXE") : "/bin/sleep", exe);
        using var p = Process.Start(new ProcessStartInfo(exe, win ? "-n 60 127.0.0.1" : "60") { UseShellExecute = false, CreateNoWindow = true })!;
        try
        {
            Assert.Contains(Updater.RunningCopies(), r => r.Pid == p.Id && r.Path != null);
            Assert.Equal("YA-CONTEST-VHF", Updater.OtherCopy(Path.GetDirectoryName(Updater.RunningCopies().First(r => r.Pid == p.Id).Path)!, Environment.ProcessId, Updater.RunningCopies()));
            Assert.Null(Updater.OtherCopy(Path.Combine(d, "altra"), Environment.ProcessId, Updater.RunningCopies()));
        }
        finally { p.Kill(); p.WaitForExit(); try { Directory.Delete(d, true); } catch { } }
    }

    [Fact]
    public void App_di_macOS_riconosciuta()
    {
        Assert.Equal("/Applications/YA-CONTEST.app", Updater.MacBundle("/Applications/YA-CONTEST.app/Contents/Resources/app/"));
        Assert.Null(Updater.MacBundle("/Users/a/YA-CONTEST-1.0-osx-arm64/"));
    }

    [Fact]
    public void Copione_che_sostituisce_AppImage_e_app()
    {
        var s = Updater.ReplaceScript(7, "/tmp/n", "/home/a/YA'C.AppImage", true, false);
        Assert.Contains("mv '/home/a/YA'\\''C.AppImage.nuovo' '/home/a/YA'\\''C.AppImage'", s);
        Assert.Contains("nohup '/home/a/YA'\\''C.AppImage'", s);
        Assert.Contains("open '/Applications/YA-CONTEST.app'", Updater.ReplaceScript(7, "/tmp/n", "/Applications/YA-CONTEST.app", true, true));
    }

    [Fact]
    public void Pacchetto_di_questo_sistema()
    {
        var s = Updater.AssetSuffix(InstallKind.Folder);
        if (OperatingSystem.IsLinux()) Assert.Equal("-linux-x64.tar.gz", s);
        if (OperatingSystem.IsWindows()) Assert.EndsWith(".zip", s);
        if (OperatingSystem.IsMacOS()) Assert.StartsWith("-osx-", s);
    }

    [Fact]
    public void Copione_del_setup_di_Windows()
    {
        var s = Updater.WindowsSetupScript(4242, @"C:\Temp\YA-CONTEST-0.4.1-win-x64-setup.exe", true);
        Assert.Contains("PID eq 4242", s);
        Assert.Contains("/VERYSILENT", s);
        Assert.Contains("/RIAVVIA=1", s);
        Assert.DoesNotContain("\r\r", s);
        Assert.All(s.Split("\r\n").SkipLast(1), l => Assert.DoesNotContain("\n", l));
    }

    [Fact]
    public void Copione_della_cartella_di_Windows_non_cancella_niente()
    {
        var s = Updater.SwapScript(true, 7, @"C:\t\nuovo", @"C:\YA\", "YA-CONTEST.exe", false);
        Assert.Contains(@"robocopy ""C:\t\nuovo"" ""C:\YA""", s);
        Assert.DoesNotContain("/MIR", s);
        Assert.DoesNotContain("/PURGE", s);
        Assert.DoesNotContain("start \"\"", s);
    }

    [Fact]
    public void Radice_del_pacchetto()
    {
        var d = Directory.CreateTempSubdirectory("ya-upd-").FullName;
        try
        {
            Directory.CreateDirectory(Path.Combine(d, "YA-CONTEST-0.4.1-linux-x64"));
            Assert.Equal(Path.Combine(d, "YA-CONTEST-0.4.1-linux-x64"), Updater.PackageRoot(d));
            File.WriteAllText(Path.Combine(d, "x.txt"), "");
            Assert.Equal(d, Updater.PackageRoot(d));
        }
        finally { Directory.Delete(d, true); }
    }

    [Fact]
    public void Copione_Unix_ricopia_e_lascia_i_file_dell_utente()
    {
        if (OperatingSystem.IsWindows()) return;
        var d = Directory.CreateTempSubdirectory("ya-swap-").FullName;
        try
        {
            string app = Path.Combine(d, "app con spazio"), nuovo = Path.Combine(d, "nuovo");
            Directory.CreateDirectory(Path.Combine(app, "profilo"));
            Directory.CreateDirectory(Path.Combine(nuovo, "data"));
            File.WriteAllText(Path.Combine(app, "YA-CONTEST"), "vecchio");
            File.WriteAllText(Path.Combine(app, "portable.txt"), "");
            File.WriteAllText(Path.Combine(app, "profilo", "impostazioni.json"), "{}");
            File.WriteAllText(Path.Combine(nuovo, "YA-CONTEST"), "nuovo");
            File.WriteAllText(Path.Combine(nuovo, "data", "cty.dat"), "x");
            // un processo già finito: il copione non aspetta
            using var p = Process.Start(new ProcessStartInfo("/bin/true") { UseShellExecute = false })!;
            p.WaitForExit();
            var sh = Path.Combine(d, "aggiorna.sh");
            File.WriteAllText(sh, Updater.SwapScript(false, p.Id, nuovo, app, "YA-CONTEST", false));
            var run = Process.Start(new ProcessStartInfo("/bin/sh", sh) { UseShellExecute = false })!;
            Assert.True(run.WaitForExit(20000));
            Assert.Equal(0, run.ExitCode);
            Assert.Equal("nuovo", File.ReadAllText(Path.Combine(app, "YA-CONTEST")));
            Assert.True(File.Exists(Path.Combine(app, "data", "cty.dat")));
            Assert.True(File.Exists(Path.Combine(app, "portable.txt")));
            Assert.True(File.Exists(Path.Combine(app, "profilo", "impostazioni.json")));
            Assert.False(Directory.Exists(nuovo));
            Assert.False(File.Exists(sh));
        }
        finally { Directory.Delete(d, true); }
    }
}
