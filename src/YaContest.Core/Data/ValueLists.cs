// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Data;

/// <summary>Una voce di un elenco: codice, nome e colonne aggiuntive (es. regione, nominativo IQ).</summary>
public sealed record ListEntry(string Code, string Name, IReadOnlyList<string> Extra);

/// <summary>
/// Elenchi di valori ammessi negli scambi (data/lists/*.csv): province italiane, codici ASC delle sezioni ARI,
/// sezioni ARRL/RAC, stati USA, province canadesi... Formato: "codice;nome;..." con '#' per i commenti;
/// la prima riga non commentata è l'intestazione.
/// </summary>
public sealed class ValueLists
{
    readonly Dictionary<string, Dictionary<string, ListEntry>> _lists = new(StringComparer.OrdinalIgnoreCase);

    public IEnumerable<string> Names => _lists.Keys;

    public static ValueLists LoadFolder(string dir)
    {
        var v = new ValueLists();
        if (!Directory.Exists(dir)) return v;
        foreach (var f in Directory.GetFiles(dir, "*.csv").OrderBy(x => x, StringComparer.Ordinal))
            v.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllText(f));
        return v;
    }

    /// <summary>Aggiunge (o sostituisce) un elenco dal testo CSV.</summary>
    public void Add(string name, string csvText)
    {
        var d = new Dictionary<string, ListEntry>(StringComparer.OrdinalIgnoreCase);
        bool header = true;
        foreach (var raw in csvText.Split('\n'))
        {
            var l = raw.Trim().TrimStart('\uFEFF');
            if (l.Length == 0 || l.StartsWith("#")) continue;
            if (header) { header = false; continue; }
            var f = l.Split(';');
            var code = f[0].Trim().ToUpperInvariant();
            if (code.Length == 0) continue;
            d[code] = new ListEntry(code, f.Length > 1 ? f[1].Trim() : "", f.Skip(2).Select(x => x.Trim()).ToList());
        }
        _lists[name] = d;
    }

    /// <summary>Aggiunge un elenco da codici in memoria (es. riferimenti IOTA).</summary>
    public void Add(string name, IEnumerable<ListEntry> entries)
    {
        var d = new Dictionary<string, ListEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var e in entries) d[e.Code.ToUpperInvariant()] = e;
        _lists[name] = d;
    }

    public bool Has(string list) => _lists.ContainsKey(list);

    /// <summary>Vero se il valore appartiene all'elenco. Elenco sconosciuto → vero (non si blocca l'operatore).</summary>
    public bool IsValid(string list, string? value)
    {
        if (!_lists.TryGetValue(list, out var d)) return true;
        return value != null && d.ContainsKey(value.Trim());
    }

    public ListEntry? Get(string list, string value) =>
        _lists.TryGetValue(list, out var d) && d.TryGetValue(value.Trim(), out var e) ? e : null;

    public string Name(string list, string value) => Get(list, value)?.Name ?? "";

    public IReadOnlyCollection<string> Codes(string list) =>
        _lists.TryGetValue(list, out var d) ? d.Keys.ToList() : (IReadOnlyCollection<string>)Array.Empty<string>();

    /// <summary>Codici che iniziano con il prefisso indicato (per il completamento).</summary>
    public List<string> Complete(string list, string prefix) =>
        _lists.TryGetValue(list, out var d)
            ? d.Keys.Where(k => k.StartsWith(prefix.Trim(), StringComparison.OrdinalIgnoreCase)).OrderBy(k => k, StringComparer.Ordinal).ToList()
            : new List<string>();
}
