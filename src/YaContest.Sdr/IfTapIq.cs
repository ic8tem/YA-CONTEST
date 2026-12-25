// YA-CONTEST — GPL-3.0-or-later
// SDR sulla presa IF della radio (per esempio l'Elecraft K3, IF a 8215 kHz): l'SDR resta fermo sulla IF e la frequenza vera
// di quello che riceve dipende da dove sta la radio. Questa sorgente avvolge l'SDR e dice sempre il centro come
// frequenza della radio, così spettro, clic, spot e skimmer lavorano già sulla frequenza vera. Vale anche per l'uscita
// «IF 12 kHz» delle Icom e per l'audio della radio, che sono la stessa cosa a frequenza più bassa.
namespace YaContest.Sdr;

/// <summary>Verso dello spettro sulla presa IF: dipende da dove sta l'oscillatore della radio, che può cambiare fra HF e 6 m.</summary>
public enum IfTapSide { Normal = 0, Inverted = 1, InvertedBelow50MHz = 2, InvertedFrom50MHz = 3 }

/// <summary>Frequenza vera di un segnale sulla IF: radio + (segnale − IF), o il contrario se lo spettro è rovesciato.</summary>
public static class IfTapMath
{
    public static bool Inverted(IfTapSide side, double rigHz) => side switch
    {
        IfTapSide.Inverted => true,
        IfTapSide.InvertedBelow50MHz => rigHz < 50e6,
        IfTapSide.InvertedFrom50MHz => rigHz >= 50e6,
        _ => false,
    };
    public static double ToRigHz(double sdrHz, double ifHz, double rigHz, bool inverted) => rigHz + (inverted ? ifHz - sdrHz : sdrHz - ifHz);
}

public sealed class IfTapIq : IIqSource
{
    readonly IIqSource _in;
    readonly object _lk = new();
    double _rig, _if; bool _inv;
    float[] _q = Array.Empty<float>();

    /// <param name="inner">L'SDR, già sintonizzato vicino alla IF: da qui non si sposta più.</param>
    /// <param name="ifHz">Frequenza (Hz) su cui la presa mette il segnale che la radio sta ascoltando.</param>
    public IfTapIq(IIqSource inner, double ifHz, double rigHz, bool inverted)
    {
        _in = inner; _if = ifHz; _rig = rigHz; _inv = inverted;
        inner.Samples += OnSamples;
    }

    public IIqSource Inner => _in;
    public double SampleRate => _in.SampleRate;
    /// <summary>Centro dello spettro come frequenza della radio (Hz), non dell'SDR.</summary>
    public double CenterHz { get { lock (_lk) return IfTapMath.ToRigHz(_in.CenterHz, _if, _rig, _inv); } }
    public event Action<float[], float[], int>? Samples;

    /// <summary>La radio si è spostata, o sono cambiati IF, correzione o verso. L'SDR non si tocca.</summary>
    public void Follow(double rigHz, double ifHz, bool inverted) { lock (_lk) { _rig = rigHz; _if = ifHz; _inv = inverted; } }

    /// <summary>Non si sposta: a muovere lo spettro è la radio.</summary>
    public bool SetCenterHz(double hz) => false;

    void OnSamples(float[] i, float[] q, int n)
    {
        var h = Samples;
        if (h == null) return;
        bool inv; lock (_lk) inv = _inv;
        if (!inv) { h(i, q, n); return; }
        if (_q.Length < n) _q = new float[n];
        for (int k = 0; k < n; k++) _q[k] = -q[k];   // spettro raddrizzato
        h(i, _q, n);
    }

    public void Dispose() { _in.Samples -= OnSamples; _in.Dispose(); }
}

/// <summary>
/// Audio reale di una scheda audio (o della rete) → I/Q intorno a <see cref="CenterHz"/> (Hz audio), più lento di un fattore
/// intero. Con centro 12 kHz è l'uscita IF delle Icom; con centro 1,6 kHz è lo spettro dell'audio della radio.
/// </summary>
public sealed class RealToIq : IIqSource
{
    readonly double _target;
    IqDecimator? _dec; int _inRate; double _ph;
    float[] _i = Array.Empty<float>(), _q = Array.Empty<float>();
    readonly Action? _close;
    double _rate;

