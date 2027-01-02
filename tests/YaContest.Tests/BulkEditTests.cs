// YA-CONTEST — GPL-3.0-or-later
// Più righe insieme: anteprima, rapporto che segue il modo, un solo Annulla, QTC legati, correzioni che arrivano alle altre postazioni.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class BulkEditTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static readonly YaContest.Core.Geo.CtyDat Cty = YaContest.Core.Geo.CtyDat.Load(Path.Combine(Root(), "data", "cty.dat"));
    static ScoringEngine Eng(string id) => new(PauseGuardTests.Def(id), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28, Locator = "JN70CN", Province = "NA" }, Cty);
    static Qso Q(long id, string call, int min, string band = "20") => new() { Id = id, Call = call, TimeUtc = T0.AddMinutes(min), Band = band, FreqKHz = band == "20" ? 14025 : 7025, Mode = Mode.CW, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" } };
    static Qso Clone(Qso q) => System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(q))!;

    static void With(string id, Action<ContestSession, Func<ContestSession>> test)
    {
        var file = Path.Combine(Path.GetTempPath(), $"ya-bulk-{Guid.NewGuid():N}.yalog");
        ContestSession Open() => new(PauseGuardTests.Def(id), new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28 }, null, file);
        try { test(Open(), Open); } finally { File.Delete(file); }
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("-60", -60)]
    [InlineData("−60", -60)]
    [InlineData("+ 5", 5)]
    [InlineData("un'ora", null)]
    [InlineData("99999", null)]
    public void Minuti(string text, int? want) => Assert.Equal(want, BulkEdit.Minutes(text));

    [Fact]
    public void IlRapportoSegueIlModo_LaFrequenzaSegueLaBanda()
    {
        var e = Eng("CQWWCW"); var q = Q(1, "DL1ABC", 5);
        var n = BulkEdit.Apply(q, new(NewMode: Mode.SSB, NewBand: "40", NewOperator: "ik8zzz"), e);
        Assert.Equal((Mode.SSB, "59", "59", "59 15", "59"), (n.Mode, n.SentRst, n.RcvdRst, n.SentExch, n.RcvdExch[0]));
        Assert.Equal(("40", 0.0, "IK8ZZZ"), (n.Band, n.FreqKHz, n.Operator));
        Assert.Equal((Mode.CW, "599", "20", 14025.0), (q.Mode, q.RcvdExch[0], q.Band, q.FreqKHz));   // quello nel log non si tocca
        Assert.Empty(BulkEdit.Changed(new[] { q }, new(NewMode: Mode.CW, NewBand: "20"), e));
    }

    [Fact]
    public void Anteprima_FuoriGara()
    {
        var e = Eng("CQWWCW"); var log = new List<Qso> { Q(1, "DL1ABC", 30), Q(2, "F5XYZ", 90) };
        var score = e.Score(log, new List<Qtc>()).Score;
        var p = BulkEdit.Preview(e, log, new List<Qtc>(), score, new long[] { 1, 2 }, new(Minutes: -60));
        Assert.Equal(2, p.Changed.Count);
        Assert.Equal("DL1ABC", Assert.Single(p.Outside).Call);
        Assert.Contains("F5XYZ: 01:30 → 00:30 UTC", p.Examples);
        Assert.Contains("Fuori dall'orario di gara: 1 QSO (DL1ABC)", p.Text());
        Assert.Equal(T0.AddMinutes(30), log[0].TimeUtc);
    }

    [Fact]
    public void Anteprima_DoppiEMoltiplicatori()
    {
        var e = Eng("CQWWCW"); var log = new List<Qso> { Q(1, "DL1ABC", 10), Q(2, "DL1ABC", 20, "40") };
        var score = e.Score(log, new List<Qtc>()).Score;
        var p = BulkEdit.Preview(e, log, new List<Qtc>(), score, new long[] { 2 }, new(NewBand: "20"));
        Assert.Equal(2, Assert.Single(p.NewDupes).Id);
        Assert.NotEmpty(p.LostMults);
        Assert.Equal(score, p.ScoreBefore); Assert.True(p.ScoreAfter < score);
        Assert.False(log[1].IsDupe);
    }

    [Fact]
    public void UnSoloAnnulla_AncheRiaprendo() => With("CQWWCW", (s, open) =>
    {
        foreach (var (c, i) in new[] { "DL1ABC", "F5XYZ", "G3AAA" }.Select((c, i) => (c, i))) s.Add(Q(0, c, 120 + i));
        var done = s.UpdateMany(BulkEdit.Changed(s.Log.Take(2), new(Minutes: -60), s.Engine));
        Assert.Equal(2, done.Count);
        int[] Mins(ContestSession x) => x.Log.OrderBy(q => q.Id).Select(q => (int)(q.TimeUtc - T0).TotalMinutes).ToArray();
        Assert.Equal(new[] { 60, 61, 122 }, Mins(s)); Assert.Equal(new[] { 60, 61, 122 }, Mins(open()));
        Assert.True(s.Undo());
        Assert.Equal("correzione di 2 QSO", s.LastUndo); Assert.Equal(2, s.UndoneUpdated.Count);
        Assert.Equal(new[] { 120, 121, 122 }, Mins(s)); Assert.Equal(new[] { 120, 121, 122 }, Mins(open()));
        Assert.True(s.Undo()); Assert.Equal(2, s.Log.Count);   // poi l'ultimo QSO, come sempre
    });

    /// <summary>Uno dei QSO l'ha corretto un collega dopo: l'Annulla rimette gli altri e non cancella la sua correzione.</summary>
    [Fact]
    public void LaCorrezioneDelCollegaResta() => With("CQWWCW", (s, _) =>
    {
        var a = s.Add(Q(0, "DL1ABC", 120)); var b = s.Add(Q(0, "F5XYZ", 121));
        s.UpdateMany(BulkEdit.Changed(s.Log, new(Minutes: -60), s.Engine));
        var his = Clone(s.Log.Single(q => q.Id == a.Id)); his.Call = "DL1ABD"; s.FromNetwork(() => s.Update(his));
        Assert.True(s.Undo());
        Assert.Equal(("DL1ABD", T0.AddMinutes(60)), (s.Log.Single(q => q.Id == a.Id).Call, s.Log.Single(q => q.Id == a.Id).TimeUtc));
        Assert.Equal(T0.AddMinutes(121), s.Log.Single(q => q.Id == b.Id).TimeUtc);
    });

    [Fact]
    public void ArrivaAlleAltrePostazioni() => With("CQWWCW", (a, _) => With("CQWWCW", (b, _) =>
    {
        PeerLog pa = new("RUN1"), pb = new("MULT1");
        void Send(PeerChangeKind k, Qso q) { if (pb.Apply(pa.RecordLocal(k, q, q.Id)) is { } c) QsoShareTests.Share(pb, b).Remote(c.Gid); }
        Send(PeerChangeKind.Added, a.Add(Q(0, "DL1ABC", 120))); Send(PeerChangeKind.Added, a.Add(Q(0, "F5XYZ", 121)));
        foreach (var q in a.UpdateMany(BulkEdit.Changed(a.Log, new(Minutes: -60), a.Engine))) Send(PeerChangeKind.Updated, q);
        Assert.Equal(new[] { T0.AddMinutes(60), T0.AddMinutes(61) }, b.Log.OrderBy(q => q.TimeUtc).Select(q => q.TimeUtc));
        a.Undo(); foreach (var q in a.UndoneUpdated) Send(PeerChangeKind.Updated, q);
        Assert.Equal(new[] { T0.AddMinutes(120), T0.AddMinutes(121) }, b.Log.OrderBy(q => q.TimeUtc).Select(q => q.TimeUtc));
    }));

    static Qtc Sent(ContestSession s)
    {
        var t = new Qtc { TimeUtc = T0.AddHours(3), Band = "20", Mode = Mode.CW, Sent = true, SenderCall = "IC8TEM", ReceiverCall = "W1AAA", Group = "1/1", QsoTime = "0200", QsoCall = "DL1ABC", QsoNr = "14" };
        new QtcLink(s.Log).Bind(t);
        return t;
    }

    [Fact]
    public void ITQtcMandatiRestanoLegati() => With("WAECW", (s, open) =>
    {
        var q = s.Add(Q(0, "DL1ABC", 120)); s.AddQtc(Sent(s));
        s.UpdateMany(BulkEdit.Changed(s.Log, new(Minutes: -60), s.Engine));
        foreach (var x in new[] { s, open() })
        {
            Assert.Equal("0200", x.Qtcs.Single().QsoTime);   // com'è stato mandato
            Assert.Equal(q.Id, new QtcLink(x.Log).QsoOf(x.Qtcs.Single())!.Id);
        }
        Assert.True(s.Undo()); Assert.Equal(q.Id, new QtcLink(s.Log).QsoOf(s.Qtcs.Single())!.Id);
        Assert.Equal(T0.AddMinutes(120), s.Log.Single().TimeUtc);
    });

    /// <summary>Sull'altra postazione il QTC conosce solo ora e nominativo: quando il collega corregge l'ora del QSO si lega al numero di questo log.</summary>
    [Fact]
    public void IQtcRestanoLegatiAncheDallaRete() => With("WAECW", (s, open) =>
    {
        var q = s.Add(Q(0, "DL1ABC", 120)); var t = Sent(s);
        s.FromNetwork(() => s.AddQtc(t)); Assert.Equal(0, s.Qtcs.Single().QsoId);
        var his = Clone(q); his.TimeUtc = T0.AddMinutes(60); s.FromNetwork(() => s.Update(his));
        foreach (var x in new[] { s, open() }) Assert.Equal(q.Id, x.Qtcs.Single().QsoId);
    });
}
