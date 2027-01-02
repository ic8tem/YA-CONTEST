// YA-CONTEST — GPL-3.0-or-later
// File › Invia i QSO a LoTW e QRZ: finito il contest (o dal log di stazione) i QSO non ancora inviati vanno alle due piattaforme.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;

namespace YaContest.App;

public sealed class SendLogWindow : Window
{
    /// <summary>Solo per le prove: indirizzo al posto di QRZ.com.</summary>
    internal static string? TestQrzUrl;

    readonly ContestSession _ses; readonly Settings _s;
    readonly CheckBox _lotw = new(), _qrz = new(), _again = new() { Content = "Invia di nuovo anche i QSO già inviati" };
    readonly ComboBox _loc = new() { MinWidth = 260 };
    readonly TextBox _tqsl = new() { Width = 330 }, _key = new() { Width = 330, PasswordChar = '•' };
    readonly TextBlock _lotwRes = Ui.Text("", 12), _qrzRes = Ui.Text("", 12);
    readonly Button _go = new() { Content = "Invia", Width = 110 }, _close = new() { Content = "Chiudi", Width = 110 };
    List<LotwLocation> _locs = new();
    CancellationTokenSource? _cts;
    /// <summary>In un gruppo, chi opera adesso se non è il titolare; con più stazioni, quella del log se la chiave delle impostazioni è di un'altra. La chiave QRZ è la sua.</summary>
    string? Guest => _ses.Engine.Group is { } g ? !g.Owner.Equals(_ses.Me.Call, StringComparison.OrdinalIgnoreCase) ? _ses.Me.Call : null
        : _s.QrzPerStation && !StationBook.Mine(_s.QrzOwner, _ses.Me.Call) ? _ses.Me.Call : null;

    /// <summary>In un gruppo, o con più stazioni, di chi altro è questa chiave; null se va bene per chi opera adesso.</summary>
    string? KeyOwner(string key) => _ses.Engine.Group == null && !_s.QrzPerStation || key.Length == 0 ? null : Guest != null && key == _s.QrzLogbookKey ? _ses.Engine.Group?.Owner ?? _s.QrzOwner
        : _s.QrzOperators.FirstOrDefault(o => o.LogbookKey == key && !(_ses.Engine.Group == null ? StationBook.Same(o.Call, _ses.Me.Call) : o.Call.Equals(_ses.Me.Call, StringComparison.OrdinalIgnoreCase)))?.Call;

