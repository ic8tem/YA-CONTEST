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
        public Dictionary<string, (HttpStatusCode Code, string? To)> Other = new();
        public List<string> Asked = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            var u = r.RequestUri!.ToString(); Asked.Add(u);
            if (Other.TryGetValue(u, out var o)) { var x = new HttpResponseMessage(o.Code); if (o.To != null) x.Headers.Location = new Uri(o.To, UriKind.RelativeOrAbsolute); return Task.FromResult(x); }
            return Task.FromResult(Pages.TryGetValue(u, out var p)
                ? new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(p.Replace("@", Asked.Count.ToString()), System.Text.Encoding.UTF8, "text/html") }
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    static RulesWatcher Watcher(Fake f) => new(f) { Pause = TimeSpan.Zero, MaxPause = TimeSpan.Zero };
    static (string, string, string) C(string id, string url) => (id, "Contest " + id, url);

    [Fact]
    public async Task Rileva_SoloICambiVeri()
    {
        var f = new Fake();
        f.Pages["https://a.example/rules"] = "<html><script>var t=1</script><p>Points: 1 per QSO</p></html>";
        f.Pages["https://b.example/rules"] = "<p>Multipliers: DXCC</p>";
        var w = Watcher(f);
        var store = new RulesWatcher.Store();
        var list = new[] { C("A", "https://a.example/rules"), C("B", "https://b.example/rules"), C("C", "https://c.example/rules") };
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

    [Fact]
    public async Task Una_pagina_diversa_a_ogni_lettura_non_e_un_regolamento_cambiato()
    {
        var f = new Fake(); f.Pages["https://a.example/r"] = "<p>Visitatore numero @</p>";
        var store = new RulesWatcher.Store(); var list = new[] { C("A", "https://a.example/r") };
        await Watcher(f).CheckAsync(list, store);
        Assert.Equal("variabile", (await Watcher(f).CheckAsync(list, store)).Single().Status);
        Assert.Empty(store.LastChanged);
    }

    [Fact]
    public async Task Rispetta_robots_txt_e_non_legge_i_siti_esclusi()
    {
        var f = new Fake();
        f.Pages["https://no.example/robots.txt"] = "User-agent: *\nDisallow: /privato/";
        f.Pages["https://no.example/privato/r"] = "x"; f.Pages["https://no.example/libero"] = "x"; f.Pages["https://guasto.example/r"] = "x"; f.Pages["https://www.ari.it/r"] = "x";
        f.Other["https://guasto.example/robots.txt"] = (HttpStatusCode.ServiceUnavailable, null);
        f.Other["https://salta.example/r"] = (HttpStatusCode.Found, "https://www.ari.it/r");
        f.Other["https://gira.example/r"] = (HttpStatusCode.MovedPermanently, "https://no.example/privato/r");
        f.Other["https://buono.example/r"] = (HttpStatusCode.MovedPermanently, "/nuovo"); f.Pages["https://buono.example/nuovo"] = "x";
        var r = await Watcher(f).CheckAsync(new[] { C("A", "https://no.example/privato/r"), C("B", "https://no.example/libero"), C("C", "https://guasto.example/r"), C("D", "http://www.ari.it/x"),
            C("E", "https://salta.example/r"), C("F", "https://gira.example/r"), C("G", "https://buono.example/r") }, new());
        Assert.Equal(new[] { "vietato", "nuovo", "errore", "escluso", "escluso", "vietato", "nuovo" }, r.Select(x => x.Status));
        Assert.DoesNotContain(f.Asked, u => u.Contains("www.ari.it") || u.Contains("/privato/") || u == "https://guasto.example/r");
        Assert.Single(f.Asked, u => u == "https://no.example/robots.txt");   // una volta per sito
    }

    [Fact]
    public void Robots_txt()
    {
        var all = RobotsTxt.Parse("User-agent: altro\nDisallow: /\n\nUser-agent: *\nDisallow: /a\nAllow: /a/b\nDisallow: /*.pdf$\nCrawl-delay: 2.5 # secondi\nDisallow:\n", "YA-CONTEST");
        Assert.Equal(2.5, all.CrawlDelay);
        Assert.False(all.Allows("/a/c")); Assert.True(all.Allows("/a/b/c")); Assert.True(all.Allows("/")); Assert.False(all.Allows("/x/r.pdf")); Assert.True(all.Allows("/x/r.pdf?v=2"));
        var mine = RobotsTxt.Parse("\uFEFFUser-Agent: *\r\nDisallow: /\r\nUser-agent: uno\r\nUser-agent: ya-contest/1.0\r\nDisallow: /no\r\n", "YA-CONTEST");
        Assert.True(mine.Allows("/si")); Assert.False(mine.Allows("/no"));
        Assert.True(RobotsTxt.Parse("<html>pagina qualunque</html>", "YA-CONTEST").Allows("/"));
    }

    [Fact]
    public void Un_regolamento_resta_da_riguardare_finche_non_si_corregge_la_definizione()
    {
        var s = new RulesWatcher.Store { LastChanged = { new("A", "Contest A", "u", "cambiato"), new("B", "Contest B", "u", "cambiato") } };
        var defs = new Dictionary<string, string> { ["A"] = "1", ["B"] = "1" };
        var t = new DateTime(2027, 1, 3, 0, 0, 0, DateTimeKind.Utc);
        s.Update(defs, t); Assert.Equal(2, s.Review.Count);
        s.LastChanged = new();
        s.Update(defs, t.AddMonths(1)); Assert.Equal(2, s.Review.Count);   // un mese dopo, nessuno ci ha messo mano
        defs["A"] = "2";
        s.Update(defs, t.AddMonths(2)); Assert.Equal("B", Assert.Single(s.Review).ContestId);
        defs.Remove("B");
        s.Update(defs, t.AddMonths(3)); Assert.Empty(s.Review);
    }
}
