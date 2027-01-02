// YA-CONTEST — GPL-3.0-or-later
// Pannelli laterali: check partial, punteggio, spot, testo digitale cliccabile, QTC, mappa.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Radio.Rotators;
using QtcTurn = YaContest.Core.MultiOp.QtcTurn;

namespace YaContest.App;

// ------------------------------------------------------------------ Check partial
public sealed class CheckPanel : UserControl
{
    readonly MainWindow _w;
    readonly WrapPanel _scp = new(), _n1 = new(), _log = new(), _inLoc = new();
    readonly TextBlock _inLocTitle = Ui.Text("", 11, true, "YaMuted");
    readonly TextBlock _hist = Ui.Text("", 13, false, "YaText", true);
    readonly TextBlock _decoded = Ui.Text("", 13, true, "YaNew", true);

    public CheckPanel(MainWindow w)
    {
        _w = w;
        var sp = new StackPanel { Margin = new Thickness(10), Spacing = 6 };
        // nominativo riconosciuto dal decodificatore CW: clic = nel campo nominativo
        _decoded.IsVisible = false; _decoded.Cursor = new Cursor(StandardCursorType.Hand);
        ToolTip.SetTip(_decoded, "Nominativo riconosciuto nel testo del decodificatore CW: clic = nel campo nominativo");
        _decoded.PointerPressed += (_, _) => { if (_decodedCall.Length > 0) _w.PutText(_decodedCall); };
        sp.Children.Add(_decoded);
        sp.Children.Add(Ui.Text("MASTER.SCP / Master.dta", 11, true, "YaMuted")); sp.Children.Add(_scp);
        sp.Children.Add(Ui.Text("N+1 (ordinati per errore tipico del modo)", 11, true, "YaMuted")); sp.Children.Add(_n1);
        sp.Children.Add(Ui.Text("Nel log", 11, true, "YaMuted")); sp.Children.Add(_log);
        sp.Children.Add(Ui.Text("Call history / locatore", 11, true, "YaMuted")); sp.Children.Add(_hist);
        sp.Children.Add(_inLocTitle); sp.Children.Add(_inLoc);
        Content = Ui.Panel("Check partial", new ScrollViewer { Content = sp }, manualChapter: 5);
    }

    string _decodedCall = "";

    /// <summary>Nominativo riconosciuto dal decodificatore CW («Dal decodificatore: W3RJ (CQ)»); vuoto = nasconde.</summary>
    public void SetDecoded(string call, string why)
    {
        _decodedCall = call.TrimEnd('?');   // «W3RJ?» incerto (decodifica guidata): nel campo va senza «?»
        _decoded.IsVisible = call.Length > 0;
        _decoded.Text = call.Length > 0 ? $"Dal decodificatore: {call} ({why})" : "";
    }

    /// <summary>Colore del nominativo secondo lo stato rispetto al log (come N1MM e Win-Test).</summary>
    static string StatusColor(string st) => st switch
    {
        "dupe" => "YaDupe", "mult2" => "YaMult2", "mult1" => "YaMult1", "new" => "YaNew", _ => "YaText",
    };

    Control Call(string c, string status, bool exact, HashSet<int>? changed = null)
    {
        var t = new TextBlock { FontFamily = Ui.Mono, FontSize = 14, FontWeight = exact ? FontWeight.Bold : FontWeight.Normal };
        t.Res(TextBlock.ForegroundProperty, StatusColor(status));
        if (status == "dupe") t.TextDecorations = TextDecorations.Strikethrough;
        if (changed is { Count: > 0 })
        {
            // N+1: i caratteri da cambiare in rosso (come N1MM)
            var inl = new InlineCollection();
            for (int i = 0; i < c.Length; i++)
            {
                var r = new Run(c[i].ToString());
                if (changed.Contains(i)) { r.Foreground = ChangedBrush; r.FontWeight = FontWeight.Bold; r.TextDecorations = TextDecorations.Underline; }
                inl.Add(r);
            }
            t.Inlines = inl;
        }
        else t.Text = c;
        t.Margin = new Thickness(0, 0, 12, 4);
        t.Cursor = new Cursor(StandardCursorType.Hand);
        ToolTip.SetTip(t, status switch
        {
            "dupe" => "Doppio su questa banda", "mult2" => "Due o più moltiplicatori nuovi", "mult1" => "Un moltiplicatore nuovo",
            "worked" => "Già lavorato su un'altra banda", "new" => "Nuovo", _ => null,
        });
        t.PointerPressed += (_, _) => _w.PutText(c);
        return t;
    }

    static IBrush ChangedBrush => Themes.Brush("YaMult1");

    /// <summary>Posizioni (nel nominativo candidato) dei caratteri diversi da quanto scritto, dal dettaglio dell'N+1.</summary>
    static HashSet<int> ChangedPositions(string edit, int len)
    {
        var set = new HashSet<int>();
        int at = edit.LastIndexOf('@');
        if (at < 0 || !int.TryParse(edit[(at + 1)..], out var p)) return set;
        if (edit.StartsWith("swap")) { set.Add(p); set.Add(p + 1); }
        else if (edit.StartsWith("-")) { if (p > 0) set.Add(p - 1); if (p < len) set.Add(p); }   // carattere in più nello scritto: si segnano i vicini
        else set.Add(p);
        set.RemoveWhere(i => i < 0 || i >= len);
        return set;
    }

    /// <summary>VHF: stazioni note nel quadrato che si sta scrivendo nel campo locatore (ricerca inversa, come QARTest).</summary>
    public void UpdateLocator(string loc)
    {
        _inLoc.Children.Clear(); _inLocTitle.Text = "";
        var l = loc.Trim().ToUpperInvariant();
        if (l.Length < 4) return;
        var svc = _w.Services;
        var calls = svc?.CallsInLocator(l) ?? new List<string>();
        _inLocTitle.Text = calls.Count > 0 ? $"Stazioni note in {l}" : $"Nessuna stazione nota in {l}";
        foreach (var c in calls) _inLoc.Children.Add(Call(c, svc!.CallStatus(c), false));
    }

    public void Update(string frag)
    {
        _scp.Children.Clear(); _n1.Children.Clear(); _log.Children.Clear(); _hist.Text = "";
        if (frag.Length < 2) return;
        var svc = _w.Services;
        var f = frag.Trim().ToUpperInvariant();
        foreach (var c in svc?.Partial(frag, 24) ?? Array.Empty<string>())
            _scp.Children.Add(Call(c, svc!.CallStatus(c), c.Equals(f, StringComparison.OrdinalIgnoreCase)));
        if (svc != null && !svc.HasMasterDb)
            _scp.Children.Add(Ui.Text("Nessun MASTER.SCP / Master.dta caricato: Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati, oppure metti i file nella cartella delle banche dati", 11, false, "YaMuted"));
        if (frag.Length >= 3)
            foreach (var c in svc?.NPlusOneDetailed(frag, _w.CurrentMode, 8) ?? Array.Empty<YaContest.Core.Data.ScpCandidate>())
                _n1.Children.Add(Call(c.Call, svc!.CallStatus(c.Call), false, ChangedPositions(c.Edit, c.Call.Length)));
        var s = _w.Session;
        if (s != null)
            foreach (var q in s.Log.Where(q => q.Call.Contains(frag, StringComparison.OrdinalIgnoreCase)).TakeLast(6))
                _log.Children.Add(Ui.Text($"{q.Call} {q.Band} {q.Mode} {string.Join(" ", q.RcvdExch)}", 12, false, q.Band == _w.CurrentBand ? "YaDupe" : "YaText", true));
        var h = svc?.HistoryFor(frag);
        if (h != null) _hist.Text = string.Join(" · ", h.Values.Where(v => v.Length > 0).Distinct());
        var loc = svc?.LocatorFor(frag);
        if (!string.IsNullOrEmpty(loc)) _hist.Text = (_hist.Text.Length > 0 ? _hist.Text + " · " : "") + loc;
    }
}


// ------------------------------------------------------------------ Punteggio
public sealed class ScorePanel : UserControl
{
    readonly Grid _table = new();
    readonly TextBlock _total = Ui.Text("", 26, true, "YaMult", true);
    readonly TextBlock _formula = Ui.Text("", 11, false, "YaMuted");
    readonly TextBlock _rate = Ui.Text("", 12, false, "YaMuted");
    /// <summary>Punteggio dell'overlay Classic (solo se dichiarato nella categoria).</summary>
    readonly TextBlock _overlay = Ui.Text("", 12, false, "YaText");
    /// <summary>Punteggio delle sole ore ammesse (solo se sono superate).</summary>
    readonly TextBlock _hours = Ui.Text("", 12, false, "YaText");

    public ScorePanel()
    {
        var sp = new StackPanel { Margin = new Thickness(10), Spacing = 8 };
        sp.Children.Add(_table);
        sp.Children.Add(Ui.Text("Punteggio", 11, false, "YaMuted"));
        sp.Children.Add(_total); sp.Children.Add(_formula); sp.Children.Add(_hours); sp.Children.Add(_overlay); sp.Children.Add(_rate);
        _hours.TextWrapping = _overlay.TextWrapping = _rate.TextWrapping = Avalonia.Media.TextWrapping.Wrap; _hours.IsVisible = _overlay.IsVisible = false;
        ToolTip.SetTip(_board, "Apre nel browser il tabellone coi punteggi degli altri. Se sei NON-ASSISTED controlla che il regolamento lo permetta");
        _board.Click += (_, _) => BoardAsked?.Invoke(_board);
        Content = Ui.Panel("Punteggio", new ScrollViewer { Content = sp }, _board, manualChapter: 3);
    }

    readonly Button _board = new() { Content = "Apri il tabellone", FontSize = 11, Padding = new Thickness(8, 1), IsVisible = false, Focusable = false };
    public event Action<Control?>? BoardAsked;
    public bool BoardShown { set => _board.IsVisible = value; }

    public void Update(ContestSession s, int rate10, int rate100, string rulesCategory = "", bool allowedHours = false)
    {
        var ah = allowedHours ? s.AllowedHoursScore(rulesCategory) : null;
        _hours.IsVisible = ah != null; _hours.Text = ah?.Text() ?? "";
        var ov = rulesCategory.Length > 0 ? s.OverlayScore(rulesCategory) : null;
        if (ah != null && ov?.CutoffUtc == ah.CutoffUtc) ov = null;   // soci TRC: la categoria è già l'overlay, sarebbe la stessa riga
        _overlay.IsVisible = ov != null;
        _overlay.Text = ov?.Text() ?? "";
        var r = s.Score;
        var multIds = s.Def.Mults.Select(m => m.Id).Distinct().ToList();
        // dai 50 MHz in su: media dei punti per QSO e media reale dei km (solo distanza, senza moltiplicatori né bonus)
        bool avg = r.ByBand.Any(b => ContestPicker.VhfBands.Contains(b.Band));
        var valid = s.Mine.Where(q => q.Counts && q.DistanceKm > 0).ToList();
        string AvgKm(IEnumerable<Qso> qs) { var l = qs.ToList(); return l.Count == 0 ? "" : (l.Sum(q => q.DistanceKm) / l.Count).ToString("N0"); }
        string AvgPt(long pts, int n) => n == 0 ? "" : ((double)pts / n).ToString("N1");
        int avgCol = 3 + multIds.Count;
        var cols = 3 + multIds.Count + (avg ? 2 : 0);
        _table.Children.Clear();
        // prima colonna (banda) larga quanto serve: con caratteri grandi le intestazioni non si sovrappongono
        _table.ColumnDefinitions = new ColumnDefinitions("Auto," + string.Join(",", Enumerable.Repeat("*", cols - 1)));
        _table.RowDefinitions = new RowDefinitions(string.Join(",", Enumerable.Repeat("Auto", r.ByBand.Count + 2)));
        void Cell(int row, int col, string t, bool head = false)
        {
            var tb = Ui.Text(t, 12, head, head ? "YaMuted" : "YaText", !head);
            tb.Margin = new Thickness(0, 2, 8, 2);
            Grid.SetRow(tb, row); Grid.SetColumn(tb, col); _table.Children.Add(tb);
            if (row == 0) { tb.Measure(Size.Infinity); _table.ColumnDefinitions[col].MinWidth = tb.DesiredSize.Width - (col == cols - 1 ? 8 : 0); }   // riquadro stretto: l'intestazione si legge intera
        }
        Cell(0, 0, "Banda", true); Cell(0, 1, "QSO", true); Cell(0, 2, "Punti", true);
        for (int i = 0; i < multIds.Count; i++) Cell(0, 3 + i, s.Def.Mults.First(m => m.Id == multIds[i]).Label is { Length: > 0 } l ? l : multIds[i], true);
        if (avg) { Cell(0, avgCol, "Media pt", true); Cell(0, avgCol + 1, "Media km", true); }
        int row = 1;
        foreach (var b in r.ByBand)
        {
            Cell(row, 0, b.Band); Cell(row, 1, b.Qsos.ToString()); Cell(row, 2, b.Points.ToString("N0"));
            for (int i = 0; i < multIds.Count; i++) Cell(row, 3 + i, b.Mults.GetValueOrDefault(multIds[i]).ToString());
            if (avg && ContestPicker.VhfBands.Contains(b.Band))
            { Cell(row, avgCol, AvgPt(b.Points, b.Qsos)); Cell(row, avgCol + 1, AvgKm(valid.Where(q => q.Band == b.Band))); }
            row++;
        }
        Cell(row, 0, "Tot.", true); Cell(row, 1, r.Qsos.ToString(), true); Cell(row, 2, r.Points.ToString("N0"), true);
        for (int i = 0; i < multIds.Count; i++) Cell(row, 3 + i, r.MultsById.GetValueOrDefault(multIds[i]).ToString(), true);
        if (avg)
        {
            var vb = r.ByBand.Where(b => ContestPicker.VhfBands.Contains(b.Band)).ToList();
            Cell(row, avgCol, AvgPt(vb.Sum(b => (long)b.Points), vb.Sum(b => b.Qsos)), true);
            Cell(row, avgCol + 1, AvgKm(valid.Where(q => ContestPicker.VhfBands.Contains(q.Band))), true);
        }
        _total.Text = r.Score.ToString("N0");
        _formula.Text = r.Formula + (r.Dupes > 0 ? (r.Dupes == 1 ? " · 1 doppio" : $" · {r.Dupes} doppi") : "");
        var first = s.Log.Count > 0 ? s.Log.Min(q => q.TimeUtc) : DateTime.UtcNow;
        var op = s.Log.Count > 0 ? (s.Log.Max(q => q.TimeUtc) - first) : TimeSpan.Zero;
        _rate.Text = $"Rate ultimi 10 QSO {rate10}/h · ultimi 100 {rate100}/h · durata {(int)op.TotalHours} h {op.Minutes} min";
    }
}

// ------------------------------------------------------------------ Spot (cluster / RBN / skimmer)
/// <summary>
/// Uno spot nella bandmap. Mode = modo dichiarato dallo spot ("" se non detto); lo stato doppio/molt./nuovo si calcola a
/// ogni disegno. Source: "" = cluster/RBN, <see cref="Skimmer"/> = skimmer CW dell'SDR, <see cref="Beacon"/> = beacon
/// trovato dallo skimmer, <see cref="ClusterBeacon"/> = spottato sul cluster (si ascolta, non si lavora).
/// </summary>
public sealed record SpotItem(double FreqKHz, string Call, string Spotter, string Comment, DateTime Time, string Mode, string Source = "")
{
    public const string Skimmer = "skim", Beacon = "beacon", Worked = "log", Presence = "ssb", ClusterBeacon = YaContest.Panadapter.PanLabel.ClusterBeacon;
    /// <summary>Voce vista sul panadapter, senza nominativo.</summary>
    public bool IsPresence => Source == Presence;
    /// <summary>Voce dove c'è (o c'era) una stazione già collegata: in grigio, «forse IK2ABC».</summary>
    public string Maybe { get; init; } = "";
    /// <summary>Forza sul rumore, se misurata qui (dB).</summary>
    public double? SnrDb { get; init; }
    public double WidthKHz { get; init; }
    /// <summary>Scritto a me nella chat, o con uno sked: la distanza non lo nasconde.</summary>
    public bool Keep { get; init; }
    public bool IsBeacon => Source is Beacon or ClusterBeacon;
    public bool IsSkimmer => Source is Skimmer or Beacon or NetSkimmer;
    /// <summary>Da un'altra postazione del multi-operatore (il suo nome è in <see cref="Spotter"/>): segnata dall'operatore, o sentita dal suo skimmer.</summary>
    public const string Net = "net", NetSkimmer = "netskim";
    public bool IsFromNet => Source is Net or NetSkimmer;
    /// <summary>Segno nel commento degli spot dello skimmer: il nominativo si è sentito, ma non stava chiamando CQ.</summary>
    public const string InQso = "QSO";   // non «in QSO»: nei commenti «IN» si legge come Indiana
    public bool HeardInQso => Source is Skimmer or NetSkimmer && Comment.Contains(" dB " + InQso, StringComparison.Ordinal);
}

public sealed class SpotPanel : UserControl
{
    readonly BandMapView _view = new();
    readonly YaContest.Core.Contest.SpotBook<SpotItem> _spots;
    MainWindow? _owner;
    public MainWindow? Owner { get => _owner; set { _owner = value; _view.Owner = value; } }
    string? _band;

