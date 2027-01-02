// YA-CONTEST — GPL-3.0-or-later
// Copia di sicurezza del log (LogBackup): parte ogni 10 QSO e ogni 10 minuti, in sottofondo. Se smette di funzionare resta una
// striscia in alto finché non riprende o la si chiude; senza cartella la si propone una volta per contest, senza fermare niente.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Data;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.App;

public sealed partial class MainWindow
{
    LogBackupRunner? _backup;
    Border? _bkBar;
    readonly TextBlock _bkText = new() { Foreground = Brushes.Black, FontSize = 13, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
    readonly Button _bkNever = new() { Content = "Non chiedermelo più", FontSize = 12 };

    public void BackupLog()
    {
        if (PracticeLog.Active || _s.BackupFolder.Length == 0 || _session is not { ReadOnly: false } s) return;
        if (_backup == null)
        {
            _backup = new LogBackupRunner(ErrorText.Of);
            _backup.Notice += (text, error) => Dispatcher.UIThread.Post(() =>
            {
                Toast((error ? "⚠ " : "") + text);
                if (error) ShowBackupBar("⚠ " + text, false); else if (_bkBar != null) _bkBar.IsVisible = false;
            });
        }
        _ = _backup.Request(s.FilePath, Trial.Backup(_s.BackupFolder), _s.MultiOpEnabled ? (_s.MultiOpStation.Length > 0 ? _s.MultiOpStation : Environment.MachineName) : "");
    }

    void OfferBackup()
    {
        if (_bkBar is { IsVisible: true } && _bkNever.IsVisible) _bkBar.IsVisible = false;   // l'invito era per il log di prima
        if (PracticeLog.Active || !_s.BackupAsk || _s.BackupFolder.Length > 0 || _session is not { ReadOnly: false, Def.IsStationLog: false } s) return;
        var name = Path.GetFileName(s.FilePath);
        if (_s.BackupAsked.Contains(name, StringComparer.OrdinalIgnoreCase)) return;
        _s.BackupAsked.Add(name); if (_s.BackupAsked.Count > 50) _s.BackupAsked.RemoveAt(0);
        _s.Save();
        ShowBackupBar("Questo log non ha una copia di sicurezza: scegli una cartella su una chiavetta, in rete o nel cloud", true);
    }

    void ShowBackupBar(string text, bool invite)
    {
        if (_bkBar == null) return;
        _bkText.Text = text; _bkNever.IsVisible = invite; _bkBar.IsVisible = true;
    }

    Control BackupBar()
    {
        var pick = new Button { Content = "Scegli la cartella…", FontSize = 12 };
        pick.Click += async (_, _) =>
        {
            try
            {
                var f = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella per le copie di sicurezza del log") });
                if (f.FirstOrDefault()?.TryGetLocalPath() is not { } d) return;
                _s.BackupFolder = d; _s.Save(); _bkBar!.IsVisible = false;
                Toast("Copie di sicurezza del log in " + d); BackupLog();
            }
            catch (Exception ex) { Diagnostics.Write("Cartella di copia", ex); Toast(ErrorText.Of(ex)); }
        };
        _bkNever.Click += (_, _) => { _s.BackupAsk = false; _s.Save(); _bkBar!.IsVisible = false; _call.Focus(); };
        var close = new Button { Content = "Chiudi", FontSize = 12 }; close.Click += (_, _) => { _bkBar!.IsVisible = false; _call.Focus(); };
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(12, 0, 0, 0) };
        foreach (var b in new[] { pick, _bkNever, close }) { b.Padding = new Thickness(10, 2); b.Focusable = false; btns.Children.Add(b); }
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(btns, Dock.Right); dp.Children.Add(btns); dp.Children.Add(_bkText);
        // tema chiaro qui dentro: sul giallo le scritte chiare dei pulsanti non si leggono
        _bkBar = new Border { Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light, Child = dp }, Background = new SolidColorBrush(Color.Parse("#FFC107")), IsVisible = false };
        DockPanel.SetDock(_bkBar, Dock.Top);
        return _bkBar;
    }
}
