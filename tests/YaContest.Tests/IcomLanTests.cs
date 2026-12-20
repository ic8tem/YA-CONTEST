// YA-CONTEST — GPL-3.0-or-later
// Prove di IcomLanTransport contro una radio Icom finta in processo (server UDP su 127.0.0.1, porte scelte dal
// sistema) che implementa il lato radio della stessa sequenza (are-you-there, login, token, capacità, conninfo,
// status, flusso CI-V) e risponde a "leggi frequenza" e "leggi modo". Il lato radio è scritto qui da capo,
// indipendentemente dal codice del trasporto, seguendo wfview (src/radio/icomserver.cpp).
#pragma warning disable xUnit1031 // attese bloccanti con tempo massimo volute
using System.Buffers.Binary;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit;
using YaContest.Radio.Icom;
using YaContest.Radio.Ports;

namespace YaContest.Tests;

[Collection("RadioInRete")]
public class IcomLanTests
{
    static readonly byte[] ReadFreq = { 0xFE, 0xFE, 0x98, 0xE0, 0x03, 0xFD };
    static readonly byte[] FreqReply = { 0xFE, 0xFE, 0xE0, 0x98, 0x03, 0x00, 0x50, 0x02, 0x14, 0x00, 0xFD };   // 14.025.000 Hz
    static readonly byte[] ReadMode = { 0xFE, 0xFE, 0x98, 0xE0, 0x04, 0xFD };
    static readonly byte[] ModeReply = { 0xFE, 0xFE, 0xE0, 0x98, 0x04, 0x03, 0x01, 0xFD };                     // CW, FIL1

    static IcomLanSettings Settings(FakeIcomRadio r, string? password = null) => new()
    {
        Host = "127.0.0.1", ControlPort = r.ControlPort, User = r.User, Password = password ?? r.Password,
        OpenTimeoutMs = 3000, LinkTimeoutMs = 1500, ReconnectDelayMs = 200,
    };

    static byte[] ReadExactly(IcomLanTransport t, int n, int timeoutMs = 3000)
    {
        var buf = new byte[n]; int got = 0;
        var sw = Stopwatch.StartNew();
        while (got < n && sw.ElapsedMilliseconds < timeoutMs) got += t.Read(buf, got, n - got, 100);
        Assert.True(got == n, $"ricevuti {got} byte su {n}: {BitConverter.ToString(buf, 0, got)}");
        return buf;
    }

    [Fact]
    public void Login_and_civ_round_trip()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(Settings(radio));
        var states = new List<IcomLanState>();
        t.StatusChanged += (s, _) => { lock (states) states.Add(s); };
        t.Open();
        Assert.True(t.IsOpen);
        Assert.Equal(IcomLanState.Connected, t.State);
        Assert.Equal("IC-7610", t.RadioName);
        Assert.Equal((byte)0x98, t.RadioCivAddress);
        Assert.False(t.HasControlLines);
        Assert.Equal(1, radio.LoginsOk);
        Assert.True(radio.RequestedCivPort > 0, "la richiesta del flusso deve contenere la porta CI-V locale");
        Assert.True(radio.WaitUntil(() => radio.CivOpens >= 1, 2000), "manca l'apertura del flusso CI-V");
        lock (states) Assert.Equal(new[] { IcomLanState.Connecting, IcomLanState.Connected }, states);

