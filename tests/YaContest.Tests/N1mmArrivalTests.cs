// YA-CONTEST — GPL-3.0-or-later
// «Arrivo da un altro programma»: archivi di N1MM finti, creati qui; quelli veri non si leggono mai.
using Microsoft.Data.Sqlite;
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

public sealed class N1mmArrivalTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-arrivo-" + Guid.NewGuid().ToString("N"));
    string Db => Path.Combine(_dir, "n1mm", "ham.s3db");
    string Temp => Path.Combine(_dir, "temp");
    string Logs => Path.Combine(_dir, "log");

    public N1mmArrivalTests() { foreach (var d in new[] { "n1mm", "temp", "log" }) Directory.CreateDirectory(Path.Combine(_dir, d)); }
    public void Dispose() { try { Directory.Delete(_dir, true); } catch (IOException) { } }

    static ContestDefinition Def(string id) => id == ContestDefinition.StationLogId ? ContestDefinition.FromJson(File.ReadAllText(Path.Combine(SimWorld.Instance.Root, "data", "contests", id + ".json"))) : SimWorld.Instance.Defs.First(d => d.Def.Id == id).Def;
    static List<ContestDefinition> Defs => SimWorld.Instance.Defs.Select(d => d.Def).ToList();
    static StationInfo General => new() { Call = "IK8XYZ", Name = "Mario", Email = "prova@example.org", CqZone = 15, ItuZone = 28, PowerW = 100 };

    const string Tables = @"CREATE TABLE DXLOG (TS DATETIME, Call TEXT, Freq DOUBLE, Mode TEXT, ContestName TEXT, SNT TEXT, RCV TEXT, NR INTEGER, Sect TEXT, ZN INTEGER, SentNr INTEGER, Points INTEGER, Band FLOAT,
            Exchange1 TEXT, ContestNR INTEGER, GridSquare TEXT, Name TEXT, QTH TEXT, StationPrefix TEXT, Operator TEXT, IsMultiplier1 INTEGER, IsMultiplier2 INTEGER, IsMultiplier3 INTEGER, CLAIMEDQSO INTEGER, Comment TEXT);
        CREATE TABLE ContestInstance (ContestNR INTEGER, ContestName TEXT, StartDate DATETIME, SentExchange TEXT, ClaimedScore INTEGER, OperatorCategory TEXT, BandCategory TEXT, PowerCategory TEXT, ModeCategory TEXT, OverlayCategory TEXT);
        CREATE TABLE Station (Call TEXT, Name TEXT, GridSquare TEXT, CQZone INTEGER, IARUZone INTEGER);
        INSERT INTO Station VALUES ('IK8XYZ', 'Mario', 'JN70CN', 15, 28);";

    static string Contest(int nr, string name, string sent, long claimed = 0) =>
        $"INSERT INTO ContestInstance VALUES ({nr}, '{name}', '2025-11-29 00:00:00', '{sent}', {claimed}, 'SINGLE-OP', 'ALL', 'LOW', 'CW', 'N/A');";

    static string Row(int contest, string name, string time, string call, double khz, string mode = "CW", int nr = 0, string sect = "", int zone = 0, int sentNr = 0, int points = 0, string ex = "", string grid = "", string who = "", string qth = "", int m1 = 0, int m2 = 0, int claimed = 1) =>
        FormattableString.Invariant($"INSERT INTO DXLOG VALUES ('{time}', '{call}', {khz}, '{mode}', '{name}', '{(mode == "CW" ? "599" : "59")}', '{(mode == "CW" ? "599" : "59")}', {nr}, '{sect}', {zone}, {sentNr}, {points}, 0, '{ex}', {contest}, '{grid}', '{who}', '{qth}', 'IK8XYZ', 'IK8XYZ', {m1}, {m2}, 0, {claimed}, '');");

    SqliteConnection Write(params string[] sql)
    {
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = Db, Pooling = false }.ToString()); c.Open();
        foreach (var s in sql) Exec(c, s);
        return c;
    }
    static void Exec(SqliteConnection c, string sql) { using var cmd = c.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }

    void CqWw(params string[] more) => Write(new[]
    {
        Tables, Contest(1, "CQWWCW", "15", 16),
        Row(1, "CQWWCW", "2025-11-29 00:01:00", "DL1ABC", 14025.5, zone: 14, points: 1, m1: 1, m2: 1),
        Row(1, "CQWWCW", "2025-11-29 00:02:00", "K1ABC", 14030, zone: 5, points: 3, m1: 1, m2: 1),
    }.Concat(more).ToArray()).Dispose();

    N1mmLogPlan Plan(N1mmArchive a, int nr, string id, CancellationToken ct = default) =>
        N1mmLogPlan.Prepare(a.Contests.First(c => c.ContestNr == nr), a.Read(nr, ct), Def(id), a.Station, General, SimWorld.Instance.Cty, SimWorld.Instance.Lists.IsValid, ct);

    // ------------------------------------------------------------------ archivio
    [Fact]
    public void L_archivio_di_N1MM_resta_com_era_e_la_copia_si_toglie()
    {
        CqWw();
        var bytes = File.ReadAllBytes(Db); var when = File.GetLastWriteTimeUtc(Db);
        using (var a = N1mmArchive.Open(Db, default, Temp))
        {
            Assert.Single(Directory.GetDirectories(Temp));
            Assert.Equal(2, a.Read(1).Count);
            Assert.Equal(("IK8XYZ", "JN70CN", 15, 28), (a.Station.Call, a.Station.Locator, a.Station.CqZone, a.Station.ItuZone));
        }
        Assert.Empty(Directory.GetFileSystemEntries(Temp));
        Assert.Equal(new[] { Db }, Directory.GetFiles(Path.GetDirectoryName(Db)!));
        Assert.Equal(bytes, File.ReadAllBytes(Db)); Assert.Equal(when, File.GetLastWriteTimeUtc(Db));
    }

    [Fact]
    public void Con_N1MM_acceso_si_vedono_anche_i_QSO_non_ancora_riversati()
    {
        using var writer = Write("PRAGMA journal_mode=WAL;", Tables, Contest(1, "CQWWCW", "15"), Row(1, "CQWWCW", "2025-11-29 00:01:00", "DL1ABC", 14025, zone: 14));
        var folder = Path.GetDirectoryName(Db)!; var names = Directory.GetFiles(folder).OrderBy(x => x).ToList();
        Assert.Contains(Db + "-wal", names);
        using (var a = N1mmArchive.Open(Db, default, Temp)) Assert.Equal(1, Assert.Single(a.Contests).QsoCount);
        Assert.Equal(names, Directory.GetFiles(folder).OrderBy(x => x));
        Exec(writer, Row(1, "CQWWCW", "2025-11-29 00:02:00", "K1ABC", 14025, zone: 5));   // N1MM continua a scrivere
        using (var a = N1mmArchive.Open(Db, default, Temp)) Assert.Equal(2, Assert.Single(a.Contests).QsoCount);
    }

    [Fact]
    public void Un_file_che_non_e_un_archivio_si_rifiuta_senza_lasciare_copie()
    {
        File.WriteAllText(Db, new string('x', 5000));
        Assert.Throws<InvalidDataException>(() => N1mmArchive.Open(Db, default, Temp));
        File.Delete(Db); Write("CREATE TABLE Altro (A TEXT);").Dispose();
        Assert.Throws<InvalidDataException>(() => N1mmArchive.Open(Db, default, Temp));
        using var stop = new CancellationTokenSource(); stop.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => N1mmArchive.Open(Db, stop.Token, Temp));
        Assert.Empty(Directory.GetFileSystemEntries(Temp));
    }

    [Fact]
    public void Elenco_con_date_e_numero_di_QSO_senza_i_cancellati()
    {
        CqWw(Contest(-1, "DELETEDQS", ""), Row(-1, "DELETEDQS", "2025-11-29 00:03:00", "F5AAA", 14030),
            Contest(2, "CQWPXCW", "001"),                                                        // mai cominciato
            Row(3, "FOOBAR", "2026-02-01 10:00:00", "F5AAA", 7010), Row(3, "FOOBAR", "boh", "F5BBB", 7010));   // solo nei QSO
        using var a = N1mmArchive.Open(Db, default, Temp);
        Assert.Equal(new[] { 3, 1 }, a.Contests.Select(c => c.ContestNr));
        var ww = a.Contests[1];
        Assert.Equal(2, ww.QsoCount); Assert.Equal(new DateTime(2025, 11, 29, 0, 1, 0, DateTimeKind.Utc), ww.FirstUtc); Assert.Equal(16, ww.Claimed); Assert.Equal("SINGLE-OP ALL LOW CW", ww.Category);
        Assert.Equal(("FOOBAR", 2), (a.Contests[0].ContestName, a.Contests[0].QsoCount)); Assert.Equal(new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc), a.Contests[0].LastUtc);
        Assert.Equal(1, a.DeletedQsos);
    }

    [Theory]
    [InlineData("CQWWCW", "", "CQWWCW")]
    [InlineData("IARU", "", "IARUHF")]
    [InlineData("VHFREG1", "", "IARUR1VHF")]
    [InlineData("WWCW_X", "CQ-WW-CW", "CQWWCW")]     // dal nome Cabrillo
    [InlineData("TADX", "TA-WW-DX", null)]           // tre contest con quel nome: sceglie l'operatore
    [InlineData("FOOBAR", "", null)]
    [InlineData("", "", null)]
    public void Contest_corrispondente(string name, string cabrillo, string? id) =>
        Assert.Equal(id, N1mmContestNames.Match(new(1, name, "", "", 1) { Cabrillo = cabrillo }, Defs)?.Id);

    // ------------------------------------------------------------------ QSO
    [Fact]
    public void Riepilogo_con_le_righe_lasciate_fuori_e_il_motivo()
    {
        CqWw(Row(1, "CQWWCW", "2025-11-29 00:03:00", "", 14030, zone: 14), Row(1, "CQWWCW", "boh", "F5AAA", 14030, zone: 14), Row(1, "CQWWCW", "2025-11-29 00:04:00", "F5AAA", 99999, zone: 14),
            Row(1, "CQWWCW", "2025-11-29 00:05:00", "F5BBB", 14200, mode: "USB", zone: 14), Row(1, "CQWWCW", "2025-11-29 00:06:00", "F5CCC", 14030, claimed: 0));
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, "CQWWCW");
        Assert.Equal(new[] { "DL1ABC", "K1ABC", "F5BBB", "F5CCC" }, p.Qsos.Select(q => q.Call));
        Assert.Equal(3, p.SkippedCount); Assert.Equal(3, p.Skipped.Count);
        Assert.Equal(1, p.OutOfContest); Assert.Equal(1, p.Incomplete);
        Assert.True(p.Qsos[3].XQso); Assert.False(p.Qsos[0].XQso);
        Assert.Equal(new[] { "599", "14" }, p.Qsos[0].RcvdExch); Assert.Equal("599 15", p.Qsos[0].SentExch);
        Assert.Equal(4L * 4, p.Counted);   // (1 + 3) punti × 4 moltiplicatori segnati da N1MM
        Assert.True(p.Score.Score > 0);
        var text = string.Join("\n", p.Summary().Select(x => x.Text));
        Assert.Contains("Entrano 4 QSO", text); Assert.Contains("senza nominativo", text); Assert.Contains("data non leggibile", text); Assert.Contains("16 salvato in N1MM", text); Assert.Contains("X-QSO", text);
    }

    [Fact]
    public void QTC_del_WAE_restano_fuori_e_lo_si_dice()
    {
        Write(Tables, Contest(1, "WAECW", "001"), Row(1, "WAECW", "2025-08-09 00:01:00", "K1ABC", 14025, nr: 12, sentNr: 7, ex: "QSO"), Row(1, "WAECW", "2025-08-09 00:02:00", "K1ABC", 14025, ex: "RQTC")).Dispose();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, "WAECW"); var q = Assert.Single(p.Qsos);
        Assert.Equal(new[] { "599", "12" }, q.RcvdExch); Assert.Equal("599 007", q.SentExch); Assert.Equal("", q.Comment);
        Assert.StartsWith("QTC", Assert.Single(p.Skipped).Reason);
    }

    [Fact]
    public void Scambi_di_contest_diversi_nei_campi_giusti()
    {
        Write(Tables, Contest(1, "IARU", "28"), Row(1, "IARU", "2025-07-12 12:01:00", "DA0HQ", 14025, sect: "DARC", zone: 28), Row(1, "IARU", "2025-07-12 12:02:00", "K1ABC", 14025, ex: "8", zone: 8),
            Contest(2, "VHFREG1", "001 JN70CN"), Row(2, "VHFREG1", "2025-09-06 14:01:00", "IK0ABC", 144300, mode: "USB", nr: 5, sentNr: 7, grid: "JN61FV"),
            Contest(3, "IOTA", "# EU031"), Row(3, "IOTA", "2025-07-26 12:01:00", "G3ABC", 14025, nr: 9, sentNr: 3, sect: "EU005")).Dispose();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var hf = Plan(a, 1, "IARUHF");
        Assert.Equal(new[] { "599", "DARC" }, hf.Qsos[0].RcvdExch); Assert.Equal(new[] { "599", "8" }, hf.Qsos[1].RcvdExch); Assert.Equal("599 28", hf.Qsos[0].SentExch);
        var vhf = Plan(a, 2, "IARUR1VHF"); var q = Assert.Single(vhf.Qsos);
        Assert.Equal("2", q.Band); Assert.Equal(new[] { "59", "5", "JN61FV" }, q.RcvdExch); Assert.Equal("59 007 JN70CN", q.SentExch); Assert.Equal("JN70CN", vhf.Me.Locator); Assert.True(vhf.Score.Score > 0);
        var iota = Plan(a, 3, "IOTA"); q = Assert.Single(iota.Qsos);
        Assert.Equal(new[] { "599", "9", "EU-005" }, q.RcvdExch); Assert.Equal("599 003 EU-031", q.SentExch); Assert.Equal("EU-031", iota.Me.IotaRef);
    }

    [Fact]
    public void Senza_contest_corrispondente_diventa_log_di_stazione()
    {
        Write(Tables, Contest(1, "FOOBAR", "001"), Row(1, "FOOBAR", "2025-03-01 12:01:00", "G3ABC", 7025, nr: 9, sentNr: 3, grid: "IO91", who: "John", qth: "London")).Dispose();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, ContestDefinition.StationLogId); var q = Assert.Single(p.Qsos);
        Assert.Equal(new[] { "599", "JOHN", "LONDON", "IO91" }, q.RcvdExch); Assert.Equal("599", q.SentExch);
        Assert.Contains("FOOBAR", q.Comment); Assert.Contains("inviato 599 003", q.Comment); Assert.Contains("ricevuto 9", q.Comment);
    }

    [Fact]
    public void Potenza_mandata_e_nominativo_di_un_altra_stazione()
    {
        Write(Tables, Contest(1, "ARRLDXCW", "KW"), Row(1, "ARRLDXCW", "2025-02-15 00:01:00", "K1ABC", 7025, sect: "MA").Replace("'IK8XYZ', 'IK8XYZ'", "'II8XX', 'IK8XYZ'")).Dispose();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, "ARRLDXCW");
        Assert.Equal(("II8XX", 1000.0, ""), (p.Me.Call, p.Me.PowerW, p.Me.Email));   // i dati personali non passano a un altro nominativo
        Assert.Equal(new[] { "599", "MA" }, p.Qsos[0].RcvdExch); Assert.Equal("599 KW", p.Qsos[0].SentExch); Assert.Equal("II8XX", p.Qsos[0].Station);
    }

    // ------------------------------------------------------------------ file
    [Fact]
    public void Un_log_nuovo_per_contest_mai_sopra_uno_che_c_e()
    {
        CqWw();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, "CQWWCW");
        var mine = Path.Combine(Logs, LogNames.NewLog("CQWWCW", "IK8XYZ", p.Me.Locator, p.Qsos[0].TimeUtc)); File.WriteAllText(mine, "mio");
        using var b = new ImportBatch();
        b.AddLog(p, SimWorld.Instance.Cty, Logs);
        Assert.Equal(new[] { mine }, Directory.GetFiles(Logs, "*.yalog"));   // prima della fine non si vede niente
        var f = Assert.Single(b.Commit());
        Assert.NotEqual(mine, f); Assert.Equal("mio", File.ReadAllText(mine)); Assert.Equal(2, Directory.GetFiles(Logs).Length);
        var h = ContestSession.ReadHeader(f);
        Assert.Equal(("CQWWCW", "IK8XYZ", "SINGLE-OP ALL LOW CW"), (h?.Contest, h?.Header.Call, h?.Header.Category));
        var s = new ContestSession(Def("CQWWCW"), General, SimWorld.Instance.Cty, f);
        Assert.Equal(new[] { "DL1ABC", "K1ABC" }, s.Log.Select(q => q.Call)); Assert.Equal(p.Score.Score, s.Score.Score);
        Assert.Equal(p.Qsos[^1].TimeUtc, File.GetLastWriteTimeUtc(f));
    }

    [Fact]
    public void Annullando_o_con_un_errore_non_resta_niente()
    {
        CqWw();
        using var a = N1mmArchive.Open(Db, default, Temp);
        var p = Plan(a, 1, "CQWWCW");
        using (var b = new ImportBatch()) b.AddLog(p, null, Logs);   // mai arrivati a Commit
        Assert.Empty(Directory.GetFileSystemEntries(Logs));
        using var stop = new CancellationTokenSource(); stop.Cancel();
        Assert.ThrowsAny<OperationCanceledException>(() => a.Read(1, stop.Token));
        Assert.ThrowsAny<OperationCanceledException>(() => Plan2(stop.Token));
        using (var b = new ImportBatch()) Assert.ThrowsAny<OperationCanceledException>(() => b.AddLog(p, null, Logs, stop.Token));
        Assert.Empty(Directory.GetFileSystemEntries(Logs));
        // il secondo file non può prendere il suo nome: torna indietro anche il primo
        var data = Path.Combine(_dir, "dati"); Directory.CreateDirectory(Path.Combine(data, CallHistoryFiles.NameFor("")));
        var src = Path.Combine(_dir, "ch.txt"); File.WriteAllText(src, "DL1ABC,Hans");
        using (var b = new ImportBatch()) { b.AddLog(p, null, Logs); b.AddHistory(src, "", data); Assert.ThrowsAny<Exception>(() => b.Commit()); }
        Assert.Empty(Directory.GetFileSystemEntries(Logs)); Assert.Empty(Directory.GetFiles(data));

        void Plan2(CancellationToken ct) => N1mmLogPlan.Prepare(a.Contests[0], a.Read(1), Def("CQWWCW"), a.Station, General, null, null, ct);
    }

    [Fact]
    public void La_call_history_di_prima_resta_da_parte()
    {
        var data = Path.Combine(_dir, "dati"); Directory.CreateDirectory(data);
        var src = Path.Combine(_dir, "ch.txt"); File.WriteAllText(src, "nuova"); var to = Path.Combine(data, "CQWWCW_history.txt"); File.WriteAllText(to, "vecchia");
        using (var b = new ImportBatch()) { b.AddHistory(src, "CQWWCW", data); Assert.Equal(new[] { to }, b.Commit()); }
        Assert.Equal("nuova", File.ReadAllText(to)); Assert.Equal("vecchia", File.ReadAllText(to + ".prima"));
        Assert.Single(Directory.GetFiles(data, "*.txt"));
    }

    // ------------------------------------------------------------------ macro e call history
    [Fact]
    public void Macro_con_comandi_sconosciuti_elencate_e_lasciate_fuori()
    {
        var p = MacroImportPlan.Parse("C:/x/CW_prova.mc", new[] { "# RUN", "F1 Cq,cq test {MYCALL} {MYCALL}{END}", "F2 Exch,{SENTRSTCUT} # {EXCH}", "F3 Tu,tu {CALLHISTORY} {LOGTHENPOP}", "F4 Vai,{F1}{CTRLF1}", "# S&P", "F1 Qrl,qrl?", "F2 Exch,{SENTRSTCUT} # {EXCH}", "F3 Tu,tu {CALLHISTORY} {LOGTHENPOP}" });
        Assert.Equal("CW", p.Group);
        Assert.Equal(new[] { "CW.F1", "CW.F2", MacroSeries.Sp + "CW.F1" }, p.Take(false).Select(k => k.Key));
        Assert.Equal("cq test {MYCALL} {MYCALL}", p.Keys[0].Text); Assert.Equal("599 {NR} {EXCH}", p.Keys[1].Text);
        Assert.Equal(new[] { "{CALLHISTORY}" }, p.Keys[2].Unknown); Assert.Equal("tu {LOG}", p.Keys[2].Text);
        Assert.Equal(new[] { "{F1}", "{CTRLF1}" }, p.Keys[3].Unknown);
        Assert.DoesNotContain(p.Keys, k => k.Text.Contains("CTRL") || k.Text.Contains("HISTORY"));   // mai in onda
        Assert.Equal(new[] { MacroSeries.Sp + "CW.F2" }, p.SameAsRun);   // F3 no: il tasto di RUN non entra, e nemmeno la sua versione S&P cambia
        var s = p.Summary(_ => "");
        Assert.Equal(2, s.Count(x => x.Warn)); Assert.Contains(s, x => x.Text.Contains("{CALLHISTORY}")); Assert.Contains(s, x => x.Text.StartsWith("Cambiano 3"));
    }

    [Theory]
    [InlineData("a.mc", @"F1 Cq,{OPERATOR}\cq.wav", "SSB", "F1", "cq.wav")]
    [InlineData("a.mc", "F1 Cq,{TX} cq {RX}", "RTTY", "RTTY.F1", "")]
    public void Macro_per_modo(string file, string line, string group, string key, string wav)
    {
        var p = MacroImportPlan.Parse(file, new[] { line }); var k = Assert.Single(p.Keys);
        Assert.Equal((group, key, wav), (p.Group, k.Key, k.Wav)); Assert.Empty(k.Unknown);
    }

    [Fact]
    public void Call_history_contata_e_un_testo_qualunque_rifiutato()
    {
        var f = Path.Combine(_dir, "ch.txt"); File.WriteAllText(f, "# commento\r\n!!Order!!,Call,Name,CqZone\r\nDL1ABC,Hans,14\r\nDL1ABC,Hans,14\r\n,Nessuno,14\r\nK1ABC,John,5\r\n");
        var c = CallHistoryFiles.Check(f);
        Assert.Equal((4, 2, 0, true), (c.Rows, c.Calls, c.Odd, c.Usable)); Assert.Contains("Name", c.Columns);
        File.WriteAllText(f, "questa è una lettera\r\nche non c'entra niente\r\n");
        Assert.False(CallHistoryFiles.Check(f).Usable);
    }

    [Theory]
    [InlineData("CQWWCW", "CQWWCW_history.txt")]
    [InlineData("WAECW", "N1MM_history.txt")]     // per tutti, non quella di un altro contest anche se è più recente
    [InlineData("", "N1MM_history.txt")]
    public void Call_history_del_contest_poi_quella_per_tutti(string contest, string pick)
    {
        var t = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var files = new[] { ("vecchia_history.txt", t), ("N1MM_history.txt", t.AddDays(1)), ("CQWWCW_history.txt", t.AddDays(2)) };
        Assert.Equal(pick, CallHistoryFiles.Pick(files, contest, new[] { "CQWWCW", "WAECW" }));
        Assert.Equal("CQWWCW_history.txt", CallHistoryFiles.Pick(files.Skip(2), "WAECW", new[] { "CQWWCW", "WAECW" }));   // come prima: meglio di niente
        Assert.Null(CallHistoryFiles.Pick(files.Take(0), "WAECW", new[] { "WAECW" }));
    }

    [Fact]
    public void La_proposta_al_primo_avvio_si_puo_spegnere()
    {
        Assert.Equal(StartChoice.Arrival, FirstStart.Offer(true).Last().Choice); Assert.Equal(4, FirstStart.Offer(true).Count());
        Assert.Equal(FirstStart.Choices, FirstStart.Offer(false));
    }
}