    public SpotPanel()
    {
        _spots = new(x => x.Call, x => Owner?.Services?.SpotPlaceOf(x) ?? new(x.FreqKHz, x.Mode, x.Time, YaContest.Core.Contest.SpotSource.Cluster), (x, khz) => x with { FreqKHz = khz });
        _view.Look = s => Owner?.Services?.SpotText(s) ?? ("", null, "");
        var zin = new Button { Content = "+", Padding = new Thickness(6, 0), FontSize = 12 };
        var zout = new Button { Content = "−", Padding = new Thickness(6, 0), FontSize = 12 };
        ToolTip.SetTip(zin, "Ingrandisci (anche Ctrl + rotella)"); ToolTip.SetTip(zout, "Riduci (anche Ctrl + rotella)");
        _view.ClearRequested += ShowClearMenu;
        zin.Click += (_, _) => _view.Zoom(1 / 1.5); zout.Click += (_, _) => _view.Zoom(1.5);
        _filterBtn.Padding = new Thickness(6, 0); _filterBtn.FontSize = 12; _filterBtn.Margin = new Thickness(0, 0, 4, 0);
        _filterBtn.Click += (_, _) => ShowFilterMenu();
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2, Children = { _filterBtn, zin, zout } };
        Content = Ui.Panel("Bandmap e cluster", _view, right, manualChapter: 11);
    }

    readonly Button _filterBtn = new() { Content = "Filtri" };

    /// <summary>Menu dei filtri: doppi, già collegati, solo moltiplicatori, punti minimi, fonti. Si salvano subito.</summary>
    void ShowFilterMenu()
    {
        var s = Owner?.Settings;
        if (s == null) return;
        void Changed() { s.Save(); Render(); Owner?.Services?.BandmapFiltersChanged(); }
        MenuItem Check(string header, bool on, Action<bool> set)
        {
            var mi = new MenuItem { Header = header, ToggleType = MenuItemToggleType.CheckBox, IsChecked = on };
            mi.Click += (_, _) => { set(!on); Changed(); };   // il menu si ricostruisce a ogni apertura
            return mi;
        }
        var menu = new MenuFlyout();
        menu.Items.Add(Check("Mostra i collegati sulla loro frequenza", s.BandmapShowWorked, v => s.BandmapShowWorked = v));
        var keep = new MenuItem { Header = "Tieni i collegati per", IsEnabled = s.BandmapShowWorked };
        foreach (var (min, label) in new[] { (30, "30 minuti"), (60, "1 ora"), (120, "2 ore"), (0, "tutto il contest") })
        {
            var mi = new MenuItem { Header = label, ToggleType = MenuItemToggleType.Radio, GroupName = "ya-bm-keep", IsChecked = s.BandmapWorkedMinutes == min };
            mi.Click += (_, _) => { s.BandmapWorkedMinutes = min; Changed(); };
            keep.Items.Add(mi);
        }
        menu.Items.Add(keep);
        menu.Items.Add(Check("Segnala le voci viste sul panadapter (SSB?)", s.SsbPresenceOn, v => s.SsbPresenceOn = v));
        menu.Items.Add(Check("Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù", s.SsbWorkedGrey, v => s.SsbWorkedGrey = v));
        menu.Items.Add(Check("Avvisa quando mi spottano (anche con frequenza o nominativo sbagliati)", s.SelfSpotAlert, v => s.SelfSpotAlert = v));
        menu.Items.Add(Check("Un posto solo per stazione, banda e modo; salta gli spot «forse…»", s.BandmapOneSpot, v => s.BandmapOneSpot = v));
        menu.Items.Add(Check("Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)", s.SpotSetsMode, v => s.SpotSetsMode = v));
        menu.Items.Add(Check("Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»", s.SplitResetOnQsy, v => s.SplitResetOnQsy = v));
        menu.Items.Add(new Separator());
        menu.Items.Add(Check("Scarta gli spot FT8 e FT4", s.BandmapHideFt8, v => s.BandmapHideFt8 = v));
        menu.Items.Add(Check("Nascondi i doppi", s.BandmapHideDupes, v => s.BandmapHideDupes = v));
        menu.Items.Add(Check("Nascondi i già collegati (banda e modo)", s.BandmapHideWorked, v => s.BandmapHideWorked = v));
        menu.Items.Add(Check("Solo moltiplicatori", s.BandmapOnlyMults, v => s.BandmapOnlyMults = v));
        menu.Items.Add(Check($"Nascondi oltre {s.BandmapFarKm} km (dai 50 MHz in su)", s.BandmapHideFar, v => s.BandmapHideFar = v));
        var pts = new MenuItem { Header = "Punti minimi" };
        foreach (var n in new[] { 0, 1, 2, 3, 4, 5, 6, 10 })
        {
            var mi = new MenuItem { Header = n == 0 ? "tutti" : "almeno " + n, ToggleType = MenuItemToggleType.Radio, GroupName = "ya-bm-pts", IsChecked = s.BandmapMinPoints == n };
            mi.Click += (_, _) => { s.BandmapMinPoints = n; Changed(); };
            pts.Items.Add(mi);
        }
        menu.Items.Add(pts);
        menu.Items.Add(new Separator());
        var hidden = YaContest.Core.Contest.SpotFilter.ParseSources(s.BandmapHiddenSources);
        foreach (var (src, label) in new[] { (YaContest.Core.Contest.SpotSource.Cluster, "Spot del cluster"), (YaContest.Core.Contest.SpotSource.Rbn, "RBN e skimmer del cluster"),
                                             (YaContest.Core.Contest.SpotSource.Skimmer, "Skimmer di questo PC"), (YaContest.Core.Contest.SpotSource.Kst, "Chat ON4KST (panadapter)"),
                                             (YaContest.Core.Contest.SpotSource.Net, "Altre postazioni (segnate o sentite)") })
            menu.Items.Add(Check(label, !hidden.Contains(src), v =>
            {
                var h = YaContest.Core.Contest.SpotFilter.ParseSources(s.BandmapHiddenSources);
                if (v) h.Remove(src); else h.Add(src);
                s.BandmapHiddenSources = YaContest.Core.Contest.SpotFilter.FormatSources(h);
            }));
        var skq = new MenuItem { Header = "Skimmer: anche chi è in QSO" };
        skq.Items.Add(Check("in HF", s.SkimmerInQsoHf, v => { s.SkimmerInQsoHf = v; if (!v) _spots.RemoveAll(x => x.HeardInQso && x.FreqKHz < 50000); }));
        skq.Items.Add(Check("dai 50 MHz in su", s.SkimmerInQsoVhf, v => { s.SkimmerInQsoVhf = v; if (!v) _spots.RemoveAll(x => x.HeardInQso && x.FreqKHz >= 50000); }));
        menu.Items.Add(skq);
        menu.Items.Add(new Separator());
        var reset = new MenuItem { Header = "Mostra tutto (togli i filtri)" };
        reset.Click += (_, _) => { s.BandmapHideDupes = s.BandmapHideWorked = s.BandmapOnlyMults = s.BandmapHideFar = false; s.BandmapMinPoints = 0; s.BandmapHiddenSources = ""; Changed(); };
        menu.Items.Add(reset);
        menu.ShowAt(_filterBtn);
    }

    void UpdateFilterButton(bool active, int hiddenCount)
    {
        _filterBtn.Content = active ? $"Filtri ({hiddenCount})" : "Filtri";
        _filterBtn.FontWeight = active ? FontWeight.Bold : FontWeight.Normal;
        ToolTip.SetTip(_filterBtn, active ? $"Filtri attivi: {hiddenCount} spot nascosti (gli spazi liberi per il CQ li contano lo stesso)" : "Filtri della band map e del panadapter");
    }

    public void Add(SpotItem s)
    {
        _spots.Add(s, Owner?.Settings.BandmapOneSpot == true);
        Owner?.Services?.NewSpot(s);
        RenderSoon();
    }

    DateTime _rendered; bool _renderWaits;

    /// <summary>Con l'RBN arrivano anche decine di spot al secondo: la band map si ridisegna al più quattro volte al secondo.</summary>
    void RenderSoon()
    {
        if (_renderWaits) return;
        var wait = TimeSpan.FromMilliseconds(250) - (DateTime.UtcNow - _rendered);
        if (wait <= TimeSpan.Zero || wait > TimeSpan.FromMilliseconds(250)) { Render(); return; }
        _renderWaits = true;
        DispatcherTimer.RunOnce(() => { _renderWaits = false; Render(); }, wait);
    }

    public IReadOnlyList<SpotItem> Spots => _spots.Items;

    /// <summary>Tasto destro sulla band map: toglie quello spot, quelli della banda o tutti (tornano se vengono rispottati).</summary>
    void ShowClearMenu(SpotItem? hit)
    {
        var menu = new MenuFlyout();
        void Add(string header, Predicate<SpotItem> match)
        {
            var mi = new MenuItem { Header = header };
            mi.Click += (_, _) => { _spots.RemoveAll(match); Owner?.Services?.HideWorked(match); Render(); Owner?.Services?.BandmapFiltersChanged(); };
            menu.Items.Add(mi);
        }
        if (hit != null) Add($"Togli {hit.Call}", x => x.Call == hit.Call && Math.Abs(x.FreqKHz - hit.FreqKHz) < 1);
        var band = _band;
        if (band != null) Add($"Togli tutti gli spot dei {band}", x => Band.FromKHz(x.FreqKHz)?.Name == band);
        Add("Togli tutti gli spot", _ => true);
        if (hit != null && Owner != null) foreach (var mi in Owner.CallExceptionItems(hit.Call)) menu.Items.Add(mi);
        menu.ShowAt(_view, true);
    }

    /// <summary>Toglie gli spot che soddisfano la condizione (senza ridisegnare: lo fa il prossimo <see cref="Add"/>).</summary>
    public void Remove(Predicate<SpotItem> match) => _spots.RemoveAll(match);

    /// <summary>La frequenza della radio è cambiata: si ridisegna (la band map segue la radio).</summary>
    public void RigMoved() => _view.InvalidateVisual();

    /// <summary>Spot della banda (quella corrente se non indicata), nei modi del contest, con lo stato rispetto al log di adesso.</summary>
    public void Render(string? band = null)
    {
        var now = _rendered = DateTime.UtcNow;
        band ??= Owner?.CurrentBand;
        if (band != _band) { _band = band; _view.ResetScroll(); }
        var svc = Owner?.Services;
        _view.Band = band;
        if (svc != null) _spots.Sweep(now, svc.SpotStays);
        var received = _spots.Items.Where(x => (svc?.SpotFresh(x, now) ?? true) && (band == null || Band.FromKHz(x.FreqKHz)?.Name == band) && (svc?.SpotAllowed(x) ?? true));
        // le stazioni già collegate stanno alla frequenza del log (o dell'ultimo spot), una volta sola
        var all = (svc?.WithWorked(received, f => band == null || Band.FromKHz(f)?.Name == band) ?? received.ToList()).OrderBy(x => x.FreqKHz).ToList();
        // filtri (menu «Filtri»): tolgono gli spot dalla vista, ma per gli spazi liberi contano tutti. Solo con un filtro acceso serve
        // lo stato di tutta la banda; altrimenti lo chiede la vista per gli spot che disegna
        bool filtered = svc?.BandmapFilter().IsActive == true;
        bool more = false;
        var items = filtered ? svc!.FilterSpots(all, out more) : all;
        int hiddenCount = all.Count - items.Count;
        // voci viste sul panadapter: senza nominativo, i filtri non le riguardano
        var voices = svc?.SsbItems(band).ToList() ?? new();
        _view.Items = items.Concat(voices).ToList();
        // una stazione collegata più di mezz'ora fa non occupa più la frequenza
        _view.Occupied = all.Where(x => x.Source != SpotItem.Worked || (now - x.Time).TotalMinutes < 30).Concat(voices).Select(x => (x.FreqKHz, x.SnrDb)).ToList();
        UpdateFilterButton(filtered, hiddenCount);
        _view.EmptyMessage = hiddenCount > 0 ? $"Nessuno spot da mostrare: {hiddenCount} nascosti dai filtri."
            : svc?.ClusterConnected == true || _spots.Count > 0 ? "Nessuno spot su questa banda."
            : svc?.ClusterConfigured == true ? "Cluster non collegato (in collegamento…)."
            : "Cluster non collegato: Impostazioni › Rete.";
        _view.InvalidateVisual();
        if (more) RenderSoon();
    }
}

// ------------------------------------------------------------------ Testo digitale (RTTY / PSK / FT8) cliccabile
/// <summary>Casella per un tono in Hz: si scrive e si conferma con Invio o uscendo; frecce su/giù e rotella = ±5 Hz.</summary>
public sealed class ToneBox : TextBox
{
    readonly int _min, _max;
    int _v;
    public event Action? ValueChanged;
    protected override Type StyleKeyOverride => typeof(TextBox);

    public ToneBox(int min, int max)
    {
        _min = min; _max = max; _v = min;
        FontSize = 11; MinHeight = 24; MinWidth = 0; Padding = new Thickness(5, 3); HorizontalAlignment = HorizontalAlignment.Stretch;
        LostFocus += (_, _) => Commit();
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Enter) { Commit(); e.Handled = true; }
            else if (e.Key == Key.Escape) { Text = _v.ToString(); e.Handled = true; }
            else if (e.Key is Key.Up or Key.Down && e.KeyModifiers == KeyModifiers.None) { Commit(); Value += e.Key == Key.Up ? 5 : -5; e.Handled = true; }
        }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        PointerWheelChanged += (_, e) => { if (e.Delta.Y == 0) return; Value += e.Delta.Y > 0 ? 5 : -5; e.Handled = true; };
    }

    public int Value
    {
        get => _v;
        set
        {
            int n = Math.Clamp(value, _min, _max); bool ch = n != _v; _v = n; Text = n.ToString();
            if (ch) ValueChanged?.Invoke();
        }
    }

    void Commit() { if (int.TryParse((Text ?? "").Trim(), out int n)) Value = n; else Text = _v.ToString(); }
}

public sealed class DigitalPanel : UserControl
{
    readonly MainWindow _w;
    readonly SelectableTextBlock _text = new() { FontFamily = Ui.Mono, FontSize = 14, TextWrapping = TextWrapping.Wrap };
    readonly ScrollViewer _scroll;
    readonly TextBlock _status = Ui.Text("", 11, false, "YaMuted");
    readonly ComboBox _wfSpeed = new() { FontSize = 11, ItemsSource = new[] { "3 s", "5 s", "8 s", "10 s", "15 s", "20 s" }, IsVisible = false };
    readonly ComboBox _decoder = new() { FontSize = 11, ItemsSource = new[] { "C (DeepRTTY)", "A", "B" }, SelectedIndex = 0 };
    readonly System.Text.StringBuilder _buf = new();
    int _lineStart;
    readonly Action _fit;

    public int SelectedDecoder => _decoder.SelectedIndex switch { 1 => 0, 2 => 1, _ => 2 };   // id A=0 B=1 C=2

