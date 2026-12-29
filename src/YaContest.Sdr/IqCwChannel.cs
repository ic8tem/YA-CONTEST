// YA-CONTEST — GPL-3.0-or-later
// Canale CW ricavato dall'IQ dell'SDR: il segnale alla frequenza della radio (offset dal centro dell'SDR) si porta in
// banda base, si filtra stretto, si decima e si rimette alla nota del CW (pitch), come lo darebbe una radio in CW.
// L'uscita è audio mono alla frequenza scelta (12 kHz come la cattura del decodificatore CW).
namespace YaContest.Sdr;

public sealed class IqCwChannel
{
    readonly double _inRate, _outRate;
    readonly int _decim;
    readonly double[] _taps;
    readonly double[] _hi, _hq;
    int _hp;
    double _ncoPh, _ncoStep, _bfoPh, _bfoStep;
    double _frac;                 // posizione frazionaria del ricampionatore lineare
    double _lastI, _lastQ, _curI, _curQ;
    int _phase;                   // contatore della decimazione intera
    readonly List<float> _out = new();

    /// <param name="inRate">campioni/s dell'IQ</param>
    /// <param name="offsetHz">frequenza del segnale meno centro dell'SDR (Hz)</param>
    /// <param name="pitchHz">nota del CW in uscita</param>
    /// <param name="bandwidthHz">larghezza del filtro (500 Hz di serie)</param>
    public IqCwChannel(double inRate, double offsetHz, double pitchHz = 600, double outRate = 12000, double bandwidthHz = 500)
    {
        _inRate = inRate; _outRate = outRate;
        // decimazione intera fino a non meno di 2× l'uscita, poi ricampionamento lineare
        _decim = Math.Max(1, (int)Math.Floor(inRate / (outRate * 2)));
        var mid = inRate / _decim;
        // FIR passa-basso (finestra di Blackman) con taglio a metà banda, calcolato alla frequenza d'ingresso
        int n = Math.Clamp((int)(4 * inRate / Math.Max(200, bandwidthHz)) | 1, 63, 2047);
        _taps = new double[n];
        double fc = Math.Min(bandwidthHz / 2, mid / 2 * 0.9) / inRate, sum = 0;
        for (int i = 0; i < n; i++)
        {
            int k = i - n / 2;
            var sinc = k == 0 ? 2 * fc : Math.Sin(2 * Math.PI * fc * k) / (Math.PI * k);
            var w = 0.42 - 0.5 * Math.Cos(2 * Math.PI * i / (n - 1)) + 0.08 * Math.Cos(4 * Math.PI * i / (n - 1));
            _taps[i] = sinc * w; sum += _taps[i];
        }
        for (int i = 0; i < n; i++) _taps[i] /= sum;
        _hi = new double[2 * n]; _hq = new double[2 * n];   // ogni campione due volte: gli ultimi n sono sempre in fila
        Offset = offsetHz;
        _bfoStep = 2 * Math.PI * pitchHz / outRate;
        _midRate = mid;
    }

    readonly double _midRate;

    /// <summary>Frequenza del segnale rispetto al centro dell'SDR (si aggiorna quando si gira la manopola).</summary>
    public double Offset { get => _ncoStep * _inRate / (2 * Math.PI) * -1; set => _ncoStep = -2 * Math.PI * value / _inRate; }

    public double OutRate => _outRate;

    /// <summary>Elabora un blocco IQ e restituisce l'audio prodotto.</summary>
    public float[] Process(float[] i, float[] q, int n)
    {
        _out.Clear();
        int nt = _taps.Length;
        // oscillatore: seno e coseno esatti ogni 64 campioni, in mezzo si ruota (su 1–2 MS/s seno e coseno pesano)
        double step = _ncoStep, rc = Math.Cos(step), rs = Math.Sin(step), nc = 1, ns = 0;
        for (int k = 0; k < n; k++)
        {
            // mixer: segnale a offset → 0 Hz
            if ((k & 63) == 0) { nc = Math.Cos(_ncoPh); ns = Math.Sin(_ncoPh); }
            double c = nc, s = ns;
            nc = c * rc - s * rs; ns = c * rs + s * rc;
            _ncoPh += step; if (_ncoPh > Math.PI) _ncoPh -= 2 * Math.PI; else if (_ncoPh < -Math.PI) _ncoPh += 2 * Math.PI;
            double xi = i[k] * c - q[k] * s, xq = i[k] * s + q[k] * c;
            _hi[_hp] = _hi[_hp + nt] = xi; _hq[_hp] = _hq[_hp + nt] = xq;
            if (++_hp == nt) _hp = 0;
            if (++_phase < _decim) continue;
            _phase = 0;
            double yi = Radix2Fft.Dot(_taps, _hi.AsSpan(_hp, nt)), yq = Radix2Fft.Dot(_taps, _hq.AsSpan(_hp, nt));
            _lastI = _curI; _lastQ = _curQ; _curI = yi; _curQ = yq;
            // ricampionamento lineare da _midRate a _outRate, poi BFO: Re{x·e^{jωt}} mette il segnale alla nota del CW
            while (_frac < 1)
            {
                double ii = _lastI + (_curI - _lastI) * _frac, qq = _lastQ + (_curQ - _lastQ) * _frac;
                _out.Add((float)(ii * Math.Cos(_bfoPh) - qq * Math.Sin(_bfoPh)));
                _bfoPh += _bfoStep; if (_bfoPh > Math.PI) _bfoPh -= 2 * Math.PI;
                _frac += _midRate / _outRate;
            }
            _frac -= 1;
        }
        return _out.ToArray();
    }
}

/// <summary>
/// Transverter: la radio (o l'SDR) lavora sulla frequenza intermedia, il log e i contest sulla frequenza vera.
/// RF = IF + LO per la conversione in su (es. 144 MHz con IF 28 MHz e LO 116 MHz); con l'oscillatore sopra si inverte.
/// </summary>
public sealed record Transverter(bool Enabled, double LoHz, bool Inverted = false)
{
    public static readonly Transverter None = new(false, 0);

    public double ToRf(double ifHz) => !Enabled ? ifHz : Inverted ? LoHz - ifHz : ifHz + LoHz;
    public double ToIf(double rfHz) => !Enabled ? rfHz : Inverted ? LoHz - rfHz : rfHz - LoHz;
}
