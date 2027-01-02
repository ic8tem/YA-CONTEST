// YA-CONTEST — GPL-3.0-or-later
// Prove di YaContest.Radio: porta condivisa e ponte Hamlib, Baudot, WinKeyer, tempi CW, rotori, e (se la libreria
// Hamlib è installata su questa macchina) prove d'integrazione con la radio finta di Hamlib (modello 1), con un IC-7300
// simulato attraverso il ponte, con rotori e con rigctld. Senza Hamlib le prove d'integrazione si dichiarano saltate
// nell'output e passano.
#pragma warning disable xUnit1031 // prove con thread e porte simulate: le attese bloccanti con tempo massimo sono volute
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using Xunit.Abstractions;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.Rotators;

namespace YaContest.Tests;

public class RadioTests
{
    readonly ITestOutputHelper _out;
    public RadioTests(ITestOutputHelper output) { _out = output; }

    static (SharedPort Port, MemoryPortTransport Far) MemPort(string name = "MEM")
    {
        var (a, b) = MemoryPortTransport.CreatePair(name);
        b.Open();
        var p = new SharedPort(a);
        p.Acquire();
        return (p, b);
    }

    static byte[] ReadExactly(MemoryPortTransport t, int n, int timeoutMs = 3000)
    {
        var buf = new byte[n]; int got = 0;
        var sw = Stopwatch.StartNew();
        while (got < n && sw.ElapsedMilliseconds < timeoutMs) got += t.Read(buf, got, n - got, 50);
        Assert.Equal(n, got);
        return buf;
    }

    // ------------------------------------------------------------------ porta condivisa e ponte

    [Fact]
    public void SharedPort_WritesInOrder_RefCount_AndLinesLowOnOpen()
    {
        var (p, far) = MemPort();
        Assert.False(far.DtrIn); Assert.False(far.RtsIn);
        p.Acquire();
        Assert.Equal(2, p.RefCount);
        var tasks = Enumerable.Range(0, 50).Select(i => Task.Run(() => p.WriteAsync(new[] { (byte)i }))).ToArray();
        Task.WaitAll(tasks);
        var got = ReadExactly(far, 50);
        Assert.Equal(Enumerable.Range(0, 50).Select(i => (byte)i).OrderBy(x => x), got.OrderBy(x => x));
        p.Dtr = true; Assert.True(far.DtrIn);
        p.Rts = true; Assert.True(far.RtsIn);
        using (var claim = p.ClaimLine(PortLine.Dtr, "CW"))
            Assert.Throws<IOException>(() => p.ClaimLine(PortLine.Dtr, "PTT"));
        Assert.False(far.DtrIn);   // rilasciando la linea si abbassa
        // CW e FSK sulla stessa linea (IC-7300 «USB Keying» = DTR per tutti e due): permesso, mai insieme in trasmissione
        var cw = p.ClaimLine(PortLine.Dtr, "CW");
        var fsk = p.ClaimLine(PortLine.Dtr, "FSK");
        Assert.Throws<IOException>(() => p.ClaimLine(PortLine.Dtr, "PTT"));
        p.Dtr = true; cw.Dispose();
        Assert.True(far.DtrIn);    // l'FSK la tiene ancora
        Assert.Throws<IOException>(() => p.ClaimLine(PortLine.Dtr, "PTT"));
        fsk.Dispose();
        Assert.False(far.DtrIn);
        p.ClaimLine(PortLine.Dtr, "PTT").Dispose();   // ora è libera
        p.Release(); Assert.True(p.IsOpen);
        p.Release(); Assert.False(p.IsOpen);
    }

    [Fact]
    public void Bridge_PumpsBytesBothWays_AndUnsolicitedData()
    {
        var (p, far) = MemPort();
        using var bridge = new HamlibBridge(p);
        bridge.Start();
        Assert.StartsWith("127.0.0.1:", bridge.HamlibPathname);
        using var c = new TcpClient();
        c.Connect(IPAddress.Loopback, bridge.TcpPort);
        var s = c.GetStream();
        s.ReadTimeout = 3000;

        // TCP → porta
        var cmd = new byte[] { 0xFE, 0xFE, 0x94, 0xE0, 0x03, 0xFD };
        s.Write(cmd, 0, cmd.Length);
        Assert.Equal(cmd, ReadExactly(far, cmd.Length));

        // porta → TCP (anche dati non richiesti, es. CI-V transceive)
        var reply = new byte[] { 0xFE, 0xFE, 0xE0, 0x94, 0x00, 0x00, 0x50, 0x02, 0x14, 0x00, 0xFD };
        far.Write(reply, 0, reply.Length);
        var buf = new byte[reply.Length]; int got = 0;
        while (got < buf.Length) got += s.Read(buf, got, buf.Length - got);
        Assert.Equal(reply, buf);

        // le linee restano utilizzabili mentre il ponte lavora
        p.Rts = true; Assert.True(far.RtsIn); p.Rts = false;
        // i contatori si aggiornano dopo la scrittura: si aspetta un poco (le macchine della CI sono lente)
        var until = DateTime.UtcNow.AddSeconds(3);
        while (!(bridge.BytesToPort >= cmd.Length && bridge.BytesToClient >= reply.Length) && DateTime.UtcNow < until) Thread.Sleep(10);
        Assert.True(bridge.BytesToPort >= cmd.Length && bridge.BytesToClient >= reply.Length);

        // UDP sulla stessa porta (Hamlib 4.5 con le radio Icom): frame interi verso la radio, un byte per datagramma indietro
        using var u = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        u.Client.ReceiveTimeout = 3000;
        u.Send(cmd, cmd.Length, new IPEndPoint(IPAddress.Loopback, bridge.TcpPort));
        Assert.Equal(cmd, ReadExactly(far, cmd.Length));
        far.Write(reply, 0, reply.Length);
        var from = new IPEndPoint(IPAddress.Any, 0);
        var udpGot = new List<byte>();
        while (udpGot.Count < reply.Length) { var d = u.Receive(ref from); Assert.Single(d); udpGot.AddRange(d); }
        Assert.Equal(reply, udpGot.ToArray());
        p.Release();
    }

    // ------------------------------------------------------------------ Baudot / FSK

