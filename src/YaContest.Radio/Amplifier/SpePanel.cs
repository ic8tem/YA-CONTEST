// YA-CONTEST — GPL-3.0-or-later
// Comandi del pannello SPE Expert: quando si possono dare, un tasto alla volta senza mai ripeterlo se non si sa com'è andato, e
// l'accensione dal PC.
//
// ACCENSIONE. Il documento SPE (Application Programmer's Guide 1.1) non ne parla. I fatti vengono dagli appunti di Craig Magee M9XDT
// (ExpertRF, docs/REMOTE_POWER.md, https://github.com/Craig-M-M9XDT/ExpertRF; solo i fatti, nessun codice): su un 2K-FA collegato con
// l'USB ha funzionato, una volta, DTR su e giù, poi RTS su per un secondo, poi RTS giù con DTR su, e la porta richiusa; l'Expert ha
// risposto 1,7 secondi dopo l'inizio. Per 1.3K-FA e 1.5K-FA c'è la segnalazione di un altro radioamatore; col Taurus 1.0K non si fa.
// Le durate dei tratti brevi non sono scritte: 100 ms è una scelta nostra. MAI PROVATA DA NOI SU UN AMPLIFICATORE VERO.
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

public enum SpeAction { Operate, Standby, Tune, Antenna, Input, PowerLevel, Backlight, PowerOff }

public static class SpePanelRules
{
    /// <summary>Taurus 1.0K: M9XDT vi tiene spenti i comandi che toccano la radiofrequenza e l'accensione, non confermati.</summary>
    public static bool Reduced(string model) => model == SpeExpertProtocol.ModelName("10T");

    /// <summary>Perché il comando adesso non si può dare; vuoto = si può.</summary>
    /// <param name="onAir">La radio trasmette (dal programma, col pedale o dal microfono).</param>
    public static string WhyNot(SpeAction a, SpeExpertStatus s, bool onAir)
    {
        if (Reduced(s.Model) && a is not (SpeAction.Operate or SpeAction.Standby or SpeAction.Backlight)) return "sul Taurus 1.0K questo comando non è confermato: usa il pannello dell'amplificatore";
        if (a is SpeAction.Backlight or SpeAction.Standby) return "";   // lo STBY toglie potenza: sempre
        if (s.Transmitting || onAir) return "solo in ricezione";
        if (a == SpeAction.Tune && s.Operate) return "TUNE solo in STBY";
        return "";
    }

    /// <summary>Potenza nominale per la scala dello strumento (W).</summary>
    public static double RatedW(string model) => model.Contains("2K") ? 2000 : model.Contains("1.3K") ? 1300 : model.Contains("1.0K") ? 1000 : 1500;
}

public sealed partial class SpeExpertAmplifier
{
    /// <summary>La radio trasmette senza il programma (pedale, microfono): lo dice il CAT. L'amplificatore da solo lo sa in ritardo.</summary>
    public Func<bool> RadioOnAir { get; set; } = () => false;
    /// <summary>Trasmette, o sta per farlo, il programma. Non ferma i cambi di banda: quelli prima del PTT li governa chi lo chiude.</summary>
    public Func<bool> ProgramOnAir { get; set; } = () => false;

    /// <summary>Si trasmette, per quel che se ne sa fuori dall'amplificatore.</summary>
    public bool OnAir => Is(RadioOnAir) || Is(ProgramOnAir);

    static bool Is(Func<bool> f) { try { return f(); } catch { return false; } }

    /// <summary>Attesa che lo stato mostri l'effetto di un tasto (ms).</summary>
    int EffectMs => Math.Max(Settings.ReplyTimeoutMs, 300) * 2;

    void Allow(SpeAction a, SpeExpertStatus s)
    {
        var why = SpePanelRules.WhyNot(a, s, OnAir);
        if (why.Length > 0) throw new InvalidOperationException(why);
    }

    /// <summary>Lo stato di adesso, mai quello vecchio: un tasto che commuta, dato su uno stato vecchio, farebbe il contrario.</summary>
    SpeExpertStatus Fresh()
    {
        for (int i = 0; i < 2; i++) if (PollOrNull(true) is { } s) return s;
        throw new IOException("l'Expert non risponde: comando non mandato");
    }

    /// <summary>
    /// Preme un tasto UNA volta e aspetta che lo stato lo mostri. Se l'effetto non si vede lancia: premerlo ancora potrebbe farlo valere due volte.
    /// </summary>
    SpeExpertStatus Press(byte code, string what, Func<SpeExpertStatus, bool> done)
    {
        bool ack = Key(code);
        var until = DateTime.UtcNow.AddMilliseconds(EffectMs);
        while (true)
        {
            if (PollOrNull(true) is { } s && done(s)) return s;
            if (DateTime.UtcNow >= until) throw new IOException($"{what}: " + (ack ? "l'Expert ha ricevuto il tasto ma lo stato non è cambiato" : "l'Expert non ha confermato il tasto") + ". Non lo ripeto: guarda il suo display");
            Thread.Sleep(20);
        }
    }

    void SetMode(bool operate)
    {
        var s = Fresh();
        if (s.Operate != operate) Press(SpeExpertProtocol.Operate, operate ? "OPER" : "STBY", x => x.Operate == operate);
    }

    /// <summary>OPER dal pannello: solo in ricezione (lo STBY è <see cref="Standby"/>, sempre).</summary>
    public Task PanelOperate() => _w.Run(() => { Allow(SpeAction.Operate, Fresh()); SetMode(true); });

