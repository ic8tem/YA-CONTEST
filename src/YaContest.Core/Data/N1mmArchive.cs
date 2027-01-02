// YA-CONTEST — GPL-3.0-or-later
// Archivio dei log di N1MM Logger+ (.s3db) letto da una copia temporanea: N1MM può essere acceso e nella sua cartella non si scrive niente,
// nemmeno i file di servizio che SQLite crea aprendo un archivio. La copia si toglie quando si chiude.
using Microsoft.Data.Sqlite;

namespace YaContest.Core.Data;

/// <summary>I dati della stazione scritti in N1MM.</summary>
public sealed record N1mmStation(string Call = "", string Name = "", string Locator = "", int CqZone = 0, int ItuZone = 0);

public sealed class N1mmArchive : IDisposable
{
    const string TempPrefix = "ya-contest-n1mm-";
    /// <summary>I file che formano un archivio aperto: quello principale e le modifiche non ancora riversate (WAL o giornale).</summary>
    static readonly string[] Parts = { "", "-wal", "-journal" };

    readonly string _dir, _copy;

    public string Source { get; }
    public N1mmStation Station { get; private set; } = new();
    /// <summary>I contest con almeno un QSO, dal più recente; senza quelli cancellati in N1MM.</summary>
    public IReadOnlyList<N1mmContestInstance> Contests { get; private set; } = Array.Empty<N1mmContestInstance>();
    /// <summary>QSO cancellati, che N1MM tiene da parte: non si importano.</summary>
    public int DeletedQsos { get; private set; }

    N1mmArchive(string source, string dir) { Source = source; _dir = dir; _copy = Path.Combine(dir, "archivio.s3db"); }

    /// <param name="tempRoot">Dove fare la copia; null = cartella temporanea del sistema.</param>
    /// <exception cref="InvalidDataException">Il file non è un archivio di N1MM.</exception>
    public static N1mmArchive Open(string path, CancellationToken ct = default, string? tempRoot = null)
    {
        var root = tempRoot ?? Path.GetTempPath();
        CleanOld(root, DateTime.UtcNow);
        var a = new N1mmArchive(path, Path.Combine(root, TempPrefix + Guid.NewGuid().ToString("N")));
        try
        {
            Directory.CreateDirectory(a._dir);
            a.TakeCopy(ct);
            using var c = a.Connect();
            if (!N1mmDatabaseImport.TableExists(c, "DXLOG")) throw new InvalidDataException("non è un archivio di N1MM: manca la tabella dei QSO");
            ct.ThrowIfCancellationRequested();
            a.Station = N1mmDatabaseImport.ReadStation(c);
            var all = N1mmDatabaseImport.ReadContests(c);
            a.DeletedQsos = all.Where(x => x.Deleted).Sum(x => x.QsoCount);
            a.Contests = all.Where(x => !x.Deleted && x.QsoCount > 0).OrderByDescending(x => x.LastUtc ?? DateTime.MinValue).ThenBy(x => x.ContestNr).ToList();
            return a;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 26) { a.Dispose(); throw new InvalidDataException("non è un archivio di N1MM", ex); }   // SQLITE_NOTADB
        catch { a.Dispose(); throw; }
    }

    /// <summary>I QSO di un contest (tutti, se null), in ordine di tempo.</summary>
    public List<N1mmRecord> Read(int? contestNr, CancellationToken ct = default, string[]? exchangeColumns = null)
    {
        using var c = Connect();
        return N1mmDatabaseImport.ReadRecords(c, contestNr, exchangeColumns ?? N1mmDatabaseImport.DefaultExchangeColumns, ct);
    }

    internal List<N1mmContestInstance> AllContests() { using var c = Connect(); return N1mmDatabaseImport.ReadContests(c); }

    // sulla copia si può anche scrivere: serve a SQLite per riversarci le modifiche rimaste nei file accanto
    SqliteConnection Connect()
    {
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _copy, Mode = SqliteOpenMode.ReadWrite, Pooling = false }.ToString());
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }

    /// <summary>La copia vale se mentre la si faceva l'archivio non è cambiato e se si legge intera; altrimenti si rifà.</summary>
    void TakeCopy(CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            var before = Stamp(Source);
            foreach (var p in Parts) CopyPart(Source + p, _copy + p, p.Length == 0, ct);
            bool still = Stamp(Source) == before;
            if (still && Sound()) return;
            if (attempt == 5) throw new IOException(still ? "l'archivio è rovinato: aprilo prima con N1MM" : "N1MM sta scrivendo nell'archivio: riprova fra un momento");
            if (ct.WaitHandle.WaitOne(300)) ct.ThrowIfCancellationRequested();
        }
    }

    bool Sound()
    {
        using var c = Connect();
        using var cmd = c.CreateCommand(); cmd.CommandText = "PRAGMA quick_check(1)";
        try { return cmd.ExecuteScalar() as string == "ok"; }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 11) { return false; }   // SQLITE_CORRUPT
    }

    static FileStream Shared(string f) => new(f, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

    /// <summary>Lunghezza, data e inizio dei file: cambiano a ogni scrittura (nell'inizio c'è il contatore delle modifiche di SQLite).</summary>
    static string Stamp(string path) => string.Join("|", Parts.Select(p =>
    {
        try
        {
            using var fs = Shared(path + p);
            var b = new byte[100]; int n = fs.Read(b, 0, b.Length);
            return $"{fs.Length} {File.GetLastWriteTimeUtc(path + p).Ticks} {Convert.ToHexString(b, 0, n)}";
        }
        catch (FileNotFoundException) when (p.Length > 0) { return "-"; }
    }));

    static void CopyPart(string from, string to, bool needed, CancellationToken ct)
    {
        if (File.Exists(to)) File.Delete(to);
        try
        {
            using var r = Shared(from); using var w = new FileStream(to, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            var b = new byte[1 << 20];
            for (int n; (n = r.Read(b, 0, b.Length)) > 0;) { ct.ThrowIfCancellationRequested(); w.Write(b, 0, n); }
        }
        catch (FileNotFoundException) when (!needed) { }
    }

    /// <summary>Copie rimaste da un programma chiuso a metà: dopo un giorno non servono a nessuno.</summary>
    static void CleanOld(string root, DateTime nowUtc)
    {
        try
        {
            foreach (var d in Directory.GetDirectories(root, TempPrefix + "*"))
                if (Directory.GetCreationTimeUtc(d) < nowUtc.AddDays(-1)) Directory.Delete(d, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_dir)) Directory.Delete(_dir, true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }   // la toglie CleanOld la prossima volta
    }
}
