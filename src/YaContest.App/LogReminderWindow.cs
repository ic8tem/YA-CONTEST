// YA-CONTEST — GPL-3.0-or-later
// All'avvio: i log di gara ancora da mandare, con la scadenza. «Log inviato» lo scrive nel file del log e non se ne parla più.
// I log si leggono in sottofondo, pochi e recenti; a contest in corso non compare niente.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    async void RemindLogs()
    {
        if (!_s.LogReminder || string.IsNullOrWhiteSpace(_s.Station.Call)) return;
        try
        {
            await Task.Delay(3000);   // prima radio, cluster e finestre
            if (_session is { Def.IsStationLog: false } s && Services is { } sv
                && ContestPeriod.Running(s.Def, sv.RulesCategory(s), s.Log, DateTime.UtcNow, TimeSpan.Zero, s.StartOverrideUtc) == true) return;
            var open = _session; var defs = _defs.ToList();
            var list = await Task.Run(() => PendingLogs(defs, open?.FilePath, open?.ReadOnly == true));
            if (list.Count > 0) AfterGuide(() => { if (IsVisible) new LogReminderWindow(this, list).Show(this); });
        }
        catch (Exception ex) { Diagnostics.Write("Promemoria dei log", ex); }
    }

    static List<PendingLog> PendingLogs(List<ContestDefinition> defs, string? open, bool openReadOnly)
    {
        var res = new List<PendingLog>(); var now = DateTime.UtcNow;
        foreach (var f in LogReminder.RecentFiles(Settings.LogDir, now))
        {
            try
            {
                bool mine = open != null && Path.GetFullPath(open).Equals(Path.GetFullPath(f), StringComparison.OrdinalIgnoreCase);
                if (mine ? openReadOnly : InUse(f)) continue;
                var head = ContestSession.ReadHeader(f); var name = Path.GetFileName(f);
                var def = head is { } h ? defs.FirstOrDefault(d => d.Id == h.Contest) : defs.Where(d => name.StartsWith(d.Id + "_", StringComparison.OrdinalIgnoreCase)).OrderByDescending(d => d.Id.Length).FirstOrDefault();
                if (def == null || def.IsStationLog) continue;
                var log = ContestSession.Peek(def, f);
                var cat = head is { } x ? (x.Header.EdiSection + " " + x.Header.Category).Trim() : "";
                if (LogReminder.Check(f, def, cat, head?.Header.Call ?? "", log.Log, log.StartOverrideUtc, log.SubmittedUtc, now) is { } p) res.Add(p);
            }
            catch (Exception ex) { Diagnostics.Write("Promemoria dei log", ex); }   // un log illeggibile non ferma gli altri
        }
        return res.OrderBy(p => p.DeadlineUtc).ToList();
    }

    /// <summary>Aperto in un'altra copia del programma: lì si legge e basta.</summary>
    static bool InUse(string file)
    {
        if (!File.Exists(LogLock.FileFor(file))) return false;
        using var l = LogLock.TryTake(file, out bool busy);
        return busy;
    }

    /// <summary>Segna (o toglie, con null) «log inviato» in un log, aperto o no; falso e un messaggio se non si può.</summary>
    public bool MarkSubmitted(string contestId, string file, DateTime? when)
    {
        try
        {
            if (_session is { } s && Path.GetFullPath(s.FilePath).Equals(Path.GetFullPath(file), StringComparison.OrdinalIgnoreCase)) { if (Refused()) return false; s.MarkSubmitted(when); return true; }
            if (_defs.FirstOrDefault(d => d.Id == contestId) is not { } def || !File.Exists(file)) { Toast("Log non trovato: " + file); return false; }
            using var hold = LogLock.TryTake(file, out bool busy);
            if (busy) { Toast($"{Path.GetFileName(file)} è aperto in un'altra copia di YA-CONTEST: segnalo da lì"); return false; }
            ContestSession.Peek(def, file, false).MarkSubmitted(when);
            return true;
        }
        catch (Exception ex) { Diagnostics.Write("Log inviato", ex); Toast("Non riesco a scrivere nel log: " + ErrorText.Of(ex)); return false; }
    }

    /// <summary>«Log inviato» / «Non ancora inviato» sul log aperto, per le finestre che preparano l'invio.</summary>
    public Button SubmittedButton()
    {
        var b = new Button();
        void Show() => b.Content = _session?.SubmittedUtc is DateTime d ? $"✓ Inviato il {d:dd/MM/yyyy} (togli)" : "Log inviato";
        ToolTip.SetTip(b, "Segna nel log che l'hai mandato: all'avvio non viene più ricordato");
        b.Click += (_, _) => { if (_session is { } s) { MarkSubmitted(s.Def.Id, s.FilePath, s.SubmittedUtc == null ? DateTime.UtcNow : null); Show(); } };
        Show();
        return b;
    }
}

public sealed class LogReminderWindow : Window
{
    public LogReminderWindow(MainWindow w, List<PendingLog> logs)
    {
        Title = "Log da mandare"; Width = 720; SizeToContent = SizeToContent.Height; CanResize = false; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowActivated = false;   // chi sta già scrivendo un nominativo non viene interrotto
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        sp.Children.Add(Ui.Text(logs.Count == 1 ? "Questo log di gara non risulta ancora mandato:" : "Questi log di gara non risultano ancora mandati:", 14, true));
        int left = logs.Count;
        foreach (var p in logs)
        {
            var t = Ui.Text(p.Text(DateTime.UtcNow), 13, false, p.DeadlineUtc < DateTime.UtcNow ? "YaMult" : "YaText"); t.TextWrapping = TextWrapping.Wrap; t.VerticalAlignment = VerticalAlignment.Center;
            var go = new Button { Content = "Apri il log", FontSize = 12 }; go.Click += (_, _) => { if (w.OpenContest(p.ContestId, p.File)) Close(); };
            var sent = new Button { Content = "Log inviato", FontSize = 12 };
            var row = new DockPanel();
            sent.Click += (_, _) => { if (!w.MarkSubmitted(p.ContestId, p.File, DateTime.UtcNow)) return; row.IsVisible = false; if (--left == 0) Close(); };
            var btn = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(10, 0, 0, 0) }; btn.Children.Add(go); btn.Children.Add(sent);
            DockPanel.SetDock(btn, Dock.Right); row.Children.Add(btn); row.Children.Add(t);
            sp.Children.Add(row);
        }
        var note = Ui.Text("Scadenza calcolata dal regolamento: controllala sul sito del contest.", 11, false, "YaMuted"); sp.Children.Add(note);
        var on = new CheckBox { Content = "All'avvio ricordami i log ancora da mandare", IsChecked = w.Settings.LogReminder };
        on.IsCheckedChanged += (_, _) => { w.Settings.LogReminder = on.IsChecked == true; w.Settings.Save(); };
        var later = new Button { Content = "Ricordamelo la prossima volta", IsCancel = true }; later.Click += (_, _) => Close();
        var foot = new DockPanel(); DockPanel.SetDock(later, Dock.Right); foot.Children.Add(later); foot.Children.Add(on);
        sp.Children.Add(foot);
        Content = sp;
    }
}
