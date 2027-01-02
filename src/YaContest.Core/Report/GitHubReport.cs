// YA-CONTEST — GPL-3.0-or-later
// Conferme «funziona / non funziona» e segnalazioni di un problema: qui si preparano il testo e l'indirizzo della pagina di GitHub già
// compilata. Niente parte da solo: la pagina si apre nel browser e chi scrive decide se mandarla.
using System.Globalization;
using System.Text;

namespace YaContest.Core.Report;

public static class GitHubPage
{
    public const string Repo = "https://github.com/ic8tem/YA-CONTEST";
    /// <summary>Il ramo a cui si propongono le conferme: quello principale del progetto.</summary>
    public const string Branch = "main";
    /// <summary>
    /// Lunghezza massima dell'indirizzo. Windows ne apre fino a circa 2080 caratteri; GitHub ne accetta di più, ma a chi non è ancora entrato
    /// rimanda alla pagina d'accesso con l'indirizzo codificato un'altra volta, quasi il doppio.
    /// </summary>
    public const int MaxUrl = 2000;

    public static bool Fits(string url) => url.Length <= MaxUrl;
    public static string NewFile(string path, string text) => $"{Repo}/new/{Branch}?filename={E(path)}&value={E(text)}";
    public static string NewIssue(string title, string body) => $"{Repo}/issues/new?title={E(title)}&body={E(body)}";

    /// <summary>Tutto codificato tranne lettere, cifre, punto e trattini: su Linux l'indirizzo passa dalla riga di comando.</summary>
    static string E(string s) => Uri.EscapeDataString(s).Replace("~", "%7E");
}

/// <summary>Una conferma: un file di testo, una riga «campo: valore» per dato. Lo stesso formato lo controlla tools/controlla-conferme.py.</summary>
public sealed class Confirmation
{
    public const int MaxModel = 60, MaxNotes = 500;

    public Confirmation(UntestedItem item, DateTime utc, string token) { Item = item; Utc = utc; Token = token; }
    public UntestedItem Item { get; }
    public DateTime Utc { get; }
    /// <summary>Otto cifre esadecimali a caso: due conferme dello stesso giorno non hanno lo stesso nome.</summary>
    public string Token { get; }
    public static string NewToken() => Guid.NewGuid().ToString("N")[..8];

    public bool Works { get; set; }
    public string Version { get; set; } = "";
    public string System { get; set; } = "";
    public string Model { get; set; } = "";
    public string Notes { get; set; } = "";
    /// <summary>Solo se l'utente lo scrive.</summary>
    public string Call { get; set; } = "";
    public string OwnLocator { get; set; } = "";

    public string FilePath => $"conferme/{Item.Id}/{Utc.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{Token}.txt";

    public string Text()
    {
        var sb = new StringBuilder();
        void L(string k, string v) { if (v.Length > 0) sb.Append(k).Append(": ").Append(v).Append('\n'); }
        L("formato", "1");
        L("voce", Item.Id);
        L("apparato", PublicText.Clean(Item.Name, null, true, 120));
        L("modello", PublicText.Clean(Model, OwnLocator, true, MaxModel));
        L("esito", Works ? "funziona" : "non funziona");
        L("versione", Version);
        L("sistema", System);
        L("data", Utc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        L("nominativo", PublicText.CallOrEmpty(Call));
        L("note", PublicText.Clean(Notes, OwnLocator, true, MaxNotes));
        return sb.ToString();
    }

    public string Url() => GitHubPage.NewFile(FilePath, Text());
}

/// <summary>Un problema: diventa una Issue già compilata.</summary>
public sealed class ProblemReport
{
    public const int MaxField = 1500;

    public string Doing { get; set; } = "";
    public string Happened { get; set; } = "";
    /// <summary>«sì», «no», «non so».</summary>
    public string Again { get; set; } = "";
    public string Call { get; set; } = "";
    public string Version { get; set; } = "";
    public string System { get; set; } = "";
    public string Contest { get; set; } = "";
    public string Radio { get; set; } = "";
    /// <summary>L'errore imprevisto da cui si arriva, se c'è.</summary>
    public string Error { get; set; } = "";
    public string OwnLocator { get; set; } = "";

    /// <summary>Basta una delle due: senza, non c'è niente da segnalare.</summary>
    public bool Ready => Happened.Trim().Length > 0 || Error.Trim().Length > 0;

    string C(string s, int max, bool oneLine = false) => PublicText.Clean(s, OwnLocator, oneLine, max);

    public string Title()
    {
        var t = C(Happened, 80, true);
        return t.Length > 0 ? t : C("Errore imprevisto: " + Error, 80, true);
    }

    public string Body()
    {
        var sb = new StringBuilder();
        void Part(string title, string text) { if (text.Length > 0) sb.Append("**").Append(title).Append("**\n").Append(text).Append("\n\n"); }
        Part("Che cosa stavo facendo", C(Doing, MaxField));
        Part("Che cosa è successo", C(Happened, MaxField));
        Part("Succede di nuovo?", C(Again, 20, true));
        var where = new[] { "YA-CONTEST " + Version, System, Contest.Length > 0 ? "contest " + C(Contest, 40, true) : "", Radio.Length > 0 ? "radio " + C(Radio, 80, true) : "" };
        Part("Programma", string.Join(" · ", where.Where(x => x.Length > 0)));
        Part("Nominativo", PublicText.CallOrEmpty(Call));
        if (C(Error, 900) is { Length: > 0 } e) Part("Errore", "```\n" + e + "\n```");
        return sb.ToString().TrimEnd() + "\n";
    }

    /// <summary>La pagina da aprire. Paste = il testo è troppo lungo per l'indirizzo: va copiato negli appunti e incollato nella pagina.</summary>
    public (string Url, bool Paste) Page()
    {
        var url = GitHubPage.NewIssue(Title(), Body());
        return GitHubPage.Fits(url) ? (url, false) : (GitHubPage.NewIssue(Title(), "Incolla qui il testo preparato da YA-CONTEST (Ctrl+V)."), true);
    }

    /// <summary>Dell'errore bastano tipo, messaggio e le prime righe del punto in cui è successo.</summary>
    public static string ErrorSummary(Exception ex)
    {
        ex = ex.GetBaseException();
        // «… in C:\cartella\File.cs:line 12»: il percorso non serve
        static string NoPath(string l) { int i = l.IndexOf(" in ", StringComparison.Ordinal); return i > 0 ? l[..i] : l; }
        var at = (ex.StackTrace ?? "").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).Take(4).Select(NoPath);
        return ex.GetType().Name + ": " + ex.Message + string.Concat(at.Select(l => "\n  " + l));
    }
}

/// <summary>Che cosa c'è nel file di diagnosi, per farlo vedere prima che l'utente decida di allegarlo.</summary>
public static class DiagnosticZip
{
    public sealed record Entry(string Name, long Bytes, string Text);

    public static List<Entry> Read(string path, int maxChars = 100_000)
    {
        using var zip = global::System.IO.Compression.ZipFile.OpenRead(path);
        var res = new List<Entry>();
        foreach (var e in zip.Entries)
        {
            using var r = new StreamReader(e.Open(), Encoding.UTF8);
            var buf = new char[(int)Math.Min(maxChars, Math.Max(1, e.Length))];
            int n = r.ReadBlock(buf, 0, buf.Length);
            res.Add(new(e.FullName, e.Length, new string(buf, 0, n) + (r.Peek() >= 0 ? "\n(continua nel file)" : "")));
        }
        return res;
    }
}
