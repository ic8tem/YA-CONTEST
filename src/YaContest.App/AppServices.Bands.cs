// YA-CONTEST — GPL-3.0-or-later
// La stazione banda per banda (BandSetup): quale transverter è in uso adesso, banda vera all'amplificatore, tempi del PTT della banda.
using YaContest.Core.Model;
using YaContest.Radio;
using YaContest.Radio.Keying;
using YaContest.Sdr;

namespace YaContest.App;

public sealed partial class AppServices
{
    /// <summary>Transverter della banda di adesso; finché non c'è la tabella (oscillatore che non si capisce di che banda è) quello unico di prima.</summary>
    Transverter RigXvtr => _s.BandRows is not { } rows ? new(_s.RigXvtrOn, _s.RigXvtrLoMHz * 1e6, _s.RigXvtrInverted)
        : BandSetup.Xvtr(rows, _s.BandNow) is { } r ? new(true, r.LoMHz * 1e6, r.Inverted) : Transverter.None;

    (double IfKHz, string Band, long Until) _bandWant;   // QSY chiesto dal programma: la radio ci sta arrivando

    /// <summary>La radio dice una frequenza (thread del CAT): si decide su quale banda si è davvero, prima di convertirla.</summary>
    void BandFollow(double ifKHz)
    {
        if (_s.BandRows is not { } rows) return;
        bool first = !_bandRead; _bandRead = true;
        var w = _bandWant; var contest = _w.Session?.Def.Bands;
        if (w.Band is { Length: > 0 } && Environment.TickCount64 < w.Until && Math.Abs(w.IfKHz - ifKHz) < 1) SetBandNow(w.Band, first);
        else if (BandSetup.Resolve(rows, ifKHz, first ? BandSetup.Remembered(_s.BandNow, contest) : _s.BandNow, contest) is { } b) SetBandNow(b, first);
    }

    bool _bandRead;   // da quando è partita la radio si è già letta una frequenza

    /// <summary>La banda vera di adesso. Arrivando su una banda con la potenza scritta nella tabella la si ricorda: dal programma, dal pannello della radio e al primo collegamento.</summary>
    void SetBandNow(string band, bool first = false)
    {
        bool other = band != _s.BandNow;
        _s.BandNow = band;
        if ((other || first) && BandSetup.Row(_s.BandRows, band) is { MaxW: > 0 } row)
            Ui(() => _w.Toast($"{AmpBandPolicy.Label(band)}: al massimo {row.MaxW:0.##} W dalla radio (il programma non regola la potenza)"));
    }

    bool HasXvtr => _s.BandRows?.Any(r => r.Xvtr) == true;

    BandNotifier? _bandTell;
    /// <summary>La banda vera all'amplificatore e al dispositivo SO2R.</summary>
    BandNotifier BandTell => _bandTell ??= new(() => _ampGuard, So2rFrequency, () => _otrsp != null && _s.So2rSendBand || _ant?.On == true, m => Ui(() => _w.Toast(m)));

    /// <summary>La radio può andare su questa frequenza vera? Se no si dice perché, e chi chiama non tocca niente (modo, split, nominativo).</summary>
    public bool FreqPossible(double rfKHz)
    {
        if (_rig?.Status != DeviceStatus.Connected || BandSetup.Problem(BandSetup.Row(_s.BandRows, Band.FromKHz(rfKHz)?.Name ?? ""), rfKHz) is not { } why) return true;
        _w.Toast("Frequenza non cambiata: " + why + BandTableHint);
        return false;
    }

    /// <summary>Il programma va su una frequenza vera: da qui vale la riga della sua banda.</summary>
    void BandGo(double rfKHz)
    {
        if (_s.BandRows is not { } rows || Band.FromKHz(rfKHz)?.Name is not { } band) return;
        SetBandNow(band);
        _bandWant = (BandSetup.Row(rows, band)?.ToIf(rfKHz) ?? rfKHz, band, Environment.TickCount64 + 3000);
    }

    /// <summary>Frequenza vera di WSJT-X, che può non sapere del transverter. Senza CAT la banda la decide lei (nessun altro la aggiorna), e con lei il contest aperto.</summary>
    double WsjtxKHz(double khz)
    {
        if (_rig != null || _s.BandRows is not { } rows) return BandSetup.Real(_s.BandRows, _s.BandNow, khz);
        var real = BandSetup.RealNoCat(rows, khz, _w.Session?.Def.Bands);
        if (Band.FromKHz(real)?.Name is { } band) SetBandNow(band);
        return real;
    }

    const string BandTableHint = ". Correggi: Impostazioni › Radio › Tabella per banda";

    /// <summary>Oscillatore sbagliato per la banda di adesso: non si trasmette.</summary>
    string? BandTxProblem => BandSetup.Problem(BandSetup.Row(_s.BandRows, _w.CurrentBand), SplitTxKHz ?? _w.FreqKHz);

    /// <summary>«IF 28,300» mentre si lavora col transverter.</summary>
    string IfText => RigXvtr.Enabled && _w.FreqKHz > 0 ? $"IF {(RigToIf(_w.FreqKHz) / 1000).ToString("0.000", YaContest.Core.Lang.Culture)}" : "";

    /// <summary>Bande senza amplificatore: quelle escluse e quelle segnate nella tabella.</summary>
    List<string> AmpExcluded => (_s.AmpExcludedBands ?? new()).Concat(_s.BandRows?.Where(r => r.NoAmp).Select(r => r.Band) ?? Array.Empty<string>()).ToList();

    (int Lead, int Tail) PttTimes => BandSetup.Ptt(_s.BandRows, _w.CurrentBand, _s.PttLeadMs, _s.PttTailMs, _s.PreampMinMs);
    /// <summary>Ritardo minimo di questa banda anche per RTTY e voce (0 = nessuno).</summary>
    int PttFloor => BandSetup.Floor(_s.BandRows, _w.CurrentBand, _s.PreampMinMs);
    int RttyLead => Math.Max(Math.Clamp(_s.RttyLeadMs, 0, 2000), PttFloor);

    (int, int) _wkTimes = (-1, -1);

    /// <summary>I tempi della banda di adesso al PTT e al WinKeyer: a ogni cambio di banda e prima di ogni trasmissione.</summary>
    void ApplyPttTimes()
    {
        var t = PttTimes;
        if (_ptt is { } p && !p.IsOn) { p.LeadMs = t.Lead; p.TailMs = t.Tail; }
        if (_cw is WinkeyerKeyer wk && _wkTimes != t) { _wkTimes = t; wk.SetPttTiming(t.Lead, t.Tail); }
    }
}
