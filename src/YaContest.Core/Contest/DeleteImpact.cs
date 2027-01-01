// YA-CONTEST — GPL-3.0-or-later
// Cosa si perde togliendo un QSO dal log, e il testo della domanda «Cancello?» (DeleteDialog).
using YaContest.Core.Model;

namespace YaContest.Core.Contest;

/// <summary>Moltiplicatori che nessun altro QSO darebbe, e punti in meno sul punteggio finale.</summary>
public sealed record DeleteLoss(IReadOnlyList<string> Mults, long Score);

public static class DeleteImpact
{
    /// <summary>
    /// Rifà il punteggio senza quel QSO, su copie e con un motore a parte: un moltiplicatore che passa a un QSO fatto dopo non è
    /// perso. Il log passato è quello del motore, già calcolato.
    /// </summary>
    public static DeleteLoss Of(ScoringEngine engine, IReadOnlyList<Qso> log, IEnumerable<Qtc> qtcs, long scoreNow, long id)
    {
        var q = log.FirstOrDefault(x => x.Id == id);
        if (q == null || !q.Counts) return new(Array.Empty<string>(), 0);
        var rest = log.Where(x => x.Id != id).Select(OverlayScore.Copy).ToList();
        var after = engine.Twin().Score(rest, qtcs);
        var left = rest.SelectMany(x => x.NewMults).GroupBy(m => m).ToDictionary(g => g.Key, g => g.Count());
        var lost = log.SelectMany(x => x.NewMults).GroupBy(m => m).Where(g => g.Count() > left.GetValueOrDefault(g.Key)).Select(g => g.Key).ToList();
        return new(lost, Math.Max(0, scoreNow - after.Score));
    }

    /// <summary>«IK1ABC, 20 m CW, 14:05 UTC del 24/10/2026.», poi la postazione che l'ha fatto e cosa si perde.</summary>
    /// <param name="station">Nome dell'altra postazione che ha registrato il QSO; null se è di questa.</param>
    public static string Question(Qso q, DeleteLoss loss, string? station = null, IFormatProvider? fmt = null)
    {
        var s = $"{q.Call}, {Where(q.Band, q.Mode)}, {q.TimeUtc:HH:mm} UTC del {q.TimeUtc:dd/MM/yyyy}.";
        if (!string.IsNullOrEmpty(station)) s += $"\n\nL'ha fatto la postazione {station}: si cancella anche da lei.";
        if (loss.Mults.Count > 0) s += $"\n\n⚠ Perdi {(loss.Mults.Count == 1 ? "il moltiplicatore" : "i moltiplicatori")} {string.Join(", ", loss.Mults)}: il punteggio scende di {loss.Score.ToString("N0", fmt)}.";
        else if (loss.Score > 0) s += $"\n\nIl punteggio scende di {loss.Score.ToString("N0", fmt)}.";
        return s;
    }

    public static string Question(Qtc t) =>
        $"QTC {t.Group} {(t.Sent ? "mandato a " + t.ReceiverCall : "ricevuto da " + t.SenderCall)}, {Where(t.Band, t.Mode)}, {t.TimeUtc:HH:mm} UTC del {t.TimeUtc:dd/MM/yyyy}: {t.QsoTime} {t.QsoCall} {t.QsoNr}.";

    static string Where(string band, Mode m) => $"banda {band} {m}";
}
