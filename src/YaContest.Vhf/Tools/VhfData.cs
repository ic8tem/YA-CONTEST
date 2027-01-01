// YA-CONTEST — GPL-3.0-or-later
// Banche dati dei locatori lette dalle stesse cartelle di YA-CONTEST (dati del profilo, poi data/ e data/db accanto al
// programma: MasterVHF.dta, CALL3.TXT, vhf*.csv del robot IARU, database EME/GHz, call history) e log dei contest
// precedenti (file .yalog nella cartella dei log, letti senza toccarli: righe JSON del programma, o SQLite).
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using YaContest.Core.Data;

namespace YaContest.Vhf.Tools;

public sealed class VhfData
{
    readonly object _lock = new();
    LocatorDatabase _db = new();
    List<(string Call, string Loc, LocatorSource Src)> _flat = new();
    readonly Dictionary<string, (DateTime At, HashSet<string> Bands)> _past = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Stazioni per quadratino a sei caratteri, dalla sola banca dati del robot IARU (vhf.csv).</summary>
    public IReadOnlyDictionary<string, int> Squares { get; private set; } = new Dictionary<string, int>();

    public string Status { get; private set; } = "Banche dati dei locatori: non lette";
    public bool Loaded { get; private set; }
    public event Action? Changed;

    public static string DataDir => Path.Combine(VhfSettings.ConfigDir, "dati");
    public static string LogDir => Path.Combine(VhfSettings.ConfigDir, "log");

