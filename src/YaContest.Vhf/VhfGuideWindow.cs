// YA-CONTEST — GPL-3.0-or-later
// Procedura guidata del modulo VHF, una pagina alla volta (logica in VhfGuide.cs, prove in VhfGuideTrials.cs).
//  - «Avanti» conferma la pagina e la salva; «Finisci dopo» (Esc) esce e tiene le pagine confermate; «Annulla» non cambia niente.
//  - Le prove partono solo col clic: Invio non le preme mai. Nessuna muove l'antenna, trasmette o scrive in chat.
//  - La password della chat la scrive l'operatore: campo nascosto, salvata come dalla finestra «Impostazioni…».
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Vhf.Kst;
using YaContest.Vhf.Tools;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf;

/// <summary>Quello che la guida chiede alla finestra del modulo.</summary>
public sealed record VhfGuideHost(Func<VhfGuideFacts> Facts, Action<int> SwitchRoom, Func<IKstClient> NewChat, Action ChatDone, string ClientName);

public sealed class VhfGuideWindow : Window
{
    readonly VhfSettings _s;
    readonly VhfGuideHost _h;
    readonly VhfGuide _g;
    readonly VhfGuideProgress _p;
    readonly Dictionary<VhfGuidePage, (Button B, TextBlock Mark)> _list = new();
    readonly StackPanel _side = new() { Margin = new Thickness(8), Spacing = 1 }, _body = new() { Spacing = 12, Margin = new Thickness(16, 4, 16, 12) };
    readonly TextBlock _title, _count, _state, _error;
    readonly ScrollViewer _scroll = new();
    readonly Button _back = new() { Content = "Indietro" }, _skip = new() { Content = "Salta" }, _next = new() { Content = "Avanti", IsDefault = true, MinWidth = 90, HorizontalContentAlignment = HorizontalAlignment.Center };
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    List<VhfGuidePage> _pages = new();
    VhfGuidePage _page;
    Action? _live;                          // parti della pagina che si aggiornano da sole
    CancellationTokenSource _trial = new();
    bool _finished, _cancelled;

    /// <summary>Le impostazioni sono cambiate: la finestra del modulo le rilegge.</summary>
    public bool Changed { get; private set; }

    /// <param name="at">Pagina da cui partire; null = da dov'era rimasta.</param>
    public VhfGuideWindow(VhfSettings s, VhfGuideHost host, VhfGuidePage? at = null)
    {
        _s = s; _h = host; _g = new VhfGuide(s); _p = s.Guide;
        Title = "Procedura guidata del modulo VHF"; Width = 860; Height = 620; MinWidth = 700; MinHeight = 440;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Resources.ThemeDictionaries[ThemeVariant.Dark] = Palette("#171E27", "#11161D", "#2B3645", "#E6EDF3", "#8A97A8", "#4BD97A", "#FFB340", "#6FB1FF", "#22324A");
        Resources.ThemeDictionaries[ThemeVariant.Light] = Palette("#FFFFFF", "#F0F2F6", "#D5DCEA", "#000000", "#5F6873", "#0F7A40", "#A85C00", "#1F6FD1", "#E3EFFC");
        Res(this, BackgroundProperty, "GPanel");

        _title = T("", 20, true); _count = T("", 12, false, "GMuted"); _state = T("", 14, true); _error = T("", 13, true, "GCheck");
        var all = new CheckBox { Content = "Mostra tutto", IsChecked = _p.All, Margin = new Thickness(16, 6, 8, 10) };
        ToolTip.SetTip(all, "Anche le pagine e le bande che ora non servono: altre bande, nessun rotore, nessun SDR");
        all.IsCheckedChanged += (_, _) => { _p.All = all.IsChecked == true; List(); Go(_pages.Contains(_page) ? _page : _pages[0]); };

        var cancel = new Button { Content = "Annulla" };
        ToolTip.SetTip(cancel, "Chiude e non cambia niente: anche le pagine già confermate tornano com'erano");
        cancel.Click += (_, _) => { _cancelled = true; Close(); };
        var later = new Button { Content = "Finisci dopo", IsCancel = true };
        ToolTip.SetTip(later, "Chiude e tiene le pagine già confermate. Si riprende da qui col pulsante «Procedura guidata» (Esc)");
        later.Click += (_, _) => Close();
        ToolTip.SetTip(_skip, "Va avanti senza cambiare questa pagina");
        ToolTip.SetTip(_next, "Conferma questa pagina e la salva");
        _back.Click += (_, _) => Step(-1);
        _skip.Click += (_, _) => { _g.Skip(_page); Step(1); };
        _next.Click += (_, _) => Next();
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { later, _back, _skip, _next } };
        var btns = new DockPanel { Margin = new Thickness(12), LastChildFill = false };
        DockPanel.SetDock(cancel, Dock.Left); DockPanel.SetDock(right, Dock.Right); btns.Children.Add(cancel); btns.Children.Add(right);

