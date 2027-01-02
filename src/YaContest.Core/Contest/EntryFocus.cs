// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Contest;

/// <summary>
/// Giro del cursore nella riga del QSO. Posizioni: 0 nominativo, 1 RST che invio, dalla 2 in poi i campi che ricevo.
/// Tab e Maiusc+Tab passano per tutti; Spazio, Invio ed ESM vanno veloci e saltano i rapporti già scritti.
/// </summary>
public static class EntryFocus
{
    public const int Call = 0, SentRst = 1, FirstRcvd = 2;

    /// <param name="from">Posizione del cursore.</param>
    /// <param name="rcvdFilledRst">Per ogni campo che ricevo: vero se è un rapporto già scritto.</param>
    /// <param name="every">Tab: nessun campo si salta.</param>
    public static int Next(int from, IReadOnlyList<bool> rcvdFilledRst, bool back, bool every)
    {
        int n = FirstRcvd + rcvdFilledRst.Count;
        for (int k = 1; k < n; k++)
        {
            int p = (((from + (back ? -k : k)) % n) + n) % n;
            if (every) return p;
            if (p == SentRst || (!back && p >= FirstRcvd && rcvdFilledRst[p - FirstRcvd])) continue;
            return p;
        }
        return from;
    }

    /// <summary>
    /// Che cosa selezionare entrando in un campo: nel rapporto la seconda cifra (con «2» il 59 diventa 52), negli altri tutto.
    /// </summary>
    public static (int Start, int End) Selection(bool rst, string? text)
    {
        int len = (text ?? "").Length;
        return rst && len >= 2 ? (1, 2) : (0, len);
    }
}
