using Xunit;
using YaContest.Core.Data;

namespace YaContest.Tests;

public class ManualSearchTests
{
    static string Dir()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "YaContest.sln"))) d = d.Parent;
        return Path.Combine(d!.FullName, "data", "manuale");
    }

    static ManualSearch Load(string file)
    {
        var ch = new List<(string, List<string>)>();
        foreach (var l in File.ReadAllLines(Path.Combine(Dir(), file)))
            if (l.StartsWith("## ")) ch.Add((l[3..].Trim(), new())); else if (ch.Count > 0) ch[^1].Item2.Add(l);
        return new ManualSearch(ch);
    }

    static readonly Lazy<ManualSearch> It = new(() => Load("Manuale.md"));

    [Fact]
    public void Parole_in_qualsiasi_ordine_senza_accenti_e_maiuscole()
    {
        var a = It.Value.Search("attività ore pause"); var b = It.Value.Search("PAUSE ore ATTIVITA");
        Assert.Equal("Ore di attività e pause (Ctrl+O)", a[0].Section.Title);
        Assert.Equal(a[0].Section, b[0].Section);
        // la radice: singolare e plurale si trovano a vicenda
        Assert.Contains(It.Value.Search("moltiplicatore"), h => h.Snippet.Contains("moltiplicatori", StringComparison.OrdinalIgnoreCase));
        // parola ancora da finire
        Assert.NotEmpty(It.Value.Search("panadap"));
    }

    [Fact]
    public void La_frase_intera_viene_prima_e_si_evidenzia()
    {
        var h = It.Value.Search("non contare")[0];
        Assert.True(h.Phrase); Assert.NotEmpty(h.Marks);
        Assert.All(h.Marks, m => Assert.Equal("non contare", h.Snippet.Substring(m.Start, m.Length), ignoreCase: true));
        var marks = It.Value.Marks("Ctrl+O");
        Assert.Equal((4, 6), Assert.Single(marks("Ore Ctrl+O e Ctrl+R")));
    }

    [Fact]
    public void Niente_da_trovare()
    {
        Assert.Empty(It.Value.Search("")); Assert.Empty(It.Value.Search("  ,;")); Assert.Empty(It.Value.Search("zzqqxx"));
        Assert.Empty(new ManualSearch(Array.Empty<(string, List<string>)>()).Search("log"));
    }

    [Theory]
    [InlineData("ja", "灰色の斜体")]
    [InlineData("zh", "灰色斜体")]
    [InlineData("th", "ตัวเอียง")]
    [InlineData("ko", "기울임꼴")]
    [InlineData("ar", "بخط مائل")]
    [InlineData("he", "בכתב נטוי")]
    [InlineData("hi", "अपुष्ट मान")]
    [InlineData("ru", "СЕРЫМ курсивом")]
    [InlineData("el", "πλαγια")]
    [InlineData("tr", "italiktir")]
    public void Trova_in_tutte_le_scritture(string lang, string q)
    {
        var h = Load($"Manuale.{lang}.md").Search(q);
        Assert.NotEmpty(h); Assert.NotEmpty(h[0].Marks);
        // «corsivo» sta in più capitoli: la sezione dei campi dello scambio dev'essere fra i risultati
        var want = It.Value.Search("grigio e corsivo")[0].Section;
        Assert.Contains(h, x => (x.Section.Chapter, x.Section.Line) == (want.Chapter, want.Line));
    }

    [Fact]
    public void Tutte_le_lingue_hanno_le_stesse_sezioni()
    {
        foreach (var f in Directory.GetFiles(Dir(), "Manuale.*.md"))
        {
            var m = Load(Path.GetFileName(f));
            Assert.Equal(It.Value.Count, m.Count);
            Assert.True(m.Search("wtKST").Count == 1, f);
        }
    }
}
