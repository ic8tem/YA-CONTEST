// YA-CONTEST — GPL-3.0-or-later
// Un'interfaccia unica per gli amplificatori di YaContest.Radio.Amplifier (Italab, ACOM, SPE Expert,
// Elecraft KPA500/KPA1500, FlexRadio PowerGenius XL): stato compatto per la barra, OPER/STBY, reset,
// banda dalla frequenza della radio e stato di trasmissione.
using System.Globalization;
using YaContest.Radio;
using YaContest.Radio.Amplifier;
using YaContest.Radio.Ports;

namespace YaContest.App;

/// <summary>Stato comune di un amplificatore per la barra di stato.</summary>
/// <param name="Phase">Fase dell'accensione/spegnimento da mostrare (es. «RISCALDAMENTO 1:42», «RAFFREDDAMENTO»); vuoto = nessuna.</param>
/// <param name="NoAnswer">L'amplificatore non risponde (forse è spento).</param>
/// <param name="CanPowerOn">Il programma lo può accendere (linee DTR/RTS).</param>
public sealed record AmpView(
    bool Connected, bool? Operate, bool Transmitting, string Band,
    double? ForwardW, double? ReflectedW, double? Swr, double? TemperatureC, string Fault, string Info,
    string Phase = "", bool NoAnswer = false, bool CanPowerOn = false)
{
    public static AmpView Off(string info = "") => new(false, null, false, "", null, null, null, null, "", info);

    public const string NoAnswerText = "Amplificatore non risponde: è acceso?";

    /// <summary>Testo per la barra: «OPER 20m 850 W ROS 1.3 42 °C».</summary>
    public string Compact()
    {
        if (!Connected)
        {
            if (NoAnswer) return "Ampli: non risponde, è acceso?" + (CanPowerOn ? " (clic = accendi)" : "") + (Phase.Length > 0 ? " · " + Phase : "");
            return "Ampli: " + (Info.Length > 0 ? Info : "non collegato") + (Phase.Length > 0 ? " · " + Phase : "");
        }
        var p = new List<string>();
        if (Phase.Length > 0) p.Add(Phase);
        p.Add(Operate == true ? (Transmitting ? "TX" : "OPER") : Operate == false ? "STBY" : "?");
        if (Band.Length > 0) p.Add(Band.EndsWith("m") || Band.EndsWith("cm") ? Band : Band + "m");
        if (ForwardW is double f && !double.IsNaN(f)) p.Add($"{f:0} W");
        if (Swr is double s && !double.IsNaN(s) && s >= 1) p.Add("ROS " + s.ToString("0.0", CultureInfo.InvariantCulture));
        if (TemperatureC is double t && !double.IsNaN(t)) p.Add($"{t:0} °C");
        if (Fault.Length > 0) p.Add("⚠ " + Fault);
        return "Ampli " + string.Join(" · ", p);
    }
}

/// <summary>Adattatore comune.</summary>
public abstract class AmpAdapter : IDisposable, IAmpTarget
{
    /// <summary>La banda la cambia il programma: non con «Banda automatica» tolta, né coi modelli che la scelgono da soli.</summary>
    public virtual bool SwitchesBand => true;
    public virtual bool StandbyConfirmed => View.Operate == false;
    public virtual bool OnBand(double khz) => View.Band.Length > 0 && AmpBandGuard.Norm(View.Band) == (YaContest.Core.Model.Band.FromKHz(khz) is { } b ? AmpBandGuard.Norm(b.Name) : "?");
    public virtual void BandNow(double khz) => FollowKHz(khz);
    /// <summary>La radio trasmette anche senza il programma (pedale, PTT sul microfono): lo dice il CAT.</summary>
    public Func<bool> RadioOnAir { get; set; } = () => false;
    bool IAmpTarget.Connected => View.Connected;
    bool? IAmpTarget.Operate => View.Operate;
    bool IAmpTarget.Transmitting => View.Transmitting;
    string IAmpTarget.Band => View.Band;
    string IAmpTarget.Fault => View.Fault;
    public event Action<AmpView>? Changed;
    public event Action<string>? Alert;
    public AmpView View { get; protected set; } = AmpView.Off("in collegamento…");
    protected void Raise(AmpView v) { View = v; try { Changed?.Invoke(v); } catch { } }
    protected void Warn(string s) { try { Alert?.Invoke(s); } catch { } }
    public abstract Task StartAsync();
    public abstract Task SetOperate(bool on);
    public abstract Task Reset();
    public abstract void FollowKHz(double khz);
    public virtual void SetTransmitting(bool tx) { }
    /// <summary>Il programma sa accendere l'amplificatore (ACOM: impulso su DTR/RTS).</summary>
    public virtual bool CanPowerOn => false;
    public virtual Task PowerOn() => Task.FromException(new NotSupportedException("questo amplificatore non si accende dal programma"));
    /// <summary>«Amplificatore non risponde: è acceso?» (una volta per ogni silenzio): l'interfaccia propone di accenderlo.</summary>
    public event Action? NoAnswer;
    protected void RaiseNoAnswer() { try { NoAnswer?.Invoke(); } catch { } }
    public abstract void Dispose();

