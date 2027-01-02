// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using QtcTurn = YaContest.Core.MultiOp.QtcTurn;

namespace YaContest.App;

/// <summary>
/// Finestra dei QTC del WAE (Alt+Q). Ricezione (europei): la serie dettata in CW/SSB si scrive a mano (ora, nominativo,
/// numero); in RTTY un clic su una riga del testo ricevuto (o una riga incollata nel campo «Riga») la divide nei tre campi,
/// e l'intestazione «QTC 3/10» compila la serie. Invio (da fuori Europa, o in RTTY): la prossima serie di al massimo 10 QSO
/// non ancora passati, mai i QSO della stazione stessa, entro i 10 QTC per stazione; «Trasmetti» la manda, «Segna come
/// passati» la registra e prepara la successiva. La finestra non è modale: si continua a cliccare sul testo ricevuto.
/// </summary>
public sealed class QtcWindow : Window
{
    /// <summary>La finestra aperta (una sola alla volta).</summary>
    public static QtcWindow? Current { get; private set; }

    readonly MainWindow _w;
    bool _send;
    readonly TextBox _with = new() { FontFamily = Ui.Mono, Width = 120, Watermark = "Stazione" };
    readonly TextBox _group = new() { FontFamily = Ui.Mono, Width = 90, Watermark = "n/righe" };
    readonly TextBox _paste = new() { FontFamily = Ui.Mono, Width = 300, Watermark = "Riga ricevuta (es. 1234 DL1ABC 567 o 1234/DL1ABC/567)" };
    readonly ToggleSwitch _mode = new() { OnContent = "Invio", OffContent = "Ricezione", FontSize = 11 };
    readonly TextBlock _info = Ui.Text("", 12, true, "YaNew");
    readonly TextBlock _queue = Ui.Text("", 11, false, "YaMuted");
    readonly List<(TextBox t, TextBox c, TextBox n, StackPanel row)> _lines = new();
    readonly Button _save = new() { Content = "Registra serie (Ctrl+Invio)", FontSize = 12 };
    readonly Button _tx = new() { Content = "Trasmetti serie", FontSize = 12 };
    readonly Button _next = new() { Content = "Altra serie", FontSize = 12 };
    int _left;
    readonly QtcReceipt _rx, _sx;   // serie ricevuta e serie trasmessa, non ancora salvate
    bool _aired;             // la serie nelle caselle è stata trasmessa
    DateTime _airedUtc;
    List<QtcPick> _picks = new();   // i QSO delle righe preparate, com'erano
    bool _filling, _closing;

    public bool Receiving => !_send;
    bool Aired => _send && _aired && Filled().Count > 0;
    /// <summary>Stazione a cui è stata mandata una serie non ancora salvata; "" se non ce n'è.</summary>
    public string SentTo => Aired && _sx.From is { Length: > 0 } f ? f : _sx.Parked?.Station ?? "";
    QtcTurn Turn => SentTo.Length > 0 ? QtcTurn.Alone : _w.Services?.QtcTurnNow() ?? QtcTurn.Alone;
    public string With => (_with.Text ?? "").Trim().ToUpperInvariant();

