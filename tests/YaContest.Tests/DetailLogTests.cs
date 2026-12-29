// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Diag;

namespace YaContest.Tests;

public sealed class DetailLogTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-registro-" + Guid.NewGuid().ToString("N"));
    string F => Path.Combine(_dir, "dettaglio.log");
    public void Dispose() { try { Directory.Delete(_dir, true); } catch { } }
    string Text(DetailLog l) { l.Flush(); return File.Exists(F) ? File.ReadAllText(F) : ""; }

    [Fact]
    public void Off_WritesNothing_NotEvenTheFolder()
    {
        using var l = new DetailLog(F);
        l.Write(LogTopic.Radio, "CAT", "TX 01"); l.Flush();
        Assert.False(Directory.Exists(_dir));
    }

    [Fact]
    public void OnlyChosenTopics()
    {
        using var l = new DetailLog(F) { Topics = LogTopic.Radio };
        l.Write(LogTopic.Radio, "CAT", "si vede"); l.Write(LogTopic.Net, "Cluster", "non si vede");
        var t = Text(l);
        Assert.Contains("[radio] CAT: si vede", t); Assert.DoesNotContain("Cluster", t);
    }

    [Fact]
    public void Secrets_Mail_And_ExactLocator_NeverWritten()
    {
        using var l = new DetailLog(F) { Topics = LogTopic.All };
        l.SetPrivate(new[] { "Segreta99", "", null, "ab" }, new[] { "AA00AA11BB" });
        l.Write(LogTopic.Net, "x", "login Segreta99 da op@example.org loc aa00aa11bb url?key=XYZ123&a=1 password: pippo tab");
        var t = Text(l);
        foreach (var no in new[] { "Segreta99", "example.org", "11bb", "11BB", "XYZ123", "pippo" }) Assert.DoesNotContain(no, t);
        Assert.Contains("AA00AA", t); Assert.Contains("a=1", t); Assert.Contains("tab", t);   // «ab» è troppo corto per essere tolto
    }

    [Fact]
    public void Secret_AcrossTheCut_IsRemovedFirst()
    {
        using var l = new DetailLog(F) { Topics = LogTopic.All };
        l.SetPrivate(new[] { "SuperSegreta" }, Array.Empty<string>());
        l.Write(LogTopic.Net, "x", new string('a', DetailLog.MaxLine - 5) + "SuperSegreta");
        Assert.DoesNotContain("Super", Text(l));
    }

    [Fact]
    public void RepeatedPolling_IsCounted_OthersAlwaysWritten()
    {
        using var l = new DetailLog(F) { Topics = LogTopic.All };
        var tap = l.Tap(LogTopic.Radio, "CAT");
        for (int i = 0; i < 100; i++) tap("TX FE FE 94 E0 03 FD");
        tap("RX altro");
        for (int i = 0; i < 3; i++) l.Write(LogTopic.Radio, "PTT", "acceso");
        var lines = Text(l).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(1 + 1 + 3, lines.Length);
    }

    [Fact]
    public void IcomScope_IsOnlyCounted()
    {
        Assert.True(DetailLog.IsScopeFrame("RX FE FE E0 94 27 00 00 01 11"));
        Assert.True(DetailLog.IsScopeFrame("RX FE FE E0 94 03 00 FD FE FE E0 94 27 00 00"));
        Assert.False(DetailLog.IsScopeFrame("RX FE FE E0 94 03 00 27 00 FD"));
        Assert.False(DetailLog.IsScopeFrame("TX FE FE 94 E0 27 00 FD"));
        Assert.False(DetailLog.IsScopeFrame("RX FE FE"));
    }

    [Fact]
    public void Files_StayWithinTheLimit()
    {
        using var l = new DetailLog(F, maxBytes: 5_000, files: 3) { Topics = LogTopic.All };
        for (int i = 0; i < 40; i++) { for (int k = 0; k < 10; k++) l.Write(LogTopic.Contest, "x", $"riga {i}-{k} " + new string('z', 60)); l.Flush(); }
        var f = Directory.GetFiles(_dir);
        Assert.Equal(3, f.Length);
        Assert.All(f, x => Assert.True(new FileInfo(x).Length <= 5_000, x));
        Assert.Contains("riga 39-9", File.ReadAllText(F));
        l.Clear(); Assert.Empty(Directory.GetFiles(_dir));
    }

    [Fact]
    public void ManyThreads_NothingLost_AndCallerNeverWaitsForTheDisk()
    {
        using var l = new DetailLog(F) { Topics = LogTopic.All };
        Parallel.For(0, 8, t => { for (int i = 0; i < 1000; i++) l.Write(LogTopic.Audio, "t" + t, "n" + i); });
        l.Flush();
        Assert.Equal(8000, File.ReadAllLines(F).Length);
    }

    [Fact]
    public void UnwritableFolder_DoesNotThrow()
    {
        Directory.CreateDirectory(_dir); File.WriteAllText(Path.Combine(_dir, "occupato"), "");
        using var l = new DetailLog(Path.Combine(_dir, "occupato", "dettaglio.log")) { Topics = LogTopic.All };
        l.Write(LogTopic.Contest, "x", "y"); l.Flush();
    }

    [Fact]
    public void Scrub_HidesTheUserFolder()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (home.Length <= 3) return;
        using var d = new DetailLog(Path.Combine(Path.GetTempPath(), "ya-mai-scritto.log"));
        Assert.Equal("cartella ~" + Path.DirectorySeparatorChar + "x", d.Scrub("cartella " + home + Path.DirectorySeparatorChar + "x"));
        var json = System.Text.Json.JsonSerializer.Serialize(home + Path.DirectorySeparatorChar + "x");
        Assert.StartsWith("\"~", d.Scrub(json));
    }

    [Theory]
    [InlineData("RemoteKey", true)] [InlineData("QrzLogbookKey", true)] [InlineData("ClubLogApiKey", true)] [InlineData("AirplanesLiveKey", true)]
    [InlineData("RigLanUser", true)] [InlineData("RigLanPassword", true)] [InlineData("MultiOpSecret", true)] [InlineData("OpenSkyClientId", true)]
    [InlineData("Email", true)] [InlineData("Address", true)] [InlineData("RemoteHost", true)]
    [InlineData("CwKeyer", false)] [InlineData("UserSort", false)] [InlineData("RigPort", false)] [InlineData("Call", false)]
    public void PrivateNames(string name, bool secret) => Assert.Equal(secret, DetailLog.IsPrivateName(name));

    [Fact]
    public void UserEqualToTheCallsign_DoesNotEraseTheCallsign()
    {
        var (sec, _) = DetailLog.FindPrivate("""{"QrzUser":"IK0XYZ","RigLanUser":"mario.rossi","RemoteKey":"QUJDREVGR0g="}""");
        Assert.Equal(new[] { "mario.rossi", "QUJDREVGR0g=" }, sec);
    }

    [Fact]
    public void Settings_GiveEverythingThatMustStayPrivate()
    {
        var (sec, loc) = DetailLog.FindPrivate("""{"RigLanPassword":"radio-segreta","QrzLogbookKey":"ABCD-1234","RemoteHost":"stazione.example.org","GeneralLocator":"AA00AA11","Station":{"Email":"op@example.org","Call":"IK0XYZ"},"Servizi":[{"Token":"t-0-k"}],"RigBaud":19200}""");
        Assert.Equal(new[] { "radio-segreta", "ABCD-1234", "stazione.example.org", "op@example.org", "t-0-k" }, sec);
        Assert.Equal(new[] { "AA00AA11" }, loc);
    }
}
