// YA-CONTEST — GPL-3.0-or-later
// «Arrivo da un altro programma»: in una finestra sola i log, le macro e le call history di N1MM, e la strada per Cabrillo, ADIF ed EDI.
// Tre pagine: che cosa portare, riepilogo, fatto. Finché non si preme «Importa» non si scrive niente; Annulla vale in ogni momento.
// Le letture e i controlli sono in YaContest.Core (N1mmArchive, N1mmLogPlan, MacroImportPlan, CallHistoryFiles), i file in ImportBatch.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Contest;
using YaContest.Core.Data;

namespace YaContest.App;

public enum ArrivalNext { None, FileHere, FileNewLog, OpenLog }

public sealed class ArrivalWindow : Window
{
    sealed class Row { public N1mmContestInstance C = null!; public CheckBox Take = null!; public ComboBox To = null!; }
    sealed class Hist { public CallHistoryCheck Check = null!; public ComboBox To = null!; }

    readonly MainWindow _w; readonly Settings _s;
    readonly List<ContestDefinition> _defs; readonly List<string> _names;   // la prima è il log di stazione
    readonly ContentControl _page = new();
    readonly TextBlock _busy = Ui.Text("", 13, true, "YaMult");
    readonly Button _back = new() { Content = "Indietro", MinWidth = 100 }, _cancel = new() { Content = "Annulla", MinWidth = 100, IsCancel = true }, _next = new() { Content = "Avanti", MinWidth = 120 };
    readonly CancellationTokenSource _cts = new();
    readonly CheckBox _withUnknown = new() { Content = "Importa anche questi, senza i comandi che non ci sono" };

    N1mmArchive? _archive; List<Row> _rows = new();
    readonly List<(string Path, MacroImportPlan Plan)> _macros = new();
    readonly List<Hist> _hist = new();
    List<N1mmLogPlan> _plans = new();
    Task _work = Task.CompletedTask;
    bool _closed, _done; int _at;

    /// <summary>Che cosa fare quando la finestra si chiude.</summary>
    public ArrivalNext Next { get; private set; }
    public string LogToOpen { get; private set; } = "";
    public bool HistoryImported { get; private set; }
    public bool MacrosImported { get; private set; }

