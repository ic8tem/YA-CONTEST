// YA-CONTEST — GPL-3.0-or-later
// Finestra «Mappa tropo»: la previsione propria (GFS) a colori, senza numeri, e la verifica automatica dei condotti.
// Aprendola la verifica parte da sola in sottofondo: dati dal disco, rete solo se sono vecchi e gli scaricamenti sono
// permessi. L'antenna gira solo col clic su «Gira». La finestra non prende la tastiera al campo del QSO.
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    readonly Func<double, double, double?>? _elevation;
    /// <summary>Pulsante da mettere in alto nella finestra.</summary>
    public Button MapButton { get; }
    TropoMapWindow? _map;
    CancellationTokenSource? _ductCts;
    bool _ductBusy, _ductStopped;   // _ductStopped = annullata a mano: non riparte da sola finché non si riapre o si preme «Verifica di nuovo»
    DuctReport? _ducts;
    (int Ver, string Loc, string Bands, double? Ground, double Ant, DateTime Hour) _ductKey;
    string _ductNote = "", _mapLoc = "";

    Button BuildMapButton()
    {
        var b = new Button { Content = "Mappa tropo", IsVisible = _s.TropoMap };
        ToolTip.SetTip(b, "Previsione tropo dal modello GFS a colori e ricerca dei condotti verso i paesi vicini, in una finestra a parte");
        b.Click += (_, _) => OpenTropoMap();
        return b;
    }

    public void OpenTropoMap()
    {
        if (_map != null) { _map.Raise(); return; }
        var w = _map = new TropoMapWindow(_s);
        w.Recheck += () => { if (_ductBusy) { _ductStopped = true; _ownPause = DateTime.UtcNow.AddMinutes(15); _ductCts?.Cancel(); if (_tropoBusy && _tropoBusySrc == OwnSource) _tropoCts?.Cancel(); } else { _ductStopped = false; _ownPause = default; _ = CheckDuctsAsync(true); } };
        w.Turn += az => { PauseTour(); _link.Rotor(az); };
        w.Closed += (_, _) => { _map = null; _ductCts?.Cancel(); _s.Save(); };
        _own.Changed += ShowMapStatus;
        w.Closed += (_, _) => _own.Changed -= ShowMapStatus;
        _ductStopped = false; _ownPause = default;
        RenderMap();
        if (TopLevel.GetTopLevel(MapButton) is Window owner) w.Show(owner); else w.Show();
        // senza verifica automatica si mostra quello che c'è già, senza rete
        _ = _s.TropoDuctAuto ? CheckDuctsAsync(false) : LoadMapAsync();
    }

    void ShowMapStatus() => Dispatcher.UIThread.Post(() => { if (_ductBusy) RenderMap(); });
    async Task LoadMapAsync() { if (LocOk(MyLoc)) await LoadOwnAsync(LiveTropoData(), MyLoc); RenderMap(); }

    /// <summary>
    /// Verifica dei condotti. I dati ancora validi non si riscaricano, nemmeno col pulsante; con gli scaricamenti spenti si usa
    /// solo il disco. Se i dati non ci sono lo si dice: nessun risultato inventato.
    /// </summary>
    async Task CheckDuctsAsync(bool byHand)
    {
        if (_ductBusy) return;
        var loc = MyLoc;
        if (!LocOk(loc)) { _ducts = null; _ductNote = "Manca il locatore della stazione in YA-CONTEST"; RenderMap(); return; }
        _ductBusy = true; _ductNote = "";
        _ductCts?.Dispose(); var cts = _ductCts = new CancellationTokenSource();
        RenderMap();
        try
        {
            await LoadOwnAsync(LiveTropoData(), loc);
            RenderMap();
            if (_own.Busy) while (_own.Busy) await Task.Delay(500, cts.Token);              // la sta già scaricando la linguetta
            else if (_s.TropoDownload && (byHand || _own.NeedsUpdate(loc, DateTime.UtcNow))) await DownloadOwnAsync(loc, cts.Token);
            await BuildDuctsAsync(loc, cts.Token);
            if (_ducts == null) _ductNote = (_s.TropoDownload ? _own.Status : "Scaricamento dei dati tropo spento nelle impostazioni") + " — dati insufficienti per cercare i condotti";
        }
        catch (OperationCanceledException) { _ductNote = "Verifica annullata"; }
        catch (Exception ex) { _ductNote = "Verifica dei condotti non riuscita: " + ex.Message; }
        finally
        {
            _ductBusy = false;
            RenderMap();
            if (_s.TropoSource == OwnSource && OwnReady && !_tropoBusy) RecomputeTropo();      // la linguetta Tropo usa gli stessi dati
        }
    }

    async Task BuildDuctsAsync(string loc, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (_own.Current is not { } s || !_own.Covers(loc, now)) { _ducts = null; return; }
        var me = Geo.FromLocator(loc); var bands = DuctReport.BandsFor(_contestBands());
        double? ground = _s.TropoGroundM ?? _elevation?.Invoke(me.Lat, me.Lon); double ant = _s.AntennaM;
        var key = DuctKey(loc, bands, ground, now);
        _ducts = await Task.Run(() => DuctReport.Build(s, me, bands, ground, ant, now, ct), ct);
        _ductKey = key;
    }

    (int, string, string, double?, double, DateTime) DuctKey(string loc, IEnumerable<string> bands, double? ground, DateTime now) =>
        (_own.Version, loc, string.Join(",", bands), ground, _s.AntennaM, TropoOutlook.Steps(now.AddMinutes(90))[0]);   // ogni istante del modello vale un'ora e mezza prima e dopo

    /// <summary>A finestra aperta: dati, locatore, bande, antenna e ora cambiati rifanno il conto; i dati vecchi si riscaricano se permesso.</summary>
    void MapClock()
    {
        if (_map == null || _ductBusy) return;
        if (_tick % 60 == 0 || _mapLoc != MyLoc) RenderMap();          // l'ora «adesso» e la stazione restano in pari anche senza verifica
        if (_ductStopped || !_s.TropoDuctAuto || !LocOk(MyLoc)) return;
        var now = DateTime.UtcNow; var me = Geo.FromLocator(MyLoc);
        if (_s.TropoDownload && _own.NeedsUpdate(MyLoc, now)) { _ = CheckDuctsAsync(false); return; }
        if (_own.Covers(MyLoc, now) && _ductKey != DuctKey(MyLoc, DuctReport.BandsFor(_contestBands()), _s.TropoGroundM ?? _elevation?.Invoke(me.Lat, me.Lon), now)) _ = CheckDuctsAsync(false);
    }

    void RenderMap()
    {
        if (_map == null) return;
        _mapLoc = MyLoc;
        var now = DateTime.UtcNow; bool ok = LocOk(MyLoc) && _own.Covers(MyLoc, now);
        var rep = ok && _ductKey.Loc == MyLoc ? _ducts : null;
        _map.Update(ok ? _own.Current : null, rep, rep?.Bands ?? DuctReport.BandsFor(_contestBands()), LocOk(MyLoc) ? Geo.FromLocator(MyLoc) : null, now, _ductBusy, _ductBusy ? _own.Status : _ductNote, _link.Connected);
    }
}

