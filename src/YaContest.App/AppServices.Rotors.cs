// YA-CONTEST — GPL-3.0-or-later
// Rotori d'antenna (da uno a quattro): accensione, comandi, stop di sicurezza, mappa e pannello della finestra principale;
// comandi della radio remota (accordatore, TUNE, filtro, sblocco del ROS) usati dallo stesso pannello.
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.IpTrx;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly RotorSet _rotors = new();
    public RotorSet Rotors => _rotors;
    /// <summary>Un rotore si è mosso, o sono cambiati i rotori o la radio remota: il pannello si ridisegna.</summary>
    public event Action? RotorsChanged;

    /// <summary>C'è almeno un rotore acceso.</summary>
    public bool HasRotor => _rotors.Units.Count > 0;
    /// <summary>Dov'è girata l'antenna della banda in uso; null se il rotore non lo dice.</summary>
    public int? AntennaAz => RotorNow?.Azimuth is double az ? (int)Math.Round(Bearing.Norm360(az)) % 360 : null;
    /// <summary>Rotore di riferimento della banda in uso (mappa, stato, modulo VHF).</summary>
    RotorUnit? RotorNow { get { _rotors.SetBand(_w.CurrentBand); return _rotors.Primary(_w.CurrentBand); } }
    /// <summary>Rotori che un comando muove adesso: quelli della banda in uso, o quello scelto finché non si cambia banda.</summary>
    public IReadOnlyList<RotorUnit> RotorsNow { get { _rotors.SetBand(_w.CurrentBand); return _rotors.For(_w.CurrentBand); } }

    /// <summary>C'è qualcosa da muovere; se no dice perché.</summary>
    bool CanTurn(RotorUnit? only = null)
    {
        if (!HasRotor) { _w.Toast("Nessun rotore configurato"); return false; }
        if (only != null || RotorsNow.Count > 0) return true;
        _w.Toast(NoRotorHere); return false;
    }
    /// <summary>Scritta quando nessun rotore serve la banda in uso.</summary>
    public string NoRotorHere => $"Nessun rotore per i {AmpBandPolicy.Label(_w.CurrentBand)}";

    /// <summary>Indirizzo di serie dei tipi in rete.</summary>
    public static string DefaultRotorHost(string type) => type switch
    {
        "ya-rot" or "pstrotator" => "127.0.0.1:12000",
        "ya-rot-net" => "127.0.0.1:4533",
        "n1mm" => "127.0.0.1:12040",
        _ => "",
    };

    void StartRotors()
    {
        foreach (var c in (_s.Rotors ?? new()).Take(RotorSet.Max))
        {
            if (!c.Enabled || c.Type is "none" or "") continue;
            try
            {
                if (CreateRotor(c) is not { } r) continue;
                if (r is YaContest.Radio.DeviceWorker rw) rw.Trace = Diagnostics.Tap(LogTopic.Radio, "Rotore " + c.Type);
                if (r is RotatorBase rb) rb.HasElevation = c.Elevation && c.TakesElevation;
                var u = _rotors.Add(c, r);
                r.PositionChanged += _ => Ui(OnRotorMoved);
                r.StatusChanged += (_, _) => Ui(() => RotorsChanged?.Invoke());
                _ = Task.Run(async () => { try { await r.ConnectAsync().ConfigureAwait(false); } catch (Exception ex) { Ui(() => _w.Toast($"Rotore {u.Name}: {ErrorText.Of(ex)}")); } });
            }
            catch (Exception ex) { Diagnostics.Write("Rotore", ex); _w.Toast("Rotore: " + ErrorText.Of(ex)); }
        }
        if (_rotors.Units.Any(u => u.Config.Ramp && u.Config.TakesSpeed))
        {
            _rampTimer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Background, (_, _) => { var now = DateTime.UtcNow; foreach (var u in _rotors.Units) u.RampTick(now); });
            _rampTimer.Start();
        }
        else _rampTimer?.Stop();
        OnRotorMoved();
    }

    DispatcherTimer? _rampTimer;

    IRotator? CreateRotor(RotorConfig c)
    {
        (string, int) Net() { var def = DefaultRotorHost(c.Type); return HostPort(c.Host.Trim().Length == 0 ? def : c.Host, HostPort(def, 0).port); }
        switch (c.Type)
        {
            case "hamlib":
                if (!HamlibNative.IsLoaded) HamlibNative.Load(string.IsNullOrWhiteSpace(_s.HamlibPath) ? null : _s.HamlibPath);
                return new HamlibRotator(new HamlibRotatorOptions { Model = c.HamlibModel, SharedPort = c.Port.Length > 0 ? Acquire(c.Port, 9600) : null });
            case "gs232": return new Gs232Rotator(Acquire(c.Port, 9600));
            case "spid": return new SpidRotator(Acquire(c.Port, 600));
            case "easycomm": return new EasyCommRotator(Acquire(c.Port, 9600));
            case "prosistel": return new ProsistelRotator(Acquire(c.Port, 9600));
            case "dcu1": return new Dcu1Rotator(Acquire(c.Port, 4800));
            case "pstrotator":
            case "ya-rot":   // YA-ROT ascolta i comandi PstRotator su 12000 e risponde con la posizione su 12001
            { var (h, p) = Net(); return new UdpRotator(RotatorUdpFormat.PstRotator, h, p); }
            case "n1mm": { var (h, p) = Net(); return new UdpRotator(RotatorUdpFormat.N1mm, h, p); }
            case "ya-rot-net": { var (h, p) = Net(); return new RotctldRotator(h, p); }   // YA-ROT server: una porta per rotore, dalla 4533
            case "ip-trx-ctrl":
                if (_itc != null) return new IpTrxRotator(_itc, Math.Clamp(c.RemoteNumber, 0, RotorSet.Max));
                _w.Toast("Rotore della stazione remota: serve il collegamento «IP-TRX-CTRL (server remoto)» in Impostazioni › Radio");
                return null;
        }
        return null;
    }

    void OnRotorMoved()
    {
        var l = new List<RotorLobe>();
        foreach (var u in _rotors.Units)
            if (u.ServesBand(_w.CurrentBand) && u.Azimuth is double az) l.Add(new RotorLobe(az, Math.Clamp(BeamOf(u), 1, 180), u.Color, u.Config.Bidirectional));
        _w.Map.SetRotors(l);
        // in rosso sulla mappa: i settori vietati dei rotori della banda
        _w.Map.SetSectors(_s.RotorShowSectors ? _rotors.Units.Where(u => u.ServesBand(_w.CurrentBand)).SelectMany(u => u.Config.SectorList).Distinct().ToList() : Array.Empty<RotorSector>());
        RotorsChanged?.Invoke();
    }

    string _rotorBand = "";

    /// <summary>Una volta al secondo: arrivo, blocco del rotore, cambio di banda.</summary>
    void RotorTick()
    {
        if (_itc == null && _rotors.Units.Count == 0) { RotorVhfTick(); return; }
        _rotors.SetBand(_w.CurrentBand);
        foreach (var u in _rotors.Units)
        {
            StopTold(u, u.TickStop(DateTime.UtcNow));
            var moving = u.Moving;
            var alarm = u.Tick(DateTime.UtcNow, Math.Max(0, _s.RotorStallSec), Math.Max(0, _s.RotorMaxSec));
            if (moving && alarm == RotorAlarm.Stalled) _w.Toast($"Rotore {u.Name}: fermato, la posizione non cambia da {_s.RotorStallSec} secondi. Controlla motore, freno e antenna");
            else if (alarm == RotorAlarm.Repeated) _w.Toast($"Rotore {u.Name}: non si muove, ripeto il comando");
            else if (moving && alarm == RotorAlarm.TooLong) _w.Toast($"Rotore {u.Name}: fermato, gira da più di {_s.RotorMaxSec} secondi");
            else if (moving && alarm == RotorAlarm.WrongWay) _w.Toast($"Rotore {u.Name}: fermato, girava dalla parte opposta a quella chiesta");
            if (!moving || alarm is RotorAlarm.None or RotorAlarm.Repeated) continue;
            // fermato per sicurezza: né la Luna né il giro d'ascolto devono ridargli corrente da soli
            if (MoonOn && RotorsNow.Contains(u)) { MoonOn = false; SendMoon(); }
            HandOnRotor();
        }
        MoonTick(); WindTick(); RotorVhfTick();
        if (_rotorBand != _w.CurrentBand) { _rotorBand = _w.CurrentBand; OnRotorMoved(); }
        else RotorsChanged?.Invoke();
    }

    /// <summary>Gira i rotori comandati (o uno solo) e dice perché quando un comando è rifiutato. Vero se qualcosa si muove.</summary>
    /// <param name="auto">Comando della rotazione automatica, non dell'operatore.</param>
    /// <param name="step">Tappa del giro d'ascolto: non vale come STOP per la stazione di prima.</param>
    bool TurnRotor(double az, RotorUnit? only = null, bool auto = false, bool step = false)
    {
        MoonByHand(); if (step) _autoRot.Moved(); else if (!auto) _autoRot.Hand(_w.EntryCall);
        az = Bearing.Norm360(az);
        IReadOnlyList<(RotorUnit Unit, RotorRefusal Why)> no;
        int n;
        if (only != null)
        {
            n = 1; var why = only.Goto(az);
            no = why == RotorRefusal.None ? Array.Empty<(RotorUnit, RotorRefusal)>() : new[] { (only, why) };
        }
        else if (RotorsNow.Count == 0) { _w.Toast(NoRotorHere); return false; }
        else { n = RotorsNow.Count; no = _rotors.Turn(_w.CurrentBand, az); }
        foreach (var (u, why) in no)
            _w.Toast($"Rotore {u.Name}: " + (only != null ? RotorSectors.WhyNot(u.Config, az, u.Rotator.AzimuthDeg ?? u.Rotator.TargetDeg, why) : _rotors.WhyNot(u, _w.CurrentBand, az, why)));
        RotorsChanged?.Invoke();
        return no.Count < n;
    }

    /// <summary>Il rotore è stato comandato o fermato da qui: un giro d'ascolto del modulo VHF va in pausa.</summary>
    void RotorHand() { _handUtc = DateTime.UtcNow; Safe(() => _vhf?.SendRotorHand()); }
    DateTime _handUtc;
    /// <summary>STOP, giro a mano o fermo di sicurezza: si ferma il giro d'ascolto, e la rotazione automatica non riparte per questa stazione.</summary>
    void HandOnRotor() { RotorHand(); _autoRot.Hand(_w.EntryCall); }

    /// <summary>Tappa del giro d'ascolto partita dal modulo mentre qui si fermava l'antenna, o rotore fermato per sicurezza: non si esegue.</summary>
    bool TourStepTooLate => (DateTime.UtcNow - _handUtc).TotalSeconds < 1 || RotorsNow.Any(u => u.NeedsHand);

    /// <summary>Gradi scritti a mano nel pannello.</summary>
    public void RotateTo(double az, RotorUnit? only = null, double? el = null)
    {
        if (!CanTurn(only)) return;
        HandOnRotor();
        if (el is double e)
        {
            MoonByHand();
            var all = only != null ? new[] { only } : RotorsNow;
            var ups = all.Where(u => u.Config.Elevation).ToList();
            if (ups.Count == 0) { _w.Toast("Nessun rotore in elevazione su questa banda"); return; }
            foreach (var u in ups)
            {
                double to = Bearing.Norm360(az + (all.Count > 1 ? u.Config.Offset : 0)); var why = u.Goto(to, null, e);
                _w.Toast(why == RotorRefusal.None ? $"Rotore → {Bearing.Norm360(az):0}° / {e:0}°" : $"Rotore {u.Name}: " + RotorSectors.WhyNot(u.Config, to, u.Rotator.AzimuthDeg ?? u.Rotator.TargetDeg, why, e));
            }
            RotorsChanged?.Invoke(); return;
        }
        if (TurnRotor(az, only)) _w.Toast($"Rotore → {Bearing.Norm360(az):0}°");
    }

    /// <summary>Giro libero: i rotori della banda girano in quel verso finché non si preme STOP, o fino al fine corsa.</summary>
    public void RotateFree(int dir)
    {
        if (!CanTurn()) return;
        MoonByHand(); HandOnRotor();
        bool any = false;
        foreach (var u in RotorsNow) any |= u.Free(dir);
        _w.Toast(any ? dir > 0 ? "Giro libero orario: STOP per fermare" : "Giro libero antiorario: STOP per fermare" : "Giro libero: il rotore non dice dov'è, o da quella parte la corsa è finita");
        RotorsChanged?.Invoke();
    }

    /// <summary>Passi di ±1, 2, 5, 10 gradi da dov'è l'antenna; i clic in fila si sommano.</summary>
    public void RotateStep(double deg)
    {
        if (!CanTurn()) return;
        MoonByHand(); HandOnRotor();
        foreach (var u in RotorsNow)
        {
            var why = u.Nudge(deg);
            _w.Toast(why == RotorRefusal.None ? $"Rotore → {u.Target ?? u.Azimuth:0}°"
                : u.Azimuth == null || !u.Rotator.CanReadPosition ? $"Rotore {u.Name}: non dice dov'è, i passi non si possono fare"
                : why == RotorRefusal.ForbiddenSector ? $"Rotore {u.Name}: da quella parte c'è un settore vietato" : $"Rotore {u.Name}: da quella parte la corsa è finita");
        }
        RotorsChanged?.Invoke();
    }

    /// <summary>La regola della banda in uso (Impostazioni › Rotori d'antenna) vuole che il rotore giri da solo fin lì.</summary>
    public bool AutoRotateWanted(double az)
    {
        if (!HasRotor || MoonOn || IsEme || RotorNow is not { } u) return false;   // via Luna la direzione del corrispondente non conta
        return RotorAutoRule.Turn(AutoModeNow, az, u.Azimuth, BeamOf(u), u.Config.Bidirectional, _w.IsRunMode);
    }
    RotorAutoMode AutoModeNow => RotorAutoRule.Group(BandKHz) switch { RotorBandGroup.Hf => _s.RotorAutoHf, RotorBandGroup.Vhf50 => _s.RotorAuto50, _ => _s.RotorAuto144 } ?? RotorAutoMode.Never;

    double BandKHz => Band.FromName(_w.CurrentBand)?.LowKHz ?? _w.FreqKHz;

    int _aimAz = -1, _aimCount; DateTime _aimUtc;

    /// <summary>Messaggio "aim" del modulo VHF: la direzione che consiglia.</summary>
    void SetAim(System.Text.Json.JsonElement e)
    {
        _aimAz = e.TryGetProperty("az", out var a) && a.TryGetInt32(out var az) && az is >= 0 and < 360 ? az : -1;
        _aimCount = e.TryGetProperty("count", out var c) && c.TryGetInt32(out var n) ? n : 0;
        _aimUtc = DateTime.UtcNow;
        RotorsChanged?.Invoke();
    }

    /// <summary>
    /// Scritta del pannello dei rotori, solo da 50 MHz in su: la stazione nel campo è fuori dal fascio, oppure la direzione
    /// consigliata dal modulo VHF (se è aperto). null = niente da dire. In RUN, dove la rotazione automatica non gira, l'avviso
    /// c'è su tutte le bande in cui è accesa; lo stesso se è ferma dopo uno STOP o un fermo di sicurezza.
    /// </summary>
    public (string Text, double Az)? RotorHint()
    {
        if (RotorNow is not { Azimuth: double now } u) return null;
        if (WindHint(now) is { } wind) return wind;
        bool held = AutoModeNow != RotorAutoMode.Never && (_w.IsRunMode || u.NeedsHand || _autoRot.Held(_w.EntryCall));   // girerebbe da sola, ma si chiama CQ o è stata fermata
        if (RotorAutoRule.Group(BandKHz) == RotorBandGroup.Hf && !held || MoonOn || IsEme) return null;
        // con più antenne sulla banda basta che una copra la direzione
        bool Out(double az) => RotorsNow.All(x => x.Azimuth is not double a || RotorAutoRule.OutOfLobe(az, a, BeamOf(x), x.Config.Bidirectional));
        if (_w.DxDirection is { } dx) return (_s.RotorBeamWarn || held) && Out(dx.Az) ? ($"{dx.Call} è a {dx.Az}°: fuori dal fascio", dx.Az) : null;
        if (_aimAz < 0 || (DateTime.UtcNow - _aimUtc).TotalSeconds > 30 || _vhf is not { Clients: > 0 } || !Out(_aimAz)) return null;
        return (_aimCount > 0 ? $"Consiglio: {_aimAz:000}° · {_aimCount} da collegare" : $"Consiglio: {_aimAz:000}°", _aimAz);
    }

    readonly RotorAutoMemory _autoRot = new();
    /// <summary>Nominativo nel campo, a ogni tasto.</summary>
    public void AutoTyped(string call) => _autoRot.Typed(call);

    /// <summary>Rotazione automatica (facoltativa): gira verso la stazione nel campo se la direzione è cambiata di più di 3°.</summary>
    public void AutoRotate(double az)
    {
        az = Bearing.Norm360(az);
        if (RadioOnAir || !AutoRotateWanted(az)) return;   // col PTT a mano premuto l'antenna non parte da sola
        if (RotorNow is not { } u || RotorsNow.Any(x => x.NeedsHand)) return;   // fermato per sicurezza: solo a mano
        var (call, band) = (_w.EntryCall, _w.CurrentBand);
        if (_autoRot.Skip(call, band, az, RotorAutoRule.Settled(az + (RotorsNow.Count > 1 ? u.Config.Offset : 0), u.Azimuth, u.Moving ? u.Target : null, u.Config.Bidirectional))) return;
        RotorHand();
        bool went = TurnRotor(az, auto: true); _autoRot.Sent(call, band, az, went);
        if (went) _w.Toast($"Rotore → {az:0}° (automatico)");
    }

    /// <summary>Gira verso la stazione nel campo nominativo (Alt+L; Alt+Maiusc+L percorso lungo).</summary>
    public void RotateToCurrent(bool longPath = false, RotorUnit? only = null)
    {
        if (_w.Session == null || !CanTurn(only)) return;
        var ev = _w.Session.Engine.Evaluate(_w.Candidate(), _w.Session.Log);
        double? az = ev.Azimuth;
        if (az == null)
        {
            var loc = KnownLocator(_w.Candidate().Call);
            if (loc != null && loc.Length >= 4 && _s.Station.Locator.Length >= 4)
                az = YaContest.Core.Geo.Locator.Azimuth(_s.Station.Locator, loc[..Math.Min(6, loc.Length)]);
        }
        if (az == null) { _w.Toast("Direzione sconosciuta: serve il locatore"); return; }
        RotateTo(az.Value + (longPath ? 180 : 0), only);
    }

    /// <summary>Ferma tutti i rotori, o uno solo.</summary>
    public void StopRotor(RotorUnit? only = null)
    {
        if (!HasRotor) { _w.Toast("Nessun rotore configurato"); return; }
        MoonByHand(); HandOnRotor();
        try
        {
            if (only != null) only.Stop(); else _rotors.StopAll();
            _w.Toast(only == null && _rotors.Units.Count > 1 ? "STOP ai rotori…" : "STOP al rotore…");   // «fermo» si dice solo dopo averlo visto (StopTold)
        }
        catch (Exception ex) { _w.Toast("Rotore: " + ErrorText.Of(ex)); }
        RotorsChanged?.Invoke();
    }

    /// <summary>Com'è andato lo STOP: arrivato e fermo, ripetuto, o perso.</summary>
    void StopTold(RotorUnit u, RotorStopNews news)
    {
        var text = news switch
        {
            RotorStopNews.Stopped => "fermo",
            RotorStopNews.Sent => "STOP mandato, ma non dice dov'è: controlla che sia fermo",
            RotorStopNews.NotSent => $"STOP NON ARRIVATO ({u.StopError}). Riprovo; se gira ancora togli corrente al controllore",
            RotorStopNews.StillTurning => "gira ancora dopo lo STOP, lo ripeto",
            RotorStopNews.Ineffective => "GIRA ANCORA dopo tre STOP: togli corrente al controllore",
            RotorStopNews.GivenUp => $"STOP MAI ARRIVATO ({u.StopError}): controlla l'antenna, e se gira togli corrente al controllore",
            _ => "",
        };
        if (text.Length == 0) return;
        _w.Toast($"Rotore {u.Name}: {text}");
        if (news is not (RotorStopNews.Stopped or RotorStopNews.Sent)) Diagnostics.Trace(LogTopic.Radio, "Rotore " + u.Name, text);
    }

    // ------------------------------------------------------------------ radio remota: accordatore, TUNE, filtro, ROS

    /// <summary>Accordatore d'antenna della radio remota: null = la radio (o il server, prima della 0.6.3) non lo dice.</summary>
    public bool? RemoteTuner => _itc is { HasTelemetry: true, Telemetry.Tuner: >= 0 } c ? c.Telemetry.Tuner == 1 : null;

    public void SetRemoteTuner(bool on)
    {
        if (_itc == null) return;
        if (Transmitting || _itc.Telemetry.Transmitting) { _w.Toast("In trasmissione: l'accordatore non si tocca"); return; }
        _itc.SetRadioCtl("TUNER", on ? 1 : 0);
    }

    public void UnlockRemoteSwr() => _itc?.SwrUnlock();

    /// <summary>Larghezza del filtro scelta dal menu FIL (resta fino al cambio di modo, se ci sono i filtri per modo).</summary>
    public void SetRemoteFilter(int hz)
    {
        var rig = _itcRig;
        if (rig == null || rig.Status != DeviceStatus.Connected) { _w.Toast("Filtro: nessuna radio collegata"); return; }
        if (Tuning || Transmitting) { _w.Toast("In trasmissione: il filtro non si cambia"); return; }
        var raw = rig.RawMode;
        _ = Run(() => rig.SetFilterAsync(raw, hz));
    }

    /// <summary>Si può premere TUNE: con la radio remota serve il CAT del server e il permesso di trasmettere.</summary>
    public bool CanTune => _itc == null || Tuning || (_itc.Connected && _itc.Telemetry is { CatOk: true, TxAllowed: true, Transmitting: false } && !_itc.ListenOnly);

    /// <summary>
    /// TUNE con l'accordatore della radio remota: la portante la fa la radio, il programma aspetta che finisca. Falso se la
    /// radio non ha un accordatore comandabile (allora vale la portante normale).
    /// </summary>
    async Task<bool> RemoteTuneAsync(CancellationToken ct)
    {
        var c = _itc;
        if (c == null || RemoteTuner == null) return false;
        if (ct.IsCancellationRequested) return true;
        if (c.PeerVersion.Trim() == "P3 0.6.3") Ui(() => _w.Toast("Server IP-TRX-CTRL 0.6.3: l'accordatura può bloccare la trasmissione per qualche minuto (precedenza a chi è alla radio); aggiorna il server alla 0.6.4"));
        c.SetRadioCtl("TUNE", 1);
        var t0 = DateTime.UtcNow; bool seen = false;
        try
        {
            while ((DateTime.UtcNow - t0).TotalSeconds < RemoteTuneMaxSec)
            {
                await Task.Delay(100, ct).ConfigureAwait(false);
                bool tx = c.Telemetry.Transmitting;
                if (tx) seen = true;
                else if (seen || (DateTime.UtcNow - t0).TotalSeconds > 4) break;   // finita, o la radio non lo segnala
            }
        }
        catch (OperationCanceledException) { }
        return true;
    }
    const int RemoteTuneMaxSec = 20;
}

/// <summary>Lobo d'antenna sulla mappa.</summary>
public readonly record struct RotorLobe(double Az, double Width, string Color, bool Bidirectional);
