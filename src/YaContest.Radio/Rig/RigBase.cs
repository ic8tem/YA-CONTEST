// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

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
    public bool RadioTx => _s.RadioTx;
    public double ListenKHz => _s.ListenKHz;
    public bool MainDoubt => _s.MainDoubt;
    public int FilterHz => _s.FilterHz;
    /// <summary>Leggere ogni tanto se la radio trasmette (<see cref="RadioTx"/>).</summary>
    public bool ReadTx { get; set; }
    public virtual bool CanSendMorse => false;

    public event Action<IRig>? FrequencyChanged;
    public event Action<IRig>? ModeChanged;
    public event Action<IRig>? FilterChanged;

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
        public bool RadioTx { get; init; }
        public double ListenKHz { get; init; }
        public bool MainDoubt { get; init; }
        public int FilterHz { get; init; }
    }

    protected RigSnapshot State => _s;

    /// <summary>Aggiorna lo stato e solleva gli eventi per ciò che è cambiato.</summary>
    protected void Publish(RigSnapshot n)
    {
        var old = _s;
        // cambiata da qui (comando, scambio MAIN/SUB) e non dalla lettura, che la trasmissione l'ha già chiesta
        if (_txKHz > 0 && !SameBand(old.FreqKHz, n.FreqKHz) && !SameBand(_txKHz, n.FreqKHz)) DoubtTx();
        _s = n;
        if (Math.Abs(old.FreqKHz - n.FreqKHz) > 1e-6 || old.TxFreqKHz != n.TxFreqKHz || old.Split != n.Split || old.RitHz != n.RitHz || old.ListenKHz != n.ListenKHz || old.MainDoubt != n.MainDoubt && n.ListenKHz > 0)
            try { FrequencyChanged?.Invoke(this); } catch { }
        if (old.Mode != n.Mode || old.RawMode != n.RawMode)
            try { ModeChanged?.Invoke(this); } catch { }
        if (old.FilterHz != n.FilterHz)
            try { FilterChanged?.Invoke(this); } catch { }
    }

    int _txPoll, _txErr, _txAsk;
    volatile bool _txReadable = true, _txSure;
    double _txKHz;
    long _txFrom;

    public bool? TxKnown => !ReadTx || !_txReadable || _txKHz <= 0 ? false : _txSure ? true : null;   // prima della prima frequenza letta non c'è niente da aspettare

    /// <summary>A ogni nuovo collegamento si riprova a leggere la trasmissione.</summary>
    protected void TxReadReset() { _txPoll = _txErr = 0; _txKHz = 0; _txReadable = true; _txSure = false; }

    /// <summary>Per quanto tempo la risposta può essere quella di prima (ms): chi ha una memoria che non si può saltare la dichiara.</summary>
    protected virtual int TxStaleMs => 0;
    /// <summary>Attorno a una lettura che dev'essere fresca: salta (true) e rimette (false) la memoria della libreria.</summary>
    protected virtual void TxFresh(bool on) { }

    /// <summary>L'ultima lettura della trasmissione non basta più: ne serve una fatta da adesso in poi.</summary>
    public void DoubtTx() { Volatile.Write(ref _txFrom, Environment.TickCount64 + TxStaleMs); Interlocked.Increment(ref _txAsk); _txSure = false; }

    static bool SameBand(double a, double b) => Band.FromKHz(a)?.Name == Band.FromKHz(b)?.Name;

    /// <summary>
    /// La radio trasmette? Da chiamare a ogni giro: si chiede un giro su due (mezzo secondo), mai mentre trasmette il programma.
    /// Se la radio non lo dice (null) o non risponde tre volte di fila non si chiede più, per non rallentare la frequenza.
    /// Su una banda nuova si chiede subito, nello stesso giro: chi comanda antenne e filtri deve sapere se è in aria adesso.
    /// </summary>
    /// <param name="khz">Frequenza letta in questo giro.</param>
    protected bool PollTx(Func<bool?> read, double khz = 0)
    {
        if (khz > 0) { if (!SameBand(_txKHz, khz)) DoubtTx(); _txKHz = khz; }
        if (!ReadTx || !_txReadable || _s.Ptt) return false;
        bool fresh = !_txSure;
        if (fresh) _txPoll = 1; else if (_txPoll++ % 2 != 0) return _s.RadioTx;
        int ask = Volatile.Read(ref _txAsk); long at = Environment.TickCount64;
        try
        {
            bool? tx;
            if (fresh) TxFresh(true);
            try { tx = read(); } finally { if (fresh) TxFresh(false); }
            if (tx is bool on) { _txErr = 0; _txSure = at >= Volatile.Read(ref _txFrom); if (ask != Volatile.Read(ref _txAsk)) _txSure = false; return on; }
            _txReadable = false;
        }
        catch (Exception ex) when (ex is not ObjectDisposedException)
        {
            _txSure = false;
            if (++_txErr < 3) return _s.RadioTx;
            _txReadable = false; Trace?.Invoke("trasmissione non leggibile dal CAT: " + ex.Message);
        }
        return false;
    }

    public virtual Task<bool> SwapMainSubAsync() => Task.FromResult(false);
    public virtual Task<MainCheck> CheckMainAsync() => Task.FromResult(MainCheck.Same);

    public Task ConnectAsync(CancellationToken ct = default) => StartWorkerAsync(ct);
    public Task DisconnectAsync() => Task.Run(StopWorker);

    // primitive da implementare (chiamate sul thread di lavoro)
    protected abstract void DoSetFreq(double khz);
    protected abstract void DoSetMode(string hamlibMode);
    protected abstract void DoSetFilter(string hamlibMode, int hz);
    /// <summary>Modo e larghezza letti in questo momento; null se la radio non li dà.</summary>
    protected virtual (string Raw, int Hz)? DoGetFilter() => null;
    protected abstract void DoSetPtt(bool on);
    protected abstract void DoSetSplit(bool on, double? txKHz);
    protected abstract void DoSetRit(int hz);
    protected virtual void DoSendMorse(string text) => throw new NotSupportedException("questa radio non invia CW via CAT");
    protected virtual void DoStopMorse() { }
    protected virtual int? DoGetCwPitch() => null;

    public Task SetFreqAsync(double khz)
    {
        if (khz <= 0) return Task.FromException(new ArgumentOutOfRangeException(nameof(khz), "frequenza non valida"));
        return Enqueue(() =>
        {
            try { DoSetFreq(khz); }
            catch
            {
                // rifiutata: la radio è ancora dove dice l'ultima lettura; si ripete, così chi aspettava la frequenza nuova si riallinea
                try { FrequencyChanged?.Invoke(this); } catch { }
                throw;
            }
            Publish(_s with { FreqKHz = khz });
        });
    }

    public Task SetModeAsync(Mode mode) => Enqueue(() =>
    {
        string m = RigModes.ToHamlibName(mode, _s.FreqKHz, ModeOptions);
        DoSetMode(m);
        _commanded = (m, mode);
        Publish(_s with { RawMode = m, Mode = mode });
    });

    /// <summary>Attesa prima di credere alla larghezza letta: Hamlib per un po' ripete quella appena chiesta.</summary>
    public int FilterCheckMs { get; set; } = 1200;
    (string Raw, int Hz, int Asked, DateTime At)? _wantFilter;

    public Task SetFilterAsync(string rawMode, int hz)
    {
        if (hz <= 0) return Task.FromException(new ArgumentOutOfRangeException(nameof(hz), "larghezza del filtro non valida"));
        return Enqueue(() =>
        {
            if (_s.RawMode != rawMode) return;
            DoSetFilter(rawMode, hz);
            _wantFilter = (rawMode, hz, hz, DateTime.UtcNow);
        });
    }

    public Task<T> ExclusiveAsync<T>(Func<T> f) => Enqueue(f);

    public Task<int> ReadFilterAsync(string rawMode) => Enqueue(() => DoGetFilter() is { } f && f.Raw == rawMode ? f.Hz : 0);

    /// <summary>
    /// Da chiamare a ogni lettura del modo: la radio ha solo le sue larghezze e può arrotondare per difetto. Una volta
    /// sola dopo ogni richiesta si controlla, e se il filtro è più stretto del voluto si sale fino alla prima che basta.
    /// </summary>
    protected void CheckFilter(string raw, int readHz)
    {
        if (_wantFilter is not { } w) return;
        if (w.Raw != raw) { _wantFilter = null; return; }
        if ((DateTime.UtcNow - w.At).TotalMilliseconds < FilterCheckMs) return;
        _wantFilter = null;
        if (readHz <= 0 || readHz >= w.Hz || _s.Ptt) return;
        int next = (int)Math.Ceiling(w.Asked * 1.15 / 50) * 50;
        try
        {
            if (next <= w.Hz * 2) { DoSetFilter(raw, next); _wantFilter = (raw, w.Hz, next, DateTime.UtcNow); }
            else DoSetFilter(raw, w.Hz);   // la radio non ne ha di più larghe: resta la più vicina
        }
        catch (Exception ex) { Trace?.Invoke("filtro: " + ex.Message); }
    }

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

    static Task Practice() => Task.FromException(new InvalidOperationException(PracticeLog.NoTx));
    public Task SetPttAsync(bool on) => on && PracticeLog.Active ? Practice() : Enqueue(() => { DoSetPtt(on); Publish(_s with { Ptt = on }); });
    public Task SetSplitAsync(bool on, double? txKHz = null) => Enqueue(() => { DoSetSplit(on, txKHz); Publish(_s with { Split = on, TxFreqKHz = on ? txKHz ?? _s.TxFreqKHz : null }); });
    public Task SetRitAsync(int hz) => Enqueue(() => { DoSetRit(hz); Publish(_s with { RitHz = hz }); });
    public Task SendMorseAsync(string text) => PracticeLog.Active ? Practice() : Enqueue(() => DoSendMorse(text));
    public Task StopMorseAsync() => Enqueue(DoStopMorse);
    public Task<bool> SetKeySpeedAsync(int wpm) => Enqueue(() => { try { return DoSetKeySpeed(wpm); } catch { return false; } });
    /// <summary>Velocità del keyer della radio (livello KEYSPD di Hamlib); false = non accettata.</summary>
    protected virtual bool DoSetKeySpeed(int wpm) => false;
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
    public int FilterHz => 0;
    public event Action<IRig>? FrequencyChanged;
    public event Action<IRig>? ModeChanged;
    public event Action<IRig>? FilterChanged { add { } remove { } }
    public event Action<DeviceStatus, string>? StatusChanged { add { } remove { } }
    public Task ConnectAsync(CancellationToken ct = default) => Task.CompletedTask;
    public Task DisconnectAsync() => Task.CompletedTask;
    public Task SetFreqAsync(double khz) { _khz = khz; FrequencyChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetModeAsync(Mode mode) { _mode = mode; ModeChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetFilterAsync(string rawMode, int hz) => Task.CompletedTask;
    public Task SetPttAsync(bool on) { Ptt = on; return Task.CompletedTask; }
    public Task SetSplitAsync(bool on, double? txKHz = null) { Split = on; TxFreqKHz = on ? txKHz : null; FrequencyChanged?.Invoke(this); return Task.CompletedTask; }
    public Task SetRitAsync(int hz) { RitHz = hz; return Task.CompletedTask; }
    public Task SendMorseAsync(string text) => Task.FromException(new NotSupportedException("nessuna radio collegata"));
    public Task StopMorseAsync() => Task.CompletedTask;
    public Task<int?> GetCwPitchAsync() => Task.FromResult<int?>(null);
    public void Dispose() { }
}
