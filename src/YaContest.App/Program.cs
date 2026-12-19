// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Media;

namespace YaContest.App;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Diagnostics.Write("Eccezione non gestita", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => { Diagnostics.Write("Task", e.Exception); e.SetObserved(); };
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new FontManagerOptions { DefaultFamilyName = "avares://YA-CONTEST/Assets/Fonts#Inter" })
            .LogToTrace();
}

/// <summary>File di diagnosi locale: l'utente lo invia solo se vuole.</summary>
public static class Diagnostics
{
    static readonly object Lock = new();
    public static string Folder => Path.Combine(Settings.ConfigDir, "diagnosi");

    public static void Write(string what, Exception? ex)
    {
        try
        {
            lock (Lock)
            {
                Directory.CreateDirectory(Folder);
                var f = Path.Combine(Folder, "errori.log");
                if (File.Exists(f) && new FileInfo(f).Length > 2_000_000) File.Move(f, f + ".1", true);
                File.AppendAllText(f, $"{DateTime.UtcNow:u} {what}: {ex}\n");
            }
        }
        catch { }
    }
}
