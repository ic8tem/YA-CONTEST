// YA-CONTEST — GPL-3.0-or-later
// File › Statistiche e verifica dei log: dal contest aperto, o da una cartella di log, a un piccolo sito da pubblicare.
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.LogCheck;

namespace YaContest.App;

public sealed class StatsWindow : Window
{
    readonly MainWindow _w;
    readonly RadioButton _mine = new() { Content = "Il contest aperto", GroupName = "sorgente" }, _folder = new() { Content = "Una cartella di log (Cabrillo, EDI, .yalog)", GroupName = "sorgente" }, _cmp = new() { Content = "Confronto fra 2–4 log dello stesso contest (tuoi o di altri)", GroupName = "sorgente" };
    readonly TextBox _in = new() { IsReadOnly = true, MinWidth = 420 }, _start = new() { Width = 170, Watermark = "2027-01-09 12:00" };
    readonly ComboBox _contest = new() { MinWidth = 420, MaxDropDownHeight = 420 };
    readonly NumericUpDown _tol = new() { Minimum = 1, Maximum = 60, Increment = 1, Value = 10, FormatString = "0", Width = 120 }, _pen = new() { Minimum = 0, Maximum = 10, Increment = 1, Value = 0, FormatString = "0.#", Width = 120 };
    readonly CheckBox _pages = new() { Content = "Una pagina per ogni stazione", IsChecked = true };
    readonly TextBlock _status = Ui.Text("", 12); readonly TextBox _log = new() { IsReadOnly = true, AcceptsReturn = true, Height = 130, IsVisible = false, FontSize = 12 };
    readonly Button _go = new() { Content = "Crea le pagine", IsDefault = true }, _open = new() { Content = "Apri la pagina", IsEnabled = false }, _dir = new() { Content = "Apri cartella", IsEnabled = false };
    readonly StackPanel _multi = new() { Spacing = 8 }, _files = new() { Spacing = 4 };
    readonly List<string> _cmpFiles = new();
    StatsRun? _run; string _out = "";

