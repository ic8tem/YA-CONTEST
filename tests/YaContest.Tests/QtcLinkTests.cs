// YA-CONTEST — GPL-3.0-or-later
// QTC mandato e QSO corretto dopo: non si rimanda, e la verifica e i controlli del Cabrillo dicono che cosa è cambiato.
using System.Text.Json;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Geo;
using YaContest.Core.Model;
using Xunit;

namespace YaContest.Tests;

public class QtcLinkTests
{
    static readonly string Root = FindRoot();
    static string FindRoot() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly CtyDat Cty = CtyDat.Load(Path.Combine(Root, "data", "cty.dat"));
    static readonly ScoringEngine Eng = new(PauseGuardTests.Def("WAECW"), new StationInfo { Call = "W1AW" }, Cty);
    static readonly DateTime T0 = new(2026, 8, 8, 10, 0, 17, DateTimeKind.Utc);
    static Qso Q(long id, string call, int min, string nr) => new() { Id = id, Call = call, TimeUtc = T0.AddMinutes(min), Band = "20", Mode = Mode.CW, RcvdExch = new[] { "599", nr } };
    static List<Qso> Log() => new() { Q(1, "DL1ABC", 0, "123"), Q(2, "OK2XYZ", 1, "045"), Q(3, "F5AAA", 2, "7") };

    static Qtc Send(List<Qso> log, Qso q, bool legacy = false)
    {
        var t = new Qtc { Id = 1, TimeUtc = T0.AddHours(1), Band = "20", Mode = Mode.CW, Sent = true, SenderCall = "W1AW", ReceiverCall = "G3AAA", Group = "1/1",
            QsoTime = q.TimeUtc.ToString("HHmm"), QsoCall = q.Call, QsoNr = QtcLink.SerialOf(Eng, q) };
        if (!legacy) new QtcLink(log).Bind(t);
        return t;
    }

    [Theory]
    [InlineData("DL1ABD", 0, "123", "mandato «1000 DL1ABC 123», nel log adesso «1000 DL1ABD 123»")]
    [InlineData("DL1ABC", 5, "123", "mandato «1000 DL1ABC 123», nel log adesso «1005 DL1ABC 123»")]
    [InlineData("DL1ABC", 0, "132", "mandato «1000 DL1ABC 123», nel log adesso «1000 DL1ABC 132»")]
    [InlineData("DL9ZZ", 9, "999", "mandato «1000 DL1ABC 123», nel log adesso «1009 DL9ZZ 999»")]   // corretto tutto: è ancora quello
    public void Corretto_nonSiRimanda_eSiSegnala(string call, int min, string nr, string diff)
    {
        var log = Log(); var t = Send(log, log[0]);
        Assert.Null(new QtcLink(log).Difference(Eng, t));
        log[0] = Q(1, call, min, nr);
        Assert.Equal(new[] { "OK2XYZ", "F5AAA" }, QtcRules.Pending(Eng, log, new[] { t }).Select(q => q.Call));
        Assert.DoesNotContain(QtcRules.NextSendBlock(Eng, log, new[] { t }, "G3AAA"), q => q.Id == 1);
        Assert.Equal(diff, new QtcLink(log).Difference(Eng, t));
        Assert.Contains(RiskyQtcs.Find(Eng, log, new[] { t }, null, T0.Date), r => r.ReasonText.Contains("riga 1: " + diff));
        var f = Assert.Single(CabrilloCheck.Check(Eng, Eng.Me, log, new CabrilloOptions(), "SINGLE-OP", null, new[] { t }), x => x.Rule == "qtc");
        Assert.Equal(1, f.QsoId); Assert.Contains(diff, f.Message);
        Assert.Contains("DL1ABC", CabrilloWriter.Write(Eng.Me, new CabrilloOptions(), log, new[] { t }).Split('\n').Single(l => l.StartsWith("QTC:")));   // nel file resta quello mandato
    }