        t.Write(ReadFreq, 0, ReadFreq.Length);
        Assert.Equal(FreqReply, ReadExactly(t, FreqReply.Length));
        Assert.True(radio.WaitUntil(() => radio.CivFrames.Count >= 1, 1000));
        lock (radio.CivFrames) Assert.Equal(ReadFreq, radio.CivFrames[0]);
        lock (radio.Errors) Assert.Empty(radio.Errors);
    }

    [Fact]
    public void Wrong_password_gives_clear_error()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(Settings(radio, password: "sbagliata"));
        var ex = Assert.Throws<IOException>(() => t.Open());
        Assert.Contains("password", ex.Message);
        Assert.Equal(IcomLanState.Error, t.State);
        Assert.Contains("password", t.LastError);
        Assert.False(t.IsOpen);
        Assert.Equal(1, radio.Logins);
        Assert.Equal(0, radio.LoginsOk);
    }

    [Fact]
    public void Busy_radio_names_the_other_client()
    {
        using var radio = new FakeIcomRadio { BusyComputer = "SHACK-PC" };
        using var t = new IcomLanTransport(Settings(radio));
        var ex = Assert.Throws<IOException>(() => t.Open());
        Assert.Contains("SHACK-PC", ex.Message);
        Assert.Equal(0, radio.StreamRequests);
        // chi rinuncia lascia la radio pulita: rimozione del token e disconnect
        Assert.True(radio.WaitUntil(() => radio.TokenRemoved >= 1 && radio.ControlDisconnects >= 1, 2000));
    }

    [Fact]
    public void Radio_not_responding()
    {
        using var mute = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));   // riceve e non risponde
        var port = ((IPEndPoint)mute.Client.LocalEndPoint!).Port;
        using var t = new IcomLanTransport(new IcomLanSettings { Host = "127.0.0.1", ControlPort = port, User = "a", Password = "b", OpenTimeoutMs = 1000 });
        var sw = Stopwatch.StartNew();
        var ex = Assert.Throws<IOException>(() => t.Open());
        Assert.Contains("non risponde", ex.Message);
        Assert.InRange(sw.ElapsedMilliseconds, 900, 5000);
    }

    [Fact]
    public void Keepalive_then_link_loss_reconnects()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(Settings(radio));
        using var reconnecting = new ManualResetEventSlim();
        using var connectedAgain = new ManualResetEventSlim();
        t.StatusChanged += (s, _) =>
        {
            if (s == IcomLanState.Reconnecting) reconnecting.Set();
            else if (s == IcomLanState.Connected && reconnecting.IsSet) connectedAgain.Set();
        };
        t.Open();
        // il cliente risponde ai ping della radio e manda i suoi idle/ping su entrambi i flussi
        Assert.True(radio.WaitUntil(() => radio.ClientPingReplies[0] > 0 && radio.ClientPingReplies[1] > 0
                                          && radio.ClientIdles[0] > 0 && radio.ClientIdles[1] > 0 && radio.ClientPings[0] > 0, 3000),
            "keepalive mancanti");

        // oltre LinkTimeoutMs restando connesso grazie ai keepalive
        var startLogins = radio.Logins;
        Assert.False(reconnecting.Wait(2000), "con i keepalive il collegamento non deve cadere");
        Assert.Equal(IcomLanState.Connected, t.State);
        Assert.Equal(startLogins, radio.Logins);

        radio.Silent = true;                       // la radio sparisce (cavo staccato, radio spenta)
        Assert.True(reconnecting.Wait(4000), "caduta non rilevata");
        Assert.Contains("collegamento perso", t.LastError);
        // mentre è giù: Read restituisce 0, Write scarta senza eccezioni
        t.Write(ReadFreq, 0, ReadFreq.Length);
        Assert.Equal(0, t.Read(new byte[16], 0, 16, 50));
        Assert.True(t.IsOpen);

        radio.Silent = false;
        Assert.True(connectedAgain.Wait(6000), "non si è ricollegato: " + t.Status);
        Assert.Equal(1, t.Reconnects);
        Assert.True(radio.LoginsOk >= 2);
        t.Write(ReadFreq, 0, ReadFreq.Length);
        Assert.Equal(FreqReply, ReadExactly(t, FreqReply.Length));
    }

    [Fact]
    public void Close_sends_disconnect_packets()
    {
        using var radio = new FakeIcomRadio();
        var t = new IcomLanTransport(Settings(radio));
        t.Open();
        Assert.True(radio.WaitUntil(() => radio.CivOpens >= 1, 2000));
        t.Close();
        Assert.False(t.IsOpen);
        Assert.Equal(IcomLanState.Closed, t.State);
        Assert.True(radio.WaitUntil(() => radio.CivCloses >= 1 && radio.CivDisconnects >= 1 && radio.TokenRemoved >= 1 && radio.ControlDisconnects >= 1, 2000),
            $"chiusura incompleta: civClose={radio.CivCloses} civDisc={radio.CivDisconnects} token={radio.TokenRemoved} ctlDisc={radio.ControlDisconnects}");
        Assert.Throws<IOException>(() => t.Read(new byte[4], 0, 4, 10));
        t.Dispose();   // seconda chiusura: niente
    }

    [Fact]
    public void Lost_civ_packet_is_retransmitted_and_duplicates_are_dropped()
    {
        using var radio = new FakeIcomRadio();
        using var t = new IcomLanTransport(Settings(radio));
        t.Open();
        // la perdita si vede solo se il cliente ha già ricevuto almeno un pacchetto tracciato del flusso CI-V:
        // il secondo ping arriva dopo il primo idle della radio
        Assert.True(radio.WaitUntil(() => radio.ClientPingReplies[1] >= 2, 3000));
        radio.DropNextCivReplies = 1;              // la prima risposta "si perde" in rete
        t.Write(ReadFreq, 0, ReadFreq.Length);
        Assert.Equal(FreqReply, ReadExactly(t, FreqReply.Length, 3000));
        Assert.True(radio.RetransmitRequests >= 1, "il cliente doveva chiedere la ritrasmissione");

        radio.DuplicateNextCivReplies = 1;         // la risposta arriva due volte: va passata una volta sola
        t.Write(ReadFreq, 0, ReadFreq.Length);
        Assert.Equal(FreqReply, ReadExactly(t, FreqReply.Length));
        t.Write(ReadMode, 0, ReadMode.Length);
        Assert.Equal(ModeReply, ReadExactly(t, ModeReply.Length));
    }

    [Fact]
    public void Works_under_SharedPort()
    {
        using var radio = new FakeIcomRadio();
        var t = new IcomLanTransport(Settings(radio));
        using var port = new SharedPort(t);
        var got = new List<byte>();
        using var gotAll = new ManualResetEventSlim();
        port.DataReceived += d => { lock (got) { got.AddRange(d); if (got.Count >= FreqReply.Length) gotAll.Set(); } };
        port.Acquire();
        Assert.True(port.IsOpen);
        Assert.False(port.HasControlLines);
        port.Write(ReadFreq);
        Assert.True(gotAll.Wait(3000));
        lock (got) Assert.Equal(FreqReply, got.ToArray());
        port.Release();
        Assert.True(radio.WaitUntil(() => radio.ControlDisconnects >= 1, 2000));
    }
}

