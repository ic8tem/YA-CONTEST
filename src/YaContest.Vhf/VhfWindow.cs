// YA-CONTEST — GPL-3.0-or-later
// Finestra del modulo VHF (pensata per il secondo schermo): a sinistra la chat ON4KST, a destra gli utenti con
// distanza, azimut e stato nel log (da collegare a colori, già collegati in grigio sulla banda attuale), sotto le
// finestre di aircraft scatter verso la stazione scelta (AirScout se risponde, altrimenti calcolo interno con gli
// aerei delle fonti ADS-B e, se c'è, il terreno Copernicus).
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Vhf.Air;
using YaContest.Vhf.Dem;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf;

public sealed partial class VhfWindow : Window
{
    static readonly IBrush Bg = new SolidColorBrush(Color.Parse("#11161D")), Panel = new SolidColorBrush(Color.Parse("#171E27"));
    static readonly IBrush Text = new SolidColorBrush(Color.Parse("#E6EDF3")), Muted = new SolidColorBrush(Color.Parse("#7D8896"));
    static readonly IBrush ToMe = new SolidColorBrush(Color.Parse("#F5A040")), Mine = new SolidColorBrush(Color.Parse("#8A97A8"));
    static readonly IBrush NotWorked = new SolidColorBrush(Color.Parse("#4BD97A")), WorkedGrey = new SolidColorBrush(Color.Parse("#5C6670"));
    static readonly IBrush Dx = new SolidColorBrush(Color.Parse("#FFD54F")), Now = new SolidColorBrush(Color.Parse("#C77DFF")), Soon = new SolidColorBrush(Color.Parse("#FF6B6B"));
    static readonly IBrush OtherBand = new SolidColorBrush(Color.Parse("#6FA8DC"));
    static readonly FontFamily Mono = new("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace");

