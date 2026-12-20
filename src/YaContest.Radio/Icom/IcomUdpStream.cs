// YA-CONTEST — GPL-3.0-or-later
// Base comune dei flussi UDP del protocollo di rete Icom (controllo 50001, CI-V 50002, audio 50003): numeri di
// sequenza, pacchetti "tracciati" tenuti per le ritrasmissioni, richieste di ritrasmissione dei buchi, ping, idle,
// are-you-there / are-you-ready. Porting in C# di icomUdpBase di wfview (https://gitlab.com/eliggett/wfview, GPL-3,
// src/radio/icomudpbase.cpp), basato su "kappanhang" di HA2NON, ES1AKOS e W6EL.
//
// Thread: un thread di ricezione per flusso (Poll + Receive, niente attese attive) e un System.Threading.Timer da 50 ms
// per le scadenze periodiche. Gli invii sono serializzati da un lock; lo stato delle sequenze ha i suoi lock.
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace YaContest.Radio.Icom;

internal abstract class IcomUdpStream : IDisposable
{
    readonly Socket _sock;
    readonly object _sendLock = new();
    readonly object _txLock = new();
    readonly Dictionary<ushort, byte[]> _txBuf = new();
    readonly Queue<ushort> _txOrder = new();
    readonly RxSeqTracker _rx = new();
    readonly Stopwatch _clock = Stopwatch.StartNew();
    ushort _sendSeq = 1;
    ushort _pingSeq;
    long _lastRxMs;
    long _nextIdle, _nextPing, _nextAyt, _nextRetransmit;
    Thread? _rxThread;
    Timer? _timer;
    int _ticking;
    volatile bool _disposed;
    volatile bool _started;
    uint _myId, _remoteId;

    protected IcomUdpStream(string kind)
    {
        Kind = kind;
        _sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        if (OperatingSystem.IsWindows())
        {
            // SIO_UDP_CONNRESET = off: un ICMP "porta irraggiungibile" non deve far fallire le ricezioni successive
            try { _sock.IOControl(unchecked((int)0x9800000C), new byte[4], null); } catch { }
        }
        _sock.Bind(new IPEndPoint(IPAddress.Any, 0));
        LocalPort = ((IPEndPoint)_sock.LocalEndPoint!).Port;
    }

    public string Kind { get; }
    public int LocalPort { get; }
    public IPEndPoint? Remote { get; private set; }
    public Action<string>? Trace { get; set; }
    protected uint MyId => Volatile.Read(ref _myId);
    protected uint RemoteId { get => Volatile.Read(ref _remoteId); set => Volatile.Write(ref _remoteId, value); }
    protected long NowMs => _clock.ElapsedMilliseconds;
    /// <summary>Millisecondi dall'ultimo pacchetto ricevuto (dall'avvio se non è arrivato niente).</summary>
    public long MsSinceLastRx => NowMs - Volatile.Read(ref _lastRxMs);
    public bool HeardFromRemote { get; private set; }

    /// <summary>Invia "are you there" ogni 500 ms finché non arriva "I am here".</summary>
    protected volatile bool AreYouThereActive;
    /// <summary>Ping ogni 500 ms e idle ogni 100 ms (l'idle riparte a ogni pacchetto tracciato inviato).</summary>
    protected volatile bool KeepAliveActive;

    public long PacketsSent;
    public long RetransmitsServed;
    public long RetransmitRequestsSent;

    /// <summary>Collega il socket alla radio e avvia ricezione e timer.</summary>
    public void Start(IPEndPoint remote)
    {
        if (_started) throw new InvalidOperationException("flusso già avviato");
        _sock.Connect(remote);
        Remote = remote;
        // come wfview: id = ultimi due byte dell'IP locale + porta locale
        uint id = 0;
        if (_sock.LocalEndPoint is IPEndPoint le)
        {
            var b = le.Address.GetAddressBytes();
            if (b.Length == 4) id = (uint)b[2] << 24 | (uint)b[3] << 16;
            id |= (uint)(le.Port & 0xffff);
        }
        Volatile.Write(ref _myId, id);
        Volatile.Write(ref _lastRxMs, NowMs);
        _started = true;
        _rxThread = new Thread(RxLoop) { IsBackground = true, Name = "YaContest Icom LAN " + Kind };
        _rxThread.Start();
        _timer = new Timer(Tick, null, 0, 50);
        OnStarted();
    }

    protected virtual void OnStarted() { }

    // ---------------------------------------------------------------- invio

    protected void SendRaw(byte[] p)
    {
        if (_disposed || !_started) return;
        lock (_sendLock)
        {
            try { _sock.Send(p); }
            catch (Exception ex) when (ex is SocketException or ObjectDisposedException) { Trace?.Invoke($"{Kind}: invio non riuscito ({ex.Message})"); }
        }
    }

