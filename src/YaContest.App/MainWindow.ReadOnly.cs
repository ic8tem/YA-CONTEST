// YA-CONTEST — GPL-3.0-or-later
// Lo stesso log aperto da due copie del programma: la seconda lo apre in sola lettura (LogLock). Qui ci sono il blocco del log
// aperto, la scritta in alto e il perché delle modifiche rifiutate; più le finestre «Prepara il Cabrillo» e «Quale categoria?».
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Diag;

namespace YaContest.App;

public sealed partial class MainWindow
{
    LogLock? _logLock;
    Border? _roBanner;
    readonly HashSet<string> _told = new();   // avvisi già dati: una volta sola per log

    /// <summary>Prende il log in scrittura. Se è già quello aperto resta il blocco che c'è; quello del log di prima si rilascia
    /// solo in <see cref="LogOpened"/>, quando il nuovo è aperto davvero.</summary>
    LogLock? LockLog(string file, out bool readOnly)
    {
        readOnly = false;
        if (_logLock != null && string.Equals(Path.GetFullPath(_logLock.LogPath), Path.GetFullPath(file), OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) return _logLock;
        return LogLock.TryTake(file, out readOnly, m => Diagnostics.Trace(LogTopic.Contest, "Log", $"{Path.GetFileName(file)}: {m}"));
    }

    void LogOpened(LogLock? taken)
    {
        if (!ReferenceEquals(taken, _logLock)) { ReleaseLog(); _logLock = taken; }
        if (_session is not { } s) return;
        _s.ReadOnly = s.ReadOnly;
        if (_roBanner != null) _roBanner.IsVisible = s.ReadOnly;
        if (!s.ReadOnly) return;
        s.WriteRefused += () => Dispatcher.UIThread.Post(() => Refused());   // dopo il messaggio di chi credeva di aver scritto
        if (_told.Add("lettura|" + s.FilePath))
            Dispatcher.UIThread.Post(() => _ = new NoticeDialog("Log già aperto",
                $"Il log {Path.GetFileName(s.FilePath)} è già aperto in un'altra copia di YA-CONTEST, su questo PC o su un altro della rete.\n\n"
                + "Qui si apre in sola lettura: puoi guardarlo ed esportarlo, ma non registrare, modificare o cancellare QSO. Così i progressivi non si ripetono e non si perde niente.\n\n"
                + "Per scrivere da qui chiudi l'altra copia e premi «Rileggi il log» nella striscia rossa in alto.\n\n"
                + "Anche le impostazioni cambiate da qui non si salvano.").ShowDialog(this));
    }

    void ReleaseLog() { _logLock?.Dispose(); _logLock = null; }

    /// <summary>Vero (e lo dice all'operatore) se il log aperto è in sola lettura.</summary>
    public bool Refused()
    {
        if (_session?.ReadOnly != true) return false;
        Toast("SOLA LETTURA: questo log è aperto in un'altra copia di YA-CONTEST, da qui non si registra e non si modifica");
        return true;
    }

    Control ReadOnlyBanner()
    {
        var text = new TextBlock { Text = "SOLA LETTURA — questo log è aperto in un'altra copia di YA-CONTEST: qui non si registra e non si modifica niente", Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        var again = new Button { Content = "Rileggi il log", FontSize = 12, Padding = new Thickness(10, 2), Margin = new Thickness(12, 0, 0, 0) };
        ToolTip.SetTip(again, "Rilegge i QSO dal disco; se l'altra copia è stata chiusa, da qui si torna a scrivere");
        again.Click += (_, _) => { if (_session is { } s && OpenContest(s.Def.Id, s.FilePath)) Toast(_session.ReadOnly ? "Log riletto: l'altra copia è ancora aperta" : "Log riletto: ora si può scrivere"); };
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(again, Dock.Right); dp.Children.Add(again); dp.Children.Add(text);
        _roBanner = new Border { Child = dp, Background = new SolidColorBrush(Color.Parse("#C62828")), IsVisible = false };
        DockPanel.SetDock(_roBanner, Dock.Top);
        return _roBanner;
    }

    // ------------------------------------------------------------------ dati dello scambio corretti a gara iniziata
    /// <summary>Potenza, zona, provincia… cambiate quando ci sono già QSO: si dice quanti hanno ancora lo scambio di prima. Non cambia niente.</summary>
    void WarnOldSentExchange()
    {
        if (_session is not { } s || s.Def.IsStationLog || s.ReadOnly) return;
        try
        {
            if (SentExchangeAudit.Warning(SentExchangeAudit.Find(s.Engine, s.Log)) is { } text && _told.Add(s.FilePath + "|" + text))
                _ = new NoticeDialog("Scambio inviato dei QSO già fatti", text).ShowDialog(this);
        }
        catch (Exception ex) { Diagnostics.Write("Scambio inviato", ex); }
    }

    // ------------------------------------------------------------------ categoria e Cabrillo
    /// <summary>I dati del contest sono cambiati da una finestra (categoria): il log si riapre, poi si chiama <paramref name="after"/>.</summary>
    public void ApplyHeader(Action after) { HeaderChanged(); after(); }

    CabrilloWindow? _cabWin;
    CategoryWindow? _catWin;

    /// <summary>File › Prepara il Cabrillo per l'invio (e File › Esporta › Cabrillo).</summary>
    public void ShowCabrillo()
    {
        if (!ContestOpen()) return;
        if (Activation.NoCabrillo(_session!.Def) is { } no) { Toast(no); return; }
        if (_cabWin is { IsVisible: true }) { _cabWin.Activate(); _cabWin.Rebuild(); return; }
        _cabWin = new CabrilloWindow(this, Services!);
        _cabWin.Show(this);
    }

    /// <summary>File › Quale categoria?</summary>
    void ShowCategoryReport()
    {
        if (!ContestOpen()) return;
        if (_catWin is { IsVisible: true }) { _catWin.Activate(); _catWin.Rebuild(); return; }
        _catWin = new CategoryWindow(this, Services!);
        _catWin.Show(this);
    }

    bool ContestOpen()
    {
        if (_session == null || Services == null) { Toast("Apri prima un contest"); return false; }
        if (PracticeRefused()) return false;
        if (_session.Def.IsStationLog) { Toast("Il log di stazione non è un contest: esportalo in ADIF"); return false; }
        return true;
    }
}
