// YA-CONTEST — GPL-3.0-or-later
// Prove dell'audio in rete: VoIP Kenwood KNS (RTP su UDP, PCM 16 bit LE 16 kHz, come open890 e wfview) e flusso audio
// Icom 50003 (pacchetti 0x18 + LPCM 16 bit LE, come wfview), contro le radio finte di KenwoodLanTests.cs e
// IcomLanTests.cs. Il lato radio dei pacchetti è scritto qui da capo. Toni noti (1 kHz), controllati con Goertzel
// (frequenza) e valore efficace / picco (ampiezza); perdite, doppioni, ritardi; modo solo CAT invariato.
#pragma warning disable xUnit1031
using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Radio.Icom;
using YaContest.Radio.Kenwood;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

[Collection("RadioInRete")]
public class LanAudioTests
{
    // ------------------------------------------------------------------ attrezzi

    static short[] TonePcm(double hz, int rate, int n, double amp) =>
        Enumerable.Range(0, n).Select(i => (short)Math.Round(amp * 32767 * Math.Sin(2 * Math.PI * hz * i / rate))).ToArray();

    static float[] ToneF(double hz, int rate, int n, double amp) =>
        Enumerable.Range(0, n).Select(i => (float)(amp * Math.Sin(2 * Math.PI * hz * i / rate))).ToArray();

    /// <summary>Potenza relativa di Goertzel a una frequenza.</summary>
    static double Goertzel(IReadOnlyList<float> x, int start, int n, double hz, int rate)
    {
        double w = 2 * Math.PI * hz / rate, c = 2 * Math.Cos(w), s1 = 0, s2 = 0;
        for (int i = start; i < start + n; i++) { var s0 = x[i] + c * s1 - s2; s2 = s1; s1 = s0; }
        return (s1 * s1 + s2 * s2 - c * s1 * s2) / ((double)n * n);
    }

    /// <summary>La frequenza più forte tra 300 e 3000 Hz (passo 50 Hz).</summary>
    static double PeakHz(IReadOnlyList<float> x, int start, int n, int rate)
    {
        double best = 0, bestHz = 0;
        for (double hz = 300; hz <= 3000; hz += 50)
        {
            var p = Goertzel(x, start, n, hz, rate);
            if (p > best) { best = p; bestHz = hz; }
        }
        return bestHz;
    }

    static double Rms(IReadOnlyList<float> x, int start, int n)
    {
        double s = 0;
        for (int i = start; i < start + n; i++) s += x[i] * x[i];
        return Math.Sqrt(s / n);
    }

