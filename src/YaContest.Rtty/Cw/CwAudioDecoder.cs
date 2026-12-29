// YA-CONTEST — decodificatore CW dal canale audio della radio (scheda audio)
// Copyright (C) 2026 YA-CONTEST contributors
// Decodificatore e catena di ricezione: CWKey di IZ0JNY (CwReceiver, CwDecoder), GPL-3.0-or-later.
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text;
using System.Collections.Concurrent;

namespace YaContest.Rtty.Cw;

/// <summary>
/// Decodificatore CW su un ingresso della scheda audio: la libreria nativa (yartty, handle senza
/// decodificatori RTTY) cattura l'audio e lo tiene nella sua coda grezza; <see cref="Poll"/>, chiamato da un
/// timer dell'interfaccia (ogni 50–100 ms), la svuota, la passa a <see cref="CwReceiver"/> (ricampiona a
/// 8 kHz, aggancia il segnale vicino al pitch, misura la velocità) e restituisce il testo decodificato.
/// Senza scheda audio si può alimentare con <see cref="Feed"/> (file, prove).
/// Con <see cref="UseDeep"/> (solo .NET 8) lo stesso audio va anche a DeepCW, la rete neurale di e04 (porting di
/// IZ0JNY in CWKey), su un thread a parte: il testo arriva con circa 2 s di ritardo ma regge segnali deboli e QSB.
/// Il decodificatore classico resta acceso per la velocità (WPM) e per agganciare il segnale.
/// </summary>
public sealed class CwAudioDecoder : IDisposable
{
    readonly CwReceiver _rx;
    readonly StringBuilder _pending = new();
    readonly object _gate = new();
    RttyEngine? _capture;
    float[] _buf = new float[4096];

    readonly StringBuilder _deepPending = new();
    readonly object _deepLock = new();
#if DEEPCW
    static readonly Lazy<DeepCwModel?> Model = new(() => { try { return DeepCwModel.TryLoad(); } catch { return null; } });
    DeepCwStream? _deep;
    StreamResampler? _deepRs;
    BlockingCollection<float[]>? _deepQ;
    Thread? _deepThread;
#endif

    /// <summary>DeepCW c'è in questa versione del programma (.NET 8 con ONNX Runtime e il modello) e si carica.</summary>
    public static bool DeepAvailable
    {
#if DEEPCW
        get => Model.Value != null;
#else
        get => false;
#endif
    }

    /// <summary>Motivo per cui DeepCW non c'è (vuoto se c'è).</summary>
    public static string DeepUnavailableReason =>
#if DEEPCW
        DeepAvailable ? "" : "modello DeepCW o ONNX Runtime non caricati";
#else
        "non disponibile nella versione per Windows 7";
#endif

    /// <summary>Testo da DeepCW invece che dal decodificatore classico (se <see cref="DeepAvailable"/>).</summary>
    public bool UseDeep
    {
#if DEEPCW
        get => _deepQ != null;
        set
        {
            if (value == (_deepQ != null)) return;
            if (value) StartDeep(); else StopDeep();
        }
#else
        get => false;
        set { }
#endif
    }

    /// <summary>Tempo dell'ultimo passo di DeepCW (ms), 0 se spento.</summary>
    public double DeepLastRunMs
    {
#if DEEPCW
        get => _deep?.LastRunMs ?? 0;
#else
        get => 0;
#endif
    }

#if DEEPCW
    void StartDeep()
    {
        // il modello (ONNX Runtime) si carica sul thread di DeepCW: l'audio intanto resta in coda e l'interfaccia non aspetta
        var q = new BlockingCollection<float[]>();
        _deepRs = null;
        _deepQ = q;
        _deepThread = new Thread(() =>
        {
            try
            {
                var m = Model.Value;
                if (m == null) { _deepQ = null; return; }
                var d = new DeepCwStream(m, _rx.DecodeHz);
                d.Text += t => { lock (_gate) _deepPending.Append(t); };
                lock (_deepLock) _deep = d;
                foreach (var chunk in q.GetConsumingEnumerable())
                {
                    lock (_deepLock)
                    {
                        d.TargetHz = _rx.DecodeHz;   // segue il segnale agganciato dal decodificatore classico
                        d.Process(chunk);
                    }
                }
            }
            catch { }
        }) { IsBackground = true, Name = "DeepCW", Priority = ThreadPriority.BelowNormal };
        _deepThread.Start();
    }

