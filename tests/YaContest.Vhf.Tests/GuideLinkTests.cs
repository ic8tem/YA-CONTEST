// YA-CONTEST — GPL-3.0-or-later
// YA-CONTEST chiede al modulo la procedura guidata (AppServices.OpenVhfGuide), con la pagina da cui partire.
using System.Text.RegularExpressions;
using Xunit;

namespace YaContest.Vhf.Tests;

public class GuideLinkTests
{
    [Fact]
    public void Il_principale_puo_chiedere_la_guida()
    {
        using var link = new MainLink(1);
        var got = new List<string>(); link.GuideAsked += got.Add;
        foreach (var page in new[] { "", "Alerts" }) link.Handle(System.Text.Json.JsonSerializer.Serialize(new { t = "guide", page }));
        Assert.Equal(new[] { "", "Alerts" }, got);
    }

    /// <summary>Le pagine chieste dalla guida principale esistono: un nome cambiato qui riaprirebbe la pagina sbagliata senza dirlo.</summary>
    [Fact]
    public void Le_pagine_chieste_esistono()
    {
        var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d!, "YaContest.sln"))) d = Path.GetDirectoryName(d);
        var src = File.ReadAllText(Path.Combine(d!, "src", "YaContest.App", "SetupGuideWindow.Options.cs"));
        var pages = Regex.Matches(src, "Open\\(\"[^\"]+\", \"([^\"]*)\"\\)").Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(2, pages.Count);
        Assert.All(pages.Where(p => p.Length > 0), p => Assert.True(Enum.TryParse<VhfGuidePage>(p, out _), p));
    }
}
