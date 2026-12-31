// YA-CONTEST — GPL-3.0-or-later
// Manuale d'uso (Aiuto › Manuale d'uso, Maiusc+F1), come in YA-NEC: data/manuale/Manuale.md, indice dei capitoli
// a sinistra, un capitolo alla volta a destra; in alto la ricerca con i risultati mentre scrivi, come in NBMODES e
// YA-NEC (motore: YaContest.Core.Data.ManualSearch). Formato del file (semplice):
//   # titolo   ## capitolo   ### paragrafo   #### sottoparagrafo   righe di testo (**grassetto**, `codice`)
//   > NOTA: ...   > ATTENZIONE: ...   elenchi "- "   tabelle | a | b | con riga |---|---|
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Data;

namespace YaContest.App;

public sealed class ManualWindow : Window
{
    public static string ManualDir => Path.Combine(AppContext.BaseDirectory, "data", "manuale");
    public static string ManualPath => PathFor(_lang);
    static string PathFor(string lang) => Path.Combine(ManualDir, lang == "it" ? "Manuale.md" : $"Manuale.{lang}.md");

    /// <summary>Lingue del manuale, con il nome nella lingua stessa (come in YA-NEC).</summary>
    public static readonly (string Code, string Name)[] Languages =
    {
        ("it","Italiano"),("en","English"),("es","Español"),("fr","Français"),("de","Deutsch"),("pt","Português"),("pt-br","Português (Brasil)"),
        ("ru","Русский"),("uk","Українська"),("pl","Polski"),("cs","Čeština"),("sk","Slovenčina"),("sl","Slovenščina"),("hu","Magyar"),
        ("ro","Română"),("el","Ελληνικά"),("tr","Türkçe"),("lt","Lietuvių"),("lv","Latviešu"),("et","Eesti"),
        ("nl","Nederlands"),("da","Dansk"),("sv","Svenska"),("nb","Norsk bokmål"),("is","Íslenska"),("af","Afrikaans"),
        ("ja","日本語"),("ko","한국어"),("zh","中文（简体）"),("zh-tw","中文（繁體）"),("th","ไทย"),("id","Bahasa Indonesia"),
        ("ar","العربية"),("he","עברית"),("ur","اردو"),("hi","हिन्दी"),("bn","বাংলা"),("tl","Tagalog"),
    };
    static readonly HashSet<string> Rtl = new() { "ar", "he", "ur" };
    static string _lang = "it";
    /// <summary>Lingua scelta (salvata in Settings.ManualLanguage); se manca il file si usa l'italiano.</summary>
    public static string Language { get => _lang; set => _lang = File.Exists(PathFor(value)) ? value : "it"; }
    public static event Action<string>? LanguageChanged;

