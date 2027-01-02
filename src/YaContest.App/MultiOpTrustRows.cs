// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Rete: parola segreta (Mostra, Copia) e PC di fiducia (Togli).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed class MultiOpTrustRows
{
    readonly Settings _s;
    readonly TextBox _word;
    readonly string _wordWas;
    readonly HashSet<string> _removed = new();
    readonly StackPanel _list = new() { Spacing = 4 };
    public Control Word { get; }
    public Control List => _list;

    public MultiOpTrustRows(Settings s, TextBox word)
    {
        _s = s; _word = word; _wordWas = word.Text ?? "";
        var show = new Button { Content = Lang.T("Mostra") }; var copy = new Button { Content = Lang.T("Copia") };
        show.Click += (_, _) => { bool hidden = _word.PasswordChar != '\0'; _word.PasswordChar = hidden ? '\0' : '•'; show.Content = Lang.T(hidden ? "Nascondi" : "Mostra"); };
        copy.Click += async (_, _) => { if (TopLevel.GetTopLevel(copy)?.Clipboard is { } c && _word.Text is { Length: > 0 } t) await c.SetTextAsync(t); };
        Word = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { _word, show, copy } };
        Fill();
    }

    void Fill()
    {
        _list.Children.Clear();
        foreach (var p in _s.MultiOpTrusted.Where(p => !_removed.Contains(p.PublicKey)).OrderBy(p => p.Station))
        {
            var b = new Button { Content = Lang.T("Togli"), Padding = new Thickness(8, 1) };
            b.Click += (_, _) =>
            {
                _removed.Add(p.PublicKey);
                if (_s.MultiOpMaster) _word.Text = PeerWord.New();   // quella di prima la conosce
                Fill();
            };
            DockPanel.SetDock(b, Dock.Right);
            _list.Children.Add(new DockPanel { Children = { b, Ui.Text($"{p.Station}{(p.Call.Length > 0 ? $" ({p.Call})" : "")}, {p.SinceUtc:dd/MM/yyyy}", 12) } });
        }
        if (_list.Children.Count == 0) _list.Children.Add(Ui.Text(Lang.T("Nessuno"), 12));
    }

    /// <summary>Solo quello che si è cambiato qui: a finestra aperta può essere entrato un PC, o arrivata la parola.</summary>
    public void Save()
    {
        if ((_word.Text ?? "") != _wordWas) _s.MultiOpSecret = (_word.Text ?? "").Trim();
        if (_removed.Count > 0) _s.MultiOpTrusted = _s.MultiOpTrusted.Where(p => !_removed.Contains(p.PublicKey)).ToList();
    }
}
