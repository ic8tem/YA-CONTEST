// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

/// <summary>Avviso con un solo pulsante OK (testo che va a capo).</summary>
public sealed class NoticeDialog : Window
{
    public NoticeDialog(string title, string text)
    {
        Title = title; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 14 };
        var t = new SelectableTextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 14 };
        t.Res(TextBlock.ForegroundProperty, "YaText");
        sp.Children.Add(t);
        var ok = new Button { Content = "OK, ho capito", IsDefault = true, IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 120 };
        ok.Click += (_, _) => Close();
        sp.Children.Add(ok);
        Content = sp;
        Opened += (_, _) => ok.Focus();
    }
}
