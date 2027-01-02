// YA-CONTEST — GPL-3.0-or-later
// Una porta aperta una sola volta e condivisa tra CAT (anche Hamlib, attraverso HamlibBridge), PTT, CW e FSK.
// Esempio tipico: IC-7300 via USB = una sola COM con CI-V sui dati e PTT/CW/RTTY su DTR/RTS.
using System.Collections.Concurrent;

namespace YaContest.Radio.Ports;

public enum PortLine { None, Dtr, Rts }

/// <summary>
/// Porta condivisa: scritture in coda (serializzate da un thread dedicato), lettura continua su un thread dedicato che
/// distribuisce i byte a tutti gli iscritti a <see cref="DataReceived"/>, linee DTR/RTS impostabili da qualsiasi thread,
/// conteggio degli utenti (la porta si chiude quando l'ultimo la rilascia).
/// </summary>
public sealed class SharedPort : IDisposable
{
    readonly IPortTransport _t;
    readonly object _lineLock = new();
    readonly object _stateLock = new();
    BlockingCollection<(byte[] Data, TaskCompletionSource<bool>? Done)>? _tx;
    Thread? _reader, _writer;
    volatile bool _running, _broken;
    int _refs;
    readonly Dictionary<PortLine, string> _lineOwners = new();
    readonly Dictionary<PortLine, int> _lineShares = new();
    /// <summary>CW e FSK non trasmettono mai insieme: possono usare la stessa linea (es. IC-7300 «USB Keying» = DTR per entrambi).</summary>
    static bool Keying(string o) => o is "CW" or "FSK";

    public SharedPort(IPortTransport transport, SerialSettings? settings = null)
    {
        _t = transport;
        Settings = settings ?? (transport as SerialPortTransport)?.Settings;
    }

    public string Name => _t.Name;
    public SerialSettings? Settings { get; }
    /// <summary>Aperta e viva: dopo un errore di lettura (cavo staccato, apparecchio spento) è falso finché non si riapre.</summary>
    public bool IsOpen => _running && !_broken && _t.IsOpen;
    public bool HasControlLines => _t.HasControlLines;
    public int RefCount => Volatile.Read(ref _refs);
    /// <summary>Usata dalle prove: il trasporto sotto la porta.</summary>
    public IPortTransport Transport => _t;
    /// <summary>Gestore che ha creato la porta (per il rilascio).</summary>
    internal SerialPortManager? Manager { get; set; }

    /// <summary>Byte ricevuti. Chiamato dal thread di lettura: i gestori devono essere veloci e non bloccare.</summary>
    public event Action<byte[]>? DataReceived;
    /// <summary>La porta è caduta (cavo USB staccato, radio spenta…): messaggio in italiano.</summary>
    public event Action<string>? Faulted;
    /// <summary>Passa per primo sui byte ricevuti e dice quali vanno agli iscritti (scopio Icom: le sue righe non vanno a Hamlib).</summary>
    public Func<byte[], byte[]>? RxFilter { get; set; }
    /// <summary>Byte che stanno per uscire, nell'ordine vero (scopio Kenwood: serve a sapere quali risposte Hamlib aspetta).</summary>
    public Action<byte[]>? TxSeen { get; set; }
    /// <summary>Per il registro di diagnosi: "TX ..." / "RX ...".</summary>
    public Action<string>? Trace { get; set; }

    public string LastError { get; private set; } = "";

    /// <summary>Apre la porta se non è già aperta; se è caduta la chiude e la riapre. DTR e RTS partono bassi.</summary>
    public void Open()
    {
        lock (_stateLock)
        {
            if (IsOpen) return;
            if (_running) Stop();   // caduta: chi se ne accorge per primo la riapre, gli altri la trovano aperta
            _t.Open();
            lock (_lineLock) { try { _t.Dtr = false; _t.Rts = false; } catch { } }
            var q = _tx = new BlockingCollection<(byte[], TaskCompletionSource<bool>?)>();
            _broken = false; _running = true;
            _reader = new Thread(() => ReadLoop(q)) { IsBackground = true, Name = "YaContest porta RX " + Name, Priority = ThreadPriority.AboveNormal };
            _writer = new Thread(() => WriteLoop(q)) { IsBackground = true, Name = "YaContest porta TX " + Name, Priority = ThreadPriority.AboveNormal };
            _reader.Start(); _writer.Start();
        }
    }

