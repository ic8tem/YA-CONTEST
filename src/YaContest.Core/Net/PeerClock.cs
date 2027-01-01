// YA-CONTEST — GPL-3.0-or-later
// Ora dei PC in rete a confronto: domanda e risposta fra due postazioni, scarto col metodo di NTP, tenendo conto del tempo di
// andata e ritorno. Serve solo ad avvisare, e funziona anche senza Internet.
namespace YaContest.Core.Net;

public sealed class PeerClock
{
    public const double LimitSeconds = 2;
    const int Keep = 8;
    static readonly TimeSpan Fresh = TimeSpan.FromMinutes(5);
    readonly Dictionary<string, Queue<(TimeSpan Offset, TimeSpan RoundTrip, DateTime At)>> _of = new(StringComparer.OrdinalIgnoreCase);

    /// <param name="t1">Partenza della domanda, ora di questo PC.</param>
    /// <param name="t2">Arrivo della domanda, ora dell'altro.</param>
    /// <param name="t3">Partenza della risposta, ora dell'altro.</param>
    /// <param name="t4">Arrivo della risposta, ora di questo PC.</param>
    /// <returns>Scarto positivo = l'altro è avanti; il suo errore non supera mai metà del tempo di andata e ritorno.</returns>
    public static (TimeSpan Offset, TimeSpan RoundTrip) Measure(DateTime t1, DateTime t2, DateTime t3, DateTime t4) =>
        (TimeSpan.FromTicks(((t2 - t1).Ticks + (t3 - t4).Ticks) / 2), (t4 - t1) - (t3 - t2));

    public void Add(string station, DateTime t1, DateTime t2, DateTime t3, DateTime t4)
    {
        var m = Measure(t1, t2, t3, t4);
        if (m.RoundTrip < TimeSpan.Zero || m.RoundTrip > TimeSpan.FromSeconds(10)) return;   // orologio cambiato a metà, o rete ferma
        if (!_of.TryGetValue(station, out var l)) _of[station] = l = new();
        l.Enqueue((m.Offset, m.RoundTrip, t4)); while (l.Count > Keep) l.Dequeue();
    }

    /// <summary>La misura migliore delle ultime otto: quella col viaggio più breve.</summary>
    public (TimeSpan Offset, TimeSpan RoundTrip, DateTime At)? Of(string station) => _of.TryGetValue(station, out var l) && l.Count > 0 ? l.MinBy(x => x.RoundTrip) : null;

    /// <summary>Avviso se un PC, sentito negli ultimi cinque minuti, ha di sicuro più di 2 secondi di differenza da questo; null se vanno d'accordo.</summary>
    public string? Warning(DateTime nowUtc)
    {
        var off = _of.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).Select(k => (Name: k, M: Of(k)!.Value))
            
            .Where(x => (nowUtc - x.M.At).Duration() < Fresh && Math.Abs(x.M.Offset.TotalSeconds) - x.M.RoundTrip.TotalSeconds / 2 > LimitSeconds).ToList();
        return off.Count == 0 ? null : "Gli orologi dei PC in rete non vanno d'accordo: " + string.Join(", ", off.Select(x => $"{x.Name} è {(x.M.Offset > TimeSpan.Zero ? "avanti" : "indietro")} di {Text(x.M.Offset)}"))
            + " rispetto a questo. Gli orari dei QSO non corrisponderanno: sincronizza l'ora dei PC";
    }

    static string Text(TimeSpan t) { var s = Math.Abs(t.TotalSeconds); return s < 60 ? $"{s:0.0} s" : s < 3600 ? $"{s / 60:0.0} minuti" : $"{s / 3600:0.0} ore"; }
}
