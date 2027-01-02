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
        id => s.FromNetwork(() => s.Delete(id)), s.ForgetUndo, current, s.WasDeleted);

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

    /// <summary>Tre QSO di RUN nel log a.yalog, poi il collegamento si spegne.</summary>
    static PeerLog ThreeReceived(Func<string, ContestSession> open)
    {
        var run = new PeerLog("RUN"); var (s, l, sh) = Open(open, "a.yalog");
        for (int i = 1; i <= 3; i++) { var q = Q($"K{i}ABC", i * 10); q.Id = i; sh.Remote(l.Apply(run.RecordLocal(PeerChangeKind.Added, q, i))!.Gid); }
        l.Save(s.FilePath + LogBackup.ShareExt);
        return run;
    }

    /// <summary>Cancellati col multi-operatore spento (Canc, CLEARLOG, archivio dei QSO di prova): riaccendendolo non tornano, e agli altri restano.</summary>
    [Theory]
    [InlineData("canc", "K2ABC K3ABC"), InlineData("clear", ""), InlineData("archivio", "K3ABC")]
    public void DeletedWithTheLinkOff_StaysOut_AndTheOthersKeepIt(string how, string left) => With((open, _) =>
    {
        var run = ThreeReceived(open);
        var s = open("a.yalog");
        if (how == "canc") s.Delete(s.Log[0].Id); else if (how == "clear") s.Clear(_ => { }); else s.ArchiveBefore(T0.AddSeconds(25));
        // riacceso senza chiudere il log, poi riaprendolo
        var l = new PeerLog("PC2"); l.Load(s.FilePath + LogBackup.ShareExt); var sh = Share(l, s); sh.Start();
        for (int i = 0; i < 2; i++)
        {
            Assert.Equal(left, Calls(s.Log)); Assert.Equal(3, l.Count);
            Assert.All(l.Snapshot(), r => { Assert.False(r.Deleted); Assert.Null(run.Apply(r)); });   // agli altri non parte niente
            foreach (var r in run.Snapshot()) Assert.Null(l.Apply(r));                                 // e la sincronizzazione non li riporta
            l.Save(s.FilePath + LogBackup.ShareExt);
            (s, l, sh) = Open(open, "a.yalog");
        }
        // un altro lo corregge: torna, una volta sola
        var fix = Q("K1ABX", 10); fix.Id = 1;
        sh.Remote(l.Apply(run.RecordLocal(PeerChangeKind.Updated, fix, 1))!.Gid); l.Save(s.FilePath + LogBackup.ShareExt);
        Assert.Equal(("K1ABX " + left).Trim(), Calls(s.Log)); Assert.Equal(("K1ABX " + left).Trim(), Calls(Open(open, "a.yalog").S.Log));
    });

    [Fact]
    public void DeletedWithTheLinkOff_UndoneWaitingOrImportedAgain_IsInTheLogOnce() => With((open, dir) =>
    {
        var run = ThreeReceived(open); var s = open("a.yalog");
        s.Delete(s.Log[0].Id); Assert.True(s.Undo());                                     // tornato con lo stesso numero
        var l = new PeerLog("PC2"); l.Load(s.FilePath + LogBackup.ShareExt);
        var fix = Q("K2ABX", 20); fix.Id = 2; l.Apply(run.RecordLocal(PeerChangeKind.Updated, fix, 2)); l.Save(s.FilePath + LogBackup.ShareExt);   // non ancora nel log
        s.Delete(s.Log.Single(q => q.Call == "K2ABC").Id); s.Delete(s.Log.Single(q => q.Call == "K3ABC").Id);
        s.AddRange(new[] { Q("K3ABC", 30) });                                            // importato di nuovo: numero nuovo
        for (int i = 0; i < 2; i++)
        {
            (s, l, _) = Open(open, "a.yalog");
            Assert.Equal("K1ABC K2ABX K3ABC", Calls(s.Log)); Assert.Equal(3, l.Count); Assert.Equal(3, l.Snapshot().Count);
            l.Save(s.FilePath + LogBackup.ShareExt);
        }
    });

    static Qtc T(string call, int sec) => new() { TimeUtc = T0.AddSeconds(sec), Band = "20", SenderCall = "K1ABC", ReceiverCall = "IK8ZZZ", Group = "1/3", QsoCall = call, QsoTime = "1300", QsoNr = "1" };
    static string Calls(IEnumerable<Qtc> l) => string.Join(" ", l.Select(t => t.QsoCall).OrderBy(x => x));

    /// <summary>Il collegamento dei QTC di AppServices.StartQtcShare, sul file della condivisione; restituisce l'errore di scrittura.</summary>
    static Exception? QtcLink(ContestSession s, Action<PeerQtcLog, QtcShare>? test = null)
    {
        var log = new PeerLog("PC2"); var file = s.FilePath + LogBackup.ShareExt; log.Load(file);
        using var link = new PeerLink(new PeerLinkOptions { Station = "PC2", IsMaster = true, Port = 0 }, log);
        var qtcs = new QtcShare(link, () => s.Qtcs, t => s.FromNetwork(() => s.AddQtc(t)), t => s.FromNetwork(() => s.UpdateQtc(t)), id => s.FromNetwork(() => s.DeleteQtc(id)), s.WasQtcDeleted);
        var failed = qtcs.Start();
        s.Changed += qtcs.LocalChanged;
        try { test?.Invoke(log.Qtcs, qtcs); } finally { s.Changed -= qtcs.LocalChanged; }
        log.Save(file);
        return failed;
    }

    /// <summary>Il disco rifiuta la scrittura proprio all'avvio: il collegamento parte lo stesso, niente identificativi doppi, e la volta dopo i QSO entrano.</summary>
    [Fact]
    public void StartWithTheLogNotWritable_GoesOn_AndTheQsosGetInLater() => With((open, _) =>
    {
        var run = new PeerLog("RUN"); var (s, l, sh) = Open(open, "a.yalog"); s.Add(Q("K9LOC", 500)); sh.Start();
        for (int i = 1; i <= 2; i++) { var q = Q($"K{i}ABC", i); q.Id = i; l.Apply(run.RecordLocal(PeerChangeKind.Added, q, i)); }
        l.Qtcs.Apply(new SharedQtc { Gid = "RUN#1-1", Editor = "RUN", Rev = 1, Qtc = T("DL1AA", 0) });
        l.Save(s.FilePath + LogBackup.ShareExt);
        s = open("a.yalog"); l = new PeerLog("PC2"); l.Load(s.FilePath + LogBackup.ShareExt); sh = Share(l, s);
        if (!OperatingSystem.IsWindows()) return;   // altrove un altro programma non può impedire la scrittura
        using (new FileStream(s.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read))   // un altro programma tiene il file
        {
            Assert.IsAssignableFrom<IOException>(sh.Start());
            Assert.All(new[] { 1, 2 }, i => Assert.True(l.IsPending(run.GidOf(i)!)));
            Assert.Equal(3, l.Snapshot().Count); l.Save(s.FilePath + LogBackup.ShareExt);
            Assert.IsAssignableFrom<IOException>(QtcLink(s, (q, _) => Assert.Single(q.Snapshot())));
        }
        for (int i = 0; i < 2; i++)
        {
            s = open("a.yalog"); l = new PeerLog("PC2"); l.Load(s.FilePath + LogBackup.ShareExt);
            Assert.Null(Share(l, s).Start()); l.Save(s.FilePath + LogBackup.ShareExt); Assert.Null(QtcLink(s));
            Assert.Equal("K1ABC K2ABC K9LOC", Calls(s.Log)); Assert.Equal("DL1AA", Calls(s.Qtcs)); Assert.Equal(3, l.Snapshot().Count); Assert.False(l.IsPending(run.GidOf(1)!));
        }
    });

    /// <summary>Importare e annullare con la rete accesa: i QTC entrano e spariscono anche dalle altre postazioni.</summary>
    [Fact]
    public void ImportedQtcs_GoToTheOthers_AndOneUndoTakesThemBack() => With((open, _) =>
    {
        var s = open("a.yalog"); s.AddQtc(T("DL9AA", 0));
        QtcLink(s, (l, _) =>
        {
            s.Import(new[] { Q("K1ABC", 1), Q("K2ABC", 2) }, new[] { T("DL1AA", 10), T("DL2AA", 20) }); Assert.Equal(3, l.Count);
            Assert.True(s.Undo()); Assert.Equal("DL9AA", Calls(s.Qtcs)); Assert.Empty(s.Log); Assert.Equal(2, s.UndoneMany.Count); Assert.Equal(1, l.Count);
        });
    });

    [Fact]
    public void QtcsDeletedWithTheLinkOff_StayOut_AndTheOthersKeepThem() => With((open, _) =>
    {
        var s = open("a.yalog"); s.Import(Array.Empty<Qso>(), new[] { T("DL1AA", 0), T("DL2AA", 0), T("DL3AA", 0) });
        QtcLink(s);
        s = open("a.yalog"); s.DeleteQtc(s.Qtcs.Single(t => t.QsoCall == "DL3AA").Id);
        var n = T("DL4AA", 60); s.AddQtc(n); Assert.Equal(4, n.Id);                       // il numero del cancellato non si riusa
        for (int i = 0; i < 2; i++)
        {
            QtcLink(s, (l, _) => { Assert.Equal("DL1AA DL2AA DL4AA", Calls(s.Qtcs)); Assert.Equal(4, l.Count); Assert.DoesNotContain(l.Snapshot(), r => r.Deleted); });
            s = open("a.yalog");
        }
        QtcLink(s, (l, share) =>
        {
            // un altro lo corregge: torna; cancellato adesso, a collegamento acceso, si cancella a tutti
            var r = l.Snapshot().Single(x => x.Qtc!.QsoCall == "DL3AA"); r.Qtc!.QsoCall = "DL3AB"; r.Editor = "RUN"; r.Rev++;
            Assert.True(l.Apply(r)); s.AddQtc(T("DL5AA", 90)); share.Remote(r.Gid);
            Assert.Equal("DL1AA DL2AA DL3AB DL4AA DL5AA", Calls(s.Qtcs)); Assert.Equal(5, l.Count);
            s.DeleteQtc(s.Qtcs.Single(t => t.QsoCall == "DL3AB").Id); Assert.True(l.Get(r.Gid)!.Deleted);
        });
        // CLEARLOG a collegamento spento, e poi l'annulla a collegamento acceso
        s = open("a.yalog"); s.Clear(_ => { });
        QtcLink(s, (l, _) =>
        {
            Assert.Empty(s.Qtcs); Assert.Equal(4, l.Count);
            Assert.True(s.Undo()); var back = s.Qtcs.Single(); Assert.Equal(4, l.Count);
            s.DeleteQtc(back.Id); Assert.Equal(3, l.Count);                                // stavolta lo sanno anche gli altri
        });
    });
}
