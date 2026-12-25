// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW e RTTY su qualunque sorgente I/Q del panadapter (SDRplay, IC-7610, TCI, ExtIO): riduce l'I/Q troppo largo,
// li accende e spegne uno per uno, e li azzera quando il centro si sposta. Usato dal programma e dal modulo VHF.
using YaContest.Rtty;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.Panadapter;

/// <summary>Quali skimmer servono adesso e con quali limiti.</summary>
public sealed record SkimmerWant(bool Cw, bool Rtty, int CwChannels = 24, double MinSnrDb = 10, int RttyChannels = 8, bool Inverted = false);

public sealed class SkimmerSet : IDisposable
{
    sealed record State(double InRate, bool Inverted, IqDecimator? Dec, CwSkimmer? Cw, RttySkimmer? Rtty);
    volatile State? _st;
    double _center = double.NaN;

    /// <summary>Nominativo (modo «CW» o «RTTY») e centro dell'I/Q (Hz) a cui si riferisce il suo offset; dal thread dello skimmer.</summary>
    public event Action<SkimmerSpot, string, double>? Spot;

    public bool Running => _st is { } s && (s.Cw != null || s.Rtty != null);

    /// <summary>Fino a 1 MS/s si guarda tutto; oltre, circa 500 kS/s intorno al centro (IC-7610: ±240 kHz).</summary>
    public static int Decimation(double rate) => rate > 1e6 ? (int)Math.Ceiling(rate / 500e3) : 1;

    /// <summary>Accende, spegne o aggiorna (thread dell'interfaccia, ogni 2 s): <paramref name="rate"/> 0 = sorgente chiusa.</summary>
    public void Update(double rate, SkimmerWant w)
    {
        var s = _st;
        bool cw = w.Cw && rate >= 8000, ry = w.Rtty && rate >= 12000;
        bool same = s != null && Math.Abs(s.InRate - rate) < 1 && s.Inverted == w.Inverted;
        if (!same || (s!.Cw != null) != cw || (s.Rtty != null) != ry)
        {
            var oldCw = s?.Cw; var oldRy = s?.Rtty;
            if (!cw && !ry) _st = null;
            else
            {
                int f = Decimation(rate); double r = rate / f;
                var nc = !cw ? null : same && oldCw != null ? oldCw : New(new CwSkimmer(r, Cw(w), Snr(w)));
                var nr = !ry ? null : same && oldRy != null ? oldRy : New(new RttySkimmer(r, Ry(w), Math.Max(6, Snr(w) - 2), true, w.Inverted));
                _st = new State(rate, w.Inverted, same ? s!.Dec : f > 1 ? new IqDecimator(f, 24 * f - 1) : null, nc, nr);
            }
            if (oldCw != null && _st?.Cw != oldCw) oldCw.Dispose();
            if (oldRy != null && _st?.Rtty != oldRy) oldRy.Dispose();
        }
        if (_st?.Cw is { } c) { c.MaxChannels = Cw(w); c.MinSnrDb = Snr(w); }
        if (_st?.Rtty is { } y) { y.MaxChannels = Ry(w); y.MinSnrDb = Math.Max(6, Snr(w) - 2); }
    }

    static int Cw(SkimmerWant w) => Math.Clamp(w.CwChannels, 4, 64);
    static int Ry(SkimmerWant w) => Math.Clamp(w.RttyChannels, 1, 16);
    static double Snr(SkimmerWant w) => Math.Clamp(w.MinSnrDb, 4, 30);

    CwSkimmer New(CwSkimmer k) { k.Spot += sp => { if (_st?.Cw == k) Spot?.Invoke(sp, "CW", Volatile.Read(ref _center)); }; return k; }
    RttySkimmer New(RttySkimmer k) { k.Spot += sp => { if (_st?.Rtty == k) Spot?.Invoke(sp, "RTTY", Volatile.Read(ref _center)); }; return k; }

