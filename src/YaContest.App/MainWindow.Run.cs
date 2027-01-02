// YA-CONTEST — GPL-3.0-or-later
// RUN e S&P automatici: F1 mette in RUN e ricorda la frequenza di CQ, girare il VFO porta in S&P, Ctrl+Q (o il segno «CQ»
// nella band map) riporta al CQ. Qui anche l'avviso prima di abbandonare un QSO completo e non registrato.
using Avalonia.Controls;
using Avalonia.Threading;
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    readonly CqMemory _cq = new();
    readonly LeaveGuard _leave = new();
    string _cqContest = "";
    DateTime _cqBackUtc;
    bool _esmRun = true;     // RUN o S&P dell'ultimo bordo disegnato sui tasti F

    /// <summary>Le frequenze di CQ valgono per il contest aperto.</summary>
    CqMemory Cq
    {
        get
        {
            var id = _session?.Def.Id ?? "";
            if (id != _cqContest) { _cqContest = id; _cq.Clear(); }
            return _cq;
        }
    }

    /// <summary>Solo nei contest in HF: in VHF e nel log di stazione RUN e S&amp;P si cambiano a mano.</summary>
    bool AutoRunOn => _s.AutoRunSp && _freqKHz < 30000 && _session is not { Def.IsStationLog: true };

    /// <summary>CQ della banda, per il segno nella band map (null = niente segno).</summary>
    public CqPlace? CqMark(string? band) => _freqKHz < 30000 ? Cq.On(band) : null;

    /// <summary>F1 premuto: da qui si chiama.</summary>
    void NoteCq()
    {
        Cq.Note(CurrentBand, TxKHz, _freqKHz, _mode);
        if (!_run && AutoRunOn) { _run = true; RefreshRadio(); }
        _spots.RigMoved();
    }

    /// <summary>RUN ↔ S&amp;P a mano: finché non si preme F1 girare il VFO non cambia più niente.</summary>
    void ToggleRun()
    {
        _run = !_run; Cq.Leave();
        if (!_run) StopCqLoop();
        RefreshRadio();
    }

    /// <summary>La radio si è spostata: fuori dalla frequenza di CQ il CQ automatico si ferma e si passa in S&amp;P. Mai in trasmissione.</summary>
    void CheckCqMove()
    {
        if (PaperOn) return;
        bool loop = CqMoved();
        if (loop) StopCqLoop();
        // appena tornati al CQ può arrivare ancora una lettura della frequenza di prima
        if (_run && AutoRunOn && Services?.Transmitting != true && DateTime.UtcNow - _cqBackUtc > TimeSpan.FromSeconds(1.5)
            && Cq.Left(TxKHz, _freqKHz, _mode, Services?.If12Active == true))
        {
            var khz = Cq.Active!.TxKHz;
            _run = false; Cq.Leave(); StopCqLoop();
            Toast(System.FormattableString.Invariant($"S&P: Ctrl+Q torna al CQ su {khz:0.0} kHz"));
        }
        else if (loop) Toast("Frequenza cambiata: CQ automatico fermato");
        if (_esmRun != _run) { _esmRun = _run; ShowEsm(); }
    }

    // ------------------------------------------------------------------ S&P: il nominativo di una stazione che non si sente più
    readonly EntryPlace _place = new();
    bool _placeTimer;

    /// <summary>
    /// In S&amp;P la radio si è spostata da una stazione mai chiamata: il campo si svuota e il nominativo resta come segno nella band map.
    /// Mai in RUN, in trasmissione, in split, o con lo scambio già scritto.
    /// </summary>
    void CheckStationMove()
    {
        if (PaperOn || !_s.ClearOnQsy || _run || _txWait || _freqKHz >= 30000 || _qtc.Active || _session is null or { Def.IsStationLog: true }) return;
        if (Services?.SplitTxKHz != null || Services?.Transmitting == true) return;
        if (!_place.Left(_freqKHz, CurrentBand, _mode, Services?.If12Active == true) || ExchangeTyped()) return;
        if (_place.Wait(DateTime.UtcNow) is var wait && wait > TimeSpan.Zero)
        {
            if (_placeTimer) return;
            _placeTimer = true;
            DispatcherTimer.RunOnce(() => { _placeTimer = false; CheckStationMove(); }, wait + TimeSpan.FromMilliseconds(50));
            return;
        }
        var call = _place.Call; var khz = _place.KHz;
        if (!call.Any(char.IsLetter)) return;   // una frequenza da confermare con Invio
        if (_exch.Any(t => t.IsFocused)) _call.Focus();
        ClearForNewStation(); _call.Text = "";
        if (YaContest.Core.Data.LocatorDatabase.LooksLikeCall(call) && Services?.MarkLeft(call, khz, _place.Mode) == true)
            Toast(System.FormattableString.Invariant($"{call} non chiamata: tolta dal campo, resta nella band map su {khz:0.0} kHz"));
    }

    /// <summary>Ogni secondo: chi trasmette col pedale, col microfono o col tasto sta chiamando la stazione nel campo (se la radio lo dice).</summary>
    void NoteManualTx()
    {
        if (Services is { Transmitting: true, Tuning: false } && HasCall) _place.Sent(EntryCall);
    }

    /// <summary>Ctrl+Q o clic sul segno «CQ»: frequenza e modo del CQ di questa banda (o dell'ultimo), in RUN.</summary>
    public void GoToCq()
    {
        if (PaperBlocks() || Services?.QsyBlockedByTx() == true) return;
        if (Cq.Return(CurrentBand) is not { } p) { Toast("Nessuna frequenza di CQ: la memorizza F1"); return; }
        if (Services?.FreqPossible(p.TxKHz) == false || !MayLeaveQso("CQ")) return;
        ClearForNewStation(); _call.Text = "";
        // split ancora quello del CQ: si torna ad ascoltare dov'era l'ascolto; un altro split (pile-up in S&P) si spegne
        bool split = Services?.SplitTxKHz is { } tx && !CqMove.Moved(p.TxKHz, tx, p.Mode);
        if (!split && Services?.SplitTxKHz != null) Services.SplitOff();
        Cq.Back(p); _cqBackUtc = DateTime.UtcNow;
        Services?.SetFrequency(split ? p.RxKHz : p.TxKHz);
        ApplyMode(p.Mode);
        _run = true; RefreshRadio();
        DispatcherTimer.RunOnce(RefreshRadio, TimeSpan.FromSeconds(2));
        _call.Focus();
    }

    /// <summary>
    /// Prima di lasciare la stazione nei campi per <paramref name="target"/>: vero se si può. Con un QSO completo (scambio scritto o
    /// confermato, non solo proposto) e non registrato il primo clic avvisa soltanto.
    /// </summary>
    public bool MayLeaveQso(string target)
    {
        if (_leave.MayGo(ExchangeComplete() && ExchangeTyped(), target, DateTime.UtcNow)) return true;
        _info2.Text = $"⚠ QSO con {EntryCall} completo ma non registrato: registralo, o ripeti il comando per abbandonarlo";
        _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
        return false;
    }
}
