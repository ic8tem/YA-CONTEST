// YA-CONTEST — GPL-3.0-or-later
// «TX VIETATO»: quando compare, che cosa dice e quali QSO finiscono fra quelli da rivedere.
using System.Net;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class TxBanTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 3, 0, DateTimeKind.Utc);
    static readonly TxLogEntry[] On40 = { new(T0, "40", 1, false, "K1ABC", Mode.CW) };
    static TxBan? Ban(InterlockRules r, string band, Mode mode, int min, TxLogEntry[] log, TxLease[]? air = null, int tx = 1, bool? mult = null) =>
        TxBan.From(r, InterlockEngine.CanTransmit(r, new TxRequest("IO", band, tx, mult, mode), log, air ?? Array.Empty<TxLease>(), T0.AddMinutes(min)), band, mode);
    static TxLease Air(string st, string band, int tx = 1) => new(st, band, tx, TxRole.Run, T0, T0.AddHours(1));

    [Fact]
    public void TenMinutes_ReasonAndCountdown_ThenFree()
    {
        var r = InterlockPresets.CqWwMultiSingle;
        Assert.Null(Ban(r, "40", Mode.CW, 5, On40));
        var b = Ban(r, "20", Mode.SSB, 5, On40)!;
        Assert.True(b.BreaksRule);
        Assert.Equal("20 m libera alle 14:13 · mancano 4:12", b.Text(T0.AddMinutes(5).AddSeconds(48)));
        Assert.Equal("20 m libera alle 14:13 · mancano 0:01", b.Text(T0.AddMinutes(10).AddMilliseconds(-300)));
        Assert.Null(Ban(r, "20", Mode.SSB, 10, On40));
    }

    [Fact]
    public void ModeCountsOnlyWhereTheRuleSaysSo()
    {
        Assert.Null(Ban(InterlockPresets.CqWwMultiSingle, "40", Mode.SSB, 5, On40));
        Assert.Equal("40 m SSB libera alle 14:13 · mancano 5:00", Ban(InterlockPresets.IaruHfMultiSingle, "40", Mode.SSB, 5, On40)!.Text(T0.AddMinutes(5)));
    }

    [Fact]
    public void BandChangesUsedUp()
    {
        var log = Enumerable.Range(0, 11).Select(i => new TxLogEntry(T0.AddMinutes(i), i % 2 == 0 ? "40" : "20", 1, false)).ToArray();
        var b = Ban(InterlockPresets.CqWpxMultiSingle, "20", Mode.CW, 20, log)!;
        Assert.Equal("cambi finiti: libera alle 15:00 · mancano 37:00", b.Text(T0.AddMinutes(20)));
        Assert.True(b.BreaksRule);
    }

    [Fact]
    public void AnotherSignal_IsSaid_ButIsNotARuleBroken()
    {
        var b = Ban(InterlockPresets.CqWpxMultiSingle, "40", Mode.CW, 1, On40, new[] { Air("RUN", "20") })!;
        Assert.Equal("trasmette RUN su 20 m", b.Text(T0));
        Assert.False(b.BreaksRule);
        Assert.Equal("trasmette RUN su 70cm", Ban(InterlockPresets.Unlimited, "70cm", Mode.CW, 1, On40, new[] { Air("RUN", "70cm") })!.Text(T0));
        Assert.Null(Ban(InterlockPresets.Unlimited, "20", Mode.CW, 1, On40, new[] { Air("RUN", "40") }));
        // un operatore solo con due PC: l'altra radio la conosce, il riquadro non lampeggia a ogni suo messaggio
        Assert.Null(Ban(InterlockPresets.CqWpxMultiSingle with { SingleOperator = true }, "40", Mode.CW, 1, On40, new[] { Air("RUN", "20") }));
    }

    [Fact]
    public void MultStation()
    {
        var r = InterlockPresets.CqWwMultiSingle;
        Assert.Equal("40 m: è la banda della run", Ban(r, "40", Mode.CW, 1, On40, tx: 2)!.Text(T0));
        Assert.Equal("stazione mult: solo nuovi moltiplicatori", Ban(r, "20", Mode.CW, 1, On40, tx: 2, mult: false)!.Text(T0));
        Assert.Null(Ban(r, "20", Mode.CW, 1, On40, tx: 2, mult: true));
        Assert.Null(Ban(r, "20", Mode.CW, 1, On40, tx: 2));
    }

    /// <summary>La secondaria calcola il divieto con le regole della principale, e anche a rete caduta il CW resta bloccato.</summary>
    [Fact]
    public async Task Secondary_UsesTheRulesOfTheMaster_AlsoWhenTheNetworkIsDown()
    {
        PeerLink New(string st, int port, InterlockRules rules) => new(new PeerLinkOptions
        {
            Station = st, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, Rules = rules,
            ReconnectMinDelay = TimeSpan.FromMilliseconds(50), ReconnectMaxDelay = TimeSpan.FromMilliseconds(200),
        });
        using var m = New("RUN", 0, InterlockPresets.CqWwMultiSingle);
        m.Start();
        m.PublishAdd(new Qso { Id = 1, Call = "K1ABC", Band = "40", Mode = Mode.CW, Radio = 1, TimeUtc = DateTime.UtcNow.AddMinutes(-2) });
        using var c = New("PC2", m.Port, InterlockPresets.Unlimited);
        c.Start();
        for (int i = 0; i < 500 && !c.IsConnected; i++) await Task.Delay(10);
        Assert.Equal(InterlockPresets.CqWwMultiSingle, c.Rules);
        Assert.Equal(TxBlock.MinTime, c.Check("20", 1, null, Mode.CW).Block);
        Assert.True(c.Check("40", 1, null, Mode.CW).Allowed);
        m.Dispose();
        for (int i = 0; i < 500 && c.IsConnected; i++) await Task.Delay(10);
        Assert.False((await c.RequestTransmitAsync("20", 1, null, Mode.CW)).Allowed);
        var ok = await c.RequestTransmitAsync("40", 1, null, Mode.CW);
        Assert.True(ok.Allowed); Assert.NotEqual("", ok.Warning);
    }

    [Fact]
    public void LoggedWhileForbidden_GoesAmongTheQsosToReview()
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(d, "data", "contests", "CQWWCW.json")));
        var e = new ScoringEngine(def, new StationInfo { Call = "IK8ZZZ", CqZone = 15 }, null);
        Qso Q(string call, bool bad) => new() { Call = call, Band = "20", Mode = Mode.CW, TimeUtc = T0, RcvdExch = new[] { "599", "5" }, TxForbidden = bad };
        var risky = RiskyQsos.Find(e, new[] { Q("K1ABC", true), Q("K2ABC", false) }, _ => true);
        Assert.Contains("vietava di trasmettere", Assert.Single(risky).ReasonText);
        // il segno resta nel file del log
        Assert.True(System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(Q("K1ABC", true)))!.TxForbidden);
    }
}