    /// <summary>Pacchetto con numero di sequenza: tenuto in memoria perché la radio può chiederne la ritrasmissione.</summary>
    protected ushort SendTracked(byte[] p)
    {
        ushort seq;
        lock (_txLock)
        {
            seq = _sendSeq++;
            IcomPkt.SetSeq(p, seq);
            if (seq == 0) { _txBuf.Clear(); _txOrder.Clear(); }
            if (_txBuf.ContainsKey(seq)) _txBuf[seq] = p;
            else
            {
                _txBuf.Add(seq, p);
                _txOrder.Enqueue(seq);
                while (_txOrder.Count > IcomPkt.BufSize) _txBuf.Remove(_txOrder.Dequeue());
            }
            _nextIdle = NowMs + IcomPkt.IdlePeriodMs;
        }
        SendRaw(p);
        Interlocked.Increment(ref PacketsSent);
        return seq;
    }

    protected void SendControl(ushort type, ushort seq) => SendRaw(IcomPkt.New(IcomPkt.ControlSize, type, seq, MyId, RemoteId));

    void SendIdle() => SendTracked(IcomPkt.New(IcomPkt.ControlSize, IcomPkt.TypeData, 0, MyId, RemoteId));

    void SendPing()
    {
        var p = IcomPkt.New(IcomPkt.PingSize, IcomPkt.TypePing, Volatile.Read(ref _pingSeq), MyId, RemoteId);
        p[0x10] = 0x00;
        IcomPkt.W32(p, 0x11, (uint)DateTime.Now.TimeOfDay.TotalMilliseconds);
        SendRaw(p);
    }

    /// <summary>Pacchetto 0x05: la radio libera subito questo flusso.</summary>
    public void SendDisconnect() => SendControl(IcomPkt.TypeDisconnect, 0);

    // ---------------------------------------------------------------- ricezione

    void RxLoop()
    {
        var buf = new byte[65536];
        while (!_disposed)
        {
            int n;
            try
            {
                if (!_sock.Poll(250_000, SelectMode.SelectRead)) continue;
                n = _sock.Receive(buf);
            }
            catch (SocketException) { if (_disposed) break; continue; }   // ICMP irraggiungibile ecc.: si continua
            catch (ObjectDisposedException) { break; }
            if (n < IcomPkt.ControlSize) continue;
            var r = new byte[n];
            Buffer.BlockCopy(buf, 0, r, 0, n);
            try { OnDatagram(r); }
            catch (Exception ex) { Trace?.Invoke($"{Kind}: pacchetto non gestito ({ex.Message}): {IcomPkt.Hex(r)}"); }
        }
    }

    void OnDatagram(byte[] r)
    {
        Volatile.Write(ref _lastRxMs, NowMs);
        HeardFromRemote = true;
        var type = IcomPkt.Type(r);
        var len = r.Length;

        if (len == IcomPkt.ControlSize && type == IcomPkt.TypeIAmHere)
        {
            RemoteId = IcomPkt.SentId(r);
            AreYouThereActive = false;
            SendControl(IcomPkt.TypeAreYouReady, 1);   // are you ready (non tracciato)
        }
        else if (len == IcomPkt.PingSize && type == IcomPkt.TypePing)
        {
            if (r[0x10] == 0x00)
            {
                // ping della radio: si risponde con lo stesso seq e lo stesso tempo
                var p = IcomPkt.New(IcomPkt.PingSize, IcomPkt.TypePing, IcomPkt.Seq(r), MyId, RemoteId);
                p[0x10] = 0x01;
                Buffer.BlockCopy(r, 0x11, p, 0x11, 4);
                SendRaw(p);
            }
            else if (r[0x10] == 0x01)
            {
                var s = Volatile.Read(ref _pingSeq);
                if (IcomPkt.Seq(r) == s) Volatile.Write(ref _pingSeq, (ushort)(s + 1));
            }
            return;
        }

        bool duplicate = false;
        if (type == IcomPkt.TypeRetransmit)
        {
            if (len == IcomPkt.ControlSize) Retransmit(IcomPkt.Seq(r));
            else for (int i = 0x10; i + 1 < len; i += 2) Retransmit(IcomPkt.U16(r, i));
            return;
        }
        if (type == IcomPkt.TypeData && IcomPkt.Seq(r) != 0)
        {
            lock (_rx) duplicate = _rx.Add(IcomPkt.Seq(r));
        }
        OnPacket(r, duplicate);
    }

    void Retransmit(ushort seq)
    {
        byte[]? p;
        lock (_txLock) _txBuf.TryGetValue(seq, out p);
        if (p != null)
        {
            SendRaw(p);
            Interlocked.Increment(ref RetransmitsServed);
            Trace?.Invoke($"{Kind}: ritrasmesso il pacchetto {seq:X4}");
        }
        else SendControl(IcomPkt.TypeData, seq);   // non più in memoria: un idle con quel seq chiude il buco
    }

