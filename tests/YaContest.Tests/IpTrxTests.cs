// YA-CONTEST — GPL-3.0-or-later
// Prove del client IP-TRX-CTRL: decisione sul flusso a banda larga con misure simulate (isteresi, niente sfarfallio),
// misura della linea con un orologio finto, e un giro completo contro un server finto nello stesso processo che usa il
// lato server di SecureChannel riusato da IP-TRX-CTRL (abbinamento, sessione cifrata, telemetria, CAT, PTT, CW, audio
// Opus in tutte e due le direzioni, spettro chiesto/sospeso secondo la linea con perdite simulate).
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using YaContest.Core.Model;
using YaContest.Radio.Icom;
using YaContest.Radio.IpTrx;
using Xunit;

namespace YaContest.Tests;

public class IpTrxWidebandPolicyTests
{
    static readonly LinkSample Good = new(60, 5, 0, 1.0, true);
    static readonly LinkSample Bad = new(80, 70, 6, 0.8, true);
    static readonly LinkSample Middle = new(300, 30, 2, 0.9, true);   // né buona né cattiva

    [Fact]
    public void StartsTrusting_AndOneBadWindowIsNotEnough()
    {
        var p = new WidebandPolicy();
        Assert.True(p.Enabled);
        Assert.False(p.Evaluate(Bad));
        Assert.True(p.Enabled);
        Assert.False(p.Evaluate(Good));   // la serie cattiva si interrompe
        Assert.False(p.Evaluate(Bad));
        Assert.True(p.Enabled);
    }

    [Fact]
    public void TwoBadWindows_Suspend_ThenFiveGood_Resume_ThenTenGood()
    {
        var p = new WidebandPolicy();
        p.Evaluate(Bad);
        Assert.True(p.Evaluate(Bad));
        Assert.False(p.Enabled);
        Assert.Equal("Remoto: solo comandi e audio", p.StatusText);
        for (int i = 0; i < 4; i++) { Assert.False(p.Evaluate(Good)); Assert.False(p.Enabled); }
        Assert.True(p.Evaluate(Good));
        Assert.True(p.Enabled);
        Assert.Equal("Remoto: banda larga", p.StatusText);
        Assert.Equal(10, p.NeedGoodWindows);   // la prossima volta serve il doppio
        p.Evaluate(Bad); p.Evaluate(Bad);
        Assert.False(p.Enabled);
        for (int i = 0; i < 9; i++) p.Evaluate(Good);
        Assert.False(p.Enabled);
        p.Evaluate(Good);
        Assert.True(p.Enabled);
    }

    [Fact]
    public void Hysteresis_AlternatingOrMiddleLink_DoesNotFlap()
    {
        var p = new WidebandPolicy();
        int changes = 0;
        // linea che balla: una finestra cattiva e una buona, per 5 minuti
        for (int i = 0; i < 150; i++) if (p.Evaluate(i % 2 == 0 ? Bad : Good)) changes++;
        Assert.Equal(0, changes);
        Assert.True(p.Enabled);
        // due cattive di fila: sospesa; poi linea a metà (2 % di perdita): resta sospesa, mai riattivata
        p.Evaluate(Bad); p.Evaluate(Bad);
        for (int i = 0; i < 100; i++) if (p.Evaluate(Middle)) changes++;
        Assert.False(p.Enabled);
        Assert.Equal(0, changes);
        // ritorno buono con qualche finestra a metà: il conteggio riparte da zero
        for (int i = 0; i < 4; i++) p.Evaluate(Good);
        p.Evaluate(Middle);
        for (int i = 0; i < 4; i++) p.Evaluate(Good);
        Assert.False(p.Enabled);
        p.Evaluate(Good);
        Assert.True(p.Enabled);
    }

