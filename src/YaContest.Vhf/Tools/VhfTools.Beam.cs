// YA-CONTEST — GPL-3.0-or-later
// Linguetta «Nel fascio»: stazioni dentro il lobo dell'antenna puntata dove dice il rotore (o a mano).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using YaContest.Core.Data;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    readonly ListBox _beamList = new() { Background = Brushes.Transparent };
    TextBlock _beamHead = null!, _beamSquares = null!, _beamDb = null!;
    NumericUpDown _beamAz = null!;
    CheckBox _beamFollow = null!, _beamTodo = null!;
    ComboBox _beamSort = null!;
    DateTime _beamAt;
    bool _beamRendering;
    string _beamSig = "";

    Control BuildBeam()
    {
        // righe fitte, come l'elenco degli sked
        _beamList.Styles.Add(new Style(x => x.OfType<ListBoxItem>())
        {
            Setters = { new Setter(ListBoxItem.PaddingProperty, new Thickness(4, 1)), new Setter(Layoutable.MinHeightProperty, 0.0) },
        });
        _beamHead = T("", Gold); _beamHead.FontWeight = FontWeight.SemiBold;
        _beamAz = new NumericUpDown { Minimum = 0, Maximum = 359, Increment = 5, FormatString = "0", Width = 120, Value = 0 };
        _beamFollow = new CheckBox { Content = "Segui il rotore", IsChecked = true };
        ToolTip.SetTip(_beamFollow, "Azimut dal rotore di YA-CONTEST; togli la spunta per scegliere a mano la direzione");
        _beamTodo = new CheckBox { Content = "Solo da collegare" };
        _beamSort = new ComboBox { ItemsSource = new[] { "per distanza", "per punti" }, SelectedIndex = 1 };
        _beamAz.ValueChanged += (_, _) => { if (!_beamRendering && !(_beamFollow.IsChecked == true && _link.RotorAz.HasValue)) RenderBeam(); };
        _beamFollow.IsCheckedChanged += (_, _) => RenderBeam();
        _beamTodo.IsCheckedChanged += (_, _) => RenderBeam();
        _beamSort.SelectionChanged += (_, _) => RenderBeam();
        _beamList.SelectionChanged += (_, _) =>
        {
            if (_beamRendering || _beamList.SelectedItem is not Control { Tag: BeamRow r }) return;
            _link.PutCall(r.Call, r.Locator);   // clic = nominativo e locatore nel campo di YA-CONTEST
            OnSelected(r.Call, r.Locator);
        };
        var bar = new WrapPanel { Children = { _beamFollow, new TextBlock { Text = "Azimut", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted }, _beamAz, _beamSort, _beamTodo } };
        foreach (var c in bar.Children) c.Margin = new Thickness(0, 0, 8, 4);
        var head = T(BeamLine("Nominativo", "Loc", "km", "az", "Δ", "fonte", "punti", "bande"), Muted, true);
        _beamSquares = T("", Hot);
        _beamDb = T(_data.Status, Muted); _beamDb.FontSize = 11;
        var top = new StackPanel { Children = { bar, _beamHead, head } };
        var bottom = new StackPanel { Children = { _beamSquares, _beamDb } };
        var dp = new DockPanel { Margin = new Thickness(4) };
        DockPanel.SetDock(top, Dock.Top); dp.Children.Add(top);
        DockPanel.SetDock(bottom, Dock.Bottom); dp.Children.Add(bottom);
        dp.Children.Add(_beamList);
        return dp;
    }

    static string BeamLine(string call, string loc, string km, string az, string off, string src, string pts, string bands) =>
        $"{Lang.T(call, 11),-11} {loc,-6} {km,5} {az,4} {off,3} {Lang.T(src, 7),-7} {Lang.T(pts, 6),6}  {Lang.T(bands)}";

    static string SourceText(BeamSource s) => s switch { BeamSource.Kst => "chat", BeamSource.Cluster => "cluster", _ => "banca" };

    void RenderBeam()
    {
        if (_beamList == null || _beamHead == null) return;
        _beamAt = DateTime.UtcNow;
        _beamRendering = true;
        try
        {
            var follow = _beamFollow.IsChecked == true && _link.RotorAz.HasValue;
            if (follow) _beamAz.Value = (decimal)Math.Round(_link.RotorAz!.Value) % 360;
            double rot = (double)(_beamAz.Value ?? 0);
            var band = Band;
            var bw = BeamLobe.Beamwidth(_s.BeamWidths, band);
            if (!LocOk(MyLoc)) { _beamHead.Text = "Manca il locatore della stazione in YA-CONTEST."; _beamList.ItemsSource = null; return; }

            var cand = new List<BeamCandidate>();
            foreach (var u in _users()) cand.Add(new BeamCandidate(u.Call, u.Locator, BeamSource.Kst, u.Name));
            foreach (var sp in _link.Spots)
            {
                var loc = LocOk(sp.Loc) ? sp.Loc : _data.Loaded ? _data.Lookup(sp.Call).Best ?? "" : "";
                cand.Add(new BeamCandidate(sp.Call, loc, BeamSource.Cluster, $"{sp.FreqKHz / 1000:0.000} MHz {sp.TimeUtc:HHmm}Z"));
            }
            if (_s.BeamUseDb && _data.Loaded)
                foreach (var (call, loc, src) in _data.All) cand.Add(new BeamCandidate(call, loc, BeamSource.Database, src.ToString()));

            var rows = BeamLobe.Filter(MyLoc, rot, bw, cand, c => _link.WorkedBands(c), band, _link.WorkedSquares(band), _s.BeamMaxKm);
            if (_beamTodo.IsChecked == true) rows = rows.Where(r => !r.WorkedHere).ToList();
            var sorted = BeamLobe.Sort(rows, _beamSort.SelectedIndex == 1);
            _beamHead.Text = $"Antenna a {rot:0}°{(follow ? " (rotore)" : _link.RotorAz.HasValue ? " (a mano)" : " (a mano: nessun rotore da YA-CONTEST)")} · fascio {bw:0}° su {Tropo.TropoOutlook.BandLabel(band)} MHz · {rows.Count} stazioni, {rows.Count(r => !r.WorkedHere)} da collegare";
            // stessa lista di prima: non si ridisegna (resta la posizione di scorrimento)
            var sig = string.Join(",", sorted.Take(400).Select(r => $"{r.Call}{r.WorkedHere}{r.NewSquare}{r.Points}{r.OffDeg:0}"));
            if (sig == _beamSig) return;
            _beamSig = sig;
            var items = new List<Control>();
            foreach (var r in sorted.Take(400))
            {
                var tb = new TextBlock
                {
                    FontFamily = Mono, FontSize = 13, Tag = r,
                    Text = BeamLine(r.Call, r.Locator.Length > 6 ? r.Locator[..6] : r.Locator, r.Km.ToString(), r.Az.ToString(), $"{r.OffDeg:0}", SourceText(r.Source), r.Points.ToString(), string.Join(" ", r.WorkedBands)) + (r.NewSquare ? "  ★ " + r.Locator[..4] : ""),
                    Foreground = r.WorkedHere ? Grey : r.NewSquare ? Hot : r.Source == BeamSource.Kst ? Good : Text,
                    FontWeight = r.Source == BeamSource.Kst ? FontWeight.SemiBold : FontWeight.Normal,
                };
                ToolTip.SetTip(tb, (r.Info.Length > 0 ? r.Info + " · " : "") + (r.WorkedHere ? "già collegata su questa banda" : "da collegare") + (r.NewSquare ? " · quadrato nuovo" : "") + " · clic = nel campo di YA-CONTEST");
                items.Add(tb);
            }
            _beamList.ItemsSource = items;
            var sq = BeamLobe.NewSquares(rows);
            _beamSquares.Text = sq.Count == 0 ? "" : $"Quadrati nuovi in questa direzione ({sq.Count}): " + string.Join(" ", sq.Take(40)) + (sq.Count > 40 ? " …" : "");
        }
        finally { _beamRendering = false; }
    }
}
