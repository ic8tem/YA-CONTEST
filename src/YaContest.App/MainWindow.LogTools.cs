// YA-CONTEST — GPL-3.0-or-later
// Sopra e dentro il log: «Cerca nel log» (si guarda soltanto: punteggi ed esportazioni usano sempre tutto il log), correzione di molti
// QSO insieme, «Aggiungi un QSO…», e le voci di menu per usarli o nasconderli.
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    // ------------------------------------------------------------------ cerca nel log
    readonly TextBox _find = new() { Watermark = "Cerca nel log: nominativo, banda, modo, ora (14:05), numero (#45)", IsTabStop = false, FontSize = 13, MinHeight = 0, Height = 26, Padding = new Thickness(6, 3) };
    readonly TextBlock _findInfo = Ui.Text("", 12, true, "YaMult");
    readonly Button _findClose = new() { Content = "Tutto il log (Esc)", FontSize = 12, MinHeight = 0, Height = 26, Padding = new Thickness(8, 2), Focusable = false, IsVisible = false };
    const int FindHeight = 30;
    Control? _findBar;
    LogSearch? _search;
    ObservableCollection<LogRow>? _found;
    DispatcherTimer? _findTimer;

    /// <summary>Le righe che si vedono: tutte, o quelle trovate.</summary>
    ObservableCollection<LogRow> Shown => _found ?? _rows;

    Control WithSearch(Control grid)
    {
        var bar = new DockPanel { Height = FindHeight, Margin = new Thickness(4, 0) };
        _findInfo.Margin = new Thickness(8, 0); _findClose.VerticalAlignment = _find.VerticalAlignment = VerticalAlignment.Center;
        DockPanel.SetDock(_findClose, Dock.Right); DockPanel.SetDock(_findInfo, Dock.Right);
        bar.Children.Add(_findClose); bar.Children.Add(_findInfo); bar.Children.Add(_find);
        ToolTip.SetTip(_find, "Più parole insieme, tutte devono tornare: «dl 20 cw 14:» = i tedeschi in CW sui 20 metri fra le 14:00 e le 14:59. Esc torna a tutto il log, senza fermare la trasmissione");
        _find.TextChanged += (_, _) =>
        {
            if (_findTimer == null) { _findTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) }; _findTimer.Tick += (_, _) => ApplySearch(); }
            _findTimer.Stop(); _findTimer.Start();
        };
        // Invio qui non deve registrare né trasmettere niente
        _find.KeyDown += (_, e) => { if (e.Key == Key.Enter) e.Handled = true; };
        _findClose.Click += (_, _) => { CloseSearch(); _call.Focus(); };
        _findBar = bar; bar.IsVisible = _s.LogSearchBox;
        var d = new DockPanel();
        DockPanel.SetDock(bar, Dock.Top); d.Children.Add(bar); d.Children.Add(grid);
        return d;
    }

    bool Found(LogRow r) => r.T is { } t ? _search!.Match(t) : _search!.Match(r.Q);

    void ApplySearch()
    {
        _findTimer?.Stop();
        var was = _found;
        var text = _s.LogSearchBox ? (_find.Text ?? "").Trim() : "";
        if (_session is { } s && text.Length > 0)
        {
            _search = new LogSearch(text, s.Def.Bands.Concat(s.Log.Select(q => q.Band).Distinct()), LogSearch.SerialOf(s.Engine));
            _found = new(_rows.Where(Found));
        }
        else { _search = null; _found = null; }
        if (was == null && _found == null) return;
        _grid.ItemsSource = Shown;
        ShowFound();
        if (Shown.Count > 0) _grid.ScrollIntoView(Shown[^1], null);
    }

    void ShowFound()
    {
        _findInfo.Text = _found == null ? "" : $"{_found.Count} di {_rows.Count}";
        _findClose.IsVisible = _found != null;
    }

    void CloseSearch() { _find.Text = ""; ApplySearch(); }

    /// <summary>Esc nella casella: torna tutto il log e il cursore va al nominativo. La trasmissione in corso non si ferma: per quella serve un altro Esc.</summary>
    bool SearchEsc()
    {
        if (!_find.IsFocused) return false;
        CloseSearch(); _call.Focus();
        if (Services?.Transmitting == true) Toast("Ricerca chiusa. La trasmissione continua: ancora Esc la ferma");
        return true;
    }

    void FocusSearch()
    {
        if (!_s.LogSearchBox) { _s.LogSearchBox = true; _s.Save(); SearchBoxChanged(); }
        _find.Focus(); _find.SelectAll();
    }

    void SearchBoxChanged()
    {
        if (!_s.LogSearchBox) CloseSearch();
        if (_findBar != null) _findBar.IsVisible = _s.LogSearchBox;
        RelayoutNow();   // con le ultime N righe a vista cambia l'altezza del riquadro
    }

    /// <summary>Righe aggiunte in fondo al log: entrano fra le trovate solo se tornano con la ricerca.</summary>
    void FoundAppended(int from)
    {
        if (_found == null) return;
        for (int i = from; i < _rows.Count; i++) if (Found(_rows[i])) _found.Add(_rows[i]);
        ShowFound();
    }

    /// <summary>La tabella si rifà da capo (QSO corretto, o arrivato dalla rete con un'ora di prima): la ricerca e la scelta di molte righe restano.</summary>
    void RowsRebuilt(List<long> chosen)
    {
        if (_found != null) { _found = new(_rows.Where(Found)); _grid.ItemsSource = _found; ShowFound(); }
        if (chosen.Count < 2) return;
        try
        {
            var ids = chosen.ToHashSet();
            foreach (var r in Shown.Where(r => ids.Contains(r.Q.Id)).ToList()) if (!_grid.SelectedItems.Contains(r)) _grid.SelectedItems.Add(r);
        }
        catch (Exception ex) { Diagnostics.Write("Scelta nel log", ex); }   // al più si riscelgono le righe
    }

    // ------------------------------------------------------------------ più righe insieme
    List<LogRow> Chosen() => _grid.SelectedItems.OfType<LogRow>().ToList();
    bool ManyChosen => _grid.SelectedItems.Count > 1;

    /// <summary>Canc e «Non contare» lavorano su una riga sola: con più righe scelte si fermano e lo dicono.</summary>
    bool OneOnly(string what)
    {
        if (!ManyChosen) return false;
        Toast($"{_grid.SelectedItems.Count} righe scelte: {what} una riga per volta. Fai clic su quella giusta");
        return true;
    }

    void ApplyMultiSelect()
    {
        _grid.SelectionMode = _s.LogMultiSelect ? DataGridSelectionMode.Extended : DataGridSelectionMode.Single;
    }

    void CorrectChosen() => CorrectMany(Chosen());

    async void CorrectMany(List<LogRow> rows)
    {
        if (_session is not { } s || Refused()) return;
        var ids = rows.Where(r => r.T == null).Select(r => r.Q.Id).ToList();
        if (ids.Count == 0) { Toast("Scegli prima i QSO nel log: clic sul primo e Maiusc+clic sull'ultimo; Ctrl+clic ne aggiunge o toglie uno"); return; }
        try
        {
            var d = new BulkEditDialog(this, s, ids);
            await d.ShowDialog<bool>(this);
            if (d.Done.Count > 0)
            {
                PublishUpdates(s, d.Done);
                Toast((d.Done.Count == 1 ? "Corretto 1 QSO" : $"Corretti {d.Done.Count} QSO") + ": Ctrl+Maiusc+Z li rimette com'erano, tutti insieme");
            }
        }
        catch (Exception ex) { Diagnostics.Write("Correzione di più QSO", ex); Toast("Correzione non riuscita: " + ErrorText.Of(ex)); }
        _call.Focus();
    }

    readonly Queue<(ContestSession S, long Id)> _toPublish = new();
    bool _publishing;

    /// <summary>
    /// Molti QSO corretti (o rimessi com'erano): alle altre postazioni vanno pochi per volta, a finestra libera, così rete e tastiera non si
    /// fermano. Si manda il QSO com'è nel log in quel momento.
    /// </summary>
    void PublishUpdates(ContestSession s, IEnumerable<Qso> qsos)
    {
        foreach (var q in qsos) _toPublish.Enqueue((s, q.Id));
        if (_publishing || _toPublish.Count == 0) return;
        _publishing = true;
        Dispatcher.UIThread.Post(PublishSome, DispatcherPriority.Background);
    }

    void PublishSome()
    {
        PublishNext(20);
        _publishing = _toPublish.Count > 0;
        if (_publishing) Dispatcher.UIThread.Post(PublishSome, DispatcherPriority.Background);
    }

    void PublishNext(int n)
    {
        Dictionary<long, Qso>? log = null;
        while (n-- > 0 && _toPublish.Count > 0)
        {
            var (s, id) = _toPublish.Dequeue();
            if (!ReferenceEquals(s, _session)) continue;
            log ??= s.Log.ToDictionary(q => q.Id);
            if (log.TryGetValue(id, out var q)) Services?.OnQsoUpdated(q);
        }
    }

    /// <summary>Prima di chiudere o di aprire un altro log: il resto parte subito.</summary>
    void FlushUpdates() => PublishNext(int.MaxValue);

    // ------------------------------------------------------------------ menu
    AddQsoDialog? _addWin;
    MenuItem? _addItem;

    void OpenAddQso()
    {
        if (_session is not { } s) { Toast("Apri prima un contest"); return; }
        if (Refused()) return;
        if (_addWin != null) { _addWin.Activate(); return; }
        _addWin = new AddQsoDialog(this, s);
        _addWin.Closed += (_, _) => { _addWin = null; _call.Focus(); };
        _addWin.Show(this);
    }

    static MenuItem Entry(string h, Action a) { var m = new MenuItem { Header = h }; m.Click += (_, _) => a(); return m; }

    /// <summary>Voci del menu Modifica: cerca, correggi molti QSO, aggiungi un QSO, modo carta, e che cosa usare.</summary>
    object[] LogToolItems()
    {
        static string YN(bool b) => b ? "sì" : "no";
        MenuItem Toggle(Func<string> label, Action flip)
        {
            var it = new MenuItem { Header = label() };
            it.Click += (_, _) => { flip(); _s.Save(); it.Header = label(); };
            it.AttachedToVisualTree += (_, _) => it.Header = label();
            return it;
        }
        _addItem = Entry("Aggiungi un QSO…", OpenAddQso); _paperItem = Entry(PaperLabel(), TogglePaper);
        void Show() => _addItem!.IsVisible = _paperItem!.IsVisible = _s.ManualQsoMenu;
        Show();
        return new object[]
        {
            Entry("Cerca nel log", FocusSearch),
            Entry("Correggi insieme i QSO scelti (ora, operatore, modo, banda)…", CorrectChosen),
            Entry("Correggi insieme tutti i QSO trovati con «Cerca nel log»…", () => { if (_found is { } f) CorrectMany(f.ToList()); else { Toast("Cerca prima i QSO da correggere"); FocusSearch(); } }),
            _addItem, _paperItem,
            new MenuItem
            {
                Header = "Che cosa usare nel log",
                ItemsSource = new object[]
                {
                    Toggle(() => $"Scegliere più righe insieme: {YN(_s.LogMultiSelect)} — cambia", () => { _s.LogMultiSelect = !_s.LogMultiSelect; ApplyMultiSelect(); }),
                    Toggle(() => $"Casella «Cerca nel log»: {YN(_s.LogSearchBox)} — cambia", () => { _s.LogSearchBox = !_s.LogSearchBox; SearchBoxChanged(); }),
                    Toggle(() => $"«Aggiungi un QSO…» e «Modo carta» nel menu: {YN(_s.ManualQsoMenu)} — cambia", () => { _s.ManualQsoMenu = !_s.ManualQsoMenu; Show(); }),
                },
            },
        };
    }
}
