// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Sdr;

/// <summary>
/// Riduce la velocità dell'IQ di un fattore intero senza spostare il centro: filtro passa-basso FIR (sinc con finestra
/// di Blackman) calcolato solo sui campioni che escono. Serve allo skimmer con l'IC-7610: da 1,92 MS/s a 480 kS/s
/// (±240 kHz intorno alla frequenza della radio, pulito fino a circa ±190 kHz) costa un quarto delle FFT.
/// </summary>
public sealed class IqDecimator
{
    public int Factor { get; }
    readonly float[] _h, _ri, _rq;
    int _pos, _phase;
    float[] _oi = Array.Empty<float>(), _oq = Array.Empty<float>();

    public IqDecimator(int factor, int taps = 95)
    {
        if (factor < 1) throw new ArgumentOutOfRangeException(nameof(factor));
        Factor = factor;
        taps |= 1;
        _h = new float[taps]; _ri = new float[2 * taps]; _rq = new float[2 * taps];   // ogni campione due volte: gli ultimi «taps» sono sempre in fila
        double fc = 0.4 / factor, sum = 0;   // taglio a 0,8 della nuova metà banda (in frazioni della frequenza d'ingresso)
        int m = taps / 2;
        for (int k = 0; k < taps; k++)
        {
            int x = k - m;
            double sinc = x == 0 ? 2 * fc : Math.Sin(2 * Math.PI * fc * x) / (Math.PI * x);
            double w = 0.42 - 0.5 * Math.Cos(2 * Math.PI * k / (taps - 1)) + 0.08 * Math.Cos(4 * Math.PI * k / (taps - 1));
            _h[k] = (float)(sinc * w); sum += _h[k];
        }
        for (int k = 0; k < taps; k++) _h[k] = (float)(_h[k] / sum);
    }

    /// <summary>Filtra e decima <paramref name="n"/> campioni; il risultato va a <paramref name="output"/> (buffer riusato: copiarlo).</summary>
    public void Process(float[] i, float[] q, int n, Action<float[], float[], int> output)
    {
        if (Factor == 1) { output(i, q, n); return; }
        int max = n / Factor + 1;
        if (_oi.Length < max) { _oi = new float[max]; _oq = new float[max]; }
        int taps = _h.Length, o = 0;
        for (int k = 0; k < n; k++)
        {
            _ri[_pos] = _ri[_pos + taps] = i[k]; _rq[_pos] = _rq[_pos + taps] = q[k];
            if (++_pos == taps) _pos = 0;
            if (++_phase < Factor) continue;
            _phase = 0;
            _oi[o] = Radix2Fft.Dot(_h, _ri.AsSpan(_pos, taps));   // dal più vecchio
            _oq[o] = Radix2Fft.Dot(_h, _rq.AsSpan(_pos, taps)); o++;
        }
        if (o > 0) output(_oi, _oq, o);
    }
}