    [Fact]
    public void Thresholds_EachMetricCanSuspend()
    {
        Assert.True(WidebandPolicy.IsBad(Good with { LossPercent = 3.5 }));
        Assert.True(WidebandPolicy.IsBad(Good with { JitterMs = 45 }));
        Assert.True(WidebandPolicy.IsBad(Good with { RttMs = 450 }));
        Assert.True(WidebandPolicy.IsBad(Good with { AudioRatio = 0.7 }));   // portata: arriva il 70 % dell'audio
        Assert.False(WidebandPolicy.IsBad(Good with { AudioRatio = double.NaN, HaveAudio = false }));   // in trasmissione
        Assert.False(WidebandPolicy.IsGood(Good with { HaveAudio = false }));   // senza audio non si giudica buona
        Assert.False(WidebandPolicy.IsGood(Good with { RttMs = double.NaN }));
        Assert.True(WidebandPolicy.IsGood(Good));
    }

    [Fact]
    public void AlwaysAndNever_IgnoreTheLink()
    {
        var p = new WidebandPolicy { Mode = WidebandMode.Never };
        Assert.False(p.Enabled);
        for (int i = 0; i < 20; i++) p.Evaluate(Good);
        Assert.False(p.Enabled);
        p.Mode = WidebandMode.Always;
        for (int i = 0; i < 20; i++) p.Evaluate(Bad);
        Assert.True(p.Enabled);
        p.Mode = WidebandMode.Auto;
        Assert.False(p.Enabled);   // in Automatico vale il giudizio sulla linea (cattiva)
    }
}

public class IpTrxLinkMeterTests
{
    [Fact]
    public void RegularStream_NoJitterNoLoss_FullRatio()
    {
        double now = 0;
        var m = new LinkMeter(40, () => now);
        for (uint s = 1; s <= 50; s++) { m.OnAudio(s, 100); now += 40; }
        m.OnRtt(50);
        var w = m.TakeWindow(true);
        Assert.InRange(w.JitterMs, 0, 0.5);
        Assert.Equal(0, w.LossPercent);
        Assert.InRange(w.AudioRatio, 0.97, 1.03);
        Assert.True(w.HaveAudio);
        Assert.Equal(50, w.RttMs, 3);
        Assert.True(WidebandPolicy.IsGood(w));
    }

    [Fact]
    public void LostAndBurstyFrames_AreMeasured()
    {
        double now = 0;
        var m = new LinkMeter(40, () => now);
        var rnd = new Random(7);
        uint seq = 0;
        int sent = 0, lost = 0;
        for (int i = 0; i < 500; i++)
        {
            seq++;
            if (rnd.NextDouble() < 0.06) { lost++; now += 40; continue; }   // 6 % perso
            m.OnAudio(seq, 100);
            sent++;
            // raffiche: a volte tre blocchi insieme dopo una pausa (TCP che trattiene)
            now += i % 10 < 6 ? 40 : (i % 10 == 6 ? 200 : 0);
        }
        m.OnRtt(120);
        var w = m.TakeWindow(true);
        Assert.InRange(w.LossPercent, 4, 8);
        Assert.True(w.JitterMs > 20, $"jitter {w.JitterMs}");
        Assert.True(WidebandPolicy.IsBad(w));
    }

    [Fact]
    public void WhileTransmitting_NoAudioIsNotBad()
    {
        double now = 0;
        var m = new LinkMeter(40, () => now);
        m.OnRtt(80);
        now += 2000;
        var w = m.TakeWindow(false);
        Assert.False(w.HaveAudio);
        Assert.True(double.IsNaN(w.AudioRatio));
        Assert.False(WidebandPolicy.IsBad(w));
    }
}

public class IcomScopeParserTests
{
    static byte B(int v) => (byte)((v / 10) << 4 | v % 10);
    static byte[] Freq(long hz) { var b = new byte[5]; for (int i = 0; i < 5; i++) { b[i] = B((int)(hz % 100)); hz /= 100; } return b; }

