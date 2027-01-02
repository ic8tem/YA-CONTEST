// YA-CONTEST — GPL-3.0-or-later
// Log di un gruppo (IAC): ogni uscita manda un QSO solo col nominativo di chi l'ha fatto. Server finti, UDP sul computer stesso.
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using Microsoft.Data.Sqlite;
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.Net;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

public sealed class GroupUploadTests : IDisposable
{
    sealed class Fake : HttpMessageHandler
    {
        public readonly List<string> Bodies = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        {
            Bodies.Add(Uri.UnescapeDataString((await r.Content!.ReadAsStringAsync(ct)).Replace('+', ' ')));
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(r.RequestUri!.Host.Contains("qrz") ? "RESULT=OK&COUNT=1&LOGID=1" : "OK") };
        }
    }

    readonly string _dir = Directory.CreateTempSubdirectory("gruppo").FullName;
    public void Dispose() { SqliteConnection.ClearAllPools(); try { Directory.Delete(_dir, true); } catch { } }

    static ContestDefinition Def(string id) => ContestDefinition.FromJson(File.ReadAllText(Path.Combine(SimWorld.Instance.Root, "data", "contests", id + ".json")));
    static readonly DateTime Start = new(2027, 1, 5, 18, 0, 0, DateTimeKind.Utc);
    static readonly StationInfo A = new() { Call = "IC8AAA", Locator = "JN70CN" }, B = new() { Call = "IK8BBB", Locator = "JN71AA" };
    static StationInfo Of(string call) => call == "IC8AAA" ? A : call == "IK8BBB" ? B : new StationInfo { Call = call, Locator = "JN70CN" };
    static Qso Q(string op, string call, int sec) => new()
    { Operator = op, Call = call, Band = "2", FreqKHz = 144250, Mode = Mode.SSB, SentRst = "59", SentExch = "59 JN70CN", RcvdRst = "59", RcvdExch = new[] { "59", "JN54AA" }, TimeUtc = Start.AddSeconds(sec) };

    /// <summary>Titolare IC8AAA con 2 QSO, IK8BBB con 2, IZ8CCC con 1; I4XYZ è la stessa per tutti, e i primi due nello stesso minuto.</summary>
    ContestSession Session(string onAir = "IC8AAA", bool group = true)
    {
        var s = new ContestSession(Def("IAC"), Of(onAir).Copy(), null, Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".yalog"));
        var h = new ContestHeader { Call = "IC8AAA", Locator = "JN70CN", OnAir = onAir };
        if (group) { h.Group.Add(new GroupOperator { Call = "IK8BBB", Locator = "JN71AA" }); h.Group.Add(new GroupOperator { Call = "IZ8CCC" }); }
        s.SaveHeader(h);
        var l = new[] { Q("", "I4XYZ", 0), Q("IK8BBB", "I4XYZ", 40), Q("IC8AAA", "I2ABC", 120), Q("IK8BBB", "I1DEF", 180), Q("IZ8CCC", "I4XYZ", 240) };
        if (!group) foreach (var q in l) q.Operator = "IC8AAA";   // un QSO di un altro farebbe di questo un log di gruppo
        s.AddRange(l);
        return s;
    }

    [Fact]
    public void Divisione_EChiRestaFuori()
    {
        var s = Session();
        var a = OwnCalls.Share(s.Engine, s.Log, "ic8aaa");
        Assert.Equal(new[] { "I4XYZ", "I2ABC" }, a.Qsos.Select(q => q.Call));
        Assert.Equal("Restano fuori 3 QSO (2 di IK8BBB, 1 di IZ8CCC): un QSO esce solo col nominativo di chi l'ha fatto.", a.Left);
        Assert.Equal("Resta fuori 1 QSO (1 di IZ8CCC): un QSO esce solo col nominativo di chi l'ha fatto.", OwnCalls.Share(s.Engine, s.Log.Skip(4), "IC8AAA").Left);
        // un nominativo che non è nel gruppo non si prende i QSO di nessuno
        var x = OwnCalls.Share(s.Engine, s.Log, "IQ8XX"); Assert.Empty(x.Qsos); Assert.Equal(5, x.Out.Sum(o => o.Qsos));
        // log di uno solo: tutto, e niente da dire, anche con un altro nominativo (spedizioni)
        var one = Session(group: false); var all = OwnCalls.Share(one.Engine, one.Log, "IQ8XX");
        Assert.Equal((5, ""), (all.Qsos.Count, all.Left));
    }

    [Fact]
    public async Task ClubLog_TuttoIlLogEInTempoReale()
    {
        var s = Session("IK8BBB"); var f = new Fake();
        var c = new ClubLogClient(f) { Email = "a@example.org", Password = "pw", Callsign = "IK8BBB", ApiKey = "K" };   // il nominativo di turno quando il programma è partito
        var a = OwnCalls.Share(s.Engine, s.Log, "IC8AAA");
        Assert.Equal(ClubLogStatus.Ok, (await c.UploadLogAsync(a.Qsos, A, default, a.Call)).Status);
        var adif = AdifReader.ParseRecords(f.Bodies[0][f.Bodies[0].IndexOf("YA-CONTEST ADIF")..]);
        Assert.Equal(new[] { ("IC8AAA", "I4XYZ"), ("IC8AAA", "I2ABC") }, adif.Select(r => (r["STATION_CALLSIGN"], r["CALL"])));
        Assert.All(adif, r => Assert.Equal("IC8AAA", r["OPERATOR"]));
        Assert.Contains("IC8AAA.adi", f.Bodies[0]); Assert.DoesNotContain("IK8BBB", f.Bodies[0]);
        // uno per volta: il QSO fatto dal titolare parte quando opera già un altro
        await c.UploadQsoAsync(a.Qsos[1], A, default, "IC8AAA");
        Assert.Contains("callsign=IC8AAA&", f.Bodies[1]); Assert.Contains("<STATION_CALLSIGN:6>IC8AAA", f.Bodies[1]); Assert.DoesNotContain("IK8BBB", f.Bodies[1]);
        // senza gruppo come prima
        await c.UploadQsoAsync(a.Qsos[1], new StationInfo { Call = "IQ8XX" });
        Assert.Contains("callsign=IK8BBB&", f.Bodies[2]); Assert.Contains("<STATION_CALLSIGN:5>IQ8XX", f.Bodies[2]);
    }

    [Fact]
    public async Task Qrz_OgnunoColSuoNominativo()
    {
        var s = Session("IK8BBB"); var f = new Fake();
        using var c = new QrzLogbookClient(new HttpClient(f)) { ApiKey = "CHIAVE-B", UploadDelay = TimeSpan.Zero, AdifOptions = s.AdifOptions("1") };
        await c.UploadAsync(s.Me, OwnCalls.Share(s.Engine, s.Log, s.Me.Call).Qsos);
        Assert.Equal(2, f.Bodies.Count); Assert.All(f.Bodies, b => { Assert.Contains("<STATION_CALLSIGN:6>IK8BBB", b); Assert.Contains("JN71AA", b); });
        // la chiave di un altro operatore non finisce nel registro né nel file di diagnosi
        Assert.Contains("SEGRETA-B", YaContest.Core.Diag.DetailLog.FindPrivate("{\"QrzOperators\":[{\"Call\":\"IK8BBB\",\"LogbookKey\":\"SEGRETA-B\"}]}").Secrets);
    }

    [Fact]
    public void Inviati_LaStessaStazioneNelloStessoMinutoSonoDueQso()
    {
        var s = Session();
        s.MarkSent("qrz", new[] { s.Log[0] });
        Assert.True(s.IsSent("qrz", s.Log[0])); Assert.False(s.IsSent("qrz", s.Log[1]));
        s.MarkSent("qrz", new[] { s.Log[1] }); Assert.True(s.IsSent("qrz", s.Log[1])); Assert.False(s.IsSent("qrz", s.Log[3]));
    }

    [Fact]
    public void Lotw_IlNominativoDiChiHaFattoIlQso()
    {
        var q = Q("IK8BBB", "I4XYZ", 0); q.Station = "IC8AAA";   // importato da un ADIF col nominativo del titolare
        Assert.Contains("<STATION_CALLSIGN:6>IK8BBB", LotwUploader.BuildAdif("IK8BBB", new[] { q }, group: true));
        Assert.Contains("<STATION_CALLSIGN:6>IC8AAA", LotwUploader.BuildAdif("IK8BBB", new[] { q }));   // log di uno solo: come prima
    }

    [Fact]
    public void QLog_TuttiOgnunoColSuo()
    {
        var db = Path.Combine(_dir, "qlog.db");
        using (var c = new SqliteConnection($"Data Source={db};Pooling=False"))
        {
            c.Open(); c.CreateFunction("regexp", (string p, string x) => System.Text.RegularExpressions.Regex.IsMatch(x, p));
            using var cmd = c.CreateCommand();
            foreach (var l in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Data", "qlog_schema_v45.sql")))
                if (!l.StartsWith("--") && l.Trim().Length > 0) { cmd.CommandText = l; cmd.ExecuteNonQuery(); }
        }
        var s = Session(); var set = new QLogSettings { DbPath = db, Backup = false };
        using var send = new QLogSender(set);
        QLogResult Send() => send.Send(s.Log, q => (Of(s.Engine.OperatorOf(q)), 248), s.AdifOptions("1"), null, true);
        Assert.Equal((5, 0), (Send().Added, Send().Added));   // I4XYZ nello stesso minuto: due QSO, di due operatori; la seconda volta nessuno
        using var r = new SqliteConnection($"Data Source={db};Mode=ReadOnly;Pooling=False"); r.Open();
        using var q2 = r.CreateCommand(); q2.CommandText = "SELECT station_callsign || ' ' || my_gridsquare || ' ' || callsign FROM contacts ORDER BY id";
        using var rd = q2.ExecuteReader(); var rows = new List<string>(); while (rd.Read()) rows.Add(rd.GetString(0));
        Assert.Equal(new[] { "IC8AAA JN70CN I4XYZ", "IK8BBB JN71AA I4XYZ", "IC8AAA JN70CN I2ABC", "IK8BBB JN71AA I1DEF", "IZ8CCC JN70CN I4XYZ" }, rows);
    }

    [Fact]
    public async Task VieUdp_MaiColNominativoDiUnAltro()
    {
        using var u = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)); using var v = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        static string To(UdpClient c) => "127.0.0.1:" + ((IPEndPoint)c.Client.LocalEndPoint!).Port;
        static async Task<string> Get(UdpClient c) => Encoding.UTF8.GetString((await c.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(3))).Buffer);
        using var r = new QsoRouter(new[]
        {
            new QsoRoute { Name = "Libera", Enabled = true, Format = "n1mm", Target = To(u) },
            new QsoRoute { Name = "Del titolare", Enabled = true, Format = "n1mm", Target = To(v), StationCall = "ic8aaa" },
        });
        var s = Session(); var o = s.AdifOptions("1");
        foreach (var q in s.Log) r.Logged(q, Of(s.Engine.OperatorOf(q)), "IAC", o, group: true);
        var a = new List<string>(); for (int i = 0; i < 5; i++) a.Add(await Get(u));
        Assert.Equal(new[] { "IC8AAA", "IK8BBB", "IC8AAA", "IK8BBB", "IZ8CCC" }, a.Select(x => System.Text.RegularExpressions.Regex.Match(x, "<mycall>(.*?)</mycall>").Groups[1].Value));
        Assert.Contains("I4XYZ", await Get(v)); Assert.Contains("I2ABC", await Get(v)); await Task.Delay(50); Assert.Equal(0, v.Available);
        Assert.Equal("Del titolare", Assert.Single(r.NotFor(B)).Name); Assert.Empty(r.NotFor(A));
        // passato a un altro operatore: via dal programma che ha solo il titolare, corretto nell'altro
        r.Updated(s.Log[1], B, "IAC", group: true);
        Assert.Contains("contactdelete", await Get(v)); await Task.Delay(50); Assert.Equal(0, v.Available);
        await Get(u); Assert.Contains("<mycall>IK8BBB</mycall>", await Get(u));
        // senza gruppo il nominativo della via vale per tutti (stazione speciale di un Award)
        r.Logged(s.Log[1], B, "IAC", new AdifOptions()); Assert.Contains("<mycall>IC8AAA</mycall>", await Get(v));
    }

    [Fact]
    public void CsvEdEtichette_DiconoDiChiESonoDiCiascuno()
    {
        var s = Session();
        var csv = CsvWriter.Write(s.Log, stationOf: s.Engine.OperatorOf).Split("\r\n");
        int op = Array.IndexOf(CsvWriter.Header, "Operatore"), st = Array.IndexOf(CsvWriter.Header, "Stazione");
        Assert.Equal(new[] { "IC8AAA", "IK8BBB", "IC8AAA", "IK8BBB", "IZ8CCC" }, csv.Skip(1).Take(5).Select(l => l.Split(';')[st]));
        Assert.Equal("IC8AAA", csv[1].Split(';')[op]); Assert.Equal("", CsvWriter.Write(s.Log).Split("\r\n")[1].Split(';')[st]);
        var qsl = QslLabelWriter.WriteCsv(s.Log, new QslLabelOptions { StationOf = s.Engine.OperatorOf }).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.EndsWith(",STATION", qsl[0]);
        Assert.Equal(new[] { "I2ABC IC8AAA", "I4XYZ IC8AAA", "I1DEF IK8BBB", "I4XYZ IK8BBB", "I4XYZ IZ8CCC" }, qsl.Skip(1).Select(l => l.Split(',')[0] + " " + l.Split(',')[^1]));
        Assert.DoesNotContain("STATION", QslLabelWriter.WriteCsv(s.Log));
    }

    [Fact]
    public void Cabrillo_SoloDiChiOpera()
    {
        var s = Session("IK8BBB"); var log = OwnCalls.Share(s.Engine, s.Log, "IK8BBB").Qsos;
        var t = CabrilloWriter.Write(s.Me, new CabrilloOptions { Contest = "IAC" }, log);
        var q = t.Split('\n').Where(l => l.StartsWith("QSO:")).ToList();
        Assert.Equal(2, q.Count); Assert.All(q, l => Assert.Contains("IK8BBB", l));
        var rep = CategoryAdvisor.Build(s.Engine.Alone(s.Me), log, new List<Qtc>(), new ContestCategory());
        Assert.Equal((2, s.Score.Score), (rep.AllQsos, rep.AllScore));   // il punteggio dichiarato è quello dei suoi QSO
    }

    [Fact]
    public void PunteggioOnline_NominativoEPuntiDiChiOpera()
    {
        var s = Session("IK8BBB");
        var xml = ScoreXml.Build(ScoreXmlInfo.From(s.Me, "IAC", new ContestCategory(), s.Def), s.Score);
        Assert.Contains("<call>IK8BBB</call>", xml); Assert.Contains($"<score>{s.Engine.ScoreOf("IK8BBB").Score}</score>", xml);
    }

    [Fact]
    public void LogDiStazione_SoloIQsoDelSuoNominativo()
    {
        var s = Session("IK8BBB"); var st = new ContestSession(Def("STATION"), A, null, Path.Combine(_dir, "STATION_log.yalog"));
        s.MarkSent("lotw", s.Log);
        Assert.Equal(2, st.CopyFromContest(s)); Assert.Equal(new[] { "I4XYZ", "I2ABC" }, st.Log.Select(q => q.Call));
        Assert.All(st.Log, q => Assert.True(st.IsSent("lotw", q)));
        Assert.Equal(0, new ContestSession(Def("STATION"), new StationInfo { Call = "IQ8XX" }, null, Path.Combine(_dir, "b.yalog")).CopyFromContest(s));
        Assert.Equal(3, new ContestSession(Def("STATION"), A, null, Path.Combine(_dir, "c.yalog")).CopyFromContest(Session(group: false)));   // log di uno solo: tutti, tolti i doppi
    }
}
