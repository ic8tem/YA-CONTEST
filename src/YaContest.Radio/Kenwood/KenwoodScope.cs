// YA-CONTEST — GPL-3.0-or-later
// Scopio dei Kenwood TS-890S e TS-990S, sulla stessa strada del CAT (COM/USB a 115200 baud o LAN).
// Fonti: "PC CONTROL COMMAND Reference Guide" TS-890S (DD0 pag. 17, DD2/DD4 pag. 18-19, ##DD2 pag. 70, BS* pag. 7-11) e
// TS-990S (BS* pag. 8, DD0/DD2 pag. 15-16, ##DD2 pag. 61); per la tabella delle larghezze del TS-890S e per EXPAND anche
// wfview (GPL-3), open890 (MIT) e ts890-n1mm-spectrum di G4IVV (MIT): solo i dati.
//
// Ogni riga ha 640 punti, due cifre esadecimali l'uno: 00 = più forte (0 dB), 8C = niente (−100 dB).
//  - TS-890S via USB: DD05 → DD4, 33 messaggi; il primo porta le frequenze. AI spento: il CAT resta com'è.
//  - LAN: DD01 → ##DD2, una riga per messaggio, senza frequenze (si leggono con BS3, BS4, BSM0…). Serve AI acceso.
//  - TS-990S via USB: DD02 → DD2, 32 messaggi senza frequenze. Serve AI acceso.
// Con AI acceso la radio manda da sola ogni cambiamento: Hamlib non lo ha chiesto e lo prenderebbe per la risposta a
// un altro comando, quindi gli arrivano solo le risposte ai comandi che ha mandato.
using System.Globalization;
using System.Text;
using YaContest.Radio.Icom;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Radio.Kenwood;

/// <summary>Ricompone le righe dai messaggi della radio. Senza rete né porte.</summary>
public sealed class KenwoodScopeParser
{
    public const int Points = 640;
    static readonly int[] Span890 = { 5000, 10000, 20000, 30000, 50000, 100000, 200000, 500000 };
    static readonly int[] Expanded890 = { 15000, 30000, 60000, 90000, 150000, 300000, 400000, 500000 };
    static readonly int[] Span990 = { 5000, 10000, 20000, 50000, 100000, 200000, 500000 };

    readonly bool _is990;
    readonly byte[] _row = new byte[Points];
    int _next = -1;                       // prossimo pezzo atteso (−1 = si aspetta l'inizio di una riga)
    long _lo, _hi; bool _out;             // frequenze scritte nella riga DD4
    int _mode = -1, _span = -1, _sub; bool _expand, _vfoB;
    long _fixLo, _fixHi, _fa, _fb;

    public KenwoodScopeParser(bool is990) { _is990 = is990; }

    /// <summary>Si sanno le frequenze della finestra (per le righe che non le portano con sé).</summary>
    public bool WindowKnown => Window(out _, out _);

    /// <summary>Un messaggio intero, col «;». Torna una riga quando è completa.</summary>
    public IcomScopeLine? Feed(string f)
    {
        if (f.StartsWith("##DD2", StringComparison.Ordinal)) return f.Length == 5 + Points * 2 + 1 && Hex(f, 5, 0, Points) ? Row() : null;
        if (f.StartsWith("DD4", StringComparison.Ordinal)) return Dd4(f);
        if (f.StartsWith("DD2", StringComparison.Ordinal)) return Dd2(f);
        State(f);
        return null;
    }

    IcomScopeLine? Dd4(string f)
    {
        if (!Num(f, 3, 2, out var seq)) { _next = -1; return null; }
        if (seq == 0)
        {
            _next = -1;
            if (f.Length != 30 || !Num(f, 6, 11, out var a) || !Num(f, 17, 11, out var b)) return null;
            if (f[5] == '0') { _lo = b - a / 2; _hi = b + a / 2; } else { _lo = a; _hi = b; }
            _out = f[28] == '1'; _next = 1;
            return null;
        }
        if (seq != _next || f.Length != 46 || !Hex(f, 5, ((int)seq - 1) * 20, 20)) { _next = -1; return null; }
        if (++_next <= 32) return null;
        _next = -1;
        return _hi > _lo ? new IcomScopeLine(_lo, _hi, _out, (byte[])_row.Clone()) : null;
    }

    IcomScopeLine? Dd2(string f)
    {
        if (!Num(f, 3, 2, out var seq) || f.Length != 46 || seq != 0 && seq != _next || seq > 31 || !Hex(f, 5, (int)seq * 20, 20)) { _next = -1; return null; }
        _next = (int)seq + 1;
        if (_next < 32) return null;
        _next = -1;
        return Row();
    }

    IcomScopeLine? Row() => Window(out var lo, out var hi) ? new IcomScopeLine(lo, hi, false, (byte[])_row.Clone()) : null;

