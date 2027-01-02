// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Model;

namespace YaContest.App;

/// <summary>
/// Moltiplicatori lavorati, per banda e per modo: una tabella per ogni tipo di moltiplicatore del contest (paese, zona,
/// IOTA, provincia…), con una colonna per banda e una per modo; ✓ dove il moltiplicatore è già stato collegato.
/// </summary>
public sealed class MultWindow : Window
{
    readonly MainWindow _w;
    readonly StackPanel _body = new() { Spacing = 14, Margin = new Thickness(12) };
    readonly TextBox _filter = new() { Watermark = "Cerca (es. DL, 14, EU-031)", Width = 260 };

    public MultWindow(MainWindow w)
    {
        _w = w;
        Title = "Moltiplicatori collegati per banda e per modo";
        Width = 900; Height = 640;
        this.Res(BackgroundProperty, "YaPanel");
        var top = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Margin = new Thickness(12, 10, 12, 0) };
        var refresh = new Button { Content = "Aggiorna" };
        refresh.Click += (_, _) => Fill();
        _filter.TextChanged += (_, _) => Fill();
        top.Children.Add(_filter); top.Children.Add(refresh);
        var dp = new DockPanel();
        DockPanel.SetDock(top, Dock.Top); dp.Children.Add(top);
        dp.Children.Add(new ScrollViewer { Content = _body });
        Content = dp;
        Fill();
    }

    /// <summary>
    /// Riepilogo di un tipo di moltiplicatore: quanti lavorati su quanti possibili e quali mancano, quando l'insieme è noto
    /// (elenchi del contest: province, stati USA, sezioni…; zone CQ/ITU; IOTA per continente dall'elenco ufficiale).
    /// </summary>
    void Summary(ContestSession s, YaContest.Core.Contest.MultRule rule, IEnumerable<string> workedVals,
        IReadOnlyList<string>? bands = null, IReadOnlyDictionary<string, HashSet<string>>? bandsOf = null)
    {
        var worked = new HashSet<string>(workedVals, StringComparer.OrdinalIgnoreCase);
        List<(string Code, string Name)>? all = null; string? iotaField = null;
        if (rule.Source == "cqzone") all = Enumerable.Range(1, 40).Select(n => (n.ToString(), "")).ToList();
        else if (rule.Source == "ituzone") all = Enumerable.Range(1, 90).Select(n => (n.ToString(), "")).ToList();
        else if (rule.Source.StartsWith("rcvd:"))
        {
            var fid = rule.Source[5..];
            var f = s.Def.Rcvd.Values.SelectMany(l => l).FirstOrDefault(x => x.Id == fid);
            if (f?.Kind == "iota") iotaField = fid;
            else if (f?.List is { } ln && _w.Lists.Has(ln))   // senza le sigle doppie (ARRL DX: NL conta come NF)
                all = _w.Lists.Codes(ln).Where(c => f.Same?.ContainsKey(c) != true && (rule.Regex == null || System.Text.RegularExpressions.Regex.IsMatch(c, rule.Regex))).Select(c => (c, _w.Lists.Name(ln, c))).ToList();
            else if (f?.Kind is "state" && UsStateMap.Map != null)
                all = UsStateMap.Map.States.Select(x => (x.Code, x.Name)).ToList();
        }
        if (iotaField != null)
        {
            var db = _w.Services?.IotaDb;
            if (db == null) { _body.Children.Add(Ui.Text("Riepilogo per continente: manca l'elenco IOTA (Impostazioni › Banche dati).", 12, false, "YaMuted")); return; }
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("70,110,110,*") };
            int r = 0;
            void Row(string a, string b, string c, string d, bool head = false)
            {
                grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                var cells = new[] { a, b, c, d };
                for (int i = 0; i < 4; i++) { var tb = Ui.Text(cells[i], 12, head, head ? "YaMuted" : "YaText", !head); tb.Margin = new Thickness(2, 1); Grid.SetRow(tb, r); Grid.SetColumn(tb, i); grid.Children.Add(tb); }
                r++;
            }
            Row("Cont.", "Lavorati", "Gruppi", "% lavorati", true);
            foreach (var cont in new[] { "EU", "AF", "AS", "NA", "OC", "SA", "AN" })
            {
                var groups = db.Groups.Where(gq => gq.Ref.StartsWith(cont + "-")).ToList();
                int w = groups.Count(gq => worked.Contains(gq.Ref));
                Row(cont, w.ToString(), groups.Count.ToString(), groups.Count == 0 ? "" : $"{100.0 * w / groups.Count:0.0} %");
            }
            _body.Children.Add(grid);
            return;
        }
        if (all == null || all.Count == 0) return;
        var missing = all.Where(x => !worked.Contains(x.Code)).ToList();
        _body.Children.Add(Ui.Text($"Lavorati {all.Count - missing.Count} su {all.Count}; mancano {missing.Count}", 12, true, "YaText"));
        if (missing.Count > 0 && missing.Count <= 400) _body.Children.Add(Codes(missing));
        // moltiplicatori per banda (powiat dello SP DX RTTY, province, stati…): lavorati e mancanti banda per banda
        if (bands is { Count: > 1 } && rule.Per.StartsWith("band", StringComparison.OrdinalIgnoreCase))
        {
            var empty = new HashSet<string>();
            foreach (var b in bands)
            {
                var miss = all.Where(x => !(bandsOf != null && bandsOf.TryGetValue(x.Code, out var bs) ? bs : empty).Contains(b)).ToList();
                var head = $"{b} m: lavorati {all.Count - miss.Count} su {all.Count}" + (miss.Count > 0 ? $", mancano {miss.Count}" : ", completi");
                if (miss.Count == 0 || miss.Count > 400) { _body.Children.Add(Ui.Text(head, 12, false, "YaText")); continue; }
                _body.Children.Add(new Expander { Header = head, Content = Codes(miss), HorizontalAlignment = HorizontalAlignment.Stretch });
            }
        }
    }

    static WrapPanel Codes(IEnumerable<(string Code, string Name)> list)
    {
        var wp = new WrapPanel();
        foreach (var (code, name) in list)
        {
            var tb = Ui.Text(code, 12, false, "YaMuted", true); tb.Margin = new Thickness(0, 0, 10, 2);
            if (name.Length > 0) ToolTip.SetTip(tb, name);
            wp.Children.Add(tb);
        }
        return wp;
    }

    /// <summary>Casella con le lettere dei modi (C, S, R, D): piene quelle fatte, tenui al loro posto quelle che mancano.</summary>
    static Control LetterCell(YaContest.Core.Contest.ContestDefinition def, YaContest.Core.Contest.MultRule rule, string band, IEnumerable<(string Band, Mode Mode)> worked)
    {
        var cell = YaContest.Core.Contest.MultLetters.Cell(def, worked.Where(x => x.Band == band).Select(x => x.Mode));
        var sp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(2, 1), Background = Brushes.Transparent };
        foreach (var l in cell)
        {
            var tb = Ui.Text(l.Letter.ToString(), 12, l.Done, l.Done ? "YaMult2" : "YaMuted", true);
            if (!l.Done) tb.Opacity = 0.45;
            sp.Children.Add(tb);
        }
        ToolTip.SetTip(sp, YaContest.Core.Contest.MultLetters.Tip(band, rule, cell));
        return sp;
    }

    static string ModeCol(Mode m) => m switch { Mode.CW => "CW", Mode.SSB or Mode.FM or Mode.AM => "SSB", _ => "DIG" };

    public void Fill()
    {
        _body.Children.Clear();
        var s = _w.Session;
        if (s == null) { _body.Children.Add(Ui.Text("Nessun contest aperto", 13)); return; }
        if (s.Def.Mults.Count == 0) { _body.Children.Add(Ui.Text("Questo contest non ha moltiplicatori.", 13)); return; }
        var bands = s.Def.Bands.Count > 0 ? _w.ShownBands(s.Def.Bands) : s.Log.Select(q => q.Band).Distinct().ToList();
        static string DefMode(string x) => x.ToUpperInvariant() switch { "CW" => "CW", "SSB" or "PH" or "FM" or "AM" => "SSB", _ => "DIG" };
        var modes = (s.Def.Modes.Count > 0 ? s.Def.Modes.Select(DefMode) : s.Log.Select(q => ModeCol(q.Mode))).Distinct()
            .OrderBy(m => m == "CW" ? 0 : m == "SSB" ? 1 : 2).ToList();
        // tipo → valore → bande e modi in cui è stato collegato
        var table = new Dictionary<string, (string Label, Dictionary<string, (HashSet<string> B, HashSet<string> M, HashSet<(string, Mode)> BM)> Vals)>();
        foreach (var q in s.Mine.Where(q => q.Counts && q.Points >= 0))
            foreach (var (id, label, v) in s.Engine.MultValuesOf(q))
            {
                if (!table.TryGetValue(id, out var t)) table[id] = t = (label, new Dictionary<string, (HashSet<string>, HashSet<string>, HashSet<(string, Mode)>)>(StringComparer.OrdinalIgnoreCase));
                if (!t.Vals.TryGetValue(v, out var bm)) t.Vals[v] = bm = (new HashSet<string>(), new HashSet<string>(), new HashSet<(string, Mode)>());
                bm.B.Add(q.Band); bm.M.Add(ModeCol(q.Mode)); bm.BM.Add((q.Band, q.Mode));
            }
        var f = (_filter.Text ?? "").Trim();
        var ok = Themes.Brush("YaMult2");
        foreach (var rule in s.Def.Mults.GroupBy(m => m.Id).Select(g => g.First()))
        {
            var label = rule.Label.Length > 0 ? rule.Label : rule.Id;
            if (!table.TryGetValue(rule.Id, out var t) || t.Vals.Count == 0)
            {
                _body.Children.Add(Ui.Text($"{label}: nessuno ancora", 13, true, "YaMult"));
                Summary(s, rule, Array.Empty<string>(), bands);
                continue;
            }
            var vals = t.Vals.Where(kv => f.Length == 0 || kv.Key.Contains(f, StringComparison.OrdinalIgnoreCase)).OrderBy(kv => int.TryParse(kv.Key, out var n) ? n : int.MaxValue).ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase).ToList();
            _body.Children.Add(Ui.Text($"{label}: {t.Vals.Count} collegati", 13, true, "YaMult"));
            var cols = 1 + bands.Count + modes.Count + 1;
            var g = new Grid { ColumnDefinitions = new ColumnDefinitions("140," + string.Join(",", Enumerable.Repeat("54", bands.Count)) + ",16," + string.Join(",", Enumerable.Repeat("54", modes.Count))) };
            g.RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", vals.Count + 2)));
            void Cell(int r, int c, string text, bool head = false, IBrush? br = null)
            {
                var tb = Ui.Text(text, 12, head, head ? "YaMuted" : "YaText", !head);
                if (br != null) tb.Foreground = br;
                tb.HorizontalAlignment = c == 0 ? HorizontalAlignment.Left : HorizontalAlignment.Center;
                tb.Margin = new Thickness(2, 1);
                Grid.SetRow(tb, r); Grid.SetColumn(tb, c); g.Children.Add(tb);
            }
            Cell(0, 0, label, true);
            for (int i = 0; i < bands.Count; i++) Cell(0, 1 + i, bands[i], true);
            for (int i = 0; i < modes.Count; i++) Cell(0, 2 + bands.Count + i, modes[i], true);
            bool letters = YaContest.Core.Contest.MultLetters.Applies(s.Def, rule);
            int row = 1;
            foreach (var (v, bm) in vals)
            {
                Cell(row, 0, v);
                if (letters) for (int i = 0; i < bands.Count; i++) { var lc = LetterCell(s.Def, rule, bands[i], bm.BM); Grid.SetRow(lc, row); Grid.SetColumn(lc, 1 + i); g.Children.Add(lc); }
                else for (int i = 0; i < bands.Count; i++) Cell(row, 1 + i, bm.B.Contains(bands[i]) ? "✓" : "·", false, bm.B.Contains(bands[i]) ? ok : null);
                for (int i = 0; i < modes.Count; i++) Cell(row, 2 + bands.Count + i, bm.M.Contains(modes[i]) ? "✓" : "·", false, bm.M.Contains(modes[i]) ? ok : null);
                row++;
            }
            // totali per colonna
            Cell(row, 0, "Totale", true);
            for (int i = 0; i < bands.Count; i++) Cell(row, 1 + i, t.Vals.Count(kv => kv.Value.B.Contains(bands[i])).ToString(), true);
            for (int i = 0; i < modes.Count; i++) Cell(row, 2 + bands.Count + i, t.Vals.Count(kv => kv.Value.M.Contains(modes[i])).ToString(), true);
            _body.Children.Add(g);
            Summary(s, rule, t.Vals.Keys, bands, t.Vals.ToDictionary(kv => kv.Key, kv => kv.Value.B, StringComparer.OrdinalIgnoreCase));
            _ = cols;
        }
    }
}
