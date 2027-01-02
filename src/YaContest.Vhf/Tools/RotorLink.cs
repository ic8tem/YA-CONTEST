// YA-CONTEST — GPL-3.0-or-later
// Rotore e CQ detti da YA-CONTEST al modulo (YaContest.Core.Net/VhfLinkRotor.cs): settori vietati, CQ in corso, comandi
// rifiutati, «Riprendi». Con un YA-CONTEST più vecchio non arriva niente e il giro d'ascolto va come prima.
using System.Text.Json;
using YaContest.Core.Net;

namespace YaContest.Vhf.Tools;

public sealed class RotorLink
{
    readonly Action<object> _send;
    DateTime _quiet;
    string _tourSent = "", _beamsSent = ""; bool _holdSent;

    public RotorLink(Action<object> send) { _send = send; }

    public VhfLinkSectors Sectors { get; private set; } = new();
    public VhfLinkCq Cq { get; private set; } = new();
    /// <summary>Settori o CQ cambiati (sul thread di rete).</summary>
    public event Action? Changed;
    public event Action<double>? Refused;
    public event Action? ResumeAsked;

    public void Handle(string type, string line)
    {
        switch (type)
        {
            case "sectors" when VhfLinkMsg.Parse<VhfLinkSectors>(line) is { } s: Sectors = s; Changed?.Invoke(); break;
            case "cq" when VhfLinkMsg.Parse<VhfLinkCq>(line) is { } c:
                if (c.Count != Cq.Count || c.On && !Cq.On) _quiet = DateTime.UtcNow;
                Cq = c; Changed?.Invoke(); break;
            case "rotorno":
                using (var d = JsonDocument.Parse(line)) if (d.RootElement.TryGetProperty("az", out var a) && a.TryGetDouble(out var az)) Refused?.Invoke(az);
                break;
            case "tourresume": ResumeAsked?.Invoke(); break;
        }
    }

    /// <summary>YA-CONTEST si è chiuso o riavviato: quello che ha detto non vale più, e gli si ridice tutto.</summary>
    public void Reset() { Sectors = new(); Cq = new(); _tourSent = _beamsSent = ""; _holdSent = false; }

    /// <summary>Il CQ per il giro. In trasmissione o con un nominativo nel campo la pausa d'ascolto ricomincia.</summary>
    public CqNow Now(bool busy, DateTime now)
    {
        if (busy) _quiet = now;
        return new(Cq.On, Cq.Count, (now - _quiet).TotalSeconds, Cq.Pause);
    }

    /// <summary>Dice a YA-CONTEST se il CQ deve aspettare e se il giro è in pausa; manda solo i cambiamenti.</summary>
    public void Tell(ListenTour t)
    {
        if (t.HoldCq != _holdSent) { _holdSent = t.HoldCq; _send(new { t = "cqhold", on = _holdSent }); }
        bool paused = t.Moved && !t.Running && t.Steps.Count > 0;
        var key = paused ? t.Steps[t.Index].Az.ToString() : "";
        if (key != _tourSent) { _tourSent = key; _send(new { t = "tour", paused, az = paused ? t.Steps[t.Index].Az : -1 }); }
    }

    /// <summary>Larghezze del fascio per banda: YA-CONTEST le usa per «fuori dal fascio».</summary>
    public void TellBeams(IReadOnlyDictionary<string, double> deg)
    {
        var key = string.Join(";", deg.OrderBy(k => k.Key, StringComparer.Ordinal).Select(k => FormattableString.Invariant($"{k.Key}={k.Value}")));
        if (key == _beamsSent) return;
        _beamsSent = key; _send(new { t = "beams", deg });
    }
}
