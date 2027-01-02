// YA-CONTEST — GPL-3.0-or-later
using YaContest.Core.Contest;
using YaContest.Core.Update;
using Xunit;

namespace YaContest.Tests;

/// <summary>Contest levati dall'elenco dei nuovi perché senza classifiche da più di 3 anni: la definizione resta per i log già fatti.</summary>
public class RetiredContestTests
{
    static string Folder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "data", "contests"))) dir = dir.Parent;
        return Path.Combine(dir!.FullName, "data", "contests");
    }

    [Fact] public void Retired_AreKeptButNotOffered()
    {
        var all = ContestDefinition.LoadFolder(Folder()).ToList(); var offered = ContestDefinition.Offered(all);
        Assert.Equal(new[] { "AGBNEMIGA", "AGBNYSB", "AGBPARTY" }, all.Except(offered).Select(d => d.Id).OrderBy(x => x, StringComparer.Ordinal));
        Assert.Contains(offered, d => d.Id == "OPENUKRRTTY");
    }

    [Fact] public void Retired_IsAKnownField() => Assert.Null(RulesData.UnknownKey(File.ReadAllText(Path.Combine(Folder(), "AGBNYSB.json"))));
}
