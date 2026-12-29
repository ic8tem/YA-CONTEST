// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.Http;
using Xunit;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class RulesWatcherTests
{
    sealed class Fake : HttpMessageHandler
    {
        public Dictionary<string, string> Pages = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            var u = r.RequestUri!.ToString();
            return Task.FromResult(Pages.TryGetValue(u, out var p)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(p, System.Text.Encoding.UTF8, "text/html") }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    [Fact]
    public async Task Rileva_SoloICambiVeri()
    {
        var f = new Fake();
        f.Pages["https://a.example/rules"] = "<html><script>var t=1</script><p>Points: 1 per QSO</p></html>";
        f.Pages["https://b.example/rules"] = "<p>Multipliers: DXCC</p>";
        var w = new RulesWatcher(f) { Pause = TimeSpan.Zero };
        var store = new RulesWatcher.Store();
        var list = new[] { ("A", "Contest A", "https://a.example/rules"), ("B", "Contest B", "https://b.example/rules"), ("C", "Contest C", "https://c.example/rules") };
        var r1 = await w.CheckAsync(list, store);
        Assert.Equal(new[] { "nuovo", "nuovo", "errore" }, r1.Select(x => x.Status));
        // cambia solo lo script (orologio, contatori): non conta
        f.Pages["https://a.example/rules"] = "<html><script>var t=2</script><p>Points:  1 per QSO</p></html>";
        // cambia il regolamento
        f.Pages["https://b.example/rules"] = "<p>Multipliers: DXCC and CQ zones</p>";
        var r2 = await w.CheckAsync(list, store);
        Assert.Equal("uguale", r2.Single(x => x.ContestId == "A").Status);
        Assert.Equal("cambiato", r2.Single(x => x.ContestId == "B").Status);
        Assert.Single(store.LastChanged);
    }
}
