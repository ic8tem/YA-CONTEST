// YA-CONTEST — GPL-3.0-or-later
// La radio della stazione vista attraverso il server IP-TRX-CTRL: IRig (frequenza, modo, split, PTT, CW come testo)
// alimentato dalla telemetria del server, ICwKeyer per macro e testo digitato, ILanAudio per decodificatori, messaggi
// vocali e AFSK (l'audio in cuffia e il microfono li collega AppServices).
using System.Diagnostics;
using YaContest.Core.Model;
using YaContest.Radio.Keying;
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.IpTrx;

public sealed class IpTrxRig : IRig
{
    readonly IpTrxClient _c;
    volatile Snapshot _st = new(0, null, Mode.SSB, "", false, false);
    (string Raw, Mode Mode)? _commanded;
    DeviceStatus _status = DeviceStatus.Disconnected;

    sealed record Snapshot(double FreqKHz, double? TxKHz, Mode Mode, string Raw, bool Split, bool Ptt);

    public IpTrxRig(IpTrxClient client)
    {
        _c = client;
        _c.TelemetryReceived += OnTelemetry;
        _c.StateChanged += OnState;
    }

    public IpTrxClient Client => _c;
    public RigModeOptions ModeOptions { get; set; } = new();
    /// <summary>Velocità CW mandata con il testo (la imposta il keyer di YA-CONTEST).</summary>
    public int CwWpm { get; set; } = 28;

    public string Name => "IP-TRX-CTRL " + (_c.Telemetry.RigName.Length > 0 ? _c.Telemetry.RigName : _c.Settings.Host);
    public DeviceStatus Status => _status;
    public string LastError => _c.State is IpTrxState.Error or IpTrxState.Busy ? _c.Status : "";
    public double FreqKHz => _st.FreqKHz;
    public double? TxFreqKHz => _st.TxKHz;
    public Mode Mode => _st.Mode;
    public string RawMode => _st.Raw;
    public bool Split => _st.Split;
    public int RitHz => 0;
    /// <summary>In trasmissione: PTT chiesto da qui oppure la radio che trasmette (telemetria).</summary>
    public bool Ptt => _c.Ptt || _st.Ptt;
    public bool? TxKnown => true;   // lo dice la telemetria, dentro Ptt
    public bool CanSendMorse => _c.Connected;

    public event Action<IRig>? FrequencyChanged;
    public event Action<IRig>? ModeChanged;
    public event Action<IRig>? FilterChanged;
    int _filterHz;
    public int FilterHz => _filterHz;
    public event Action<DeviceStatus, string>? StatusChanged;

    void OnState(IpTrxState st, string text)
    {
        var ds = st switch
        {
            IpTrxState.Connected => _c.HasTelemetry && _c.Telemetry.CatOk ? DeviceStatus.Connected : DeviceStatus.Connecting,
            IpTrxState.Connecting => DeviceStatus.Connecting,
            IpTrxState.Stopped => DeviceStatus.Disconnected,
            _ => DeviceStatus.Error,
        };
        SetStatus(ds, text);
    }

    void SetStatus(DeviceStatus ds, string text)
    {
        if (ds == _status) return;
        _status = ds;
        try { StatusChanged?.Invoke(ds, text); } catch { }
    }

    void OnTelemetry(RigTelemetry t)
    {
        SetStatus(t.CatOk ? DeviceStatus.Connected : DeviceStatus.Connecting, t.CatOk ? "radio collegata attraverso IP-TRX-CTRL" : "il server non legge la radio (CAT)");
        if (t.FreqHz <= 0) return;
        double? tx = t.Split && t.FreqBHz > 0 ? t.FreqBHz / 1000.0 : null;
        var mode = MapReadMode(t.Mode);
        var n = new Snapshot(t.FreqHz / 1000.0, tx, mode, t.Mode, t.Split, t.Transmitting);
        var old = _st; _st = n;
        if (Math.Abs(old.FreqKHz - n.FreqKHz) > 1e-6 || old.TxKHz != n.TxKHz || old.Split != n.Split)
            try { FrequencyChanged?.Invoke(this); } catch { }
        if (old.Mode != n.Mode || old.Raw != n.Raw)
            try { ModeChanged?.Invoke(this); } catch { }
        if (t.PassbandHz != _filterHz) { _filterHz = t.PassbandHz; try { FilterChanged?.Invoke(this); } catch { } }
    }

