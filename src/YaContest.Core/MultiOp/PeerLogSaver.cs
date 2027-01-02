// YA-CONTEST — GPL-3.0-or-later
// Il file della condivisione (.multiop.json) contiene tutto il log: riscriverlo a ogni QSO ricevuto fermava la finestra.
namespace YaContest.Core.MultiOp;

/// <summary>
/// Scrive il file della condivisione su un altro thread, una volta sola per tutti i cambiamenti arrivati intanto. Se il programma si
/// chiude di colpo prima della scrittura non si perdono QSO: quelli già nel log si riconoscono da sé (<see cref="SharedQso.Found"/>), gli altri li rimanda la rete.
/// </summary>
public sealed class PeerLogSaver : IDisposable
{
    readonly PeerLog _log;
    readonly string _file;
    readonly TimeSpan _wait;
    readonly Action<Exception> _failed;
    readonly object _lock = new(), _io = new();
    bool _dirty, _running, _closed;

    /// <summary>Quante volte ha scritto il file.</summary>
    public int Writes { get; private set; }

    public PeerLogSaver(PeerLog log, string file, Action<Exception> failed, TimeSpan? wait = null) { _log = log; _file = file; _failed = failed; _wait = wait ?? TimeSpan.FromSeconds(1); }

    /// <summary>Il log condiviso è cambiato: si scrive fra poco. Ritorna subito.</summary>
    public void Touch()
    {
        lock (_lock)
        {
            _dirty = true;
            if (_running || _closed) return;
            _running = true;
        }
        _ = Task.Run(async () =>
        {
            while (true)
            {
                await Task.Delay(_wait).ConfigureAwait(false);
                lock (_lock) { if (!_dirty || _closed) { _running = false; return; } _dirty = false; }
                Flush();
            }
        });
    }

    /// <summary>Scrive adesso, sul thread di chi chiama.</summary>
    public void Flush() => Write(last: false);

    /// <summary>Ultima scrittura: da qui in poi non si scrive più (lo stesso file può essere già di un altro collegamento).</summary>
    public void Dispose() => Write(last: true);

    void Write(bool last)
    {
        lock (_io)
        {
            if (_closed) return;
            if (last) lock (_lock) _closed = true;
            try { _log.Save(_file); Writes++; } catch (Exception ex) { _failed(ex); }
        }
    }
}
