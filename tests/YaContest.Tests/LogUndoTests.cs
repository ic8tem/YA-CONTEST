// YA-CONTEST — GPL-3.0-or-later
// Annulla (Ctrl+Maiusc+Z): in multi-operatore solo le modifiche fatte qui, e una serie di QTC tutta insieme.
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;
using Xunit;

namespace YaContest.Tests;

public class LogUndoTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
    static Qso Q(string call, int min) => new() { Call = call, TimeUtc = T0.AddMinutes(min), Band = "20", FreqKHz = 14025, Mode = Mode.CW, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" } };
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }
    static Qso Clone(Qso q) => System.Text.Json.JsonSerializer.Deserialize<Qso>(System.Text.Json.JsonSerializer.Serialize(q))!;

    static void With(string id, Action<ContestSession, Func<ContestSession>> test)
    {
        var file = Path.Combine(Path.GetTempPath(), $"ya-undo-{Guid.NewGuid():N}.yalog");
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(Root(), "data", "contests", id + ".json")));
        ContestSession Open() => new(def, new StationInfo { Call = "IC8TEM", CqZone = 15, ItuZone = 28 }, null, file);
        try { test(Open(), Open); } finally { File.Delete(file); }
    }

    [Fact]
    public void QsoDiUnCollega_NonSiAnnulla() => With("CQWWCW", (s, open) =>
    {
        s.Add(Q("DL1ABC", 1));
        s.FromNetwork(() => s.Add(Q("F5XYZ", 2)));
        Assert.True(s.Undo());
        Assert.Equal((true, "DL1ABC"), (s.Undone!.Value.Removed, s.Undone.Value.Q.Call));
        Assert.Equal("F5XYZ", s.Log.Single().Call);
        Assert.False(s.Undo());
        Assert.Equal("F5XYZ", open().Log.Single().Call);
    });

    [Fact]
    public void CorrezioneDiUnCollega_NonSiPerdeAnnullandoLaPropria() => With("CQWWCW", (s, _) =>
    {
        var q = s.Add(Q("DL1AB", 1));
        var mine = Clone(q); mine.Call = "DL1ABC"; s.Update(mine);
        var his = Clone(mine); his.Call = "DL1ABD"; s.FromNetwork(() => s.Update(his));
        var other = s.Add(Q("F5XYZ", 2));
        Assert.True(s.Undo()); Assert.Equal(other.Id, s.Undone!.Value.Q.Id);
        Assert.Equal("DL1ABD", s.Log.Single().Call);
        // cancellato da un collega: non resta niente da annullare su quel QSO
        s.FromNetwork(() => s.Delete(q.Id));
        Assert.False(s.Undo()); Assert.Empty(s.Log);
    });

    /// <summary>L'annulla va in rete come una modifica qualsiasi: gli stessi messaggi di OnQsoDeleted e OnQsoUpdated, fra due log veri.</summary>
    [Fact]
    public void LAnnullaArrivaAgliAltri() => With("CQWWCW", (a, _) => With("CQWWCW", (b, _) =>
    {
        PeerLog pa = new("RUN1"), pb = new("MULT1");
        void Send(PeerChangeKind k, Qso q)
        {
            if (pb.Apply(pa.RecordLocal(k, k == PeerChangeKind.Deleted ? null : q, q.Id)) is not { } c) return;
            b.FromNetwork(() =>
            {
                if (c.Kind == PeerChangeKind.Deleted) b.Delete(c.LocalId!.Value);
                else if (c.LocalId is long id && b.Log.Any(x => x.Id == id)) { c.Qso!.Id = id; b.Update(c.Qso); }
                else { b.Add(c.Qso!); pb.Bind(c.Gid, c.Qso!.Id); }
            });
        }
        void Undo() { Assert.True(a.Undo()); var u = a.Undone!.Value; Send(u.Removed ? PeerChangeKind.Deleted : PeerChangeKind.Updated, u.Q); }
        b.Add(Q("G3AAA", 0));
        Send(PeerChangeKind.Added, a.Add(Q("DL1AB", 1)));
        var fix = Clone(a.Log[0]); fix.Call = "DL1ABC"; a.Update(fix); Send(PeerChangeKind.Updated, fix);
        a.Delete(fix.Id); Send(PeerChangeKind.Deleted, fix);
        Assert.Equal("G3AAA", b.Log.Single().Call);
        Undo(); Assert.Equal(new[] { "G3AAA", "DL1ABC" }, b.Log.Select(q => q.Call));
        Undo(); Assert.Equal(new[] { "G3AAA", "DL1AB" }, b.Log.Select(q => q.Call));
        Undo(); Assert.Equal("G3AAA", b.Log.Single().Call);
        Assert.Empty(a.Log);
    }));

    static Qtc T(string group, string call, int sec) => new() { TimeUtc = T0.AddSeconds(sec), Band = "20", Mode = Mode.CW, SenderCall = "W1AAA", ReceiverCall = "IC8TEM", Group = group, QsoTime = "0001", QsoCall = call, QsoNr = "1" };

    [Fact]
    public void SerieDiQtc_UnSoloAnnulla() => With("WAECW", (s, open) =>
    {
        s.Add(Q("W1AAA", 1));
        foreach (var (c, i) in new[] { "DL1A", "DL2B", "DL3C" }.Select((c, i) => (c, i))) s.AddQtc(T("1/3", c, i * 5));   // ogni riga ha la sua ora
        s.AddQtc(T("2/1", "DL4D", 60));
        s.FromNetwork(() => s.AddQtc(T("7/1", "DL9Z", 61)));
        Assert.True(s.Undo()); Assert.Equal("inserimento del QTC DL4D", s.LastUndo); Assert.Null(s.Undone);
        Assert.True(s.Undo()); Assert.Equal("serie QTC 1/3 (3 QTC)", s.LastUndo);
        Assert.Equal("DL9Z", s.Qtcs.Single().QsoCall);   // quello del collega resta
        Assert.Equal("DL9Z", open().Qtcs.Single().QsoCall);
        Assert.Single(s.Log);
        Assert.True(s.Undo()); Assert.Empty(s.Log);
    });

    [Fact]
    public void QtcTolti_Rimessi_EPoiLaSerie() => With("WAECW", (s, _) =>
    {
        s.AddQtc(T("1/2", "DL1A", 0)); s.AddQtc(T("1/2", "DL2B", 1));
        s.DeleteQtc(2);
        s.FromNetwork(() => s.AddQtc(T("7/1", "DL9Z", 61)));   // prende il numero 2
        Assert.True(s.Undo()); Assert.Equal(3, s.Qtcs.Count);
        Assert.True(s.Undo()); Assert.Equal("DL9Z", s.Qtcs.Single().QsoCall);
    });
}
