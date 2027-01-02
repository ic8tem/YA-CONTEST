// YA-CONTEST — GPL-3.0-or-later
// File › Importa › Arrivo da un altro programma: apre la finestra e fa quello che si è scelto lì. La proposta al primo avvio si può spegnere.
using Avalonia.Controls;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class MainWindow
{
    /// <summary>La finestra unica per chi viene da N1MM o da un altro programma (ArrivalWindow).</summary>
    async Task ShowArrival()
    {
        using var hold = HoldNotices();
        try
        {
            var d = new ArrivalWindow(this, _s);
            await d.ShowDialog(this);
            if (d.HistoryImported) Services?.ReloadHistory();
            if (d.MacrosImported) { GuideMacrosSaved(); RefreshAll(); }
            switch (d.Next)
            {
                case ArrivalNext.OpenLog: OpenLog(d.LogToOpen); break;
                case ArrivalNext.FileHere when Services is { } s: await s.ImportAsync(); break;
                case ArrivalNext.FileNewLog:
                    var before = _session;
                    await PickContest();
                    if (_session != null && !ReferenceEquals(before, _session) && Services is { } s2) await s2.ImportAsync();
                    break;
            }
        }
        catch (Exception ex) { Diagnostics.Write("Arrivo da un altro programma", ex); Toast(ErrorText.Of(ex)); }
        _call.Focus();
    }

    MenuItem ArrivalToggleItem()
    {
        string Label() => $"Al primo avvio proponi «Arrivo da un altro programma»: {(_s.ArrivalOffer ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.ArrivalOffer = !_s.ArrivalOffer; _s.Save(); it.Header = Label(); };
        return it;
    }
}
