// YA-CONTEST — GPL-3.0-or-later
// Qualità del collegamento con il server IP-TRX-CTRL e flusso a banda larga facoltativo.
// Soglie e isteresi come la «banda larga facoltativa» della 0.6.0 di IP-TRX-CTRL (stessa richiesta di IC8TEM, 23/12/2026),
// così client YA-CONTEST e client IP-TRX-CTRL si comportano allo stesso modo sulla stessa linea:
//  - instabile: perdita > 3 %, jitter > 40 ms o latenza (RTT) > 400 ms per 2 finestre di 2 s di fila → banda larga sospesa;
//  - stabile: perdita < 1 %, jitter < 20 ms e latenza < 250 ms per 5 finestre (10 s) → riattivata; dopo ogni sospensione il
//    tempo richiesto raddoppia fino a 2 minuti, per non insistere su una linea che balla.
// In più YA-CONTEST guarda la portata: se arrivano meno dell'85 % dei blocchi audio attesi (25 al secondo) la linea non
// regge nemmeno l'audio in cuffia, figuriamoci lo spettro; per tornare «buona» ne servono almeno il 95 %.
using System.Diagnostics;

namespace YaContest.Radio.IpTrx;

/// <summary>Flusso a banda larga (panadapter dal server): automatico secondo la linea, sempre, mai.</summary>
public enum WidebandMode { Auto, Always, Never }

/// <summary>Misure di una finestra (di solito 2 s).</summary>
/// <param name="RttMs">tempo di andata e ritorno (ping sul canale di controllo); NaN = sconosciuto</param>
/// <param name="JitterMs">variazione dei tempi di arrivo dei blocchi audio (RFC 3550)</param>
/// <param name="LossPercent">blocchi audio mancanti sul totale atteso nella finestra</param>
/// <param name="AudioRatio">blocchi audio arrivati / attesi per la durata della finestra (portata); NaN se non si aspetta audio</param>
/// <param name="HaveAudio">nella finestra è arrivato audio (il server manda la ricezione di continuo, tranne mentre trasmettiamo)</param>
/// <param name="KbpsIn">portata in arrivo (kbit/s), solo informativa</param>
public readonly record struct LinkSample(double RttMs, double JitterMs, double LossPercent, double AudioRatio, bool HaveAudio, double KbpsIn = 0)
{
    public override string ToString()
    {
        var ci = System.Globalization.CultureInfo.InvariantCulture;
        string rtt = double.IsNaN(RttMs) ? "—" : RttMs.ToString("0", ci);
        string ratio = double.IsNaN(AudioRatio) ? "—" : (AudioRatio * 100).ToString("0", ci) + " %";
        return $"RTT {rtt} ms, jitter {JitterMs.ToString("0", ci)} ms, perdita {LossPercent.ToString("0.0", ci)} %, audio {ratio}, {KbpsIn.ToString("0", ci)} kbit/s";
    }
}

/// <summary>Decide se il flusso a banda larga può passare. Logica pura: si prova con misure simulate.</summary>
public sealed class WidebandPolicy
{
    public const double BadLoss = 3, BadJitter = 40, BadRtt = 400, BadRatio = 0.85;
    public const double GoodLoss = 1, GoodJitter = 20, GoodRtt = 250, GoodRatio = 0.95;
    public const int BadWindows = 2, FirstGoodWindows = 5, MaxGoodWindows = 60;

    int _good, _bad, _needGood = FirstGoodWindows;

    public WidebandMode Mode { get; set; } = WidebandMode.Auto;
    /// <summary>Giudizio automatico sulla linea (vale solo in Automatico). Ogni collegamento parte fiducioso.</summary>
    public bool Stable { get; private set; } = true;
    /// <summary>Finestre buone di fila che servono ora per riattivare (raddoppiano a ogni sospensione).</summary>
    public int NeedGoodWindows => _needGood;
    /// <summary>Il flusso a banda larga deve passare.</summary>
    public bool Enabled => Mode switch { WidebandMode.Always => true, WidebandMode.Never => false, _ => Stable };
    /// <summary>Perché l'ultimo cambio (per il registro e il suggerimento nella barra).</summary>
    public string LastReason { get; private set; } = "";

    public static bool IsBad(LinkSample s) =>
        s.LossPercent > BadLoss || s.JitterMs > BadJitter || (!double.IsNaN(s.RttMs) && s.RttMs > BadRtt)
        || (s.HaveAudio && !double.IsNaN(s.AudioRatio) && s.AudioRatio < BadRatio);

    /// <summary>Linea buona: tutte le misure sotto le soglie «buone» e almeno un po' d'audio per giudicare.</summary>
    public static bool IsGood(LinkSample s) =>
        !IsBad(s) && s.HaveAudio && s.LossPercent < GoodLoss && s.JitterMs < GoodJitter
        && !double.IsNaN(s.RttMs) && s.RttMs < GoodRtt && (double.IsNaN(s.AudioRatio) || s.AudioRatio >= GoodRatio);