    readonly VhfSettings _s = VhfSettings.Load();
    readonly MainLink _link = new();
    readonly IKstClient _kst;
    readonly AircraftFeed _feed;
    readonly CopernicusDem _dem;
    AirScoutClient? _as;
    readonly Dictionary<string, KstUser> _users = new(StringComparer.OrdinalIgnoreCase);
    readonly ObservableCollection<Control> _chat = new();
    readonly ListBox _chatList = new() { Background = Brushes.Transparent };
    readonly ListBox _userList = new() { Background = Brushes.Transparent };
    readonly StackPanel _windows = new() { Spacing = 2 };
    readonly TextBox _input = new() { Watermark = "Messaggio (Invio = invia; con una stazione scelta: /cq diretto)", FontFamily = Mono };
    readonly TextBlock _status = new() { Foreground = Muted, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 10, 0) };
    readonly TextBlock _dxTitle = new() { FontWeight = FontWeight.SemiBold, Foreground = Dx, FontSize = 15 };
    readonly CheckBox _hideWorked = new() { Content = "Nascondi già collegati" };
    readonly CheckBox _direct = new() { IsChecked = true };   // la scritta dice a chi: RenderRecipient
    readonly KstRecipient _to = new();
    readonly SkedPanel _sked;
    readonly Tools.VhfTools _tools;   // linguette Tropo, Nel fascio, Multibanda, MS/EME
    readonly VhfPanadapter _pan;
    // avvisi a video: sked, messaggi scritti a me, chat caduta (gli stessi nel principale)
    readonly YaContest.Core.Net.VhfAlerts _alerts = new();
    readonly YaContest.Panadapter.AlertStrip _strip = new();
    string _alertsShown = "", _alertsSent = "";
    bool _kstUp;
    readonly YaContest.Core.Net.KstSendGuard _guard = new();
    readonly TextBlock _note = new() { Foreground = ToMe, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0), IsVisible = false };
    DateTime _noteUntil;
    readonly Button _toEnd = new() { FontSize = 12, Padding = new Thickness(10, 2), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 20, 8), IsVisible = false, Focusable = false };
    int _unread;
    readonly WrapPanel _quick = new() { Margin = new Thickness(0, 6, 0, 0) };
    string _skedKey = "";
    string _sel = "";
    List<Aircraft> _planes = new();
    DateTime _planesAt;
    AsNearest? _asLast;
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    int _tick;
    CancellationTokenSource? _fetchCts;
    string _kstState = "ON4KST: non collegato", _airState = "";

    public VhfWindow()
    {
        Title = "YA-CONTEST VHF — chat ON4KST e aircraft scatter";
        Width = _s.Width; Height = _s.Height; Background = Bg;
        if (_s.X != int.MinValue) Position = new PixelPoint(_s.X, _s.Y);
        _feed = new AircraftFeed(_s);
        _kst = NewKst();
        _dem = new CopernicusDem(VhfSettings.DemDir, _s.DemGlo30) { AllowDownload = _s.DemDownload };
        _dem.Status += m => VhfLog.Write(YaContest.Core.Diag.LogTopic.Net, "Terreno", m, true);
        _dem.Status += m => Dispatcher.UIThread.Post(() => { _airState = m; UpdateStatus(); });
        _dem.Loaded += () => Dispatcher.UIThread.Post(RenderWindows);

        _chatList.ItemsSource = _chat;
        var connect = new Button { Content = "Collega ON4KST" };
        connect.Click += (_, _) => ToggleKst(connect);
        var settings = new Button { Content = "Impostazioni…" };
        settings.Click += async (_, _) => { var d = new VhfSettingsDialog(_s); if (await d.ShowDialog<bool>(this)) SettingsApplied(); if (d.GuideAsked) await OpenGuide(); };
        var guide = new Button { Content = "Procedura guidata" }; guide.Click += (_, _) => _ = OpenGuide();
        var top = new DockPanel { Margin = new Thickness(10, 8), LastChildFill = true };
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { _roomBtn, _hideWorked, connect, settings, guide } };
        DockPanel.SetDock(btns, Dock.Right); top.Children.Add(btns); top.Children.Add(_status);
        _hideWorked.IsCheckedChanged += (_, _) => RenderUsers();

        // chat
        _input.KeyDown += (_, e) => { if (e.Key == Key.Enter) { SendInput(); e.Handled = true; } };
        _input.TextChanged += (_, _) => { _guard.Reset(); if (_noteUntil == DateTime.MaxValue) HideNote(); };   // testo cambiato: il conto dei due Invio riparte
        var send = new Button { Content = "Invia" }; send.Click += (_, _) => SendInput();
        var inRow = new DockPanel { Margin = new Thickness(0, 6, 0, 0) };
        DockPanel.SetDock(send, Dock.Right); inRow.Children.Add(send);
        DockPanel.SetDock(_direct, Dock.Right); inRow.Children.Add(_direct);
        inRow.Children.Add(_input);
        var chat = new DockPanel { Margin = new Thickness(10, 0, 5, 10) };
        DockPanel.SetDock(inRow, Dock.Bottom); chat.Children.Add(inRow);
        DockPanel.SetDock(_quick, Dock.Bottom); chat.Children.Add(_quick); BuildQuick();
        DockPanel.SetDock(_note, Dock.Bottom); chat.Children.Add(_note);
        chat.Children.Add(_strip);   // gli avvisi accorciano solo la chat: lo spettro in basso resta intero
        _toEnd.Click += (_, _) => { if (_chat.Count > 0) _chatList.ScrollIntoView(_chat[^1]); _unread = 0; _toEnd.IsVisible = false; };
        chat.Children.Add(Box("Chat", new Panel { Children = { _chatList, _toEnd } }));
        _strip.Go += a => { if (_sked.Book.Items.FirstOrDefault(x => x.Id == a.Id) is { } k) SkedGo(k, false); };
        _strip.Reply += a => Reply(a.Id);
        _strip.Wait += (a, min) => OnAlertDone(new() { Id = a.Id, Action = YaContest.Core.Net.VhfLinkAlertDone.Wait, Minutes = min });
        _strip.Closed += a => OnAlertDone(new() { Id = a.Id, Action = YaContest.Core.Net.VhfLinkAlertDone.Close });
        AddHandler(KeyDownEvent, (_, e) => { if (_strip.HandleKey(e)) e.Handled = true; }, Avalonia.Interactivity.RoutingStrategies.Tunnel);

        // utenti
        _userList.SelectionChanged += (_, _) => { if (_userList.SelectedItem is Control { Tag: string c }) Pick(c); };
        _userList.DoubleTapped += (_, _) => { if (_sel.Length > 0) PutInMain(); };
        var users = new DockPanel { Margin = new Thickness(5, 0, 10, 10) };
        var head = new TextBlock { FontFamily = Mono, Foreground = Muted, Text = Row("Nominativo", "Loc", "km", "az", "✈", "Bande") };
        DockPanel.SetDock(head, Dock.Top);
        var filters = UserFilters(); DockPanel.SetDock(filters, Dock.Top); users.Children.Add(filters); users.Children.Add(head);
        users.Children.Add(Box("Utenti: verde = da collegare, azzurro = altre bande, grigio = già collegato", _userList));

        // sked dalla chat (sotto gli utenti)
        _sked = new SkedPanel(_s, UserLocator, SkedGo);
        var right = new Grid { RowDefinitions = new RowDefinitions("1*,Auto,1*") };
        right.Children.Add(users);
        var rs = new GridSplitter { Height = 4, Background = Panel, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(5, 0, 10, 0) }; Grid.SetRow(rs, 1); right.Children.Add(rs);
        var skedBox = new Border { Background = Panel, CornerRadius = new CornerRadius(4), Margin = new Thickness(5, 0, 10, 10), Child = _sked };
        Grid.SetRow(skedBox, 2); right.Children.Add(skedBox);

        // finestre di scatter
        var put = new Button { Content = "Metti nel campo (YA-CONTEST)" }; put.Click += (_, _) => PutInMain();
        var rot = new Button { Content = "Gira il rotore" }; rot.Click += (_, _) => Rotate();
        var asText = new Button { Content = "Testo AS in chat" }; asText.Click += (_, _) => FillAsText();
        var showAs = new Button { Content = "Mostra in AirScout" }; showAs.Click += (_, _) => { if (TryDx(out var u)) _as?.ShowPath(Band, _link.Hello.MyCall, _link.Hello.MyLoc, u.Call, u.Locator); };
        var bar = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { _dxTitle, put, rot, asText, showAs } };
        var air = new DockPanel { Margin = new Thickness(10, 0, 10, 10) };
        DockPanel.SetDock(bar, Dock.Top); air.Children.Add(bar);
        air.Children.Add(Box("Aircraft scatter", new ScrollViewer { Content = _windows }));

        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,3*,Auto,2*"), ColumnDefinitions = new ColumnDefinitions("3*,Auto,2*") };
        var headRows = WithGuideRow(top); Grid.SetColumnSpan(headRows, 3); grid.Children.Add(headRows);
        Grid.SetRow(chat, 1); grid.Children.Add(chat);
        var vs = new GridSplitter { Width = 4, Background = Panel }; Grid.SetRow(vs, 1); Grid.SetColumn(vs, 1); grid.Children.Add(vs);
        Grid.SetRow(right, 1); Grid.SetColumn(right, 2); grid.Children.Add(right);
        var hs = new GridSplitter { Height = 4, Background = Panel, HorizontalAlignment = HorizontalAlignment.Stretch }; Grid.SetRow(hs, 2); Grid.SetColumnSpan(hs, 3); grid.Children.Add(hs);
        // in basso: aircraft scatter, panadapter (SDRplay o IC-7610, preso in prestito da YA-CONTEST) e gli strumenti VHF
        _tools = new Tools.VhfTools(_s, _link, () => _users.Values.ToList(), _kst, _sked, () => ContestBands().Select(b => b.Name).ToList(), _dem.Elevation);
        btns.Children.Insert(1, _tools.MapButton);
        _pan = new VhfPanadapter(_s, _link);
        var bottomTabs = new TabControl { Margin = new Thickness(10, 0, 10, 10) };
        air.Margin = new Thickness(0);
        bottomTabs.Items.Add(new TabItem { Header = "Aircraft scatter", Content = air, FontSize = 13 });
        bottomTabs.Items.Add(new TabItem { Header = "Panadapter", Content = _pan, FontSize = 13 });
        foreach (var tab in _tools.Tabs) bottomTabs.Items.Add(tab);
        Grid.SetRow(bottomTabs, 3); Grid.SetColumnSpan(bottomTabs, 3); grid.Children.Add(bottomTabs);
        Content = grid;

        _kst.Frame += f => Dispatcher.UIThread.Post(() => OnKst(f));
        _kst.Status += m => VhfLog.Write(YaContest.Core.Diag.LogTopic.Net, "ON4KST", m, true);
        _kst.Status += m => Dispatcher.UIThread.Post(() => { _kstState = m; KstUpDown(); UpdateStatus(); connect.Content = _kst.Connected ? "Scollega ON4KST" : "Collega ON4KST"; });
        _link.Changed += () => Dispatcher.UIThread.Post(() => { if (_to.FromMain(_link.DxCall, _users.ContainsKey, Writing) is { } dx) { Select(dx); RenderRecipient(); } RenderUsers(); UpdateStatus(); LoadSkeds(); _tools.OnLinkChanged(); });
        _link.QsoLogged += (call, band) => Dispatcher.UIThread.Post(() => { _sked.OnQso(call, band); _tools.OnQso(call, band); });
        _link.LogChanged += (added, removed) => Dispatcher.UIThread.Post(() => _sked.OnLogChanged(added, removed));
        _link.AlertDone += d => Dispatcher.UIThread.Post(() => OnAlertDone(d, true));
        _link.Notice += m => Dispatcher.UIThread.Post(() => ShowNote("⚠ YA-CONTEST: " + m, 20));
        _link.Lost += () => Dispatcher.UIThread.Post(() => _ = LinkLostAsync());
        _link.Quit += () => Dispatcher.UIThread.Post(() => { if (Program.Auto) Close(); });
        _link.GuideAsked += p => Dispatcher.UIThread.Post(() => GuideFromMain(p));
        RestartAirScout();
        RenderWindows();
        _timer.Tick += (_, _) => OnTick();
        Opened += async (_, _) =>
        {
            if (!await _link.ConnectAsync()) { MainGone(); return; }
            _timer.Start();
            if (_s.KstAutoConnect && _s.KstCall.Length > 0) ToggleKst(connect);
        };
        Closing += (_, _) =>
        {
            _gone = true;
            _s.Width = Width; _s.Height = Height; _s.X = Position.X; _s.Y = Position.Y; _s.Save();
            _pan.Shutdown();   // l'SDR torna libero per YA-CONTEST
            _timer.Stop(); _fetchCts?.Cancel(); _tools.Dispose(); _kst.Dispose(); _as?.Dispose(); _link.Dispose();
        };
        // a finestra chiusa il modulo esce davvero (nessun thread di rete deve tenerlo in vita)
        Closed += (_, _) =>
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime d) d.Shutdown();
            _ = Task.Delay(2000).ContinueWith(_ => Environment.Exit(0));
        };
        RenderRecipient(); UpdateStatus();
    }

    string Band => _link.Band.Length > 0 ? _link.Band : "2";
    bool _gone;   // la finestra si chiude, o il programma principale non c'è più

    static Border Box(string title, Control body)
    {
        var dp = new DockPanel();
        var t = new TextBlock { Text = title, FontWeight = FontWeight.SemiBold, FontSize = 12, Margin = new Thickness(8, 6), Foreground = Muted };
        DockPanel.SetDock(t, Dock.Top); dp.Children.Add(t); dp.Children.Add(body);
        return new Border { Background = Panel, CornerRadius = new CornerRadius(4), Child = dp };
    }

    static string Row(string call, string loc, string km, string az, string air, string bands) => $"{Lang.T(call, 11),-11} {loc,-6} {km,5} {az,4} {air,-6} {Lang.T(bands)}";

    /// <summary>
    /// Collegamento caduto: se YA-CONTEST c'è ancora (aveva scollegato questa finestra perché era ferma) ci si ricollega e il log arriva da
    /// capo; se no si è chiuso lui. L'SDR non si riprende da soli: intanto può averlo riaperto il programma.
    /// </summary>
    async Task LinkLostAsync()
    {
        if (_gone) return;
        _pan.LinkLost();
        if (!await _link.ConnectAsync()) { MainGone(); return; }
        if (_gone) return;
        _alertsSent = "-";
        ShowNote("Collegamento con YA-CONTEST ripreso", 20);
    }

    void MainGone()
    {
        if (_gone) return;
        _gone = true;
        if (Program.Auto) { Close(); return; }   // l'ha aperto lui: si chiude con lui
        _timer.Stop();
        _pan.Shutdown();   // l'SDR torna libero anche se questa finestra resta aperta
        var w = new Window { Title = "YA-CONTEST VHF", Width = 460, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var ok = new Button { Content = "Chiudi", HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true };
        ok.Click += (_, _) => w.Close();
        w.Content = new StackPanel { Margin = new Thickness(20), Spacing = 12, Children = { new TextBlock { Text = "YA-CONTEST si è chiuso (o non risponde): il modulo VHF si chiude.", TextWrapping = TextWrapping.Wrap }, ok } };
        w.Closed += (_, _) => Close();
        w.ShowDialog(this);
    }

    void ToggleKst(Button b)
    {
        if (_kst.Connected) { _kst.Stop(); _kstUp = false; _alerts.Back(); _kstState = "ON4KST: scollegato"; b.Content = "Collega ON4KST"; UpdateStatus(); return; }
        if (_s.KstCall.Length == 0 || _s.KstPassword.Length == 0) { _kstState = "ON4KST: inserisci nominativo e password in Impostazioni"; UpdateStatus(); return; }
        var room = _s.KstRoom > 0 ? _s.KstRoom : KstProtocol.RoomForBand(Band);
        StartKst(room);
    }

    void OnKst(KstFrame f)
    {
        switch (f.Kind)
        {
            case KstFrameKind.UserList or KstFrameKind.UserJoined or KstFrameKind.UserUpdate when f.User != null:
                _users[f.User.Call] = f.User; if (f.Kind != KstFrameKind.UserList) RenderUsers(); break;
            case KstFrameKind.UserListStart: _users.Clear(); break;
            case KstFrameKind.UserListEnd: RenderUsers(); break;
            case KstFrameKind.UserLeft: _users.Remove(f.Call); RenderUsers(); break;
            case KstFrameKind.UserState when _users.TryGetValue(f.Call, out var u): _users[f.Call] = u with { State = f.Status }; RenderUsers(); break;
            case KstFrameKind.Locator when _users.TryGetValue(f.Call, out var u2): _users[f.Call] = u2 with { Locator = f.Locator }; RenderUsers(); break;
            case KstFrameKind.Chat or KstFrameKind.History when f.Chat != null: AddChat(f.Chat); break;
        }
    }

    void AddChat(KstChat c)
    {
        var me = MainLink.Base(_s.KstCall.Length > 0 ? _s.KstCall : _link.Hello.MyCall);
        IBrush color = MainLink.Base(c.Call) == me ? Mine
            : c.Direct && MainLink.Base(c.To) == me ? ToMe
            : _sel.Length > 0 && MainLink.Base(c.Call) == MainLink.Base(_sel) ? Dx : Text;
        var tb = new TextBlock
        {
            FontFamily = Mono, FontSize = 13, TextWrapping = TextWrapping.Wrap, Foreground = color, Tag = c.Call,
            Text = $"{c.TimeUtc:HHmm} {c.Call,-9} " + (c.Direct && !c.Text.StartsWith("(") ? $"({c.To}) " : "") + c.Text,
        };
        if (c.History) tb.Opacity = 0.6;
        if (MainLink.Base(c.Call) != me) ForwardFreqs(c);
        NoteDirect(c, me);
        _sked.OnChat(c, me.Length >= 3 ? (_s.KstCall.Length > 0 ? _s.KstCall : _link.Hello.MyCall) : "", ContestBands(), Band);
        bool end = ChatAtEnd();
        _chat.Add(tb);
        while (_chat.Count > (end ? 1500 : 5000)) _chat.RemoveAt(0);   // mentre si rilegge più su le righe non scorrono via
        if (end) { _chatList.ScrollIntoView(tb); _unread = 0; }
        else _toEnd.Content = $"↓ {++_unread} nuovi";
        _toEnd.IsVisible = !end;
    }

    bool ChatAtEnd() => _chatList.Scroll is not { } s || KstUserList.AtEnd(s.Offset.Y, s.Viewport.Height, s.Extent.Height);

    /// <summary>Messaggio scritto a me: voce negli avvisi finché non rispondo o la chiudo.</summary>
    void NoteDirect(KstChat c, string me)
    {
        if (!_s.KstAlert || me.Length < 3 || !c.Direct) return;
        var now = DateTime.UtcNow;
        bool old = c.History || now - c.TimeUtc > TimeSpan.FromMinutes(3);
        if (MainLink.Base(c.Call) == me) _alerts.Answered(c.To, c.TimeUtc, old);
        else if (MainLink.Base(c.To) == me) _alerts.OnMessage(c.Call, c.Text.StartsWith("(") && c.Text.IndexOf(')') is var p and > 0 ? c.Text[(p + 1)..] : c.Text, c.TimeUtc, old, now);
        else return;
        PushAlerts();
    }

    /// <summary>Collegamento alla chat: se cade da solo si avvisa, quando torna l'avviso va via.</summary>
    void KstUpDown()
    {
        bool up = _kst.Connected;
        if (up) _alerts.Back(); else if (_kstUp && _s.KstAlert) _alerts.Lost(DateTime.UtcNow);
        _kstUp = up;
        PushAlerts();
    }

    /// <summary>Avvisi aperti: qui subito, e al principale a ogni cambio.</summary>
    void PushAlerts()
    {
        _alerts.Plane = PlaneAlert();
        var l = _alerts.List(_sked.Book, _s.SkedRotate, UserLocator, _s.SkedAlert && _s.SkedRescue ? DateTime.UtcNow : null);
        var json = YaContest.Core.Net.VhfLinkMsg.Serialize(new YaContest.Core.Net.VhfLinkAlerts { Items = l });
        if (json != _alertsShown) { _alertsShown = json; _strip.Show(l); } else _strip.Refresh();
        if (!_s.MainAlerts) json = "";
        if (!_link.Connected) { _alertsSent = "-"; return; }   // al ritorno l'elenco riparte intero
        if (json == _alertsSent) return;
        _alertsSent = json; _link.Alerts(new() { Items = _s.MainAlerts ? l : new() });
    }

    /// <summary>Risposta a un avviso, data qui o nel principale.</summary>
    void OnAlertDone(YaContest.Core.Net.VhfLinkAlertDone d, bool fromMain = false)
    {
        var now = DateTime.UtcNow;
        switch (d.Action)
        {
            case YaContest.Core.Net.VhfLinkAlertDone.Go: _sked.Book.Went(d.Id, now); break;
            case YaContest.Core.Net.VhfLinkAlertDone.Wait: _sked.Book.Wait(d.Id, d.Minutes, now); break;
            case YaContest.Core.Net.VhfLinkAlertDone.Close: if (_alerts.Plane?.Id == d.Id) _asAlarm.Close(); else _alerts.Close(d.Id, _sked.Book); break;
            case YaContest.Core.Net.VhfLinkAlertDone.Reply: Reply(d.Id, fromMain); return;
            default: return;
        }
        _sked.Answered();
        _alertsSent = "-"; PushAlerts();   // il principale ha già tolto la riga: gli si rimanda comunque l'elenco giusto
    }

    /// <summary>Apre la risposta a un messaggio: stazione scelta, messaggio diretto, cursore nella casella. Non manda niente.
    /// Un messaggio già cominciato per un'altra stazione resta com'è, col suo destinatario.</summary>
    /// <param name="fromMain">Il pulsante premuto è quello di YA-CONTEST: neanche un messaggio pronto prende il posto di quello che c'è.</param>
    void Reply(string id, bool fromMain = false)
    {
        var ready = _alerts.Plane is { } pl && pl.Id == id && _asAlarm.Next is { } c ? (pl.Call, c.Text)   // riflesso in arrivo
            : YaContest.Core.Net.VhfAlerts.Prepare(id, _sked.Book, DateTime.UtcNow);                       // sked da spostare o riprovare
        var call = ready?.Call ?? _alerts.List(_sked.Book, false, _ => "").FirstOrDefault(x => x.Id == id)?.Call;
        if (call == null) return;
        if (HasText && (ready != null ? fromMain : MainLink.Base(call) != MainLink.Base(_to.Call)))
        {
            Activate(); _input.Focus();
            ShowNote($"Nella casella c'è già un messaggio{(_to.Call.Length > 0 ? " per " + _to.Call : "")}: mandalo o cancellalo, poi rispondi a {call}", 20);
            return;
        }
        Pick(_users.ContainsKey(call) ? call : _users.Keys.FirstOrDefault(u => MainLink.Base(u) == MainLink.Base(call)) ?? call);
        _direct.IsChecked = true;
        Activate(); _input.Focus();
        if (ready is { } r) { _input.Text = r.Text; _input.CaretIndex = r.Text.Length; }
        ShowNote(ready != null ? $"Messaggio pronto per {_sel}: rileggilo, Invio lo manda" : $"Risposta a {_sel}: scrivi il messaggio, Invio lo manda", 20);
    }

    /// <summary>Pulsanti coi messaggi pronti: riempiono la casella, non mandano.</summary>
    void BuildQuick()
    {
        _quick.Children.Clear();
        foreach (var (label, text) in YaContest.Core.Net.KstQuick.Parse(_s.KstButtons))
        {
            var b = new Button { Content = label, FontSize = 12, Padding = new Thickness(8, 2), Margin = new Thickness(0, 0, 4, 4), Focusable = false };
            ToolTip.SetTip(b, text);
            b.Click += (_, _) =>
            {
                var r = _link.Connected ? _link.Rig : null;
                if (YaContest.Core.Net.KstQuick.Fill(text, _to.Call, r?.FreqKHz ?? 0, r?.Mode ?? "", DateTime.UtcNow, out var missing) is not { } t) { ShowNote("⚠ " + missing, 15); return; }
                _input.Text = t; _input.CaretIndex = t.Length; _input.Focus();
            };
            _quick.Children.Add(b);
        }
        _quick.IsVisible = _quick.Children.Count > 0;
    }

    /// <param name="seconds">0 = resta finché non cambia il testo nella casella.</param>
    void ShowNote(string text, int seconds)
    {
        _note.Text = text; _note.IsVisible = true;
        _noteUntil = seconds > 0 ? DateTime.UtcNow.AddSeconds(seconds) : DateTime.MaxValue;
    }

    void HideNote() { _note.IsVisible = false; _noteUntil = default; }

    /// <summary>Frequenze scritte nel messaggio (dentro le bande del contest) al panadapter di YA-CONTEST.</summary>
    void ForwardFreqs(KstChat c)
    {
        if (!_s.KstReadFreqs || !_link.Connected || (DateTime.UtcNow - c.TimeUtc).TotalMinutes > 30) return;
        var bands = ContestBands();
        var freqs = YaContest.Core.Net.KstFreq.Find(c.Text, bands.Count > 0 ? bands : null, Band);
        if (freqs.Count == 0) return;
        var loc = _users.TryGetValue(c.Call, out var u) && YaContest.Core.Geo.Locator.IsValid(u.Locator) ? u.Locator : YaContest.Core.Net.KstFreq.Locator(c.Text);
        var text = c.Text.Length > 200 ? c.Text[..200] : c.Text;
        var me = MainLink.Base(_s.KstCall.Length > 0 ? _s.KstCall : _link.Hello.MyCall);
        bool keep = c.Direct && MainLink.Base(c.To) == me || _sked.Book.Items.Any(x => x.Open && MainLink.Base(x.Call) == MainLink.Base(c.Call));
        foreach (var f in freqs)
            _link.KstFreq(new YaContest.Core.Net.VhfLinkKstSpot { Call = c.Call, Loc = loc, FreqKHz = f, Text = text, TimeUtc = c.TimeUtc, Keep = keep });
    }

    /// <summary>Bande del contest da 50 MHz in su (vuoto = nessun contest: tutte).</summary>
    List<YaContest.Core.Model.Band> ContestBands() =>
        _link.Hello.Bands.Select(YaContest.Core.Model.Band.FromName).Where(b => b != null && b.LowKHz >= 50000).Select(b => b!).ToList();

    /// <summary>Locatore della stazione dall'elenco utenti della chat ("" se non c'è).</summary>
    string UserLocator(string call) =>
        _users.TryGetValue(call, out var u) && YaContest.Core.Geo.Locator.IsValid(u.Locator) ? u.Locator
        : _users.Values.FirstOrDefault(x => MainLink.Base(x.Call) == MainLink.Base(call) && YaContest.Core.Geo.Locator.IsValid(x.Locator))?.Locator ?? "";

    /// <summary>Elenco degli sked della sessione aperta in YA-CONTEST (un file per log).</summary>
    void LoadSkeds()
    {
        var h = _link.Hello;
        var key = h.Session.Length > 0 ? h.Session : h.Contest.Length > 0 ? h.Contest : "sked";
        if (key == _skedKey) return;
        _skedKey = key;
        var safe = new string(key.Select(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_' or '.' ? ch : '_').ToArray()).Trim('.');
        if (safe.Length == 0) safe = "sked";
        _sked.Load(Path.Combine(VhfSettings.SkedDir, safe + ".json"));
    }

    /// <summary>«Vai» su uno sked: il principale fa QSY, mette nominativo e locatore nel campo e gira il rotore.</summary>
    void SkedGo(YaContest.Core.Net.Sked s, bool longPath)
    {
        if (!_link.Connected) { ShowNote("⚠ YA-CONTEST non è collegato: la radio non si può spostare da qui", 15); return; }
        var loc = s.Locator.Length > 0 ? s.Locator : UserLocator(s.Call);
        // il giro d'ascolto lo ferma il principale, se l'antenna parte davvero
        _link.SkedGo(new YaContest.Core.Net.VhfLinkSkedGo { Id = s.Id, Call = s.Call, Loc = loc, FreqKHz = s.FreqKHz, Mode = s.Mode, Rotate = _s.SkedRotate, LongPath = longPath });
        if (!_users.ContainsKey(s.Call)) return;
        if (Writing) Select(s.Call); else Pick(s.Call);   // «Vai» sposta la radio, non il messaggio che si sta scrivendo
    }

    /// <summary>Ordine e filtri dell'elenco utenti (restano salvati).</summary>
    Control UserFilters()
    {
        var names = new[] { "nominativo", "azimut", "distanza" };
        var sort = new ComboBox { ItemsSource = names, SelectedIndex = Math.Max(0, Array.IndexOf(names, _s.UserSort)), FontSize = 12 };
        ToolTip.SetTip(sort, "Ordine dell'elenco; chi è già collegato va sempre in fondo");
        sort.SelectionChanged += (_, _) => { _s.UserSort = names[Math.Max(0, sort.SelectedIndex)]; _s.Save(); RenderUsers(); };
        var km = new TextBox { Text = _s.UserMaxKm > 0 ? _s.UserMaxKm.ToString() : "", Watermark = "km max", Width = 76, FontSize = 12 };
        ToolTip.SetTip(km, "Nasconde chi è più lontano (vuoto = nessun limite)");
        km.TextChanged += (_, _) => { _s.UserMaxKm = int.TryParse(km.Text, out var v) && v > 0 ? v : 0; RenderUsers(); };
        km.LostFocus += (_, _) => _s.Save();
        var away = new CheckBox { Content = "Nascondi assenti", IsChecked = _s.UserHideAway, FontSize = 12 };
        away.IsCheckedChanged += (_, _) => { _s.UserHideAway = away.IsChecked == true; _s.Save(); RenderUsers(); };
        var band = new CheckBox { Content = "Solo questa banda", IsChecked = _s.UserOnlyBand, FontSize = 12 };
        ToolTip.SetTip(band, "Nasconde chi nel nome dichiara solo altre bande, o di non essere QRV; chi non dichiara niente resta");
        band.IsCheckedChanged += (_, _) => { _s.UserOnlyBand = band.IsChecked == true; _s.Save(); RenderUsers(); };
        var p = new WrapPanel { Margin = new Thickness(0, 0, 0, 4), Children = { new TextBlock { Text = "Ordina per", Foreground = Muted, FontSize = 12, VerticalAlignment = VerticalAlignment.Center }, sort, km, away, band } };
        foreach (var c in p.Children) c.Margin = new Thickness(0, 0, 8, 0);
        return p;
    }

    void RenderUsers()
    {
        var myLoc = _link.Hello.MyLoc;
        var items = new List<Control>();
        var next = _sel.Length > 0 && !AsAlive ? CurrentWindows().FirstOrDefault(w => w.EndUtc >= DateTime.UtcNow) : null;
        var asBest = AsAlive ? Scatter.Best(_asLast) : null;   // con AirScout gli aerei sono i suoi
        var my = myLoc.Length >= 4 && YaContest.Core.Geo.Locator.IsValid(myLoc) ? Geo.FromLocator(myLoc) : (GeoPoint?)null;
        var opt = new KstListOptions { Sort = _s.UserSort, MaxKm = _s.UserMaxKm, HideAway = _s.UserHideAway, OnlyBand = _s.UserOnlyBand, HideWorked = _hideWorked.IsChecked == true };
        var rows = _users.Values.Select(u => my != null && YaContest.Core.Geo.Locator.IsValid(u.Locator)
            ? new KstUserRow(u, (int)YaContest.Core.Geo.Locator.IaruKm(myLoc, u.Locator), (int)YaContest.Core.Geo.Locator.Azimuth(myLoc, u.Locator), _link.Worked(u.Call))
            : new KstUserRow(u, null, null, _link.Worked(u.Call)));
        foreach (var r in KstUserList.Apply(rows, opt, Band, _sel))
        {
            var u = r.User; var worked = r.Worked;
            string km = r.Km?.ToString() ?? "", az = r.Az?.ToString() ?? "", air = "";
            if (u.Call == _sel && next != null) air = next.Now(DateTime.UtcNow) ? "ORA" : $"{(next.StartUtc - DateTime.UtcNow).TotalMinutes:0}m";
            else if (u.Call == _sel && asBest != null) air = asBest.Potential >= 100 || asBest.Minutes < 0.5 ? "ORA" : $"{asBest.Minutes:0}m";
            var done = _link.WorkedBands(u.Call);
            var other = r.Qrv.Bands.Where(b => !done.Contains(b, StringComparer.OrdinalIgnoreCase)).ToList();   // dichiarate nel nome, da fare
            var bands = string.Join(" ", done) + (r.Qrv.NotQrv ? " non QRV" : other.Count > 0 ? (done.Count > 0 ? " " : "") + "+" + string.Join(" ", other) : "");
            var tb = new TextBlock
            {
                FontFamily = Mono, FontSize = 13, Tag = u.Call,
                Text = Row(u.Call, u.Locator, km, az, air, bands),
                Foreground = u.Call == _sel ? Dx : worked || r.Qrv.NotQrv ? WorkedGrey : r.Qrv.Has(Band) == false ? OtherBand : NotWorked,
                FontStyle = u.Away ? FontStyle.Italic : FontStyle.Normal,
            };
            ToolTip.SetTip(tb, (u.Name.Length > 0 ? u.Name + " · " : "") + (worked ? "già collegato su " + Band : "da collegare su " + Band) + (r.Qrv.NotQrv ? " · nel nome dice di non essere QRV" : r.Qrv.Known ? " · bande dichiarate nel nome: " + string.Join(" ", r.Qrv.Bands) : "") + (u.Away ? " · assente" : ""));
            items.Add(tb);
        }
        _userList.ItemsSource = items;
        UpdateStatus();
        _tools?.OnUsersChanged();
    }

    bool HasText => !string.IsNullOrWhiteSpace(_input.Text);
    /// <summary>Si sta scrivendo un messaggio, o si sta per farlo (il cursore è nella casella).</summary>
    bool Writing => HasText || IsActive && _input.IsFocused;

    /// <summary>Stazione scelta qui dall'operatore: è anche il destinatario del messaggio diretto.</summary>
    void Pick(string call) { _to.Pick(call); RenderRecipient(); Select(call); }

    void RenderRecipient() => _direct.Content = _to.Call.Length > 0 ? "Diretto a " + _to.Call : "Diretto (nessuna stazione scelta)";

    void Select(string call)
    {
        if (call == _sel) return;
        _sel = call; _asLast = null; _planesAt = default;
        _dxTitle.Text = TryDx(out var u) ? $"{u.Call} {u.Locator}" : call;
        _tools.OnSelected(call, TryDx(out var su) ? su.Locator : "");
        RenderUsers(); RenderWindows(); PushAlerts();   // l'avviso del riflesso della stazione di prima va via subito
        _tick = 0;
    }

    bool TryDx(out KstUser u)
    {
        if (_sel.Length > 0 && _users.TryGetValue(_sel, out u!) && YaContest.Core.Geo.Locator.IsValid(u.Locator)) return true;
        u = null!; return false;
    }

    void SendInput()
    {
        var t = (_input.Text ?? "").Trim();
        if (t.Length == 0 || !_kst.Connected) return;
        bool direct = _direct.IsChecked == true && _to.Call.Length > 0 && !t.StartsWith("/");
        if (!_guard.MaySend(direct ? _to.Call : "", t, _s.KstExchangeCheck && _link.Hello.Contest.Length > 0 && !_link.Hello.StationLog))
        {
            ShowNote("⚠ Non mandato: nel messaggio ci sono i dati del QSO (rapporto con numero o locatore), che molti regolamenti vietano di passare in chat. Ancora Invio per mandarlo lo stesso, o cambia il testo", 0);
            return;
        }
        if (direct) { _kst.SayTo(_to.Call, t); if (_alerts.Answered(_to.Call, DateTime.UtcNow)) PushAlerts(); } else _kst.Say(t);
        _input.Text = ""; HideNote();
    }

    void PutInMain() { if (TryDx(out var u)) _link.PutCall(u.Call, u.Locator); }

    void Rotate()
    {
        if (!TryDx(out var u) || !YaContest.Core.Geo.Locator.IsValid(_link.Hello.MyLoc)) return;
        _tools.PauseTour();
        _link.Rotor(YaContest.Core.Geo.Locator.Azimuth(_link.Hello.MyLoc, u.Locator));
    }

    void FillAsText()
    {
        var now = DateTime.UtcNow;
        if (AsChoice.Best(Choices(null), now) is not { } c)
        {
            ShowNote(_sel.Length == 0 ? "Scegli prima una stazione nell'elenco utenti" : $"Nessun riflesso fra {AsChoice.MinMinutes} e {AsChoice.MaxMinutes} minuti verso " + _sel, 15);
            return;
        }
        Pick(_sel); _input.Text = c.Text; _input.Focus();
    }

    readonly AsAlarm _asAlarm = new();
    string AlarmKey => _sel + "|" + Band;

    /// <summary>Riflessi in arrivo verso la stazione scelta, dal più forte.</summary>
    /// <param name="ws">Finestre già calcolate; null = si calcolano adesso.</param>
    List<AsChoice> Choices(List<ScatterWindow>? ws)
    {
        if (!TryDx(out var u)) return new();
        if (AsAlive && _asLast is { } n) return AsChoice.From(n, _as!.LastAnswerUtc, Band);
        return YaContest.Core.Geo.Locator.IsValid(_link.Hello.MyLoc) ? AsChoice.From(Geo.FromLocator(_link.Hello.MyLoc), Geo.FromLocator(u.Locator), ws ?? CurrentWindows(), Band, BandMHz) : new();
    }

    /// <summary>In testa agli aerei la proposta di adesso: quella che il pulsante scrive in chat.</summary>
    void ShowChoice(List<AsChoice> l)
    {
        var now = DateTime.UtcNow;
        _asAlarm.Update(AlarmKey, l, now);
        _windows.Children.Insert(0, new TextBlock
        {
            FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap,
            Text = AsChoice.Best(l, now) is { } c ? $"Da proporre: {c.Plane} alle {c.AtUtc:HH:mm:ss} UTC, fra {(c.AtUtc - now).TotalMinutes:0} min" + (c.Seconds > 0 ? $", {c.Seconds} s" : "")
                : $"Da proporre: nessun riflesso fra {AsChoice.MinMinutes} e {AsChoice.MaxMinutes} minuti",
        });
    }

    /// <summary>Riflesso che comincia entro un minuto verso la stazione scelta, se non è già a log su questa banda.</summary>
    YaContest.Core.Net.VhfLinkAlert? PlaneAlert()
    {
        if (!_s.PlaneAlert || !TryDx(out var u) || _asAlarm.Due(AlarmKey, DateTime.UtcNow) is not { } c || _link.Worked(u.Call, Band)) return null;
        return new()
        {
            Id = "p:" + u.Call + ":" + c.Plane, Kind = YaContest.Core.Net.VhfLinkAlert.Plane, Call = u.Call, Loc = u.Locator, TimeUtc = c.AtUtc,
            Text = c.Plane + (c.Seconds > 0 ? $" · {c.Seconds} s" : ""),
        };
    }

    /// <summary>AirScout ha risposto da meno di 30 secondi: gli aerei sono i suoi, il calcolo interno è fermo.</summary>
    bool AsAlive => _as != null && (DateTime.UtcNow - _as.LastAnswerUtc).TotalSeconds < 30;

    void RestartAirScout()
    {
        _as?.Dispose(); _as = null; _asLast = null;
        if (!_s.AirScout) return;
        try { var cl = _as = new AirScoutClient(_s.AirScoutHost, _s.AirScoutPort, _s.AirScoutClient); cl.Nearest += n => Dispatcher.UIThread.Post(() => { if (_as == cl && TryDx(out var u) && n.DxCall.Equals(u.Call, StringComparison.OrdinalIgnoreCase)) { _asLast = n; RenderWindows(); } }); }
        catch (Exception ex) { _airState = "AirScout: " + ex.Message; }
    }

    void OnTick()
    {
        _tick++;
        _sked.Tick();
        PushAlerts();
        if (_note.IsVisible && DateTime.UtcNow > _noteUntil) HideNote();
        if (_toEnd.IsVisible && ChatAtEnd()) { _unread = 0; _toEnd.IsVisible = false; }
        _tools.Tick();
        if (!TryDx(out var u) || !YaContest.Core.Geo.Locator.IsValid(_link.Hello.MyLoc)) return;
        // AirScout ogni 10 s; se non risponde da 30 s si usa il calcolo interno
        if (_as != null && _tick % 10 == 1) _as.AskPath(Band, _link.Hello.MyCall, _link.Hello.MyLoc, u.Call, u.Locator);
        if (!AsAlive && (DateTime.UtcNow - _planesAt).TotalSeconds >= Math.Max(15, _s.AirPollSeconds)) _ = FetchAsync(u);
        if (_tick % 5 == 0) RenderWindows();
    }

    async Task FetchAsync(KstUser u)
    {
        _planesAt = DateTime.UtcNow;
        _fetchCts?.Cancel(); _fetchCts = new CancellationTokenSource();
        var me = Geo.FromLocator(_link.Hello.MyLoc); var dx = Geo.FromLocator(u.Locator);
        try
        {
            if (_dem.AllowDownload) _ = TerrainAsync(me, dx, _fetchCts.Token);
            _planes = await _feed.FetchAsync(me, dx, _fetchCts.Token);
            if (_s.SideScatter)
            {
                double ant = _s.AntennaM, k = _s.KFactor;
                _sides = await Task.Run(() => (_dem.Station(me, ant, k), _dem.Station(dx, 10, k)));
            }
            _airState = _feed.LastSource.Length > 0 ? $"aerei: {_planes.Count} da {_feed.LastSource}" : "aerei: nessuna fonte disponibile" + (_feed.LastError.Length > 0 ? " (" + _feed.LastError + ")" : "");
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { _airState = "aerei: " + ex.Message; }
        UpdateStatus(); RenderWindows(); RenderUsers();
    }

    (ScatterStation Me, ScatterStation Dx)? _sides;

    /// <summary>Terreno lungo il percorso e, per i riflessi laterali, anche tutto intorno alle due stazioni: in fila, mai due volte la stessa tessera.</summary>
    async Task TerrainAsync(GeoPoint me, GeoPoint dx, CancellationToken ct)
    {
        try { await _dem.EnsurePathAsync(me, dx, 50, ct); if (!_s.SideScatter) return; await _dem.EnsurePathAsync(me, me, 50, ct); await _dem.EnsurePathAsync(dx, dx, 50, ct); } catch (OperationCanceledException) { }
    }

    double BandMHz => (YaContest.Core.Model.Band.FromName(Band)?.LowKHz ?? 144000) / 1000.0;

    /// <summary>Aerei fuori dalla linea diretta: tutti e due puntano l'aereo. Clic = la mia antenna va lì.</summary>
    void RenderSides(GeoPoint dx, DateTime now)
    {
        if (!_s.SideScatter || _sides is not { } st || !st.Dx.P.Equals(dx)) return;
        var l = SideScatter.Windows(st.Me, st.Dx, _planes, now, BandMHz, new ScatterOptions { K = _s.KFactor });
        _windows.Children.Add(new TextBlock { Text = "Riflessi laterali (beta) — puntate tutti e due l'aereo, non l'altra stazione. Clic = gira la tua antenna", Foreground = Muted, Margin = new Thickness(0, 8, 0, 0), TextWrapping = TextWrapping.Wrap });
        if (l.Count == 0) { _windows.Children.Add(new TextBlock { Text = "Nessun aereo laterale nei prossimi 15 minuti.", Foreground = Muted }); return; }
        _windows.Children.Add(new TextBlock { FontFamily = Mono, Foreground = Muted, Text = $"{Lang.T("inizio"),-8} {Lang.T("durata"),6} {Lang.T("volo"),-9} {"FL",4} {Lang.T("az. mio/DX"),10} {Lang.T("piega"),6} {Lang.T("perdita"),12}" });
        foreach (var w in l.Take(12))
        {
            var loss = w.BestLossDb is { } b && w.WorstLossDb is { } p ? $"-{b:0}…-{p:0} dB" : "?";
            var tb = new TextBlock
            {
                FontFamily = Mono, Background = Brushes.Transparent, Cursor = new Cursor(StandardCursorType.Hand),
                Text = $"{w.StartUtc:HH:mm:ss} {w.Seconds,5}s {w.Plane.Label,-9} {w.Plane.AltM / 0.3048 / 100,4:000} {$"{w.MyAz:0}°/{w.DxAz:0}°",10} {w.DeviationDeg,5:0}° {loss,12}",
                Foreground = w.Now(now) ? Now : (w.StartUtc - now).TotalMinutes < 3 ? Soon : Text,
            };
            var az = w.MyAz; tb.PointerPressed += (_, _) => { _tools.PauseTour(); _link.Rotor(az); };
            _windows.Children.Add(tb);
        }
    }

    List<ScatterWindow> CurrentWindows()
    {
        if (!TryDx(out var u) || !YaContest.Core.Geo.Locator.IsValid(_link.Hello.MyLoc)) return new();
        var o = new ScatterOptions { CorridorKm = _s.CorridorKm, K = _s.KFactor, MyAntM = _s.AntennaM };
        o.LineOfSight = (st, pl, alt) => _dem.LineOfSight(st, st.Equals(Geo.FromLocator(_link.Hello.MyLoc)) ? _s.AntennaM : 10, pl, alt, _s.KFactor, wait: false);
        return Scatter.Windows(Geo.FromLocator(_link.Hello.MyLoc), Geo.FromLocator(u.Locator), _planes, DateTime.UtcNow, o);
    }

    void RenderWindows()
    {
        _windows.Children.Clear();
        if (!TryDx(out var u)) { _windows.Children.Add(new TextBlock { Text = "Scegli una stazione nell'elenco utenti (o scrivi il nominativo in YA-CONTEST).", Foreground = Muted }); return; }
        var now = DateTime.UtcNow;
        if (AsAlive && _asLast != null)
        {
            _windows.Children.Add(new TextBlock { Text = "AirScout — aerei più vicini al percorso (potenziale 100 = adesso, 50 = può arrivarci)", Foreground = Muted });
            foreach (var p in _asLast.Planes.OrderByDescending(p => p.Potential).ThenBy(p => p.Minutes))
                _windows.Children.Add(new TextBlock
                {
                    FontFamily = Mono, Text = $"{p.Flight,-9} {p.Category,-4} {p.DistKm,6:0} km  pot. {p.Potential,3}  fra {p.Minutes,4:0.0} min",
                    Foreground = p.Potential >= 100 ? Now : p.Potential >= 50 ? Soon : Muted,
                });
            ShowChoice(Choices(null));
            return;
        }
        if (!YaContest.Core.Geo.Locator.IsValid(_link.Hello.MyLoc)) { _windows.Children.Add(new TextBlock { Text = "Manca il locatore della stazione in YA-CONTEST.", Foreground = Muted }); return; }
        var ws = CurrentWindows();
        _windows.Children.Add(new TextBlock { FontFamily = Mono, Foreground = Muted, Text = $"{Lang.T("inizio"),-7} {Lang.T("durata"),6} {Lang.T("volo"),-9} {"FL",4} {Lang.T("dal percorso"),12} {Lang.T("elev. mia/DX"),13} {Lang.T("zona forte"),10}" });
        var (gMe, gDx) = (Geo.FromLocator(_link.Hello.MyLoc), Geo.FromLocator(u.Locator));
        if (_planes.Count > 0) ShowChoice(Choices(ws));
        if (ws.Count == 0) { _windows.Children.Add(new TextBlock { Text = _planes.Count == 0 ? "Nessun dato sugli aerei (vedi la barra in alto)." : "Nessuna finestra nei prossimi 15 minuti.", Foreground = Muted }); if (_planes.Count > 0) RenderSides(gDx, now); return; }
        foreach (var w in ws.Take(30))
        {
            int strong = SideScatter.StrongSeconds(gMe, gDx, w, BandMHz);
            var tb = new TextBlock
            {
                FontFamily = Mono,
                Text = $"{w.StartUtc:HH:mm:ss} {w.Seconds,5}s {w.Plane.Label,-9} {w.AltM / 0.3048 / 100,4:000} {w.CrossKm,9:0.0} km {w.MyElev,5:0.0}°/{w.DxElev,4:0.0}° {(strong > 0 ? strong + "s" : "–"),10}",
                Foreground = w.Now(now) ? Now : (w.StartUtc - now).TotalMinutes < 3 ? Soon : Text,
            };
            _windows.Children.Add(tb);
        }
        RenderSides(gDx, now);
    }

    void UpdateStatus()
    {
        var link = _link.Connected ? $"YA-CONTEST: {_link.Hello.MyCall} {_link.Hello.MyLoc} · {_link.Hello.Contest} · banda {Band}" : "YA-CONTEST: in collegamento…";
        var asTxt = _as == null ? "AirScout spento" : (DateTime.UtcNow - _as.LastAnswerUtc).TotalSeconds < 30 ? "AirScout attivo" : "AirScout non risponde (calcolo interno)";
        _status.Text = $"{link}   ·   {_kstState}{RoomText} ({_users.Count} utenti)   ·   {asTxt}" + (_airState.Length > 0 ? "   ·   " + _airState : "");
        RenderRoom();
    }
}
