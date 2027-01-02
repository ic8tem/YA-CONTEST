// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Vhf.Kst;
using static YaContest.Vhf.VhfGuidePage;

namespace YaContest.Vhf.Tests;

public class VhfGuideTests
{
    static VhfGuideFacts F(params string[] bands) => new() { Linked = true, MyCall = "IK8ABC", MyLoc = "JN70CN", Contest = "Prova", Band = bands.FirstOrDefault() ?? "2", Bands = bands, Rotor = true, Panadapter = true };

    [Fact]
    public void Solo_le_pagine_che_servono_e_mostra_tutto()
    {
        Assert.Equal(Enum.GetValues<VhfGuidePage>(), VhfGuide.Pages(F("2", "70cm"), false));
        Assert.Equal(new[] { Link, Chat, Alerts, Antenna, VhfGuidePage.Panadapter, Extras }, VhfGuide.Pages(F("6"), false));             // 50 MHz: niente aerei, tropo, giro
        Assert.DoesNotContain(Tour, VhfGuide.Pages(F("2") with { Rotor = false }, false));
        Assert.DoesNotContain(VhfGuidePage.Panadapter, VhfGuide.Pages(F("2") with { Panadapter = false }, false));
        Assert.Equal(Enum.GetValues<VhfGuidePage>(), VhfGuide.Pages(F("6") with { Rotor = false, Panadapter = false }, true));
        Assert.Contains(Planes, VhfGuide.Pages(F(), false));                                                                // nessun contest: tutte le bande
        Assert.Equal(new[] { "2", "70cm" }, VhfGuide.Beams(F("2", "70cm"), false));
        Assert.Equal(7, VhfGuide.Beams(F("2"), true).Count); Assert.Equal(7, VhfGuide.Beams(F(), false).Count);
        // si riprende dalla pagina lasciata, se c'è ancora
        Assert.Equal(Tour, VhfGuide.Resume(new() { Page = "Tour" }, VhfGuide.Pages(F("2"), false)));
        Assert.Equal(Link, VhfGuide.Resume(new() { Page = "Tour" }, VhfGuide.Pages(F("6"), false)));
        Assert.Equal(Link, VhfGuide.Resume(new() { Page = "boh" }, VhfGuide.Pages(F("2"), false)));
    }

    [Fact]
    public void I_valori_di_oggi_ci_sono_gia_e_confermare_senza_toccare_non_cambia_niente()
    {
        var s = new VhfSettings { KstCall = "IK8ABC", KstPassword = "finta", KstRoom = 2, AntennaM = 17, TourKm = 600 };
        var before = System.Text.Json.JsonSerializer.Serialize(s);
        var g = new VhfGuide(s);
        Assert.Equal(17, g.Draft.AntennaM); Assert.Equal("finta", g.Draft.KstPassword);
        foreach (var p in VhfGuide.Pages(F(), true)) { Assert.False(g.Pending(p)); Assert.Null(g.Confirm(p, F())); }
        Assert.False(g.Changed); Assert.Equal(before, System.Text.Json.JsonSerializer.Serialize(s));
    }

    [Fact]
    public void Uscire_tiene_le_pagine_confermate_e_annulla_rimette_tutto()
    {
        var s = new VhfSettings(); var g = new VhfGuide(s);
        g.Draft.AntennaM = 22; g.Draft.BeamWidths["2"] = 41; Assert.Null(g.Confirm(Antenna, F("2")));
        g.Draft.SkedSound = false;                                    // scritta e non confermata
        Assert.Equal(22, s.AntennaM); Assert.Equal(41, s.BeamWidths["2"]); Assert.True(s.SkedSound);
        Assert.True(g.Changed); Assert.True(g.Pending(Alerts)); Assert.False(g.Pending(Antenna));
        Assert.Contains(g.Summary(F("2"), false), x => x.Page == Alerts && x.Pending && x.Result.Text.Contains("col suono"));   // il riepilogo dice quello che vale
        g.Draft.SkedAlert = false; g.Draft.SkedLeadMinutes = 7; g.Draft.SkedRescue = false; g.Draft.KstAlert = false; g.Draft.MainAlerts = false; Assert.Null(g.Confirm(Alerts, F("2")));
        Assert.True(s is { SkedSound: false, SkedAlert: false, SkedLeadMinutes: 7, SkedRescue: false, KstAlert: false, MainAlerts: false }); Assert.Equal(GuideState.Unused, VhfGuide.State(Alerts, s, F("2")).State);
        g.Draft.SkedSound = true; Assert.True(g.Pending(Alerts));
        g.Draft.BeamWidths["2"] = 99; Assert.Equal(41, s.BeamWidths["2"]);   // la copia è davvero una copia
        g.Skip(Alerts); Assert.False(g.Draft.SkedSound); Assert.False(g.Pending(Alerts));
        g.Cancel();
        Assert.True(s is { SkedSound: true, SkedAlert: true, SkedLeadMinutes: 3, MainAlerts: true });
        Assert.Equal(10, s.AntennaM); Assert.Equal(30, s.BeamWidths["2"]); Assert.False(g.Changed);
    }

