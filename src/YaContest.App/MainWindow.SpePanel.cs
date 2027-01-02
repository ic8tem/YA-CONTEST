// YA-CONTEST — GPL-3.0-or-later
using Avalonia.Controls;

namespace YaContest.App;

public partial class MainWindow
{
    /// <summary>Voce di menu del pannello SPE: c'è solo con un Expert scelto e il pannello non escluso.</summary>
    MenuItem SpePanelItem()
    {
        var it = new MenuItem { Header = "Pannello SPE Expert…", IsVisible = false };
        it.Click += (_, _) => Services?.OpenSpePanel();
        it.AttachedToVisualTree += (_, _) => it.IsVisible = Services?.SpePanelAvailable == true;
        return it;
    }
}
