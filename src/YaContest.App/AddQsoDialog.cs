// YA-CONTEST — GPL-3.0-or-later
// «Aggiungi un QSO…»: un QSO con la sua ora, banda, modo, scambi e numero mandato (ManualQso). Resta aperta per il seguente e non ferma
// la finestra principale: si può continuare a fare QSO. Gli stessi controlli della registrazione, con «Salva lo stesso».
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class AddQsoDialog : Window
{
    readonly MainWindow _w; readonly ContestSession _s;
    readonly TextBox _time = Box(170, "18:05"), _call = Box(150), _sentRst = Box(64), _nr = Box(72);
    readonly ComboBox _band, _mode;
    readonly WrapPanel _rcvdPanel = new();
    readonly List<(TextBox Box, string Id, string Kind)> _rcvd = new();
    readonly TextBlock _day = Ui.Text("", 12, false, "YaMuted"), _msg = Ui.Text("", 13, true, "YaMult1"), _done = Ui.Text("", 12, false, "YaNew");
    readonly Button _add = new() { Content = "Aggiungi", IsDefault = true, MinWidth = 120 };
    readonly bool _serial;
    DateTime? _last;
    string _told = "", _proposed = "";
    Mode _was;
    int _count;

    static TextBox Box(double width, string hint = "") { var t = new TextBox { Width = width, FontFamily = Ui.Mono, FontSize = 16, Watermark = hint }; return Ui.Upper(t); }
    string BandNow => _band.SelectedItem as string ?? _w.CurrentBand;
    Mode ModeNow => Enum.TryParse<Mode>(_mode.SelectedItem as string, out var m) ? m : Mode.CW;

    public AddQsoDialog(MainWindow w, ContestSession s)
    {
        _w = w; _s = s; _serial = w.AsksSerial;
        Title = "Aggiungi un QSO"; Width = 660; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var bands = w.PickedBands(); if (!bands.Contains(w.CurrentBand)) bands.Insert(0, w.CurrentBand);
        var modes = w.ContestModes().ToList(); if (!modes.Contains(w.EntryMode)) modes.Insert(0, w.EntryMode);
        _band = new ComboBox { ItemsSource = bands, SelectedItem = w.CurrentBand, MinWidth = 90 };
        _mode = new ComboBox { ItemsSource = modes.Select(m => m.ToString()).ToList(), SelectedItem = w.EntryMode.ToString(), MinWidth = 90 };
        _was = w.EntryMode; _sentRst.Text = QsoEdit.DefaultRst(_was);
        static StackPanel F(string label, Control c) => new() { Spacing = 2, Margin = new Thickness(0, 0, 12, 8), Children = { Ui.Text(label, 11, false, "YaMuted"), c } };
        var first = new WrapPanel { Children = { F("Ora UTC", _time), F("Banda", _band), F("Modo", _mode), F("Nominativo", _call) } };
        var sent = new WrapPanel { Children = { F("RST tx", _sentRst) } };
        if (_serial) sent.Children.Add(F("Nr tx (quello che hai mandato)", _nr));
        foreach (var t in new[] { _msg, _done, _day }) t.TextWrapping = TextWrapping.Wrap;
        _done.MaxLines = 3;
        var close = new Button { Content = "Chiudi", IsCancel = true, MinWidth = 100 }; close.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { close, _add } };
        Content = new StackPanel { Margin = new Thickness(16), Spacing = 4, Children = { first, _day, sent, _rcvdPanel, _msg, _done, btns } };

        ToolTip.SetTip(_time, "1805 o 18:05; per un altro giorno anche la data: 2026-10-24 18:05");
        _add.Click += (_, _) => Add();
        _time.TextChanged += (_, _) => { Touched(); ShowDay(); };
        _call.TextChanged += (_, _) => { Touched(); Fields(); };
        _sentRst.TextChanged += (_, _) => Touched(); _nr.TextChanged += (_, _) => Touched();
        _band.SelectionChanged += (_, _) => { Touched(); Propose(0); };
        _mode.SelectionChanged += (_, _) =>
        {
            var m = ModeNow; if (m == _was) return;
            foreach (var r in _rcvd) if (r.Kind == "rst") r.Box.Text = QsoEdit.RstForMode(r.Box.Text, _was, m);
            _sentRst.Text = QsoEdit.RstForMode(_sentRst.Text, _was, m); _was = m; Touched();
        };
        // intanto si può lavorare: il contatore va avanti, e il numero proposto e non toccato lo segue
        void LogMoved() => Dispatcher.UIThread.Post(() => { if (!ReferenceEquals(_s, _w.Session)) Close(); else if (_nr.Text == _proposed) Propose(Number(_proposed) - 1); });
        s.Changed += LogMoved; Closed += (_, _) => s.Changed -= LogMoved;
        Fields(); Propose(0); ShowDay();
        Opened += (_, _) => _time.Focus();
    }

    /// <summary>Qualcosa è cambiato: l'avviso di prima non vale più.</summary>
    void Touched() { if (_told.Length == 0 && _msg.Text?.Length is null or 0) return; _told = ""; _msg.Text = ""; _add.Content = "Aggiungi"; }

    void ShowDay() => _day.Text = ManualQso.Time(_time.Text, _last, DateTime.UtcNow) is { } t ? $"{t:dd/MM/yyyy HH:mm} UTC" : "";

    static int Number(string? t) => int.TryParse((t ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0;

    /// <param name="after">Numero appena registrato (o il precedente di quello proposto), 0 = si parte dal contatore.</param>
    void Propose(int after)
    {
        if (!_serial || !ReferenceEquals(_s, _w.Session)) return;
        _proposed = ManualQso.After(after, _w.NumberNow(BandNow), _s.Mine, BandNow).ToString("000", CultureInfo.InvariantCulture);
        if (_nr.Text != _proposed) _nr.Text = _proposed;
    }

    /// <summary>I campi ricevuti dipendono dalla stazione (UBA DX, ARRL DX…); quello che è già scritto resta al suo posto.</summary>
    void Fields()
    {
        var call = (_call.Text ?? "").Trim().ToUpperInvariant();
        var f = _s.Engine.FieldsFor(call.Length >= 2 ? call : "XX0XX", _rcvd.Select(r => r.Box.Text ?? "").ToArray());
        if (_rcvd.Count > 0 && _rcvd.Select(r => r.Id).SequenceEqual(f.Select(x => x.Id))) return;
        var old = _rcvd.GroupBy(r => r.Id).ToDictionary(g => g.Key, g => g.First().Box.Text ?? "");
        _rcvd.Clear(); _rcvdPanel.Children.Clear();
        foreach (var x in f)
        {
            var b = Box(x.Kind is "rst" ? 64 : 110); b.Text = old.GetValueOrDefault(x.Id) ?? (x.Kind == "rst" ? QsoEdit.DefaultRst(ModeNow) : "");
            b.TextChanged += (_, _) => Touched();
            _rcvd.Add((b, x.Id, x.Kind));
            var label = x.Kind == "rst" ? "RST rx" : (x.Label.Length > 0 ? x.Label : x.Id) + (x.Kind == "serial" ? " rx" : "");
            _rcvdPanel.Children.Add(new StackPanel { Spacing = 2, Margin = new Thickness(0, 0, 12, 8), Children = { Ui.Text(label, 11, false, "YaMuted"), b } });
        }
    }

    void Say(string why, Control? at = null) { _msg.Text = why; at?.Focus(); (at as TextBox)?.SelectAll(); }

    void Add()
    {
        if (!ReferenceEquals(_s, _w.Session)) { Say("Il log è stato riaperto: chiudi questa finestra e riaprila dal menu Modifica."); return; }
        if (_w.Refused()) { Say("Il log è in sola lettura: da qui non si registra."); return; }
        var now = DateTime.UtcNow;
        if (ManualQso.Time(_time.Text, _last, now) is not { } utc) { Say(ManualQso.BadTime, _time); return; }
        if ((_call.Text ?? "").Trim().Length == 0) { Say("Scrivi il nominativo.", _call); return; }
        var band = BandNow; var number = _w.NumberNow(band);
        int nr = _serial ? Number(_nr.Text) : number.Next;
        if (nr <= 0) { Say(ManualQso.BadNumber, _nr); return; }
        var q = ManualQso.Build(_s.Engine, utc, band, ModeNow, _call.Text!, _rcvd.Select(r => r.Box.Text ?? ""), _sentRst.Text ?? "", nr, _w.Settings.OperatorNow, _w.Settings.CutNumbers);
        var warn = string.Join(" · ", ManualQso.Warnings(_s.Engine, q, _s.Mine, _w.Lists, now, _serial ? number : null));
        if (warn.Length > 0 && warn != _told) { Say("⚠ " + warn + ". Correggi, o «Salva lo stesso»."); _told = warn; _add.Content = "Salva lo stesso"; return; }
        _w.AddManual(q);
        _last = utc; _count++;
        _done.Text = $"Aggiunto {q.Call} delle {utc:HH:mm}, {band} {q.Mode}" + (_serial ? $", numero {nr:000}" : "") + (_count > 1 ? $" ({_count} QSO da quando è aperta)" : "");
        _told = ""; _msg.Text = ""; _add.Content = "Aggiungi";
        _call.Text = ""; foreach (var r in _rcvd) r.Box.Text = r.Kind == "rst" ? QsoEdit.DefaultRst(ModeNow) : "";
        _sentRst.Text = QsoEdit.DefaultRst(ModeNow);
        Propose(nr);
        _time.Focus(); _time.SelectAll();
    }
}
