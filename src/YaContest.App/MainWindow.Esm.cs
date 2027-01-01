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
        ShowEsm();
    }

    public void ToggleEsm()
    {
        _s.EnterMode = EsmOn ? "ct" : "esm"; _s.Save();
        Toast(EsmOn ? "ESM acceso: Invio manda i messaggi e registra" : "ESM spento: Invio registra il QSO quando lo scambio è completo");
        ShowEsm();
    }

    EsmState EsmNow(bool dupe) => new(_run, (_call.Text ?? "").Trim(), dupe, ExchangeComplete(), ExchangeTyped(), _esmCall, _exch.Any(t => t.IsFocused));

    /// <summary>Almeno un campo ricevuto, RST a parte, scritto o confermato dall'operatore.</summary>
    bool ExchangeTyped()
    {
        if (_session == null) return false;
        var f = _session.Engine.FieldsFor(_call.Text ?? "", _exch.Select(t => t.Text ?? "").ToArray());
        bool any = false;
        for (int i = 0; i < f.Count && i < _exch.Count; i++)
        {
            if (f[i].Kind == "rst") continue;
            any = true;
            if (!string.IsNullOrWhiteSpace(_exch[i].Text) && !IsProposed(_exch[i])) return true;
        }
        return !any && _exch.Any(t => t.IsFocused);   // contest col solo rapporto: basta essere passati allo scambio
    }

    /// <summary>Pulsante acceso o spento e bordo sui tasti F che partono col prossimo Invio.</summary>
    void ShowEsm()
    {
        _esmBtn.Classes.Set("lit", EsmOn);
        bool active = EsmOn && _session is { Def.IsStationLog: false };
        if ((_call.Text ?? "").Trim().Length == 0) _esmCall = "";
        var step = active ? EsmFlow.Next(EsmNow(_lastEv?.IsDupe == true)) : EsmStep.Nothing;
        for (int i = 0; i < _fk.Length; i++) _fk[i]?.Classes.Set("next", step.Keys.Contains(i + 1));
    }

    /// <summary>Invio con ESM acceso.</summary>
    void EsmEnter(bool force)
    {
        var call = (_call.Text ?? "").Trim();
        bool dupe = call.Length >= 3 && _session != null && _session.Engine.Evaluate(Candidate(), _session.Log).IsDupe;
        var step = EsmFlow.Next(EsmNow(dupe));
        if (step.Keys.Length == 0) return;
        if (!step.Log)
        {
            if (step.Keys.Length == 1) SendKey(step.Keys[0]); else SendKeys(step.Keys);
            if (call.Length > 0 && step.ToExchange) { _esmCall = call; FocusNext(_call); }
            ShowEsm();
            return;
        }
        if (!ExchangeValidOrWarn(force, () => OnEnter(force))) return;
        if (_run) FinishRunQso(step.Keys);
        else WithSerial(() => { SendBeforeLog(step.Keys); LogNow(); });
        ShowEsm();
    }

    /// <summary>Più tasti in un messaggio solo (in fonia uno dopo l'altro col PTT chiuso).</summary>
    void SendKeys(params int[] keys)
    {
        if (keys.Length == 1) { SendKey(keys[0]); return; }
        StopCqLoop();
        if (MacroGroup() == "SSB") Services?.PlayVoice(keys, Expand("!"));
        else SendMacro(string.Join(" ", keys.Select(Macro)));
    }

    /// <summary>Saluto prima di registrare: in fonia, senza un file WAV, lo si dice a voce e non serve l'avviso.</summary>
    void SendBeforeLog(params int[] keys)
    {
        if (_session?.ReadOnly == true) return;   // il QSO non si registra: non si trasmette il TU (lo dice LogNow)
        if (MacroGroup() == "SSB") keys = keys.Where(k => _s.Voice.GetValueOrDefault($"F{k}") is { } v && (v.WavPath.Length > 0 || v.Composed)).ToArray();
        if (keys.Length > 0) SendKeys(keys); else StopCqLoop();
    }

    /// <summary>
    /// Tasto con {LOG}: manda il messaggio e registra il QSO. Senza nominativo manda e basta; con lo scambio incompleto o
    /// sbagliato non manda niente e lo dice, così il corrispondente non sente un «TU» per un QSO che non è nel log.
    /// </summary>
    void SendAndLog(int key)
    {
        if ((_call.Text ?? "").Trim().Length < 3 || _session == null) { SendKey(key); return; }
        if (!ExchangeComplete())
        {
            _info2.Text = "⚠ " + YaContest.Core.Lang.T("scambio incompleto: messaggio non mandato e QSO non registrato");
            _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
            FocusNext(_call); return;
        }
        if (!ExchangeValidOrWarn(false, () => SendAndLog(key))) return;
        if (_run && key == 3) FinishRunQso(key); else WithSerial(() => { SendBeforeLog(key); LogNow(); });
        ShowEsm();
    }

    string KeyText(int k) => MacroGroup() == "SSB" ? _s.Voice.GetValueOrDefault($"F{k}")?.Text ?? "" : Macro(k);
}
