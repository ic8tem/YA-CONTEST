// YA-CONTEST — decodificatore CW dal canale audio della radio (scheda audio)
// Copyright (C) 2026 YA-CONTEST contributors
// Decodificatore e catena di ricezione: CWKey di IZ0JNY (CwReceiver, CwDecoder), GPL-3.0-or-later.
// SPDX-License-Identifier: GPL-3.0-or-later
using System.Text;

namespace YaContest.Rtty.Cw;

/// <summary>
/// Decodificatore CW su un ingresso della scheda audio: la libreria nativa (yartty, handle senza
/// decodificatori RTTY) cattura l'audio e lo tiene nella sua coda grezza; <see cref="Poll"/>, chiamato da un
/// timer dell'interfaccia (ogni 50–100 ms), la svuota, la passa a <see cref="CwReceiver"/> (ricampiona a
/// 8 kHz, aggancia il segnale vicino al pitch, misura la velocità) e restituisce il testo decodificato.
/// Senza scheda audio si può alimentare con <see cref="Feed"/> (file, prove).
/// </summary>
public sealed class CwAudioDecoder : IDisposable
{
    readonly CwReceiver _rx;
    readonly StringBuilder _pending = new();
    readonly object _gate = new();
    RttyEngine? _capture;
    float[] _buf = new float[4096];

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

    /// <summary>Audio mono (−1..1) a <paramref name="rate"/> Hz, da qualunque sorgente.</summary>
    public void Feed(float[] samples, int count, int rate)
    {
        if (count <= 0) return;
        lock (_rx) _rx.Process(samples, count, rate);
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
                Feed(_buf, n, cap.SampleRate);
                if (n < _buf.Length) break;
            }
        }
        string text;
        lock (_gate)
        {
            text = _pending.ToString();
            _pending.Clear();
        }
        if (text.Length > 0) TextReceived?.Invoke(text);
        return text;
    }

    /// <summary>Riporta la velocità a 20 WPM e svuota il simbolo in corso e il testo non letto.</summary>
    public void Reset()
    {
        lock (_rx) _rx.Decoder.Reset();
        lock (_gate) _pending.Clear();
        try { _capture?.ClearRaw(); } catch { }
    }

    public void Dispose()
    {
        var c = _capture;
        _capture = null;
        if (c != null)
        {
            try { c.StopCapture(); } catch { }
            c.Dispose();
        }
    }
}
