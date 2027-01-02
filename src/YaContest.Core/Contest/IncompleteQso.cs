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
            .Where(t => !t.f.Optional && (q.Exch(t.i).Trim().Length == 0 && !(t.f.Kind == "rst" && q.RcvdRst.Length > 0) || IsShort(engine, t.f, q.Exch(t.i), q.Band, q.Call)))
            .Select(t => (t.f.Label.Length > 0 ? t.f.Label : t.f.Id) + (q.Exch(t.i).Trim().Length > 0 ? " completo (6 caratteri)" : "")).ToList();
    }

    /// <summary>Del locatore c'è solo il quadrato («JN61»), in un contest a chilometri che lo vuole di 6 caratteri.</summary>
    public static bool IsShort(ScoringEngine engine, ExchangeField f, string? v, string band, string call) =>
        engine.Def.Distance != null && f.Kind == "locator" && (v ?? "").Trim() is { Length: 4 } s && Geo.Locator.IsValid(s) && !engine.LocatorComplete(f, s, band, call);

    /// <summary>
    /// Che cosa manca a uno scambio cominciato, per chiederlo da solo: "loc", "nr", o "" se mancano tutt'e due, qualcos'altro o niente.
    /// Sempre "" nei contest senza locatore.
    /// </summary>
    public static string Piece(ScoringEngine engine, string call, IReadOnlyList<string> values, string band)
    {
        var fields = engine.FieldsFor(call, values.ToArray());
        if (engine.Def.IsStationLog || !fields.Any(f => f.Kind is "locator" or "locator4")) return "";
        var res = new HashSet<string>();
        for (int i = 0; i < fields.Count && i < values.Count; i++)
        {
            var f = fields[i];
            if (f.Optional || f.Kind == "rst") continue;
            bool loc = f.Kind is "locator" or "locator4", empty = string.IsNullOrWhiteSpace(values[i]);
            if (empty || loc && values[i].Trim().Length < (f.Kind == "locator" && !engine.AllowsLocator4(band, call) ? 6 : 4)) res.Add(loc ? "loc" : f.Kind == "serial" ? "nr" : "");
        }
        return res.Count == 1 ? res.First() : "";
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
