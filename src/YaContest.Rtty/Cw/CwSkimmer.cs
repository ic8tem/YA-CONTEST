// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW sull'IQ dell'SDR (panadapter): trova le portanti CW nella banda ricevuta, decodifica ciascuna con il
// decodificatore classico (CwDecoder di CWKey, IZ0JNY, alimentato con l'inviluppo) e ne ricava i nominativi.
using System.Buffers;
using System.Collections.Concurrent;
using System.Numerics;
using System.Text;

namespace YaContest.Rtty.Cw;

/// <summary>
/// Un nominativo decodificato dallo skimmer: offset dal centro dell'SDR (Hz), velocità e rapporto segnale/rumore;
/// Repeated = ricevuto due volte (non solo dopo CQ/DE): più affidabile. Con la decodifica guidata: Decoded = testo
/// decodificato se il nominativo proposto è diverso, Uncertain = da mostrare come incerto («?»).
/// </summary>
public sealed record SkimmerSpot(double OffsetHz, string Call, string Locator, bool Beacon, double Wpm, double SnrDb, string Text, bool Repeated = true, string Why = "",
                                 string Decoded = "", bool Uncertain = false, bool Calling = false, bool Weak = false);

/// <summary>Stato di un canale dello skimmer (per la diagnosi e le prove).</summary>
public sealed record SkimmerChannelInfo(double OffsetHz, double SnrDb, double Wpm, string Text);

/// <summary>
/// Skimmer CW multicanale. L'IQ si divide in canali stretti con una FFT (finestra di Hann, bin di circa 60–120 Hz,
/// sovrapposizione della metà o più, un passo ogni ~5 ms): la potenza di ogni bin, mediata nel tempo, dà le portanti
/// (picchi stretti sopra il rumore, i più forti per primi, al massimo <see cref="MaxChannels"/>); per ogni portante
/// il modulo del suo bin è l'inviluppo che va a un <see cref="CwDecoder"/> (soglia adattiva, velocità automatica).
/// I canali senza segnale per un po' si chiudono. Il testo decodificato passa a <see cref="SkimmerCalls"/>.
/// Con <c>threaded</c> il lavoro si fa su un thread a bassa priorità (il flusso dell'SDR non aspetta; se il PC
/// resta indietro si perde un pezzo); senza, dentro <see cref="Push"/> (prove).
/// </summary>
public sealed class CwSkimmer : IDisposable
{
    public double SampleRate { get; }
    public int FftSize { get; }
    public int Hop { get; }
    public double BinHz => SampleRate / FftSize;
    public double TickMs => 1000.0 * Hop / SampleRate;
    public int MaxChannels { get; set; }
    /// <summary>Rapporto segnale/rumore minimo (dB, picco della portante sul rumore medio nel bin) per aprire un canale.</summary>
    public double MinSnrDb { get; set; }
    /// <summary>
    /// Audio reale (banda passante del ricevitore) invece dell'IQ: si usano solo le frequenze positive tra
    /// <see cref="AudioMinHz"/> e <see cref="AudioMaxHz"/> e l'offset dello spot è la nota audio (Hz).
    /// </summary>
    public bool RealInput { get; }
    public double AudioMinHz { get; } = 200;
    public double AudioMaxHz { get; } = 3200;
    /// <summary>Il nominativo è nei database? (solo audio reale: i nominativi si cercano con <see cref="CwCallPicker"/>).</summary>
    public Func<string, bool?>? Known { get; set; }
    /// <summary>Decodifica guidata dei nominativi (solo audio reale, vedi <see cref="CwCallPicker.Resolve"/>); chiamata dal thread dello skimmer.</summary>
    public Func<IReadOnlyList<string>, YaContest.Core.Data.CallResolution?>? Resolve { get; set; }

    /// <summary>Nominativo trovato (sul thread dello skimmer).</summary>
    public event Action<SkimmerSpot>? Spot;
    /// <summary>Massimo del rumore sopra la sua media (dB), per la diagnosi.</summary>
    public double NoiseHoldDb { get; private set; }

