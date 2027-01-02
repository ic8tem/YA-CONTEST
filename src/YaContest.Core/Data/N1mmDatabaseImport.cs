// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Microsoft.Data.Sqlite;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Un contest (istanza) presente nel database N1MM.</summary>
public sealed record N1mmContestInstance(int ContestNr, string ContestName, string StartDate, string SentExchange, int QsoCount)
{
    public DateTime? FirstUtc { get; init; }
    public DateTime? LastUtc { get; init; }
    /// <summary>Nome Cabrillo e nome per esteso, se l'archivio li ha.</summary>
    public string Cabrillo { get; init; } = "";
    public string FullName { get; init; } = "";
    /// <summary>Categoria come parole Cabrillo separate da spazi; vuota se non scritta.</summary>
    public string Category { get; init; } = "";
    public string Operators { get; init; } = "";
    /// <summary>Punteggio dichiarato salvato da N1MM; null se non c'è.</summary>
    public long? Claimed { get; init; }
    /// <summary>Il contenitore dei QSO cancellati, non un contest.</summary>
    public bool Deleted => ContestNr < 0 || ContestName.Equals("DELETEDQS", StringComparison.OrdinalIgnoreCase);
}

/// <summary>Un QSO letto da N1MM, con i campi grezzi (nome colonna → valore) per mappature specifiche.</summary>
public sealed class N1mmRecord
{
    public Qso Qso { get; init; } = new();
    public string ContestName { get; init; } = "";
    public int ContestNr { get; init; }
    public bool IsDupe { get; init; }
    public Dictionary<string, string> Raw { get; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Importa i QSO da un database N1MM Logger+ (.s3db, SQLite, tabella DXLOG). Si legge da una copia temporanea (<see cref="N1mmArchive"/>).
/// La banda è ricalcolata dalla frequenza (alcune righe hanno la frequenza nel campo Band).
/// </summary>
public static class N1mmDatabaseImport
{
    /// <summary>Colonne usate per comporre lo scambio ricevuto (RcvdExch), nell'ordine, se non vuote.</summary>
    public static readonly string[] DefaultExchangeColumns = { "NR", "Exchange1", "Sect", "ZN", "GridSquare", "Name", "Power", "MiscText", "Prec", "CK", "QTH" };

    public static List<N1mmContestInstance> ListContests(string path)
    {
        using var a = N1mmArchive.Open(path);
        return a.AllContests();
    }

    /// <summary>Legge i QSO (di un solo contest se contestNr è indicato).</summary>
    public static List<N1mmRecord> ReadQsos(string path, int? contestNr = null, string[]? exchangeColumns = null)
    {
        using var a = N1mmArchive.Open(path);
        return a.Read(contestNr, default, exchangeColumns);
    }

    /// <summary>Le righe di una ricerca, colonna → valore: le versioni di N1MM non hanno tutte le stesse colonne.</summary>
    static IEnumerable<Dictionary<string, string>> Rows(SqliteConnection c, string sql, int? nr = null)
    {
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        if (nr != null) cmd.Parameters.AddWithValue("$nr", nr.Value);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var raw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < r.FieldCount; i++) raw[r.GetName(i)] = S(r, i);
            yield return raw;
        }
    }

    static string Get(Dictionary<string, string> row, string column) => row.TryGetValue(column, out var v) ? v.Trim() : "";

