// YA-CONTEST — GPL-3.0-or-later
// Un PC col log sbagliato si collega alla rete: si chiede prima di scambiare anche un solo QSO.
using System.Collections.Concurrent;
using System.Net;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerLogCheckTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 3, 0, 0, DateTimeKind.Utc);
    static LogSummary L(string id, string call, int n, DateTime? from = null, double hours = 5) => new(id, call, n, from, from?.AddHours(hours));

    [Fact]
    public void WhenItAsks_AndWhenNot()
    {
        var net = L("net", "IC8TEM", 100, T0);
        Assert.Null(LogCheck.Compare(L("x", "IC8TEM", 50, T0.AddHours(2)), net));
        Assert.Null(LogCheck.Compare(L("x", "IC8TEM", 50, T0.AddHours(7)), net));                     // due ore di pausa: stessa gara
        Assert.Contains("nominativo", LogCheck.Compare(L("x", "K1ABC", 0), net)!.Reason);              // nominativo diverso: si chiede sempre, anche coi log vuoti
        Assert.Contains("nominativo", LogCheck.Compare(L("x", "K1ABC", 9, T0.AddYears(-1)), L("net", "IC8TEM", 0))!.Reason);
        Assert.Null(LogCheck.Compare(L("x", "IC8TEM", 0), net)); Assert.Null(LogCheck.Compare(L("x", "", 0), net));
        Assert.Null(LogCheck.Compare(L("net", "IC8TEM", 50, T0.AddYears(-1)), net));                  // già uniti una volta
        Assert.Contains("nominativo", LogCheck.Compare(L("x", "IQ8XX", 50, T0), net)!.Reason);
        Assert.Contains("ore", LogCheck.Compare(L("x", "ic8tem", 50, T0.AddYears(-1)), net)!.Reason);  // l'anno scorso
        Assert.Contains("ore", LogCheck.Compare(L("x", "", 50, T0.AddHours(-9)), net)!.Reason);        // prove del giorno prima
        Assert.Equal("IC8TEM, 100 QSO dal 28/11/2026 03:00 al 28/11/2026 08:00", net.ToString());
    }

    static Qso Q(long id, string call, DateTime t) => new() { Id = id, Call = call, Band = "20", Mode = Mode.CW, TimeUtc = t, SentNr = (int)id };
    static PeerLink Link(PeerLog log, int port = 0, string call = "IC8TEM") => new(new PeerLinkOptions
    {
        Station = log.Station, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "CQWWCW", LogCall = call, Instance = Guid.NewGuid().ToString(),
        PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3), ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
    }, log);
    static async Task Until(Func<bool> f, string what) { for (int i = 0; i < 500 && !f(); i++) await Task.Delay(10); Assert.True(f(), what); }

    [Fact]
    public async Task NothingIsExchanged_UntilTheOperatorMerges_ThenNeverAsksAgain()
    {
        PeerLog la = new("A"), lb = new("B");
        using var a = Link(la); a.Start(); a.PublishAdd(Q(1, "K1NEW", T0));
        lb.RecordLocal(PeerChangeKind.Added, Q(1, "K1OLD", T0.AddYears(-1)), 1);
        var b = Link(lb, a.Port);
        var asked = new ConcurrentQueue<LogDifference>(); b.JoinAsked += asked.Enqueue;
        b.Start();
        await Until(() => asked.Count == 1, "chiede");
        Assert.Equal((1, 1), (asked.First().Mine.Qsos, asked.First().Theirs.Qsos));
        a.PublishAdd(Q(2, "K2NEW", T0.AddMinutes(5))); b.PublishAdd(Q(2, "K2OLD", T0.AddYears(-1)));
        Assert.Null(await b.RequestSerialAsync("20"));                                          // il progressivo è ancora quello di qui
        Assert.True((await b.RequestTransmitAsync("20", mode: Mode.CW)).Allowed);               // l'interlock invece vale già
        Assert.True(a.Interlock!.Holders.Any(h => h.Station == "B"));
        await Task.Delay(300);
        Assert.Equal(2, la.Count); Assert.Equal(2, lb.Count); Assert.False(b.IsConnected); Assert.Null(b.DownSinceUtc);

        b.Join();
        await Until(() => b.IsConnected && la.Count == 4 && lb.Count == 4, "uniti");
        Assert.Equal(la.LogId, lb.LogId);
        b.Dispose();
        using var b2 = Link(lb, a.Port); b2.JoinAsked += asked.Enqueue; b2.Start();
        await Until(() => b2.IsConnected, "ricollegata");
        Assert.Single(asked);
    }

    /// <summary>Log vuoto: con lo stesso nominativo entra subito, con un altro si chiede (D5: nominativo diverso = si chiede sempre).</summary>
    [Fact]
    public async Task EmptyLog_JoinsAtOnce_UnlessTheCallIsAnother()
    {
        PeerLog la = new("A"), lb = new("B"), lc = new("C");
        using var a = Link(la); a.Start(); a.PublishAdd(Q(1, "K1NEW", T0));
        using var b = Link(lb, a.Port); int asked = 0; b.JoinAsked += _ => asked++; b.Start();
        await Until(() => b.IsConnected && lb.Count == 1, "collegata");
        Assert.Equal(0, asked); Assert.Equal(la.LogId, lb.LogId);
        using var c = Link(lc, a.Port, "IQ8XX"); c.Start();
        await Until(() => c.JoinPending != null, "chiede"); Assert.Equal(0, lc.Count); Assert.Null(c.DownSinceUtc);
        c.Join();
        await Until(() => c.IsConnected && lc.Count == 1, "unita"); Assert.Equal(la.LogId, lc.LogId);
    }

    /// <summary>Un messaggio senza il riassunto del log (versione vecchia) si legge come prima.</summary>
    [Fact]
    public void OldVersion_HasNoSummary()
    {
        Assert.Null(new PeerProtocol.Envelope { B = "{\"station\":\"B\",\"qtc\":true}" }.Body<PeerProtocol.HelloBody>()!.Log);
        Assert.Null(new PeerProtocol.Envelope { B = "{\"station\":\"A\",\"rules\":\"x\"}" }.Body<PeerProtocol.WelcomeBody>()!.Log);
        var f = Path.Combine(Path.GetTempPath(), "yacontest-logid-" + Guid.NewGuid().ToString("N") + ".json");
        try { var l = new PeerLog("A"); l.Save(f); var r = new PeerLog("A"); r.Load(f); Assert.Equal(l.LogId, r.LogId); }
        finally { File.Delete(f); }
    }
}
