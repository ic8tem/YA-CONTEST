// YA-CONTEST — GPL-3.0-or-later
// Finestra «Postazioni in rete»: righe della tabella, messaggi privati e nominativi passati.
using System.Collections.Concurrent;
using System.Net;
using Xunit;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class StationTableTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);
    static SharedQso R(string st, string call, int min, bool del = false) => new() { Gid = st + call, Origin = st, Deleted = del, Qso = new Qso { Call = call, Band = "20", TimeUtc = T0.AddMinutes(min) } };

    [Fact]
    public void Rows_MineFirst_CountsFromTheSharedLog()
    {
        var peers = new[] { new StationStatus { Station = "MULT" }, new StationStatus { Station = "ALFA", Run = false, Transmitting = true }, new StationStatus { Station = "RUN1", Run = true, FreqKHz = 14025.04 } };
        var air = new[] { new TxLease("run1", "20", 1, TxRole.Run, T0, T0) };
        var log = new[] { R("RUN1", "K1", 1), R("run1", "K2", 9), R("RUN1", "K3", 5), R("ALFA", "K4", 2), R("ALFA", "K5", 3, del: true) };
        var rows = StationRow.Build("RUN1", peers, air, log);
        Assert.Equal(new[] { "RUN1", "ALFA", "MULT" }, rows.Select(r => r.Status.Station));
        Assert.Equal((true, true, 3, "K2 14:09", "RUN", "14025.0"), (rows[0].Mine, rows[0].OnAir, rows[0].Qsos, rows[0].Last, rows[0].RunText, rows[0].Freq));
        Assert.Equal((true, 1, "K4 14:02", "S&P"), (rows[1].OnAir, rows[1].Qsos, rows[1].Last, rows[1].RunText));
        Assert.Equal((false, 0, "", "", ""), (rows[2].OnAir, rows[2].Qsos, rows[2].Last, rows[2].RunText, rows[2].Freq));   // versione vecchia
    }

    [Fact]
    public void Lines_MarkThePrivateOnes()
    {
        Assert.Equal("14:00 RUN1: ciao", new PeerChatMessage(T0, "RUN1", "", "ciao").Line("MULT"));
        Assert.Equal("14:00 *RUN1: ciao", new PeerChatMessage(T0, "RUN1", "MULT", "ciao").Line("MULT"));
        Assert.Equal("14:00 a tutti: ciao", new PeerChatMessage(T0, "MULT", "", "ciao").Line("mult"));
        Assert.Equal("14:00 a RUN1: ciao", new PeerChatMessage(T0, "MULT", "RUN1", "ciao").Line("MULT"));
    }

    [Fact]
    public async Task PassedCall_ReachesOnlyItsStation_ThroughTheMaster()
    {
        PeerLink New(string st, int port) => new(new PeerLinkOptions { Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback });
        async Task Until(Func<bool> f) { for (int i = 0; i < 500 && !f(); i++) await Task.Delay(10); Assert.True(f()); }
        var got = new ConcurrentQueue<(string At, PeerChatMessage M)>();
        using var m = New("M", 0); m.ChatReceived += x => got.Enqueue(("M", x)); m.Start();
        using var a = New("A", m.Port); a.ChatReceived += x => got.Enqueue(("A", x)); a.Start();
        using var b = New("B", m.Port); b.ChatReceived += x => got.Enqueue(("B", x)); b.Start();
        await Until(() => a.IsConnected && b.IsConnected);
        var p = new PassedCall("P29XX", 14027, Mode.CW);
        a.SendChat(p.ToString(), "B", p);
        await Until(() => got.Count >= 1);
        await Task.Delay(200);
        var (at, msg) = Assert.Single(got);
        Assert.Equal("B", at); Assert.Equal(p, msg.Pass); Assert.Equal("P29XX a 14027.0 kHz CW", msg.Text); Assert.Equal("A", msg.From);
        b.UpdateStatus(new StationStatus { Band = "20", Run = false });
        await Until(() => a.Peers.Any(x => x.Station == "B" && x.Run == false));
    }
}
