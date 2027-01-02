// YA-CONTEST — GPL-3.0-or-later
// Panadapter: split dal tasto destro (la radio trasmette sulla frequenza cliccata e resta in ricezione dov'è),
// spot del cluster e frequenze annunciate nella chat ON4KST (dal modulo VHF) da mostrare sopra lo spettro.
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Radio;

namespace YaContest.App;

/// <summary>Stazione che nella chat ON4KST ha scritto una frequenza.</summary>
public sealed record KstSpot(string Call, string Locator, double FreqKHz, string Text, DateTime TimeUtc, bool Keep = false);

/// <summary>Uno spot da disegnare sul panadapter: Kst = annunciato nella chat ON4KST (colore a parte).</summary>
public sealed record PanSpot(SpotItem Spot, string Status, bool Kst, string Text)
{
    /// <summary>Ingombro in SSB visto sullo spettro (0 = non è un segno SSB).</summary>
    public double WidthKHz { get; init; }
}

public sealed partial class AppServices
{
    readonly List<KstSpot> _kstSpots = new();
    /// <summary>È arrivata una frequenza dalla chat ON4KST (thread dell'interfaccia).</summary>
    public event Action? KstSpotsChanged;

    public IReadOnlyList<KstSpot> KstSpots { get { lock (_kstSpots) return _kstSpots.ToList(); } }

