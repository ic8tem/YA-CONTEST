// YA-CONTEST — GPL-3.0-or-later
// Thread di lavoro comune a radio e rotori: tutte le chiamate all'apparecchio avvengono su un solo thread in
// sottofondo (Hamlib non è rientrante sullo stesso handle), con una coda di comandi, la lettura periodica e il
// ricollegamento automatico dopo un errore. L'interfaccia grafica non viene mai bloccata.
using System.Collections.Concurrent;

namespace YaContest.Radio;

public enum DeviceStatus { Disconnected, Connecting, Connected, Error }

public static class DeviceStatusText
{
    public static string Italian(this DeviceStatus s) => s switch
    {
        DeviceStatus.Disconnected => "scollegato",
        DeviceStatus.Connecting => "collegamento…",
        DeviceStatus.Connected => "collegato",
        _ => "errore",
    };
}

public abstract class DeviceWorker : IDisposable
{
    readonly BlockingCollection<Action> _cmds = new();
    Thread? _thread;
    volatile bool _stop;
    TaskCompletionSource<bool>? _firstConnect;

    protected DeviceWorker(string name) { WorkerName = name; }

    public string WorkerName { get; }
    /// <summary>Intervallo di lettura periodica (ms).</summary>
    public int PollIntervalMs { get; set; } = 250;
    /// <summary>Attesa prima di ritentare il collegamento dopo un errore (ms).</summary>
    public int ReconnectDelayMs { get; set; } = 3000;

    public DeviceStatus Status { get; private set; } = DeviceStatus.Disconnected;
    public string LastError { get; private set; } = "";
    /// <summary>Cambio di stato. Chiamato dal thread di lavoro: chi aggiorna l'interfaccia deve passare al thread grafico.</summary>
    public event Action<DeviceStatus, string>? StatusChanged;
    public Action<string>? Trace { get; set; }

    protected bool IsWorkerThread => Thread.CurrentThread == _thread;

    /// <summary>Avvia il thread e attende il primo collegamento (o il primo errore).</summary>
    protected Task StartWorkerAsync(CancellationToken ct)
    {
        if (_thread != null) return Status == DeviceStatus.Connected ? Task.CompletedTask : (_firstConnect?.Task ?? Task.CompletedTask);
        _stop = false;
        _firstConnect = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _thread = new Thread(Run) { IsBackground = true, Name = "YaContest " + WorkerName };
        _thread.Start();
        if (ct.CanBeCanceled) ct.Register(() => _firstConnect.TrySetCanceled());
        return _firstConnect.Task;
    }

    protected void StopWorker()
    {
        _stop = true;
        try { _cmds.Add(() => { }); } catch { }
        var t = _thread;
        if (t != null && t != Thread.CurrentThread) t.Join(5000);
        _thread = null;
    }

    /// <summary>Esegue un'azione sul thread di lavoro; il Task finisce quando l'azione è stata eseguita.</summary>
    protected Task Enqueue(Action a)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        if (_thread == null || _stop) { tcs.SetException(new InvalidOperationException($"{WorkerName}: non collegato")); return tcs.Task; }
        if (IsWorkerThread) { try { a(); tcs.SetResult(true); } catch (Exception ex) { tcs.SetException(ex); } return tcs.Task; }
        _cmds.Add(() =>
        {
            if (Status != DeviceStatus.Connected) { tcs.TrySetException(new IOException($"{WorkerName}: non collegato" + (LastError == "" ? "" : " (" + LastError + ")"))); return; }
            try { a(); tcs.TrySetResult(true); }
            catch (Exception ex) { Trace?.Invoke($"{WorkerName}: comando non riuscito — {ex.Message}"); tcs.TrySetException(ex); OnCommandError(ex); }
        });
        return tcs.Task;
    }

    protected Task<T> Enqueue<T>(Func<T> f)
    {
        T result = default!;
        return Enqueue(() => { result = f(); }).ContinueWith(t => { if (t.IsFaulted) throw t.Exception!.InnerException!; return result; }, TaskScheduler.Default);
    }

    void SetStatus(DeviceStatus s, string err = "")
    {
        if (s == Status && err == LastError) return;
        Status = s; LastError = err;
        Trace?.Invoke($"{WorkerName}: {s.Italian()}{(err == "" ? "" : " — " + err)}");
        try { StatusChanged?.Invoke(s, err); } catch { }
    }

    /// <summary>Apre l'apparecchio (sul thread di lavoro).</summary>
    protected abstract void DoConnect();
    /// <summary>Chiude l'apparecchio (sul thread di lavoro); non deve lanciare.</summary>
    protected abstract void DoDisconnect();
    /// <summary>Lettura periodica (sul thread di lavoro).</summary>
    protected abstract void DoPoll();
    /// <summary>Un comando è fallito: di serie, se è un errore di comunicazione, ci si ricollega.</summary>
    protected virtual void OnCommandError(Exception ex) { }
    /// <summary>Chiede di chiudere e ricollegarsi al prossimo giro.</summary>
    protected void RequestReconnect(string why) { _reconnect = why; }
    volatile string? _reconnect;

    void Run()
    {
        int failures = 0;
        while (!_stop)
        {
            SetStatus(DeviceStatus.Connecting);
            try
            {
                DoConnect();
                failures = 0;
                SetStatus(DeviceStatus.Connected);
                _firstConnect?.TrySetResult(true);
            }
            catch (Exception ex)
            {
                try { DoDisconnect(); } catch { }
                SetStatus(DeviceStatus.Error, ex.Message);
                _firstConnect?.TrySetException(ex);
                failures++;
                // i comandi arrivati intanto falliscono subito invece di restare appesi
                DrainCommands(ReconnectDelayMs * Math.Min(failures, 5));
                continue;
            }

            var next = DateTime.UtcNow;
            while (!_stop)
            {
                if (_reconnect != null) { string why = _reconnect; _reconnect = null; SetStatus(DeviceStatus.Error, why); break; }
                int wait = (int)Math.Max(0, (next - DateTime.UtcNow).TotalMilliseconds);
                if (_cmds.TryTake(out var cmd, wait)) { cmd(); continue; }
                next = DateTime.UtcNow.AddMilliseconds(PollIntervalMs);
                try { DoPoll(); }
                catch (Exception ex)
                {
                    SetStatus(DeviceStatus.Error, ex.Message);
                    break;
                }
            }
            try { DoDisconnect(); } catch { }
            if (_stop) break;
            DrainCommands(ReconnectDelayMs);
        }
        DrainCommands(0);
        SetStatus(DeviceStatus.Disconnected);
    }

    void DrainCommands(int ms)
    {
        var until = DateTime.UtcNow.AddMilliseconds(ms);
        do
        {
            int wait = (int)Math.Max(0, (until - DateTime.UtcNow).TotalMilliseconds);
            if (_cmds.TryTake(out var c, wait)) { try { c(); } catch { } }   // con stato != Connected falliscono da soli
            if (_stop) { while (_cmds.TryTake(out var c2)) try { c2(); } catch { } return; }
        } while (DateTime.UtcNow < until);
    }

    public virtual void Dispose() => StopWorker();
}
