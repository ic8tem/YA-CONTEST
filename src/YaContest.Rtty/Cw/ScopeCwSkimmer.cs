// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW sperimentale dallo spettro che la radio disegna sul suo scopio (IC-7300 e le altre), senza I/Q: ogni riga
// dello scopio è un campione dell'inviluppo di tutti i segnali della finestra. Il limite è il numero di righe al secondo:
// con il decodificatore classico servono circa due righe per punto (20 righe/s = 12 parole al minuto). Con la rete DeepCW ne
// basta circa una (20 righe/s = 22 WPM): dalle righe si ricostruiscono i segni come una nota, che la rete legge come audio.
using System.Text;

namespace YaContest.Rtty.Cw;

public sealed class ScopeCwSkimmer : IDisposable
{
    const double TickMs = 5;
    /// <summary>Dinamica dello scopio: quanti dB da 0 a 255 (Icom circa 80, Kenwood 100, Yaesu circa 107).</summary>
    public double RangeDb { get; set; } = 80;
    double DbPerStep => RangeDb / 255;

    public int MaxChannels { get; set; } = 8;
    public double MinSnrDb { get; set; } = 12;
    /// <summary>Righe al secondo misurate.</summary>
    public double LinesPerSecond => _period > 0 ? 1000 / _period : 0;
    /// <summary>Velocità massima leggibile con queste righe al secondo (WPM).</summary>
    public double MaxWpm => (Deep ? 1.1 : 0.6) * LinesPerSecond;
    /// <summary>Nominativo trovato; OffsetHz è la frequenza vera sullo scopio (Hz).</summary>
    public event Action<SkimmerSpot>? Spot;

    /// <summary>La rete DeepCW lavora (se no resta il decodificatore classico).</summary>
#if DEEPCW
    public bool Deep => _model != null;
    readonly DeepCwModel? _model;
    readonly System.Collections.Concurrent.BlockingCollection<(Channel C, float[] X)> _q = new();
    /// <param name="model">Rete DeepCW (3 righe); null = solo decodificatore classico. Alla chiusura la rilascia.</param>
    public ScopeCwSkimmer(DeepCwModel? model = null)
    {
        _model = model;
        if (model == null) return;
        new Thread(() =>
        {
            try { foreach (var (c, x) in _q.GetConsumingEnumerable()) if (!c.Gone) c.Net!.Process(x); }
            catch { }
            finally { model.Dispose(); }
        }) { IsBackground = true, Name = "skimmer scopio", Priority = ThreadPriority.BelowNormal }.Start();
    }

    /// <summary>
    /// Una riga → nota a 800 Hz per la rete. Il valore della riga (0..1 fra rumore e picco) è circa la frazione di tempo in
    /// cui il tasto era giù: il tratto acceso si mette dalla parte della riga vicina più forte, così punti e linee
    /// riprendono la durata vera anche se una riga dura quanto un punto. Serve la riga dopo: si lavora con una di ritardo.
    /// </summary>
    void Tone(Channel c, double next)
    {
        double v = c.V1, len = _period * DeepCwModel.SampleRate / 1000 + c.Frac; int n = (int)len; c.Frac = len - n;
        double from, to; bool gap = false;
        if (c.V0 > 0.5 && next > 0.5) { gap = true; from = v / 2; to = 1 - v / 2; }      // pausa fra due segni
        else if (c.V0 >= next && c.V0 > 0) { from = 0; to = v; }
        else if (next > 0) { from = 1 - v; to = 1; }
        else { from = (1 - v) / 2; to = (1 + v) / 2; }                                   // un punto da solo
        var x = new float[n];
        for (int k = 0; k < n; k++)
        {
            double u = (k + 0.5) / n; bool on = u >= from && u < to; if (gap) on = !on;
            c.Env += ((on ? 1 : 0) - c.Env) * 0.08;   // fronti di circa 4 ms
            double g = Math.Sqrt(-2 * Math.Log(1 - c.Rnd.NextDouble())) * Math.Cos(2 * Math.PI * c.Rnd.NextDouble());
            x[k] = (float)(c.Env * Math.Sin(c.Phase) + NetNoise * g);
            c.Phase += 2 * Math.PI * 800 / DeepCwModel.SampleRate; if (c.Phase > 2 * Math.PI) c.Phase -= 2 * Math.PI;
        }
        c.V0 = v; c.V1 = next;
        if (_q.Count < 4000) _q.Add((c, x));
    }
    const double NetNoise = 0.05;

    public void Dispose() { try { _q.CompleteAdding(); } catch { } }
    /// <summary>Blocchi in attesa della rete.</summary>
    public int Pending => _q.Count;
#else
    public bool Deep => false;
    public int Pending => 0;
    public void Dispose() { }
#endif

    /// <summary>Con la rete DeepCW se la si vuole e c'è; altrimenti col decodificatore classico.</summary>
    public static ScopeCwSkimmer Create(bool deep)
    {
#if DEEPCW
        if (deep && CwAudioDecoder.DeepAvailable && DeepCwModel.TryLoad() is { } m) return new ScopeCwSkimmer(m);
#endif
        return new ScopeCwSkimmer();
    }

    sealed class Channel
    {
#if DEEPCW
        public DeepCwStream? Net; public double Phase, Env, Frac, V0, V1; public readonly Random Rnd = new(1); public volatile bool Gone;
        public char LastCh; public double LastSec, NetWpm; public readonly List<double> Speeds = new();
#endif
        public int Bin; public readonly CwDecoder Dec = new(TickMs); public readonly SkimmerCalls Calls = new();
        public readonly StringBuilder Word = new(), Text = new(); public double Prev, SnrDb; public int LastSeen;
    }

