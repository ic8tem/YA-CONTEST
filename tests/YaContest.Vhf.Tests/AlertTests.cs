// YA-CONTEST — GPL-3.0-or-later
// Avvisi fra modulo e principale, log riallineato, testo AS, mezzanotte e scorrimento della chat.
using YaContest.Core.Net;
using YaContest.Vhf;
using YaContest.Vhf.Air;
using YaContest.Vhf.Kst;
using Xunit;

public class AlertTests
{
    [Fact]
    public void Log_corretto_riallinea_il_modulo()
    {
        var l = new MainLink(1);
        l.Handle(VhfLinkMsg.Serialize(new VhfLinkHello { Band = "2", Qsos = { new() { Call = "9A2AA", Band = "2", Loc = "JN75AA" }, new() { Call = "S51ZO", Band = "2", Loc = "JN86AA" } } }));
        List<(string, string)>? add = null, rem = null; int logged = 0;
        l.LogChanged += (a, r) => { add = a; rem = r; }; l.QsoLogged += (_, _) => logged++;
        l.Handle(VhfLinkMsg.Serialize(new VhfLinkQsos { Qsos = { new() { Call = "S51ZO", Band = "2", Loc = "JN86AA" }, new() { Call = "9A2AB", Band = "2", Loc = "JN85AA" } } }));
        Assert.Equal(("9A2AB", "2"), Assert.Single(add!)); Assert.Equal(("9A2AA", "2"), Assert.Single(rem!));
        Assert.False(l.Worked("9A2AA")); Assert.True(l.Worked("9A2AB"));
        Assert.Equal(new[] { "JN85", "JN86" }, l.WorkedSquares("2").OrderBy(x => x));
        Assert.Equal(0, logged);   // non è un QSO appena fatto: niente aiuto multibanda
    }

    [Fact]
    public async Task Avvisi_al_principale_e_risposte_al_modulo()
    {
        int port = 42000 + Random.Shared.Next(2000);
        using var srv = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM" }, port);
        var got = new TaskCompletionSource<VhfLinkAlerts>();
        srv.Command += (t, e) => { if (t == "alerts" && VhfLinkMsg.Parse<VhfLinkAlerts>(e) is { } a) got.TrySetResult(a); };
        srv.Start();
        using var l = new MainLink(port);
        var done = new TaskCompletionSource<VhfLinkAlertDone>(); var note = new TaskCompletionSource<string>();
        l.AlertDone += d => done.TrySetResult(d); l.Notice += n => note.TrySetResult(n);
        Assert.True(await l.ConnectAsync());
        // elenco pieno: più lungo dei vecchi 4096 caratteri
        l.Alerts(new VhfLinkAlerts { Items = Enumerable.Range(0, 30).Select(i => new VhfLinkAlert { Id = "m" + i, Kind = VhfLinkAlert.Message, Call = "IK2ABC", Text = new string('x', 200) }).ToList() });
        Assert.Equal(30, (await got.Task.WaitAsync(TimeSpan.FromSeconds(5))).Items.Count);
        srv.Send(new VhfLinkAlertDone { Id = "m1", Action = VhfLinkAlertDone.Wait, Minutes = 5 }); srv.Send(new { t = "notice", text = "In trasmissione" });
        var r = await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(("m1", "wait", 5), (r.Id, r.Action, r.Minutes));
        Assert.Equal("In trasmissione", await note.Task.WaitAsync(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public void Testo_AS_con_AirScout()
    {
        var now = new DateTime(2026, 9, 5, 21, 10, 0, DateTimeKind.Utc);
        var n = new AsNearest(now, "IC8TEM", "JN70CN", "9A2AA", "JN75AA", new() { new("DEBOLE", "M", 90, 50, 1), new("LONTANO", "H", 20, 75, 9), new("FORTE", "H", 10, 75, 4), new("NULLO", "L", 200, 0, 0) });
        Assert.Equal("AS 21:14z FORTE pot 75 144", Scatter.KstText(Scatter.Best(n)!, "2", now));
        Assert.Null(Scatter.Best(null)); Assert.Null(Scatter.Best(n with { Planes = new() { new("NULLO", "L", 200, 0, 0) } }));
        Assert.Equal("432", Scatter.BandMHz("70cm")); Assert.Equal("1296", Scatter.BandMHz("23cm"));
    }

    [Theory]
    [InlineData("2359 9A2AA Ivo> ciao", "2026-09-06T00:00:10", "2026-09-05T23:59:00")]
    [InlineData("2200 9A2AA Ivo> ciao", "2026-09-06T00:30:00", "2026-09-05T22:00:00")]   // storico della sera prima
    [InlineData("0001 9A2AA Ivo> ciao", "2026-09-05T23:59:30", "2026-09-06T00:01:00")]   // orologio di qui un po' indietro
    [InlineData("0005 9A2AA Ivo> ciao", "2026-09-06T00:05:20", "2026-09-06T00:05:00")]
    public void Chat_a_cavallo_di_mezzanotte(string line, string now, string at) =>
        Assert.Equal(DateTime.Parse(at), KstTelnetParser.ParseMessage(line, DateTime.SpecifyKind(DateTime.Parse(now), DateTimeKind.Utc))!.TimeUtc);

    [Fact]
    public void La_chat_scorre_solo_se_e_in_fondo()
    {
        Assert.True(KstUserList.AtEnd(0, 400, 200));      // corta
        Assert.True(KstUserList.AtEnd(600, 400, 1000)); Assert.True(KstUserList.AtEnd(580, 400, 1000));
        Assert.False(KstUserList.AtEnd(400, 400, 1000));
    }

    [Fact]
    public void Avvisi_accesi_di_serie_con_tre_minuti()
    {
        var s = new VhfSettings();
        Assert.True(s.SkedAlert && s.KstAlert && s.MainAlerts && s.KstExchangeCheck); Assert.Equal(3, s.SkedLeadMinutes);
    }

    [Fact]
    public async Task Modulo_fermo_poi_si_ricollega_e_riceve_il_log_da_capo()
    {
        int port = 44000 + Random.Shared.Next(2000); var log = new List<VhfLinkQso>();
        using var srv = new VhfLinkServer(() => new VhfLinkHello { MyCall = "IC8TEM", Qsos = log.ToList() }, port) { WriteTimeout = TimeSpan.FromMilliseconds(300) }; srv.Start();
        using var l = new MainLink(port); using var go = new ManualResetEventSlim(true);
        l.Other += (_, _) => go.Wait(20000);                                         // la finestra del modulo è ferma: non si legge più
        var lost = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); l.Lost += () => lost.TrySetResult();
        Assert.True(await l.ConnectAsync()); for (int i = 0; i < 100 && srv.Clients == 0; i++) await Task.Delay(20);
        go.Reset(); var big = new string('x', 100_000); for (int i = 0; i < 300; i++) srv.Send(new { t = "prova", big });
        for (int i = 0; i < 300 && srv.Clients > 0; i++) await Task.Delay(20); Assert.Equal(0, srv.Clients);
        log.Add(new VhfLinkQso { Call = "9A2AA", Band = "2", Loc = "JN75AA" }); go.Set(); await lost.Task.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.True(await l.ConnectAsync());
        for (int i = 0; i < 200 && !l.Worked("9A2AA", "2"); i++) await Task.Delay(20); Assert.True(l.Worked("9A2AA", "2"));
    }
}
