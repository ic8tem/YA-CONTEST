// YA-CONTEST — GPL-3.0-or-later
// «Macro e messaggi vocali»: in alto, sempre a vista, la serie che si sta cambiando: messaggi generali, di un contest, di un operatore.
// Si lavora su copie; OK le mette in uso tutte insieme, Annulla non cambia niente.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Contest;

namespace YaContest.App;

public sealed partial class MacroDialog
{
    /// <param name="Id">Id del contest o nominativo.</param>
    sealed record Series(MessageSource From, string Id, string Name)
    {
        public string Title => From switch { MessageSource.Contest => "Contest: " + Name, MessageSource.Operator => "Operatore: " + Name, _ => "Messaggi generali" };
    }

    readonly Dictionary<string, string> _gen;
    readonly Dictionary<string, VoiceMessage> _genVoice;
    readonly MessageStore _store;
    readonly List<Series> _series = new() { new(MessageSource.General, "", "") };
    Series _cur = new(MessageSource.General, "", "");
    bool _loading = true;   // i campi li sta riempiendo il programma

    readonly List<Control> _voiceRows = new();
    readonly ComboBox _pick = new() { MinWidth = 320 };
    readonly TextBlock _about = Ui.Text("", 12, false, "YaMuted");
    readonly Button _empty = new() { Content = "Svuota questa serie" };
    readonly StackPanel _opRow = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
    readonly NumericUpDown _opWpm = Num(0, 0, 60);
    readonly TextBox _opVoice = new() { Width = 220, Watermark = "vuota = voce generale" };

