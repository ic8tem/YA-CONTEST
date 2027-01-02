// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.Tests;

public class NetTests
{
    // ---------- WSJT-X ----------

    static T RoundTrip<T>(T m) where T : WsjtxMessage
    {
        var bytes = WsjtxCodec.Encode(m);
        Assert.Equal(new byte[] { 0xad, 0xbc, 0xcb, 0xda }, bytes.Take(4).ToArray());
        var back = WsjtxCodec.Decode(bytes);
        Assert.NotNull(back);
        Assert.IsType<T>(back);
        return (T)back!;
    }

    [Fact]
    public void Wsjtx_Heartbeat()
    {
        var h = RoundTrip(new WsjtxHeartbeat("NBMODES-IC8TEM", 3, "2.7.0", "abc"));
        Assert.Equal("NBMODES-IC8TEM", h.Id); Assert.Equal(3u, h.MaxSchema); Assert.Equal("2.7.0", h.Version); Assert.Equal("abc", h.Revision);
    }

    [Fact]
    public void Wsjtx_Status()
    {
        var s = new WsjtxStatus("WSJT-X") { DialFrequencyHz = 14074000, Mode = "FT8", DxCall = "IK0ABC", Report = "-10", TxMode = "FT8", TxEnabled = true, RxDf = 1500, TxDf = 1200, DeCall = "I2XYZ", DeGrid = "JN45", DxGrid = "JN61", SubMode = "", SpecialOperationMode = 5, FrequencyTolerance = 50, TrPeriod = 15, ConfigurationName = "Default", TxMessage = "IK0ABC I2XYZ JN45" };
        var b = RoundTrip(s);
        Assert.Equal(s, b);
    }

    [Fact]
    public void Wsjtx_Decode_ReplyClearClose()
    {
        var d = new WsjtxDecode("JTDX", true, new TimeSpan(0, 12, 34, 45), -12, 0.3, 1234, "~", "CQ IK0ABC JN61", false, false);
        Assert.Equal(d, RoundTrip(d));
        var r = WsjtxReply.From(d, 0x02);
        var rb = RoundTrip(r);
        Assert.Equal(r, rb);
        Assert.Equal((byte)2, rb.Modifiers);
        Assert.Equal(new WsjtxClear("MSHV"), RoundTrip(new WsjtxClear("MSHV")));
        Assert.Equal((byte)2, RoundTrip(new WsjtxClear("WSJT-X", 2)).Window);
        Assert.Equal("WSJT-X", RoundTrip(new WsjtxClose("WSJT-X")).Id);
    }

    [Fact]
    public void Wsjtx_QsoLoggedAndAdif()
    {
        var q = new WsjtxQsoLogged("WSJT-X")
        {
            TimeOff = new DateTime(2024, 6, 1, 10, 0, 30, DateTimeKind.Utc), DxCall = "DL1ABC", DxGrid = "JO62", TxFrequencyHz = 50313000, Mode = "FT8",
            ReportSent = "-05", ReportReceived = "-11", TxPower = "100", Comments = "c", Name = "Hans", TimeOn = new DateTime(2024, 6, 1, 9, 59, 15, DateTimeKind.Utc),
            OperatorCall = "I2XYZ", MyCall = "I2XYZ", MyGrid = "JN45", ExchangeSent = "-05 JN45", ExchangeReceived = "-11 JO62", AdifPropagationMode = "ES",
        };
        Assert.Equal(q, RoundTrip(q));
        var a = RoundTrip(new WsjtxLoggedAdif("WSJT-X", "<adif_ver:5>3.1.0<EOH><call:6>DL1ABC<EOR>"));
        Assert.Contains("DL1ABC", a.Adif);
    }

