// YA-CONTEST — GPL-3.0-or-later
// Ctrl+Invio con lo scambio incompleto: la finestra che spiega cosa succede a salvarlo e a non salvarlo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed class IncompleteQsoDialog : Window
{
    /// <summary>Vero = salvarlo, falso = non salvarlo, null = si torna ai campi.</summary>
    public bool? Save { get; private set; }

    public IncompleteQsoDialog(string call, IReadOnlyList<string> missing, bool serial, int? nr)
    {
        Title = "QSO incompleto — " + call; Width = 520; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 10 };
        sp.Children.Add(new TextBlock { Text = IncompleteQso.Title(missing), TextWrapping = TextWrapping.Wrap, FontSize = 16, FontWeight = FontWeight.Bold });
        sp.Children.Add(new TextBlock { Text = IncompleteQso.IfSaved(call, serial, nr), TextWrapping = TextWrapping.Wrap });
        sp.Children.Add(new TextBlock { Text = IncompleteQso.IfNotSaved(call, serial, nr), TextWrapping = TextWrapping.Wrap });
        // nessun pulsante predefinito: il tasto Invio ancora premuto non deve scegliere da solo
        var yes = new Button { Content = "Salvalo lo stesso (S)", MinWidth = 150 };
        var no = new Button { Content = "Non salvarlo (N)", MinWidth = 150 };
        yes.Click += (_, _) => { Save = true; Close(); };
        no.Click += (_, _) => { Save = false; Close(); };
        var row = new DockPanel();
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        buttons.Children.Add(yes); buttons.Children.Add(no);
        DockPanel.SetDock(buttons, Dock.Right); row.Children.Add(buttons);
        var esc = Ui.Text("Esc: torna ai campi", 11, false, "YaMuted"); esc.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(esc);
        sp.Children.Add(row);
        Content = sp; Focusable = true;
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.S) { Save = true; e.Handled = true; Close(); }
            else if (e.Key == Key.N) { Save = false; e.Handled = true; Close(); }
            else if (e.Key == Key.Escape) { e.Handled = true; Close(); }
        };
        Opened += (_, _) => Focus();
    }
}
