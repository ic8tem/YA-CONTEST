// YA-CONTEST — GPL-3.0-or-later
// «TX VIETATO»: riquadro sopra il log quando la categoria multi-operatore vieta di trasmettere sulla banda in cui si è.
// Lampeggia solo il fondo, così la scritta (gialla col contorno nero) si legge sempre; il conto alla rovescia scorre.
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed class TxBanBanner : Control
{
    static readonly IBrush Red = new SolidColorBrush(Color.Parse("#E00000")), Dark = new SolidColorBrush(Color.Parse("#5C0000")), Yellow = new SolidColorBrush(Color.Parse("#FFE000"));
    static readonly IPen Edge = new Pen(new SolidColorBrush(Color.Parse("#FFD800")), 3), Outline = new Pen(Brushes.Black, 7, lineJoin: PenLineJoin.Round);

    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    TxBan? _ban;
    bool _dark;

    public TxBanBanner()
    {
        Height = 96; IsVisible = false; IsHitTestVisible = false; ClipToBounds = true;
        _timer.Tick += (_, _) => { _dark = !_dark; InvalidateVisual(); };
    }

    /// <summary>Il riquadro a tutta larghezza sopra <paramref name="below"/>.</summary>
    public static Control Over(Control below, TxBanBanner banner)
    {
        var d = new DockPanel();
        DockPanel.SetDock(banner, Dock.Top);
        d.Children.Add(banner); d.Children.Add(below);
        return d;
    }

    /// <summary>Divieto da mostrare; null = niente riquadro (e il timer si ferma).</summary>
    public TxBan? Ban
    {
        get => _ban;
        set
        {
            if (value == _ban) return;
            if ((value == null) != (_ban == null)) { _dark = false; IsVisible = value != null; if (value != null) _timer.Start(); else _timer.Stop(); }
            _ban = value;
            AutomationProperties.SetName(this, value == null ? "" : "TX VIETATO: " + value.Text(DateTime.UtcNow));
            InvalidateVisual();
        }
    }

    public override void Render(DrawingContext ctx)
    {
        if (_ban is not { } b || Bounds.Width < 20) return;
        double w = Bounds.Width, h = Bounds.Height;
        ctx.DrawRectangle(_dark ? Dark : Red, Edge, new Rect(1.5, 1.5, w - 3, h - 3));
        FormattedText T(string s, double size, IBrush br) => new(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(Ui.Sans, FontStyle.Normal, FontWeight.Bold), size, br);
        // colonna del log stretta: le scritte si rimpiccioliscono, non si tagliano
        FormattedText Fit(string s, double size, IBrush br) { var t = T(s, size, br); return t.Width > w - 24 ? T(s, Math.Max(8, size * (w - 24) / t.Width), br) : t; }
        var big = Fit("TX VIETATO", 36, Yellow);
        if (big.BuildGeometry(new Point((w - big.Width) / 2, 6 + (50 - big.Height) / 2)) is { } g) { ctx.DrawGeometry(null, Outline, g); ctx.DrawGeometry(Yellow, null, g); }
        var why = Fit(Lang.T(b.Text(DateTime.UtcNow)), 18, Brushes.White);
        ctx.DrawText(why, new Point((w - why.Width) / 2, 60 + (26 - why.Height) / 2));
    }
}
