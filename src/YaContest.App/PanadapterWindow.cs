// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using YaContest.Sdr;

namespace YaContest.App;

/// <summary>
/// Finestra del panadapter SDRplay: spettro e cascata larghi quanto la banda ricevuta; clic = QSY della radio, tasto
/// destro = split (TX sulla frequenza cliccata), etichette degli spot del cluster e della chat ON4KST; nei contest VHF
/// una colonna a destra con i messaggi ON4KST che citano una frequenza e gli spot della banda.
/// </summary>
public sealed class PanadapterWindow : Window
{
    readonly AppServices _svc;
    readonly MainWindow _w;
    readonly PanadapterView _view;
    readonly Action<float[], double, double> _onRow;
    readonly Action _onKst;
    readonly Border _side;
    readonly ListBox _list = new() { Background = Brushes.Transparent };
    readonly TextBlock _sideTitle = new() { FontWeight = FontWeight.SemiBold, FontSize = 12, Margin = new Thickness(8, 6) };
    readonly Button _splitOff = new() { Content = "Split off", Padding = new Thickness(8, 0) };
    readonly TextBlock _splitLbl = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0) };
    readonly CheckBox _sideChk = new() { Content = "Elenco", VerticalAlignment = VerticalAlignment.Center };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    string _listSig = "";
    bool _listFilling;

    static readonly string[] Speeds = { "2", "4", "8", "12", "20", "30", "40" };
    static readonly string[] Avgs = { "1", "2", "3", "5", "8", "12", "20" };

    public PanadapterWindow(AppServices svc, MainWindow w)
    {
        _svc = svc; _w = w;
        var s = w.Settings;
        Title = "YA-CONTEST — panadapter " + svc.PanSourceName; Width = 1200; Height = 460;
        this.Res(BackgroundProperty, "YaPanel");
        _view = new PanadapterView(svc, w);
        var zin = new Button { Content = "+", Padding = new Thickness(8, 0) }; var zout = new Button { Content = "−", Padding = new Thickness(8, 0) };
        var lbl = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };
        lbl.Res(TextBlock.ForegroundProperty, "YaText");
        void Upd() => lbl.Text = _view.ZoomLabel;
        zin.Click += (_, _) => { _view.Zoom(+1); Upd(); }; zout.Click += (_, _) => { _view.Zoom(-1); Upd(); };
        _view.ZoomChanged += Upd; Upd();
        ToolTip.SetTip(zin, "Ingrandisci (anche Ctrl + rotella)"); ToolTip.SetTip(zout, "Riduci (anche Ctrl + rotella)");

        // comandi rapidi: velocità della cascata, media dello spettro, colori, spot
        var speed = Small(Speeds.Select(x => x + " righe/s"), Pick(Speeds, s.PanWfRowsPerSec) + " righe/s");
        ToolTip.SetTip(speed, "Velocità della cascata (righe al secondo)");
        speed.SelectionChanged += (_, _) => { if (speed.SelectedIndex >= 0) { s.PanWfRowsPerSec = int.Parse(Speeds[speed.SelectedIndex]); s.Save(); svc.ApplyPanadapterSettings(); } };
        var avg = Small(Avgs.Select(x => x == "1" ? "media off" : "media " + x), Pick(Avgs, s.PanAvg) is var a && a == "1" ? "media off" : "media " + Pick(Avgs, s.PanAvg));
        ToolTip.SetTip(avg, "Media dello spettro (esponenziale su circa N righe): più alta = linea più calma");
        avg.SelectionChanged += (_, _) => { if (avg.SelectedIndex >= 0) { s.PanAvg = int.Parse(Avgs[avg.SelectedIndex]); s.Save(); } };
        var pal = Small(WaterfallPalette.Names, WaterfallPalette.Names.Contains(s.PanPalette) ? s.PanPalette : WaterfallPalette.Names[0]);
        ToolTip.SetTip(pal, "Colori della cascata");
        pal.SelectionChanged += (_, _) => { if (pal.SelectedItem is string p) { s.PanPalette = p; s.Save(); _view.SetPalette(p); } };
        var spots = new CheckBox { Content = "Spot", IsChecked = s.PanSpots, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(spots, "Etichette degli spot (cluster, e chat ON4KST in viola) sopra lo spettro: clic = QSY e nominativo nel campo");
        spots.IsCheckedChanged += (_, _) => { s.PanSpots = spots.IsChecked == true; s.Save(); _view.RefreshSpots(); };
        _sideChk.IsChecked = s.PanSideList;
        ToolTip.SetTip(_sideChk, "Contest VHF: colonna con i messaggi ON4KST che citano una frequenza e gli spot della banda");
        _sideChk.IsCheckedChanged += (_, _) => { s.PanSideList = _sideChk.IsChecked == true; s.Save(); UpdateSide(); };
        _splitOff.Click += (_, _) => svc.SplitOff();
        ToolTip.SetTip(_splitOff, "Spegne lo split (anche tasto destro sulla linea rossa)");
        _splitLbl.Foreground = new SolidColorBrush(Color.Parse("#FF3B3B"));   // come la linea rossa della TX
        // scala fissa: livello di base −/+ (anche Maiusc + rotella), dinamica con la rotella, «Auto» facoltativo
        var scaleLbl = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0), FontSize = 11 };
        scaleLbl.Res(TextBlock.ForegroundProperty, "YaText");
        void UpdScale() => scaleLbl.Text = _view.ScaleLabel;
        var fDown = new Button { Content = "base −", Padding = new Thickness(6, 0), FontSize = 11 }; var fUp = new Button { Content = "base +", Padding = new Thickness(6, 0), FontSize = 11 };
        fDown.Click += (_, _) => _view.FloorDb -= 5; fUp.Click += (_, _) => _view.FloorDb += 5;
        ToolTip.SetTip(fDown, "Livello di base più basso: il rumore diventa più chiaro (anche Maiusc + rotella)");
        ToolTip.SetTip(fUp, "Livello di base più alto: il rumore diventa più scuro (anche Maiusc + rotella)");
        var fNoise = new Button { Content = "base = rumore", Padding = new Thickness(6, 0), FontSize = 11 };
        ToolTip.SetTip(fNoise, "Mette una volta il livello di base appena sotto il rumore di adesso, poi la scala resta fissa");
        fNoise.Click += (_, _) => _view.FloorToNoise();
        var auto = new CheckBox { Content = "Auto", IsChecked = s.PanAutoFloor, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(auto, "Livello di base che segue il rumore (di serie spento: scala fissa)");
        auto.IsCheckedChanged += (_, _) => { s.PanAutoFloor = auto.IsChecked == true; s.Save(); UpdScale(); };
        _view.ScaleChanged += UpdScale; UpdScale();
        // skimmer CW (contest VHF): acceso/spento e stato
        var skim = new CheckBox { Content = "Skimmer", IsChecked = s.SkimmerOn, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(skim, "Contest VHF (con l'IC-7610 anche in HF): decodifica il CW di tutta la banda ricevuta e mette i nominativi nella band map (SKM, rombo azzurro; beacon in ambra)");
        skim.IsCheckedChanged += (_, _) => { s.SkimmerOn = skim.IsChecked == true; s.Save(); svc.UpdateSkimmer(); };
        var skimLbl = new TextBlock { VerticalAlignment = VerticalAlignment.Center, FontSize = 11 };
        skimLbl.Res(TextBlock.ForegroundProperty, "YaMuted");
        void UpdSkim() => skimLbl.Text = svc.SkimmerStatus;
        var help = new TextBlock { Text = "clic = QSY · destro = split TX", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0), FontSize = 11 };
        help.Res(TextBlock.ForegroundProperty, "YaMuted");
        var bar = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 4),
            Children = { zout, zin, lbl, speed, avg, pal, fDown, fUp, fNoise, auto, scaleLbl, spots, _sideChk, skim, skimLbl, _splitOff, _splitLbl, help } };
        foreach (var c in bar.Children) c.Margin = new Thickness(c is TextBlock ? 6 : 2, 1);   // la barra va a capo se la finestra è stretta

        // colonna laterale (contest VHF)
        _sideTitle.Res(TextBlock.ForegroundProperty, "YaMuted");
        var sideDock = new DockPanel();
        DockPanel.SetDock(_sideTitle, Dock.Top); sideDock.Children.Add(_sideTitle); sideDock.Children.Add(_list);
        _side = new Border { Width = 320, Child = sideDock, Margin = new Thickness(4, 0, 0, 0) };
        _side.Res(Border.BackgroundProperty, "YaBg");
        _list.SelectionChanged += (_, _) =>
        {
            if (_listFilling || _list.SelectedItem is not Control { Tag: SpotItem si }) return;
            svc.GoToSpot(si);
            _listFilling = true; _list.SelectedItem = null; _listFilling = false;
        };

        var dock = new DockPanel();
        DockPanel.SetDock(bar, Dock.Top); dock.Children.Add(bar);
        DockPanel.SetDock(_side, Dock.Right); dock.Children.Add(_side);
        dock.Children.Add(_view);
        Content = dock;
        _onRow = (row, center, rate) => Dispatcher.UIThread.Post(() => _view.AddRow(row, center, rate));
        svc.PanadapterRow += _onRow;
        _onKst = () => { _view.RefreshSpots(); UpdateSide(); };
        svc.KstSpotsChanged += _onKst;
        _timer.Tick += (_, _) => { Title = "YA-CONTEST — panadapter " + svc.PanSourceName; if (!_view.HasData) _view.InvalidateVisual(); UpdScale(); UpdSkim(); svc.ApplyPanadapterSettings(); _view.RefreshSpots(); UpdateSide(); UpdateSplit(); };   // anche le impostazioni cambiate dal dialogo
        _timer.Start();
        UpdateSide(); UpdateSplit();
        Closed += (_, _) => { _timer.Stop(); svc.PanadapterRow -= _onRow; svc.KstSpotsChanged -= _onKst; svc.ClosePanadapter(); };
    }

    static string Pick(string[] options, int v) => options.OrderBy(o => Math.Abs(int.Parse(o) - v)).First();

    static ComboBox Small(IEnumerable<string> items, string sel)
    {
        var list = items.ToList();
        return new ComboBox { ItemsSource = list, SelectedItem = list.Contains(sel) ? sel : list[0], FontSize = 11, MinWidth = 70, VerticalAlignment = VerticalAlignment.Center };
    }

    public void RigMoved() { _view.InvalidateVisual(); UpdateSplit(); }

    bool VhfContest => ContestPicker.VhfBands.Contains(_w.CurrentBand);

    void UpdateSplit()
    {
        var tx = _svc.SplitTxKHz;
        _splitOff.IsEnabled = tx != null;
        _splitLbl.Text = tx is double f ? $"TX {f.ToString("0.00", CultureInfo.InvariantCulture)}" : "";
    }

    /// <summary>Colonna a destra: solo nei contest VHF (bande da 50 MHz in su) e se scelta.</summary>
    void UpdateSide()
    {
        bool vhf = VhfContest;
        _sideChk.IsVisible = vhf;
        _side.IsVisible = vhf && _w.Settings.PanSideList;
        if (!_side.IsVisible) return;
        var items = _svc.PanadapterList(_w.CurrentBand);
        var sig = _w.CurrentBand + "|" + string.Join(";", items.Select(i => $"{i.Spot.Call}@{i.Spot.FreqKHz}@{i.Spot.Time.Ticks}@{i.Status}"));
        int nk = items.Count(i => i.Kst);
        _sideTitle.Text = $"ON4KST ({nk}) e cluster ({items.Count - nk}) · {_w.CurrentBand} · clic = QSY";
        if (sig == _listSig) return;
        _listSig = sig;
        var ctrls = new List<Control>();
        foreach (var p in items)
        {
            var head = new TextBlock { FontFamily = Ui.Mono, FontSize = 12, FontWeight = FontWeight.Bold,
                Text = $"{p.Spot.Time:HHmm} {p.Spot.Call,-10} {p.Spot.FreqKHz / 1000:0.000}" + (p.Kst ? "  KST" : p.Spot.IsBeacon ? "  BCN" : p.Spot.IsSkimmer ? "  SKM" : "") };
            head.Foreground = PanadapterView.SpotBrush(this, p.Kst, p.Status);
            if (p.Status == "doppio") head.TextDecorations = TextDecorations.Strikethrough;
            var sub = new TextBlock { FontSize = 11, TextWrapping = TextWrapping.Wrap,
                Text = (p.Kst ? "" : p.Spot.Spotter + " · ") + (p.Text.Length > 0 ? p.Text : p.Spot.Comment) + (p.Status.Length > 0 && p.Status != "nuovo" ? "  [" + p.Status + "]" : "") };
            sub.Res(TextBlock.ForegroundProperty, "YaMuted");
            var sp = new StackPanel { Tag = p.Spot, Children = { head, sub } };
            ToolTip.SetTip(sp, "Clic: QSY a " + p.Spot.FreqKHz.ToString("0.0", CultureInfo.InvariantCulture) + " kHz e " + p.Spot.Call + " nel campo");
            ctrls.Add(sp);
        }
        if (ctrls.Count == 0)
        {
            var empty = new TextBlock { Text = "Nessun messaggio ON4KST con frequenza né spot su questa banda (la chat arriva dal modulo YA-CONTEST-VHF).", TextWrapping = TextWrapping.Wrap, FontSize = 11, Margin = new Thickness(6) };
            empty.Res(TextBlock.ForegroundProperty, "YaMuted");
            ctrls.Add(empty);
        }
        _listFilling = true; _list.ItemsSource = ctrls; _listFilling = false;
    }
}

