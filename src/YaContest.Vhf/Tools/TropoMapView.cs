// YA-CONTEST — GPL-3.0-or-later
// Mappa della previsione tropo propria (GFS): colori senza numeri, coste e confini, e verso ogni paese una linea che dice
// se c'è un condotto. Solo disegno: i conti stanno in OwnForecast e DuctReport.
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using YaContest.Core;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

internal sealed class TropoMapView : Control
{
    const int Fine = 6;   // punti per cella della griglia
    internal static readonly Color Likely = Color.Parse("#4BD97A"), Possible = Color.Parse("#FFB340"), NoData = Color.Parse("#B9A4FF"), None = Color.Parse("#9FB0D0");
    static readonly IBrush Sea = new SolidColorBrush(Color.Parse("#0C1220")), Dark = new SolidColorBrush(Color.Parse("#0C1220")), White = Brushes.White, Soft = new SolidColorBrush(Color.Parse("#C6D2EA"));

    OwnForecast.Snapshot? _s; DuctReport? _rep; string _band = "2", _sel = ""; DateTime _at, _now; GeoPoint? _me;
    WriteableBitmap? _img; (OwnForecast.Snapshot?, DateTime, int) _imgKey;
    StreamGeometry? _coast, _border; (Rect, OwnForecast.Box) _geoKey;
    /// <summary>Paese scelto col mouse (vuoto = la zona della stazione).</summary>
    public event Action<string>? Picked;

    public TropoMapView() { ClipToBounds = true; Borders.Ready(() => Dispatcher.UIThread.Post(() => { _coast = null; InvalidateVisual(); })); }

    public void Set(OwnForecast.Snapshot? s, DuctReport? rep, string band, DateTime at, DateTime now, GeoPoint? me, string sel)
    {
        _s = s; _rep = rep; _band = band; _at = at; _now = now; _me = me; _sel = sel;
        int f = OwnForecast.FreqIndex(Math.Max(1, DuctCheck.Mhz(band)));
        if (_imgKey != (s, at, f)) { _img?.Dispose(); _img = s == null ? null : Paint(s, at, f); _imgKey = (s, at, f); }
        InvalidateVisual();
    }

    internal static (byte R, byte G, byte B)? Shade(double v)
    {
        if (double.IsNaN(v) || v < 0.5) return null;
        var c = ((SolidColorBrush)VhfTools.IndexBrush(v)).Color; return (c.R, c.G, c.B);
    }

