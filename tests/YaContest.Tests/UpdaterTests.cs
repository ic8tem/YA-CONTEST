// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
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
