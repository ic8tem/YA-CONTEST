// YA-CONTEST — GPL-3.0-or-later
// «Bande di questa postazione»: quali bande si possono usare da questo PC. La prima volta si apre da sola, poi dal menu Impostazioni.
// Chiusa senza rispondere non cambia niente (tutte le bande) e si ripresenta al prossimo avvio. Logica in YaContest.Core.Model.StationBands.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed class StationBandsWindow : Window
{
    readonly Dictionary<string, CheckBox> _boxes = new();
    readonly CheckBox _module = new() { Content = "Apri da solo il modulo VHF (chat ON4KST, aerei) nei contest che usano una di queste bande da 50 MHz in su" };
    readonly TextBlock _note = Ui.Text("", 12, false, "YaDupe");
    readonly Button _ok = new() { Content = "Va bene", IsDefault = true, MinWidth = 110, HorizontalContentAlignment = HorizontalAlignment.Center };

    /// <summary>Le bande scelte; null = chiusa senza rispondere.</summary>
    public List<string>? Result { get; private set; }
    public bool OpenModule => _module.IsChecked == true;

    public StationBandsWindow(IEnumerable<string> ticked, bool openModule, bool firstTime)
    {
        Title = "Bande di questa postazione"; Width = 700; SizeToContent = SizeToContent.Height; CanResize = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner; FontFamily = Ui.Sans;
        this.Res(BackgroundProperty, "YaPanel");
        var on = ticked.ToHashSet(StringComparer.OrdinalIgnoreCase);

        var body = new StackPanel { Margin = new Thickness(20, 16), Spacing = 12 };
        body.Children.Add(Ui.Text("Quali bande puoi usare da questo PC?", 19, true));
        body.Children.Add(Wrapped((!firstTime ? "" : on.Count == StationBands.Everything.Count ? "Sono segnate tutte: togli quelle che non usi. " : "Ho già segnato quelle che risultano dai tuoi log recenti e dalla radio: controllale. ")
            + "Le altre non si vedono più fra i pulsanti, gli avvisi degli spot e le tabelle, ma non si bloccano: se la radio ci va, il programma la segue e registra. Punteggio, log ed esportazioni non cambiano."));

        var quick = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        void Quick(string text, IReadOnlyCollection<string> bands, bool value = true)
        {
            var b = new Button { Content = text };
            b.Click += (_, _) => { foreach (var n in bands) _boxes[n].IsChecked = value; };
            quick.Children.Add(b);
        }
        Quick("Tutte HF", (IReadOnlyCollection<string>)StationBands.Hf); Quick("Tutte VHF e oltre", (IReadOnlyCollection<string>)StationBands.Vhf);
        Quick("Tutte", (IReadOnlyCollection<string>)StationBands.Everything); Quick("Nessuna", (IReadOnlyCollection<string>)StationBands.Everything, false);
        body.Children.Add(quick);

        foreach (var (title, bands) in StationBands.Groups)
        {
            var wrap = new WrapPanel { ItemWidth = 124 };
            foreach (var b in bands)
            {
                var c = _boxes[b] = new CheckBox { Content = StationBands.Label(b), IsChecked = on.Contains(b), MinHeight = 28 };
                c.IsCheckedChanged += (_, _) => Check();
                wrap.Children.Add(c);
            }
            body.Children.Add(new StackPanel { Spacing = 2, Children = { Ui.Text(title, 13, true), wrap } });
        }

        _module.IsChecked = openModule;
        ((TextBlock)(_module.Content = Wrapped((string)_module.Content!, "YaText"))).MaxWidth = 610;
        body.Children.Add(new Border { Child = _module, BorderThickness = new Thickness(0, 1, 0, 0), Padding = new Thickness(0, 8, 0, 0) }.Res(Border.BorderBrushProperty, "YaBorder"));

        var later = new Button { Content = firstTime ? "Più tardi" : "Annulla", IsCancel = true };
        if (firstTime) ToolTip.SetTip(later, "Per ora restano tutte le bande; te lo richiedo al prossimo avvio");
        later.Click += (_, _) => Close();
        _ok.Click += (_, _) => { Result = Ticked(); Close(); };
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, Children = { later, _ok } };
        var foot = new DockPanel();
        DockPanel.SetDock(right, Dock.Right); foot.Children.Add(right);
        _note.TextWrapping = TextWrapping.Wrap; foot.Children.Add(_note);
        body.Children.Add(foot);
        body.Children.Add(Wrapped("Si cambia quando vuoi da Impostazioni › Bande di questa postazione…"));
        Content = body;
        Opened += (_, _) => _ok.Focus();
        Check();
    }

    static TextBlock Wrapped(string s, string color = "YaMuted") { var t = Ui.Text(s, 13, false, color); t.TextWrapping = TextWrapping.Wrap; return t; }

    List<string> Ticked() => StationBands.Sort(_boxes.Where(x => x.Value.IsChecked == true).Select(x => x.Key));

    void Check()
    {
        var t = Ticked();
        _ok.IsEnabled = t.Count > 0; _note.Text = t.Count > 0 ? "" : "Segna almeno una banda.";
        _module.IsEnabled = t.Any(StationBands.IsVhf);
    }
}
