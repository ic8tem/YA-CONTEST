// YA-CONTEST — GPL-3.0-or-later
// Comportamenti per l'operatore: tasti globali (annulla, aiuto, QTC), testo digitato dopo un clic sul log,
// controllo dello scambio prima di registrare, zone precompilate da cty.dat, numeri tagliati in CW, messaggi a tempo.
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.App;

public sealed partial class MainWindow
{
    // ------------------------------------------------------------------ tasti validi ovunque nella finestra
    /// <summary>
    /// Tasti che non dipendono dal campo col fuoco: Ctrl+Maiusc+Z, tasti stile QARTest (Ctrl/Alt+F1, F2…), Ctrl+Z (QTC). Poi, se il fuoco è sul log,
    /// sulle schede o sulla mappa, le lettere e l'Invio tornano al campo nominativo invece di perdersi.
    /// </summary>
    bool GlobalKey(KeyEventArgs e)
    {
        if (e.Key == Key.Z && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) { UndoLast(); return true; }
        if (_vhfAlerts.HandleKey(e)) return true;   // avvisi del modulo VHF: Alt+O, Alt+P, Alt+X
        if (CodeKey(e)) return true;                // «NL» dal Labrador: Alt+1, Alt+2, solo con la domanda a video
        // tasti come QARTest (le macro restano su F1–F12 senza modificatori)
        if (e.Key == Key.H && e.KeyModifiers == KeyModifiers.Alt) { _ = new HelpDialog().ShowDialog(this); return true; }
        if (e.Key is Key.F1 or Key.F2 && e.KeyModifiers == KeyModifiers.Control) { CycleMode(e.Key == Key.F1 ? 1 : -1); return true; }   // modo avanti/indietro
        if (e.Key is Key.F1 or Key.F2 && e.KeyModifiers == KeyModifiers.Alt) { StepBand(e.Key == Key.F1 ? 1 : -1); return true; }      // banda avanti/indietro
        if (e.Key is Key.F9 or Key.F10 && e.KeyModifiers == KeyModifiers.Alt) { Services?.ChangeCwSpeed(e.Key == Key.F10 ? 2 : -2); return true; }   // velocità CW ±2 WPM
        if (e.Key == Key.T && e.KeyModifiers == KeyModifiers.Control && _mode == Mode.CW) { Services?.ToggleTune(); return true; }    // tune (solo CW)
        if (e.Key is Key.Home or Key.End && e.KeyModifiers == KeyModifiers.Control && Shown.Count > 0)
        {   // primo / ultimo QSO del log
            var r = e.Key == Key.Home ? Shown[0] : Shown[^1];
            _grid.SelectedItem = r; _grid.ScrollIntoView(r, null); return true;
        }
        if (e.Key == Key.E && e.KeyModifiers == KeyModifiers.Alt) { Close(); return true; }   // esce dal programma
        var ca = KeyModifiers.Control | KeyModifiers.Alt;
        if (e.Key == Key.A && e.KeyModifiers == KeyModifiers.Control) { ToggleBandmap(); return true; }                        // band map: appare / scompare
        if (e.Key == Key.B && e.KeyModifiers == KeyModifiers.Control) { Services?.RotateToCurrent(); return true; }             // puntamento rotore
        if (e.Key == Key.B && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) { Services?.StopRotor(); return true; }   // stop rotore
        if (e.Key == Key.F3 && e.KeyModifiers == KeyModifiers.Alt)
        {   // spot al cluster: il nominativo nel campo, altrimenti l'ultimo QSO con la sua frequenza
            var c = CallText.Trim();
            if (c.Length == 0) Services?.SpotLastQso(); else Services?.SpotCurrent(c);
            return true;
        }
        if (e.Key == Key.F3 && e.KeyModifiers == ca) { Services?.SelfSpot(); return true; }                                     // self-spot (AltGr+F3)
        if (e.Key == Key.T && e.KeyModifiers == KeyModifiers.Alt) { AskClusterCommand(); return true; }                         // comando al cluster
        if (e.Key is Key.J or Key.I && e.KeyModifiers == KeyModifiers.Alt) { ToggleNetWindow(); return true; }                 // postazioni in rete e messaggi
        if (e.Key == Key.G && e.KeyModifiers == KeyModifiers.Alt) { WriteNetMessage(); return true; }                          // messaggio alle postazioni
        if (e.Key == Key.N && e.KeyModifiers == KeyModifiers.Alt) { AskNote(); return true; }
        if (e.Key == Key.A && e.KeyModifiers == KeyModifiers.Alt) { StackEntry(); return true; }   // in attesa
        if (e.Key == Key.D && e.KeyModifiers == KeyModifiers.Alt && TakeFirstToDo()) return true;   // in gruppo: la prima stazione da rifare
        if (e.Key == Key.V && e.KeyModifiers is KeyModifiers.Alt or (KeyModifiers.Alt | KeyModifiers.Shift)) { EditRst(e.KeyModifiers != KeyModifiers.Alt); return true; }   // rapporto vero
        if (e.Key == Key.Y && e.KeyModifiers == KeyModifiers.Alt) { Services?.ReplayHeard(); return true; }   // ultimi 30 secondi ricevuti
        if (e.Key == Key.Y && e.KeyModifiers == (KeyModifiers.Alt | KeyModifiers.Shift)) { Services?.SaveHeard(); return true; }
        if (e.Key == Key.F && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) { Services?.ToggleRigFilter(); return true; }   // filtro della radio stretto / largo
        if (e.Key == Key.N && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) { ToggleDenoise(); return true; }   // riduzione del rumore in SSB                                   // nota del QSO
        if (e.Key == Key.S && e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Shift)) { EditSelectedOrLast(); return true; }   // progressivo inviato
        if (e.Key is Key.R or Key.S or Key.Z or Key.M && e.KeyModifiers == KeyModifiers.Alt) { ShowPanel(_score); return true; }
        if (e.Key == Key.M && e.KeyModifiers == KeyModifiers.Control) { OpenMultWindow(); return true; }   // moltiplicatori per banda e modo
        if (e.Key == Key.O && e.KeyModifiers == KeyModifiers.Control) { OpenOffTimeWindow(); return true; }   // ore di attività e pause
        if (e.Key == Key.R && e.KeyModifiers == KeyModifiers.Control) { OpenRateWindow(); return true; }   // andamento del rate
        if (e.Key == Key.F1 && e.KeyModifiers == KeyModifiers.Shift) { new ManualWindow().Show(this); return true; }
        if (e.Key == Key.K && e.KeyModifiers is KeyModifiers.Control or KeyModifiers.Alt) { OpenCwKeyboard(); return true; }
        if (e.Key == Key.Q && e.KeyModifiers == KeyModifiers.Control) { GoToCq(); return true; }   // torna a chiamare CQ
        if (e.Key == Key.Q && e.KeyModifiers == KeyModifiers.Alt && _session?.Def.Qtc?.Enabled == true)
        {   // finestra dei QTC per il nominativo nel campo, altrimenti per l'ultimo QSO
            if (PaperBlocks()) return true;
            var c = CallText.Trim();
            if (c.Length < 3 && _rows.Count > 0) c = _rows[^1].Q.Call;
            QtcWindow.Open(this, c); return true;
        }
        if (e.Key == Key.Q && e.KeyModifiers == (KeyModifiers.Alt | KeyModifiers.Shift) && _session?.Def.Qtc?.Enabled == true) { AskQtc(); return true; }
        if (e.Key == Key.Z && e.KeyModifiers == KeyModifiers.Control && _session?.Def.Qtc?.Enabled == true)
        {
            // anche dal riquadro QTC; il TextBox non deve fare il suo "annulla testo"
            if (!PaperBlocks()) _qtc.Cycle();
            return true;
        }
        if (_qtc.Active && _qtc.IsKeyboardFocusWithin) return false;   // pulsanti del riquadro QTC: Invio li preme
        var focused = FocusManager?.GetFocusedElement();
        if (focused is TextBox || focused is MenuItem || focused is ComboBox { IsDropDownOpen: true }) return false;
        if (e.Key == Key.Enter && e.KeyModifiers is KeyModifiers.None or KeyModifiers.Control)
        {
            _call.Focus();
            OnEnter(e.KeyModifiers == KeyModifiers.Control);
            return true;
        }
        if (e.KeyModifiers is KeyModifiers.None or KeyModifiers.Shift && IsTypingKey(e.Key))
        {
            // il carattere arriva subito dopo come TextInput all'elemento col fuoco: basta spostare il fuoco
            _call.Focus();
            var len = _call.Text is { } typed ? typed.Length : 0;
            _call.SelectionStart = _call.SelectionEnd = len;
            _call.CaretIndex = len;
        }
        return false;
    }

    static bool IsTypingKey(Key k) =>
        k is >= Key.A and <= Key.Z or >= Key.D0 and <= Key.D9 or >= Key.NumPad0 and <= Key.NumPad9 or Key.Oem2 or Key.Divide or Key.OemQuestion;

    /// <summary>Maiusc+Alt+Q: chiede «QTC?» in CW o RTTY (in fonia si chiede a voce).</summary>
    void AskQtc()
    {
        if (_mode is Mode.SSB or Mode.FM or Mode.AM) { Toast("In fonia chiedi i QTC a voce"); return; }
        SendMacro(_mode == Mode.CW ? "QTC?" : " QTC? QTC? ");
    }

    /// <summary>Dopo un QSO nel WAE: se la stazione può ancora dare (o ricevere) QTC, un promemoria con quanti ne restano.</summary>
    void QtcReminder(Qso q)
    {
        if (_session?.Def.Qtc is not { Enabled: true }) return;
        var (rx, tx) = QtcRules.Allowed(_session.Engine, q.Call);
        int left = QtcRules.Remaining(_session.Engine, _session.Qtcs, q.Call);
        if (left <= 0) return;
        if (rx) Toast($"QTC? {left} ancora possibil{(left == 1 ? "e" : "i")} con {q.Call} — Ctrl+Z riceve, Maiusc+Alt+Q chiede «QTC?»");
        else if (tx && Services?.QtcTurnNow().Allowed != false && QtcRules.Pending(_session.Engine, _session.Log, _session.Qtcs).Any(x => x.Call != q.Call))
            Toast($"QTC: puoi passarne {left} a {q.Call} — Ctrl+Z prepara la serie");
    }

    // ------------------------------------------------------------------ sessione QTC (WAE)
    /// <summary>Nominativo nel campo in basso a sinistra: nella sessione QTC è la stazione con cui si scambiano.</summary>
    public string EntryCall => CallText.Trim().ToUpperInvariant();

    Button? _qtcRx, _qtcTx;

    /// <summary>I due pulsanti accanto al nominativo, solo nei contest coi QTC.</summary>
    Control QtcButtons()
    {
        Button B(string text, string tip, bool send)
        {
            var b = new Button { Content = text, FontSize = 12, Width = 112, Height = 24, Padding = new Avalonia.Thickness(0), Focusable = false, HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center };
            ToolTip.SetTip(b, tip); b.Click += (_, _) => { if (!PaperBlocks()) _qtc.Press(send); }; return b;
        }
        _qtcRx = B("Ricevi QTC", "QTC dalla stazione nel campo «Nominativo» (Ctrl+Z). Di nuovo: chiude", false);
        _qtcTx = B("Trasmetti QTC", "QTC alla stazione nel campo «Nominativo» (Ctrl+Z due volte). Di nuovo: chiude", true);
        return new StackPanel { Spacing = 3, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom, IsVisible = false, Children = { _qtcRx, _qtcTx } };
    }

    public void RefreshQtcButtons()
    {
        if (_qtcRx?.Parent is not Control p) return;
        p.IsVisible = _session?.Def.Qtc?.Enabled == true;
        _qtcRx.Classes.Set("on", _qtc.Receiving); _qtcTx!.Classes.Set("on", _qtc.Sending);
    }

    /// <summary>Sessione QTC aperta o chiusa: il riquadro compare o sparisce e, se sta in una scheda, va in primo piano.</summary>
    public void QtcLayoutChanged()
    {
        if (_qtc.Active && _s.CustomLayout && ZoneOf("qtc") == "X")
        {   // messo su «Nascosto» nella disposizione personalizzata: torna nella sua zona
            _s.PanelZones["qtc"] = Panels.First(p => p.Key == "qtc").Zone; _s.Save();
        }
        RelayoutNow();
        RefreshQtcButtons();
    }

    /// <summary>Messaggio della sessione QTC (<see cref="QtcMsg"/>): roger, ripetizioni, pronto. In fonia suona il suo file WAV, se c'è.</summary>
    public void SendQtcMessage(int key, string rows = "")
    {
        if (MacroGroup() != "SSB")
        {
            var m = Macro(key).Replace("{N}", rows);
            if (m.Trim().Length == 0) { if (key == QtcMsg.Roger) m = "R"; else { Toast("Messaggio vuoto: tasto destro sul pulsante per scriverlo"); return; } }
            SendMacro(m); return;
        }
        if (Services?.HasVoice(key, "") == true) { Services.PlayVoice(key, ""); _txLine.Text = "▶ " + QtcMsg.Name(key); }
        else if (_qtcTold.Add(key)) Toast(key == QtcMsg.Roger ? "Roger in fonia: dillo a voce, o scegli un file WAV col tasto destro su «Roger»" : "In fonia dillo a voce, o scegli un file WAV col tasto destro sul pulsante");
    }
    readonly HashSet<int> _qtcTold = new();

    /// <summary>Riga che chiude in RTTY una serie mandata tutta insieme («QSL?? BK DE … K»), con l'a capo davanti; "" se vuota o non in RTTY.</summary>
    public string QtcClosing => _mode == Mode.RTTY && Macro(QtcMsg.AskQsl) is { Length: > 0 } m ? "{CR}" + m : "";

    /// <summary>Intestazione o righe QTC da mandare: testo in CW e RTTY; in fonia le compongono i file delle lettere e delle cifre, se ci sono.</summary>
    public void SendQtcText(string text)
    {
        if (MacroGroup() != "SSB") { SendMacro(text); return; }
        text = text.Replace("{CR}", " ");
        if (Services?.CanSpell(text) == true) { Services.SpeakText(text); _txLine.Text = "▶ " + text; }
        else if (_qtcTold.Add(0)) Toast("In fonia leggi a voce. Con i file delle lettere e delle cifre (a.wav … 9.wav, vedi Messaggi) lo dice il programma");
    }

    public void OpenQtcMessage(int key) => OpenMacroPopup(key);

    /// <summary>Nominativo del log o di MASTER.SCP.</summary>
    public bool IsKnownCall(string call) => Services?.KnowsCall(call) == true || _session?.Log.Any(q => q.Call == call) == true;

    /// <summary>Il fuoco torna al campo del nominativo.</summary>
    public void FocusCall() => _call.Focus();

    void UndoLast()
    {
        if (_session == null || Refused()) return;
        if (_session.Undo())
        {
            // alle altre postazioni e ai programmi collegati va come una cancellazione o una modifica qualsiasi (i QTC vanno da soli)
            if (_session.Undone is { } u) { if (u.Removed) { Services?.OnQsoDeleted(u.Q); TodoBack(u.Q.Id); } else Services?.OnQsoUpdated(u.Q); }
            foreach (var q in _session.UndoneMany) Services?.OnQsoDeleted(q);
            PublishUpdates(_session, _session.UndoneUpdated);
            Toast("Annullato: " + _session.LastUndo);
        }
        else Toast("Niente da annullare");
        _call.Focus();
    }

    // ------------------------------------------------------------------ controllo dello scambio
    ValueLists? _lists;
    public ValueLists Lists => _lists ??= LoadLists();

    /// <summary>
    /// Primo campo dello scambio scritto in modo non valido per il suo tipo (locatore, progressivo, zona, elenco),
    /// con il motivo; null se va tutto bene. Nei campi numerici T/N/O dei numeri tagliati diventano 0/9/0.
    /// </summary>
    (int index, string message)? InvalidExchange()
    {
        if (_session == null) return null;
        var call = CallText.Trim().ToUpperInvariant();
        var v = _exch.Select(t => t.Text ?? "").ToArray(); var was = v.ToArray();
        var bad = ExchangeCheck.Invalid(_session.Engine, call, v, CurrentBand, _s.CutNumbers, Lists);
        for (int i = 0; i < v.Length && i < _exch.Count; i++) if (v[i] != was[i]) _exch[i].Text = v[i];
        return bad;
    }

    /// <summary>Vero se si può registrare; altrimenti avvisa, mette il fuoco sul campo sbagliato e non registra (Ctrl+Invio forza).</summary>
    /// <remarks>Contest VHF: se il locatore scritto non torna con quello atteso si chiede conferma; con Sì si rifà
    /// <paramref name="retry"/> (lo stesso Invio, che ora passa).</remarks>
    bool ExchangeValidOrWarn(bool force, Action? retry = null)
    {
        if (force) return true;
        var bad = InvalidExchange();
        if (bad == null)
        {
            if (retry != null && AskLocatorConfirm(retry)) return false;
            // avvisi morbidi (gli errori più frequenti nei controlli dei log): al primo Invio si avvisa, al secondo si registra
            var w = SoftWarnings();
            var sig = WarnSig();
            if (w.Count == 0 || sig == _warnedSig) { _warnedSig = ""; return true; }
            _warnedSig = sig;
            _info2.Text = "⚠ " + string.Join(" · ", w.Select(x => x.message)) + " — Invio di nuovo per registrare";
            _info2.Res(TextBlock.ForegroundProperty, "YaMult");
            var i = w[0].index;
            FocusToFix(i >= 0 && i < _exch.Count ? _exch[i] : _call);
            return false;
        }
        _info2.Text = "⚠ " + bad.Value.message + " — correggi, o Ctrl+Invio per registrare comunque";
        _info2.Res(TextBlock.ForegroundProperty, "YaDupe");
        FocusToFix(_exch[bad.Value.index]);
        return false;
    }

    string _warnedSig = "";
    string WarnSig() => (Band.FromKHz(_freqKHz) == null ? "?" : "") + CallText + "|" + string.Join("|", _exch.Select(t => t.Text ?? ""));
    string _locConfirmedSig = "";
    bool _locAsking;

    /// <summary>Indice del campo locatore se il contest è VHF (banda da 50 MHz in su) con scambio di locatore, altrimenti -1.</summary>
    int VhfLocatorField(string call)
    {
        if (_session == null || Band.FromName(CurrentBand) is not { LowKHz: >= 50000 }) return -1;
        var fields = _session.Engine.FieldsFor(call, _exch.Select(t => t.Text ?? "").ToArray());
        int li = fields.ToList().FindIndex(f => f.Kind is "locator" or "locator4");
        return li < _exch.Count ? li : -1;
    }

    /// <summary>
    /// Contest VHF: locatore diverso da quello atteso (QSO precedente in questo log, call history, MasterVHF.dta, CALL3, vhf.csv):
    /// domanda «JN61FW atteso (call history): registro JN61FX?». Invio = Sì (registra), Esc = No (torna sul locatore).
    /// Vero se la domanda è aperta (non registrare ora).
    /// </summary>
    bool AskLocatorConfirm(Action retry)
    {
        if (Services == null || _locAsking) return _locAsking;
        var call = CallText.Trim().ToUpperInvariant();
        int li = VhfLocatorField(call);
        if (li < 0) return false;
        var v = (_exch[li].Text ?? "").Trim().ToUpperInvariant();
        var sig = call + "|" + v;
        if (v.Length < 4 || sig == _locConfirmedSig) return false;
        var exp = Services.LocatorMismatch(call, v);
        if (exp == null) return false;
        _locAsking = true;
        var box = _exch[li];
        var d = new QuickConfirmDialog("Locatore da confermare — " + call, YaContest.Core.Data.LocatorConfirm.Question(exp, v));
        _ = d.ShowDialog(this).ContinueWith(_ => Dispatcher.UIThread.Post(() =>
        {
            _locAsking = false;
            if (d.Yes && CallText.Trim().ToUpperInvariant() == call && (box.Text ?? "").Trim().ToUpperInvariant() == v)
            {
                _locConfirmedSig = sig;
                retry();
            }
            else FocusToFix(box);
        }));
        return true;
    }

    /// <summary>
    /// Dubbi sullo scambio che non bloccano: locatore diverso da quello noto (fuori dai contest VHF, dove si chiede conferma),
    /// IOTA, rapporto impossibile, progressivo fuori scala, frequenza fuori banda, nominativo che non può essere giusto («IK8?»). Quello solo
    /// dubbio non ferma mai Invio (CheckCall).
    /// </summary>
    List<(int index, string message)> SoftWarnings()
    {
        var res = new List<(int, string)>();
        if (_session == null) return res;
        var call = CallText.Trim().ToUpperInvariant();
        if (call.Length < 3) return res;
        if (LineDoubt() is { Length: > 0 } doubt) res.Add((-1, doubt));
        try
        {
            var fields = _session.Engine.FieldsFor(call, _exch.Select(t => t.Text ?? "").ToArray());
            for (int i = 0; i < fields.Count && i < _exch.Count; i++)
            {
                var v = (_exch[i].Text ?? "").Trim().ToUpperInvariant();
                if (v.Length == 0) continue;
                switch (fields[i].Kind)
                {
                    case "rst" when RstCheck.Warning(v, _mode) is { } badRst: res.Add((i, badRst)); break;
                    case "iota" when Services != null:
                        foreach (var w in Services.Iotas.Warnings(call, v, Services.ExpectedIota(call))) res.Add((i, "IOTA: " + w));
                        break;
                    case "locator" or "locator4" when VhfLocatorField(call) == i:
                        break;   // contest VHF: lo chiede AskLocatorConfirm prima di registrare
                    case "locator" or "locator4":
                        var known = Services?.KnownLocator(call);
                        if (known != null && known.Length >= 4 && v.Length >= 4)
                        {
                            int n = Math.Min(Math.Min(known.Length, v.Length), 6);
                            if (!string.Equals(known[..n], v[..n], StringComparison.OrdinalIgnoreCase))
                                res.Add((i, $"locatore: per {call} risulta {known.ToUpperInvariant()} (scritto {v})"));
                        }
                        break;
                    case "serial" when int.TryParse(v, out var nr):
                        var since = DateTime.UtcNow.AddHours(-2);
                        var got = _session.Log.Where(q => q.TimeUtc >= since && q.Counts)
                            .Select(q => { var f = _session.Engine.FieldsFor(q.Call, q.RcvdExch); for (int k = 0; k < f.Count && k < q.RcvdExch.Length; k++) if (f[k].Kind == "serial" && int.TryParse(q.RcvdExch[k], out var x)) return x; return -1; })
                            .Where(x => x > 0).ToList();
                        if (got.Count >= 10)
                        {
                            int max = got.Max();
                            if (nr > Math.Max(2 * max, max + 100)) res.Add((i, $"progressivo {nr} molto più alto di quelli ricevuti finora (massimo {max})"));
                        }
                        break;
                }
            }
            if (RstCheck.Warning(_sentRstBox.Text, _mode, sent: true) is { } badSent) res.Add((-1, badSent));
            if (EntryLine.BrokenCall(call) is { } broken) res.Add((-1, broken));
            if (Band.FromKHz(_freqKHz) == null) res.Add((-1, $"{_freqKHz.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} kHz è fuori da ogni banda: nel log andrebbe nei {CurrentBand}"));
            // distanza VHF insolita: solo in File › Verifica del regolamento (RiskyQsos.ImplausibleDistance), non durante il traffico
        }
        catch { }
        return res;
    }

    // ------------------------------------------------------------------ nominativo dubbio: si dice subito, non si ferma niente
    DispatcherTimer? _doubtTimer;
    string _doubtCall = "", _doubtMsg = "", _info2Shown = "";

    /// <summary>Nominativo cambiato: lo si guarda quando l'operatore smette di scrivere, o esce dal campo.</summary>
    void CallTyped(string call)
    {
        if (call == _doubtCall) return;
        _doubtCall = _doubtMsg = "";
        if (_doubtTimer == null) { _doubtTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(700) }; _doubtTimer.Tick += (_, _) => CheckCall(); }
        _doubtTimer.Stop();
        if (call.Length >= 3) _doubtTimer.Start();
    }

    void CheckCall()
    {
        _doubtTimer?.Stop();
        var call = EntryCall;
        if (_session is not { } s || Services is not { } svc || call.Length < 3 || call == _doubtCall) return;
        _doubtCall = call;
        _doubtMsg = EntryLine.DoubtfulCall(call, svc.KnowsCall, c => s.Log.Any(q => q.Call == c), c => svc.NPlusOne(c, _mode, 3)) ?? "";
        // se intanto lì c'è scritto altro (un errore, «Invio di nuovo»), resta: il dubbio si vede al prossimo aggiornamento
        if (_doubtMsg.Length > 0 && (_info2.Text == _info2Shown || _info2.Text == _info2Base)) UpdateIotaInfo(call);
    }

    // ------------------------------------------------------------------ IOTA e moltiplicatore nell'altro modo
    string _info1Base = "", _info2Base = "", _info2Res = "YaNew";

    /// <summary>
    /// Campo IOTA vuoto: si propone il riferimento atteso (log, call history, spot del cluster, paese DXCC con un solo gruppo).
    /// Se il valore è ancora quello proposto e il nominativo cambia, si aggiorna; se l'operatore l'ha scritto, resta il suo.
    /// </summary>
    void PrefillIota(string call)
    {
        if (_session == null || Services == null) return;
        var fields = _session.Engine.FieldsFor(call, _exch.Select(t => t.Text ?? "").ToArray());
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind != "iota") continue;
            var tb = _exch[i];
            var cur = tb.Text ?? "";
            bool auto = _autoZone.TryGetValue(tb, out var prev) && prev == cur;
            if (cur.Length > 0 && !auto) return;
            var exp = Services.ExpectedIota(call)?.Ref ?? "";
            Propose(tb, exp);
            return;
        }
    }

    /// <summary>
    /// Sotto il nominativo: "EU-013 · nome del gruppo" se il campo IOTA ha un riferimento, avvisi se il riferimento non torna
    /// (non esiste, è di un altro paese, per quel nominativo ne risulta un altro) e il moltiplicatore che manca nell'altro modo
    /// ("IOTA EU-005 lavorata in CW su 20 m, manca in SSB").
    /// </summary>
    /// <summary>
    /// Zona CQ/ITU scritta diversa da quella attesa (cty.dat, o call history nei paesi con più zone): solo un avviso,
    /// la zona scritta resta valida (la stazione può essersi spostata). Le stazioni senza paese (/MM nel CQ WW) dichiarano
    /// la zona dove si trovano: nessun avviso.
    /// </summary>
    List<string> ZoneWarnings(string call, IList<YaContest.Core.Contest.ExchangeField> fields, string[] vals)
    {
        var res = new List<string>();
        if (_session?.Engine.IsZoneOnly(call) == true) return res;
        IReadOnlyDictionary<string, string>? h = null; bool hDone = false;
        for (int i = 0; i < fields.Count && i < vals.Length; i++)
        {
            bool cq = fields[i].Kind == "cqzone", itu = fields[i].Kind == "ituzone";
            if (!cq && !itu || !int.TryParse(vals[i], out var got)) continue;
            if (!hDone) { h = Services?.HistoryFor(call); hDone = true; }
            if (YaContest.Core.Contest.RiskyQsos.ExpectedZone(call, cq, _cty, h, out var from) is int e && e != got)
                res.Add($"zona {(cq ? "CQ" : "ITU")} {got}: attesa {e} ({from}) — accettata come scritta");
        }
        return res;
    }

    void UpdateIotaInfo(string call)
    {
        if (_session == null || Services == null || call.Length < 3) return;
        var warn = new List<string>();
        if (_doubtMsg.Length > 0 && _doubtCall == call) warn.Add(_doubtMsg);
        string? desc = null;
        try
        {
            var vals = _exch.Select(t => (t.Text ?? "").Trim().ToUpperInvariant()).ToArray();
            var fields = _session.Engine.FieldsFor(call, vals);
            int ii = fields.ToList().FindIndex(f => f.Kind == "iota");
            if (ii >= 0 && ii < vals.Length)
            {
                var iotas = Services.Iotas;
                desc = iotas.Describe(vals[ii]);
                if (desc != null && !iotas.HasList) desc += " (nome del gruppo: manca l'elenco IOTA, Impostazioni › Banche dati)";
                warn.AddRange(iotas.Warnings(call, vals[ii], Services.ExpectedIota(call)));
            }
            if (Activation.Is(_session.Def) && vals.Length > Activation.TheirField) desc = TheirRefs(vals[Activation.TheirField], warn);
            warn.AddRange(CallWarnings(call));
            if (VhfLocatorField(call) is >= 0 and var li && li < vals.Length && LocatorCountries.Applies(_session.Def) && Services.LocCountries?.Warning(call, vals[li]) is { } foreign) warn.Add(foreign);
            warn.AddRange(ZoneWarnings(call, fields, vals));
            warn.AddRange(YaContest.Core.Contest.RiskyQsos.OffListWarnings(_session.Engine, call, vals, Lists).Select(w => w + " — accettata come scritta"));
            // clic su una riga RTTY con ripetizioni discordanti: l'avviso resta finché i campi sono quelli letti
            if (_uncertain.Msg.Length > 0 && _uncertain.Sig == string.Join("|", _exch.Select(t => t.Text ?? ""))) warn.Add(_uncertain.Msg);
            List<OtherModeMult> om;
            lock (_session.Log) om = _session.Engine.OtherModeMults(Candidate(), _session.Log);
            warn.AddRange(om.Select(o => o.Message));
        }
        catch (Exception ex) { Diagnostics.Write("IOTA", ex); }
        _info1.Text = desc != null ? (_info1Base.Length > 0 ? _info1Base + " · " : "") + desc : _info1Base;
        if (warn.Count > 0)
        {
            _info2.Text = "⚠ " + string.Join(" · ", warn) + "   " + _info2Base;
            _info2.Res(TextBlock.ForegroundProperty, "YaMult");
        }
        else
        {
            _info2.Text = _info2Base;
            _info2.Res(TextBlock.ForegroundProperty, _info2Res);
        }
        _info2Shown = _info2.Text;
    }

    // ------------------------------------------------------------------ zone da cty.dat
    Dictionary<TextBox, string> _autoZone = new();

    /// <summary>Il campo contiene ancora il valore proposto dal programma, non confermato né riscritto dall'operatore.</summary>
    bool IsProposed(TextBox tb) => _autoZone.TryGetValue(tb, out var v) && v.Length > 0 && v == (tb.Text ?? "");

    void Propose(TextBox tb, string value)
    {
        _autoZone[tb] = value;
        if ((tb.Text ?? "") != value) tb.Text = value; else MarkProposed(tb);
    }

    /// <summary>Valore proposto: tenue e corsivo; confermato (Spazio, Tab o Invio nel campo) o riscritto: testo normale.</summary>
    void MarkProposed(TextBox tb)
    {
        // riscritto dall'operatore: da qui in poi è suo, anche se alla fine è uguale al valore proposto
        if (_autoZone.TryGetValue(tb, out var v) && v != (tb.Text ?? "")) _autoZone.Remove(tb);
        bool p = IsProposed(tb);
        if (p || string.IsNullOrWhiteSpace(tb.Text) || tb is { Tag: "rst", Text: "59" or "599" }) _exchFor.Remove(tb);
        else _exchFor[tb] = CallText.Trim();
        tb.Res(TextBox.ForegroundProperty, p ? "YaMuted" : "YaText");
        tb.FontStyle = p ? Avalonia.Media.FontStyle.Italic : Avalonia.Media.FontStyle.Normal;
        ToolTip.SetTip(tb, p ? "Valore proposto dal programma, non ancora confermato: Spazio, Tab o Invio nel campo per confermarlo, o riscrivilo" : null);
    }

    void ConfirmProposed(TextBox tb)
    {
        if (!IsProposed(tb)) return;
        _autoZone.Remove(tb);
        MarkProposed(tb);
    }

    // ------------------------------------------------------------------ progressivo prenotato dal master (multi-operatore)
    int _resNr;
    string _resBand = "";
    ContestSession? _resSession;
    bool _resWarned;

    bool HasReservation(string band) => _resNr > 0 && _resSession == _session && _session != null && (!_session.SerialPerBand || _resBand == band);

    /// <summary>Il progressivo del QSO in corso: quello prenotato, altrimenti il prossimo del log.</summary>
    int NextNr(string band) => PaperHere ? PaperSentNr(band) : HasReservation(band) ? _resNr : _other != null && !NetSerials ? TwoSerials.Show(_line, band) : _session!.NextSerial(band);

    public void ClearSerialReservation() { _resNr = 0; _serialWait?.Forget(); _serials2?.Clear(); UpdateSentInfo(); OtherLine(() => { _resNr = 0; _serialWait?.Forget(); UpdateSentInfo(); }); }

    /// <summary>
    /// Con più postazioni collegate prenota dal master il numero per il QSO in corso (una volta sola) e poi esegue
    /// <paramref name="then"/>: quello che si trasmette è quello che va nel log. Senza rete, o se il contest non manda un
    /// progressivo, esegue subito. Se il master non risponde si usa il contatore di questo PC, con un avviso.
    /// </summary>
    /// <param name="then">null = solo la prenotazione.</param>
    /// <param name="logs">L'azione registra il QSO.</param>
    void WithSerial(Action? then, bool logs = false)
    {
        if (PaperOn) { then?.Invoke(); return; }   // il numero è quello scritto sulla carta
        if (Services is { MainDoubt: true } sv) { _ = MainFirst(sv, then, logs); return; }
        // si aspetta già il numero: l'Invio resta da parte. Un messaggio di un QSO che il suo numero ce l'ha (si aspetta quello del prossimo) parte subito
        if ((logs || !HasReservation(CurrentBand)) && Serials.Keep(then, logs)) return;
        if (_other != null && _session != null && !NetSerials && SendsSerial) TwoSerials.Take(_line, CurrentBand);   // da qui il numero è di questa riga
        if (_session is not { } s || HasReservation(CurrentBand) || !NetSerials) { then?.Invoke(); return; }
        Serials.Get(s.SerialPerBand, then, logs, nr => { if (NetSerials) Reserve(nr ?? s.NextSerial(CurrentBand), CurrentBand); }, WithSerial);
    }

    KeptAction _mainWait = new();

    /// <summary>IC-9700: prima di dare un numero, trasmettere o registrare si accerta la banda del MAIN. Se non è quella del log ci si ferma e lo si dice: numero e doppio sono cambiati.</summary>
    async Task MainFirst(AppServices sv, Action? then, bool logs)
    {
        if (!_mainWait.Start((_session, CurrentBand), EntryCall, then, logs)) return;   // si aspetta già: l'Invio resta da parte
        string? why = null; KeptAction.Result end = default; int line = _line;
        try { why = await sv.MainProblemAsync(); } finally { InLine(line, () => end = _mainWait.End((_session, CurrentBand), EntryCall)); }
        if (why != null) { Toast("Niente messaggio e niente QSO nel log: " + why); return; }
        SayLost(end);
        if (end.Go) InLine(line, () => WithSerial(end.Then, end.Logs));
    }

    bool SendsSerial => _session?.Def.Sent.Values.Any(l => l.Contains("serial")) == true;

    void Reserve(int nr, string band) { if (_other != null && !NetSerials) { TwoSerials.Bind(_line, band, nr); UpdateSentInfo(); return; } _resNr = nr; _resBand = band; _resSession = _session; UpdateSentInfo(); }

    SerialWait? _serialWait;
    SerialWait Serials
    {
        get
        {
            if (_serialWait is { } w) return w;
            int line = _line;
            _serialWait = w = new(() => (_session, CurrentBand, EntryCall), b => Services?.ReserveSerialAsync(b) ?? Task.FromResult<int?>(null), a => Dispatcher.UIThread.Post(() => InLine(line, a)));
            w.Answered += ok =>
            {
                if (!ok && !_resWarned) Toast("Multi-op: il master non risponde, il progressivo è quello di questo PC e può ripetersi");
                _resWarned = !ok;
            };
            w.LeftBehind += SayLost;
            return w;
        }
    }

    /// <summary>I numeri avuti dalla principale e non usati non valgono più.</summary>
    public void DropSpareSerials() { _serialWait?.DropSpare(); _other?.SerialWait?.DropSpare(); }

    bool NetSerials => _session != null && Services?.SharedSerials == true && SendsSerial;

    /// <summary>Il campo è cambiato mentre si aspettava: l'azione non si esegue al posto di un altro QSO, ma lo si dice.</summary>
    void SayLost(KeptAction.Result r) { if (r.Lost.Length > 0) Toast(r.LostLog ? $"⚠ {r.Lost}. QSO non registrato" : $"Non trasmesso: {r.Lost}"); }

    /// <summary>
    /// Campi zona CQ/ITU vuoti: si compilano con la zona data in questo contest, della call history o di cty.dat (come N1MM). Se il valore è ancora quello messo
    /// da qui e il nominativo cambia, si aggiorna; se l'operatore l'ha corretto, resta il suo.
    /// </summary>
    void PrefillZones(string call)
    {
        if (_session == null || Services == null || call.Length < 3) return;
        if (_session.Engine.IsZoneOnly(call))
        {
            // /MM nel CQ WW: la zona è quella dove si trova la nave, la dice lui; si toglie quella messa da qui per il nominativo di casa
            foreach (var (tb, v) in _autoZone.ToList()) if ((tb.Text ?? "") == v) { tb.Text = ""; _autoZone.Remove(tb); }
            return;
        }
        var fields = _session.Engine.FieldsFor(call, _exch.Select(t => t.Text ?? "").ToArray());
        if (!fields.Any(f => f.Kind is "cqzone" or "ituzone")) return;
        var vals = Services.KnownFor(call, fields);
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (fields[i].Kind is not ("cqzone" or "ituzone")) continue;
            // manda la sigla dell'associazione: se non si sa, si toglie almeno la zona proposta mentre si scriveva il nominativo
            if (vals[i].Length == 0 && !EntryLine.SendsSociety(fields[i], call)) continue;
            var tb = _exch[i];
            var cur = tb.Text ?? "";
            if (cur.Length > 0 && !(_autoZone.TryGetValue(tb, out var prev) && prev == cur)) continue;
            if (cur.Length > 0 || vals[i].Length > 0) Propose(tb, vals[i]);
        }
    }

    // ------------------------------------------------------------------ numeri tagliati in CW
    /// <summary>Progressivo con i numeri tagliati scelti nelle impostazioni (0 → T, 9 → N).</summary>
    string CutSerial(string s) => ScoringEngine.CutSerial(s, _s.CwCutNumbers);

    // ------------------------------------------------------------------ Run / S&P e messaggi
    /// <summary>Passa a Run o S&amp;P (un clic su uno spot porta in S&amp;P, come N1MM).</summary>
    public void SetRunMode(bool run)
    {
        if (_run == run) return;
        _run = run; Cq.Leave();
        if (!run) StopCqLoop();
        RefreshRadio();
    }

    /// <summary>Cambia modo da fuori (sked del modulo VHF), come Ctrl+F1/Ctrl+F2.</summary>
    public void ApplyMode(Mode m) { if (!PaperOn && m != _mode) ChangeMode(m); }

    DispatcherTimer? _toastTimer;

    /// <summary>Messaggio nella barra di stato; sparisce dopo 8 secondi se nel frattempo non è stato sostituito.</summary>
    public void Toast(string msg)
    {
        if (!Dispatcher.UIThread.CheckAccess()) { Dispatcher.UIThread.Post(() => Toast(msg)); return; }
        Diagnostics.Trace(LogTopic.All, "Avviso", msg.StartsWith("Chat da ", StringComparison.Ordinal) ? "messaggio di chat ricevuto" : msg);
        _txLine.Text = msg;
        _toastTimer ??= new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
        _toastTimer.Stop();
        _toastTimer.Tick -= ToastExpired;
        _toastTimer.Tick += ToastExpired;
        _toastShown = msg;
        _toastTimer.Start();
    }

    string _toastShown = "";
    void ToastExpired(object? sender, EventArgs e)
    {
        _toastTimer?.Stop();
        if (_txLine.Text == Lang.T(_toastShown)) _txLine.Text = "";
    }

    /// <summary>Contest con scambio di locatori o punti a distanza: mappa dei locatori e disposizione VHF.</summary>
    static bool IsLocatorContest(ContestDefinition d) =>
        d.Distance != null
        || d.Rcvd.Values.Any(l => l.Any(f => f.Kind is "locator" or "locator4"))
        || d.Mults.Any(m => m.Source.StartsWith("locator", StringComparison.OrdinalIgnoreCase));

    static MapKind MapKindFor(ContestDefinition d) =>
        IsLocatorContest(d) ? MapKind.Locators
        : d.Rcvd.Values.Any(l => l.Any(f => f.Kind == "ituzone")) || d.Mults.Any(m => m.Source.Contains("itu", StringComparison.OrdinalIgnoreCase)) || d.Cabrillo == "IARU-HF"
            ? MapKind.ItuZones : MapKind.CqZones;
}

/// <summary>Testo leggibile di un'eccezione: per AggregateException e simili il messaggio dell'errore interno.</summary>
public static class ErrorText
{
    public static string Of(Exception ex)
    {
        while (ex is AggregateException { InnerException: { } inner }) ex = inner;
        while (ex is System.Reflection.TargetInvocationException { InnerException: { } inner2 }) ex = inner2;
        return ex.Message;
    }
}
