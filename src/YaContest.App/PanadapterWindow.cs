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
using YaContest.Panadapter;

namespace YaContest.App;

/// <summary>
/// Finestra del panadapter (SDRplay o IC-7610): spettro e cascata larghi quanto la banda ricevuta; clic = QSY della radio, tasto
/// destro = split (TX sulla frequenza cliccata), etichette degli spot del cluster e della chat ON4KST; nei contest VHF
/// una colonna a destra con i messaggi ON4KST che citano una frequenza e gli spot della banda.
/// </summary>
public sealed class PanadapterWindow : Window
{
    readonly AppServices _svc;
    readonly MainWindow _w;
    readonly PanadapterPanel _panel;
    readonly Action<float[], double, double> _onRow;
    readonly Action _onKst;
    readonly Border _side;
    readonly ListBox _list = new() { Background = Brushes.Transparent };
    readonly TextBlock _sideTitle = new() { FontWeight = FontWeight.SemiBold, FontSize = 12, Margin = new Thickness(8, 6) };
    readonly CheckBox _sideChk = new() { Content = "Elenco", VerticalAlignment = VerticalAlignment.Center };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    readonly Button _calib = new() { Content = "Tara qui", Padding = new Thickness(6, 0), FontSize = 11 };
    readonly Button _reopen = new() { Content = "Riapri", Padding = new Thickness(6, 0), FontSize = 11, FontWeight = FontWeight.Bold };
    readonly CheckBox _keep = new() { Content = "Sempre visibile", VerticalAlignment = VerticalAlignment.Center };
    string _listSig = "";
    bool _listFilling;

    public PanadapterWindow(AppServices svc, MainWindow w)
    {
        _svc = svc; _w = w;
        var s = w.Settings;
        PanadapterFonts.Mono = () => Ui.Mono; PanadapterFonts.Sans = () => Ui.Sans;
        Title = "YA-CONTEST — panadapter " + svc.PanSourceName; Width = 1200; Height = 460;
        this.Res(BackgroundProperty, "YaPanel");
        _keep.IsChecked = s.PanKeepOpen;
        ToolTip.SetTip(_keep, "Il panadapter si riapre da solo con il programma, nello stesso posto, e resta sopra la finestra principale: lo spettro è sempre pronto per le QSY");
        _keep.IsCheckedChanged += (_, _) => { s.PanKeepOpen = _keep.IsChecked == true; s.Save(); w.ReopenPanadapterWindow(); };
        if (s.PanW >= 400 && s.PanH >= 150) { WindowStartupLocation = WindowStartupLocation.Manual; Width = s.PanW; Height = s.PanH; }
        Opened += (_, _) => Place();
        Closing += (_, _) => { if (WindowState == WindowState.Normal) { s.PanX = Position.X; s.PanY = Position.Y; s.PanW = Width; s.PanH = Height; } };
        _sideChk.IsChecked = s.PanSideList;
        ToolTip.SetTip(_sideChk, "Contest VHF: messaggi ON4KST con una frequenza e spot della banda. HF in RUN e in split: chi ti chiama");
        _sideChk.IsCheckedChanged += (_, _) => { s.PanSideList = _sideChk.IsChecked == true; s.Save(); UpdateSide(); };

        // colonna laterale (contest VHF)
        _sideTitle.Res(TextBlock.ForegroundProperty, "YaMuted");
        var sideDock = new DockPanel();
        DockPanel.SetDock(_sideTitle, Dock.Top); sideDock.Children.Add(_sideTitle); sideDock.Children.Add(_list);
        _side = new Border { Width = 320, Child = sideDock, Margin = new Thickness(4, 0, 0, 0) };
        _side.Res(Border.BackgroundProperty, "YaBg");
        _list.SelectionChanged += (_, _) =>
        {
            if (_listFilling || _list.SelectedItem is not Control { Tag: { } tag }) return;
            if (tag is SpotItem si) svc.GoToSpot(si); else if (tag is YaContest.Core.Contest.PileupCaller pc) svc.ListenToCaller(pc);
            _listFilling = true; _list.SelectedItem = null; _listFilling = false;
        };

        ToolTip.SetTip(_calib, "IF della radio: sintonizza bene una stazione forte (in SSB e RTTY una portante, a battimento zero) e premi. Il programma misura di quanto la si vede spostata e salva la correzione per questo modo");
        _calib.Click += async (_, _) => { _calib.IsEnabled = false; try { await svc.CalibrateIfAsync(); } finally { _calib.IsEnabled = true; } };
        _reopen.Click += (_, _) => { svc.ReopenPanadapter(); UpdateButtons(); };
        UpdateButtons();
        // barra, spettro e cascata: gli stessi del modulo VHF (YaContest.Panadapter)
        _panel = new PanadapterPanel(new MainPanadapterHost(svc, w), s, new Control[] { _keep, _calib, _reopen, _sideChk }, _side);
        Content = _panel;
        _onRow = (row, center, rate) => _panel.PostRow(row, center, rate);
        svc.PanadapterRow += _onRow; svc.PanadapterZoomRow += _panel.PostZoomRow;
        _onKst = () => { _panel.View.RefreshSpots(); UpdateSide(); };
        svc.KstSpotsChanged += _onKst;
        _timer.Tick += (_, _) => { Title = "YA-CONTEST — panadapter " + svc.PanSourceName; _panel.Refresh(); UpdateSide(); UpdateButtons(); };   // anche le impostazioni cambiate dal dialogo
        _timer.Start();
        UpdateSide();
        Closed += (_, _) => { _timer.Stop(); svc.PanadapterRow -= _onRow; svc.PanadapterZoomRow -= _panel.PostZoomRow; svc.KstSpotsChanged -= _onKst; svc.ClosePanadapter(); };
    }

