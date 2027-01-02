// YA-CONTEST — GPL-3.0-or-later
// Invio dei QSO a QLog (logbook di OK1MLG, github.com/foldynl/QLog), in due modi a scelta:
//   sqlite → scrittura diretta nella tabella contacts del suo qlog.db (solo INSERT: mai UPDATE o DELETE di righe di QLog);
//   udp    → messaggio WSJT-X «Logged ADIF» (tipo 12) alla porta UDP su cui QLog ascolta WSJT-X (2237 di serie).
// Cosa risulta dal codice di QLog (schema 45, dicembre 2026):
//   - il file è QStandardPaths::AppLocalDataLocation + "/qlog.db" con organizzazione "hamradio" e applicazione "QLog";
//   - la versione dello schema è la riga più alta di schema_versions(version, updated);
//   - QLog apre il file in WAL con PRAGMA foreign_keys = ON e registra la funzione REGEXP (QSQLITE_ENABLE_REGEXP):
//     il trigger insert_contacts_autovalue la usa a ogni INSERT in contacts, quindi chi scrive deve fornirla;
//   - la tabella del log di QLog (QSqlTableModel) non si accorge delle scritture esterne: i QSO compaiono quando QLog
//     rilegge la tabella (cambio di filtro, ricerca, nuovo QSO registrato in QLog, riavvio);
//   - i campi ADIF che non hanno una colonna vanno nella colonna JSON "fields" (chiave = nome ADIF minuscolo).
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using YaContest.Core.Model;
using PracticeLog = YaContest.Core.Contest.PracticeLog;

namespace YaContest.Core.Export;

/// <summary>Impostazioni dell'invio a QLog (Impostazioni › Rete › QLog).</summary>
public sealed class QLogSettings
{
    public bool Enabled { get; set; }
    /// <summary>sqlite | udp</summary>
    public string Method { get; set; } = "sqlite";
    /// <summary>Percorso di qlog.db; vuoto = quello di serie di QLog per il sistema operativo.</summary>
    public string DbPath { get; set; } = "";
    /// <summary>host:porta dove QLog ascolta i messaggi WSJT-X.</summary>
    public string UdpTarget { get; set; } = "127.0.0.1:2237";
    /// <summary>Copia di qlog.db prima della prima scrittura di ogni sessione di YA-CONTEST.</summary>
    public bool Backup { get; set; } = true;
    /// <summary>Accetta uno schema più recente di quello provato (se ha tutte le colonne necessarie).</summary>
    public bool AllowNewerSchema { get; set; }
}

/// <summary>Errore con un messaggio già pronto per l'utente.</summary>
public sealed class QLogException : Exception
{
    public QLogException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>Paese DXCC del corrispondente per le colonne dxcc/country/cont/cqz/ituz di QLog.</summary>
public sealed record QLogDxcc(int Dxcc, string Country, string Continent, int CqZone, int ItuZone);

/// <summary>Esito di un invio: QSO scritti e QSO già presenti (saltati).</summary>
public readonly record struct QLogResult(int Added, int Skipped, string? BackupPath);

public static class QLogPaths
{
    /// <summary>Percorsi possibili di qlog.db, nell'ordine in cui cercarli.</summary>
    public static List<string> Candidates()
    {
        var l = new List<string>();
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (OperatingSystem.IsWindows())
            l.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "hamradio", "QLog", "qlog.db"));
        else if (OperatingSystem.IsMacOS())
            l.Add(Path.Combine(home, "Library", "Application Support", "hamradio", "QLog", "qlog.db"));
        else
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            l.Add(Path.Combine(string.IsNullOrEmpty(xdg) ? Path.Combine(home, ".local", "share") : xdg, "hamradio", "QLog", "qlog.db"));
            l.Add(Path.Combine(home, ".var", "app", "io.github.foldynl.QLog", "data", "hamradio", "QLog", "qlog.db"));   // Flatpak
        }
        return l;
    }

    /// <summary>Il primo qlog.db esistente, altrimenti il percorso di serie (anche se manca).</summary>
    public static string Default()
    {
        var c = Candidates();
        return c.FirstOrDefault(File.Exists) ?? c[0];
    }

    public static string Resolve(QLogSettings s) => s.DbPath.Trim().Length > 0 ? s.DbPath.Trim() : Default();
}