    [Fact]
    public void Wsjtx_OutgoingMessages()
    {
        Assert.Equal(new WsjtxHaltTx("WSJT-X", true), RoundTrip(new WsjtxHaltTx("WSJT-X", true)));
        Assert.Equal(new WsjtxFreeText("WSJT-X", "TU 73", true), RoundTrip(new WsjtxFreeText("WSJT-X", "TU 73", true)));
        Assert.Equal(new WsjtxLocation("WSJT-X", "JN61FW"), RoundTrip(new WsjtxLocation("WSJT-X", "JN61FW")));
        var h = new WsjtxHighlightCallsign("WSJT-X", "DL1ABC", WsjtxColor.FromRgb(255, 0, 0), WsjtxColor.FromRgb(255, 255, 255), true);
        Assert.Equal(h, RoundTrip(h));
        var clear = RoundTrip(new WsjtxHighlightCallsign("WSJT-X", "DL1ABC", null, null, false));
        Assert.Null(clear.Background); Assert.Null(clear.Foreground);
    }

    [Fact]
    public void Wsjtx_QColorEncodingAsQDataStream()
    {
        var bytes = WsjtxCodec.Encode(new WsjtxHighlightCallsign("A", "B", WsjtxColor.FromRgb(0x12, 0x34, 0x56), null, false) { Schema = 2 });
        // header: magic(4) schema(4) type(4) id(4+1) call(4+1) → colore da offset 22
        int o = 4 + 4 + 4 + 5 + 5;
        Assert.Equal(new byte[] { 0x01, 0xFF, 0xFF, 0x12, 0x12, 0x34, 0x34, 0x56, 0x56, 0x00, 0x00 }, bytes.Skip(o).Take(11).ToArray());
        Assert.Equal(new byte[] { 0x00, 0xFF, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0 }, bytes.Skip(o + 11).Take(11).ToArray());
        Assert.Equal(new byte[] { 0, 0, 0, 2 }, bytes.Skip(4).Take(4).ToArray());
    }

