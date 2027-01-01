// YA-CONTEST — GPL-3.0-or-later
// QSO con lo scambio ricevuto a metà: salvarlo (il numero è usato, il corrispondente ha il QSO buono) o no lo decide l'operatore.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public static class IncompleteQso
{
    /// <summary>Campi obbligatori dello scambio ricevuto che non ci sono, col nome che hanno nella riga di inserimento.</summary>
    public static List<string> Missing(ScoringEngine engine, Qso q)
    {
        if (engine.Def.IsStationLog) return new();
        return engine.FieldsFor(q.Call, q.RcvdExch).Select((f, i) => (f, i))
            .Where(t => !t.f.Optional && q.Exch(t.i).Trim().Length == 0 && !(t.f.Kind == "rst" && q.RcvdRst.Length > 0))
            .Select(t => t.f.Label.Length > 0 ? t.f.Label : t.f.Id).ToList();
    }

    public static string Title(IReadOnlyList<string> missing) => "QSO non valido: manca " + string.Join(", ", missing);

    /// <param name="serial">Nel contest si manda un progressivo.</param>
    /// <param name="nr">Il numero di questo QSO; null = non ancora chiesto al master.</param>
    public static string IfSaved(string call, bool serial, int? nr) =>
        $"Se lo salvi: {(serial ? $"il numero{Nr(nr)} è usato, " : "")}{call} ha il QSO buono nel suo log e l'errore resta nel tuo.";

    public static string IfNotSaved(string call, bool serial, int? nr) =>
        $"Se non lo salvi: {call} non ti trova quando controllano il suo log{(serial ? $", e il numero{Nr(nr)} resta per il prossimo" : " e perde il QSO")}.";

    /// <summary>La stessa spiegazione accanto all'impostazione.</summary>
    public const string Help = "Con Ctrl+Invio, quando manca un pezzo dello scambio. Salvarlo: il numero è usato, il collega ha il QSO buono nel suo log e l'errore resta nel tuo. "
        + "Non salvarlo: il collega non ti trova quando controllano il suo log, e il numero resta per il prossimo.";

    static string Nr(int? nr) => nr is int n ? $" {n:000}" : "";
}
