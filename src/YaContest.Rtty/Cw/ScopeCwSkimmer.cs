// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW sperimentale dallo spettro che la radio disegna sul suo scopio (IC-7300 e le altre), senza I/Q: ogni riga
// dello scopio è un campione dell'inviluppo di tutti i segnali della finestra. Il limite è il numero di righe al secondo:
// servono circa due righe per punto, quindi con 20 righe/s si legge il CW fino a circa 12 parole al minuto, con 40 fino a 24.
using System.Text;

namespace YaContest.Rtty.Cw;

public sealed class ScopeCwSkimmer
{
    const double TickMs = 5;
    /// <summary>Dinamica dello scopio: da 0 a 255 circa 80 dB.</summary>
    const double DbPerStep = 80.0 / 255;

    public int MaxChannels { get; set; } = 8;
    public double MinSnrDb { get; set; } = 12;
    /// <summary>Righe al secondo misurate.</summary>
    public double LinesPerSecond => _period > 0 ? 1000 / _period : 0;
    /// <summary>Velocità massima leggibile con queste righe al secondo (WPM).</summary>
    public double MaxWpm => 0.6 * LinesPerSecond;
    /// <summary>Nominativo trovato; OffsetHz è la frequenza vera sullo scopio (Hz).</summary>
    public event Action<SkimmerSpot>? Spot;

    sealed class Channel
    {
        public int Bin; public readonly CwDecoder Dec = new(TickMs); public readonly SkimmerCalls Calls = new();
        public readonly StringBuilder Word = new(), Text = new(); public double Prev, SnrDb; public int LastSeen;
    }

    long _lo, _hi; int _n, _lines;
    double _period, _t, _tick, _lastArrival; int _periodLines; double _periodStart;
    double[] _avg = Array.Empty<double>(), _hold = Array.Empty<double>(), _work = Array.Empty<double>();
    readonly List<Channel> _ch = new();

    public double BinHz => _n > 0 ? (_hi - _lo) / (double)_n : 0;
    public List<SkimmerChannelInfo> Channels() { lock (_ch) return _ch.Select(c => new SkimmerChannelInfo(Freq(c.Bin), c.SnrDb, c.Dec.Wpm, c.Text.ToString())).ToList(); }

    double Freq(int bin)
    {
        double a = _hold[Math.Max(0, bin - 1)], b = _hold[bin], c = _hold[Math.Min(_n - 1, bin + 1)], den = a - 2 * b + c;
        double d = den < -1e-9 ? Math.Clamp(0.5 * (a - c) / den, -0.5, 0.5) : 0;
        return _lo + (bin + d + 0.5) * BinHz;
    }

    /// <summary>Una riga dello scopio (0..255 da <paramref name="lo"/> a <paramref name="hi"/> Hz) arrivata all'istante <paramref name="ms"/>.</summary>
    public void Push(long lo, long hi, byte[] bins, double ms)
    {
        if (bins.Length < 32 || hi <= lo) return;
        lock (_ch)
        {
            if (lo != _lo || hi != _hi || bins.Length != _n) Reset(lo, hi, bins.Length);
            if (!Clock(ms)) { foreach (var c in _ch) c.Prev = 0; _tick = _t; }
            _lines++;
            double a = _lines < 30 ? 1.0 / _lines : 1.0 / 60, decay = _period > 0 ? 10 * _period / 3000 : 0.3;
            for (int j = 0; j < _n; j++)
            {
                double v = bins[j] * DbPerStep;
                _avg[j] += (v - _avg[j]) * a;
                _hold[j] = Math.Max(v, _hold[j] - decay);
            }
            // inviluppo a passi di 5 ms, interpolato fra la riga di prima e questa
            double t0 = _t - _period, from = _tick;
            foreach (var c in _ch)
            {
                double now = Math.Pow(10, Math.Max(bins[c.Bin], Math.Max(bins[Math.Max(0, c.Bin - 1)], bins[Math.Min(_n - 1, c.Bin + 1)])) * DbPerStep / 20);
                if (_period > 0) for (double t = from; t <= _t; t += TickMs) c.Dec.PushEnvelope(c.Prev + (now - c.Prev) * Math.Clamp((t - t0) / _period, 0, 1));
                c.Prev = now;
            }
            while (_tick <= _t) _tick += TickMs;
            if (_lines >= 20 && _lines % 10 == 0) Detect();
        }
    }

