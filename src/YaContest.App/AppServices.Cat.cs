// YA-CONTEST — GPL-3.0-or-later
// CAT caduto in gara: frequenza in rosso, conferma della banda al primo QSO, QSO da rivedere, riallineamento al ritorno.
// Chi non ha una radio nelle impostazioni (log a mano) non passa mai di qui: _cat resta null.
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Radio.Rig;

namespace YaContest.App;

public sealed partial class AppServices
{
    CatWatch? _cat;
    Mode _catMode;   // modo sullo schermo quando il CAT è caduto

    bool CatOn => _s.CatLostWarn && _rig != null && _cat != null;
    /// <summary>La frequenza sullo schermo non è più letta dalla radio.</summary>
    public bool CatLost => CatOn && _cat!.Lost(DateTime.UtcNow);
    /// <summary>Un QSO registrato adesso è da rivedere.</summary>
    public bool CatDoubtful => CatOn && _cat!.Doubtful(DateTime.UtcNow);
    public bool CatAskBand => CatOn && _cat!.Ask(DateTime.UtcNow);
    /// <summary>L'operatore ha detto lui banda o modo: fino al ritorno del CAT non si chiede più.</summary>
    public void CatConfirm() { if (CatLost) _cat!.Confirm(); }

    CatWatch StartCatWatch()
    {
        // radio spenta all'avvio: nessun cambio di stato ridisegna la frequenza quando l'attesa finisce
        DispatcherTimer.RunOnce(() => { if (CatLost) _w.RefreshAll(); }, CatWatch.StartWait + TimeSpan.FromSeconds(1));
        return _cat = new CatWatch(DateTime.UtcNow);
    }

    /// <summary>Cambio di stato del CAT (thread dell'interfaccia). Al ritorno la radio può non essersi mossa: nessun altro avviso arriverebbe.</summary>
    void CatStatus(CatWatch cat, IRig rig, bool connected)
    {
        if (!connected && cat.Connected) _catMode = _w.CurrentMode;
        if (!cat.Update(connected, DateTime.UtcNow) || !ReferenceEquals(rig, _rig) || rig.FreqKHz <= 0) return;
        if (_w.CurrentMode != _catMode) RigMode(rig);   // modo cambiato a mano nel frattempo: vale quello della radio
        else _w.SetRadio(RigToRf(rig.FreqKHz), null);
        Remember(_w.FreqKHz);
    }

    /// <summary>La radio dice il suo modo (e la frequenza).</summary>
    void RigMode(IRig r)
    {
        If12RigMode(r.Mode);
        _w.SetRadio(r.FreqKHz > 0 ? RigToRf(r.FreqKHz) : _w.FreqKHz, RigModeForContest(r.Mode));
        UpdateRx(_w.CurrentMode);
        if (r.Mode == Mode.CW) _ = ReadRigPitchAsync();
        ApplyRigFilter(); RestoreAmFilter(); PanFollowRig(); If12Return();
    }

    /// <summary>Il DATA della radio è fonia? Con WSJT-X attivo no: il modo lo dice lui.</summary>
    bool DataIsSsb() => !(WsjtxActive && _wsjtxMode != null) && DataMode.IsSsb(_s.RigDataMeans, _w.Session?.Def.Modes);

    /// <summary>Ultima frequenza usata su una banda in quel modo, o quella tipica.</summary>
    public double FreqOn(Band b, Mode m) => _lastFreqOnBand.TryGetValue(b.Name + "/" + ModeKey(m), out var f) ? f : DefaultFreq(b, m);
}
