// YA-CONTEST — GPL-3.0-or-later
// Da 50 MHz in su: QSO lasciati a metà perché la stazione è sparita. Si tengono da parte coi pezzi già copiati; il progressivo no,
// torna libero per il prossimo e chi richiama ne riceve uno nuovo. L'elenco sta nel file del log.
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

public sealed class UnfinishedQso
{
    public DateTime TimeUtc { get; set; }
    public string Call { get; set; } = "";
    /// <summary>Chi l'ha sentita, dove ognuno usa il suo nominativo; vuoto = il titolare. Le altre voci non c'entrano con lui.</summary>
    public string Operator { get; set; } = "";
    public double FreqKHz { get; set; }
    public string Band { get; set; } = "";
    public Mode Mode { get; set; }
    public string SentRst { get; set; } = "";
    /// <summary>Pezzi ricevuti, per nome del campo.</summary>
    public Dictionary<string, string> Got { get; set; } = new();
    /// <summary>Campi riempiti dal programma e non confermati.</summary>
    public List<string> Proposed { get; set; } = new();
    public string Note { get; set; } = "";
    /// <summary>Pezzi scritti nella riga libera e non riconosciuti («JN5», un locatore a metà).</summary>
    public string Rest { get; set; } = "";
    /// <summary>Dov'era girata l'antenna; null = non si sa.</summary>
    public int? Azimuth { get; set; }

    public bool Is(string call, string band, string op = "") => Operator.Equals(op, StringComparison.OrdinalIgnoreCase) && Call.Equals(call.Trim(), StringComparison.OrdinalIgnoreCase) && Band.Equals(band, StringComparison.OrdinalIgnoreCase);

    /// <summary>«DL1ABC 2 m 017 JN5»: nominativo e quello che si è copiato davvero, senza rapporto né valori proposti.</summary>
    public string Text => string.Join(" ", new[] { Call, BandTimes.Name(Band) }.Concat(Got.Where(g => g.Key != "rst" && g.Value.Length > 0 && !Proposed.Contains(g.Key)).Select(g => g.Value)).Append(Rest).Where(t => t.Length > 0));

    /// <summary>Dove rimettere <see cref="Rest"/> senza la riga libera: nel locatore se è vuoto e il pezzo è un suo inizio, altrimenti nella nota.</summary>
    public (string Loc, string Note) RestInFields(bool locEmpty)
    {
        var t = Rest.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        int i = locEmpty ? t.FindIndex(LocStart.IsMatch) : -1;
        var loc = i < 0 ? "" : t[i];
        if (i >= 0) t.RemoveAt(i);
        return (loc, string.Join(" ", t.Prepend(Note).Where(x => x.Length > 0)));
    }

    static readonly System.Text.RegularExpressions.Regex LocStart = new(@"^[A-R]{2}(\d{1,2}|\d\d[A-X]{1,2})?$");
}

public static class UnfinishedQsos
{
    public const int Max = 50;

    /// <summary>In testa all'elenco; la stessa stazione sulla stessa banda prende il posto di com'era prima.</summary>
    public static List<UnfinishedQso> Add(IEnumerable<UnfinishedQso> list, UnfinishedQso q) =>
        list.Where(x => !x.Is(q.Call, q.Band, q.Operator)).Prepend(q).Take(Max).ToList();

    public static List<UnfinishedQso> Remove(IEnumerable<UnfinishedQso> list, string call, string band, string op = "") => list.Where(x => !x.Is(call, band, op)).ToList();

    /// <summary>
    /// Registrato (o messo di nuovo da parte) <paramref name="call"/>: le voci che non servono più. <paramref name="taken"/>, la voce ripresa
    /// dall'elenco, va via anche se intanto il nominativo è stato corretto («DL1AB» → DL1ABC).
    /// </summary>
    public static List<UnfinishedQso> Done(IEnumerable<UnfinishedQso> list, string call, string band, UnfinishedQso? taken, string op = "") =>
        list.Where(x => x.Is(call, band, op) || x == taken && x.Band.Equals(band, StringComparison.OrdinalIgnoreCase) && EntryLine.SameStation(x.Call, call)).ToList();

    /// <summary>Annullata la registrazione: le voci tolte tornano, salvo quelle rifatte nel frattempo.</summary>
    public static List<UnfinishedQso> Back(IReadOnlyList<UnfinishedQso> list, IEnumerable<UnfinishedQso> gone) =>
        gone.Where(g => !list.Any(x => x.Is(g.Call, g.Band, g.Operator))).Concat(list).Take(Max).ToList();

    /// <summary>
    /// Il tasto delle attese (Alt+A) mette fra i QSO da finire invece che fra chi aspetta: da 50 MHz in su, se alla stazione si è già
    /// risposto o se si è copiato qualcosa dello scambio, e sempre in S&amp;P.
    /// </summary>
    public static bool Instead(double khz, bool run, bool typed, bool answered) => khz >= 50000 && (!run || typed || answered);
}
