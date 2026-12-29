// YA-CONTEST — GPL-3.0-or-later
// Skimmer RTTY sull'I/Q dell'SDR: trova nello spettro le coppie mark/space a 170 Hz, porta ciascuna in banda audio con un
// canale stretto e la decodifica col decodificatore A del motore RTTY; i nominativi si ricavano come nello skimmer CW.
using System.Buffers;
using System.Collections.Concurrent;
using System.Text;
using YaContest.Rtty.Cw;

namespace YaContest.Rtty;

/// <summary>
/// Skimmer RTTY multicanale (45,45 Bd, 170 Hz). Gli spot (<see cref="SkimmerSpot"/>) hanno come offset la frequenza del
/// mark rispetto al centro dell'I/Q e la velocità in baud nel campo Wpm. Sulla banda il mark è il tono più alto; con lo
/// spettro capovolto (transverter con l'oscillatore sopra) è il più basso: <see cref="Inverted"/>.
/// </summary>
public sealed class RttySkimmer : IDisposable
{
    const double Half = 85, Tone = 2210;
    public double SampleRate { get; }
    public int FftSize { get; }
    public double BinHz => SampleRate / FftSize;
    public int MaxChannels { get; set; }
    /// <summary>Quanto i due toni devono superare il rumore (dB, media su circa 1,5 s nei bin dei toni).</summary>
    public double MinSnrDb { get; set; }
    public bool Inverted { get; }

    /// <summary>Nominativo trovato (sul thread dello skimmer).</summary>
    public event Action<SkimmerSpot>? Spot;

    readonly Radix2Fft _fft;
    readonly float[] _win, _re, _im, _ringI, _ringQ;
    readonly double[] _avg, _work, _tone;
    readonly int _hop, _edge, _every;
    int _pos, _sinceHop, _frames, _reset;
    readonly List<Channel> _ch = new();
    readonly object _lock = new();
    readonly BlockingCollection<(float[] I, float[] Q, int N)>? _q;
    readonly Thread? _thread;

    sealed class Channel : IDisposable
    {
        public readonly IqNarrowChannel Iq; public readonly RttyEngine Eng;
        public readonly SkimmerCalls Calls = new();
        public readonly StringBuilder Word = new(), Text = new();
        public double SnrDb; public int LastSeen; public bool Bad;
        public Channel(IqNarrowChannel iq, RttyEngine e) { Iq = iq; Eng = e; }
        public void Dispose() => Eng.Dispose();
    }

