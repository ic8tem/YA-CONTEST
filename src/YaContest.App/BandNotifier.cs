// YA-CONTEST — GPL-3.0-or-later
// La banda vera a chi sta fuori dalla radio: prima l'amplificatore, poi il dispositivo SO2R (OTRSP) che scambia antenne e transverter. Con i transverter
// la radio può restare sulla stessa frequenza cambiando banda (28,200 = 432,200 oppure 1296,200): non la annuncia nessuno, la si dice da qui. E se
// l'amplificatore deve andare in STBY, il dispositivo cambia solo a STBY confermato: fino ad allora anche col PTT a mano si va sulla banda di prima.
// (nessuna dipendenza da Avalonia o da Settings: si prova nei test con un amplificatore finto)
namespace YaContest.App;

public sealed class BandNotifier
{
    readonly Func<AmpBandGuard?> _amp;
    readonly Action<double, bool> _so2r;
    readonly Func<bool> _so2rOn;
    readonly Action<string> _toast;
    readonly object _lock = new();
    double _waiting;   // banda che il dispositivo SO2R non sa ancora
    bool _told;

    /// <param name="so2r">Frequenza vera al dispositivo SO2R; vero = la radio non la ridirà.</param>
    public BandNotifier(Func<AmpBandGuard?> amp, Action<double, bool> so2r, Func<bool> so2rOn, Action<string> toast)
    {
        _amp = amp; _so2r = so2r; _so2rOn = so2rOn; _toast = toast;
    }

    /// <summary>Attesa dello STBY prima di dire che manca la conferma (ms).</summary>
    public int ConfirmMs { get; set; } = 1500;

    /// <param name="xvtr">La stazione ha transverter: senza, il dispositivo si avvisa subito, come sempre.</param>
    /// <param name="silent">La radio resta sulla stessa frequenza e non dirà niente.</param>
    public void Tell(double realKHz, bool xvtr, bool silent = false)
    {
        var g = _amp();
        g?.OnFrequency(realKHz, silent);
        lock (_lock)
        {
            bool running = _waiting > 0;
            _waiting = xvtr && g != null && _so2rOn() && g.StandbyPending(realKHz) ? realKHz : 0;
            if (_waiting > 0) { if (!running) _ = WaitAsync(g!); return; }
            _told = false;
        }
        _so2r(realKHz, silent);
    }

    /// <summary>Prima del PTT del programma, con l'amplificatore già a posto: se il dispositivo SO2R aspettava, la banda gli va adesso.</summary>
    public bool Flush()
    {
        double k;
        lock (_lock) { k = _waiting; _waiting = 0; _told = false; }
        if (k > 0) _so2r(k, true);
        return k > 0;
    }

    async Task WaitAsync(AmpBandGuard g)
    {
        for (int ms = 0; ; ms += 50)
        {
            await Task.Delay(50).ConfigureAwait(false);
            double k; bool tell = false;
            lock (_lock)
            {
                k = _waiting;
                if (k <= 0) return;
                if (ReferenceEquals(g, _amp()) && g.StandbyPending(k)) { if (ms < ConfirmMs || _told) continue; tell = _told = true; }
                else _waiting = 0;
            }
            if (!tell) { lock (_lock) _told = false; _so2r(k, true); return; }
            _toast("L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere");
        }
    }
}