    public DigitalPanel(MainWindow w)
    {
        _w = w;
        _text.Res(TextBlock.ForegroundProperty, "YaText");
        // Margine sul testo e non Padding sullo ScrollViewer: quello toglie 12 px all'altezza del testo e l'ultima riga,
        // quella che si sta ricevendo, non si disegnava finché non andava a capo. Un clic sul testo non riporta in cima.
        _text.Margin = new Thickness(10, 6);
        _scroll = new ScrollViewer { Content = _text, BringIntoViewOnFocusChange = false };
        // l'ultima riga si vede sempre, anche quando cambiano lo spazio, il carattere o la cascata e non arriva altro testo
        // (in CW il carattere dopo può tardare)
        _scroll.ScrollChanged += (_, e) => { if (e.ExtentDelta.Y != 0 || e.ViewportDelta.Y != 0) FollowEnd(); };
        _text.PointerReleased += OnClick;
        _text.ContextFlyout = null; _text.ContextMenu = null;   // il tasto destro converte lettere/cifre
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        right.Children.Add(_status);
        // la scelta del decoder resta da un avvio all'altro
        _decoder.SelectedIndex = Math.Clamp(w.Settings.RttyDecoderShown, 0, 2);
        _decoder.SelectionChanged += (_, _) => { if (_decoder.SelectedIndex >= 0) { w.Settings.RttyDecoderShown = _decoder.SelectedIndex; w.Settings.Save(); } };
        // velocità di scorrimento della cascata (secondi visibili)
        _wfSpeed.SelectionChanged += (_, _) =>
        {
            if (_wfSpeed.SelectedItem is string t && int.TryParse(t.Split(' ')[0], out var sec))
            { Waterfall.Seconds = sec; _w.Settings.CwWaterfallSeconds = sec; Waterfall.InvalidateVisual(); }
        };
        right.Children.Add(_wfSpeed);
        // RTTY: AFC e ATC a scelta, come MMTTY
        foreach (var tb in new[] { _afc, _atc, _rm }) { tb.FontSize = 11; tb.Padding = new Thickness(6, 2); tb.MinHeight = 24; }
        _afc.IsChecked = w.Settings.RttyAfc; _atc.IsChecked = w.Settings.RttyAtc; _rm.IsChecked = w.Settings.RttyRepeatMatch;
        ToolTip.SetTip(_rm, "Repeat Match (come 2Tone): quando una parola si ripete (nominativo, scambio) le copie si combinano (A e B bit per bit, C carattere per carattere) e la parola combinata compare tra { } se è diversa dall'ultima");
        _rm.IsCheckedChanged += (_, _) => { w.Settings.RttyRepeatMatch = _rm.IsChecked == true; RttyOptionsChanged?.Invoke(); };
        ToolTip.SetTip(_afc, "AFC: il decodificatore segue il centro della coppia entro ±60 Hz (spento: ±20 Hz)");
        ToolTip.SetTip(_atc, "ATC: livella i due toni, così il fading selettivo (un tono che sparisce) non fa perdere i caratteri");
        _afc.IsCheckedChanged += (_, _) => { w.Settings.RttyAfc = _afc.IsChecked == true; RttyOptionsChanged?.Invoke(); };
        _atc.IsCheckedChanged += (_, _) => { w.Settings.RttyAtc = _atc.IsChecked == true; RttyOptionsChanged?.Invoke(); };
        var dp = new DockPanel();
        // RTTY: colonna a destra per tutta l'altezza (spettro e cascata, croce di sintonia, impostazioni); il testo a sinistra
        Tune = new TunePanel(w);
        var sideSet = _sideSet = BuildRttySettings();
        _side.Children.Add(RttyWaterfall); _side.Children.Add(Scope); _side.Children.Add(sideSet); _side.Children.Add(Tune);
        DockPanel.SetDock(_side, Dock.Right); dp.Children.Add(_side);
        void FitSide(double w, double h)
        {
            if (!_rtty)
            {   // CW: solo i comandi di sintonia, se c'è posto
                _side.IsVisible = w >= 700; _side.Width = 200; Tune.IsVisible = true;
                _side.RowDefinitions = new RowDefinitions("*"); _side.ColumnDefinitions = new ColumnDefinitions("*");
                Grid.SetRow(Tune, 0); Grid.SetColumn(Tune, 0); Grid.SetRowSpan(Tune, 1);
                return;
            }
            // pannello alto: uno sotto l'altro; basso: croce e impostazioni affiancate sotto lo spettro, la sintonia accanto se c'è posto
            bool tall = h >= 480, beside = !tall && w >= 800;
            _side.IsVisible = true; bool under = !tall && !beside && h >= 340; Tune.IsVisible = tall || beside || under;
            _side.Width = Math.Min(w * 0.48, Math.Clamp(w * 0.30, 250, 380)) + (beside ? 170 : 0);
            RttyWaterfall.Height = tall ? Math.Clamp(h * 0.28, 110, 190) : under ? 72 : Math.Clamp(h * 0.38, 56, 110);
            _side.RowDefinitions = new RowDefinitions(tall ? "Auto,*,Auto,Auto" : under ? "Auto,Auto,*" : "Auto,*");
            _side.ColumnDefinitions = new ColumnDefinitions(tall ? "*" : beside ? "2*,3*,170" : "2*,3*");
            Grid.SetRow(Tune, tall ? 3 : under ? 2 : 0); Grid.SetColumn(Tune, tall ? 0 : beside ? 2 : 1); Grid.SetRowSpan(Tune, beside ? 2 : 1);
            Grid.SetColumnSpan(RttyWaterfall, tall ? 1 : 2);
            foreach (var l in _sideLabels) l.IsVisible = tall || _side.Width - (beside ? 170 : 0) >= 330;   // stretti: bastano i suggerimenti
            Grid.SetRow(Scope, 1); Grid.SetColumn(Scope, 0); Grid.SetRowSpan(Scope, under ? 2 : 1);
            Grid.SetRow(sideSet, tall ? 2 : 1); Grid.SetColumn(sideSet, tall ? 0 : 1);
        }
        var foot = Ui.Text("RTTY: motore IonoTTY di OK2ZAW · DeepRTTY di e04 · CW: CWKey di IZ0JNY (GPL-3) — clic = nominativo, Ctrl+clic = in attesa, Maiusc+clic = scambio di tutta la riga", 10, false, "YaMuted");
        foot.Margin = new Thickness(10, 3); foot.TextWrapping = TextWrapping.Wrap; foot.TextTrimming = TextTrimming.CharacterEllipsis; ToolTip.SetTip(foot, foot.Text);
        DockPanel.SetDock(foot, Dock.Bottom); dp.Children.Add(foot);
        // cascata orizzontale del CW (da CWKey): sopra il testo, solo in CW
        Waterfall.Height = 150; Waterfall.IsVisible = false; Waterfall.Margin = new Thickness(0, 0, 0, 4);
        DockPanel.SetDock(Waterfall, Dock.Top); dp.Children.Add(Waterfall);
        // la cascata non deve coprire il testo ricevuto: ne prende al massimo poco più di metà, tra 50 e 150 pixel, e
        // cede spazio finché al testo restano almeno 4 righe
        void FitWaterfalls()
        {
            double h = dp.Bounds.Height, text = 4 * _text.FontSize * 1.35 + 12;
            Waterfall.Height = Math.Clamp(Math.Min(h * 0.55, h - foot.Bounds.Height - 10 - text), 50, 150);
            FitSide(dp.Bounds.Width, h);
            // testo libero RTTY: 3 righe, o una sola se al testo ricevuto ne resterebbero meno di 3 (schermi piccoli)
            // (36 = i crediti su due righe col margine; stretti, in RTTY stanno su una riga, interi nel suggerimento)
            bool tight = h - 36 - 64 - 6 < 3 * _text.FontSize * 1.35;
            _free.Height = tight ? 32 : 64;
            foot.TextWrapping = _free.IsVisible && (tight || dp.Bounds.Width - _side.Width < 700) ? TextWrapping.NoWrap : TextWrapping.Wrap;
        }
        // a impaginazione finita: cambiando le altezze nel mezzo il testo restava impaginato per lo spazio di prima
        _fit = () => Avalonia.Threading.Dispatcher.UIThread.Post(FitWaterfalls, Avalonia.Threading.DispatcherPriority.Loaded);
        dp.SizeChanged += (_, _) => _fit();
        // RTTY: spettro e cascata verticale (stile MMTTY/IonoTTY), mai orizzontale
        RttyWaterfall.Height = 80; RttyWaterfall.Margin = new Thickness(0, 0, 0, 4);
        RttyWaterfall.Brightness = w.Settings.RttyWfBrightness; RttyWaterfall.Contrast = w.Settings.RttyWfContrast; RttyWaterfall.SetSource(false, w.Settings.RttyWfSpanAudio);
        RttyWaterfall.ViewChanged += () =>
        {
            w.Settings.RttyWfBrightness = (int)RttyWaterfall.Brightness; w.Settings.RttyWfContrast = (int)RttyWaterfall.Contrast;
            if (RttyWaterfall.WideSource) w.Settings.RttyWfSpanSdr = RttyWaterfall.SpanHz; else w.Settings.RttyWfSpanAudio = RttyWaterfall.SpanHz;
        };
        // RTTY: 2–3 righe per il testo libero da trasmettere (come la finestra TX di MMTTY)
        // in diretta (facoltativo): ogni carattere aggiunto parte subito, quello cancellato non si richiama
        string livePrev = "";
        _free.PropertyChanged += (_, e) =>   // subito, non dopo come TextChanged: niente lettere perse
        {
            if (e.Property != TextBox.TextProperty) return;
            var t = _free.Text ?? "";
            if (w.Settings.RttyLiveTyping && !_liveMute && t.Length > livePrev.Length && t.StartsWith(livePrev, StringComparison.Ordinal))
            { _liveOn = true; LiveText?.Invoke(t[livePrev.Length..].Replace("\r", "")); }
            livePrev = t;
        };
        _free.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && !e.KeyModifiers.HasFlag(KeyModifiers.Shift))
            {
                e.Handled = true;
                SendFree();
            }
            else if (e.Key == Key.Escape) { _free.Text = ""; }
        };
        ToolTip.SetTip(_free, "Testo libero RTTY: Invio trasmette (a capo prima e dopo come le macro), Maiusc+Invio va a capo, Esc svuota. Ctrl+K porta qui.");
        // pulsante TX dentro il riquadro, a destra: come Invio, per chi lavora col mouse
        void SendFree()
        {
            if (w.Settings.RttyLiveTyping || _liveOn)
            {
                if (_liveOn) LiveFinish?.Invoke();
                _liveMute = true; _free.Text = ""; _liveMute = false;
                _free.Focus();
                return;
            }
            var t = (_free.Text ?? "").Trim();
            if (t.Length > 0) { FreeTextSend?.Invoke(t); _free.Text = ""; }
            _free.Focus();
        }
        var txBtn = new Button { Content = "TX", FontWeight = FontWeight.Bold, FontSize = 15, Width = 56, Margin = new Thickness(4, 3), Padding = new Thickness(0), MinHeight = 0, Focusable = false,
            VerticalAlignment = VerticalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center, Cursor = new Cursor(StandardCursorType.Hand) };
        txBtn.Classes.Add("tx");
        ToolTip.SetTip(txBtn, "Trasmette il testo scritto qui (come Invio). Esc ferma la trasmissione");
        txBtn.Click += (_, _) => SendFree();
        _free.InnerRightContent = txBtn;
        DockPanel.SetDock(_free, Dock.Bottom); dp.Children.Add(_free);
        // nominativi in attesa: una riga sopra il testo libero, solo quando ce ne sono
        DockPanel.SetDock(_stackBar, Dock.Bottom); dp.Children.Add(_stackBar);
        dp.Children.Add(_scroll);
        Content = Ui.Panel("Testo ricevuto", dp, right, manualChapter: 8);
    }

    readonly WrapPanel _stackBar = new() { Margin = new Thickness(8, 2), IsVisible = false };

    /// <summary>Ridisegna i nominativi in attesa (clic = nel campo adesso, tasto destro = via).</summary>
    public void ShowStack()
    {
        _w.FillStack(_stackBar, _rtty);
        if (_stackBar.IsVisible) FollowEnd();
    }

    /// <summary>Porta in vista l'ultima riga, a impaginazione finita.</summary>
    void FollowEnd() => Avalonia.Threading.Dispatcher.UIThread.Post(_scroll.ScrollToEnd, Avalonia.Threading.DispatcherPriority.Background);

    /// <summary>Cascata orizzontale dell'audio CW: tempo da sinistra a destra, frequenza in verticale.</summary>
    public HWaterfall Waterfall { get; } = new();
    readonly TextBox _free = new() { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = 64, Margin = new Thickness(8, 4, 8, 2), IsVisible = false, Watermark = "Testo libero RTTY · Invio o TX = trasmetti" };
    /// <summary>Testo libero RTTY da trasmettere (Invio).</summary>
    public event Action<string>? FreeTextSend;
    /// <summary>RTTY in diretta: caratteri appena scritti, e Invio (si chiude dopo l'ultimo).</summary>
    public event Action<string>? LiveText;
    public event Action? LiveFinish;
    bool _liveOn, _liveMute;
    /// <summary>La trasmissione in diretta è finita (Invio, Esc o pausa lunga): il riquadro si svuota per la prossima.</summary>
    public void LiveEnded() { _liveOn = false; _liveMute = true; _free.Text = ""; _liveMute = false; }
    /// <summary>Porta il cursore nel riquadro del testo libero RTTY (Ctrl+K in RTTY).</summary>
    public void FocusFreeText() { if (_free.IsVisible) _free.Focus(); }

    /// <summary>Spettro e cascata verticale dell'RTTY.</summary>
    public VWaterfall RttyWaterfall { get; } = new();
    /// <summary>Croce di sintonia RTTY.</summary>
    public RttyScope Scope { get; } = new() { MinHeight = 60 };
    readonly Grid _side = new() { IsVisible = false, Margin = new Thickness(6, 0, 0, 0) };
    readonly ToneBox _mark = new(300, 3000), _shift = new(50, 1000);
    readonly List<Control> _sideLabels = new();
    readonly Button _filter = new() { FontSize = 11, Padding = new Thickness(8, 2), MinHeight = 24, Content = "Filtro" };
    bool _syncTones, _rtty;
    readonly Control? _sideSet;
    /// <summary>Comandi di sintonia della radio.</summary>
    public TunePanel Tune { get; }
    /// <summary>Tono mark o shift cambiati dalla colonna RTTY.</summary>
    public event Action? RttyTonesChanged;

    /// <summary>Riporta nella colonna mark e shift delle impostazioni (possono cambiare anche da Impostazioni › Radio).</summary>
    public void SyncRttyTones()
    {
        _syncTones = true;
        try { _mark.Value = _w.Settings.RttyMark; _shift.Value = _w.Settings.RttyShift; } finally { _syncTones = false; }
    }

    /// <summary>Larghezza del filtro della radio sul pulsante della colonna (0 = non letta).</summary>
    public void SetRttyFilter(int hz) => _filter.Content = hz <= 0 ? "Filtro" : hz + " Hz";

    /// <summary>Impostazioni RTTY a portata di mano, sotto la croce.</summary>
    Control BuildRttySettings()
    {
        SyncRttyTones();
        void Changed()
        {
            if (_syncTones) return;
            _w.Settings.RttyMark = _mark.Value; _w.Settings.RttyShift = _shift.Value; RttyTonesChanged?.Invoke();
        }
        _mark.ValueChanged += Changed; _shift.ValueChanged += Changed;
        ToolTip.SetTip(_mark, "Tono mark in Hz (di serie 2125). In FSK deve essere uguale al mark impostato nel menu della radio; in AFSK con 1415 i toni stanno al centro del filtro SSB e il filtro stretto resta stretto");
        ToolTip.SetTip(_shift, "Shift in Hz (di serie 170). DeepRTTY lavora solo con 170: con altri valori si mostra il decoder A");
        ToolTip.SetTip(_filter, "Filtro della radio: clic = stretto / largo (Ctrl+Maiusc+F)");
        _filter.Click += (_, _) => _w.Services?.ToggleRigFilter();
        var more = new Button { FontSize = 11, Padding = new Thickness(8, 2), MinHeight = 24, Content = "Altre…" };
        ToolTip.SetTip(more, "Impostazioni › Radio, keyer e audio: trasmissione AFSK o FSK, ritardi, larghezze dei filtri");
        more.Click += (_, _) => _w.OpenRadioSettings();
        ToolTip.SetTip(_decoder, "Decoder mostrato nel testo ricevuto: C (DeepRTTY), A o B");
        _decoder.HorizontalAlignment = HorizontalAlignment.Stretch; _decoder.MinHeight = 24; _decoder.Padding = new Thickness(6, 1);
        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto"), Margin = new Thickness(6, 2, 6, 0) };
        void Put(int row, string label, Control c)
        {
            var t = Ui.Text(label, 11, false, "YaMuted"); t.VerticalAlignment = VerticalAlignment.Center; t.Margin = new Thickness(0, 0, 6, 0);
            c.Margin = new Thickness(0, 1, 0, 1);
            Grid.SetRow(t, row); Grid.SetRow(c, row); Grid.SetColumn(c, 1); _sideLabels.Add(t); g.Children.Add(t); g.Children.Add(c);
        }
        Control Row(params Control[] cs) { var p = new WrapPanel(); foreach (var c in cs) { c.Margin = new Thickness(0, 0, 4, 2); p.Children.Add(c); } return p; }
        Put(0, "Decoder", _decoder);
        // mark e shift affiancati: si scrivono, oppure frecce su/giù e rotella
        var tones = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto,*") };
        var slash = Ui.Text("/", 11, false, "YaMuted"); slash.Margin = new Thickness(4, 0); slash.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(slash, 1); Grid.SetColumn(_shift, 2); tones.Children.Add(_mark); tones.Children.Add(slash); tones.Children.Add(_shift);
        Put(1, "Mark / shift", tones);
        Put(2, "Aiuti", Row(_afc, _atc, _rm));
        Put(3, "Radio", Row(_filter, more));
        return new ScrollViewer { Content = g, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled };
    }

    readonly ToggleButton _afc = new() { Content = "AFC" }, _atc = new() { Content = "ATC" }, _rm = new() { Content = "{ }" };
    /// <summary>AFC o ATC cambiati dall'operatore.</summary>
    public event Action? RttyOptionsChanged;

    public void SetStatus(string s)
    {
        _status.Text = s;
        _status.MaxWidth = 330; _status.TextTrimming = TextTrimming.CharacterEllipsis;   // il resto nel suggerimento
        ToolTip.SetTip(_status, s.Length > 60 ? s : null);
    }

    /// <summary>In CW la scelta del decodificatore RTTY (A/B/C) non serve.</summary>
    public void SetCwMode(bool cw, bool rtty = false)
    {
        _fit();   // cascata e testo libero cambiano col modo
        _rtty = rtty; _side.IsVisible = rtty; RttyWaterfall.IsVisible = rtty; Scope.IsVisible = rtty; if (_sideSet != null) _sideSet.IsVisible = rtty; Tune.SetRtty(rtty);
        Waterfall.IsVisible = cw; _wfSpeed.IsVisible = cw;
        _free.IsVisible = rtty;
        if (!cw) Waterfall.Lines.Clear();
        var want = $"{_w.Settings.CwWaterfallSeconds} s";
        if (cw && _wfSpeed.SelectedItem as string != want) { _wfSpeed.SelectedItem = (_wfSpeed.ItemsSource as string[])!.Contains(want) ? want : "10 s"; }
    }

    public void Append(string chars) => AppendCore(chars, false);

    /// <summary>Testo trasmesso tutto insieme (quando il keyer non dice carattere per carattere cosa esce).</summary>
    public void AppendTx(string chars) { BeginTx(); TxChars(chars.Replace("\r", "").Trim('\n')); EndTx(); }

    /// <summary>Inizio di una trasmissione: riga nuova; i caratteri arrivano con <see cref="TxChars"/> mentre escono.</summary>
    public void BeginTx()
    {
        if (_txOpen >= 0) return;
        if (_buf.Length > 0 && _buf[^1] != '\n') { _buf.Append('\n'); _lineStart = _buf.Length; }
        DecodeLog.Write("\n[TX] ");
        _tx.Add((_buf.Length, 0));
        _txOpen = _tx.Count - 1;
    }

    /// <summary>Caratteri appena trasmessi (in rosso).</summary>
    public void TxChars(string chars)
    {
        chars = chars.Replace("\r", "");
        if (chars.Length == 0) return;
        if (_txOpen < 0) BeginTx();
        AppendCore(chars, true);
        if (_txOpen < 0) { BeginTx(); return; }   // il tratto è uscito dal fondo del testo (molto lungo): si riparte
        var (st, _) = _tx[_txOpen];
        _tx[_txOpen] = (st, Math.Max(0, _buf.Length - st));
        ShowText();
    }

    /// <summary>Fine della trasmissione: chi riceve dopo va su una riga nuova.</summary>
    public void EndTx()
    {
        if (_txOpen < 0) return;
        _txOpen = -1;
        if (_buf.Length > 0 && _buf[^1] != '\n') AppendCore("\n", false);
    }

    int _txOpen = -1;

    /// <summary>Tratti di testo trasmesso: posizione e lunghezza nel testo.</summary>
    readonly List<(int Start, int Len)> _tx = new();
    // testo trasmesso, conversioni e ripetizioni: colori chiari sui temi scuri, più scuri sui temi chiari
    static readonly IBrush TxDark = new SolidColorBrush(Color.FromRgb(255, 120, 120)), TxLight = new SolidColorBrush(Color.FromRgb(198, 40, 40));
    static IBrush TxBrush => Themes.Current.IsDark ? TxDark : TxLight;

    void AppendCore(string chars, bool tx)
    {
        foreach (var ch in chars)
        {
            if (ch == '\r') continue;
            if (ch == '\n' || _buf.Length - _lineStart > 90) { _buf.Append('\n'); _lineStart = _buf.Length; if (ch == '\n') continue; }
            _buf.Append(ch);
        }
        DecodeLog.Write(chars);   // gli orari solo nel file di testo, non sullo schermo ([TX] lo scrive BeginTx)
        if (_buf.Length > 20000)
        {
            int cut = _buf.Length - 15000;
            _buf.Remove(0, cut); _lineStart = Math.Max(0, _lineStart - cut);
            for (int i = _conv.Count - 1; i >= 0; i--) { var c = _conv[i]; if (c.Start < cut) _conv.RemoveAt(i); else _conv[i] = (c.Start - cut, c.Conv, c.Orig); }
            for (int i = _tx.Count - 1; i >= 0; i--)
            {
                var c = _tx[i];
                if (c.Start < cut) { _tx.RemoveAt(i); if (i == _txOpen) _txOpen = -1; else if (i < _txOpen) _txOpen--; }
                else _tx[i] = (c.Start - cut, c.Len);
            }
        }
        ShowText();
        _scroll.ScrollToEnd();
    }

    public void Clear() { _buf.Clear(); _lineStart = 0; _conv.Clear(); _tx.Clear(); _txOpen = -1; ShowText(); }

    /// <summary>Parole convertite col tasto destro (lettere ↔ cifre): posizione nel testo, testo nuovo, testo ricevuto.</summary>
    readonly List<(int Start, string Conv, string Orig)> _conv = new();
    static IBrush ConvBrush => Themes.Brush("YaMult");

    void ShowText()
    {
        var t = _buf.ToString();
        // in colore: le parole convertite col tasto destro e le parole combinate del Repeat Match { }
        var marks = _conv.Where(c => c.Start + c.Conv.Length <= t.Length).Select(c => (c.Start, Len: c.Conv.Length, Brush: ConvBrush)).ToList();
        marks.AddRange(_tx.Where(c => c.Len > 0 && c.Start + c.Len <= t.Length).Select(c => (c.Start, c.Len, Brush: TxBrush)));
        for (int i = t.IndexOf('{'); i >= 0; i = t.IndexOf('{', i + 1))
        {
            int j = t.IndexOf('}', i);
            if (j > i && j - i < 40 && t.IndexOf('\n', i, j - i) < 0) marks.Add((i, j - i + 1, RepeatBrush));
        }
        // nominativi riconosciuti dal decodificatore CW (solo nel testo ricevuto, non nel trasmesso)
        foreach (var c in _marked)
            for (int i = t.IndexOf(c, StringComparison.Ordinal); i >= 0; i = t.IndexOf(c, i + c.Length, StringComparison.Ordinal))
            {
                bool before = i == 0 || !char.IsLetterOrDigit(t[i - 1]) || IsGlue(t, i);
                bool after = i + c.Length >= t.Length || !char.IsLetterOrDigit(t[i + c.Length]);
                if (before && after && !_tx.Any(x => i >= x.Start && i < x.Start + x.Len)) marks.Add((i, c.Length, CallBrush));
            }
        if (marks.Count == 0) { _text.Inlines?.Clear(); _text.Text = t; return; }
        var inl = new InlineCollection();
        int pos = 0;
        foreach (var m in marks.OrderBy(m => m.Start))
        {
            if (m.Start < pos) continue;
            if (m.Start > pos) inl.Add(new Run(t[pos..m.Start]));
            inl.Add(new Run(t.Substring(m.Start, m.Len)) { Foreground = m.Brush, FontWeight = FontWeight.Bold });
            pos = m.Start + m.Len;
        }
        if (pos < t.Length) inl.Add(new Run(t[pos..]));
        _text.Text = null;
        _text.Inlines = inl;
    }

    static readonly IBrush RepeatDark = new SolidColorBrush(Color.FromRgb(110, 220, 255)), RepeatLight = new SolidColorBrush(Color.FromRgb(2, 119, 189));
    static IBrush RepeatBrush => Themes.Current.IsDark ? RepeatDark : RepeatLight;
    static readonly IBrush CallDark = new SolidColorBrush(Color.FromRgb(120, 230, 120)), CallLight = new SolidColorBrush(Color.FromRgb(19, 150, 80));
    static IBrush CallBrush => Themes.Current.IsDark ? CallDark : CallLight;

    /// <summary>Nominativi riconosciuti dal decodificatore CW: evidenziati nel testo (anche dentro «CQCQW3RJ»).</summary>
    readonly List<string> _marked = new();

    /// <summary>Evidenzia un nominativo riconosciuto nel testo ricevuto (gli ultimi 8).</summary>
    public void MarkCall(string call)
    {
        if (string.IsNullOrWhiteSpace(call) || _marked.Contains(call)) return;
        _marked.Add(call);
        if (_marked.Count > 8) _marked.RemoveAt(0);
        ShowText();
    }

    /// <summary>QSY o decodificatore chiuso: niente più evidenziati.</summary>
    public void ClearMarkedCalls() { if (_marked.Count == 0) return; _marked.Clear(); ShowText(); }

    /// <summary>Davanti al nominativo c'è CQ/TEST/DE/QRZ incollato («CQCQW3RJ»).</summary>
    static bool IsGlue(string t, int i)
    {
        int a = i;
        while (a > 0 && char.IsLetterOrDigit(t[a - 1])) a--;
        return a < i && YaContest.Rtty.Cw.CwCallPicker.IsContextWord(t[a..i].ToUpperInvariant());
    }

    /// <summary>Parola (senza spazi) sotto il puntatore: inizio e fine nel testo.</summary>
    (int a, int b)? WordAt(PointerEventArgs e)
    {
        var t = _buf.ToString();
        if (t.Length == 0) return null;
        var hit = _text.TextLayout.HitTestPoint(e.GetPosition(_text) - new Point(_text.Padding.Left, _text.Padding.Top));
        int i = Math.Clamp(hit.TextPosition, 0, t.Length - 1);
        if (char.IsWhiteSpace(t[i]) && i > 0 && !char.IsWhiteSpace(t[i - 1])) i--;
        if (char.IsWhiteSpace(t[i])) return null;
        int a = i, b = i;
        while (a > 0 && !char.IsWhiteSpace(t[a - 1])) a--;
        while (b < t.Length && !char.IsWhiteSpace(t[b])) b++;
        return (a, b);
    }

    /// <summary>Tasto destro: la parola passa da lettere a cifre (o viceversa); di nuovo, torna come ricevuta.</summary>
    void ToggleShift(PointerEventArgs e)
    {
        if (WordAt(e) is not { } span) return;
        var (a, b) = span;
        var word = _buf.ToString(a, b - a);
        int k = _conv.FindIndex(c => c.Start == a && c.Conv.Length == b - a);
        string now;
        if (k >= 0) { now = _conv[k].Orig; _conv.RemoveAt(k); }
        else
        {
            now = Ita2Shift.Toggle(word);
            if (now == word) return;
            _conv.Add((a, now, word));
        }
        _buf.Remove(a, b - a).Insert(a, now);   // stessa lunghezza: le posizioni non cambiano
        ShowText();
    }

    bool OnText(PointerEventArgs e) => _text.TextLayout.HitTestPoint(e.GetPosition(_text) - new Point(_text.Padding.Left, _text.Padding.Top)).IsInside;

    void ClearMenu()
    {
        var clear = new MenuItem { Header = "Cancella il testo" };
        clear.Click += (_, _) => Clear();
        var menu = new MenuFlyout();
        menu.Items.Add(clear);
        menu.ShowAt(_text, true);
    }

    void OnClick(object? sender, PointerReleasedEventArgs e)
    {
        if (e.InitialPressMouseButton == MouseButton.Right)
        {
            // RTTY, su una parola: lettere ↔ cifre. In CW, o lontano dalle parole: menu per cancellare
            if (_rtty && OnText(e) && WordAt(e) != null) ToggleShift(e); else ClearMenu();
            e.Handled = true; return;
        }
        if (e.InitialPressMouseButton != MouseButton.Left) return;
        // con una selezione usa quella, altrimenti la parola sotto il cursore
        var sel = _text.SelectedText;
        // finestra o sessione QTC aperta in ricezione (WAE RTTY): il clic copia l'intera riga del QTC (ora, nominativo, numero)
        var qw = QtcWindow.Current is { Receiving: true } win ? win : null;
        if (qw != null || _w.Qtc.Receiving)
        {
            string? qline = !string.IsNullOrWhiteSpace(sel) ? sel : null;
            if (qline == null && WordAt(e) is { } ws)
            {
                var all = _buf.ToString();
                int a = all.LastIndexOfAny(new[] { '\n', '\r' }, Math.Max(0, ws.a - 1)) + 1;
                if (ws.a == 0) a = 0;
                int b = all.IndexOfAny(new[] { '\n', '\r' }, ws.a); if (b < 0) b = all.Length;
                qline = all[a..b];
                // più righe QTC sulla stessa riga di testo: si parte dalla parola cliccata
                var from = all[ws.a..b];
                if (YaContest.Core.Contest.QtcRules.ParseLine(from) == null && ws.a > a)
                {
                    // clic sul nominativo o sul numero: si torna all'ora che lo precede
                    int k = all.LastIndexOf(' ', Math.Max(a, ws.a - 2));
                    int k2 = k > a ? all.LastIndexOf(' ', Math.Max(a, k - 1)) : -1;
                    foreach (var st in new[] { k2 + 1, k + 1, a }) if (st >= a && st < b && YaContest.Core.Contest.QtcRules.ParseLine(all[st..b]) != null) { from = all[st..b]; break; }
                }
                if (YaContest.Core.Contest.QtcRules.ParseLine(from) != null || YaContest.Core.Contest.QtcRules.ParseHeader(from) != null) qline = from;
            }
            if (qline != null && (qw?.AcceptLine(qline) ?? _w.Qtc.AcceptLine(qline))) { e.Handled = true; return; }
        }
        string word;
        string? line = null;
        if (!string.IsNullOrWhiteSpace(sel)) word = sel.Trim();
        else if (WordAt(e) is { } span)
        {
            var all = _buf.ToString();
            int ls = span.a > 0 ? all.LastIndexOf('\n', span.a - 1) + 1 : 0, le = all.IndexOf('\n', span.a);
            line = all[ls..(le < 0 ? all.Length : le)];
            word = _buf.ToString(span.a, span.b - span.a);
            // «CQCQW3RJ» con W3RJ riconosciuto: va nel campo W3RJ
            if (!e.KeyModifiers.HasFlag(KeyModifiers.Shift) && _marked.LastOrDefault(c => word.ToUpperInvariant().EndsWith(c, StringComparison.Ordinal)) is { } mc) word = mc;
        }
        else return;
        word = new string(word.Where(c => char.IsLetterOrDigit(c) || c == '/').ToArray());
        if (word.Length == 0) return;
        // RTTY e CW, Ctrl+clic: in attesa, si lavora dopo il QSO in corso
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) { _w.StackCall(word); e.Handled = true; return; }
        // allo scambio: Maiuscolo, numeri, locatori, e le parole fatte solo delle lettere Q…P (un numero arrivato
        // in lettere: senza cifre non è un nominativo); nel campo numerico vengono convertite (TOO → 599, QPQ → 101)
        bool exch = e.KeyModifiers.HasFlag(KeyModifiers.Shift) || word.All(char.IsDigit)
                    || Locator.IsValid(word) && word.Length >= 4 && !word.Any(char.IsDigit) == false && word.Length == 6
                    || Ita2Shift.LooksLikeLostFigures(word) && !word.Any(char.IsDigit)
                    || _w.HasCall && !word.Any(char.IsDigit) && !YaContest.Core.Contest.ExchangeLineParser.IsNoise(word);   // «KR», «MA»: una sigla, non un nominativo
        // allo scambio con un clic sulla riga: tutti i campi in una volta («599 123 123» → 599, 123)
        if (exch && line != null && _w.PutExchangeLine(line)) return;
        _w.PutText(word, exch);
    }
}

