// YA-CONTEST — GPL-3.0-or-later
// QSO della rete e log vero (ContestSession): chiusura di colpo, log ripreso da una copia, cambio di log a metà sincronizzazione.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class QsoShareTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);
    internal static Qso Q(string call, int sec) => new() { Call = call, Band = "20", Mode = Mode.CW, FreqKHz = 14025, TimeUtc = T0.AddSeconds(sec), RcvdExch = new[] { "599", "5" } };
    static string Calls(IEnumerable<Qso> log) => string.Join(" ", log.Select(q => q.Call).OrderBy(x => x));

    /// <summary>Lo stesso collegamento di AppServices.StartLink.</summary>
    internal static QsoShare Share(PeerLog log, ContestSession s, Func<bool>? current = null) => new(log, () => s.Log, q => s.FromNetwork(() => s.Add(q)), q => s.FromNetwork(() => s.Update(q)),
        id => s.FromNetwork(() => s.Delete(id)), s.ForgetUndo, current);

    internal static void With(Action<Func<string, ContestSession>, string> test)
    {
        var root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root)!;
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", "CQWWCW.json")));
        var dir = Path.Combine(Path.GetTempPath(), "ya-share-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try { test(f => new ContestSession(def, new StationInfo { Call = "IK8ZZZ", CqZone = 15 }, null, Path.Combine(dir, f)), dir); }
        finally { Directory.Delete(dir, true); }
    }

    /// <summary>Apre il log come fa il programma: file della condivisione, se c'è, e riallineamento.</summary>
    static (ContestSession S, PeerLog L, QsoShare Share) Open(Func<string, ContestSession> open, string file, string station = "PC2")
    {
        var s = open(file); var l = new PeerLog(station); l.Load(s.FilePath + LogBackup.ShareExt);
        var sh = Share(l, s); sh.Start();
        return (s, l, sh);
    }

    [Fact]
    public void ReceivedButNotYetInTheLog_GetsInAtTheNextStart() => With((open, dir) =>
    {
        var run = new PeerLog("RUN");
        SharedQso Rec(long id, string call, int sec) { var q = Q(call, sec); q.Id = id; return run.RecordLocal(PeerChangeKind.Added, q, id); }
        var (s, l, sh) = Open(open, "a.yalog");
        sh.Remote(l.Apply(Rec(1, "K1ABC", 0))!.Gid); sh.Remote(l.Apply(Rec(2, "K2ABC", 10))!.Gid);
        Assert.Equal("K1ABC K2ABC", Calls(s.Log));
        // arrivati e salvati nel file della condivisione, ma il programma si chiude prima che l'interfaccia li scriva
        l.Apply(Rec(3, "K3ABC", 20));
        var fix = Q("K1ABX", 0); fix.Id = 1; l.Apply(run.RecordLocal(PeerChangeKind.Updated, fix, 1));
        l.Apply(run.RecordLocal(PeerChangeKind.Deleted, null, 2));
        l.Save(s.FilePath + LogBackup.ShareExt);

        for (int i = 0; i < 2; i++)   // riaprendo ancora non cambia più niente
        {
            (s, l, _) = Open(open, "a.yalog");
            Assert.Equal("K1ABX K3ABC", Calls(s.Log)); Assert.Equal(2, l.Count);
            Assert.Equal(run.GidOf(3), l.GidOf(s.Log.Single(q => q.Call == "K3ABC").Id));
            l.Save(s.FilePath + LogBackup.ShareExt);
        }
    });

    [Fact]
    public void WrittenInTheLog_ButNotYetTied_IsNotAddedAgain() => With((open, dir) =>
    {
        var run = new PeerLog("RUN"); var q = Q("K1ABC", 0); q.Id = 1;
        var (s, l, _) = Open(open, "a.yalog");
        l.Apply(run.RecordLocal(PeerChangeKind.Added, q, 1));
        l.Save(s.FilePath + LogBackup.ShareExt);
        s.Add(Q("K1ABC", 0));                     // scritto nel log, chiuso prima di salvare il legame
        (s, l, _) = Open(open, "a.yalog");
        Assert.Equal("K1ABC", s.Log.Single().Call); Assert.Equal(1, l.Count); Assert.Equal(run.GidOf(1), l.GidOf(s.Log[0].Id));
    });

    /// <summary>Copia riaperta senza il file della condivisione, con file illeggibile, e con il file: sempre un QSO solo per tutti.</summary>
    [Theory]
    [InlineData(null), InlineData("{ rotto"), InlineData("buono")]
    public void ACopyOfTheLog_ReconnectsWithoutDoubles(string? share) => With((open, dir) =>
    {
        var run = new PeerLog("RUN"); var q = Q("K1ABC", 0); q.Id = 1;
        var (s, l, sh) = Open(open, "a.yalog");
        sh.Remote(l.Apply(run.RecordLocal(PeerChangeKind.Added, q, 1))!.Gid);
        run.Apply(l.RecordLocal(PeerChangeKind.Added, s.Add(Q("K2ABC", 10)), 2)); run.Bind(l.GidOf(2)!, 2);
        l.Save(s.FilePath + LogBackup.ShareExt);
        Assert.True(LogBackup.Copy(s.FilePath, dir, "", T0));
        var copy = Path.GetFileName(LogBackup.Copies(s.FilePath, dir)[0]);
        if (share == null) File.Delete(Path.Combine(dir, copy) + LogBackup.ShareExt); else if (share != "buono") File.WriteAllText(Path.Combine(dir, copy) + LogBackup.ShareExt, share);
        // intanto un altro corregge il QSO che PC2 aveva ricevuto
        var fix = Q("K1ABC", 0); fix.Id = 1; fix.RcvdExch[1] = "4"; run.RecordLocal(PeerChangeKind.Updated, fix, 1);

        var s2 = open(copy); var l2 = new PeerLog("PC2");
        try { l2.Load(s2.FilePath + LogBackup.ShareExt); } catch (System.Text.Json.JsonException) { }   // AppServices: Safe(...)
        var sh2 = Share(l2, s2); sh2.Start();
        foreach (var r in l2.Snapshot()) run.Apply(r);
        foreach (var r in run.Snapshot().OrderBy(r => r.Deleted)) if (l2.Apply(r) is { } c) sh2.Remote(c.Gid);
        Assert.Equal("K1ABC K2ABC", Calls(run.Qsos())); Assert.Equal("K1ABC K2ABC", Calls(s2.Log));
        Assert.Equal("4", s2.Log.Single(x => x.Call == "K1ABC").Exch(1));
    });

    /// <summary>Si apre un altro log mentre i QSO di una sincronizzazione sono ancora in coda: non finiscono in nessuno dei due, e si ritrovano riaprendo il primo.</summary>
    [Fact]
    public void ChangingLogDuringASync_PutsNothingInTheWrongLog() => With((open, _) =>
    {
        var run = new PeerLog("RUN"); var queue = new Queue<Action>();
        var a = open("a.yalog"); var now = a; var l = new PeerLog("PC2"); var sh = Share(l, a, () => ReferenceEquals(now, a)); sh.Start();
        for (int i = 1; i <= 3; i++) { var q = Q($"K{i}ABC", i); q.Id = i; var c = l.Apply(run.RecordLocal(PeerChangeKind.Added, q, i))!; queue.Enqueue(() => sh.Remote(c.Gid)); }
        queue.Dequeue()();
        var b = now = open("b.yalog"); l.Save(a.FilePath + LogBackup.ShareExt);   // StopLink
        while (queue.Count > 0) queue.Dequeue()();
        Assert.Empty(b.Log); Assert.Equal("K1ABC", Calls(a.Log)); Assert.False(File.Exists(b.FilePath));
        Assert.Equal("K1ABC K2ABC K3ABC", Calls(Open(open, "a.yalog").S.Log));
    });

    /// <summary>Finestra «Modifica QSO» aperta mentre un'altra postazione corregge o cancella lo stesso QSO: si dice e non si salva.</summary>
    [Fact]
    public void EditingAQso_ChangedMeanwhileByAnother_IsNotSaved() => With((open, _) =>
    {
        var s = open("a.yalog"); var opened = s.Add(Q("K1ABC", 0));
        Qso? Now() => s.Log.FirstOrDefault(x => x.Id == opened.Id);
        Assert.Null(QsoEdit.Conflict(opened, Now()));
        s.Add(Q("K2ABC", 10)); s.Rescore();                                   // punti e doppi ricalcolati non contano
        var same = Q("K1ABC", 0); same.Id = opened.Id; same.Points = 9; s.FromNetwork(() => s.Update(same));
        Assert.Null(QsoEdit.Conflict(opened, Now()));
        var fix = Q("K1ABC", 0); fix.Id = opened.Id; fix.RcvdExch[1] = "4"; s.FromNetwork(() => s.Update(fix));
        Assert.Contains("ha corretto", QsoEdit.Conflict(opened, Now()));
        s.FromNetwork(() => s.Delete(opened.Id));
        Assert.Contains("non c'è più", QsoEdit.Conflict(opened, Now()));
    });

    /// <summary>CLEARLOG nel WAE: spariscono anche i QTC, e le altre postazioni lo sanno; nella copia ci sono tutti e due.</summary>
    [Fact]
    public void ClearLog_RemovesTheQtcsToo_Everywhere() => With((open, _) =>
    {
        var s = open("a.yalog"); s.Add(Q("K1ABC", 0)); s.Add(Q("K2ABC", 10));
        using var link = new PeerLink(new PeerLinkOptions { Station = "RUN", IsMaster = true, Port = 0 });
        var qtcs = new QtcShare(link, () => s.Qtcs, s.AddQtc, s.UpdateQtc, s.DeleteQtc);
        s.Changed += qtcs.LocalChanged;                                       // AppServices.StartQtcShare
        var mult = new PeerQtcLog("MULT");
        foreach (var c in new[] { "DL1AA", "DL2AA" }) s.AddQtc(new Qtc { TimeUtc = T0, Band = "20", SenderCall = "K1ABC", ReceiverCall = "IK8ZZZ", Group = "1/2", QsoCall = c, QsoTime = "1300", QsoNr = "1" });
        foreach (var r in link.Log.Qtcs.Snapshot()) mult.Apply(r);
        Assert.Equal(2, mult.Count);
        var gone = new List<string>();
        var copy = s.CopyBeforeClear(); s.Clear(q => gone.Add(q.Call));
        Assert.Empty(s.Log); Assert.Empty(s.Qtcs); Assert.Equal(new[] { "K1ABC", "K2ABC" }, gone);
        foreach (var r in link.Log.Qtcs.Snapshot()) mult.Apply(r);
        Assert.Equal(0, mult.Count);
        var c2 = open(Path.GetFileName(copy)); Assert.Equal((2, 2), (c2.Log.Count, c2.Qtcs.Count));
        var back = open("a.yalog"); Assert.Equal((0, 0), (back.Log.Count, back.Qtcs.Count));
        // la copia non riesce (un QTC rimasto solo in memoria)
        s.Add(Q("K3ABC", 20)); s.Qtcs.Add(new Qtc { Id = 9, QsoCall = "DL3AA" });
        Assert.Contains("0 QTC su 1", Assert.Throws<IOException>(() => s.CopyBeforeClear()).Message);
    });

    /// <summary>La copia messa al posto del log: i numeri nuovi non si confondono con quelli che la rete conosce già.</summary>
    [Fact]
    public void AnOlderLogPutBack_KeepsTheNewQsosApart() => With((open, dir) =>
    {
        var (s, l, _) = Open(open, "a.yalog");
        foreach (var (c, t) in new[] { ("K1ABC", 0), ("K2ABC", 10) }) { var q = s.Add(Q(c, t)); l.RecordLocal(PeerChangeKind.Added, q, q.Id); }
        l.Save(s.FilePath + LogBackup.ShareExt);
        File.Delete(s.FilePath);
        s = open("a.yalog"); s.Add(Q("K1ABC", 0)); s.Add(Q("K9NEW", 500));      // copia con un QSO solo, poi uno nuovo col numero 2
        (s, l, _) = Open(open, "a.yalog");
        Assert.Equal("K1ABC K2ABC K9NEW", Calls(s.Log)); Assert.Equal("K1ABC K2ABC K9NEW", Calls(l.Qsos()));
    });
}
