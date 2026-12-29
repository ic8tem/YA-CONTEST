// YA-CONTEST — GPL-3.0-or-later
using System.Globalization;
using Microsoft.Data.Sqlite;
using YaContest.Core.Model;

namespace YaContest.Core.Data;

/// <summary>Un contest (istanza) presente nel database N1MM.</summary>
public sealed record N1mmContestInstance(int ContestNr, string ContestName, string StartDate, string SentExchange, int QsoCount);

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
/// Importa i QSO da un database N1MM Logger+ (.s3db, SQLite, tabella DXLOG). Il file è aperto in sola lettura.
/// La banda è ricalcolata dalla frequenza (alcune righe hanno la frequenza nel campo Band).
/// </summary>
public static class N1mmDatabaseImport
{
    /// <summary>Colonne usate per comporre lo scambio ricevuto (RcvdExch), nell'ordine, se non vuote.</summary>
    public static readonly string[] DefaultExchangeColumns = { "NR", "Exchange1", "Sect", "ZN", "GridSquare", "Name", "Power", "MiscText", "Prec", "CK", "QTH" };

    static SqliteConnection Open(string path, out string? tempCopy)
    {
        tempCopy = null;
        try
        {
            var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
            c.Open();
            using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT count(*) FROM sqlite_master"; cmd.ExecuteScalar();
            return c;
        }
        catch (SqliteException)
        {
            // file in cartella di sola lettura con WAL: si lavora su una copia temporanea
            tempCopy = Path.Combine(Path.GetTempPath(), "yac_n1mm_" + Guid.NewGuid().ToString("N") + ".s3db");
            File.Copy(path, tempCopy);
            var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = tempCopy, Mode = SqliteOpenMode.ReadOnly, Pooling = false }.ToString());
            c.Open();
            return c;
        }
    }

    static void Close(SqliteConnection c, string? temp)
    {
        c.Dispose();
        if (temp != null) try { File.Delete(temp); } catch { /* ignora */ }
    }

    public static List<N1mmContestInstance> ListContests(string path)
    {
        var res = new List<N1mmContestInstance>();
        var c = Open(path, out var temp);
        try
        {
            var counts = new Dictionary<int, int>();
            using (var cmd = c.CreateCommand())
            {
                cmd.CommandText = "SELECT ContestNR, count(*) FROM DXLOG GROUP BY ContestNR";
                using var r = cmd.ExecuteReader();
                while (r.Read()) counts[r.IsDBNull(0) ? 0 : Convert.ToInt32(r.GetValue(0), CultureInfo.InvariantCulture)] = r.GetInt32(1);
            }
            bool hasInstances = TableExists(c, "ContestInstance");
            if (hasInstances)
            {
                using var cmd = c.CreateCommand();
                cmd.CommandText = "SELECT ContestNR, ContestName, StartDate, SentExchange FROM ContestInstance ORDER BY ContestNR";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    int nr = r.IsDBNull(0) ? 0 : Convert.ToInt32(r.GetValue(0), CultureInfo.InvariantCulture);
                    res.Add(new N1mmContestInstance(nr, S(r, 1), S(r, 2), S(r, 3), counts.GetValueOrDefault(nr)));
                    counts.Remove(nr);
                }
            }
            foreach (var kv in counts) res.Add(new N1mmContestInstance(kv.Key, "", "", "", kv.Value));
        }
        finally { Close(c, temp); }
        return res;
    }

    static bool TableExists(SqliteConnection c, string name)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name=$n";
        cmd.Parameters.AddWithValue("$n", name);
        return Convert.ToInt32(cmd.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
    }

    static string S(SqliteDataReader r, int i) => r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i), CultureInfo.InvariantCulture) ?? "";

    /// <summary>Legge i QSO (di un solo contest se contestNr è indicato).</summary>
    public static List<N1mmRecord> ReadQsos(string path, int? contestNr = null, string[]? exchangeColumns = null)
    {
        exchangeColumns ??= DefaultExchangeColumns;
        var res = new List<N1mmRecord>();
        var c = Open(path, out var temp);
        try
        {
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT * FROM DXLOG" + (contestNr != null ? " WHERE ContestNR = $nr" : "") + " ORDER BY TS";
            if (contestNr != null) cmd.Parameters.AddWithValue("$nr", contestNr.Value);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var raw = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < r.FieldCount; i++) raw[r.GetName(i)] = S(r, i);
                res.Add(ToRecord(raw, exchangeColumns));
            }
        }
        finally { Close(c, temp); }
        return res;
    }

    /// <summary>Converte una riga DXLOG (colonne → valori) in QSO.</summary>
    public static N1mmRecord ToRecord(Dictionary<string, string> raw, string[] exchangeColumns)
    {
        string G(string k) => raw.TryGetValue(k, out var v) ? v.Trim() : "";
        double freq = ParseD(G("Freq"));
        double bandCol = ParseD(G("Band"));
        if (freq <= 0 && bandCol > 1000) freq = bandCol;            // frequenza finita nel campo Band
        if (freq <= 0 && bandCol > 0) freq = bandCol * 1000;          // solo banda in MHz
        var band = Band.FromKHz(freq)?.Name ?? (bandCol > 1000 ? Band.FromKHz(bandCol)?.Name : Band.FromKHz(bandCol * 1000)?.Name) ?? "";
        var ts = DateTime.TryParse(G("TS"), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var t) ? t : default;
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
