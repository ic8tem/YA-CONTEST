// YA-CONTEST — GPL-3.0-or-later
// Confinamento delle bande dell'amplificatore (sopra l'adattatore, vale per tutti i modelli):
//  - fuori dalle bande ammesse (coperte dal modello e non escluse dall'operatore) niente comandi di banda;
//  - azione scelta: STBY automatico (di serie), blocco della trasmissione del programma, oppure solo avviso;
//  - mai comandi di banda, STBY o OPER mentre si trasmette (hot switching);
//  - OPER rimesso da solo solo se lo STBY l'aveva messo il programma, senza allarmi e con la banda confermata
//    dall'amplificatore (un allarme non si azzera mai da solo);
//  - prima del PTT: banda non ammessa → STBY e attesa della conferma; se non arriva, niente trasmissione;
//  - prima del PTT su una banda ammessa: fino a 1 secondo perché l'amplificatore dica di esserci; se no STBY e si trasmette
//    con la sola radio;
//  - quello che cambia mentre si trasmette (banda, STBY su una banda esclusa) si rimanda appena si torna in ricezione.
// Le bande del contest non bloccano mai (avviso facoltativo): fuori contest si lavora anche per i diplomi.
using YaContest.Core.Model;
// (nessuna dipendenza da Avalonia o da Settings: si prova nei test con un amplificatore finto)

namespace YaContest.App;

/// <summary>Quello che il guardiano chiede all'amplificatore (l'adattatore vero o uno finto nei test).</summary>
public interface IAmpTarget
{
    bool Connected { get; }
    bool? Operate { get; }
    bool Transmitting { get; }
    string Band { get; }
    string Fault { get; }
    Task SetOperate(bool on);
    void FollowKHz(double khz);
    void SetTransmitting(bool tx);
    /// <summary>L'amplificatore dice di essere sulla banda di questa frequenza.</summary>
    bool OnBand(double khz) => Band.Length > 0 && AmpBandGuard.Norm(Band) == (YaContest.Core.Model.Band.FromKHz(khz) is { } b ? AmpBandGuard.Norm(b.Name) : "?");
    /// <summary>La banda serve adesso: la si chiede anche se è già stata chiesta, senza aspettare che il VFO si fermi.</summary>
    void BandNow(double khz) => FollowKHz(khz);
    /// <summary>La banda la cambia il programma; falso se la sceglie l'amplificatore da solo (magari solo sentendo la radiofrequenza).</summary>
    bool SwitchesBand => true;
    /// <summary>Lo STBY l'ha detto l'amplificatore, non solo il programma.</summary>
    bool StandbyConfirmed => Operate == false;
}

/// <summary>Impostazioni del confinamento (da Settings).</summary>
public sealed class AmpBandOptions
{
    public string AmpType { get; set; } = "none";
    public List<string> Excluded { get; set; } = new();
    public string Action { get; set; } = "stby";    // stby | block | warn
    public bool AutoOperate { get; set; } = true;
    public bool ContestWarn { get; set; }
}

public sealed class AmpBandGuard
{
    readonly IAmpTarget _a;
    readonly Func<AmpBandOptions> _opt;
    AmpBandOptions _s => _opt();
    readonly Func<IReadOnlyCollection<string>?> _contestBands;
    readonly Action<string> _toast;
    volatile bool _tx;
    bool _stbyByUs, _sawStandby, _wasTx;
    double _held;   // banda cambiata in trasmissione: si riprende alla fine
    double _last;   // ultima frequenza su una banda ammessa
    DateTime _armed;            // si sta per trasmettere: niente OPER proprio adesso
    string _told = "";          // ultima banda vista in ricezione
    string _unconfirmed = "";   // banda per cui l'amplificatore è stato messo in STBY perché non la confermava
    string _pendingBand = "", _lastWarned = "", _lastContestWarned = "";
    bool _lastOper, _lostTold;  // ultimo stato certo: era in OPER; e se si è già detto che non si sa più
    readonly object _lock = new();

    public AmpBandGuard(IAmpTarget a, Func<AmpBandOptions> options, Func<IReadOnlyCollection<string>?> contestBands, Action<string> toast)
    {
        _a = a; _opt = options; _contestBands = contestBands; _toast = toast;
    }

    public bool StandbyByProgram { get { lock (_lock) return _stbyByUs; } }
    /// <summary>In aria per altre vie: pedale, microfono, un altro programma, o il PTT che la radio non ha rilasciato.</summary>
    public Func<bool> RadioBusy { get; set; } = () => false;
    /// <summary>Dopo un messaggio in STBY messo dal programma: attesa prima di rimettere OPER (il pedale si legge dal CAT con un po' di ritardo).</summary>
    public int HoldMs { get; set; }
    bool Transmitting => _tx || _a.Transmitting || RadioBusy();

