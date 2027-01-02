// YA-CONTEST — GPL-3.0-or-later
// Verifica guidata delle impostazioni, un passo alla volta. Ogni passo mostra lo stato (YaContest.Core.Model.SetupGuide) e apre le
// finestre di impostazione che ci sono già: qui non si rifà niente in un secondo posto.
//  - Le prove partono solo da un pulsante e leggono i collegamenti già aperti, senza chiuderli.
//  - L'unico pulsante che trasmette è il TUNE del passo «Trasmissione»: lo dice, e Invio non lo preme.
//  - In rete si va solo con «Aggiorna adesso», «Controlla l'ora adesso» o accendendo il cluster. Nessuna password si mostra.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Rtty;

namespace YaContest.App;

public sealed partial class SetupGuideWindow : Window
{
    readonly MainWindow _w;
    readonly Settings _s;
    readonly SetupGuideProgress _p;
    readonly Dictionary<GuideStep, (Button B, TextBlock Mark)> _list = new();
    readonly TextBlock _title = Ui.Text("", 20, true), _count = Ui.Text("", 12, false, "YaMuted"), _state = Ui.Text("", 14, true);
    readonly StackPanel _body = new() { Spacing = 12 };
    readonly ScrollViewer _scroll = new();
    readonly Button _back = new() { Content = "Indietro" }, _skip = new() { Content = "Salta questo passo" }, _next = new() { Content = "Avanti", IsDefault = true, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    Action? _live;              // parti del passo che si aggiornano da sole
    GuideStep _step;
    bool _done, _tuneMine;
    List<string>? _inputs;      // schede audio in ingresso: null = elenco non ancora letto
    (string Folder, bool Exists)? _backup;

    readonly bool _news;        // solo le opzioni nuove, per chi aggiorna
    readonly StackPanel _left = new() { Margin = new Thickness(8), Spacing = 1 };
    readonly CheckBox _all = new() { Content = "Mostra tutto", Margin = new Thickness(16, 4, 8, 8) };
    List<GuideStep> _pages = new();

    /// <param name="news">Guida breve: solo le opzioni nuove di questa versione.</param>
    public SetupGuideWindow(MainWindow w, Settings s, bool news = false)
    {
        _w = w; _s = s; _p = s.Guide; _news = news;
        Title = news ? "Opzioni nuove di questa versione" : "Verifica guidata delle impostazioni"; Width = 860; Height = 620; MinWidth = 680; MinHeight = 440;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        FontFamily = Ui.Sans;

        foreach (var st in SetupGuide.Steps)
        {
            var mark = Ui.Text("", 13, true); mark.Width = 18;
            var b = new Button
            {
                Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { mark, Ui.Text(SetupGuide.Title(st), 13) } },
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(8, 6), Background = Brushes.Transparent,
            };
            b.Click += (_, _) => Go(st);
            _list[st] = (b, mark); _left.Children.Add(b);
        }

        ToolTip.SetTip(_all, news ? "Tutta la verifica guidata, non solo le opzioni nuove" : "Anche le pagine che non servono alle tue bande e ai tuoi apparati");
        _all.IsCheckedChanged += (_, _) => { ListPages(); Go(GuideOptions.Resume(_step, _pages)); };

        var later = new Button { Content = "Finisci dopo", IsCancel = true };
        ToolTip.SetTip(later, news ? "La ritrovi in Aiuto › Opzioni nuove di questa versione, da questo passo (Esc)" : _p.Pending ? "Si riapre da sola al prossimo avvio, da questo passo (Esc)" : "La ritrovi in Aiuto › Verifica guidata delle impostazioni (Esc)");
        later.Click += (_, _) => { if (StopTune()) return; Close(); };   // Esc mentre trasmette: prima ferma
        var never = new Button { Content = "Non mostrarla più", IsVisible = _p.Pending || news };
        ToolTip.SetTip(never, news ? "Nemmeno con gli aggiornamenti futuri. Resta in Aiuto › Opzioni nuove di questa versione" : "Resta in Aiuto › Verifica guidata delle impostazioni");
        never.Click += (_, _) => { if (news) _p.NewsOn = false; else _s.GuideOn = false; Finish(); };
        _back.Click += (_, _) => Go(GuideOptions.Move(_step, -1, _pages));
        _skip.Click += (_, _) => { _p.SetSkipped(_step, true); Go(GuideOptions.Move(_step, 1, _pages)); };
        _next.Click += (_, _) => { if (_step == GuideStep.Summary) { Finish(); return; } _p.SetSkipped(_step, false); Go(GuideOptions.Move(_step, 1, _pages)); };
        var btns = new DockPanel { Margin = new Thickness(12), LastChildFill = false };
        DockPanel.SetDock(never, Dock.Left); btns.Children.Add(never);
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { later, _back, _skip, _next } };
        DockPanel.SetDock(right, Dock.Right); btns.Children.Add(right);