internal sealed class TropoMapWindow : Window
{
    readonly VhfSettings _s;
    readonly TropoMapView _view = new();
    readonly StackPanel _bands = new() { Orientation = Orientation.Horizontal, Spacing = 4 };
    readonly Button _prev = new() { Content = "◀" }, _next = new() { Content = "▶" }, _check = new() { Content = "Verifica di nuovo" }, _turn = new();
    readonly TextBlock _hour = new() { Foreground = VhfTools.Gold, FontWeight = FontWeight.Bold, VerticalAlignment = VerticalAlignment.Center, MinWidth = 120, TextAlignment = TextAlignment.Center };
    readonly TextBlock _detail = new() { Foreground = VhfTools.Text, TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center }, _foot = new() { Foreground = VhfTools.Muted, FontSize = 12, TextWrapping = TextWrapping.Wrap };
    readonly Border _box;
    public event Action? Recheck;
    public event Action<double>? Turn;

    OwnForecast.Snapshot? _snap; DuctReport? _rep; GeoPoint? _me; DateTime _now, _at;
    IReadOnlyList<string> _bandList = Array.Empty<string>();
    string _band = "2", _sel = "", _note = ""; bool _picked, _busy, _link;
    int _step;
    DateTime? _want;   // ora scelta a mano; null = adesso

