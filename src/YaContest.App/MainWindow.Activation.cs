// YA-CONTEST — GPL-3.0-or-later
// Log «Attivazione»: quanti QSO mancano, referenza del corrispondente sotto i campi, e i file da mandare a POTA, SOTA, WWFF e castelli.
// La logica sta in YaContest.Core (Activation, ActivationFiles). Il programma scrive i file e apre il sito: il log lo manda l'operatore.
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using YaContest.Core.Contest;
using YaContest.Core.Diag;
using YaContest.Core.Export;
using YaContest.Core.Model;

namespace YaContest.App;

public sealed partial class MainWindow
{
    /// <summary>Elenchi delle referenze: per adesso vuoti, quindi si controlla solo la forma.</summary>
    readonly RefLists _refLists = new();

    /// <summary>A nominativo vuoto, sotto i campi: «POTA IT-1234: 7 di 10 oggi (UTC), mancano 3». Vuoto negli altri log o se spento.</summary>
    string ActivationLine()
    {
        if (!_s.ActivationProgress || _session is not { } s || !Activation.Is(s.Def)) return "";
        if (Activation.Parse(s.Header?.MyRefs).Count == 0) return "Scrivi le tue referenze in Impostazioni › Dati e categoria di questo contest";
        return string.Join(" · ", Activation.Progress(s.Log, s.Header?.MyRefs, DateTime.UtcNow).Select(p => p.Text));
    }

    /// <summary>Referenza scritta per il corrispondente: che cos'è, o l'avviso se la forma è strana. Il QSO si registra lo stesso.</summary>
    string? TheirRefs(string text, List<string> warn)
    {
        warn.AddRange(Activation.Warnings(text, lists: _refLists).Select(w => w + " — si registra com'è scritta"));
        return Activation.Describe(text, _session?.Header?.MyRefs, _refLists);
    }

    MenuItem ActivationToggle()
    {
        string Label() => $"Quanti QSO mancano per l'attivazione: {(_s.ActivationProgress ? "sì" : "no")} — cambia";
        var it = new MenuItem { Header = Label() };
        it.Click += (_, _) => { _s.ActivationProgress = !_s.ActivationProgress; _s.Save(); it.Header = Label(); RefreshAll(); };
        return it;
    }

    void ShowActivationFiles()
    {
        if (_session is not { } s) { Toast("Apri prima un log"); return; }
        if (PracticeRefused()) return;
        if (!Activation.Is(s.Def)) { Toast("Questi file si fanno da un log «Attivazione»: File › Nuovo contest"); return; }
        var (files, without) = ActivationFiles.Build(s.Log, _s.Station, s.Header?.MyRefs, AppServices.Version);
        if (files.Count == 0) { Toast(s.Log.Count == 0 ? "Il log è vuoto" : without.Count > 0 ? "Nessun file: " + string.Join("; ", without) : "Scrivi prima le tue referenze in Impostazioni › Dati e categoria di questo contest"); return; }
        _ = new ActivationWindow(this, files, without, Activation.Progress(s.Log, s.Header?.MyRefs, DateTime.UtcNow)).ShowDialog(this);
    }
}

/// <summary>I file di un'attivazione, uno per referenza: si scrivono in una cartella, poi si apre il sito di ogni programma.</summary>
public sealed class ActivationWindow : Window
{
    public ActivationWindow(MainWindow w, List<ActivationFile> files, List<string> without, List<ActivationProgress> progress)
    {
        Title = "File per POTA, SOTA, WWFF e castelli"; Width = 760; SizeToContent = SizeToContent.Height; MaxHeight = 720; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        this.Res(BackgroundProperty, "YaPanel");
        var sp = new StackPanel { Margin = new Thickness(16), Spacing = 8 };
        void T(string t, bool bold = false, string color = "YaText") { var b = Ui.Text(t, 13, bold, color); b.TextWrapping = TextWrapping.Wrap; sp.Children.Add(b); }
        T("Un file per ogni tua referenza. YA-CONTEST li scrive soltanto: li mandi tu.");
        foreach (var p in progress) T(p.Text, true);
        foreach (var g in files.GroupBy(f => f.Ref.Program))
        {
            var (url, how) = ActivationFiles.Site(g.Key);
            foreach (var f in g) T($"{f.FileName} — {f.Qsos} QSO" + (f.Left > 0 ? $", {f.Left} fuori (doppi per il programma, o con un ripetitore)" : ""));
            var site = new Button { Content = "Apri il sito " + Activation.NameOf(g.Key) };
            ToolTip.SetTip(site, url);
            site.Click += (_, _) => { try { _ = Launcher.LaunchUriAsync(new Uri(url)); } catch (Exception ex) { Diagnostics.Write("Sito attivazioni", ex); } };
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            row.Children.Add(site); row.Children.Add(Ui.Text(Activation.NameOf(g.Key) + ": " + how, 12, false, "YaMuted")); sp.Children.Add(row);
        }
        foreach (var x in without) T("⚠ " + x, false, "YaMult1");
        var done = Ui.Text("", 13, true); done.TextWrapping = TextWrapping.Wrap; sp.Children.Add(done);
        var write = new Button { Content = "Scrivi i file…", IsDefault = true }; var close = new Button { Content = "Chiudi", IsCancel = true };
        close.Click += (_, _) => Close();
        write.Click += async (_, _) =>
        {
            var pick = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = Lang.T("Cartella per i file dell'attivazione") });
            if (pick.FirstOrDefault()?.TryGetLocalPath() is not { } dir) return;
            try
            {
                foreach (var f in files)
                {
                    var to = Path.Combine(dir, f.FileName);
                    if (File.Exists(to) && File.ReadAllText(to) != f.Text) File.Copy(to, to + ".prima", true);   // corretto a mano, o di prima: non si perde
                    File.WriteAllText(to, f.Text, new UTF8Encoding(false));
                }
                done.Text = $"{(files.Count == 1 ? "Scritto 1 file" : $"Scritti {files.Count} file")} in {dir}"; w.OpenFolderPublic(dir);
            }
            catch (Exception ex) { Diagnostics.Write("File dell'attivazione", ex); done.Text = "Non riesco a scrivere i file: " + ErrorText.Of(ex); }
        };
        var end = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        end.Children.Add(write); end.Children.Add(close); sp.Children.Add(end);
        Content = new ScrollViewer { Content = sp };
    }
}
