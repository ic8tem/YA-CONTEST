// YA-CONTEST — GPL-3.0-or-later
// Spettro e cascata VERTICALE per l'RTTY, come IonoTTY (OK2ZAW) e MMTTY: frequenza in orizzontale, spettro in alto,
// cascata sotto con la riga più nuova in alto (il tempo scorre verso il basso). Clic = centro della coppia mark/space;
// i marcatori nominali restano fermi, la posizione inseguita dall'AFC si vede con i triangoli verdi.
// Scala dei valori: quella di MMTTY/IonoTTY (core/spectrum.c), 2,5 unità per dB.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace YaContest.App;

public sealed class VWaterfall : Control
{
    /// <summary>Larghezze mostrate con la rotella (Hz): 0 = tutta la banda audio 0–3000 Hz.</summary>
    /// <summary>Larghezze con la rotella (Hz). SDR: 0 = tutta la banda 0–3000 Hz, poi zoom. Scheda audio: la radio
    /// ha già filtrato (500 Hz tipici in RTTY), quindi al più 600 Hz centrati sulla coppia.</summary>
    public static readonly int[] SpansSdr = { 0, 1000, 700, 500, 350 };
    public static readonly int[] SpansAudio = { 600, 500, 350 };
    /// <summary>Audio da un SDR (banda larga): spettro largo possibile. Falso con scheda audio o audio LAN della radio.</summary>
    public bool WideSource { get; private set; }
    int[] Spans => WideSource ? SpansSdr : SpansAudio;

    /// <summary>Sorgente e larghezza salvata per quella sorgente (fuori elenco = la prima: 0–3000 Hz per l'SDR, 600 Hz per l'audio).</summary>
    public void SetSource(bool wide, int savedSpan)
    {
        WideSource = wide;
        SetSpan(Array.IndexOf(Spans, savedSpan) >= 0 ? savedSpan : Spans[0]);
    }
    const int Rows = 300;
    const float UnitsPerDb = 2.5f;

    public double BinHz { get; set; } = 12000 / 2048.0;
    public double MarkHz { get; set; } = 2125;
    public double SpaceHz { get; set; } = 2295;
    public double Baud { get; set; } = 45.45;
    /// <summary>Scostamento audio inseguito dall'AFC (Hz, segno già nel verso dell'audio); NaN = non agganciato.</summary>
    public double AfcAudioHz { get; set; } = double.NaN;
    public double SnrDb { get; set; } = double.NaN;
    public bool Reversed { get; set; }
    public int SpanHz { get; private set; } = 600;
    /// <summary>Luminosità e contrasto 0..100 (Ctrl+rotella, Maiusc+rotella).</summary>
    public double Brightness { get; set; } = 50;
    public double Contrast { get; set; } = 50;

    /// <summary>Clic sinistro: centro della coppia (come IonoTTY e MMTTY).</summary>
    public event Action<double>? CentreClicked;
    /// <summary>Clic su un tono (1 = mark, 2 = space) o al centro della coppia (0): mute alla 2Tone.</summary>
    public event Action<int>? ToneClicked;
    /// <summary>Tono escluso: 0 nessuno, 1 mark, 2 space.</summary>
    public int MutedTone { get; set; }
    /// <summary>Clic destro: torna ai toni predefiniti (HAM, come MMTTY).</summary>
    public event Action? HamClicked;
    /// <summary>Cambiano luminosità, contrasto o larghezza (per salvarli).</summary>
    public event Action? ViewChanged;

    readonly float[] _disp = new float[1024];
    float[] _lv = Array.Empty<float>();
    int _nb, _b0, _head, _count;
    double _vf0 = -1, _vbw = -1;
    float _floor = -1;
    WriteableBitmap? _bmp;
    int[] _line = Array.Empty<int>();
    readonly int[] _pal = BuildPalette();
    double _hoverX = -1;
    bool _unpainted; float[] _sort = Array.Empty<float>();