    /// <summary>Da chiamare di continuo: la fine di una trasmissione fatta a mano non la dice nessuno.</summary>
    public void Tick() { Received(); TryRestore(); }

    public AmpBandVerdict Verdict(double khz) => AmpBandPolicy.EvaluateKHz(_s.AmpType, khz, _s.Excluded);

    internal static string Norm(string b) => b.Trim().ToLowerInvariant().Replace(" ", "").TrimEnd('m');

    /// <summary>Lo STBY per questa banda è dovuto ma l'amplificatore non l'ha ancora confermato.</summary>
    public bool StandbyPending(double khz) =>
        _s.Action == "stby" && _a.Operate == true && Band.FromKHz(khz) is { } b && AmpBandPolicy.Evaluate(_s.AmpType, b.Name, _s.Excluded) != AmpBandVerdict.Allowed;

    /// <summary>Nuova frequenza della radio (thread del CAT).</summary>
    /// <param name="silent">La banda vera è cambiata ma la radio no (transverter con la stessa IF): se si sta trasmettendo la si riprende a fine trasmissione.</param>
    public void OnFrequency(double khz, bool silent = false)
    {
        var band = Band.FromKHz(khz)?.Name ?? "";
        lock (_lock)
        {
            // in trasmissione l'amplificatore non si tocca: la banda nuova aspetta. RIT e split la ridicono, e non si perde
            if (Transmitting) { _wasTx = true; if (silent || _held > 0 || band != _told) _held = khz; }
            else { _held = 0; _told = band; }
            if (_unconfirmed != band) _unconfirmed = "";
        }
        var v = AmpBandPolicy.Evaluate(_s.AmpType, band, _s.Excluded);
        if (v != AmpBandVerdict.Allowed)
        {
            lock (_lock) { _pendingBand = ""; _last = 0; }
            if (band.Length == 0) return;   // VFO fuori banda (es. fra due bande): si aspetta
            var why = AmpBandPolicy.Reason(v, band);
            if (_s.Action == "stby" && !Transmitting && _a.Operate == true)
            {
                StandbyByUs();
                Quiet(_a.SetOperate(false));
                Warn($"Ampli in STBY: {why}", band, true);
            }
            else Warn($"Ampli: {why}", band);
            return;   // nessun comando di banda verso una banda non ammessa
        }
        _lastWarned = "";
        lock (_lock) { _last = khz; if (_stbyByUs && _s.AutoOperate) _pendingBand = band; }
        _a.FollowKHz(khz);
        if (_s.ContestWarn && AmpBandPolicy.OutsideContest(band, _contestBands()) && _lastContestWarned != band)
        {
            _lastContestWarned = band;
            _toast($"{AmpBandPolicy.Label(band)}: banda fuori dal contest aperto (solo avviso)");
        }
        TryRestore();
    }

    void Warn(string text, string band, bool standby = false)
    {
        // in trasmissione si è già detto perché: lo STBY messo dopo va detto lo stesso
        if (_lastWarned == band + "!" || _lastWarned == band && !standby) return;
        _lastWarned = standby ? band + "!" : band;
        _toast(text);
    }

    /// <summary>Nuovo stato dall'amplificatore: OPER si rimette solo quando la banda giusta è confermata.</summary>
    public void OnStateChanged()
    {
        lock (_lock)
        {
            if (_a.Connected && _a.Operate is { } oper) { _lastOper = oper; _lostTold = false; }
            if (_stbyByUs && _a.Operate == false) _sawStandby = true;
            else if (_stbyByUs && _sawStandby && _a.Operate == true) { _stbyByUs = false; _pendingBand = ""; }   // OPER rimesso a mano: da qui decide l'operatore
        }
        Received(); TryRestore();
    }

    /// <summary>Tornati in ricezione si rimanda la banda cambiata in trasmissione, o quella che l'amplificatore non ha preso.</summary>
    void Received()
    {
        double held, last; bool end;
        lock (_lock)
        {
            bool tx = Transmitting; end = _wasTx && !tx; _wasTx = tx;
            if (tx) return;
            held = _held; last = _last;
        }
        if (held > 0) OnFrequency(held);
        else if (end && last > 0 && _a.Connected && _a.Band.Length > 0 && !_a.OnBand(last)) _a.BandNow(last);
    }

    void StandbyByUs() { lock (_lock) { _stbyByUs = true; _sawStandby = false; } }
    static void Quiet(Task t) => _ = t.ContinueWith(x => _ = x.Exception, TaskContinuationOptions.OnlyOnFaulted);

    void TryRestore()
    {
        var v = _a;
        string band;
        lock (_lock)
        {
            if (_pendingBand.Length == 0 || !_stbyByUs) return;
            if (Transmitting || DateTime.UtcNow < _armed || !v.Connected || v.Operate != false || v.Fault.Length > 0) return;
            if ((v.Band.Length > 0 || _unconfirmed.Length > 0) && !v.OnBand(_last)) return;   // banda non ancora confermata
            band = _pendingBand; _pendingBand = _unconfirmed = ""; _stbyByUs = false;
        }
        Quiet(_a.SetOperate(true));
        _toast($"Ampli di nuovo in OPER ({AmpBandPolicy.Label(band)})");
    }