// ------------------------------------------------------------------ QTC (WAE)
/// <summary>
/// Sessione QTC: si vede solo quando è aperta. Ctrl+Z (o i pulsanti accanto al nominativo) apre la ricezione, di nuovo Ctrl+Z
/// passa alla trasmissione, ancora Ctrl+Z chiude. La stazione è quella nel campo «Nominativo» in basso a sinistra. In CW e SSB
/// ogni riga ricevuta e confermata con Invio manda il roger (Macro F13 = «Roger QTC»). Ricezione e trasmissione tengono righe separate.
/// </summary>
public sealed class QtcPanel : UserControl
{
    readonly MainWindow _w;
    readonly TextBlock _title = Ui.Text("", 14, true);
    readonly TextBox _group = new() { Watermark = "Serie, es. 12/7", FontFamily = Ui.Mono, Width = 118 };
    readonly TextBlock _info = Ui.Text("", 12, false, "YaNew");
    readonly List<(TextBox t, TextBox c, TextBox n)> _lines = new();
    readonly List<(ToggleButton Mark, Button Act, Button Ok)> _side = new();
    // per riga: 0 niente, 1 da controllare (letta a fatica), 2 a posto (confermata, o trasmessa)
    readonly int[] _state = new int[10];
    readonly DateTime[] _when = new DateTime[10];   // quando la riga è arrivata o partita: nel log ogni QTC ha il suo minuto
    readonly QtcReceipt _rx;   // righe ricevute: di chi sono, e che cosa farne chiudendo o cambiando stazione
    readonly QtcReceipt _sx;   // lo stesso per la serie trasmessa
    bool _aired;   // della serie nelle caselle è partito qualcosa
    readonly System.Text.StringBuilder _late = new();   // RTTY arrivato mentre si decideva
    readonly List<int> _awaiting = new();   // righe chieste daccapo: le prossime ricevute vanno lì
    readonly QtcReader _reader = new();
    bool _filling;
    static Button Btn(string t) => new() { Content = t, FontSize = 11, Focusable = false };
    readonly Button _prep = Btn("Prepara dal log"), _roger = Btn("Roger");
    readonly Button _tx = new() { Content = "Manda tutto", FontSize = 11 }, _save = new() { Content = "Salva", FontSize = 11, FontWeight = FontWeight.Bold };
    readonly Button _ready = Btn("Pronto"), _hdr = new() { Content = "Intestazione", FontSize = 11 }, _some = Btn("Scelte"), _all = Btn("Tutto AGN");
    readonly TextBlock _hint = Ui.Text("", 11, false, "YaMuted");
    List<QtcPick> _picks = new();   // i QSO delle righe preparate, com'erano
    string[][]? _txRows; string _txGroup = "";   // serie da mandare, mentre si riceve
    string _prepared = "", _autoCall = "", _seenCall = "";
    bool _send;

    /// <summary>Sessione QTC aperta (il riquadro si vede solo allora).</summary>
    public bool Active { get; private set; }
    public bool Sending => Active && _send;
    public bool Receiving => Active && !_send;
    /// <summary>Stazione a cui è stata mandata una serie non ancora salvata; "" se non ce n'è.</summary>
    public string SentTo => Aired && _sx.From is { Length: > 0 } f ? f : _sx.Parked?.Station ?? "";
    bool Aired => Sending && _aired && Filled().Count > 0;

    string With => _w.EntryCall;

