// YA-CONTEST — GPL-3.0-or-later
// Scopio delle radio Icom sulla porta USB condivisa (IC-7300 e le altre): le righe 27 00 si tolgono dal flusso CI-V prima
// che arrivino a Hamlib e vanno al panadapter. Radio, numero di punti e comandi come da manuali CI-V e da wfview (GPL-3).
using YaContest.Radio.Ports;

namespace YaContest.Radio.Icom;

public sealed class IcomScopeTap : YaContest.Radio.Rig.IRigScope
{
    readonly SharedPort _port; readonly IcomScopeParser _parser; readonly List<byte> _part = new();
    readonly Timer _watch;
    byte _addr; volatile bool _closed; DateTime _kick;

    public IcomRadioProfile Profile { get; }
    /// <summary>Una riga dello scopio (thread di lettura della porta).</summary>
    public event Action<IcomScopeLine>? Line;
    public double RangeDb => 80;
    public string Status => DateTime.UtcNow - _parser.LastLineUtc < TimeSpan.FromSeconds(5) ? $"scopio di {Profile.Key}"
        : $"scopio di {Profile.Key}: nessuna riga (nella radio: CI-V USB Port «Unlink from [REMOTE]» e 115200 baud, gli stessi qui)";

    public IcomScopeTap(SharedPort port, IcomRadioProfile profile)
    {
        _port = port; Profile = profile; _addr = profile.CivAddr;
        _parser = new IcomScopeParser { AmpMax = profile.ScopeAmpMax };
        port.RxFilter = Filter;
        Enable(true);
        _watch = new Timer(_ => { if (!_closed && DateTime.UtcNow - _parser.LastLineUtc > TimeSpan.FromSeconds(5) && DateTime.UtcNow - _kick > TimeSpan.FromSeconds(5)) Enable(true); }, null, 2000, 2000);
    }

    void Enable(bool on)
    {
        _kick = DateTime.UtcNow;
        foreach (var c in IcomScopeParser.EnableCommands(_addr, on)) try { _port.Write(c); } catch (IOException) { }
    }

    /// <summary>Un pezzo del flusso: torna quello che resta per Hamlib (i frame si tengono finché non sono interi).</summary>
    byte[] Filter(byte[] chunk)
    {
        lock (_part)
        {
            _part.AddRange(chunk);
            int end = _part.LastIndexOf(0xFD) + 1;
            if (end == 0 && _part.Count < 2048) return Array.Empty<byte>();
            if (end == 0) end = _part.Count;
            var whole = _part.GetRange(0, end).ToArray(); _part.RemoveRange(0, end);
            var lines = new List<byte[]>();
            var rest = IcomScopeParser.Split(whole, lines);
            // indirizzo CI-V vero della radio (si può cambiare nel menu): chi risponde al programma
            foreach (var f in lines.Count > 0 ? lines : new List<byte[]> { rest })
                if (f.Length > 5 && f[0] == 0xFE && f[1] == 0xFE && f[2] is 0xE0 or 0x00 && f[3] is not (0xE0 or 0x00 or 0xFE or 0xFD)) _addr = f[3];
            foreach (var f in lines) if (_parser.Feed(f) is { } l) try { Line?.Invoke(l); } catch { }
            return rest;
        }
    }

    public void Dispose()
    {
        if (_closed) return;
        _closed = true; _watch.Dispose();
        Enable(false);
        lock (_part) { if (_port.RxFilter == Filter) _port.RxFilter = null; _part.Clear(); }
    }
}
