// YA-CONTEST — GPL-3.0-or-later
// Prove dei comandi agli amplificatori SPE Expert, Elecraft KPA500 / KPA1500 e Power Genius XL: pacchetti e stringhe
// presi dagli esempi dei documenti ufficiali, simulatori in memoria (MemoryPortTransport) o su TCP locale, comandi al
// byte, somma di controllo, guasti, ricollegamento.
#pragma warning disable xUnit1031 // prove con thread e porte simulate: le attese bloccanti con tempo massimo sono volute
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Radio;
using YaContest.Radio.Amplifier;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

public class AmplifierTests
{
    static bool WaitFor(Func<bool> cond, int ms = 4000)
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < ms) { if (cond()) return true; Thread.Sleep(10); }
        return cond();
    }

    static (SharedPort Port, MemoryPortTransport Far) MemPort(string name)
    {
        var (a, b) = MemoryPortTransport.CreatePair(name);
        b.Open();
        return (new SharedPort(a), b);
    }

    // ================================================================== SPE Expert

    /// <summary>Esempio di stato del documento SPE (pag. 8): 67 caratteri, somma 0x25 0x0D.</summary>
    const string SpeDocExample = ",20K,S,R,x,1,00,1a,0r,L,0000, 0.00, 0.00, 0.0, 0.0, 33,  0,  0,N,N,";

    [Fact]
    public void Spe_CommandBytes_AsInTheGuide()
    {
        Assert.Equal(new byte[] { 0x55, 0x55, 0x55, 0x01, 0x0D, 0x0D }, SpeExpertProtocol.Command(SpeExpertProtocol.Operate));
        Assert.Equal(new byte[] { 0x55, 0x55, 0x55, 0x01, 0x90, 0x90 }, SpeExpertProtocol.Command(SpeExpertProtocol.Status));
        Assert.Equal(new byte[] { 0x55, 0x55, 0x55, 0x02, 0x10, 0x1C, 0x2C }, SpeExpertProtocol.Command(0x10, 0x1C)); // somma su più byte (1K-FA)
    }

    [Fact]
    public void Spe_DocExample_ChecksumAndParse()
    {
        Assert.Equal(67, SpeDocExample.Length);
        var frame = SpeExpertProtocol.StatusFrame(SpeDocExample);
        Assert.Equal(75, frame.Length);
        Assert.Equal(new byte[] { 0xAA, 0xAA, 0xAA, 0x43 }, frame[..4]);
        Assert.Equal(0x25, frame[71]);   // '%' come nell'esempio del documento
        Assert.Equal(0x0D, frame[72]);
        Assert.Equal(new byte[] { 13, 10 }, frame[73..]);

        var buf = new List<byte> { 0x00, 0x13 };   // rumore prima del sincronismo
        buf.AddRange(frame);
        var f = SpeExpertProtocol.TryExtract(buf);
        Assert.NotNull(f);
        Assert.True(f!.Value.ChecksumOk);
        var s = SpeExpertProtocol.ParseStatus(Encoding.ASCII.GetString(f.Value.Data))!;
        Assert.Equal("Expert 2K-FA", s.Model);
        Assert.False(s.Operate); Assert.False(s.Transmitting);
        Assert.Equal("160", s.Band); Assert.Equal(0, s.BandIndex);
        Assert.Equal("1", s.TxAntenna); Assert.Equal('a', s.AtuState);
        Assert.Equal('L', s.PowerLevel);
        Assert.Equal(0, s.ForwardW); Assert.Null(s.Swr);
        Assert.Equal(33, s.TemperatureC);
        Assert.Equal("", s.Fault); Assert.Equal("", s.Warning);
    }

    [Fact]
    public void Spe_ChecksumError_IsDetected_AndAckFrameParsed()
    {
        var frame = SpeExpertProtocol.StatusFrame(SpeDocExample);
        frame[20] ^= 0x01;
        var buf = new List<byte>(frame);
        var f = SpeExpertProtocol.TryExtract(buf);
        Assert.NotNull(f); Assert.False(f!.Value.ChecksumOk);

        var ack = new List<byte> { 0xAA, 0xAA, 0xAA, 0x01, 0x0D, 0x0D };
        var a = SpeExpertProtocol.TryExtract(ack);
        Assert.True(a!.Value.ChecksumOk);
        Assert.Equal(new byte[] { 0x0D }, a.Value.Data);

        var partial = new List<byte> { 0xAA, 0xAA, 0xAA, 0x43, (byte)',' };
        Assert.Null(SpeExpertProtocol.TryExtract(partial));
        Assert.Equal(5, partial.Count);   // resta in attesa del resto
    }

    [Fact]
    public void Spe_TransmitStatus_FaultAndWarningInItalian()
    {
        var s = SpeExpertProtocol.ParseStatus(SpeCsv("13K", 'O', 'T', 5, "2b", 'H', 1250, 1.10, 1.50, 48.0, 30.5, 45, 0, 0, 'O', 'S'))!;
        Assert.Equal("Expert 1.3K-FA", s.Model);
        Assert.True(s.Operate); Assert.True(s.Transmitting);
        Assert.Equal("20", s.Band);
        Assert.Equal(1250, s.ForwardW); Assert.Equal(1.5, s.Swr); Assert.Equal(1.1, s.SwrAtu);
        Assert.Equal(50.0, s.ReflectedW);   // 1250 * (0.5/2.5)^2
        Assert.Equal(48.0, s.VoltageV); Assert.Equal(30.5, s.CurrentA);
        Assert.Equal('S', s.FaultCode); Assert.Equal("ROS oltre i limiti", s.Fault);
        Assert.Equal("surriscaldamento", s.Warning);
        Assert.Equal('b', s.AtuState);

        var f = SpeExpertProtocol.ParseStatus(SpeCsv("20K", 'S', 'R', 0, "1a", 'L', 0, 0, 0, 0, 0, 104, 95, 60, 'N', 'H'), fahrenheit: true)!;
        Assert.Equal(40, f.TemperatureUpperC);
        Assert.Equal(40, f.TemperatureC);
        Assert.Equal("temperatura eccessiva", f.Fault);
    }

    static string SpeCsv(string id, char so, char rt, int band, string ant, char lvl, int w, double swrAtu, double swrAnt,
        double v, double a, int tu, int tl, int tc, char warn, char alarm)
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        return string.Format(ci, ",{0},{1},{2},x,1,{3:00},{4},0r,{5},{6:0000},{7,5:0.00},{8,5:0.00},{9,4:0.0},{10,4:0.0},{11,3},{12,3},{13,3},{14},{15},",
            id, so, rt, band, ant, lvl, w, swrAtu, swrAnt, v, a, tu, tl, tc, warn, alarm);
    }

    /// <summary>Expert finto: risponde allo stato e ai tasti, tiene operate, banda e livello di potenza.</summary>
    sealed class SpeSim : IDisposable
    {
        readonly MemoryPortTransport _t;
        readonly Thread _th;
        volatile bool _stop;
        public volatile bool Silent;
        public volatile bool CorruptNext;
        public bool Operate; public int Band; public char Level = 'L'; public char Alarm = 'N';
        public ConcurrentQueue<byte[]> Received { get; } = new();
        public int StatusRequests;

        public SpeSim(MemoryPortTransport t) { _t = t; _th = new Thread(Run) { IsBackground = true }; _th.Start(); }

        void Run()
        {
            var buf = new List<byte>(); var rd = new byte[256];
            while (!_stop)
            {
                int n; try { n = _t.Read(rd, 0, rd.Length, 20); } catch { return; }
                for (int i = 0; i < n; i++) buf.Add(rd[i]);
                while (true)
                {
                    int s = -1;
                    for (int i = 0; i + 2 < buf.Count; i++) if (buf[i] == 0x55 && buf[i + 1] == 0x55 && buf[i + 2] == 0x55) { s = i; break; }
                    if (s < 0 || buf.Count < s + 4) break;
                    int cnt = buf[s + 3];
                    if (buf.Count < s + 5 + cnt) break;
                    var pkt = buf.GetRange(s, 5 + cnt).ToArray();
                    buf.RemoveRange(0, s + 5 + cnt);
                    Received.Enqueue(pkt);
                    if (!Silent) Answer(pkt[4]);
                }
            }
        }

        void Answer(byte cmd)
        {
            byte[] reply;
            if (cmd == SpeExpertProtocol.Status)
            {
                Interlocked.Increment(ref StatusRequests);
                reply = SpeExpertProtocol.StatusFrame(SpeCsv("20K", Operate ? 'O' : 'S', 'R', Band, "1a", Level, 0, 0, 0, 0, 0, 30, 28, 27, 'N', Alarm));
                if (CorruptNext) { CorruptNext = false; reply[10] ^= 0x20; }
            }
            else
            {
                if (cmd == SpeExpertProtocol.Operate) Operate = !Operate;
                else if (cmd == SpeExpertProtocol.BandUp) Band = Math.Min(10, Band + 1);
                else if (cmd == SpeExpertProtocol.BandDown) Band = Math.Max(0, Band - 1);
                else if (cmd == SpeExpertProtocol.Power) Level = Level == 'L' ? 'M' : Level == 'M' ? 'H' : 'L';
                reply = new byte[] { 0xAA, 0xAA, 0xAA, 0x01, cmd, cmd };
            }
            try { _t.Write(reply, 0, reply.Length); } catch { }
        }

        public byte[][] Keys() => Received.Where(p => p[4] != SpeExpertProtocol.Status).ToArray();
        public void Dispose() { _stop = true; _th.Join(1000); }
    }

    static readonly SpeExpertSettings FastSpe = new() { PollMs = 30, ReplyTimeoutMs = 200, MaxMissedReplies = 2, ReconnectDelayMs = 150 };

    [Fact]
    public void Spe_Live_OperateBandPower_ExactBytes()
    {
        var (port, far) = MemPort("SPE");
        using var sim = new SpeSim(far);
        using var amp = new SpeExpertAmplifier(port, FastSpe, releasePortOnDispose: false);
        var seen = new ConcurrentQueue<SpeExpertStatus>();
        amp.StatusChanged += s => seen.Enqueue(s);
        Assert.True(amp.OpenAsync().Wait(3000));
        Assert.Equal(DeviceStatus.Connected, amp.Connection);
        Assert.Equal("Expert 2K-FA", amp.Current.Model);

        Assert.True(amp.Operate().Wait(3000));
        Assert.True(amp.Current.Operate);
        Assert.Contains(sim.Keys(), k => k.SequenceEqual(new byte[] { 0x55, 0x55, 0x55, 0x01, 0x0D, 0x0D }));
        // già in operate: nessun altro tasto
        int keys = sim.Keys().Length;
        Assert.True(amp.Operate().Wait(3000));
        Assert.Equal(keys, sim.Keys().Length);

        Assert.True(amp.SetBand("20m").Wait(5000));
        Assert.Equal("20", amp.Current.Band);
        Assert.Equal(5, sim.Keys().Count(k => k[4] == SpeExpertProtocol.BandUp));
        Assert.True(amp.SetBandKhz(7025).Wait(5000));
        Assert.Equal("40", amp.Current.Band);
        Assert.Equal(2, sim.Keys().Count(k => k[4] == SpeExpertProtocol.BandDown));

        Assert.True(amp.SetPowerLevel('H').Wait(3000));
        Assert.Equal('H', amp.Current.PowerLevel);

        Assert.True(amp.Standby().Wait(3000));
        Assert.False(amp.Current.Operate);
        Assert.True(seen.Count >= 4);

        var ex = Assert.ThrowsAny<AggregateException>(() => amp.ResetFault().Wait(1000));
        Assert.IsType<NotSupportedException>(ex.InnerException);
        amp.Close();
        port.Dispose();
    }

    [Fact]
    public void Spe_Live_FaultEvent_ChecksumErrorsSkipped_AndReconnect()
    {
        var (port, far) = MemPort("SPE2");
        using var sim = new SpeSim(far);
        using var amp = new SpeExpertAmplifier(port, FastSpe, releasePortOnDispose: false);
        var faults = new ConcurrentQueue<string>();
        var conn = new ConcurrentQueue<DeviceStatus>();
        amp.Fault += f => faults.Enqueue(f);
        amp.ConnectionChanged += (s, _) => conn.Enqueue(s);
        Assert.True(amp.OpenAsync().Wait(3000));

        sim.CorruptNext = true;
        Assert.True(WaitFor(() => amp.ChecksumErrors >= 1));
        Assert.Equal(DeviceStatus.Connected, amp.Connection);

        sim.Alarm = 'D';
        Assert.True(WaitFor(() => faults.Contains("pilotaggio eccessivo in ingresso")));
        Assert.Equal('D', amp.Current.FaultCode);

        sim.Silent = true;
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Error));
        Assert.Contains("non risponde", amp.LastError);
        sim.Silent = false;
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Connected));
        Assert.Contains(DeviceStatus.Error, conn);
        amp.Close();
        Assert.Equal(DeviceStatus.Disconnected, amp.Connection);
        port.Dispose();
    }

    // ================================================================== Elecraft (simulatore comune)

    /// <summary>KPA finto: comandi "^XX…;" separati da ';', risponde ai GET con il dizionario Values.</summary>
    sealed class KpaSim : IDisposable
    {
        readonly Func<byte[], int, int> _read; readonly Action<byte[]> _write;
        readonly Thread _th;
        volatile bool _stop;
        public volatile bool Silent;
        public ConcurrentDictionary<string, string> Values { get; } = new();
        public ConcurrentQueue<string> Commands { get; } = new();
        /// <summary>Elaborazione dei SET (comando senza ';').</summary>
        public Action<KpaSim, string>? OnSet;

        public KpaSim(Func<byte[], int, int> read, Action<byte[]> write)
        {
            _read = read; _write = write;
            _th = new Thread(Run) { IsBackground = true }; _th.Start();
        }

        void Run()
        {
            var sb = new StringBuilder(); var rd = new byte[256];
            while (!_stop)
            {
                int n; try { n = _read(rd, 20); } catch { return; }
                for (int i = 0; i < n; i++)
                {
                    char c = (char)rd[i];
                    if (c != ';') { sb.Append(c); continue; }
                    var cmd = sb.ToString(); sb.Clear();
                    Commands.Enqueue(cmd + ";");
                    if (Silent) continue;
                    string? reply = null;
                    if (cmd.Length == 0) reply = ";";
                    else if (Values.TryGetValue(cmd.ToUpperInvariant(), out var v)) reply = cmd.ToUpperInvariant() + v + ";";
                    else OnSet?.Invoke(this, cmd);
                    if (reply != null) try { _write(Encoding.ASCII.GetBytes(reply)); } catch { }
                }
            }
        }

        public void Dispose() { _stop = true; _th.Join(1000); }
    }

    static KpaSim KpaOnMemory(MemoryPortTransport far) => new((b, ms) => far.Read(b, 0, b.Length, ms), d => far.Write(d, 0, d.Length));

    // ================================================================== Elecraft KPA500

    [Fact]
    public void Kpa500_Strings_AsInTheProgrammersReference()
    {
        Assert.Equal("^BN05;", ElecraftKpa500Protocol.SetBand(5));
        Assert.Equal("^OS1;", ElecraftKpa500Protocol.SetOperate(true));
        Assert.Equal("^OS0;", ElecraftKpa500Protocol.SetOperate(false));
        Assert.Equal("^FLC;", ElecraftKpa500Protocol.ClearFault);
        Assert.Equal((500.0, (double?)1.5), ElecraftKpa500Protocol.ParseWs("^WS500 015;")!.Value);
        Assert.Equal((0.0, (double?)null), ElecraftKpa500Protocol.ParseWs("^WS000 000;")!.Value);
        Assert.Equal((53.5, 12.3), ElecraftKpa500Protocol.ParseVi("^VI535 123;")!.Value);
        Assert.Equal(45, ElecraftKpa500Protocol.ParseInt("^TM045;", "^TM"));
        Assert.Null(ElecraftKpa500Protocol.ParseWs("^TM045;"));
        Assert.Equal("", ElecraftKpa500Protocol.FaultItalian(0));
        Assert.StartsWith("HI TEMP", ElecraftKpa500Protocol.FaultItalian(4));
        Assert.StartsWith("REFL HI", ElecraftKpa500Protocol.FaultItalian(9));
        Assert.Contains("sconosciuto", ElecraftKpa500Protocol.FaultItalian(77));
        Assert.Equal(5, ElecraftKpa500Protocol.BandIndexOf("14025"));
        Assert.Equal(10, ElecraftKpa500Protocol.BandIndexOf("6m"));
        Assert.Equal(-1, ElecraftKpa500Protocol.BandIndexOf("2"));
    }

    static void Kpa500Defaults(KpaSim sim)
    {
        sim.Values["^OS"] = "0"; sim.Values["^BN"] = "03"; sim.Values["^WS"] = "000 000"; sim.Values["^TM"] = "032";
        sim.Values["^VI"] = "535 000"; sim.Values["^FL"] = "00"; sim.Values["^RVM"] = "01.54"; sim.Values["^SN"] = "01234";
        sim.OnSet = (s, cmd) =>
        {
            var c = cmd.ToUpperInvariant();
            if (c.StartsWith("^OS")) s.Values["^OS"] = c[3..];
            else if (c.StartsWith("^BN")) s.Values["^BN"] = c[3..];
            else if (c == "^FLC") s.Values["^FL"] = "00";
        };
    }

    static readonly ElecraftKpa500Settings Fast500 = new() { PollMs = 30, ReplyTimeoutMs = 200, MaxMissedReplies = 2, ReconnectDelayMs = 150 };

    [Fact]
    public void Kpa500_Live_StatusCommandsFaultAndReconnect()
    {
        var (port, far) = MemPort("KPA500");
        using var sim = KpaOnMemory(far);
        Kpa500Defaults(sim);
        using var amp = new ElecraftKpa500Amplifier(port, Fast500, releasePortOnDispose: false);
        var faults = new ConcurrentQueue<string>();
        amp.Fault += f => faults.Enqueue(f);
        Assert.True(amp.OpenAsync().Wait(3000));
        Assert.Equal("40", amp.Current.Band);
        Assert.Equal(32, amp.Current.TemperatureC);
        Assert.Equal(53.5, amp.Current.VoltageV);
        Assert.Equal("01.54", amp.Current.Firmware);
        Assert.Equal("01234", amp.Current.Serial);
        Assert.False(amp.Current.Operate);
        Assert.Contains(";", sim.Commands);   // comando nullo all'apertura

        Assert.True(amp.Operate().Wait(3000));
        Assert.Contains("^OS1;", sim.Commands);
        Assert.True(amp.Current.Operate);
        Assert.True(amp.SetBand("20").Wait(3000));
        Assert.Contains("^BN05;", sim.Commands);
        Assert.Equal("20", amp.Current.Band);

        sim.Values["^WS"] = "500 015"; sim.Values["^VI"] = "512 145";
        Assert.True(WaitFor(() => amp.Current.Transmitting && amp.Current.ForwardW == 500));
        Assert.Equal(1.5, amp.Current.Swr);
        Assert.Equal(20.0, amp.Current.ReflectedW);   // 500 * 0.2^2
        Assert.Equal(14.5, amp.Current.CurrentA);

        sim.Values["^FL"] = "09";
        Assert.True(WaitFor(() => amp.Current.FaultCode == 9));
        Assert.True(WaitFor(() => faults.Any(f => f.StartsWith("REFL HI"))));
        Assert.True(amp.ResetFault().Wait(3000));
        Assert.Contains("^FLC;", sim.Commands);
        Assert.Equal("", amp.Current.Fault);

        sim.Silent = true;
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Error));
        int said = 0; amp.StatusChanged += _ => Interlocked.Increment(ref said);
        sim.Silent = false;
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Connected));
        Assert.True(WaitFor(() => Volatile.Read(ref said) > 0));   // stato ridetto anche se è uguale a prima: se no la barra resta «non collegato»
        amp.Close();
        port.Dispose();
    }

    // ================================================================== Elecraft KPA1500

    [Fact]
    public void Kpa1500_Strings_AsInTheProgrammingReference()
    {
        Assert.Equal((1204.0, (double?)1.4), ElecraftKpa1500Protocol.ParseWs("^WS1204 014;")!.Value);
        Assert.Equal((51.3, 61.0), ElecraftKpa1500Protocol.ParseVi("^VI513 061;")!.Value);
        Assert.Equal(0xC1, ElecraftKpa1500Protocol.ParseFault("^FLC1;"));
        Assert.Equal(0x40, ElecraftKpa1500Protocol.ParseFault("^FL40;"));
        Assert.Equal(0, ElecraftKpa1500Protocol.ParseFault("^FL00;"));
        Assert.Contains("temperatura", ElecraftKpa1500Protocol.FaultItalian(0x40));
        Assert.Contains("ROS altissimo", ElecraftKpa1500Protocol.FaultItalian(0x91));
        Assert.Equal("^FR14025;", ElecraftKpa1500Protocol.SetFrequencyKhz(14025));
        Assert.Equal("^FR01830;", ElecraftKpa1500Protocol.SetFrequencyKhz(1830.4));
        Assert.Equal("^BN10;", ElecraftKpa1500Protocol.SetBand(10));
        Assert.Equal("^AN2;", ElecraftKpa1500Protocol.SelectAntenna(2));
        Assert.Equal("^AN15;", ElecraftKpa1500Protocol.SelectAntenna(15));
        Assert.Equal(";;;^ON1;", ElecraftKpa1500Protocol.WakeAndPowerOn);
    }

    /// <summary>Server TCP finto (una connessione alla volta) che passa i byte a un KpaSim.</summary>
    sealed class TcpKpaServer : IDisposable
    {
        readonly TcpListener _l = new(IPAddress.Loopback, 0);
        readonly Thread _th;
        volatile bool _stop;
        volatile NetworkStream? _ns;
        volatile TcpClient? _c;
        public int Port { get; }
        public int Accepted;
        public KpaSim Sim { get; }

        public TcpKpaServer()
        {
            _l.Start(); Port = ((IPEndPoint)_l.LocalEndpoint).Port;
            Sim = new KpaSim(Read, d => _ns?.Write(d, 0, d.Length));
            _th = new Thread(Accept) { IsBackground = true }; _th.Start();
        }

        int Read(byte[] b, int ms)
        {
            var c = _c; var ns = _ns;
            if (c == null || ns == null) { Thread.Sleep(ms); return 0; }
            try
            {
                if (!c.Client.Poll(ms * 1000, SelectMode.SelectRead)) return 0;
                int n = ns.Read(b, 0, b.Length);
                if (n == 0) { DropClient(); }
                return n;
            }
            catch { DropClient(); return 0; }
        }

        void Accept()
        {
            while (!_stop)
            {
                try
                {
                    var c = _l.AcceptTcpClient();
                    DropClient();
                    _c = c; _ns = c.GetStream(); Interlocked.Increment(ref Accepted);
                }
                catch { if (_stop) return; }
            }
        }

        public void DropClient() { var c = _c; _c = null; _ns = null; try { c?.Close(); } catch { } }
        public void Dispose() { _stop = true; DropClient(); _l.Stop(); Sim.Dispose(); _th.Join(1000); }
    }

    [Fact]
    public void Kpa1500_OverTcp_StatusFaultFrequencyAndReconnectAfterDrop()
    {
        using var srv = new TcpKpaServer();
        var sim = srv.Sim;
        sim.Values["^OS"] = "1"; sim.Values["^BN"] = "05"; sim.Values["^WS"] = "1204 014"; sim.Values["^PWR"] = "0030";
        sim.Values["^TM"] = "041"; sim.Values["^VI"] = "513 061"; sim.Values["^FL"] = "00"; sim.Values["^PWI"] = "0045";
        sim.Values["^TP"] = "0"; sim.Values["^RVM"] = "03.02"; sim.Values["^SN"] = "00022";
        sim.OnSet = (s, cmd) =>
        {
            var c = cmd.ToUpperInvariant();
            if (c.StartsWith("^OS")) s.Values["^OS"] = c[3..];
            else if (c.StartsWith("^FR")) s.Values["^BN"] = int.Parse(c[3..]) < 8000 ? "03" : "05";
            else if (c == "^FLC") s.Values["^FL"] = "00";
        };
        var settings = new ElecraftKpa1500Settings { PollMs = 50, ReplyTimeoutMs = 1000, MaxMissedReplies = 3, ReconnectDelayMs = 150 };
        var port = new SharedPort(new TcpPortTransport("127.0.0.1", srv.Port));
        using var amp = new ElecraftKpa1500Amplifier(port, settings, releasePortOnDispose: false);
        var faults = new ConcurrentQueue<string>();
        amp.Fault += f => faults.Enqueue(f);
        Assert.True(amp.OpenAsync().Wait(4000));
        var s0 = amp.Current;
        Assert.True(s0.Operate); Assert.Equal("20", s0.Band);
        Assert.Equal(1204, s0.ForwardW); Assert.Equal(1.4, s0.Swr); Assert.Equal(30, s0.ReflectedW);
        Assert.Equal(51.3, s0.VoltageV); Assert.Equal(61, s0.CurrentA); Assert.Equal(41, s0.TemperatureC);
        Assert.Equal(45, s0.InputW); Assert.Equal("03.02", s0.Firmware); Assert.Equal("00022", s0.Serial);

        Assert.True(amp.SetBandKhz(7025).Wait(3000));
        Assert.Contains("^FR07025;", sim.Commands);
        Assert.Equal("40", amp.Current.Band);

        sim.Values["^FL"] = "C1"; sim.Values["^OS"] = "0";
        Assert.True(WaitFor(() => amp.Current.FaultCode == 0xC1));
        Assert.True(WaitFor(() => faults.Any(f => f.Contains("accordo dell'ATU"))));
        Assert.True(WaitFor(() => !amp.Current.Operate));   // allarme e STBY arrivano in letture diverse dello stesso giro
        Assert.True(amp.ResetFault().Wait(3000));
        Assert.Contains("^FLC;", sim.Commands);
        Assert.Equal(0, amp.Current.FaultCode);

        // l'amplificatore chiude il collegamento: ci si ricollega da soli
        int before = srv.Accepted;
        srv.DropClient();
        Assert.True(WaitFor(() => srv.Accepted > before, 6000));
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Connected, 6000));
        Assert.True(amp.Operate().Wait(3000));
        Assert.Contains("^OS1;", sim.Commands);
        amp.Close();
        port.Dispose();
    }

    // ================================================================== Power Genius XL

    [Fact]
    public void Pgxl_LinesAndConversions()
    {
        Assert.Equal("C1|status\n", PowerGeniusProtocol.Command(1, "status"));
        Assert.Equal("C7|operate=1\r", PowerGeniusProtocol.Command(7, PowerGeniusProtocol.SetOperate(true), "\r"));
        Assert.Equal((12, 0u, "state=IDLE"), PowerGeniusProtocol.ParseReply("R12|0|state=IDLE")!.Value);
        Assert.Equal((0, 0u, "state=STANDBY bandA=20 meffa=OFF"), PowerGeniusProtocol.ParseReply("R0|state=STANDBY bandA=20 meffa=OFF")!.Value); // esempio del documento
        Assert.Equal(0x50000015u, PowerGeniusProtocol.ParseReply("R3|50000015|unknown command")!.Value.Result);
        Assert.Null(PowerGeniusProtocol.ParseReply("S0|state=REBOOT"));
        Assert.Equal(0, PowerGeniusProtocol.DbmToWatts(30));
        Assert.Equal(1000, PowerGeniusProtocol.DbmToWatts(60));
        Assert.Equal(1.22, PowerGeniusProtocol.ReturnLossToSwr(-20));
        Assert.Null(PowerGeniusProtocol.ReturnLossToSwr(-60));

        var s = PowerGeniusProtocol.Apply(new PowerGeniusStatus(),
            "state=TRANSMIT_A bandA=20 bandB=40 fwd=60 peakfwd=60.2 swr=-20 temp=42 vdd=50.1 id=38.5 vac=230 fanmode=CONTEST meffa=OFF unkey=0");
        Assert.True(s.Operate); Assert.True(s.Transmitting);
        Assert.Equal("20", s.Band); Assert.Equal("40", s.BandB);
        Assert.Equal(1000, s.ForwardW); Assert.Equal(1.22, s.Swr); Assert.Equal(10, s.ReflectedW);
        Assert.Equal(42, s.TemperatureC); Assert.Equal(50.1, s.VoltageV); Assert.Equal(38.5, s.CurrentA);
        Assert.Equal("CONTEST", s.FanMode); Assert.Equal("", s.Fault);

        var f = PowerGeniusProtocol.Apply(s, "state=STANDBY meffa=SWR unkey=1 fwd=30 swr=-60");
        Assert.False(f.Operate); Assert.False(f.Transmitting);
        Assert.Equal("SWR", f.FaultCode); Assert.Equal("protezione per ROS alto", f.Fault);
        Assert.Equal(0, f.ForwardW); Assert.Null(f.Swr);
        var u = PowerGeniusProtocol.Apply(f, "meffa=OFF unkey=1");
        Assert.Equal("UNKEY", u.FaultCode);
        Assert.Equal("", PowerGeniusProtocol.Apply(u, "unkey=0").Fault);
    }

    /// <summary>PGXL finto su TCP: banner, "status", "operate=0|1"; tiene i comandi ricevuti.</summary>
    sealed class PgxlServer : IDisposable
    {
        readonly TcpListener _l = new(IPAddress.Loopback, 0);
        readonly Thread _th;
        volatile bool _stop;
        volatile TcpClient? _c;
        public int Port { get; }
        public int Accepted;
        public string Banner = "V3.9.9";
        public volatile string State = "STANDBY";
        public volatile string Meffa = "OFF";
        public ConcurrentQueue<string> Lines { get; } = new();

        public PgxlServer()
        {
            _l.Start(); Port = ((IPEndPoint)_l.LocalEndpoint).Port;
            _th = new Thread(Run) { IsBackground = true }; _th.Start();
        }

        void Run()
        {
            while (!_stop)
            {
                TcpClient c;
                try { c = _l.AcceptTcpClient(); } catch { return; }
                _c = c; Interlocked.Increment(ref Accepted);
                var t = new Thread(() => Serve(c)) { IsBackground = true }; t.Start();
            }
        }

        void Serve(TcpClient c)
        {
            try
            {
                var ns = c.GetStream();
                void Send(string s) { var b = Encoding.ASCII.GetBytes(s + "\r\n"); ns.Write(b, 0, b.Length); }
                Send(Banner);
                var sb = new StringBuilder(); var buf = new byte[512];
                while (!_stop)
                {
                    int n = ns.Read(buf, 0, buf.Length);
                    if (n == 0) return;
                    foreach (char ch in Encoding.ASCII.GetString(buf, 0, n))
                    {
                        if (ch != '\n' && ch != '\r') { sb.Append(ch); continue; }
                        if (sb.Length == 0) continue;
                        var line = sb.ToString(); sb.Clear();
                        Lines.Enqueue(line);
                        int p = line.IndexOf('|');
                        string seq = line[1..p], cmd = line[(p + 1)..];
                        if (cmd == "status")
                            Send($"R{seq}|0|state={State} bandA=15 bandB=0 fwd=30 swr=-60 temp=31 vdd=0 id=0 vac=231 fanmode=STANDARD meffa={Meffa} unkey=0");
                        else if (cmd.StartsWith("operate="))
                        {
                            State = cmd.EndsWith("1") ? "IDLE" : "STANDBY";
                            Send($"R{seq}|0|");
                            Send($"S0|state={State}");
                        }
                        else Send($"R{seq}|50000015|Command not found");
                    }
                }
            }
            catch { }
        }

        public void DropClient() { try { _c?.Close(); } catch { } }
        public void Dispose() { _stop = true; DropClient(); _l.Stop(); _th.Join(1000); }
    }

    static readonly PowerGeniusSettings FastPgxl = new() { PollMs = 40, ReplyTimeoutMs = 400, MaxMissedReplies = 2, ReconnectDelayMs = 150, BannerTimeoutMs = 500 };

    [Fact]
    public void Pgxl_OverTcp_StatusOperateErrorsFaultAndReconnect()
    {
        using var srv = new PgxlServer();
        var port = new SharedPort(new TcpPortTransport("127.0.0.1", srv.Port));
        using var amp = new PowerGeniusAmplifier(port, FastPgxl, releasePortOnDispose: false);
        var faults = new ConcurrentQueue<string>();
        amp.Fault += f => faults.Enqueue(f);
        Assert.True(amp.OpenAsync().Wait(4000));
        Assert.Equal("3.9.9", amp.Current.Firmware);
        Assert.Equal("15", amp.Current.Band);
        Assert.Equal(31, amp.Current.TemperatureC);
        Assert.False(amp.Current.Operate);
        Assert.Matches(@"^C\d+\|status$", srv.Lines.First());

        Assert.True(amp.Operate().Wait(3000));
        Assert.Contains(srv.Lines, l => l.EndsWith("|operate=1"));
        Assert.True(amp.Current.Operate);
        Assert.Equal("IDLE", amp.Current.State);

        var ex = Assert.ThrowsAny<AggregateException>(() => amp.Command("bogus").Wait(3000));
        Assert.Contains("0x50000015", ex.InnerException!.Message);
        Assert.Equal(DeviceStatus.Connected, amp.Connection);
        Assert.IsType<NotSupportedException>(Assert.ThrowsAny<AggregateException>(() => amp.SetBand("20").Wait(1000)).InnerException);

        srv.Meffa = "TEMP";
        Assert.True(WaitFor(() => faults.Contains("protezione per temperatura")));

        int before = srv.Accepted;
        srv.DropClient();
        Assert.True(WaitFor(() => srv.Accepted > before, 6000));
        Assert.True(WaitFor(() => amp.Connection == DeviceStatus.Connected, 6000));
        Assert.True(amp.Standby().Wait(3000));
        Assert.False(amp.Current.Operate);
        amp.Close();
        port.Dispose();
    }

    [Fact]
    public void Pgxl_AuthBanner_IsRefusedWithItalianMessage()
    {
        using var srv = new PgxlServer { Banner = "V3.9.9 AUTH" };
        var port = new SharedPort(new TcpPortTransport("127.0.0.1", srv.Port));
        using var amp = new PowerGeniusAmplifier(port, FastPgxl, releasePortOnDispose: false);
        var t = amp.OpenAsync();
        var ex = Assert.ThrowsAny<AggregateException>(() => t.Wait(4000));
        Assert.Contains("autenticazione", ex.InnerException!.Message);
        amp.Close();
        port.Dispose();
    }
}