    public QtcPanel(MainWindow w)
    {
        _w = w;
        var rows = new StackPanel { Spacing = 2, Margin = new Thickness(8, 6) };
        _info.TextWrapping = _hint.TextWrapping = TextWrapping.Wrap;
        _title.TextTrimming = TextTrimming.CharacterEllipsis;
        rows.Children.Add(_title);
        var top = new WrapPanel(); top.Children.Add(_group);
        foreach (var b in new[] { _ready, _hdr }) { b.Margin = new Thickness(6, 0, 0, 0); b.VerticalAlignment = VerticalAlignment.Center; top.Children.Add(b); }
        rows.Children.Add(top); rows.Children.Add(_info);
        _group.HorizontalAlignment = HorizontalAlignment.Left;
        for (int i = 0; i < 10; i++)
        {
            int k = i;
            var r = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 3 };
            TextBox Box(double w, string mark) => new() { Width = w, FontFamily = Ui.Mono, Watermark = mark, Padding = new Thickness(4, 3), MinHeight = 0, Height = 27, MinWidth = 0, VerticalContentAlignment = VerticalAlignment.Center };
            var t = Box(44, "hhmm"); var c = Box(90, "Call"); Ui.Upper(c); var n = Box(44, "Nr");
            var mark = new ToggleButton { Content = $"{i + 1}", FontSize = 11, Width = 22, Height = 27, Padding = new Thickness(0), Focusable = false, HorizontalContentAlignment = HorizontalAlignment.Center, VerticalContentAlignment = VerticalAlignment.Center };
            var act = Btn(""); var ok = Btn("OK"); ok.Width = 28;
            foreach (var b in new[] { act, ok }) { b.Height = 27; b.Padding = new Thickness(0); b.HorizontalContentAlignment = HorizontalAlignment.Center; b.VerticalContentAlignment = VerticalAlignment.Center; }
            ToolTip.SetTip(mark, "Sceglie la riga: poi «Scelte» le chiede, o le manda, tutte insieme");
            foreach (var x in new Control[] { mark, t, c, n, act, ok }) r.Children.Add(x);
            _lines.Add((t, c, n)); _side.Add((mark, act, ok)); rows.Children.Add(r);
            mark.IsCheckedChanged += (_, _) => ShowSome();
            act.Click += (_, _) => { if (_send) SendRows(new[] { k }); else AskRows(new[] { k }); };
            act.ContextRequested += (_, e) => { if (!_send) { e.Handled = true; _w.OpenQtcMessage(QtcMsg.AgnRows); } };
            ok.Click += (_, _) => RowDone(k);
            foreach (var tb in new[] { t, c, n }) tb.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty && !_filling) { _state[k] = 0; Paint(k); } };   // non TextChanged: arriva dopo, a _filling già spento
            // Invio o spazio: campo dopo; Invio sul numero: riga finita (in ricezione parte il roger, in trasmissione la riga)
            t.KeyDown += (_, e) => { if (Forward(e)) c.Focus(); };
            c.KeyDown += (_, e) => { if (Forward(e)) n.Focus(); };
            n.KeyDown += (_, e) => { if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.None) { e.Handled = true; RowDone(k); } else if (e.Key == Key.Space) e.Handled = true; };
        }
        _group.KeyDown += (_, e) => { if (Forward(e)) _lines[0].t.Focus(); };
        // Ctrl+Invio da qualsiasi casella: registra la serie
        AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Enter && e.KeyModifiers == KeyModifiers.Control) { e.Handled = true; Save(); } }, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _prep.Click += (_, _) => _sx.Leave(() => Prepare(), FocusStart);
        _tx.Click += (_, _) => Transmit();
        _save.Click += (_, _) => Save();
        _roger.Click += (_, _) => _w.SendQtcMessage(QtcMsg.Roger);
        _ready.Click += (_, _) => _w.SendQtcMessage(_send ? QtcMsg.AskReady : QtcMsg.Ready);
        _hdr.Click += (_, _) => { if (_send) SendHeader(); else AskHeader(); };
        _some.Click += (_, _) => { if (_send) SendRows(Marked()); else AskRows(Marked() is { Count: > 0 } m ? m : Missing()); };
        _all.Click += (_, _) => AskAll();
        // tasto destro: cambia quel messaggio (testo CW o RTTY, file WAV in fonia)
        void Edit(Button b, Func<int> key) => b.ContextRequested += (_, e) => { if (key() is > 0 and var m) { e.Handled = true; _w.OpenQtcMessage(m); } };
        Edit(_roger, () => QtcMsg.Roger); Edit(_ready, () => _send ? QtcMsg.AskReady : QtcMsg.Ready); Edit(_hdr, () => _send ? 0 : QtcMsg.AgnHeader);
        Edit(_some, () => _send ? 0 : QtcMsg.AgnRows); Edit(_all, () => QtcMsg.AgnAll);
        ToolTip.SetTip(_prep, "Prossima serie di QTC con i QSO non ancora passati, per la stazione nel campo «Nominativo»");
        ToolTip.SetTip(_tx, "Trasmette l'intestazione e tutte le righe, anche una seconda volta se serve");
        ToolTip.SetTip(_save, "Registra la serie nel log e chiude la sessione QTC (Ctrl+Invio)");
        ToolTip.SetTip(_roger, "Ripete il roger. Tasto destro: cambia il testo CW o il file WAV della fonia");
        var btns = new WrapPanel();
        foreach (var b in new[] { _tx, _some, _all, _roger, _prep, _save }) { b.Margin = new Thickness(0, 0, 6, 4); btns.Children.Add(b); }
        rows.Children.Add(btns); rows.Children.Add(_hint);
        Content = Ui.Panel("QTC (WAE)", new ScrollViewer { Content = rows }, manualChapter: 9);
        _rx = new QtcReceipt(w, w, ".qtc.json", () => Receiving ? (_group.Text ?? "", Data()) : null, () => With,
            clear: () => { SetRows(null); _group.Text = ""; _reader.Reset(); },
            moved: () => { if (_w.Session is { } s) SuggestGroup(s); Refresh(); },
            put: c => _w.PutText(c, focus: false)) { Resume = Drain };
        _sx = new QtcReceipt(w, w, ".qtctx.json", () => Aired ? (_group.Text ?? "", Data()) : null, () => With,
            clear: () => { SetRows(null); _group.Text = ""; _prepared = ""; _aired = false; },
            moved: () => Prepare(),
            put: c => _w.PutText(c, focus: false), picks: () => _picks);
        _group.TextChanged += (_, _) => { if (Receiving) _rx.Touch(); else if (Aired) _sx.Touch(); };
        AddHandler(GotFocusEvent, (_, _) => { if (Receiving) _rx.Settle(); else if (Aired) _sx.Settle(); });   // dal nominativo alle righe: se la stazione è un'altra si decide adesso
        w.Closing += (_, _) => { _rx.Flush(); _sx.Flush(); };
    }

    static bool Forward(KeyEventArgs e)
    {
        if (e.Key is not (Key.Enter or Key.Space) || e.KeyModifiers != KeyModifiers.None) return false;
        return e.Handled = true;
    }

    /// <summary>Ctrl+Z: chiusa → ricezione → trasmissione → chiusa, saltando la direzione che il regolamento non ammette per la mia stazione.</summary>
    public void Cycle()
    {
        var s = _w.Session; if (s?.Def.Qtc == null) return;
        var (rx, tx) = QtcRules.Possible(s.Engine);
        if (!Active) Open(!rx);
        else if (!_send && tx && Turn is { Allowed: false } no) Close(no.Text);   // li manda un'altra postazione
        else if (!_send && tx) Open(true);
        else Close(!_send ? "Modalità QTC chiusa: " + QtcRules.DirectionText(s.Def.Qtc) : null);
    }

    /// <summary>Pulsanti accanto al nominativo: apre quella direzione, o chiude se è già quella.</summary>
    public void Press(bool send)
    {
        var s = _w.Session; if (s?.Def.Qtc == null) return;
        if (Active && _send == send) { Close(); return; }
        var (rx, tx) = QtcRules.Possible(s.Engine);
        if (send ? !tx : !rx) { _w.Toast("Non si può: " + QtcRules.DirectionText(s.Def.Qtc)); return; }
        Open(send);
    }

    // ---------------------------------------------------------------- più postazioni: li manda una sola
    /// <summary>Questa postazione può cominciare una serie? Una già cominciata si finisce sempre.</summary>
    QtcTurn Turn => SentTo.Length > 0 ? QtcTurn.Alone : _w.Services?.QtcTurnNow() ?? QtcTurn.Alone;

    bool MayBegin()
    {
        if (Turn is not { Allowed: false } no) return true;
        Warn(no.Text); if (no.Choose) _w.Services?.ChooseQtcSender();
        return false;
    }

    /// <summary>Prima di trasmettere: la serie già in aria è ancora della stazione nel campo; una nuova si può cominciare, e da adesso è di quella stazione.</summary>
    bool MayAir()
    {
        if (Aired) { _sx.Settle(); return !_sx.Busy; }
        if (!MayBegin()) return false;
        if (With.Length < 3) { Warn("Scrivi la stazione nel campo «Nominativo» in basso a sinistra"); return false; }
        if (Turn.Net && _w.Session is { } s && QtcSeries.TakenMeanwhile(s.Qtcs, _group.Text ?? "", Data()) is { } why)
        {
            if (Snapshot() == _prepared) { Prepare(); Warn($"Serie rifatta, {why}: controllala e trasmetti di nuovo"); } else Warn($"Non trasmessa: {why}");
            return false;
        }
        _aired = true; _sx.Touch(); _w.Services?.QtcStarted();
        return true;
    }

    string[][] Rows() => _lines.Select(l => new[] { l.t.Text ?? "", l.c.Text ?? "", l.n.Text ?? "" }).ToArray();
    string Snapshot() => string.Join("|", Rows().Select(r => string.Join(",", r)));
    void SetRows(string[][]? rows)
    {
        _filling = true; Array.Clear(_state); Array.Clear(_when); _awaiting.Clear();
        for (int i = 0; i < 10; i++)
        { _lines[i].t.Text = rows?[i][0] ?? ""; _lines[i].c.Text = rows?[i][1] ?? ""; _lines[i].n.Text = rows?[i][2] ?? ""; _side[i].Mark.IsChecked = false; }
        _filling = false; PaintAll();
    }

    /// <summary>Le righe, con lo zero davanti alle ore di tre cifre.</summary>
    List<QtcRowData> Data() => Enumerable.Range(0, 10).Select(i => Row(_lines[i]) is var r ? new QtcRowData(r.Time.Length == 3 && r.Time.All(char.IsDigit) ? "0" + r.Time : r.Time, r.Call, r.Nr, _state[i] == 1, _when[i]) : null!).ToList();

    void Open(bool send)
    {
        CheckSession();
        if (send && Turn is { } t)
        {
            if (!t.Allowed) { if (t.Choose) _w.Services?.ChooseQtcSender(() => Open(true)); else _w.Toast(t.Text); return; }
            if (t.Text.Length > 0) _w.Toast(t.Text);
        }
        if (Receiving && send) _rx.Leave(() => OpenNow(true), FocusStart);
        else if (Sending && !send) _sx.Leave(() => OpenNow(false), FocusStart);
        else OpenNow(send);
    }

    void OpenNow(bool send)
    {
        var s = _w.Session!;
        if (Sending && !send) { _txRows = Rows(); _txGroup = _group.Text ?? ""; }   // la serie da mandare resta da parte
        bool was = Active;
        Active = true; _send = send; _reader.Reset(); _late.Clear();
        if ((send ? _sx : _rx).Take() is { } left)
        {   // righe rimaste dall'ultima volta: con la loro stazione
            _aired = send;
            SetRows(Enumerable.Range(0, 10).Select(i => i < left.Rows.Count ? new[] { left.Rows[i].Time, left.Rows[i].Call, left.Rows[i].Nr } : new[] { "", "", "" }).ToArray());
            for (int i = 0; i < Math.Min(10, left.Rows.Count); i++) { _when[i] = left.Rows[i].AtUtc; _state[i] = left.Rows[i].Doubt ? 1 : left.Rows[i].AtUtc != default ? 2 : 0; }
            _group.Text = left.Group;
            if (With.Length < 3) _w.PutText(left.Station, focus: false);
        }
        else { _aired = false; SetRows(send ? _txRows : null); _group.Text = send ? _txGroup : ""; }
        // campo vuoto: la stazione dell'ultimo QSO (o la prima a cui si può mandare), da riscrivere se non è quella
        if (With.Length == 0)
        {
            var c = send ? QtcRules.SuggestReceiver(s.Engine, s.Log, s.Qtcs, "") : s.Log.Count > 0 ? s.Log[^1].Call : "";
            if (c.Length >= 3 && QtcRules.Remaining(s.Engine, s.Qtcs, c) > 0) { _autoCall = c; _w.PutText(c, focus: false); }
        }
        _seenCall = With;
        if (!was) _w.QtcLayoutChanged(); else _w.RefreshQtcButtons();
        if (send && Filled().Count == 0) Prepare();
        else { if (!send && (_group.Text ?? "").Length == 0) SuggestGroup(s); Refresh(); }
        // a impaginazione finita: prima il nominativo, se manca, poi la serie (o il pulsante che trasmette)
        Avalonia.Threading.Dispatcher.UIThread.Post(FocusStart, Avalonia.Threading.DispatcherPriority.Background);
    }

    void SuggestGroup(ContestSession s)
    {   // la serie la numera chi la manda: qui si prepara solo quante righe può avere
        int left = With.Length >= 3 ? QtcRules.Remaining(s.Engine, s.Qtcs, With) : 10;
        _group.Text = left > 0 ? $"/{Math.Min(10, left)}" : "";
    }

    public void FocusStart()
    {
        if (!Active) return;
        if (!_send)
        {
            _rx.Settle(); if (_rx.Busy) return;
            if (With.Length < 3 && _rx.From.Length >= 3) _w.PutText(_rx.From, focus: false);   // righe già copiate: la stazione è quella
        }
        else if (Aired)
        {
            _sx.Settle(); if (_sx.Busy) return;
            if (With.Length < 3 && _sx.From.Length >= 3) _w.PutText(_sx.From, focus: false);
        }
        if (With.Length < 3) { _w.FocusCall(); return; }
        if (_send)
        {   // RTTY: tutta la serie insieme. CW e SSB: prima l'intestazione, poi una riga alla volta aspettando il roger
            if (_w.CurrentMode == Mode.RTTY) _tx.Focus(); else if (_state.All(x => x == 0)) _hdr.Focus(); else FocusNext(-1);
            return;
        }
        if (QtcRules.ParseGroup(_group.Text ?? "") == null) { _group.Focus(); _group.CaretIndex = 0; }
        else _lines.FirstOrDefault(l => string.IsNullOrWhiteSpace(l.c.Text), _lines[^1]).t.Focus();
    }

    /// <summary>Chiude. Ricezione con righe non salvate: serie completa = si salva, altrimenti si chiede. Serie trasmessa e non salvata: si chiede.</summary>
    public void Close(string? why = null)
    {
        if (!Active) return;
        (_send ? _sx : _rx).Leave(() => CloseNow(why), FocusStart);
    }

    void CloseNow(string? why = null)
    {
        if (_send) { _txRows = Rows(); _txGroup = _group.Text ?? ""; }
        Active = false;
        if (_autoCall.Length > 0 && With == _autoCall) _w.Wipe();   // il nominativo l'aveva messo la sessione QTC
        _autoCall = "";
        _w.QtcLayoutChanged();
        _w.FocusCall();
        _w.Toast(why ?? "Modalità QTC chiusa");
    }

    void CheckSession()
    {   // un altro contest: le righe di quello di prima restano accanto al suo log
        if (!(_rx.CheckSession() | _sx.CheckSession())) return;
        bool was = Active; Active = _aired = false;
        _txRows = null; _txGroup = _prepared = _autoCall = ""; _picks.Clear();
        SetRows(null); _group.Text = "";
        if (was) _w.QtcLayoutChanged();
        if (_rx.Parked is { } p) _w.Toast($"{p.Rows.Count(r => !r.Empty)} righe QTC di {p.Station} non ancora salvate: Ctrl+Z per riprenderle");
        if (_sx.Parked is { } q) _w.Toast($"Serie QTC {q.Group} mandata a {q.Station} non ancora salvata: «Trasmetti QTC» per riprenderla");
    }

    /// <summary>Titolo, avvisi e pulsanti; si richiama anche quando cambia il nominativo nel campo.</summary>
    public void Refresh()
    {
        var s = _w.Session;
        CheckSession();
        if (!Active || s?.Def.Qtc == null) return;
        var with = With;
        if (with != _seenCall)
        {
            _seenCall = with;
            if (with.Length >= 3)
            {
                // serie preparata e non ancora toccata: si rifà per la stazione nuova (mai i suoi QSO, mai oltre il suo limite)
                if (_send && !Aired && (Filled().Count == 0 || Snapshot() == _prepared)) { Prepare(); return; }
                if (!_send && _rx.From.Length == 0 && (_group.Text ?? "").TrimStart().StartsWith("/")) SuggestGroup(s);
            }
            (_send ? _sx : _rx).StationChanged();
        }
        var whose = (_send ? _sx : _rx).From;
        _title.Text = (_send ? "Trasmissione QTC a " : "Ricezione QTC da ") + (Aired && whose.Length > 0 ? whose : with.Length > 0 ? with : whose.Length > 0 ? whose : "…");
        _title.Res(TextBlock.ForegroundProperty, _send ? "YaMult1" : "YaNew");
        bool voice = _w.CurrentMode is Mode.SSB or Mode.FM or Mode.AM, cw = _w.CurrentMode == Mode.CW;
        _prep.IsVisible = _send; _tx.IsVisible = _send; _roger.IsVisible = !_send && (cw || voice); _all.IsVisible = !_send;
        _ready.Content = _send ? "Pronto?" : "Pronto"; _hdr.Content = _send ? "Manda intest." : "Intest. AGN";
        ToolTip.SetTip(_ready, (_send ? "Chiede se è pronto a ricevere i QTC" : "Dice che sei pronto a ricevere i QTC") + ". Tasto destro: cambia il messaggio");
        ToolTip.SetTip(_hdr, _send ? "Ripete solo l'intestazione, es. QTC 43/8" : "Chiede daccapo l'intestazione (es. QTC 43/8). Tasto destro: cambia il messaggio");
        ToolTip.SetTip(_all, "Svuota le righe e chiede daccapo tutta la serie. Tasto destro: cambia il messaggio");
        for (int i = 0; i < 10; i++)
        {
            if (!_send) _side[i].Act.Content = $"AGN {i + 1}"; _side[i].Act.Width = _send ? 70 : 50; _side[i].Ok.IsVisible = !_send || voice;
            ToolTip.SetTip(_side[i].Ok, _send ? "Riga letta e confermata dal corrispondente (come Invio sul numero)" : "Riga a posto (come Invio sul numero): in CW e SSB parte il roger");
            ToolTip.SetTip(_side[i].Act, _send ? "Ripete solo questa riga" : "Chiede daccapo questa riga: la prossima ricevuta va qui. Tasto destro: cambia il messaggio");
        }
        PaintAll();
        _hint.Text = (_send ? voice ? "Leggi l'intestazione e una riga alla volta: Invio sul numero (o OK) quando è confermata. " : cw ? "Prima l'intestazione, poi una riga alla volta: Invio sul numero la manda e passa alla dopo; aspetta il roger. " : "Ripetizioni: una riga con «Manda», più righe col loro numero e poi «Manda scelte». "
                            : cw || voice ? "Invio sul numero: riga ricevuta, parte il roger. " : "Le righe si compilano da sole o con un clic sul testo: gialle = da controllare (Invio o OK conferma). ")
                   + (!_send && QtcRules.Possible(s.Engine).Send ? "Ctrl+Z: trasmissione" : "Ctrl+Z: chiude");
        _info.Res(TextBlock.ForegroundProperty, "YaNew");
        if (_send && Turn is { Allowed: false } no) { Warn(no.Text); return; }
        if (with.Length < 3) { _info.Text = "Scrivi la stazione nel campo «Nominativo» in basso a sinistra"; return; }
        var (canRx, canTx) = QtcRules.Allowed(s.Engine, with);
        if (_send ? !canTx : !canRx) { Warn($"Con {with} no: {QtcRules.DirectionText(s.Def.Qtc)}"); return; }
        var (rx, tx) = QtcRules.CountWith(s.Qtcs, with);
        _info.Text = $"{rx} ricevuti, {tx} mandati, {QtcRules.Remaining(s.Engine, s.Qtcs, with)} ancora possibili"
                   + (_send ? $" · {QtcRules.Pending(s.Engine, s.Log, s.Qtcs).Count} QSO da mandare" : "");
    }

    List<(TextBox t, TextBox c, TextBox n)> Filled() => _lines.Where(l => (l.c.Text ?? "").Trim().Length > 0 || (l.t.Text ?? "").Trim().Length > 0 || (l.n.Text ?? "").Trim().Length > 0).ToList();

    /// <summary>Prepara la prossima serie da mandare alla stazione nel campo. Vero se ci sono righe pronte.</summary>
    bool Prepare()
    {
        var s = _w.Session; if (s?.Def.Qtc == null) return false;
        var with = With; _aired = false;
        var pick = with.Length < 3 ? new List<Qso>() : QtcRules.NextSendBlock(s.Engine, s.Log, s.Qtcs, with);
        _picks = pick.Select(QtcPick.Of).Concat(_picks).Take(200).ToList();
        SetRows(Enumerable.Range(0, 10).Select(i => i < pick.Count ? new[] { pick[i].TimeUtc.ToString("HHmm"), pick[i].Call, QtcWindow.SerialOf(s, pick[i]) } : new[] { "", "", "" }).ToArray());
        _group.Text = pick.Count > 0 ? $"{QtcRules.NextSentSerial(s.Qtcs)}/{pick.Count}" : "";
        _prepared = Snapshot(); _seenCall = with;
        Refresh();
        if (pick.Count > 0) return true;
        if (with.Length >= 3 && QtcRules.Allowed(s.Engine, with).Send)
            Warn(QtcRules.Remaining(s.Engine, s.Qtcs, with) == 0 ? $"Con {with} il limite di {s.Def.Qtc.MaxPerStation} QTC è raggiunto"
                : s.Log.Count == 0 ? "Il log è vuoto: nessun QSO da passare" : "Tutti i QSO del log sono già passati come QTC");
        return false;
    }

    void Warn(string t) { _info.Text = "⚠ " + t; _info.Res(TextBlock.ForegroundProperty, "YaDupeText"); }

    void Transmit()
    {
        var s = _w.Session; if (s == null) return;
        // mai in aria una serie vuota: senza righe si preparano, e si trasmette al clic dopo, quando si sono viste
        if (Filled().Count == 0)
        {
            if (Prepare()) _w.Toast($"Serie {_group.Text} per {With} pronta: controllala e premi di nuovo «Manda tutto»");
            return;
        }
        if (Aired && !MayAir()) return;   // prima di chi è la serie
        if (QtcSeries.Check(s.Engine, s.Qtcs, true, With, _group.Text ?? "", Data()).Error is { } err) { Warn(err); return; }
        if (!MayAir()) return;
        _prepared = "";   // trasmessa: cambiando nominativo non si rifà
        _w.SendQtcText(QtcRules.SendText((_group.Text ?? "").Trim(), Filled().Select(Row), newLines: _w.CurrentMode == Mode.RTTY) + _w.QtcClosing);
        for (int i = 0; i < 10; i++) if (!Empty(i)) _state[i] = 2;
        PaintAll();
        _save.Focus();
    }

    // ---------------------------------------------------------------- ripetizioni
    bool Empty(int i) => Row(_lines[i]) is { Time.Length: 0, Call.Length: 0, Nr.Length: 0 };
    List<int> Marked() => Enumerable.Range(0, 10).Where(i => _side[i].Mark.IsChecked == true).ToList();
    int Expected() => System.Text.RegularExpressions.Regex.Match(_group.Text ?? "", @"/\s*(\d{1,2})") is { Success: true } g ? Math.Clamp(int.Parse(g.Groups[1].Value), 1, 10) : 10;
    /// <summary>Righe della serie ancora vuote, sbagliate o da controllare.</summary>
    List<int> Missing() => Enumerable.Range(0, Expected()).Where(i => _state[i] == 1 || RowError(i) != null).ToList();

    void ShowSome()
    {
        var m = Marked();
        _some.Content = (_send ? "Manda scelte" : m.Count > 0 ? "AGN scelte" : "AGN mancanti");
        _some.IsEnabled = !_send || m.Count > 0;
        ToolTip.SetTip(_some, _send ? "Ripete insieme le righe scelte col loro numero" : "Chiede insieme le righe scelte; senza scelta, quelle vuote, sbagliate o gialle. Tasto destro: cambia il messaggio");
    }

    void SendHeader()
    {
        if (QtcRules.ParseGroup(_group.Text ?? "") == null) { Warn("Serie: scrivi «numero/righe», es. 12/7"); return; }
        if (Filled().Count == 0 ? !MayBegin() : !MayAir()) return;
        var g = (_group.Text ?? "").Trim();
        _w.SendQtcText(_w.CurrentMode == Mode.SSB ? $"QTC {g}" : QtcRules.SendHeader(g, _w.CurrentMode == Mode.RTTY));
        if (_w.CurrentMode != Mode.RTTY) FocusNext(-1);
    }

    void SendRows(IReadOnlyList<int> rows)
    {
        foreach (var i in rows) if (RowError(i) is { } e) { Warn($"Riga {i + 1}: {e.Text}"); return; }
        if (rows.Count == 0 || !MayAir()) return;
        _prepared = "";
        bool ry = _w.CurrentMode == Mode.RTTY;
        _w.SendQtcText(string.Join(ry ? "{CR}" : " ", rows.Select(i => QtcRules.SendLine(Row(_lines[i]), ry))));
        foreach (var i in rows) { _state[i] = 2; _side[i].Mark.IsChecked = false; Paint(i); }
    }

    void AskRows(IReadOnlyList<int> rows)
    {
        if (rows.Count == 0) { _w.Toast("Nessuna riga da chiedere: sono tutte a posto"); return; }
        _awaiting.Clear(); _awaiting.AddRange(rows);
        foreach (var i in rows) { _side[i].Mark.IsChecked = false; if (!Empty(i)) _state[i] = 1; Paint(i); }
        _w.SendQtcMessage(QtcMsg.AgnRows, string.Join(" ", rows.Select(i => i + 1)));
        if (_w.CurrentMode != Mode.RTTY) _lines[rows[0]].t.Focus();
    }

    void AskHeader()
    {
        if (_w.Session is { } s) SuggestGroup(s);
        _w.SendQtcMessage(QtcMsg.AgnHeader);
        if (_w.CurrentMode != Mode.RTTY) { _group.Focus(); _group.CaretIndex = 0; }
    }

    void AskAll()
    {
        SetRows(null); _reader.Reset();
        if (_w.Session is { } s) SuggestGroup(s);
        _w.SendQtcMessage(QtcMsg.AgnAll);
        Avalonia.Threading.Dispatcher.UIThread.Post(FocusStart, Avalonia.Threading.DispatcherPriority.Background);
    }

    /// <summary>Colore di ogni casella come in N1MM: rosso vuota, giallo sbagliata o da controllare, verde quando il dato è congruente
    /// (ora valida, forma da nominativo, numero), in invio e in ricezione; le righe oltre la serie restano spente.</summary>
    void Paint(int i)
    {
        bool beyond = i >= Expected() && Empty(i), empty = Empty(i);
        var r = Row(_lines[i]);
        if (_state[i] == 2 && _when[i] == default) _when[i] = DateTime.UtcNow; else if (empty) _when[i] = default;
        if (Receiving) _rx.Touch(); else if (Aired) _sx.Touch();
        void Box(TextBox tb, string v, bool ok)
        {
            var b = beyond || (_send && empty) ? null : v.Length == 0 ? RowRed : !ok || (!_send && _state[i] == 1) ? RowYellow : RowGreen;
            // risorse del tema Fluent: il colore resta anche col cursore dentro o il mouse sopra
            foreach (var k in new[] { "TextControlBackground", "TextControlBackgroundFocused", "TextControlBackgroundPointerOver" })
                if (b == null) tb.Resources.Remove(k); else tb.Resources[k] = b;
            tb.Opacity = beyond ? 0.45 : 1;
        }
        Box(_lines[i].t, r.Time, QtcSeries.GoodTime(r.Time)); bool unknown = !_send && r.Call.Length > 2 && _w.Services?.KnowsCall(r.Call) == false && _w.Session?.Log.Any(q => q.Call == r.Call) != true;
        Box(_lines[i].c, r.Call, QtcNet.LooksLikeCall(r.Call) && !unknown);
        ToolTip.SetTip(_lines[i].c, unknown ? "Mai visto: non è in MASTER.SCP né nel log. Se è giusto, la riga si salva lo stesso" : null); Box(_lines[i].n, r.Nr, r.Nr.Length <= 5 && r.Nr.All(char.IsDigit));
        if (_send) _side[i].Act.Content = $"Manda {i + 1}" + (_state[i] == 2 ? " ✓" : "");
        _side[i].Act.IsEnabled = _side[i].Mark.IsEnabled = !beyond && !(_send && empty);
        _side[i].Ok.IsEnabled = !empty;
    }
    // semitrasparenti: vanno bene coi temi chiari e scuri
    static readonly IBrush RowRed = new SolidColorBrush(Color.FromArgb(0x38, 0xFF, 0x40, 0x40)), RowYellow = new SolidColorBrush(Color.FromArgb(0x70, 0xFF, 0xC0, 0x00)), RowGreen = new SolidColorBrush(Color.FromArgb(0x50, 0x30, 0xC0, 0x60));
    void PaintAll() { for (int i = 0; i < 10; i++) Paint(i); ShowSome(); }

    static (string Time, string Call, string Nr) Row((TextBox t, TextBox c, TextBox n) l) => ((l.t.Text ?? "").Trim(), (l.c.Text ?? "").Trim().ToUpperInvariant(), (l.n.Text ?? "").Trim());

    /// <summary>Invio sul numero. Ricezione: riga a posto → roger (CW e SSB) e riga dopo. Trasmissione: manda quella riga.</summary>
    void RowDone(int i)
    {
        if (RowError(i) is { } e) { Warn($"Riga {i + 1}: {e.Text}"); e.Box.Focus(); return; }
        bool voice = _w.CurrentMode is Mode.SSB or Mode.FM or Mode.AM;
        if (_send)
        {
            if (!voice) SendRows(new[] { i }); else if (MayAir()) { _state[i] = 2; Paint(i); }   // in fonia la riga l'ha letta l'operatore
            if (!Aired || _sx.Busy) return;   // niente è partito: resta scritto il perché
        }
        else
        {
            _state[i] = 2; _awaiting.Remove(i); Paint(i);
            if (voice || _w.CurrentMode == Mode.CW) _w.SendQtcMessage(QtcMsg.Roger);
        }
        Refresh();
        // la prossima riga da scrivere (in ricezione salta quelle già a posto)
        FocusNext(i);
    }

    void FocusNext(int i)
    {
        bool Todo(int j) => _send ? !Empty(j) && _state[j] != 2 : Error(j) != null || _state[j] == 1;
        int rows = Expected(), next = Enumerable.Range(0, rows).FirstOrDefault(j => j > i && Todo(j), -1);
        if (next < 0) next = Enumerable.Range(0, rows).FirstOrDefault(Todo, -1);
        if (next < 0) _save.Focus(); else if (_send) _lines[next].n.Focus(); else _lines[next].t.Focus();
    }

    (string Text, TextBox Box)? RowError(int i)
    {
        var t = (_lines[i].t.Text ?? "").Trim();
        if (t.Length == 3 && t.All(char.IsDigit)) { _filling = true; _lines[i].t.Text = "0" + t; _filling = false; }
        return Error(i);
    }

    /// <summary>Cosa manca alla riga, senza toccarla (si chiama anche mentre si scrive).</summary>
    (string Text, TextBox Box)? Error(int i)
    {
        var l = _lines[i]; var r = Row(l);
        return QtcSeries.RowError(new QtcRowData(r.Time, r.Call, r.Nr)) is { } e ? (e.Text, e.Field == 0 ? l.t : e.Field == 1 ? l.c : l.n) : null;
    }

    void Save()
    {
        var s = _w.Session; if (s == null) return;
        if (!_send)
        {   // le righe vanno alla stazione da cui arrivano, anche se nel campo ce n'è già un'altra
            if (Filled().Count == 0) { Warn("Nessuna riga QTC compilata"); return; }
            if (s.ReadOnly) { Warn("Log in sola lettura: i QTC non si possono salvare"); return; }
            _rx.Settle(); if (_rx.Busy || Filled().Count == 0) return;   // stazione cambiata: le righe di prima sono già state sistemate
            _rx.Leave(() => { CloseNow(); _w.Wipe(); }, FocusStart);
            return;
        }
        if (s.ReadOnly) { Warn("Log in sola lettura: i QTC non si possono salvare"); return; }
        // anche la serie mandata va alla stazione a cui è stata mandata, anche se nel campo ce n'è già un'altra
        var to = Aired ? _sx.Follow() : With;
        var c = QtcSeries.Check(s.Engine, s.Qtcs, true, to, _group.Text ?? "", Data());
        if (c.Error is { } err) { Warn(err); return; }
        if (!Aired && !MayAir()) return;   // letta a voce, o mandata a mano: da adesso è una serie mandata
        _sx.Store(c, () =>
        {
            _autoCall = "";
            CloseNow(); _txRows = null; _txGroup = "";
            if (With == to) _w.Wipe();   // un'altra stazione già scritta nel campo resta
        });
    }

    /// <summary>Clic su una riga del testo ricevuto: la legge tutta. Vero se conteneva qualcosa dei QTC.</summary>
    public bool AcceptLine(string text)
    {
        if (!Receiving || string.IsNullOrWhiteSpace(text)) return false;
        _rx.Settle(); if (_rx.Busy) return true;
        var rows = QtcNet.Find(text, _w.IsKnownCall);
        var head = QtcRules.ParseHeader(text);
        Put(rows, head);
        return rows.Count > 0 || head != null;
    }

    /// <summary>Testo decodificato man mano (RTTY): la rete cerca le righe, che entrano appena finite.</summary>
    public void Feed(string chars)
    {
        if (!Receiving) return;
        if (_rx.Busy) { if (_late.Length < 4000) _late.Append(chars); return; }
        _reader.Known = _w.IsKnownCall;
        var (rows, head) = _reader.Feed(chars);
        if (rows.Count > 0 || head != null) Put(rows, head);
    }

    /// <summary>Deciso di chi sono le righe: entra il testo arrivato intanto.</summary>
    void Drain() { var t = _late.ToString(); _late.Clear(); if (t.Length > 0) Feed(t); }

    void Put(List<QtcHit> rows, (int Serial, int Count)? head)
    {
        if (head is { } h && h.Count is >= 1 and <= 10 && QtcRules.ParseGroup(_group.Text ?? "") == null) { _group.Text = $"{h.Serial}/{h.Count}"; PaintAll(); }
        foreach (var r in rows)
        {
            var v = (r.Time, r.Call, r.Nr);
            int Same(int i) { var x = Row(_lines[i]); return Empty(i) ? 0 : (x.Time == r.Time ? 1 : 0) + (x.Call == r.Call ? 1 : 0) + (x.Nr == r.Nr ? 1 : 0); }
            int at = Enumerable.Range(0, 10).FirstOrDefault(i => Same(i) == 3, -1);
            if (at >= 0)
            {   // ripetuta uguale: una riga dubbia letta pulita, o due volte uguale, è a posto
                _state[at] = 2; _awaiting.Remove(at); Paint(at); continue;
            }
            // chiesta daccapo → al suo posto; altrimenti quella dubbia che le somiglia; altrimenti la prima libera della serie
            if (_awaiting.Count > 0) at = _awaiting.OrderByDescending(Same).First();
            else at = Enumerable.Range(0, 10).FirstOrDefault(i => _state[i] == 1 && Same(i) == 2, -1);
            if (at >= 0 && !r.Sure && Error(at) == null && !_awaiting.Contains(at)) continue;
            if (at < 0 && Enumerable.Range(0, 10).FirstOrDefault(i => !Empty(i) && QtcRules.SameQtc(Row(_lines[i]), v), -1) is >= 0 and var twin)
            {   // lo stesso QTC riletto con un dato diverso: non prende il posto di un altro, la riga diventa da controllare
                if (_w.IsKnownCall(r.Call) && !_w.IsKnownCall(Row(_lines[twin]).Call)) at = twin; else { _state[twin] = 1; Paint(twin); continue; }
            }
            if (at < 0) at = Enumerable.Range(0, Expected()).FirstOrDefault(Empty, -1);
            if (at < 0) break;
            _awaiting.Remove(at);
            _filling = true; _lines[at].t.Text = v.Time; _lines[at].c.Text = v.Call; _lines[at].n.Text = v.Nr; _filling = false;
            // letta pulita, o corretta dalla rete ma completa e di una stazione nota: congruente (verde); altrimenti da controllare (gialla)
            _state[at] = r.Sure || (r.Time.Length > 0 && r.Nr.Length > 0 && _w.IsKnownCall(r.Call)) ? 2 : 1; Paint(at);
        }
        ShowSome();
    }
}

