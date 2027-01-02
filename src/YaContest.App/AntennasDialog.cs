// YA-CONTEST — GPL-3.0-or-later
// Impostazioni › Antenne per banda: nome, uscita e bande di ogni antenna, e con la seconda radio a quale serve.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class AntennasDialog : FormDialog
{
    sealed record Line(AntennaRow Was, Control Box, TextBox Name, NumericUpDown Output, ComboBox Radio, List<(string Band, CheckBox Box)> Bands);

    readonly Settings _s;
    readonly List<string>? _bands;
    readonly Func<bool> _free;
    readonly CheckBox _on, _aux;
    readonly StackPanel _list = new() { Spacing = 10, Margin = new Thickness(0, 8) };
    readonly List<Line> _lines = new();
    static readonly string[] Radios = { "tutt'e due le radio", "radio 1", "radio 2" };

    /// <param name="bands">Bande di questa postazione; null = tutte.</param>
    /// <param name="free">Nessuno trasmette: solo allora si può confermare.</param>
    public AntennasDialog(Settings s, List<string>? bands, Func<bool> free) : base("Antenne per banda", 820, 640)
    {
        _s = s; _bands = bands; _free = free;
        var intro = Ui.Text("L'antenna segue la banda e si legge accanto alla frequenza. Se per una banda ce n'è più d'una, lì c'è un pulsante per cambiarla, e il programma ricorda l'ultima usata; "
            + "la prima volta prende la prima di questo elenco. In trasmissione non cambia mai. Il programma non comanda relè suoi: manda il numero d'uscita a chi già lo ascolta.", 12, false, "YaMuted");
        intro.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        Wide(intro);
        _on = Row("Tabella", new CheckBox { IsChecked = s.AntennasOn, Content = "usa questa tabella" }, "Spenta o vuota: tutto come prima.");
        _aux = Row("Commutatore SO2R", new CheckBox { IsChecked = s.AntennaAux, Content = "manda il numero d'uscita su AUX1 (radio 2: AUX2) al posto del codice di banda" },
            "Solo se il commutatore è scelto in Radio, keyer e audio › SO2R. Ogni antenna deve avere la sua uscita; su una banda senza antenna va 0. Spento, AUX resta com'è oggi.");
        Untested.Attach(_aux, s, () => "so2r-antenne");
        Row("In rete", Ui.Text("il numero d'uscita va anche nel campo Antenna di RadioInfo, come N1MM", 12), "Solo se i messaggi UDP come N1MM sono accesi in Impostazioni › Rete.");
        Wide(_list);
        foreach (var a in s.Antennas ?? new()) Add(a);
        if (_lines.Count == 0) Add(new());
        var add = new Button { Content = "Aggiungi un'antenna", HorizontalAlignment = HorizontalAlignment.Left };
        add.Click += (_, _) => Add(new()).Name.Focus();
        Wide(add);
    }

    Line Add(AntennaRow a)
    {
        var name = new TextBox { Text = a.Name, Watermark = "Nome, es. Yagi 3 elementi", Width = 240, MaxLength = 40 };
        var output = new NumericUpDown { Value = a.Output, Minimum = 1, Maximum = AntennaSwitch.MaxOutput, Increment = 1, FormatString = "0", Watermark = "a mano", MinWidth = 120 };
        ToolTip.SetTip(output, "Numero d'uscita del commutatore d'antenna. Vuoto = la cambi a mano: il programma dice solo quale usare");
        var radio = new ComboBox { ItemsSource = Radios, SelectedIndex = a.Radio is 1 or 2 ? a.Radio : 0, MinWidth = 170, IsVisible = _s.Radio2.On };
        var del = new Button { Content = "Togli" };
        var top = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { name, Ui.Text("Uscita", 12), output, radio, del } };
        var wrap = new WrapPanel();
        var bands = new List<(string, CheckBox)>();
        foreach (var b in StationBands.Everything.Where(b => _bands == null || _bands.Contains(b) || a.Bands.Contains(b, StringComparer.OrdinalIgnoreCase)))
        {
            var cb = new CheckBox { Content = StationBands.Label(b), IsChecked = a.Bands.Contains(b, StringComparer.OrdinalIgnoreCase), Margin = new Thickness(0, 0, 14, 0), MinHeight = 28 };
            bands.Add((b, cb)); wrap.Children.Add(cb);
        }
        var box = new Border { Padding = new Thickness(8), BorderThickness = new Thickness(1), Child = new StackPanel { Spacing = 4, Children = { top, wrap } } }.Res(Border.BorderBrushProperty, "YaBorder");
        var line = new Line(a, box, name, output, radio, bands);
        del.Click += (_, _) => { _lines.Remove(line); _list.Children.Remove(box); };
        _lines.Add(line); _list.Children.Add(box);
        return line;
    }

    List<(AntennaRow Was, AntennaRow Row)> Rows() => _lines.Select(l => (l.Was, Row: new AntennaRow
    {
        Name = (l.Name.Text ?? "").Trim(), Output = (int?)l.Output.Value, Radio = Math.Max(0, l.Radio.SelectedIndex),
        Bands = l.Bands.Where(b => b.Box.IsChecked == true).Select(b => b.Band).ToList(),
    })).Where(x => !x.Row.IsEmpty).ToList();

    protected override string? Check() => !_free() ? "In trasmissione: conferma quando hai finito"
        : AntennaSwitch.Problem(Rows().Select(x => x.Row).ToList(), _aux.IsChecked == true);

    protected override void Apply()
    {
        var rows = Rows();
        // un'antenna che cambia nome resta l'ultima usata sulle sue bande; una tolta si dimentica
        var names = rows.Where(x => x.Was.Name.Length > 0).GroupBy(x => x.Was.Name).ToDictionary(g => g.Key, g => g.First().Row.Name);
        _s.AntennaLast = (_s.AntennaLast ?? new()).Where(kv => names.ContainsKey(kv.Value)).ToDictionary(kv => kv.Key, kv => names[kv.Value]);
        _s.Antennas = rows.Select(x => x.Row).ToList();
        _s.AntennasOn = _on.IsChecked == true; _s.AntennaAux = _aux.IsChecked == true;
        _s.Save();
    }
}
