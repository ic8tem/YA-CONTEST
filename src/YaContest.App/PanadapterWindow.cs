// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace YaContest.App;

/// <summary>Finestra del panadapter SDRplay: spettro e cascata larghi quanto la banda ricevuta; clic = QSY della radio.</summary>
public sealed class PanadapterWindow : Window
{
    readonly AppServices _svc;
    readonly PanadapterView _view;
    readonly Action<float[], double, double> _onRow;

    public PanadapterWindow(AppServices svc, MainWindow w)
    {
        _svc = svc;
        Title = "YA-CONTEST — panadapter SDRplay"; Width = 1100; Height = 420;
        this.Res(BackgroundProperty, "YaPanel");
        _view = new PanadapterView(svc, w);
        var zin = new Button { Content = "+", Padding = new Thickness(8, 0) }; var zout = new Button { Content = "−", Padding = new Thickness(8, 0) };
        var lbl = new TextBlock { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, Margin = new Thickness(8, 0) };
        lbl.Res(TextBlock.ForegroundProperty, "YaText");
        void Upd() => lbl.Text = _view.ZoomLabel;
        zin.Click += (_, _) => { _view.Zoom(+1); Upd(); }; zout.Click += (_, _) => { _view.Zoom(-1); Upd(); };
        _view.ZoomChanged += Upd; Upd();
        ToolTip.SetTip(zin, "Ingrandisci (anche Ctrl + rotella)"); ToolTip.SetTip(zout, "Riduci (anche Ctrl + rotella)");
        var bar = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 4, Margin = new Thickness(6, 4), Children = { zout, zin, lbl } };
        var dock = new DockPanel();
        DockPanel.SetDock(bar, Dock.Top); dock.Children.Add(bar); dock.Children.Add(_view);
        Content = dock;
        _onRow = (row, center, rate) => Dispatcher.UIThread.Post(() => _view.AddRow(row, center, rate));
        svc.PanadapterRow += _onRow;
        Closed += (_, _) => { svc.PanadapterRow -= _onRow; svc.ClosePanadapter(); };
    }

    public void RigMoved() => _view.InvalidateVisual();
}

/// <summary>Spettro (sopra) e cascata (sotto) dell'IQ dell'SDR, con la scala in frequenza vera e la linea della radio.</summary>
public sealed class PanadapterView : Control
{
    const int Cols = 1024, Rows = 300;
    const double AxisH = 18;
    readonly AppServices _svc; readonly MainWindow _w;
    readonly float[][] _hist = new float[Rows][];
    int _head, _count;
    float[] _last = new float[Cols];
    double _centerIf, _rate;
    float _floor = -100;
    WriteableBitmap? _bmp;
    readonly int[] _pal = BuildPalette();
    double _hoverX = -1;
    public double RangeDb { get; set; } = 50;
    static readonly int[] Zooms = { 1, 2, 4, 8, 16, 32 };
    int _zi;
    double _viewLo = double.NaN;   // primo Hz (IF dell'SDR) mostrato: se cambia, la cascata riparte
    public event Action? ZoomChanged;
    double ViewSpan => _rate / Zooms[_zi];
    public string ZoomLabel => _rate > 0 ? $"×{Zooms[_zi]} · {ViewSpan / 1000:0.#} kHz" : $"×{Zooms[_zi]}";

    public void Zoom(int dir)
    {
        _zi = Math.Clamp(_zi + dir, 0, Zooms.Length - 1);
        _count = 0; _viewLo = double.NaN;
        ZoomChanged?.Invoke(); InvalidateVisual();
    }

    /// <summary>Centro della vista (Hz IF): la frequenza della radio, tenuta dentro la banda ricevuta.</summary>
    double ViewCenter()
    {
        double half = (_rate - ViewSpan) / 2, rig = _svc.SdrRfToIfHz(_w.FreqKHz);
        return Math.Clamp(rig, _centerIf - half, _centerIf + half);
    }

    public PanadapterView(AppServices svc, MainWindow w)
    {
        _svc = svc; _w = w; ClipToBounds = true;
        Cursor = new Cursor(StandardCursorType.Cross);
        for (int i = 0; i < Rows; i++) _hist[i] = new float[Cols];
    }

