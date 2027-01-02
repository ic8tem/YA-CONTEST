// YA-CONTEST — GPL-3.0-or-later
// Rete fra postazioni: QTC condivisi, identificativi dopo un cambio di PC, due PC con lo stesso nome, versioni vecchie, messaggi in coda.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerShareTests
{
    static readonly DateTime T0 = new(2026, 8, 8, 10, 0, 0, DateTimeKind.Utc);

    /// <summary>Una postazione col suo log dei QTC, come ContestSession: gli eventi di rete passano da una coda (il thread dell'interfaccia).</summary>
    sealed class Post : IDisposable
    {
        public readonly List<Qtc> Qtcs = new();
        public readonly PeerLog Log;
        public readonly PeerLink Link;
        public readonly QtcShare Share;
        public readonly List<string> States = new();
        readonly System.Collections.Concurrent.ConcurrentQueue<string> _ui = new();

        public Post(string name, int masterPort = 0, string? instance = null, string? file = null, List<Qtc>? qtcs = null)
        {
            if (qtcs != null) Qtcs.AddRange(qtcs);
            Log = new PeerLog(name);
            if (file != null) Log.Load(file);
            Link = new PeerLink(new PeerLinkOptions
            {
                Station = name, IsMaster = masterPort == 0, Port = masterPort, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "WAECW",
                UsesQtc = true, Instance = instance ?? Guid.NewGuid().ToString(), PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3),
                ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
            }, Log);
            Share = new QtcShare(Link, () => Qtcs,
                q => { q.Id = Qtcs.Count == 0 ? 1 : Qtcs.Max(x => x.Id) + 1; Qtcs.Add(q); Share!.LocalChanged(); },
                q => { Qtcs[Qtcs.FindIndex(x => x.Id == q.Id)] = q; Share!.LocalChanged(); },
                id => { Qtcs.RemoveAll(x => x.Id == id); Share!.LocalChanged(); });
            Link.QtcChanged += _ui.Enqueue;
            Link.StateChanged += s => { lock (States) States.Add(s); };
            Share.Start();
            Link.Start();
        }

        public void Pump() { while (_ui.TryDequeue(out var g)) Share.Remote(g); }
        public Qtc Save(string from, string call, int nr)
        {
            var q = Q(from, call, nr); q.Id = Qtcs.Count == 0 ? 1 : Qtcs.Max(x => x.Id) + 1;
            Qtcs.Add(q); Share.LocalChanged();
            return q;
        }
        public bool Said(string text) { lock (States) return States.Any(s => s.Contains(text)); }
        public string Calls => string.Join(" ", Qtcs.Select(q => q.QsoCall).OrderBy(x => x));
        public void Dispose() => Link.Dispose();
    }

    static Qtc Q(string from, string call, int nr) => new()
    { TimeUtc = T0, Band = "20", Mode = Mode.CW, SenderCall = from, ReceiverCall = "IC8TEM", Group = "1/10", QsoTime = "0955", QsoCall = call, QsoNr = nr.ToString() };

    static async Task Until(Func<bool> cond, string what, params Post[] posts)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (true)
        {
            foreach (var p in posts) p.Pump();
            if (cond()) return;
            if (sw.ElapsedMilliseconds > 10000) throw new TimeoutException("Attesa scaduta: " + what);
            await Task.Delay(10);
        }
    }

    [Fact]
    public async Task Qtcs_TravelLikeQsos_WithCorrectionsDeletionsAndResync()
    {
        using var m = new Post("RUN");
        m.Save("W1AW", "DL1AA", 1);                         // fatto prima che gli altri si colleghino
        using var a = new Post("PC2", m.Link.Port);
        var b = new Post("PC3", m.Link.Port);
        try
        {
            await Until(() => a.Calls == "DL1AA" && b.Calls == "DL1AA", "sincronizzazione", m, a, b);
            a.Save("W1AW", "DL2AA", 2);
            await Until(() => m.Calls == "DL1AA DL2AA" && b.Calls == m.Calls, "aggiunta girata dal master", m, a, b);
            // il limite di 10 con W1AW si conta su tutte le postazioni
            Assert.Equal((2, 0), QtcRules.CountWith(b.Qtcs, "W1AW"));

            // correzione di un QTC fatto da un'altra postazione
            var q = b.Qtcs.Single(x => x.QsoCall == "DL1AA"); q.QsoCall = "DL1AB"; b.Share.LocalChanged();
            await Until(() => m.Calls == "DL1AB DL2AA" && a.Calls == m.Calls, "correzione", m, a, b);
            m.Qtcs.RemoveAll(x => x.QsoCall == "DL2AA"); m.Share.LocalChanged();
            await Until(() => a.Calls == "DL1AB" && b.Calls == "DL1AB", "cancellazione", m, a, b);

            // mentre PC3 è spento si lavora: al ritorno si riallinea nei due sensi, senza doppioni
            b.Dispose();
            m.Save("K3LR", "DL3AA", 3);
            b.Save("K3LR", "DL4AA", 4);
            var file = Path.GetTempFileName();
            b.Log.Save(file);
            using var b2 = new Post("PC3", m.Link.Port, file: file, qtcs: b.Qtcs);
            File.Delete(file);
            await Until(() => new[] { m, a, b2 }.All(p => p.Calls == "DL1AB DL3AA DL4AA"), "ritorno", m, a, b2);
            await Task.Delay(200);
            foreach (var p in new[] { m, a, b2 }) { p.Pump(); Assert.Equal(3, p.Qtcs.Count); Assert.Equal(3, p.Log.Qtcs.Count); }
        }
        finally { b.Dispose(); }
    }

    [Fact]
    public void QtcLog_MissingLocally_IsRestoredNotDeletedForEveryone()
    {
        using var m = new Post("RUN");
        m.Save("W1AW", "DL1AA", 1); m.Save("W1AW", "DL2AA", 2);
        var file = Path.GetTempFileName();
        try
        {
            m.Log.Save(file);
            m.Dispose();
            // log ripreso da una copia più vecchia: il QTC che manca torna
            using (var r = new Post("RUN", file: file, qtcs: m.Qtcs.Take(1).ToList()))
            {
                Assert.Equal("DL1AA DL2AA", r.Calls);
                Assert.Equal(2, r.Log.Qtcs.Count);
            }
            // log con i QTC ma senza legami: si legano a quelli condivisi, non si raddoppiano
            var fresh = new PeerLog("PC2");
            foreach (var s in m.Log.Qtcs.Snapshot()) fresh.Qtcs.Apply(s);
            fresh.Save(file);
            using var t = new Post("PC2", file: file, qtcs: m.Qtcs.ToList());
            Assert.Equal(2, t.Qtcs.Count);
            Assert.Equal(2, t.Log.Qtcs.Count);
        }
        finally { File.Delete(file); }
    }

    [Fact]
    public void QtcLog_RemoteCorrectionWaiting_IsNotRevertedByALocalChange()
    {
        using var m = new Post("RUN");
        var q = m.Save("W1AW", "DL1AA", 1);
        var r = m.Log.Qtcs.Snapshot().Single();
        r.Qtc!.QsoCall = "DL1AB"; r.Editor = "PC2"; r.Rev++;
        Assert.True(m.Log.Qtcs.Apply(r));          // arrivato dalla rete, l'interfaccia non l'ha ancora visto
        m.Save("W1AW", "DL2AA", 2);                // intanto si salva altro
        Assert.Equal("DL1AB", m.Log.Qtcs.Get(r.Gid)!.Qtc!.QsoCall);
        m.Share.Remote(r.Gid);
        Assert.Equal("DL1AB DL2AA", m.Calls);
        Assert.False(m.Log.Qtcs.Apply(r));         // ripetuto: niente
    }

    [Fact]
    public void ReplacedPc_SameNameEmptyLog_DoesNotReuseIds()
    {
        static Qso N(long id, string call, int min) => new() { Id = id, Call = call, Band = "20", Mode = Mode.CW, TimeUtc = T0.AddMinutes(min) };
        var master = new PeerLog("RUN");
        var old = new PeerLog("PC2");
        master.Apply(old.RecordLocal(PeerChangeKind.Added, N(1, "DL1AA", 0), 1));
        // file di un log vecchio: identificativo senza ora
        master.Apply(new SharedQso { Gid = "PC2#2", Origin = "PC2", Editor = "PC2", Rev = 5, Qso = N(2, "DL2AA", 1) });

        var fresh = new PeerLog("PC2");            // PC nuovo, stesso nome, non ancora sincronizzato
        master.Apply(fresh.RecordLocal(PeerChangeKind.Added, N(1, "K1ABC", 60), 1));
        master.Apply(fresh.RecordLocal(PeerChangeKind.Added, N(2, "K2ABC", 61), 2));
        Assert.Equal(new[] { "DL1AA", "DL2AA", "K1ABC", "K2ABC" }, master.Qsos().Select(q => q.Call).OrderBy(x => x));

        // log vecchio ricaricato dal suo file: i legami restano, le correzioni vanno sul QSO giusto
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{\"station\":\"PC2\",\"records\":[{\"gid\":\"PC2#2\",\"origin\":\"PC2\",\"editor\":\"PC2\",\"rev\":5,\"qso\":{\"id\":2,\"call\":\"DL2AA\",\"band\":\"20\"}}],\"local\":{\"PC2#2\":2}}");
            var back = new PeerLog("PC2"); back.Load(path);
            Assert.Equal("PC2#2", back.RecordLocal(PeerChangeKind.Updated, N(2, "DL2AB", 1), 2).Gid);
        }
        finally { File.Delete(path); }
        // stesso log senza il file della condivisione: stesso identificativo, niente doppioni
        Assert.Equal(old.GidOf(1), new PeerLog("PC2").RecordLocal(PeerChangeKind.Added, N(1, "DL1AA", 0), 1).Gid);
    }

    [Fact]
    public async Task TwoPcsWithTheSameName_TheSecondIsRefusedWithAClearText()
    {
        using var m = new Post("RUN");
        using var first = new Post("PC2", m.Link.Port, "uno");
        await Until(() => first.Link.IsConnected, "primo", m, first);
        using (var second = new Post("PC2", m.Link.Port, "due"))
        {
            await Until(() => second.Said("già usato da un altro PC"), "rifiuto", m, first, second);
            Assert.True(m.Said("PC2") && second.Said("Nome della postazione"));
            await Task.Delay(300);
            Assert.False(second.Link.IsConnected);
            Assert.True(first.Link.IsConnected);          // il primo non è stato buttato fuori
            Assert.False(first.Said("Riconnessione"));
        }
        using var same = new Post("RUN", m.Link.Port);    // stesso nome della principale
        await Until(() => same.Said("già usato dalla postazione principale"), "rifiuto del nome della principale", m, same);

        // la stessa postazione che si ricollega prende il posto della connessione di prima
        using var again = new Post("PC2", m.Link.Port, "uno");
        await Until(() => again.Link.IsConnected, "ricollegamento", m, again);
    }

    /// <summary>Versione vecchia collegata a un master nuovo: riceve i QSO come sempre e i messaggi dei QTC non la riguardano.</summary>
    [Fact]
    public async Task OldClient_WithNewMaster()
    {
        using var m = new Post("RUN");
        m.Save("W1AW", "DL1AA", 1);
        using var tcp = new TcpClient();
        await tcp.ConnectAsync(IPAddress.Loopback, m.Link.Port);
        using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
        long seq = 0;
        Task Send(string t, object body) => wr.WriteLineAsync(PeerProtocol.Encode(t, "OLD", ++seq, body, ""));
        await Send(PeerProtocol.Hello, new { Station = "OLD", Contest = "WAECW", Proto = 1, Version = "0.9.4" });
        await Send(PeerProtocol.Sync, new PeerProtocol.SyncBody { Final = true });
        await Send(PeerProtocol.TxReq, new { Id = 7, Band = "20", Tx = 1 });
        var seen = new List<string>();
        while (!seen.Contains(PeerProtocol.TxRes) || !seen.Contains(PeerProtocol.Sync))   // in un ordine qualunque
        {
            var read = rd.ReadLineAsync();
            Assert.Same(read, await Task.WhenAny(read, Task.Delay(8000)));
            seen.Add(PeerProtocol.Decode((await read)!, "", 0, out _)!.T);
        }
        Assert.Contains(PeerProtocol.Welcome, seen); Assert.Contains(PeerProtocol.Sync, seen);
        Assert.DoesNotContain(PeerProtocol.QtcSync, seen);
        Assert.True(m.Said("versione vecchia che non scambia i QTC"));
    }

    /// <summary>Client nuovo con un master vecchio, che ignora i tipi che non conosce: si collega lo stesso e lo dice.</summary>
    [Fact]
    public async Task NewClient_WithOldMaster()
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        try
        {
            using var c = new Post("PC2", ((IPEndPoint)l.LocalEndpoint).Port);
            using var tcp = await l.AcceptTcpClientAsync();
            using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
            long seq = 0;
            while (true)
            {
                var e = PeerProtocol.Decode((await rd.ReadLineAsync())!, "", 0, out _)!;
                if (e.T == PeerProtocol.Hello) await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Welcome, "RUN", ++seq, new { Station = "RUN", Contest = "WAECW", Rules = "x" }, ""));
                if (e.T != PeerProtocol.Sync) continue;
                await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Sync, "RUN", ++seq, new PeerProtocol.SyncBody { Final = true }, ""));
                break;
            }
            await Until(() => c.Link.IsConnected && c.Said("versione vecchia che non scambia i QTC"), "collegamento", c);
        }
        finally { l.Stop(); }
    }

    [Fact]
    public void TransmitHold_ReleasesWithTheLastQueuedMessage()
    {
        var il = new TransmitInterlock(InterlockPresets.OneSignal, () => Array.Empty<TxLogEntry>(), () => T0);
        var hold = new TransmitHold(); bool amp = false;
        void Start() { hold.Enter(() => amp = true); Assert.True(il.Request(new TxRequest("RUN", "20")).Allowed); }
        bool End() => hold.Leave(() => { il.Release("RUN"); amp = false; });
        Start(); Start();                       // due macro in coda
        Assert.False(End());                    // finita la prima: la seconda è ancora in aria
        Assert.True(amp);
        Assert.False(il.Request(new TxRequest("PC2", "40")).Allowed);
        Assert.True(End());
        Assert.False(amp);
        Assert.True(il.Request(new TxRequest("PC2", "40")).Allowed);
        Assert.True(End()); Assert.Equal(0, hold.Count);   // una fine di troppo non manda il conto sotto zero
        hold.Enter(() => { }); Assert.Equal(1, hold.Count);
    }
}
