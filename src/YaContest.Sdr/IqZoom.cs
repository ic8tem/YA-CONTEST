// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Sdr;

/// <summary>
/// Lente del panadapter: dell'I/Q largo tiene solo una fetta stretta intorno a una frequenza e ne fa lo spettro fine. Con la
/// sola FFT larga i bin sono di 47–120 Hz e da vicino si vedrebbero a gradini; qui la fetta si porta al centro, si decima e si
/// trasforma con una finestra di circa 80 ms (meno oltre i 10 kHz di larghezza), così restano distinti due CW a 50 Hz e si vedono ancora punti e linee.
/// </summary>
public sealed class IqZoom
{
    public const int Size = 1024;
    /// <summary>Riga nuova: dB per bin, centro (Hz rispetto al centro della sorgente), banda del vettore (Hz).</summary>
    public event Action<float[], double, double>? Row;

    readonly object _lock = new();
    double _wantOffset, _wantSpan; bool _changed;
    // tutto il resto solo sul thread del flusso
    double _rate, _offset, _outRate, _phase, _step;
    readonly List<IqDecimator> _stages = new();
    float[] _mi = Array.Empty<float>(), _mq = Array.Empty<float>();
    readonly float[] _ri = new float[Size], _rq = new float[Size], _re = new float[Size], _im = new float[Size];
    float[] _win = Array.Empty<float>();
    int _pos, _fill; double _due;
    readonly Radix2Fft _fft = new(Size);

    /// <summary>Fetta voluta: centro rispetto alla sorgente e larghezza mostrata; larghezza 0 = lente spenta.</summary>
    public void Set(double offsetHz, double spanHz)
    {
        lock (_lock)
        {
            if (spanHz == _wantSpan && offsetHz == _wantOffset) return;
            _wantOffset = offsetHz; _wantSpan = Math.Max(0, spanHz); _changed = true;
        }
    }

    public bool On { get { lock (_lock) return _wantSpan > 0; } }

    /// <summary>Campioni della sorgente (thread del flusso). <paramref name="refBinHz"/> = bin della FFT larga, per avere lo stesso fondo.</summary>
    public void Push(float[] i, float[] q, int n, double rate, double rowsPerSecond, double refBinHz)
    {
        double span; bool change;
        lock (_lock) { span = _wantSpan; change = _changed || rate != _rate; if (change) { _offset = _wantOffset; _changed = false; } }
        if (span <= 0) return;
        if (change) Setup(rate, span);
        if (_mi.Length < n) { _mi = new float[n]; _mq = new float[n]; }
        // la fetta al centro: fasore ricorrente, rimesso a modulo 1 a ogni blocco
        double c = Math.Cos(_phase), s = Math.Sin(_phase), dc = Math.Cos(_step), ds = Math.Sin(_step);
        for (int k = 0; k < n; k++)
        {
            _mi[k] = (float)(i[k] * c - q[k] * s); _mq[k] = (float)(i[k] * s + q[k] * c);
            double t = c * dc - s * ds; s = c * ds + s * dc; c = t;
        }
        _phase = (_phase + _step * n) % (2 * Math.PI);
        Stage(0, _mi, _mq, n, rowsPerSecond, refBinHz);
    }

    void Setup(double rate, double span)
    {
        _rate = rate; _step = -2 * Math.PI * _offset / rate; _fill = 0; _due = 0; _stages.Clear();
        int f = Math.Max(1, (int)(rate / (span * 1.7)));   // ogni stadio è pulito fino a 0,8 della metà banda
        _outRate = rate;
        while (f > 1)
        {
            int d = f <= 10 ? f : 8;
            _stages.Add(new IqDecimator(d, d >= 6 ? 95 : 63)); _outRate /= d; f /= d;
        }
        int m = Math.Clamp((int)(_outRate * 0.08), 64, Size);
        _win = new float[m];
        for (int k = 0; k < m; k++) _win[k] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * (k + 0.5) / m));
    }

    void Stage(int st, float[] i, float[] q, int n, double rps, double refBin)
    {
        if (st < _stages.Count) { _stages[st].Process(i, q, n, (a, b, m) => Stage(st + 1, a, b, m, rps, refBin)); return; }
        for (int k = 0; k < n; k++)
        {
            _ri[_pos] = i[k]; _rq[_pos] = q[k]; _pos = (_pos + 1) % Size;
            if (_fill < _win.Length) _fill++;
            if (++_due < _outRate / rps || _fill < _win.Length) continue;
            _due = Math.Min(_due - _outRate / rps, 1);
            Emit(refBin);
        }
    }

    void Emit(double refBin)
    {
        int m = _win.Length, from = (_pos - m + Size) % Size;
        Array.Clear(_re); Array.Clear(_im);
        for (int k = 0; k < m; k++) { int p = (from + k) % Size; _re[k] = _ri[p] * _win[k]; _im[k] = _rq[p] * _win[k]; }
        _fft.Run(_re, _im);
        // stesso fondo di rumore della vista larga (i segnali stretti escono più forti): la scala fissa non si tocca a ogni zoom
        double norm = 1.0 / ((double)m * m) * Math.Max(1e-3, refBin * m / _outRate);
        var row = new float[Size];
        for (int k = 0; k < Size; k++)
        {
            int p = (k + Size / 2) % Size;
            row[k] = (float)(10 * Math.Log10(((double)_re[p] * _re[p] + (double)_im[p] * _im[p]) * norm + 1e-20));
        }
        Row?.Invoke(row, _offset, _outRate);
    }
}

/// <summary>
/// Dove mettere la fetta della lente: si sposta solo se la vista si avvicina al bordo della fetta, perché ogni spostamento la
/// fa ripartire da zero. Se il centro della sorgente segue la radio la fetta resta ferma rispetto al centro, altrimenti resta
/// ferma in frequenza: in tutti e due i casi girando la manopola non si interrompe.
/// </summary>
public sealed class ZoomSlice
{
    double _at, _span; bool _follow;

    /// <summary>Centro della fetta rispetto al centro della sorgente (Hz), per <see cref="IqZoom.Set"/>.</summary>
    public double OffsetHz(double viewHz, double sourceHz, double spanHz, bool centerFollowsRig)
    {
        double at = centerFollowsRig ? viewHz - sourceHz : viewHz;
        if (spanHz != _span || centerFollowsRig != _follow || Math.Abs(at - _at) > 0.15 * spanHz) { _at = at; _span = spanHz; _follow = centerFollowsRig; }
        return centerFollowsRig ? _at : _at - sourceHz;
    }

    public void Reset() => _span = 0;
}
