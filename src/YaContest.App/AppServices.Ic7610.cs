// YA-CONTEST — GPL-3.0-or-later
// IC-7610 (I/Q dalla porta USB 3) come sorgente del panadapter e dello skimmer CW, in alternativa a SDRplay.
// Non c'è un oscillatore da sintonizzare: il centro dello spettro è la frequenza della radio (letta via CAT, sulla IF se
// c'è il transverter) più uno spostamento impostabile; la frequenza vera passa per il transverter della radio, così in
// VHF con il transverter il panadapter mostra 144 MHz e non 28 MHz.
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    Ic7610Iq? _icom;
    string _icomStatus = "";

    /// <summary>Il panadapter (e lo skimmer) prendono l'I/Q dall'IC-7610 invece che da SDRplay.</summary>
    bool PanFromIcom => _s.PanSource == Settings.PanSourceIc7610;
    /// <summary>La sorgente I/Q accesa del panadapter, se c'è.</summary>
    IIqSource? PanDevice => PanFromIcom ? _icom : PanFromRig ? null : _sdr;
    /// <summary>Transverter fra la sorgente I/Q del panadapter e la frequenza vera.</summary>
    Transverter PanXvtr => PanFromIcom || PanFromRig ? RigXvtr : SdrXvtr;

    /// <summary>Il centro dello spettro segue la radio a ogni QSY (IC-7610): la cascata scorre di lato invece di ripartire.</summary>
    public bool PanCenterFollowsRig => PanFromIcom || PanFromRig;

    /// <summary>Nome della sorgente del panadapter per titoli e messaggi.</summary>
    public string PanSourceName => PanFromIcom ? "IC-7610" : PanFromRig ? (RemoteActive ? "radio remota (IP-TRX-CTRL)" : "scopio della radio") : YaContest.Panadapter.IqSources.Name(SdrKind);

    /// <summary>Testo del panadapter finché non arrivano dati (stato dell'IC-7610 o dell'SDRplay).</summary>
    public string PanadapterWaitText => PanFromRig ? RigPanWaitText() : PanFromIcom
        ? (_icom == null ? "IC-7610 spento" : "IC-7610: " + (_icomStatus.Length > 0 ? _icomStatus : "in attesa dei dati I/Q…"))
        : _sdr == null ? PanSourceName + " spento" : _sdrStatus.Length > 0 ? PanSourceName + ": " + _sdrStatus : "In attesa dei dati dell'SDR…";

    /// <summary>True se la libreria D3XX di FTDI si trova (percorso delle impostazioni o percorsi standard).</summary>
    public static bool D3xxInstalled(string? path) => D3xxNative.Installed(path);

    /// <summary>Centro dell'I/Q dell'IC-7610 in Hz sulla frequenza della radio (IF del transverter se c'è).</summary>
    double IcomCenterHz => RigXvtr.ToIf(_w.FreqKHz * 1000) + _s.Ic7610CenterOffsetHz;

    bool OpenIcomPanadapter()
    {
        bool fake = Environment.GetEnvironmentVariable("YA_FAKE_IC7610") == "1";   // solo per le prove senza radio
        try
        {
            _pan ??= NewPanSpectrum(16384);   // 1,92 MS/s: bin di 117 Hz, utili con lo zoom
            if (_icom != null) return true;
            Func<ID3xx> lib = fake ? FakeIcom : Ic7610Iq.NativeLibraryLoader(_s.Ic7610D3xxPath);
            var dev = new Ic7610Iq(lib, _s.Ic7610InvertIq);
            dev.SetCenterHz(IcomCenterHz);
            dev.Samples += (i, q, n) => { _pan?.Push(i, q, n, Ic7610Iq.Rate); _skimmers.Push(i, q, n, Ic7610Iq.Rate, dev.CenterHz); };
            dev.StatusChanged += st => { _icomStatus = st; Ui(() => { if (_icom == dev) _w.Toast("IC-7610: " + st); }); };
            dev.Start();   // libreria assente: eccezione qui; radio assente: si riprova da soli
            _icom = dev;
            UpdateSkimmer();
            return true;
        }
        catch (Ic7610Exception ex)
        {
            _w.Toast("Panadapter IC-7610: " + ex.Message);
            _pan = null; return false;
        }
        catch (Exception ex)
        {
            Diagnostics.Write("IC-7610 I/Q", ex);
            _w.Toast("Panadapter IC-7610: " + ErrorText.Of(ex));
            _pan = null; return false;
        }
    }

    IqSpectrum NewPanSpectrum(int size)
    {
        var p = new IqSpectrum(size, Math.Clamp(_s.PanWfRowsPerSec, 2, 40));
        p.Row += r => { var d = PanDevice; if (d != null) PanadapterRow?.Invoke(r, d.CenterHz, d.SampleRate); };
        return p;
    }

    /// <summary>IC-7610 simulato (YA_FAKE_IC7610=1): qualche portante intorno alla frequenza della radio.</summary>
    ID3xx FakeIcom()
    {
        var sim = new Ic7610Simulator { RealTime = true, NoiseAmp = 0.002 };
        foreach (var k in new[] { -150.0, -30.0, -12.5, 4.2, 18.0, 41.0, 100.0, 420.0 }) sim.Tones.Add((k * 1000 - _s.Ic7610CenterOffsetHz, 0.01));
        return sim;
    }

    void CloseIcomIq()
    {
        var d = _icom; _icom = null; _icomStatus = "";
        if (d != null) Safe(d.Stop);   // manda sempre 1A 0B 00 (I/Q spento) prima di chiudere
    }

    /// <summary>
    /// La radio si è spostata (o è cambiato il transverter): il centro dell'I/Q dell'IC-7610 è la sua frequenza, quindi
    /// lo spettro e lo skimmer si ricentrano. Inversione cambiata nelle impostazioni: vale subito.
    /// </summary>
    public void PanFollowRig()
    {
        var d = _icom;
        if (d == null) return;
        d.Invert = _s.Ic7610InvertIq;
        var c = IcomCenterHz;
        if (Math.Abs(c - d.CenterHz) < 1) return;
        d.SetCenterHz(c);   // gli skimmer si azzerano da soli al cambio del centro
    }

    /// <summary>Sorgente cambiata nelle impostazioni mentre il panadapter è aperto: si chiude la vecchia e si apre la nuova.</summary>
    public void PanadapterSourceChanged()
    {
        if (_pan == null) return;
        if (_panOpenSource == _s.PanSource)
        {
            PanFollowRig();
            if (!PanFromIcom && !PanFromRig) { try { OpenSdrDevice(); } catch (Exception ex) { _w.Toast("Panadapter: " + ErrorText.Of(ex)); } }   // stesso tipo, altro indirizzo o altra DLL
            if (!PanFromRig) return;
        }
        ClosePanadapter();
        if (!OpenPanadapter()) _w.ClosePanadapterWindow();   // la nuova sorgente non parte: il motivo è già nel messaggio
    }
}