    public RttySkimmer(double sampleRate, int maxChannels = 8, double minSnrDb = 8, bool threaded = true, bool inverted = false)
    {
        if (sampleRate < 12000) throw new ArgumentOutOfRangeException(nameof(sampleRate));
        SampleRate = sampleRate; MaxChannels = maxChannels; MinSnrDb = minSnrDb; Inverted = inverted;
        int n = 512; while (sampleRate / n > 25 && n < 1 << 18) n *= 2;
        FftSize = n; _hop = n / 2; _fft = new Radix2Fft(n);
        _win = new float[n]; _re = new float[n]; _im = new float[n]; _ringI = new float[n]; _ringQ = new float[n];
        for (int k = 0; k < n; k++) _win[k] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * k / (n - 1)));
        _avg = new double[n]; _work = new double[n]; _tone = new double[n];
        _edge = n / 12;                                               // bordi del filtro dell'SDR esclusi, come nello skimmer CW
        _every = Math.Max(1, (int)Math.Round(0.4 * sampleRate / _hop));
        if (!threaded) return;
        _q = new BlockingCollection<(float[], float[], int)>(new ConcurrentQueue<(float[], float[], int)>());
        _thread = new Thread(Worker) { IsBackground = true, Name = "RTTY skimmer", Priority = ThreadPriority.BelowNormal };
        _thread.Start();
    }

    void Worker()
    {
        try
        {
            foreach (var b in _q!.GetConsumingEnumerable())
            {
                Process(b.I, b.Q, b.N);
                ArrayPool<float>.Shared.Return(b.I); ArrayPool<float>.Shared.Return(b.Q);
            }
        }
        catch (Exception) { }
    }

    /// <summary>Campioni I/Q dal thread della sorgente: si copiano; se il PC resta indietro di 2 s si riparte da capo.</summary>
    public void Push(float[] i, float[] q, int n)
    {
        if (n <= 0) return;
        if (_q == null) { Process(i, q, n); return; }
        if (_q.IsAddingCompleted) return;
        if (_q.Count * (double)n > SampleRate * 2) { Retune(); return; }
        var ci = ArrayPool<float>.Shared.Rent(n); var cq = ArrayPool<float>.Shared.Rent(n);   // li restituisce il thread di lavoro
        Array.Copy(i, ci, n); Array.Copy(q, cq, n);
        try { _q.Add((ci, cq, n)); } catch (InvalidOperationException) { }
    }

    public int QueuedBlocks => _q?.Count ?? 0;

    /// <summary>Il centro dell'SDR è cambiato: i canali aperti non valgono più.</summary>
    public void Retune() => Interlocked.Exchange(ref _reset, 1);

    /// <summary>Canali aperti: offset del mark, rapporto segnale/rumore, testo.</summary>
    public List<SkimmerChannelInfo> Channels()
    {
        lock (_lock) return _ch.OrderBy(c => c.Iq.Offset).Select(c => new SkimmerChannelInfo(MarkOffset(c), c.SnrDb, 45, c.Text.ToString())).ToList();
    }

    double MarkOffset(Channel c) => c.Iq.Offset + (Inverted ? -Half : Half);

    void Process(float[] i, float[] q, int n)
    {
        lock (_lock)
        {
            if (Interlocked.Exchange(ref _reset, 0) == 1) { Clear(); _frames = 0; Array.Clear(_avg); }
            foreach (var c in _ch) Feed(c, i, q, n);
            for (int k = 0; k < n; k++)
            {
                _ringI[_pos] = i[k]; _ringQ[_pos] = q[k];
                if (++_pos == FftSize) _pos = 0;
                if (++_sinceHop < _hop) continue;
                _sinceHop = 0; Frame();
            }
        }
    }

    void Feed(Channel c, float[] i, float[] q, int n)
    {
        c.Eng.Process(c.Iq.Process(i, q, n));
        c.Eng.Poll();
    }

    void OnChar(Channel c, RttyChar ch)
    {
        c.Text.Append(ch.Ch is '\r' or '\n' ? ' ' : ch.Ch);
        if (c.Text.Length > 160) c.Text.Remove(0, c.Text.Length - 160);
        if (ch.Ch is ' ' or '\r' or '\n')
        {
            if (c.Word.Length == 0) return;
            var w = c.Bad ? "*" : c.Word.ToString(); c.Word.Clear(); c.Bad = false;
            foreach (var s in c.Calls.AddWord(w))
                Spot?.Invoke(new SkimmerSpot(Math.Round(MarkOffset(c)), s.Call, s.Locator, false, 45, Math.Round(c.SnrDb), c.Text.ToString().Trim(), s.Repeated, Calling: s.Calling, Weak: s.Weak));
            return;
        }
        if (char.IsControl(ch.Ch)) return;
        if (ch.Confidence < 0.35f) c.Bad = true;      // un carattere incerto: la parola non vale come nominativo
        if (c.Word.Length < 40) c.Word.Append(ch.Ch);
    }

    void Frame()
    {
        int n = FftSize, half = n / 2;
        int tail = n - _pos;
        Radix2Fft.Multiply(_ringI.AsSpan(_pos), _win, _re.AsSpan(0, tail)); Radix2Fft.Multiply(_ringQ.AsSpan(_pos), _win, _im.AsSpan(0, tail));
        Radix2Fft.Multiply(_ringI, _win.AsSpan(tail), _re.AsSpan(tail)); Radix2Fft.Multiply(_ringQ, _win.AsSpan(tail), _im.AsSpan(tail));
        _fft.Run(_re, _im);
        _frames++;
        double tau = 1.5 * SampleRate / _hop, a = _frames < tau ? 1.0 / _frames : 1 / tau, norm = 1.0 / ((double)n * n);
        for (int j = 0; j < n; j++)
        {
            int src = j < half ? j + half : j - half;
            _avg[j] += ((_re[src] * (double)_re[src] + _im[src] * (double)_im[src]) * norm - _avg[j]) * a;
        }
        if (_frames % _every == 0 && _frames * _hop > SampleRate) Detect();
    }

    void Detect()
    {
        int n = FftSize, half = n / 2, w = Math.Max(1, (int)Math.Round(22 / BinHz)), d = (int)Math.Round(Half / BinHz), o = (int)Math.Round(190 / BinHz);
        int lo = _edge + o + w, hi = n - _edge - 1 - o - w;
        // potenza in ±22 Hz intorno a ogni bin
        double run = 0; for (int j = 0; j <= 2 * w; j++) run += _avg[j];
        for (int j = w; j < n - w; j++) { _tone[j] = run / (2 * w + 1); if (j + w + 1 < n) run += _avg[j + w + 1] - _avg[j - w]; }
        int m = hi - lo + 1; Array.Copy(_tone, lo, _work, 0, m); Array.Sort(_work, 0, m);
        double noise = Math.Max(1e-30, _work[m / 2]), need = noise * Math.Pow(10, MinSnrDb / 10);
        var cand = new List<(int Bin, double P)>();
        double Score(int j) => Math.Min(_tone[j - d], _tone[j + d]);
        for (int j = lo; j <= hi; j++)
        {
            double s = Score(j);
            // i due toni sopra il rumore e simili, il centro vuoto, e i lati più bassi del tono più forte
            if (s < need || _tone[j] > s * 0.35 || Math.Max(_tone[j - d], _tone[j + d]) > s * 16 || Math.Abs(j - half) < w) continue;
            if (_tone[j - o] > s * 1.5 && _tone[j + o] > s * 1.5) continue;
            bool max = true;
            for (int k = -2 * w; k <= 2 * w && max; k++) if (k != 0 && j + k >= lo && j + k <= hi && Score(j + k) > s) max = false;
            if (max) cand.Add((j, s));
        }
        cand.Sort((x, y) => y.P.CompareTo(x.P));
        var used = new List<double>();
        foreach (var (bin, p) in cand)
        {
            double off = Centre(bin, d, w);
            // vicino a uno più forte: è il suo fianco, o un suo tono accoppiato con altro
            if (used.Any(u => Math.Abs(u - off) < 150 || Math.Abs(Math.Abs(u - off) - 2 * Half) < 25)) continue;
            used.Add(off);
            double snr = 10 * Math.Log10(p / noise);
            var c = _ch.OrderBy(x => Math.Abs(x.Iq.Offset - off)).FirstOrDefault();
            if (c != null && Math.Abs(c.Iq.Offset - off) < 60) { c.LastSeen = _frames; c.SnrDb = snr; continue; }
            if (_ch.Count >= MaxChannels)
            {
                var weak = _ch.OrderBy(x => x.SnrDb).First();
                if (snr < weak.SnrDb + 3) continue;
                _ch.Remove(weak); weak.Dispose();
            }
            _ch.Add(Open(off, snr));
        }
        double max15 = 12 * SampleRate / _hop;    // canale muto da 12 s
        foreach (var c in _ch.Where(x => _frames - x.LastSeen > max15).ToList()) { _ch.Remove(c); c.Dispose(); }
    }

    /// <summary>Centro fra i due toni, dal baricentro della potenza di ciascuno.</summary>
    double Centre(int bin, int d, int w)
    {
        double B(int c) { double s = 0, t = 0; for (int k = c - 2 * w; k <= c + 2 * w; k++) { s += _avg[k]; t += _avg[k] * k; } return s > 0 ? t / s : c; }
        return ((B(bin - d) + B(bin + d)) / 2 - FftSize / 2) * BinHz;
    }

    Channel Open(double off, double snr)
    {
        var iq = new IqNarrowChannel(SampleRate, off, Tone, 420);
        double mark = Inverted ? Tone - Half : Tone + Half, space = Inverted ? Tone + Half : Tone - Half;
        var c = new Channel(iq, new RttyEngine((int)Math.Round(iq.OutRate), mark, space, 45.45, RttyDecoders.A)) { SnrDb = snr, LastSeen = _frames };
        c.Eng.CharReceived += ch => OnChar(c, ch);
        return c;
    }

    void Clear() { foreach (var c in _ch) c.Dispose(); _ch.Clear(); }

    public void Dispose()
    {
        _q?.CompleteAdding();
        try { _thread?.Join(1500); } catch { }
        lock (_lock) Clear();
    }
}