    readonly Radix2Fft _fft;
    readonly float[] _win, _re, _im, _ringI, _ringQ;
    int _ringPos, _sinceHop;
    readonly double[] _pow, _avg, _hold, _work;
    readonly float[][] _recent; int _recentPos;   // ultime potenze per l'inviluppo smussato della rivelazione
    int _frames;
    readonly int _edge, _detectEvery, _lo, _hi;   // bin esaminati per le portanti: _lo…_hi
    readonly Dictionary<int, Channel> _ch = new();
    double _noiseHold = 1e-30, _noiseAvg = 1e-30;
    readonly object _lock = new();

    // thread di lavoro
    readonly BlockingCollection<(float[] I, float[]? Q, int N, int Rate)>? _q;
    StreamResampler? _rs;
    readonly Thread? _thread;
    int _resetRequested;

    sealed class Channel
    {
        public int Bin;
        public readonly CwDecoder Dec;
        public readonly SkimmerCalls Calls = new();
        public CwCallPicker? Picker;
        public readonly StringBuilder Word = new(), Text = new();
        public int IdleFrames, Age;
        public bool LastKey;
        public double SnrDb;
        public Channel(int bin, double tickMs) { Bin = bin; Dec = new CwDecoder(tickMs); }
    }

    public CwSkimmer(double sampleRate, int maxChannels = 12, double minSnrDb = 10, bool threaded = true)
        : this(sampleRate, maxChannels, minSnrDb, threaded, false, 0, 0) { }

    /// <summary>
    /// Skimmer sull'audio reale del ricevitore (8 kHz: canali di 31 Hz, regge due CW a 70 Hz e 40 WPM): decodifica i CW tra <paramref name="minHz"/> e
    /// <paramref name="maxHz"/> di nota; gli spot hanno come offset la nota audio.
    /// </summary>
    public static CwSkimmer ForAudio(double sampleRate, int maxChannels = 8, double minSnrDb = 10, bool threaded = true, double minHz = 200, double maxHz = 3200)
        => new(sampleRate, maxChannels, minSnrDb, threaded, true, minHz, maxHz);

