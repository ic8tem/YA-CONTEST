// YA-CONTEST — GPL-3.0-or-later
using System.Text.RegularExpressions;
using Xunit;

namespace YaContest.Tests;

public class LicenseFilesTests
{
    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    /// <summary>Le parti di altri vanno distribuite con la loro licenza: i testi ci sono e tools/publish.sh li mette nei pacchetti.</summary>
    [Fact]
    public void Licenze_nei_pacchetti()
    {
        var d = Path.Combine(Root(), "packaging", "licenze"); var publish = File.ReadAllText(Path.Combine(Root(), "tools", "publish.sh"));
        Assert.Contains("cp -r packaging/licenze", publish);
        var indice = File.ReadAllText(Path.Combine(d, "LEGGIMI.txt"));
        foreach (var f in Directory.GetFiles(d).Select(Path.GetFileName).Where(f => f != "LEGGIMI.txt")) Assert.Contains(f!, indice);
        foreach (Match m in Regex.Matches(indice, @"^(\S+\.txt) ", RegexOptions.Multiline))
        {
            var n = m.Groups[1].Value;
            var f = n == "DeepCW.txt" ? Path.Combine(Root(), "models", "LICENSE-DeepCW.txt") : n.EndsWith("-OFL.txt") ? Path.Combine(Root(), "src", "YaContest.App", "Assets", "Fonts", "OFL-" + n.Replace("-OFL", "")) : Path.Combine(d, n);
            Assert.True(new FileInfo(f) is { Exists: true, Length: > 500 }, n);
        }
    }
}
