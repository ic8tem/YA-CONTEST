// YA-CONTEST — GPL-3.0-or-later
// Audio in rete delle radio (VoIP Kenwood KNS su UDP 60001, flusso audio Icom su UDP 50003) presentato in un solo modo:
// campioni mono float in −1..1 verso i decodificatori (CwAudioDecoder.Feed, RttyEngine.Process) e, se la radio lo
// permette, campioni float dal PC verso la radio (TX), ricampionati al ritmo del flusso.
// Qui anche gli attrezzi comuni ai due marchi: conversione PCM 16 bit, ricampionatore lineare a flusso continuo,
// controllo delle sequenze (buchi riempiti di silenzio, pacchetti tardivi o doppi scartati) e cadenzatore TX a 20 ms.
using System.Diagnostics;

namespace YaContest.Radio.Ports;

/// <summary>Audio di una radio collegata in rete.</summary>
public interface ILanAudio : IDisposable
{
    /// <summary>
    /// Audio ricevuto dalla radio: (campioni mono −1..1, quanti, frequenza di campionamento). Chiamato dal thread di
    /// ricezione: non bloccare. L'array è nuovo a ogni chiamata e può essere tenuto.
    /// </summary>
    event Action<float[], int, int>? Received;
    /// <summary>Frequenza di campionamento dell'audio ricevuto (Kenwood 16000; Icom quella concordata).</summary>
    int SampleRate { get; }
    /// <summary>La radio accetta audio dal PC (TX abilitato e permesso).</summary>
    bool CanTransmit { get; }
    void Start();
    void Stop();
    /// <summary>Audio da trasmettere (mono −1..1, a qualsiasi frequenza: viene ricampionato). Il PTT resta al CAT.</summary>
    void Send(float[] samples, int count, int rate);
}

/// <summary>Conversioni di campioni e ricampionamento.</summary>
public static class LanAudioDsp
{
    /// <summary>PCM 16 bit con segno little-endian → float −1..1.</summary>
    public static float[] Pcm16LeToFloat(ReadOnlySpan<byte> data)
    {
        int n = data.Length / 2;
        var o = new float[n];
        for (int i = 0; i < n; i++) o[i] = (short)(data[2 * i] | data[2 * i + 1] << 8) / 32768f;
        return o;
    }

    /// <summary>float → intero 16 bit con saturazione.</summary>
    public static short ToPcm16(float v)
    {
        var s = (int)MathF.Round(v * 32767f);
        return (short)Math.Clamp(s, short.MinValue, short.MaxValue);
    }

    /// <summary>Ricampionamento lineare di un blocco isolato (per blocchi consecutivi usare <see cref="LinearResampler"/>).</summary>
    public static float[] Resample(float[] samples, int count, int fromRate, int toRate)
    {
        var r = new LinearResampler(fromRate, toRate);
        var o = new List<float>(count * toRate / Math.Max(1, fromRate) + 2);
        r.Process(samples, count, o);
        return o.ToArray();
    }
}

/// <summary>
/// Ricampionatore lineare che conserva lo stato tra un blocco e l'altro (niente scatti ai bordi). Senza filtro
/// anti-alias: va bene per voce, CW e AFSK (contenuto sotto 3 kHz) verso 8-48 kHz.
/// </summary>
public sealed class LinearResampler
{
    readonly double _step;   // campioni d'ingresso per ogni campione d'uscita
    double _pos;             // posizione del prossimo campione d'uscita, relativa a _prev (0 = _prev)
    float _prev;
    bool _have;

    public LinearResampler(int fromRate, int toRate)
    {
        if (fromRate <= 0 || toRate <= 0) throw new ArgumentOutOfRangeException(nameof(fromRate));
        FromRate = fromRate; ToRate = toRate;
        _step = (double)fromRate / toRate;
    }

    public int FromRate { get; }
    public int ToRate { get; }

    public void Process(float[] samples, int count, List<float> output)
    {
        count = Math.Min(count, samples.Length);
        if (count <= 0) return;
        if (FromRate == ToRate) { for (int i = 0; i < count; i++) output.Add(samples[i]); return; }
        int start = 0;
        if (!_have) { _prev = samples[0]; _have = true; _pos = 0; start = 1; output.Add(_prev); _pos += _step; }
        // tra _prev (indice -1 relativo a samples[start]) e samples[i]
        for (int i = start; i < count; i++)
        {
            float cur = samples[i];
            while (_pos <= 1.0)
            {
                output.Add((float)(_prev + (cur - _prev) * _pos));
                _pos += _step;
            }
            _pos -= 1.0;
            _prev = cur;
        }
    }
}