    void Reset(long lo, long hi, int n)
    {
        _lo = lo; _hi = hi; _n = n; _lines = 0; _ch.Clear();
        _avg = new double[n]; _hold = new double[n]; _work = new double[n];
    }

    /// <summary>
    /// Le righe arrivano a scatti (USB, rete): il tempo vero si ricostruisce dal periodo medio, corretto piano piano.
    /// False se c'è stato un buco (o non si conosce ancora il periodo).
    /// </summary>
    bool Clock(double ms)
    {
        double gap = ms - _lastArrival; _lastArrival = ms;
        if (gap > 1500 || gap < 0) { _period = 0; _periodLines = 0; }
        if (_periodLines == 0) _periodStart = ms;
        _periodLines++;
        if (_period == 0)
        {
            if (_periodLines < 15) { _t = ms; return false; }
            _period = (ms - _periodStart) / (_periodLines - 1);
            if (_period < 1) _period = 1;
            _t = ms; return false;
        }
        if (_periodLines >= 100) { _period += 0.3 * ((ms - _periodStart) / (_periodLines - 1) - _period); _periodLines = 1; _periodStart = ms; }
        _t += _period;
        double err = ms - _t;
        if (Math.Abs(err) > 6 * _period) { _t = ms; return false; }
        _t += 0.05 * err;
        return true;
    }

    void Detect()
    {
        Array.Copy(_avg, _work, _n); Array.Sort(_work, 0, _n);
        double noise = _work[_n / 2], bin = BinHz;
        int near = Math.Max(2, (int)Math.Round(60 / bin)), far = Math.Max(3, (int)Math.Round(300 / bin));
        var cand = new List<(int Bin, double Snr)>();
        for (int j = far; j < _n - far; j++)
        {
            double h = _hold[j];
            if (h - noise < MinSnrDb) continue;
            bool max = true;
            for (int k = 1; k <= near && max; k++) if (_hold[j - k] > h || _hold[j + k] >= h) max = false;
            if (!max || _hold[j - far] > h - 8 && _hold[j - far] > noise + 6 || _hold[j + far] > h - 8 && _hold[j + far] > noise + 6) continue;   // larga: fonia
            cand.Add((j, h - noise));
        }
        foreach (var (b, snr) in cand.OrderByDescending(c => c.Snr))
        {
            var c = _ch.FirstOrDefault(x => Math.Abs(x.Bin - b) <= near);
            if (c != null) { c.SnrDb = snr; c.LastSeen = _lines; if (c.Bin != b && _hold[b] > _hold[c.Bin] + 3) c.Bin = b; continue; }
            if (_ch.Count >= MaxChannels) break;
            c = new Channel { Bin = b, SnrDb = snr, LastSeen = _lines };
            var me = c; c.Dec.Text += s => OnText(me, s);
            _ch.Add(c);
        }
        double keep = 15 * Math.Max(1, LinesPerSecond);
        _ch.RemoveAll(c => _lines - c.LastSeen > keep);
    }

    void OnText(Channel c, string s)
    {
        c.Text.Append(s); if (c.Text.Length > 160) c.Text.Remove(0, c.Text.Length - 160);
        if (s != " ") { c.Word.Append(s); return; }
        if (c.Word.Length == 0) return;
        var w = c.Word.ToString(); c.Word.Clear();
        if (c.Dec.Wpm > MaxWpm * 1.4) return;       // troppo veloce per le righe che arrivano: il testo non è affidabile
        foreach (var x in c.Calls.AddWord(w))
            Spot?.Invoke(new SkimmerSpot(Math.Round(Freq(c.Bin)), x.Call, x.Locator, x.Beacon, Math.Round(c.Dec.Wpm), Math.Round(c.SnrDb), c.Text.ToString().Trim(), x.Repeated, Calling: x.Calling, Weak: x.Weak));
    }
}
