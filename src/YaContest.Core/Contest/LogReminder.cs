// YA-CONTEST — GPL-3.0-or-later
// Promemoria all'avvio: log di gara finiti e non ancora mandati, con la scadenza del regolamento (ContestPeriod).
using System.Text.RegularExpressions;
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Un log ancora da mandare.</summary>
public sealed record PendingLog(string File, string ContestId, string Contest, string Call, int Qsos, DateTime DeadlineUtc)
{
    /// <summary>«CQ WW DX CW — IC8TEM, 850 QSO: entro il 01/12/2026 alle 23:59 UTC, restano 1 giorno e 4 ore».</summary>
    public string Text(DateTime nowUtc)
    {
        var d = DeadlineUtc - nowUtc;
        static string Span(TimeSpan t) => t.TotalDays >= 1 ? $"{(t.Days == 1 ? "1 giorno" : t.Days + " giorni")}{(t.Hours > 0 ? $" e {(t.Hours == 1 ? "1 ora" : t.Hours + " ore")}" : "")}"
            : t.TotalHours >= 1 ? $"{(t.Hours == 1 ? "1 ora" : t.Hours + " ore")} e {t.Minutes} minuti" : $"{t.Minutes} minuti";
        return $"{Contest} — {(Call.Length > 0 ? Call + ", " : "")}{Qsos} QSO: entro il {DeadlineUtc:dd/MM/yyyy} alle {DeadlineUtc:HH:mm} UTC, "
            + (d >= TimeSpan.Zero ? "tempo che resta: " + Span(d) : $"scadenza PASSATA da {Span(-d)}");
    }
}

public static class LogReminder
{
    /// <summary>Si ricorda ancora per questi giorni dopo la scadenza (molti contest accettano il log in ritardo come checklog).</summary>
    public const int DaysAfterDeadline = 7;
    /// <summary>Log guardati all'avvio: gli ultimi modificati, non più vecchi di così.</summary>
    public const int MaxFiles = 12, MaxAgeDays = 75;

    static readonly Regex Copy = new(@"\.(prova|copia)-\d{8}-\d{6}\.yalog$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>I log recenti di una cartella, senza le copie fatte dal programma.</summary>
    public static List<string> RecentFiles(string folder, DateTime nowUtc) => !Directory.Exists(folder) ? new() :
        new DirectoryInfo(folder).GetFiles("*.yalog").Where(f => !Copy.IsMatch(f.Name) && f.LastWriteTimeUtc > nowUtc.AddDays(-MaxAgeDays) && (f.Attributes & FileAttributes.ReadOnly) == 0)
            .OrderByDescending(f => f.LastWriteTimeUtc).Take(MaxFiles).Select(f => f.FullName).ToList();

    /// <summary>Il log va ancora mandato? Null se è già segnato inviato, se la gara non è finita, se la scadenza non si sa o è passata
    /// da più di una settimana, o se non si manda un Cabrillo o un EDI.</summary>
    public static PendingLog? Check(string file, ContestDefinition def, string category, string call, IReadOnlyCollection<Qso> log, DateTime? startUtc, DateTime? submittedUtc, DateTime nowUtc)
    {
        if (submittedUtc != null || def.IsStationLog || log.Count == 0 || def.Rules?.Submission is not { } sub) return null;
        var format = sub.Format.Length > 0 ? sub.Format : def.LogFormat;
        if (!format.Equals("cabrillo", StringComparison.OrdinalIgnoreCase) && !format.Equals("edi", StringComparison.OrdinalIgnoreCase)) return null;
        if (ContestPeriod.Find(def, category, log, startUtc) is not { } p || p.End > nowUtc || ContestPeriod.Deadline(def, p.End) is not DateTime d) return null;
        return d.AddDays(DaysAfterDeadline) < nowUtc ? null : new PendingLog(file, def.Id, def.Name, call, log.Count, d);
    }
}