/// <summary>Messaggi della sessione QTC: stanno fra le macro come F13–F19 (testo per CW e RTTY, file WAV per la fonia).</summary>
public static class QtcMsg
{
    public const int Roger = 13, AgnRows = 14, AgnHeader = 15, AgnAll = 16, Ready = 17, AskReady = 18, AskQsl = 19;
    public static string Name(int k) => k switch
    {
        Roger => "Roger QTC", AgnRows => "QTC: righe daccapo ({N} = numeri)", AgnHeader => "QTC: intestazione daccapo", AgnAll => "QTC: tutto daccapo",
        Ready => "QTC: pronto a ricevere", AskReady => "QTC: sei pronto?", AskQsl => "QTC: conferma a fine serie", EsmFlow.LocKey => "LOC?", _ => $"F{k}",
    };
}

// ------------------------------------------------------------------ Mappa VHF (griglia locatori, linee QSO, cerchi, rotore)
public sealed class MapPanel : UserControl
{
    readonly MapCanvas _canvas = new();
    readonly ComboBox _kind = new() { FontSize = 11, ItemsSource = new[] { "Locatori (VHF)", "Zone CQ", "Zone ITU", "Stati USA", "Isole IOTA" }, SelectedIndex = 0 };
    readonly CheckBox _labels = new() { Content = "Etichette", FontSize = 11, IsChecked = true }, _borders = new() { Content = "Confini", FontSize = 11, IsChecked = true },
        _sun = new() { Content = "Linea grigia", FontSize = 11, IsChecked = true }, _stations = new() { Content = "Spot", FontSize = 11, IsChecked = true };
    Settings? _s;
    public MapPanel()
    {
        _kind.SelectionChanged += (_, _) => { _canvas.Kind = (MapKind)_kind.SelectedIndex; ShowSwitches(); _canvas.InvalidateVisual(); };
        ToolTip.SetTip(_labels, "Nomi dei quadrati dei locatori (JN70…) sulla mappa");
        ToolTip.SetTip(_borders, "Coste e confini di Stato");
        _labels.IsCheckedChanged += (_, _) => { _canvas.ShowLabels = _labels.IsChecked == true; if (_s != null) { _s.MapLocatorLabels = _canvas.ShowLabels; _s.Save(); } _canvas.InvalidateVisual(); };
        _borders.IsCheckedChanged += (_, _) => { _canvas.ShowBorders = _borders.IsChecked == true; if (_s != null) { _s.MapBorders = _canvas.ShowBorders; _s.Save(); } _canvas.InvalidateVisual(); };
        ToolTip.SetTip(_sun, "Giorno, crepuscolo e notte adesso; la linea gialla è l'alba e il tramonto. Calcolata dal programma, si aggiorna ogni minuto");
        ToolTip.SetTip(_stations, "Stazioni degli spot sulla banda in uso, dai 50 MHz in su: cluster e, in viola, chat ON4KST. Solo chi ha un locatore certo; segno vuoto = si sa solo il quadrato. Un clic porta la stazione nel campo, se la riga è vuota");
        _sun.IsCheckedChanged += (_, _) => { _canvas.ShowSun = _sun.IsChecked == true; if (_s != null) { _s.MapGrayLine = _canvas.ShowSun; _s.Save(); } _canvas.InvalidateVisual(); };
        _stations.IsCheckedChanged += (_, _) => { _canvas.ShowStations = StationsStale = _stations.IsChecked == true; if (_s != null) { _s.MapSpots = _canvas.ShowStations; _s.Save(); } _canvas.InvalidateVisual(); };
        _canvas.StationClicked += c => StationClicked?.Invoke(c);
        // riquadro stretto: gli interruttori vanno su due righe invece di finire fuori
        var right = new WrapPanel { Children = { _labels, _borders, _sun, _stations, _kind } };
        foreach (var c in right.Children) c.Margin = new Thickness(8, 0, 0, 0);
        ShowSwitches();
        Content = Ui.Panel("Mappa", _canvas, right, manualChapter: 3);
    }

