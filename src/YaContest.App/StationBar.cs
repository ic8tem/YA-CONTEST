// YA-CONTEST — GPL-3.0-or-later
// Riga facoltativa sotto la striscia della radio: comandi della radio remota (solo col server IP-TRX-CTRL) e rotori
// d'antenna (solo se ce n'è almeno uno e il pannello è acceso). Senza l'una e gli altri la riga non c'è.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Radio;
using YaContest.Radio.IpTrx;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed class StationBar : Border
{
    readonly MainWindow _w;
    readonly Settings _s;
    readonly WrapPanel _wrap = new() { Margin = new Thickness(12, 3) };
    AppServices? _svc;
    IpTrxClient? _client;

    // radio remota
    readonly StackPanel _remote = Line();
    readonly TextBlock _remoteName = Ui.Text("", 12, true);
    readonly ToggleButtonLite _atu = new("ATU");
    readonly Button _fil = Small("FIL"), _swr = Small("Sblocca ROS");
    DateTime _atuHold;

    // rotori
    readonly StackPanel _cmd = Line();
    readonly ComboBox _which = new() { FontSize = 12, MinHeight = 24, Padding = new Thickness(6, 1), VerticalAlignment = VerticalAlignment.Center };
    readonly TextBox _deg = new() { Width = 52, MinHeight = 24, FontSize = 12, Padding = new Thickness(4, 2), Watermark = "gradi", VerticalAlignment = VerticalAlignment.Center, FontFamily = Ui.Mono };
    readonly List<Chip> _chips = new();
    readonly Button _listen = Small("");   // IC-9700: il SUB
    readonly TextBlock _hint = Ui.Text("", 12, true, "YaMult2");
    readonly Button _hintGo = Small("Gira");
    double? _hintAz;
    // giro d'ascolto del modulo VHF messo in pausa da un altro comando: si vede anche col pannello dei rotori spento
    readonly StackPanel _tour = Line();
    readonly TextBlock _tourText = Ui.Text("Giro in pausa", 12, true, "YaMult2");
    readonly Button _tourGo = Small("Riprendi"), _tourBack = Small("Torna a");
    readonly ToggleButtonLite _moonBtn = new("Luna");
    readonly TextBlock _moonText = Ui.Text("", 12, true, "YaText", true);
    bool _filling; RotorUnit? _whichShown;   // cambiando banda la scelta torna da sola su «Tutti»

    sealed record Chip(RotorUnit Unit, Border Box, TextBlock Name, CompassRose Rose, TextBlock Az, TextBlock Target, TextBlock Flag, Button Dx, Button Stop);

    public StationBar(MainWindow w, Settings s)
    {
        _w = w; _s = s;
        Child = _wrap; IsVisible = false; BorderThickness = new Thickness(0, 0, 0, 1);
        this.Res(BackgroundProperty, "YaStrip"); this.Res(BorderBrushProperty, "YaBorder");

        _listen.Margin = new Thickness(0, 2, 14, 2);
        ToolTip.SetTip(_listen, "Sulla radio è scelto il SUB: log, numeri e rotore restano sul MAIN, da dove si trasmette. Clic: scambia MAIN e SUB");
        _listen.Click += (_, _) => { _svc?.SwapMainSub(); _w.FocusCall(); };
        _remote.Children.Add(_remoteName); _remote.Children.Add(_atu); _remote.Children.Add(_fil); _remote.Children.Add(_swr);
        _atu.Click += (_, _) =>
        {
            if (_svc?.RemoteTuner is not bool on) return;
            _svc.SetRemoteTuner(!on);
            _atuHold = DateTime.UtcNow.AddSeconds(5);   // il server rilegge la radio ogni qualche secondo
            Refresh(); _w.FocusCall();
        };
        _fil.Click += (_, _) => OpenFilterMenu();
        ToolTip.SetTip(_fil, "Larghezza del filtro della radio remota: si legge quella che la radio ha davvero, clic per cambiarla");
        ToolTip.SetTip(_swr, "Il server ha fermato la trasmissione per ROS alto. Controlla l'antenna, poi sblocca");
        _swr.Click += (_, _) => { _svc?.UnlockRemoteSwr(); _w.FocusCall(); };

        ToolTip.SetTip(_tourText, "Il giro d'ascolto del modulo VHF si è fermato perché l'antenna è stata girata o fermata in altro modo");
        ToolTip.SetTip(_tourGo, "Il giro d'ascolto riparte dalla tappa dov'era");
        ToolTip.SetTip(_tourBack, "Riporta l'antenna nella direzione di prima; il giro resta in pausa");
        _tourGo.Click += (_, _) => { _svc?.TourResume(); _w.FocusCall(); };
        _tourBack.Click += (_, _) => { _svc?.TourBack(); _w.FocusCall(); };
        _tourText.VerticalAlignment = VerticalAlignment.Center; _tour.IsVisible = false;
        foreach (var c in new Control[] { _tourText, _tourGo, _tourBack }) _tour.Children.Add(c);

        var dx = Small("→ DX"); var lp = Small("LP"); var stop = Small("STOP");
        stop.FontWeight = FontWeight.Bold;
        ToolTip.SetTip(_which, "Rotore comandato. «Tutti» = quelli della banda in uso, ognuno col suo scostamento. Cambiando banda si torna qui su «Tutti»");
        ToolTip.SetTip(dx, "Gira verso la stazione nel campo nominativo (Alt+L)");
        ToolTip.SetTip(lp, "Percorso lungo (Alt+Maiusc+L)");
        ToolTip.SetTip(stop, "Ferma tutti i rotori (Ctrl+Maiusc+B)");
        ToolTip.SetTip(_deg, "Scrivi i gradi e premi Invio; con un rotore anche in elevazione azimut/elevazione, es. 120/35");
        dx.Click += (_, _) => { _svc?.RotateToCurrent(); _w.FocusCall(); };
        lp.Click += (_, _) => { _svc?.RotateToCurrent(true); _w.FocusCall(); };
        stop.Click += (_, _) => { _svc?.StopRotor(); _w.FocusCall(); };
        _deg.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape) { _deg.Text = ""; _w.FocusCall(); return; }
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            var ae = (_deg.Text ?? "").Split('/');
            if (ae.Length == 2 && double.TryParse(ae[0].Trim(' ', '°').Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var za) && za is >= 0 and <= 360
                && double.TryParse(ae[1].Trim(' ', '°').Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var ze) && ze is >= 0 and <= 180)
            { _svc?.RotateTo(za, null, ze); _deg.Text = ""; _w.FocusCall(); return; }
            if (double.TryParse((_deg.Text ?? "").Trim().TrimEnd('°').Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d is >= 0 and <= 360)
            { _svc?.RotateTo(d); _deg.Text = ""; _w.FocusCall(); }
            else { _w.Toast("Rotore: scrivi un numero da 0 a 360"); _deg.SelectAll(); }
        };
        _which.SelectionChanged += (_, _) =>
        {
            if (_filling || _svc == null) return;
            int i = _which.SelectedIndex;
            _svc.Rotors.SetBand(_w.CurrentBand);
            _svc.Rotors.Selected = i > 0 && i <= _svc.Rotors.Units.Count ? _svc.Rotors.Units[i - 1] : null;
            Refresh(); _w.FocusCall();
        };
        var ccw = Small("⟲"); var cw = Small("⟳");
        ToolTip.SetTip(ccw, "Giro libero antiorario: l'antenna gira finché non premi STOP, o fino al fine corsa");
        ToolTip.SetTip(cw, "Giro libero orario: l'antenna gira finché non premi STOP, o fino al fine corsa");
        ccw.Click += (_, _) => { _svc?.RotateFree(-1); _w.FocusCall(); }; cw.Click += (_, _) => { _svc?.RotateFree(1); _w.FocusCall(); };
        // passi: un menu con ±1, ±2, ±5, ±10 che resta aperto, così si può cliccare più volte
        var steps = Small("±°");
        ToolTip.SetTip(steps, "Passi di 1, 2, 5 e 10 gradi: i clic in fila si sommano");
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
        foreach (int d in new[] { -10, -5, -2, -1, 1, 2, 5, 10 })
        {
            var b = Small(d > 0 ? "+" + d : "−" + -d); b.MinWidth = 38; b.HorizontalContentAlignment = HorizontalAlignment.Center;
            b.Click += (_, _) => _svc?.RotateStep(d); sp.Children.Add(b);
        }
        steps.Flyout = new Flyout { Content = sp, Placement = PlacementMode.Bottom };
        ToolTip.SetTip(_moonBtn, "L'antenna segue la Luna, in azimut e (se il rotore ce l'ha) in elevazione. Si spegne con STOP o con qualunque altro comando al rotore");
        _moonBtn.Click += (_, _) => { _svc?.SetMoon(!_svc.MoonOn); _w.FocusCall(); };
        _moonText.VerticalAlignment = VerticalAlignment.Center;
        _hint.VerticalAlignment = VerticalAlignment.Center; _hintGo.IsVisible = false;
        ToolTip.SetTip(_hintGo, "Gira l'antenna nella direzione scritta qui accanto");
        _hintGo.Click += (_, _) => { if (_hintAz is double a) _svc?.RotateTo(a); _w.FocusCall(); };
        foreach (var c in new Control[] { _which, _deg, steps, dx, lp, ccw, cw, stop, _moonBtn, _moonText, _hint, _hintGo }) _cmd.Children.Add(c);
    }

    static StackPanel Line() => new() { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 2, 14, 2), VerticalAlignment = VerticalAlignment.Center };
    static Button Small(string t) => new() { Content = t, FontSize = 12, Padding = new Thickness(7, 2), MinHeight = 24, VerticalAlignment = VerticalAlignment.Center };

    /// <summary>I servizi sono (ri)partiti: rotori e radio remota possono essere altri.</summary>
    public void Attach(AppServices? svc)
    {
        if (_svc != null) _svc.RotorsChanged -= Refresh;
        _svc = svc;
        if (svc != null) svc.RotorsChanged += Refresh;
        Rebuild(); Refresh();
    }

    void Rebuild()
    {
        _wrap.Children.Clear(); _chips.Clear();
        _client = _svc?.RemoteClient;
        if (_client != null) _wrap.Children.Add(_remote);
        if (_svc?.ListenText is { Length: > 0 } lt) { _listen.Content = lt + "  ⇄"; _wrap.Children.Add(_listen); }
        var units = _s.RotorPanelOn && _svc != null ? _svc.Rotors.Units : Array.Empty<RotorUnit>();
        if (units.Count > 0)
        {
            _which.IsVisible = units.Count > 1;
            _wrap.Children.Add(_cmd);
            foreach (var u in units) { var c = MakeChip(u, units.Count > 1); _chips.Add(c); _wrap.Children.Add(c.Box); }
            FillWhich();
        }
        _wrap.Children.Add(_tour);
        ShowTour();
    }

    void ShowTour()
    {
        int? at = _svc?.TourPausedAt;
        _tour.IsVisible = at != null;
        if (at is int b) { _tourBack.Content = $"Torna a {b}°"; _tourBack.IsVisible = _svc?.TourIsBack == false; }
        IsVisible = _wrap.Children.Count > 1 || at != null;
    }

    /// <summary>Il SUB è comparso, sparito o ha cambiato frequenza.</summary>
    public void ListenChanged()
    {
        var t = _svc?.ListenText ?? "";
        if (_wrap.Children.Contains(_listen) != t.Length > 0) { Rebuild(); Refresh(); }
        else if (t.Length > 0) _listen.Content = t + "  ⇄";
    }

    void FillWhich()
    {
        if (_svc == null) return;
        var items = new List<string> { "Tutti" }; items.AddRange(_svc.Rotors.Units.Select(u => u.Name));
        if (_which.ItemsSource is List<string> old && old.SequenceEqual(items) && ReferenceEquals(_whichShown, _svc.Rotors.Selected)) return;
        _filling = true;
        _which.ItemsSource = items;
        _whichShown = _svc.Rotors.Selected;
        _which.SelectedIndex = _svc.Rotors.Selected is { } s ? _svc.Rotors.Units.ToList().IndexOf(s) + 1 : 0;
        _filling = false;
    }

    Chip MakeChip(RotorUnit u, bool own)
    {
        var name = Ui.Text(u.Name, 12, true);
        var rose = new CompassRose { Width = 24, Height = 24 };
        var az = Ui.Text("", 17, true, "YaText", true); az.MinWidth = 44; az.TextAlignment = TextAlignment.Right;
        var target = Ui.Text("", 12, false, "YaMuted", true);
        var flag = Ui.Text("", 11, true, "YaMult1");
        var dx = Small("→ DX"); var stop = Small("STOP");
        dx.IsVisible = stop.IsVisible = own;
        ToolTip.SetTip(dx, "Gira solo questo rotore verso la stazione nel campo nominativo");
        ToolTip.SetTip(stop, "Ferma solo questo rotore");
        dx.Click += (_, _) => { _svc?.RotateToCurrent(false, u); _w.FocusCall(); };
        stop.Click += (_, _) => { _svc?.StopRotor(u); _w.FocusCall(); };
        var line = Line(); line.Margin = new Thickness(0);
        foreach (var c in new Control[] { name, rose, az, target, flag, dx, stop }) { c.VerticalAlignment = VerticalAlignment.Center; line.Children.Add(c); }
        var box = new Border { Child = line, CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1), Padding = new Thickness(6, 1), Margin = new Thickness(0, 2, 8, 2) };
        return new Chip(u, box, name, rose, az, target, flag, dx, stop);
    }

    public void Refresh()
    {
        var svc = _svc;
        if (svc == null) return;
        if (svc.RemoteClient != _client || !_chips.Select(x => x.Unit).SequenceEqual(_s.RotorPanelOn ? svc.Rotors.Units : Array.Empty<RotorUnit>())) Rebuild();
        if (_client is { } c) RefreshRemote(svc, c);
        ShowTour();
        if (_chips.Count == 0) return;
        FillWhich();
        var hint = svc.RotorHint();
        _hintAz = hint?.Az; _hint.Text = hint?.Text ?? (svc.RotorsNow.Count == 0 ? svc.NoRotorHere : ""); _hintGo.IsVisible = hint != null;
        bool moon = svc.MoonOn || svc.IsEme;
        _moonBtn.IsVisible = _moonText.IsVisible = moon;
        if (moon) { _moonBtn.SetOn(svc.MoonOn); var mt = svc.MoonText; if (_moonText.Text != mt) _moonText.Text = mt; }
        var active = svc.RotorsNow;
        foreach (var x in _chips)
        {
            var u = x.Unit;
            var brush = ColorOf(u.Color);
            if (x.Name.Text != u.Name) x.Name.Text = u.Name;
            if (brush != null) x.Name.Foreground = brush; else x.Name.Res(TextBlock.ForegroundProperty, "YaMult");
            x.Rose.Set(u.Azimuth, u.Target, u.Config.Bidirectional, brush, _s.RotorShowSectors ? u.Config.SectorList : null);
            x.Az.Text = (u.Azimuth is double a ? $"{a:0}°" : "—") + (u.Config.Elevation && u.Rotator.ElevationDeg is double el ? $" / {el:0}°" : "");
            x.Target.Text = (u.Target is double t ? $"→ {t:0}°" : "") + (u.RampPercent is int pct ? $" {pct}%" : "");
            bool ok = u.Rotator.Status == DeviceStatus.Connected;
            x.Flag.Text = u.Alarm != RotorAlarm.None ? "BLOCCATO" : !ok ? "non collegato" : u.InOverlap ? "OVERLAP" : "";
            // bordo acceso = lo muove Alt+L (banda in uso o rotore scelto)
            bool on = active.Contains(u);
            x.Box.Res(BorderBrushProperty, u.Alarm != RotorAlarm.None ? "YaMult1" : on ? "YaAccent" : "YaBorder");
            x.Box.Opacity = on ? 1 : 0.65;
            var tip = u.Alarm == RotorAlarm.Stalled ? "Fermato: la posizione non cambiava" : u.Alarm == RotorAlarm.TooLong ? "Fermato: girava da troppo tempo"
                : u.Alarm == RotorAlarm.WrongWay ? "Fermato: girava dalla parte opposta"
                : u.CommandError.Length > 0 ? u.CommandError : !ok && u.Rotator.LastError.Length > 0 ? u.Rotator.LastError
                : on ? "Alt+L muove questo rotore" : "Non serve la banda in uso: Alt+L non lo muove";
            if (ToolTip.GetTip(x.Box) as string != tip) ToolTip.SetTip(x.Box, tip);
        }
    }

    void RefreshRemote(AppServices svc, IpTrxClient c)
    {
        var t = c.Telemetry;
        bool ok = c.Connected && c.HasTelemetry && t.CatOk;
        var name = ok && t.RigName.Length > 0 ? t.RigName : "Radio remota";
        if (_remoteName.Text != name) _remoteName.Text = name;
        var atu = svc.RemoteTuner;
        _atu.IsEnabled = ok && atu != null && !t.Transmitting && DateTime.UtcNow >= _atuHold;
        if (DateTime.UtcNow >= _atuHold) _atu.SetOn(atu == true);
        var tip = atu == null ? "Accordatore: la radio non lo dichiara, oppure il server è precedente alla 0.6.3" : atu == true ? "Accordatore d'antenna inserito: clic per escluderlo" : "Accordatore d'antenna escluso: clic per inserirlo";
        if (ToolTip.GetTip(_atu) as string != tip) ToolTip.SetTip(_atu, tip);
        _fil.IsEnabled = ok && !t.Transmitting;
        _fil.Content = t.PassbandHz > 0 ? $"FIL {t.PassbandHz} Hz" : "FIL";
        _swr.IsVisible = t.TxBlocked;
        if (t.TxBlocked) _swr.Res(Button.BackgroundProperty, "YaDupe");
    }

    void OpenFilterMenu()
    {
        if (_client is not { } c) return;
        int now = c.Telemetry.PassbandHz;
        var items = new List<MenuItem>();
        foreach (var hz in IpTrxFilters.Widths(c.Telemetry.Mode))
        {
            var m = new MenuItem { Header = $"{hz} Hz", FontWeight = hz == now ? FontWeight.Bold : FontWeight.Normal };
            m.Click += (_, _) => { _svc?.SetRemoteFilter(hz); _w.FocusCall(); };
            items.Add(m);
        }
        if (items.Count > 0) new MenuFlyout { ItemsSource = items }.ShowAt(_fil);
    }

    public static IBrush? ColorOf(string c) => c.Length > 0 && Color.TryParse(c, out var x) ? new SolidColorBrush(x) : null;
}

