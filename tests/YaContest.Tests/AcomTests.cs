// YA-CONTEST — GPL-3.0-or-later
// Prove degli amplificatori ACOM: trame e somme di controllo (esempi del documento ufficiale ACOM), byte esatti dei
// comandi, decodifica della telemetria 0x2F per le varie famiglie (1200S, 2020S, 500S a 4 m), catalogo degli allarmi,
// e un amplificatore simulato sull'altro capo di una MemoryPortTransport: conferme, telemetria, allarmi, cambio di
// banda dalla radio, trama con somma sbagliata scartata, ricollegamento dopo la caduta della porta, ACOM 2000A.
#pragma warning disable xUnit1031 // prove con thread e porte simulate: le attese bloccanti con tempo massimo sono volute
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Amplifier;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class AcomTests
{
    // ------------------------------------------------------------------ trame e comandi

    [Fact]
    public void Checksum_MatchesOfficialExamples()
    {
        // documento ACOM, par. 4.1 e 6.6…6.9: trame fisse con la somma stampata
        Assert.Equal(new byte[] { 0x55, 0x01, 0x04, 0xA6 }, AcomWire.Encode(0x01, ReadOnlySpan<byte>.Empty));
        Assert.Equal(new byte[] { 0x55, 0x90, 0x04, 0x17 }, AcomWire.Encode(0x90, ReadOnlySpan<byte>.Empty));
        Assert.Equal(new byte[] { 0x55, 0x91, 0x04, 0x16 }, AcomCommands.TelemetryEnable(false));
        Assert.Equal(new byte[] { 0x55, 0x92, 0x04, 0x15 }, AcomCommands.TelemetryEnable(true));
        Assert.Equal(new byte[] { 0x55, 0x93, 0x04, 0x14 }, AcomWire.Encode(0x93, ReadOnlySpan<byte>.Empty));
        Assert.True(AcomWire.IsValid(new byte[] { 0x55, 0x01, 0x04, 0xA6 }));
        Assert.False(AcomWire.IsValid(new byte[] { 0x55, 0x01, 0x04, 0xA7 }));
    }

    [Fact]
    public void Commands_ExactBytes()
    {
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x02, 0x00, 0x06, 0x00, 0x1A }, AcomCommands.Operate());
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x02, 0x00, 0x05, 0x00, 0x1B }, AcomCommands.Standby());
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x02, 0x00, 0x0A, 0x00, 0x16 }, AcomCommands.PowerOff());
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x08, 0x00, 0x00, 0x00, 0x1A }, AcomCommands.ClearSoftFaults());
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x09, 0x06, 0x8F, 0x00, 0x84 }, AcomCommands.SetBand(6));
        Assert.Equal(new byte[] { 0x55, 0x81, 0x08, 0x01, 0x00, 0x11, 0x00, 0x10 }, AcomCommands.Request(0x11));
        Assert.Equal(new byte[] { 0x55, 0x86, 0x05, 0x2F, 0xF1 }, AcomCommands.Ack(0x2F));
        // 0xB0 CAT_Set_Freq, 14025 kHz = 0x36C9, byte più significativo prima
        var cat = AcomCommands.CatFrequency(14025);
        Assert.Equal(new byte[] { 0x55, 0xB0, 0x09, 0x04, 0x00, 0x00, 0x36, 0xC9 }, cat[..8]);
        Assert.True(AcomWire.IsValid(cat));
        foreach (var f in new[] { AcomCommands.NextBand(), AcomCommands.PreviousBand(), AcomCommands.SetAntenna(2), AcomCommands.AtuFullTune(), AcomCommands.AllowTx() })
            Assert.True(AcomWire.IsValid(f));
    }

    [Fact]
    public void Decoder_RejectsBadChecksum_Resyncs_AndHandlesDribble()
    {
        var good = AcomWire.Encode(0x27, new byte[] { 1, 0, 6, 3, 1, 0xB0, 0x36, 0x0E, 0x38, 0, 0, 0, 0, 0, 0, 0, 0 });
        var bad = (byte[])good.Clone(); bad[5] ^= 0x40;
        var dec = new AcomFrameDecoder();
        Assert.Empty(dec.Push(bad));
        Assert.True(dec.Errors > 0);
        dec.Reset();
        // rumore con un falso 0x55, poi la trama buona a un byte per volta
        var stream = new List<byte> { 0x00, 0x13, 0x55, 0x02 };
        stream.AddRange(good);
        var frames = new List<AcomFrame>();
        foreach (var b in stream) frames.AddRange(dec.Push(new[] { b }));
        // il falso inizio dichiara 0x55 = 85 byte: la trama buona resta in attesa fino alla pausa sulla linea
        Assert.Empty(frames);
        frames.AddRange(dec.Flush());
        Assert.Single(frames);
        Assert.Equal(0, dec.Pending);
        Assert.Equal(0x27, frames[0].Address);
        var bi = AcomBandInfo.Decode(frames[0].Data)!;
        Assert.Equal(6, bi.Band); Assert.Equal(1, bi.Antenna); Assert.Equal(14000, bi.LowKhz); Assert.Equal(14350, bi.HighKhz);
    }

    // ------------------------------------------------------------------ telemetria

    /// <summary>Dati di un 0x2F costruiti byte per byte secondo il par. 4.7.12 (offset nei dati = byte della trama − 3).</summary>
    static byte[] Telemetry(byte state, int tempK, int inW10, int fwd, int refl, int swr100, int hv10, int id, int freqRaw,
                            int alarm = 0, int alarmPar = 0, int fan = 2, int lpf = 6, int vcc26 = 261, int flags2 = 0x0010)
    {
        var d = new byte[68];
        void P(int frameByte, int v) { d[frameByte - 3] = (byte)v; d[frameByte - 2] = (byte)(v >> 8); }
        d[0] = state;
        P(6, flags2);
        P(12, 0); P(14, 3600);          // orologio: 3600 s
        P(16, tempK);
        P(20, inW10); P(22, fwd); P(24, refl); P(26, swr100);
        P(28, 1505);                    // dissipazione PAM1 150,5 W
        P(36, 5020); P(38, vcc26); P(40, hv10);
        P(44, id);
        P(48, freqRaw);
        d[66 - 3] = (byte)alarm; P(67, alarmPar);
        d[69 - 3] = (byte)(fan << 4 | lpf);
        return d;
    }

    [Fact]
    public void Telemetry_1200S_DecodesAllFields()
    {
        var frame = AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x70, 320, 123, 1000, 22, 135, 498, 24000, 14074));
        Assert.Equal(72, frame.Length);   // 0x2F è lungo 72 byte
        Assert.Equal(0x48, frame[2]);
        var f = new AcomFrameDecoder().Push(frame).Single();
        var t = AcomTelemetry.Decode(f.Data)!;
        Assert.Equal(AcomMode.OperateTx, t.Mode);
        Assert.Equal(1000, t.ForwardW); Assert.Equal(22, t.ReflectedW);
        Assert.Equal(1.35, t.Swr, 3); Assert.Equal(12.3, t.InputW, 3);
        Assert.Equal(46.85, t.Temp1C, 2);
        Assert.Equal(49.8, t.Hv1V, 3); Assert.Equal(26.1, t.Vcc26V, 3); Assert.Equal(5.02, t.Vcc5V, 3);
        Assert.Equal(24.0, t.DrainCurrentA(AcomModel.Acom1200S), 3);
        Assert.Equal(14074, t.FrequencyKhz);
        Assert.Equal(3600u, t.ClockSeconds);
        Assert.Equal(2, t.FanSpeed); Assert.Equal(6, t.LpfChannel);
        Assert.Equal(150.5, t.Dissipation1W, 3);
        Assert.True(t.TxAccess);
        Assert.Equal(0, t.AlarmCode);
    }

    [Fact]
    public void Telemetry_2020S_CurrentInTensOfMilliamps_And500S_FourMetres()
    {
        var t = AcomTelemetry.Decode(Telemetry(0x60, 300, 0, 0, 0, 0, 500, 4500, 7050))!;
        Assert.Equal(AcomMode.OperateRx, t.Mode);
        Assert.Equal(45.0, t.DrainCurrentA(AcomModel.Acom2020S), 3);   // 4500 × 10 mA
        Assert.Equal(4.5, t.DrainCurrentA(AcomModel.Acom600S), 3);     // stessi byte su un altro modello: mA
        // 500S: 70,2 MHz viaggiano come 60200 kHz
        var t4 = AcomTelemetry.Decode(Telemetry(0x50, 300, 0, 0, 0, 0, 500, 0, 60200))!;
        Assert.Equal(70200, t4.FrequencyKhz);
        Assert.Equal(AcomMode.Standby, t4.Mode);
        Assert.Equal(12, AcomInfo.BandForFrequency(AcomModel.Acom500S, 70200)!.Number);
        Assert.Null(AcomInfo.BandForFrequency(AcomModel.Acom1200S, 70200));
        Assert.Equal(11, AcomInfo.BandForFrequency(AcomModel.Acom1400S, 50150)!.Number);
        // stati della procedura ATAC e dello spegnimento
        Assert.Equal(AcomMode.Tuning, AcomTelemetry.ModeFromState(0x85));
        Assert.Equal(AcomMode.TurningOff, AcomTelemetry.ModeFromState(0xA2));
        Assert.Null(AcomTelemetry.Decode(new byte[20]));
    }

    [Fact]
    public void SystemInfo_DecodesModelAndSerial()
    {
        var d = new byte[26];
        d[0] = 7; d[1] = 1; d[2] = 9;
        Encoding.ASCII.GetBytes("ACOM1400S123").CopyTo(d, 13);
        d[25] = 4;
        var si = AcomSystemInfo.Decode(d)!;
        Assert.Equal(AcomModel.Acom1400S, si.Model);
        Assert.Equal("1.9", si.Firmware); Assert.Equal("ACOM1400S123", si.Serial); Assert.Equal(4, si.HardFaultCount);
        d[0] = 42;
        Assert.Equal(AcomModel.Unknown, AcomSystemInfo.Decode(d)!.Model);
    }

    // ------------------------------------------------------------------ allarmi

    [Fact]
    public void Errors_TextsAndOfficialSeverities()
    {
        Assert.Equal(AcomSeverity.SoftFault, AcomErrors.Fault(0x05).Severity);     // riflessa eccessiva
        Assert.Equal(AcomSeverity.Warning, AcomErrors.Fault(0x04).Severity);       // avviso riflessa
        Assert.Equal(AcomSeverity.HardFault, AcomErrors.Fault(0x03).Severity);
        Assert.Equal(AcomSeverity.HardFault, AcomErrors.Fault(0x15).Severity);     // ventola PAM1
        Assert.Equal(AcomSeverity.Info, AcomErrors.Fault(0x8E).Severity);
        Assert.Equal(AcomSeverity.SoftFault, AcomErrors.Fault(0x39).Severity);
        Assert.Equal(AcomSeverity.HardFault, AcomErrors.Fault(0xA9).Severity);
        Assert.Equal("ROS del carico troppo alto", AcomErrors.Fault(0x0D).Text);
        Assert.Equal("BIAS_1A: tensione di polarizzazione errata", AcomErrors.Fault(0x26).Text);
        Assert.Equal("BIAS_2B: tensione di polarizzazione errata", AcomErrors.Fault(0x47).Text);
        Assert.StartsWith("BIAS_2D: tensione presente", AcomErrors.Fault(0x4D).Text);
        Assert.Equal("PAM2: temperatura troppo alta", AcomErrors.Fault(0x53).Text);
        Assert.Null(AcomErrors.Describe(0x3A));
        Assert.Contains("non documentato", AcomErrors.Fault(0x3A).Text);
        Assert.Equal(new[] { 0x05, 0x1C, 0xA9 }, AcomErrors.ActiveCodes(new ushort[] { 1 << 5, 1 << 12, 0, 0, 0, 0, 0, 0, 0, 0, 1 << 9 }));
        Assert.Equal("Pilotaggio troppo alto", AcomErrors.Acom2000AWarning(2));
        Assert.Null(AcomErrors.Acom2000AWarning(0));
    }

    // ------------------------------------------------------------------ amplificatore simulato (stato solido)

    /// <summary>Capo "amplificatore" della porta in memoria: raccoglie le trame ricevute e ne manda di proprie.</summary>
    sealed class SimAmp : IDisposable
    {
        public readonly MemoryPortTransport Far;
        readonly AcomFrameDecoder _dec = new();
        readonly Acom2000ADecoder _dec2 = new();
        public readonly ConcurrentQueue<AcomFrame> Got = new();
        public readonly ConcurrentQueue<Acom2000AMessage> Got2 = new();
        readonly Thread _t; volatile bool _stop;
        public SimAmp(MemoryPortTransport far)
        {
            Far = far;
            _t = new Thread(() =>
            {
                var buf = new byte[512];
                while (!_stop)
                {
                    int n;
                    try { n = Far.Read(buf, 0, buf.Length, 20); } catch { Thread.Sleep(20); continue; }
                    if (n <= 0) continue;
                    var chunk = buf.AsSpan(0, n);
                    foreach (var f in _dec.Push(chunk)) Got.Enqueue(f);
                    foreach (var m in _dec2.Push(chunk)) Got2.Enqueue(m);
                }
            }) { IsBackground = true };
            _t.Start();
        }
        public void Send(byte[] b) => Far.Write(b, 0, b.Length);
        public bool Saw(Func<AcomFrame, bool> p) => Got.Any(p);
        public void Dispose() { _stop = true; _t.Join(1000); }
    }

    static bool Wait(Func<bool> cond, int ms = 4000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < ms) { if (cond()) return true; Thread.Sleep(10); }
        return cond();
    }

    static (AcomAmplifier Amp, SharedPort Port, MemoryPortTransport Near, SimAmp Sim) Create(AcomSettings s)
    {
        var (a, b) = MemoryPortTransport.CreatePair("ACOM");
        b.Open();
        var port = new SharedPort(a);
        var sim = new SimAmp(b);
        var amp = new AcomAmplifier(s, () => port.Acquire()) { PokeIntervalMs = 500, ReconnectDelayMs = 300 };
        return (amp, port, a, sim);
    }

    static byte[] SysInfo(AcomModel m)
    {
        var d = new byte[26]; d[0] = (byte)m; d[1] = 2; d[2] = 1;
        Encoding.ASCII.GetBytes("SN0001").CopyTo(d, 13);
        return AcomWire.Encode(AcomAddr.SystemInfo, d);
    }

    static byte[] BandInfo(int band) => AcomWire.Encode(AcomAddr.BandInfo, new byte[] { 1, 1, (byte)band, 4, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });

    [Fact]
    public void SolidState_StartupAck_Telemetry_Commands_Band_Faults()
    {
        var (amp, port, _, sim) = Create(new AcomSettings { PortName = "MEM", SilenceTimeoutMs = 1500 });
        using var _s = sim; using var _a = amp;
        var statuses = new ConcurrentQueue<AcomStatus>();
        var faults = new ConcurrentQueue<AcomFault>();
        amp.StatusChanged += s => statuses.Enqueue(s);
        amp.Fault += f => faults.Enqueue(f);
        Assert.True(amp.StartAsync().Wait(3000));
        Assert.Equal(DeviceStatus.Connected, amp.Connection);

        // richieste d'avvio: telemetria abilitata, configurazione, banda, errori
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.TelemetryOn)));
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data[0] == 0x01 && f.Data[2] == AcomAddr.SystemInfo)));

        sim.Send(SysInfo(AcomModel.Acom1200S));
        sim.Send(BandInfo(6));
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x60, 313, 0, 0, 0, 0, 500, 1200, 14025)));
        Assert.True(Wait(() => amp.Status.Mode == AcomMode.OperateRx && amp.Status.Model == AcomModel.Acom1200S && amp.Status.Band == 6));
        // ogni messaggio confermato con 0x86 <indirizzo>
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Ack && f.Data[0] == AcomAddr.Telemetry)));
        Assert.True(sim.Saw(f => f.Address == AcomAddr.Ack && f.Data[0] == AcomAddr.SystemInfo));
        var st = amp.Status;
        Assert.True(st.Responding); Assert.Equal("20 m", st.BandName); Assert.Equal("ACOM 1200S", st.ModelName);
        Assert.InRange(st.TemperatureC!.Value, 39.8, 39.9); Assert.Equal(1.2, st.CurrentA!.Value, 3); Assert.Equal(50.0, st.HighVoltageV!.Value, 3);
        Assert.Null(st.Alarm);
        Assert.NotEmpty(statuses);

        // trama con somma sbagliata: scartata, lo stato non cambia
        var bad = AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x70, 313, 100, 999, 1, 101, 500, 1200, 14025));
        bad[30] ^= 0x01;
        sim.Send(bad);
        Assert.True(Wait(() => amp.ChecksumErrors > 0));
        Thread.Sleep(100);
        Assert.Equal(AcomMode.OperateRx, amp.Status.Mode);
        Assert.Equal(0, amp.Status.ForwardW);

        // in trasmissione
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x70, 313, 450, 1000, 25, 138, 500, 30000, 14025)));
        Assert.True(Wait(() => amp.Status.IsTransmitting && amp.Status.ForwardW == 1000));
        Assert.Equal(1.38, amp.Status.Swr!.Value, 3); Assert.Equal(45.0, amp.Status.DriveW!.Value, 3);

        // comandi: byte esatti sull'altro capo
        amp.StandbyAsync().Wait(2000);
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data.SequenceEqual(new byte[] { 0x02, 0, 0x05, 0 }))));
        amp.OperateAsync().Wait(2000);
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data.SequenceEqual(new byte[] { 0x02, 0, 0x06, 0 }))));

        // la radio va in 40 m: niente cambio di banda finché l'amplificatore trasmette
        amp.SetRigFrequencyKhz(7025);
        Thread.Sleep(200);
        Assert.False(sim.Saw(f => f.Address == AcomAddr.Command && f.Data[0] == 0x09));
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x60, 313, 0, 0, 0, 0, 500, 1200, 14025)));
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data.SequenceEqual(new byte[] { 0x09, 4, 0x8F, 0 }))));
        Assert.Throws<AggregateException>(() => amp.SetBandAsync(12).Wait(2000));   // 4 m solo sul 500S

        // allarme sul display (ROS alto, parametro 250) e messaggio 0x21 con gli errori attivi
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x50, 313, 0, 0, 0, 0, 500, 0, 14025, alarm: 0x0D, alarmPar: 250)));
        Assert.True(Wait(() => faults.Any(f => f.Code == 0x0D)));
        Assert.True(Wait(() => amp.Status.Alarm?.Code == 0x0D));
        Assert.Equal(AcomSeverity.SoftFault, amp.Status.Alarm!.Severity);
        Assert.Equal(250, amp.Status.Alarm.Parameter);
        var words = new byte[22]; words[0] = 1 << 5; words[1] = 1 << 5;   // 0x05 riflessa eccessiva, 0x0D ROS alto
        sim.Send(AcomWire.Encode(AcomAddr.ErrorCodes, words));
        Assert.True(Wait(() => amp.Status.Faults.Count == 2));
        Assert.True(Wait(() => faults.Any(f => f.Code == 0x05)));
        amp.ResetErrorsAsync().Wait(2000);
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data.SequenceEqual(new byte[] { 0x08, 0, 0, 0 }))));
        Assert.Empty(amp.Status.Faults);

        amp.PowerOffAsync().Wait(2000);
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.Command && f.Data.SequenceEqual(new byte[] { 0x02, 0, 0x0A, 0 }))));
    }

    [Fact]
    public void SolidState_PowerOnPulse_And_SilenceMeansOff()
    {
        var (amp, _, near, sim) = Create(new AcomSettings { PortName = "MEM", PowerOnLines = AcomPowerLines.Dtr, PowerOnPulseMs = 150, SilenceTimeoutMs = 600 });
        using var _s = sim; using var _a = amp;
        Assert.True(amp.StartAsync().Wait(3000));
        // nessuna risposta: dopo il tempo di silenzio risulta spento, e le richieste d'avvio vengono ripetute
        Assert.True(Wait(() => amp.Status.Mode == AcomMode.Off));
        Assert.False(amp.Status.Responding);
        Assert.True(Wait(() => sim.Got.Count(f => f.Address == AcomAddr.TelemetryOn) >= 2, 3000));

        amp.PowerOnAsync().Wait(3000);
        var log = near.LineLog.Where(l => l.Line == "DTR").ToList();
        Assert.Equal(2, log.Count);
        Assert.True(log[0].Level); Assert.False(log[1].Level);
        Assert.InRange(log[1].Ms - log[0].Ms, 120, 1000);
        Assert.DoesNotContain(near.LineLog, l => l.Line == "RTS" && l.Level);

        // l'amplificatore si accende e parla
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x20, 300, 0, 0, 0, 0, 0, 0, 0)));
        Assert.True(Wait(() => amp.Status.Responding && amp.Status.Mode == AcomMode.Init));
    }

    [Fact]
    public void SolidState_ReconnectsAfterPortDrop()
    {
        var (amp, _, near, sim) = Create(new AcomSettings { PortName = "MEM" });
        using var _s = sim; using var _a = amp;
        var conn = new ConcurrentQueue<DeviceStatus>();
        amp.ConnectionChanged += (s, _) => conn.Enqueue(s);
        Assert.True(amp.StartAsync().Wait(3000));
        Assert.True(Wait(() => sim.Saw(f => f.Address == AcomAddr.TelemetryOn)));
        while (sim.Got.TryDequeue(out _)) { }

        near.Close();   // cavo USB staccato: la lettura fallisce
        Assert.True(Wait(() => conn.Contains(DeviceStatus.Error)));
        // si ricollega da solo e rifà le richieste d'avvio
        Assert.True(Wait(() => amp.Connection == DeviceStatus.Connected && sim.Saw(f => f.Address == AcomAddr.TelemetryOn), 6000));
        sim.Send(AcomWire.Encode(AcomAddr.Telemetry, Telemetry(0x50, 300, 0, 0, 0, 0, 500, 0, 3550)));
        Assert.True(Wait(() => amp.Status.Mode == AcomMode.Standby && amp.Status.Band == 2));
    }

    // ------------------------------------------------------------------ ACOM 2000A

    [Fact]
    public void Acom2000A_EncodingAndFrames()
    {
        // esempio del documento: 31923 = 0x7CB3 → "7<;3"
        Assert.Equal("7<;3", Acom2000AProtocol.EncodeHex(31923, 4));
        Assert.Equal(0xA3, Acom2000AProtocol.Byte(":3", 0));
        Assert.Equal(new byte[] { 0x41, 0x71, (byte)'W', (byte)'7', 0 }, Acom2000AProtocol.QuerySegment());
        Assert.Equal(new byte[] { 0x41, 0x71, (byte)'O', 0 }, Acom2000AProtocol.Operate());
        Assert.Equal(new byte[] { 0x41, 0x71, (byte)'S', 0 }, Acom2000AProtocol.Standby());
        Assert.Equal(new byte[] { 0x41, 0x71, (byte)'0', 0 }, Acom2000AProtocol.PowerOff());
        Assert.Equal(new byte[] { 0xFF, 0x71, (byte)'L', 0 }, Acom2000AProtocol.Identify());
        Assert.Equal(new byte[] { 0x41, 0x71, (byte)'M', (byte)'i', (byte)'t', 0 }, Acom2000AProtocol.Measure('i', 't'));

        // risposta d'esempio del documento: qAW1:3110 = segmento 0xA3, antenna 1, USR, banda 0
        var dec = new Acom2000ADecoder();
        var msgs = dec.Push(new byte[] { 0x71, 0x41 }.Concat(Encoding.ASCII.GetBytes("W1:3110")).Append((byte)0)
            .Append((byte)0x85).Concat(new byte[] { 0x71, 0x41, (byte)'O', 0x0D }).ToArray());
        Assert.Equal(3, msgs.Count);
        Assert.Equal(("W1:3110", (byte)0x71, (byte)0x41), (msgs[0].Body, msgs[0].To, msgs[0].From));
        Assert.True(msgs[1].IsSingleByte); Assert.Equal(0x85, msgs[1].SingleByte);
        Assert.Equal("O", msgs[2].Body);

        // misure: i = xx²/16, t = xx²/100, p = xx×10 mA, x = (xx−136)×2 °C, z a due byte
        var m = Acom2000AProtocol.ParseMeasurements("i50t14");
        Assert.Equal(new[] { ('i', 400.0), ('t', 4.0) }, m);
        Assert.Equal(1000.0, Acom2000AProtocol.MeasureValue('p', 100));
        Assert.Equal(48.0, Acom2000AProtocol.MeasureValue('x', 160));
        Assert.Equal(2880.0, Acom2000AProtocol.MeasureValue('l', 180));
        Assert.Equal(14050.0, Acom2000AProtocol.ParseMeasurements("h" + Acom2000AProtocol.EncodeHex(7025, 4)).Single().Value);
        Assert.Equal(1.5, Acom2000AProtocol.MeasureValue('z', 40, 20)!.Value, 3);
    }

    static byte[] From2000A(string body) => new byte[] { 0x71, 0x41 }.Concat(Encoding.ASCII.GetBytes(body)).Append((byte)0).ToArray();

    [Fact]
    public void Acom2000A_Session_Measures_Faults_PowerOn()
    {
        var (amp, _, near, sim) = Create(new AcomSettings { PortName = "MEM", Family = AcomFamily.Acom2000A, Acom2000AMeasure = "it", PowerOnPulseMs = 100 });
        using var _s = sim; using var _a = amp;
        var faults = new ConcurrentQueue<AcomFault>();
        amp.Fault += f => faults.Enqueue(f);
        Assert.Equal(1200, amp.Settings.EffectiveBaud);
        Assert.True(amp.StartAsync().Wait(3000));
        Assert.True(Wait(() => sim.Got2.Any(x => x.Body == "Mit") && sim.Got2.Any(x => x.Body == "W7") && sim.Got2.Any(x => x.Body == "L" && x.To == 0xFF)));

        sim.Send(From2000A("L"));
        sim.Send(From2000A("W1:3115"));
        sim.Send(From2000A("O"));
        Assert.True(Wait(() => amp.Status.Mode == AcomMode.OperateRx && amp.Status.Band == 5));
        Assert.Equal("20 m", amp.Status.BandName);
        Assert.Equal("ACOM 2000A", amp.Status.ModelName);

        sim.Send(From2000A("i50t14"));
        Assert.True(Wait(() => amp.Status.ForwardW == 400));
        Assert.True(amp.Status.IsTransmitting);
        Assert.Equal(4.0, amp.Status.ReflectedW);
        Assert.Equal(1.22, amp.Status.Swr!.Value, 2);

        sim.Send(From2000A("E0305"));
        Assert.True(Wait(() => faults.Any(f => f.Code == 3 && f.Parameter == 5)));
        Assert.Equal(3, amp.Status.Alarm!.Code);
        sim.Send(From2000A("V2"));
        Assert.True(Wait(() => faults.Any(f => f.Text == "Pilotaggio troppo alto")));

        amp.StandbyAsync().Wait(2000);
        Assert.True(Wait(() => sim.Got2.Any(x => x.Body == "S" && x.To == 0x41 && x.From == 0x71)));
        Assert.Throws<AggregateException>(() => amp.SetBandAsync(3).Wait(2000));   // non previsto sul 2000A

        amp.PowerOnAsync().Wait(3000);
        Assert.Contains(near.LineLog, l => l.Line == "DTR" && l.Level);
        Assert.Contains(near.LineLog, l => l.Line == "RTS" && l.Level);
        Assert.False(near.Dtr); Assert.False(near.Rts);
    }

    [Fact]
    public void Acom2000A_Warmup_HighVoltage_Cooling()
    {
        var (amp, _, _, sim) = Create(new AcomSettings { PortName = "MEM", Family = AcomFamily.Acom2000A, Acom2000AMeasure = "it", WarmupSeconds = 2 });
        using var _s = sim; using var _a = amp;
        Assert.True(amp.StartAsync().Wait(3000));
        Assert.True(Wait(() => sim.Got2.Any(x => x.Body == "Mit")));

        // «1» POWER ON: riscaldamento con conto alla rovescia, OPER bloccato
        sim.Send(From2000A("1"));
        Assert.True(Wait(() => amp.Status.WarmingUp && amp.Status.WarmupRemainingS is > 0 and <= 2));
        Assert.True(amp.Status.OperateLocked);
        Assert.False(amp.Status.HighVoltageOn);
        var ex = Assert.Throws<AggregateException>(() => amp.OperateAsync().Wait(2000));
        Assert.Contains("riscaldamento", ex.InnerException!.Message);
        Assert.DoesNotContain(sim.Got2, x => x.Body == "O");

        // tempo scaduto ma senza conferma: resta bloccato
        Assert.True(Wait(() => amp.Status.WarmupRemainingS == 0, 5000));
        Assert.True(amp.Status.OperateLocked);
        Assert.Throws<AggregateException>(() => amp.OperateAsync().Wait(2000));

        // «2» HV ON: fine del riscaldamento, OPER consentito
        sim.Send(From2000A("2"));
        Assert.True(Wait(() => amp.Status.HighVoltageOn == true && !amp.Status.WarmingUp && !amp.Status.OperateLocked));
        Assert.Equal(AcomMode.Standby, amp.Status.Mode);
        Assert.True(amp.OperateAsync().Wait(2000));
        Assert.True(Wait(() => sim.Got2.Any(x => x.Body == "O" && x.To == 0x41)));

        // spegnimento: «2» HV OFF, «3» raffreddamento, «4» spento
        Assert.True(amp.PowerOffAsync().Wait(2000));
        sim.Send(From2000A("2"));
        sim.Send(From2000A("3"));
        Assert.True(Wait(() => amp.Status.Cooling && amp.Status.Mode == AcomMode.TurningOff && amp.Status.HighVoltageOn == false));
        Assert.True(amp.Status.OperateLocked);
        sim.Send(From2000A("4"));
        Assert.True(Wait(() => !amp.Status.Cooling && amp.Status.Mode == AcomMode.Off));
    }

    [Fact]
    public void Acom2000A_HighVoltageFromMeasure_UnlocksOperate()
    {
        // collegamento a un amplificatore già acceso: niente «1»/«2», l'alta tensione arriva dalla misura «l»
        var (amp, _, _, sim) = Create(new AcomSettings { PortName = "MEM", Family = AcomFamily.Acom2000A, Acom2000AMeasure = "pl" });
        using var _s = sim; using var _a = amp;
        Assert.True(amp.StartAsync().Wait(3000));
        sim.Send(From2000A("S"));
        Assert.True(Wait(() => amp.Status.Mode == AcomMode.Standby));
        Assert.True(Wait(() => amp.Status.OperateLocked));   // alta tensione non ancora nota
        sim.Send(From2000A("p00l" + Acom2000AProtocol.EncodeHex(180, 2)));   // 2880 V
        Assert.True(Wait(() => amp.Status.HighVoltageOn == true && !amp.Status.OperateLocked));
        Assert.Equal(2880.0, amp.Status.HighVoltageV);
    }

    [Fact]
    public void Acom_NoAnswer_RaisedOnce_ThenClearedByReply()
    {
        var (amp, _, near, sim) = Create(new AcomSettings { PortName = "MEM", Family = AcomFamily.Acom2000A, NoAnswerMs = 600, SilenceTimeoutMs = 500, PowerOnPulseMs = 100 });
        using var _s = sim; using var _a = amp;
        int raised = 0;
        amp.NoAnswer += () => Interlocked.Increment(ref raised);
        Assert.True(amp.StartAsync().Wait(3000));
        Assert.True(Wait(() => amp.Status.NoAnswer && raised == 1));
        Thread.Sleep(800);
        Assert.Equal(1, raised);   // una volta sola per ogni silenzio

        // accensione dal programma: impulso DTR/RTS e riscaldamento stimato da subito
        Assert.True(amp.PowerOnAsync().Wait(3000));
        Assert.Contains(near.LineLog, l => l.Line == "DTR" && l.Level);
        Assert.True(Wait(() => amp.Status.WarmingUp));

        sim.Send(From2000A("1"));
        Assert.True(Wait(() => !amp.Status.NoAnswer && amp.Status.Responding));
    }
}
