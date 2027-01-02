// YA-CONTEST — GPL-3.0-or-later
// In rete: stazioni viste in casa e paesi corretti fra tre postazioni, chi arriva dopo, versioni vecchie.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.Core.Geo;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerHomeTests
{
    sealed class Post : IDisposable
    {
        public readonly PeerLog Log;
        public readonly PeerLink Link;
        readonly List<HomeSpot> _spots = new();
        readonly List<CountryChange> _changes = new();
        readonly List<string> _states = new();

        public Post(string name, int masterPort = 0)
        {
            Log = new PeerLog(name);
            Link = new PeerLink(new PeerLinkOptions
            {
                Station = name, IsMaster = masterPort == 0, Port = masterPort, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, ContestId = "CQWWCW",
                Instance = Guid.NewGuid().ToString(), PingInterval = TimeSpan.FromMilliseconds(200), PeerTimeout = TimeSpan.FromSeconds(3),
                ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
            }, Log);
            Link.SpotsReceived += l => { lock (_spots) _spots.AddRange(l); };
            Link.CountriesChanged += l => { lock (_changes) _changes.AddRange(l); };
            Link.StateChanged += s => { lock (_states) _states.Add(s); };
        }
        public Post Start() { Link.Start(); return this; }
        public List<HomeSpot> Spots { get { lock (_spots) return _spots.ToList(); } }
        public int Changes { get { lock (_changes) return _changes.Count; } }
        public bool Said(string text) { lock (_states) return _states.Any(s => s.Contains(text)); }
        public void Correct(string call, string prefix) => Link.PublishCountries(new[] { Log.Countries.Set(new(call, prefix), Log.Station, DateTime.UtcNow) });
        public string? Country(string call) => Log.Countries.Find(call)?.Prefix;
        public void Dispose() => Link.Dispose();
    }

    static async Task Until(Func<bool> cond, string what)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        while (!cond()) { if (sw.ElapsedMilliseconds > 10000) throw new TimeoutException("Attesa scaduta: " + what); await Task.Delay(10); }
    }
    static HomeSpot S(string call, bool heard = true) => new() { Call = call, FreqKHz = 14025, Mode = "CW", Heard = heard, Age = 3, By = "FINTO" };

    [Fact]
    public async Task Spots_ReachTheOthersOnce_WithTheStationName()
    {
        using var m = new Post("RUN").Start(); using var a = new Post("PC2", m.Link.Port).Start(); using var b = new Post("PC3", m.Link.Port).Start();
        await Until(() => a.Link.SpotsWanted && b.Link.SpotsWanted && m.Link.SpotsWanted, "collegamento"); await Task.Delay(200);   // anche la principale ha finito con tutte e due
        a.Link.PublishSpots(new[] { S("TM5X"), S("non valido") });
        await Until(() => m.Spots.Count > 0 && b.Spots.Count > 0, "spot di PC2");
        m.Link.PublishSpots(new[] { S("TM6X", heard: false) });
        await Until(() => a.Spots.Count > 0 && b.Spots.Count > 1, "spot della principale");
        await Task.Delay(300);   // niente giri a vuoto
        Assert.Equal(new[] { ("TM5X", "PC2", 3) }, m.Spots.Select(s => (s.Call, s.By, s.Age)));
        Assert.Equal(new[] { ("TM6X", "RUN") }, a.Spots.Select(s => (s.Call, s.By)));
        Assert.Equal(new[] { ("TM5X", "PC2"), ("TM6X", "RUN") }, b.Spots.Select(s => (s.Call, s.By)));
        Assert.False(b.Spots[1].Heard);
    }

    /// <summary>Una postazione impazzita: la principale ne prende poche e gira solo quelle.</summary>
    [Fact]
    public async Task AFlood_IsCut()
    {
        using var m = new Post("RUN").Start(); using var a = new Post("PC2", m.Link.Port).Start(); using var b = new Post("PC3", m.Link.Port).Start();
        await Until(() => a.Link.SpotsWanted && b.Link.SpotsWanted, "collegamento"); await Task.Delay(200);
        for (int i = 0; i < 100; i++) a.Link.PublishSpots(Enumerable.Range(0, 20).Select(k => S($"K{i * 20 + k}AA", heard: false)).ToList());
        await Until(() => m.Spots.Count >= HomeSpotBox.PerMessage * 2, "le prime");
        await Task.Delay(300);
        Assert.InRange(m.Spots.Count, HomeSpotBox.PerMessage * 2, 120); Assert.True(b.Spots.Count <= m.Spots.Count);
    }

    [Fact]
    public async Task Countries_ReachEveryone_AlsoWhoComesLater_AndUndo()
    {
        using var m = new Post("RUN").Start(); using var a = new Post("PC2", m.Link.Port).Start();
        await Until(() => a.Link.IsConnected, "collegamento");
        a.Correct("TM5X", "TK");
        await Until(() => m.Country("TM5X") == "TK" && m.Changes == 1, "correzione alla principale");
        using var b = new Post("PC3", m.Link.Port);
        b.Log.Countries.Seed(new[] { new CallException("TM5X", "F"), new CallException("DL1ABC", "ZL") }, "PC3");   // le eccezioni che aveva già
        b.Start();
        await Until(() => b.Country("TM5X") == "TK" && a.Country("DL1ABC") == "ZL", "chi arriva dopo");
        Assert.Equal("TK", a.Country("TM5X"));   // quella decisa in questo log resta
        // annullata su PC3: arriva a tutti
        b.Link.PublishCountries(new[] { b.Log.Countries.Undo(new(null, b.Log.Countries.Find("TM5X")!), "PC3", DateTime.UtcNow)! });
        await Until(() => m.Country("TM5X") == "" && a.Country("TM5X") == "", "annullamento");
        await Task.Delay(200);
        Assert.Equal(m.Log.Countries.All, a.Log.Countries.All); Assert.Equal(m.Log.Countries.All, b.Log.Countries.All);
        Assert.Equal(2, a.Changes);   // DL1ABC e l'annullamento, non la propria
    }

    /// <summary>Due correzioni diverse con la rete caduta: dopo la sincronizzazione è la stessa su tutti.</summary>
    [Fact]
    public async Task TwoCorrectionsWhileApart_EndUpTheSame()
    {
        using var m = new Post("RUN").Start(); using var a = new Post("PC2", m.Link.Port); using var b = new Post("PC3", m.Link.Port);
        a.Log.Countries.Set(new("TM5X", "TK"), "PC2", DateTime.UtcNow.AddMinutes(1)); b.Log.Countries.Set(new("TM5X", "FR"), "PC3", DateTime.UtcNow);
        b.Start(); await Until(() => m.Country("TM5X") == "FR", "la prima"); a.Start();
        await Until(() => m.Country("TM5X") == "TK" && b.Country("TM5X") == "TK" && a.Link.IsConnected, "l'ultima fatta");
        Assert.Equal("TK", a.Country("TM5X"));
    }

    [Fact]
    public async Task OldClient_StaysConnected_AndTheMasterSaysSo()
    {
        using var m = new Post("RUN").Start();
        using var tcp = new TcpClient(); await tcp.ConnectAsync(IPAddress.Loopback, m.Link.Port);
        using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
        long seq = 0;
        Task Send(string t, object body) => wr.WriteLineAsync(PeerProtocol.Encode(t, "OLD", ++seq, body, ""));
        await Send(PeerProtocol.Hello, new { Station = "OLD", Contest = "CQWWCW", Proto = 1, Version = "0.9.4" });
        await Send(PeerProtocol.Sync, new PeerProtocol.SyncBody { Final = true });
        await Until(() => m.Said("le stazioni sentite e i paesi corretti"), "avviso");
        Assert.False(m.Link.SpotsWanted);
        m.Link.PublishSpots(new[] { S("TM5X") }); m.Correct("TM5X", "TK");
        await Send(PeerProtocol.TxReq, new { Id = 7, Band = "20", Tx = 1 });
        var seen = new List<string>();
        while (!seen.Contains(PeerProtocol.TxRes))
        {
            var read = rd.ReadLineAsync();
            Assert.Same(read, await Task.WhenAny(read, Task.Delay(8000)));
            seen.Add(PeerProtocol.Decode((await read)!, "", 0, out _)!.T);
        }
        Assert.DoesNotContain(PeerProtocol.Spots, seen);
    }

    [Fact]
    public async Task OldMaster_IsTold()
    {
        var l = new TcpListener(IPAddress.Loopback, 0); l.Start();
        try
        {
            using var c = new Post("PC2", ((IPEndPoint)l.LocalEndpoint).Port).Start();
            using var tcp = await l.AcceptTcpClientAsync();
            using var rd = new StreamReader(tcp.GetStream()); using var wr = new StreamWriter(tcp.GetStream()) { AutoFlush = true, NewLine = "\n" };
            long seq = 0;
            while (true)
            {
                var e = PeerProtocol.Decode((await rd.ReadLineAsync())!, "", 0, out _)!;
                if (e.T == PeerProtocol.Hello) await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Welcome, "RUN", ++seq, new { Station = "RUN", Contest = "CQWWCW", Rules = "x" }, ""));
                if (e.T != PeerProtocol.Sync) continue;
                await wr.WriteLineAsync(PeerProtocol.Encode(PeerProtocol.Sync, "RUN", ++seq, new PeerProtocol.SyncBody { Final = true }, ""));
                break;
            }
            await Until(() => c.Link.IsConnected && c.Said("le stazioni sentite e i paesi corretti"), "avviso");
            Assert.False(c.Link.SpotsWanted);
        }
        finally { l.Stop(); }
    }
}
