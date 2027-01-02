// YA-CONTEST — GPL-3.0-or-later
// «Mai provato dal vivo» accanto ad apparati e funzioni (elenco in data/mai-provati.json) e la finestra «Per me funziona / non funziona»,
// che apre nel browser la pagina di GitHub già compilata. Il programma non manda niente.
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Report;

namespace YaContest.App;

static class Untested
{
    static UntestedList? _list;
    public static UntestedList List => _list ??= UntestedList.Load(Path.Combine(AppContext.BaseDirectory, "data", "mai-provati.json"));

    /// <summary>La scritta con la riga «che cosa controllare» e il pulsante. Segue gli elenchi in <paramref name="on"/>; senza niente da dire non occupa posto.</summary>
    public static Control Note(Settings s, Func<string?> id, params ComboBox[] on)
    {
        UntestedItem? item = null;
        var t = Ui.Text("", 11, false, "YaMult1"); t.TextWrapping = TextWrapping.Wrap;
        var b = new Button { Content = "Per me funziona / non funziona…", FontSize = 11, HorizontalAlignment = HorizontalAlignment.Left };
        ToolTip.SetTip(b, "Prepara una conferma da mandare su GitHub: prima vedi il testo, e decidi tu.\nQueste scritte si tolgono da Aiuto › Mai provato dal vivo…");
        var sp = new StackPanel { Spacing = 3, Margin = new Thickness(0, 2, 0, 4), Children = { t, b } };
        void Show()
        {
            item = s.UntestedNotes ? List.Find(id()) : null;
            sp.IsVisible = item != null;
            if (item != null) t.Text = "⚠ Mai provato dal vivo. La prima volta: " + item.Check;
        }
        b.Click += (_, _) => { if (item != null && TopLevel.GetTopLevel(b) is Window w) new OutcomeWindow(item, s).Show(w); };
        foreach (var c in on) c.SelectionChanged += (_, _) => Show();
        Show();
        return sp;
    }

    /// <summary>La stessa scritta sotto una riga di una finestra di impostazioni (FormDialog.Row).</summary>
    public static void Attach(Control c, Settings s, Func<string?> id, params ComboBox[] on) => (c.Parent as Panel)?.Children.Add(Note(s, id, on));

    /// <summary>La voce dello spettro della radio secondo la marca.</summary>
    public static string PanRig(string rig) => rig.Contains("Kenwood", StringComparison.OrdinalIgnoreCase) ? "pan-rig-kenwood" : rig.Contains("Yaesu", StringComparison.OrdinalIgnoreCase) ? "pan-rig-yaesu" : "pan-rig-icom";

    /// <summary>Le voci che riguardano questa stazione, secondo le impostazioni salvate.</summary>
    public static List<UntestedItem> InUse(Settings s, string rig)
    {
        var ids = new List<string>();
        if (s.RigType != "none") ids.Add("radio-protezioni");
        if (s.RigType == "ip-trx-ctrl" || s.RigType is "icom-lan" or "kenwood-lan" && s.RigLanAudio) ids.Add("radio-" + s.RigType);
        if (rig.Contains("9700")) ids.Add("radio-ic9700-main");
        if (s.PanSource == Settings.PanSourceRig) ids.Add(PanRig(s.RigType == "kenwood-lan" ? "Kenwood" : rig)); else ids.Add("pan-" + s.PanSource);
        if (s.PanIfTap) ids.Add("pan-if-tap");
        ids.Add("ampli-" + s.AmpType);
        if (s.AmpType == "spe") ids.Add("ampli-spe-accensione");
        foreach (var r in (s.Rotors ?? new()).Where(r => r.Enabled)) { ids.Add("rotore-" + r.Type); if (r.Ramp && r.TakesSpeed) ids.Add("rotore-rampa"); }
        if (s.So2rDevice != "none") ids.Add("so2r-" + s.So2rDevice);
        if (s.AntennasOn && s.AntennaAux) ids.Add("so2r-antenne");
        if (s.MultiOpEnabled) ids.Add("multi-op");
        if (s.QLog?.Enabled == true) ids.Add("qlog");
        if (OperatingSystem.IsWindows() && !OperatingSystem.IsWindowsVersionAtLeast(6, 2)) ids.Add("windows-7");
        return ids.Distinct().Select(List.Find).Where(i => i != null).Select(i => i!).ToList();
    }

