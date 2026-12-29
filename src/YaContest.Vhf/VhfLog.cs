// YA-CONTEST — GPL-3.0-or-later
// Registro dettagliato del modulo VHF (diagnosi/dettaglio-vhf.log): acceso insieme a quello del programma principale
// (Aiuto › Registro dettagliato) o con --verboso. Credenziali e locatore preciso non si scrivono.
using System.Text.Json;
using YaContest.Core.Diag;

namespace YaContest.Vhf;

public static class VhfLog
{
    static readonly DetailLog Log = new(Path.Combine(VhfSettings.ConfigDir, "diagnosi", "dettaglio-vhf.log"), files: 2);

    public static void Begin(string[] args)
    {
        var topics = LogTopic.None;
        var sec = new List<string>(); var loc = new List<string>();
        foreach (var f in new[] { "impostazioni.json", "modulo-vhf.json" })
            try
            {
                var text = File.ReadAllText(Path.Combine(VhfSettings.ConfigDir, f));
                var (a, b) = DetailLog.FindPrivate(text); sec.AddRange(a); loc.AddRange(b);
                using var js = JsonDocument.Parse(text);
                if (f == "impostazioni.json" && js.RootElement.TryGetProperty("VerboseLog", out var v) && v.ValueKind == JsonValueKind.True)
                    topics = js.RootElement.TryGetProperty("VerboseTopics", out var t) && t.TryGetInt32(out var n) ? (LogTopic)n & LogTopic.All : LogTopic.All;
            }
            catch { }
        if (args.Any(a => a.Equals("--verboso", StringComparison.OrdinalIgnoreCase) || a.Equals("--verbose", StringComparison.OrdinalIgnoreCase))) topics = LogTopic.All;
        Log.SetPrivate(sec, loc);
        Log.Topics = topics;
        if (topics == LogTopic.None) return;
        AppDomain.CurrentDomain.UnhandledException += (_, e) => { Write(LogTopic.All, "ERRORE", e.ExceptionObject?.ToString() ?? ""); Log.Flush(); };
        AppDomain.CurrentDomain.ProcessExit += (_, _) => { Write(LogTopic.All, "Modulo VHF", "chiusura"); Log.Flush(); };
        Write(LogTopic.All, "Modulo VHF", $"avvio, {System.Runtime.InteropServices.RuntimeInformation.OSDescription}, {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}");
    }

    public static void Write(LogTopic t, string source, string text, bool collapse = false) => Log.Write(t, source, text, collapse);
}
