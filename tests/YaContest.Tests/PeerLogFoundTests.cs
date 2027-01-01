// YA-CONTEST — GPL-3.0-or-later
// Log ripreso da una copia senza il file della condivisione: gli stessi QSO non si raddoppiano, e due QSO diversi non si fondono.
using System.Net;
using Xunit;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Core.MultiOp;

namespace YaContest.Tests;

public class PeerLogFoundTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 14, 0, 0, DateTimeKind.Utc);
    static Qso Q(long id, string call, int sec, string band = "20", Mode mode = Mode.CW, string exch = "5", int nr = 0) =>
        new() { Id = id, Call = call, Band = band, Mode = mode, TimeUtc = T0.AddSeconds(sec), RcvdExch = new[] { "599", exch }, SentNr = nr };

    /// <summary>I QSO di un log dato, ritrovati senza il file della condivisione.</summary>
    static PeerLog Found(string station, params Qso[] qsos)
    {
        var l = new PeerLog(station);
        foreach (var q in qsos) l.RecordLocal(PeerChangeKind.Added, q, q.Id, found: true);
        return l;
    }

    static string Calls(PeerLog l) => string.Join(" ", l.Qsos().Select(q => q.Call + q.Exch(1)).OrderBy(x => x));

    /// <summary>Ognuno manda tutto all'altro finché non cambia più niente, in quest'ordine.</summary>
    static void Exchange(PeerLog a, PeerLog b) { for (int i = 0; i < 3; i++) { foreach (var r in a.Snapshot()) b.Apply(r); foreach (var r in b.Snapshot()) a.Apply(r); } }

    [Theory]
    [InlineData("ALFA", true), InlineData("ALFA", false), InlineData("ZULU", true), InlineData("ZULU", false)]
    public void TheSameQsos_AreTied_NotDoubled(string restored, bool restoredFirst)
    {
        var run = new PeerLog("RUN");
        run.RecordLocal(PeerChangeKind.Added, Q(1, "K1ABC", 0), 1);
        run.RecordLocal(PeerChangeKind.Updated, Q(1, "K1ABC", 0, exch: "4"), 1);      // corretto dopo la copia
        run.RecordLocal(PeerChangeKind.Added, Q(2, "K2ABC", 60), 2);
        var back = Found(restored, Q(7, "K1ABC", 0), Q(8, "K2ABC", 60), Q(9, "K3ABC", 90));
        if (restoredFirst) Exchange(back, run); else Exchange(run, back);
        Assert.Equal("K1ABC4 K2ABC5 K3ABC5", Calls(run)); Assert.Equal(Calls(run), Calls(back));
        // un identificativo solo, legato al QSO che ognuno ha già nel suo log
        Assert.Equal(run.GidOf(1), back.GidOf(7)); Assert.Equal(run.GidOf(2), back.GidOf(8));
        Assert.Equal("RUN", back.Get(back.GidOf(7)!)!.Origin);
        // e da lì in poi una correzione vale per tutti e due
        run.Apply(back.RecordLocal(PeerChangeKind.Updated, Q(8, "K2ABX", 60), 8));
        Assert.Equal("K1ABC4 K2ABX5 K3ABC5", Calls(run));
    }

    [Fact]
    public void DifferentQsos_StaySeparate()
    {
        var run = new PeerLog("RUN");
        run.RecordLocal(PeerChangeKind.Added, Q(1, "K1ABC", 0, nr: 12), 1);
        var back = Found("PC2", Q(1, "K1ABC", 1, nr: 12), Q(2, "K1ABD", 0), Q(3, "K1ABC", 0, band: "15"), Q(4, "K1ABC", 0, mode: Mode.SSB), Q(5, "K1ABC", 0, nr: 13));
        Exchange(back, run);
        Assert.Equal(6, run.Count); Assert.Equal(6, back.Count);
        // registrati normalmente da due postazioni, tutti uguali: non si toccano
        var mult = new PeerLog("MULT"); mult.RecordLocal(PeerChangeKind.Added, Q(1, "K9ZZZ", 5), 1); run.RecordLocal(PeerChangeKind.Added, Q(2, "K9ZZZ", 5), 2);
        Exchange(mult, run);
        Assert.Equal(2, run.Qsos().Count(q => q.Call == "K9ZZZ"));
    }

    /// <summary>I QSO fatti da quella stessa postazione hanno lo stesso identificativo: la copia vecchia non annulla le correzioni venute dopo.</summary>
    [Fact]
    public void AnOldCopy_DoesNotUndoLaterCorrections()
    {
        var pc2 = new PeerLog("PC2"); var run = new PeerLog("RUN");
        run.Apply(pc2.RecordLocal(PeerChangeKind.Added, Q(1, "K1ABC", 0), 1)); run.Bind(pc2.GidOf(1)!, 50);
        run.RecordLocal(PeerChangeKind.Updated, Q(50, "K1ABD", 0), 50);
        var back = Found("PC2", Q(1, "K1ABC", 0));
        Exchange(back, run);
        Assert.Equal("K1ABD5", Calls(run)); Assert.Equal("K1ABD5", Calls(back));
        // ma una correzione fatta dopo averla ripresa vale
        back = Found("PC2", Q(1, "K1ABC", 0)); back.RecordLocal(PeerChangeKind.Updated, Q(1, "K1ABE", 0), 1);
        Exchange(back, run);
        Assert.Equal("K1ABE5", Calls(run));
    }

    /// <summary>La copia fatta da CLEARLOG, riaperta con la rete accesa: i QSO tornano a tutti, una volta sola.</summary>
    [Fact]
    public void TheCopyOfAClearedLog_BringsTheQsosBack()
    {
        var run = new PeerLog("RUN"); var mult = new PeerLog("MULT");
        run.RecordLocal(PeerChangeKind.Added, Q(1, "K1ABC", 0), 1);
        run.Apply(mult.RecordLocal(PeerChangeKind.Added, Q(1, "K2ABC", 60), 1)); run.Bind(mult.GidOf(1)!, 2);
        mult.Apply(run.RecordLocal(PeerChangeKind.Deleted, null, 1)); mult.Apply(run.RecordLocal(PeerChangeKind.Deleted, null, 2));
        Assert.Equal(0, mult.Count);
        var back = Found("RUN", Q(1, "K1ABC", 0), Q(2, "K2ABC", 60));
        Exchange(mult, back);
        Assert.Equal("K1ABC5 K2ABC5", Calls(mult)); Assert.Equal(Calls(mult), Calls(back));
    }

    [Theory]
    [InlineData("PC2"), InlineData("ALFA")]
    public async Task OnTheNetwork_NobodyGetsDoubles(string restored)
    {
        PeerLink New(PeerLog log, int port) => new(new PeerLinkOptions { Station = log.Station, IsMaster = port == 0, Port = port, MasterHost = "127.0.0.1", BindAddress = IPAddress.Loopback, SyncChunk = 2 }, log);
        async Task Until(Func<bool> f) { for (int i = 0; i < 800 && !f(); i++) await Task.Delay(10); Assert.True(f()); }
        var run = new PeerLog("RUN"); var mult = new PeerLog("MULT");
        run.RecordLocal(PeerChangeKind.Added, Q(1, "K1ABC", 0), 1); run.RecordLocal(PeerChangeKind.Added, Q(2, "K2ABC", 10), 2);
        mult.RecordLocal(PeerChangeKind.Added, Q(1, "K3ABC", 20), 1);
        using var m = New(run, 0); m.Start();
        using var b = New(mult, m.Port); long id = 1;
        var log = new List<Qso> { Q(1, "K3ABC", 20) };
        var share = new QsoShare(mult, () => log, q => { q.Id = ++id; log.Add(q); }, q => log[log.FindIndex(x => x.Id == q.Id)] = q, d => log.RemoveAll(x => x.Id == d), _ => { });
        b.QsoChanged += x => share.Remote(x.Gid);
        b.Start();
        await Until(() => b.IsConnected && run.Count == 3 && mult.Count == 3);
        // PC2 riapre una copia in cui ci sono già tutti, più uno suo
        var back = Found(restored, Q(1, "K1ABC", 0), Q(2, "K2ABC", 10), Q(3, "K3ABC", 20), Q(4, "K4ABC", 30));
        int added = 0; var atMult = new List<PeerQsoChange>(); b.QsoChanged += x => { lock (atMult) atMult.Add(x); };
        using var c = New(back, m.Port); c.QsoChanged += _ => Interlocked.Increment(ref added); c.Start();
        await Until(() => c.IsConnected && mult.Count == 4);
        await Task.Delay(300);
        foreach (var l in new[] { run, mult, back }) Assert.Equal("K1ABC5 K2ABC5 K3ABC5 K4ABC5", Calls(l));
        Assert.Equal(0, added);   // nel suo log c'erano già: niente aggiunte né cancellazioni
        lock (atMult) Assert.Equal("K4ABC", Assert.Single(atMult).Qso!.Call);
        Assert.Equal(run.Snapshot().Where(r => !r.Deleted).Select(r => r.Gid).OrderBy(x => x), mult.Snapshot().Where(r => !r.Deleted).Select(r => r.Gid).OrderBy(x => x));
    }

    [Fact]
    public void TheCopyOfTheLog_TakesTheShareFileToo()
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-copia-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        try
        {
            string log = Path.Combine(dir, "gara.yalog"), to = Path.Combine(dir, "copie");
            for (int i = 0; i < 7; i++)
            {
                File.AppendAllText(log, $"{{\"Op\":\"x{i}\"}}\n"); File.WriteAllText(log + LogBackup.ShareExt, "rete " + i);
                Assert.True(LogBackup.Copy(log, to, "", T0.AddSeconds(i)));
            }
            var copies = LogBackup.Copies(log, to);
            Assert.Equal(5, copies.Count); Assert.Equal("rete 6", File.ReadAllText(copies[0] + LogBackup.ShareExt));
            Assert.Equal(10, Directory.GetFiles(to).Length);      // quelle tolte se ne vanno col loro file
        }
        finally { Directory.Delete(dir, true); }
    }
}
