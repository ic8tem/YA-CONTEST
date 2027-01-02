// YA-CONTEST — GPL-3.0-or-later
// Aiuto › Segnala un problema… (e il pulsante nell'avviso di errore imprevisto): poche domande, il testo esatto, e la pagina delle
// segnalazioni di GitHub già compilata. Il file di diagnosi si crea e si guarda qui; lo allega a mano solo chi vuole.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using YaContest.Core.Report;

namespace YaContest.App;

public sealed class ProblemWindow : Window
{
    readonly MainWindow _w;
    readonly StackPanel _diag = new() { Spacing = 6 };

    public ProblemWindow(MainWindow w, Exception? error = null)
    {
        _w = w; var s = w.Settings;
        Title = "Segnala un problema"; Width = 680; Height = 720; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var p = new ProblemReport
        {
            Version = AppServices.Version, System = Untested.SystemText, OwnLocator = s.Station.Locator, Contest = w.Session?.Def.Id ?? "",
            Radio = s.RigType switch { "none" => "", "rigctld" => "con rigctld", "ip-trx-ctrl" => "remota (IP-TRX-CTRL)", _ => w.Services?.RigNameNow ?? "" },
            Error = error == null ? "" : Untested.Scrub(ProblemReport.ErrorSummary(error)),
        };
        var doing = Untested.Box(60, ProblemReport.MaxField, "per esempio: in RUN in CW, ho premuto F2 dopo il nominativo");
        var what = Untested.Box(60, ProblemReport.MaxField, error == null ? "che cosa hai visto, e che cosa ti aspettavi" : "facoltativo: l'errore è già scritto qui sotto");
        var again = new ComboBox { ItemsSource = new[] { "non so", "sì", "no" }, SelectedIndex = 0, MinWidth = 120 };
        var call = Untested.Box(0, 15, "facoltativo: lo scrivi solo se vuoi che si veda");
        var preview = Untested.Preview(170);
        var msg = Untested.Wrapped("", 12, true, "YaMult1");
        var go = new Button { Content = "Apri la pagina di GitHub" };
        var copy = new Button { Content = "Copia il testo" };
        var close = new Button { Content = "Chiudi", IsCancel = true };

        void Fill()
        {
            p.Doing = Untested.Scrub(doing.Text); p.Happened = Untested.Scrub(what.Text); p.Again = again.SelectedItem as string ?? ""; p.Call = call.Text ?? "";
            go.IsEnabled = copy.IsEnabled = p.Ready;
            preview.Text = p.Ready ? p.Title() + "\n\n" + p.Body() : "";
            msg.Text = !p.Ready ? "Scrivi che cosa è successo." : p.Page().Paste ? "Il testo è lungo: viene copiato, e nella pagina di GitHub lo incolli tu (Ctrl+V)." : "";
        }
        foreach (var t in new[] { doing, what, call }) t.TextChanged += (_, _) => Fill();
        again.SelectionChanged += (_, _) => Fill();
        go.Click += async (_, _) =>
        {
            var (url, paste) = p.Page();
            if (paste && !await Untested.CopyAsync(this, p.Body())) { msg.Text = "Non riesco a copiare il testo: accorcialo un po'."; return; }
            msg.Text = !await Untested.OpenAsync(this, url) ? "Il browser non si apre: copia il testo e vai tu su " + GitHubPage.Repo + "/issues"
                : paste ? "Pagina aperta nel browser e testo copiato: incollalo al posto della riga «Incolla qui», poi premi «Create»."
                : "Pagina aperta nel browser: rileggi e premi «Create». Finché non lo fai non parte niente.";
        };
        copy.Click += async (_, _) => msg.Text = await Untested.CopyAsync(this, p.Title() + "\n\n" + p.Body()) ? "Testo copiato." : "Non riesco a copiare il testo.";
        close.Click += (_, _) => Close();

        var make = new Button { Content = "Crea il file di diagnosi…", HorizontalAlignment = HorizontalAlignment.Left };
        make.Click += async (_, _) => { make.IsEnabled = false; try { await DiagnosisAsync(); } finally { make.IsEnabled = true; } };
        _diag.Children.Add(Untested.Wrapped("File di diagnosi (facoltativo)", 12, true));
        _diag.Children.Add(Untested.Wrapped("Aiuta a capire il problema, ma dentro restano nominativi, messaggi trasmessi e buona parte delle impostazioni. Il programma lo salva sul tuo PC e basta. Se lo alleghi alla pagina di GitHub lo può scaricare chiunque.", 12, false, "YaMuted"));
        _diag.Children.Add(make);

        var body = new StackPanel
        {
            Margin = new Thickness(16), Spacing = 8,
            Children =
            {
                Ui.Text("Che cosa stavi facendo?", 12), doing, Ui.Text("Che cosa è successo?", 12), what, Ui.Text("Succede di nuovo se riprovi?", 12), again, Ui.Text("Nominativo", 12), call,
                Ui.Text("Ecco il testo esatto, tutto qui:", 12, true), preview,
                Untested.Wrapped("GitHub è PUBBLICO: questo testo lo può leggere chiunque, accanto al nome del tuo account GitHub. L'account serve ed è gratuito. Password, e-mail, percorsi e locatore si tolgono da soli, ma rileggi quello che hai scritto.", 12),
                _diag,
            },
        };
        var foot = new StackPanel { Margin = new Thickness(16, 6, 16, 14), Spacing = 8, Children = { msg, Untested.Buttons(close, copy, go) } };
        var dp = new DockPanel(); DockPanel.SetDock(foot, Dock.Bottom); dp.Children.Add(foot); dp.Children.Add(new ScrollViewer { Content = body });
        Content = dp;
        Fill();
    }

    /// <summary>Crea lo zip come dal menu Aiuto e fa vedere che cosa c'è dentro, file per file.</summary>
    async Task DiagnosisAsync()
    {
        if (_w.Services is not { } sv || await sv.CreateDiagnosticReportAsync(this) is not { } path) return;
        while (_diag.Children.Count > 3) _diag.Children.RemoveAt(3);
        try
        {
            var files = await Task.Run(() => DiagnosticZip.Read(path));
            var text = Untested.Preview(200);
            var pick = new ComboBox { ItemsSource = files.Select(f => $"{f.Name} ({Math.Max(1, f.Bytes / 1024)} KB)").ToList(), HorizontalAlignment = HorizontalAlignment.Stretch };
            pick.SelectionChanged += (_, _) => text.Text = pick.SelectedIndex >= 0 ? files[pick.SelectedIndex].Text : "";
            var open = new Button { Content = "Apri la cartella del file", HorizontalAlignment = HorizontalAlignment.Left };
            open.Click += (_, _) => _w.OpenFolderPublic(Path.GetDirectoryName(path)!);
            _diag.Children.Add(Untested.Wrapped("Salvato: " + path)); _diag.Children.Add(Ui.Text("Ecco che cosa contiene:", 12)); _diag.Children.Add(pick); _diag.Children.Add(text);
            _diag.Children.Add(Untested.Wrapped("Per allegarlo trascina il file nella pagina di GitHub. Se dentro c'è qualcosa che non vuoi far leggere a tutti, non allegarlo.", 12, true));
            _diag.Children.Add(open);
            pick.SelectedIndex = files.Count > 0 ? 0 : -1;
        }
        catch (Exception ex) { Diagnostics.Write("Diagnosi", ex); _diag.Children.Add(Untested.Wrapped("File salvato, ma non riesco a mostrarne il contenuto: " + ErrorText.Of(ex))); }
    }
}