    public static string SystemText => PublicText.SystemName(OperatingSystem.IsWindows(), OperatingSystem.IsMacOS(), Environment.OSVersion.Version,
        RuntimeInformation.OSDescription, RuntimeInformation.OSArchitecture.ToString());

    /// <summary>Via dal testo anche le password e le chiavi scritte nelle impostazioni, e la cartella personale; il resto lo fa PublicText.</summary>
    public static string Scrub(string? text) => Diagnostics.Detail.Scrub(text ?? "");

    // ---- pezzi comuni alle due finestre
    public static TextBlock Wrapped(string text, double size = 12, bool bold = false, string color = "YaText")
    {
        var t = Ui.Text(text, size, bold, color); t.TextWrapping = TextWrapping.Wrap; return t;
    }

    public static TextBox Box(double height, int max, string? hint = null) => new()
    {
        AcceptsReturn = height > 40, TextWrapping = height > 40 ? TextWrapping.Wrap : TextWrapping.NoWrap, MinHeight = height, MaxHeight = Math.Max(height, 120), MaxLength = max, Watermark = hint,
    };

    public static TextBox Preview(double height) => new() { IsReadOnly = true, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontFamily = Ui.Mono, FontSize = 12, Height = height };

    public static StackPanel Buttons(params Button[] bs)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        foreach (var b in bs) sp.Children.Add(b);
        return sp;
    }

    /// <summary>Apre la pagina nel browser; falso se non si può.</summary>
    public static async Task<bool> OpenAsync(Window w, string url)
    {
        try { return await w.Launcher.LaunchUriAsync(new Uri(url)); }
        catch (Exception ex) { Diagnostics.Write("Pagina di GitHub", ex); return false; }
    }

    public static async Task<bool> CopyAsync(Window w, string text)
    {
        try { if (w.Clipboard is not { } c) return false; await c.SetTextAsync(text); return true; }
        catch (Exception ex) { Diagnostics.Write("Appunti", ex); return false; }
    }
}

/// <summary>«Per me funziona / non funziona»: poche risposte, il testo esatto, e la pagina di GitHub che diventa una pull request.</summary>
public sealed class OutcomeWindow : Window
{
    public OutcomeWindow(UntestedItem item, Settings s)
    {
        Title = "Com'è andata"; Width = 620; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var c = new Confirmation(item, DateTime.UtcNow, Confirmation.NewToken()) { Version = AppServices.Version, System = Untested.SystemText, OwnLocator = s.Station.Locator };

        var yes = new RadioButton { Content = "Per me funziona", GroupName = "esito" };
        var no = new RadioButton { Content = "Per me non funziona", GroupName = "esito" };
        var model = Untested.Box(0, Confirmation.MaxModel, "facoltativo: modello esatto e versione del firmware");
        var notes = Untested.Box(70, Confirmation.MaxNotes, "facoltativo: che cosa hai provato e che cosa hai visto");
        var call = Untested.Box(0, 15, "facoltativo: lo scrivi solo se vuoi che si veda");
        var preview = Untested.Preview(190);
        var msg = Untested.Wrapped("", 12, true, "YaMult1");
        var go = new Button { Content = "Apri la pagina di GitHub", IsEnabled = false };
        var copy = new Button { Content = "Copia il testo", IsEnabled = false };
        var close = new Button { Content = "Chiudi", IsCancel = true };

        void Fill()
        {
            bool chosen = yes.IsChecked == true || no.IsChecked == true;
            c.Works = yes.IsChecked == true; c.Model = Untested.Scrub(model.Text); c.Notes = Untested.Scrub(notes.Text); c.Call = call.Text ?? "";
            bool fits = GitHubPage.Fits(c.Url());
            preview.Text = chosen ? c.Text() : "";
            msg.Text = !chosen ? "Scegli prima come è andata." : !fits ? "Il testo è troppo lungo per la pagina di GitHub: accorcia le note."
                : !string.IsNullOrWhiteSpace(call.Text) && PublicText.CallOrEmpty(call.Text).Length == 0 ? "Questo non sembra un nominativo: non viene scritto." : "";
            go.IsEnabled = chosen && fits; copy.IsEnabled = chosen;
        }
        yes.IsCheckedChanged += (_, _) => Fill(); no.IsCheckedChanged += (_, _) => Fill();
        foreach (var t in new[] { model, notes, call }) t.TextChanged += (_, _) => Fill();
        go.Click += async (_, _) => msg.Text = await Untested.OpenAsync(this, c.Url())
            ? "Pagina aperta nel browser. Lì premi «Propose changes» e poi «Create pull request»: finché non lo fai non parte niente."
            : "Il browser non si apre: copia il testo e vai tu su " + GitHubPage.Repo;
        copy.Click += async (_, _) => msg.Text = await Untested.CopyAsync(this, c.Text()) ? "Testo copiato." : "Non riesco a copiare il testo.";
        close.Click += (_, _) => Close();

        Content = new ScrollViewer
        {
            Content = new StackPanel
            {
                Margin = new Thickness(16), Spacing = 8,
                Children =
                {
                    Untested.Wrapped(item.Name, 15, true), Untested.Wrapped("Da controllare: " + item.Check, 12, false, "YaMuted"),
                    yes, no,
                    Ui.Text("Modello", 12), model, Ui.Text("Note", 12), notes, Ui.Text("Nominativo", 12), call,
                    Ui.Text("Ecco il testo esatto, tutto qui:", 12, true), preview,
                    Untested.Wrapped("GitHub è PUBBLICO: questo testo lo può leggere chiunque, accanto al nome del tuo account GitHub. L'account serve ed è gratuito. Password, e-mail, percorsi e locatore si tolgono da soli, ma rileggi le note.", 12),
                    msg, Untested.Buttons(close, copy, go),
                },
            },
        };
        Fill();
    }
}