    public static readonly Dictionary<string, string> Types = new()
    {
        ["none"] = "nessun amplificatore", ["italab"] = "Italab (Silent Remote Control ITB)", ["acom"] = "ACOM serie S (500S…2020S)",
        ["acom2000a"] = "ACOM 2000A", ["spe"] = "SPE Expert 1.3K / 1.5K / 2K-FA / Taurus", ["kpa500"] = "Elecraft KPA500",
        ["kpa1500"] = "Elecraft KPA1500", ["pgxl"] = "FlexRadio PowerGenius XL (rete)",
    };

    /// <summary>Crea l'adattatore dalle impostazioni; null se nessun amplificatore.</summary>
    public static AmpAdapter? Create(Settings s) => s.AmpType switch
    {
        "italab" => new ItalabAdapter(s),
        "acom" or "acom2000a" => new AcomAdapter(s),
        "spe" or "kpa500" or "kpa1500" or "pgxl" => new GenericAdapter(s),
        _ => null,
    };
}

sealed class ItalabAdapter : AmpAdapter
{
    readonly ItalabAmplifier _a;
    public ItalabAdapter(Settings s)
    {
        _a = new ItalabAmplifier(new ItalabSettings { Port = s.AmpPort, Baud = s.AmpBaud > 0 ? s.AmpBaud : ItalabAmplifier.DefaultBaud, FollowBand = s.AmpFollowBand });
        _a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
        _a.StatusChanged += st => Raise(Map(st));
        _a.ConnectionChanged += (ok, msg) => { if (!ok) Raise(AmpView.Off(msg)); };
        _a.Fault += (ind, on, st) => { if (on) Warn("Ampli Italab: allarme " + ind); };
        _a.BandGivenUp += m => Warn("Ampli Italab: " + m);
    }
    static AmpView Map(ItalabStatus st) => new(st.Connected, st.Operate, st.OnAir, st.BandName, st.ForwardW, st.ReflectedW,
        double.IsNaN(st.Swr) ? null : st.Swr, double.IsNaN(st.TemperatureC) ? null : st.TemperatureC,
        st.HasFault ? string.Join(" ", new[] { st.SwrAlarm ? "ROS" : "", st.PwrAlarm ? "potenza" : "", st.CurrAlarm ? "corrente" : "", st.TempAlarm ? "temperatura" : "", st.ResetIndicator ? "reset" : "" }.Where(x => x.Length > 0)) : "", "");
    public override Task StartAsync() => Task.Run(() => _a.Open());
    public override Task SetOperate(bool on) { _a.Operate(on); return Task.CompletedTask; }
    public override Task Reset() => _a.ResetAsync();
    public override void FollowKHz(double khz) => _a.FollowFrequency(khz);
    public override void BandNow(double khz) => _a.BandNow(khz);
    public override bool OnBand(double khz) => _a.OnBand(khz);
    public override bool SwitchesBand => _a.Settings.FollowBand;
    public override bool StandbyConfirmed => _a.Status is { Operate: false, OperateConfirmed: true };
    public override void SetTransmitting(bool tx) => _a.SetTransmitting(tx);
    public override void Dispose() => _a.Dispose();
}

