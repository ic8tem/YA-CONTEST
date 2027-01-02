// YA-CONTEST — GPL-3.0-or-later
// Il primo log: chi non ne ha mai avuto uno sceglie da dove cominciare, invece di trovarsi dentro un contest scelto dal programma.
namespace YaContest.Core.Contest;

public enum StartChoice { None, Contest, Station, Practice, Arrival }

public static class FirstStart
{
    /// <summary>Non c'è mai stato un log: né nelle impostazioni (chi aggiorna ce l'ha sempre) né nella cartella dei log.</summary>
    public static bool Ask(string lastLogFile, bool anyLog) => string.IsNullOrWhiteSpace(lastLogFile) && !anyLog;

    /// <summary>Nella cartella c'è almeno un log. Se non si riesce a guardare si risponde sì: nel dubbio tutto resta come prima.</summary>
    public static bool AnyLog(string folder)
    {
        try { return Directory.Exists(folder) && Directory.EnumerateFiles(folder, "*.yalog").Any(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return true; }
    }

    /// <summary>Le tre scelte, nell'ordine in cui si mostrano.</summary>
    public static readonly IReadOnlyList<(StartChoice Choice, string Button, string Text)> Choices = new[]
    {
        (StartChoice.Contest, "Comincia un contest", "Scegli una gara: l'elenco si apre sui prossimi 30 giorni."),
        (StartChoice.Station, "Log di stazione", "I QSO di tutti i giorni, fuori dai contest, sempre nello stesso log."),
        (StartChoice.Practice, "Log di prova", "Per imparare: i QSO si scrivono come in gara, ma non si trasmette, non si manda niente in rete e non si esporta. Si cancella quando vuoi."),
    };

    /// <summary>Le tre scelte e, se non è spenta, la finestra per chi ha già log e messaggi altrove (File › Importa).</summary>
    public static IEnumerable<(StartChoice Choice, string Button, string Text)> Offer(bool arrival) => arrival
        ? Choices.Append((StartChoice.Arrival, "Arrivo da un altro programma", "Porta qui i log, i messaggi F1–F12 e le call history di N1MM, o un file Cabrillo, ADIF o EDI."))
        : Choices;
}
