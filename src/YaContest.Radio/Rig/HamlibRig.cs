// YA-CONTEST — GPL-3.0-or-later
// Radio controllata con la libreria Hamlib. Due modi di collegamento:
//  · porta condivisa (consigliato, obbligatorio se PTT/CW/FSK usano DTR/RTS della stessa porta, es. IC-7300 via USB):
//    YA-CONTEST apre la porta (SharedPort) e Hamlib vi accede dal ponte TCP locale HamlibBridge ("127.0.0.1:porta");
//  · percorso diretto: Hamlib apre da sé la porta o un indirizzo di rete ("COM5", "/dev/ttyUSB0", "192.168.1.20:50001").
using System.Globalization;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Rig;

public enum HamlibPttType { Rig, None }

public sealed class HamlibRigOptions
{
    /// <summary>Numero del modello Hamlib (es. 3073 = IC-7300, 1 = finta radio di prova).</summary>
    public int Model { get; set; } = 1;
    /// <summary>Nome della radio da mostrare (marca e modello); vuoto = «Hamlib numero».</summary>
    public string DisplayName { get; set; } = "";
    /// <summary>Porta condivisa già aperta da YA-CONTEST (con il ponte). Se presente, <see cref="Pathname"/> è ignorato.</summary>
    public SharedPort? SharedPort { get; set; }
    /// <summary>Percorso diretto per Hamlib quando non si usa la porta condivisa.</summary>
    public string Pathname { get; set; } = "";
    /// <summary>Velocità della porta (solo percorso diretto seriale; con la porta condivisa la decide SharedPort).</summary>
    public int Baud { get; set; }
    /// <summary>PTT in Hamlib: RIG (comando CAT) o NONE. Mai DTR/RTS: le linee sono di YA-CONTEST.</summary>
    public HamlibPttType PttType { get; set; } = HamlibPttType.Rig;
    /// <summary>Indirizzo CI-V (Icom), es. "0x94"; vuoto = quello di serie del modello.</summary>
    public string CivAddress { get; set; } = "";
    /// <summary>Altri parametri Hamlib (nome=valore), es. "timeout"="1000", "retry"="2".</summary>
    public Dictionary<string, string> ExtraConf { get; set; } = new();
    /// <summary>Leggere anche split e RIT a ogni giro (più traffico sul CAT).</summary>
    public bool PollSplitAndRit { get; set; } = true;
    /// <summary>Leggere se la radio trasmette anche quando il PTT non lo comanda il CAT (pedale, VOX, DTR/RTS).</summary>
    public bool ReadTx { get; set; }
    /// <summary>Radio con MAIN e SUB (IC-9700): frequenza e modo sono sempre quelli del MAIN, il SUB si dà a parte.</summary>
    public bool FollowMain { get; set; }
    /// <summary>VFO di trasmissione per lo split.</summary>
    public uint TxVfo { get; set; } = HamlibNative.RIG_VFO_B;
}

public sealed class HamlibRig : RigBase
{
    readonly HamlibRigOptions _o;
    HamlibNative.RigHandle? _h;
    HamlibBridge? _bridge;
    int _pollCount;
    bool _splitReadable = true, _ritReadable = true;

    public HamlibRig(HamlibRigOptions o) : base(o.DisplayName.Length > 0 ? o.DisplayName : "Hamlib " + o.Model) { _o = o; ReadTx = o.ReadTx; _ms = o.FollowMain ? new MainSubTracker() : null; }

    /// <summary>Modelli Hamlib con MAIN e SUB su bande diverse, TX sempre dal MAIN: l'IC-9700.</summary>
    public static bool HasMainSub(int model) => model == 3081;
    MainSubTracker? _ms;
    /// <summary>Quando un giro di letture ha visto per l'ultima volta la banda certa (TickCount64, 0 = no): letto anche dal thread di chi chiede.</summary>
    long _mainSeen;
    const int MainFreshMs = 400;   // un giro di letture parte ogni 250 ms
    bool _sat;      // modo satellite: MAIN e SUB lavorano in coppia, Hamlib non lo dà come split
    long _msHold;   // dopo uno scambio Hamlib può ripetere per mezzo secondo la frequenza di prima

    public override string Name => (_o.DisplayName.Length > 0 ? _o.DisplayName : $"Hamlib {_o.Model}") + (_o.SharedPort != null ? " su " + _o.SharedPort.Name : _o.Pathname != "" ? " su " + _o.Pathname : "");
    public override bool CanSendMorse => HamlibNative.IsLoaded && HamlibNative.CanSendMorse;
    /// <summary>Il ponte in uso (null con il percorso diretto).</summary>
    public HamlibBridge? Bridge => _bridge;

