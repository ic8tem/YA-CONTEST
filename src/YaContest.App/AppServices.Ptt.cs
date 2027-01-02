// YA-CONTEST — GPL-3.0-or-later
// PTT che non si rilascia (radiofrequenza nell'USB, CAT caduto in trasmissione) e tempo massimo di trasmissione.
// I ritenti li fanno gli apparecchi (ReleaseRetry); qui si guarda quattro volte al secondo se qualcosa è rimasto in aria.
using YaContest.Radio;
using YaContest.Radio.Keying;

namespace YaContest.App;

public sealed partial class AppServices
{
    PttController? _catPtt;      // PTT via CAT anche quando quello dei messaggi è un altro (TUNE senza tasto)
    ReleaseRetry? _tciOff;
    bool _catStuck, _stuckShown;
    readonly TxLimit _txLimit = new();
    Timer? _txWatch;
    int _watching;

    /// <summary>Il programma ha fermato la trasmissione: tempo massimo passato. Sul thread dell'interfaccia.</summary>
    public event Action? TxTimeUp;

    /// <summary>Rilascio non confermato: la radio può essere ancora in trasmissione.</summary>
    public bool PttStuck => Releases().Any(r => r.Stuck);

    IEnumerable<ReleaseRetry> Releases()
    {
        if (_ptt?.Retry is { } a) yield return a;
        if (_catPtt is { } c && !ReferenceEquals(c, _ptt)) yield return c.Retry;
        if (_cw?.Retry is { } k) yield return k;
        if (_tciOff is { } t) yield return t;
        foreach (var p in Ptts2()) yield return p.Retry;
        if (_radio2?.Cw is { Retry: { } k2 } c2 && !ReferenceEquals(c2, _cw)) yield return k2;
    }

    /// <summary>Dopo la scelta del PTT, a ogni avvio della radio.</summary>
    void StartPtt()
    {
        if (_ptt != null) _ptt.Refused += why => Ui(() => _w.Toast("PTT non chiuso, non si trasmette: " + why));
        _catPtt = _ptt?.Method == PttMethod.Cat ? _ptt : _rig != null ? new PttController(PttMethod.Cat, null, _rig) { LeadMs = 0, TailMs = 0 } : null;
        // impostazioni cambiate con un rilascio ancora in sospeso: si continua sulla radio appena riaperta
        if (_catStuck) _catPtt?.Retry.Request();
        _catStuck = false;
        _txWatch ??= new Timer(_ => WatchTx(), null, 250, 250);
    }

    void StopPtt()
    {
        var cat = _catPtt; _catPtt = null;
        if (cat != null && !ReferenceEquals(cat, _ptt)) Safe(cat.Dispose);
        Safe(() => _ptt?.Dispose());
        _catStuck = cat?.Retry.Stuck == true; _ptt = null;
    }

    /// <summary>Esc: il rilascio in sospeso si ritenta subito.</summary>
    void RetryRelease() { foreach (var r in Releases()) Safe(r.Now); }

    ReleaseRetry TciOff => _tciOff ??= new ReleaseRetry(async _ => await (await Tci().ConfigureAwait(false)).PttAsync(false).ConfigureAwait(false));

    void WatchTx()
    {
        if (Interlocked.Exchange(ref _watching, 1) != 0) return;
        try
        {
            // mai ritentare sopra una trasmissione voluta, nemmeno fatta coi paddle del WinKeyer
            foreach (var r in Releases()) r.Busy ??= ReferenceEquals(r, _cw?.Retry) ? () => _txOn || _cwKbd : () => _txOn || _cwKbd || _cw?.IsSending == true;
            try { _ampGuard?.Tick(); } catch { }
            try { _ant?.Tick(); _bandOut?.Tick(); TellTxBlind(); } catch { }   // antenna e banda in sospeso: partono quando non trasmette più nessuno
            _ = Transmitting;   // segna quando trasmetteva il programma: RadioOnAir non scambia la sua coda per un CQ a mano
            bool stuck = PttStuck;
            if (stuck != _stuckShown)
            {
                _stuckShown = stuck;
                Diagnostics.Write(stuck ? "PTT non rilasciato: si ritenta" : "PTT: rilascio confermato, o nuova trasmissione", null);
                Ui(() => _w.ShowPtt(stuck));
            }
            int max = _s.TxMaxSeconds <= 0 ? 0 : Math.Max(15, _s.TxMaxSeconds);
            switch (_txLimit.Check(_txOn || _cwKbd, max, DateTime.UtcNow))
            {
                case TxLimitStep.Warn: Ui(() => _w.Toast($"Fra {TxLimit.WarnSec} s la trasmissione si ferma: tempo massimo {max} s")); break;
                case TxLimitStep.Stop:
                    Diagnostics.Write($"Trasmissione fermata dopo {max} s", null);
                    Ui(() => { _w.StopCqRepeat(); TxTimeUp?.Invoke(); AbortTx(); _w.Toast($"Trasmissione fermata: passato il tempo massimo di {max} s"); });
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Controllo del PTT", ex); }
        finally { Volatile.Write(ref _watching, 0); }
    }
}
