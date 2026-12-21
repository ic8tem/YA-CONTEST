// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Sdr;

/// <summary>
/// Spettro largo per il panadapter: FFT complessa dell'IQ dell'SDR (finestra di Hann), potenza in dB, frequenze
/// negative a sinistra e positive a destra (bin 0 = centro − metà banda). Media di qualche FFT per riga, così le
/// righe escono a ~<see cref="RowsPerSecond"/> al secondo qualunque sia la velocità di campionamento.
/// </summary>
public sealed class IqSpectrum
{
    public int Size { get; }
    double _rps;
    /// <summary>Righe della cascata al secondo (si può cambiare mentre gira: vale dalla riga successiva).</summary>
    public double RowsPerSecond { get => _rps; set { _rps = Math.Clamp(value, 0.5, 100); _rate = 0; } }
    public event Action<float[]>? Row;

    readonly float[] _win, _re, _im, _bufI, _bufQ;
    readonly double[] _acc;
    int _fill, _frames, _framesPerRow;
    double _rate;

    public IqSpectrum(int size = 4096, double rowsPerSecond = 12)
    {
        if (size < 64 || (size & (size - 1)) != 0) throw new ArgumentException("la FFT vuole una potenza di 2", nameof(size));
        Size = size; _rps = Math.Clamp(rowsPerSecond, 0.5, 100);
        _win = new float[size]; _re = new float[size]; _im = new float[size]; _bufI = new float[size]; _bufQ = new float[size];
        _acc = new double[size];
        for (int i = 0; i < size; i++) _win[i] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (size - 1)));
    }

    /// <summary>Campioni IQ dall'SDR (thread del flusso).</summary>
    public void Push(float[] i, float[] q, int n, double sampleRate)
    {
        if (sampleRate != _rate) { _rate = sampleRate; _framesPerRow = Math.Max(1, (int)Math.Round(sampleRate / Size / RowsPerSecond)); _frames = 0; Array.Clear(_acc); }
        for (int k = 0; k < n; k++)
        {
            _bufI[_fill] = i[k]; _bufQ[_fill] = q[k];
            if (++_fill < Size) continue;
            _fill = 0;
            for (int j = 0; j < Size; j++) { _re[j] = _bufI[j] * _win[j]; _im[j] = _bufQ[j] * _win[j]; }
            Fft(_re, _im);
            for (int j = 0; j < Size; j++) _acc[j] += _re[j] * _re[j] + _im[j] * _im[j];
            if (++_frames < _framesPerRow) continue;
            var row = new float[Size];
            int half = Size / 2;
            double norm = 1.0 / _frames / ((double)Size * Size);
            for (int j = 0; j < Size; j++)
            {
                int src = (j + half) % Size;   // fftshift: negative a sinistra
                row[j] = (float)(10 * Math.Log10(_acc[src] * norm + 1e-20));
            }
            Array.Clear(_acc); _frames = 0;
            Row?.Invoke(row);
        }
    }

    /// <summary>Frequenza (Hz, relativa al centro dell'SDR) del bin <paramref name="bin"/> di una riga.</summary>
    public static double BinOffsetHz(int bin, int size, double rate) => (bin - size / 2.0) * rate / size;

    static void Fft(float[] re, float[] im)
    {
        int n = re.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) { (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]); }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = -2 * Math.PI / len;
            float wr = (float)Math.Cos(ang), wi = (float)Math.Sin(ang);
            for (int i = 0; i < n; i += len)
            {
                float cr = 1, ci = 0;
                for (int k = 0; k < len / 2; k++)
                {
                    int a = i + k, b = a + len / 2;
                    float tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                    re[b] = re[a] - tr; im[b] = im[a] - ti; re[a] += tr; im[a] += ti;
                    float ncr = cr * wr - ci * wi; ci = cr * wi + ci * wr; cr = ncr;
                }
            }
        }
    }
}