/// <summary>Una riga per la tabella contacts di QLog: colonna → valore, più i campi ADIF senza colonna.</summary>
public sealed class QLogRow
{
    public Dictionary<string, object?> Columns { get; } = new(StringComparer.OrdinalIgnoreCase);
    public SortedDictionary<string, string> Extra { get; } = new(StringComparer.Ordinal);

    public string Call => Columns.TryGetValue("callsign", out var v) ? v as string ?? "" : "";

    /// <summary>
    /// Riga di un QSO di YA-CONTEST. Si parte dall'ADIF che YA-CONTEST esporta (stessa logica per scambio, SRX/STX,
    /// locatore, CONTEST_ID), poi si aggiungono paese e dati della propria stazione.
    /// </summary>
    public static QLogRow FromQso(Qso q, StationInfo me, AdifOptions o, Func<string, QLogDxcc?>? dxcc = null, int myDxcc = 0)
    {
        var rec = AdifReader.ParseRecords(AdifWriter.Write(me, o, new[] { q })).FirstOrDefault()
                  ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var r = new QLogRow();
        var c = r.Columns;
        foreach (var (k0, v) in rec)
        {
            var k = k0.ToLowerInvariant();
            if (v.Length == 0 || k is "qso_date" or "time_on") continue;
            switch (k)
            {
                case "call": c["callsign"] = v.ToUpperInvariant(); break;
                case "freq": c["freq"] = double.Parse(v, CultureInfo.InvariantCulture); break;
                case "stx" or "srx" or "cqz" or "ituz": if (int.TryParse(v, out var n)) c[k] = n; break;
                case "distance": if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var d)) c[k] = d; break;
                case "band": c[k] = v.ToLowerInvariant(); break;
                case "comment": c["comment_intl"] = v; c["comment"] = Ascii(v); break;
                default:
                    if (KnownColumns.Contains(k)) c[k] = v; else r.Extra[k] = v;
                    break;
            }
        }
        var t = DateTime.SpecifyKind(q.TimeUtc, DateTimeKind.Utc);
        c["start_time"] = QtTime(t);
        c["end_time"] = QtTime(t);
        if (!c.ContainsKey("band") && Band.FromKHz(q.FreqKHz) is { } b) c["band"] = AdifWriter.AdifBand(b.Name).ToLowerInvariant();
        var call = q.Call.Trim().ToUpperInvariant();
        var pfx = Geo.Wpx.Prefix(call);
        if (pfx.Length > 0) c["pfx"] = pfx;
        if (dxcc?.Invoke(call) is { } x)
        {
            if (x.Dxcc > 0) c["dxcc"] = x.Dxcc;
            if (x.Country.Length > 0) { c["country_intl"] = x.Country; c["country"] = Ascii(x.Country); }
            if (x.Continent.Length > 0) c["cont"] = x.Continent;
            if (!c.ContainsKey("cqz") && x.CqZone > 0) c["cqz"] = x.CqZone;
            if (!c.ContainsKey("ituz") && x.ItuZone > 0) c["ituz"] = x.ItuZone;
        }
        else if (q.Country.Length > 0) { c["country_intl"] = q.Country; c["country"] = Ascii(q.Country); if (q.Continent.Length > 0) c["cont"] = q.Continent; }
        if (me.CqZone > 0) c["my_cq_zone"] = me.CqZone;
        if (me.ItuZone > 0) c["my_itu_zone"] = me.ItuZone;
        if (myDxcc > 0) c["my_dxcc"] = myDxcc;
        if (me.Country.Length > 0) { c["my_country_intl"] = me.Country; c["my_country"] = Ascii(me.Country); }
        if (me.PowerW > 0) c["tx_pwr"] = me.PowerW;
        if (o.ProgramId.Length > 0) r.Extra["app_yacontest_program"] = o.ProgramId + " " + o.ProgramVersion;
        return r;
    }

    /// <summary>Data e ora come le scrive Qt in SQLite (QDateTime UTC → ISODateWithMs).</summary>
    public static string QtTime(DateTime utc) => utc.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    /// <summary>Testo senza accenti (colonne «ASCII» di QLog: country, comment, name… accanto a *_intl).</summary>
    public static string Ascii(string s)
    {
        var sb = new StringBuilder(s.Length);
        foreach (var ch in s.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch < 128 ? ch : '?');
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>Campi ADIF che in QLog hanno una colonna con lo stesso nome (gli altri vanno nel JSON "fields").</summary>
    static readonly HashSet<string> KnownColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "mode", "submode", "rst_sent", "rst_rcvd", "stx_string", "srx_string", "gridsquare", "contest_id", "operator",
        "station_callsign", "my_gridsquare", "name", "qth", "state", "cnty", "iota", "prop_mode", "sat_name", "sat_mode",
        "arrl_sect", "check", "class", "precedence", "ve_prov", "my_state", "my_iota", "my_sota_ref", "sota_ref", "pota_ref",
        "my_pota_ref", "wwff_ref", "my_wwff_ref", "darc_dok", "region", "band_rx",
    };
}