    [Fact]
    public void Baudot_Table_And_RoundTrip()
    {
        // valori ITA2 noti
        Assert.Equal(new byte[] { Baudot.LTRS, 0x01 }, Baudot.Encode("E"));
        Assert.Equal(new byte[] { Baudot.LTRS, 0x1B, 0x17, 0x13, 0x01 }, Baudot.Encode("123"));   // FIGS 1 2 3
        Assert.Equal(new byte[] { Baudot.LTRS, 0x18, 0x04, 0x1B, 0x16 }, Baudot.Encode("O 0"));  // USOS: FIGS di nuovo dopo lo spazio
        Assert.Equal(new byte[] { Baudot.LTRS, 0x18, 0x04, 0x16 }, Baudot.Encode("O 0", unshiftOnSpace: false).Where((b, i) => i != 3).ToArray());

        foreach (var v in new[] { BaudotVariant.Ita2, BaudotVariant.UsTty })
        {
            string text = "CQ TEST IK0ABC IK0ABC 599 001 5NN 14 ?/-.,:()";
            Assert.Equal(text, Baudot.Decode(Baudot.Encode(text, v), v));
            Assert.Equal(text, Baudot.Decode(Baudot.Encode(text, v, unshiftOnSpace: false), v, unshiftOnSpace: false));
        }
        // tutte le lettere e cifre
        string all = "THE QUICK BROWN FOX JUMPS OVER THE LAZY DOG 0123456789";
        Assert.Equal(all, Baudot.Decode(Baudot.Encode(all)));
        // trama: start = space, 5 bit dal meno significativo, stop = mark
        Assert.Equal(new[] { false, true, false, false, false, false, true }, Baudot.FrameBits(0x01));
        Assert.Equal(new[] { false, true, true, true, true, true, true }, Baudot.FrameBits(Baudot.LTRS));
    }

    [Fact]
    public void FskKeyer_OnDtr_TimingAndLevels()
    {
        var (p, far) = MemPort();
        var a = (MemoryPortTransport)p.Transport;
        using var fsk = new FskKeyer(p, PortLine.Dtr) { PreambleLtrs = 1 };
        var sw = Stopwatch.StartNew();
        Assert.True(fsk.SendAsync("E").Wait(5000));
        double ms = sw.Elapsed.TotalMilliseconds;
        // LTRS + E = 2 caratteri × 7,5 bit × 22 ms = 330 ms
        _out.WriteLine($"FSK 2 caratteri: {ms:0} ms");
        Assert.InRange(ms, 320, 500);
        List<(double Ms, string Line, bool Level)> log;
        lock (a.LineLog) log = a.LineLog.Where(x => x.Line == "DTR").ToList();
        // linea alzata = space: LTRS = start(alto) poi 5 mark (basso); E = start(alto) mark(basso) space(alto) … stop(basso)
        Assert.True(log.Count >= 5, "cambi DTR: " + log.Count);
        Assert.True(log[0].Level);                       // primo start bit
        double bit = log[1].Ms - log[0].Ms;
        _out.WriteLine($"durata start bit misurata: {bit:0.0} ms");
        Assert.InRange(bit, 20, 30);
        Assert.False(far.DtrIn);                         // a riposo: mark = linea bassa
        p.Release();
    }

    // ------------------------------------------------------------------ CW

    [Fact]
    public void CwTiming_Paris_Is50Units()
    {
        foreach (int weight in new[] { 50, 40, 60 })
        {
            var t = new CwTiming(20, weight);
            var els = t.Build("PARIS", trailingWordSpace: true);
            Assert.Equal(50.0, t.Units(els), 6);
        }
        var std = new CwTiming(20);
        Assert.Equal(60.0, std.DitMs, 6);
        Assert.Equal(180.0, std.DahMs, 6);
        Assert.Equal(60.0, std.ElementSpaceMs, 6);
        Assert.Equal(180.0, std.CharSpaceMs, 6);
        Assert.Equal(420.0, std.WordSpaceMs, 6);
        // PARIS a 20 WPM = 3 s; 20 parole = 1 minuto
        Assert.Equal(3000.0, std.Build("PARIS", true).Sum(e => e.Ms), 6);
        // Farnsworth: caratteri a 20, media a 10 → spazi più lunghi
        var f = new CwTiming(20, 50, 10);
        Assert.Equal(60.0, f.DitMs, 6);
        Assert.True(f.CharSpaceMs > 180 && f.WordSpaceMs > 420);
        Assert.Equal(6000.0, f.Build("PARIS", true).Sum(e => e.Ms), 0);   // 10 WPM medi
        // prosegni
        Assert.Equal(".-.-.", Morse.Code("AR"));
        Assert.Equal(new[] { "C", "Q", " ", "BK" }, Morse.Tokens("cq [bk]").ToArray());
    }

    [Fact]
    public void SerialLineCwKeyer_Tune_TastoGiuPerLaDurata()
    {
        var (p, far) = MemPort();
        var a = (MemoryPortTransport)p.Transport;
        using var ptt = new PttController(PttMethod.Rts, p) { LeadMs = 10, TailMs = 10 };
        using var k = new SerialLineCwKeyer(p, PortLine.Dtr, ptt);
        Assert.True(k.TuneAsync(TimeSpan.FromMilliseconds(300), CancellationToken.None).Wait(5000));
        Thread.Sleep(80);
        List<(double Ms, string Line, bool Level)> log;
        lock (a.LineLog) log = a.LineLog.ToList();
        var dtr = log.Where(x => x.Line == "DTR").ToList();
        Assert.Equal(2, dtr.Count);
        Assert.True(dtr[0].Level); Assert.False(dtr[1].Level);
        Assert.InRange(dtr[1].Ms - dtr[0].Ms, 280, 2000);   // conta il minimo (mai prima del tempo); sotto carico il rilascio può tardare
        Assert.False(far.DtrIn); Assert.False(far.RtsIn);   // alla fine tasto e PTT su
        // interrotto prima della fine
        using var cts = new CancellationTokenSource(100);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Assert.True(k.TuneAsync(TimeSpan.FromSeconds(10), cts.Token).Wait(5000));
        Assert.True(sw.ElapsedMilliseconds < 2000);
        Assert.False(far.DtrIn);
    }

