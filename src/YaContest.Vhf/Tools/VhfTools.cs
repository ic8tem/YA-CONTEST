// YA-CONTEST — GPL-3.0-or-later
// Linguette "Strumenti VHF" del modulo VHF: previsione tropo (motore di LIVETROPOVHF), chi è nel mio fascio adesso,
// aiuto multibanda, meteor scatter ed EME. Stanno accanto alla linguetta dell'aircraft scatter, in basso nella finestra.
using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Net;
using YaContest.Vhf.Air;
using YaContest.Vhf.Kst;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools : IDisposable
{
    internal static readonly IBrush Text = new SolidColorBrush(Color.Parse("#E6EDF3")), Muted = new SolidColorBrush(Color.Parse("#7D8896"));
    internal static readonly IBrush Good = new SolidColorBrush(Color.Parse("#4BD97A")), Grey = new SolidColorBrush(Color.Parse("#5C6670"));
    internal static readonly IBrush Gold = new SolidColorBrush(Color.Parse("#FFD54F")), Hot = new SolidColorBrush(Color.Parse("#FF9F43"));
    internal static readonly FontFamily Mono = new("Cascadia Mono, Consolas, DejaVu Sans Mono, monospace");

    readonly VhfSettings _s;
    readonly MainLink _link;
    readonly Func<IReadOnlyCollection<KstUser>> _users;
    readonly IKstClient _kst;
    readonly SkedPanel _sked;
    readonly Func<IReadOnlyList<string>> _contestBands;
    readonly VhfData _data = new();
    public IReadOnlyList<TabItem> Tabs { get; }

    public VhfTools(VhfSettings s, MainLink link, Func<IReadOnlyCollection<KstUser>> users, IKstClient kst, SkedPanel sked, Func<IReadOnlyList<string>> contestBands, Func<double, double, double?>? elevation = null)
    {
        _s = s; _link = link; _users = users; _kst = kst; _sked = sked; _contestBands = contestBands; _elevation = elevation;
        _rotor = new RotorLink(_link.Send);
        _tour.Blocked = az => _rotor.Sectors.At(az) != null;
        MapButton = BuildMapButton();
        _aimTab = new TabItem { Header = "Puntamento", Content = BuildPointing() };
        Tabs = new[]
        {
            _aimTab,
            new TabItem { Header = "Tropo", Content = BuildTropo() },
            new TabItem { Header = "Nel fascio", Content = BuildBeam() },
            new TabItem { Header = "Multibanda", Content = BuildMultiband() },
            new TabItem { Header = "MS / EME", Content = BuildMsEme() },
        };
        foreach (var t in Tabs) t.FontSize = 13;
        _data.Changed += () => Dispatcher.UIThread.Post(() => { RenderBeam(); RenderPointing(); RenderTour(); _beamDb.Text = _data.Status; });
        _ = _data.LoadAsync();
        _link.RotorChanged += _ => Dispatcher.UIThread.Post(() => { RenderBeam(); if (_aimTab.IsSelected) PaintRose(); });
        _link.RotorHand += () => Dispatcher.UIThread.Post(PauseTour);
        _link.Other += _rotor.Handle;
        _link.Lost += () => Dispatcher.UIThread.Post(() => { _rotor.Reset(); RenderTour(); });
        _rotor.Changed += () => Dispatcher.UIThread.Post(() => { CqToTour(); RenderTour(); if (_aimTab.IsSelected) PaintRose(); });
        _rotor.Refused += az => Dispatcher.UIThread.Post(() => { if (_tour.Refused(az) is int a) _link.Rotor(a, tour: true); RenderTour(); });
        _rotor.ResumeAsked += () => Dispatcher.UIThread.Post(() => { if (PointingOn) Command(_tour.Resume()); });
        RenderPointing(); RenderTour();
    }

    string MyLoc => _link.Hello.MyLoc;
    string Band => _link.Band.Length > 0 ? _link.Band : "2";
    static bool LocOk(string l) => l.Length >= 4 && Locator.IsValid(l);

    static Border Card(Control body) => new() { Background = new SolidColorBrush(Color.Parse("#171E27")), CornerRadius = new CornerRadius(4), Padding = new Thickness(8), Child = body };
    static TextBlock T(string text, IBrush? fg = null, bool mono = false) => new() { Text = text, Foreground = fg ?? Text, FontFamily = mono ? Mono : FontFamily.Default, TextWrapping = mono ? TextWrapping.NoWrap : TextWrapping.Wrap };

    /// <summary>Dati del collegamento cambiati (hello, banda, QSO).</summary>
    public void OnLinkChanged()
    {
        RenderBeam();
        RenderPointing(); RenderTour();
        TropoClock(); MapClock();
        if (string.IsNullOrEmpty(_msTitle.Text)) RenderMsEme();
    }

    /// <summary>Elenco utenti della chat cambiato.</summary>
    public void OnUsersChanged() { if ((DateTime.UtcNow - _beamAt).TotalSeconds >= 2) RenderBeam(); }

    /// <summary>QSO registrato nel principale: l'aiuto multibanda propone le bande più alte con quella stazione.</summary>
    public void OnQso(string call, string band) => ShowMultiband(call, band, fromQso: true);

    int _tick;
    /// <summary>Ogni secondo, dal timer della finestra.</summary>
    public void Tick()
    {
        _tick++;
        if (_tick == 3 || _tick % 600 == 0) { if (!OwnPaused) _ = RefreshTropoAsync(false); }   // all'avvio e poi ogni 10 minuti si guarda se le mappe sono vecchie
        // locatore cambiato mentre si scaricava: la previsione propria si riguarda ogni minuto (le attese le decide NeedsUpdate)
        else if (_tick % 60 == 0 && _s.TropoSource == OwnSource && !OwnPaused && !_tropoBusy && _own.NeedsUpdate(MyLoc, DateTime.UtcNow)) _ = RefreshTropoAsync(false);
        PointingTick();
        if (_tick % 5 == 0) RenderBeam();
        if (_tick % 60 == 0) { RenderMoonNow(); TropoClock(); MapClock(); }
    }

    public void SettingsChanged()
    {
        _syncPointing?.Invoke(); _ownPause = default;
        _tropo.RegionEnabled = RegionOn;
        _ = RefreshTropoAsync(false, reload: true);
        MapButton.IsVisible = _s.TropoMap; if (!_s.TropoMap) _map?.Close();
        MapClock();
        RenderBeam();
    }

    /// <summary>Stazione scelta (chat o «Nel fascio»): diventa il corrispondente di MS/EME.</summary>
    public void OnSelected(string call, string loc)
    {
        if (LocOk(loc) && _msLoc.Text != loc) { _msLoc.Text = loc; RenderMsEme(); }
    }

    public void Dispose() { _tropoCts?.Cancel(); _ductCts?.Cancel(); _map?.Close(); _http.Dispose(); }

    internal static void OpenFolderOrFile(string path)
    {
        try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true }); } catch { }
    }
}
