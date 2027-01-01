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

    /// <summary>Ctrl+Q o clic sul segno «CQ»: frequenza e modo del CQ di questa banda (o dell'ultimo), in RUN.</summary>
    public void GoToCq()
    {
        if (Services?.QsyBlockedByTx() == true) return;
        if (Cq.Return(CurrentBand) is not { } p) { Toast("Nessuna frequenza di CQ: la memorizza F1"); return; }
        if (!MayLeaveQso("CQ")) return;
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
