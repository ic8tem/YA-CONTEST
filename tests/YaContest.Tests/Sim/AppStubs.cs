// YA-CONTEST — GPL-3.0-or-later
// ContestSession.cs (progetto App, Avalonia) è compilato anche qui, collegato dal .csproj: questo è il solo tipo dell'app che usa.
namespace YaContest.App;

/// <summary>Al posto di YaContest.App.Diagnostics (Program.cs): nei test gli errori del diario si ignorano.</summary>
internal static class Diagnostics
{
    public static void Write(string what, Exception? ex) { }
    public static bool On(YaContest.Core.Diag.LogTopic t) => false;
    public static void Trace(YaContest.Core.Diag.LogTopic t, string source, string text, bool collapse = false) { }
}