/// <summary>Scrittura diretta in qlog.db.</summary>
public sealed class QLogDatabase
{
    /// <summary>Versioni dello schema di QLog provate (schema_versions): 24 = QLog 0.3x, 45 = QLog di dicembre 2026.</summary>
    public const int MinSchema = 24, MaxTestedSchema = 45;

    /// <summary>Colonne di contacts senza le quali non si scrive.</summary>
    public static readonly string[] RequiredColumns =
    {
        "id", "start_time", "end_time", "callsign", "freq", "band", "mode", "submode", "rst_sent", "rst_rcvd",
        "station_callsign", "operator", "my_gridsquare", "gridsquare", "srx", "stx", "srx_string", "stx_string",
        "contest_id", "dxcc", "country", "cont", "cqz", "ituz", "fields",
    };

    public string Path { get; }
    public bool AllowNewerSchema { get; init; }
    /// <summary>Cartella delle copie di sicurezza; vuota = quella di qlog.db.</summary>
    public string BackupDir { get; init; } = "";
    /// <summary>Copie di sicurezza di YA-CONTEST da tenere (le più vecchie si cancellano; mai i file di QLog).</summary>
    public int KeepBackups { get; init; } = 5;

    public int SchemaVersion { get; private set; }
    public HashSet<string> Columns { get; } = new(StringComparer.OrdinalIgnoreCase);

    public QLogDatabase(string path) { Path = path; }

    SqliteConnection Open(bool write)
    {
        if (!File.Exists(Path))
            throw new QLogException($"QLog: il database {Path} non esiste. Avvia QLog almeno una volta o scegli il file qlog.db in Impostazioni › Rete › QLog.");
        var cs = new SqliteConnectionStringBuilder
        {
            DataSource = Path, Mode = write ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadOnly,
            Pooling = false, DefaultTimeout = 10,
        }.ToString();
        var c = new SqliteConnection(cs);
        try
        {
            c.Open();
            using var cmd = c.CreateCommand();
            // QLog tiene aperto il file in WAL: si aspetta fino a 5 s se sta scrivendo; non si cambia il journal_mode
            cmd.CommandText = "PRAGMA busy_timeout = 5000; PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            // il trigger insert_contacts_autovalue di QLog usa REGEXP (QSQLITE_ENABLE_REGEXP): X REGEXP Y = regexp(Y, X)
            c.CreateFunction("regexp", (string? pattern, string? input) =>
                pattern != null && input != null && Regex.IsMatch(input, pattern, RegexOptions.None, TimeSpan.FromSeconds(1)), isDeterministic: true);
        }
        catch (QLogException) { c.Dispose(); throw; }
        catch (Exception ex) { c.Dispose(); throw new QLogException($"QLog: non riesco ad aprire {Path}: {ex.Message}", ex); }
        return c;
    }

    /// <summary>Controlla che il file sia un log di QLog con uno schema noto; altrimenti QLogException col motivo.</summary>
    public void Check()
    {
        using var c = Open(false);
        CheckSchema(c);
    }

    void CheckSchema(SqliteConnection c)
    {
        using var cmd = c.CreateCommand();
        cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name IN ('schema_versions','contacts')";
        var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try { using var rd = cmd.ExecuteReader(); while (rd.Read()) tables.Add(rd.GetString(0)); }
        catch (Exception ex) { throw new QLogException($"QLog: {Path} non è un database SQLite leggibile ({ex.Message}).", ex); }
        if (!tables.Contains("schema_versions") || !tables.Contains("contacts"))
            throw new QLogException($"QLog: {Path} non è un log di QLog (mancano le tabelle schema_versions o contacts).");
        cmd.CommandText = "SELECT MAX(version) FROM schema_versions";
        var v = cmd.ExecuteScalar();
        SchemaVersion = v is long l ? (int)l : 0;
        if (SchemaVersion < MinSchema)
            throw new QLogException($"QLog: il log ha lo schema {SchemaVersion}, troppo vecchio (minimo {MinSchema}). Apri il log con un QLog recente, che lo aggiorna, poi riprova.");
        if (SchemaVersion > MaxTestedSchema && !AllowNewerSchema)
            throw new QLogException($"QLog: il log ha lo schema {SchemaVersion}, più recente di quello provato con YA-CONTEST ({MaxTestedSchema}). " +
                                    "Per non rischiare di rovinarlo non scrivo. Usa l'invio UDP oppure, a tuo rischio, accendi «Accetta schemi più recenti».");
        Columns.Clear();
        cmd.CommandText = "PRAGMA table_info(contacts)";
        using (var rd = cmd.ExecuteReader()) while (rd.Read()) Columns.Add(rd.GetString(1));
        var missing = RequiredColumns.Where(x => !Columns.Contains(x)).ToList();
        if (missing.Count > 0)
            throw new QLogException($"QLog: nella tabella contacts mancano le colonne {string.Join(", ", missing)} (schema {SchemaVersion}). Non scrivo.");
    }

