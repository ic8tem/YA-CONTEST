// YA-CONTEST — GPL-3.0-or-later
// Porta finta col cavo che si stacca davvero: come una COM su USB la lettura cade con un errore, e finché il cavo non torna
// la porta non si riapre. L'apparecchio attaccato risponde con Answer.
using YaContest.Radio.Ports;

namespace YaContest.Tests;

sealed class PlugPort : IPortTransport
{
    readonly object _l = new();
    readonly Queue<byte> _in = new();
    volatile bool _plugged = true, _open, _dead;
    bool _dtr, _rts;
    public PlugPort(string name = "COM8") { Name = name; }
    public string Name { get; }
    public int Opens;
    /// <summary>L'apparecchio: byte ricevuti → risposta (null = tace).</summary>
    public Func<byte[], byte[]?>? Answer;
    public readonly List<byte> Sent = new();
    /// <summary>Cambi delle linee, nell'ordine («DTR+», «RTS-»…).</summary>
    public readonly List<string> Lines = new();
    public bool Plugged { get => _plugged; set => _plugged = value; }
    public void Unplug() { _plugged = false; _dead = true; }
    void Live() { if (_dead) throw new IOException("dispositivo non connesso"); if (!_open) throw new IOException(Name + " chiusa"); }

    public bool IsOpen => _open;
    public bool HasControlLines => true;
    public void Open()
    {
        if (!_plugged) throw new IOException(Name + " non esiste: numero di porta sbagliato o cavo scollegato");
        if (_open) throw new InvalidOperationException("già aperta");
        lock (_l) _in.Clear();
        _dead = false; _open = true; Interlocked.Increment(ref Opens);
    }
    public void Close() => _open = false;
    public void Dispose() => Close();
    public void Write(byte[] b, int o, int n)
    {
        Live();
        var d = b[o..(o + n)];
        lock (_l) Sent.AddRange(d);
        if (Answer?.Invoke(d) is { } a) lock (_l) foreach (var x in a) _in.Enqueue(x);
    }
    public int Read(byte[] b, int o, int n, int ms)
    {
        for (int i = 0; ; i++)
        {
            Live();
            lock (_l) if (_in.Count > 0) { int k = 0; while (k < n && _in.Count > 0) b[o + k++] = _in.Dequeue(); return k; }
            if (i * 5 >= ms) return 0;
            Thread.Sleep(5);
        }
    }
    public bool Dtr { get => _dtr; set { Live(); Set(ref _dtr, value, "DTR"); } }
    public bool Rts { get => _rts; set { Live(); Set(ref _rts, value, "RTS"); } }
    void Set(ref bool line, bool v, string name) { lock (_l) { if (line != v) Lines.Add(name + (v ? "+" : "-")); line = v; } }
    public string LineLog { get { lock (_l) return string.Join(" ", Lines); } }

    public static async Task<bool> Wait(Func<bool> ok, int ms = 15000)
    {
        for (long end = Environment.TickCount64 + ms; !ok(); await Task.Delay(10)) if (Environment.TickCount64 > end) return ok();
        return true;
    }
}
