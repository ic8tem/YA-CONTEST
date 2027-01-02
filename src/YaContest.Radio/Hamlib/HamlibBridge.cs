// YA-CONTEST — GPL-3.0-or-later
// Ponte TCP locale tra Hamlib e una SharedPort. Hamlib riceve come percorso "127.0.0.1:<porta>" e lo tratta come
// RIG_PORT_NETWORK (src/rig.c e src/rotator.c: un percorso "host:porta" diventa una porta di rete): così la COM resta
// aperta da YA-CONTEST, che continua a usare DTR/RTS per PTT, CW e FSK, mentre Hamlib parla CI-V/CAT attraverso il ponte.
// In Hamlib il PTT va impostato su RIG (CAT) o NONE, mai DTR/RTS: le linee sono di YA-CONTEST.
//
// TCP e UDP sulla stessa porta: Hamlib 4.5.x per le radio Icom con un percorso di rete apre un socket UDP invece che
// TCP (src/rig.c, "Icom rig UDP network enabled"; nelle versioni successive quel ramo è disattivato e si usa TCP) e
// legge un byte alla volta: con UDP ogni read() consuma un datagramma intero, quindi verso Hamlib si manda un
// datagramma per byte (verificato con rigctl 4.5.5 e strace). I datagrammi da Hamlib contengono frame interi.
using System.Net;
using System.Net.Sockets;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Hamlib;

public sealed class HamlibBridge : IDisposable
{
    readonly SharedPort _port;
    readonly TcpListener _listener;
    UdpClient? _udp;
    volatile IPEndPoint? _udpPeer;
    Thread? _udpThread;
    readonly object _clientLock = new();
    TcpClient? _client;
    NetworkStream? _stream;
    Thread? _acceptThread;
    volatile bool _running;

    public HamlibBridge(SharedPort port)
    {
        _port = port;
        _listener = new TcpListener(IPAddress.Loopback, 0);
    }

    /// <summary>Porta TCP locale scelta dal sistema (valida dopo <see cref="Start"/>).</summary>
    public int TcpPort { get; private set; }
    /// <summary>Percorso da dare a Hamlib (rig_pathname / rot_pathname).</summary>
    public string HamlibPathname => "127.0.0.1:" + TcpPort.ToString(System.Globalization.CultureInfo.InvariantCulture);
    public bool ClientConnected { get { lock (_clientLock) return _client?.Connected == true || _udpPeer != null; } }
    public long BytesToPort => Interlocked.Read(ref _toPort);
    public long BytesToClient => Interlocked.Read(ref _toClient);
    long _toPort, _toClient;
    public Action<string>? Trace { get; set; }

    public void Start()
    {
        if (_running) return;
        // stessa porta per TCP e UDP: si ritenta finché il numero scelto per il TCP è libero anche in UDP
        for (int attempt = 0; ; attempt++)
        {
            _listener.Start(1);
            TcpPort = ((IPEndPoint)_listener.LocalEndpoint).Port;
            try { _udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, TcpPort)); break; }
            catch (SocketException) when (attempt < 20) { _listener.Stop(); }
        }
        _running = true;
        _udpThread = new Thread(UdpLoop) { IsBackground = true, Name = "YaContest ponte Hamlib UDP " + _port.Name };
        _udpThread.Start();
        _port.DataReceived += OnPortData;
        _acceptThread = new Thread(AcceptLoop) { IsBackground = true, Name = "YaContest ponte Hamlib " + _port.Name };
        _acceptThread.Start();
        Trace?.Invoke($"ponte Hamlib su {HamlibPathname} per {_port.Name}");
    }

    void AcceptLoop()
    {
        while (_running)
        {
            TcpClient c;
            try { c = _listener.AcceptTcpClient(); }
            catch { break; }
            var ep = c.Client.RemoteEndPoint as IPEndPoint;
            if (ep == null || !IPAddress.IsLoopback(ep.Address)) { Trace?.Invoke("ponte: rifiutato " + ep); c.Dispose(); continue; }
            c.NoDelay = true;
            lock (_clientLock)
            {
                // un solo cliente: Hamlib che si ricollega sostituisce il collegamento precedente
                try { _client?.Dispose(); } catch { }
                _client = c; _stream = c.GetStream();
            }
            Trace?.Invoke("ponte: Hamlib collegato da " + ep);
            var t = new Thread(() => PumpFromClient(c)) { IsBackground = true, Name = "YaContest ponte Hamlib TX" };
            t.Start();
        }
    }

    void PumpFromClient(TcpClient c)
    {
        var buf = new byte[4096];
        try
        {
            var s = c.GetStream();
            while (_running)
            {
                int n = s.Read(buf, 0, buf.Length);
                if (n <= 0) break;
                var chunk = new byte[n];
                Buffer.BlockCopy(buf, 0, chunk, 0, n);
                Interlocked.Add(ref _toPort, n);
                _port.Write(chunk);
            }
        }
        catch (Exception ex) { if (_running) Trace?.Invoke("ponte: " + ex.Message); }
        lock (_clientLock)
        {
            if (_client == c) { _client = null; _stream = null; }
        }
        try { c.Dispose(); } catch { }
        Trace?.Invoke("ponte: Hamlib scollegato");
    }

    void UdpLoop()
    {
        var u = _udp!;
        while (_running)
        {
            try
            {
                var from = new IPEndPoint(IPAddress.Any, 0);
                var d = u.Receive(ref from);
                if (!IPAddress.IsLoopback(from.Address)) continue;
                if (!from.Equals(_udpPeer)) { _udpPeer = from; Trace?.Invoke("ponte: Hamlib collegato in UDP da " + from); }
                Interlocked.Add(ref _toPort, d.Length);
                _port.Write(d);
            }
            catch (SocketException) { if (!_running) break; }   // ICMP "porta irraggiungibile" su Windows: si continua
            catch (ObjectDisposedException) { break; }
            catch (IOException ex) { Trace?.Invoke("ponte: " + ex.Message); }   // porta caduta: Hamlib non ha risposta e la radio si ricollega
        }
    }

    void OnPortData(byte[] data)
    {
        var peer = _udpPeer;
        if (peer != null)
        {
            var one = new byte[1];
            foreach (var b in data)
            {
                one[0] = b;
                try { _udp?.Send(one, 1, peer); } catch { }
            }
            Interlocked.Add(ref _toClient, data.Length);
        }
        // anche i dati non richiesti (CI-V transceive, AI di Kenwood/Yaesu) vanno a Hamlib, che li gestisce o li scarta
        NetworkStream? s;
        lock (_clientLock) s = _stream;
        if (s == null) return;
        try { s.Write(data, 0, data.Length); Interlocked.Add(ref _toClient, data.Length); }
        catch (Exception ex) { Trace?.Invoke("ponte: invio a Hamlib non riuscito: " + ex.Message); }
    }

    public void Dispose()
    {
        if (!_running) return;
        _running = false;
        _port.DataReceived -= OnPortData;
        try { _listener.Stop(); } catch { }
        try { _udp?.Dispose(); } catch { }
        lock (_clientLock) { try { _client?.Dispose(); } catch { } _client = null; _stream = null; }
    }
}
