// YA-CONTEST — GPL-3.0-or-later
// PTT unico per CW, FSK, AFSK e DVK: via CAT (IRig), DTR o RTS di una SharedPort, oppure nessuno (VOX / break-in della
// radio). Ritardo di attacco (lead: si aspetta dopo aver alzato il PTT prima di trasmettere, per i relè
// dell'amplificatore) e di coda (tail: si tiene alzato dopo la fine). Più utenti possono chiederlo insieme:
// il PTT si abbassa quando l'ultimo lo rilascia.
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;

namespace YaContest.Radio.Keying;

public enum PttMethod { None, Cat, Dtr, Rts }

public sealed class PttController : IDisposable
{
    readonly object _lock = new();
    readonly SharedPort? _port;
    readonly IRig? _rig;
    readonly IDisposable? _claim;
    int _users;
    bool _on;
    long _generation;

    public PttController(PttMethod method, SharedPort? port = null, IRig? rig = null)
    {
        Method = method;
        if ((method == PttMethod.Dtr || method == PttMethod.Rts) && port == null) throw new ArgumentException("per il PTT su DTR/RTS serve la porta");
        if (method == PttMethod.Cat && rig == null) throw new ArgumentException("per il PTT via CAT serve la radio");
        _port = port; _rig = rig;
        if (port != null && method is PttMethod.Dtr or PttMethod.Rts)
            _claim = port.ClaimLine(method == PttMethod.Dtr ? PortLine.Dtr : PortLine.Rts, "PTT");
    }

    public PttMethod Method { get; }
    /// <summary>Descrizione breve per la barra di stato (es. «PTT su RTS di COM5»).</summary>
    public string Name => Method is PttMethod.Dtr or PttMethod.Rts && _port != null ? $"PTT su {Method.ToString().ToUpperInvariant()} di {_port.Name}" : $"PTT {Method.ToString().ToUpperInvariant()}";
    /// <summary>Attesa dopo aver alzato il PTT (ms).</summary>
    public int LeadMs { get; set; } = 30;
    /// <summary>Tempo per cui il PTT resta alzato dopo l'ultimo rilascio (ms).</summary>
    public int TailMs { get; set; } = 30;
    public bool IsOn { get { lock (_lock) return _on; } }
    public event Action<bool>? Changed;

    void Apply(bool on)
    {
        switch (Method)
        {
            case PttMethod.Dtr: _port!.Dtr = on; break;
            case PttMethod.Rts: _port!.Rts = on; break;
            case PttMethod.Cat: _rig!.SetPttAsync(on).Wait(3000); break;
        }
    }

    /// <summary>Alza il PTT e, se era basso, aspetta il ritardo di attacco. Bloccante: chiamare da un thread di lavoro.</summary>
    public void On()
    {
        bool wait;
        lock (_lock)
        {
            _users++; _generation++;
            wait = !_on;
            if (!_on)
            {
                // se il comando fallisce (CAT non collegato, porta persa) non resta un "utente" fantasma
                try { Apply(true); }
                catch { _users--; throw; }
                _on = true;
            }
        }
        if (wait) { try { Changed?.Invoke(true); } catch { } if (LeadMs > 0) Thread.Sleep(LeadMs); }
    }

    /// <summary>Rilascia il PTT: dopo il ritardo di coda si abbassa se nessun altro lo sta usando. Bloccante.</summary>
    public void Off()
    {
        long gen;
        lock (_lock)
        {
            if (_users > 0) _users--;
            if (_users > 0 || !_on) return;
            gen = _generation;
        }
        if (TailMs > 0) Thread.Sleep(TailMs);
        lock (_lock)
        {
            if (_users > 0 || !_on || gen != _generation) return;
            try { Apply(false); }
            catch { /* l'errore non deve chiudere il programma: ESC (ForceOff) ritenta */ }
            finally { _on = false; }
        }
        try { Changed?.Invoke(false); } catch { }
    }

    public Task OnAsync() => Task.Run(On);
    public Task OffAsync() => Task.Run(Off);

    /// <summary>Abbassa subito, senza coda (ESC, errore).</summary>
    public void ForceOff()
    {
        bool was;
        lock (_lock) { _users = 0; _generation++; was = _on; try { Apply(false); } catch { } _on = false; }
        if (was) try { Changed?.Invoke(false); } catch { }
    }

    public void Dispose() { ForceOff(); _claim?.Dispose(); }
}
