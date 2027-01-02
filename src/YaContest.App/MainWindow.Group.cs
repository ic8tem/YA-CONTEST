// YA-CONTEST — GPL-3.0-or-later
// Dove ognuno opera col suo nominativo (IAC in gruppo): chi è all'operatore, e le stazioni dell'operatore di prima pronte da rifare.
// Il pulsante non scrive QSO: un clic mette nominativo e locatore nei campi, il QSO lo fa il titolare e lo registra Invio.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;

namespace YaContest.App;

public partial class MainWindow
{
    const int ToDoShown = 8;
    readonly StackPanel _groupBar = new() { IsVisible = false, Spacing = 2 };
    bool _copyOn;
    string? _copyFrom;
    object? _groupDrawn;
    List<StationToDo> _toDo = new();

    /// <summary>Ridisegna la riga se è cambiato qualcosa: operatore, QSO, banda, tornata.</summary>
    void ShowGroup()
    {
        if (_session is not { OwnCalls: { } rule } s || !_s.OperatorBar) { _groupBar.IsVisible = false; _groupDrawn = null; _copyOn = false; _toDo = new(); return; }
        var now = DateTime.UtcNow;
        var key = (s, s.Engine.Group, s.Me.Call, CurrentBand, s.Score, s.Log.Count, _copyOn, _copyFrom, now.Ticks / TimeSpan.TicksPerMinute);
        if (key.Equals(_groupDrawn)) return;
        _groupDrawn = key; _groupBar.Children.Clear(); _groupBar.IsVisible = true;
        bool group = s.Engine.Group != null;
        if (!group) _copyOn = false;
        var row = new WrapPanel(); _groupBar.Children.Add(row);
        void Text(string t) { var x = Ui.Text(t, 12, false, "YaMuted"); x.Margin = new Thickness(0, 0, 6, 0); x.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(x); }
        Button Btn(string t, string tip, string color, Action<Button> click)
        {
            var b = new Button { Content = Ui.Text(t, 12, true, color), Padding = new Thickness(6, 1), Margin = new Thickness(0, 1, 6, 1), Focusable = false };
            b.Res(Button.BackgroundProperty, "YaBg"); b.Res(Button.BorderBrushProperty, "YaBorder"); b.BorderThickness = new Thickness(1);
            ToolTip.SetTip(b, tip); b.Click += (_, _) => click(b); row.Children.Add(b);
            return b;
        }
        Text("Operatore:");
        Btn(s.Me.Call + " ▾", "Chi opera adesso: ognuno ha i suoi doppi, i suoi punti e il suo file EDI", "YaText", OperatorMenu);
        _toDo = new();
        if (!group) return;
        if (!_copyOn)
        {
            Btn("Copia dal log precedente", "Prepara l'elenco delle stazioni collegate dall'operatore di prima. Non scrive QSO: ognuna va chiamata e rifatta", "YaMult", _ => { _copyOn = true; _copyFrom = null; ShowGroup(); });
            return;
        }
        var (from, others, list) = OwnCalls.ToDo(s.Engine, s.Log, CurrentBand, now, _copyFrom);
        _toDo = list;
        void Close() => Btn("✕", "Chiude l'elenco", "YaMuted", _ => { _copyOn = false; ShowGroup(); });
        if (from == null) { Text($"su {BandTimes.Name(CurrentBand)} in questa tornata nessun altro operatore ha QSO"); Close(); return; }
        Text("da fare, collegate da");
        Btn(from + " ▾", "Scegli un altro operatore", "YaText", b =>
        {
            var m = new ContextMenu();
            foreach (var o in others) { var op = o; var it = new MenuItem { Header = op }; it.Click += (_, _) => { _copyFrom = op; ShowGroup(); }; m.Items.Add(it); }
            m.Open(b);
        });
        if (list.Count == 0) Text("tutte fatte ✓");
        foreach (var x in list.Take(ToDoShown))
        {
            var u = x;
            Btn($"{u.Call} {u.Locator}".Trim(), $"Collegata da {from} alle {u.TimeUtc:HH:mm} UTC\nClic (Alt+D = la prima): nominativo e locatore nei campi, da confermare in radio", "YaMult", _ => TakeToDo(u));
        }
        if (list.Count > ToDoShown) Btn($"altre {list.Count - ToDoShown} ▾", "Il resto dell'elenco", "YaText", b =>
        {
            var m = new ContextMenu();
            foreach (var x in list.Skip(ToDoShown)) { var u = x; var it = new MenuItem { Header = $"{u.Call} {u.Locator}   {u.TimeUtc:HH:mm} UTC" }; it.Click += (_, _) => TakeToDo(u); m.Items.Add(it); }
            m.Open(b);
        });
        Close();
        var why = Ui.Text(rule.Reason, 11, false, "YaMuted"); why.TextWrapping = TextWrapping.Wrap; _groupBar.Children.Add(why);
    }