    void StopDeep()
    {
        var q = _deepQ; var t = _deepThread;
        _deepQ = null; _deepThread = null; _deep = null; _deepRs = null;
        q?.CompleteAdding();
        try { t?.Join(2000); } catch { }
        lock (_gate) _deepPending.Clear();
    }
#endif

    /// <summary>
    /// Fine dell'audio (file, prove): DeepCW finisce la coda e decodifica anche gli ultimi secondi.
    /// Dopo, DeepCW resta spento.
    /// </summary>
    public void FinishInput()
    {
#if DEEPCW
        var q = _deepQ; var t = _deepThread;
        if (q == null) return;
        _deepQ = null; _deepThread = null;
        q.CompleteAdding();
        t?.Join();
        var d = _deep; _deep = null;
        if (d != null) lock (_deepLock) d.Flush();
#endif
    }

    /// <summary>Testo decodificato a ogni <see cref="Poll"/> che ne trova (caratteri, « » tra le parole, «*» sconosciuto, «&lt;SK&gt;»…).</summary>
    public event Action<string>? TextReceived;

    /// <summary>Decodificatore senza audio: si alimenta con <see cref="Feed"/>.</summary>
    public CwAudioDecoder(double pitchHz = 600)
    {
        _rx = new CwReceiver(pitchHz);
        _rx.Decoder.Text += s => { lock (_gate) _pending.Append(s); };
    }

    /// <summary>
    /// Apre la cattura sul dispositivo <paramref name="deviceIndex"/> (−1 = predefinito), canale 0 = L+R, 1 = L, 2 = R,
    /// a <paramref name="captureRate"/> Hz. Lancia <see cref="InvalidOperationException"/> se la scheda audio non si apre
    /// (o <see cref="DllNotFoundException"/> se manca la libreria nativa).
    /// </summary>
    public static CwAudioDecoder Open(int deviceIndex = -1, int channel = 0, double pitchHz = 600, int captureRate = 12000)
    {
        var d = new CwAudioDecoder(pitchHz);
        try
        {
            // handle di sola cattura: nessun decodificatore RTTY (i toni servono solo a validare i parametri)
            d._capture = new RttyEngine(captureRate, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None);
            d._capture.StartCapture(deviceIndex, channel);
        }
        catch
        {
            d.Dispose();
            throw;
        }
        return d;
    }

    public CwReceiver Receiver => _rx;
    public bool IsCapturing => _capture?.IsCapturing == true;
    /// <summary>Frequenza di campionamento della cattura (0 senza scheda audio).</summary>
    public int CaptureRate => _capture?.SampleRate ?? 0;

    /// <summary>Pitch del CW in Hz (200–1500): il decodificatore aggancia il segnale più vicino entro ±<see cref="SearchHz"/>.</summary>
    public double PitchHz
    {
        get => _rx.PitchHz;
        set => _rx.SetPitch(value);
    }

