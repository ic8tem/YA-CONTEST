// YA-CONTEST — GPL-3.0-or-later
// «Registra la voce»: lettere, cifre, barra e messaggi F1–F12 di RUN e di S&P, uno alla volta col microfono del PC. Registra, riascolta, tieni,
// rifai o salta; chiusa a metà riprende da lì. Non trasmette: se la radio va in trasmissione si ferma. Il microfono è aperto solo
// finché la finestra è aperta. Se il contest aperto ha messaggi suoi, all'inizio si sceglie una volta se registrare per tutti i contest
// o solo per quello (VoiceTarget.cs). Pulizia, giudizio e salvataggio stanno in YaContest.Core.Audio (VoiceTake.cs).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Audio;
using YaContest.Core.Contest;
using YaContest.Radio.Audio;
using YaContest.Rtty;

namespace YaContest.App;

public sealed class VoiceGuideWindow : Window
{
    const int Rate = 48000;            // la riduzione del rumore lavora solo a 48 kHz
    const int BeforeMs = 300;          // audio tenuto da prima del pulsante: chi parla subito non perde l'inizio
    const int LetterS = 5, MessageS = 30;   // oltre si ferma da solo
    const string Default = "predefinito";

    readonly Settings _s;
    readonly AppServices _sv;
    VoiceGuide _g; VoiceTarget _to;
    /// <summary>I tasti il cui messaggio è cambiato, e in quale serie.</summary>
    public List<(MessageSource To, string Key)> Kept { get; } = new();
    readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromMilliseconds(50) };
    readonly float[] _buf = new float[Rate / 4];
    readonly List<float> _in = new();  // gli ultimi istanti, o la registrazione in corso
    RttyEngine? _mic; List<AudioDevice> _mics = new();
    bool _rec, _busy, _filling, _leave; VoiceTake? _take; double _peak;

    readonly TextBlock _where = Ui.Text("", 14, true);
    readonly ListBox _list = new() { Width = 210 };
    readonly ComboBox _pick = new() { MinWidth = 320 };
    readonly CheckBox _clean = new() { Content = "Togli il rumore di fondo" }, _missing = new() { Content = "Solo quelle che mancano" };
    readonly TextBlock _title = Ui.Text("", 20, true), _say = Ui.Text("", 30, true, "YaMult"), _count = Ui.Text("", 12, false, "YaMuted"), _note = Ui.Text("", 14), _level = Ui.Text("", 12, false, "YaMuted"), _micNote = Ui.Text("", 12, false, "YaMult1");
    readonly ProgressBar _meter = new() { Minimum = -60, Maximum = 0, Value = -60, Height = 14 };
    readonly Button _recBtn = new() { MinWidth = 130 }, _hear = new() { Content = "▶ Riascolta" }, _keep = new() { Content = "Tieni e vai avanti" }, _skip = new() { Content = "Salta" }, _back = new() { Content = "Indietro" };

    /// <param name="ask">Il contest aperto ha messaggi suoi: prima si chiede per che cosa si registra.</param>
    public VoiceGuideWindow(Settings s, AppServices sv, bool ask)
    {
        _s = s; _sv = sv;
        _to = sv.VoiceTargetFor(false); _g = Guide();
        Title = "Registra la voce"; Width = 860; Height = 640; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        foreach (var t in new[] { _note, _micNote, _say, _where }) t.TextWrapping = TextWrapping.Wrap;

        var hint = Ui.Text("Qui non si trasmette niente. Premi Registra, aspetta un attimo, parla, aspetta ancora un attimo e premi Ferma. Usa sempre lo stesso microfono e la stessa distanza. Le parole scritte qui sono solo un suggerimento: dille come le dici in gara.", 12, false, "YaMuted");
        hint.TextWrapping = TextWrapping.Wrap;
        ToolTip.SetTip(_clean, "Con la rete RNNoise, la stessa della ricezione in fonia. Gli originali restano comunque nella cartella «originali»");
        ToolTip.SetTip(_missing, "«Tieni» e «Salta» vanno alla prossima voce che non hai ancora registrato");
        _clean.IsChecked = s.VoiceDenoise; if (!Denoiser.Available) { _clean.IsChecked = false; _clean.IsEnabled = false; }
        _clean.IsCheckedChanged += (_, _) => { if (_clean.IsEnabled) _s.VoiceDenoise = _clean.IsChecked == true; };
        ToolTip.SetTip(_skip, "Alla voce seguente, senza cambiare questa"); ToolTip.SetTip(_hear, "Sull'uscita per l'ascolto, mai su quella verso la radio");

        var micRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        micRow.Children.Add(Ui.Text("Microfono", 12, true)); micRow.Children.Add(_pick);
        var opts = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20 }; opts.Children.Add(_clean); opts.Children.Add(_missing);
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        foreach (var b in new[] { _recBtn, _hear, _keep, _skip, _back }) btns.Children.Add(b);
        var close = new Button { Content = "Chiudi", IsCancel = true, HorizontalAlignment = HorizontalAlignment.Right };
        close.Click += (_, _) => Close();

        var right = new StackPanel { Spacing = 10, Margin = new Thickness(16, 0, 0, 0) };
        foreach (var c in new Control[] { hint, micRow, _micNote, _meter, _level, opts, _title, _say, btns, _note, _count }) right.Children.Add(c);
        var body = new DockPanel { IsVisible = !ask };
        DockPanel.SetDock(_list, Dock.Left); body.Children.Add(_list); body.Children.Add(new ScrollViewer { Content = right });
        var question = new StackPanel { Spacing = 12, IsVisible = ask };
        var q = Ui.Text($"{s.InUse.ContestName} ha messaggi suoi. Per che cosa vuoi registrare i messaggi F1–F12?", 16, true);
        var about = Ui.Text("La scelta vale per tutti i tasti, di RUN e di S&P, finché non chiudi questa finestra. Con «Per tutti i contest» i tasti che in questo contest hanno già un messaggio loro continuano a mandare quello. Lettere, cifre e barra sono sempre le stesse in tutti i contest.", 12, false, "YaMuted");
        q.TextWrapping = about.TextWrapping = TextWrapping.Wrap;
        Button Choice(string text, bool contest)
        {
            var b = new Button { Content = text };
            b.Click += (_, _) => { _to = _sv.VoiceTargetFor(contest); _g = Guide(); question.IsVisible = false; body.IsVisible = true; Start(); };
            return b;
        }
        var two = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        two.Children.Add(Choice("Per tutti i contest", false)); two.Children.Add(Choice("Solo per questo", true));
        foreach (var c in new Control[] { q, two, about }) question.Children.Add(c);
        var both = new Panel(); both.Children.Add(body); both.Children.Add(question);
        var dp = new DockPanel { Margin = new Thickness(16) };
        _where.Margin = new Thickness(0, 0, 0, 10); _where.IsVisible = false; close.Margin = new Thickness(0, 10, 0, 0);
        DockPanel.SetDock(_where, Dock.Top); DockPanel.SetDock(close, Dock.Bottom);
        foreach (var c in new Control[] { _where, close, both }) dp.Children.Add(c);
        Content = dp;

        _recBtn.Click += (_, _) => { if (_rec) StopTake(); else StartTake(); };
        _hear.Click += (_, _) => Hear();
        _keep.Click += (_, _) => Keep();
        _skip.Click += (_, _) => Move(() => _g.Next(_missing.IsChecked == true), "Non ce ne sono altre da registrare.");
        _back.Click += (_, _) => Move(() => { _g.Go(_g.Index - 1); return true; }, "");
        _list.SelectionChanged += (_, _) => { if (!_filling && _list.SelectedIndex >= 0 && _list.SelectedIndex != _g.Index) { int at = _list.SelectedIndex; Move(() => { _g.Go(at); return true; }, ""); } };
        _pick.SelectionChanged += (_, _) => { if (_filling) return; _s.VoiceMicIn = _pick.SelectedIndex > 0 ? _pick.SelectedItem as string ?? "" : ""; OpenMic(); };
        _tick.Tick += (_, _) => Tick();
        Opened += (_, _) => { if (!ask) Start(); };
        Closing += (_, e) =>
        {
            if (_busy || _leave || !_rec && _take?.Usable != true) return;
            _leave = true; e.Cancel = true; if (_rec) StopTake(); _note.Text = "Questa registrazione non è ancora tenuta: premi «Tieni», oppure Chiudi di nuovo per lasciarla.";
        };
        Closed += (_, _) =>
        {
            if (!_tick.IsEnabled) return;   // chiusa sulla domanda: non si è cominciato
            _tick.Stop(); CloseMic(); _sv.StopReplay(); _s.VoiceGuideAt = _g.Current.Id; _s.Save();
        };
    }

    VoiceGuide Guide() => new(k =>
    {
        bool sp = k.StartsWith(MacroSeries.Sp, StringComparison.Ordinal); var label = _sv.VoiceLabel(k, _to);
        return label.Length > 0 ? $"il messaggio «{label}»" : sp ? "il messaggio per S&P" : "il messaggio che vuoi";
    }, i => _sv.VoiceRecorded(i, _to).Length > 0, _s.VoiceGuideAt);

    /// <summary>La scelta è fatta (o non serviva): da qui il microfono è aperto.</summary>
    void Start()
    {
        _where.Text = _to.Text(_s.InUse.Operator); _where.IsVisible = true;
        _missing.IsChecked = _g.DoneCount < _g.Items.Count;
        FillMics(); OpenMic(); Show("", false); _tick.Start(); _recBtn.Focus();
    }

    // ------------------------------------------------------------------ microfono
    void FillMics()
    {
        try { _mics = RttyEngine.CaptureDevices().ToList(); } catch (Exception ex) { Diagnostics.Write("Registra la voce", ex); }
        _filling = true;
        var names = _mics.Select(d => d.Name).Prepend(Default).ToList();
        if (_s.VoiceMicIn.Length > 0 && !names.Contains(_s.VoiceMicIn)) names.Add(_s.VoiceMicIn);   // staccato adesso: la scelta resta
        _pick.ItemsSource = names; _pick.SelectedIndex = _s.VoiceMicIn.Length > 0 ? names.IndexOf(_s.VoiceMicIn) : 0;
        _filling = false;
    }

    void OpenMic()
    {
        CloseMic(); _micNote.Text = "";
        try
        {
            int at = -1;
            if (_s.VoiceMicIn.Length > 0 && (at = _mics.FindIndex(d => d.Name == _s.VoiceMicIn)) < 0) { _micNote.Text = $"Il microfono «{_s.VoiceMicIn}» non c'è: collegalo o scegline un altro."; return; }
            int dev = at < 0 ? -1 : _mics[at].Index, mine = at < 0 ? _mics.FindIndex(d => d.IsDefault) : at, radio = _s.AudioInDevice < 0 ? _mics.FindIndex(d => d.IsDefault) : _mics.FindIndex(d => d.Index == _s.AudioInDevice);
            if (mine >= 0 && mine == radio) _micNote.Text = "Questo è anche l'ingresso dell'audio della radio: se senti la radio invece della tua voce, scegli il microfono.";
            var mic = new RttyEngine(Rate, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None);
            try { mic.StartCapture(dev); } catch { mic.Dispose(); throw; }
            _mic = mic;
        }
        catch (Exception ex) { Diagnostics.Write("Registra la voce", ex); _micNote.Text = "Microfono non aperto: " + ErrorText.Of(ex); }
    }

    void CloseMic() { _rec = false; _in.Clear(); var m = _mic; _mic = null; try { m?.Dispose(); } catch { } }

    void Tick()
    {
        if (_sv.VoiceGuideBlocked() is { Length: > 0 } why)
        {   // pedale, VOX, un altro programma: via anche l'audio preso, può esserci la radio dentro
            bool was = _rec; _rec = false; _in.Clear(); _mic?.ClearRaw(); _sv.StopReplay();
            if (was) Show(why, true);
            _recBtn.IsEnabled = false; return;
        }
        _sv.TakeHeard();
        _recBtn.IsEnabled = _mic != null && !_busy;
        if (_mic == null) return;
        double peak = 0; int n;
        try
        {
            while ((n = _mic.ReadRaw(_buf)) > 0)
            {
                for (int i = 0; i < n; i++) { peak = Math.Max(peak, Math.Abs(_buf[i])); _in.Add(_buf[i]); }
            }
        }
        catch (Exception ex) { Diagnostics.Write("Registra la voce", ex); CloseMic(); _micNote.Text = "Microfono perso: " + ErrorText.Of(ex); Show("", false); return; }
        if (!_rec && _in.Count > Rate * BeforeMs / 1000) _in.RemoveRange(0, _in.Count - Rate * BeforeMs / 1000);
        _peak = Math.Max(peak, _peak * 0.85);
        var (db, say) = VoiceCleaner.MicLevel(_peak);
        _meter.Value = Math.Clamp(db, -60, 0);
        _level.Text = $"Livello: {Math.Max(-60, db):0} dB, {say}" + (_rec ? $" · {_in.Count / (double)Rate:0.0} s" : "");
        _level.Res(TextBlock.ForegroundProperty, db > -1 ? "YaMult1" : "YaMuted");
        if (_rec && _in.Count > Rate * (_g.Current.Letter ? LetterS : MessageS)) StopTake();
    }

    // ------------------------------------------------------------------ registra, riascolta, tieni
    void StartTake()
    {
        if (_mic == null || _busy) return;
        if (_sv.VoiceGuideBlocked() is { Length: > 0 } why) { Show(why, true); return; }
        _sv.StopReplay(); _take = null; _leave = false; _rec = true;
        Show("Parla…", false);
    }

    async void StopTake()
    {
        _rec = false; if (_busy) return;
        var raw = _in.ToArray(); _in.Clear(); _busy = true; bool letter = _g.Current.Letter, clean = _clean.IsChecked == true;
        Show("Pulisco la registrazione…", false);
        string note; bool bad;
        try
        {
            Func<float[], float[]>? denoise = clean ? x => Denoiser.Clean(x, 90) : null;   // non tutto: la rete da sola indebolisce le consonanti
            _take = await Task.Run(() => VoiceCleaner.Make(raw, Rate, letter, denoise));
            note = _take.Advice; bad = _take.Problem != TakeProblem.None;
        }
        catch (Exception ex) { Diagnostics.Write("Registra la voce", ex); note = "Registrazione non riuscita: " + ErrorText.Of(ex); bad = true; }
        _busy = false;
        Show(_leave && _take?.Usable == true ? "Questa registrazione non è ancora tenuta: premi «Tieni», oppure Chiudi di nuovo per lasciarla." : note, bad);
        if (_take?.Usable == true) _hear.Focus(); else _recBtn.Focus();
    }

    void Hear()
    {
        string why;
        if (_take is { Usable: true } t) why = _sv.PlayTake(t.Clean, t.Rate);
        else
        {   // niente di nuovo: si riascolta quella che c'è già
            try
            {
                var (x, rate) = Wav.Read(_sv.VoiceRecorded(_g.Current, _to));
                why = _sv.PlayTake(x, rate);
            }
            catch (Exception ex) { why = "Riascolto non riuscito: " + ErrorText.Of(ex); }
        }
        if (why.Length > 0) { _note.Text = why; _note.Res(TextBlock.ForegroundProperty, "YaMult1"); }
    }

    void Keep()
    {
        if (_take is not { Usable: true } t || _busy) return;
        var i = _g.Current;
        try { if (_sv.KeepVoice(i, t, _to)) Kept.Add((_to.To, i.Id)); }
        catch (Exception ex) { Diagnostics.Write("Registra la voce", ex); Show("Registrazione non salvata: " + ErrorText.Of(ex), true); return; }
        _take = null;
        bool more = _g.Next(_missing.IsChecked == true);
        _s.VoiceGuideAt = _g.Current.Id; _s.Save();
        Show(more ? $"{i.Title}: salvata." : $"{i.Title}: salvata. Non ce ne sono altre da registrare.", false);
        _recBtn.Focus();
    }

    void Move(Func<bool> go, string end)
    {
        if (_busy) return;
        if (_rec) { _rec = false; _in.Clear(); }
        _sv.StopReplay(); _take = null; _leave = false;
        bool ok = go(); _s.VoiceGuideAt = _g.Current.Id;
        Show(ok ? "" : end, false); _recBtn.Focus();
    }

    void Show(string note, bool bad)
    {
        var i = _g.Current; bool done = _g.IsDone(i), take = _take?.Usable == true && !_busy && !_rec;
        _title.Text = i.Title + (done ? " ✓" : ""); _say.Text = "Di' " + i.Say;
        _note.Text = note.Length > 0 ? note : done ? "C'è già: puoi riascoltarla, rifarla o saltarla." : i.Id == VoiceTarget.SpF1 ? "Facoltativo: se lo registri, in S&P F1 manda questo messaggio e non chiama più CQ." : i.Sp ? "Facoltativo: se lo salti, in S&P parte il messaggio di adesso." : "";
        _note.Res(TextBlock.ForegroundProperty, bad ? "YaMult1" : "YaText");
        _recBtn.Content = _rec ? "■ Ferma" : take ? "● Rifai" : "● Registra";
        _recBtn.IsEnabled = _mic != null && !_busy; _hear.IsEnabled = take || done && !_rec && !_busy; _keep.IsEnabled = take; _skip.IsEnabled = _back.IsEnabled = !_busy;
        _count.Text = $"Registrate {_g.Items.Count(x => x.Letter && _g.IsDone(x))} di 37 fra lettere e cifre, {_g.Items.Count(x => !x.Letter && !x.Sp && _g.IsDone(x))} di 12 messaggi, {_g.Items.Count(x => x.Sp && _g.IsDone(x))} di 12 per S&P.";
        _filling = true;
        _list.ItemsSource = _g.Items.Select(x => (_g.IsDone(x) ? "✓ " : "    ") + x.Title).ToList();
        _list.SelectedIndex = _g.Index; _list.ScrollIntoView(_g.Index);
        _filling = false;
    }
}