    /// <summary>Copia coerente (API di backup di SQLite, vale anche col WAL aperto da QLog).</summary>
    public string Backup()
    {
        var dir = BackupDir.Trim().Length > 0 ? BackupDir.Trim() : System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(Path))!;
        Directory.CreateDirectory(dir);
        var name = System.IO.Path.GetFileName(Path);
        var dest = System.IO.Path.Combine(dir, $"{name}.yacontest-{DateTime.Now:yyyyMMdd-HHmmss}.bak");
        try
        {
            using var src = Open(false);
            using var dst = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = dest, Pooling = false }.ToString());
            dst.Open();
            src.BackupDatabase(dst);
        }
        catch (QLogException) { throw; }
        catch (Exception ex) { throw new QLogException($"QLog: copia di sicurezza di {Path} non riuscita ({ex.Message}). Non scrivo.", ex); }
        // si tengono solo le ultime copie fatte da YA-CONTEST
        try
        {
            foreach (var old in Directory.GetFiles(dir, name + ".yacontest-*.bak").OrderByDescending(f => f, StringComparer.Ordinal).Skip(Math.Max(1, KeepBackups)))
                File.Delete(old);
        }
        catch { }
        return dest;
    }

    /// <summary>
    /// Scrive le righe in una transazione breve. Salta quelle già presenti (stesso nominativo, banda, modo e minuto
    /// d'inizio). Solo INSERT: le righe esistenti di QLog non si toccano mai.
    /// </summary>
    /// <param name="byStation">Log di un gruppo: la stessa stazione fatta nello stesso minuto da due operatori sono due QSO.</param>
    public QLogResult Insert(IEnumerable<QLogRow> rows, bool backupFirst, bool byStation = false)
    {
        var list = rows.Where(r => r.Call.Length > 0).ToList();
        using var c = Open(true);
        CheckSchema(c);
        string? bak = null;
        if (backupFirst && list.Count > 0) bak = Backup();
        int added = 0, skipped = 0;
        using var tx = c.BeginTransaction(deferred: false);   // BEGIN IMMEDIATE: un solo scrittore alla volta
        using var dup = c.CreateCommand();
        dup.Transaction = tx;
        dup.CommandText = "SELECT 1 FROM contacts WHERE callsign = $c AND lower(band) = lower($b) AND upper(mode) = upper($m) " +
                          "AND strftime('%Y-%m-%d %H:%M', start_time) = strftime('%Y-%m-%d %H:%M', $t)" + (byStation && Columns.Contains("station_callsign") ? " AND upper(station_callsign) = upper($s)" : "") + " LIMIT 1";
        foreach (var r in list)
        {
            dup.Parameters.Clear();
            dup.Parameters.AddWithValue("$c", r.Call);
            dup.Parameters.AddWithValue("$b", r.Columns.GetValueOrDefault("band") ?? "");
            dup.Parameters.AddWithValue("$m", r.Columns.GetValueOrDefault("mode") ?? "");
            dup.Parameters.AddWithValue("$t", r.Columns.GetValueOrDefault("start_time") ?? "");
            if (byStation) dup.Parameters.AddWithValue("$s", r.Columns.GetValueOrDefault("station_callsign") ?? "");
            if (dup.ExecuteScalar() != null) { skipped++; continue; }
            var cols = r.Columns.Where(kv => kv.Value != null && Columns.Contains(kv.Key) && !kv.Key.Equals("id", StringComparison.OrdinalIgnoreCase)).ToList();
            var extra = new SortedDictionary<string, string>(r.Extra, StringComparer.Ordinal);
            foreach (var kv in r.Columns.Where(kv => kv.Value != null && !Columns.Contains(kv.Key))) extra[kv.Key.ToLowerInvariant()] = Convert.ToString(kv.Value, CultureInfo.InvariantCulture) ?? "";
            using var ins = c.CreateCommand();
            ins.Transaction = tx;
            var names = new List<string>(); var pars = new List<string>();
            for (int i = 0; i < cols.Count; i++)
            {
                names.Add("\"" + cols[i].Key.ToLowerInvariant() + "\""); pars.Add("$p" + i);
                ins.Parameters.AddWithValue("$p" + i, cols[i].Value);
            }
            if (extra.Count > 0)
            {
                names.Add("\"fields\""); pars.Add("$fields");
                ins.Parameters.AddWithValue("$fields", JsonSerializer.Serialize(extra));
            }
            ins.CommandText = $"INSERT INTO contacts ({string.Join(",", names)}) VALUES ({string.Join(",", pars)})";
            ins.ExecuteNonQuery();
            added++;
        }
        tx.Commit();
        return new QLogResult(added, skipped, bak);
    }
}

