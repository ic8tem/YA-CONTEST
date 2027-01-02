// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Stazione con più stazioni sullo stesso PC: aggiungere, cambiare, togliere. Quale si usa lo decide il log: si sceglie creando
// il contest, o aprendo un log già fatto. I log non si toccano mai da qui.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class StationsWindow : Window
{
    readonly Settings _s;
    readonly YaContest.Core.Geo.CtyDat? _cty;
    readonly StackPanel _list = new() { Spacing = 6 };
    /// <summary>Apre i messaggi vocali registrati per un'altra stazione.</summary>
    public Action<Window>? Voices { get; init; }

    /// <summary>«IQ8XX, JN70CN»: come si legge una stazione in un elenco.</summary>
    public static string Describe(StationInfo s) => s.Call + (s.Locator.Length > 0 ? ", " + s.Locator : "");

    public StationsWindow(Settings s, YaContest.Core.Geo.CtyDat? cty)
    {
        _s = s; _cty = cty;
        Title = "Stazioni"; Width = 600; SizeToContent = SizeToContent.Height; MaxHeight = 700; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 12 };
        var how = Ui.Text("La stazione si sceglie creando un contest. Aprendo un log già fatto va in uso quella con cui è nato. Radio, messaggi, finestre e password sono le stesse per tutte; la voce registrata no, ogni stazione ha la sua.", 12, false, "YaMuted");
        how.TextWrapping = TextWrapping.Wrap; sp.Children.Add(how);
        sp.Children.Add(_list);
        var add = new Button { Content = "Aggiungi una stazione…" }; add.Click += async (_, _) => { await new StationDialog(_s, _cty, add: true).ShowDialog<bool>(this); Fill(); };
        var voices = new Button { Content = "Messaggi vocali…" }; ToolTip.SetTip(voices, "Quelli registrati per un'altra stazione, che adesso non partono"); voices.Click += (_, _) => Voices?.Invoke(this);
        var close = new Button { Content = "Chiudi", IsCancel = true, IsDefault = true, MinWidth = 100 }; close.Click += (_, _) => Close();
        sp.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { add, voices, close } });
        Content = new ScrollViewer { Content = sp };
        Opened += (_, _) => close.Focus();
        Fill();
    }

    void Fill()
    {
        _list.Children.Clear();
        foreach (var (id, p) in _s.Stations.InOrder.ToList())
        {
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto") };
            bool now = id == _s.Stations.Now;
            var t = Ui.Text(now ? $"{Describe(p.Info)} — in uso" : Describe(p.Info), 14, now); t.VerticalAlignment = VerticalAlignment.Center; g.Children.Add(t);
            var edit = new Button { Content = "Cambia…", Margin = new Thickness(6, 0, 0, 0) }; Grid.SetColumn(edit, 1); g.Children.Add(edit);
            edit.Click += async (_, _) => { await new StationDialog(_s, _cty, id).ShowDialog<bool>(this); Fill(); };
            var del = new Button { Content = "Togli", Margin = new Thickness(6, 0, 0, 0) }; Grid.SetColumn(del, 2); g.Children.Add(del);
            del.Click += (_, _) =>
            {
                if (_s.Stations.CannotRemove(id) is { } why) { _ = new NoticeDialog("Togli una stazione", why).ShowDialog(this); return; }
                _ = new NoticeDialog("Togli una stazione", $"{Describe(p.Info)} esce dall'elenco. I suoi log restano dove sono, coi loro dati. Il suo log di stazione si riapre solo se rimetti la stazione.",
                    "Togli", () => { if (_s.Stations.Remove(id)) _s.Save(); Fill(); }, false).ShowDialog(this);
            };
            _list.Children.Add(g);
        }
    }
}

/// <summary>Log di stazione con più stazioni: di quale? Restituisce la chiave, null con Annulla.</summary>
public sealed class StationPickWindow : Window
{
    public StationPickWindow(Settings s)
    {
        Title = "Log di stazione"; Width = 420; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(18), Spacing = 8 };
        sp.Children.Add(Ui.Text("Di quale stazione?", 14, true));
        Button? first = null;
        foreach (var (id, p) in s.Stations.InOrder)
        {
            var b = new Button { Content = StationsWindow.Describe(p.Info), HorizontalAlignment = HorizontalAlignment.Stretch, IsDefault = id == s.Stations.Now };
            b.Click += (_, _) => Close(id);
            if (b.IsDefault) first = b;
            sp.Children.Add(b);
        }
        var no = new Button { Content = "Annulla", IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right, MinWidth = 100 }; no.Click += (_, _) => Close(null);
        sp.Children.Add(no); Content = sp;
        Opened += (_, _) => (first ?? no).Focus();
    }
}
