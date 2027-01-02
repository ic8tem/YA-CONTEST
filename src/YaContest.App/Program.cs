// YA-CONTEST — GPL-3.0-or-later
using Avalonia;
using Avalonia.Media;
using YaContest.Core.Data;

namespace YaContest.App;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args) => args.Length == 1 && args[0] == "--guardiano" ? Guard() : Updater.AtStart(AppContext.BaseDirectory, args) ? 0 : Run(args);

    /// <summary>Da chiamare se il programma cade: apre il PTT.</summary>
    public static Action? Emergency;
    static int _falling;

    /// <summary>Il guardiano della trasmissione (TxGuard), avviato dal programma stesso: niente finestre né impostazioni.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static int Guard()
    {
        using var input = new StreamReader(Console.OpenStandardInput(), new System.Text.UTF8Encoding(false));
        return YaContest.Radio.Keying.TxGuard.Run(input, t => YaContest.Radio.Keying.TxGuard.Release(t), s => Diagnostics.Write("Guardiano: " + s, null));
    }

    /// <summary>A parte: dopo un aggiornamento interrotto possono mancare delle librerie, e AtStart deve poter girare lo stesso.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static int Run(string[] args)
    {
        if (args.Contains("--prova-pacchetto")) return PackageCheck.Run(Console.Out);
        if (args.Contains("--prova-aggiornamento")) return UpdateTrial.Run(args, Console.Out);
        if (args.Contains("--statistiche") || args.Contains("--confronta")) return StatsWindow.Cli(args, Console.Out);   // statistiche di una cartella di log, senza finestre
        AppDomain.CurrentDomain.UnhandledException += (_, e) => { if (Interlocked.Exchange(ref _falling, 1) == 0) try { Emergency?.Invoke(); } catch { } Diagnostics.Write("Eccezione non gestita", e.ExceptionObject as Exception); Diagnostics.Detail.Flush(); };
        TaskScheduler.UnobservedTaskException += (_, e) => { Diagnostics.Write("Task", e.Exception); e.SetObserved(); };
        ProfileStart.Apply();   // profilo ripreso da un altro PC: prima che si legga o si scriva qualsiasi cosa
        if (TrialProfile.On) Trial.Problem = TrialProfile.Prepare(AppContext.BaseDirectory);
        Diagnostics.Begin(args);   // --verboso: registro dettagliato dal primo istante
        Render = RenderChoice(args);
        Diagnostics.Trace(LogTopic.Contest, "Avvio", $"disegno: {(Render.Length > 0 ? Render : "automatico")}; cartella {Settings.ConfigDir}");
        try { return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args); }
        catch (Exception ex) { Diagnostics.Write("Avvio", ex); Diagnostics.Detail.Flush(); throw; }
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