    [Fact]
    public void SerialLineCwKeyer_KeysDtr_WithPttOnRts()
    {
        var (p, far) = MemPort();
        var a = (MemoryPortTransport)p.Transport;
        using var ptt = new PttController(PttMethod.Rts, p) { LeadMs = 20, TailMs = 20 };
        using var k = new SerialLineCwKeyer(p, PortLine.Dtr, ptt);
        k.SetSpeed(20);
        var echo = new StringBuilder();
        k.Echo += c => { lock (echo) echo.Append(c); };
        Assert.True(k.SendAsync("TE").Wait(5000));
        Thread.Sleep(150);   // coda del PTT
        Assert.Equal("TE", echo.ToString());
        List<(double Ms, string Line, bool Level)> log;
        lock (a.LineLog) log = a.LineLog.ToList();
        var dtr = log.Where(x => x.Line == "DTR").ToList();
        var rts = log.Where(x => x.Line == "RTS").ToList();
        Assert.Equal(4, dtr.Count);                      // T giù/su, E giù/su
        double dah = dtr[1].Ms - dtr[0].Ms, gap = dtr[2].Ms - dtr[1].Ms, dit = dtr[3].Ms - dtr[2].Ms;
        _out.WriteLine($"misurati: linea {dah:0.0} ms, spazio {gap:0.0} ms, punto {dit:0.0} ms (attesi 180 / 180 / 60)");
        Assert.InRange(dah, 160, 280); Assert.InRange(gap, 155, 280); Assert.InRange(dit, 45, 120); Assert.True(dah > dit * 1.8);   // margini larghi: le macchine di CI cariche ritardano di qualche ms
        Assert.Equal(2, rts.Count);
        Assert.True(rts[0].Level && rts[0].Ms <= dtr[0].Ms - 15);   // PTT prima del tasto (lead)
        Assert.False(rts[1].Level);
        Assert.False(far.DtrIn); Assert.False(far.RtsIn);
        // abort
        var t = k.SendAsync("PARIS PARIS PARIS");
        Thread.Sleep(150);
        k.Abort();
        Assert.False(t.Result);
        Assert.False(far.DtrIn); Assert.False(far.RtsIn);
        p.Release();
    }

    // ------------------------------------------------------------------ WinKeyer

    [Fact]
    public void Winkeyer_CommandBytes()
    {
        Assert.Equal(new byte[] { 0x00, 0x02 }, WinkeyerProtocol.HostOpen());
        Assert.Equal(new byte[] { 0x00, 0x03 }, WinkeyerProtocol.HostClose());
        Assert.Equal(new byte[] { 0x02, 28 }, WinkeyerProtocol.SetSpeed(28));
        Assert.Equal(new byte[] { 0x02, 99 }, WinkeyerProtocol.SetSpeed(150));
        Assert.Equal(new byte[] { 0x0A }, WinkeyerProtocol.ClearBuffer());
        Assert.Equal(new byte[] { 0x04, 3, 5 }, WinkeyerProtocol.SetPttTiming(30, 50));
        Assert.Equal(new byte[] { 0x0E, 0x04 }, WinkeyerProtocol.SetMode(WinkeyerProtocol.ModeSerialEcho));
        Assert.Equal(new byte[] { (byte)'C', (byte)'Q', (byte)' ', 0x1B, (byte)'A', (byte)'R', (byte)' ', (byte)'5', (byte)'N', (byte)'N', (byte)'?' },
            WinkeyerProtocol.EncodeText("cq [ar] 5nn?"));
        Assert.Equal(new byte[] { 0x1B, (byte)'S', (byte)'K' }, WinkeyerProtocol.EncodeText(">"));
        Assert.Equal(WinkeyerProtocol.ByteKind.Status, WinkeyerProtocol.Classify(0xC4));
        Assert.Equal(WinkeyerProtocol.ByteKind.SpeedPot, WinkeyerProtocol.Classify(0x85));
        Assert.Equal(WinkeyerProtocol.ByteKind.Echo, WinkeyerProtocol.Classify((byte)'A'));
        Assert.Equal(StopBitsTwo(), WinkeyerProtocol.Serial.StopBits);
        Assert.Equal(1200, WinkeyerProtocol.Serial.Baud);
    }

    static System.IO.Ports.StopBits StopBitsTwo() => System.IO.Ports.StopBits.Two;

    [Fact]
    public void Winkeyer_OpenSendAbort_WithSimulatedKeyer()
    {
        var (p, far) = MemPort("WK");
        var rx = new List<byte>();
        var stop = false;
        // WinKeyer simulato: risponde alla prova d'eco e all'apertura, poi "trasmette" facendo l'eco dei caratteri
        var sim = new Thread(() =>
        {
            var buf = new byte[64];
            var pending = new Queue<byte>();
            while (!stop)
            {
                int n = far.Read(buf, 0, buf.Length, 20);
                for (int i = 0; i < n; i++) { lock (rx) rx.Add(buf[i]); pending.Enqueue(buf[i]); }
                while (pending.Count > 0)
                {
                    byte b = pending.Peek();
                    if (b == 0x00 && pending.Count >= 2)
                    {
                        pending.Dequeue(); byte sub = pending.Dequeue();
                        if (sub == 0x04) { if (pending.Count == 0) { Thread.Sleep(10); n = far.Read(buf, 0, 1, 200); if (n > 0) pending.Enqueue(buf[0]); } far.Write(new[] { pending.Dequeue() }, 0, 1); }
                        else if (sub == 0x02) far.Write(new byte[] { 23 }, 0, 1);
                        continue;
                    }
                    if (b == 0x00) break;
                    pending.Dequeue();
                    if (b == 0x02 || b == 0x0E || b == 0x03 || b == 0x09 || b == 0x0D) { if (pending.Count == 0) { n = far.Read(buf, 0, 1, 200); if (n > 0) { lock (rx) rx.Add(buf[0]); pending.Enqueue(buf[0]); } } if (pending.Count > 0) pending.Dequeue(); continue; }
                    if (b == 0x04) { for (int k = 0; k < 2; k++) { if (pending.Count == 0) { n = far.Read(buf, 0, 1, 200); if (n > 0) { lock (rx) rx.Add(buf[0]); pending.Enqueue(buf[0]); } } if (pending.Count > 0) pending.Dequeue(); } continue; }
                    if (b == 0x0A) { far.Write(new byte[] { 0xC0 }, 0, 1); continue; }
                    if (b >= 0x20 && b < 0x80)
                    {
                        far.Write(new byte[] { 0xC4 }, 0, 1);   // BUSY
                        Thread.Sleep(5);
                        far.Write(new[] { b }, 0, 1);           // eco
                        if (pending.Count == 0) far.Write(new byte[] { 0xC0 }, 0, 1);   // fermo
                    }
                }
            }
        }) { IsBackground = true };
        sim.Start();
        try
        {
            using var wk = new WinkeyerKeyer(p) { DtrHigh = false };
            Assert.True(wk.OpenAsync().Wait(5000));
            Assert.Equal(23, wk.Version);
            var echo = new StringBuilder();
            wk.Echo += c => { lock (echo) echo.Append(c); };
            Assert.True(wk.SendAsync("TEST").Wait(5000));
            Assert.Equal("TEST", echo.ToString());
            wk.SetSpeed(32);
            wk.Abort();
            Thread.Sleep(200);
            byte[] sent; lock (rx) sent = rx.ToArray();
            string hex = BitConverter.ToString(sent);
            _out.WriteLine("verso il WinKeyer: " + hex);
            Assert.StartsWith("00-04-55-00-02-0E-04-02-1C-04-00-00", hex);
            Assert.Contains("54-45-53-54", hex);   // TEST
            Assert.Contains("02-20", hex);         // 32 WPM
            Assert.EndsWith("0A", hex);            // clear buffer
        }
        finally { stop = true; sim.Join(1000); p.Release(); }
    }

