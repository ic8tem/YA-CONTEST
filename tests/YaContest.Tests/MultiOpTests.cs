// YA-CONTEST — GPL-3.0-or-later
using System.Collections.Concurrent;
using System.Net;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class MultiOpTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);
    static TxLogEntry E(int min, string band, int tx = 1, bool newMult = false, int sec = 0) => new(T0.AddMinutes(min).AddSeconds(sec), band, tx, newMult, "K1ABC");
    static TxLease L(string st, string band, int tx = 1) => new(st, band, tx, TxRole.Run, T0, T0.AddHours(1));

    // ---------- motore delle regole ----------

    [Fact]
    public void MultiSingle_TwoStationsRacingForTx_OnlyOneGetsIt()
    {
        var log = new List<TxLogEntry>();
        var il = new TransmitInterlock(InterlockPresets.CqWwMultiSingle, () => log, () => T0);
        Assert.True(il.Request(new TxRequest("RUN1", "20")).Allowed);
        var d = il.Request(new TxRequest("RUN2", "40"));
        Assert.False(d.Allowed);
        Assert.Contains("RUN1 sta trasmettendo", d.Reason);
        il.Release("RUN1");
        Assert.True(il.Request(new TxRequest("RUN2", "40")).Allowed);

        // gara vera fra thread: un solo vincitore
        var il2 = new TransmitInterlock(InterlockPresets.IaruHfMultiSingle, () => log, () => T0);
        var wins = new ConcurrentBag<string>();
        Parallel.For(0, 16, i => { if (il2.Request(new TxRequest("ST" + i, i % 2 == 0 ? "20" : "40")).Allowed) wins.Add("ST" + i); });
        Assert.Single(wins);
        Assert.Single(il2.Holders);
    }

    [Fact]
    public void TenMinuteRule_Boundary()
    {
        var r = InterlockPresets.CqWwMultiSingle;
        var log = new List<TxLogEntry> { E(0, "15"), E(3, "20"), E(5, "20"), E(11, "20") };   // sui 20 dalle 12:03
        var deny = InterlockEngine.CanTransmit(r, new TxRequest("RUN1", "40"), log, Array.Empty<TxLease>(), T0.AddMinutes(12).AddSeconds(59));
        Assert.False(deny.Allowed);
        Assert.Contains("12:03", deny.Reason);
        Assert.Contains("12:13", deny.Reason);
        Assert.Equal(T0.AddMinutes(13), deny.RetryAtUtc);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("RUN1", "40"), log, Array.Empty<TxLease>(), T0.AddMinutes(13)).Allowed);
        // restare sulla stessa banda è sempre permesso
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("RUN1", "20"), log, Array.Empty<TxLease>(), T0.AddMinutes(4)).Allowed);
        // un altro computer della stessa multi-singolo è lo stesso trasmettitore: anche lui è vincolato
        Assert.False(InterlockEngine.CanTransmit(InterlockPresets.IaruHfMultiSingle, new TxRequest("SP", "40", Tx: 3), log, Array.Empty<TxLease>(), T0.AddMinutes(6)).Allowed);
    }

    [Fact]
    public void MultStation_OnlyNewMultipliers_OnAnotherBand()
    {
        var r = InterlockPresets.CqWwMultiSingle;
        var log = new List<TxLogEntry> { E(0, "20") };
        var run = new[] { L("RUN", "20") };
        var now = T0.AddMinutes(30);
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("MULT", "20", 2, true), log, run, now).Allowed);
        var notMult = InterlockEngine.CanTransmit(r, new TxRequest("MULT", "15", 2, false), log, run, now);
        Assert.False(notMult.Allowed);
        Assert.Contains("nuovi moltiplicatori", notMult.Reason);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("MULT", "15", 2, true), log, run, now).Allowed);
        var unknown = InterlockEngine.CanTransmit(r, new TxRequest("MULT", "15", 2, null), log, run, now);
        Assert.True(unknown.Allowed);
        Assert.NotEqual("", unknown.Warning);
        // la mult ha la sua regola dei 10 minuti
        var log2 = new List<TxLogEntry> { E(0, "20"), E(25, "15", 2, true) };
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("MULT", "10", 2, true), log2, run, T0.AddMinutes(30)).Allowed);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("MULT", "10", 2, true), log2, run, T0.AddMinutes(35)).Allowed);
        // senza stazione mult (IARU) il TX2 conta come la run: occupato
        Assert.False(InterlockEngine.CanTransmit(InterlockPresets.IaruHfMultiSingle, new TxRequest("MULT", "15", 2, true), log, run, now).Allowed);
    }

    [Fact]
    public void MultiTwo_BandChangesPerClockHour()
    {
        var r = InterlockPresets.CqWwMultiTwo;
        var log = new List<TxLogEntry> { E(50, "40"), E(55, "20") };       // 12:55: un cambio nell'ora delle 12 (non conta alle 13)
        var bands = new[] { "15", "10", "15", "10", "15", "10", "15", "10" }; // 8 cambi fra le 13:00 e le 13:40
        for (int i = 0; i < bands.Length; i++) log.Add(E(60 + i * 5, bands[i]));
        log.Add(E(61, "80", tx: 2));
        var at = T0.AddMinutes(110);                                          // 13:50
        var d = InterlockEngine.CanTransmit(r, new TxRequest("TX1", "20", 1), log, Array.Empty<TxLease>(), at);
        Assert.False(d.Allowed);
        Assert.Contains("8 cambi", d.Reason);
        Assert.Equal(T0.AddHours(2), d.RetryAtUtc);
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("TX1", "10", 1), log, Array.Empty<TxLease>(), at).Allowed);   // stessa banda
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("TX2", "20", 2), log, Array.Empty<TxLease>(), at).Allowed);   // TX2 ha i suoi cambi
        Assert.True(InterlockEngine.CanTransmit(r, new TxRequest("TX1", "20", 1), log, Array.Empty<TxLease>(), T0.AddHours(2)).Allowed);
        // due segnali sulla stessa banda: no; terzo trasmettitore: no
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("TX2", "10", 2), log, new[] { L("TX1", "10") }, at).Allowed);
        Assert.False(InterlockEngine.CanTransmit(r, new TxRequest("TX3", "160", 3), log, Array.Empty<TxLease>(), at).Allowed);

        var v = InterlockEngine.Audit(r, log.Append(E(116, "40")));    // nono cambio alle 13:56
        Assert.Single(v, x => x.Kind == ViolationKind.BandChangesPerHour);
    }

    [Fact]
    public void Token_TimesOut_WhenPeerDisappears()
    {
        var now = T0;
        var il = new TransmitInterlock(InterlockPresets.WwDigiMultiOne, () => Array.Empty<TxLogEntry>(), () => now) { LeaseTimeout = TimeSpan.FromSeconds(5) };
        var changes = 0;
        il.HoldersChanged += _ => changes++;
        Assert.True(il.Request(new TxRequest("A", "20")).Allowed);
        now = now.AddSeconds(4);
        Assert.True(il.Renew("A"));
        now = now.AddSeconds(4);                     // rinnovato: ancora valido
        Assert.False(il.Request(new TxRequest("B", "40")).Allowed);
        now = now.AddSeconds(2);                     // 6 s dall'ultimo rinnovo: scaduto
        Assert.True(il.Request(new TxRequest("B", "40")).Allowed);
        Assert.Equal("B", Assert.Single(il.Holders).Station);
        il.StationLost("B");
        Assert.Empty(il.Holders);
        Assert.True(changes >= 3);
    }

    [Fact]
    public void Audit_FindsViolations()
    {
        var log = new List<TxLogEntry>
        {
            E(0, "20"), E(5, "40"),                   // run cambia dopo 5 minuti
            E(20, "20", 2, false),                    // mult sulla banda della run? la run è sui 40: no; ma non è un nuovo molt
            E(21, "40", 2, true),                     // mult sui 40 = banda della run
        };
        var v = InterlockEngine.Audit(InterlockPresets.CqWwMultiSingle, log);
        Assert.Contains(v, x => x.Kind == ViolationKind.TenMinuteRule && x.Tx == 1);
        Assert.Contains(v, x => x.Kind == ViolationKind.MultNotNewMultiplier);
        Assert.Contains(v, x => x.Kind == ViolationKind.MultOnRunBand);
        Assert.Contains(v, x => x.Kind == ViolationKind.TenMinuteRule && x.Tx == 2);   // mult dai 20 ai 40 dopo 1 minuto
        Assert.Empty(InterlockEngine.Audit(InterlockPresets.Unlimited, log));
        Assert.Contains(InterlockPresets.All, p => p.Name == "CQ WPX Multi-Single");
        Assert.Same(InterlockPresets.CqWwMultiTwo, InterlockPresets.ByName("cq ww multi-two"));
    }

    // ---------- collegamento fra istanze ----------

    /// <summary>Un "log locale" minimo come ContestSession: Id assegnati in proprio, applica i cambiamenti remoti.</summary>
    sealed class Side
    {
        public readonly ConcurrentDictionary<long, Qso> Qsos = new();
        long _next = 1;
        public PeerLink Link = null!;
        public PeerLog PLog;
        public Side(string station) { PLog = new PeerLog(station); }

        public Qso AddLocal(string call, string band = "20", int nr = 0)
        {
            var q = new Qso { Id = Interlocked.Increment(ref _next) - 1, Call = call, Band = band, TimeUtc = DateTime.UtcNow, Mode = Mode.CW, SentNr = nr };
            Qsos[q.Id] = q;
            return q;
        }

        public void Attach(PeerLink link)
        {
            Link = link;
            link.QsoChanged += c =>
            {
                switch (c.Kind)
                {
                    case PeerChangeKind.Added:
                        var q = c.Qso!; q.Id = Interlocked.Increment(ref _next) - 1; Qsos[q.Id] = q; link.Log.Bind(c.Gid, q.Id); break;
                    case PeerChangeKind.Updated: Qsos[c.LocalId!.Value] = c.Qso!; break;
                    case PeerChangeKind.Deleted: if (c.LocalId is { } id) Qsos.TryRemove(id, out _); break;
                }
            };
        }

        public bool HasCall(string call) => Qsos.Values.Any(q => q.Call == call);
    }

    static PeerLinkOptions Opts(string station, bool master, int port = 0, string secret = "s3cret") => new()
    {
        Station = station, IsMaster = master, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, Secret = secret,
        ContestId = "CQWWCW", Version = "test", Rules = InterlockPresets.CqWwMultiSingle,
        PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3),
        ReconnectMinDelay = TimeSpan.FromMilliseconds(100), ReconnectMaxDelay = TimeSpan.FromMilliseconds(500), RequestTimeout = TimeSpan.FromSeconds(5),
        SyncChunk = 2,
    };

    static async Task Until(Func<bool> cond, string what, int ms = 8000)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!cond())
        {
            if (sw.ElapsedMilliseconds > ms) throw new TimeoutException("Attesa scaduta: " + what);
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Loopback_QsoSerialChatInterlockAndResync()
    {
        var m = new Side("MASTER");
        var c = new Side("RUN2");
        // QSO fatti prima del collegamento, da entrambe le parti (anche più di un pezzo di sync)
        var mq = m.AddLocal("DL1AAA"); m.PLog.RecordLocal(PeerChangeKind.Added, mq, mq.Id);
        foreach (var call in new[] { "OH2BBB", "G3CCC", "EA5DDD" }) { var q = c.AddLocal(call); c.PLog.RecordLocal(PeerChangeKind.Added, q, q.Id); }

        using var master = new PeerLink(Opts("MASTER", true), m.PLog);
        m.Attach(master);
        master.Start();
        var client = new PeerLink(Opts("RUN2", false, master.Port), c.PLog);
        c.Attach(client);
        var synced = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.SyncCompleted += n => synced.TrySetResult(n);
        client.Start();
        try
        {
            Assert.Same(synced.Task, await Task.WhenAny(synced.Task, Task.Delay(8000)));
            Assert.True(c.HasCall("DL1AAA"));
            await Until(() => m.HasCall("EA5DDD") && m.HasCall("G3CCC") && m.HasCall("OH2BBB"), "QSO del client sul master");
            Assert.Equal(4, m.PLog.Count);
            Assert.Equal(2, master.Peers.Count);

            // aggiunta, modifica, cancellazione
            var q = c.AddLocal("JA1EEE");
            var rec = client.PublishAdd(q);
            Assert.StartsWith($"RUN2#{q.Id}-", rec.Gid);   // col solo numero un PC sostituito sovrascriveva i QSO di quello di prima
            await Until(() => m.HasCall("JA1EEE"), "add");
            var onMaster = m.Qsos.Values.Single(x => x.Call == "JA1EEE");
            onMaster.Call = "JA1EEF";
            master.PublishUpdate(onMaster);
            await Until(() => c.Qsos[q.Id].Call == "JA1EEF", "update");
            Assert.Equal(rec.Gid, m.PLog.GidOf(onMaster.Id));
            client.PublishDelete(q.Id); c.Qsos.TryRemove(q.Id, out _);
            await Until(() => !m.HasCall("JA1EEF"), "delete");

            // progressivi assegnati dal master: una sola sequenza senza doppioni
            var nrs = new ConcurrentBag<int>();
            await Task.WhenAll(Enumerable.Range(0, 5).Select(async _ => nrs.Add((await client.RequestSerialAsync("20"))!.Value))
                .Append(Task.Run(async () => nrs.Add((await master.RequestSerialAsync("40"))!.Value))));
            Assert.Equal(6, nrs.Distinct().Count());
            Assert.Equal(Enumerable.Range(5, 6), nrs.OrderBy(x => x));     // 4 QSO vivi + il cancellato: il primo libero è 5 (o oltre)

            // chat
            var chatM = new TaskCompletionSource<PeerChatMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            var chatC = new TaskCompletionSource<PeerChatMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            master.ChatReceived += x => chatM.TrySetResult(x);
            client.ChatReceived += x => chatC.TrySetResult(x);
            client.SendChat("QRV 40?");
            master.SendChat("ok", "RUN2");
            Assert.Same(chatM.Task, await Task.WhenAny(chatM.Task, Task.Delay(5000)));
            Assert.Same(chatC.Task, await Task.WhenAny(chatC.Task, Task.Delay(5000)));
            Assert.Equal("RUN2", (await chatM.Task).From);
            Assert.Equal("ok", (await chatC.Task).Text);

            // stato e interlock via rete
            client.UpdateStatus(new StationStatus { Band = "20", Mode = Mode.CW, FreqKHz = 14025, Transmitting = true, Bands = new() { "20", "2" } });
            await Until(() => master.Peers.Any(p => p.Station == "RUN2" && p.Band == "20" && p.Bands is { Count: 2 }), "status con le bande della postazione");
            var holders = new ConcurrentQueue<IReadOnlyList<TxLease>>();
            client.TransmitHoldersChanged += h => holders.Enqueue(h);
            var g = await client.RequestTransmitAsync("20");
            Assert.True(g.Allowed, g.Reason);
            var d = await master.RequestTransmitAsync("40");
            Assert.False(d.Allowed);
            Assert.Contains("RUN2", d.Reason);
            await Until(() => holders.Any(h => h.Any(x => x.Station == "RUN2")), "txstate");
            client.ReleaseTransmit();
            await Until(() => master.Interlock!.Holders.Count == 0, "release");
            Assert.True((await client.RequestTransmitAsync("20")).Allowed);

            // il client sparisce: il gettone torna libero subito
            client.Stop();
            await Until(() => master.Interlock!.Holders.Count == 0 && master.Peers.Count == 1, "station lost");
            Assert.True((await master.RequestTransmitAsync("20")).Allowed);
            var tenMin = await master.RequestTransmitAsync("40");          // tutti i QSO sono sui 20 da pochi secondi
            Assert.False(tenMin.Allowed);
            Assert.Contains("10 minuti", tenMin.Reason);
            master.ReleaseTransmit();

            // mentre è scollegato si fanno QSO da entrambe le parti; alla riconnessione il log si riallinea
            var off1 = m.AddLocal("VK2FFF"); master.PublishAdd(off1);
            var off2 = c.AddLocal("ZL1GGG"); client.PublishAdd(off2);          // scollegato: resta nel PeerLog
            var del = m.Qsos.Values.Single(x => x.Call == "G3CCC"); master.PublishDelete(del.Id); m.Qsos.TryRemove(del.Id, out _);
            using var client2 = new PeerLink(Opts("RUN2", false, master.Port), c.PLog);
            c.Attach(client2);
            var synced2 = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            client2.SyncCompleted += n => synced2.TrySetResult(n);
            client2.Start();
            Assert.Same(synced2.Task, await Task.WhenAny(synced2.Task, Task.Delay(8000)));
            Assert.True(c.HasCall("VK2FFF"));
            Assert.False(c.HasCall("G3CCC"));
            await Until(() => m.HasCall("ZL1GGG"), "QSO fatto offline dal client");
            Assert.Equal(m.Qsos.Values.Select(x => x.Call).OrderBy(x => x), c.Qsos.Values.Select(x => x.Call).OrderBy(x => x));
        }
        finally { client.Dispose(); }
    }

    [Fact]
    public async Task Loopback_ReconnectsAfterDropAndRejectsWrongSecret()
    {
        var m = new Side("MASTER");
        using var master = new PeerLink(Opts("MASTER", true), m.PLog);
        m.Attach(master);
        master.Start();

        // segreto sbagliato: nessun QSO entra
        var bad = new Side("EVIL");
        var q0 = bad.AddLocal("XX1XX"); bad.PLog.RecordLocal(PeerChangeKind.Added, q0, q0.Id);
        using (var evil = new PeerLink(Opts("EVIL", false, master.Port, "wrong"), bad.PLog))
        {
            evil.Start();
            await Task.Delay(400);
            Assert.False(evil.IsConnected);
        }
        Assert.False(m.HasCall("XX1XX"));
        Assert.Single(master.Peers);

        // il master chiude la connessione: il client si ricollega da solo e risincronizza
        var c = new Side("MULT");
        using var client = new PeerLink(Opts("MULT", false, master.Port), c.PLog);
        c.Attach(client);
        int syncs = 0;
        client.SyncCompleted += _ => Interlocked.Increment(ref syncs);
        client.Start();
        await Until(() => Volatile.Read(ref syncs) == 1, "prima sincronizzazione");
        master.Stop();                                  // cade la rete
        await Until(() => !client.IsConnected, "disconnessione");
        var q = c.AddLocal("PY2HHH"); client.PublishAdd(q);   // fatto mentre il master è giù
        var master2 = new PeerLink(Opts("MASTER", true, master.Port), m.PLog);
        m.Attach(master2);
        try
        {
            master2.Start();
            await Until(() => Volatile.Read(ref syncs) >= 2, "risincronizzazione dopo la riconnessione");
            await Until(() => m.HasCall("PY2HHH"), "QSO arrivato dopo la riconnessione");
        }
        finally { master2.Dispose(); }
    }

    [Fact]
    public async Task Discovery_EncodeDecode_AndLoopback()
    {
        var data = PeerDiscovery.Encode("RUN1", "CQWWCW", 12070, "0.1", true);
        var d = PeerDiscovery.Decode(data, IPAddress.Parse("192.168.1.10"));
        Assert.NotNull(d);
        Assert.Equal("RUN1", d!.Station); Assert.Equal(12070, d.Port); Assert.Equal("192.168.1.10", d.Host); Assert.True(d.Signed);
        Assert.Null(PeerDiscovery.Decode(System.Text.Encoding.UTF8.GetBytes("hello"), IPAddress.Loopback));

        using var listener = PeerDiscovery.CreateListener(0);
        var found = new TaskCompletionSource<DiscoveredMaster>(TaskCreationOptions.RunContinuationsAsynchronously);
        listener.MasterFound += x => found.TrySetResult(x);
        listener.Start();
        using var ann = PeerDiscovery.CreateAnnouncer("RUN1", "CQWWCW", 4321, targets: new[] { new IPEndPoint(IPAddress.Loopback, listener.LocalPort) });
        ann.Interval = TimeSpan.FromMilliseconds(100);
        ann.Start();
        Assert.Same(found.Task, await Task.WhenAny(found.Task, Task.Delay(5000)));
        Assert.Equal(4321, (await found.Task).Port);
    }
}
