// YA-CONTEST — GPL-3.0-or-later
// Un operatore con due PC: il messaggio di un QSO interrompe il CQ dell'altra radio, e dietro un altro QSO aspetta.
using System.Collections.Concurrent;
using System.Net;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class QsoBeatsCqTests
{
    static readonly InterlockRules One = InterlockPresets.CqWwMultiSingle with { MultStationAllowed = false, MinTimeOnBand = TimeSpan.Zero, MaxSignals = 1, SingleOperator = true };
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);

    static (TransmitInterlock I, List<string> Stops) New(InterlockRules r)
    {
        var i = new TransmitInterlock(r, () => Array.Empty<TxLogEntry>(), () => T0);
        var stops = new List<string>();
        i.CqMustStop += (who, other) => stops.Add(who + "<" + other);
        return (i, stops);
    }
    static TxRequest Req(string st, string band, bool? cq) => new(st, band, 1, null, Mode.CW, cq);

    [Fact]
    public void QsoStopsTheCq_ThenItIsItsTurn()
    {
        var (i, stops) = New(One);
        Assert.True(i.Request(Req("A", "20", true)).Allowed);
        var d = i.Request(Req("B", "40", false));
        Assert.False(d.Allowed); Assert.True(d.Wait); Assert.Equal("A", d.By);
        Assert.Equal(new[] { "A<B" }, stops);
        i.Release("A");
        Assert.True(i.Request(Req("B", "40", false)).Allowed);
    }

    [Fact]
    public void QsoWaitsForAQso_AndCqNeitherWaitsNorStops()
    {
        var (i, stops) = New(One);
        Assert.True(i.Request(Req("A", "20", false)).Allowed);
        Assert.True(i.Request(Req("A", "20", true)).Allowed);      // CQ in coda dietro il messaggio: il permesso resta di QSO
        Assert.True(i.Request(Req("B", "40", false)).Wait);
        var cq = i.Request(Req("B", "40", true));
        Assert.False(cq.Allowed); Assert.False(cq.Wait);
        Assert.Empty(stops);
    }

    [Fact]
    public void QsoQueuedBehindTheCq_ProtectsIt()
    {
        var (i, stops) = New(One);
        i.Request(Req("A", "20", true)); i.Request(Req("A", "20", false));
        Assert.True(i.Request(Req("B", "40", false)).Wait);
        Assert.Empty(stops);
    }

    [Fact]
    public void OldVersionsAndMultiOperator_AsBefore()
    {
        var (i, stops) = New(One);
        i.Request(Req("A", "20", null));
        Assert.True(i.Request(Req("B", "40", false)).Wait);        // la versione vecchia non si può fermare, ma la sua fine sì che si aspetta
        Assert.False(i.Request(Req("B", "40", null)).Wait);        // TUNE, o richiesta di una versione vecchia
        var (m, s2) = New(One with { SingleOperator = false });
        m.Request(Req("A", "20", true));
        Assert.False(m.Request(Req("B", "40", false)).Wait);
        Assert.Empty(stops); Assert.Empty(s2);
    }

    /// <summary>Via rete, nei due versi: il CQ riceve l'ordine una volta, e non lo riceve se intanto è diventato un messaggio di QSO.</summary>
    [Fact]
    public async Task OverTheNetwork_BothWays()
    {
        PeerLink NewLink(string st, int port) => new(new PeerLinkOptions
        { Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, Rules = One });
        async Task<bool> Until(Func<bool> f) { for (int n = 0; n < 500 && !f(); n++) await Task.Delay(10); return f(); }
        var stops = new ConcurrentQueue<string>();
        using var m = NewLink("A", 0); m.CqPreempted += o => stops.Enqueue("A<" + o);
        m.Start();
        using var c = NewLink("B", m.Port); c.CqPreempted += o => stops.Enqueue("B<" + o);
        c.Start();
        Assert.True(await Until(() => c.IsConnected));

        Assert.True((await c.RequestTransmitAsync("40", mode: Mode.CW, cq: true)).Allowed);
        Assert.True((await m.RequestTransmitAsync("20", mode: Mode.CW, cq: false)).Wait);
        Assert.True(m.OthersOnAir);
        Assert.True(await Until(() => stops.Count == 1));
        c.ReleaseTransmit();
        Assert.True(await Until(() => !m.OthersOnAir));
        Assert.True((await m.RequestTransmitAsync("20", mode: Mode.CW, cq: true)).Allowed);

        var d = await c.RequestTransmitAsync("40", mode: Mode.CW, cq: false);
        Assert.True(d.Wait); Assert.Equal("A", d.By);
        Assert.Equal(new[] { "B<A", "A<B" }, stops.ToArray());
        await m.RequestTransmitAsync("20", mode: Mode.CW, cq: false);
        Assert.True((await c.RequestTransmitAsync("40", mode: Mode.CW, cq: false)).Wait);
        Assert.True(await Until(() => c.OthersOnAir));
        m.ReleaseTransmit();
        Assert.True(await Until(() => !c.OthersOnAir));
        Assert.True((await c.RequestTransmitAsync("40", mode: Mode.CW, cq: false)).Allowed);
        Assert.Equal(2, stops.Count);
    }
}
