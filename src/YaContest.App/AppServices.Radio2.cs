// YA-CONTEST — GPL-3.0-or-later
// SO2R: la seconda radio. Gli apparecchi del programma (_rig, _ptt, _cw, _fsk) restano quelli di sempre; qui c'è il secondo gruppo, che non
// si crea nemmeno se SO2R è spento. Una trasmissione alla volta: PTT e keyer in comune col commutatore sono lo stesso oggetto nei due gruppi.
using YaContest.Core.Diag;
using YaContest.Core.So2r;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using YaContest.Radio.So2r;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Apparecchi di una radio. Quelli in comune con l'altra non si chiudono da qui.</summary>
    sealed class RadioUnit
    {
        public IRig? Rig;
        public SharedPort? RigPort;
        public PttController? Ptt, CatPtt;
        public ICwKeyer? Cw;
        public FskKeyer? Fsk;
        public YaContest.Core.Contest.CatWatch? Cat;
        public int RitHz;
        public bool PttMissing;   // scelto ma non aperto: un messaggio non andrebbe in aria
    }

    RadioUnit? _radio2;
    double _band2KHz, _late2;

    /// <summary>La seconda radio è accesa e i suoi collegamenti vanno bene.</summary>
    public bool TwoRadios => _radio2 != null;

    /// <summary>Velocità del CW in uso.</summary>
    int WpmOfRadio2 => _s.WpmNow;

    RadioWiring FirstWiring => new(RemoteActive ? "ip-trx-ctrl" : _s.RigType, _s.RigType == "hamlib" && _s.HamlibModel > 10 ? _s.RigPort : "", _s.RigType == "rigctld" ? _s.RigctldHost : "",
        _s.PttMethod, _s.PttMethod is "dtr" or "rts" ? PttPortName : "", _s.CwKeyer, _s.CwKeyer is "dtr" or "rts" ? CwLinePortName : _s.CwKeyer == "winkeyer" ? _s.CwPort : "",
        _s.RttyTx, _s.RttyTx.StartsWith("fsk", StringComparison.Ordinal) ? _s.RttyFskPort.Length > 0 ? _s.RttyFskPort : PttPortName : "");

    /// <summary>Dopo la prima radio, a ogni avvio. La seconda riga d'inserimento c'è solo con la seconda radio.</summary>
    void StartRadio2() { OpenRadio2(); _w.SecondLine(TwoRadios); }

    // ------------------------------------------------------------------ radio col fuoco
    /// <summary>
    /// Tastiera, clic, CAT e cuffie passano a quella radio. <c>_rig</c>, il suo controllo e il RIT sono sempre della radio col fuoco; quelli
    /// dell'altra stanno in <c>_radio2</c>. PTT e keyer non si scambiano: per ora trasmette solo la prima (TxGateCore).
    /// </summary>
    /// <returns>Falso se non si può, e lo si è detto.</returns>
    public bool FocusRadio(int radio)
    {
        if (_radio2 is not { } u || radio is not (1 or 2) || radio == So2rFocusRadio) return false;
        if (Transmitting) { _w.Toast("In trasmissione: si passa all'altra radio alla fine"); return false; }
        if (_if12 != null) { _w.Toast("Con la IF a 12 kHz accesa resta la radio 1: spegnila per passare alla 2"); return false; }
        SwapRig(u); FocusRadioNr = radio; So2rSetFocus(radio);
        return true;
    }

    /// <summary>La finestra mostra già la riga nuova: filtro e decodificatori seguono il suo modo.</summary>
    public void FocusMoved() { ResetRigFilter(); ShowRigFilter(); UpdateRx(_w.CurrentMode); }

    /// <summary>Radio che trasmette: la prima, finché la seconda non ha la sua trasmissione.</summary>
    const int So2rTxRadio = 1;

    void SwapRig(RadioUnit u) { (_rig, u.Rig) = (u.Rig, _rig); (_cat, u.Cat) = (u.Cat, _cat); (_ritHz, u.RitHz) = (u.RitHz, _ritHz); }

    /// <summary>Frequenza di trasmissione in split della radio senza fuoco.</summary>
    public double? OtherSplitTxKHz => _radio2?.Rig is { Split: true, TxFreqKHz: double tx } && tx > 0 ? RigToRf(tx) : null;

    /// <summary>La lettura è della radio senza fuoco: va alla sua riga e basta. Con una radio sola è sempre falso.</summary>
    bool Aside(IRig r)
    {
        if (_radio2 is not { } u || ReferenceEquals(r, _rig)) return false;
        if (ReferenceEquals(r, u.Rig) && r.FreqKHz > 0) _w.OtherRadio(RigToRf(r.FreqKHz), RigModeForContest(r.Mode));
        return true;
    }

    void OpenRadio2()
    {
        var c = _s.Radio2;
        if (!c.On) return;
        var first = FirstWiring;
        if (c.Problems(first, _s.So2rDevice != "none") is { Count: > 0 } no)
        {
            Diagnostics.Write("SO2R, seconda radio non accesa: " + string.Join("; ", no), null);
            _w.Toast("SO2R: seconda radio non accesa, " + no[0]); return;
        }
        var w = c.Wiring(first);
        var u = new RadioUnit();
        try
        {
            if (c.RigType == "hamlib")
            {
                if (!HamlibNative.IsLoaded && !HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath)) { _w.Toast("Hamlib non trovata: " + HamlibNative.Error); return; }
                var o = new HamlibRigOptions { Model = c.HamlibModel, DisplayName = RigName(c.HamlibModel), PttType = w.PttMethod == "cat" ? HamlibPttType.Rig : HamlibPttType.None, ReadTx = _s.ReadRadioTx, FollowMain = FollowMainOf(c.HamlibModel) };
                if (w.RigPort.Length > 0)
                {
                    if (c.Bridge) o.SharedPort = u.RigPort = Acquire(c.RigPort, c.RigBaud);
                    else { o.Pathname = c.RigPort; o.Baud = c.RigBaud; }
                }
                u.Rig = new HamlibRig(o) { ModeOptions = ModeOptions() };
            }
            else
            {
                var (h, p) = HostPort(c.RigctldHost, 4532);
                u.Rig = new RigctldRig(h, p) { ModeOptions = ModeOptions(), ReadTx = _s.ReadRadioTx };
            }
        }
        catch (Exception ex) { Diagnostics.Write("Radio 2", ex); _w.Toast("Radio 2: " + ErrorText.Of(ex)); return; }
        _radio2 = u;
        StartTx2(u, c, w);
        WatchRig2(u);
    }

    void StartTx2(RadioUnit u, SecondRadio c, RadioWiring w)
    {
        bool pttShared = c.PttMethod == "same" && w.PttMethod != "cat" && c.PttPort.Trim().Length == 0;
        try
        {
            u.Ptt = pttShared ? _ptt : w.PttMethod switch
            {
                "cat" => new PttController(PttMethod.Cat, null, u.Rig),
                "dtr" or "rts" => LinePort2(u, c, w.PttPort) is { } p ? new PttController(w.PttMethod == "dtr" ? PttMethod.Dtr : PttMethod.Rts, p) : null,
                _ => null,   // VOX
            };
            if (u.Ptt != null && !pttShared)
            {
                u.Ptt.Changed += on => { Diagnostics.Trace(LogTopic.Radio, "PTT radio 2", on ? "chiuso (trasmette)" : "aperto (riceve)"); _beat?.Nudge(); };
                u.Ptt.Refused += why => Ui(() => _w.Toast("Radio 2, PTT non chiuso, non si trasmette: " + why));
            }
        }
        catch (Exception ex) { Diagnostics.Write("PTT radio 2", ex); _w.Toast("PTT radio 2: " + ErrorText.Of(ex)); }
        u.PttMissing = PttController.Missing(w.PttMethod, true, u.Ptt);
        u.CatPtt = u.Ptt?.Method == PttMethod.Cat ? u.Ptt : new PttController(PttMethod.Cat, null, u.Rig) { LeadMs = 0, TailMs = 0 };
        try
        {
            switch (w.CwKeyer)
            {
                case "winkeyer": break;   // uno solo, quello della prima radio: lo porta qui il commutatore (Cw2)
                case "dtr" or "rts":
                    if (LinePort2(u, c, w.CwPort) is { } kp)
                        u.Cw = new SerialLineCwKeyer(kp, w.CwKeyer == "dtr" ? PortLine.Dtr : PortLine.Rts, u.Ptt?.Method == (w.CwKeyer == "dtr" ? PttMethod.Dtr : PttMethod.Rts) ? null : u.Ptt) { Weight = Math.Clamp(_s.CwWeight, 25, 75) };
                    break;
                case "cat":
                    u.Cw = new RigCwKeyer(u.Rig!, _s.CwCatPacing switch { "letters" => RigCwPacing.Letters, "words" => RigCwPacing.Words, _ => RigCwPacing.Auto }) { Trace = Diagnostics.Tap(LogTopic.Audio, "CW via CAT radio 2", false) };
                    break;
                case "audio":
                    u.Cw = new AudioCwKeyer((a, rate) => RttyEngine.Play(a, rate, AudioOut2, c.AudioChannel), () => RttyEngine.IsPlaying, RttyEngine.StopPlaying, u.Ptt) { Weight = Math.Clamp(_s.CwWeight, 25, 75) };
                    break;
            }
            u.Cw?.SetSpeed(WpmOfRadio2);
        }
        catch (Exception ex) { Diagnostics.Write("Keyer CW radio 2", ex); _w.Toast("Keyer CW radio 2: " + ErrorText.Of(ex)); }
        try
        {
            bool samePort = SerialPortManager.Key(w.FskPort) == SerialPortManager.Key(FirstWiring.FskPort);
            if (w.FskMode is "fsk-dtr" or "fsk-rts") { if (LinePort2(u, c, w.FskPort) is { } fp) u.Fsk = new FskKeyer(fp, w.FskMode == "fsk-dtr" ? PortLine.Dtr : PortLine.Rts, u.Ptt); }
            else if (w.FskMode == "fsk-uart" && w.FskPort.Length > 0)
            {
                // un'UART si apre una volta sola: in comune va bene se è in comune anche il PTT
                if (!samePort) u.Fsk = new FskKeyer(w.FskPort, u.Ptt);
                else if (pttShared) u.Fsk = _fsk;
                else _w.Toast("Radio 2: l'FSK sulla porta della prima radio vuole anche lo stesso PTT. RTTY non disponibile sulla radio 2");
            }
        }
        catch (Exception ex) { Diagnostics.Write("FSK radio 2", ex); _w.Toast("FSK radio 2: " + ErrorText.Of(ex)); }
    }

    /// <summary>Keyer della seconda radio; il WinKeyer, che si collega dopo l'avvio, è quello della prima.</summary>
    ICwKeyer? Cw2 => _radio2 is not { } u ? null : u.Cw ?? (_s.Radio2.CwKeyer == "same" && _cw is WinkeyerKeyer ? _cw : null);

    int AudioOut2 => _s.Radio2.AudioOut == -2 ? _s.AudioOutDevice : _s.Radio2.AudioOut;

    /// <summary>Porta per le linee DTR/RTS della seconda radio: quella del suo CAT, o una della prima.</summary>
    SharedPort? LinePort2(RadioUnit u, SecondRadio c, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        if (SerialPortManager.Key(name) != SerialPortManager.Key(c.RigPort)) return LinePort(name);
        if (u.RigPort != null) return u.RigPort;
        if (c.RigType == "hamlib" && !c.Bridge) { _w.Toast("Radio 2: la porta del CAT è aperta da Hamlib. Per usare DTR/RTS sulla stessa porta attiva il ponte interno."); return null; }
        return LinePort(name);
    }

    void WatchRig2(RadioUnit u)
    {
        var rig = u.Rig!;
        u.Cat = new YaContest.Core.Contest.CatWatch(DateTime.UtcNow);
        if (rig is DeviceWorker dw) dw.Trace = Diagnostics.Tap(LogTopic.Radio, "CAT radio 2");
        rig.FrequencyChanged += r =>
        {
            if (Diagnostics.On(LogTopic.Radio)) Diagnostics.Trace(LogTopic.Radio, "Radio 2", $"{r.FreqKHz:0.00} kHz {r.RawMode}{(r.Split ? $" split TX {r.TxFreqKHz:0.00}" : "")}");
            if (r.FreqKHz > 0) So2rBand2(r.FreqKHz);
            Ui(() => { if (ReferenceEquals(_radio2, u) && !Aside(r) && r.FreqKHz > 0) { var rf = RigToRf(r.FreqKHz); _w.SetRadio(rf, null); Remember(rf); } });
        };
        rig.ModeChanged += r => Ui(() => { if (ReferenceEquals(_radio2, u) && !Aside(r)) RigMode(r); });
        rig.FilterChanged += r => Ui(() => { if (ReferenceEquals(_radio2, u) && !Aside(r)) OnRigFilterRead(); });
        var cat = u.Cat;   // col fuoco quello in u è della prima radio
        rig.StatusChanged += (st, msg) => Ui(() =>
        {
            if (!ReferenceEquals(_radio2, u)) return;
            bool on = st == DeviceStatus.Connected;
            if (on != cat.Connected) _w.Toast(on ? "Radio 2 collegata" : "Radio 2: CAT perso" + (msg.Length > 0 ? " (" + msg + ")" : ""));
            CatStatus(cat, rig, on); _w.RefreshAll(); Aside(rig);
        });
        _ = Task.Run(async () =>
        {
            try { await rig.ConnectAsync().ConfigureAwait(false); }
            catch (Exception ex) { Ui(() => _w.Toast("Radio 2 non collegata: " + ErrorText.Of(ex) + " (ritento)")); }
        });
    }

    /// <summary>Banda della seconda radio al commutatore (BAND2 e AUX2), mai in trasmissione: in quel caso alla fine.</summary>
    void So2rBand2(double khz)
    {
        if (TwoRadios) AntennaBand(2, khz);
        var d = _otrsp;
        _late2 = d is { Transmitting: true } ? khz : 0;
        if (d == null || !_s.So2rSendBand || d.Transmitting || khz <= 0) return;
        if (_band2KHz > 0 && Otrsp.BandStartMHz(_band2KHz) == Otrsp.BandStartMHz(khz)) return;
        _band2KHz = khz;
        try { d.SetBand(2, khz); if (!AntennaOnAux) d.SetAux(2, Otrsp.YaesuBcd(khz)); } catch (Exception ex) { Diagnostics.Write("SO2R", ex); }
    }

    /// <summary>Commutatore appena pronto, o trasmissione finita: la banda rimasta indietro.</summary>
    void So2rBand2Again() { if ((So2rFocusRadio == 2 ? _rig : _radio2?.Rig) is { FreqKHz: > 0 } r && TwoRadios && (_late2 > 0 || _band2KHz == 0)) So2rBand2(r.FreqKHz); }

    /// <summary>Prima della prima radio, che chiude gli apparecchi in comune.</summary>
    void StopRadio2()
    {
        if (_radio2 != null && So2rFocusRadio == 2) { SwapRig(_radio2); So2rFocusRadio = FocusRadioNr = 1; _w.FirstLine(); }
        var u = _radio2; _radio2 = null; _band2KHz = _late2 = 0;
        if (u == null) return;
        _ant?.Follow(2, "");   // lascia la sua antenna alla prima
        if (!ReferenceEquals(u.Cw, _cw)) Safe(() => u.Cw?.Dispose());
        if (!ReferenceEquals(u.Fsk, _fsk)) Safe(() => u.Fsk?.Dispose());
        if (!ReferenceEquals(u.CatPtt, u.Ptt)) Safe(() => u.CatPtt?.Dispose());
        if (!ReferenceEquals(u.Ptt, _ptt)) Safe(() => u.Ptt?.Dispose());
        Safe(() => u.Rig?.Dispose());
    }

    /// <summary>PTT della seconda radio non in comune con la prima: chi controlla e chi toglie la trasmissione deve guardare anche questi.</summary>
    IEnumerable<PttController> Ptts2() =>
        _radio2 is not { } u ? Array.Empty<PttController>() : new[] { u.Ptt, u.CatPtt }.Where(p => p != null && !ReferenceEquals(p, _ptt)).Distinct()!;

    /// <summary>Apparati della seconda radio da cui il guardiano toglie la trasmissione.</summary>
    void GuardRadio2(List<GuardTarget> l, Action<string, string> port)
    {
        if (_radio2 == null) return;
        var c = _s.Radio2; var w = c.Wiring(FirstWiring);
        if (w.RigPort.Length > 0) l.Add(new("hamlib", c.RigPort, c.RigBaud, c.HamlibModel, _s.HamlibPath.Trim(), c.Bridge));
        else if (c.RigType == "rigctld") { var (h, p) = HostPort(c.RigctldHost, 4532); l.Add(new("rigctld", h, p)); }
        if (w.CwKeyer is "dtr" or "rts") port("linea", w.CwPort);
        if (w.PttMethod is "dtr" or "rts") port("linea", w.PttPort);
        if (w.FskMode.StartsWith("fsk", StringComparison.Ordinal)) port("linea", w.FskPort);
    }
}
