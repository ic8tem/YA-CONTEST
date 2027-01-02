// YA-CONTEST — GPL-3.0-or-later
// Importa › file EDI: anteprima con quanti QSO sono nuovi e quanti ci sono già, e gli avvisi (altro contest, altro nominativo). Si uniscono
// solo col pulsante; dopo, l'annullamento li toglie tutti insieme.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Data;
using YaContest.Core.Export;

namespace YaContest.App;

public sealed class EdiImportDialog : Window
{
    public EdiImportDialog(EdiImport r, string file)
    {
        Title = "Importa un file EDI"; Width = 560; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner; CanResize = false;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        void T(string t, bool bold = false, string color = "YaText") { var b = Ui.Text(t, 13, bold, color); b.TextWrapping = TextWrapping.Wrap; sp.Children.Add(b); }
        T($"{file}: {r.Call}, {(r.Contest.Length > 0 ? r.Contest : "contest senza nome")}{(r.Band.Length > 0 ? ", " + EdiWriter.PBandName(r.Band) : "")}");
        T($"QSO nuovi: {r.New.Count}   Già nel log: {r.Present}", true);
        T($"Già nel log = stessa stazione, stessa banda, entro {EdiImport.NearMinutes} minuti. Quelli del log non cambiano." + (r.Errors > 0 ? $" Righe ERROR lasciate fuori: {r.Errors}." : ""), false, "YaMuted");
        foreach (var w in r.Warnings) T("⚠ " + w, true, "YaMult");
        // con un avviso Invio non unisce: prima si legge
        var yes = new Button { Content = $"Unisci {r.New.Count} QSO", IsEnabled = r.New.Count > 0, IsDefault = r.Warnings.Count == 0 };
        var no = new Button { Content = "Annulla", IsCancel = true, IsDefault = r.Warnings.Count > 0 };
        yes.Click += (_, _) => Close(true); no.Click += (_, _) => Close(false);
        var b = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        b.Children.Add(yes); b.Children.Add(no); sp.Children.Add(b);
        Content = sp;
    }
}

public sealed partial class AppServices
{
    async Task ImportEdiAsync(ContestSession s, string text, string file)
    {
        var r = EdiImport.Prepare(s.Engine, _s.Station, s.Log, text, RulesCategory(s), s.StartOverrideUtc);
        if (!await new EdiImportDialog(r, file).ShowDialog<bool>(_w)) return;
        if (_w.Session != s || _w.Refused()) return;   // nel frattempo può essere stato aperto un altro log
        // l'anteprima può essere rimasta aperta mentre arrivavano altri QSO
        if (r.NewOperator.Length > 0)
        {
            var h = _s.HeaderFor(s.Def.Id);
            if (h.Operator(r.NewOperator) == null) h.Group.Add(new GroupOperator { Call = r.NewOperator, Locator = r.Locator });
            _s.Save(); _w.ApplyHeader(() => { });
            if (_w.Session is not { } again || again.Def != s.Def) return;
            s = again;   // il log si è riaperto col nuovo operatore
        }
        var g = s.Engine.Group;
        var add = EdiImport.NotNear(s.Def, s.Log, r.New, g == null ? null : g.Of);
        s.AddRange(add);
        foreach (var q in add) try { _link?.PublishAdd(q); } catch (Exception ex) { Diagnostics.Write("Multi-op", ex); break; }
        _w.Toast($"Importati {add.Count} QSO da {file}. «Annulla l'ultima modifica» li toglie tutti insieme");
    }
}
