// YA-CONTEST — GPL-3.0-or-later
// Il primo log (contest, log di stazione o log di prova) scelto da chi non ne ha mai avuto uno, e il log di prova: apertura, scritta
// fissa in alto e cancellazione. Il blocco di trasmissione e rete è in YaContest.Core/Contest/PracticeLog.cs.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class MainWindow
{
    // ------------------------------------------------------------------ primo log
    bool _firstLog;   // all'avvio non c'era mai stato un log

    /// <summary>La scelta in una finestra piccola, per chi ha saltato la guida o l'ha spenta. Con un log già aperto non fa niente.</summary>
    void AskFirstLog() => _ = BeginAsync(StartChoice.None);

    /// <summary>Apre quello che si è scelto. Chi non ha ancora nessun log e ci ripensa torna alla domanda.</summary>
    async Task BeginAsync(StartChoice c)
    {
        bool ask = _firstLog && _session == null;
        if (c == StartChoice.None && !ask) return;
        using var hold = HoldNotices();
        try
        {
            do
            {
                if (c == StartChoice.None)
                {
                    var d = new FirstLogDialog(_s.ArrivalOffer);
                    await d.ShowDialog(this);
                    c = d.Choice;
                    if (c == StartChoice.None) { Toast("Nessun log aperto: comincia dal menu File"); break; }
                }
                switch (c)
                {
                    case StartChoice.Contest: await PickContest(next30: true); break;
                    case StartChoice.Station: await OpenStationLog(); break;
                    case StartChoice.Practice: OpenPracticeLog(); break;
                    case StartChoice.Arrival: await ShowArrival(); break;
                }
                c = StartChoice.None;
            } while (ask && _session == null);
        }
        catch (Exception ex) { Diagnostics.Write("Primo log", ex); Toast(ErrorText.Of(ex)); }
        _call.Focus();
    }

    // ------------------------------------------------------------------ log di prova
    Border? _practiceBanner;

    static string PracticeFile => Path.Combine(Settings.LogDir, PracticeLog.FileName);

    void OpenPracticeLog() => OpenContest(PracticeLog.Id, PracticeFile);

    /// <summary>Il log aperto prima di quello di prova: cancellandolo ci si torna.</summary>
    void RememberLog() { if (_session is { } s) _s.LogBeforePractice = s.FilePath; }

    void ShowPractice() { if (_practiceBanner != null) _practiceBanner.IsVisible = PracticeLog.Active; }

    /// <summary>Vero (e lo dice) se è aperto il log di prova: non si esporta e non si invia.</summary>
    public bool PracticeRefused()
    {
        if (!PracticeLog.Active) return false;
        Toast(PracticeLog.NoExport);
        return true;
    }

    Control PracticeBanner()
    {
        var text = new TextBlock { Text = PracticeLog.Banner, Foreground = Brushes.White, FontSize = 14, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        var del = new Button { Content = "Cancella il log di prova…", FontSize = 12, Padding = new Thickness(10, 2), Margin = new Thickness(12, 0, 0, 0), Focusable = false };
        del.Click += (_, _) => _ = DeletePracticeLog();
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(del, Dock.Right); dp.Children.Add(del); dp.Children.Add(text);
        _practiceBanner = new Border { Child = dp, Background = new SolidColorBrush(Color.Parse("#6A1B9A")), IsVisible = false };
        DockPanel.SetDock(_practiceBanner, Dock.Top);
        return _practiceBanner;
    }

    /// <summary>File › Cancella il log di prova: si torna al log che era aperto prima; se non c'è si sceglie da dove cominciare.</summary>
    async Task DeletePracticeLog()
    {
        bool open = PracticeLog.Active && _session != null;
        if (open && Refused()) return;
        var file = open ? _session!.FilePath : PracticeFile;
        if (!File.Exists(file) && !open) { Toast("Non c'è nessun log di prova"); return; }
        if (!open && InUse(file)) { Toast("Il log di prova è aperto in un'altra copia di YA-CONTEST: chiudilo lì e riprova"); return; }
        var ask = new DeletePracticeDialog(Path.GetFileName(file));
        await ask.ShowDialog(this);
        if (!ask.Yes) { _call.Focus(); return; }
        try
        {
            if (!open) { Toast(PracticeLog.Delete(file) ? "Log di prova cancellato" : "Non cancellato: " + Path.GetFileName(file)); return; }
            // prima si passa all'altro log, che lascia libero il file
            if (_s.LogBeforePractice is { Length: > 0 } back && File.Exists(back)) OpenLog(back);
            if (!PracticeLog.Active) { Toast(PracticeLog.Delete(file) ? "Log di prova cancellato" : "Non cancellato: " + Path.GetFileName(file)); return; }
            // nessun altro log: quello di prova riparte vuoto, e si sceglie da dove cominciare
            ReleaseLog();
            bool gone = false;
            try { gone = PracticeLog.Delete(file); } catch (Exception ex) { Diagnostics.Write("Log di prova", ex); }   // comunque si riapre, col suo blocco
            if (!OpenContest(PracticeLog.Id, file)) return;
            if (!gone) { Toast("Non cancellato: " + Path.GetFileName(file)); return; }
            var d = new FirstLogDialog(_s.ArrivalOffer);
            await d.ShowDialog(this);
            if (d.Choice is StartChoice.Contest or StartChoice.Station or StartChoice.Arrival) await BeginAsync(d.Choice);
            if (!PracticeLog.Active) PracticeLog.Delete(file);   // rimasto vuoto
            Toast(PracticeLog.Active ? "Log di prova vuoto: si ricomincia da capo" : "Log di prova cancellato");
        }
        catch (Exception ex) { Diagnostics.Write("Log di prova", ex); Toast("Log di prova non cancellato: " + ErrorText.Of(ex)); }
        finally { _call.Focus(); }
    }
}

/// <summary>«Da dove cominci?»: la stessa scelta dell'ultima pagina della guida.</summary>
public sealed class FirstLogDialog : Window
{
    public StartChoice Choice { get; private set; }

    public FirstLogDialog(bool arrival)
    {
        Title = "Da dove cominci?"; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 12 };
        Button? first = null;
        foreach (var (c, button, text) in FirstStart.Offer(arrival))
        {
            var b = new Button { Content = button, MinWidth = 190, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 12, 0) };
            b.Click += (_, _) => { Choice = c; Close(); };
            first ??= b;
            var t = Ui.Text(text, 13, false, "YaText"); t.TextWrapping = TextWrapping.Wrap; t.VerticalAlignment = VerticalAlignment.Center;
            var row = new DockPanel(); DockPanel.SetDock(b, Dock.Left); row.Children.Add(b); row.Children.Add(t);
            sp.Children.Add(row);
        }
        var later = new Button { Content = "Decido dopo", IsCancel = true, MinWidth = 110, HorizontalAlignment = HorizontalAlignment.Right };
        ToolTip.SetTip(later, "Li ritrovi tutti nel menu File (Esc)");
        later.Click += (_, _) => Close();
        sp.Children.Add(later);
        Content = sp;
        Opened += (_, _) => first?.Focus();
    }
}

/// <summary>Conferma: di serie non si cancella, né con Invio né con Esc.</summary>
public sealed class DeletePracticeDialog : Window
{
    public bool Yes { get; private set; }

    public DeletePracticeDialog(string file)
    {
        Title = "Cancellare il log di prova?"; Width = 480; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 12 };
        var t = Ui.Text($"Si cancellano tutti i QSO di prova (file {file}) e non si torna indietro. Gli altri log non si toccano.", 14, false, "YaText"); t.TextWrapping = TextWrapping.Wrap; sp.Children.Add(t);
        var yes = new Button { Content = "Cancella", MinWidth = 110 };
        var no = new Button { Content = "Annulla", MinWidth = 110, IsDefault = true, IsCancel = true };
        yes.Click += (_, _) => { Yes = true; Close(); }; no.Click += (_, _) => Close();
        sp.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { yes, no } });
        Content = sp;
        Opened += (_, _) => no.Focus();
    }
}
