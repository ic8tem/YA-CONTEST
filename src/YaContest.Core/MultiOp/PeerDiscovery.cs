// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.MultiOp;

/// <summary>Un master trovato in rete locale.</summary>
public sealed record DiscoveredMaster(string Station, string ContestId, string Host, int Port, string Version, bool Signed, DateTime SeenUtc)
{
    /// <summary>Quante volte la postazione principale è cambiata: fra due vale quella col numero più alto.</summary>
    public long Term { get; init; }
    /// <summary>Da quando è principale.</summary>
    public DateTime? SinceUtc { get; init; }
    /// <summary>Il programma acceso che annuncia (<see cref="PeerLinkOptions.Instance"/>).</summary>
    public string Instance { get; init; } = "";
    /// <summary>La rete di cui è principale (<see cref="PeerWord.Group"/>); null = versione vecchia, che dice solo se la parola c'è.</summary>
    public string? Group { get; init; }
    /// <summary>Nominativo del log.</summary>
    public string Call { get; init; } = "";

    /// <summary>Ha la stessa parola?</summary>
    public bool SameNetwork(string word) => Group != null ? Group == PeerWord.Group(word) : Signed == word.Length > 0;

    /// <summary>Due principali insieme: vero se questa ha la precedenza, e l'altra deve chiedere all'operatore che fare.</summary>
    public bool Beats(long term, string instance) => Term != term ? Term > term : string.CompareOrdinal(Instance, instance) > 0;
}

/// <summary>
/// Scoperta dei master in rete locale via UDP broadcast (porta 12070): il master annuncia ogni 2 secondi
/// "YACONTEST1 {json}" con nome stazione, contest e porta TCP; i client in ascolto sollevano <see cref="MasterFound"/>.
/// L'annuncio non è firmato (dice solo dove collegarsi): la sicurezza sta nel segreto del collegamento TCP.
/// </summary>
public sealed class PeerDiscovery : IDisposable
{
    public const string Magic = "YACONTEST1 ";

    sealed class Announce
    {
        public string Station { get; set; } = "";
        public string Contest { get; set; } = "";
        public int Port { get; set; }
        public string Version { get; set; } = "";
        public bool Signed { get; set; }
        public long Term { get; set; }
        public DateTime? Since { get; set; }
        public string Instance { get; set; } = "";
        public string? Group { get; set; }
        public string Call { get; set; } = "";
    }

    readonly UdpClient _udp;
    readonly bool _announcer;
    readonly Announce _ann = new();
    readonly IPEndPoint[] _targets;
    CancellationTokenSource? _cts;
    Task? _loop;

    public TimeSpan Interval { get; set; } = TimeSpan.FromSeconds(2);
    /// <summary>Porta UDP locale (utile se si è chiesto 0).</summary>
    public int LocalPort => ((IPEndPoint)_udp.Client.LocalEndPoint!).Port;

    /// <summary>Master trovato (o annuncio ripetuto): arriva da un thread di rete.</summary>
    public event Action<DiscoveredMaster>? MasterFound;

    PeerDiscovery(UdpClient udp, bool announcer, IPEndPoint[] targets) { _udp = udp; _announcer = announcer; _targets = targets; }

    /// <summary>Dati che cambiano durante l'annuncio.</summary>
    public void Update(long term, DateTime sinceUtc, string instance) { lock (_ann) { _ann.Term = term; _ann.Since = sinceUtc; _ann.Instance = instance; } }

