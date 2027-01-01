// YA-CONTEST — GPL-3.0-or-later
// Linguetta «MS / EME»: calendario degli sciami meteorici (dati IMO), ore migliori per il meteor scatter verso un
// locatore, posizione della Luna e finestre EME comuni.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Geo;
using YaContest.Vhf.Air;
using YaContest.Vhf.Tropo;

namespace YaContest.Vhf.Tools;

public sealed partial class VhfTools
{
    TextBox _msLoc = null!;
    StackPanel _showerList = null!, _msHours = null!, _emeList = null!;
    TextBlock _msTitle = null!, _moonNow = null!, _moonState = null!;
    Button _moonGo = null!;
    MeteorShower? _shower;

    Control BuildMsEme()
    {
        _msLoc = new TextBox { Width = 110, Text = _s.MsEmeLocator, Watermark = "locatore", FontFamily = Mono };
        _msLoc.KeyDown += (_, e) => { if (e.Key == Key.Enter) RenderMsEme(); };
        var calc = new Button { Content = "Calcola" };
        calc.Click += (_, _) => RenderMsEme();
        _showerList = new StackPanel { Spacing = 1 };
        _msHours = new StackPanel { Spacing = 1 };
        _emeList = new StackPanel { Spacing = 1 };
        _msTitle = T("", Gold); _msTitle.FontWeight = FontWeight.SemiBold;
        _moonNow = T("", Text);
        var src = T("Sciami: " + MeteorCalendar.Source + ". Massimo calcolato dalla longitudine solare; ore e lato del radiante con un modello semplificato (radiante sopra l'orizzonte, meglio a media altezza e di lato rispetto al percorso).", Muted);
        src.FontSize = 11;
        var bar = new WrapPanel { Children = { new TextBlock { Text = "Corrispondente:", VerticalAlignment = VerticalAlignment.Center, Foreground = Muted }, _msLoc, calc } };
        foreach (var c in bar.Children) c.Margin = new Thickness(0, 0, 6, 4);

        var g = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto") };
        var col1 = new DockPanel { Margin = new Thickness(0, 0, 8, 0) };
        var h1 = T("Sciami (prossimi massimi)", Muted); DockPanel.SetDock(h1, Dock.Top); col1.Children.Add(h1);
        col1.Children.Add(new ScrollViewer { Content = _showerList });
        var col2 = new DockPanel { Margin = new Thickness(0, 0, 8, 0) };
        DockPanel.SetDock(_msTitle, Dock.Top); col2.Children.Add(_msTitle);
        col2.Children.Add(new ScrollViewer { Content = _msHours });
        var col3 = new DockPanel { MinWidth = 300 };
        var h3 = T("Luna ed EME", Muted); DockPanel.SetDock(h3, Dock.Top); col3.Children.Add(h3);
        DockPanel.SetDock(_moonNow, Dock.Top); col3.Children.Add(_moonNow);
        _moonGo = new Button { Content = "Insegui la Luna", FontWeight = FontWeight.Bold };
        ToolTip.SetTip(_moonGo, "L'antenna segue la Luna finché non premi STOP o la giri in altro modo. Passo ed elevazione minima: YA-CONTEST, Impostazioni › Rotori d'antenna");
        _moonGo.Click += (_, _) => { _tour.Pause(); _link.Moon(!_link.MoonOn); };
        _moonState = T("", Muted); _moonState.VerticalAlignment = VerticalAlignment.Center;
        var mb = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Margin = new Thickness(0, 4), Children = { _moonGo, _moonState } };
        DockPanel.SetDock(mb, Dock.Top); col3.Children.Add(mb);
        _link.MoonChanged += () => Avalonia.Threading.Dispatcher.UIThread.Post(RenderMoonNow);
        col3.Children.Add(new ScrollViewer { Content = _emeList });
        Grid.SetColumn(col2, 1); Grid.SetColumn(col3, 2);
        g.Children.Add(col1); g.Children.Add(col2); g.Children.Add(col3);

