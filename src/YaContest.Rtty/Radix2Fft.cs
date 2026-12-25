// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Rtty;

/// <summary>FFT complessa sul posto, lunghezza potenza di 2 (skimmer CW e RTTY).</summary>
public sealed class Radix2Fft
{
    readonly int _n; readonly float[] _wr, _wi;

    public Radix2Fft(int n)
    {
        if (n < 2 || (n & (n - 1)) != 0) throw new ArgumentOutOfRangeException(nameof(n));
        _n = n; _wr = new float[n / 2]; _wi = new float[n / 2];
        for (int k = 0; k < n / 2; k++) { _wr[k] = (float)Math.Cos(-2 * Math.PI * k / n); _wi[k] = (float)Math.Sin(-2 * Math.PI * k / n); }
    }

    public void Run(float[] re, float[] im)
    {
        int n = _n;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) { (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]); }
        }
        for (int len = 2; len <= n; len <<= 1)
        {
            int step = n / len;
            for (int i = 0; i < n; i += len)
                for (int k = 0; k < len / 2; k++)
                {
                    float cr = _wr[k * step], ci = _wi[k * step];
                    int a = i + k, b = a + len / 2;
                    float tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                    re[b] = re[a] - tr; im[b] = im[a] - ti; re[a] += tr; im[a] += ti;
                }
        }
    }
}