/// <summary>
/// Radio Icom finta: flusso di controllo e flusso CI-V su due porte UDP di 127.0.0.1. Un cliente alla volta per flusso
/// (un nuovo are-you-there lo sostituisce). Manda ping e idle ogni 100 ms come la radio vera e risponde alle richieste
/// di ritrasmissione. Silent = la radio sparisce (non riceve e non manda più niente).
/// </summary>
sealed class FakeIcomRadio : IDisposable
{
    public string User { get; init; } = "ic8tem";
    public string Password { get; init; } = "segreta!";
    public string RadioName { get; init; } = "IC-7610";
    public byte Civ { get; init; } = 0x98;
    public string? BusyComputer { get; init; }
    public volatile bool Silent;
    public volatile int DropNextCivReplies;
    public volatile int DuplicateNextCivReplies;

    public int ControlPort { get; }
    public int CivPort { get; }
    /// <summary>Porta del flusso audio (annunciata nello status, come 50003 sulla radio vera).</summary>
    public int AudioPort { get; }
    /// <summary>Frequenze audio annunciate nelle capacità (maschera, come il server di wfview: 0x8b01 = tutte).</summary>
    public ushort RxSampleMask { get; init; } = 0x8b01;
    public ushort TxSampleMask { get; init; } = 0x8b01;
    /// <summary>Ultima richiesta del flusso (conninfo 0x90) ricevuta, per controllarne i campi audio.</summary>
    public byte[]? LastStreamRequest;
    public int AudioDisconnects, AudioReadies;
    /// <summary>Pacchetti audio TX arrivati dal cliente (intestazione compresa).</summary>
    public readonly List<byte[]> AudioTxPackets = new();

    public int Logins, LoginsOk, TokenRenewals, TokenRemoved, ControlDisconnects, CivDisconnects, CivOpens, CivCloses;
    public int StreamRequests, RequestedCivPort, RetransmitRequests;
    public readonly int[] ClientPingReplies = new int[3], ClientIdles = new int[3], ClientPings = new int[3];
    public readonly List<byte[]> CivFrames = new();
    /// <summary>Controlli falliti sui pacchetti del cliente (le asserzioni nel thread della radio finiscono qui).</summary>
    public readonly List<string> Errors = new();

