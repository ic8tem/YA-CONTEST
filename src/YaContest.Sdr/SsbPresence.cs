// YA-CONTEST — GPL-3.0-or-later
// C'è qualcuno in SSB? Si guarda solo lo spettro del panadapter, senza demodulare né ascoltare: una voce occupa da 1 a
// 3,4 kHz senza portante, e la sua potenza sale e scende con le sillabe, tutta insieme. Il CW è stretto, RTTY/FT8 e le
// portanti AM sono costanti, i disturbi a impulsi coprono tutta la banda nello stesso istante.
namespace YaContest.Sdr;

/// <summary>Una probabile stazione SSB: bordi del segnale (Hz, la stessa scala del centro dato) e rapporto segnale/rumore medio.</summary>
public readonly record struct SsbHit(double LoHz, double HiHz, double SnrDb);

public sealed class SsbPresence
{
    public const double WindowMs = 3000, EveryMs = 500, MinRowMs = 45;
    /// <summary>Con bin più larghi una voce non si distingue: lo spettro va stretto.</summary>
    public const double MaxBinHz = 260;
    const double MinWidth = 1000, MaxWidth = 3500, GapHz = 300, NoiseBlockHz = 25000;

    /// <summary>Rapporto segnale/rumore medio minimo (dB, sulla larghezza della voce).</summary>
    public double MinSnrDb { get; set; } = 4;
    /// <summary>L'I/Q può avere l'immagine speculare di una stazione forte (lo scopio della radio no).</summary>
    public bool IqImages { get; set; } = true;
    /// <summary>Stazioni sentite adesso (ogni mezzo secondo, solo se ce ne sono), sul thread di chi chiama <see cref="Push"/>.</summary>
    public event Action<IReadOnlyList<SsbHit>>? Heard;

    readonly List<(long Ms, float[] P)> _rows = new();
    readonly Stack<float[]> _free = new();
    List<SsbHit> _prev = new();
    double _center = double.NaN, _rate, _cellHz;
    int _bins, _cells;
    long _lastEval;
    float[] _mean = Array.Empty<float>(), _noise = Array.Empty<float>(), _sort = Array.Empty<float>();
    volatile bool _reset;

    /// <summary>Si riparte da zero (QSY dell'SDR, trasmissione): da qualunque thread.</summary>
    public void Reset() => _reset = true;

    void Clear() { foreach (var r in _rows) _free.Push(r.P); _rows.Clear(); _prev = new(); _lastEval = 0; }

    /// <summary>Una riga di spettro: potenza lineare per bin (non dB), centro e larghezza in Hz, orologio in millisecondi.</summary>
    public void Push(ReadOnlySpan<float> power, double centerHz, double rate, long ms)
    {
        if (power.Length < 32 || rate <= 0 || rate / power.Length > MaxBinHz) return;
        if (_reset || power.Length != _bins || Math.Abs(rate - _rate) > 1 || !(Math.Abs(centerHz - _center) < 1))
        {
            _reset = false; Clear();
            _bins = power.Length; _rate = rate; _center = centerHz; _cellHz = Math.Max(100, rate / power.Length);
            int cells = Math.Max(1, (int)(rate / _cellHz));
            if (cells != _cells) { _free.Clear(); _cells = cells; _mean = new float[cells]; _noise = new float[cells]; _sort = new float[cells]; }
        }
        if (_rows.Count > 0 && ms - _rows[^1].Ms < MinRowMs) return;
        var p = _free.Count > 0 ? _free.Pop() : new float[_cells];
        double k = (double)power.Length / _cells;
        for (int c = 0; c < _cells; c++)
        {
            int a = (int)(c * k), b = Math.Max(a + 1, (int)((c + 1) * k)); float s = 0;
            for (int j = a; j < b && j < power.Length; j++) s += power[j];
            p[c] = s / (b - a);
        }
        _rows.Add((ms, p));
        int old = 0; while (old < _rows.Count && ms - _rows[old].Ms > WindowMs) _free.Push(_rows[old++].P);
        if (old > 0) _rows.RemoveRange(0, old);
        if (_lastEval == 0) _lastEval = ms;
        if (ms - _lastEval < EveryMs || _rows.Count < 8 || ms - _rows[0].Ms < WindowMs * 0.8) return;
        _lastEval = ms;
        var now = Evaluate();
        // due conferme di fila allo stesso posto: un colpo di rumore non basta
        var ok = now.Where(h => _prev.Any(o => Overlap(o, h) > 0.6)).ToList();
        _prev = now;
        if (ok.Count > 0) Heard?.Invoke(ok);
    }

