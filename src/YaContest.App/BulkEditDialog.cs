// YA-CONTEST — GPL-3.0-or-later
// «Correggi i QSO scelti»: la stessa correzione su tutti, con sotto che cosa succede al log prima di farla (BulkEdit). Un Annulla solo.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class BulkEditDialog : FormDialog
{
    const string Same = "(resta com'è)";
    readonly MainWindow _w; readonly ContestSession _s; readonly List<long> _ids;
    readonly TextBox _min; readonly TextBox? _op; readonly ComboBox? _ops; readonly ComboBox _mode, _band;
    readonly TextBlock _text = new() { TextWrapping = TextWrapping.Wrap, FontSize = 13, Margin = new Thickness(0, 12, 0, 0) };
    readonly DispatcherTimer _wait = new() { Interval = TimeSpan.FromMilliseconds(300) };
    string _shown = "";

    /// <summary>I QSO corretti, già nel log.</summary>
    public IReadOnlyList<Qso> Done { get; private set; } = Array.Empty<Qso>();

    public BulkEditDialog(MainWindow w, ContestSession s, List<long> ids) : base("Correggi più QSO insieme", 640, 560)
    {
        _w = w; _s = s; _ids = ids;
        OkButton.Content = "Correggi"; OkButton.Width = 120;
        var want = ids.ToHashSet(); var qsos = s.Log.Where(q => want.Contains(q.Id)).OrderBy(q => q.TimeUtc).ToList();
        var head = qsos.Count == 0 ? "" : qsos.Count == 1 ? $"1 QSO scelto: {qsos[0].Call} delle {qsos[0].TimeUtc:HH:mm}"
            : $"{qsos.Count} QSO scelti: da {qsos[0].Call} delle {qsos[0].TimeUtc:dd/MM HH:mm} a {qsos[^1].Call} delle {qsos[^1].TimeUtc:dd/MM HH:mm}";
        int others = qsos.Count(q => w.Services?.OtherStationOf(q) != null);
        if (others > 0) head += others == 1 ? ". Uno l'ha registrato un'altra postazione: la correzione arriva anche lì" : $". {others} li hanno registrati altre postazioni: la correzione arriva anche lì";
        var ht = Ui.Text(head, 13, true); ht.TextWrapping = TextWrapping.Wrap; ht.Margin = new Thickness(0, 0, 0, 8); Wide(ht);
        _min = Row("Ora: aggiungi o togli minuti", Tb(""), "Orologio avanti di un'ora: −60. Indietro di 5 minuti: 5. Vuoto: l'ora resta com'è.");
        if (s.Engine.Group is { } g) _ops = Row("Operatore", Combo(g.Calls.Prepend(Same), Same), "Di chi sono questi QSO.");
        else _op = Row("Operatore", Tb("", true), "Vuoto: resta com'è.");
        _mode = Row("Modo", Combo(MainWindow.AllContestModes(s.Def).Concat(qsos.Select(q => q.Mode)).Distinct().Select(m => m.ToString()).Prepend(Same), Same), "Il rapporto di serie segue il modo: 599 ↔ 59.");
        _band = Row("Banda", Combo(s.Def.Bands.Concat(qsos.Select(q => q.Band)).Distinct().Prepend(Same), Same), "La frequenza esatta non si sa più: resta solo la banda.");
        _text.Res(TextBlock.ForegroundProperty, "YaText"); Wide(_text);
        _wait.Tick += (_, _) => { _wait.Stop(); ShowLook(); };
        void Soon() { _wait.Stop(); _wait.Start(); }
        _min.TextChanged += (_, _) => Soon();
        if (_op != null) _op.TextChanged += (_, _) => Soon();
        foreach (var c in new[] { _ops, _mode, _band }) if (c != null) c.SelectionChanged += (_, _) => Soon();
        void LogMoved() => Dispatcher.UIThread.Post(Soon);   // un QSO dalla rete: i conti vanno rifatti
        s.Changed += LogMoved;
        Closed += (_, _) => { s.Changed -= LogMoved; _wait.Stop(); };
        Opened += (_, _) => { ShowLook(); _min.Focus(); };
    }

    static string? Picked(ComboBox? c) => c?.SelectedItem is string s && s != Same ? s : null;

    BulkChange? Change() => BulkEdit.Minutes(_min.Text) is not int m ? null
        : new(m, _ops != null ? Picked(_ops) : (_op!.Text ?? "").Trim() is { Length: > 0 } o ? o : null, Picked(_mode) is { } md ? Enum.Parse<Mode>(md) : null, Picked(_band));

    const string BadMinutes = "Minuti non validi: scrivi un numero, −60 per tornare indietro di un'ora.";

    (string Text, BulkPreview? P) Look()
    {
        if (Change() is not { } c) return (BadMinutes, null);
        if (c.Empty) return ("Scegli che cosa cambiare: qui compare quello che succede al log, prima di farlo.", null);
        try
        {
            var p = BulkEdit.Preview(_s.Engine, _s.Log, _s.Qtcs, _s.Score.Score, _ids, c, _w.Services?.RulesCategory(_s) ?? "", _s.StartOverrideUtc);
            return (p.Text(YaContest.Core.Lang.Culture), p);
        }
        catch (Exception ex) { Diagnostics.Write("Correzione di più QSO", ex); return ("Non riesco a fare i conti: " + ErrorText.Of(ex), null); }
    }

    void ShowLook() => _text.Text = _shown = Look().Text;

    protected override string? Check()
    {
        if (!ReferenceEquals(_s, _w.Session)) return "È stato aperto un altro log: chiudi e riscegli i QSO.";
        var (text, p) = Look();
        if (p == null) return Change() is { Empty: true } ? "Non hai scelto che cosa cambiare." : text;
        if (p.Changed.Count == 0) return "Con questa correzione non cambia niente.";
        // OK premuto prima di vedere i conti, o con un log appena cambiato
        if (text != _shown) { _text.Text = _shown = text; return "Guarda qui sopra che cosa cambia, poi premi di nuovo «Correggi»."; }
        try { Done = _s.UpdateMany(p.Changed); }
        catch (Exception ex) { Diagnostics.Write("Correzione di più QSO", ex); return "Non riesco a scrivere nel log: " + ErrorText.Of(ex) + ". Nessun QSO è cambiato."; }
        return Done.Count > 0 ? null : "Il log è in sola lettura: nessun QSO è cambiato.";
    }

    protected override void Apply() { }   // già fatto nel controllo: se il log non si lascia scrivere la finestra resta aperta
}
