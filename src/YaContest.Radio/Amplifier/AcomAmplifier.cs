// YA-CONTEST — GPL-3.0-or-later
// Controllo degli amplificatori ACOM dalla porta RS-232: famiglia a stato solido (600S, 700S, 1200S, 1400S, 2020S,
// 500S) e ACOM 2000A a valvole. Ciclo di lettura, conferme, ricollegamento e accensione portati/adattati da
// danohman/acom-controller, src/link.rs (GPL-3.0-or-later, https://github.com/danohman/acom-controller, commit ad1e38e).
//
// ── RIASSUNTO DEL PROTOCOLLO ──────────────────────────────────────────────────────────────────────────────────────
// AMPLIFICATORI A STATO SOLIDO (fonte: documento ufficiale ACOM "RS-232 Serial Communication Protocol Description for
// ACOM solid-state amplifiers", 2ª edizione R01, gennaio 2026; copia in danohman/acom-controller/doc).
//  • Porta: 9600 baud, 8N1, nessun controllo di flusso. Pausa di 20 ms fra un messaggio e l'altro.
//  • Trama binaria: 0x55 | indirizzo | lunghezza N+1 (tutti i byte, inizio e somma compresi) | dati | somma.
//    Somma = 256 − (somma dei byte precedenti & 0xFF): la somma di tutta la trama vale 0 mod 256.
//  • Ogni messaggio mandato dall'amplificatore va confermato con 0x86 <indirizzo ricevuto>, altrimenti viene
//    ripetuto (scartato dopo il 5° tentativo). YA-CONTEST conferma tutto, compresa la telemetria ciclica.
//  • Telemetria: con 0x92 (abilita) l'amplificatore manda di continuo il messaggio 0x2F (72 byte): stato
//    (nibble alto: 5 STANDBY, 6 OPERATE/RX, 7 OPERATE/TX, 8 accordo ATU, A spegnimento…), temperature in kelvin,
//    potenza d'ingresso [W×10], diretta [W], riflessa [W], ROS [×100], dissipazione, +5 V [mV], +26 V [V×10],
//    alta tensione HV1 [V×10], corrente di drain ID1 [mA; mA/10 sul 2020S], frequenza [kHz; sopra 54005 si
//    aggiungono 10000 per i 4 m], codice e parametro dell'allarme mostrato sul display (0 = nessuno), ventola 0…4,
//    canale LPF. Tutti i numeri a 16 bit sono little-endian.
//  • Altri messaggi su richiesta (0x81 cmd 0x01): 0x11 modello/firmware/numero di serie, 0x27 banda e antenna
//    (mandato anche a ogni cambio di banda), 0x21 errori attivi (11 parole a bit: codice = parola×16 + bit).
//  • Comandi 0x81 [cmd][par alto][par basso][0]: 0x02 cambio di stato (05 STANDBY, 06 OPERATE, 0A spegnimento),
//    0x08 azzera i guasti lievi, 0x09 banda esatta (par alto = banda, par basso 0x8F) / successiva / precedente,
//    0x0E accordo ATU. Accensione: non c'è un comando, si alza DTR e/o RTS della porta (impulso; con l'opzione
//    "ON_BTN pulses" di serie impulso lungo = accensione, corto = spegnimento).
//  • Differenze fra modelli: 500S ha la banda 12 (4 m); 2020S manda ID1 in decine di mA; la seconda PAM (PAM2,
//    HV2, ID2) è "non usata" sui modelli attuali; 1400S aggiunto nella revisione 1.9 del documento.
// ACOM 2000A (fonte: "ACOM2000A Local Network Control", PDF in jmeloranta/acom2000; fatti confermati da
// jmeloranta/acom2000 e dh1tw/acom2000, senza licenza: solo fatti, nessun codice).
//  • Porta: 1200 baud, 8N1. Rete testuale del telecomando: [destinatario][mittente][comando][dati][NUL];
//    amplificatore 'A' (0x41), PC 'q' (0x71), 0xFF = tutti. Numeri a nibble ASCII '0'…'?'. Nessuna somma.
//  • Comandi: "O" OPERATE, "S" STANDBY, "0" spegnimento, "W7" segmento/banda (risposta W1…), "Muv" sessione di
//    misura di due grandezze (i diretta, t riflessa, p corrente anodica, l alta tensione, x/y temperature…),
//    "MM" fine misura. Messaggi automatici: O/S, 1…4 accensione/spegnimento, Exx yy guasto, V0…4 avvisi,
//    I temperatura (barre ×10 °C), U spie del telecomando, byte 0x80…0x90 / 0xA0…0xA8 barre di potenza.
//  • Accensione: DTR+RTS alti per circa 3 s. Cambio di banda: lo fa l'amplificatore da solo dalla frequenza di
//    pilotaggio (non c'è un comando di banda semplice).
// ──────────────────────────────────────────────────────────────────────────────────────────────────────────────────
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO.Ports;
using YaContest.Radio.Ports;

namespace YaContest.Radio.Amplifier;

/// <summary>Famiglia di protocollo.</summary>
public enum AcomFamily
{
    /// <summary>600S, 700S, 1200S, 1400S, 2020S, 500S: protocollo binario a 9600 baud.</summary>
    SolidState,
    /// <summary>ACOM 2000A: rete testuale del telecomando a 1200 baud.</summary>
    Acom2000A,
}

/// <summary>Linee della porta usate per accendere l'amplificatore.</summary>
public enum AcomPowerLines { None, Dtr, Rts, Both }

