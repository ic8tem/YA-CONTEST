// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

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

    public bool Receiving => !_send;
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
        _next.Click += (_, _) => PrepareSend();
        close.Click += (_, _) => Close();
        _mode.IsCheckedChanged += (_, _) => { _send = _mode.IsChecked == true; Refresh(); if (_send && Filled().Count == 0) PrepareSend(); };
        _with.LostFocus += (_, _) => Refresh();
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

    void Start(string call)
    {
        var s = _w.Session!;
        _with.Text = call;
        foreach (var l in _lines) { l.t.Text = ""; l.c.Text = ""; l.n.Text = ""; }
        var (rx, tx) = call.Length >= 3 ? QtcRules.Allowed(s.Engine, call) : (true, false);
        _send = !rx && tx;
        _mode.IsChecked = _send;
        Refresh();
        if (_send) PrepareSend();
        else
        {
            // la serie la numera chi la manda: qui si prepara il numero di righe, il numero della serie arriva con «QTC n/m»
            _group.Text = _left > 0 ? $"/{Math.Min(10, _left)}" : "";
            _group.Focus(); _group.CaretIndex = 0;
        }
    }

    /// <summary>Righe ancora possibili, informazioni e righe attive (quelle oltre il limite si spengono).</summary>
    void Refresh()
    {
        var s = _w.Session;
        if (s == null) return;
        var with = With;
        _left = with.Length >= 3 ? QtcRules.Remaining(s.Engine, s.Qtcs, with) : 10;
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
        for (int i = 0; i < _lines.Count; i++) _lines[i].row.IsEnabled = i < Math.Min(10, _left);
        _tx.IsVisible = _next.IsVisible = _send;
        _paste.IsEnabled = !_send;
        _save.Content = _send ? "Segna come passati (Ctrl+Invio)" : "Registra serie (Ctrl+Invio)";
        _queue.Text = _send ? $"Coda: {QtcRules.Pending(s.Engine, s.Log, s.Qtcs).Count} QSO non ancora passati come QTC" : "";
    }

    /// <summary>Riga di testo ricevuto (clic nel testo RTTY o incollata): intestazione «QTC n/m» → serie, «hhmm CALL nr» → prima riga libera.
    /// Vero se la riga è stata usata.</summary>
    public bool AcceptLine(string text)
    {
        if (_send || string.IsNullOrWhiteSpace(text)) return false;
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
        var block = QtcRules.NextSendBlock(s.Engine, s.Log, s.Qtcs, with);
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
    {
        var f = s.Engine.FieldsFor(q.Call, q.RcvdExch);
        for (int i = 0; i < f.Count && i < q.RcvdExch.Length; i++) if (f[i].Kind == "serial") return q.RcvdExch[i];
        return q.Exch(1);
    }

    void Transmit()
    {
        var lines = Filled().Select(l => ((l.t.Text ?? "").Trim(), (l.c.Text ?? "").Trim().ToUpperInvariant(), (l.n.Text ?? "").Trim())).ToList();
        if (lines.Count == 0) { _w.Toast("Nessuna riga da trasmettere"); return; }
        _w.SendMacro(QtcRules.SendText((_group.Text ?? "").Trim(), lines, newLines: _w.CurrentMode != Mode.CW));
    }

    void Save()
    {
        var s = _w.Session; if (s == null) return;
        var with = With;
        var err = Validate(s, with);
        if (err != null) { _info.Text = "⚠ " + err; _info.Res(TextBlock.ForegroundProperty, "YaDupe"); return; }
        var now = DateTime.UtcNow;
        var me = s.Me.Call;
        foreach (var l in Filled())
            s.AddQtc(new Qtc { TimeUtc = now, Band = _w.CurrentBand, FreqKHz = _w.FreqKHz, Mode = _w.CurrentMode, Sent = _send,
                ReceiverCall = _send ? with : me, SenderCall = _send ? me : with, Group = (_group.Text ?? "").Trim(),
                QsoTime = (l.t.Text ?? "").Trim(), QsoCall = (l.c.Text ?? "").Trim().ToUpperInvariant(), QsoNr = (l.n.Text ?? "").Trim() });
        _w.Toast($"QTC {_group.Text} {(_send ? "passati a" : "ricevuti da")} {with}");
        foreach (var l in _lines) { l.t.Text = ""; l.c.Text = ""; l.n.Text = ""; }
        if (_send) PrepareSend();
        else { Refresh(); Close(); }
    }

    string? Validate(ContestSession s, string with)
    {
        var lines = Filled();
        if (with.Length < 3) return "Scrivi il nominativo della stazione con cui scambi i QTC";
        if (lines.Count == 0) return "Nessuna riga QTC compilata";
        var g = QtcRules.ParseGroup(_group.Text ?? "");
        if (g == null) return "Serie: scrivi «numero/righe», es. 3/10";
        if (g.Value.Count != lines.Count) return $"Serie {_group.Text}: le righe compilate sono {lines.Count}, il numero dopo la barra deve essere {lines.Count}";
        foreach (var l in lines)
        {
            int row = _lines.IndexOf(l) + 1;
            var t = (l.t.Text ?? "").Trim();
            if (t.Length == 3 && t.All(char.IsDigit)) { t = "0" + t; l.t.Text = t; }
            if (!(t.Length == 4 && t.All(char.IsDigit) && int.Parse(t[..2]) < 24 && int.Parse(t[2..]) < 60)) return $"Riga {row}: ora «{l.t.Text}» non valida (hhmm)";
            if ((l.c.Text ?? "").Trim().Length < 3) return $"Riga {row}: manca il nominativo";
            if ((l.n.Text ?? "").Trim().Length == 0) return $"Riga {row}: manca il numero";
            if ((l.c.Text ?? "").Trim().ToUpperInvariant() == (_send ? with : s.Me.Call.ToUpperInvariant()))
                return $"Riga {row}: non si passa a una stazione un suo QSO";
        }
        var left = QtcRules.Remaining(s.Engine, s.Qtcs, with);
        // la direzione sbagliata (EU-EU, DX-DX in CW/SSB) resta un avviso nella riga in alto: si registra lo stesso
        if (lines.Count > left) return $"Con {with} restano {left} QTC (massimo {s.Def.Qtc!.MaxPerStation} per stazione): ne hai compilati {lines.Count}";
        return null;
    }
}