sealed class AcomAdapter : AmpAdapter
{
    readonly AcomAmplifier _a;
    public AcomAdapter(Settings s)
    {
        _a = new AcomAmplifier(new AcomSettings
        {
            PortName = s.AmpPort, Family = s.AmpType == "acom2000a" ? AcomFamily.Acom2000A : AcomFamily.SolidState, Baud = s.AmpBaud, FollowRigBand = s.AmpFollowBand,
        });
        _a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
        _a.StatusChanged += st => Raise(Map(st, CanPowerOn));
        _a.ConnectionChanged += (dst, msg) => { if (dst != DeviceStatus.Connected) Raise(AmpView.Off(msg)); };
        _a.Fault += f => Warn("Ampli ACOM: " + f.Text);
        _a.NoAnswer += () => { Warn(AmpView.NoAnswerText + (CanPowerOn ? " Clic sullo stato dell'ampli per accenderlo." : "")); RaiseNoAnswer(); };
    }

    /// <summary>Stato ACOM → stato comune, con riscaldamento/raffreddamento come fase.</summary>
    internal static AmpView Map(AcomStatus st, bool canPowerOn)
    {
        string phase = "";
        if (st.WarmingUp) phase = st.WarmupRemainingS is > 0 and var l ? $"RISCALDAMENTO {l / 60}:{l % 60:00}" : "RISCALDAMENTO: attesa alta tensione";
        else if (st.Cooling) phase = "RAFFREDDAMENTO" + (st.CoolingElapsedS is int c ? $" {c / 60}:{c % 60:00}" : "");
        else if (st.OperateLocked && st.Responding) phase = "HV non confermata";
        return new AmpView(st.Responding, st.IsOperate, st.IsTransmitting, st.BandName, st.ForwardW, st.ReflectedW, st.Swr, st.TemperatureC, st.Alarm?.Text ?? "", "",
            phase, st.NoAnswer, canPowerOn);
    }

    public override bool CanPowerOn => _a.Settings.PowerOnLines != AcomPowerLines.None;
    public override Task PowerOn() => _a.PowerOnAsync();
    public override Task StartAsync() => _a.StartAsync();
    public override Task SetOperate(bool on) => on ? _a.OperateAsync() : _a.StandbyAsync();
    public override Task Reset() => _a.ResetErrorsAsync();
    volatile bool _tx;
    /// <summary>Anche il PTT del programma conta: niente frequenze nuove all'ACOM mentre si trasmette.</summary>
    public override void SetTransmitting(bool tx) => _tx = tx;
    public override void FollowKHz(double khz) { if (!_tx) _a.SetRigFrequencyKhz(khz); }   // quella persa qui la rimanda il guardiano (AmpBandGuard)
    public override bool SwitchesBand => _a.Settings.FollowRigBand && _a.Settings.Family != AcomFamily.Acom2000A;   // il 2000A sente la radiofrequenza
    public override void Dispose() => _a.Dispose();
}

/// <summary>SPE, KPA500, KPA1500, PGXL: stessa forma (Current, Operate/Standby, SetBandKhz, ResetFault).</summary>
sealed class GenericAdapter : AmpAdapter
{
    readonly IDisposable _amp;
    readonly Func<Task> _open, _operate, _standby, _reset;
    readonly Func<double, Task> _band;
    readonly AmpBandFollow _bands;
    readonly Func<double, bool>? _onBand;
    readonly bool _follow;
    volatile bool _tx;
    /// <summary>L'Expert, per il suo pannello; null con gli altri modelli.</summary>
    public SpeExpertAmplifier? Spe { get; }

