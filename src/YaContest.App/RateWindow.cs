// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>
/// Finestra «Andamento del rate» (Visualizza, Ctrl+R): rate attuali e migliori, QSO per ora UTC divisi per banda,
/// modo o run / S&amp;P, curva dei cumulati (QSO, punti o punteggio) con un log precedente a confronto, tabelle per
/// banda, per modo e per operatore, proiezione a fine contest e obiettivo. Si aggiorna da sola dopo ogni QSO. I conti stanno in
/// <see cref="RateStats"/> (Core).
/// </summary>
public sealed class RateWindow : Window
{
    readonly MainWindow _w;
    readonly RateChart _chart = new();
    readonly WrapPanel _tiles = new() { Margin = new Thickness(0, 0, 0, 6) };
    readonly Grid _bandTable = new(), _modeTable = new(), _opTable = new();
    readonly StackPanel _opBox = new() { Spacing = 4, Margin = new Thickness(0, 10, 0, 0), IsVisible = false };
    readonly TextBlock _opNote = Ui.Text("", 11, false, "YaMuted");
    OperatorStats? _opShown;
    readonly TextBlock _proj = Ui.Text("", 12, false, "YaText");
    readonly TextBlock _target = Ui.Text("", 12, true, "YaText");
    readonly TextBox _targetBox = new() { Watermark = "es. 1500", Width = 110 };
    readonly ComboBox _targetKind = new() { ItemsSource = new[] { "QSO", "punti (punteggio)" }, SelectedIndex = 0, Width = 160 };
    readonly ComboBox _split = new() { ItemsSource = new[] { "per banda", "per modo", "run / S&P" }, SelectedIndex = 0, Width = 130 };
    readonly ComboBox _cum = new() { ItemsSource = new[] { "QSO", "punti dei QSO", "punteggio" }, SelectedIndex = 0, Width = 140 };
    readonly ComboBox _prevPick = new() { Width = 260, PlaceholderText = "nessuno" };
    readonly TextBlock _prevInfo = Ui.Text("", 11, false, "YaMuted");
    readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromSeconds(30) };

    // log precedente a confronto
    string? _prevPath;
    List<(int Index, int CumQsos, long CumPoints)>? _prev;

    // punteggio alla fine di ogni ora: il calcolo completo si rifà solo se il log è stato ricalcolato da capo
    readonly Dictionary<DateTime, long> _scoreCache = new();
    long _scoreGen = -1;
    int _scoreCount = -1;
    ScoringEngine? _shadow;
    List<Qso>? _shadowLog;

    public RateWindow(MainWindow w)
    {
        _w = w;
        Title = "Andamento del rate";
        Width = 1100; Height = 860; MinWidth = 760; MinHeight = 560;
        this.Res(BackgroundProperty, "YaPanel");

        var bar = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
        void Add(Control c) { c.Margin = new Thickness(0, 0, 10, 4); c.VerticalAlignment = VerticalAlignment.Center; bar.Children.Add(c); }
        Add(Ui.Text("Barre", 12, false, "YaMuted")); Add(_split);
        Add(Ui.Text("Cumulato", 12, false, "YaMuted")); Add(_cum);
        Add(Ui.Text("Confronta con", 12, false, "YaMuted")); Add(_prevPick);
        var other = new Button { Content = "Altro file…" };
        other.Click += async (_, _) => await PickPrevFile();
        Add(other);
        var none = new Button { Content = "Togli" };
        none.Click += (_, _) => { _prevPick.SelectedIndex = -1; SetPrev(null); };
        Add(none);
        _split.SelectionChanged += (_, _) => Fill();
        _cum.SelectionChanged += (_, _) => Fill();
        _prevPick.SelectionChanged += (_, _) => { if (_prevPick.SelectedItem is PrevItem p) SetPrev(p.Path); };

        var tgt = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 4, 0, 0) };
        tgt.Children.Add(Ui.Text("Obiettivo", 12, false, "YaMuted"));
        tgt.Children.Add(_targetBox); tgt.Children.Add(_targetKind);
        _targetBox.TextChanged += (_, _) => Fill();
        _targetKind.SelectionChanged += (_, _) => Fill();
        _targetBox.Text = _w.Settings.RateTarget > 0 ? _w.Settings.RateTarget.ToString(CultureInfo.InvariantCulture) : "";
        _targetKind.SelectedIndex = _w.Settings.RateTargetIsScore ? 1 : 0;
        foreach (var t in new[] { _proj, _target }) t.TextWrapping = TextWrapping.Wrap;

        var tables = new Grid { ColumnDefinitions = new ColumnDefinitions("*,24,*"), Margin = new Thickness(0, 8, 0, 0) };
        var bt = new StackPanel { Spacing = 4 }; bt.Children.Add(Ui.Text("Per banda", 13, true, "YaText")); bt.Children.Add(_bandTable);
        var mt = new StackPanel { Spacing = 4 }; mt.Children.Add(Ui.Text("Per modo", 13, true, "YaText")); mt.Children.Add(_modeTable);
        Grid.SetColumn(mt, 2);
        tables.Children.Add(bt); tables.Children.Add(mt);

        var byOp = new CheckBox { Content = "Per operatore (anche nel riepilogo del punteggio)", IsChecked = _w.Settings.OperatorTable };
        byOp.IsCheckedChanged += (_, _) => { _w.Settings.OperatorTable = byOp.IsChecked == true; _w.Settings.Save(); FillOperators(); };
        _opNote.TextWrapping = TextWrapping.Wrap;
        _opBox.Children.Add(byOp); _opBox.Children.Add(_opTable); _opBox.Children.Add(_opNote);

        var projBox = new StackPanel { Spacing = 4, Margin = new Thickness(0, 10, 0, 0) };
        projBox.Children.Add(Ui.Text("Proiezione a fine contest", 13, true, "YaText"));
        projBox.Children.Add(_proj); projBox.Children.Add(tgt); projBox.Children.Add(_target);

        _chart.Height = 400;
        var body = new StackPanel { Margin = new Thickness(12, 10, 12, 12) };
        body.Children.Add(_tiles); body.Children.Add(bar); body.Children.Add(_chart); body.Children.Add(_prevInfo);
        body.Children.Add(tables); body.Children.Add(_opBox); body.Children.Add(projBox);
        Content = new ScrollViewer { Content = body };

        FillPrevList();
        // il rate «ultimi N minuti» cambia anche senza QSO nuovi
        _tick.Tick += (_, _) => Fill();
        _tick.Start();
        Closing += (_, _) => SaveTarget();   // prima dell'ultimo salvataggio della finestra principale
        Closed += (_, _) => _tick.Stop();
        Fill();
    }

    sealed record PrevItem(string Path, string Label) { public override string ToString() => Label; }

    /// <summary>Log della cartella dei log (prima quelli dello stesso contest), escluso quello aperto.</summary>
    void FillPrevList()
    {
        var s = _w.Session;
        var items = new List<PrevItem>();
        try
        {
            if (Directory.Exists(Settings.LogDir) && s != null)
                items = Directory.GetFiles(Settings.LogDir, "*.yalog")
                    .Where(f => !Path.GetFullPath(f).Equals(Path.GetFullPath(s.FilePath), StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(f => Path.GetFileName(f).StartsWith(s.Def.Id + "_", StringComparison.OrdinalIgnoreCase))
                    .ThenByDescending(File.GetLastWriteTimeUtc)
                    .Select(f => new PrevItem(f, Path.GetFileNameWithoutExtension(f))).ToList();
        }
        catch (Exception ex) { Diagnostics.Write("Rate", ex); }
        _prevPick.ItemsSource = items;
    }

    async Task PickPrevFile()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Log precedente dello stesso contest",
            FileTypeFilter = new[] { new FilePickerFileType(Lang.T("Log YA-CONTEST")) { Patterns = new[] { "*.yalog" } } },
            SuggestedStartLocation = await StorageProvider.TryGetFolderFromPathAsync(Settings.LogDir),
        });
        if (files.Count > 0 && files[0].TryGetLocalPath() is { } p) SetPrev(p);
    }

    /// <summary>Carica un log precedente (stesso regolamento del contest aperto) e ne prende i cumulati per ora trascorsa.</summary>
    void SetPrev(string? path)
    {
        _prevPath = path; _prev = null;
        var s = _w.Session;
        if (path != null && s != null)
        {
            try
            {
                var old = new ContestSession(s.Def, s.Me, _w.Cty, path);
                _prev = RateStats.CumulativeByElapsedHour(old.Log, null, s.Def.Rules?.Timing?.DurationHours);
                if (_prev.Count == 0) _prev = null;
            }
            catch (Exception ex) { Diagnostics.Write("Rate", ex); _prev = null; }
        }
        Fill();
    }

    void SaveTarget()
    {
        _w.Settings.RateTarget = ParseTarget() ?? 0;
        _w.Settings.RateTargetIsScore = _targetKind.SelectedIndex == 1;
        _w.Settings.Save();
    }

    long? ParseTarget()
    {
        var t = (_targetBox.Text ?? "").Replace(".", "").Replace(",", "").Replace(" ", "").Trim();
        return long.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) && v > 0 ? v : null;
    }

    /// <summary>Punteggio del log fino all'istante <paramref name="t"/>, con un motore a parte (il motore della sessione
    /// tiene lo stato del calcolo incrementale e non va toccato) su copie dei QSO.</summary>
    long ScoreAt(ContestSession s, DateTime t, DateTime lastQso)
    {
        if (t > lastQso) return s.Score.Score;
        if (_scoreCache.TryGetValue(t, out var v)) return v;
        _shadow ??= s.Engine.Twin();   // con le stesse regole: ore contate, fine della gara, operatori
        _shadowLog ??= s.Mine.Select(Clone).OrderBy(q => q.TimeUtc).ToList();
        v = _shadow.Score(_shadowLog.Where(q => q.TimeUtc < t).ToList(), s.Qtcs.Where(x => x.TimeUtc < t)).Score;
        _scoreCache[t] = v;
        return v;
    }

    static Qso Clone(Qso q) => new()
    {
        Id = q.Id, TimeUtc = q.TimeUtc, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, Call = q.Call, SentRst = q.SentRst, SentExch = q.SentExch,
        RcvdRst = q.RcvdRst, RcvdExch = q.RcvdExch.ToArray(), RcvdAs = q.RcvdAs, MyRefs = q.MyRefs, SentNr = q.SentNr, Operator = q.Operator, Radio = q.Radio, IsRun = q.IsRun,
        Comment = q.Comment, Station = q.Station,
    };

    static string F(double v) => v.ToString("N0", Lang.Culture);
    static string F(long v) => v.ToString("N0", Lang.Culture);

    Border Tile(string label, string value, string sub)
    {
        var sp = new StackPanel { Spacing = 1 };
        sp.Children.Add(Ui.Text(label, 11, false, "YaMuted"));
        sp.Children.Add(Ui.Text(value, 22, true, "YaText", true));
        if (sub.Length > 0) sp.Children.Add(Ui.Text(sub, 10, false, "YaMuted"));
        var b = new Border { Child = sp, Padding = new Thickness(10, 6), Margin = new Thickness(0, 0, 8, 6), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), MinWidth = 120 };
        b.Res(Border.BackgroundProperty, "YaCard").Res(Border.BorderBrushProperty, "YaBorder");
        return b;
    }

    static void Table(Grid g, string first, IReadOnlyList<GroupStats> rows)
    {
        g.Children.Clear();
        g.ColumnDefinitions = new ColumnDefinitions("Auto,*,*,*,*,*");
        g.RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", rows.Count + 2)));
        void Cell(int r, int c, string t, bool head = false)
        {
            var tb = Ui.Text(t, 12, head, head ? "YaMuted" : "YaText", !head);
            tb.Margin = new Thickness(0, 1, 12, 1);
            tb.HorizontalAlignment = c == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            Grid.SetRow(tb, r); Grid.SetColumn(tb, c); g.Children.Add(tb);
        }
        string[] h = { first, "QSO", "Punti", "Molt.", "Quota", "Ultima ora" };
        for (int i = 0; i < h.Length; i++) Cell(0, i, h[i], true);
        int row = 1;
        foreach (var x in rows)
        {
            Cell(row, 0, x.Key); Cell(row, 1, F(x.Qsos)); Cell(row, 2, F(x.Points)); Cell(row, 3, F(x.Mults));
            Cell(row, 4, $"{x.SharePct:0.0} %"); Cell(row, 5, $"{x.LastHour}/h");
            row++;
        }
        Cell(row, 0, "Tot.", true); Cell(row, 1, F(rows.Sum(x => x.Qsos)), true); Cell(row, 2, F(rows.Sum(x => x.Points)), true);
        Cell(row, 3, F(rows.Sum(x => x.Mults)), true); Cell(row, 4, rows.Count > 0 ? "100 %" : "", true); Cell(row, 5, $"{rows.Sum(x => x.LastHour)}/h", true);
    }

    /// <summary>Tabella per operatore, coi QSO di tutte le postazioni; con un operatore solo non compare.</summary>
    void FillOperators()
    {
        OperatorStats? st = null;
        try { if (_w.Session is { } s && _w.Services is { } sv) st = sv.OperatorsOf(s); }
        catch (Exception ex) { Diagnostics.Write("Rate per operatore", ex); }
        _opBox.IsVisible = st?.Any == true;
        bool on = _opBox.IsVisible && _w.Settings.OperatorTable;
        _opTable.IsVisible = _opNote.IsVisible = on;
        if (!on) return;
        _opNote.Text = string.Join("\n", st!.Notes(_w.Session!.Score, _w.Session.Engine.Group != null).Prepend(st.HoursNote));
        if (ReferenceEquals(st, _opShown)) return;   // log uguale: niente da ridisegnare
        _opShown = st;
        _opTable.Children.Clear();
        _opTable.ColumnDefinitions = new ColumnDefinitions("Auto,*,*,*,*,*,*");
        _opTable.RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", st.Rows.Count + 2)));
        void Line(int r, bool head, params string[] cells)
        {
            for (int c = 0; c < cells.Length; c++)
            {
                var tb = Ui.Text(cells[c], 12, head, head ? "YaMuted" : "YaText", !head);
                tb.Margin = new Thickness(0, 1, 12, 1);
                tb.HorizontalAlignment = c == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                Grid.SetRow(tb, r); Grid.SetColumn(tb, c); _opTable.Children.Add(tb);
            }
        }
        void Row(int r, bool head, string name, OperatorRow x) =>
            Line(r, head, name, F(x.Qsos), F(x.Points), F(x.Mults), TimeReport.Hm(x.OnMinutes), OperatorStats.Rate(x.Best60Min), OperatorStats.Rate(x.Best10Min));
        Line(0, true, OperatorStats.Heads.ToArray());
        for (int i = 0; i < st.Rows.Count; i++) Row(i + 1, false, st.Rows[i].Name, st.Rows[i]);
        Row(st.Rows.Count + 1, true, "Tot.", st.Total);
    }

    /// <summary>Ricalcola e ridisegna (dopo ogni QSO, al cambio delle scelte e ogni 30 secondi).</summary>
    public void Fill()
    {
        var s = _w.Session;
        if (s == null) { _opBox.IsVisible = false; _tiles.Children.Clear(); _tiles.Children.Add(Ui.Text("Nessun contest aperto", 13)); return; }
        var now = DateTime.UtcNow;
        var dur = s.Def.Rules?.Timing?.DurationHours;
        if (s.Score.Generation != _scoreGen || s.Log.Count < _scoreCount) { _scoreCache.Clear(); _shadowLog = null; _shadow = null; }
        else if (s.Log.Count != _scoreCount) _shadowLog = null;   // QSO aggiunti in coda: le ore già chiuse restano valide
        _scoreGen = s.Score.Generation; _scoreCount = s.Log.Count;
        bool wantScore = _cum.SelectedIndex == 2;
        var mine = s.Mine;   // in un gruppo, solo chi opera adesso
        var lastQso = mine.Count > 0 ? mine.Max(q => q.TimeUtc) : now;
        var bandOrder = s.Def.Bands.Count > 0 ? s.Def.Bands.Concat(Band.All.Select(b => b.Name)).ToList() : null;
        var st = RateStats.Compute(mine, now, null, dur, s.Score.Score, wantScore ? t => ScoreAt(s, t, lastQso) : null, bandOrder);

        _tiles.Children.Clear();
        string When(RateValue r) => r.ToUtc is { } t && r.Qsos > 0 ? $"{r.Qsos} QSO, fino alle {t:HH:mm} del {t:dd/MM}" : "";
        _tiles.Children.Add(Tile("Ultimi 10 QSO", $"{F(st.Last10Qsos.PerHour)}/h", ""));
        _tiles.Children.Add(Tile("Ultimi 100 QSO", $"{F(st.Last100Qsos.PerHour)}/h", ""));
        _tiles.Children.Add(Tile("Ultimi 60 minuti", $"{F(st.Last60Min.PerHour)}/h", $"{st.Last60Min.Qsos} QSO"));
        _tiles.Children.Add(Tile("Ultimi 10 minuti", $"{F(st.Last10Min.PerHour)}/h", $"{st.Last10Min.Qsos} QSO"));
        _tiles.Children.Add(Tile("Migliori 60 minuti", $"{F(st.Best60Min.PerHour)}/h", When(st.Best60Min)));
        _tiles.Children.Add(Tile("Migliori 10 minuti", $"{F(st.Best10Min.PerHour)}/h", When(st.Best10Min)));

        Table(_bandTable, "Banda", st.ByBand);
        Table(_modeTable, "Modo", st.ByMode);
        FillOperators();

        // proiezione
        var p = st.Projection!;
        var lines = new List<string>
        {
            $"Inizio {p.StartUtc:dd/MM HH:mm} UTC (ora del primo QSO)" + (p.EndUtc is { } e ? $" · fine {e:dd/MM HH:mm} UTC ({dur:0.##} h dal regolamento)" : " · durata del contest non indicata nel regolamento"),
            $"Rate medio {p.AverageRate:0.0}/h in {p.ElapsedHours:0.0} h · rate degli ultimi 60 minuti {p.CurrentRate:0}/h",
        };
        if (p.HoursLeft is double left)
        {
            if (left <= 0) lines.Add("Il contest è finito.");
            else
            {
                lines.Add($"Mancano {(int)left} h {(int)Math.Round((left - (int)left) * 60)} min. Al rate attuale: {F(p.QsosAtEnd ?? 0)} QSO" +
                          (p.ScoreAtEnd is long sc ? $", punteggio circa {F(sc)} (con i moltiplicatori di adesso, che in realtà crescono ancora)" : "") +
                          $"; al rate medio: {F(p.QsosAtEndAverage ?? 0)} QSO.");
            }
        }
        _proj.Text = string.Join("\n", lines);
        var tg = ParseTarget();
        if (tg is long target)
        {
            var r = RateStats.Target(_targetKind.SelectedIndex == 1, target, st.TotalQsos, s.Score.Score, p.HoursLeft);
            string what = r.IsScore ? "punti" : "QSO";
            if (r.Reached) _target.Text = $"✓ Obiettivo raggiunto: {F(r.Current)} {what} su {F(r.Target)}.";
            else
            {
                var need = r.IsScore && r.NeededQsos is double nq ? $" (circa {F(nq)} QSO con i punti per QSO di adesso)" : "";
                var rate = r.NeededRate is double nr ? $" Serve un rate di {nr:0}/h fino alla fine" + (p.CurrentRate > 0 ? $" ({(nr <= p.CurrentRate ? "ci sei" : $"{nr - p.CurrentRate:0}/h in più di adesso")})." : ".")
                    : p.HoursLeft is 0 ? " Il contest è finito." : " Per il rate necessario serve la durata del contest nel regolamento.";
                _target.Text = $"Mancano {F(r.Missing)} {what}{need}.{rate}";
            }
        }
        else _target.Text = "";

        // grafico
        _chart.Split = _split.SelectedIndex;
        _chart.CumKind = _cum.SelectedIndex;
        _chart.Stats = st;
        _chart.DurationHours = dur;
        _chart.Prev = _cum.SelectedIndex == 2 ? null : _prev;
        _chart.PrevLabel = _prevPath != null ? Path.GetFileNameWithoutExtension(_prevPath) : "";
        _prevInfo.Text = _prevPath == null ? "" : _prev == null ? "Log precedente vuoto o non leggibile."
            : _cum.SelectedIndex == 2 ? "Il confronto col log precedente si vede con il cumulato dei QSO o dei punti."
            : $"Tratteggio: {Path.GetFileNameWithoutExtension(_prevPath)}, allineato per ore dall'inizio ({F(_prev[^1].CumQsos)} QSO in tutto).";
        _chart.InvalidateVisual();
    }
}