    long _lo, _hi; int _n, _lines;
    double _period, _t, _tick, _lastArrival, _noise; int _periodLines; double _periodStart;
    double[] _avg = Array.Empty<double>(), _hold = Array.Empty<double>(), _work = Array.Empty<double>();
    readonly List<Channel> _ch = new();

    public double BinHz => _n > 0 ? (_hi - _lo) / (double)_n : 0;
    public List<SkimmerChannelInfo> Channels() { lock (_ch) return _ch.Select(c => new SkimmerChannelInfo(Freq(c.Bin), c.SnrDb, Wpm(c), c.Text.ToString())).ToList(); }

#if DEEPCW
    static double Wpm(Channel c) => c.Net != null ? c.NetWpm : c.Dec.Wpm;
#else
    static double Wpm(Channel c) => c.Dec.Wpm;
#endif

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
                double At(double t) => c.Prev + (now - c.Prev) * Math.Clamp((t - t0) / _period, 0, 1);
                if (_period > 0) for (double t = from; t <= _t; t += TickMs) c.Dec.PushEnvelope(At(t));
#if DEEPCW
                if (_period > 0 && c.Net != null)
                {
                    double peak = Math.Pow(10, _hold[c.Bin] / 20), floor = Math.Pow(10, (_noise + 5) / 20);
                    double v = Math.Clamp((now - floor) / Math.Max(1e-9, peak - floor), 0, 1);
                    Tone(c, v < 0.12 ? 0 : v > 0.88 ? 1 : v);
                }
#endif
                c.Prev = now;
            }
            while (_tick <= _t) _tick += TickMs;
            if (_lines >= 20 && _lines % 10 == 0) Detect();
        }
    }

    void Reset(long lo, long hi, int n)
    {
        _lo = lo; _hi = hi; _n = n; _lines = 0; DropAll();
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
        double noise = _noise = _work[_n / 2], bin = BinHz;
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
            var me = c;
#if DEEPCW
            if (_model != null) { c.Net = new DeepCwStream(_model, 800, 1.0); c.Net.CharsDecoded += l => Speed(me, l); c.Net.Text += s => OnNetText(me, s); }
            else
#endif
            c.Dec.Text += s => OnText(me, s);
            _ch.Add(c);
        }
        double keep = 15 * Math.Max(1, LinesPerSecond);
        _ch.RemoveAll(c => { bool old = _lines - c.LastSeen > keep; if (old) Drop(c); return old; });
    }

    void DropAll() { foreach (var c in _ch) Drop(c); _ch.Clear(); }
    static void Drop(Channel c)
    {
#if DEEPCW
        c.Gone = true;
#endif
    }

#if DEEPCW
    // durata delle lettere in punti (con le pause interne): serve a misurare la velocità dalle distanze fra le lettere
    static readonly Dictionary<char, int> Units = BuildUnits();
    static Dictionary<char, int> BuildUnits()
    {
        const string m = "A.- B-... C-.-. D-.. E. F..-. G--. H.... I.. J.--- K-.- L.-.. M-- N-. O--- P.--. Q--.- R.-. S... T- U..- V...- W.-- X-..- Y-.-- Z--.. 0----- 1.---- 2..--- 3...-- 4....- 5..... 6-.... 7--... 8---.. 9----. /-..-.";
        return m.Split(' ').ToDictionary(x => x[0], x => x.Skip(1).Sum(e => e == '.' ? 1 : 3) + x.Length - 2);
    }

    /// <summary>Velocità vera dal testo della rete: mediana di durata attesa / distanza fra lettere vicine.</summary>
    void Speed(Channel c, IReadOnlyList<DeepCwChar> l)
    {
        foreach (var ch in l)
        {
            if (ch.Text.Length == 1 && c.LastCh != 0 && Units.TryGetValue(c.LastCh, out int u) && ch.Seconds - c.LastSec is > 0.05 and < 3)
            { c.Speeds.Add(1.2 * (u + 3) / (ch.Seconds - c.LastSec)); if (c.Speeds.Count > 24) c.Speeds.RemoveAt(0); }
            c.LastCh = ch.Text.Length == 1 ? ch.Text[0] : '\0'; c.LastSec = ch.Seconds;
        }
        if (c.Speeds.Count >= 6) { var s = c.Speeds.OrderBy(x => x).ToList(); c.NetWpm = s[s.Count * 6 / 10]; }
    }

    /// <summary>Testo della rete (thread della rete): parole separate da spazi, già stabili.</summary>
    void OnNetText(Channel c, string s)
    {
        if (c.Gone) return;
        lock (_ch) foreach (var ch in s) OnText(c, ch.ToString());
    }
#endif

    void OnText(Channel c, string s)
    {
        c.Text.Append(s); if (c.Text.Length > 160) c.Text.Remove(0, c.Text.Length - 160);
        if (s != " ") { c.Word.Append(s); return; }
        if (c.Word.Length == 0) return;
        var w = c.Word.ToString(); c.Word.Clear();
        if (Wpm(c) > MaxWpm * (Deep ? 1.05 : 1.4) || Deep && Wpm(c) <= 0) return;       // troppo veloce per le righe che arrivano: il testo non è affidabile
        foreach (var x in SkimmerCalls.SplitGlued(w).SelectMany(y => c.Calls.AddWord(y)).ToList())
            Spot?.Invoke(new SkimmerSpot(Math.Round(Freq(c.Bin)), x.Call, x.Locator, x.Beacon, Math.Round(Wpm(c)), Math.Round(c.SnrDb), c.Text.ToString().Trim(), x.Repeated, Calling: x.Calling, Weak: x.Weak));
    }
}