    /// <summary>Un utente in più (CAT, PTT, keyer...). Apre la porta al primo.</summary>
    /// <param name="later">La porta può mancare (cavo staccato, radio spenta): l'utente resta registrato e la porta si apre quando torna, con <see cref="Ready"/>.</param>
    public SharedPort Acquire(bool later = false)
    {
        Interlocked.Increment(ref _refs);
        try { Open(); }
        catch (Exception ex)
        {
            if (later) { Fault(ex.Message); return this; }
            Interlocked.Decrement(ref _refs); throw;
        }
        return this;
    }

    /// <summary>Prima di usarla: se è caduta, o mancava all'avvio, prova a riaprirla. Lancia, col motivo, se non c'è.</summary>
    public void Ready()
    {
        if (IsOpen) return;
        if (Manager != null && RefCount <= 0) throw new IOException($"{Name} non è aperta");   // già lasciata da tutti
        Open();
    }

    /// <summary>Un utente in meno: all'ultimo la porta si chiude.</summary>
    public void Release()
    {
        if (Interlocked.Decrement(ref _refs) <= 0)
        {
            Volatile.Write(ref _refs, 0);
            Close();
            Manager?.Forget(this);
        }
    }

    public void Close()
    {
        // tutto sotto lo stesso blocco: chi riapre intanto aspetta, e non si trova chiusa la porta appena aperta
        lock (_stateLock)
        {
            if (!_running) { try { _t.Close(); } catch { } return; }
            Stop();
        }
    }

    void Stop()
    {
        _running = false;
        _tx?.CompleteAdding();
        Thread? r = _reader, w = _writer;
        if (w != null && w != Thread.CurrentThread) w.Join(2000);
        lock (_lineLock) { try { _t.Dtr = false; _t.Rts = false; } catch { } }
        try { _t.Close(); } catch { }
        if (r != null && r != Thread.CurrentThread) r.Join(1000);
    }

    /// <summary>Accoda dei byte da scrivere (non blocca).</summary>
    public void Write(byte[] data)
    {
        if (data.Length == 0) return;
        var q = _tx;
        if (!_running || _broken || q == null) throw new IOException($"{Name} non è aperta");
        try { q.Add(((byte[])data.Clone(), null)); } catch (InvalidOperationException) { throw new IOException($"{Name} non è aperta"); }
    }

    /// <summary>Accoda dei byte e attende che siano stati passati al driver.</summary>
    public Task WriteAsync(byte[] data)
    {
        var q = _tx;
        if (!_running || _broken || q == null) return Task.FromException(new IOException($"{Name} non è aperta"));
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        try { q.Add(((byte[])data.Clone(), tcs)); } catch (InvalidOperationException) { return Task.FromException(new IOException($"{Name} non è aperta")); }
        return tcs.Task;
    }

    public bool Dtr
    {
        get { lock (_lineLock) return _t.Dtr; }
        set { lock (_lineLock) if (CanSet(value)) _t.Dtr = value; }
    }

    public bool Rts
    {
        get { lock (_lineLock) return _t.Rts; }
        set { lock (_lineLock) if (CanSet(value)) _t.Rts = value; }
    }

    /// <summary>Una linea non si alza su una porta chiusa o caduta (il tasto o il PTT non uscirebbero): è un errore. Abbassarla da chiusa non serve, è già bassa.</summary>
    bool CanSet(bool level)
    {
        if (_running && !_broken) return true;
        if (level || _running) throw new IOException($"{Name} non è aperta");
        return false;
    }

    /// <summary>Imposta una linea (Dtr o Rts); None non fa niente.</summary>
    public void SetLine(PortLine line, bool level)
    {
        if (line == PortLine.Dtr) Dtr = level;
        else if (line == PortLine.Rts) Rts = level;
    }

