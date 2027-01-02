// YA-CONTEST — GPL-3.0-or-later
// Confinamento delle bande dell'amplificatore (sopra l'adattatore, vale per tutti i modelli):
//  - fuori dalle bande ammesse (coperte dal modello e non escluse dall'operatore) niente comandi di banda;
//  - azione scelta: STBY automatico (di serie), blocco della trasmissione del programma, oppure solo avviso;
//  - mai comandi di banda, STBY o OPER mentre si trasmette (hot switching);
//  - OPER rimesso da solo solo se lo STBY l'aveva messo il programma, senza allarmi e con la banda confermata
//    dall'amplificatore (un allarme non si azzera mai da solo);
//  - prima del PTT: banda non ammessa → STBY e attesa della conferma; se non arriva, niente trasmissione.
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
    bool _stbyByUs;
    double _held;   // banda cambiata in trasmissione con la radio ferma sulla stessa IF: nessuno la ridice, si riprende alla fine
    string _pendingBand = "", _lastWarned = "", _lastContestWarned = "";
    readonly object _lock = new();

    public AmpBandGuard(IAmpTarget a, Func<AmpBandOptions> options, Func<IReadOnlyCollection<string>?> contestBands, Action<string> toast)
    {
        _a = a; _opt = options; _contestBands = contestBands; _toast = toast;
    }

    public bool StandbyByProgram { get { lock (_lock) return _stbyByUs; } }
    bool Transmitting => _tx || _a.Transmitting;

    public AmpBandVerdict Verdict(double khz) => AmpBandPolicy.EvaluateKHz(_s.AmpType, khz, _s.Excluded);

    static string Norm(string b) => b.Trim().ToLowerInvariant().Replace(" ", "").TrimEnd('m');

    /// <summary>Lo STBY per questa banda è dovuto ma l'amplificatore non l'ha ancora confermato.</summary>
    public bool StandbyPending(double khz) =>
        _s.Action == "stby" && _a.Operate == true && Band.FromKHz(khz) is { } b && AmpBandPolicy.Evaluate(_s.AmpType, b.Name, _s.Excluded) != AmpBandVerdict.Allowed;

    /// <summary>Nuova frequenza della radio (thread del CAT).</summary>
    /// <param name="silent">La banda vera è cambiata ma la radio no (transverter con la stessa IF): se si sta trasmettendo la si riprende a fine trasmissione.</param>
    public void OnFrequency(double khz, bool silent = false)
    {
        _held = Transmitting && (silent || _held > 0) ? khz : 0;   // RIT e split ridicono la frequenza: la banda che aspetta non si perde
        var band = Band.FromKHz(khz)?.Name ?? "";
        var v = AmpBandPolicy.Evaluate(_s.AmpType, band, _s.Excluded);
        if (v != AmpBandVerdict.Allowed)
        {
            lock (_lock) _pendingBand = "";
            if (band.Length == 0) return;   // VFO fuori banda (es. fra due bande): si aspetta
            var why = AmpBandPolicy.Reason(v, band);
            if (_s.Action == "stby" && !Transmitting && _a.Operate == true)
            {
                lock (_lock) _stbyByUs = true;
                _ = _a.SetOperate(false);
                Warn($"Ampli in STBY: {why}", band);
            }
            else Warn($"Ampli: {why}", band);
            return;   // nessun comando di banda verso una banda non ammessa
        }
        _lastWarned = "";
        _a.FollowKHz(khz);
        lock (_lock) if (_stbyByUs && _s.AutoOperate) _pendingBand = band;
        if (_s.ContestWarn && AmpBandPolicy.OutsideContest(band, _contestBands()) && _lastContestWarned != band)
        {
            _lastContestWarned = band;
            _toast($"{AmpBandPolicy.Label(band)}: banda fuori dal contest aperto (solo avviso)");
        }
        TryRestore();
    }

    void Warn(string text, string band)
    {
        if (_lastWarned == band) return;
        _lastWarned = band;
        _toast(text);
    }

    /// <summary>Nuovo stato dall'amplificatore: OPER si rimette solo quando la banda giusta è confermata.</summary>
    public void OnStateChanged() { Held(); TryRestore(); }

    void Held()
    {
        var k = _held;
        if (k > 0 && !Transmitting) OnFrequency(k);
    }

    void TryRestore()
    {
        var v = _a;
        string band;
        lock (_lock)
        {
            if (_pendingBand.Length == 0 || !_stbyByUs) return;
            if (Transmitting || !v.Connected || v.Operate != false || v.Fault.Length > 0) return;
            if (v.Band.Length > 0 && Norm(v.Band) != Norm(_pendingBand)) return;   // banda non ancora confermata
            band = _pendingBand; _pendingBand = ""; _stbyByUs = false;
        }
        _ = _a.SetOperate(true);
        _toast($"Ampli di nuovo in OPER ({AmpBandPolicy.Label(band)})");
    }

    /// <summary>Prima del PTT del programma. Restituisce se si può trasmettere e un messaggio (vuoto = niente da dire).</summary>
    public async Task<(bool Ok, string Message)> BeforeTransmitAsync(double khz, int confirmMs = 1000)
    {
        var band = Band.FromKHz(khz)?.Name ?? "";
        var v = AmpBandPolicy.Evaluate(_s.AmpType, band, _s.Excluded);
        if (v == AmpBandVerdict.Allowed) return (true, "");
        var why = AmpBandPolicy.Reason(v, band);
        switch (_s.Action)
        {
            case "warn": return (true, "Ampli: " + why);
            case "block": return (false, "Trasmissione bloccata: " + why);
        }
        if (_a.Operate != true) return (true, "");   // già in STBY o non collegato: la radio trasmette senza ampli
        lock (_lock) _stbyByUs = true;
        await _a.SetOperate(false).ConfigureAwait(false);
        var until = DateTime.UtcNow.AddMilliseconds(confirmMs);
        while (DateTime.UtcNow < until)
        {
            if (_a.Operate == false) return (true, $"Ampli in STBY: {why}");
            await Task.Delay(50).ConfigureAwait(false);
        }
        return (false, $"Trasmissione bloccata: {why} e l'amplificatore non conferma lo STBY");
    }

    public void SetTransmitting(bool tx)
    {
        _tx = tx;
        _a.SetTransmitting(tx);
        if (!tx) { Held(); TryRestore(); }
    }
}