/// <summary>
/// Grafico del rate: sopra le barre dei QSO per ora UTC (impilate per banda, modo o run / S&amp;P), sotto la curva dei
/// cumulati con la proiezione e l'eventuale log precedente. Due grafici con lo stesso asse del tempo invece di un
/// asse doppio. Passando col mouse si leggono i numeri dell'ora.
/// </summary>
public sealed class RateChart : Control
{
    public RateStats? Stats { get; set; }
    public int Split { get; set; }      // 0 banda, 1 modo, 2 run / S&P
    public int CumKind { get; set; }    // 0 QSO, 1 punti, 2 punteggio
    public double? DurationHours { get; set; }
    public List<(int Index, int CumQsos, long CumPoints)>? Prev { get; set; }
    public string PrevLabel { get; set; } = "";
    int _hover = -1;

    // tavolozza categoriale a 8 posizioni, controllata per i daltonici (ordine fisso, chiaro / scuro)
    static readonly string[] Light = { "#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17", "#6a4ce2", "#ec4647" };
    static readonly string[] Dark = { "#338ced", "#e76624", "#00a888", "#d28e05", "#e24d8b", "#0aac23", "#9887ef", "#eb6263" };

    public RateChart()
    {
        ClipToBounds = true;   // al cambio di tema Themes.Apply ridisegna tutte le finestre aperte
    }

