// YA-CONTEST — GPL-3.0-or-later
// Lo stesso file è compilato anche in YaContest.Sdr (simbolo YA_SDR) per lo spettro del panadapter.
using System.Numerics;
using System.Runtime.InteropServices;

#if YA_SDR
namespace YaContest.Sdr;
#else
namespace YaContest.Rtty;
#endif

/// <summary>
/// FFT complessa sul posto, lunghezza potenza di 2 (skimmer CW e RTTY, panadapter). I coefficienti di ogni stadio stanno
/// in fila, così le farfalle si calcolano a gruppi con le istruzioni vettoriali della CPU: stesse operazioni, stessi risultati.
/// </summary>
#if YA_SDR
internal
#else
public
#endif
sealed class Radix2Fft
{
    readonly int _n;
    readonly float[] _wr, _wi;   // stadio con metà h: da h − 1, h valori
    readonly int[] _swap;        // coppie da scambiare (ordine a bit rovesciati)

    public Radix2Fft(int n)
    {
        if (n < 2 || (n & (n - 1)) != 0) throw new ArgumentOutOfRangeException(nameof(n));
        _n = n; _wr = new float[n - 1]; _wi = new float[n - 1];
        for (int h = 1; h < n; h <<= 1)
        {
            int step = n / (2 * h);
            for (int k = 0; k < h; k++) { double a = -2 * Math.PI * (k * step) / n; _wr[h - 1 + k] = (float)Math.Cos(a); _wi[h - 1 + k] = (float)Math.Sin(a); }
        }
        var sw = new List<int>(n);
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) { sw.Add(i); sw.Add(j); }
        }
        _swap = sw.ToArray();
    }

    public void Run(float[] re, float[] im)
    {
        int n = _n;
        if (re.Length < n || im.Length < n) throw new ArgumentException("vettori più corti della FFT");
        var sw = _swap;
        for (int k = 0; k + 1 < sw.Length; k += 2)
        {
            int i = sw[k], j = sw[k + 1];
            (re[i], re[j]) = (re[j], re[i]); (im[i], im[j]) = (im[j], im[i]);
        }
        int vn = Vector<float>.Count;
        for (int h = 1; h < n; h <<= 1)
        {
            var wr = _wr.AsSpan(h - 1, h); var wi = _wi.AsSpan(h - 1, h);
            if (h >= vn)
            {
                var vwr = MemoryMarshal.Cast<float, Vector<float>>(wr); var vwi = MemoryMarshal.Cast<float, Vector<float>>(wi);
                for (int i = 0; i < n; i += 2 * h)
                {
                    var ar = MemoryMarshal.Cast<float, Vector<float>>(re.AsSpan(i, h)); var ai = MemoryMarshal.Cast<float, Vector<float>>(im.AsSpan(i, h));
                    var br = MemoryMarshal.Cast<float, Vector<float>>(re.AsSpan(i + h, h)); var bi = MemoryMarshal.Cast<float, Vector<float>>(im.AsSpan(i + h, h));
                    for (int k = 0; k < vwr.Length && k < ar.Length && k < ai.Length && k < br.Length && k < bi.Length && k < vwi.Length; k++)
                    {
                        Vector<float> cr = vwr[k], ci = vwi[k], xr = br[k], xi = bi[k], yr = ar[k], yi = ai[k];
                        var tr = xr * cr - xi * ci; var ti = xr * ci + xi * cr;
                        br[k] = yr - tr; bi[k] = yi - ti; ar[k] = yr + tr; ai[k] = yi + ti;
                    }
                }
                continue;
            }
            for (int i = 0; i < n; i += 2 * h)
                for (int k = 0; k < h; k++)
                {
                    float cr = wr[k], ci = wi[k];
                    int a = i + k, b = a + h;
                    float tr = re[b] * cr - im[b] * ci, ti = re[b] * ci + im[b] * cr;
                    re[b] = re[a] - tr; im[b] = im[a] - ti; re[a] += tr; im[a] += ti;
                }
        }
    }

    /// <summary>d = a · b, elemento per elemento.</summary>
    public static void Multiply(ReadOnlySpan<float> a, ReadOnlySpan<float> b, Span<float> d)
    {
        int n = d.Length, k = 0, vn = Vector<float>.Count;
        for (; k + vn <= n; k += vn) (new Vector<float>(a.Slice(k, vn)) * new Vector<float>(b.Slice(k, vn))).CopyTo(d.Slice(k, vn));
        for (; k < n; k++) d[k] = a[k] * b[k];
    }

    /// <summary>Somma dei prodotti (filtri FIR).</summary>
    public static float Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        int n = Math.Min(a.Length, b.Length), k = 0, vn = Vector<float>.Count;
        var s = Vector<float>.Zero;
        for (; k + vn <= n; k += vn) s += new Vector<float>(a.Slice(k, vn)) * new Vector<float>(b.Slice(k, vn));
        float r = Vector.Dot(s, Vector<float>.One);
        for (; k < n; k++) r += a[k] * b[k];
        return r;
    }

    /// <summary>Come sopra, in doppia precisione.</summary>
    public static double Dot(ReadOnlySpan<double> a, ReadOnlySpan<double> b)
    {
        int n = Math.Min(a.Length, b.Length), k = 0, vn = Vector<double>.Count;
        var s = Vector<double>.Zero;
        for (; k + vn <= n; k += vn) s += new Vector<double>(a.Slice(k, vn)) * new Vector<double>(b.Slice(k, vn));
        double r = Vector.Dot(s, Vector<double>.One);
        for (; k < n; k++) r += a[k] * b[k];
        return r;
    }
}