    Mode MapReadMode(string raw)
    {
        var c = _commanded;
        if (c.HasValue && c.Value.Raw == raw) return c.Value.Mode;
        if (raw.Length > 0) _commanded = null;
        return raw.Length == 0 ? _st.Mode : RigModes.FromHamlibName(raw, ModeOptions);
    }

    public Task ConnectAsync(CancellationToken ct = default) { _c.Start(); return Task.CompletedTask; }
    public Task DisconnectAsync() { _c.Stop(); return Task.CompletedTask; }

    /// <summary>Niente cambi di frequenza, modo o split durante la trasmissione (il server li rifiuterebbe comunque).</summary>
    void EnsureNotTransmitting(string what)
    {
        if (Ptt) throw new InvalidOperationException($"in trasmissione non si cambia {what} (IP-TRX-CTRL)");
    }

    public Task SetFreqAsync(double khz)
    {
        if (khz <= 0) return Task.FromException(new ArgumentOutOfRangeException(nameof(khz)));
        try { EnsureNotTransmitting("frequenza"); } catch (Exception ex) { return Task.FromException(ex); }
        _c.SetFreqMode((long)Math.Round(khz * 1000), "");
        Publish(_st with { FreqKHz = khz });
        return Task.CompletedTask;
    }

    public Task SetModeAsync(Mode mode)
    {
        try { EnsureNotTransmitting("modo"); } catch (Exception ex) { return Task.FromException(ex); }
        string m = RigModes.ToHamlibName(mode, _st.FreqKHz, ModeOptions);
        _commanded = (m, mode);
        _c.SetFreqMode(0, m);
        Publish(_st with { Mode = mode, Raw = m });
        return Task.CompletedTask;
    }

    public Task SetFilterAsync(string rawMode, int hz)
    {
        if (hz <= 0) return Task.FromException(new ArgumentOutOfRangeException(nameof(hz)));
        try { EnsureNotTransmitting("il filtro"); } catch (Exception ex) { return Task.FromException(ex); }
        if (_st.Raw == rawMode) _c.SetPassband(rawMode, hz);
        return Task.CompletedTask;
    }

    public Task SetSplitAsync(bool on, double? txKHz = null)
    {
        try { EnsureNotTransmitting("lo split"); } catch (Exception ex) { return Task.FromException(ex); }
        if (on && txKHz is double tx && tx > 0) _c.SetVfoB((long)Math.Round(tx * 1000));
        _c.SetSplit(on);
        Publish(_st with { Split = on, TxKHz = on ? txKHz ?? _st.TxKHz : null });
        return Task.CompletedTask;
    }

    void Publish(Snapshot n)
    {
        var old = _st; _st = n;
        if (Math.Abs(old.FreqKHz - n.FreqKHz) > 1e-6 || old.TxKHz != n.TxKHz || old.Split != n.Split) try { FrequencyChanged?.Invoke(this); } catch { }
        if (old.Mode != n.Mode || old.Raw != n.Raw) try { ModeChanged?.Invoke(this); } catch { }
    }

    public Task SetPttAsync(bool on)
    {
        if (on && PracticeLog.Active) return Task.FromException(new InvalidOperationException(PracticeLog.NoTx));
        if (on && !_c.Connected) return Task.FromException(new InvalidOperationException("server IP-TRX-CTRL non collegato"));
        if (on && _c.ListenOnly) return Task.FromException(new InvalidOperationException($"IP-TRX-CTRL: solo ascolto (trasmette {_c.ListenOnlyOperator})"));
        if (on && _c.HasTelemetry && !_c.Telemetry.TxAllowed)
            return Task.FromException(new InvalidOperationException("IP-TRX-CTRL: trasmissione non permessa" + (_c.Telemetry.TxDenied.Length > 0 ? " (" + _c.Telemetry.TxDenied + ")" : "")));
        _c.SetPtt(on);
        return Task.CompletedTask;
    }

    public Task SetRitAsync(int hz) => Task.CompletedTask;   // il protocollo non ha il RIT
    public Task<int?> GetCwPitchAsync() => Task.FromResult(_c.Telemetry.CwPitch > 0 ? (int?)_c.Telemetry.CwPitch : null);

    public Task SendMorseAsync(string text)
    {
        if (PracticeLog.Active) return Task.FromException(new InvalidOperationException(PracticeLog.NoTx));
        if (!_c.Connected) return Task.FromException(new InvalidOperationException("server IP-TRX-CTRL non collegato"));
        _c.SendMorse(text, CwWpm);
        return Task.CompletedTask;
    }

