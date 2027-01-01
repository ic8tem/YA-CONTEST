// YA-CONTEST — GPL-3.0-or-later
// Collegandosi a una postazione principale con un log che non sembra della stessa gara: log nuovo, unire, o lasciar perdere.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public enum JoinChoice { Cancel, NewLog, Merge }

public sealed class JoinDialog : Window
{
    public JoinChoice Choice { get; private set; }
    /// <summary>Chiusa dal programma: la domanda non vale più.</summary>
    public bool Dropped { get; private set; }
    public void Drop() { Dropped = true; Close(); }

    public JoinDialog(LogDifference d, string master, string file)
    {
        Title = "Log diverso da quello della rete"; Width = 600; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var t = new SelectableTextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 14, Text =
            $"Il log aperto qui non sembra quello della postazione principale {master}: {d.Reason}.\n\n"
            + $"Qui: {d.Mine}\n{master}: {d.Theirs}\n\n"
            + "Finché non scegli non si scambia nessun QSO.\n\n"
            + $"• Log nuovo vuoto: qui si apre un log vuoto per questo contest, che si riempie coi {d.Theirs.Qsos} QSO della rete. Quello di adesso ({file}) resta in archivio, intatto.\n"
            + $"• Unisci: {d.Theirs.Qsos} QSO entrano nel log di qui, e i {d.Mine.Qsos} di qui entrano in quello di tutte le postazioni.\n"
            + "• Annulla: questa postazione resta scollegata." };
        t.Res(TextBlock.ForegroundProperty, "YaText");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        Button Btn(string label, JoinChoice c) { var b = new Button { Content = label, MinWidth = 110 }; b.Click += (_, _) => { Choice = c; Close(); }; row.Children.Add(b); return b; }
        Btn("Log nuovo vuoto", JoinChoice.NewLog);
        Btn("Unisci", JoinChoice.Merge);
        var no = Btn("Annulla", JoinChoice.Cancel); no.IsDefault = true; no.IsCancel = true;
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 14 };
        sp.Children.Add(t); sp.Children.Add(row);
        Content = sp;
        Opened += (_, _) => no.Focus();
    }
}