    /// <summary>Riga nuova (bin in dB, centro IF dell'SDR, campionamento): si riduce a <see cref="Cols"/> colonne col massimo.</summary>
    public void AddRow(float[] bins, double centerIfHz, double rate)
    {
        if (rate != _rate || Math.Abs(centerIfHz - _centerIf) > 1) { _count = 0; }   // cambiato centro: la cascata riparte
        bool firstRate = _rate <= 0;
        _centerIf = centerIfHz; _rate = rate;
        if (firstRate) ZoomChanged?.Invoke();
        // finestra mostrata (con lo zoom): se si sposta di più di una colonna la cascata riparte
        double lo = ViewCenter() - ViewSpan / 2;
        if (double.IsNaN(_viewLo) || Math.Abs(lo - _viewLo) > ViewSpan / Cols) { _viewLo = lo; _count = 0; }
        var row = _hist[_head = (_head - 1 + Rows) % Rows];
        int n = bins.Length;
        double binOf(double ifHz) => (ifHz - _centerIf) / _rate * n + n / 2.0;
        for (int c = 0; c < Cols; c++)
        {
            int a = Math.Clamp((int)Math.Floor(binOf(_viewLo + c * ViewSpan / Cols)), 0, n - 1);
            int b = Math.Clamp(Math.Max(a + 1, (int)Math.Ceiling(binOf(_viewLo + (c + 1) * ViewSpan / Cols))), 1, n);
            float m = float.MinValue;
            for (int k = a; k < b && k < bins.Length; k++) if (bins[k] > m) m = bins[k];
            row[c] = m;
            _last[c] = _count == 0 ? m : _last[c] + 0.5f * (m - _last[c]);
        }
        // fondo del rumore seguito piano: 20° percentile della riga
        var sorted = (float[])row.Clone(); Array.Sort(sorted);
        float p20 = sorted[Cols / 5];
        _floor = _count == 0 ? p20 : _floor + 0.05f * (p20 - _floor);
        _count = Math.Min(Rows, _count + 1);
        InvalidateVisual();
    }

    // x (pixel) ↔ frequenza IF dell'SDR (Hz) ↔ frequenza vera (kHz)
    double XToIf(double x, double w) => (double.IsNaN(_viewLo) ? _centerIf - _rate / 2 : _viewLo) + x / Math.Max(1, w) * (double.IsNaN(_viewLo) ? _rate : ViewSpan);
    double RfToX(double rfKHz, double w)
    {
        // l'inverso passa per due punti della scala (vale anche con il transverter a oscillatore sopra)
        double a = _svc.SdrIfToRfKHz(XToIf(0, w)), b = _svc.SdrIfToRfKHz(XToIf(w, w));
        return Math.Abs(b - a) < 1e-9 ? -1 : (rfKHz - a) / (b - a) * w;
    }

    IBrush Br(string key, IBrush fb) => this.TryFindResource(key, ActualThemeVariant, out var v) && v is IBrush b ? b : fb;