    CwSkimmer(double sampleRate, int maxChannels, double minSnrDb, bool threaded, bool real, double minHz, double maxHz)
    {
        if (sampleRate < 8000) throw new ArgumentOutOfRangeException(nameof(sampleRate));
        SampleRate = sampleRate; MaxChannels = Math.Clamp(maxChannels, 1, 64); MinSnrDb = minSnrDb;
        RealInput = real;
        if (real) { AudioMinHz = Math.Max(100, minHz); AudioMaxHz = Math.Min(maxHz, sampleRate / 2 - 300); }
        // bin di non più di ~125 Hz (a 192 kS/s: 2048 punti, 94 Hz); audio: ~50 Hz (a 8 kHz: 256 punti, 31 Hz, finestra di 32 ms)
        int n = 256; while (sampleRate / n > (real ? 50 : 125) && n < 65536) n *= 2;
        FftSize = n; _fft = new Radix2Fft(n);
        int hop = n / 2; while (hop > 32 && 1000.0 * hop / sampleRate > 6) hop /= 2;
        Hop = hop;
        _win = new float[n]; _re = new float[n]; _im = new float[n]; _ringI = new float[n]; _ringQ = new float[n];
        for (int i = 0; i < n; i++) _win[i] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (n - 1)));
        _pow = new double[n]; _avg = new double[n]; _hold = new double[n]; _work = new double[n];
        _recent = new float[4][]; for (int i = 0; i < _recent.Length; i++) _recent[i] = new float[n];
        _edge = Math.Max(4, n / 12);                                  // bordi della banda (filtro dell'SDR) esclusi
        if (real)
        {
            _lo = n / 2 + Math.Max(5, (int)Math.Ceiling(AudioMinHz / BinHz));
            _hi = n / 2 + Math.Min(n / 2 - 5, (int)Math.Floor(AudioMaxHz / BinHz));
        }
        else { _lo = _edge; _hi = n - _edge - 1; }
        _detectEvery = Math.Max(1, (int)Math.Round(250 / TickMs));    // rivelazione delle portanti 4 volte al secondo
        if (threaded)
        {
            _q = new BlockingCollection<(float[], float[]?, int, int)>(new ConcurrentQueue<(float[], float[]?, int, int)>());
            _thread = new Thread(Worker) { IsBackground = true, Name = "CW skimmer", Priority = ThreadPriority.BelowNormal };
            _thread.Start();
        }
    }

    /// <summary>Campioni IQ (thread del flusso dell'SDR). Con il thread di lavoro si copiano e si mettono in coda.</summary>
    public void Push(float[] i, float[] q, int n)
    {
        if (n <= 0) return;
        if (_q == null) { Process(i, q, n); return; }
        if (_q.IsAddingCompleted) return;
        // oltre ~2 s di arretrato (PC lento) si butta il blocco invece di riempire la memoria
        if (_q.Count * (double)n > SampleRate * 2) { Interlocked.Exchange(ref _resetRequested, 1); return; }
        var ci = ArrayPool<float>.Shared.Rent(n); var cq = ArrayPool<float>.Shared.Rent(n);   // li restituisce il thread di lavoro
        Array.Copy(i, ci, n); Array.Copy(q, cq, n);
        try { _q.Add((ci, cq, n, 0)); } catch (InvalidOperationException) { }
    }

    /// <summary>
    /// Audio reale mono (skimmer creato con <see cref="ForAudio"/>) a <paramref name="rate"/> Hz (0 = <see cref="SampleRate"/>):
    /// se è diversa si ricampiona sul thread dello skimmer (la scheda audio a 48 kHz non pesa sul chiamante).
    /// </summary>
    public void PushAudio(float[] x, int n, int rate = 0)
    {
        if (n <= 0) return;
        if (!RealInput) throw new InvalidOperationException("skimmer IQ: usare Push(i, q, n)");
        if (_q == null) { ProcessAudio(x, n, rate); return; }
        if (_q.IsAddingCompleted) return;
        double r = rate > 0 ? rate : SampleRate;
        if (_q.Count * (double)n > r * 2) { Interlocked.Exchange(ref _resetRequested, 1); return; }
        var c = ArrayPool<float>.Shared.Rent(n); Array.Copy(x, c, n);
        try { _q.Add((c, null, n, rate)); } catch (InvalidOperationException) { }
    }

    void ProcessAudio(float[] x, int n, int rate)
    {
        int sr = (int)Math.Round(SampleRate);
        if (rate <= 0 || rate == sr) { Process(x, null, n); return; }
        if (_rs == null || _rs.InRate != rate) _rs = new StreamResampler(rate, sr);
        var y = _rs.Process(x, n);
        if (y.Length > 0) Process(y, null, y.Length);
    }

    /// <summary>Blocchi IQ in coda per il thread di lavoro (0 senza thread).</summary>
    public int QueuedBlocks => _q?.Count ?? 0;

    /// <summary>Il centro dell'SDR è cambiato: i canali aperti non valgono più.</summary>
    public void Retune() => Interlocked.Exchange(ref _resetRequested, 1);

    void Worker()
    {
        try
        {
            foreach (var b in _q!.GetConsumingEnumerable())
            {
                if (RealInput) ProcessAudio(b.I, b.N, b.Rate); else Process(b.I, b.Q, b.N);
                ArrayPool<float>.Shared.Return(b.I); if (b.Q != null) ArrayPool<float>.Shared.Return(b.Q);
            }
        }
        catch (Exception) { }
    }

    /// <summary>Stato dei canali aperti.</summary>
    public List<SkimmerChannelInfo> Channels()
    {
        lock (_lock)
            return _ch.Values.OrderBy(c => c.Bin).Select(c => new SkimmerChannelInfo(CarrierOffset(c.Bin), c.SnrDb, c.Dec.Wpm, c.Text.ToString())).ToList();
    }

    double OffsetOf(int bin) => (bin - FftSize / 2) * BinHz;

    /// <summary>Offset della portante con l'interpolazione parabolica (in dB) tra il bin e i vicini: precisione di pochi Hz.</summary>
    double CarrierOffset(int bin)
    {
        double a = 10 * Math.Log10(_hold[bin - 1] + 1e-30), b = 10 * Math.Log10(_hold[bin] + 1e-30), c = 10 * Math.Log10(_hold[bin + 1] + 1e-30);
        double den = a - 2 * b + c, d = den < 0 ? Math.Clamp(0.5 * (a - c) / den, -0.5, 0.5) : 0;
        return (bin + d - FftSize / 2) * BinHz;
    }

    void Process(float[] i, float[]? q, int n)
    {
        lock (_lock)
        {
            if (Interlocked.Exchange(ref _resetRequested, 0) == 1) ResetState();
            for (int k = 0; k < n; k++)
            {
                _ringI[_ringPos] = i[k]; _ringQ[_ringPos] = q == null ? 0f : q[k];
                if (++_ringPos == FftSize) _ringPos = 0;
                if (++_sinceHop < Hop) continue;
                _sinceHop = 0;
                Frame();
            }
        }
    }

    void ResetState()
    {
        _ch.Clear(); _frames = 0;
        Array.Clear(_avg); Array.Clear(_hold);
        foreach (var r in _recent) Array.Clear(r);
    }

    void Frame()
    {
        int n = FftSize, half = n / 2;
        int tail = n - _ringPos;
        Radix2Fft.Multiply(_ringI.AsSpan(_ringPos), _win, _re.AsSpan(0, tail)); Radix2Fft.Multiply(_ringQ.AsSpan(_ringPos), _win, _im.AsSpan(0, tail));
        Radix2Fft.Multiply(_ringI, _win.AsSpan(tail), _re.AsSpan(tail)); Radix2Fft.Multiply(_ringQ, _win.AsSpan(tail), _im.AsSpan(tail));
        _fft.Run(_re, _im);
        // potenza per bin con le frequenze negative a sinistra (bin half = centro dell'SDR)
        var rec = _recent[_recentPos]; _recentPos = (_recentPos + 1) % _recent.Length;
        double norm = 1.0 / ((double)n * n);
        _frames++;
        double aAvg = _frames < 50 ? 1.0 / _frames : 1.0 / 200;            // media su ~1 s
        double holdDecay = Math.Pow(10, -10.0 / 10 * TickMs / 3000);       // il massimo scende di 10 dB in 3 s
        Bins(0, half, half, rec, norm, aAvg, holdDecay); Bins(half, 0, half, rec, norm, aAvg, holdDecay);

        // inviluppo di ogni canale aperto al suo decodificatore
        foreach (var c in _ch.Values)
        {
            c.Dec.PushEnvelope(Math.Sqrt(_pow[c.Bin]));
            c.Age++;
            bool key = c.Dec.KeyDown;
            if (key != c.LastKey) { c.LastKey = key; c.IdleFrames = 0; } else c.IdleFrames++;
        }

        if (_frames % _detectEvery == 0 && _frames >= 40) Detect();
    }

    /// <summary>Potenza, media e massimo smussato di <paramref name="n"/> bin da <paramref name="dst"/>, presi dalla FFT da <paramref name="src"/>.</summary>
    void Bins(int dst, int src, int n, float[] rec, double norm, double aAvg, double holdDecay)
    {
        int j = 0, vf = Vector<float>.Count, vd = Vector<double>.Count;
        Vector<double> vnorm = new(norm), va = new(aAvg), vh = new(holdDecay), q = new(0.25);
        float[] r0 = _recent[0], r1 = _recent[1], r2 = _recent[2], r3 = _recent[3];
        for (; j + vf <= n; j += vf)
        {
            Vector.Widen(new Vector<float>(_re, src + j), out Vector<double> ra, out Vector<double> rb); Vector.Widen(new Vector<float>(_im, src + j), out Vector<double> ia, out Vector<double> ib);
            Vector<double> pa = (ra * ra + ia * ia) * vnorm, pb = (rb * rb + ib * ib) * vnorm;
            int d = dst + j;
            pa.CopyTo(_pow, d); pb.CopyTo(_pow, d + vd);
            Vector.Narrow(pa, pb).CopyTo(rec, d);
            Vector<double> aa = new(_avg, d), ab = new(_avg, d + vd);
            (aa + (pa - aa) * va).CopyTo(_avg, d); (ab + (pb - ab) * va).CopyTo(_avg, d + vd);
            Vector.Widen(new Vector<float>(r0, d) + new Vector<float>(r1, d) + new Vector<float>(r2, d) + new Vector<float>(r3, d), out Vector<double> sa, out Vector<double> sb);
            Vector.Max(sa * q, new Vector<double>(_hold, d) * vh).CopyTo(_hold, d); Vector.Max(sb * q, new Vector<double>(_hold, d + vd) * vh).CopyTo(_hold, d + vd);
        }
        for (; j < n; j++)
        {
            int s = src + j, d = dst + j;
            double p = (_re[s] * (double)_re[s] + _im[s] * (double)_im[s]) * norm;
            _pow[d] = p; rec[d] = (float)p; _avg[d] += (p - _avg[d]) * aAvg;
            _hold[d] = Math.Max((r0[d] + r1[d] + r2[d] + r3[d]) * 0.25, _hold[d] * holdDecay);
        }
    }

    // le parole arrivano dai decodificatori (evento Text) dentro PushEnvelope: si raccolgono qui
    void OnText(Channel c, string s)
    {
        if (s == " ")
        {
            if (c.Word.Length > 0)
            {
                var w = c.Word.ToString(); c.Word.Clear();
                if (c.Picker != null)
                {
                    foreach (var p in c.Picker.AddWord(w))
                        Spot?.Invoke(new SkimmerSpot(Math.Round(CarrierOffset(c.Bin)), p.Call, "", SkimmerCalls.IsBeacon(p.Call), Math.Round(c.Dec.Wpm), Math.Round(c.SnrDb), c.Text.ToString().Trim(), p.Count >= 2, p.Why, p.Decoded, p.Uncertain));
                    goto text;
                }
                foreach (var sc in c.Calls.AddWord(w))
                    Spot?.Invoke(new SkimmerSpot(Math.Round(CarrierOffset(c.Bin)), sc.Call, sc.Locator, sc.Beacon, Math.Round(c.Dec.Wpm), Math.Round(c.SnrDb), c.Text.ToString().Trim(), sc.Repeated, Calling: sc.Calling, Weak: sc.Weak));
            }
        }
        else c.Word.Append(s);
        text:
        c.Text.Append(s);
        if (c.Text.Length > 160) c.Text.Remove(0, c.Text.Length - 160);
    }

    void Detect()
    {
        int n = FftSize, half = n / 2;
        // rumore: mediana dei bin (la maggior parte è solo rumore), sia del massimo smussato sia della media
        int m = 0;
        for (int j = _lo; j <= _hi; j++) _work[m++] = _hold[j];
        Array.Sort(_work, 0, m);
        _noiseHold = Math.Max(1e-30, _work[m / 2]);
        m = 0;
        for (int j = _lo; j <= _hi; j++) _work[m++] = _avg[j];
        Array.Sort(_work, 0, m);
        _noiseAvg = Math.Max(1e-30, _work[m / 2]);
        NoiseHoldDb = 10 * Math.Log10(_noiseHold / _noiseAvg);

        double need = Math.Pow(10, MinSnrDb / 10);
        var cand = new List<(int Bin, double Hold)>();
        for (int j = _lo; j <= _hi; j++)
        {
            if (Math.Abs(j - half) <= 2) continue;                      // componente continua dell'SDR
            double h = _hold[j];
            if (h < _noiseAvg * need || h < _noiseHold * 2) continue;   // sopra la soglia e ben fuori dai picchi del rumore
            // massimo locale su ±2 bin
            bool max = true;
            for (int d = -2; d <= 2 && max; d++) if (d != 0 && _hold[j + d] > h) max = false;
            if (!max) continue;
            // stretta: a ±4 bin almeno 10 dB più bassa (niente fonia, niente gobbe di rumore)
            // (o comunque già al livello del rumore, per le portanti deboli)
            if (RealInput)
            {
                // audio: un altro CW vicino (100 Hz) non deve far scartare questo: basta una valle da ciascun lato entro 4 bin
                if (!Valley(j, -1, h) || !Valley(j, 1, h)) continue;
            }
            else if (_hold[j - 4] > h * 0.1 && _hold[j - 4] > _noiseHold * 2 || _hold[j + 4] > h * 0.1 && _hold[j + 4] > _noiseHold * 2) continue;
            // immagine di un segnale molto più forte dall'altra parte del centro
            int mir = 2 * half - j;
            if (!RealInput && mir > 0 && mir < n && _hold[mir] > h * 300) continue;
            cand.Add((j, h));
        }
        cand.Sort((a, b) => b.Hold.CompareTo(a.Hold));

        // canali: si tengono quelli che hanno ancora una portante (anche spostata di un bin), si chiudono quelli muti
        foreach (var c in _ch.Values.ToList())
        {
            int best = c.Bin;
            for (int d = -1; d <= 1; d++) if (_hold[c.Bin + d] > _hold[best] * 1.5) best = c.Bin + d;   // la portante è scivolata
            if (best != c.Bin && !_ch.ContainsKey(best)) { _ch.Remove(c.Bin); c.Bin = best; _ch[best] = c; }
            c.SnrDb = 10 * Math.Log10(_hold[c.Bin] / _noiseAvg);
            // chiuso dopo 15 s senza manipolazione (portante sparita o fissa); una pausa tra un passaggio e l'altro no:
            // il canale ricorda le parole e un nominativo si conferma anche al passaggio successivo
            double idleSec = c.IdleFrames * TickMs / 1000;
            if (idleSec > 15) { _ch.Remove(c.Bin); continue; }
        }
        foreach (var (bin, hold) in cand)
        {
            if (_ch.Keys.Any(b => Math.Abs(b - bin) <= 2)) continue;
            if (_ch.Count >= MaxChannels)
            {
                // posto pieno: esce il canale più debole se il nuovo è più forte di almeno 3 dB
                var weakest = _ch.Values.OrderBy(c => _hold[c.Bin]).First();
                if (hold < _hold[weakest.Bin] * 2) break;
                _ch.Remove(weakest.Bin);
            }
            var ch = new Channel(bin, TickMs) { SnrDb = 10 * Math.Log10(hold / _noiseAvg) };
            if (RealInput) ch.Picker = new CwCallPicker { Known = Known, Resolve = Resolve };
            ch.Dec.Text += s => OnText(ch, s);
            _ch[bin] = ch;
        }
    }

    /// <summary>Da un lato della portante (dir = ±1), entro 4 bin, il livello scende di 10 dB o fino al rumore.</summary>
    bool Valley(int j, int dir, double h)
    {
        for (int d = 2; d <= 4; d++)
        {
            double v = _hold[j + dir * d];
            if (v <= h * 0.1 || v <= _noiseHold * 2) return true;
        }
        return false;
    }

    public void Dispose()
    {
        _q?.CompleteAdding();
        try { _thread?.Join(1000); } catch { }
    }
}
