// YA-CONTEST — GPL-3.0-or-later
// Test offline dei client QRZ.com: le risposte imitano gli esempi delle specifiche ufficiali
// (QRZ XML Interface Specification 1.34, QRZ Logbook API Developer Guide).
using System.Net;
using System.Net.Http;
using Xunit;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class QrzTests
{
    sealed class FakeHandler : HttpMessageHandler
    {
        readonly Func<Dictionary<string, string>, string> _respond;
        public List<Dictionary<string, string>> Requests { get; } = new();
        public List<string> UserAgents { get; } = new();
        public List<Uri?> Uris { get; } = new();
        public FakeHandler(Func<Dictionary<string, string>, string> respond) { _respond = respond; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(ct);
            var form = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var kv = p.Split('=', 2);
                form[WebUtility.UrlDecode(kv[0])] = kv.Length > 1 ? WebUtility.UrlDecode(kv[1]) : "";
            }
            Requests.Add(form);
            UserAgents.Add(request.Headers.UserAgent.ToString());
            Uris.Add(request.RequestUri);
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_respond(form)) };
        }
    }

    const string Ns = "xmlns=\"http://xmldata.qrz.com\"";

    static string LoginOk(string key = "2331uf894c4bd29f3923f3bacf02c532d7bd9", string subExp = "Wed Jan 1 12:34:03 2013") => $@"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" {Ns}>
  <Session>
    <Key>{key}</Key>
    <Count>123</Count>
    <SubExp>{subExp}</SubExp>
    <GMTime>Sun Aug 16 03:51:47 2012</GMTime>
  </Session>
</QRZDatabase>";

    static string Aa7bq(string key) => $@"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" {Ns}>
  <Callsign>
      <call>AA7BQ</call>
      <aliases>N6UFT,KJ6RK,DL/AA7BQ</aliases>
      <dxcc>291</dxcc>
      <fname>FRED L</fname>
      <name>LLOYD</name>
      <addr1>8711 E PINNACLE PEAK RD 193</addr1>
      <addr2>SCOTTSDALE</addr2>
      <state>AZ</state>
      <zip>85255</zip>
      <country>United States</country>
      <ccode>291</ccode>
      <lat>34.23456</lat>
      <lon>-112.34356</lon>
      <grid>DM32af</grid>
      <county>Maricopa</county>
      <fips>04013</fips>
      <land>USA</land>
      <p_call>KJ6RK</p_call>
      <class>E</class>
      <qslmgr>NONE</qslmgr>
      <email>flloyd@qrz.com</email>
      <url>https://www.qrz.com/db/aa7bq</url>
      <bio>3937/2003-11-04</bio>
      <image>https://files.qrz.com/q/aa7bq/aa7bq.jpg</image>
      <TimeZone>Mountain</TimeZone>
      <GMTOffset>-7</GMTOffset>
      <eqsl>Y</eqsl>
      <mqsl>Y</mqsl>
      <lotw>0</lotw>
      <cqzone>3</cqzone>
      <ituzone>2</ituzone>
      <iota>NA-001</iota>
      <geoloc>user</geoloc>
      <attn>c/o QRZ LLC</attn>
      <nickname>The Boss</nickname>
      <name_fmt>FRED ""The Boss"" LLOYD</name_fmt>
      <born>1953</born>
      <futurefield>ignored</futurefield>
  </Callsign>
  <Session>
      <Key>{key}</Key>
      <Count>124</Count>
      <SubExp>Wed Jan 1 12:34:03 2013</SubExp>
      <GMTime>Sun Nov 16 04:13:46 2012</GMTime>
  </Session>
</QRZDatabase>";

    static string NotFound(string key) => $@"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" {Ns}>
    <Session>
	<Error>Not found: g1srdd</Error>
	<Key>{key}</Key>
	<GMTime>Sun Nov 16 05:07:14 2003</GMTime>
    </Session>