    public Task StopMorseAsync() { _c.StopMorse(); return Task.CompletedTask; }

    /// <summary>Come il server manda PTT e CW («PTT CAT · CW via CAT», «… CW DTR COM3»), se la telemetria lo dice.</summary>
    public string ServerKeying => _c.Telemetry.PttInfo;

    public void Dispose()
    {
        _c.TelemetryReceived -= OnTelemetry;
        _c.StateChanged -= OnState;
        _c.Dispose();
    }
}

/// <summary>
/// Keyer CW di YA-CONTEST verso IP-TRX-CTRL: macro e testo digitato partono come testo (SendMorse) con la velocità di
/// YA-CONTEST; il server lo trasmette col metodo impostato lì (keyer della radio via CAT oppure tasto su DTR/RTS).
/// </summary>
public sealed class IpTrxCwKeyer : ICwKeyer
{
    readonly IpTrxRig _rig;
    readonly object _lock = new();
    int _wpm = 28, _sending;
    long _until;      // TickCount64: fine stimata di quello che il server ha già in coda
    int _gap;         // spazio fra l'ultimo testo e quello che lo segue (ms)
    CancellationTokenSource _cts = new();

    public IpTrxCwKeyer(IpTrxRig rig) { _rig = rig; }
    public string Name => "CW attraverso IP-TRX-CTRL" + (_rig.ServerKeying.Length > 0 ? " (" + _rig.ServerKeying + ")" : "");
    public int Wpm => _wpm;
    public bool IsSending => Volatile.Read(ref _sending) > 0;
    public event Action<char>? Echo { add { } remove { } }
    public event Action<bool>? SendingChanged;

    public async Task<bool> SendAsync(string text)
    {
        if (PracticeLog.Active) return false;
        if (!_rig.CanSendMorse) throw new InvalidOperationException("server IP-TRX-CTRL non collegato");
        if (Interlocked.Increment(ref _sending) == 1) SendingChanged?.Invoke(true);
        try
        {
            Task sent; long end; CancellationToken stop;
            lock (_lock)
            {
                stop = _cts.Token;
                _rig.CwWpm = _wpm;
                sent = _rig.SendMorseAsync(text.ToUpperInvariant());
                // il server accetta il testo subito e lo trasmette dopo, in coda a quello che ha già: si aspetta la durata stimata di tutto
                long now = Environment.TickCount64;
                end = _until = (now < _until ? _until + _gap : now) + MorseTiming.DurationMs(text, _wpm);
                _gap = (string.IsNullOrWhiteSpace(text) ? 4 : char.IsWhiteSpace(text[^1]) ? 7 : 3) * 1200 / _wpm;
            }
            await sent.ConfigureAwait(false);
            try { await Task.Delay((int)Math.Clamp(end - Environment.TickCount64, 0, 600_000), stop).ConfigureAwait(false); return true; }
            catch (OperationCanceledException) { return false; }
        }
        finally { if (Interlocked.Decrement(ref _sending) == 0) SendingChanged?.Invoke(false); }
    }

    /// <summary>Ferma tutti i testi, anche quelli ancora in coda sul server.</summary>
    public void Abort() { Stop(); _ = _rig.StopMorseAsync(); }
    void Stop() { lock (_lock) { _cts.Cancel(); _cts = new CancellationTokenSource(); _until = 0; } }
    public void SetSpeed(int wpm) { _wpm = Math.Clamp(wpm, 5, 60); _rig.CwWpm = _wpm; }
    public void Dispose() => Stop();
}

/// <summary>
/// Audio della radio remota per i decodificatori e per la trasmissione: ricezione dal server a 8 kHz; in trasmissione
/// messaggi vocali, AFSK e TUNE (Send) e microfono del PC (SendMic, solo con il PTT e senza un messaggio in corso),
/// ricampionati a 8 kHz e spediti a blocchi di 40 ms con il ritmo giusto.
/// </summary>
public sealed class IpTrxAudio : ILanAudio
{
    readonly IpTrxClient _c;
    readonly object _lock = new();
    readonly Queue<short> _q = new();
    LinearResampler? _msgRs, _micRs;
    Thread? _thread;
    volatile bool _stop;
    long _msgUntil;   // Stopwatch: fino a quando suona un messaggio (il microfono tace)
    long _lastPush;   // Stopwatch: ultimo audio messo in coda
    readonly Stopwatch _clock = Stopwatch.StartNew();

