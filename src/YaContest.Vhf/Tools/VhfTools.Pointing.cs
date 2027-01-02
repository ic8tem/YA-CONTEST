// YA-CONTEST — GPL-3.0-or-later
// Linguetta «Puntamento»: dove conviene girare l'antenna adesso (da 144 MHz in su; a 50 e 70 MHz se si vuole) e giro
// d'ascolto a tappe. In HF non c'è: lì si gira a mano. I comandi passano da YA-CONTEST, con i suoi settori vietati.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Vhf.Kst;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    readonly PointingAdvisor _advisor = new();
    readonly ListenTour _tour = new();
    readonly RotorLink _rotor;
    readonly AimRose _aimRose = new() { MinWidth = 220, MinHeight = 220 };
    readonly StackPanel _aimRows = new() { Spacing = 2 }, _tourRows = new() { Spacing = 2 };
    TextBlock _aimTitle = null!, _aimSub = null!, _aimIn = null!, _tourState = null!;
    Button _aimGo = null!, _tourStart = null!, _tourSkip = null!;
    TextBox _tourBox = null!;
    TabItem _aimTab = null!;
    Action? _syncPointing;
    Aim? _aim;
    List<Aim> _aims = new();
    string _aimSig = "", _tourSig = "";

    // stazioni della banca dati già misurate dal mio locatore: si rifà solo se cambia uno dei due
    string _dbFrom = ""; object? _dbList; List<(string Base, double Az, int Km)> _dbAims = new();

    static readonly IBrush Forbidden = new SolidColorBrush(Color.Parse("#FF7B72"));

    Control BuildPointing()
    {
        _aimTitle = T("", Good); _aimTitle.FontSize = 20; _aimTitle.FontWeight = FontWeight.Bold;
        _aimSub = T("", Text); _aimIn = T("", Text); _aimIn.FontSize = 12;
        _aimGo = new Button { Content = "Gira", FontSize = 16, FontWeight = FontWeight.Bold, Padding = new Thickness(18, 8), Background = new SolidColorBrush(Color.Parse("#1F8A4C")), Foreground = Brushes.White, VerticalAlignment = VerticalAlignment.Center };
        _aimGo.Click += (_, _) => { if (_aim is { } a) Aim(a.Az); };
        ToolTip.SetTip(_aimRose, "Spicchi = km ancora da collegare in ogni direzione; in rosso i settori vietati. Clic = gira l'antenna lì");
        _aimRose.Picked += Aim;

        var p50 = new CheckBox { Content = "Anche a 50 e 70 MHz", IsChecked = _s.Pointing50 };
        p50.IsCheckedChanged += (_, _) => { _s.Pointing50 = p50.IsChecked == true; _s.Save(); RenderPointing(); };
        var trop = new CheckBox { Content = "Conta la previsione tropo", IsChecked = _s.PointingTropo };
        ToolTip.SetTip(trop, "Con la tropo aperta (indice oltre 2) le stazioni oltre i 200 km pesano di più in quella direzione");
        trop.IsCheckedChanged += (_, _) => { _s.PointingTropo = trop.IsChecked == true; _s.Save(); RenderPointing(); };
        var forget = new Button { Content = "Azzera gli ascolti" };
        ToolTip.SetTip(forget, "Le direzioni ascoltate da poco scendono in classifica per una ventina di minuti: così tornano subito tutte alla pari");
        forget.Click += (_, _) => { _advisor.Forget(); RenderPointing(); };

        var tip = new DockPanel(); DockPanel.SetDock(_aimGo, Dock.Right); tip.Children.Add(_aimGo);
        tip.Children.Add(new StackPanel { Children = { _aimTitle, _aimSub } });
        var mid = new StackPanel { Spacing = 8, Margin = new Thickness(8, 0), Children = { Card(tip), Title("Le migliori direzioni"), _aimRows, _aimIn, new WrapPanel { Children = { p50, trop, forget } } } };

        _tourState = T("", Muted);
        _tourBox = new TextBox { Text = _s.TourSteps, FontFamily = Mono };
        ToolTip.SetTip(_tourBox, "Azimut/secondi separati da virgole, es. 325/60, 0/60, 30/40");
        _tourBox.LostFocus += (_, _) => SaveTour();
        var fromDb = new Button { Content = "Dai quadratini più popolati" };
        ToolTip.SetTip(fromDb, "Le direzioni con più stazioni note intorno a te, dalla banca dati del robot IARU, 45 secondi l'una");
        fromDb.Click += (_, _) =>
        {
            var l = PopularSquares.Directions(Squares(), BeamLobe.Beamwidth(_s.BeamWidths, Band));
            if (l.Count == 0) { _tourState.Text = "Nessun quadratino: serve la banca dati vhf.csv e il locatore della stazione"; return; }
            _tour.Stop(); _tourBox.Text = ListenTour.Format(l.Select(a => new TourStep(a, 45))); SaveTour(); RenderTour();
        };
        var near = new NumericUpDown { Value = _s.TourKm, Minimum = 50, Maximum = 2000, Increment = 50, FormatString = "0", Width = 120, VerticalAlignment = VerticalAlignment.Center };
        near.ValueChanged += (_, _) => { _s.TourKm = (int)(near.Value ?? 750); _s.Save(); _tourSig = _aimSig = ""; RenderTour(); RenderPointing(); };
        var fromBest = new Button { Content = "Dalle migliori direzioni" };
        fromBest.Click += (_, _) =>
        {
            if (_aims.Count == 0) return;
            _tour.Stop(); _tourBox.Text = ListenTour.Format(_aims.OrderBy(a => a.Az).Select(a => new TourStep(a.Az, 60))); SaveTour(); RenderTour();
        };
        _tourStart = new Button { Content = "Avvia il giro" };
        _tourStart.Click += (_, _) => TourToggle();
        _tourSkip = new Button { Content = "Salta" }; _tourSkip.Click += (_, _) => Command(_tour.Skip());
        var stop = new Button { Content = "STOP", FontWeight = FontWeight.Bold, Background = new SolidColorBrush(Color.Parse("#B3363A")), Foreground = Brushes.White };
        ToolTip.SetTip(stop, "Ferma il giro e tutti i rotori");
        stop.Click += (_, _) => { _tour.Stop(); _link.RotorStop(); RenderTour(); };
        Button FreeBtn(string text, int dir) { var b = new Button { Content = text }; ToolTip.SetTip(b, "Gira finché non premi STOP, o fino al fine corsa"); b.Click += (_, _) => { _tour.Pause(moved: true); _link.RotorFree(dir); RenderTour(); }; return b; }
        var bar = new WrapPanel { Children = { _tourStart, _tourSkip, fromDb, fromBest } };
        var allSq = new Button { Content = "Tutti i quadratini" };
        ToolTip.SetTip(allSq, "L'elenco dei quadratini con più stazioni, quadrato per quadrato: un clic gira l'antenna lì");
        var fly = new Flyout { Placement = PlacementMode.TopEdgeAlignedRight }; fly.Opening += (_, _) => fly.Content = SquareList(); allSq.Flyout = fly;
        var within = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { T("Quadratini entro km", Muted), near, allSq } };
        within.Children[0].VerticalAlignment = VerticalAlignment.Center;
        var free = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { FreeBtn("⟲ Antiorario", -1), stop, FreeBtn("Orario ⟳", 1) } };
        var nudge = new WrapPanel();
        foreach (int d in new[] { -10, -5, -2, -1, 1, 2, 5, 10 })
        {
            var b = new Button { Content = d > 0 ? "+" + d : "−" + -d, MinWidth = 46, HorizontalContentAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 4, 4), FontFamily = Mono };
            ToolTip.SetTip(b, "Passo in gradi da dov'è l'antenna; i clic in fila si sommano");
            b.Click += (_, _) => { _tour.Pause(moved: true); _link.RotorStep(d); RenderTour(); };
            nudge.Children.Add(b);
        }
        var cqOn = new CheckBox { Content = "Gira anche mentre chiamo CQ, ogni", IsChecked = _s.TourCq, VerticalAlignment = VerticalAlignment.Center };
        ToolTip.SetTip(cqOn, "Spento: finché chiami CQ l'antenna non si muove da sola, nemmeno nelle pause. Acceso: dopo l'ultimo CQ di una direzione si ascolta tutta la pausa, poi l'antenna gira e il CQ automatico aspetta che sia arrivata (al massimo un minuto e mezzo). Se premi F1 tu, il CQ parte subito");
        cqOn.IsCheckedChanged += (_, _) => { _s.TourCq = cqOn.IsChecked == true; _s.Save(); CqToTour(); RenderTour(); };
        var cqN = new NumericUpDown { Value = Math.Clamp(_s.TourCqCount, 1, 20), Minimum = 1, Maximum = 20, Increment = 1, FormatString = "0", Width = 110, VerticalAlignment = VerticalAlignment.Center };
        cqN.ValueChanged += (_, _) => { _s.TourCqCount = (int)(cqN.Value ?? 3); _s.Save(); CqToTour(); RenderTour(); };
        var cqRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, Children = { cqOn, cqN, T("CQ", Muted) } };
        cqRow.Children[2].VerticalAlignment = VerticalAlignment.Center;
        _syncPointing = () =>
        {   // valori cambiati nella procedura guidata
            p50.IsChecked = _s.Pointing50; trop.IsChecked = _s.PointingTropo; near.Value = _s.TourKm; cqOn.IsChecked = _s.TourCq; cqN.Value = Math.Clamp(_s.TourCqCount, 1, 20);
            if (_tour.State == TourState.Stopped) _tourBox.Text = _s.TourSteps;
            _tourSig = _aimSig = ""; RenderPointing(); RenderTour();
        };
        foreach (var c in bar.Children) c.Margin = new Thickness(0, 0, 6, 4);
        var right = new StackPanel { Spacing = 8, Children = { Title("Gira a mano"), nudge, free, Title("Giro d'ascolto"), bar, _tourState, _tourRows, _tourBox, cqRow, within,
            T("Il tempo si ferma mentre trasmetti o c'è un nominativo nel campo, e finché chiami CQ (riparte un minuto dopo l'ultimo). Le tappe nei settori vietati si saltano. Se giri l'antenna in altro modo, il giro va in pausa.", Muted) } };

        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("2*,3*,3*"), Margin = new Thickness(4) };
        g.Children.Add(_aimRose);
        var ms = new ScrollViewer { Content = mid }; Grid.SetColumn(ms, 1); g.Children.Add(ms);
        var rs = new ScrollViewer { Content = right }; Grid.SetColumn(rs, 2); g.Children.Add(rs);
        return g;
    }

    string _sqFrom = ""; int _sqKm; object? _sqSrc; List<SquareInfo> _sq = new();

    /// <summary>Quadratini popolati intorno a me: si rifanno solo se cambiano locatore, raggio o banca dati.</summary>
    List<SquareInfo> Squares()
    {
        var my = MyLoc; if (!LocOk(my)) return new();
        if (my != _sqFrom || _s.TourKm != _sqKm || !ReferenceEquals(_sqSrc, _data.Squares))
        { _sqFrom = my; _sqKm = _s.TourKm; _sqSrc = _data.Squares; _sq = PopularSquares.Around(_data.Squares, my, _s.TourKm); }
        return _sq;
    }

    /// <summary>Cosa c'è in quella direzione: «Milano JN45MM 67, JN45OM 32 · Torino JN35TB 24».</summary>
    string Places(double az, int count) => PopularSquares.Text(PopularSquares.InBeam(Squares(), az, BeamLobe.Beamwidth(_s.BeamWidths, Band), count));

    /// <summary>Tutti i quadrati entro il raggio, coi quadratini più popolati: un clic su uno gira l'antenna lì.</summary>
    Control SquareList()
    {
        var box = new StackPanel { Spacing = 1 };
        var fields = PopularSquares.ByField(Squares());
        if (fields.Count == 0) box.Children.Add(T("Nessun quadratino: serve la banca dati vhf.csv e il locatore della stazione", Muted));
        foreach (var f in fields.Take(60))
        {
            var line = new WrapPanel { MaxWidth = 860 };
            line.Children.Add(T($"{f.Name} {f.Total,4}  ", Gold, true));
            foreach (var q in f.Squares.Take(12))
            {
                var b = new Button { Content = $"{q.Loc} {q.Count}", FontFamily = Mono, FontSize = 12, Padding = new Thickness(6, 1), Margin = new Thickness(0, 0, 4, 2) };
                ToolTip.SetTip(b, (q.City.Length > 0 ? q.City + " · " : "") + $"{q.Az:000}° · {q.Km} km");
                int to = (int)Math.Round(q.Az) % 360; b.Click += (_, _) => Aim(to); line.Children.Add(b);
            }
            box.Children.Add(line);
        }
        return new ScrollViewer { Content = box, MaxHeight = 460, MaxWidth = 900 };
    }

    static TextBlock Title(string t) { var b = T(t, Gold); b.FontWeight = FontWeight.SemiBold; return b; }

    void SaveTour()
    {
        ListenTour.Parse(_tourBox.Text, out var ok);
        if (!ok) { _tourState.Text = "Tappe: scrivi azimut/secondi separati da virgole, es. 325/60, 0/60"; return; }
        _s.TourSteps = (_tourBox.Text ?? "").Trim(); _s.Save(); RenderTour();
    }

    void TourToggle()
    {
        if (_tour.Running) _tour.Pause();
        else if (!PointingOn) { }   // in HF e via Luna il giro non comanda il rotore
        else if (_tour.State is TourState.Paused or TourState.PausedByHand) Command(_tour.Resume());
        else
        {
            var steps = ListenTour.Parse(_tourBox.Text, out var ok);
            if (!ok || steps.Count == 0) { _tourState.Text = "Tappe: scrivi azimut/secondi separati da virgole, es. 325/60, 0/60"; return; }
            SaveTour(); Command(_tour.Start(steps));
        }
        RenderTour();
    }

    /// <summary>Il rotore è stato girato o fermato in altro modo.</summary>
    public void PauseTour() { if (!_tour.Running) return; _tour.Pause(moved: true); RenderTour(); }

    void Command(int? az) { if (az is int a) _link.Rotor(a, step: true); RenderTour(); }

    /// <summary>Gira l'antenna a mano: un giro d'ascolto in corso si mette in pausa.</summary>
    void Aim(int az) { _tour.Pause(moved: true); _link.Rotor(az); RenderTour(); }

    /// <summary>Da 144 MHz in su sempre; a 50 e 70 MHz se l'operatore vuole; in HF no.</summary>
    internal static bool PointingFor(double lowKHz, bool also50) => lowKHz >= 100000 || lowKHz >= 50000 && also50;
    /// <summary>Via Luna la direzione delle stazioni non conta.</summary>
    bool Eme => MoonEphemeris.IsEmeContest(_link.Hello?.Contest);
    bool PointingOn => !Eme && PointingFor(YaContest.Core.Model.Band.FromName(Band)?.LowKHz ?? 144000, _s.Pointing50);

    /// <summary>Indice tropo verso una stazione, a passi di 5° e 250 km: bastano poche centinaia di percorsi per tutta la banca dati.</summary>
    double TropoTo(double az, int km) => TropoIndexAt(Math.Round(az / 5) * 5, Math.Ceiling(km / 250.0) * 250);

    /// <summary>Con la tropo aperta le stazioni lontane contano un po' di più; sotto i 200 km si arriva comunque.</summary>
    List<AimTarget> AimTargets()
    {
        var l = PlainTargets();
        if (!_s.PointingTropo || !TropoReady) return l;
        for (int i = 0; i < l.Count; i++)
            if (l[i].Km >= 200) l[i] = l[i] with { Weight = l[i].Weight * PointingAdvisor.TropoFactor(TropoTo(l[i].Az, l[i].Km)) };
        return l;
    }

    List<AimTarget> PlainTargets()
    {
        var band = Band; var my = MyLoc; var now = DateTime.UtcNow;
        var (mlon, mlat) = Locator.Center(my);
        var best = new Dictionary<string, AimTarget>(StringComparer.OrdinalIgnoreCase);
        // io stesso sono nell'elenco della chat e nella banca dati: IaruKm dà 1 km, non 0
        string me = MainLink.Base(_link.Hello.MyCall), meKst = _s.KstCall.Length > 0 ? MainLink.Base(_s.KstCall) : me;
        void Put(string call, string loc, double weight)
        {
            if (!LocOk(loc) || _link.Worked(call)) return;
            int km = Locator.IaruKm(my, loc);
            if (km < 1 || km > _s.BeamMaxKm) return;
            var key = MainLink.Base(call);
            if (key == me || key == meKst) return;
            if (best.TryGetValue(key, out var old) && old.Weight >= weight) return;
            var (lon, lat) = Locator.Center(loc);
            best[key] = new AimTarget(key, Locator.AzimuthDeg(mlat, mlon, lat, lon), km, weight, true);
        }
        foreach (var u in _users())
        {
            var q = KstBands.FromName(u.Name);
            if (q.NotQrv) continue;
            Put(u.Call, u.Locator, (u.Away ? 0.5 : 1) * (q.Has(band) == false ? 0.2 : 1));
        }
        foreach (var sp in _link.Spots)
            if (YaContest.Core.Model.Band.FromKHz(sp.FreqKHz)?.Name == band)
                Put(sp.Call, LocOk(sp.Loc) ? sp.Loc : _data.Loaded ? _data.Lookup(sp.Call).Best ?? "" : "", PointingAdvisor.SpotWeight((now - sp.TimeUtc).TotalMinutes));
        foreach (var k in _sked.Book.Items)
            if (k.Open && k.Band == band && (k.TimeUtc - now).TotalMinutes is > -3 and < 10) Put(k.Call, k.Locator, PointingAdvisor.SkedWeight * (k.Invite ? 0.25 : 1));   // un mio invito senza risposta pesa meno
        var l = best.Values.ToList();
        if (!_s.BeamUseDb || !_data.Loaded) return l;
        var all = _data.All;
        if (_dbFrom != my || !ReferenceEquals(all, _dbList))
        {
            _dbFrom = my; _dbList = all; _dbAims = new();
            foreach (var (call, loc, _) in all)
            {
                if (!LocOk(loc)) continue;
                var (lon, lat) = Locator.Center(loc);
                _dbAims.Add((MainLink.Base(call), Locator.AzimuthDeg(mlat, mlon, lat, lon), Locator.IaruKm(my, loc)));
            }
        }
        foreach (var (c, az, km) in _dbAims)
            if (km >= 1 && km <= _s.BeamMaxKm && !best.ContainsKey(c) && c != me && c != meKst && !_link.Worked(c)) l.Add(new AimTarget(c, az, km, PointingAdvisor.DbWeight, false));
        return l;
    }

    /// <summary>Il CQ di YA-CONTEST e la scelta dell'operatore passano al giro.</summary>
    void CqToTour()
    {
        _tour.CqPerStep = _s.TourCq ? Math.Clamp(_s.TourCqCount, 1, 20) : 0;
        _tour.Cq = _rotor.Now(TourBusy, DateTime.UtcNow);
    }

    bool TourBusy => _link.Rig?.Tx == true || _link.DxCall.Length >= 3;

    void PointingTick()
    {
        bool on = PointingOn;
        CqToTour(); if (_link.Connected) _rotor.TellBeams(_s.BeamWidths);
        if (on && _link.Rig?.Tx != true) _advisor.Listened(_link.RotorAz, BeamLobe.Beamwidth(_s.BeamWidths, Band));
        if (!on && _tour.Running) _tour.Pause();
        if (_tour.Running)
        {
            var next = _tour.Tick(_link.RotorAz, TourBusy);
            if (next is int a) _link.Rotor(a, tour: true);
            RenderTour();
        }
        // il consiglio arriva anche nella finestra principale: si rifà ogni 10 s anche a linguetta chiusa
        if (_tick % 10 == 2) { RenderPointing(); RenderTour(); }
        else if (_aimTab.IsSelected) PaintRose();
    }

    double[] _scores = Array.Empty<double>();

    void PaintRose() => _aimRose.Set(_scores, PointingOn ? _link.RotorAz : null, BeamLobe.Beamwidth(_s.BeamWidths, Band), _aim?.Az, _rotor.Sectors);

    void RenderPointing()
    {
        if (_aimTitle == null) return;
        if (!PointingOn || !LocOk(MyLoc))
        {
            _aims = new(); _aim = null; _scores = Array.Empty<double>(); _aimRows.Children.Clear(); _aimSig = ""; _aimIn.Text = ""; _aimGo.IsVisible = false;
            _aimTitle.Text = "Puntamento spento";
            _aimSub.Text = Eme ? "Contest via Luna: l'inseguimento è nella linguetta MS / EME." : !LocOk(MyLoc) ? "Manca il locatore della stazione in YA-CONTEST." : "Vale da 144 MHz in su; a 50 e 70 MHz con la spunta qui sotto. In HF l'antenna si gira a mano.";
            PaintRose(); _link.Advice(null, 0); return;
        }
        double beam = BeamLobe.Beamwidth(_s.BeamWidths, Band); var rot = _link.RotorAz;
        var targets = AimTargets();
        _scores = _advisor.Scores(targets, beam);
        _aims = _advisor.Best(targets, beam, rot, 5, _scores);
        _aim = _aims.FirstOrDefault();
        PaintRose();
        _link.Advice(_aim?.Az, _aim?.Live ?? 0);
        if (_aim is not { } a) { _aimTitle.Text = "Nessuna stazione da collegare"; _aimSub.Text = "Servono la chat ON4KST, il cluster o una banca dati dei locatori."; _aimGo.IsVisible = false; _aimRows.Children.Clear(); _aimSig = ""; _aimIn.Text = ""; return; }
        bool here = rot is double r0 && BeamLobe.AngleDiff(r0, a.Az) <= beam / 4;
        _aimTitle.Text = here ? $"Resta qui: {a.Az:000}°" : $"Prossima direzione: {a.Az:000}°";
        _aimSub.Text = $"{a.Live} in chat o sul cluster, altre {a.InDb} note" + (rot is double r && !here ? $" · {BeamLobe.AngleDiff(r, a.Az):0}° di rotazione" : rot == null ? " · nessun rotore: gira a mano" : "");
        _aimGo.IsVisible = rot != null && !here; _aimGo.Content = $"Gira a {a.Az:000}°";
        var names = targets.Where(t => t.Live && BeamLobe.InLobe(t.Az, a.Az, beam)).OrderByDescending(t => t.Weight * t.Km).Take(12).Select(t => $"{t.Call} {t.Km} km");
        _aimIn.Text = string.Join("   ", names);
        string TropoNote(double az) => _s.PointingTropo && TropoReady && TropoTo(az, 500) is >= 2.5 and var t ? $" · tropo {t:0.0}" : "";
        var sig = string.Join(";", _aims) + (rot == null) + _data.Squares.Count + string.Join(";", _aims.Select(x => TropoNote(x.Az)));
        if (sig == _aimSig) return;
        _aimSig = sig; _aimRows.Children.Clear();
        foreach (var x in _aims)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("60,*,Auto") };
            var az = T($"{x.Az:000}°", x == a ? Good : Text, true); az.FontSize = 15; az.FontWeight = FontWeight.Bold; az.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(az);
            var d = T((x.Live > 0 ? $"{x.Live} da collegare · {x.LiveKm} km" : $"nessuno adesso · {x.InDb} note") + (x.FarCall.Length > 0 ? $" · {x.FarCall} {x.FarKm} km" : "") + TropoNote(x.Az), Text); d.VerticalAlignment = VerticalAlignment.Center; Grid.SetColumn(d, 1); row.Children.Add(d);
            var go = new Button { Content = "Gira", Padding = new Thickness(10, 2), IsEnabled = rot != null }; int to = x.Az; go.Click += (_, _) => Aim(to); Grid.SetColumn(go, 2); row.Children.Add(go);
            _aimRows.Children.Add(row);
            if (Places(x.Az, 2) is { Length: > 0 } pl) { var w = T(pl, Muted); w.FontSize = 11.5; w.Margin = new Thickness(60, -3, 0, 2); _aimRows.Children.Add(w); }
        }
    }

    void RenderTour()
    {
        if (_tourStart == null) return;
        if (_link.Connected) _rotor.Tell(_tour);
        bool on = _tour.State != TourState.Stopped;
        var steps = on ? _tour.Steps : ListenTour.Parse(_tourBox.Text, out _);
        _tourStart.Content = _tour.Running ? "Pausa" : on ? "Riprendi" : "Avvia il giro"; _tourStart.IsEnabled = PointingOn || _tour.Running; _tourSkip.IsEnabled = on && PointingOn; _tourBox.IsEnabled = !on;
        _tourState.Text = !PointingOn && !_tour.Running ? "Puntamento spento" : _tour.State switch
        {
            TourState.Turning => $"Tappa {_tour.Index + 1}/{steps.Count}: l'antenna va a {steps[_tour.Index].Az:000}°",
            TourState.Listening => _link.RotorAz == null ? $"Gira a mano a {steps[_tour.Index].Az:000}° · ancora {_tour.Left} s" : $"In ascolto a {steps[_tour.Index].Az:000}° · ancora {_tour.Left} s",
            TourState.Calling when _link.DxCall.Length >= 3 => "In attesa: c'è un nominativo nel campo",
            TourState.Calling when !_s.TourCq => $"Fermo a {steps[_tour.Index].Az:000}°: stai chiamando CQ. Riparte un minuto dopo l'ultimo",
            TourState.Calling => $"CQ a {steps[_tour.Index].Az:000}°: {_tour.CqDone} di {_tour.CqPerStep}" + (_tour.HoldCq ? " · ascolto, poi giro" : ""),
            TourState.Waiting => "In attesa: stai trasmettendo o c'è un nominativo nel campo",
            TourState.Paused => "In pausa",
            TourState.PausedByHand => "In pausa: l'antenna è stata girata in altro modo",
            _ => !_tour.Failed ? "" : steps.Count > 0 && steps.All(x => _rotor.Sectors.At(x.Az) != null) ? "Giro fermato: tutte le tappe sono in settori vietati" : "Giro fermato: il rotore non raggiunge nessuna tappa",
        };
        if (_tour.Running && _tour.Jumped.Count > 0)
            _tourState.Text += " · saltata " + string.Join(", ", _tour.Jumped.Select(a => $"{a:000}°")) + (_tour.Jumped.All(a => _rotor.Sectors.At(a) != null) ? " (settore vietato)" : " (rifiutata da YA-CONTEST)");
        var sig = ListenTour.Format(steps) + (on ? _tour.Index : -1) + "|" + MyLoc + Band + _data.Squares.Count + string.Join(",", steps.Select(x => _rotor.Sectors.At(x.Az)?.Name));
        if (sig == _tourSig) return;
        _tourSig = sig; _tourRows.Children.Clear();
        for (int i = 0; i < steps.Count; i++)
        {
            bool cur = on && i == _tour.Index;
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*") };
            row.Children.Add(T($"{(cur ? "▶" : " ")} {steps[i].Az:000}°  {steps[i].Seconds,4} s  ", cur ? Gold : Text, true));
            var no = _rotor.Sectors.At(steps[i].Az);
            var pl = no != null ? T("si salta: settore vietato" + (no.Name.Length > 0 ? $" ({no.Name})" : ""), Forbidden) : T(Places(steps[i].Az, 2), cur ? Gold : Text); pl.TextWrapping = TextWrapping.NoWrap; pl.TextTrimming = TextTrimming.CharacterEllipsis;
            if (Places(steps[i].Az, 8) is { Length: > 0 } all) ToolTip.SetTip(pl, all);
            Grid.SetColumn(pl, 1); row.Children.Add(pl);
            _tourRows.Children.Add(row);
        }
    }
}
