// YA-CONTEST — GPL-3.0-or-later
// Funzioni e apparati mai provati dal vivo: l'elenco è in data/mai-provati.json, una voce per riga. Quando arriva una conferma basta
// cambiare lì lo stato in «confermato» e la scritta sparisce; nel codice restano solo gli identificativi.
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace YaContest.Core.Report;

public sealed class UntestedItem
{
    /// <summary>Identificativo (minuscole, cifre e trattini): è anche il nome della cartella delle conferme.</summary>
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("gruppo")] public string Group { get; set; } = "";
    [JsonPropertyName("nome")] public string Name { get; set; } = "";
    /// <summary>Una riga: che cosa guardare la prima volta.</summary>
    [JsonPropertyName("controlla")] public string Check { get; set; } = "";
    [JsonPropertyName("stato")] public string State { get; set; } = "";
    /// <summary>Dove sta scritto che non è mai stato provato.</summary>
    [JsonPropertyName("fonte")] public string Source { get; set; } = "";

    [JsonIgnore] public bool Untested => State == UntestedList.Never;
}

public sealed class UntestedList
{
    /// <summary>I tre stati: solo il primo si fa vedere. «da confermare» = le carte non lo dicono con certezza.</summary>
    public const string Never = "mai provato", Unsure = "da confermare", Confirmed = "confermato";
    public static readonly Regex IdShape = new("^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.CultureInvariant);

    public static readonly UntestedList Empty = new(new());

    /// <summary>Tutte le voci del file, nell'ordine in cui sono scritte.</summary>
    public IReadOnlyList<UntestedItem> All { get; }
    UntestedList(List<UntestedItem> all) => All = all;

    sealed class FileShape { [JsonPropertyName("voci")] public List<UntestedItem?>? Items { get; set; } }

    public static UntestedList Parse(string json)
    {
        var f = JsonSerializer.Deserialize<FileShape>(json, new JsonSerializerOptions { ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        return new((f?.Items ?? new()).Where(i => i != null && i.Id != null && IdShape.IsMatch(i.Id)).Select(i => i!).ToList());
    }

    /// <summary>Senza file, o col file rovinato, non c'è nessuna scritta: il programma lavora lo stesso.</summary>
    public static UntestedList Load(string file)
    {
        try { return Parse(File.ReadAllText(file)); } catch { return Empty; }
    }

    /// <summary>La voce, solo se è ancora «mai provato»; altrimenti null.</summary>
    public UntestedItem? Find(string? id) => string.IsNullOrEmpty(id) ? null : All.FirstOrDefault(i => i.Id == id && i.Untested);
}