    /// <summary>Accordo dell'ATU: solo in ricezione e in STBY. Conta la conferma del tasto: lo stato non dice che l'accordo è partito.</summary>
    public Task PanelTune() => _w.Run(() =>
    {
        Allow(SpeAction.Tune, Fresh());
        if (!Key(SpeExpertProtocol.Tune)) throw new IOException("TUNE: l'Expert non ha confermato il tasto. Non lo ripeto: guarda il suo display");
    });

    public Task PanelAntenna() => _w.Run(() =>
    {
        var s = Fresh(); Allow(SpeAction.Antenna, s);
        Press(SpeExpertProtocol.Antenna, "Antenna", x => x.TxAntenna != s.TxAntenna || x.RxAntenna != s.RxAntenna);
    });

    public Task PanelInput() => _w.Run(() =>
    {
        var s = Fresh(); Allow(SpeAction.Input, s);
        Press(SpeExpertProtocol.Input, "Ingresso", x => x.Input != s.Input);
    });

    /// <summary>Livello di potenza 'L', 'M' o 'H', un passo alla volta; fra un passo e l'altro si ricontrolla che non si trasmetta.</summary>
    public Task PanelPower(char level) => _w.Run(() => StepPower(level, panel: true));

    void StepPower(char level, bool panel)
    {
        level = char.ToUpperInvariant(level);
        if (level is not ('L' or 'M' or 'H')) throw new ArgumentException("livello di potenza: L, M o H");
        var s = Fresh();
        for (int i = 0; i < 3 && s.PowerLevel != level; i++)
        {
            if (panel) Allow(SpeAction.PowerLevel, s);
            var was = s.PowerLevel;
            s = Press(SpeExpertProtocol.Power, "Potenza", x => x.PowerLevel != was);
        }
        if (s.PowerLevel != level) throw new IOException($"l'Expert non è passato al livello {level}");
    }

    public Task PanelBacklight(bool on) => _w.Run(() =>
    {
        if (!Key(on ? SpeExpertProtocol.BacklightOn : SpeExpertProtocol.BacklightOff)) throw new IOException("Luce del display: l'Expert non ha confermato il tasto");
    });

    /// <summary>Spegne l'amplificatore (tasto OFF), solo in ricezione. Dopo non risponde più.</summary>
    public Task PanelPowerOff() => _w.Run(() => { Allow(SpeAction.PowerOff, Fresh()); Key(SpeExpertProtocol.SwitchOff); });

    // ------------------------------------------------------------------ accensione

    readonly object _powerLock = new();
    volatile bool _disposed;
    /// <summary>Attesa massima della prima risposta dopo l'impulso (ms).</summary>
    public int PowerOnWaitMs { get; init; } = 10_000;
    /// <summary>Durata dell'impulso su RTS (ms).</summary>
    public int PowerOnPulseMs { get; init; } = 1000;

    /// <summary>Perché da qui non si può accendere; vuoto = si può tentare.</summary>
    public string WhyNoPowerOn => !_port.HasControlLines ? "serve il cavo USB: per rete non si può accendere"
        : SpePanelRules.Reduced(Current.Model) ? "il Taurus 1.0K non si accende dal programma"
        : _port.RefCount > 1 ? "la porta è usata anche da un'altra funzione del programma" : "";

    /// <summary>
    /// Accensione dal PC: un solo impulso su DTR/RTS, mai da solo e mai ripetuto. Prima si controlla che l'Expert sia davvero muto, perché
    /// su uno acceso l'impulso non si sa che cosa faccia. Finisce quando l'Expert risponde; se non risponde lo dice.
    /// </summary>
    public Task PowerOnAsync() => Task.Run(() =>
    {
        if (!Monitor.TryEnter(_powerLock)) throw new InvalidOperationException("accensione già in corso");
        try
        {
            if (WhyNoPowerOn is { Length: > 0 } no) throw new InvalidOperationException(no);
            if (Connection == DeviceStatus.Connected) throw new InvalidOperationException("l'Expert risponde già: è acceso");
            _w.Stop();   // la porta la si usa da qui
            try
            {
                bool answers = true;
                try { DoConnect(); }
                catch (IOException) when (_port.IsOpen) { answers = PollOrNull(false) != null || PollOrNull(false) != null; }   // aperta ma muta tre volte: è spento
                finally { DoDisconnect(); }
                if (answers) throw new InvalidOperationException("l'Expert risponde già: è acceso");
                Trace?.Invoke("accensione: DTR su, giù, RTS su " + PowerOnPulseMs + " ms, DTR su con RTS giù");
                try
                {
                    _port.Dtr = true; Thread.Sleep(100);
                    _port.Dtr = false; Thread.Sleep(100);
                    _port.Rts = true; Thread.Sleep(PowerOnPulseMs);
                    _port.Dtr = true; _port.Rts = false; Thread.Sleep(100);
                }
                finally { _port.Rts = false; _port.Dtr = false; }   // mai lasciate alte: il tasto OFF dell'amplificatore potrebbe non valere più
                _port.Close();
            }
            finally { if (!_disposed) _ = _w.Start(CancellationToken.None).ContinueWith(t => _ = t.Exception, TaskContinuationOptions.OnlyOnFaulted); }
            for (var until = DateTime.UtcNow.AddMilliseconds(PowerOnWaitMs); DateTime.UtcNow < until; Thread.Sleep(50))
                if (Connection == DeviceStatus.Connected) return;
            throw new IOException("impulso mandato, ma l'Expert non risponde: guarda se si è acceso. Non lo ripeto da solo");
        }
        finally { Monitor.Exit(_powerLock); }
    });
}
