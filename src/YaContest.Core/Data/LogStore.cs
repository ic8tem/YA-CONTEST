// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Una modifica registrata nel journal.</summary>
public sealed record JournalEntry(long Seq, DateTime TimeUtc, string Op, string Kind, long Id, string? After, string? Before, long UndoOf);

/// <summary>
/// Log del contest in SQLite (QSO e QTC) + journal di testo "append-only" scritto (e svuotato su disco) a ogni
/// inserimento/modifica/cancellazione. Il journal permette il recupero dopo un crash (<see cref="Recover"/>) e
/// l'annullamento delle ultime modifiche (<see cref="Undo"/>).
/// <para>Formato di una riga del journal (campi separati da TAB, JSON con i caratteri di controllo già escapati):
/// seq, ora UTC ISO, op (I/U/D), tipo (QSO/QTC), id, json dopo, json prima, seq annullata (0 se non è un annullamento).</para>
/// </summary>
public sealed class LogStore : IDisposable
{
    public const string KindQso = "QSO";
    public const string KindQtc = "QTC";

    static readonly JsonSerializerOptions Json = new()
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
    };

    readonly SqliteConnection _db;
    readonly StreamWriter _journal;
    readonly List<JournalEntry> _entries = new();
    readonly HashSet<long> _undone = new();
    long _seq;
    readonly object _lock = new();

    public string DbPath { get; }
    public string JournalPath { get; }
    public IReadOnlyList<JournalEntry> Journal => _entries;

    public LogStore(string dbPath, string? journalPath = null)
    {
        DbPath = dbPath;
        JournalPath = journalPath ?? dbPath + ".journal";
        _db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = dbPath, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false }.ToString());
        _db.Open();
        Exec("PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;");
        Exec(@"CREATE TABLE IF NOT EXISTS qso (id INTEGER PRIMARY KEY, ts TEXT NOT NULL, call TEXT NOT NULL, band TEXT, mode TEXT, json TEXT NOT NULL);
               CREATE INDEX IF NOT EXISTS qso_call ON qso(call);
               CREATE TABLE IF NOT EXISTS qtc (id INTEGER PRIMARY KEY, ts TEXT NOT NULL, json TEXT NOT NULL);
               CREATE TABLE IF NOT EXISTS meta (key TEXT PRIMARY KEY, value TEXT);");
        if (File.Exists(JournalPath))
            foreach (var e in ReadJournal(JournalPath)) Track(e);
        _journal = new StreamWriter(new FileStream(JournalPath, FileMode.Append, FileAccess.Write, FileShare.Read), new UTF8Encoding(false));
    }

    void Track(JournalEntry e)
    {
        _entries.Add(e);
        if (e.Seq > _seq) _seq = e.Seq;
        if (e.UndoOf > 0) _undone.Add(e.UndoOf);
    }

    void Exec(string sql)
    {
        using var cmd = _db.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery();
    }

    public void SetMeta(string key, string value)
    {
        using var cmd = _db.CreateCommand();
        cmd.CommandText = "INSERT INTO meta(key,value) VALUES($k,$v) ON CONFLICT(key) DO UPDATE SET value=$v";
        cmd.Parameters.AddWithValue("$k", key); cmd.Parameters.AddWithValue("$v", value);
        cmd.ExecuteNonQuery();
    }

    public string? GetMeta(string key)
    {
        using var cmd = _db.CreateCommand();
        cmd.CommandText = "SELECT value FROM meta WHERE key=$k";
        cmd.Parameters.AddWithValue("$k", key);
        return cmd.ExecuteScalar() as string;
    }

    // ---------- QSO ----------

    public long Insert(Qso q)
    {
        lock (_lock)
        {
            if (q.Id <= 0) q.Id = NextId("qso");
            var json = ToJson(q);
            WriteQsoRow(q.Id, json, q);
            Append("I", KindQso, q.Id, json, null, 0);
            return q.Id;
        }
    }

    public void Update(Qso q)
    {
        lock (_lock)
        {
            var before = RowJson("qso", q.Id) ?? throw new KeyNotFoundException($"QSO {q.Id} inesistente");
            var json = ToJson(q);
            WriteQsoRow(q.Id, json, q);
            Append("U", KindQso, q.Id, json, before, 0);
        }
    }

    public bool Delete(long id)
    {
        lock (_lock)
        {
            var before = RowJson("qso", id);
            if (before == null) return false;
            DeleteRow("qso", id);
            Append("D", KindQso, id, null, before, 0);
            return true;
        }
    }

    public Qso? Get(long id) { var j = RowJson("qso", id); return j == null ? null : QsoFromJson(j); }

    public List<Qso> LoadQsos()
    {
        var res = new List<Qso>();
        using var cmd = _db.CreateCommand();
        cmd.CommandText = "SELECT json FROM qso ORDER BY ts, id";
        using var r = cmd.ExecuteReader();
        while (r.Read()) res.Add(QsoFromJson(r.GetString(0)));
        return res;
    }

    public int QsoCount { get { using var cmd = _db.CreateCommand(); cmd.CommandText = "SELECT count(*) FROM qso"; return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture); } }

    // ---------- QTC ----------

    public long InsertQtc(Qtc q)
    {
        lock (_lock)
        {
            if (q.Id <= 0) q.Id = NextId("qtc");
            var json = JsonSerializer.Serialize(q, Json);
            WriteQtcRow(q.Id, json, q.TimeUtc);
            Append("I", KindQtc, q.Id, json, null, 0);
            return q.Id;
        }
    }

    public void UpdateQtc(Qtc q)
    {
        lock (_lock)
        {
            var before = RowJson("qtc", q.Id) ?? throw new KeyNotFoundException($"QTC {q.Id} inesistente");
            var json = JsonSerializer.Serialize(q, Json);
            WriteQtcRow(q.Id, json, q.TimeUtc);
            Append("U", KindQtc, q.Id, json, before, 0);
        }
    }

    public bool DeleteQtc(long id)
    {
        lock (_lock)
        {
            var before = RowJson("qtc", id);
            if (before == null) return false;
            DeleteRow("qtc", id);
            Append("D", KindQtc, id, null, before, 0);
            return true;
        }
    }

    public List<Qtc> LoadQtcs()
    {
        var res = new List<Qtc>();
        using var cmd = _db.CreateCommand();
        cmd.CommandText = "SELECT json FROM qtc ORDER BY ts, id";
        using var r = cmd.ExecuteReader();
        while (r.Read()) res.Add(JsonSerializer.Deserialize<Qtc>(r.GetString(0), Json)!);
        return res;
    }

    // ---------- Annulla ----------

    /// <summary>Vero se c'è una modifica che si può annullare.</summary>
    public bool CanUndo => LastUndoable() != null;

    /// <summary>Descrizione dell'ultima modifica annullabile (per il menu "Annulla ...").</summary>
    public string? UndoDescription
    {
        get
        {
            var e = LastUndoable();
            if (e == null) return null;
            var call = e.After ?? e.Before;
            string who = "";
            if (e.Kind == KindQso && call != null) try { who = " " + QsoFromJson(call).Call; } catch { }
            return e.Op switch { "I" => "inserimento", "U" => "modifica", _ => "cancellazione" } + $" {e.Kind}{who}";
        }
    }

    JournalEntry? LastUndoable()
    {
        for (int i = _entries.Count - 1; i >= 0; i--)
        {
            var e = _entries[i];
            if (e.UndoOf > 0 || _undone.Contains(e.Seq)) continue;
            return e;
        }
        return null;
    }

    /// <summary>Annulla l'ultima modifica non ancora annullata. L'annullamento è a sua volta registrato nel journal.</summary>
    public bool Undo()
    {
        lock (_lock)
        {
            var e = LastUndoable();
            if (e == null) return false;
            var table = e.Kind == KindQso ? "qso" : "qtc";
            var current = RowJson(table, e.Id);
            switch (e.Op)
            {
                case "I": DeleteRow(table, e.Id); Append("D", e.Kind, e.Id, null, current, e.Seq); break;
                case "U": WriteRaw(e.Kind, e.Id, e.Before!); Append("U", e.Kind, e.Id, e.Before, current, e.Seq); break;
                case "D": WriteRaw(e.Kind, e.Id, e.Before!); Append("I", e.Kind, e.Id, e.Before, null, e.Seq); break;
            }
            _undone.Add(e.Seq);
            return true;
        }
    }

    // ---------- Recupero ----------

    /// <summary>
    /// Ricostruisce un database a partire dal journal (es. dopo un crash con database danneggiato).
    /// Il nuovo database non deve esistere; il journal viene copiato accanto al nuovo database.
    /// </summary>
    public static LogStore Recover(string journalPath, string newDbPath)
    {
        if (File.Exists(newDbPath)) throw new IOException($"Il file {newDbPath} esiste già");
        var entries = ReadJournal(journalPath).ToList();
        var newJournal = newDbPath + ".journal";
        File.Copy(journalPath, newJournal, true);
        var store = new LogStore(newDbPath, newJournal);
        store.Replay(entries);
        return store;
    }

    /// <summary>Riapplica il journal al database corrente (idempotente: lo stato finale dipende solo dall'ultima voce per ogni id).</summary>
    public void ReplayJournal() => Replay(_entries);

    void Replay(IEnumerable<JournalEntry> entries)
    {
        lock (_lock)
        {
            using var tx = _db.BeginTransaction();
            foreach (var e in entries)
            {
                var table = e.Kind == KindQso ? "qso" : "qtc";
                if (e.Op == "D") DeleteRow(table, e.Id, tx);
                else if (e.After != null) WriteRaw(e.Kind, e.Id, e.After, tx);
            }
            tx.Commit();
        }
    }

    public static IEnumerable<JournalEntry> ReadJournal(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var sr = new StreamReader(fs, Encoding.UTF8);
        string? line;
        while ((line = sr.ReadLine()) != null)
        {
            var f = line.Split('\t');
            if (f.Length < 8) continue;   // riga troncata da un crash: ignorata
            if (!long.TryParse(f[0], out var seq) || !long.TryParse(f[4], out var id)) continue;
            DateTime.TryParse(f[1], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t);
            long.TryParse(f[7], out var undoOf);
            yield return new JournalEntry(seq, t, f[2], f[3], id, f[5].Length == 0 ? null : f[5], f[6].Length == 0 ? null : f[6], undoOf);
        }
    }

    // ---------- interni ----------

    void Append(string op, string kind, long id, string? after, string? before, long undoOf)
    {
        var e = new JournalEntry(++_seq, DateTime.UtcNow, op, kind, id, after, before, undoOf);
        _journal.Write(string.Join("\t", e.Seq.ToString(CultureInfo.InvariantCulture), e.TimeUtc.ToString("o", CultureInfo.InvariantCulture),
            op, kind, id.ToString(CultureInfo.InvariantCulture), after ?? "", before ?? "", undoOf.ToString(CultureInfo.InvariantCulture)));
        _journal.Write('\n');
        _journal.Flush();
        try { ((FileStream)_journal.BaseStream).Flush(true); } catch { /* best effort */ }
        Track(e);
    }

    long NextId(string table)
    {
        using var cmd = _db.CreateCommand();
        cmd.CommandText = $"SELECT IFNULL(MAX(id),0)+1 FROM {table}";
        long next = Convert.ToInt64(cmd.ExecuteScalar(), CultureInfo.InvariantCulture);
        // non riusare id già comparsi nel journal (anche se cancellati): l'annullamento resta univoco
        long maxJ = _entries.Where(e => e.Kind == (table == "qso" ? KindQso : KindQtc)).Select(e => e.Id).DefaultIfEmpty(0).Max();
        return Math.Max(next, maxJ + 1);
    }

    void WriteQsoRow(long id, string json, Qso q, SqliteTransaction? tx = null)
    {
        using var cmd = _db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO qso(id,ts,call,band,mode,json) VALUES($id,$ts,$c,$b,$m,$j) ON CONFLICT(id) DO UPDATE SET ts=$ts,call=$c,band=$b,mode=$m,json=$j";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$ts", q.TimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$c", q.Call);
        cmd.Parameters.AddWithValue("$b", q.Band);
        cmd.Parameters.AddWithValue("$m", q.Mode.ToString());
        cmd.Parameters.AddWithValue("$j", json);
        cmd.ExecuteNonQuery();
    }

    void WriteQtcRow(long id, string json, DateTime ts, SqliteTransaction? tx = null)
    {
        using var cmd = _db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = "INSERT INTO qtc(id,ts,json) VALUES($id,$ts,$j) ON CONFLICT(id) DO UPDATE SET ts=$ts,json=$j";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$ts", ts.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$j", json);
        cmd.ExecuteNonQuery();
    }

    void WriteRaw(string kind, long id, string json, SqliteTransaction? tx = null)
    {
        if (kind == KindQso) { var q = QsoFromJson(json); WriteQsoRow(id, json, q, tx); }
        else { var q = JsonSerializer.Deserialize<Qtc>(json, Json)!; WriteQtcRow(id, json, q.TimeUtc, tx); }
    }

    void DeleteRow(string table, long id, SqliteTransaction? tx = null)
    {
        using var cmd = _db.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = $"DELETE FROM {table} WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    string? RowJson(string table, long id)
    {
        using var cmd = _db.CreateCommand();
        cmd.CommandText = $"SELECT json FROM {table} WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        return cmd.ExecuteScalar() as string;
    }

    public static string ToJson(Qso q) => JsonSerializer.Serialize(q, Json);

    public static Qso QsoFromJson(string json)
    {
        var q = JsonSerializer.Deserialize<Qso>(json, Json)!;
        // NewMults è in sola lettura: lo ripopoliamo a mano
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty(nameof(Qso.NewMults), out var nm) && nm.ValueKind == JsonValueKind.Array)
        {
            q.NewMults.Clear();
            foreach (var x in nm.EnumerateArray()) q.NewMults.Add(x.GetString() ?? "");
        }
        q.TimeUtc = DateTime.SpecifyKind(q.TimeUtc, DateTimeKind.Utc);
        return q;
    }

    public void Dispose()
    {
        _journal.Dispose();
        _db.Dispose();
    }
}
