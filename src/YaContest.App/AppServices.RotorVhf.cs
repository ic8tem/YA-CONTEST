// YA-CONTEST — GPL-3.0-or-later
// Rotore e CQ verso il modulo VHF (messaggi in YaContest.Core.Net/VhfLinkRotor.cs): settori vietati, CQ in corso e attesa
// dell'antenna, giro d'ascolto in pausa con «Riprendi» e «Torna a», larghezza del fascio per banda scritta nel modulo.
using System.Text.Json;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly CqTracker _cqTrack = new();
    readonly CqHold _cqHold = new();
    string _vhfCqSent = "", _vhfSectSent = "";
    int _tourBack = -1;
    Dictionary<string, double> _vhfBeams = new();

    /// <summary>Parte una macro: il CQ (F1) o un altro messaggio.</summary>
    public void NoteMacro(bool cq) { if (cq) _cqTrack.Started(DateTime.UtcNow); else _cqTrack.OtherMessage(); SendVhfCq(); }
    /// <summary>Finita una trasmissione del programma: se era un CQ il modulo lo conta subito, prima che ne parta un altro.</summary>
    public void NoteMacroEnd() { _cqTrack.Finished(DateTime.UtcNow); SendVhfCq(); }
    /// <summary>Il CQ automatico deve aspettare: il giro d'ascolto sta girando l'antenna.</summary>
    public bool CqWaitsRotor => _vhf is { Clients: > 0 } && HasRotor && _cqHold.Wait(DateTime.UtcNow);

    void SendVhfCq()
    {
        if (_vhf is not { Clients: > 0 } v) return;
        var m = new VhfLinkCq { On = _cqTrack.On, Count = _cqTrack.Count, Pause = Math.Clamp(_s.CqRepeatSeconds, 0.5, 60) };
        var key = $"{m.On} {m.Count} {m.Pause}";
        if (key == _vhfCqSent) return;
        _vhfCqSent = key; Safe(() => v.Send(m));
    }

    /// <summary>Una volta al secondo.</summary>
    void RotorVhfTick()
    {
        _cqTrack.Tick(DateTime.UtcNow, _w.IsRunMode, _w.CqLoopOn, RadioOnAir || Transmitting && !_txOn && !_cwKbd && !Tuning, _w.EntryCall.Length == 0);
        SendVhfCq();
        if (_vhf is not { Clients: > 0 } v) return;
        var c = RotorNow?.Config;
        var m = new VhfLinkSectors
        {
            Show = _s.RotorShowSectors, Both = c?.Bidirectional == true,
            List = c == null ? new() : c.SectorList.Select(x => new VhfLinkSector { From = x.From, Width = x.Width, Name = x.Name }).ToList(),
        };
        var key = JsonSerializer.Serialize(m);
        if (key == _vhfSectSent) return;
        _vhfSectSent = key; Safe(() => v.Send(m));
    }

    /// <summary>Messaggi del modulo su giro e fascio; falso se il tipo è un altro.</summary>
    bool OnVhfRotorCommand(string t, JsonElement e)
    {
        bool B(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.True;
        switch (t)
        {
            case "cqhold": _cqHold.Set(B("on")); return true;
            case "tour": _tourBack = B("paused") && e.TryGetProperty("az", out var a) && a.TryGetInt32(out var az) && az is >= 0 and < 360 ? az : -1; RotorsChanged?.Invoke(); return true;
            case "beams":
                var l = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                if (e.TryGetProperty("deg", out var d) && d.ValueKind == JsonValueKind.Object)
                    foreach (var p in d.EnumerateObject()) if (p.Value.TryGetDouble(out var w) && w is >= 1 and <= 180) l[p.Name] = w;
                _vhfBeams = l; OnRotorMoved(); return true;
            default: return false;
        }
    }

    /// <summary>Modulo appena collegato: gli si ridice tutto.</summary>
    void RotorVhfHello() { _vhfCqSent = _vhfSectSent = ""; }
    /// <summary>Il modulo non c'è più: niente attese né avvisi del giro.</summary>
    void RotorVhfDropped() { if (_vhf is { Clients: > 0 }) return; _cqHold.Set(false); _tourBack = -1; _vhfBeams = new(); OnRotorMoved(); }

    /// <summary>Giro d'ascolto in pausa perché l'antenna è stata portata altrove: la direzione di prima. null = niente da dire.</summary>
    public int? TourPausedAt => _tourBack >= 0 && _vhf is { Clients: > 0 } ? _tourBack : null;
    /// <summary>L'antenna è già (quasi) nella direzione di prima.</summary>
    public bool TourIsBack => TourPausedAt is int b && RotorNow?.Azimuth is double a && Math.Abs(RotorPlanner.AngDiff(a, b)) < 4;
    public void TourResume() => Safe(() => _vhf?.Send(new { t = "tourresume" }));
    public void TourBack() { if (TourPausedAt is int b) RotateTo(b); }

    /// <summary>Larghezza del fascio: quella scritta nel modulo VHF per la banda in uso, se è aperto; altrimenti quella del rotore.</summary>
    double BeamOf(RotorUnit u) => BandKHz >= 50000 && _vhf is { Clients: > 0 } && _vhfBeams.TryGetValue(_w.CurrentBand, out var w) ? w : u.Config.BeamWidth;

    /// <summary>Fine corsa o settori cambiati nella verifica guidata: valgono subito, qui si ridisegna.</summary>
    public void RotorSetupChanged() => OnRotorMoved();

    /// <summary>
    /// Prova di un rotore: gira di 10° da dov'è, in senso orario, o antiorario se da quella parte c'è il fine corsa o un settore
    /// vietato. Solo da un clic dell'operatore. Restituisce la frase da mostrare, e se gira.
    /// </summary>
    public (string Text, bool Turns) RotorTest(RotorUnit u)
    {
        if (Transmitting || RadioOnAir) return ("In trasmissione: la prova si fa in ricezione", false);
        if (u.Moving) return ($"Rotore {u.Name}: sta già girando, aspetta o premi STOP", false);
        MoonByHand(); HandOnRotor();
        var (dir, why) = u.TestTurn();
        RotorsChanged?.Invoke();
        return (dir != 0 ? $"Rotore {u.Name}: gira di 10° in senso {(dir > 0 ? "orario" : "antiorario")}, verso {u.Target ?? u.Azimuth:0}°. STOP lo ferma"
            : u.Azimuth == null || !u.Rotator.CanReadPosition ? $"Rotore {u.Name}: non dice dov'è, la prova non si può fare"
            : why == RotorRefusal.ForbiddenSector ? $"Rotore {u.Name}: da tutte e due le parti c'è un settore vietato" : $"Rotore {u.Name}: da tutte e due le parti la corsa è finita", dir != 0);
    }
}
