// YA-CONTEST — GPL-3.0-or-later
// Domanda prima di cancellare un QSO o un QTC dal log. Di serie «Annulla» (Invio, Esc): un Canc per sbaglio non toglie niente.
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

public enum DeleteChoice { Cancel, Delete, XQso }

public sealed class DeleteDialog : Window
{
    public DeleteChoice Choice { get; private set; }

    /// <param name="canX">Vero = si può anche lasciarlo nel log senza contarlo (non per i QTC, né per chi è già X-QSO).</param>
    public DeleteDialog(string title, string text, bool canX)
    {
        Title = title; Width = 480; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var t = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 15 };
        t.Res(TextBlock.ForegroundProperty, "YaText");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        void Done(DeleteChoice c) { Choice = c; Close(); }
        Button Btn(string label, DeleteChoice c) { var b = new Button { Content = label, MinWidth = 100 }; b.Click += (_, _) => Done(c); row.Children.Add(b); return b; }
        Btn("Cancella (C)", DeleteChoice.Delete);
        if (canX) Btn("Non contare, X-QSO (N)", DeleteChoice.XQso);
        var no = Btn("Annulla (A)", DeleteChoice.Cancel); no.IsDefault = true; no.IsCancel = true;
        var sp = new StackPanel { Margin = new Avalonia.Thickness(16), Spacing = 14 };
        sp.Children.Add(t); sp.Children.Add(row);
        Content = sp;
        KeyDown += (_, e) =>
        {
            if (e.KeyModifiers is not (KeyModifiers.None or KeyModifiers.Alt)) return;
            if (e.Key == Key.C) Done(DeleteChoice.Delete);
            else if (e.Key == Key.N && canX) Done(DeleteChoice.XQso);
            else if (e.Key == Key.A) Done(DeleteChoice.Cancel);
            else return;
            e.Handled = true;
        };
        Opened += (_, _) => no.Focus();
    }
}