    [Fact]
    public void Wsjtx_DecodeOldSchemaWithoutOptionalFields()
    {
        // Heartbeat senza "max schema" (schema 2) e Decode senza low confidence/off air
        var w = new QDataWriter();
        w.U32(WsjtxCodec.Magic); w.U32(2); w.U32(0); w.Utf8("OLD");
        var hb = (WsjtxHeartbeat)WsjtxCodec.Decode(w.ToArray())!;
        Assert.Equal(2u, hb.MaxSchema);
        Assert.Null(WsjtxCodec.Decode(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }));
        Assert.Null(WsjtxCodec.Decode(new byte[] { 0xad, 0xbc, 0xcb, 0xda, 0, 0, 0, 2, 0, 0, 0, 2 }));   // troncato
    }

    [Fact]
    public void Wsjtx_ServerLoopback()
    {
        using var server = new WsjtxServer(0, IPAddress.Loopback);
        var got = new List<WsjtxMessage>();
        var decoded = new ManualResetEventSlim();
        server.Decoded += d => { lock (got) got.Add(d); decoded.Set(); };
        server.Start();
        using var client = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        client.Client.ReceiveTimeout = 15000;
        var ep = new IPEndPoint(IPAddress.Loopback, server.LocalEndPoint.Port);
        var hb = WsjtxCodec.Encode(new WsjtxHeartbeat("NBMODES-IC8TEM", 3, "1.0", "r"));
        client.Send(hb, hb.Length, ep);
        var from = new IPEndPoint(IPAddress.Any, 0);
        var reply = WsjtxCodec.Decode(client.Receive(ref from));   // heartbeat di risposta
        Assert.IsType<WsjtxHeartbeat>(reply);
        var dec = WsjtxCodec.Encode(new WsjtxDecode("NBMODES-IC8TEM", true, TimeSpan.FromSeconds(30), -5, 0.1, 800, "~", "CQ DL1ABC JO62", false, false));
        client.Send(dec, dec.Length, ep);
        Assert.True(decoded.Wait(15000));
        Assert.True(server.Highlight("NBMODES-IC8TEM", "DL1ABC", WsjtxColor.FromRgb(255, 0, 0), null));
        var hl = WsjtxCodec.Decode(client.Receive(ref from));
        var h = Assert.IsType<WsjtxHighlightCallsign>(hl);
        Assert.Equal("DL1ABC", h.Callsign);
        Assert.Equal(3u, h.Schema);
        Assert.False(server.FreeText("SCONOSCIUTO", "x", false));
    }

    // ---------- N1MM ----------

    [Fact]
    public void N1mm_ContactInfoXml()
    {
        using var b = new N1mmBroadcaster();
        var q = new Qso { Id = 42, TimeUtc = new DateTime(2020, 1, 17, 16, 43, 38, DateTimeKind.Utc), FreqKHz = 3525.19, Band = "80", Mode = Mode.CW, Call = "W1AW", SentRst = "599", SentNr = 5, RcvdRst = "599", RcvdExch = new[] { "599", "123", "JN61" }, Points = 1, Continent = "NA", Country = "K" };
        var c = N1mmContact.FromQso(q, "W2XYZ", "CWOPS", 73);
        var xml = b.BuildContactInfo(c);
        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"utf-8\"?>", xml);
        var x = XDocument.Parse(xml).Root!;
        Assert.Equal("contactinfo", x.Name.LocalName);
        Assert.Equal("2020-01-17 16:43:38", x.Element("timestamp")!.Value);
        Assert.Equal("3.5", x.Element("band")!.Value);
        Assert.Equal("352519", x.Element("rxfreq")!.Value);
        Assert.Equal("W1AW", x.Element("call")!.Value);
        Assert.Equal("123", x.Element("rcvnr")!.Value);
        Assert.Equal("JN61", x.Element("gridsquare")!.Value);
        Assert.Equal("73", x.Element("contestnr")!.Value);
        Assert.Equal(32, x.Element("ID")!.Value.Length);
        Assert.Equal("W1AW", x.Element("oldcall")!.Value);
        foreach (var f in new[] { "exchange1", "ismultiplier1", "ismultiplier2", "ismultiplier3", "run1run2", "IsRunQSO", "IsClaimedQso", "SentExchange", "NetworkedCompNr" })
            Assert.NotNull(x.Element(f));
        Assert.Equal("contactreplace", XDocument.Parse(b.BuildContactReplace(c)).Root!.Name.LocalName);
        var del = XDocument.Parse(b.BuildContactDelete(c)).Root!;
        Assert.Equal("contactdelete", del.Name.LocalName);
        Assert.Equal("W1AW", del.Element("call")!.Value);
    }

    [Fact]
    public void N1mm_RadioInfoSpotAppInfo()
    {
        using var b = new N1mmBroadcaster();
        var r = XDocument.Parse(b.BuildRadioInfo(new N1mmRadioInfo { FreqKHz = 3522.11, Mode = "CW", MyCall = "W1ABC", StationName = "PC" })).Root!;
        Assert.Equal("RadioInfo", r.Name.LocalName);
        Assert.Equal("352211", r.Element("Freq")!.Value);
        Assert.Equal("352211", r.Element("TXFreq")!.Value);
        Assert.Equal("False", r.Element("IsRunning")!.Value);
        Assert.Equal("W1ABC", r.Element("OpCall")!.Value);
        Assert.Equal("-1", r.Element("AuxAntSelected")!.Value);
        var s = XDocument.Parse(b.BuildSpot("PC", "AL3CDE", 7061.2, "K2PO/7-#", new DateTime(2020, 1, 17, 17, 19, 37), "CW", "CW 9 DB 18 WPM CQ", "single mult")).Root!;
        Assert.Equal("7061.2", s.Element("frequency")!.Value);
        Assert.Equal("add", s.Element("action")!.Value);
        Assert.Equal("single mult", s.Element("statuslist")!.Value);
        var a = XDocument.Parse(b.BuildAppInfo("log.db", 2, "ARRL-FIELD-DAY", "PC", "N8SL")).Root!;
        Assert.Equal("AppInfo", a.Name.LocalName);
        Assert.Equal("N8SL", a.Element("mycall")!.Value);
        Assert.Equal("14", N1mmBroadcaster.BandMHz(14025));
        Assert.Equal("1.8", N1mmBroadcaster.BandMHz(1830));
        Assert.Equal("USB", N1mmBroadcaster.ModeName(Mode.SSB, 14200));
        Assert.Equal("LSB", N1mmBroadcaster.ModeName(Mode.SSB, 7100));
    }

    [Fact]
    public void N1mm_SendsUdp()
    {
        using var rx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        rx.Client.ReceiveTimeout = 3000;
        using var b = new N1mmBroadcaster();
        b.SetTargets($"127.0.0.1:{((IPEndPoint)rx.Client.LocalEndPoint!).Port}");
        Assert.Equal(1, b.Send(b.BuildAppInfo("x", 1, "DX", "PC", "IK0ABC")));
        var from = new IPEndPoint(IPAddress.Any, 0);
        Assert.Contains("<AppInfo>", Encoding.UTF8.GetString(rx.Receive(ref from)));
    }

    // ---------- Cluster ----------

    [Fact]
    public void Cluster_ParseDxAndRbn()
    {
        var now = new DateTime(2024, 11, 23, 12, 40, 0, DateTimeKind.Utc);
        var s = SpotParser.Parse("DX de IK0XYZ:     14025.0  DL1ABC       up 2                          1234Z", now)!;
        Assert.Equal(14025.0, s.FreqKHz); Assert.Equal("DL1ABC", s.Call); Assert.Equal("IK0XYZ", s.Spotter);
        Assert.Equal("up 2", s.Comment); Assert.Equal(new DateTime(2024, 11, 23, 12, 34, 0), s.TimeUtc); Assert.False(s.IsRbn);
        var r = SpotParser.Parse("DX de W3LPL-#:    7025.1  K1ABC        CW    15 dB  28 WPM  CQ      1239Z", now)!;
        Assert.True(r.IsRbn); Assert.Equal(15, r.Snr); Assert.Equal(28, r.Wpm); Assert.Equal("CW", r.Mode); Assert.Equal("CQ", r.RbnType);
        var ft = SpotParser.Parse("DX de OH6BG-#:   14074.0  JA1ZZZ       FT8   -12 dB  CQ      2355Z", now)!;
        Assert.Equal(-12, ft.Snr); Assert.Equal("FT8", ft.Mode);
        Assert.Equal(new DateTime(2024, 11, 22, 23, 55, 0), ft.TimeUtc);   // ora "futura" → giorno prima
        var v = SpotParser.Parse("DX de S51ZO:     144300.0  IK0ABC       JN76TO<TR>JN61FW              1200Z JN76", now)!;
        Assert.Equal("JN76", v.Locator);
        Assert.Null(SpotParser.Parse("To ALL de IK0XYZ: ciao"));
    }

    [Fact]
    public async Task Cluster_ClientLogsInAndReceivesSpots()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serverTask = Task.Run(async () =>
        {
            using var c = await listener.AcceptTcpClientAsync();
            var s = c.GetStream();
            var w = Encoding.ASCII.GetBytes("Benvenuto\r\nPlease enter your call: ");
            await s.WriteAsync(w, 0, w.Length);
            var buf = new byte[100];
            int n = await s.ReadAsync(buf, 0, buf.Length);
            var login = Encoding.ASCII.GetString(buf, 0, n);
            var spot = Encoding.ASCII.GetBytes("DX de W3LPL-#:    7025.1  K1ABC        CW    15 dB  28 WPM  CQ      1239Z\r\n");
            await s.WriteAsync(spot, 0, spot.Length);
            await Task.Delay(500);
            return login;
        });
        using var cl = new ClusterClient("127.0.0.1", port, "ik0abc") { ReconnectDelay = TimeSpan.FromSeconds(30) };
        var tcs = new TaskCompletionSource<Spot>();
        cl.SpotReceived += sp => tcs.TrySetResult(sp);
        cl.Start();
        var done = await Task.WhenAny(tcs.Task, Task.Delay(5000));
        Assert.Same(tcs.Task, done);
        Assert.Equal("K1ABC", tcs.Task.Result.Call);
        Assert.Equal("IK0ABC\r\n", await serverTask);
        listener.Stop();
    }

    // ---------- Score uploader ----------

    sealed class FakeHandler : HttpMessageHandler
    {
        public HttpStatusCode Status = HttpStatusCode.OK;
        public string Body = "";
        public bool Throw;
        public List<string> Bodies { get; } = new();
        public List<HttpRequestMessage> Requests { get; } = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (Throw) throw new HttpRequestException("rete assente");
            Requests.Add(request);
            Bodies.Add(await request.Content!.ReadAsStringAsync());
            return new HttpResponseMessage(Status) { Content = new StringContent(Body) };
        }
    }

    [Fact]
    public async Task ScoreRequest_Cosb_PostXmlWithBasicAuth()
    {
        var s = ScoreServer.Cosb("ik0abc", "segreta");
        using var req = ScoreUploader.BuildRequest(s, "<dynamicresults/>", "1.2.3");
        Assert.Equal(HttpMethod.Post, req.Method);
        Assert.Equal("https://contestonlinescore.com/post/", req.RequestUri!.ToString());
        Assert.Equal("text/xml", req.Content!.Headers.ContentType!.MediaType);
        Assert.Equal("utf-8", req.Content.Headers.ContentType.CharSet);
        Assert.Equal("<dynamicresults/>", await req.Content.ReadAsStringAsync());
        Assert.Equal("Basic", req.Headers.Authorization!.Scheme);
        Assert.Equal("IK0ABC:segreta", Encoding.UTF8.GetString(Convert.FromBase64String(req.Headers.Authorization.Parameter!)));
        Assert.Contains("YA-CONTEST/1.2.3", req.Headers.UserAgent.ToString());
    }

    [Fact]
    public async Task ScoreRequest_ContestRun_AnonymousAndAuthenticated()
    {
        var anon = ScoreServer.ContestRun("", "");
        using var r1 = ScoreUploader.BuildRequest(anon, "<x/>");
        Assert.Equal(HttpMethod.Post, r1.Method);
        Assert.Equal("http://contest.run/", r1.RequestUri!.ToString());
        Assert.Null(r1.Headers.Authorization);
        Assert.Equal("text/xml", r1.Content!.Headers.ContentType!.MediaType);
        using var r2 = ScoreUploader.BuildRequest(ScoreServer.ContestRun("ik0abc", "pw"), "<x/>");
        Assert.Equal("ik0abc:pw", Encoding.UTF8.GetString(Convert.FromBase64String(r2.Headers.Authorization!.Parameter!)));
        // formato form "xml=" (come TR4W) per i server che lo chiedono
        using var r3 = ScoreUploader.BuildRequest(new ScoreServer { Url = "https://example.org/post", Format = ScorePostFormat.FormXml }, "<a>1</a>");
        Assert.Equal("application/x-www-form-urlencoded", r3.Content!.Headers.ContentType!.MediaType);
        Assert.Equal("xml=%3Ca%3E1%3C%2Fa%3E", await r3.Content.ReadAsStringAsync());
    }

    [Fact]
    public void ScoreServer_ContestIdsPerService()
    {
        var cosb = ScoreServer.Cosb("", ""); var run = ScoreServer.ContestRun("", ""); var other = new ScoreServer();
        Assert.Equal("CQ-WW-CW", cosb.ContestIdFor("CQ-WW-CW"));
        Assert.Equal("ARI-SEZIONI", cosb.ContestIdFor("ARI-SEZ"));
        Assert.Equal("ARI-SEZIONI", run.ContestIdFor("ARI-SEZ"));
        Assert.Equal("VHF-REG-1", cosb.ContestIdFor("IARU-R1-VHF", "2M"));
        Assert.Equal("REG1-145", run.ContestIdFor("IARU-R1-VHF", "2M"));
        Assert.Equal("REG1-50", run.ContestIdFor("IARU-R1-VHF", "6M"));
        Assert.Equal("REG1-FD-CW", run.ContestIdFor("IARU-FD-R1-DARC-CW"));
        Assert.Equal("ARI-SEZ", other.ContestIdFor("ARI-SEZ"));
    }

    [Fact]
    public void ScoreResponses_InItalian()
    {
        var cosb = ScoreServer.Cosb("A", "b");
        Assert.True(ScoreUploader.Interpret(cosb, HttpStatusCode.OK, "{\"status\":200,\"status_message\":\"OK-Full\"}").Ok);
        var closed = ScoreUploader.Interpret(cosb, HttpStatusCode.OK, "{\"status\":404,\"status_message\":\"Error! Contest is closed or is not valid\"}");
        Assert.False(closed.Ok); Assert.False(closed.Retry); Assert.Contains("contest chiuso", closed.Message);
        Assert.Contains("nominativo mancante", ScoreUploader.Interpret(cosb, HttpStatusCode.OK, "{\"status\":405,\"status_message\":\"Error! Empty call\"}").Message);
        Assert.Contains("password", ScoreUploader.Interpret(cosb, HttpStatusCode.Unauthorized, "").Message);
        Assert.True(ScoreUploader.Interpret(cosb, HttpStatusCode.ServiceUnavailable, "").Retry);
        var run = ScoreServer.ContestRun("", "");
        Assert.True(ScoreUploader.Interpret(run, HttpStatusCode.OK, "OK-Full").Ok);
        Assert.Contains("Category-power not found", ScoreUploader.Interpret(run, HttpStatusCode.BadRequest, "Category-power not found").Message);
        Assert.Contains("non supportato", ScoreUploader.Interpret(run, HttpStatusCode.NotFound, "").Message);
        Assert.Contains("autenticazione", ScoreUploader.Interpret(run, HttpStatusCode.Forbidden, "").Message);
        Assert.False(ScoreUploader.Interpret(run, HttpStatusCode.Unauthorized, "").Retry);
        Assert.True(ScoreUploader.Interpret(run, HttpStatusCode.InternalServerError, "").Retry);
    }

    [Fact]
    public async Task ScoreUploader_IntervalBackoffAndNeverThrows()
    {
        var h = new FakeHandler { Throw = true };
        var now = new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc);
        using var up = new ScoreUploader(new HttpClient(h)) { UtcNow = () => now };
        Assert.Empty(up.Servers);                               // nessun server finché l'utente non sceglie
        Assert.False(await up.UploadAsync("<x/>"));
        Assert.Contains("Nessun server", up.LastStatus);
        up.Interval = TimeSpan.FromSeconds(10); Assert.Equal(TimeSpan.FromMinutes(2), up.Interval);
        up.Interval = TimeSpan.FromHours(5); Assert.Equal(TimeSpan.FromMinutes(60), up.Interval);
        up.Interval = TimeSpan.FromMinutes(5);
        var srv = ScoreServer.Cosb("IK0ABC", "pw");
        up.Servers.Add(srv);
        string? Xml(ScoreServer _) => "<dynamicresults>1</dynamicresults>";
        // rete assente: ritenta dopo 1, poi 2, poi 4 minuti, mai oltre l'intervallo
        await up.RunDueAsync(Xml);
        Assert.Contains("non raggiungibile", up.LastStatus);
        Assert.Equal(1, up.PendingCount);
        Assert.Equal(now.AddMinutes(1), up.NextAttemptUtc(srv));
        await up.RunDueAsync(Xml);                              // non è ancora ora: nessun tentativo
        Assert.Equal(now.AddMinutes(1), up.NextAttemptUtc(srv));
        now = now.AddMinutes(1); await up.RunDueAsync(Xml);
        Assert.Equal(now.AddMinutes(2), up.NextAttemptUtc(srv));
        now = now.AddMinutes(2); await up.RunDueAsync(Xml);
        Assert.Equal(now.AddMinutes(4), up.NextAttemptUtc(srv));
        now = now.AddMinutes(4); await up.RunDueAsync(Xml);
        Assert.Equal(now.AddMinutes(5), up.NextAttemptUtc(srv)); // 8 > 5: limitato all'intervallo
        // la rete torna: invio riuscito, il prossimo dopo l'intervallo
        h.Throw = false; h.Body = "{\"status\":200,\"status_message\":\"OK-Full\"}";
        now = now.AddMinutes(5); await up.RunDueAsync(Xml);
        Assert.Equal(0, up.PendingCount);
        Assert.Single(h.Bodies);
        Assert.Equal("<dynamicresults>1</dynamicresults>", h.Bodies[0]);
        Assert.Contains("OK", up.LastStatus);
        Assert.Equal(now, up.LastSuccessUtc);
        Assert.Equal(now.AddMinutes(5), up.NextAttemptUtc(srv));
        now = now.AddMinutes(1); await up.RunDueAsync(Xml);
        Assert.Single(h.Bodies);                                // rispetta l'intervallo
        // errore definitivo (contest chiuso): niente raffiche, si riprova solo all'intervallo
        h.Body = "{\"status\":404,\"status_message\":\"Error! Contest is closed or is not valid\"}";
        now = now.AddMinutes(4); await up.RunDueAsync(Xml);
        Assert.Contains("contest chiuso", up.LastStatus);
        Assert.Equal(now.AddMinutes(5), up.NextAttemptUtc(srv));
        // nulla da inviare (invio spento per il contest aperto): nessuna richiesta
        now = now.AddMinutes(5); await up.RunDueAsync(_ => null);
        Assert.Equal(2, h.Bodies.Count);
    }

    [Fact]
    public void OnlineScore_OffByDefaultAndPerContest()
    {
        var s = new OnlineScoreSettings();
        Assert.False(s.AllContests);
        Assert.False(s.AnyEnabled);
        Assert.False(s.IsEnabledFor("CQWWCW"));
        Assert.False(s.ContestRun);
        s.SetEnabledFor("CQWWCW", true);
        Assert.True(s.IsEnabledFor("cqwwcw"));
        Assert.False(s.IsEnabledFor("ARIDX"));                  // i contest nuovi restano spenti
        s.SetEnabledFor("CQWWCW", false);
        Assert.False(s.AnyEnabled);
        // ContestScope non ha un indirizzo suo: accende COSB
        var servers = new OnlineScoreSettings { Cosb = false, ContestScope = true, ContestRun = true, CustomUrls = { "https://hamscore.com/postxml/", "non un url" } }.BuildServers();
        Assert.Equal(new[] { ScoreService.Cosb, ScoreService.ContestRun, ScoreService.Custom }, servers.Select(x => x.Service).ToArray());
        Assert.Equal("hamscore.com", servers[2].Name);
    }

    [Fact]
    public void OnlineScore_MigrationFromLegacySettings()
    {
        // impostazioni nuove o vecchie senza invio: resta tutto spento e nessun avviso
        var (fresh, n0) = OnlineScoreSettings.FromLegacy(false, 5, new[] { "https://contestonlinescore.com/post/" });
        Assert.False(fresh.AnyEnabled); Assert.Null(n0); Assert.True(fresh.Cosb);
        // invio acceso a mano dall'utente (il vecchio interruttore era spento di serie): la scelta resta, con un avviso
        var (old, n1) = OnlineScoreSettings.FromLegacy(true, 1, new[] { "https://contestonlinescore.com/post/", "https://example.org/score" });
        Assert.True(old.AllContests); Assert.NotNull(n1);
        Assert.Equal(2, old.Minutes);                           // minimo 2 minuti
        Assert.True(old.Cosb); Assert.False(old.ContestRun);
        Assert.Equal(new[] { "https://example.org/score" }, old.CustomUrls);
        var (run, _) = OnlineScoreSettings.FromLegacy(true, 10, new[] { "http://contest.run" });
        Assert.False(run.Cosb); Assert.True(run.ContestRun); Assert.Empty(run.CustomUrls);
    }
}
