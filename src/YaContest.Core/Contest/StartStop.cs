// YA-CONTEST — GPL-3.0-or-later
// Quando fermarsi a chiedere all'avvio (il log dell'ultima volta non si trova) e alla chiusura (gara, trasmissione, QSO a metà).
namespace YaContest.Core.Contest;

public static class StartStop
{
    /// <summary>Il log dell'ultima volta c'era e adesso non si trova: chiavetta, disco di rete o cloud non ancora pronti. Un log mai scritto
    /// (contest solo aperto, senza QSO) non manca a nessuno.</summary>
    /// <param name="seen">Il file c'era sul disco; null = impostazioni di prima, che non lo dicono: conta solo fuori dalla cartella di serie.</param>
    public static bool LogGone(string file, bool? seen, string standardFolder, Func<string, bool> exists)
    {
        if (string.IsNullOrWhiteSpace(file) || seen == false) return false;
        if (seen == null && Same(Path.GetDirectoryName(file), standardFolder)) return false;
        return !exists(file);
    }

    static bool Same(string? a, string b) => a != null && Path.TrimEndingDirectorySeparator(a).Equals(Path.TrimEndingDirectorySeparator(b), StringComparison.OrdinalIgnoreCase);

    /// <summary>Perché chiedere prima di chiudere; vuoto = si chiude subito.</summary>
    /// <param name="call">Nominativo scritto e non ancora registrato.</param>
    public static List<string> BeforeClosing(bool contest, bool transmitting, string call)
    {
        var l = new List<string>();
        if (transmitting) l.Add("Stai trasmettendo: il messaggio si interrompe.");
        if (call.Trim().Length > 0) l.Add($"Il QSO con {call.Trim()} non è ancora nel log: si perde.");
        if (contest) l.Add("La gara è in corso.");
        return l;
    }
}
