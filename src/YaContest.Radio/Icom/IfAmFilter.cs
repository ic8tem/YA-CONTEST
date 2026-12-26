// YA-CONTEST — GPL-3.0-or-later
// Filtro AM della radio mentre esce la IF a 12 kHz: per avere 10 kHz di banda va allargato, e alla fine si rimette
// quello che c'era. La larghezza vecchia si conserva finché non è stata rimessa davvero (anche da un avvio all'altro).
using YaContest.Core.Model;
using YaContest.Radio.Rig;

namespace YaContest.Radio.Icom;

public sealed class IfAmFilter
{
    public const string Am = "AM";
    public const int WideHz = 10000;

    /// <summary>Attesa prima di leggere il filtro: appena cambiato modo Hamlib può ripetere la larghezza di prima.</summary>
    public int ReadDelayMs { get; set; } = 1200;

    readonly Func<int> _get; readonly Action<int> _set; readonly Func<bool> _active;
    volatile bool _unreadable;

    /// <param name="get">Larghezza da rimettere (Hz); 0 = niente da rimettere.</param>
    /// <param name="set">Conserva la larghezza da rimettere.</param>
    /// <param name="active">La IF a 12 kHz è in uso.</param>
    public IfAmFilter(Func<int> get, Action<int> set, Func<bool> active) { _get = get; _set = set; _active = active; }

    /// <summary>Radio in AM col filtro largo; la prima volta si legge e si conserva quello dell'operatore.</summary>
    public async Task WidenAsync(IRig rig)
    {
        await rig.SetModeAsync(Mode.AM).ConfigureAwait(false);
        if (_get() == 0 && !_unreadable)
        {
            await Task.Delay(ReadDelayMs).ConfigureAwait(false);
            if (!_active() || rig.RawMode != Am) return;   // chiuso, o è partito un messaggio: ci si torna dopo
            int hz = await rig.ReadFilterAsync(Am).ConfigureAwait(false);
            if (!_active() || rig.RawMode != Am) return;
            if (_get() == 0) { if (hz > 0) _set(hz); else _unreadable = true; }
        }
        if (_active()) await rig.SetFilterAsync(Am, WideHz).ConfigureAwait(false);
    }

    /// <summary>
    /// Radio lasciata in AM da un programma chiuso male: appena collegata il suo modo non si sa ancora, si aspetta di leggerlo.
    /// Torna in <paramref name="mode"/> solo se è ancora in AM. true = rimessa, false = l'operatore aveva già cambiato modo,
    /// null = modo non letto (da riprovare).
    /// </summary>
    public async Task<bool?> RecoverAsync(IRig rig, Mode? mode, int waitMs = 5000)
    {
        for (long end = Environment.TickCount64 + waitMs; rig.RawMode.Length == 0; await Task.Delay(50).ConfigureAwait(false))
            if (Environment.TickCount64 > end || rig.Status != DeviceStatus.Connected) return null;
        await RestoreAsync(rig).ConfigureAwait(false);
        if (mode is not { } m || rig.RawMode != Am) return false;
        await rig.SetModeAsync(m).ConfigureAwait(false);
        return true;
    }

    /// <summary>Rimette il filtro dell'operatore. Vale solo con la radio in AM: altrimenti resta da fare quando ci torna.</summary>
    public async Task RestoreAsync(IRig rig)
    {
        int hz = _get();
        if (hz <= 0 || rig.RawMode != Am) return;
        await rig.SetFilterAsync(Am, hz).ConfigureAwait(false);
        if (rig.RawMode == Am) _set(0);
    }
}
