// YA-CONTEST — GPL-3.0-or-later
// Prove del controllo dell'amplificatore Italab (derivato da PC Controller 1K di IC8TEM): l'amplificatore è simulato
// su un tubo in memoria e risponde esattamente secondo il protocollo dello sketch Silent Remote Control ITB.
using System.Text;
using System.Text.RegularExpressions;
using Xunit;
using YaContest.Radio.Amplifier;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class ItalabTests
{
    static readonly ItalabTiming Fast = new()
    {
        StartupDelayMs = 40, QueryGapMs = 15, ResetPulseMs = 30, BandTickMs = 10, BandSettleMs = 30,
        BandRetryMs = 80, AutoToggleGuardMs = 150, AfterAutoToggleMs = 40, BandMaxTries = 3,
        FirstReconnectMs = 50, ReconnectMs = 80,
    };

    /// <summary>Amplificatore simulato: legge i comandi dal lato B del tubo e risponde con righe del protocollo.</summary>
    sealed class AmpSim : IDisposable
    {
        public readonly MemoryPortTransport A, B;
        readonly StringBuilder _rx = new();
        readonly Thread _t;
        volatile bool _run = true;
        int _scanned;
        /// <summary>Conferma i comandi B&lt;n&gt; rispondendo B&lt;n&gt;, come il firmware in MANUALE.</summary>
        public volatile bool ConfirmBand;

        public AmpSim()
        {
            (A, B) = MemoryPortTransport.CreatePair("ITALAB");
            B.Open();
            _t = new Thread(Loop) { IsBackground = true };
            _t.Start();
        }

        void Loop()
        {
            var buf = new byte[256];
            while (_run)
            {
                int n;
                try { n = B.Read(buf, 0, buf.Length, 20); } catch { return; }
                if (n <= 0) continue;
                List<string> confirm = new();
                lock (_rx)
                {
                    _rx.Append(Encoding.Latin1.GetString(buf, 0, n));
                    var all = _rx.ToString();
                    foreach (Match m in Regex.Matches(all[_scanned..], @"B([0-6])\n")) confirm.Add("B" + m.Groups[1].Value);
                    int last = all.LastIndexOf('\n');
                    if (last + 1 > _scanned) _scanned = last + 1;
                }
                if (ConfirmBand) foreach (var c in confirm) Reply(c);
            }
        }

        public string Sent { get { lock (_rx) return _rx.ToString(); } }
        public void Clear() { lock (_rx) { _rx.Clear(); _scanned = 0; } }
        public void Reply(params string[] lines)
        {
            var b = Encoding.Latin1.GetBytes(string.Concat(lines.Select(l => l + "\n")));
            B.Write(b, 0, b.Length);
        }

        public bool WaitSent(string s, int timeoutMs = 3000) => Wait(() => Sent.Contains(s), timeoutMs);
        public void Dispose() { _run = false; B.Close(); }
    }

    static bool Wait(Func<bool> cond, int timeoutMs = 3000)
    {
        var end = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < end) { if (cond()) return true; Thread.Sleep(5); }
        return cond();
    }

    sealed class Rig : IDisposable
    {
        public readonly List<AmpSim> Sims = new();
        public readonly ItalabAmplifier Amp;
        public readonly List<string> Messages = new();
        public readonly List<(bool, string)> Connections = new();
        public AmpSim Sim => Sims[^1];

        public Rig(ItalabSettings? settings = null)
        {
            Amp = new ItalabAmplifier(settings ?? new ItalabSettings { Port = "COM7" }, Fast, _ =>
            {
                var s = new AmpSim();
                lock (Sims) Sims.Add(s);
                return s.A;
            });
            Amp.Message += m => { lock (Messages) Messages.Add(m); };
            Amp.ConnectionChanged += (c, m) => { lock (Connections) Connections.Add((c, m)); };
        }

        /// <summary>Apre e risponde alle richieste iniziali come il firmware (nominativo, banda, auto).</summary>
        public void OpenReady(bool auto = false, int band = 0)
        {
            Amp.Open();
            Assert.True(Sim.WaitSent("nominativobandaauto"));
            Sim.Reply("NIC8TEM", "B" + band, auto ? "A1" : "A0", "T11");
            Assert.True(Wait(() => Amp.Status.Auto == auto && Amp.Status.Band == band && Amp.Status.Operate == true));
            Sim.Clear();
        }

        public void Dispose() { Amp.Dispose(); foreach (var s in Sims) s.Dispose(); }
    }

    // ================= decodifica pura =================

    [Fact]
    public void Italab_Parse_AllMessages()
    {
        Assert.Equal(new ItalabMessage.Indicator(ItalabIndicator.SwrAlarm, true), ItalabProtocol.Parse("P41\r"));
        Assert.Equal(new ItalabMessage.Indicator(ItalabIndicator.OnAir, false), ItalabProtocol.Parse("P30"));
        Assert.Equal(new ItalabMessage.Indicator(ItalabIndicator.Reset, true), ItalabProtocol.Parse("P21"));
        Assert.Equal(new ItalabMessage.Indicator(ItalabIndicator.CurrAlarm, true), ItalabProtocol.Parse("P61"));
        Assert.Equal(new ItalabMessage.Indicator(ItalabIndicator.TempAlarm, true), ItalabProtocol.Parse("P71"));
        Assert.Null(ItalabProtocol.Parse("P81"));
        Assert.Equal(new ItalabMessage.Power(true, 255), ItalabProtocol.Parse("S1255"));
        Assert.Equal(new ItalabMessage.Power(false, 128), ItalabProtocol.Parse("S2 128"));
        Assert.Equal(new ItalabMessage.Power(true, 255), ItalabProtocol.Parse("S1300"));   // limitato a 255
        Assert.Equal(new ItalabMessage.AutoMode(true), ItalabProtocol.Parse("A1"));
        Assert.Equal(new ItalabMessage.Band(3), ItalabProtocol.Parse("B3"));
        Assert.Equal(new ItalabMessage.Band(-1), ItalabProtocol.Parse("B9"));
        Assert.Equal(new ItalabMessage.Callsign("IC8TEM"), ItalabProtocol.Parse("NIC8TEM"));
        Assert.Equal(new ItalabMessage.Operate(true), ItalabProtocol.Parse("T11"));
        Assert.Equal(new ItalabMessage.Operate(false), ItalabProtocol.Parse("T10"));
        Assert.Null(ItalabProtocol.Parse("T21"));
        Assert.Equal(41.5, ((ItalabMessage.Temperature)ItalabProtocol.Parse("U41,5")!).Celsius);
        Assert.True(double.IsNaN(((ItalabMessage.Temperature)ItalabProtocol.Parse("U--")!).Celsius));
        Assert.Null(ItalabProtocol.Parse("X"));
        Assert.Null(ItalabProtocol.Parse(""));
    }

    [Fact]
    public void Italab_BandCodes_ForEveryHfBand()
    {
        var expect = new (double kHz, int pos)[]
        {
            (1830, 0), (3550, 1), (3790, 1), (5360, 2), (7050, 2), (10120, 3), (14050, 3), (18100, 4), (21050, 4),
            (24900, 5), (28500, 5), (50150, 6), (144300, -1), (12000, -1), (0, -1),
        };
        foreach (var (k, p) in expect) Assert.True(ItalabBands.PositionForKHz(k) == p, $"{k} kHz -> {p}");
        Assert.Equal(3, ItalabBands.PositionForBand("20"));
        Assert.Equal(3, ItalabBands.PositionForBand("20m"));
        Assert.Equal(0, ItalabBands.PositionForBand("160M"));
        Assert.Equal(-1, ItalabBands.PositionForBand("2m"));
        Assert.Equal("B5", ItalabProtocol.Band(5));
        // tabella personalizzata: 30 m sul filtro dei 40, 60 m non commutati
        var map = ItalabBands.DefaultMap(); map[4] = 2; map[2] = -1;
        Assert.Equal(2, ItalabBands.PositionForKHz(10120, map));
        Assert.Equal(-1, ItalabBands.PositionForKHz(5360, map));
    }

    // ================= collegamento =================

    [Fact]
    public void Italab_Open_RaisesDtrRts_AndQueriesStateWithoutNewline()
    {
        using var r = new Rig();
        r.Amp.Open();
        Assert.True(r.Sim.B.DtrIn && r.Sim.B.RtsIn, "DTR/RTS alti come jssc");
        Assert.True(r.Sim.WaitSent("auto"));
        Assert.Equal("nominativobandaauto", r.Sim.Sent);
        Assert.True(r.Amp.IsConnected);
        Assert.Contains(r.Connections, c => c.Item1);
    }

    [Fact]
    public void Italab_Status_Normal()
    {
        using var r = new Rig();
        r.OpenReady(band: 3);
        ItalabStatus? last = null;
        r.Amp.StatusChanged += s => last = s;
        r.Sim.Reply("U38.5", "S1200", "S220");
        Assert.True(Wait(() => r.Amp.Status.RawReflected == 20 && !double.IsNaN(r.Amp.Status.TemperatureC)));
        var st = r.Amp.Status;
        Assert.Equal("IC8TEM", st.Callsign);
        Assert.Equal("30/20", st.BandName);
        Assert.False(st.Auto);
        Assert.True(st.Operate);
        Assert.Equal(38.5, st.TemperatureC);
        Assert.Equal(1200 * Math.Pow(200 / 255.0, 2), st.ForwardW, 6);
        Assert.Equal(103 * Math.Pow(20 / 255.0, 2), st.ReflectedW, 6);
        double g = Math.Sqrt(st.ReflectedW / st.ForwardW);
        Assert.Equal((1 + g) / (1 - g), st.Swr, 6);
        Assert.False(st.SwrHigh);
        Assert.False(st.HasFault);
        Assert.NotNull(last);
        Assert.StartsWith("OPER  30/20 m", st.Compact());
    }

    [Fact]
    public void Italab_Status_Fault_RaisesEventOnChangeOnly()
    {
        using var r = new Rig();
        r.OpenReady();
        var faults = new List<(ItalabIndicator, bool)>();
        r.Amp.Fault += (w, on, _) => { lock (faults) faults.Add((w, on)); };
        r.Sim.Reply("P41", "P41", "P61", "P31");
        Assert.True(Wait(() => r.Amp.Status.OnAir));
        var st = r.Amp.Status;
        Assert.True(st.SwrAlarm && st.CurrAlarm && st.HasFault);
        r.Sim.Reply("P40", "P60", "P30");
        Assert.True(Wait(() => !r.Amp.Status.HasFault && !r.Amp.Status.OnAir));
        lock (faults)
            Assert.Equal(new[] { (ItalabIndicator.SwrAlarm, true), (ItalabIndicator.CurrAlarm, true), (ItalabIndicator.SwrAlarm, false), (ItalabIndicator.CurrAlarm, false) }, faults);
    }

    [Fact]
    public void Italab_Status_HighSwr()
    {
        using var r = new Rig(new ItalabSettings { Port = "COM7", Calibration = ItalabCalibration.Original });
        r.OpenReady();
        r.Sim.Reply("S1255", "S2255");   // 1200 W diretta, 300 W riflessa -> g = 0,5 -> ROS 3
        Assert.True(Wait(() => r.Amp.Status.RawReflected == 255));
        var st = r.Amp.Status;
        Assert.Equal(3.0, st.Swr, 6);
        Assert.True(st.SwrHigh);
        Assert.Equal("3,00", ItalabStatus.SwrText(st.Swr));
        // sotto i 5 W il ROS non si calcola
        r.Sim.Reply("S110", "S20");
        Assert.True(Wait(() => r.Amp.Status.RawForward == 10 && r.Amp.Status.RawReflected == 0));
        Assert.True(double.IsNaN(r.Amp.Status.Swr));
        Assert.True(double.IsPositiveInfinity(ItalabStatus.ComputeSwr(100, 99)));
    }

    [Fact]
    public void Italab_Status_TemperatureAndTempAlarm()
    {
        using var r = new Rig();
        r.OpenReady();
        r.Sim.Reply("U 52,3", "P71");
        Assert.True(Wait(() => r.Amp.Status.TempAlarm));
        Assert.Equal(52.3, r.Amp.Status.TemperatureC, 6);
        r.Sim.Reply("U--");
        Assert.True(Wait(() => double.IsNaN(r.Amp.Status.TemperatureC)));
        Assert.Equal("--", r.Amp.Status.TemperatureText);
    }

    // ================= comandi =================

    [Fact]
    public async Task Italab_Commands_ExactBytes()
    {
        using var r = new Rig();
        r.OpenReady();
        Assert.True(r.Amp.Operate(true));
        Assert.True(r.Sim.WaitSent("OP_ON\n"));
        Assert.True(r.Amp.Standby());
        Assert.True(r.Sim.WaitSent("OP_OFF\n"));
        Assert.False(r.Amp.Status.Operate);
        Assert.True(await r.Amp.ResetAsync());
        Assert.True(r.Sim.WaitSent("reset_off\n"));
        Assert.True(r.Amp.SetBand("40"));                // in MANUALE parte subito
        Assert.True(r.Sim.WaitSent("B2\n"));
        Assert.True(r.Amp.ToggleAuto());
        Assert.True(r.Sim.WaitSent("A0\n"));
        Assert.True(r.Amp.Status.Auto);
        Assert.Equal("OP_ON\nOP_OFF\nreset\nreset_off\nB2\nA0\n", r.Sim.Sent);
        Assert.False(r.Amp.SetAuto(true));               // già in AUTO: niente
    }

    [Fact]
    public void Italab_Commands_DroppedWhenDisconnected()
    {
        using var amp = new ItalabAmplifier(new ItalabSettings { Port = "COM7" }, Fast, _ => new AmpSim().A);
        Assert.False(amp.Operate(true));
        Assert.False(amp.SetBand(3));
        Assert.False(amp.Status.Connected);
        Assert.Equal("AMP scollegato", amp.Status.Compact());
    }

    // ================= banda dalla radio =================

    [Fact]
    public void Italab_Follow_SendsOnlyOnBandChange()
    {
        using var r = new Rig();
        r.OpenReady(band: 0);
        r.Sim.ConfirmBand = true;
        r.Amp.FollowFrequency(14025);
        Assert.True(r.Sim.WaitSent("B3\n"));
        Assert.True(Wait(() => r.Amp.Status.Band == 3 && r.Amp.Status.PendingBand == -1));
        // stessa banda, poi 30 m (stesso filtro 30/20): nessun comando
        r.Amp.FollowFrequency(14100);
        r.Amp.FollowFrequency(14250.5);
        r.Amp.FollowFrequency(10120);
        r.Amp.FollowFrequency(12000);   // fuori banda: nessun cambio
        Thread.Sleep(300);
        Assert.Equal("B3\n", r.Sim.Sent);
        r.Amp.FollowFrequency(7010);
        Assert.True(r.Sim.WaitSent("B2\n"));
        Thread.Sleep(200);
        Assert.Equal("B3\nB2\n", r.Sim.Sent);
    }

    [Fact]
    public void Italab_Follow_CorrectCodeForEachHfBand()
    {
        using var r = new Rig();
        r.OpenReady(band: 6);
        r.Sim.ConfirmBand = true;
        var steps = new (double kHz, string cmd)[]
        {
            (1840, "B0\n"), (3700, "B1\n"), (7100, "B2\n"), (10130, "B3\n"), (18120, "B4\n"),
            (24940, "B5\n"), (50313, "B6\n"), (5357, "B2\n"), (14080, "B3\n"), (21300, "B4\n"), (28074, "B5\n"),
        };
        var expected = new StringBuilder();
        foreach (var (k, cmd) in steps)
        {
            r.Amp.FollowFrequency(k);
            expected.Append(cmd);
            Assert.True(Wait(() => r.Sim.Sent == expected.ToString() && r.Amp.Status.PendingBand == -1), $"{k} kHz: inviato {r.Sim.Sent.Replace("\n", "|")}");
        }
    }

    [Fact]
    public void Italab_Follow_NeverWhileTransmitting()
    {
        using var r = new Rig();
        r.OpenReady(band: 3);
        r.Sim.ConfirmBand = true;
        r.Sim.Reply("P31");                      // amplificatore ON AIR
        Assert.True(Wait(() => r.Amp.Status.OnAir));
        r.Amp.FollowFrequency(21025);
        Thread.Sleep(250);
        Assert.Equal("", r.Sim.Sent);
        Assert.Equal(4, r.Amp.Status.PendingBand);
        r.Sim.Reply("P30");
        Assert.True(r.Sim.WaitSent("B4\n"));

        // TX della radio (PTT/CAT)
        Assert.True(Wait(() => r.Amp.Status.Band == 4));
        r.Sim.Clear();
        r.Amp.SetTransmitting(true);
        r.Amp.FollowFrequency(7050);
        Thread.Sleep(250);
        Assert.Equal("", r.Sim.Sent);
        r.Amp.SetTransmitting(false);
        Assert.True(r.Sim.WaitSent("B2\n"));
    }

    [Fact]
    public void Italab_Follow_InAuto_SwitchesToManualFirst()
    {
        using var r = new Rig();
        r.OpenReady(auto: true, band: 0);
        r.Sim.ConfirmBand = true;
        r.Amp.FollowFrequency(14074);
        Assert.True(r.Sim.WaitSent("A0\nB3\n"));
        Assert.False(r.Amp.Status.Auto);
    }

    [Fact]
    public void Italab_Follow_GivesUpWithoutConfirmation()
    {
        using var r = new Rig();
        r.OpenReady(band: 0);
        r.Amp.FollowFrequency(21074);
        Assert.True(Wait(() => { lock (r.Messages) return r.Messages.Any(m => m.Contains("non conferma la banda 17/15")); }));
        Assert.Equal("B4\nB4\nB4\n", r.Sim.Sent);
        Assert.Equal(-1, r.Amp.Status.PendingBand);
    }

    [Fact]
    public void Italab_GiveUp_IsTold_AndBandNowTriesAgain()
    {
        using var r = new Rig();
        r.OpenReady(band: 0);
        string told = ""; r.Amp.BandGivenUp += m => told = m;
        r.Amp.FollowFrequency(21074);
        Assert.True(Wait(() => told.Contains("17/15"))); Assert.False(r.Amp.OnBand(21074));
        r.Sim.Clear(); r.Sim.ConfirmBand = true;
        r.Amp.BandNow(21074);                          // sta per trasmettere: si riprova
        Assert.True(Wait(() => r.Amp.OnBand(21074))); Assert.Equal("B4\n", r.Sim.Sent);
        Assert.True(r.Amp.OnBand(18100)); Assert.False(r.Amp.OnBand(14074));   // 17 e 15 m: stesso filtro
    }

    [Fact]
    public void Italab_BandNow_DoesNotWaitForTheVfo_NorTransmits()
    {
        using var r = new Rig();
        r.OpenReady(band: 3);
        r.Sim.ConfirmBand = true;
        r.Amp.SetTransmitting(true); r.Amp.BandNow(7025); Thread.Sleep(150); Assert.Equal("", r.Sim.Sent); Assert.False(r.Amp.OnBand(7025));
        r.Amp.SetTransmitting(false); Assert.True(r.Sim.WaitSent("B2\n")); Assert.True(Wait(() => r.Amp.OnBand(7025)));
        r.Amp.BandNow(7025); Thread.Sleep(100); Assert.Equal("B2\n", r.Sim.Sent);
    }

    [Fact]
    public void Italab_Standby_IsConfirmedOnlyByTheAmplifier()
    {
        using var r = new Rig();
        r.OpenReady();
        r.Amp.Standby(); Assert.False(r.Amp.Status.Operate); Assert.False(r.Amp.Status.OperateConfirmed);
        r.Sim.Reply("T10"); Assert.True(Wait(() => r.Amp.Status.OperateConfirmed));
    }

    [Fact]
    public void Italab_Follow_Disabled()
    {
        using var r = new Rig(new ItalabSettings { Port = "COM7", FollowBand = false });
        r.OpenReady(band: 0);
        r.Amp.FollowFrequency(14074);
        Thread.Sleep(200);
        Assert.Equal("", r.Sim.Sent);
    }

    // ================= errori della porta =================

    [Fact]
    public void Italab_Reconnects_AfterPortDrops()
    {
        using var r = new Rig();
        r.OpenReady(band: 3);
        var first = r.Sim;
        first.A.Close();                         // cavo USB staccato: la lettura fallisce
        Assert.True(Wait(() => r.Sims.Count == 2 && r.Amp.IsConnected, 5000), "riapertura");
        Assert.True(r.Sims[1].WaitSent("nominativobandaauto"));
        Assert.True(r.Sims[1].B.DtrIn && r.Sims[1].B.RtsIn);
        lock (r.Connections)
        {
            Assert.Contains(r.Connections, c => !c.Item1 && c.Item2.Contains("reset dopo errore di lettura"));
            Assert.True(r.Connections[^1].Item1);
        }
        lock (r.Messages) Assert.Contains(r.Messages, m => m.Contains("dopo il reset"));
        Assert.Equal(-1, r.Amp.Status.Band);     // stato non più noto finché l'amplificatore non risponde
        r.Sims[1].Reply("B3", "A0");
        Assert.True(Wait(() => r.Amp.Status.Band == 3));
        Assert.True(r.Amp.Operate(true));
        Assert.True(r.Sims[1].WaitSent("OP_ON\n"));
    }

    [Fact]
    public void Italab_Reconnect_RetriesUntilPortReturns()
    {
        int calls = 0;
        var sims = new List<AmpSim>();
        using var amp = new ItalabAmplifier(new ItalabSettings { Port = "COM7" }, Fast, _ =>
        {
            int n = Interlocked.Increment(ref calls);
            if (n is 2 or 3) throw new IOException("COM7 non esiste");
            var s = new AmpSim(); lock (sims) sims.Add(s); return s.A;
        });
        amp.Open();
        sims[0].A.Close();
        Assert.True(Wait(() => calls >= 4 && amp.IsConnected, 5000));
        foreach (var s in sims) s.Dispose();
    }

    [Fact]
    public void Italab_Reconnect_GivesUpAfterMaxAttempts()
    {
        int calls = 0;
        var msgs = new List<string>();
        AmpSim? sim = null;
        using var amp = new ItalabAmplifier(new ItalabSettings { Port = "COM7", MaxReconnectAttempts = 2 }, Fast, _ =>
        {
            if (Interlocked.Increment(ref calls) > 1) throw new IOException("COM7 non esiste");
            sim = new AmpSim(); return sim.A;
        });
        amp.Message += m => { lock (msgs) msgs.Add(m); };
        amp.Open();
        sim!.A.Close();
        Assert.True(Wait(() => { lock (msgs) return msgs.Any(m => m.Contains("reset non riuscito")); }, 5000));
        Thread.Sleep(200);
        Assert.Equal(3, calls);
        Assert.False(amp.IsConnected);
        sim.Dispose();
    }

    // ================= taratura e registro =================

    [Fact]
    public void Italab_Calibrator()
    {
        var res = ItalabCalibrator.Compute(1.0, Math.Pow(51 / 255.0, 2), 10, ItalabCalibration.Default, 1.5, 1000);
        Assert.True(res.Ok, res.Message);
        Assert.Equal(1000, res.Calibration.ForwardFullScaleW, 6);
        Assert.Equal(40 / 0.04, res.Calibration.ReflectedFullScaleW, 6);   // g = 0,2 -> 40 W riflessi
        Assert.False(ItalabCalibrator.Compute(0, 0, 10, ItalabCalibration.Default, 1.5, null).Ok);
        Assert.False(ItalabCalibrator.Compute(1, 0.04, 10, ItalabCalibration.Default, 0.5, null).Ok);
    }

    [Fact]
    public void Italab_UsageLog_WritesEvents()
    {
        var dir = Path.Combine(Path.GetTempPath(), "yacontest-italab-" + Guid.NewGuid().ToString("N"));
        try
        {
            using (var r = new Rig())
            {
                r.Amp.UsageLog = new ItalabUsageLog(dir);
                r.OpenReady(band: 3);
                r.Sim.Reply("P41");
                Assert.True(Wait(() => r.Amp.Status.SwrAlarm));
            }
            var events = string.Join("\n", Directory.GetFiles(dir, "eventi_*.csv").Select(File.ReadAllText));
            Assert.Contains(";COLLEGATO;COM7", events);
            Assert.Contains(";ALLARME SWR;banda 30/20 m", events);
            Assert.Contains(";PROGRAMMA;chiusura", events);
            Assert.True(File.Exists(Path.Combine(dir, "sessioni.csv")));
            Assert.True(File.Exists(Path.Combine(dir, "totali.txt")));
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }
}