    internal static List<N1mmContestInstance> ReadContests(SqliteConnection c)
    {
        var counts = new Dictionary<int, (int N, DateTime? First, DateTime? Last)>();
        foreach (var r in Rows(c, "SELECT ContestNR AS nr, count(*) AS n, min(CASE WHEN TS LIKE '____-%' THEN TS END) AS a, max(CASE WHEN TS LIKE '____-%' THEN TS END) AS b FROM DXLOG GROUP BY ContestNR"))
        {
            int.TryParse(Get(r, "nr"), out var nr); int.TryParse(Get(r, "n"), out var n);
            counts[nr] = (counts.GetValueOrDefault(nr).N + n, Time(Get(r, "a")), Time(Get(r, "b")));   // senza numero = 0
        }
        N1mmContestInstance With(N1mmContestInstance x) => counts.Remove(x.ContestNr, out var k) ? (x with { QsoCount = k.N, FirstUtc = k.First, LastUtc = k.Last }) : x;
        var names = new Dictionary<string, (string Cabrillo, string Full)>(StringComparer.OrdinalIgnoreCase);
        if (TableExists(c, "Contest")) foreach (var r in Rows(c, "SELECT * FROM Contest")) names[Get(r, "Name")] = (Get(r, "CabrilloName"), Get(r, "DisplayName"));
        var res = new List<N1mmContestInstance>();
        if (TableExists(c, "ContestInstance"))
            foreach (var r in Rows(c, "SELECT * FROM ContestInstance ORDER BY ContestNR"))
            {
                int.TryParse(Get(r, "ContestNR"), out var nr);
                var (cab, full) = names.GetValueOrDefault(Get(r, "ContestName"));
                res.Add(With(new N1mmContestInstance(nr, Get(r, "ContestName"), Get(r, "StartDate"), Get(r, "SentExchange"), 0)
                {
                    Cabrillo = cab ?? "", FullName = full ?? "", Operators = Get(r, "Operators"), Category = CategoryOf(r),
                    Claimed = long.TryParse(Get(r, "ClaimedScore"), out var s) && s > 0 ? s : null,
                }));
            }
        // QSO di un contest che non è nell'elenco: il nome è scritto nei QSO
        foreach (var nr in counts.Keys.ToList())
        {
            var name = Rows(c, "SELECT * FROM DXLOG WHERE ifnull(ContestNR, 0) = $nr LIMIT 1", nr).Select(r => Get(r, "ContestName")).FirstOrDefault() ?? "";
            var (cab, full) = names.GetValueOrDefault(name);
            res.Add(With(new N1mmContestInstance(nr, name, "", "", 0) { Cabrillo = cab ?? "", FullName = full ?? "" }));
        }
        return res;
    }

    static readonly string[] CategoryColumns = { "OperatorCategory", "AssistedCategory", "BandCategory", "PowerCategory", "ModeCategory", "TransmitterCategory", "StationCategory", "TimeCategory", "OverlayCategory" };

