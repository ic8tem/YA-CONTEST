// YA-CONTEST — GPL-3.0-or-later
// Rotori multipli, rotori e accordatore della stazione remota, CW via CAT a parole, RTTY tenuta aperta, SPE Taurus.
using System.Collections.Concurrent;
using System.Diagnostics;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Amplifier;
using YaContest.Radio.IpTrx;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.Rotators;

using Xunit;

namespace YaContest.Tests;

public class RotorAndCwCatTests
{
    static bool Wait(Func<bool> cond, int ms = 8000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < ms) { if (cond()) return true; Thread.Sleep(10); }
        return cond();
    }

    sealed class Rotor : IRotator
    {
        public string Name => "finto";
        public DeviceStatus Status { get; set; } = DeviceStatus.Connected;
        public string LastError => "";
        public double? AzimuthDeg { get; set; }
        public double? ElevationDeg => null;
        public double? TargetDeg { get; private set; }
        public bool CanReadPosition { get; set; } = true;
        public int Stops;
        public event Action<IRotator>? PositionChanged { add { } remove { } }
        public event Action<DeviceStatus, string>? StatusChanged { add { } remove { } }
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double az, double? el = null) { TargetDeg = az; return Task.CompletedTask; }
        public void Stop() => Stops++;
        public void Dispose() { }
    }

    static double? Plan(RotorConfig c, double az, double? from, RotorRefusal expected = RotorRefusal.None)
    {
        var r = RotorPlanner.Plan(c, az, from, out var why);
        Assert.Equal(expected, why);
        return r;
    }

    [Fact]
    public void Planner_SectorsTravelAndOffsets()
    {
        // settore 80–100 vietato: da 60 a 120 non c'è altra strada (0–360), da 60 a 90 ci si finirebbe dentro
        var c = new RotorConfig { Type = "gs232", Sectors = "80-100" };
        Plan(c, 120, 60, RotorRefusal.ForbiddenSector);
        Plan(c, 90, 60, RotorRefusal.ForbiddenSector);
        Assert.Equal(40, Plan(c, 40, 60));
        Assert.Equal(120, Plan(c, 120, 90));   // da dentro si può uscire
        // con l'overlap si evita il settore passando dal nord
        var o = new RotorConfig { Type = "gs232", MaxAz = 450, Sectors = "200-340" };
        Assert.Equal(370, Plan(o, 10, 350));
        // corsa ridotta
        Plan(new RotorConfig { Type = "spid", MaxAz = 180 }, 270, 10, RotorRefusal.OutOfTravel);
        // dipolo: l'altra estremità è dentro la corsa
        Assert.Equal(90, Plan(new RotorConfig { Type = "spid", MaxAz = 180, Bidirectional = true }, 270, 10));
        // fine corsa a Sud: da 350 a 10 si passa dal nord; il comando resta 0–360
        Assert.Equal(10, Plan(new RotorConfig { Type = "gs232", NorthPassing = true }, 10, 350));
        // antenna montata storta di 15°
        Assert.Equal(85, Plan(new RotorConfig { Type = "gs232", AzOffset = 15 }, 100, 0));
        // strada decisa da un altro programma: si guarda solo l'arrivo
        Assert.Equal(120, Plan(new RotorConfig { Type = "pstrotator", Sectors = "80-100" }, 120, 60));
    }

    [Fact]
    public void Sectors_AndMigration()
    {
        Assert.Equal(new[] { (300.0, 80.0), (90.0, 20.0) }, RotorConfig.ParseSectors("300-20; 90-110", out var ok).ToArray()); Assert.True(ok);
        RotorConfig.ParseSectors("nord", out ok); Assert.False(ok);
        Assert.Empty(RotorConfig.ParseSectors("", out ok)); Assert.True(ok);
        Assert.Empty(RotorConfig.FromSingle("none", 1, "", "", 360));
        var m = Assert.Single(RotorConfig.FromSingle("gs232", 1, "COM5", "x", 450));
        Assert.Equal(("gs232", "COM5", "", 450), (m.Type, m.Port, m.Host, m.MaxAz));
        Assert.Equal("10.0.0.5:12000", Assert.Single(RotorConfig.FromSingle("pstrotator", 1, "", "10.0.0.5:12000", 360)).Host);
    }

    [Fact]
    public void Unit_RepeatsCommandWhenRotorDoesNotStart_SameStopTime()
    {
        var t0 = new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);
        var r = new Rotor { AzimuthDeg = 10 }; var u = new RotorUnit(new RotorConfig { Type = "gs232" }, r);
        u.Goto(100, t0); var a = Enumerable.Range(1, 11).Select(s => u.Tick(t0.AddSeconds(s), 10, 120)).ToList();
        Assert.Equal(new[] { 4, 7 }, a.Select((x, i) => (x, i)).Where(x => x.x == RotorAlarm.Repeated).Select(x => x.i + 1));
        Assert.Equal(RotorAlarm.Stalled, a[^1]); Assert.Equal(1, r.Stops); Assert.False(u.Moving);
        // partito al primo colpo: nessuna ripetizione, nemmeno se poi si blocca
        u.Goto(100, t0); r.AzimuthDeg = 14; Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(1), 10, 120));
        Assert.All(Enumerable.Range(2, 9), s => Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(s), 10, 120)));
        // fermato a mano: niente comandi dopo lo STOP
        r.AzimuthDeg = 10; u.Goto(100, t0); u.Stop(); Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(5), 10, 120));
    }

    [Fact]
    public void Unit_StopsWhenStalledOrTooLong_NotWhenArrived()
    {
        var t0 = new DateTime(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);
        var r = new Rotor { AzimuthDeg = 10 };
        var u = new RotorUnit(new RotorConfig { Type = "gs232" }, r);
        u.Goto(100, t0);
        Assert.Equal(RotorAlarm.Repeated, u.Tick(t0.AddSeconds(9), 10, 120));
        r.AzimuthDeg = 20;
        Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(12), 10, 120));
        Assert.Equal(RotorAlarm.Stalled, u.Tick(t0.AddSeconds(23), 10, 120));
        Assert.Equal(1, r.Stops); Assert.False(u.Moving);
        u.Goto(100, t0); r.AzimuthDeg = 97;
        Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(5), 10, 120)); Assert.False(u.Moving); Assert.Equal(1, r.Stops);
        u.Goto(300, t0); r.AzimuthDeg = 150;
        Assert.Equal(RotorAlarm.TooLong, u.Tick(t0.AddSeconds(121), 0, 120)); Assert.Equal(2, r.Stops);
        // senza lettura non si inventa un blocco
        r.AzimuthDeg = null; u.Goto(10, t0);
        Assert.Equal(RotorAlarm.None, u.Tick(t0.AddSeconds(60), 10, 120)); Assert.Equal(2, r.Stops);
    }

    [Fact]
    public void Set_TurnsBandRotorsWithTheirOffset_AndStopsAll()
    {
        using var s = new RotorSet();
        Rotor a = new() { AzimuthDeg = 0 }, b = new() { AzimuthDeg = 0 }, c = new() { AzimuthDeg = 0 };
        s.Add(new RotorConfig { Type = "gs232", Bands = { "20" } }, a);
        s.Add(new RotorConfig { Type = "gs232", Bands = { "20" }, Offset = 180 }, b);
        var uc = s.Add(new RotorConfig { Type = "gs232", Bands = { "2" } }, c);
        Assert.Empty(s.Turn("20", 45));
        Assert.Equal((45.0, 225.0), (a.TargetDeg!.Value, b.TargetDeg!.Value)); Assert.Null(c.TargetDeg);
        s.Selected = uc; s.Turn("20", 90); Assert.Equal(90, c.TargetDeg); Assert.Equal(45, a.TargetDeg);
        s.StopAll(); Assert.Equal(3, a.Stops + b.Stops + c.Stops);
    }

    [Fact]
    public void Remote_RotorsTunerAndUnlock()
    {
        using var srv = new FakeIpTrxServer();
        var key = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        srv.ClientKey = key;
        using var client = new IpTrxClient(new IpTrxClientSettings { Host = "127.0.0.1", ControlPort = srv.ControlPort, AudioPort = srv.AudioPort, MasterKey = key, Callsign = "IK0TEST", AppVersion = "0.6.5" });
        var rig = new IpTrxRig(client);
        rig.ConnectAsync().Wait();
        Assert.True(Wait(() => client.Connected && client.Telemetry?.Tuner == 1), client.Status);
        var one = new IpTrxRotator(client, 2); var all = new IpTrxRotator(client, 0);
        Assert.Equal(DeviceStatus.Error, one.Status);   // il server non ha ancora mandato rotori
        srv.Control!.SendAsync(new MsgWriter(Msg.RotorList).I32(2).Str("Yagi").Str("#FF0000").U8(0).Str("Loop").Str("#00FF00").U8(0).Build()).Wait();
        srv.Control!.SendAsync(new MsgWriter(Msg.RotorStatus).I32(2).F32(10).F32(float.NaN).F32(float.NaN).U8(0).Str("").F32(222).F32(float.NaN).F32(90).U8(1).Str("").Build()).Wait();
        Assert.True(Wait(() => one.AzimuthDeg == 222));
        Assert.Equal(("Loop", "#00FF00", DeviceStatus.Connected), (one.Name, one.RemoteColor, one.Status));
        Assert.Equal(10, all.AzimuthDeg);
        one.SetAzimuthAsync(135).Wait(); all.Stop();
        client.SetRadioCtl("TUNER", 0); client.SwrUnlock();
        Assert.True(Wait(() => new[] { Msg.RotorGoto, Msg.RotorStop, Msg.SetRadioCtl, Msg.SwrUnlock }.All(m => srv.Received.Any(x => x.Type == m))));
        var g = new MsgReader(srv.Received.First(m => m.Type == Msg.RotorGoto).Data);
        Assert.Equal((1, 135f, true), (g.I32(), g.F32(), float.IsNaN(g.F32())));
        Assert.Equal(-1, new MsgReader(srv.Received.First(m => m.Type == Msg.RotorStop).Data).I32());
        var k = new MsgReader(srv.Received.First(m => m.Type == Msg.SetRadioCtl).Data);
        Assert.Equal(("TUNER", 0f), (k.Str(), k.F32()));
    }

    // ------------------------------------------------------------------ CW via CAT

    /// <summary>Radio finta: registra i comandi e quando arrivano.</summary>
    sealed class MorseRig : IRig
    {
        public MorseRig(string name) { Name = name; }
        public readonly ConcurrentQueue<(string Text, long Ms)> Sent = new();
        public readonly Stopwatch Clock = Stopwatch.StartNew();
        public int Stops, Speed;
        public string Name { get; }
        public DeviceStatus Status => DeviceStatus.Connected;
        public string LastError => "";
        public double FreqKHz => 14025;
        public double? TxFreqKHz => null;
        public Mode Mode => Mode.CW;
        public string RawMode => "CW";
        public bool Split => false;
        public int RitHz => 0;
        public bool Ptt => false;
        public bool CanSendMorse => true;
        public int FilterHz => 0;
        public event Action<IRig>? FrequencyChanged { add { } remove { } }
        public event Action<IRig>? ModeChanged { add { } remove { } }
        public event Action<IRig>? FilterChanged { add { } remove { } }
        public event Action<DeviceStatus, string>? StatusChanged { add { } remove { } }
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetFreqAsync(double khz) => Task.CompletedTask;
        public Task SetModeAsync(Mode mode) => Task.CompletedTask;
        public Task SetFilterAsync(string rawMode, int hz) => Task.CompletedTask;
        public Task SetPttAsync(bool on) => Task.CompletedTask;
        public Task SetSplitAsync(bool on, double? txKHz = null) => Task.CompletedTask;
        public Task SetRitAsync(int hz) => Task.CompletedTask;
        public Task<int?> GetCwPitchAsync() => Task.FromResult<int?>(null);
        public Task SendMorseAsync(string text) { Sent.Enqueue((text, Clock.ElapsedMilliseconds)); return Task.CompletedTask; }
        public Task StopMorseAsync() { Interlocked.Increment(ref Stops); return Task.CompletedTask; }
        public Task<bool> SetKeySpeedAsync(int wpm) { Speed = wpm; return Task.FromResult(true); }
        public void Dispose() { }
    }

    [Fact]
    public async Task CwCat_Yaesu_WholeWords_NeverOverlapping()
    {
        var rig = new MorseRig("Yaesu FTDX10 su COM4");
        using var k = new RigCwKeyer(rig);
        k.SetSpeed(60);
        Assert.True(k.ByWords);
        Task<bool>? last = null;
        foreach (var c in "TU 5 K") last = k.SendAsync(c.ToString());
        Assert.True(await last!.WaitAsync(TimeSpan.FromSeconds(10)));
        var s = rig.Sent.ToArray();
        // nessun carattere da solo (Hamlib lo prende come numero di memoria), parole intere
        Assert.Equal("TU 5 K", string.Concat(s.Select(x => x.Text)).Trim());
        Assert.All(s, x => Assert.True(x.Text.Length >= 2, x.Text));
        for (int i = 1; i < s.Length; i++)
            Assert.True(s[i].Ms - s[i - 1].Ms >= MorseTiming.DurationMs(s[i - 1].Text, 60) - 20, $"{s[i].Ms - s[i - 1].Ms} ms fra «{s[i - 1].Text}» e «{s[i].Text}»");
        Assert.Equal(60, rig.Speed);
        Assert.True(Wait(() => !k.IsSending, 2000));
    }

    [Fact]
    public async Task CwCat_Icom_LettersAtOnce_And_MessageInOnePiece()
    {
        var rig = new MorseRig("Icom IC-7610 su COM3");
        using var k = new RigCwKeyer(rig);
        k.SetSpeed(40);
        Assert.False(k.ByWords);
        var t = k.SendAsync("A");
        Assert.True(Wait(() => rig.Sent.Count == 1, 5000));   // senza aspettare la fine della parola
        Assert.True(await t.WaitAsync(TimeSpan.FromSeconds(5)));
        Assert.True(await k.SendAsync("CQ TEST IK0TEST ").WaitAsync(TimeSpan.FromSeconds(20)));
        Assert.Equal("CQ TEST IK0TEST ", rig.Sent.Last().Text);
    }

    [Fact]
    public async Task CwCat_Abort_EmptiesQueue_AndNextMessageGoes()
    {
        var rig = new MorseRig("Yaesu FT-891");
        using var k = new RigCwKeyer(rig);
        k.SetSpeed(20);
        var a = k.SendAsync("CQ CQ CQ DE IK0TEST ");
        Assert.True(Wait(() => !rig.Sent.IsEmpty, 10000));
        var b = k.SendAsync("SECONDO ");   // in coda dietro al primo
        k.Abort();
        Assert.False(await a.WaitAsync(TimeSpan.FromSeconds(10))); Assert.False(await b.WaitAsync(TimeSpan.FromSeconds(10)));
        k.SetSpeed(60);
        Assert.True(await k.SendAsync("TU ").WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.Equal("TU ", rig.Sent.Last().Text);
        Assert.Equal(1, rig.Stops);
        Assert.DoesNotContain(rig.Sent, x => x.Text.Contains("SECONDO"));
    }

    [Theory]
    [InlineData("CIA", true, false, 0)]       // parola non finita
    [InlineData("CIA", true, true, 3)]        // pausa: parte
    [InlineData("CIAO MA", true, false, 5)]
    [InlineData("CIA", false, false, 3)]
    [InlineData("", true, true, 0)]
    public void CwCat_ChunkLength(string pending, bool words, bool paused, int n) => Assert.Equal(n, RigCwKeyer.ChunkLength(pending, words, 45, paused));

    [Fact]
    public void CwCat_LongTextSplitsAtWords_AndCleans()
    {
        var text = "CQ CONTEST DE IK0TEST IK0TEST IK0TEST TEST K QRZ";
        int n = RigCwKeyer.ChunkLength(text, true, 45, true);
        Assert.InRange(n, 2, 45); Assert.Equal(' ', text[n - 1]);
        Assert.Equal("TU 73", RigCwKeyer.Clean("tu; 73è"));
    }

    // ------------------------------------------------------------------ RTTY e SPE

    [Fact]
    public void Fsk_Hold_KeepsPttUntilReleased()
    {
        var (near, far) = MemoryPortTransport.CreatePair("LIVE");
        var p = new SharedPort(near); p.Acquire();
        try
        {
            using var fsk = new FskKeyer(p, PortLine.Dtr) { PreambleLtrs = 1, Baud = 300, Hold = true };
            var text = new System.Text.StringBuilder();
            fsk.Echo += c => { lock (text) text.Append(c); };
            Assert.True(fsk.SendAsync("CQ 5").Wait(3000));
            Thread.Sleep(200);
            Assert.True(fsk.IsSending);          // coda vuota, ma si resta in trasmissione
            Assert.True(fsk.SendAsync("9 K").Wait(3000));
            Assert.True(fsk.IsSending);
            fsk.Hold = false;
            Assert.True(Wait(() => !fsk.IsSending, 2000));
            Assert.Equal("CQ 59 K", text.ToString());
        }
        finally { p.Release(); }
    }

    [Theory]
    [InlineData("15T", "Expert 1.5K-Taurus")]
    [InlineData("10T", "Expert 1.0K-Taurus")]
    [InlineData("20K", "Expert 2K-FA")]
    public void Spe_Models(string id, string name)
        => Assert.Equal(name, SpeExpertProtocol.ParseStatus($",{id},S,R,x,1,00,1a,0r,L,0000, 0.00, 0.00, 0.0, 0.0, 33,  0,  0,N,N,")!.Model);
}
