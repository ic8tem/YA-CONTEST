// YA-CONTEST — GPL-3.0-or-later
// Annulla (Ctrl+Maiusc+Z): in multi-operatore solo le modifiche fatte qui.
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
}