    /// <summary>Nominativo e locatore nei campi: la frequenza non cambia, non si trasmette e non si registra niente.</summary>
    void TakeToDo(StationToDo u)
    {
        if (_session is not { } s || _txWait) return;
        if (!u.Call.Equals(EntryCall, StringComparison.OrdinalIgnoreCase) && !MayLeaveQso(u.Call)) return;
        ClearForNewStation(); _call.Text = u.Call;
        // proposto, non scritto: il locatore va sentito anche da questo operatore
        int i = s.Engine.FieldsFor(u.Call, _exch.Select(t => t.Text ?? "").ToArray()).ToList().FindIndex(f => f.Kind is "locator" or "locator4");
        if (u.Locator.Length > 0 && i >= 0 && i < _exch.Count) Propose(_exch[i], u.Locator);
        _call.Focus(); _call.CaretIndex = u.Call.Length;
    }

    /// <summary>Alt+D: la prima stazione dell'elenco. Falso se l'elenco non c'è.</summary>
    bool TakeFirstToDo()
    {
        if (!_copyOn || _session?.Engine.Group == null) return false;
        ShowGroup();
        if (_toDo.FirstOrDefault(u => !u.Call.Equals(EntryCall, StringComparison.OrdinalIgnoreCase)) is { } u) TakeToDo(u); else if (_toDo.Count == 0) Toast("Non c'è nessuna stazione da fare");
        return true;
    }

    void OperatorMenu(Control at)
    {
        if (_session is not { } s) return;
        var m = new ContextMenu();
        foreach (var c in s.Engine.Group?.Calls ?? new[] { s.Me.Call })
        {
            var call = c; var r = s.Engine.Group == null ? s.Score : s.Engine.ScoreOf(call);
            var it = new MenuItem { Header = $"{(call.Equals(s.Me.Call, StringComparison.OrdinalIgnoreCase) ? "● " : "")}{call}   {r.Qsos} QSO   {r.Score:N0} punti" };
            it.Click += (_, _) => SwitchOperator(call); m.Items.Add(it);
        }
        m.Items.Add(new Separator());
        var edit = new MenuItem { Header = "Operatori del gruppo…" }; edit.Click += (_, _) => OpenGroup(); m.Items.Add(edit);
        m.Open(at);
    }

    /// <summary>Da adesso opera un altro: nominativo, locatore e potenza suoi nei messaggi, nei QSO e nel punteggio.</summary>
    public void SwitchOperator(string call)
    {
        if (_session is not { } s || _txWait || call.Equals(s.Me.Call, StringComparison.OrdinalIgnoreCase) || Refused() || !MayLeaveQso(call)) return;
        var h = _s.HeaderFor(s.Def.Id);
        h.OnAir = h.Operator(call)?.Call ?? "";
        _s.UseContest(s.Def.Id); _s.Save();
        WriteHeader(s, _s.HeaderForLog(s.Def.Id));   // riaprendo il log si riparte da chi operava
        _copyOn = false; _copyFrom = null;
        // quello che era nei campi l'aveva sentito l'altro operatore
        var typed = CallText; ClearSerialReservation(); ClearForNewStation(); _call.Text = typed;
        s.Rescore(); RefreshAll(); UpdateSentInfo(); _call.Focus();
        Toast($"Opera {s.Me.Call}: {s.Score.Qsos} QSO, {s.Score.Score:N0} punti" + (s.Me.Locator.Length > 0 ? $", da {s.Me.Locator}" : ""));
    }

    /// <summary>Gli operatori di questo log, ognuno coi suoi dati per il file EDI.</summary>
    public void OpenGroup(Action? after = null)
    {
        if (_session is not { } s || Refused()) return;
        if (s.OwnCalls is not { } rule) { Toast("In questo log il nominativo è uno solo: gli operatori si scrivono in Dati e categoria di questo contest"); return; }
        _ = new GroupDialog(_s, s, rule).ShowDialog<bool>(this).ContinueWith(t => { if (t.Result) Avalonia.Threading.Dispatcher.UIThread.Post(() => { HeaderChanged(); after?.Invoke(); }); });
    }

    /// <summary>/P nel proprio nominativo, CW o digitale in gruppo, dove il regolamento li vieta. Solo un avviso.</summary>
    string? OwnCallRuleNow(ContestSession s) => OwnCalls.SuffixWarning(s.Def, s.Me.Call) ?? (s.Engine.Group != null && s.OwnCalls is { } r ? OwnCalls.GroupModeWarning(r, _mode) : null);
}