    public SendLogWindow(ContestSession ses, Settings s)
    {
        _ses = ses; _s = s;
        Title = $"Invia i QSO a LoTW e QRZ — {ses.Def.Name}"; Width = 640; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        _tqsl.Text = s.LotwTqslPath; _tqsl.Watermark = LotwUploader.FindTqsl() ?? "TQSL non trovato: indica tqsl";
        _key.Text = Guest == null ? s.QrzLogbookKey : ses.Engine.Group == null ? s.QrzKeyOf(ses.Me.Call) : s.QrzOperators.FirstOrDefault(o => o.Call.Equals(Guest, StringComparison.OrdinalIgnoreCase))?.LogbookKey ?? "";
        if (_ses.Engine.Group != null || s.QrzPerStation) { Title += " — " + ses.Me.Call; _key.Watermark = $"la chiave del logbook di {ses.Me.Call}"; }
        _locs = LotwUploader.Locations();
        _loc.ItemsSource = _locs.Select(l => $"{l.Name} ({l.Call})").ToList();
        int i = _locs.FindIndex(l => l.Name == s.LotwStation && SameCall(l)); if (i < 0) i = _locs.FindIndex(SameCall);
        _loc.SelectedIndex = i;
        _lotwRes.TextWrapping = _qrzRes.TextWrapping = TextWrapping.Wrap;
        var g = new StackPanel { Margin = new Thickness(18), Spacing = 8 };
        Control Line(string label, Control c) { var t = Ui.Text(label, 12); t.Width = 170; t.VerticalAlignment = VerticalAlignment.Center; return new StackPanel { Orientation = Orientation.Horizontal, Children = { t, c } }; }
        TextBlock Note(string t) { var x = Ui.Text(t, 11, false, "YaMuted"); x.TextWrapping = TextWrapping.Wrap; return x; }
        if (OwnCalls.Share(ses.Engine, ses.Log.Where(q => q.Counts), ses.Me.Call).Left is { Length: > 0 } left)
        {
            var t = Ui.Text($"Qui partono i QSO di {ses.Me.Call}. {left} Per mandarli passa a quell'operatore e riapri questa finestra.", 12); t.TextWrapping = TextWrapping.Wrap; g.Children.Add(t);
        }
        g.Children.Add(_lotw); g.Children.Add(Line("Station Location di TQSL", _loc)); g.Children.Add(Line("Programma tqsl", _tqsl));
        g.Children.Add(Note("LoTW passa da TQSL dell'ARRL, che deve essere installato e avere il tuo certificato: se il certificato ha una password la chiede TQSL, qui non si scrive."));
        g.Children.Add(Untested.Note(s, () => "lotw"));
        g.Children.Add(_lotwRes);
        g.Children.Add(_qrz); g.Children.Add(Line("Chiave API del logbook QRZ", _key));
        g.Children.Add(Note("La chiave è nelle impostazioni del tuo logbook su qrz.com. QRZ riceve i QSO uno alla volta, circa due al secondo."));
        g.Children.Add(Untested.Note(s, () => "qrz-logbook"));
        g.Children.Add(_qrzRes); g.Children.Add(_again);
        g.Children.Add(Note("I doppi e i QSO «non contare» non si inviano. Un QSO corretto dopo l'invio (nominativo, ora, banda o modo) torna fra quelli da inviare."));
        g.Children.Add(new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Children = { _close, _go } });
        Content = g;
        _again.IsCheckedChanged += (_, _) => Counts();
        _lotw.IsCheckedChanged += (_, _) => Ready(); _qrz.IsCheckedChanged += (_, _) => Ready();
        _close.Click += (_, _) => { if (_cts != null) _cts.Cancel(); else Close(); };
        _go.Click += (_, _) => _ = SendAsync();
        Closing += (_, _) => _cts?.Cancel();
        Counts();
        _lotw.IsChecked = Todo("lotw").Count > 0 && _loc.SelectedIndex >= 0 && LotwUploader.FindTqsl(_tqsl.Text) != null;
        _qrz.IsChecked = Todo("qrz").Count > 0 && _key.Text!.Length > 0;
        if (_locs.Count > 0 && _loc.SelectedIndex < 0) _lotwRes.Text = $"Nessuna Station Location di TQSL è per {ses.Me.Call}: creala in TQSL, o scegline una sopra.";
        Ready();
    }

    bool SameCall(LotwLocation l) => l.Call.Equals(_ses.Me.Call.Trim(), StringComparison.OrdinalIgnoreCase);
    List<Qso> Todo(string service) => _ses.Log.Where(q => q.Counts && _ses.Engine.IsMine(q) && (_again.IsChecked == true || !_ses.IsSent(service, q))).OrderBy(q => q.TimeUtc).ToList();

    void Counts()
    {
        int all = _ses.Log.Count(q => q.Counts && _ses.Engine.IsMine(q));
        string T(string s) { int n = Todo(s).Count; return n == 0 ? $"nessun QSO da inviare (già inviati {all})" : $"{n} QSO da inviare su {all}"; }
        _lotw.Content = "LoTW: " + T("lotw"); _qrz.Content = "QRZ.com: " + T("qrz");
    }

    void Ready() => _go.IsEnabled = _cts == null && (_lotw.IsChecked == true || _qrz.IsChecked == true);

    async Task SendAsync()
    {
        if (_lotw.IsChecked == true && !await Trial.MaySend(this, _s, "LoTW")) _lotw.IsChecked = false;
        if (_qrz.IsChecked == true && !await Trial.MaySend(this, _s, "QRZ.com")) _qrz.IsChecked = false;
        if (_lotw.IsChecked != true && _qrz.IsChecked != true) return;
        _s.LotwTqslPath = (_tqsl.Text ?? "").Trim(); var key = (_key.Text ?? "").Trim();
        if (KeyOwner(key) != null) { }   // la chiave di un altro: non si tiene, e QRZ non parte
        else if (Guest is not { } op) _s.QrzLogbookKey = key;
        else { _s.QrzOperators.RemoveAll(o => o.Call.Equals(op, StringComparison.OrdinalIgnoreCase)); if (key.Length > 0) _s.QrzOperators.Add(new OperatorQrz { Call = op, LogbookKey = key }); }
        if (_loc.SelectedIndex >= 0) _s.LotwStation = _locs[_loc.SelectedIndex].Name;
        _s.Save();
        var cts = _cts = new CancellationTokenSource(); _close.Content = "Ferma"; Ready();
        try
        {
            // insieme: TQSL lavora per conto suo mentre QRZ riceve i QSO uno per uno
            await Task.WhenAll(_lotw.IsChecked == true ? LotwAsync(cts.Token) : Task.CompletedTask, _qrz.IsChecked == true ? QrzAsync(cts.Token) : Task.CompletedTask);
        }
        finally { _cts = null; _close.Content = "Chiudi"; Counts(); Ready(); }
    }

    async Task LotwAsync(CancellationToken ct)
    {
        var list = Todo("lotw");
        if (list.Count == 0) { _lotwRes.Text = "LoTW: nessun QSO da inviare"; return; }
        if (LotwUploader.FindTqsl(_tqsl.Text) is not { } tqsl) { _lotwRes.Text = "⚠ TQSL non trovato: installalo da lotw.arrl.org o indica dov'è"; return; }
        if (_loc.SelectedIndex < 0) { _lotwRes.Text = "⚠ Scegli la Station Location di TQSL"; return; }
        if (!SameCall(_locs[_loc.SelectedIndex])) { _lotwRes.Text = $"⚠ La Station Location è per {_locs[_loc.SelectedIndex].Call}, il log è di {_ses.Me.Call}: non invio"; return; }
        _lotwRes.Text = $"LoTW: TQSL firma e invia {list.Count} QSO…";
        try
        {
            var r = await LotwUploader.UploadAsync(tqsl, _locs[_loc.SelectedIndex].Name, _ses.Me.Call, list, ct, _ses.Engine.Group != null);
            if (r.Uploaded) _ses.MarkSent("lotw", list);
            else Diagnostics.Write("LoTW", new Exception(r.Output));
            _lotwRes.Text = (r.Uploaded ? $"✓ LoTW, {list.Count} QSO: " : "⚠ LoTW: ") + r.Message;
        }
        catch (OperationCanceledException) { _lotwRes.Text = "LoTW: fermato"; }
        catch (Exception ex) { Diagnostics.Write("LoTW", ex); _lotwRes.Text = "⚠ LoTW: " + ErrorText.Of(ex); }
    }

    async Task QrzAsync(CancellationToken ct)
    {
        var list = Todo("qrz");
        if (list.Count == 0) { _qrzRes.Text = "QRZ: nessun QSO da inviare"; return; }
        var key = (_key.Text ?? "").Trim();
        if (Guest is { } op && key.Length == 0) { _qrzRes.Text = $"⚠ QRZ: scrivi la chiave del logbook di {op}"; return; }
        if (KeyOwner(key) is { } other) { _qrzRes.Text = $"⚠ QRZ: questa chiave è del logbook di {other}, i QSO sono di {_ses.Me.Call}: non invio"; return; }
        var ok = new List<Qso>();
        void Mark() { if (ok.Count == 0) return; _ses.MarkSent("qrz", ok); ok.Clear(); }
        try
        {
            using var c = new QrzLogbookClient { ApiKey = key, AdifOptions = _ses.AdifOptions(AppServices.Version) };
            if (TestQrzUrl != null) { c.Url = TestQrzUrl; c.UploadDelay = TimeSpan.Zero; }
            // Progress riporta sul thread della finestra, nell'ordine
            var sum = await c.UploadAsync(_ses.Me, list, new Progress<QrzUploadProgress>(p =>
            {
                if (p.LastResult?.IsSuccess == true && p.Current != null) ok.Add(p.Current);
                if (ok.Count >= 20) Mark();
                _qrzRes.Text = $"QRZ: {p.Done} di {p.Total}…";
            }), ct);
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);   // gli ultimi avanzamenti
            Mark();
            var parts = new List<string> { $"{sum.Inserted} inseriti" };
            if (sum.Duplicates > 0) parts.Add($"{sum.Duplicates} c'erano già");
            if (sum.Failed.Count > 0) parts.Add($"{sum.Failed.Count} rifiutati ({string.Join(", ", sum.Failed.Take(3).Select(f => f.Qso.Call + ": " + f.Reason))}{(sum.Failed.Count > 3 ? "…" : "")})");
            if (sum.Aborted) parts.Add($"fermato: {sum.AbortReason}, {sum.NotSent} non inviati");
            _qrzRes.Text = (sum.Aborted || sum.Failed.Count > 0 ? "⚠ QRZ: " : "✓ QRZ: ") + string.Join(", ", parts);
        }
        catch (Exception ex) { Mark(); Diagnostics.Write("QRZ Logbook", ex); _qrzRes.Text = "⚠ QRZ: " + ErrorText.Of(ex); }
    }
}
