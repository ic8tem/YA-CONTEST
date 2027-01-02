// YA-CONTEST — GPL-3.0-or-later
// Mappa: linea grigia fra giorno e notte sui planisferi, e stazioni degli spot sulla mappa dei locatori.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Geo;

namespace YaContest.App;

public sealed partial class MapCanvas
{
    // ------------------------------------------------------------------ linea grigia
    public bool ShowSun { get; set; } = true;
    public bool IsWorld => Kind is MapKind.CqZones or MapKind.ItuZones or MapKind.IotaIslands;
    static readonly IBrush NightShade = new SolidColorBrush(Color.Parse("#16213A"), 0.10);
    (long Minute, Rect Box, bool Dark) _sunKey;
    StreamGeometry? _sunWide, _sunNarrow, _sunLine;
    long _sunAsked;

    /// <summary>Ogni secondo: si ridisegna solo quando cambia il minuto.</summary>
    public void SunTick(DateTime utc)
    {
        long m = utc.Ticks / TimeSpan.TicksPerMinute;
        if (!ShowSun || !IsWorld || m == _sunAsked) return;
        _sunAsked = m; InvalidateVisual();
    }

    /// <summary>
    /// Giorno, crepuscolo e notte in tre toni e la linea dell'alba e del tramonto in giallo. Sui temi chiari si scurisce la notte; sugli scuri,
    /// dove il fondo è già quasi nero, si schiarisce il giorno. Le forme si rifanno solo se cambiano il minuto, il riquadro o il tema.
    /// </summary>
    void DrawSun(DrawingContext ctx, Func<double, double, Point> p, double latTop, double latBot)
    {
        if (!ShowSun) return;
        var now = DateTime.UtcNow; bool dark = Themes.Current.IsDark;
        var box = new Rect(p(-180, latTop), p(180, latBot));
        var key = (now.Ticks / TimeSpan.TicksPerMinute, box, dark);
        if (_sunLine == null || _sunKey != key)
        {
            _sunKey = key;
            _sunWide = Area(dark ? SunLine.Dark : SunLine.Sunset); _sunNarrow = Area(dark ? SunLine.Sunset : SunLine.Dark);
            _sunLine = new StreamGeometry();
            using var g = _sunLine.Open();
            bool open = false; double last = 0;
            foreach (var (lon, lat) in SunLine.Line(now, SunLine.Sunset))
            {
                bool seen = lat > latBot && lat < latTop;
                if (open && (!seen || Math.Abs(lon - last) > 180)) { g.EndFigure(false); open = false; }
                if (seen && open) g.LineTo(p(lon, lat)); else if (seen) { g.BeginFigure(p(lon, lat), false); open = true; }
                last = lon;
            }
            if (open) g.EndFigure(false);
        }
        IBrush shade = dark ? Themes.Brush("YaMapTextStrong", 0.07) : NightShade;
        ctx.DrawGeometry(shade, null, _sunWide!); ctx.DrawGeometry(shade, null, _sunNarrow!);
        ctx.DrawGeometry(null, new Pen(Themes.Brush("YaMult", 0.9), 1.4), _sunLine);

        // la parte al buio; coi temi scuri il rettangolo intorno la rovescia, e resta quella in luce
        StreamGeometry Area(double depth)
        {
            var geo = new StreamGeometry();
            using var g = geo.Open();
            g.SetFillRule(FillRule.EvenOdd);
            if (dark) { g.BeginFigure(box.TopLeft, true); g.LineTo(box.TopRight); g.LineTo(box.BottomRight); g.LineTo(box.BottomLeft); g.EndFigure(true); }
            foreach (var area in SunLine.Night(now, depth))
            {
                g.BeginFigure(p(area[0].Lon, area[0].Lat), true);
                for (int i = 1; i < area.Count; i++) g.LineTo(p(area[i].Lon, area[i].Lat));
                g.EndFigure(true);
            }
            return geo;
        }
    }

    // ------------------------------------------------------------------ stazioni degli spot
    public bool ShowStations { get; set; } = true;
    public IReadOnlyList<MapStation> Stations { get; set; } = Array.Empty<MapStation>();
    /// <summary>Clic sul segno di una stazione (il suo nominativo).</summary>
    public event Action<string>? StationClicked;
    readonly List<(Point P, string Call)> _marks = new();

    /// <summary>Clic su un segno; se il pallino di un QSO è più vicino vale quello. Vero = clic usato.</summary>
    bool ClickStation(Point at)
    {
        int i = MapStations.Nearest(_marks.Select(m => (m.P.X, m.P.Y)).ToList(), at.X, at.Y);
        if (i < 0) return false;
        double D(Point q) => (q.X - at.X) * (q.X - at.X) + (q.Y - at.Y) * (q.Y - at.Y);
        if (_dots.Any(d => D(d.P) < D(_marks[i].P))) return false;
        StationClicked?.Invoke(_marks[i].Call);
        return true;
    }

    /// <summary>Rombo per gli spot, viola se vengono dalla chat ON4KST; vuoto se si conosce solo il quadrato.</summary>
    void DrawStations(DrawingContext ctx, Func<double, double, Point> p)
    {
        _marks.Clear();
        if (!ShowStations) return;
        var b = Bounds; int names = 0;
        var face = new Typeface(PanelFontScope.Family(this) ?? Ui.Mono); double size = 10 * PanelFontScope.Factor(this);
        IBrush cluster = Themes.Brush("YaNew"), chat = YaContest.Panadapter.PanColors.Kst, text = Themes.Brush("YaMapTextStrong");
        Pen edge = new(text, 1), clusterEdge = new(cluster, 1.8), chatEdge = new(chat, 1.8);
        foreach (var s in Stations)
        {
            var (lon, lat) = Locator.Center(s.Locator);
            var c = p(lon, lat);
            if (c.X < 0 || c.Y < 0 || c.X > b.Width || c.Y > b.Height) continue;
            var geo = new StreamGeometry();
            using (var g = geo.Open()) { g.BeginFigure(c + new Point(0, -5), true); g.LineTo(c + new Point(5, 0)); g.LineTo(c + new Point(0, 5)); g.LineTo(c + new Point(-5, 0)); g.EndFigure(true); }
            ctx.DrawGeometry(s.SquareOnly ? null : s.Chat ? chat : cluster, !s.SquareOnly ? edge : s.Chat ? chatEdge : clusterEdge, geo);
            _marks.Add((c, s.Call));
            if (names++ >= MapStations.MaxNames) continue;
            var ft = new FormattedText(s.Call, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, text);
            ctx.DrawText(ft, new Point(c.X + 8 + ft.Width > b.Width ? c.X - 8 - ft.Width : c.X + 8, c.Y - ft.Height / 2));
        }
    }
}