        var head = new StackPanel { Spacing = 6, Margin = new Thickness(16, 12, 16, 8), Children = { _count, _title, Res(new Border { Child = _state, Padding = new Thickness(10, 8), CornerRadius = new CornerRadius(4) }, Border.BackgroundProperty, "GBg") } };
        _scroll.Content = _body; _error.Margin = new Thickness(16, 4, 16, 8);
        var page = new DockPanel();
        DockPanel.SetDock(head, Dock.Top); DockPanel.SetDock(_error, Dock.Bottom);
        page.Children.Add(head); page.Children.Add(_error); page.Children.Add(_scroll);

        var left = new DockPanel { Width = 215 }; DockPanel.SetDock(all, Dock.Bottom);
        left.Children.Add(all); left.Children.Add(new ScrollViewer { Content = _side });
        var bar = Res(new Border { Child = btns, BorderThickness = new Thickness(0, 1, 0, 0) }, Border.BorderBrushProperty, "GBorder");
        var side = Res(new Border { Child = left, BorderThickness = new Thickness(0, 0, 1, 0) }, Border.BorderBrushProperty, "GBorder");
        DockPanel.SetDock(bar, Dock.Bottom); DockPanel.SetDock(side, Dock.Left);
        Content = new DockPanel { Children = { bar, side, page } };