    /// <summary>Broadcast di ogni scheda di rete accesa: 255.255.255.255 da solo Windows lo manda su una scheda soltanto (spesso quella della radio o della VPN).</summary>
    static IEnumerable<IPEndPoint> Broadcasts(int port)
    {
        var all = new HashSet<IPAddress> { IPAddress.Broadcast };
        try
        {
            foreach (var n in NetworkInterface.GetAllNetworkInterfaces().Where(n => n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback))
                foreach (var u in n.GetIPProperties().UnicastAddresses.Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork))
                    all.Add(new IPAddress(u.Address.GetAddressBytes().Zip(u.IPv4Mask.GetAddressBytes(), (a, m) => (byte)(a | ~m)).ToArray()));
        }
        catch (Exception) { /* resta quello generale */ }
        return all.Select(a => new IPEndPoint(a, port));
    }

    /// <summary>Annunciatore per il master. <paramref name="targets"/> predefinito: il broadcast di ogni scheda di rete sulla porta di scoperta.</summary>
    public static PeerDiscovery CreateAnnouncer(string station, string contestId, int tcpPort, string version = "", bool signed = false,
        int udpPort = PeerProtocol.DefaultPort, IEnumerable<IPEndPoint>? targets = null, string? group = null, string call = "")
    {
        var udp = new UdpClient(new IPEndPoint(IPAddress.Any, 0)) { EnableBroadcast = true };
        var t = targets?.ToArray() ?? Broadcasts(udpPort).ToArray();
        var d = new PeerDiscovery(udp, true, t);
        d._ann.Station = station; d._ann.Contest = contestId; d._ann.Port = tcpPort; d._ann.Version = version; d._ann.Signed = signed; d._ann.Group = group; d._ann.Call = call;
        return d;
    }

    /// <summary>Ascoltatore per i client (più istanze sullo stesso computer possono ascoltare la stessa porta).</summary>
    public static PeerDiscovery CreateListener(int udpPort = PeerProtocol.DefaultPort)
    {
        var udp = new UdpClient(AddressFamily.InterNetwork);
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, udpPort));
        return new PeerDiscovery(udp, false, Array.Empty<IPEndPoint>());
    }

    public static byte[] Encode(string station, string contestId, int tcpPort, string version, bool signed) =>
        Encode(new Announce { Station = station, Contest = contestId, Port = tcpPort, Version = version, Signed = signed });
    static byte[] Encode(Announce a) => Encoding.UTF8.GetBytes(Magic + JsonSerializer.Serialize(a, PeerJson.Options));

    /// <summary>Decodifica un annuncio; null se non è di YA-CONTEST.</summary>
    public static DiscoveredMaster? Decode(byte[] data, IPAddress from)
    {
        try
        {
            var s = Encoding.UTF8.GetString(data);
            if (!s.StartsWith(Magic, StringComparison.Ordinal)) return null;
            var a = JsonSerializer.Deserialize<Announce>(s.Substring(Magic.Length), PeerJson.Options);
            if (a == null || a.Port <= 0 || a.Port > 65535 || a.Station.Length == 0) return null;
            return new DiscoveredMaster(a.Station, a.Contest, from.ToString(), a.Port, a.Version, a.Signed, DateTime.UtcNow) { Term = a.Term, SinceUtc = a.Since, Instance = a.Instance, Group = a.Group, Call = a.Call ?? "" };
        }
        catch (Exception) { return null; }
    }

    public void Start()
    {
        if (_loop != null) return;
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;
        _loop = Task.Run(() => _announcer ? AnnounceLoopAsync(ct) : ListenLoopAsync(ct));
    }

    async Task AnnounceLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            byte[] data;
            lock (_ann) data = Encode(_ann);
            if (!PracticeLog.Active) foreach (var t in _targets)
                try { await _udp.SendAsync(data, data.Length, t).ConfigureAwait(false); } catch (Exception) { /* rete assente: si riprova */ }
            try { await Task.Delay(Interval, ct).ConfigureAwait(false); } catch (OperationCanceledException) { break; }
        }
    }

    async Task ListenLoopAsync(CancellationToken ct)
    {
        using var reg = ct.Register(() => { try { _udp.Dispose(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            UdpReceiveResult r;
            try { r = await _udp.ReceiveAsync().ConfigureAwait(false); }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) { if (ct.IsCancellationRequested) break; continue; }
            var m = Decode(r.Buffer, r.RemoteEndPoint.Address);
            if (m != null) try { MasterFound?.Invoke(m); } catch { }
        }
    }

    public void Stop()
    {
        _cts?.Cancel();
        try { _udp.Dispose(); } catch { }
        try { _loop?.Wait(2000); } catch { }
        _loop = null;
    }

    public void Dispose() { Stop(); _cts?.Dispose(); }
}
