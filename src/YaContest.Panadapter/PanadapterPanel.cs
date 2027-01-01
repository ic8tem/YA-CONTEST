// YA-CONTEST — GPL-3.0-or-later
// Panadapter completo (barra dei comandi + spettro e cascata), lo stesso nella finestra di YA-CONTEST e nella
// linguetta del modulo YA-CONTEST-VHF. Chi lo ospita aggiunge, se vuole, comandi suoi e una colonna a destra.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Sdr;

namespace YaContest.Panadapter;

public sealed class PanadapterPanel : UserControl
{
    readonly IPanadapterHost _h;
    readonly Action _skimVisible;
    readonly IPanadapterSettings _s;
    public PanadapterView View { get; }
    readonly Button _splitOff = new() { Content = "Split off", Padding = new Thickness(8, 0) };
    readonly TextBlock _splitLbl = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0), Foreground = PanColors.Split };
    readonly TextBlock _scaleLbl = new() { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0), FontSize = 11 };
    readonly TextBlock _skimLbl = new() { VerticalAlignment = VerticalAlignment.Center, FontSize = 11, Foreground = Brushes.Gray };
    readonly Border _warn;
    readonly TextBlock _warnText = new() { TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Foreground = PanColors.Warning, FontWeight = FontWeight.SemiBold };
    readonly WrapPanel _bar;

    static readonly string[] Speeds = { "2", "4", "8", "12", "20", "30", "40" };
    static readonly int[] Widths = { 0, 100, 50, 20, 10, 5, 3 };
    static readonly string[] Avgs = { "1", "2", "3", "5", "8", "12", "20" };

    /// <param name="extra">Comandi in più nella barra, prima dello skimmer (es. «Elenco» in YA-CONTEST).</param>
    /// <param name="side">Colonna a destra dello spettro (facoltativa).</param>
    public PanadapterPanel(IPanadapterHost host, IPanadapterSettings settings, IEnumerable<Control>? extra = null, Control? side = null)
    {
        _h = host; _s = settings;
        var s = settings;
        View = new PanadapterView(host, settings);
        var zin = new Button { Content = "+", Padding = new Thickness(8, 0) }; var zout = new Button { Content = "−", Padding = new Thickness(8, 0) };
        var lbl = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0) };
        // larghezza a scelta, sempre intorno alla frequenza della radio
        var width = Small(Widths.Select(k => k == 0 ? "tutto" : k + " kHz"), "tutto");
        ToolTip.SetTip(width, "Larghezza dello spettro intorno alla frequenza della radio (anche + e −, o Ctrl + rotella)");
        bool fill = false;
        width.SelectionChanged += (_, _) => { if (!fill && width.SelectedIndex >= 0) View.SetSpan(Widths[width.SelectedIndex] * 1000); };
        void Upd() { lbl.Text = View.ZoomLabel; fill = true; width.SelectedIndex = Array.FindIndex(Widths, k => Math.Abs(k * 1000 - s.PanSpanHz) < 1); fill = false; }
        zin.Click += (_, _) => { View.Zoom(+1); Upd(); }; zout.Click += (_, _) => { View.Zoom(-1); Upd(); };
        View.ZoomChanged += Upd; Upd(); _updZoom = Upd;
        ToolTip.SetTip(zin, "Ingrandisci (anche Ctrl + rotella)"); ToolTip.SetTip(zout, "Riduci (anche Ctrl + rotella)");

        // comandi rapidi: velocità della cascata, media dello spettro, colori, spot
        var speed = Small(Speeds.Select(x => x + " righe/s"), Pick(Speeds, s.PanWfRowsPerSec) + " righe/s");
        ToolTip.SetTip(speed, "Velocità della cascata (righe al secondo)");
        speed.SelectionChanged += (_, _) => { if (speed.SelectedIndex >= 0) { s.PanWfRowsPerSec = int.Parse(Speeds[speed.SelectedIndex]); s.Save(); host.ApplySettings(); } };
        var avg = Small(Avgs.Select(x => x == "1" ? "media off" : "media " + x), Pick(Avgs, s.PanAvg) is var a && a == "1" ? "media off" : "media " + Pick(Avgs, s.PanAvg));
        ToolTip.SetTip(avg, "Media dello spettro (esponenziale su circa N righe): più alta = linea più calma");
        avg.SelectionChanged += (_, _) => { if (avg.SelectedIndex >= 0) { s.PanAvg = int.Parse(Avgs[avg.SelectedIndex]); s.Save(); } };
        var pal = Small(WaterfallPalette.Names, WaterfallPalette.Names.Contains(s.PanPalette) ? s.PanPalette : WaterfallPalette.Names[0]);
        ToolTip.SetTip(pal, "Colori della cascata");
        pal.SelectionChanged += (_, _) => { if (pal.SelectedItem is string p) { s.PanPalette = p; s.Save(); View.SetPalette(p); } };
        var spots = new CheckBox { Content = "Spot", IsChecked = s.PanSpots, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(spots, "Etichette degli spot (cluster, skimmer, e chat ON4KST in viola) sopra lo spettro: clic = QSY e nominativo nel campo");
        spots.IsCheckedChanged += (_, _) => { s.PanSpots = spots.IsChecked == true; s.Save(); View.RefreshSpots(); };
        _splitOff.Click += (_, _) => host.SplitOff();
        ToolTip.SetTip(_splitOff, "Spegne lo split (anche tasto destro sulla linea rossa)");
        // scala fissa: livello di base −/+ (anche Maiusc + rotella), dinamica con la rotella, «Auto» facoltativo
        var fDown = new Button { Content = "base −", Padding = new Thickness(6, 0), FontSize = 11 }; var fUp = new Button { Content = "base +", Padding = new Thickness(6, 0), FontSize = 11 };
        fDown.Click += (_, _) => View.FloorDb -= 5; fUp.Click += (_, _) => View.FloorDb += 5;
        ToolTip.SetTip(fDown, "Livello di base più basso: il rumore diventa più chiaro (anche Maiusc + rotella)");
        ToolTip.SetTip(fUp, "Livello di base più alto: il rumore diventa più scuro (anche Maiusc + rotella)");
        var fNoise = new Button { Content = "base = rumore", Padding = new Thickness(6, 0), FontSize = 11 };
        ToolTip.SetTip(fNoise, "Mette una volta il livello di base appena sotto il rumore di adesso, poi la scala resta fissa");
        fNoise.Click += (_, _) => View.FloorToNoise();
        var auto = new CheckBox { Content = "Auto", IsChecked = s.PanAutoFloor, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(auto, "Livello di base che segue il rumore (di serie spento: scala fissa)");
        auto.IsCheckedChanged += (_, _) => { s.PanAutoFloor = auto.IsChecked == true; s.Save(); UpdScale(); };
        View.ScaleChanged += UpdScale; UpdScale();
        // skimmer: un interruttore per ciascuno, e lo stato
        CheckBox Skim(string text, string tip, bool on, Action<bool> set, bool cw = false)
        {
            var c = new CheckBox { Content = text, IsChecked = on, VerticalAlignment = VerticalAlignment.Center };
            ToolTip.SetTip(c, tip);
            c.IsCheckedChanged += (_, _) => { if (_syncing) return; set(c.IsChecked == true); s.Save(); host.SkimmerChanged(cw); };
            return c;
        }
        var skimCw = Skim("Skimmer CW", "Decodifica il CW di tutta la banda ricevuta e mette i nominativi nella band map (SKM, rombo azzurro; beacon in ambra)", s.SkimmerOn, v => s.SkimmerOn = v, cw: true);
        var skimRy = Skim("Skimmer RTTY", "Decodifica le stazioni RTTY di tutta la banda ricevuta (45 Bd, 170 Hz) e mette i nominativi nella band map alla frequenza del mark", s.RttySkimmerOn, v => s.RttySkimmerOn = v);
        var skimSc = Skim("Skimmer CW dallo scopio (beta)", "Sperimentale: legge il CW dalle righe dello scopio della radio. Con DeepCW si legge il CW fino a circa una parola al minuto per ogni riga al secondo; col decodificatore classico circa la metà", s.ScopeSkimmerOn, v => s.ScopeSkimmerOn = v);
        _skimSync = () => { if (skimCw.IsChecked != s.SkimmerOn) { _syncing = true; skimCw.IsChecked = s.SkimmerOn; _syncing = false; } };   // acceso da solo sui segnali CW
        _skimVisible = () => { skimCw.IsVisible = skimRy.IsVisible = !host.FromScope; skimSc.IsVisible = host.FromScope; };   // la sorgente può cambiare a finestra aperta
        _skimVisible();
        var help = new TextBlock { Text = "clic = QSY · destro = split TX", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(8, 0), FontSize = 11, Foreground = Brushes.Gray };
        _bar = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(6, 4) };
        foreach (var c in new Control[] { zout, zin, width, lbl, speed, avg, pal, fDown, fUp, fNoise, auto, _scaleLbl, spots }) _bar.Children.Add(c);
        if (extra != null) foreach (var c in extra) _bar.Children.Add(c);
        foreach (var c in new Control[] { skimCw, skimRy, skimSc, _skimLbl, _splitOff, _splitLbl, help }) _bar.Children.Add(c);
        foreach (var c in _bar.Children) c.Margin = new Thickness(c is TextBlock ? 6 : 2, 1);   // la barra va a capo se la finestra è stretta

        // avviso (IC-7610 sopra i 50 MHz senza transverter) con il pulsante che apre le impostazioni
        var openSet = new Button { Content = "Apri le impostazioni…", Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
        openSet.Click += (_, _) => host.OpenSettingsForWarning();
        var wdock = new DockPanel();
        DockPanel.SetDock(openSet, Dock.Right); wdock.Children.Add(openSet); wdock.Children.Add(_warnText);
        _warn = new Border { Child = wdock, Padding = new Thickness(8, 4), Background = new SolidColorBrush(Color.FromArgb(0x40, 0xFF, 0xB7, 0x4D)), IsVisible = false };

        var dock = new DockPanel();
        DockPanel.SetDock(_bar, Dock.Top); dock.Children.Add(_bar);
        DockPanel.SetDock(_warn, Dock.Top); dock.Children.Add(_warn);
        if (side != null) { DockPanel.SetDock(side, Dock.Right); dock.Children.Add(side); }
        dock.Children.Add(View);
        Content = dock;
        Refresh();
    }

    void UpdScale() => _scaleLbl.Text = View.ScaleLabel;

    static string Pick(string[] options, int v) => options.OrderBy(o => Math.Abs(int.Parse(o) - v)).First();

    static ComboBox Small(IEnumerable<string> items, string sel)
    {
        var list = items.ToList();
        return new ComboBox { ItemsSource = list, SelectedItem = list.Contains(sel) ? sel : list[0], FontSize = 11, MinWidth = 70, VerticalAlignment = VerticalAlignment.Center };
    }

    /// <summary>Una riga nuova dello spettro (da qualunque thread).</summary>
    public void PostRow(float[] row, double centerIfHz, double rate) => Dispatcher.UIThread.Post(() => View.AddRow(row, centerIfHz, rate));

    /// <summary>Riga fine della fetta ingrandita (da qualunque thread).</summary>
    public void PostZoomRow(float[] row, double centerIfHz, double rate) => Dispatcher.UIThread.Post(() => View.AddZoomRow(row, centerIfHz, rate));

    /// <summary>Aggiornamento periodico (ogni secondo, thread dell'interfaccia): scala, skimmer, split, avviso, spot.</summary>
    readonly Action _skimSync; bool _syncing;
    readonly Action _updZoom;   // la banda ricevuta cambia con la sorgente: l'etichetta la segue

    public void Refresh()
    {
        _updZoom();
        if (!View.HasData) View.InvalidateVisual();
        UpdScale();
        _skimLbl.Text = _h.SkimmerStatus; _skimVisible(); _skimSync();
        _h.ApplySettings();
        View.RefreshSpots();
        RigMoved();
    }

    /// <summary>La radio si è spostata o lo split è cambiato.</summary>
    public void RigMoved()
    {
        var tx = _h.SplitTxKHz;
        _splitOff.IsEnabled = tx != null;
        _splitLbl.Text = tx is double f ? $"TX {f.ToString("0.00", CultureInfo.InvariantCulture)}" : "";
        var w = _h.ScaleWarning;
        _warn.IsVisible = w != null;
        _warnText.Text = w ?? "";
        View.InvalidateVisual();
    }
}