    /// <summary>
    /// Prenota una linea per un uso (es. "CW" su DTR, "PTT" su RTS): due usi diversi sulla stessa linea sono un errore di
    /// configurazione e vengono segnalati subito invece di trasmettere a caso.
    /// </summary>
    public IDisposable ClaimLine(PortLine line, string owner)
    {
        if (line == PortLine.None) return new Claim(this, line, owner, false);
        if (!_t.HasControlLines) throw new IOException($"{Name}: questa porta non ha le linee DTR/RTS (collegamento di rete)");
        lock (_lineOwners)
        {
            if (_lineOwners.TryGetValue(line, out var cur) && cur != owner && !(Keying(cur) && Keying(owner)))
                throw new IOException($"{Name}: la linea {line.ToString().ToUpperInvariant()} è già usata per {cur}, non si può usare anche per {owner}");
            if (cur != null && cur != owner) owner = cur;   // linea condivisa tra CW e FSK: resta al primo, si contano gli utenti
            _lineOwners[line] = owner;
            _lineShares[line] = _lineShares.GetValueOrDefault(line) + 1;
        }
        return new Claim(this, line, owner, true);
    }

    sealed class Claim : IDisposable
    {
        readonly SharedPort _p; readonly PortLine _l; readonly string _o; bool _active;
        public Claim(SharedPort p, PortLine l, string o, bool active) { _p = p; _l = l; _o = o; _active = active; }
        public void Dispose()
        {
            if (!_active) return; _active = false;
            lock (_p._lineOwners)
            {
                int n = _p._lineShares.GetValueOrDefault(_l) - 1;
                if (n > 0) { _p._lineShares[_l] = n; return; }   // l'altro utente (CW o FSK) la tiene ancora
                _p._lineShares.Remove(_l);
                if (_p._lineOwners.TryGetValue(_l, out var cur) && (cur == _o || Keying(cur) && Keying(_o))) _p._lineOwners.Remove(_l);
            }
            try { _p.SetLine(_l, false); } catch { }
        }
    }

    void WriteLoop(BlockingCollection<(byte[] Data, TaskCompletionSource<bool>? Done)> q)
    {
        try
        {
            foreach (var (data, done) in q.GetConsumingEnumerable())
            {
                try
                {
                    if (_broken) throw new IOException("porta caduta");
                    if (TxSeen is { } seen) try { seen(data); } catch { }
                    _t.Write(data, 0, data.Length);
                    Trace?.Invoke("TX " + Hex(data));
                    done?.TrySetResult(true);
                }
                catch (Exception ex)
                {
                    done?.TrySetException(ex);
                    if (!_broken) Fault($"{Name}: scrittura non riuscita ({ex.Message})");
                }
            }
        }
        catch (ObjectDisposedException) { }
        // chi aspettava una scrittura rimasta in coda viene avvisato
        while (q.TryTake(out var rest)) rest.Done?.TrySetException(new IOException($"{Name} chiusa"));
    }

    void ReadLoop(object session)
    {
        var buf = new byte[4096];
        bool Mine() => _running && ReferenceEquals(_tx, session);
        while (Mine())
        {
            int n;
            try { n = _t.Read(buf, 0, buf.Length, 50); }
            catch (Exception ex)
            {
                if (Mine()) { _broken = true; Fault($"{Name}: lettura non riuscita ({ex.Message})"); }
                break;
            }
            if (n <= 0) continue;
            var chunk = new byte[n];
            Buffer.BlockCopy(buf, 0, chunk, 0, n);
            Trace?.Invoke("RX " + Hex(chunk));
            if (RxFilter is { } flt) { try { chunk = flt(chunk); } catch { } if (chunk.Length == 0) continue; }
            try { DataReceived?.Invoke(chunk); } catch { /* un iscritto difettoso non deve fermare gli altri */ }
        }
    }

    void Fault(string msg)
    {
        LastError = msg;
        try { Faulted?.Invoke(msg); } catch { }
    }

    public static string Hex(byte[] d) => d.Length > 64 ? BitConverter.ToString(d, 0, 64).Replace('-', ' ') + " …" : BitConverter.ToString(d).Replace('-', ' ');

    public void Dispose() { Close(); _t.Dispose(); }
}
