// YA-CONTEST — GPL-3.0-or-later
// Panadapter nel modulo YA-CONTEST-VHF: un solo programma alla volta apre l'SDR (SDRplay o IC-7610). Quando il modulo
// lo chiede (sdrclaim) qui si chiudono panadapter, skimmer e ricezione CW dall'SDR; riaprire il panadapter qui lo
// riprende (sdrrevoke). Il modulo riceve lo stato della radio, i transverter e le etichette (cluster, chat ON4KST,
// skimmer, con lo stato sul log); i suoi clic (QSY, split, spot) e i nominativi del suo skimmer si eseguono qui, con
// le stesse regole (segmenti dei beacon compresi). Messaggi: YaContest.Core.Net/VhfLinkPan.cs.
using System.Text.Json;
using Avalonia.Threading;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Panadapter;

namespace YaContest.App;

public sealed partial class AppServices
{
    volatile bool _sdrLentToVhf;
    string _vhfRigSent = "", _vhfSpotsSig = "";
    int _vhfRigAge, _vhfSpotsAge;

    /// <summary>L'SDR è in prestito al panadapter del modulo VHF.</summary>
    public bool SdrLentToVhf => _sdrLentToVhf;

    /// <summary>IC-7610 come sorgente sopra i 50 MHz senza il transverter giusto: avviso al posto della scala (null = scala vera).</summary>
    public string? PanScaleWarning => PanFromIcom ? Ic7610Range.Warning(_w.FreqKHz, RigXvtr) : null;

    /// <summary>Spot del panadapter nel formato condiviso (lo SpotItem resta nel Tag per il clic).</summary>
    public static PanLabel ToLabel(PanSpot p) => new(p.Spot.FreqKHz, p.Spot.Call, p.Spot.Spotter, p.Spot.Comment, p.Spot.Time, p.Status, p.Kst, p.Spot.Source, p.Text, p.Spot) { WidthKHz = p.WidthKHz };

    bool MainOwnsSdr => _sdr != null || _icom != null;

    static VhfLinkXvtr LinkXvtr(YaContest.Sdr.Transverter x) => new() { On = x.Enabled, LoMHz = x.LoHz / 1e6, Inverted = x.Inverted };

    /// <summary>Stato della radio e impostazioni del panadapter per il modulo VHF.</summary>
    internal VhfLinkRig VhfRig() => new()
    {
        FreqKHz = _w.FreqKHz, TxKHz = SplitTxKHz ?? 0, Split = SplitTxKHz != null, Mode = _w.CurrentMode.ToString(), Band = _w.CurrentBand, Tx = Transmitting || RadioOnAir || Tuning,
        RigXvtr = LinkXvtr(RigXvtr), SdrXvtr = LinkXvtr(SdrXvtr),
        Source = _s.PanSource == Settings.PanSourceIc7610 ? VhfLinkRig.SourceIc7610 : SdrKind,
        TciAddress = _s.TciAddress, TciReceiver = _s.TciIqReceiver, TciRate = _s.TciIqRate, ExtIoDll = _s.ExtIoDll, ExtIoGui = _s.ExtIoShowGui, ExtIoSettingsFile = ExtIoSettingsFile(_s.ExtIoDll),
        TapIfHz = SdrOnIfTap && _s.PanSource != Settings.PanSourceIc7610 ? TapIfHz : 0, TapBaseHz = _s.PanIfKHz * 1000, TapSide = _s.PanIfSide, RitHz = _rig?.RitHz ?? 0,
        SkimCw = ContestHasMode("CW"), SkimAuto = _s.SkimmerAuto, SkimRtty = ContestHasMode("RTTY"), Ssb = SsbWanted,
        SdrRate = _s.SdrplayRate, SdrGainReduction = _s.SdrplayGainReduction, SdrLna = _s.SdrplayLna, SdrAgc = _s.SdrplayAgc, SdrLoLock = _s.SdrplayLoLock,
        IcomOffsetHz = _s.Ic7610CenterOffsetHz, IcomInvert = _s.Ic7610InvertIq, IcomD3xxPath = _s.Ic7610D3xxPath,
        SkimMaxChannels = _s.SkimmerMaxChannels, SkimMinSnrDb = _s.SkimmerMinSnrDb,
        Lend = _s.PanLendToVhf, Owner = _sdrLentToVhf ? "vhf" : MainOwnsSdr ? "main" : "",
    };

    /// <summary>Manda lo stato della radio al modulo VHF se è cambiato (o ogni 5 s); subito dopo un QSY.</summary>
    public void SendVhfRig(bool force = false)
    {
        var v = _vhf;
        if (v == null || v.Clients == 0) return;
        try
        {
            var r = VhfRig();
            var json = VhfLinkMsg.Serialize(r);
            if (!force && json == _vhfRigSent && _vhfRigAge < 5) return;
            _vhfRigSent = json; _vhfRigAge = 0;
            v.Send(r);
        }
        catch (Exception ex) { Diagnostics.Write("Collegamento VHF", ex); }
    }

