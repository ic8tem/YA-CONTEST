// YA-CONTEST — GPL-3.0-or-later
// Skimmer CW nei contest VHF (con l'IC-7610 come sorgente I/Q anche in HF): finché l'SDR riceve (panadapter aperto o ricezione CW dall'SDR) tutto il CW della banda
// ricevuta si decodifica e i nominativi vanno nella band map come spot «SKM». I nominativi che finiscono in /B e
// quelli nei segmenti dei beacon sono beacon: si possono andare ad ascoltare, non si lavorano.
using YaContest.Core.Model;
using YaContest.Rtty.Cw;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    CwSkimmer? _skim;
    int _skimDecodes;

    /// <summary>Contest VHF (tutte le bande da 50 MHz in su) e radio su una banda VHF.</summary>
    bool VhfContestActive
    {
        get
        {
            if (!ContestPicker.VhfBands.Contains(_w.CurrentBand)) return false;
            var d = _w.Session?.Def;
            return d == null || d.Bands.Count == 0 || d.Bands.All(b => ContestPicker.VhfBands.Contains(b));
        }
    }

    /// <summary>Lo skimmer gira (per la riga di stato del panadapter): canali aperti e nominativi trovati.</summary>
    public string SkimmerStatus => _skim == null ? "" : $"skimmer CW: {_skim.Channels().Count} canali, {_skimDecodes} spot";

    double SkimRate => PanFromIcom ? (_icom != null ? Ic7610Iq.Rate / IcomSkimDecim : 0) : _sdr?.SampleRate ?? _fakeRate;
    double SkimCenterHz => PanDevice?.CenterHz ?? _fakeCenter;

    /// <summary>Accende, spegne o aggiorna lo skimmer secondo l'SDR, il contest e le impostazioni (ogni 2 s e quando l'SDR si apre).</summary>
    public void UpdateSkimmer()
    {
        double rate = SkimRate;
        // con l'IC-7610 anche in HF (la banda ricevuta è larga ±960 kHz intorno alla frequenza della radio)
        bool want = _s.SkimmerOn && rate > 0 && (VhfContestActive || PanFromIcom && _icom != null);
        var sk = _skim;
        if (!want || (sk != null && Math.Abs(sk.SampleRate - rate) > 1))
        {
            if (sk != null) { _skim = null; Safe(sk.Dispose); }
            if (!want) return;
            sk = null;
        }
        if (sk == null)
        {
            try
            {
                sk = new CwSkimmer(rate, Math.Clamp(_s.SkimmerMaxChannels, 4, 32), Math.Clamp(_s.SkimmerMinSnrDb, 4, 30));
                sk.Spot += sp => { var center = SkimCenterHz; Ui(() => AddSkimmerSpot(sp, center)); };
                _skim = sk;
            }
            catch (Exception ex) { Diagnostics.Write("Skimmer CW", ex); return; }
        }
        sk.MaxChannels = Math.Clamp(_s.SkimmerMaxChannels, 4, 32);
        sk.MinSnrDb = Math.Clamp(_s.SkimmerMinSnrDb, 4, 30);
    }

    void StopSkimmer()
    {
        var sk = _skim; _skim = null;
        if (sk != null) Safe(sk.Dispose);
    }

    /// <summary>Un nominativo dallo skimmer (thread dell'interfaccia): spot nella band map alla frequenza vera della portante.</summary>
    void AddSkimmerSpot(SkimmerSpot sp, double centerHz)
    {
        if (_skim == null) return;
        double rf = Math.Round(SdrIfToRfKHz(centerHz + sp.OffsetHz), 2);
        var band = Band.FromKHz(rf);
        var session = _w.Session;
        if (band == null || session != null && session.Def.Bands.Count > 0 && !session.Def.Bands.Contains(band.Name)) return;
        bool beacon = sp.Beacon || InBeaconSegment(rf);
        if (!beacon)
        {
            // una sola decodifica dopo CQ/DE di un nominativo che i database non conoscono: si aspetta la ripetizione
            if (!sp.Repeated && KnowsCall(sp.Call) == false) return;
            // prefisso inesistente (cty.dat caricato): decodifica sbagliata
            if (_w.Cty is { } cty) { try { if (cty.Lookup(sp.Call) == null) return; } catch { } }
        }
        var spotter = "SKM" + (sp.Locator.Length > 0 ? " " + sp.Locator : "");
        var comment = $"{sp.Wpm:0} WPM {sp.SnrDb:0} dB" + (beacon ? " beacon" : "");
        var now = DateTime.UtcNow;
        // la stessa stazione su un'altra frequenza della banda (portante scivolata, immagine dell'SDR): vale l'ultima
        var old = _w.SpotsPanel.Spots.Where(x => x.Source is SpotItem.Skimmer or SpotItem.Beacon && x.Call == sp.Call && Band.FromKHz(x.FreqKHz)?.Name == band.Name).ToList();
        // già in band map da meno di un minuto, alla stessa frequenza e con lo stesso locatore: niente da ridisegnare
        if (old.Any(x => Math.Abs(x.FreqKHz - rf) < 0.3 && (now - x.Time).TotalSeconds < 60 && (sp.Locator.Length == 0 || x.Spotter == spotter))) return;
        _w.SpotsPanel.Remove(x => old.Contains(x));
        _skimDecodes++;
        _w.SpotsPanel.Add(new SpotItem(rf, sp.Call, spotter, comment, now, "CW", beacon ? SpotItem.Beacon : SpotItem.Skimmer));
    }
}
