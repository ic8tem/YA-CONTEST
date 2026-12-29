// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

/// <summary>
/// All'ora d'inizio: archiviare i QSO di prova e ripartire da 001? Non prende il fuoco e non ha un pulsante predefinito:
/// l'Invio dell'operatore, che in quel momento sta già lavorando, resta nel campo del nominativo.
/// </summary>
public sealed class TestQsosDialog : Window
{
    public TestQsosDialog(DateTime startUtc, int count, Action archive)
    {
        Title = "Il contest è iniziato"; Width = 520; SizeToContent = SizeToContent.Height; CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; ShowActivated = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 14 };
        var t = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap, FontSize = 14,
            Text = $"Nel log {(count == 1 ? "c'è 1 QSO fatto" : $"ci sono {count} QSO fatti")} prima dell'inizio ({startUtc:HH:mm} UTC).\n\n" +
                   "Archiviandoli escono dal log e il progressivo riparte da 001. Una copia completa del log resta su disco, accanto all'originale. " +
                   "I QSO fatti dopo l'inizio restano nel log con il numero già trasmesso.",
        };
        t.Res(TextBlock.ForegroundProperty, "YaText");
        sp.Children.Add(t);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        var no = new Button { Content = "Lasciali nel log", MinWidth = 120 };
        no.Click += (_, _) => Close();
        var yes = new Button { Content = "Archivia i QSO di prova", MinWidth = 160 };
        yes.Click += (_, _) => { Close(); archive(); };
        row.Children.Add(no); row.Children.Add(yes);
        sp.Children.Add(row);
        Content = sp;
    }
}
