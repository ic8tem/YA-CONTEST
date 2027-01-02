// YA-CONTEST — GPL-3.0-or-later
using System.Security.Authentication;
using System.Text.RegularExpressions;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class HttpsTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    [Theory]
    [InlineData("6.1.7601", true)]      // Windows 7 SP1
    [InlineData("6.2.9200", true)]      // 8
    [InlineData("6.3.9600", false)]     // 8.1
    [InlineData("10.0.19045", false)]
    [InlineData(null, false)]           // Linux, macOS
    public void TLS_1_2_si_chiede_solo_dove_il_sistema_propone_il_vecchio(string? windows, bool chiesto) =>
        Assert.Equal(chiesto ? SslProtocols.Tls12 : SslProtocols.None, Https.Protocols(windows == null ? null : new Version(windows)));

    [Fact]
    public void Tempo_massimo()
    {
        using var a = Https.Client(); using var b = Https.Client(TimeSpan.FromSeconds(20), redirect: false);
        Assert.Equal((TimeSpan.FromSeconds(100), TimeSpan.FromSeconds(20)), (a.Timeout, b.Timeout));
    }

    /// <summary>Un HttpClient creato altrove su Windows 7 non si collegherebbe. Quelli con un gestore ricevuto da fuori (le prove) vanno bene.</summary>
    [Fact]
    public void Tutti_i_collegamenti_passano_da_qui()
    {
        var fuori = Directory.GetFiles(Path.Combine(Root(), "src"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar) && Path.GetFileName(f) != "Https.cs")
            .SelectMany(f => File.ReadLines(f).Where(l => Regex.IsMatch(l, @"new HttpClient\s*(\(\s*\)|\{|$)|new (HttpClientHandler|SocketsHttpHandler)|HttpClient \w+ = new\(")).Select(l => Path.GetFileName(f) + ": " + l.Trim()));
        Assert.Empty(fuori);
    }
}