    static WriteableBitmap Paint(OwnForecast.Snapshot s, DateTime at, int freq)
    {
        int w = (s.Cols - 1) * Fine + 1, h = (s.Rows - 1) * Fine + 1;
        var px = new byte[w * h * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (Shade(OwnForecast.Value(s, s.Area.LatMin + (h - 1 - y) * s.Step / Fine, s.Area.LonMin + x * s.Step / Fine, at, freq)) is not { } c) continue;
                int i = (y * w + x) * 4; px[i] = c.B; px[i + 1] = c.G; px[i + 2] = c.R; px[i + 3] = 255;
            }
        var b = new WriteableBitmap(new PixelSize(w, h), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using var fb = b.Lock();
        for (int y = 0; y < h; y++) Marshal.Copy(px, y * w * 4, fb.Address + y * fb.RowBytes, w * 4);
        return b;
    }

    /// <summary>Riquadro della mappa dentro il controllo, con le proporzioni giuste alla latitudine di mezzo.</summary>
    internal static Rect Fit(Size size, OwnForecast.Box a)
    {
        double k = Math.Cos((a.LatMin + a.LatMax) / 2.0 * Math.PI / 180), w = (a.LonMax - a.LonMin) * k, h = a.LatMax - a.LatMin, z = Math.Min(size.Width / w, size.Height / h);
        return new Rect((size.Width - w * z) / 2, (size.Height - h * z) / 2, w * z, h * z);
    }
    static Point At(Rect r, OwnForecast.Box a, double lat, double lon) => new(r.X + (lon - a.LonMin) / (a.LonMax - a.LonMin) * r.Width, r.Bottom - (lat - a.LatMin) / (a.LatMax - a.LatMin) * r.Height);

    public override void Render(DrawingContext ctx)
    {
        ctx.FillRectangle(Sea, new Rect(Bounds.Size));
        if (_s is not { } s || Bounds.Width < 50 || Bounds.Height < 50) return;
        var a = s.Area; var r = Fit(Bounds.Size, a);
        using var clip = ctx.PushClip(r);
        if (_img != null) using (ctx.PushOpacity(0.6)) ctx.DrawImage(_img, r);
        if (_coast == null || _geoKey != (r, a)) { _coast = Borders.Build(r, a, true); _border = Borders.Build(r, a, false); _geoKey = (r, a); }
        if (_border != null) ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#7F8FB0")), 0.7), _border);
        if (_coast != null) ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#E8EEFB")), 1), _coast);
        if (_me is not { } me) return;
        var c = At(r, a, me.Lat, me.Lon);
        var rows = _rep?.Rows ?? (IReadOnlyList<DuctRow>)Array.Empty<DuctRow>();
        // prima i «no», poi il resto: le linee che contano restano sopra
        foreach (var x in rows.Where(x => x.Bands.ContainsKey(_band)).OrderBy(x => Rank(x.Bands[_band].Best.Verdict)))
        {
            var p = x.Bands[_band]; var v = Now(p); var to = At(r, a, x.Target.Lat, x.Target.Lon);
            bool later = v < DuctVerdict.Possible && p.Best.Verdict > v && p.Best.Verdict >= DuctVerdict.Possible;
            var col = Of(later ? p.Best.Verdict : v);
            var pen = v switch
            {
                DuctVerdict.Likely => new Pen(new SolidColorBrush(col), 6, lineCap: PenLineCap.Round),
                DuctVerdict.Possible => new Pen(new SolidColorBrush(col), 4, lineCap: PenLineCap.Round),
                DuctVerdict.NoData => new Pen(new SolidColorBrush(col), 1.5, DashStyle.Dash),
                _ => later ? new Pen(new SolidColorBrush(col), 2, DashStyle.Dash) : new Pen(new SolidColorBrush(col, 0.45), 1),
            };
            if (x.Target.Prefix == _sel) ctx.DrawLine(new Pen(White, pen.Thickness + 3, lineCap: PenLineCap.Round), c, to);
            ctx.DrawLine(pen, c, to);
        }
        foreach (var x in rows.Where(x => x.Bands.ContainsKey(_band)))
        {
            var p = x.Bands[_band]; var v = p.Best.Verdict; var to = At(r, a, x.Target.Lat, x.Target.Lon);
            bool on = v != DuctVerdict.No;
            double tx = Math.Max(r.X + 18, Math.Min(r.Right - 18, to.X)), ty = Math.Max(r.Y + 10, Math.Min(r.Bottom - 26, to.Y));
            Label(ctx, x.Target.Prefix, new Point(tx, ty), on || x.Target.Prefix == _sel ? 15 : 12, x.Target.Prefix == _sel ? VhfTools.Gold : on ? White : Soft);
            if (on) Label(ctx, Lang.T(DuctText.Verdict(v)) + (v == DuctVerdict.NoData ? "" : " " + DuctText.When(p, _now)), new Point(tx, ty + 15), 12, new SolidColorBrush(Of(v)), r);
        }
        ctx.DrawEllipse(VhfTools.Gold, new Pen(Brushes.Black, 1), c, 5, 5);
    }

    DuctVerdict Now(DuctPeriod p) => p.All.FirstOrDefault(n => n.Utc == _at)?.Verdict ?? DuctVerdict.NoData;
    static int Rank(DuctVerdict v) => v switch { DuctVerdict.No => 0, DuctVerdict.NoData => 1, DuctVerdict.Possible => 2, _ => 3 };
    internal static Color Of(DuctVerdict v) => v switch { DuctVerdict.Likely => Likely, DuctVerdict.Possible => Possible, DuctVerdict.NoData => NoData, _ => None };

    static void Label(DrawingContext ctx, string text, Point mid, double size, IBrush fill, Rect? keep = null)
    {
        var ft = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.Bold), size, fill);
        double x = mid.X - ft.Width / 2; if (keep is { } k) x = Math.Max(k.X + 3, Math.Min(k.Right - 3 - ft.Width, x));
        if (ft.BuildGeometry(new Point(x, mid.Y - ft.Height / 2)) is not { } g) return;
        ctx.DrawGeometry(null, new Pen(Dark, 4, lineJoin: PenLineJoin.Round), g);   // bordo scuro: si legge su ogni colore
        ctx.DrawGeometry(fill, null, g);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_s is not { } s || _rep is not { } rep || _me is not { } me) return;
        var r = Fit(Bounds.Size, s.Area); var p = e.GetPosition(this); var c = At(r, s.Area, me.Lat, me.Lon);
        Picked?.Invoke(Hit(rep.Rows.Select(x => (x.Target.Prefix, At(r, s.Area, x.Target.Lat, x.Target.Lon))), c, p));
    }

    /// <summary>Paese sotto il mouse: il nome entro 26 punti, altrimenti la linea entro 8; vuoto = niente.</summary>
    internal static string Hit(IEnumerable<(string Prefix, Point At)> places, Point home, Point p)
    {
        static double D(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        if (D(home, p) < 12) return "";
        double Line(Point to)
        {
            double dx = to.X - home.X, dy = to.Y - home.Y, l2 = dx * dx + dy * dy; if (l2 < 1) return D(home, p);
            double t = Math.Max(0, Math.Min(1, ((p.X - home.X) * dx + (p.Y - home.Y) * dy) / l2)); return D(new Point(home.X + t * dx, home.Y + t * dy), p);
        }
        var l = places.Select(x => (x.Prefix, Name: D(x.At, p), Line: Line(x.At))).ToList();
        if (l.Count == 0) return "";
        var n = l.OrderBy(x => x.Name).First(); if (n.Name <= 26) return n.Prefix;
        var q = l.OrderBy(x => x.Line).First(); return q.Line <= 8 ? q.Prefix : "";
    }

    /// <summary>Coste e confini di Stato: Natural Earth 1:50m (pubblico dominio), lo stesso file della mappa di YA-CONTEST.</summary>
    static class Borders
    {
        static volatile List<(bool Coast, float[] P)>? _lines; static Task? _load;
        public static void Ready(Action done)
        {
            if (_lines != null) return;
            _load ??= Task.Run(() => _lines = Read(Path.Combine(AppContext.BaseDirectory, "data", "maps", "borders.json")));
            _load.ContinueWith(_ => done());
        }

        static List<(bool, float[])> Read(string path)
        {
            var l = new List<(bool, float[])>();
            try
            {
                using var d = JsonDocument.Parse(File.ReadAllText(path));
                foreach (var x in d.RootElement.GetProperty("lines").EnumerateArray())
                    l.Add((x.GetProperty("k").GetString() == "coast", x.GetProperty("p").EnumerateArray().Select(v => (float)v.GetDouble()).ToArray()));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or InvalidOperationException) { }   // senza il file resta la mappa dei colori
            return l;
        }

        public static StreamGeometry? Build(Rect r, OwnForecast.Box a, bool coast)
        {
            if (_lines is not { } lines) return null;
            var g = new StreamGeometry();
            using var o = g.Open();
            foreach (var (k, p) in lines)
            {
                if (k != coast) continue;
                bool open = false;
                for (int i = 0; i + 1 < p.Length; i += 2)
                {
                    if (p[i] < a.LonMin - 1 || p[i] > a.LonMax + 1 || p[i + 1] < a.LatMin - 1 || p[i + 1] > a.LatMax + 1) { if (open) o.EndFigure(false); open = false; continue; }
                    var q = At(r, a, p[i + 1], p[i]);
                    if (open) o.LineTo(q); else { o.BeginFigure(q, false); open = true; }
                }
                if (open) o.EndFigure(false);
            }
            return g;
        }
    }
}
