// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;

namespace YaContest.Radio.Rig;

/// <summary>Base delle radio con lettura periodica (~250 ms) su un thread in sottofondo e ricollegamento automatico.</summary>
public abstract class RigBase : DeviceWorker, IRig
{
    protected RigBase(string name) : base(name) { }

    public abstract string Name { get; }
    public RigModeOptions ModeOptions { get; set; } = new();

    volatile RigSnapshot _s = new();
    public double FreqKHz => _s.FreqKHz;
    public double? TxFreqKHz => _s.TxFreqKHz;
    public Mode Mode => _s.Mode;
    public string RawMode => _s.RawMode;
    public bool Split => _s.Split;
    public int RitHz => _s.RitHz;
    public bool Ptt => _s.Ptt;
    public virtual bool CanSendMorse => false;

    public event Action<IRig>? FrequencyChanged;
    public event Action<IRig>? ModeChanged;

    /// <summary>Stato letto dalla radio (immutabile, sostituito in blocco).</summary>
    protected sealed record RigSnapshot
    {
        public double FreqKHz { get; init; }
        public double? TxFreqKHz { get; init; }
        public Mode Mode { get; init; } = Mode.SSB;
        public string RawMode { get; init; } = "";
        public bool Split { get; init; }
        public int RitHz { get; init; }
        public bool Ptt { get; init; }
    }

    protected RigSnapshot State => _s;

    /// <summary>Aggiorna lo stato e solleva gli eventi per ciò che è cambiato.</summary>
    protected void Publish(RigSnapshot n)
    {
        var old = _s; _s = n;
        if (Math.Abs(old.FreqKHz - n.FreqKHz) > 1e-6 || old.TxFreqKHz != n.TxFreqKHz || old.Split != n.Split || old.RitHz != n.RitHz)
            try { FrequencyChanged?.Invoke(this); } catch { }
        if (old.Mode != n.Mode || old.RawMode != n.RawMode)
            try { ModeChanged?.Invoke(this); } catch { }
    }

    public Task ConnectAsync(CancellationToken ct = default) => StartWorkerAsync(ct);
    public Task DisconnectAsync() => Task.Run(StopWorker);

    // primitive da implementare (chiamate sul thread di lavoro)
    protected abstract void DoSetFreq(double khz);
    protected abstract void DoSetMode(string hamlibMode);
    protected abstract void DoSetPtt(bool on);
    protected abstract void DoSetSplit(bool on, double? txKHz);
    protected abstract void DoSetRit(int hz);
    protected virtual void DoSendMorse(string text) => throw new NotSupportedException("questa radio non invia CW via CAT");
    protected virtual void DoStopMorse() { }
    protected virtual int? DoGetCwPitch() => null;

    public Task SetFreqAsync(double khz)
    {
        if (khz <= 0) return Task.FromException(new ArgumentOutOfRangeException(nameof(khz), "frequenza non valida"));
        return Enqueue(() => { DoSetFreq(khz); Publish(_s with { FreqKHz = khz }); });
    }

    public Task SetModeAsync(Mode mode) => Enqueue(() =>
    {
        string m = RigModes.ToHamlibName(mode, _s.FreqKHz, ModeOptions);
        DoSetMode(m);
        _commanded = (m, mode);
        Publish(_s with { RawMode = m, Mode = mode });
    });

    (string Raw, Mode Mode)? _commanded;
    /// <summary>
    /// Modo del log per un modo letto dalla radio: se la radio è ancora nel modo impostato da noi si tiene il modo
    /// chiesto (PKTUSB può essere FT8, FT4 o PSK), altrimenti si traduce.
    /// </summary>
    protected Mode MapReadMode(string raw)
    {
        var c = _commanded;
        if (c.HasValue && c.Value.Raw == raw) return c.Value.Mode;
        _commanded = null;
        return RigModes.FromHamlibName(raw, ModeOptions);
    }

    public Task SetPttAsync(bool on) => Enqueue(() => { DoSetPtt(on); Publish(_s with { Ptt = on }); });
    public Task SetSplitAsync(bool on, double? txKHz = null) => Enqueue(() => { DoSetSplit(on, txKHz); Publish(_s with { Split = on, TxFreqKHz = on ? txKHz ?? _s.TxFreqKHz : null }); });
    public Task SetRitAsync(int hz) => Enqueue(() => { DoSetRit(hz); Publish(_s with { RitHz = hz }); });
    public Task SendMorseAsync(string text) => Enqueue(() => DoSendMorse(text));
    public Task StopMorseAsync() => Enqueue(DoStopMorse);
    public Task<int?> GetCwPitchAsync() => Enqueue(() => { try { return DoGetCwPitch(); } catch { return (int?)null; } });
}

/// <summary>Nessuna radio collegata: la frequenza la scrive l'operatore.</summary>
public sealed class NoRig : IRig
{
    double _khz = 14000;
    Mode _mode = Mode.CW;
    public string Name => "nessuna radio (frequenza manuale)";
    public DeviceStatus Status => DeviceStatus.Connected;
    public string LastError => "";
    public double FreqKHz => _khz;
    public double? TxFreqKHz { get; private set; }
    public Mode Mode => _mode;
    public string RawMode => "";
    public bool Split { get; private set; }
    public int RitHz { get; private set; }
    public bool Ptt { get; private set; }
    public bool CanSendMorse => false;
    public event Action<IRig>? FrequencyChanged;
    public event Action<IRig>? ModeChanged;
    public event Action<DeviceStatus, string>? StatusChanged { add { } remove { } }
    public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task DisconnectAsync() => Task.CompletedTask;
    public Task SetFreqAsync(double khz) { _khz = khz; FrequencyChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetModeAsync(Mode mode) { _mode = mode; ModeChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetPttAsync(bool on) { Ptt = on; return Task.CompletedTask; }
    public Task SetSplitAsync(bool on, double? txKHz = null) { Split = on; TxFreqKHz = on ? txKHz : null; FrequencyChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetRitAsync(int hz) { RitHz = hz; return Task.CompletedTask; }
    public Task SendMorseAsync(string text) => Task.FromException(new NotSupportedException("nessuna radio collegata"));
    public Task StopMorseAsync() => Task.CompletedTask;
    public Task<int?> GetCwPitchAsync() => Task.FromResult<int?>(null);
    public void Dispose() { }
}
