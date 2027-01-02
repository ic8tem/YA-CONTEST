// YA-CONTEST — GPL-3.0-or-later
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Data;

namespace YaContest.Core.Update;

/// <summary>
/// Le regole in uso: quelle del programma, o il pacchetto scaricato se è più nuovo, e sopra a tutto le definizioni dell'utente
/// (cartella «contest» delle impostazioni), che vincono sempre e che nessun aggiornamento tocca.
/// </summary>
public sealed class RulesSource
{
    readonly string _dataDir;
    readonly Dictionary<string, string> _own = new();   // definizioni dell'utente: id → testo

    /// <summary>Quelle dentro il programma.</summary>
    public RulesData Program { get; }
    /// <summary>Quelle in uso per i log nuovi.</summary>
    public RulesData Active { get; }
    public bool Downloaded => !ReferenceEquals(Program, Active);
    public List<ContestDefinition> Definitions { get; private set; } = new();
    public IReadOnlyCollection<string> Own => _own.Keys;

    public RulesSource(string dataDir, RulesData? pack, string ownDir)
    {
        _dataDir = dataDir;
        Program = RulesData.FromFolder(dataDir);
        Active = pack != null && pack.Manifest.Number > Program.Manifest.Number ? pack : Program;
        foreach (var (id, text) in Active.AllContests())
            try { Definitions.Add(ContestDefinition.FromJson(text)); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"{id}: {ex.Message}"); }
        if (!Directory.Exists(ownDir)) return;
        foreach (var f in Directory.GetFiles(ownDir, "*.json").OrderBy(x => x))
            try { Add(File.ReadAllText(f)); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"{f}: {ex.Message}"); }
    }

    /// <summary>Una definizione dell'utente, anche importata adesso: prende il posto di quella con lo stesso identificativo.</summary>
    public void AddOwn(ContestDefinition d) => Add(d.ToJson());

    void Add(string json)
    {
        var d = ContestDefinition.FromJson(json);
        _own[d.Id] = json;
        Definitions = Definitions.Where(x => x.Id != d.Id).Append(d).ToList();
    }

    /// <summary>Elenchi dei valori: quelli della cartella del programma (coi file .sec e .mlt dell'utente) e sopra quelli scaricati.</summary>
    public ValueLists Lists()
    {
        var v = ValueLists.LoadFolder(Path.Combine(_dataDir, "lists"));
        if (Downloaded) foreach (var (name, text) in Active.AllLists()) v.Add(name, text);
        return v;
    }

    /// <summary>Le regole di adesso per un contest: dell'utente se ne ha una, altrimenti quelle in uso; null se non c'è.</summary>
    public LogRules? RulesFor(string id) => _own.TryGetValue(id, out var own) ? LogRules.Of(0, own, n => Active.List(n) ?? Program.List(n)) : Active.RulesFor(id);

    /// <summary>
    /// Con quali regole aprire un log. Cominciato: quelle scritte nel log; se è di una versione che non le scriveva, quelle del programma e non
    /// quelle scaricate, perché con quelle è stato fatto. Vuoto o nuovo: quelle di adesso. Una definizione dell'utente vince sempre.
    /// Null se il contest non c'è da nessuna parte.
    /// </summary>
    public LogRulesChoice? ForLog(string id, string file)
    {
        var now = RulesFor(id);
        LogRulesChoice? Use(LogRules? r, bool written)
        {
            if (r == null) return null;
            bool same = now?.Fingerprint == r.Fingerprint;
            return new(same && Definitions.FirstOrDefault(d => d.Id == id) is { } d ? d : r.Definition(), r, written, !same && now != null);
        }
        if (_own.ContainsKey(id) || id == ContestDefinition.StationLogId) return Use(now, true);   // niente da scrivere nel log
        var (started, log) = LogRules.Read(file);
        if (!started) return Use(now, false);
        return log?.Id == id ? Use(log, true) : Use(Program.RulesFor(id) ?? now, false);
    }
}

/// <summary>I pacchetti scaricati, nella cartella dell'utente: lo zip com'è su GitHub, con le impronte firmate accanto. Si ricontrollano a ogni avvio.</summary>
public sealed class RulesFolder
{
    readonly string _dir;
    public RulesFolder(string dir) => _dir = dir;

    string At(string name) => Path.Combine(_dir, name);

    IEnumerable<int> Numbers() => !Directory.Exists(_dir) ? Array.Empty<int>()
        : Directory.GetFiles(_dir, RulesBundle.Prefix + "*.zip").Select(f => RulesBundle.NumberIn(Path.GetFileName(f))).Where(n => n > 0).OrderByDescending(n => n);

    /// <summary>Il pacchetto più nuovo che supera tutti i controlli, sopra il numero <paramref name="above"/>; null = restano le regole del programma.</summary>
    /// <param name="key">Chiave pubblica dell'autore; senza non si usa nessun pacchetto.</param>
    public RulesData? Best(string? key, Version program, int above, Action<string>? problem = null)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        foreach (var n in Numbers().Where(n => n > above))
            try
            {
                return new RulesBundle(n, File.ReadAllBytes(At(RulesBundle.ZipName(n))), File.ReadAllBytes(At(RulesBundle.SumsName(n))), File.ReadAllText(At(RulesBundle.SigName(n)))).Open(key, program);
            }
            catch (Exception ex) when (ex is UpdateRefusedException or IOException or UnauthorizedAccessException) { problem?.Invoke($"pacchetto {n}: {ex.Message}"); }
        return null;
    }

    /// <summary>Mette via un pacchetto già controllato. Lo zip per ultimo: se ci si ferma a metà restano le regole di prima.</summary>
    public void Install(RulesBundle b)
    {
        Directory.CreateDirectory(_dir);
        void Put(string name, byte[] data)
        {
            var tmp = At(name + ".nuovo");
            using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write)) { fs.Write(data); fs.Flush(true); }
            File.Move(tmp, At(name), true);
        }
        Put(RulesBundle.SumsName(b.Number), b.Sums);
        Put(RulesBundle.SigName(b.Number), System.Text.Encoding.ASCII.GetBytes(b.Signature));
        Put(RulesBundle.ZipName(b.Number), b.Zip);
        // resta anche quello di prima: se questo si rovina sul disco si torna a lui
        foreach (var n in Numbers().Where(n => n < b.Number).Skip(1).ToList())
            foreach (var f in new[] { RulesBundle.ZipName(n), RulesBundle.SumsName(n), RulesBundle.SigName(n) })
                try { File.Delete(At(f)); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
