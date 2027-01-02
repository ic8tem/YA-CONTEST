// YA-CONTEST — GPL-3.0-or-later
// Potenza, antenna, altezza e radio banda per banda, per l'intestazione dei file EDI. La tabella (BandStationsPanel) si può mettere in
// qualunque finestra, anche nella procedura guidata: Problem dice che cosa non va, Save la scrive nelle impostazioni. Vale per tutti i contest.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class BandStationsPanel : Grid
{
    readonly List<(string Band, TextBox Watt, TextBox Ant, TextBox Height, TextBox Radio)> _rows = new();

    public BandStationsPanel(Settings s, IEnumerable<string> bands)
    {
        ColumnDefinitions = new ColumnDefinitions("90,80,*,80,*");
        void Put(Control c, int row, int col) { c.Margin = new Thickness(0, 2, 8, 2); SetRow(c, row); SetColumn(c, col); Children.Add(c); }
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        var heads = new[] { "Banda", "Watt", "Antenna", "Altezza (m)", "Radio" };
        for (int i = 0; i < heads.Length; i++) Put(Ui.Text(heads[i], 12, true), 0, i);
        static string N(double x) => x > 0 ? x.ToString("0.##", CultureInfo.CurrentCulture) : "";
        foreach (var b in bands.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(b => Band.FromName(b)?.LowKHz ?? double.MaxValue))
        {
            int r = RowDefinitions.Count; RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var v = BandStation.Of(s.BandStations, b) ?? new BandStation();
            var row = (Band: b, Watt: new TextBox { Text = N(v.PowerW), Watermark = N(s.Station.PowerW) }, Ant: new TextBox { Text = v.Antenna, Watermark = s.Station.Antenna },
                Height: new TextBox { Text = N(v.HeightM) }, Radio: new TextBox { Text = v.Radio });
            var name = Ui.Text(EdiWriter.PBandName(b), 12, true); name.VerticalAlignment = VerticalAlignment.Center;
            Put(name, r, 0); Put(row.Watt, r, 1); Put(row.Ant, r, 2); Put(row.Height, r, 3); Put(row.Radio, r, 4);
            _rows.Add(row);
        }
    }

    /// <summary>Numero scritto con la virgola o col punto; 0 se vuoto, null se non è un numero.</summary>
    static double? Num(TextBox t) => string.IsNullOrWhiteSpace(t.Text) ? 0 : double.TryParse(t.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v) ? v : null;

    /// <summary>Che cosa correggere prima di salvare; null se va tutto bene.</summary>
    public string? Problem() => _rows.Where(r => Num(r.Watt) == null || Num(r.Height) == null).Select(r => $"{EdiWriter.PBandName(r.Band)}: scrivi watt e altezza con un numero, es. 50 o 2,5.").FirstOrDefault();

    /// <summary>Scrive la tabella in <paramref name="s"/>, senza salvare il file: le righe vuote si tolgono.</summary>
    public void Save(Settings s)
    {
        foreach (var r in _rows)
        {
            foreach (var k in s.BandStations.Keys.Where(k => k.Equals(r.Band, StringComparison.OrdinalIgnoreCase)).ToList()) s.BandStations.Remove(k);
            var v = new BandStation { PowerW = Num(r.Watt) ?? 0, Antenna = (r.Ant.Text ?? "").Trim(), HeightM = Num(r.Height) ?? 0, Radio = (r.Radio.Text ?? "").Trim() };
            if (!v.IsEmpty) s.BandStations[r.Band] = v;
        }
    }
}

/// <summary>La tabella in una finestra sua.</summary>
public sealed class BandStationsDialog : FormDialog
{
    readonly Settings _s;
    readonly BandStationsPanel _p;

    public BandStationsDialog(Settings s, IEnumerable<string> bands) : base("Stazione per banda", 760, 420)
    {
        _s = s;
        var t = Wide(Ui.Text("Vanno nell'intestazione del file EDI di ogni banda e restano per le gare dopo. Una casella vuota vale il dato unico della stazione (Dati e categoria di questo contest).", 12));
        t.TextWrapping = Avalonia.Media.TextWrapping.Wrap;
        _p = Wide(new BandStationsPanel(s, bands));
    }

    protected override string? Check() => _p.Problem();
    protected override void Apply() { _p.Save(_s); _s.Save(); }
}
