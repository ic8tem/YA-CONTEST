// YA-CONTEST — GPL-3.0-or-later
// «Apri il tabellone»: la pagina dove si vedono i punteggi degli altri. Nessuno dei siti ha qui un indirizzo certo per il singolo contest:
// si apre la pagina principale e si dice con quale nome cercarlo.
namespace YaContest.Core.Net;

/// <param name="Contest">Nome del contest su quel sito.</param>
public sealed record ScoreBoardPage(string Name, string Url, string Contest);

public static class ScoreBoards
{
    /// <summary>Tabelloni dei server scelti in Impostazioni › Rete, anche se l'invio è spento; senza scelte contestonlinescore.com.</summary>
    public static List<ScoreBoardPage> For(OnlineScoreSettings? s, string cabrillo, string categoryBand = "")
    {
        var l = (s?.BuildServers() ?? new()).Select(x => Page(x, cabrillo, categoryBand)).OfType<ScoreBoardPage>().GroupBy(p => p.Url).Select(g => g.First()).ToList();
        if (l.Count == 0) l.Add(Page(ScoreServer.Cosb("", ""), cabrillo, categoryBand)!);
        return l;
    }

    /// <summary>Solo il sito: via percorso d'invio, parametri, e utente e password se sono scritti nell'indirizzo.</summary>
    static ScoreBoardPage? Page(ScoreServer s, string cabrillo, string band)
    {
        if (!Uri.TryCreate(s.Url, UriKind.Absolute, out var u) || u.Scheme is not ("http" or "https")) return null;
        var url = s.Service == ScoreService.ContestRun ? "https://contest.run/" : $"{u.Scheme}://{u.Authority}/";   // le pagine di contest.run sono in https, l'invio no
        return new(s.Name, url, s.ContestIdFor(cabrillo, band));
    }
}