/// <summary>
/// Invio a QLog per la sessione di YA-CONTEST: tiene il conto della copia di sicurezza (una sola per sessione)
/// e sceglie tra scrittura diretta e UDP.
/// </summary>
public sealed class QLogSender : IDisposable
{
    readonly QLogSettings _s;
    readonly object _lock = new();
    bool _backupDone;
    Net.QsoRouter? _udp;

    public QLogSender(QLogSettings s)
    {
        _s = s;
        if (s.Method == "udp") _udp = new Net.QsoRouter(new[] { UdpRoute(s) });
    }

    public bool Direct => _s.Method != "udp";
    public string DbPath => QLogPaths.Resolve(_s);

    public static Net.QsoRoute UdpRoute(QLogSettings s) => new() { Name = "QLog", Enabled = true, Format = "wsjtx", Target = s.UdpTarget.Trim().Length > 0 ? s.UdpTarget.Trim() : "127.0.0.1:2237" };

    QLogDatabase Db() => new(DbPath) { AllowNewerSchema = _s.AllowNewerSchema };

    /// <summary>Invia i QSO (UDP: tutti, QLog scarta da sé i doppioni; SQLite: salta quelli già presenti).</summary>
    public QLogResult Send(IReadOnlyList<Qso> qsos, StationInfo me, AdifOptions o, Func<string, QLogDxcc?>? dxcc, int myDxcc) => Send(qsos, _ => (me, myDxcc), o, dxcc, false);

    /// <param name="meOf">La stazione di chi ha fatto il QSO e il suo paese (in un gruppo cambia da un QSO all'altro).</param>
    public QLogResult Send(IReadOnlyList<Qso> qsos, Func<Qso, (StationInfo Me, int Dxcc)> meOf, AdifOptions o, Func<string, QLogDxcc?>? dxcc, bool group)
    {
        if (PracticeLog.Active) return new QLogResult(0, 0, null);
        var list = qsos.Where(q => !q.IsDupe && q.Call.Trim().Length > 0).ToList();
        if (_udp != null)
        {
            foreach (var q in list) _udp.Logged(q, meOf(q).Me, o.ContestId, o, group);
            return new QLogResult(list.Count, 0, null);
        }
        lock (_lock)
        {
            var r = Db().Insert(list.Select(q => { var (me, mine) = meOf(q); return QLogRow.FromQso(q, me, o, dxcc, mine); }), _s.Backup && !_backupDone, group);
            if (r.BackupPath != null) _backupDone = true;
            return r;
        }
    }

    /// <summary>Prova del collegamento per il pulsante «Prova» delle impostazioni.</summary>
    public static string Test(QLogSettings s)
    {
        if (s.Method == "udp")
            return Net.QsoRouter.ParseTargets(UdpRoute(s).Target, 2237) is { Count: > 0 } eps
                ? $"UDP verso {string.Join(", ", eps)}: QLog deve avere attivo l'ascolto WSJT-X su quella porta."
                : "Indirizzo UDP non valido.";
        var db = new QLogDatabase(QLogPaths.Resolve(s)) { AllowNewerSchema = s.AllowNewerSchema };
        db.Check();
        return $"Log di QLog trovato: {db.Path} (schema {db.SchemaVersion}).";
    }

    public void Dispose() => _udp?.Dispose();
}
