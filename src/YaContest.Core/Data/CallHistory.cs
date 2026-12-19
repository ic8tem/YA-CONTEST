// YA-CONTEST — GPL-3.0-or-later
namespace YaContest.Core.Data;

/// <summary>
/// File "call history" in formato N1MM: righe CSV; la riga "!!Order!!,Call,Name,..." definisce le colonne
/// (può comparire più volte e ridefinirle); righe che iniziano con '#' o "//" sono commenti.
/// </summary>
public sealed class CallHistory
{
    readonly Dictionary<string, Dictionary<string, string>> _byCall = new(StringComparer.OrdinalIgnoreCase);

    public List<string> Columns { get; private set; } = new() { "Call" };
    public int Count => _byCall.Count;
    public IEnumerable<string> Calls => _byCall.Keys;

    public static CallHistory Parse(string text)
    {
        var h = new CallHistory();
        var cols = new List<string> { "Call", "Name", "Loc1", "Loc2", "Sect", "State", "CK", "BirthDate", "Exch1", "Misc", "UserText" };
        bool explicitCols = false;
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.TrimEnd('\r');
            var t = line.Trim();
            if (t.Length == 0 || t.StartsWith("#") || t.StartsWith("//")) continue;
            var f = SplitCsv(t);
            if (f[0].Equals("!!Order!!", StringComparison.OrdinalIgnoreCase))
            {
                cols = f.Skip(1).Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
                explicitCols = true;
                foreach (var c in cols) if (!h.Columns.Contains(c, StringComparer.OrdinalIgnoreCase)) h.Columns.Add(c);
                continue;
            }
            int ci = cols.FindIndex(c => c.Equals("Call", StringComparison.OrdinalIgnoreCase));
            if (ci < 0) ci = 0;
            if (ci >= f.Count) continue;
            var call = f[ci].Trim().ToUpperInvariant();
            if (call.Length == 0) continue;
            if (!h._byCall.TryGetValue(call, out var d)) h._byCall[call] = d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < cols.Count && i < f.Count; i++)
            {
                var v = f[i].Trim();
                if (v.Length > 0) d[cols[i]] = cols[i].Equals("Call", StringComparison.OrdinalIgnoreCase) ? v.ToUpperInvariant() : v;
            }
            if (!explicitCols) foreach (var c in cols) if (!h.Columns.Contains(c, StringComparer.OrdinalIgnoreCase)) h.Columns.Add(c);
        }
        return h;
    }

    public static CallHistory Load(string path) => Parse(File.ReadAllText(path));

    /// <summary>Campi noti per il nominativo (chiavi = nomi di colonna, senza distinzione maiuscole), o null.</summary>
    public IReadOnlyDictionary<string, string>? Lookup(string call) =>
        _byCall.TryGetValue(call.Trim(), out var d) ? d : null;

    public string Get(string call, string field) =>
        _byCall.TryGetValue(call.Trim(), out var d) && d.TryGetValue(field, out var v) ? v : "";

    /// <summary>Ricerca inversa: nominativi il cui campo vale <paramref name="value"/> (senza distinzione maiuscole).</summary>
    public List<string> FindByField(string field, string value) =>
        _byCall.Where(kv => kv.Value.TryGetValue(field, out var v) && string.Equals(v, value.Trim(), StringComparison.OrdinalIgnoreCase))
               .Select(kv => kv.Key).OrderBy(x => x, StringComparer.Ordinal).ToList();

    public void Set(string call, string field, string value)
    {
        call = call.Trim().ToUpperInvariant();
        if (!_byCall.TryGetValue(call, out var d)) _byCall[call] = d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["Call"] = call };
        d[field] = value;
        if (!Columns.Contains(field, StringComparer.OrdinalIgnoreCase)) Columns.Add(field);
    }

    /// <summary>Scrive il file in formato N1MM.</summary>
    public string ToText()
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("# YA-CONTEST call history\r\n");
        sb.Append("!!Order!!,").Append(string.Join(",", Columns)).Append("\r\n");
        foreach (var kv in _byCall.OrderBy(k => k.Key, StringComparer.Ordinal))
            sb.Append(string.Join(",", Columns.Select(c => Quote(c.Equals("Call", StringComparison.OrdinalIgnoreCase) ? kv.Key : kv.Value.GetValueOrDefault(c) ?? "")))).Append("\r\n");
        return sb.ToString();
    }

    static string Quote(string v) => v.IndexOfAny(new[] { ',', '"' }) >= 0 ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;

    /// <summary>Divide una riga CSV con virgolette opzionali.</summary>
    public static List<string> SplitCsv(string line, char sep = ',')
    {
        var res = new List<string>();
        var sb = new System.Text.StringBuilder();
        bool q = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (q)
            {
                if (c == '"') { if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; } else q = false; }
                else sb.Append(c);
            }
            else if (c == '"') q = true;
            else if (c == sep) { res.Add(sb.ToString()); sb.Clear(); }
            else sb.Append(c);
        }
        res.Add(sb.ToString());
        return res;
    }
}
