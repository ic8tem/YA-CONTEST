// YA-CONTEST — GPL-3.0-or-later
// Lo stesso log aperto due volte: la seconda copia legge soltanto, la prima continua a scrivere.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Data;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

public sealed class LogLockTests : IDisposable
{
    readonly string _dir = Path.Combine(Path.GetTempPath(), "ya-lock-" + Guid.NewGuid().ToString("N"));
    string LogFile => Path.Combine(_dir, "prova.yalog");
    public LogLockTests() => Directory.CreateDirectory(_dir);
    public void Dispose() { try { Directory.Delete(_dir, true); } catch (IOException) { } }

    ContestSession Open(bool readOnly = false) =>
        new(SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def, new StationInfo { Call = "IC8TEM", CqZone = 15 }, SimWorld.Instance.Cty, LogFile, readOnly);
    static Qso Q(string call, int min = 0) => new() { TimeUtc = new DateTime(2026, 11, 28, 8, min, 0, DateTimeKind.Utc), Band = "20", FreqKHz = 14030, Mode = Mode.CW, Call = call, SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" } };

    [Fact]
    public void UnaCopiaSola_EIlBloccoSiRilascia()
    {
        var a = LogLock.TryTake(LogFile, out var busy);
        Assert.NotNull(a); Assert.False(busy);
        Assert.Null(LogLock.TryTake(LogFile, out busy)); Assert.True(busy);
        // un altro log resta libero
        using (var c = LogLock.TryTake(Path.Combine(_dir, "altro.yalog"), out busy)) { Assert.NotNull(c); Assert.False(busy); }
        a!.Dispose();
        Assert.False(File.Exists(LogLock.FileFor(LogFile)));
        using var b = LogLock.TryTake(LogFile, out busy);
        Assert.NotNull(b); Assert.False(busy);
    }

    [Fact]
    public void BloccoRimastoDopoUnCrash_NonConta()
    {
        File.WriteAllText(LogLock.FileFor(LogFile), "");   // il file c'è, ma nessuno lo tiene aperto
        using var a = LogLock.TryTake(LogFile, out var busy);
        Assert.NotNull(a); Assert.False(busy);
    }

    [Fact]
    public void BloccoCheNonSiPuoCreare_NonESolaLettura()
    {
        // al posto della cartella c'è un file: il .lock non si può creare
        var f = Path.Combine(_dir, "file"); File.WriteAllText(f, "");
        string? why = null;
        Assert.Null(LogLock.TryTake(Path.Combine(f, "x.yalog"), out var busy, m => why = m));
        Assert.False(busy); Assert.NotNull(why);
    }

    [Fact]
    public void SolaLettura_NonScriveENonTogliePosto()
    {
        var first = Open(); first.Add(Q("DL1ABC"));
        var second = Open(readOnly: true); int refused = 0; second.WriteRefused += () => refused++;
        var before = File.ReadAllText(LogFile);
        second.SaveHeader(new ContestHeader { Call = "IC8TEM", Name = "Altro" });
        second.Add(Q("K1ABC", 1)); second.AddRange(new[] { Q("K2ABC", 2) });
        var q = Q("DL9XX"); q.Id = second.Log[0].Id; second.Update(q); second.Delete(second.Log[0].Id);
        second.AddQtc(new Qtc()); second.SavePause(new DeclaredPause { StartUtc = q.TimeUtc }); second.SetStartOverride(q.TimeUtc); second.MarkSent("lotw", second.Log);
        second.ArchiveBefore(DateTime.UtcNow.AddYears(5));
        Assert.Equal(before, File.ReadAllText(LogFile));
        Assert.Equal("DL1ABC", Assert.Single(second.Log).Call);
        Assert.Empty(second.Qtcs); Assert.Empty(second.Pauses); Assert.Null(second.StartOverrideUtc);
        Assert.Equal(9, refused);
        // la prima copia continua, e chi rilegge trova il QSO nuovo
        first.Add(Q("F5ABC", 3));
        Assert.Equal(2, Open(readOnly: true).Log.Count);
    }

    [Fact]
    public void RileggereNonFermaChiScrive()
    {
        var s = Open(); s.Add(Q("DL1ABC"));
        using var writer = new FileStream(LogFile, FileMode.Append, FileAccess.Write, FileShare.Read);   // come mentre l'altra copia registra
        Assert.Single(Open(readOnly: true).Log);
    }

    [Fact]
    public void LogTenutoDaUnAltroProgramma_NonLasciaIlBlocco()
    {
        Open().Add(Q("DL1ABC"));
        var def = SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def; var me = new StationInfo { Call = "IC8TEM", CqZone = 15 };
        ContestSession Try(LogLock? taken, LogLock? inUse) => ContestSession.Open(def, me, SimWorld.Instance.Cty, LogFile, false, taken, inUse);
        using (new FileStream(LogFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None))   // antivirus, copia nel cloud
        {
            var ex = Assert.ThrowsAny<IOException>(() => Try(LogLock.TryTake(LogFile, out _), null));
            Assert.True(LogLock.InUse(ex));
            // il log già aperto che si rilegge: il suo blocco resta
            using var mine = LogLock.TryTake(LogFile, out var taken); Assert.NotNull(mine); Assert.False(taken);
            Assert.ThrowsAny<IOException>(() => Try(mine, mine));
            Assert.Null(LogLock.TryTake(LogFile, out taken)); Assert.True(taken);
        }
        // l'altro programma ha finito: si riapre in scrittura, non «aperto in un'altra copia»
        using var again = LogLock.TryTake(LogFile, out var busy); Assert.NotNull(again); Assert.False(busy);
        var s = Try(again, null); s.Add(Q("F5ABC", 1));
        Assert.Equal(2, Open(readOnly: true).Log.Count);
        Assert.False(LogLock.InUse(new FileNotFoundException())); Assert.False(LogLock.InUse(new UnauthorizedAccessException()));
    }

    [Fact]
    public void LogRinominatoMentreEAperto_ContinuaNelFileNuovo()
    {
        var s = Open(); s.Add(Q("DL1ABC"));
        var to = Path.Combine(_dir, "nuovo.yalog"); File.Move(LogFile, to); s.MovedTo(to);
        s.Add(Q("F5ABC", 1));
        Assert.False(File.Exists(LogFile)); Assert.Equal(2, File.ReadAllLines(to).Length);
    }

    [Fact]
    public void Backup_DiceSeERiuscito()
    {
        var s = Open();
        Assert.NotNull(s.Backup(Path.Combine(_dir, "copia")));       // log ancora senza file
        s.Add(Q("DL1ABC"));
        Assert.Null(s.Backup(Path.Combine(_dir, "copia")));
        Assert.True(File.Exists(Path.Combine(_dir, "copia", "prova.yalog")));
        var f = Path.Combine(_dir, "file"); File.WriteAllText(f, "");
        Assert.NotNull(s.Backup(Path.Combine(f, "sotto")));          // cartella impossibile
        Assert.NotNull(s.Backup(""));
    }
}