/// <summary>Impostazioni dell'amplificatore ACOM.</summary>
public sealed record AcomSettings
{
    /// <summary>Porta seriale (COM3, /dev/ttyUSB0…).</summary>
    public string PortName { get; init; } = "";
    public AcomFamily Family { get; init; } = AcomFamily.SolidState;
    /// <summary>Velocità; 0 = quella del protocollo (9600 per gli S, 1200 per il 2000A).</summary>
    public int Baud { get; init; }
    /// <summary>Linee per l'accensione da computer.</summary>
    public AcomPowerLines PowerOnLines { get; init; } = AcomPowerLines.Both;
    /// <summary>Durata dell'impulso di accensione in ms; 0 = 1000 per gli S, 3000 per il 2000A.</summary>
    public int PowerOnPulseMs { get; init; }
    /// <summary>Lascia alte le linee di accensione finché la porta resta aperta (cavi che alimentano l'ingresso ON).</summary>
    public bool HoldPowerLines { get; init; }
    /// <summary>Solo S: cambia banda sull'amplificatore quando cambia la banda della radio (mai durante la trasmissione).</summary>
    public bool FollowRigBand { get; init; } = true;
    /// <summary>Solo S: invece del comando di banda passa la frequenza con il messaggio 0xB0 (sperimentale per ACOM).</summary>
    public bool UseCatFrequencyMessage { get; init; }
    /// <summary>Solo 2000A: coppie di grandezze misurate a rotazione (lettere "Muv"), es. "it" o "it,pl,xy".</summary>
    public string Acom2000AMeasure { get; init; } = "it,pl,xy";
    /// <summary>Senza messaggi per questo tempo l'amplificatore è considerato spento o scollegato (ms).</summary>
    public int SilenceTimeoutMs { get; init; } = 3000;
    /// <summary>Dopo questo tempo senza nessuna risposta compare «Amplificatore non risponde: è acceso?» (ms).</summary>
    public int NoAnswerMs { get; init; } = 5000;
    /// <summary>Solo 2000A: durata del riscaldamento delle valvole (s). Manuale ACOM 2000A, par. 4.1: 2,5 minuti
    /// (più breve se l'amplificatore si riaccende entro un minuto). Il conto alla rovescia è una stima: OPER si sblocca
    /// solo quando l'amplificatore conferma l'alta tensione.</summary>
    public int WarmupSeconds { get; init; } = 150;
    /// <summary>Solo 2000A: alta tensione misurata (V) sopra la quale l'alta tensione è considerata presente.</summary>
    public double HighVoltageMinV { get; init; } = 1000;

    public int EffectiveBaud => Baud > 0 ? Baud : Family == AcomFamily.Acom2000A ? Acom2000AProtocol.Baud : 9600;
    public int EffectivePulseMs => PowerOnPulseMs > 0 ? PowerOnPulseMs : Family == AcomFamily.Acom2000A ? 3000 : 1000;
    public SerialSettings Serial => new(EffectiveBaud, Parity.None, 8, StopBits.One);
}

/// <summary>Fotografia dello stato dell'amplificatore (immutabile: si può passare al thread grafico così com'è).</summary>
public sealed record AcomStatus
{
    public DeviceStatus Connection { get; init; } = DeviceStatus.Disconnected;
    /// <summary>L'amplificatore risponde (porta aperta e messaggi validi arrivati da poco).</summary>
    public bool Responding { get; init; }
    public AcomFamily Family { get; init; }
    public AcomModel Model { get; init; }
    public string ModelName => AcomInfo.Name(Model);
    public AcomMode Mode { get; init; } = AcomMode.Unknown;
    public string ModeText => AcomInfo.ModeText(Mode);
    public bool IsOperate => Mode is AcomMode.OperateRx or AcomMode.OperateTx;
    public bool IsTransmitting => Mode == AcomMode.OperateTx;
    /// <summary>Solo S: OPERATE/TX consentito dall'amplificatore.</summary>
    public bool? TxAllowed { get; init; }
    public int? Band { get; init; }
    public string BandName => Band is { } b && AcomInfo.Band(Model == AcomModel.Unknown && Family == AcomFamily.Acom2000A ? AcomModel.Acom2000A : Model, b) is { } x ? x.Name : "";
    public int? Antenna { get; init; }
    public int? FrequencyKhz { get; init; }
    /// <summary>Pilotaggio (W).</summary>
    public double? DriveW { get; init; }
    public double ForwardW { get; init; }
    public double ReflectedW { get; init; }
    public double? Swr { get; init; }
    /// <summary>Temperatura principale (°C): PAM1 negli S, la più alta delle due valvole nel 2000A.</summary>
    public double? TemperatureC { get; init; }
    /// <summary>Alta tensione (V): drain HV1 negli S, anodica nel 2000A.</summary>
    public double? HighVoltageV { get; init; }
    /// <summary>Corrente (A): drain ID1 negli S, anodica nel 2000A.</summary>
    public double? CurrentA { get; init; }
    public double? Supply26V { get; init; }
    public double? DissipationW { get; init; }
    /// <summary>Velocità della ventola 0…4 (solo S).</summary>
    public int? FanSpeed { get; init; }
    public int? LpfChannel { get; init; }
    /// <summary>Allarme mostrato ora sul display dell'amplificatore (null = nessuno).</summary>
    public AcomFault? Alarm { get; init; }
    /// <summary>Tutti gli errori attivi noti (S: messaggio 0x21).</summary>
    public IReadOnlyList<AcomFault> Faults { get; init; } = Array.Empty<AcomFault>();
    public string Firmware { get; init; } = "";
    public string SerialNumber { get; init; } = "";
    public int? HardFaultCount { get; init; }
    // solo 2000A
    public double? GridCurrentMa { get; init; }
    public double? ScreenCurrentMa { get; init; }
    public double? FilamentV { get; init; }
    public double? MainsV { get; init; }
    public double? GainDb { get; init; }
    /// <summary>Solo 2000A: riscaldamento delle valvole in corso (dall'accensione fino alla conferma dell'alta tensione).</summary>
    public bool WarmingUp { get; init; }
    /// <summary>Secondi stimati alla fine del riscaldamento (0 = tempo scaduto, si aspetta la conferma dell'alta tensione).</summary>
    public int? WarmupRemainingS { get; init; }
    /// <summary>Solo 2000A: alta tensione confermata dall'amplificatore (messaggio «HV ON», OPERATE o misura); null = non nota.</summary>
    public bool? HighVoltageOn { get; init; }
    /// <summary>Spento ma con le ventole che raffreddano le valvole (2000A: messaggio 3).</summary>
    public bool Cooling { get; init; }
    /// <summary>Secondi passati dall'inizio del raffreddamento.</summary>
    public int? CoolingElapsedS { get; init; }
    /// <summary>OPER non consentito ora (2000A: alta tensione non ancora confermata).</summary>
    public bool OperateLocked { get; init; }
    /// <summary>Nessuna risposta da almeno <see cref="AcomSettings.NoAnswerMs"/>: forse è spento.</summary>
    public bool NoAnswer { get; init; }
    public DateTime UpdatedUtc { get; init; }

