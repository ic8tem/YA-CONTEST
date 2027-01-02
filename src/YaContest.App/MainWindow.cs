using System.Globalization;
// YA-CONTEST — GPL-3.0-or-later
// Finestra unica: tre disposizioni (compatta ≤1200 px, media ≤1700 px, larga oltre).
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Platform.Storage;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow : Window
{
    readonly Settings _s;
    CtyDat? _cty;
    List<ContestDefinition> _defs = new();
    ContestSession? _session;
    readonly ObservableCollection<LogRow> _rows = new();

    // stato operativo
    bool _run = true;
    double _freqKHz = 14025.0;
    Mode _mode = Mode.CW;
    string _layout = "";

    // controlli principali
    readonly TextBlock _title = Ui.Text("", 12, false, "YaBarText");
    readonly TextBlock _clock = Ui.Text("", 12, false, "YaBarAccent", true);
    readonly TextBlock _freq = Ui.Text("", 26, true, "YaText", true);
    readonly Button _modeBtn = new() { Padding = new Thickness(8, 2), FontSize = 12 };
    readonly Button _runBtn = new() { Padding = new Thickness(8, 2), FontSize = 12, FontWeight = FontWeight.Bold };
    readonly Button _tuneBtn = new() { Padding = new Thickness(8, 2), FontSize = 12, Content = "TUNE", MinWidth = 64 };
    // velocità CW a portata di mouse: − / + e rotella (solo in CW)
    readonly Button _wpmDown = new() { Padding = new Thickness(7, 2), FontSize = 12, Content = "−" }, _wpmUp = new() { Padding = new Thickness(7, 2), FontSize = 12, Content = "+" };
    readonly TextBlock _wpmText = Ui.Text("", 13, true, "YaText", true);
    readonly StackPanel _wpmBox = new() { Orientation = Orientation.Horizontal, Spacing = 4, IsVisible = false, VerticalAlignment = VerticalAlignment.Center, Background = Brushes.Transparent };
    readonly StationBar _station;
    DispatcherTimer? _tuneTimer;
    readonly TextBlock _radioInfo = Ui.Text("", 12, false, "YaMuted");
    readonly StackPanel _bandPanel = new() { Orientation = Orientation.Horizontal };
    readonly DataGrid _grid = new() { IsReadOnly = true, CanUserSortColumns = false, GridLinesVisibility = DataGridGridLinesVisibility.Horizontal, HeadersVisibility = DataGridHeadersVisibility.Column, FontFamily = Ui.Mono, SelectionMode = DataGridSelectionMode.Single };
    TextBox _call = NewCallBox();
    StackPanel _exchPanel = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
    // parte inviata della riga di inserimento: RST tx (si può cambiare), poi in grassetto progressivo e altri dati inviati
    TextBox _sentRstBox = NewSentRstBox();
    StackPanel _sentInfo = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
    string SentRstDefault => _mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
    List<TextBox> _exch = new();
    TextBlock _info1 = Ui.Text("", 12, true);
    TextBlock _info2 = Ui.Text("", 12, false, "YaNew");
    TextBlock _info3 = Ui.Text("", 12, false);   // QRZ.com
    TextBlock _infoDec = Ui.Text("", 12, true, "YaNew");   // nominativo dal decodificatore CW (clic = nel campo)
    string _decCall = "";
    bool _decUnsure;   // nominativo dal decodificatore incerto (decodifica guidata): «?» e più tenue
    CancellationTokenSource? _qrzCts;
    // macro in 3 righe × 4 colonne, a destra dei campi di inserimento
    readonly UniformGrid _fkeys = new() { Columns = 4, Rows = 3, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
    readonly LayoutTransformControl _zoom = new();
    double Scale => Math.Clamp(_s.FontScale, 70, 200) / 100.0;

    public void ApplyScale()
    {
        _zoom.LayoutTransform = Math.Abs(Scale - 1) < 0.001 ? null : new ScaleTransform(Scale, Scale);
        _layout = ""; ApplyLayout(Bounds.Width);
    }
    readonly Button[] _fk = new Button[12];
    readonly TextBlock _status = Ui.Text("", 20, true, "YaText", true);
    readonly TextBlock _ampStatus = Ui.Text("", 12, false, "YaBarMuted", true);
    /// <summary>Riduzione del rumore RNNoise: % di CPU nella barra in basso (vuota se spenta).</summary>
    readonly TextBlock _recStatus = Ui.Text("", 12, true, "YaDupe", true);
    /// <summary>Segno del registratore nella barra in basso ("" = spento).</summary>
    public void SetRecStatus(string text, string? tip) { _recStatus.Text = text; ToolTip.SetTip(_recStatus, tip); }
    readonly TextBlock _heardStatus = Ui.Text("", 12, true, "YaBarAccent", true);
    /// <summary>Riascolto degli ultimi 30 secondi nella barra in basso ("" = spento): clic = riascolta o ferma, tasto destro = salva.</summary>
    public void SetHeardStatus(string text) { if (_heardStatus.Text != text) _heardStatus.Text = text; }
    readonly TextBlock _nrStatus = Ui.Text("", 12, false, "YaBarMuted", true);
    readonly TextBlock _filterStatus = Ui.Text("", 12, false, "YaBarMuted", true);
    /// <summary>Radio remota (IP-TRX-CTRL): «Remoto: banda larga» / «Remoto: solo comandi e audio» (vuota senza).</summary>
    readonly TextBlock _remoteStatus = Ui.Text("", 12, false, "YaBarMuted", true);
    readonly TextBlock _scoreStatus = Ui.Text("", 26, true, "YaMult", true);
    /// <summary>ODX nella striscia della radio, accanto allo stato della radio.</summary>
    readonly TextBlock _odx = Ui.Text("", 20, true, "YaMult", true);
    /// <summary>Nominativo e locatore con cui si opera in questo contest, prima della frequenza.</summary>
    Action _fitStrip = () => { };
    bool _fitQueued;
    readonly TextBlock _meInfo = Ui.Text("", 20, true, "YaText", true);
    readonly TextBlock _txLine = Ui.Text("", 12, false, "YaBarAccent", true);

    // pannelli laterali (si spostano tra le disposizioni)
    readonly CheckPanel _check;
    readonly ScorePanel _score = new();
    readonly SpotPanel _spots = new();
    readonly DigitalPanel _digital;
    readonly QtcPanel _qtc;
    readonly MapPanel _map = new();
    readonly TabControl _tabs = new() { Padding = new Thickness(0) };
    readonly Grid _main = new();
    Control _logBox = null!;

    public MainWindow(Settings s)
    {
        _s = s;
        _map.Bind(s); HookMap();
        MapCanvas.IotaProvider = () => Services?.IotaDb;
        ManualWindow.Language = string.IsNullOrEmpty(s.ManualLanguage) ? Lang.Code : s.ManualLanguage;
        ManualWindow.LanguageChanged += l => { _s.ManualLanguage = l; _s.Save(); };
        Title = Trial.Titled("YA-CONTEST");
        Width = 1366; Height = 768; MinWidth = 1000; MinHeight = 640; WindowState = WindowState.Maximized;
        this.Res(BackgroundProperty, "YaBg");
        _check = new CheckPanel(this);
        _digital = new DigitalPanel(this);
        _qtc = new QtcPanel(this);
        LoadData();
        Ui.InitFonts(_s);
        PanelFontScope.Init(_s);
        FontFamily = Ui.Sans;
        // dimensione di tutta la finestra (Impostazioni › Caratteri)
        _station = new StationBar(this, _s);
        _zoom.Child = Build();
        ApplyScale();
        Content = _zoom;
        HookKeys();
        var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        t.Tick += (_, _) => { var bs = Services?.BandSessionText() ?? ""; _clock.Text = (bs.Length > 0 ? bs + "   " : "") + DateTime.UtcNow.ToString("HH:mm:ss") + " UTC"; NoteManualTx(); TimesTick(); Services?.Tick(); };
        t.Start();
        SizeChanged += (_, e) => ApplyLayout(e.NewSize.Width);
        Opened += async (_, _) =>
        {
            // su schermi piccoli la finestra non deve uscire dallo schermo
            // (non con la finestra ingrandita: Windows la tiene di proposito 8 px oltre i bordi; spostarla scopre una striscia di desktop)
            if (WindowState == WindowState.Normal && Screens.ScreenFromWindow(this) is { } scr)
            {
                var wa = scr.WorkingArea.Size.ToSize(scr.Scaling);
                bool tooBig = Width >= wa.Width - 8 || Height >= wa.Height - 8;
                if (Width > wa.Width) Width = wa.Width;
                if (Height > wa.Height) Height = wa.Height;
                // la finestra non deve uscire dallo schermo: se è grande quanto lo schermo si apre massimizzata,
                // altrimenti si riporta dentro l'area di lavoro
                var r = scr.WorkingArea;
                int pw = (int)(Width * scr.Scaling), ph = (int)(Height * scr.Scaling);
                int x = Math.Clamp(Position.X, r.X, Math.Max(r.X, r.Right - pw)), y = Math.Clamp(Position.Y, r.Y, Math.Max(r.Y, r.Bottom - ph));
                if (x != Position.X || y != Position.Y) Position = new PixelPoint(x, y);
                if (tooBig && Environment.GetEnvironmentVariable("YA_FULLSCREEN_TEST") is null or "") WindowState = WindowState.Maximized;
            }
            if (Environment.GetEnvironmentVariable("YA_FULLSCREEN_TEST") == "1" && Screens.ScreenFromWindow(this) is { } ts)
            { var wa = ts.WorkingArea.Size.ToSize(ts.Scaling); Width = wa.Width; Height = wa.Height; Position = new PixelPoint(0, 0); }
            _firstLog = FirstStart.Ask(_s.LastLogFile, FirstStart.AnyLog(Settings.LogDir));   // mai avuto un log: si sceglie dopo la guida
            bool gone = LastLogGone();   // il log dell'ultima volta non si trova: se ne parla appena la finestra è pronta
            if (!gone && !_firstLog && OpenContest(_s.LastContest, _s.LastLogFile)) StageAtStart();
            ApplyLayout(Bounds.Width);
            Services = new AppServices(this, _s);
            Services.TxFinished += OnTxFinished;
            _station.Attach(Services);
            Services.Start();
            using (HoldNotices()) await AskAtStart(gone);
            if (!IsVisible) return;   // si chiude per mettere a posto il profilo copiato nella prova
            void NoCall() { if (string.IsNullOrWhiteSpace(_s.Station.Call)) _ = new StationDialog(_s, _cty).ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => { HeaderChanged(); AskFirstLog(); })); else AskFirstLog(); }
            if (!GuideAtStart(NoCall)) NoCall();
            _call.Focus();
            RemindLogs();
            OpenKeptPanadapter();
        };
        Closing += (_, e) => { if (!MayClose(e)) return; FlushUpdates(); Services?.RunPendingUpdate(false, UpdateHold(e)); Services?.Dispose(); if (_session?.Log.Count > 0) _s.LastLogSeen = true; _s.SaveNow(); ReleaseLog(); };   // l'aggiornamento scaricato parte dopo la chiusura
    }

    public AppServices? Services { get; private set; }
    public Settings Settings => _s;
    public ContestSession? Session => _session;
    public CtyDat? Cty => _cty;
    /// <summary>Frequenza e modo della radio; la riga ha i suoi col modo carta acceso.</summary>
    public double FreqKHz => PaperHere ? _rigNow.KHz : Elsewhere is { } s ? s.KHz : _freqKHz;
    public Mode CurrentMode => PaperHere ? _rigNow.Mode : Elsewhere is { } s ? s.Mode : _mode;
    /// <summary>Vero in Run, falso in S&amp;P (RadioInfo UDP: IsRunning).</summary>
    public bool IsRunMode => _run;
    /// <summary>Ultimo tasto funzione usato, es. "F1" (RadioInfo UDP: FunctionKeyCaption).</summary>
    public string LastFKeyCaption { get; private set; } = "";
    string _lastBand = "20";
    /// <summary>Banda della frequenza attuale; fuori da tutte la più vicina o l'ultima buona (e prima di registrare si avvisa).</summary>
    public string CurrentBand => Elsewhere is { } s ? s.Band : (_lastBand = EntryLine.BandFor(_freqKHz, _lastBand));

    void LoadData()
    {
        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        try
        {
            var user = Path.Combine(Settings.ConfigDir, "cty.dat");
            _cty = CtyDat.Load(File.Exists(user) ? user : Path.Combine(dataDir, "cty.dat"));
            AttachCallExceptions();
        }
        catch (Exception ex) { Diagnostics.Write("cty.dat", ex); }
        LoadRules();
    }

    public IReadOnlyList<ContestDefinition> Definitions => _defs;
    public SpotPanel SpotsPanel => _spots;
    public DigitalPanel Digital => _digital;
    public QtcPanel Qtc => _qtc;
    public MapPanel Map => _map;

    /// <summary>È arrivato un cty.dat nuovo, anche in gara: paesi e punti si ricalcolano nel log aperto, che non si riapre. Restano l'Annulla, la
    /// rete fra le postazioni, il QSO che aspetta la trasmissione e ciò che si sta scrivendo.</summary>
    public void ReloadCty()
    {
        if (_cty is not { } cty) { LoadData(); if (_session is { } s) OpenContest(s.Def.Id, s.FilePath); return; }   // prima non ce n'era nessuno
        try { cty.TakeFrom(CtyDat.Load(Path.Combine(Settings.ConfigDir, "cty.dat"))); }
        catch (Exception ex) { Diagnostics.Write("cty.dat", ex); return; }
        _session?.Rescore();
        Services?.CountriesChanged();
        RefreshAll();
    }

    public void AddDefinition(ContestDefinition d)
    {
        _rules.AddOwn(d);
        _defs = _rules.Definitions.OrderBy(x => x.Name).ToList();
    }

    // ------------------------------------------------------------------ costruzione
    Control Build()
    {
        var root = new DockPanel();
        // barra superiore
        var menu = BuildMenu();
        var top = new DockPanel { Height = 30, Margin = new Thickness(8, 0) };
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14, VerticalAlignment = VerticalAlignment.Center };
        right.Children.Add(_netLine); right.Children.Add(_endNote); right.Children.Add(_pauseNote); right.Children.Add(_bandNote); right.Children.Add(_clock);
        DockPanel.SetDock(right, Dock.Right); top.Children.Add(right);
        DockPanel.SetDock(menu, Dock.Left); top.Children.Add(menu);
        if (TrialProfile.On) top.Children.Add(TrialMark());
        // il titolo prende il posto che resta: con le scritte dei tempi, su uno schermo stretto, si accorcia lui
        _title.HorizontalAlignment = HorizontalAlignment.Right; _title.TextTrimming = TextTrimming.CharacterEllipsis; _title.Margin = new Thickness(10, 0, 14, 0);
        top.Children.Add(_title);
        var topB = new Border { Child = top, BorderThickness = new Thickness(0, 0, 0, 1) }.Res(Border.BackgroundProperty, "YaBar").Res(Border.BorderBrushProperty, "YaBarBorder");
        DockPanel.SetDock(topB, Dock.Top); root.Children.Add(topB);
        if (TrialProfile.On) root.Children.Add(OtherBar());
        root.Children.Add(PracticeBanner());
        root.Children.Add(ReadOnlyBanner());
        root.Children.Add(NetBar());
        root.Children.Add(BackupBar());
        root.Children.Add(VhfAlertBar());
        root.Children.Add(LogVersionBar());
        root.Children.Add(StationBandBar());
        root.Children.Add(PaperBar());

        // striscia radio
        var strip = new DockPanel { Height = 48, Margin = new Thickness(12, 0) };
        _bandPanel.VerticalAlignment = VerticalAlignment.Center;
        DockPanel.SetDock(_bandPanel, Dock.Right); strip.Children.Add(_bandPanel);
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center };
        _meInfo.VerticalAlignment = VerticalAlignment.Center;
        sp.Children.Add(_meInfo); sp.Children.Add(_freq); sp.Children.Add(_modeBtn); sp.Children.Add(_runBtn); sp.Children.Add(_esmBtn); sp.Children.Add(_tuneBtn); sp.Children.Add(_wpmBox); sp.Children.Add(_radioInfo); sp.Children.Add(_odx);
        // accanto al punteggio (o all'ODX): QSO, punti, moltiplicatori e rate, in grande
        _status.VerticalAlignment = VerticalAlignment.Center; sp.Children.Add(_status);
        _scoreStatus.VerticalAlignment = VerticalAlignment.Center; sp.Children.Add(_scoreStatus);   // VHF: punteggio dopo l'ODX
        _radioInfo.VerticalAlignment = VerticalAlignment.Center; _radioInfo.TextWrapping = TextWrapping.Wrap; _radioInfo.MaxLines = 2; _radioInfo.TextTrimming = TextTrimming.CharacterEllipsis;
        // finestre strette: prima si accorciano stato della radio e scritte, poi (di rado) si rimpicciolisce tutto; mai sotto i pulsanti delle bande
        var stripBox = new Viewbox { Child = sp, Stretch = Stretch.Uniform, StretchDirection = StretchDirection.DownOnly, Margin = new Thickness(0, 0, 10, 0), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        strip.Children.Add(stripBox);
        _fitStrip = () =>
        {
            double room = strip.Bounds.Width - _bandPanel.Bounds.Width - 12;
            if (room <= 100) return;
            foreach (var (font, info, gap, space) in new[] { (20.0, 340.0, 20.0, 12.0), (17, 240, 14, 10), (15, 170, 10, 8), (13, 120, 6, 6) })
            {
                _status.FontSize = font; _radioInfo.MaxWidth = info; sp.Spacing = space;
                _status.Margin = _scoreStatus.Margin = _odx.Margin = new Thickness(gap, 0, 0, 0); _meInfo.Margin = new Thickness(0, 0, gap / 2, 0);
                sp.Measure(Size.Infinity);
                if (sp.DesiredSize.Width <= room) break;
            }
            ToolTip.SetTip(_radioInfo, _radioInfo.Text);
            sp.InvalidateMeasure(); stripBox.InvalidateMeasure(); strip.InvalidateMeasure();   // la misura fatta qui non vale per l'impaginazione
        };
        strip.SizeChanged += (_, _) => _fitStrip(); _bandPanel.SizeChanged += (_, _) => _fitStrip();
        // cambiano i testi (frequenza, stato, punteggio): si rifà il conto
        foreach (var t in new[] { _meInfo, _freq, _radioInfo, _odx, _status, _scoreStatus })
            t.PropertyChanged += (_, e) => { if (e.Property == TextBlock.TextProperty && !_fitQueued) { _fitQueued = true; Dispatcher.UIThread.Post(() => { _fitQueued = false; _fitStrip(); }, DispatcherPriority.Render); } };
        // sintonia con la rotella sulla cifra sotto il mouse, in tutti i modi (radio a distanza: niente manopola)
        _freq.Background = Brushes.Transparent;
        ToolTip.SetTip(_freq, "Rotella sopra una cifra = sintonizza la radio di quella cifra");
        _freq.PointerWheelChanged += (_, e) =>
        {
            double d = e.Delta.Y != 0 ? e.Delta.Y : e.Delta.X; if (d == 0 || PaperOn) return;
            Services?.TuneBy((d > 0 ? 1 : -1) * DigitStepHz(_freq.Text ?? "", e.GetPosition(_freq).X / Math.Max(1, _freq.Bounds.Width))); e.Handled = true;
        };
        _modeBtn.Click += (_, _) => CycleMode(1, true);
        _modeBtn.ContextRequested += (_, e) => { e.Handled = true; ModeMenu(); };
        ToolTip.SetTip(_modeBtn, "Clic: modo successivo del contest, e in HF anche RTTY · tasto destro: tutti i modi (CW, SSB, RTTY, PSK, FT8, FT4, FM) · oppure scrivi RTTY, CW, SSB… nel campo nominativo e Invio");
        _runBtn.Click += (_, _) => { ToggleRun(); _call.Focus(); };
        InitEsm();
        _tuneBtn.Click += (_, _) => { Services?.ToggleTune(); _call.Focus(); };
        ToolTip.SetTip(_tuneBtn, "Portante per accordare (secondi in Impostazioni › Radio). Ripremi o ESC per fermare.");
        foreach (var c in new Control[] { _wpmDown, _wpmText, _wpmUp }) { c.VerticalAlignment = VerticalAlignment.Center; _wpmBox.Children.Add(c); }
        ToolTip.SetTip(_wpmBox, "Velocità CW: − e + cambiano di 1 WPM, la rotella anche; PagSu / PagGiù di 2");
        _wpmDown.Click += (_, _) => { Services?.ChangeCwSpeed(-1); _call.Focus(); };
        _wpmUp.Click += (_, _) => { Services?.ChangeCwSpeed(1); _call.Focus(); };
        _wpmBox.PointerWheelChanged += (_, e) => { if (e.Delta.Y != 0) Services?.ChangeCwSpeed(e.Delta.Y > 0 ? 1 : -1); e.Handled = true; };
        var stripB = new Border { Child = strip, BorderThickness = new Thickness(0, 0, 0, 1) }.Res(Border.BackgroundProperty, "YaStrip").Res(Border.BorderBrushProperty, "YaBorder");
        DockPanel.SetDock(stripB, Dock.Top); root.Children.Add(stripB);
        DockPanel.SetDock(_station, Dock.Top); root.Children.Add(_station);   // radio remota e rotori (nascosta se non ci sono)


        // barra di stato
        var st = new DockPanel { Height = 26, Margin = new Thickness(12, 0) };
        var stL = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14, VerticalAlignment = VerticalAlignment.Center };
        stL.Children.Add(_ampStatus);
        stL.Children.Add(_filterStatus);
        stL.Children.Add(_nrStatus); stL.Children.Add(_recStatus); stL.Children.Add(_heardStatus);
        _heardStatus.Background = Brushes.Transparent; _heardStatus.Cursor = new Cursor(StandardCursorType.Hand);
        ToolTip.SetTip(_heardStatus, "Ultimi 30 secondi ricevuti: clic o Alt+Y per riascoltarli (ancora per fermare), tasto destro o Alt+Maiusc+Y per salvarli in un file");
        _heardStatus.PointerPressed += (_, e) => { if (e.GetCurrentPoint(_heardStatus).Properties.IsRightButtonPressed) Services?.SaveHeard(); else Services?.ReplayHeard(); };
        stL.Children.Add(_remoteStatus);
        _filterStatus.PointerPressed += (_, _) => Services?.ToggleRigFilter();
        _nrStatus.PointerPressed += (_, _) => ToggleDenoise();
        // clic sull'ampli: OPER/STBY; Ctrl+clic: reset degli allarmi; tasto destro: pannello dell'SPE Expert
        _ampStatus.PointerPressed += (_, e) => { if (Services?.SpePanelAvailable == true && e.GetCurrentPoint(_ampStatus).Properties.IsRightButtonPressed) Services.OpenSpePanel(); else if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) Services?.AmpReset(); else Services?.AmpToggleOperate(); };
        DockPanel.SetDock(stL, Dock.Left); st.Children.Add(stL);
        // i messaggi prendono lo spazio che resta: uno lungo si accorcia, non copre lo stato a sinistra
        _txLine.VerticalAlignment = VerticalAlignment.Center; _txLine.HorizontalAlignment = HorizontalAlignment.Right; _txLine.Margin = new Thickness(14, 0, 0, 0);
        _txLine.TextTrimming = TextTrimming.CharacterEllipsis; _txLine.TextWrapping = TextWrapping.NoWrap;
        st.Children.Add(_txLine);
        var stB = new Border { Child = st, BorderThickness = new Thickness(0, 1, 0, 0) }.Res(Border.BackgroundProperty, "YaBar").Res(Border.BorderBrushProperty, "YaBarBorder");
        DockPanel.SetDock(stB, Dock.Bottom); root.Children.Add(stB);

        // riga di inserimento
        var entry = BuildEntry();
        DockPanel.SetDock(entry, Dock.Bottom); root.Children.Add(entry);

        // log
        _grid.ItemsSource = _rows; _grid.Classes.Add("log"); ApplyMultiSelect();
        // larghezze pensate per 1366×768 con la mappa VHF: Pt e Molt. restano visibili, UTC mostra hh:mm:ss intero
        BuildLogColumns(null);
        // le righe QTC hanno un colore loro (le righe del DataGrid si riusano: va rimesso anche quello normale)
        _grid.LoadingRow += (_, e) => e.Row.Res(DataGridRow.ForegroundProperty, e.Row.DataContext is LogRow { T: not null } ? "YaNew" : "YaText");
        _grid.DoubleTapped += (_, _) => EditSelected();
        // tasto destro sul log: scelta delle righe a vista (la riga sotto il puntatore diventa la selezionata)
        _grid.AddHandler(PointerReleasedEvent, (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Right) return;
            // tasto destro su una riga = modifica del QSO (OK / Annulla); sul resto del log = menu delle righe a vista
            if ((e.Source as Control)?.DataContext is LogRow r)
            {
                if (ManyChosen && _grid.SelectedItems.Contains(r)) { LogMenu(); e.Handled = true; return; }   // su una delle righe scelte: il menu che le corregge tutte
                _grid.SelectedItem = r;
                if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) LogMenu(); else EditSelected();   // con Ctrl il menu: a log pieno non c'è spazio vuoto
            }
            else LogMenu();
            e.Handled = true;
        }, Avalonia.Interactivity.RoutingStrategies.Bubble, handledEventsToo: true);
        _grid.KeyDown += (_, e) => { if (e.Key == Key.Delete) DeleteSelected(); };
        _logBox = new Border { Child = TxBanBanner.Over(WithSearch(_grid), _txBan), BorderThickness = new Thickness(0, 0, 1, 1) }.Res(Border.BorderBrushProperty, "YaBorder");
        // caratteri per sezione (Impostazioni › Caratteri e dimensione)
        PanelFontScope.SetKey(_logBox, "log"); PanelFontScope.SetKey(_check, "check"); PanelFontScope.SetKey(_score, "score");
        PanelFontScope.SetKey(_spots, "spots"); PanelFontScope.SetKey(_digital, "digital"); PanelFontScope.SetKey(_qtc, "qtc"); PanelFontScope.SetKey(_map, "map");
        root.Children.Add(_main);
        return root;
    }

    Menu BuildMenu()
    {
        // solo InputGesture (scritta nel menu): i tasti rapidi li gestisce OnKey, così funzionano anche a menu mai aperto
        MenuItem Item(string h, Action a, KeyGesture? g = null) { var m = new MenuItem { Header = h }; m.Click += (_, _) => a(); if (g != null) m.InputGesture = g; return m; }
        MenuItem Sub(string h, params object[] items) => new MenuItem { Header = h, ItemsSource = items };
        static KeyGesture G(Key k, KeyModifiers m = KeyModifiers.None) => new(k, m);
        var file = new MenuItem { Header = "File" };
        file.ItemsSource = new object[]
        {
            Item("Nuovo contest…", () => _ = PickContest()),
            Item("Apri log…", () => _ = OpenLogFile()),
            Item("Log di stazione", () => _ = OpenStationLog()),
            Item("Log di prova", OpenPracticeLog),
            Item("Cancella il log di prova…", () => _ = DeletePracticeLog()),
            Item("Apri cartella dei log", () => OpenFolder(Settings.LogDir)),
            new Separator(),
            Sub("Esporta",
                Item("Cabrillo…", () => _ = Services!.ExportAsync("cabrillo")),
                Item("ADIF…", () => _ = Services!.ExportAsync("adif")),
                Item("EDI (VHF)…", () => _ = Services!.ExportAsync("edi")),
                Item("File per POTA, SOTA, WWFF e castelli…", ShowActivationFiles),
                Item("CSV (Excel)…", () => _ = Services!.ExportAsync("csv")),
                Item("Etichette QSL (CSV per la stampa)…", () => _ = Services!.ExportAsync("qsl")),
                Item("Riepilogo punteggio…", () => _ = Services!.ExportAsync("summary"))),
            Item("Prepara i log EDI per l'invio…", ShowEdiPackage),
            Item("Prepara il Cabrillo per l'invio…", ShowCabrillo),
            Item("Quale categoria?…", ShowCategoryReport),
            Sub("Importa",
                Item("Arrivo da un altro programma…", () => _ = ShowArrival()),
                Item("Log Cabrillo, ADIF o EDI…", () => _ = Services!.ImportAsync()),
                Item("Definizione di contest N1MM (.udc)…", () => _ = Services!.ImportUdcAsync()),
                Item("Macro N1MM (.mc)…", () => _ = Services!.ImportMacrosAsync())),
            Item("Porta tutto su un altro PC…", () => _ = MoveProfile(this, false)),
            Item("Riprendi da un altro PC…", () => _ = MoveProfile(this, true)),
            Item("Invia i QSO a LoTW e QRZ…", ShowSendLog),
            Item("Copia questo contest nel log di stazione", CopyToStationLog),
            Item("Invia tutto il log a Club Log", () => _ = Services?.UploadLogToClubLogAsync()),
            Item("Invia tutto il log a QLog", () => _ = Services?.SendLogToQLogAsync()),
            new Separator(),
            Item("Verifica del regolamento…", ShowRulesCheck),
            Item("Statistiche e verifica dei log…", () => new StatsWindow(this, _defs).Show(this)),
            new Separator(),
            Item("Esci", Close, G(Key.E, KeyModifiers.Alt)),
        };
        MenuItem? askDel = null;
        string AskDelLabel() => $"Chiedi prima di cancellare: {(_s.AskBeforeDelete ? "sì" : "no")} — cambia";
        var edit = new MenuItem { Header = "Modifica" };
        edit.ItemsSource = new object[]
        {
            Item("Annulla ultima modifica al log", UndoLast, G(Key.Z, KeyModifiers.Control | KeyModifiers.Shift)),
            new Separator(),
            Item("Modifica QSO selezionato (o l'ultimo)", EditSelectedOrLast, G(Key.S, KeyModifiers.Control | KeyModifiers.Shift)),
            Item("Cancella QSO selezionato", DeleteSelected, G(Key.Delete)),
            Item("Non contare / conta di nuovo il QSO selezionato (X-QSO)", ToggleXQso),
            (askDel = Item(AskDelLabel(), () => { _s.AskBeforeDelete = !_s.AskBeforeDelete; _s.Save(); askDel!.Header = AskDelLabel(); })),
            new Separator(),
        }.Concat(LogToolItems()).Concat(new object[]
        {
            new Separator(),
            Item("Nota per il QSO in corso…", AskNote, G(Key.N, KeyModifiers.Alt)),
            Item("Metti in attesa il nominativo scritto", StackEntry, G(Key.A, KeyModifiers.Alt)),
            Item("Cambia il rapporto ricevuto", () => EditRst(false), G(Key.V, KeyModifiers.Alt)),
            Item("Cambia il rapporto inviato", () => EditRst(true), G(Key.V, KeyModifiers.Alt | KeyModifiers.Shift)),
        }).ToArray();
        MenuItem? rowsItem = null, mapItem = null;
        string MapLabel() => $"Mappa nei contest VHF: {(_s.ShowVhfMap ? "sì" : "no")} — cambia";
        string RowsLabel() => RowsLabelFor(_s.LogVisibleRows);
        var view = new MenuItem { Header = "Visualizza" };
        view.ItemsSource = new object[]
        {
            Item("Moltiplicatori per banda e per modo…", OpenMultWindow, G(Key.M, KeyModifiers.Control)),
            Item("Postazioni in rete e messaggi…", ToggleNetWindow, G(Key.J, KeyModifiers.Alt)),
            Item("Scrivi un messaggio alle postazioni…", WriteNetMessage, G(Key.G, KeyModifiers.Alt)),
            Item("Aperture di banda (dagli spot)…", OpenOpenings),
            Item("Dove mi sentono (RBN)…", OpenHeard),
            Item("Ore di attività e pause…", OpenOffTimeWindow, G(Key.O, KeyModifiers.Control)),
            Item("Andamento del rate…", OpenRateWindow, G(Key.R, KeyModifiers.Control)),
            Item("Punteggio", () => ShowPanel(_score), G(Key.S, KeyModifiers.Alt)),
            Item("Apri il tabellone dei punteggi nel browser", () => OpenScoreboard(null)),
            Item("Band map: mostra / nascondi", ToggleBandmap, G(Key.A, KeyModifiers.Control)),
            Item("Panadapter (SDRplay / IC-7610)…", OpenPanadapter),
            Item("Log sopra e spettro sotto", ArrangeWithPanadapter),
            Item("Apri il modulo VHF", () => Services?.OpenVhfModuleFromMenu()),
            Item("Riduzione del rumore in SSB (RNNoise): accendi / spegni", ToggleDenoise, G(Key.N, KeyModifiers.Control | KeyModifiers.Shift)),
            Item("Filtro della radio: stretto / largo", () => Services?.ToggleRigFilter(), G(Key.F, KeyModifiers.Control | KeyModifiers.Shift)),
            new Separator(),
            mapItem = Item(MapLabel(), () => { _s.ShowVhfMap = !_s.ShowVhfMap; _s.Save(); mapItem!.Header = MapLabel(); RelayoutNow(); }),
            ActivationToggle(),
            _rowsItem = rowsItem = Item(RowsLabel(), () =>
            {
                int[] opts = LogRowOptions;
                SetLogRows(opts[(Array.IndexOf(opts, _s.LogVisibleRows) + 1) % opts.Length]);
            }),
            Item("Disposizione pannelli…", () => _ = new LayoutDialog(_s).ShowDialog<bool>(this).ContinueWith(_ => Dispatcher.UIThread.Post(RelayoutNow))),
            Item("Caratteri e dimensione…", () => _ = new FontDialog(_s).ShowDialog<bool>(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => { Ui.InitFonts(_s); FontFamily = Ui.Sans; PanelFontScope.Init(_s); PanelFontScope.Refresh(this); ApplyScale(); }))),
            ThemeMenu(),
        };
        var conf = new MenuItem { Header = "Impostazioni" };
        conf.ItemsSource = new object[]
        {
            Item("Stazione…", OpenStations),
            Item("Dati e categoria di questo contest…", () => OpenContestHeader()),
            Item("Operatori, ognuno col suo nominativo…", () => OpenGroup()),
            LanguageMenu(),
            GuideToggleItem(), ArrivalToggleItem(), NewsToggleItem(),
            Item("Bande di questa postazione…", () => OpenStationBands(SavedBands == null, null)),
            StationBandsToggleItem(),
            VhfModuleToggleItem(),
            new Separator(),
            Item("Radio, keyer e audio…", () => OpenRadioSettings()),
            Item("Rotori d'antenna…", () => OpenRotorSettings()),
            Item("Antenne per banda…", OpenAntennas),
            SpePanelItem(),
            Item("Rete (cluster, UDP, punteggio online, Club Log, QRZ)…", () => _ = new NetworkDialog(_s, _session?.Def, Services?.ScoreUploadStatus, Services == null ? null : Services.SendScoreNowAsync, Services?.RulesPanel()).ShowDialog<bool>(this).ContinueWith(t => { if (t.Result) Dispatcher.UIThread.Post(() => Services?.Restart()); })),
            Item("Collegamenti a internet…", () => _ = new InternetWindow(_s, this).ShowDialog(this)),
            Item("Macro e messaggi vocali…", () => OpenMacros(0)),
            VoiceGuideItem(),
            new Separator(),
            Sub("Banche dati",
                Item("Scarica cty.dat e MASTER.SCP aggiornati", () => _ = Services?.UpdateDatabasesAsync()),
                Item("Apri cartella banche dati (Master.dta, MASTER.SCP, call history, CALL3)…", () => OpenFolder(AppServices.DataDir)),
                new Separator(),
                // elenco IOTA ufficiale: per uso personale non commerciale, lo scarica l'utente (non è incluso nel programma)
                Item("Elenco IOTA: pagina Downloads di iota-world.org…", () => { try { _ = Launcher.LaunchUriAsync(new Uri(AppServices.IotaDownloadPage)); } catch { } Toast("Scarica groups.json e dxcc_matches_one_iota.json e mettili nella cartella delle banche dati"); }),
                Item("Elenco IOTA: apri la cartella dove metterlo…", () => { OpenFolder(AppServices.DataDir); Toast($"Metti qui groups.json e dxcc_matches_one_iota.json (da iota-world.org, Downloads): {AppServices.DataDir}"); }),
                Item("Ricarica le banche dati (anche l'elenco IOTA)", () => Services?.ReloadDatabases())),
        };
        var help = new MenuItem { Header = "Aiuto" };
        help.ItemsSource = new object[]
        {
            Item("Manuale d'uso", () => new ManualWindow().Show(this), G(Key.F1, KeyModifiers.Shift)),
            Item("Manuale in PDF (da stampare)", OpenManualPdf),
            Item("Tasti rapidi", () => _ = new HelpDialog().ShowDialog(this), G(Key.H, KeyModifiers.Alt)),
            Item("Verifica guidata delle impostazioni…", OpenGuide),
            Item("Opzioni nuove di questa versione…", () => OpenGuide(true, null)),
            Item("Bande di questa postazione…", () => OpenStationBands(SavedBands == null, null)),
            new Separator(),
            Item("Regole dei contest…", ShowRules),
            Item("Controlla adesso le regole dei contest", () => _ = Services?.UpdateRulesAsync(true)),
            new Separator(),
            AppUpdMenu(),
            new Separator(),
            Item("Segnala un problema…", () => new ProblemWindow(this).Show(this)),
            Item("Mai provato dal vivo…", () => new UntestedWindow(_s, Services?.RigNameNow ?? "").Show(this)),
            VerboseMenu(),
            Item("Crea file di diagnosi (da mandare a chi sviluppa)…", () => _ = Services?.CreateDiagnosticReportAsync()),
            Item("Apri cartella della diagnosi", () => OpenFolder(Diagnostics.Folder)),
            new Separator(),
            Item("Informazioni e crediti", () => _ = new AboutDialog().ShowDialog(this)),
        };
        // pulsanti GitHub e Ko-fi, in coda alla barra dei menu
        MenuItem Link(string text, string url) { var m = Item(text, () => { try { _ = Launcher.LaunchUriAsync(new Uri(url)); } catch { } }); ToolTip.SetTip(m, url); return m; }
        var github = Link("GitHub", "https://github.com/ic8tem/YA-CONTEST");
        var kofi = Link("♥ Ko-fi", "https://ko-fi.com/ic8tem");
        var bar = new Menu { ItemsSource = new[] { file, edit, view, conf, help, github, kofi }, VerticalAlignment = VerticalAlignment.Center };
        bar.Classes.Add("bar");   // voci principali coi colori della barra scura (App.axaml)
        return bar;
    }

    Control BuildEntry()
    {
        // a sinistra nominativo, scambio e informazioni; a destra le macro in 3 righe × 4 colonne
        var box = new Grid { Margin = new Thickness(12, 8), ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var left = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        row.Children.Add(PaperBox());
        row.Children.Add(Labeled("Nominativo", _call));
        row.Children.Add(_exchPanel);
        // pulsanti QTC (solo WAE): accanto ai campi, o sotto se la finestra è stretta
        var wrap = new WrapPanel(); row.Margin = new Thickness(0, 0, 14, 0); wrap.Children.Add(row); wrap.Children.Add(QtcButtons());
        left.Children.Add(wrap); left.Children.Add(_lineInfo); left.Children.Add(RuleBar()); left.Children.Add(CodeBar());
        var info = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, Spacing = 2, Margin = new Thickness(2, 0, 0, 0) };
        info.Children.Add(_info1); info.Children.Add(_info2); info.Children.Add(_info3); info.Children.Add(_infoDec); info.Children.Add(_waitBar); info.Children.Add(_todoBar); info.Children.Add(_groupBar);
        _info2.TextWrapping = TextWrapping.Wrap; _info2.MaxLines = 2;   // avvisi e QTC insieme: su una finestra stretta vanno su due righe
        _infoDec.IsVisible = false; _infoDec.Cursor = new Cursor(StandardCursorType.Hand);
        ToolTip.SetTip(_infoDec, "Nominativo riconosciuto dal decodificatore CW: clic = nel campo nominativo");
        _infoDec.PointerPressed += (_, _) => InLine(1, () => { if (_decCall.Length > 0) PutText(_decCall); });
        left.Children.Add(info);
        left.Children.Insert(0, _tag1); left.Children.Add(_row2);   // SO2R: nascosti con una radio sola
        PanelFontScope.SetKey(left, "entry");   // nominativo, scambio e informazioni (le macro F1–F12 no)
        box.Children.Add(left);
        for (int i = 0; i < 12; i++)
        {
            int k = i + 1;
            _fk[i] = new Button { Classes = { "fk" }, Content = $"F{k}", Margin = new Thickness(2), Width = 150 };
            _fk[i].Click += (_, _) => { SendFKey(k); _call.Focus(); };
            // tasto destro: impostazioni di quella macro (CW, RTTY o messaggio vocale secondo il modo)
            _fk[i].ContextRequested += (_, e) => { e.Handled = true; OpenMacroPopup(k); };
            _fkeys.Children.Add(_fk[i]);
        }
        Grid.SetColumn(_fkeys, 1); _fkeys.Margin = new Thickness(12, 0, 0, 0);
        box.Children.Add(_fkeys);
        HookLine();
        StyleInput(_call, true);
        return new Border { Child = box, BorderThickness = new Thickness(0, 1, 0, 0) }.Res(Border.BackgroundProperty, "YaStrip").Res(Border.BorderBrushProperty, "YaBorder");
    }

    static Control Labeled(string label, Control c)
    {
        var p = new StackPanel { Spacing = 2 };
        p.Children.Add(Ui.Text(label, 11, false, "YaMuted"));
        // un controllo riusato (RST tx) è ancora nel riquadro della riga precedente: si stacca, altrimenti Avalonia si ferma
        // quando i campi cambiano con il nominativo (UBA DX, ARRL DX: scambio diverso per tipo di stazione)
        if (c.Parent is Panel old) old.Children.Remove(c);
        p.Children.Add(c);
        return p;
    }

    static void StyleInput(TextBox t, bool main = false)
    {
        t.Res(TextBox.BackgroundProperty, "YaInput");
        if (main) t.Res(TextBox.BorderBrushProperty, "YaMult");
        Ui.Upper(t);
    }

    // ------------------------------------------------------------------ disposizioni
    void ApplyLayout(double width)
    {
        width /= Scale;   // con la finestra ingrandita lo spazio utile è minore
        var lay = width < 1200 ? "compact" : width < 1700 ? "medium" : "large";
        bool vhf = _session != null && IsLocatorContest(_session.Def);
        bool digital = _mode is Mode.RTTY or Mode.PSK or Mode.FT8 or Mode.FT4 or Mode.DIGI || (_mode == Mode.CW && _s.CwDecoder);
        bool qtc = _session?.Def.Qtc?.Enabled == true && _qtc.Active;   // il riquadro QTC si vede solo a sessione aperta (Ctrl+Z)
        bool qtcContest = _session?.Def.Qtc?.Enabled == true;   // finestra stretta: posto per i due pulsanti dei QTC
        foreach (var b in new[] { _qtcRx, _qtcTx }) if (b != null) b.Width = lay == "compact" ? 96 : 112;
        var key = $"{lay}|{vhf}|{digital}|{qtc}|{qtcContest}|{_s.LogVisibleRows}|{_s.ShowVhfMap}|{(_s.CustomLayout ? string.Join(",", _s.PanelZones.OrderBy(k => k.Key).Select(k => k.Key + k.Value)) : "auto")}";
        if (key == _layout) return;
        _layout = key;
        foreach (var c in new Control[] { _logBox, _check, _score, _spots, _digital, _qtc, _map, _tabs }) Ui.Detach(c);
        _tabs.Items.Clear();
        _main.Children.Clear(); _main.ColumnDefinitions.Clear(); _main.RowDefinitions.Clear(); _bandmapColWidth = null;
        foreach (var b in _fk) if (b != null) b.Width = lay == "compact" ? (qtcContest || vhf ? 84 : 112) : lay == "medium" ? 140 : 170;
        // si arriva qui dentro il ridimensionamento della finestra: la griglia dei tasti va rimisurata a giro finito, se no si sovrappongono
        Dispatcher.UIThread.Post(() => { foreach (var b in _fk) b?.InvalidateMeasure(); _fkeys.InvalidateMeasure(); (_fkeys.Parent as Layoutable)?.InvalidateMeasure(); }, DispatcherPriority.Background);
        // sessione QTC aperta: la sua scheda resta in primo piano anche quando la finestra cambia misura
        if (qtc) Dispatcher.UIThread.Post(() => { if (_qtc.Active && _qtc.Parent is TabItem ti && ti.Parent is TabControl tc) tc.SelectedItem = ti; });
        TabItem Tab(string h, Control c) => new() { Header = h, Content = c, FontSize = 12 };

        if (_s.CustomLayout) { BuildCustomLayout(digital, qtc); ApplyBandmapVisibility(); return; }
        // band map sempre nella prima colonna a sinistra; la mappa VHF solo se scelta (Impostazioni › Mappa nei contest VHF)
        bool mapTab = !vhf || _s.ShowVhfMap;
        Grid LogAndDigital(string normalRows)
        {
            var g = new Grid { RowDefinitions = new RowDefinitions(digital ? LogRowsDef(normalRows) : "*") };
            g.Children.Add(_logBox);
            if (digital) { Grid.SetRow(_digital, 1); g.Children.Add(_digital); }
            return g;
        }
        if (lay == "compact")
        {
            _main.ColumnDefinitions = new ColumnDefinitions("200,*,330");
            _main.Children.Add(_spots);
            var left = LogAndDigital("*,190");
            Grid.SetColumn(left, 1); _main.Children.Add(left);
            _tabs.Items.Add(Tab("Check", _check));
            if (qtc) _tabs.Items.Add(Tab("QTC", _qtc));
            _tabs.Items.Add(Tab("Punti", _score));
            if (mapTab) _tabs.Items.Add(Tab("Mappa", _map));
            Grid.SetColumn(_tabs, 2); _main.Children.Add(_tabs);
        }
        else if (lay == "medium")
        {
            _main.ColumnDefinitions = new ColumnDefinitions(vhf && _s.ShowVhfMap ? "230,*,240,400" : "230,*,260,310");
            _main.Children.Add(_spots);
            var left = LogAndDigital("*,220");
            Grid.SetColumn(left, 1); _main.Children.Add(left);
            Grid.SetColumn(_check, 2); _main.Children.Add(_check);
            if (vhf && _s.ShowVhfMap) _tabs.Items.Add(Tab("Mappa", _map));
            if (qtc) _tabs.Items.Add(Tab("QTC", _qtc));
            _tabs.Items.Add(Tab("Punti", _score));
            if (!vhf) _tabs.Items.Add(Tab("Mappa", _map));
            Grid.SetColumn(_tabs, 3); _main.Children.Add(_tabs);
        }
        else
        {
            _main.ColumnDefinitions = new ColumnDefinitions(vhf && _s.ShowVhfMap ? "330,*,620" : "330,*,340");
            _main.Children.Add(_spots);
            var center = new Grid { RowDefinitions = new RowDefinitions(digital || qtc ? LogRowsDef("*,300") : "*") };
            center.Children.Add(_logBox);
            if (qtc) center.RowDefinitions[1].MinHeight = 470;   // sessione QTC aperta: le dieci righe si vedono tutte
            if (digital || qtc)
            {
                // QTC largo quanto serve alle sue caselle: il resto al testo ricevuto e alla colonna RTTY
                var bottom = new Grid { ColumnDefinitions = new ColumnDefinitions(digital && qtc ? "*," + Math.Clamp(_s.QtcWidth, 260, 900).ToString("0", CultureInfo.InvariantCulture) : "*") };
                if (digital) bottom.Children.Add(_digital);
                if (qtc) { Grid.SetColumn(_qtc, digital ? 1 : 0); bottom.Children.Add(_qtc); }
                if (digital && qtc)
                {
                    var sp = new GridSplitter { ResizeDirection = GridResizeDirection.Columns, Width = 6, HorizontalAlignment = HorizontalAlignment.Left, Background = Brushes.Transparent, ZIndex = 10 };
                    ToolTip.SetTip(sp, "Trascina per allargare o stringere i QTC");
                    Grid.SetColumn(sp, 1); bottom.Children.Add(sp);
                    sp.DragCompleted += (_, _) => { _s.QtcWidth = bottom.ColumnDefinitions[1].ActualWidth; _s.Save(); };
                }
                Grid.SetRow(bottom, 1); center.Children.Add(bottom);
            }
            Grid.SetColumn(center, 1); _main.Children.Add(center);
            // VHF con la mappa: mappa grande in alto a destra, check e punti in schede sotto
            var right = new Grid { RowDefinitions = new RowDefinitions(vhf && _s.ShowVhfMap ? "3*,2*" : "*,*") };
            if (vhf && _s.ShowVhfMap)
            {
                right.Children.Add(_map);
                _tabs.Items.Add(Tab("Check", _check));
                _tabs.Items.Add(Tab("Punti", _score));
            }
            else
            {
                right.Children.Add(_check);
                _tabs.Items.Add(Tab("Punti", _score));
                if (mapTab) _tabs.Items.Add(Tab("Mappa", _map));
            }
            Grid.SetRow(_tabs, 1); right.Children.Add(_tabs);
            Grid.SetColumn(right, 2); _main.Children.Add(right);
        }
        AddColumnSplitters($"{lay}|{(vhf && _s.ShowVhfMap ? "vhfmap" : "std")}");
        ApplyBandmapVisibility();
    }

    /// <summary>
    /// Disposizioni automatiche: fra una colonna e l'altra una divisione da trascinare col mouse; le larghezze
    /// scelte restano (per disposizione: compatta, media, larga, con o senza mappa VHF).
    /// </summary>
    void AddColumnSplitters(string key)
    {
        int n = _main.ColumnDefinitions.Count;
        if (_s.AutoLayoutWidths.TryGetValue(key, out var saved))
        {
            var parts = saved.Split(',');
            if (parts.Length == n)
                for (int i = 0; i < n; i++)
                    if (parts[i] != "*" && double.TryParse(parts[i], System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out var w) && w >= 60)
                        _main.ColumnDefinitions[i].Width = new GridLength(w);
        }
        for (int i = 1; i < n; i++)
        {
            var sp = new GridSplitter
            {
                ResizeDirection = GridResizeDirection.Columns, Width = 6, HorizontalAlignment = HorizontalAlignment.Left,
                Background = Brushes.Transparent, ZIndex = 10,
            };
            ToolTip.SetTip(sp, "Trascina per allargare o stringere le colonne");
            Grid.SetColumn(sp, i); _main.Children.Add(sp);
            sp.DragCompleted += (_, _) =>
            {
                var ws = _main.ColumnDefinitions.Select((c, j) => c.Width.IsStar ? "*" : (j == 0 && _bandmapHidden && _bandmapColWidth is { } bw ? bw.Value : c.ActualWidth).ToString("0", CultureInfo.InvariantCulture));
                _s.AutoLayoutWidths[key] = string.Join(",", ws); _s.Save();
            };
        }
    }

    /// <summary>Ctrl+A (come QARTest): band map / cluster fa apparire o scomparire il riquadro.</summary>
    bool _bandmapHidden;
    GridLength? _bandmapColWidth;

    PanadapterWindow? _panWin;

    /// <summary>Nominativo nel campo e sua direzione, se nota (avviso «fuori dal fascio»).</summary>
    internal (string Call, int Az)? DxDirection => _lastEv?.Azimuth is int a && Candidate().Call is { Length: >= 3 } c ? (c, a) : null;

    /// <summary>Impostazioni › Radio, keyer e audio, aperte sulla linguetta <paramref name="tab"/> (es. «Transverter»).</summary>
    public void OpenRadioSettings(string? tab = null)
    {
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        _ = new RadioDialog(_s, this) { InitialTab = tab }.ShowDialog<bool>(this).ContinueWith(t => { if (t.Result) Dispatcher.UIThread.Post(() => Services?.Restart()); });
    }

    public async void OpenRotorSettings(Window? owner = null)
    {
        if (!await new RotorsDialog(_s).ShowDialog<bool>(owner ?? this)) return;
        Services?.Restart();
    }

    /// <summary>Panadapter (SDRplay o IC-7610) in una finestra a parte (si può mettere su un altro schermo).</summary>
    void OpenPanadapter() => OpenPanadapter(false);

    async void OpenPanadapter(bool quiet)
    {
        if (Services == null) return;
        if (_panWin != null) { if (!quiet) _panWin.Activate(); return; }
        // l'SDR è in prestito al modulo VHF: lo si chiede indietro (un solo programma alla volta apre il dispositivo)
        if (Services.SdrLentToVhf && !await Services.ReclaimSdrFromVhfAsync()) return;
        if (_panWin != null) return;
        if (!Services.OpenPanadapter()) return;
        var win = _panWin = new PanadapterWindow(Services, this) { ShowActivated = !quiet };
        win.Closed += (_, _) => { if (_panWin == win) _panWin = null; };
        // «Sempre visibile»: figlia della finestra principale, quindi sempre sopra di lei (ma non sopra i dialoghi)
        if (_s.PanKeepOpen) win.Show(this); else win.Show();
    }

    /// <summary>Con «Sempre visibile» il panadapter si apre da solo, senza togliere il cursore dal nominativo.</summary>
    internal void OpenKeptPanadapter() { if (_s.PanKeepOpen && Services is { SdrLentToVhf: false }) OpenPanadapter(true); }

    /// <summary>L'interruttore «Sempre visibile» è cambiato: la finestra si riapre nel nuovo modo, nello stesso posto.</summary>
    internal void ReopenPanadapterWindow() => Dispatcher.UIThread.Post(() => { ClosePanadapterWindow(); OpenPanadapter(true); });

    /// <summary>Log in alto e spettro sotto, sullo schermo di questa finestra; lo spettro resta sempre visibile.</summary>
    void ArrangeWithPanadapter()
    {
        if (Services == null || Screens.ScreenFromWindow(this) is not { } scr) return;
        var wa = scr.WorkingArea; double k = scr.Scaling, h = wa.Height / k, w = wa.Width / k;
        if (h < 960) { _panWin?.Activate(); Toast("Per il log sopra e lo spettro sotto serve uno schermo alto almeno 1000 punti"); return; }
        WindowState = WindowState.Normal;
        double bar = Math.Max(0, (FrameSize?.Height ?? Height + 31) - Height); if (bar > 60) bar = 31;
        double top = Math.Max(MinHeight, Math.Round(h * 0.67) - bar);
        Position = new PixelPoint(wa.X, wa.Y); Width = w; Height = top;
        _s.PanX = wa.X; _s.PanY = wa.Y + (int)((top + bar) * k); _s.PanW = w; _s.PanH = h - top - 2 * bar; _s.PanKeepOpen = true; _s.Save();
        if (_panWin is { } p) { p.Place(); ReopenPanadapterWindow(); } else OpenPanadapter(true);
    }

    /// <summary>Chiude la finestra del panadapter (sorgente cambiata che non parte).</summary>
    public void ClosePanadapterWindow() => _panWin?.Close();

    void ToggleBandmap()
    {
        _bandmapHidden = !_bandmapHidden;
        ApplyBandmapVisibility();
        if (!_bandmapHidden) ShowPanel(_spots);
        Toast(_bandmapHidden ? "Band map nascosta (Ctrl+A per mostrarla)" : "Band map visibile");
    }

    void ApplyBandmapVisibility()
    {
        // in una scheda si nasconde la scheda; in una colonna il riquadro stesso
        if (_spots.Parent is TabItem ti)
        {
            ti.IsVisible = !_bandmapHidden; _spots.IsVisible = true;
            if (_bandmapHidden && ti.Parent is TabControl tc && tc.SelectedItem == ti)
                tc.SelectedItem = tc.Items.OfType<TabItem>().FirstOrDefault(x => x != ti && x.IsVisible);
        }
        else
        {
            _spots.IsVisible = !_bandmapHidden;
            // band map in una colonna sua (disposizione grande): la colonna si chiude e il log si allarga
            if (_spots.Parent == _main && Grid.GetColumn(_spots) is int c && c < _main.ColumnDefinitions.Count)
            {
                _bandmapColWidth ??= _main.ColumnDefinitions[c].Width;
                _main.ColumnDefinitions[c].Width = _bandmapHidden ? new GridLength(0) : _bandmapColWidth.Value;
            }
        }
    }

    // ------------------------------------------------------------------ disposizione a zone scelte dall'utente
    /// <summary>Pannelli spostabili: chiave, nome, zona di serie.</summary>
    public static readonly (string Key, string Name, string Zone)[] Panels =
    {
        ("log", "Log", "C"), ("digital", "Testo RTTY/CW", "B"), ("qtc", "QTC", "B"), ("check", "Check partial", "R1"),
        ("score", "Punti", "R2"), ("spots", "Cluster", "L"), ("map", "Mappa", "R2"),
    };
    public static readonly (string Key, string Name)[] Zones =
    {
        ("L", "Sinistra"), ("C", "Centro"), ("B", "Centro in basso"), ("R1", "Destra in alto"), ("R2", "Destra in basso"), ("X", "Nascosto"),
    };

    public string ZoneOf(string panel) => _s.PanelZones.TryGetValue(panel, out var z) && Zones.Any(x => x.Key == z) ? z : Panels.First(p => p.Key == panel).Zone;

    Control PanelControl(string key) => key switch
    {
        "log" => _logBox, "digital" => _digital, "qtc" => _qtc, "check" => _check, "score" => _score, "spots" => _spots, _ => _map,
    };

    /// <summary>Le zone: una colonna a sinistra, il centro (sopra e sotto), una colonna a destra (sopra e sotto), con divisori.</summary>
    void BuildCustomLayout(bool digital, bool qtc)
    {
        // pannelli per zona (il testo digitale solo nei modi digitali o CW col decoder, il QTC solo nei contest che li hanno)
        var byZone = Zones.ToDictionary(z => z.Key, _ => new List<(string Key, string Name)>());
        foreach (var p in Panels)
        {
            if (p.Key == "digital" && !digital || p.Key == "qtc" && !qtc) continue;
            byZone[ZoneOf(p.Key)].Add((p.Key, p.Name));
        }
        Control? Zone(string z)
        {
            var l = byZone[z];
            if (l.Count == 0) return null;
            if (l.Count == 1) return PanelControl(l[0].Key);
            var tc = new TabControl { Padding = new Thickness(0) };
            foreach (var (k, n) in l) tc.Items.Add(new TabItem { Header = n, Content = PanelControl(k), FontSize = 12 });
            return tc;
        }
        Control? Stack(Control? top, Control? bottom, string rowsDef, Action<Grid> saved)
        {
            if (top == null) return bottom;
            if (bottom == null) return top;
            var g = new Grid { RowDefinitions = new RowDefinitions(rowsDef) };
            g.Children.Add(top);
            var sp = new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Height = 5, Background = Brushes.Transparent };
            sp.DragCompleted += (_, _) => saved(g);
            Grid.SetRow(sp, 1); g.Children.Add(sp);
            Grid.SetRow(bottom, 2); g.Children.Add(bottom);
            return g;
        }
        double share = Math.Clamp(_s.LayoutRightTopShare, 0.1, 0.9);
        var left = Zone("L");
        var center = Stack(Zone("C"), Zone("B"), _s.LogVisibleRows > 0 && ZoneOf("log") == "C" ? $"{LogRowsHeight(_s.LogVisibleRows)},5,*" : $"*,5,{Math.Max(80, _s.LayoutBottomH)}",
            g => { if (g.RowDefinitions[2].ActualHeight > 0 && _s.LogVisibleRows == 0) { _s.LayoutBottomH = g.RowDefinitions[2].ActualHeight; _s.Save(); } });
        var right = Stack(Zone("R1"), Zone("R2"), $"{share.ToString(CultureInfo.InvariantCulture)}*,5,{(1 - share).ToString(CultureInfo.InvariantCulture)}*",
            g => { double a = g.RowDefinitions[0].ActualHeight, b = g.RowDefinitions[2].ActualHeight; if (a + b > 0) { _s.LayoutRightTopShare = a / (a + b); _s.Save(); } });

        // colonne: sinistra | divisore | centro | divisore | destra (quelle vuote spariscono)
        var cols = new List<(Control c, string w, string id)>();
        if (left != null) cols.Add((left, Math.Max(150, _s.LayoutLeftW).ToString(CultureInfo.InvariantCulture), "L"));
        if (center != null) cols.Add((center, "*", "C"));
        if (right != null) cols.Add((right, Math.Max(150, _s.LayoutRightW).ToString(CultureInfo.InvariantCulture), "R"));
        if (center == null && cols.Count > 0) cols[^1] = (cols[^1].c, "*", cols[^1].id);   // senza centro l'ultima colonna prende il resto
        var defs = new List<string>();
        for (int i = 0; i < cols.Count; i++) { if (i > 0) defs.Add("5"); defs.Add(cols[i].w); }
        _main.ColumnDefinitions = new ColumnDefinitions(string.Join(",", defs));
        for (int i = 0; i < cols.Count; i++)
        {
            Grid.SetColumn(cols[i].c, i * 2); _main.Children.Add(cols[i].c);
            if (i == 0) continue;
            var sp = new GridSplitter { ResizeDirection = GridResizeDirection.Columns, Width = 5, Background = Brushes.Transparent };
            Grid.SetColumn(sp, i * 2 - 1); _main.Children.Add(sp);
            sp.DragCompleted += (_, _) =>
            {
                foreach (var (c, w, id) in cols)
                {
                    if (w == "*") continue;
                    double aw = _main.ColumnDefinitions[cols.FindIndex(x => x.id == id) * 2].ActualWidth;
                    if (id == "L") _s.LayoutLeftW = aw; else if (id == "R") _s.LayoutRightW = aw;
                }
                _s.Save();
            };
        }
    }

    public void RelayoutNow() { _layout = ""; ApplyLayout(Bounds.Width); }

    /// <summary>Ctrl+K / Alt+K: tastiera CW, come N1MM. Si scrive e i caratteri partono subito col PTT chiuso.</summary>
    void OpenCwKeyboard()
    {
        if (_mode == Mode.RTTY) { _digital.FocusFreeText(); return; }   // in RTTY: il riquadro del testo libero
        if (_mode != Mode.CW) { Toast("Tastiera CW: passa prima in CW"); return; }
        if (Services == null) return;
        _ = new CwKeyboardWindow(Services).ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => _call.Focus()));
    }


    // ------------------------------------------------------------------ contest e log
    /// <summary>Apre il log di un contest. Falso se non ci riesce: lo dice all'operatore, e resta aperto il log di prima coi suoi dati.</summary>
    public bool OpenContest(string id, string? file = null)
    {
        bool practice = PracticeLog.Is(id);
        var def = practice ? PracticeLog.Definition : _defs.FirstOrDefault(d => d.Id == id) ?? (string.IsNullOrEmpty(file) ? null : RulesOfLog(id, file)?.Def) ?? _defs.FirstOrDefault();   // un log tiene anche un contest tolto dalle regole nuove
        if (def == null) return false;
        if (string.IsNullOrEmpty(file) || !File.Exists(file) && _session?.Def.Id != id)
            file = practice ? PracticeFile : def.IsStationLog ? StationLogFor(file) : Path.Combine(Settings.LogDir, $"{def.Id}_{DateTime.UtcNow:yyyy}.yalog");
        if (def.IsStationLog && OrphanLog(file)) return false;
        var asked = file;   // la stazione si riconosce da questo: la copia per la prova può chiamarsi in un altro modo
        if (TrialProfile.On) { if (TrialLog(file) is not { } own) return false; file = own; }   // un log vero si apre in copia
        var rules = practice ? null : RulesOfLog(def.Id, file);   // quelle con cui il log è nato; il log di prova non ne ha
        if (rules != null) def = rules.Def;
        FlushUpdates();   // correzioni del log di adesso ancora da mandare alle altre postazioni
        bool other = _session is { } open && !string.Equals(open.FilePath, file, StringComparison.OrdinalIgnoreCase);
        if (other) _addWin?.Close();
        if (PaperOn && !string.Equals(_paperFile, file, StringComparison.OrdinalIgnoreCase)) PaperOff(newLog: true);
        var before = _s.ContestHeaders.GetValueOrDefault(def.Id); var wasStation = _s.Stations.Now;
        LogLock? logLock;
        if (practice) { if (!PracticeLog.Active) RememberLog(); PracticeLog.Active = true; }   // il blocco viene prima del log
        try
        {
            // i dati di base sono quelli scritti nel log; un log di prima, senza dati, prende quelli usati per ultimi e da qui se li tiene
            void Use(ContestHeader? h)
            {
                if (h != null) _s.ContestHeaders[def.Id] = h.Clone();
                var now = _s.UseContest(def.Id);
                // un altro operatore è di turno solo dove ognuno usa il suo nominativo
                _s.OwnCalls = OwnCalls.For(def, now.Call.Length > 0 ? now.Call : _s.GeneralCall) != null;
                if (!_s.OwnCalls && now.OnAir.Length > 0) { now.OnAir = ""; _s.UseContest(def.Id); }
            }
            var head = def.IsStationLog ? null : ContestSession.ReadHeader(file);
            _s.PutInUse(StationOfLog(def, asked, head?.Header));   // con più stazioni: quella con cui il log è nato
            Use(head?.Header);
            logLock = LockLog(file, out bool readOnly);
            _session = ContestSession.Open(def, _s.Station, _cty, file, readOnly, logLock, _logLock, head == null && !def.IsStationLog ? Use : null);
        }
        catch (Exception ex)
        {
            PracticeLog.Active = PracticeLog.Is(_session?.Def.Id);
            // il log di prima continua con la sua stazione e coi dati del suo contest
            _s.PutInUse(wasStation);
            if (before != null) _s.ContestHeaders[def.Id] = before; else _s.ContestHeaders.Remove(def.Id);
            if (_session != null) { _s.UseContest(_session.Def.Id); _s.OwnCalls = _session.OwnCalls != null; }
            Diagnostics.Write("Apertura del log", ex);
            var why = $"Non riesco ad aprire il log {Path.GetFileName(file)}: " + (LogLock.InUse(ex) ? "lo sta usando un altro programma (antivirus, copia nel cloud). Riprova fra poco" : ErrorText.Of(ex));
            Toast(why);
            // all'avvio non c'è un log di prima: l'avviso resta finché non si legge
            if (_session == null) Dispatcher.UIThread.Post(() => _ = new NoticeDialog("Log non aperto", why + ".\n\nAdesso non c'è nessun log aperto: riprova da File › Apri log.").ShowDialog(this));
            return false;
        }
        PracticeLog.Active = practice; ShowPractice();
        LogOpened(logLock);
        UseLogCountries(_session);
        var opened = _session; opened.OperatorsChanged += () => OperatorsFound(opened);
        CheckLogVersion(_session);   // prima di scriverci
        RulesOpened(_session, rules);
        if (!def.IsStationLog && _s.Station.Call.Length > 0) WriteHeader(_session, _s.HeaderForLog(def.Id));
        if (!string.Equals(_s.LastLogFile, file, StringComparison.OrdinalIgnoreCase)) { _copyOn = false; _copyFrom = null; }   // lo stesso log riaperto (cty.dat nuovo, dati cambiati) tiene l'elenco
        _session.Changed += () => Dispatcher.UIThread.Post(RefreshAll);
        // OPON vale per il log in cui è stato scritto: in un altro si ricomincia dal nominativo della stazione
        if (_s.CurrentOperator.Length > 0 && ContestStages.OtherLog(_s.LastLogFile, file)) { Toast($"Log cambiato: l'operatore non è più {_s.CurrentOperator} (OPON per indicarne uno)"); _s.CurrentOperator = ""; }
        _s.LastContest = def.Id; _s.LastLogFile = file; _s.LastLogSeen = File.Exists(file); _s.Save();
        if (!def.Modes.Contains(ModeGroup(_mode)) && def.Modes.Count > 0) _mode = ParseMode(def.Modes[0]);
        if (def.Bands.Count > 0 && !def.Bands.Contains(CurrentBand) && Band.FromName(StationBands.First(def.Bands, ChosenBands)!) is { } nb)
        {
            _freqKHz = AppServices.DefaultFreq(nb, _mode);
            Services?.SetFrequency(_freqKHz);
        }
        _map.Kind = MapKindFor(def);
        // gli spot si rivalutano (doppio / molt. / nuovo) quando il log cambia
        _session.Changed += () => Dispatcher.UIThread.Post(() => _spots.Render(CurrentBand));
        BuildExchangeFields(CallText); PrefillRst();   // campi uguali a quelli del contest di prima: il rapporto può essere dell'altro modo
        NewLogForOther();
        _layout = ""; ApplyLayout(Bounds.Width > 0 ? Bounds.Width : Width);
        RefreshAll();
        Services?.OnContestChanged();
        SayStation();
        OfferBackup();
        return true;
    }

    /// <summary>Scrive nominativo, categoria e gli altri dati nel log; se il file non si lascia scrivere lo dice, e si riprova col prossimo QSO.</summary>
    bool WriteHeader(ContestSession s, ContestHeader h)
    {
        try { s.SaveHeader(h); return true; }
        catch (Exception ex)
        {
            Diagnostics.Write("Dati del log", ex);
            Toast("Nominativo e categoria non ancora scritti nel log: " + (LogLock.InUse(ex) ? "il file lo sta usando un altro programma (antivirus, copia nel cloud)" : ErrorText.Of(ex)) + ". Riprovo col prossimo QSO");
            return false;
        }
    }

    static string ModeGroup(Mode m) => m switch { Mode.SSB or Mode.FM or Mode.AM => "SSB", Mode.CW => "CW", Mode.RTTY => "RTTY", Mode.FT8 => "FT8", Mode.FT4 => "FT4", _ => "DIGI" };
    static Mode ParseMode(string s) => s.ToUpperInvariant() switch { "CW" => Mode.CW, "SSB" or "PH" => Mode.SSB, "FM" => Mode.FM, "RTTY" or "RY" => Mode.RTTY, "PSK" => Mode.PSK, "FT8" => Mode.FT8, "FT4" => Mode.FT4, "MSK144" => Mode.MSK144, "JT6M" => Mode.JT6M, "FSK441" => Mode.FSK441, _ => Mode.DIGI };

    async Task PickContest(bool next30 = false)
    {
        var dlg = new ContestPicker(ContestDefinition.Offered(_defs), _s, _cty, next30);
        var id = await dlg.ShowDialog<string?>(this);
        if (id == ContestDefinition.StationLogId) await OpenStationLog();
        else if (id != null) await NewContest(id);
    }

    /// <summary>Un contest nuovo: prima la maschera coi dati di base, poi il suo file. Con Annulla resta aperto quello di prima.</summary>
    public async Task NewContest(string id)
    {
        if (_defs.FirstOrDefault(d => d.Id == id) is not { } def) return;
        using var hold = HoldNotices();   // dati, poi messaggi: bande, promemoria e modulo VHF vengono dopo
        var wasStation = _s.Stations.Now;
        for (string? pick = null; ;)   // si riapre coi dati della stazione scelta, o appena aggiunta
        {
            var d = new ContestHeaderDialog(_s, def.Id, def.Name, def, start: true, _cty, pick);
            bool ok = await d.ShowDialog<bool>(this);
            if (d.OtherStation is { } other) { pick = other; continue; }
            if (!ok) return;
            break;
        }
        try
        {
            var h = _s.HeaderForLog(def.Id);
            var file = FreeName(Path.Combine(Settings.LogDir, LogNames.NewLog(def.Id, h.Call, h.Locator, DateTime.UtcNow)));
            ContestSession.Create(file, def.Id, h);
            if (!OpenContest(def.Id, file)) { BackToStation(wasStation); return; }
        }
        catch (Exception ex) { BackToStation(wasStation); Diagnostics.Write("Nuovo log", ex); Toast("Non riesco a creare il file del log: " + ErrorText.Of(ex)); return; }
        await CheckMacros();
    }

    /// <summary>A ogni contest nuovo si controllano i messaggi dei suoi modi, prima di andare in onda.</summary>
    async Task CheckMacros()
    {
        if (_session is not { } s) return;
        var groups = ContestModes().Select(m => m is Mode.CW ? "CW" : m is Mode.SSB or Mode.FM or Mode.AM ? "SSB" : m is Mode.RTTY or Mode.PSK ? "RTTY" : "").Where(g => g.Length > 0).Distinct().ToList();
        if (groups.Count == 0) return;   // solo FT8 e simili: i messaggi li manda l'altro programma
        string Rst(Mode m) => m is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
        var w = new MacroCheckWindow(_s, s.Def.Name, groups, MacroGroup(), _s.EsmAskMissing && IsLocatorContest(s.Def), (m, t) => Expand(t, "DL1ABC", 1, Rst(m), m), m => Expand("{EXCH}", "DL1ABC", 1, Rst(m), m), YaContest.Core.Audio.SpokenNumber.InExchange(s.Engine, Mode.SSB));
        await w.ShowDialog(this);
        GuideMacrosSaved();
        if (w.WantAll is { } g) { await new MacroDialog(_s, g, 1, from: w.Target).ShowDialog<bool>(this); GuideMacrosSaved(); }
        _call.Focus();
    }

    static string FreeName(string file)
    {
        var f = file;
        for (int n = 2; File.Exists(f); n++) f = Path.Combine(Path.GetDirectoryName(file)!, $"{Path.GetFileNameWithoutExtension(file)}_{n}{Path.GetExtension(file)}");
        return f;
    }

    /// <summary>I dati di base sono cambiati dalle impostazioni: si scrivono nel log aperto, che si riapre (e cambia nome con loro).</summary>
    void HeaderChanged()
    {
        if (_session is not { } s) { if (LastLogGone()) _ = AskMissingLog(); else if (!_firstLog) OpenContest(_s.LastContest, _s.LastLogFile); return; }
        var file = s.FilePath;
        if (s.ReadOnly) { if (OpenContest(s.Def.Id, file)) Refused(); return; }   // i dati scritti nel log non si possono cambiare da qui
        if (!s.Def.IsStationLog)
        {
            var old = s.Header; OwnerCorrected(s, old); _s.UseContest(s.Def.Id);
            if (_s.Station.Call.Length > 0) { var h = _s.HeaderForLog(s.Def.Id); if (!WriteHeader(s, h)) { RefreshAll(); return; } file = RenameLog(s, old, h); }   // riaprire adesso riporterebbe i dati di prima
        }
        if (!OpenContest(s.Def.Id, file))
        {
            // il file ha già il nome nuovo: il log aperto continua in quello, non in un file vuoto col nome di prima
            if (file != s.FilePath) { s.MovedTo(file); LogOpened(LockLog(file, out _)); _s.LastLogFile = file; _s.Save(); }
            return;
        }
        WarnOldSentExchange();
    }

    /// <summary>Nominativo o locatore cambiati: il file che li porta nel nome li segue. Non in multi-operatore, dove il file è condiviso.</summary>
    string RenameLog(ContestSession s, ContestHeader? old, ContestHeader now)
    {
        var f = s.FilePath;
        if (old == null || _s.MultiOpEnabled || !File.Exists(f)) return f;
        string a = LogNames.Stem(s.Def.Id, old.Call, old.Locator) + "_", b = LogNames.Stem(s.Def.Id, now.Call, now.Locator) + "_", n = Path.GetFileName(f);
        if (a == b || !n.StartsWith(a, StringComparison.OrdinalIgnoreCase)) return f;
        var to = FreeName(Path.Combine(Path.GetDirectoryName(f)!, b + n[a.Length..]));
        try { LogNames.Move(f, to, ex => Diagnostics.Write("Nome del log", ex)); return to; }
        catch (Exception ex) { Diagnostics.Write("Nome del log", ex); return !File.Exists(f) && File.Exists(to) ? to : f; }   // mai un nome che non c'è: ripartirebbe da un log vuoto
    }

    /// <summary>Il log di stazione è sempre lo stesso file; con più stazioni ognuna ha il suo.</summary>
    string StationLogFile => Path.Combine(Settings.LogDir, _s.Stations.StationLogNow);

    void ShowSendLog()
    {
        if (PracticeRefused()) return;
        if (_session == null || _session.Log.Count == 0) { Toast("Il log è vuoto"); return; }
        if (Refused()) return;   // non si potrebbe segnare che cosa è già stato inviato
        if (_s.Station.Call.Length == 0) { Toast("Scrivi prima il tuo nominativo in Stazione"); return; }
        _ = new SendLogWindow(_session, _s).ShowDialog(this);
    }

    void CopyToStationLog()
    {
        if (_session == null || PracticeRefused() || _defs.FirstOrDefault(d => d.IsStationLog) is not { } def) return;
        if (_session.Def.IsStationLog) { Toast("Questo è già il log di stazione: apri prima il contest da copiare"); return; }
        if (_s.ManyStations && _session.Engine.Group == null && _s.Stations.Match(_s.Station.Call) != _s.Stations.Now)
        { Toast($"Il log è di {_s.Station.Call}, che non è nell'elenco delle stazioni: nel log di stazione di {_s.GeneralCall} i suoi QSO non vanno. Aggiungi la stazione e riapri il log"); return; }
        using var hold = YaContest.Core.Data.LogLock.TryTake(StationLogFile, out bool busy);
        if (busy) { Toast("Il log di stazione è aperto in un'altra copia di YA-CONTEST: chiudila e riprova"); return; }
        try
        {
            var st = _s.Station;
            if (_session.Engine.Group != null) { st = new StationInfo(); _s.HeaderFor(def.Id).ApplyTo(st, _s.GeneralStation()); }   // il nominativo del log di stazione, non quello di turno
            var share = OwnCalls.Share(_session.Engine, _session.Log.Where(q => q.Counts), st.Call);
            int n = new ContestSession(def, st, _cty, StationLogFile).CopyFromContest(_session), all = share.Qsos.Count;
            Toast($"Nel log di stazione: {n} QSO aggiunti" + (all > n ? $", {all - n} c'erano già" : "") + (share.Left.Length > 0 ? ". " + share.Left : ""));
        }
        catch (Exception ex) { Diagnostics.Write("Log di stazione", ex); Toast("Copia non riuscita: " + ErrorText.Of(ex)); }
    }

    /// <summary>Log di stazione: «Già collegato 3 volte, ultimo 12/11/2026 40 CW».</summary>
    string StationInfoLine(string call)
    {
        var old = _session!.Log.Where(q => q.Call == call).ToList();
        if (old.Count == 0) return "Mai collegato";
        var l = old.OrderByDescending(q => q.TimeUtc).First();
        return $"Già collegato {(old.Count == 1 ? "una volta" : old.Count + " volte")}, ultimo {l.TimeUtc:dd/MM/yyyy} {l.Band} {l.Mode}" + (l.Exch(1).Length > 0 ? $" ({l.Exch(1)})" : "");
    }

    async Task OpenLogFile()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions { Title = Lang.T("Apri log YA-CONTEST"), SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(Settings.LogDir), FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Log YA-CONTEST") { Patterns = new[] { "*.yalog" } } } });
        var f = files.FirstOrDefault()?.TryGetLocalPath();
        if (f != null) OpenLog(f);
    }

    void OpenLog(string f)
    {
        var ids = _defs.Select(d => d.Id).Append(PracticeLog.Id).ToList();
        var id = ContestSession.ReadHeader(f) is { } h && (ids.Contains(h.Contest) || RulesOfLog(h.Contest, f) != null) ? h.Contest : LogNames.ContestOf(f, ids);
        if (id == null) { Toast($"{Path.GetFileName(f)}: non riconosco di quale contest è questo log"); return; }
        OpenByHand(id, f);
    }

    public void RefreshAll()
    {
        if (_session == null) return;
        if (Bounds.Width > 0) ApplyLayout(Bounds.Width);   // dopo le impostazioni (es. decodificatore CW acceso/spento)
        var s = _session;
        _title.Text = $"{s.Def.Name} · {_s.Station.Call}" + (s.Def.Distance != null && _s.Station.Locator.Length > 0 ? $" · {_s.Station.Locator}" : "");
        Title = Trial.Titled($"YA-CONTEST — {(_s.ManyStations ? _s.Station.Call + " — " : "")}{s.Def.Name} — {Path.GetFileName(s.FilePath)}" + (s.ReadOnly ? " — SOLA LETTURA" : ""));
        var r = s.Score;
        RefreshRows(s, r); ShowGroup();
        _status.Text = $"QSO {r.Qsos}   Punti {r.Points:N0}" + (_session?.Def.Mults.Count > 0 ? $"   Molt. {r.Mults:0.#}" : "") + (r.Qtcs > 0 ? $"  QTC {r.Qtcs}" : "") + $"  Rate {Rate(10)}/h";
        _scoreStatus.Text = $"{r.Score:N0}";
        // nella striscia della radio: nei contest VHF l'ODX, in HF il punteggio (che allora non si ripete nella fascia)
        bool vhfDef = s.Def.Bands.Count > 0 && s.Def.Bands.All(b => ContestPicker.VhfBands.Contains(b));
        _odx.Text = vhfDef ? (r.OdxKm > 0 ? $"ODX {r.OdxCall} {r.OdxKm} km" : "") : $"{r.Score:N0}";
        _odx.FontSize = vhfDef ? 20 : 26;
        _scoreStatus.IsVisible = vhfDef;
        _score.Update(s, Rate(10), Rate(100), (_s.EdiSectionFor(s.Def.Id) + " " + _s.Category).Trim(), _s.AllowedHoursScore);
        _multWin?.Fill();
        _rateWin?.Fill();
        _map.Update(s, _s.Station.Locator); ShowBoardButton();
        _qtc.Refresh(); RefreshQtcButtons();
        RefreshRadio();
        OnCallChanged();
    }

    // righe della tabella del log: ricostruite solo se il log è cambiato, e dopo un QSO aggiunto in coda solo la riga nuova
    // (ricreare 500 righe del DataGrid a ogni QSO e a ogni aggiornamento della radio pesa sui PC vecchi)
    const int MaxRows = int.MaxValue;   // tutto il log si può scorrere (il DataGrid crea solo le righe visibili)
    ContestSession? _rowsSession;
    ScoreResult? _rowsScore;
    int _rowsLogCount, _rowsQtcCount;

    /// <summary>
    /// Colonne del log secondo lo scambio del contest: RST e progressivo inviati, poi un campo ricevuto per colonna
    /// (RST, progressivo, zona, IOTA…), i punti e i moltiplicatori nuovi (×2, ×3 se il QSO ne vale più d'uno).
    /// </summary>
    void BuildLogColumns(ContestDefinition? def)
    {
        _grid.Columns.Clear();
        void Col(string h, string b, double w) =>
            _grid.Columns.Add(new DataGridTextColumn { Header = h, Binding = new Binding(b), Width = w > 0 ? DataGridLength.Auto : new DataGridLength(1, DataGridLengthUnitType.Star), MinWidth = w > 0 ? w : 70 });
        // larghezze minime; le colonne si allargano da sole sul contenuto (UTC intero, IOTA EU-121…)
        Col("UTC", "Time", 76); Col("Banda", "Band", 46); Col("Modo", "Mode", 44); Col("Nominativo", "Call", 96);
        if (def != null && _session?.Engine.Group != null) Col("Operatore", "Op", 84);
        // inviato diviso come il ricevuto: RST tx, Nr tx e l'eventuale moltiplicatore che invio (IOTA, provincia, zona…);
        // il proprio locatore (uguale in tutti i QSO) non ha colonna
        var sentSpec = def?.SentFor("*") ?? new List<string> { "rst", "serial" };
        for (int i = 0; i < sentSpec.Count && i < LogRow.MaxFields; i++)
        {
            var k = sentSpec[i];
            if (k is "locator" or "locator4") continue;
            var h = k switch { "rst" => "RST tx", "serial" => "Nr tx", "cqzone" => "Zona tx", "ituzone" => "ITU tx", "province" => "Prov. tx", "asc" => "ASC tx", "iota" => "IOTA tx", "member" or "memberOpt" or "memberNm" => "Club tx", _ => k + " tx" };
            Col(h, $"S[{i}]", k == "rst" ? 52 : k == "serial" ? 50 : 56);
        }
        // campi ricevuti: per posizione, con le etichette di tutti i tipi di stazione (es. «Stato/Potenza»)
        var specs = def == null || def.Rcvd.Count == 0
            ? new List<List<ExchangeField>> { new() { new ExchangeField { Id = "rst", Kind = "rst", Label = "RST" }, new ExchangeField { Id = "nr", Kind = "serial", Label = "Nr" } } }
            : def.Rcvd.Values.ToList();
        int n = specs.Max(l => l.Count);
        for (int i = 0; i < n && i < LogRow.MaxFields; i++)
        {
            var labels = specs.Where(l => i < l.Count).Select(l => l[i].Kind == "rst" ? "RST rx" : l[i].Kind == "serial" ? "Nr rx" : l[i].Label.Length > 0 ? l[i].Label : l[i].Id)
                              .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            var h = string.Join("/", labels); if (labels.Count > 1) h = h.Replace("Provincia", "Prov.");   // ARI DX: «Prov./Nr rx», se no Pt esce a destra
            bool rst = specs.All(l => i >= l.Count || l[i].Kind == "rst");
            Col(h.Length > 18 ? h[..18] : h, $"R[{i}]", rst ? 52 : Math.Clamp(12 + 8 * Math.Max(h.Length, 5), 50, 130));
        }
        Col("Pt", "Points", 34);
        // contest senza moltiplicatori ma con bonus (IAC: quadrato nuovo) → la colonna dice il bonus
        bool bon = def?.Bonuses.Count > 0, mul = def == null || def.Mults.Count > 0;
        Col(bon && !mul ? "Bonus" : bon ? "Molt./Bonus" : "Molt.", "Mults", 0);
    }

    /// <summary>
    /// Log con le sole ultime N righe (Impostazioni › Righe del log): il log prende l'altezza di N righe e il resto va
    /// al testo ricevuto e alla cascata. 0 = divisione normale.
    /// </summary>
    string LogRowsDef(string normal) =>
        _s.LogVisibleRows > 0 ? $"{LogRowsHeight(_s.LogVisibleRows)},*" : normal;

    /// <summary>Altezza del log con N righe a vista, secondo il carattere scelto per il log.</summary>
    string LogRowsHeight(int rows)
    {
        double k = PanelFontScope.FactorFor("log");
        return Math.Round(34 * Math.Max(1, k) + rows * 21 * k + (_s.LogSearchBox ? FindHeight : 0)).ToString(CultureInfo.InvariantCulture);
    }

    void RefreshRows(ContestSession s, ScoreResult r)
    {
        if (!ReferenceEquals(s, _rowsSession)) { CloseSearch(); BuildLogColumns(s.Def); }
        if (ReferenceEquals(s, _rowsSession) && ReferenceEquals(r, _rowsScore)) return;
        if (ReferenceEquals(s, _rowsSession) && _rowsScore != null && r.Generation == _rowsScore.Generation && s.Log.Count >= _rowsLogCount && s.Qtcs.Count >= _rowsQtcCount)
        {
            // stesso calcolo completo, solo QSO aggiunti in coda (e non anteriori): in fondo alla tabella, in ordine di orario
            int from = _rows.Count;
            for (int i = _rowsLogCount; i < s.Log.Count; i++) _rows.Add(new LogRow(s.Log[i], s.Engine));
            for (int i = _rowsQtcCount; i < s.Qtcs.Count; i++) _rows.Add(new LogRow(s.Qtcs[i]));
            while (_rows.Count > MaxRows) _rows.RemoveAt(0);
            FoundAppended(from);
        }
        else
        {
            var chosen = ManyChosen ? Chosen().Select(x => x.Q.Id).ToList() : new List<long>();
            _rows.Clear();
            // QSO e QTC insieme, in ordine di tempo (a parità di minuto prima il QSO)
            foreach (var row in s.Log.Select(q => new LogRow(q, s.Engine)).Concat(s.Qtcs.Select(t => new LogRow(t))).OrderBy(x => x.Q.TimeUtc).TakeLast(MaxRows)) _rows.Add(row);
            RowsRebuilt(chosen);
        }
        bool added = s.Log.Count != _rowsLogCount || s.Qtcs.Count != _rowsQtcCount || !ReferenceEquals(s, _rowsSession);
        _rowsSession = s; _rowsScore = r; _rowsLogCount = s.Log.Count; _rowsQtcCount = s.Qtcs.Count;
        if (_rows.Count == 0 || !added || _found != null) return;   // con la ricerca aperta si resta dov'è
        _grid.ScrollIntoView(_rows[^1], null);
        // dopo molte righe insieme (importazione, apertura) la tabella non è ancora impaginata: si ripete a impaginazione finita
        Dispatcher.UIThread.Post(() => { if (_rows.Count > 0 && _found == null) _grid.ScrollIntoView(_rows[^1], null); }, DispatcherPriority.Background);
    }

    int Rate(int n)
    {
        if (_session == null) return 0;
        var last = _session.Mine.Where(q => q.Counts).OrderBy(q => q.TimeUtc).TakeLast(n).ToList();
        if (last.Count < 2) return 0;
        var span = (DateTime.UtcNow - last[0].TimeUtc).TotalHours;
        return span <= 0 ? 0 : (int)Math.Round(last.Count / Math.Max(span, 1.0 / 60));
    }

    /// <summary>Riduzione del rumore nella barra in basso: «NR 1,2 %» (CPU di RNNoise); "" = spenta.</summary>
    /// <summary>Stato del collegamento remoto IP-TRX-CTRL nella barra in basso (warn = banda larga sospesa o non collegato).</summary>
    public void SetRemoteStatus(string text, string? tip, bool warn)
    {
        _remoteStatus.Text = text;
        _remoteStatus.Res(TextBlock.ForegroundProperty, warn ? "YaBarAccent" : "YaBarMuted");
        ToolTip.SetTip(_remoteStatus, string.IsNullOrEmpty(text) ? null : tip);
    }

    /// <summary>Larghezza del filtro della radio nella barra in basso («Filtro 600 Hz»).</summary>
    public void SetFilterStatus(string text)
    {
        _filterStatus.Text = text;
        ToolTip.SetTip(_filterStatus, text.Length == 0 ? null : "Filtro di ricezione della radio. Clic o Ctrl+Maiusc+F: stretto / largo (larghezze in Impostazioni › Radio, keyer e audio)");
    }

    public void SetDenoiseStatus(string text, string? tip)
    {
        _nrStatus.Text = text;
        ToolTip.SetTip(_nrStatus, string.IsNullOrEmpty(text) ? null : tip);
    }

    /// <summary>Accende/spegne la riduzione del rumore (Ctrl+Maiusc+N); la prima volta spiega che si ascolta dal PC.</summary>
    void ToggleDenoise()
    {
        if (Services == null) return;
        bool turningOn = !_s.DenoiseOn;
        Services.ToggleDenoise();
        if (turningOn) ShowDenoiseNoticeOnce(this, _s);
    }

    /// <summary>Avviso una tantum: l'audio ripulito esce dal PC, non dalla radio.</summary>
    public static void ShowDenoiseNoticeOnce(Window owner, Settings s)
    {
        if (s.DenoiseNoticeShown) return;
        s.DenoiseNoticeShown = true; s.Save();
        _ = new NoticeDialog("Riduzione del rumore in SSB", DenoiseNotice).ShowDialog(owner);
    }

    public const string DenoiseNotice =
        "Per sentire l'audio ripulito ascolta con le CUFFIE o gli ALTOPARLANTI COLLEGATI AL PC (l'uscita scelta in Impostazioni › Radio, keyer e audio › Audio), " +
        "non con l'uscita audio della radio: l'altoparlante e la presa cuffie della radio continuano a dare l'audio originale, con tutto il rumore.\n\n" +
        "Abbassa il volume della radio (o togli le cuffie dalla radio) per non sentire i due audio insieme, sfasati di qualche decina di millisecondi.\n\n" +
        "La rete lavora solo in SSB, AM e FM; in CW, RTTY e digitali l'audio passa com'è. Con segnali molto deboli (sotto circa 5 dB di rapporto segnale/rumore) " +
        "toglie anche parte della voce: abbassa la miscela o spegnila (Ctrl+Maiusc+N).";

    /// <summary>Barra di stato dell'amplificatore (vuota se non c'è); rossa con un allarme.</summary>
    public void SetAmpStatus(string text, bool alarm = false)
    {
        _ampStatus.Text = text;
        _ampStatus.Res(TextBlock.ForegroundProperty, alarm ? "YaDupe" : "YaBarMuted");
        ToolTip.SetTip(_ampStatus, text.Length > 0 ? "Clic: OPER/STBY · Ctrl+clic: reset degli allarmi" + (Services?.SpePanelAvailable == true ? " · tasto destro: pannello" : "") : null);
    }

    public void SetRadio(double khz, Mode? mode)
    {
        if (PaperOn)
        {   // la radio si segue da parte: la riga resta su banda e modo scelti dall'operatore
            _rigNow = (khz, mode ?? _rigNow.Mode);
            Services?.RadioMoved(); Services?.PanFollowRig(); _panWin?.RigMoved(); Services?.SendVhfRig();
            return;
        }
        var oldBand = CurrentBand;
        _freqKHz = khz;
        if (mode != null && mode != _mode) { _mode = mode.Value; ApplyLayout(Bounds.Width); PrefillRst(); }
        RefreshRadio();
        // cambio di banda: doppio/molt. del nominativo in corso e bandmap valgono per la banda nuova
        if (CurrentBand != oldBand) { OnCallChanged(); _spots.Render(CurrentBand); TimesTick(); }
        else _spots.RigMoved();
        if (_line == 2) return;     // panadapter e modulo VHF sono della prima radio
        Services?.PanFollowRig();   // IC-7610: il centro dell'I/Q è la frequenza della radio
        _panWin?.RigMoved();
        Services?.SendVhfRig();     // panadapter nel modulo VHF: linea della radio subito al posto giusto
    }

    string _sentInfoKey = "";
    DispatcherTimer? _autoRotTimer;
    void RefreshRadio()
    {
        FollowMessages();
        // il progressivo da inviare dipende dalla banda (VHF) e dal modo (RST): si aggiorna solo quando cambiano
        _meInfo.Text = _session == null ? "" : $"{_session.Me.Call} {_session.Me.Locator}".Trim().ToUpperInvariant();
        var sk = CurrentBand + "|" + _mode + "|" + (_session?.Log.Count ?? 0);
        if (sk != _sentInfoKey) { _sentInfoKey = sk; UpdateSentInfo(); }
        // chi aspettava sentiva questa frequenza, in questo modo: altrove la coda non vale più
        if (!PaperOn && Stack.Check(_freqKHz, _mode, _run) is { } gone) { ShowStack(); Toast(gone + ": tolti i nominativi in attesa"); }
        CheckCqMove(); CheckStationMove();
        if (_visiting) return;      // da qui in giù è la finestra, che mostra la radio col fuoco
        Services?.RadioMoved();
        _freq.Text = PaperOn ? PaperFreqText : _freqKHz.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
        ShowCat(); ShowAntenna();
        _modeBtn.Content = _mode.ToString();
        _runBtn.Content = _run ? "RUN" : "S&P";
        _wpmText.Text = $"{_s.WpmNow} WPM";
        if (_wpmBox.IsVisible != (_mode == Mode.CW)) { _wpmBox.IsVisible = _mode == Mode.CW; _fitStrip(); }
        _tuneBtn.IsEnabled = Services?.CanTune ?? true;
        // TUNE: conto alla rovescia sul pulsante mentre la portante è accesa
        if (Services?.Tuning == true)
        {
            var left = Math.Max(0, (Services.TuneEndUtc - DateTime.UtcNow).TotalSeconds);
            _tuneBtn.Content = $"TUNE {Math.Ceiling(left):0}s";
            _tuneBtn.Res(Button.BackgroundProperty, "YaDupe");
            if (_tuneTimer == null) { _tuneTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) }; _tuneTimer.Tick += (_, _) => RefreshRadio(); _tuneTimer.Start(); }
        }
        else
        {
            _tuneBtn.Content = "TUNE";
            _tuneBtn.ClearValue(Button.BackgroundProperty);
            _tuneTimer?.Stop(); _tuneTimer = null;
        }
        _runBtn.Res(Button.BackgroundProperty, _run ? "YaMult" : "YaNewBg");
        if (_run) _runBtn.Foreground = Brushes.Black; else _runBtn.ClearValue(Button.ForegroundProperty);
        // stato della radio su due righe: la radio, poi PTT/CW/altro
        var rs = Services?.RadioStatus ?? "";
        int cut = rs.IndexOf(" · ", StringComparison.Ordinal);
        _radioInfo.Text = cut > 0 ? rs[..cut] + "\n" + rs[(cut + 3)..] : rs;
        ShowFKeys();
        SetBandStatus(_lastEv);
        ShowEsm(); ShowRule(); ShowCode(); ShowOther();
    }

    static string Short(string? s) => string.IsNullOrEmpty(s) ? "" : s.Length > 14 ? s[..14] + "…" : s;
    /// <summary>Quanti moltiplicatori diversi vale il nominativo (le voci di NewMults sono «Etichetta valore», una per regola).</summary>
    public static int MultCount(Evaluation ev) => ev.NewMults.Select(m => m.StartsWith("Extra ") ? m : m[..Math.Max(0, m.LastIndexOf(' '))]).Distinct().Count();

    /// <summary>File › Verifica del regolamento: ore e pause, 10 minuti, cambi di banda, QSO non ammessi, invio del log,
    /// poi l'elenco dei QSO da rivedere (non in MASTER.SCP, unici, zona diversa da quella attesa): doppio clic = modifica.</summary>
    void ShowRulesCheck()
    {
        if (_session == null) { Toast("Apri prima un contest"); return; }
        var s = _session;
        var cat = (_s.EdiSectionFor(s.Def.Id) + " " + _s.Category).Trim();
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 8, MaxWidth = 820 };
        var list = new ListBox { MaxHeight = 320, FontFamily = Ui.Mono, FontSize = 12 };
        var riskTitle = Ui.Text("", 14, true);
        var riskHint = Ui.Text("", 11, false, "YaMuted"); riskHint.TextWrapping = TextWrapping.Wrap;
        var rulesBox = new StackPanel { Spacing = 8 };
        var qtcTitle = Ui.Text("", 14, true);
        var qtcList = new ListBox { MaxHeight = 220, FontFamily = Ui.Mono, FontSize = 12 };
        bool hasQtc = s.Def.Qtc?.Enabled == true;
        var w = new Window { Title = "Verifica del regolamento", SizeToContent = SizeToContent.WidthAndHeight, MaxHeight = 760, WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = new ScrollViewer { Content = sp } };
        void Fill()
        {
            List<string> msgs;
            try { msgs = YaContest.Core.Contest.RulesChecker.Check(s.Engine, s.Log.ToList(), cat); }
            catch (Exception ex) { msgs = new List<string> { "Verifica non riuscita: " + ex.Message }; }
            rulesBox.Children.Clear();
            foreach (var m in msgs) { var t = Ui.Text("• " + m, 13); t.TextWrapping = TextWrapping.Wrap; rulesBox.Children.Add(t); }
            List<YaContest.Core.Contest.RiskyQso> risky;
            bool scp = Services?.ScpAvailable == true;
            try
            {
                risky = YaContest.Core.Contest.RiskyQsos.Find(s.Engine, s.Log.ToList(),
                    scp ? c => Services!.KnowsCall(c) == true : null, c => Services?.HistoryFor(c), Lists, _s.UnknownCountryWarn, _s.CallVariantWarn, LocatorCountries.Applies(s.Def) ? Services?.LocCountries : null);
            }
            catch (Exception ex) { risky = new(); Diagnostics.Write("RiskyQsos", ex); }
            riskTitle.Text = risky.Count == 0 ? "QSO da rivedere: nessuno" : $"QSO da rivedere: {risky.Count}";
            riskHint.Text = (scp ? "Nominativi non in MASTER.SCP, unici, zone diverse da quella attesa (call history, o cty.dat nei paesi con una zona sola), sigle fuori elenco accettate come scritte, paesi sconosciuti e stazioni collegate con e senza /P, /M, /QRP."
                                 : "MASTER.SCP non caricato: si segnalano tutti i nominativi unici, le zone diverse da quella attesa e le sigle fuori elenco accettate come scritte.")
                + " Doppio clic su una riga per correggere il QSO; i nominativi giusti restano come sono.";
            if (IsLocatorContest(s.Def)) riskHint.Text += " VHF: anche le distanze oltre il massimo plausibile per banda e modo, i locatori mai confermati, quelli che non tornano col paese e i QSO da completare.";
            list.ItemsSource = risky.Select(r => new ListBoxItem
            {
                Tag = r.Q.Id,
                Content = $"{r.Q.TimeUtc:dd HH:mm} {r.Q.Band,4} {r.Q.Mode,-4} {r.Q.Call,-12} {string.Join(" ", r.Q.RcvdExch),-10} {r.ReasonText}",
            }).ToList();
            list.IsVisible = risky.Count > 0;
            // WAE: serie di QTC da rivedere (ora fuori dal contest, nominativo non in MASTER.SCP, serie incompleta o numerata male, oltre 10 per stazione)
            if (hasQtc)
            {
                List<YaContest.Core.Contest.RiskyQtc> rq;
                try { rq = YaContest.Core.Contest.RiskyQtcs.Find(s.Engine, s.Log.ToList(), s.Qtcs.ToList(), scp ? c => Services!.KnowsCall(c) == true : null, s.StartOverrideUtc); }
                catch (Exception ex) { rq = new(); Diagnostics.Write("RiskyQtcs", ex); }
                qtcTitle.Text = s.Qtcs.Count == 0 ? "QTC: nessuno nel log" : rq.Count == 0 ? $"QTC da rivedere: nessuno ({s.Qtcs.Count} QTC)" : $"QTC da rivedere: {rq.Count} serie";
                qtcList.ItemsSource = rq.Select(r => new ListBoxItem
                {
                    Content = new TextBlock { TextWrapping = TextWrapping.Wrap, MaxWidth = 780,
                        Text = $"{r.First.TimeUtc:dd HH:mm} {r.First.Band,4} QTC {r.First.Group,-6} {(r.First.Sent ? "a " : "da")} {r.Other,-10} {r.ReasonText}" },
                }).ToList();
                qtcList.IsVisible = rq.Count > 0;
            }
        }
        list.DoubleTapped += (_, _) =>
        {
            if (list.SelectedItem is not ListBoxItem { Tag: long id }) return;
            var q = s.Log.FirstOrDefault(x => x.Id == id);
            if (q == null) return;
            if (Refused()) return;
            var dlg = new QsoEditDialog(q, s);
            _ = dlg.ShowDialog(w).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
            {
                var nq = s.Log.FirstOrDefault(x => x.Id == id);
                if (nq != null && dlg.Changed) Services?.OnQsoUpdated(nq);
                s.Rescore();
                Fill();
            }));
        };
        sp.Children.Add(Ui.Text($"{s.Def.Name} · categoria {_s.Category}", 15, true));
        sp.Children.Add(rulesBox);
        if (s.Def.RulesUrl.Length > 0) sp.Children.Add(Ui.Text("Regolamento: " + s.Def.RulesUrl, 11, false, "YaMuted"));
        sp.Children.Add(riskTitle); sp.Children.Add(riskHint); sp.Children.Add(list);
        if (hasQtc) { sp.Children.Add(qtcTitle); sp.Children.Add(qtcList); }
        Fill();
        w.Res(BackgroundProperty, "YaPanel");
        _ = w.ShowDialog(this);
    }

    void OpenMacros(int key, bool run = true, MessageSource from = MessageSource.General) => _ = new MacroDialog(_s, key > 0 ? MacroGroup() : null, key, run, from).ShowDialog<bool>(this).ContinueWith(_ => Dispatcher.UIThread.Post(RefreshRadio));

    /// <summary>Tasto destro su una macro: popup di quella sola macro, nella serie in uso; «Tutte le macro…» apre la finestra completa.</summary>
    async void OpenMacroPopup(int key)
    {
        bool run = _run || key > 12;   // i messaggi dei QTC sono una serie sola
        var from = SourceOf(key, run);   // si apre la serie da cui viene il messaggio
        while (true)
        {
            var p = new MacroPopup(_s, MacroGroup(), key, run, from);
            await p.ShowDialog(this);
            RefreshRadio();
            if (p.WantFrom is { } other) { from = other; continue; }
            if (p.WantRun) { run = true; continue; }
            if (p.WantAll) OpenMacros(key, run, from);
            return;
        }
    }

    string MacroGroup() => _mode is Mode.CW ? "CW" : _mode is Mode.SSB or Mode.FM or Mode.AM ? "SSB" : "RTTY";

    /// <summary>Modi del contest aperto; «DIGI» vale come RTTY e PSK.</summary>
    /// <summary>Modi del contest, ristretti a quelli scelti in «Dati e categoria di questo contest» (se scelti).</summary>
    internal List<Mode> ContestModes()
    {
        var all = AllContestModes(_session?.Def);
        var pick = _session == null ? null : _s.ContestHeaders.GetValueOrDefault(_session.Def.Id)?.Modes;
        var sel = pick is { Count: > 0 } ? all.Where(m => pick.Contains(m.ToString(), StringComparer.OrdinalIgnoreCase)).ToList() : all;
        return sel.Count > 0 ? sel : all;
    }

    /// <summary>Tutti i modi ammessi dal contest; nei contest VHF «DIGI» vuol dire FT8, FT4 e i modi del meteor scatter (MSK144, JT6M, FSK441).</summary>
    public static List<Mode> AllContestModes(ContestDefinition? def)
    {
        var modes = new List<Mode>();
        bool vhf = def != null && def.Bands.Count > 0 && def.Bands.All(b => ContestPicker.VhfBands.Contains(b));
        foreach (var m in def?.Modes ?? new List<string> { "CW" })
        {
            if (m.Equals("DIGI", StringComparison.OrdinalIgnoreCase))
            {
                if (vhf) modes.AddRange(new[] { Mode.FT8, Mode.FT4, Mode.MSK144, Mode.JT6M, Mode.FSK441 });
                else { modes.Add(Mode.RTTY); modes.Add(Mode.PSK); }
            }
            else modes.Add(ParseMode(m));
        }
        modes = modes.Distinct().ToList();
        if (modes.Count == 0) modes.Add(Mode.CW);
        return modes;
    }

    /// <summary>Bande del contest, ristrette a quelle scelte per questo contest (se scelte) e a quelle di questa postazione.</summary>
    List<string> ContestBands() => PaperOn ? PickedBands() : StationBands.Visible(PickedBands(), ChosenBands, CurrentBand);

    /// <summary>Come <see cref="ContestBands"/>, anche quelle che questa postazione non usa.</summary>
    internal List<string> PickedBands()
    {
        if (_session == null) return new();
        var pick = _s.ContestHeaders.GetValueOrDefault(_session.Def.Id)?.Bands;
        var sel = pick is { Count: > 0 } ? _session.Def.Bands.Where(b => pick.Contains(b, StringComparer.OrdinalIgnoreCase)).ToList() : _session.Def.Bands.ToList();
        return sel.Count > 0 ? sel : _session.Def.Bands.ToList();
    }

    /// <summary>Passo in Hz della cifra alla posizione data (0..1) di una frequenza in kHz come «21074.00».</summary>
    public static double DigitStepHz(string text, double pos)
    {
        int dot = text.IndexOf('.'); if (dot < 0) return 10;
        int i = Math.Clamp((int)(pos * text.Length), 0, text.Length - 1);
        if (i == dot) i++;
        return Math.Round(1000 * Math.Pow(10, i < dot ? dot - 1 - i : dot - i));
    }

    /// <summary>Modo successivo del contest; col pulsante (withRtty) in HF si passa anche da RTTY quando il contest non lo prevede.</summary>
    void CycleMode(int dir = 1, bool withRtty = false)
    {
        var modes = ContestModes().ToList();
        bool extra = withRtty && !modes.Contains(Mode.RTTY) && _freqKHz < 30000 && modes.Any(m => m is Mode.CW or Mode.SSB);
        if (extra) modes.Add(Mode.RTTY);
        var i = modes.IndexOf(_mode);
        var next = modes[((i + dir) % modes.Count + modes.Count) % modes.Count];
        ChangeMode(next);
        if (_session?.Engine.ModeWarning(next) is { } bad) Toast(bad);
    }

    /// <summary>Alt+F1/Alt+F2 come QARTest: banda successiva/precedente fra quelle del contest.</summary>
    void StepBand(int dir)
    {
        if (_session == null || _session.Def.Bands.Count == 0) return;
        var bands = ContestBands();
        var i = bands.IndexOf(CurrentBand);
        var nb = bands[i < 0 ? 0 : ((i + dir) % bands.Count + bands.Count) % bands.Count];
        GoBand(nb);
    }

    void ChangeMode(Mode m)
    {
        _mode = m;
        if (!PaperOn) Services?.SetMode(_mode);
        _layout = ""; ApplyLayout(Bounds.Width);
        RefreshRadio(); BuildExchangeFields(CallText); PrefillRst();
    }

    static readonly int[] LogRowOptions = { 0, 5, 10, 15, 20 };
    MenuItem? _rowsItem;

    static string RowsLabelFor(int n) => $"Righe del log: {(n > 0 ? $"ultime {n}" : "tutte")} — cambia";

    /// <summary>Quante righe del log tenere a vista (0 = tutte): il resto della colonna va a testo e cascata.</summary>
    void SetLogRows(int n)
    {
        _s.LogVisibleRows = n; _s.Save();
        if (_rowsItem != null) _rowsItem.Header = RowsLabelFor(n);
        ApplyLayout(Bounds.Width);
        if (Shown.Count > 0) _grid.ScrollIntoView(Shown[^1], null);
    }

    /// <summary>Tasto destro sul log: quante righe vedere, modifica e cancellazione del QSO selezionato.</summary>
    void LogMenu()
    {
        var menu = new ContextMenu();
        var head = new MenuItem { Header = "Righe del log a vista", IsEnabled = false };
        menu.Items.Add(head);
        foreach (var n in LogRowOptions)
        {
            int nn = n;
            var it = new MenuItem { Header = (n == _s.LogVisibleRows ? "● " : "   ") + (n > 0 ? $"ultime {n}" : "tutte (riempie lo spazio)") };
            it.Click += (_, _) => SetLogRows(nn);
            menu.Items.Add(it);
        }
        menu.Items.Add(new Separator());
        if (ManyChosen)
        {
            int n = Chosen().Count(r => r.T == null);
            var fix = new MenuItem { Header = $"Correggi insieme i {n} QSO scelti…", IsEnabled = n > 0 }; fix.Click += (_, _) => CorrectChosen(); menu.Items.Add(fix);
            menu.Open(_grid); return;   // le altre voci lavorano su una riga sola
        }
        bool isQtc = (_grid.SelectedItem as LogRow)?.T != null;
        var ed = new MenuItem { Header = isQtc ? "Modifica QTC selezionato" : "Modifica QSO selezionato", IsEnabled = _grid.SelectedItem != null }; ed.Click += (_, _) => EditSelected(); menu.Items.Add(ed);
        var del = new MenuItem { Header = isQtc ? "Cancella QTC selezionato" : "Cancella QSO selezionato", IsEnabled = _grid.SelectedItem != null }; del.Click += (_, _) => DeleteSelected(); menu.Items.Add(del);
        var xq = new MenuItem { Header = (_grid.SelectedItem as LogRow)?.Q.XQso == true ? "Conta di nuovo il QSO selezionato" : "Non contare il QSO selezionato (X-QSO)", IsEnabled = _grid.SelectedItem != null && !isQtc };
        xq.Click += (_, _) => ToggleXQso(); menu.Items.Add(xq);
        if (!isQtc && (_grid.SelectedItem as LogRow)?.Q is { LocUnconfirmed: true } lq)
        {
            var lc = new MenuItem { Header = "Locatore confermato" }; lc.Click += (_, _) => ConfirmLocator(lq); menu.Items.Add(lc);
        }
        if (!isQtc && (_grid.SelectedItem as LogRow)?.Q is { } nq && CodeItem(nq) is { } ci) menu.Items.Add(ci);
        if (!isQtc && (_grid.SelectedItem as LogRow)?.Q is { } cq) foreach (var mi in CallExceptionItems(cq.Call)) menu.Items.Add(mi);
        if (!isQtc && (_grid.SelectedItem as LogRow)?.Q is { } rq && Services is { } sv)
        {
            var file = sv.RecordingOf(rq);
            if (file != null || _s.RecOn)
            {
                menu.Items.Add(new Separator());
                var play = new MenuItem { Header = sv.Replaying ? "■ Ferma il riascolto" : "▶ Riascolta questo QSO", IsEnabled = sv.Replaying || file != null };
                play.Click += (_, _) => { if (sv.Replaying) sv.StopReplay(); else sv.Replay(rq); }; menu.Items.Add(play);
                var dir = new MenuItem { Header = "Apri la cartella delle registrazioni", IsEnabled = file != null };
                dir.Click += (_, _) => OpenFolder(System.IO.Path.GetDirectoryName(file!)!); menu.Items.Add(dir);
            }
        }
        menu.Open(_grid);
    }

    /// <summary>Tasto destro sul pulsante del modo: tutti i modi, anche quelli che il contest non prevede.</summary>
    void ModeMenu()
    {
        var menu = new ContextMenu();
        foreach (var m in new[] { Mode.CW, Mode.SSB, Mode.RTTY, Mode.PSK, Mode.FT8, Mode.FT4, Mode.FM, Mode.MSK144, Mode.JT6M, Mode.FSK441 })
        {
            var mm = m;
            var it = new MenuItem { Header = (m == _mode ? "● " : "   ") + m + (_session?.Engine is not { } eng ? "" : eng.ModeWarning(m) != null ? "   (non previsto dal regolamento: QSO a 0 punti)"
                : eng.BandWarning(CurrentBand) == null && eng.NotAllowed(CurrentBand, m, DateTime.UtcNow) != null ? $"   (non ammesso a {BandTimes.Name(CurrentBand)}: solo un avviso)" : "") };
            it.Click += (_, _) => ChangeMode(mm);
            menu.Items.Add(it);
        }
        menu.Open(_modeBtn);
    }

    /// <summary>Visualizza › Tema: i sei temi di NBMODES-IC8TEM e i tre di YA-CONTEST, segno sul tema in uso, cambio dal vivo.</summary>
    MenuItem ThemeMenu()
    {
        var sub = new MenuItem { Header = "Tema" };
        var items = new List<MenuItem>();
        var source = new List<object>();
        foreach (var t in Themes.All)
        {
            var key = t.Key;
            if (key == "Arancione") source.Add(new Separator());   // dopo i sei di NBMODES, i tre di YA-CONTEST
            var it = new MenuItem { Header = t.Key + (t.IsDark ? "  (scuro)" : ""), ToggleType = MenuItemToggleType.Radio, GroupName = "ya-theme", IsChecked = key == Themes.Current.Key };
            it.Click += (_, _) => { SetTheme(key); foreach (var m in items) m.IsChecked = ReferenceEquals(m, it); };
            items.Add(it);
            source.Add(it);
        }
        sub.ItemsSource = source;
        return sub;
    }

    /// <summary>Lingua delle finestre: le lingue con la traduzione completa. La scelta vale dal prossimo avvio.</summary>
    MenuItem LanguageMenu()
    {
        var sub = new MenuItem { Header = "Lingua / Language" };
        var items = new List<MenuItem>();
        foreach (var (code, name) in Lang.Available())
        {
            var it = new MenuItem { Header = name, ToggleType = MenuItemToggleType.Radio, GroupName = "ya-lang", IsChecked = code == Lang.Code };
            it.Click += (_, _) =>
            {
                foreach (var m in items) m.IsChecked = ReferenceEquals(m, it);
                _s.Language = code; _s.Save();
                // l'avviso è già nella lingua scelta
                if (code != Lang.Code) _ = new NoticeDialog("YA-CONTEST", Lang.In(code, "Lingua cambiata: chiudi e riapri il programma per vedere tutte le finestre nella nuova lingua.")).ShowDialog(this);
            };
            items.Add(it);
        }
        sub.ItemsSource = items;
        return sub;
    }

    void SetTheme(string key)
    {
        _s.Theme = Themes.Normalize(key);
        Themes.Apply(_s.Theme);
        _s.Save();
    }

    // ------------------------------------------------------------------ inserimento
    void BuildExchangeFields(string call)
    {
        if (_session == null) return;
        var fields = _session.Engine.FieldsFor(call.Length >= 2 ? call : "XX0XX", _exch.Select(t => t.Text ?? "").ToArray());
        if (_exch.Count == fields.Count && _exch.Select(t => t.Tag as string).SequenceEqual(fields.Select(f => f.Id))) return;
        int line = _line;
        var old = _exch.Select(t => t.Text).ToList();
        _exchPanel.Children.Clear(); _exch.Clear();
        // prima quello che invio: RST tx, numero e altri dati (in grassetto), poi quello che ricevo
        if (_sentRstBox.FontFamily != Ui.Mono) { _sentRstBox.FontFamily = Ui.Mono; StyleInput(_sentRstBox); _sentRstBox.GotFocus += (_, _) => { if (Reach(line)) InLine(line, LeaveLine); }; ToolTip.SetTip(_sentRstBox, "Rapporto che trasmetti: si può cambiare (es. QSO misto CW/SSB)"); }
        // l'RST tx resta lo stesso controllo: va staccato dal riquadro di prima (DL → SP nello SP DX RTTY cambia i campi)
        if (_sentRstBox.Parent is Panel oldParent) oldParent.Children.Remove(_sentRstBox);
        _exchPanel.Children.Add(Labeled("RST tx", _sentRstBox));
        _exchPanel.Children.Add(_sentInfo);
        UpdateSentInfo();
        foreach (var f in fields)
        {
            var tb = new TextBox { FontFamily = Ui.Mono, FontSize = 20, Height = 38, Width = f.Kind switch { "rst" => 64, "serial" => 76, "locator" => 112, "iota" => 100, "ituzone" when f.Hq => 88, "cqzone" or "ituzone" => 64, "ref" => 170, _ => 96 }, Tag = f.Id };
            StyleInput(tb);
            if (f.Kind == "serial")
                tb.TextChanged += (_, _) => InLine(line, () =>
                {
                    // numeri abbreviati mentre si scrive: «ttn» → «009» (N = 9, T/O = 0, A = 1)
                    var t = tb.Text ?? "";
                    if (t.Length == 0 || t.All(char.IsDigit)) return;
                    var n = EntryLine.SerialTyped(t, _s.CutNumbers, _txWait);
                    if (n != t) { int caret = tb.CaretIndex; tb.Text = n; tb.CaretIndex = Math.Min(caret, n.Length); }
                });
            tb.TextChanged += (_, _) => InLine(line, () => { MarkProposed(tb); OnExchangeChanged(); ShowEsm(); });
            tb.GotFocus += (_, _) => { if (Reach(line)) InLine(line, () => { LeaveLine(); ShowEsm(); }); };
            if (f.Kind is "locator" or "locator4") tb.TextChanged += (_, _) => _check.UpdateLocator(tb.Text ?? "");
            _exch.Add(tb);
            var lab = f.Label.Length > 0 ? f.Label : f.Id;
            if (f.Kind == "rst") lab = "RST rx"; else if (f.Kind == "serial") lab = lab + " rx";
            _exchPanel.Children.Add(Labeled(lab, tb));
        }
        PrefillRst();
    }

    /// <summary>Progressivo e altri dati che invio (provincia, zona…), in grassetto accanto all'RST tx.</summary>
    void UpdateSentInfo()
    {
        _sentInfo.Children.Clear();
        if (_session == null) return;
        var spec = _session.Def.SentFor("*");
        var toks = _session.Engine.SentExchange(NextNr(CurrentBand), _mode).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < toks.Length; i++)
        {
            var kind = i < spec.Count ? spec[i] : "";
            if (kind is "rst" or "locator" or "locator4") continue;   // l'RST ha la sua casella; il proprio locatore non serve vederlo
            var label = kind switch { "serial" => "Nr tx", "province" => "Prov. tx", "asc" => "ASC tx", "cqzone" => "Zona CQ tx", "ituzone" => "Zona ITU tx", "member" or "memberOpt" or "memberNm" => "Club tx", "" => "tx", _ => kind + " tx" };
            var t = new TextBlock { Text = toks[i], FontFamily = Ui.Mono, FontSize = 20, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 6, 4, 0) };
            t.Res(TextBlock.ForegroundProperty, "YaMult");
            _sentInfo.Children.Add(Labeled(label, t));
        }
    }

    void PrefillRst()
    {
        if (_session == null) return;
        if (string.IsNullOrEmpty(_sentRstBox.Text) || (_sentRstBox.Text is "59" or "599" && _sentRstBox.Text != SentRstDefault)) _sentRstBox.Text = SentRstDefault;
        UpdateSentInfo();
        var fields = _session.Engine.FieldsFor(CallText.Length >= 2 ? CallText : "XX0XX");
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind != "rst") continue;
            var want = _mode is Mode.SSB or Mode.FM or Mode.AM ? "59" : "599";
            // vuoto, o rimasto col rapporto di serie dell'altro modo (cambio di modo): si rimette quello giusto
            if (string.IsNullOrEmpty(_exch[i].Text) || (_exch[i].Text is "59" or "599" && _exch[i].Text != want)) _exch[i].Text = want;
        }
    }

    void OnCallChanged()
    {
        if (_cqLoop && !string.IsNullOrWhiteSpace(_call.Text)) StopCqLoop();   // qualcuno ha risposto: il CQ automatico si ferma
        // con minuscole Ui.Upper riscrive subito il testo in maiuscolo e l'evento torna: si lavora una volta sola
        var raw = _call.Text is { } typed ? typed : "";
        if (raw != raw.ToUpperInvariant()) return;
        _lineSeen = raw; ShowLine();
        var call = CallText.Trim().ToUpperInvariant();
        if (_taken != null && call.Length > 0 && !EntryLine.SameStation(_taken.Call, call)) _taken = null;   // un'altra stazione; svuotato per riscriverlo è ancora lei
        _place.Typed(call, _freqKHz, CurrentBand, _mode, _run, DateTime.UtcNow);
        ShowDecodedHint(); CallTyped(call); Services?.AutoTyped(call);
        if (_session == null) return;
        BuildExchangeFields(call);
        if (!_visiting) { _check.Update(call); if (_qtc.Active) _qtc.Refresh(); }
        _qrzCts?.Cancel(); _qrzCts = null; _info3.Text = "";
        if (call.Length < 3) { _info1.Text = ActivationLine(); _info2.Text = ""; _lastEv = null; if (!_visiting) { SetBandStatus(null); _map.SetCurrent(0, 0); } _call.Res(TextBox.ForegroundProperty, "YaText"); return; }
        PrefillZones(call);
        var ev = _session.Engine.Evaluate(Candidate(), _session.Log);
        var parts = new List<string>();
        if (ev.Country.Length > 0) parts.Add(ev.Country);
        if (ev.Continent.Length > 0) parts.Add(ev.Continent);
        if (ev.CqZone > 0) parts.Add($"zona CQ {ev.CqZone}");
        if (ev.DistanceKm is int km) parts.Add($"{km:N0} km");
        if (ev.Azimuth is int az) parts.Add($"{az}°");
        else if (NoDirection(ev)) parts.Add(NoDirectionText);
        _info1.Text = _info1Base = string.Join(" · ", parts);
        ShowEvaluation(ev);
        _lastEv = ev;
        // rotazione automatica (Impostazioni › Rotori d'antenna): dopo 1,2 s senza scrivere, verso il locatore noto
        if (_visiting) { }
        else if (_taken != null) _autoRotTimer?.Stop();   // ripresa dai «Da finire»: l'antenna si gira solo dal tasto destro
        else if (ev.Azimuth is int azNow && Services?.AutoRotateWanted(azNow) == true)
        {
            _autoRotTimer?.Stop();
            _autoRotTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
            _autoRotTimer.Tick += (_, _) => { _autoRotTimer?.Stop(); if (_lastEv?.Azimuth is int a) Services?.AutoRotate(a); };
            _autoRotTimer.Start();
        }
        if (!_visiting) { SetBandStatus(ev); _map.SetCurrent(ev.CqZone, ev.ItuZone); }
        PrefillKnown(call);
        PrefillLocator(call);
        PrefillIota(call);
        UpdateIotaInfo(call);
        if (Services != null && _s.QrzLookup && call.Length >= 3)
        {
            // dopo una pausa di scrittura, per non chiedere a QRZ ogni lettera
            var cts = _qrzCts = new CancellationTokenSource(); int line = _line;
            var svc = Services;
            _ = Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(800, cts.Token);
                    var txt = await svc.QrzInfoAsync(call, cts.Token);
                    Dispatcher.UIThread.Post(() => InLine(line, () => { if (!cts.IsCancellationRequested && CallText.Trim().ToUpperInvariant() == call) _info3.Text = txt; }));
                }
                catch { }
            });
        }
    }

    /// <summary>VHF: il campo locatore vuoto si compila col locatore noto (log, call history, banche dati), come QARTest.</summary>
    void PrefillLocator(string call)
    {
        if (_session == null) return;
        var fields = _session.Engine.FieldsFor(call);
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind is not ("locator" or "locator4") || !string.IsNullOrEmpty(_exch[i].Text)) continue;
            var loc = Services?.KnownLocator(call);
            if (loc == null) return;
            Propose(_exch[i], fields[i].Kind == "locator4" ? loc[..4] : loc);
        }
    }

    /// <summary>Campi vuoti compilati con lo scambio già dato in questo contest, poi con la call history. Un valore proposto e non confermato segue il nominativo: se cambia, si aggiorna o si toglie.</summary>
    void PrefillKnown(string call)
    {
        if (_session == null || Services == null) return;
        var fields = _session.Engine.FieldsFor(call);
        var vals = Services.KnownFor(call, fields);
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind == "rst") continue;
            var tb = _exch[i];
            var cur = tb.Text ?? "";
            // zone e IOTA proposte hanno la loro regola (cty.dat, riferimento atteso): qui solo se il campo è vuoto
            bool own = fields[i].Kind is not ("cqzone" or "ituzone" or "iota") && IsProposed(tb);
            if (cur.Length > 0 && !own) continue;
            var val = AskedLocator(call, fields[i].Kind) ?? vals[i];   // il locatore dato in chat vale più di quello delle banche dati
            if (cur.Length > 0 || val.Length > 0) Propose(tb, val);
        }
    }

    /// <summary>Seconda riga sotto i campi (doppio / nuovo moltiplicatore / punti, avvisi del regolamento) e colore del nominativo.</summary>
    void ShowEvaluation(Evaluation ev)
    {
        _info2.Text = ev.IsDupe ? "DOPPIO su questa banda" : ev.NewMults.Count > 0 ? "Nuovo moltiplicatore: " + string.Join(", ", ev.NewMults) : $"Nuovo · {ev.Points} punti";
        if (_session?.Def.IsStationLog == true)
            _info2.Text = StationInfoLine(CallText.Trim().ToUpperInvariant()) + (ev.NewMults.Count > 0 ? " · paese nuovo su questa banda" : "");
        // come N1MM: verde se il nominativo vale due o più moltiplicatori diversi (es. paese e zona), rosso se ne vale uno
        int mc = ev.IsDupe ? 0 : MultCount(ev);
        var multColor = mc >= 2 ? "YaMult2" : mc == 1 ? "YaMult1" : null;
        _info2Res = ev.IsDupe ? "YaDupe" : multColor ?? "YaNew";
        _call.Res(TextBox.ForegroundProperty, multColor ?? "YaText");
        if (_session != null)
        {
            // WAE: quanto vale il moltiplicatore nuovo su questa banda (+4 molt. sugli 80) e i QTC con la stazione
            var wl = _session.Engine.MultWeightLabel(ev);
            if (wl.Length > 0) _info2.Text += " · " + wl;
            var ql = YaContest.Core.Contest.QtcRules.EntryLine(_session.Engine, _session.Qtcs, CallText.Trim().ToUpperInvariant());
            if (ql.Length > 0) _info2.Text += "   " + ql;
        }
        var banner = RuleNow();   // già scritto nella riga sopra
        var rules = ev.RuleWarnings.Where(w => w != banner).ToList();
        if (rules.Count > 0)
        {
            // regolamento: QSO non ammesso o fuori segmento (si può registrare lo stesso)
            _info2.Text = "⚠ " + string.Join(" · ", rules) + "   " + _info2.Text;
            _info2Res = "YaMult";
        }
        _info2.Res(TextBlock.ForegroundProperty, _info2Res);
        _info2Base = _info2.Text;
    }

    void OnExchangeChanged()
    {
        if (_session == null || CallText.Length < 3) return;
        var ev = _session.Engine.Evaluate(Candidate(), _session.Log);
        // lo scambio può cambiare punti e moltiplicatori (IOTA, provincia, locatore...): si aggiorna la seconda riga
        ShowEvaluation(ev);
        _lastEv = ev;
        SetBandStatus(ev);
        if (ev is { DistanceKm: int km, Azimuth: int az }) _info1.Text = _info1Base = $"{ev.Country} · {km:N0} km · {az}° · {ev.Points} punti";
        else if (NoDirection(ev)) _info1.Text = _info1Base = $"{ev.Country} · {NoDirectionText} · {ev.Points} punti";
        UpdateIotaInfo(CallText.Trim().ToUpperInvariant());
        ShowLine();
    }

    /// <summary>Da 50 MHz in su senza locatore la direzione non si sa: si dice, invece di puntare al centro del paese.</summary>
    bool NoDirection(Evaluation ev) => ev.Azimuth == null && ev.Country.Length > 0 && Band.FromName(CurrentBand) is { LowKHz: >= 50000 } && _s.Station.Locator.Length >= 4;
    const string NoDirectionText = "direzione sconosciuta: serve il locatore";

    Evaluation? _lastEv;
    public Evaluation? LastEvaluation => _lastEv;

    void SetBandStatus(Evaluation? ev)
    {
        CheckStationBand();
        _bandPanel.Children.Clear();
        if (_session == null) return;
        foreach (var b in ContestBands().Take(12))
        {
            var cur = b == CurrentBand;
            var st = ev?.BandStatus.GetValueOrDefault(b) ?? "";
            var chip = cur ? Ui.Chip(b, "YaBg", "YaText") : st switch
            {
                "mult" => Ui.Chip(b, "YaMult", "YaMultBg"),
                "new" => Ui.Chip(b, "YaNew", "YaNewBg"),
                "dupe" => Ui.Chip(b, "YaDupe", "YaPanel", true),
                _ => Ui.Chip(b, "YaMuted", "YaPanel"),
            };
            var bb = b;
            chip.PointerPressed += (_, _) => GoBand(bb);
            _bandPanel.Children.Add(chip);
        }
    }

    public Qso Candidate()
    {
        var q = new Qso
        {
            TimeUtc = PaperOn && _paper.At(_paperTime.Text, DateTime.UtcNow) is { } wrote ? wrote : DateTime.UtcNow,
            FreqKHz = PaperOn ? _paperKHz : _freqKHz, Band = CurrentBand, Mode = _mode,
            Call = CallText.Trim().ToUpperInvariant(),
            RcvdExch = ExchNow().Select(t => t.Trim().ToUpperInvariant()).ToArray(),
            IsRun = _run, Operator = _s.OperatorNow, Comment = _pendingNote,
            NoCat = !PaperOn && Services?.CatDoubtful == true, TxForbidden = !PaperOn && Services?.Ban?.BreaksRule == true,
        };
        q.Radio = _s.MultiOpEnabled ? _s.MultiOpTx : _session?.Tx ?? 1;   // TX1 run, TX2 mult (colonna trasmettitore e interlock)
        if (_session != null)
        {
            q.SentNr = NextNr(q.Band);
            q.SentExch = _session.Engine.SentExchange(q.SentNr, _mode);
            var f = _session.Engine.FieldsFor(q.Call, q.RcvdExch);
            if (_s.CutNumbers)   // progressivo scritto con le abbreviazioni del CW: N = 9, T = 0, A = 1
                for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++)
                    if (f[i].Kind == "serial") q.RcvdExch[i] = ScoringEngine.CutNumbers(q.RcvdExch[i]);
            if (_s.MarkUnconfirmedLoc && VhfLocatorField(q.Call) is >= 0 and var li && li < q.RcvdExch.Length)
                lock (_session.Log) q.LocUnconfirmed = LocatorConfirm.Unconfirmed(IsProposed(_exch[li]) && Line()?.ValueOf(li) == null, q.Call, q.RcvdExch[li], _session.Mine);
            int ri = f.ToList().FindIndex(x => x.Kind == "rst");
            q.RcvdRst = ri >= 0 && ri < q.RcvdExch.Length ? q.RcvdExch[ri] : "";
            var txRst = Line()?.SentRst ?? (_sentRstBox.Text ?? "").Trim();
            q.SentRst = txRst.Length > 0 ? txRst : SentRstDefault;
            // RST tx cambiato a mano: anche lo scambio inviato lo riporta (es. 599 a una stazione in SSB)
            var se = q.SentExch.Split(' ').ToList();
            if (se.Count > 0 && se[0] is "59" or "599") { se[0] = q.SentRst; q.SentExch = string.Join(" ", se); }
        }
        return q;
    }

    bool ExchangeComplete() => _session != null && CallText.Trim().Length >= 3 && MissingField() < 0;

    public void LogIt()
    {
        // lo stesso QSO aspetta già che parta il suo messaggio («+» o Ins mentre ne suona un altro): si registra da solo in quel momento
        if (_txWait && EntryCall.Equals(_txWaitCall, StringComparison.OrdinalIgnoreCase)) { Toast($"{_txWaitCall}: si registra quando parte il messaggio"); return; }
        WithSerial(() => LogNow(), logs: true);
    }

    /// <param name="ready">QSO com'era quando è partito il messaggio finale; null = quello nei campi adesso.</param>
    /// <param name="keep">Nella riga c'è già un'altra stazione: resta com'è.</param>
    /// <param name="waiting">Falso: il primo in attesa resta in coda, nel campo va quello che si è già scritto.</param>
    void LogNow(Qso? ready = null, bool keep = false, bool waiting = true, UnfinishedQso? taken = null)
    {
        if (ready == null && !LineReady()) return;
        if (ready == null) taken = _taken;
        if (_session == null || ready == null && CallText.Trim().Length < 3 || Refused()) return;
        if (PaperOn) { PaperLog(taken); return; }
        var q = _session.Add(ready ?? Candidate());
        _lastLogged = (_session, q.Id); if (_other != null) TwoSerials.Logged(_line, q.SentNr);
        if (!AskCatBand(q)) { Services?.OnQsoLogged(q); AskCode(q); }   // CAT perso: prima la banda giusta, poi il QSO va in rete
        QtcReminder(q);
        if (_session.Log.Count % 10 == 0) BackupLog();
        if (!keep) Wipe(); else { _resNr = 0; UpdateSentInfo(); }
        // in RUN tocca al prossimo dei nominativi in attesa: va nel campo, non si trasmette niente
        Stack.Remove(q.Call); TodoDone(q, taken);
        if (waiting && !keep && _run && Stack.Next(SkipQueued) is { } next) PutText(next);
        ShowStack();
    }

    // ------------------------------------------------------------------ nominativi in attesa (call stacking)
    /// <summary>Stazioni che hanno risposto mentre se ne lavorava un'altra: Alt+A, o Ctrl+clic nel testo ricevuto, le mette in attesa.</summary>
    public YaContest.Core.Contest.CallStack Stack { get; private set; } = new();

    /// <summary>Valutazione di un nominativo adesso, su questa banda e in questo modo (null se non si può).</summary>
    Evaluation? EvaluateNow(string call)
    {
        try { return _session?.Engine.Evaluate(new Qso { TimeUtc = DateTime.UtcNow, FreqKHz = _freqKHz, Band = CurrentBand, Mode = _mode, Call = call }, _session.Log); }
        catch { return null; }
    }

    bool IsDupeNow(string call) => EvaluateNow(call)?.IsDupe == true;
    /// <summary>In coda un doppio si salta solo se i doppi in RUN non si lavorano.</summary>
    bool SkipQueued(string call) => !_s.WorkDupes && IsDupeNow(call);

    /// <summary>Colore del nominativo come nella band map: verde due moltiplicatori, rosso uno, blu da collegare, grigio già collegato.</summary>
    public string CallColor(string call) => EvaluateNow(call) is not { } ev ? "YaText"
        : ev.IsDupe ? "YaDupe" : MultCount(ev) switch { >= 2 => "YaMult2", 1 => "YaMult1", _ => "YaNew" };

    public void StackCall(string call)
    {
        call = call.Trim().ToUpperInvariant();
        if (string.Equals(CallText.Trim(), call, StringComparison.OrdinalIgnoreCase)) { Toast($"{call} è già nel campo"); return; }
        StackAdd(call);
    }

    bool StackAdd(string call)
    {
        if (SkipQueued(call)) { Toast($"{call}: già collegato, non va in attesa"); return false; }
        if (!Stack.Add(call, _freqKHz)) { Toast(Stack.Calls.Contains(call) ? $"{call} è già in attesa" : $"«{call}» non è un nominativo"); return false; }
        ShowStack();
        if (IsDupeNow(call)) Toast($"{call} in attesa: già collegato su questa banda");
        return true;
    }

    /// <summary>
    /// Fine del QSO in RUN: «TU» e registrazione. In RTTY (in CW se scelto nelle impostazioni), se qualcuno aspetta, un messaggio solo chiude il QSO e chiama il
    /// prossimo col suo scambio («DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ»), senza rifare il CQ.
    /// </summary>
    void FinishRunQso(bool force, params int[] keys) => WithSerial(() =>
    {
        var done = EntryCall;
        var next = _run && TuNow && _session?.ReadOnly != true ? Stack.Calls.FirstOrDefault(c => c != done && !SkipQueued(c)) : null;
        if (next == null) { SendThenLog(() => SendBeforeLog(keys.Length == 0 ? new[] { 3 } : keys), force); return; }
        if (_txWait) return;
        int mine = NextNr(CurrentBand);
        int? nr = null;
        void Go() => SendThenLog(() =>
        {
            StopCqLoop();
            var exch = Macro(2);
            if (!exch.Contains('!') && !exch.Contains("{CALL}")) exch = Macro(5) + " " + exch;
            if (_other != null) nr ??= TwoSerials.Following(_line, CurrentBand);
            return SendExpanded(Expand($"{done} TU NOW {exch.Replace("{CR}", " ").Trim()}", next, nr ?? mine + 1, SentRstDefault));
        }, force, () =>
        {
            if (EntryCall != next) return;
            if (nr is int n) Reserve(n, CurrentBand);   // il numero appena mandato è quello che va nel suo QSO
            _esmCall = next;   // il prossimo ha già avuto il suo scambio
            FocusNext(_call);
        }, called: true);
        if (NetSerials) Serials.Get(_session!.SerialPerBand, Go, true, n => nr = n, WithSerial, next: true); else Go();
    }, logs: true);

    /// <summary>Nota del QSO in corso (Alt+N): va nel QSO quando si registra.</summary>
    string _pendingNote = "";

    void AskNote()
    {
        var d = new TextPromptDialog("Nota del QSO", $"Nota per il QSO in corso{(string.IsNullOrWhiteSpace(CallText) ? "" : " con " + CallText.Trim().ToUpperInvariant())} (resta nel log):", _pendingNote);
        _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            if (d.Result != null) { _pendingNote = d.Result; Toast(d.Result.Length > 0 ? "Nota: " + d.Result : "Nota tolta"); }
            _call.Focus();
        }));
    }

    void AskClusterCommand()
    {
        var d = new TextPromptDialog("Comando al cluster", "Comando da mandare al DX cluster (es. SH/DX 20, SH/WWV):");
        _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => { if (d.Result is { Length: > 0 } c) Services?.ClusterCommand(c); _call.Focus(); }));
    }

    /// <summary>Porta in primo piano un pannello (se è in una scheda, seleziona la scheda).</summary>
    void ShowPanel(Control panel)
    {
        if (panel.Parent is TabItem ti && ti.Parent is TabControl tc) tc.SelectedItem = ti;
        panel.BringIntoView();
    }

    /// <summary>Modifica del QSO selezionato, o dell'ultimo se nessuno è selezionato (Alt+F, Ctrl+Maiusc+S).</summary>
    void EditSelectedOrLast()
    {
        if (_grid.SelectedItem == null && Shown.Count > 0) _grid.SelectedItem = Shown[^1];
        if (ManyChosen) CorrectChosen(); else EditSelected();
    }

    public void Wipe()
    {
        _pendingNote = "";
        // registrato (o cancellato) proprio il nominativo proposto dal decodificatore: la proposta è chiusa
        if (_decCall.Length > 0 && string.Equals(CallText.Trim(), _decCall, StringComparison.OrdinalIgnoreCase)) ClearDecodedCall();
        _call.Text = "";
        foreach (var t in _exch) t.Text = "";
        _sentRstBox.Text = SentRstDefault;
        _autoZone.Clear(); _exchFor.Clear(); _esmCall = ""; _lineCall = _lineSeen = ""; _taken = null;
        if (!PaperHere)   // col modo carta il numero prenotato aspetta il QSO vero
        {
            _resNr = 0;   // il numero prenotato è nel log, o resta un buco se il QSO è saltato
            if (!_txWait) _serials2?.Back(_line);   // SO2R: torna libero per il QSO seguente, su una riga o sull'altra
        }
        PrefillRst();
        if (!_visiting) _map.SetCurrent(0, 0);
        _call.Focus();
    }

    /// <summary>
    /// Nominativo riconosciuto dal decodificatore CW (perché: CQ, TEST, DE, QRZ o ripetuto): si mostra sotto il campo e
    /// nel check partial («Dal decodificatore: W3RJ (CQ)»). In S&amp;P, con il campo vuoto, va da solo nel campo
    /// (Impostazioni › Radio, di serie acceso; non se è un doppio); in RUN il campo non si tocca: basta un clic.
    /// </summary>
    public void OfferDecodedCall(string call, string why, bool uncertain = false, bool allowAuto = true)
    {
        if (_other != null && _line == 2) { InLine(1, () => OfferDecodedCall(call, why, uncertain, allowAuto)); return; }   // il decodificatore ascolta la prima radio
        _decCall = call;
        _decUnsure = uncertain;
        _check.SetDecoded(call + (uncertain ? "?" : ""), why);
        // allowAuto: chi chiama decide (un nominativo incerto della decodifica guidata non va da solo nel campo)
        bool auto = allowAuto && !_run && _s.CwDecoderAutoCall && string.IsNullOrWhiteSpace(_call.Text) && _session != null && !_qtc.Active
                    && Services?.CallStatus(call) != "dupe";
        if (auto) PutText(call, focus: false);
        ShowDecodedHint();
    }

    void ShowDecodedHint()
    {
        bool show = _decCall.Length > 0 && !string.Equals(CallText.Trim(), _decCall, StringComparison.OrdinalIgnoreCase);
        _infoDec.IsVisible = show;
        _infoDec.Text = show ? $"Dal decodificatore: {_decCall}" + (_decUnsure ? "?" : "") + (_run ? " — clic per il campo" : "") : "";
        _infoDec.Opacity = _decUnsure ? 0.65 : 1;   // incerto: più tenue
    }

    /// <summary>QSY o decodificatore chiuso: la proposta del decodificatore non vale più.</summary>
    public void ClearDecodedCall() { _decCall = ""; _check.SetDecoded("", ""); ShowDecodedHint(); }

    /// <summary>
    /// Riceve un nominativo (o un altro dato) cliccato nel testo RTTY/CW o in uno spot. Se è di un'altra stazione la riga si pulisce;
    /// se corregge quello nel campo lo scambio già scritto resta. <paramref name="spot"/>: uno spot è sempre una stazione da chiamare.
    /// Con un QSO completo e non registrato il primo clic avvisa soltanto; <paramref name="asked"/>: l'ha già chiesto chi chiama.
    /// </summary>
    public void PutText(string text, bool toExchange = false, bool focus = true, bool spot = false, bool asked = false)
    {
        text = text.Trim().ToUpperInvariant();
        SpreadLine();   // quello che era già scritto nella riga non si perde
        if (!toExchange || _exch.Count == 0)
        {
            var cur = CallText.Trim().ToUpperInvariant();
            bool taken = Stack.Taken(text);
            if (focus && !spot && !asked && cur.Length > 0 && cur != text && (taken || !EntryLine.SameStation(cur, text)) && !MayLeaveQso(text))
            { if (taken) Stack.PutBack(text); return; }
            if (cur.Length > 0 && cur != text && (spot || taken || EntryLine.IsOtherStation(cur, text))) ClearForNewStation(); else ClearStale(text);
            if (spot) _esmCall = "";
            _call.Text = text;
            if (focus || _exch.Any(t => t.IsFocused)) _call.Focus();   // mai lasciare il cursore nello scambio di prima: in S&P Invio registrerebbe
            _call.CaretIndex = text.Length; return;
        }
        var target = _exch.FirstOrDefault(t => string.IsNullOrEmpty(t.Text) || t.Text is "599" or "59") ?? _exch[^1];
        var idx = _exch.IndexOf(target);
        var f = _session?.Engine.FieldsFor(CallText);
        if (f != null && idx < f.Count && f[idx].Kind == "rst" && idx + 1 < _exch.Count) target = _exch[idx + 1];
        // RTTY: un numero arrivato in lettere (cambio FIGS perso) va in cifre se il campo è numerico e il valore plausibile
        int ti = _exch.IndexOf(target);
        if (f != null && ti < f.Count) text = YaContest.Core.Data.Ita2Shift.ForField(text, f[ti].Kind);
        target.Text = text; target.Focus();
    }

    /// <summary>C'è già un nominativo nel campo (un clic su una parola senza cifre va allora allo scambio).</summary>
    public bool HasCall => CallText.Trim().Length >= 3;

    /// <summary>
    /// Clic su una riga del testo ricevuto (RTTY e altri modi digitali): tutto lo scambio in una volta, con i valori
    /// ripetuti presi una volta sola («599 123 123» → 599, 123; «599 KR KR» → KR). Se le ripetizioni non coincidono si
    /// mette il valore più probabile e sotto i campi compare «scambio incerto». Falso se nella riga non c'è niente da mettere.
    /// </summary>
    public bool PutExchangeLine(string line)
    {
        if (_session == null || _exch.Count == 0) return false;
        SpreadLine();
        var call = CallText.Trim().ToUpperInvariant();
        var fields = _session.Engine.FieldsFor(call);
        int? hint = null;
        lock (_session.Log)
        {
            // progressivo atteso: l'ultimo ricevuto dalla stessa stazione (altra banda), per scegliere fra due letture diverse
            var prev = _session.Log.LastOrDefault(q => q.Call == call);
            if (prev != null)
            {
                var pf = _session.Engine.FieldsFor(prev.Call, prev.RcvdExch);
                for (int k = 0; k < pf.Count && k < prev.RcvdExch.Length; k++)
                    if (pf[k].Kind == "serial" && int.TryParse(prev.RcvdExch[k], out var n)) hint = n;
            }
        }
        var r = YaContest.Core.Contest.ExchangeLineParser.Parse(line, fields, new[] { _s.Station.Call, call }, (l, v) => Lists.IsValid(l, v), hint);
        if (!r.Values.Where((v, i) => v != null && fields[i].Kind != "rst").Any()) return false;
        TextBox? last = null;
        for (int i = 0; i < r.Values.Length && i < _exch.Count; i++)
        {
            if (r.Values[i] is not { } v) continue;
            _exch[i].Text = v; last = _exch[i];
        }
        _uncertain = r.IsUncertain
            ? (string.Join("|", _exch.Select(t => t.Text ?? "")), "scambio incerto: " + string.Join(", ", r.Uncertain.Select(i =>
                $"{(fields[i].Label.Length > 0 ? fields[i].Label : fields[i].Id)} {string.Join("/", r.Alternatives[i])}")) + " — controlla")
            : ("", "");
        if (r.IsUncertain) UpdateIotaInfo(call);
        var focus = _exch.FirstOrDefault(t => string.IsNullOrEmpty(t.Text)) ?? last;
        focus?.Focus();
        if (focus != null) focus.CaretIndex = (focus.Text ?? "").Length;
        return true;
    }

    /// <summary>Scambio letto con ripetizioni discordanti: valori dei campi al momento della lettura e avviso.</summary>
    (string Sig, string Msg) _uncertain = ("", "");

    // ------------------------------------------------------------------ tasti e messaggi
    void HookKeys()
    {
        AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        // dopo una combinazione Alt+tasto il rilascio di Alt non deve aprire il menu
        AddHandler(KeyUpEvent, (_, e) =>
        {
            if (e.Key is Key.LeftAlt or Key.RightAlt && _altCombo) { _altCombo = false; e.Handled = true; }
        }, RoutingStrategies.Tunnel);
    }

    bool _altCombo;

    void OnKey(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Alt) && e.Key is not (Key.LeftAlt or Key.RightAlt)) _altCombo = true;
        if (e.Key >= Key.F1 && e.Key <= Key.F12 && e.KeyModifiers == KeyModifiers.None) { SendFKey(e.Key - Key.F1 + 1); e.Handled = true; return; }
        if (e.Key == Key.Escape && e.KeyModifiers == KeyModifiers.None && SearchEsc()) { e.Handled = true; return; }
        // ESC ferma la trasmissione ovunque sia il fuoco (log, spot, testo ricevuto…); solo dalla casella «Cerca nel log» il primo Esc chiude la ricerca
        if (e.Key == Key.Escape && e.KeyModifiers == KeyModifiers.None) { _pauseGuard.Stay(); StopCqLoop(); Services?.AbortTx(); e.Handled = true; if (FocusManager?.GetFocusedElement() is not TextBox) _call.Focus(); return; }
        if (GlobalKey(e) || LineKey(e)) { e.Handled = true; return; }
        if (FocusManager?.GetFocusedElement() is not TextBox tb || (tb != _call && tb != _sentRstBox && !_exch.Contains(tb))) return;
        if (e.Key is Key.Enter or Key.Space or Key.Tab && RstDone(tb)) { e.Handled = true; return; }
        if (e.Key is Key.Enter or Key.Space or Key.Tab) ConfirmProposed(tb);
        switch (e.Key)
        {
            case Key.Enter: OnEnter(e.KeyModifiers.HasFlag(KeyModifiers.Control)); e.Handled = true; break;
            case Key.Space when tb == _call && _s.FreeEntry: e.Handled = LineSpace(); break;
            case Key.Space:
                FocusNext(tb, every: !_s.SpaceSkipsRst); e.Handled = true; break;
            case Key.Tab:
                if (tb == _call) SpreadLine();
                FocusNext(tb, e.KeyModifiers.HasFlag(KeyModifiers.Shift), every: true); e.Handled = true; break;
            case Key.Insert:
                if (PauseHold()) { e.Handled = true; break; }
                if (MacroGroup() != "SSB") SendMacro("! {EXCH}"); else if (Repeated() != null) SendKey(2); else SendVoice(new[] { Vk(5), Vk(2) });
                _esmCall = CallText.Trim(); ShowEsm();
                e.Handled = true; break;
            case Key.OemPlus or Key.Add when _s.EnterMode == "ct": if (!PauseHold()) PlusKey(); e.Handled = true; break;
            case Key.W when e.KeyModifiers == KeyModifiers.Alt: Wipe(); e.Handled = true; break;
            case Key.L when e.KeyModifiers == KeyModifiers.Alt: Services?.RotateToCurrent(); e.Handled = true; break;
            case Key.L when e.KeyModifiers == (KeyModifiers.Alt | KeyModifiers.Shift): Services?.RotateToCurrent(true); e.Handled = true; break;
            case Key.U when e.KeyModifiers == KeyModifiers.Alt: ToggleRun(); e.Handled = true; break;
            case Key.Up when e.KeyModifiers == KeyModifiers.Control: Services?.NextSpot(-1); e.Handled = true; break;
            case Key.Down when e.KeyModifiers == KeyModifiers.Control: Services?.NextSpot(1); e.Handled = true; break;
            case Key.PageUp when e.KeyModifiers == KeyModifiers.Control: Services?.Rit(+1); e.Handled = true; break;
            case Key.PageDown when e.KeyModifiers == KeyModifiers.Control: Services?.Rit(-1); e.Handled = true; break;
            case Key.PageUp: Services?.ChangeCwSpeed(+2); e.Handled = true; break;     // come N1MM: ±2 WPM
            case Key.PageDown: Services?.ChangeCwSpeed(-2); e.Handled = true; break;
        }
        if (tb == _call && e.Key == Key.Enter) return;
    }

    /// <summary>Campo seguente (o precedente) nella riga del QSO.</summary>
    /// <param name="every">Tab e Spazio: si passa per tutti i campi; altrimenti (Invio, ESM) si saltano i rapporti già scritti.</param>
    void FocusNext(TextBox from, bool back = false, bool every = false)
    {
        // in fonia il numero lo dice l'operatore: si prenota quando passa allo scambio, così quello che legge è il suo
        if (from == _call && !back && _mode is Mode.SSB or Mode.FM or Mode.AM && CallText.Trim().Length >= 3) WithSerial(null);
        if (from == _call && !every && _s.FreeEntry) { StayInLine(); return; }   // scrittura libera: dopo Invio si continua nella riga
        var f = _session?.Engine.FieldsFor(CallText);
        bool Rst(int i) => f != null && i < f.Count && f[i].Kind == "rst";
        int at = from == _call ? EntryFocus.Call : from == _sentRstBox ? EntryFocus.SentRst : EntryFocus.FirstRcvd + _exch.IndexOf(from);
        int to = EntryFocus.Next(at, _exch.Select((t, i) => Rst(i) && !string.IsNullOrEmpty(t.Text)).ToList(), back, every);
        var box = to == EntryFocus.Call ? _call : to == EntryFocus.SentRst ? _sentRstBox : _exch[to - EntryFocus.FirstRcvd];
        if (box == _call && _s.FreeEntry) { StayInLine(); return; }
        box.Focus();
        var (start, end) = EntryFocus.Selection(to == EntryFocus.SentRst || to >= EntryFocus.FirstRcvd && Rst(to - EntryFocus.FirstRcvd), box.Text);
        box.CaretIndex = end; box.SelectionStart = start; box.SelectionEnd = end;
    }

    /// <summary>Comandi da scrivere nel campo nominativo e confermare con Invio, come in QARTest.</summary>
    bool CallFieldCommand(string c)
    {
        switch (c)
        {
            case "BM": ToggleBandmap(); return true;                                            // = Ctrl+A
            case "RPT":
                _rpt = true; Toast($"CQ automatico: F1 si ripete ogni {_s.CqRepeatSeconds:0.#} s dopo la fine del CQ (si ferma scrivendo un nominativo, con Esc o NORPT)");
                return true;
            case "NORPT": _rpt = false; StopCqLoop(); Toast("CQ automatico spento"); return true;
            case "CWABBREV" or "CWA":
                // numeri abbreviati nel progressivo CW: a ogni comando il passo successivo (nessuno → 0=T → 0=T e 9=N)
                _s.CwCutNumbers = _s.CwCutNumbers switch { "" => "T", "T" => "TN", _ => "" }; _s.Save();
                Toast(_s.CwCutNumbers switch { "T" => "CW: 0 → T nel progressivo", "TN" => "CW: 0 → T e 9 → N nel progressivo", _ => "CW: progressivo con le cifre (solo 599 → 5NN)" });
                return true;
            case "NOCWABBREV" or "NOCWA": _s.CwCutNumbers = ""; _s.Save(); Toast("CW: progressivo con le cifre (solo 599 → 5NN)"); return true;
            case "LEADINGZERO" or "LZ": _s.CwSerialLeadingZeros = true; _s.Save(); Toast("CW: progressivo con gli zeri iniziali (001)"); return true;
            case "NOLEADINGZERO" or "NOLZ": _s.CwSerialLeadingZeros = false; _s.Save(); Toast("CW: progressivo senza zeri iniziali (1)"); return true;
            case "IMPORTCAB": _ = Services?.ImportAsync(); return true;
            case "RUN" or "MULT":
            {
                int tx = c == "RUN" ? 1 : 2;
                if (_s.MultiOpEnabled) { _s.MultiOpTx = tx; _s.Save(); Toast($"Multi-op: questo PC è {c} (TX{tx})"); return true; }
                // un PC solo: vale per i QSO di questo log, se la categoria ha due segnali
                if (_session?.TxRules.LogsTransmitter != true) { Toast($"{c}: la categoria scelta ha un segnale solo, i QSO restano su TX1"); return true; }
                _session.Tx = tx; Toast($"Da adesso i QSO sono {c} (TX{tx})"); return true;
            }
            case "OPON":
            {
                if (_session?.OwnCalls != null) { if (_session.Engine.Group != null && _s.OperatorBar) OperatorMenu(_groupBar); else OpenGroup(); return true; }   // qui chi cambia porta il suo nominativo
                var d = new TextPromptDialog("Operatore", "Nominativo dell'operatore che inizia adesso (vuoto = quello della stazione):", _s.CurrentOperator);
                _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
                {
                    if (d.Result != null) { _s.CurrentOperator = d.Result.ToUpperInvariant(); _s.Save(); Toast("Operatore: " + (_s.CurrentOperator.Length > 0 ? _s.CurrentOperator : _s.Station.Call) + ProfileNote()); RefreshRadio(); }
                    _call.Focus();
                }));
                return true;
            }
            case "CLEARLOG":
            {
                if (_session == null || Refused() || ClearLogDenied()) return true;
                var d = new TextPromptDialog("Cancella tutto il log", $"Si cancellano tutti i {_session.Log.Count} QSO{(_session.Qtcs.Count > 0 ? $" e i {_session.Qtcs.Count} QTC" : "")} di questo log{(Services?.SharedSerials == true ? ", su tutte le postazioni collegate" : "")}. Prima se ne fa una copia. Per confermare scrivi CANCELLA:");
                _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
                {
                    if (d.Result?.ToUpperInvariant() == "CANCELLA" && _session is { } s)
                    {
                        ClearLog(s);
                    }
                    else Toast("Log non cancellato");
                    _call.Focus();
                }));
                return true;
            }
        }
        // RPTn: CQ automatico con una pausa di n secondi (es. RPT5)
        if (c.StartsWith("RPT") && double.TryParse(c[3..].Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var sec) && sec > 0)
        {
            _s.CqRepeatSeconds = Math.Clamp(sec, 0.5, 60); _s.Save(); _rpt = true;
            Toast($"CQ automatico: pausa di {_s.CqRepeatSeconds:0.#} s fra un CQ e l'altro");
            return true;
        }
        // SAVELOGX: copia del log nella radice dell'unità X (Windows), come QARTest
        if (c.Length == 9 && c.StartsWith("SAVELOG") && char.IsLetter(c[7]) && c[8] == ':' || c.Length == 8 && c.StartsWith("SAVELOG") && char.IsLetter(c[7]))
        {
            if (_session == null) return true;
            var root = OperatingSystem.IsWindows() ? $"{c[7]}:\\" : null;
            if (root == null) { Toast("SAVELOG: le lettere di unità esistono solo su Windows (usa Impostazioni › Rete › Backup)"); return true; }
            Toast(_session.Backup(root) is { } err ? $"SAVELOG: copia in {root} NON riuscita: {ErrorText.Of(err)}" : $"Copia del log in {root}");
            return true;
        }
        return false;
    }

    /// <summary>Invio: ESM come N1MM, oppure stile CT/QARTest (Invio registra).</summary>
    void OnEnter(bool force = false)
    {
        var call = (_call.Text is { } typed ? typed : "").Trim();
        if (call.Length > 0 && call.All(c => char.IsDigit(c) || c == '.' || c == ','))
        {
            // frequenza scritta nel campo del nominativo: QSY
            if (double.TryParse(call.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var f))
            { if (f < 1000) f = Math.Floor(_freqKHz / 1000) * 1000 + f; if (PaperOn) PaperFreq(f); else Services?.QsyTyped(f); _call.Text = ""; }
            return;
        }
        if (CallFieldCommand(call.ToUpperInvariant())) { Wipe(); return; }   // anche i campi riempiti mentre si scriveva il comando
        if (call.ToUpperInvariant() is "CW" or "SSB" or "USB" or "LSB" or "RTTY" or "FT8" or "FT4" or "PSK")
        { _mode = ParseMode(call == "USB" || call == "LSB" ? "SSB" : call); if (!PaperOn) Services?.SetMode(_mode); _call.Text = ""; RefreshRadio(); _layout = ""; ApplyLayout(Bounds.Width); PrefillRst(); return; }
        if (LineFirst(() => OnEnter(force))) return;   // scrittura libera: ogni pezzo nel suo campo, poi come sempre
        call = CallText.Trim();
        // sessione QTC: Invio sul nominativo passa alla serie, non chiama la stazione
        if (_qtc.Active && !ExchangeComplete()) { _qtc.FocusStart(); return; }
        if (force && IncompleteHandled()) return;
        if (!force && (EsmOn ? _run || call.Length > 0 : ExchangeComplete()) && PauseHold()) return;
        if (PaperOn || _s.EnterMode == "ct" || _session?.Def.IsStationLog == true) { if (CompleteOrWarn() && ExchangeValidOrWarn(force, () => OnEnter(force))) LogIt(); return; }
        EsmEnter(force);
    }

    // ------------------------------------------------------------------ CQ automatico (RPT / NORPT come QARTest)
    bool _rpt, _cqLoop;
    DispatcherTimer? _rptTimer;

    double _cqKHz;
    double TxKHz => SplitTx ?? _freqKHz;
    /// <summary>La radio si è spostata dalla frequenza del CQ automatico (in split conta quella di trasmissione); in trasmissione si guarda alla fine.</summary>
    bool CqMoved() => _cqLoop && Services?.Transmitting != true && CqMove.Moved(_cqKHz, TxKHz, _mode);

    void StopCqLoop() { _cqLoop = false; if (_visiting) return; _rptTimer?.Stop(); ShowCqWait(""); }

    string _cqWhy = "";
    /// <summary>La riga della trasmissione dice perché il CQ automatico non parte; un avviso passeggero le resta davanti, poi torna. Vuoto = non aspetta più.</summary>
    void ShowCqWait(string why)
    {
        bool mine = string.IsNullOrEmpty(_txLine.Text) || _cqWhy.Length > 0 && _txLine.Text == Lang.T(_cqWhy);
        if (why != _cqWhy || why.Length > 0 && string.IsNullOrEmpty(_txLine.Text)) { if (mine || why.Length > 0) _txLine.Text = why; }
        _cqWhy = why;
    }

    /// <summary>CQ automatico a cui la rete ha negato il permesso: se c'è un QSO di un'altra postazione riprova da solo. Falso se non è il caso.</summary>
    public bool CqDenied(string by)
    {
        if (!CqLoopOn || by.Length == 0 || Services?.CqWaitsQso() is not { } why) return false;
        ShowCqWait(why); CqAgainIn(0.25); return true;
    }

    /// <summary>CQ automatico acceso e in corso (anche nella pausa).</summary>
    public bool CqLoopOn => _rpt && _cqLoop;

    void OnTxFinished()
    {
        Services?.NoteMacroEnd();
        if (Cq.Active != null) DispatcherTimer.RunOnce(RefreshRadio, TimeSpan.FromSeconds(1));   // VFO girato durante il messaggio
        if (_rpt && _cqLoop) CqAgainIn(Math.Clamp(_s.CqRepeatSeconds, 0.5, 60));
    }

    void CqAgainIn(double seconds)
    {
        _rptTimer?.Stop();
        _rptTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(seconds) };
        _rptTimer.Tick += (_, _) =>
        {
            _rptTimer?.Stop();
            if (CqMoved()) RefreshRadio();   // spostata durante il CQ: lo ferma e lo dice
            // si ripete solo se si è ancora in RUN, col campo nominativo vuoto e senza un'altra macro nel frattempo
            if (_rpt && _cqLoop && _run && string.IsNullOrWhiteSpace(_call.Text))
            {
                var why = Services?.CqWaitsRotor == true ? "CQ: aspetto che l'antenna arrivi" : Services?.CqWaitsQso();
                if (why == null) { ShowCqWait(""); SendFKey(1, fromLoop: true); return; }
                ShowCqWait(why); _rptTimer!.Interval = TimeSpan.FromMilliseconds(250); _rptTimer.Start();
            }
            else StopCqLoop();
        };
        _rptTimer.Start();
    }

    /// <summary>Tasto F premuto dall'operatore: con {LOG} nella macro registra anche il QSO.</summary>
    void SendFKey(int k)
    {
        if (PaperOn && !KeyText(k).Contains("{WIPE}")) { Toast(PaperMode.NoTx); return; }
        if (KeyText(k) is var t && !t.Contains("{WIPE}") && !t.Contains("{SPOT}") && PauseHold()) return;
        if (MacroActions.HasLog(t)) SendAndLog(k);
        else
        {
            SendKey(k);
            if (k is 2 or 4 or 5 && CallText.Trim() is { Length: >= 3 } c) { _esmCall = c; ShowEsm(); }   // mandato a mano: per ESM è già una risposta
        }
    }

    TxAttempt? SendKey(int k) => SendFKey(k, fromLoop: false);

    TxAttempt? SendFKey(int k, bool fromLoop)
    {
        var tx = SendFKeyNow(k, fromLoop);
        if (k == 1 && CqLoopOn) WatchCq(tx);
        return tx;
    }

    int _cqNo;
    /// <summary>CQ automatico il cui messaggio non parte (manca la voce o il keyer, trasmissione negata) e che nessuno riprova: si spegne.</summary>
    async void WatchCq(TxAttempt? tx)
    {
        int n = ++_cqNo;
        if (await TxAttempt.Lost(tx, () => n != _cqNo || !CqLoopOn || _rptTimer?.IsEnabled == true, () => Services?.Transmitting == true)) StopCqLoop();
    }

    TxAttempt? SendFKeyNow(int k, bool fromLoop)
    {
        if (!fromLoop && k == 1 && _rpt && _run && Services?.CqWaitsQso() is { } why)
        {   // F1 accende il CQ automatico, che parte quando l'altra postazione ha finito
            _cqLoop = true; _cqKHz = TxKHz; NoteCq(); ShowCqWait(why); WarnCalling(); CqAgainIn(0.25); return null;   // l'avviso dopo: la riga è la stessa
        }
        bool isCq = k == 1 && (fromLoop || MacroSeries.F1CallsCq(_run, SpText(1)));
        if (!fromLoop && isCq) NoteCq();
        Services?.NoteMacro(isCq);
        if (!fromLoop) { if (k == 1 && _rpt && _run) { _cqLoop = true; _cqKHz = TxKHz; WarnCalling(); } else StopCqLoop(); }
        var text = Macro(k);
        LastFKeyCaption = "F" + k;
        using var cq = k == 1 ? Services?.AsCq() : null;
        if (MacroGroup() == "SSB" && (k == 2 || k is not (1 or 3) && Services?.SaysNumber(Vk(k)) == true) && Repeated() is { } last)
        {   // in fonia il numero lo dice l'operatore, o il messaggio: glielo si mostra comunque
            var r = Services?.HasVoice(Vk(k), "") == true ? Services.PlayVoice(Vk(k), "", NumberToSay(last.SentNr)) : null;
            if (r is { Started: { IsCompleted: true, Result: false } }) return r;   // manca un pezzo: resta l'avviso
            _txLine.Text = EntryLine.RepeatLabel(_session!.Engine, last); return r;
        }
        if (MacroGroup() == "SSB") return SendVoice(new[] { Vk(k) }, $"▶ F{k} {_s.VoiceFor(Vk(k))?.Label}");
        if (text.Contains("{WIPE}")) { Wipe(); return null; }
        if (text.Contains("{SPOT}")) { Services?.SpotCurrent(CallText); return null; }
        return SendMacro(text, repeat: k is not (1 or 3));
    }

    static bool UsesSerial(string macro) => macro.Contains("{EXCH}") || macro.Contains("{NR}") || macro.Contains('#');

    /// <returns>Il messaggio partito; null se è vuoto, o se aspetta ancora il progressivo dal master.</returns>
    /// <param name="repeat">A campo vuoto si ripete lo scambio dell'ultimo QSO, senza prenotare un numero.</param>
    public TxAttempt? SendMacro(string text, bool repeat = true)
    {
        TxAttempt? tx = null;
        if (repeat && UsesSerial(text) && Repeated() is { } last) return SendRepeat(text, last);
        if (UsesSerial(text) && CallText.Trim().Length >= 3) WithSerial(() => tx = SendExpanded(Expand(text)));
        else tx = SendExpanded(Expand(text));
        return tx;
    }

    TxAttempt? SendExpanded(string expanded, string? shown = null)
    {
        if (expanded.Trim().Length == 0) return null;
        _txLine.Text = shown ?? "TX: " + expanded;
        return NoteTx(Services?.Transmit(expanded, _mode));
    }

    public string Expand(string text) { var q = Candidate(); return Expand(text, q.Call, q.SentNr, q.SentRst); }

    /// <summary>Messaggio per un'altra stazione o un altro numero che quelli nei campi: chi aspetta in coda, l'ultimo QSO.</summary>
    string Expand(string text, string call, int serial, string rst) => Expand(text, call, serial, rst, _mode);

    string Expand(string text, string call, int serial, string rst, Mode mode)
    {
        var nr = serial.ToString("000");
        // 599 → 5NN; numeri tagliati e NOLZ (001 → 1) solo nel progressivo: zone e altri campi in cifre (CQ WW «5NN 15»).
        // Il rapporto è quello che va nel log, anche cambiato a mano
        var exch = _session == null ? "" : EntryLine.SentExchange(_session.Engine, serial, mode, rst, _s.CwCutNumbers, _s.CwSerialLeadingZeros);
        if (mode == Mode.CW)
        {
            if (!_s.CwSerialLeadingZeros) nr = serial.ToString();
            nr = CutSerial(nr);
        }
        return MacroActions.WithoutLog(text).Replace("{EXCH}", exch).Replace("{MYCALL}", _s.Station.Call).Replace("{CALL}", call)
            .Replace("{NR}", nr).Replace("{LOC}", _s.Station.Locator)
            .Replace("*", _s.Station.Call).Replace("!", call).Replace("#", nr)
            .Replace("{SPOT}", "").Replace("{WIPE}", "");
    }

    void EditSelected()
    {
        if (_grid.SelectedItem is not LogRow row || _session == null || Refused()) return;
        if (row.T is { } qt) { _ = new QtcEditDialog(qt, _session).ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() => _call.Focus())); return; }
        var s = _session; long id = row.Q.Id;
        var dlg = new QsoEditDialog(row.Q, s);
        _ = dlg.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            var q = s.Log.FirstOrDefault(x => x.Id == id);
            if (q != null && dlg.Changed) Services?.OnQsoUpdated(q);   // con Annulla le altre postazioni non ricevono niente
            s.Rescore();   // punteggio ricalcolato da capo in ogni caso, anche dopo Annulla
            _call.Focus();
        }));
    }

    /// <summary>«Non contare»: il QSO selezionato diventa X-QSO (0 punti, resta nel log e nel Cabrillo) o torna a contare.</summary>
    void ToggleXQso()
    {
        if (_session == null || Refused() || OneOnly("si segnano come «non contare»")) return;
        if (_grid.SelectedItem is not LogRow row) { Toast("Seleziona prima un QSO nel log"); return; }
        if (row.T != null) { Toast("È un QTC: si può modificare o cancellare, non segnare come X-QSO"); return; }
        ToggleXQso(row.Q);
    }

    void ToggleXQso(Qso from)
    {
        if (_session == null) return;
        var q = System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(from))!;
        q.XQso = !q.XQso;
        _session.Update(q);
        Services?.OnQsoUpdated(q);
        Toast(q.XQso ? $"{q.Call}: non conta (X-QSO), resta nel log" : $"{q.Call}: conta di nuovo");
        _call.Focus();
    }

    /// <summary>Tasto destro nel log: il locatore proposto dalla banca dati è stato sentito davvero.</summary>
    void ConfirmLocator(Qso from)
    {
        if (_session == null || Refused()) return;
        var q = System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(from))!;
        q.LocUnconfirmed = false;
        _session.Update(q); Services?.OnQsoUpdated(q);
        Toast($"{q.Call}: locatore confermato");
        _call.Focus();
    }

    async void DeleteSelected()
    {
        if (_grid.SelectedItem is not LogRow row || _session is not { } s || Refused() || OneOnly("si cancellano")) return;
        try
        {
            var choice = DeleteChoice.Delete;
            if (_s.AskBeforeDelete)
            {
                var dlg = row.T is { } t ? new DeleteDialog("Cancello il QTC?", DeleteImpact.Question(t), false)
                    : new DeleteDialog("Cancello il QSO?", DeleteImpact.Question(row.Q, DeleteImpact.Of(s.Engine, s.Log, s.Qtcs, s.Score.Score, row.Q.Id), Services?.OtherStationOf(row.Q)), !row.Q.XQso);
                await dlg.ShowDialog(this);
                choice = dlg.Choice;
            }
            if (choice == DeleteChoice.Cancel || !ReferenceEquals(s, _session)) return;
            if (row.T is { } qt) { s.DeleteQtc(qt.Id); return; }
            // mentre la domanda era aperta il QSO può essere cambiato o sparito (multi-operatore)
            if (s.Log.FirstOrDefault(x => x.Id == row.Q.Id) is not { } q) { Toast("Il QSO non c'è più nel log"); return; }
            if (choice == DeleteChoice.XQso) { if (!q.XQso) ToggleXQso(q); return; }
            s.Delete(q.Id); Services?.OnQsoDeleted(q);
        }
        catch (Exception ex) { Diagnostics.Write("Cancella QSO", ex); Toast("Cancellazione non riuscita: " + ErrorText.Of(ex)); }
    }


    /// <summary>Manuale in PDF nella lingua scelta (data/manuale/pdf), con il programma predefinito del sistema.</summary>
    void OpenManualPdf()
    {
        if (ManualWindow.PdfPath is not { } f) { Toast("Manuale PDF non trovato: " + Path.Combine(ManualWindow.ManualDir, "pdf")); return; }
        try { _ = Launcher.LaunchFileInfoAsync(new FileInfo(f)); }
        catch (Exception ex) { Toast(f + " — " + ErrorText.Of(ex)); }
    }

    /// <summary>Aiuto › Aggiornamenti del programma.</summary>
    /// <summary>Aiuto › Registro dettagliato: acceso o spento, e di quali argomenti.</summary>
    MenuItem VerboseMenu()
    {
        var on = new MenuItem { Header = "Acceso", ToggleType = MenuItemToggleType.CheckBox };
        var topics = new (string Name, LogTopic T)[]
        {
            ("Radio, PTT, rotori e amplificatore", LogTopic.Radio), ("CW, RTTY e audio", LogTopic.Audio), ("Cluster, rete e multi-operatore", LogTopic.Net),
            ("Panadapter e skimmer", LogTopic.Pan), ("Contest, salvataggio e avvio", LogTopic.Contest), ("Tutti gli spot e la band map", LogTopic.Spots),
        }.Select(x => (x.T, Mi: new MenuItem { Header = x.Name, ToggleType = MenuItemToggleType.CheckBox })).ToList();
        void Show()
        {
            on.IsChecked = _s.VerboseLog || Diagnostics.Forced; on.IsEnabled = !Diagnostics.Forced;
            foreach (var (t, mi) in topics) { mi.IsChecked = Diagnostics.Forced || (_s.VerboseTopics & (int)t) != 0; mi.IsEnabled = !Diagnostics.Forced; }
        }
        on.Click += (_, _) =>
        {
            _s.VerboseLog = !_s.VerboseLog;
            if (_s.VerboseLog && ((LogTopic)_s.VerboseTopics & LogTopic.All) == LogTopic.None) _s.VerboseTopics = (int)LogTopic.All;
            _s.Save(); Diagnostics.Apply(_s); Show();
            Toast(_s.VerboseLog ? "Registro dettagliato acceso: ripeti il problema, poi Aiuto › Crea file di diagnosi" : "Registro dettagliato spento");
        };
        foreach (var (t, mi) in topics) mi.Click += (_, _) => { _s.VerboseTopics ^= (int)t; _s.Save(); Diagnostics.Apply(_s); Show(); };
        var clear = new MenuItem { Header = "Cancella il registro" };
        clear.Click += (_, _) => { Diagnostics.Detail.Clear(); Toast("Registro dettagliato cancellato"); };
        var sub = new MenuItem { Header = "Registro dettagliato", ItemsSource = new object[] { on, new Separator() }.Concat(topics.Select(x => (object)x.Mi)).Append(new Separator()).Append(clear).ToArray() };
        sub.SubmenuOpened += (_, _) => Show();
        Show();
        return sub;
    }

    MenuItem AppUpdMenu()
    {
        MenuItem Toggle(Func<string> label, Action flip)
        {
            var it = new MenuItem { Header = label() };
            it.Click += (_, _) => { flip(); _s.Save(); it.Header = label(); };
            it.AttachedToVisualTree += (_, _) => it.Header = label();   // può averla cambiata la verifica guidata
            return it;
        }
        static string YN(bool b) => b ? "sì" : "no";
        var check = new MenuItem { Header = "Controlla adesso" };
        check.Click += (_, _) => _ = Services?.CheckAppUpdateAsync(true);
        var install = new MenuItem { Header = "Installa ora l'aggiornamento scaricato (e riapri)" };
        install.Click += (_, _) => Services?.InstallPendingNow();
        var back = new MenuItem { Header = "Torna alla versione precedente…" };
        back.Click += (_, _) => _ = Services?.GoBackAsync(ContestForUpdate());
        var sub = new MenuItem { Header = "Aggiornamenti del programma" };
        sub.SubmenuOpened += (_, _) => install.IsEnabled = Services?.HasPendingUpdate == true;
        sub.ItemsSource = new object[]
        {
            check,
            install,
            back,
            new Separator(),
            Toggle(() => $"Controllo automatico all'avvio e ogni 6 ore: {YN(_s.AutoCheckAppUpdates)} — cambia", () => _s.AutoCheckAppUpdates = !_s.AutoCheckAppUpdates),
            Toggle(() => $"Scarica da solo e installa alla chiusura: {YN(_s.AppUpdateAuto)} — cambia", () => _s.AppUpdateAuto = !_s.AppUpdateAuto),
            Toggle(() => $"Anche le versioni di prova: {YN(_s.AppUpdatePrereleases)} — cambia", () => _s.AppUpdatePrereleases = !_s.AppUpdatePrereleases),
        };
        return sub;
    }

    RateWindow? _rateWin;
    /// <summary>Finestra «Andamento del rate» (Ctrl+R): si aggiorna da sola dopo ogni QSO.</summary>
    void OpenRateWindow()
    {
        if (_session == null) return;
        if (_rateWin != null) { _rateWin.Fill(); _rateWin.Activate(); return; }
        _rateWin = new RateWindow(this);
        _rateWin.Closed += (_, _) => _rateWin = null;
        _rateWin.Show(this);
    }

    MultWindow? _multWin;
    OffTimeWindow? _offWin;

    /// <summary>Visualizza › Ore di attività e pause (Ctrl+O).</summary>
    void OpenOffTimeWindow()
    {
        if (_session == null) { Toast("Apri prima un contest"); return; }
        if (_offWin != null) { _offWin.Fill(); _offWin.Activate(); return; }
        _offWin = new OffTimeWindow(this);
        _offWin.Closed += (_, _) => _offWin = null;
        _offWin.Show(this);
    }
    /// <summary>Finestra dei moltiplicatori collegati per banda e per modo (si aggiorna da sola dopo ogni QSO).</summary>
    OpeningsWindow? _openWin;
    void OpenOpenings()
    {
        if (_openWin != null) { _openWin.Activate(); return; }
        _openWin = new OpeningsWindow(this); _openWin.Closed += (_, _) => _openWin = null; _openWin.Show(this);
    }

    HeardWindow? _heardWin;
    void OpenHeard()
    {
        if (_heardWin != null) { _heardWin.Activate(); return; }
        _heardWin = new HeardWindow(this); _heardWin.Closed += (_, _) => _heardWin = null; _heardWin.Show(this);
    }

    void OpenMultWindow()
    {
        if (_session == null) return;
        if (_multWin != null) { _multWin.Fill(); _multWin.Activate(); return; }
        _multWin = new MultWindow(this);
        _multWin.Closed += (_, _) => _multWin = null;
        _multWin.Show(this);
    }

    /// <summary>Impostazioni › Dati e categoria di questo contest; con OK il contest si riapre e poi si chiama <paramref name="after"/>.</summary>
    public void OpenContestHeader(Action? after = null)
    {
        if (_session == null) return;
        _ = new ContestHeaderDialog(_s, _session.Def.Id, _session.Def.Name, _session.Def, cty: _cty).ShowDialog<bool>(this).ContinueWith(t =>
        {
            if (t.Result) Dispatcher.UIThread.Post(() => { HeaderChanged(); after?.Invoke(); });
        });
    }

    /// <summary>Seleziona nel log il QSO indicato e lo porta a vista.</summary>
    public bool SelectQso(long id)
    {
        var r = _rows.FirstOrDefault(x => x.Q.Id == id);
        if (r == null) return false;
        if (_found?.Contains(r) == false) CloseSearch();
        _grid.SelectedItem = r; _grid.ScrollIntoView(r, null);
        return true;
    }

    EdiPackageWindow? _ediWin;

    /// <summary>File › Prepara i log EDI per l'invio: un file per banda in una cartella, controllati come fanno i robot.</summary>
    void ShowEdiPackage()
    {
        if (_session == null || Services == null) { Toast("Apri prima un contest"); return; }
        if (PracticeRefused()) return;
        if (_ediWin is { IsVisible: true }) { _ediWin.Activate(); _ediWin.Rebuild(); return; }
        _ediWin = new EdiPackageWindow(this, Services);
        _ediWin.Show(this);
    }

    public void OpenFolderPublic(string dir) => OpenFolder(dir);

    void OpenFolder(string dir)
    {
        try
        {
            Directory.CreateDirectory(dir);
            _ = Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(dir));
            Toast(dir);
        }
        catch (Exception ex) { Toast(dir + " — " + ErrorText.Of(ex)); }
    }
}

