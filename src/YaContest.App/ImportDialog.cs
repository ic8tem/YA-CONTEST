// YA-CONTEST — GPL-3.0-or-later
// File › Importa › Log: prima un riepilogo di tutti i file scelti (quanti QSO, date, nominativo, avvisi), poi una copia del log accanto
// all'originale e tutto insieme nel log. Un solo Annulla li toglie tutti, anche alle altre postazioni in rete.
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Data;

namespace YaContest.App;

public sealed class ImportDialog : Window
{
    public ImportDialog(IReadOnlyList<LogImport> files, string log)
    {
        Title = "Importa nel log aperto"; Width = 600; MaxHeight = 720; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Spacing = 6, Margin = new Thickness(0, 0, 12, 0) };
        void T(string t, bool bold = false, string color = "YaText", double top = 0) { var b = Ui.Text(t, 13, bold, color); b.TextWrapping = TextWrapping.Wrap; b.Margin = new Thickness(0, top, 0, 0); sp.Children.Add(b); }
        foreach (var f in files)
        {
            T(f.File + (f.Contest.Length > 0 ? " — " + f.Contest : ""), true, "YaText", f == files[0] ? 0 : 10);
            T("Nominativo: " + (f.Call.Length > 0 ? f.Call : "non scritto nel file"));
            if (f.Dates.Length > 0) T("Date: " + f.Dates);
            T($"QSO nuovi: {f.New.Count}   Già nel log: {f.Qsos.Count - f.New.Count}", true);
            if (f.Qtcs.Count > 0) T($"QTC nuovi: {f.NewQtcs.Count}   Già nel log: {f.Qtcs.Count - f.NewQtcs.Count}", true);
            if (f.Errors > 0) T($"Righe ERROR lasciate fuori: {f.Errors}.", false, "YaMuted");
            foreach (var w in f.Warnings) T("⚠ " + w, true, "YaMult");
        }
        T($"Entrano in {log}. Prima si fa una copia del log accanto all'originale; dopo, «Annulla l'ultima modifica» li toglie tutti insieme.", false, "YaMuted", 10);
        int n = files.Sum(f => f.New.Count), t = files.Sum(f => f.NewQtcs.Count); bool warn = files.Any(f => f.Warnings.Count > 0);
        // con un avviso Invio non importa: prima si legge
        var yes = new Button { Content = t > 0 ? $"Importa {n} QSO e {t} QTC" : $"Importa {n} QSO", IsEnabled = n + t > 0, IsDefault = !warn };
        var no = new Button { Content = "Annulla", IsCancel = true, IsDefault = warn };
        yes.Click += (_, _) => Close(true); no.Click += (_, _) => Close(false);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
        row.Children.Add(yes); row.Children.Add(no);
        var dp = new DockPanel { Margin = new Thickness(16) };
        DockPanel.SetDock(row, Dock.Bottom); dp.Children.Add(row);
        dp.Children.Add(new ScrollViewer { Content = sp, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled });
        Content = dp;
    }
}

public sealed partial class AppServices
{
    public async Task ImportAsync()
    {
        if (_w.Session == null || _w.Refused()) return;
        var files = await _w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = Lang.T("Importa log Cabrillo, ADIF o EDI nel contest aperto"), AllowMultiple = true,   // gli EDI sono uno per banda
            FileTypeFilter = new[] { new FilePickerFileType("Cabrillo / ADIF / EDI") { Patterns = new[] { "*.log", "*.cbr", "*.txt", "*.adi", "*.adif", "*.edi", "*.EDI" } } },
        });
        await ImportFilesAsync(files.Select(f => f.TryGetLocalPath()).OfType<string>().ToList());
    }

    /// <summary>Importa log Cabrillo (QSO e, nel WAE, QTC), ADIF o EDI nel contest aperto; quello che c'è già non si ripete.</summary>
    public async Task ImportFilesAsync(IReadOnlyList<string> paths)
    {
        var s = _w.Session;
        if (s == null || paths.Count == 0 || _w.Refused()) return;
        try
        {
            var files = new List<LogImport>();
            foreach (var path in paths)
            {
                var text = await File.ReadAllTextAsync(path);
                if (EdiImport.IsEdi(text)) text = await File.ReadAllTextAsync(path, Encoding.Latin1);
                files.Add(LogImport.Prepare(s.Engine, _s.Station, s.Log, s.Qtcs, path, text, RulesCategory(s), s.StartOverrideUtc, s.OwnCalls == null ? null : s.Operators, s.OperatorKey()));
            }
            if (!await new ImportDialog(files, Path.GetFileName(s.FilePath)).ShowDialog<bool>(_w)) return;
            if (_w.Session != s || _w.Refused()) return;   // nel frattempo può essere stato aperto un altro log
            var copy = s.CopyBeforeImport();   // se non riesce non si importa niente
            if (files.Where(f => f.NewOperator.Length > 0).ToList() is { Count: > 0 } fresh)
            {
                var h = _s.HeaderFor(s.Def.Id);
                foreach (var f in fresh) if (h.Operator(f.NewOperator) == null) h.Group.Add(new GroupOperator { Call = f.NewOperator, Locator = f.Locator });
                _s.Save(); _w.ApplyHeader(() => { });
                if (_w.Session is not { } again || again.Def != s.Def) return;
                s = again;   // il log si è riaperto col nuovo operatore
            }
            var (add, addT) = LogImport.ToAdd(s.Def, s.Log, s.Qtcs, files, s.OperatorKey());
            s.Import(add, addT);
            // le altre postazioni li ricevono subito, come quelli registrati a mano (i QTC partono da soli)
            foreach (var q in add) try { _link?.PublishAdd(q); } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); break; }
            var ask = YaContest.Core.Contest.CodeQuestion.Pending(s.Engine, add);
            _w.Toast((ask.Length > 0 ? ask + ". " : "") + $"Importati {add.Count} QSO{(addT.Count > 0 ? $" e {addT.Count} QTC" : "")}. «Annulla l'ultima modifica» li toglie tutti insieme{(copy.Length > 0 ? "; copia del log di prima: " + Path.GetFileName(copy) : "")}");
        }
        catch (Exception ex) { Diagnostics.Write("Importazione", ex); _w.Toast("Importazione non riuscita: " + ErrorText.Of(ex)); }
    }
}
