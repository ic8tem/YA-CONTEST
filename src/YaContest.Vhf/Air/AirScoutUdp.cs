// YA-CONTEST — GPL-3.0-or-later
// Dialogo UDP con AirScout di DL2ALF (porta 9872, server "AS"), formato dei messaggi in stile Win-Test:
//   TIPO: "MITTENTE" "DESTINATARIO" "DATI"<byte finale>
// Il byte finale è la somma dei byte precedenti | 0x80 (AirScout lo toglie senza controllarlo).
// Richiesta:  ASSETPATH: "KST" "AS" "1440000,MYCALL,MYLOC,DXCALL,DXLOC"   (banda = MHz × 10000)
// Risposta (broadcast): ASNEAREST: "AS" "KST" "yyyy-MM-dd HH:mm:ssZ,MYCALL,MYLOC,DXCALL,DXLOC,N,volo,cat,km,potenziale,minuti,..."
// Il server di AirScout va attivato nelle sue opzioni (Server_Activate). Solo il formato del protocollo è preso da AirScout.
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YaContest.Vhf.Air;

public sealed record AsPlane(string Flight, string Category, double DistKm, int Potential, double Minutes);
public sealed record AsNearest(DateTime TimeUtc, string MyCall, string MyLoc, string DxCall, string DxLoc, List<AsPlane> Planes);

public static class AirScoutProtocol
{
    public const int Port = 9872;

    /// <summary>Banda nel formato di AirScout (MHz × 10000) dal nome di banda del programma.</summary>
    public static long BandCode(string band) => band switch
    {
        "6" => 500000, "4" => 700000, "2" => 1440000, "70cm" => 4320000, "23cm" => 12960000,
        "13cm" => 23200000, "9cm" => 34000000, "6cm" => 57600000, "3cm" => 103680000, "1.2cm" => 240480000,
        _ => 1440000,
    };

    public static byte[] Build(string type, string from, string to, string data)
    {
        var body = Encoding.ASCII.GetBytes($"{type}: \"{from}\" \"{to}\" \"{data}\"");
        int sum = 0; foreach (var b in body) sum += b;
        var r = new byte[body.Length + 1];
        body.CopyTo(r, 0); r[^1] = (byte)((sum & 0x7F) | 0x80);
        return r;
    }

    public static byte[] SetPath(string client, string band, string myCall, string myLoc, string dxCall, string dxLoc) =>
        Build("ASSETPATH", client, "AS", $"{BandCode(band)},{myCall.ToUpperInvariant()},{myLoc.ToUpperInvariant()},{dxCall.ToUpperInvariant()},{dxLoc.ToUpperInvariant()}");

    public static byte[] ShowPath(string client, string band, string myCall, string myLoc, string dxCall, string dxLoc) =>
        Build("ASSHOWPATH", client, "AS", $"{BandCode(band)},{myCall.ToUpperInvariant()},{myLoc.ToUpperInvariant()},{dxCall.ToUpperInvariant()},{dxLoc.ToUpperInvariant()}");

    /// <summary>Legge una risposta ASNEAREST destinata a <paramref name="client"/>; null se è un altro messaggio.</summary>
    public static AsNearest? ParseNearest(byte[] msg, string client = "KST")
    {
        if (msg.Length < 12) return null;
        var s = Encoding.ASCII.GetString(msg, 0, msg[^1] >= 0x80 ? msg.Length - 1 : msg.Length);
        var colon = s.IndexOf(':');
        if (colon < 0 || !s[..colon].Trim().Equals("ASNEAREST", StringComparison.OrdinalIgnoreCase)) return null;
        var q = s[(colon + 1)..].Split('"');
        // q: [" ", AS, " ", KST, " ", dati, ...]
        if (q.Length < 6 || !q[1].Trim().Equals("AS", StringComparison.OrdinalIgnoreCase) || !q[3].Trim().Equals(client, StringComparison.OrdinalIgnoreCase)) return null;
        var f = q[5].Split(',').Select(x => x.Trim()).ToArray();
        if (f.Length < 6) return null;
        DateTime.TryParse(f[0].Replace("Z", ""), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t);
        var n = int.TryParse(f[5], out var nn) ? nn : 0;
        var planes = new List<AsPlane>();
        for (int i = 0; i < n && 6 + i * 5 + 4 < f.Length; i++)
        {
            int b = 6 + i * 5;
            double P(int k) => double.TryParse(f[b + k], NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;
            planes.Add(new AsPlane(f[b], f[b + 1], P(2), (int)P(3), P(4)));
        }
        return new AsNearest(t, f[1], f[2], f[3], f[4], planes);
    }
}

/// <summary>Client UDP: manda ASSETPATH ad AirScout e ascolta le risposte ASNEAREST (broadcast sulla stessa porta).</summary>
public sealed class AirScoutClient : IDisposable
{
    readonly UdpClient _rx;
    readonly UdpClient _tx = new();
    readonly IPEndPoint _server;
    readonly string _client;
    readonly CancellationTokenSource _cts = new();
    public event Action<AsNearest>? Nearest;
    public DateTime LastAnswerUtc { get; private set; }

    public AirScoutClient(string host = "127.0.0.1", int port = AirScoutProtocol.Port, string client = "KST")
    {
        _client = client;
        _server = new IPEndPoint(IPAddress.TryParse(host, out var ip) ? ip : IPAddress.Loopback, port);
        _rx = new UdpClient { ExclusiveAddressUse = false };
        _rx.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        _rx.Client.Bind(new IPEndPoint(IPAddress.Any, port));
        _ = Loop();
    }

    async Task Loop()
    {
        while (!_cts.IsCancellationRequested)
        {
            try
            {
                var r = await _rx.ReceiveAsync(_cts.Token);
                var n = AirScoutProtocol.ParseNearest(r.Buffer, _client);
                if (n != null) { LastAnswerUtc = DateTime.UtcNow; Nearest?.Invoke(n); }
            }
            catch (OperationCanceledException) { return; }
            catch { await Task.Delay(200); }
        }
    }

    public void AskPath(string band, string myCall, string myLoc, string dxCall, string dxLoc)
    {
        var b = AirScoutProtocol.SetPath(_client, band, myCall, myLoc, dxCall, dxLoc);
        try { _tx.Send(b, b.Length, _server); } catch { }
    }

    public void ShowPath(string band, string myCall, string myLoc, string dxCall, string dxLoc)
    {
        var b = AirScoutProtocol.ShowPath(_client, band, myCall, myLoc, dxCall, dxLoc);
        try { _tx.Send(b, b.Length, _server); } catch { }
    }

    public void Dispose() { _cts.Cancel(); _rx.Dispose(); _tx.Dispose(); }
}
