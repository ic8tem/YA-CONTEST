using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

/// <summary>Invio dei QSO a QLog: database con lo schema vero di QLog (migrazioni 001..045) e messaggio UDP.</summary>
public sealed class QLogExportTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "yac-qlog-" + Guid.NewGuid().ToString("N"));
    string Db => Path.Combine(_dir, "qlog.db");

    public QLogExportTests() { Directory.CreateDirectory(_dir); }
    public void Dispose() { SqliteConnection.ClearAllPools(); try { Directory.Delete(_dir, true); } catch { } }

    static readonly StationInfo Me = new() { Call = "IC8TEM", Locator = "JN70DS", CqZone = 15, ItuZone = 28, Country = "Italy", PowerW = 100 };
    static readonly AdifOptions Opt = new() { ContestId = "CQ-WW-CW", ProgramVersion = "0.4.1" };

    static Qso Q(string call = "DL1ABC", int minute = 0, string band = "20", double khz = 14025, Mode mode = Mode.CW) => new()
    {
        Call = call, Band = band, FreqKHz = khz, Mode = mode, TimeUtc = new DateTime(2026, 11, 28, 10, minute, 17, DateTimeKind.Utc),
        SentRst = "599", RcvdRst = "599", SentExch = "599 15", RcvdExch = new[] { "599", "14" }, Operator = "ic8tem", Comment = "città",
    };

    static QLogDxcc? Dx(string call) => call.StartsWith("DL") ? new QLogDxcc(230, "Fed. Rep. of Germany", "EU", 14, 28) : null;

    /// <summary>Crea qlog.db con lo schema di QLog (come lo lascia QLog: WAL e trigger con REGEXP).</summary>
    void CreateQLogDb(int? version = null, string? dropColumn = null)
    {
        var sql = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "qlog_schema_v45.sql"));
        using var c = new SqliteConnection($"Data Source={Db};Pooling=False");
        c.Open();
        c.CreateFunction("regexp", (string p, string s) => System.Text.RegularExpressions.Regex.IsMatch(s, p));
        using var cmd = c.CreateCommand();
        cmd.CommandText = "PRAGMA journal_mode = WAL"; cmd.ExecuteNonQuery();
        foreach (var line in sql)
        {
            if (line.StartsWith("--") || line.Trim().Length == 0) continue;
            cmd.CommandText = line; cmd.ExecuteNonQuery();
        }
        if (version != null) { cmd.CommandText = $"INSERT INTO schema_versions(version, updated) VALUES ({version}, datetime('now'))"; cmd.ExecuteNonQuery(); }
        if (dropColumn != null) { cmd.CommandText = $"ALTER TABLE contacts DROP COLUMN {dropColumn}"; cmd.ExecuteNonQuery(); }
    }

    List<Dictionary<string, object?>> Rows(string sql = "SELECT * FROM contacts ORDER BY id")
    {
        using var c = new SqliteConnection($"Data Source={Db};Mode=ReadOnly;Pooling=False");
        c.Open();
        using var cmd = c.CreateCommand(); cmd.CommandText = sql;
        using var r = cmd.ExecuteReader();
        var l = new List<Dictionary<string, object?>>();
        while (r.Read())
        {
            var d = new Dictionary<string, object?>();
            for (int i = 0; i < r.FieldCount; i++) d[r.GetName(i)] = r.IsDBNull(i) ? null : r.GetValue(i);
            l.Add(d);
        }
        return l;
    }

    [Fact]
    public void Scrittura_diretta_colonne_e_valori()
    {
        CreateQLogDb();
        var db = new QLogDatabase(Db);
        db.Check();
        Assert.Equal(45, db.SchemaVersion);
        var res = db.Insert(new[] { QLogRow.FromQso(Q(), Me, Opt, Dx, myDxcc: 248) }, backupFirst: false);
        Assert.Equal((1, 0), (res.Added, res.Skipped));

        var row = Assert.Single(Rows());
        Assert.Equal("DL1ABC", row["callsign"]);
        Assert.Equal("2026-11-28T10:00:17.000Z", row["start_time"]);
        Assert.Equal(14.025, (double)row["freq"]!, 6);
        Assert.Equal("20m", row["band"]);
        Assert.Equal("CW", row["mode"]);
        Assert.Equal("599", row["rst_sent"]);
        Assert.Equal("599", row["rst_rcvd"]);
        Assert.Equal(14L, row["srx"]);
        Assert.Equal("14", row["srx_string"]);
        Assert.Equal("599 15", row["stx_string"]);
        Assert.Equal("CQ-WW-CW", row["contest_id"]);
        Assert.Equal("IC8TEM", row["station_callsign"]);
        Assert.Equal("IC8TEM", row["operator"]);
        Assert.Equal("JN70DS", row["my_gridsquare"]);
        Assert.Equal(230L, row["dxcc"]);
        Assert.Equal("Fed. Rep. of Germany", row["country"]);
        Assert.Equal("EU", row["cont"]);
        Assert.Equal(14L, row["cqz"]);
        Assert.Equal(28L, row["ituz"]);
        Assert.Equal("DL1", row["pfx"]);
        Assert.Equal(248L, row["my_dxcc"]);
        Assert.Equal(15L, row["my_cq_zone"]);
        Assert.Equal("città", row["comment_intl"]);
        Assert.Equal("citta", row["comment"]);
        Assert.Equal("N", row["qsl_sent"]);          // valori di serie di QLog
        Assert.Equal("N", row["lotw_qsl_rcvd"]);
        // campi ADIF senza colonna nel JSON "fields", con chiave minuscola come li mette QLog
        var f = JsonDocument.Parse((string)row["fields"]!).RootElement;
        Assert.Equal("599|14", f.GetProperty("app_yacontest_rcvd").GetString());
        // il trigger di QLog (con REGEXP) ha riempito contacts_autovalue
        var av = Assert.Single(Rows("SELECT * FROM contacts_autovalue"));
        Assert.Equal("DL1ABC", av["base_callsign"]);
        Assert.Equal(row["id"], av["contactid"]);
    }

    [Fact]
    public void Doppioni_saltati_e_righe_di_QLog_intatte()
    {
        CreateQLogDb();
        using (var c = new SqliteConnection($"Data Source={Db};Pooling=False"))
        {
            c.Open();
            using var cmd = c.CreateCommand();
            // QSO già in QLog (scritto da QLog, con ora senza millisecondi): stesso minuto, banda e modo di Q()
            c.CreateFunction("regexp", (string p, string s) => System.Text.RegularExpressions.Regex.IsMatch(s, p));
            cmd.CommandText = "INSERT INTO contacts(callsign,start_time,freq,band,mode,notes) VALUES ('DL1ABC','2026-11-28 10:00:59',14.0251,'20m','CW','nota di QLog')";
            cmd.ExecuteNonQuery();
        }
        var db = new QLogDatabase(Db);
        var rows = new[] { Q(), Q(minute: 1), Q(band: "40", khz: 7025), Q(call: "OK1MLG"), Q(minute: 1) }
            .Select(q => QLogRow.FromQso(q, Me, Opt, Dx)).ToList();
        var r = db.Insert(rows, backupFirst: false);
        Assert.Equal(3, r.Added);     // minuto 1, 40 m, OK1MLG
        Assert.Equal(2, r.Skipped);   // quello già in QLog e il secondo del minuto 1
        var all = Rows();
        Assert.Equal(4, all.Count);
        Assert.Equal("nota di QLog", all[0]["notes"]);   // la riga di QLog non è stata toccata
        Assert.Equal("2026-11-28 10:00:59", all[0]["start_time"]);
        // un secondo invio dell'intero log non aggiunge niente
        Assert.Equal((0, 5), (db.Insert(rows, false).Added, db.Insert(rows, false).Skipped));
    }

    [Fact]
    public void Copia_di_sicurezza_una_sola_volta_per_sessione()
    {
        CreateQLogDb();
        var s = new QLogSettings { Enabled = true, Method = "sqlite", DbPath = Db, Backup = true };
        using var sender = new QLogSender(s);
        var r1 = sender.Send(new[] { Q() }, Me, Opt, Dx, 248);
        Assert.NotNull(r1.BackupPath);
        Assert.True(File.Exists(r1.BackupPath));
        // la copia è un database valido, fatto prima della scrittura
        using (var c = new SqliteConnection($"Data Source={r1.BackupPath};Mode=ReadOnly;Pooling=False"))
        {
            c.Open(); using var cmd = c.CreateCommand(); cmd.CommandText = "SELECT COUNT(*) FROM contacts";
            Assert.Equal(0L, cmd.ExecuteScalar());
        }
        var r2 = sender.Send(new[] { Q(minute: 5) }, Me, Opt, Dx, 248);
        Assert.Null(r2.BackupPath);
        Assert.Equal(1, r2.Added);
        Assert.Single(Directory.GetFiles(_dir, "qlog.db.yacontest-*.bak"));
        // i QSO doppi del contest non si mandano
        var dupe = Q(minute: 9); dupe.IsDupe = true;
        Assert.Equal(0, sender.Send(new[] { dupe }, Me, Opt, Dx, 0).Added);
    }

    [Fact]
    public void Scrive_anche_con_QLog_aperto_in_WAL()
    {
        CreateQLogDb();
        // QLog tiene una connessione aperta con una lettura in corso
        using var qlog = new SqliteConnection($"Data Source={Db};Pooling=False");
        qlog.Open();
        using var tx = qlog.BeginTransaction(deferred: true);
        using (var cmd = qlog.CreateCommand()) { cmd.Transaction = tx; cmd.CommandText = "SELECT COUNT(*) FROM contacts"; Assert.Equal(0L, cmd.ExecuteScalar()); }
        var r = new QLogDatabase(Db).Insert(new[] { QLogRow.FromQso(Q(), Me, Opt, Dx) }, false);
        Assert.Equal(1, r.Added);
        tx.Commit();
        using (var cmd = qlog.CreateCommand()) { cmd.CommandText = "SELECT COUNT(*) FROM contacts"; Assert.Equal(1L, cmd.ExecuteScalar()); }
    }

    [Fact]
    public void Schema_sconosciuto_rifiutato()
    {
        // più recente di quello provato
        CreateQLogDb(version: 46);
        var ex = Assert.Throws<QLogException>(() => new QLogDatabase(Db).Check());
        Assert.Contains("schema 46", ex.Message);
        Assert.Throws<QLogException>(() => new QLogDatabase(Db).Insert(new[] { QLogRow.FromQso(Q(), Me, Opt) }, false));
        Assert.Empty(Rows());
        new QLogDatabase(Db) { AllowNewerSchema = true }.Check();   // scelta esplicita dell'utente
        SqliteConnection.ClearAllPools(); File.Delete(Db); File.Delete(Db + "-wal"); File.Delete(Db + "-shm");

        // colonna necessaria assente
        CreateQLogDb(dropColumn: "srx_string");
        ex = Assert.Throws<QLogException>(() => new QLogDatabase(Db).Check());
        Assert.Contains("srx_string", ex.Message);
        SqliteConnection.ClearAllPools(); File.Delete(Db); File.Delete(Db + "-wal"); File.Delete(Db + "-shm");

        // non è un log di QLog
        using (var c = new SqliteConnection($"Data Source={Db};Pooling=False")) { c.Open(); using var cmd = c.CreateCommand(); cmd.CommandText = "CREATE TABLE contacts(id INTEGER)"; cmd.ExecuteNonQuery(); }
        ex = Assert.Throws<QLogException>(() => new QLogDatabase(Db).Check());
        Assert.Contains("non è un log di QLog", ex.Message);

        // file assente: niente database nuovo creato per sbaglio
        var missing = Path.Combine(_dir, "nessuno", "qlog.db");
        ex = Assert.Throws<QLogException>(() => new QLogDatabase(missing).Check());
        Assert.Contains("non esiste", ex.Message);
        Assert.False(File.Exists(missing));
    }

    [Fact]
    public void Percorsi_di_serie()
    {
        var c = QLogPaths.Candidates();
        Assert.NotEmpty(c);
        Assert.All(c, p => Assert.EndsWith(Path.Combine("hamradio", "QLog", "qlog.db"), p));
        Assert.Equal("/x/qlog.db", QLogPaths.Resolve(new QLogSettings { DbPath = " /x/qlog.db " }));
    }

    [Fact]
    public async Task UDP_messaggio_Logged_ADIF_per_QLog()
    {
        using var qlog = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var port = ((IPEndPoint)qlog.Client.LocalEndPoint!).Port;
        using var sender = new QLogSender(new QLogSettings { Enabled = true, Method = "udp", UdpTarget = $"127.0.0.1:{port}" });
        Assert.False(sender.Direct);
        var r = sender.Send(new[] { Q() }, Me, Opt, Dx, 0);
        Assert.Equal(1, r.Added);
        var b = (await qlog.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(3))).Buffer;
        // intestazione letta da QLog (WsjtxUDPReceiver): magic, schema, tipo 12 = LogADIF
        Assert.Equal(0xadbccbdaU, BinaryPrimitives.ReadUInt32BigEndian(b));
        Assert.Equal(12U, BinaryPrimitives.ReadUInt32BigEndian(b.AsSpan(8)));
        // poi id e testo ADIF come QByteArray (lunghezza a 32 bit + byte UTF-8)
        int idLen = BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(12));
        Assert.Equal(QsoRouter.ClientId, Encoding.UTF8.GetString(b, 16, idLen));
        int p = 16 + idLen, adifLen = BinaryPrimitives.ReadInt32BigEndian(b.AsSpan(p));
        var adif = Encoding.UTF8.GetString(b, p + 4, adifLen);
        Assert.Equal(b.Length, p + 4 + adifLen);
        Assert.Contains("<CALL:6>DL1ABC", adif);
        Assert.Contains("<CONTEST_ID:8>CQ-WW-CW", adif);
        Assert.Contains("<EOR>", adif);
        var m = Assert.IsType<WsjtxLoggedAdif>(WsjtxCodec.Decode(b));
        Assert.Equal(adif, m.Adif);
    }
}
