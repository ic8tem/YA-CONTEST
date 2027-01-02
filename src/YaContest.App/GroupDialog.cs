// YA-CONTEST — GPL-3.0-or-later
// Gli operatori di un log dove ognuno usa il suo nominativo (IAC in gruppo): nominativo, locatore, potenza e quello che va nel suo file EDI.
// In cima le regole da sapere prima di cominciare: sono avvisi, decide l'operatore.
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Contest;
using YaContest.Core.Geo;

namespace YaContest.App;

public sealed class GroupDialog : FormDialog
{
    sealed record Line(GroupOperator? Old, int Qsos, TextBox Call, TextBox Loc, TextBox Watt, TextBox Name, TextBox Mail, TextBox Club, ComboBox Note);

    readonly Settings _s;
    readonly ContestSession _ses;
    readonly ContestHeader _h;
    readonly List<Line> _lines = new();
    readonly Grid _grid = new() { ColumnDefinitions = new ColumnDefinitions("104,84,58,*,*,70,112,34") };
    readonly TextBlock _warn = Ui.Text("", 12, true, "YaMult");
    readonly List<string> _notes;
    /// <summary>Nominativi corretti (vecchio → nuovo) di chi c'era già, anche senza QSO: può averne da finire, o essere di turno su un altro PC.</summary>
    public Dictionary<string, string> Renamed { get; } = new(StringComparer.OrdinalIgnoreCase);

    public GroupDialog(Settings s, ContestSession ses, OwnCallRule rule) : base("Operatori, ognuno col suo nominativo — " + ses.Def.Name, 900, 520)
    {
        _s = s; _ses = ses; _h = s.HeaderFor(ses.Def.Id);
        var sub = ses.Def.Rules?.Submission;
        _notes = (sub?.Remarks ?? new()).Prepend("—").ToList();
        if (rule.GroupNotes.Count > 0) { var t = Wide(Ui.Text("Prima di cominciare in gruppo:\n" + string.Join("\n", rule.GroupNotes.Select(x => "• " + x)), 12)); t.TextWrapping = TextWrapping.Wrap; t.Margin = new Thickness(0, 0, 0, 8); }
        var how = Wide(Ui.Text("Ogni operatore ha i suoi doppi, i suoi punti e il suo file EDI. Quello che lasci vuoto in Locatore e Watt è come per il titolare del log." + (sub?.ClubNote.Length > 0 ? $" PClub è il {sub.ClubNote}." : ""), 12, false, "YaMuted"));
        how.TextWrapping = TextWrapping.Wrap; how.Margin = new Thickness(0, 0, 0, 6);
        Wide(_grid);
        _grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        int c = 0; foreach (var head in new[] { "Nominativo", "Locatore", "Watt", "Nome", "E-mail", "PClub", "Note EDI" }) Put(Ui.Text(head, 12, true), 0, c++);
        var me = s.HeaderForLog(ses.Def.Id);
        Add(null, me.Call, me.Locator, me.PowerW, me.Name, me.Email, me.Club, me.EdiRemark);
        foreach (var g in _h.Group) Add(g, g.Call, g.Locator, g.PowerW, g.Name, g.Email, g.Club, g.Remark);
        var add = Wide(new Button { Content = "Aggiungi un operatore", Margin = new Thickness(0, 8, 0, 0) });
        add.Click += (_, _) => { Add(new GroupOperator(), "", "", null, "", "", "", ""); _lines[^1].Call.Focus(); };
        Wide(_warn).TextWrapping = TextWrapping.Wrap; _warn.Margin = new Thickness(0, 8, 0, 0);
        Warn();
    }

    void Put(Control c, int row, int col) { c.Margin = new Thickness(0, 2, 6, 2); Grid.SetRow(c, row); Grid.SetColumn(c, col); _grid.Children.Add(c); }

    void Add(GroupOperator? g, string call, string loc, double? watt, string name, string mail, string club, string note)
    {
        int row = _grid.RowDefinitions.Count; _grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        int n = g == null || g.Call.Length == 0 ? 0 : _ses.LogOf(g.Call).Count;
        var l = new Line(g, n, Tb(call, true), Tb(loc, true), Tb(watt is > 0 and double w ? w.ToString("0.##", CultureInfo.CurrentCulture) : ""), Tb(name), Tb(mail), Tb(club, true), new ComboBox { ItemsSource = _notes, SelectedIndex = Math.Max(0, _notes.FindIndex(x => x.Equals(note, StringComparison.OrdinalIgnoreCase))), HorizontalAlignment = HorizontalAlignment.Stretch });
        if (g == null)
        {
            l.Call.IsEnabled = l.Loc.IsEnabled = false;
            ToolTip.SetTip(l.Call, "Il titolare del log: si cambia in Dati e categoria di questo contest");
        }
        int c = 0; foreach (var x in new Control[] { l.Call, l.Loc, l.Watt, l.Name, l.Mail, l.Club, l.Note }) { x.MinWidth = 0; Put(x, row, c++); }
        ToolTip.SetTip(l.Note, "Sottocategoria scritta nelle note [Remarks] del suo file EDI");
        if (g != null)
        {
            var del = new Button { Content = "✕", Padding = new Thickness(6, 2), IsEnabled = n == 0 };
            ToolTip.SetTip(del, "Toglie l'operatore"); Put(del, row, c);
            del.Click += (_, _) => { _lines.Remove(l); foreach (var x in _grid.Children.Where(x => Grid.GetRow(x) == row).ToList()) _grid.Children.Remove(x); Warn(); };
        }
        foreach (var t in new[] { l.Call, l.Club }) t.TextChanged += (_, _) => Warn();
        _lines.Add(l);
    }