    static IBrush Slot(int i) => new SolidColorBrush(Color.Parse((Themes.Current.IsDark ? Dark : Light)[i]));

    /// <summary>Serie delle barre: chiave, nome, colore. Il colore segue la serie (banda/modo), non la sua posizione in classifica.</summary>
    List<(string Key, string Label, IBrush Brush)> Series(RateStats st)
    {
        var res = new List<(string, string, IBrush)>();
        if (Split == 2) { res.Add(("RUN", "Run", Slot(0))); res.Add(("SP", "S&P", Slot(1))); return res; }
        var keys = Split == 0 ? st.ByBand.Select(b => b.Key).ToList() : st.ByMode.Select(m => m.Key).ToList();
        // al massimo 8 colori: oltre, le ultime finiscono in «altre»
        int colored = keys.Count <= 8 ? keys.Count : 7;
        for (int i = 0; i < colored; i++) res.Add((keys[i], Split == 0 ? keys[i] + (int.TryParse(keys[i], out _) ? " m" : "") : keys[i], Slot(i)));
        if (keys.Count > colored) res.Add(("*", Split == 0 ? "altre bande" : "altri modi", Themes.Brush("YaMuted")));
        return res;
    }

    int Count(HourBucket h, string key)
    {
        if (Split == 2) return key == "RUN" ? h.Run : h.SearchPounce;
        var d = Split == 0 ? h.ByBand : h.ByMode;
        if (key != "*") return d.GetValueOrDefault(key);
        var named = Series(Stats!).Select(s => s.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return d.Where(kv => !named.Contains(kv.Key)).Sum(kv => kv.Value);
    }

    /// <summary>Massimo «tondo» dell'asse, divisibile in quattro tacche.</summary>
    static double Nice(double max, bool fine = false)
    {
        if (max <= 0) return 1;
        double mag = Math.Pow(10, Math.Floor(Math.Log10(max)));
        foreach (var m in fine ? new[] { 1, 1.2, 1.6, 2, 2.4, 3, 4, 5, 6, 8, 10 } : new[] { 1, 2, 2.5, 5, 10 }) if (m * mag >= max) return m * mag;
        return 10 * mag;
    }

    FormattedText T(string s, double size, IBrush b, bool bold = false) =>
        new(Lang.T(s), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(Ui.Sans, FontStyle.Normal, bold ? FontWeight.SemiBold : FontWeight.Normal), size, b);

    // geometria dell'ultimo disegno, per il mouse
    double _x0, _slot;
    int _n;

    public override void Render(DrawingContext ctx)
    {
        var st = Stats;
        var w = Bounds.Width; var h = Bounds.Height;
        var text = Themes.Brush("YaText"); var muted = Themes.Brush("YaMuted"); var border = Themes.Brush("YaBorder");
        var surface = Themes.Brush("YaPanel");
        ctx.FillRectangle(surface, new Rect(0, 0, w, h));
        if (st == null || st.Hours.Count == 0)
        {
            ctx.DrawText(T("Nessun QSO ancora: il grafico parte col primo collegamento.", 13, muted), new Point(16, 16));
            return;
        }
        var series = Series(st);
        var hours = st.Hours;
        // asse del tempo: dalla prima ora all'ultima con dati, o alla fine del contest se è nota
        int n = hours.Count;
        if (DurationHours is double dur && dur > 0) n = Math.Max(n, hours[0].Index < 0 ? n : (int)Math.Ceiling(dur) - hours[0].Index);
        if (Prev != null) n = Math.Max(n, Prev.Count - Math.Max(0, hours[0].Index));
        n = Math.Max(n, 1);
        _n = n;

        // titolo e legenda in alto
        var title = T("QSO per ora (UTC)", 11, muted, true);
        ctx.DrawText(title, new Point(48, 4));
        double lx = 48 + title.Width + 24, ly = 4;
        foreach (var s in series)
        {
            var ft = T(s.Label, 11, text);
            ctx.DrawRectangle(s.Brush, null, new Rect(lx, ly + 3, 10, 10), 2, 2);
            ctx.DrawText(ft, new Point(lx + 14, ly));
            lx += 14 + ft.Width + 14;
            if (lx > w - 120) { lx = 48 + title.Width + 24; ly += 16; }
        }
        double top = ly + 26;
        const double left = 48, right = 14, gap = 34, bottomAxis = 30;
        double plotW = w - left - right;
        double avail = h - top - bottomAxis - gap;
        double barsH = avail * 0.58, cumH = avail - barsH;
        double barsTop = top, barsBottom = top + barsH;
        double cumTop = barsBottom + gap, cumBottom = cumTop + cumH;
        double slot = plotW / n;
        _x0 = left; _slot = slot;

        // ---- barre per ora
        int maxH = hours.Max(x => x.Qsos);
        double yMax = Nice(Math.Max(maxH, 4), fine: true);
        var gridPen = new Pen(border, 1);
        for (int i = 0; i <= 4; i++)
        {
            double v = yMax * i / 4, y = barsBottom - barsH * i / 4;
            ctx.DrawLine(gridPen, new Point(left, y), new Point(left + plotW, y));
            var ft = T(v.ToString("#,0.#", Lang.Culture), 10, muted);
            ctx.DrawText(ft, new Point(left - 6 - ft.Width, y - ft.Height / 2));
        }
        if (_hover >= 0 && _hover < n) ctx.FillRectangle(Themes.Brush("YaAccentSoft"), new Rect(left + _hover * slot, barsTop, slot, cumBottom - barsTop));
        double bw = Math.Max(2, slot * 0.72);
        for (int i = 0; i < hours.Count; i++)
        {
            var hb = hours[i];
            double x = left + i * slot + (slot - bw) / 2, y = barsBottom;
            var segs = series.Select(s => (s.Brush, c: Count(hb, s.Key))).Where(z => z.c > 0).ToList();
            for (int k = 0; k < segs.Count; k++)
            {
                double sh = barsH * segs[k].c / yMax;
                double gapPx = segs.Count > 1 && k < segs.Count - 1 ? 2 : 0;   // 2 px del fondo tra i segmenti
                var r = new Rect(x, y - sh, bw, Math.Max(1, sh - gapPx));
                if (k == segs.Count - 1) ctx.DrawRectangle(segs[k].Brush, null, r, Math.Min(3, bw / 3), Math.Min(3, bw / 3));
                else ctx.FillRectangle(segs[k].Brush, r);
                y -= sh;
            }
        }
        ctx.DrawLine(new Pen(muted, 1), new Point(left, barsBottom), new Point(left + plotW, barsBottom));

        // ---- cumulati
        long CumOf(HourBucket b) => CumKind switch { 1 => b.CumPoints, 2 => b.CumScore ?? 0, _ => b.CumQsos };
        long cumMax = hours.Max(CumOf);
        // proiezione: dall'ultima ora con dati alla fine del contest, al rate degli ultimi 60 minuti
        double? projEnd = null;
        var pr = st.Projection;
        if (pr?.HoursLeft is > 0 && pr.QsosAtEnd is int qe && n > hours.Count - 1)
            projEnd = CumKind switch { 0 => qe, 1 => st.TotalQsos > 0 ? (double)st.TotalPoints * qe / st.TotalQsos : 0, _ => pr.ScoreAtEnd ?? 0 };
        double cMax = Nice(fine: true, max: Math.Max(Math.Max(cumMax, projEnd ?? 0), Prev == null ? 0 : Prev.Max(p => CumKind == 1 ? p.CumPoints : p.CumQsos)));
        cMax = Math.Max(cMax, 10);
        for (int i = 0; i <= 4; i++)
        {
            double v = cMax * i / 4, y = cumBottom - cumH * i / 4;
            ctx.DrawLine(gridPen, new Point(left, y), new Point(left + plotW, y));
            var ft = T(Short(v), 10, muted);
            ctx.DrawText(ft, new Point(left - 6 - ft.Width, y - ft.Height / 2));
        }
        string cumTitle = CumKind switch { 1 => "Punti dei QSO, cumulati", 2 => "Punteggio, cumulato", _ => "QSO cumulati" };
        ctx.DrawText(T(cumTitle, 11, muted, true), new Point(left, cumTop - 16));
        double Y(double v) => cumBottom - cumH * Math.Min(1, v / cMax);
        double Xend(int i) => left + (i + 1) * slot;   // il cumulato vale alla fine dell'ora
        // log precedente: tratteggio, allineato per ore dall'inizio del contest
        if (Prev != null)
        {
            var pen = new Pen(muted, 2, new DashStyle(new double[] { 3, 2 }, 0));
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(new Point(left, Y(0)), false);
                foreach (var p in Prev) if (p.Index < n) c.LineTo(new Point(Xend(p.Index), Y(CumKind == 1 ? p.CumPoints : p.CumQsos)));
            }
            ctx.DrawGeometry(null, pen, g);
        }
        var accent = Themes.Brush("YaAccent");
        {
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(new Point(left, Y(0)), false);
                for (int i = 0; i < hours.Count; i++) c.LineTo(new Point(Xend(i), Y(CumOf(hours[i]))));
            }
            ctx.DrawGeometry(null, new Pen(accent, 2), g);
            if (projEnd is double pe)
            {
                var a = new Point(Xend(hours.Count - 1), Y(CumOf(hours[^1])));
                ctx.DrawLine(new Pen(accent, 1.5, new DashStyle(new double[] { 1, 2 }, 0)), a, new Point(left + n * slot, Y(pe)));
                var ft = T($"{Short(pe)} a fine gara", 10, text);
                ctx.DrawText(ft, new Point(Math.Min(left + n * slot - ft.Width, left + plotW - ft.Width), Y(pe) - ft.Height - 2));
            }
            // nome delle linee all'estremità
            var last = new Point(Xend(hours.Count - 1), Y(CumOf(hours[^1])));
            ctx.DrawEllipse(accent, new Pen(surface, 2), last, 4, 4);
            var lt = T("questo log", 10, text);
            ctx.DrawText(lt, new Point(Math.Min(last.X + 6, left + plotW - lt.Width), last.Y - lt.Height - 4));
            if (Prev != null && Prev.Count > 0)
            {
                var pl = Prev.Where(p => p.Index < n).LastOrDefault();
                var pp = new Point(Xend(pl.Index), Y(CumKind == 1 ? pl.CumPoints : pl.CumQsos));
                var ft = T(PrevLabel.Length > 0 ? PrevLabel : "log precedente", 10, muted);
                ctx.DrawText(ft, new Point(Math.Min(pp.X + 6, left + plotW - ft.Width), pp.Y + 2));
            }
        }
        ctx.DrawLine(new Pen(muted, 1), new Point(left, cumBottom), new Point(left + plotW, cumBottom));

