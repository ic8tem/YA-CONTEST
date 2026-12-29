// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;

namespace YaContest.App;

public partial class App : Application
{
    /// <summary>Icona del programma (finestre aperte dopo l'avvio).</summary>
    public static Avalonia.Controls.WindowIcon? AppIcon { get; private set; }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        var settings = Settings.Load();
        Diagnostics.Apply(settings);
        // i sei temi di NBMODES-IC8TEM più Arancione, Verde e Rosso; i vecchi valori «dark»/«light» diventano «Notte»/«Chiaro»
        // lingua delle finestre: prima di crearle (Impostazioni › Lingua)
        Lang.UserDir = Path.Combine(Settings.ConfigDir, "lingue");
        Lang.Init(settings.Language); LangUi.Install();
        settings.Theme = Themes.Normalize(settings.Theme);
        Themes.Apply(settings.Theme);
        // icona in tutte le finestre (su Windows l'eseguibile la ha già; su Linux e macOS serve qui)
        try
        {
            using var st = Avalonia.Platform.AssetLoader.Open(new Uri("avares://YA-CONTEST/Assets/Icon/icon-256.png"));
            var icon = new Avalonia.Controls.WindowIcon(st);
            AppIcon = icon;
            Avalonia.Controls.Window.WindowOpenedEvent.AddClassHandler<Avalonia.Controls.Window>((w, _) => w.Icon ??= icon);
        }
        catch (Exception ex) { Diagnostics.Write("Icona", ex); }
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
            desktop.MainWindow = new MainWindow(settings) { Icon = AppIcon };
            Diagnostics.Trace(LogTopic.Contest, "Avvio", "finestra principale creata");
        }
        base.OnFrameworkInitializationCompleted();
    }
}
