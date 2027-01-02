// YA-CONTEST — GPL-3.0-or-later
// IC-9700: log, numeri, doppi e rotore sempre sul MAIN, da dove si trasmette; il SUB si vede accanto («ascolto 432,200») e con un clic si scambiano.
using YaContest.Radio;
using YaContest.Radio.Hamlib;
using YaContest.Radio.Rig;

namespace YaContest.App;

public sealed partial class AppServices
{
    bool FollowMainOf(int model) => _s.FollowMain && HamlibRig.HasMainSub(model);

    double _listenKHz;
    bool _listenTold;

    /// <summary>«ascolto 432,200»: sulla radio è scelto il SUB. Vuoto se si ascolta il MAIN.</summary>
    public string ListenText => _listenKHz > 0 ? $"ascolto {(_listenKHz / 1000).ToString("0.000", YaContest.Core.Lang.Culture)}" : "";

    void ListenChanged(IRig r)
    {
        double k = ReferenceEquals(r, _rig) && r.Status == DeviceStatus.Connected ? r.ListenKHz : 0;
        if (k == _listenKHz) return;
        _listenKHz = k;
        _w.ListenChanged();
        if (k <= 0 || _listenTold) return;
        _listenTold = true;
        _w.Toast($"Sulla radio è scelto il SUB ({ListenText}): log, numeri e rotore restano sul MAIN. Un clic su «ascolto» li scambia");
    }

    /// <summary>Clic su «ascolto»: il SUB diventa il MAIN. L'unico momento in cui il programma tocca i due ricevitori.</summary>
    public void SwapMainSub()
    {
        if (_rig is not { Status: DeviceStatus.Connected, ListenKHz: > 0 } r || QsyBlockedByTx()) return;
        _ = Run(async () =>
        {
            bool done = await r.SwapMainSubAsync().ConfigureAwait(false);
            Ui(() => _w.Toast(done ? $"MAIN e SUB scambiati: si trasmette su {_w.FreqKHz:0.0} kHz" : $"Il MAIN era già su {_w.FreqKHz:0.0} kHz: il log lo segue"));
        });
    }
}