    /// <summary>Le voci della categoria che sono parole Cabrillo («N/A» e le altre restano fuori).</summary>
    static string CategoryOf(Dictionary<string, string> row)
    {
        var w = CategoryColumns.SelectMany(k => Get(row, k).ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)).Where(Export.ContestCategory.IsWord).Distinct().ToList();
        return w.Count == 0 ? "" : string.Join(" ", w.Any(x => x.StartsWith("SINGLE", StringComparison.Ordinal) || x.StartsWith("MULTI", StringComparison.Ordinal) || x == "CHECKLOG") ? w : w.Prepend("SINGLE-OP"));
    }

    internal static N1mmStation ReadStation(SqliteConnection c)
    {
        if (!TableExists(c, "Station") || Rows(c, "SELECT * FROM Station LIMIT 1").FirstOrDefault() is not { } r) return new();
        int.TryParse(Get(r, "CQZone"), out var cq); int.TryParse(Get(r, "IARUZone"), out var itu);
        return new(Get(r, "Call").ToUpperInvariant(), Get(r, "Name"), Geo.Locator.IsValid(Get(r, "GridSquare")) ? Get(r, "GridSquare").ToUpperInvariant() : "", cq, itu);
    }

    internal static List<N1mmRecord> ReadRecords(SqliteConnection c, int? nr, string[] exchangeColumns, CancellationToken ct)
    {
        var res = new List<N1mmRecord>();
        foreach (var raw in Rows(c, "SELECT * FROM DXLOG" + (nr != null ? " WHERE ifnull(ContestNR, 0) = $nr" : "") + " ORDER BY TS", nr))
        {
            ct.ThrowIfCancellationRequested();
            res.Add(ToRecord(raw, exchangeColumns));
        }
        return res;
    }

    internal static bool TableExists(SqliteConnection c, string name)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name=$n COLLATE NOCASE";
        cmd.Parameters.AddWithValue("$n", name);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
    }

    static string S(SqliteDataReader r, int i) => r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i), CultureInfo.InvariantCulture) ?? "";

    static DateTime? Time(string s) => DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t) ? t : null;

    /// <summary>Converte una riga DXLOG (colonne → valori) in QSO.</summary>
    public static N1mmRecord ToRecord(Dictionary<string, string> raw, string[] exchangeColumns)
    {
        string G(string k) => raw.TryGetValue(k, out var v) ? v.Trim() : "";
        double freq = ParseD(G("Freq"));
        double bandCol = ParseD(G("Band"));
        if (freq <= 0 && bandCol > 1000) freq = bandCol;            // frequenza finita nel campo Band
        if (freq <= 0 && bandCol > 0) freq = bandCol * 1000;          // solo banda in MHz
        var band = Band.FromKHz(freq)?.Name ?? (bandCol > 1000 ? Band.FromKHz(bandCol)?.Name : Band.FromKHz(bandCol * 1000)?.Name) ?? "";
        var ts = Time(G("TS")) ?? default;
        var exch = new List<string>();
        foreach (var col in exchangeColumns)
        {
            var v = G(col);
            if (v.Length == 0 || ((col.Equals("NR", StringComparison.OrdinalIgnoreCase) || col.Equals("ZN", StringComparison.OrdinalIgnoreCase) || col.Equals("CK", StringComparison.OrdinalIgnoreCase)) && v == "0")) continue;
            exch.Add(v);
        }
        int.TryParse(G("SentNr"), out var sentNr);
        var q = new Qso
        {
            TimeUtc = DateTime.SpecifyKind(ts, DateTimeKind.Utc),
            FreqKHz = freq,
            Band = band,
            Mode = MapMode(G("Mode")),
            Call = G("Call").ToUpperInvariant(),
            SentRst = G("SNT"),
            RcvdRst = G("RCV"),
            RcvdExch = exch.ToArray(),
            SentNr = sentNr,
            Operator = G("Operator"),
            Radio = int.TryParse(G("RadioNR"), out var rn) && rn > 0 ? rn : 1,
            IsRun = G("IsRunQSO") == "1",
            Comment = G("Comment"),
            Points = int.TryParse(G("Points"), out var p) ? p : 0,
            Country = G("CountryPrefix"),
            Continent = G("Continent"),
            CqZone = int.TryParse(G("ZN"), out var z) ? z : 0,
        };
        q.IsDupe = G("ContactType") == "D";
        var rec = new N1mmRecord { Qso = q, ContestName = G("ContestName"), ContestNr = int.TryParse(G("ContestNR"), out var cn) ? cn : 0, IsDupe = q.IsDupe };
        foreach (var kv in raw) rec.Raw[kv.Key] = kv.Value;
        return rec;
    }

    static double ParseD(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;

    public static Mode MapMode(string m) => m.Trim().ToUpperInvariant() switch
    {
        "CW" => Mode.CW,
        "USB" or "LSB" or "SSB" => Mode.SSB,
        "FM" => Mode.FM,
        "AM" => Mode.AM,
        "RTTY" or "FSK" or "AFSK" => Mode.RTTY,
        "FT8" => Mode.FT8,
        "FT4" => Mode.FT4,
        var x when x.StartsWith("PSK") || x.StartsWith("QPSK") || x.StartsWith("BPSK") => Mode.PSK,
        _ => Mode.DIGI,
    };
}
