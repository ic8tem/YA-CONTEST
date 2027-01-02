// YA-CONTEST — GPL-3.0-or-later
// Linguetta «Tropo»: indice tropo delle prossime 72 ore verso i paesi principali (mappe Hepburn e F5LEN lette con il
// motore di LIVETROPOVHF di IC8TEM, oppure previsione propria dal GFS, dallo stesso programma), rosa delle direzioni, antenna e bande consigliate.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Net;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    readonly TropoIndex _tropo = new();
    readonly OwnForecast _own = new();
    readonly HttpClient _http = NewHttp();
    CancellationTokenSource? _tropoCts;
    bool _tropoBusy;
    List<TropoDirection> _tropoDirs = new();
    List<DateTime> _tropoSteps = new();
    int _tropoStep;
    TextBlock _tropoStatus = null!, _tropoBest = null!;
    Grid _tropoGrid = null!;
    TropoRose _rose = null!;
    ComboBox _tropoHour = null!;
    TropoDirection? _tropoSel;
    Button _tropoRotate = null!, _ltOpen = null!;
    ComboBox _tropoSrc = null!;
    TextBlock _tropoCredit = null!;
    bool _tropoSrcSync, _tropoAgain;
    string _tropoBusySrc = "";
    DateTime _ownPause;   // «Annulla» nella mappa: lo scaricamento non riparte da solo per un quarto d'ora
    bool OwnPaused => _s.TropoSource == OwnSource && DateTime.UtcNow < _ownPause;
    // indice per direzione già calcolato (TropoIndexAt): vale per la stessa sorgente, gli stessi dati, lo stesso posto e la stessa ora
    readonly Dictionary<(int Az, int Km), double> _tropoAt = new();
    (string Src, int Ver, string Loc, DateTime Hour) _tropoAtKey;

    static HttpClient NewHttp()
    {
        // stesse regole di LIVETROPOVHF: timeout di 40 s e un User-Agent che dice chi chiede
        var h = Https.Client(TimeSpan.FromSeconds(40));
        var v = typeof(VhfTools).Assembly.GetName().Version;
        h.DefaultRequestHeaders.UserAgent.ParseAdd($"YA-CONTEST-VHF/{v?.Major}.{v?.Minor}.{v?.Build} (motore LIVETROPOVHF; +https://github.com/ic8tem/YA-CONTEST)");
        return h;
    }

    static string TropoCacheDir => Path.Combine(VhfSettings.ConfigDir, "tropo");

    bool RegionOn(TropoRegion r) => _s.TropoRegions.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Contains(r.Key);

    /// <summary>Sorgenti dell'indice, con il nome mostrato (anche nelle impostazioni).</summary>
    internal static readonly (string Key, string Label)[] TropoSourceItems = { ("media", "media delle due"), ("hepburn", "Hepburn"), ("f5len", "F5LEN"), (OwnSource, "propria (GFS)") };
    internal const string OwnSource = "propria";
    /// <summary>Le due sorgenti usano dati diversi: la previsione propria da una parte, le stesse mappe per tutte le altre.</summary>
    internal static bool OtherData(string a, string b) => (a == OwnSource) != (b == OwnSource);

    bool OwnReady => _s.TropoSource == OwnSource && _own.Covers(MyLoc, DateTime.UtcNow);
    /// <summary>Sorgente usata davvero: con la propria non disponibile si ripiega sulle mappe, se ci sono.</summary>
    string TropoSourceNow => _s.TropoSource != OwnSource ? _s.TropoSource : OwnReady ? OwnSource : "media";
    bool TropoReady => OwnReady || _tropo.HasData;

    const string NoLocator = "Indice tropo: manca il locatore della stazione in YA-CONTEST";
    string TropoStatusText() => _s.TropoSource != OwnSource ? _tropo.Status : !LocOk(MyLoc) ? NoLocator
        : OwnReady || !_tropo.HasData || _tropoBusy ? _own.Status : _own.Status + " — uso le mappe Hepburn e F5LEN";

    void PickTropoSource()
    {
        if (_tropoSrcSync || _tropoSrc.SelectedIndex < 0 || TropoSourceItems[_tropoSrc.SelectedIndex].Key is var k && k == _s.TropoSource) return;
        _s.TropoSource = TropoSourceItems[_tropoSrc.SelectedIndex].Key;
        _s.Save();
        if (TropoReady) { _tropoStatus.Text = TropoStatusText(); RecomputeTropo(); }
        bool fresh = _s.TropoSource != OwnSource && _tropo.HasData && DateTime.UtcNow - _tropo.LastUpdateUtc <= TimeSpan.FromHours(TropoIndex.RefreshHours);
        SyncTropoSource();
        if (!fresh || _tropoBusy) _ = RefreshTropoAsync(false, reload: true);
    }

    /// <summary>Casella della sorgente e crediti in pari con le impostazioni.</summary>
    void SyncTropoSource()
    {
        _tropoSrcSync = true;
        _tropoSrc.SelectedIndex = Math.Max(0, Array.FindIndex(TropoSourceItems, x => x.Key == _s.TropoSource));
        _tropoSrcSync = false;
        _tropoCredit.Text = _s.TropoSource == OwnSource ? OwnCredit : MapCredit;
    }

    const string MapCredit = "Mappe: William Hepburn (dxinfocentre.com) e F5LEN (tropo.f5len.org). Motore di lettura: LIVETROPOVHF di IC8TEM (GPL-3.0). " +
                             "Indice di Hepburn: 0–1 normale, 3 miglioramento, 5 forte, 7 molto forte, 8+ condotto. «Fino a» = distanza su cui la media resta da 3 in su.";
    const string OwnCredit = "Previsione propria di LIVETROPOVHF di IC8TEM (GPL-3.0) dai profili del modello GFS (NOAA/NCEP, servizio NOMADS; Open-Meteo.com di riserva e per la temperatura del mare), entro circa 1000 km. " +
                             "Indice come quello di Hepburn: 0–1 normale, 3 miglioramento, 5 forte, 7 molto forte, 8+ condotto. «Fino a» = distanza su cui la media resta da 3 in su.";

    Control BuildTropo()
    {
        _tropo.RegionEnabled = RegionOn;
        _tropo.Log += m => Dispatcher.UIThread.Post(() => { if (!_tropoBusy) return; _tropoStatus.Text = m.Trim(); });
        _tropoStatus = T("Indice tropo: in attesa", Muted);
        _tropoBest = T("", Gold); _tropoBest.FontWeight = FontWeight.SemiBold;
        var refresh = new Button { Content = "Aggiorna" };
        refresh.Click += (_, _) => { _ownPause = default; _ = RefreshTropoAsync(true); };
        _tropoSrc = new ComboBox { ItemsSource = TropoSourceItems.Select(x => x.Label).ToList(), MinWidth = 150 };
        ToolTip.SetTip(_tropoSrc, "Da dove viene l'indice: mappe di Hepburn e F5LEN, oppure la previsione propria calcolata qui dai profili del GFS");
        _tropoSrc.SelectionChanged += (_, _) => PickTropoSource();
        _tropoHour = new ComboBox { MinWidth = 170 };
        _tropoHour.SelectionChanged += (_, _) =>
        {
            int i = _tropoHour.SelectedIndex;
            if (i < 0 || _tropoFilling) return;
            _tropoStep = i; _tropoWant = i > 0 && i < _tropoSteps.Count ? _tropoSteps[i] : null; RenderTropo();
        };
        _tropoRotate = new Button { Content = "Gira il rotore", IsEnabled = false };
        _tropoRotate.Click += (_, _) => { if (_tropoSel == null) return; PauseTour(); _link.Rotor(_tropoSel.AzDeg); };
        _ltOpen = new Button { Content = "Apri LIVETROPOVHF" };
        ToolTip.SetTip(_ltOpen, "Avvia LIVETROPOVHF dalla cartella indicata nelle impostazioni (mappa, spot in tempo reale, previsione propria)");
        _ltOpen.Click += (_, _) => LaunchLiveTropo();
        var bar = new WrapPanel { Children = { refresh, _tropoSrc, new TextBlock { Text = "  Ora:", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted }, _tropoHour, _tropoRotate, _ltOpen } };
        foreach (var c in bar.Children) c.Margin = new Thickness(0, 0, 6, 4);

        _rose = new TropoRose { Width = 300, MaxHeight = 300 };   // con poco spazio si rimpicciolisce, senza coprire le scritte sotto
        _rose.Picked += d => SelectTropoDir(d);
        _tropoGrid = new Grid();
        var credit = _tropoCredit = T(MapCredit, Muted);
        credit.FontSize = 11;
        SyncTropoSource();
        var top = new StackPanel { Spacing = 2, Children = { bar, _tropoStatus, _tropoBest } };
        var body = new DockPanel();
        DockPanel.SetDock(_rose, Dock.Left); body.Children.Add(_rose);
        body.Children.Add(new ScrollViewer { Content = _tropoGrid, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, Margin = new Thickness(8, 0, 0, 0) });
        var dp = new DockPanel { Margin = new Thickness(4) };
        DockPanel.SetDock(top, Dock.Top); dp.Children.Add(top);
        DockPanel.SetDock(credit, Dock.Bottom); dp.Children.Add(credit);
        dp.Children.Add(body);
        void ShowStatus() => Dispatcher.UIThread.Post(() => _tropoStatus.Text = TropoStatusText());
        _tropo.Changed += ShowStatus;
        _own.Changed += ShowStatus;
        // la previsione propria ha bisogno del locatore: parte appena YA-CONTEST lo manda (o se cambia zona)
        _link.Changed += () => Dispatcher.UIThread.Post(() => { if (_s.TropoSource == OwnSource && !OwnPaused && !_tropoBusy && _own.NeedsUpdate(MyLoc, DateTime.UtcNow)) _ = RefreshTropoAsync(false); });
        return dp;
    }

    string? LiveTropoData()
    {
        var d = _s.LiveTropoDir;
        if (d.Length == 0 || !Directory.Exists(d)) return null;
        var data = Path.Combine(d, "Dati");
        return Directory.Exists(data) ? data : null;
    }

    void LaunchLiveTropo()
    {
        var d = _s.LiveTropoDir;
        if (d.Length == 0) { _tropoStatus.Text = "Indica la cartella di LIVETROPOVHF in Impostazioni › Strumenti VHF."; return; }
        foreach (var exe in new[] { "LIVETROPOVHF.exe", "LIVETROPOVHF" })
        {
            var p = Path.Combine(d, exe);
            if (File.Exists(p)) { OpenFolderOrFile(p); return; }
        }
        _tropoStatus.Text = "LIVETROPOVHF non trovato in " + d + " (scaricalo da github.com/ic8tem/LIVETROPOVHF).";
    }

    /// <summary>
    /// Previsione propria (se è la sorgente scelta): griglia salvata, poi scaricamento se è uscita una corsa GFS nuova.
    /// Mappe: prima quelle recenti di un LIVETROPOVHF installato, poi quelle salvate dal modulo (meno di 6 ore), poi
    /// (se permesso) si scaricano. <paramref name="force"/> = pulsante «Aggiorna».
    /// </summary>
    async Task RefreshTropoAsync(bool force, bool reload = false)
    {
        if (_tropoBusy)
        {
            // da mappe a propria (o viceversa) a metà di uno scaricamento: si interrompe e si riparte. Fra media, Hepburn e
            // F5LEN le mappe sono le stesse: si va avanti e alla fine si ricalcola
            if (OtherData(_tropoBusySrc, _s.TropoSource)) { _tropoAgain = true; _tropoCts?.Cancel(); }
            return;
        }
        SyncTropoSource();
        bool own = _s.TropoSource == OwnSource;
        bool stale = own ? _own.NeedsUpdate(MyLoc, DateTime.UtcNow)
            : !_tropo.HasData || DateTime.UtcNow - _tropo.LastUpdateUtc > TimeSpan.FromHours(TropoIndex.RefreshHours);
        if (!force && !reload && !stale) return;
        _tropoBusy = true; _tropoBusySrc = _s.TropoSource; _tropoAgain = false;
        try
        {
            var lt = LiveTropoData();
            if (own)
            {
                // senza la propria restano le mappe già sul disco, mai scaricate apposta
                if (!await RefreshOwnAsync(lt, force) && !_tropo.HasData && !(await LiveTropoMapsAsync(lt)).Any)
                    await Task.Run(() => _tropo.LoadCache(TropoCacheDir));
                return;
            }
            bool ok = false;
            if (!force)
            {
                var live = await LiveTropoMapsAsync(lt);
                ok = _s.TropoDownload ? live.All : live.Any;      // se ne manca una parte e si può scaricare, si scarica
                if (!ok) ok = await Task.Run(() => _tropo.LoadCache(TropoCacheDir));
            }
            if (!ok && (_s.TropoDownload || force))
            {
                _tropoCts?.Cancel(); _tropoCts = new CancellationTokenSource();
                _tropoStatus.Text = "Indice tropo: scarico le mappe…";
                var ct = _tropoCts.Token;
                await Task.Run(() => _tropo.UpdateAsync(_http, TropoCacheDir, 72, ct));
            }
            else if (!ok) _tropoStatus.Text = "Indice tropo: scaricamento spento nelle impostazioni" + (lt == null ? "" : " e nessuna mappa recente in LIVETROPOVHF");
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { _tropoStatus.Text = "Indice tropo: " + ex.Message; }
        finally
        {
            _tropoBusy = false;
            if (own && !_tropoAgain) _tropoStatus.Text = TropoStatusText();
            if (_tropoAgain) { _tropoAgain = false; _ = RefreshTropoAsync(force && !OtherData(_tropoBusySrc, _s.TropoSource), reload: true); }   // «Aggiorna» vale solo per gli stessi dati
            else if (TropoReady) RecomputeTropo();
            else { _tropoDirs = new(); _tropoSel = null; _tropoRotate.IsEnabled = false; RenderTropo(); }   // niente valori di un'altra sorgente
        }
    }

    /// <summary>Mappe di un LIVETROPOVHF installato; con gli scaricamenti permessi si chiede al sito se sono ancora quelle e di che ora sono.</summary>
    async Task<(bool Any, bool All)> LiveTropoMapsAsync(string? dir)
    {
        if (dir == null) return (false, false);
        _tropoCts?.Cancel(); _tropoCts = new CancellationTokenSource();
        var ct = _tropoCts.Token; var http = _s.TropoDownload ? _http : null;
        return await Task.Run(() => _tropo.LoadLiveTropoAsync(dir, 72, http!, ct));
    }

    /// <summary>Previsione propria: mostra subito la griglia salvata, poi scarica se serve (circa un minuto e mezzo, fuori dal thread della finestra).</summary>
    async Task<bool> RefreshOwnAsync(string? liveTropo, bool force)
    {
        var loc = MyLoc;
        if (!LocOk(loc)) { _tropoStatus.Text = NoLocator; return false; }
        _tropoCts?.Cancel(); _tropoCts = new CancellationTokenSource();
        var ct = _tropoCts.Token;
        await LoadOwnAsync(liveTropo, loc);
        if (OwnReady) RecomputeTropo();
        if (!_s.TropoDownload && !force) return _own.Covers(loc, DateTime.UtcNow);   // scaricamento spento nelle impostazioni
        return await DownloadOwnAsync(loc, ct);
    }

    /// <summary>Griglia salvata sul disco, se quella in memoria non va bene per adesso.</summary>
    Task LoadOwnAsync(string? liveTropo, string loc)
    {
        // climatologia ITU-R P.453 dei condotti: solo se l'utente l'ha scaricata con LIVETROPOVHF (o messa in tropo/P453)
        var p453 = new[] { liveTropo ?? "", TropoCacheDir }.Where(d => d.Length > 0).Select(d => Path.Combine(d, "P453")).FirstOrDefault(Directory.Exists);
        return Task.Run(() => { P453.Use(p453); if (!_own.Covers(loc, DateTime.UtcNow)) _own.LoadCache(TropoCacheDir, loc); });
    }

    async Task<bool> DownloadOwnAsync(string loc, CancellationToken ct)
    {
        using var http = NewHttp();
        http.Timeout = TimeSpan.FromSeconds(90);   // il singolo ritaglio ha il suo limite di 60 s
        return await Task.Run(() => _own.UpdateAsync(http, TropoCacheDir, loc, ct));
    }

    double TropoValue(string src, double lat, double lon, DateTime utc) => src == OwnSource ? _own.Value(lat, lon, utc) : _tropo.Value(src, lat, lon, utc);

    /// <summary>
    /// Indice tropo medio adesso lungo una direzione, fino a <paramref name="km"/> (NaN senza dati). Il valore si calcola una
    /// volta per sorgente, dati, posto e ora: chiamarlo per tutto il giro ogni pochi secondi non costa niente.
    /// </summary>
    internal double TropoIndexAt(double azDeg, double km)
    {
        var loc = MyLoc;
        if (!LocOk(loc) || !TropoReady || double.IsNaN(azDeg) || !(km > 0)) return double.NaN;
        var now = DateTime.UtcNow;
        var hour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0, DateTimeKind.Utc);
        var src = TropoSourceNow;
        lock (_tropoAt)
        {
            var key = (src, src == OwnSource ? _own.Version : _tropo.Version, loc, hour);
            if (key != _tropoAtKey || _tropoAt.Count > 4096) { _tropoAt.Clear(); _tropoAtKey = key; }
            var k = ((int)Math.Round((azDeg % 360 + 360) % 360), (int)Math.Round(Math.Min(km, TropoOutlook.MaxKm)));
            if (!_tropoAt.TryGetValue(k, out var v))
                _tropoAt[k] = v = TropoOutlook.Along((la, lo) => TropoValue(src, la, lo, hour), Geo.FromLocator(loc), k.Item1, Math.Max(25, k.Item2), hour).Mean;
            return v;
        }
    }

    string _tropoLoc = "";
    DateTime? _tropoWant;          // ora scelta a mano; null = adesso
    bool _tropoFilling;            // elenco delle ore in riempimento dal programma

    /// <summary>Tabella e rosa in pari con l'orologio e col locatore: senza, «ora» restava quella dell'ultimo scaricamento, fino a 6 ore prima.</summary>
    void TropoClock()
    {
        if (!TropoReady || !LocOk(MyLoc) || _tropoBusy) return;
        if (_tropoDirs.Count == 0 || _tropoLoc != MyLoc || _tropoSteps.Count == 0 || _tropoSteps[0] != TropoOutlook.Steps(DateTime.UtcNow)[0]) RecomputeTropo();
    }

    /// <summary>Posto nell'elenco delle ore di quella scelta a mano: la più vicina (a pari distanza la successiva); «adesso» se non scelta o già passata.</summary>
    internal static int KeepStep(DateTime? want, IReadOnlyList<DateTime> steps) =>
        want is not { } w || steps.Count == 0 || w <= steps[0] ? 0 : Enumerable.Range(0, steps.Count).OrderBy(i => Math.Abs((steps[i] - w).TotalMinutes)).ThenByDescending(i => i).First();

    void RecomputeTropo()
    {
        if (!LocOk(MyLoc)) { _tropoStatus.Text = NoLocator; return; }
        var loc = MyLoc;
        var me = Geo.FromLocator(loc);
        var steps = TropoOutlook.Steps(DateTime.UtcNow);
        var src = TropoSourceNow;
        _ = Task.Run(() => TropoOutlook.Directions((la, lo, t) => TropoValue(src, la, lo, t), me, steps)).ContinueWith(t =>
        {
            if (t.IsFaulted) return;
            Dispatcher.UIThread.Post(() =>
            {
                if (src != TropoSourceNow || loc != MyLoc) return;   // sorgente o locatore cambiati nel frattempo
                _tropoStep = KeepStep(_tropoWant, steps);
                _tropoDirs = t.Result; _tropoSteps = steps; _tropoLoc = loc;
                if (_tropoSel != null) _tropoSel = _tropoDirs.FirstOrDefault(d => d.Target.Prefix == _tropoSel.Target.Prefix);
                _tropoFilling = true;
                _tropoHour.ItemsSource = steps.Select((s, i) => i == 0 ? $"adesso ({s:dd/MM HH}Z)" : $"+{(s - steps[0]).TotalHours:0} h ({s:ddd dd HH}Z)").ToList();
                _tropoHour.SelectedIndex = _tropoStep;
                _tropoFilling = false;
                RenderTropo();
            });
        });
    }

    internal static IBrush IndexBrush(double v)
    {
        if (double.IsNaN(v)) return Brushes.Transparent;
        // colori della legenda di Hepburn (taratura di LIVETROPOVHF)
        string c = v < 0.5 ? "#2A3038" : v < 1.5 ? "#8200DC" : v < 2.5 ? "#3377FF" : v < 3.5 ? "#02D0A1" : v < 4.5 ? "#A0E632" : v < 5.5 ? "#E6DC32"
                 : v < 6.5 ? "#E6AF2D" : v < 7.5 ? "#F08228" : v < 8.5 ? "#FA3C3C" : v < 9.5 ? "#FF80C0" : "#FFB4DC";
        return new SolidColorBrush(Color.Parse(c));
    }

    void RenderTropo()
    {
        var best = TropoOutlook.Best(_tropoDirs);
        var bands = _contestBands();
        if (best is { } b)
        {
            var bl = TropoOutlook.Bands(b.Cell.Mean, bands);
            _tropoBest.Text = $"Migliore: verso {b.Dir.Target.Prefix} ({b.Dir.Target.Name}) a {b.Dir.AzDeg:0}°, {b.Cell.ValidUtc:ddd dd/MM HH}Z, indice {b.Cell.Mean:0.0} ({TropoOutlook.Describe(b.Cell.Mean)})"
                + (bl.Count > 0 ? " · bande: " + string.Join(", ", bl.Select(TropoOutlook.BandLabel)) + " MHz" : "");
            _tropoBest.Foreground = Gold;
        }
        else
        {
            _tropoBest.Text = _tropoDirs.Count == 0 ? "" : "Nessuna apertura tropo prevista nelle prossime 72 ore verso le direzioni principali (indice sotto 3).";
            _tropoBest.Foreground = Muted;
        }
        _rose.Set(_tropoDirs, _tropoStep, _tropoSel);

        // tabella: direzione, azimut, km, poi una colonna per ora
        var g = _tropoGrid;
        g.Children.Clear(); g.RowDefinitions.Clear(); g.ColumnDefinitions.Clear();
        int nc = 4 + _tropoSteps.Count;
        for (int c = 0; c < nc; c++) g.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        void Cell(int r, int c, string text, IBrush? bg = null, IBrush? fg = null, object? tag = null)
        {
            var tb = new TextBlock { Text = text, FontFamily = Mono, FontSize = 12, Foreground = fg ?? Text, Padding = new Thickness(4, 1), HorizontalAlignment = HorizontalAlignment.Stretch, TextAlignment = TextAlignment.Center };
            var bd = new Border { Background = bg ?? Brushes.Transparent, Child = tb, Margin = new Thickness(1), Tag = tag };
            if (tag is TropoDirection d) { bd.Cursor = new Cursor(StandardCursorType.Hand); bd.PointerPressed += (_, _) => SelectTropoDir(d); }
            Grid.SetRow(bd, r); Grid.SetColumn(bd, c); g.Children.Add(bd);
        }
        g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Cell(0, 0, "Verso", fg: Muted); Cell(0, 1, "az", fg: Muted); Cell(0, 2, "km", fg: Muted); Cell(0, 3, "fino a", fg: Muted);
        for (int i = 0; i < _tropoSteps.Count; i++) Cell(0, 4 + i, i == 0 ? "ora" : $"{_tropoSteps[i]:ddd HH}", fg: i == _tropoStep ? Gold : Muted);
        int row = 1;
        foreach (var d in _tropoDirs)
        {
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var sel = _tropoSel?.Target.Prefix == d.Target.Prefix;
            var cur = d.Cells[Math.Min(_tropoStep, d.Cells.Count - 1)];
            Cell(row, 0, d.Target.Prefix.PadRight(4), fg: sel ? Gold : Text, tag: d);
            Cell(row, 1, $"{d.AzDeg:0}°", fg: Muted, tag: d);
            Cell(row, 2, $"{d.Km:0}", fg: Muted, tag: d);
            Cell(row, 3, cur.ReachKm > 0 ? $"{cur.ReachKm:0}" : "–", fg: cur.ReachKm > 0 ? Good : Muted, tag: d);
            for (int i = 0; i < d.Cells.Count; i++)
            {
                var c = d.Cells[i];
                Cell(row, 4 + i, c.HasData ? $"{c.Mean:0.0}" : "·", IndexBrush(c.Mean), c.HasData && c.Mean >= 4.5 && c.Mean < 6.5 ? Brushes.Black : Text, d);
            }
            row++;
        }
        if (_tropoDirs.Count == 0)
        {
            g.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Cell(1, 0, TropoReady ? "Nessuna direzione coperta dalle mappe scelte." : _s.TropoSource == OwnSource ? "Nessuna previsione: premi «Aggiorna»." : "Nessuna mappa: premi «Aggiorna» (o indica LIVETROPOVHF nelle impostazioni).", fg: Muted);
            Grid.SetColumnSpan(g.Children[^1], nc);
        }
    }

    void SelectTropoDir(TropoDirection d)
    {
        _tropoSel = d;
        _tropoRotate.IsEnabled = _link.Connected;
        var c = d.Cells[Math.Min(_tropoStep, d.Cells.Count - 1)];
        var bl = TropoOutlook.Bands(c.Mean, _contestBands());
        _tropoStatus.Text = $"{d.Target.Prefix} {d.Target.Name}: antenna a {d.AzDeg:0}°, {d.Km:0} km, indice medio {c.Mean:0.0} (max {c.Max:0.0}, {TropoOutlook.Describe(c.Mean)})"
            + (c.ReachKm > 0 ? $", aperto fino a {c.ReachKm:0} km" : "") + (bl.Count > 0 ? " · prova " + string.Join(", ", bl.Select(TropoOutlook.BandLabel)) + " MHz" : "");
        RenderTropo();
    }
}