    QtcWindow(MainWindow w)
    {
        _w = w;
        Title = "QTC (WAE)";
        SizeToContent = SizeToContent.WidthAndHeight; CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        Ui.Upper(_with); Ui.Upper(_paste);
        var sp = new StackPanel { Margin = new Thickness(14), Spacing = 6 };
        var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        head.Children.Add(Ui.Text("Con", 12, false, "YaMuted")); head.Children.Add(_with);
        head.Children.Add(Ui.Text("Serie", 12, false, "YaMuted")); head.Children.Add(_group);
        head.Children.Add(_mode);
        foreach (var c in head.Children) c.VerticalAlignment = VerticalAlignment.Center;
        sp.Children.Add(head);
        sp.Children.Add(_info);
        var pr = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        pr.Children.Add(Ui.Text("Riga", 12, false, "YaMuted")); pr.Children.Add(_paste);
        foreach (var c in pr.Children) c.VerticalAlignment = VerticalAlignment.Center;
        sp.Children.Add(pr);
        for (int i = 0; i < 10; i++)
        {
            var r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
            var t = new TextBox { Width = 64, FontFamily = Ui.Mono, Watermark = "hhmm", MaxLength = 4 };
            var c = new TextBox { Width = 130, FontFamily = Ui.Mono, Watermark = "Nominativo" }; Ui.Upper(c);
            var n = new TextBox { Width = 64, FontFamily = Ui.Mono, Watermark = "Nr", MaxLength = 4 };
            r.Children.Add(Ui.Text($"{i + 1,2}", 12, false, "YaMuted", true)); r.Children.Add(t); r.Children.Add(c); r.Children.Add(n);
            r.Children[0].VerticalAlignment = VerticalAlignment.Center;
            int k = i;
            // Invio sul numero: riga successiva; Ctrl+Invio ovunque: registra
            n.KeyDown += (_, e) => { if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None && k < 9) { _lines[k + 1].t.Focus(); e.Handled = true; } };
            _lines.Add((t, c, n, r)); sp.Children.Add(r);
        }
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        var close = new Button { Content = "Chiudi (Esc)", FontSize = 12 };
        btns.Children.Add(_save); btns.Children.Add(_tx); btns.Children.Add(_next); btns.Children.Add(close);
        sp.Children.Add(btns);
        sp.Children.Add(_queue);
        var hint = Ui.Text("In CW e SSB scrivi le righe dettate; in RTTY clicca su una riga del testo ricevuto (o incollala in «Riga»): "
            + "ora, nominativo e numero vanno nella prima riga libera, «QTC 3/10» compila la serie. Separatori ammessi: spazio, / e -.", 11, false, "YaMuted");
        hint.TextWrapping = TextWrapping.Wrap; hint.MaxWidth = 460;
        sp.Children.Add(hint);
        Content = sp;

