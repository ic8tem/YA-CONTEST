// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Export;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>X-QSO («Non contare»), QSO di prova prima dell'inizio, progressivi del master.</summary>
public class HfGreyAreasTests
{
    static readonly DateTime Start = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static ContestDefinition Def(string id) => SimWorld.Instance.Defs.First(d => d.File == id).Def;
    static StationInfo Me() => new() { Call = "IC8TEM", CqZone = 15 };
    static Qso Clone(Qso q) => System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(q))!;
    static Qso Q(string call, int min, bool x = false, int nr = 0) => new()
    {
        TimeUtc = Start.AddMinutes(min), Band = "20", FreqKHz = 14030, Mode = Mode.CW, Call = call, XQso = x, SentNr = nr,
        SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" },
    };

    static void WithSession(Action<ContestSession, string> test)
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-zone-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try { var p = Path.Combine(dir, "log.yalog"); test(new ContestSession(Def("CQWWCW"), Me(), SimWorld.Instance.Cty, p), p); }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    [Fact]
    public void XQso_ValeZero_ELaStazioneSiPuoRilavorare()
    {
        var eng = new ScoringEngine(Def("CQWWCW"), Me(), SimWorld.Instance.Cty);
        var only = new List<Qso> { Q("DL1ABC", 5) };
        var expected = eng.Score(only);
        var x = Q("DL1ABC", 1, x: true);
        var log = new List<Qso> { x, Q("DL1ABC", 5) };
        var r = eng.Score(log);
        Assert.Equal((expected.Score, expected.Qsos, 0, expected.Mults), (r.Score, r.Qsos, r.Dupes, r.Mults));
        Assert.Equal(0, x.Points); Assert.Empty(x.NewMults); Assert.False(x.Counts);
        // la valutazione del QSO in corso: l'X-QSO non è un doppio e non ha preso il moltiplicatore
        var justX = new List<Qso> { Q("DL1ABC", 1, x: true) };
        eng.Score(justX);
        foreach (var l in new[] { justX, justX.ToList() })   // con lo stato del motore e senza
        {
            var ev = eng.Evaluate(Q("DL1ABC", 6), l);
            Assert.False(ev.IsDupe); Assert.NotEmpty(ev.NewMults);
        }
    }

    [Fact]
    public void XQso_Cabrillo_AndataERitorno()
    {
        var log = new[] { Q("DL1ABC", 1, x: true), Q("F5XYZ", 2) };
        var txt = CabrilloWriter.Write(Me(), new CabrilloOptions { Contest = "CQ-WW-CW" }, log);
        Assert.Single(txt.Split("\r\n"), l => l.StartsWith("X-QSO: ") && l.Contains("DL1ABC"));
        Assert.Single(txt.Split("\r\n"), l => l.StartsWith("QSO: ") && l.Contains("F5XYZ"));
        var back = CabrilloReader.Parse(txt);
        Assert.Equal(new[] { true, false }, back.Qsos.Select(q => q.XQso));
        Assert.Equal(1, new ScoringEngine(Def("CQWWCW"), Me(), SimWorld.Instance.Cty).Score(back.Qsos).Qsos);
        var adif = AdifReader.Parse(AdifWriter.Write(Me(), new AdifOptions(), log));
        Assert.Equal(new[] { true, false }, adif.Select(q => q.XQso));
    }

    [Fact]
    public void XQso_RestaDopoLaRiaperturaENellaCopia() => WithSession((s, path) =>
    {
        var q = s.Add(Q("DL1ABC", 1));
        var c = Clone(q); c.XQso = true;
        s.Update(c);
        Assert.Equal(0, s.Score.Score);
        var back = new ContestSession(s.Def, Me(), SimWorld.Instance.Cty, path);
        Assert.True(back.Log.Single().XQso);
        Assert.True(Clone(c).XQso);
        s.Undo();
        Assert.False(s.Log.Single().XQso);
    });

    [Fact]
    public void QsoDiProva_QuandoSiChiede()
    {
        var tod = TimeSpan.Zero;
        var trial = new[] { Q("DL1ABC", -40), Q("F5XYZ", -5), Q("G3AAA", 1) };
        Assert.Equal((Start, 2), PreContestQsos.Find(tod, trial, Start.AddMinutes(1)));
        Assert.Null(PreContestQsos.Find(tod, trial, Start.AddMinutes(-1)));                    // non ancora iniziato
        Assert.Null(PreContestQsos.Find(tod, trial, Start.AddMinutes(11)));                    // troppo tardi
        Assert.Null(PreContestQsos.Find(null, trial, Start.AddMinutes(1)));                    // ora d'inizio ignota
        Assert.Equal((Start, 2), PreContestQsos.Find(null, trial, Start.AddMinutes(1), Start)); // scelta dall'operatore
        Assert.Null(PreContestQsos.Find(tod, new[] { Q("G3AAA", 1) }, Start.AddMinutes(1)));   // nessuna prova
        // secondo giorno di un contest di 48 ore: mai proporre di archiviare il log vero
        var real = Enumerable.Range(0, 200).Select(i => Q("DL1ABC", i * 7)).ToArray();
        Assert.Null(PreContestQsos.Find(tod, real, Start.AddDays(1).AddMinutes(1)));
        Assert.Null(PreContestQsos.Find(tod, real, Start.AddDays(1).AddMinutes(1), Start));
        Assert.Null(PreContestQsos.Find(tod, Enumerable.Range(1, 31).Select(i => Q("DL1ABC", -i)).ToArray(), Start.AddMinutes(1)));
    }

    [Fact]
    public void QsoDiProva_Archiviati_RiparteDa001() => WithSession((s, path) =>
    {
        s.Add(Q("DL1ABC", -40, nr: 1)); s.Add(Q("F5XYZ", -5, nr: 2));
        Assert.Equal(3, s.NextSerial("20"));
        var (removed, copy) = s.ArchiveBefore(Start);
        Assert.Equal(2, removed.Count);
        Assert.Empty(s.Log); Assert.Equal(1, s.NextSerial("20")); Assert.False(s.Undo());
        Assert.Equal(2, new ContestSession(s.Def, Me(), SimWorld.Instance.Cty, copy).Log.Count);
        // il QSO fatto dopo l'inizio resta
        s.Add(Q("G3AAA", 1, nr: 1));
        Assert.Empty(s.ArchiveBefore(Start).Removed);
        Assert.Equal("G3AAA", new ContestSession(s.Def, Me(), SimWorld.Instance.Cty, path).Log.Single().Call);
    });

    [Fact]
    public async Task Master_ProgressiviSenzaDoppioni_ERipartenza()
    {
        using var m = new PeerLink(new PeerLinkOptions { Station = "RUN1", IsMaster = true, Port = 0 });
        Assert.Equal(1, await m.RequestSerialAsync("20"));
        Assert.Equal(2, await m.RequestSerialAsync("20"));   // il primo non è ancora nel log: non si ripete
        Assert.True(m.RequestSerialAsync("20").IsCompletedSuccessfully);   // il master non aspetta la rete
        m.ResetSerials();
        Assert.Equal(1, await m.RequestSerialAsync("20"));
    }
}