/// <summary>Rosa delle direzioni: un raggio per paese, lungo quanto la distanza su cui il condotto resta aperto, colorato con l'indice.</summary>
public sealed class TropoRose : Control
{
    List<TropoDirection> _dirs = new();
    int _step;
    TropoDirection? _sel;
    public event Action<TropoDirection>? Picked;

    public void Set(List<TropoDirection> dirs, int step, TropoDirection? sel) { _dirs = dirs; _step = step; _sel = sel; InvalidateVisual(); }

    (Point C, double R) Geom() { var c = new Point(Bounds.Width / 2, Bounds.Height / 2); return (c, Math.Min(Bounds.Width, Bounds.Height) / 2 - 18); }

    static Point P(Point c, double r, double az) => new(c.X + r * Math.Sin(az * Math.PI / 180), c.Y - r * Math.Cos(az * Math.PI / 180));

    public override void Render(DrawingContext ctx)
    {
        var (c, R) = Geom();
        if (R < 20) return;
        var grid = new Pen(new SolidColorBrush(Color.Parse("#2E3742")), 1);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#11161D")), grid, c, R, R);
        foreach (var f in new[] { 0.25, 0.5, 0.75 }) ctx.DrawEllipse(null, grid, c, R * f, R * f);
        for (int a = 0; a < 360; a += 30) ctx.DrawLine(grid, c, P(c, R, a));
        var lbl = new SolidColorBrush(Color.Parse("#7D8896"));
        foreach (var (a, s) in new[] { (0, "N"), (90, "E"), (180, "S"), (270, "O") })
        {
            var ft = new FormattedText(s, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 11, lbl);
            var p = P(c, R + 9, a); ctx.DrawText(ft, new Point(p.X - ft.Width / 2, p.Y - ft.Height / 2));
        }
        double maxKm = Math.Max(500, _dirs.Count == 0 ? 0 : _dirs.Max(d => d.Km));
        foreach (var d in _dirs)
        {
            var cell = d.Cells[Math.Min(_step, d.Cells.Count - 1)];
            var full = P(c, R * d.Km / maxKm, d.AzDeg);
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#3A4552")), 1, DashStyle.Dash), c, full);
            if (cell.HasData)
            {
                var len = cell.ReachKm > 0 ? cell.ReachKm : Math.Min(d.Km, 60);
                ctx.DrawLine(new Pen(VhfTools.IndexBrush(cell.Mean), _sel?.Target.Prefix == d.Target.Prefix ? 6 : 4, lineCap: PenLineCap.Round), c, P(c, R * len / maxKm, d.AzDeg));
            }
            var ft = new FormattedText(d.Target.Prefix, System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Typeface.Default, 10,
                _sel?.Target.Prefix == d.Target.Prefix ? VhfTools.Gold : VhfTools.Text);
            ctx.DrawText(ft, new Point(full.X - ft.Width / 2, full.Y - ft.Height / 2));
        }
        ctx.DrawEllipse(VhfTools.Gold, null, c, 3, 3);
    }

    protected override void OnPointerPressed(Avalonia.Input.PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var (c, R) = Geom();
        var p = e.GetPosition(this);
        double az = (Math.Atan2(p.X - c.X, c.Y - p.Y) * 180 / Math.PI + 360) % 360;
        var best = _dirs.OrderBy(d => BeamLobe.AngleDiff(d.AzDeg, az)).FirstOrDefault();
        if (best != null && BeamLobe.AngleDiff(best.AzDeg, az) < 12) Picked?.Invoke(best);
    }
}