/// <summary>Aiuto › Mai provato dal vivo…: tutte le voci, prima quelle di questa stazione, e la casella che toglie le scritte.</summary>
public sealed class UntestedWindow : Window
{
    public UntestedWindow(Settings s, string rig)
    {
        Title = "Mai provato dal vivo"; Width = 760; Height = 640; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var list = new StackPanel { Spacing = 8, Margin = new Thickness(16, 8) };
        void Group(string title, IEnumerable<UntestedItem> items)
        {
            list.Children.Add(Ui.Text(title, 14, true));
            foreach (var i in items)
            {
                var b = new Button { Content = "Com'è andata…", FontSize = 12, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(10, 0, 0, 0) };
                b.Click += (_, _) => new OutcomeWindow(i, s).Show(this);
                var row = new DockPanel(); DockPanel.SetDock(b, Dock.Right); row.Children.Add(b);
                row.Children.Add(new StackPanel { Spacing = 1, Children = { Untested.Wrapped(i.Name, 13), Untested.Wrapped(i.Check, 11, false, "YaMuted") } });
                list.Children.Add(row);
            }
        }
        var here = Untested.InUse(s, rig);
        if (here.Count > 0) Group("Nella tua stazione", here);
        var rest = Untested.List.All.Where(i => i.Untested && !here.Contains(i)).ToList();
        foreach (var g in rest.GroupBy(i => i.Group)) Group(g.Key, g);
        if (here.Count + rest.Count == 0) list.Children.Add(Untested.Wrapped("Nessuna voce: tutto quello che era in elenco è stato confermato.", 13));

        var on = new CheckBox { Content = "Scrivi «mai provato dal vivo» accanto a queste voci nelle impostazioni", IsChecked = s.UntestedNotes };
        on.IsCheckedChanged += (_, _) => { s.UntestedNotes = on.IsChecked == true; s.Save(); };
        var close = new Button { Content = "Chiudi", IsCancel = true }; close.Click += (_, _) => Close();
        var foot = new DockPanel { Margin = new Thickness(16, 8, 16, 14) }; DockPanel.SetDock(close, Dock.Right); foot.Children.Add(close); foot.Children.Add(on);
        var head = Untested.Wrapped("Queste funzioni sono scritte secondo i documenti e provate solo con apparati simulati. Se ne usi una, racconta com'è andata: quando arriva una conferma la scritta si toglie.", 12);
        head.Margin = new Thickness(16, 14, 16, 4);
        var dp = new DockPanel();
        DockPanel.SetDock(head, Dock.Top); dp.Children.Add(head); DockPanel.SetDock(foot, Dock.Bottom); dp.Children.Add(foot);
        dp.Children.Add(new ScrollViewer { Content = list });
        Content = dp;
    }
}