    static double Overlap(SsbHit a, SsbHit b) => (Math.Min(a.HiHz, b.HiHz) - Math.Max(a.LoHz, b.LoHz)) / Math.Min(a.HiHz - a.LoHz, b.HiHz - b.LoHz);

    List<SsbHit> Evaluate()
    {
        var res = new List<SsbHit>();
        var rows = _rows.Select(r => r.P).ToList();
        Mean(rows); Noise();
        // scariche: righe in cui sale tutta la banda insieme non contano
        var level = rows.Select(r => RowLevel(r)).ToArray();
        var lv = (double[])level.Clone(); Array.Sort(lv); double med = Math.Max(lv[lv.Length / 2], 1e-30);
        var good = rows.Where((_, i) => level[i] < med * 1.6).ToList();
        if (good.Count < rows.Count) { if (good.Count < rows.Count * 0.6) return res; rows = good; Mean(rows); Noise(); }

        int side = (int)(1500 / _cellHz), gap = Math.Max(1, (int)(GapHz / _cellHz));
        var occ = new bool[_cells];
        for (int c = 0; c < _cells; c++)
        {
            if (_mean[c] < 2 * _noise[c]) continue;
            float pk = 0; for (int j = Math.Max(0, c - side); j <= Math.Min(_cells - 1, c + side); j++) pk = Math.Max(pk, _mean[j]);
            occ[c] = _mean[c] > pk * 0.0032f;   // −25 dB dal massimo vicino: gli spruzzi di una stazione forte restano fuori
        }
        for (int c = 0; c < _cells; c++)
        {
            if (!occ[c]) continue;
            int a = c, b = c;
            for (int j = c + 1; j < _cells && j - b <= gap; j++) if (occ[j]) b = j;
            c = b;
            foreach (var (x, y) in Split(rows, a, b)) if (Check(rows, occ, x, y) is { } h) res.Add(h);
        }
        return res;
    }

    void Mean(List<float[]> rows)
    {
        Array.Clear(_mean);
        foreach (var r in rows) for (int c = 0; c < _cells; c++) _mean[c] += r[c];
        for (int c = 0; c < _cells; c++) _mean[c] /= rows.Count;
    }

    /// <summary>Rumore: 25° percentile della media, a blocchi di 25 kHz uniti da una retta (il filtro dell'SDR non è piatto).</summary>
    void Noise()
    {
        int blocks = Math.Max(1, (int)Math.Round(_rate / NoiseBlockHz)); double w = (double)_cells / blocks;
        var n = new double[blocks];
        for (int k = 0; k < blocks; k++)
        {
            int a = Math.Max(0, (int)((k - 0.5) * w)), b = Math.Min(_cells, (int)((k + 1.5) * w));
            Array.Copy(_mean, a, _sort, 0, b - a); Array.Sort(_sort, 0, b - a);
            n[k] = Math.Max(_sort[(b - a) / 4], 1e-30f);
        }
        for (int c = 0; c < _cells; c++)
        {
            double x = Math.Clamp((c + 0.5) / w - 0.5, 0, blocks - 1); int i = Math.Min((int)x, Math.Max(0, blocks - 2)); double f = x - i;
            _noise[c] = (float)(blocks == 1 ? n[0] : n[i] * (1 - f) + n[i + 1] * f);
        }
    }

    double RowLevel(float[] r)
    {
        int step = Math.Max(1, _cells / 1000), m = 0;
        for (int c = 0; c < _cells; c += step) _sort[m++] = r[c] / _noise[c];
        Array.Sort(_sort, 0, m);
        return _sort[m / 5];
    }

