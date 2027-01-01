// YA-CONTEST — GPL-3.0-or-later
using System.Runtime.InteropServices;
using YaContest.Radio.Audio;
using YaContest.Radio.Hamlib;
using YaContest.Rtty;
using YaContest.Rtty.Cw;

namespace YaContest.App;

/// <summary>
/// «YA-CONTEST --prova-pacchetto»: carica le librerie native del pacchetto, scrive l'esito e finisce, senza finestre
/// e senza toccare impostazioni e log. Lo usa la compilazione per ogni sistema; serve anche a chi ha un sistema insolito.
/// Esce con 1 se manca una libreria indispensabile. Hamlib (su Linux e macOS è del sistema) e DeepCW si segnalano soltanto.
/// </summary>
static class PackageCheck
{
    public static int Run(TextWriter o)
    {
        int bad = 0;
        void Need(string name, Func<string> f) { if (!Try(o, name, f)) bad++; }

        o.WriteLine($"YA-CONTEST {typeof(PackageCheck).Assembly.GetName().Version?.ToString(3)} ({Updater.PackageName()}) .NET {Environment.Version} {RuntimeInformation.RuntimeIdentifier}");
        Need("Skia", () => { using var b = new SkiaSharp.SKBitmap(8, 8); return SkiaSharp.SkiaSharpVersion.Native.ToString(); });
        Need("HarfBuzz", () => { using var b = new HarfBuzzSharp.Buffer(); b.AddUtf8("CQ TEST"); return b.Length + " caratteri"; });
        Need("SQLite", () =>
        {
            using var c = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
            c.Open();
            return c.ServerVersion;
        });
        Need("RTTY", () => RttyEngine.Version);
        Need("Riduzione del rumore", () => Denoiser.Available ? Denoiser.Version : throw new DllNotFoundException("yadenoise"));
        if (!OperatingSystem.IsWindows())
            Need("Porte seriali", () => NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, "libSystem.IO.Ports.Native" + (OperatingSystem.IsMacOS() ? ".dylib" : ".so")), out _)
                ? "libreria caricata" : throw new DllNotFoundException("libSystem.IO.Ports.Native"));
        Need("Dati", () => Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "data", "contests"), "*.json").Length + " contest");
        Try(o, "DeepCW", () => CwAudioDecoder.DeepAvailable ? "sì" : throw new NotSupportedException(CwAudioDecoder.DeepUnavailableReason));
        Try(o, "Hamlib", () => HamlibNative.Load() ? HamlibNative.Version : throw new DllNotFoundException(HamlibNative.Error));
        // nome cercato nella release: qui si vede che ogni sistema cerca proprio il suo
        Try(o, "Aggiornamento", () =>
        {
            var kind = Updater.Detect(AppContext.BaseDirectory);
            var suffix = Updater.AssetSuffix(kind);
            return $"{kind}, {(suffix.Length > 0 ? "file «…" + suffix + "»" : "nessun file per questo sistema")}" +
                   (Updater.IsPackage(kind) ? $", gestore {Updater.LinuxManager(kind) ?? "sconosciuto"}, pkexec {(Updater.CanElevate ? "sì" : "no")}" : "");
        });
        o.WriteLine(bad == 0 ? "ESITO: pacchetto a posto" : $"ESITO: mancano {bad} librerie");
        o.Flush();
        return bad == 0 ? 0 : 1;
    }

    static bool Try(TextWriter o, string name, Func<string> f)
    {
        try { o.WriteLine($"  sì  {name}: {f()}"); return true; }
        catch (Exception ex)
        {
            var e = ex is TypeInitializationException { InnerException: { } i } ? i : ex;
            o.WriteLine($"  NO  {name}: {e.GetType().Name} {e.Message.Split('\n')[0].Trim()}");
            return false;
        }
    }
}
