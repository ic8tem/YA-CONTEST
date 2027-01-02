// YA-CONTEST — GPL-3.0-or-later
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using Avalonia.Threading;
using YaContest.Core.Diag;

namespace YaContest.App;

/// <summary>File di diagnosi locali (errori e registro dettagliato): l'utente li invia solo se vuole.</summary>
public static class Diagnostics
{
    static readonly object Lock = new();
    public static string Folder => Path.Combine(Settings.ConfigDir, "diagnosi");

    /// <summary>Registro dettagliato (dettaglio.log): Aiuto › Registro dettagliato, oppure avvio con --verboso.</summary>
    public static readonly DetailLog Detail = new(Path.Combine(Folder, "dettaglio.log"));

    /// <summary>Acceso da riga di comando: tutti gli argomenti, per questo avvio soltanto.</summary>
    public static bool Forced { get; private set; }

    public static bool On(LogTopic t) => Detail.On(t);
    public static void Trace(LogTopic t, string source, string text, bool collapse = false) => Detail.Write(t, source, text, collapse);
    public static Action<string> Tap(LogTopic t, string source, bool collapse = true) => Detail.Tap(t, source, collapse);

    /// <summary>Avvio con --verboso: si registra da subito, anche se la finestra non arriva ad aprirsi.</summary>
    public static void Begin(string[] args)
    {
        AppDomain.CurrentDomain.ProcessExit += (_, _) => { Detail.Write(LogTopic.All, "Programma", "chiusura"); Detail.Flush(); };
        if (!args.Any(a => a.Equals("--verboso", StringComparison.OrdinalIgnoreCase) || a.Equals("--verbose", StringComparison.OrdinalIgnoreCase))) return;
        Forced = true;
        Detail.Topics = LogTopic.All;
        Header();
        // avvisi della libreria grafica (driver video, font, finestre)
        System.Diagnostics.Trace.Listeners.Add(new GraphicsListener());
        Detail.Flush();
    }

    /// <summary>Accende, spegne e sceglie gli argomenti secondo le impostazioni; aggiorna ciò che non si deve scrivere.</summary>
    public static void Apply(Settings s)
    {
        try
        {
            var (sec, loc) = DetailLog.FindPrivate(JsonSerializer.Serialize(s)); var (sec2, loc2) = DetailLog.FindPrivate(s.StationsText);   // anche delle altre stazioni
            sec.AddRange(sec2); loc.AddRange(loc2); Detail.SetPrivate(sec, loc);
        }
        catch (Exception ex) { Write("Registro dettagliato", ex); }
        var want = Forced ? LogTopic.All : s.VerboseLog ? (LogTopic)s.VerboseTopics & LogTopic.All : LogTopic.None;
        var old = Detail.Topics;
        if (want == LogTopic.None && old != LogTopic.None) { Detail.Write(LogTopic.All, "Programma", "registro spento"); Detail.Flush(); }
        Detail.Topics = want;
        if (want != LogTopic.None && old == LogTopic.None) Header();
        if (want != LogTopic.None) StartWatch(); else StopWatch();
    }

    static void Header()
    {
        Detail.Write(LogTopic.All, "Programma", $"YA-CONTEST {AppServices.Version}, {RuntimeInformation.OSDescription}, {RuntimeInformation.OSArchitecture} / processo {RuntimeInformation.ProcessArchitecture}, {RuntimeInformation.FrameworkDescription}, {Environment.ProcessorCount} processori{(Forced ? ", avviato con --verboso" : "")}");
        Detail.Write(LogTopic.All, "Programma", "ore in UTC; le righe uguali e ravvicinate si contano, non si ripetono");
    }

    // ---- ogni minuto lo stato del programma; subito se l'interfaccia resta ferma ----
    static System.Threading.Timer? _watch;
    static int _pending, _ticks;
    static TimeSpan _cpu;
    static DateTime _cpuAt;
    /// <summary>Stato di radio, audio e rete per la riga di ogni minuto (sul thread dell'interfaccia).</summary>
    public static Func<string>? Summary { get; set; }

    static void StartWatch()
    {
        if (_watch != null) return;
        _ticks = 0; _cpuAt = DateTime.UtcNow; try { _cpu = Process.GetCurrentProcess().TotalProcessorTime; } catch { }
        _watch = new System.Threading.Timer(_ => Watch(), null, 5000, 2000);
    }

    static void StopWatch() { _watch?.Dispose(); _watch = null; }

    static void Watch()
    {
        try
        {
            bool minute = ++_ticks % 30 == 0;
            if (minute)
            {
                using var p = Process.GetCurrentProcess();
                var now = DateTime.UtcNow; var cpu = p.TotalProcessorTime;
                double pc = (cpu - _cpu).TotalMilliseconds / Math.Max(1, (now - _cpuAt).TotalMilliseconds) * 100;
                _cpu = cpu; _cpuAt = now;
                Detail.Write(LogTopic.All, "Programma", $"CPU {pc:0} % di un processore, memoria {p.WorkingSet64 / 1048576} MB (.NET {GC.GetTotalMemory(false) / 1048576} MB), {p.Threads.Count} thread, {GC.CollectionCount(2)} pulizie complete");
            }
            if (Interlocked.CompareExchange(ref _pending, 1, 0) != 0) return;   // l'interfaccia deve ancora rispondere alla volta prima
            var t = Stopwatch.StartNew();
            Dispatcher.UIThread.Post(() =>
            {
                Volatile.Write(ref _pending, 0);
                if (t.ElapsedMilliseconds >= 400) Detail.Write(LogTopic.All, "Interfaccia", $"ferma per {t.ElapsedMilliseconds} ms");
                if (minute) try { if (Summary?.Invoke() is { Length: > 0 } s) Detail.Write(LogTopic.All, "Stato", s); } catch { }
            }, DispatcherPriority.Input);
        }
        catch { }
    }

    sealed class GraphicsListener : TraceListener
    {
        public override void Write(string? message) { }
        public override void WriteLine(string? message) { if (!string.IsNullOrWhiteSpace(message)) Detail.Write(LogTopic.All, "Grafica", message!, true); }
    }

    public static void Write(string what, Exception? ex)
    {
        Detail.Write(LogTopic.All, "ERRORE", $"{what}: {ex}");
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

    /// <summary>Registri per il file di diagnosi, senza password, chiavi, e-mail e locatore preciso.</summary>
    public static IEnumerable<(string Name, string Text)> LogsForReport()
    {
        Detail.Flush();
        var names = new[] { "errori.log", "errori.log.1" }.Concat(Detail.Files.Select(f => Path.GetFileName(f)!));
        foreach (var n in names.Concat(Enumerable.Range(0, 2).Select(i => "dettaglio-vhf.log" + (i == 0 ? "" : "." + i))))
        {
            var f = Path.Combine(Folder, n);
            if (!File.Exists(f)) continue;
            string t;
            try { using var r = new StreamReader(new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)); t = r.ReadToEnd(); }
            catch (Exception ex) { t = ex.Message; }
            yield return (n, Detail.Scrub(t));
        }
    }
}
