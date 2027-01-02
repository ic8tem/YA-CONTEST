// YA-CONTEST — GPL-3.0-or-later
// WAE con più postazioni: i QTC li manda una sola, scelta sulla principale; si cambia in gara ma mai con una serie in corso.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class QtcTurnTests
{
    static StationStatus P(string name, string? to = "") => new() { Station = name, QtcTo = to };
    static QtcTurn Of(string me, string sender, bool master = false, bool connected = true, QtcTurnRule rule = QtcTurnRule.One, params StationStatus[] peers) =>
        QtcTurn.Of(rule, me, master, connected, sender, peers);
    static readonly StationStatus[] Three = { P("RUN"), P("PC2"), P("PC3") };

    // ---------- chi può ----------

    [Fact]
    public void OnlyTheChosenStationMaySend_TheOthersReadWho()
    {
        Assert.True(Of("PC2", "pc2", peers: Three).Allowed);
        var no = Of("PC3", "PC2", peers: Three);
        Assert.False(no.Allowed); Assert.False(no.Choose);
        Assert.Equal("I QTC li manda solo PC2: da qui si possono soltanto ricevere. Si cambia sulla postazione principale", no.Text);
        Assert.Contains("Alt+J", Of("RUN", "PC2", master: true, peers: Three).Text);
        Assert.Contains("che adesso è scollegata", Of("RUN", "PC4", master: true, peers: Three).Text);
    }

    [Fact]
    public void NotChosenYet_NobodySends()
    {
        var m = Of("RUN", "", master: true, peers: Three);
        Assert.False(m.Allowed); Assert.True(m.Choose);
        var s = Of("PC2", "", peers: Three);
        Assert.False(s.Allowed); Assert.False(s.Choose); Assert.Contains("si sceglie sulla postazione principale", s.Text);
        Assert.Contains("non è collegata", Of("PC2", "", connected: false, peers: P("PC2")).Text);
    }

    [Fact]
    public void SingleStation_RuleOff_OldMaster_NothingIsBlocked()
    {
        Assert.True(QtcTurn.Alone.Allowed); Assert.Equal("", QtcTurn.Alone.Text); Assert.False(QtcTurn.Alone.Net);
        var free = Of("PC3", "PC2", rule: QtcTurnRule.Free, peers: Three);
        Assert.True(free.Allowed); Assert.Equal("", free.Text);
        var old = Of("PC3", "PC2", rule: QtcTurnRule.OldMaster, peers: Three);
        Assert.True(old.Allowed); Assert.Contains("versione vecchia", old.Text);
    }

    [Fact]
    public void NetworkDown_TheChosenOneGoesOnWithAWarning_TheOthersStayOut()
    {
        var mine = Of("PC2", "PC2", connected: false, peers: P("PC2"));
        Assert.True(mine.Allowed); Assert.Contains("Rete caduta", mine.Text);
        var other = Of("PC3", "PC2", connected: false, peers: P("PC3"));
        Assert.False(other.Allowed); Assert.DoesNotContain("scollegata", other.Text);   // da qui non si sa
    }

    [Fact]
    public void JustChosen_WaitsForTheSeriesStillOnAir()
    {
        var t = Of("PC3", "PC3", peers: new[] { P("RUN"), P("PC2", "DL1ABC"), P("PC3") });
        Assert.False(t.Allowed); Assert.Contains("PC2 ha ancora una serie QTC in corso con DL1ABC", t.Text);
        Assert.True(Of("PC2", "PC2", peers: new[] { P("RUN"), P("PC2", "DL1ABC"), P("PC3", null) }).Allowed);   // la propria, e le versioni vecchie, non contano
    }

    [Fact]
    public void Change_NeverWithASeriesOpen()
    {
        var busy = new[] { P("RUN"), P("PC2", "DL1ABC"), P("PC3") };
        Assert.Contains("PC2 ha una serie QTC in corso con DL1ABC", QtcTurn.WhyNotChange("PC2", "PC3", busy));
        Assert.Null(QtcTurn.WhyNotChange("PC2", "PC2", busy));
        Assert.Null(QtcTurn.WhyNotChange("PC2", "PC3", Three));
        Assert.Null(QtcTurn.WhyNotChange("PC2", "RUN", new[] { P("RUN"), P("PC3") }));   // quella scelta è caduta
        Assert.NotNull(QtcTurn.WhyNotChange("PC2", "PC9", Three));
    }

    [Fact]
    public void NoticeAndLine()
    {
        Assert.Equal("", QtcTurn.Notice(QtcTurnRule.One, "", new[] { P("RUN") }));   // ancora da sola
        Assert.NotEqual("", QtcTurn.Notice(QtcTurnRule.One, "", Three));
        Assert.Equal("", QtcTurn.Notice(QtcTurnRule.One, "PC2", Three));
        Assert.StartsWith("PC4, che manda i QTC, è scollegata", QtcTurn.Notice(QtcTurnRule.One, "PC4", Three));
        Assert.Equal("", QtcTurn.Notice(QtcTurnRule.Free, "PC4", Three));
        Assert.Equal("", QtcTurn.Line(QtcTurnRule.Free, "RUN", "PC2", Three));
        Assert.Equal("QTC: li manda PC2, serie in corso con DL1ABC. Versione vecchia, non bloccata: OLD", QtcTurn.Line(QtcTurnRule.One, "RUN", "PC2", new[] { P("RUN"), P("PC2", "DL1ABC"), P("OLD", null) }));
    }

    // ---------- in rete ----------

    static PeerLink Link(string name, int port = 0, bool one = true, PeerLog? log = null) => new(new PeerLinkOptions
    {
        Station = name, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "WAERTTY", UsesQtc = true, QtcOneStation = one,
        Instance = Guid.NewGuid().ToString(), PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3),
        ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
    }, log ?? new PeerLog(name));

    static async Task Until(Func<bool> cond, string what)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!cond()) { if (sw.ElapsedMilliseconds > 10000) throw new TimeoutException("Attesa scaduta: " + what); await Task.Delay(10); }
    }

    [Fact]
    public async Task ChoiceReachesEveryone_ChangesOnlyBetweenSeries_AndWhenTheChosenOneFalls()
    {
        using var m = Link("RUN"); m.Start();
        using var a = Link("PC2", m.Port); a.Start();
        using var b = Link("PC3", m.Port); b.Start();
        await Until(() => a.IsConnected && b.IsConnected && m.Peers.Count == 3, "collegamento");
        Assert.All(new[] { m, a, b }, l => Assert.False(l.MayStartQtc().Allowed));
        Assert.NotEqual("", m.QtcNotice); Assert.Equal("", a.QtcNotice);
        Assert.NotNull(a.ChooseQtcSender("PC2"));                  // solo la principale

        Assert.Null(m.ChooseQtcSender("pc2"));
        await Until(() => a.QtcSender == "PC2" && b.QtcSender == "PC2", "scelta");
        Assert.True(a.MayStartQtc().Allowed); Assert.False(b.MayStartQtc().Allowed); Assert.False(m.MayStartQtc().Allowed);

        a.UpdateStatus(new StationStatus { QtcTo = "DL1ABC" });    // serie in aria
        await Until(() => m.Peers.Any(p => p.QtcTo == "DL1ABC"), "serie in corso");
        Assert.Contains("DL1ABC", m.ChooseQtcSender("PC3")); Assert.Equal("PC2", m.QtcSender);

        a.Dispose();                                               // cade: la principale ne sceglie un'altra
        await Until(() => m.Peers.Count == 2, "caduta");
        Assert.StartsWith("PC2", m.QtcNotice);
        Assert.Null(m.ChooseQtcSender("PC3"));
        await Until(() => b.MayStartQtc().Allowed, "nuova scelta");

        using var back = Link("PC2", m.Port, log: a.Log); back.Start();   // torna e trova la scelta nuova
        await Until(() => back.IsConnected, "ritorno");
        Assert.Equal("PC3", back.QtcSender); Assert.False(back.MayStartQtc().Allowed);
    }

    [Fact]
    public async Task RuleOffOnTheMaster_HoldsForEveryone()
    {
        using var m = Link("RUN", one: false); m.Start();
        using var a = Link("PC2", m.Port); a.Start();
        await Until(() => a.IsConnected, "collegamento");
        Assert.True(a.MayStartQtc().Allowed); Assert.True(m.MayStartQtc().Allowed); Assert.Equal("", a.QtcLine);
    }

    [Fact]
    public void Choice_SurvivesARestart_AndOldFilesStillLoad()
    {
        var file = Path.GetTempFileName();
        try
        {
            new PeerLog("RUN") { QtcSender = "PC2" }.Save(file);
            var l = new PeerLog("PC3"); l.Load(file); Assert.Equal("PC2", l.QtcSender);
            new PeerLog("RUN").Save(file); Assert.DoesNotContain("tcSender", File.ReadAllText(file));
            var n = new PeerLog("RUN"); n.Load(file); Assert.Equal("", n.QtcSender);
        }
        finally { File.Delete(file); }
    }

    /// <summary>Secondaria con la versione 0.9.12: resta in rete, riceve il messaggio nuovo senza danni e la principale avvisa che non è bloccata.</summary>
    [Fact]
    public async Task OldClient_IsWarnedAbout_NotRefused()
    {
        using var m = Link("RUN"); var said = new System.Collections.Concurrent.ConcurrentQueue<string>(); m.StateChanged += said.Enqueue; m.Start();
        using var tcp = new TcpClient(); await tcp.ConnectAsync(IPAddress.Loopback, m.Port);
        using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
        await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Hello, "OLD", 1, new { Station = "OLD", Contest = "WAERTTY", Proto = 1, Version = "0.9.12", Qtc = true }, ""));
        await Until(() => said.Any(s => s.Contains("non sa quale postazione manda i QTC")), "avviso");
        await Until(() => m.Peers.Any(p => p.Station == "OLD" && p.QtcTo == null), "versione vecchia");
        Assert.Contains("Versione vecchia, non bloccata: OLD", m.QtcLine);
        Assert.Null(m.ChooseQtcSender("RUN"));
        Assert.True(m.MayStartQtc().Allowed);
    }

    /// <summary>Principale con la versione vecchia: non si può scegliere, quindi non si blocca nessuno e lo si dice.</summary>
    [Fact]
    public async Task OldMaster_NothingBlocked_ButSaid()
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        try
        {
            using var c = Link("PC2", ((IPEndPoint)l.LocalEndpoint).Port); var said = new System.Collections.Concurrent.ConcurrentQueue<string>(); c.StateChanged += said.Enqueue;
            Assert.False(c.MayStartQtc().Allowed);   // non ancora collegata: non si sa chi li manda
            c.Start();
            using var tcp = await l.AcceptTcpClientAsync();
            using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
            long seq = 0;
            while (PeerProtocol.Decode((await rd.ReadLineAsync())!, "", 0, out _) is { } e)
            {
                if (e.T == PeerProtocol.Hello) await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Welcome, "RUN", ++seq, new { Station = "RUN", Contest = "WAERTTY", Rules = "x", Qtc = true }, ""));
                if (e.T != PeerProtocol.Sync) continue;
                await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Sync, "RUN", ++seq, new PeerProtocol.SyncBody { Final = true }, ""));
                break;
            }
            await Until(() => c.IsConnected && said.Any(s => s.Contains("non fa scegliere chi manda i QTC")), "avviso");
            Assert.Equal(QtcTurnRule.OldMaster, c.QtcTurnRule); Assert.True(c.MayStartQtc().Allowed);
        }
        finally { l.Stop(); }
    }
}