/// <summary>Riga del log per la tabella.</summary>
public sealed class LogRow
{
    public Qso Q { get; }
    /// <summary>Il QTC della riga (WAE); null nelle righe dei QSO.</summary>
    public Qtc? T { get; }
    readonly ScoringEngine? _engine;
    public LogRow(Qso q, ScoringEngine engine) { Q = q; _engine = engine; }
    /// <summary>Riga di un QTC: Q porta solo ora, banda e stazione (Id negativo, non è un QSO del log).</summary>
    public LogRow(Qtc t)
    {
        T = t;
        Q = new Qso { Id = -t.Id, TimeUtc = t.TimeUtc, Band = t.Band, Mode = t.Mode, FreqKHz = t.FreqKHz, Call = YaContest.Core.Contest.QtcRules.OtherOf(t), Points = 1 };
    }
    /// <summary>Di chi è il QSO, dove ognuno usa il suo nominativo.</summary>
    public string Op => _engine?.OperatorOf(Q) ?? "";
    public string Time => Q.TimeUtc.ToString("HH:mm:ss");
    public string Band => Q.NoCat ? Q.Band + " ⚠" : Q.Band;   // registrato col CAT perso: banda da rivedere
    public string Mode => T != null ? T.Sent ? "SQTC" : "RQTC" : Q.Mode.ToString();
    public string Call => Q.Call + (Q.XQso ? " (non conta)" : Q.IsDupe ? " (dupe)" : _engine != null && _engine.LateWarning(Q) != null ? " (dopo la fine)" : _engine != null && IncompleteQso.Missing(_engine, Q).Count > 0 ? " (da completare)" : Q.LocUnconfirmed ? " (loc. non confermato)" : "");
    /// <summary>Scambio inviato; nei log importati senza la stringa inviata (EDI, ADIF senza STX_STRING) si ricompone da RST e progressivo.</summary>
    public string Sent => Q.SentExch.Length > 0 ? Q.SentExch
        : string.Join(" ", new[] { Q.SentRst, Q.SentNr > 0 ? Q.SentNr.ToString(Q.SentNr > 999 ? "0000" : "000") : "" }.Where(x => x.Length > 0));
    public string Rcvd => string.Join(" ", Q.RcvdExch);
    public string SentRst => Q.SentRst;
    /// <summary>Scambio inviato senza l'RST (progressivo, zona, provincia…).</summary>
    public string SentRest
    {
        get
        {
            var p = Q.SentExch.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            if (p.Count > 0 && Q.SentRst.Length > 0 && p[0] == Q.SentRst) p.RemoveAt(0);
            return string.Join(" ", p);
        }
    }
    public const int MaxFields = 8;
    /// <summary>QTC: serie, ora, nominativo e numero nelle quattro colonne dello scambio, visibili anche sugli schermi stretti.</summary>
    static string[] Pad(string a, string b) { var x = new string[MaxFields]; Array.Fill(x, ""); x[0] = a; x[1] = b; return x; }
    /// <summary>Campi inviati (dallo scambio inviato), uno per colonna.</summary>
    public string[] S { get { if (T != null) return Pad(T.Group, T.QsoTime); var t = Sent.Split(' ', StringSplitOptions.RemoveEmptyEntries); return Enumerable.Range(0, MaxFields).Select(i => i < t.Length ? t[i] : "").ToArray(); } }
    /// <summary>Campi ricevuti, uno per colonna.</summary>
    public string[] R => T != null ? Pad(T.QsoCall, T.QsoNr) : Enumerable.Range(0, MaxFields).Select(i => i < Q.RcvdExch.Length ? Q.RcvdExch[i] : "").ToArray();
    public int Points => Q.Points;
    /// <summary>Moltiplicatori nuovi; «×2», «×3» quando il QSO ne vale più d'uno (es. paese e zona CQ).</summary>
    public string Mults
    {
        get
        {
            if (T != null) return T.Sent ? "QTC mandato" : "QTC ricevuto";
            var m = Q.NewMults.Count switch
            {
                0 => "",
                1 => Q.NewMults[0],
                var k => $"×{k}  " + string.Join(" · ", Q.NewMults),
            };
            if (Q.Bonuses.Count == 0) return m;
            var b = "bonus " + string.Join(" · ", Q.Bonuses);
            return m.Length > 0 ? m + " · " + b : b;
        }
    }
}
