// YA-CONTEST — GPL-3.0-or-later
// Piccoli aiuti per costruire l'interfaccia da codice.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

public static class Ui
{
    public static readonly FontFamily Mono = new("avares://YA-CONTEST/Assets/Fonts#Roboto Mono");
    public static readonly FontFamily Sans = new("avares://YA-CONTEST/Assets/Fonts#Inter");

    public static T Res<T>(this T c, AvaloniaProperty p, string key) where T : Control
    {
        if (Application.Current is { } app) c.Bind(p, app.GetResourceObservable(key));
        return c;
    }

    public static TextBlock Text(string s, double size = 12, bool bold = false, string color = "YaText", bool mono = false)
    {
        var t = new TextBlock { Text = s, FontSize = size, FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.NoWrap };
        if (mono) t.FontFamily = Mono;
        else t.FontFeatures = new FontFeatureCollection { new FontFeature { Tag = "zero" }, new FontFeature { Tag = "tnum" } };
        return t.Res(TextBlock.ForegroundProperty, color);
    }

    public static Border Panel(string title, Control content, Control? right = null)
    {
        var head = new DockPanel { Margin = new Thickness(10, 6) };
        if (right != null) { DockPanel.SetDock(right, Dock.Right); head.Children.Add(right); }
        head.Children.Add(Text(title, 12, true));
        var dp = new DockPanel();
        var hb = new Border { Child = head, BorderThickness = new Thickness(0, 0, 0, 1) }.Res(Border.BorderBrushProperty, "YaBorder");
        DockPanel.SetDock(hb, Dock.Top);
        dp.Children.Add(hb);
        dp.Children.Add(content);
        return new Border { Child = dp, BorderThickness = new Thickness(0, 0, 1, 1) }
            .Res(Border.BackgroundProperty, "YaPanel").Res(Border.BorderBrushProperty, "YaBorder");
    }

    public static Border Chip(string text, string fg, string bg, bool strike = false)
    {
        var t = Text(text, 12, true, fg);
        if (strike) t.TextDecorations = TextDecorations.Strikethrough;
        return new Border { Child = t, Padding = new Thickness(7, 2), CornerRadius = new CornerRadius(4), Margin = new Thickness(2, 0) }.Res(Border.BackgroundProperty, bg);
    }

    /// <summary>Stacca un controllo dal suo contenitore attuale, per poterlo rimettere in un'altra disposizione.</summary>
    public static void Detach(Control c)
    {
        switch (c.Parent)
        {
            case Avalonia.Controls.Panel p: p.Children.Remove(c); break;
            case ContentControl cc: cc.Content = null; break;
            case Decorator d: d.Child = null; break;
        }
    }

    /// <summary>Converte in maiuscolo mentre si scrive (mantiene la posizione del cursore).</summary>
    public static TextBox Upper(TextBox t)
    {
        t.TextChanged += (_, _) =>
        {
            var v = t.Text;
            if (v == null) return;
            var u = v.ToUpperInvariant();
            if (u == v) return;
            var c = t.CaretIndex;
            t.Text = u;
            t.CaretIndex = Math.Min(c, u.Length);
        };
        return t;
    }
}