    static string V(TextBox t) => (t.Text ?? "").Trim();
    static string U(TextBox t) => V(t).ToUpperInvariant();
    static double? Num(TextBox t) => V(t).Length == 0 ? 0 : double.TryParse(V(t).Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var v) ? v : null;

    /// <summary>Cose che il regolamento non vuole: si dicono, non fermano.</summary>
    void Warn()
    {
        var w = new List<string>(); var pat = _ses.Def.Rules?.Submission?.ClubPattern ?? "";
        foreach (var l in _lines)
        {
            if (l.Old?.Unknown == true) w.Add(l.Old.Call == "?" ? $"{l.Qsos} QSO arrivati senza operatore: al posto di «?» scrivi il nominativo di chi li ha fatti." : $"{l.Old.Call}: arrivato coi suoi QSO, qui non era dichiarato. Controlla nominativo e locatore, poi OK.");
            if (OwnCalls.SuffixWarning(_ses.Def, U(l.Call)) is { } bad) w.Add($"{U(l.Call)}: {bad}.");
            if (pat.Length > 0 && U(l.Club).Length > 0 && !System.Text.RegularExpressions.Regex.IsMatch(U(l.Club), pat)) w.Add($"{U(l.Call)}: PClub «{U(l.Club)}» non è un {_ses.Def.Rules!.Submission!.ClubNote}.");
        }
        _warn.Text = string.Join("\n", w.Select(x => "⚠ " + x)); _warn.IsVisible = w.Count > 0;
    }

    protected override string? Check()
    {
        foreach (var l in _lines)
        {
            var c = U(l.Call);
            if (c.Length == 0) { if (l.Qsos > 0) return "Un operatore che ha QSO nel log è rimasto senza nominativo: riscrivilo."; continue; }   // riga aggiunta e lasciata vuota
            if (c == "?" && l.Old is { Unknown: true, Call: "?" }) continue;   // può restare da completare
            if (c.Length < 3 || !c.Any(char.IsDigit) || !c.Any(char.IsLetter) || c.Any(x => !(char.IsLetterOrDigit(x) || x == '/'))) return $"«{c}» non è un nominativo.";
            // uno sconosciuto può risultare uno di quelli che ci sono già: i QSO passano a lui
            if (l.Old?.Unknown != true && _lines.Count(x => x.Old?.Unknown != true && U(x.Call) == c) > 1) return $"{c} c'è due volte.";
            var loc = U(l.Loc);
            if (loc.Length > 0 && (loc.Length < 6 || !Locator.IsValid(loc))) return $"{c}: «{loc}» non è un locatore di 6 caratteri, es. JN70CN.";
            if (Num(l.Watt) == null) return $"{c}: scrivi i watt con un numero, es. 50 o 2,5.";
        }
        return null;
    }

    protected override void Apply()
    {
        string Note(Line l) => l.Note.SelectedIndex > 0 ? _notes[l.Note.SelectedIndex] : "";
        _h.Group.Clear();
        foreach (var l in _lines)
        {
            var w = Num(l.Watt);
            if (l.Old is not { } g)
            {
                _h.Name = V(l.Name); _h.Email = V(l.Mail); _h.Club = U(l.Club); _h.EdiRemark = Note(l);
                if (w > 0) _h.PowerW = w;
                continue;
            }
            var c = U(l.Call); if (c.Length == 0) continue;
            if (g.Call.Length > 0 && (g.Was.Count > 0 || !g.Call.Equals(c, StringComparison.OrdinalIgnoreCase))) { Renamed[g.Call] = c; g.Was.Clear(); }   // corretto: i QSO già fatti lo seguono
            if (g.Unknown && _lines.Any(x => x != l && U(x.Call) == c && (x.Old?.Unknown != true || _h.Operator(c) != null))) continue;
            g.Unknown = c == "?";
            if (g.Call.Length > 0 && _h.OnAir.Equals(g.Call, StringComparison.OrdinalIgnoreCase)) _h.OnAir = c;
            g.Call = c; g.Locator = U(l.Loc); g.PowerW = w > 0 ? w : null; g.Name = V(l.Name); g.Email = V(l.Mail); g.Club = U(l.Club); g.Remark = Note(l);
            _h.Group.Add(g);
        }
        if (_h.Operator(_h.OnAir) == null) _h.OnAir = "";
        _s.Save();
    }
}