/// <summary>Spettro (sopra) e cascata (sotto) dell'IQ dell'SDR, con la scala in frequenza vera, la linea della radio, la
/// linea rossa della trasmissione in split e le etichette degli spot.</summary>
public sealed class PanadapterView : Control
{
    const int Cols = 1024, Rows = 300;
    const double AxisH = 18, LabelH = 15;
    readonly AppServices _svc; readonly MainWindow _w;
    readonly float[][] _hist = new float[Rows][];
    int _head, _count;
    float[] _last = new float[Cols];
    double _centerIf, _rate;
    float _noise = float.NaN;   // rumore misurato (20° percentile), per «Auto» e per il pulsante «base = rumore»
    WriteableBitmap? _bmp;
    int[] _pal; string _palName;
    double _hoverX = -1;
    List<PanSpot> _spots = new();
    readonly List<(Rect Box, PanSpot Spot)> _hits = new();
    /// <summary>Scala fissa scelta dall'operatore: dinamica (dB) e livello di base (dB), salvati nelle impostazioni.</summary>
    public double RangeDb { get => _w.Settings.PanRangeDb; set { _w.Settings.PanRangeDb = Math.Clamp(value, 20, 100); _w.Settings.Save(); ScaleChanged?.Invoke(); } }
    public double FloorDb { get => _w.Settings.PanFloorDb; set { _w.Settings.PanFloorDb = Math.Clamp(Math.Round(value), -160, 0); _w.Settings.Save(); ScaleChanged?.Invoke(); } }
    public event Action? ScaleChanged;
    /// <summary>Livello di base usato per il disegno: fisso, oppure il rumore misurato con «Auto».</summary>
    float Floor => _w.Settings.PanAutoFloor && !float.IsNaN(_noise) ? _noise : (float)_w.Settings.PanFloorDb;
    public string ScaleLabel => $"base {Floor:0} dB · {RangeDb:0} dB";
    /// <summary>Livello di base sul rumore misurato adesso (una volta, poi resta fisso).</summary>
    public void FloorToNoise() { if (!float.IsNaN(_noise)) FloorDb = _noise - 3; }
    static readonly int[] Zooms = { 1, 2, 4, 8, 16, 32 };
    int _zi;
    double _viewLo = double.NaN;   // primo Hz (IF dell'SDR) mostrato: se cambia, la cascata riparte
    public event Action? ZoomChanged;
    double ViewSpan => _rate / Zooms[_zi];
    /// <summary>È arrivata almeno una riga (altrimenti si mostra lo stato della sorgente).</summary>
    public bool HasData => _rate > 0;
    public string ZoomLabel => _rate > 0 ? $"×{Zooms[_zi]} · {ViewSpan / 1000:0.#} kHz" : $"×{Zooms[_zi]}";
    static readonly IBrush KstBrush = new SolidColorBrush(Color.Parse("#C77DFF"));
    static readonly IBrush SplitBrush = new SolidColorBrush(Color.Parse("#FF3B3B"));
    static readonly IBrush LabelBg = new SolidColorBrush(Color.FromArgb(0xB0, 0, 0, 0));

