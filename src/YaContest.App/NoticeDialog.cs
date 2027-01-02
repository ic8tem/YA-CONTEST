// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

/// <summary>Avviso con un solo pulsante OK (testo che va a capo).</summary>
public sealed class NoticeDialog : Window
{
    public NoticeDialog(string title, string text) : this(title, text, null, null) { }

    /// <summary>Avviso con un pulsante d'azione facoltativo (es. «Accendi») oltre a quello di chiusura.</summary>
    /// <param name="actionDefault">Falso: Invio chiude e basta, l'azione parte solo col suo pulsante.</param>
    public NoticeDialog(string title, string text, string? actionLabel, Action? action, bool actionDefault = true)
    {
        Title = title; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 14 };
        var t = new SelectableTextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 14 };
        t.Res(TextBlock.ForegroundProperty, "YaText");
        sp.Children.Add(t);
        var ok = new Button { Content = action == null ? "OK, ho capito" : "Chiudi", IsDefault = action == null || !actionDefault, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 120 };
        ok.Click += (_, _) => Close();
        if (action != null)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
            var act = new Button { Content = actionLabel ?? "OK", IsDefault = actionDefault, MinWidth = 120 };
            act.Click += (_, _) => { Close(); action(); };
            row.Children.Add(ok); row.Children.Add(act);
            sp.Children.Add(row);
        }
        else sp.Children.Add(ok);
        Content = sp;
        Opened += (_, _) => ok.Focus();
    }
}