    [Fact]
    public void LanScopeLine_CenterMode_IsSplitFromCivAndDecoded()
    {
        // FE FE E0 98 27 00 00 01 01 [modo centro] [centro 14,100 MHz] [metà ampiezza 25 kHz] [non fuori campo] [livelli…] FD
        var frame = new List<byte> { 0xFE, 0xFE, 0xE0, 0x98, 0x27, 0x00, 0x00, 0x01, 0x01, 0x00 };
        frame.AddRange(Freq(14_100_000)); frame.AddRange(Freq(25_000)); frame.Add(0x00);
        for (int i = 0; i < 475; i++) frame.Add((byte)(i % 201));
        frame.Add(0xFD);
        var reply = new byte[] { 0xFE, 0xFE, 0xE0, 0x98, 0xFB, 0xFD };
        var stream = reply.Concat(frame).Concat(reply).ToArray();
        var scope = new List<byte[]>();
        var rest = IcomScopeParser.Split(stream, scope);
        Assert.Equal(reply.Concat(reply).ToArray(), rest);   // Hamlib vede solo le risposte
        Assert.Single(scope);
        var p = new IcomScopeParser { RadioAddr = 0x98, AmpMax = 200 };
        var line = p.Feed(scope[0]);
        Assert.NotNull(line);
        Assert.Equal(14_075_000, line!.StartHz);
        Assert.Equal(14_125_000, line.EndHz);
        Assert.Equal(475, line.Bins.Length);
        Assert.Equal(255, line.Bins[200]);
        Assert.Equal(0, line.Bins[0]);
        Assert.Equal(IcomRadioProfiles.IC7610, IcomRadioProfiles.Detect("IC-7610", 0x98));
        Assert.Equal(IcomRadioProfiles.IC7300MK2, IcomRadioProfiles.Detect("", 0x94));
        Assert.Equal(IcomRadioProfiles.IC7300MK2, IcomRadioProfiles.ByRadioName("IC-7300MK2"));
    }

    [Fact]
    public void ChooseRate_NeverPicks24k()
    {
        // maschera con 24 kHz e 48 kHz: chiesto 24000 → non 24000
        ushort mask = 0x0001 | 0x0800 | 0x0200;
        Assert.NotEqual(24000, IcomAudioStreamRate(mask, 24000));
        Assert.Equal(16000, IcomAudioStreamRate(mask, 16000));
        Assert.Equal(48000, IcomAudioStreamRate(0x0001 | 0x0800, 22000));
    }

    static int IcomAudioStreamRate(ushort mask, int wanted)
    {
        var t = typeof(IcomLanTransport).Assembly.GetType("YaContest.Radio.Icom.IcomAudioStream")!;
        return (int)t.GetMethod("ChooseRate")!.Invoke(null, new object[] { mask, wanted })!;
    }
}

/// <summary>Server IP-TRX-CTRL finto: lato server di SecureChannel (riusato da IP-TRX-CTRL) e i messaggi che servono.</summary>
sealed class FakeIpTrxServer : IDisposable
{
    readonly TcpListener _ctl = new(IPAddress.Loopback, 0), _aud = new(IPAddress.Loopback, 0);
    readonly CancellationTokenSource _cts = new();
    public byte[]? PairingSecret;
    public byte[]? ClientKey;
    public IMsgChannel? Control, Audio;
    public readonly ConcurrentQueue<(byte Type, byte[] Data)> Received = new();
    public volatile bool SpectrumOn;
    public int SpectrumOnMessages;
    public int PttRenewals;
    public volatile bool Ptt;
    public long FreqHz = 14_025_000;
    public string Mode = "CW";
    public double DropAudio;   // probabilità di saltare un blocco audio (perdita simulata)
    public int TxAudioFrames;
    readonly OpusTx _opus = new();
    readonly OpusRx _rx = new();

    public FakeIpTrxServer()
    {
        _ctl.Start(); _aud.Start();
        _ = Task.Run(() => Accept(_ctl, ChannelKind.Control));
        _ = Task.Run(() => Accept(_aud, ChannelKind.Audio));
        _ = Task.Run(Streams);
    }

    public int ControlPort => ((IPEndPoint)_ctl.LocalEndpoint).Port;
    public int AudioPort => ((IPEndPoint)_aud.LocalEndpoint).Port;