    public void Zoom(int dir)
    {
        _zi = Math.Clamp(_zi + dir, 0, Zooms.Length - 1);
        _count = 0; _viewLo = double.NaN;
        ZoomChanged?.Invoke(); InvalidateVisual();
    }

    public void SetPalette(string name) { _palName = name; _pal = WaterfallPalette.Build(name); InvalidateVisual(); }

    /// <summary>Colore dell'etichetta: viola per la chat ON4KST, altrimenti come la band map (molt., doppio, nuovo).</summary>
    public static IBrush SpotBrush(StyledElement e, bool kst, string status)
    {
        IBrush Br(string key, IBrush fb) => e.TryFindResource(key, e is Control c ? c.ActualThemeVariant : null, out var v) && v is IBrush b ? b : fb;
        if (status == "doppio") return Br("YaDupe", Brushes.Gray);
        if (status == "beacon") return BandMapView.BeaconBrush;
        if (kst) return KstBrush;
        return status == "molt.2" ? Br("YaMult2", Brushes.LimeGreen) : status == "molt." ? Br("YaMult1", Brushes.Red) : Br("YaNew", Brushes.White);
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
        _palName = w.Settings.PanPalette; _pal = WaterfallPalette.Build(_palName);
        Cursor = new Cursor(StandardCursorType.Cross);
        for (int i = 0; i < Rows; i++) _hist[i] = new float[Cols];
    }