    public VWaterfall()
    {
        ClipToBounds = true;
        Cursor = new Cursor(StandardCursorType.Cross);
        ToolTip.SetTip(this, "Clic a metà tra le due tracce = sintonia (AFC entro ±60 Hz) · clic su un tono = lo esclude se ha QRM (di nuovo o al centro = lo riprende) · clic destro = toni HAM · rotella = larghezza · Ctrl+rotella = luminosità · Maiusc+rotella = contrasto");
    }

    public void SetSpan(int hz) { SpanHz = hz; ResetHistory(); InvalidateVisual(); }
    public void ResetHistory() { _count = 0; _vf0 = -1; }

    double ViewF0 => SpanHz == 0 ? 0 : Math.Max(0, (MarkHz + SpaceHz) / 2 - SpanHz / 2.0);
    double ViewBw => SpanHz == 0 ? 3000 : SpanHz;
    double X2Hz(double x, double w) => ViewF0 + x / Math.Max(1, w) * ViewBw;
    double Hz2X(double f, double w) => (f - ViewF0) / ViewBw * w;

    /// <summary>Aggiunge una riga dello spettro (1024 valori, bin da <see cref="BinHz"/>); thread dell'interfaccia.</summary>
    public void AddRow(float[] bins)
    {
        int n = Math.Min(bins.Length, _disp.Length);
        for (int i = 0; i < n; i++)
        {
            // smussamento ±1 bin e nel tempo, come IonoTTY
            float v = 0.25f * bins[Math.Max(0, i - 1)] + 0.5f * bins[i] + 0.25f * bins[Math.Min(n - 1, i + 1)];
            _disp[i] = _count == 0 ? v : _disp[i] + 0.6f * (v - _disp[i]);
        }
        int b0 = Math.Max(0, (int)(ViewF0 / BinHz)), b1 = Math.Min(n, (int)Math.Ceiling((ViewF0 + ViewBw) / BinHz) + 1), nb = Math.Max(2, b1 - b0);
        if (nb != _nb || ViewF0 != _vf0 || ViewBw != _vbw || _lv.Length != Rows * nb)
        {
            _nb = nb; _b0 = b0; _vf0 = ViewF0; _vbw = ViewBw;
            _lv = new float[Rows * nb]; _count = 0; _head = 0;
        }
        _head = (_head - 1 + Rows) % Rows;   // la riga nuova va in alto
        Array.Copy(_disp, b0, _lv, _head * nb, Math.Min(nb, n - b0));
        // fondo del rumore (seguito piano, come IonoTTY spec_floor_update): 20° percentile dei soli bin dentro
        // il filtro della radio, cioè almeno 10 dB sopra il silenzio fuori banda (200–3000 Hz). Contando anche
        // il silenzio fuori dal filtro, la banda passante diventerebbe tutta bianca.
        int lo = Math.Min(n - 8, (int)(200 / BinHz)), hi = Math.Min(n, (int)(3000 / BinHz) + 1);
        if (_sort.Length != Math.Max(8, hi - lo)) _sort = new float[Math.Max(8, hi - lo)];
        var all = _sort; Array.Copy(_disp, lo, all, 0, Math.Min(all.Length, n - lo)); Array.Sort(all);
        float quiet = all[all.Length / 10], bar = quiet + 10 * UnitsPerDb;
        int from = 0; while (from < all.Length && all[from] < bar) from++;   // già in ordine: dentro la banda = da qui in poi
        int inBand = all.Length - from;
        float f = inBand >= 8 ? all[from + inBand / 5] : all[all.Length / 5];
        _floor = _floor < 0 ? f : _floor + 0.1f * (f - _floor);
        if (_count < Rows) _count++;
        _unpainted = true;
        if (YaContest.Panadapter.DrawCache.IsShown(this)) InvalidateVisual();
    }

