// YA-CONTEST — GPL-3.0-or-later
// ESM, «Enter Sends Message»: Invio manda il messaggio giusto per il punto del QSO e alla fine registra. Si accende e si
// spegne col pulsante ESM accanto a RUN; il tasto F che partirebbe col prossimo Invio è bordato.
// Qui anche la parola {LOG} delle macro (CW, RTTY e messaggi vocali).
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    readonly Button _esmBtn = new() { Classes = { "esm" }, Content = "ESM" };
    string _esmCall = "";        // a chi si è già mandato qualcosa in questo QSO

    bool EsmOn => _s.EnterMode != "ct";

    void InitEsm()
    {
        _esmBtn.Click += (_, _) => { ToggleEsm(); _call.Focus(); };
        ToolTip.SetTip(_esmBtn, "ESM: Invio manda il messaggio giusto per il punto del QSO e alla fine registra. Spento: Invio registra soltanto");
        _call.GotFocus += (_, _) => ShowEsm();
        _call.LostFocus += (_, _) => CheckCall();
        ShowEsm();
    }

    public void ToggleEsm()
    {
        _s.EnterMode = EsmOn ? "ct" : "esm"; _s.Save();
        Toast(EsmOn ? "ESM acceso: Invio manda i messaggi e registra" : "ESM spento: Invio registra il QSO quando lo scambio è completo");
        ShowEsm();
    }

    /// <summary>In RUN, se manca un pezzo solo dello scambio, si chiede quello: LOC? o NR? (messaggio vuoto = AGN come prima).</summary>
    string MissingPiece()
    {
        if (!_run || _session == null || EntryCall.Length < 3) return "";
        var m = IncompleteQso.Piece(_session.Engine, EntryCall, ExchNow(), CurrentBand);
        return m == "loc" && MacroGroup() != "SSB" && string.IsNullOrWhiteSpace(Macro(EsmFlow.LocKey)) ? "" : m;
    }

    int NrKey => EsmFlow.NrKeyOf(k => MacroGroup() == "SSB" ? _s.VoiceFor(Vk(k))?.Label + " " + KeyText(k) : Macro(k), MacroGroup() == "SSB");

    EsmState EsmNow(bool dupe, bool force = false)
    {
        var st = EsmBase(dupe, force);
        var m = _s.EsmAskMissing ? MissingPiece() : "";
        return m.Length == 0 ? st : st with { Missing = m, NrKey = NrKey, Complete = st.Complete && (force || m != "loc") };   // locatore a metà: non è completo
    }

    EsmState EsmBase(bool dupe, bool force) => new(_run, CallText.Trim(), dupe, ExchangeComplete(), ExchangeTyped(), _esmCall,
        _exch.Any(t => t.IsFocused) || _sentRstBox.IsFocused || LineTyped || _warnedSig.Length > 0 && _warnedSig == WarnSig(), force, _s.WorkDupes, MacroActions.KeyWith("B4", 7, k => MacroGroup() == "SSB" ? _s.VoiceFor(Vk(k))?.Label + " " + KeyText(k) : Macro(k)));   // «Invio di nuovo per registrare» vale anche se l'avviso ha portato il cursore sul nominativo

    // ------------------------------------------------------------------ di chi è lo scambio nei campi
    /// <summary>Nominativo per cui l'operatore ha scritto (o confermato) ogni campo.</summary>
    readonly Dictionary<TextBox, string> _exchFor = new();

    bool IsStale(TextBox t, string call) => !string.IsNullOrWhiteSpace(t.Text) && _exchFor.TryGetValue(t, out var c) && c.Length > 0 && !EntryLine.SameStation(c, call);

    /// <summary>Un'altra stazione al posto di quella nei campi: scambio, rapporto e nota di prima non valgono. Il progressivo prenotato resta.</summary>
    void ClearForNewStation()
    {
        foreach (var t in _exch) t.Text = "";
        _autoZone.Clear(); _exchFor.Clear();
        _esmCall = ""; _pendingNote = ""; _warnedSig = ""; _lineCall = _lineSeen = ""; _taken = null;
        _sentRstBox.Text = SentRstDefault;
        PrefillRst();
    }

    /// <summary>Toglie quello che era stato scritto per un'altra stazione; vero se c'era qualcosa.</summary>
    bool ClearStale(string call)
    {
        var old = _exch.Where(t => IsStale(t, call)).ToList();
        if (old.Count == 0) return false;
        foreach (var t in old) { t.Text = ""; _exchFor.Remove(t); }
        _pendingNote = ""; _sentRstBox.Text = SentRstDefault;
        PrefillRst();
        return true;
    }

    // ------------------------------------------------------------------ scambio incompleto
    /// <summary>Primo campo obbligatorio vuoto, o -1.</summary>
    int MissingField() => _session == null ? -1 : EntryLine.FirstMissing(_session.Engine.FieldsFor(CallText, ExchNow()), ExchNow());

    /// <summary>Vero se lo scambio è completo; altrimenti dice quale campo manca e ci porta il cursore (campo nominativo vuoto: niente).</summary>
    bool CompleteOrWarn()
    {
        if (ExchangeComplete()) return true;
        var call = CallText.Trim();
        if (_session == null || call.Length == 0) return false;
        int i = call.Length < 3 ? -1 : MissingField();
        if (i >= 0 && _call.IsFocused) FocusNext(_call);   // come con Spazio: in fonia si prenota il numero
        var f = i < 0 ? null : _session.Engine.FieldsFor(call, _exch.Select(t => t.Text ?? "").ToArray())[i];
        _info2.Text = f == null ? "⚠ nominativo incompleto: QSO non registrato" : $"⚠ manca {(f.Label.Length > 0 ? f.Label : f.Id)}: QSO non registrato";
        _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
        FocusToFix(i < 0 ? _call : _exch[i]);
        return false;
    }

    /// <summary>
    /// Ctrl+Invio con un nominativo e lo scambio incompleto: secondo le impostazioni si salva (il numero è usato) o si spiega e si
    /// chiede. Non si trasmette niente: il corrispondente non c'è più. Falso se lo scambio è completo o il nominativo manca.
    /// </summary>
    bool IncompleteHandled()
    {
        if (_session is not { Def.IsStationLog: false } s || EntryCall.Length < 3) return false;
        var missing = IncompleteQso.Missing(s.Engine, Candidate());
        if (missing.Count == 0) return false;
        if (Refused()) return true;
        var call = EntryCall;
        void Save() => WithSerial(() => { if (PaperHold()) return; LogNow(); Toast($"{call} nel log, da completare: manca {string.Join(", ", missing)}"); }, logs: true);
        if (_s.IncompleteQso == "save") { Save(); return true; }
        bool serial = s.Engine.SentExchangeParts(1, _mode).Any(p => p.Kind == "serial");
        var d = new IncompleteQsoDialog(call, missing, serial, Services?.SharedSerials == true && !HasReservation(CurrentBand) ? null : NextNr(CurrentBand));
        _ = d.ShowDialog(this).ContinueWith(_ => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            if (_session == s && EntryCall == call)
            {
                if (d.Save == true) Save();
                else if (d.Save == false) { ClearForNewStation(); _call.Text = ""; }   // il progressivo già preso resta per il prossimo
            }
            _call.Focus();
        }));
        return true;
    }

    /// <summary>Stile CT, tasto +: TU e registra.</summary>
    void PlusKey()
    {
        if (PaperOn) { OnEnter(); return; }   // niente «TU»
        if (LineFirst(PlusKey)) return;
        if (CompleteOrWarn() && ExchangeValidOrWarn(false, PlusKey)) FinishRunQso(false);
    }

    /// <summary>Almeno un campo ricevuto, RST a parte, scritto o confermato dall'operatore.</summary>
    bool ExchangeTyped()
    {
        if (_session == null) return false;
        var f = _session.Engine.FieldsFor(CallText, _exch.Select(t => t.Text ?? "").ToArray());
        if (Line()?.HasExchange == true) return true;
        bool any = false;
        for (int i = 0; i < f.Count && i < _exch.Count; i++)
        {
            if (f[i].Kind == "rst") continue;
            any = true;
            if (!string.IsNullOrWhiteSpace(_exch[i].Text) && !IsProposed(_exch[i]) && !IsStale(_exch[i], CallText)) return true;
        }
        return !any && _exch.Any(t => t.IsFocused);   // contest col solo rapporto: basta essere passati allo scambio
    }

    /// <summary>Pulsante acceso o spento e bordo sui tasti F che partono col prossimo Invio.</summary>
    void ShowEsm()
    {
        _esmBtn.Classes.Set("lit", EsmOn);
        bool active = EsmOn && !PaperOn && _session is { Def.IsStationLog: false };
        if (CallText.Trim().Length == 0) _esmCall = "";
        var step = active ? EsmFlow.Next(EsmNow(_lastEv?.IsDupe == true)) : EsmStep.Nothing;
        for (int i = 0; i < _fk.Length; i++) _fk[i]?.Classes.Set("next", step.Keys.Contains(i + 1));
    }

    /// <summary>Invio con ESM acceso.</summary>
    /// <param name="confirmed">Ripetuto dopo la conferma del locatore: il cursore può non essere ancora tornato nello scambio.</param>
    void EsmEnter(bool force, bool confirmed = false)
    {
        var call = CallText.Trim();
        // un'altra stazione scritta sopra quella di prima: lo scambio di prima non è il suo (Ctrl+Invio registra quello che c'è)
        if (!force && call.Length > 0 && ClearStale(call)) OnCallChanged();
        bool dupe = call.Length >= 3 && _session != null && _session.Engine.Evaluate(Candidate(), _session.Log).IsDupe;
        var st = EsmNow(dupe, force);
        var step = EsmFlow.Next(confirmed ? st with { InExchange = true } : st);
        if (step.Keys.Length == 0) return;
        if (!step.Log)
        {
            if (st.Missing.Length > 0 && MacroGroup() == "SSB" && step.Keys[0] is var ask && (ask == EsmFlow.LocKey || ask == st.NrKey) && Services?.HasVoice(Vk(ask), call) != true)
            {   // in fonia senza il file non si trasmette silenzio
                Toast($"Manca {(ask == EsmFlow.LocKey ? "il locatore" : "il numero")}: chiedilo a voce. Con un file WAV su «{(ask == EsmFlow.LocKey ? "LOC?" : "NR?")}» (Messaggi) lo chiede il programma");
                return;
            }
            if (step.Keys.Length == 1) SendKey(step.Keys[0]); else SendKeys(step.Keys);
            if (step.Keys[0] is 4 or 5) _esmCall = call;
            if (step.ToExchange) FocusNext(_call); else if (_s.FreeEntry && _call.IsFocused) StayInLine();
            ShowEsm();
            return;
        }
        if (!ExchangeValidOrWarn(force, () => EsmEnter(force, true))) return;
        if (_run) FinishRunQso(force, step.Keys);
        else WithSerial(() => SendThenLog(() => SendBeforeLog(step.Keys), force), logs: true);
        ShowEsm();
    }

    /// <summary>Più tasti in un messaggio solo (in fonia uno dopo l'altro col PTT chiuso).</summary>
    TxAttempt? SendKeys(params int[] keys)
    {
        if (keys.Length == 1) return SendKey(keys[0]);
        StopCqLoop();
        return MacroGroup() == "SSB" ? SendVoice(keys.Select(Vk).ToArray()) : SendMacro(string.Join(" ", keys.Select(Macro)));
    }

    /// <summary>Saluto prima di registrare: in fonia, senza un file WAV, lo si dice a voce e non serve l'avviso.</summary>
    /// <returns>Il messaggio partito; null se non c'è niente da trasmettere.</returns>
    TxAttempt? SendBeforeLog(params int[] keys)
    {
        if (_session?.ReadOnly == true) return null;   // il QSO non si registra: non si trasmette il TU (lo dice LogNow)
        if (MacroGroup() == "SSB") keys = keys.Where(k => Services?.HasVoice(Vk(k), EntryCall) == true).ToArray();
        if (keys.Length > 0) return SendKeys(keys);
        StopCqLoop(); return null;
    }

    /// <summary>
    /// Tasto con {LOG}: manda il messaggio e registra il QSO. Senza nominativo manda e basta; con lo scambio incompleto o
    /// sbagliato non manda niente e lo dice, così il corrispondente non sente un «TU» per un QSO che non è nel log.
    /// </summary>
    void SendAndLog(int key)
    {
        if (LineFirst(() => SendAndLog(key))) return;
        if (CallText.Trim().Length < 3 || _session == null) { SendKey(key); return; }
        if (!ExchangeComplete())
        {
            _info2.Text = "⚠ " + YaContest.Core.Lang.T("scambio incompleto: messaggio non mandato e QSO non registrato");
            _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
            FocusNext(_call); return;
        }
        if (!ExchangeValidOrWarn(false, () => SendAndLog(key))) return;
        if (_run && key == 3) FinishRunQso(false, key); else WithSerial(() => SendThenLog(() => SendBeforeLog(key)), logs: true);
        ShowEsm();
    }

    string KeyText(int k) => MacroGroup() == "SSB" ? _s.VoiceFor(Vk(k))?.Text ?? "" : Macro(k);

    // ------------------------------------------------------------------ serie di RUN e serie S&P
    string Macro(int k) => _s.MacroFor(MacroGroup(), k, _run);
    /// <summary>Tasto vocale della serie in uso.</summary>
    int Vk(int k) => _s.VoiceKey(k, _run);

    /// <summary>Testo (o etichetta) del tasto nella sua versione S&amp;P; "" se in S&amp;P parte un messaggio di RUN.</summary>
    string SpText(int k) => MacroGroup() != "SSB" ? _s.Pick(MacroGroup(), k, false) is { IsSp: true } p ? p.Text : ""
        : _s.VoiceKey(k, false) is var vk && vk != k && _s.VoiceFor(vk) is { } v ? (v.Label + " " + v.Text + " " + v.WavPath).Trim() : "";

    /// <summary>Pulsanti F con la serie in uso; in corsivo quelli che in S&amp;P hanno un messaggio loro.</summary>
    void ShowFKeys()
    {
        for (int k = 1; k <= 12; k++)
        {
            bool sp = !_run && !string.IsNullOrWhiteSpace(SpText(k));
            var label = MacroGroup() != "SSB" ? Macro(k) : _s.VoiceFor(Vk(k))?.Label is { Length: > 0 } l ? l : _s.VoiceFor(k)?.Label;
            _fk[k - 1].Content = $"F{k} {Short(label)}";
            _fk[k - 1].FontStyle = sp ? FontStyle.Italic : FontStyle.Normal;
            var from = SourceOf(k, _run);
            ToolTip.SetTip(_fk[k - 1], from != MessageSource.General ? $"Messaggio {_s.SourceName(from)}{(sp ? ", per S&P" : "")}. Tasto destro: modifica" : sp ? "Messaggio di S&P. Tasto destro: modifica o togli la versione S&P" : "Tasto destro: modifica la macro");
        }
    }
}
