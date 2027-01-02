// YA-CONTEST — GPL-3.0-or-later
// Windows 7, 8 e 8.1: le stesse novità degli altri sistemi fino a dicembre 2027, poi solo le correzioni dei guasti gravi. Il programma lo dice
// dal 1° luglio 2027, al massimo una volta al mese e mai durante un contest. Scritto anche in README.md, docs/AGGIORNAMENTI.md e nelle note.
namespace YaContest.Core.Update;

public static class OldWindows
{
    public static readonly DateTime TellFromUtc = new(2027, 7, 1, 0, 0, 0, DateTimeKind.Utc);
    /// <summary>Da qui solo correzioni gravi.</summary>
    public static readonly DateTime FixesOnlyUtc = new(2028, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    /// <param name="windows">Versione del sistema; null = non è Windows.</param>
    public static bool Is(Version? windows) => windows != null && windows.Major < 10;

    public static bool IsHere => Is(OperatingSystem.IsWindows() ? Environment.OSVersion.Version : null);

    /// <param name="lastUtc">L'ultima volta che si è detto; una data nel futuro (orologio sbagliato) non vale.</param>
    public static bool Tell(bool oldWindows, bool enabled, DateTime? lastUtc, DateTime nowUtc, bool contestRunning) =>
        oldWindows && enabled && !contestRunning && nowUtc >= TellFromUtc && (lastUtc is not { } last || last > nowUtc || nowUtc >= last.AddMonths(1));

    public static string Text(DateTime nowUtc) =>
        (nowUtc < FixesOnlyUtc
            ? "Su Windows 7, 8 e 8.1 YA-CONTEST riceve le stesse novità degli altri sistemi fino a dicembre 2027. Da gennaio 2028 arrivano solo le correzioni dei guasti gravi."
            : "Su Windows 7, 8 e 8.1 YA-CONTEST riceve solo le correzioni dei guasti gravi. Le novità arrivano su Windows 10 e 11.")
        + "\n\nIl programma continua a funzionare e i tuoi log restano come sono. Quando cambi PC, File › Porta tutto su un altro PC… porta con te log, impostazioni, macro e messaggi vocali.";
}
