// YA-CONTEST — GPL-3.0-or-later
// Banche dati dei locatori lette dalle stesse cartelle di YA-CONTEST (dati del profilo, poi data/ e data/db accanto al
// programma: MasterVHF.dta, CALL3.TXT, vhf*.csv del robot IARU, database EME/GHz, call history) e log dei contest
// precedenti (file .yalog nella cartella dei log, aperti in sola lettura).
using System.Text;
using Microsoft.Data.Sqlite;
using YaContest.Core.Data;

namespace YaContest.Vhf.Tools;

public sealed class VhfData
{
    readonly object _lock = new();
    LocatorDatabase _db = new();
    List<(string Call, string Loc, LocatorSource Src)> _flat = new();
    readonly Dictionary<string, (DateTime At, HashSet<string> Bands)> _past = new(StringComparer.OrdinalIgnoreCase);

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
                    else if (name.EndsWith(".CSV") && name.Contains("VHF")) { db.LoadVhfCsv(File.ReadAllText(f, Encoding.Latin1)); notes.Add(name); }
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
            catch (Exception) { }   // log di un'altra versione o bloccato: si salta
        }
        return res;
    }
}
