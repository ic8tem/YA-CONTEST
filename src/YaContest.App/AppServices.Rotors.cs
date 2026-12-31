// YA-CONTEST — GPL-3.0-or-later
// Rotori d'antenna (da uno a quattro): accensione, comandi, stop di sicurezza, mappa e pannello della finestra principale;
// comandi della radio remota (accordatore, TUNE, filtro, sblocco del ROS) usati dallo stesso pannello.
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
    /// <summary>Rotore di riferimento della banda in uso (mappa, stato, modulo VHF).</summary>
    RotorUnit? RotorNow => _rotors.Primary(_w.CurrentBand);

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
                var u = _rotors.Add(c, r);
                r.PositionChanged += _ => Ui(OnRotorMoved);
                r.StatusChanged += (_, _) => Ui(() => RotorsChanged?.Invoke());
                _ = Task.Run(async () => { try { await r.ConnectAsync().ConfigureAwait(false); } catch (Exception ex) { Ui(() => _w.Toast($"Rotore {u.Name}: {ErrorText.Of(ex)}")); } });
            }
            catch (Exception ex) { Diagnostics.Write("Rotore", ex); _w.Toast("Rotore: " + ErrorText.Of(ex)); }
        }
        OnRotorMoved();
    }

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
            if (u.ServesBand(_w.CurrentBand) && u.Azimuth is double az) l.Add(new RotorLobe(az, Math.Clamp(u.Config.BeamWidth, 5, 180), u.Color, u.Config.Bidirectional));
        _w.Map.SetRotors(l);
        RotorsChanged?.Invoke();
    }

    string _rotorBand = "";

    /// <summary>Una volta al secondo: arrivo, blocco del rotore, cambio di banda.</summary>
    void RotorTick()
    {
        if (_itc == null && _rotors.Units.Count == 0) return;
        foreach (var u in _rotors.Units)
        {
            var moving = u.Moving;
            var alarm = u.Tick(DateTime.UtcNow, Math.Max(0, _s.RotorStallSec), Math.Max(0, _s.RotorMaxSec));
            if (moving && alarm == RotorAlarm.Stalled) _w.Toast($"Rotore {u.Name}: fermato, la posizione non cambia da {_s.RotorStallSec} secondi. Controlla motore, freno e antenna");
            else if (alarm == RotorAlarm.Repeated) _w.Toast($"Rotore {u.Name}: non si muove, ripeto il comando");
            else if (moving && alarm == RotorAlarm.TooLong) _w.Toast($"Rotore {u.Name}: fermato, gira da più di {_s.RotorMaxSec} secondi");
        }
        if (_rotorBand != _w.CurrentBand) { _rotorBand = _w.CurrentBand; OnRotorMoved(); }
        else RotorsChanged?.Invoke();
    }

    /// <summary>Gira i rotori comandati (o uno solo) e dice perché quando un comando è rifiutato. Vero se qualcosa si muove.</summary>
    bool TurnRotor(double az, RotorUnit? only = null)
    {
        az = Bearing.Norm360(az);
        IReadOnlyList<(RotorUnit Unit, RotorRefusal Why)> no;
        int n;
        if (only != null)
        {
            n = 1; var why = only.Goto(az);
            no = why == RotorRefusal.None ? Array.Empty<(RotorUnit, RotorRefusal)>() : new[] { (only, why) };
        }
        else { n = _rotors.For(_w.CurrentBand).Count; no = _rotors.Turn(_w.CurrentBand, az); }
        foreach (var (u, why) in no)
            _w.Toast(why == RotorRefusal.ForbiddenSector ? $"Rotore {u.Name}: {az:0}° è in un settore vietato, o la strada lo attraversa" : $"Rotore {u.Name}: {az:0}° è fuori dalla corsa");
        RotorsChanged?.Invoke();
        return no.Count < n;
    }

    /// <summary>Gradi scritti a mano nel pannello.</summary>
    public void RotateTo(double az, RotorUnit? only = null)
    {
        if (!HasRotor) { _w.Toast("Nessun rotore configurato"); return; }
        if (TurnRotor(az, only)) _w.Toast($"Rotore → {Bearing.Norm360(az):0}°");
    }

    double? _lastAutoAz;

    /// <summary>Rotazione automatica (facoltativa): gira verso l'azimut dato se è cambiato di più di 3°.</summary>
    public void AutoRotate(double az)
    {
        if (!HasRotor || !_s.RotorAuto) return;
        az = Bearing.Norm360(az);
        if (_lastAutoAz is double l && Math.Abs(RotorPlanner.AngDiff(az, l)) < 3) return;
        _lastAutoAz = az;
        if (TurnRotor(az)) _w.Toast($"Rotore → {az:0}° (automatico)");
    }

    /// <summary>Gira verso la stazione nel campo nominativo (Alt+L; Alt+Maiusc+L percorso lungo).</summary>
    public void RotateToCurrent(bool longPath = false, RotorUnit? only = null)
    {
        if (!HasRotor || _w.Session == null) { _w.Toast("Nessun rotore configurato"); return; }
        var ev = _w.Session.Engine.Evaluate(_w.Candidate(), _w.Session.Log);
        double? az = ev.Azimuth;
        if (az == null)
        {
            var loc = KnownLocator(_w.Candidate().Call);
            if (loc != null && loc.Length >= 4 && _s.Station.Locator.Length >= 4)
                az = YaContest.Core.Geo.Locator.Azimuth(_s.Station.Locator, loc[..Math.Min(6, loc.Length)]);
        }
        if (az == null) { _w.Toast("Direzione sconosciuta (serve il locatore)"); return; }
        RotateTo(az.Value + (longPath ? 180 : 0), only);
    }

    /// <summary>Ferma tutti i rotori, o uno solo.</summary>
    public void StopRotor(RotorUnit? only = null)
    {
        if (!HasRotor) { _w.Toast("Nessun rotore configurato"); return; }
        try
        {
            if (only != null) { only.Stop(); _w.Toast("Rotore fermo"); }
            else { _rotors.StopAll(); _w.Toast(_rotors.Units.Count > 1 ? "Rotori fermi" : "Rotore fermo"); }
        }
        catch (Exception ex) { _w.Toast("Rotore: " + ErrorText.Of(ex)); }
        RotorsChanged?.Invoke();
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