    /// <param name="outRate">Campioni al secondo voluti in uscita: si usa il divisore intero più vicino.</param>
    public RealToIq(double centerHz, double outRate, Action? close = null) { CenterHz = centerHz; _target = outRate; _rate = outRate; _close = close; }

    public double SampleRate => Volatile.Read(ref _rate);
    public double CenterHz { get; }
    public bool SetCenterHz(double hz) => false;
    public event Action<float[], float[], int>? Samples;

    public void Push(float[] x, int n, int rate)
    {
        if (n <= 0 || rate <= 0) return;
        if (rate != _inRate)
        {
            _inRate = rate; _ph = 0;
            int f = Math.Max(1, (int)Math.Round(rate / _target));
            _dec = new IqDecimator(f, 32 * f + 1); Volatile.Write(ref _rate, (double)rate / f);
        }
        if (_i.Length < n) { _i = new float[n]; _q = new float[n]; }
        double step = -2 * Math.PI * CenterHz / rate;
        for (int k = 0; k < n; k++)
        {
            _i[k] = (float)(x[k] * Math.Cos(_ph)); _q[k] = (float)(x[k] * Math.Sin(_ph));
            _ph += step; if (_ph < -Math.PI) _ph += 2 * Math.PI;
        }
        _dec!.Process(_i, _q, n, (a, b, m) => Samples?.Invoke(a, b, m));
    }

    public void Dispose() => _close?.Invoke();
}

/// <summary>Dove sta la frequenza della radio nel suo audio: nota (Hz) che corrisponde alla frequenza letta e verso dello spettro.</summary>
public static class AudioAxis
{
    /// <param name="rawMode">Modo come lo chiama Hamlib (CW, CWR, USB, LSB, PKTLSB, RTTY…); vuoto = radio senza CAT.</param>
    /// <param name="mode">Modo del programma: CW, RTTY o altro.</param>
    public static (double NoteHz, bool Inverted) For(string rawMode, string mode, double rigHz, double pitchHz, double markHz)
    {
        switch (rawMode.ToUpperInvariant())
        {
            case "CW": return (pitchHz, false);
            case "CWR": return (pitchHz, true);
            case "RTTY": return (markHz, true);          // FSK: la radio dice il mark, in banda laterale inferiore
            case "RTTYR": return (markHz, false);
            case "LSB" or "PKTLSB": return (0, true);
            case { Length: > 0 }: return (0, false);
        }
        if (mode == "CW") return (pitchHz, false);
        if (mode == "RTTY") return (0, true);
        return (0, mode == "SSB" && rigHz < 10e6 && rigHz is < 5.2e6 or > 5.5e6);   // fonia: LSB sotto i 10 MHz, USB sopra e sui 60 m
    }
}

/// <summary>«Tara qui»: con una portante sintonizzata bene sulla radio, dove la si vede davvero sullo spettro.</summary>
public static class IfTapCalibration
{
    /// <summary>
    /// Frequenza (Hz) del segnale più forte entro <paramref name="halfHz"/> da <paramref name="expectedHz"/>, su una media di
    /// righe in dB; null se non spicca di almeno <paramref name="minDb"/> sul rumore lì intorno.
    /// </summary>
    public static double? Peak(float[] db, double centerHz, double rate, double expectedHz, double halfHz, double minDb = 10)
    {
        double bin = rate / db.Length; int mid = (int)Math.Round((expectedHz - centerHz) / bin + db.Length / 2.0), h = Math.Max(3, (int)(halfHz / bin));
        int a = Math.Max(1, mid - h), b = Math.Min(db.Length - 2, mid + h);
        if (b - a < 4) return null;
        int m = a; for (int k = a; k <= b; k++) if (db[k] > db[m]) m = k;
        var s = db[a..(b + 1)]; Array.Sort(s);
        if (db[m] - s[s.Length / 2] < minDb) return null;
        double l = db[m - 1], c = db[m], r = db[m + 1], den = l - 2 * c + r;
        return centerHz + IqSpectrum.BinOffsetHz(m, db.Length, rate) + (den < -1e-6 ? Math.Clamp(0.5 * (l - r) / den, -0.5, 0.5) : 0) * bin;
    }

    /// <summary>Correzione nuova della IF (Hz): quella di adesso più lo scarto, nel verso della IF.</summary>
    public static double Correction(double oldHz, double seenHz, double trueHz, bool inverted) => oldHz + (inverted ? trueHz - seenHz : seenHz - trueHz);
}