    public IpTrxAudio(IpTrxClient client)
    {
        _c = client;
        _c.AudioReceived += OnRx;
    }

    public event Action<float[], int, int>? Received;
    public int SampleRate => IpTrxAudioFormat.SampleRate;
    public bool CanTransmit => _c.AudioConnected && !_c.ListenOnly;
    public float TxGain { get; set; } = 1f;
    public float MicGain { get; set; } = 1f;
    public int TxQueued { get { lock (_lock) return _q.Count; } }

    void OnRx(short[] pcm)
    {
        var f = new float[pcm.Length];
        for (int i = 0; i < pcm.Length; i++) f[i] = pcm[i] / 32768f;
        try { Received?.Invoke(f, f.Length, IpTrxAudioFormat.SampleRate); } catch { }
    }

    public void Start()
    {
        if (_thread != null) return;
        _stop = false;
        _thread = new Thread(Run) { IsBackground = true, Name = "IP-TRX-CTRL TX", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    public void Stop()
    {
        _stop = true;
        _thread?.Join(500);
        _thread = null;
        ClearTx();
    }

    /// <summary>Messaggio (WAV, AFSK, TUNE) verso la radio: ha la precedenza sul microfono.</summary>
    public void Send(float[] samples, int count, int rate)
    {
        Start();
        var o = new List<float>(count * IpTrxAudioFormat.SampleRate / Math.Max(1, rate) + 2);
        lock (_lock)
        {
            if (_msgRs == null || _msgRs.FromRate != rate) _msgRs = new LinearResampler(rate, IpTrxAudioFormat.SampleRate);
            _msgRs.Process(samples, count, o);
            foreach (var v in o) _q.Enqueue(LanAudioDsp.ToPcm16(v * TxGain));
            long ms = (long)(_q.Count * 1000.0 / IpTrxAudioFormat.SampleRate);
            _msgUntil = _clock.ElapsedMilliseconds + ms + 200;
            _lastPush = _clock.ElapsedMilliseconds;
        }
    }

    /// <summary>Microfono del PC: passa solo durante il PTT e se non sta suonando un messaggio.</summary>
    public void SendMic(float[] samples, int count, int rate)
    {
        if (!_c.Ptt || !CanTransmit) { lock (_lock) _micRs = null; return; }
        lock (_lock)
        {
            if (_clock.ElapsedMilliseconds < _msgUntil) return;
            if (_q.Count > IpTrxAudioFormat.SampleRate / 2) return;   // oltre mezzo secondo in coda: il PC è indietro, si scarta
            if (_micRs == null || _micRs.FromRate != rate) _micRs = new LinearResampler(rate, IpTrxAudioFormat.SampleRate);
            var o = new List<float>(count / Math.Max(1, rate / IpTrxAudioFormat.SampleRate) + 2);
            _micRs.Process(samples, count, o);
            foreach (var v in o) _q.Enqueue(LanAudioDsp.ToPcm16(v * MicGain));
            _lastPush = _clock.ElapsedMilliseconds;
        }
        Start();
    }

    public void ClearTx() { lock (_lock) { _q.Clear(); _msgUntil = 0; } }

    void Run()
    {
        var sw = Stopwatch.StartNew();
        double next = 0;
        bool running = false;
        const int N = IpTrxAudioFormat.FrameSamples;
        while (!_stop)
        {
            short[]? frame = null;
            lock (_lock)
            {
                if (_q.Count >= N || (_q.Count > 0 && _clock.ElapsedMilliseconds - _lastPush > 60))   // coda di un messaggio: completata con silenzio
                {
                    frame = new short[N];
                    for (int i = 0; i < N && _q.Count > 0; i++) frame[i] = _q.Dequeue();
                }
            }
            if (frame == null) { running = false; Thread.Sleep(5); continue; }
            double now = sw.Elapsed.TotalMilliseconds;
            if (!running || next < now - 120) { next = now; running = true; }
            while (!_stop && next > sw.Elapsed.TotalMilliseconds + 0.5) Thread.Sleep(1);
            try { _c.SendTxFrame(frame); } catch { }
            next += IpTrxAudioFormat.FrameMs;
        }
    }

    public void Dispose()
    {
        _c.AudioReceived -= OnRx;
        Stop();
    }
}