        // ---- asse del tempo (ore UTC), etichette diradate
        int every = Math.Max(1, (int)Math.Ceiling(30 / slot));
        foreach (var e in new[] { 1, 2, 3, 4, 6, 12, 24 }) if (e >= every) { every = e; break; }
        var start = hours[0].HourUtc;
        for (int i = 0; i <= n; i++)
        {
            var t = start.AddHours(i);
            if (i % every != 0) continue;
            double x = left + i * slot;
            ctx.DrawLine(new Pen(muted, 1), new Point(x, cumBottom), new Point(x, cumBottom + 4));
            ctx.DrawLine(new Pen(muted, 1), new Point(x, barsBottom), new Point(x, barsBottom + 4));
            var lab = T(t.ToString("HH"), 10, muted);
            ctx.DrawText(lab, new Point(x - lab.Width / 2, cumBottom + 5));
            if (t.Hour == 0 || i == 0)
            {
                var d = T(t.ToString("dd/MM"), 10, text, true);
                ctx.DrawText(d, new Point(x - d.Width / 2, cumBottom + 17));
            }
        }

        // ---- riquadro col dettaglio dell'ora sotto il mouse
        if (_hover >= 0 && _hover < n) DrawTip(ctx, st, series, _hover, w, h, top);
    }

    void DrawTip(DrawingContext ctx, RateStats st, List<(string Key, string Label, IBrush Brush)> series, int i, double w, double h, double top)
    {
        var start = st.Hours[0].HourUtc.AddHours(i);
        var lines = new List<(string Text, IBrush? Mark, bool Bold)>
        {
            ($"{start:dd/MM HH:mm}–{start.AddHours(1):HH:mm} UTC · ora {st.Hours[0].Index + i + 1} del contest", null, true),
        };
        HourBucket? hb = i < st.Hours.Count ? st.Hours[i] : null;
        if (hb != null)
        {
            lines.Add(($"{hb.Qsos} QSO · {F(hb.Points)} punti · {hb.Mults} molt. nuovi", null, false));
            foreach (var s in series)
            {
                int c = Count(hb, s.Key);
                if (c > 0) lines.Add(($"{s.Label}: {c}", s.Brush, false));
            }
            if (Split != 2) lines.Add(($"Run {hb.Run} · S&P {hb.SearchPounce}", null, false));
            lines.Add(($"Cumulati: {F(hb.CumQsos)} QSO · {F(hb.CumPoints)} punti" + (hb.CumScore is long sc ? $" · punteggio {F(sc)}" : ""), null, false));
        }
        else lines.Add(("ora non ancora arrivata", null, false));
        if (Prev != null)
        {
            int idx = (hb?.Index ?? st.Hours[0].Index + i);
            var p = Prev.FirstOrDefault(x => x.Index == idx);
            if (Prev.Any(x => x.Index == idx)) lines.Add(($"Log precedente alla stessa ora: {F(p.CumQsos)} QSO · {F(p.CumPoints)} punti", null, false));
        }
        var fts = lines.Select(l => (ft: T(l.Text, 11, Themes.Brush("YaText"), l.Bold), l.Mark)).ToList();
        double bw = fts.Max(f => f.ft.Width + (f.Mark != null ? 14 : 0)) + 16, bh = fts.Sum(f => f.ft.Height + 2) + 12;
        double x = _x0 + (i + 1) * _slot + 8;
        if (x + bw > w - 4) x = _x0 + i * _slot - bw - 8;
        x = Math.Max(4, x);
        double y = top + 4;
        ctx.DrawRectangle(Themes.Brush("YaCard"), new Pen(Themes.Brush("YaBorder"), 1), new Rect(x, y, bw, bh), 6, 6);
        double yy = y + 6;
        foreach (var (ft, mark) in fts)
        {
            double xx = x + 8;
            if (mark != null) { ctx.DrawRectangle(mark, null, new Rect(xx, yy + 3, 9, 9), 2, 2); xx += 14; }
            ctx.DrawText(ft, new Point(xx, yy));
            yy += ft.Height + 2;
        }
    }

    static string F(double v) => v.ToString("N0", Lang.Culture);
    static string Short(double v) => v >= 1e6 ? (v / 1e6).ToString("0.##", Lang.Culture) + " M"
        : v >= 1e4 ? (v / 1e3).ToString("0.#", Lang.Culture) + " k" : F(v);

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var p = e.GetPosition(this);
        int i = _slot > 0 && p.X >= _x0 ? (int)((p.X - _x0) / _slot) : -1;
        if (i >= _n) i = -1;
        if (i != _hover) { _hover = i; InvalidateVisual(); }
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (_hover != -1) { _hover = -1; InvalidateVisual(); }
    }
}
