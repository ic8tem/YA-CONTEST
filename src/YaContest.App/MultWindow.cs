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

    static string ModeCol(Mode m) => m switch { Mode.CW => "CW", Mode.SSB or Mode.FM or Mode.AM => "SSB", _ => "DIG" };

    public void Fill()
    {
        _body.Children.Clear();
        var s = _w.Session;
        if (s == null) { _body.Children.Add(Ui.Text("Nessun contest aperto", 13)); return; }
        if (s.Def.Mults.Count == 0) { _body.Children.Add(Ui.Text("Questo contest non ha moltiplicatori.", 13)); return; }
        var bands = s.Def.Bands.Count > 0 ? s.Def.Bands.ToList() : s.Log.Select(q => q.Band).Distinct().ToList();
        static string DefMode(string x) => x.ToUpperInvariant() switch { "CW" => "CW", "SSB" or "PH" or "FM" or "AM" => "SSB", _ => "DIG" };
        var modes = (s.Def.Modes.Count > 0 ? s.Def.Modes.Select(DefMode) : s.Log.Select(q => ModeCol(q.Mode))).Distinct()
            .OrderBy(m => m == "CW" ? 0 : m == "SSB" ? 1 : 2).ToList();
        // tipo → valore → bande e modi in cui è stato collegato
        var table = new Dictionary<string, (string Label, Dictionary<string, (HashSet<string> B, HashSet<string> M)> Vals)>();
        foreach (var q in s.Log.Where(q => !q.IsDupe && q.Points >= 0))
            foreach (var (id, label, v) in s.Engine.MultValuesOf(q))
            {
                if (!table.TryGetValue(id, out var t)) table[id] = t = (label, new Dictionary<string, (HashSet<string>, HashSet<string>)>(StringComparer.OrdinalIgnoreCase));
                if (!t.Vals.TryGetValue(v, out var bm)) t.Vals[v] = bm = (new HashSet<string>(), new HashSet<string>());
                bm.B.Add(q.Band); bm.M.Add(ModeCol(q.Mode));
            }
        var f = (_filter.Text ?? "").Trim();
        var ok = new SolidColorBrush(Color.Parse("#4CC38A"));
        foreach (var rule in s.Def.Mults.GroupBy(m => m.Id).Select(g => g.First()))
        {
            var label = rule.Label.Length > 0 ? rule.Label : rule.Id;
            if (!table.TryGetValue(rule.Id, out var t) || t.Vals.Count == 0)
            {
                _body.Children.Add(Ui.Text($"{label}: nessuno ancora", 13, true, "YaMult"));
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
            int row = 1;
            foreach (var (v, bm) in vals)
            {
                Cell(row, 0, v);
                for (int i = 0; i < bands.Count; i++) Cell(row, 1 + i, bm.B.Contains(bands[i]) ? "✓" : "·", false, bm.B.Contains(bands[i]) ? ok : null);
                for (int i = 0; i < modes.Count; i++) Cell(row, 2 + bands.Count + i, bm.M.Contains(modes[i]) ? "✓" : "·", false, bm.M.Contains(modes[i]) ? ok : null);
                row++;
            }
            // totali per colonna
            Cell(row, 0, "Totale", true);
            for (int i = 0; i < bands.Count; i++) Cell(row, 1 + i, t.Vals.Count(kv => kv.Value.B.Contains(bands[i])).ToString(), true);
            for (int i = 0; i < modes.Count; i++) Cell(row, 2 + bands.Count + i, t.Vals.Count(kv => kv.Value.M.Contains(modes[i])).ToString(), true);
            _body.Children.Add(g);
            _ = cols;
        }
    }
}
