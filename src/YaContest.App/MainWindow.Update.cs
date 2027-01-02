// YA-CONTEST — GPL-3.0-or-later
using Avalonia.Controls;
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    /// <summary>
    /// Contest in corso per l'aggiornamento: come per la verifica guidata, e anche col log ancora vuoto, o con più serate nello stesso log,
    /// se secondo il calendario la gara è già cominciata.
    /// </summary>
    internal bool ContestForUpdate()
    {
        if (ContestRunningNow()) return true;
        if (_session is not { } s || s.Def.IsStationLog || PracticeLog.Active) return false;
        try { return ContestPeriod.Running(s.Def, _s.Category, s.Log.ToList(), DateTime.UtcNow, TimeSpan.Zero, s.StartOverrideUtc) == true; }
        catch (Exception ex) { Diagnostics.Write("Aggiornamento", ex); return true; }   // nel dubbio si rimanda
    }

    /// <summary>Perché l'aggiornamento scaricato non si installa a questa chiusura; null se si può.</summary>
    string? UpdateHold(WindowClosingEventArgs e) =>
        e.CloseReason == WindowCloseReason.OSShutdown ? "il PC si sta spegnendo" : ContestForUpdate() ? "contest in corso" : null;
}
