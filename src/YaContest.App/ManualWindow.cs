// YA-CONTEST — GPL-3.0-or-later
// Manuale d'uso (Aiuto › Manuale d'uso, Maiusc+F1), come in YA-NEC: data/manuale/Manuale.md, indice dei capitoli
// a sinistra, un capitolo alla volta a destra, ricerca nel testo. Formato del file (semplice):
//   # titolo   ## capitolo   ### paragrafo   #### sottoparagrafo   righe di testo (**grassetto**, `codice`)
//   > NOTA: ...   > ATTENZIONE: ...   elenchi "- "   tabelle | a | b | con riga |---|---|
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;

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
    readonly TextBox _search = new() { Watermark = "Cerca nel manuale", Margin = new Thickness(8) };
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
            _chapters.Clear(); Load(); ApplyDirection(); FillIndex(_search.Text ?? "");
            if (_chapters.Count > 0) SelectChapter(Math.Min(cur, _chapters.Count - 1));
        };
        DockPanel.SetDock(lang, Dock.Top); left.Children.Add(lang);
        DockPanel.SetDock(_search, Dock.Top); left.Children.Add(_search);
        left.Children.Add(_index);
        var dp = new DockPanel();
        DockPanel.SetDock(left, Dock.Left); dp.Children.Add(left);
        dp.Children.Add(_scroll);
        Content = dp;
        ApplyDirection();
        FillIndex("");
        _index.SelectionChanged += (_, _) => { if (_index.SelectedItem is ListBoxItem { Tag: int i }) Show(i); };
        _search.TextChanged += (_, _) => FillIndex(_search.Text ?? "");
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

    void FillIndex(string filter)
    {
        var items = new List<ListBoxItem>();
        for (int i = 0; i < _chapters.Count; i++)
        {
            var (t, lines) = _chapters[i];
            if (filter.Length > 0 && !t.Contains(filter, StringComparison.OrdinalIgnoreCase) && !lines.Any(l => l.Contains(filter, StringComparison.OrdinalIgnoreCase))) continue;
            items.Add(new ListBoxItem { Tag = i, Content = new TextBlock { Text = t, TextWrapping = TextWrapping.Wrap, FontSize = 13 } });
        }
        _index.ItemsSource = items;
    }

    void SelectChapter(int i)
    {
        foreach (var it in (_index.ItemsSource as IEnumerable<ListBoxItem>) ?? Array.Empty<ListBoxItem>())
            if (it.Tag is int k && k == i) { _index.SelectedItem = it; return; }
        Show(i);
    }

    void Show(int i)
    {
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
        string filter = (_search.Text ?? "").Trim();
        var para = new List<string>();
        void Flush()
        {
            if (para.Count == 0) return;
            _body.Children.Add(Rich(string.Join(" ", para), 14, filter));
            para.Clear();
        }
        for (int k = 0; k < lines.Count; k++)
        {
            var l = lines[k];
            if (l.Trim().Length == 0) { Flush(); continue; }
            if (l.StartsWith("#### ")) { Flush(); _body.Children.Add(Heading(l[5..], 15)); continue; }
            if (l.StartsWith("### ")) { Flush(); _body.Children.Add(Heading(l[4..], 18)); continue; }
            if (l.StartsWith("> "))
            {
                Flush();
                var t = l[2..].Trim();
                // italiano: «NOTA:» / «ATTENZIONE:»; nelle traduzioni «ℹ …:» / «⚠ …:»
                bool warn = t.StartsWith("ATTENZIONE", StringComparison.OrdinalIgnoreCase) || t.StartsWith("⚠");
                _body.Children.Add(new Border
                {
                    Background = warn ? WarnBg : NoteBg, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8),
                    Child = Rich(t, 14, filter),
                });
                continue;
            }
            if (l.TrimStart().StartsWith("|"))
            {
                Flush();
                var rows = new List<string>();
                while (k < lines.Count && lines[k].TrimStart().StartsWith("|")) rows.Add(lines[k++].Trim());
                k--;
                _body.Children.Add(Table(rows, filter));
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
                var r = Rich(text, 14, filter); Grid.SetColumn(r, 1); g.Children.Add(r);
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
    static SelectableTextBlock Rich(string s, double size, string filter)
    {
        var tb = new SelectableTextBlock { FontSize = size, TextWrapping = TextWrapping.Wrap };
        var inl = new InlineCollection();
        foreach (Match m in Regex.Matches(s, @"\*\*(.+?)\*\*|`(.+?)`|[^*`]+|[*`]"))
        {
            if (m.Groups[1].Success) AddRuns(inl, m.Groups[1].Value, filter, r => r.FontWeight = FontWeight.SemiBold);
            else if (m.Groups[2].Success) AddRuns(inl, m.Groups[2].Value, filter, r => { r.FontFamily = Ui.Mono; r.Background = CodeBg; });
            else AddRuns(inl, m.Value, filter, null);
        }
        tb.Inlines = inl;
        return tb;
    }

    static readonly IBrush Hit = new SolidColorBrush(Color.FromArgb(120, 255, 210, 60));

    static void AddRuns(InlineCollection inl, string text, string filter, Action<Run>? style)
    {
        if (filter.Length < 2) { var r = new Run(text); style?.Invoke(r); inl.Add(r); return; }
        int pos = 0;
        while (pos < text.Length)
        {
            int i = text.IndexOf(filter, pos, StringComparison.OrdinalIgnoreCase);
            if (i < 0) { var r = new Run(text[pos..]); style?.Invoke(r); inl.Add(r); break; }
            if (i > pos) { var r = new Run(text[pos..i]); style?.Invoke(r); inl.Add(r); }
            var h = new Run(text.Substring(i, filter.Length)) { Background = Hit }; style?.Invoke(h); inl.Add(h);
            pos = i + filter.Length;
        }
    }

    static Control Table(List<string> rows, string filter)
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
                var cell = Rich(data[r][c], 13, filter);
                if (r == 0) cell.FontWeight = FontWeight.SemiBold;
                var b = new Border { Child = cell, Padding = new Thickness(8, 4), BorderThickness = new Thickness(0, 0, 0, 1), BorderBrush = CodeBg, MaxWidth = c == cols - 1 ? double.PositiveInfinity : 340 };
                Grid.SetRow(b, r); Grid.SetColumn(b, c); g.Children.Add(b);
            }
        }
        return g;
    }
}