        _save.Click += (_, _) => Save();
        _tx.Click += (_, _) => Transmit();
        _next.Click += (_, _) => _sx.Leave(PrepareSend);
        close.Click += (_, _) => Close();
        _rx = new QtcReceipt(w, this, ".qtc2.json", () => _send ? null : (_group.Text ?? "", Data()), () => With,
            clear: ClearRows, moved: () => { Refresh(); SuggestGroup(); }, put: c => { _with.Text = c; Refresh(); });
        _sx = new QtcReceipt(w, this, ".qtctx2.json", () => Aired ? (_group.Text ?? "", Data()) : null, () => With,
            clear: () => { ClearRows(); _aired = false; }, moved: PrepareSend, put: c => { _with.Text = c; Refresh(); }, picks: () => _picks);
        // da ricezione a invio con righe non salvate: prima si decide di quelle
        _mode.IsCheckedChanged += (_, _) =>
        {
            bool send = _mode.IsChecked == true;
            if (_filling || send == _send) return;
            void Go() { _send = send; SetMode(); if (!send) { ClearRows(); SuggestGroup(); } Refresh(); if (_send) PrepareSend(); }
            (send ? _rx : _sx).Leave(Go, SetMode);
        };
        _with.LostFocus += (_, _) => { Refresh(); if (!_send) _rx.Settle(); else if (Aired) _sx.Settle(); };
        _group.TextChanged += (_, _) => { if (!_send) _rx.Touch(); else if (Aired) _sx.Touch(); };
        foreach (var (t, c, n, _) in _lines) foreach (var tb in new[] { t, c, n }) tb.TextChanged += (_, _) => { if (!_send) _rx.Touch(); else if (Aired) _sx.Touch(); };
        // chiudendo con righe non salvate si decide; se si chiude il programma restano accanto al log
        Closing += (_, e) =>
        {
            if (e.CloseReason != WindowCloseReason.WindowClosing) { _rx.Flush(); _sx.Flush(); return; }
            if (_closing || Filled().Count == 0 || _send && !_aired) return;
            e.Cancel = true;
            (_send ? _sx : _rx).Leave(() => { _closing = true; Avalonia.Threading.Dispatcher.UIThread.Post(Close); });
        };
        Activated += (_, _) => CheckSession();
        _paste.KeyDown += (_, e) => { if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None) { AcceptLine(_paste.Text ?? ""); _paste.Text = ""; e.Handled = true; } };
        _paste.TextChanged += (_, _) =>
        {
            // incollata una riga intera: si divide subito
            var t = _paste.Text ?? "";
            if (t.Contains('\n') || t.Contains('\r')) { foreach (var l in t.Split('\n', '\r')) AcceptLine(l); _paste.Text = ""; }
        };
        // prima dei campi (tunnel): Ctrl+Invio registra da qualsiasi campo, Esc chiude
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape) { Close(); e.Handled = true; }
            else if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control) { Save(); e.Handled = true; }
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        Closed += (_, _) => { if (Current == this) Current = null; _w.FocusCall(); };
    }

    /// <summary>Apre (o riporta in primo piano) la finestra per <paramref name="call"/>: ricezione se il regolamento ammette di
    /// ricevere QTC da lui, altrimenti invio con la serie già pronta.</summary>
    public static void Open(MainWindow w, string call)
    {
        var s = w.Session;
        if (s?.Def.Qtc is not { Enabled: true }) { w.Toast("Questo contest non ha QTC"); return; }
        call = (call ?? "").Trim().ToUpperInvariant();
        var win = Current;
        if (win == null) { win = Current = new QtcWindow(w); win.Show(w); }
        else win.Activate();
        win.Start(call);
    }

    List<QtcRowData> Data() => _lines.Select(l =>
    {
        var t = (l.t.Text ?? "").Trim();
        return new QtcRowData(t.Length == 3 && t.All(char.IsDigit) ? "0" + t : t, (l.c.Text ?? "").Trim().ToUpperInvariant(), (l.n.Text ?? "").Trim(), AtUtc: _send && _aired ? _airedUtc : default);
    }).ToList();

    void ClearRows() { foreach (var l in _lines) { l.t.Text = ""; l.c.Text = ""; l.n.Text = ""; } _group.Text = ""; }
    void SetMode() { _filling = true; _mode.IsChecked = _send; _filling = false; }
    // la serie la numera chi la manda: qui si prepara il numero di righe, il numero della serie arriva con «QTC n/m»
    void SuggestGroup() => _group.Text = _left > 0 ? $"/{Math.Min(10, _left)}" : "";

    /// <summary>Log cambiato a finestra aperta: le righe di prima restano accanto al loro log.</summary>
    void CheckSession()
    {
        if (!(_rx.CheckSession() | _sx.CheckSession())) return;
        ClearRows(); _aired = false; _picks.Clear();
        if (_w.Session?.Def.Qtc is not { Enabled: true }) { _closing = true; Avalonia.Threading.Dispatcher.UIThread.Post(Close); return; }
        Refresh();
    }

    void Start(string call)
    {
        CheckSession();
        if (_rx.Busy || _sx.Busy) return;
        var s = _w.Session!;
        bool open = !_send && Filled().Count > 0 || Aired;
        if (!open && (_rx.Parked ?? _sx.Parked) != null)
        {   // righe rimaste dall'ultima volta: con la loro stazione
            _send = _rx.Parked == null; SetMode();
            var left = (_send ? _sx : _rx).Take()!;
            _aired = _send; _airedUtc = left.Rows.Max(r => r.AtUtc);
            if (_send) ClearRows();
            for (int i = 0; i < Math.Min(10, left.Rows.Count); i++) { var l = _lines[i]; l.t.Text = left.Rows[i].Time; l.c.Text = left.Rows[i].Call; l.n.Text = left.Rows[i].Nr; }
            _group.Text = left.Group; _with.Text = left.Station; open = true;
            _w.Toast(_send ? $"Serie QTC {left.Group} mandata a {left.Station} non ancora salvata" : $"Righe QTC di {left.Station} non ancora salvate");
        }
        if (open)
        {   // mai buttate: se la stazione chiesta è un'altra, prima si decide di queste
            if (call.Length >= 3) _with.Text = call;
            Refresh(); (_send ? _sx : _rx).Settle(); return;
        }
        _with.Text = call;
        ClearRows(); _aired = false;
        var (rx, tx) = call.Length >= 3 ? QtcRules.Allowed(s.Engine, call) : (true, false);
        _send = !rx && tx;
        SetMode();
        Refresh();
        if (_send) PrepareSend();
        else
        {
            SuggestGroup();
            _group.Focus(); _group.CaretIndex = 0;
        }
    }

    /// <summary>Righe ancora possibili, informazioni e righe attive (quelle oltre il limite si spengono).</summary>
    public void Refresh()
    {
        var s = _w.Session;
        if (s == null) return;
        var with = With;
        _left = with.Length >= 3 ? QtcSeries.Left(s.Engine, s.Qtcs, with) : 10;   // direzione non ammessa: si avvisa, le righe restano
        var (rx, tx) = with.Length >= 3 ? QtcRules.Allowed(s.Engine, with) : (true, true);
        string info;
        if (with.Length < 3) info = "Scrivi il nominativo della stazione";
        else if (_send ? !tx : !rx) info = $"⚠ Con {with}: {QtcRules.DirectionText(s.Def.Qtc!)}";
        else
        {
            var line = QtcRules.EntryLine(s.Engine, s.Qtcs, with);
            info = _left == 0 ? $"{line} — limite di {s.Def.Qtc!.MaxPerStation} QTC raggiunto" : line;
        }
        _info.Text = info;
        _info.Res(TextBlock.ForegroundProperty, info.StartsWith("⚠") || (_left == 0 && with.Length >= 3) ? "YaDupe" : "YaNew");
        for (int i = 0; i < _lines.Count; i++) _lines[i].row.IsEnabled = i < Math.Min(10, _left) || Data()[i] is { Empty: false };
        _tx.IsVisible = _next.IsVisible = _send;
        bool may = !_send || Turn is { Allowed: true };
        _tx.IsEnabled = _next.IsEnabled = _save.IsEnabled = may;
        if (!may) { _info.Text = "⚠ " + Turn.Text; _info.Res(TextBlock.ForegroundProperty, "YaDupe"); }
        _paste.IsEnabled = !_send;
        _save.Content = _send ? "Segna come passati (Ctrl+Invio)" : "Registra serie (Ctrl+Invio)";
        _queue.Text = _send ? $"Coda: {QtcRules.Pending(s.Engine, s.Log, s.Qtcs).Count} QSO non ancora passati come QTC" : "";
    }

    /// <summary>Riga di testo ricevuto (clic nel testo RTTY o incollata): intestazione «QTC n/m» → serie, «hhmm CALL nr» → prima riga libera.
    /// Vero se la riga è stata usata.</summary>
    public bool AcceptLine(string text)
    {
        if (_send || string.IsNullOrWhiteSpace(text)) return false;
        CheckSession(); _rx.Settle(); if (_rx.Busy) return true;
        bool used = false;
        if (QtcRules.ParseHeader(text) is { } h) { _group.Text = $"{h.Serial}/{h.Count}"; used = true; }
        // l'intestazione «QTC 3/10 3/10» non deve sembrare una riga: si cerca dopo
        var body = System.Text.RegularExpressions.Regex.Replace(text.ToUpperInvariant(), @"\bQTC\s*:?\s*\d{1,4}\s*/\s*\d{1,2}(\s+\d{1,4}\s*/\s*\d{1,2})?", " ");
        if (QtcRules.ParseLine(body) is { } l)
        {
            var slot = _lines.Take(Math.Min(10, _left)).FirstOrDefault(x => string.IsNullOrWhiteSpace(x.c.Text) && string.IsNullOrWhiteSpace(x.t.Text));
            if (slot.c == null) { _w.Toast(_left == 0 ? $"Con {With} il limite di QTC è raggiunto" : "Righe QTC piene"); return true; }
            slot.t.Text = l.Time; slot.c.Text = l.Call; slot.n.Text = l.Nr;
            used = true;
        }
        if (used) Activate();
        return used;
    }

    List<(TextBox t, TextBox c, TextBox n, StackPanel row)> Filled() =>
        _lines.Where(l => (l.c.Text ?? "").Trim().Length > 0 || (l.t.Text ?? "").Trim().Length > 0 || (l.n.Text ?? "").Trim().Length > 0).ToList();

    void PrepareSend()
    {
        var s = _w.Session; if (s == null) return;
        var with = With;
        _aired = false;
        if (Turn is { Allowed: false } no)
        {
            ClearRows(); Refresh();
            if (no.Choose) _w.Services?.ChooseQtcSender(() => { if (Turn.Allowed) PrepareSend(); else Refresh(); });
            return;
        }
        var block = QtcRules.NextSendBlock(s.Engine, s.Log, s.Qtcs, with);
        _picks = block.Select(QtcPick.Of).Concat(_picks).Take(200).ToList();
        for (int i = 0; i < 10; i++)
        {
            var q = i < block.Count ? block[i] : null;
            _lines[i].t.Text = q?.TimeUtc.ToString("HHmm") ?? ""; _lines[i].c.Text = q?.Call ?? ""; _lines[i].n.Text = q == null ? "" : SerialOf(s, q);
        }
        _group.Text = block.Count > 0 ? $"{QtcRules.NextSentSerial(s.Qtcs)}/{block.Count}" : "";
        Refresh();
        if (block.Count == 0 && with.Length >= 3) _info.Text += _left > 0 ? " — nessun QSO da passare" : "";
    }

    /// <summary>Numero ricevuto nel QSO (il campo «serial» dello scambio).</summary>
    internal static string SerialOf(ContestSession s, Qso q)
        => QtcLink.SerialOf(s.Engine, q);

    /// <summary>Come nel riquadro: la serie già in aria è ancora della stazione nel campo; una nuova si può cominciare, e da adesso è di quella stazione.</summary>
    bool MayAir()
    {
        if (Aired) { _sx.Settle(); return !_sx.Busy; }
        var t = Turn;
        if (!t.Allowed) { Refresh(); return false; }
        if (With.Length < 3) { _w.Toast("Scrivi il nominativo della stazione"); return false; }
        if (t.Net && _w.Session is { } s && QtcSeries.TakenMeanwhile(s.Qtcs, _group.Text ?? "", Data()) is { } why)
        { _info.Text = $"⚠ Non trasmessa: {why}. «Altra serie» la rifà"; _info.Res(TextBlock.ForegroundProperty, "YaDupe"); return false; }
        _aired = true; _airedUtc = DateTime.UtcNow; _sx.Touch(); _w.Services?.QtcStarted();
        return true;
    }

    void Transmit()
    {
        var lines = Filled().Select(l => ((l.t.Text ?? "").Trim(), (l.c.Text ?? "").Trim().ToUpperInvariant(), (l.n.Text ?? "").Trim())).ToList();
        if (lines.Count == 0) { _w.Toast("Nessuna riga da trasmettere"); return; }
        if (!MayAir()) return;
        _w.SendMacro(QtcRules.SendText((_group.Text ?? "").Trim(), lines, newLines: _w.CurrentMode != Mode.CW));
    }

    void Save()
    {
        CheckSession();
        var s = _w.Session; if (s == null) return;
        void Warn(string t) { _info.Text = "⚠ " + t; _info.Res(TextBlock.ForegroundProperty, "YaDupe"); }
        if (s.ReadOnly) { Warn("Log in sola lettura: i QTC non si possono salvare"); return; }
        if (!_send)
        {
            if (Filled().Count == 0) { Warn("Nessuna riga QTC compilata"); return; }
            _rx.Leave(() => { _closing = true; Avalonia.Threading.Dispatcher.UIThread.Post(Close); });
            return;
        }
        var to = Aired ? _sx.Follow() : With;   // trasmessa: resta della stazione a cui è andata
        var c = QtcSeries.Check(s.Engine, s.Qtcs, true, to, _group.Text ?? "", Data());
        if (c.Error is { } err) { Warn(err); return; }
        if (!Aired && !MayAir()) return;
        _sx.Store(c, PrepareSend);
    }
}
