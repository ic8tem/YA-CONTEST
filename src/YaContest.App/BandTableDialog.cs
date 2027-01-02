// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Radio, keyer e audio › Tabella per banda: transverter, amplificatore, potenza e tempi del PTT di ogni banda.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class BandTableDialog : FormDialog
{
    sealed record Line(string Band, ComboBox Link, NumericUpDown Lo, CheckBox Inv, CheckBox Amp, NumericUpDown MaxW, NumericUpDown Lead, NumericUpDown Tail, CheckBox Preamp);

    readonly Settings _s;
    readonly List<Line> _lines = new();
    readonly NumericUpDown _min;
    const string Direct = "diretta", Xvtr = "transverter";

    public BandTableDialog(Settings s) : base("Tabella per banda", 1060, 640)
    {
        _s = s;
        var intro = Ui.Text("Una banda che non tocchi lavora come sempre: radio diretta, amplificatore, tempi del PTT generali. Col transverter il programma manda la radio su RF − oscillatore, "
            + "e log, cluster e amplificatore usano la frequenza vera. Ritardo e coda vuoti = quelli generali. La potenza massima è un promemoria quando arrivi sulla banda: il programma non la regola.", 12, false, "YaMuted");
        intro.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        Wide(intro);
        _min = Row("Ritardo minimo col preamplificatore (ms)", new NumericUpDown { Value = s.PreampMinMs, Minimum = 50, Maximum = 1000, Increment = 10, FormatString = "0" },
            "Sulle bande con «preampl. sul palo» il PTT resta chiuso almeno questo tempo prima del segnale, qualunque sia il ritardo scritto: CW, voce, RTTY e digitali. Con la radio in FSK il segnale esce appena si chiude il PTT: lì serve un sequencer.");
        string[] heads = { "Banda", "Radio", "Oscillatore (MHz)", "sopra", "ampli", "W max", "ritardo PTT (ms)", "coda PTT (ms)", "preampl. sul palo" };
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("70,130,150,60,60,90,120,120,Auto"), RowDefinitions = new RowDefinitions("Auto") };
        void Put(Control c, int row, int col) { c.Margin = new Thickness(0, 1, 6, 1); c.VerticalAlignment = VerticalAlignment.Center; Grid.SetRow(c, row); Grid.SetColumn(c, col); g.Children.Add(c); }
        for (int i = 0; i < heads.Length; i++) Put(Ui.Text(heads[i], 11, true), 0, i);
        int n = 1;
        foreach (var b in Band.All)
        {
            var r = BandSetup.Row(s.BandRows, b.Name) ?? new BandRow { Band = b.Name };
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            NumericUpDown Opt(int? v, int max) => new() { Value = v, Minimum = 0, Maximum = max, FormatString = "0", Watermark = "generale", ShowButtonSpinner = false };
            var l = new Line(b.Name, new ComboBox { ItemsSource = new[] { Direct, Xvtr }, SelectedIndex = r.Xvtr ? 1 : 0, MinWidth = 120 },
                new NumericUpDown { Value = r.LoMHz > 0 ? (decimal)r.LoMHz : null, Minimum = 0, Maximum = 250000, Increment = 1, FormatString = "0.000###" },
                new CheckBox { IsChecked = r.Inverted }, new CheckBox { IsChecked = !r.NoAmp }, new NumericUpDown { Value = r.MaxW > 0 ? (decimal)r.MaxW : null, Minimum = 0, Maximum = 2000, FormatString = "0.##", ShowButtonSpinner = false },
                Opt(r.LeadMs, 1000), Opt(r.TailMs, 2000), new CheckBox { IsChecked = r.Preamp });
            ToolTip.SetTip(l.Inv, "Oscillatore sopra: RF = oscillatore − IF");
            void Show() => l.Lo.IsEnabled = l.Inv.IsEnabled = l.Link.SelectedIndex == 1;
            l.Link.SelectionChanged += (_, _) => Show(); Show();
            Put(Ui.Text(AmpBandPolicy.Label(b.Name), 12), n, 0);
            Control[] cs = { l.Link, l.Lo, l.Inv, l.Amp, l.MaxW, l.Lead, l.Tail, l.Preamp };
            for (int i = 0; i < cs.Length; i++) Put(cs[i], n, i + 1);
            _lines.Add(l); n++;
        }
        Wide(g);
    }

    List<BandRow> Rows() => _lines.Select(l => new BandRow
    {
        Band = l.Band, Xvtr = l.Link.SelectedIndex == 1, LoMHz = (double)(l.Lo.Value ?? 0), Inverted = l.Inv.IsChecked == true, NoAmp = l.Amp.IsChecked != true, MaxW = (double)(l.MaxW.Value ?? 0),
        LeadMs = (int?)l.Lead.Value, TailMs = (int?)l.Tail.Value, Preamp = l.Preamp.IsChecked == true,
    }).Where(r => !r.IsDefault).ToList();

    protected override string? Check()
    {
        foreach (var r in Rows().Where(r => r.Xvtr))
        {
            var b = Band.FromName(r.Band)!;
            // basta che un estremo della banda sia raggiungibile: 1240–1300 MHz con IF 144 ne copre solo una parte
            if (BandSetup.Problem(r, b.LowKHz) is { } why && BandSetup.Problem(r, b.HighKHz) != null && BandSetup.Problem(r, (b.LowKHz + b.HighKHz) / 2) != null) return why;
        }
        return null;
    }

    protected override void Apply() { _s.BandRows = Rows(); _s.PreampMinMs = (int)(_min.Value ?? 200); _s.Save(); }
}