    public event Action<string>? StationClicked;
    /// <summary>Solo gli interruttori che servono alla mappa scelta.</summary>
    void ShowSwitches() { _labels.IsVisible = _stations.IsVisible = Kind == MapKind.Locators; _sun.IsVisible = _canvas.IsWorld; StationsStale = true; }
    /// <summary>La mappa si vede: con un'altra scheda davanti non si prepara niente.</summary>
    public bool OnScreen => TopLevel.GetTopLevel(this) != null && IsEffectivelyVisible;
    public bool WantsStations => Kind == MapKind.Locators && _canvas.ShowStations;
    /// <summary>Stazioni da rifare al prossimo secondo.</summary>
    public bool StationsStale { get; private set; } = true;
    public void SetStations(IReadOnlyList<MapStation> l, bool more) { StationsStale = more; if (_canvas.Stations.SequenceEqual(l)) return; _canvas.Stations = l; _canvas.InvalidateVisual(); }
    public void SunTick(DateTime utc) => _canvas.SunTick(utc);
    /// <summary>Le scelte della mappa (etichette, confini, linea grigia, spot) restano nelle impostazioni.</summary>
    public void Bind(Settings s)
    {
        _labels.IsChecked = s.MapLocatorLabels; _borders.IsChecked = s.MapBorders;
        _canvas.ShowLabels = s.MapLocatorLabels; _canvas.ShowBorders = s.MapBorders;
        _sun.IsChecked = _canvas.ShowSun = s.MapGrayLine; _stations.IsChecked = _canvas.ShowStations = s.MapSpots;
        _s = s;
    }
    public MapKind Kind { get => _canvas.Kind; set => _kind.SelectedIndex = (int)value; }
    public void Update(ContestSession s, string myLoc) { _canvas.Log = s.Log; _canvas.MyLoc = myLoc; _canvas.InvalidateVisual(); }
    public void SetSectors(IReadOnlyList<RotorSector> l) { if (_canvas.Sectors.SequenceEqual(l)) return; _canvas.Sectors = l; _canvas.InvalidateVisual(); }
    public void SetRotors(IReadOnlyList<RotorLobe> l) { if (_canvas.Rotors.SequenceEqual(l)) return; _canvas.Rotors = l; _canvas.InvalidateVisual(); }
    public void SetSpots(IEnumerable<(string call, string loc)> spots) { _canvas.Spots = spots.ToList(); _canvas.InvalidateVisual(); }
    /// <summary>Zone del nominativo in inserimento (evidenziate sulla mappa delle zone).</summary>
    public void SetCurrent(int cqZone, int ituZone) { if (_canvas.CurCq == cqZone && _canvas.CurItu == ituZone) return; _canvas.CurCq = cqZone; _canvas.CurItu = ituZone; _canvas.InvalidateVisual(); }
}

public enum MapKind { Locators, CqZones, ItuZones, UsStates, IotaIslands }

/// <summary>I 50 stati USA (Natural Earth 1:50m admin-1, pubblico dominio; Alaska e Hawaii nel riquadro in basso).</summary>
public sealed class UsStateMap
{
    public sealed record State(string Code, string Name, double LabelLon, double LabelLat, double CenterLon, double CenterLat, List<List<(double lon, double lat)>> Rings);
    public List<State> States { get; } = new();
    static UsStateMap? _map; static bool _tried;
    public static UsStateMap? Map { get { if (!_tried) { _tried = true; _map = Load(); } return _map; } }
    public static readonly HashSet<string> Codes = new(StringComparer.OrdinalIgnoreCase);

    static UsStateMap? Load()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "data", "maps", "usstates.json");
            if (!File.Exists(path)) return null;
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            var m = new UsStateMap();
            foreach (var st in doc.RootElement.GetProperty("states").EnumerateArray())
            {
                var lab = st.GetProperty("label");
                var rings = st.GetProperty("rings").EnumerateArray().Select(r => r.EnumerateArray().Select(pt => (pt[0].GetDouble(), pt[1].GetDouble())).ToList()).ToList();
                var code = st.GetProperty("code").GetString() ?? "";
                var cen = st.TryGetProperty("center", out var c) ? c : lab;
                m.States.Add(new State(code, st.GetProperty("name").GetString() ?? "", lab[0].GetDouble(), lab[1].GetDouble(), cen[0].GetDouble(), cen[1].GetDouble(), rings));
                Codes.Add(code);
            }
            return m;
        }
        catch (Exception ex) { Diagnostics.Write("Mappa stati USA", ex); return null; }
    }
}

/// <summary>Confini delle zone CQ e ITU (GeoJSON di HB9HIL, licenza MIT, semplificati).</summary>
/// <summary>Coste e confini di Stato (Natural Earth 1:50m, pubblico dominio) per la mappa dei locatori.</summary>
public sealed class BorderMap
{
    public sealed record Line(bool Coast, float[] Pts, float MinLon, float MaxLon, float MinLat, float MaxLat);
    public List<Line> Lines { get; } = new();
    static BorderMap? _map; static bool _tried;
    public static BorderMap? Map { get { if (!_tried) { _tried = true; _map = Load(); } return _map; } }

    static BorderMap? Load()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "data", "maps", "borders.json");
            if (!File.Exists(path)) return null;
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            var m = new BorderMap();
            foreach (var l in doc.RootElement.GetProperty("lines").EnumerateArray())
            {
                var pts = l.GetProperty("p").EnumerateArray().Select(v => (float)v.GetDouble()).ToArray();
                float a = float.MaxValue, b = float.MinValue, c = float.MaxValue, d = float.MinValue;
                for (int i = 0; i + 1 < pts.Length; i += 2) { a = Math.Min(a, pts[i]); b = Math.Max(b, pts[i]); c = Math.Min(c, pts[i + 1]); d = Math.Max(d, pts[i + 1]); }
                m.Lines.Add(new Line(l.GetProperty("k").GetString() == "coast", pts, a, b, c, d));
            }
            return m;
        }
        catch (Exception ex) { Diagnostics.Write("Mappa confini", ex); return null; }
    }
}

public sealed class ZoneMap
{
    public sealed record Zone(int Number, string Name, double LabelLat, double LabelLon, List<List<(double lon, double lat)>> Rings);
    public List<Zone> Zones { get; } = new();
    static ZoneMap? _cq, _itu;
    public static ZoneMap? Cq => _cq ??= Load("cqzones.geojson");
    public static ZoneMap? Itu => _itu ??= Load("ituzones.geojson");

    static ZoneMap? Load(string file)
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "data", "maps", file);
            if (!File.Exists(path)) return null;
            using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));
            var m = new ZoneMap();
            foreach (var f in doc.RootElement.GetProperty("features").EnumerateArray())
            {
                var pr = f.GetProperty("properties");
                var lab = pr.GetProperty("label");
                var rings = new List<List<(double, double)>>();
                foreach (var r in f.GetProperty("geometry").GetProperty("coordinates").EnumerateArray())
                    rings.Add(r.EnumerateArray().Select(pt => (pt[0].GetDouble(), pt[1].GetDouble())).ToList());
                m.Zones.Add(new Zone(pr.GetProperty("zone").GetInt32(), pr.GetProperty("name").GetString() ?? "", lab[0].GetDouble(), lab[1].GetDouble(), rings));
            }
            return m;
        }
        catch (Exception ex) { Diagnostics.Write("Mappa zone " + file, ex); return null; }
    }
}

public sealed partial class MapCanvas : Control
{
    public IReadOnlyList<Qso> Log { get; set; } = Array.Empty<Qso>();
    public string MyLoc { get; set; } = "";
    public IReadOnlyList<RotorLobe> Rotors { get; set; } = Array.Empty<RotorLobe>();
    /// <summary>Settori vietati, in rosso.</summary>
    public IReadOnlyList<RotorSector> Sectors { get; set; } = Array.Empty<RotorSector>();
    internal static readonly IBrush Forbidden = new SolidColorBrush(Color.Parse("#E5484D"), 0.25);
    /// <summary>Spicchio da <paramref name="c"/>, fatto di tratti di 5°: va bene anche molto più grande della finestra.</summary>
    internal static StreamGeometry Wedge(Point c, RotorSector s, double r)
    {
        var geo = new StreamGeometry();
        using var g = geo.Open();
        g.BeginFigure(c, true);
        int n = Math.Max(1, (int)Math.Ceiling(s.Width / 5));
        for (int i = 0; i <= n; i++) { double a = (s.From + s.Width * i / n) * Math.PI / 180; g.LineTo(c + new Point(r * Math.Sin(a), -r * Math.Cos(a))); }
        g.EndFigure(true);
        return geo;
    }
    public List<(string call, string loc)> Spots { get; set; } = new();

    public MapKind Kind { get; set; }
    /// <summary>Coste e confini di Stato sulla mappa dei locatori.</summary>
    public bool ShowBorders { get; set; } = true;
    /// <summary>Nomi dei quadrati dei locatori (se c'è posto).</summary>
    public bool ShowLabels { get; set; } = true;
    public int CurCq { get; set; }
    public int CurItu { get; set; }

    // mappa dei locatori: trascinando col mouse si ricentra, la rotella cambia lo zoom (verso il punto sotto il mouse),
    // doppio clic = di nuovo centrata su di me
    double _zoom = 1, _panLon, _panLat, _kx = 1, _ky = 1, _lon0, _lat1;
    Point? _drag;
    // clic su un pallino: dettagli del QSO per 15 secondi
    readonly List<(Point P, Qso Q)> _dots = new();
    Qso? _info; Point _infoAt; DispatcherTimer? _infoTimer;