    async Task Accept(TcpListener l, ChannelKind kind)
    {
        while (!_cts.IsCancellationRequested)
        {
            TcpClient tcp;
            try { tcp = await l.AcceptTcpClientAsync(_cts.Token); } catch { return; }
            _ = Task.Run(async () =>
            {
                try
                {
                    var res = await SecureChannel.AcceptAsync(tcp, kind,
                        ClientKey == null ? null : new Func<byte[], byte[]?>(pid => IpTrxCrypto.Equal(pid, IpTrxCrypto.PairId(ClientKey)) ? ClientKey : null),
                        PairingSecret == null ? null : new[] { PairingSecret }, _cts.Token);
                    if (res.NewMaster != null) { ClientKey = res.NewMaster; PairingSecret = null; return; }
                    if (res.Channel == null) return;
                    if (kind == ChannelKind.Control)
                    {
                        Control = res.Channel;
                        await res.Channel.SendAsync(new MsgWriter(Msg.Hello).Str("IQ8XX").Str("prova").Str("P3 0.5.4").Build());
                    }
                    else Audio = res.Channel;
                    await Loop(res.Channel);
                }
                catch { }
            });
        }
    }

    async Task Loop(IMsgChannel ch)
    {
        while (!_cts.IsCancellationRequested)
        {
            var d = await ch.ReceiveAsync(_cts.Token);
            if (d == null) return;
            var r = new MsgReader(d);
            Received.Enqueue((r.Type, d));
            switch (r.Type)
            {
                case Msg.Ping: await ch.SendAsync(new MsgWriter(Msg.Pong).I64(r.I64()).Build()); break;
                case Msg.SpectrumOn: SpectrumOn = r.Bool(); Interlocked.Increment(ref SpectrumOnMessages); break;
                case Msg.SetFreqMode: { long hz = r.I64(); string m = r.Str(); if (hz > 0) FreqHz = hz; if (m.Length > 0) Mode = m; break; }
                case Msg.Ptt: { bool on = r.U8() == 1; if (on && Ptt) Interlocked.Increment(ref PttRenewals); Ptt = on; break; }
                case Msg.AudioOpus: { uint s = r.U32(); foreach (var (_, pcm) in _rx.Decode(s, r.Rest())) if (pcm.Length > 0) Interlocked.Increment(ref TxAudioFrames); break; }
            }
        }
    }

    /// <summary>Telemetria ogni 200 ms, audio a 25 blocchi/s (nota da 700 Hz), spettro a 10 righe/s se chiesto.</summary>
    async Task Streams()
    {
        uint seq = 0;
        var rnd = new Random(3);
        int tick = 0;
        var pcm = new byte[640];
        for (int i = 0; i < 320; i++) { short v = (short)(8000 * Math.Sin(2 * Math.PI * 700 * i / 8000.0)); pcm[2 * i] = (byte)v; pcm[2 * i + 1] = (byte)(v >> 8); }
        while (!_cts.IsCancellationRequested)
        {
            try { await Task.Delay(40, _cts.Token); } catch { return; }
            tick++;
            var c = Control; var a = Audio;
            try
            {
                if (a != null && !Ptt)
                {
                    seq++;
                    if (rnd.NextDouble() >= DropAudio)
                        await a.SendAsync(new MsgWriter(Msg.AudioOpus).U32(seq).Bytes(_opus.Encode(pcm, pcm.Length)).Build());
                }
                if (c != null && tick % 5 == 0)
                {
                    var t = new RigTelemetry { FreqHz = FreqHz, Mode = Mode, CatOk = true, Transmitting = Ptt, RigName = "Hamlib Dummy", PttInfo = "PTT CAT · CW via CAT", PanAvailable = true };
                    await c.SendAsync(t.Encode());
                }
                if (c != null && SpectrumOn && tick % 3 == 0)
                    await c.SendAsync(new SpectrumLine { StartHz = FreqHz - 24000, EndHz = FreqHz + 24000, Bins = Enumerable.Range(0, 256).Select(i => (byte)i).ToArray() }.Encode());
            }
            catch { }
        }
    }

    public void Dispose() { _cts.Cancel(); _ctl.Stop(); _aud.Stop(); Control?.Dispose(); Audio?.Dispose(); }
}

