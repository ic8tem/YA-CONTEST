// YA-CONTEST — GPL-3.0-or-later
// Disegno della croce di sintonia RTTY: mark in orizzontale, space in verticale.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Rtty;

namespace YaContest.App;

public sealed class RttyScope : Control
{
    static readonly IBrush Bg = new SolidColorBrush(Color.FromRgb(6, 10, 22)), Label = new SolidColorBrush(Color.FromRgb(255, 170, 70));
    static readonly IPen Axis = new Pen(new SolidColorBrush(Color.FromRgb(48, 60, 84)), 1), Trace = new Pen(new SolidColorBrush(Color.FromRgb(90, 225, 130)), 1);
    static readonly Typeface Tf = new(Ui.Mono);
    double _level;

    public CrossScope? Source { get; set; }

    public RttyScope()
    {
        ClipToBounds = true;
        ToolTip.SetTip(this, "Croce di sintonia: mark in orizzontale, space in verticale. Due ellissi dritte e in croce = sintonia giusta; inclinate = sposta la radio (o clic sulla cascata a metà fra le due tracce)");
    }

    public override void Render(DrawingContext ctx)
    {
        double w = Bounds.Width, h = Bounds.Height, cx = w / 2, cy = h / 2, r = Math.Min(w, h) / 2 - 6;
        ctx.FillRectangle(Bg, new Rect(0, 0, w, h));
        if (r < 8) return;
        ctx.DrawLine(Axis, new Point(cx - r, cy), new Point(cx + r, cy));
        ctx.DrawLine(Axis, new Point(cx, cy - r), new Point(cx, cy + r));
        ctx.DrawEllipse(null, Axis, new Point(cx, cy), r, r);
        ctx.DrawText(new FormattedText("M", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Tf, 10, Label), new Point(cx + r - 8, cy + 1));
        ctx.DrawText(new FormattedText("S", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Tf, 10, Label), new Point(cx + 3, cy - r));
        if (Source is not { } s) return;
        double peak = 0;
        for (int i = 0; i < s.Count; i++) { var (x, y) = s.Point(i); peak = Math.Max(peak, Math.Max(Math.Abs(x), Math.Abs(y))); }
        // ampiezza: sale subito, scende piano, così il fading si vede ma la figura non balla
        _level = Math.Max(peak, _level * 0.93);
        if (_level < 1e-5) return;
        double k = r * 0.92 / _level;
        var g = new StreamGeometry();
        using (var gc = g.Open())
        {
            for (int i = 0; i < s.Count; i++)
            {
                var (x, y) = s.Point(i); var p = new Point(cx + x * k, cy - y * k);
                if (i == 0) gc.BeginFigure(p, false); else gc.LineTo(p);
            }
            gc.EndFigure(false);
        }
        ctx.DrawGeometry(null, Trace, g);
    }
}
