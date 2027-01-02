// YA-CONTEST — GPL-3.0-or-later
// Sked e avvisi dal modulo VHF: «Vai» porta la radio sulla frequenza col modo giusto, mette nominativo e locatore (proposto, da
// confermare) nei campi e gira il rotore. Mentre si trasmette, o con un QSO completo non registrato, non fa niente e lo dice, anche al
// modulo. Gli avvisi aperti (sked, messaggi a me, chat caduta) si vedono anche qui, in una striscia che resta finché non si risponde.
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Comando del modulo VHF non eseguito: si dice il motivo in tutte e due le finestre.</summary>
    bool RefuseVhf(string why)
    {
        _w.Toast("⚠ " + why);
        Safe(() => _vhf?.Send(new { t = "notice", text = why }));
        return false;
    }

    /// <summary>Si può mettere nei campi la stazione chiesta dal modulo VHF: non in trasmissione, e non sopra un QSO completo (il secondo comando va).</summary>
    bool MayTakeFromVhf(string call, double khz)
    {
        if (Transmitting || RadioOnAir) return RefuseVhf("In trasmissione: comando non eseguito, ripetilo quando hai finito");
        if (call.Length < 3 || EntryLine.SameStation(_w.EntryCall, call) || _w.MayLeaveQso(call + "@" + Math.Round(khz).ToString(CultureInfo.InvariantCulture))) return true;
        return RefuseVhf($"QSO con {_w.EntryCall} completo ma non registrato: registralo, o ripeti il comando per abbandonarlo");
    }

    /// <summary>«Metti nel campo» dal modulo VHF: la tastiera resta al modulo.</summary>
    void CallFromVhf(JsonElement e)
    {
        var call = (e.TryGetProperty("call", out var c) ? c.GetString() ?? "" : "").Trim().ToUpperInvariant();
        if (call.Length < 3 || !MayTakeFromVhf(call, 0)) return;
        _w.PutText(call, focus: false, asked: true);
        if (e.TryGetProperty("loc", out var l)) _w.ProposeLocator(l.GetString());
        _w.Toast("Dal modulo VHF: " + call);
    }

    /// <summary>Messaggio "sked" dal modulo VHF, o «Vai» nella striscia degli avvisi. Falso se non si poteva: l'avviso resta.</summary>
    public bool GoToSked(VhfLinkSkedGo g)
    {
        var call = g.Call.Trim().ToUpperInvariant();
        var loc = g.Loc.Trim().ToUpperInvariant();
        if (loc.Length > 0 && !YaContest.Core.Geo.Locator.IsValid(loc)) loc = "";
        if (!MayTakeFromVhf(call, g.FreqKHz)) return false;
        var msg = new List<string>();
        if (call.Length >= 3) msg.Add("Sked con " + call + (loc.Length > 0 ? " " + loc : ""));

        Mode? mode = Enum.TryParse<Mode>(g.Mode, true, out var m) && Enum.IsDefined(m) ? m
            : g.Mode.Trim().Length == 0 && _s.SpotSetsMode ? BandPlan.RadioMode("", g.FreqKHz, _w.Session == null ? null : _w.ContestModes(), _w.CurrentMode) : null;
        if (mode == _w.CurrentMode) mode = null;
        // la frequenza è quella vera: SetFrequency porta la radio sulla IF se c'è un transverter
        if (g.FreqKHz > 0 && Band.FromKHz(g.FreqKHz) != null)
        {
            if (!TuneSpot(g.FreqKHz, mode)) return false;
            msg.Add(g.FreqKHz.ToString("0.0", CultureInfo.InvariantCulture) + " kHz");
        }
        else if (mode is { } only) _w.ApplyMode(only);
        if (mode is { } set) msg.Add(set.ToString());

        if (call.Length >= 3)
        {
            _w.SetRunMode(false);
            _w.PutText(call, focus: false, asked: true);   // la tastiera resta dov'è (il clic è nel modulo VHF)
            _w.ProposeLocator(loc);
        }

        bool refused = false;   // il motivo l'ha già detto TurnRotor: non va coperto
        if (g.Rotate)
        {
            var target = loc.Length >= 4 ? loc : call.Length >= 3 ? KnownLocator(call) ?? "" : "";
            if (!HasRotor) msg.Add("nessun rotore configurato");
            else if (target.Length < 4 || !YaContest.Core.Geo.Locator.IsValid(_s.Station.Locator)) msg.Add("rotore: direzione sconosciuta (serve il locatore)");
            else
            {
                var az = YaContest.Core.Geo.Locator.Azimuth(_s.Station.Locator, target[..Math.Min(6, target.Length)]);
                var deg = Bearing.Norm360(az + (g.LongPath ? 180 : 0));
                refused = !TurnRotor(deg);
                if (!refused) { RotorHand(); msg.Add($"rotore → {deg:0}°" + (g.LongPath ? " (percorso lungo)" : "")); }   // il giro d'ascolto si ferma solo se l'antenna parte davvero
            }
        }
        if (msg.Count > 0 && !refused) _w.Toast(string.Join(" · ", msg));
        if (g.Id.Length > 0) VhfAlertDone(g.Id, VhfLinkAlertDone.Go);
        return true;
    }

    /// <summary>Risposta data qui a un avviso del modulo VHF.</summary>
    public void VhfAlertDone(string id, string action, int minutes = 0)
    {
        // «Rispondi» porta avanti la finestra del modulo: Windows lo permette solo se glielo concede il programma in primo piano
        if (action == VhfLinkAlertDone.Reply && OperatingSystem.IsWindows()) Safe(() => AllowSetForegroundWindow(-1));
        Safe(() => _vhf?.Send(new VhfLinkAlertDone { Id = id, Action = action, Minutes = minutes }));
    }

    [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int processId);

    readonly VhfWorkedSync _vhfWorked = new();

    List<VhfLinkQso> VhfQsos()
    {
        if (_w.Session is not { } s || PracticeLog.Active) return new();
        lock (s.Log) return s.Mine.Where(q => !q.IsDupe).Select(q => new VhfLinkQso { Call = q.Call, Loc = VhfLoc(q), Band = q.Band }).ToList();
    }

    /// <summary>Correzioni, cancellazioni e QSO delle altre postazioni: il modulo riceve l'elenco intero solo se è cambiato davvero.</summary>
    void VhfLogTick()
    {
        var now = VhfQsos();
        if (_vhfWorked.Differs(now)) Safe(() => _vhf?.Send(new VhfLinkQsos { Qsos = now }));
    }
}
