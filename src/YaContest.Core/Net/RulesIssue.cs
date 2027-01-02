// YA-CONTEST — GPL-3.0-or-later
// Testo della segnalazione su GitHub coi regolamenti cambiati (.github/workflows/regolamenti.yml, tools/regole, tools/rilascio.sh). È pubblica:
// ci vanno solo i nomi dei contest e gli indirizzi dei regolamenti, tutti e due dalle definizioni. Dalle pagine lette non si prende niente.
using System.Text;
using System.Text.RegularExpressions;

namespace YaContest.Core.Net;

public static class RulesIssue
{
    /// <summary>Il titolo con cui tools/rilascio.sh ritrova la segnalazione aperta: lo stesso testo è scritto anche lì.</summary>
    public const string Title = "Regolamenti dei contest da riguardare";
    /// <summary>GitHub accetta fino a 65.536 caratteri.</summary>
    public const int MaxLength = 60_000;

    /// <summary>Un nome senza i segni che GitHub legge come formato, collegamenti, @persone o #numeri.</summary>
    public static string Plain(string name) => Regex.Replace(Regex.Replace(name, @"[^\p{L}\p{N} .,'’/()&+–-]", " "), " +", " ").Trim();

    /// <summary>L'indirizzo pubblico, senza utente e password; vuoto se non è una pagina web.</summary>
    public static string Address(string url) =>
        Uri.TryCreate(url.Trim(), UriKind.Absolute, out var u) && u.Scheme is "http" or "https" ? $"<{new UriBuilder(u) { UserName = "", Password = "" }.Uri.AbsoluteUri}>" : "";

    /// <param name="review">I regolamenti da riguardare.</param>
    /// <param name="defs">Contest → nome e indirizzo nelle definizioni di adesso: quelli che non ci sono più non si scrivono.</param>
    /// <param name="changedNow">I contest cambiati in questo controllo.</param>
    /// <returns>Testo della segnalazione (vuoto = niente da riguardare) e del commento coi soli nuovi (vuoto = nessuno).</returns>
    public static (string Body, string Comment) Compose(IEnumerable<RulesWatcher.Pending> review, IReadOnlyDictionary<string, (string Name, string Url)> defs, IReadOnlyCollection<string> changedNow, DateTime nowUtc)
    {
        var l = review.Where(r => defs.ContainsKey(r.ContestId)).OrderByDescending(r => r.SinceUtc).ThenBy(r => r.ContestId, StringComparer.Ordinal).ToList();
        if (l.Count == 0) return ("", "");
        string Row(RulesWatcher.Pending r, bool since) => $"- {Plain(defs[r.ContestId].Name)}{(since ? $", dal {r.SinceUtc:dd/MM/yyyy}" : "")}: {Address(defs[r.ContestId].Url)}\n";
        var body = Cut("La pagina di questi regolamenti è diversa da quella del mese prima. Può essere una regola nuova o solo una data: va guardata a mano.\n\n",
            l.Select(r => Row(r, true)), "\nChe cosa fare: docs/PUBBLICARE.md, «I regolamenti cambiati». Questa segnalazione si aggiorna e si chiude da sola.\n");
        var now = l.Where(r => changedNow.Contains(r.ContestId)).ToList();
        return (body, now.Count == 0 ? "" : Cut($"Cambiati nel controllo del {nowUtc:dd/MM/yyyy}:\n\n", now.Select(r => Row(r, false)), ""));
    }

    static string Cut(string head, IEnumerable<string> rows, string tail)
    {
        var t = new StringBuilder(head); int left = 0;
        foreach (var r in rows) if (left > 0 || t.Length + r.Length + tail.Length > MaxLength - 200) left++; else t.Append(r);
        if (left > 0) t.Append($"\nAltri {left} sono nel riepilogo di Actions › regolamenti.\n");
        return t.Append(tail).ToString();
    }
}