    public TropoMapWindow(VhfSettings s)
    {
        _s = s;
        Title = "YA-CONTEST VHF — mappa tropo (previsione GFS)";
        Width = s.TropoMapWidth; Height = s.TropoMapHeight; MinWidth = 420; MinHeight = 420;
        if (s.TropoMapX != int.MinValue) { WindowStartupLocation = WindowStartupLocation.Manual; Position = new PixelPoint(s.TropoMapX, s.TropoMapY); } else WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = new SolidColorBrush(Color.Parse("#11161D"));
        ShowActivated = false;   // chi sta scrivendo un nominativo non viene interrotto
        foreach (var b in new[] { _prev, _next, _check, _turn }) b.Focusable = false;
        _prev.Click += (_, _) => Move(-1);
        _next.Click += (_, _) => Move(1);
        _check.Click += (_, _) => Recheck?.Invoke();
        _turn.Click += (_, _) => { if (Row() is { } r) Turn?.Invoke(r.Az); };
        _view.Picked += p => { _sel = p; _picked = true; Draw(); };
        ToolTip.SetTip(_check, "Rifà il conto dei condotti; i dati ancora validi non si riscaricano");

        var bar = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        DockPanel.SetDock(_check, Dock.Right); bar.Children.Add(_check);
        bar.Children.Add(new WrapPanel { Children = { _bands, new Border { Width = 12 }, _prev, _hour, _next } });
        var legend = new WrapPanel { Margin = new Thickness(0, 4, 0, 4) };
        foreach (var (v, t) in new[] { (1.0, "debole"), (2.0, "discreto"), (3.0, "buono"), (5.0, "forte"), (8.0, "molto forte") })
            legend.Children.Add(Key(new Border { Width = 24, Height = 10, Background = VhfTools.IndexBrush(v), Opacity = 0.75 }, t));
        foreach (var (v, t) in new[] { (DuctVerdict.Likely, "condotto probabile"), (DuctVerdict.Possible, "condotto possibile") })
            legend.Children.Add(Key(new Border { Width = 24, Height = 4, Background = new SolidColorBrush(TropoMapView.Of(v)) }, t));
        DockPanel.SetDock(_turn, Dock.Right); _turn.Margin = new Thickness(8, 0, 0, 0);
        _box = new Border { CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1), Padding = new Thickness(8, 5), MinHeight = 42, Child = new DockPanel { Children = { _turn, _detail } } };
        var low = new StackPanel { Spacing = 4, Children = { legend, _box, _foot } };
        var dp = new DockPanel { Margin = new Thickness(10) };
        DockPanel.SetDock(bar, Dock.Top); dp.Children.Add(bar);
        DockPanel.SetDock(low, Dock.Bottom); dp.Children.Add(low);
        dp.Children.Add(_view);
        Content = dp;
        Opened += (_, _) =>
        {
            KeepKeyboardAway();
            // monitor staccato dall'ultima volta: la finestra torna dove si vede
            if (Screens.Primary is { } main && !Screens.All.Any(x => x.WorkingArea.Contains(Position + new PixelPoint(60, 15)))) Position = main.WorkingArea.Position + new PixelPoint(40, 40);
        };
        Closing += (_, _) => { if (WindowState == WindowState.Normal) { _s.TropoMapWidth = Width; _s.TropoMapHeight = Height; _s.TropoMapX = Position.X; _s.TropoMapY = Position.Y; } };
    }

    static StackPanel Key(Control c, string t)
    {
        c.VerticalAlignment = VerticalAlignment.Center;
        return new() { Orientation = Orientation.Horizontal, Spacing = 5, Margin = new Thickness(0, 0, 12, 0), Children = { c, new TextBlock { Text = t, FontSize = 12, Foreground = VhfTools.Muted } } };
    }

    /// <summary>Di nuovo in vista, sopra le altre, senza prendere la tastiera.</summary>
    public void Raise() { if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal; Topmost = true; Topmost = false; }

    public void Update(OwnForecast.Snapshot? snap, DuctReport? rep, IReadOnlyList<string> bands, GeoPoint? me, DateTime now, bool busy, string note, bool link)
    {
        _snap = snap; _rep = rep; _me = me; _now = now; _busy = busy; _note = note; _link = link;
        if (!_bandList.SequenceEqual(bands))
        {
            _bandList = bands.ToList(); if (!bands.Contains(_band)) _band = bands.Count > 0 ? bands[0] : "2";
            _bands.Children.Clear();
            foreach (var b in bands) { var x = new Button { Content = TropoOutlook.BandLabel(b), Tag = b, Focusable = false }; x.Click += (_, _) => { _band = b; Draw(); }; _bands.Children.Add(x); }
        }
        Draw();
    }

    void Move(int by)
    {
        if (_snap == null) return;
        var steps = DuctReport.Times(_snap, _now); int i = _step + by;
        if (i >= 0 && i < steps.Count) _want = i == 0 ? null : steps[i];
        Draw();
    }

    DuctRow? Row() => _rep?.Rows.FirstOrDefault(r => r.Target.Prefix == _sel);

    void Draw()
    {
        var steps = _snap == null ? new List<DateTime>() : DuctReport.Times(_snap, _now);
        // l'ora scelta resta la stessa anche quando l'elenco avanza; «adesso» resta «adesso»
        _step = VhfTools.KeepStep(_want, steps);
        _at = steps.Count > 0 ? steps[_step] : _now;
        _prev.IsEnabled = _step > 0; _next.IsEnabled = _step < steps.Count - 1;
        _hour.Text = steps.Count == 0 ? "–" : (_step == 0 ? "adesso" : $"+{(_at - steps[0]).TotalHours:0} h") + $" · {_at:ddd HH}Z";
        foreach (var b in _bands.Children.OfType<Button>()) b.Background = (string)b.Tag! == _band ? new SolidColorBrush(TropoMapView.Possible, 0.75) : new SolidColorBrush(Color.Parse("#2E3742"));
        // finché non si sceglie un paese si mostra il migliore
        if (!_picked) _sel = _rep?.Open(_band).FirstOrDefault()?.Target.Prefix ?? "";
        else if (_sel.Length > 0 && Row() == null) _sel = "";
        _view.Set(_snap, _rep, _band, _at, _now, _me, _sel);
        _check.Content = _busy ? "Annulla" : "Verifica di nuovo";

        var row = Row(); var per = row != null ? row.Bands[_band] : _rep?.Zone[_band];
        _detail.Text = per == null ? (_busy ? "Cerco i condotti…" : "Nessuna verifica dei condotti") : row != null ? DuctText.Row(row, _rep!, _band, _now) : DuctText.Zone(_rep!, _band, _now);
        var col = per == null ? TropoMapView.None : TropoMapView.Of(per.Best.Verdict);
        _box.Background = new SolidColorBrush(col, 0.14); _box.BorderBrush = new SolidColorBrush(col, 0.6);
        _turn.IsVisible = row != null; _turn.IsEnabled = _link; _turn.Content = row == null ? "" : $"Gira a {row.Az:0}°";
        var foot = new List<string>();
        if (_note.Length > 0) foot.Add(_note);
        if (_rep != null)
        {
            if (row != null) foot.Add(DuctText.Zone(_rep, _band, _now));
            foot.Add($"Condotti verificati alle {_rep.CheckedUtc:HH:mm} UTC, prossime {DuctReport.Hours} ore · GFS delle {_rep.RunUtc:HH} UTC ({_rep.Source}) · antenna a {_rep.Antenna:0} m sul mare{(_rep.AntennaFromModel ? " (suolo del modello)" : "")}{(_rep.Climate ? "" : " · senza climatologia ITU-R P.453")}");
        }
        foot.Add("Previsione su maglie di circa 100 km: dice dove provare, non garantisce il collegamento.");
        _foot.Text = string.Join("\n", foot);
    }

    // ---- Windows: cliccare sulla mappa non la fa diventare la finestra attiva, così si continua a scrivere nel campo del QSO ----
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] static extern int SetWindowLong(IntPtr h, int i, int v);
    void KeepKeyboardAway()
    {
        const int ExStyle = -20, NoActivate = 0x08000000;
        if (!OperatingSystem.IsWindows() || TryGetPlatformHandle() is not { Handle: var h } || h == IntPtr.Zero) return;
        SetWindowLong(h, ExStyle, GetWindowLong(h, ExStyle) | NoActivate);
    }
}
