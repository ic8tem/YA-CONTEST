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

    // panadapter: spettro largo dall'IQ; il dispositivo si apre anche senza il decodificatore CW
    IqSpectrum? _pan;
    /// <summary>Una riga dello spettro del panadapter: dB per bin, centro dell'SDR (Hz, frequenza IF dell'SDR), campionamento.</summary>
    public event Action<float[], double, double>? PanadapterRow;
    /// <summary>La sorgente del panadapter è accesa (SDRplay o IC-7610).</summary>
    public bool SdrRunning => PanDevice != null;

    /// <summary>Frequenza vera (kHz) di un punto dello spettro del panadapter (Hz sulla IF della sorgente I/Q).</summary>
    public double SdrIfToRfKHz(double ifHz) => PanXvtr.ToRf(ifHz) / 1000;
    /// <summary>Frequenza sulla IF della sorgente I/Q del panadapter (Hz) per una frequenza vera (kHz).</summary>
    public double SdrRfToIfHz(double rfKHz) => PanXvtr.ToIf(rfKHz * 1000);

    Sdrplay? OpenSdrDevice()
    {
        if (_sdr != null) return _sdr;
        var ifHz = SdrXvtr.ToIf(_w.FreqKHz * 1000);
        _sdrCenterHz = ifHz + SdrSideOffsetHz;
        var dev = new Sdrplay();
        dev.Open(_sdrCenterHz, _s.SdrplayRate, Math.Clamp(_s.SdrplayGainReduction, 20, 59), Math.Clamp(_s.SdrplayLna, 0, 9), _s.SdrplayAgc);
        dev.Samples += (i, q, n) => { if (PanFromIcom) return; _pan?.Push(i, q, n, dev.SampleRate); _skim?.Push(i, q, n); };   // con l'IC-7610 il panadapter è suo
        _sdr = dev;
        UpdateSkimmer();
        return dev;
    }

    void StartSdr(CwAudioDecoder? d)
    {
        if (!_s.SdrplayOn || d == null) return;
        if (_sdrLentToVhf) { _w.Toast("SDRplay: in uso dal panadapter del modulo VHF (chiudilo lì per la ricezione CW dall'SDR)"); return; }
        if (_lanAudio != null && _s.SdrplayDiversity) { _w.Toast("SDRplay: la diversity lavora con l'audio della scheda audio, non con la radio in rete"); return; }
        try
        {
            var dev = OpenSdrDevice()!;
            var ifHz = SdrXvtr.ToIf(_w.FreqKHz * 1000);
            int rate = d.CaptureRate > 0 ? d.CaptureRate : 12000;
            var ch = new IqCwChannel(dev.SampleRate, ifHz - dev.CenterHz, _s.CwPitchHz, rate, Math.Clamp(_s.CwFilterHz, 200, 2400));
            var div = _s.SdrplayDiversity ? new DiversityCombiner(rate, _s.CwPitchHz) : null;
            dev.Samples += (i, q, n) =>
            {
                if (_sdrCh != ch) return;   // canale CW chiuso (il dispositivo può restare aperto per il panadapter)
                var y = ch.Process(i, q, n);
                if (div != null) div.PushB(y, y.Length);
                else lock (_sdrOnly) { foreach (var v in y) _sdrOnly.Enqueue(v); while (_sdrOnly.Count > rate * 2) _sdrOnly.Dequeue(); }
            };
            d.Combine = div != null
                ? (x, n, r) => { div.PushA(x, n); return div.Pull(); }
                : (x, n, r) => { lock (_sdrOnly) { var a = _sdrOnly.ToArray(); _sdrOnly.Clear(); return a; } };   // solo SDR
            _sdrCh = ch; _div = div;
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
        _sdrCh = null; _div = null;
        lock (_sdrOnly) _sdrOnly.Clear();
        if (_pan != null && !PanFromIcom) return;   // il panadapter è aperto: il dispositivo resta acceso
        Safe(() => _sdr?.Dispose());
        _sdr = null;
        if (PanDevice == null) StopSkimmer();
    }

    /// <summary>Apre il panadapter: accende l'SDR se non lo è già (anche fuori dal CW).</summary>
    public bool OpenPanadapter()
    {
        if (_sdrLentToVhf) { _w.Toast("Panadapter: l'SDR è in uso dal modulo VHF"); return false; }
        if (PanFromIcom) return OpenIcomPanadapter();
        if (PanFromRig)
        {
            // spettro della radio: dal server IP-TRX-CTRL (flusso a banda larga) o dallo scopio di un'Icom in rete
            _pan ??= NewPanSpectrum(1024);   // segna il panadapter aperto; le righe arrivano già pronte (EmitRigLine)
            if (OpenRigPanadapter()) return true;
            _pan = null; return false;
        }
        bool fake = Environment.GetEnvironmentVariable("YA_FAKE_SDR") == "1";   // solo per i test senza RSP
        if (!fake && !SdrplayInstalled) { _w.Toast("Panadapter: API SDRplay non installata (si scarica dal sito di SDRplay)"); return false; }
        if (!fake && !_s.SdrplayOn) { _w.Toast("Panadapter: accendi l'SDRplay in Impostazioni › Radio, keyer e audio"); return false; }
        try
        {
            if (_pan == null)
            {
                _pan = new IqSpectrum(4096, Math.Clamp(_s.PanWfRowsPerSec, 2, 40));
                _pan.Row += r => { var d = PanDevice; if (d != null) PanadapterRow?.Invoke(r, d.CenterHz, d.SampleRate); else if (_fakeRate > 0) PanadapterRow?.Invoke(r, _fakeCenter, _fakeRate); };
            }
            if (fake) { StartFakeSdr(); UpdateSkimmer(); return true; }
            OpenSdrDevice();
            return true;
        }
        catch (Exception ex)
        {
            Diagnostics.Write("SDRplay", ex);
            _w.Toast("Panadapter: " + ErrorText.Of(ex));
            _pan = null; return false;
        }
    }

    double _fakeCenter, _fakeRate;
    CancellationTokenSource? _fakeCts;

    /// <summary>IQ simulato (rumore + qualche portante CW intorno alla frequenza della radio) per provare il panadapter senza RSP.</summary>
    void StartFakeSdr()
    {
        _fakeCts?.Cancel(); _fakeCts = new CancellationTokenSource(); var ct = _fakeCts.Token;
        _fakeRate = 192000; _fakeCenter = SdrXvtr.ToIf(_w.FreqKHz * 1000) + SdrSideOffsetHz;
        double rf0 = _w.FreqKHz;
        var tones = new[] { -30.0, -12.5, 0.0, 4.2, 18.0, 41.0 }.Select(k => SdrXvtr.ToIf((rf0 + k) * 1000) - _fakeCenter).ToArray();
        // con YA_FAKE_SDR_CW=1 (solo prove dello skimmer) le portanti sono manipolate in CW con testi da contest
        var keying = Environment.GetEnvironmentVariable("YA_FAKE_SDR_CW") == "1"
            ? new[] { ("CQ TEST IK1ABC IK1ABC JN45", 24.0), ("TEST OE3XYZ OE3XYZ JN88EF", 30.0), ("CQ TEST S51DX S51DX JN76", 20.0),
                      ("CQ DE 9A2AA 9A2AA JN95", 26.0), ("TEST DL1ABC DL1ABC JO62", 22.0), ("VVV DE IQ8BB/B IQ8BB/B JN70MF", 16.0) }
                .Select((x, n) => new YaContest.Rtty.Cw.MorseKeying(x.Item1, x.Item2, 1.0 + 0.3 * n)).ToArray()
            : null;
        _ = Task.Run(async () =>
        {
            var rnd = new Random(1); long n0 = 0; const int blk = 4096;
            var i = new float[blk]; var q = new float[blk];
            while (!ct.IsCancellationRequested)
            {
                for (int k = 0; k < blk; k++)
                {
                    double t = (n0 + k) / _fakeRate, re = (rnd.NextDouble() - 0.5) * 0.02, im = (rnd.NextDouble() - 0.5) * 0.02;
                    for (int j = 0; j < tones.Length; j++)
                    {
                        double f = tones[j], amp = keying == null ? 0.01 : 0.01 * keying[j].Envelope(t, 0.2 * j);
                        if (amp > 0) { re += amp * Math.Cos(2 * Math.PI * f * t); im += amp * Math.Sin(2 * Math.PI * f * t); }
                    }
                    i[k] = (float)re; q[k] = (float)im;
                }
                n0 += blk;
                _pan?.Push(i, q, blk, _fakeRate);
                _skim?.Push(i, q, blk);
                await Task.Delay((int)(1000.0 * blk / _fakeRate), ct).ConfigureAwait(false);
            }
        }, ct);
    }

    public void ClosePanadapter()
    {
        _pan = null;
        CloseRigPanadapter();
        _fakeCts?.Cancel(); _fakeCts = null; _fakeRate = 0;
        CloseIcomIq();
        if (_sdrCh == null) { Safe(() => _sdr?.Dispose()); _sdr = null; }   // acceso solo per il panadapter
        if (PanDevice == null) StopSkimmer();
    }

    /// <summary>L'SDR segue la radio: si sposta il canale dentro la banda ricevuta e si ricentra solo quando serve.</summary>
    void SdrFollow()
    {
        var dev = _sdr; var ch = _sdrCh;
        if (dev == null) return;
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
                if (!PanFromIcom) _skim?.Retune();   // le portanti sono altrove nello spettro
            }
            if (ch != null) ch.Offset = off;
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
