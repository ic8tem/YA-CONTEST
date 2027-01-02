// YA-CONTEST — GPL-3.0-or-later
// Le call history nella cartella delle banche dati: quale si usa in un contest, e il controllo di un file prima di importarlo.
namespace YaContest.Core.Data;

/// <param name="Rows">Righe di dati, senza commenti e senza l'ordine delle colonne.</param>
/// <param name="Calls">Nominativi diversi.</param>
/// <param name="Odd">Nominativi che non ne hanno la forma.</param>
public sealed record CallHistoryCheck(string Path, int Rows, int Calls, int Odd, IReadOnlyList<string> Columns)
{
    /// <summary>Un testo qualunque non ha nominativi nella colonna giusta.</summary>
    public bool Usable => Calls > 0 && Odd * 2 < Calls;

    public List<(string Text, bool Warn)> Summary()
    {
        if (!Usable) return new() { ("Non sembra una call history: nella colonna del nominativo non ci sono nominativi. Resta fuori.", true) };
        var l = new List<(string, bool)> { ($"{Rows} righe, {Calls} nominativi. Colonne: {string.Join(", ", Columns)}.", false) };
        if (Odd > 0) l.Add(($"{Odd} nominativi con una forma insolita: entrano lo stesso.", false));
        return l;
    }
}

public static class CallHistoryFiles
{
    /// <summary>Nome del file importato per un contest; <paramref name="contestId"/> vuoto = per tutti.</summary>
    public static string NameFor(string contestId) => contestId.Length == 0 ? "N1MM_history.txt" : contestId + "_history.txt";

    public static CallHistoryCheck Check(string path)
    {
        string text;
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        using (var rd = new StreamReader(fs)) text = rd.ReadToEnd();
        var h = CallHistory.Parse(text);
        int rows = text.Split('\n').Select(l => l.Trim()).Count(l => l.Length > 0 && !l.StartsWith('#') && !l.StartsWith("//", StringComparison.Ordinal) && !l.StartsWith("!!Order!!", StringComparison.OrdinalIgnoreCase));
        return new(path, rows, h.Count, h.Calls.Count(c => !LocatorDatabase.LooksLikeCall(c)), h.Columns);
    }

    /// <summary>
    /// Il file da usare: quello del contest (CQWWCW_history.txt); se non c'è, uno per tutti; per ultimo quello di un altro contest, come prima.
    /// Fra più file buoni vale il più recente.
    /// </summary>
    /// <param name="files">Nome e data dei file che hanno «history» nel nome.</param>
    public static string? Pick(IEnumerable<(string File, DateTime WhenUtc)> files, string contestId, IEnumerable<string> contestIds)
    {
        static bool Of(string file, string id, string after) => id.Length > 0 && Path.GetFileName(file).StartsWith(id + after, StringComparison.OrdinalIgnoreCase);
        var l = files.OrderByDescending(f => f.WhenUtc).ThenBy(f => f.File, StringComparer.OrdinalIgnoreCase).Select(f => f.File).ToList(); var ids = contestIds.ToList();
        return l.FirstOrDefault(f => Of(f, contestId, "_")) ?? l.FirstOrDefault(f => Of(f, contestId, "")) ?? l.FirstOrDefault(f => !ids.Any(i => Of(f, i, "_"))) ?? l.FirstOrDefault();
    }
}
