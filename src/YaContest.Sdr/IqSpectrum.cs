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
    /// <summary>
    /// Potenza lineare per bin a ~<see cref="FastPerSecond"/> righe al secondo, qualunque sia la velocità della cascata: serve a
    /// chi guarda le sillabe. Null = non si calcola niente. Il vettore si riusa: va letto subito, sul thread del flusso.
    /// </summary>
    public Action<float[], double>? Fast { get; set; }
    public const double FastPerSecond = 16;
    /// <summary>Lente: lo spettro fine di una fetta stretta (spenta finché nessuno la chiede).</summary>
    public IqZoom Zoom { get; } = new();
    float[]? _fastAcc, _fastRow; int _fastFrames;

    readonly float[] _win, _re, _im, _bufI, _bufQ;
    readonly double[] _acc;
    readonly Radix2Fft _fft;
    int _fill, _frames, _framesPerRow;
    double _rate;

    public IqSpectrum(int size = 4096, double rowsPerSecond = 12)
    {
        if (size < 64 || (size & (size - 1)) != 0) throw new ArgumentException("la FFT vuole una potenza di 2", nameof(size));
        Size = size; _rps = Math.Clamp(rowsPerSecond, 0.5, 100);
        _win = new float[size]; _re = new float[size]; _im = new float[size]; _bufI = new float[size]; _bufQ = new float[size];
        _acc = new double[size]; _fft = new Radix2Fft(size);
        for (int i = 0; i < size; i++) _win[i] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (size - 1)));
    }

    /// <summary>Campioni IQ dall'SDR (thread del flusso).</summary>
    public void Push(float[] i, float[] q, int n, double sampleRate)
    {
        if (sampleRate != _rate) { _rate = sampleRate; _framesPerRow = Math.Max(1, (int)Math.Round(sampleRate / Size / RowsPerSecond)); _frames = 0; Array.Clear(_acc); }
        Zoom.Push(i, q, n, sampleRate, RowsPerSecond, sampleRate / Size);
        for (int k = 0; k < n;)
        {
            int m = Math.Min(Size - _fill, n - k);
            Array.Copy(i, k, _bufI, _fill, m); Array.Copy(q, k, _bufQ, _fill, m);
            k += m; _fill += m;
            if (_fill < Size) break;
            _fill = 0;
            Radix2Fft.Multiply(_bufI, _win, _re); Radix2Fft.Multiply(_bufQ, _win, _im);
            _fft.Run(_re, _im);
            for (int j = 0; j < Size; j++) _acc[j] += _re[j] * _re[j] + _im[j] * _im[j];
            if (Fast is { } fast) AddFast(fast, sampleRate); else _fastAcc = null;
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

    void AddFast(Action<float[], double> fast, double sampleRate)
    {
        if (_fastAcc == null) { _fastAcc = new float[Size]; _fastRow = new float[Size]; _fastFrames = 0; }
        var acc = _fastAcc;
        for (int j = 0; j < Size; j++) acc[j] += _re[j] * _re[j] + _im[j] * _im[j];
        if (++_fastFrames < Math.Max(1, (int)Math.Round(sampleRate / Size / FastPerSecond))) return;
        int half = Size / 2; float norm = (float)(1.0 / _fastFrames / ((double)Size * Size));
        for (int j = 0; j < Size; j++) _fastRow![j] = acc[(j + half) % Size] * norm;
        Array.Clear(acc); _fastFrames = 0;
        fast(_fastRow!, sampleRate);
    }

    /// <summary>Frequenza (Hz, relativa al centro dell'SDR) del bin <paramref name="bin"/> di una riga.</summary>
    public static double BinOffsetHz(int bin, int size, double rate) => (bin - size / 2.0) * rate / size;
}
