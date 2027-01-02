// YA-CONTEST — GPL-3.0-or-later
// STOP del rotore (C8): esito guardato, ritentato, e «fermo» solo quando l'antenna non si muove più.
#pragma warning disable xUnit1031 // prove con thread: le attese bloccanti con tempo massimo sono volute
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Ports;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RotorStopTests
{
    sealed class Fake : IRotator
    {
        public string Name => "finto"; public DeviceStatus Status { get; set; } = DeviceStatus.Connected; public string LastError => "";
        public double? AzimuthDeg { get; set; } = 100; public double? ElevationDeg => null; public double? TargetDeg => null; public bool CanReadPosition { get; set; } = true;
        public bool Fresh = true; public bool PositionFresh => Fresh && Status == DeviceStatus.Connected;
        public int Stops, Moves; public Exception? Fail; public TaskCompletionSource? Hang;
#pragma warning disable CS0067
        public event Action<IRotator>? PositionChanged; public event Action<DeviceStatus, string>? StatusChanged;
#pragma warning restore CS0067
        public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask; public Task DisconnectAsync() => Task.CompletedTask;
        public Task SetAzimuthAsync(double a, double? e = null) { Moves++; return Task.CompletedTask; }
        public void Stop() => StopAsync();
        public Task StopAsync() { Stops++; return Hang?.Task ?? (Fail != null ? Task.FromException(Fail) : Task.CompletedTask); }
        public void Dispose() { }
    }

    static readonly DateTime T = DateTime.UtcNow;
    static (RotorUnit U, Fake F) Make() { var f = new Fake(); return (new RotorUnit(new RotorConfig { Type = "gs232" }, f), f); }
    static List<RotorStopNews> Run(RotorUnit u, int from, int to, Action<int>? each = null)
    { var l = new List<RotorStopNews>(); for (int s = from; s <= to; s++) { each?.Invoke(s); var n = u.TickStop(T.AddSeconds(s)); if (n != RotorStopNews.None) l.Add(n); } return l; }

    [Fact]
    public void Fermo_si_dice_solo_dopo_averlo_visto()
    {
        var (u, f) = Make(); u.Goto(200, T); u.Stop(T);
        Assert.Empty(Run(u, 1, 3, s => f.AzimuthDeg = 100 + 3 * s));   // ancora in moto per inerzia
        Assert.Equal(new[] { RotorStopNews.Stopped }, Run(u, 4, 20)); Assert.Equal(1, f.Stops); Assert.Equal("", u.CommandError);
    }

    [Fact]
    public void STOP_non_arrivato_si_dice_e_si_ritenta_finche_arriva()
    {
        var (u, f) = Make(); f.Fail = new IOException("porta caduta"); f.Status = DeviceStatus.Error; u.Stop(T);
        Assert.Equal(new[] { RotorStopNews.NotSent }, Run(u, 1, 10)); Assert.Equal(11, f.Stops);
        Assert.Contains("porta caduta", u.StopError); Assert.Contains("STOP non arrivato", u.CommandError);
        f.Fail = null; f.Status = DeviceStatus.Connected;
        Assert.Equal(new[] { RotorStopNews.Stopped }, Run(u, 11, 30)); Assert.Equal(12, f.Stops); Assert.Equal("", u.CommandError); Assert.False(u.NeedsHand);
    }

    [Fact]
    public void Se_non_arriva_mai_si_smette_e_resta_detto()
    {
        var (u, f) = Make(); f.Fail = new IOException("x"); u.Stop(T);
        Assert.Equal(new[] { RotorStopNews.NotSent, RotorStopNews.GivenUp }, Run(u, 1, 130)); Assert.True(u.NeedsHand); Assert.NotEqual("", u.CommandError);
        (u, f) = Make(); f.Fail = new NotSupportedException("non c'è"); u.Stop(T);
        Assert.Equal(new[] { RotorStopNews.GivenUp }, Run(u, 1, 10)); Assert.Equal(1, f.Stops);   // un comando che non esiste non si ripete
    }

    [Fact]
    public void Comando_fermo_in_coda_non_si_conta_come_arrivato()
    {
        var (u, f) = Make(); f.Hang = new(); u.Stop(T);
        Assert.Equal(new[] { RotorStopNews.NotSent }, Run(u, 1, 10)); Assert.Equal(1, f.Stops);
        f.Hang.SetResult(); Assert.Equal(new[] { RotorStopNews.Stopped }, Run(u, 11, 20));
    }

    [Fact]
    public void Se_gira_ancora_lo_STOP_si_ripete_e_poi_si_dice_di_togliere_corrente()
    {
        var (u, f) = Make(); u.Stop(T);
        Assert.Equal(new[] { RotorStopNews.StillTurning, RotorStopNews.StillTurning, RotorStopNews.Ineffective }, Run(u, 1, 60, s => f.AzimuthDeg = (100 + 5 * s) % 360));
        Assert.Equal(3, f.Stops); Assert.True(u.NeedsHand);
        // anche passando per il Nord, e anche se è lento
        (u, f) = Make(); u.Stop(T); Assert.Contains(RotorStopNews.StillTurning, Run(u, 1, 12, s => f.AzimuthDeg = (358 + s * 0.5) % 360));
    }

    [Fact]
    public void Senza_posizione_di_adesso_non_si_dice_fermo()
    {
        var (u, f) = Make(); f.CanReadPosition = false; u.Stop(T); Assert.Equal(new[] { RotorStopNews.Sent }, Run(u, 1, 10));
        (u, f) = Make(); f.Fresh = false; u.Stop(T); Assert.Equal(new[] { RotorStopNews.Sent }, Run(u, 1, 20));          // programma esterno muto
        (u, f) = Make(); u.Stop(T); f.Status = DeviceStatus.Error; Assert.Empty(Run(u, 1, 20));                            // porta caduta dopo lo STOP: si aspetta che torni
        f.Status = DeviceStatus.Connected; Assert.Equal(new[] { RotorStopNews.Stopped }, Run(u, 21, 30));
    }

    [Fact]
    public void Un_comando_nuovo_annulla_i_ritentativi()
    {
        var (u, f) = Make(); f.Fail = new IOException("x"); u.Stop(T); Run(u, 1, 2); int n = f.Stops;
        f.Fail = null; u.Goto(200, T.AddSeconds(3)); Assert.Empty(Run(u, 3, 20)); Assert.Equal(n, f.Stops); Assert.True(u.Moving);
    }

    [Fact]
    public void Il_fermo_di_sicurezza_parla_solo_se_va_male()
    {
        var (u, f) = Make(); u.Goto(200, T); for (int s = 1; s <= 12; s++) u.Tick(T.AddSeconds(s), 10, 120);
        Assert.Equal(1, f.Stops); Assert.Empty(Run(u, 12, 30));
        (u, f) = Make(); f.Fail = new IOException("x"); u.Goto(200, T); for (int s = 1; s <= 12; s++) u.Tick(T.AddSeconds(s), 10, 120);
        Assert.Equal(new[] { RotorStopNews.NotSent }, Run(u, 13, 20)); Assert.True(f.Stops > 3);
    }

    [Fact]
    public void GS232_con_la_porta_chiusa_lo_STOP_fallisce_e_torna_dopo()
    {
        var (a, b) = MemoryPortTransport.CreatePair("ROT"); b.Open(); var port = new SharedPort(a);
        int stops = 0; bool mute = false, run = true;
        var th = new Thread(() =>
        {
            var buf = new byte[64]; var rx = "";
            while (run)
            {
                int n; try { n = b.Read(buf, 0, 64, 20); } catch { return; }
                rx += System.Text.Encoding.ASCII.GetString(buf, 0, n);
                for (int i; (i = rx.IndexOf('\r')) >= 0; rx = rx[(i + 1)..])
                {
                    if (mute) continue;
                    if (rx[..i] == "S") stops++;
                    var r = System.Text.Encoding.ASCII.GetBytes("AZ=100\r"); b.Write(r, 0, r.Length);
                }
            }
        }) { IsBackground = true }; th.Start();
        using var g = new Gs232Rotator(port, release: false) { PollIntervalMs = 30, ReconnectDelayMs = 50 };
        Assert.True(g.ConnectAsync().Wait(3000));
        Assert.True(((IRotator)g).StopAsync().Wait(3000)); Assert.Equal(1, stops);
        mute = true; Assert.True(SpinWait.SpinUntil(() => g.Status == DeviceStatus.Error, 5000));   // controllore spento
        Assert.False(((IRotator)g).PositionFresh);
        var t = ((IRotator)g).StopAsync(); try { t.Wait(6000); } catch (AggregateException) { } Assert.True(t.IsFaulted);
        mute = false; Assert.True(SpinWait.SpinUntil(() => g.Status == DeviceStatus.Connected, 8000));
        Assert.True(((IRotator)g).StopAsync().Wait(3000)); Assert.Equal(2, stops);
        run = false; g.Dispose(); port.Dispose();
    }

    [Fact]
    public void EasyComm_I_dice_che_lo_STOP_non_c_e()
    {
        var (a, b) = MemoryPortTransport.CreatePair("EC"); b.Open(); var port = new SharedPort(a); using var r = new EasyCommRotator(port, easyComm2: false, release: false);
        Assert.True(r.ConnectAsync().Wait(3000)); var ex = Assert.ThrowsAny<AggregateException>(() => r.StopAsync().Wait(3000)); Assert.IsType<NotSupportedException>(ex.InnerException);
    }

    [Fact]
    public void UDP_senza_indirizzo_lo_STOP_fallisce()
    {
        using var r = new UdpRotator(RotatorUdpFormat.PstRotator, "non.esiste.invalid", 12000); Assert.False(r.PositionFresh);
        Assert.ThrowsAny<AggregateException>(() => r.StopAsync().Wait(15000));
    }

    [Fact]
    public void STOP_non_arrivato_passa_al_rotore_riaperto()
    {
        var c = new RotorConfig { Type = "gs232", Port = "COM9" }; using var set = new RotorSet();
        var f = new Fake { Fail = new IOException("porta caduta"), Status = DeviceStatus.Error };
        set.Add(c, f).Stop(T); set.Dispose();                                        // OK nelle impostazioni mentre si ritenta
        var g = new Fake { Fail = new IOException("non ancora"), Status = DeviceStatus.Error }; var u = set.Add(c, g);
        Assert.Equal(1, g.Stops); Assert.True(u.NeedsHand);
        g.Fail = null; g.Status = DeviceStatus.Connected; var now = DateTime.UtcNow; for (int s = 1; s <= 20; s++) u.TickStop(now.AddSeconds(s));
        Assert.Equal(2, g.Stops); Assert.Equal("", u.CommandError);
        set.Dispose(); var h = new Fake(); set.Add(c, h); Assert.Equal(0, h.Stops);   // arrivato: non si ripete
    }

    [Fact]
    public async Task Rotore_che_non_legge_la_posizione_ritrova_la_porta()
    {
        var usb = new PlugPort(); var port = new SharedPort(usb).Acquire();
        using var r = new EasyCommRotator(port, false) { PollIntervalMs = 20, ReconnectDelayMs = 50 };
        await r.ConnectAsync(); Assert.False(r.CanReadPosition); Assert.Equal(DeviceStatus.Connected, r.Status);
        usb.Unplug(); Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Error), r.Status.ToString());
        usb.Plugged = true; Assert.True(await PlugPort.Wait(() => r.Status == DeviceStatus.Connected)); Assert.Equal(2, usb.Opens);
        await r.SetAzimuthAsync(90).WaitAsync(TimeSpan.FromSeconds(5));
    }
}
