// YA-CONTEST — GPL-3.0-or-later
// La postazione principale cade: una secondaria prende il suo posto, le altre la trovano, e la vecchia che torna non fa danni.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class MasterChangeTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 3, 0, 0, DateTimeKind.Utc);
    static Qso Q(long id, string call, int nr, int min = 0) => new() { Id = id, Call = call, Band = "20", Mode = Mode.CW, TimeUtc = T0.AddMinutes(min), SentNr = nr };

    static int FreeUdp() { using var u = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)); return ((IPEndPoint)u.Client.LocalEndPoint!).Port; }
    static readonly Dictionary<string, int> Udp = new() { ["A"] = FreeUdp(), ["B"] = FreeUdp(), ["C"] = FreeUdp() };

    static PeerLink Link(PeerLog log, int masterPort = 0, string contest = "CQWWCW", string secret = "", string call = "")
    {
        var l = new PeerLink(new PeerLinkOptions
        {
            Station = log.Station, IsMaster = masterPort == 0, Port = masterPort, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = contest, Secret = secret, LogCall = call,
            Instance = Guid.NewGuid().ToString(), PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3),
            ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
            Discovery = true, DiscoveryPort = Udp[log.Station], DiscoveryInterval = TimeSpan.FromMilliseconds(100),
            DiscoveryTargets = Udp.Values.Select(p => new IPEndPoint(IPAddress.Loopback, p)).ToList(),
        }, log);
        l.Start();
        return l;
    }
    static async Task Until(Func<bool> f, string what)
    {
        for (int i = 0; i < 1000 && !f(); i++) await Task.Delay(10);
        Assert.True(f(), what);
    }
    static string Calls(PeerLog l) => string.Join(" ", l.Qsos().Select(q => q.Call).OrderBy(x => x));

    [Fact]
    public async Task SecondaryTakesOver_OthersFollow_OldMasterAsks_NothingTwice()
    {
        PeerLog la = new("A"), lb = new("B"), lc = new("C");
        var a = Link(la); a.PublishAdd(Q(1, "K1A", 1));
        var b = Link(lb, a.Port);
        using var c = Link(lc, a.Port);
        await Until(() => b.IsConnected && c.IsConnected && lb.Count == 1 && lc.Count == 1, "collegate");
        Assert.Null(b.DownSinceUtc);

        a.Dispose();
        await Until(() => b.DownSinceUtc != null && c.DownSinceUtc != null, "rete caduta");
        Assert.Equal("A", b.MasterStation);
        b.PublishAdd(Q(2, "K2B", 2, 5)); c.PublishAdd(Q(2, "K2C", 2, 6));   // ognuna col suo contatore

        // B diventa principale, come fa il pulsante
        b.Dispose(); lb.Term++;
        string moved = ""; c.MasterMoved += m => moved = m.Station;
        using var b2 = Link(lb);
        await Until(() => c.IsConnected && lb.Count == 3 && lc.Count == 3, "C trova B");
        Assert.Equal("B", moved); Assert.Equal(1, lc.Term); Assert.Null(c.DownSinceUtc);
        Assert.Equal("K1A K2B K2C", Calls(lc));
        var clash = Assert.Single(SerialClashes.Find(lb.Snapshot(), false, T0));
        Assert.Equal("002: K2B (B 03:05), K2C (C 03:06)", clash.ToString());

        // A torna e crede di essere ancora la principale: si accorge di B, B non si disturba
        var a2 = Link(la);
        await Until(() => a2.Rival?.Station == "B", "A si accorge di B");
        Assert.Null(b2.Rival); Assert.True(c.IsConnected);
        int port = a2.Rival!.Port;
        a2.PublishAdd(Q(2, "K3A", 3, 20));
        a2.Dispose();
        using var a3 = Link(la, port);
        await Until(() => a3.IsConnected && la.Count == 4 && lc.Count == 4, "A secondaria, log uniti");
        Assert.Equal("K1A K2B K2C K3A", Calls(la)); Assert.Equal(Calls(la), Calls(lb)); Assert.Equal(1, la.Term);
    }

    [Fact]
    public async Task KeepMaster_TurnsTheQuestionToTheOther_AndSecondariesRefuseTheOldOne()
    {
        PeerLog la = new("A"), lb = new("B") { Term = 1 }, lc = new("C") { Term = 1 };
        using var a = Link(la); using var b = Link(lb);
        await Until(() => a.Rival?.Station == "B", "A chiede");
        // C ha già lavorato con B: la vecchia principale non la prende
        string state = "";
        using var c = Link(lc, a.Port); c.StateChanged += s => { if (s.Contains("rifiutato")) state = s; };
        await Until(() => c.IsConnected && c.MasterStation == "B", "C va da B");
        a.KeepMaster();
        Assert.Equal(2, la.Term);
        await Until(() => b.Rival?.Station == "A", "adesso chiede B");
        Assert.Null(a.Rival);
    }

    [Fact]
    public async Task OtherContestOrSecret_IsNotARival()
    {
        using var a = Link(new PeerLog("A"));
        using var b = Link(new PeerLog("B") { Term = 5 }, contest: "CQWWSSB");
        using var c = Link(new PeerLog("C") { Term = 5 }, secret: "x");
        await Task.Delay(500);
        Assert.Null(a.Rival); Assert.Null(b.Rival);
    }

    /// <summary>Due PC lasciati «principale», ognuno con la parola che si è creato: sono della stessa stazione, e lo si dice.</summary>
    [Fact]
    public async Task OtherSecret_SameCallAndContest_IsARival()
    {
        using var a = Link(new PeerLog("A"), secret: "x", call: "IC8TEM"); using var b = Link(new PeerLog("B") { Term = 5 }, secret: "y", call: "ic8tem");
        await Until(() => a.Rival?.Station == "B", "A se ne accorge"); Assert.Null(b.Rival);
    }

    [Fact]
    public void Term_IsSavedWithTheLog_AndDecides()
    {
        var f = Path.Combine(Path.GetTempPath(), "yacontest-term-" + Guid.NewGuid().ToString("N") + ".json");
        try { new PeerLog("A") { Term = 3 }.Save(f); var l = new PeerLog("A"); l.Load(f); Assert.Equal(3, l.Term); }
        finally { File.Delete(f); }
        DiscoveredMaster M(long term, string inst) => new("B", "X", "h", 1, "", false, T0) { Term = term, Instance = inst };
        Assert.True(M(2, "a").Beats(1, "b")); Assert.False(M(1, "b").Beats(2, "a"));
        Assert.True(M(1, "b").Beats(1, "a")); Assert.False(M(1, "a").Beats(1, "b"));   // due promosse insieme: una sola chiede
    }

    [Fact]
    public void SerialClashes_OnlyBetweenStations_AndOnlyFromTheOutageOn()
    {
        SharedQso R(string st, Qso q) => new() { Gid = st + q.Id, Origin = st, Qso = q };
        var x = Q(3, "K5", 7, 30); x.XQso = true;
        var log = new[] { R("A", Q(1, "K1", 7)), R("A", Q(2, "K2", 7, 30)), R("B", x), R("A", Q(3, "K3", 8)), R("B", Q(4, "K4", 8)) };
        Assert.Empty(SerialClashes.Find(log, false, T0.AddMinutes(10)));
        Assert.Equal(8, Assert.Single(SerialClashes.Find(log, false, T0)).Nr);
        var other = Q(4, "K4", 8); other.Band = "40";
        Assert.Empty(SerialClashes.Find(new[] { log[3], R("B", other) }, true, T0));
    }
}