    // ------------------------------------------------------------------ rotori (protocolli)

    [Fact]
    public void Rotator_ProtocolStrings()
    {
        Assert.Equal("M123\r", Gs232.Move(123.4));
        Assert.Equal("M000\r", Gs232.Move(-5));
        Assert.Equal("M450\r", Gs232.Move(500));
        Assert.Equal("W010 045\r", Gs232.MoveAzEl(10, 45));
        Assert.Equal("C\r", Gs232.Read(false));
        Assert.Equal("C2\r", Gs232.Read(true));
        Assert.Equal("S\r", Gs232.Stop);
        Assert.Equal((123.0, (double?)45.0), Gs232.Parse("AZ=123  EL=045\r"));
        Assert.Equal((270.0, (double?)null), Gs232.Parse("+0270\r"));
        Assert.Equal((270.0, (double?)10.0), Gs232.Parse("+0270+0010\r"));

        var spid = Spid.Set(90, 0, rot2: true, ph: 10, pv: 10);
        Assert.Equal("W4500\n3600\n/ ".Replace('\n', '\x0A'), Encoding.ASCII.GetString(spid));
        Assert.Equal((90.0, (double?)0.0), Spid.Parse(new byte[] { 0x57, 4, 5, 0, 0, 10, 3, 6, 0, 0, 10, 0x20 }, true));

        Assert.Equal("AZ123.4 EL0.0\n", EasyComm.Set(123.4, 0, true));
        Assert.Equal((123.4, (double?)5.0), EasyComm.Parse("AZ123.4 EL5.0"));
        Assert.Equal("AP1045\r", Dcu1.Goto(405));
        Assert.Equal(new byte[] { 0x02, (byte)'A', (byte)'G', (byte)'9', (byte)'0', 0x0D }, Prosistel.Goto('A', 90));
        Assert.Equal((123.0, (bool?)true), Prosistel.Parse(Encoding.ASCII.GetBytes("\u0002A,?,123,B\r"), 'A'));

        Assert.Equal("<PST><AZIMUTH>123.5</AZIMUTH></PST>", UdpRotator.PstAzimuth(123.5));
        Assert.Equal("<N1MMRotor><rotor>Yagi</rotor><goazi>45.0</goazi><offset>0</offset><bidirectional>0</bidirectional><freqband>14</freqband></N1MMRotor>", UdpRotator.N1mmGoto("Yagi", 45, "14"));
        Assert.Equal(212.5, UdpRotator.ParseFeedback("AZ:212.5"));
        Assert.Equal(33.0, UdpRotator.ParseFeedback("<N1MMRotor><rotor>Yagi</rotor><heading>33.0</heading></N1MMRotor>", "yagi"));
        Assert.Null(UdpRotator.ParseFeedback("<N1MMRotor><rotor>Altra</rotor><heading>33.0</heading></N1MMRotor>", "Yagi"));
    }

    [Fact]
    public void Gs232Rotator_OverSharedPort_WithSimulator()
    {
        var (p, far) = MemPort("ROT");
        double az = 100;
        bool stop = false;
        var sim = new Thread(() => SimGs232(far, ref az, ref stop)) { IsBackground = true };
        sim.Start();
        try
        {
            using var r = new Gs232Rotator(p.Acquire(), gs232b: true);
            r.PollIntervalMs = 100;
            Assert.True(r.ConnectAsync().Wait(3000));
            Assert.Equal(100.0, r.AzimuthDeg);
            Assert.True(r.SetAzimuthAsync(275).Wait(3000));
            var sw = Stopwatch.StartNew();
            while (r.AzimuthDeg != 275 && sw.ElapsedMilliseconds < 3000) Thread.Sleep(20);
            Assert.Equal(275.0, r.AzimuthDeg);

            using var set = new RotorSet();
            var udp = new UdpRotator(RotatorUdpFormat.PstRotator, "127.0.0.1", 1, "x") { FeedbackPort = 0 };
            set.Add(new RotorConfig { Name = "dipolo", Type = "pstrotator", Bands = { "40", "80" } }, udp);
            set.Add(new RotorConfig { Name = "yagi", Type = "gs232", Bands = { "20" } }, r);
            Assert.Equal("yagi", set.For("20")[0].Name);
            Assert.Equal("dipolo", set.For("40")[0].Name);
            Assert.Empty(set.For("10"));   // banda senza rotore suo: non si muove niente
        }
        finally { stop = true; sim.Join(1000); p.Release(); }
    }

    static void SimGs232(MemoryPortTransport far, ref double az, ref bool stop)
    {
        var line = new StringBuilder();
        var buf = new byte[64];
        while (!Volatile.Read(ref stop))
        {
            int n;
            try { n = far.Read(buf, 0, buf.Length, 20); } catch { return; }
            for (int i = 0; i < n; i++)
            {
                char c = (char)buf[i];
                if (c != '\r') { line.Append(c); continue; }
                string cmd = line.ToString(); line.Clear();
                string reply = "";
                if (cmd == "C") reply = $"AZ={(int)az:000}\r";
                else if (cmd == "C2") reply = $"AZ={(int)az:000}  EL=000\r";
                else if (cmd.StartsWith("M")) { az = int.Parse(cmd.Substring(1)); reply = "\r"; }
                else if (cmd.StartsWith("W")) { az = int.Parse(cmd.Substring(1, 3)); reply = "\r"; }
                else if (cmd == "S") reply = "\r";
                var b = Encoding.ASCII.GetBytes(reply);
                if (b.Length > 0) far.Write(b, 0, b.Length);
            }
        }
    }

