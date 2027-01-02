// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Data;

/// <summary>File leggibile solo dal proprio utente (Linux e macOS: permessi 600). Su Windows lo decide già la cartella del profilo.</summary>
public static class PrivateFile
{
    public static void Restrict(string path)
    {
#if NET7_0_OR_GREATER
        if (OperatingSystem.IsWindows()) return;
        try { File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { }   // disco senza permessi (chiavetta FAT)
#endif
    }

    /// <summary>Falso se lo leggono anche gli altri utenti del PC.</summary>
    public static bool IsPrivate(string path)
    {
#if NET7_0_OR_GREATER
        if (OperatingSystem.IsWindows()) return true;
        try { return !File.Exists(path) || (File.GetUnixFileMode(path) & ~(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute)) == 0; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException) { return false; }
#else
        return true;
#endif
    }
}
