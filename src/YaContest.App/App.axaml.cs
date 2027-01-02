// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Controls;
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
        Faults.Install();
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
        Window.WindowOpenedEvent.AddClassHandler<Window>((w, _) => { if (w is not (MainWindow or PanadapterWindow) && w.Screens.ScreenFromWindow(w) is { } s) FitToScreen(w, s.WorkingArea, s.Scaling); });
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
            desktop.MainWindow = new MainWindow(settings) { Icon = AppIcon };
            Diagnostics.Trace(LogTopic.Contest, "Avvio", "finestra principale creata");
        }
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Finestra più alta o più larga dello spazio libero (1366×768 con la barra di Windows): si accorcia e si riporta dentro, se no i pulsanti in basso e il titolo restano fuori.</summary>
    public static void FitToScreen(Window w, PixelRect area, double scale)
    {
        if (w.WindowState != WindowState.Normal || w.SizeToContent != SizeToContent.Manual || area.Width < 300 || area.Height < 300) return;
        double bar = Math.Clamp((w.FrameSize?.Height ?? 0) - w.ClientSize.Height, 31, 60), maxW = area.Width / scale - 16, maxH = area.Height / scale - bar;
        if (!(w.Width > maxW || w.Height > maxH)) return;
        w.MinWidth = Math.Min(w.MinWidth, maxW); w.MinHeight = Math.Min(w.MinHeight, maxH);
        w.Width = Math.Min(w.Width, maxW); w.Height = Math.Min(w.Height, maxH);
        int width = (int)((w.Width + 16) * scale), height = (int)((w.Height + bar) * scale);
        w.Position = new PixelPoint(Math.Clamp(w.Position.X, area.X, Math.Max(area.X, area.Right - width)), Math.Clamp(w.Position.Y, area.Y, Math.Max(area.Y, area.Bottom - height)));
    }
}