    /// <summary>Campioni dal thread della sorgente, con campionamento e centro di adesso (se cambiano si riparte).</summary>
    public void Push(float[] i, float[] q, int n, double rate, double centerHz)
    {
        var s = _st;
        if (s == null || Math.Abs(s.InRate - rate) > 1) return;
        if (!(Math.Abs(_center - centerHz) < 1)) { Volatile.Write(ref _center, centerHz); s.Cw?.Retune(); s.Rtty?.Retune(); }
        void Out(float[] a, float[] b, int m) { s.Cw?.Push(a, b, m); s.Rtty?.Push(a, b, m); }
        if (s.Dec != null) s.Dec.Process(i, q, n, Out); else Out(i, q, n);
    }

    /// <summary>Riga di stato: canali aperti e nominativi trovati ("" se spenti).</summary>
    public string Status(int cwSpots, int rttySpots)
    {
        var s = _st; var l = new List<string>();
        if (s?.Cw is { } c) l.Add($"CW {c.Channels().Count} canali, {cwSpots} spot");
        if (s?.Rtty is { } r) l.Add($"RTTY {r.Channels().Count} canali, {rttySpots} spot");
        return l.Count == 0 ? "" : "skimmer " + string.Join(" · ", l);
    }

    public void Dispose() => Update(0, new SkimmerWant(false, false));
}

/// <summary>Apre la sorgente I/Q scelta fra quelle con il centro da sintonizzare (SDRplay, TCI, ExtIO).</summary>
public static class IqSources
{
    public const string Sdrplay = "sdrplay", Ic7610 = "ic7610", Tci = "tci", ExtIo = "extio";

    public static string Name(string source) => source switch { Ic7610 => "IC-7610", Tci => "TCI", ExtIo => "ExtIO", _ => "SDRplay" };

    /// <summary>Apre la sorgente; errori con il motivo in italiano. TCI ed ExtIO partono in un altro thread e riferiscono in <paramref name="status"/>.</summary>
    public static IIqSource Open(string source, double centerHz, IqSourceOptions o, Action<string> status)
    {
        if (source == Tci)
        {
            var t = new TciIq(o.TciAddress, o.TciReceiver, o.TciRate, centerHz);
            t.StatusChanged += status; status(t.Status);
            return t;
        }
        if (source == ExtIo)
        {
            var b = new BackgroundIqSource(centerHz, o.SdrRate, (c, st) =>
            {
                var x = ExtIoIq.Open(o.ExtIoDll, c, o.SdrRate, o.ExtIoGui, o.ExtIoSettingsFile);
                x.StatusChanged += st; st(x.Name);
                return x;
            });
            b.StatusChanged += status; status(b.Status);
            return b;
        }
        var s = new Sdrplay();
        s.Open(centerHz, o.SdrRate, Math.Clamp(o.GainReduction, 20, 59), Math.Clamp(o.Lna, 0, 9), o.Agc);
        return s;
    }

    /// <summary>
    /// Il centro va spostato? Con il LO fermo solo quando la frequenza esce dalla banda ricevuta; senza, anche per non stare
    /// sulla componente continua. Il ricevitore del TCI è quasi sempre la radio stessa: lì il centro lo decide lui.
    /// </summary>
    public static bool Recenter(double offHz, double rate, bool loLock) =>
        loLock ? Math.Abs(offHz) > rate * 0.45 : Math.Abs(offHz) > rate * 0.35 || Math.Abs(offHz) < 5000;

    /// <summary>Quanto sta a lato il centro (Hz): 25 kHz, meno se la banda ricevuta è stretta.</summary>
    public static double SideOffset(double rate) => Math.Min(25000, rate * 0.2);
}

public sealed record IqSourceOptions
{
    public double SdrRate { get; init; } = 192000;
    public int GainReduction { get; init; } = 40;
    public int Lna { get; init; } = 2;
    public bool Agc { get; init; }
    public string TciAddress { get; init; } = TciIq.DefaultAddress;
    public int TciReceiver { get; init; }
    public int TciRate { get; init; } = 192000;
    public string ExtIoDll { get; init; } = "";
    public bool ExtIoGui { get; init; } = true;
    public string? ExtIoSettingsFile { get; init; }
}