    [Fact]
    public void PttController_RefCount_AndForceOff()
    {
        var (p, far) = MemPort();
        using var ptt = new PttController(PttMethod.Dtr, p) { LeadMs = 0, TailMs = 0 };
        ptt.On(); ptt.On();
        Assert.True(far.DtrIn);
        ptt.Off(); Assert.True(far.DtrIn);
        ptt.Off(); Assert.False(far.DtrIn);
        ptt.On(); ptt.ForceOff(); Assert.False(far.DtrIn);
        Assert.Throws<IOException>(() => new SerialLineCwKeyer(p, PortLine.Dtr));   // DTR già usato dal PTT
        p.Release();
    }

    [Fact]
    public void RigModes_Mapping()
    {
        var o = new RigModeOptions();
        Assert.Equal("LSB", RigModes.ToHamlibName(Mode.SSB, 7100, o));
        Assert.Equal("USB", RigModes.ToHamlibName(Mode.SSB, 14200, o));
        Assert.Equal("USB", RigModes.ToHamlibName(Mode.SSB, 5357, o));
        Assert.Equal("RTTY", RigModes.ToHamlibName(Mode.RTTY, 14080, o));
        Assert.Equal("PKTUSB", RigModes.ToHamlibName(Mode.FT8, 14074, o));
        Assert.Equal(Mode.CW, RigModes.FromHamlibName("CWR", o));
        Assert.Equal(HamlibNative.RIG_MODE_PKTUSB, RigModes.HamlibBits("PKTUSB"));
        Assert.Equal("PKTLSB", RigModes.HamlibName(1ul << 10));
    }

    // ------------------------------------------------------------------ integrazione con Hamlib (se installata)

    bool HamlibAvailable()
    {
        if (int.TryParse(Environment.GetEnvironmentVariable("YA_HAMLIB_DEBUG"), out int dbg)) HamlibNative.DebugLevel = dbg;   // diagnosi: Hamlib scrive su stderr
        if (HamlibNative.Load()) { _out.WriteLine("Hamlib: " + HamlibNative.Version + " da " + HamlibNative.LoadedFrom); return true; }
        _out.WriteLine("SALTATO: " + HamlibNative.Error);
        return false;
    }

    [Fact]
    public void Hamlib_DummyRig_DirectCalls()
    {
        if (!HamlibAvailable()) return;
        var models = HamlibNative.RigModels();
        _out.WriteLine($"modelli di radio: {models.Count}");
        Assert.Contains(models, m => m.Model == 1 && m.Name == "Dummy" && m.Manufacturer == "Hamlib");
        Assert.Contains(models, m => m.Model == 3073 && m.Name == "IC-7300" && m.Manufacturer == "Icom");
        var rots = HamlibNative.RotatorModels();
        Assert.Contains(rots, m => m.Model == 603 && m.Name == "GS-232B");

        using var h = new HamlibNative.RigHandle(1, new[] { new KeyValuePair<string, string>("ptt_type", "RIG") });
        h.SetFreqHz(14025000);
        Assert.Equal(14025000, h.GetFreqHz());
        h.SetMode(HamlibNative.RIG_MODE_CW);
        Assert.Equal(HamlibNative.RIG_MODE_CW, h.GetMode().Mode);
        h.SetMode(HamlibNative.RIG_MODE_PKTUSB, 3000);
        var (m2, w2) = h.GetMode();
        Assert.Equal(HamlibNative.RIG_MODE_PKTUSB, m2);
        Assert.Equal(3000, w2);
        h.SetPtt(true); Assert.True(h.GetPtt()); h.SetPtt(false); Assert.False(h.GetPtt());
        h.SetSplitFreqHz(14030000); h.SetSplit(true);
        Assert.True(h.GetSplit());
        Assert.Equal(14030000, h.GetSplitFreqHz());
        h.SetSplit(false);
        // velocità del keyer: il valore passato alla libreria torna uguale
        if (h.SetLevelInt(HamlibNative.RIG_LEVEL_KEYSPD, 31)) Assert.Equal(31, h.GetLevelInt(HamlibNative.RIG_LEVEL_KEYSPD));
        else _out.WriteLine("KEYSPD non accettato dal Dummy");
        h.SetRitHz(-120); Assert.Equal(-120, h.GetRitHz());
        h.SetVfo(HamlibNative.RIG_VFO_A);
        _out.WriteLine($"rig_get_vfo dopo VFOA: 0x{h.GetVfo():X}");
        Assert.NotEqual(0u, h.GetVfo());
        if (HamlibNative.CanSendMorse) { try { h.SendMorse("TEST"); _out.WriteLine("rig_send_morse: ok"); } catch (HamlibException ex) { _out.WriteLine("rig_send_morse: " + ex.Message); } }
    }

    [Fact]
    public async Task Hamlib_HamlibRig_PollingAndCommands()
    {
        if (!HamlibAvailable()) return;
        using var rig = new HamlibRig(new HamlibRigOptions { Model = 1 }) { PollIntervalMs = 50 };
        var changed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        await rig.ConnectAsync();
        Assert.Equal(DeviceStatus.Connected, rig.Status);
        rig.FrequencyChanged += r => { if (Math.Abs(r.FreqKHz - 7012.5) < 0.001) changed.TrySetResult(true); };
        await rig.SetFreqAsync(7012.5);
        await rig.SetModeAsync(Mode.CW);
        Assert.Equal(7012.5, rig.FreqKHz, 3);
        await Task.Delay(300);
        Assert.Equal(7012.5, rig.FreqKHz, 3);
        Assert.Equal(Mode.CW, rig.Mode);
        await rig.SetModeAsync(Mode.FT8);
        await Task.Delay(200);
        Assert.Equal("PKTUSB", rig.RawMode);
        Assert.Equal(Mode.FT8, rig.Mode);   // PKTUSB resta FT8 perché l'abbiamo chiesto noi
        await rig.SetSplitAsync(true, 7015);
        await rig.SetRitAsync(50);
        await rig.SetPttAsync(true); await rig.SetPttAsync(false);
        await rig.DisconnectAsync();
        Assert.Equal(DeviceStatus.Disconnected, rig.Status);
    }

