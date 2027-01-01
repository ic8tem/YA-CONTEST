// YA-CONTEST — GPL-3.0-or-later
using System.Runtime.InteropServices;


namespace YaContest.Core.Data;

/// <summary>
/// Un log aperto in scrittura da una copia sola del programma: accanto al log si tiene aperto in esclusiva «&lt;log&gt;.lock».
/// Il blocco è il file aperto, non la sua presenza: se il programma cade lo rilascia il sistema, e un .lock rimasto sul disco
/// non conta niente. Vale anche in una cartella condivisa, perché l'esclusiva la dà chi tiene il file.
/// </summary>
public sealed class LogLock : IDisposable
{
    readonly FileStream _f;
    public string LogPath { get; }
    LogLock(string log, FileStream f) { LogPath = log; _f = f; }

    public static string FileFor(string logPath) => logPath + ".lock";

    /// <summary>Prova a prendere il log. <paramref name="busy"/> vero = lo tiene già un'altra copia. Null con <paramref name="busy"/>
    /// falso = il file di blocco non si può creare (cartella protetta, disco pieno): il log si apre come sempre.</summary>
    /// <param name="trace">Riga per il registro quando il blocco non si prende.</param>
    public static LogLock? TryTake(string logPath, out bool busy, Action<string>? trace = null)
    {
        busy = false;
        for (int i = 0; ; i++)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(logPath))!);
                return new LogLock(logPath, new FileStream(FileFor(logPath), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
            {
                busy = ex is IOException && Shared(ex.HResult);
                // l'altra copia si sta chiudendo, o il file sta per essere tolto: si riprova per mezzo secondo
                if (i < 4 && (busy || ex is UnauthorizedAccessException)) { Thread.Sleep(120); continue; }
                trace?.Invoke(busy ? $"{Path.GetFileName(logPath)} già aperto da un'altra copia" : "blocco non creato: " + ex.Message);
                return null;
            }
        }
    }

    /// <summary>Violazione di condivisione: 32 e 33 su Windows, EAGAIN (11 su Linux, 35 su macOS) altrove.</summary>
    static bool Shared(int hr) => RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? (hr & 0xFFFF) is 32 or 33 : (hr & 0xFFFF) is 11 or 35;

    /// <summary>Il file lo tiene in esclusiva un altro programma (antivirus, copia nel cloud).</summary>
    public static bool InUse(Exception ex) => ex is IOException && Shared(ex.HResult);

    public void Dispose() { try { _f.Dispose(); } catch (IOException) { } }
}
