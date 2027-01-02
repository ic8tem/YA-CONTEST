// YA-CONTEST — GPL-3.0-or-later
// Freno agli errori imprevisti. Il primo ferma la trasmissione e si fa vedere; lo stesso errore che torna a ogni giro di un timer si conta e
// basta, se no fermerebbe ogni trasmissione e coprirebbe lo schermo di avvisi.
namespace YaContest.Core.Diag;

public sealed class FaultBrake
{
    readonly Dictionary<string, (DateTime Last, int Count)> _seen = new();
    /// <summary>Lo stesso errore tace finché non passa un minuto senza.</summary>
    public TimeSpan Quiet { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>Errore nuovo (o tornato dopo un po'): da mostrare, fermando la trasmissione. <paramref name="count"/> = quante volte di fila è successo.</summary>
    public bool IsNew(Exception ex, DateTime utc, out int count)
    {
        ex = ex.GetBaseException();
        var key = ex.GetType().FullName + "|" + (ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim() ?? ex.Message);
        bool known = _seen.TryGetValue(key, out var s) && utc - s.Last < Quiet;
        if (!known && _seen.Count > 200) _seen.Clear();
        count = known ? s.Count + 1 : 1;
        _seen[key] = (utc, count);
        return !known;
    }
}
