// YA-CONTEST — GPL-3.0-or-later
// Comandi di sintonia della radio col mouse, per chi la usa a distanza e non ha la manopola davanti: passi di 1 kHz, 100 Hz
// e 10 Hz, RIT, e in RTTY «Centra» che porta il segnale decodificato sui toni impostati.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace YaContest.App;

public sealed class TunePanel : UserControl
{
    readonly MainWindow _w;
    readonly Button _rit = Btn("RIT 0"), _centre = Btn("Centra");

    static Button Btn(string t) => new()
    {
        Content = t, FontSize = 11, MinHeight = 24, MinWidth = 0, Padding = new Thickness(4, 2), HorizontalAlignment = HorizontalAlignment.Stretch,
        HorizontalContentAlignment = HorizontalAlignment.Center, Focusable = false,   // il fuoco resta sul nominativo
    };

    static RepeatButton Rep(string t) => new()
    {
        Content = t, FontSize = 13, FontWeight = FontWeight.Bold, MinHeight = 24, MinWidth = 0, Padding = new Thickness(4, 0), Delay = 400, Interval = 120,
        HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, Focusable = false,
    };

    public TunePanel(MainWindow w)
    {
        _w = w;
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,*"), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,Auto"), Margin = new Thickness(6, 2, 6, 4) };
        void Put(Control c, int row, int col, int span = 1) { c.Margin = new Thickness(1); Grid.SetRow(c, row); Grid.SetColumn(c, col); Grid.SetColumnSpan(c, span); g.Children.Add(c); }
        var title = Ui.Text("Sintonia della radio", 11, true, "YaMuted"); Put(title, 0, 0, 3);
        int r = 1;
        foreach (var (hz, name) in new[] { (1000, "1 kHz"), (100, "100 Hz"), (10, "10 Hz") })
        {
            var dn = Rep("−"); var up = Rep("+");
            dn.Click += (_, _) => _w.Services?.TuneBy(-hz); up.Click += (_, _) => _w.Services?.TuneBy(hz);
            ToolTip.SetTip(dn, $"Radio più in basso di {name} (tenendo premuto continua)"); ToolTip.SetTip(up, $"Radio più in alto di {name} (tenendo premuto continua)");
            var l = Ui.Text(name, 11, false, "YaText", true); l.HorizontalAlignment = HorizontalAlignment.Center; l.VerticalAlignment = VerticalAlignment.Center; l.MinWidth = 62; l.TextAlignment = TextAlignment.Center;
            Put(dn, r, 0); Put(l, r, 1); Put(up, r, 2); r++;
        }
        var rd = Rep("−"); var ru = Rep("+");
        rd.Click += (_, _) => _w.Services?.RitBy(-10); ru.Click += (_, _) => _w.Services?.RitBy(10);
        _rit.Click += (_, _) => _w.Services?.RitBy(0);
        ToolTip.SetTip(rd, "RIT −10 Hz: si sposta solo la ricezione"); ToolTip.SetTip(ru, "RIT +10 Hz: si sposta solo la ricezione"); ToolTip.SetTip(_rit, "Clic = RIT a zero");
        Put(rd, r, 0); Put(_rit, r, 1); Put(ru, r, 2); r++;
        _centre.Click += (_, _) => _w.Services?.CentreRtty();
        ToolTip.SetTip(_centre, "Sposta la radio finché il segnale RTTY agganciato cade sui toni impostati (ellissi dritte nella croce)");
        Put(_centre, r, 0, 3);
        Content = g; Background = Brushes.Transparent;
        ToolTip.SetTip(title, "Rotella qui sopra = ±10 Hz, con Maiusc ±100 Hz. La rotella funziona anche sulle cifre della frequenza in alto: si muove la cifra sotto il mouse");
        PointerWheelChanged += (_, e) =>
        {
            double d = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X; if (d == 0) return;
            _w.Services?.TuneBy((d > 0 ? 1 : -1) * (e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? 100 : 10)); e.Handled = true;
        };
    }

    public void SetRtty(bool rtty) => _centre.IsVisible = rtty;
    public void SetRit(int hz) => _rit.Content = hz == 0 ? "RIT 0" : $"RIT {hz:+0;-0}";
}
