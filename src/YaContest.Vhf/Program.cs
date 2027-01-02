// YA-CONTEST — GPL-3.0-or-later
// YA-CONTEST-VHF: modulo opzionale per il secondo schermo. Funziona solo con YA-CONTEST avviato: se il programma
// principale non risponde sul collegamento locale, un avviso e il modulo si chiude.
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Themes.Fluent;

namespace YaContest.Vhf;

internal static class Program
{
    /// <summary>Aperto da YA-CONTEST e non dall'utente: non prende la tastiera e si chiude insieme a lui, senza avvisi.</summary>
    public static bool Auto { get; private set; }

    [STAThread]
    public static void Main(string[] args)
    {
        Auto = args.Contains(YaContest.Core.Model.StationBands.ModuleAutoArg);
        VhfLog.Begin(args);
        AppBuilder.Configure<VhfApp>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
    }
}

public sealed class VhfApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark;
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // stessa lingua del programma principale (chiave «Language» di impostazioni.json)
        string? lingua = null;
        try
        {
            using var js = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(VhfSettings.ConfigDir, "impostazioni.json")));
            if (js.RootElement.TryGetProperty("Language", out var l)) lingua = l.GetString();
        }
        catch { }
        Lang.UserDir = Path.Combine(VhfSettings.ConfigDir, "lingue");
        Lang.Init(lingua); LangUi.Install();
        try
        {
            using var st = Avalonia.Platform.AssetLoader.Open(new Uri("avares://YA-CONTEST-VHF/Assets/icon-256.png"));
            var icon = new WindowIcon(st);
            Control.LoadedEvent.AddClassHandler<Window>((w, _) => w.Icon ??= icon);
        }
        catch { }
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d)
        {
            d.ShutdownMode = ShutdownMode.OnMainWindowClose;
            bool twice = OneModule.AlreadyOpen(VhfSettings.ConfigDir);
            if (twice && Program.Auto) Environment.Exit(0);   // aperto da YA-CONTEST mentre ce n'è già uno: nessun avviso in gara
            if (twice) { d.MainWindow = Notice("Il modulo VHF è già aperto", OneModule.Text); base.OnFrameworkInitializationCompleted(); return; }
            var running = Task.Run(() => MainLink.MainRunningAsync()).GetAwaiter().GetResult();   // fuori dal thread dell'interfaccia: niente stallo
            VhfLog.Write(YaContest.Core.Diag.LogTopic.Contest, "Avvio", running ? "programma principale trovato" : "programma principale NON trovato");
            if (!running && Program.Auto) Environment.Exit(0);   // chiuso intanto
            if (!running) OneModule.Release();   // c'è solo l'avviso: non deve impedire di riaprire il modulo
            d.MainWindow = running ? new VhfWindow { ShowActivated = !Program.Auto } : NotRunning();
        }
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Avviso: manca il programma principale. Il modulo si chiude con la finestra.</summary>
    static Window NotRunning() => Notice("YA-CONTEST non è avviato", "Il modulo VHF lavora insieme al programma principale: prende da lì il log, la banda e la stazione che stai cercando. Avvia prima YA-CONTEST (con «Collegamento modulo VHF» attivo nelle impostazioni di rete), poi apri di nuovo questo modulo.");

    static Window Notice(string title, string text)
    {
        var w = new Window { Title = "YA-CONTEST VHF", Background = new SolidColorBrush(Color.Parse("#171E27")), Width = 520, SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterScreen, CanResize = false };
        var ok = new Button { Content = "Chiudi", HorizontalAlignment = HorizontalAlignment.Right, IsDefault = true, IsCancel = true };
        ok.Click += (_, _) => w.Close();
        w.Content = new StackPanel
        {
            Margin = new Thickness(20), Spacing = 14,
            Children =
            {
                new TextBlock { Text = title, FontSize = 18, FontWeight = FontWeight.SemiBold },
                new TextBlock { TextWrapping = TextWrapping.Wrap, Text = text },
                ok,
            }
        };
        return w;
    }
}
