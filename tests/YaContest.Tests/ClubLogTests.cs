// YA-CONTEST — GPL-3.0-or-later
// Client Club Log con un server finto (nessuna rete).
using System.Net;
using System.Net.Http;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class ClubLogTests
{
    sealed class Fake : HttpMessageHandler
    {
        public readonly List<(string Url, string Body)> Calls = new();
        public Func<HttpRequestMessage, (HttpStatusCode, string)> Reply = _ => (HttpStatusCode.OK, "OK");
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            var body = r.Content == null ? "" : await r.Content.ReadAsStringAsync(ct);
            Calls.Add((r.RequestUri!.ToString(), body));
            var (code, text) = Reply(r);
            return new HttpResponseMessage(code) { Content = new StringContent(text) };
        }
    }

    static ClubLogClient Client(Fake f) => new(f) { Email = "op@example.org", Password = "pw", Callsign = "IC8TEM/P", ApiKey = "KEY" };
    static Qso Q => new() { Call = "JA1ABC", Band = "20", Mode = Mode.CW, FreqKHz = 14025, TimeUtc = new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc), SentRst = "599", RcvdRst = "599" };

    [Fact]
    public void Coda_EsceSoloQuelloCheEPartito()
    {
        Qso a = Q, b = Q, c = Q; var q = new SendQueue<(Qso Q, string? Log)>(); foreach (var x in new[] { a, b, c }) q.Enqueue((x, null));
        Assert.True(q.TryPeek(out var first)); Assert.Same(a, first.Q);
        // mentre parte il primo, l'invio di tutto il log ha mandato lui e il terzo: il secondo è di un altro log e resta
        var sent = new HashSet<Qso>(new[] { a, c }, ReferenceEqualityComparer.Instance); q.RemoveWhere(x => sent.Contains(x.Q));
        q.Remove(first); Assert.True(q.TryPeek(out var left)); Assert.Same(b, left.Q);
        q.Remove(left); Assert.False(q.TryPeek(out _));
    }

    [Fact]
    public async Task LogIntero_NelLogDelContestAperto_SenzaCambiareLaStazioneNeiQso()
    {
        var f = new Fake { Reply = _ => (HttpStatusCode.OK, "OK") }; var me = new StationInfo { Call = "IC8TEM" };
        Assert.Equal(ClubLogStatus.Ok, (await Client(f).UploadLogAsync(new[] { Q }, me, default, "IC8AAA", sign: false)).Status);
        var body = f.Calls.Single().Item2; Assert.Contains("IC8AAA.adi", body); Assert.DoesNotContain("IC8TEM/P", body); Assert.Contains("<STATION_CALLSIGN:6>IC8TEM", body);
    }

    [Theory]
    [InlineData("OK")]
    [InlineData("Dupe")]
    [InlineData("Updated QSO")]
    public async Task Realtime_Accettato(string reply)
    {
        var f = new Fake { Reply = _ => (HttpStatusCode.OK, reply) };
        var r = await Client(f).UploadQsoAsync(Q, new StationInfo { Call = "IC8TEM/P" });
        Assert.Equal(ClubLogStatus.Ok, r.Status);
        var (url, body) = Assert.Single(f.Calls);
        Assert.EndsWith("/realtime.php", url);
        Assert.Contains("callsign=IC8TEM%2FP", body);
        Assert.Contains("api=KEY", body);
        Assert.Contains("JA1ABC", Uri.UnescapeDataString(body.Replace('+', ' ')));
    }

    [Fact]
    public async Task AccessoRifiutato_FermaGliInvii()
    {
        var f = new Fake { Reply = _ => (HttpStatusCode.Forbidden, "Login rejected") };
        var c = Client(f);
        Assert.Equal(ClubLogStatus.Rejected, (await c.UploadQsoAsync(Q, new StationInfo())).Status);
        Assert.True(c.Blocked);
        Assert.Equal(ClubLogStatus.Rejected, (await c.UploadQsoAsync(Q, new StationInfo())).Status);
        Assert.Single(f.Calls);   // il secondo non parte: Club Log blocca chi insiste con credenziali sbagliate
        c.Reset();
        Assert.False(c.Blocked);
    }

    [Fact]
    public async Task ErroreServer_SiRiprova()
    {
        var f = new Fake { Reply = _ => (HttpStatusCode.InternalServerError, "Internal error") };
        var c = Client(f);
        Assert.Equal(ClubLogStatus.Error, (await c.UploadQsoAsync(Q, new StationInfo())).Status);
        Assert.False(c.Blocked);
    }

    [Fact]
    public async Task NonConfigurato_NessunInvio()
    {
        var f = new Fake();
        var c = new ClubLogClient(f) { Email = "op@example.org" };
        Assert.Equal(ClubLogStatus.Error, (await c.UploadQsoAsync(Q, new StationInfo())).Status);
        Assert.Empty(f.Calls);
    }

    [Fact]
    public async Task Putlogs_FileAdif()
    {
        var f = new Fake();
        var r = await Client(f).UploadLogAsync(new[] { Q, Q }, new StationInfo { Call = "IC8TEM/P" });
        Assert.Equal(ClubLogStatus.Ok, r.Status);
        var (url, body) = Assert.Single(f.Calls);
        Assert.EndsWith("/putlogs.php", url);
        Assert.Contains("name=file", body);
        Assert.Contains("<CALL:6>JA1ABC", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Dxcc_AllaData()
    {
        var f = new Fake { Reply = _ => (HttpStatusCode.OK, "{\"DXCC\":339,\"Name\":\"JAPAN\",\"Continent\":\"AS\",\"CQZ\":25,\"Lat\":35.7,\"Lon\":139.8}") };
        var d = await Client(f).LookupDxccAsync("ja1abc", new DateTime(2026, 12, 20, 10, 5, 0, DateTimeKind.Utc));
        Assert.NotNull(d);
        Assert.Equal(339, d!.Dxcc); Assert.Equal("AS", d.Continent); Assert.Equal(25, d.CqZone);
        Assert.Contains("call=JA1ABC", f.Calls[0].Url);
        Assert.Contains("year=2026&month=12&day=20&hour=10&minute=05", f.Calls[0].Url);
    }

    [Fact]
    public void TabellaDxcc()
    {
        var c = ClubLogClient.ParseChart("{\"339\":{\"20\":1,\"40\":3},\"248\":{\"10\":2}}");
        Assert.Equal(2, c.Count);
        Assert.Contains("40", c[339]);
        Assert.DoesNotContain("15", c[248]);
    }
}
