// YA-CONTEST — GPL-3.0-or-later
// Log di prova: finché è aperto non si trasmette e non si manda niente, ma fermare e rilasciare si può sempre; e si cancella solo lui.
using System.Net;
using System.Net.Sockets;
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

/// <summary>Il blocco vale per tutto il programma: queste prove non girano insieme alle altre.</summary>
[CollectionDefinition("Prova", DisableParallelization = true)]
public sealed class ProvaCollection { }

[Collection("Prova")]
public class PracticeLogTests : IDisposable
{
    readonly string _dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "ya-prova-" + Guid.NewGuid().ToString("N"))).FullName;
    static readonly StationInfo Me = new() { Call = "IC8TST", Locator = "JN70CN" };
    static Qso Q(string call = "DL1ABC", Mode m = Mode.CW, int min = 0) => new() { Call = call, Mode = m, Band = "20", FreqKHz = 14025, TimeUtc = new DateTime(2027, 1, 2, 12, min, 0, DateTimeKind.Utc), RcvdRst = "599", RcvdExch = new[] { "599", "123" }, SentRst = "599", SentExch = "599 001", SentNr = 1 };

    public PracticeLogTests() => PracticeLog.Active = true;
    public void Dispose() { PracticeLog.Active = false; Directory.Delete(_dir, true); }

    // ------------------------------------------------------------------ in aria

    [Theory, InlineData(PttMethod.Rts), InlineData(PttMethod.Cat), InlineData(PttMethod.None)]
    public async Task Il_PTT_non_si_chiude_e_non_resta_un_rilascio_da_ritentare(PttMethod how)
    {
        using var rig = new FakeRig(); await rig.ConnectAsync();
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open();
        using (var ptt = new PttController(how, how == PttMethod.Rts ? port : null, how == PttMethod.Cat ? rig : null) { LeadMs = 0, TailMs = 0 })
        {
            string said = ""; ptt.Refused += s => said = s;
            Assert.Throws<IOException>(ptt.On);   // anche in VOX: con l'audio la radio trasmetterebbe
            Assert.Equal(PracticeLog.NoTx, said);
            Assert.False(ptt.IsOn); Assert.False(ptt.Retry.Pending); Assert.False(rig.Tx); Assert.DoesNotContain("RTS+", usb.LineLog);
            PracticeLog.Active = false;           // un altro log: si trasmette di nuovo
            ptt.On(); Assert.True(ptt.IsOn);
            PracticeLog.Active = true;            // e quello che era in aria si può chiudere
            ptt.ForceOff(); Assert.False(ptt.IsOn); Assert.False(rig.Tx); Assert.False(usb.Rts);
        }
        port.Close();
    }

    [Theory, InlineData("CW"), InlineData("FSK"), InlineData("AUDIO")]
    public async Task I_keyer_non_muovono_le_linee_e_non_suonano(string kind)
    {
        var usb = new PlugPort(); var port = new SharedPort(usb); port.Open(); int played = 0;
        using (var ptt = new PttController(PttMethod.Rts, port) { LeadMs = 0, TailMs = 0 })
        {
            if (kind == "FSK") { using var f = new FskKeyer(port, PortLine.Dtr, ptt); Assert.False(await f.SendAsync("TEST")); }
            else
            {
                using ICwKeyer k = kind == "CW" ? new SerialLineCwKeyer(port, PortLine.Dtr, ptt) : new AudioCwKeyer((_, _) => played++, () => false, () => { }, ptt);
                Assert.False(await k.SendAsync("TEST"));
                Assert.False(await k.TuneAsync(TimeSpan.FromSeconds(1), default));
            }
            Assert.DoesNotContain("+", usb.LineLog); Assert.Equal(0, played);
        }
        port.Close();
    }

    [Fact]
    public async Task Via_CAT_ne_PTT_ne_CW_ma_fermare_e_sintonizzare_si()
    {
        using var rig = new FakeRig(); await rig.ConnectAsync();
        Assert.Equal(PracticeLog.NoTx, (await Assert.ThrowsAsync<InvalidOperationException>(() => rig.SetPttAsync(true))).Message);
        await Assert.ThrowsAsync<InvalidOperationException>(() => rig.SendMorseAsync("TEST"));
        using (var k = new RigCwKeyer(rig)) Assert.False(await k.SendAsync("TEST"));
        await rig.SetPttAsync(false); await rig.StopMorseAsync(); await rig.SetFreqAsync(14030);
        var all = rig.All.Split(' ');
        Assert.DoesNotContain("TX", all); Assert.DoesNotContain(all, x => x.StartsWith("CW:"));
        Assert.Contains("RX", all); Assert.Contains("STOP", all); Assert.Contains("F14030", all);
    }

    // ------------------------------------------------------------------ in rete

    [Fact]
    public async Task In_rete_non_parte_niente()
    {
        using var ear = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)); var to = "127.0.0.1:" + ((IPEndPoint)ear.Client.LocalEndPoint!).Port;
        using var n1mm = new N1mmBroadcaster(); n1mm.SetTargets(to);
        Assert.Equal(0, n1mm.Send("<contactinfo/>"));
        using var routes = new QsoRouter(new[] { new QsoRoute { Name = "Prova", Enabled = true, Format = "n1mm", Target = to } });
        routes.Logged(Q(), Me, "PROVA", new AdifOptions()); routes.Updated(Q(), Me, "PROVA"); routes.Deleted(Q(), Me, "PROVA");
        using var qlog = new QLogSender(new QLogSettings { Enabled = true, Method = "udp", UdpTarget = to });
        Assert.Equal(0, qlog.Send(new[] { Q() }, Me, new AdifOptions(), _ => null, 0).Added);
        await Task.Delay(200); Assert.Equal(0, ear.Available);

        // Club Log, QRZ e punteggio online mandano con POST; le banche dati si scaricano ancora
        using var http = Https.Client(TimeSpan.FromSeconds(5));
        Assert.Equal(PracticeLog.NotSent, (await Assert.ThrowsAsync<HttpRequestException>(() => http.PostAsync("http://127.0.0.1:9/", new StringContent("x")))).Message);
        // LoTW: tqsl non si avvia neppure
        Assert.Equal(PracticeLog.NotSent, (await Assert.ThrowsAsync<InvalidOperationException>(() => LotwUploader.UploadAsync("tqsl-che-non-c-e", "Casa", "IC8TST", new[] { Q() }))).Message);

        PracticeLog.Active = false;
        Assert.Equal(1, n1mm.Send("<contactinfo/>"));
        Assert.Contains("contactinfo", System.Text.Encoding.UTF8.GetString((await ear.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(5))).Buffer));
    }

    // ------------------------------------------------------------------ il log

    [Fact]
    public void Si_scrive_come_in_gara_e_si_rilegge()
    {
        var f = Path.Combine(_dir, PracticeLog.FileName);
        var s = new ContestSession(PracticeLog.Definition, Me, null, f);
        s.Add(Q()); s.Add(Q(min: 1)); s.Add(Q(m: Mode.SSB, min: 2)); s.Add(Q("K1ABC", min: 3));
        Assert.Equal(new[] { false, true, false, false }, s.Log.Select(q => q.IsDupe));
        Assert.Equal(3, s.Score.Points);
        Assert.Equal(4, new ContestSession(PracticeLog.Definition, Me, null, f).Log.Count);
        Assert.All(new[] { Mode.CW, Mode.SSB, Mode.RTTY, Mode.FT8 }, m => Assert.True(PracticeLog.Definition.AllowsMode(m), m.ToString()));
        Assert.False(PracticeLog.Definition.IsStationLog);
    }

    [Fact]
    public void Non_e_un_contest_dell_elenco()
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!;
        var defs = ContestDefinition.LoadFolder(Path.Combine(d, "data", "contests"));
        Assert.NotEmpty(defs); Assert.DoesNotContain(defs, x => x.Id.StartsWith(PracticeLog.Id, StringComparison.OrdinalIgnoreCase));
        Assert.True(PracticeLog.Is("PROVA")); Assert.False(PracticeLog.Is("CQWWCW")); Assert.False(PracticeLog.Is(null));
    }

    [Fact]
    public void Si_cancella_solo_il_log_di_prova()
    {
        string P(string n) { var f = Path.Combine(_dir, n); File.WriteAllText(f, "x"); return f; }
        var mine = P(PracticeLog.FileName); var qtc = P(PracticeLog.FileName + ".qtc.json");
        var others = new[] { P("CQWWCW_IC8TST_JN70CN_20261128_0000.yalog"), P("STATION_log.yalog"), P("PROVATE_log.yalog"), P("PROVA_appunti.txt") };
        Assert.All(others, f => Assert.False(PracticeLog.Delete(f)));
        Assert.True(PracticeLog.Delete(mine));
        Assert.False(File.Exists(mine)); Assert.False(File.Exists(qtc)); Assert.All(others, f => Assert.True(File.Exists(f), f));
        Assert.True(PracticeLog.Delete(mine));   // già cancellato: va bene lo stesso
    }
}
