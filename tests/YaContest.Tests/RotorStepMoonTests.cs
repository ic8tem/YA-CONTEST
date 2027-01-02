// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.Core.Geo;
using YaContest.Radio;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorStepMoonTests
{
    sealed class Fake : IRotator, ISpeedRotator
    {
        public string Name => "finto"; public DeviceStatus Status => DeviceStatus.Connected; public string LastError => "";
        public double? AzimuthDeg { get; set; } public double? ElevationDeg => null; public double? TargetDeg => null; public bool CanReadPosition => true;
        public List<double> Sent = new(); public double? El; public List<int> Speeds = new(); public int Stops;
        public bool CanSpeed => true; public void SetSpeed(int p) => Speeds.Add(p);
#pragma warning disable CS0067
        public event Action<IRotator>? PositionChanged; public event Action<DeviceStatus, string>? StatusChanged;
#pragma warning restore CS0067
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask; public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double a, double? e = null) { Sent.Add(a); El = e; return Task.CompletedTask; }
        public void Stop() => Stops++; public void Dispose() { }
    }
    static readonly DateTime T0 = new(2027, 1, 3, 9, 0, 0, DateTimeKind.Utc);

    /// <summary>Rotore bloccato: lo STOP e il tempo non lo liberano, il primo comando accettato sì.</summary>
    [Fact]
    public void Fermato_per_sicurezza_si_muove_solo_a_mano()
    {
        var r = new Fake { AzimuthDeg = 100 }; var u = new RotorUnit(new RotorConfig { Type = "gs232", MaxAz = 350 }, r);
        Assert.False(u.NeedsHand); u.Goto(200, T0); Assert.False(u.NeedsHand);
        Assert.Equal(RotorAlarm.Stalled, u.Tick(T0.AddSeconds(20), 10, 0)); Assert.True(u.NeedsHand);
        u.Stop(); u.Tick(T0.AddSeconds(99), 10, 0); Assert.True(u.NeedsHand);
        Assert.NotEqual(RotorRefusal.None, u.Goto(355, T0)); Assert.True(u.NeedsHand);   // rifiutato: niente è cambiato
        Assert.Equal(RotorRefusal.None, u.Nudge(5, T0.AddSeconds(100))); Assert.False(u.NeedsHand);
        // un OK nelle impostazioni riapre i rotori: il fermo resta, su quel rotore soltanto
        var set = new RotorSet(); RotorUnit Open(string port) => set.Add(new RotorConfig { Type = "gs232", Port = port }, new Fake { AzimuthDeg = 100 });
        var a = Open("COM3"); Open("COM4"); a.Goto(200, T0); a.Tick(T0.AddSeconds(20), 10, 0);
        set.Dispose(); a = Open("COM3"); Assert.True(a.NeedsHand); Assert.False(Open("COM4").NeedsHand);
        a.Goto(150, T0); set.Dispose(); Assert.False(Open("COM3").NeedsHand);
    }

    [Fact]
    public void I_passi_in_fila_si_sommano()
    {
        var r = new Fake { AzimuthDeg = 100 }; var u = new RotorUnit(new RotorConfig { Type = "gs232" }, r);
        u.Nudge(5, T0); u.Nudge(5, T0.AddSeconds(1)); u.Nudge(-1, T0.AddSeconds(2));
        Assert.Equal(new double[] { 105, 110, 109 }, r.Sent);
        u.Tick(T0.AddSeconds(3), 0, 0); r.AzimuthDeg = 109; u.Tick(T0.AddSeconds(4), 0, 0);
        u.Nudge(1, T0.AddSeconds(30)); Assert.Equal(110, r.Sent[^1]);   // fermo da un pezzo: si parte dalla lettura
    }

    [Fact]
    public void Un_passo_non_fa_fare_il_giro_dall_altra_parte()
    {
        var r = new Fake { AzimuthDeg = 358 }; var c = new RotorConfig { Type = "gs232" }; var u = new RotorUnit(c, r);
        Assert.Equal(RotorRefusal.OutOfTravel, u.Nudge(5, T0)); Assert.Empty(r.Sent);
        c.MaxAz = 450; Assert.Equal(RotorRefusal.None, u.Nudge(5, T0)); Assert.Equal(363, r.Sent[0]);
        c.MaxAz = 360; c.Sectors = "340-350"; Assert.Equal(RotorRefusal.ForbiddenSector, new RotorUnit(c, r).Nudge(-10, T0));
        // fine corsa a Sud: il nord si attraversa, il sud no
        var n = new RotorConfig { Type = "gs232", NorthPassing = true };
        Assert.Equal(RotorRefusal.None, new RotorUnit(n, r).Nudge(5, T0)); r.AzimuthDeg = 178;
        Assert.Equal(RotorRefusal.OutOfTravel, new RotorUnit(n, r).Nudge(5, T0));
        // correzione della lettura: i passi sono dell'antenna
        r.AzimuthDeg = 100; r.Sent.Clear(); new RotorUnit(new RotorConfig { Type = "gs232", AzOffset = 20 }, r).Nudge(2, T0); Assert.Equal(102, r.Sent[0]);
    }

    [Fact]
    public void La_rampa_sale_e_scende()
    {
        var c = new RotorConfig { RampStart50 = 2, RampStart75 = 3, RampStop75 = 2, RampStop50 = 1 };
        Assert.Equal(new[] { 50, 50, 75, 75, 100 }, new[] { 0, 1.9, 2, 4.9, 5 }.Select(t => RotorRamp.Percent(c, t, 200, 4)));
        Assert.Equal(new[] { 100, 75, 75, 50 }, new double[] { 13, 11, 5, 3 }.Select(g => RotorRamp.Percent(c, 99, g, 4)));
        Assert.Equal(50, RotorRamp.Percent(c, 0, 3, 4));
    }

    [Fact]
    public void Giro_con_la_rampa_dalla_partenza_all_arrivo()
    {
        var r = new Fake { AzimuthDeg = 0 }; var u = new RotorUnit(new RotorConfig { Type = "gs232", Ramp = true }, r);
        u.Goto(90, T0); var t = T0; double az = 0;
        for (int i = 0; i < 400 && r.Speeds.LastOrDefault() is var v; i++)
        {
            t = t.AddSeconds(0.25); az = Math.Min(90, az + 4 * 0.25 * v / 100.0);
            if (i % 2 == 0) r.AzimuthDeg = Math.Round(az);
            if (i % 4 == 0) u.Tick(t, 10, 120);
            u.RampTick(t);
        }
        Assert.Equal(new[] { 50, 75, 100, 75, 50, 100 }, r.Speeds); Assert.Equal(90, r.AzimuthDeg); Assert.Null(u.RampPercent); Assert.Equal(0, r.Stops);
        // STOP a metà: la velocità torna piena
        u.Goto(0, t); Assert.Equal(50, r.Speeds[^1]); u.Stop(); Assert.Equal(100, r.Speeds[^1]);
        // rampa spenta, o tipo che non la sa fare: nessun comando di velocità
        r.Speeds.Clear(); new RotorUnit(new RotorConfig { Type = "spid", Ramp = true }, r).Goto(50, t); new RotorUnit(new RotorConfig { Type = "gs232" }, r).Goto(50, t); Assert.Empty(r.Speeds);
    }

    [Fact]
    public void L_elevazione_va_solo_ai_rotori_che_ce_l_hanno()
    {
        var r = new Fake { AzimuthDeg = 100 };
        new RotorUnit(new RotorConfig { Type = "gs232" }, r).Goto(120, T0, 30); Assert.Null(r.El);
        new RotorUnit(new RotorConfig { Type = "gs232", Elevation = true }, r).Goto(120, T0, 30); Assert.Equal(30, r.El);
    }

    [Fact]
    public void Luna_dell_esempio_di_Meeus()
    {
        // Astronomical Algorithms, esempio 47.a: 12 aprile 1992, 0h TD → AR 134,688°, declinazione +13,768°, 368 409,7 km
        var p = MoonEphemeris.Compute(new DateTime(1992, 4, 12, 0, 0, 0, DateTimeKind.Utc).AddSeconds(-67.6), 0, 0, 0, false);
        Assert.Equal(134.688, p.RaGeo, 2); Assert.Equal(13.768, p.DecGeo, 2); Assert.Equal(368409.7, p.Dist, 0);
    }

    [Fact]
    public void Luna_sorge_tramonta_e_il_Doppler_cambia_segno()
    {
        var t = new DateTime(2027, 10, 23, 0, 0, 0, DateTimeKind.Utc);
        var rise = MoonEphemeris.NextCross(t, 42, 12, 0, true)!.Value; var set = MoonEphemeris.NextCross(rise.AddMinutes(10), 42, 12, 0, false)!.Value;
        Assert.InRange((set - rise).TotalHours, 7, 17);
        Assert.InRange(MoonEphemeris.At(rise, 42, 12).El, -0.1, 0.1);
        // la Luna si avvicina appena sorta e si allontana al tramonto: a 144 MHz qualche centinaio di Hz
        Assert.InRange(MoonEphemeris.Doppler(rise, 42, 12, 42, 12, 144), 150, 500); Assert.InRange(MoonEphemeris.Doppler(set, 42, 12, 42, 12, 144), -500, -150);
    }

    [Fact]
    public void Inseguimento_a_passi_e_attesa()
    {
        var m = new MoonTrack(); var rise = MoonEphemeris.NextCross(new DateTime(2027, 10, 23, 0, 0, 0, DateTimeKind.Utc), 42, 12, 5, true)!.Value;
        Assert.Null(m.Next(rise.AddMinutes(-20), 42, 12, 5, 2)); Assert.True(m.Waiting);
        int n = 0; for (int s = 60; s <= 3660; s += 10) if (m.Next(rise.AddSeconds(s), 42, 12, 5, 2) is { } to) { n++; Assert.True(to.El >= 5); }
        Assert.InRange(n, 5, 10);   // in un'ora la Luna fa circa 14 gradi
    }

    [Theory]
    [InlineData("ARRLEME", true)] [InlineData("ARRL International EME", true)] [InlineData("Contest EME ARI 2027", true)] [InlineData("OKMOONCONTEST", true)]
    [InlineData("MOON Contest (OK2VBZ)", true)] [InlineData("Contest Romagna 144 MHz", false)] [InlineData("Extreme DX", false)] [InlineData("SIEMENS CUP", false)] [InlineData(null, false)]
    public void Contest_via_Luna(string? n, bool eme) => Assert.Equal(eme, MoonEphemeris.IsEmeContest(n));

    [Fact]
    public void Vento()
    {
        var url = WindWatch.Url("JN70CN"); Assert.Contains("latitude=40.5&longitude=15", url);
        var w = WindWatch.Parse("""{"current":{"wind_speed_10m":30,"wind_gusts_10m":52,"wind_direction_10m":310},"hourly":{"time":["a","b"],"wind_speed_10m":[35,40],"wind_gusts_10m":[null,71],"wind_direction_10m":[310,320]}}""")!;
        Assert.Equal(new WindReading(71, 320, true), w);
        Assert.Equal(140, WindWatch.Align(320, 100)); Assert.Equal(320, WindWatch.Align(320, 10)); Assert.Equal(320, WindWatch.Align(320, null));
    }

    [Fact]
    public void Con_l_antenna_alzata_il_retro_non_vale()
    {
        var r = new Fake { AzimuthDeg = 300 }; var c = new RotorConfig { Type = "gs232", Bidirectional = true, Elevation = true };
        new RotorUnit(c, r).Goto(120, T0, 35); Assert.Equal(120, r.Sent[^1]);
        new RotorUnit(c, r).Goto(120, T0, 0); Assert.Equal(300, r.Sent[^1]);
    }

    [Fact]
    public void Senza_posizione_niente_rampa_e_se_si_perde_si_torna_al_massimo()
    {
        var c = new RotorConfig { Type = "gs232", Ramp = true }; var r = new Fake(); var u = new RotorUnit(c, r);
        u.Goto(90, T0); Assert.Empty(r.Speeds);
        r.AzimuthDeg = 0; u.Goto(90, T0); Assert.Equal(50, r.Speeds[^1]); r.AzimuthDeg = null; u.RampTick(T0.AddSeconds(1)); Assert.Equal(100, r.Speeds[^1]);
    }
}