    [Fact]
    public void Cancellato()
    {
        var log = Log(); var t = Send(log, log[0]); var old = Send(log, log[1], legacy: true);
        Assert.Null(new QtcLink(log).Difference(Eng, old));
        log.RemoveRange(0, 2);
        Assert.Equal("mandato «1000 DL1ABC 123», ma quel QSO è stato cancellato dal log", new QtcLink(log).Difference(Eng, t));
        Assert.Equal("mandato «1001 OK2XYZ 045», ma quel QSO nel log non c'è: corretto o cancellato dopo", new QtcLink(log).Difference(Eng, old));
        Assert.Null(new QtcLink(log).Difference(Eng, new Qtc { Sent = false, QsoCall = "DL5XX", QsoTime = "0101", QsoNr = "1" }));   // ricevuto: non è un mio QSO
        // cancellato e rimesso con un altro numero: è lo stesso
        log.Add(Q(77, "DL1ABC", 0, "123"));
        Assert.Null(new QtcLink(log).Difference(Eng, t));
        Assert.Single(QtcRules.Pending(Eng, log, new[] { t }));
    }

    /// <summary>Sull'altra postazione il numero locale del QSO è diverso: vale l'ora al secondo.</summary>
    [Fact]
    public void AltraPostazione()
    {
        var log = Log(); var t = Send(log, log[0]); t.QsoId = 0;
        var other = new List<Qso> { Q(1, "OK2XYZ", 1, "045"), Q(9, "DL1ABD", 0, "123") };
        Assert.Equal(9, new QtcLink(other).QsoOf(t)!.Id);
        Assert.Equal("OK2XYZ", QtcRules.Pending(Eng, other, new[] { t }).Single().Call);
    }

    /// <summary>QSO corretto fra la preparazione della serie e il salvataggio.</summary>
    [Fact]
    public void CorrettoPrimaDiSalvare()
    {
        var log = Log(); var picks = QtcRules.NextSendBlock(Eng, log, Array.Empty<Qtc>(), "G3AAA").Select(QtcPick.Of).ToList();
        log[0] = Q(1, "DL1ABD", 0, "123");
        var t = new Qtc { Sent = true, QsoTime = "1000", QsoCall = "DL1ABC", QsoNr = "123", TimeUtc = T0.AddHours(1) };
        new QtcLink(log).Bind(t, picks);
        Assert.Equal(1, t.QsoId);
        Assert.Equal(2, QtcRules.Pending(Eng, log, new[] { t }).Count);
    }

    /// <summary>I campi in più si salvano, e dall'altro PC arriva il QTC ma non il suo numero locale.</summary>
    [Fact]
    public void NelLog()
    {
        var file = Path.Combine(Path.GetTempPath(), $"ya-qtclink-{Guid.NewGuid():N}.yalog");
        try
        {
            YaContest.App.ContestSession Open() => new(PauseGuardTests.Def("WAECW"), new StationInfo { Call = "W1AW" }, Cty, file);
            var s = Open(); s.AddRange(Log());
            var t = Send(s.Log.ToList(), s.Log[0]); s.AddQtc(t);
            s = Open();
            Assert.Equal((s.Log.Single(q => q.Call == "DL1ABC").Id, (DateTime?)T0), (s.Qtcs[0].QsoId, s.Qtcs[0].QsoUtc));
            var far = JsonSerializer.Deserialize<Qtc>(JsonSerializer.Serialize(s.Qtcs[0]))!; far.QsoId = 55;
            s.FromNetwork(() => s.AddQtc(far));
            Assert.Equal(0, s.Qtcs[^1].QsoId);
            far = JsonSerializer.Deserialize<Qtc>(JsonSerializer.Serialize(s.Qtcs[0]))!; far.QsoId = 55; far.Group = "1/2";
            s.FromNetwork(() => s.UpdateQtc(far));
            Assert.Equal(s.Log.Single(q => q.Call == "DL1ABC").Id, s.Qtcs.Single(x => x.Group == "1/2").QsoId);
        }
        finally { File.Delete(file); }
    }
}