    [Fact]
    public async Task Filtro_dedicato_su_IC7300_simulato()
    {
        if (!HamlibAvailable()) return;
        var (p, far) = MemPort("IC7300F");
        var sim = new CivSimulator(far) { FreqHz = 14_025_000, Mode = 0x03 };
        sim.Start();
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3073, SharedPort = p, ExtraConf = { ["timeout"] = "500", ["retry"] = "1" } }) { PollIntervalMs = 100 };
            await rig.ConnectAsync();
            foreach (var (mode, hz) in new[] { (Mode.CW, 600), (Mode.RTTY, 250), (Mode.SSB, 2400), (Mode.CW, 1200) })
            {
                await rig.SetModeAsync(mode);
                await rig.SetFilterAsync(rig.RawMode, hz);
                var until = DateTime.UtcNow.AddSeconds(6);
                while (rig.FilterHz != hz && DateTime.UtcNow < until) await Task.Delay(50);
                _out.WriteLine($"{mode}: chiesti {hz}, radio {sim.FilterHz}, letti {rig.FilterHz}");
                Assert.Equal(hz, sim.FilterHz);
                Assert.Equal(hz, rig.FilterHz);
            }
            // richiesta per un modo che la radio ha già lasciato: nessun effetto
            await rig.SetFilterAsync("USB", 2400);
            Assert.Equal(1200, sim.FilterHz);
            await rig.DisconnectAsync();
        }
        finally { sim.Stop(); p.Release(); }
    }

    /// <summary>Croce di sintonia: assi della figura con un solo tono, giusto o spostato.</summary>
    static (double Rx, double Ry, double TiltDeg) Cross(double hz)
    {
        var c = new YaContest.Rtty.CrossScope(12000, 2125, 2295);
        var x = Enumerable.Range(0, 6000).Select(i => (float)Math.Sin(2 * Math.PI * hz * i / 12000)).ToArray();
        c.Feed(x);
        double xx = 0, yy = 0, xy = 0, mx = 0, my = 0;
        for (int i = 0; i < c.Count; i++) { var (a, b) = c.Point(i); xx += a * a; yy += b * b; xy += a * b; mx = Math.Max(mx, Math.Abs(a)); my = Math.Max(my, Math.Abs(b)); }
        return (mx, my, 0.5 * Math.Atan2(2 * xy, xx - yy) * 180 / Math.PI);
    }

    [Fact]
    public void Croce_di_sintonia_RTTY()
    {
        var m = Cross(2125); var s = Cross(2295); var off = Cross(2165);
        _out.WriteLine($"mark {m}, space {s}, +40 Hz {off}");
        Assert.InRange(m.Rx, 0.97, 1.03); Assert.True(m.Ry < 0.3); Assert.InRange(Math.Abs(m.TiltDeg), 0, 6);     // mark: orizzontale
        Assert.InRange(s.Ry, 0.97, 1.03); Assert.True(s.Rx < 0.3); Assert.InRange(Math.Abs(s.TiltDeg), 84, 90);   // space: verticale
        Assert.True(off.Rx < 0.8 && Math.Abs(off.TiltDeg) > 10);                                                // fuori sintonia: corta e inclinata
    }

    /// <summary>Radio con poche larghezze che arrotonda per difetto.</summary>
    sealed class NarrowRig : RigBase
    {
        readonly int[] _w; public int Now; public readonly List<int> Asked = new();
        public NarrowRig(params int[] w) : base("prova") { _w = w; Now = w[0]; }
        public override string Name => "prova";
        protected override void DoConnect() => DoPoll();
        protected override void DoDisconnect() { }
        protected override void DoPoll() { CheckFilter("CW", Now); Publish(State with { FreqKHz = 14000, RawMode = "CW", Mode = Mode.CW, FilterHz = Now }); }
        protected override void DoSetFreq(double khz) { }
        protected override void DoSetMode(string m) { }
        protected override void DoSetFilter(string m, int hz) { Asked.Add(hz); Now = _w.Where(x => x <= hz).DefaultIfEmpty(_w[0]).Max(); }
        protected override void DoSetPtt(bool on) { }
        protected override void DoSetSplit(bool on, double? tx) { }
        protected override void DoSetRit(int hz) { }
    }

    /// <summary>Aspetta che la radio finta non riceva più richieste di filtro da un secondo (senza contare sulla velocità del PC).</summary>
    static async Task Fermo(NarrowRig r)
    {
        await Task.Delay(800);
        for (int n = -1, giri = 0; giri < 15 && n != r.Asked.Count; giri++) { n = r.Asked.Count; await Task.Delay(1000); }
    }

    [Fact]
    public async Task Filtro_almeno_largo_quanto_chiesto()
    {
        using (var r = new NarrowRig(250, 500, 800, 2400) { PollIntervalMs = 20, FilterCheckMs = 30 })
        {
            await r.ConnectAsync(); await r.SetFilterAsync("CW", 600); await Fermo(r);
            Assert.Equal(800, r.FilterHz);
        }
        using (var r = new NarrowRig(250, 500) { PollIntervalMs = 20, FilterCheckMs = 30 })
        {   // non ce n'è una più larga: resta la più vicina, senza insistere
            await r.ConnectAsync(); await r.SetFilterAsync("CW", 600); await Fermo(r);
            int n = r.Asked.Count;
            Assert.Equal(500, r.FilterHz); Assert.Equal(600, r.Asked[^1]);
            await Task.Delay(300); Assert.Equal(n, r.Asked.Count);
        }
    }

    [Theory]
    [InlineData("RTTY", 250, 2125, 250)]      // FSK: il filtro lo centra la radio
    [InlineData("RTTYR", 250, 1275, 250)]
    [InlineData("PKTLSB", 250, 2125, 1700)]   // AFSK con i toni alti: 1500 ± 850 contiene 2085–2335
    [InlineData("PKTLSB", 250, 1415, 250)]    // AFSK con i toni al centro
    [InlineData("LSB", 250, 1275, 550)]
    public void Filtro_RTTY_attorno_ai_toni(string raw, int hz, int mark, int want)
    {
        int w = RigFilters.RttyWidth(raw, hz, mark, 170);
        Assert.Equal(want, w);
        if (raw.StartsWith("RTTY")) return;
        Assert.True(1500 - w / 2 <= mark + 85 - hz / 2 && 1500 + w / 2 >= mark + 85 + hz / 2);
    }

    [Fact]
    public async Task Hamlib_IC7300_ThroughBridge_WithCivSimulator_AndDtrOnSamePort()
    {
        if (!HamlibAvailable()) return;
        var (p, far) = MemPort("IC7300");
        var sim = new CivSimulator(far) { FreqHz = 14_025_000, Mode = 0x03 };
        sim.Start();
        try
        {
            using var rig = new HamlibRig(new HamlibRigOptions { Model = 3073, SharedPort = p, ExtraConf = { ["timeout"] = "500", ["retry"] = "1" } }) { PollIntervalMs = 100 };
            rig.Trace = t => _out.WriteLine(t);
            var sw = Stopwatch.StartNew();
            await rig.ConnectAsync();
            _out.WriteLine($"IC-7300 simulato collegato in {sw.ElapsedMilliseconds} ms via {rig.Bridge!.HamlibPathname}; comandi CI-V visti: {string.Join(" ", sim.Seen.Distinct().Select(c => c.ToString("X2")))}");
            Assert.Equal(14025.0, rig.FreqKHz, 3);
            Assert.Equal(Mode.CW, rig.Mode);

            await rig.SetFreqAsync(21012.3);
            Assert.Equal(21_012_300, sim.FreqHz);
            await rig.SetModeAsync(Mode.SSB);
            Assert.Equal(0x01, sim.Mode);   // USB sopra 10 MHz

            // la radio cambia frequenza dal pannello: la lettura periodica la vede
            sim.FreqHz = 7_030_000;
            var until = DateTime.UtcNow.AddSeconds(3);
            while (Math.Abs(rig.FreqKHz - 7030) > 0.001 && DateTime.UtcNow < until) await Task.Delay(20);
            Assert.Equal(7030.0, rig.FreqKHz, 3);

            // intanto DTR (CW/FSK) e RTS (PTT) della stessa porta restano a YA-CONTEST
            using (var ptt = new PttController(PttMethod.Rts, p) { LeadMs = 0, TailMs = 0 })
            {
                ptt.On(); Assert.True(far.RtsIn);
                await rig.SetFreqAsync(7031);
                Assert.Equal(7_031_000, sim.FreqHz);
                ptt.Off(); Assert.False(far.RtsIn);
            }
            await rig.SetPttAsync(true);
            Assert.True(sim.Ptt);
            await rig.SetPttAsync(false);
            Assert.False(sim.Ptt);
            await rig.DisconnectAsync();
        }
        finally { sim.Stop(); p.Release(); }
    }

    [Fact]
    public async Task Hamlib_Rotators_Dummy_And_GS232B_ThroughBridge()
    {
        if (!HamlibAvailable()) return;
        using (var r = new HamlibRotator(new HamlibRotatorOptions { Model = 1 }) { PollIntervalMs = 100 })
        {
            await r.ConnectAsync();
            await r.SetAzimuthAsync(45);
            var until = DateTime.UtcNow.AddSeconds(10);
            while ((r.AzimuthDeg ?? 0) < 44.5 && DateTime.UtcNow < until) await Task.Delay(50);
            _out.WriteLine("rotore finto: " + r.AzimuthDeg);
            Assert.InRange(r.AzimuthDeg ?? -1, 44.5, 45.5);
        }

        var (p, far) = MemPort("GS232");
        double az = 200; bool stop = false;
        var sim = new Thread(() => SimGs232(far, ref az, ref stop)) { IsBackground = true };
        sim.Start();
        try
        {
            using var r = new HamlibRotator(new HamlibRotatorOptions { Model = 603, SharedPort = p }) { PollIntervalMs = 100 };
            await r.ConnectAsync();
            var until = DateTime.UtcNow.AddSeconds(3);
            while (r.AzimuthDeg == null && DateTime.UtcNow < until) await Task.Delay(20);
            Assert.Equal(200.0, r.AzimuthDeg);
            await r.SetAzimuthAsync(90);
            Assert.Equal(90.0, az);
        }
        finally { stop = true; sim.Join(1000); p.Release(); }
    }

    [Fact]
    public async Task Rigctld_DummyRig()
    {
        string? exe = new[] { "/usr/bin/rigctld", "/usr/local/bin/rigctld", "/opt/homebrew/bin/rigctld" }.FirstOrDefault(File.Exists);
        if (exe == null) { _out.WriteLine("SALTATO: rigctld non installato"); return; }
        int port;
        using (var l = new TcpListener(IPAddress.Loopback, 0)) { l.Start(); port = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); }
        using var proc = Process.Start(new ProcessStartInfo(exe, $"-m 1 -P RIG -T 127.0.0.1 -t {port}") { RedirectStandardError = true, RedirectStandardOutput = true, UseShellExecute = false })!;
        try
        {
            using var rig = new RigctldRig("127.0.0.1", port) { PollIntervalMs = 50, ReconnectDelayMs = 200 };
            var until = DateTime.UtcNow.AddSeconds(5);
            while (true)
            {
                try { await rig.ConnectAsync(); break; }
                catch when (DateTime.UtcNow < until) { await Task.Delay(200); if (rig.Status == DeviceStatus.Connected) break; }
            }
            Assert.Equal(DeviceStatus.Connected, rig.Status);
            await rig.SetFreqAsync(3525.5);
            await rig.SetModeAsync(Mode.CW);
            await Task.Delay(200);
            Assert.Equal(3525.5, rig.FreqKHz, 3);
            Assert.Equal(Mode.CW, rig.Mode);
            await rig.SetSplitAsync(true, 3527);
            await Task.Delay(400);
            Assert.True(rig.Split);
            Assert.Equal(3527.0, rig.TxFreqKHz ?? 0, 3);
            await rig.SetPttAsync(true); await rig.SetPttAsync(false);
            await rig.DisconnectAsync();
        }
        finally { try { proc.Kill(); } catch { } }
    }

    [Fact]
    public void Durata_del_CW_PARIS()
    {
        // PARIS = 43 unità senza lo spazio finale di parola; a 20 WPM un punto dura 60 ms
        Assert.Equal(43 * 60, YaContest.Radio.Keying.MorseTiming.DurationMs("PARIS", 20));
        Assert.Equal((43 + 7 + 43) * 60, YaContest.Radio.Keying.MorseTiming.DurationMs("PARIS PARIS", 20));
    }

}

