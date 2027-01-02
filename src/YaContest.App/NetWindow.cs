// YA-CONTEST — GPL-3.0-or-later
// «Postazioni in rete»: che cosa fanno le altre, messaggi e passaggio di un nominativo. Tasti e segni come QARTest: Alt+J le
// stazioni, Alt+G scrive un messaggio, Alt+I i messaggi (qui la stessa finestra), pallino giallo a chi trasmette, asterisco
// davanti a chi ha scritto solo a noi. Un messaggio che arriva la fa comparire senza toglierle i tasti al nominativo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed class NetWindow : Window
{
    const string Everyone = "tutti";
    static readonly string[] Heads = { "", "Postazione", "Operatore", "Banda", "Frequenza", "Modo", "", "QSO", "Ultimo QSO", "Linea", "Sue bande" };

    readonly MainWindow _w;
    readonly Grid _table = new() { Margin = new Thickness(10, 8), ColumnDefinitions = new ColumnDefinitions("18,Auto,Auto,Auto,Auto,Auto,Auto,Auto,Auto,Auto,*") };
    readonly StackPanel _list = new() { Margin = new Thickness(10, 6), Spacing = 3 };
    readonly ScrollViewer _scroll;
    readonly ComboBox _to = new() { MinWidth = 110 };
    readonly TextBox _text = new() { Watermark = "Messaggio (Invio manda)" };
    readonly Button _pass = new() { Content = "Passa nominativo" };
    readonly Button _newPc = new() { FontSize = 12, Padding = new Thickness(8, 1), Margin = new Thickness(10, 0), IsVisible = false };   // solo sulla principale con la porta per internet aperta
    readonly TextBlock _note = Ui.Text("", 12, false, "YaMuted");
    readonly TextBlock _qtc = Ui.Text("", 12);
    readonly Button _qtcPick = new() { Content = "Chi manda i QTC…", FontSize = 12, Padding = new Thickness(8, 1) };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    string _shown = "";
    int _lines;

    public NetWindow(MainWindow w)
    {
        _w = w;
        Title = "Postazioni in rete"; ShowInTaskbar = false; MinWidth = 420; MinHeight = 220;
        this.Res(BackgroundProperty, "YaPanel");
        Place();

        _scroll = new ScrollViewer { Content = _list };
        ToolTip.SetTip(_pass, "Manda alla postazione scelta il nominativo nel campo e la frequenza: lo trova qui e nella sua band map");
        var send = new Button { Content = "Invia" };
        send.Click += (_, _) => Send();
        _pass.Click += (_, _) => Pass();
        var row = new DockPanel { Margin = new Thickness(10, 4) };
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 0, 6, 0), Children = { Ui.Text("A:", 13), _to } };
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(6, 0, 0, 0), Children = { send, _pass } };
        DockPanel.SetDock(left, Dock.Left); DockPanel.SetDock(right, Dock.Right);
        row.Children.Add(left); row.Children.Add(right); row.Children.Add(_text);
        var auto = new CheckBox { Content = "Compare da sola quando arriva un messaggio", FontSize = 12, IsChecked = w.Settings.NetPopup };
        auto.IsCheckedChanged += (_, _) => { w.Settings.NetPopup = auto.IsChecked == true; w.Settings.Save(); };
        var foot = new DockPanel { Margin = new Thickness(10, 0, 10, 6) };
        ToolTip.SetTip(_newPc, "Un PC mai visto può chiedere di entrare da internet solo in questi dieci minuti: poi si confronta il codice a voce");
        _newPc.Click += (_, _) => { _w.Services?.LetNewIn(); Fill(); };
        DockPanel.SetDock(auto, Dock.Left); foot.Children.Add(auto); DockPanel.SetDock(_newPc, Dock.Left); foot.Children.Add(_newPc); _note.HorizontalAlignment = HorizontalAlignment.Right; foot.Children.Add(_note);

        // WAE: chi manda i QTC (solo se la regola c'è); la scelta è della principale
        _qtcPick.Click += (_, _) => _w.Services?.ChooseQtcSender();
        _qtc.TextWrapping = TextWrapping.Wrap; _qtc.VerticalAlignment = VerticalAlignment.Center;
        var qtc = new DockPanel { Margin = new Thickness(10, 0, 10, 4) };
        DockPanel.SetDock(_qtcPick, Dock.Right); qtc.Children.Add(_qtcPick); qtc.Children.Add(_qtc);

        var root = new DockPanel();
        DockPanel.SetDock(_table, Dock.Top); DockPanel.SetDock(qtc, Dock.Bottom); DockPanel.SetDock(foot, Dock.Bottom); DockPanel.SetDock(row, Dock.Bottom);
        root.Children.Add(_table); root.Children.Add(foot); root.Children.Add(qtc); root.Children.Add(row);
        root.Children.Add(new Border { Child = _scroll, BorderThickness = new Thickness(0, 1) }.Res(Border.BorderBrushProperty, "YaBorder"));
        Content = root;

        AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        _timer.Tick += (_, _) => Fill();
        Opened += (_, _) => { Fill(); FillMessages(); _timer.Start(); };
        Closing += (_, _) => Remember();
        Closed += (_, _) => _timer.Stop();   // non in Closing: con «Resta» alla domanda di chiusura la finestra rimane e si deve aggiornare
    }

    // ------------------------------------------------------------------ posto sullo schermo
    void Place()
    {
        var s = _w.Settings;
        Width = Math.Max(MinWidth, s.NetWinW); Height = Math.Max(MinHeight, s.NetWinH);
        var p = new PixelPoint(s.NetWinX, s.NetWinY);
        // lo schermo di allora può non esserci più: si torna al centro
        bool seen = s.NetWinX != int.MinValue && _w.Screens.All.Any(x => x.WorkingArea.Contains(p + new PixelPoint(40, 10)));
        WindowStartupLocation = seen ? WindowStartupLocation.Manual : WindowStartupLocation.CenterOwner;
        if (seen) Position = p;
    }

    void Remember()
    {
        if (WindowState != WindowState.Normal) return;
        var s = _w.Settings;
        (s.NetWinX, s.NetWinY, s.NetWinW, s.NetWinH) = (Position.X, Position.Y, Bounds.Width, Bounds.Height);
        s.Save();
    }

    // ------------------------------------------------------------------ tabella e messaggi
    void Fill()
    {
        _qtc.Text = _w.Services?.QtcSenderLine ?? ""; _qtc.IsVisible = _qtc.Text.Length > 0; _qtcPick.IsVisible = _w.Services?.CanChooseQtcSender == true;
        var rows = _w.Services?.Stations() ?? new();
        var others = rows.Where(r => !r.Mine).Select(r => r.Status.Station).ToList();
        string Line(StationRow r) => r.Mine ? "" : _w.Services?.LineOf(r.Status.Station) ?? "";
        var net = _w.Services?.InternetState ?? default;
        var key = string.Join("\n", rows.Select(r => $"{r.Mine}|{r.OnAir}|{r.Status.Station}|{r.Status.Operator}|{r.Status.Band}|{r.Freq}|{r.Status.Mode}|{r.RunText}|{r.Qsos}|{r.Last}|{Line(r)}|{r.BandsText}")) + $"\n{net}";
        if (key == _shown && _table.Children.Count > 0) return;
        _shown = key;
        _note.Text = rows.Count == 0 ? "Multi-operatore spento (Impostazioni › Rete)" : others.Count == 0 ? "Nessun'altra postazione collegata" : "";
        if (net.Port > 0) _note.Text += (_note.Text.Length > 0 ? ". " : "") + $"Internet: porta {net.Port}" + (net.Rejected > 0 ? $", {net.Rejected} tentativi respinti" : "");
        _newPc.IsVisible = net.Port > 0;
        _newPc.Content = net.NewMinutes > 0 ? $"Si aspetta un PC nuovo, {net.NewMinutes} min (ferma)" : "Fai entrare un PC nuovo";
        var was = _to.SelectedItem as string;
        if (_to.ItemsSource is not List<string> l || !l.Skip(1).SequenceEqual(others))
        {
            _to.ItemsSource = others.Prepend(Everyone).ToList();
            _to.SelectedIndex = Math.Max(0, others.IndexOf(was ?? "") + 1);
        }
        _table.Children.Clear(); _table.RowDefinitions.Clear();
        for (int i = 0; i <= rows.Count; i++) _table.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        void Cell(int r, int c, Control t) { Grid.SetRow(t, r); Grid.SetColumn(t, c); _table.Children.Add(t); }
        for (int c = 0; c < Heads.Length; c++) { var t = Ui.Text(Heads[c], 11, false, "YaMuted"); t.Margin = new Thickness(0, 0, 14, 2); Cell(0, c, t); }
        for (int i = 0; i < rows.Count; i++)
        {
            var r = rows[i];
            var back = new Border { Background = Brushes.Transparent, CornerRadius = new CornerRadius(3) };
            if (r.Mine) back.Res(Border.BackgroundProperty, "YaAccentSoft");   // la nostra, sempre in evidenza
            else back.PointerPressed += (_, _) => _to.SelectedItem = r.Status.Station;   // clic sulla riga = destinatario
            Grid.SetColumnSpan(back, Heads.Length); Cell(i + 1, 0, back);
            var texts = new[] { "", r.Status.Station, r.Status.Operator, TxBan.BandName(r.Status.Band), r.Freq, r.Status.Mode.ToString(), r.RunText, r.Qsos.ToString(), r.Last, Line(r), r.BandsText };
            for (int c = 1; c < texts.Length; c++) { var t = Ui.Text(texts[c], 13, c == 1, mono: c == 4); t.Margin = new Thickness(0, 2, 14, 2); t.IsHitTestVisible = false; Cell(i + 1, c, t); }
            if (r.OnAir) Cell(i + 1, 0, new Avalonia.Controls.Shapes.Ellipse { Width = 10, Height = 10, Fill = Brushes.Gold, Stroke = Brushes.Black, StrokeThickness = 1, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center });
        }
    }

    /// <summary>Righe nuove in fondo; quelle vecchie restano.</summary>
    public void FillMessages()
    {
        var all = _w.Services?.NetMessages;
        if (all == null) return;
        if (all.Count < _lines) { _list.Children.Clear(); _lines = 0; }
        var me = _w.Services!.NetStation;
        for (; _lines < all.Count; _lines++)
        {
            var m = all[_lines];
            var t = Ui.Text(m.Line(me), 13, !string.Equals(m.From, me, StringComparison.OrdinalIgnoreCase)); t.TextWrapping = TextWrapping.Wrap;
            if (m.Pass is not { } p || string.Equals(m.From, me, StringComparison.OrdinalIgnoreCase)) { _list.Children.Add(t); continue; }
            var go = new Button { Content = $"Vai a {p.Call}", FontSize = 12, Padding = new Thickness(8, 1), Margin = new Thickness(8, 0, 0, 0) };
            go.Click += (_, _) => { _w.Services?.GoToPassed(p, m.From); BackToLog(); };
            var dp = new DockPanel(); DockPanel.SetDock(go, Dock.Right); dp.Children.Add(go); dp.Children.Add(t);
            _list.Children.Add(dp);
        }
        Dispatcher.UIThread.Post(_scroll.ScrollToEnd, DispatcherPriority.Background);
    }

    // ------------------------------------------------------------------ comandi
    string To => _to.SelectedIndex > 0 ? (string)_to.SelectedItem! : "";

    void Send()
    {
        var text = (_text.Text ?? "").Trim();
        if (text.Length == 0) return;
        if (_w.Services?.SendChat(text, To) != true) { _note.Text = "Nessuna rete: messaggio non mandato"; return; }
        _text.Text = "";
        BackToLog();
    }

    void Pass()
    {
        // con una sola altra postazione non c'è da scegliere
        var to = To.Length > 0 ? To : _to.ItemCount == 2 ? (string)((List<string>)_to.ItemsSource!)[1] : "";
        if (to.Length == 0) { _note.Text = "Scegli la postazione a cui passarlo"; return; }
        if (_w.Services?.PassCall(to) is { } why) { _note.Text = why; return; }
        BackToLog();
    }

    public void WriteMessage() { Activate(); _text.Focus(); }

    void BackToLog() { _w.Activate(); _w.FocusCall(); }

    void OnKey(object? _, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && _text.IsFocused) Send();
        else if (e.Key == Key.Escape) { _w.StopSending(); BackToLog(); }   // Esc ferma sempre la trasmissione, da qualunque finestra
        else if (e.Key is Key.J or Key.I && e.KeyModifiers == KeyModifiers.Alt) { Close(); BackToLog(); }
        else if (e.Key == Key.G && e.KeyModifiers == KeyModifiers.Alt) _text.Focus();
        else return;
        e.Handled = true;
    }
}