    /// <summary>Pacchetto ricevuto (ping, ritrasmissioni e I-am-here sono già gestiti qui). duplicate = già ricevuto (ritrasmissione).</summary>
    protected abstract void OnPacket(byte[] r, bool duplicate);

    // ---------------------------------------------------------------- scadenze

    void Tick(object? _)
    {
        if (_disposed || Interlocked.Exchange(ref _ticking, 1) == 1) return;
        try
        {
            var now = NowMs;
            if (AreYouThereActive && now >= _nextAyt)
            {
                _nextAyt = now + IcomPkt.AreYouTherePeriodMs;
                SendControl(IcomPkt.TypeAreYouThere, 0);
            }
            if (KeepAliveActive)
            {
                if (now >= _nextPing) { _nextPing = now + IcomPkt.PingPeriodMs; SendPing(); }
                bool idleDue;
                lock (_txLock) idleDue = now >= _nextIdle;
                if (idleDue) SendIdle();
            }
            if (now >= _nextRetransmit)
            {
                _nextRetransmit = now + IcomPkt.RetransmitPeriodMs;
                List<ushort>? miss;
                lock (_rx) miss = _rx.TakeMissingToRequest();
                if (miss != null) SendRetransmitRequest(miss);
            }
            OnTick(now);
        }
        catch (Exception ex) { Trace?.Invoke($"{Kind}: {ex.Message}"); }
        finally { Volatile.Write(ref _ticking, 0); }
    }

    void SendRetransmitRequest(List<ushort> miss)
    {
        Interlocked.Increment(ref RetransmitRequestsSent);
        if (miss.Count == 1)
        {
            SendControl(IcomPkt.TypeRetransmit, miss[0]);
            return;
        }
        // come wfview: ogni seq mancante ripetuto due volte dopo l'intestazione
        var p = new byte[IcomPkt.ControlSize + miss.Count * 4];
        IcomPkt.W32(p, 0, (uint)p.Length); IcomPkt.W16(p, 4, IcomPkt.TypeRetransmit);
        IcomPkt.W32(p, 8, MyId); IcomPkt.W32(p, 12, RemoteId);
        for (int i = 0; i < miss.Count; i++)
        {
            IcomPkt.W16(p, 0x10 + i * 4, miss[i]);
            IcomPkt.W16(p, 0x12 + i * 4, miss[i]);
        }
        SendRaw(p);
    }

    protected virtual void OnTick(long now) { }

    public virtual void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        AreYouThereActive = false; KeepAliveActive = false;
        try { _timer?.Dispose(); } catch { }
        try { _sock.Dispose(); } catch { }
        var t = _rxThread;
        if (t != null && t != Thread.CurrentThread) t.Join(1000);
    }

    /// <summary>Sequenze ricevute: scarta i doppioni e annota i buchi da chiedere di nuovo (fino a 4 volte ciascuno).</summary>
    internal sealed class RxSeqTracker
    {
        readonly HashSet<ushort> _seen = new();
        readonly Queue<ushort> _order = new();
        readonly Dictionary<ushort, int> _missing = new();
        bool _have;
        ushort _highest;

        public int MissingCount => _missing.Count;

        /// <summary>true se il seq era già stato ricevuto.</summary>
        public bool Add(ushort seq)
        {
            if (!_have) { Reset(seq); return false; }
            if (_seen.Contains(seq)) return true;
            int d = (short)(ushort)(seq - _highest);
            if (d > 0)
            {
                if (d > IcomPkt.MaxMissing) { Reset(seq); return false; }   // salto enorme: l'altro capo è ripartito
                for (ushort f = (ushort)(_highest + 1); f != seq; f++)
                    if (!_seen.Contains(f) && !_missing.ContainsKey(f)) _missing.Add(f, 0);
                _highest = seq;
            }
            else if (!_missing.ContainsKey(seq) && d < -IcomPkt.MaxMissing) { Reset(seq); return false; }
            _missing.Remove(seq);
            Remember(seq);
            return false;
        }

        void Reset(ushort seq)
        {
            _seen.Clear(); _order.Clear(); _missing.Clear();
            _have = true; _highest = seq;
            Remember(seq);
        }

        void Remember(ushort seq)
        {
            _seen.Add(seq); _order.Enqueue(seq);
            while (_order.Count > IcomPkt.BufSize) _seen.Remove(_order.Dequeue());
        }

        public List<ushort>? TakeMissingToRequest()
        {
            if (_missing.Count == 0) return null;
            if (_missing.Count > IcomPkt.MaxMissing) { _missing.Clear(); _have = false; _seen.Clear(); _order.Clear(); return null; }
            var list = new List<ushort>();
            foreach (var k in _missing.Keys.ToList())
            {
                if (_missing[k] >= 4) { _missing.Remove(k); continue; }
                _missing[k]++;
                list.Add(k);
            }
            return list.Count == 0 ? null : list;
        }
    }
}
