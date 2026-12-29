// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Media;

namespace YaContest.App;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Contains("--prova-pacchetto")) return PackageCheck.Run(Console.Out);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => Diagnostics.Write("Eccezione non gestita", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => { Diagnostics.Write("Task", e.Exception); e.SetObserved(); };
        Render = RenderChoice(args);
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>Disegno scelto con "--render=software|gpu|wgl" o con la variabile YA_RENDER; "" = automatico.</summary>
    static string Render = "";

    static string RenderChoice(string[] args)
    {
        var a = args.FirstOrDefault(x => x.StartsWith("--render=", StringComparison.OrdinalIgnoreCase))?[9..]
                ?? (args.Contains("--software", StringComparer.OrdinalIgnoreCase) ? "software" : null)
                ?? Environment.GetEnvironmentVariable("YA_RENDER") ?? "";
        if (a.Trim().Length == 0)
        {
            // nessuna scelta da riga di comando o variabile: quella salvata nelle impostazioni (Radio, keyer e audio)
            try { a = Settings.Load().RenderMode; } catch { a = ""; }
            if (string.Equals(a, "auto", StringComparison.OrdinalIgnoreCase)) a = "";
        }
        return (a ?? "").Trim().ToLowerInvariant();
    }

    /// <summary>Carattere dell'interfaccia scelto in Impostazioni › Caratteri (Inter, incluso, se non c'è scelta).</summary>
    static string DefaultFont()
    {
        try { var f = Settings.Load().FontUi; if (f.Length > 0 && f != "Inter") return f; } catch { }
        return "avares://YA-CONTEST/Assets/Fonts#Inter";
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        var b = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new FontManagerOptions { DefaultFamilyName = DefaultFont() });
        // Automatico (predefinito di Avalonia): Windows prova la GPU (ANGLE su Direct3D 11) e, se il driver non la offre,
        // ripiega sul disegno software; su Windows 7 la composizione è quella classica (niente DirectComposition).
        // Con driver vecchi o difettosi (finestra nera, sfarfallio, crash all'avvio) "--render=software" li evita del tutto;
        // "--render=wgl" usa OpenGL al posto di Direct3D.
        switch (Render)
        {
            case "software" or "sw" or "cpu":
                b = b.With(new Win32PlatformOptions { RenderingMode = new[] { Win32RenderingMode.Software } })
                     .With(new X11PlatformOptions { RenderingMode = new[] { X11RenderingMode.Software } });
                break;
            case "wgl" or "opengl" or "gl":
                b = b.With(new Win32PlatformOptions { RenderingMode = new[] { Win32RenderingMode.Wgl, Win32RenderingMode.Software } })
                     .With(new X11PlatformOptions { RenderingMode = new[] { X11RenderingMode.Glx, X11RenderingMode.Software } });
                break;
            case "gpu" or "angle":
                b = b.With(new Win32PlatformOptions { RenderingMode = new[] { Win32RenderingMode.AngleEgl, Win32RenderingMode.Wgl, Win32RenderingMode.Software } });
                break;
        }
        return b.LogToTrace();
    }
}

/// <summary>File di diagnosi locale: l'utente lo invia solo se vuole.</summary>
public static class Diagnostics
{
    static readonly object Lock = new();
    public static string Folder => Path.Combine(Settings.ConfigDir, "diagnosi");

    /// <summary>Registro dettagliato acceso (Impostazioni › Radio).</summary>
    public static volatile bool Verbose;

    /// <summary>Riga del registro dettagliato (dettaglio.log), solo se acceso.</summary>
    public static void Trace(string what)
    {
        if (!Verbose) return;
        try
        {
            lock (Lock)
            {
                Directory.CreateDirectory(Folder);
                var f = Path.Combine(Folder, "dettaglio.log");
                if (File.Exists(f) && new FileInfo(f).Length > 2_000_000) File.Move(f, f + ".1", true);
                File.AppendAllText(f, $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss.fff} {what}\n");
            }
        }
        catch { }
    }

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
