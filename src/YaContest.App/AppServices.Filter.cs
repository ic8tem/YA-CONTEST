// YA-CONTEST — GPL-3.0-or-later
// Filtro di ricezione della radio dedicato per ogni modo (CW, RTTY, SSB, digitali), con una larghezza stretta e una larga.
// Si manda quando cambia il modo: se poi l'operatore lo cambia dalla radio, la sua scelta resta fino al cambio di modo.
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Rig;

namespace YaContest.App;

public sealed partial class AppServices
{
    RigFilterGroup _filterGroup;                       // modo per cui il filtro è già stato mandato
    readonly HashSet<RigFilterGroup> _filterWide = new();   // modi in cui l'operatore ha scelto il largo
    int _cwFilterUsed;                                 // larghezza con cui lavora il decodificatore CW
    DispatcherTimer? _cwFilterTimer;

    /// <summary>Filtro CW in uso: quello letto dalla radio, altrimenti quello delle impostazioni.</summary>
    int CwFilterNow => Math.Clamp(_rig is { Status: DeviceStatus.Connected, Mode: Mode.CW, FilterHz: >= 50 and <= 4000 } r && _if12 == null ? r.FilterHz : _s.CwFilterHz, 100, 3000);

    void ResetRigFilter() { _filterGroup = RigFilterGroup.None; _cwFilterTimer?.Stop(); _w.SetFilterStatus(""); _w.Digital.SetRttyFilter(0); }

    int FilterWidth(RigFilterGroup g, string raw)
    {
        bool wide = _filterWide.Contains(g);
        return g switch
        {
            RigFilterGroup.Cw => wide ? _s.RigFilterCwWide : _s.RigFilterCw,
            RigFilterGroup.Rtty => RigFilters.RttyWidth(raw, wide ? _s.RigFilterRttyWide : _s.RigFilterRtty, _s.RttyMark, _s.RttyShift),
            RigFilterGroup.Ssb => wide ? _s.RigFilterSsbWide : _s.RigFilterSsb,
            RigFilterGroup.Data => _s.RigFilterData,
            _ => 0,
        };
    }

    /// <summary>Manda alla radio il filtro del modo in uso, se il modo è cambiato (o sempre con force).</summary>
    void ApplyRigFilter(bool force = false)
    {
        var rig = _rig;
        if (!_s.RigFilterOn || rig == null || rig.RawMode.Length == 0 || _if12 != null) return;   // con la IF 12 kHz il filtro largo serve
        if (Tuning || Transmitting) return;   // TUNE in SSB passa per il CW: il filtro non si tocca
        // FT8 e simili con WSJT-X: la radio dice solo «dati», il modo vero è quello del programma
        var g = RigFilters.GroupOf(RigModeForContest(rig.Mode) ?? rig.Mode);
        if (g == _filterGroup && !force) return;
        _filterGroup = g;
        int hz = FilterWidth(g, rig.RawMode);
        if (hz > 0) { var raw = rig.RawMode; _ = Run(() => rig.SetFilterAsync(raw, hz)); }
    }

    /// <summary>Ctrl+Maiusc+F: filtro stretto / largo nel modo in uso.</summary>
    public void ToggleRigFilter()
    {
        var rig = _rig;
        if (rig == null || rig.Status != DeviceStatus.Connected) { _w.Toast("Filtro: nessuna radio collegata"); return; }
        if (!_s.RigFilterOn) { _w.Toast("Filtro: accendi «Filtro per ogni modo» in Impostazioni › Radio, keyer e audio"); return; }
        if (Tuning || Transmitting) { _w.Toast("In trasmissione: il filtro non si cambia"); return; }
        var g = RigFilters.GroupOf(RigModeForContest(rig.Mode) ?? rig.Mode);
        if (g is RigFilterGroup.None or RigFilterGroup.Data) { _w.Toast("Filtro stretto / largo: solo in CW, RTTY e SSB"); return; }
        if (!_filterWide.Remove(g)) _filterWide.Add(g);
        ApplyRigFilter(true);
        _w.Toast($"Filtro {(_filterWide.Contains(g) ? "largo" : "stretto")}: {FilterWidth(g, rig.RawMode)} Hz");
    }

    void ShowRigFilter()
    {
        var t = _rig is { Status: DeviceStatus.Connected, FilterHz: > 0 } r ? $"Filtro {r.FilterHz} Hz" : "";
        _w.SetFilterStatus(t); _w.Digital.SetRttyFilter(t.Length > 0 ? _rig!.FilterHz : 0);
    }

    DispatcherTimer? _tonesTimer;
    /// <summary>Mark o shift cambiati dalla colonna RTTY: decodificatore, cascata, croce e filtro della radio li seguono.</summary>
    void OnRttyTonesChanged()
    {
        if (_tonesTimer == null)
        {
            _tonesTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };   // tenendo premute le frecce si applica una volta
            _tonesTimer.Tick += (_, _) =>
            {
                _tonesTimer!.Stop(); _s.Save();
                if (_rtty is { } e)
                    try { e.Configure(_s.RttyMark, _s.RttyMark + _s.RttyShift, e.Baud, e.Decoders, e.Flags); } catch (Exception ex) { _w.Toast("RTTY: " + ex.Message); }
                if (_filterGroup == RigFilterGroup.Rtty) ApplyRigFilter(true);
            };
        }
        _tonesTimer.Stop(); _tonesTimer.Start();
    }

    /// <summary>Larghezza nuova letta dalla radio: barra in basso, e in CW decodificatore e cascata la seguono.</summary>
    void OnRigFilterRead()
    {
        ShowRigFilter();
        if (_cwFilterTimer == null)
        {
            // la manopola del filtro passa per molte larghezze: si aspetta che stia ferma
            _cwFilterTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(800) };
            _cwFilterTimer.Tick += (_, _) =>
            {
                _cwFilterTimer!.Stop();
                if (_cwRx == null || Transmitting || CwFilterNow == _cwFilterUsed) return;
                StopCwRx(); UpdateRx(_w.CurrentMode);
            };
        }
        _cwFilterTimer.Stop(); _cwFilterTimer.Start();
    }
}
