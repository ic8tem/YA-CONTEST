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
    bool _listenTold, _listenDoubt;   // in dubbio: può essere il MAIN che ha cambiato banda

    /// <summary>«ascolto 432,200»: sulla radio è scelto il SUB. Vuoto se si ascolta il MAIN.</summary>
    public string ListenText => _listenKHz > 0 ? $"ascolto {(_listenKHz / 1000).ToString("0.000", YaContest.Core.Lang.Culture)}{(_listenDoubt ? " ?" : "")}" : "";

    void ListenChanged(IRig r)
    {
        double k = ReferenceEquals(r, _rig) && r.Status == DeviceStatus.Connected ? r.ListenKHz : 0;
        bool doubt = k > 0 && r.MainDoubt;
        if (k == _listenKHz && doubt == _listenDoubt) return;
        (_listenKHz, _listenDoubt) = (k, doubt);
        _w.ListenChanged();
        if (k <= 0 || _listenTold) return;
        _listenTold = true;
        _w.Toast(doubt ? $"{ListenText}: se è il SUB, log, numeri e rotore restano sul MAIN e un clic su «ascolto» li scambia. Se è il MAIN che ha cambiato banda, il programma lo controlla prima di trasmettere e di registrare; un clic lo dice subito"
            : $"Sulla radio è scelto il SUB ({ListenText}): log, numeri e rotore restano sul MAIN. Un clic su «ascolto» li scambia");
    }

    /// <summary>IC-9700: la banda del MAIN è da accertare prima di trasmettere o di registrare.</summary>
    public bool MainDoubt => _rig is { Status: DeviceStatus.Connected, MainDoubt: true };

    /// <summary>Accerta la banda del MAIN. Null = è quella del log; altrimenti perché non si trasmette e non si registra.</summary>
    public async Task<string?> MainProblemAsync()
    {
        if (_rig is not { Status: DeviceStatus.Connected } r) return null;
        try
        {
            switch (await r.CheckMainAsync().ConfigureAwait(false))
            {
                case MainCheck.Same: return null;
                case MainCheck.OnAir: return "la banda del MAIN è da controllare e la radio sta trasmettendo. Lascia il PTT e ripeti";
            }
            var real = RigToRf(r.FreqKHz);
            return $"il MAIN della radio è su {(real / 1000).ToString("0.000", YaContest.Core.Lang.Culture)} MHz, non dove lo credeva il log. Adesso log, numero e rotore sono lì: guarda il numero e ripeti";
        }
        catch (Exception ex) { return "non si riesce a sapere su che banda è il MAIN della radio (" + ErrorText.Of(ex) + "). Ripeti, o controlla il collegamento"; }
    }

    /// <summary>Clic su «ascolto»: il SUB diventa il MAIN.</summary>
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
