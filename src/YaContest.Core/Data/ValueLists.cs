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
        // file .sec della cartella SupportFiles di N1MM (copiati dall'utente)
        foreach (var f in Directory.GetFiles(dir, "*.sec").OrderBy(x => x, StringComparer.Ordinal))
            try { v.AddN1mmSec(File.ReadAllText(f, System.Text.Encoding.Latin1)); } catch { }
        // file .mlt di QARTest (CODICE|Descrizione|altro), copiati dall'utente
        foreach (var f in Directory.GetFiles(dir, "*.mlt").OrderBy(x => x, StringComparer.Ordinal))
            try { v.AddQarTestMlt(Path.GetFileNameWithoutExtension(f), File.ReadAllText(f, System.Text.Encoding.Latin1)); } catch { }
        return v;
    }

    /// <summary>
    /// Legge un file .sec di N1MM: blocchi "Type=NOME SubType=SUB", poi una voce per riga
    /// (codice ed eventuale valore separati da spazi); righe che iniziano con ' o ! sono commenti.
    /// Ogni blocco diventa l'elenco "n1mm:NOME" (o "n1mm:NOME/SUB").
    /// </summary>
    public int AddN1mmSec(string text)
    {
        int lists = 0;
        Dictionary<string, ListEntry>? cur = null;
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim().TrimStart('\uFEFF');
            if (l.Length == 0 || l[0] is '\'' or '!' or '#') continue;
            if (l.StartsWith("Type=", StringComparison.OrdinalIgnoreCase))
            {
                var m = System.Text.RegularExpressions.Regex.Match(l, @"Type=(\S+)\s*(?:Sub[Tt]ype=(\S*))?");
                var name = "n1mm:" + m.Groups[1].Value.ToUpperInvariant() + (m.Groups[2].Value.Length > 0 ? "/" + m.Groups[2].Value.ToUpperInvariant() : "");
                cur = new Dictionary<string, ListEntry>(StringComparer.OrdinalIgnoreCase);
                _lists[name] = cur; lists++;
                continue;
            }
            if (cur == null) continue;
            var parts = l.Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            var code = parts[0].ToUpperInvariant();
            cur[code] = new ListEntry(code, parts.Length > 1 ? parts[1].Trim() : "", new List<string>());
        }
        return lists;
    }

    /// <summary>Legge un elenco .mlt di QARTest ("CODICE|Descrizione|area", commenti con //); diventa l'elenco "qar:NOME".</summary>
    public int AddQarTestMlt(string name, string text)
    {
        var d = new Dictionary<string, ListEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var raw in text.Split('\n'))
        {
            var l = raw.Trim().TrimStart('\uFEFF');
            if (l.Length == 0 || l.StartsWith("//")) continue;
            var f = l.Split('|');
            var code = f[0].Trim().ToUpperInvariant();
            if (code.Length == 0) continue;
            d[code] = new ListEntry(code, f.Length > 1 ? f[1].Trim() : "", f.Skip(2).Select(x => x.Trim()).ToList());
        }
        _lists["qar:" + name.ToUpperInvariant()] = d;
        return d.Count;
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
