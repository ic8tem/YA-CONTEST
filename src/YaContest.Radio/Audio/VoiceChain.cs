namespace YaContest.Radio.Audio;

/// <summary>
/// Lavorazione dei messaggi vocali come in WavPTT (IC8TEM): compressore 2:1, filtro passa banda
/// (Butterworth del 4° ordine per lato), volume logaritmico fino a ×1000 e limitazione dei picchi.
/// </summary>
public static class VoiceChain
{
    /// <summary>Voci del filtro (indice = modo).</summary>
    public static readonly string[] FilterNames = { "Nessun filtro", "300–2700 Hz", "500–2400 Hz", "500–2100 Hz" };
    static readonly (double lo, double hi)[] Bands = { (0, 0), (300, 2700), (500, 2400), (500, 2100) };

    /// <summary>Amplificazione con il cursore tutto a destra.</summary>
    public const double MaxGain = 1000.0;

    /// <summary>Cursore 0..100 logaritmico: 0 = silenzio, poi 1000^(v/100) (passi uguali in dB).</summary>
    public static double GainOf(int vol) => vol <= 0 ? 0 : Math.Pow(MaxGain, Math.Min(vol, 100) / 100.0);

    /// <summary>Testo del volume: «×3,2 (+10 dB)».</summary>
    public static string GainText(int vol)
    {
        var g = GainOf(vol);
        return g <= 0 ? "silenzio" : $"×{g:0.#} ({20 * Math.Log10(g):+0;-0;0} dB)";
    }

    /// <summary>Schema: compressore → filtro → amplificazione → limitazione dei picchi.</summary>
    public static float[] Process(float[] x, int rate, int volume, int filterMode, int compDb)
    {
        var y = new double[x.Length];
        for (int i = 0; i < x.Length; i++) y[i] = x[i];
        if (compDb > 0) Compress(y, rate, Math.Clamp(compDb, 3, 13));
        if (filterMode is > 0 and < 4 && rate > 2 * Bands[filterMode].hi) BandPass(y, rate, Bands[filterMode].lo, Bands[filterMode].hi);
        var g = GainOf(volume);
        var o = new float[y.Length];
        for (int i = 0; i < y.Length; i++) o[i] = (float)Math.Clamp(y[i] * g, -1.0, 1.0);
        return o;
    }

    /// <summary>Silenzio prima del messaggio (ritardo tra PTT e voce).</summary>
    public static float[] PrependSilence(float[] x, int rate, int ms)
    {
        int n = Math.Max(0, ms) * rate / 1000;
        if (n == 0) return x;
        var o = new float[n + x.Length];
        Array.Copy(x, 0, o, n, x.Length);
        return o;
    }

    /// <summary>Conversione di frequenza lineare.</summary>
    public static float[] Resample(float[] x, int inRate, int outRate)
    {
        if (inRate == outRate || x.Length < 2) return x;
        int n = (int)((long)x.Length * outRate / inRate);
        var o = new float[n];
        double step = (double)inRate / outRate;
        for (int k = 0; k < n; k++)
        {
            double p = k * step; int i = (int)p; double t = p - i;
            o[k] = i + 1 < x.Length ? (float)(x[i] * (1 - t) + x[i + 1] * t) : x[^1];
        }
        return o;
    }

    sealed class Biquad
    {
        double b0, b1, b2, a1, a2, x1, x2, y1, y2;
        public Biquad(bool highpass, double fs, double f0, double q)
        {
            double w0 = 2 * Math.PI * f0 / fs, cw = Math.Cos(w0), alpha = Math.Sin(w0) / (2 * q), a0 = 1 + alpha;
            a1 = -2 * cw / a0; a2 = (1 - alpha) / a0;
            if (highpass) { b0 = (1 + cw) / 2 / a0; b1 = -(1 + cw) / a0; }
            else { b0 = (1 - cw) / 2 / a0; b1 = (1 - cw) / a0; }
            b2 = b0;
        }
        public void Run(double[] x)
        {
            for (int i = 0; i < x.Length; i++)
            {
                double v = x[i], y = b0 * v + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
                x2 = x1; x1 = v; y2 = y1; y1 = y; x[i] = y;
            }
        }
    }

    /// <summary>Passa-alto lo + passa-basso hi, Butterworth del 4° ordine ciascuno.</summary>
    public static void BandPass(double[] x, double fs, double lo, double hi)
    {
        foreach (var q in new[] { 0.5411961, 1.3065630 })
        {
            new Biquad(true, fs, lo, q).Run(x);
            new Biquad(false, fs, hi, q).Run(x);
        }
    }

    /// <summary>
    /// Compressore 2:1 con soglia 2·db sotto il picco dell'inviluppo (attacco 5 ms, rilascio 150 ms):
    /// i picchi più forti scendono di db dB, poi +db dB di recupero.
    /// </summary>
    public static void Compress(double[] x, double fs, double db)
    {
        int n = x.Length; if (n == 0) return;
        double atk = Math.Exp(-1 / (0.005 * fs)), rel = Math.Exp(-1 / (0.150 * fs));
        var env = new double[n]; double e = 0, emax = 0;
        for (int i = 0; i < n; i++)
        {
            double a = Math.Abs(x[i]);
            e = a > e ? atk * e + (1 - atk) * a : rel * e + (1 - rel) * a;
            env[i] = e; emax = Math.Max(emax, e);
        }
        if (emax <= 0) return;
        double thr = emax * Math.Pow(10, -2 * db / 20), makeup = Math.Pow(10, db / 20);
        for (int i = 0; i < n; i++)
        {
            double g = makeup;
            if (env[i] > thr) g *= Math.Pow(10, -0.5 * (20 * Math.Log10(env[i] / thr)) / 20);
            x[i] *= g;
        }
    }
}