    /// <summary>Prima del PTT del programma. Restituisce se si può trasmettere e un messaggio (vuoto = niente da dire).</summary>
    public async Task<(bool Ok, string Message)> BeforeTransmitAsync(double khz, int confirmMs = 1000)
    {
        var band = Band.FromKHz(khz)?.Name ?? "";
        var v = AmpBandPolicy.Evaluate(_s.AmpType, band, _s.Excluded);
        if (v == AmpBandVerdict.Allowed) return await ConfirmBandAsync(khz, band, confirmMs).ConfigureAwait(false);
        var why = AmpBandPolicy.Reason(v, band);
        switch (_s.Action)
        {
            case "warn": return (true, "Ampli: " + why);
            case "block": return (false, "Trasmissione bloccata: " + why);
        }
        if (_a.Operate != true) return (true, Unknown());   // già in STBY o non collegato: la radio trasmette senza ampli
        return await StandbyAsync(why, $"Ampli in STBY: {why}", confirmMs).ConfigureAwait(false);
    }

    /// <summary>
    /// Banda ammessa: con l'amplificatore in OPER si aspetta che dica di esserci arrivato. Se entro <paramref name="confirmMs"/>
    /// non lo dice va in STBY e si trasmette con la sola radio; torna in OPER da solo quando la conferma.
    /// </summary>
    async Task<(bool Ok, string Message)> ConfirmBandAsync(double khz, string band, int confirmMs)
    {
        if (_tx) return (true, "");   // un altro messaggio mentre si trasmette già
        bool asked = false;
        for (var until = DateTime.UtcNow.AddMilliseconds(confirmMs); ; await Task.Delay(25).ConfigureAwait(false))
        {
            if (!_a.Connected || _a.Operate != true)
            {   // la radio trasmette senza ampli: intanto che parte, OPER non si rimette
                lock (_lock) _armed = DateTime.UtcNow.AddSeconds(2);
                return (true, Unknown());
            }
            if (_a.OnBand(khz)) { lock (_lock) if (_unconfirmed == band) _unconfirmed = ""; return (true, ""); }
            // la banda la sceglie l'amplificatore, e dopo il nostro STBY l'operatore ha rimesso OPER: decide lui
            if (!_a.SwitchesBand && _unconfirmed == band) return (true, "");
            if (!asked && !_a.Transmitting) { asked = true; _a.BandNow(khz); }
            if (DateTime.UtcNow >= until) break;
        }
        var what = $"non conferma i {AmpBandPolicy.Label(band)}";
        if (_a.Transmitting) return (false, $"Trasmissione bloccata: l'amplificatore sta già trasmettendo e {what}");   // mai STBY in trasmissione
        lock (_lock) { _unconfirmed = band; _last = khz; if (_s.AutoOperate) _pendingBand = band; }
        return await StandbyAsync("l'amplificatore " + what, $"Ampli in STBY: {what}, si trasmette con la sola radio", confirmMs).ConfigureAwait(false);
    }

    /// <summary>L'amplificatore era in OPER e non si sa più niente di lui: non si blocca, ma si dice, una volta per ogni caduta.</summary>
    string Unknown()
    {
        lock (_lock)
        {
            if (_lostTold || !_lastOper || _a.Connected && _a.Operate != null) return "";
            _lostTold = true;
        }
        return "Ampli: era in OPER e non risponde, controlla banda e STBY sull'amplificatore";
    }

    /// <summary>STBY e attesa della conferma; senza conferma non si trasmette.</summary>
    async Task<(bool Ok, string Message)> StandbyAsync(string why, string done, int confirmMs)
    {
        StandbyByUs();
        lock (_lock) _armed = DateTime.UtcNow.AddMilliseconds(confirmMs + 2000);
        Quiet(_a.SetOperate(false));   // non si aspetta la coda dei comandi: conta quello che dice l'amplificatore
        for (var until = DateTime.UtcNow.AddMilliseconds(confirmMs); ; await Task.Delay(25).ConfigureAwait(false))
        {
            if (_a.StandbyConfirmed) return (true, done);
            if (DateTime.UtcNow >= until) break;
        }
        return (false, $"Trasmissione bloccata: {why} e l'amplificatore non conferma lo STBY");
    }

    public void SetTransmitting(bool tx)
    {
        _tx = tx;
        lock (_lock) { _armed = !tx && _stbyByUs && HoldMs > 0 ? DateTime.UtcNow.AddMilliseconds(HoldMs) : default; if (tx) _wasTx = true; }
        _a.SetTransmitting(tx);
        if (!tx) { Received(); TryRestore(); }
    }
}
