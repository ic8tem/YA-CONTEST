// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Net;

namespace YaContest.App;

/// <summary>
/// «Dove mi sentono»: per ogni banda e continente quanti skimmer RBN sentono il mio CQ, con l'intensità mediana, l'andamento
/// delle ultime 3 ore e l'elenco degli skimmer. Utile per scegliere banda e antenna.
/// </summary>
public sealed class HeardWindow : Window
{
    readonly MainWindow _w;
    readonly StackPanel _body = new() { Margin = new Thickness(14), Spacing = 10 };

    public HeardWindow(MainWindow w)
    {
        _w = w; Title = "Dove mi sentono (RBN)"; SizeToContent = SizeToContent.WidthAndHeight; MinWidth = 520;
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
        var h = sv.Heard; var now = DateTime.UtcNow; var latest = h.Latest(now);
        var bands = _w.ShownBands(BandOpenings.Bands);
        var g = new Grid();
        for (int c = 0; c <= BandOpenings.Continents.Length; c++) g.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        for (int r = 0; r <= bands.Count; r++) g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        void Put(Control x, int r, int c) { Grid.SetRow(x, r); Grid.SetColumn(x, c); g.Children.Add(x); }
        for (int c = 0; c < BandOpenings.Continents.Length; c++)
        {
            var t = Ui.Text(BandOpenings.Continents[c], 13, true); t.HorizontalAlignment = HorizontalAlignment.Center; t.Margin = new Thickness(0, 0, 0, 4); Put(t, 0, c + 1);
        }
        for (int r = 0; r < bands.Count; r++)
        {
            var b = Ui.Text(bands[r] + " m", 13, true); b.VerticalAlignment = VerticalAlignment.Center; b.Margin = new Thickness(0, 0, 10, 0); Put(b, r + 1, 0);
            for (int c = 0; c < BandOpenings.Continents.Length; c++) Put(Cell(h, bands[r], BandOpenings.Continents[c], now), r + 1, c + 1);
        }
        _body.Children.Add(g);
        if (latest.Count > 0)
        {
            // i più forti, in due colonne per non allungare la finestra
            var list = new WrapPanel { MaxWidth = 640 };
            foreach (var s in latest.Take(24))
            {
                int min = Math.Max(0, (int)(now - s.Utc).TotalMinutes);
                var t = Ui.Text($"{s.Snr,3} dB  {s.Skimmer,-10} {s.Country,-4} {s.Band,3} m  −{min}′", 12); t.FontFamily = Ui.Mono; t.Width = 310; list.Children.Add(t);
            }
            _body.Children.Add(list);
        }
        var note = !sv.ClusterConnected && !h.Any ? "Il cluster non è collegato: scegli un nodo con gli spot RBN in Impostazioni › Rete."
            : latest.Count == 0 ? "Nessuno skimmer ti ha sentito negli ultimi 15 minuti. Chiama CQ in CW o RTTY e controlla che il nodo mandi gli spot RBN."
            : "Skimmer che ti sentono negli ultimi 15 minuti e intensità mediana; le barre sono le ultime 3 ore. Uno skimmer ripete lo stesso spot solo ogni 10 minuti circa.";
        var n = Ui.Text(note, 12, false, "YaMuted"); n.TextWrapping = TextWrapping.Wrap; n.MaxWidth = 640; n.HorizontalAlignment = HorizontalAlignment.Left;
        _body.Children.Add(n);
    }

    static Control Cell(HeardBy h, string band, string cont, DateTime now)
    {
        var (count, snr) = h.Now(band, cont, now); var trend = h.Trend(band, cont, now); int max = Math.Max(5, trend.Max());
        var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1, Height = 14, HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var v in trend)
            bars.Children.Add(new Border { Width = 4, Height = v == 0 ? 1 : Math.Max(2, 14.0 * v / max), VerticalAlignment = VerticalAlignment.Bottom }.Res(Border.BackgroundProperty, v > 0 ? "YaMult" : "YaMuted"));
        var num = Ui.Text(count == 0 ? "–" : count.ToString(), 15, count > 0, count > 0 ? "YaMult" : "YaMuted"); num.HorizontalAlignment = HorizontalAlignment.Center;
        var db = Ui.Text(count == 0 ? " " : $"{snr} dB", 11, false, "YaMuted"); db.HorizontalAlignment = HorizontalAlignment.Center;
        var sp = new StackPanel { Spacing = 1 }; sp.Children.Add(num); sp.Children.Add(db); sp.Children.Add(bars);
        return new Border { Child = sp, Width = 84, Padding = new Thickness(4), Margin = new Thickness(2), CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1) }
            .Res(Border.BorderBrushProperty, count > 0 ? "YaMult" : "YaBorder");
    }
}
