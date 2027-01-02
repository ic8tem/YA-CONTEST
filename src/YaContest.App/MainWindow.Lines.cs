// YA-CONTEST — GPL-3.0-or-later
// SO2R: due righe d'inserimento. I campi della finestra che parlano del QSO in corso (_call, _run, _freqKHz…) sono sempre quelli della riga col
// fuoco; l'altra sta in EntrySlot e al cambio si scambiano. Con SO2R spento _other è null e qui non succede niente.
// Un campo nuovo della finestra va messo fra quelli di riga (qui) o fra quelli comuni (EntrySlotTests): la prova non passa finché non si sceglie.
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed partial class MainWindow
{
    /// <summary>La riga senza fuoco, com'era quando l'ha perso. Gli stessi valori di partenza della prima.</summary>
    sealed class EntrySlot
    {
        // radio e modo di lavoro
        public bool Run = true; public double FreqKHz = 14025.0; public Mode Mode = Mode.CW; public string LastBand = "20";
        public CqMemory Cq = new(); public LeaveGuard Leave = new(); public EntryPlace Place = new(); public CallStack Stack = new();
        public string CqContest = ""; public DateTime CqBackUtc; public bool PlaceTimer, CqLoop; public double CqKHz;
        // caselle e scritte
        public TextBox Call = NewCallBox(), SentRst = NewSentRstBox();
        public StackPanel ExchPanel = new() { Orientation = Orientation.Horizontal, Spacing = 8 }, SentInfo = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
        public List<TextBox> Exch = new();
        public TextBlock Info1 = Ui.Text("", 12, true), Info2 = Ui.Text("", 12, false, "YaNew"), Info3 = Ui.Text("", 12, false), InfoDec = Ui.Text("", 12, true, "YaNew"), LineInfo = NewLineInfo();
        public WrapPanel WaitBar = new() { IsVisible = false };
        public string SentInfoKey = "", Info1Base = "", Info2Base = "", Info2Res = "YaNew", Info2Shown = "";
        // il QSO in corso
        public Evaluation? LastEv; public string PendingNote = "", EsmCall = "", WarnedSig = "", LocConfirmedSig = "", DoubtCall = "", DoubtMsg = "", DecCall = ""; public bool DecUnsure;
        public Dictionary<TextBox, string> ExchFor = new(), AutoZone = new();
        public (string Sig, string Msg) Uncertain = ("", ""), LineDoubt = ("", "");
        public LineReading? Reading; public string ReadingKey = "", LineSeen = "", LineToast = "", LineCall = "";
        public (TextBox Rst, TextBox From, int Caret)? RstBack;
        public UnfinishedQso? Taken; public CancellationTokenSource? QrzCts;
        public int ResNr; public string ResBand = ""; public ContestSession? ResSession; public SerialWait? SerialWait; public KeptAction MainWait = new();
        public bool TxWait; public string TxWaitCall = ""; public (ContestSession? Session, long Id) LastLogged;
    }

    static TextBox NewCallBox() => new() { FontFamily = Ui.Mono, FontSize = 22, FontWeight = FontWeight.Bold, Width = CallWidth, Height = 38, Watermark = "Nominativo" };
    static TextBox NewSentRstBox() => new() { Width = 64, Height = 38, FontSize = 20, Tag = "rsttx", IsTabStop = false };
    static TextBlock NewLineInfo() => new() { IsVisible = false, FontFamily = Ui.Mono, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis };

    EntrySlot? _other;
    int _line = 1;          // radio della riga nei campi: quella col fuoco, o quella visitata da InLine
    bool _visiting;

    /// <summary>Gli eventi della casella del nominativo, legati alla riga che la possiede adesso.</summary>
    void HookLine()
    {
        int line = _line;
        _call.TextChanged += (_, _) => InLine(line, () => { if (!LineSeen()) OnCallChanged(); ShowEsm(); });
        _call.GotFocus += (_, _) => { if (Reach(line)) InLine(line, ShowEsm); };
        _call.LostFocus += (_, _) => InLine(line, () => { CheckCall(); Services?.Lookup(CallText); });
    }

    void SwapLine()
    {
        if (_other is not { } o) return;
        _line = YaContest.Core.So2r.So2rFocus.Other(_line);
        (_run, o.Run) = (o.Run, _run); (_freqKHz, o.FreqKHz) = (o.FreqKHz, _freqKHz); (_mode, o.Mode) = (o.Mode, _mode); (_lastBand, o.LastBand) = (o.LastBand, _lastBand);
        (_cq, o.Cq) = (o.Cq, _cq); (_leave, o.Leave) = (o.Leave, _leave); (_place, o.Place) = (o.Place, _place); (Stack, o.Stack) = (o.Stack, Stack);
        (_cqContest, o.CqContest) = (o.CqContest, _cqContest); (_cqBackUtc, o.CqBackUtc) = (o.CqBackUtc, _cqBackUtc); (_placeTimer, o.PlaceTimer) = (o.PlaceTimer, _placeTimer);
        (_cqLoop, o.CqLoop) = (o.CqLoop, _cqLoop); (_cqKHz, o.CqKHz) = (o.CqKHz, _cqKHz);
        (_call, o.Call) = (o.Call, _call); (_sentRstBox, o.SentRst) = (o.SentRst, _sentRstBox); (_exchPanel, o.ExchPanel) = (o.ExchPanel, _exchPanel);
        (_sentInfo, o.SentInfo) = (o.SentInfo, _sentInfo); (_exch, o.Exch) = (o.Exch, _exch);
        (_info1, o.Info1) = (o.Info1, _info1); (_info2, o.Info2) = (o.Info2, _info2); (_info3, o.Info3) = (o.Info3, _info3); (_infoDec, o.InfoDec) = (o.InfoDec, _infoDec);
        (_lineInfo, o.LineInfo) = (o.LineInfo, _lineInfo); (_waitBar, o.WaitBar) = (o.WaitBar, _waitBar);
        (_sentInfoKey, o.SentInfoKey) = (o.SentInfoKey, _sentInfoKey); (_info1Base, o.Info1Base) = (o.Info1Base, _info1Base); (_info2Base, o.Info2Base) = (o.Info2Base, _info2Base);
        (_info2Res, o.Info2Res) = (o.Info2Res, _info2Res); (_info2Shown, o.Info2Shown) = (o.Info2Shown, _info2Shown);
        (_lastEv, o.LastEv) = (o.LastEv, _lastEv); (_pendingNote, o.PendingNote) = (o.PendingNote, _pendingNote); (_esmCall, o.EsmCall) = (o.EsmCall, _esmCall);
        (_warnedSig, o.WarnedSig) = (o.WarnedSig, _warnedSig); (_locConfirmedSig, o.LocConfirmedSig) = (o.LocConfirmedSig, _locConfirmedSig);
        (_doubtCall, o.DoubtCall) = (o.DoubtCall, _doubtCall); (_doubtMsg, o.DoubtMsg) = (o.DoubtMsg, _doubtMsg);
        (_decCall, o.DecCall) = (o.DecCall, _decCall); (_decUnsure, o.DecUnsure) = (o.DecUnsure, _decUnsure);
        (_exchFor, o.ExchFor) = (o.ExchFor, _exchFor); (_autoZone, o.AutoZone) = (o.AutoZone, _autoZone);
        (_uncertain, o.Uncertain) = (o.Uncertain, _uncertain); (_lineDoubt, o.LineDoubt) = (o.LineDoubt, _lineDoubt);
        (_reading, o.Reading) = (o.Reading, _reading); (_readingKey, o.ReadingKey) = (o.ReadingKey, _readingKey);
        (_lineSeen, o.LineSeen) = (o.LineSeen, _lineSeen); (_lineToast, o.LineToast) = (o.LineToast, _lineToast); (_lineCall, o.LineCall) = (o.LineCall, _lineCall);
        (_rstBack, o.RstBack) = (o.RstBack, _rstBack); (_taken, o.Taken) = (o.Taken, _taken); (_qrzCts, o.QrzCts) = (o.QrzCts, _qrzCts);
        (_resNr, o.ResNr) = (o.ResNr, _resNr); (_resBand, o.ResBand) = (o.ResBand, _resBand); (_resSession, o.ResSession) = (o.ResSession, _resSession);
        (_serialWait, o.SerialWait) = (o.SerialWait, _serialWait); (_mainWait, o.MainWait) = (o.MainWait, _mainWait);
        (_txWait, o.TxWait) = (o.TxWait, _txWait); (_txWaitCall, o.TxWaitCall) = (o.TxWaitCall, _txWaitCall); (_lastLogged, o.LastLogged) = (o.LastLogged, _lastLogged);
    }

    /// <summary>
    /// Esegue <paramref name="a"/> per la riga di quella radio, anche se il fuoco è sull'altra: risposte che arrivano dopo (messaggio partito, numero dal
    /// master, evento di una casella). Il cursore resta dov'era. Con una riga sola, o già su quella, è una chiamata normale. Solo thread dell'interfaccia.
    /// </summary>
    void InLine(int radio, Action a)
    {
        if (_other == null || radio == _line) { a(); return; }
        var (was, cursor) = (_visiting, FocusManager?.GetFocusedElement() as Control);
        if (!was) _shown = new(_freqKHz, _mode, CurrentBand);
        _visiting = true; SwapLine();
        try { a(); }
        finally
        {
            SwapLine(); if (!was) _shown = null;
            if (!was && cursor is { IsFocused: false }) cursor.Focus();
            _visiting = was;
        }
    }
}