    /// <summary>Stazioni attaccate: si taglia dove i due lati non salgono e scendono insieme.</summary>
    IEnumerable<(int A, int B)> Split(List<float[]> rows, int a, int b)
    {
        int w = (int)(MaxWidth / _cellHz), q = Math.Max(2, (int)(500 / _cellHz)), min = (int)(MinWidth / _cellHz);
        if (b - a + 1 <= w) { yield return (a, b); yield break; }
        if (b - a + 1 > w * 12) yield break;   // decine di kHz tutte occupate: radar o disturbo, non voci
        int start = a;
        while (b - start + 1 > w)
        {
            int best = -1; double bc = 0.35;
            for (int c = start + min; c <= Math.Min(start + w, b - 1); c++)
            {
                double r = Correlation(rows, Math.Max(start, c - q), c - 1, c, Math.Min(b, c + q - 1));
                if (r < bc) { bc = r; best = c; }
            }
            if (best < 0) yield break;   // un solo segnale più largo di una voce
            yield return (start, best - 1);
            start = best;
        }
        yield return (start, b);
    }

    double[] Envelope(List<float[]> rows, int a, int b)
    {
        double n = 0; for (int c = a; c <= b; c++) n += _noise[c];
        return rows.Select(r => { double s = 0; for (int c = a; c <= b; c++) s += r[c]; return 10 * Math.Log10(Math.Max(s / n, 0.3)); }).ToArray();
    }

    double Correlation(List<float[]> rows, int a, int b, int c, int d)
    {
        var x = Envelope(rows, a, b); var y = Envelope(rows, c, d);
        double mx = x.Average(), my = y.Average(), sxy = 0, sxx = 0, syy = 0;
        for (int i = 0; i < x.Length; i++) { sxy += (x[i] - mx) * (y[i] - my); sxx += (x[i] - mx) * (x[i] - mx); syy += (y[i] - my) * (y[i] - my); }
        return sxx * syy <= 0 ? 0 : sxy / Math.Sqrt(sxx * syy);
    }

    SsbHit? Check(List<float[]> rows, bool[] occ, int a, int b)
    {
        while (a < b && !occ[a]) a++; while (b > a && !occ[b]) b--;
        double width = (b - a + 1) * _cellHz;
        if (width < MinWidth || width > MaxWidth || a < _cells / 50 || b > _cells - 1 - _cells / 50) return null;
        int full = 0; double p = 0, n = 0;
        for (int c = a; c <= b; c++) { if (occ[c]) full++; p += _mean[c]; n += _noise[c]; }
        double snr = 10 * Math.Log10(Math.Max(p / n - 1, 1e-3));
        if (full < (b - a + 1) * 0.7 || snr < MinSnrDb) return null;
        // sillabe: la potenza deve salire e scendere di molto, più volte nella finestra
        var e = Envelope(rows, a, b); var s = (double[])e.Clone(); Array.Sort(s);
        double lo = s[s.Length / 10], hi = s[s.Length * 9 / 10];
        if (hi - lo < 4.5) return null;
        int cross = 0; bool up = e[0] > (lo + hi) / 2; double h1 = lo + (hi - lo) * 0.6, h0 = lo + (hi - lo) * 0.4;
        foreach (var v in e) { if (!up && v > h1) { up = true; cross++; } else if (up && v < h0) { up = false; cross++; } }
        if (cross < 4) return null;
        if (IqImages)
        {
            int ma = _cells - 1 - b, mb = _cells - 1 - a;   // specchio rispetto al centro
            if (mb < a || ma > b)
            {
                double m = 0; for (int c = ma; c <= mb; c++) m += _mean[c];
                if (m > p * 100 && Correlation(rows, a, b, ma, mb) > 0.8) return null;
            }
        }
        double lo0 = _center - _rate / 2;
        return new SsbHit(lo0 + a * _cellHz, lo0 + (b + 1) * _cellHz, snr);
    }
}
