// YA-CONTEST — GPL-3.0-or-later
// La stazione banda per banda (BandSetup): quale transverter è in uso adesso, banda vera all'amplificatore, tempi del PTT della banda.
using YaContest.Core.Model;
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
        var w = _bandWant;
        if (w.Band is { Length: > 0 } && Environment.TickCount64 < w.Until && Math.Abs(w.IfKHz - ifKHz) < 1) _s.BandNow = w.Band;
        else if (BandSetup.Resolve(rows, ifKHz, _s.BandNow, _w.Session?.Def.Bands) is { } b) _s.BandNow = b;
    }

    /// <summary>Il programma va su una frequenza vera: da qui vale la riga della sua banda. Falso = la radio non ci può andare, e lo si è detto.</summary>
    bool BandGo(double rfKHz, bool cat)
    {
        if (_s.BandRows is not { } rows || Band.FromKHz(rfKHz)?.Name is not { } band) return true;
        var row = BandSetup.Row(rows, band);
        if (cat && BandSetup.Problem(row, rfKHz) is { } why) { _w.Toast("Frequenza non cambiata: " + why + BandTableHint); return false; }
        bool other = band != _s.BandNow;
        _s.BandNow = band;
        _bandWant = (row?.ToIf(rfKHz) ?? rfKHz, band, Environment.TickCount64 + 3000);
        if (other && row is { MaxW: > 0 }) _w.Toast($"{AmpBandPolicy.Label(band)}: al massimo {row.MaxW:0.##} W dalla radio (il programma non regola la potenza)");
        return true;
    }

    const string BandTableHint = ". Correggi la riga in Impostazioni › Radio, keyer e audio › Tabella per banda";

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
