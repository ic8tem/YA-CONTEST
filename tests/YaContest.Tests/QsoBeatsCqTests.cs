// YA-CONTEST — GPL-3.0-or-later
// Il messaggio di un QSO interrompe il CQ dell'altra radio; con un operatore solo dietro un altro QSO aspetta, con più operatori
// il CQ automatico aspetta che il QSO dell'altra postazione sia finito.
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
    public void OldVersions_AsBefore()
    {
        var (i, stops) = New(One);
        i.Request(Req("A", "20", null));
        Assert.True(i.Request(Req("B", "40", false)).Wait);        // la versione vecchia non si può fermare, ma la sua fine sì che si aspetta
        Assert.False(i.Request(Req("B", "40", null)).Wait);        // TUNE, o richiesta di una versione vecchia
        Assert.Empty(stops);
    }

    [Fact]
    public void MultiOperator_TheQsoStopsTheCq_ButDoesNotQueueBehindAQso()
    {
        foreach (var rules in new[] { One with { SingleOperator = false }, InterlockPresets.Unlimited })
        {
            var (m, stops) = New(rules);
            m.Request(Req("A", "2", true));
            var d = m.Request(Req("B", "2", false));
            Assert.True(d.Wait); Assert.Equal(new[] { "A<B" }, stops);
            Assert.Null(TxBan.From(rules, d, "2", Mode.SSB));          // niente «TX VIETATO» per un CQ che lascia il posto
            Assert.False(m.Request(Req("B", "2", true)).Wait);         // CQ contro CQ: come prima
            m.Release("A"); m.Request(Req("A", "2", false));
            d = m.Request(Req("B", "2", false));
            Assert.False(d.Allowed); Assert.False(d.Wait);
            Assert.NotNull(TxBan.From(rules, d, "2", Mode.SSB));
            Assert.Single(stops);
        }
    }

    [Fact]
    public void QsoTrack_FromTheFirstMessageToTheEmptyField()
    {
        var q = new QsoTrack();
        Assert.Equal("", q.Update(T0, "IK8ABC", 144250, false));               // scritto ma non ancora chiamato
        Assert.Equal("", q.Update(T0, "IK", 144250, true));
        Assert.Equal("IK8ABC", q.Update(T0, "IK8ABC", 144250, true));
        Assert.Equal("IK8ABD", q.Update(T0.AddSeconds(20), "IK8ABD", 144250.2, false));   // ascolta; nominativo corretto
        Assert.Equal("", q.Update(T0.AddSeconds(21), "", 144250, true));        // registrato: il TU finale non è più «in QSO»
        Assert.Equal("", q.Update(T0.AddSeconds(22), "IK8ABD", 144250, false));
        q.Update(T0.AddSeconds(30), "DL1ABC", 144250, true);
        Assert.Equal("", q.Update(T0.AddSeconds(31), "OK1ABC", 144280, false)); // passato a un altro spot
        q.Update(T0.AddSeconds(40), "DL1ABC", 144250, true);
        Assert.Equal("DL1ABC", q.Update(T0.AddSeconds(85), "DL1ABC", 144250, false));
        Assert.Equal("", q.Update(T0.AddSeconds(86), "DL1ABC", 144250, false)); // nominativo dimenticato nel campo
    }

    [Fact]
    public void AutoCq_WaitsForTheOthersQso_OnTheSameSignalOnly()
    {
        StationStatus St(string st, string band, string qso, Mode m = Mode.SSB) => new() { Station = st, Band = band, QsoCall = qso, Mode = m };
        (string, string)? W(InterlockRules r, StationStatus[] peers, params TxLease[] air) => CqTurn.WaitsFor(r, "A", "2", 1, Mode.SSB, peers, air, T0);
        TxLease Air(string st, string band, bool? cq) => new(st, band, 1, TxRole.Run, T0, T0.AddSeconds(15), Mode.SSB, cq);
        var u = InterlockPresets.Unlimited;
        Assert.Equal(("B", "DL1ABC"), W(u, new[] { St("A", "2", "IK8XYZ"), St("B", "2", "DL1ABC") }));
        Assert.Null(W(u, new[] { St("A", "2", "IK8XYZ"), St("B", "2", ""), St("C", "70cm", "DL1ABC") }));
        Assert.Null(W(u with { SignalPerMode = true }, new[] { St("B", "2", "DL1ABC", Mode.CW) }));       // un segnale per modo: non si disturbano
        Assert.Null(W(One, new[] { St("B", "2", "DL1ABC") }));                                             // un operatore solo: decide lui
        Assert.Equal(("B", ""), W(u, Array.Empty<StationStatus>(), Air("B", "2", false)));                 // il TU finale, a campo già vuoto
        Assert.Null(W(u, Array.Empty<StationStatus>(), Air("B", "2", true), Air("A", "2", false)));        // un altro CQ, o la propria trasmissione
        Assert.Null(W(u, Array.Empty<StationStatus>(), Air("B", "70cm", false)));
        Assert.Equal(("B", ""), W(One with { SingleOperator = false }, Array.Empty<StationStatus>(), Air("B", "70cm", false)));   // un segnale in tutto
    }

    /// <summary>Lo stato «in QSO» arrivato dalla rete ferma il CQ automatico, e a campo vuoto lo lascia ripartire.</summary>
    [Fact]
    public async Task MultiOperator_OverTheNetwork()
    {
        PeerLink NewLink(string st, int port) => new(new PeerLinkOptions
        { Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, Rules = InterlockPresets.Unlimited });
        async Task<bool> Until(Func<bool> f) { for (int n = 0; n < 500 && !f(); n++) await Task.Delay(10); return f(); }
        using var m = NewLink("A", 0); m.Start();
        using var c = NewLink("B", m.Port); var stops = new ConcurrentQueue<string>(); c.CqPreempted += stops.Enqueue; c.Start();
        Assert.True(await Until(() => c.IsConnected));
        foreach (var (qso, cq) in new[] { (m, c), (c, m) })
        {
            Assert.Null(cq.CqWaitsFor("2", 1, Mode.SSB));
            qso.UpdateStatus(new StationStatus { Band = "2", Mode = Mode.SSB, QsoCall = "DL1ABC" });
            Assert.True(await Until(() => cq.CqWaitsFor("2", 1, Mode.SSB)?.Call == "DL1ABC"));
            Assert.Null(cq.CqWaitsFor("70cm", 1, Mode.SSB));
            qso.UpdateStatus(new StationStatus { Band = "2", Mode = Mode.SSB });
            Assert.True(await Until(() => cq.CqWaitsFor("2", 1, Mode.SSB) == null));
        }
        Assert.True((await c.RequestTransmitAsync("2", mode: Mode.SSB, cq: true)).Allowed);
        Assert.True(c.CallingCq);
        Assert.True((await m.RequestTransmitAsync("2", mode: Mode.SSB, cq: false)).Wait);
        Assert.True(await Until(() => stops.Count == 1));
        c.ReleaseTransmit();
        Assert.True(await Until(() => !m.OthersOnAir));
        Assert.True((await m.RequestTransmitAsync("2", mode: Mode.SSB, cq: false)).Allowed);
    }

    /// <summary>Tre postazioni: il messaggio di B parte appena A smette di chiamare, anche se C trasmette su un'altra banda.</summary>
    [Fact]
    public async Task MultiOperator_WaitsOnlyForTheOneInTheWay()
    {
        PeerLink NewLink(string st, int port) => new(new PeerLinkOptions
        { Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, Rules = InterlockPresets.Unlimited });
        async Task<bool> Until(Func<bool> f) { for (int n = 0; n < 500 && !f(); n++) await Task.Delay(10); return f(); }
        using var a = NewLink("A", 0); a.Start();
        using var b = NewLink("B", a.Port); b.Start(); using var c = NewLink("C", a.Port); c.Start();
        Assert.True(await Until(() => b.IsConnected && c.IsConnected));
        Assert.True((await a.RequestTransmitAsync("20", mode: Mode.CW, cq: true)).Allowed);
        Assert.True((await c.RequestTransmitAsync("40", mode: Mode.CW, cq: false)).Allowed);
        Task<TxDecision> Ask() => b.RequestTransmitAsync("20", mode: Mode.CW, cq: false);
        var end = DateTime.UtcNow.AddSeconds(5);
        var go = CqTurn.WaitAsync(await Ask(), Ask, b.OnAir, _ => DateTime.UtcNow > end ? "tardi" : null);
        await Task.Delay(200); Assert.False(go.IsCompleted);
        a.ReleaseTransmit();
        var d = await go; Assert.True(d.Allowed, d.Reason); Assert.True(b.OthersOnAir);
        Assert.Equal("tolto", (await CqTurn.WaitAsync(new TxDecision(false) { Wait = true, By = "C" }, Ask, b.OnAir, _ => "tolto")).Reason);
    }

    /// <summary>Mentre si aspettava la radio è andata altrove: il permesso si restituisce. Senza motivo, o se il permesso non c'è, non si tocca niente.</summary>
    [Fact]
    public async Task Dopo_lattesa_si_ricontrolla_prima_di_trasmettere()
    {
        int resi = 0, visti = 0; Func<Task<string?>> Why(string? w) => () => { visti++; return Task.FromResult(w); };
        var d = await CqTurn.RecheckAsync(new TxDecision(true), Why("il MAIN è altrove"), () => resi++);
        Assert.Equal((false, "il MAIN è altrove", 1), (d.Allowed, d.Reason, resi));
        Assert.True((await CqTurn.RecheckAsync(new TxDecision(true), Why(null), () => resi++)).Allowed); Assert.Equal(1, resi);
        visti = 0; Assert.Equal("tolto", (await CqTurn.RecheckAsync(TxDecision.Deny("tolto"), Why("altro"), () => resi++)).Reason); Assert.Equal((0, 1), (visti, resi));
    }

    [Fact]
    public void QsoTrack_TheWaitCounts()
    {
        var q = new QsoTrack { Waiting = true };
        Assert.Equal("DL1ABC", q.Update(T0, "DL1ABC", 14025, false)); Assert.Equal("DL1ABC", q.Update(T0.AddSeconds(60), "DL1ABC", 14025, false));
        q.Waiting = false; Assert.Equal("", q.Update(T0.AddSeconds(106), "DL1ABC", 14025, false));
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
