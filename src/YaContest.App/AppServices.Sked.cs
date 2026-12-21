// YA-CONTEST — GPL-3.0-or-later
// Sked dalla chat ON4KST (modulo VHF): il clic su uno sked porta la radio sulla frequenza col modo giusto, mette
// nominativo e locatore nel campo e gira il rotore verso la stazione; gli avvisi (un minuto prima e all'ora) arrivano
// anche qui, nella riga dei messaggi.
using System.Globalization;
using System.Text.Json;
using YaContest.Core.Model;
using YaContest.Radio.Rotators;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Messaggio "sked" dal modulo VHF (thread dell'interfaccia).</summary>
    void GoToSked(JsonElement e)
    {
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        bool B(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.True;
        var call = S("call").Trim().ToUpperInvariant();
        var loc = S("loc").Trim().ToUpperInvariant();
        if (loc.Length > 0 && !YaContest.Core.Geo.Locator.IsValid(loc)) loc = "";
        double khz = e.TryGetProperty("freqKHz", out var fv) && fv.TryGetDouble(out var f) ? f : 0;
        var msg = new List<string>();

        // la frequenza è quella vera: SetFrequency porta la radio sulla IF se c'è un transverter
        if (khz > 0 && Band.FromKHz(khz) != null)
        {
            if (_rig?.Ptt == true) msg.Add("QSY non fatto: in trasmissione");
            else
            {
                SetFrequency(khz);
                msg.Add(khz.ToString("0.0", CultureInfo.InvariantCulture) + " kHz");
            }
        }
        var mode = S("mode").ToUpperInvariant();
        if (mode.Length > 0 && _rig?.Ptt != true && Enum.TryParse<Mode>(mode, true, out var m) && Enum.IsDefined(m)) { _w.ApplyMode(m); msg.Add(m.ToString()); }

        if (call.Length >= 3)
        {
            _w.SetRunMode(false);
            _w.PutText(call, focus: false);   // la tastiera resta dov'è (il clic è nel modulo VHF)
            if (loc.Length >= 4) _w.PutLocator(loc);
            msg.Insert(0, "Sked con " + call + (loc.Length > 0 ? " " + loc : ""));
        }

        if (B("rotate"))
        {
            var target = loc.Length >= 4 ? loc : call.Length >= 3 ? KnownLocator(call) ?? "" : "";
            if (_rotor == null) msg.Add("nessun rotore configurato");
            else if (target.Length < 4 || !YaContest.Core.Geo.Locator.IsValid(_s.Station.Locator)) msg.Add("rotore: direzione sconosciuta (serve il locatore)");
            else
            {
                var az = YaContest.Core.Geo.Locator.Azimuth(_s.Station.Locator, target[..Math.Min(6, target.Length)]);
                bool lp = B("longPath");
                var deg = Bearing.Norm360(az + (lp ? 180 : 0));
                _ = _rotor.SetAzimuthAsync(deg);
                msg.Add($"rotore → {deg:0}°" + (lp ? " (percorso lungo)" : ""));
            }
        }
        if (msg.Count > 0) _w.Toast(string.Join(" · ", msg));
    }

    /// <summary>Messaggio "skedalert": lo sked è fra un minuto o adesso.</summary>
    void SkedAlert(JsonElement e)
    {
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        var call = S("call").Trim().ToUpperInvariant();
        if (call.Length < 3) return;
        double khz = e.TryGetProperty("freqKHz", out var fv) && fv.TryGetDouble(out var f) ? f : 0;
        var time = e.TryGetProperty("time", out var tv) && tv.ValueKind == JsonValueKind.String && tv.TryGetDateTime(out var t) ? t.ToUniversalTime() : DateTime.UtcNow;
        var mode = S("mode");
        var when = S("stage") == "at" ? "ADESSO" : "fra 1 minuto";
        var qrg = khz > 0 ? " su " + (khz / 1000).ToString("0.000", CultureInfo.InvariantCulture) + " MHz" : "";
        _w.Toast($"⏰ Sked con {call} {when} ({time:HH:mm}z){qrg}{(mode.Length > 0 ? " " + mode : "")} — clic su «Vai» nel modulo VHF");
    }
}