    /// <summary>Ogni secondo: stato della radio e, mentre il modulo ha il panadapter, le etichette della banda.</summary>
    void VhfPanTick()
    {
        var v = _vhf;
        if (v == null || v.Clients == 0) return;
        _vhfRigAge++;
        SendVhfRig();
        if (!_sdrLentToVhf || _ticks % 2 != 0) return;
        try
        {
            var msg = VhfPanSpots();
            var sig = string.Join(";", msg.Spots.Select(x => $"{x.Call}@{x.FreqKHz}@{x.Status}@{x.Kst}@{x.Source}@{x.WidthKHz}@{x.TimeUtc.Ticks}"));
            if (sig == _vhfSpotsSig && ++_vhfSpotsAge < 10) return;
            _vhfSpotsSig = sig; _vhfSpotsAge = 0;
            v.Send(msg);
        }
        catch (Exception ex) { Diagnostics.Write("Collegamento VHF", ex); }
    }

    /// <summary>Etichette della banda della radio (cluster, chat ON4KST, skimmer) con lo stato rispetto al log.</summary>
    internal VhfLinkPanSpots VhfPanSpots()
    {
        var b = Band.FromKHz(_w.FreqKHz) ?? Band.FromName(_w.CurrentBand);
        var msg = new VhfLinkPanSpots { Band = b?.Name ?? "" };
        if (b == null) return msg;
        // la banda intera (con un margine per i transverter con l'IF a cavallo): l'SDR può ricevere più della banda
        foreach (var p in PanadapterSpots(b.LowKHz - 50, b.HighKHz + 50).OrderByDescending(p => p.Spot.Time).Take(VhfLinkPanSpots.Max))
            msg.Spots.Add(new VhfLinkPanSpot
            {
                FreqKHz = p.Spot.FreqKHz, Call = p.Spot.Call, Spotter = p.Spot.Spotter, Comment = p.Spot.Comment, TimeUtc = p.Spot.Time,
                Status = p.Status, Kst = p.Kst, Source = p.Spot.Source, Text = p.Text.Length > 200 ? p.Text[..200] : p.Text, WidthKHz = Math.Round(p.WidthKHz, 1),
            });
        return msg;
    }

    /// <summary>Messaggi del panadapter del modulo (thread dell'interfaccia); false se il tipo non è suo.</summary>
    bool OnVhfPanCommand(string t, JsonElement e)
    {
        double F() => e.TryGetProperty("freqKHz", out var v) && v.TryGetDouble(out var f) ? f : 0;
        switch (t)
        {
            case "sdrclaim": GrantSdrToVhf(); return true;
            case "sdrrelease":
                if (_sdrLentToVhf)
                {
                    _sdrLentToVhf = false; _w.Toast("Il modulo VHF ha chiuso il suo panadapter: l'SDR è di nuovo libero qui");
                    // «Sempre visibile»: torna qui, ma non subito: il driver chiude con calma e il modulo può richiederlo (sorgente cambiata)
                    DispatcherTimer.RunOnce(() => { if (_w.IsVisible) _w.OpenKeptPanadapter(); }, TimeSpan.FromSeconds(1));
                }
                SendVhfRig(force: true);
                return true;
            case "qsy":
            {
                var f = F();
                if (f <= 0 || Band.FromKHz(f) == null) return true;
                if (Transmitting || RadioOnAir) { _w.Toast("QSY dal modulo VHF non fatto: in trasmissione"); return true; }
                SetFrequency(Math.Round(f, 2));
                return true;
            }
            case "splittx": { var f = F(); if (f > 0) SetSplitTx(f); return true; }   // anche qui niente TX nei segmenti dei beacon
            case "splitoff": SplitOff(); return true;
            case "gospot":
            {
                var g = VhfLinkMsg.Parse<VhfLinkGoSpot>(e);
                if (g == null || g.FreqKHz <= 0 || g.Call.Length < 3) return true;
                var call = g.Call.Trim().ToUpperInvariant();
                var si = _w.SpotsPanel.Spots.Where(x => string.Equals(x.Call, call, StringComparison.OrdinalIgnoreCase) && Math.Abs(x.FreqKHz - g.FreqKHz) < 1).OrderByDescending(x => x.Time).FirstOrDefault()
                         ?? new SpotItem(g.FreqKHz, call, g.Source is PanLabel.Skimmer or PanLabel.Beacon ? "SKM" : g.Source == PanLabel.ClusterBeacon ? "cluster" : "ON4KST", "", DateTime.UtcNow, "", g.Source is PanLabel.Skimmer or PanLabel.Beacon or PanLabel.ClusterBeacon or SpotItem.Presence ? g.Source : "");
                if (Transmitting || RadioOnAir) { _w.Toast("QSY dal modulo VHF non fatto: in trasmissione"); return true; }
                GoToSpot(si);
                return true;
            }
            case "skimspot":
            {
                var s = VhfLinkMsg.Parse<VhfLinkSkimSpot>(e);
                if (s == null || !_sdrLentToVhf || s.FreqKHz <= 0 || s.Call.Length < 3) return true;   // solo dallo skimmer che ha l'SDR
                AddSkimmerSpotRf(s.Call.Trim().ToUpperInvariant(), s.Loc.Trim().ToUpperInvariant(), s.Beacon, s.Repeated, s.Wpm, s.SnrDb, Math.Round(s.FreqKHz, 2), s.Calling, s.Weak, s.Mode == "RTTY" ? "RTTY" : "CW");
                return true;
            }
            case "ssb":
            {
                var v = VhfLinkMsg.Parse<VhfLinkSsb>(e);
                if (v != null && _sdrLentToVhf && v.LoKHz > 0 && v.HiKHz > 0) SsbHeardAt(v.LoKHz, v.HiKHz, v.SnrDb);
                return true;
            }
            case "opensettings":
                _w.OpenRadioSettings(VhfLinkMsg.Parse<VhfLinkOpenSettings>(e)?.Page == VhfLinkOpenSettings.Transverter ? "Transverter" : null);
                return true;
        }
        return false;
    }

