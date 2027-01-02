// YA-CONTEST — GPL-3.0-or-later
// File › Prepara i log EDI per l'invio: scrive subito un file EDI per banda nella cartella proposta (o in quella
// scelta), li controlla e mostra il riepilogo per banda e le segnalazioni, prima gli errori. Un clic su una
// segnalazione seleziona il QSO nel log; la finestra resta aperta mentre si corregge e «Ricontrolla» riscrive tutto. Un file corretto a
// mano non si riscrive senza averlo chiesto.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Export;

namespace YaContest.App;

public sealed class EdiPackageWindow : Window
{
    readonly MainWindow _w;
    readonly AppServices _svc;
    string _dir;
    readonly TextBox _dirBox = new() { IsReadOnly = true };
    readonly TextBlock _status = Ui.Text("", 12), _errors = Ui.Text("", 12);
    readonly SubmissionPanel _send;
    readonly StackPanel _sectionBar = new() { Orientation = Orientation.Horizontal, Spacing = 10, IsVisible = false };
    readonly TextBlock _sectionText = Ui.Text("", 12, true);
    readonly StackPanel _ops = new() { Spacing = 4 };
    readonly WrapPanel _who = new() { IsVisible = false };
    string _call = "";
    readonly Grid _summary = new() { Margin = new Thickness(0, 4) };
    readonly ListBox _list = new() { MinHeight = 120 };

    static readonly IBrush ErrBrush = new SolidColorBrush(Color.Parse("#E5484D"));

