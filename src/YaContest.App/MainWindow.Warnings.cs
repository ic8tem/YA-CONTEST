// YA-CONTEST — GPL-3.0-or-later
// Rapporto vero (Alt+V, Alt+Maiusc+V), riga «modo o banda non ammessi» sotto i campi, conto alla rovescia di fine gara.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public partial class MainWindow
{
    // ------------------------------------------------------------------ rapporto vero: una cifra e si torna dov'era il cursore
    (TextBox Rst, TextBox From, int Caret)? _rstBack;

    /// <summary>Alt+V: nel rapporto ricevuto (con Maiusc in quello inviato) con la seconda cifra selezionata, «2» fa 52.</summary>
    void EditRst(bool sent)
    {
        LeaveLine();
        int i = _session == null ? -1 : _session.Engine.FieldsFor(CallText, _exch.Select(t => t.Text ?? "").ToArray()).ToList().FindIndex(f => f.Kind == "rst");
        var box = sent ? _sentRstBox : i >= 0 && i < _exch.Count ? _exch[i] : null;
        if (box == null) { Toast("In questo contest non si riceve il rapporto"); return; }
        var now = FocusManager?.GetFocusedElement() as TextBox;
        var from = _rstBack is { } b && now == b.Rst ? (b.From, b.Caret) : now != null && now != box && (now == _call || _exch.Contains(now)) ? (now, now.CaretIndex) : (_call, CallText.Length);
        box.Focus();
        var (a, z) = EntryFocus.Selection(true, box.Text);
        box.CaretIndex = z; box.SelectionStart = a; box.SelectionEnd = z;
        _rstBack = (box, from.Item1, from.Item2);
    }

    /// <summary>Invio, Spazio o Tab nel rapporto aperto così: il cursore torna dov'era. Falso se ci si è arrivati in un altro modo.</summary>
    bool RstDone(TextBox tb)
    {
        var back = _rstBack; _rstBack = null;
        if (back is not { } b || b.Rst != tb) return false;
        if (b.From == _call && _s.FreeEntry) { StayInLine(); return true; }
        b.From.Focus();
        b.From.SelectionStart = b.From.SelectionEnd = b.From.CaretIndex = Math.Min(b.Caret, (b.From.Text ?? "").Length);
        return true;
    }

    // ------------------------------------------------------------------ modo o banda che il contest non ammette
    readonly TextBlock _ruleText = Ui.Text("", 13, true, "YaMult");
    readonly Border _ruleBar = new() { IsVisible = false, BorderThickness = new Thickness(2), Padding = new Thickness(8, 2), CornerRadius = new CornerRadius(3) };

    Control RuleBar()
    {
        _ruleText.TextWrapping = TextWrapping.Wrap;
        _ruleBar.Child = _ruleText; _ruleBar.Res(Border.BorderBrushProperty, "YaMult");
        ToolTip.SetTip(_ruleBar, "Dal regolamento di questo contest, per la banda e il modo della radio. È solo un avviso: il QSO si registra lo stesso. Quelli di WSJT-X in un modo non ammesso invece non entrano nel log");
        return _ruleBar;
    }

    string? RuleNow() => _s.RuleBanner && _session is { Def.IsStationLog: false } s ? s.Engine.NotAllowed(CurrentBand, _mode, DateTime.UtcNow) : null;

    void ShowRule()
    {
        var t = RuleNow() is { } r ? $"⚠ {BandTimes.Name(CurrentBand)} {_mode}: {r}" : _s.RuleBanner && _session is { } s && OwnCallRuleNow(s) is { } own ? "⚠ " + own : null;
        _ruleBar.IsVisible = t != null;
        var n = _ruleNote;
        if (t != null) _ruleText.Text = t + (RuleNow() != null && n.Band == CurrentBand && n.Mode == _mode && DateTime.UtcNow < n.Until ? " · " + n.Text : "");
    }

    (string Text, string Band, Mode Mode, DateTime Until) _ruleNote;

    /// <summary>QSO di WSJT-X non entrato nel log. Se la riga sotto i campi dice già che il modo non è ammesso lo si aggiunge lì: mai due avvisi.</summary>
    public bool RefusedInRuleBar(Qso q, string from)
    {
        if (q.Band != CurrentBand || q.Mode != _mode || RuleNow() == null) return false;
        _ruleNote = ($"{q.Call} non registrato, resta nel log di {from}", q.Band, q.Mode, DateTime.UtcNow.AddSeconds(20));
        ShowRule(); Avalonia.Threading.DispatcherTimer.RunOnce(ShowRule, TimeSpan.FromSeconds(20.5));
        return true;
    }

    // ------------------------------------------------------------------ fine della gara
    readonly TextBlock _endNote = Ui.Text("", 13, true, "YaBarText");

    void ShowEnd(DateTime now)
    {
        if (ContestSession.LateCountsZero != _s.LateZero) { ContestSession.LateCountsZero = _s.LateZero; _session?.Rescore(); }
        var text = _s.LateZero ? _session?.End?.Text(now, CurrentBand) ?? "" : "";
        Note(_endNote, text, text == ContestEnd.Over ? "mult1" : "orange",
            "Fine della gara secondo il regolamento e l'orologio del PC. I QSO fatti dopo restano nel log ma valgono 0; l'inizio si corregge in Ore di attività (Ctrl+O)");
    }
}