    /// <summary>Legge le banche dati in un thread a parte (decine di migliaia di nominativi).</summary>
    public Task LoadAsync() => Task.Run(() =>
    {
        var db = new LocatorDatabase(); var notes = new List<string>(); var seen = new HashSet<string>();
        var app = Path.Combine(AppContext.BaseDirectory, "data");
        foreach (var dir in new[] { DataDir, app, Path.Combine(app, "db") })
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var f in Directory.EnumerateFiles(dir))
            {
                var name = Path.GetFileName(f).ToUpperInvariant();
                if (!seen.Add(name)) continue;
                try
                {
                    if (name.EndsWith(".DTA") && name.Contains("VHF")) { db.LoadMasterVhf(MasterDta.Load(f)); notes.Add(name); }
                    else if (name.StartsWith("CALL3")) { db.LoadCall3(File.ReadAllText(f, Encoding.Latin1)); notes.Add(name); }
                    else if (name.EndsWith(".CSV") && name.Contains("VHF")) { var csv = File.ReadAllText(f, Encoding.Latin1); db.LoadVhfCsv(csv); Squares = PopularSquares.Count(csv); notes.Add(name); }
                    else if (name.Contains("EME") && name.EndsWith(".TXT")) { db.LoadEmeDb(File.ReadAllText(f, Encoding.Latin1)); notes.Add(name); }
                    else if (name.Contains("HISTORY") && name.EndsWith(".TXT")) { db.LoadCallHistory(CallHistory.Load(f)); notes.Add(name); }
                }
                catch (Exception) { notes.Add(name + " (non leggibile)"); }
            }
        }
        var flat = new List<(string, string, LocatorSource)>(db.Count);
        foreach (var c in db.Calls.ToList())
        {
            var r = db.Lookup(c);
            if (r.Best != null) flat.Add((c, r.Best, r.Candidates[0].Source));
        }
        lock (_lock) { _db = db; _flat = flat; }
        Loaded = true;
        Status = notes.Count == 0 ? $"Nessuna banca dati dei locatori in {DataDir}" : $"Banche dati: {flat.Count} nominativi ({string.Join(", ", notes)})";
        Changed?.Invoke();
    });

    public IReadOnlyList<(string Call, string Loc, LocatorSource Src)> All { get { lock (_lock) return _flat; } }

    public LocatorResult Lookup(string call) { lock (_lock) return _db.Lookup(call); }

    /// <summary>
    /// Bande su cui la stazione compare nei log dei contest precedenti (tutti i .yalog della cartella dei log tranne
    /// quello aperto). Risultato ricordato per 10 minuti.
    /// </summary>
    public HashSet<string> PastBands(string call, string currentSession = "")
    {
        var key = MainLink.Base(call);
        lock (_lock) if (_past.TryGetValue(key, out var c) && DateTime.UtcNow - c.At < TimeSpan.FromMinutes(10)) return c.Bands;
        var bands = PastBandsIn(LogDir, key, currentSession);
        lock (_lock) _past[key] = (DateTime.UtcNow, bands);
        return bands;
    }

    internal static HashSet<string> PastBandsIn(string dir, string baseCall, string currentSession)
    {
        var res = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!Directory.Exists(dir)) return res;
        foreach (var f in Directory.EnumerateFiles(dir, "*.yalog").OrderByDescending(File.GetLastWriteTimeUtc).Take(60))
        {
            if (currentSession.Length > 0 && Path.GetFileNameWithoutExtension(f).Equals(currentSession, StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                if (IsSqlite(f)) SqliteBands(f, baseCall, res); else JsonBands(f, baseCall, res);
            }
            catch (Exception) { }   // log di un'altra versione o bloccato: si salta
        }
        return res;
    }

    static bool IsSqlite(string f)
    {
        using var s = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var h = new byte[15]; int n = s.Read(h, 0, h.Length);
        return n == h.Length && Encoding.ASCII.GetString(h) == "SQLite format 3";
    }

    /// <summary>Log del programma: una riga JSON per operazione (add, upd, del); contano i QSO rimasti alla fine.</summary>
    static void JsonBands(string f, string baseCall, HashSet<string> res)
    {
        var qsos = new Dictionary<long, string>();
        using var s = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var r = new StreamReader(s, Encoding.UTF8);
        while (r.ReadLine() is { } line)
        {
            bool del = line.Contains("\"Op\":\"del\"", StringComparison.Ordinal), upd = line.Contains("\"Op\":\"upd\"", StringComparison.Ordinal);
            // le righe degli altri QSO si saltano senza interpretarle (log lunghi)
            if (!del && !upd && !line.Contains(baseCall, StringComparison.OrdinalIgnoreCase)) continue;
            if ((del || upd) && qsos.Count == 0 && !line.Contains(baseCall, StringComparison.OrdinalIgnoreCase)) continue;
            try
            {
                using var d = JsonDocument.Parse(line); var o = d.RootElement;
                if (del) { if (o.TryGetProperty("Id", out var x)) qsos.Remove(x.GetInt64()); continue; }
                if (!o.TryGetProperty("Q", out var q) || q.ValueKind != JsonValueKind.Object) continue;
                var id = q.GetProperty("Id").GetInt64();
                if (MainLink.Base(q.GetProperty("Call").GetString() ?? "").Equals(baseCall, StringComparison.OrdinalIgnoreCase)) qsos[id] = q.GetProperty("Band").GetString() ?? "";
                else qsos.Remove(id);   // nominativo corretto in un altro
            }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or KeyNotFoundException or FormatException) { }   // riga troncata: si salta
        }
        foreach (var b in qsos.Values) if (b.Length > 0) res.Add(b);
    }

    static void SqliteBands(string f, string baseCall, HashSet<string> res)
    {
        using var cn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = f, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
        cn.Open();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "SELECT DISTINCT band FROM qso WHERE call = $c OR call LIKE $a OR call LIKE $b";
        cmd.Parameters.AddWithValue("$c", baseCall);
        cmd.Parameters.AddWithValue("$a", baseCall + "/%");
        cmd.Parameters.AddWithValue("$b", "%/" + baseCall);
        using var r = cmd.ExecuteReader();
        while (r.Read()) if (!r.IsDBNull(0)) res.Add(r.GetString(0));
    }
}
