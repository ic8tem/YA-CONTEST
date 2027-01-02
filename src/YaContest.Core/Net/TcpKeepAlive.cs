// YA-CONTEST — GPL-3.0-or-later
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace YaContest.Core.Net;

/// <summary>Il sistema controlla da solo se dall'altra parte c'è ancora qualcuno: dopo un minuto di silenzio, poi ogni 10 secondi.</summary>
public static class TcpKeepAlive
{
    public static void Set(Socket s, int afterSec = 60, int everySec = 10)
    {
        try
        {
            s.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
            s.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveTime, afterSec);
            s.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveInterval, everySec);
        }
        catch (SocketException)
        {
            // Windows 7 e 8 non conoscono quelle due opzioni: la strada vecchia
            if (!OperatingSystem.IsWindows()) return;
            var v = new byte[12];
            BitConverter.GetBytes(1).CopyTo(v, 0); BitConverter.GetBytes(afterSec * 1000).CopyTo(v, 4); BitConverter.GetBytes(everySec * 1000).CopyTo(v, 8);
            try { s.IOControl(IOControlCode.KeepAliveValues, v, null); } catch (SocketException) { /* resta la riga vuota */ }
        }
    }
}

/// <summary>Gli indirizzi di questo PC.</summary>
public static class LocalAddresses
{
    static HashSet<IPAddress> _all = new();
    static DateTime _readUtc;

    public static bool IsThisPc(IPAddress a)
    {
        if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4();
        if (IPAddress.IsLoopback(a)) return true;
        if (DateTime.UtcNow - _readUtc > TimeSpan.FromSeconds(30))   // schede di rete e VPN si accendono e si spengono
        {
            try { _all = NetworkInterface.GetAllNetworkInterfaces().SelectMany(n => n.GetIPProperties().UnicastAddresses).Select(u => u.Address).ToHashSet(); }
            catch (NetworkInformationException) { }
            _readUtc = DateTime.UtcNow;
        }
        return _all.Contains(a);
    }
}
