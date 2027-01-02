// YA-CONTEST — GPL-3.0-or-later
// Pannello dell'SPE Expert: si apre dal menu Impostazioni o col tasto destro sullo stato dell'ampli; si esclude nelle impostazioni.
using YaContest.Radio.Amplifier;

namespace YaContest.App;

public sealed partial class AppServices
{
    SpePanelWindow? _spePanel;

    public bool SpePanelAvailable => _s.AmpPanel && _s.AmpType == "spe";
    internal SpeExpertAmplifier? Spe => (_amp as GenericAdapter)?.Spe;

    public void OpenSpePanel()
    {
        if (!SpePanelAvailable) return;
        if (_spePanel != null) { _spePanel.Activate(); return; }
        _spePanel = new SpePanelWindow(this); _spePanel.Closed += (_, _) => _spePanel = null;
        _spePanel.Show(_w);
    }

    /// <summary>L'amplificatore deve sapere quando si trasmette: i suoi comandi valgono solo in ricezione.</summary>
    void WireAmpAir(AmpAdapter a)
    {
        a.RadioOnAir = () => RadioOnAir;
        if ((a as GenericAdapter)?.Spe is { } spe) { spe.RadioOnAir = () => RadioOnAir; spe.ProgramOnAir = () => Transmitting || Tuning; }
    }
}
