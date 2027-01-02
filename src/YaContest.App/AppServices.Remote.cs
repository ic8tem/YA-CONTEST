// YA-CONTEST — GPL-3.0-or-later
// Radio remota attraverso un server IP-TRX-CTRL (di IC8TEM) accanto alla radio: YA-CONTEST fa da client.
// - CAT, PTT e CW passano dal protocollo di IP-TRX-CTRL (IpTrxClient); la frequenza della radio remota alimenta il normale
//   stato della radio, quindi band map, log, RadioInfo UDP verso i band decoder ecc. seguono la radio remota;
// - audio in cuffia: dal server alle cuffie DEL PC (non all'audio della radio), passando per RNNoise se è accesa;
// - microfono del PC verso la radio durante il PTT in SSB/AM/FM; messaggi vocali, AFSK e TUNE via audio di rete;
// - flusso a banda larga facoltativo (panadapter dal server): Automatico secondo la linea, Sempre, Mai.
// Anche lo scopio delle Icom collegate direttamente in rete (27 00 sul flusso CI-V, come IP-TRX-CTRL 0.5.x) è qui.
using YaContest.Core.Model;
using YaContest.Radio.Ports;
using YaContest.Radio.Audio;
using YaContest.Radio.IpTrx;
using YaContest.Radio.Rig;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    IpTrxClient? _itc;
    IpTrxRig? _itcRig;
    IpTrxAudio? _itcAudio;
    Denoiser? _itcPhones;
    Action<float[], int, int>? _itcPhonesFeed;
    RttyEngine? _itcMic;
    Thread? _itcMicThread;
    volatile bool _itcMicStop;
    YaContest.Radio.Icom.IcomLanTransport? _icomLan;   // Icom in rete diretta: per lo scopio
    const int RemoteMicRate = 16000;

    /// <summary>La radio è collegata attraverso un server IP-TRX-CTRL.</summary>
    public bool RemoteActive => _itc != null;
    public IpTrxClient? RemoteClient => _itc;

    public static WidebandMode ParseWideband(string? s) => s switch { "always" => WidebandMode.Always, "never" => WidebandMode.Never, _ => WidebandMode.Auto };

    /// <summary>Registro del collegamento remoto (diagnosi/remoto.log): stati e misure, mai chiavi né codici.</summary>
    static void RemoteLog(string line)
    {
        Diagnostics.Trace(LogTopic.Radio, "IP-TRX-CTRL", line, true);
        try
        {
            lock (RemoteLogLock)
            {
                Directory.CreateDirectory(Diagnostics.Folder);
                var f = Path.Combine(Diagnostics.Folder, "remoto.log");
                if (File.Exists(f) && new FileInfo(f).Length > 2_000_000) File.Move(f, f + ".1", true);
                File.AppendAllText(f, $"{DateTime.UtcNow:u} {line}\n");
            }
        }
        catch { }
    }
    static readonly object RemoteLogLock = new();

    /// <summary>Crea la radio remota (StartRadio, collegamento «IP-TRX-CTRL»). null se mancano le impostazioni.</summary>
    IRig? StartRemoteRig()
    {
        if (_s.RemoteHost.Trim().Length == 0 || _s.RemoteControlPort <= 0 || _s.RemoteAudioPort <= 0)
        {
            _w.Toast("IP-TRX-CTRL: mancano indirizzo e porte del server (Impostazioni › Radio › IP-TRX-CTRL)");
            return null;
        }
        byte[] key;
        try { key = string.IsNullOrEmpty(_s.RemoteKey) ? Array.Empty<byte>() : Convert.FromBase64String(_s.RemoteKey); }
        catch (FormatException) { key = Array.Empty<byte>(); }
        if (key.Length != IpTrxCrypto.KeySize)
        {
            _w.Toast("IP-TRX-CTRL: non abbinato. Impostazioni › Radio › IP-TRX-CTRL: scrivi il numero mostrato dal server e premi «Abbina»");
            return null;
        }
        var call = _s.ManyStations ? _s.Stations.First : _s.GeneralCall.Length > 0 ? _s.GeneralCall : _s.Station.Call;
        var c = new IpTrxClient(new IpTrxClientSettings
        {
            Host = _s.RemoteHost.Trim(), ControlPort = _s.RemoteControlPort, AudioPort = _s.RemoteAudioPort, MasterKey = key,
            Callsign = call, AppVersion = Version, Wideband = ParseWideband(_s.RemoteWideband),
        });
        c.Log = RemoteLog;
        c.Notice += m => Ui(() => _w.Toast(m));
        c.StateChanged += (_, _) => Ui(UpdateRemoteStatus);
        c.LinkEvaluated += (_, _) => Ui(UpdateRemoteStatus);
        c.SpectrumReceived += OnRemoteSpectrum;
        var rig = new IpTrxRig(c) { ModeOptions = ModeOptions() };
        var audio = new IpTrxAudio(c);
        audio.Start();
        _itc = c; _itcRig = rig; _itcAudio = audio;
        AttachLanAudio(audio);
        StartRemotePhones();
        StartRemoteMic();
        c.SpectrumWanted = _pan != null && PanFromRig;
        UpdateRemoteStatus();
        return rig;
    }

    /// <summary>Chiude cuffie e microfono del collegamento remoto (la radio e l'audio di rete li chiude StopAll).</summary>
    void StopRemote()
    {
        _itcMicStop = true;
        try { _itcMicThread?.Join(500); } catch { }
        _itcMicThread = null;
        var mic = _itcMic; _itcMic = null;
        if (mic != null) Safe(() => { mic.StopCapture(); mic.Dispose(); });
        if (_itcPhonesFeed != null) { LanAudioIn -= _itcPhonesFeed; _itcPhonesFeed = null; }
        var ph = _itcPhones; _itcPhones = null;
        if (ph != null) Safe(ph.Dispose);
        _itc = null; _itcRig = null; _itcAudio = null;
        _icomLan = null;
        _w.SetRemoteStatus("", null, false);
    }

    /// <summary>
    /// Audio del server nelle cuffie DEL PC (uscita scelta), con RNNoise se la riduzione del rumore è accesa e si è in fonia.
    /// Serve la libreria yadenoise (la stessa della riduzione del rumore); senza, l'audio va solo ai decodificatori.
    /// </summary>
    void StartRemotePhones()
    {
        if (!Denoiser.Available) { _w.Toast("IP-TRX-CTRL: audio in cuffia non disponibile (manca la libreria yadenoise); l'audio va solo ai decodificatori"); return; }
        try
        {
            var d = new Denoiser { MixPercent = _s.DenoiseMix, Active = _s.DenoiseOn && Denoiser.IsVoiceMode(_w.CurrentMode) };
            d.Start(null, _s.RemoteAudioOut, 0, Math.Clamp(_s.RemoteAudioBufferMs, 60, 500));
            _itcPhones = d;
            Action<float[], int, int> feed = (x, n, rate) => { if (_itcPhones == d) d.Push(x, n, rate); };
            LanAudioIn += feed;
            _itcPhonesFeed = feed;
        }
        catch (Exception ex) { Diagnostics.Write("IP-TRX-CTRL cuffie", ex); _w.Toast("IP-TRX-CTRL, cuffie del PC: " + ErrorText.Of(ex)); }
    }

    /// <summary>Riduzione del rumore con la radio remota: è il percorso delle cuffie stesso (niente secondo ascolto).</summary>
    bool RemoteDenoise()
    {
        var d = _itcPhones;
        if (d == null) return false;
        try
        {
            d.MixPercent = _s.DenoiseMix;
            d.Active = _s.DenoiseOn && Denoiser.IsVoiceMode(_w.CurrentMode);
        }
        catch { }
        if (_s.DenoiseOn)
        {
            DenoiseStatus = Denoiser.IsVoiceMode(_w.CurrentMode)
                ? $"RNNoise sull'audio del server IP-TRX-CTRL (cuffie del PC), miscela {_s.DenoiseMix} %"
                : $"RNNoise in pausa ({_w.CurrentMode}: l'audio passa com'è)";
            _w.SetDenoiseStatus(Denoiser.IsVoiceMode(_w.CurrentMode) ? "NR" : "NR –", DenoiseStatus + "\nL'audio ripulito si sente solo dalle cuffie collegate al PC.");
        }
        else _w.SetDenoiseStatus("", null);
        return true;
    }

    /// <summary>Microfono del PC: catturato di continuo, mandato al server solo con il PTT in SSB/AM/FM.</summary>
    void StartRemoteMic()
    {
        if (!_s.RemoteMicOn || _itcAudio == null) return;
        try
        {
            int index = -1;
            if (_s.RemoteMicIn.Length > 0)
            {
                foreach (var d in RttyEngine.CaptureDevices()) if (d.Name == _s.RemoteMicIn) { index = d.Index; break; }
            }
            var mic = new RttyEngine(RemoteMicRate, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None);
            mic.StartCapture(index);
            _itcMic = mic;
            _itcMicStop = false;
            var audio = _itcAudio;
            _itcMicThread = new Thread(() =>
            {
                var buf = new float[RemoteMicRate / 25];
                while (!_itcMicStop)
                {
                    int n;
                    try { n = mic.ReadRaw(buf); } catch { break; }
                    if (n <= 0) { Thread.Sleep(10); continue; }
                    if (Denoiser.IsVoiceMode(_micMode)) audio.SendMic(buf, n, RemoteMicRate);
                }
            }) { IsBackground = true, Name = "IP-TRX-CTRL microfono" };
            _itcMicThread.Start();
        }
        catch (Exception ex) { Diagnostics.Write("IP-TRX-CTRL microfono", ex); _w.Toast("IP-TRX-CTRL, microfono del PC: " + ErrorText.Of(ex)); }
    }

    volatile Mode _micMode = Mode.SSB;

    /// <summary>Cambio di modo: microfono solo in fonia; RNNoise solo in fonia.</summary>
    void RemoteModeChanged(Mode m)
    {
        _micMode = m;
        if (_itcPhones != null) RemoteDenoise();
    }

    /// <summary>Barra di stato: «Remoto: banda larga» / «Remoto: solo comandi e audio» con le misure nel suggerimento.</summary>
    void UpdateRemoteStatus()
    {
        var c = _itc;
        if (c == null) { _w.SetRemoteStatus("", null, false); return; }
        string text, tip;
        bool warn = false;
        if (c.State != IpTrxState.Connected)
        {
            text = c.State == IpTrxState.Busy ? "Remoto: occupato" : "Remoto: non collegato";
            tip = "IP-TRX-CTRL " + c.Settings.Host + ": " + c.Status;
            warn = true;
        }
        else
        {
            text = c.Policy.StatusText + (c.ListenOnly ? " (solo ascolto)" : "") + (c.AudioConnected ? "" : " · senza audio");
            warn = !c.Policy.Enabled || !c.AudioConnected;
            var mode = c.Policy.Mode switch { WidebandMode.Always => "sempre", WidebandMode.Never => "mai", _ => "automatica" };
            tip = $"IP-TRX-CTRL {c.Settings.Host} · server {c.PeerCallsign} {c.PeerVersion}\n" +
                  $"Linea: {c.LastSample}\nBanda larga: {mode}" + (c.Policy.Mode == WidebandMode.Auto && !c.Policy.Stable ? $", sospesa (torna dopo {c.Policy.NeedGoodWindows * 2} s di linea stabile)" : "") +
                  (c.SpectrumActive ? $"\nPanadapter dal server: {c.SpectrumLines} righe" : "") +
                  (_itcRig?.ServerKeying is { Length: > 0 } k ? $"\nSul server: {k}" : "") +
                  "\nL'audio della radio si ascolta dalle cuffie collegate al PC.";
        }
        _w.SetRemoteStatus(text, tip, warn);
    }

    // ------------------------------------------------------------------ panadapter dalla radio (server remoto o scopio Icom)

    /// <summary>Il panadapter prende lo spettro dalla radio (server IP-TRX-CTRL o scopio di un'Icom in rete).</summary>
    bool PanFromRig => PanSrc == Settings.PanSourceRig;
    string _rigPanStatus = "";

    bool OpenRigPanadapter()
    {
        if (_itc != null)
        {
            _itc.SpectrumWanted = true;
            _rigPanStatus = "";
            return true;
        }
        if (_icomLan != null)
        {
            _icomLan.ScopeLine -= OnIcomScope;
            _icomLan.ScopeLine += OnIcomScope;
            _icomLan.EnableScope(true);
            _rigPanStatus = _icomLan.ScopeStatus;
            return true;
        }
        // Icom via USB: le righe dello scopio viaggiano sulla stessa porta del CAT
        if (_s.RigType == "hamlib" && YaContest.Radio.Icom.IcomRadioProfiles.ByHamlib(_s.HamlibModel) is { } prof)
        {
            if (_rigPort == null) { PanToast("Panadapter dalla radio: accendi «Porta condivisa (ponte interno)» in Impostazioni › Radio"); return false; }
            if (_scopeTap == null)
            {
                if (_s.RigBaud < 115200) _w.Toast($"Scopio di {prof.Key}: servono 115200 baud, nella radio (CI-V USB Baud Rate) e nelle impostazioni; ora {_s.RigBaud}");
                _scopeTap = new YaContest.Radio.Icom.IcomScopeTap(_rigPort, prof);
                _scopeTap.Line += OnIcomScope;
            }
            return true;
        }
        if (OpenOtherScope() is { } done) return done;
        PanToast("Panadapter dalla radio: serve IP-TRX-CTRL o una radio Icom, Kenwood o Yaesu che manda lo spettro al PC (Impostazioni › Radio)");
        return false;
    }

    /// <summary>
    /// Scopio Kenwood (TS-890S, TS-990S: USB o LAN) e Yaesu (FT-710, FTDX10, FTDX101). Null = la radio non è tra queste.
    /// </summary>
    bool? OpenOtherScope()
    {
        if (_scopeTap != null) return true;
        bool Use(YaContest.Radio.Rig.IRigScope t) { _scopeTap = t; t.Line += OnIcomScope; return true; }
        bool No(string why) { PanToast("Panadapter dalla radio: " + why); return false; }
        int model = _s.HamlibModel;
        if (_s.RigType == "kenwood-lan")
            return _kenwoodLan != null && _lanPort != null ? Use(new YaContest.Radio.Kenwood.KenwoodScope(_lanPort, _kenwoodLan.Settings.Model == YaContest.Radio.Kenwood.KenwoodLanModel.Ts990, _kenwoodLan)) : No("la radio Kenwood in rete non è avviata");
        if (_s.RigType == "hamlib" && model is YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs890S or YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs990S)
        {
            if (_rigPort == null) return No("accendi «Porta condivisa (ponte interno)» in Impostazioni › Radio");
            if (_s.RigBaud != 115200) return No($"lo scopio di {RigName(model)} esce solo a 115200 baud, nella radio e nelle impostazioni; ora {_s.RigBaud}");
            return Use(new YaContest.Radio.Kenwood.KenwoodScope(_rigPort, model == YaContest.Radio.Kenwood.KenwoodLanTransport.HamlibModelTs990S));
        }
        if (_s.RigType is not ("hamlib" or "rigctld")) return null;
        // adattatore sulla presa ACC (porta sua): vale anche con rigctld, che non dice qui quale radio è
        bool acc = _s.RigType == "rigctld" || model is HamlibFtdx101D or HamlibFtdx10 or HamlibFtdx101Mp;
        if (acc && _s.YaesuScopePort.Length > 0)
        {
            var port = _s.YaesuScopePort;
            if (_ports.Any(p => SerialPortManager.Key(p.Name) == SerialPortManager.Key(port))) return No($"{port} è già usata per il CAT o per il PTT: qui serve la porta dell'adattatore dello scopio");
            var t = YaContest.Radio.Yaesu.YaesuScope.Acc(_s.RigType == "hamlib" ? RigName(model) : "FTDX10/FTDX101", () => new SerialPortTransport(port, new SerialSettings(115200)));
            Use(t); t.Start(); return true;
        }
        if (_s.RigType != "hamlib") return null;
        switch (model)
        {
            case HamlibFt710:
                var ft = YaContest.Radio.Yaesu.YaesuScope.Ft710(() => new YaContest.Radio.Yaesu.Ft4222Transport(_s.Ft4222Path));
                Use(ft); ft.Start(); return true;
            case HamlibFtdx10 or HamlibFtdx101D or HamlibFtdx101Mp:
                return No($"{RigName(model)} non manda lo spettro sul cavo USB: serve un adattatore sulla presa ACC (Impostazioni › Radio › Panadapter, «Yaesu: porta dell'adattatore»)");
            case HamlibFt991 or HamlibFtx1:
                return No($"{RigName(model)} non manda lo spettro al PC");
        }
        return null;
    }

    /// <summary>Numeri di modello Hamlib (riglist.h, marca Yaesu).</summary>
    const int HamlibFt991 = 1035, HamlibFtdx101D = 1040, HamlibFtdx10 = 1042, HamlibFtdx101Mp = 1044, HamlibFt710 = 1049, HamlibFtx1 = 1051;

    YaContest.Radio.Kenwood.KenwoodLanTransport? _kenwoodLan;   // Kenwood in rete diretta: per lo scopio
    YaContest.Radio.Rig.IRigScope? _scopeTap;

    void CloseScopeTap() { var t = _scopeTap; _scopeTap = null; if (t != null) Safe(t.Dispose); }

    void CloseRigPanadapter()
    {
        CloseScopeTap();
        if (_itc != null) _itc.SpectrumWanted = false;
        if (_icomLan != null) { _icomLan.ScopeLine -= OnIcomScope; Safe(() => _icomLan.EnableScope(false)); }
    }

    /// <summary>Testo del panadapter finché non arrivano righe (o perché non arrivano).</summary>
    string RigPanWaitText()
    {
        var c = _itc;
        if (c != null)
        {
            if (c.State != IpTrxState.Connected) return "IP-TRX-CTRL: " + c.Status;
            if (c.Policy.Mode == WidebandMode.Never) return "Remoto: solo comandi e audio (banda larga disattivata nelle impostazioni)";
            if (!c.Policy.Enabled) return "Remoto: solo comandi e audio — banda larga sospesa, collegamento instabile";
            if (c.HasTelemetry && !c.Telemetry.PanAvailable) return "Il server IP-TRX-CTRL non ha il panadapter della radio (" + (c.Telemetry.PanStatus.Length > 0 ? c.Telemetry.PanStatus : "Impostazioni › Panadapter sul server") + ")";
            return "Remoto: banda larga — in attesa dello spettro dal server…";
        }
        if (_icomLan != null) return _icomLan.ScopeStatus.Length > 0 ? _icomLan.ScopeStatus + ": in attesa delle righe…" : "Icom in rete: in attesa dello scopio…";
        if (_scopeTap != null) return _scopeTap.Status;
        return "Nessuna radio con lo spettro";
    }

    void OnRemoteSpectrum(SpectrumLine l) => EmitRigLine(l.StartHz, l.EndHz, l.OutOfRange, l.Bins);
    void OnIcomScope(YaContest.Radio.Icom.IcomScopeLine l) => EmitRigLine(l.StartHz, l.EndHz, l.OutOfRange, l.Bins);

    /// <summary>
    /// Una riga 0..255 della radio diventa una riga in dB per il panadapter (stessa scala per server e scopio: 0 = −130 dB,
    /// 255 = −30 dB). Il centro è sulla frequenza della radio (IF del transverter se c'è), come per l'IC-7610 USB.
    /// </summary>
    void EmitRigLine(long startHz, long endHz, bool outOfRange, byte[] bins)
    {
        if (_pan == null || !PanFromRig || outOfRange || bins.Length < 8 || endHz <= startHz) return;
        _panGotRow = true;
        if (_s.ScopeSkimmerOn && endHz - startHz > 3000) { if (!Transmitting && _scopeSkim is { } sk) { sk.RangeDb = _scopeTap?.RangeDb ?? 80; sk.Push(startHz, endHz, bins, Environment.TickCount64); } }
        var row = RigLineToDb(bins, _scopeTap is { RangeDb: > 100 } t ? t.RangeDb : 100);
        double center = (startHz + endHz) / 2.0, span = endHz - startHz;
        PushSsbScope(row, center, span);
        Ui(() => PanadapterRow?.Invoke(row, center, span));
    }

    public static float[] RigLineToDb(byte[] bins, double range = 100)
    {
        var row = new float[bins.Length];
        for (int i = 0; i < bins.Length; i++) row[i] = -130f + bins[i] * (float)(range / 255);
        return row;
    }
}
