// YA-CONTEST — GPL-3.0-or-later
// Inseguimento della Luna nei contest EME (da YA-ROT di IC8TEM) e avviso di vento forte. L'inseguimento parte solo con un
// clic; qualunque altro comando al rotore, o lo STOP, lo spegne.
using Avalonia.Threading;
using YaContest.Core.Geo;
using YaContest.Core.Net;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly MoonTrack _moon = new();
    bool _moonCmd; int _moonTick; string _moonSent = ""; object? _moonSession;
    List<RotorUnit> _moonUnits = new(); readonly HashSet<RotorUnit> _moonSaid = new();

    public bool MoonOn { get; private set; }
    /// <summary>Il contest aperto si fa via Luna (ARRL EME, EME dell'ARI, MOON Contest…).</summary>
    public bool IsEme => _w.Session is { } s && (MoonEphemeris.IsEmeContest(s.Def.Id) || MoonEphemeris.IsEmeContest(s.Def.Name));

    public void SetMoon(bool on)
    {
        if (on)
        {
            if (!CanTurn()) return;
            if (!Locator.IsValid(_s.Station.Locator)) { _w.Toast("Luna: serve il locatore della stazione"); return; }
            if (RotorsNow.FirstOrDefault(u => u.NeedsHand) is { } bad) { _w.Toast($"Rotore {bad.Name}: fermato per sicurezza. Prova prima a girarlo a mano"); return; }
            _moon.Reset(); _moonTick = 0; _moonSaid.Clear(); HandOnRotor(); _moonSession = _w.Session; MoonOn = true;
            bool elevation = RotorsNow.Any(u => u.Config.Elevation);
            _w.Toast(elevation ? "Inseguo la Luna: STOP per smettere" : "Inseguo la Luna solo in azimut: STOP per smettere");
            MoonTick();
        }
        else if (MoonOn) { MoonOn = false; _w.Toast("Luna: inseguimento spento"); }
        SendMoon(); RotorsChanged?.Invoke();
    }

    /// <summary>L'operatore ha mosso l'antenna in altro modo: l'inseguimento si spegne.</summary>
    void MoonByHand() { if (MoonOn && !_moonCmd) { MoonOn = false; _w.Toast("Luna: inseguimento spento"); SendMoon(); } }

    /// <summary>Scritta del pannello dei rotori: dove sta la Luna.</summary>
    public string MoonText
    {
        get
        {
            if (!Locator.IsValid(_s.Station.Locator)) return "";
            var (lon, lat) = Locator.Center(_s.Station.Locator); var now = DateTime.UtcNow;
            var p = MoonEphemeris.At(now, lat, lon);
            if (p.El >= _s.MoonMinEl) return $"Luna {p.Az:0}° / {p.El:0}°";
            return MoonEphemeris.NextCross(now, lat, lon, _s.MoonMinEl, true) is { } t ? $"Luna bassa fino alle {t:HH:mm}Z" : "Luna bassa";
        }
    }

    /// <summary>Una volta al secondo; il calcolo ogni dieci (la Luna fa un grado ogni quattro minuti).</summary>
    void MoonTick()
    {
        if (!MoonOn) return;
        if (!ReferenceEquals(_moonSession, _w.Session) || !HasRotor) { SetMoon(false); return; }
        var l = RotorsNow;
        if (!_moonUnits.SequenceEqual(l)) { _moonUnits = l.ToList(); _moon.Reset(); _moonTick = 0; _moonSaid.Clear(); }   // altra banda o altri rotori: si ricomincia
        if (l.Any(u => u.NeedsHand)) { SetMoon(false); return; }   // cambiata banda su un rotore fermato per sicurezza
        if (_moonTick++ % 10 != 0) return;
        var (lon, lat) = Locator.Center(_s.Station.Locator);
        bool all = _moon.Next(DateTime.UtcNow, lat, lon, _s.MoonMinEl, _s.MoonStep) != null;
        if (!all && (_moon.Waiting || !l.Any(u => u.CommandError.Length > 0))) { SendMoon(); return; }
        var to = _moon.Now;
        _moonCmd = true;
        try
        {
            // con «Tutti» vale lo scostamento di ogni rotore, come per ogni altro comando
            foreach (var u in l)
                if (!all && u.CommandError.Length == 0) continue;   // si rimanda solo a chi non ha ricevuto l'ultimo comando
                else if (u.Goto(Bearing360(to.Az + (l.Count > 1 ? u.Config.Offset : 0)), null, Math.Max(0, to.El)) is var why && why == RotorRefusal.None) _moonSaid.Remove(u);
                else if (_moonSaid.Add(u))
                    _w.Toast(why == RotorRefusal.ForbiddenSector ? $"Rotore {u.Name}: Luna, " + RotorSectors.WhyNot(u.Config, to.Az + (l.Count > 1 ? u.Config.Offset : 0), u.Rotator.AzimuthDeg ?? u.Rotator.TargetDeg, why, Math.Max(0, to.El)) : $"Rotore {u.Name}: la Luna è fuori dalla corsa");
        }
        finally { _moonCmd = false; }
        SendMoon(); RotorsChanged?.Invoke();
    }

    static double Bearing360(double a) => (a % 360 + 360) % 360;

    void SendMoon()
    {
        var key = MoonOn + (_moon.Waiting ? "w" : "");
        if (key == _moonSent) return;
        _moonSent = key; _vhf?.SendMoon(MoonOn, _moon.Waiting);
    }

    // ---------------------------------------------------------------- vento forte (facoltativo)
    DateTime _windAt; WindReading? _wind; bool _windBusy; double _windSaid;

    void WindTick()
    {
        if (!_s.WindWarn || !HasRotor || _windBusy || DateTime.UtcNow - _windAt < TimeSpan.FromMinutes(15) || !Locator.IsValid(_s.Station.Locator)) return;
        _windBusy = true; _windAt = DateTime.UtcNow;
        var url = WindWatch.Url(_s.Station.Locator);
        _ = Task.Run(async () =>
        {
            WindReading? r = null;
            try
            {
                using var h = Https.Client(TimeSpan.FromSeconds(20));
                h.DefaultRequestHeaders.UserAgent.ParseAdd("YA-CONTEST (+https://github.com/ic8tem/YA-CONTEST)");
                r = WindWatch.Parse(await h.GetStringAsync(url).ConfigureAwait(false));
            }
            catch (Exception ex) { Diagnostics.Write("Vento", ex); }
            Dispatcher.UIThread.Post(() =>
            {
                _windBusy = false; if (r == null) return;
                _wind = r;
                if (r.GustKmh < _s.WindKmh) _windSaid = 0;
                else if (r.GustKmh > _windSaid + 10) { _windSaid = r.GustKmh; _w.Toast(r.Forecast ? $"Vento forte nelle prossime ore: {r.GustKmh:0} km/h da {r.FromDeg:0}°" : $"Vento forte: {r.GustKmh:0} km/h da {r.FromDeg:0}°"); }
                RotorsChanged?.Invoke();
            });
        });
    }

    /// <summary>Vento oltre la soglia e antenna di traverso: dove metterla.</summary>
    (string Text, double Az)? WindHint(double now)
    {
        if (!_s.WindWarn || _wind is not { } w || w.GustKmh < _s.WindKmh || MoonOn) return null;
        double to = WindWatch.Align(w.FromDeg, now);
        return Math.Abs(RotorPlanner.AngDiff(to, now)) <= 20 ? null : ($"Vento {w.GustKmh:0} km/h: antenna lungo il vento, {to:000}°", to);
    }
}