    sealed class Peer
    {
        public IPEndPoint? Ep;
        public uint MyId, RemoteId;
        public ushort TxSeq = 1, PingSeq, TokRx, InnerSeq;
        public readonly Dictionary<ushort, byte[]> Tx = new();
    }

    readonly UdpClient _ctl, _civ, _aud;
    readonly Peer[] _peers = { new() { MyId = 0x11110001 }, new() { MyId = 0x22220002 }, new() { MyId = 0x33330003 } };
    ushort _audioSendSeq;
    readonly Thread[] _threads;
    readonly Timer _timer;
    readonly object _gate = new();
    volatile bool _disposed;
    ushort _civInnerSeq;
    const uint Token = 0xCAFEBABE;
    static readonly byte[] Mac = { 0x00, 0x90, 0xC7, 0x12, 0x34, 0x56 };

    public FakeIcomRadio()
    {
        _ctl = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        _civ = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        _aud = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        ControlPort = ((IPEndPoint)_ctl.Client.LocalEndPoint!).Port;
        CivPort = ((IPEndPoint)_civ.Client.LocalEndPoint!).Port;
        AudioPort = ((IPEndPoint)_aud.Client.LocalEndPoint!).Port;
        _threads = new[] { new Thread(() => Loop(0)) { IsBackground = true }, new Thread(() => Loop(1)) { IsBackground = true },
                           new Thread(() => Loop(2)) { IsBackground = true } };
        foreach (var th in _threads) th.Start();
        _timer = new Timer(_ => KeepAlive(), null, 100, 100);
    }

    /// <summary>Aspetta una condizione, rivalutata a ogni pacchetto e a ogni giro dei keepalive (100 ms).</summary>
    public bool WaitUntil(Func<bool> cond, int ms)
    {
        var sw = Stopwatch.StartNew();
        lock (_gate)
        {
            while (!cond())
            {
                var left = ms - (int)sw.ElapsedMilliseconds;
                if (left <= 0) return cond();
                Monitor.Wait(_gate, left);
            }
            return true;
        }
    }

    void Changed() { lock (_gate) Monitor.PulseAll(_gate); }

    UdpClient Sock(int i) => i == 0 ? _ctl : i == 1 ? _civ : _aud;

    void Loop(int i)
    {
        var s = Sock(i);
        while (!_disposed)
        {
            byte[] r; var from = new IPEndPoint(IPAddress.Any, 0);
            try { r = s.Receive(ref from); }
            catch (SocketException) { if (_disposed) break; continue; }
            catch (ObjectDisposedException) { break; }
            if (Silent || r.Length < 0x10) continue;
            try { lock (_peers[i]) Handle(i, _peers[i], r, from); }
            catch (Exception ex) { lock (Errors) Errors.Add(ex.Message); }
            Changed();
        }
    }

    // ----------------------------------------------------------------- invio

    static byte[] Pkt(int size, ushort type, ushort seq, Peer p)
    {
        var b = new byte[size];
        W32(b, 0, (uint)size); W16(b, 4, type); W16(b, 6, seq); W32(b, 8, p.MyId); W32(b, 12, p.RemoteId);
        return b;
    }

    void Send(int i, Peer p, byte[] b) { if (p.Ep != null && !Silent) try { Sock(i).Send(b, b.Length, p.Ep); } catch { } }

    /// <summary>Pacchetto tracciato; send=false lo "perde" (resta disponibile per la ritrasmissione).</summary>
    void SendTracked(int i, Peer p, byte[] b, bool send = true)
    {
        var seq = p.TxSeq++;
        W16(b, 6, seq);
        p.Tx[seq] = b;
        if (send) Send(i, p, b);
    }