    internal bool SameAs(AcomStatus o) =>
        this with { Faults = Array.Empty<AcomFault>(), UpdatedUtc = default } == o with { Faults = Array.Empty<AcomFault>(), UpdatedUtc = default }
        && Faults.SequenceEqual(o.Faults);
}

/// <summary>
/// Amplificatore ACOM su porta seriale. Tutte le operazioni sull'apparecchio avvengono su un thread di lavoro
/// (<see cref="DeviceWorker"/>): conferme entro pochi ms, pausa di 20 ms fra i messaggi, ricollegamento automatico
/// se la porta cade, nuove richieste ogni 3 s finché l'amplificatore tace (spento). Gli eventi arrivano dal thread di
/// lavoro: l'interfaccia deve passare al proprio thread.
/// </summary>
public sealed class AcomAmplifier : IDisposable
{
    readonly Engine _w;
    readonly Func<SharedPort> _portFactory;
    readonly ConcurrentQueue<byte[]> _rx = new();
    readonly object _statusLock = new();
    SharedPort? _port;
    AcomStatus _status;

    // stato del thread di lavoro
    readonly AcomFrameDecoder _dec = new();
    readonly Acom2000ADecoder _dec2 = new();
    readonly Stopwatch _clock = Stopwatch.StartNew();
    long _nextTxMs, _lastRxMs = -1, _lastPokeMs, _lastByteMs, _connectMs;
    int _lastAlarm;
    List<AcomFault> _faults = new();
    double _rigKhz; bool _rigChanged;
    int _lastBandSent = -1; long _lastBandSentMs = -100000;
    double _lastCatKhz;
    // 2000A
    readonly string[] _measure;
    int _measureIdx; long _measureStartMs, _lastMeasureRxMs; bool _rcuMeasuring;
    double? _t2Front, _t2Rear; int _ledFwd;
    // riscaldamento, alta tensione, raffreddamento, nessuna risposta
    long _warmStartMs = -1, _coolStartMs = -1, _heardSinceMs = -1;
    bool? _hv;
    bool _powerOffRequested, _offByCommand, _noAnswerRaised;

