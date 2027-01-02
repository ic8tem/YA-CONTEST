// YA-CONTEST — GPL-3.0-or-later
// Rosa del puntamento: spicchi = quanto c'è da collegare in ogni direzione, lobo dell'antenna, direzione consigliata.
// Il clic gira l'antenna lì, come il quadrante di YA-ROT di IC8TEM.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using YaContest.Core.Net;

namespace YaContest.Vhf.Tools;

public sealed class AimRose : Control
{
    static readonly IBrush Wedge = new SolidColorBrush(Color.Parse("#2F8F5B")), Lobe = new SolidColorBrush(Color.Parse("#FFB340"), 0.28), Txt = new SolidColorBrush(Color.Parse("#9FB0D0"));
    static readonly Pen Ring = new(new SolidColorBrush(Color.Parse("#2B3B5F")), 1), Hand = new(new SolidColorBrush(Color.Parse("#FFB340")), 3);
    static readonly IBrush Forbidden = new SolidColorBrush(Color.Parse("#E5484D"), 0.3);
    static readonly Pen Hint = new(new SolidColorBrush(Color.Parse("#4BD97A")), 3, new DashStyle(new double[] { 2.5, 2 }, 0));
    double[] _s = Array.Empty<double>(); double? _az; double _beam = 30; int? _hint; VhfLinkSectors? _no;

    public event Action<int>? Picked;

    public AimRose()
    {
        Cursor = new Cursor(StandardCursorType.Hand);
        PointerPressed += (_, e) =>
        {
            var p = e.GetPosition(this) - new Point(Bounds.Width / 2, Bounds.Height / 2);
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || Math.Abs(p.X) + Math.Abs(p.Y) < 12) return;
            Picked?.Invoke(((int)Math.Round(Math.Atan2(p.X, -p.Y) * 180 / Math.PI) + 360) % 360);
        };
    }

    public void Set(double[] scores, double? az, double beam, int? hint, VhfLinkSectors? forbidden = null)
    {
        if (ReferenceEquals(scores, _s) && az == _az && beam == _beam && hint == _hint && ReferenceEquals(forbidden, _no)) return;
        _no = forbidden; _s = scores; _az = az; _beam = beam; _hint = hint; InvalidateVisual();
    }

    public override void Render(DrawingContext ctx)
    {
        ctx.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        var c = new Point(Bounds.Width / 2, Bounds.Height / 2);
        double r = Math.Min(Bounds.Width, Bounds.Height) / 2 - 20;
        if (r < 20) return;
        Point P(double a, double d) => c + new Point(d * Math.Sin(a * Math.PI / 180), -d * Math.Cos(a * Math.PI / 180));
        void Slice(IBrush b, double a0, double a1, double d)
        {
            var g = new StreamGeometry();
            using (var x = g.Open()) { x.BeginFigure(c, true); x.LineTo(P(a0, d)); x.ArcTo(P(a1, d), new Size(d, d), 0, a1 - a0 > 180, SweepDirection.Clockwise); x.EndFigure(true); }
            ctx.DrawGeometry(b, null, g);
        }
        foreach (var f in new[] { 1 / 3.0, 2 / 3.0, 1 }) ctx.DrawEllipse(null, Ring, c, r * f, r * f);
        double max = _s.Length == 360 ? _s.Max() : 0;
        if (max > 0)
            for (int a = 0; a < 360; a += 5) { double d = _s[a] / max * r; if (d >= 2) Slice(Wedge, a - 2.2, a + 2.2, d); }
        if (_no is { Show: true }) foreach (var n in _no.List) Slice(Forbidden, n.From, n.From + n.Width, r);
        if (_az is double az) { Slice(Lobe, az - _beam / 2, az + _beam / 2, r); ctx.DrawLine(Hand, c, P(az, r)); }
        if (_hint is int h) ctx.DrawLine(Hint, c, P(h, r));
        for (int a = 0; a < 360; a += 45)
        {
            var t = new FormattedText(a switch { 0 => "N", 90 => "E", 180 => "S", 270 => "W", _ => a.ToString() }, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 12, Txt);
            ctx.DrawText(t, P(a, r + 11) - new Point(t.Width / 2, t.Height / 2));
        }
    }
}