    /// <summary>Parametri passati a rig_set_conf (per la diagnosi e le prove).</summary>
    public List<KeyValuePair<string, string>> BuildConf(string pathname)
    {
        var conf = new List<KeyValuePair<string, string>> { new("rig_pathname", pathname) };
        bool network = pathname.Contains(':') && !pathname.StartsWith("/", StringComparison.Ordinal);
        if (_o.SharedPort == null && _o.Baud > 0 && !network)
            conf.Add(new("serial_speed", _o.Baud.ToString(CultureInfo.InvariantCulture)));
        conf.Add(new("ptt_type", _o.PttType == HamlibPttType.Rig || _o.ReadTx ? "RIG" : "None"));   // con «None» Hamlib non legge nemmeno la trasmissione
        if (!string.IsNullOrWhiteSpace(_o.CivAddress)) conf.Add(new("civaddr", _o.CivAddress.Trim()));
        if (_ms != null) conf.Add(new("cache_timeout", "0"));   // mezzo secondo di frequenza vecchia e il modo del SUB sembrerebbe quello del MAIN
        foreach (var kv in _o.ExtraConf)
        {
            // le linee DTR/RTS restano a YA-CONTEST quando la porta è condivisa
            if (_o.SharedPort != null && kv.Key.Equals("ptt_type", StringComparison.OrdinalIgnoreCase) && kv.Value.Trim().ToUpperInvariant() is "DTR" or "RTS")
                throw new InvalidOperationException("con la porta condivisa il PTT di Hamlib deve essere RIG o NONE: DTR e RTS li comanda YA-CONTEST");
            conf.Add(kv);
        }
        return conf;
    }

