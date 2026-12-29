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
