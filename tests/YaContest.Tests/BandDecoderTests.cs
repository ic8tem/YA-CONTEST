// YA-CONTEST — GPL-3.0-or-later
// RadioInfo subito ai cambi (band decoder di rete), rotore con overlap, filtri della band map.
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Linq;
using Xunit;
using YaContest.Core.Contest;
using YaContest.Core.Net;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class BandDecoderTests
{
    static readonly DateTime T0 = new(2026, 12, 23, 12, 0, 0, DateTimeKind.Utc);
    static N1mmRadioInfo R(double khz, string mode = "CW", bool tx = false, bool run = false, double txKHz = 0, bool split = false) =>
        new() { FreqKHz = khz, TxFreqKHz = txKHz, Mode = mode, IsTransmitting = tx, IsRunning = run, IsSplit = split };

    [Fact]
    public void Throttle_FirstAndHeartbeat()
    {
        var t = new RadioInfoThrottle();
        Assert.True(t.Offer(R(14025), T0));                       // primo: subito
        Assert.False(t.Offer(R(14025), T0.AddSeconds(5)));         // niente cambi: aspetta il battito
        Assert.False(t.Offer(R(14025.5), T0.AddSeconds(6)));       // 500 Hz: sotto la soglia di 1 kHz
        Assert.True(t.Offer(R(14025.5), T0.AddSeconds(10)));       // battito a 10 s
    }

    [Fact]
    public void Throttle_ImmediateOnSignificantChanges()
    {
        var t = new RadioInfoThrottle();
        var now = T0;
        Assert.True(t.Offer(R(14025), now));
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21025), now));                  // banda
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2), now));                // > 1 kHz
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB"), now));         // modo
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB", tx: true), now));   // trasmissione
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB", tx: false), now));
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB", run: true), now));  // Run/S&P
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB", run: true, txKHz: 21030, split: true), now));   // split
        now = now.AddSeconds(1); Assert.True(t.Offer(R(21026.2, "USB", run: true, txKHz: 21035, split: true), now));   // TX spostata
    }

    [Fact]
    public void Throttle_SmallStepsAccumulate()
    {
        var t = new RadioInfoThrottle { FreqThresholdKHz = 1 };
        Assert.True(t.Offer(R(7000), T0));
        Assert.False(t.Offer(R(7000.4), T0.AddSeconds(1)));
        Assert.False(t.Offer(R(7000.8), T0.AddSeconds(2)));
        Assert.True(t.Offer(R(7001.2), T0.AddSeconds(3)));         // conta la distanza dall'ultimo inviato
        Assert.Equal(7001.2, t.LastSent!.FreqKHz);
    }

    [Fact]
    public void Throttle_AtMostFivePerSecondAndCoalesces()
    {
        var t = new RadioInfoThrottle();
        int sent = 0;
        // VFO girato velocemente: un cambio di 2 kHz ogni 20 ms per 1 s, proposto ogni 20 ms
        N1mmRadioInfo? last = null;
        for (int i = 0; i <= 50; i++)
        {
            last = R(14000 + 2 * i);
            if (t.Offer(last, T0.AddMilliseconds(20 * i))) sent++;
        }
        Assert.InRange(sent, 5, 6);                                // 0, 200, 400, 600, 800, 1000 ms
        // l'ultimo stato raccolto parte appena passa l'intervallo minimo
        var t2 = new RadioInfoThrottle();
        Assert.True(t2.Offer(R(14000), T0));
        Assert.False(t2.Offer(R(14010), T0.AddMilliseconds(50)));
        Assert.False(t2.Offer(R(14020), T0.AddMilliseconds(150)));
        Assert.True(t2.Offer(R(14020), T0.AddMilliseconds(200)));
        Assert.Equal(14020, t2.LastSent!.FreqKHz);
    }

    [Fact]
    public void Throttle_TxChangeAlwaysGetsThrough()
    {
        var t = new RadioInfoThrottle();
        Assert.True(t.Offer(R(3510), T0));
        Assert.False(t.Offer(R(3510, tx: true), T0.AddMilliseconds(100)));   // dentro i 200 ms
        Assert.True(t.Offer(R(3510, tx: true), T0.AddMilliseconds(200)));    // appena possibile
        Assert.True(t.LastSent!.IsTransmitting);
    }

    [Fact]
    public void RadioInfo_XmlFieldsForBandDecoders()
    {
        using var b = new N1mmBroadcaster();
        var r = XDocument.Parse(b.BuildRadioInfo(new N1mmRadioInfo
        {
            StationName = "PC", RadioNr = 2, FreqKHz = 14025.37, TxFreqKHz = 14027.5, Mode = "CW", MyCall = "IC8TEM", OpCall = "IK8XYZ",
            IsRunning = true, IsTransmitting = true, IsSplit = true, ActiveRadioNr = 2, FocusRadioNr = 1, FunctionKeyCaption = "F1", RadioName = "IC-7610",
        })).Root!;
        Assert.Equal("RadioInfo", r.Name.LocalName);
        Assert.Equal("1402537", r.Element("Freq")!.Value);       // decine di Hz
        Assert.Equal("1402750", r.Element("TXFreq")!.Value);
        Assert.Equal("2", r.Element("RadioNr")!.Value);
        Assert.Equal("True", r.Element("IsRunning")!.Value);
        Assert.Equal("True", r.Element("IsTransmitting")!.Value);
        Assert.Equal("True", r.Element("IsSplit")!.Value);
        Assert.Equal("2", r.Element("ActiveRadioNr")!.Value);
        Assert.Equal("1", r.Element("FocusRadioNr")!.Value);
        Assert.Equal("IK8XYZ", r.Element("OpCall")!.Value);
        Assert.Equal("F1", r.Element("FunctionKeyCaption")!.Value);
        Assert.Equal("IC-7610", r.Element("RadioName")!.Value);
        foreach (var f in new[] { "app", "StationName", "Mode", "FocusEntry", "EntryWindowHwnd", "Antenna", "Rotors", "IsStereo", "AuxAntSelected", "AuxAntSelectedName", "IsConnected" })
            Assert.NotNull(r.Element(f));
    }

    [Fact]
    public void OfferRadioInfo_SendsUdpOnChangeOnly()
    {
        using var rx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        rx.Client.ReceiveTimeout = 3000;
        using var b = new N1mmBroadcaster();
        b.SetTargets($"127.0.0.1:{((IPEndPoint)rx.Client.LocalEndPoint!).Port}");
        Assert.True(b.OfferRadioInfo(R(7010), T0));
        Assert.False(b.OfferRadioInfo(R(7010), T0.AddSeconds(1)));
        Assert.True(b.OfferRadioInfo(R(7010, tx: true), T0.AddSeconds(2)));
        Assert.Equal(2, b.RadioInfoSent);
        var from = new IPEndPoint(IPAddress.Any, 0);
        Assert.Contains("<IsTransmitting>False</IsTransmitting>", Encoding.UTF8.GetString(rx.Receive(ref from)));
        Assert.Contains("<IsTransmitting>True</IsTransmitting>", Encoding.UTF8.GetString(rx.Receive(ref from)));
    }

    // ---------- rotore con overlap ----------

    [Theory]
    [InlineData(30, 400, 450, 390)]    // nell'overlap: avanti fino a 390, non indietro fino a 30
    [InlineData(30, 100, 450, 30)]     // da 100° a 30°: la strada normale
    [InlineData(10, 350, 450, 370)]    // da 350° a 10°: attraverso il nord, nell'overlap
    [InlineData(10, 350, 360, 10)]     // senza overlap: sempre 0–360
    [InlineData(100, 350, 450, 100)]   // 460 supera la corsa: resta 100
    [InlineData(90, 400, 450, 450)]    // 450 è ammesso
    [InlineData(0, 380, 450, 360)]
    [InlineData(200, 420, 450, 200)]
    public void Overlap_ShortestPath(double target, double current, double max, double expected)
        => Assert.Equal(expected, Bearing.Overlap(target, current, max));

    [Fact]
    public void Overlap_UnknownPositionAndBidirectional()
    {
        Assert.Equal(30, Bearing.Overlap(30, null, 450));
        Assert.Equal(30, Bearing.Overlap(390, null, 450));
        Assert.Equal(370, Bearing.Overlap(190, 350, 450, 180));   // dipolo: 10° = 190°, da 350° si va a 370
        Assert.Equal(10, Bearing.Overlap(190, 100, 450, 180));
    }

    [Fact]
    public async Task RotatorManager_UsesOverlap()
    {
        var rot = new FakeRotator { AzimuthDeg = 400 };
        var mgr = new RotatorManager();
        var b = mgr.Add(rot);
        b.MaxAzimuthDeg = 450;
        await mgr.TurnAsync("20", 1, 30);
        Assert.Equal(390, rot.TargetDeg);
        b.MaxAzimuthDeg = 360;
        await mgr.TurnAsync("20", 1, 30);
        Assert.Equal(30, rot.TargetDeg);
    }

    sealed class FakeRotator : IRotator
    {
        public string Name => "finto";
        public YaContest.Radio.DeviceStatus Status => YaContest.Radio.DeviceStatus.Connected;
        public string LastError => "";
        public double? AzimuthDeg { get; set; }
        public double? ElevationDeg => null;
        public double? TargetDeg { get; private set; }
        public bool CanReadPosition => true;
        public event Action<IRotator>? PositionChanged { add { } remove { } }
        public event Action<YaContest.Radio.DeviceStatus, string>? StatusChanged { add { } remove { } }
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double azimuthDeg, double? elevationDeg = null) { TargetDeg = azimuthDeg; return Task.CompletedTask; }
        public void Stop() { }
        public void Dispose() { }
    }

    // ---------- filtri della band map ----------

    [Fact]
    public void SpotFilter_Rules()
    {
        var none = new SpotFilter();
        Assert.False(none.IsActive);
        Assert.True(none.Passes(new SpotFacts(SpotSource.Cluster, true, true, false, 0)));

        var f = new SpotFilter { HideDupes = true };
        Assert.False(f.Passes(new SpotFacts(SpotSource.Cluster, true, true, false, 1)));
        Assert.True(f.Passes(new SpotFacts(SpotSource.Cluster, false, true, false, 1)));     // collegato ma non doppio (regole che lo permettono)
        f = new SpotFilter { HideWorked = true };
        Assert.False(f.Passes(new SpotFacts(SpotSource.Cluster, false, true, false, 1)));
        f = new SpotFilter { OnlyMults = true };
        Assert.False(f.Passes(new SpotFacts(SpotSource.Rbn, false, false, false, 3)));
        Assert.True(f.Passes(new SpotFacts(SpotSource.Rbn, false, false, true, 3)));
        f = new SpotFilter { MinPoints = 3 };
        Assert.False(f.Passes(new SpotFacts(SpotSource.Cluster, false, false, true, 2)));
        Assert.True(f.Passes(new SpotFacts(SpotSource.Cluster, false, false, false, 3)));
        Assert.False(f.Passes(new SpotFacts(SpotSource.Cluster, false, false, false, null)));   // non collegabile (punti sconosciuti)
        f = new SpotFilter().WithSources(new[] { SpotSource.Rbn, SpotSource.Kst });
        Assert.True(f.IsActive);
        Assert.False(f.Passes(new SpotFacts(SpotSource.Rbn, false, false, true, 3)));
        Assert.True(f.Passes(new SpotFacts(SpotSource.Skimmer, false, false, false, 1)));
    }

    [Fact]
    public void SpotFilter_SourcesRoundTrip()
    {
        var h = SpotFilter.ParseSources("kst, RBN ,nonsense");
        Assert.Equal(new[] { SpotSource.Rbn, SpotSource.Kst }, h.OrderBy(x => x));
        Assert.Equal("rbn,kst", SpotFilter.FormatSources(h));
        Assert.Empty(SpotFilter.ParseSources(""));
    }

    [Fact]
    public void Gaps_CountHiddenSpotsToo()
    {
        // la band map passa a BandGaps.Free le frequenze di tutti gli spot, anche quelli nascosti dai filtri
        var all = new[] { 14010.0, 14020.0, 14030.0 };
        var shown = new[] { 14010.0 };   // gli altri due sono doppi nascosti
        var free = BandGaps.Free(all, 14000, 14040, 1);
        Assert.DoesNotContain(free, g => g.FromKHz < 14020 && g.ToKHz > 14020);
        Assert.Contains(BandGaps.Free(shown, 14000, 14040, 1), g => g.FromKHz < 14020 && g.ToKHz > 14020);
    }
}