    void Paint()
    {
        _unpainted = false;
        if (_nb <= 0) return;
        if (_bmp == null || _bmp.PixelSize.Width != _nb)
        {
            _bmp?.Dispose();
            _bmp = new WriteableBitmap(new PixelSize(_nb, Rows), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        }
        if (_line.Length != _nb) _line = new int[_nb];
        // nero poco sopra il rumore (luminosità ±10 dB), gamma 15..60 dB secondo il contrasto
        float black = _floor - UnitsPerDb * (float)(3 + (Brightness - 50) * 0.2);
        float range = UnitsPerDb * (float)(60 - Math.Clamp(Contrast, 0, 100) * 0.45);
        float scale = 255f / range;
        using var fb = _bmp.Lock();
        for (int r = 0; r < Rows; r++)
        {
            if (r < _count)
            {
                int row = (_head + r) % Rows;
                for (int x = 0; x < _nb; x++)
                {
                    float v = (_lv[row * _nb + x] - black) * scale;
                    _line[x] = _pal[v <= 0 ? 0 : v >= 255 ? 255 : (int)v];
                }
            }
            else Array.Fill(_line, _pal[0]);
            Marshal.Copy(_line, 0, fb.Address + r * fb.RowBytes, _nb);
        }
    }

    static int[] BuildPalette()
    {
        // blu notte → verde → giallo → bianco, la stessa della cascata CW
        var stops = new (double p, byte r, byte g, byte b)[] { (0, 4, 10, 60), (0.4, 10, 40, 140), (0.62, 20, 150, 120), (0.8, 60, 230, 60), (0.93, 230, 240, 70), (1, 255, 255, 255) };
        var pal = new int[256];
        for (int i = 0; i < 256; i++)
        {
            double x = i / 255.0; int k = 0;
            while (k < stops.Length - 2 && x > stops[k + 1].p) k++;
            var a = stops[k]; var b = stops[k + 1];
            double t = Math.Clamp((x - a.p) / (b.p - a.p), 0, 1);
            byte rr = (byte)(a.r + (b.r - a.r) * t), gg = (byte)(a.g + (b.g - a.g) * t), bb = (byte)(a.b + (b.b - a.b) * t);
            pal[i] = unchecked((int)0xFF000000) | (rr << 16) | (gg << 8) | bb;
        }
        return pal;
    }

    static readonly IBrush Bg = new SolidColorBrush(Color.FromRgb(6, 10, 30));
    static readonly IBrush SpecFill = new SolidColorBrush(Color.FromArgb(110, 60, 200, 120));
    static readonly IPen SpecPen = new Pen(new SolidColorBrush(Color.FromRgb(110, 240, 150)), 1);
    static readonly IBrush Band = new SolidColorBrush(Color.FromArgb(40, 255, 170, 60));
    static readonly IPen MarkPen = new Pen(new SolidColorBrush(Color.FromRgb(255, 150, 60)), 1.2);
    static readonly IPen SpacePen = new Pen(new SolidColorBrush(Color.FromRgb(255, 150, 60)), 1.2, new DashStyle(new double[] { 3, 3 }, 0));
    static readonly IBrush Orange = new SolidColorBrush(Color.FromRgb(255, 160, 70));
    static readonly IBrush Afc = new SolidColorBrush(Color.FromRgb(90, 255, 110));
    static readonly IPen AfcPen = new Pen(new SolidColorBrush(Color.FromArgb(200, 90, 255, 110)), 1, new DashStyle(new double[] { 2, 2 }, 0));
    static readonly IPen Ghost = new Pen(new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)), 1, new DashStyle(new double[] { 2, 3 }, 0));
    static readonly IPen Grid = new Pen(new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)), 1);
    static readonly IBrush Muted = new SolidColorBrush(Color.FromArgb(160, 255, 255, 255));
    static readonly IBrush MuteVeil = new SolidColorBrush(Color.FromArgb(120, 70, 70, 70));
    static readonly Typeface Tf = new("Consolas, Menlo, DejaVu Sans Mono, monospace");

    public override void Render(DrawingContext ctx)
    {
        double w = Bounds.Width, h = Bounds.Height;
        if (w < 20 || h < 30) return;
        if (_unpainted) Paint();   // più righe insieme si colorano una volta sola
        ctx.FillRectangle(Bg, new Rect(0, 0, w, h));
        const double axisH = 12;
        double specH = Math.Max(20, Math.Round(h * 0.30)), wfTop = specH + 1, wfH = Math.Max(1, h - wfTop - axisH);

        // cascata: bitmap (una riga di pixel per FFT) stirato sull'area
        if (_bmp != null && _count > 0)
        {
            double rowsShown = Math.Min(Rows, Math.Max(1, wfH));
            var src = new Rect(0, 0, _nb, rowsShown);
            double x0 = Hz2X(_b0 * BinHz, w), x1 = Hz2X((_b0 + _nb) * BinHz, w);
            ctx.DrawImage(_bmp, src, new Rect(x0, wfTop, x1 - x0, wfH));
        }

        // spettro in alto: traccia piena, 10 dB per divisione a partire da 8 dB sotto il rumore
        double dbSpan = 60, baseV = _floor - 8 * UnitsPerDb;
        for (int d = 10; d < dbSpan; d += 10) { double y = specH - d / dbSpan * specH; ctx.DrawLine(Grid, new Point(0, y), new Point(w, y)); }
        if (_count > 0 && _nb > 1)
        {
            var g = new StreamGeometry();
            using (var gc = g.Open())
            {
                gc.BeginFigure(new Point(Hz2X(_b0 * BinHz, w), specH), true);
                for (int i = 0; i < _nb; i++)
                {
                    int b = _b0 + i; if (b >= _disp.Length) break;
                    double y = specH - Math.Clamp((_disp[b] - baseV) / UnitsPerDb / dbSpan, 0, 1) * (specH - 2);
                    gc.LineTo(new Point(Hz2X(b * BinHz, w), y));
                }
                gc.LineTo(new Point(Hz2X((_b0 + _nb - 1) * BinHz, w), specH));
                gc.EndFigure(true);
            }
            ctx.DrawGeometry(SpecFill, SpecPen, g);
        }

        // marcatori: fasce ±0,8·baud, mark continua e space tratteggiata nello spettro, tacche in cima alla cascata
        double xm = Hz2X(MarkHz, w), xs = Hz2X(SpaceHz, w), bw = Math.Max(2, Hz2X(0.8 * Baud, w) - Hz2X(0, w));
        ctx.FillRectangle(Band, new Rect(xm - bw, 0, 2 * bw, specH));
        ctx.FillRectangle(Band, new Rect(xs - bw, 0, 2 * bw, specH));
        ctx.DrawLine(MarkPen, new Point(xm, 0), new Point(xm, specH));
        ctx.DrawLine(SpacePen, new Point(xs, 0), new Point(xs, specH));
        ctx.FillRectangle(Orange, new Rect(xm - 1.5, wfTop, 3, 7));
        ctx.FillRectangle(Orange, new Rect(xs - 1.5, wfTop, 3, 7));
        Text(ctx, $"M {MarkHz:0}" + (MutedTone == 1 ? " ✕" : ""), xm - 2, 1, MutedTone == 1 ? Muted : Orange, right: true);
        Text(ctx, $"S {SpaceHz:0}" + (MutedTone == 2 ? " ✕" : ""), xs + 3, 1, MutedTone == 2 ? Muted : Orange);
        if (MutedTone is 1 or 2)
        {
            // tono escluso: velato in grigio, nello spettro e nella cascata
            double xx = MutedTone == 1 ? xm : xs;
            ctx.FillRectangle(MuteVeil, new Rect(xx - bw, 0, 2 * bw, h - axisH));
        }

        // AFC: dove il decodificatore insegue davvero il segnale
        if (!double.IsNaN(AfcAudioHz))
        {
            foreach (var f in new[] { MarkHz + AfcAudioHz, SpaceHz + AfcAudioHz })
            {
                double x = Hz2X(f, w);
                ctx.DrawLine(AfcPen, new Point(x, 12), new Point(x, specH));
                var tri = new StreamGeometry();
                using (var tc = tri.Open()) { tc.BeginFigure(new Point(x - 4, wfTop), true); tc.LineTo(new Point(x + 4, wfTop)); tc.LineTo(new Point(x, wfTop + 7)); tc.EndFigure(true); }
                ctx.DrawGeometry(Afc, null, tri);
            }
        }

        // sotto il mouse: dove andranno mark e space col clic
        if (_hoverX >= 0)
        {
            double c = X2Hz(_hoverX, w), sh = SpaceHz - MarkHz;
            foreach (var f in new[] { c - sh / 2, c + sh / 2 }) { double x = Hz2X(f, w); ctx.DrawLine(Ghost, new Point(x, 0), new Point(x, h - axisH)); }
            Text(ctx, $"{c:0} Hz", _hoverX + 4, 13, Brushes.White);
        }

        // stato in alto a destra
        var st = (double.IsNaN(AfcAudioHz) ? "in ascolto" : $"AFC {AfcAudioHz:+0;-0;0} Hz") + (double.IsNaN(SnrDb) ? "" : $" · SNR {SnrDb:0} dB") + (Reversed ? " · REV" : "")
                 + (SpanHz == 0 ? "" : $" · {SpanHz} Hz");
        Text(ctx, st, w - 4, h - axisH - 13, double.IsNaN(AfcAudioHz) ? Muted : Afc, right: true);   // in basso a destra sulla cascata: non copre le etichette M/S

        // scala delle frequenze
        ctx.FillRectangle(Bg, new Rect(0, h - axisH, w, axisH));
        int step = new[] { 50, 100, 200, 500 }.FirstOrDefault(s => s / ViewBw * w >= 36, 1000);   // almeno 36 px fra un numero e l'altro
        for (int f = (int)Math.Ceiling(ViewF0 / step) * step; f <= ViewF0 + ViewBw; f += step)
        {
            double x = Hz2X(f, w);
            ctx.DrawLine(Grid, new Point(x, h - axisH), new Point(x, h - axisH + 3));
            if (x > 12 && x < w - 20) Text(ctx, f.ToString(CultureInfo.InvariantCulture), x, h - axisH + 1, Muted, centre: true);
        }
    }

    static void Text(DrawingContext ctx, string s, double x, double y, IBrush b, bool right = false, bool centre = false)
    {
        var ft = YaContest.Panadapter.DrawCache.Text(Lang.T(s), Tf, 10, b);
        if (right) x -= ft.Width; else if (centre) x -= ft.Width / 2;
        ctx.DrawText(ft, new Point(x, y));
    }

    protected override void OnPointerMoved(PointerEventArgs e) { _hoverX = e.GetPosition(this).X; InvalidateVisual(); base.OnPointerMoved(e); }
    protected override void OnPointerExited(PointerEventArgs e) { _hoverX = -1; InvalidateVisual(); base.OnPointerExited(e); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        var p = e.GetCurrentPoint(this);
        if (p.Properties.IsLeftButtonPressed)
        {
            // come 2Tone: clic su un tono = lo si esclude (o lo si riprende), clic al centro della coppia = entrambi;
            // altrove = sintonia sul centro cliccato
            double hz = X2Hz(p.Position.X, Bounds.Width), off = double.IsNaN(AfcAudioHz) ? 0 : AfcAudioHz;
            double near = Math.Max(12, 0.5 * Baud), centre = (MarkHz + SpaceHz) / 2 + off;
            if (Math.Abs(hz - (MarkHz + off)) <= near) ToneClicked?.Invoke(1);
            else if (Math.Abs(hz - (SpaceHz + off)) <= near) ToneClicked?.Invoke(2);
            else if (MutedTone != 0 && Math.Abs(hz - centre) <= near) ToneClicked?.Invoke(0);
            else CentreClicked?.Invoke(Math.Round(hz));
        }
        else if (p.Properties.IsRightButtonPressed) HamClicked?.Invoke();
        e.Handled = true;
        base.OnPointerPressed(e);
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        int dir = (e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X) > 0 ? 1 : -1;
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) Brightness = Math.Clamp(Brightness + 10 * dir, 0, 100);
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) Contrast = Math.Clamp(Contrast + 10 * dir, 0, 100);
        else
        {
            int i = Array.IndexOf(Spans, SpanHz); if (i < 0) i = 0;
            SetSpan(Spans[Math.Clamp(i + dir, 0, Spans.Length - 1)]);   // rotella in su = più stretto (zoom)
        }
        Paint(); InvalidateVisual(); ViewChanged?.Invoke();
        e.Handled = true;
        base.OnPointerWheelChanged(e);
    }
}