    void SeriesBar(MessageSource start)
    {
        string open = _s.InUse.Contest, op = _s.InUse.Operator.Length > 0 ? _store.KeyOf(_s.InUse.Operator) : "";
        if (open.Length > 0) _series.Add(new(MessageSource.Contest, open, _s.InUse.ContestName));
        foreach (var (id, c) in _store.Contests) if (id != open) _series.Add(new(MessageSource.Contest, id, c.Name.Length > 0 ? c.Name : id));
        if (op.Length > 0) _series.Add(new(MessageSource.Operator, op, op));
        foreach (var id in _store.Operators.Keys) if (id != op) _series.Add(new(MessageSource.Operator, id, id));

        var add = new Button { Content = "Un altro operatore…" };
        ToolTip.SetTip(add, "Comincia il profilo di un operatore: testi, voce e velocità suoi");
        add.Click += async (_, _) =>
        {
            var d = new TextPromptDialog("Profilo di un operatore", "Nominativo dell'operatore, come lo scrivi con OPON:");
            await d.ShowDialog(this);
            if (d.Result is not { Length: > 0 } call) return;
            var id = _store.KeyOf(call);
            var x = _series.FirstOrDefault(s => s.From == MessageSource.Operator && s.Id == id);
            if (x == null) _series.Add(x = new(MessageSource.Operator, id, id));
            GoTo(x);
        };
        _empty.Click += (_, _) => Clear();
        ToolTip.SetTip(_empty, "Toglie tutti i messaggi di questa serie: tornano quelli generali. Vale con OK");

        var useContests = new CheckBox { IsChecked = _store.ContestsOn, Content = "Usa i messaggi dei contest" };
        var useOperators = new CheckBox { IsChecked = _store.OperatorsOn, Content = "Usa i profili degli operatori" };
        ToolTip.SetTip(useContests, "Spento: le serie dei contest restano scritte, ma partono i messaggi generali");
        ToolTip.SetTip(useOperators, "Spento: i profili restano scritti, ma testi, voce e velocità sono quelli generali");
        useContests.IsCheckedChanged += (_, _) => { _store.ContestsOn = useContests.IsChecked == true; About(); };
        useOperators.IsCheckedChanged += (_, _) => { _store.OperatorsOn = useOperators.IsChecked == true; About(); };

        var folder = new Button { Content = "Crea e apri la cartella" };
        ToolTip.SetTip(folder, "Una cartella sua dentro la cartella WAV: " + Settings.WavDir);
        folder.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_opVoice.Text)) _opVoice.Text = OperatorVoice.FolderName(_cur.Id);
            try { var dir = OperatorVoice.Folder(_opVoice.Text, Settings.WavDir); Directory.CreateDirectory(dir); _ = Launcher.LaunchDirectoryInfoAsync(new DirectoryInfo(dir)); }
            catch (Exception ex) { ToolTip.SetTip(folder, "Cartella non aperta: " + ex.Message); }
        };
        foreach (var c in new Control[] { Ui.Text("Velocità CW (0 = generale)"), _opWpm, Ui.Text("Cartella voce"), _opVoice, folder }) _opRow.Children.Add(c);

        _pick.SelectionChanged += (_, _) =>
        {
            if (_loading || _pick.SelectedIndex < 0 || _series[_pick.SelectedIndex] == _cur) return;
            Keep(); _cur = _series[_pick.SelectedIndex]; Fill();
        };
        var top = new WrapPanel();
        foreach (var c in new Control[] { Ui.Text("Stai cambiando:", 14, true), _pick, add, _empty }) { c.Margin = new Thickness(0, 2, 8, 2); top.Children.Add(c); }
        var use = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 }; use.Children.Add(useContests); use.Children.Add(useOperators);
        _about.TextWrapping = TextWrapping.Wrap;
        var all = new StackPanel { Spacing = 4, Margin = new Thickness(16, 12, 16, 4) };
        foreach (var c in new Control[] { top, _about, _opRow, use }) all.Children.Add(c);
        // sopra le linguette, così resta a vista in ogni pagina
        if (Content is DockPanel dp) { DockPanel.SetDock(all, Dock.Top); dp.Children.Insert(0, all); }

        _cur = start == MessageSource.General ? _series[0] : _series.FirstOrDefault(x => x.From == start && x.Id == (start == MessageSource.Contest ? open : op)) ?? _series[0];
        ShowList(); Fill();
    }

    /// <summary>Passa a un'altra serie, tenendo quello che si è scritto in questa.</summary>
    void GoTo(Series x) { Keep(); _cur = x; ShowList(); Fill(); }

    void ShowList()
    {
        _loading = true;
        _pick.ItemsSource = _series.Select(x => x.Title).ToList(); _pick.SelectedIndex = _series.IndexOf(_cur);
        _loading = false;
    }

    /// <summary>Nei campi i messaggi della serie scelta; per un operatore le righe della fonia sono quelle generali, ferme.</summary>
    void Fill()
    {
        _loading = true;
        var c = _cur.From == MessageSource.Contest ? _store.Contests.GetValueOrDefault(_cur.Id) ?? new() : null;
        var p = _cur.From == MessageSource.Operator ? _store.Operators.GetValueOrDefault(_cur.Id) ?? new() : null;
        var macros = c?.Macros ?? p?.Macros ?? _gen; var voice = c?.Voice ?? _genVoice;
        foreach (var (k, t) in _t) t.Text = macros.GetValueOrDefault(k) ?? "";
        foreach (var (k, v) in _v)
        {
            var x = voice.GetValueOrDefault(k) ?? new VoiceMessage();
            v.label.Text = x.Label; v.text.Text = x.Text; v.wav.Text = x.WavPath; v.comp.IsChecked = x.Composed;
        }
        foreach (var r in _voiceRows) r.IsEnabled = p == null;
        _opRow.IsVisible = p != null; _opWpm.Value = p?.CwWpm ?? 0; _opVoice.Text = p?.VoiceFolder ?? "";
        _empty.IsVisible = _cur.From != MessageSource.General;
        _loading = false;
        ShowUnder(); About();
    }

    void About() => _about.Text = _cur.From switch
    {
        MessageSource.Contest => "Scrivi solo i tasti che in questo contest devono dire altro: un tasto vuoto manda il messaggio generale, scritto in grigio. Un tasto di RUN vale anche in S&P, se lì non ne scrivi un altro."
            + (_store.ContestsOn ? "" : " Adesso i messaggi dei contest sono esclusi."),
        MessageSource.Operator => "Si carica con OPON. Un tasto vuoto manda il messaggio generale; se anche il contest ha un testo suo, vale quello del contest. "
            + "In fonia i messaggi restano gli stessi, detti da questo operatore: dalla sua cartella si prende il file con lo stesso nome o, per un tasto senza file, F1.wav … F12.wav; anche a.wav … 9.wav per i nominativi."
            + (_store.OperatorsOn ? "" : " Adesso i profili sono esclusi."),
        _ => "Valgono in tutti i contest e per tutti gli operatori, dove non c'è un messaggio del contest o dell'operatore. Volume, filtro, compressore e le caselle RTTY sono sempre di tutti.",
    };

    /// <summary>In grigio, nei tasti vuoti, il messaggio che parte al loro posto.</summary>
    void ShowUnder()
    {
        string Typed(string k) => _t.TryGetValue(k, out var t) && !string.IsNullOrWhiteSpace(t.Text) ? t.Text! : "";
        foreach (var (k, t) in _t)
        {
            bool sp = k.StartsWith(MacroSeries.Sp); var run = sp ? k[MacroSeries.Sp.Length..] : k;
            if (_cur.From == MessageSource.General) { t.Watermark = sp ? Typed(run) : ""; continue; }
            var gen = _gen.GetValueOrDefault(k) ?? "";
            // in S&P il messaggio di RUN di questa serie viene prima di quello S&P generale
            t.Watermark = sp && Typed(run) is { Length: > 0 } r ? "come in RUN: " + r : gen.Trim().Length > 0 ? "generale: " + gen : sp ? "generale: " + _gen.GetValueOrDefault(run) : "";
        }
        foreach (var (k, v) in _v)
            v.wav.Watermark = _cur.From != MessageSource.Contest ? "File WAV"
                : k.StartsWith(MacroSeries.Sp) && _v[k[MacroSeries.Sp.Length..]].wav.Text is { Length: > 0 } w ? "come in RUN: " + w
                : _genVoice.GetValueOrDefault(k)?.WavPath is { Length: > 0 } f ? "generale: " + f : "File WAV";
    }

    /// <summary>
    /// File scelto per un contest: etichetta, {LOG} e voce composta partono da quelli generali, o col solo file nuovo il tasto non
    /// registrerebbe più il QSO. Togliendo il file, se non sono stati cambiati, tornano vuoti.
    /// </summary>
    void LikeGeneral(string k)
    {
        if (_cur.From != MessageSource.Contest || !_v.TryGetValue(k, out var v)) return;
        // in S&P si parte dal messaggio di RUN dello stesso contest, se c'è: è quello che vale adesso
        var run = k.StartsWith(MacroSeries.Sp) ? k[MacroSeries.Sp.Length..] : k;
        var g = run != k && Said(_v[run]) is { IsEmpty: false } own ? own : _genVoice.GetValueOrDefault(k) ?? _genVoice.GetValueOrDefault(run);
        if (g == null) return;
        string label = v.label.Text ?? "", text = v.text.Text ?? ""; bool comp = v.comp.IsChecked == true;
        if (string.IsNullOrWhiteSpace(v.wav.Text))
        {
            if (label == g.Label && text == g.Text && comp == g.Composed) { v.label.Text = ""; v.text.Text = ""; v.comp.IsChecked = false; }
        }
        else if (label.Length == 0 && text.Length == 0 && !comp) { v.label.Text = g.Label; v.text.Text = g.Text; v.comp.IsChecked = g.Composed; }
    }

    static VoiceMessage Said((TextBox label, TextBox text, TextBox wav, CheckBox comp) v) =>
        new() { Label = v.label.Text ?? "", Text = v.text.Text ?? "", WavPath = v.wav.Text ?? "", Composed = v.comp.IsChecked == true };

    /// <summary>Quello che c'è nei campi, nella copia della serie scelta.</summary>
    void Keep()
    {
        if (_cur.From == MessageSource.General)
        {
            foreach (var (k, t) in _t) if (k.StartsWith(MacroSeries.Sp) && string.IsNullOrWhiteSpace(t.Text)) _gen.Remove(k); else _gen[k] = t.Text ?? "";
            foreach (var (k, v) in _v) { var m = Said(v); if (k.StartsWith(MacroSeries.Sp) && m.IsEmpty) _genVoice.Remove(k); else _genVoice[k] = m; }
            return;
        }
        foreach (var (k, t) in _t) _store.SetText(_cur.From, _cur.Id, _cur.Name, k, t.Text);
        if (_cur.From == MessageSource.Contest) foreach (var (k, v) in _v) _store.SetVoice(_cur.Id, _cur.Name, k, Said(v));
        else
        {
            var p = _store.OpenOperator(_cur.Id); int wpm = (int)(_opWpm.Value ?? 0);
            p.CwWpm = wpm <= 0 ? 0 : Math.Clamp(wpm, 10, 60); p.VoiceFolder = (_opVoice.Text ?? "").Trim();
            _store.Clean();
        }
    }

    void Clear()
    {
        if (_cur.From == MessageSource.Contest) _store.Contests.Remove(_cur.Id); else if (_cur.From == MessageSource.Operator) _store.Operators.Remove(_cur.Id);
        Fill();
    }
}