    public override void Render(DrawingContext ctx)
    {
        double w = Bounds.Width, h = Bounds.Height;
        if (w < 20 || h < 60) return;
        var text = Br("YaText", Brushes.White); var muted = Br("YaMuted", Brushes.Gray);
        ctx.FillRectangle(Brushes.Black, new Rect(0, 0, w, h));
        if (_rate <= 0)
        {
            var ft = new FormattedText(_svc.SdrRunning ? "In attesa dei dati dell'SDR…" : "SDRplay spento", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(Ui.Sans), 13, muted);
            ctx.DrawText(ft, new Point(12, 12)); return;
        }
        double specH = Math.Round((h - AxisH) * 0.35), wfTop = AxisH + specH;
        // scala delle frequenze vere
        var tf = new Typeface(Ui.Mono);
        double f0 = _svc.SdrIfToRfKHz(XToIf(0, w)), f1 = _svc.SdrIfToRfKHz(XToIf(w, w));
        double span = Math.Abs(f1 - f0);
        double[] steps = { 0.1, 0.2, 0.5, 1, 2, 5, 10, 20, 25, 50, 100, 200, 500, 1000 };
        double step = steps.FirstOrDefault(s => s / span * w >= 90, 1000);
        for (double f = Math.Ceiling(Math.Min(f0, f1) / step) * step; f <= Math.Max(f0, f1); f += step)
        {
            double x = RfToX(f, w);
            ctx.DrawLine(new Pen(muted, 1), new Point(x, AxisH - 4), new Point(x, AxisH));
            var lbl = new FormattedText((f / 1000).ToString(step < 1 ? "0.0000" : step < 1000 ? "0.000" : "0.0", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 10, text);
            ctx.DrawText(lbl, new Point(x - lbl.Width / 2, 1));
        }
        // spettro
        var geo = new StreamGeometry();
        using (var g = geo.Open())
        {
            for (int c = 0; c < Cols; c++)
            {
                double x = (c + 0.5) / Cols * w;
                double y = AxisH + specH - Math.Clamp((_last[c] - _floor + 5) / (RangeDb + 10), 0, 1) * specH;
                if (c == 0) g.BeginFigure(new Point(x, y), false); else g.LineTo(new Point(x, y));
            }
        }
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromRgb(0x7F, 0xD8, 0xFF)), 1), geo);
        // cascata (riga nuova in alto)
        int wfRows = Math.Max(1, Math.Min(Rows, (int)(h - wfTop)));
        if (_bmp == null || _bmp.PixelSize.Width != Cols || _bmp.PixelSize.Height != wfRows)
            _bmp = new WriteableBitmap(new PixelSize(Cols, wfRows), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using (var fb = _bmp.Lock())
        {
            var line = new int[Cols];
            for (int r = 0; r < wfRows; r++)
            {
                if (r >= _count) Array.Fill(line, unchecked((int)0xFF000000));
                else
                {
                    var src = _hist[(_head + r) % Rows];
                    for (int c = 0; c < Cols; c++) line[c] = _pal[(int)Math.Clamp((src[c] - _floor) / RangeDb * 255, 0, 255)];
                }
                System.Runtime.InteropServices.Marshal.Copy(line, 0, fb.Address + r * fb.RowBytes, Cols);
            }
        }
        ctx.DrawImage(_bmp, new Rect(0, 0, Cols, wfRows), new Rect(0, wfTop, w, h - wfTop));
        // frequenza della radio
        double rx = RfToX(_w.FreqKHz, w);
        if (rx >= 0 && rx <= w) ctx.DrawLine(new Pen(Br("YaMult", Brushes.OrangeRed), 2), new Point(rx, AxisH), new Point(rx, h));
        // sotto il mouse: frequenza del clic
        if (_hoverX >= 0)
        {
            ctx.DrawLine(new Pen(Brushes.White, 1, new DashStyle(new double[] { 3, 3 }, 0)), new Point(_hoverX, AxisH), new Point(_hoverX, h));
            var hf = _svc.SdrIfToRfKHz(XToIf(_hoverX, w));
            var ft = new FormattedText(hf.ToString("0.00", CultureInfo.InvariantCulture) + " kHz", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 11, Brushes.White);
            ctx.DrawText(ft, new Point(Math.Min(_hoverX + 6, w - ft.Width - 4), AxisH + 4));
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e) { _hoverX = e.GetPosition(this).X; InvalidateVisual(); base.OnPointerMoved(e); }
    protected override void OnPointerExited(PointerEventArgs e) { _hoverX = -1; InvalidateVisual(); base.OnPointerExited(e); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_rate <= 0 || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        // clic: la radio va sulla frequenza vera del punto cliccato (con il transverter della radio va sulla sua IF)
        var f = Math.Round(_svc.SdrIfToRfKHz(XToIf(e.GetPosition(this).X, Bounds.Width)), 2);
        _svc.SetFrequency(f);
        e.Handled = true;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) Zoom(e.Delta.Y > 0 ? 1 : -1);          // Ctrl + rotella = zoom
        else RangeDb = Math.Clamp(RangeDb + (e.Delta.Y > 0 ? -5 : 5), 20, 100);                   // rotella = contrasto
        InvalidateVisual(); e.Handled = true;
    }

    static int[] BuildPalette()
    {
        var p = new int[256];
        for (int i = 0; i < 256; i++)
        {
            double t = i / 255.0;
            // nero → blu → azzurro → giallo → bianco
            double r = Math.Clamp(3 * t - 1.5, 0, 1), g = Math.Clamp(2 * t - 0.5, 0, 1), b = Math.Clamp(t < 0.5 ? 2 * t : 2 - 2 * t, 0, 1) + Math.Clamp(3 * t - 2, 0, 1);
            p[i] = unchecked((int)(0xFF000000 | ((uint)(Math.Min(1, r) * 255) << 16) | ((uint)(Math.Min(1, g) * 255) << 8) | (uint)(Math.Min(1, b) * 255)));
        }
        return p;
    }
}
