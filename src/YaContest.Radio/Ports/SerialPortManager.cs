// YA-CONTEST — GPL-3.0-or-later
// Un'istanza di SharedPort per ogni porta: su ogni sistema una porta seriale si apre una volta sola, quindi CAT, PTT,
// CW e FSK sulla stessa porta passano tutti di qui. Elenco delle porte adattato da YA-ROT (Core/SerialPorts.cs,
// GPL-3, di IC8TEM).
using System.IO.Ports;
using System.Text.RegularExpressions;

namespace YaContest.Radio.Ports;

public sealed class SerialPortManager
{
    /// <summary>Il gestore del programma.</summary>
    public static SerialPortManager Default { get; } = new();

    readonly Dictionary<string, SharedPort> _ports = new(StringComparer.Ordinal);

    /// <summary>
    /// Porta condivisa per nome, aperta se serve; il chiamante diventa un utente (chiamare <see cref="SharedPort.Release"/>
    /// alla fine). Se la porta è già aperta con impostazioni diverse è un errore di configurazione.
    /// </summary>
    /// <param name="later">La porta può mancare adesso: si riapre da sola quando torna (vedi <see cref="SharedPort.Ready"/>).</param>
    public SharedPort Acquire(string portName, SerialSettings settings, bool later = false)
    {
        if (string.IsNullOrWhiteSpace(portName)) throw new ArgumentException("porta non indicata");
        string key = Key(portName);
        SharedPort p;
        lock (_ports)
        {
            if (_ports.TryGetValue(key, out var cur))
            {
                if (cur.Settings != null && cur.Settings != settings)
                    throw new IOException($"{portName} è già aperta a {cur.Settings} da un'altra funzione di YA-CONTEST: per usarla anche qui servono le stesse impostazioni (ora {settings})");
                p = cur;
            }
            else
            {
                p = new SharedPort(new SerialPortTransport(portName.Trim(), settings), settings) { Manager = this };
                _ports[key] = p;
            }
        }
        try { return p.Acquire(later); }
        catch
        {
            lock (_ports) if (p.RefCount == 0 && _ports.TryGetValue(key, out var x) && x == p) _ports.Remove(key);
            throw;
        }
    }

    /// <summary>Registra una porta già costruita (TCP, memoria, prove) sotto un nome.</summary>
    public SharedPort Acquire(string name, Func<IPortTransport> factory)
    {
        string key = Key(name);
        SharedPort p;
        lock (_ports)
        {
            if (!_ports.TryGetValue(key, out p!)) { p = new SharedPort(factory()) { Manager = this }; _ports[key] = p; }
        }
        return p.Acquire();
    }

    /// <summary>La porta se è già aperta (senza diventarne utenti).</summary>
    public SharedPort? Find(string portName) { lock (_ports) return _ports.TryGetValue(Key(portName), out var p) ? p : null; }

    public IReadOnlyList<SharedPort> OpenPorts { get { lock (_ports) return _ports.Values.ToList(); } }

    internal void Forget(SharedPort p)
    {
        lock (_ports)
            foreach (var kv in _ports.Where(kv => kv.Value == p).ToList()) _ports.Remove(kv.Key);
    }

    /// <summary>Chiude tutto (uscita dal programma).</summary>
    public void CloseAll()
    {
        List<SharedPort> l; lock (_ports) { l = _ports.Values.ToList(); _ports.Clear(); }
        foreach (var p in l) try { p.Close(); } catch { }
    }

    /// <summary>Chiave unica: COM3 = com3 su Windows; su Linux/Mac i collegamenti (/dev/serial/by-id/…) portano al dispositivo vero.</summary>
    public static string Key(string portName)
    {
        string n = portName.Trim();
        if (OperatingSystem.IsWindows())
        {
            n = n.ToUpperInvariant();
            if (n.StartsWith(@"\\.\", StringComparison.Ordinal)) n = n.Substring(4);
            return n;
        }
        try
        {
            var fi = new FileInfo(n);
            var target = fi.Exists ? fi.ResolveLinkTarget(true) : null;
            if (target != null) return target.FullName;
        }
        catch { }
        return n;
    }

    /// <summary>Porte seriali presenti. Su Linux e Mac si aggiungono gli adattatori USB che GetPortNames non sempre elenca.</summary>
    public static List<string> ListPorts()
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        try { foreach (var p in SerialPort.GetPortNames()) set.Add(p); } catch { }
        if (!OperatingSystem.IsWindows())
        {
            void Add(string dir, string pattern)
            {
                try { if (Directory.Exists(dir)) foreach (var f in Directory.GetFiles(dir, pattern)) set.Add(f); } catch { }
            }
            Add("/dev", "ttyUSB*"); Add("/dev", "ttyACM*"); Add("/dev/serial/by-id", "*");
            if (OperatingSystem.IsMacOS()) { Add("/dev", "cu.usb*"); Add("/dev", "cu.SLAB*"); Add("/dev", "cu.wch*"); }
            // le ttyS0…31 di Linux esistono quasi sempre anche senza porta: si tengono solo le prime quattro
            set.RemoveWhere(p => Regex.IsMatch(p, @"^/dev/ttyS([4-9]|\d\d)$"));
            if (OperatingSystem.IsMacOS()) set.RemoveWhere(p => p.StartsWith("/dev/tty.", StringComparison.Ordinal) && set.Contains("/dev/cu." + p.Substring(9)));
        }
        return set.OrderBy(p => Regex.Replace(p, @"\d+", m => m.Value.PadLeft(4, '0')), StringComparer.Ordinal).ToList();
    }
}
