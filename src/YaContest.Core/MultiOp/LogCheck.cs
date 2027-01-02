// YA-CONTEST — GPL-3.0-or-later
// Due log stanno per fondersi: sono della stessa gara? Un PC rimasto sul log dell'anno scorso, o su quello di prova, riempirebbe
// di doppi il log di tutti. Contest diverso: lo rifiuta già la postazione principale.
using System.Globalization;

namespace YaContest.Core.MultiOp;

/// <summary>Un log in poche parole. <see cref="Id"/> è uguale in tutte le postazioni che si sono già scambiate i QSO.</summary>
public sealed record LogSummary(string Id, string Call, int Qsos, DateTime? FirstUtc = null, DateTime? LastUtc = null)
{
    public override string ToString()
    {
        static string D(DateTime? t) => t?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "";
        return (Call.Length > 0 ? Call + ", " : "") + (Qsos == 0 ? "nessun QSO" : $"{Qsos} QSO dal {D(FirstUtc)} al {D(LastUtc)}");
    }
}

/// <summary>I due log non sembrano della stessa gara: che cosa non torna, questo log e quello della postazione principale.</summary>
public sealed record LogDifference(string Reason, LogSummary Mine, LogSummary Theirs);

public static class LogCheck
{
    /// <summary>Fra la fine di un log e l'inizio dell'altro: in gara due postazioni non stanno tanto senza QSO una dopo l'altra.</summary>
    public static readonly TimeSpan MaxGap = TimeSpan.FromHours(3);

    /// <summary>Null se si possono unire senza chiedere: già uniti, o stesso nominativo e stesse ore (o uno dei due vuoto). Il nominativo diverso si chiede sempre.</summary>
    public static LogDifference? Compare(LogSummary mine, LogSummary theirs)
    {
        if (mine.Id == theirs.Id) return null;
        if (mine.Call.Length > 0 && theirs.Call.Length > 0 && !string.Equals(mine.Call, theirs.Call, StringComparison.OrdinalIgnoreCase))
            return new($"il nominativo è diverso ({mine.Call} qui, {theirs.Call} là)", mine, theirs);
        if (mine.Qsos == 0 || theirs.Qsos == 0) return null;
        if (mine.FirstUtc - theirs.LastUtc > MaxGap || theirs.FirstUtc - mine.LastUtc > MaxGap)
            return new("i QSO non sono delle stesse ore", mine, theirs);
        return null;
    }

    /// <summary>Log già uniti, ma con un altro nominativo (stazione cambiata su un PC solo): un avviso, i QSO continuano a passare. Vuoto se va bene.</summary>
    public static string OtherCall(LogSummary mine, LogSummary? theirs) =>
        theirs == null || mine.Id != theirs.Id || mine.Call.Length == 0 || theirs.Call.Length == 0 || string.Equals(mine.Call, theirs.Call, StringComparison.OrdinalIgnoreCase) ? ""
            : $". ATTENZIONE: qui il log è di {mine.Call}, là di {theirs.Call}. Tutte le postazioni devono avere la stessa stazione: correggila in Impostazioni › Dati e categoria di questo contest";
}
