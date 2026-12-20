// YA-CONTEST — GPL-3.0-or-later
// Lato modulo del collegamento locale con YA-CONTEST (vedi YaContest.Core.Net.VhfLink): riceve log, banda e
// nominativo cercato; manda "metti nel campo" e "gira il rotore".
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using YaContest.Core.Net;

namespace YaContest.Vhf;

public sealed class MainLink : IDisposable
{
    readonly int _port;
    TcpClient? _tcp; StreamWriter? _w;
    readonly CancellationTokenSource _cts = new();
    readonly object _lock = new();
    // nominativo → bande lavorate (senza i doppi)
    readonly Dictionary<string, HashSet<string>> _worked = new(StringComparer.OrdinalIgnoreCase);

    public VhfLinkHello Hello { get; private set; } = new();
    public string Band { get; private set; } = "";
    public string DxCall { get; private set; } = "";
    public bool Connected => _tcp?.Connected == true;
    public event Action? Changed;
    public event Action? Lost;

    public MainLink(int port = VhfLinkServer.DefaultPort) { _port = port; }

    /// <summary>True se YA-CONTEST risponde sulla porta del collegamento (cioè è avviato).</summary>
    public static async Task<bool> MainRunningAsync(int port = VhfLinkServer.DefaultPort, int timeoutMs = 1500)
    {
        try { using var c = new TcpClient(); using var cts = new CancellationTokenSource(timeoutMs); await c.ConnectAsync("127.0.0.1", port, cts.Token); return true; }
        catch { return false; }
    }

    public async Task<bool> ConnectAsync()
    {
        try
        {
            _tcp = new TcpClient();
            using (var cts = new CancellationTokenSource(3000)) await _tcp.ConnectAsync("127.0.0.1", _port, cts.Token);
            _w = new StreamWriter(_tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
            _ = ReadLoop(new StreamReader(_tcp.GetStream(), Encoding.UTF8));
            return true;
        }
        catch { return false; }
    }

    async Task ReadLoop(StreamReader r)
    {
        try
        {
            while (!_cts.IsCancellationRequested)
            {
                var line = await r.ReadLineAsync().WaitAsync(_cts.Token);
                if (line == null) break;
                try { Handle(line); } catch (JsonException) { }
            }
        }
        catch { }
        if (!_cts.IsCancellationRequested) Lost?.Invoke();
    }

    internal void Handle(string line)
    {
        using var doc = JsonDocument.Parse(line);
        var e = doc.RootElement;
        var t = e.TryGetProperty("t", out var tt) ? tt.GetString() : null;
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        switch (t)
        {
            case "hello":
                var h = JsonSerializer.Deserialize<VhfLinkHello>(line) ?? new();
                lock (_lock)
                {
                    Hello = h; Band = h.Band; _worked.Clear();
                    foreach (var q in h.Qsos) Add(q.Call, q.Band);
                }
                break;
            case "qso": lock (_lock) Add(S("call"), S("band")); break;
            case "band": Band = S("band"); break;
            case "dx": DxCall = S("call"); break;
            default: return;
        }
        Changed?.Invoke();
    }

    void Add(string call, string band)
    {
        if (call.Length == 0) return;
        var key = Base(call);
        if (!_worked.TryGetValue(key, out var s)) _worked[key] = s = new(StringComparer.OrdinalIgnoreCase);
        s.Add(band);
    }

    /// <summary>Nominativo senza /P, /M e simili, per confrontare l'utente della chat con il log.</summary>
    public static string Base(string call)
    {
        var parts = call.ToUpperInvariant().Split('/');
        return parts.OrderByDescending(p => p.Length).First();
    }

    /// <summary>Già collegato sulla banda indicata (o su quella attuale).</summary>
    public bool Worked(string call, string? band = null)
    {
        lock (_lock) return _worked.TryGetValue(Base(call), out var s) && s.Contains(band ?? Band);
    }

    public IReadOnlyCollection<string> WorkedBands(string call)
    {
        lock (_lock) return _worked.TryGetValue(Base(call), out var s) ? s.ToList() : Array.Empty<string>();
    }

    void Send(object o) { try { lock (_lock) _w?.WriteLine(JsonSerializer.Serialize(o)); } catch { } }
    public void PutCall(string call, string loc) => Send(new { t = "call", call, loc });
    public void Rotor(double az) => Send(new { t = "rotor", az });

    public void Dispose() { _cts.Cancel(); try { _tcp?.Dispose(); } catch { } }
}
