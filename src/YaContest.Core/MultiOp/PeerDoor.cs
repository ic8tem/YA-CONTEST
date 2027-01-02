// YA-CONTEST — GPL-3.0-or-later
// La porta aperta verso internet: chi è di casa e chi no, e quanti tentativi si ascoltano (come RequestGuard di IP-DESK-CTRL).
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace YaContest.Core.MultiOp;

/// <summary>Un indirizzo è della rete di casa (o di una VPN) o viene da internet?</summary>
public static class PeerPlace
{
    static readonly string[] HomeNames = { ".local", ".lan", ".home", ".internal", ".box", ".localdomain", ".home.arpa" };

    public static bool IsLocal(IPAddress a)
    {
        if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4();
        if (IPAddress.IsLoopback(a)) return true;
        var b = a.GetAddressBytes();
        if (b.Length == 16) return a.IsIPv6LinkLocal || (b[0] & 0xFE) == 0xFC;
        return b[0] == 10 || b[0] == 192 && b[1] == 168 || b[0] == 172 && b[1] is >= 16 and < 32 || b[0] == 169 && b[1] == 254
            || b[0] == 100 && b[1] is >= 64 and < 128                 // Tailscale e simili
            || b[0] is 25 or 44 && OwnNets().Contains(b[0]);          // Hamachi e HamNet: solo se anche questo PC ci sta
    }

    static HashSet<byte> OwnNets()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces().Where(n => n.OperationalStatus == OperationalStatus.Up).SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Where(u => u.Address.AddressFamily == AddressFamily.InterNetwork).Select(u => u.Address.GetAddressBytes()[0]).ToHashSet();
        }
        catch (Exception ex) when (ex is NetworkInformationException or PlatformNotSupportedException) { return new(); }
    }

    /// <summary>L'indirizzo scritto dall'operatore porta fuori casa? Un nome col punto («casa.esempio.net») si tratta come internet.</summary>
    public static bool IsInternetHost(string host)
    {
        host = (host ?? "").Trim().TrimEnd('.');
        if (IPAddress.TryParse(host.Trim('[', ']'), out var a)) return !IsLocal(a);
        return host.Contains('.') && !HomeNames.Any(x => host.EndsWith(x, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>Limiti per chi arriva da internet e non si è ancora fatto riconoscere. Thread-safe.</summary>
public sealed class PeerDoor
{
    public const int MaxWaiting = 32, MaxPerAddress = 4, MaxFailures = 10;   // un PC nuovo che riprova da solo ogni 12 s resta sotto
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(1), Block = TimeSpan.FromMinutes(3);
    const int MaxKnown = 2000;   // indirizzi ricordati: chi ne usa milioni non riempie la memoria

    sealed class Who { public int Waiting; public readonly Queue<DateTime> Failures = new(); public DateTime Until; }
    readonly Dictionary<string, Who> _l = new();
    readonly Func<DateTime> _now;
    int _waiting, _rejected;

    public PeerDoor(Func<DateTime>? now = null) => _now = now ?? (() => DateTime.UtcNow);

    /// <summary>Tentativi respinti da quando la rete è accesa.</summary>
    public int Rejected => Volatile.Read(ref _rejected);

    /// <summary>In IPv6 una casa ha miliardi di indirizzi: conta la sua rete (/64).</summary>
    static string KeyOf(IPAddress a)
    {
        if (a.IsIPv4MappedToIPv6) a = a.MapToIPv4();
        var b = a.GetAddressBytes();
        return Convert.ToHexString(b, 0, b.Length == 16 ? 8 : b.Length);
    }

    /// <summary>Si può ascoltare? Se sì, alla fine va chiamato <see cref="Leave"/>.</summary>
    public bool Enter(IPAddress a)
    {
        lock (_l)
        {
            var now = _now(); var k = KeyOf(a);
            if (!_l.TryGetValue(k, out var w))
            {
                if (_l.Count >= MaxKnown) foreach (var old in _l.Where(x => x.Value.Waiting == 0 && x.Value.Until <= now).Select(x => x.Key).ToList()) _l.Remove(old);
                if (_l.Count >= MaxKnown) { _rejected++; return false; }
                _l[k] = w = new Who();
            }
            if (w.Until > now || w.Waiting >= MaxPerAddress || _waiting >= MaxWaiting) { _rejected++; return false; }
            w.Waiting++; _waiting++;
            return true;
        }
    }

    /// <summary>Riconosciuto (<paramref name="ok"/>) o chiuso: dieci chiusure in un minuto e per tre minuti quell'indirizzo non si ascolta.</summary>
    public void Leave(IPAddress a, bool ok)
    {
        lock (_l)
        {
            var k = KeyOf(a);
            if (!_l.TryGetValue(k, out var w)) return;
            w.Waiting--; _waiting--;
            if (ok) { if (w.Waiting == 0) _l.Remove(k); else w.Failures.Clear(); return; }
            var now = _now(); _rejected++;
            w.Failures.Enqueue(now);
            while (w.Failures.Count > 0 && now - w.Failures.Peek() > Window) w.Failures.Dequeue();
            if (w.Failures.Count >= MaxFailures) { w.Until = now + Block; w.Failures.Clear(); }
        }
    }
}