    bool Window(out long lo, out long hi)
    {
        lo = hi = 0;
        if (_mode < 0) return false;
        var spans = _is990 ? Span990 : Span890;
        long extra = 0;
        if (!_is990 && _expand && _mode != 1 && _span >= 0 && _span < spans.Length) extra = (Expanded890[_span] - spans[_span]) / 2;
        if (_mode == 0)
        {
            long c = (_is990 ? _sub == 1 : _vfoB) ? _fb : _fa;
            if (_span < 0 || _span >= spans.Length || c <= 0) return false;
            lo = c - spans[_span] / 2; hi = c + spans[_span] / 2;
        }
        else { lo = _fixLo; hi = _fixHi; }
        if (hi <= lo) return false;
        lo -= extra; hi += extra;
        return true;
    }

    /// <summary>Impostazioni dello scopio e VFO, chieste da noi o mandate dalla radio da sola.</summary>
    void State(string f)
    {
        bool Is(string p, int len) => f.Length == len && f.StartsWith(p, StringComparison.Ordinal);
        if (Is("BS3", 5)) _mode = f[3] - '0';
        else if (Is("BS4", 5)) _span = f[3] - '0';
        else if (Is("FA", 14) && Num(f, 2, 11, out var a)) _fa = a;
        else if (Is("FB", 14) && Num(f, 2, 11, out var b)) _fb = b;
        else if (_is990 && Is("BS2", 5)) _sub = f[3] - '0';
        else if (_is990 && Is("BS5", 20) && Num(f, 3, 8, out var l) && Num(f, 11, 8, out var h)) { _fixLo = l; _fixHi = h; }
        else if (!_is990 && Is("BSM0", 21) && Num(f, 4, 8, out l) && Num(f, 12, 8, out h)) { _fixLo = l; _fixHi = h; }
        else if (!_is990 && Is("BSO", 5)) _expand = f[3] == '1';
        else if (!_is990 && Is("FR", 4)) _vfoB = f[2] == '1';
    }

    static bool Num(string f, int at, int n, out long v)
    {
        v = 0;
        return f.Length >= at + n && long.TryParse(f.AsSpan(at, n), NumberStyles.None, CultureInfo.InvariantCulture, out v);
    }

    /// <summary>n punti in esadecimale: 00h (forte) → 255, 8Ch (niente) → 0.</summary>
    bool Hex(string f, int at, int to, int n)
    {
        for (int i = 0; i < n; i++)
        {
            int a = Digit(f[at + 2 * i]), b = Digit(f[at + 2 * i + 1]);
            if (a < 0 || b < 0) return false;
            _row[to + i] = (byte)((140 - Math.Min(140, a << 4 | b)) * 255 / 140);
        }
        return true;
    }

    static int Digit(char c) => c is >= '0' and <= '9' ? c - '0' : c is >= 'A' and <= 'F' ? c - 'A' + 10 : c is >= 'a' and <= 'f' ? c - 'a' + 10 : -1;
}

/// <summary>
/// Scopio di un TS-890S / TS-990S sulla porta condivisa: toglie dal flusso le righe dello spettro prima che arrivino a
/// Hamlib. In rete le righe arrivano da <see cref="KenwoodLanTransport.LanMessage"/>.
/// </summary>
public sealed class KenwoodScope : IRigScope
{
    static readonly Encoding Latin1 = Encoding.Latin1;
    const int PendingMs = 3000;

    readonly SharedPort _port; readonly KenwoodLanTransport? _lan; readonly bool _is990, _strict;
    readonly KenwoodScopeParser _parser;
    readonly Timer _tick;
    readonly StringBuilder _rx = new(), _tx = new();
    readonly object _lock = new();                       // comandi in attesa di risposta
    readonly List<(string Cmd, long At, bool Own)> _pending = new();
    readonly List<string> _own = new();
    readonly long _start = Environment.TickCount64;
    long _lastLine, _kick; volatile bool _closed, _aiOff;

    public event Action<IcomScopeLine>? Line;
    public double RangeDb => 100;
    string Radio => _is990 ? "TS-990S" : "TS-890S";

    public string Status
    {
        get
        {
            if (Environment.TickCount64 - Interlocked.Read(ref _lastLine) < 5000 && _lastLine != 0) return $"scopio di {Radio}";
            if (_lan is { IsLoggedIn: false }) return $"scopio di {Radio}: la radio in rete non è collegata";
            return $"scopio di {Radio}: nessuna riga (" + (_is990 ? "sulla radio dev'essere visibile lo spettro" : _lan == null ? "sulla radio lo spettro dev'essere acceso ed EXPAND spento" : "sulla radio lo spettro dev'essere acceso") + (_lan == null ? "; servono 115200 baud)" : ")");
        }
    }

