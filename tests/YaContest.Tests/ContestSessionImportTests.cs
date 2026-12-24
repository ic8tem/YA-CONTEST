// YA-CONTEST — GPL-3.0-or-later
using Xunit;
using YaContest.App;
using YaContest.Core.Model;
using YaContest.Tests.Sim;

namespace YaContest.Tests;

/// <summary>Importazione di un log nel contest aperto: il diario si scrive in blocco, non un QSO alla volta.</summary>
public class ContestSessionImportTests
{
    static readonly DateTime T0 = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);

    static Qso Q(int i) => new()
    {
        TimeUtc = T0.AddSeconds(30 * i), Band = "20", FreqKHz = 14030, Mode = Mode.CW, Call = $"DL{i % 10}A{(char)('A' + i / 260 % 26)}{(char)('A' + i / 10 % 26)}",
        SentRst = "599", SentExch = "599 15", RcvdRst = "599", RcvdExch = new[] { "599", "14" },
    };

    static void WithSession(Action<Func<ContestSession>, string> test)
    {
        var dir = Path.Combine(Path.GetTempPath(), "ya-import-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var path = Path.Combine(dir, "log.jsonl");
            var def = SimWorld.Instance.Defs.First(d => d.File == "CQWWCW").Def;
            test(() => new ContestSession(def, new StationInfo { Call = "IC8TEM", CqZone = 15 }, SimWorld.Instance.Cty, path), path);
        }
        finally { try { Directory.Delete(dir, true); } catch { } }
    }

    [Fact]
    public void AddRange_ScriveIlDiarioUnaVoltaSola() => WithSession((open, path) =>
    {
        var s = open();
        s.Add(Q(0));
        long before = new FileInfo(path).Length;
        // mentre si scorre l'elenco il file non deve crescere: scriverlo a ogni QSO costa minuti (disco forzato ogni volta)
        IEnumerable<Qso> Observed()
        {
            for (int i = 1; i <= 50; i++) { Assert.Equal(before, new FileInfo(path).Length); yield return Q(i); }
        }
        s.AddRange(Observed());
        Assert.True(new FileInfo(path).Length > before);
        Assert.Equal(51, s.Log.Count);
    });

    [Fact]
    public void AddRange_SiRileggeUguale_AncheDopoUnaRigaTroncata() => WithSession((open, path) =>
    {
        var s = open();
        s.Add(Q(0));
        File.AppendAllText(path, "{\"Op\":\"add\",\"Q\":{\"Id\":99");   // crash a metà riga
        s = open();
        s.AddRange(Enumerable.Range(1, 3000).Select(Q));
        s.AddRange(Array.Empty<Qso>());
        s.Add(Q(3001));

        var back = open();
        Assert.Equal(3002, back.Log.Count);
        Assert.Equal(s.Log.Select(q => (q.Id, q.Call, q.TimeUtc)), back.Log.Select(q => (q.Id, q.Call, q.TimeUtc)));
        Assert.Equal(s.Score.Score, back.Score.Score);
    });
}
