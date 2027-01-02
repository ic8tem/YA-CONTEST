// YA-CONTEST — GPL-3.0-or-later
// Le regole dei contest (data/contests, data/lists) come un tutt'uno numerato: quelle dentro il programma o un pacchetto scaricato.
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using YaContest.Core.Contest;
using YaContest.Core.Data;

namespace YaContest.Core.Update;

/// <summary>data/regole.json. Number si alza a ogni pacchetto pubblicato; MinProgram è la prima versione di YA-CONTEST che capisce queste regole.</summary>
public sealed record RulesManifest(int Number, string MinProgram, string Date)
{
    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public static RulesManifest Parse(string json) => JsonSerializer.Deserialize<RulesManifest>(json, Json) ?? throw new JsonException("regole.json vuoto");

    /// <summary>«pacchetto 5 del 12/01/2027».</summary>
    public string Title => $"pacchetto {Number}" + (DateTime.TryParseExact(Date, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var d) ? $" del {d:dd/MM/yyyy}" : "");
}

/// <summary>Regole lette da una cartella o da un pacchetto. I testi si leggono quando servono: in memoria resta solo il pacchetto compresso.</summary>
public sealed class RulesData
{
    const string ManifestName = "regole.json";
    static readonly Regex EntryName = new(@"^(contests/[A-Za-z0-9_-]+\.json|lists/[A-Za-z0-9_-]+\.csv)$", RegexOptions.CultureInvariant);

    public RulesManifest Manifest { get; }
    /// <summary>Identificativi dei contest e nomi degli elenchi, in ordine.</summary>
    public IReadOnlyList<string> Contests { get; }
    public IReadOnlyList<string> Lists { get; }
    readonly string? _folder;
    readonly byte[]? _zip;

    RulesData(RulesManifest m, IEnumerable<string> names, string? folder, byte[]? zip)
    {
        Manifest = m; _folder = folder; _zip = zip;
        var n = names.OrderBy(x => x, StringComparer.Ordinal).ToList();
        Contests = n.Where(x => x.StartsWith("contests/")).Select(Path.GetFileNameWithoutExtension).ToList()!;
        Lists = n.Where(x => x.StartsWith("lists/")).Select(Path.GetFileNameWithoutExtension).ToList()!;
    }

