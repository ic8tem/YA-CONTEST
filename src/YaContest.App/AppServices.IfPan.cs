// YA-CONTEST — GPL-3.0-or-later
// Panadapter apribile a scelta con qualunque radio, e sorgenti «intermedie»:
//  · SDR (SDRplay, ExtIO) sulla presa IF della radio (Elecraft K3: 8215 kHz): l'SDR resta fermo, si muove la radio;
//  · audio della radio (circa 3 kHz), che c'è sempre: serve anche da ripiego quando la sorgente scelta non parte;
//  · uscita IF 12 kHz delle Icom sul cavo USB: la radio riceve in AM (10 kHz di banda) e torna in CW per ogni messaggio.
using YaContest.Core.Model;
using YaContest.Panadapter;
using YaContest.Radio;
using YaContest.Radio.Audio;
using YaContest.Radio.Icom;
using YaContest.Rtty;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    const string PanSourceNone = "none";
    string? _panFallback;            // sorgente usata al posto di quella scelta che non parte
    string _panWhy = "";             // perché quella scelta non parte
    DateTime _panOpenedAt, _panRetryUntil; bool _panGotRow, _panGaveUp;

    /// <summary>Sorgente in uso davvero: quella scelta, o il ripiego.</summary>
    string PanSrc => _panFallback ?? _s.PanSource;
    bool PanFromAudio => PanSrc == Settings.PanSourceAudio;
    bool PanFromIf12 => PanSrc == Settings.PanSourceIf12;
    bool PanFromSdr => PanSrc is Settings.PanSourceSdrplay or Settings.PanSourceTci or Settings.PanSourceExtIo;

    /// <summary>Messaggio di una sorgente che non parte: durante la ricerca del ripiego resta in silenzio.</summary>
    void PanToast(string t) { if (_panFallback != null) return; _panWhy = t; _w.Toast(t); }

    /// <summary>Apre il panadapter: se la sorgente scelta non parte si passa allo scopio della radio, poi al suo audio. Si chiama solo quando l'operatore sceglie di aprirlo.</summary>
    public bool OpenPanadapter()
    {
        if (_sdrLentToVhf) { _w.Toast("Panadapter: l'SDR è in uso dal modulo VHF"); return false; }
        _panFallback = null; _panWhy = ""; _panGaveUp = false;
        _panOpenSource = _s.PanSource;
        PanStarted();
        _panStopped = false; _chosenOk = null; _panRetryUntil = default;
        if (PanFromIf12 && If12Radio != null && _rigPort != null && _rig is { Status: not DeviceStatus.Connected })
        {   // radio non ancora collegata (avvio, impostazioni appena cambiate): si aspetta un po' prima del ripiego
            _panRetryUntil = DateTime.UtcNow.AddSeconds(30); _panFallback = PanSourceNone; _panWhy = "Aspetto che la radio si colleghi…";
            _pan = NewPanSpectrum(1024); return true;
        }
        if (OpenPanSource()) return true;
        FallBack();
        return true;
    }

    void PanStarted() { _panOpenedAt = DateTime.UtcNow; _panGotRow = false; }

    void FallBack()
    {
        foreach (var alt in new[] { Settings.PanSourceRig, Settings.PanSourceAudio })
        {
            if (alt == _s.PanSource || alt == Settings.PanSourceRig && !RigScopeLikely) continue;
            _panFallback = alt; PanStarted();
            if (!OpenPanSource()) continue;
            _w.Toast($"Panadapter: uso {PanSourceName}" + (_panWhy.Length > 0 ? " — " + _panWhy : ""));
            return;
        }
        _panFallback = PanSourceNone; CloseSources();
        _pan ??= NewPanSpectrum(1024);   // finestra aperta e vuota, col motivo scritto dentro
    }

    /// <summary>Come ripiego lo scopio vale solo se può davvero dare righe adesso.</summary>
    bool RigScopeLikely => _itc != null ? _itc.State == YaContest.Radio.IpTrx.IpTrxState.Connected && (!_itc.HasTelemetry || _itc.Telemetry.PanAvailable)
        : _icomLan != null || _kenwoodLan != null || _rig is { Status: DeviceStatus.Connected } && _s.RigType == "hamlib" && _rigPort != null && _s.RigBaud >= 115200;

    /// <summary>Ogni 2 s: una sorgente aperta che dopo 15 s non ha dato nemmeno una riga lascia il posto al ripiego.</summary>
    void PanWatch()
    {
        if (_pan == null || _panStopped) return;
        if (_panRetryUntil != default)
        {
            if (_rig is { Status: DeviceStatus.Connected }) { ClosePanadapter(); OpenPanadapter(); }
            else if (DateTime.UtcNow > _panRetryUntil) { _panRetryUntil = default; _panWhy = "la radio non è collegata"; _pan = null; FallBack(); }
            return;
        }
        if (_panFallback != null) { WatchChosen(); return; }
        if (_panGotRow || _panGaveUp || PanFromAudio) return;
        bool failed = PanFromSdr && _sdr is { } d && ((d as IfTapIq)?.Inner ?? d) is BackgroundIqSource { Opened: false };
        if (!failed && (DateTime.UtcNow - _panOpenedAt).TotalSeconds < 15) return;
        _panWhy = PanadapterWaitText; _panGaveUp = true;
        CloseSources(); _pan = null;
        FallBack();
    }

    bool? _chosenOk; bool _probing, _panStopped; DateTime _probeAt;

    /// <summary>La sorgente scelta è tornata mentre si usava il ripiego: il panadapter è fermo e aspetta l'operatore.</summary>
    public bool PanStopped => _panStopped;
    /// <summary>Nome della sorgente scelta nelle impostazioni.</summary>
    public string PanChosenName => _s.PanSource switch { Settings.PanSourceRig => "scopio della radio", Settings.PanSourceAudio => "audio della radio", Settings.PanSourceIf12 => "IF 12 kHz", Settings.PanSourceIc7610 => "IC-7610", _ => IqSources.Name(SdrKind) };

    public void ReopenPanadapter() { ClosePanadapter(); OpenPanadapter(); }

    /// <summary>Col ripiego acceso, ogni 10 s si guarda se la sorgente scelta è tornata: quando passa da assente a presente si avvisa e ci si ferma.</summary>
    void WatchChosen()
    {
        if (_probing || (DateTime.UtcNow - _probeAt).TotalSeconds < 10) return;
        _probing = true; _probeAt = DateTime.UtcNow;
        string src = _s.PanSource, tci = _s.TciAddress, dll = _s.ExtIoDll, d3 = _s.Ic7610D3xxPath;
        bool ui = src switch
        {
            Settings.PanSourceRig => RigScopeLikely,
            Settings.PanSourceIf12 => If12Radio != null && _rigPort != null && _rig is { Status: DeviceStatus.Connected } && _w.CurrentMode == Mode.CW && !Transmitting,
            Settings.PanSourceSdrplay => FakeSdr || _s.SdrplayOn && SdrplayInstalled,
            _ => true,
        };
        bool open = _sdr != null;
        _ = Task.Run(() => { try { return ui && (open && src is not Settings.PanSourceIc7610 || SourceThere(src, tci, dll, d3)); } catch { return false; } }).ContinueWith(t => Ui(() =>
        {
            _probing = false;
            if (_pan == null || _panFallback == null || _panStopped || src != _s.PanSource) return;
            bool was = _chosenOk ?? t.Result; _chosenOk = t.Result;
            if (was || !t.Result) return;
            _panStopped = true; _panFallback = PanSourceNone;
            CloseSources(); _pan = NewPanSpectrum(1024); UpdateSkimmer();
            _panWhy = $"{PanChosenName}: di nuovo disponibile. Panadapter fermo, premi «Riapri».";
            _w.Toast(_panWhy);
        }));
    }

    /// <summary>La sorgente c'è? Si prova senza tenerla occupata (thread in sottofondo).</summary>
    static bool SourceThere(string src, string tci, string dll, string d3xx)
    {
        switch (src)
        {
            case Settings.PanSourceSdrplay:
                if (FakeSdr) return true;
                using (var s = new Sdrplay()) { s.Open(14e6); return true; }   // senza RSP dà un errore
            case Settings.PanSourceTci:
            {
                var a = tci.Replace("ws://", "").TrimEnd('/').Split(':');
                using var c = new System.Net.Sockets.TcpClient();
                return c.ConnectAsync(a[0], a.Length > 1 && int.TryParse(a[1], out var p) ? p : 40001).Wait(1500) && c.Connected;
            }
            case Settings.PanSourceExtIo: return File.Exists(dll);   // la DLL non si apre per prova: mostrerebbe la sua finestra
            case Settings.PanSourceIc7610:
                return D3xxNative.TryLoad(d3xx, out _) is { } lib && lib.ListDevices(out var l) == FtStatus.Ok && l.Any(x => x.Id == Ic7610Iq.DeviceId);
            default: return true;
        }
    }

    // ------------------------------------------------------------------ SDR sulla presa IF della radio

    /// <summary>L'SDR sta sulla presa IF della radio (non vale per il TCI, che è già una radio).</summary>
    bool SdrOnIfTap => _s.PanIfTap && SdrKind != Settings.PanSourceTci;

    /// <summary>Frequenza (Hz) a cui la radio ascolta davvero, sulla sua scala (IF del transverter), RIT compreso.</summary>
    double RigListenHz => RigXvtr.ToIf(_w.FreqKHz * 1000) + (_rig?.RitHz ?? 0);

    /// <summary>IF (Hz) con la correzione del modo in uso.</summary>
    double TapIfHz => _s.PanIfKHz * 1000 + (_w.CurrentMode switch { Mode.CW => _s.PanIfCorrCwHz, Mode.SSB or Mode.AM or Mode.FM => _s.PanIfCorrSsbHz, _ => _s.PanIfCorrRttyHz });
    IfTapSide TapSide => (IfTapSide)Math.Clamp(_s.PanIfSide, 0, 3);

    void FollowTap()
    {
        if (_sdr is IfTapIq t) { var r = RigListenHz; t.Follow(r, TapIfHz, IfTapMath.Inverted(TapSide, r)); }
        FollowAudio();
        if (_sdrCh is { } ch && ((IIqSource?)_if12 ?? _sdr as IfTapIq) is { } dev) ch.Offset = RigListenHz - dev.CenterHz;
        if (_if12 is { } x && _ifPhoneCh is { } p) p.Offset = RigListenHz - x.CenterHz;
    }

    /// <summary>«Tara qui» ha senso: lo spettro viene da una IF della radio.</summary>
    public bool CanCalibrateIf => _if12 != null || PanFromSdr && _sdr is IfTapIq;

    /// <summary>
    /// «Tara qui»: la radio è sintonizzata bene su una stazione; si cerca il segnale più forte lì vicino per 2 secondi e lo
    /// scarto diventa la correzione della IF per il modo in uso.
    /// </summary>
    public async Task CalibrateIfAsync()
    {
        if (!CanCalibrateIf || Transmitting) return;
        float[]? sum = null; int n = 0; double c0 = 0, r0 = 0; var lk = new object();
        void Row(float[] r, double c, double rate)
        {
            lock (lk)
            {
                if (sum == null || sum.Length != r.Length || Math.Abs(c - c0) > 1) { sum = new float[r.Length]; n = 0; c0 = c; r0 = rate; }   // radio spostata: si riparte
                for (int k = 0; k < r.Length; k++) sum[k] += (float)Math.Pow(10, r[k] / 10);
                n++;
            }
        }
        PanadapterRow += Row;
        try { await Task.Delay(2000); } finally { PanadapterRow -= Row; }
        double? seen; double want = RigListenHz;
        lock (lk) seen = sum == null || n < 3 ? null : IfTapCalibration.Peak(sum.Select(x => (float)(10 * Math.Log10(x / n + 1e-20))).ToArray(), c0, r0, want, _if12 != null ? 1500 : 3000);
        if (seen is not { } f || !CanCalibrateIf) { _w.Toast("Taratura della IF: nessun segnale forte vicino alla frequenza della radio"); return; }
        double corr;
        if (_if12 != null) corr = _s.PanIf12CorrHz = Math.Round(IfTapCalibration.Correction(_s.PanIf12CorrHz, f, want, _s.PanIf12Invert)) + 0.0;
        else
        {
            bool inv = IfTapMath.Inverted(TapSide, want); double New(double old) => Math.Round(IfTapCalibration.Correction(old, f, want, inv)) + 0.0;
            corr = _w.CurrentMode switch
            {
                Mode.CW => _s.PanIfCorrCwHz = New(_s.PanIfCorrCwHz),
                Mode.SSB or Mode.AM or Mode.FM => _s.PanIfCorrSsbHz = New(_s.PanIfCorrSsbHz),
                _ => _s.PanIfCorrRttyHz = New(_s.PanIfCorrRttyHz),
            };
        }
        _s.Save(); PanFollowRig();
        _w.Toast($"IF tarata in {_w.CurrentMode}: correzione {corr:+0;-0;0} Hz (era spostata di {f - want:+0;-0;0} Hz)");
    }

    // ------------------------------------------------------------------ audio della radio

    IfTapIq? _audTap, _if12;         // _if12 = lo stesso oggetto quando la sorgente è la IF 12 kHz

    void FollowAudio()
    {
        if (_audTap is not { } a) return;
        if (_if12 != null) { a.Follow(RigListenHz, 12000 + _s.PanIf12CorrHz, _s.PanIf12Invert); return; }
        var (note, inv) = AudioAxis.For(_rig?.RawMode ?? "", _w.CurrentMode.ToString(), RigXvtr.ToIf(_w.FreqKHz * 1000), _s.CwPitchHz, _s.RttyMark);
        a.Follow(RigListenHz, note, inv);
    }

    bool OpenAudioPanadapter()
    {
        try
        {
            if (_audTap != null) return true;
            var src = OpenAudioIq(1600, 4000, 12000);
            _audTap = new IfTapIq(src, 0, RigListenHz, false);
            FollowAudio();
            HookAudio(_audTap, 512);   // 4 kHz: punti di 8 Hz
            return true;
        }
        catch (Exception ex) { CloseAudioIq(); PanToast("Panadapter dall'audio della radio: " + ErrorText.Of(ex)); return false; }
    }

    void HookAudio(IfTapIq dev, int size)
    {
        _pan = NewPanSpectrum(size);
        dev.Samples += (i, q, n) => { if (_audTap != dev) return; _pan?.Push(i, q, n, dev.SampleRate); _skimmers.Push(i, q, n, dev.SampleRate, dev.CenterHz); };
        UpdateSkimmer();
    }

    /// <summary>Audio della radio come I/Q intorno a <paramref name="centerHz"/>: dalla rete se la radio è in rete, se no dalla scheda audio dei decodificatori.</summary>
    RealToIq OpenAudioIq(double centerHz, double outRate, int captureRate)
    {
        if (Environment.GetEnvironmentVariable("YA_PAN_WAV") is { Length: > 0 } wav && File.Exists(wav))
        {   // prova senza radio: un file WAV in tempo reale e a ripetizione
            var (pcm, wr) = Wav.Read(wav); int pos = 0;
            return Pump(centerHz, outRate, wr, b => { for (int k = 0; k < b.Length; k++) { b[k] = pcm[pos]; pos = (pos + 1) % pcm.Length; } return b.Length; }, () => { }, paced: true);
        }
        if (_lanAudio != null)
        {
            RealToIq? r = null;
            Action<float[], int, int> feed = (x, n, rate) => r!.Push(x, n, rate);
            r = new RealToIq(centerHz, outRate, () => LanAudioIn -= feed);
            LanAudioIn += feed;
            return r;
        }
        var eng = new RttyEngine(captureRate, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None);
        try { eng.StartCapture(_s.AudioInDevice, 0); } catch { eng.Dispose(); throw; }
        return Pump(centerHz, outRate, captureRate, b => eng.ReadRaw(b), eng.Dispose, paced: false);
    }

    static RealToIq Pump(double centerHz, double outRate, int rate, Func<float[], int> read, Action close, bool paced)
    {
        var stop = new CancellationTokenSource(); Thread? th = null;
        var r = new RealToIq(centerHz, outRate, () => { stop.Cancel(); if (th != Thread.CurrentThread) th?.Join(1000); });
        th = new Thread(() =>
        {
            var b = new float[rate / 25]; var sw = System.Diagnostics.Stopwatch.StartNew(); long done = 0;
            try
            {
                while (!stop.IsCancellationRequested)
                {
                    if (paced && done >= sw.Elapsed.TotalSeconds * rate) { Thread.Sleep(10); continue; }
                    int n = read(b);
                    if (n > 0) { done += n; r.Push(b, n, rate); } else Thread.Sleep(15);
                }
            }
            catch (Exception ex) { Diagnostics.Write("Audio per il panadapter", ex); }
            finally { Safe(close); }
        }) { IsBackground = true, Name = "audio panadapter" };
        th.Start();
        return r;
    }

    void CloseAudioIq()
    {
        var a = _audTap; _audTap = null;
        if (_if12 != null) CloseIf12();
        if (a != null) Safe(a.Dispose);
    }

    // ------------------------------------------------------------------ Icom: uscita IF 12 kHz

    IqCwChannel? _ifPhoneCh; Denoiser? _ifPhones;
    int _ifTxGen;                    // messaggi trasmessi: si torna in AM solo dopo l'ultimo

    /// <summary>La radio è in AM solo per dare 10 kHz di IF: per il programma il modo resta CW.</summary>
    public bool If12Active => _if12 != null;

    IcomRadioProfile? If12Radio => _s.RigType == "hamlib" && IcomRadioProfiles.ByHamlib(_s.HamlibModel) is { } p && IcomIfOutput.Has(p) ? p : null;

    bool OpenIf12Panadapter()
    {
        bool No(string why) { PanToast("Panadapter dalla IF 12 kHz: " + why); return false; }
        if (_if12 != null) return true;
        if (If12Radio is not { } prof) return No("serve una Icom IC-7300, IC-7300MK2, IC-705 o IC-9700 sul cavo USB");
        if (_rigPort == null) return No("accendi «Porta condivisa (ponte interno)» in Impostazioni › Radio");
        if (_rig is not { Status: DeviceStatus.Connected }) return No("la radio non è collegata");
        if (_w.CurrentMode != Mode.CW) return No("funziona solo in CW");
        if (Transmitting) return No("non durante la trasmissione");
        try
        {
            var src = OpenAudioIq(12000, 16000, 48000);
            _audTap = _if12 = new IfTapIq(src, 12000, RigListenHz, false);
            FollowAudio();
            StopDenoise();   // dal cavo USB adesso esce la IF, non l'audio: in cuffia va il CW ricavato qui
            StartIfPhones();
            HookAudio(_audTap, 1024);
            _s.Icom12kToRestore = true; _s.Save();
            var rig = _rig; var port = _rigPort;
            _ = Run(async () =>
            {
                await If12ToAm(rig).ConfigureAwait(false);
                if (IcomIfOutput.Select(prof, true) is { } c) await Civ(port, c).ConfigureAwait(false);
            });
            if (IcomIfOutput.MenuItem(prof) == null) _w.Toast($"{prof.Key}: metti a mano MENU › SET › Connectors › USB AF/IF Output › Output Select = IF (e poi di nuovo AF)");
            if (_cwRx != null) { StopCwRx(); UpdateRx(_w.CurrentMode); }   // il decodificatore riparte dalla IF
            return true;
        }
        catch (Exception ex) { CloseAudioIq(); return No(ErrorText.Of(ex)); }
    }

    static async Task Civ(YaContest.Radio.Ports.SharedPort port, byte[] frame)
    {
        await Task.Delay(80).ConfigureAwait(false);   // fuori dalle domande e risposte di Hamlib
        await port.WriteAsync(frame).ConfigureAwait(false);
        await Task.Delay(120).ConfigureAwait(false);
    }

    void StartIfPhones()
    {
        try
        {
            if (!Denoiser.Available || _if12 is not { } dev) return;
            var ch = new IqCwChannel(dev.SampleRate, 0, _s.CwPitchHz, 16000, Math.Clamp(FilterWidth(YaContest.Radio.Rig.RigFilterGroup.Cw, "CW"), 200, 3000));
            var d = new Denoiser { Active = false };
            d.Start(null, _s.DenoiseOutDevice, 0, Math.Max(_s.DenoiseBufferMs, 60));
            _ifPhones = d; _ifPhoneCh = ch;
            dev.Samples += (i, q, n) => { if (_ifPhones != d) return; var y = ch.Process(i, q, n); if (y.Length > 0) d.Push(y, y.Length, 16000); };
        }
        catch (Exception ex) { Diagnostics.Write("Cuffia dalla IF 12 kHz", ex); _w.Toast("IF 12 kHz: cuffia del PC non disponibile — " + ErrorText.Of(ex)); }
    }

    static async Task If12ToAm(YaContest.Radio.Rig.IRig rig)
    {
        await rig.SetModeAsync(Mode.AM).ConfigureAwait(false);
        await rig.SetFilterAsync("AM", 10000).ConfigureAwait(false);
    }

    /// <summary>Prima di ogni messaggio (e del TUNE) la radio torna in CW; false = non ci è tornata, non si trasmette.</summary>
    async Task<bool> If12BeforeTxAsync()
    {
        if (_if12 == null || _rig is not { } rig) return true;
        Interlocked.Increment(ref _ifTxGen);
        try
        {
            await rig.SetModeAsync(Mode.CW).ConfigureAwait(false);
            await Task.Delay(60).ConfigureAwait(false);   // il tempo di cambiare modo
            return true;
        }
        catch (Exception ex) { Ui(() => _w.Toast("La radio non è tornata in CW, trasmissione fermata: " + ErrorText.Of(ex))); return false; }
    }

    /// <summary>Finito il messaggio si torna in AM, se nel frattempo non ne è partito un altro.</summary>
    void If12AfterTx()
    {
        if (_if12 == null) return;
        int gen = Volatile.Read(ref _ifTxGen);
        _ = Run(async () =>
        {
            do await Task.Delay(120).ConfigureAwait(false); while (Transmitting && gen == Volatile.Read(ref _ifTxGen));
            if (_if12 != null && _rig is { Status: DeviceStatus.Connected } rig && gen == Volatile.Read(ref _ifTxGen)) await If12ToAm(rig).ConfigureAwait(false);
        });
    }

    /// <summary>Radio com'era: CW e audio sul cavo USB.</summary>
    void CloseIf12()
    {
        if (_if12 == null) return;
        _if12 = null; _ifPhoneCh = null; Interlocked.Increment(ref _ifTxGen);
        var ph = _ifPhones; _ifPhones = null; if (ph != null) Safe(ph.Dispose);
        var rig = _rig; var port = _rigPort; var prof = If12Radio; bool keep = _if12KeepMode; _if12KeepMode = false;
        if (rig is { Status: DeviceStatus.Connected } && port != null)
        {
            var t = Run(async () =>
            {
                if (!keep) await rig.SetModeAsync(Mode.CW).ConfigureAwait(false);
                if (prof != null && IcomIfOutput.Select(prof, false) is { } c) await Civ(port, c).ConfigureAwait(false);
            });
            if (_stopping) Safe(() => t.Wait(2500));   // la radio si sta chiudendo: prima si rimette a posto
            _s.Icom12kToRestore = prof == null || !t.IsCompletedSuccessfully && _stopping; _s.Save();
        }
        if (_stopping) return;
        if (_s.DenoiseOn) StartDenoise();
        if (_cwRx != null) { StopCwRx(); UpdateRx(_w.CurrentMode); }
    }

    bool _stopping, _if12KeepMode;

    /// <summary>Il programma si era chiuso male con la IF accesa: appena la radio è collegata si rimette l'audio sul cavo USB.</summary>
    void RestoreIf12AtStart()
    {
        if (!_s.Icom12kToRestore || _if12 != null || _rigPort == null || If12Radio is not { } p) return;
        _s.Icom12kToRestore = false; _s.Save();
        if (IcomIfOutput.Select(p, false) is { } c) { var port = _rigPort; _ = Run(() => Civ(port, c)); }
    }

    /// <summary>Modo cambiato sulla radio: AM, FM e CW sono nostri (in trasmissione la radio torna in CW), gli altri li ha scelti l'operatore.</summary>
    void If12RigMode(Mode m) { if (_if12 != null && m is not (Mode.AM or Mode.FM or Mode.CW)) If12ModeLeft(keepMode: true); }

    /// <summary>Il modo cambia (dal programma o dalla radio): la IF 12 kHz vale solo per il CW, si passa al ripiego.</summary>
    void If12ModeLeft(bool keepMode = false)
    {
        if (_if12 == null) return;
        _if12KeepMode = keepMode;
        _panWhy = "la IF 12 kHz vale solo in CW"; _panGaveUp = true;
        CloseSources(); _pan = null;
        FallBack();
    }
}