    public ArrivalWindow(MainWindow w, Settings s)
    {
        _w = w; _s = s;
        var station = w.Definitions.Where(d => d.IsStationLog).Take(1);
        _defs = station.Concat(w.Definitions.Where(d => !d.IsStationLog && !PracticeLog.Is(d.Id)).OrderBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase)).ToList();
        _names = _defs.Select(d => d.IsStationLog ? "Log di stazione, in un file a parte" : $"{d.Name} ({d.Id})").ToList();
        Title = "Arrivo da un altro programma"; Width = 860; Height = 660; MinWidth = 640; MinHeight = 420; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        _busy.TextWrapping = TextWrapping.Wrap; _busy.VerticalAlignment = VerticalAlignment.Center;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { _back, _cancel, _next } };
        var foot = new DockPanel { Margin = new Thickness(0, 12, 0, 0) };
        DockPanel.SetDock(buttons, Dock.Right); foot.Children.Add(buttons); foot.Children.Add(_busy);
        var dp = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(foot, Dock.Bottom); dp.Children.Add(foot);
        dp.Children.Add(new ScrollViewer { Content = _page, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        Content = dp;
        _back.Click += (_, _) => { _busy.Text = ""; ShowSources(); };
        _cancel.Click += (_, _) => Close();
        _next.Click += (_, _) => { if (_at == 0) _ = PrepareAsync(); else if (_at == 1) _ = ImportAsync(); };
        Closing += (_, _) =>
        {
            _closed = true; _cts.Cancel();
            // la copia dell'archivio si toglie quando nessuno la legge più
            _ = _work.ContinueWith(_ => _archive?.Dispose(), TaskScheduler.Default);
        };
        ShowSources();
    }

    // ------------------------------------------------------------------ pezzi
    static StackPanel Body() => new() { Spacing = 6, Margin = new Thickness(0, 0, 14, 0) };
    static TextBlock Line(Panel p, string text, bool bold = false, string color = "YaText", double size = 13, double top = 0)
    {
        var t = Ui.Text(text, size, bold, color); t.TextWrapping = TextWrapping.Wrap; t.Margin = new Thickness(0, top, 0, 0); p.Children.Add(t);
        return t;
    }
    static void Head(Panel p, string text) => Line(p, text, true, "YaText", 15, 12);
    static Button Push(string text, Action a) { var b = new Button { Content = text }; b.Click += (_, _) => a(); return b; }
    static StackPanel Across(params Control[] c) { var s = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 }; s.Children.AddRange(c); return s; }

    void Busy(string text) { _busy.Text = text; bool on = text.Length > 0; _page.IsEnabled = _back.IsEnabled = !on; if (on) _next.IsEnabled = false; else Ready(); }
    void Ready() => _next.IsEnabled = _at == 0 ? _rows.Any(r => r.Take.IsChecked == true) || _macros.Count > 0 || _hist.Count > 0 : _at == 1 && Anything();
    bool Anything() => _plans.Any(p => p.Qsos.Count > 0) || _macros.Any(m => m.Plan.Take(_withUnknown.IsChecked == true).Any()) || _hist.Count > 0;

    /// <summary>Lavoro in sottofondo; falso se non è andato in fondo (annullato o errore, che si legge in basso).</summary>
    async Task<bool> Run(string what, Action work)
    {
        Busy(what + "…");
        try { var t = Task.Run(work); _work = t; await t; }
        catch (Exception ex)
        {
            if (_closed) return false;
            Busy(""); if (ex is OperationCanceledException) return false;
            Diagnostics.Write("Arrivo da un altro programma", ex); _busy.Text = "⚠ " + ErrorText.Of(ex);
            return false;
        }
        if (_closed) return false;
        Busy("");
        return true;
    }

    /// <summary>Le cartelle di N1MM stanno nei Documenti: se ci sono si parte da lì. Qui non si apre niente da soli.</summary>
    async Task<List<string>> Pick(string title, string what, string pattern, string n1mmFolder, bool many)
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "N1MM Logger+", n1mmFolder);
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Lang.T(title), AllowMultiple = many, SuggestedStartLocation = Directory.Exists(dir) ? await StorageProvider.TryGetFolderFromPathAsync(dir) : null,
            FileTypeFilter = new[] { new FilePickerFileType(Lang.T(what)) { Patterns = new[] { pattern } } },
        });
        return files.Select(f => f.TryGetLocalPath()).OfType<string>().ToList();
    }

    // ------------------------------------------------------------------ 1. che cosa portare
    void ShowSources()
    {
        _at = 0; _back.IsVisible = false; _next.IsVisible = true; _next.Content = "Avanti";
        foreach (var c in _rows.SelectMany(r => new Control[] { r.Take, r.To }).Concat(_hist.Select(h => h.To))) (c.Parent as Panel)?.Children.Remove(c);   // tornano nella pagina nuova
        var p = Body();
        Line(p, "Scegli che cosa portare: una cosa sola o tutte. Prima di importare vedi un riepilogo, e fino a quel momento non si scrive niente.");

        Head(p, "Log di N1MM Logger+");
        Line(p, "L'archivio ha estensione .s3db e di solito sta in Documenti, N1MM Logger+, Databases. Si legge da una copia: N1MM può restare acceso e il suo archivio non si tocca. Ogni contest diventa un log nuovo.", false, "YaMuted", 12);
        p.Children.Add(Across(Push("Scegli l'archivio…", () => _ = PickArchive())));
        if (_archive is { } a)
        {
            Line(p, $"{Path.GetFileName(a.Source)}: {(_rows.Count == 1 ? "un contest" : _rows.Count + " contest")}" + (a.DeletedQsos > 0 ? $". I {a.DeletedQsos} QSO cancellati in N1MM restano fuori." : ""), true);
            if (_rows.Count > 1)
            {
                void All(bool on) { foreach (var r in _rows) r.Take.IsChecked = on; }
                p.Children.Add(Across(Push("Tutti", () => All(true)), Push("Nessuno", () => All(false))));
            }
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,Auto,Auto,*"), RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", _rows.Count + 1))) };
            void At(Control c, int row, int col) { c.Margin = new Thickness(0, 2, 14, 2); c.VerticalAlignment = VerticalAlignment.Center; Grid.SetRow(c, row); Grid.SetColumn(c, col); g.Children.Add(c); }
            string[] heads = { "Contest in N1MM", "Data", "QSO", "Da noi diventa" };
            for (int i = 0; i < heads.Length; i++) At(Ui.Text(heads[i], 12, false, "YaMuted"), 0, i);
            for (int i = 0; i < _rows.Count; i++)
            {
                var r = _rows[i];
                At(r.Take, i + 1, 0); At(Ui.Text(r.C.FirstUtc?.ToString("dd/MM/yyyy") ?? "—", 13), i + 1, 1); At(Ui.Text(r.C.QsoCount.ToString(), 13), i + 1, 2); At(r.To, i + 1, 3);
            }
            p.Children.Add(g);
            if (_rows.Any(r => r.To.SelectedIndex == 0))
                Line(p, "Per quelli segnati come log di stazione non abbiamo trovato un contest uguale: scegline uno nell'elenco, importali come log di stazione (QSO e scambi restano, senza punteggio) o lasciali fuori. Se hai il file .udc di quel contest importalo prima, da File › Importa.", false, "YaMuted", 12);
        }

        Head(p, "Messaggi F1–F12 di N1MM (.mc)");
        p.Children.Add(Across(Push("Scegli i file…", () => _ = PickMacros())));
        foreach (var m in _macros.ToList())
            p.Children.Add(Across(Mid(Ui.Text($"{m.Plan.File} → {(m.Plan.Group == "SSB" ? "messaggi vocali" : m.Plan.Group)}, {m.Plan.Keys.Count} tasti", 13)), Push("Togli", () => { _macros.Remove(m); ShowSources(); })));

        Head(p, "Call history");
        Line(p, "Nomi, zone, province e locatori già noti: servono a proporre lo scambio.", false, "YaMuted", 12);
        p.Children.Add(Across(Push("Scegli i file…", () => _ = PickHistory())));
        foreach (var h in _hist.ToList())
            p.Children.Add(Across(Mid(Ui.Text($"{Path.GetFileName(h.Check.Path)}, {h.Check.Calls} nominativi, per", 13)), h.To, Push("Togli", () => { _hist.Remove(h); ShowSources(); })));

        Head(p, "Cabrillo, ADIF o EDI, da qualunque programma");
        Line(p, "Il file entra in un log già aperto, oppure in uno nuovo di cui scegli il contest. Il riepilogo arriva dopo la scelta del file.", false, "YaMuted", 12);
        var here = Push("Nel log aperto…", () => Leave(ArrivalNext.FileHere)); here.IsEnabled = _w.Session != null;
        p.Children.Add(Across(here, Push("In un log nuovo…", () => Leave(ArrivalNext.FileNewLog))));
        _page.Content = p; Ready();
        static TextBlock Mid(TextBlock t) { t.VerticalAlignment = VerticalAlignment.Center; return t; }
    }

    void Leave(ArrivalNext n) { Next = n; Close(); }

    async Task PickArchive()
    {
        if ((await Pick("Archivio dei log di N1MM", "Archivio N1MM", "*.s3db", "Databases", false)).FirstOrDefault() is not { } path || _closed) return;
        N1mmArchive? a = null;
        bool ok = await Run("Leggo l'archivio", () => a = N1mmArchive.Open(path, _cts.Token));
        if (!ok) { a?.Dispose(); return; }   // chiusa proprio mentre la copia finiva
        _archive?.Dispose(); _archive = a;
        _rows = a!.Contests.Select(c =>
        {
            var def = N1mmContestNames.Match(c, _defs);
            bool daily = def == null && c.ContestName.Equals("DX", StringComparison.OrdinalIgnoreCase);   // in N1MM il log di tutti i giorni
            var name = c.ContestName.Length == 0 ? "senza nome" : c.ContestName;
            var r = new Row
            {
                C = c, Take = new CheckBox { Content = name + (c.FullName.Length > 0 && !c.FullName.Equals(name, StringComparison.OrdinalIgnoreCase) ? $" — {c.FullName}" : ""), IsChecked = def != null || daily },
                To = new ComboBox { ItemsSource = _names, SelectedIndex = def == null ? 0 : _defs.IndexOf(def), MinWidth = 260, MaxWidth = 340 },
            };
            r.Take.IsCheckedChanged += (_, _) => Ready();
            r.To.SelectionChanged += (_, _) => { if (r.To.IsDropDownOpen) r.Take.IsChecked = true; };   // chi sceglie il contest lo vuole
            return r;
        }).ToList();
        ShowSources();
        if (_rows.Count == 0) _busy.Text = "In questo archivio non ci sono QSO.";
    }

    async Task PickMacros()
    {
        var files = await Pick("Macro di N1MM (.mc)", "Macro N1MM", "*.mc", "FunctionKeyMessages", true);
        if (_closed) return;
        var notes = new List<string>();
        foreach (var f in files)
            try
            {
                var plan = MacroImportPlan.Read(f);
                if (plan.Keys.Count == 0) { notes.Add($"{plan.File}: nessun tasto F1–F12, resta fuori"); continue; }
                // due file per lo stesso modo: il secondo cancellerebbe il primo
                if (_macros.FirstOrDefault(m => m.Plan.Group == plan.Group) is { Plan: { } old }) { _macros.RemoveAll(m => m.Plan == old); if (old.File != plan.File) notes.Add($"{plan.File} al posto di {old.File}: un file solo per modo"); }
                _macros.Add((f, plan));
            }
            catch (Exception ex) { Diagnostics.Write("Macro " + f, ex); notes.Add($"{Path.GetFileName(f)}: {ErrorText.Of(ex)}"); }
        ShowSources(); _busy.Text = string.Join(". ", notes);
    }

    async Task PickHistory()
    {
        var files = await Pick("Call history", "Call history", "*.txt", "CallHistoryFiles", true);
        if (_closed || files.Count == 0) return;
        var read = new List<CallHistoryCheck>();
        if (!await Run("Leggo le call history", () => { foreach (var f in files) { _cts.Token.ThrowIfCancellationRequested(); read.Add(CallHistoryFiles.Check(f)); } })) return;
        var notes = new List<string>();
        foreach (var c in read)
        {
            if (!c.Usable) { notes.Add($"{Path.GetFileName(c.Path)}: {c.Summary()[0].Text}"); continue; }
            _hist.RemoveAll(h => h.Check.Path == c.Path);
            var id = LogNames.ContestOf(c.Path, _defs.Where(d => !d.IsStationLog).Select(d => d.Id));
            _hist.Add(new Hist { Check = c, To = new ComboBox { ItemsSource = _names.Skip(1).Prepend("Tutti i contest").ToList(), SelectedIndex = id == null ? 0 : _defs.FindIndex(d => d.Id == id), MinWidth = 260, MaxWidth = 340 } });
        }
        ShowSources(); _busy.Text = string.Join(" ", notes);
    }

    string ContestOf(Hist h) => h.To.SelectedIndex > 0 ? _defs[h.To.SelectedIndex].Id : "";

    // ------------------------------------------------------------------ 2. riepilogo
    async Task PrepareAsync()
    {
        if (_hist.GroupBy(ContestOf).Any(g => g.Count() > 1)) { _busy.Text = "⚠ Due call history per lo stesso contest: ne vale una sola, togli l'altra o cambiale contest."; return; }
        var todo = _rows.Where(r => r.Take.IsChecked == true && r.To.SelectedIndex >= 0).Select(r => (r.C, Def: _defs[r.To.SelectedIndex])).ToList();
        var plans = new List<N1mmLogPlan>(); var a = _archive; var general = _s.GeneralStation().Copy(); var lists = _w.Lists; var cty = _w.Cty; var ct = _cts.Token;
        if (todo.Count > 0 && !await Run("Preparo il riepilogo", () =>
        {
            foreach (var (c, def) in todo) plans.Add(N1mmLogPlan.Prepare(c, a!.Read(c.ContestNr, ct), def, a.Station, general, cty, lists.IsValid, ct));
        })) return;
        _plans = plans; ShowSummary();
    }

    void ShowSummary()
    {
        _at = 1; _back.IsVisible = true; _next.Content = "Importa"; _busy.Text = "";
        var p = Body();
        void Lines(IEnumerable<(string Text, bool Warn)> l) { foreach (var (t, warn) in l) Line(p, (warn ? "⚠ " : "") + t, warn, warn ? "YaMult" : "YaText"); }
        foreach (var x in _plans)
        {
            Head(p, $"{(x.Source.ContestName.Length > 0 ? x.Source.ContestName : "Senza nome")} → {(x.Def.IsStationLog ? "log di stazione" : x.Def.Name)}");
            Lines(x.Summary());
            if (x.Qsos.Count == 0) Line(p, "Non si crea nessun log.");
        }
        if (_plans.Count > 0) Line(p, $"Ogni contest va in un file nuovo nella cartella dei log: quelli che hai non si toccano.", false, "YaMuted", 12, 6);
        foreach (var (path, m) in _macros)
        {
            Head(p, m.File);
            Lines(m.Summary(k => _s.Macros.GetValueOrDefault(k)));
            if (m.Group == "SSB" && m.Keys.Where(k => k.Wav.Length > 0 && MacroImport.FindWav(_s, Path.GetDirectoryName(path) ?? "", k.Wav) == null).Select(k => k.Wav).Distinct().ToList() is { Count: > 0 } gone)
                Line(p, $"⚠ Registrazioni non trovate: {string.Join(", ", gone)}. Copiale nella cartella dei messaggi vocali o registrale di nuovo.", true, "YaMult");
        }
        if (_macros.Any(m => m.Plan.NotUnderstood.Any()))
        {
            Line(p, "I messaggi con comandi che qui non ci sono restano fuori, e su quei tasti resta quello che hai adesso.");
            (_withUnknown.Parent as Panel)?.Children.Remove(_withUnknown);
            _withUnknown.IsCheckedChanged -= Again; _withUnknown.IsCheckedChanged += Again;
            p.Children.Add(_withUnknown);
        }
        foreach (var h in _hist)
        {
            Head(p, $"{Path.GetFileName(h.Check.Path)} → {(ContestOf(h) is { Length: > 0 } id ? id : "tutti i contest")}");
            Lines(h.Check.Summary());
            if (File.Exists(Path.Combine(AppServices.DataDir, CallHistoryFiles.NameFor(ContestOf(h))))) Line(p, "Prende il posto di quella che hai già, che resta accanto col nome .prima.");
        }
        _page.Content = p; Ready();
    }

    void Again(object? sender, Avalonia.Interactivity.RoutedEventArgs e) => Ready();

    // ------------------------------------------------------------------ 3. importazione
    async Task ImportAsync()
    {
        if (_done) return;
        using var batch = new ImportBatch();   // quello che non arriva in fondo si cancella
        var logs = _plans.Where(x => x.Qsos.Count > 0).ToList(); var hist = _hist.Select(h => (h.Check.Path, Id: ContestOf(h))).ToList(); var cty = _w.Cty; var ct = _cts.Token;
        if (!await Run("Importo", () =>
        {
            foreach (var l in logs) batch.AddLog(l, cty, Settings.LogDir, ct);
            foreach (var (f, id) in hist) { ct.ThrowIfCancellationRequested(); batch.AddHistory(f, id, AppServices.DataDir); }
        })) return;
        // da qui non si annulla più: i nomi si cambiano tutti insieme, in un attimo
        List<string> files;
        try { files = batch.Commit(); }
        catch (Exception ex) { Diagnostics.Write("Arrivo da un altro programma", ex); _busy.Text = "⚠ Non importato: " + ErrorText.Of(ex); return; }
        _done = true; HistoryImported = hist.Count > 0;
        foreach (var (path, m) in _macros) MacroImport.Apply(_s, m, Path.GetDirectoryName(path) ?? "", _withUnknown.IsChecked == true);
        if (_macros.Count > 0) { MacrosImported = true; _s.Save(); }
        ShowDone(logs, files);
    }

    void ShowDone(List<N1mmLogPlan> logs, List<string> files)
    {
        _at = 2; _back.IsVisible = _next.IsVisible = false; _cancel.Content = "Chiudi";
        var p = Body();
        Head(p, "Fatto");
        for (int i = 0; i < logs.Count; i++)
        {
            var f = files[i]; var open = Push("Apri", () => { LogToOpen = f; Leave(ArrivalNext.OpenLog); });
            var t = Ui.Text($"{(logs[i].Def.IsStationLog ? "Log di stazione" : logs[i].Def.Name)}: {logs[i].Qsos.Count} QSO in {Path.GetFileName(f)}", 13); t.TextWrapping = TextWrapping.Wrap; t.VerticalAlignment = VerticalAlignment.Center;
            var row = new DockPanel(); DockPanel.SetDock(open, Dock.Left); open.Margin = new Thickness(0, 0, 10, 0); row.Children.Add(open); row.Children.Add(t); p.Children.Add(row);
        }
        if (MacrosImported) Line(p, "Messaggi importati: provali prima di andare in onda, da Impostazioni › Macro.");
        if (HistoryImported) Line(p, "Call history importata: è già in uso.");
        if (logs.Count > 0) Line(p, "I log si riaprono quando vuoi da File › Apri log.", false, "YaMuted");
        _page.Content = p;
    }
}
