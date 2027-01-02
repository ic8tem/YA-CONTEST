// YA-CONTEST — GPL-3.0-or-later
// Letture a tempo (fino a un terminatore o a un numero di byte) sopra una SharedPort, per i protocolli domanda/risposta
// dei rotori. Adattato da YA-ROT, src/Rotors/Link.cs (GPL-3, di IC8TEM): qui i byte arrivano dall'evento della porta
// condivisa invece che da letture dirette.
using System.Diagnostics;
using System.Text;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Rotators;

public sealed class PortLink : IDisposable
{
    readonly SharedPort _p;
    readonly List<byte> _rx = new();
    readonly object _lock = new();
    readonly AutoResetEvent _arrived = new(false);
    public Action<string>? Trace { get; set; }

    public PortLink(SharedPort p) { _p = p; _p.DataReceived += OnData; }

    public SharedPort Port => _p;

    void OnData(byte[] d) { lock (_lock) _rx.AddRange(d); _arrived.Set(); }

    public void Discard() { lock (_lock) _rx.Clear(); }

    public void Write(byte[] b)
    {
        Trace?.Invoke("TX " + Show(b));
        try { if (!_p.WriteAsync(b).Wait(2000)) throw new IOException($"{_p.Name}: il comando non è uscito in 2 secondi"); }
        catch (AggregateException ex) { throw new IOException(ex.InnerException?.Message ?? ex.Message, ex); }
    }

    public void Write(string s) => Write(Encoding.ASCII.GetBytes(s));

    /// <summary>Legge fino al terminatore compreso; null se non arriva niente nel tempo (senza terminatore: quello che c'è).</summary>
    public byte[]? ReadUntil(byte term, int timeoutMs)
    {
        var sw = Stopwatch.StartNew();
        while (true)
        {
            lock (_lock)
            {
                int i = _rx.IndexOf(term);
                if (i >= 0)
                {
                    var r = _rx.GetRange(0, i + 1).ToArray(); _rx.RemoveRange(0, i + 1);
                    Trace?.Invoke("RX " + Show(r));
                    return r;
                }
            }
            long left = timeoutMs - sw.ElapsedMilliseconds;
            if (left <= 0) break;
            _arrived.WaitOne((int)Math.Min(left, 50));
        }
        lock (_lock)
        {
            if (_rx.Count == 0) { Trace?.Invoke($"RX nessuna risposta in {timeoutMs} ms"); return null; }
            var r = _rx.ToArray(); _rx.Clear();
            Trace?.Invoke("RX (senza terminatore) " + Show(r));
            return r;
        }
    }

    /// <summary>Legge esattamente count byte; null se non arrivano in tempo.</summary>
    public byte[]? ReadCount(int count, int timeoutMs)
    {
        var sw = Stopwatch.StartNew();
        while (true)
        {
            lock (_lock)
            {
                if (_rx.Count >= count)
                {
                    var r = _rx.GetRange(0, count).ToArray(); _rx.RemoveRange(0, count);
                    Trace?.Invoke("RX " + Show(r));
                    return r;
                }
            }
            long left = timeoutMs - sw.ElapsedMilliseconds;
            if (left <= 0) { Trace?.Invoke("RX incompleta"); return null; }
            _arrived.WaitOne((int)Math.Min(left, 50));
        }
    }

    public static string Show(byte[] d) => string.Concat(d.Select(b => b switch
    {
        0x02 => "<STX>", 0x0D => "<CR>", 0x0A => "<LF>",
        >= 0x20 and < 0x7F => ((char)b).ToString(),
        _ => $"<{b:X2}>"
    }));

    public void Dispose() { _p.DataReceived -= OnData; _arrived.Dispose(); }
}