    protected override void DoConnect()
    {
        if (!HamlibNative.Load()) throw new IOException(HamlibNative.Error);
        if (_ms != null && !HamlibNative.SelectsMainSub) _ms = null;   // Hamlib vecchia: si segue il ricevitore scelto, come le altre radio
        string path;
        if (_o.SharedPort != null)
        {
            if (!_o.SharedPort.IsOpen) _o.SharedPort.Open();
            _bridge = new HamlibBridge(_o.SharedPort) { Trace = Trace };
            _bridge.Start();
            path = _bridge.HamlibPathname;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(_o.Pathname) && _o.Model > 6) throw new InvalidOperationException("porta della radio non indicata");
            path = _o.Pathname;
        }
        _h = new HamlibNative.RigHandle(_o.Model, BuildConf(path));
        _splitReadable = _ritReadable = true; TxReadReset(); _ms?.Reset(); _msHold = 0; Volatile.Write(ref _mainSeen, 0); _sat = _ms != null && _h.GetFunc("SATMODE") == true;
        DoPoll();
    }

    protected override void DoDisconnect()
    {
        try { _h?.Dispose(); } catch { }
        _h = null;
        try { _bridge?.Dispose(); } catch { }
        _bridge = null;
    }

    HamlibNative.RigHandle H => _h ?? throw new IOException("radio non collegata");

    // Hamlib per mezzo secondo ridà la risposta di prima
    protected override int TxStaleMs => HamlibNative.CanSkipCache ? 0 : 600;
    protected override void TxFresh(bool on) { if (on) _h?.NoCache(); else if (_ms == null) _h?.UsualCache(); }

    protected override void DoPoll()
    {
        var h = H;
        if (_ms != null) h.NoCache();
        double hz = h.GetFreqHz();
        bool txNow = PollTx(() => { try { return h.GetPtt(); } catch (HamlibException ex) when (ex.IsNotSupported) { return null; } }, hz / 1000.0);
        // in split e in modo satellite MAIN e SUB lavorano in coppia: tutto come le altre radio
        if (_ms != null && (State.Split || _sat)) _ms.Reset();
        else if (_ms != null && Environment.TickCount64 < _msHold && !MainSubTracker.SameBand(hz / 1000.0, _ms.SelectedKHz)) { Publish(State with { RadioTx = txNow }); return; }
        else if (_ms != null && !SeeMain(hz / 1000.0))
        {
            // scelto il SUB: modo, filtro e RIT letti adesso sarebbero i suoi
            if (_o.PollSplitAndRit && _pollCount++ % 4 == 0)
            {
                if (h.GetFunc("SATMODE") == true) { _sat = true; return; }   // dal prossimo giro si legge come le altre radio
                if (_splitReadable && h.GetSplit() == true) { _ms.Reset(); Publish(State with { Split = true, TxFreqKHz = h.GetSplitFreqHz() / 1000.0, ListenKHz = 0, MainDoubt = false }); return; }
            }
            Publish(State with { ListenKHz = hz / 1000.0, MainDoubt = !_ms.Sure, RadioTx = txNow });
            return;
        }
        string raw = State.RawMode; Core.Model.Mode mode = State.Mode; int width = State.FilterHz;
        try
        {
            var (m, w) = h.GetMode(); var name = RigModes.HamlibName(m);
            // modo cambiato: se intanto è stato scelto l'altro ricevitore è il suo, e al prossimo giro si vede
            if (_ms != null && !_sat && !State.Split && name != raw && raw.Length > 0 && !MainSubTracker.SameBand(h.GetFreqHz() / 1000.0, hz / 1000.0)) return;
            raw = name; mode = MapReadMode(raw); width = w is > 0 and < 100_000 ? (int)w : 0; CheckFilter(raw, width);
        }
        catch (HamlibException ex) when (ex.IsNotSupported) { }
        bool split = State.Split; double? tx = State.TxFreqKHz; int rit = State.RitHz;
        // split e RIT un giro su quattro: cambiano di rado e su CI-V ogni lettura costa
        if (_o.PollSplitAndRit && _pollCount++ % 4 == 0)
        {
            if (_splitReadable)
            {
                var s = h.GetSplit();
                if (s == null) _splitReadable = false;
                else
                {
                    split = s.Value;
                    tx = split ? h.GetSplitFreqHz() / 1000.0 : null;
                }
            }
            if (_ms != null) _sat = h.GetFunc("SATMODE") == true;
            if (_ritReadable) { var r = h.GetRitHz(); if (r == null) _ritReadable = false; else rit = r.Value; }
        }
        Publish(State with { FreqKHz = hz / 1000.0, RawMode = raw, Mode = mode, Split = split, TxFreqKHz = tx, RitHz = rit, FilterHz = width, RadioTx = txNow, ListenKHz = 0, MainDoubt = _ms is { Sure: false } && !split && !_sat });
    }

    /// <summary>I comandi del programma valgono per il MAIN: se sulla radio è scelto il SUB, prima si torna lì.</summary>
    void ToMain()
    {
        if (_ms is not { } m || State.Split || _sat || m is { OnSub: false, Sure: true }) return;
        H.SetVfo(HamlibNative.RIG_VFO_MAIN);
        m.SetMain(H.GetFreqHz() / 1000.0); _msHold = Environment.TickCount64 + 700;
        Publish(State with { FreqKHz = m.MainKHz, ListenKHz = 0, MainDoubt = false });
    }

    bool SeeMain(double khz) { bool main = _ms!.Read(khz); Volatile.Write(ref _mainSeen, _ms.Sure ? Environment.TickCount64 : 0); return main; }

    /// <summary>Se l'ultimo giro ha appena visto la banda certa si risponde subito: in coda si aspetterebbe il giro in corso, e il messaggio partirebbe in ritardo.</summary>
    public override Task<MainCheck> CheckMainAsync() =>
        _ms == null || !State.MainDoubt && Environment.TickCount64 - Volatile.Read(ref _mainSeen) < MainFreshMs ? Task.FromResult(MainCheck.Same) : Enqueue(() => CheckMain(fresh: true));

    /// <summary>
    /// Dov'è davvero il MAIN. Hamlib non sa dire quale ricevitore è scelto sull'IC-9700 («Can get VFO: N»), solo sceglierlo: si passa un attimo al MAIN, si
    /// legge, e se era scelto il SUB si torna lì. Mai in trasmissione, e mai da solo: solo prima di trasmettere, di registrare o di un comando dell'operatore.
    /// </summary>
    /// <param name="fresh">Se è già certa basta una lettura: la banda può essere cambiata dopo l'ultimo giro.</param>
    MainCheck CheckMain(bool fresh = false)
    {
        if (_ms is not { } m || State.Split || _sat || m.Sure && (!fresh || State.Ptt)) return MainCheck.Same;
        var h = H; h.NoCache();
        if (m.Sure && MainSubTracker.SameBand(h.GetFreqHz() / 1000.0, m.SelectedKHz)) return MainCheck.Same;
        if (State.Ptt) return MainCheck.OnAir;
        try { if (h.GetPtt()) return MainCheck.OnAir; } catch (HamlibException ex) when (ex.IsNotSupported) { }
        double was = m.MainKHz, selected = h.GetFreqHz() / 1000.0;
        h.SetVfo(HamlibNative.RIG_VFO_MAIN);
        double main = h.GetFreqHz() / 1000.0;
        m.Verified(main, selected);
        bool moved = !MainSubTracker.SameBand(main, was);
        var n = State with { FreqKHz = main, ListenKHz = m.OnSub ? selected : 0, MainDoubt = false };
        if (moved)   // del ricevitore di prima si era letto anche il modo
            try { var (mode, w) = h.GetMode(); var raw = RigModes.HamlibName(mode); n = n with { RawMode = raw, Mode = MapReadMode(raw), FilterHz = w is > 0 and < 100_000 ? (int)w : 0 }; }
            catch (HamlibException ex) when (ex.IsNotSupported) { }
        if (m.OnSub) h.SetVfo(HamlibNative.RIG_VFO_SUB);
        _msHold = Environment.TickCount64 + 700;
        Publish(n);
        return moved ? MainCheck.Moved : MainCheck.Same;
    }

    public override Task<bool> SwapMainSubAsync() => _ms == null ? Task.FromResult(false) : Enqueue(() => { bool done = Swap(); DoPoll(); return done; });

    bool Swap()
    {
        if (_ms is not { OnSub: true } m || State.Split || _sat) return false;
        double sub = m.SubKHz;
        H.SetVfo(HamlibNative.RIG_VFO_MAIN);
        double main = H.GetFreqHz() / 1000.0;
        if (MainSubTracker.SameBand(main, sub)) { m.SetMain(main); Publish(State with { MainDoubt = false }); return false; }   // era il MAIN ad aver cambiato banda sul pannello
        m.SetMain(main);
        H.ExchangeVfos();
        m.Swapped(); _msHold = Environment.TickCount64 + 700;
        Publish(State with { FreqKHz = m.MainKHz, ListenKHz = 0, MainDoubt = false });
        return true;
    }

    protected override void OnCommandError(Exception ex)
    {
        if (ex is HamlibException he && he.IsCommunication) RequestReconnect(ex.Message);
    }

    protected override void DoSetFreq(double khz)
    {
        CheckMain();   // se in dubbio: prima si sa qual è il SUB
        // la banda chiesta è quella dove sta il SUB: la radio non la accetta sul MAIN, si scambiano
        if (_ms is { OnSub: true } s && MainSubTracker.SameBand(khz, s.SubKHz)) Swap(); else ToMain();
        H.SetFreqHz(Math.Round(khz * 1000.0));
        if (_ms != null && !State.Split && !_sat) { _ms.SetMain(khz); _msHold = Environment.TickCount64 + 700; Volatile.Write(ref _mainSeen, 0); }
    }
    protected override void DoSetMode(string m) { ToMain(); H.SetMode(RigModes.HamlibBits(m)); }
    protected override void DoSetFilter(string m, int hz) { if (_ms?.OnSub != true) H.SetMode(RigModes.HamlibBits(m), hz); }   // il filtro del SUB non si tocca
    protected override (string Raw, int Hz)? DoGetFilter()
    {
        if (_ms?.OnSub == true) return null;
        try { var (m, w) = H.GetMode(); return (RigModes.HamlibName(m), w is > 0 and < 100_000 ? (int)w : 0); }
        catch (HamlibException ex) when (ex.IsNotSupported) { return null; }
    }
    protected override void DoSetPtt(bool on)
    {
        if (_o.PttType == HamlibPttType.None) throw new InvalidOperationException("il PTT della radio non è comandato dal CAT");
        // si va in aria dal MAIN: se non è certo dov'è, o non è dove credono log e amplificatore, non da qui
        if (on && CheckMain() != MainCheck.Same) throw new InvalidOperationException("il MAIN della radio non è sulla banda del log");
        H.SetPtt(on);
    }
    protected override void DoSetSplit(bool on, double? txKHz)
    {
        ToMain();
        // prima lo split (sceglie il VFO di trasmissione), poi la sua frequenza
        H.SetSplit(on, HamlibNative.RIG_VFO_CURR, _o.TxVfo);
        if (on && txKHz.HasValue) H.SetSplitFreqHz(Math.Round(txKHz.Value * 1000.0));
    }
    protected override void DoSetRit(int hz) { ToMain(); H.SetRitHz(hz); }
    protected override void DoSendMorse(string text) => H.SendMorse(text);
    protected override void DoStopMorse() => H.StopMorse();
    protected override bool DoSetKeySpeed(int wpm) => H.SetLevelInt(HamlibNative.RIG_LEVEL_KEYSPD, wpm);
    protected override int? DoGetCwPitch() => H.GetLevelInt(HamlibNative.RIG_LEVEL_CWPITCH);
}