    public KenwoodScope(SharedPort port, bool is990, KenwoodLanTransport? lan = null)
    {
        _port = port; _is990 = is990; _lan = lan;
        _strict = lan != null || is990;                  // AI acceso
        _parser = new KenwoodScopeParser(is990);
        if (_strict) port.TxSeen = OnTx;
        port.RxFilter = Filter;
        if (lan != null) lan.LanMessage += OnLan;
        Enable();
        _tick = new Timer(_ => Tick(), null, 1000, 1000);
    }

    void Enable()
    {
        _kick = Environment.TickCount64;
        Send(_lan != null ? "AI2;DD01;" : _is990 ? "AI2;DD02;" : "AI0;DD05;");
        Ask();
    }

    /// <summary>Frequenze della finestra: la riga DD4 le porta con sé, le altre no.</summary>
    void Ask() { if (_strict) Send(_is990 ? "BS2;BS3;BS4;BS5;FA;FB;" : "BS3;BS4;BSM0;BSO;FR;FA;FB;"); }

    int _ticks;
    void Tick()
    {
        if (_closed) return;
        long now = Environment.TickCount64;
        if (_aiOff) { _aiOff = false; Enable(); }
        else if (now - Interlocked.Read(ref _lastLine) > 5000 && now - _kick > 5000) Enable();
        else if (++_ticks % 3 == 0) Ask();
    }

    void Send(string cmds)
    {
        lock (_lock) foreach (var c in cmds.Split(';', StringSplitOptions.RemoveEmptyEntries)) if (_strict) _own.Add(c);
        try { _port.Write(Latin1.GetBytes(cmds)); }
        catch (IOException) { lock (_lock) _own.Clear(); }
    }

    /// <summary>Comandi che escono (di Hamlib e nostri), nell'ordine vero.</summary>
    void OnTx(byte[] data)
    {
        lock (_lock)
        {
            foreach (var b in data)
            {
                if (b != (byte)';') { if (_tx.Length < 256) _tx.Append((char)b); continue; }
                var c = _tx.ToString(); _tx.Clear();
                bool own = _own.Remove(c);
                if (!own && c == "AI0") _aiOff = true;             // Hamlib riapre la radio e spegne AI: con lui lo scopio
                if (c.Length >= 2 && c is not ("TX" or "RX")) _pending.Add((c, Environment.TickCount64, own));
            }
        }
    }

    /// <summary>Il messaggio va a Hamlib? Con AI acceso solo se risponde a un comando suo.</summary>
    bool ForHamlib(string f)
    {
        if (f.StartsWith("DD2", StringComparison.Ordinal) || f.StartsWith("DD4", StringComparison.Ordinal)) return false;
        if (!_strict) return true;
        long now = Environment.TickCount64;
        lock (_lock)
        {
            _pending.RemoveAll(p => now - p.At > PendingMs);
            for (int i = 0; i < _pending.Count; i++)
            {
                var p = _pending[i];
                // la risposta comincia col comando ed è più lunga; l'eco di un'impostazione è identica al comando
                if (f.Length - 1 <= p.Cmd.Length || !f.StartsWith(p.Cmd, StringComparison.Ordinal)) continue;
                _pending.RemoveAt(i);
                return !p.Own;
            }
        }
        if (f is "?;" or "E;" or "O;")                   // errore: di Hamlib, se non aspettiamo una risposta solo noi
            lock (_lock) return _pending.Count == 0 || _pending.Any(p => !p.Own);
        return now - _start < 1000;                      // risposte a comandi partiti prima che lo scopio si accendesse
    }

    byte[] Filter(byte[] chunk)
    {
        if (_closed) return chunk;
        var pass = new StringBuilder();
        foreach (var b in chunk)
        {
            _rx.Append((char)b);
            if (b != (byte)';') { if (_rx.Length > 4096) { pass.Append(_rx); _rx.Clear(); } continue; }
            var f = _rx.ToString(); _rx.Clear();
            Feed(f);
            if (ForHamlib(f)) pass.Append(f);
        }
        return Latin1.GetBytes(pass.ToString());
    }

    void OnLan(string f) { if (!_closed && f.StartsWith("##DD2", StringComparison.Ordinal)) Feed(f); }

    void Feed(string f)
    {
        IcomScopeLine? l;
        lock (_parser) l = _parser.Feed(f);
        if (l == null) return;
        Interlocked.Exchange(ref _lastLine, Environment.TickCount64);
        try { Line?.Invoke(l); } catch { }
    }

    public void Dispose()
    {
        if (_closed) return;
        _tick.Dispose();
        try { _port.Write(Latin1.GetBytes(_strict ? "DD00;AI0;" : "DD00;")); } catch (IOException) { }
        _closed = true;
        if (_lan != null) _lan.LanMessage -= OnLan;
        if (_port.RxFilter == Filter) _port.RxFilter = null;
        if (_port.TxSeen == OnTx) _port.TxSeen = null;
    }
}