    public StatsWindow(MainWindow w, IReadOnlyList<ContestDefinition> defs)
    {
        _w = w; Title = "Statistiche e verifica dei log"; SizeToContent = SizeToContent.WidthAndHeight; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        _contest.ItemsSource = new object[] { Lang.T("Riconosci dai log") }.Concat(defs.Where(d => !d.IsStationLog).Select(d => (object)new ComboBoxItem { Content = d.Name, Tag = d })).ToList(); _contest.SelectedIndex = 0;
        static Control Row(string label, params Control[] c)
        {
            var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 }; var l = Ui.Text(label, 12); l.Width = 170; l.VerticalAlignment = VerticalAlignment.Center; p.Children.Add(l);
            foreach (var x in c) { x.VerticalAlignment = VerticalAlignment.Center; p.Children.Add(x); }
            return p;
        }
        static TextBlock Note(string s) { var t = Ui.Text(s, 11, false, "YaMuted"); t.TextWrapping = TextWrapping.Wrap; t.MaxWidth = 640; t.HorizontalAlignment = HorizontalAlignment.Left; return t; }
        var pick = new Button { Content = "Scegli…" };
        pick.Click += async (_, _) =>
        {
            var f = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella coi log del contest") });
            if (f.FirstOrDefault()?.TryGetLocalPath() is { } d) { _in.Text = d; _folder.IsChecked = true; }
        };
        _multi.Children.Add(Row("Cartella dei log:", _in, pick));
        _multi.Children.Add(Row("Contest:", _contest));
        _multi.Children.Add(Row("Inizio del contest (UTC):", _start, Note("Vuoto = i QSO fuori orario non si controllano.")));
        _multi.Children.Add(Row("Differenza d'orario (min):", _tol, Note("Ammessa fra i due log.")));
        _multi.Children.Add(Row("Penalità per QSO errato:", _pen, Note("Punti tolti in più, in multipli di quelli del QSO.")));
        _multi.Children.Add(_pages);
        _multi.Children.Add(Note("Ogni QSO si cerca nel log del corrispondente. I rapporti con gli errori vanno nella cartella «rapporti-privati»: non pubblicarla, manda a ciascuno il suo."));
        var addLogs = new Button { Content = "Scegli i log…" };
        addLogs.Click += async (_, _) =>
        {
            IStorageFolder? start = null; try { start = await StorageProvider.TryGetFolderFromPathAsync(Settings.LogDir); } catch { }
            var f = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Lang.T("Da 2 a 4 log dello stesso contest"), AllowMultiple = true, SuggestedStartLocation = start,
                FileTypeFilter = new[] { new FilePickerFileType("Cabrillo, EDI, yalog") { Patterns = new[] { "*.yalog", "*.log", "*.cbr", "*.cab", "*.txt", "*.edi" } } } });
            foreach (var p in f.Select(x => x.TryGetLocalPath()).OfType<string>()) if (!_cmpFiles.Contains(p, StringComparer.OrdinalIgnoreCase) && _cmpFiles.Count < LogCompare.Max) _cmpFiles.Add(p);
            FillFiles();
        };
        var cmpBox = new StackPanel { Spacing = 6 };
        cmpBox.Children.Add(Row("Log da confrontare:", addLogs, Note("Per esempio il tuo dell'anno scorso, o quello di un amico.")));
        cmpBox.Children.Add(_files);
        cmpBox.Children.Add(Note("La pagina contiene nominativi e orari dei log confrontati: se non sono tuoi, pubblicala solo se chi li ha fatti è d'accordo."));
        void Mode() { _multi.IsVisible = _folder.IsChecked == true; cmpBox.IsVisible = _cmp.IsChecked == true; }
        foreach (var rb in new[] { _mine, _folder, _cmp }) rb.IsCheckedChanged += (_, _) => Mode();
        _mine.IsEnabled = w.Session != null; _mine.IsChecked = w.Session != null; _folder.IsChecked = w.Session == null; Mode();
        _go.Click += async (_, _) => await Run();
        _open.Click += (_, _) => { if (_run != null) try { _ = Launcher.LaunchFileInfoAsync(new FileInfo(_run.Index)); } catch (Exception ex) { _status.Text = ErrorText.Of(ex); } };
        _dir.Click += (_, _) => _w.OpenFolderPublic(_out);
        var close = new Button { Content = "Chiudi", IsCancel = true }; close.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right }; btns.Children.AddRange(new[] { _go, _open, _dir, close });
        _status.TextWrapping = TextWrapping.Wrap; _status.MaxWidth = 640; _status.HorizontalAlignment = HorizontalAlignment.Left;
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 10 };
        sp.Children.AddRange(new Control[] { _mine, _folder, _multi, _cmp, cmpBox, Note("Le pagine si aprono anche senza Internet e si mettono così come sono su qualunque spazio web. Non contengono e-mail, indirizzi né locatori precisi, solo il quadrato (JN70)."), _status, _log, btns });
        Content = sp;
    }

    void FillFiles()
    {
        _files.Children.Clear();
        foreach (var f in _cmpFiles)
        {
            var del = new Button { Content = "✕", Padding = new Thickness(6, 1) }; del.Click += (_, _) => { _cmpFiles.Remove(f); FillFiles(); }; ToolTip.SetTip(del, "Togli");
            var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(178, 0, 0, 0) }; p.Children.Add(del);
            var t = Ui.Text(Path.GetFileName(f), 12); t.VerticalAlignment = VerticalAlignment.Center; ToolTip.SetTip(t, f); p.Children.Add(t); _files.Children.Add(p);
        }
    }

    async Task RunCompare()
    {
        if (_cmpFiles.Count < 2) { _status.Text = "Scegli almeno due log."; return; }
        var files = _cmpFiles.ToList(); var site = new SiteOptions { Version = AppServices.Version };
        _out = Path.Combine(Settings.LogDir, "statistiche", Regex.Replace(string.Join("-", files.Select(Path.GetFileNameWithoutExtension)), @"[^\w\-. ]", "_") is var n && n.Length > 80 ? n[..80] : n);
        _go.IsEnabled = _open.IsEnabled = _dir.IsEnabled = false; _log.IsVisible = false; _status.Text = "Confronto dei log in corso…";
        try
        {
            var defs = _w.Definitions; var cty = _w.Cty; var dir = _out;
            _run = await Task.Run(() => StatsRun.Compare(files, dir, defs, cty, null, site));
            _status.Text = $"Pagina pronta: {string.Join(", ", _run.Compared.Select(c => c.Name))}. {_run.Def!.Name}.";
            _log.IsVisible = _run.Problems.Count > 0; _log.Text = string.Join("\n", _run.Problems);
            _open.IsEnabled = _dir.IsEnabled = true;
        }
        catch (Exception ex) { Diagnostics.Write("Statistiche", ex); _status.Text = ErrorText.Of(ex); }
        _go.IsEnabled = true;
    }

    async Task Run()
    {
        if (_cmp.IsChecked == true) { await RunCompare(); return; }
        bool mine = _mine.IsChecked == true; var s = _w.Session;
        var input = mine ? s?.FilePath ?? "" : _in.Text ?? "";
        if (input.Length == 0) { _status.Text = "Scegli prima la cartella dei log."; return; }
        var startTxt = (_start.Text ?? "").Trim(); var start = mine ? null : StatsRun.ParseStart(startTxt);
        if (!mine && startTxt.Length > 0 && start == null) { _status.Text = "Data d'inizio non valida: scrivila come 2027-01-09 12:00."; return; }
        var def = mine ? s!.Def : (_contest.SelectedItem as ComboBoxItem)?.Tag as ContestDefinition;
        var o = new CheckOptions { ToleranceMinutes = (int)(_tol.Value ?? 10), Penalty = (double)(_pen.Value ?? 0), StartUtc = start };
        var site = new SiteOptions { Iota = _w.Services?.IotaDb, Version = AppServices.Version, StationPages = _pages.IsChecked == true };
        var name = Regex.Replace(Path.GetFileNameWithoutExtension(input.TrimEnd('/', '\\')), @"[^\w\-. ]", "_");
        _out = Path.Combine(Settings.LogDir, "statistiche", name);
        _go.IsEnabled = _open.IsEnabled = _dir.IsEnabled = false; _log.IsVisible = false; _status.Text = "Controllo dei log in corso…";
        try
        {
            var defs = _w.Definitions; var cty = _w.Cty; var dir = _out;
            _run = await Task.Run(() => StatsRun.Go(input, dir, defs, cty, def, o, site));
            int n = _run.Results.Count, q = _run.Results.Sum(r => r.Qsos.Count), bad = _run.Results.Sum(r => r.Removed);
            _status.Text = n == 1 ? $"Pagina pronta: {q} QSO." : $"Pagine pronte: {n} log, {q} QSO, {bad} annullati. {_run.Def!.Name}.";
            _log.IsVisible = _run.Problems.Count > 0; _log.Text = string.Join("\n", _run.Problems);
            _open.IsEnabled = _dir.IsEnabled = true;
        }
        catch (Exception ex) { Diagnostics.Write("Statistiche", ex); _status.Text = ErrorText.Of(ex); }
        _go.IsEnabled = true;
    }

    /// <summary>«YA-CONTEST --statistiche CARTELLA [--uscita DIR] [--contest ID] [--inizio "2027-01-09 12:00"] [--tolleranza MIN] [--penalita N]»: come la finestra, senza aprirla.</summary>
    public static int Cli(string[] a, TextWriter o)
    {
        string Arg(string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : ""; }
        try
        {
            bool compare = Array.IndexOf(a, "--confronta") >= 0; var cmp = a.SkipWhile(x => x != "--confronta").Skip(1).TakeWhile(x => !x.StartsWith("--")).ToList();
            var input = Arg("--statistiche"); if (input.Length == 0 && !compare) throw new ArgumentException("--statistiche CARTELLA");
            var data = Path.Combine(AppContext.BaseDirectory, "data"); var user = Path.Combine(Settings.ConfigDir, "cty.dat");
            var cty = CtyDat.Load(File.Exists(user) ? user : Path.Combine(data, "cty.dat"));
            var defs = ContestDefinition.LoadFolder(Path.Combine(data, "contests")).ToList();
            var own = ContestDefinition.LoadFolder(Path.Combine(Settings.ConfigDir, "contest")).ToList(); defs.RemoveAll(d => own.Any(x => x.Id == d.Id)); defs.AddRange(own);
            try { Lang.Load(Settings.Load().Language); } catch { }
            var id = Arg("--contest"); var def = id.Length == 0 ? null : defs.FirstOrDefault(d => d.Id.Equals(id, StringComparison.OrdinalIgnoreCase)) ?? throw new ArgumentException("--contest " + id);
            if (compare)
            {
                if (cmp.Count < 2) throw new ArgumentException("--confronta LOG1 LOG2 [LOG3] [LOG4]");
                var k = StatsRun.Compare(cmp, Arg("--uscita") is { Length: > 0 } cu ? cu : Path.GetDirectoryName(Path.GetFullPath(cmp[0]))!, defs, cty, def, new SiteOptions { Version = AppServices.Version });
                foreach (var x in k.Problems) o.WriteLine("  " + x);
                o.WriteLine(k.Index); return 0;
            }
            var opt = new CheckOptions(); if (int.TryParse(Arg("--tolleranza"), out var t) && t > 0) opt.ToleranceMinutes = t;
            if (double.TryParse(Arg("--penalita"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var p)) opt.Penalty = p;
            if (Arg("--inizio") is { Length: > 0 } st) opt.StartUtc = StatsRun.ParseStart(st) ?? throw new ArgumentException("--inizio " + st);
            Iota? iota = null; try { if (File.Exists(Path.Combine(AppServices.DataDir, "groups.json"))) iota = Iota.LoadFolder(AppServices.DataDir); } catch { }
            var dest = Arg("--uscita") is { Length: > 0 } u ? u : Path.Combine(File.Exists(input) ? Path.GetDirectoryName(Path.GetFullPath(input))! : input.TrimEnd('/', '\\') + "-statistiche");
            var r = StatsRun.Go(input, dest, defs, cty, def, opt, new SiteOptions { Iota = iota, Version = AppServices.Version });
            foreach (var x in r.Problems) o.WriteLine("  " + x);
            o.WriteLine($"{r.Def!.Name}: {r.Results.Count} log, {r.Results.Sum(x => x.Qsos.Count)} QSO"); o.WriteLine(r.Index); if (r.ReportsDir.Length > 0) o.WriteLine(r.ReportsDir);
            return 0;
        }
        catch (Exception ex) { o.WriteLine(ex.Message); return 1; }
        finally { o.Flush(); }
    }
}