    /// <param name="settings">Impostazioni.</param>
    /// <param name="portFactory">Facoltativo (prove, porte TCP): restituisce una <see cref="SharedPort"/> già acquisita;
    /// alla chiusura l'amplificatore chiama <see cref="SharedPort.Release"/>. Di serie la porta seriale dal gestore comune.</param>
    public AcomAmplifier(AcomSettings settings, Func<SharedPort>? portFactory = null)
    {
        Settings = settings;
        _portFactory = portFactory ?? (() => SerialPortManager.Default.Acquire(settings.PortName, settings.Serial));
        _status = new AcomStatus { Family = settings.Family, Model = settings.Family == AcomFamily.Acom2000A ? AcomModel.Acom2000A : AcomModel.Unknown };
        _measure = settings.Acom2000AMeasure.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Length == 2 && Acom2000AProtocol.MeasureBytes(p[0]) > 0 && Acom2000AProtocol.MeasureBytes(p[1]) > 0).ToArray();
        if (_measure.Length == 0) _measure = new[] { "it" };
        _w = new Engine(this) { PollIntervalMs = settings.Family == AcomFamily.Acom2000A ? 50 : 20, ReconnectDelayMs = 3000 };
        _w.StatusChanged += (s, e) =>
        {
            Publish(st => st with { Connection = s, Responding = s == DeviceStatus.Connected && st.Responding });
            try { ConnectionChanged?.Invoke(s, e); } catch { }
        };
    }

    public AcomSettings Settings { get; }
    /// <summary>Ultimo stato noto.</summary>
    public AcomStatus Status { get { lock (_statusLock) return _status; } }
    public DeviceStatus Connection => _w.Status;
    public string LastError => _w.LastError;
    /// <summary>Pausa minima fra due messaggi spediti (ms); 20 secondo il protocollo.</summary>
    public int MessageGapMs { get; set; } = 20;
    /// <summary>Intervallo fra le nuove richieste mentre l'amplificatore tace (ms).</summary>
    public int PokeIntervalMs { get; set; } = 3000;
    /// <summary>Solo 2000A: durata di ogni sessione di misura prima di passare alla coppia successiva (ms).</summary>
    public int MeasureRotationMs { get; set; } = 1000;
    /// <summary>Attesa prima di riaprire la porta dopo un errore (ms).</summary>
    public int ReconnectDelayMs { get => _w.ReconnectDelayMs; set => _w.ReconnectDelayMs = value; }
    /// <summary>Trame scartate per somma di controllo sbagliata (solo S).</summary>
    public long ChecksumErrors => _dec.Errors;

    /// <summary>Nuovo stato (telemetria, modo, banda, allarmi): solo quando qualcosa cambia.</summary>
    public event Action<AcomStatus>? StatusChanged;
    /// <summary>Nuovo allarme o guasto comparso.</summary>
    public event Action<AcomFault>? Fault;
    /// <summary>Nessuna risposta per <see cref="AcomSettings.NoAnswerMs"/> (una volta per ogni silenzio; non dopo uno spegnimento da comando).</summary>
    public event Action? NoAnswer;
    /// <summary>Stato della porta (collegato, collegamento…, errore con il messaggio in italiano).</summary>
    public event Action<DeviceStatus, string>? ConnectionChanged;
    /// <summary>Registro di diagnosi.</summary>
    public Action<string>? Trace { get => _w.Trace; set => _w.Trace = value; }

    /// <summary>Apre la porta e avvia il ciclo; finisce quando la porta è aperta (o al primo errore, dopo il quale si ritenta da soli).</summary>
    public Task StartAsync(CancellationToken ct = default) => _w.Start(ct);
    public void Stop() => _w.Stop();
    public void Dispose() => _w.Dispose();

    // ── comandi ──────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>OPERATE. Sul 2000A è rifiutato finché l'amplificatore non conferma l'alta tensione (riscaldamento).</summary>
    public Task OperateAsync() => _w.Run(() =>
    {
        if (Is2000A && !OperateAllowed(_clock.ElapsedMilliseconds)) throw new InvalidOperationException(OperateLockedText(_clock.ElapsedMilliseconds));
        Send(Is2000A ? Acom2000AProtocol.Operate() : AcomCommands.Operate());
    });
    public Task StandbyAsync() => _w.Run(() => Send(Is2000A ? Acom2000AProtocol.Standby() : AcomCommands.Standby()));
    public Task SetOperateAsync(bool operate) => operate ? OperateAsync() : StandbyAsync();
    /// <summary>Spegnimento da comando (procedura dell'amplificatore, con raffreddamento).</summary>
    public Task PowerOffAsync() => _w.Run(() =>
    {
        Send(Is2000A ? Acom2000AProtocol.PowerOff() : AcomCommands.PowerOff());
        _powerOffRequested = true; _offByCommand = true; _warmStartMs = -1;
        if (Settings.HoldPowerLines) SetPowerLines(false);
    });

    /// <summary>Accensione con le linee DTR/RTS (impulso, o linee lasciate alte con <see cref="AcomSettings.HoldPowerLines"/>).</summary>
    public Task PowerOnAsync() => _w.Run(() =>
    {
        var p = _port ?? throw new IOException("porta dell'amplificatore non aperta");
        if (Settings.PowerOnLines == AcomPowerLines.None) throw new InvalidOperationException("accensione da computer non configurata (linee DTR/RTS: nessuna)");
        if (!p.HasControlLines) throw new IOException($"{p.Name}: collegamento di rete senza linee DTR/RTS, l'accensione da computer non è possibile");
        // le linee partono basse per avere un fronte di salita pulito
        p.Dtr = false; p.Rts = false;
        Thread.Sleep(300);
        SetPowerLines(true);
        // riscaldamento stimato da ora; il messaggio «1» (POWER ON) dell'amplificatore lo fa ripartire dal suo istante
        _offByCommand = false; _powerOffRequested = false; _noAnswerRaised = false;
        if (Is2000A && _warmStartMs < 0) { _warmStartMs = _clock.ElapsedMilliseconds; _hv = false; _coolStartMs = -1; }
        if (Settings.HoldPowerLines) return;
        Thread.Sleep(Settings.EffectivePulseMs);
        SetPowerLines(false);
    });

    /// <summary>Azzera i guasti lievi (S). Sul 2000A non c'è un comando: si torna in STANDBY.</summary>
    public Task ResetErrorsAsync() => _w.Run(() =>
    {
        if (Is2000A) Send(Acom2000AProtocol.Standby());
        else { Send(AcomCommands.ClearSoftFaults()); Send(AcomCommands.Request(AcomAddr.ErrorCodes)); }
        _faults = new List<AcomFault>();
        Publish(s => s with { Faults = Array.Empty<AcomFault>() });
    });

    /// <summary>Banda esatta (numero ACOM 1…11, 12 = 4 m sul 500S). Non durante la trasmissione. Non disponibile sul 2000A.</summary>
    public Task SetBandAsync(int band) => _w.Run(() =>
    {
        Require2000ANot("il cambio di banda da computer");
        int max = AcomInfo.MaxBand(Status.Model);
        if (band < 1 || band > max) throw new ArgumentOutOfRangeException(nameof(band), $"banda ACOM {band} non valida (1…{max})");
        if (Status.IsTransmitting) throw new InvalidOperationException("l'amplificatore sta trasmettendo: la banda si cambia in ricezione");
        Send(AcomCommands.SetBand(band));
        _lastBandSent = band; _lastBandSentMs = _clock.ElapsedMilliseconds;
    });

    public Task NextBandAsync() => _w.Run(() => { Require2000ANot("il cambio di banda da computer"); Send(AcomCommands.NextBand()); });
    public Task PreviousBandAsync() => _w.Run(() => { Require2000ANot("il cambio di banda da computer"); Send(AcomCommands.PreviousBand()); });
    /// <summary>Antenna 1…4 (selettore/accordatore ACOM).</summary>
    public Task SetAntennaAsync(int antenna) => _w.Run(() => { Require2000ANot("la scelta dell'antenna"); Send(AcomCommands.SetAntenna(Math.Clamp(antenna, 1, 4))); });
    /// <summary>Accordo completo dell'ATU ACOM.</summary>
    public Task AtuTuneAsync() => _w.Run(() => { Require2000ANot("l'accordo ATU da computer"); Send(AcomCommands.AtuFullTune()); });

    /// <summary>
    /// Frequenza della radio (kHz), da chiamare a ogni cambio di frequenza del CAT. Con <see cref="AcomSettings.FollowRigBand"/>
    /// l'amplificatore S viene portato sulla banda giusta appena non trasmette. Non blocca.
    /// </summary>
    public void SetRigFrequencyKhz(double khz)
    {
        if (khz <= 0) return;
        lock (_statusLock) { _rigKhz = khz; _rigChanged = true; }
    }

    // ── interno ──────────────────────────────────────────────────────────────────────────────────────────────────

    bool Is2000A => Settings.Family == AcomFamily.Acom2000A;

    /// <summary>
    /// 2000A: OPER solo con l'alta tensione confermata. Se non se ne sa nulla (né «1» né «2» né una misura) ma
    /// l'amplificatore risponde da più del tempo di riscaldamento, il riscaldamento è per forza finito.
    /// </summary>
    bool OperateAllowed(long now)
    {
        if (!Is2000A) return true;
        if (_hv == true) return true;
        if (_hv == false || _warmStartMs >= 0) return false;
        return _heardSinceMs >= 0 && now - _heardSinceMs >= Settings.WarmupSeconds * 1000L;
    }

    string OperateLockedText(long now)
    {
        if (_warmStartMs >= 0)
        {
            int left = WarmupLeft(now);
            return left > 0
                ? $"ACOM 2000A in riscaldamento (ancora {left / 60}:{left % 60:00}): OPER si abilita quando l'amplificatore conferma l'alta tensione"
                : "ACOM 2000A: riscaldamento finito, si aspetta la conferma dell'alta tensione dall'amplificatore prima di OPER";
        }
        if (_coolStartMs >= 0 || _offByCommand) return "ACOM 2000A spento o in raffreddamento: OPER non disponibile";
        return "ACOM 2000A: alta tensione non ancora confermata dall'amplificatore, OPER bloccato";
    }

    int WarmupLeft(long now) => _warmStartMs < 0 ? 0 : (int)Math.Max(0, Math.Ceiling(Settings.WarmupSeconds - (now - _warmStartMs) / 1000.0));

    /// <summary>Riscaldamento, raffreddamento, alta tensione e «non risponde» nello stato pubblicato (thread di lavoro).</summary>
    void PublishPhase(long now, bool responding)
    {
        bool locked = Is2000A && !OperateAllowed(now);
        bool noAnswer = now - (_lastRxMs >= 0 ? _lastRxMs : _connectMs) >= Settings.NoAnswerMs;
        int? left = _warmStartMs >= 0 ? WarmupLeft(now) : null;
        int? cool = _coolStartMs >= 0 ? (int)((now - _coolStartMs) / 1000) : null;
        bool? hv = _hv;
        Publish(s => s with
        {
            WarmingUp = left != null, WarmupRemainingS = left, HighVoltageOn = Is2000A ? hv : null,
            Cooling = cool != null, CoolingElapsedS = cool, OperateLocked = locked, NoAnswer = noAnswer && !responding,
        });
        if (noAnswer && !responding)
        {
            if (!_noAnswerRaised)
            {
                _noAnswerRaised = true;
                _w.Trace?.Invoke("ACOM: nessuna risposta dall'amplificatore");
                if (!_offByCommand) try { NoAnswer?.Invoke(); } catch { }
            }
        }
        else if (responding) _noAnswerRaised = false;
    }

    /// <summary>Alta tensione confermata (2000A): fine del riscaldamento.</summary>
    void HighVoltageConfirmed() { _hv = true; _warmStartMs = -1; _coolStartMs = -1; _offByCommand = false; _powerOffRequested = false; }
    void Require2000ANot(string what) { if (Is2000A) throw new NotSupportedException($"ACOM 2000A: {what} non è previsto dal protocollo (l'amplificatore segue da solo la frequenza di pilotaggio)"); }

    void SetPowerLines(bool level)
    {
        var p = _port; if (p == null || !p.HasControlLines) return;
        if (Settings.PowerOnLines is AcomPowerLines.Dtr or AcomPowerLines.Both) p.Dtr = level;
        if (Settings.PowerOnLines is AcomPowerLines.Rts or AcomPowerLines.Both) p.Rts = level;
    }

    void Publish(Func<AcomStatus, AcomStatus> change)
    {
        AcomStatus now; bool changed;
        lock (_statusLock)
        {
            var old = _status;
            now = change(old) with { UpdatedUtc = DateTime.UtcNow };
            changed = !now.SameAs(old);
            _status = now;
        }
        if (changed) try { StatusChanged?.Invoke(now); } catch { }
    }

    void RaiseFault(AcomFault f)
    {
        _w.Trace?.Invoke($"ACOM allarme {f}");
        try { Fault?.Invoke(f); } catch { }
    }

    /// <summary>Spedisce una trama rispettando la pausa fra i messaggi (thread di lavoro).</summary>
    void Send(byte[] frame)
    {
        var p = _port ?? throw new IOException("porta dell'amplificatore non aperta");
        long wait = _nextTxMs - _clock.ElapsedMilliseconds;
        if (wait > 0) Thread.Sleep((int)wait);
        if (!p.WriteAsync(frame).Wait(2000)) throw new IOException($"{p.Name}: scrittura bloccata");
        // tempo di trasmissione dei byte (10 bit ciascuno) + pausa del protocollo
        _nextTxMs = _clock.ElapsedMilliseconds + frame.Length * 10000L / Settings.EffectiveBaud + MessageGapMs;
    }

    void OnData(byte[] d) => _rx.Enqueue(d);
    void OnPortFault(string msg) => _w.Reconnect(msg);

    void Connect()
    {
        var p = _portFactory();
        _port = p;
        p.DataReceived += OnData;
        p.Faulted += OnPortFault;
        while (_rx.TryDequeue(out _)) { }
        _dec.Reset(); _dec2.Reset();
        _lastRxMs = -1; _lastAlarm = 0; _faults = new List<AcomFault>();
        _lastBandSent = -1; _rcuMeasuring = false; _measureIdx = 0;
        _nextTxMs = 0; _connectMs = _clock.ElapsedMilliseconds;
        _heardSinceMs = -1; _noAnswerRaised = false; _hv = null;
        if (Settings.HoldPowerLines && Settings.PowerOnLines != AcomPowerLines.None) SetPowerLines(true);
        Poke();
    }

    void Disconnect()
    {
        var p = _port; _port = null;
        if (p == null) return;
        p.DataReceived -= OnData;
        p.Faulted -= OnPortFault;
        try { if (Is2000A && p.IsOpen) p.WriteAsync(Acom2000AProtocol.EndMeasure()).Wait(500); } catch { }
        try { p.Release(); } catch { }
        Publish(s => s with { Responding = false });
    }

    /// <summary>Richieste di avvio: ripetute finché l'amplificatore tace.</summary>
    void Poke()
    {
        _lastPokeMs = _clock.ElapsedMilliseconds;
        if (Is2000A)
        {
            Send(Acom2000AProtocol.Identify());
            Send(Acom2000AProtocol.QuerySegment());
            StartMeasure();
        }
        else
        {
            Send(AcomCommands.TelemetryEnable(true));
            Send(AcomCommands.Request(AcomAddr.SystemInfo));
            Send(AcomCommands.Request(AcomAddr.BandInfo));
            Send(AcomCommands.Request(AcomAddr.ErrorCodes));
        }
    }

    void Poll()
    {
        long now = _clock.ElapsedMilliseconds;
        bool got = false;
        while (_rx.TryDequeue(out var chunk))
        {
            got = true; _lastByteMs = now;
            if (Is2000A) foreach (var m in _dec2.Push(chunk)) Handle2000A(m);
            else foreach (var f in _dec.Push(chunk)) HandleFrame(f);
        }
        // pausa sulla linea più lunga di una trama: un falso inizio non deve bloccare la decodifica
        if (!got && now - _lastByteMs > 150 && _dec.Pending > 0) foreach (var f in _dec.Flush()) HandleFrame(f);

        bool responding = _lastRxMs >= 0 && now - _lastRxMs < Settings.SilenceTimeoutMs;
        if (responding) { if (_heardSinceMs < 0) _heardSinceMs = _lastRxMs; }
        else _heardSinceMs = -1;
        PublishPhase(now, responding);
        if (!responding)
        {
            var cur = Status;
            if (cur.Responding || (cur.Mode != AcomMode.Off && now - _connectMs >= Settings.SilenceTimeoutMs)) Publish(s => s with { Responding = false, Mode = AcomMode.Off, ForwardW = 0, ReflectedW = 0, Swr = null, DriveW = null });
            if (now - _lastPokeMs >= PokeIntervalMs) Poke();
            return;
        }

        if (Is2000A) Poll2000A(now);
        else FollowBand(now);
    }

    void FollowBand(long now)
    {
        double khz; bool changed;
        lock (_statusLock) { khz = _rigKhz; changed = _rigChanged; }
        if (khz <= 0) return;
        var st = Status;
        if (st.Mode is AcomMode.OperateTx or AcomMode.Tuning or AcomMode.TurningOff or AcomMode.Init or AcomMode.Reset) return;
        if (Settings.UseCatFrequencyMessage)
        {
            if (changed && Math.Abs(khz - _lastCatKhz) >= 1)
            {
                Send(AcomCommands.CatFrequency((int)Math.Round(khz)));
                _lastCatKhz = khz;
            }
            lock (_statusLock) _rigChanged = false;
            return;
        }
        if (!Settings.FollowRigBand) return;
        var band = AcomInfo.BandForFrequency(st.Model, khz);
        if (band == null) return;
        if (st.Band == band.Number) { lock (_statusLock) _rigChanged = false; return; }
        // non ripetere lo stesso comando prima di 2 s (l'amplificatore conferma con il messaggio 0x27)
        if (_lastBandSent == band.Number && now - _lastBandSentMs < 2000) return;
        Send(AcomCommands.SetBand(band.Number));
        _lastBandSent = band.Number; _lastBandSentMs = now;
        lock (_statusLock) _rigChanged = false;
    }

    // ── stato solido ────────────────────────────────────────────────────────────────────────────────────────────

    void HandleFrame(AcomFrame f)
    {
        _lastRxMs = _clock.ElapsedMilliseconds;
        // ogni messaggio dell'amplificatore va confermato
        Send(AcomCommands.Ack(f.Address));
        switch (f.Address)
        {
            case AcomAddr.Telemetry when AcomTelemetry.Decode(f.Data) is { } t: OnTelemetry(t); break;
            case AcomAddr.SystemInfo when AcomSystemInfo.Decode(f.Data) is { } si:
                Publish(s => s with { Model = si.Model, Firmware = si.Firmware, SerialNumber = si.Serial, HardFaultCount = si.HardFaultCount, Responding = true });
                break;
            case AcomAddr.BandInfo when AcomBandInfo.Decode(f.Data) is { } bi:
                Publish(s => s with { Band = bi.Band, Antenna = bi.Antenna, Responding = true });
                break;
            case AcomAddr.ErrorCodes when f.Data.Length >= 22:
            {
                var words = new ushort[11];
                for (int i = 0; i < 11; i++) words[i] = (ushort)(f.Data[2 * i] | f.Data[2 * i + 1] << 8);
                var codes = AcomErrors.ActiveCodes(words);
                var list = codes.Select(c => AcomErrors.Fault(c)).ToList();
                foreach (var nf in list) if (!_faults.Any(x => x.Code == nf.Code)) RaiseFault(nf);
                _faults = list;
                Publish(s => s with { Faults = list.ToArray(), Responding = true });
                break;
            }
            case AcomAddr.Err when f.Data.Length >= 2:
                _w.Trace?.Invoke($"ACOM: comando rifiutato (ERR {f.Data[0] << 8 | f.Data[1]:X4})");
                break;
            case AcomAddr.BadMessage:
                _w.Trace?.Invoke("ACOM: l'amplificatore segnala un messaggio ricevuto male");
                break;
            default:
                Publish(s => s with { Responding = true });
                break;
        }
    }

    void OnTelemetry(AcomTelemetry t)
    {
        AcomFault? alarm = t.AlarmCode != 0 ? AcomErrors.Fault(t.AlarmCode, t.AlarmParameter) : null;
        if (t.AlarmCode != _lastAlarm)
        {
            if (alarm != null)
            {
                RaiseFault(alarm);
                // il messaggio 0x21 arriva da solo a ogni nuovo allarme; lo si chiede comunque per sicurezza
                Send(AcomCommands.Request(AcomAddr.ErrorCodes));
            }
            else _faults = new List<AcomFault>();   // allarme sparito dal display: elenco azzerato
            _lastAlarm = t.AlarmCode;
        }
        var faults = _faults.ToArray();
        Publish(s =>
        {
            var model = s.Model;
            int? band = s.Band;
            // senza il messaggio 0x27 la banda si ricava dalla frequenza misurata
            if (band == null && t.FrequencyKhz > 0 && AcomInfo.BandForFrequency(model, t.FrequencyKhz) is { } b) band = b.Number;
            return s with
            {
                Responding = true,
                Mode = t.Mode,
                TxAllowed = t.TxAccess,
                Band = band,
                FrequencyKhz = t.FrequencyKhz > 0 ? t.FrequencyKhz : s.FrequencyKhz,
                DriveW = t.InputW,
                ForwardW = t.ForwardW,
                ReflectedW = t.ReflectedW,
                Swr = t.Swr > 0 ? t.Swr : null,
                TemperatureC = t.Temp1C != 0 ? Math.Round(t.Temp1C, 1) : null,
                HighVoltageV = t.Hv1V,
                CurrentA = Math.Round(t.DrainCurrentA(model), 2),
                Supply26V = t.Vcc26V,
                DissipationW = t.Dissipation1W,
                FanSpeed = t.FanSpeed,
                LpfChannel = t.LpfChannel,
                Alarm = alarm,
                Faults = faults,
            };
        });
    }

    // ── ACOM 2000A ─────────────────────────────────────────────────────────────────────────────────────────────

    void StartMeasure()
    {
        var pair = _measure[_measureIdx % _measure.Length];
        Send(Acom2000AProtocol.Measure(pair[0], pair[1]));
        _measureStartMs = _clock.ElapsedMilliseconds;
    }

    void Poll2000A(long now)
    {
        if (_rcuMeasuring) return;   // il telecomando è in MEASURE: il PC non deve misurare
        if (_measure.Length > 1 && now - _measureStartMs >= MeasureRotationMs)
        {
            Send(Acom2000AProtocol.EndMeasure());
            _measureIdx++;
            StartMeasure();
        }
        else if (now - _measureStartMs >= 3000 && now - _lastMeasureRxMs >= 3000) StartMeasure();
    }

    void Handle2000A(Acom2000AMessage m)
    {
        long now = _clock.ElapsedMilliseconds;
        if (m.IsSingleByte)
        {
            _lastRxMs = now;
            if (m.SingleByte is >= 0x80 and <= 0x90) _ledFwd = m.SingleByte - 0x80;
            Publish(s => s with
            {
                Responding = true,
                Mode = s.IsOperate ? (_ledFwd > 0 ? AcomMode.OperateTx : AcomMode.OperateRx) : s.Mode,
            });
            return;
        }
        bool fromAmp = m.From is >= 0x40 and <= 0x4F;
        bool fromAcu = m.From is >= 0x50 and <= 0x5F;
        if (!fromAmp && !(fromAcu && m.Body.StartsWith("E", StringComparison.Ordinal))) return;
        if (m.To != Acom2000AProtocol.Computer && m.To != Acom2000AProtocol.Broadcast) return;
        _lastRxMs = now;
        string b = m.Body;
        if (b.Length == 0) { Publish(s => s with { Responding = true }); return; }
        char c = b[0];
        switch (c)
        {
            case 'O': HighVoltageConfirmed(); Publish(s => s with { Responding = true, Mode = AcomMode.OperateRx, Alarm = null }); break;
            case 'S': Publish(s => s with { Responding = true, Mode = AcomMode.Standby, Alarm = null }); break;
            // «1» POWER ON eseguito: parte il riscaldamento (2,5 min); «2» HV ON (o HV OFF dopo il comando di
            // spegnimento); «3» spento ma ventole ancora accese per raffreddare le valvole; «4» spento
            case '1':
                _warmStartMs = now; _hv = false; _coolStartMs = -1; _offByCommand = false; _powerOffRequested = false;
                Publish(s => s with { Responding = true, Mode = AcomMode.Init });
                break;
            case '2':
                if (_powerOffRequested || Status.Mode == AcomMode.TurningOff) { _hv = false; _warmStartMs = -1; Publish(s => s with { Responding = true, Mode = AcomMode.TurningOff }); }
                else { HighVoltageConfirmed(); Publish(s => s with { Responding = true, Mode = AcomMode.Standby }); }
                break;
            case '3':
                _hv = false; _warmStartMs = -1; if (_coolStartMs < 0) _coolStartMs = now;
                Publish(s => s with { Responding = true, Mode = AcomMode.TurningOff });
                break;
            case '4':
                _hv = false; _warmStartMs = -1; _coolStartMs = -1; _offByCommand = true; _powerOffRequested = false;
                Publish(s => s with { Responding = true, Mode = AcomMode.Off });
                break;
            case 'E':
            {
                int xx = Acom2000AProtocol.Byte(b, 1), yy = Acom2000AProtocol.Byte(b, 3);
                if (xx < 0) break;
                var f = AcomErrors.Acom2000AFault(xx, Math.Max(0, yy), fromAcu);
                RaiseFault(f);
                Publish(s => s with { Responding = true, Alarm = f, Faults = s.Faults.Where(x => x.Code != f.Code).Append(f).ToArray() });
                break;
            }
            case 'V' when b.Length >= 2 && b[1] is >= '0' and <= '9':
            {
                int v = b[1] - '0';
                var text = AcomErrors.Acom2000AWarning(v);
                if (text == null) { Publish(s => s with { Responding = true, Alarm = null, Faults = Array.Empty<AcomFault>() }); break; }
                var f = new AcomFault(v, AcomSeverity.Warning, text);
                if (Status.Alarm?.Text != text) RaiseFault(f);
                Publish(s => s with { Responding = true, Alarm = f });
                break;
            }
            case 'I' when b.Length >= 2 && Acom2000AProtocol.Nibble(b[1]) >= 0:
                if (_t2Front == null && _t2Rear == null) Publish(s => s with { Responding = true, TemperatureC = Acom2000AProtocol.Nibble(b[1]) * 10.0 });
                break;
            case 'U':
            {
                int u = Acom2000AProtocol.Byte(b, 1);
                if (u < 0) break;
                bool oper = (u & 1) != 0;
                Publish(s => s with
                {
                    Responding = true,
                    Mode = s.Mode is AcomMode.Standby or AcomMode.OperateRx or AcomMode.OperateTx or AcomMode.Unknown or AcomMode.Init
                        ? (oper ? (s.Mode == AcomMode.OperateTx ? AcomMode.OperateTx : AcomMode.OperateRx) : AcomMode.Standby) : s.Mode,
                });
                break;
            }
            case 'M' when b == "MM":
                _rcuMeasuring = true;
                break;
            case 'W' when b.Length >= 7 && b[1] == '1' && b[6] is >= '1' and <= '9':
                Publish(s => s with { Responding = true, Band = b[6] - '0', Antenna = Acom2000AProtocol.Nibble(b[4]) });
                break;
            case 'L':
                Publish(s => s with { Responding = true });
                break;
            default:
                var ms = Acom2000AProtocol.ParseMeasurements(b);
                if (ms.Count == 0) { Publish(s => s with { Responding = true }); break; }
                _rcuMeasuring = false; _lastMeasureRxMs = now;
                ApplyMeasurements(ms);
                break;
        }
    }

    void ApplyMeasurements(List<(char Code, double Value)> ms)
    {
        Publish(s =>
        {
            var n = s with { Responding = true };
            foreach (var (code, v) in ms)
            {
                switch (code)
                {
                    case 'i': n = n with { ForwardW = Math.Round(v, 1) }; break;
                    case 't': n = n with { ReflectedW = Math.Round(v, 1) }; break;
                    case 'f': n = n with { DriveW = Math.Round(v, 1) }; break;
                    case 'z': n = n with { Swr = Math.Round(v, 2) }; break;
                    case 'h': n = n with { FrequencyKhz = (int)v }; break;
                    case 'l':
                        n = n with { HighVoltageV = v };
                        if (v >= Settings.HighVoltageMinV) HighVoltageConfirmed();
                        else if (v < 200 && _hv == true) _hv = false;
                        break;
                    case 'p': n = n with { CurrentA = v / 1000.0 }; break;
                    case 'o': n = n with { GridCurrentMa = v }; break;
                    case 'q': n = n with { ScreenCurrentMa = v }; break;
                    case 'j': n = n with { FilamentV = v }; break;
                    case 'r': n = n with { MainsV = v }; break;
                    case 'k': n = n with { GainDb = Math.Round(v, 1) }; break;
                    case 'e': n = n with { DissipationW = v }; break;
                    case 'x': _t2Front = v; break;
                    case 'y': _t2Rear = v; break;
                }
            }
            if (_t2Front != null || _t2Rear != null) n = n with { TemperatureC = Math.Max(_t2Front ?? double.MinValue, _t2Rear ?? double.MinValue) };
            // ROS calcolato da diretta e riflessa quando non è misurato direttamente
            if (ms.Any(m => m.Code is 'i' or 't') && !ms.Any(m => m.Code == 'z') && n.ForwardW > 0)
            {
                double g = Math.Sqrt(Math.Max(0, n.ReflectedW) / n.ForwardW);
                n = n with { Swr = g < 1 ? Math.Round((1 + g) / (1 - g), 2) : null };
            }
            if (n.IsOperate) n = n with { Mode = n.ForwardW > 5 ? AcomMode.OperateTx : AcomMode.OperateRx };
            return n;
        });
    }

    /// <summary>Il thread di lavoro comune (coda di comandi, lettura periodica, ricollegamento).</summary>
    sealed class Engine : DeviceWorker
    {
        readonly AcomAmplifier _a;
        public Engine(AcomAmplifier a) : base("ACOM") { _a = a; }
        public Task Start(CancellationToken ct) => StartWorkerAsync(ct);
        public void Stop() => StopWorker();
        public Task Run(Action a) => Enqueue(a);
        public void Reconnect(string why) => RequestReconnect(why);
        protected override void DoConnect() => _a.Connect();
        protected override void DoDisconnect() => _a.Disconnect();
        protected override void DoPoll() => _a.Poll();
        protected override void OnCommandError(Exception ex) { if (ex is IOException) RequestReconnect(ex.Message); }
    }
}
