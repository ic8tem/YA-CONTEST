// YA-CONTEST — GPL-3.0-or-later
// Log fatto da un YA-CONTEST più nuovo (LogVersion): prima una copia accanto al log, poi una striscia in alto che non ferma niente.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Data;
using YaContest.Core.Diag;

namespace YaContest.App;

public sealed partial class MainWindow
{
    Border? _verBar;
    string _verLog = "";   // log già controllato: riaperto per i dati cambiati non si ripete
    readonly SelectableTextBlock _verText = new() { Foreground = Brushes.Black, FontSize = 13, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Focusable = false };

    /// <summary>Da chiamare col log appena aperto, prima di scriverci qualsiasi cosa: la copia è di com'era.</summary>
    void CheckLogVersion(ContestSession s)
    {
        if (!s.ReadOnly)
        {
            var stamp = new LogStamp(s.FilePath, AppServices.Version);
            s.Changed += () => { try { stamp.Changed(s.FilePath); } catch (Exception ex) { Diagnostics.Write("Versione nel log", ex); } };
        }
        if (_verLog == s.FilePath) return;
        _verLog = s.ReadOnly ? "" : s.FilePath;   // se poi si riapre in scrittura si controlla
        if (_verBar != null) _verBar.IsVisible = false;
        if (s.ReadOnly) return;
        try
        {
            var v = LogVersion.Read(s.FilePath);
            if (!v.Newer) return;
            string? copy = null, failed = null;
            try { copy = v.KeepCopy(s.FilePath, DateTime.UtcNow); } catch (Exception ex) { Diagnostics.Write("Copia del log più nuovo", ex); failed = ErrorText.Of(ex); }
            var text = v.Warning(AppServices.Version, copy, failed);
            Diagnostics.Trace(LogTopic.Contest, "Log", text);
            if (!_s.NewerLogWarn && failed == null || _verBar == null) return;   // una copia non riuscita si dice sempre
            _verText.Text = "⚠ " + text; _verBar.IsVisible = true;
        }
        catch (Exception ex) { Diagnostics.Write("Versione del log", ex); }
    }

    Control LogVersionBar()
    {
        var close = new Button { Content = "Ho capito", FontSize = 12, Padding = new Thickness(10, 2), Margin = new Thickness(12, 0, 0, 0), Focusable = false, VerticalAlignment = VerticalAlignment.Center };
        close.Click += (_, _) => { _verBar!.IsVisible = false; _call.Focus(); };
        var dp = new DockPanel { Margin = new Thickness(12, 4) };
        DockPanel.SetDock(close, Dock.Right); dp.Children.Add(close); dp.Children.Add(_verText);
        _verBar = new Border { Child = new ThemeVariantScope { RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light, Child = dp }, Background = new SolidColorBrush(Color.Parse("#FFC107")), IsVisible = false };
        DockPanel.SetDock(_verBar, Dock.Top);
        return _verBar;
    }
}