</QRZDatabase>";

    const string SessionTimeout = @"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" xmlns=""http://xmldata.qrz.com"">
    <Session>
	<Error>Session Timeout</Error>
	<GMTime>Sun Nov 16 05:11:58 2003</GMTime>
    </Session>
</QRZDatabase>";

    static string SessionError(string err) => $@"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" {Ns}>
    <Session>
	<Error>{err}</Error>
	<GMTime>Sun Nov 16 05:11:58 2003</GMTime>
    </Session>
</QRZDatabase>";

    static QrzClient NewClient(FakeHandler h)
    {
        var c = new QrzClient(h) { MinInterval = TimeSpan.Zero };
        c.SetCredentials("xx1xxx", "abcdef");
        return c;
    }

    [Fact]
    public async Task Qrz_LoginAndLookup_ParsesAllFields()
    {
        var h = new FakeHandler(f => f.ContainsKey("username") ? LoginOk() : Aa7bq(f["s"]));
        using var c = NewClient(h);
        var r = await c.LookupAsync("aa7bq");
        Assert.NotNull(r);
        // login: username, password, agent con nome e versione del programma, POST su /xml/current/
        Assert.Equal("xx1xxx", h.Requests[0]["username"]);
        Assert.Equal("abcdef", h.Requests[0]["password"]);
        Assert.StartsWith("YA-CONTEST ", h.Requests[0]["agent"]);
        Assert.Equal("https://xmldata.qrz.com/xml/current/", h.Uris[0]!.ToString());
        Assert.Equal("2331uf894c4bd29f3923f3bacf02c532d7bd9", h.Requests[1]["s"]);
        Assert.Equal("AA7BQ", h.Requests[1]["callsign"]);
        Assert.True(c.IsSubscriber);
        Assert.Equal(124, c.LastSession!.Count);

        Assert.Equal("AA7BQ", r!.Call);
        Assert.Equal("FRED L", r.FirstName);
        Assert.Equal("LLOYD", r.LastName);
        Assert.Equal("FRED \"The Boss\" LLOYD", r.DisplayName);
        Assert.Equal("SCOTTSDALE", r.Addr2);
        Assert.Equal("AZ", r.State);
        Assert.Equal("Maricopa", r.County);
        Assert.Equal("United States", r.Country);
        Assert.Equal("USA", r.Land);
        Assert.Equal(291, r.Dxcc);
        Assert.Equal("DM32af", r.Grid);
        Assert.Equal(34.23456, r.Lat!.Value, 5);
        Assert.Equal(-112.34356, r.Lon!.Value, 5);
        Assert.Equal(3, r.CqZone);
        Assert.Equal(2, r.ItuZone);
        Assert.Equal("NA-001", r.Iota);
        Assert.Equal("flloyd@qrz.com", r.Email);
        Assert.Equal("NONE", r.QslManager);
        Assert.True(r.Eqsl);
        Assert.True(r.PaperQsl);
        Assert.False(r.Lotw);
        Assert.Equal("https://files.qrz.com/q/aa7bq/aa7bq.jpg", r.ImageUrl);
        Assert.Equal("https://www.qrz.com/db/aa7bq", r.BioUrl);
        Assert.Equal("c/o QRZ LLC", r.Attn);
        Assert.Equal("ignored", r.Fields["futurefield"]);   // nodi sconosciuti conservati senza errori
        Assert.False(r.IsLimited);
    }

    [Fact]
    public async Task Qrz_Cache_AvoidsSecondRequest_AndNotFoundReturnsNull()
    {
        var h = new FakeHandler(f => f.ContainsKey("username") ? LoginOk("K1") :
            f["callsign"] == "G1SRDD" ? NotFound(f["s"]) : Aa7bq(f["s"]));
        using var c = NewClient(h);
        Assert.NotNull(await c.LookupAsync("AA7BQ"));
        Assert.NotNull(await c.LookupAsync("aa7bq "));
        Assert.Null(await c.LookupAsync("g1srdd"));
        Assert.Null(await c.LookupAsync("G1SRDD"));
        Assert.Equal(3, h.Requests.Count);   // login + 1 ricerca trovata + 1 non trovata, il resto dalla cache
        Assert.Equal(1, h.Requests.Count(r => r.ContainsKey("username")));

        c.CacheDuration = TimeSpan.Zero;
        c.ClearCache();
        await c.LookupAsync("AA7BQ");
        await c.LookupAsync("AA7BQ");
        Assert.Equal(5, h.Requests.Count);   // cache scaduta subito → nuova richiesta, ma nessun nuovo login
    }

    [Fact]
    public async Task Qrz_SessionExpired_ReloginsOnceAndRetries()
    {
        int logins = 0;
        var h = new FakeHandler(f =>
        {
            if (f.ContainsKey("username")) { logins++; return LoginOk("KEY" + logins); }
            return f["s"] == "KEY1" ? SessionTimeout : Aa7bq(f["s"]);
        });
        using var c = NewClient(h);
        var r = await c.LookupAsync("AA7BQ");
        Assert.NotNull(r);
        Assert.Equal(2, logins);
        Assert.Equal("KEY2", h.Requests.Last()["s"]);
        Assert.True(c.IsLoggedIn);
    }

    [Fact]
    public async Task Qrz_WrongPassword_ThrowsAuth_AndDoesNotRetryUntilCredentialsChange()
    {
        var h = new FakeHandler(f => f["password"] == "good" ? LoginOk() : SessionError("Username/password incorrect"));
        using var c = NewClient(h);
        var ex = await Assert.ThrowsAsync<QrzException>(() => c.LookupAsync("AA7BQ"));
        Assert.Equal(QrzErrorKind.Auth, ex.Kind);
        Assert.Contains("incorrect", ex.Message);
        await Assert.ThrowsAsync<QrzException>(() => c.LookupAsync("IC8TEM"));
        Assert.Single(h.Requests);   // nessun secondo tentativo di login con la stessa password
        c.SetCredentials("xx1xxx", "good");
        var s = await c.LoginAsync();
        Assert.NotNull(s.Key);
    }

    [Fact]
    public async Task Qrz_ConnectionRefused_IsReported()
    {
        var h = new FakeHandler(_ => SessionError("Connection refused"));
        using var c = NewClient(h);
        var ex = await Assert.ThrowsAsync<QrzException>(() => c.LoginAsync());
        Assert.Equal(QrzErrorKind.ConnectionRefused, ex.Kind);
        Assert.Contains("24", ex.Message);
    }

    [Fact]
    public async Task Qrz_MissingCredentials_NoRequest()
    {
        var h = new FakeHandler(_ => LoginOk());
        using var c = new QrzClient(h) { MinInterval = TimeSpan.Zero };
        var ex = await Assert.ThrowsAsync<QrzException>(() => c.LookupAsync("AA7BQ"));
        Assert.Equal(QrzErrorKind.NotConfigured, ex.Kind);
        Assert.Empty(h.Requests);
    }

    [Fact]
    public async Task Qrz_NonSubscriber_GetsLimitedRecord()
    {
        const string limited = @"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"" xmlns=""http://xmldata.qrz.com"">
  <Callsign>
    <call>AA7BQ</call>
    <fname>FRED L</fname>
    <name>LLOYD</name>
    <addr2>SCOTTSDALE</addr2>
    <country>United States</country>
  </Callsign>
  <Session>
    <Key>NSKEY</Key>
    <Count>3</Count>
    <SubExp>non-subscriber</SubExp>
    <Message>A subscription is required to access the complete record.</Message>
    <GMTime>Sun Nov 16 04:13:46 2012</GMTime>
  </Session>
</QRZDatabase>";
        var h = new FakeHandler(f => f.ContainsKey("username") ? LoginOk("NSKEY", "non-subscriber") : limited);
        using var c = NewClient(h);
        var s = await c.LoginAsync();
        Assert.False(s.IsSubscriber);
        Assert.False(c.IsSubscriber);
        Assert.Contains("abbonamento", c.LastStatus);
        var r = await c.LookupAsync("AA7BQ");
        Assert.NotNull(r);
        Assert.True(r!.IsLimited);
        Assert.Contains("subscription", r.Message);
        Assert.Equal("", r.Grid);
        Assert.Null(r.Lat);
    }

    [Fact]
    public async Task Qrz_DxccLookup()
    {
        const string dxcc = @"<?xml version=""1.0"" ?>
<QRZDatabase version=""1.34"">
<DXCC>
<dxcc>291</dxcc>
<cc>US</cc>
<ccc>USA</ccc>
<name>United States</name>
<continent>NA</continent>
<ituzone>6</ituzone>
<cqzone>3</cqzone>
<timezone>-5</timezone>
<lat>37.788081</lat>
<lon>-97.470703</lon>
</DXCC>
<Session>
<Key>d0cf9d7b3b937ed5f5de28ddf5a0122d</Key>
<Count>12</Count>
<SubExp>Wed Jan 13 13:59:00 2013</SubExp>
<GMTime>Mon Oct 12 22:33:56 2012</GMTime>
</Session>
</QRZDatabase>";
        var h = new FakeHandler(f => f.ContainsKey("username") ? LoginOk() : dxcc);
        using var c = NewClient(h);
        var d = await c.LookupDxccAsync("291");
        Assert.NotNull(d);
        Assert.Equal(291, d!.Dxcc);
        Assert.Equal("NA", d.Continent);
        Assert.Equal(3, d.CqZone);
        Assert.Equal("291", h.Requests.Last()["dxcc"]);
    }

    [Fact]
    public async Task Qrz_RateLimit_SpacesRequests()
    {
        var h = new FakeHandler(f => f.ContainsKey("username") ? LoginOk() : Aa7bq(f["s"]));
        using var c = new QrzClient(h) { MinInterval = TimeSpan.FromMilliseconds(150) };
        c.SetCredentials("xx1xxx", "abcdef");
        var sw = System.Diagnostics.Stopwatch.StartNew();
        await Task.WhenAll(c.LookupAsync("AA7BQ"), c.LookupAsync("K1ABC"), c.LookupAsync("W1AW"));
        // login + 3 ricerche = 4 richieste → almeno 3 intervalli
        Assert.Equal(4, h.Requests.Count);
        Assert.True(sw.ElapsedMilliseconds >= 400, $"troppo veloce: {sw.ElapsedMilliseconds} ms");
    }

    // ---------- Logbook API ----------

    static StationInfo Me => new() { Call = "IC8TEM", Locator = "JN70FQ" };

    static Qso Q(string call, int min = 0) => new()
    {
        Call = call, TimeUtc = new DateTime(2014, 1, 21, 3, 46, 0, DateTimeKind.Utc).AddMinutes(min), Band = "80", FreqKHz = 3750,
        Mode = Mode.SSB, SentRst = "59", RcvdRst = "59",
    };

    [Fact]
    public void Logbook_ParseResponses()
    {
        var ok = QrzLogbookClient.ParseResponse("RESULT=OK&LOGIDS=130877825&COUNT=1");
        Assert.Equal(QrzLogbookStatus.Ok, ok.Status);
        Assert.Equal("130877825", ok.LogIds);
        Assert.Equal(1, ok.Count);
        Assert.Equal(QrzLogbookStatus.Ok, QrzLogbookClient.ParseResponse("RESULT=REPLACE&LOGID=130877825&COUNT=1").Status);
        var dup = QrzLogbookClient.ParseResponse("RESULT=FAIL&REASON=Unable to add QSO to database: duplicate&EXTENDED=");
        Assert.Equal(QrzLogbookStatus.Duplicate, dup.Status);
        Assert.True(dup.IsSuccess);
        Assert.Equal(QrzLogbookStatus.Auth, QrzLogbookClient.ParseResponse("RESULT=AUTH").Status);
        Assert.Equal(QrzLogbookStatus.Auth, QrzLogbookClient.ParseResponse("RESULT=FAIL&REASON=invalid api key").Status);
        var fail = QrzLogbookClient.ParseResponse("RESULT=FAIL&REASON=date out of range&COUNT=0");
        Assert.Equal(QrzLogbookStatus.Fail, fail.Status);
        Assert.Equal("date out of range", fail.Reason);
        var st = QrzLogbookClient.ParseResponse("RESULT=OK&DATA=BOOKID=123&CALLSIGN=IC8TEM&COUNT=456&CONFIRMED=78");
        Assert.Equal(QrzLogbookStatus.Ok, st.Status);
        Assert.Equal("123", st.Data["BOOKID"]);
        Assert.Equal("IC8TEM", st.Data["CALLSIGN"]);
        Assert.Equal("78", st.Data["CONFIRMED"]);
        Assert.Equal(QrzLogbookStatus.Network, QrzLogbookClient.ParseResponse("<html>error</html>").Status);
    }

    [Fact]
    public async Task Logbook_Insert_SendsKeyActionAdif_AndUserAgent()
    {
        var h = new FakeHandler(_ => "RESULT=OK&LOGID=130877825&COUNT=1");
        using var lb = new QrzLogbookClient(h) { ApiKey = "ABCD-0A0B-1C1D-2E2F" };
        var r = await lb.InsertAsync(Me, Q("XX1X"));
        Assert.Equal(QrzLogbookStatus.Ok, r.Status);
        Assert.Equal("130877825", r.LogId);
        var f = h.Requests.Single();
        Assert.Equal("ABCD-0A0B-1C1D-2E2F", f["KEY"]);
        Assert.Equal("INSERT", f["ACTION"]);
        Assert.False(f.ContainsKey("OPTION"));
        var adif = f["ADIF"];
        Assert.DoesNotContain("<EOH>", adif);
        Assert.Contains("<CALL:4>XX1X", adif);
        Assert.Contains("<QSO_DATE:8>20140121", adif);
        Assert.Contains("<TIME_ON:6>034600", adif);
        Assert.Contains("<BAND:3>80m", adif);
        Assert.Contains("<MODE:3>SSB", adif);
        Assert.Contains("<STATION_CALLSIGN:6>IC8TEM", adif);
        Assert.EndsWith("<EOR>", adif);
        Assert.StartsWith("YA-CONTEST/", h.UserAgents.Single());
        Assert.Equal("https://logbook.qrz.com/api", h.Uris.Single()!.ToString());
    }

    [Fact]
    public async Task Logbook_Status_AndMissingKey()
    {
        var h = new FakeHandler(_ => "RESULT=OK&DATA=BOOKID=99&CALLSIGN=IC8TEM&COUNT=10");
        using var lb = new QrzLogbookClient(h);
        var none = await lb.StatusAsync();
        Assert.Equal(QrzLogbookStatus.Auth, none.Status);
        Assert.Empty(h.Requests);
        lb.ApiKey = "ABCD-0A0B-1C1D-2E2F";
        var st = await lb.StatusAsync();
        Assert.Equal(QrzLogbookStatus.Ok, st.Status);
        Assert.Equal("STATUS", h.Requests.Single()["ACTION"]);
        Assert.Equal("99", st.Data["BOOKID"]);
    }

    [Fact]
    public async Task Logbook_Upload_DuplicatesCountAsSuccess_FailuresListed()
    {
        var h = new FakeHandler(f =>
        {
            var a = f["ADIF"];
            if (a.Contains("<CALL:5>DUP1A")) return "RESULT=FAIL&REASON=Unable to add QSO to database: duplicate";
            if (a.Contains("<CALL:5>BAD1A")) return "RESULT=FAIL&REASON=date out of range";
            return "RESULT=OK&LOGID=1&COUNT=1";
        });
        using var lb = new QrzLogbookClient(h) { ApiKey = "ABCD-0A0B-1C1D-2E2F", UploadDelay = TimeSpan.Zero };
        var reports = new List<QrzUploadProgress>();
        var sum = await lb.UploadAsync(Me, new[] { Q("OK1AA"), Q("DUP1A", 1), Q("BAD1A", 2), Q("OK2BB", 3) }, new SyncProgress(reports));
        Assert.False(sum.Aborted);
        Assert.Equal(4, sum.Total);
        Assert.Equal(2, sum.Inserted);
        Assert.Equal(1, sum.Duplicates);
        Assert.Single(sum.Failed);
        Assert.Equal("BAD1A", sum.Failed[0].Qso.Call);
        Assert.Equal("date out of range", sum.Failed[0].Reason);
        Assert.Equal(4, reports.Count);
        Assert.Equal(4, reports.Last().Done);
        Assert.Equal(4, h.Requests.Count);
    }

    [Fact]
    public async Task Logbook_Upload_StopsOnAuth()
    {
        var h = new FakeHandler(_ => "RESULT=AUTH");
        using var lb = new QrzLogbookClient(h) { ApiKey = "WRONG-KEY", UploadDelay = TimeSpan.Zero };
        var sum = await lb.UploadAsync(Me, new[] { Q("OK1AA"), Q("OK2BB", 1), Q("OK3CC", 2) });
        Assert.True(sum.Aborted);
        Assert.Single(h.Requests);
        Assert.Equal(2, sum.NotSent);
        Assert.Contains("Chiave", sum.AbortReason);
        Assert.Equal(0, sum.Inserted);
    }

    sealed class SyncProgress : IProgress<QrzUploadProgress>
    {
        readonly List<QrzUploadProgress> _l;
        public SyncProgress(List<QrzUploadProgress> l) { _l = l; }
        public void Report(QrzUploadProgress value) => _l.Add(value);
    }

    // ---------- etichette QSL ----------

    [Fact]
    public void QslLabel_CsvAndSvg()
    {
        var qsos = new List<Qso> { Q("DL1ABC"), Q("DL1ABC", 5), Q("DL1ABC", 6), Q("K1XX", 2) };
        qsos[0].Band = "40"; qsos.Add(new Qso { Call = "DL1ABC", IsDupe = true, TimeUtc = qsos[0].TimeUtc });
        var o = new QslLabelOptions { QsosPerLabel = 2, Managers = new Dictionary<string, string> { ["K1XX"] = "w1aw", ["DL1ABC"] = "NONE" } };
        var labels = QslLabelWriter.Build(qsos, o);
        Assert.Equal(3, labels.Count);   // DL1ABC: 3 QSO validi → 2 etichette; K1XX: 1
        Assert.Equal("", labels[0].Via);
        Assert.Equal("W1AW", labels[2].Via);
        var csv = QslLabelWriter.WriteCsv(qsos, o).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("CALL,VIA,QSL,DATE_1,UTC_1,BAND_1,MODE_1,RST_1,DATE_2,UTC_2,BAND_2,MODE_2,RST_2", csv[0]);
        Assert.Equal("DL1ABC,,PSE QSL,2014-01-21,0346,40m,SSB,59,2014-01-21,0351,80m,SSB,59", csv[1]);
        Assert.Equal("K1XX,W1AW,PSE QSL,2014-01-21,0348,80m,SSB,59,,,,,", csv[3]);
        var svg = QslLabelWriter.WriteSvgCard(Me, labels[2], o);
        Assert.Contains("<svg", svg);
        Assert.Contains("IC8TEM", svg);
        Assert.Contains("K1XX", svg);
        Assert.Contains("via W1AW", svg);
        Assert.Contains("PSE QSL", svg);
        System.Xml.Linq.XDocument.Parse(svg);   // XML ben formato
    }
}