    [Fact]
    public void Un_errore_ferma_la_pagina_e_non_salva()
    {
        var s = new VhfSettings(); var g = new VhfGuide(s);
        g.Draft.TourSteps = "nord e sud"; Assert.NotNull(g.Confirm(Tour, F("2"))); Assert.Equal(new VhfSettings().TourSteps, s.TourSteps);
        g.Draft.VrsUrl = "mio.server"; Assert.Contains("http", g.Confirm(Planes, F("2"))); Assert.Equal("", s.VrsUrl);
        g.Draft.VrsUrl = " http://mio.server/VRS "; g.Draft.AirScoutHost = ""; Assert.Null(g.Confirm(Planes, F("2"))); Assert.Equal("http://mio.server/VRS", s.VrsUrl); Assert.Equal("127.0.0.1", s.AirScoutHost);
        g.Draft.AirScoutHost = "pc-radio"; Assert.NotNull(g.Confirm(Planes, F("2")));
        g.Draft.KstCall = "ik8abc "; Assert.Null(VhfGuide.Problem(Chat, g.Draft)); g.Draft.KstCall = "ciao"; Assert.NotNull(g.Confirm(Chat, F("2")));
        g.Draft.KstCall = ""; g.Draft.KstPassword = "finta"; Assert.Null(g.Confirm(Chat, F("2"))); Assert.Equal("IK8ABC", s.KstCall);   // casella vuota = il nominativo della stazione
    }

    [Fact]
    public void Facoltative_tutte_spente_di_serie_e_niente_terreno_senza_consenso()
    {
        var s = new VhfSettings();
        Assert.All(VhfGuide.Extras(F(), true), e => { Assert.False(e.Get(s)); Assert.NotEmpty(e.Text); });
        Assert.False(s.TourCq); Assert.False(s.DemDownload); Assert.False(s.KstAutoConnect);
        Assert.Equal(GuideState.Unused, VhfGuide.State(Extras, s, F("2")).State);
        Assert.Contains(VhfGuide.Extras(F("6"), false), e => e.Name.Contains("50 e 70")); Assert.DoesNotContain(VhfGuide.Extras(F("2"), false), e => e.Name.Contains("50 e 70"));
        foreach (var e in VhfGuide.Extras(F(), true)) e.Set(s, true);
        Assert.Contains("Riflessi laterali", VhfGuide.State(Extras, s, F("2")).Text);
    }