/// <summary>
/// Sequenze dei pacchetti audio (16 bit, con giro): un buco piccolo diventa silenzio della stessa durata (i
/// decodificatori restano a tempo), un salto grande fa ripartire, un pacchetto tardivo o doppio si scarta.
/// </summary>
public sealed class LanAudioSequencer
{
    readonly int _maxFill;
    bool _have;
    ushort _expected;

    public LanAudioSequencer(int maxFillPackets = 10) { _maxFill = Math.Max(0, maxFillPackets); }

    public long Packets { get; private set; }
    public long Lost { get; private set; }
    public long Late { get; private set; }

    /// <summary>Restituisce -1 se il pacchetto va scartato, altrimenti quanti pacchetti di silenzio mettere prima.</summary>
    public int Accept(ushort seq)
    {
        if (!_have) { _have = true; _expected = (ushort)(seq + 1); Packets++; return 0; }
        int d = (short)(ushort)(seq - _expected);
        if (d < 0)
        {
            if (d < -1000) { _expected = (ushort)(seq + 1); Packets++; return 0; }   // l'altro capo è ripartito
            Late++;
            return -1;
        }
        _expected = (ushort)(seq + 1);
        Packets++;
        if (d == 0) return 0;
        Lost += d;
        return d <= _maxFill ? d : 0;
    }

    public void Reset() { _have = false; }
}

/// <summary>
/// Coda TX a ritmo costante: i campioni arrivano a blocchi qualsiasi e partono a trame di 20 ms (come fanno la radio e
/// wfview). Se la coda si svuota a metà trama, il resto viene completato con silenzio dopo 40 ms senza nuovi dati.
/// </summary>
internal sealed class LanTxPacer : IDisposable
{
    readonly object _lock = new();
    readonly Queue<short> _q = new();
    readonly Action<short[]> _sendFrame;
    readonly int _frame;
    readonly int _maxQueue;
    readonly Thread _thread;
    readonly ManualResetEventSlim _wake = new(false);
    volatile bool _stop;
    long _lastPush;

    public LanTxPacer(int sampleRate, Action<short[]> sendFrame, string name)
    {
        SampleRate = sampleRate;
        _frame = sampleRate / 50;
        _maxQueue = sampleRate * 60;   // al massimo 60 s in coda (un messaggio RTTY lungo passato tutto insieme)
        _sendFrame = sendFrame;
        _thread = new Thread(Run) { IsBackground = true, Name = name, Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    public int SampleRate { get; }
    public int FrameSamples => _frame;
    public long FramesSent;
    public long Overflow;
    public int Queued { get { lock (_lock) return _q.Count; } }

    public void Push(IReadOnlyList<float> samples, float gain)
    {
        lock (_lock)
        {
            foreach (var s in samples)
            {
                if (_q.Count >= _maxQueue) { Overflow++; continue; }
                _q.Enqueue(LanAudioDsp.ToPcm16(s * gain));
            }
            _lastPush = Stopwatch.GetTimestamp();
        }
        _wake.Set();
    }

    public void Clear() { lock (_lock) _q.Clear(); }

    void Run()
    {
        var sw = Stopwatch.StartNew();
        double next = 0;   // ms
        bool running = false;
        while (!_stop)
        {
            short[]? frame = null;
            lock (_lock)
            {
                bool idleLong = (Stopwatch.GetTimestamp() - _lastPush) * 1000.0 / Stopwatch.Frequency > 40;   // .NET 6: niente GetElapsedTime
                if (_q.Count >= _frame || (_q.Count > 0 && idleLong))
                {
                    frame = new short[_frame];
                    for (int i = 0; i < _frame && _q.Count > 0; i++) frame[i] = _q.Dequeue();
                }
            }
            if (frame == null)
            {
                running = false;
                _wake.Reset();
                _wake.Wait(10);
                continue;
            }
            double now = sw.Elapsed.TotalMilliseconds;
            if (!running || next < now - 60) { next = now; running = true; }   // ripartenza dopo una pausa
            // orario assoluto: anche con Sleep poco preciso la media resta 20 ms per trama
            while (!_stop && next > sw.Elapsed.TotalMilliseconds + 0.5) Thread.Sleep(1);
            try { _sendFrame(frame); } catch { }
            Interlocked.Increment(ref FramesSent);
            next += 20;
        }
    }

    public void Dispose()
    {
        _stop = true;
        _wake.Set();
        if (_thread != Thread.CurrentThread) _thread.Join(1000);
        _wake.Dispose();
    }
}