    /// <summary>Spot della banda ricevuta dall'SDR (si ricalcola al più una volta al secondo: lo stato chiede il log).</summary>
    public void RefreshSpots()
    {
        if (_w.Settings.PanPalette != _palName) SetPalette(_w.Settings.PanPalette);
        if (_rate <= 0 || !_w.Settings.PanSpots) { _spots = new(); InvalidateVisual(); return; }
        double a = _svc.SdrIfToRfKHz(_centerIf - _rate / 2), b = _svc.SdrIfToRfKHz(_centerIf + _rate / 2);
        try { _spots = _svc.PanadapterSpots(Math.Min(a, b), Math.Max(a, b)); } catch { _spots = new(); }
        InvalidateVisual();
    }

    /// <summary>Sposta la storia della cascata di <paramref name="sh"/> colonne (positivo = la vista va verso l'alto in frequenza).</summary>
    void ShiftHistory(int sh)
    {
        const float empty = -300f;   // sotto qualunque livello di base: colore più scuro
        void Shift(float[] a)
        {
            if (sh > 0) { Array.Copy(a, sh, a, 0, Cols - sh); Array.Fill(a, empty, Cols - sh, sh); }
            else { Array.Copy(a, 0, a, -sh, Cols + sh); Array.Fill(a, empty, 0, -sh); }
        }
        for (int r = 0; r < _count; r++) Shift(_hist[(_head + r) % Rows]);
        Shift(_last);
    }

