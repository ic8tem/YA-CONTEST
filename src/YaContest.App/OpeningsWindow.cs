// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Net;

namespace YaContest.App;

/// <summary>
/// Aperture di banda in HF ricavate dagli spot: per ogni banda e continente, quante stazioni diverse sono state sentite
/// dal mio continente negli ultimi 10 minuti, e l'andamento delle ultime 3 ore. Clic sulla banda = la radio ci va.
/// </summary>
public sealed class OpeningsWindow : Window
{
    readonly MainWindow _w;
    readonly StackPanel _body = new() { Margin = new Thickness(14), Spacing = 10 };

    public OpeningsWindow(MainWindow w)
    {
        _w = w; Title = "Aperture di banda (dagli spot)"; SizeToContent = SizeToContent.WidthAndHeight; MinWidth = 520;
        this.Res(BackgroundProperty, "YaPanel");
        Content = _body;
        var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
        t.Tick += (_, _) => Fill();
        Opened += (_, _) => { Fill(); t.Start(); };
        Closed += (_, _) => t.Stop();
    }

    void Fill()
    {
        _body.Children.Clear();
        if (_w.Services is not { } sv) return;
        var o = sv.Openings; var now = DateTime.UtcNow; var mine = sv.MyContinent;
        var bands = _w.ShownBands(BandOpenings.Bands);
        var g = new Grid();
        for (int c = 0; c <= BandOpenings.Continents.Length; c++) g.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int r = 0; r <= bands.Count; r++) g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        void Put(Control x, int r, int c) { Grid.SetRow(x, r); Grid.SetColumn(x, c); g.Children.Add(x); }
        for (int c = 0; c < BandOpenings.Continents.Length; c++)
        {
            var h = Ui.Text(BandOpenings.Continents[c], 13, true, BandOpenings.Continents[c] == mine ? "YaMuted" : "YaText");
            h.HorizontalAlignment = HorizontalAlignment.Center; h.Margin = new Thickness(0, 0, 0, 4); Put(h, 0, c + 1);
        }
        for (int r = 0; r < bands.Count; r++)
        {
            var band = bands[r];
            var b = new Button { Content = band + " m", Width = 70, Margin = new Thickness(0, 2, 6, 2), HorizontalContentAlignment = HorizontalAlignment.Center };
            b.Click += (_, _) => sv.QsyBand(band);
            Put(b, r + 1, 0);
            for (int c = 0; c < BandOpenings.Continents.Length; c++) Put(Cell(o, band, BandOpenings.Continents[c], now), r + 1, c + 1);
        }
        _body.Children.Add(g);
        var note = !sv.ClusterConnected && !o.Any ? "Il cluster non è collegato: senza spot non c'è niente da mostrare."
            : mine.Length == 0 ? "Manca il nominativo della stazione: non si sa da quale continente ascolti."
            : $"Stazioni diverse sentite da {mine} negli ultimi 10 minuti; le barre sono le ultime 3 ore. In evidenza: banda aperta (almeno {BandOpenings.OpenFrom} stazioni).";
        var t = Ui.Text(note, 12, false, "YaMuted"); t.TextWrapping = TextWrapping.Wrap; t.MaxWidth = 620;
        _body.Children.Add(t);
    }

    static Control Cell(BandOpenings o, string band, string cont, DateTime now)
    {
        int n = o.Count(band, cont, now); var st = BandOpenings.StateOf(n);
        var trend = o.Trend(band, cont, now); int max = Math.Max(BandOpenings.OpenFrom, trend.Max());
        var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1, Height = 16, HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var v in trend)
            bars.Children.Add(new Border { Width = 4, Height = v == 0 ? 1 : Math.Max(2, 16.0 * v / max), VerticalAlignment = VerticalAlignment.Bottom }
                .Res(Border.BackgroundProperty, v >= BandOpenings.OpenFrom ? "YaMult" : "YaMuted"));
        var num = Ui.Text(n == 0 ? "–" : n.ToString(), 15, st == OpeningState.Open, st == OpeningState.Open ? "YaMult" : st == OpeningState.Weak ? "YaText" : "YaMuted");
        num.HorizontalAlignment = HorizontalAlignment.Center;
        var sp = new StackPanel { Spacing = 2 }; sp.Children.Add(num); sp.Children.Add(bars);
        var box = new Border { Child = sp, Width = 84, Padding = new Thickness(4), Margin = new Thickness(2), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1) }
            .Res(Border.BorderBrushProperty, st == OpeningState.Open ? "YaMult" : "YaBorder");
        if (st == OpeningState.Open) box.Res(Border.BackgroundProperty, "YaMultBg");
        return box;
    }
}
