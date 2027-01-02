// YA-CONTEST — GPL-3.0-or-later
// PTT unico per CW, FSK, AFSK e DVK: via CAT (IRig), DTR o RTS di una SharedPort, oppure nessuno (VOX / break-in della
// radio). Ritardo di attacco (lead: si aspetta dopo aver alzato il PTT prima di trasmettere, per i relè
// dell'amplificatore) e di coda (tail: si tiene alzato dopo la fine). Più utenti possono chiederlo insieme:
// il PTT si abbassa quando l'ultimo lo rilascia.
using YaContest.Radio.Ports;
using YaContest.Radio.Rig;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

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
        Retry = new ReleaseRetry(again => again && Method is (PttMethod.Dtr or PttMethod.Rts) ? SetLineAgain(_port!, Line, false) : Send(false));
        if (port != null && method is PttMethod.Dtr or PttMethod.Rts)
            _claim = port.ClaimLine(method == PttMethod.Dtr ? PortLine.Dtr : PortLine.Rts, "PTT");
    }

    public PttMethod Method { get; }
    /// <summary>Un PTT è stato scelto nelle impostazioni ma non c'è (Hamlib non trovata, linea già usata…): un messaggio suonato lo stesso non andrebbe in aria. VOX, o nessuna radio scelta: si trasmette senza.</summary>
    public static bool Missing(string method, bool radioChosen, PttController? ptt) => ptt == null && (method is "dtr" or "rts" || method == "cat" && radioChosen);
    /// <summary>Descrizione breve per la barra di stato (es. «PTT su RTS di COM5»).</summary>
    public string Name => Method is PttMethod.Dtr or PttMethod.Rts && _port != null ? $"PTT su {Method.ToString().ToUpperInvariant()} di {_port.Name}" : $"PTT {Method.ToString().ToUpperInvariant()}";
    /// <summary>Attesa dopo aver alzato il PTT (ms).</summary>
    public int LeadMs { get; set; } = 30;
    /// <summary>Tempo per cui il PTT resta alzato dopo l'ultimo rilascio (ms).</summary>
    public int TailMs { get; set; } = 30;
    public bool IsOn { get { lock (_lock) return _on; } }
    /// <summary>Come <see cref="IsOn"/> ma senza aspettare un comando in corso.</summary>
    public bool OnAir => Volatile.Read(ref _on);
    public event Action<bool>? Changed;
    /// <summary>Il PTT non si è chiuso (motivo): la trasmissione non parte.</summary>
    public event Action<string>? Refused;
    /// <summary>Rilascio che si ripete finché non è confermato; <see cref="ReleaseRetry.Stuck"/> = forse ancora in trasmissione.</summary>
    public ReleaseRetry Retry { get; }

    PortLine Line => Method == PttMethod.Dtr ? PortLine.Dtr : PortLine.Rts;

    /// <summary>Manda il comando senza aspettare: via CAT i comandi restano in fila, nell'ordine in cui partono.</summary>
    Task Send(bool on)
    {
        if (on) PracticeLog.Check();
        if (Method == PttMethod.None) return Task.CompletedTask;
        if (Method != PttMethod.Cat) { SetLine(_port!, Line, on); return Task.CompletedTask; }
        var t = _rig!.SetPttAsync(on);
        return t.IsCompletedSuccessfully && _rig.Status != DeviceStatus.Connected ? Task.FromException(new IOException("radio non collegata")) : t;
    }

    /// <summary>Una porta chiusa o persa non prende la linea: qui è un errore. Per trasmettere si prova prima a riaprirla (cavo riattaccato).</summary>
    internal static void SetLine(SharedPort p, PortLine line, bool level)
    {
        if (level) p.Ready();
        if (!p.IsOpen) throw new IOException($"{p.Name} non è aperta");
        p.SetLine(line, level);
        // chiusa intanto da un altro (PTT e CW sulla stessa porta caduta): la linea non si è mossa, non è un rilascio riuscito
        if (!p.IsOpen) throw new IOException($"{p.Name} non è aperta");
    }

    /// <summary>Ritento su una linea: se la porta è persa (USB staccata e riattaccata) si riapre, e all'apertura le linee sono basse.</summary>
    internal static Task SetLineAgain(SharedPort p, PortLine line, bool level) => Task.Run(() =>
    {
        try { SetLine(p, line, level); return; } catch { }
        p.Close(); p.Open();
        SetLine(p, line, level);
    });

    /// <summary>La radio ha risposto di no (funzione assente, trasmissione non permessa): non è andata in trasmissione.</summary>
    internal static bool SaidNo(Exception ex) => ex is InvalidOperationException or NotSupportedException
        || ex is Hamlib.HamlibException { IsCommunication: false }
        || ex.Message.Contains("(RPRT") && !ex.Message.Contains("RPRT -5") && !ex.Message.Contains("RPRT -6");

    /// <summary>Alza il PTT e, se era basso, aspetta il ritardo di attacco. Bloccante: chiamare da un thread di lavoro.</summary>
    public void On()
    {
        bool wait; string? no = null; Exception? err = null;
        lock (_lock)
        {
            _users++; _generation++;
            wait = !_on;
            if (!_on)
            {
                bool stuck = Retry.Pending, live = Method == PttMethod.Cat && _rig!.Status == DeviceStatus.Connected;
                // un rilascio ancora in viaggio non deve arrivare dopo questo comando (via CAT ci pensa la fila)
                if (Retry.Started() is { } f && Method != PttMethod.Cat) try { f.Wait(Retry.WaitMs); } catch { }
                try { if (!Send(true).Wait(Retry.WaitMs)) throw new IOException("la radio non ha risposto al comando"); _on = true; }
                catch (Exception ex)
                {
                    // non resta un "utente" fantasma; e se il comando può essere arrivato lo stesso, si rilascia
                    _users--; err = ex.GetBaseException(); no = err.Message;
                    // (su una linea solo se la porta c'è: se manca, la linea non si è alzata)
                    if (stuck || (live || Method is (PttMethod.Dtr or PttMethod.Rts) && _port!.IsOpen) && !SaidNo(err)) Retry.Request();
                }
            }
        }
        if (err != null) { try { Refused?.Invoke(no!); } catch { } throw new IOException(no, err); }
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
            _on = false; Retry.Request();   // se non riesce si ritenta da solo
        }
        Retry.Wait();
        try { Changed?.Invoke(false); } catch { }
    }

    public Task OnAsync() => Task.Run(On);
    public Task OffAsync() => Task.Run(Off);

    /// <summary>Abbassa subito, senza coda (ESC, errore).</summary>
    public void ForceOff()
    {
        bool was;
        lock (_lock) was = Drop();
        if (was) Confirm();
    }

    /// <summary>Come <see cref="ForceOff"/> ma senza far aspettare chi chiama (Esc dal thread dell'interfaccia): con la radio che tace la conferma può richiedere secondi.</summary>
    public Task ForceOffAsync()
    {
        long gen = Interlocked.Read(ref _generation);
        if (Monitor.TryEnter(_lock))
        {
            bool was;
            try { was = Drop(); } finally { Monitor.Exit(_lock); }
            return was ? Task.Run(Confirm) : Task.CompletedTask;
        }
        // occupato: il PTT si sta chiudendo proprio adesso. Una trasmissione chiesta dopo Esc non si tocca
        return Task.Run(() => { bool was; lock (_lock) { if (gen != _generation) return; was = Drop(); } if (was) Confirm(); });
    }

    bool Drop()
    {
        bool was = _on;
        _users = 0; _generation++; _on = false;
        if (was) Retry.Request();
        else if (Retry.Pending) Retry.Now();
        else try { _ = Send(false); } catch { }   // non trasmetteva: per sicurezza, senza allarmi
        return was;
    }
    void Confirm() { Retry.Wait(); try { Changed?.Invoke(false); } catch { } }

    public void Dispose() { ForceOff(); Retry.Dispose(); _claim?.Dispose(); }
}