    /// <summary>Ricerca del segnale attorno al pitch (Hz).</summary>
    public double SearchHz { get => _rx.SearchHz; set => _rx.SearchHz = value; }
    /// <summary>Aggancio automatico al segnale più vicino al pitch.</summary>
    public bool AutoTrack { get => _rx.AutoTrack; set => _rx.AutoTrack = value; }
    /// <summary>Velocità misurata (WPM).</summary>
    public double Wpm => _rx.Decoder.Wpm;
    /// <summary>Frequenza audio su cui il decodificatore lavora (Hz).</summary>
    public double DecodeHz => _rx.DecodeHz;
    public double SnrDb => _rx.Decoder.SnrDb;
    public bool KeyDown => _rx.Decoder.KeyDown;
    public bool SpeedLocked => _rx.Decoder.SpeedLocked;
    /// <summary>Velocità fissa in WPM; 0 = automatica.</summary>
    public int FixedWpm { get => _rx.Decoder.FixedWpm; set => _rx.Decoder.FixedWpm = value; }

    /// <summary>
    /// Diversity (SDR): l'audio catturato dalla scheda passa da qui prima del decodificatore e ne esce combinato con
    /// l'altro ricevitore. Null = audio della radio diretto.
    /// </summary>
    public Func<float[], int, int, float[]>? Combine { get; set; }

    /// <summary>Audio della radio: passa dalla diversity, se c'è, e poi al decodificatore.</summary>
    public void FeedRadio(float[] samples, int count, int rate)
    {
        if (Combine is { } comb) { var y = comb(samples, count, rate); if (y.Length > 0) Feed(y, y.Length, rate); }
        else Feed(samples, count, rate);
    }

    /// <summary>
    /// Copia dell'audio che entra nel decodificatore (tutta la banda passante del ricevitore), per lo skimmer audio:
    /// campioni, quanti, frequenza di campionamento. Chi la riceve non deve trattenere l'array.
    /// </summary>
    public Action<float[], int, int>? AudioTap { get; set; }

    /// <summary>Audio mono (−1..1) a <paramref name="rate"/> Hz, da qualunque sorgente.</summary>
    public void Feed(float[] samples, int count, int rate)
    {
        if (count <= 0) return;
        try { AudioTap?.Invoke(samples, count, rate); } catch { }
        lock (_rx) _rx.Process(samples, count, rate);
#if DEEPCW
        var q = _deepQ;
        if (q != null && !q.IsAddingCompleted)
        {
            if (_deepRs == null || _deepRs.InRate != rate) _deepRs = new StreamResampler(rate, DeepCwModel.SampleRate);
            var y = _deepRs.Process(samples, count);
            // oltre circa 40 s di arretrato (PC troppo lento) si perde un pezzo invece di riempire la memoria
            try { if (y.Length > 0 && q.Count < 2000) q.Add(y); } catch (InvalidOperationException) { }
        }
#endif
    }

    /// <summary>
    /// Svuota la cattura (se c'è) nel decodificatore e restituisce il testo arrivato da allora
    /// (stringa vuota se niente), alzando <see cref="TextReceived"/>.
    /// </summary>
    public string Poll()
    {
        var cap = _capture;
        if (cap != null)
        {
            int n;
            while ((n = cap.ReadRaw(_buf)) > 0)
            {
                FeedRadio(_buf, n, cap.SampleRate);
                if (n < _buf.Length) break;
            }
        }
        string text;
        lock (_gate)
        {
            bool deep = UseDeep || _deepPending.Length > 0;
            var sb = deep ? _deepPending : _pending;
            text = sb.ToString();
            _pending.Clear(); _deepPending.Clear();
        }
        if (text.Length > 0) TextReceived?.Invoke(text);
        return text;
    }

    /// <summary>Riporta la velocità a 20 WPM e svuota il simbolo in corso e il testo non letto.</summary>
    public void Reset()
    {
        lock (_rx) _rx.Decoder.Reset();
#if DEEPCW
        lock (_deepLock) _deep?.Reset();
#endif
        lock (_gate) { _pending.Clear(); _deepPending.Clear(); }
        try { _capture?.ClearRaw(); } catch { }
    }

    public void Dispose()
    {
#if DEEPCW
        StopDeep();
#endif
        var c = _capture;
        _capture = null;
        if (c != null)
        {
            try { c.StopCapture(); } catch { }
            c.Dispose();
        }
    }
}
