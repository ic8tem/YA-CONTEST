// YA-CONTEST — GPL-3.0-or-later
// Stazioni degli spot sulla mappa dei locatori (da 50 MHz in su): quali si mettono, dove, e che cosa fa un clic.
// Si mette solo chi ha un locatore certo: quello del paese sarebbe un posto inventato.
using YaContest.Core.Data;
using YaContest.Core.Geo;

namespace YaContest.Core.Contest;

/// <param name="Chat">Dalla chat ON4KST; falso = spot del cluster, di uno skimmer o di un'altra postazione.</param>
public sealed record MapStation(string Call, string Locator, bool Chat, double FreqKHz, DateTime TimeUtc)
{
    /// <summary>Si sa solo il quadrato (JN70): il segno sta al suo centro, e si disegna vuoto.</summary>
    public bool SquareOnly => Locator.Length < 6;
}

public enum MapClick
{
    /// <summary>Nella riga c'è già scritto qualcosa: non cambia niente.</summary>
    Refused,
    /// <summary>La radio trasmette: il nominativo va nel campo, la frequenza resta.</summary>
    CallOnly,
    /// <summary>Come un clic sulla band map: frequenza, modo e nominativo.</summary>
    GoThere,
}

public static class MapStations
{
    /// <summary>Segni al massimo sulla mappa, i più recenti; oltre <see cref="MaxNames"/> senza il nominativo scritto.</summary>
    public const int Max = 120, MaxNames = 40;
    /// <summary>Distanza dal segno (pixel) entro cui un clic vale per lui.</summary>
    public const double Reach = 7;

    /// <summary>
    /// Locatore certo della stazione, "" se non c'è: quello dichiarato in chat, poi quello nel commento dello spot (se non è quello di chi
    /// spotta), poi quello noto dal log, dalla call history o dalle banche dati. Se le banche dati danno quadrati diversi non è certo.
    /// </summary>
    /// <param name="spotter">Locatore noto di chi ha mandato lo spot.</param>
    /// <param name="known">Locatore noto della stazione, da qualunque fonte.</param>
    /// <param name="db">Che cosa dicono le banche dati.</param>
    public static string CertainLocator(string? chat, string? comment, string? spotter = null, string? known = null, LocatorResult? db = null)
    {
        if (Clean(chat) is { Length: > 0 } c) return c;
        if (Clean(SpotDistance.DxLocator(comment)) is { Length: > 0 } d && d != Clean(spotter)) return d;
        var k = Clean(known);
        bool doubtful = db is { Best: not null } && (db.Conflict || db.Suspicious) && k == Clean(db.Best);
        return doubtful ? "" : k;
    }

    static string Clean(string? loc)
    {
        loc = (loc ?? "").Trim().ToUpperInvariant();
        return Locator.IsValid(loc) ? loc.Length > 6 ? loc[..6] : loc : "";
    }

    /// <summary>Una volta sola per stazione (lo spot più recente), i più recenti davanti, al massimo <paramref name="max"/>.</summary>
    public static List<MapStation> Pick(IEnumerable<MapStation> all, int max = Max) =>
        all.Where(s => Locator.IsValid(s.Locator)).GroupBy(s => s.Call, StringComparer.OrdinalIgnoreCase).Select(g => g.MaxBy(s => s.TimeUtc)!)
           .OrderByDescending(s => s.TimeUtc).ThenBy(s => s.Call, StringComparer.Ordinal).Take(max).ToList();

    /// <summary>Indice del segno più vicino al clic, −1 se nessuno è a portata; a pari distanza il primo, cioè il più recente.</summary>
    public static int Nearest(IReadOnlyList<(double X, double Y)> marks, double x, double y, double reach = Reach)
    {
        int best = -1; double min = reach * reach;
        for (int i = 0; i < marks.Count; i++)
        {
            double dx = marks[i].X - x, dy = marks[i].Y - y, d = dx * dx + dy * dy;
            if (d < min || best < 0 && d <= min) { best = i; min = d; }
        }
        return best;
    }

    public static MapClick Click(bool lineWritten, bool onAir) => lineWritten ? MapClick.Refused : onAir ? MapClick.CallOnly : MapClick.GoThere;
}
