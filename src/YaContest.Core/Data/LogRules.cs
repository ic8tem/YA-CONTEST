// YA-CONTEST — GPL-3.0-or-later
// Le regole con cui un log è nato, scritte nel log stesso: se poi ne arrivano di nuove il log cominciato tiene le sue, anche su un altro PC.
// È una riga del diario come le altre, {"Op":"rules","N":pacchetto,"I":contest,"D":definizione,"L":{elenco:testo}}: le versioni fino alla
// 0.9.12 la saltano, e usano le loro regole come hanno sempre fatto.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using YaContest.Core.Contest;

namespace YaContest.Core.Data;

/// <param name="Number">Numero del pacchetto da cui vengono; 0 per una definizione dell'utente.</param>
/// <param name="Json">La definizione, senza spazi.</param>
/// <param name="Lists">Gli elenchi di valori che la definizione usa: nome → testo CSV.</param>
public sealed record LogRules(int Number, string Id, string Json, IReadOnlyDictionary<string, string> Lists)
{
    const string Head = "{\"Op\":\"rules\"";
    sealed class Line { public string Op { get; set; } = "rules"; public int N { get; set; } public string I { get; set; } = ""; public string D { get; set; } = ""; public Dictionary<string, string>? L { get; set; } }

    public ContestDefinition Definition() => ContestDefinition.FromJson(Json);

    string? _print;
    /// <summary>Uguale solo se definizione ed elenchi sono uguali: due PC in rete lo confrontano.</summary>
    public string Fingerprint => _print ??= Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Json + "\n" + string.Concat(Lists.OrderBy(l => l.Key, StringComparer.Ordinal).Select(l => l.Key + "\n" + l.Value + "\n")))))[..16];

    public static LogRules Of(int number, string json, Func<string, string?> list)
    {
        var d = ContestDefinition.FromJson(json.TrimStart('\uFEFF'));
        using var doc = JsonDocument.Parse(json.TrimStart('\uFEFF'), new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        var lists = new Dictionary<string, string>();
        foreach (var n in ListsOf(d)) if (list(n) is { } t) lists[n] = t.TrimStart('\uFEFF').Replace("\r", "").TrimEnd();
        return new(number, d.Id, JsonSerializer.Serialize(doc.RootElement), lists);
    }

    /// <summary>Gli elenchi nominati nei campi dello scambio.</summary>
    public static IEnumerable<string> ListsOf(ContestDefinition d) => d.Rcvd.Values.SelectMany(f => f).Select(f => f.List ?? "").Where(l => l.Length > 0).Distinct().OrderBy(l => l, StringComparer.Ordinal);

    /// <summary>Le regole scritte nel log (le ultime) e se ha già dei QSO. Non modifica niente e non ferma chi lo sta scrivendo.</summary>
    public static (bool Started, LogRules? Rules) Read(string file)
    {
        if (!File.Exists(file)) return (false, null);
        LogRules? r = null; int n = 0;
        using var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var rd = new StreamReader(fs);
        while (rd.ReadLine() is { } line)
        {
            if (line.StartsWith("{\"Op\":\"add\"", StringComparison.Ordinal) || line.StartsWith("{\"Op\":\"qtc\"", StringComparison.Ordinal)) n++;
            else if (line.StartsWith("{\"Op\":\"del\"", StringComparison.Ordinal) || line.StartsWith("{\"Op\":\"qtcdel\"", StringComparison.Ordinal)) n--;   // svuotato con CLEARLOG: si ricomincia
            else if (line.StartsWith(Head, StringComparison.Ordinal))
                try { if (JsonSerializer.Deserialize<Line>(line) is { D.Length: > 0 } l) { var x = new LogRules(l.N, l.I, l.D, l.L ?? new()); x.Definition(); r = x; } }
                catch (Exception ex) when (ex is JsonException or InvalidDataException) { }   // riga troncata
        }
        return (n > 0, r);
    }

    /// <summary>Aggiunge le regole in fondo al log, che deve esserci già.</summary>
    public void Write(string file) => LogVersion.Append(file, JsonSerializer.Serialize(new Line { N = Number, I = Id, D = Json, L = Lists.ToDictionary(l => l.Key, l => l.Value) }));
}

/// <summary>Con quali regole si apre un log.</summary>
/// <param name="Written">Le regole stanno già nel log; altrimenti ci vanno col primo QSO.</param>
/// <param name="Old">Ce ne sono di diverse, più recenti, che questo log non usa.</param>
public sealed record LogRulesChoice(ContestDefinition Def, LogRules Rules, bool Written, bool Old);

/// <summary>Scrive le regole nel log al primo QSO, non all'apertura: un log vuoto prende le ultime, uno solo guardato resta com'è.</summary>
public sealed class RulesStamp
{
    readonly LogRules _rules;
    bool _done;
    public RulesStamp(LogRules rules) => _rules = rules;

    /// <summary>Da chiamare a ogni cambiamento del log. Se non riesce si riprova al prossimo.</summary>
    public void Changed(string file, int qsos)
    {
        if (_done || qsos == 0 || !File.Exists(file)) return;
        _rules.Write(file); _done = true;
    }
}
