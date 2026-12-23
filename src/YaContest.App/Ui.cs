// YA-CONTEST — GPL-3.0-or-later
// Piccoli aiuti per costruire l'interfaccia da codice.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

public static class Ui
{
    // caratteri scelti in Impostazioni › Caratteri (Init all'avvio); quelli inclusi hanno lo zero barrato
    public static FontFamily Mono { get; private set; } = new("avares://YA-CONTEST/Assets/Fonts#Roboto Mono");
    public static FontFamily Sans { get; private set; } = new("avares://YA-CONTEST/Assets/Fonts#Inter");

    public const string BundledSans = "Inter", BundledMono = "Roboto Mono";

    /// <summary>Famiglia da un nome: i due caratteri inclusi dal pacchetto, gli altri dal sistema.</summary>
    public static FontFamily Family(string name) => name switch
    {
        "" or BundledSans => new FontFamily("avares://YA-CONTEST/Assets/Fonts#Inter"),
        BundledMono => new FontFamily("avares://YA-CONTEST/Assets/Fonts#Roboto Mono"),
        _ => new FontFamily(name),
    };

    /// <summary>Imposta i caratteri scelti e la risorsa dinamica usata dagli stili (.mono).</summary>
    public static void InitFonts(Settings s)
    {
        Sans = Family(s.FontUi);
        Mono = Family(string.IsNullOrEmpty(s.FontMono) ? BundledMono : s.FontMono);
        if (Application.Current is { } app) { app.Resources["YaMonoFont"] = Mono; app.Resources["YaSansFont"] = Sans; }
    }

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

    public static Border Panel(string title, Control content, Control? right = null, int manualChapter = 0)
    {
        var head = new DockPanel { Margin = new Thickness(10, 6) };
        if (manualChapter > 0)
        {
            // «?»: apre il manuale al capitolo di questo riquadro, nella lingua scelta
            var q = new Button { Content = "?", Padding = new Thickness(6, 0), MinHeight = 0, FontSize = 11, Margin = new Thickness(6, 0, 0, 0), Background = Brushes.Transparent, VerticalAlignment = VerticalAlignment.Center };
            ToolTip.SetTip(q, "Manuale: capitolo su questo riquadro");
            q.Click += (_, _) => { var w = new ManualWindow(manualChapter); if (TopLevel.GetTopLevel(q) is Window o) w.Show(o); else w.Show(); };
            DockPanel.SetDock(q, Dock.Right); head.Children.Add(q);
        }
        if (right != null) { DockPanel.SetDock(right, Dock.Right); head.Children.Add(right); }
        // il titolo cede lo spazio ai pulsanti: con il riquadro stretto si accorcia con «…» invece di finire sotto
        var tt = Text(title, 12, true); tt.TextTrimming = TextTrimming.CharacterEllipsis; ToolTip.SetTip(tt, title);
        head.Children.Add(tt);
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