        _state.TextWrapping = TextWrapping.Wrap;
        var head = new StackPanel { Spacing = 6, Margin = new Thickness(16, 12, 16, 8) };
        head.Children.Add(_count); head.Children.Add(_title);
        head.Children.Add(new Border { Child = _state, Padding = new Thickness(10, 8), CornerRadius = new CornerRadius(4) }.Res(Border.BackgroundProperty, "YaBg"));
        _body.Margin = new Thickness(16, 4, 16, 12); _scroll.Content = _body;
        var page = new DockPanel(); DockPanel.SetDock(head, Dock.Top); page.Children.Add(head); page.Children.Add(_scroll);

        var dp = new DockPanel();
        var bar = new Border { Child = btns, BorderThickness = new Thickness(0, 1, 0, 0) }.Res(Border.BorderBrushProperty, "YaBorder");
        DockPanel.SetDock(bar, Dock.Bottom); dp.Children.Add(bar);
        var list = new DockPanel(); DockPanel.SetDock(_all, Dock.Bottom); list.Children.Add(_all); list.Children.Add(new ScrollViewer { Content = _left });
        var side = new Border { Child = list, Width = 225, BorderThickness = new Thickness(0, 0, 1, 0) }.Res(Border.BorderBrushProperty, "YaBorder");
        DockPanel.SetDock(side, Dock.Left); dp.Children.Add(side);
        dp.Children.Add(page);
        Content = dp;

