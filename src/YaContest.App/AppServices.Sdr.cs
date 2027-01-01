// YA-CONTEST — GPL-3.0-or-later
// SDRplay in ricezione per il CW (come NBMODES-IC8TEM): l'SDR segue la frequenza della radio (con i transverter),
// il canale CW si ricava dall'IQ e va al decodificatore da solo oppure in diversity con l'audio della radio.
// Transverter della radio: la radio lavora sulla IF, programma, log e cluster sulla frequenza vera.
using YaContest.Panadapter;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    IIqSource? _sdr;             // SDRplay, TCI o ExtIO, secondo la sorgente del panadapter
    string _sdrKey = "", _sdrStatus = "", _panOpenSource = "";   // _panOpenSource: sorgente con cui il panadapter è aperto
    IqCwChannel? _sdrCh;
    DiversityCombiner? _div;
    readonly Queue<float> _sdrOnly = new();

    Transverter RigXvtr => new(_s.RigXvtrOn, _s.RigXvtrLoMHz * 1e6, _s.RigXvtrInverted);
    // l'SDR dietro il transverter della radio (sulla sua IF) fa la stessa sottrazione: niente 144350 sull'SDR, ma RF − oscillatore
    Transverter SdrXvtr => SdrOnIfTap ? RigXvtr : _s.SdrXvtrOn ? new(true, _s.SdrXvtrLoMHz * 1e6, _s.SdrXvtrInverted)
                         : _s.SdrXvtrSameAsRig ? RigXvtr : Transverter.None;

    /// <summary>Frequenza vera (kHz) da quella letta sulla radio (IF del transverter).</summary>
    public double RigToRf(double ifKHz) => RigXvtr.ToRf(ifKHz * 1000) / 1000;
    /// <summary>Frequenza da impostare sulla radio (IF) per lavorare su <paramref name="rfKHz"/>.</summary>
    public double RigToIf(double rfKHz) => RigXvtr.ToIf(rfKHz * 1000) / 1000;

    /// <summary>Quale SDR: quello scelto come sorgente del panadapter; con IC-7610 o scopio la ricezione CW resta all'SDRplay.</summary>
    string SdrKind => _s.PanSource is Settings.PanSourceTci or Settings.PanSourceExtIo ? _s.PanSource : Settings.PanSourceSdrplay;
    IqSourceOptions SdrOptions => new()
    {
        SdrRate = _s.SdrplayRate, GainReduction = _s.SdrplayGainReduction, Lna = _s.SdrplayLna, Agc = _s.SdrplayAgc,
        TciAddress = _s.TciAddress, TciReceiver = _s.TciIqReceiver, TciRate = _s.TciIqRate,
        ExtIoDll = _s.ExtIoDll, ExtIoGui = _s.ExtIoShowGui, ExtIoSettingsFile = ExtIoSettingsFile(_s.ExtIoDll),
    };
    /// <summary>Dove si ricordano le impostazioni della DLL ExtIO scelta (guadagni, antenna…).</summary>
    static string ExtIoSettingsFile(string dll) => dll.Length == 0 ? "" : Path.Combine(Settings.ConfigDir, "extio-" + Path.GetFileNameWithoutExtension(dll) + ".txt");

    public static bool SdrplayInstalled => Sdrplay.ApiInstalled();

    // panadapter: spettro largo dall'IQ; il dispositivo si apre anche senza il decodificatore CW
    IqSpectrum? _pan;
    /// <summary>Una riga dello spettro del panadapter: dB per bin, centro dell'SDR (Hz, frequenza IF dell'SDR), campionamento.</summary>
    public event Action<float[], double, double>? PanadapterRow;
    /// <summary>Riga fine della fetta ingrandita (stessi argomenti), solo mentre il panadapter è stretto.</summary>
    public event Action<float[], double, double>? PanadapterZoomRow;
    /// <summary>Fetta da ingrandire: centro rispetto a quello della sorgente e larghezza (0 = nessuna).</summary>
    public void SetPanZoom(double offsetHz, double spanHz) => _pan?.Zoom.Set(offsetHz, spanHz);
    /// <summary>La sorgente del panadapter è accesa (SDRplay, IC-7610, TCI, ExtIO).</summary>
    public bool SdrRunning => PanDevice != null;

    /// <summary>Frequenza vera (kHz) di un punto dello spettro del panadapter (Hz sulla IF della sorgente I/Q).</summary>
    public double SdrIfToRfKHz(double ifHz) => PanXvtr.ToRf(ifHz) / 1000;
    /// <summary>Frequenza sulla IF della sorgente I/Q del panadapter (Hz) per una frequenza vera (kHz).</summary>
    public double SdrRfToIfHz(double rfKHz) => PanXvtr.ToIf(rfKHz * 1000);

    IIqSource OpenSdrDevice()
    {
        var o = SdrOptions; var key = SdrKind switch { Settings.PanSourceTci => $"tci|{o.TciAddress}|{o.TciReceiver}|{o.TciRate}", Settings.PanSourceExtIo => $"extio|{o.ExtIoDll}", _ => "sdrplay" } + (SdrOnIfTap ? $"|if{_s.PanIfKHz}" : "");
        if (_sdr != null && _sdrKey == key) return _sdr;
        if (_sdr != null) { _sdrCh = null; Safe(_sdr.Dispose); _sdr = null; }   // sorgente cambiata
        _sdrStatus = "";
        bool fake = SdrKind == Settings.PanSourceSdrplay && FakeSdr;
        double rate = fake ? 192000 : SdrKind == Settings.PanSourceTci ? o.TciRate : o.SdrRate;
        bool tap = SdrOnIfTap;   // sulla presa IF l'SDR si sintonizza una volta sola
        double center = (tap ? _s.PanIfKHz * 1000 : SdrXvtr.ToIf(_w.FreqKHz * 1000)) + IqSources.SideOffset(rate), rf = tap ? _s.PanIfKHz : _w.FreqKHz;
        var fxv = tap ? Transverter.None : SdrXvtr;
        string name = IqSources.Name(SdrKind);
        IIqSource? dev = null;
        dev = fake
            ? new FakeIqSource(center, rate, FakeIqSource.DemoTones(rf, fxv, Environment.GetEnvironmentVariable("YA_FAKE_SDR_CW") == "1"), FakeIqSource.DemoRtty(rf, fxv))
            : IqSources.Open(SdrKind, center, o, st => Ui(() => { if (_sdr == null || _sdr != dev || st.Length == 0 || st == _sdrStatus) return; _sdrStatus = st; _w.Toast(name + ": " + st); }));
        if (tap) { var r = RigListenHz; dev = new IfTapIq(dev, TapIfHz, r, IfTapMath.Inverted(TapSide, r)); }
        dev.Samples += (i, q, n) =>
        {
            if (!PanFromSdr) return;   // il panadapter è di un'altra sorgente
            _pan?.Push(i, q, n, dev.SampleRate); _skimmers.Push(i, q, n, dev.SampleRate, dev.CenterHz);
        };
        _sdr = dev; _sdrKey = key;
        UpdateSkimmer();
        return dev;
    }

    static bool FakeSdr => Environment.GetEnvironmentVariable("YA_FAKE_SDR") == "1";   // solo per le prove senza RSP

    void StartSdr(CwAudioDecoder? d)
    {
        if (d == null || !_s.SdrplayOn && _if12 == null) return;   // con la IF 12 kHz il CW si ricava da lì
        bool diversity = _s.SdrplayDiversity && _if12 == null;
        if (_sdrLentToVhf && _if12 == null) { _w.Toast("SDRplay: in uso dal panadapter del modulo VHF (chiudilo lì per la ricezione CW dall'SDR)"); return; }
        if (_lanAudio != null && diversity) { _w.Toast("SDRplay: la diversity lavora con l'audio della scheda audio, non con la radio in rete"); return; }
        try
        {
            var dev = _if12 ?? OpenSdrDevice();
            var ifHz = dev is IfTapIq ? RigListenHz : SdrXvtr.ToIf(_w.FreqKHz * 1000);
            int rate = d.CaptureRate > 0 ? d.CaptureRate : 12000;
            double chRate = dev.SampleRate; int bw = Math.Clamp(CwFilterNow, 200, 2400), pitch = _s.CwPitchHz;
            var ch = new IqCwChannel(chRate, ifHz - dev.CenterHz, pitch, rate, bw);
            var div = diversity ? new DiversityCombiner(rate, _s.CwPitchHz) : null;
            dev.Samples += (i, q, n) =>
            {
                if (_sdrCh != ch) return;   // canale CW chiuso (il dispositivo può restare aperto per il panadapter)
                if (Math.Abs(dev.SampleRate - chRate) > 1)
                {   // TCI ed ExtIO: il campionamento vero si sa solo quando arrivano i dati
                    chRate = dev.SampleRate; _sdrCh = ch = new IqCwChannel(chRate, ch.Offset, pitch, rate, bw);
                }
                var y = ch.Process(i, q, n);
                if (div != null) div.PushB(y, y.Length);
                else lock (_sdrOnly) { foreach (var v in y) _sdrOnly.Enqueue(v); while (_sdrOnly.Count > rate * 2) _sdrOnly.Dequeue(); }
            };
            d.Combine = div != null
                ? (x, n, r) => { div.PushA(x, n); return div.Pull(); }
                : (x, n, r) => { lock (_sdrOnly) { var a = _sdrOnly.ToArray(); _sdrOnly.Clear(); return a; } };   // solo SDR
            _sdrCh = ch; _div = div;
            _w.Toast($"{(_if12 != null ? "IF 12 kHz" : IqSources.Name(SdrKind))}{(dev is Sdrplay sp ? " " + sp.Serial : "")}: {(div != null ? "diversity con la radio" : "ricezione CW dall'SDR")} · {dev.SampleRate / 1000:0} kS/s");
        }
        catch (Exception ex)
        {
            Diagnostics.Write("SDR", ex);
            _w.Toast(IqSources.Name(SdrKind) + ": " + ErrorText.Of(ex));
            StopSdr();
        }
    }

    void StopSdr()
    {
        if (_cwRx != null) _cwRx.Combine = null;
        _sdrCh = null; _div = null;
        lock (_sdrOnly) _sdrOnly.Clear();
        if (_pan != null && PanFromSdr) return;   // il panadapter è aperto: il dispositivo resta acceso
        if (_sdr != null) Diagnostics.Trace(LogTopic.Pan, "SDR", "chiuso");
        Safe(() => _sdr?.Dispose());
        _sdr = null;
        if (PanDevice == null) StopSkimmer();
    }

    /// <summary>Accende la sorgente in uso (<see cref="PanSrc"/>); false col motivo se non parte.</summary>
    bool OpenPanSource()
    {
        Diagnostics.Trace(LogTopic.Pan, "Panadapter", "apertura della sorgente " + PanSrc);
        var t = System.Diagnostics.Stopwatch.StartNew();
        bool ok = OpenPanSourceCore();
        Diagnostics.Trace(LogTopic.Pan, "Panadapter", $"{(ok ? "aperto" : "NON aperto")} in {t.ElapsedMilliseconds} ms");
        return ok;
    }

    bool OpenPanSourceCore()
    {
        if (PanFromAudio) return OpenAudioPanadapter();
        if (PanFromIf12) return OpenIf12Panadapter();
        if (PanFromIcom) return OpenIcomPanadapter();
        if (PanFromRig)
        {
            // spettro della radio: dal server IP-TRX-CTRL (flusso a banda larga) o dallo scopio di un'Icom in rete
            _pan ??= NewPanSpectrum(1024);   // segna il panadapter aperto; le righe arrivano già pronte (EmitRigLine)
            if (OpenRigPanadapter()) { UpdateSkimmer(); return true; }
            _pan = null; return false;
        }
        bool free = FakeSdr || SdrKind != Settings.PanSourceSdrplay;   // TCI ed ExtIO non hanno bisogno dell'API SDRplay
        if (!free && !SdrplayInstalled) { PanToast("Panadapter: API SDRplay non installata (si scarica dal sito di SDRplay)"); return false; }
        if (!free && !_s.SdrplayOn) { PanToast("Panadapter: accendi l'SDRplay in Impostazioni › Radio, keyer e audio"); return false; }
        try
        {
            _pan ??= NewPanSpectrum(4096);
            OpenSdrDevice();
            UpdateSkimmer();
            return true;
        }
        catch (Exception ex)
        {
            Diagnostics.Write("SDR", ex);
            PanToast("Panadapter: " + ErrorText.Of(ex));
            _pan = null; return false;
        }
    }

    public void ClosePanadapter()
    {
        _pan = null;
        CloseSources();
        _panFallback = null; _panStopped = false; _panRetryUntil = default;
    }

    void CloseSources()
    {
        CloseAudioIq();
        CloseRigPanadapter();
        CloseIcomIq();
        if (_sdrCh == null || _cwRx == null) { Safe(() => _sdr?.Dispose()); _sdr = null; }   // acceso solo per il panadapter
        if (PanDevice == null) StopSkimmer();
    }

    /// <summary>L'SDR segue la radio: si sposta il canale dentro la banda ricevuta e si ricentra solo quando serve.</summary>
    void SdrFollow()
    {
        FollowTap();
        var dev = _sdr; var ch = _sdrCh;
        if (dev == null || dev is IfTapIq) return;   // sulla presa IF l'SDR non si sposta mai
        try
        {
            var ifHz = SdrXvtr.ToIf(_w.FreqKHz * 1000);
            var off = ifHz - dev.CenterHz;
            // LO lock (come SDRuno): il centro resta fermo finché la frequenza è dentro la banda ricevuta;
            // senza LO lock si ricentra anche per non stare sulla componente continua
            // (col TCI il ricevitore di solito è la radio: il centro lo sposta ExpertSDR, qui solo se la frequenza esce)
            if (IqSources.Recenter(off, dev.SampleRate, _s.SdrplayLoLock || dev is TciIq))
            {
                dev.SetCenterHz(ifHz + IqSources.SideOffset(dev.SampleRate));   // gli skimmer si azzerano da soli
                off = ifHz - dev.CenterHz;
            }
            if (ch != null) ch.Offset = off;
        }
        catch (Exception ex) { Diagnostics.Write("SDRplay", ex); }
    }

    /// <summary>Stato per la riga del CW: chi riceve meglio e il ritardo fra i due ricevitori.</summary>
    string SdrStatus()
    {
        if (_sdr == null && _if12 == null) return "";
        if (_sdrCh == null) return "";
        if (_div == null) return " · " + (_if12 != null ? "IF 12 kHz" : IqSources.Name(SdrKind));
        return $" · diversity: {(_div.UsingB ? "SDR" : "radio")} (radio {_div.SnrA:0} dB, SDR {_div.SnrB:0} dB, ritardo {_div.LagMs:0} ms)";
    }
}