    static bool WaitFor(Func<bool> cond, int timeoutMs = 3000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < timeoutMs) { if (cond()) return true; Thread.Sleep(5); }
        return cond();
    }

    /// <summary>Raccoglie i campioni dell'evento Received.</summary>
    sealed class Sink
    {
        public readonly List<float> Samples = new();
        public readonly List<int> Rates = new();
        public int Calls;
        public void On(float[] s, int n, int rate)
        {
            lock (Samples) { for (int i = 0; i < n; i++) Samples.Add(s[i]); Rates.Add(rate); Calls++; }
        }
        public int Count { get { lock (Samples) return Samples.Count; } }
        public float[] Snapshot() { lock (Samples) return Samples.ToArray(); }
    }

    // ------------------------------------------------------------------ attrezzi comuni

    [Fact]
    public void LanAudio_Sequencer_FillsGaps_DropsLateAndDuplicates_HandlesWrap()
    {
        var q = new LanAudioSequencer(maxFillPackets: 3);
        Assert.Equal(0, q.Accept(65534));
        Assert.Equal(0, q.Accept(65535));
        Assert.Equal(0, q.Accept(0));        // giro
        Assert.Equal(2, q.Accept(3));        // 1 e 2 persi → 2 pacchetti di silenzio
        Assert.Equal(-1, q.Accept(2));       // tardivo
        Assert.Equal(-1, q.Accept(3));       // doppio
        Assert.Equal(0, q.Accept(10));       // buco di 6 > 3: si riparte senza silenzio
        Assert.Equal(0, q.Accept(11));
        Assert.Equal(8, q.Lost);
        Assert.Equal(2, q.Late);
        Assert.Equal(6, q.Packets);
    }

    [Fact]
    public void LanAudio_Resampler_KeepsFrequency_AcrossBlocks()
    {
        var r = new LinearResampler(48000, 16000);
        var outp = new List<float>();
        var tone = ToneF(1000, 48000, 4800, 0.5);
        for (int o = 0; o < tone.Length; o += 333)   // blocchi di misura qualsiasi
        {
            var blk = tone.Skip(o).Take(333).ToArray();
            r.Process(blk, blk.Length, outp);
        }
        Assert.InRange(outp.Count, 1598, 1602);
        Assert.Equal(1000, PeakHz(outp, 0, 1600, 16000));
        Assert.InRange(Rms(outp, 0, 1600), 0.34, 0.36);
        // nessuno scatto ai bordi dei blocchi: la differenza tra campioni vicini resta quella di un seno a 1 kHz
        double maxStep = 0;
        for (int i = 1; i < outp.Count; i++) maxStep = Math.Max(maxStep, Math.Abs(outp[i] - outp[i - 1]));
        Assert.True(maxStep < 0.5 * 2 * Math.PI * 1000 / 16000 + 0.01, $"salto {maxStep}");

        var up = LanAudioDsp.Resample(ToneF(1000, 12000, 1200, 0.5), 1200, 12000, 16000);
        Assert.InRange(up.Length, 1598, 1602);
        Assert.Equal(1000, PeakHz(up, 0, 1590, 16000));
    }

    // ------------------------------------------------------------------ Kenwood

    static KenwoodLanSettings KSettings(FakeKenwoodLanRadio r, string user = "kenwood", string pass = "admin", bool admin = true) => new()
    {
        Host = "127.0.0.1", Port = r.Port, User = user, Password = pass, IsAdmin = admin,
        ReconnectInitialDelayMs = 50, ReconnectMaxDelayMs = 400, LoginTimeoutMs = 2000, ConnectTimeoutMs = 2000,
    };

    static KenwoodLanAudioSettings KAudio(int radioPort, KenwoodTxEncoding enc = KenwoodTxEncoding.Pcm16LittleEndian) => new()
    {
        LocalPort = 0, RadioPort = radioPort, RadioHost = "127.0.0.1", TxEncoding = enc,
    };

    /// <summary>Pacchetto RTP come lo manda il TS-890S (open890 rtp.ex / wfview rtpaudio.cpp): v2, tipo 96, dati PCM 16 bit LE.</summary>
    static byte[] Rtp(ushort seq, ReadOnlySpan<short> pcm)
    {
        var b = new byte[12 + pcm.Length * 2];
        b[0] = 0x80; b[1] = 96;
        BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(2), seq);
        BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(4), (uint)(seq * pcm.Length));
        BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(8), 0x12345678);
        for (int i = 0; i < pcm.Length; i++) BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(12 + 2 * i), pcm[i]);
        return b;
    }

    [Fact]
    public void KenwoodLanAudio_Rx_EnablesVoip_AndDecodesRtpTone()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(KSettings(radio));
        var lan = new List<string>();
        t.LanMessage += m => { lock (lan) lan.Add(m); };
        t.Open();
        using var tx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var audio = new KenwoodLanAudio(t, KAudio(((IPEndPoint)tx.Client.LocalEndPoint!).Port));
        var sink = new Sink();
        audio.Received += sink.On;
        audio.Start();
        Assert.True(WaitFor(() => radio.VoipMode == 1), "manca ##VP1;");
        Assert.True(WaitFor(() => audio.VoipMode == 1), "la risposta ##VP1; deve arrivare come messaggio LAN");
        lock (radio.Received) Assert.Contains("##VP1;", radio.Received);
        Assert.Equal(16000, audio.SampleRate);
        Assert.True(audio.CanTransmit);

        var pcm = TonePcm(1000, 16000, 25 * 320, 0.5);
        var dest = new IPEndPoint(IPAddress.Loopback, audio.LocalPort);
        for (int k = 0; k < 25; k++) { var p = Rtp((ushort)(1000 + k), pcm.AsSpan(k * 320, 320)); tx.Send(p, p.Length, dest); }

        Assert.True(WaitFor(() => sink.Count >= pcm.Length), $"ricevuti {sink.Count} campioni su {pcm.Length}");
        var got = sink.Snapshot();
        Assert.Equal(pcm.Length, got.Length);
        lock (sink.Samples) Assert.All(sink.Rates, r => Assert.Equal(16000, r));
        for (int i = 0; i < pcm.Length; i++) Assert.Equal(pcm[i] / 32768f, got[i], 5);
        Assert.Equal(1000, PeakHz(got, 0, 8000, 16000));
        Assert.InRange(Rms(got, 0, 8000), 0.345, 0.36);
        Assert.InRange(got.Max(), 0.49, 0.51);
        Assert.Equal(25, audio.PacketsReceived);
        Assert.Equal(0, audio.PacketsLost);

        audio.Stop();
        Assert.True(WaitFor(() => radio.VoipMode == 0), "Stop deve mandare ##VP0;");
        // le risposte ##VP non finiscono nel flusso CAT
        var buf = new byte[256];
        Assert.Equal(0, t.Read(buf, 0, buf.Length, 100));
    }

    [Fact]
    public void KenwoodLanAudio_Rx_LossBecomesSilence_LateAndDuplicatesDropped_BadPacketsIgnored()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(KSettings(radio));
        t.Open();
        using var audio = new KenwoodLanAudio(t, KAudio(9));
        var sink = new Sink();
        audio.Received += sink.On;
        audio.Start();
        using var tx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var dest = new IPEndPoint(IPAddress.Loopback, audio.LocalPort);
        var pcm = TonePcm(1000, 16000, 20 * 320, 0.5);
        void SendPkt(int k) { var p = Rtp((ushort)(65530 + k), pcm.AsSpan(k * 320, 320)); tx.Send(p, p.Length, dest); Thread.Sleep(1); }
        for (int k = 0; k < 20; k++)
        {
            if (k is 5 or 6) continue;          // persi (e con il giro di 65535 in mezzo)
            SendPkt(k);
            if (k == 10) SendPkt(10);           // doppio
            if (k == 12) SendPkt(3);            // tardivo
        }
        var junk = new byte[] { 0x80, 0x08, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2 };   // tipo 8 (non audio)
        tx.Send(junk, junk.Length, dest);
        tx.Send(new byte[5], 5, dest);

        Assert.True(WaitFor(() => audio.PacketsBad >= 2 && sink.Count >= pcm.Length), $"campioni {sink.Count}");
        var got = sink.Snapshot();
        Assert.Equal(pcm.Length, got.Length);   // il buco è diventato silenzio della stessa durata
        for (int i = 0; i < pcm.Length; i++)
        {
            float expect = i >= 5 * 320 && i < 7 * 320 ? 0f : pcm[i] / 32768f;
            Assert.Equal(expect, got[i], 5);
        }
        Assert.Equal(2, audio.PacketsLost);
        Assert.Equal(2, audio.PacketsLate);
        Assert.Equal(18, audio.PacketsReceived);
    }

    [Theory]
    [InlineData(KenwoodTxEncoding.Pcm16LittleEndian)]
    [InlineData(KenwoodTxEncoding.OffsetBinaryBigEndian)]
    public void KenwoodLanAudio_Tx_ResamplesAndSendsPacedRtpFrames(KenwoodTxEncoding enc)
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(KSettings(radio));
        t.Open();
        using var rx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var audio = new KenwoodLanAudio(t, KAudio(((IPEndPoint)rx.Client.LocalEndPoint!).Port, enc));
        audio.Start();

        var tone = ToneF(1000, 48000, 9600, 0.5);   // 200 ms a 48 kHz → 3200 campioni a 16 kHz = 10 trame
        audio.Send(tone, tone.Length, 48000);
        var pkts = new List<byte[]>();
        var times = new List<long>();
        var sw = Stopwatch.StartNew();
        rx.Client.ReceiveTimeout = 2000;
        var from = new IPEndPoint(IPAddress.Any, 0);
        while (pkts.Count < 10)
        {
            pkts.Add(rx.Receive(ref from));
            times.Add(sw.ElapsedMilliseconds);
        }
        Thread.Sleep(100);
        Assert.Equal(0, rx.Available);   // niente oltre le 10 trame
        Assert.Equal(audio.LocalPort, from.Port);   // stesso socket della ricezione (come wfview)

        var samples = new List<float>();
        for (int k = 0; k < pkts.Count; k++)
        {
            var p = pkts[k];
            Assert.Equal(12 + 640, p.Length);
            Assert.Equal(0x80, p[0]);
            Assert.Equal(96, p[1]);
            Assert.Equal(k, BinaryPrimitives.ReadUInt16BigEndian(p.AsSpan(2)));
            Assert.Equal(0u, BinaryPrimitives.ReadUInt32BigEndian(p.AsSpan(4)));
            Assert.Equal(0x38393000u, BinaryPrimitives.ReadUInt32BigEndian(p.AsSpan(8)));
            for (int i = 0; i < 320; i++)
            {
                int v = enc == KenwoodTxEncoding.Pcm16LittleEndian
                    ? BinaryPrimitives.ReadInt16LittleEndian(p.AsSpan(12 + 2 * i))
                    : BinaryPrimitives.ReadUInt16BigEndian(p.AsSpan(12 + 2 * i)) - 32768;
                samples.Add(v / 32768f);
            }
        }
        Assert.Equal(1000, PeakHz(samples, 0, 3200, 16000));
        Assert.InRange(Rms(samples, 0, 3200), 0.34, 0.36);
        // a ritmo: 10 trame da 20 ms non partono tutte insieme
        Assert.True(times[^1] - times[0] >= 120, $"trame troppo ravvicinate: {times[^1] - times[0]} ms");
        Assert.Equal(10, audio.TxPacketsSent);
    }

    [Fact]
    public void KenwoodLanAudio_TxInhibited_ByTI0_SendsNothing()
    {
        using var radio = new FakeKenwoodLanRadio { RegUserTi = "0" };
        using var t = new KenwoodLanTransport(KSettings(radio, "ic8tem", "secret12", admin: false));
        t.Open();
        Assert.True(WaitFor(() => t.TxAuthorized == false));
        using var rx = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var audio = new KenwoodLanAudio(t, KAudio(((IPEndPoint)rx.Client.LocalEndPoint!).Port));
        audio.Start();
        Assert.False(audio.CanTransmit);
        audio.Send(ToneF(1000, 16000, 3200, 0.5), 3200, 16000);
        Thread.Sleep(150);
        Assert.Equal(0, rx.Available);
    }

    [Fact]
    public void KenwoodLan_CatOnly_SendsNoVoipCommands()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(KSettings(radio));
        t.Open();
        var b = Encoding.ASCII.GetBytes("FA;");
        t.Write(b, 0, b.Length);
        var sb = new StringBuilder(); var buf = new byte[64];
        Assert.True(WaitFor(() => { int n = t.Read(buf, 0, buf.Length, 20); sb.Append(Encoding.ASCII.GetString(buf, 0, n)); return sb.ToString().Contains("FA00014025000;"); }));
        lock (radio.Received) Assert.DoesNotContain(radio.Received, c => c.StartsWith("##VP"));
        Assert.Equal(0, radio.VoipMode);
    }

    [Fact]
    public void KenwoodLanAudio_ReenablesVoip_AfterReconnect()
    {
        using var radio = new FakeKenwoodLanRadio();
        using var t = new KenwoodLanTransport(KSettings(radio));
        t.Open();
        using var audio = new KenwoodLanAudio(t, KAudio(9));
        audio.Start();
        Assert.True(WaitFor(() => radio.VoipMode == 1));
        radio.VoipMode = 0;          // la radio riparte con il VoIP spento
        radio.DropSession();
        Assert.True(WaitFor(() => t.LoginCount >= 2 && radio.VoipMode == 1, 5000), "dopo la ricollegata serve un nuovo ##VP1;");
    }

    // ------------------------------------------------------------------ Icom

    static IcomLanSettings ISettings(FakeIcomRadio r, bool audio, int rate = 16000) => new()
    {
        Host = "127.0.0.1", ControlPort = r.ControlPort, User = r.User, Password = r.Password,
        OpenTimeoutMs = 3000, LinkTimeoutMs = 2000, ReconnectDelayMs = 200,
        EnableAudio = audio, AudioSampleRate = rate,
    };

    static uint Be32(byte[] r, int o) => BinaryPrimitives.ReadUInt32BigEndian(r.AsSpan(o));

    [Fact]
    public void IcomLan_CatOnly_StreamRequestUnchanged_AndNoAudioStream()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(ISettings(radio, audio: false));
        t.Open();
        Assert.Null(t.Audio);
        var r = radio.LastStreamRequest!;
        Assert.NotNull(r);
        Assert.Equal(0x01, r[0x70]);          // rxenable
        Assert.Equal(0x00, r[0x71]);          // txenable
        Assert.Equal(0x04, r[0x72]);          // rxcodec LPCM 16 bit
        Assert.Equal(0x00, r[0x73]);          // txcodec
        Assert.Equal(8000u, Be32(r, 0x74));
        Assert.Equal(0u, Be32(r, 0x78));
        Assert.True(Be32(r, 0x80) > 0);       // porta audio riservata
        Assert.Equal(150u, Be32(r, 0x84));
        Assert.Equal(0x01, r[0x88]);
        Thread.Sleep(300);
        Assert.Equal(0, radio.AudioReadies);
        Assert.Equal(0, radio.ClientPings[2]);
        Assert.Equal(0, radio.StreamAudio(new short[320], 320));   // nessun cliente sul flusso audio
    }

    [Fact]
    public void IcomLanAudio_Rx_NegotiatesLpcm16_AndDecodesTone()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(ISettings(radio, audio: true));
        t.Open();
        var audio = t.Audio!;
        Assert.NotNull(audio);
        var r = radio.LastStreamRequest!;
        Assert.Equal(0x01, r[0x70]);
        Assert.Equal(0x01, r[0x71]);
        Assert.Equal(0x04, r[0x72]);
        Assert.Equal(0x04, r[0x73]);
        Assert.Equal(16000u, Be32(r, 0x74));
        Assert.Equal(16000u, Be32(r, 0x78));
        Assert.True(radio.WaitUntil(() => radio.AudioReadies >= 1, 2000), "il flusso audio non si è aperto");
        Assert.True(WaitFor(() => audio.IsStreaming));
        Assert.Equal(16000, audio.SampleRate);
        Assert.True(audio.CanTransmit);

        var sink = new Sink();
        audio.Received += sink.On;
        var pcm = TonePcm(1000, 16000, 8000, 0.5);
        radio.StreamAudio(pcm, 320);
        Thread.Sleep(100);
        Assert.Equal(0, sink.Count);           // prima di Start niente campioni

        audio.Start();
        radio.StreamAudio(pcm, 320);
        Assert.True(WaitFor(() => sink.Count >= pcm.Length), $"ricevuti {sink.Count}");
        var got = sink.Snapshot();
        Assert.Equal(pcm.Length, got.Length);
        for (int i = 0; i < pcm.Length; i++) Assert.Equal(pcm[i] / 32768f, got[i], 5);
        Assert.Equal(1000, PeakHz(got, 0, 8000, 16000));
        Assert.InRange(Rms(got, 0, 8000), 0.345, 0.36);
        lock (sink.Samples) Assert.All(sink.Rates, x => Assert.Equal(16000, x));
        Assert.Equal(0, audio.PacketsLost);

        // il CAT continua a funzionare con l'audio acceso
        byte[] readFreq = { 0xFE, 0xFE, 0x98, 0xE0, 0x03, 0xFD };
        t.Write(readFreq, 0, readFreq.Length);
        var buf = new byte[11]; int n = 0;
        var sw = Stopwatch.StartNew();
        while (n < 11 && sw.ElapsedMilliseconds < 2000) n += t.Read(buf, n, 11 - n, 100);
        Assert.Equal(11, n);
        Assert.Equal(0x03, buf[4]);
    }

    [Fact]
    public void IcomLanAudio_Rx_LossBecomesSilence_DuplicatesAndLateRetransmitsDropped()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(ISettings(radio, audio: true));
        t.Open();
        var audio = t.Audio!;
        Assert.True(radio.WaitUntil(() => radio.AudioReadies >= 1, 2000));
        Assert.True(WaitFor(() => audio.IsStreaming));
        var sink = new Sink();
        audio.Received += sink.On;
        audio.Start();
        var pcm = TonePcm(1000, 16000, 20 * 320, 0.5);
        radio.StreamAudio(pcm, 320, skip: k => k == 4, dup: k => k == 9);
        Assert.True(WaitFor(() => sink.Count >= pcm.Length));
        // il pacchetto perso viene chiesto di nuovo dal cliente, ma arriva tardi e si scarta
        Assert.True(WaitFor(() => audio.PacketsLate >= 1, 2000), "la ritrasmissione tardiva doveva arrivare ed essere scartata");
        Assert.True(radio.RetransmitRequests >= 1);
        var got = sink.Snapshot();
        Assert.Equal(pcm.Length, got.Length);
        for (int i = 0; i < pcm.Length; i++)
        {
            float expect = i >= 4 * 320 && i < 5 * 320 ? 0f : pcm[i] / 32768f;
            Assert.Equal(expect, got[i], 5);
        }
        Assert.Equal(1, audio.PacketsLost);
    }

    [Theory]
    [InlineData(16000, new[] { 640 })]
    [InlineData(48000, new[] { 1364, 556 })]   // 20 ms a 48 kHz = 1920 byte: 1364 + 556 come wfview
    public void IcomLanAudio_Tx_SendsLpcm16Frames(int rate, int[] split)
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(ISettings(radio, audio: true, rate: rate));
        t.Open();
        var audio = t.Audio!;
        Assert.True(radio.WaitUntil(() => radio.AudioReadies >= 1, 2000));
        Assert.True(WaitFor(() => audio.IsStreaming));
        Assert.Equal(rate, audio.TxSampleRate);
        audio.Start();
        var tone = ToneF(1000, 12000, 2400, 0.5);   // 200 ms a 12 kHz → 10 trame da 20 ms
        audio.Send(tone, tone.Length, 12000);
        int expectPkts = 10 * split.Length;
        Assert.True(WaitFor(() => { lock (radio.AudioTxPackets) return radio.AudioTxPackets.Count >= expectPkts; }, 3000));
        Thread.Sleep(100);
        byte[][] pkts;
        lock (radio.AudioTxPackets) pkts = radio.AudioTxPackets.ToArray();
        Assert.Equal(expectPkts, pkts.Length);
        var samples = new List<float>();
        for (int k = 0; k < pkts.Length; k++)
        {
            var p = pkts[k];
            int dl = split[k % split.Length];
            Assert.Equal(0x18 + dl, p.Length);
            Assert.Equal((uint)p.Length, BinaryPrimitives.ReadUInt32LittleEndian(p));
            Assert.Equal(0x0080, BinaryPrimitives.ReadUInt16LittleEndian(p.AsSpan(0x10)));
            Assert.Equal(k, BinaryPrimitives.ReadUInt16BigEndian(p.AsSpan(0x12)));
            Assert.Equal(dl, BinaryPrimitives.ReadUInt16BigEndian(p.AsSpan(0x16)));
            for (int i = 0; i < dl / 2; i++) samples.Add(BinaryPrimitives.ReadInt16LittleEndian(p.AsSpan(0x18 + 2 * i)) / 32768f);
        }
        int n = rate / 5;   // 200 ms
        Assert.InRange(samples.Count, n - 2, n + 2);
        Assert.Equal(1000, PeakHz(samples, 0, n - 2, rate));
        Assert.InRange(Rms(samples, 0, n - 2), 0.34, 0.36);
    }

    [Fact]
    public void IcomLanAudio_RadioWithoutTx_AndRateFallback()
    {
        using var radio = new FakeIcomRadio { RxSampleMask = 0x0800, TxSampleMask = 0x0000 };   // solo 48 kHz, niente TX
        using var t = new IcomLanTransport(ISettings(radio, audio: true, rate: 16000));
        t.Open();
        var r = radio.LastStreamRequest!;
        Assert.Equal(48000u, Be32(r, 0x74));
        Assert.Equal(0x00, r[0x71]);
        Assert.Equal(0x00, r[0x73]);
        Assert.Equal(0u, Be32(r, 0x78));
        var audio = t.Audio!;
        Assert.True(radio.WaitUntil(() => radio.AudioReadies >= 1, 2000));
        Assert.True(WaitFor(() => audio.IsStreaming));
        Assert.Equal(48000, audio.SampleRate);
        Assert.False(audio.CanTransmit);
        audio.Start();
        audio.Send(ToneF(1000, 16000, 3200, 0.5), 3200, 16000);
        Thread.Sleep(150);
        lock (radio.AudioTxPackets) Assert.Empty(radio.AudioTxPackets);
    }

    [Fact]
    public void IcomLanAudio_Close_DisconnectsAudioStream()
    {
        using var radio = new FakeIcomRadio();
        var t = new IcomLanTransport(ISettings(radio, audio: true));
        t.Open();
        Assert.True(radio.WaitUntil(() => radio.AudioReadies >= 1, 2000));
        t.Dispose();
        Assert.True(radio.WaitUntil(() => radio.AudioDisconnects >= 1, 2000), "manca il disconnect del flusso audio");
        Assert.False(t.Audio!.CanTransmit);
    }
}
