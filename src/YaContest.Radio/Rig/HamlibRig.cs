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

    public HamlibRig(HamlibRigOptions o) : base(o.DisplayName.Length > 0 ? o.DisplayName : "Hamlib " + o.Model) { _o = o; }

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
        conf.Add(new("ptt_type", _o.PttType == HamlibPttType.Rig ? "RIG" : "None"));
        if (!string.IsNullOrWhiteSpace(_o.CivAddress)) conf.Add(new("civaddr", _o.CivAddress.Trim()));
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
        _splitReadable = _ritReadable = true;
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

    protected override void DoPoll()
    {
        var h = H;
        double hz = h.GetFreqHz();
        string raw = State.RawMode; Core.Model.Mode mode = State.Mode; int width = State.FilterHz;
        try { var (m, w) = h.GetMode(); raw = RigModes.HamlibName(m); mode = MapReadMode(raw); width = w is > 0 and < 100_000 ? (int)w : 0; CheckFilter(raw, width); }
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
            if (_ritReadable) { var r = h.GetRitHz(); if (r == null) _ritReadable = false; else rit = r.Value; }
        }
        Publish(State with { FreqKHz = hz / 1000.0, RawMode = raw, Mode = mode, Split = split, TxFreqKHz = tx, RitHz = rit, FilterHz = width });
    }

    protected override void OnCommandError(Exception ex)
    {
        if (ex is HamlibException he && he.IsCommunication) RequestReconnect(ex.Message);
    }

    protected override void DoSetFreq(double khz) => H.SetFreqHz(Math.Round(khz * 1000.0));
    protected override void DoSetMode(string m) => H.SetMode(RigModes.HamlibBits(m));
    protected override void DoSetFilter(string m, int hz) => H.SetMode(RigModes.HamlibBits(m), hz);
    protected override (string Raw, int Hz)? DoGetFilter()
    {
        try { var (m, w) = H.GetMode(); return (RigModes.HamlibName(m), w is > 0 and < 100_000 ? (int)w : 0); }
        catch (HamlibException ex) when (ex.IsNotSupported) { return null; }
    }
    protected override void DoSetPtt(bool on) => H.SetPtt(on);
    protected override void DoSetSplit(bool on, double? txKHz)
    {
        // prima lo split (sceglie il VFO di trasmissione), poi la sua frequenza
        H.SetSplit(on, HamlibNative.RIG_VFO_CURR, _o.TxVfo);
        if (on && txKHz.HasValue) H.SetSplitFreqHz(Math.Round(txKHz.Value * 1000.0));
    }
    protected override void DoSetRit(int hz) => H.SetRitHz(hz);
    protected override void DoSendMorse(string text) => H.SendMorse(text);
    protected override void DoStopMorse() => H.StopMorse();
    protected override bool DoSetKeySpeed(int wpm) => H.SetLevelInt(HamlibNative.RIG_LEVEL_KEYSPD, wpm);
    protected override int? DoGetCwPitch() => H.GetLevelInt(HamlibNative.RIG_LEVEL_CWPITCH);
}