    /// <summary>Una finestra di misure. Restituisce true se <see cref="Enabled"/> è cambiato.</summary>
    public bool Evaluate(LinkSample s)
    {
        bool before = Enabled;
        if (Stable)
        {
            _bad = IsBad(s) ? _bad + 1 : 0;
            if (_bad >= BadWindows)
            {
                Stable = false; _bad = 0; _good = 0;
                LastReason = $"collegamento instabile ({s}); riprova dopo {_needGood * 2} s stabili";
            }
        }
        else
        {
            _good = IsGood(s) ? _good + 1 : 0;
            if (_good >= _needGood)
            {
                Stable = true; _good = 0;
                _needGood = Math.Min(_needGood * 2, MaxGoodWindows);
                LastReason = $"collegamento di nuovo stabile ({s})";
            }
        }
        return before != Enabled;
    }

    /// <summary>Nuovo collegamento: si riparte fiduciosi, con l'attesa più breve.</summary>
    public void Reset() { Stable = true; _good = 0; _bad = 0; _needGood = FirstGoodWindows; LastReason = ""; }

    /// <summary>Testo per la barra di stato.</summary>
    public string StatusText => Enabled ? "Remoto: banda larga" : "Remoto: solo comandi e audio";
}

/// <summary>
/// Misura la linea: blocchi audio in arrivo (numero di sequenza e istante), risposte ai ping, byte ricevuti.
/// Thread-safe; <see cref="TakeWindow"/> chiude una finestra e ne restituisce le misure.
/// </summary>
public sealed class LinkMeter
{
    readonly object _lock = new();
    readonly Func<double> _nowMs;
    readonly double _frameMs;
    double _windowStart;
    long _expected, _lost, _frames, _bytes;
    uint _lastSeq;
    bool _haveSeq;
    double _lastArrival = double.NaN, _jitter;
    double _rtt = double.NaN;

    public LinkMeter(double frameMs = IpTrxAudioFormat.FrameMs, Func<double>? nowMs = null)
    {
        _frameMs = frameMs;
        var sw = Stopwatch.StartNew();
        _nowMs = nowMs ?? (() => sw.Elapsed.TotalMilliseconds);
        _windowStart = _nowMs();
    }

    public double RttMs { get { lock (_lock) return _rtt; } }
    public double JitterMs { get { lock (_lock) return _jitter; } }

    /// <summary>Un blocco audio arrivato (numero di sequenza del server).</summary>
    public void OnAudio(uint seq, int bytes)
    {
        lock (_lock)
        {
            double now = _nowMs();
            _frames++; _bytes += bytes;
            if (_haveSeq)
            {
                long d = (long)seq - _lastSeq;
                if (d <= 0 || d > 1000) { _lastSeq = seq; _lastArrival = now; return; }   // doppione, ripartenza del server
                _expected += d; _lost += d - 1;
                if (!double.IsNaN(_lastArrival))
                {
                    // jitter RFC 3550: scarto tra la distanza d'arrivo e quella attesa dalle sequenze, media 1/16
                    double dev = Math.Abs((now - _lastArrival) - d * _frameMs);
                    _jitter += (dev - _jitter) / 16.0;
                }
            }
            else _expected++;
            _haveSeq = true; _lastSeq = seq; _lastArrival = now;
        }
    }

    /// <summary>Byte arrivati che non sono audio (telemetria, spettro).</summary>
    public void OnBytes(int bytes) { lock (_lock) _bytes += bytes; }

    public void OnRtt(double ms) { lock (_lock) _rtt = double.IsNaN(_rtt) ? ms : _rtt * 0.7 + ms * 0.3; }

    /// <summary>Si ricomincia (nuovo collegamento): niente sequenze né jitter vecchi.</summary>
    public void Reset()
    {
        lock (_lock)
        {
            _expected = _lost = _frames = _bytes = 0; _haveSeq = false; _lastArrival = double.NaN; _jitter = 0; _rtt = double.NaN;
            _windowStart = _nowMs();
        }
    }

    /// <summary>Chiude la finestra. <paramref name="expectAudio"/> = false mentre si trasmette (il server non manda la ricezione).</summary>
    public LinkSample TakeWindow(bool expectAudio)
    {
        lock (_lock)
        {
            double now = _nowMs(), dur = Math.Max(1, now - _windowStart);
            double loss = _expected > 0 ? 100.0 * _lost / _expected : 0;
            double ratio = expectAudio ? Math.Min(1.5, _frames / (dur / _frameMs)) : double.NaN;
            var s = new LinkSample(_rtt, _jitter, loss, ratio, _frames > 0, _bytes * 8.0 / dur);
            _expected = _lost = _frames = _bytes = 0;
            _windowStart = now;
            if (now - (double.IsNaN(_lastArrival) ? now : _lastArrival) > 4 * _frameMs) _lastArrival = double.NaN;   // dopo una pausa niente falso jitter
            return s;
        }
    }
}