    public MapCanvas()
    {
        Cursor = new Cursor(StandardCursorType.SizeAll);
        ToolTip.SetTip(this, "Trascina per spostare la mappa · rotella = zoom · doppio clic = di nuovo centrata sul tuo locatore");
        PointerPressed += (_, e) =>
        {
            if (Kind != MapKind.Locators || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            var at = e.GetPosition(this);
            if (ClickStation(at)) { e.Handled = true; return; }
            var hit = _dots.Where(d => Math.Abs(d.P.X - at.X) <= 7 && Math.Abs(d.P.Y - at.Y) <= 7)
                           .OrderBy(d => Math.Abs(d.P.X - at.X) + Math.Abs(d.P.Y - at.Y)).Select(d => (Qso?)d.Q).FirstOrDefault();
            if (hit != null)
            {
                _info = hit; _infoAt = at;
                _infoTimer?.Stop();
                _infoTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
                _infoTimer.Tick += (_, _) => { _infoTimer?.Stop(); _info = null; InvalidateVisual(); };
                _infoTimer.Start();
                InvalidateVisual(); return;
            }
            _drag = at; e.Pointer.Capture(this);
        };
        PointerReleased += (_, e) => { _drag = null; e.Pointer.Capture(null); };
        PointerMoved += (_, e) =>
        {
            if (_drag is not { } d) return;
            var p = e.GetPosition(this);
            _panLon -= (p.X - d.X) / _kx; _panLat += (p.Y - d.Y) / _ky;
            _drag = p; InvalidateVisual();
        };
        PointerWheelChanged += (_, e) =>
        {
            if (Kind != MapKind.Locators) return;
            var p = e.GetPosition(this);
            // il punto sotto il mouse resta fermo
            double lon = _lon0 + p.X / _kx, lat = _lat1 - p.Y / _ky;
            double nz = Math.Clamp(_zoom * (e.Delta.Y > 0 ? 1.25 : 0.8), 0.25, 12);
            double f = nz / _zoom; _zoom = nz;
            double nkx = _kx * f, nky = _ky * f;
            double nlon0 = lon - p.X / nkx, nlat1 = lat + p.Y / nky;
            // ricalcolo diretto del centro: il centro nuovo è a metà della vista nuova
            var (mlon, mlat) = Locator.IsValid(MyLoc) ? Locator.Center(MyLoc) : (0.0, 0.0);
            _panLon = nlon0 + Bounds.Width / nkx / 2 - mlon;
            _panLat = nlat1 - Bounds.Height / nky / 2 - mlat;
            e.Handled = true; InvalidateVisual();
        };
        DoubleTapped += (_, _) => { _zoom = 1; _panLon = _panLat = 0; InvalidateVisual(); };
    }

    public override void Render(DrawingContext ctx)
    {
        if (Kind == MapKind.UsStates) { RenderUsStates(ctx); return; }
        if (Kind == MapKind.IotaIslands) { RenderIota(ctx); return; }
        if (Kind != MapKind.Locators) { RenderZones(ctx); return; }
        var b = Bounds;
        ctx.FillRectangle(Themes.Brush("YaMapBg"), new Rect(b.Size));
        if (!Locator.IsValid(MyLoc)) { DrawText(ctx, "Imposta il tuo locatore in Impostazioni › Stazione", new Point(12, 12), 12, Themes.Brush("YaMapTextStrong")); return; }
        var (mlon, mlat) = Locator.Center(MyLoc);
        // una sola scala in km per X e Y (la longitudine si stringe con cos(lat)): i cerchi delle distanze restano cerchi.
        // Vista di almeno ±13° di longitudine o ±6,5° di latitudine attorno a me, secondo la forma del riquadro.
        double cosLat = Math.Max(0.2, Math.Cos(mlat * Math.PI / 180));
        double ky = Math.Min(b.Width / (26 * cosLat), b.Height / 13) * _zoom;   // pixel per grado di latitudine
        double kx = ky * cosLat;                                         // pixel per grado di longitudine
        double spanLon = b.Width / kx, spanLat = b.Height / ky;
        double lon0 = mlon + _panLon - spanLon / 2, lat1 = Math.Clamp(mlat + _panLat, -85, 85) + spanLat / 2;
        _kx = kx; _ky = ky; _lon0 = lon0; _lat1 = lat1;
        Point P(double lon, double lat) => new((lon - lon0) * kx, (lat1 - lat) * ky);
        var grid = new Pen(Themes.Brush("YaMapGrid"), 0.6);
        var worked = Log.Where(q => q.Counts).Select(q => q.Exch(2).Length >= 4 ? q.Exch(2)[..4] : q.RcvdExch.FirstOrDefault(x => Locator.IsValid(x) && x.Length >= 4)?[..4]).Where(x => x != null).ToHashSet();
        for (double lo = Math.Floor(lon0 / 2) * 2; lo < lon0 + spanLon; lo += 2)
            for (double la = Math.Max(-90, Math.Floor(lat1 - spanLat)); la < Math.Min(90, lat1); la += 1)
            {
                var sq = Locator.FromLonLat(lo + 1, la + 0.5)[..4];
                var r = new Rect(P(lo, la + 1), P(lo + 2, la));
                ctx.DrawRectangle(worked.Contains(sq) ? Themes.Brush("YaMapWorked") : null, grid, r);
                if (ShowLabels && kx > 18) DrawText(ctx, sq, r.TopLeft + new Point(3, 2), kx > 30 ? 9 : 8, Themes.Brush("YaMapText"));
            }
        // coste e confini di Stato (solo le linee che cadono nella vista)
        if (ShowBorders && BorderMap.Map is { } bm)
        {
            var coast = new Pen(Themes.Brush("YaMapLine"), 1.1);
            var border = new Pen(Themes.Brush("YaMapLine2"), 0.8, new DashStyle(new double[] { 5, 3 }, 0));
            double vLon1 = lon0 + spanLon, vLat0 = lat1 - spanLat;
            foreach (var ln in bm.Lines)
            {
                if (ln.MaxLon < lon0 || ln.MinLon > vLon1 || ln.MaxLat < vLat0 || ln.MinLat > lat1) continue;
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(P(ln.Pts[0], ln.Pts[1]), false);
                    for (int i = 2; i + 1 < ln.Pts.Length; i += 2) g.LineTo(P(ln.Pts[i], ln.Pts[i + 1]));
                }
                ctx.DrawGeometry(null, ln.Coast ? coast : border, geo);
            }
        }
        var me = P(mlon, mlat);
        var ring = new Pen(Themes.Brush("YaMapLine2", 0.7), 1, new DashStyle(new double[] { 4, 4 }, 0));
        foreach (var km in new[] { 250, 500, 750, 1000 })
        {
            double rx = km / (111.2 * Math.Cos(mlat * Math.PI / 180)) * kx, ry = km / 111.2 * ky;
            ctx.DrawEllipse(null, ring, me, rx, ry);
            DrawText(ctx, $"{km} km", me + new Point(rx * 0.71 + 3, -ry * 0.71 - 12), 10, Themes.Brush("YaMapText"));
        }
        foreach (var s in Sectors) ctx.DrawGeometry(Forbidden, null, Wedge(me, s, Math.Max(b.Width, b.Height) * 1.5));
        foreach (var lobe in Rotors)
        {
            double L = Math.Max(b.Width, b.Height) * 1.5;
            Point D(double a) => me + new Point(L * Math.Sin(a * Math.PI / 180), -L * Math.Cos(a * Math.PI / 180));
            double h = lobe.Width / 2;
            var geo = new StreamGeometry();
            using (var g = geo.Open())
                foreach (var az in lobe.Bidirectional ? new[] { lobe.Az, lobe.Az + 180 } : new[] { lobe.Az })
                { g.BeginFigure(me, true); g.LineTo(D(az - h)); g.LineTo(D(az)); g.LineTo(D(az + h)); g.EndFigure(true); }
            var own = (StationBar.ColorOf(lobe.Color) as SolidColorBrush)?.Color;
            ctx.DrawGeometry(own is { } f ? new SolidColorBrush(f, 0.12) : Themes.Brush("YaMult", 0.12), new Pen(own is { } l ? new SolidColorBrush(l, 0.5) : Themes.Brush("YaMult", 0.5)), geo);
        }
        var odx = Log.Where(q => q.Counts).OrderByDescending(q => q.DistanceKm).FirstOrDefault();
        _dots.Clear();
        foreach (var q in Log.Where(q => q.Counts))
        {
            var loc = q.RcvdExch.FirstOrDefault(x => x.Length >= 4 && Locator.IsValid(x));
            if (loc == null) continue;
            var (lo, la) = Locator.Center(loc);
            var p = P(lo, la);
            var col = q == odx ? Themes.Col("YaMult") : Themes.Col("YaAccent");
            ctx.DrawLine(new Pen(new SolidColorBrush(col, 0.85), q == odx ? 2 : 1.2), me, p);
            ctx.DrawEllipse(new SolidColorBrush(col), null, p, 3.5, 3.5);
            _dots.Add((p, q));
            if (ReferenceEquals(q, _info)) _infoAt = p;
        }
        foreach (var (call, loc) in Spots)
        {
            if (!Locator.IsValid(loc)) continue;
            var (lo, la) = Locator.Center(loc);
            ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#C792EA")), 2), new Rect(P(lo, la) - new Point(4, 4), new Size(8, 8)));
        }
        DrawStations(ctx, P);
        ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2), me, 6, 6);
        DrawText(ctx, MyLoc.ToUpperInvariant(), me + new Point(9, -7), 12, Themes.Brush("YaMapTextStrong"));
        if (odx != null && odx.DistanceKm > 0) DrawText(ctx, $"ODX {odx.Call} {odx.DistanceKm} km", new Point(10, b.Height - 20), 12, Themes.Brush("YaMult"));
        if (_info is { } iq && Log.Contains(iq)) DrawQsoInfo(ctx, iq, _infoAt, b);
    }

    /// <summary>Riquadro con i dettagli del QSO cliccato sulla mappa (resta 15 s).</summary>
    void DrawQsoInfo(DrawingContext ctx, Qso q, Point at, Rect b)
    {
        var lines = new List<string>
        {
            q.Call,
            $"{q.TimeUtc:yyyy-MM-dd HH:mm} UTC · {q.Band} · {q.Mode}",
            $"inviato {q.SentExch}",
            $"ricevuto {string.Join(" ", q.RcvdExch)}",
            (q.DistanceKm > 0 ? $"{q.DistanceKm} km · " : "") + $"{q.Points} punti" + (q.Bonuses.Count > 0 ? " · bonus " + string.Join(" ", q.Bonuses) : ""),
        };
        var fts = lines.Select((l, i) => new FormattedText(Lang.T(l), System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(Ui.Mono, FontStyle.Normal, i == 0 ? FontWeight.Bold : FontWeight.Normal), i == 0 ? 14 : 11, i == 0 ? Themes.Brush("YaText") : Themes.Brush("YaText2"))).ToList();
        double w = fts.Max(f => f.Width) + 16, h = fts.Sum(f => f.Height + 2) + 12;
        double x = Math.Clamp(at.X + 12, 4, Math.Max(4, b.Width - w - 4)), y = Math.Clamp(at.Y - h - 8, 4, Math.Max(4, b.Height - h - 4));
        ctx.DrawRectangle(new SolidColorBrush(Themes.WithAlpha(Themes.Col("YaPanel"), 0xE6)), new Pen(Themes.Brush("YaMult"), 1), new Rect(x, y, w, h), 4, 4);
        double yy = y + 6;
        foreach (var f in fts) { ctx.DrawText(f, new Point(x + 8, yy)); yy += f.Height + 2; }
        ctx.DrawEllipse(null, new Pen(Themes.Brush("YaMult"), 2), at, 7, 7);
    }

    /// <summary>Planisfero con le zone CQ o ITU: zone lavorate colorate, zona del nominativo in corso evidenziata.</summary>
    /// <summary>Stati USA: quelli lavorati in verde, quello del nominativo in inserimento in giallo (dallo scambio ricevuto).</summary>
    public string CurState { get; set; } = "";

    /// <summary>Elenco IOTA ufficiale (se caricato dall'utente): lo fornisce la finestra principale.</summary>
    public static Func<YaContest.Core.Data.Iota?>? IotaProvider { get; set; }

    /// <summary>Planisfero con i gruppi IOTA: lavorati in evidenza, gli altri come puntini; conto per continente.</summary>
    void RenderIota(DrawingContext ctx)
    {
        var b = Bounds;
        ctx.FillRectangle(Themes.Brush("YaMapBg"), new Rect(b.Size));
        var db = IotaProvider?.Invoke();
        if (db == null) { DrawText(ctx, "Manca l'elenco IOTA (groups.json): Impostazioni › Banche dati", new Point(12, 12), 12, Themes.Brush("YaMapTextStrong")); return; }
        double latTop = 85, latBot = -70, w = b.Width, h = b.Height;
        double k = Math.Min(w / 360, h / (latTop - latBot));
        double ox = (w - 360 * k) / 2, oy = (h - (latTop - latBot) * k) / 2;
        Point P(double lon, double lat) => new(ox + (lon + 180) * k, oy + (latTop - Math.Clamp(lat, latBot, latTop)) * k);
        if (ShowBorders && BorderMap.Map is { } bm)
        {
            var coast = new Pen(Themes.Brush("YaMapLine"), 0.7);
            foreach (var ln in bm.Lines.Where(l => l.Coast))
            {
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(P(ln.Pts[0], ln.Pts[1]), false);
                    for (int i = 2; i + 1 < ln.Pts.Length; i += 2)
                    {
                        if (Math.Abs(ln.Pts[i] - ln.Pts[i - 2]) > 180) { g.EndFigure(false); g.BeginFigure(P(ln.Pts[i], ln.Pts[i + 1]), false); continue; }
                        g.LineTo(P(ln.Pts[i], ln.Pts[i + 1]));
                    }
                }
                ctx.DrawGeometry(null, coast, geo);
            }
        }
        DrawSun(ctx, P, latTop, latBot);
        var worked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in Log.Where(q => q.Counts))
            foreach (var x in q.RcvdExch)
                if (YaContest.Core.Data.Iota.Normalize(x) is { } r) worked.Add(r);
        var dim = Themes.Brush("YaMapText");
        var hot = Themes.Brush("YaMult");
        foreach (var g in db.Groups)
        {
            var c = P((g.LonMin + g.LonMax) / 2, (g.LatMin + g.LatMax) / 2);
            if (worked.Contains(g.Ref)) ctx.DrawEllipse(hot, null, c, 4, 4);
            else ctx.DrawEllipse(dim, null, c, 1.2, 1.2);
        }
        var parts = new[] { "EU", "AF", "AS", "NA", "OC", "SA", "AN" }
            .Select(cn => $"{cn} {worked.Count(r => r.StartsWith(cn + "-"))}/{db.Groups.Count(g => g.Ref.StartsWith(cn + "-"))}");
        DrawText(ctx, $"Gruppi IOTA lavorati: {worked.Count} · " + string.Join("  ", parts), new Point(8, b.Height - 20), 12, hot);
    }

    void RenderUsStates(DrawingContext ctx)
    {
        var b = Bounds;
        ctx.FillRectangle(Themes.Brush("YaMapBg"), new Rect(b.Size));
        var map = UsStateMap.Map;
        if (map == null) { DrawText(ctx, "File degli stati USA non trovato (data/maps/usstates.json)", new Point(12, 12), 12, Themes.Brush("YaMapTextStrong")); return; }
        // equirettangolare con la longitudine stretta a 38° N: da −125 a −66 di longitudine, da 22 a 50 di latitudine
        double lonL = -126, lonR = -65, latT = 50, latB = 22, cx = Math.Cos(38 * Math.PI / 180);
        double k = Math.Min(b.Width / ((lonR - lonL) * cx), b.Height / (latT - latB));
        double ox = (b.Width - (lonR - lonL) * cx * k) / 2, oy = (b.Height - (latT - latB) * k) / 2;
        Point P(double lon, double lat) => new(ox + (lon - lonL) * cx * k, oy + (latT - lat) * k);
        var worked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var q in Log.Where(q => q.Counts))
            foreach (var x in q.RcvdExch)
                if (x.Length == 2 && UsStateMap.Codes.Contains(x)) worked.Add(x);
        var border = new Pen(Themes.Brush("YaMapLine"), 0.8);
        var fillW = Themes.Brush("YaMapWorked");
        var fillCur = Themes.Brush("YaMult", 0.45);
        foreach (var st in map.States)
            foreach (var r in st.Rings)
            {
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(P(r[0].lon, r[0].lat), true);
                    for (int i = 1; i < r.Count; i++) g.LineTo(P(r[i].lon, r[i].lat));
                    g.EndFigure(true);
                }
                ctx.DrawGeometry(st.Code.Equals(CurState, StringComparison.OrdinalIgnoreCase) ? fillCur : worked.Contains(st.Code) ? fillW : null, border, geo);
            }
        var lead = new Pen(Themes.Brush("YaMapLine2"), 0.6);
        // stati piccoli (nord-est): la sigla sta fuori, a destra in colonna, con una linea fino allo stato
        var small = map.States.Where(st => st.Rings.Sum(r => r.Count) > 0 && st.CenterLon > -80 && st.CenterLat > 37 && st.Code is "VT" or "NH" or "MA" or "RI" or "CT" or "NJ" or "DE" or "MD").OrderByDescending(st => st.CenterLat).ToList();
        double colX = P(-67.5, 0).X + 14, y0 = P(0, 45.5).Y;
        foreach (var st in map.States)
        {
            IBrush brush = worked.Contains(st.Code) ? Themes.Brush("YaMapTextStrong") : Themes.Brush("YaMapText");
            int si = small.IndexOf(st);
            if (si >= 0)
            {
                var at = new Point(colX, y0 + si * 15);
                ctx.DrawLine(lead, P(st.CenterLon, st.CenterLat), at + new Point(-2, 6));
                DrawText(ctx, st.Code, at, 9, brush);
            }
            else DrawText(ctx, st.Code, P(st.CenterLon, st.CenterLat) - new Point(7, 7), k > 18 ? 11 : 9, brush);
        }
        DrawText(ctx, $"Stati lavorati: {worked.Count}/50", new Point(8, b.Height - 20), 12, Themes.Brush("YaMult"));
    }

    void RenderZones(DrawingContext ctx)
    {
        var b = Bounds;
        ctx.FillRectangle(Themes.Brush("YaMapBg"), new Rect(b.Size));
        bool cq = Kind == MapKind.CqZones;
        var map = cq ? ZoneMap.Cq : ZoneMap.Itu;
        if (map == null) { DrawText(ctx, "File delle zone non trovato (data/maps)", new Point(12, 12), 12, Themes.Brush("YaMapTextStrong")); return; }
        // proiezione equirettangolare, latitudini da -60 a +85 (le zone polari restano visibili ai bordi)
        double latTop = 85, latBot = -60, w = b.Width, h = b.Height;
        double k = Math.Min(w / 360, h / (latTop - latBot));
        double ox = (w - 360 * k) / 2, oy = (h - (latTop - latBot) * k) / 2;
        Point P(double lon, double lat) => new(ox + (lon + 180) * k, oy + (latTop - Math.Clamp(lat, latBot, latTop)) * k);
        var worked = new HashSet<int>();
        foreach (var q in Log.Where(q => q.Counts))
        {
            int z = cq ? q.CqZone : q.ItuZone;
            if (z <= 0) z = q.RcvdExch.Select(x => int.TryParse(x, out var n) ? n : 0).FirstOrDefault(n => n > 0 && n <= (cq ? 40 : 90));
            if (z > 0) worked.Add(z);
        }
        int cur = cq ? CurCq : CurItu;
        var border = new Pen(Themes.Brush("YaMapLine"), 0.8);
        var fillW = Themes.Brush("YaMapWorked");
        var fillCur = Themes.Brush("YaMult", 0.45);
        foreach (var z in map.Zones)
        {
            foreach (var r in z.Rings)
            {
                if (r.Count < 3) continue;
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(P(r[0].lon, r[0].lat), true);
                    for (int i = 1; i < r.Count; i++)
                    {
                        // un salto di oltre 180° in longitudine attraversa l'antimeridiano: si spezza il bordo
                        if (Math.Abs(r[i].lon - r[i - 1].lon) > 180) { g.EndFigure(false); g.BeginFigure(P(r[i].lon, r[i].lat), true); continue; }
                        g.LineTo(P(r[i].lon, r[i].lat));
                    }
                    g.EndFigure(true);
                }
                ctx.DrawGeometry(z.Number == cur ? fillCur : worked.Contains(z.Number) ? fillW : null, border, geo);
            }
        }
        // coste e confini di Stato anche sulle mappe delle zone (sotto i numeri)
        if (ShowBorders && BorderMap.Map is { } bm)
        {
            var coast = new Pen(Themes.Brush("YaMapLine", 0.9), 0.8);
            var state = new Pen(Themes.Brush("YaMapLine", 0.55), 0.5, new DashStyle(new double[] { 3, 2 }, 0));
            foreach (var ln in bm.Lines)
            {
                if (ln.MaxLat < latBot || ln.MinLat > latTop) continue;
                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(P(ln.Pts[0], ln.Pts[1]), false);
                    for (int i = 2; i + 1 < ln.Pts.Length; i += 2)
                    {
                        if (Math.Abs(ln.Pts[i] - ln.Pts[i - 2]) > 180) { g.EndFigure(false); g.BeginFigure(P(ln.Pts[i], ln.Pts[i + 1]), false); continue; }
                        g.LineTo(P(ln.Pts[i], ln.Pts[i + 1]));
                    }
                }
                ctx.DrawGeometry(null, ln.Coast ? coast : state, geo);
            }
        }
        DrawSun(ctx, P, latTop, latBot);   // sopra le zone lavorate, sotto i numeri
        foreach (var z in map.Zones)
        {
            var lp = P(z.LabelLon, z.LabelLat);
            DrawText(ctx, z.Number.ToString(), lp - new Point(6, 7), k > 2.5 ? 11 : 9, worked.Contains(z.Number) ? Themes.Brush("YaMapTextStrong") : Themes.Brush("YaMapText"));
        }
        if (Locator.IsValid(MyLoc))
        {
            var (mlon, mlat) = Locator.Center(MyLoc);
            ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 1.5), P(mlon, mlat), 4, 4);
        }
        var tot = cq ? 40 : 90;
        DrawText(ctx, $"{(cq ? "Zone CQ" : "Zone ITU")} lavorate: {worked.Count}/{tot}" + (cur > 0 ? $" · in corso: {cur}" : ""), new Point(10, b.Height - 20), 12, Themes.Brush("YaMult"));
        DrawText(ctx, "Confini: HB9HIL (MIT)", new Point(Math.Max(4, b.Width - 140), 4), 9, Themes.Brush("YaMapText"));
    }

    /// <summary>Scritta sulla mappa col carattere della sezione «Mappa»; quelle in fondo restano dentro il riquadro.</summary>
    void DrawText(DrawingContext ctx, string s, Point p, double size, IBrush brush)
    {
        var ft = new FormattedText(Lang.T(s), System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            new Typeface(PanelFontScope.Family(this) ?? Ui.Mono), size * PanelFontScope.Factor(this), brush);
        var b = Bounds;
        if (p.Y >= b.Height - 24) p = p.WithY(Math.Max(0, b.Height - 6 - ft.Height));
        if (p.X >= b.Width - 150) p = p.WithX(Math.Max(4, b.Width - 6 - ft.Width));
        ctx.DrawText(ft, p);
    }
}

/// <summary>Testo decodificato con l'orario UTC, su file (log/decodifica_AAAAMMGG.txt), non sullo schermo.</summary>
public static class DecodeLog
{
    static readonly object Lock = new();
    static bool _lineOpen;
    public static void Write(string chars)
    {
        try
        {
            lock (Lock)
            {
                Directory.CreateDirectory(Settings.LogDir);
                var f = Path.Combine(Settings.LogDir, $"decodifica_{DateTime.UtcNow:yyyyMMdd}.txt");
                var sb = new System.Text.StringBuilder();
                foreach (var ch in chars)
                {
                    if (ch == '\r') continue;
                    if (!_lineOpen) { sb.Append(DateTime.UtcNow.ToString("HH:mm:ss ")); _lineOpen = true; }
                    if (ch == '\n') { sb.Append(Environment.NewLine); _lineOpen = false; continue; }
                    sb.Append(ch);
                }
                File.AppendAllText(f, sb.ToString());
            }
        }
        catch { }
    }
}