    public EdiPackageWindow(MainWindow w, AppServices svc)
    {
        _w = w; _svc = svc; _dir = svc.DefaultEdiFolder(); _send = new SubmissionPanel(this, t => _w.Toast(t));
        _status.TextWrapping = _errors.TextWrapping = TextWrapping.Wrap;
        Title = "Log EDI per l'invio"; Width = 1040; Height = 740; MinWidth = 800; MinHeight = 460; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");

        var change = new Button { Content = "Cambia cartella…" };
        change.Click += async (_, _) =>
        {
            var f = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella per i log EDI (uno per banda)") });
            if (f.FirstOrDefault()?.TryGetLocalPath() is { } d) { _dir = d; Rebuild(); }
        };
        // la casella prende il posto che resta: con un percorso lungo il pulsante non deve uscire dalla finestra
        var top = new DockPanel(); var lab = Ui.Text("Cartella:", 12, true); lab.VerticalAlignment = VerticalAlignment.Center; lab.Margin = new Thickness(0, 0, 8, 0); change.Margin = new Thickness(8, 0, 0, 0);
        DockPanel.SetDock(lab, Dock.Left); DockPanel.SetDock(change, Dock.Right); top.Children.Add(lab); top.Children.Add(change); top.Children.Add(_dirBox);

        var header = new Button { Content = "Dati e categoria di questo contest…" };
        header.Click += (_, _) => _w.OpenContestHeader(Rebuild);
        _sectionText.Foreground = ErrBrush; _sectionText.TextWrapping = TextWrapping.Wrap; _sectionText.MaxWidth = 640;
        _sectionBar.Children.Add(_sectionText); _sectionBar.Children.Add(header);

        _list.SelectionChanged += (_, _) =>
        {
            if (_list.SelectedItem is ListBoxItem { Tag: long id } && !_w.SelectQso(id)) _w.Toast("QSO non trovato nel log");
        };

        var again = new Button { Content = "Ricontrolla e riscrivi" };
        again.Click += (_, _) => Rebuild(true);
        var open = new Button { Content = "Apri cartella" };
        open.Click += (_, _) => _w.OpenFolderPublic(_dir);
        var hdr2 = new Button { Content = "Dati e categoria…" };
        hdr2.Click += (_, _) => _w.OpenContestHeader(Rebuild);
        var bands = new Button { Content = "Stazione per banda…" };
        ToolTip.SetTip(bands, "Potenza, antenna, altezza e radio di ogni banda, per l'intestazione dei file");
        bands.Click += async (_, _) => await _svc.EditBandStationsAsync(this, Rebuild);
        var close = new Button { Content = "Chiudi", IsCancel = true };
        close.Click += (_, _) => Close();
        var btns = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        btns.Children.Add(hdr2); btns.Children.Add(bands); btns.Children.Add(again); btns.Children.Add(open); btns.Children.Add(_w.SubmittedButton()); btns.Children.Add(close);

        var head = new StackPanel { Spacing = 8, Margin = new Thickness(0, 0, 12, 0) };   // posto per la barra di scorrimento
        head.Children.Add(top); head.Children.Add(_status); head.Children.Add(_who); head.Children.Add(_sectionBar); head.Children.Add(new ScrollViewer { Content = _summary, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled }); head.Children.Add(_ops); head.Children.Add(_errors); head.Children.Add(_send);
        var dp = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(btns, Dock.Bottom); btns.Margin = new Thickness(0, 8, 0, 0); dp.Children.Add(btns);
        // finestra bassa: scorre la parte sopra, e alle segnalazioni resta sempre il loro posto
        var up = new ScrollViewer { Content = head, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
        SizeChanged += (_, e) => up.MaxHeight = Math.Max(120, e.NewSize.Height - 280);
        DockPanel.SetDock(up, Dock.Top); dp.Children.Add(up);
        var found = Ui.Text("Segnalazioni (clic = seleziona il QSO nel log)", 12, true); found.Margin = new Thickness(0, 8, 0, 4); DockPanel.SetDock(found, Dock.Top); dp.Children.Add(found);
        dp.Children.Add(_list);
        Content = dp;
        Opened += (_, _) => Rebuild();
    }

    /// <summary>Rifà i file dal log attuale, li scrive nella cartella e ricontrolla.</summary>
    public void Rebuild() => Rebuild(false);

    bool _busy;

    /// <param name="askAgain">Chiede di nuovo anche per i file corretti a mano già tenuti.</param>
    async void Rebuild(bool askAgain)
    {
        if (_busy) return;   // c'è già la domanda su un file
        _dirBox.Text = _dir;
        List<EdiPackage> all;
        try { all = _svc.BuildEdiPackages(); }
        catch (Exception ex) { Diagnostics.Write("Log EDI", ex); _status.Text = "Preparazione non riuscita: " + ErrorText.Of(ex); return; }
        var p = all.FirstOrDefault(x => x.Call.Equals(_call, StringComparison.OrdinalIgnoreCase)) ?? all.FirstOrDefault();
        if (p == null) { _status.Text = "Nessun contest aperto."; return; }
        Title = "Log EDI per l'invio — " + p.Title;
        FillWho(all, p);
        if (p.Files.Count == 0) { _status.Text = "Nessun QSO nel log: non c'è niente da inviare."; Fill(p); return; }
        try
        {
            _busy = true;
            var (written, kept) = await AppServices.WriteEdiAsync(this, all, _dir, report: true, askAgain); int n = written.Count;
            int Count(EdiSeverity s) => all.Sum(x => x.Findings.Count(f => f.Severity == s));
            int e = Count(EdiSeverity.Error), w = Count(EdiSeverity.Warning);
            _status.Text = (all.Count > 1 ? $"Scritti {n} file EDI di {all.Count} operatori, ognuno col suo nominativo, e un rapporto per ciascuno: ognuno manda i suoi. "
                    : $"Scritti {n} file EDI{(n > 0 ? $" ({string.Join(", ", written.OrderBy(x => x))})" : "")} e il rapporto {p.ReportName}. ")
                + (e == 0 && w == 0 ? "Nessun problema trovato: pronti per l'invio." : $"{e} errori e {w} avvisi da guardare prima dell'invio.")
                + (kept.Count > 0 ? $"\nTenuti i tuoi, cambiati a mano: {string.Join(", ", kept)}. Il controllo è sul log, non su quei file. «Ricontrolla e riscrivi» chiede di nuovo." : "");
        }
        catch (Exception ex) { Diagnostics.Write("Log EDI", ex); _status.Text = $"Scrittura in {_dir} non riuscita: {ErrorText.Of(ex)}"; }
        finally { _busy = false; }
        Fill(p);
    }

    /// <summary>Un pulsante per ogni operatore coi suoi errori, e la sottocategoria da scrivere nelle note del suo file.</summary>
    void FillWho(List<EdiPackage> all, EdiPackage now)
    {
        _who.Children.Clear();
        void Put(Control c) { c.Margin = new Thickness(0, 0, 8, 4); c.VerticalAlignment = VerticalAlignment.Center; _who.Children.Add(c); }
        if (all.Count > 1)
        {
            Put(Ui.Text("File di:", 12, true));
            foreach (var x in all)
            {
                var p = x; int e = p.Findings.Count(f => f.Severity == EdiSeverity.Error);
                var b = new RadioButton { GroupName = "edi-op", IsChecked = p == now, Content = $"{p.Call} ({p.Summaries.Sum(s => s.Qsos)} QSO{(e == 0 ? "" : e == 1 ? ", 1 errore" : $", {e} errori")})" };
                if (e > 0) b.Foreground = ErrBrush;
                b.IsCheckedChanged += (_, _) => { if (b.IsChecked == true && !p.Call.Equals(_call, StringComparison.OrdinalIgnoreCase)) { _call = p.Call; Rebuild(); } };
                Put(b);
            }
        }
        if (_w.Session?.OwnCalls != null) { var b = new Button { Content = "Operatori…" }; ToolTip.SetTip(b, "Nominativo, locatore, potenza e dati di ogni operatore"); b.Click += (_, _) => _w.OpenGroup(Rebuild); Put(b); }
        if (now.Submission?.Remarks is { Count: > 0 } notes)
        {
            var box = new ComboBox { ItemsSource = notes.Prepend("—").ToList(), FontSize = 12, MinHeight = 0, Padding = new Thickness(6, 1) };
            box.SelectedIndex = 1 + notes.FindIndex(x => x.Equals(now.Remark, StringComparison.OrdinalIgnoreCase));
            ToolTip.SetTip(box, "Sottocategoria, scritta nelle note [Remarks] del file");
            box.SelectionChanged += (_, _) => { if (box.SelectedIndex >= 0) _svc.SetEdiRemark(now.Call, box.SelectedIndex == 0 ? "" : notes[box.SelectedIndex - 1], Rebuild); };
            Put(Ui.Text("Sottocategoria nelle note:", 12)); Put(box);
        }
        _who.IsVisible = _who.Children.Count > 0;
    }

    /// <summary>Scelta della sezione di una banda: nei Trofei ARI chi è in 01 a 144 è in 03 a 432. Null se il regolamento non ne ha.</summary>
    Control? SectionBox(EdiPackage p, EdiBandSummary s)
    {
        if (_w.Session is not { } ses || EdiSections.For(ses.Def, s.Band) is not { Count: > 0 } cats || !p.BandSections.TryGetValue(s.Band, out var now)) return null;
        var box = new ComboBox { FontSize = 12, MaxWidth = 250, MinHeight = 0, Padding = new Thickness(6, 1), Margin = new Thickness(0, 1, 16, 1) };
        box.ItemsSource = new[] { now.Chosen ? Lang.T("come il contest") : s.Section }.Concat(cats.Select(c => $"{EdiSections.Code(c, s.Band)} – {c.Label}")).ToList();
        box.SelectedIndex = now.Chosen ? 1 + cats.FindIndex(c => c.Id == now.Id) : 0;
        if (p.SectionMissing) box.Foreground = ErrBrush;
        ToolTip.SetTip(box, "Sezione scritta nel file di questa banda. La prima voce segue la sezione scelta per il contest.");
        box.SelectionChanged += (_, _) => { if (box.SelectedIndex >= 0) _svc.SetEdiSection(p.Call, s.Band, box.SelectedIndex == 0 ? "" : cats[box.SelectedIndex - 1].Id, Rebuild); };
        return box;
    }

    /// <summary>Operatori del file diversi da chi ha fatto i QSO: una riga per banda, col pulsante che li sistema. Niente cambia da solo.</summary>
    void FillOperators(EdiPackage p)
    {
        _ops.Children.Clear();
        foreach (var (band, (who, chosen)) in p.Operators)
        {
            if (who.Same && !chosen) continue;
            var line = new DockPanel();
            void Btn(string t, string tip, string ops)
            {
                var b = new Button { Content = t, FontSize = 11, Padding = new Thickness(8, 1), Margin = new Thickness(6, 0, 0, 0) };
                ToolTip.SetTip(b, tip); b.Click += (_, _) => _svc.SetEdiOperators(band, ops, Rebuild);
                DockPanel.SetDock(b, Dock.Right); line.Children.Add(b);
            }
            if (chosen) Btn("Elenco della stazione", "Torna all'elenco scritto in «Dati e categoria»", "");
            if (!who.Same) Btn("Usa chi ha fatto i QSO", "Scrive nel file di questa banda: " + who.Proposal, who.Proposal);
            var t = Ui.Text($"Operatori {EdiWriter.PBandName(band)}: " + (who.Same ? string.Join(", ", who.Listed) + " (scelti per questa banda)" : who.Text()), 12); t.TextWrapping = TextWrapping.Wrap;
            line.Children.Add(t); _ops.Children.Add(line);
        }
    }

    void Fill(EdiPackage p)
    {
        FillOperators(p);
        _sectionBar.IsVisible = p.SectionMissing;
        _sectionText.Text = $"Sezione del regolamento non scelta: nei file c'è «{p.Section}» di ripiego. Sceglila prima di inviare.";

        _errors.IsVisible = p.NotCounted > 0;
        _errors.Text = p.NotCounted == 1 ? "1 QSO segnato «Non contare» esce come ERROR: 0 punti, restano ora e numero inviato." : $"{p.NotCounted} QSO segnati «Non contare» escono come ERROR: 0 punti, restano ora e numero inviato.";
        _send.Show(p.Submission, p.DeadlineUtc, p.RulesUrl, p.RobotDeadline, p.SendBy.Count > 0);
        // riepilogo per banda
        _summary.Children.Clear(); _summary.RowDefinitions.Clear(); _summary.ColumnDefinitions.Clear();
        string[] heads = { "Banda", "File", "QSO", "Doppi", "Punti", "Punteggio", "ODX", "Sezione", "Categoria", "Errori", "Avvisi" };
        // la scadenza di ogni banda sta accanto al nome della banda, dove si vede anche nella finestra stretta
        int by0 = p.SendBy.Count > 0 ? 1 : 0;
        if (by0 > 0) heads = heads.Take(1).Append("Entro il").Concat(heads.Skip(1)).ToArray();
        foreach (var _ in heads) _summary.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        void Cell(int r, int c, string t, bool bold = false, IBrush? fg = null) => Put(r, c == 0 ? 0 : c + by0, t, bold, fg);
        void Put(int r, int c, string t, bool bold = false, IBrush? fg = null)
        {
            var tb = Ui.Text(t, 12, bold); tb.Margin = new Thickness(0, 1, 16, 1);
            if (fg != null) tb.Foreground = fg;
            Grid.SetRow(tb, r); Grid.SetColumn(tb, c); _summary.Children.Add(tb);
        }
        _summary.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int c = 0; c < heads.Length; c++) Put(0, c, heads[c], true);
        int row = 1;
        foreach (var s in p.Summaries)
        {
            _summary.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Cell(row, 0, s.PBand); Cell(row, 1, p.FileNames.GetValueOrDefault(s.Band, "")); Cell(row, 2, s.Qsos.ToString()); Cell(row, 3, s.Dupes.ToString());
            Cell(row, 4, s.Points.ToString("N0")); Cell(row, 5, s.ClaimedScore.ToString("N0"));
            Cell(row, 6, s.OdxKm > 0 ? $"{s.OdxCall} {s.OdxWwl} {s.OdxKm} km" : "");
            if (SectionBox(p, s) is { } box) { Grid.SetRow(box, row); Grid.SetColumn(box, 7 + by0); _summary.Children.Add(box); }
            else Cell(row, 7, s.Section, false, p.SectionMissing ? ErrBrush : null);
            Cell(row, 8, p.Category);
            Cell(row, 9, s.Errors.ToString(), s.Errors > 0, s.Errors > 0 ? ErrBrush : null); Cell(row, 10, s.Warnings.ToString());
            if (p.SendBy.TryGetValue(s.Band, out var by) && by != default)
                Put(row, 1, by.Deadline is DateTime d ? d.ToString("dd/MM/yyyy") + (by.Robot is DateOnly r && r != DateOnly.FromDateTime(d) ? $" (sito {r:dd/MM})" : "") : $"{by.Robot:dd/MM/yyyy}", true, by.Deadline < DateTime.UtcNow ? ErrBrush : null);
            row++;
        }

        // segnalazioni per banda, prima gli errori
        var items = new List<ListBoxItem>();
        if (p.Findings.Count == 0) items.Add(new ListBoxItem { Content = Ui.Text("Nessun problema trovato.", 13), IsEnabled = false });
        foreach (var g in p.Findings.GroupBy(f => f.Band))
        {
            int e = g.Count(x => x.Severity == EdiSeverity.Error), w = g.Count(x => x.Severity == EdiSeverity.Warning);
            items.Add(new ListBoxItem { IsEnabled = false, Content = Ui.Text((g.Key == "tutte" ? "Tutte le bande" : EdiWriter.PBandName(g.Key)) + $" — {e} errori, {w} avvisi", 13, true), Margin = new Thickness(0, 6, 0, 0) });
            foreach (var f in g)
            {
                var sev = Ui.Text(f.SeverityText, 12, f.Severity == EdiSeverity.Error, f.Severity == EdiSeverity.Warning ? "YaMult" : f.Severity == EdiSeverity.Info ? "YaMuted" : "YaText");
                if (f.Severity == EdiSeverity.Error) sev.Foreground = ErrBrush;
                sev.Width = 64;
                var when = Ui.Text(f.Time is DateTime t ? t.ToString("dd/MM HH:mm") : "", 12, false, "YaText", mono: true); when.Width = 92;
                var call = Ui.Text(f.Call, 12, true, "YaText", mono: true); call.Width = 110;
                var msg = Ui.Text(f.Message, 12); msg.TextWrapping = TextWrapping.Wrap;
                var line = new DockPanel();
                foreach (var c in new Control[] { sev, when, call }) { DockPanel.SetDock(c, Dock.Left); line.Children.Add(c); }
                line.Children.Add(msg);
                var it = new ListBoxItem { Content = line, Padding = new Thickness(8, 2) };
                if (f.QsoId is long id) { it.Tag = id; ToolTip.SetTip(it, "Clic: seleziona il QSO nel log (doppio clic sul log per modificarlo)"); }
                items.Add(it);
            }
        }
        _list.ItemsSource = items;
    }
}