        Opened += (_, _) =>
        {
            // schermi piccoli: la finestra sta tutta nell'area di lavoro
            if (Screens.ScreenFromWindow(this) is { } scr)
            {
                var wa = scr.WorkingArea.Size.ToSize(scr.Scaling);
                Width = Math.Min(Width, wa.Width - 20); Height = Math.Min(Height, wa.Height - 50);
            }
            _ = ReadInputsAsync(); _ = LookBackupAsync();
            ListPages(); Go(GuideOptions.Resume(_news ? _p.CurrentNews : _p.Current, _pages));
            _timer.Start();
        };
        _timer.Tick += (_, _) => Tick();
        Closing += (_, _) => { StopTune(); _timer.Stop(); if (_done) { } else if (_news) _p.NewsStep = _step.ToString(); else _p.Later(_step); _s.Save(); };
    }

    /// <summary>Che cosa aprire quando la guida si chiude (ultima pagina).</summary>
    public StartChoice Choice { get; private set; }

    void Finish() { StopTune(); _done = true; if (_news) { _p.NewsSeen(); _p.NewsStep = ""; } else _p.Done(); Close(); }

    /// <summary>L'elenco a sinistra: le pagine che servono qui. «Mostra tutto» si vede solo se qualcosa manca.</summary>
    void ListPages(bool keep = false)
    {
        var f = Facts(); _pages = GuideOptions.Pages(f, _news, _all.IsChecked == true);
        if (keep && !_pages.Contains(_step)) { _pages.Add(_step); _pages.Sort(); }   // la pagina che si sta guardando non sparisce
        foreach (var (st, (b, _)) in _list) b.IsVisible = _pages.Contains(st);
        _all.IsVisible = GuideOptions.Pages(f, _news, false).Count < SetupGuide.Steps.Count;
    }

    // ------------------------------------------------------------------ dati e stato
    SetupFacts Facts()
    {
        var sv = _w.Services; var rig = sv?.RigNow ?? default; var ports = RadioDialog.SafePorts().ToHashSet(StringComparer.OrdinalIgnoreCase);
        bool com = _s.RigType == "hamlib" && _s.HamlibModel > 10;
        var fuori = new List<string>();
        if (_s.OnlineScore?.AnyEnabled == true) fuori.Add("punteggio online");
        if (_s.ClubLogEnabled) fuori.Add("Club Log");
        if (_s.QrzLookup || _s.QrzLogbookUpload) fuori.Add("QRZ.com");
        var dev = new List<(string, string)>();
        foreach (var r in _s.Rotors ?? new())
            if (r.Enabled && r.Type is not ("none" or ""))
                dev.Add((r.Name.Length > 0 ? "Rotore " + r.Name : "Rotore", r.Type is "gs232" or "spid" or "easycomm" or "prosistel" or "dcu1" && r.Port.Length == 0 ? "manca la porta COM" : ""));
        if (_s.AmpType != "none") dev.Add((AmpAdapter.Types.GetValueOrDefault(_s.AmpType, "Amplificatore"), _s.AmpPort.Length == 0 && _s.AmpHost.Length == 0 ? "manca la porta COM o l'indirizzo" : ""));
        string folder = _s.BackupFolder.Trim();
        return new SetupFacts
        {
            LanguageName = Lang.Available().FirstOrDefault(l => l.Code == NewLanguage).Name ?? NewLanguage, LanguageChanged = NewLanguage != Lang.Code,
            Call = _s.GeneralCall, Locator = _s.GeneralLocator, Cty = _w.Cty,
            RigType = _s.RigType, RigName = sv?.RigNameNow ?? "", RigPort = _s.RigPort, RigNeedsPort = com,
            RigNeedsAddress = _s.RigType is "icom-lan" or "kenwood-lan" && _s.RigLanHost.Length == 0 || _s.RigType == "ip-trx-ctrl" && _s.RemoteHost.Length == 0,
            RigConnected = rig.Connected, RigError = rig.Error ?? "", RigKHz = rig.KHz, RigMode = rig.Mode ?? "",
            PortExists = p => ports.Contains(p) || p.StartsWith('/') && File.Exists(p),
            PttMethod = _s.PttMethod, PttPort = _s.PttPort, CwKeyer = _s.CwKeyer, CwPort = _s.CwPort, RttyTx = _s.RttyTx, RttyFskPort = _s.RttyFskPort, TxViaTci = _s.TxAudioTci,
            AudioInputs = _inputs?.Count ?? 1, AudioInputChosen = _s.AudioInDevice >= 0, AudioInputName = InputName(),
            AudioFromNetwork = _s.RigType == "ip-trx-ctrl" || _s.RigType is "icom-lan" or "kenwood-lan" && _s.RigLanAudio,
            EmptyMacros = (from g in new[] { "CW", "RTTY" } from i in Enumerable.Range(1, 6) where string.IsNullOrWhiteSpace(_s.Macros.GetValueOrDefault($"{g}.F{i}")) select $"{g} F{i}").ToList(),
            ClusterOn = _s.ClusterAutoConnect, ClusterHost = _s.ClusterHost, ClusterStatus = sv?.ClusterStatusNow ?? "", Outgoing = fuori, Devices = dev,
            HasMasterDb = sv?.HasMasterDb == true, LastDbUpdateUtc = _s.LastDbUpdate, ClockOffsetS = sv?.ClockCheck?.Offset.TotalSeconds,
            BackupFolder = folder, BackupFolderExists = _backup is { } b && b.Folder == folder ? b.Exists : null, LogFolder = Path.GetDirectoryName(_w.Session?.FilePath ?? "") ?? Settings.LogDir,
            Bands = _w.SavedBands, BandsHidden = _s.StationBandsOn, VhfContest = _w.VhfContest, Rotors = (_s.Rotors ?? new()).Count(r => r.Enabled && r.Type is not ("none" or "")),
            VoiceMarks = _s.SsbPresenceOn, On = IsOn,
            UpdateCheck = _s.AutoCheckAppUpdates, UpdateAuto = _s.AppUpdateAuto, Internet = () => InternetPage.Facts(_s),
        };
    }

    string NewLanguage => _s.Language.Length > 0 ? _s.Language : Lang.Code;
    string InputName() => _s.AudioInDevice < 0 ? "Ingresso predefinito" : _inputs != null && _s.AudioInDevice < _inputs.Count ? _inputs[_s.AudioInDevice] : "Ingresso scelto";

    void ShowState(GuideStep s, GuideResult r)
    {
        _state.Text = s == GuideStep.Summary ? r.Text : $"{Sign(r.State)}  {Lang.T(SetupGuide.StateName(r.State))} — {Lang.T(r.Text)}";
        _state.Res(TextBlock.ForegroundProperty, Colour(r.State));
    }
    static string Sign(GuideState s) => s switch { GuideState.Ok => "✓", GuideState.Check => "!", _ => "–" };
    static string Colour(GuideState s) => s switch { GuideState.Ok => "YaMult2", GuideState.Check => "YaMult", _ => "YaMuted" };

    /// <summary>Stato di tutti i passi: al cambio di passo e dopo ogni modifica.</summary>
    void Refresh()
    {
        ListPages(true);
        _count.Text = $"Passo {_pages.IndexOf(_step) + 1} di {_pages.Count}"; _back.IsEnabled = _step != _pages[0];
        var f = Facts();
        foreach (var (st, (b, mark)) in _list)
        {
            if (st == _step) b.Res(BackgroundProperty, "YaNewBg"); else b.Background = Brushes.Transparent;
            if (st == GuideStep.Summary) continue;
            var r = SetupGuide.Evaluate(st, f, _p);
            mark.Text = Sign(r.State); mark.Res(TextBlock.ForegroundProperty, Colour(r.State));
            ToolTip.SetTip(b, SetupGuide.StateName(r.State));
            if (st == _step) ShowState(st, r);
        }
        _live?.Invoke();
    }

    void Tick()
    {
        if (_step is GuideStep.Radio or GuideStep.Transmit or GuideStep.Network or GuideStep.Databases) ShowState(_step, SetupGuide.Evaluate(_step, Facts(), _p));
        _live?.Invoke();
    }

    async Task ReadInputsAsync()
    {
        _inputs = await Task.Run(() => { try { return RttyEngine.CaptureDevices().Select(d => d.Name).ToList(); } catch { return new List<string>(); } });
        Refresh();
    }

    /// <summary>La cartella può essere in rete o su una chiavetta lenta: si guarda in sottofondo.</summary>
    async Task LookBackupAsync()
    {
        var f = _s.BackupFolder.Trim();
        if (f.Length == 0) return;
        bool ok = await Task.Run(() => Directory.Exists(f));
        _backup = (f, ok);
        Refresh();
    }

    // ------------------------------------------------------------------ passi
    void Go(GuideStep step)
    {
        StopTune();
        _step = step; if (_news) _p.NewsStep = step.ToString(); else _p.Step = step.ToString(); _s.Save();
        _live = null; _body.Children.Clear();
        _title.Text = SetupGuide.Title(step);
        switch (step)
        {
            case GuideStep.Language:
                LanguagePage();
                if (!_p.Pending || _news) break;   // solo in una nuova installazione
                Say("Hai già YA-CONTEST su un altro PC? Lì scegli File › Porta tutto su un altro PC…, poi riprendi da qui log, impostazioni, macro e messaggi vocali.");
                Actions(Btn("Riprendi da un altro PC…", () => _w.MoveProfile(this, true)));
                break;
            case GuideStep.Station:
                Say("Il tuo nominativo e il tuo locatore valgono per tutti i contest. Il locatore serve per distanze, direzioni d'antenna e contest VHF: due lettere, due cifre, due lettere, per esempio JN70CN.");
                Say("Nella stessa finestra ci sono provincia, zone e potenza: i contest le chiedono nello scambio.");
                Actions(Btn("Apri «Stazione»…", async () => { if (await new StationDialog(_s, _w.Cty).ShowDialog<bool>(this)) _w.GuideStationSaved(); }));
                break;
            case GuideStep.Bands: BandsPage(); break;
            case GuideStep.Alerts:
                Say("Valgono in tutti i contest. Nessuno ferma Invio.");
                Choices();
                break;
            case GuideStep.Vhf: VhfPage(); break;
            case GuideStep.Options: OptionsPage(); break;
            case GuideStep.Radio: RadioPage(); break;
            case GuideStep.Transmit: TransmitPage(); break;
            case GuideStep.Audio: AudioPage(); break;
            case GuideStep.Macros: MacrosPage(); break;
            case GuideStep.Network:
                Say("Il cluster manda l'elenco delle stazioni in aria. È spento finché non lo accendi tu: scegli un nodo e spunta «Connetti all'avvio». Il nodo riceve il tuo nominativo, e gli spot se ne mandi.");
                Say("Nei contest, in molte categorie «non assistito», il cluster è vietato: controlla il regolamento.");
                Say("Punteggio online, Club Log e QRZ.com sono nella stessa finestra. Di serie sono spenti: se non li usi lascia tutto com'è.");
                Actions(Btn("Apri «Rete»…", () => OpenNetwork("Cluster")));
                break;
            case GuideStep.Internet:
                var net = new InternetPage(_s, _w, this); net.Changed += Refresh;
                _body.Children.Add(net); break;
            case GuideStep.RotorAmp: RotorPage(); break;
            case GuideStep.Databases: DatabasesPage(); break;
            case GuideStep.Backup:
                Say("Ogni QSO si scrive subito sul disco. La copia di sicurezza ne mette un'altra dove vuoi tu: una chiavetta, un altro disco, la cartella di OneDrive o Dropbox.");
                Say("Scrivi la cartella in «Cartella di copia».");
                Actions(Btn("Scegli la cartella…", async () => { await OpenNetwork("Backup"); await LookBackupAsync(); }), NotUsed("Non voglio la copia"));
                _ = LookBackupAsync();
                break;
            case GuideStep.Updates: UpdatesPage(); break;
            case GuideStep.Summary: SummaryPage(); break;
        }
        _skip.IsVisible = step != GuideStep.Summary;
        _next.Content = step == GuideStep.Summary ? "Fine" : "Avanti";
        _scroll.Offset = default;
        Refresh();
        _next.Focus();
    }

    void RotorPage()
    {
        Say("Solo se li comandi dal PC. Se non li hai, vai avanti.");
        Actions(
            Btn("Rotori d'antenna…", async () => { if (!await new RotorsDialog(_s).ShowDialog<bool>(this)) return; _w.Services?.Restart(); if (_step == GuideStep.RotorAmp) Go(_step); }),
            Btn("Amplificatore…", () => OpenRadio("Amplificatore")));
        var l = (_s.Rotors ?? new()).Where(r => r.Enabled && r.Type is not ("none" or "")).ToList();
        Choices();
        for (int i = 0; i < l.Count; i++)
        {
            var c = l[i]; var title = c.Name.Length > 0 ? "Rotore " + c.Name : l.Count > 1 ? $"Rotore {i + 1}" : "Rotore";
            RotorBands(c, title);
            _body.Children.Add(RotorQuestions.Build(c, title, () => { _s.Save(); _w.Services?.RotorSetupChanged(); },
                () => _w.Services?.Rotors.Units.FirstOrDefault(u => ReferenceEquals(u.Config, c)) is { } unit ? _w.Services.RotorTest(unit) : ("Il rotore non è acceso: controlla tipo e porta", false),
                () => { if (_w.Services?.HasRotor == true) _w.Services.StopRotor(); }));
        }
    }

    void LanguagePage()
    {
        Say("In che lingua vuoi menu e finestre?");
        var langs = Lang.Available().ToList();
        var cb = new ComboBox { ItemsSource = langs.Select(l => l.Name).ToList(), SelectedIndex = langs.FindIndex(l => l.Code == NewLanguage), MinWidth = 260, MaxDropDownHeight = 320 };
        var note = Note();
        void Tell() => note.Text = NewLanguage == Lang.Code ? "" : Lang.In(NewLanguage, "Lingua cambiata: chiudi e riapri il programma per vedere tutte le finestre nella nuova lingua.");
        cb.SelectionChanged += (_, _) =>
        {
            if (cb.SelectedIndex < 0) return;
            _s.Language = langs[cb.SelectedIndex].Code; _s.Save();
            Tell(); Refresh();
        };
        _body.Children.Add(cb); _body.Children.Add(note);
        Tell();
        Say("Il manuale ha la sua lingua, che si sceglie dentro il manuale (Maiusc+F1).");
    }

    void RadioPage()
    {
        Say("Con il CAT il programma legge frequenza e modo dalla radio e la sposta quando clicchi uno spot. Scegli il modello, la porta COM (o l'indirizzo in rete) e la stessa velocità impostata nel menu della radio.");
        var note = Note();
        var test = new Button { Content = "Prova: leggi frequenza e modo" };
        test.Click += async (_, _) =>
        {
            if (_s.RigType == "none") { note.Text = "Scegli prima la radio."; return; }
            test.IsEnabled = false; note.Text = "Leggo la radio…";
            try
            {
                for (int i = 0; i < 24 && _w.Services?.RigNow is not { Connected: true, KHz: > 0 }; i++) await Task.Delay(250);
                note.Text = _w.Services?.RigNow is { Connected: true, KHz: > 0 } r ? $"La radio risponde: {r.KHz:0.00} kHz, {r.Mode}. Gira il VFO: il numero qui sopra deve cambiare."
                    : "La radio non risponde. Controlla che sia accesa, che la porta e la velocità siano giuste e che nessun altro programma usi la stessa porta.";
            }
            finally { test.IsEnabled = true; }
        };
        Actions(Btn("Scegli la radio…", () => OpenRadio("Radio")), test, NotUsed("Non ho il CAT"));
        _body.Children.Add(note);
        Say("La prova legge soltanto: non trasmette e non cambia niente sulla radio.");
    }

    void TransmitPage()
    {
        Say("Come il PC manda in trasmissione la radio (PTT) e come fa il CW e la RTTY. Con una radio recente via USB di solito vanno bene PTT «cat» e CW «cat»; con un'interfaccia a parte si usano le linee DTR e RTS, o un WinKeyer.");
        Actions(Btn("Scegli PTT, CW e RTTY…", () => OpenRadio("Trasmissione")), NotUsed("Non trasmetto dal PC"));
        _body.Children.Add(new Border { Height = 1 }.Res(Border.BackgroundProperty, "YaBorder"));
        var warn = Say("ATTENZIONE: il pulsante qui sotto TRASMETTE davvero. Collega prima un carico fittizio; se non l'hai, metti la potenza al minimo e scegli una frequenza libera della banda della tua antenna.");
        warn.FontWeight = FontWeight.Bold; warn.Res(TextBlock.ForegroundProperty, "YaMult1");
        var note = Note();
        var tune = new Button();
        ToolTip.SetTip(tune, "Clic o barra spaziatrice. Invio non lo preme, Esc ferma la trasmissione.");
        // Invio porta avanti la guida: non deve mai poter trasmettere
        tune.AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Enter) e.Handled = true; }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        bool was = false;
        tune.Click += (_, _) =>
        {
            if (_w.Services is not { } sv) return;
            if (sv.Tuning) { sv.ToggleTune(); return; }
            note.Text = ""; _tuneMine = was = true; sv.ToggleTune(); _live?.Invoke();
        };
        _live = () =>
        {
            bool on = _w.Services?.Tuning == true;
            tune.Content = on ? "STO TRASMETTENDO — ferma" : $"Trasmette la portante per {Math.Clamp(_s.TuneSeconds, 1, 60)} secondi (TUNE)";
            tune.IsEnabled = on || SetupGuide.Evaluate(GuideStep.Transmit, Facts(), _p).State == GuideState.Ok && (_s.RigType != "none" || _s.CwKeyer != "none");
            if (!on && was)
            {
                was = _tuneMine = false;
                note.Text = _w.ToastNow is { Length: > 0 } m ? m : "Trasmissione finita. La radio è passata in trasmissione e l'indicatore di potenza si è mosso? Allora PTT e CW vanno bene.";
            }
        };
        _body.Children.Add(tune); _body.Children.Add(note);
    }

    void AudioPage()
    {
        Say("L'audio della radio serve ai decodificatori CW e RTTY e alla cascata. Le radio con l'USB compaiono di solito come «USB Audio CODEC» o «USB AUDIO».");
        var list = Note();
        var note = Note();
        var meter = new ProgressBar { Minimum = -80, Maximum = 0, Value = -80, Height = 12 };
        var test = new Button { Content = "Misura il livello (3 secondi, solo ascolto)" };
        test.Click += async (_, _) =>
        {
            test.IsEnabled = false; note.Text = "Ascolto…"; int dev = _s.AudioInDevice;
            try
            {
                var (rms, peak) = await Task.Run(() => Measure(dev, db => Dispatcher.UIThread.Post(() => meter.Value = db)));
                var (ok, text) = SetupGuide.AudioLevel(rms, peak);
                note.Text = text;
                if (dev == _s.AudioInDevice) { _p.SetProved(GuideStep.Audio, ok); _s.Save(); }
            }
            catch (Exception ex) { Diagnostics.Write("Verifica guidata: audio", ex); note.Text = $"Ingresso non aperto: {ErrorText.Of(ex)}. Forse lo usa già un altro programma."; }
            finally { test.IsEnabled = true; if (_step == GuideStep.Audio) Refresh(); }
        };
        var pick = Btn("Scegli le schede audio…", async () =>
        {
            int before = _s.AudioInDevice;
            await OpenRadio("Audio");
            if (before != _s.AudioInDevice) { _p.SetProved(GuideStep.Audio, false); _s.Save(); }
        });
        Actions(pick, test, NotUsed("Non uso l'audio del PC"));
        _body.Children.Add(meter); _body.Children.Add(note); _body.Children.Add(list);
        _live = () => list.Text = _inputs == null ? "" : _inputs.Count == 0 ? "Ingressi trovati: nessuno." : "Ingressi trovati:\n" + string.Join("\n", _inputs.Select(n => "• " + n));
    }

    /// <summary>Tre secondi di solo ascolto con una cattura a parte: quella dei decodificatori resta aperta.</summary>
    static (double RmsDb, double PeakDb) Measure(int device, Action<double> show)
    {
        using var eng = new RttyEngine(12000, 1000, 1170, 45.45, RttyDecoders.None, RttyFlags.None);
        eng.StartCapture(device, 0);
        var buf = new float[4096]; double sum = 0, peak = 0; long n = 0;
        for (int i = 0; i < 30; i++)
        {
            Thread.Sleep(100);
            double s1 = 0; int n1 = 0, got;
            while ((got = eng.ReadRaw(buf)) > 0)
            {
                for (int k = 0; k < got; k++) { double v = buf[k]; s1 += v * v; peak = Math.Max(peak, Math.Abs(v)); }
                n1 += got;
            }
            if (n1 > 0) { sum += s1; n += n1; show(Db(Math.Sqrt(s1 / n1))); }
        }
        return (Db(n > 0 ? Math.Sqrt(sum / n) : 0), Db(peak));
        static double Db(double v) => v > 1e-6 ? 20 * Math.Log10(v) : -120;
    }

    void MacrosPage()
    {
        Say("I tasti da F1 a F12 mandano un messaggio. Questi sono i primi sei, quelli che si usano di più: vanno bene così per quasi tutti i contest.");
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,*,*") };
        void Cell(int r, int c, string t, bool bold = false, bool mono = false)
        {
            while (g.RowDefinitions.Count <= r) g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var b = Ui.Text(t, 13, bold, "YaText", mono); b.Margin = new Thickness(0, 3, 16, 3); b.TextWrapping = TextWrapping.Wrap;
            Grid.SetRow(b, r); Grid.SetColumn(b, c); g.Children.Add(b);
        }
        void Fill()
        {
            g.Children.Clear();
            Cell(0, 2, "CW", true); Cell(0, 3, "RTTY", true);
            for (int i = 1; i <= 6; i++)
            {
                Cell(i, 0, $"F{i}", true); Cell(i, 1, _s.Voice.GetValueOrDefault($"F{i}")?.Label ?? "");
                Cell(i, 2, _s.Macros.GetValueOrDefault($"CW.F{i}") ?? "", false, true); Cell(i, 3, _s.Macros.GetValueOrDefault($"RTTY.F{i}") ?? "", false, true);
            }
        }
        Fill();
        _body.Children.Add(g);
        Say("* è il tuo nominativo, ! quello della stazione che chiami, {EXCH} lo scambio del contest.");
        Say("In fonia gli stessi tasti mandano una registrazione: i file WAV si scelgono nella stessa finestra.");
        Actions(Btn("Cambia i messaggi…", async () => { if (await new MacroDialog(_s).ShowDialog<bool>(this)) { _w.GuideMacrosSaved(); Fill(); } }));
    }

    void DatabasesPage()
    {
        Say("L'elenco dei paesi (cty.dat) e quello dei nominativi (MASTER.SCP) sono già nel programma e di serie si aggiornano da soli ogni 7 giorni. Qui puoi farlo subito: scarica due file, non manda niente di tuo.");
        Say("L'ora conta: se l'orologio sbaglia di qualche minuto i tuoi QSO non combaciano con quelli dei corrispondenti.");
        var note = Note(); var clock = Note();
        Button Job(string text, Func<Task> job)
        {
            var b = new Button { Content = text };
            b.Click += async (_, _) =>
            {
                b.IsEnabled = false; note.Text = "Un momento…";
                try { await job(); await Task.Delay(300); note.Text = _w.ToastNow; }
                catch (Exception ex) { note.Text = ErrorText.Of(ex); }
                finally { b.IsEnabled = true; if (_step == GuideStep.Databases) Refresh(); }
            };
            return b;
        }
        Actions(Job("Aggiorna adesso", () => _w.Services?.UpdateDatabasesAsync() ?? Task.CompletedTask), Job("Controlla l'ora adesso", () => _w.Services?.CheckClockAsync(true) ?? Task.CompletedTask));
        _body.Children.Add(note); _body.Children.Add(clock);
        _live = () => clock.Text = $"Ora del PC: {DateTime.UtcNow:HH:mm:ss} UTC. {Lang.T(_w.Services?.ClockCheckStatus ?? "")}";
    }

    void UpdatesPage()
    {
        Say("Il programma può cercare da solo le versioni nuove, scaricarle e installarle quando lo chiudi, mai durante un contest. Log e impostazioni restano. Su Linux, con un pacchetto installato, alla chiusura il sistema chiede la password.");
        var check = new CheckBox { Content = "Cerca da solo le versioni nuove", IsChecked = _s.AutoCheckAppUpdates };
        var auto = new CheckBox { Content = "Scaricale e installale quando chiudo il programma", IsChecked = _s.AppUpdateAuto, IsEnabled = _s.AutoCheckAppUpdates, Margin = new Thickness(24, 0, 0, 0) };
        check.IsCheckedChanged += (_, _) => { _s.AutoCheckAppUpdates = auto.IsEnabled = check.IsChecked == true; _s.Save(); Refresh(); };
        auto.IsCheckedChanged += (_, _) => { _s.AppUpdateAuto = auto.IsChecked == true; _s.Save(); Refresh(); };
        _body.Children.Add(check); _body.Children.Add(auto);
        Say("Sono le stesse scelte di Aiuto › Aggiornamenti del programma.");
    }

    void SummaryPage()
    {
        var left = SetupGuide.Remaining(Facts(), _p, _pages);
        ShowState(GuideStep.Summary, left.Count == 0 ? new(GuideState.Ok, "Tutto a posto: puoi cominciare.") : new(GuideState.Check, left.Count == 1 ? "Resta una cosa da controllare." : $"Restano {left.Count} cose da controllare."));
        foreach (var (st, r) in left)
        {
            var go = new Button { Content = "Vai al passo", VerticalAlignment = VerticalAlignment.Top };
            go.Click += (_, _) => Go(st);
            var t = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Text = $"{Lang.T(SetupGuide.Title(st))}{(_p.IsSkipped(st) ? Lang.T(" (saltato)") : "")}: {Lang.T(r.Text)}" }.Res(TextBlock.ForegroundProperty, "YaText");
            var row = new DockPanel(); DockPanel.SetDock(go, Dock.Right); go.Margin = new Thickness(12, 0, 0, 0); row.Children.Add(go); row.Children.Add(t);
            _body.Children.Add(row);
        }
        if (_news && _all.IsChecked != true)
        {
            Say("Le stesse voci si cambiano quando vuoi dal menu Impostazioni. Questa guida si riapre da Aiuto › Opzioni nuove di questa versione.");
            return;
        }
        Say("Si può lavorare anche se resta qualcosa: queste impostazioni si cambiano quando vuoi dal menu Impostazioni, e questa guida si riapre da Aiuto › Verifica guidata delle impostazioni.");
        Say(_w.Session is { } open ? $"Da dove cominci? Se non scegli resta aperto il log di adesso: {open.Def.Name}." : "Da dove cominci?").FontWeight = FontWeight.Bold;
        foreach (var (c, button, text) in FirstStart.Offer(_s.ArrivalOffer))
        {
            var b = new Button { Content = button, MinWidth = 190, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 0, 12, 0) };
            b.Click += (_, _) => { Choice = c; Finish(); };
            var row = new DockPanel(); DockPanel.SetDock(b, Dock.Left); row.Children.Add(b);
            row.Children.Add(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 13, VerticalAlignment = VerticalAlignment.Center }.Res(TextBlock.ForegroundProperty, "YaText"));
            _body.Children.Add(row);
        }
        Say("Li ritrovi tutti nel menu File.");
    }

    // ------------------------------------------------------------------ pezzi
    TextBlock Say(string text)
    {
        var t = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, FontSize = 14 }.Res(TextBlock.ForegroundProperty, "YaText");
        _body.Children.Add(t);
        return t;
    }

    static TextBlock Note() => new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13 }.Res(TextBlock.ForegroundProperty, "YaNew");

    void Actions(params Button[] b)
    {
        var p = new WrapPanel();
        foreach (var x in b) { x.Margin = new Thickness(0, 0, 8, 6); p.Children.Add(x); }
        _body.Children.Add(p);
    }

    Button Btn(string text, Func<Task> open)
    {
        var b = new Button { Content = text };
        b.Click += async (_, _) =>
        {
            StopTune();   // mai una finestra davanti a una trasmissione
            try { await open(); } catch (Exception ex) { Diagnostics.Write("Verifica guidata", ex); }
            Refresh();
        };
        return b;
    }

    /// <summary>«Non ho il CAT» e simili: il passo diventa «non usato»; premuto di nuovo torna da controllare.</summary>
    Button NotUsed(string text)
    {
        var st = _step;
        var b = new Button();
        void Show() => b.Content = (_p.IsNotUsed(st) ? "☑ " : "☐ ") + Lang.T(text);
        b.Click += (_, _) => { _p.SetNotUsed(st, !_p.IsNotUsed(st)); _s.Save(); Show(); Refresh(); };
        Show();
        return b;
    }

    /// <summary>Le stesse finestre del menu Impostazioni, aperte sulla linguetta giusta.</summary>
    async Task OpenRadio(string tab) { if (await new RadioDialog(_s, _w) { InitialTab = tab }.ShowDialog<bool>(this)) _w.Services?.Restart(); }
    async Task OpenNetwork(string tab)
    {
        var sv = _w.Services;
        if (await new NetworkDialog(_s, _w.Session?.Def, sv?.ScoreUploadStatus, sv == null ? null : sv.SendScoreNowAsync, sv?.RulesPanel()) { InitialTab = tab }.ShowDialog<bool>(this)) sv?.Restart();
    }

    /// <summary>Ferma il TUNE partito da qui; vero se stava trasmettendo.</summary>
    bool StopTune()
    {
        if (!_tuneMine || _w.Services is not { Tuning: true } sv) return false;
        _tuneMine = false;
        sv.ToggleTune();
        return true;
    }
}