public class IpTrxClientTests
{
    static bool Wait(Func<bool> cond, int ms = 8000)
    {
        var end = DateTime.UtcNow.AddMilliseconds(ms);
        while (DateTime.UtcNow < end) { if (cond()) return true; Thread.Sleep(20); }
        return cond();
    }

    [Fact]
    public async Task PairWithFixedCode_ThenWrongCodeFails()
    {
        using var srv = new FakeIpTrxServer();
        const string code = "4829 1305 7712";   // codice finto, solo per la prova
        srv.PairingSecret = IpTrxCrypto.PairingSecretFromFixedCode("482913057712");
        var key = await IpTrxClient.PairAsync("127.0.0.1", srv.ControlPort, code, CancellationToken.None);
        Assert.Equal(32, key.Length);
        Assert.True(Wait(() => srv.ClientKey != null, 3000));
        Assert.Equal(srv.ClientKey, key);
        srv.PairingSecret = IpTrxCrypto.PairingSecretFromFixedCode("482913057712");
        await Assert.ThrowsAsync<InvalidOperationException>(() => IpTrxClient.PairAsync("127.0.0.1", srv.ControlPort, "111122223333", CancellationToken.None));
    }

    [Fact]
    public async Task PairWithTemporaryNumber_FromPreviousWindow()
    {
        using var srv = new FakeIpTrxServer();
        // il numero è nato nella finestra di 10 minuti precedente: il client prova anche quella
        srv.PairingSecret = IpTrxCrypto.PairingSecretFromNumber("4829130571", IpTrxCrypto.PairingWindow(DateTime.UtcNow) - 1);
        var key = await IpTrxClient.PairAsync("127.0.0.1", srv.ControlPort, "482 913 0571", CancellationToken.None);
        Assert.True(Wait(() => srv.ClientKey != null, 3000));
        Assert.Equal(srv.ClientKey, key);
    }