    /// <summary>Un avviso nuovo nelle impostazioni deve stare anche nella pagina Â«AvvisiÂ».</summary>
    [Fact]
    public void La_pagina_Avvisi_conosce_tutti_gli_avvisi()
    {
        var all = typeof(VhfSettings).GetProperties().Where(p => p.PropertyType == typeof(bool) && p.Name.Contains("Alert")).ToList();
        Assert.True(all.Count >= 4);
        var s = new VhfSettings(); var g = new VhfGuide(s);
        foreach (var p in all) p.SetValue(g.Draft, false);
        Assert.Null(g.Confirm(Alerts, F("2"))); Assert.All(all, p => Assert.False((bool)p.GetValue(s)!, p.Name));
        string Text() => VhfGuide.State(Alerts, s, F("2")).Text;
        Assert.Equal("Nessun avviso a video.", Text());
        s.PlaneAlert = true; Assert.Contains("aerei", Text()); s.KstAlert = true; Assert.Contains("chat e riflessi", Text()); s.PlaneAlert = false; Assert.DoesNotContain("aerei", Text());
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d!, "YaContest.sln"))) d = Path.GetDirectoryName(d);
        var page = File.ReadAllText(Path.Combine(d!, "src", "YaContest.Vhf", "VhfGuideWindow.cs")); Assert.All(all, p => Assert.Contains("s => s." + p.Name + ",", page));
    }

    [Fact]
    public void Nessun_testo_contiene_le_password()
    {
        var s = new VhfSettings { KstCall = "IK8ABC", KstPassword = "segretaA", VrsUrl = "http://x.it", VrsUser = "utenteB", VrsPassword = "segretaC", AirplanesLiveKey = "chiaveD", OpenSkyClientId = "idE", OpenSkyClientSecret = "segretaF" };
        var all = string.Join(" ", new VhfGuide(s).Summary(F("2"), true).Select(x => x.Result.Text));
        foreach (var x in new[] { "segretaA", "utenteB", "segretaC", "chiaveD", "idE", "segretaF" }) Assert.DoesNotContain(x, all);
    }

    [Fact]
    public void Stanza_della_chat_si_propone_solo_se_ne_serve_un_altra()
    {
        var none = Array.Empty<string>(); string[] micro = { "23cm", "13cm", "3cm" };
        Assert.Equal(3, KstRooms.Better(2, "23cm", none, false)); Assert.Equal("Microonde", KstRooms.Name(3));
        Assert.Equal(3, KstRooms.Better(2, "2", micro, false));            // contest tutto in microonde, la radio è ancora sui 2 m
        Assert.Null(KstRooms.Better(3, "2", micro, false)); Assert.Null(KstRooms.Better(3, "23cm", none, false));
        Assert.Equal(2, KstRooms.Better(3, "2", new[] { "2", "23cm" }, false)); Assert.Equal(1, KstRooms.Better(2, "6", none, false));
        Assert.Null(KstRooms.Better(8, "2", none, false)); Assert.Equal(3, KstRooms.Better(8, "23cm", none, false));   // stanza di un'altra regione
        Assert.Null(KstRooms.Better(4, "23cm", none, false)); Assert.Null(KstRooms.Better(2, "23cm", none, true));      // EME
        Assert.Null(KstRooms.Better(0, "23cm", none, false)); Assert.Null(KstRooms.Better(2, "20", none, false));       // non collegato, HF
    }

    [Fact]
    public void Durante_un_contest_la_riga_non_si_mostra()
    {
        var now = new DateTime(2027, 3, 6, 15, 0, 0, DateTimeKind.Utc);
        Assert.False(VhfGuide.ContestRunning(null, "", 0, null, now));
        Assert.True(VhfGuide.ContestRunning(null, "", 0, now.AddMinutes(-20), now));
        Assert.True(VhfGuide.ContestRunning(null, "Sconosciuto", 12, null, now)); Assert.False(VhfGuide.ContestRunning(null, "Sconosciuto", 0, null, now));
        var dir = AppContext.BaseDirectory; while (dir != null && !Directory.Exists(Path.Combine(dir, "data", "contests"))) dir = Path.GetDirectoryName(dir);
        var def = ContestDefinition.LoadFolder(Path.Combine(dir!, "data", "contests")).First(d => d.Id == "MARCONIVHF");
        var start = ContestDates.Next(def, new DateOnly(2027, 1, 1))!.Start.ToDateTime(new TimeOnly(18, 0), DateTimeKind.Utc);
        Assert.True(VhfGuide.ContestRunning(def, def.Name, 0, null, start)); Assert.False(VhfGuide.ContestRunning(def, def.Name, 40, null, start.AddDays(-20)));
    }

    // ------------------------------------------------------------------ prove, sempre con server finti
    sealed class FakeKst : IKstClient
    {
        public Action<FakeKst> OnStart = _ => { };
        public bool Disposed; public int Said;
        public event Action<KstFrame>? Frame; public event Action<string>? Status;
        public bool Connected => false; public bool Active => false;
        public void Start(string call, string password, int room, string clientName) => OnStart(this);
        public void Say(string m, bool _) => Status?.Invoke(m);
        public void Put(KstFrame f) => Frame?.Invoke(f);
        public void Stop() { } public void Say(string text) => Said++; public void SayTo(string call, string text) => Said++; public void Dispose() => Disposed = true;
    }

    static async Task<(GuideResult R, FakeKst C)> TryChat(Action<FakeKst> does)
    {
        var c = new FakeKst { OnStart = does };
        return (await VhfGuideTrials.ChatAsync(c, "IK8ABC", "finta", 3, "prova", TimeSpan.FromMilliseconds(300)), c);
    }

    [Fact]
    public async Task Prova_della_chat_dice_che_cosa_non_va()
    {
        var (ok, c) = await TryChat(k => { k.Put(new(KstFrameKind.UserList)); k.Put(new(KstFrameKind.UserList)); k.Put(new(KstFrameKind.UserListEnd)); });
        Assert.Equal(GuideState.Ok, ok.State); Assert.Contains("Microonde", ok.Text); Assert.Contains("2 utenti", ok.Text); Assert.True(c.Disposed); Assert.Equal(0, c.Said);
        async Task Bad(string status, string says) { var (r, k) = await TryChat(x => { foreach (var m in status.Split('|')) x.Say(m, true); }); Assert.Equal(GuideState.Check, r.State); Assert.Contains(says, r.Text); Assert.DoesNotContain("finta", r.Text); Assert.True(k.Disposed); }
        await Bad("ON4KST: password errata", "password è sbagliata");
        await Bad("ON4KST: nominativo non registrato", "on4kst.org");
        await Bad("ON4KST: nominativo già collegato", "già in chat");
        await Bad("collegamento a x:1…|ON4KST: No such host is known|ON4KST: scollegato, nuovo tentativo fra 30 s", "non si raggiunge");
        await Bad("ON4KST: accesso come IK8ABC|ON4KST: collegato", "non fa entrare");   // il telnet dice «collegato» anche prima di sapere se la password va bene
        await Bad("collegamento a x:1…", "non risponde");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]   // server che tace per più di un secondo: con TcpClient.Connected, su .NET 8, il client non entrava mai nella stanza
    public async Task Prova_della_chat_col_client_vero_e_un_server_finto(bool parla)
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); var got = new StringBuilder();
        var srv = Task.Run(async () =>
        {
            using var t = await l.AcceptTcpClientAsync(); var s = t.GetStream(); var buf = new byte[500]; int n;
            async Task Send(string x) => await s.WriteAsync(Encoding.ASCII.GetBytes(x));
            if (parla) _ = Task.Run(async () => { try { while (true) { await Task.Delay(300); await Send("benvenuto\r\n"); } } catch (Exception) { } });
            await Send("Login: ");
            try
            {
                while ((n = await s.ReadAsync(buf)) > 0)
                {
                    var x = Encoding.ASCII.GetString(buf, 0, n); got.Append(x);
                    if (x.StartsWith("IK8ABC")) await Send("Password: ");
                    if (x.Contains("/show users")) await Send("S51AA JN76AA Ivan\r\nDL1XX JO50AA Hans\r\n");
                }
            }
            catch (IOException) { }
        });
        var r = await VhfGuideTrials.ChatAsync(new KstTelnetClient("127.0.0.1", ((IPEndPoint)l.LocalEndpoint).Port), "IK8ABC", "finta", 3, "prova", TimeSpan.FromSeconds(20));
        Assert.True(r.State == GuideState.Ok, r.Text + " / " + got); Assert.Contains("2 utenti", r.Text);
        await srv.WaitAsync(TimeSpan.FromSeconds(5)); l.Stop();
        Assert.Contains("\n3\r\n", got.ToString());                                       // entra nella stanza chiesta
        Assert.DoesNotContain("/cq", got.ToString());
    }

    sealed class Web(Func<HttpRequestMessage, HttpResponseMessage> answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct) => Task.FromResult(answer(r));
    }

    [Fact]
    public async Task Prova_degli_aerei_una_fonte_per_volta()
    {
        var s = new VhfSettings { VrsUrl = "http://vrs.prova/VRS", VrsUser = "u", VrsPassword = "segreta" };
        var http = new HttpClient(new Web(r => r.RequestUri!.Host == "vrs.prova" ? new(HttpStatusCode.Unauthorized) : new(HttpStatusCode.OK) { Content = new StringContent("{\"ac\":[]}") }));
        var l = await VhfGuideTrials.PlanesAsync(s, "JN70CN", http);
        Assert.Equal(2, l.Count);
        Assert.Equal(GuideState.Check, l[0].State); Assert.Contains("utente, password", l[0].Text); Assert.DoesNotContain("segreta", l[0].Text);
        Assert.Equal(GuideState.Ok, l[1].State); Assert.StartsWith("adsb.fi: risponde", l[1].Text);
        Assert.Contains("locatore", (await VhfGuideTrials.PlanesAsync(s, "", http))[0].Text);
        Assert.Contains("Nessuna fonte", (await VhfGuideTrials.PlanesAsync(new() { AdsbFi = false }, "JN70CN", http))[0].Text);
        Assert.Contains("non si raggiunge", VhfGuideTrials.Plain("VRS: No such host is known. (x:80)")); Assert.Contains("troppe richieste", VhfGuideTrials.Plain("adsb.fi: Response status code does not indicate success: 429 (Too Many Requests)."));
    }

    [Fact]
    public async Task Prova_di_AirScout_che_non_c_e()
    {
        int port; using (var u = new UdpClient(0)) port = ((IPEndPoint)u.Client.LocalEndPoint!).Port;
        var r = await VhfGuideTrials.AirScoutAsync(new() { AirScoutPort = port }, "2", "IK8ABC", "JN70CN", TimeSpan.FromSeconds(1.5));
        Assert.Equal(GuideState.Check, r.State); Assert.Contains("non risponde", r.Text);
    }
}
