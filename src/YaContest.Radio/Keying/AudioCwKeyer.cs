// YA-CONTEST — GPL-3.0-or-later
// CW come nota audio (la radio resta in SSB). I testi si suonano uno dopo l'altro col PTT chiuso: uno nuovo aspetta la fine di
// quello in aria, non lo taglia. Le lettere battute sulla tastiera CW mentre una suona si uniscono in una nota sola.
using System.Collections.Concurrent;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Radio.Keying;

public sealed class AudioCwKeyer : ICwKeyer
{
    const int Rate = 48000;
    sealed record Job(string Text, TaskCompletionSource<bool> Done, int Gen, double TuneSec = 0, CancellationToken Stop = default);

    readonly Action<float[], int> _play; readonly Func<bool> _playing; readonly Action _silence;
    readonly PttController? _ptt;
    readonly BlockingCollection<Job> _q = new();
    readonly Thread _thread;
    volatile int _wpm = 28, _gen, _disposed;

    /// <param name="play">Suona i campioni e ritorna subito.</param><param name="playing">Sta ancora suonando.</param><param name="silence">Ferma il suono.</param>
    public AudioCwKeyer(Action<float[], int> play, Func<bool> playing, Action silence, PttController? ptt)
    {
        _play = play; _playing = playing; _silence = silence; _ptt = ptt;
        _thread = new Thread(Run) { IsBackground = true, Name = "YaContest CW audio", Priority = ThreadPriority.AboveNormal };
        _thread.Start();
    }

    public int Weight { get; set; } = 50;
    public string Name => "CW audio";
    public int Wpm => _wpm;
    public bool IsSending { get; private set; }
    public double ToneHz { get; set; } = 700;
    public event Action<char>? Echo;
    public event Action<bool>? SendingChanged;

    public void SetSpeed(int wpm) => _wpm = Math.Clamp(wpm, 5, 60);

    public Task<bool> SendAsync(string text) => Add(new Job(text, New(), _gen));
    /// <summary>Accordatura: nota continua al pitch del CW (la radio resta in SSB, dove passa l'audio).</summary>
    public Task<bool> TuneAsync(TimeSpan duration, CancellationToken ct) => IsSending ? Task.FromResult(false) : Add(new Job("", New(), _gen, duration.TotalSeconds, ct));

    static TaskCompletionSource<bool> New() => new(TaskCreationOptions.RunContinuationsAsynchronously);
    Task<bool> Add(Job j)
    {
        try { if (_disposed == 0 && !PracticeLog.Active) _q.Add(j); else j.Done.TrySetResult(false); } catch (InvalidOperationException) { j.Done.TrySetResult(false); }
        return j.Done.Task;
    }

    void SetSending(bool s) { if (IsSending == s) return; IsSending = s; try { SendingChanged?.Invoke(s); } catch { } }

    void Run()
    {
        Job? held = null;
        while (held != null || !_q.IsCompleted)
        {
            Job first;
            if (held != null) { first = held; held = null; }
            else try { first = _q.Take(); } catch (InvalidOperationException) { break; }
            if (first.Gen != _gen) { first.Done.TrySetResult(false); continue; }
            SetSending(true);
            bool pttUp = false, ok = false; Exception? lost = null;
            var now = new List<Job> { first };
            try
            {
                if (_ptt != null) try { _ptt.On(); pttUp = true; } catch (IOException) { continue; }   // il motivo l'ha già detto il PTT
                while (true)
                {
                    // lettere battute nel frattempo: insieme; un messaggio intero resta da solo, così si sa quando finisce
                    while (held == null && Typed(now[^1]) && _q.TryTake(out var more)) if (Typed(more)) now.Add(more); else held = more;
                    ok = Play(now);
                    if (!ok || held == null && !_q.TryTake(out held)) break;
                    foreach (var j in now) j.Done.TrySetResult(true);
                    now = new List<Job> { held }; held = null; ok = false;
                }
            }
            catch (Exception ex) { ok = false; lost = ex; }
            finally
            {
                bool stop = first.Gen != _gen;
                if (pttUp) { try { if (stop) _ptt!.ForceOff(); else _ptt!.Off(); } catch { try { _ptt!.ForceOff(); } catch { } } }
                SetSending(false);
                // finito solo adesso, col PTT aperto
                foreach (var j in now) if (lost != null) j.Done.TrySetException(lost); else j.Done.TrySetResult(ok);
            }
        }
    }

    static bool Typed(Job j) => j.TuneSec == 0 && j.Text.Length == 1;

    bool Play(List<Job> jobs)
    {
        var j = jobs[0]; bool Stopped() => jobs.Any(x => x.Gen != _gen) || j.Stop.IsCancellationRequested;
        if (Stopped()) return j.TuneSec > 0;
        var text = string.Concat(jobs.Select(x => x.Text));
        var a = j.TuneSec > 0 ? Note((int)(j.TuneSec * Rate)) : Samples(text, _wpm, Weight, ToneHz, Rate);
        if (a.Length == 0) return true;
        _play(a, Rate);
        foreach (var c in text) try { Echo?.Invoke(c); } catch { }
        // la scheda audio comincia a dire «sto suonando» un attimo dopo
        for (long start = Environment.TickCount64; !Stopped() && (Environment.TickCount64 - start < 80 || _playing());) Thread.Sleep(10);
        if (!Stopped()) return true;
        try { _silence(); } catch { }
        return j.TuneSec > 0 && j.Gen == _gen;   // TUNE fermato col suo tasto: è finito bene
    }

    float[] Note(int n)
    {
        var x = new float[n]; double w = 2 * Math.PI * ToneHz / Rate, ramp = Rate * 5 / 1000;
        for (int i = 0; i < n; i++) x[i] = (float)(0.7 * Math.Min(1.0, Math.Min(i, n - i) / ramp) * Math.Sin(w * i));
        return x;
    }

    /// <summary>Il testo come nota, fronti di 5 ms. Il solo spazio (battuto fra due parole) è silenzio.</summary>
    public static float[] Samples(string text, int wpm, int weight, double toneHz, int rate)
    {
        var timing = new CwTiming(wpm, weight);
        var els = timing.Build(text);
        if (els.Count == 0 && text.Length > 0 && string.IsNullOrWhiteSpace(text)) els.Add(new KeyElement(false, timing.WordSpaceMs - timing.CharSpaceMs));
        var samples = new List<float>();
        double phase = 0, w = 2 * Math.PI * toneHz / rate; int ramp = rate * 5 / 1000;
        foreach (var e in els)
        {
            int n = (int)(e.Ms * rate / 1000);
            for (int i = 0; i < n; i++, phase += w)
                samples.Add(e.KeyDown ? (float)(0.7 * Math.Min(1.0, Math.Min(i, n - i) / (double)ramp) * Math.Sin(phase)) : 0);
        }
        return samples.ToArray();
    }

    /// <summary>Esc: ferma quello in aria e toglie quelli in coda.</summary>
    public void Abort()
    {
        Interlocked.Increment(ref _gen);
        try { _silence(); } catch { }
        _ = _ptt?.ForceOffAsync();
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        Abort();
        _q.CompleteAdding();
        _thread.Join(2000);
    }
}