/// <summary>IC-7300 simulato (CI-V, indirizzo 0x94, controller 0xE0) per provare Hamlib attraverso il ponte.</summary>
sealed class CivSimulator
{
    readonly MemoryPortTransport _t;
    Thread? _th;
    volatile bool _stop;
    public volatile int Mode = 0x01;
    public long FreqHz { get => Interlocked.Read(ref _freq); set => Interlocked.Exchange(ref _freq, value); }
    long _freq = 14_000_000;
    public volatile bool Ptt;
    /// <summary>Codice del filtro 1A 03 (BCD): 0–9 = 50–500 Hz a passi di 50, 10–40 = 600–3600 Hz a passi di 100.</summary>
    public volatile int FilterCode = 40;
    public int FilterHz => FilterCode < 10 ? 50 + FilterCode * 50 : 600 + (FilterCode - 10) * 100;
    /// <summary>Filtro AM: codice 0–49 = 200–10000 Hz a passi di 200 (29 = 6 kHz, 49 = 10 kHz).</summary>
    public volatile int AmFilterCode = 29;
    /// <summary>Uscita USB: false = audio, true = IF 12 kHz (voce 1A 05 0059), e quante volte è stata comandata.</summary>
    public volatile bool UsbIf; public volatile int UsbSets; public volatile bool UsbLocked, UsbMute;
    public List<byte> Seen { get; } = new();
    public CivSimulator(MemoryPortTransport t) { _t = t; }