    [Fact]
    public void Session_CatPttCwAudio_AndWidebandFollowsTheLink()
    {
        using var srv = new FakeIpTrxServer();
        var key = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        srv.ClientKey = key;
        using var client = new IpTrxClient(new IpTrxClientSettings
        {
            Host = "127.0.0.1", ControlPort = srv.ControlPort, AudioPort = srv.AudioPort, MasterKey = key, Callsign = "IK0TEST", AppVersion = "0.5.0",
            // prima parte: banda larga sempre, così il PC carico dalle altre prove (jitter) non la sospende
            Wideband = WidebandMode.Always,
        });
        var rig = new IpTrxRig(client);
        int rx = 0, lines = 0;
        client.AudioReceived += a => { if (a.Length == 320) Interlocked.Increment(ref rx); };
        client.SpectrumReceived += _ => Interlocked.Increment(ref lines);
        client.SpectrumWanted = true;   // panadapter aperto
        rig.ConnectAsync().Wait();

        // collegamento, saluto e telemetria → stato della radio di YA-CONTEST
        Assert.True(Wait(() => client.State == IpTrxState.Connected && client.AudioConnected && rig.FreqKHz > 0), "collegamento: " + client.Status);
        Assert.Equal(14025.0, rig.FreqKHz, 3);
        Assert.Equal(Mode.CW, rig.Mode);
        Assert.Equal("IQ8XX", client.PeerCallsign);
        Assert.Contains(srv.Received, m => m.Type == Msg.Hello);

        // CAT
        rig.SetFreqAsync(7012.5).Wait();
        Assert.True(Wait(() => srv.FreqHz == 7_012_500));
        rig.SetModeAsync(Mode.SSB).Wait();
        Assert.True(Wait(() => srv.Mode == "LSB"));   // sotto 10 MHz
        Assert.True(Wait(() => rig.Mode == Mode.SSB && Math.Abs(rig.FreqKHz - 7012.5) < 0.001));

        // audio in cuffia (Opus decodificato a 8 kHz) e spettro (banda larga: linea buona in locale)
        Assert.True(Wait(() => rx > 20), $"audio in cuffia: {rx} blocchi");
        Assert.True(Wait(() => lines > 3 && srv.SpectrumOn), $"spettro: {lines} righe, chiesto {srv.SpectrumOn}");

        // PTT: rinnovato ogni 250 ms; niente QSY in trasmissione; microfono/messaggio verso il server
        var audio = new IpTrxAudio(client);
        rig.SetPttAsync(true).Wait();
        Assert.True(Wait(() => srv.Ptt), "PTT non arrivato");
        Assert.ThrowsAny<Exception>(() => rig.SetFreqAsync(7020).GetAwaiter().GetResult());
        var tone = Enumerable.Range(0, 48000 / 2).Select(i => (float)(0.3 * Math.Sin(2 * Math.PI * 1000 * i / 48000.0))).ToArray();
        audio.Send(tone, tone.Length, 48000);   // mezzo secondo a 48 kHz → 12-13 blocchi da 40 ms
        Assert.True(Wait(() => srv.TxAudioFrames >= 12, 4000), $"blocchi TX {srv.TxAudioFrames}");
        Assert.True(Wait(() => srv.PttRenewals >= 2, 3000), $"rinnovi PTT {srv.PttRenewals}");
        rig.SetPttAsync(false).Wait();
        Assert.True(Wait(() => !srv.Ptt));
        audio.Dispose();

        // CW come testo con la velocità di YA-CONTEST
        var cw = new IpTrxCwKeyer(rig);
        cw.SetSpeed(32);
        _ = cw.SendAsync("cq test ik0test");
        Assert.True(Wait(() => srv.Received.Any(m => m.Type == Msg.SendMorse)));
        var morse = srv.Received.First(m => m.Type == Msg.SendMorse).Data;
        var mr = new MsgReader(morse);
        Assert.Equal("CQ TEST IK0TEST", mr.Str());
        Assert.Equal(32, mr.I32());
        cw.Abort();
        Assert.True(Wait(() => srv.Received.Any(m => m.Type == Msg.StopMorse)));

        // linea che peggiora (Automatico): il 15 % dell'audio si perde → banda larga sospesa (SpectrumOn 0), restano comandi e audio
        client.SetWidebandMode(WidebandMode.Auto);
        srv.DropAudio = 0.15;
        Assert.True(Wait(() => !client.Policy.Enabled && !srv.SpectrumOn, 12000), "banda larga non sospesa: " + client.LastSample);
        int linesAtSuspend = lines;
        Thread.Sleep(600);
        Assert.True(lines - linesAtSuspend <= 2);   // al massimo le righe già in viaggio
        int rxBefore = rx;
        Assert.True(Wait(() => rx > rxBefore + 10), "l'audio in cuffia si è fermato");   // l'audio in cuffia continua
        // linea di nuovo buona: dopo 5 finestre (10 s) lo spettro torna (il ritorno con isteresi è provato anche con misure
        // simulate in IpTrxWidebandPolicyTests; qui, con il PC carico, il jitter può tenerla sospesa: allora vale «Sempre»)
        srv.DropAudio = 0;
        if (!Wait(() => client.Policy.Enabled && srv.SpectrumOn, 30000))
        {
            Assert.True(client.LastSample.JitterMs >= WidebandPolicy.GoodJitter || client.LastSample.RttMs >= WidebandPolicy.GoodRtt, "banda larga non riattivata con linea buona: " + client.LastSample);
            client.SetWidebandMode(WidebandMode.Always);
            Assert.True(Wait(() => srv.SpectrumOn), "Sempre: lo spettro non torna");
        }

        // Mai: niente spettro anche con linea buona
        client.SetWidebandMode(WidebandMode.Never);
        Assert.True(Wait(() => !srv.SpectrumOn));
        rig.Dispose();
    }

    [Fact]
    public void WrongKey_IsReportedAsNotPaired()
    {
        using var srv = new FakeIpTrxServer();
        srv.ClientKey = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
        using var client = new IpTrxClient(new IpTrxClientSettings
        {
            Host = "127.0.0.1", ControlPort = srv.ControlPort, AudioPort = srv.AudioPort, MasterKey = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32),
        });
        client.Start();
        Assert.True(Wait(() => client.State == IpTrxState.Error && client.Status.Contains("abbinamento"), 10000), client.Status);
    }
}