        var dp = new DockPanel { Margin = new Thickness(4) };
        DockPanel.SetDock(bar, Dock.Top); dp.Children.Add(bar);
        DockPanel.SetDock(src, Dock.Bottom); dp.Children.Add(src);
        dp.Children.Add(g);
        RenderShowers();
        return dp;
    }

    void RenderShowers()
    {
        _showerList.Children.Clear();
        var now = DateTime.UtcNow;
        foreach (var (s, peak) in MeteorCalendar.Upcoming(now))
        {
            bool active = s.ActiveOn(now);
            var tb = new TextBlock
            {
                FontFamily = Mono, FontSize = 12, Tag = s, Cursor = new Cursor(StandardCursorType.Hand),
                Text = $"{s.Code} {Lang.T(s.Name),-22} {peak:dd/MM HH}Z ZHR {s.Zhr,3}" + (active ? "  attivo" : ""),
                Foreground = _shower == s ? Gold : active ? Good : Text,
            };
            ToolTip.SetTip(tb, $"Radiante RA {s.RaDeg:0}° Dec {s.DecDeg:+0;-0}°, {s.VKms:0} km/s, attività {s.From.D}/{s.From.M}–{s.To.D}/{s.To.M}" + (s.Daytime ? " · sciame diurno (solo radio)" : ""));
            tb.PointerPressed += (_, _) => { _shower = s; RenderShowers(); RenderMsEme(); };
            _showerList.Children.Add(tb);
        }
        _shower ??= MeteorCalendar.Upcoming(now).Select(x => x.Shower).FirstOrDefault(s => s.ActiveOn(now)) ?? MeteorCalendar.Upcoming(now)[0].Shower;
    }

    void RenderMsEme()
    {
        var dxLoc = (_msLoc.Text ?? "").Trim().ToUpperInvariant();
        if (LocOk(dxLoc) && dxLoc != _s.MsEmeLocator) { _s.MsEmeLocator = dxLoc; _s.Save(); }
        _msHours.Children.Clear(); _emeList.Children.Clear();
        RenderMoonNow();
        if (!LocOk(MyLoc)) { _msTitle.Text = "Manca il locatore della stazione in YA-CONTEST."; return; }
        if (!LocOk(dxLoc)) { _msTitle.Text = "Scrivi il locatore del corrispondente (o scegli una stazione nella chat)."; return; }
        var me = Geo.FromLocator(MyLoc); var dx = Geo.FromLocator(dxLoc);
        double km = Geo.Km(me, dx), az = Geo.Bearing(me, dx);
        var s = _shower ?? MeteorCalendar.Showers[0];
        var now = DateTime.UtcNow;
        // le 24 ore dal massimo se è vicino (entro 3 giorni), altrimenti da adesso
        var peak = MeteorCalendar.Upcoming(now).FirstOrDefault(x => x.Shower == s).PeakUtc;
        var from = peak != default && Math.Abs((peak - now).TotalDays) <= 3 ? peak.AddHours(-12) : now;
        var hours = MeteorCalendar.Hours(s, me, dx, from);
        double best = hours.Max(h => h.Score);
        _msTitle.Text = $"{s.Name} verso {dxLoc}: {km:0} km, antenna a {az:0}°" + (km > 2300 ? " (oltre ~2300 km il meteor scatter non arriva)" : km < 400 ? " (sotto ~400 km meglio puntare un po' in alto)" : "");
        _msHours.Children.Add(T($"{"UTC",-11} {Lang.T("radiante az/el"),14} {Lang.T("resa"),5}  lato", Muted, true));
        foreach (var h in hours)
        {
            int bar = best > 0 ? (int)Math.Round(h.Score / best * 12) : 0;
            var side = h.Side.Length == 0 ? "radiante sotto l'orizzonte" : $"antenna a {(az + (h.Side == "destra" ? 8 : -8) + 360) % 360:0}° ({h.Side})";
            _msHours.Children.Add(new TextBlock
            {
                FontFamily = Mono, FontSize = 12,
                Text = $"{h.Utc:dd/MM HH}Z {h.RadiantAz,6:0}°/{h.RadiantEl,4:0}° {new string('█', bar),-12} {side}",
                Foreground = best > 0 && h.Score >= best * 0.7 ? Gold : h.Score > 0 ? Text : Grey,
            });
        }
        var minEl = _s.EmeMinEl;
        var wins = Moon.Windows(me.Lat, me.Lon, dx.Lat, dx.Lon, now, 48, minEl);
        _emeList.Children.Add(T($"Finestre EME nelle prossime 48 h (Luna oltre {minEl:0}° a entrambi):", Muted));
        if (wins.Count == 0) _emeList.Children.Add(T("nessuna", Grey));
        foreach (var w in wins)
        {
            var mid = w.StartUtc + TimeSpan.FromTicks(w.Length.Ticks / 2);
            var (maz, mel) = Moon.Position(me.Lat, me.Lon, mid);
            _emeList.Children.Add(new TextBlock
            {
                FontFamily = Mono, FontSize = 12,
                Text = $"{w.StartUtc:dd/MM HH:mm}–{(w.EndUtc.Date == w.StartUtc.Date ? w.EndUtc.ToString("HH:mm") : w.EndUtc.ToString("dd/MM HH:mm"))}Z {w.Length.TotalHours,4:0.0} h  max {w.MaxElA:0}°/{w.MaxElB:0}°  a metà: az {maz:0}° el {mel:0}°",
                Foreground = w.StartUtc <= now && w.EndUtc >= now ? Good : Text,
            });
        }
    }

    void RenderMoonNow()
    {
        if (_moonNow == null) return;
        var now = DateTime.UtcNow;
        var parts = new List<string>();
        _moonGo.Content = _link.MoonOn ? "Smetti di inseguire" : "Insegui la Luna"; _moonGo.IsEnabled = _link.Connected && (_link.MoonOn || _link.RotorAz != null);
        _moonState.Text = _link.MoonOn ? _link.MoonWaiting ? "aspetto che la Luna salga" : "antenna sulla Luna" : _link.RotorAz == null ? "nessun rotore" : "";
        if (LocOk(MyLoc)) { var me = Geo.FromLocator(MyLoc); var m = MoonEphemeris.At(now, me.Lat, me.Lon); parts.Add(Lang.T($"Luna da {MyLoc}: az {m.Az:0.0}° el {m.El:0.0}°")); }
        var dxLoc = (_msLoc?.Text ?? "").Trim().ToUpperInvariant();
        if (LocOk(dxLoc)) { var dx = Geo.FromLocator(dxLoc); var m = MoonEphemeris.At(now, dx.Lat, dx.Lon); parts.Add(Lang.T($"da {dxLoc}: az {m.Az:0}° el {m.El:0}°")); }
        if (LocOk(MyLoc) && YaContest.Core.Model.Band.FromName(Band) is { } b && b.LowKHz >= 50000)
        {
            var me = Geo.FromLocator(MyLoc); double mhz = b.LowKHz / 1000.0;
            parts.Add(Lang.T($"Doppler della mia eco {MoonEphemeris.Doppler(now, me.Lat, me.Lon, me.Lat, me.Lon, mhz):+0;-0} Hz"));
            if (LocOk(dxLoc)) { var dx = Geo.FromLocator(dxLoc); parts.Add(Lang.T($"con {dxLoc} {MoonEphemeris.Doppler(now, me.Lat, me.Lon, dx.Lat, dx.Lon, mhz):+0;-0} Hz")); }
        }
        _moonNow.Text = parts.Count == 0 ? "" : string.Join(" · ", parts) + $" ({now:HH:mm}Z)";
    }
}