    /// <summary>Cartella «data» del programma (o del progetto). Senza regole.json il numero è 0: qualunque pacchetto è più nuovo.</summary>
    public static RulesData FromFolder(string dir)
    {
        var m = new RulesManifest(0, "", "");
        try { m = RulesManifest.Parse(File.ReadAllText(Path.Combine(dir, ManifestName))); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { }
        IEnumerable<string> Names(string sub, string ext) => Directory.Exists(Path.Combine(dir, sub)) ? Directory.GetFiles(Path.Combine(dir, sub), "*" + ext).Select(f => sub + "/" + Path.GetFileName(f)) : Array.Empty<string>();
        return new(m, Names("contests", ".json").Concat(Names("lists", ".csv")), dir, null);
    }

    /// <summary>Un pacchetto già controllato (firma e impronta). Lancia <see cref="UpdateRefusedException"/> se dentro non c'è quello che deve.</summary>
    public static RulesData FromZip(byte[] zip)
    {
        try
        {
            using var z = new ZipArchive(new MemoryStream(zip, false), ZipArchiveMode.Read);
            var m = RulesManifest.Parse(Text(z.GetEntry(ManifestName) ?? throw new InvalidDataException("manca " + ManifestName)));
            var names = z.Entries.Select(e => e.FullName).Where(n => n != ManifestName).ToList();
            if (names.FirstOrDefault(n => !EntryName.IsMatch(n)) is { } odd) throw new InvalidDataException("file inatteso " + odd);
            if (names.Distinct(StringComparer.OrdinalIgnoreCase).Count() != names.Count) throw new InvalidDataException("file ripetuti");
            return new(m, names, null, zip);
        }
        catch (Exception ex) when (ex is InvalidDataException or JsonException or IOException or NotSupportedException) { throw new UpdateRefusedException("il pacchetto delle regole è rovinato: " + ex.Message); }
    }

    static string Text(ZipArchiveEntry e) { using var r = new StreamReader(e.Open(), Encoding.UTF8); return r.ReadToEnd(); }

    /// <summary>Testo di una definizione o di un elenco; null se non c'è.</summary>
    public string? Contest(string id) => Contests.Contains(id) ? Read(new[] { $"contests/{id}.json" })[0].Text : null;
    public string? List(string name) => Lists.Contains(name) ? Read(new[] { $"lists/{name}.csv" })[0].Text : null;
    public List<(string Id, string Text)> AllContests() => Read(Contests.Select(c => $"contests/{c}.json"));
    public List<(string Name, string Text)> AllLists() => Read(Lists.Select(c => $"lists/{c}.csv"));

    List<(string, string Text)> Read(IEnumerable<string> names)
    {
        using var z = _zip == null ? null : new ZipArchive(new MemoryStream(_zip, false), ZipArchiveMode.Read);
        return names.Select(n => (Path.GetFileNameWithoutExtension(n), z == null ? File.ReadAllText(Path.Combine(_folder!, n.Replace('/', Path.DirectorySeparatorChar))) : Text(z.GetEntry(n)!))).ToList();
    }

    /// <summary>Il pacchetto da pubblicare: stesse regole, stesso file, su ogni computer.</summary>
    public byte[] ToZip()
    {
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            void Put(string name, string text)
            {
                var e = z.CreateEntry(name, CompressionLevel.Optimal);
                e.LastWriteTime = new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);
                using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
                w.Write(text.TrimStart('\uFEFF').Replace("\r\n", "\n"));
            }
            Put(ManifestName, JsonSerializer.Serialize(Manifest, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
            foreach (var (id, t) in AllContests()) Put($"contests/{id}.json", t);
            foreach (var (n, t) in AllLists()) Put($"lists/{n}.csv", t);
        }
        return ms.ToArray();
    }

    /// <summary>La definizione e gli elenchi che usa, da tenere nel log; null se il contest non c'è.</summary>
    public LogRules? RulesFor(string id) => Contest(id) is { } json ? LogRules.Of(Manifest.Number, json, List) : null;

    /// <summary>Contest nuovi, tolti o cambiati (anche solo in un elenco che usano) fra due insiemi di regole.</summary>
    public static List<string> Changed(RulesData before, RulesData after)
    {
        Dictionary<string, string> Prints(RulesData d)
        {
            var lists = d.AllLists().ToDictionary(l => l.Name, l => l.Text);
            return d.AllContests().ToDictionary(c => c.Id, c => LogRules.Of(0, c.Text, n => lists.GetValueOrDefault(n)).Fingerprint);
        }
        var a = Prints(before); var b = Prints(after);
        return a.Keys.Union(b.Keys).Where(id => a.GetValueOrDefault(id) != b.GetValueOrDefault(id)).OrderBy(x => x, StringComparer.Ordinal).ToList();
    }

    /// <summary>Perché questo programma non può usare queste regole; null se va bene. Controlla la versione richiesta e, campo per campo, che non
    /// ci sia niente che il programma non conosce: una regola ignorata in silenzio darebbe punti sbagliati.</summary>
    public string? NotFor(Version program)
    {
        if (!Version.TryParse(Manifest.MinProgram, out var min)) return "regole.json non dice da quale versione del programma valgono";
        if (program < min) return $"serve YA-CONTEST {Manifest.MinProgram} o più nuovo";
        foreach (var (id, text) in AllContests())
        {
            string? key;
            try
            {
                key = UnknownKey(text);
                if (ContestDefinition.FromJson(text).Id != id) return $"la definizione {id} ha un altro identificativo";
            }
            catch (Exception ex) when (ex is JsonException or InvalidDataException) { return $"la definizione {id} non si legge: serve una versione più nuova del programma"; }
            if (key != null) return $"la definizione {id} usa «{key}», che questa versione non conosce: serve un programma più nuovo";
        }
        return Contests.Contains(ContestDefinition.StationLogId) ? null : "manca il log di stazione";
    }

    static readonly JsonDocumentOptions Loose = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    /// <summary>Primo campo della definizione che il programma non conosce; null se li conosce tutti.</summary>
    public static string? UnknownKey(string json)
    {
        using var raw = JsonDocument.Parse(json.TrimStart('\uFEFF'), Loose);
        using var known = JsonDocument.Parse(ContestDefinition.FromJson(json).ToJson());
        return Missing(raw.RootElement, known.RootElement, "");
    }

    static string? Missing(JsonElement raw, JsonElement known, string path)
    {
        if (raw.ValueKind == JsonValueKind.Object && known.ValueKind == JsonValueKind.Object)
        {
            var have = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in known.EnumerateObject()) have[p.Name] = p.Value;
            foreach (var p in raw.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.Null) continue;
                if (!have.TryGetValue(p.Name, out var k)) return path + p.Name;
                if (Missing(p.Value, k, path + p.Name + ".") is { } m) return m;
            }
        }
        else if (raw.ValueKind == JsonValueKind.Array && known.ValueKind == JsonValueKind.Array)
            for (int i = 0; i < Math.Min(raw.GetArrayLength(), known.GetArrayLength()); i++)
                if (Missing(raw[i], known[i], path) is { } m) return m;
        return null;
    }

    /// <summary>Controllo di chi pubblica (tools/regole controlla): tutto quello che non va, una riga per difetto.</summary>
    public List<string> Problems(Version program)
    {
        var bad = new List<string>();
        if (Manifest.Number < 1) bad.Add("data/regole.json: manca il numero del pacchetto");
        if (NotFor(program) is { } why) bad.Add(why);
        foreach (var (id, text) in AllContests())
            try
            {
                var d = ContestDefinition.FromJson(text);
                if (d.Name.Length == 0) bad.Add(id + ": manca il nome");
                foreach (var l in LogRules.ListsOf(d).Where(l => !Lists.Contains(l))) bad.Add($"{id}: manca l'elenco data/lists/{l}.csv");
            }
            catch (Exception ex) when (ex is JsonException or InvalidDataException) { bad.Add($"{id}: {ex.Message}"); }
        foreach (var n in Contests.Select(c => $"contests/{c}.json").Concat(Lists.Select(l => $"lists/{l}.csv")).Where(n => !EntryName.IsMatch(n))) bad.Add($"nome non ammesso: {n}");
        return bad.Distinct().ToList();
    }
}
