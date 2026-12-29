// YA-CONTEST — GPL-3.0-or-later
// Un canale stretto dall'I/Q largo, leggero perché se ne aprono molti insieme (skimmer RTTY): oscillatore, filtro CIC del
// 3° ordine che decima a circa 12 kHz, filtro FIR stretto, e uscita audio reale con il centro del canale a una nota scelta.
namespace YaContest.Rtty;

public sealed class IqNarrowChannel
{
    const double Scale = 1 << 24;
    readonly double _inRate;
    readonly int _r;
    readonly double _norm;
    long _i1, _i2, _i3, _q1, _q2, _q3, _ci1, _ci2, _ci3, _cq1, _cq2, _cq3;   // interi: l'accumulo non perde precisione
    double _c = 1, _s, _rc, _rs, _offset;                                    // oscillatore a fasore
    double _bc = 1, _bs; readonly double _brc, _brs;
    int _phase, _hp, _ren;
    readonly float[] _taps, _hi, _hq;
    float[] _out = Array.Empty<float>();

    public double OutRate { get; }

    public IqNarrowChannel(double inRate, double offsetHz, double centreToneHz, double bandwidthHz, double targetRate = 12000)
    {
        _inRate = inRate;
        _r = Math.Max(1, (int)Math.Round(inRate / targetRate));
        OutRate = inRate / _r;
        _norm = 1 / (Scale * _r * (double)_r * _r);
        int n = Math.Clamp((int)(4.5 * OutRate / bandwidthHz) | 1, 31, 511);
        _taps = new float[n]; _hi = new float[2 * n]; _hq = new float[2 * n];   // ogni campione due volte: gli ultimi n sono sempre in fila
        double fc = bandwidthHz / 2 / OutRate, sum = 0;
        for (int k = 0; k < n; k++)
        {
            int x = k - n / 2;
            double sinc = x == 0 ? 2 * fc : Math.Sin(2 * Math.PI * fc * x) / (Math.PI * x);
            double w = 0.42 - 0.5 * Math.Cos(2 * Math.PI * k / (n - 1)) + 0.08 * Math.Cos(4 * Math.PI * k / (n - 1));
            _taps[k] = (float)(sinc * w); sum += _taps[k];
        }
        for (int k = 0; k < n; k++) _taps[k] = (float)(_taps[k] / sum);
        double b = 2 * Math.PI * centreToneHz / OutRate; _brc = Math.Cos(b); _brs = Math.Sin(b);
        Offset = offsetHz;
    }

    /// <summary>Centro del canale rispetto al centro dell'I/Q (Hz).</summary>
    public double Offset
    {
        get => _offset;
        set { _offset = value; double a = -2 * Math.PI * value / _inRate; _rc = Math.Cos(a); _rs = Math.Sin(a); }
    }

    /// <summary>Elabora un blocco; il risultato vale fino alla chiamata dopo.</summary>
    public ReadOnlySpan<float> Process(float[] i, float[] q, int n)
    {
        int max = n / _r + 2, o = 0, nt = _taps.Length;
        if (_out.Length < max) _out = new float[max];
        for (int k = 0; k < n; k++)
        {
            double xi = i[k] * _c - q[k] * _s, xq = i[k] * _s + q[k] * _c;
            double nc = _c * _rc - _s * _rs; _s = _c * _rs + _s * _rc; _c = nc;
            unchecked
            {
                _i1 += (long)(xi * Scale); _i2 += _i1; _i3 += _i2;
                _q1 += (long)(xq * Scale); _q2 += _q1; _q3 += _q2;
            }
            if (++_phase < _r) continue;
            _phase = 0;
            if (++_ren >= 256) { _ren = 0; double g = 1 / Math.Sqrt(_c * _c + _s * _s); _c *= g; _s *= g; g = 1 / Math.Sqrt(_bc * _bc + _bs * _bs); _bc *= g; _bs *= g; }
            long a, b;
            unchecked
            {
                a = _i3 - _ci1; _ci1 = _i3; b = a - _ci2; _ci2 = a; a = b - _ci3; _ci3 = b; _hi[_hp] = _hi[_hp + nt] = (float)(a * _norm);
                a = _q3 - _cq1; _cq1 = _q3; b = a - _cq2; _cq2 = a; a = b - _cq3; _cq3 = b; _hq[_hp] = _hq[_hp + nt] = (float)(a * _norm);
            }
            if (++_hp == nt) _hp = 0;
            float yi = Radix2Fft.Dot(_taps, _hi.AsSpan(_hp, nt)), yq = Radix2Fft.Dot(_taps, _hq.AsSpan(_hp, nt));
            _out[o++] = (float)(yi * _bc - yq * _bs);
            double bc = _bc * _brc - _bs * _brs; _bs = _bc * _brs + _bs * _brc; _bc = bc;
        }
        return _out.AsSpan(0, o);
    }
}