    /// <summary>Riga nuova (bin in dB, centro IF dell'SDR, campionamento): si riduce a <see cref="Cols"/> colonne col massimo.</summary>
    public void AddRow(float[] bins, double centerIfHz, double rate)
    {
        // IC-7610: il centro segue la radio a ogni QSY, quindi la cascata scorre di lato invece di ripartire
        bool follow = _svc.PanCenterFollowsRig && rate == _rate;
        if (rate != _rate || !follow && Math.Abs(centerIfHz - _centerIf) > 1) { _count = 0; }   // cambiato centro: la cascata riparte
        bool firstRate = _rate <= 0;
        _centerIf = centerIfHz; _rate = rate;
        if (firstRate) { ZoomChanged?.Invoke(); RefreshSpots(); }
        // finestra mostrata (con lo zoom): se si sposta di più di una colonna la cascata riparte (o scorre, vedi sopra)
        double lo = ViewCenter() - ViewSpan / 2, colHz = ViewSpan / Cols;
        if (double.IsNaN(_viewLo) || Math.Abs(lo - _viewLo) > colHz)
        {
            int sh = double.IsNaN(_viewLo) ? Cols : (int)Math.Round((lo - _viewLo) / colHz);
            if (follow && _count > 0 && Math.Abs(sh) < Cols / 2) { ShiftHistory(sh); _viewLo += sh * colHz; }
            else { _viewLo = lo; _count = 0; }
        }
        var row = _hist[_head = (_head - 1 + Rows) % Rows];
        int n = bins.Length;
        // media dello spettro: esponenziale su circa N righe (N = 1: nessuna)
        float alpha = 2f / (Math.Clamp(_w.Settings.PanAvg, 1, 50) + 1);
        double binOf(double ifHz) => (ifHz - _centerIf) / _rate * n + n / 2.0;
        for (int c = 0; c < Cols; c++)
        {
            int a = Math.Clamp((int)Math.Floor(binOf(_viewLo + c * ViewSpan / Cols)), 0, n - 1);
            int b = Math.Clamp(Math.Max(a + 1, (int)Math.Ceiling(binOf(_viewLo + (c + 1) * ViewSpan / Cols))), 1, n);
            float m = float.MinValue;
            for (int k = a; k < b && k < bins.Length; k++) if (bins[k] > m) m = bins[k];
            row[c] = m;
            _last[c] = _count == 0 || _last[c] < -299 ? m : _last[c] + alpha * (m - _last[c]);   // colonna appena entrata di lato: valore pieno
        }
        // fondo del rumore seguito piano: 20° percentile della riga
        var sorted = (float[])row.Clone(); Array.Sort(sorted);
        float p20 = sorted[Cols / 5];
        _noise = float.IsNaN(_noise) ? p20 : _noise + 0.05f * (p20 - _noise);   // misurato sempre, usato solo con «Auto» o a richiesta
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

    double SpecH(double h) => Math.Round((h - AxisH) * 0.35);

    public override void Render(DrawingContext ctx)
    {
        double w = Bounds.Width, h = Bounds.Height;
        _hits.Clear();
        if (w < 20 || h < 60) return;
        var text = Br("YaText", Brushes.White); var muted = Br("YaMuted", Brushes.Gray);
        ctx.FillRectangle(Brushes.Black, new Rect(0, 0, w, h));
        if (_rate <= 0)
        {
            var ft = new FormattedText(_svc.PanadapterWaitText, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(Ui.Sans), 13, muted) { MaxTextWidth = Math.Max(100, w - 24) };
            ctx.DrawText(ft, new Point(12, 12)); return;
        }
        double specH = SpecH(h), wfTop = AxisH + specH;
        float floor = Floor;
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
                double y = AxisH + specH - Math.Clamp((_last[c] - floor) / RangeDb, 0, 1) * specH;
                if (c == 0) g.BeginFigure(new Point(x, y), false); else g.LineTo(new Point(x, y));
            }
        }
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromRgb(0, 255, 0)), 1), geo);   // spettro verde come in NBMODES-IC8TEM
        // cascata (riga nuova in alto)
        int wfRows = Math.Max(1, Math.Min(Rows, (int)(h - wfTop)));
        if (_bmp == null || _bmp.PixelSize.Width != Cols || _bmp.PixelSize.Height != wfRows)
            _bmp = new WriteableBitmap(new PixelSize(Cols, wfRows), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using (var fb = _bmp.Lock())
        {
            var line = new int[Cols];
            var pal = _pal;
            for (int r = 0; r < wfRows; r++)
            {
                if (r >= _count) Array.Fill(line, pal[0]);   // storia non ancora riempita: colore più basso della tavolozza
                else
                {
                    var src = _hist[(_head + r) % Rows];
                    for (int c = 0; c < Cols; c++) line[c] = pal[(int)Math.Clamp((src[c] - floor) / RangeDb * 255, 0, 255)];
                }
                System.Runtime.InteropServices.Marshal.Copy(line, 0, fb.Address + r * fb.RowBytes, Cols);
            }
        }
        ctx.DrawImage(_bmp, new Rect(0, 0, Cols, wfRows), new Rect(0, wfTop, w, h - wfTop));
        // etichette degli spot sopra lo spettro
        DrawSpots(ctx, w, specH);
        // frequenza della radio
        double rx = RfToX(_w.FreqKHz, w);
        if (rx >= 0 && rx <= w) ctx.DrawLine(new Pen(Br("YaMult", Brushes.OrangeRed), 2), new Point(rx, AxisH), new Point(rx, h));
        // trasmissione in split: linea rossa
        if (_svc.SplitTxKHz is double tx)
        {
            double sx = RfToX(tx, w);
            if (sx >= 0 && sx <= w)
            {
                ctx.DrawLine(new Pen(SplitBrush, 2, new DashStyle(new double[] { 6, 3 }, 0)), new Point(sx, AxisH), new Point(sx, h));
                var ft = new FormattedText("TX " + tx.ToString("0.00", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(Ui.Mono, FontStyle.Normal, FontWeight.Bold), 11, SplitBrush);
                double lx = Math.Min(sx + 4, w - ft.Width - 2);
                ctx.FillRectangle(LabelBg, new Rect(lx - 1, h - ft.Height - 3, ft.Width + 2, ft.Height));
                ctx.DrawText(ft, new Point(lx, h - ft.Height - 3));
            }
        }
        // sotto il mouse: frequenza del clic
        if (_hoverX >= 0)
        {
            ctx.DrawLine(new Pen(Brushes.White, 1, new DashStyle(new double[] { 3, 3 }, 0)), new Point(_hoverX, AxisH), new Point(_hoverX, h));
            var hf = _svc.SdrIfToRfKHz(XToIf(_hoverX, w));
            var ft = new FormattedText(hf.ToString("0.00", CultureInfo.InvariantCulture) + " kHz", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, tf, 11, Brushes.White);
            ctx.DrawText(ft, new Point(Math.Min(_hoverX + 6, w - ft.Width - 4), wfTop + 4));
        }
    }

    /// <summary>Nominativi alla loro frequenza, in righe che non si sovrappongono, con un trattino fino allo spettro.</summary>
    void DrawSpots(DrawingContext ctx, double w, double specH)
    {
        if (_spots.Count == 0 || !_w.Settings.PanSpots) return;
        var bold = new Typeface(Ui.Mono, FontStyle.Normal, FontWeight.Bold);
        var vis = new List<(PanSpot S, double X, FormattedText Ft)>();
        foreach (var s in _spots)
        {
            double x = RfToX(s.Spot.FreqKHz, w);
            if (x < 0 || x > w) continue;
            vis.Add((s, x, new FormattedText(s.Spot.Call, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, bold, 11, SpotBrush(this, s.Kst, s.Status))));
        }
        if (vis.Count == 0) return;
        int maxRows = Math.Clamp((int)((specH - 8) / LabelH), 1, 8);
        var place = SpectrumLabels.Place(vis.Select(v => (v.X, v.Ft.Width + 4)).ToList(), w, maxRows);
        double bottom = AxisH + specH;
        for (int i = 0; i < vis.Count; i++)
        {
            var (s, x, ft) = vis[i];
            var (row, left) = place[i];
            var br = SpotBrush(this, s.Kst, s.Status);
            if (row < 0)
            {   // niente posto per il nome: solo il segno alla frequenza
                ctx.DrawLine(new Pen(br, 1), new Point(x, bottom - 8), new Point(x, bottom));
                continue;
            }
            double y = AxisH + 2 + row * LabelH;
            ctx.DrawLine(new Pen(br, 1, new DashStyle(new double[] { 2, 2 }, 0)) { }, new Point(x, y + LabelH - 1), new Point(x, bottom));
            var box = new Rect(left, y, ft.Width + 4, LabelH - 1);
            ctx.FillRectangle(LabelBg, box);
            if (s.Kst || s.Status is "molt." or "molt.2") ctx.DrawRectangle(new Pen(s.Kst ? KstBrush : br, 1), box);
            else if (s.Spot.IsSkimmer) ctx.DrawRectangle(new Pen(s.Spot.IsBeacon ? BandMapView.BeaconBrush : BandMapView.SkimmerBrush, 1, new DashStyle(new double[] { 2, 1 }, 0)), box);   // skimmer CW
            ctx.DrawText(ft, new Point(left + 2, y));
            if (s.Status == "doppio") ctx.DrawLine(new Pen(br, 1), new Point(left + 2, y + LabelH / 2), new Point(left + 2 + ft.Width, y + LabelH / 2));
            _hits.Add((box, s));
        }
    }

    PanSpot? HitSpot(Point p) { foreach (var (b, s) in _hits) if (b.Contains(p)) return s; return null; }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        var p = e.GetPosition(this);
        _hoverX = p.X;
        var hit = HitSpot(p);
        Cursor = new Cursor(hit != null ? StandardCursorType.Hand : StandardCursorType.Cross);
        ToolTip.SetTip(this, hit == null ? null
            : $"{hit.Spot.Call} {hit.Spot.FreqKHz.ToString("0.0", CultureInfo.InvariantCulture)} kHz · {(hit.Kst ? hit.Spot.Spotter : "da " + hit.Spot.Spotter)}" +
              (hit.Text.Length > 0 ? " · " + hit.Text : "") + (hit.Status.Length > 0 ? " · " + hit.Status : "") + (hit.Spot.IsBeacon ? "\nclic = QSY per ascoltare il beacon" : "\nclic = QSY e nominativo nel campo"));
        InvalidateVisual(); base.OnPointerMoved(e);
    }
    protected override void OnPointerExited(PointerEventArgs e) { _hoverX = -1; InvalidateVisual(); base.OnPointerExited(e); }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (_rate <= 0) return;
        var pt = e.GetCurrentPoint(this);
        var pos = pt.Position; double w = Bounds.Width;
        if (pt.Properties.IsLeftButtonPressed)
        {
            // clic su un'etichetta: come nella band map (QSY, nominativo nel campo, S&P)
            if (HitSpot(pos) is { } hit) { _svc.GoToSpot(hit.Spot); e.Handled = true; return; }
            // clic: la radio va sulla frequenza vera del punto cliccato (con il transverter della radio va sulla sua IF)
            var f = Math.Round(_svc.SdrIfToRfKHz(XToIf(pos.X, w)), 2);
            _svc.SetFrequency(f);
            e.Handled = true;
        }
        else if (pt.Properties.IsRightButtonPressed)
        {
            // tasto destro sulla linea rossa = split spento; altrove = TX in split sulla frequenza cliccata
            if (_svc.SplitTxKHz is double tx && Math.Abs(RfToX(tx, w) - pos.X) <= 6) _svc.SplitOff();
            else _svc.SetSplitTx(_svc.SdrIfToRfKHz(XToIf(pos.X, w)));
            InvalidateVisual();
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) Zoom(e.Delta.Y > 0 ? 1 : -1);          // Ctrl + rotella = zoom
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) FloorDb += e.Delta.Y + e.Delta.X > 0 ? 2 : -2;   // Maiusc + rotella = livello di base
        else RangeDb += e.Delta.Y > 0 ? -5 : 5;                                                   // rotella = contrasto (dinamica)
        InvalidateVisual(); e.Handled = true;
    }
}
