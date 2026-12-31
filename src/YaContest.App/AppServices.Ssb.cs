// YA-CONTEST — GPL-3.0-or-later
// Presenze in SSB viste dal panadapter: sulla band map compare «SSB?» alla frequenza da leggere sulla radio; un clic (o
// Ctrl+Su/Giù) ci porta la radio. Il segno non ha nominativo e non si lega alle stazioni collegate: lì può esserci un altro.
using YaContest.Core.Contest;
using YaContest.Core.Diag;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    readonly SsbPresence _ssb = new();
    readonly SsbMarks _ssbMarks = new();
    float[] _ssbRow = Array.Empty<float>();
    bool _ssbHooked, _ssbDirty;
    volatile bool _ssbOn;
    DateTime _ssbMuteUntil;

    bool SsbWanted => _s.SsbPresenceOn && (ContestHasMode("SSB") || ContestHasMode("PH"));

    /// <summary>Accende o spegne il riconoscimento sullo spettro I/Q aperto adesso (con <see cref="UpdateSkimmer"/>, ogni 2 s).</summary>
    void UpdateSsb()
    {
        if (!_ssbHooked) { _ssbHooked = true; _ssb.Heard += l => { var a = l.ToArray(); Ui(() => OnSsbHeard(a)); }; }
        _ssbOn = SsbWanted && _pan != null && PanScaleWarning == null;
        if (_pan is not { } p) return;
        if (!_ssbOn || PanFromRig) { p.Fast = null; return; }
        p.Fast ??= (row, rate) =>
        {
            if (_pan != p || PanDevice is not { } d || rate < 12000) return;   // l'audio della radio è largo quanto una voce sola
            if (Transmitting) { _ssb.Reset(); return; }
            _ssb.IqImages = true; _ssb.Push(row, d.CenterHz, rate, Environment.TickCount64);
        };
    }

    /// <summary>Riga dello scopio della radio (dB): lo stesso riconoscimento, se lo spettro è abbastanza fitto.</summary>
    void PushSsbScope(float[] db, double centerHz, double span)
    {
        if (!_ssbOn || span < 12000 || span / db.Length > SsbPresence.MaxBinHz) return;
        if (Transmitting) { _ssb.Reset(); return; }
        if (_ssbRow.Length != db.Length) _ssbRow = new float[db.Length];
        for (int i = 0; i < db.Length; i++) _ssbRow[i] = MathF.Pow(10, db[i] / 10);
        _ssb.IqImages = false; _ssb.Push(_ssbRow, centerHz, span, Environment.TickCount64);
    }

    void OnSsbHeard(SsbHit[] hits)
    {
        if (PanScaleWarning != null) return;
        foreach (var h in hits) SsbHeardAt(SdrIfToRfKHz(h.LoHz), SdrIfToRfKHz(h.HiHz), h.SnrDb);
    }

    /// <summary>Una voce fra due frequenze vere (kHz), dal panadapter di qui o da quello del modulo VHF.</summary>
    internal void SsbHeardAt(double loKHz, double hiKHz, double snrDb)
    {
        // la nostra trasmissione resta qualche secondo nella memoria dello spettro
        if (!SsbWanted || Transmitting || DateTime.UtcNow < _ssbMuteUntil) return;
        var f = SsbMarks.Dial(loKHz, hiKHz);
        if (!SsbMarks.PhoneSegment(f) || InBeaconSegment(f)) return;
        if (_w.Session?.Def is { Bands.Count: > 0 } d && !d.Bands.Contains(Band.FromKHz(f)!.Name)) return;
        if (_ssbMarks.Heard(f, snrDb, DateTime.UtcNow))
        {
            Diagnostics.Trace(LogTopic.Spots, "SSB?", $"voce a {f:0.0} kHz, {snrDb:0} dB");
            _w.SpotsPanel.Render(_w.CurrentBand);
        }
        else _ssbDirty = true;
    }

    /// <summary>Ogni secondo: via i segni muti da troppo, band map aggiornata se qualcosa è cambiato.</summary>
    void SsbTick()
    {
        if (Transmitting) _ssbMuteUntil = DateTime.UtcNow.AddSeconds(4);
        bool gone = !SsbWanted ? _ssbMarks.Remove(_ => true) : _ssbMarks.Expire(DateTime.UtcNow, Math.Clamp(_s.SsbPresenceSeconds, 3, 600));
        if (gone || _ssbDirty) { _ssbDirty = false; _w.SpotsPanel.Render(_w.CurrentBand); }
    }

    static SpotItem SsbItem(SsbMark m) => new(Math.Round(m.FreqKHz, 1), "SSB?", "panadapter", $"{m.SnrDb:0} dB", m.LastHeard, "PH", SpotItem.Presence);

    /// <summary>Segni «SSB?» della banda, da aggiungere alla band map dopo i filtri.</summary>
    internal IEnumerable<SpotItem> SsbItems(string? band) =>
        _ssbMarks.All.Where(m => band == null || Band.FromKHz(m.FreqKHz)?.Name == band).Select(SsbItem);

    // ------------------------------------------------------------------ spot FT8/FT4 degli skimmer dei cluster

    int _ft8Dropped;

    /// <summary>Gli spot FT8/FT4 non entrano nella band map, salvo che si stia lavorando in quei modi o in un contest solo digitale.</summary>
    bool DropFt8 => _s.BandmapHideFt8 && _w.CurrentMode is not (Mode.FT8 or Mode.FT4)
        && !(_w.Session?.Def is { Modes.Count: > 0 } d && d.Modes.All(m => NormalizeSpotMode(m) is "FT8" or "FT4"));

    static bool IsFt8(SpotItem s) => s.Source.Length == 0 && Ft8Spots.Is(s.FreqKHz, s.Mode, s.Comment);
}
