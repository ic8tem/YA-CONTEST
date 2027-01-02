// YA-CONTEST — GPL-3.0-or-later
// Segnalazione su GitHub dei regolamenti cambiati: solo nomi e indirizzi delle definizioni, permessi minimi.
using System.Text.RegularExpressions;
using YaContest.Core.Net;
using Xunit;

namespace YaContest.Tests;

public class RulesIssueTests
{
    static readonly DateTime Now = new(2027, 2, 3, 4, 17, 0, DateTimeKind.Utc);
    static RulesWatcher.Pending P(string id, DateTime since) => new() { ContestId = id, Name = "nome dello stato", Url = "https://vecchio.example.com", SinceUtc = since };
    static readonly Dictionary<string, (string Name, string Url)> Defs = new() { ["UNO"] = ("Contest Uno", "https://uno.example.com/regole.pdf"), ["DUE"] = ("Contest Due", "https://due.example.com/") };

    static string Root() { var d = AppContext.BaseDirectory; while (!File.Exists(Path.Combine(d, "YaContest.sln"))) d = Path.GetDirectoryName(d)!; return d; }

    [Fact]
    public void Solo_nomi_e_indirizzi_delle_definizioni()
    {
        var (body, comment) = RulesIssue.Compose(new[] { P("UNO", Now.AddMonths(-1)), P("DUE", Now), P("TOLTO", Now) }, Defs, new[] { "DUE" }, Now);
        Assert.Contains("- Contest Due, dal 03/02/2027: <https://due.example.com/>\n- Contest Uno, dal 03/01/2027: <https://uno.example.com/regole.pdf>\n", body);
        Assert.Equal("Cambiati nel controllo del 03/02/2027:\n\n- Contest Due: <https://due.example.com/>\n", comment);
        Assert.DoesNotContain("TOLTO", body); Assert.DoesNotContain("vecchio", body); Assert.DoesNotContain("nome dello stato", body);
    }

    [Fact]
    public void Niente_da_riguardare_e_niente_di_nuovo()
    {
        Assert.Equal(("", ""), RulesIssue.Compose(Array.Empty<RulesWatcher.Pending>(), Defs, Array.Empty<string>(), Now));
        Assert.Equal("", RulesIssue.Compose(new[] { P("UNO", Now) }, Defs, Array.Empty<string>(), Now).Comment);
    }

    [Theory]
    [InlineData("Contest @qualcuno #12 [x](https://a.it) `$(rm)` <b>", "Contest qualcuno 12 x (https //a.it) (rm) b")]
    [InlineData("Coupe du REF (HF) & WAE – 80/40 m", "Coupe du REF (HF) & WAE – 80/40 m")]
    public void Un_nome_non_diventa_un_comando(string name, string plain) => Assert.Equal(plain, RulesIssue.Plain(name));

    [Theory]
    [InlineData("https://utente:parola@a.example.com/x", "<https://a.example.com/x>")]
    [InlineData("https://a.example.com/x y<z>", "<https://a.example.com/x%20y%3Cz%3E>")]
    [InlineData("javascript:alert(1)", "")]
    [InlineData("vuoto", "")]
    public void Solo_pagine_web(string url, string shown) => Assert.Equal(shown, RulesIssue.Address(url));

    [Fact]
    public void Sta_nel_limite_di_GitHub()
    {
        var many = Enumerable.Range(0, 3000).ToDictionary(i => "C" + i, i => ("Contest numero " + i, "https://example.com/regolamento/" + i));
        var (body, _) = RulesIssue.Compose(many.Keys.Select(k => P(k, Now)), many, many.Keys, Now);
        Assert.InRange(body.Length, 50_000, RulesIssue.MaxLength); Assert.Matches(@"Altri \d+ sono nel riepilogo", body); Assert.Contains("PUBBLICARE.md", body);
    }

    [Fact]
    public void Il_lavoro_di_GitHub_ha_i_permessi_minimi()
    {
        var y = File.ReadAllText(Path.Combine(Root(), ".github", "workflows", "regolamenti.yml")).Replace("\r", "");
        var issue = y[y.IndexOf("\n  segnalazione:\n", StringComparison.Ordinal)..]; var check = y[..y.IndexOf("\n  segnalazione:\n", StringComparison.Ordinal)];
        Assert.Contains("    permissions:\n      contents: read\n      issues: write\n    concurrency", issue);
        Assert.DoesNotContain("issues:", check);                     // chi legge le pagine non può scrivere segnalazioni
        Assert.DoesNotContain("dotnet", issue);                      // chi scrive segnalazioni non legge pagine
        // nei comandi non entra niente che venga da fuori: solo variabili d'ambiente
        Assert.DoesNotMatch(@"run:[^\n]*\$\{\{", y);
        var sh = File.ReadAllText(Path.Combine(Root(), "tools", "rilascio.sh"));
        Assert.Contains($"local titolo=\"{RulesIssue.Title}\"", sh);
    }
}