    /// <summary>Al posto dell'ultima volta, se quello schermo c'è ancora.</summary>
    public void Place()
    {
        var s = _w.Settings;
        if (s.PanW < 400 || !Screens.All.Any(x => x.WorkingArea.Contains(new PixelPoint(s.PanX + 100, s.PanY + 20)))) return;
        WindowState = WindowState.Normal; Position = new PixelPoint(s.PanX, s.PanY); Width = s.PanW; Height = s.PanH;
    }

    public void RigMoved() => _panel.RigMoved();

    void UpdateButtons()
    {
        _calib.IsVisible = _svc.CanCalibrateIf;
        _reopen.IsVisible = _svc.PanStopped; _reopen.Content = "Riapri con " + _svc.PanChosenName;
        if (_svc.PanStopped) Title = "YA-CONTEST — panadapter fermo";
    }

    bool VhfContest => ContestPicker.VhfBands.Contains(_w.CurrentBand);

    /// <summary>Colonna a destra in split: nominativo, frequenza e forza di chi chiama; clic = si ascolta lì.</summary>
    void UpdateCallers()
    {
        var items = _svc.PileupList();
        var sig = "pile|" + string.Join(";", items.Select(i => $"{i.Caller.Call}@{i.Caller.FreqKHz}@{i.Caller.SnrDb:0}@{i.Caller.Uncertain}@{i.Status}"));
        _sideTitle.Text = $"Chi ti chiama ({items.Count}) · clic = ascolta lì";
        if (sig == _listSig) return;
        _listSig = sig;
        var ctrls = new List<Control>();
        foreach (var (c, status) in items)
        {
            bool worked = status is "doppio" or YaContest.Core.Contest.BandGaps.NotWorkable;
            var row = new TextBlock { FontFamily = Ui.Mono, FontSize = 13, FontWeight = worked ? FontWeight.Normal : FontWeight.Bold, Tag = c,
                Text = $"{c.Call + (c.Uncertain ? " ?" : ""),-12} {c.FreqKHz.ToString("0.00", CultureInfo.InvariantCulture)} {c.SnrDb,3:0} dB" };
            if (worked) { row.Res(TextBlock.ForegroundProperty, "YaMuted"); row.TextDecorations = TextDecorations.Strikethrough; }
            else row.Foreground = PanadapterView.SpotBrush(this, false, status);
            ToolTip.SetTip(row, "Clic: ascolti lì e il nominativo va nel campo; la trasmissione resta dov'è");
            ctrls.Add(row);
        }
        if (ctrls.Count == 0)
        {
            var empty = new TextBlock { Text = "Ancora nessuno. Lo skimmer mette qui chi ti chiama nella banda ricevuta.", TextWrapping = TextWrapping.Wrap, FontSize = 11, Margin = new Thickness(6) };
            empty.Res(TextBlock.ForegroundProperty, "YaMuted");
            ctrls.Add(empty);
        }
        _listFilling = true; _list.ItemsSource = ctrls; _listFilling = false;
    }

    /// <summary>Colonna a destra: solo nei contest VHF (bande da 50 MHz in su) e se scelta.</summary>
    void UpdateSide()
    {
        bool vhf = VhfContest, pile = !vhf && _svc.PileupActive;
        _sideChk.IsVisible = vhf || pile;
        _side.IsVisible = (vhf || pile) && _w.Settings.PanSideList;
        if (!_side.IsVisible) return;
        if (pile) { UpdateCallers(); return; }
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
            head.Foreground = PanadapterView.SpotBrush(this, p.Kst, p.Spot.IsBeacon ? "beacon" : p.Status);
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


/// <summary>Il panadapter dentro YA-CONTEST: radio, log, cluster e skimmer sono qui.</summary>
sealed class MainPanadapterHost : IPanadapterHost
{
    readonly AppServices _svc; readonly MainWindow _w;
    public MainPanadapterHost(AppServices svc, MainWindow w) { _svc = svc; _w = w; }
    public string SourceName => _svc.PanSourceName;
    public string WaitText => _svc.PanadapterWaitText;
    public string? ScaleWarning => _svc.PanScaleWarning;
    public bool CenterFollowsRig => _svc.PanCenterFollowsRig;
    public double? SourceCenterHz => _svc.PanSourceCenterHz;
    public bool FromScope => _svc.PanIsScope;
    public double RigKHz => _w.FreqKHz;
    public double? SplitTxKHz => _svc.SplitTxKHz;
    public double IfToRfKHz(double ifHz) => _svc.SdrIfToRfKHz(ifHz);
    public double RfToIfHz(double rfKHz) => _svc.SdrRfToIfHz(rfKHz);
    public IReadOnlyList<PanLabel> Labels(double loKHz, double hiKHz) => _svc.PanadapterSpots(loKHz, hiKHz).Select(AppServices.ToLabel).ToList();
    public void GoToLabel(PanLabel l) { if (l.Tag is SpotItem si) _svc.GoToSpot(si); }
    public void SetZoom(double offsetHz, double spanHz) => _svc.SetPanZoom(offsetHz, spanHz);
    public void SetFrequency(double rfKHz) { if (!_svc.QsyBlockedByTx()) _svc.SetFrequency(rfKHz); }   // clic sullo spettro: niente QSY in TX
    public void SetSplitTx(double rfKHz) => _svc.SetSplitTx(rfKHz);
    public void SplitOff() => _svc.SplitOff();
    public string SkimmerStatus => _svc.SkimmerStatus;
    public void SkimmerChanged(bool cw) => _svc.SkimmerByHand(cw);
    public void ApplySettings() => _svc.ApplyPanadapterSettings();
    public void OpenSettingsForWarning() => _w.OpenRadioSettings("Transverter");
}