    /// <summary>Messaggio "kstfreq" dal modulo VHF: una stazione per banda, l'ultimo annuncio vince.</summary>
    void AddKstSpot(JsonElement e)
    {
        string S(string n) => e.TryGetProperty(n, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
        if (!e.TryGetProperty("freqKHz", out var fv) || !fv.TryGetDouble(out var f) || f <= 0) return;
        var call = S("call").Trim().ToUpperInvariant();
        if (call.Length < 3) return;
        var time = e.TryGetProperty("time", out var tv) && tv.ValueKind == JsonValueKind.String && tv.TryGetDateTime(out var t) ? t.ToUniversalTime() : DateTime.UtcNow;
        var text = S("text"); if (text.Length > 200) text = text[..200];
        AddKstSpot(new KstSpot(call, S("loc").Trim().ToUpperInvariant(), f, text, time, e.TryGetProperty("keep", out var kv) && kv.ValueKind == JsonValueKind.True));
    }

    public void AddKstSpot(KstSpot s)
    {
        var band = Band.FromKHz(s.FreqKHz)?.Name;
        lock (_kstSpots)
        {
            _kstSpots.RemoveAll(x => x.Call == s.Call && Band.FromKHz(x.FreqKHz)?.Name == band);
            _kstSpots.Add(s);
            _kstSpots.RemoveAll(x => (DateTime.UtcNow - x.TimeUtc).TotalMinutes > SpotAge.Max);
            while (_kstSpots.Count > 300) _kstSpots.RemoveAt(0);
        }
        // anche la stazione già collegata che annuncia un'altra frequenza si sposta sulla band map
        MoveWorked(KstSpotItem(s));
        _w.SpotsPanel.Render(_w.CurrentBand);
        KstSpotsChanged?.Invoke();
    }

    /// <summary>
    /// Spot da mostrare sul panadapter fra <paramref name="loKHz"/> e <paramref name="hiKHz"/> (frequenze vere): cluster
    /// (non scaduti, modi del contest) e chat ON4KST, con lo stato rispetto al log (doppio / molt. / nuovo).
    /// </summary>
    public List<PanSpot> PanadapterSpots(double loKHz, double hiKHz)
    {
        var now = DateTime.UtcNow;
        var res = new List<PanSpot>();
        var visible = SpotVisibility();   // gli stessi filtri della band map
        var cluster = new List<SpotItem>();
        var keep = SpotAge.Keep(SpotSource.Kst, _s.SpotMinutesPeople, _s.SpotMinutesAuto);   // la stessa età della band map
        foreach (var s in WithWorked(_w.SpotsPanel.Spots.Where(x => x.FreqKHz >= loKHz && x.FreqKHz <= hiKHz && SpotFresh(x, now) && SpotAllowed(x)), f => f >= loKHz && f <= hiKHz))
        {
            cluster.Add(s);
            var st = SpotStatus(s, out _, out var pts);
            if (visible(s, st, pts)) res.Add(new PanSpot(s, st, false, s.Comment));
        }
        foreach (var k in KstSpots.Where(x => x.FreqKHz >= loKHz && x.FreqKHz <= hiKHz && now - x.TimeUtc < keep))
        {
            if (cluster.Any(r => string.Equals(r.Call, k.Call, StringComparison.OrdinalIgnoreCase) && Math.Abs(r.FreqKHz - k.FreqKHz) < 1)) continue;   // già spottato dal cluster
            var si = KstSpotItem(k);
            var st = SpotStatus(si, out _, out var pts);
            if (visible(si, st, pts)) res.Add(new PanSpot(si, st, true, k.Text));
        }
        res.AddRange(SsbPanSpots(loKHz, hiKHz));
        return res;
    }

    /// <summary>Elenco laterale del panadapter (contest VHF): chat ON4KST con frequenza e spot del cluster sulla banda, i più recenti prima.</summary>
    public List<PanSpot> PanadapterList(string band, int max = 80)
    {
        var b = Band.FromName(band);
        if (b == null) return new();
        var now = DateTime.UtcNow;
        var res = new List<PanSpot>();
        foreach (var s in _w.SpotsPanel.Spots.Where(x => Band.FromKHz(x.FreqKHz)?.Name == b.Name && (now - x.Time).TotalMinutes < 60 && !SpotTooFar(x)))
            res.Add(new PanSpot(s, SpotStatus(s), false, s.Comment));
        foreach (var k in KstSpots.Where(x => Band.FromKHz(x.FreqKHz)?.Name == b.Name && (now - x.TimeUtc).TotalMinutes < 60))
        {
            var si = KstSpotItem(k);
            if (!SpotTooFar(si)) res.Add(new PanSpot(si, SpotStatus(si), true, k.Text));
        }
        return res.OrderByDescending(p => p.Spot.Time).Take(max).ToList();
    }

    /// <summary>Filtri della band map cambiati: anche il panadapter del modulo VHF si aggiorna subito.</summary>
    public void BandmapFiltersChanged() { _vhfSpotsSig = ""; Safe(VhfPanTick); }

    static SpotItem KstSpotItem(KstSpot k) => new(k.FreqKHz, k.Call, "ON4KST" + (k.Locator.Length > 0 ? " " + k.Locator : ""), k.Text, k.TimeUtc, "") { Keep = k.Keep };

    // ------------------------------------------------------------------ split

    /// <summary>Frequenza vera (kHz) di trasmissione in split, null se la radio non è in split.</summary>
    public double? SplitTxKHz => _rig is { Split: true, TxFreqKHz: double tx } && tx > 0 ? RigToRf(tx) : null;

    /// <summary>
    /// Split: la radio trasmette su <paramref name="rfKHz"/> (frequenza vera) e resta in ricezione dov'è. Rifiutato nei
    /// segmenti dei beacon se la trasmissione lì è bloccata, durante la trasmissione o senza radio.
    /// </summary>
    public bool SetSplitTx(double rfKHz)
    {
        if (!RigReady) { _w.Toast("Split: radio non collegata"); return false; }
        if (_rig!.Ptt) { _w.Toast("Split: non durante la trasmissione"); return false; }
        if (_s.TxBlockBeacons && InBeaconSegment(rfKHz))
        {
            _w.Toast($"Split rifiutato: {rfKHz / 1000:0.000} MHz è nel segmento dei beacon (si ascolta, non si trasmette)");
            return false;
        }
        rfKHz = Math.Round(rfKHz, 2);
        _ = Run(() => _rig!.SetSplitAsync(true, RigToIf(rfKHz)));
        _w.Toast($"Split: TX {rfKHz:0.00} kHz, RX {_w.FreqKHz:0.00} kHz");
        return true;
    }

    /// <summary>Split spento: si trasmette di nuovo sulla frequenza di ricezione.</summary>
    public void SplitOff()
    {
        if (!RigReady) return;
        if (_rig!.Ptt) { _w.Toast("Split: non durante la trasmissione"); return; }
        _ = Run(() => _rig!.SetSplitAsync(false));
        _w.Toast("Split spento");
    }

    /// <summary>Velocità della cascata cambiata dalle impostazioni o dalla barra del panadapter.</summary>
    public void ApplyPanadapterSettings()
    {
        var rps = Math.Clamp(_s.PanWfRowsPerSec, 2, 40);
        if (_pan != null && Math.Abs(_pan.RowsPerSecond - rps) > 0.01) _pan.RowsPerSecond = rps;
    }
}