/// <summary>Pulsante acceso / spento secondo quello che dice la radio, non secondo il clic.</summary>
public sealed class ToggleButtonLite : Button
{
    protected override Type StyleKeyOverride => typeof(Button);
    bool? _on;
    public ToggleButtonLite(string text) { Content = text; FontSize = 12; Padding = new Thickness(7, 2); MinHeight = 24; VerticalAlignment = VerticalAlignment.Center; }
    public void SetOn(bool on)
    {
        if (_on == on) return;
        _on = on;
        if (on) { this.Res(BackgroundProperty, "YaMult"); Foreground = Brushes.Black; }
        else { ClearValue(BackgroundProperty); ClearValue(ForegroundProperty); }
    }
}

/// <summary>Piccola rosa dei venti: lancetta della posizione, tacca della destinazione.</summary>
public sealed class CompassRose : Control
{
    double? _az, _target; bool _bidir; IBrush? _brush; IReadOnlyList<RotorSector>? _no;

    public void Set(double? az, double? target, bool bidir, IBrush? brush, IReadOnlyList<RotorSector>? forbidden = null)
    {
        bool same = _az == az && _target == target && _bidir == bidir && (_brush as SolidColorBrush)?.Color == (brush as SolidColorBrush)?.Color && ReferenceEquals(_no, forbidden);
        _no = forbidden; _az = az; _target = target; _bidir = bidir; _brush = brush;
        if (!same) InvalidateVisual();
    }

    public override void Render(DrawingContext ctx)
    {
        double r = Math.Min(Bounds.Width, Bounds.Height) / 2 - 1;
        var c = new Point(Bounds.Width / 2, Bounds.Height / 2);
        Point P(double a, double k) => c + new Point(k * r * Math.Sin(a * Math.PI / 180), -k * r * Math.Cos(a * Math.PI / 180));
        ctx.DrawEllipse(null, new Pen(Themes.Brush("YaMuted"), 1), c, r, r);
        foreach (var n in _no ?? Array.Empty<RotorSector>()) ctx.DrawGeometry(MapCanvas.Forbidden, null, MapCanvas.Wedge(c, n, r));
        for (int a = 0; a < 360; a += 90) ctx.DrawLine(new Pen(Themes.Brush("YaMuted"), 1), P(a, a == 0 ? 0.6 : 0.8), P(a, 1));
        var b = _brush ?? Themes.Brush("YaMult");
        if (_target is double t) ctx.DrawEllipse(Themes.Brush("YaText"), null, P(t, 0.9), 2, 2);
        if (_az is double az) ctx.DrawLine(new Pen(b, 2.5), _bidir ? P(az + 180, 0.85) : c, P(az, 0.85));
    }
}