        List(); Go(at is { } p && _pages.Contains(p) ? p : VhfGuide.Resume(_p, _pages));
        Opened += (_, _) =>
        {
            if (Screens.ScreenFromWindow(this) is { } scr)   // schermi piccoli: la finestra sta tutta nell'area di lavoro
            {
                var wa = scr.WorkingArea.Size.ToSize(scr.Scaling);
                Width = Math.Min(Width, wa.Width - 20); Height = Math.Min(Height, wa.Height - 50);
            }
            _timer.Start(); _next.Focus();
        };
        _timer.Tick += (_, _) => Refresh();
        Closing += (_, _) =>
        {
            _timer.Stop(); _trial.Cancel();
            if (_cancelled) _g.Cancel();
            else if (_finished) { _p.Offer = false; _p.Page = ""; }
            else _p.Page = _page.ToString();
            Changed = _g.Changed;
            _s.Save();
        };
    }

    static ResourceDictionary Palette(params string[] c)
    {
        var d = new ResourceDictionary();
        foreach (var (k, v) in new[] { "GPanel", "GBg", "GBorder", "GText", "GMuted", "GOk", "GCheck", "GNew", "GSel" }.Zip(c)) d[k] = new SolidColorBrush(Color.Parse(v));
        return d;
    }

    /// <summary>Colore del tema, chiaro o scuro.</summary>
    C Res<C>(C c, AvaloniaProperty p, string key) where C : Control { c.Bind(p, this.GetResourceObservable(key)); return c; }

    TextBlock T(string text, double size = 14, bool bold = false, string color = "GText") =>
        Res(new TextBlock { Text = text, FontSize = size, FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal, TextWrapping = TextWrapping.Wrap }, TextBlock.ForegroundProperty, color);

    // ------------------------------------------------------------------ elenco, passi e stato
    void List()
    {
        _pages = VhfGuide.Pages(_h.Facts(), _p.All); _list.Clear(); _side.Children.Clear();
        foreach (var p in _pages)
        {
            var mark = T("", 13, true); mark.Width = 18;
            var b = new Button
            {
                Content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, Children = { mark, T(VhfGuide.Title(p), 13) } },
                HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left, Padding = new Thickness(8, 6), Background = Brushes.Transparent,
            };
            b.Click += (_, _) => Go(p);
            _list[p] = (b, mark); _side.Children.Add(b);
        }
    }

    void Step(int by) => Go(_pages[Math.Clamp(_pages.IndexOf(_page) + by, 0, _pages.Count - 1)]);

    void Next()
    {
        if (_g.Confirm(_page, _h.Facts()) is { } bad) { _error.Text = bad; return; }
        _s.Save();
        if (_page == _pages[^1]) { _finished = true; Close(); return; }
        Step(1);
    }

    void Go(VhfGuidePage p)
    {
        _trial.Cancel(); _trial = new();
        _page = p; _live = null; _error.Text = ""; _body.Children.Clear();
        _count.Text = $"Pagina {_pages.IndexOf(p) + 1} di {_pages.Count}"; _title.Text = VhfGuide.Title(p);
        switch (p)
        {
            case VhfGuidePage.Link: LinkPage(); break;
            case VhfGuidePage.Chat: ChatPage(); break;
            case VhfGuidePage.Alerts:
                Say("Gli avvisi compaiono a video e restano finché non rispondi. Niente si muove da solo: la radio e l'antenna cambiano solo quando premi «Vai».");
                Box("Avviso degli sked, che resta a video finché non rispondi", s => s.SkedAlert, (s, v) => s.SkedAlert = v);
                Row("Minuti prima", Num(_g.Draft.SkedLeadMinutes, 1, 30, 1, (s, v) => s.SkedLeadMinutes = (int)v));
                Box("Suono agli avvisi degli sked", s => s.SkedSound, (s, v) => s.SkedSound = v);
                Box("Avviso se due sked sono a meno di 5 minuti, o se dopo 5 minuti il QSO non c'è", s => s.SkedRescue, (s, v) => s.SkedRescue = v);
                Box("«Vai» gira anche l'antenna verso la stazione", s => s.SkedRotate, (s, v) => s.SkedRotate = v);
                Box("Avviso (senza suono) dei messaggi scritti a te e della chat caduta", s => s.KstAlert, (s, v) => s.KstAlert = v);
                Box("Avviso (senza suono) un minuto prima del riflesso più forte verso la stazione scelta", s => s.PlaneAlert, (s, v) => s.PlaneAlert = v);
                Box("Mostra gli avvisi anche nella finestra di YA-CONTEST", s => s.MainAlerts, (s, v) => s.MainAlerts = v);
                break;
            case VhfGuidePage.Planes: PlanesPage(); break;
            case VhfGuidePage.Antenna: AntennaPage(); break;
            case VhfGuidePage.Tour: TourPage(); break;
            case VhfGuidePage.Terrain: TerrainPage(); break;
            case VhfGuidePage.Panadapter:
                Say("La linguetta «Panadapter» mostra lo spettro dall'SDR o dalla radio scelti in YA-CONTEST. Si apre col pulsante «Apri il panadapter»: intanto quello di YA-CONTEST si chiude, perché l'SDR lo usa un programma alla volta.");
                Box("Nomi delle stazioni sopra lo spettro", s => s.PanSpots, (s, v) => s.PanSpots = v);
                Box("Skimmer CW: legge i nominativi in CW su tutta la banda", s => s.SkimmerOn, (s, v) => s.SkimmerOn = v);
                Box("Skimmer RTTY", s => s.RttySkimmerOn, (s, v) => s.RttySkimmerOn = v);
                break;
            case VhfGuidePage.Extras: ExtrasPage(); break;
        }
        _back.IsEnabled = p != _pages[0];
        _skip.IsVisible = p != _pages[^1];
        _next.Content = p == _pages[^1] ? "Fine" : "Avanti";
        _scroll.Offset = default;
        Refresh();
        _next.Focus();
    }

    /// <summary>Stato di tutte le pagine: ogni secondo e dopo ogni modifica.</summary>
    void Refresh()
    {
        var f = _h.Facts();
        foreach (var (p, (b, mark)) in _list)
        {
            if (p == _page) Res(b, BackgroundProperty, "GSel"); else b.Background = Brushes.Transparent;
            bool pending = p != _page && _g.Pending(p);
            var r = VhfGuide.State(p, _g.Draft, f, _p.All);
            mark.Text = pending ? "●" : Sign(r.State); Res(mark, TextBlock.ForegroundProperty, pending ? "GNew" : Colour(r.State));
            ToolTip.SetTip(b, pending ? "scritta ma non confermata: premi «Avanti» in quella pagina" : SetupGuide.StateName(r.State));
            if (p != _page) continue;
            _state.Text = $"{Sign(r.State)}  {Lang.T(SetupGuide.StateName(r.State))} — {Lang.T(r.Text)}";
            Res(_state, TextBlock.ForegroundProperty, Colour(r.State));
        }
        _live?.Invoke();
    }

    static string Sign(GuideState s) => s switch { GuideState.Ok => "✓", GuideState.Check => "!", _ => "–" };
    static string Colour(GuideState s) => s switch { GuideState.Ok => "GOk", GuideState.Check => "GCheck", _ => "GMuted" };

    // ------------------------------------------------------------------ pagine
    void LinkPage()
    {
        Say("Il modulo VHF lavora insieme a YA-CONTEST: prende da lì il log, la banda, il nominativo e il locatore della stazione, e gli manda i tuoi clic. Qui non c'è niente da scrivere.");
        var tip = Say(""); Res(tip, TextBlock.ForegroundProperty, "GCheck");
        _live = () =>
        {
            var f = _h.Facts();
            tip.Text = !f.Linked ? "Apri YA-CONTEST e controlla che «Collegamento modulo VHF» sia acceso in Impostazioni › Rete."
                : !YaContest.Core.Geo.Locator.IsValid(f.MyLoc) ? "Scrivi il locatore in YA-CONTEST, Impostazioni › Stazione." : "";
            tip.IsVisible = tip.Text.Length > 0;
        };
        Say("La guida mostra solo le pagine utili alle bande del contest aperto e agli apparati collegati. Con «Mostra tutto», in basso a sinistra, le vedi tutte.");
        Say("«Avanti» conferma la pagina e la salva. Puoi uscire quando vuoi: quello che hai confermato resta.");
    }

    void ChatPage()
    {
        var f0 = _h.Facts();
        Say("La chat ON4KST serve per mettersi d'accordo e fissare gli sked. Ci vuole un'iscrizione su on4kst.org. Il modulo non scrive mai da solo in chat.");
        Edit("Nominativo", s => s.KstCall, (s, v) => s.KstCall = v, mark: f0.MyCall);
        Edit("Password", s => s.KstPassword, (s, v) => s.KstPassword = v, true);
        Say("La password resta su questo PC, ma viaggia in chiaro: usane una solo per la chat.", 12, "GMuted");
        var rooms = new ComboBox { ItemsSource = new[] { "automatica (dalla banda)" }.Concat(KstProtocol.Rooms.Select(r => $"{r.Id} · {r.Name}")).ToList(), MinWidth = 260 };
        int At() => Math.Max(0, Array.FindIndex(KstProtocol.Rooms, r => r.Id == _g.Draft.KstRoom) + 1);
        rooms.SelectedIndex = At();
        rooms.SelectionChanged += (_, _) => { _g.Draft.KstRoom = rooms.SelectedIndex <= 0 ? 0 : KstProtocol.Rooms[rooms.SelectedIndex - 1].Id; Refresh(); };
        Row("Stanza", rooms);
        var here = T("", 13); here.VerticalAlignment = VerticalAlignment.Center;
        var move = NoEnter(new Button { Margin = new Thickness(12, 0, 0, 0) });
        int to = 0;
        move.Click += (_, _) => { if (_h.Facts().Room > 0) _h.SwitchRoom(to); else rooms.SelectedIndex = Array.FindIndex(KstProtocol.Rooms, r => r.Id == to) + 1; Refresh(); };
        var place = new DockPanel(); DockPanel.SetDock(move, Dock.Right); place.Children.Add(move); place.Children.Add(here); _body.Children.Add(place);
        _live = () =>
        {
            var f = _h.Facts(); int set = _g.Draft.KstRoom, auto = KstRooms.Wanted(f.Band, f.Bands);
            here.Text = f.Room > 0 ? $"Adesso sei nella stanza {KstRooms.Name(f.Room)}." : set == 0 && auto > 0 ? $"Adesso non sei in chat. Entrerai nella stanza {KstRooms.Name(auto)}." : "Adesso non sei in chat.";
            to = KstRooms.Better(f.Room > 0 ? f.Room : set, f.Band, f.Bands, f.Eme) ?? 0;
            move.IsVisible = to > 0; if (to > 0) move.Content = $"Passa a {KstRooms.Name(to)}";
        };
        Box("Collega all'avvio", s => s.KstAutoConnect, (s, v) => s.KstAutoConnect = v);
        Box("Riconosci le frequenze annunciate nei messaggi", s => s.KstReadFreqs, (s, v) => s.KstReadFreqs = v);
        Trial("Prova la chat", async ct =>
        {
            var f = _h.Facts(); _g.Tidy(VhfGuidePage.Chat, f); var d = _g.Draft;
            if (f.Room > 0) return new[] { d.KstCall == _s.KstCall && d.KstPassword == _s.KstPassword ? new GuideResult(GuideState.Ok, "Sei già in chat: nominativo e password vanno bene.") : new(GuideState.Check, "Sei già in chat coi dati di prima: per provare quelli nuovi premi «Scollega ON4KST» nella finestra del modulo.") };
            if (d.KstCall.Length == 0 || d.KstPassword.Length == 0) return new[] { new GuideResult(GuideState.Check, "Scrivi prima nominativo e password.") };
            int auto = KstRooms.Wanted(f.Band, f.Bands), room = d.KstRoom > 0 ? d.KstRoom : auto > 0 ? auto : 2;
            try { return new[] { await VhfGuideTrials.ChatAsync(_h.NewChat(), d.KstCall, d.KstPassword, room, _h.ClientName, TimeSpan.FromSeconds(25), ct) }; }
            finally { _h.ChatDone(); }
        }, "Entra, guarda se ci sono gli utenti ed esce. Non scrive niente.");
    }

    void PlanesPage()
    {
        Say("Il segnale rimbalza sugli aerei: il modulo dice quando ce n'è uno giusto fra te e la stazione scelta. Basta una di queste fonti.");
        Box("adsb.fi (senza chiave, uso personale non commerciale)", s => s.AdsbFi, (s, v) => s.AdsbFi = v);
        Head("Server VRS, se ne hai uno");
        Edit("Indirizzo", s => s.VrsUrl, (s, v) => s.VrsUrl = v, mark: "http://…");
        Edit("Utente", s => s.VrsUser, (s, v) => s.VrsUser = v);
        Edit("Password", s => s.VrsPassword, (s, v) => s.VrsPassword = v, true);
        Head("AirScout, se lo usi");
        Box("Chiedi ad AirScout (attiva il server nelle sue opzioni)", s => s.AirScout, (s, v) => s.AirScout = v);
        Edit("Indirizzo del PC", s => s.AirScoutHost, (s, v) => s.AirScoutHost = v);
        Row("Porta UDP", Num(_g.Draft.AirScoutPort, 1, 65535, 1, (s, v) => s.AirScoutPort = (int)v));
        Trial("Prova le fonti", async ct =>
        {
            var f = _h.Facts(); _g.Tidy(VhfGuidePage.Planes, f);
            if (VhfGuide.Problem(VhfGuidePage.Planes, _g.Draft) is { } bad) return new[] { new GuideResult(GuideState.Check, bad) };
            var l = await VhfGuideTrials.PlanesAsync(_g.Draft, f.MyLoc, null, ct);
            if (_g.Draft.AirScout) l.Add(await VhfGuideTrials.AirScoutAsync(_g.Draft, f.Band, f.MyCall, f.MyLoc, TimeSpan.FromSeconds(6), ct));
            return l;
        }, "Chiede una volta gli aerei intorno a te.");
        Say("Il file .feed di AirScout, airplanes.live e OpenSky si mettono da «Impostazioni…».", 12, "GMuted");
    }

    void AntennaPage()
    {
        Say("Quanto è largo il fascio dell'antenna, in gradi a −3 dB. Serve per «Nel fascio», per il puntamento e per l'avviso «fuori dal fascio» di YA-CONTEST.");
        var w = new WrapPanel();
        foreach (var b in VhfGuide.Beams(_h.Facts(), _p.All))
            w.Children.Add(new StackPanel { Spacing = 2, Margin = new Thickness(0, 0, 12, 8), Children = { T(TropoOutlook.BandLabel(b) + " MHz", 12, false, "GMuted"), Num(BeamLobe.Beamwidth(_g.Draft.BeamWidths, b), 1, 180, 1, (s, v) => s.BeamWidths[b] = v) } });
        if (w.Children.Count > 0) _body.Children.Add(w); else Say("Per le bande di questo contest vale 5°.");
        Row("Altezza antenna (m)", Num(_g.Draft.AntennaM, 0, 300, 1, (s, v) => s.AntennaM = v));
        Row("Distanza massima (km)", Num(_g.Draft.BeamMaxKm, 100, 5000, 100, (s, v) => s.BeamMaxKm = v));
        Say("L'altezza conta per vedere gli aerei bassi sopra il terreno. Oltre la distanza massima le stazioni non si propongono.", 12, "GMuted");
    }

    void TourPage()
    {
        Say("L'antenna fa un giro e si ferma ad ascoltare in ogni direzione. Non parte mai da sola: si avvia nella linguetta «Puntamento» con «Avvia il giro», e lo STOP è lì accanto.");
        Edit("Tappe", s => s.TourSteps, (s, v) => s.TourSteps = v);
        Say("Direzione/secondi, separati da virgole: 90/60 vuol dire un minuto verso Est. Le tappe nei settori vietati si saltano. Si possono riempire da sole dalla linguetta «Puntamento».", 12, "GMuted");
        Row("Quadratini entro km", Num(_g.Draft.TourKm, 50, 2000, 50, (s, v) => s.TourKm = (int)v));
        Box("Gira anche mentre chiamo CQ", s => s.TourCq, (s, v) => s.TourCq = v);
        Row("CQ per direzione", Num(Math.Clamp(_g.Draft.TourCqCount, 1, 20), 1, 20, 1, (s, v) => s.TourCqCount = (int)v));
        Say("Spento, finché chiami CQ l'antenna non si muove. Acceso, dopo l'ultimo CQ si ascolta tutta la pausa e poi si gira.", 12, "GMuted");
    }

    void TerrainPage()
    {
        Say("Col terreno il modulo sa se un aereo si vede davvero da casa tua, montagne comprese. I dati si scaricano solo se lo accendi, e solo lungo il percorso verso la stazione scelta.");
        Box("Scarica il terreno Copernicus lungo il percorso (circa 3–6 MB per grado quadrato)", s => s.DemDownload, (s, v) => s.DemDownload = v);
        Say("Le mappe tropo dicono dove la propagazione è aperta oltre l'orizzonte.");
        Box("Scarica i dati tropo: profili GFS e mappe Hepburn e F5LEN (al massimo ogni 6 ore)", s => s.TropoDownload, (s, v) => s.TropoDownload = v);
        Box("Conta la previsione tropo nel puntamento", s => s.PointingTropo, (s, v) => s.PointingTropo = v);
        Say("Regioni e indice delle mappe si scelgono da «Impostazioni…».", 12, "GMuted");
    }

    void ExtrasPage()
    {
        var f = _h.Facts(); var l = VhfGuide.Extras(f, _p.All);
        Say(l.Count == 0 ? "Per le bande di questo contest non ce ne sono." : "Di serie sono spente: accendi solo quelle che ti servono.");
        foreach (var e in l) { Box(e.Name, e.Get, e.Set); var t = Say(e.Text, 12, "GMuted"); t.Margin = new Thickness(28, -12, 0, 0); }
        Head("Riepilogo");
        foreach (var (p, pending, r) in _g.Summary(f, _p.All))
        {
            var go = new Button { Content = "Vai", VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 0, 0, 0) };
            go.Click += (_, _) => Go(p);
            var t = T($"{(pending ? "●" : Sign(r.State))}  {Lang.T(VhfGuide.Title(p))}: {Lang.T(r.Text)}{(pending ? " " + Lang.T("Hai scritto altro ma non l'hai confermato.") : "")}", 13, false, pending ? "GNew" : r.State == GuideState.Ok ? "GText" : Colour(r.State));
            t.VerticalAlignment = VerticalAlignment.Center;
            var row = new DockPanel(); DockPanel.SetDock(go, Dock.Right); row.Children.Add(go); row.Children.Add(t);
            _body.Children.Add(row);
        }
        Say("La guida si riapre quando vuoi col pulsante «Procedura guidata».", 12, "GMuted");
    }

    // ------------------------------------------------------------------ pezzi
    TextBlock Say(string text, double size = 14, string color = "GText") { var t = T(text, size, false, color); _body.Children.Add(t); return t; }
    void Head(string text) => _body.Children.Add(T(text, 14, true));

    void Row(string label, Control c)
    {
        var l = T(label, 13); l.Width = 170; l.VerticalAlignment = VerticalAlignment.Center; l.Margin = new Thickness(0, 0, 8, 0);
        c.HorizontalAlignment = HorizontalAlignment.Left;
        _body.Children.Add(new DockPanel { Children = { l, c } });
    }

    void Box(string text, Func<VhfSettings, bool> get, Action<VhfSettings, bool> set)
    {
        var c = new CheckBox { Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap }, IsChecked = get(_g.Draft) };
        c.IsCheckedChanged += (_, _) => { set(_g.Draft, c.IsChecked == true); Refresh(); };
        _body.Children.Add(c);
    }

    void Edit(string label, Func<VhfSettings, string> get, Action<VhfSettings, string> set, bool secret = false, string mark = "")
    {
        var b = new TextBox { Text = get(_g.Draft), PasswordChar = secret ? '•' : default, Width = 260, Watermark = mark };
        b.TextChanged += (_, _) => { set(_g.Draft, b.Text ?? ""); _error.Text = ""; Refresh(); };
        Row(label, b);
    }

    NumericUpDown Num(double value, double min, double max, double step, Action<VhfSettings, double> set)
    {
        var n = new NumericUpDown { Value = (decimal)Math.Clamp(value, min, max), Minimum = (decimal)min, Maximum = (decimal)max, Increment = (decimal)step, FormatString = "0", Width = 130 };
        n.ValueChanged += (_, _) => { if (n.Value is { } v) { set(_g.Draft, (double)v); Refresh(); } };
        return n;
    }

    /// <summary>Invio porta avanti la guida: su questo pulsante non fa niente, servono il clic o la barra spaziatrice.</summary>
    static Button NoEnter(Button b) { b.AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Enter) e.Handled = true; }, RoutingStrategies.Tunnel); return b; }

    /// <summary>Pulsante di una prova, con la risposta sotto. Cambiando pagina o chiudendo la prova si ferma.</summary>
    void Trial(string text, Func<CancellationToken, Task<IReadOnlyList<GuideResult>>> run, string tip)
    {
        var b = NoEnter(new Button { Content = text }); ToolTip.SetTip(b, tip);
        var note = new StackPanel { Spacing = 4 };
        b.Click += async (_, _) =>
        {
            var ct = _trial.Token;
            b.IsEnabled = false; note.Children.Clear(); note.Children.Add(T("Un momento…", 13, false, "GNew"));
            IReadOnlyList<GuideResult> l;
            try { l = await run(ct); }
            catch (OperationCanceledException) { return; }
            catch (Exception ex) { VhfLog.Write(YaContest.Core.Diag.LogTopic.Net, "Procedura guidata", "prova non riuscita: " + ex.GetType().Name); l = new[] { new GuideResult(GuideState.Check, "La prova non è riuscita: riprova fra poco.") }; }
            if (ct.IsCancellationRequested) return;
            note.Children.Clear();
            foreach (var r in l) note.Children.Add(T($"{Sign(r.State)}  {Lang.T(r.Text)}", 13, true, Colour(r.State)));
            b.IsEnabled = true; note.BringIntoView();
        };
        _body.Children.Add(b); _body.Children.Add(note);
    }
}
