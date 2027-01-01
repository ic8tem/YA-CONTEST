// YA-CONTEST — GPL-3.0-or-later
// «Quale categoria?»: il log calcolato in ogni categoria di banda e di modo del contest (CategoryAdvisor), con un pulsante per
// passare a un'altra. CategoryPanel sta sia nella finestra sua sia in quella del Cabrillo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed class CategoryPanel : StackPanel
{
    readonly AppServices _svc;
    readonly Action _changed;

    /// <param name="changed">Chiamato dopo che l'operatore è passato a un'altra categoria.</param>
    public CategoryPanel(AppServices svc, Action changed) { _svc = svc; _changed = changed; Spacing = 6; }

    public void Show(CategoryReport? r)
    {
        Children.Clear();
        if (r == null) return;
        var g = new Grid();
        string[] heads = { "", "Categoria", "QSO", "Punti", "Molt.", "Punteggio", "QSO fuori", "Nel regolamento", "" };
        foreach (var _ in heads) g.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        int row = 0;
        void Cell(int c, Control x) { x.Margin = new Thickness(0, 1, 16, 1); Grid.SetRow(x, row); Grid.SetColumn(x, c); g.Children.Add(x); }
        void Line(bool bold, params string[] t) { for (int c = 0; c < t.Length; c++) { var tb = Ui.Text(t[c], 12, bold); if (c is >= 2 and <= 6) tb.HorizontalAlignment = HorizontalAlignment.Right; Cell(c, tb); } }
        g.RowDefinitions.Add(new RowDefinition(GridLength.Auto)); Line(true, heads);
        foreach (var o in r.Options)
        {
            row++; g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            if (o.Current)
            {
                var back = new Border().Res(Border.BackgroundProperty, "YaStrip"); Grid.SetRow(back, row); Grid.SetColumnSpan(back, heads.Length); g.Children.Add(back);
            }
            Line(o.Current, o.Current ? "▶" : "", o.Label, o.Qsos.ToString(), o.Points.ToString("N0"), o.Mults.ToString("0.#"), o.Score.ToString("N0"), o.Outside.ToString(),
                o.InRules ? o.RuleLabel : r.HasRules ? "non prevista" : "");
            if (o.Current) { Cell(8, Ui.Text("la tua categoria", 12, true)); continue; }
            var b = new Button { Content = "Passa a questa", FontSize = 11, Padding = new Thickness(8, 1) };
            b.Click += (_, _) => _svc.SwitchCategory(o, _changed);
            Cell(8, b);
        }
        Children.Add(new ScrollViewer { Content = g, MaxHeight = 220, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto });
        foreach (var x in r.Texts) { var t = Ui.Text("• " + x, 12); t.TextWrapping = TextWrapping.Wrap; Children.Add(t); }
    }
}

public sealed class CategoryWindow : Window
{
    readonly MainWindow _w;
    readonly AppServices _svc;
    readonly CategoryPanel _panel;
    readonly TextBlock _title = Ui.Text("", 15, true);

    public CategoryWindow(MainWindow w, AppServices svc)
    {
        _w = w; _svc = svc; _panel = new CategoryPanel(svc, Rebuild);
        Title = "Quale categoria?"; Width = 940; Height = 520; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var check = new CheckBox { Content = "Prima dell'invio controlla i QSO fuori dalla categoria e dichiara nel Cabrillo il punteggio della categoria", IsChecked = w.Settings.CategoryCheck };
        check.IsCheckedChanged += (_, _) => { w.Settings.CategoryCheck = check.IsChecked == true; w.Settings.Save(); };
        var again = new Button { Content = "Ricalcola" }; again.Click += (_, _) => Rebuild();
        var hdr = new Button { Content = "Dati e categoria…" }; hdr.Click += (_, _) => _w.OpenContestHeader(Rebuild);
        var close = new Button { Content = "Chiudi", IsCancel = true }; close.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 8, 0, 0) };
        btns.Children.Add(hdr); btns.Children.Add(again); btns.Children.Add(close);
        var dp = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(_title, Dock.Top); dp.Children.Add(_title);
        DockPanel.SetDock(btns, Dock.Bottom); dp.Children.Add(btns);
        DockPanel.SetDock(check, Dock.Bottom); dp.Children.Add(check);
        dp.Children.Add(new ScrollViewer { Content = _panel, Margin = new Thickness(0, 8) });
        Content = dp;
        Opened += (_, _) => Rebuild();
    }

    public void Rebuild()
    {
        if (_w.Session is not { } s) return;
        var r = s.Def.IsStationLog ? null : _svc.CategoryReportFor(s);
        _title.Text = r == null ? "Non riesco a calcolare le categorie di questo log." : $"{s.Def.Name} · {_w.Settings.Category}";
        _panel.Show(r);
    }
}
