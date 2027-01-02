// YA-CONTEST — GPL-3.0-or-later
// Sezione «Strumenti VHF» della finestra delle impostazioni del modulo VHF (tropo, fascio, multibanda, EME).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;

namespace YaContest.Vhf.Tools;

public static class VhfToolsSettings
{
    static readonly string[] BeamBands = { "6", "4", "2", "70cm", "23cm", "13cm", "3cm" };

    /// <summary>Controlli della sezione e azione che salva i valori nelle impostazioni (alla pressione di OK).</summary>
    public static (Control Panel, Action Apply) Build(VhfSettings s, Window owner)
    {
        Control L(string label, Control c) => new DockPanel { Children = { new TextBlock { Text = label, Width = 200, VerticalAlignment = VerticalAlignment.Center }, c } };
        TextBlock H(string t) => new() { Text = t, FontWeight = FontWeight.SemiBold, Margin = new Thickness(0, 10, 0, 0) };
        TextBlock N(string t) => new() { Text = t, Opacity = 0.7, TextWrapping = TextWrapping.Wrap };

        var beams = new WrapPanel();
        var beamBoxes = new Dictionary<string, NumericUpDown>();
        foreach (var b in BeamBands)
        {
            var n = new NumericUpDown { Value = (decimal)BeamLobe.Beamwidth(s.BeamWidths, b), Minimum = 1, Maximum = 180, Increment = 1, FormatString = "0", Width = 110 };
            beamBoxes[b] = n;
            beams.Children.Add(new StackPanel { Margin = new Thickness(0, 0, 8, 4), Children = { new TextBlock { Text = Tropo.TropoOutlook.BandLabel(b) + " MHz" }, n } });
        }
        var maxKm = new NumericUpDown { Value = (decimal)s.BeamMaxKm, Minimum = 100, Maximum = 5000, Increment = 100, FormatString = "0" };
        var useDb = new CheckBox { Content = "Anche le stazioni delle banche dati dei locatori (MasterVHF, CALL3, vhf.csv…)", IsChecked = s.BeamUseDb };

        var dl = new CheckBox { Content = "Scarica i dati tropo: profili GFS e mappe Hepburn e F5LEN (al massimo ogni 6 ore)", IsChecked = s.TropoDownload };
        var mapOn = new CheckBox { Content = "Pulsante «Mappa tropo» in alto nella finestra", IsChecked = s.TropoMap };
        var ductAuto = new CheckBox { Content = "Aprendo la mappa tropo cerca da solo i condotti", IsChecked = s.TropoDuctAuto };
        var ground = new TextBox { Text = s.TropoGroundM?.ToString("0", System.Globalization.CultureInfo.InvariantCulture) ?? "", Watermark = "vuoto = dal terreno scaricato o dal modello" };
        var regs = new WrapPanel();
        var regBoxes = new Dictionary<string, CheckBox>();
        var on = s.TropoRegions.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet();
        foreach (var (key, label) in new[] { ("hep_eur", "Hepburn Europa"), ("hep_nwe", "Hepburn Europa NO"), ("hep_eeu", "Hepburn Europa E"), ("f5_eu", "F5LEN Europa") })
        {
            var c = new CheckBox { Content = label, IsChecked = on.Contains(key), Margin = new Thickness(0, 0, 10, 0) };
            regBoxes[key] = c; regs.Children.Add(c);
        }
        var srcItems = VhfTools.TropoSourceItems;
        var src = new ComboBox { ItemsSource = srcItems.Select(x => x.Item2).ToList(), SelectedIndex = Math.Max(0, Array.FindIndex(srcItems, x => x.Item1 == s.TropoSource)) };
        var ltDir = new TextBox { Text = s.LiveTropoDir, MinWidth = 260, Watermark = "cartella di LIVETROPOVHF (facoltativa)" };
        var pick = new Button { Content = "…" };
        pick.Click += async (_, _) =>
        {
            var f = await owner.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella di LIVETROPOVHF") });
            if (f.Count > 0 && f[0].TryGetLocalPath() is { } p) ltDir.Text = p;
        };
        var ltRow = new DockPanel { Children = { new TextBlock { Text = "LIVETROPOVHF", Width = 200, VerticalAlignment = VerticalAlignment.Center } } };
        DockPanel.SetDock(pick, Dock.Right); ltRow.Children.Add(pick); ltRow.Children.Add(ltDir);

        var tpl = new TextBox { Text = s.QsyTemplate, MinWidth = 320 };
        var qsy = new TextBox { Text = s.QsyFreqs, MinWidth = 320, Watermark = "70cm=432.200; 23cm=1296.200 (vuoto = valori tipici)" };
        var skMin = new NumericUpDown { Value = s.MultibandSkedMinutes, Minimum = 1, Maximum = 60, Increment = 1, FormatString = "0" };
        var emeEl = new NumericUpDown { Value = (decimal)s.EmeMinEl, Minimum = 0, Maximum = 45, Increment = 1, FormatString = "0" };

        var panel = new StackPanel
        {
            Spacing = 6,
            Children =
            {
                H("Strumenti VHF: nel fascio"), new TextBlock { Text = "Larghezza del fascio a −3 dB (gradi). Finché il modulo è aperto vale anche per l'avviso «fuori dal fascio» e per la rotazione automatica di YA-CONTEST.", TextWrapping = TextWrapping.Wrap }, beams, L("Distanza massima (km)", maxKm), useDb,
                H("Strumenti VHF: previsione tropo"), dl, regs, L("Indice", src), mapOn, ductAuto, L("Quota del terreno (m sul mare)", ground), ltRow,
                N("Le mappe sono di William Hepburn (dxinfocentre.com) e di F5LEN (tropo.f5len.org); il motore che le legge è quello di LIVETROPOVHF di IC8TEM. Se indichi la cartella di un LIVETROPOVHF installato e lì ci sono mappe recenti, il modulo usa quelle senza scaricare niente."),
                N("«propria (GFS)» è la previsione propria di LIVETROPOVHF, calcolata qui dai profili del modello GFS. Serve anche alla mappa tropo e alla ricerca dei condotti. Il modulo scarica da NOMADS (NOAA) i profili di circa 1000 km intorno al tuo quadratone, a ogni corsa nuova (4 al giorno, circa un minuto e mezzo)."),
                H("Strumenti VHF: multibanda"), L("Messaggio di QSY", tpl), L("Frequenze di QSY", qsy), L("Sked fra (minuti)", skMin),
                N("Nel messaggio: {freq} = frequenza in MHz, {call} = nominativo, {band} = banda."),
                H("Strumenti VHF: EME"), L("Elevazione minima Luna (°)", emeEl),
            },
        };
        void Apply()
        {
            s.BeamWidths = beamBoxes.ToDictionary(kv => kv.Key, kv => (double)(kv.Value.Value ?? 30));
            s.BeamMaxKm = (double)(maxKm.Value ?? 1500); s.BeamUseDb = useDb.IsChecked == true;
            s.TropoDownload = dl.IsChecked == true;
            s.TropoRegions = string.Join(",", regBoxes.Where(kv => kv.Value.IsChecked == true).Select(kv => kv.Key));
            s.TropoMap = mapOn.IsChecked == true; s.TropoDuctAuto = ductAuto.IsChecked == true;
            s.TropoGroundM = double.TryParse((ground.Text ?? "").Trim(), System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out var gm) && gm is >= -100 and <= 5000 ? gm : null;
            s.TropoSource = srcItems[Math.Max(0, src.SelectedIndex)].Item1;
            s.LiveTropoDir = (ltDir.Text ?? "").Trim();
            s.QsyTemplate = (tpl.Text ?? "").Trim(); s.QsyFreqs = (qsy.Text ?? "").Trim();
            s.MultibandSkedMinutes = (int)(skMin.Value ?? 3); s.EmeMinEl = (double)(emeEl.Value ?? 5);
        }
        return (panel, Apply);
    }
}
