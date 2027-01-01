// YA-CONTEST — GPL-3.0-or-later
// PTT non rilasciato: scritta rossa fissa accanto alla frequenza finché la radio non conferma.
using Avalonia.Controls;
using Avalonia.Media;

namespace YaContest.App;

public partial class MainWindow
{
    readonly TextBlock _pttText = Ui.Text("PTT non rilasciato: controlla la radio", 13, true, "YaMult1");

    /// <summary>Tempo massimo di trasmissione passato: anche il CQ ripetuto si ferma.</summary>
    public void StopCqRepeat() => StopCqLoop();

    public void ShowPtt(bool stuck)
    {
        if (_pttText.Parent == null && _freq.Parent is Panel p)
        {
            _pttText.TextWrapping = TextWrapping.Wrap; _pttText.MaxWidth = 140;   // due righe: la striscia è stretta
            ToolTip.SetTip(_pttText, "Il programma ha chiesto di tornare in ricezione ma non ha avuto conferma, e ritenta ogni secondo. Esc ritenta subito");
            p.Children.Insert(p.Children.IndexOf(_freq) + 1, _pttText);
        }
        _pttText.IsVisible = stuck;
        _fitStrip();
    }
}
