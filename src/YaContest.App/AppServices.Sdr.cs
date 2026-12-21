// YA-CONTEST — GPL-3.0-or-later
// SDRplay in ricezione per il CW (come NBMODES-IC8TEM): l'SDR segue la frequenza della radio (con i transverter),
// il canale CW si ricava dall'IQ e va al decodificatore da solo oppure in diversity con l'audio della radio.
// Transverter della radio: la radio lavora sulla IF, programma, log e cluster sulla frequenza vera.
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    Sdrplay? _sdr;
    IqCwChannel? _sdrCh;
    DiversityCombiner? _div;
    readonly Queue<float> _sdrOnly = new();
    double _sdrCenterHz;
    const double SdrSideOffsetHz = 25000;   // il centro dell'SDR sta a lato del segnale: niente componente continua sopra

    Transverter RigXvtr => new(_s.RigXvtrOn, _s.RigXvtrLoMHz * 1e6, _s.RigXvtrInverted);
    // l'SDR dietro il transverter della radio (sulla sua IF) fa la stessa sottrazione: niente 144350 sull'SDR, ma RF − oscillatore
    Transverter SdrXvtr => _s.SdrXvtrOn ? new(true, _s.SdrXvtrLoMHz * 1e6, _s.SdrXvtrInverted)
                         : _s.SdrXvtrSameAsRig ? RigXvtr : Transverter.None;

    /// <summary>Frequenza vera (kHz) da quella letta sulla radio (IF del transverter).</summary>
    public double RigToRf(double ifKHz) => RigXvtr.ToRf(ifKHz * 1000) / 1000;
    /// <summary>Frequenza da impostare sulla radio (IF) per lavorare su <paramref name="rfKHz"/>.</summary>
    public double RigToIf(double rfKHz) => RigXvtr.ToIf(rfKHz * 1000) / 1000;

    public static bool SdrplayInstalled => Sdrplay.ApiInstalled();

    void StartSdr(CwAudioDecoder? d)
    {
        if (!_s.SdrplayOn || d == null) return;
        if (_lanAudio != null && _s.SdrplayDiversity) { _w.Toast("SDRplay: la diversity lavora con l'audio della scheda audio, non con la radio in rete"); return; }
        try
        {
            var ifHz = SdrXvtr.ToIf(_w.FreqKHz * 1000);
            _sdrCenterHz = ifHz + SdrSideOffsetHz;
            var dev = new Sdrplay();
            dev.Open(_sdrCenterHz, _s.SdrplayRate, Math.Clamp(_s.SdrplayGainReduction, 20, 59), Math.Clamp(_s.SdrplayLna, 0, 9), _s.SdrplayAgc);
            int rate = d.CaptureRate > 0 ? d.CaptureRate : 12000;
            var ch = new IqCwChannel(dev.SampleRate, ifHz - _sdrCenterHz, _s.CwPitchHz, rate, Math.Clamp(_s.CwFilterHz, 200, 2400));
            var div = _s.SdrplayDiversity ? new DiversityCombiner(rate, _s.CwPitchHz) : null;
            dev.Samples += (i, q, n) =>
            {
                var y = ch.Process(i, q, n);
                if (div != null) div.PushB(y, y.Length);
                else lock (_sdrOnly) { foreach (var v in y) _sdrOnly.Enqueue(v); while (_sdrOnly.Count > rate * 2) _sdrOnly.Dequeue(); }
            };
            d.Combine = div != null
                ? (x, n, r) => { div.PushA(x, n); return div.Pull(); }
                : (x, n, r) => { lock (_sdrOnly) { var a = _sdrOnly.ToArray(); _sdrOnly.Clear(); return a; } };   // solo SDR
            _sdr = dev; _sdrCh = ch; _div = div;
            _w.Toast($"SDRplay {dev.Serial}: {(div != null ? "diversity con la radio" : "ricezione CW dall'SDR")} · {dev.SampleRate / 1000:0} kS/s");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("SDRplay", ex);
            _w.Toast("SDRplay: " + ErrorText.Of(ex));
            StopSdr();
        }
    }

    void StopSdr()
    {
        if (_cwRx != null) _cwRx.Combine = null;
        Safe(() => _sdr?.Dispose());
        _sdr = null; _sdrCh = null; _div = null;
        lock (_sdrOnly) _sdrOnly.Clear();
    }

    /// <summary>L'SDR segue la radio: si sposta il canale dentro la banda ricevuta e si ricentra solo quando serve.</summary>
    void SdrFollow()
    {
        var dev = _sdr; var ch = _sdrCh;
        if (dev == null || ch == null) return;
        try
        {
            var ifHz = SdrXvtr.ToIf(_w.FreqKHz * 1000);
            var off = ifHz - _sdrCenterHz;
            // LO lock (come SDRuno): il centro resta fermo finché la frequenza è dentro la banda ricevuta;
            // senza LO lock si ricentra anche per non stare sulla componente continua
            bool recenter = _s.SdrplayLoLock ? Math.Abs(off) > dev.SampleRate * 0.45 : Math.Abs(off) > dev.SampleRate * 0.35 || Math.Abs(off) < 5000;
            if (recenter)
            {
                _sdrCenterHz = ifHz + SdrSideOffsetHz;
                if (dev.SetCenterHz(_sdrCenterHz)) off = -SdrSideOffsetHz;
                else off = ifHz - dev.CenterHz;
            }
            ch.Offset = off;
        }
        catch (Exception ex) { Diagnostics.Write("SDRplay", ex); }
    }

    /// <summary>Stato per la riga del CW: chi riceve meglio e il ritardo fra i due ricevitori.</summary>
    string SdrStatus()
    {
        if (_sdr == null) return "";
        if (_div == null) return " · SDRplay";
        return $" · diversity: {(_div.UsingB ? "SDR" : "radio")} (radio {_div.SnrA:0} dB, SDR {_div.SnrB:0} dB, ritardo {_div.LagMs:0} ms)";
    }
}