    byte[] Auth(int size, Peer p, byte reqReply, byte reqType)
    {
        var b = Pkt(size, 0, 0, p);
        BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(0x10), (uint)(size - 0x10));
        b[0x14] = reqReply; b[0x15] = reqType;
        W16(b, 0x16, p.InnerSeq);
        W16(b, 0x1a, p.TokRx);
        W32(b, 0x1c, Token);
        return b;
    }

    void KeepAlive()
    {
        if (_disposed) return;
        if (!Silent)
        {
            for (int i = 0; i < 3; i++)
            {
                var p = _peers[i];
                lock (p)
                {
                    if (p.Ep == null) continue;
                    var ping = Pkt(0x15, 0x07, p.PingSeq, p);
                    W32(ping, 0x11, (uint)Environment.TickCount);
                    Send(i, p, ping);
                    SendTracked(i, p, Pkt(0x10, 0x00, 0, p));
                }
            }
        }
        Changed();
    }

    // ----------------------------------------------------------------- ricezione

    void Handle(int i, Peer p, byte[] r, IPEndPoint from)
    {
        ushort type = U16(r, 4), seq = U16(r, 6);
        uint sentId = U32(r, 8);

        if (r.Length == 0x10)
        {
            switch (type)
            {
                case 0x03:   // are you there: nuovo cliente
                    p.Ep = from; p.RemoteId = sentId; p.TxSeq = 1; p.Tx.Clear();
                    Send(i, p, Pkt(0x10, 0x04, seq, p));
                    return;
                case 0x06:
                    p.RemoteId = sentId;
                    if (i == 2) Interlocked.Increment(ref AudioReadies);
                    Send(i, p, Pkt(0x10, 0x06, seq, p));
                    return;
                case 0x05:
                    if (i == 0) Interlocked.Increment(ref ControlDisconnects);
                    else if (i == 1) Interlocked.Increment(ref CivDisconnects);
                    else Interlocked.Increment(ref AudioDisconnects);
                    Send(i, p, Pkt(0x10, 0x00, seq, p));
                    p.Ep = null;
                    return;
                case 0x01:
                    Interlocked.Increment(ref RetransmitRequests);
                    Resend(i, p, seq);
                    return;
                case 0x00:
                    Interlocked.Increment(ref ClientIdles[i]);
                    return;
            }
            return;
        }
        if (type == 0x01)
        {
            Interlocked.Increment(ref RetransmitRequests);
            for (int o = 0x10; o + 1 < r.Length; o += 2) Resend(i, p, U16(r, o));
            return;
        }
        if (r.Length == 0x15 && type == 0x07)
        {
            if (r[0x10] == 0x00)
            {
                Interlocked.Increment(ref ClientPings[i]);
                var reply = Pkt(0x15, 0x07, seq, p);
                reply[0x10] = 0x01;
                Buffer.BlockCopy(r, 0x11, reply, 0x11, 4);
                Send(i, p, reply);
            }
            else if (seq == p.PingSeq) { p.PingSeq++; Interlocked.Increment(ref ClientPingReplies[i]); }
            return;
        }
        if (i == 0) HandleControl(p, r);
        else if (i == 1) HandleCiv(p, r);
        else if (r.Length > 0x18) lock (AudioTxPackets) AudioTxPackets.Add(r);
    }

    /// <summary>
    /// Manda audio LPCM 16 bit LE al cliente in pacchetti come quelli della radio (wfview icomserver.cpp
    /// receiveAudioData): ident 0x0080, sendseq e datalen big-endian, dati da 0x18. skip(k) = il pacchetto k si perde
    /// (resta però disponibile per la ritrasmissione), dup(k) = arriva due volte.
    /// </summary>
    public int StreamAudio(short[] pcm, int samplesPerPacket, Func<int, bool>? skip = null, Func<int, bool>? dup = null)
    {
        var p = _peers[2];
        int k = 0;
        for (int o = 0; o < pcm.Length; o += samplesPerPacket, k++)
        {
            int n = Math.Min(samplesPerPacket, pcm.Length - o);
            byte[] b;
            lock (p)
            {
                if (p.Ep == null) return k;
                b = Pkt(0x18 + 2 * n, 0x00, 0, p);
                W16(b, 0x10, 0x0080);
                BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x12), _audioSendSeq++);
                BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x16), (ushort)(2 * n));
                for (int j = 0; j < n; j++) BinaryPrimitives.WriteInt16LittleEndian(b.AsSpan(0x18 + 2 * j), pcm[o + j]);
                bool lose = skip?.Invoke(k) == true;
                SendTracked(2, p, b, send: !lose);
            }
            if (dup?.Invoke(k) == true) Send(2, p, b);
        }
        return k;
    }

    void Resend(int i, Peer p, ushort seq)
    {
        if (p.Tx.TryGetValue(seq, out var b)) Send(i, p, b);
        else Send(i, p, Pkt(0x10, 0x00, seq, p));
    }

    void HandleControl(Peer p, byte[] r)
    {
        switch (r.Length)
        {
            case 0x80:   // login
            {
                Interlocked.Increment(ref Logins);
                p.TokRx = U16(r, 0x1a);
                p.InnerSeq = U16(r, 0x16);
                bool ok = FieldEquals(r, 0x40, Passcode(User)) && FieldEquals(r, 0x50, Passcode(Password))
                          && Encoding.ASCII.GetString(r, 0x60, 16).TrimEnd('\0') == "YA-CONTEST";
                var b = Auth(0x60, p, 0x01, 0x00);
                if (ok) { Interlocked.Increment(ref LoginsOk); Encoding.ASCII.GetBytes("FTTH").CopyTo(b, 0x40); }
                else W32(b, 0x30, 0xFEFFFFFF);
                SendTracked(0, p, b);
                break;
            }
            case 0x40:   // token
            {
                p.InnerSeq = U16(r, 0x16);
                byte reqType = r[0x15];
                if (reqType == 0x02)
                {
                    SendCapabilities(p);
                    SendConnInfo(p);
                }
                else
                {
                    if (reqType == 0x05) Interlocked.Increment(ref TokenRenewals);
                    if (reqType == 0x01) Interlocked.Increment(ref TokenRemoved);
                    SendTracked(0, p, Auth(0x40, p, 0x02, reqType));
                }
                break;
            }
            case 0x90:   // richiesta del flusso
            {
                Interlocked.Increment(ref StreamRequests);
                LastStreamRequest = r.ToArray();
                RequestedCivPort = (int)BinaryPrimitives.ReadUInt32BigEndian(r.AsSpan(0x7c));
                Assert.Equal(0x8010, U16(r, 0x27));
                Assert.Equal(Mac, r.AsSpan(0x2a, 6).ToArray());
                Assert.Equal(RadioName, Encoding.ASCII.GetString(r, 0x40, 32).TrimEnd('\0'));
                Assert.True(FieldEquals(r, 0x60, Passcode(User)));
                var b = Auth(0x50, p, 0x02, 0x03);
                BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x42), (ushort)CivPort);
                BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x46), (ushort)AudioPort);
                SendTracked(0, p, b);
                break;
            }
        }
    }

    void SendCapabilities(Peer p)
    {
        var b = Auth(0x42 + 0x66, p, 0x02, 0x02);
        BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x40), 1);
        int o = 0x42;
        W16(b, o + 7, 0x8010);
        Mac.CopyTo(b, o + 0x0a);
        Encoding.ASCII.GetBytes(RadioName).CopyTo(b, o + 0x10);
        Encoding.ASCII.GetBytes("ICOM_VAUDIO").CopyTo(b, o + 0x30);
        W16(b, o + 0x50, 0x073f);
        b[o + 0x52] = Civ;
        W16(b, o + 0x53, RxSampleMask); W16(b, o + 0x55, TxSampleMask);
        BinaryPrimitives.WriteUInt32BigEndian(b.AsSpan(o + 0x5a), 115200);
        SendTracked(0, p, b);
    }

    void SendConnInfo(Peer p)
    {
        var b = Auth(0x90, p, 0x03, 0x00);
        W16(b, 0x27, 0x8010);
        Mac.CopyTo(b, 0x2a);
        Encoding.ASCII.GetBytes(RadioName).CopyTo(b, 0x40);
        if (BusyComputer != null)
        {
            W32(b, 0x60, 1);
            Encoding.ASCII.GetBytes(BusyComputer).CopyTo(b, 0x64);
            new byte[] { 192, 168, 1, 50 }.CopyTo(b, 0x84);
        }
        SendTracked(0, p, b);
    }

    void HandleCiv(Peer p, byte[] r)
    {
        if (r.Length == 0x16 && r[0x10] == 0xc0 && r[0x11] == 0x01)
        {
            if (r[0x15] == 0x04) Interlocked.Increment(ref CivOpens);
            else if (r[0x15] == 0x00) Interlocked.Increment(ref CivCloses);
            return;
        }
        if (r.Length <= 0x15 || U16(r, 0x11) + 0x15 != r.Length) return;
        Assert.Equal(0xc1, r[0x10]);
        var frame = r.AsSpan(0x15).ToArray();
        lock (CivFrames) CivFrames.Add(frame);
        byte[]? reply = null;
        if (frame.Length == 6 && frame[0] == 0xFE && frame[1] == 0xFE && frame[2] == Civ && frame[3] == 0xE0 && frame[5] == 0xFD)
        {
            if (frame[4] == 0x03) reply = new byte[] { 0xFE, 0xFE, 0xE0, Civ, 0x03, 0x00, 0x50, 0x02, 0x14, 0x00, 0xFD };
            else if (frame[4] == 0x04) reply = new byte[] { 0xFE, 0xFE, 0xE0, Civ, 0x04, 0x03, 0x01, 0xFD };
        }
        if (reply == null) return;
        var b = Pkt(0x15 + reply.Length, 0x00, 0, p);
        b[0x10] = 0xc1;
        W16(b, 0x11, (ushort)reply.Length);
        BinaryPrimitives.WriteUInt16BigEndian(b.AsSpan(0x13), _civInnerSeq++);
        reply.CopyTo(b, 0x15);
        bool drop = DropNextCivReplies > 0;
        if (drop) DropNextCivReplies--;
        SendTracked(1, p, b, send: !drop);
        if (DuplicateNextCivReplies > 0) { DuplicateNextCivReplies--; Send(1, p, b); }
    }

    // ----------------------------------------------------------------- utilità

    static bool FieldEquals(byte[] r, int o, byte[] expect)
    {
        for (int k = 0; k < 16; k++)
            if (r[o + k] != (k < expect.Length ? expect[k] : 0)) return false;
        return true;
    }

    // codifica di utente/password di RS-BA1 (wfview, icomudpbase.h), riscritta qui per controllare il trasporto
    static readonly byte[] Seq32 =
    {
        0x47,0x5d,0x4c,0x42,0x66,0x20,0x23,0x46,0x4e,0x57,0x45,0x3d,0x67,0x76,0x60,0x41,0x62,0x39,0x59,0x2d,0x68,0x7e,
        0x7c,0x65,0x7d,0x49,0x29,0x72,0x73,0x78,0x21,0x6e,0x5a,0x5e,0x4a,0x3e,0x71,0x2c,0x2a,0x54,0x3c,0x3a,0x63,0x4f,
        0x43,0x75,0x27,0x79,0x5b,0x35,0x70,0x48,0x6b,0x56,0x6f,0x34,0x32,0x6c,0x30,0x61,0x6d,0x7b,0x2f,0x4b,0x64,0x38,
        0x2b,0x2e,0x50,0x40,0x3f,0x55,0x33,0x37,0x25,0x77,0x24,0x26,0x74,0x6a,0x28,0x53,0x4d,0x69,0x22,0x5c,0x44,0x31,
        0x36,0x58,0x3b,0x7a,0x51,0x5f,0x52,
    };

    public static byte[] Passcode(string s)
    {
        var o = new byte[Math.Min(16, s.Length)];
        for (int i = 0; i < o.Length; i++)
        {
            int p = s[i] + i;
            if (p > 126) p = 32 + p % 127;
            o[i] = Seq32[p - 32];
        }
        return o;
    }

    static ushort U16(byte[] b, int o) => BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(o));
    static uint U32(byte[] b, int o) => BinaryPrimitives.ReadUInt32LittleEndian(b.AsSpan(o));
    static void W16(byte[] b, int o, ushort v) => BinaryPrimitives.WriteUInt16LittleEndian(b.AsSpan(o), v);
    static void W32(byte[] b, int o, uint v) => BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(o), v);

    public void Dispose()
    {
        _disposed = true;
        _timer.Dispose();
        _ctl.Dispose(); _civ.Dispose(); _aud.Dispose();
        foreach (var th in _threads) th.Join(1000);
    }
}