    public void Start() { _th = new Thread(Run) { IsBackground = true }; _th.Start(); }
    public void Stop() { _stop = true; _th?.Join(1000); }

    void Reply(params byte[] body)
    {
        var f = new List<byte> { 0xFE, 0xFE, 0xE0, 0x94 }; f.AddRange(body); f.Add(0xFD);
        _t.Write(f.ToArray(), 0, f.Count);
    }

    static byte[] Bcd(long hz)
    {
        var b = new byte[5];
        for (int i = 0; i < 5; i++) { int lo = (int)(hz % 10); hz /= 10; int hi = (int)(hz % 10); hz /= 10; b[i] = (byte)(hi << 4 | lo); }
        return b;
    }

    static long FromBcd(IReadOnlyList<byte> d, int off)
    {
        long v = 0, mul = 1;
        for (int i = 0; i < 5; i++) { v += (d[off + i] & 0x0F) * mul; mul *= 10; v += (d[off + i] >> 4) * mul; mul *= 10; }
        return v;
    }

    void Run()
    {
        var frame = new List<byte>();
        var buf = new byte[256];
        while (!_stop)
        {
            int n;
            try { n = _t.Read(buf, 0, buf.Length, 20); } catch { return; }
            for (int i = 0; i < n; i++)
            {
                frame.Add(buf[i]);
                if (buf[i] != 0xFD) continue;
                var f = frame.ToList(); frame.Clear();
                int s = f.IndexOf(0xFE);
                if (s < 0 || f.Count < s + 6 || f[s + 1] != 0xFE || f[s + 2] != 0x94) continue;
                Handle(f.Skip(s + 4).Take(f.Count - s - 5).ToList());
            }
        }
    }

    void Handle(List<byte> c)
    {
        lock (Seen) Seen.Add(c[0]);
        switch (c[0])
        {
            case 0x03: Reply(new byte[] { 0x03 }.Concat(Bcd(FreqHz)).ToArray()); break;
            case 0x04: Reply(0x04, (byte)Mode, 0x01); break;
            case 0x05 when c.Count >= 6: case 0x00 when c.Count >= 6: FreqHz = FromBcd(c, 1); Reply(0xFB); break;
            case 0x06 when c.Count >= 2: case 0x01 when c.Count >= 2: Mode = c[1]; Reply(0xFB); break;
            case 0x07: Reply(0xFB); break;
            case 0x0F when c.Count == 1: Reply(0x0F, 0x00); break;
            case 0x19: Reply(0x19, 0x00, 0x94); break;
            case 0x1C when c.Count >= 2 && c[1] == 0x00:
                if (c.Count >= 3) { Ptt = c[2] != 0; Reply(0xFB); } else Reply(0x1C, 0x00, (byte)(Ptt ? 1 : 0));
                break;
            case 0x1A when c.Count >= 4 && c[1] == 0x05 && c[2] == 0x00 && c[3] == 0x59:
                if (UsbMute) break;
                if (c.Count >= 5) { UsbSets++; if (!UsbLocked) UsbIf = c[4] == 1; Reply(0xFB); } else Reply(0x1A, 0x05, 0x00, 0x59, (byte)(UsbIf ? 1 : 0));
                break;
            case 0x1A when c.Count >= 2 && c[1] == 0x03:
                if (Mode == 0x02) { if (c.Count >= 3) { AmFilterCode = (c[2] >> 4) * 10 + (c[2] & 15); Reply(0xFB); } else Reply(0x1A, 0x03, (byte)(AmFilterCode / 10 << 4 | AmFilterCode % 10)); }
                else if (c.Count >= 3) { FilterCode = (c[2] >> 4) * 10 + (c[2] & 15); Reply(0xFB); } else Reply(0x1A, 0x03, (byte)(FilterCode / 10 << 4 | FilterCode % 10));
                break;
            case 0x1A when c.Count >= 2 && c[1] == 0x06:
                if (c.Count >= 3) Reply(0xFB); else Reply(0x1A, 0x06, 0x00, 0x00);
                break;
            case 0x25 when c.Count == 2: Reply(new byte[] { 0x25, c[1] }.Concat(Bcd(FreqHz)).ToArray()); break;
            case 0x25 when c.Count >= 7: if (c[1] == 0x00) FreqHz = FromBcd(c, 2); Reply(0xFB); break;
            case 0x26 when c.Count == 2: Reply(0x26, c[1], (byte)Mode, 0x00, 0x01); break;
            case 0x26 when c.Count >= 3: if (c[1] == 0x00) Mode = c[2]; Reply(0xFB); break;
            default: Reply(0xFA); break;
        }
    }
}

