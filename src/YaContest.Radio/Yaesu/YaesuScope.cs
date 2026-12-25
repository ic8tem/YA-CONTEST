// YA-CONTEST — GPL-3.0-or-later
// Scopio Yaesu su una strada separata dal CAT: FT-710 dal chip FT4222 della sua presa USB, FTDX10 e FTDX101 da un
// adattatore sulla presa ACC (porta seriale). Un thread suo: se il collegamento cade si riprova ogni 3 secondi e il CAT
// non se ne accorge. Si legge soltanto, alla radio non si manda niente.
using YaContest.Radio.Icom;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Radio.Yaesu;

public sealed class YaesuScope : IRigScope
{
    readonly Func<IPortTransport> _open; readonly IYaesuFramer _framer; readonly string _radio, _hint;
    readonly Thread _t; readonly ManualResetEventSlim _stop = new(false);
    YaesuScopeLayout? _layout; readonly bool _detect;
    double _centre; int _span; bool _have;                        // finestra della trama prima di questa
    YaesuScopeLayout? _other; int _otherN;
    volatile string _error = ""; long _last;

    public event Action<IcomScopeLine>? Line;
    /// <summary>Circa 0,42 dB per livello (misurato sull'FTDX101; per l'FT-710 si suppone uguale).</summary>
    public double RangeDb => 107;
    /// <summary>Tempo fra un tentativo e l'altro (le prove lo accorciano).</summary>
    public int RetryMs { get; init; } = 3000;

    public string Status => _last != 0 && Environment.TickCount64 - Interlocked.Read(ref _last) < 5000 ? $"scopio di {_radio}"
        : $"scopio di {_radio}: " + (_error.Length > 0 ? _error : "nessuna riga") + _hint;

    YaesuScope(string radio, Func<IPortTransport> open, IYaesuFramer framer, YaesuScopeLayout? layout, string hint)
    {
        _radio = radio; _open = open; _framer = framer; _layout = layout; _detect = layout == null; _hint = hint;
        _t = new Thread(Loop) { IsBackground = true, Name = "YaContest scopio " + radio };
    }

    public static YaesuScope Ft710(Func<IPortTransport> open) => new("FT-710", open, new YaesuSpiFramer(), YaesuScopeLayout.Ft710,
        " (nella radio: OPERATION SETTING › GENERAL › SCU-LAN10 su ON, poi spegni e riaccendi la radio e stacca e riattacca il cavo USB)");
    public static YaesuScope Acc(string radio, Func<IPortTransport> open) => new(radio, open, new YaesuAccFramer(), null,
        " (serve l'adattatore sulla presa ACC della radio)");

    /// <summary>Parte dopo che ci si è iscritti a <see cref="Line"/>.</summary>
    public YaesuScope Start() { _t.Start(); return this; }

    void Loop()
    {
        var buf = new byte[YaesuScopeFrame.Length];
        while (!_stop.IsSet)
        {
            IPortTransport? p = null;
            try
            {
                p = _open(); p.Open();
                _framer.Reset(); _have = false;
                long start = Environment.TickCount64;
                while (!_stop.IsSet)
                {
                    int n = p.Read(buf, 0, buf.Length, 200);
                    if (n > 0) foreach (var f in _framer.Feed(buf, n)) { start = Environment.TickCount64; _error = ""; Frame(f); }
                    // collegato ma senza trame da 10 secondi: si riapre
                    if (Environment.TickCount64 - start > 10000) throw new IOException("collegato, ma non arriva lo spettro");
                }
            }
            catch (Exception ex) { _error = ex.Message; }
            finally { try { p?.Dispose(); } catch { } }
            if (_stop.Wait(RetryMs)) return;
        }
    }

    void Frame(byte[] f)
    {
        if (_detect && !Layout(f)) return;
        if (_layout is not { } l || YaesuScopeFrame.Transmitting(f, l)) { _have = false; return; }
        if (!YaesuScopeFrame.Window(f, l, out var c, out var span, out var sure)) { _have = false; return; }
        // la radio riscrive i dati mentre li manda: una finestra nuova vale quando due trame di fila dicono la stessa cosa
        bool same = _have && c == _centre && span == _span;
        _have = true; _centre = c; _span = span;
        if (!same && !sure) return;
        Interlocked.Exchange(ref _last, Environment.TickCount64);
        try { Line?.Invoke(YaesuScopeFrame.Line(f, c, span)); } catch { }
    }

    /// <summary>FTDX10 o FTDX101, dalla prima trama; poi si cambia solo dopo 5 trame di fila dell'altro tipo.</summary>
    bool Layout(byte[] f)
    {
        var d = YaesuScopeFrame.Detect(f);
        if (d == null) return false;
        if (_layout == null || d == _layout) { _layout = d; _otherN = 0; return true; }
        _otherN = d == _other ? _otherN + 1 : 1; _other = d;
        if (_otherN < 5) return false;
        _layout = d; _otherN = 0; _have = false;
        return true;
    }

    public void Dispose()
    {
        if (_stop.IsSet) return;
        _stop.Set();
        if (_t.IsAlive && _t != Thread.CurrentThread) _t.Join(2000);
    }
}
