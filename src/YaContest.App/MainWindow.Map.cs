// YA-CONTEST — GPL-3.0-or-later
// Mappa e tabellone: il poco che sta nella finestra principale.
using Avalonia.Controls;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed partial class MainWindow
{
    /// <summary>Nella riga col fuoco l'operatore ha già scritto: nominativo, o scambio oltre al rapporto e ai valori proposti.</summary>
    public bool LineWritten => !string.IsNullOrWhiteSpace(_call.Text)
        || _exch.Any(t => !string.IsNullOrWhiteSpace(t.Text) && t is not { Tag: "rst", Text: "59" or "599" } && !IsProposed(t));

    void HookMap()
    {
        _map.StationClicked += c => Services?.MapStationClicked(c);
        _score.BoardAsked += OpenScoreboard;
    }

    bool HasBoard => _session is { Def.IsStationLog: false } && !PracticeLog.Active;
    void ShowBoardButton() => _score.BoardShown = _s.ScoreboardButton && HasBoard;

    /// <summary>Tabellone dei punteggi nel browser. Con più siti scelti il pulsante chiede quale; dal menu si apre il primo.</summary>
    void OpenScoreboard(Control? at)
    {
        if (!HasBoard) { Toast("Il tabellone è dei contest: apri prima il log di un contest"); return; }
        var d = _session!.Def;
        var pages = ScoreBoards.For(_s.OnlineScore, d.Cabrillo.Length > 0 ? d.Cabrillo : d.Id, ContestCategory.Parse(_s.Category).Band);
        if (at == null || pages.Count == 1) { _ = Open(pages[0]); return; }
        var menu = new MenuFlyout();
        foreach (var p in pages) { var mi = new MenuItem { Header = p.Name }; mi.Click += (_, _) => _ = Open(p); menu.Items.Add(mi); }
        menu.ShowAt(at);

        async Task Open(ScoreBoardPage p)
        {
            bool ok = false;
            try { ok = await Launcher.LaunchUriAsync(new Uri(p.Url)); } catch (Exception ex) { Diagnostics.Write("Tabellone", ex); }
            Toast(ok ? $"{p.Name} aperto nel browser: cerca lì {p.Contest}" : $"Il browser non si apre: scrivi tu l'indirizzo {p.Url}");
        }
    }
}
