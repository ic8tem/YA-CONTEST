// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Geo;

namespace YaContest.Core.Data;

/// <summary>Locatore atteso per una stazione e da dove viene («QSO precedente», «call history», «MasterVHF.dta»…).</summary>
public sealed record ExpectedLocator(string Locator, string Source);

/// <summary>
/// Contest VHF con scambio di locatore: il locatore scritto è diverso da quello del QSO precedente con la stessa stazione
/// in questo log, dalla call history o dalle banche dati (MasterVHF.dta, CALL3, EME/GHz, vhf.csv)? Allora prima di
/// registrare il programma chiede conferma (decisione dell'utente: un locatore copiato male costa il QSO nel controllo).
/// </summary>
public static class LocatorConfirm
{
    /// <summary>Nome breve della fonte, per il messaggio.</summary>
    public static string SourceName(LocatorSource s) => s switch
    {
        LocatorSource.CallHistory => "call history",
        LocatorSource.MasterVhf => "MasterVHF.dta",
        LocatorSource.Call3 => "CALL3",
        LocatorSource.EmeDb => "banca dati EME/GHz",
        LocatorSource.VhfCsv => "vhf.csv",
        _ => "banche dati",
    };

    /// <summary>Stesso locatore alla precisione comune (4 o 6 caratteri; l'8 conta come 6).</summary>
    public static bool Same(string a, string b)
    {
        a = a.Trim(); b = b.Trim();
        int n = Math.Min(Math.Min(a.Length, b.Length), 6);
        if (n < 4) return true;   // niente da confrontare
        return string.Equals(a[..n], b[..n], StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Locatore atteso diverso da quello scritto, o null se combacia o non si sa nulla. Ordine: QSO precedente in questo log
    /// (vale anche contro le banche dati), call history, poi le banche dati: se il locatore scritto è uno dei candidati
    /// (stazioni note in più quadrati) non si chiede nulla.
    /// </summary>
    public static ExpectedLocator? Mismatch(string written, string? previousQso, string? callHistory, IReadOnlyList<LocatorCandidate>? databases)
    {
        written = written.Trim().ToUpperInvariant();
        if (written.Length < 4 || !Locator.IsValid(written)) return null;
        if (Usable(previousQso)) return Same(written, previousQso!) ? null : new ExpectedLocator(Norm(previousQso!), "QSO precedente");
        if (Usable(callHistory)) return Same(written, callHistory!) ? null : new ExpectedLocator(Norm(callHistory!), "call history");
        var db = databases?.Where(c => Usable(c.Locator)).ToList();
        if (db == null || db.Count == 0) return null;
        if (db.Any(c => Same(written, c.Locator))) return null;
        var best = db[0];
        return new ExpectedLocator(Norm(best.Locator), SourceName(best.Source));
    }

    /// <summary>Testo della domanda: «JN61FW atteso (call history): registro JN61FX?».</summary>
    public static string Question(ExpectedLocator e, string written) => $"{e.Locator} atteso ({e.Source}): registro {written.Trim().ToUpperInvariant()}?";

    /// <summary>
    /// Locatore proposto dal programma e registrato senza scriverlo né confermarlo: il QSO va segnato «locatore non confermato», a meno
    /// che la stazione l'abbia già dato in un altro QSO di questo log.
    /// </summary>
    public static bool Unconfirmed(bool proposed, string call, string? locator, IEnumerable<Model.Qso> log) =>
        proposed && Usable(locator) && !log.Any(q => !q.LocUnconfirmed && !q.XQso && q.Call.Equals(call.Trim(), StringComparison.OrdinalIgnoreCase)
            && q.RcvdExch.Any(v => v is { Length: >= 6 } && Locator.IsValid(v) && Same(v, locator!)));

    /// <summary>Solo il quadrato dalla call history («JN54») e il locatore intero dalle banche dati («JN54AA»): vale quello intero.</summary>
    public static string Fuller(string locator, string? other) =>
        locator.Trim().Length == 4 && other is { Length: >= 6 } && other.StartsWith(locator.Trim(), StringComparison.OrdinalIgnoreCase) ? other.ToUpperInvariant() : locator;

    static bool Usable(string? l) => l != null && l.Trim().Length >= 4 && Locator.IsValid(l.Trim());
    static string Norm(string l) { l = l.Trim().ToUpperInvariant(); return l.Length > 6 ? l[..6] : l; }
}