    /// <summary>Il modulo vuole l'SDR: se l'impostazione lo permette si chiude tutto qui e si risponde sì.</summary>
    void GrantSdrToVhf()
    {
        var v = _vhf;
        if (v == null) return;
        var src = _s.PanSource == Settings.PanSourceIc7610 ? VhfLinkRig.SourceIc7610 : SdrKind;
        if (!_s.PanLendToVhf)
        {
            v.Send(new VhfLinkSdrGrant { Ok = false, Source = src, Reason = "YA-CONTEST tiene l'SDR: spunta «Panadapter nel modulo VHF» in Impostazioni › Radio, keyer e audio › Panadapter" });
            return;
        }
        bool had = MainOwnsSdr || _pan != null;
        _w.ClosePanadapterWindow();   // chiude anche il dispositivo (ClosePanadapter)
        ClosePanadapter();
        StopSdr();                    // anche la ricezione CW dall'SDR
        _sdrLentToVhf = true;
        SendVhfRig(force: true);
        v.Send(new VhfLinkSdrGrant { Ok = true, Source = src });
        _vhfSpotsSig = ""; VhfPanTick();
        _w.Toast($"Panadapter {PanSourceName} passato al modulo VHF" + (had ? ": qui è chiuso (riaprirlo qui lo riprende)" : ""));
    }

    /// <summary>
    /// Riprende l'SDR dal modulo VHF (prima di aprire qui il panadapter): il modulo chiude il suo e risponde; se non
    /// risponde entro 3 s si prova lo stesso (il dispositivo potrebbe risultare occupato).
    /// </summary>
    public async Task<bool> ReclaimSdrFromVhfAsync()
    {
        var v = _vhf;
        if (!_sdrLentToVhf) return true;
        if (v == null || v.Clients == 0) { _sdrLentToVhf = false; return true; }
        _w.Toast("Panadapter: lo chiudo nel modulo VHF e lo apro qui…");
        v.Send(new VhfLinkSdrRevoke { Reason = "YA-CONTEST ha riaperto il panadapter: l'SDR torna al programma principale" });
        for (int i = 0; i < 30 && _sdrLentToVhf; i++) await Task.Delay(100);
        if (_sdrLentToVhf)
        {
            _sdrLentToVhf = false;
            _w.Toast("Il modulo VHF non ha risposto: provo ad aprire lo stesso l'SDR qui");
        }
        await Task.Delay(300);   // il driver chiude il dispositivo con calma
        return true;
    }

    /// <summary>Un modulo si è scollegato: se aveva l'SDR, l'SDR torna libero.</summary>
    void OnVhfClientDropped()
    {
        var v = _vhf;
        if (_sdrLentToVhf && (v == null || v.Clients == 0))
        {
            _sdrLentToVhf = false; _w.OpenKeptPanadapter();
            _w.Toast("Modulo VHF scollegato: l'SDR è di nuovo libero qui");
        }
        _vhfRigSent = "";
        if (v == null || v.Clients == 0) _w.ShowVhfAlerts(Array.Empty<YaContest.Core.Net.VhfLinkAlert>());
        RotorVhfDropped();
    }
}
