// YA-CONTEST — GPL-3.0-or-later
// Da 50 MHz in su: QSO lasciati a metà («da finire»). Alt+A mette da parte nominativo, pezzi copiati, frequenza e direzione
// dell'antenna e libera i campi e il numero; un clic rimette tutto. L'antenna gira solo dal tasto destro.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    const int TodoShown = 6;
    readonly WrapPanel _todoBar = new() { IsVisible = false };
    List<UnfinishedQso>? _todoDrawn;
    UnfinishedQso? _taken;      // ripreso con un clic e ancora nei campi
    readonly Dictionary<long, List<UnfinishedQso>> _todoGone = new();   // tolti registrando quel QSO: annullando tornano
    ContestSession? _todoGoneOf;

    /// <summary>Alt+A qui mette fra i QSO da finire invece che fra i nominativi in attesa.</summary>
    bool TodoInstead => _s.UnfinishedList && _session is { Def.IsStationLog: false } && EntryCall.Length >= 3
        && UnfinishedQsos.Instead(_freqKHz, _run, ExchangeTyped(), _sentRstBox.IsFocused || _exch.Any(t => t.IsFocused) || EntryCall.Equals(_esmCall, StringComparison.OrdinalIgnoreCase));

    /// <summary>Di chi sono le voci da mostrare: vuoto = il titolare (o il log è di uno solo).</summary>
    static string TodoOf(ContestSession s) => s.Engine.Group is { } g && !s.Me.Call.Equals(g.Owner, StringComparison.OrdinalIgnoreCase) ? s.Me.Call : "";

    void PutAside()
    {
        if (_session is not { } s || Refused() || _txWait) return;
        var q = Candidate();
        var fields = s.Engine.FieldsFor(q.Call, q.RcvdExch);
        var u = new UnfinishedQso { Operator = TodoOf(s), TimeUtc = q.TimeUtc, Call = q.Call, FreqKHz = q.FreqKHz, Band = q.Band, Mode = q.Mode, SentRst = q.SentRst, Note = _pendingNote, Rest = string.Join(" ", Line()?.Unknown.Select(p => p.Text) ?? Array.Empty<string>()), Azimuth = Services?.AntennaAz };
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (q.Exch(i).Length == 0) continue;
            u.Got[fields[i].Id] = q.Exch(i);
            if (IsProposed(_exch[i])) u.Proposed.Add(fields[i].Id);
        }
        if (!SaveTodo(UnfinishedQsos.Add(s.Unfinished.Except(UnfinishedQsos.Done(s.Unfinished, u.Call, u.Band, _taken, u.Operator)), u))) return;
        ClearForNewStation();   // il progressivo resta per il prossimo
        _call.Text = ""; _call.Focus();
        Toast($"{u.Call} fra i QSO da finire: il numero resta libero, se richiama ne avrà uno nuovo");
    }

    bool SaveTodo(List<UnfinishedQso> list)
    {
        try { _session!.SaveUnfinished(list); }
        catch (Exception ex) { Toast("QSO da finire non salvato: " + ErrorText.Of(ex)); return false; }
        ShowTodo();
        return true;
    }

    /// <summary>Registrato il QSO con quella stazione su quella banda, non è più da finire.</summary>
    void TodoDone(Qso q, UnfinishedQso? taken)
    {
        if (_session is not { } s || UnfinishedQsos.Done(s.Unfinished, q.Call, q.Band, taken, TodoOf(s)) is not { Count: > 0 } gone || !SaveTodo(s.Unfinished.Except(gone).ToList())) return;
        if (_todoGoneOf != s) { _todoGone.Clear(); _todoGoneOf = s; }
        _todoGone[q.Id] = gone;
    }

    /// <summary>Annullata la registrazione di quel QSO: torna da finire coi pezzi di allora.</summary>
    void TodoBack(long id)
    {
        if (_session is { } s && _todoGoneOf == s && _todoGone.Remove(id, out var gone)) SaveTodo(UnfinishedQsos.Back(s.Unfinished, gone));
    }

    /// <summary>Clic: frequenza e modo di allora, nominativo e pezzi nei campi. Resta nell'elenco finché non si registra.</summary>
    void TakeUp(UnfinishedQso u)
    {
        if (_session == null || _txWait || PaperBlocks() || Services?.QsyBlockedByTx() == true || Services?.FreqPossible(u.FreqKHz) == false) return;
        if (!u.Call.Equals(EntryCall, StringComparison.OrdinalIgnoreCase) && !MayLeaveQso(u.Call)) return;
        ClearForNewStation(); _call.Text = "";
        Services?.QsyTyped(u.FreqKHz);
        if (u.Mode != _mode) ChangeMode(u.Mode);
        _autoRotTimer?.Stop(); _taken = u;
        _call.Text = _s.FreeEntry && u.Rest.Length > 0 ? u.Call + " " + u.Rest : u.Call;
        var fields = _session.Engine.FieldsFor(u.Call, _exch.Select(t => t.Text ?? "").ToArray());
        for (int i = 0; i < fields.Count && i < _exch.Count; i++)
        {
            if (!u.Got.TryGetValue(fields[i].Id, out var v)) continue;
            if (u.Proposed.Contains(fields[i].Id)) Propose(_exch[i], v); else { _autoZone.Remove(_exch[i]); _exch[i].Text = v; }
        }
        if (u.SentRst.Length > 0) _sentRstBox.Text = u.SentRst;
        _pendingNote = u.Note;
        if (_s.FreeEntry) StayInLine();
        else
        {
            _call.Focus(); _call.CaretIndex = u.Call.Length;
            int li = fields.ToList().FindIndex(f => f.Kind is "locator" or "locator4");
            var (loc, note) = u.RestInFields(li >= 0 && li < _exch.Count && string.IsNullOrEmpty(_exch[li].Text));
            if (loc.Length > 0) _exch[li].Text = loc;
            _pendingNote = note;
        }
        if (u.Azimuth is int az && Services?.AntennaAz is int now && Math.Abs(YaContest.Radio.Rotators.RotorPlanner.AngDiff(az, now)) > 5) Toast($"{u.Call}: l'antenna era a {az}°, ora è a {now}° (tasto destro sull'elenco per girarla)");
    }

    /// <summary>La riga «Da finire» sotto i campi: gli ultimi, e quanti altri ce ne sono.</summary>
    void ShowTodo()
    {
        var list = _s.UnfinishedList ? _session?.Unfinished : null;
        _todoDrawn = list;
        if (_session is { Engine.Group: not null } s) { var op = TodoOf(s); list = list?.Where(u => u.Operator.Equals(op, StringComparison.OrdinalIgnoreCase)).ToList(); }
        _todoBar.Children.Clear();
        _todoBar.IsVisible = list is { Count: > 0 };
        if (list is not { Count: > 0 }) return;
        var head = Ui.Text("Da finire:", 12, false, "YaMuted"); head.Margin = new Thickness(0, 0, 6, 0); head.VerticalAlignment = VerticalAlignment.Center;
        _todoBar.Children.Add(head);
        foreach (var x in list.Take(TodoShown))
        {
            var u = x;
            var b = new Button { Content = Ui.Text(u.Text, 12, true, "YaMult", true), Padding = new Thickness(6, 1), Margin = new Thickness(0, 1, 4, 1), Focusable = false };
            b.Res(Button.BackgroundProperty, "YaBg"); b.Res(Button.BorderBrushProperty, "YaBorder"); b.BorderThickness = new Thickness(1);
            ToolTip.SetTip(b, System.FormattableString.Invariant($"{u.TimeUtc:HH:mm} UTC · {u.FreqKHz:0.0} kHz {u.Mode}") + (u.Azimuth is int a ? $" · antenna a {a}°" : "")
                + "\nClic: radio e campi come allora, col numero nuovo · tasto destro: antenna, togli");
            b.Click += (_, _) => TakeUp(u);
            b.ContextRequested += (_, e) => { e.Handled = true; TodoMenu(b, u); };
            _todoBar.Children.Add(b);
        }
        if (list.Count <= TodoShown) return;
        var more = new Button { Content = Ui.Text($"altri {list.Count - TodoShown} ▾", 12), Padding = new Thickness(6, 1), Margin = new Thickness(0, 1, 4, 1), Focusable = false };
        more.Click += (_, _) =>
        {
            var menu = new ContextMenu();
            foreach (var x in list.Skip(TodoShown)) { var u = x; var it = new MenuItem { Header = $"{u.Text}   {u.TimeUtc:HH:mm} UTC" }; it.Click += (_, _) => TakeUp(u); menu.Items.Add(it); }
            menu.Open(more);
        };
        _todoBar.Children.Add(more);
    }

    void TodoMenu(Control at, UnfinishedQso u)
    {
        var menu = new ContextMenu();
        if (u.Azimuth is int az && Services?.HasRotor == true)
        {
            var turn = new MenuItem { Header = $"Gira l'antenna a {az}°" }; turn.Click += (_, _) => Services?.RotateTo(az); menu.Items.Add(turn);
        }
        var del = new MenuItem { Header = "Togli dall'elenco" };
        del.Click += (_, _) => { if (_session is { } s) SaveTodo(UnfinishedQsos.Remove(s.Unfinished, u.Call, u.Band, u.Operator)); };
        menu.Items.Add(del);
        menu.Open(at);
    }
}
