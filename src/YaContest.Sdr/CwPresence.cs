// YA-CONTEST — GPL-3.0-or-later
// C'è CW sulla banda? Si guarda solo lo spettro del panadapter: un segnale stretto, isolato, che va e viene molte volte in
// pochi secondi. Serve ad accendere lo skimmer, che poi legge davvero; portanti e digitali sono costanti, le voci larghe.
namespace YaContest.Sdr;

public sealed class CwPresence
{
    const double WindowMs = 4000, EveryMs = 1000, MaxBinHz = 130, SideHz = 900;
    /// <summary>Segnale/rumore minimo a tasto giù, nella cella (dB).</summary>
    public double MinSnrDb { get; set; } = 10;
    /// <summary>CW visto in due valutazioni di fila, sul thread di chi chiama <see cref="Push"/>.</summary>
    public event Action? Seen;

    readonly List<(long Ms, float[] P)> _rows = new();
    double _center = double.NaN, _rate; int _bins; long _last; HashSet<int> _prev = new();
    volatile bool _reset;

    public void Reset() => _reset = true;

    /// <summary>Una riga di spettro: potenza lineare per bin, centro e larghezza in Hz, orologio in millisecondi.</summary>
    public void Push(ReadOnlySpan<float> power, double centerHz, double rate, long ms)
    {
        if (power.Length < 64 || rate <= 0 || rate / power.Length > MaxBinHz) return;
        if (_reset || power.Length != _bins || Math.Abs(rate - _rate) > 1 || !(Math.Abs(centerHz - _center) < 1))
        { _reset = false; _rows.Clear(); _prev.Clear(); _bins = power.Length; _rate = rate; _center = centerHz; _last = ms; }
        if (_rows.Count > 0 && ms - _rows[^1].Ms < 45) return;
        // celle di circa 100 Hz
        int k = Math.Max(1, (int)Math.Round(100 / (rate / power.Length))), cells = power.Length / k;
        float[] p;
        if (_rows.Count > 0 && ms - _rows[0].Ms > WindowMs) { p = _rows[0].P; _rows.RemoveAt(0); } else p = new float[cells];
        for (int c = 0; c < cells; c++) { float s = 0; for (int j = c * k; j < (c + 1) * k; j++) s += power[j]; p[c] = s / k; }
        _rows.Add((ms, p));
        if (ms - _last < EveryMs || ms - _rows[0].Ms < WindowMs * 0.8 || _rows.Count < 20) return;
        _last = ms;
        var now = Find(cells, k * rate / power.Length);
        bool ok = now.Any(c => _prev.Contains(c) || _prev.Contains(c - 1) || _prev.Contains(c + 1));
        _prev = now;
        if (ok) Seen?.Invoke();
    }

    HashSet<int> Find(int cells, double cellHz)
    {
        var res = new HashSet<int>(); int n = _rows.Count, side = (int)Math.Ceiling(SideHz / cellHz), block = Math.Max(40, (int)(12500 / cellHz));
        var mean = new float[cells];
        foreach (var (_, p) in _rows) for (int c = 0; c < cells; c++) mean[c] += p[c] / n;
        var v = new float[n]; var sort = new float[n]; float[]? around = null; float noise = 0; int noiseAt = -1;
        double min = Math.Pow(10, MinSnrDb / 10);
        for (int c = Math.Max(side, cells / 50); c < cells - Math.Max(side, cells / 50); c++)
        {
            if (c / block != noiseAt)
            {
                noiseAt = c / block; int a = Math.Max(0, noiseAt * block - block / 2), b = Math.Min(cells, (noiseAt + 1) * block + block / 2);
                around = mean[a..b]; Array.Sort(around); noise = Math.Max(around[around.Length / 4], 1e-30f);
            }
            if (mean[c] < noise * 3 || mean[c] < mean[c - 1] || mean[c] < mean[c + 1]) continue;
            // stretto e isolato: attorno niente di confrontabile (una voce ha altre formanti vicino)
            bool alone = true;
            for (int d = 2; d <= side && alone; d++) if (d * cellHz > 150) alone = mean[c - d] < Math.Max(mean[c] * 0.1f, noise * 1.6f) && mean[c + d] < Math.Max(mean[c] * 0.1f, noise * 1.6f);
            if (!alone) continue;
            for (int i = 0; i < n; i++) { v[i] = _rows[i].P[c]; sort[i] = v[i]; }
            Array.Sort(sort);
            double lo = sort[n / 10], hi = sort[n * 8 / 10];
            if (hi < noise * min || hi < lo * 5) continue;   // almeno 7 dB fra tasto giù e pause
            double mid = Math.Sqrt(lo * hi); int cross = 0; bool up = v[0] > mid;
            for (int i = 1; i < n; i++) { if (!up && v[i] > mid * 1.3) { up = true; cross++; } else if (up && v[i] < mid / 1.3) { up = false; cross++; } }
            if (cross >= 8) res.Add(c);
        }
        return res;
    }
}