    public GenericAdapter(Settings s)
    {
        _follow = s.AmpFollowBand;
        SerialSettings? Ser(int def) => new(s.AmpBaud > 0 ? s.AmpBaud : def);
        bool tcp = s.AmpHost.Trim().Length > 0;
        switch (s.AmpType)
        {
            case "spe":
            {
                var a = tcp ? SpeExpertAmplifier.OverTcp(s.AmpHost, s.AmpTcpPort) : SpeExpertAmplifier.OverSerial(s.AmpPort, Ser(115200));
                a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
                a.StatusChanged += st => Raise(new AmpView(true, st.Operate, st.Transmitting, st.Band, st.ForwardW, st.ReflectedW, st.Swr, st.TemperatureC, st.Fault, ""));
                a.ConnectionChanged += (d, m) => { if (d != DeviceStatus.Connected) Raise(AmpView.Off(m)); };
                a.Fault += f => Warn("Ampli SPE: " + f);
                _amp = Spe = a; _open = () => a.OpenAsync(); _operate = a.Operate; _standby = a.Standby; _reset = a.ResetFault; _band = a.SetBandKhz;
                break;
            }
            case "kpa500":
            {
                var a = tcp ? ElecraftKpa500Amplifier.OverTcp(s.AmpHost, s.AmpTcpPort) : ElecraftKpa500Amplifier.OverSerial(s.AmpPort, Ser(38400));
                a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
                a.StatusChanged += st => Raise(new AmpView(true, st.Operate, st.Transmitting, st.Band, st.ForwardW, st.ReflectedW, st.Swr, st.TemperatureC, st.Fault, ""));
                a.ConnectionChanged += (d, m) => { if (d != DeviceStatus.Connected) Raise(AmpView.Off(m)); };
                a.Fault += f => Warn("Ampli KPA500: " + f);
                _amp = a; _open = () => a.OpenAsync(); _operate = a.Operate; _standby = a.Standby; _reset = a.ResetFault; _band = a.SetBandKhz;
                break;
            }
            case "kpa1500":
            {
                var a = tcp ? ElecraftKpa1500Amplifier.OverTcp(s.AmpHost, s.AmpTcpPort > 0 ? s.AmpTcpPort : ElecraftKpa1500Amplifier.DefaultTcpPort)
                            : ElecraftKpa1500Amplifier.OverSerial(s.AmpPort, Ser(38400));
                a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
                a.StatusChanged += st => Raise(new AmpView(true, st.Operate, st.Transmitting, st.Band, st.ForwardW, st.ReflectedW, st.Swr, st.TemperatureC, st.Fault, ""));
                a.ConnectionChanged += (d, m) => { if (d != DeviceStatus.Connected) Raise(AmpView.Off(m)); };
                a.Fault += f => Warn("Ampli KPA1500: " + f);
                _amp = a; _open = () => a.OpenAsync(); _operate = a.Operate; _standby = a.Standby; _reset = a.ResetFault; _band = a.SetBandKhz;
                break;
            }
            default:
            {
                var a = PowerGeniusAmplifier.OverTcp(s.AmpHost, s.AmpTcpPort > 0 ? s.AmpTcpPort : PowerGeniusAmplifier.DefaultTcpPort);
                a.Trace = Diagnostics.Tap(LogTopic.Radio, "Ampli " + s.AmpType);
                a.StatusChanged += st => Raise(new AmpView(true, st.Operate, st.Transmitting, st.Band, st.ForwardW, st.ReflectedW, st.Swr, st.TemperatureC, st.Fault, ""));
                a.ConnectionChanged += (d, m) => { if (d != DeviceStatus.Connected) Raise(AmpView.Off(m)); };
                a.Fault += f => Warn("Ampli PowerGenius: " + f);
                _amp = a; _open = () => a.OpenAsync(); _operate = a.Operate; _standby = a.Standby; _reset = a.ResetFault; _band = a.SetBandKhz;
                // due ingressi, una banda ciascuno: basta che uno sia su quella giusta; se non dice la banda non si può giudicare
                _onBand = k => a.Current is { } c && (c.BandA.Length + c.BandB.Length == 0 || YaContest.Core.Model.Band.FromKHz(k)?.Name is { } n && (c.BandA == n || c.BandB == n));
                break;
            }
        }
        _bands = new AmpBandFollow(_band, m => Warn("Ampli: " + m));
    }

    public override Task StartAsync() => _open();
    public override Task SetOperate(bool on) => on ? _operate() : _standby();
    public override Task Reset() => _reset();
    /// <summary>Anche il PTT del programma conta come trasmissione (non solo lo stato letto dall'amplificatore).</summary>
    public override void SetTransmitting(bool tx) => _tx = tx;

    bool MayChange => _follow && !_tx && !View.Transmitting;
    public override void FollowKHz(double khz) { if (MayChange) _bands.Go(khz); }
    public override void BandNow(double khz) { if (MayChange) _bands.Go(khz, again: true); }
    public override bool SwitchesBand => _follow && _onBand == null;
    public override bool OnBand(double khz) => _onBand?.Invoke(khz) ?? (base.OnBand(khz) && !_bands.GoingElsewhere(YaContest.Core.Model.Band.FromKHz(khz)?.Name ?? ""));
    public override void Dispose() => _amp.Dispose();
}
