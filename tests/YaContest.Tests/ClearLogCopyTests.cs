// YA-CONTEST — GPL-3.0-or-later
// CLEARLOG: prima la copia, riletta; se non riesce o le manca un QSO non si svuota.
using Xunit;
using YaContest.App;
using YaContest.Core.Contest;
using YaContest.Core.Model;

namespace YaContest.Tests;

public class ClearLogCopyTests
{
    [Fact]
    public void TheCopyHoldsEveryQso_OrItFails()
    {
        var root = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(root, "YaContest.sln"))) root = Path.GetDirectoryName(root)!;
        var def = ContestDefinition.FromJson(File.ReadAllText(Path.Combine(root, "data", "contests", "CQWWCW.json")));
        var dir = Path.Combine(Path.GetTempPath(), "ya-clear-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var me = new StationInfo { Call = "IK8ZZZ", CqZone = 15 };
            var s = new ContestSession(def, me, null, Path.Combine(dir, "log.yalog"));
            Qso Q(string call) => new() { Call = call, Band = "20", Mode = Mode.CW, TimeUtc = new DateTime(2026, 11, 28, 3, 0, 0, DateTimeKind.Utc), RcvdExch = new[] { "599", "5" } };
            Assert.Throws<IOException>(() => s.CopyBeforeClear());   // niente su disco
            s.Add(Q("K1ABC")); s.Add(Q("K2ABC"));
            var copy = s.CopyBeforeClear();
            foreach (var q in s.Log.ToList()) s.Delete(q.Id);
            Assert.Empty(s.Log);
            Assert.Equal(new[] { "K1ABC", "K2ABC" }, new ContestSession(def, me, null, copy).Log.Select(q => q.Call));
            s.Add(Q("K3ABC")); s.Log.Add(Q("K4ABC"));                // un QSO rimasto solo in memoria
            Assert.Contains("1 QSO su 2", Assert.Throws<IOException>(() => s.CopyBeforeClear()).Message);
        }
        finally { Directory.Delete(dir, true); }
    }
}