    readonly List<(string Title, List<string> Lines)> _chapters = new();
    readonly ListBox _index = new() { Width = 300 };
    readonly StackPanel _body = new() { Spacing = 8, Margin = new Thickness(24, 16, 24, 30), MaxWidth = 960, HorizontalAlignment = HorizontalAlignment.Left };
    readonly ScrollViewer _scroll;
    readonly TextBox _search = new() { Watermark = "Cerca nel manuale (Ctrl+F)…", MinWidth = 220 };
    // risultati sotto la riga di ricerca: la tastiera resta nella riga
    readonly ListBox _results = new() { Focusable = false, MaxHeight = 420 };
    readonly TextBlock _menuHits = new() { FontSize = 12, Margin = new Thickness(12, 8, 12, 4), TextWrapping = TextWrapping.Wrap };
    readonly TextBlock _footer = new() { FontSize = 12, Opacity = 0.7, Margin = new Thickness(12, 4, 12, 8) };
    readonly Border _popup = new() { IsVisible = false, VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(8, 0, 8, 8), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), BoxShadow = BoxShadows.Parse("0 6 18 0 #60000000") };
    readonly Button _back = new() { Content = "◀ Indietro", IsEnabled = false };
    readonly DispatcherTimer _typing = new() { Interval = TimeSpan.FromMilliseconds(120) };
    readonly Stack<(int Chapter, double Y)> _history = new();
    // punti del capitolo aperto: inizio delle sezioni (riga nel capitolo) e testi con le parole cercate
    readonly Dictionary<int, Control> _anchors = new();
    readonly List<Control> _hits = new();
    Func<string, IReadOnlyList<(int Start, int Length)>>? _marks;
    ManualSearch? _engine;
    static readonly Dictionary<string, ManualSearch> Engines = new();
    int _shown = -1, _hitAt = -1;
    string _title = "YA-CONTEST - Manuale d'uso";

    static readonly IBrush NoteBg = new SolidColorBrush(Color.FromArgb(40, 80, 160, 255));
    static readonly IBrush WarnBg = new SolidColorBrush(Color.FromArgb(46, 255, 150, 40));
    // fondo del codice e righe delle tabelle: bianco velato sui temi scuri, nero velato sui chiari
    static IBrush CodeBg => Themes.Current.IsDark ? new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)) : new SolidColorBrush(Color.FromArgb(26, 0, 0, 0));

    /// <summary>Apre il manuale al capitolo numero <paramref name="chapterNumber"/> (vale in tutte le lingue).</summary>
    public ManualWindow(int chapterNumber) : this((string?)null)
    {
        var i = _chapters.FindIndex(c => c.Title.StartsWith(chapterNumber + ".") || c.Title.StartsWith(chapterNumber + " "));
        if (i < 0) i = chapterNumber - 1;
        if (i >= 0 && i < _chapters.Count) SelectChapter(i);
    }

    public ManualWindow(string? chapter = null)
    {
        Title = "YA-CONTEST — Manuale d'uso"; Width = 1200; Height = 820; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        Load();
        _scroll = new ScrollViewer { Content = _body };
        var left = new DockPanel { Width = 310 };
        var langs = Languages.Where(l => File.Exists(PathFor(l.Code))).ToList();
        var lang = new ComboBox { Margin = new Thickness(8, 8, 8, 0), HorizontalAlignment = HorizontalAlignment.Stretch, ItemsSource = langs.Select(l => l.Name).ToList(), SelectedIndex = Math.Max(0, langs.FindIndex(l => l.Code == _lang)) };
        lang.SelectionChanged += (_, _) =>
        {
            if (lang.SelectedIndex < 0 || langs[lang.SelectedIndex].Code == _lang) return;
            int cur = _index.SelectedItem is ListBoxItem { Tag: int k } ? k : 0;
            Language = langs[lang.SelectedIndex].Code; LanguageChanged?.Invoke(_lang);
            _chapters.Clear(); _engine = null; _marks = null; _history.Clear(); _back.IsEnabled = false; _shown = -1; Load(); ApplyDirection(); FillIndex();
            if (_chapters.Count > 0) SelectChapter(Math.Min(cur, _chapters.Count - 1));
            if (!string.IsNullOrWhiteSpace(_search.Text)) RunSearch();
        };
        DockPanel.SetDock(lang, Dock.Top); left.Children.Add(lang);
        _index.Margin = new Thickness(0, 8, 0, 0);
        left.Children.Add(_index);
        var dp = new DockPanel();
        var bar = SearchBar(); DockPanel.SetDock(bar, Dock.Top); dp.Children.Add(bar);
        var body = new Grid();
        var read = new DockPanel(); DockPanel.SetDock(left, Dock.Left); read.Children.Add(left); read.Children.Add(_scroll);
        body.Children.Add(read); body.Children.Add(_popup);
        dp.Children.Add(body);
        Content = dp;
        ApplyDirection();
        FillIndex();
        _index.SelectionChanged += (_, _) => { if (_index.SelectedItem is ListBoxItem { Tag: int i }) Show(i); };
        int start = chapter == null ? 0 : Math.Max(0, _chapters.FindIndex(c => c.Title.Contains(chapter, StringComparison.OrdinalIgnoreCase)));
        if (_chapters.Count > 0) SelectChapter(start);
        else _body.Children.Add(Ui.Text("Manuale non trovato: " + ManualPath, 14));
    }

    void ApplyDirection()
    {
        var rtl = Rtl.Contains(_lang);
        _body.FlowDirection = _index.FlowDirection = rtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        _body.HorizontalAlignment = rtl ? HorizontalAlignment.Right : HorizontalAlignment.Left;
    }

    void Load()
    {
        if (!File.Exists(ManualPath)) return;
        List<string>? cur = null;
        foreach (var raw in File.ReadAllLines(ManualPath))
        {
            if (raw.StartsWith("# ")) { _title = raw[2..].Trim(); continue; }
            if (raw.StartsWith("## ")) { cur = new List<string>(); _chapters.Add((raw[3..].Trim(), cur)); continue; }
            cur?.Add(raw);
        }
    }

    void FillIndex() =>
        _index.ItemsSource = _chapters.Select((c, i) => new ListBoxItem { Tag = i, Content = new TextBlock { Text = c.Title, TextWrapping = TextWrapping.Wrap, FontSize = 13 } }).ToList();

    void SelectChapter(int i)
    {
        foreach (var it in (_index.ItemsSource as IEnumerable<ListBoxItem>) ?? Array.Empty<ListBoxItem>())
            if (it.Tag is int k && k == i) { if (ReferenceEquals(_index.SelectedItem, it)) Show(i); else _index.SelectedItem = it; return; }
        Show(i);
    }

    // ---- ricerca ----

    Control SearchBar()
    {
        Button B(string t, string tip, Action a) { var b = new Button { Content = t, Focusable = false }; ToolTip.SetTip(b, tip); b.Click += (_, _) => a(); return b; }
        _back.Focusable = false; _back.Click += (_, _) => GoBack();
        ToolTip.SetTip(_search, "Una o più parole, in qualsiasi ordine. Invio apre il primo risultato, le frecce scelgono, Esc chiude. Trova anche le voci dei menu.");
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(6, 0, 0, 0), Children = {
            B("▲", "Punto trovato precedente in questo capitolo (Maiusc+F3)", () => NextHit(-1)), B("▼", "Punto trovato successivo in questo capitolo (F3)", () => NextHit(1)),
            B("Apri il PDF", "Lo stesso manuale in PDF, da stampare", OpenPdf) } };
        var bar = new DockPanel { Margin = new Thickness(8, 8, 8, 6) };
        _back.Margin = new Thickness(0, 0, 6, 0);
        DockPanel.SetDock(_back, Dock.Left); bar.Children.Add(_back);
        DockPanel.SetDock(right, Dock.Right); bar.Children.Add(right);
        bar.Children.Add(_search);

        var pop = new DockPanel();
        DockPanel.SetDock(_menuHits, Dock.Top); pop.Children.Add(_menuHits);
        DockPanel.SetDock(_footer, Dock.Bottom); pop.Children.Add(_footer);
        pop.Children.Add(_results);
        _popup.Child = pop; _popup.Res(Border.BackgroundProperty, "YaPanel"); _popup.Res(Border.BorderBrushProperty, "YaMuted");

        _typing.Tick += (_, _) => RunSearch();
        _search.TextChanged += (_, _) => { _typing.Stop(); _typing.Start(); };
        _search.AddHandler(KeyDownEvent, SearchKey, RoutingStrategies.Tunnel);
        _results.AddHandler(TappedEvent, (_, _) => OpenResult(_results.SelectedIndex), handledEventsToo: true);
        _scroll.AddHandler(PointerPressedEvent, (_, _) => HideResults(), RoutingStrategies.Tunnel);
        _index.AddHandler(PointerPressedEvent, (_, _) => HideResults(), RoutingStrategies.Tunnel);
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.F && e.KeyModifiers == KeyModifiers.Control) { _search.Focus(); _search.SelectAll(); e.Handled = true; }
            else if (e.Key == Key.F3) { NextHit(e.KeyModifiers == KeyModifiers.Shift ? -1 : 1); e.Handled = true; }
            else if (e.Key == Key.Escape) { if (_popup.IsVisible) HideResults(); else Close(); e.Handled = true; }
        };
        Opened += (_, _) => _search.Focus();
        Closed += (_, _) => _typing.Stop();
        return bar;
    }

    void SearchKey(object? sender, KeyEventArgs e)
    {
        int n = _results.ItemCount;
        switch (e.Key)
        {
            case Key.Enter: if (_typing.IsEnabled || !_popup.IsVisible) RunSearch(); OpenResult(Math.Max(0, _results.SelectedIndex)); break;
            case Key.Down or Key.Up when _popup.IsVisible && n > 0:
                _results.SelectedIndex = Math.Clamp(_results.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, n - 1);
                _results.ScrollIntoView(_results.SelectedIndex); break;
            case Key.Down when !string.IsNullOrWhiteSpace(_search.Text): RunSearch(); break;
            default: return;
        }
        e.Handled = true;
    }

    /// <summary>Indice della lingua aperta: si fa una volta sola (pochi centesimi di secondo).</summary>
    ManualSearch Engine => _engine ??= Engines.TryGetValue(_lang, out var m) ? m : Engines[_lang] = new ManualSearch(_chapters);

    void RunSearch()
    {
        _typing.Stop();
        var q = (_search.Text ?? "").Trim();
        if (q.Length == 0) { HideResults(); if (_marks != null) { _marks = null; var y = _scroll.Offset; Show(_shown); _scroll.Offset = y; } return; }
        var hits = Engine.Search(q);
        _results.ItemsSource = hits.Select(h =>
        {
            var p = new StackPanel { Spacing = 1, FlowDirection = _body.FlowDirection };
            if (h.Section.Path.Length > 0) p.Children.Add(new TextBlock { Text = h.Section.Path, FontSize = 11, Opacity = 0.65, TextTrimming = TextTrimming.CharacterEllipsis });
            p.Children.Add(new TextBlock { Text = h.Section.Title, FontSize = 14, FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis });
            var sn = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, MaxLines = 2, Inlines = new InlineCollection() };
            AddRuns(sn.Inlines, h.Snippet, 0, h.Marks, null); p.Children.Add(sn);
            return new ListBoxItem { Tag = h.Section, Content = p, Padding = new Thickness(12, 6), Focusable = false };
        }).ToList();
        if (hits.Count > 0) _results.SelectedIndex = 0;
        var menus = MenuHits(q);
        _menuHits.IsVisible = menus.Count > 0; _menuHits.Text = "Nei menu:  " + string.Join("   ·   ", menus);
        _footer.Text = hits.Count == 0 ? "Nessun risultato nel manuale" : hits.Count == 1 ? "1 risultato — Invio per aprirlo" : $"{hits.Count}{(hits.Count == 25 ? " o più" : "")} risultati — ↑ ↓ per scegliere, Invio per aprire, Esc per chiudere";
        _popup.IsVisible = true;
    }

    /// <summary>Voci dei menu della finestra principale che contengono le parole cercate (solo dove sono: non si eseguono).</summary>
    List<string> MenuHits(string q)
    {
        var res = new List<string>();
        var words = q.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (q.Length < 3 || Owner is not Window w || w.GetLogicalDescendants().OfType<Menu>().FirstOrDefault() is not { } menu) return res;
        void Walk(IEnumerable<object?> items, string path)
        {
            foreach (var m in items.OfType<MenuItem>())
            {
                if (m.Header is not string h) continue;
                h = h.Replace("_", "");
                var full = path.Length > 0 ? path + " › " + h : h;
                if (path.Length > 0 && res.Count < 3 && words.All(x => h.Contains(x, StringComparison.CurrentCultureIgnoreCase))) res.Add(full);
                Walk(m.Items, full);
            }
        }
        Walk(menu.Items, "");
        return res;
    }

    void HideResults() => _popup.IsVisible = false;

    void OpenResult(int i)
    {
        if (i < 0 || i >= _results.ItemCount || _results.Items[i] is not ListBoxItem { Tag: ManualSection s }) return;
        Remember();
        _marks = Engine.Marks((_search.Text ?? "").Trim());
        HideResults();
        SelectChapter(s.Chapter);
        // al primo punto trovato dentro la sezione; se le parole sono solo nel titolo, al titolo
        Dispatcher.UIThread.Post(() =>
        {
            UpdateLayout();
            double from = _anchors.TryGetValue(s.Line, out var a) ? Top(a) : 0;
            double to = _anchors.Where(k => k.Key > s.Line).Select(k => Top(k.Value)).DefaultIfEmpty(double.MaxValue).Min();
            _hitAt = _hits.FindIndex(h => Top(h) >= from && Top(h) < to);
            GoTo(_hitAt >= 0 && Top(_hits[_hitAt]) - from > _scroll.Viewport.Height * 0.6 ? Top(_hits[_hitAt]) - 60 : from - 8);
        }, DispatcherPriority.Background);
    }

    double Top(Control c) => c.TranslatePoint(new Point(0, 0), _body) is { } p ? p.Y + _body.Margin.Top : 0;
    void GoTo(double y) => _scroll.Offset = new Vector(0, Math.Clamp(y, 0, Math.Max(0, _scroll.Extent.Height - _scroll.Viewport.Height)));

    void NextHit(int dir)
    {
        if (_marks == null) { if (string.IsNullOrWhiteSpace(_search.Text)) return; _marks = Engine.Marks(_search.Text.Trim()); var y = _scroll.Offset; Show(_shown); _scroll.Offset = y; UpdateLayout(); }
        HideResults();
        if (_hits.Count == 0) return;
        _hitAt = _hitAt < 0 ? (dir > 0 ? 0 : _hits.Count - 1) : (_hitAt + dir + _hits.Count) % _hits.Count;
        GoTo(Top(_hits[_hitAt]) - 60);
    }

    void Remember() { if (_shown >= 0) { _history.Push((_shown, _scroll.Offset.Y)); _back.IsEnabled = true; } }

    void GoBack()
    {
        if (_history.Count == 0) return;
        var (c, y) = _history.Pop(); _back.IsEnabled = _history.Count > 0;
        HideResults(); SelectChapter(c);
        Dispatcher.UIThread.Post(() => { UpdateLayout(); GoTo(y); }, DispatcherPriority.Background);
    }

    /// <summary>PDF nella lingua del manuale (italiano se manca).</summary>
    public static string? PdfPath => new[] { _lang == "it" ? "Manuale.pdf" : $"Manuale.{_lang}.pdf", "Manuale.pdf" }.Select(f => Path.Combine(ManualDir, "pdf", f)).FirstOrDefault(File.Exists);

    void OpenPdf()
    {
        if (PdfPath is not { } f) { _footer.Text = "Manuale PDF non trovato"; _results.ItemsSource = null; _menuHits.IsVisible = false; _popup.IsVisible = true; return; }
        try { _ = Launcher.LaunchFileInfoAsync(new FileInfo(f)); } catch { }
    }

    void Show(int i)
    {
        if (i < 0 || i >= _chapters.Count) return;
        _shown = i; _hitAt = -1; _anchors.Clear(); _hits.Clear();
        _body.Children.Clear();
        var (title, lines) = _chapters[i];
        // in testa: icona del programma e titolo del manuale
        var head = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10 };
        try
        {
            using var st = Avalonia.Platform.AssetLoader.Open(new Uri("avares://YA-CONTEST/Assets/Icon/icon-256.png"));
            head.Children.Add(new Image { Source = new Avalonia.Media.Imaging.Bitmap(st), Width = 40, Height = 40 });
        }
        catch { }
        head.Children.Add(new TextBlock { Text = _title, FontSize = 12, Opacity = 0.7, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center });
        _body.Children.Add(head);
        _body.Children.Add(new TextBlock { Text = title, FontSize = 24, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
        var para = new List<string>();
        void Flush()
        {
            if (para.Count == 0) return;
            _body.Children.Add(Rich(string.Join(" ", para), 14));
            para.Clear();
        }
        for (int k = 0; k < lines.Count; k++)
        {
            var l = lines[k];
            if (l.Trim().Length == 0) { Flush(); continue; }
            if (l.StartsWith("```"))
            {
                // righe da copiare così come sono, fino al ``` di chiusura
                Flush();
                var code = new StackPanel { FlowDirection = FlowDirection.LeftToRight };
                for (k++; k < lines.Count && !lines[k].StartsWith("```"); k++) code.Children.Add(Rich("`" + lines[k].TrimEnd() + "`", 14));
                _body.Children.Add(new Border { Background = CodeBg, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8), Child = code });
                continue;
            }
            if (l.StartsWith("#### ")) { Flush(); _body.Children.Add(_anchors[k] = Heading(l[5..], 15)); continue; }
            if (l.StartsWith("### ")) { Flush(); _body.Children.Add(_anchors[k] = Heading(l[4..], 18)); continue; }
            if (l.StartsWith("> "))
            {
                Flush();
                var t = l[2..].Trim();
                // italiano: «NOTA:» / «ATTENZIONE:»; nelle traduzioni «ℹ …:» / «⚠ …:»
                bool warn = t.StartsWith("ATTENZIONE", StringComparison.OrdinalIgnoreCase) || t.StartsWith("⚠");
                _body.Children.Add(new Border
                {
                    Background = warn ? WarnBg : NoteBg, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8),
                    Child = Rich(t, 14),
                });
                continue;
            }
            if (l.TrimStart().StartsWith("|"))
            {
                Flush();
                var rows = new List<string>();
                while (k < lines.Count && lines[k].TrimStart().StartsWith("|")) rows.Add(lines[k++].Trim());
                k--;
                _body.Children.Add(Table(rows));
                continue;
            }
            if (l.TrimStart().StartsWith("- ") || Regex.IsMatch(l.TrimStart(), @"^\d+\. "))
            {
                Flush();
                var item = l.TrimStart();
                bool bullet = item.StartsWith("- ");
                var mark = bullet ? "•" : item[..item.IndexOf('.')] + ".";
                var text = bullet ? item[2..] : item[(item.IndexOf('.') + 2)..];
                int indent = (l.Length - l.TrimStart().Length) / 2;
                var g = new Grid { ColumnDefinitions = new ColumnDefinitions("24,*"), Margin = new Thickness(indent * 18, 0, 0, 0) };
                g.Children.Add(new TextBlock { Text = mark, FontSize = 14 });
                var r = Rich(text, 14); Grid.SetColumn(r, 1); g.Children.Add(r);
                _body.Children.Add(g);
                continue;
            }
            para.Add(l.Trim());
        }
        Flush();
        _scroll.Offset = new Vector(0, 0);
    }

    static TextBlock Heading(string t, double size) =>
        new() { Text = t.Trim(), FontSize = size, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 2) };

    /// <summary>Testo con **grassetto** e `codice`; le parole cercate evidenziate.</summary>
    SelectableTextBlock Rich(string s, double size)
    {
        var tb = new SelectableTextBlock { FontSize = size, TextWrapping = TextWrapping.Wrap };
        var inl = new InlineCollection();
        // i punti si cercano nel testo intero: una frase può passare dal grassetto al normale
        var marks = _marks?.Invoke(ManualSearch.Plain(s)) ?? Array.Empty<(int, int)>();
        if (marks.Count > 0) _hits.Add(tb);
        int at = 0;
        foreach (Match m in Regex.Matches(s, @"\*\*(.+?)\*\*|`(.+?)`|[^*`]+|[*`]"))
        {
            if (m.Groups[1].Success) { AddRuns(inl, m.Groups[1].Value, at, marks, r => r.FontWeight = FontWeight.SemiBold); at += m.Groups[1].Length; }
            else if (m.Groups[2].Success) { AddRuns(inl, m.Groups[2].Value, at, marks, r => { r.FontFamily = Ui.Mono; r.Background ??= CodeBg; }); at += m.Groups[2].Length; }
            else if (ManualSearch.Plain(m.Value) is { Length: > 0 } t) { AddRuns(inl, t, at, marks, null); at += t.Length; }
        }
        tb.Inlines = inl;
        return tb;
    }

    static readonly IBrush Hit = new SolidColorBrush(Color.FromArgb(120, 255, 210, 60));

    /// <summary>Aggiunge il testo (che comincia al carattere <paramref name="at"/> del totale) con i punti trovati in giallo.</summary>
    static void AddRuns(InlineCollection inl, string text, int at, IReadOnlyList<(int Start, int Length)> marks, Action<Run>? style)
    {
        void Put(int from, int to, bool hit) { if (to <= from) return; var r = new Run(text[from..to]); if (hit) r.Background = Hit; style?.Invoke(r); inl.Add(r); }
        int pos = 0;
        foreach (var (st, len) in marks)
        {
            int a = Math.Max(pos, st - at), b = Math.Min(text.Length, st + len - at);
            if (b <= a) continue;
            Put(pos, a, false); Put(a, b, true); pos = b;
        }
        Put(pos, text.Length, false);
    }

    Control Table(List<string> rows)
    {
        static string[] Cells(string r) => r.Trim().Trim('|').Split('|').Select(c => c.Trim()).ToArray();
        var data = rows.Where(r => !Regex.IsMatch(r, @"^\|?\s*:?-{2,}")).Select(Cells).ToList();
        int cols = data.Count == 0 ? 0 : data.Max(r => r.Length);
        var g = new Grid { Margin = new Thickness(0, 4, 0, 4) };
        for (int c = 0; c < cols; c++) g.ColumnDefinitions.Add(new ColumnDefinition(c == cols - 1 ? GridLength.Star : GridLength.Auto));
        for (int r = 0; r < data.Count; r++)
        {
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            for (int c = 0; c < data[r].Length; c++)
            {
                var cell = Rich(data[r][c], 13);
                if (r == 0) cell.FontWeight = FontWeight.SemiBold;
                var b = new Border { Child = cell, Padding = new Thickness(8, 4), BorderThickness = new Thickness(0, 0, 0, 1), BorderBrush = CodeBg, MaxWidth = c == cols - 1 ? double.PositiveInfinity : 340 };
                Grid.SetRow(b, r); Grid.SetColumn(b, c); g.Children.Add(b);
            }
        }
        return g;
    }
}
